using Bloom;
using Godot;
namespace Tal;

public partial class Hud
{
    // An optional second opinion. Only the UI thread reads the world and presents the selection.
    BloomTicket? opinion;
    Task<MindAnswer>? opinionJob;
    CancellationTokenSource? opinionStop;
    Action<OptionNote>? showOpinion;
    string opinionText="";
    long opinionDeadline;
    string ManualNotice{
        get{
            int separator=opinionText.IndexOf('·');
            string reason=separator>0?opinionText[..separator].Trim():opinionText;
            if(reason.Length>29)reason="Keine gültige Empfehlung";
            return reason+" · freie Wahl";
        }
    }

    void ForgetOpinion(){
        opinionStop?.Cancel();opinionStop?.Dispose();opinionStop=null;
        opinion=null;opinionJob=null;showOpinion=null;opinionText="";
    }
    void RequestOpinion(Intention ask,Action<OptionNote> present){
        ForgetOpinion();
        if(V.Brain.Prepare(ask) is not {Available:true} ticket){
            opinionText="Klassische Auswahl · keine Modellfreigabe";return;
        }
        opinion=ticket;opinionStop=new();showOpinion=present;
        opinionDeadline=System.Environment.TickCount64+1400;
        opinionText="Lokale Anfrage läuft · du kannst sofort selbst wählen.";
        opinionJob=V.Brain.AskLocal(ticket,Device,probeLoad??LocalLoad(),opinionStop.Token,probeService);
        PollOpinion();
    }
    void PollOpinion(){
        if(opinionJob is not {} job||opinion is not {} ticket)return;
        bool late=System.Environment.TickCount64>=opinionDeadline;
        if(!late&&!job.IsCompleted)return;
        var show=showOpinion;
        ForgetOpinion();
        opinionText=late?"Zeitlimit erreicht · wähle selbst.":
            !job.IsCompletedSuccessfully?"Anfrage abgebrochen · wähle selbst.":
            job.Result.FromModel?"Die Auswahl hat sich geändert · prüfe die aktuellen Möglichkeiten.":job.Result.Status;
        if(!late&&job.IsCompletedSuccessfully&&job.Result is {FromModel:true} answer&&
           V.Brain.ApplyAnswer(ticket,answer).Ok&&ticket.State.Options.FirstOrDefault(x=>x.Id==answer.Choice) is {} choice){
            opinionText="Lokale Empfehlung · "+choice.Label;
            show?.Invoke(choice);
        }
        QueueRedraw();
    }

    BedAdvice? bedDraft;
    string careFocus="",plantQuestion="";
    BedTopic topic;
    string quantityError="";
    bool quantityInQuestion;
    void AskPlant(string text){
        ForgetOpinion();careFocus="";
        plantQuestion=text;
        var query=bedDraft?.ReadQuestion(text);
        topic=query?.Topic??BedTopic.Unknown;
        quantityError=query?.Problem??"";
        quantityInQuestion=query?.Litres!=null;
        if(query?.Litres is {} litres&&bedDraft is {} current){
            invalidMeasures.Remove("bed.dose");
            bedDraft=V.ConsultBed(current.Id,litres);
        }
    }
    // Kurzangaben am Auslöser „Gießen bestätigen“. Alle Zahlen stammen aus der
    // Vorschau des Beets: Bedarf, Vorrat in Kanne und Brunnen, Fehlmenge und Teilgabe.
    BedAdvice? pourFor;
    string? pourBlock;
    (decimal can,decimal well,int morning,int bought,decimal cash) pourStock;
    ActionBrief pourBrief;
    ActionBrief PourBrief(BedAdvice a,string? blocked){
        var w=S.Water;
        // In einer Trockenperiode füllt sich der Brunnen am Morgen nur bis zu seiner Ergiebigkeit.
        var spell=S.Dry is {Rule:>0,Yield:<100} dry?dry:null;
        var now=(w.Can,w.Well,spell?.Well??-1,spell?.Bought??0,F.Money);
        if(ReferenceEquals(pourFor,a)&&pourBlock==blocked&&pourStock==now)return pourBrief;
        pourFor=a;pourBlock=blocked;pourStock=now;
        string L(decimal litres)=>Measures.Entry(litres,Unit.Litre)+" "+Measures.Symbol(Unit.Litre);
        decimal stock=w.Can+w.Well,lack=Math.Max(0,a.Missing-stock);
        var p=a.Water;
        bool pour=blocked==null;
        string need=$"Bedarf {L(a.Missing)} · Vorrat {L(stock)}"+(lack>0?$" · es fehlen {L(lack)}":"");
        string? way=lack>0?
            spell==null?(stock>0?$"Heute {L(stock)} als Teilgabe. ":"")+$"„Ausruhen“ bringt dich zum Morgen. Dann stehen wieder {w.WellCapacity} l im Brunnen.":
            $"„Ausruhen“ bringt am Morgen zurzeit {spell.Well} l."+(V.WaterOffer(1).Ok?" Sofort hilft „Brunnen → Wasserlieferung“.":
                stock>0?$" Heute reichen {L(stock)} für eine Teilgabe.":""):
            blocked!=null&&a.Dose>stock?$"Menge auf höchstens {L(stock)} verringern.":null;
        return pourBrief=new(
            For:Valley.Content.Goods[a.Crop].Name+" · dieses Beet",
            Cost:pour?$"{L(a.Dose)} Wasser · kein Geld"+(p.Draw>0?$" · vorher am Brunnen +{L(p.Draw)}":""):null,
            Effect:pour?(p.Short>0?"Teilgabe · ":"")+$"Feuchte {Measures.Show(p.Before,Unit.Percent)} → {Measures.Show(p.After,Unit.Percent)}"+
                (p.Short>0?$" · danach fehlen {L(p.Short)}":" · Mindestfeuchte erreicht")+$" · Rest {L(p.CanAfter+p.WellAfter)}":null,
            Needs:need,Block:blocked,Way:way);
    }
    static string BedQuestion(string crop)=>crop switch{
        "tomato"=>"Warum hängt meine Tomate?","lettuce"=>"Warum hängt mein Kopfsalat?",
        "pumpkin"=>"Warum hängt mein Kürbis?",_=>"Was braucht meine Pflanze?"
    };
    internal void OpenCounsel(Site site){
        OpenNature(site);
        climateTab=4;careFocus="";ForgetOpinion();
        invalidMeasures.Remove("bed.dose");
        bedDraft=V.ConsultBed(site.Id);
        AskPlant(BedQuestion(bedDraft?.Crop??""));
    }
    void BedWindow(){
        if(bedDraft is not {} a||V.By(a.Id) is not {} place||F.Find(a.Id)?.Crop!=a.Crop){
            Modal(206,231,1188,236,"Pflanzenrat","Das Beet hat sich geändert. Bitte erneut untersuchen.");return;
        }
        void Back(int tab){ForgetOpinion();bedDraft=null;climateTab=tab;}
        void Set(decimal dose){
            ForgetOpinion();careFocus="";
            if(quantityInQuestion||quantityError!="")AskPlant("Muss ich heute gießen?");
            bedDraft=V.ConsultBed(place.Id,dose);
        }
        string L(decimal litres)=>Measures.Entry(litres,Unit.Litre)+" "+Measures.Symbol(Unit.Litre);
        Modal(187,58,1226,784,$"Pflanzenrat   /   {Valley.Content.Goods[a.Crop].Name}   /   Tag {F.Day}","");
        SearchField("bed.question",225,110,655,plantQuestion,AskPlant,BedQuestion(a.Crop));
        TabButton(899,110,137,39,"Blätter",()=>AskPlant(BedQuestion(a.Crop)),topic==BedTopic.Symptoms,size:17);
        TabButton(1046,110,137,39,"Wasser",()=>AskPlant("Muss ich heute gießen?"),topic==BedTopic.Water,size:17);
        TabButton(1193,110,134,39,"Zuletzt",()=>AskPlant("Wann habe ich zuletzt gegossen?"),topic==BedTopic.Care,size:17);
        var reply=a.Explain(topic);
        if(quantityInQuestion){
            string answer=a.Missing==a.Dose?"Ja, damit erreicht das Beet die Mindestfeuchte.":
                $"Das ist eine Teilgabe. Danach fehlen noch {L(a.Missing-a.Dose)}.";
            reply=new($"Reichen {L(a.Dose)}?",a.CanPour?answer+" "+a.Outlook:a.Block,
                a.CanPour?"Die Vorschau rechts zeigt die gewählte Menge. Erst nach deiner Bestätigung wird gegossen.":a.Next);
        }
        T("Am Beet gemessen",225,203,540,23,Green,false,true);
        var facts=a.Observation.Split('\n');
        T(facts[0],225,250,560,18,Ink);
        T(facts[1],225,283,560,18,Ink);
        T("Letzte Pflege   ·   "+a.LastCare,225,323,560,18,Fade);
        T(reply.Heading,225,384,540,23,Green,false,true);
        Hint(reply.Finding,225,429,532,Ink,19,27);
        Hint(reply.Action,225,557,532,Green,19,27);
        DrawLine(new(795,190),new(795,645),Line,1.5f);
        var p=a.Water;
        T(a.Missing>0?"Wasser dosieren":"Wasser und nächste Arbeit",831,203,537,23,Green,false,true);
        T($"Kanne {L(S.Water.Can)}   ·   Brunnen {L(S.Water.Well)}   ·   Tonne {L(S.Water.Reserve)}",831,250,532,19,Ink);
        string? blocked=a.CanPour?null:a.Block;
        if(a.Missing>0){
            bool valid=MeasureField("bed.dose",831,281,522,Math.Max(.01m,a.Dose),.01m,a.Missing,
                Unit.Litre,Set,"Wassermenge für dieses Beet.");
            if(!valid){blocked="Bitte eine gültige Menge mit bis zu zwei Dezimalstellen eingeben.";ForgetOpinion();careFocus="";}
            if(quantityError!="")blocked=quantityError+" Ändere die Frage oder stelle die Menge selbst ein.";
            if(topic==BedTopic.OtherCrop)blocked="Wähle die passende Pflanze oder klicke oben auf „Wasser“ für dieses Beet.";
            var brief=PourBrief(a,blocked);
            Brief("Gießen bestätigen",brief);
            if(blocked==null){
                T($"Feuchte   {Measures.Show(p.Before,Unit.Percent)}   →   {Measures.Show(p.After,Unit.Percent)}",831,371,516,21,Green,false,true);
                Meter(831,395,512,(double)p.After/100d,Green);
            }
            // Am Auslöser: Verbrauch, Wirkung, Bedarf gegen Vorrat und der Weg aus einer Sperre.
            BriefLines(brief with{For=null},831,blocked==null?441:377,519,17,24);
            ConfirmButton(831,588,519,52,careFocus=="water"?"Empfohlene Menge bestätigen":"Gießen bestätigen",()=>{
                if(InvalidAmount("bed.dose")||quantityError!=""||a!=bedDraft||topic==BedTopic.OtherCrop)return;
                if(App.Act(V.ConfirmPour(a)))App.Open("");else OpenCounsel(place);
            },blocked:blocked,control:"Gießen bestätigen");
        }else{
            T(a.Block,831,318,520,22,Green,false,true);
            Meter(831,358,510,(double)p.Before/100d,Green);
            if(a.FollowUp is {} work&&topic!=BedTopic.OtherCrop){
                T(Valley.Label(work.Tool)+"   ·   keine Kaufkosten",831,405,518,19,Green,false,true);
                Hint(work.Description,831,448,512,Ink,19,26);
                if(work.Block!="")Hint(work.Block,831,552,514,Rust,17,22);
                ConfirmButton(831,594,519,48,Valley.Label(work.Tool)+" bestätigen",()=>{
                    if(a!=bedDraft||topic==BedTopic.OtherCrop)return;
                    if(App.Act(V.ConfirmBedWork(a)))App.Open("");else OpenCounsel(place);
                },blocked:work.Block==""?null:work.Block,control:"Beetarbeit bestätigen");
            }else Hint("Kanne und Brunnen bleiben unverändert. Im Pflanzenverlauf kannst du frühere Belastungen und die Blattgesundheit prüfen.",831,414,500,Ink,19,27);
        }
        DrawLine(new(225,671),new(1370,671),Line,1.5f);
        T(opinionText==""?"Direkt am Beet berechnet · der lokale Modellrat ist optional.":opinionText,225,706,1130,18,Fade);
        // Die lokale Anfrage läuft im Hintergrund. Solange zeigt die Schaltfläche Verarbeitung und nimmt keine zweite an.
        if(opinionJob!=null)Busy("Lokalen Rat fragen");
        Button(225,751,240,49,"Lokalen Rat fragen",()=>RequestOpinion(new("botany.bed",0,a.Id,Grade:(int)topic,Ask:a.Dose),x=>careFocus=x.Id),
            enabled:quantityError==""&&!InvalidAmount("bed.dose")&&topic is not (BedTopic.Unknown or BedTopic.OtherCrop));
        // Eine Empfehlung des lokalen Rats lenkt die Aufmerksamkeit, sie wählt nichts aus.
        if(careFocus is "site" or "history")Attend(careFocus=="site"?"Standort":"Verlauf und Pflege");
        Button(479,751,170,49,"Standort",()=>Back(0));
        Button(663,751,239,49,"Verlauf und Pflege",()=>Back(1));
        Button(916,751,232,49,"Pflanze ansehen",()=>App.Inspect(place.Id,true));
        CancelButton(1162,751,188,49,"Abbrechen",()=>App.Open(""),control:"Beetrat schließen");
    }
}
