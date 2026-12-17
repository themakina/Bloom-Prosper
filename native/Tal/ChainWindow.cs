using Bloom;
using Godot;
namespace Tal;

// Wirkungsketten im Hofbuch. Das Fenster liest die gewählte Kette aus dem laufenden Spielstand und rechnet
// selbst nichts. Lieferung, Drainage, Vlies und Regeln laufen über die Befehle des Kerns. Jede Vorschau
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
    static readonly string[] wetRuleNotes=[
        "Der Verlauf wird gezählt, hat aber keine Folgen für Hof und Markt.",
        "Milde Folgen für nasse Beete und Preise. Kein Haushalt verliert Vertrauen.",
        "Deutliche Folgen. Fäulnis kostet früher Stück, leer ausgehen kostet etwas Vertrauen.",
        "Harte Folgen. Schon eine Nacht im Wasser mindert die Güte."
    ];
    static readonly string[] wetRuleBriefs=[
        "Verlauf wird gezählt, bleibt aber ohne Folgen.",
        "Milde Folgen. Kein Haushalt verliert Vertrauen.",
        "Deutliche Folgen. Leer ausgehen kostet Vertrauen.",
        "Harte Folgen für Ernte, Preise und Vertrauen."
    ];
    static readonly string[] frostRuleNotes=[
        "Der Verlauf wird gezählt, hat aber keine Folgen für Hof und Markt.",
        "Milde Folgen für junge Kulturen, Apfelblüten und Preise. Kein Haushalt verliert Vertrauen.",
        "Deutliche Folgen. Erfrorene Triebe kosten früher Stück, leer ausgehen kostet etwas Vertrauen.",
        "Harte Folgen. Schon eine Frostnacht kostet Stück, Apfelblüten mehr Früchte."
    ];
    static readonly string[] frostRuleBriefs=[
        "Verlauf wird gezählt, bleibt aber ohne Folgen.",
        "Milde Folgen. Kein Haushalt verliert Vertrauen.",
        "Deutliche Folgen. Leer ausgehen kostet Vertrauen.",
        "Harte Folgen für Ernte, Äpfel und Vertrauen."
    ];
    // Die gezeigte Kette (drought, wet oder frost) und ihr gewähltes Glied.
    string chainName="drought",chainKey="weather";
    int chainLitres=1,chainBeds=1;
    // Ein geprüftes, noch nicht gebuchtes Angebot für eine Drainage oder für Vlies.
    DrainageOffer? drainReview;
    FleeceOffer? fleeceReview;
    // Ein geprüftes Angebot für Hagelnetze und die gewählte Zahl der Beete auf dem Reiter Starkregen.
    HailNetOffer? netReview;
    int netBeds=1;
    // Eigene Seite im Hofbuch. Die Nummern 1 bis 5 gehören Zeitvergleich, Nacht, Hofkasse, Beetvergleich und Chronik.
    internal const int ChainTab=6;
    internal string ChainFocus=>chainKey;
    internal string ChainName=>chainName;
    internal int ChainLitres=>chainLitres;
    internal int ChainBeds=>chainBeds;
    internal int NetBeds=>netBeds;
    internal bool DrainReviewing=>drainReview!=null;
    internal bool FleeceReviewing=>fleeceReview!=null;
    internal bool NetReviewing=>netReview!=null;

    // Ohne Vorgabe öffnet die Kette, deren Lage der Talbote zuerst nennt, und darin das auffälligste Glied.
    // Bei ruhiger Lage ist das die Trockenheit mit ihrem ersten Glied.
    internal void OpenChain(string key="",string chain="")
    {
        OpenReview(ChainTab);
        string pick=chain is "drought" or "wet" or "frost" or "heat" or "downpour"?chain:V.LeadingChain;
        // Ein Glied, das nur eine andere Kette kennt, bestimmt die Kette.
        if(chain==""&&key!=""&&V.Chain(pick).Links.All(l=>l.Key!=key)&&V.Chains().FirstOrDefault(c=>c.Links.Any(l=>l.Key==key)) is {} other)pick=other.Key;
        ShowChain(pick,key);
    }
    void ShowChain(string name,string key="")
    {
        chainName=name;drainReview=null;fleeceReview=null;netReview=null;
        netBeds=Math.Clamp(V.HailBare,1,Math.Max(1,V.HailNetOffer(1).Room));
        var links=V.Chain(name).Links;
        chainKey=links.Any(l=>l.Key==key)?key:links.OrderByDescending(l=>l.Level).First().Key;
        var (need,supply)=V.WaterBalance;
        int room=V.WaterOffer(1).Room;
        // Vorschlag: die Menge, die den Beeten jetzt fehlt, sonst ein kleiner Vorrat.
        chainLitres=Math.Clamp(need>supply?(int)Math.Ceiling(need-supply):5,1,Math.Max(1,room));
        // Vorschlag: so viele Beete, wie jetzt ohne Drainage im Wasser stehen oder heute Nacht ohne Vlies erfrieren,
        // mindestens eines.
        chainBeds=name=="frost"?Math.Clamp(F.Tiles.Count(t=>V.FrostThreat(t)&&!V.Fleeced(t.Id)),1,Math.Max(1,V.FleeceOffer(1).Room)):
            Math.Clamp(F.Tiles.Count(t=>V.Waterlogged(t)&&!V.Drained(t.Id)),1,Math.Max(1,V.DrainOffer(1).Room));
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
        // Das Beet mit den meisten Fäulnisnächten, sonst das Beet, das zuerst Wasser staut.
        "soggy"=>("Pflanzenverlauf öffnen",()=>{
            var bed=F.Tiles.Where(t=>t.Crop!=""&&V.By(t.Id)?.Kind=="bed").OrderByDescending(t=>V.History(t)?.Rot??0)
                .ThenBy(t=>V.DrainageOf(t)).ThenBy(t=>t.Id).FirstOrDefault();
            OpenNature(bed==null?null:V.By(bed.Id));climateTab=1;
        }),
        // Das Beet mit den meisten Hagelschlägen dieser Runde.
        "hail"=>("Pflanzenverlauf öffnen",()=>{
            var bed=F.Tiles.Where(t=>t.Crop!=""&&V.By(t.Id)?.Kind=="bed").OrderByDescending(t=>V.History(t)?.Hail??0).ThenBy(t=>t.Id).FirstOrDefault();
            OpenNature(bed==null?null:V.By(bed.Id));climateTab=1;
        }),
        // Das Beet mit den meisten Frostnächten, sonst das Beet, das heute Nacht erfriert.
        "frost"=>("Pflanzenverlauf öffnen",()=>{
            var bed=F.Tiles.Where(t=>t.Crop!=""&&V.By(t.Id)?.Kind=="bed").OrderByDescending(t=>V.History(t)?.Frost??0)
                .ThenByDescending(t=>V.FrostThreat(t)).ThenByDescending(t=>Valley.FrostLimit(t.Crop)).ThenBy(t=>t.Id).FirstOrDefault();
            OpenNature(bed==null?null:V.By(bed.Id));climateTab=1;
        }),
        "harvest"=>("Ernten",()=>App.SwitchTool("harvest")),
        "buyers"=>("Haushalte öffnen",()=>OpenFreight(4)),
        "market"=>("Handel öffnen",()=>App.Open("shop")),
        "cold"=>("Kühlraum öffnen",()=>OpenFreight(1)),
        "history"=>("Zeitvergleich öffnen",()=>reviewTab=1),
        _=>null
    };

    void ChainWindow()
    {
        bool wet=chainName=="wet",frost=chainName=="frost",heat=chainName=="heat",downpour=chainName=="downpour";
        var chain=V.Chain(chainName);
        var links=chain.Links;
        int index=Math.Max(0,links.ToList().FindIndex(l=>l.Key==chainKey));
        var focus=links[index];
        Modal(133,65,1334,746,$"{S.Village}    /    Tag {F.Day}    /    {Euro.Show(F.Money)}","Wirkungskette");
        // Fünf Ketten in einem Fenster, je eine Seite. Die gewählte bleibt, bis das Fenster neu geöffnet wird.
        // Die Reiter sind so breit wie ihr Name, damit Zeitvergleich, Tagesbuch und Talbote daneben Platz haben.
        TabButton(413,111,120,43,"Trockenheit",()=>ShowChain("drought"),!wet&&!frost&&!heat&&!downpour,size:16,control:"Kette Trockenheit",
            advice:"Tage ohne Niederschlag, Brunnen, Trockenstress und knappe Ware.");
        TabButton(539,111,114,43,"Dauerregen",()=>ShowChain("wet"),wet,size:16,control:"Kette Dauerregen",
            advice:"Nässe im Boden, Staunässe, Fäulnis und knappe verderbliche Ware.");
        TabButton(659,111,104,43,"Spätfrost",()=>ShowChain("frost"),frost,size:16,control:"Kette Spätfrost",
            advice:"Frostnächte im Frühling, erfrorene Triebe und Blüten, Vlies und knappe junge Ware.");
        TabButton(769,111,78,43,"Hitze",()=>ShowChain("heat"),heat,size:16,control:"Kette Hitze",
            advice:"Heiße Tage am Hof, Verdunstung, Bodenfeuchte, Wasserbedarf und Hitzelast der Kulturen.");
        TabButton(853,111,114,43,"Starkregen",()=>ShowChain("downpour"),downpour,size:16,control:"Kette Starkregen",
            advice:"Gewitterguss und Hagel nach heißen Tagen, Vorwarnung am Vortag, Wasser in den Beeten, Drainage und Hagelschaden.");
        LinkButton(979,111,134,43,"Zeitvergleich",()=>reviewTab=1);
        LinkButton(1121,111,112,43,"Tagesbuch",()=>reviewTab=0);
        LinkButton(1241,111,144,43,"Der Talbote",()=>App.Open("paper"));
        // Heißt die laufende Stufe wie die Kette, steht der Name nur einmal da.
        T(chain.State.StartsWith(chain.Title,StringComparison.Ordinal)?chain.State.Replace(" · ","   ·   "):chain.Title+"   ·   "+chain.State,163,198,600,23,Ink,false,true);
        T("Jedes Glied wirkt auf das nächste. Wähle eines für Ursache und Rat.",777,198,660,16,Fade,false,false,true);

        // Zwölf Glieder in vier Spalten. Die Nummern geben die Reihenfolge der Wirkung an.
        for(int i=0;i<links.Count;i++){
            var link=links[i];
            int col=i%4,row=i/4;
            float x=163+col*217,y=222+row*130;
            bool chosen=i==index;
            string key=link.Key;
            var fg=RowCard(new(x,y,207,122),"Glied "+(i+1),()=>{chainKey=key;drainReview=null;fleeceReview=null;netReview=null;},chosen,tip:link.Value,radius:12);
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

        // Rechts steht das gewählte Glied oder, nach „Prüfen“, das Angebot für Drainage oder Vlies.
        if((wet||downpour)&&drainReview is {} order)DrainReview(order);
        else if(downpour&&netReview is {} net)NetReview(net);
        else if(frost&&fleeceReview is {} quote)FleeceReview(quote);
        else ChainDetail(focus,index,links.Count);
        if(frost)FrostStrips(focus);else if(wet||downpour)WetStrips(focus);else DryStrips(focus);
    }

    // Das gewählte Glied mit vollem Wert, Ursache, Rat und dem Ort zum Eingreifen.
    void ChainDetail(ChainLink focus,int index,int count)
    {
        Box(1040,222,397,573,Deep,16);
        Frame(new(1040,222,397,573),Line,16);
        T($"GLIED {index+1} VON {count}   ·   {chainLevels[focus.Level].ToUpperInvariant()}",1062,250,353,14,ChainTint(focus.Level));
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
    }

    // Vor der Buchung: welche Beete, was sich für sie ändert, Preis und Restkasse. Gleiche Beete stehen
    // in einer Zeile. Ändern sich Beete oder Kasse, gilt das Angebot nicht mehr.
    void DrainReview(DrainageOffer order)
    {
        bool current=V.DrainOffer(order.Beds) is {Ok:true} now&&now==order;
        Box(1040,222,397,573,Deep,16);
        Frame(new(1040,222,397,573),Ochre,16,2);
        T("DRAINAGE PRÜFEN",1062,250,353,14,Mint);
        T($"{(order.Beds==1?"1 Beet":$"{order.Beds} Beete")}   ·   {Euro.Show(order.Cost)}",1062,284,353,24,Milk,false,true);
        var rows=order.Sites.Select(id=>F.Find(id)).Where(t=>t!=null)
            .Select(t=>(Name:(t!.Crop==""?"Leeres Beet":Valley.Content.Goods[t.Crop].Name)+" auf "+V.BedSoil(t)+(V.Sunken(t)?" in einer Senke":""),Now:V.DrainageOf(t)))
            .GroupBy(r=>r).Select(g=>(g.Key.Name,g.Key.Now,Count:g.Count())).ToList();
        float y=334;
        foreach(var row in rows.Take(4)){
            T($"{row.Count} ×   {row.Name}",1062,y,353,16,Milk);
            T($"Staut {Valley.ToleranceName(row.Now)}, danach {Valley.ToleranceName(Math.Min(3,row.Now+2))}",1062,y+21,353,14,Sub);
            y+=52;
        }
        if(rows.Count>4){
            int rest=rows.Skip(4).Sum(r=>r.Count);
            T(rest==1?"und 1 weiteres Beet":$"und {rest} weitere Beete",1062,y,353,15,Sub);
        }
        Paragraph("Die Drainage wird einmal bezahlt und bleibt, solange das Beet besteht. Gebucht wird sie unter „Drainage“ im Hofbuch.",1062,590,353,Sub,3,15,20);
        if(current)T($"Restkasse   {Euro.Show(F.Money-order.Cost)}",1062,668,353,17,Mint);
        else T("Beete oder Kasse geändert. Wähle erneut.",1062,668,353,16,Warning);
        // Bestätigen ist hier die einzige Haupthandlung des Fensters.
        CancelButton(1062,689,353,44,"Abbrechen",()=>drainReview=null,size:17,control:"Drainage abbrechen");
        ConfirmButton(1062,741,353,44,"Für "+Euro.Show(order.Cost)+" legen",()=>{
            drainReview=null;
            if(App.Act(V.ConfirmDrainage(order),true))chainBeds=1;
        },false,current,size:17,control:"Drainage bestätigen");
    }

    // Eingreifen bei Trockenheit: Wasser liefern lassen und die Stärke der Folgen wählen.
    void DryStrips(ChainLink focus)
    {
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

    // Eingreifen bei Nässe: Drainage legen und die Stärke der Folgen wählen.
    void WetStrips(ChainLink focus)
    {
        int room=V.DrainOffer(1).Room,most=Math.Max(1,room);
        chainBeds=Math.Clamp(chainBeds,1,most);
        var offer=V.DrainOffer(chainBeds);
        int soggy=F.Tiles.Count(t=>V.Waterlogged(t));
        bool marked=focus.Key=="drain",reviewing=drainReview!=null||netReview!=null,storm=chainName=="downpour";
        // Eine Haupthandlung je Fenster wie bei der Trockenheit: der Weg des gewählten Glieds, beim Glied
        // Entwässerung „Prüfen“, auf dem Reiter Starkregen beim Glied Hagelschlag das Hagelnetz. Während der
        // Prüfung führt allein das Bestätigen rechts.
        var go=ChainAction(focus);
        bool netting=storm&&focus.Key=="hail"&&!reviewing&&V.HailNetOffer(netBeds).Ok;
        bool lay=offer.Ok&&!reviewing&&!netting&&(marked||go==null);
        if(!reviewing&&go is {} way)Button(1062,741,353,44,way.Label+"   ›",way.Run,!lay&&!netting,size:17,control:"Kette handeln");
        Box(163,612,858,56,Deep,10);
        if(marked||reviewing)Frame(new(163,612,858,56),Ochre,10,2);
        T("DRAINAGE",181,630,440,14,Mint);
        T(room>0?$"{(room==1?"1 Beet":$"{room} Beete")} ohne Drainage   ·   {Euro.Show(WetLedger.Fee)} je Beet   ·   {soggy} im Wasser":offer.Reason,
            181,652,440,16,Milk);
        Button(634,620,40,40,"−",()=>{chainBeds=Math.Max(1,chainBeds-1);drainReview=null;},
            blocked:room==0?offer.Reason:chainBeds>1?null:"Mindestens ein Beet wählen.",control:"Drainage weniger");
        T(room>0?$"{(chainBeds==1?"1 Beet":$"{chainBeds} Beete")}   ·   {Euro.Show(offer.Cost)}":"—",678,640,134,17,Milk,true);
        Button(816,620,40,40,"+",()=>{chainBeds=Math.Min(most,chainBeds+1);drainReview=null;},
            blocked:room==0?offer.Reason:chainBeds<most?null:"Mehr Beete ohne Drainage gibt es nicht.",control:"Drainage mehr");
        Button(866,620,145,40,"Prüfen",()=>{netReview=null;drainReview=offer;},
            blocked:offer.Ok?null:offer.Reason,primary:lay,size:16,control:"Drainage legen");

        int rule=V.WetRule;
        Box(163,676,858,56,Deep,10);
        T("REGEL DAUERREGEN",181,694,395,14,Mint);
        T(wetRuleBriefs[rule],181,716,395,16,Milk);
        for(int k=0;k<4;k++){
            int level=k;
            ChoiceButton(591+105*k,684,100,40,Valley.DryRuleNames[k],()=>{drainReview=null;netReview=null;App.Act(V.SetWetRule(level));},level==rule,size:16,
                control:"Dauerregen "+Valley.DryRuleNames[k],advice:wetRuleNotes[k]);
        }

        // Auf dem Reiter Starkregen steht statt des letzten Dauerregens das Hagelnetz.
        if(storm){NetStrip(focus.Key=="hail",netting);return;}
        var past=V.WetHistory;
        if(past.Count==0){
            T("NOCH KEIN ABGESCHLOSSENER DAUERREGEN",181,750,830,14,Mint);
            T("Nach dem ersten Dauerregen steht hier, was die Nässe den Hof gekostet und was sie eingebracht hat.",181,773,830,16,Sub);
        }else{
            var e=past[0];
            T($"LETZTER DAUERREGEN   ·   {past.Count} IM HOFBUCH",181,750,830,14,Mint);
            T($"Tag {e.Start} bis {e.Start+e.Days-1}   ·   {Valley.WetStageName(e.Peak)}   ·   verderbliche Ware im Tal bis {100-e.Shortage} %",181,771,830,16,Milk);
            T($"{e.Rot} {(e.Rot==1?"Fäulnisnacht":"Fäulnisnächte")}   ·   Tagesergebnis {Cash(e.During)} statt {Cash(e.Before)} in der Woche davor",181,790,830,15,Sub);
        }
    }
    // Hagelnetze spannen: Zahl der Beete wählen und prüfen. Das gefährdetste Beet kommt zuerst.
    void NetStrip(bool marked,bool primary)
    {
        int room=V.HailNetOffer(1).Room,most=Math.Max(1,room);
        netBeds=Math.Clamp(netBeds,1,most);
        var offer=V.HailNetOffer(netBeds);
        Box(163,740,858,56,Deep,10);
        if(marked||netReview!=null)Frame(new(163,740,858,56),Ochre,10,2);
        T("HAGELNETZ",181,758,440,14,Mint);
        T(room>0?$"{(room==1?"1 Beet":$"{room} Beete")} ohne Netz   ·   {Euro.Show(DownpourLedger.Fee)} je Beet   ·   {V.HailBare} bepflanzt":offer.Reason,
            181,780,440,16,Milk);
        Button(634,748,40,40,"−",()=>{netBeds=Math.Max(1,netBeds-1);netReview=null;},
            blocked:room==0?offer.Reason:netBeds>1?null:"Mindestens ein Beet wählen.",control:"Hagelnetz weniger");
        T(room>0?$"{(netBeds==1?"1 Beet":$"{netBeds} Beete")}   ·   {Euro.Show(offer.Cost)}":"—",678,768,134,17,Milk,true);
        Button(816,748,40,40,"+",()=>{netBeds=Math.Min(most,netBeds+1);netReview=null;},
            blocked:room==0?offer.Reason:netBeds<most?null:"Mehr Freilandbeete ohne Netz gibt es nicht.",control:"Hagelnetz mehr");
        Button(866,748,145,40,"Prüfen",()=>{drainReview=null;netReview=offer;},
            blocked:offer.Ok?null:offer.Reason,primary:primary,size:16,control:"Hagelnetz spannen");
    }

    static string HailRiskText((int Missing,int Grade) risk)=>risk.Missing>0?$"{risk.Missing} Stück"+(risk.Grade<0?" und eine Güteklasse":""):
        risk.Grade<0?"eine Güteklasse":"nichts";

    // Vor der Buchung: welche Beete, was ein Hagel sie ohne Netz kostet, Preis und Restkasse.
    void NetReview(HailNetOffer order)
    {
        bool current=V.HailNetOffer(order.Beds) is {Ok:true} now&&now==order;
        Box(1040,222,397,573,Deep,16);
        Frame(new(1040,222,397,573),Ochre,16,2);
        T("HAGELNETZ PRÜFEN",1062,250,353,14,Mint);
        T($"{(order.Beds==1?"1 Beet":$"{order.Beds} Beete")}   ·   {Euro.Show(order.Cost)}",1062,284,353,24,Milk,false,true);
        var rows=order.Sites.Select(id=>F.Find(id)).Where(t=>t!=null)
            .Select(t=>(Name:t!.Crop==""?"Leeres Beet":Valley.Content.Goods[t.Crop].Name,Risk:V.HailRisk(t)))
            .GroupBy(r=>r).Select(g=>(g.Key.Name,g.Key.Risk,Count:g.Count())).ToList();
        float y=334;
        foreach(var row in rows.Take(4)){
            T($"{row.Count} ×   {row.Name}",1062,y,353,16,Milk);
            T(row.Name=="Leeres Beet"?"Schützt die nächste Aussaat":$"Ein Hagel kostet ohne Netz {HailRiskText(row.Risk)}",1062,y+21,353,14,Sub);
            y+=52;
        }
        if(rows.Count>4){
            int rest=rows.Skip(4).Sum(r=>r.Count);
            T(rest==1?"und 1 weiteres Beet":$"und {rest} weitere Beete",1062,y,353,15,Sub);
        }
        Paragraph("Das Netz wird einmal bezahlt und bleibt, solange das Beet besteht. Gebucht wird es unter „Hagelnetz“ im Hofbuch.",1062,590,353,Sub,3,15,20);
        if(current)T($"Restkasse   {Euro.Show(F.Money-order.Cost)}",1062,668,353,17,Mint);
        else T("Beete oder Kasse geändert. Wähle erneut.",1062,668,353,16,Warning);
        CancelButton(1062,689,353,44,"Abbrechen",()=>netReview=null,size:17,control:"Hagelnetz abbrechen");
        ConfirmButton(1062,741,353,44,"Für "+Euro.Show(order.Cost)+" spannen",()=>{
            netReview=null;
            if(App.Act(V.ConfirmHailNet(order),true))netBeds=1;
        },false,current,size:17,control:"Hagelnetz bestätigen");
    }

    // Vor der Buchung: welche Beete, wie kalt ihre Nacht heute ohne und mit Vlies wird, Preis und Restkasse.
    // Ändern sich Beete oder Kasse, gilt das Angebot nicht mehr.
    void FleeceReview(FleeceOffer order)
    {
        bool current=V.FleeceOffer(order.Beds) is {Ok:true} now&&now==order;
        Box(1040,222,397,573,Deep,16);
        Frame(new(1040,222,397,573),Ochre,16,2);
        T("VLIES PRÜFEN",1062,250,353,14,Mint);
        T($"{(order.Beds==1?"1 Beet":$"{order.Beds} Beete")}   ·   {Euro.Show(order.Cost)}",1062,284,353,24,Milk,false,true);
        var rows=order.Sites.Select(id=>F.Find(id)).Where(t=>t!=null)
            .Select(t=>(Name:t!.Crop==""?"Leeres Beet":Valley.Content.Goods[t.Crop].Name,Limit:t.Crop==""?0:Valley.FrostLimit(t.Crop),Night:V.BedNight(t)))
            .GroupBy(r=>r).Select(g=>(g.Key.Name,g.Key.Limit,g.Key.Night,Count:g.Count())).ToList();
        float y=334;
        foreach(var row in rows.Take(4)){
            T($"{row.Count} ×   {row.Name}",1062,y,353,16,Milk);
            T((row.Name=="Leeres Beet"?"":$"Erfriert ab {row.Limit-1} °C   ·   ")+$"heute Nacht {row.Night} °C, mit Vlies {row.Night+FrostLedger.Cover} °C",1062,y+21,353,14,
                row.Name!="Leeres Beet"&&row.Night+FrostLedger.Cover<row.Limit?Warning:Sub);
            y+=52;
        }
        if(rows.Count>4){
            int rest=rows.Skip(4).Sum(r=>r.Count);
            T(rest==1?"und 1 weiteres Beet":$"und {rest} weitere Beete",1062,y,353,15,Sub);
        }
        Paragraph($"Vlies hält die Nacht am Beet um {FrostLedger.Cover} Grad wärmer. Bezahlt wird einmal je Frühling, gebucht unter „Vlies“ im Hofbuch.",1062,590,353,Sub,3,15,20);
        if(current)T($"Restkasse   {Euro.Show(F.Money-order.Cost)}",1062,668,353,17,Mint);
        else T("Beete oder Kasse geändert. Wähle erneut.",1062,668,353,16,Warning);
        CancelButton(1062,689,353,44,"Abbrechen",()=>fleeceReview=null,size:17,control:"Vlies abbrechen");
        ConfirmButton(1062,741,353,44,"Für "+Euro.Show(order.Cost)+" legen",()=>{
            fleeceReview=null;
            if(App.Act(V.ConfirmFleece(order),true))chainBeds=1;
        },false,current,size:17,control:"Vlies bestätigen");
    }

    // Eingreifen bei Spätfrost: Vlies legen und die Stärke der Folgen wählen.
    void FrostStrips(ChainLink focus)
    {
        int room=V.FleeceOffer(1).Room,most=Math.Max(1,room);
        chainBeds=Math.Clamp(chainBeds,1,most);
        var offer=V.FleeceOffer(chainBeds);
        int threat=F.Tiles.Count(V.FrostThreat);
        bool marked=focus.Key=="fleece",reviewing=fleeceReview!=null;
        // Eine Haupthandlung je Fenster wie bei den anderen Ketten: der Weg des gewählten Glieds, beim Glied
        // Frostschutz „Prüfen“. Während der Prüfung führt allein das Bestätigen rechts.
        var go=ChainAction(focus);
        bool lay=offer.Ok&&!reviewing&&(marked||go==null);
        if(!reviewing&&go is {} way)Button(1062,741,353,44,way.Label+"   ›",way.Run,!lay,size:17,control:"Kette handeln");
        Box(163,612,858,56,Deep,10);
        if(marked||reviewing)Frame(new(163,612,858,56),Ochre,10,2);
        T("VLIES",181,630,440,14,Mint);
        // Kurze Lage in der Zeile, die volle Begründung steht am gesperrten Feld.
        string state=room>0?$"{(room==1?"1 Beet":$"{room} Beete")} ohne Vlies   ·   {Euro.Show(FrostLedger.Fee)} je Beet   ·   {threat} gefährdet":
            V.FrostRule==0?"Regel aus   ·   Vlies hätte keine Wirkung":F.Season!=0?"Vlies liegt nur im Frühling":
            V.FrostGrace?"Erster Frühling   ·   am Beet erfriert noch nichts":offer.Reason;
        T(state,181,652,440,16,Milk);
        Button(634,620,40,40,"−",()=>{chainBeds=Math.Max(1,chainBeds-1);fleeceReview=null;},
            blocked:room==0?offer.Reason:chainBeds>1?null:"Mindestens ein Beet wählen.",control:"Vlies weniger");
        T(room>0?$"{(chainBeds==1?"1 Beet":$"{chainBeds} Beete")}   ·   {Euro.Show(offer.Cost)}":"—",678,640,134,17,Milk,true);
        Button(816,620,40,40,"+",()=>{chainBeds=Math.Min(most,chainBeds+1);fleeceReview=null;},
            blocked:room==0?offer.Reason:chainBeds<most?null:"Mehr Freilandbeete ohne Vlies gibt es nicht.",control:"Vlies mehr");
        Button(866,620,145,40,"Prüfen",()=>fleeceReview=offer,
            blocked:offer.Ok?null:offer.Reason,primary:lay,size:16,control:"Vlies legen");

        int rule=V.FrostRule;
        Box(163,676,858,56,Deep,10);
        T("REGEL SPÄTFROST",181,694,395,14,Mint);
        T(frostRuleBriefs[rule],181,716,395,16,Milk);
        for(int k=0;k<4;k++){
            int level=k;
            ChoiceButton(591+105*k,684,100,40,Valley.DryRuleNames[k],()=>{fleeceReview=null;App.Act(V.SetFrostRule(level));},level==rule,size:16,
                control:"Spätfrost "+Valley.DryRuleNames[k],advice:frostRuleNotes[k]);
        }

        var past=V.FrostHistory;
        if(past.Count==0){
            T("NOCH KEIN FRÜHLING MIT SPÄTFROST",181,750,830,14,Mint);
            T("Nach dem ersten Frühling mit Spätfrost steht hier, was der Frost den Hof gekostet und was er eingebracht hat.",181,773,830,16,Sub);
        }else{
            var e=past[0];
            T($"LETZTER FRÜHLING MIT SPÄTFROST   ·   {past.Count} IM HOFBUCH",181,750,830,14,Mint);
            T($"Ab Tag {e.Start}   ·   {e.Nights} {(e.Nights==1?"Frostnacht":"Frostnächte")} bis {e.Low} °C   ·   {Valley.FrostStageName(e.Peak)}   ·   frostempfindliche Ware im Tal bis {100-e.Shortage} %",181,771,830,16,Milk);
            T($"{e.Bitten} {(e.Bitten==1?"Frostnacht":"Frostnächte")} am Beet   ·   Tagesergebnis {Cash(e.During)} statt {Cash(e.Before)} in der Woche davor",181,790,830,15,Sub);
        }
    }
}
