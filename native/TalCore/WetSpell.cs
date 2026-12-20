using System.Text.Json.Serialization;  // ↳ Importiert System.Text.Json.Serialization
using Bloom;  // ↳ Importiert Bloom
using static Bloom.Result;  // ↳ Importiert Bloom.Result
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Wirkungskette Dauerregen. Ein zweites Hauptbuch neben der Trockenheit, ebenfalls nur ganze Zahlen
// und Cent-Beträge. Die Kette liest das Wetter des Hofes und zieht selbst keine Zufallszahl.
// Knappheit und Vertrauen teilt sie mit der Trockenheit: Beide Lücken ergeben das Angebot im Tal.
public sealed record WetEpisode(int Start,int Days,int Peak,int Shortage,int Rot,decimal Before,decimal During)  // ↳ Definiert den Datensatz WetEpisode
{  // ↳ Beginn von WetEpisode
    internal bool Valid(int day)=>Start>=1&&Days>=1&&Start+Days<=day&&Peak is 2 or 3&&  // ↳ Valid liefert Start>=1&&Days>=1&&Start+Days<=day&&Peak…
        Shortage is >=0 and <=DryLedger.MaxShortage&&Rot is >=0 and <=DryLedger.Counter&&  // ↳ Ergänzt die Deklaration von Valid
        Euro.Valid(Math.Abs(Before))&&Euro.Valid(Math.Abs(During));  // ↳ Ruft Euro.Valid mit Math.Abs(Before) auf
}  // ↳ Ende von WetEpisode

public sealed class WetLedger  // ↳ Definiert die Klasse WetLedger
{  // ↳ Beginn von WetLedger
    public const int DefaultRule=1,Damp=5,Rain=8,Flood=11,Top=11,Soggy=93,Perishable=5,Records=8,Beds=4096;  // ↳ Legt DefaultRule, Damp, Rain, Flood, Top, Soggy, Perishable, Records, Beds vom Typ int an
    public const decimal Fee=8;  // ↳ Initialisiert Fee mit 8
    static readonly int[] Cap=[0,18,30,DryLedger.MaxShortage];  // ↳ Initialisiert Cap mit [0,18,30,DryLedger.MaxShortage]

    public int Rule=DefaultRule;  // ↳ Initialisiert Rule mit DefaultRule
    // Nässe im Boden des Tals, Tage der laufenden nassen Phase und fehlendes Angebot in Prozent.
    public int Soak,Days,Shortage;  // ↳ Legt Soak, Days, Shortage vom Typ int an
    // Verlauf der laufenden oder letzten nassen Phase. Risen ist der Tag, an dem zuletzt eine höhere Stufe begann.
    public int Peak,Most,Rot,Lost,Risen;  // ↳ Legt Peak, Most, Rot, Lost, Risen vom Typ int an
    public decimal Paid;  // ↳ Legt Paid vom Typ decimal an
    // Freilandbeete mit Drainage, aufsteigend nach Nummer.
    public List<int> Drained=[];  // ↳ Initialisiert Drained mit []
    public List<WetEpisode> Past=[];  // ↳ Initialisiert Past mit []

    public static int StageOf(int soak)=>soak<Damp?0:soak<Rain?1:soak<Flood?2:3;  // ↳ StageOf liefert je nach soak<Damp entweder 0 oder soak<Rain?1:soak<…
    // Regen hebt die Nässe um Gain, jeder Tag ohne Niederschlag senkt sie um Drying, Schnee um 1. Nach vier
    // Tagen ohne Niederschlag liegt sie deshalb immer unter Damp: Nässe und Trockenheit laufen nie zugleich.
    public const int Gain=3,Drying=2;  // ↳ Legt Gain, Drying vom Typ int an
    public static int Change(string weather)=>weather switch{"rain"=>Gain,"snow"=>-1,_=>-Drying};  // ↳ Change liefert den passenden Fall für weather
    [JsonIgnore] public int Stage=>StageOf(Soak);  // ↳ Stage liefert StageOf(Soak)
    [JsonIgnore] public int Gap=>Rule==0?0:Shortage;  // ↳ Gap liefert je nach Rule==0 entweder 0 oder Shortage
    [JsonIgnore] public int Limit=>Cap[Rule];  // ↳ Limit liefert Cap[Rule]
    public (int Missing,int Grade) Toll(int rot)=>Rule switch{  // ↳ Toll liefert den passenden Fall für Rule
        1=>(rot>=4?1:0,rot>=2?-1:0),  // ↳ Für 1 gilt (rot>=4?1:0,rot>=2?-1:0)
        2=>(rot>=5?2:rot>=3?1:0,rot>=2?-1:0),  // ↳ Für 2 gilt (rot>=5?2:rot>=3?1:0,rot>=2?-1:0)
        3=>(rot>=6?3:rot>=4?2:rot>=2?1:0,rot>=1?-1:0),  // ↳ Für 3 gilt (rot>=6?3:rot>=4?2:rot>=2?1:0,rot>=1?-1:0)
        _=>(0,0)  // ↳ Für _ gilt (0,0)
    };  // ↳ Ende von Toll

    internal bool Valid(int day,int next)  // ↳ Definiert Valid mit Rückgabetyp bool
    {  // ↳ Beginn von Valid
        if(Rule is <0 or >3||Soak is <0 or >Top||Days<0||Days>day||(Days==0)!=(Stage==0)||Shortage is <0 or >DryLedger.MaxShortage||  // ↳ Liefert false, falls Rule is <0 or >3||Soak is <0 or…
           Peak is <0 or >3||Days>0&&Peak<Stage||Most is <0 or >DryLedger.MaxShortage||Rot is <0 or >DryLedger.Counter||  // ↳ Ergänzt die Bedingung Rule is <0 or >3||Soak is <0 or…
           Lost is <0 or >DryLedger.Counter||Risen<0||Risen>day||!Euro.Valid(Paid)||  // ↳ Ergänzt die Bedingung Rule is <0 or >3||Soak is <0 or…
           Drained is not {Count:<=Beds}||Past is not {Count:<=Records})return false;  // ↳ Ergänzt die Bedingung Rule is <0 or >3||Soak is <0 or…
        int previous=0;  // ↳ Initialisiert previous mit 0
        foreach(int id in Drained){  // ↳ Verarbeitet jedes id aus Drained
            if(id<=previous||id>=next)return false;  // ↳ Liefert false, falls id<=previous||id>=next
            previous=id;  // ↳ Setzt previous auf id
        }  // ↳ Ende von Schleife über Drained
        int last=day+1;  // ↳ Initialisiert last mit day+1
        foreach(var e in Past){  // ↳ Verarbeitet jedes e aus Past
            if(e==null||!e.Valid(day)||e.Start+e.Days>last)return false;  // ↳ Liefert false, falls e==null||!e.Valid(day)||e.Start+e…
            last=e.Start;  // ↳ Setzt last auf e.Start
        }  // ↳ Ende von Schleife über Past
        return true;  // ↳ Liefert true
    }  // ↳ Ende von Valid
}  // ↳ Ende von WetLedger

// Angebot für eine Drainage. Sites nennt die Beete in der Reihenfolge, in der sie gelegt würden.
public sealed record DrainageOffer(int Beds,decimal Cost,int Room,IReadOnlyList<int> Sites,string Reason)  // ↳ Definiert den Datensatz DrainageOffer
{  // ↳ Beginn von DrainageOffer
    public bool Ok=>Reason=="";  // ↳ Ok liefert Reason==""
    internal int Day {get;init;}  // ↳ Definiert die Eigenschaft Day vom Typ int
    internal int Revision {get;init;}  // ↳ Definiert die Eigenschaft Revision vom Typ int
    internal decimal Cash {get;init;}  // ↳ Definiert die Eigenschaft Cash vom Typ decimal
    // Dasselbe Angebot am selben Stand des Hofes. Die Liste zählt nach Inhalt, nicht nach Objekt.
    public bool Equals(DrainageOffer? o)=>o is not null&&Beds==o.Beds&&Cost==o.Cost&&Room==o.Room&&Reason==o.Reason&&  // ↳ Equals liefert o is not null&&Beds==o.Beds&&Cost==o…
        Day==o.Day&&Revision==o.Revision&&Cash==o.Cash&&Sites.SequenceEqual(o.Sites);  // ↳ Verknüpft die Teilausdrücke mit ==
    public override int GetHashCode()=>HashCode.Combine(Beds,Cost,Room,Reason,Day,Revision,Cash,Sites.Count);  // ↳ GetHashCode liefert HashCode.Combine(Beds,Cost,Room,Reason,Day…
}  // ↳ Ende von DrainageOffer

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    public static string WetStageName(int stage)=>stage switch{1=>"Nasse Tage",2=>"Dauerregen",3=>"Land unter",_=>"Normale Witterung"};  // ↳ WetStageName liefert den passenden Fall für stage
    public int WetRule=>S.Wet?.Rule??WetLedger.DefaultRule;  // ↳ WetRule liefert S.Wet?.Rule oder ersatzweise WetLedger.DefaultRul…
    public int Soak=>S.Wet?.Soak??0;  // ↳ Soak liefert S.Wet?.Soak oder ersatzweise 0
    public int WetStage=>WetLedger.StageOf(Soak);  // ↳ WetStage liefert WetLedger.StageOf(Soak)
    public int WetDays=>S.Wet?.Days??0;  // ↳ WetDays liefert S.Wet?.Days oder ersatzweise 0
    public bool WetAftermath=>S.Wet is {} w&&w.Stage==0&&w.Gap>0;  // ↳ WetAftermath liefert S.Wet is {} w&&w.Stage==0&&w.Gap>0
    public IReadOnlyList<WetEpisode> WetHistory=>S.Wet?.Past??(IReadOnlyList<WetEpisode>)Array.Empty<WetEpisode>();  // ↳ WetHistory liefert S.Wet?.Past oder ersatzweise (IReadOnlyList<WetEp…
    public decimal DrainagePaid=>S.Wet?.Paid??0;  // ↳ DrainagePaid liefert S.Wet?.Paid oder ersatzweise 0
    public bool Drained(int site)=>S.Wet?.Drained.BinarySearch(site)>=0;  // ↳ Drained liefert S.Wet?.Drained.BinarySearch(site)>=0
    int DryGap=>S.Dry?.Gap??0;  // ↳ DryGap liefert S.Dry?.Gap oder ersatzweise 0
    int WetGap=>S.Wet?.Gap??0;  // ↳ WetGap liefert S.Wet?.Gap oder ersatzweise 0
    // Vertrauen und Stimmung der Haushalte gelten, sobald eine der Wetterregeln Folgen hat.
    bool ChainRules=>DryRule>0||WetRule>0||FrostRule>0;  // ↳ ChainRules liefert DryRule>0||WetRule>0||FrostRule>0
    // Die Kette, deren Lage der Talbote zuerst nennt. Bei ruhiger Lage die Trockenheit.
    // Ohne Trockenheit, Nässe und Spätfrost führt ein angesagter oder fallender Gewitterguss, solange die Regel „Dauerregen“ gilt,
    // sonst eine Hitzewelle. So öffnet die Hofpost zur Hitzewelle die Kette Hitze.
    public string LeadingChain=>ChainHeadline() is {Length:>0} head?(head==FrostHeadline()?"frost":head==WetHeadline()?"wet":"drought"):  // ↳ LeadingChain liefert je nach ChainHeadline() is… entweder (head==FrostHeadl… oder StormHeadline()!…
        StormHeadline()!=""?"downpour":HeatWaveHeadline()!=""?"heat":"drought";  // ↳ Verknüpft die Teilausdrücke mit !=
    // Schlagzeile für Talbote und Einstieg: die Lage der drei Ketten, sonst ein Gewitterguss mit Folgen.
    public string StormHeadline()=>ChainHeadline()==""&&WetRule>0?DownpourHeadline():"";  // ↳ StormHeadline liefert je nach ChainHeadline()=… entweder DownpourHeadline(… oder ""
    public CausalChain Chain(string key)=>key switch{"wet"=>WetChain(),"frost"=>FrostChain(),"heat"=>HeatChain(),"downpour"=>DownpourChain(),_=>DroughtChain()};  // ↳ Chain liefert den passenden Fall für key
    // Die Ursache der größten Lücke bestimmt, wie tief ein leer ausgegangener Haushalt das Vertrauen senkt.
    int Grudge=>DryLedger.GrudgeOf(FrostGap>DryGap&&FrostGap>WetGap?FrostRule:DryGap>=WetGap?DryRule:WetRule);  // ↳ Grudge liefert DryLedger.GrudgeOf(FrostGap>DryGap&&FrostG…

    // Wie bei den Trockenperioden: Eine laufende Zusage muss nach dem Laden denselben Preis ergeben.
    bool WetRuleBound=>Selling&&(S.Wet is {Shortage:>0}||S.Dry is {} trust&&trust.Trust.Any(t=>t!=0));  // ↳ WetRuleBound liefert Selling&&(S.Wet is {Shortage:>0}||S.Dry is…
    public Result SetWetRule(int level)  // ↳ Definiert SetWetRule mit Rückgabetyp Result
    {  // ↳ Beginn von SetWetRule
        if(level is <0 or >3)return No("Unbekannte Regelstufe.");  // ↳ Meldet die Ablehnung „Unbekannte Regelstufe.“, falls level is <0 or >3
        if(level==WetRule)return Yes("Dauerregen · "+DryRuleNames[level]);  // ↳ Ruft Yes auf, falls level==WetRule
        if(WetRuleBound)return No(RuleBound);  // ↳ Ruft No mit RuleBound auf, falls WetRuleBound
        var w=S.Wet??=new();  // ↳ Initialisiert w mit S.Wet??=new()
        w.Rule=level;  // ↳ Setzt w.Rule auf level
        // Wie bei der Trockenheit: Die Lücke gilt sofort höchstens bis zur Grenze der neuen Stufe.
        if(level>0)w.Shortage=Math.Min(w.Shortage,w.Limit);  // ↳ Setzt w.Shortage auf den kleineren Wert aus (w.Shortage,w.Limit), falls level>0
        Revision++;  // ↳ Erhöht Revision um eins
        return Yes("Dauerregen · "+DryRuleNames[level]+(level==0?" · ohne Folgen für Hof und Markt":""));  // ↳ Ruft Yes auf
    }  // ↳ Ende von SetWetRule

    // Alle Wetterregeln in einem Schritt, damit eine Vorgabe der Spielregeln ganz oder gar nicht gilt.
    public Result SetChainRules(int dry,int wet,int frost)  // ↳ Definiert SetChainRules mit Rückgabetyp Result
    {  // ↳ Beginn von SetChainRules
        if(dry is <0 or >3||wet is <0 or >3||frost is <0 or >3)return No("Unbekannte Regelstufe.");  // ↳ Meldet die Ablehnung „Unbekannte Regelstufe.“, falls dry is <0 or >3||wet is <0 or >3||frost…
        // Erst prüfen, dann setzen: Während einer Zusage bleibt jede gebundene Regel gesperrt.
        if(dry!=DryRule&&DryRuleBound||wet!=WetRule&&WetRuleBound||frost!=FrostRule&&FrostRuleBound)return No(RuleBound);  // ↳ Ruft No mit RuleBound auf, falls dry!=DryRule&&DryRuleBound||wet!…
        SetDryRule(dry);  // ↳ Ruft SetDryRule mit dry auf
        SetWetRule(wet);  // ↳ Ruft SetWetRule mit wet auf
        SetFrostRule(frost);  // ↳ Ruft SetFrostRule mit frost auf
        return Yes($"Trockenperioden · {DryRuleNames[dry]}   ·   Dauerregen · {DryRuleNames[wet]}   ·   Spätfrost · {DryRuleNames[frost]}");  // ↳ Ruft Yes mit $"Trockenperioden ·… auf
    }  // ↳ Ende von SetChainRules

    // Verderbliche Ware fehlt im Tal zuerst. Verarbeitete Ware folgt ihrer Zutat zur Hälfte.
    static int WetSensitivity(string good)  // ↳ Definiert WetSensitivity mit Rückgabetyp int
    {  // ↳ Beginn von WetSensitivity
        if(Atlas.Profiles.ContainsKey(good)){  // ↳ Führt den Zweig aus, wenn Atlas.Profiles.ContainsKey(good)
            int keep=ShelfLife(good);  // ↳ Initialisiert keep mit ShelfLife(good)
            return keep<=WetLedger.Perishable?150:keep<=9?100:50;  // ↳ Liefert je nach keep<=WetLedger… entweder 150 oder keep<=9?100:50
        }  // ↳ Ende von Bedingung Atlas.Profiles.ContainsKey(good)
        return Content.Recipe(good)&&Content.Goods.TryGetValue(good,out var jar)?WetSensitivity(jar.Input)/2:0;  // ↳ Liefert je nach Content.Recipe(good… entweder WetSensitivity… oder 0
    }  // ↳ Ende von WetSensitivity

    // Wie viele Nässestufen ein Beet verträgt, bevor sich Wasser an den Wurzeln staut. Sand leitet am
    // besten ab, Ton am schlechtesten. Verdichteter Boden, eine Senke und verderbliche Kulturen vertragen
    // je eine Stufe weniger, eine Drainage zwei mehr.
    public int DrainageOf(Tile t)  // ↳ Definiert DrainageOf mit Rückgabetyp int
    {  // ↳ Beginn von DrainageOf
        if(By(t.Id) is not {} site)return 3;  // ↳ Liefert 3, falls By(t.Id) is not {} site
        var centre=CentreOf(site);  // ↳ Initialisiert centre mit CentreOf(site)
        int stages=ClimateGrid.GroundAt(S.Seed,centre) switch{SoilKind.Sand=>2,SoilKind.Ton=>0,_=>1};  // ↳ Initialisiert stages mit den passenden Fall für ClimateGrid.GroundAt(S.Seed,centre)
        if(FloraAt(centre).Compaction>74)stages--;  // ↳ Verringert stages um eins, falls FloraAt(centre).Compaction>74
        if(Sunken(site))stages--;  // ↳ Verringert stages um eins, falls Sunken(site)
        if(t.Crop!=""&&ShelfLife(t.Crop)<=WetLedger.Perishable)stages--;  // ↳ Verringert stages um eins, falls t.Crop!=""&&ShelfLife(t.Crop)<=WetLedger…
        return Math.Min(3,Math.Max(0,stages)+(Drained(t.Id)?2:0));  // ↳ Liefert den kleineren Wert aus (3,Math.Max(0,stages)+(Drained(t.Id)?2:0))
    }  // ↳ Ende von DrainageOf
    // In eine Senke läuft bei Regen das Wasser der Umgebung. Gemessen wird wie in der Feuchtekarte an der Mitte
    // des Beets, nur das Gelände der Erdarbeiten zählt. Ohne Erdarbeiten ist das Tal eben und keine Senke da.
    bool Sunken(Site site)=>S.Terrain!=null&&Climate.Lie(CentreOf(site)).Hollow>ClimateGrid.Sink;  // ↳ Sunken liefert S.Terrain!=null&&Climate.Lie(CentreOf(site…
    public bool Sunken(Tile t)=>By(t.Id) is {Kind:"bed"} site&&Sunken(site);  // ↳ Sunken liefert By(t.Id) is {Kind:"bed"} site&&Sunken(site…
    public string BedSoil(Tile t)=>By(t.Id) is {} site?ClimateGrid.GroundAt(S.Seed,CentreOf(site)) switch{  // ↳ BedSoil liefert je nach By(t.Id) is {} site entweder ClimateGrid… oder ""
        SoilKind.Sand=>"Sand",SoilKind.Humus=>"Humus",SoilKind.Ton=>"Ton",_=>"Lehm"}:"";  // ↳ Für SoilKind.Sand gilt "Sand"
    // Ab welcher Stufe sich im Beet Wasser staut, in Worten für Pflanzenverlauf und Angebot.
    public static string ToleranceName(int stages)=>stages switch{<=0=>"ab nassen Tagen",1=>"ab Dauerregen",2=>"erst bei Land unter",_=>"gar nicht"};  // ↳ ToleranceName liefert den passenden Fall für stages
    // Steht das Beet bei diesem Wasserstand heute im Wasser?
    public bool Waterlogged(Tile t,int water)=>S.Wet is {Rule:>0,Stage:>0} w&&t.Crop!=""&&water>=WetLedger.Soggy&&Outdoors(t)&&w.Stage>DrainageOf(t);  // ↳ Waterlogged liefert S.Wet is {Rule:>0,Stage:>0} w&&t.Crop!…
    public bool Waterlogged(Tile t)=>Waterlogged(t,Game.Moisture(t));  // ↳ Waterlogged liefert Waterlogged(t,Game.Moisture(t))
    // Eigene Linien zählen die Fäulnisnächte nach ihrer Widerstandskraft wie die Stresstage einer Trockenperiode.
    public (int Missing,int Grade) WetToll(Tile t)=>History(t) is {Rot:>0} r&&S.Wet is {Rule:>0} w?w.Toll(StressNights(t,r.Rot)):(0,0);  // ↳ WetToll liefert je nach History(t) is {Rot:>0}… entweder w.Toll(StressNigh… oder (0,0)
    // Stück, die eine Wetterfolge über Dauerschaden und eine vorrangige Folge hinaus kostet. Gerechnet wird
    // mit der Ernteprognose des Anbaukerns, damit Vorschau, Ernte und Zähler dieselbe Mindesternte kennen.
    int TollLoss(Tile t,int before,int toll)  // ↳ Definiert TollLoss mit Rückgabetyp int
    {  // ↳ Beginn von TollLoss
        if(t.Crop==""||toll<=before||History(t) is not {} r)return 0;  // ↳ Liefert 0, falls t.Crop==""||toll<=before||History(t) is…
        int other=Nature.Damage>0?r.Missing:0,bred=BredYield(t,r);  // ↳ Legt other, bred vom Typ int an
        return Game.CycleYield(t,Math.Max(other,before)-bred)-Game.CycleYield(t,Math.Max(other,toll)-bred);  // ↳ Beide Vergleichserträge betreffen die ganze Runde. Die Restmenge gehört nur zur nächsten Fahrt.
    }  // ↳ Ende von TollLoss
    // Tatsächlich verfaulte Stück, soweit sie über den Trockenstress derselben Ernte hinausgehen.
    public int WetLoss(Tile t)=>TollLoss(t,DryToll(t).Missing,WetToll(t).Missing);  // ↳ WetLoss liefert TollLoss(t,DryToll(t).Missing,WetToll(t)…

    // Durchschnittliches Tagesergebnis einer Phase von heute zurück und in der Woche davor.
    (decimal Before,decimal During,int Count) SpellResult(int days)  // ↳ Definiert SpellResult mit Rückgabetyp (decimal Before,decimal During,int Count)
    {  // ↳ Beginn von SpellResult
        int start=F.Day-days+1;  // ↳ Initialisiert start mit F.Day-days+1
        var during=F.Reports.Where(r=>r.Day>=start).ToList();  // ↳ Initialisiert during mit eine Liste aus F.Reports.Where(r=>r.Day>=start)
        return (Average(F.Reports.Where(r=>r.Day<start).TakeLast(7)),Average(during),during.Count);  // ↳ Liefert (Average(F.Reports.Where(r=>r.Day<start)…
    }  // ↳ Ende von SpellResult
    public (decimal Before,decimal During,int Count) WetResult()=>WetDays==0?(0,0,0):SpellResult(WetDays);  // ↳ WetResult liefert je nach WetDays==0 entweder (0,0,0) oder SpellResult…

    // Einmal je Tagesabschluss, nach der Trockenheit und vor dem Vertrauen der Haushalte.
    void WetDawn(Report report)  // ↳ Definiert die Aktion WetDawn
    {  // ↳ Beginn von WetDawn
        var w=S.Wet??=new();  // ↳ Initialisiert w mit S.Wet??=new()
        int before=w.Stage;  // ↳ Initialisiert before mit w.Stage
        w.Soak=Math.Clamp(w.Soak+WetLedger.Change(F.Weather),0,WetLedger.Top);  // ↳ Setzt w.Soak auf den begrenzten Wert aus (w.Soak+WetLedger.Change(F.Weather),0…
        int now=w.Stage;  // ↳ Initialisiert now mit w.Stage
        var events=report.Log.Events;  // ↳ Initialisiert events mit report.Log.Events
        if(now>0){  // ↳ Führt den Zweig aus, wenn now>0
            if(w.Days==0){w.Peak=0;w.Most=w.Shortage;w.Rot=0;}  // ↳ Führt den Zweig aus, wenn w.Days==0
            w.Days=Math.Min(w.Days+1,F.Day);  // ↳ Setzt w.Days auf den kleineren Wert aus (w.Days+1,F.Day)
            if(now>w.Peak){  // ↳ Führt den Zweig aus, wenn now>w.Peak
                w.Peak=now;w.Risen=F.Day;  // ↳ Setzt w.Peak auf now
                events.Add(w.Rule==0?$"{WetStageName(now)} · der Boden ist gesättigt.":now switch{  // ↳ Ergänzt w.Rule==0?$"{WetStageName(now)}… in events
                    1=>"Nasse Tage · Der Boden ist gesättigt. Auf schwerem Boden staut sich das Wasser an den Wurzeln.",  // ↳ Für 1 gilt "Nasse Tage · Der Boden ist gesättigt. Auf…
                    2=>"Dauerregen · Auch Lehm und Humus stauen jetzt Wasser. Verderbliche Ware wird im Tal knapper.",  // ↳ Für 2 gilt "Dauerregen · Auch Lehm und Humus stauen…
                    _=>"Land unter · Selbst sandiger Boden nimmt nichts mehr auf. Reifes ernten und Drainage prüfen."});  // ↳ Für _ gilt "Land unter · Selbst sandiger Boden nimmt…
            }  // ↳ Ende von Bedingung now>w.Peak
        }else if(w.Days>0){  // ↳ Ende von Bedingung now>0
            int start=F.Day-w.Days;  // ↳ Initialisiert start mit F.Day-w.Days
            if(w.Peak>=2){  // ↳ Führt den Zweig aus, wenn w.Peak>=2
                w.Past.Insert(0,new(start,w.Days,w.Peak,w.Most,w.Rot,  // ↳ Ruft w.Past.Insert auf
                    Average(F.Reports.Where(r=>r.Day<start).TakeLast(7)),  // ↳ Übergibt Average(F.Reports.Where(r=>r.Day<start)…
                    Average(F.Reports.Where(r=>r.Day>=start).Append(report))));  // ↳ Übergibt Average(F.Reports.Where(r=>r.Day>=start)…
                if(w.Past.Count>WetLedger.Records)w.Past.RemoveAt(WetLedger.Records);  // ↳ Ruft w.Past.RemoveAt mit WetLedger.Records auf, falls w.Past.Count>WetLedger.Records
            }  // ↳ Ende von Bedingung w.Peak>=2
            events.Add($"Der Boden ist abgetrocknet. {(w.Peak==1?"Die nassen Tage enden":w.Peak==2?"Der Dauerregen endet":"Das Land ist wieder frei")} nach {w.Days} Tagen."+  // ↳ Ergänzt $"Der Boden ist abgetrocknet. {… in events
                (w.Gap>0?" Das Angebot verderblicher Ware erholt sich erst in den nächsten Tagen.":""));  // ↳ Ergänzt die Argumente von events.Add
            w.Days=0;  // ↳ Setzt w.Days auf 0
        }  // ↳ Ende von Bedingung w.Days>0
        w.Shortage=w.Rule>0&&now>=2?Math.Min(Math.Max(w.Limit,w.Shortage),w.Shortage+w.Rule*now):Math.Max(0,w.Shortage-3);  // ↳ Setzt w.Shortage auf je nach w.Rule>0&&now>=2 entweder Math.Min(Math.Max… oder Math.Max(0,w…
        if(w.Shortage>w.Limit)w.Shortage=Math.Max(w.Limit,w.Shortage-3);  // ↳ Setzt w.Shortage auf den größeren Wert aus (w.Limit,w.Shortage-3), falls w.Shortage>w.Limit
        if(w.Days>0)w.Most=Math.Max(w.Most,w.Shortage);  // ↳ Setzt w.Most auf den größeren Wert aus (w.Most,w.Shortage), falls w.Days>0
        w.Drained.RemoveAll(id=>By(id)?.Kind!="bed");  // ↳ Ruft w.Drained.RemoveAll auf
    }  // ↳ Ende von WetDawn

    // Freilandbeete ohne Drainage, das gefährdetste zuerst: schwerer Boden vor leichtem, bepflanzt vor leer.
    List<Tile> DrainCandidates()=>F.Tiles.Where(t=>Outdoors(t)&&!Drained(t.Id))  // ↳ DrainCandidates liefert eine Liste aus F.Tiles.Where(t=>Outdoors(t)&&!Drained(t…
        .OrderBy(DrainageOf).ThenBy(t=>t.Crop==""?1:0).ThenBy(t=>t.Id).ToList();  // ↳ Ergänzt die Argumente von F.Tiles.Where(t=>Outdoors(t…
    // Vorschau und Buchung rechnen mit derselben Funktion.
    public DrainageOffer DrainOffer(int beds)  // ↳ Definiert DrainOffer mit Rückgabetyp DrainageOffer
    {  // ↳ Beginn von DrainOffer
        var open=WetRule==0?[]:DrainCandidates();  // ↳ Initialisiert open mit je nach WetRule==0 entweder [] oder DrainCandidates()
        int room=open.Count;  // ↳ Initialisiert room mit open.Count
        decimal cost=Euro.Round(Math.Clamp(beds,0,WetLedger.Beds)*WetLedger.Fee);  // ↳ Initialisiert cost mit den gerundeten Wert aus (Math.Clamp(beds,0,WetLedger.Beds…
        string reason=WetRule==0?"Die Regel „Dauerregen“ ist aus. Eine Drainage hätte keine Wirkung.":  // ↳ Initialisiert reason mit je nach WetRule==0 entweder "Die Regel… oder room==0?(F.Tiles…
            room==0?(F.Tiles.Any(Outdoors)?"Alle Freilandbeete haben bereits eine Drainage.":"Lege zuerst ein Beet im Freiland an."):  // ↳ Verknüpft die Teilausdrücke mit ==
            beds<1?"Mindestens ein Beet wählen.":  // ↳ Verknüpft die Teilausdrücke mit <
            beds>room?$"Ohne Drainage {(room==1?"ist nur noch 1 Beet":$"sind nur noch {room} Beete")}.":  // ↳ Verknüpft die Teilausdrücke mit >
            F.Money<cost?$"Für die Drainage fehlen {Euro.Show(cost-F.Money)}.":  // ↳ Verknüpft die Teilausdrücke mit <
            !WaterBudget(cost)?"Der heutige Buchungsrahmen ist ausgeschöpft.":"";  // ↳ Ergänzt den Wert für reason
        return new(beds,cost,room,open.Take(Math.Clamp(beds,0,room)).Select(t=>t.Id).ToList(),reason){Day=F.Day,Revision=Revision,Cash=F.Money};  // ↳ Liefert eine neue Instanz mit (beds,cost,room,open.Take(Math.Clamp(beds…
    }  // ↳ Ende von DrainOffer
    public Result LayDrainage(int beds)=>ConfirmDrainage(DrainOffer(beds));  // ↳ LayDrainage liefert ConfirmDrainage(DrainOffer(beds))

    // Gebucht wird nur das Angebot, das die Spielerin geprüft hat. Ein zweiter Klick oder ein inzwischen
    // geänderter Hof führt zurück zur Auswahl.
    public Result ConfirmDrainage(DrainageOffer quote)  // ↳ Definiert ConfirmDrainage mit Rückgabetyp Result
    {  // ↳ Beginn von ConfirmDrainage
        if(quote==null)return No("Wähle die Beete erneut.");  // ↳ Meldet die Ablehnung „Wähle die Beete erneut.“, falls quote==null
        var offer=DrainOffer(quote.Beds);  // ↳ Initialisiert offer mit DrainOffer(quote.Beds)
        if(offer!=quote)return No("Die Beete oder die Kasse haben sich geändert. Prüfe das Angebot erneut.");  // ↳ Ruft No auf, falls offer!=quote
        if(!offer.Ok)return No(offer.Reason);  // ↳ Ruft No mit offer.Reason auf, falls !offer.Ok
        var w=S.Wet??=new();  // ↳ Initialisiert w mit S.Wet??=new()
        Pay("Drainage",offer.Cost);  // ↳ Ruft Pay auf
        w.Drained.AddRange(offer.Sites);  // ↳ Ruft w.Drained.AddRange mit offer.Sites auf
        w.Drained.Sort();  // ↳ Ruft w.Drained.Sort auf
        w.Paid=Math.Min(1_000_000_000m,w.Paid+offer.Cost);  // ↳ Setzt w.Paid auf den kleineren Wert aus (1_000_000_000m,w.Paid+offer.Cost)
        Revision++;  // ↳ Erhöht Revision um eins
        return Yes($"Drainage in {(offer.Beds==1?"1 Beet":$"{offer.Beds} Beeten")} gelegt   ·   −{Euro.Show(offer.Cost)}");  // ↳ Ruft Yes auf
    }  // ↳ Ende von ConfirmDrainage

    // Kurzfassung für Talbote, Hofpost und lokale Assistenz. Leer, solange nichts auffällt.
    public string WetHeadline()  // ↳ Definiert WetHeadline mit Rückgabetyp string
    {  // ↳ Beginn von WetHeadline
        if(S.Wet is not {} w)return "";  // ↳ Liefert "", falls S.Wet is not {} w
        int stage=w.Stage;  // ↳ Initialisiert stage mit w.Stage
        if(stage==0&&!WetAftermath)return "";  // ↳ Liefert "", falls stage==0&&!WetAftermath
        string head=stage>0?$"{WetStageName(stage)} · Tag {w.Days} der Nässe":"Nach dem Dauerregen";  // ↳ Initialisiert head mit je nach stage>0 entweder $"{WetStageName… oder "Nach dem…
        if(w.Rule==0)return stage>0?head:"";  // ↳ Liefert je nach stage>0 entweder head oder "", falls w.Rule==0
        int logged=F.Tiles.Count(t=>t.Crop!=""&&Outdoors(t)&&stage>DrainageOf(t));  // ↳ Initialisiert logged mit F.Tiles.Count(t=>t.Crop!=""&&Outdoors(t…
        string beds=logged>0?$" · {(logged==1?"1 Beet":$"{logged} Beete")} in Staunässe":"";  // ↳ Initialisiert beds mit je nach logged>0 entweder $" · {(logged=… oder ""
        string market=w.Gap>0?$" · verderbliche Ware im Tal {100-w.Gap} %":"";  // ↳ Initialisiert market mit je nach w.Gap>0 entweder $" · verderbliche… oder ""
        return head+beds+market;  // ↳ Liefert head+beds+market
    }  // ↳ Ende von WetHeadline
    // Eine Zeile für Talbote und Einstieg. Eine laufende Trockenperiode, ein laufender Dauerregen oder Spätfrost
    // steht immer vorn. Darunter zählt die größere Lücke im Tal, trockene oder nasse Tage und Frostnächte wiegen
    // wie eine Lücke von 10 %. Eine Regel, die aus ist, zählt nur mit und steht hinten.
    public string ChainHeadline()  // ↳ Definiert ChainHeadline mit Rückgabetyp string
    {  // ↳ Beginn von ChainHeadline
        string dry=DryHeadline(),wet=WetHeadline(),frost=FrostHeadline();  // ↳ Legt dry, wet, frost vom Typ string an
        static int Weight(int rule,int stage,int gap)=>rule==0?0:stage>=2?100+stage:stage==1?Math.Max(gap,DryLedger.Scarce):Math.Max(gap,1);  // ↳ Definiert die lokale Funktion Weight
        int a=Weight(DryRule,DryStage,DryGap),b=Weight(WetRule,WetStage,WetGap);  // ↳ Legt a, b vom Typ int an
        string pair=dry==""||wet==""?dry+wet:b>a||b==a&&WetStage>0?wet:dry;  // ↳ Initialisiert pair mit je nach dry==""||wet=="" entweder dry+wet oder b>a||b==a&&WetSta…
        if(frost==""||pair=="")return pair+frost;  // ↳ Liefert pair+frost, falls frost==""||pair==""
        // Spätfrost zählt mit der Stufe der heutigen oder einer der letzten Nächte.
        int alert=Math.Max(FrostStage,FrostTonight.Stage),c=Weight(FrostRule,alert,FrostGap),p=pair==wet?b:a;  // ↳ Legt alert, c, p vom Typ int an
        return c>p||c==p&&alert>0?frost:pair;  // ↳ Liefert je nach c>p||c==p&&alert>0 entweder frost oder pair
    }  // ↳ Ende von ChainHeadline
    // Nur an dem Tag, an dem in der laufenden nassen Phase eine höhere Stufe beginnt.
    string? WetNotice()  // ↳ Definiert WetNotice mit Rückgabetyp string?
    {  // ↳ Beginn von WetNotice
        if(S.Wet is not {Rule:>0,Days:>0} w||w.Risen!=F.Day)return null;  // ↳ Liefert null, falls S.Wet is not {Rule:>0,Days:>0} w||w…
        int logged=F.Tiles.Count(t=>t.Crop!=""&&Outdoors(t)&&w.Stage>DrainageOf(t));  // ↳ Initialisiert logged mit F.Tiles.Count(t=>t.Crop!=""&&Outdoors(t…
        return w.Peak switch{  // ↳ Liefert den passenden Fall für w.Peak
            1=>"Nasse Tage · Schwerer Boden staut das Wasser. Prüfe, welche Beete auf Ton stehen.",  // ↳ Für 1 gilt "Nasse Tage · Schwerer Boden staut das…
            2=>logged>0?$"Dauerregen · {(logged==1?"1 Beet steht":$"{logged} Beete stehen")} im Wasser. Ernte Reifes und prüfe die Drainage.":  // ↳ Für 2 gilt je nach logged>0 entweder $"Dauerregen · {… oder "Dauerregen ·…
                "Dauerregen · Deine Beete halten stand. Verderbliche Ware wird im Tal knapper.",  // ↳ Vervollständigt den Rückgabewert von WetNotice
            _=>"Land unter · Auch leichter Boden staut Wasser. Frische Ware ist im Tal gefragt."  // ↳ Für _ gilt "Land unter · Auch leichter Boden staut…
        };  // ↳ Ende von WetNotice
    }  // ↳ Ende von WetNotice

    // Die zwölf Glieder in der Reihenfolge ihrer Wirkung. Alle Werte stammen aus dem laufenden Spielstand.
    public CausalChain WetChain()  // ↳ Definiert WetChain mit Rückgabetyp CausalChain
    {  // ↳ Beginn von WetChain
        var w=S.Wet;  // ↳ Initialisiert w mit S.Wet
        int rule=WetRule,stage=WetStage,soak=Soak,days=WetDays,gap=WetGap;  // ↳ Legt rule, stage, soak, days, gap vom Typ int an
        bool on=rule>0;  // ↳ Initialisiert on mit rule>0
        var open=F.Tiles.Where(Outdoors).ToList();  // ↳ Initialisiert open mit eine Liste aus F.Tiles.Where(Outdoors)
        var beds=open.Where(t=>t.Crop!="").ToList();  // ↳ Initialisiert beds mit eine Liste aus open.Where(t=>t.Crop!="")
        int logged=beds.Count(t=>Waterlogged(t)),drained=open.Count(t=>Drained(t.Id));  // ↳ Legt logged, drained vom Typ int an
        // Gefährdet ist ein Beet ohne Drainage, das spätestens bei Dauerregen Wasser staut.
        int exposed=open.Count(t=>!Drained(t.Id)&&DrainageOf(t)<2);  // ↳ Initialisiert exposed mit open.Count(t=>!Drained(t.Id)&&DrainageOf(t…
        var tolls=beds.Select(t=>(Bed:t,Toll:WetToll(t),Rot:History(t)?.Rot??0)).ToList();  // ↳ Initialisiert tolls mit eine Liste aus beds.Select(t=>(Bed:t,Toll:WetToll(t)…
        int rotten=tolls.Count(x=>x.Rot>0),worse=tolls.Count(x=>x.Toll.Grade<0),fewer=beds.Sum(WetLoss);  // ↳ Legt rotten, worse, fewer vom Typ int an
        int mildew=Nature.Infestation>0?beds.Count(t=>History(t)?.Infection>=26):0;  // ↳ Initialisiert mildew mit je nach Nature.Infestation>0 entweder beds.Count(t… oder 0
        var result=WetResult();  // ↳ Initialisiert result mit WetResult()
        var offer=DrainOffer(1);  // ↳ Initialisiert offer mit DrainOffer(1)
        string off="Regel „Dauerregen“ ist aus. Der Verlauf wird gezählt, hat aber keine Folgen.";  // ↳ Initialisiert off mit "Regel „Dauerregen“ ist aus. Der Verlauf…
        List<ChainLink> links=[];  // ↳ Initialisiert links mit []

        links.Add(new("weather","Anhaltender Regen",  // ↳ Ergänzt new("weather","Anhaltender… in links
            stage>0?$"{WetStageName(stage)} · Tag {days} · Nässe {soak} von {WetLedger.Top}":soak>0?$"Nässe {soak} von {WetLedger.Top} · noch keine nasse Phase":"Boden abgetrocknet",stage,  // ↳ Übergibt stage>0?$"{WetStageName(stage)} · Tag…
            $"Jeder Regentag hebt die Nässe um {WetLedger.Gain} Punkte. Jeder Tag ohne Niederschlag senkt sie um {WetLedger.Drying}, ein Schneetag um 1. Ab {WetLedger.Damp} Punkten gelten nasse Tage, ab {WetLedger.Rain} Dauerregen, ab {WetLedger.Flood} steht das Land unter Wasser.",  // ↳ Übergibt $"Jeder Regentag hebt die Nässe um…
            F.Forecast=="rain"?"Für morgen ist wieder Regen angesagt. Ernte Reifes heute und prüfe die Drainage.":  // ↳ Übergibt F.Forecast=="rain"?"Für morgen ist wieder…
                F.Forecast=="snow"?"Für morgen ist Schnee angesagt. Der Boden trocknet nur langsam ab.":"Für morgen ist kein Regen angesagt. Der Boden trocknet weiter ab.",  // ↳ Verknüpft die Teilausdrücke mit ==
            "paper",stage>0?(days==1?"1 Tag":$"{days} Tage"):$"{soak} von {WetLedger.Top}"));  // ↳ Übergibt "paper"

        links.Add(new("ground","Gesättigter Boden",  // ↳ Ergänzt new("ground","Gesättigter Boden"… in links
            (F.Weather=="rain"?"Regen versorgt heute das Freiland":$"Oberboden zu {S.Water.OpenGround} % gesättigt")+$" · Grundwasser {Groundwater} %",  // ↳ Übergibt (F.Weather=="rain"?"Regen versorgt heute…
            on&&stage>0?1:0,  // ↳ Übergibt on&&stage>0?1:0
            "Regen sättigt den Oberboden, füllt die Regentonne und hebt das Grundwasser. Er beendet jede Trockenheit. Erst wenn der Boden nichts mehr aufnimmt, wird Wasser zur Last.",  // ↳ Übergibt "Regen sättigt den Oberboden, füllt die…
            Pump==null?"Eine Regenstation sammelt an Regentagen 24 l und überbrückt die nächsten trockenen Tage.":  // ↳ Übergibt Pump==null?"Eine Regenstation sammelt an…
                $"In der Regentonne stehen {Measures.Show(S.Water.Reserve,Unit.Litre)}. Die Automatik gießt bei Regen nur unter Glas.",  // ↳ Ergänzt die Argumente von links.Add
            Pump==null?"build_pump":"station",$"{S.Water.OpenGround} %"));  // ↳ Übergibt Pump==null?"build_pump":"station"

        links.Add(new("roots","Staunässe an den Wurzeln",  // ↳ Ergänzt new("roots","Staunässe an den… in links
            beds.Count==0?"Keine Kultur im Freiland":$"{logged} von {beds.Count} Beeten stehen jetzt im Wasser",  // ↳ Übergibt beds.Count==0?"Keine Kultur im…
            !on?0:logged==0?0:logged*2<Math.Max(1,beds.Count)?2:3,  // ↳ Übergibt !on?0:logged==0?0:logged*2<Math.Max(1,beds…
            on?"Ton staut Wasser schon an nassen Tagen, Lehm und Humus bei Dauerregen, Sand erst, wenn das Land unter Wasser steht. Verdichteter Boden, eine Senke und verderbliche Kulturen wie Salat, Erdbeere oder Tomate vertragen je eine Stufe weniger.":off,  // ↳ Übergibt on?"Ton staut Wasser schon an nassen Tagen…
            "Bodenart und Senke eines Beets stehen im Pflanzenverlauf. Betritt nasse Beete möglichst nicht, denn Tritte verdichten den Boden.",  // ↳ Übergibt "Bodenart und Senke eines Beets stehen im…
            "soggy",logged==1?"1 Beet":$"{logged} Beete"));  // ↳ Übergibt "soggy"

        links.Add(new("drain","Aufwand für Entwässerung",  // ↳ Ergänzt new("drain","Aufwand für… in links
            (open.Count==0?"Kein Freilandbeet":$"{drained} von {open.Count} Beeten mit Drainage")+$" · {Euro.Show(WetLedger.Fee)} je Beet"+(DrainagePaid>0?$" · bisher {Euro.Show(DrainagePaid)}":""),  // ↳ Übergibt (open.Count==0?"Kein Freilandbeet":$"{drai…
            !on||exposed==0?0:logged>0?3:stage>0?2:0,  // ↳ Übergibt !on||exposed==0?0:logged>0?3:stage>0?2:0
            on?"Eine Drainage leitet stehendes Wasser ab. Ein Beet mit Drainage verträgt zwei Nässestufen mehr. Sie wird einmal bezahlt und bleibt, solange das Beet besteht.":off,  // ↳ Übergibt on?"Eine Drainage leitet stehendes Wasser…
            exposed>0?$"{(exposed==1?"1 gefährdetes Beet hat":$"{exposed} gefährdete Beete haben")} noch keine Drainage. Das Angebot beginnt beim schwersten Boden.":  // ↳ Übergibt exposed>0?$"{(exposed==1?"1 gefährdetes…
                open.Count==0?"Lege zuerst ein Beet im Freiland an.":"Alle gefährdeten Freilandbeete sind geschützt.",  // ↳ Verknüpft die Teilausdrücke mit ==
            "soggy",exposed==0?"geschützt":exposed==1?"1 Beet offen":$"{exposed} Beete offen"));  // ↳ Übergibt "soggy"

        links.Add(new("rot","Fäulnis und Pilzdruck",  // ↳ Ergänzt new("rot","Fäulnis und… in links
            beds.Count==0?"Keine Kultur im Freiland":$"{rotten} von {beds.Count} Beeten mit Fäulnisnächten"+(mildew>0?$" · {mildew} mit Blattbefall":""),  // ↳ Übergibt beds.Count==0?"Keine Kultur im…
            !on?0:rotten==0?0:rotten*2<Math.Max(1,beds.Count)?2:3,  // ↳ Übergibt !on?0:rotten==0?0:rotten*2<Math.Max(1,beds…
            on?"Steht ein Freilandbeet über Nacht im Wasser, zählt die Kultur eine Fäulnisnacht. Die Nächte bleiben bis zur Ernte dieser Runde bestehen."+  // ↳ Übergibt on?"Steht ein Freilandbeet über Nacht im…
                (Nature.Infestation>0?" Mit der Regel „Schädlinge & Pilze“ fördert die feuchte Luft zusätzlich Blattbefall.":""):off,  // ↳ Ergänzt die Argumente von links.Add
            logged>0?"Ernte reife Beete noch heute. Jede weitere Nacht im Wasser zählt.":"Zurzeit steht kein Beet im Wasser.",  // ↳ Übergibt logged>0?"Ernte reife Beete noch heute.…
            "harvest",rotten==1?"1 Beet":$"{rotten} Beete"));  // ↳ Übergibt "harvest"

        links.Add(new("grade","Geringere Erntequalität",  // ↳ Ergänzt new("grade","Geringere… in links
            worse==0?"Keine Güte betroffen":worse==1?"1 Beet eine Güteklasse niedriger":$"{worse} Beete eine Güteklasse niedriger",  // ↳ Übergibt worse==0?"Keine Güte betroffen":worse=…
            worse==0?0:worse*2<Math.Max(1,beds.Count)?2:3,  // ↳ Übergibt worse==0?0:worse*2<Math.Max(1,beds.Count…
            on?$"Ab {(rule==3?"einer Fäulnisnacht":"2 Fäulnisnächten")} verliert die Ernte dieser Runde eine Güteklasse. Ware geringerer Güte bringt 20 % weniger als Standardware."+  // ↳ Übergibt on?$"Ab {(rule==3?"einer Fäulnisnacht":"2…
                (LinesDiffer?" Robuste eigene Linien vertragen ein bis zwei Nächte mehr, die empfindlichsten eine weniger.":""):off,  // ↳ Ergänzt die Argumente von links.Add
            "Im Pflanzenverlauf siehst du die Fäulnisnächte jeder Kultur. Die nächste Runde beginnt wieder ohne.",  // ↳ Übergibt "Im Pflanzenverlauf siehst du die…
            "soggy",worse==1?"1 Beet":$"{worse} Beete"));  // ↳ Übergibt "soggy"

        links.Add(new("yield","Geringere Erntemenge",  // ↳ Ergänzt new("yield","Geringere… in links
            (fewer>0?$"{fewer} Stück weniger erwartet":"Keine Einbuße erwartet")+(w is {Lost:>0}?$" · bisher {w.Lost} Stück verfault":""),  // ↳ Übergibt (fewer>0?$"{fewer} Stück weniger…
            !on?0:fewer>0?3:worse>0?1:0,  // ↳ Übergibt !on?0:fewer>0?3:worse>0?1:0
            on?$"Kulturen mit mehreren Stück je Ernte verlieren ab {(rule==1?4:rule==2?3:2)} Fäulnisnächten einzelne Stück. Bei lebenden Pflanzen bleibt ein Stück. Trockenstress und Fäulnis treffen dieselbe Ernte nicht doppelt, es gilt die größere Einbuße."+  // ↳ Ein vollständiger Verlust ist nur nach ausdrücklicher Freigabe am letzten Trieb möglich.
                (LinesDiffer?" Bei eigenen Linien verschiebt die Widerstandskraft auch diese Schwelle.":""):off,  // ↳ Ergänzt die Argumente von links.Add
            "Reife Kulturen faulen weiter, solange sie im Wasser stehen. Ernte sie zuerst.",  // ↳ Übergibt "Reife Kulturen faulen weiter, solange sie…
            "harvest",fewer>0?$"−{fewer} Stück":"ohne Einbuße"));  // ↳ Übergibt "harvest"

        links.Add(new("supply","Sinkendes Marktangebot",  // ↳ Ergänzt new("supply","Sinkendes… in links
            on?$"Verderbliche Ware im Tal {100-gap} % des Üblichen":"Angebot unverändert",  // ↳ Übergibt on?$"Verderbliche Ware im Tal {100-gap} %…
            gap==0?0:gap<10?1:gap<25?2:3,  // ↳ Übergibt gap==0?0:gap<10?1:gap<25?2:3
            on?"Bei Dauerregen verfault auch auf den anderen Höfen ein Teil der Ernte. Das Angebot sinkt täglich und erholt sich nach der Nässe nur langsam.":off,  // ↳ Übergibt on?"Bei Dauerregen verfault auch auf den…
            ScarceDemand?"Jeder Haushalt nimmt zurzeit ein Stück mehr pro Tag ab.":"Wer jetzt trockene, gesunde Ware liefern kann, füllt eine Lücke, die andere Höfe hinterlassen.",  // ↳ Übergibt ScarceDemand?"Jeder Haushalt nimmt zurzeit…
            "buyers",$"{100-gap} %"));  // ↳ Übergibt "buyers"

        links.Add(PriceLink(on,off,"Der Tagespreis steigt mit der Lücke im Tal. Verderbliche Ware wie Salat, Erdbeeren oder Tomaten reagiert am stärksten, lagerfähige am schwächsten. Eingekochtes folgt seiner Zutat zur Hälfte.",  // ↳ Ergänzt PriceLink(on,off,"Der Tagespreis… in links
            "Der Aufschlag gilt an Markt, Hofstand und Haustür. Er sinkt nach der Nässe täglich. Was jetzt reif und gesund ist, verkauft sich besser als später."));  // ↳ Übergibt "Der Aufschlag gilt an Markt, Hofstand und…
        links.Add(MoodLink(off));  // ↳ Ergänzt MoodLink(off) in links

        var last=WetHistory.Count>0?WetHistory[0]:null;  // ↳ Initialisiert last mit je nach WetHistory.Count>0 entweder WetHistory[0] oder null
        links.Add(new("profit","Veränderte Rentabilität",  // ↳ Ergänzt new("profit","Veränderte… in links
            result.Count==0?(last!=null?$"Letzte nasse Phase · {Euro.Show(last.During,true)} je Tag, davor {Euro.Show(last.Before,true)}":"Noch kein Vergleich"):  // ↳ Übergibt result.Count==0?(last!=null?$"Letzte nasse…
                $"{Euro.Show(result.During,true)} je Tag seit Beginn · davor {Euro.Show(result.Before,true)}"+(DrainagePaid>0?$" · Drainage {Euro.Show(DrainagePaid)}":""),  // ↳ Verknüpft die Teilausdrücke mit +
            result.Count==0?0:result.During<result.Before?2:1,  // ↳ Übergibt result.Count==0?0:result.During<result…
            "Höhere Preise stehen gegen Drainage, geringere Güte und verfaulte Stück. Verglichen wird das durchschnittliche Tagesergebnis der nassen Phase mit der Woche davor.",  // ↳ Übergibt "Höhere Preise stehen gegen Drainage,…
            "Unter Einnahmen und Ausgaben findest du die Buchung „Drainage“ neben den Verkaufserlösen.",  // ↳ Übergibt "Unter Einnahmen und Ausgaben findest du…
            "history",result.Count>0?Euro.Show(result.During,true):last!=null?Euro.Show(last.During,true):"kein Vergleich"));  // ↳ Übergibt "history"
        links.Add(RelationsLink(off));  // ↳ Ergänzt RelationsLink(off) in links

        string state=!on?"Regel aus · Verlauf ohne Folgen":stage>0?$"{WetStageName(stage)} · Tag {days}":WetAftermath?"Erholung nach dem Dauerregen":"Normale Witterung";  // ↳ Initialisiert state mit je nach !on entweder "Regel aus ·… oder stage>0?$"{WetSta…
        string summary=!on?off:stage==0&&!WetAftermath?  // ↳ Initialisiert summary mit je nach !on entweder off oder stage==0&&!WetAft…
            "Zurzeit wirkt keine Nässe. Die Kette beginnt nach zwei Regentagen in Folge.":  // ↳ Ergänzt den Wert für summary
            WetHeadline()+".";  // ↳ Verknüpft die Teilausdrücke mit +
        return new("wet","Dauerregen",state,summary,on?stage:0,links);  // ↳ Liefert eine neue Instanz mit ("wet","Dauerregen",state,summary…
    }  // ↳ Ende von WetChain
}  // ↳ Ende von Valley
