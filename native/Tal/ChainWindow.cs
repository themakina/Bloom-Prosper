using Bloom;  // ↳ Importiert Bloom
using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Wirkungsketten im Hofbuch. Das Fenster liest die gewählte Kette aus dem laufenden Spielstand und rechnet
// selbst nichts. Lieferung, Drainage, Vlies und Regeln laufen über die Befehle des Kerns. Jede Vorschau
// stammt aus derselben Funktion wie die Buchung.
public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    static readonly string[] chainLevels=["ruhig","spürbar","deutlich","stark"];  // ↳ Initialisiert chainLevels mit ["ruhig","spürbar","deutlich","stark"]
    static readonly string[] dryRuleNotes=[  // ↳ Initialisiert dryRuleNotes mit [ "Der Verlauf wird gezählt, hat aber…
        "Der Verlauf wird gezählt, hat aber keine Folgen für Hof und Markt.",  // ↳ Ergänzt das Feld dryRuleNotes
        "Milde Folgen für Brunnen, Ernte und Preise. Kein Haushalt verliert Vertrauen.",  // ↳ Ergänzt das Feld dryRuleNotes
        "Deutliche Folgen. Wer in der Knappheit leer ausgeht, verliert etwas Vertrauen.",  // ↳ Ergänzt das Feld dryRuleNotes
        "Harte Folgen für Brunnen, Ernte, Preise und Vertrauen."  // ↳ Ergänzt das Feld dryRuleNotes
    ];  // ↳ Ergänzt das Feld dryRuleNotes
    static readonly string[] dryRuleBriefs=[  // ↳ Initialisiert dryRuleBriefs mit [ "Verlauf wird gezählt, bleibt aber ohne…
        "Verlauf wird gezählt, bleibt aber ohne Folgen.",  // ↳ Ergänzt das Feld dryRuleBriefs
        "Milde Folgen. Kein Haushalt verliert Vertrauen.",  // ↳ Ergänzt das Feld dryRuleBriefs
        "Deutliche Folgen. Leer ausgehen kostet Vertrauen.",  // ↳ Ergänzt das Feld dryRuleBriefs
        "Harte Folgen für Brunnen, Ernte und Vertrauen."  // ↳ Ergänzt das Feld dryRuleBriefs
    ];  // ↳ Ergänzt das Feld dryRuleBriefs
    static readonly string[] wetRuleNotes=[  // ↳ Initialisiert wetRuleNotes mit [ "Der Verlauf wird gezählt, hat aber…
        "Der Verlauf wird gezählt, hat aber keine Folgen für Hof und Markt.",  // ↳ Ergänzt das Feld wetRuleNotes
        "Milde Folgen für nasse Beete und Preise. Kein Haushalt verliert Vertrauen.",  // ↳ Ergänzt das Feld wetRuleNotes
        "Deutliche Folgen. Fäulnis kostet früher Stück, leer ausgehen kostet etwas Vertrauen.",  // ↳ Ergänzt das Feld wetRuleNotes
        "Harte Folgen. Schon eine Nacht im Wasser mindert die Güte."  // ↳ Ergänzt das Feld wetRuleNotes
    ];  // ↳ Ergänzt das Feld wetRuleNotes
    static readonly string[] wetRuleBriefs=[  // ↳ Initialisiert wetRuleBriefs mit [ "Verlauf wird gezählt, bleibt aber ohne…
        "Verlauf wird gezählt, bleibt aber ohne Folgen.",  // ↳ Ergänzt das Feld wetRuleBriefs
        "Milde Folgen. Kein Haushalt verliert Vertrauen.",  // ↳ Ergänzt das Feld wetRuleBriefs
        "Deutliche Folgen. Leer ausgehen kostet Vertrauen.",  // ↳ Ergänzt das Feld wetRuleBriefs
        "Harte Folgen für Ernte, Preise und Vertrauen."  // ↳ Ergänzt das Feld wetRuleBriefs
    ];  // ↳ Ergänzt das Feld wetRuleBriefs
    static readonly string[] frostRuleNotes=[  // ↳ Initialisiert frostRuleNotes mit [ "Der Verlauf wird gezählt, hat aber…
        "Der Verlauf wird gezählt, hat aber keine Folgen für Hof und Markt.",  // ↳ Ergänzt das Feld frostRuleNotes
        "Milde Folgen für junge Kulturen, Obstblüten und Preise. Kein Haushalt verliert Vertrauen.",  // ↳ Blütenfrost trifft alle Obstbäume, bis zum 23.12. hieß es „Apfelblüten“ (BP-032.17).
        "Deutliche Folgen. Erfrorene Triebe kosten früher Stück, leer ausgehen kostet etwas Vertrauen.",  // ↳ Ergänzt das Feld frostRuleNotes
        "Harte Folgen. Schon eine Frostnacht kostet Stück, Obstblüten mehr Früchte."  // ↳ Gilt für die Blüten jeder Obstart, bis zum 23.12. „Apfelblüten“.
    ];  // ↳ Ergänzt das Feld frostRuleNotes
    static readonly string[] frostRuleBriefs=[  // ↳ Initialisiert frostRuleBriefs mit [ "Verlauf wird gezählt, bleibt aber ohne…
        "Verlauf wird gezählt, bleibt aber ohne Folgen.",  // ↳ Ergänzt das Feld frostRuleBriefs
        "Milde Folgen. Kein Haushalt verliert Vertrauen.",  // ↳ Ergänzt das Feld frostRuleBriefs
        "Deutliche Folgen. Leer ausgehen kostet Vertrauen.",  // ↳ Ergänzt das Feld frostRuleBriefs
        "Harte Folgen für Ernte, Obst und Vertrauen."  // ↳ Blütenfrost trifft jede Obstart, bis zum 23.12. „Äpfel“.
    ];  // ↳ Ergänzt das Feld frostRuleBriefs
    // Die gezeigte Kette (drought, wet oder frost) und ihr gewähltes Glied.
    string chainName="drought",chainKey="weather";  // ↳ Legt chainName, chainKey vom Typ string an
    int chainLitres=1,chainBeds=1;  // ↳ Legt chainLitres, chainBeds vom Typ int an
    // Ein geprüftes, noch nicht gebuchtes Angebot für eine Drainage oder für Vlies.
    DrainageOffer? drainReview;  // ↳ Legt drainReview vom Typ DrainageOffer? an
    FleeceOffer? fleeceReview;  // ↳ Legt fleeceReview vom Typ FleeceOffer? an
    // Ein geprüftes Angebot für Hagelnetze und die gewählte Zahl der Beete auf dem Reiter Starkregen.
    HailNetOffer? netReview;  // ↳ Legt netReview vom Typ HailNetOffer? an
    int netBeds=1;  // ↳ Initialisiert netBeds mit 1
    // Eigene Seite im Hofbuch. Die Nummern 1 bis 5 gehören Zeitvergleich, Nacht, Hofkasse, Beetvergleich und Chronik.
    internal const int ChainTab=6;  // ↳ Initialisiert ChainTab mit 6
    internal string ChainFocus=>chainKey;  // ↳ ChainFocus liefert chainKey
    internal string ChainName=>chainName;  // ↳ ChainName liefert chainName
    internal int ChainLitres=>chainLitres;  // ↳ ChainLitres liefert chainLitres
    internal int ChainBeds=>chainBeds;  // ↳ ChainBeds liefert chainBeds
    internal int NetBeds=>netBeds;  // ↳ NetBeds liefert netBeds
    internal bool DrainReviewing=>drainReview!=null;  // ↳ DrainReviewing liefert drainReview!=null
    internal bool FleeceReviewing=>fleeceReview!=null;  // ↳ FleeceReviewing liefert fleeceReview!=null
    internal bool NetReviewing=>netReview!=null;  // ↳ NetReviewing liefert netReview!=null

    // Ohne Vorgabe öffnet die Kette, deren Lage der Talbote zuerst nennt, und darin das auffälligste Glied.
    // Bei ruhiger Lage ist das die Trockenheit mit ihrem ersten Glied.
    internal void OpenChain(string key="",string chain="")  // ↳ Definiert die Aktion OpenChain
    {  // ↳ Beginn von OpenChain
        OpenReview(ChainTab);  // ↳ Ruft OpenReview mit ChainTab auf
        string pick=chain is "drought" or "wet" or "frost" or "heat" or "downpour"?chain:V.LeadingChain;  // ↳ Initialisiert pick mit je nach chain is "drought" or… entweder chain oder V.LeadingChain
        // Ein Glied, das nur eine andere Kette kennt, bestimmt die Kette.
        if(chain==""&&key!=""&&V.Chain(pick).Links.All(l=>l.Key!=key)&&V.Chains().FirstOrDefault(c=>c.Links.Any(l=>l.Key==key)) is {} other)pick=other.Key;  // ↳ Setzt pick auf other.Key, falls chain==""&&key!=""&&V.Chain(pick).Links…
        ShowChain(pick,key);  // ↳ Ruft ShowChain auf
    }  // ↳ Ende von OpenChain
    void ShowChain(string name,string key="")  // ↳ Definiert die Aktion ShowChain
    {  // ↳ Beginn von ShowChain
        chainName=name;drainReview=null;fleeceReview=null;netReview=null;  // ↳ Setzt chainName auf name
        netBeds=Math.Clamp(V.HailBare,1,Math.Max(1,V.HailNetOffer(1).Room));  // ↳ Setzt netBeds auf den begrenzten Wert aus (V.HailBare,1,Math.Max(1,V.HailNetOffer(1)…
        var links=V.Chain(name).Links;  // ↳ Initialisiert links mit V.Chain(name).Links
        chainKey=links.Any(l=>l.Key==key)?key:links.OrderByDescending(l=>l.Level).First().Key;  // ↳ Setzt chainKey auf je nach links.Any(l=>l.Key==key) entweder key oder links.OrderByDesc…
        var (need,supply)=V.WaterBalance;  // ↳ Setzt var (need,supply) auf V.WaterBalance
        int room=V.WaterOffer(1).Room;  // ↳ Initialisiert room mit V.WaterOffer(1).Room
        // Vorschlag: die Menge, die den Beeten jetzt fehlt, sonst ein kleiner Vorrat.
        chainLitres=Math.Clamp(need>supply?(int)Math.Ceiling(need-supply):5,1,Math.Max(1,room));  // ↳ Setzt chainLitres auf den begrenzten Wert aus (need>supply?(int)Math.Ceiling(need-supply…
        // Vorschlag: so viele Beete, wie jetzt ohne Drainage im Wasser stehen oder die Vlies heute Nacht vor dem
        // Erfrieren bewahrt, mindestens eines.
        chainBeds=name=="frost"?Math.Clamp(F.Tiles.Count(V.FleeceSaves),1,Math.Max(1,V.FleeceOffer(1).Room)):  // ↳ Setzt chainBeds auf je nach name=="frost" entweder Math.Clamp(F… oder Math.Clamp(F…
            Math.Clamp(F.Tiles.Count(t=>V.Waterlogged(t)&&!V.Drained(t.Id)),1,Math.Max(1,V.DrainOffer(1).Room));  // ↳ Ruft Math.Clamp auf
    }  // ↳ Ende von ShowChain

    Color ChainTint(int level)=>level switch{0=>Mint,1=>Ochre,2=>Warning,_=>Fault};  // ↳ ChainTint liefert den passenden Fall für level
    // Zeilenzahl nach derselben Regel wie Paragraph.
    int WrappedLines(string text,float width,int size)=>Rows(text,width,size).Count;  // ↳ Derselbe Umbruch wie Paragraph, Einheiten bei ihrer Zahl (BP-105.06).

    // Sechzehn Zeilen teilen sich Wert, Ursache und Rat. Der Wert steht bis zu sechs Zeilen lang
    // ungekürzt, der Rat bis zu fünf, die Ursache erhält den Rest.
    (int Value,int Cause,int Advice) ChainLines(ChainLink link){  // ↳ Definiert ChainLines mit Rückgabetyp (int Value,int Cause,int Advice)
        int value=Math.Min(6,WrappedLines(link.Value,353,16)),advice=Math.Min(5,WrappedLines(link.Advice,353,16));  // ↳ Legt value, advice vom Typ int an
        return (value,16-value-advice,advice);  // ↳ Liefert (value,16-value-advice,advice)
    }  // ↳ Ende von ChainLines
    // Wahr, wenn kein Abschnitt des Glieds gekürzt wird.
    internal bool ChainFits(ChainLink link){  // ↳ Definiert ChainFits mit Rückgabetyp bool
        var room=ChainLines(link);  // ↳ Initialisiert room mit ChainLines(link)
        return WrappedLines(link.Value,353,16)<=room.Value&&WrappedLines(link.Cause,353,16)<=room.Cause&&WrappedLines(link.Advice,353,16)<=room.Advice;  // ↳ Liefert WrappedLines(link.Value,353,16)<=room…
    }  // ↳ Ende von ChainFits

    (string Label,Action Run)? ChainAction(ChainLink link)=>link.Action switch{  // ↳ ChainAction liefert den passenden Fall für link.Action
        "paper"=>("Talbote lesen",()=>App.Open("paper")),  // ↳ Für "paper" gilt ("Talbote lesen",()=>App.Open("paper"))
        "build_pump"=>("Regenstation planen",()=>Launch("pump")),  // ↳ Für "build_pump" gilt ("Regenstation planen",()=>Launch("pump"))
        "station"=>("Zur Regenstation",()=>Launch("pump")),  // ↳ Für "station" gilt ("Zur Regenstation",()=>Launch("pump"))
        "book"=>("Pflanzenbuch öffnen",()=>Launch("book")),  // ↳ Für "book" gilt ("Pflanzenbuch öffnen",()=>Launch("book"))
        "delivery" or "water"=>("Gießen",()=>App.SwitchTool("water")),  // ↳ Für "delivery" or "water" gilt ("Gießen",()=>App.SwitchTool("water"))
        "nature"=>("Pflanzenverlauf öffnen",()=>{  // ↳ Für "nature" gilt ("Pflanzenverlauf öffnen",()=>{ var bed=F…
            var bed=F.Tiles.Where(t=>t.Crop!="").OrderByDescending(t=>V.History(t)?.Thirst??0).ThenBy(t=>t.Id).FirstOrDefault();  // ↳ Initialisiert bed mit den ersten Treffer oder den Standardwert aus F.Tiles.Where(t=>t.Crop!…
            OpenNature(bed==null?null:V.By(bed.Id));climateTab=1;  // ↳ Ruft OpenNature auf
        }),  // ↳ Ende von anonyme Funktion
        // Das Beet mit den meisten Fäulnisnächten, sonst das Beet, das zuerst Wasser staut.
        "soggy"=>("Pflanzenverlauf öffnen",()=>{  // ↳ Für "soggy" gilt ("Pflanzenverlauf öffnen",()=>{ var bed=F…
            var bed=F.Tiles.Where(t=>t.Crop!=""&&V.By(t.Id)?.Kind=="bed").OrderByDescending(t=>V.History(t)?.Rot??0)  // ↳ Initialisiert bed mit den ersten Treffer oder den Standardwert aus F.Tiles.Where(t=>t.Crop!…
                .ThenBy(t=>V.DrainageOf(t)).ThenBy(t=>t.Id).FirstOrDefault();  // ↳ Ergänzt die Argumente von F.Tiles.Where(t=>t.Crop!…
            OpenNature(bed==null?null:V.By(bed.Id));climateTab=1;  // ↳ Ruft OpenNature auf
        }),  // ↳ Ende von anonyme Funktion
        // Das Beet mit den meisten Hagelschlägen dieser Runde.
        "hail"=>("Pflanzenverlauf öffnen",()=>{  // ↳ Für "hail" gilt ("Pflanzenverlauf öffnen",()=>{ var bed=F…
            var bed=F.Tiles.Where(t=>t.Crop!=""&&V.By(t.Id)?.Kind=="bed").OrderByDescending(t=>V.History(t)?.Hail??0).ThenBy(t=>t.Id).FirstOrDefault();  // ↳ Initialisiert bed mit den ersten Treffer oder den Standardwert aus F.Tiles.Where(t=>t.Crop!…
            OpenNature(bed==null?null:V.By(bed.Id));climateTab=1;  // ↳ Ruft OpenNature auf
        }),  // ↳ Ende von anonyme Funktion
        // Das Beet mit den meisten Frostnächten, sonst das Beet, das heute Nacht erfriert.
        "frost"=>("Pflanzenverlauf öffnen",()=>{  // ↳ Für "frost" gilt ("Pflanzenverlauf öffnen",()=>{ var bed=F…
            var bed=F.Tiles.Where(t=>t.Crop!=""&&V.By(t.Id)?.Kind=="bed").OrderByDescending(t=>V.History(t)?.Frost??0)  // ↳ Initialisiert bed mit den ersten Treffer oder den Standardwert aus F.Tiles.Where(t=>t.Crop!…
                .ThenByDescending(t=>V.FrostThreat(t)).ThenByDescending(t=>Valley.FrostLimit(t.Crop)).ThenBy(t=>t.Id).FirstOrDefault();  // ↳ Ergänzt die Argumente von F.Tiles.Where(t=>t.Crop!…
            OpenNature(bed==null?null:V.By(bed.Id));climateTab=1;  // ↳ Ruft OpenNature auf
        }),  // ↳ Ende von anonyme Funktion
        "harvest"=>("Ernten",()=>App.SwitchTool("harvest")),  // ↳ Für "harvest" gilt ("Ernten",()=>App.SwitchTool("harvest"))
        "buyers"=>("Haushalte öffnen",()=>OpenFreight(4)),  // ↳ Für "buyers" gilt ("Haushalte öffnen",()=>OpenFreight(4))
        "market"=>("Handel öffnen",()=>App.Open("shop")),  // ↳ Für "market" gilt ("Handel öffnen",()=>App.Open("shop"))
        "cold"=>("Kühlraum öffnen",()=>OpenFreight(1)),  // ↳ Für "cold" gilt ("Kühlraum öffnen",()=>OpenFreight(1))
        "history"=>("Zeitvergleich öffnen",()=>reviewTab=1),  // ↳ Für "history" gilt ("Zeitvergleich öffnen",()=>reviewTab=1)
        _=>null  // ↳ Für _ gilt null
    };  // ↳ Ende von ChainAction

    void ChainWindow()  // ↳ Definiert die Aktion ChainWindow
    {  // ↳ Beginn von ChainWindow
        bool wet=chainName=="wet",frost=chainName=="frost",heat=chainName=="heat",downpour=chainName=="downpour";  // ↳ Legt wet, frost, heat, downpour vom Typ bool an
        var chain=V.Chain(chainName);  // ↳ Initialisiert chain mit V.Chain(chainName)
        var links=chain.Links;  // ↳ Initialisiert links mit chain.Links
        int index=Math.Max(0,links.ToList().FindIndex(l=>l.Key==chainKey));  // ↳ Initialisiert index mit den größeren Wert aus (0,links.ToList().FindIndex(l=>l.Key=…
        var focus=links[index];  // ↳ Initialisiert focus mit links[index]
        Modal(133,65,1334,746,$"{S.Village}    /    Tag {F.Day}    /    {Euro.Show(F.Money)}","Wirkungskette");  // ↳ Ruft Modal auf
        // Fünf Ketten in einem Fenster, je eine Seite. Die gewählte bleibt, bis das Fenster neu geöffnet wird.
        // Die Reiter sind so breit wie ihr Name, damit Zeitvergleich, Tagesbuch und Talbote daneben Platz haben.
        TabButton(413,111,120,43,"Trockenheit",()=>ShowChain("drought"),!wet&&!frost&&!heat&&!downpour,size:16,control:"Kette Trockenheit",  // ↳ Ruft TabButton auf
            advice:"Tage ohne Niederschlag, Brunnen, Trockenstress und knappe Ware.");  // ↳ Übergibt "Tage ohne Niederschlag, Brunnen,…
        TabButton(539,111,114,43,"Dauerregen",()=>ShowChain("wet"),wet,size:16,control:"Kette Dauerregen",  // ↳ Ruft TabButton auf
            advice:"Nässe im Boden, Staunässe, Fäulnis und knappe verderbliche Ware.");  // ↳ Übergibt "Nässe im Boden, Staunässe, Fäulnis und…
        TabButton(659,111,104,43,"Spätfrost",()=>ShowChain("frost"),frost,size:16,control:"Kette Spätfrost",  // ↳ Ruft TabButton auf
            advice:"Frostnächte im Frühling, erfrorene Triebe und Blüten, Vlies und knappe junge Ware.");  // ↳ Übergibt "Frostnächte im Frühling, erfrorene Triebe…
        TabButton(769,111,78,43,"Hitze",()=>ShowChain("heat"),heat,size:16,control:"Kette Hitze",  // ↳ Ruft TabButton auf
            advice:"Heiße Tage am Hof, Verdunstung, Bodenfeuchte, Wasserbedarf und Hitzelast der Kulturen.");  // ↳ Übergibt "Heiße Tage am Hof, Verdunstung,…
        TabButton(853,111,114,43,"Starkregen",()=>ShowChain("downpour"),downpour,size:16,control:"Kette Starkregen",  // ↳ Ruft TabButton auf
            advice:"Gewitterguss und Hagel nach heißen Tagen, Vorwarnung am Vortag, Wasser in den Beeten, Drainage und Hagelschaden.");  // ↳ Übergibt "Gewitterguss und Hagel nach heißen Tagen,…
        // Jeder Verweis ist so breit wie Pfeil und Beschriftung und endet weiter sechs Punkte vor dem Schließen (BP-105.04).
        LinkButton(979,111,137,43,"Zeitvergleich",()=>reviewTab=1);  // ↳ Zeitvergleich mit Pfeil, vorher fehlten zwei Punkte.
        LinkButton(1124,111,118,43,"Tagesbuch",()=>reviewTab=0);  // ↳ Tagesbuch mit Rückpfeil, vorher fehlten vier Punkte.
        LinkButton(1250,111,135,43,"Der Talbote",()=>App.Open("paper"));  // ↳ Talbote mit Pfeil, endet wie bisher bei 1385.
        // Heißt die laufende Stufe wie die Kette, steht der Name nur einmal da.
        T(chain.State.StartsWith(chain.Title,StringComparison.Ordinal)?chain.State.Replace(" · ","   ·   "):chain.Title+"   ·   "+chain.State,163,198,600,23,Ink,false,true);  // ↳ Ruft T auf
        T("Jedes Glied wirkt auf das nächste. Wähle eines für Ursache und Rat.",777,198,660,16,Fade,false,false,true);  // ↳ Ruft T auf

        // Zwölf Glieder in vier Spalten. Die Nummern geben die Reihenfolge der Wirkung an.
        for(int i=0;i<links.Count;i++){  // ↳ Wiederholt den Schritt, solange i<links.Count
            var link=links[i];  // ↳ Initialisiert link mit links[i]
            int col=i%4,row=i/4;  // ↳ Legt col, row vom Typ int an
            float x=163+col*217,y=222+row*130;  // ↳ Legt x, y vom Typ float an
            bool chosen=i==index;  // ↳ Initialisiert chosen mit i==index
            string key=link.Key;  // ↳ Initialisiert key mit link.Key
            var fg=RowCard(new(x,y,207,122),"Glied "+(i+1),()=>{chainKey=key;drainReview=null;fleeceReview=null;netReview=null;},chosen,tip:link.Value,radius:12);  // ↳ Initialisiert fg mit RowCard(new(x,y,207,122),"Glied "+(i+1),()…
            // Auf der gewählten Karte trägt die Auswahlmarke die Farbe, die Stufe steht dort in der Schriftfarbe der Karte.
            var tint=chosen?fg:ChainTint(link.Level);  // ↳ Initialisiert tint mit je nach chosen entweder fg oder ChainTint(link…
            Box(x+9,y+12,5,98,tint,2);  // ↳ Ruft Box auf
            T((i+1).ToString(),x+24,y+19,40,15,fg);  // ↳ Ruft T auf
            T(chainLevels[link.Level],x+70,y+19,125,14,tint,false,false,true);  // ↳ Ruft T auf
            int cut=link.Title.IndexOf(' ');  // ↳ Initialisiert cut mit link.Title.IndexOf(' ')
            T(cut<0?link.Title:link.Title[..cut],x+24,y+45,173,16,fg);  // ↳ Ruft T auf
            if(cut>=0)T(link.Title[(cut+1)..],x+24,y+65,173,16,fg);  // ↳ Ruft T auf, falls cut>=0
            T(link.Figure,x+24,y+98,173,21,tint,false,true);  // ↳ Ruft T auf
            if(col<3)T("›",x+205,y+61,14,17,Fade,true);  // ↳ Zeichnet den Text „›“, falls col<3
        }  // ↳ Ende von Zählschleife

        // Rechts steht das gewählte Glied oder, nach „Prüfen“, das Angebot für Drainage oder Vlies.
        if((wet||downpour)&&drainReview is {} order)DrainReview(order);  // ↳ Ruft DrainReview mit order auf, falls (wet||downpour)&&drainReview is {} order
        else if(downpour&&netReview is {} net)NetReview(net);  // ↳ Sonst gilt die Bedingung downpour&&netReview is {} net
        else if(frost&&fleeceReview is {} quote)FleeceReview(quote);  // ↳ Sonst gilt die Bedingung frost&&fleeceReview is {} quote
        else ChainDetail(focus,index,links.Count);  // ↳ Führt den Alternativzweig aus
        if(frost)FrostStrips(focus);else if(wet||downpour)WetStrips(focus);else DryStrips(focus);  // ↳ Ruft FrostStrips mit focus auf, falls frost
    }  // ↳ Ende von ChainWindow

    // Das gewählte Glied mit vollem Wert, Ursache, Rat und dem Ort zum Eingreifen.
    void ChainDetail(ChainLink focus,int index,int count)  // ↳ Definiert die Aktion ChainDetail
    {  // ↳ Beginn von ChainDetail
        Box(1040,222,397,573,Deep,16);  // ↳ Ruft Box auf
        Frame(new(1040,222,397,573),Line,16);  // ↳ Ruft Frame auf
        T($"GLIED {index+1} VON {count}   ·   {chainLevels[focus.Level].ToUpperInvariant()}",1062,250,353,14,ChainTint(focus.Level));  // ↳ Ruft T auf
        T(focus.Title,1062,284,353,24,Milk,false,true);  // ↳ Ruft T auf
        // Die Abschnitte folgen einander ohne feste Lücken. Paragraph bricht mit derselben Schrift um.
        float line=322;  // ↳ Initialisiert line mit 322
        void Section(string? caption,string text,Color color,int most){  // ↳ Definiert die lokale Funktion Section
            if(caption!=null){line+=16;T(caption,1062,line,353,14,Mint);line+=25;}  // ↳ Führt den Zweig aus, wenn caption!=null
            Paragraph(text,1062,line,353,color,most,16,21);  // ↳ Ruft Paragraph auf
            line+=21*Math.Min(most,WrappedLines(text,353,16));  // ↳ Ergänzt line um 21*Math.Min(most,WrappedLines…
        }  // ↳ Ende von Section
        var (valueLines,causeLines,adviceLines)=ChainLines(focus);  // ↳ Setzt var (valueLines,causeLines… auf ChainLines(focus)
        Section(null,focus.Value,Milk,valueLines);  // ↳ Ruft Section auf
        Section("WARUM",focus.Cause,Sub,causeLines);  // ↳ Ruft Section auf
        Section("WAS DU TUN KANNST",focus.Advice,Sub,adviceLines);  // ↳ Ruft Section auf
    }  // ↳ Ende von ChainDetail

    // Vor der Buchung: welche Beete, was sich für sie ändert, Preis und Restkasse. Gleiche Beete stehen
    // in einer Zeile. Ändern sich Beete oder Kasse, gilt das Angebot nicht mehr.
    // Haben sich Beete oder Kasse seit dem Angebot geändert, nennen Zeile und Bestätigen denselben Grund. Bisher blieben
    // „Für … legen“ und „Für … spannen“ dann ohne Hinweis matt (BP-136.01).
    internal const string StaleOffer="Beete oder Kasse geändert. Wähle erneut.";  // ↳ Für Drainage, Hagelnetz und Vlies, die Proben vergleichen damit.
    void DrainReview(DrainageOffer order)  // ↳ Definiert die Aktion DrainReview
    {  // ↳ Beginn von DrainReview
        bool current=V.DrainOffer(order.Beds) is {Ok:true} now&&now==order;  // ↳ Initialisiert current mit V.DrainOffer(order.Beds) is {Ok:true}…
        Box(1040,222,397,573,Deep,16);  // ↳ Ruft Box auf
        Frame(new(1040,222,397,573),Ochre,16,2);  // ↳ Ruft Frame auf
        T("DRAINAGE PRÜFEN",1062,250,353,14,Mint);  // ↳ Zeichnet den Text „DRAINAGE PRÜFEN“
        T($"{(order.Beds==1?"1 Beet":$"{order.Beds} Beete")}   ·   {Euro.Show(order.Cost)}",1062,284,353,24,Milk,false,true);  // ↳ Ruft T auf
        var rows=order.Sites.Select(id=>F.Find(id)).Where(t=>t!=null)  // ↳ Initialisiert rows mit eine Liste aus order.Sites.Select(id=>F.Find(id)).Where(t…
            .Select(t=>(Name:(t!.Crop==""?"Leeres Beet":Valley.Content.Goods[t.Crop].Name)+" auf "+V.BedSoil(t)+(V.Sunken(t)?" in einer Senke":""),Now:V.DrainageOf(t)))  // ↳ Ergänzt die Argumente von order.Sites.Select(id=>F…
            .GroupBy(r=>r).Select(g=>(g.Key.Name,g.Key.Now,Count:g.Count())).ToList();  // ↳ Ergänzt die Argumente von order.Sites.Select(id=>F…
        float y=334;  // ↳ Initialisiert y mit 334
        foreach(var row in rows.Take(4)){  // ↳ Verarbeitet jedes row aus rows.Take(4)
            T($"{row.Count} ×   {row.Name}",1062,y,353,16,Milk);  // ↳ Ruft T auf
            T($"Staut {Valley.ToleranceName(row.Now)}, danach {Valley.ToleranceName(Math.Min(3,row.Now+2))}",1062,y+21,353,14,Sub);  // ↳ Ruft T auf
            y+=52;  // ↳ Ergänzt y um 52
        }  // ↳ Ende von Schleife über rows.Take(4)
        if(rows.Count>4){  // ↳ Führt den Zweig aus, wenn rows.Count>4
            int rest=rows.Skip(4).Sum(r=>r.Count);  // ↳ Initialisiert rest mit die Summe für rows.Skip(4)
            T(rest==1?"und 1 weiteres Beet":$"und {rest} weitere Beete",1062,y,353,15,Sub);  // ↳ Ruft T auf
        }  // ↳ Ende von Bedingung rows.Count>4
        Paragraph("Die Drainage wird einmal bezahlt und bleibt, solange das Beet besteht. Gebucht wird sie unter „Drainage“ im Hofbuch.",1062,590,353,Sub,3,15,20);  // ↳ Ruft Paragraph auf
        if(current)T($"Restkasse   {Euro.Show(F.Money-order.Cost)}",1062,668,353,17,Mint);  // ↳ Ruft T auf, falls current
        else T(StaleOffer,1062,668,353,16,Warning);  // ↳ Sonst nennt die Zeile denselben Grund wie das gesperrte Bestätigen.
        // Bestätigen ist hier die einzige Haupthandlung des Fensters.
        CancelButton(1062,689,353,44,"Abbrechen",()=>drainReview=null,size:17,control:"Drainage abbrechen");  // ↳ Ruft CancelButton auf
        ConfirmButton(1062,741,353,44,"Für "+Euro.Show(order.Cost)+" legen",()=>{  // ↳ Ruft ConfirmButton auf
            drainReview=null;  // ↳ Setzt drainReview auf null
            if(App.Act(V.ConfirmDrainage(order),true))chainBeds=1;  // ↳ Setzt chainBeds auf 1, falls App.Act(V.ConfirmDrainage(order),true)
        },current?null:StaleOffer,size:17,control:"Drainage bestätigen");  // ↳ Ein veraltetes Angebot bleibt mit demselben Grund gesperrt wie die Zeile darüber.
    }  // ↳ Ende von DrainReview

    // Eingreifen bei Trockenheit: Wasser liefern lassen und die Stärke der Folgen wählen.
    void DryStrips(ChainLink focus)  // ↳ Definiert die Aktion DryStrips
    {  // ↳ Beginn von DryStrips
        int room=V.WaterOffer(1).Room,most=Math.Max(1,room);  // ↳ Legt room, most vom Typ int an
        chainLitres=Math.Clamp(chainLitres,1,most);  // ↳ Setzt chainLitres auf den begrenzten Wert aus (chainLitres,1,most)
        var offer=V.WaterOffer(chainLitres);  // ↳ Initialisiert offer mit V.WaterOffer(chainLitres)
        bool marked=focus.Action=="delivery";  // ↳ Initialisiert marked mit focus.Action=="delivery"
        // Eine Haupthandlung je Fenster: der Weg des gewählten Glieds. Zeigt das Glied auf die
        // Lieferung und ist sie möglich, führt stattdessen „Prüfen“.
        var go=ChainAction(focus);  // ↳ Initialisiert go mit ChainAction(focus)
        bool deliver=offer.Ok&&(marked||go==null);  // ↳ Initialisiert deliver mit offer.Ok&&(marked||go==null)
        if(go is {} way)Button(1062,741,353,44,way.Label+"   ›",way.Run,!deliver,size:17,control:"Kette handeln");  // ↳ Bietet „Kette handeln“ als Aktion an, falls go is {} way
        Box(163,612,858,56,Deep,10);  // ↳ Ruft Box auf
        if(marked)Frame(new(163,612,858,56),Ochre,10,2);  // ↳ Ruft Frame auf, falls marked
        T("WASSERLIEFERUNG",181,630,440,14,Mint);  // ↳ Zeichnet den Text „WASSERLIEFERUNG“
        T(room>0?$"Heute bis {room} l lieferbar   ·   {Euro.Show(offer.Rate)} je Liter   ·   im Brunnen {Measures.Show(S.Water.Well,Unit.Litre)}":offer.Reason,  // ↳ Ruft T auf
            181,652,440,16,Milk);  // ↳ Übergibt 181
        Button(634,620,40,40,"−",()=>chainLitres=Math.Max(1,(chainLitres-1)/5*5),  // ↳ Bietet „−“ als Aktion an
            blocked:room==0?offer.Reason:chainLitres>1?null:"Mindestens einen Liter bestellen.",control:"Lieferung weniger");  // ↳ Übergibt room==0?offer.Reason:chainLitres>1?null:"M…
        T(room>0?$"{chainLitres} l   ·   {Euro.Show(offer.Cost)}":"—",678,640,134,17,Milk,true);  // ↳ Ruft T auf
        Button(816,620,40,40,"+",()=>chainLitres=Math.Min(most,(chainLitres/5+1)*5),  // ↳ Bietet „+“ als Aktion an
            blocked:room==0?offer.Reason:chainLitres<most?null:$"Heute sind höchstens {room} l lieferbar.",control:"Lieferung mehr");  // ↳ Übergibt room==0?offer.Reason:chainLitres<most?null…
        Button(866,620,145,40,"Prüfen",()=>CheckChainDelivery(offer),  // ↳ Bietet „Prüfen“ als Aktion an
            blocked:offer.Ok?null:offer.Reason,primary:deliver,size:16,control:"Wasser liefern");  // ↳ Übergibt offer.Ok?null:offer.Reason

        int rule=V.DryRule;  // ↳ Initialisiert rule mit V.DryRule
        Box(163,676,858,56,Deep,10);  // ↳ Ruft Box auf
        T("REGEL TROCKENPERIODEN",181,694,395,14,Mint);  // ↳ Zeichnet den Text „REGEL TROCKENPERIODEN“
        T(dryRuleBriefs[rule],181,716,395,16,Milk);  // ↳ Ruft T auf
        for(int k=0;k<4;k++){  // ↳ Wiederholt den Schritt, solange k<4
            int level=k;  // ↳ Initialisiert level mit k
            ChoiceButton(591+105*k,684,100,40,Valley.DryRuleNames[k],()=>App.Act(V.SetDryRule(level)),level==rule,size:16,  // ↳ Ruft ChoiceButton auf
                control:"Trockenperioden "+Valley.DryRuleNames[k],advice:dryRuleNotes[k]);  // ↳ Übergibt "Trockenperioden "+Valley.DryRuleNames[k]
        }  // ↳ Ende von Zählschleife

        var past=V.DryHistory;  // ↳ Initialisiert past mit V.DryHistory
        if(past.Count==0){  // ↳ Führt den Zweig aus, wenn past.Count==0
            T("NOCH KEINE ABGESCHLOSSENE TROCKENPERIODE",181,750,830,14,Mint);  // ↳ Zeichnet den Text „NOCH KEINE ABGESCHLOSSENE TROCKENPERIODE“
            T("Nach dem ersten Regen steht hier, was die Trockenperiode den Hof gekostet und was sie eingebracht hat.",181,773,830,16,Sub);  // ↳ Ruft T auf
        }else{  // ↳ Ende von Bedingung past.Count==0
            var e=past[0];  // ↳ Initialisiert e mit past[0]
            T($"LETZTE TROCKENPERIODE   ·   {past.Count} IM HOFBUCH",181,750,830,14,Mint);  // ↳ Ruft T auf
            T($"Tag {e.Start} bis {e.Start+e.Days-1}   ·   {Valley.DryStageName(e.Peak)}   ·   Grundwasser bis {e.Low} %   ·   Angebot im Tal bis {100-e.Shortage} %",181,771,830,16,Milk);  // ↳ Ruft T auf
            T($"Wasserlieferung {Euro.Show(e.Water)}   ·   {e.Thirst} {(e.Thirst==1?"Stressnacht":"Stressnächte")}   ·   Tagesergebnis {Cash(e.During)} statt {Cash(e.Before)} in der Woche davor",181,790,830,15,Sub);  // ↳ Ruft T auf
        }  // ↳ Ende von Alternativzweig
    }  // ↳ Ende von DryStrips

    // Eingreifen bei Nässe: Drainage legen und die Stärke der Folgen wählen.
    void WetStrips(ChainLink focus)  // ↳ Definiert die Aktion WetStrips
    {  // ↳ Beginn von WetStrips
        int room=V.DrainOffer(1).Room,most=Math.Max(1,room);  // ↳ Legt room, most vom Typ int an
        chainBeds=Math.Clamp(chainBeds,1,most);  // ↳ Setzt chainBeds auf den begrenzten Wert aus (chainBeds,1,most)
        var offer=V.DrainOffer(chainBeds);  // ↳ Initialisiert offer mit V.DrainOffer(chainBeds)
        int soggy=F.Tiles.Count(t=>V.Waterlogged(t));  // ↳ Initialisiert soggy mit F.Tiles.Count(t=>V.Waterlogged(t))
        bool marked=focus.Key=="drain",reviewing=drainReview!=null||netReview!=null,storm=chainName=="downpour";  // ↳ Legt marked, reviewing, storm vom Typ bool an
        // Eine Haupthandlung je Fenster wie bei der Trockenheit: der Weg des gewählten Glieds, beim Glied
        // Entwässerung „Prüfen“, auf dem Reiter Starkregen beim Glied Hagelschlag das Hagelnetz. Während der
        // Prüfung führt allein das Bestätigen rechts.
        var go=ChainAction(focus);  // ↳ Initialisiert go mit ChainAction(focus)
        bool netting=storm&&focus.Key=="hail"&&!reviewing&&V.HailNetOffer(netBeds).Ok;  // ↳ Initialisiert netting mit storm&&focus.Key=="hail"&&!reviewing&&V…
        bool lay=offer.Ok&&!reviewing&&!netting&&(marked||go==null);  // ↳ Initialisiert lay mit offer.Ok&&!reviewing&&!netting&&…
        if(!reviewing&&go is {} way)Button(1062,741,353,44,way.Label+"   ›",way.Run,!lay&&!netting,size:17,control:"Kette handeln");  // ↳ Bietet „Kette handeln“ als Aktion an, falls !reviewing&&go is {} way
        Box(163,612,858,56,Deep,10);  // ↳ Ruft Box auf
        if(marked||reviewing)Frame(new(163,612,858,56),Ochre,10,2);  // ↳ Ruft Frame auf, falls marked||reviewing
        T("DRAINAGE",181,630,440,14,Mint);  // ↳ Zeichnet den Text „DRAINAGE“
        T(room>0?$"{(room==1?"1 Beet":$"{room} Beete")} ohne Drainage   ·   {Euro.Show(WetLedger.Fee)} je Beet   ·   {soggy} im Wasser":offer.Reason,  // ↳ Ruft T auf
            181,652,440,16,Milk);  // ↳ Übergibt 181
        Button(634,620,40,40,"−",()=>{chainBeds=Math.Max(1,chainBeds-1);drainReview=null;},  // ↳ Bietet „−“ als Aktion an
            blocked:room==0?offer.Reason:chainBeds>1?null:"Mindestens ein Beet wählen.",control:"Drainage weniger");  // ↳ Übergibt room==0?offer.Reason:chainBeds>1?null:"Min…
        T(room>0?$"{(chainBeds==1?"1 Beet":$"{chainBeds} Beete")}   ·   {Euro.Show(offer.Cost)}":"—",678,640,134,17,Milk,true);  // ↳ Ruft T auf
        Button(816,620,40,40,"+",()=>{chainBeds=Math.Min(most,chainBeds+1);drainReview=null;},  // ↳ Bietet „+“ als Aktion an
            blocked:room==0?offer.Reason:chainBeds<most?null:"Mehr Beete ohne Drainage gibt es nicht.",control:"Drainage mehr");  // ↳ Übergibt room==0?offer.Reason:chainBeds<most?null:"…
        Button(866,620,145,40,"Prüfen",()=>{netReview=null;drainReview=offer;},  // ↳ Bietet „Prüfen“ als Aktion an
            blocked:offer.Ok?null:offer.Reason,primary:lay,size:16,control:"Drainage legen");  // ↳ Übergibt offer.Ok?null:offer.Reason

        int rule=V.WetRule;  // ↳ Initialisiert rule mit V.WetRule
        Box(163,676,858,56,Deep,10);  // ↳ Ruft Box auf
        T("REGEL DAUERREGEN",181,694,395,14,Mint);  // ↳ Zeichnet den Text „REGEL DAUERREGEN“
        T(wetRuleBriefs[rule],181,716,395,16,Milk);  // ↳ Ruft T auf
        for(int k=0;k<4;k++){  // ↳ Wiederholt den Schritt, solange k<4
            int level=k;  // ↳ Initialisiert level mit k
            ChoiceButton(591+105*k,684,100,40,Valley.DryRuleNames[k],()=>{drainReview=null;netReview=null;App.Act(V.SetWetRule(level));},level==rule,size:16,  // ↳ Ruft ChoiceButton auf
                control:"Dauerregen "+Valley.DryRuleNames[k],advice:wetRuleNotes[k]);  // ↳ Übergibt "Dauerregen "+Valley.DryRuleNames[k]
        }  // ↳ Ende von Zählschleife

        // Auf dem Reiter Starkregen steht statt des letzten Dauerregens das Hagelnetz.
        if(storm){NetStrip(focus.Key=="hail",netting);return;}  // ↳ Führt den Zweig aus, wenn storm
        var past=V.WetHistory;  // ↳ Initialisiert past mit V.WetHistory
        if(past.Count==0){  // ↳ Führt den Zweig aus, wenn past.Count==0
            T("NOCH KEIN ABGESCHLOSSENER DAUERREGEN",181,750,830,14,Mint);  // ↳ Zeichnet den Text „NOCH KEIN ABGESCHLOSSENER DAUERREGEN“
            T("Nach dem ersten Dauerregen steht hier, was die Nässe den Hof gekostet und was sie eingebracht hat.",181,773,830,16,Sub);  // ↳ Ruft T auf
        }else{  // ↳ Ende von Bedingung past.Count==0
            var e=past[0];  // ↳ Initialisiert e mit past[0]
            T($"LETZTER DAUERREGEN   ·   {past.Count} IM HOFBUCH",181,750,830,14,Mint);  // ↳ Ruft T auf
            T($"Tag {e.Start} bis {e.Start+e.Days-1}   ·   {Valley.WetStageName(e.Peak)}   ·   verderbliche Ware im Tal bis {100-e.Shortage} %",181,771,830,16,Milk);  // ↳ Ruft T auf
            T($"{e.Rot} {(e.Rot==1?"Fäulnisnacht":"Fäulnisnächte")}   ·   Tagesergebnis {Cash(e.During)} statt {Cash(e.Before)} in der Woche davor",181,790,830,15,Sub);  // ↳ Ruft T auf
        }  // ↳ Ende von Alternativzweig
    }  // ↳ Ende von WetStrips
    // Hagelnetze spannen: Zahl der Beete wählen und prüfen. Das gefährdetste Beet kommt zuerst.
    void NetStrip(bool marked,bool primary)  // ↳ Definiert die Aktion NetStrip
    {  // ↳ Beginn von NetStrip
        int room=V.HailNetOffer(1).Room,most=Math.Max(1,room);  // ↳ Legt room, most vom Typ int an
        netBeds=Math.Clamp(netBeds,1,most);  // ↳ Setzt netBeds auf den begrenzten Wert aus (netBeds,1,most)
        var offer=V.HailNetOffer(netBeds);  // ↳ Initialisiert offer mit V.HailNetOffer(netBeds)
        Box(163,740,858,56,Deep,10);  // ↳ Ruft Box auf
        if(marked||netReview!=null)Frame(new(163,740,858,56),Ochre,10,2);  // ↳ Ruft Frame auf, falls marked||netReview!=null
        T("HAGELNETZ",181,758,440,14,Mint);  // ↳ Zeichnet den Text „HAGELNETZ“
        T(room>0?$"{(room==1?"1 Beet":$"{room} Beete")} ohne Netz   ·   {Euro.Show(DownpourLedger.Fee)} je Beet   ·   {V.HailBare} bepflanzt":offer.Reason,  // ↳ Ruft T auf
            181,780,440,16,Milk);  // ↳ Übergibt 181
        Button(634,748,40,40,"−",()=>{netBeds=Math.Max(1,netBeds-1);netReview=null;},  // ↳ Bietet „−“ als Aktion an
            blocked:room==0?offer.Reason:netBeds>1?null:"Mindestens ein Beet wählen.",control:"Hagelnetz weniger");  // ↳ Übergibt room==0?offer.Reason:netBeds>1?null:"Minde…
        T(room>0?$"{(netBeds==1?"1 Beet":$"{netBeds} Beete")}   ·   {Euro.Show(offer.Cost)}":"—",678,768,134,17,Milk,true);  // ↳ Ruft T auf
        Button(816,748,40,40,"+",()=>{netBeds=Math.Min(most,netBeds+1);netReview=null;},  // ↳ Bietet „+“ als Aktion an
            blocked:room==0?offer.Reason:netBeds<most?null:"Mehr Freilandbeete ohne Netz gibt es nicht.",control:"Hagelnetz mehr");  // ↳ Übergibt room==0?offer.Reason:netBeds<most?null:"Me…
        Button(866,748,145,40,"Prüfen",()=>{drainReview=null;netReview=offer;},  // ↳ Bietet „Prüfen“ als Aktion an
            blocked:offer.Ok?null:offer.Reason,primary:primary,size:16,control:"Hagelnetz spannen");  // ↳ Übergibt offer.Ok?null:offer.Reason
    }  // ↳ Ende von NetStrip

    static string HailRiskText((int Missing,int Grade) risk)=>risk.Missing>0?$"{risk.Missing} Stück"+(risk.Grade<0?" und eine Güteklasse":""):  // ↳ HailRiskText liefert je nach risk.Missing>0 entweder $"{risk.Missing}… oder risk.Grade<0?"ein…
        risk.Grade<0?"eine Güteklasse":"nichts";  // ↳ Verknüpft die Teilausdrücke mit <

    // Vor der Buchung: welche Beete, was ein Hagel sie ohne Netz kostet, Preis und Restkasse.
    void NetReview(HailNetOffer order)  // ↳ Definiert die Aktion NetReview
    {  // ↳ Beginn von NetReview
        bool current=V.HailNetOffer(order.Beds) is {Ok:true} now&&now==order;  // ↳ Initialisiert current mit V.HailNetOffer(order.Beds) is {Ok:true}…
        Box(1040,222,397,573,Deep,16);  // ↳ Ruft Box auf
        Frame(new(1040,222,397,573),Ochre,16,2);  // ↳ Ruft Frame auf
        T("HAGELNETZ PRÜFEN",1062,250,353,14,Mint);  // ↳ Zeichnet den Text „HAGELNETZ PRÜFEN“
        T($"{(order.Beds==1?"1 Beet":$"{order.Beds} Beete")}   ·   {Euro.Show(order.Cost)}",1062,284,353,24,Milk,false,true);  // ↳ Ruft T auf
        var rows=order.Sites.Select(id=>F.Find(id)).Where(t=>t!=null)  // ↳ Initialisiert rows mit eine Liste aus order.Sites.Select(id=>F.Find(id)).Where(t…
            .Select(t=>(Name:t!.Crop==""?"Leeres Beet":Valley.Content.Goods[t.Crop].Name,Risk:V.HailRisk(t)))  // ↳ Ergänzt die Argumente von order.Sites.Select(id=>F…
            .GroupBy(r=>r).Select(g=>(g.Key.Name,g.Key.Risk,Count:g.Count())).ToList();  // ↳ Ergänzt die Argumente von order.Sites.Select(id=>F…
        float y=334;  // ↳ Initialisiert y mit 334
        foreach(var row in rows.Take(4)){  // ↳ Verarbeitet jedes row aus rows.Take(4)
            T($"{row.Count} ×   {row.Name}",1062,y,353,16,Milk);  // ↳ Ruft T auf
            T(row.Name=="Leeres Beet"?"Schützt die nächste Aussaat":$"Ein Hagel kostet ohne Netz {HailRiskText(row.Risk)}",1062,y+21,353,14,Sub);  // ↳ Ruft T auf
            y+=52;  // ↳ Ergänzt y um 52
        }  // ↳ Ende von Schleife über rows.Take(4)
        if(rows.Count>4){  // ↳ Führt den Zweig aus, wenn rows.Count>4
            int rest=rows.Skip(4).Sum(r=>r.Count);  // ↳ Initialisiert rest mit die Summe für rows.Skip(4)
            T(rest==1?"und 1 weiteres Beet":$"und {rest} weitere Beete",1062,y,353,15,Sub);  // ↳ Ruft T auf
        }  // ↳ Ende von Bedingung rows.Count>4
        Paragraph("Das Netz wird einmal bezahlt und bleibt, solange das Beet besteht. Gebucht wird es unter „Hagelnetz“ im Hofbuch.",1062,590,353,Sub,3,15,20);  // ↳ Ruft Paragraph auf
        if(current)T($"Restkasse   {Euro.Show(F.Money-order.Cost)}",1062,668,353,17,Mint);  // ↳ Ruft T auf, falls current
        else T(StaleOffer,1062,668,353,16,Warning);  // ↳ Sonst nennt die Zeile denselben Grund wie das gesperrte Bestätigen.
        CancelButton(1062,689,353,44,"Abbrechen",()=>netReview=null,size:17,control:"Hagelnetz abbrechen");  // ↳ Ruft CancelButton auf
        ConfirmButton(1062,741,353,44,"Für "+Euro.Show(order.Cost)+" spannen",()=>{  // ↳ Ruft ConfirmButton auf
            netReview=null;  // ↳ Setzt netReview auf null
            if(App.Act(V.ConfirmHailNet(order),true))netBeds=1;  // ↳ Setzt netBeds auf 1, falls App.Act(V.ConfirmHailNet(order),true)
        },current?null:StaleOffer,size:17,control:"Hagelnetz bestätigen");  // ↳ Ein veraltetes Angebot bleibt mit demselben Grund gesperrt wie die Zeile darüber.
    }  // ↳ Ende von NetReview

    // Vor der Buchung: welche Beete, wie kalt ihre Nacht heute ohne und mit Vlies wird, Preis und Restkasse.
    // Ändern sich Beete oder Kasse, gilt das Angebot nicht mehr.
    void FleeceReview(FleeceOffer order)  // ↳ Definiert die Aktion FleeceReview
    {  // ↳ Beginn von FleeceReview
        bool current=V.FleeceOffer(order.Beds) is {Ok:true} now&&now==order;  // ↳ Initialisiert current mit V.FleeceOffer(order.Beds) is {Ok:true}…
        Box(1040,222,397,573,Deep,16);  // ↳ Ruft Box auf
        Frame(new(1040,222,397,573),Ochre,16,2);  // ↳ Ruft Frame auf
        T("VLIES PRÜFEN",1062,250,353,14,Mint);  // ↳ Zeichnet den Text „VLIES PRÜFEN“
        T($"{(order.Beds==1?"1 Beet":$"{order.Beds} Beete")}   ·   {Euro.Show(order.Cost)}",1062,284,353,24,Milk,false,true);  // ↳ Ruft T auf
        var rows=order.Sites.Select(id=>F.Find(id)).Where(t=>t!=null)  // ↳ Initialisiert rows mit eine Liste aus order.Sites.Select(id=>F.Find(id)).Where(t…
            .Select(t=>(Name:t!.Crop==""?"Leeres Beet":Valley.Content.Goods[t.Crop].Name,Limit:t.Crop==""?0:Valley.FrostLimit(t.Crop),Night:V.BedNight(t)))  // ↳ Ergänzt die Argumente von order.Sites.Select(id=>F…
            .GroupBy(r=>r).Select(g=>(g.Key.Name,g.Key.Limit,g.Key.Night,Count:g.Count())).ToList();  // ↳ Ergänzt die Argumente von order.Sites.Select(id=>F…
        float y=334;  // ↳ Initialisiert y mit 334
        foreach(var row in rows.Take(4)){  // ↳ Verarbeitet jedes row aus rows.Take(4)
            T($"{row.Count} ×   {row.Name}",1062,y,353,16,Milk);  // ↳ Ruft T auf
            T((row.Name=="Leeres Beet"?"":$"Erfriert ab {row.Limit-1} °C   ·   ")+$"heute Nacht {row.Night} °C, mit Vlies {row.Night+FrostLedger.Cover} °C",1062,y+21,353,14,  // ↳ Ruft T auf
                row.Name!="Leeres Beet"&&row.Night+FrostLedger.Cover<row.Limit?Warning:Sub);  // ↳ Übergibt row.Name!="Leeres Beet"&&row.Night…
            y+=52;  // ↳ Ergänzt y um 52
        }  // ↳ Ende von Schleife über rows.Take(4)
        if(rows.Count>4){  // ↳ Führt den Zweig aus, wenn rows.Count>4
            int rest=rows.Skip(4).Sum(r=>r.Count);  // ↳ Initialisiert rest mit die Summe für rows.Skip(4)
            T(rest==1?"und 1 weiteres Beet":$"und {rest} weitere Beete",1062,y,353,15,Sub);  // ↳ Ruft T auf
        }  // ↳ Ende von Bedingung rows.Count>4
        Paragraph($"Vlies hält die Nacht am Beet um {FrostLedger.Cover} Grad wärmer. Bezahlt wird einmal je Frühling, gebucht unter „Vlies“ im Hofbuch.",1062,590,353,Sub,3,15,20);  // ↳ Ruft Paragraph auf
        if(current)T($"Restkasse   {Euro.Show(F.Money-order.Cost)}",1062,668,353,17,Mint);  // ↳ Ruft T auf, falls current
        else T(StaleOffer,1062,668,353,16,Warning);  // ↳ Sonst nennt die Zeile denselben Grund wie das gesperrte Bestätigen.
        CancelButton(1062,689,353,44,"Abbrechen",()=>fleeceReview=null,size:17,control:"Vlies abbrechen");  // ↳ Ruft CancelButton auf
        ConfirmButton(1062,741,353,44,"Für "+Euro.Show(order.Cost)+" legen",()=>{  // ↳ Ruft ConfirmButton auf
            fleeceReview=null;  // ↳ Setzt fleeceReview auf null
            if(App.Act(V.ConfirmFleece(order),true))chainBeds=1;  // ↳ Setzt chainBeds auf 1, falls App.Act(V.ConfirmFleece(order),true)
        },current?null:StaleOffer,size:17,control:"Vlies bestätigen");  // ↳ Ein veraltetes Angebot bleibt mit demselben Grund gesperrt wie die Zeile darüber.
    }  // ↳ Ende von FleeceReview

    // Eingreifen bei Spätfrost: Vlies legen und die Stärke der Folgen wählen.
    void FrostStrips(ChainLink focus)  // ↳ Definiert die Aktion FrostStrips
    {  // ↳ Beginn von FrostStrips
        int room=V.FleeceOffer(1).Room,most=Math.Max(1,room);  // ↳ Legt room, most vom Typ int an
        chainBeds=Math.Clamp(chainBeds,1,most);  // ↳ Setzt chainBeds auf den begrenzten Wert aus (chainBeds,1,most)
        var offer=V.FleeceOffer(chainBeds);  // ↳ Initialisiert offer mit V.FleeceOffer(chainBeds)
        int threat=F.Tiles.Count(V.FrostThreat);  // ↳ Initialisiert threat mit F.Tiles.Count(V.FrostThreat)
        bool marked=focus.Key=="fleece",reviewing=fleeceReview!=null;  // ↳ Legt marked, reviewing vom Typ bool an
        // Eine Haupthandlung je Fenster wie bei den anderen Ketten: der Weg des gewählten Glieds, beim Glied
        // Frostschutz „Prüfen“. Während der Prüfung führt allein das Bestätigen rechts.
        var go=ChainAction(focus);  // ↳ Initialisiert go mit ChainAction(focus)
        bool lay=offer.Ok&&!reviewing&&(marked||go==null);  // ↳ Initialisiert lay mit offer.Ok&&!reviewing&&(marked||go==null)
        if(!reviewing&&go is {} way)Button(1062,741,353,44,way.Label+"   ›",way.Run,!lay,size:17,control:"Kette handeln");  // ↳ Bietet „Kette handeln“ als Aktion an, falls !reviewing&&go is {} way
        Box(163,612,858,56,Deep,10);  // ↳ Ruft Box auf
        if(marked||reviewing)Frame(new(163,612,858,56),Ochre,10,2);  // ↳ Ruft Frame auf, falls marked||reviewing
        T("VLIES",181,630,440,14,Mint);  // ↳ Zeichnet den Text „VLIES“
        // Kurze Lage in der Zeile, die volle Begründung steht am gesperrten Feld.
        string state=room>0?$"{(room==1?"1 Beet":$"{room} Beete")} ohne Vlies   ·   {Euro.Show(FrostLedger.Fee)} je Beet   ·   {threat} gefährdet":  // ↳ Initialisiert state mit je nach room>0 entweder $"{(room==1?"1… oder V.FrostRule=…
            V.FrostRule==0?"Regel aus   ·   Vlies hätte keine Wirkung":F.Season!=0?"Vlies liegt nur im Frühling":  // ↳ Verknüpft die Teilausdrücke mit ==
            V.FrostGrace?"Erster Frühling   ·   am Beet erfriert noch nichts":offer.Reason;  // ↳ Ergänzt den Wert für state
        T(state,181,652,440,16,Milk);  // ↳ Ruft T auf
        Button(634,620,40,40,"−",()=>{chainBeds=Math.Max(1,chainBeds-1);fleeceReview=null;},  // ↳ Bietet „−“ als Aktion an
            blocked:room==0?offer.Reason:chainBeds>1?null:"Mindestens ein Beet wählen.",control:"Vlies weniger");  // ↳ Übergibt room==0?offer.Reason:chainBeds>1?null:"Min…
        T(room>0?$"{(chainBeds==1?"1 Beet":$"{chainBeds} Beete")}   ·   {Euro.Show(offer.Cost)}":"—",678,640,134,17,Milk,true);  // ↳ Ruft T auf
        Button(816,620,40,40,"+",()=>{chainBeds=Math.Min(most,chainBeds+1);fleeceReview=null;},  // ↳ Bietet „+“ als Aktion an
            blocked:room==0?offer.Reason:chainBeds<most?null:"Mehr Freilandbeete ohne Vlies gibt es nicht.",control:"Vlies mehr");  // ↳ Übergibt room==0?offer.Reason:chainBeds<most?null:"…
        Button(866,620,145,40,"Prüfen",()=>fleeceReview=offer,  // ↳ Bietet „Prüfen“ als Aktion an
            blocked:offer.Ok?null:offer.Reason,primary:lay,size:16,control:"Vlies legen");  // ↳ Übergibt offer.Ok?null:offer.Reason

        int rule=V.FrostRule;  // ↳ Initialisiert rule mit V.FrostRule
        Box(163,676,858,56,Deep,10);  // ↳ Ruft Box auf
        T("REGEL SPÄTFROST",181,694,395,14,Mint);  // ↳ Zeichnet den Text „REGEL SPÄTFROST“
        T(frostRuleBriefs[rule],181,716,395,16,Milk);  // ↳ Ruft T auf
        for(int k=0;k<4;k++){  // ↳ Wiederholt den Schritt, solange k<4
            int level=k;  // ↳ Initialisiert level mit k
            ChoiceButton(591+105*k,684,100,40,Valley.DryRuleNames[k],()=>{fleeceReview=null;App.Act(V.SetFrostRule(level));},level==rule,size:16,  // ↳ Ruft ChoiceButton auf
                control:"Spätfrost "+Valley.DryRuleNames[k],advice:frostRuleNotes[k]);  // ↳ Übergibt "Spätfrost "+Valley.DryRuleNames[k]
        }  // ↳ Ende von Zählschleife

        var past=V.FrostHistory;  // ↳ Initialisiert past mit V.FrostHistory
        if(past.Count==0){  // ↳ Führt den Zweig aus, wenn past.Count==0
            T("NOCH KEIN FRÜHLING MIT SPÄTFROST",181,750,830,14,Mint);  // ↳ Zeichnet den Text „NOCH KEIN FRÜHLING MIT SPÄTFROST“
            T("Nach dem ersten Frühling mit Spätfrost steht hier, was der Frost den Hof gekostet und was er eingebracht hat.",181,773,830,16,Sub);  // ↳ Ruft T auf
        }else{  // ↳ Ende von Bedingung past.Count==0
            var e=past[0];  // ↳ Initialisiert e mit past[0]
            T($"LETZTER FRÜHLING MIT SPÄTFROST   ·   {past.Count} IM HOFBUCH",181,750,830,14,Mint);  // ↳ Ruft T auf
            T($"Ab Tag {e.Start}   ·   {e.Nights} {(e.Nights==1?"Frostnacht":"Frostnächte")} bis {e.Low} °C   ·   {Valley.FrostStageName(e.Peak)}   ·   frostempfindliche Ware im Tal bis {100-e.Shortage} %",181,771,830,16,Milk);  // ↳ Ruft T auf
            T($"{e.Bitten} {(e.Bitten==1?"Frostnacht":"Frostnächte")} am Beet   ·   Tagesergebnis {Cash(e.During)} statt {Cash(e.Before)} in der Woche davor",181,790,830,15,Sub);  // ↳ Ruft T auf
        }  // ↳ Ende von Alternativzweig
    }  // ↳ Ende von FrostStrips
}  // ↳ Ende von Hud
