using Bloom;
using Godot;
namespace Tal;

// Wirkungskette im Hofbuch. Das Fenster liest die Kette aus dem laufenden Spielstand und rechnet
// selbst nichts. Lieferung und Regel laufen über die Befehle des Kerns. Die Vorschau der Lieferung
// stammt aus derselben Funktion wie die Buchung.
public partial class Hud
{
    static readonly string[] chainLevels=["ruhig","spürbar","deutlich","stark"];
    static readonly string[] dryRuleNotes=[
        "Der Verlauf wird gezählt, hat aber keine Folgen für Hof und Markt.",
        "Milde Folgen für Brunnen, Ernte und Preise. Kein Haushalt verliert Vertrauen.",
        "Deutliche Folgen. Wer in der Knappheit leer ausgeht, verliert etwas Vertrauen.",
        "Harte Folgen für Brunnen, Ernte, Preise und Vertrauen."
    ];
    static readonly string[] dryRuleBriefs=[
        "Verlauf wird gezählt, bleibt aber ohne Folgen.",
        "Milde Folgen. Kein Haushalt verliert Vertrauen.",
        "Deutliche Folgen. Leer ausgehen kostet Vertrauen.",
        "Harte Folgen für Brunnen, Ernte und Vertrauen."
    ];
    string chainKey="weather";
    int chainLitres=1;
    // Eigene Seite im Hofbuch. Die Nummern 1 bis 5 gehören Zeitvergleich, Nacht, Hofkasse, Beetvergleich und Chronik.
    internal const int ChainTab=6;
    internal string ChainFocus=>chainKey;
    internal int ChainLitres=>chainLitres;

    // Ohne Vorgabe öffnet das auffälligste Glied, bei ruhiger Lage das erste.
    internal void OpenChain(string key="")
    {
        OpenReview(ChainTab);
        var links=V.DroughtChain().Links;
        chainKey=links.Any(l=>l.Key==key)?key:links.OrderByDescending(l=>l.Level).First().Key;
        var (need,supply)=V.WaterBalance;
        int room=V.WaterOffer(1).Room;
        // Vorschlag: die Menge, die den Beeten jetzt fehlt, sonst ein kleiner Vorrat.
        chainLitres=Math.Clamp(need>supply?(int)Math.Ceiling(need-supply):5,1,Math.Max(1,room));
    }

    Color ChainTint(int level)=>level switch{0=>Mint,1=>Ochre,2=>Warning,_=>Fault};
    // Zeilenzahl nach derselben Regel wie Paragraph.
    int WrappedLines(string text,float width,int size){
        int lines=1;string row="";
        foreach(var word in text.Split(' ',StringSplitOptions.RemoveEmptyEntries)){
            string next=row==""?word:row+" "+word;
            if(row!=""&&Body.GetStringSize(next,fontSize:size).X>width){lines++;row=word;}
            else row=next;
        }
        return lines;
    }

    // Sechzehn Zeilen teilen sich Wert, Ursache und Rat. Der Wert steht bis zu sechs Zeilen lang
    // ungekürzt, der Rat bis zu fünf, die Ursache erhält den Rest.
    (int Value,int Cause,int Advice) ChainLines(ChainLink link){
        int value=Math.Min(6,WrappedLines(link.Value,353,16)),advice=Math.Min(5,WrappedLines(link.Advice,353,16));
        return (value,16-value-advice,advice);
    }
    // Wahr, wenn kein Abschnitt des Glieds gekürzt wird.
    internal bool ChainFits(ChainLink link){
        var room=ChainLines(link);
        return WrappedLines(link.Value,353,16)<=room.Value&&WrappedLines(link.Cause,353,16)<=room.Cause&&WrappedLines(link.Advice,353,16)<=room.Advice;
    }

    (string Label,Action Run)? ChainAction(ChainLink link)=>link.Action switch{
        "paper"=>("Talbote lesen",()=>App.Open("paper")),
        "build_pump"=>("Regenstation planen",()=>Launch("pump")),
        "station"=>("Zur Regenstation",()=>Launch("pump")),
        "book"=>("Pflanzenbuch öffnen",()=>Launch("book")),
        "delivery" or "water"=>("Gießen",()=>App.SwitchTool("water")),
        "nature"=>("Pflanzenverlauf öffnen",()=>{
            var bed=F.Tiles.Where(t=>t.Crop!="").OrderByDescending(t=>V.History(t)?.Thirst??0).ThenBy(t=>t.Id).FirstOrDefault();
            OpenNature(bed==null?null:V.By(bed.Id));climateTab=1;
        }),
        "buyers"=>("Haushalte öffnen",()=>OpenFreight(4)),
        "market"=>("Handel öffnen",()=>App.Open("shop")),
        "history"=>("Zeitvergleich öffnen",()=>reviewTab=1),
        _=>null
    };

    void ChainWindow()
    {
        var chain=V.DroughtChain();
        var links=chain.Links;
        int index=Math.Max(0,links.ToList().FindIndex(l=>l.Key==chainKey));
        var focus=links[index];
        Modal(133,65,1334,746,$"{S.Village}    /    Tag {F.Day}    /    {Euro.Show(F.Money)}","Wirkungskette");
        Button(713,111,209,43,"Zeitvergleich",()=>reviewTab=1);
        Button(935,111,194,43,"Tagesbuch",()=>reviewTab=0);
        Button(1142,111,201,43,"Der Talbote",()=>App.Open("paper"));
        T(chain.Title+"   ·   "+chain.State,163,198,600,23,Ink,false,true);
        T("Jedes Glied wirkt auf das nächste. Wähle eines für Ursache und Rat.",777,198,660,16,Fade,false,false,true);

        // Zwölf Glieder in vier Spalten. Die Nummern geben die Reihenfolge der Wirkung an.
        for(int i=0;i<links.Count;i++){
            var link=links[i];
            int col=i%4,row=i/4;
            float x=163+col*217,y=222+row*130;
            bool chosen=i==index;
            string key=link.Key;
            var fg=ActionFace(new(x,y,207,122),"Glied "+(i+1),()=>chainKey=key,chosen,tip:link.Value,radius:12);
            // Auf der gewählten Karte trägt die Auswahlmarke die Farbe, die Stufe steht dort in der Schriftfarbe der Karte.
            var tint=chosen?fg:ChainTint(link.Level);
            Box(x+9,y+12,5,98,tint,2);
            T((i+1).ToString(),x+24,y+19,40,15,fg);
            T(chainLevels[link.Level],x+70,y+19,125,14,tint,false,false,true);
            int cut=link.Title.IndexOf(' ');
            T(cut<0?link.Title:link.Title[..cut],x+24,y+45,173,16,fg);
            if(cut>=0)T(link.Title[(cut+1)..],x+24,y+65,173,16,fg);
            T(link.Figure,x+24,y+98,173,21,tint,false,true);
            if(col<3)T("›",x+205,y+61,14,17,Fade,true);
        }

        // Das gewählte Glied mit vollem Wert, Ursache, Rat und dem Ort zum Eingreifen.
        Box(1040,222,397,573,Deep,16);
        Frame(new(1040,222,397,573),Line,16);
        T($"GLIED {index+1} VON {links.Count}   ·   {chainLevels[focus.Level].ToUpperInvariant()}",1062,250,353,14,ChainTint(focus.Level));
        T(focus.Title,1062,284,353,24,Milk,false,true);
        // Die Abschnitte folgen einander ohne feste Lücken. Paragraph bricht mit derselben Schrift um.
        float line=322;
        void Section(string? caption,string text,Color color,int most){
            if(caption!=null){line+=16;T(caption,1062,line,353,14,Mint);line+=25;}
            Paragraph(text,1062,line,353,color,most,16,21);
            line+=21*Math.Min(most,WrappedLines(text,353,16));
        }
        var (valueLines,causeLines,adviceLines)=ChainLines(focus);
        Section(null,focus.Value,Milk,valueLines);
        Section("WARUM",focus.Cause,Sub,causeLines);
        Section("WAS DU TUN KANNST",focus.Advice,Sub,adviceLines);

        // Eingreifen: Wasser liefern lassen und die Stärke der Folgen wählen.
        int room=V.WaterOffer(1).Room,most=Math.Max(1,room);
        chainLitres=Math.Clamp(chainLitres,1,most);
        var offer=V.WaterOffer(chainLitres);
        bool marked=focus.Action=="delivery";
        // Eine Haupthandlung je Fenster: der Weg des gewählten Glieds. Zeigt das Glied auf die
        // Lieferung und ist sie möglich, führt stattdessen „Prüfen“.
        var go=ChainAction(focus);
        bool deliver=offer.Ok&&(marked||go==null);
        if(go is {} way)Button(1062,741,353,44,way.Label+"   ›",way.Run,!deliver,size:17,control:"Kette handeln");
        Box(163,612,858,56,Deep,10);
        if(marked)Frame(new(163,612,858,56),Ochre,10,2);
        T("WASSERLIEFERUNG",181,630,440,14,Mint);
        T(room>0?$"Heute bis {room} l lieferbar   ·   {Euro.Show(offer.Rate)} je Liter   ·   im Brunnen {Measures.Show(S.Water.Well,Unit.Litre)}":offer.Reason,
            181,652,440,16,Milk);
        Button(634,620,40,40,"−",()=>chainLitres=Math.Max(1,(chainLitres-1)/5*5),
            blocked:room==0?offer.Reason:chainLitres>1?null:"Mindestens einen Liter bestellen.",control:"Lieferung weniger");
        T(room>0?$"{chainLitres} l   ·   {Euro.Show(offer.Cost)}":"—",678,640,134,17,Milk,true);
        Button(816,620,40,40,"+",()=>chainLitres=Math.Min(most,(chainLitres/5+1)*5),
            blocked:room==0?offer.Reason:chainLitres<most?null:$"Heute sind höchstens {room} l lieferbar.",control:"Lieferung mehr");
        Button(866,620,145,40,"Prüfen",()=>CheckChainDelivery(offer),
            blocked:offer.Ok?null:offer.Reason,primary:deliver,size:16,control:"Wasser liefern");

        int rule=V.DryRule;
        Box(163,676,858,56,Deep,10);
        T("REGEL TROCKENPERIODEN",181,694,395,14,Mint);
        T(dryRuleBriefs[rule],181,716,395,16,Milk);
        for(int k=0;k<4;k++){
            int level=k;
            ChoiceButton(591+105*k,684,100,40,Valley.DryRuleNames[k],()=>App.Act(V.SetDryRule(level)),level==rule,size:16,
                control:"Trockenperioden "+Valley.DryRuleNames[k],advice:dryRuleNotes[k]);
        }

        var past=V.DryHistory;
        if(past.Count==0){
            T("NOCH KEINE ABGESCHLOSSENE TROCKENPERIODE",181,750,830,14,Mint);
            T("Nach dem ersten Regen steht hier, was die Trockenperiode den Hof gekostet und was sie eingebracht hat.",181,773,830,16,Sub);
        }else{
            var e=past[0];
            T($"LETZTE TROCKENPERIODE   ·   {past.Count} IM HOFBUCH",181,750,830,14,Mint);
            T($"Tag {e.Start} bis {e.Start+e.Days-1}   ·   {Valley.DryStageName(e.Peak)}   ·   Grundwasser bis {e.Low} %   ·   Angebot im Tal bis {100-e.Shortage} %",181,771,830,16,Milk);
            T($"Wasserlieferung {Euro.Show(e.Water)}   ·   {e.Thirst} {(e.Thirst==1?"Stressnacht":"Stressnächte")}   ·   Tagesergebnis {Cash(e.During)} statt {Cash(e.Before)} in der Woche davor",181,790,830,15,Sub);
        }
    }
}
