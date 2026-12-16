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
    static string BedQuestion(string crop)=>crop switch{
        "tomato"=>"Warum hängt meine Tomate?","lettuce"=>"Warum hängt mein Kopfsalat?",
        "pumpkin"=>"Warum hängt mein Kürbis?",_=>"Was braucht meine Pflanze?"
    };
    void OpenCounsel(Site site){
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
        Button(899,110,137,39,"Blätter",()=>AskPlant(BedQuestion(a.Crop)),topic==BedTopic.Symptoms,size:17);
        Button(1046,110,137,39,"Wasser",()=>AskPlant("Muss ich heute gießen?"),topic==BedTopic.Water,size:17);
        Button(1193,110,134,39,"Zuletzt",()=>AskPlant("Wann habe ich zuletzt gegossen?"),topic==BedTopic.Care,size:17);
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
            if(blocked==null){
                T($"Feuchte   {Measures.Show(p.Before,Unit.Percent)}   →   {Measures.Show(p.After,Unit.Percent)}",831,371,516,21,Green,false,true);
                Meter(831,395,512,(double)p.After/100d,Green);
                T(p.Draw>0?$"Am Brunnen nachfüllen   +{L(p.Draw)}":"Kein Weg zum Brunnen nötig",831,449,525,18,Fade);
                T($"Rest   ·   Kanne {L(p.CanAfter)}   ·   Brunnen {L(p.WellAfter)}",831,492,525,19,Ink);
                T(p.Short==0?"Mindestfeuchte erreicht · keine Kosten":$"Dann fehlen noch {L(p.Short)} bis zum Bedarf.",831,539,530,18,Green);
            }else Hint(blocked,831,385,525,Rust);
            Button(831,588,519,52,careFocus=="water"?"Empfohlene Menge bestätigen":"Gießen bestätigen",()=>{
                if(InvalidAmount("bed.dose")||quantityError!=""||a!=bedDraft||topic==BedTopic.OtherCrop)return;
                if(App.Act(V.ConfirmPour(a)))App.Open("");else OpenCounsel(place);
            },blocked:blocked,primary:true,control:"Gießen bestätigen");
        }else{
            T(a.Block,831,318,520,22,Green,false,true);
            Meter(831,358,510,(double)p.Before/100d,Green);
            if(a.FollowUp is {} work&&topic!=BedTopic.OtherCrop){
                T(Valley.Label(work.Tool)+"   ·   keine Kaufkosten",831,405,518,19,Green,false,true);
                Hint(work.Description,831,448,512,Ink,19,26);
                if(work.Block!="")Hint(work.Block,831,552,514,Rust,17,22);
                Button(831,594,519,48,Valley.Label(work.Tool)+" bestätigen",()=>{
                    if(a!=bedDraft||topic==BedTopic.OtherCrop)return;
                    if(App.Act(V.ConfirmBedWork(a)))App.Open("");else OpenCounsel(place);
                },primary:careFocus==work.Tool,blocked:work.Block==""?null:work.Block,control:"Beetarbeit bestätigen");
            }else Hint("Kanne und Brunnen bleiben unverändert. Im Pflanzenverlauf kannst du frühere Belastungen und die Blattgesundheit prüfen.",831,414,500,Ink,19,27);
        }
        DrawLine(new(225,671),new(1370,671),Line,1.5f);
        T(opinionText==""?"Direkt am Beet berechnet · der lokale Modellrat ist optional.":opinionText,225,706,1130,18,Fade);
        Button(225,751,240,49,"Lokalen Rat fragen",()=>RequestOpinion(new("botany.bed",0,a.Id,Grade:(int)topic,Ask:a.Dose),x=>careFocus=x.Id),
            enabled:opinionJob==null&&quantityError==""&&!InvalidAmount("bed.dose")&&topic is not (BedTopic.Unknown or BedTopic.OtherCrop));
        Button(479,751,170,49,"Standort",()=>Back(0),careFocus=="site");
        Button(663,751,239,49,"Verlauf und Pflege",()=>Back(1),careFocus=="history");
        Button(916,751,232,49,"Pflanze ansehen",()=>App.Inspect(place.Id,true));
        Button(1162,751,188,49,"Abbrechen",()=>App.Open(""),control:"Beetrat schließen");
    }
}
