using System.Text.Json.Serialization;  // ↳ Importiert System.Text.Json.Serialization
using Bloom;  // ↳ Importiert Bloom
using static Bloom.Result;  // ↳ Importiert Bloom.Result
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Wirkungskette Spätfrost. Ein drittes Hauptbuch neben Trockenheit und Dauerregen, nur ganze Zahlen und
// Cent-Beträge, keine eigene Zufallszahl. Die Nacht folgt dem Tagesklima des Hofes: Unter klarem Himmel fällt
// sie am tiefsten. Spät heißt hier: im Frühling, wenn die Saat schon im Boden ist. Die Stufen folgen den
// Frostgrenzen der Kulturen. Knappheit und Vertrauen teilt die Kette mit den beiden anderen.
public sealed record FrostEpisode(int Start,int Nights,int Peak,int Low,int Bitten,int Shortage,decimal Before,decimal During)  // ↳ Definiert den Datensatz FrostEpisode
{  // ↳ Beginn von FrostEpisode
    internal bool Valid(int day)=>Start>=1&&Start<=day&&Nights is >=1 and <=FrostLedger.Count&&Peak is 2 or 3&&  // ↳ Valid liefert Start>=1&&Start<=day&&Nights is >=1 and <…
        Low is >=FrostLedger.Floor and <0&&Bitten is >=0 and <=DryLedger.Counter&&Shortage is >=0 and <=DryLedger.MaxShortage&&  // ↳ Ergänzt die Deklaration von Valid
        Euro.Valid(Math.Abs(Before))&&Euro.Valid(Math.Abs(During));  // ↳ Ruft Euro.Valid mit Math.Abs(Before) auf
}  // ↳ Ende von FrostEpisode

public sealed class FrostLedger  // ↳ Definiert die Klasse FrostLedger
{  // ↳ Beginn von FrostLedger
    // Unter Tender Grad sind wärmeliebende Kulturen gefährdet, ab Common übliche, ab Severe auch abgehärtete. Eine Frostnacht bestimmt
    // Kept Tage lang die Lage im Tal. Doppelt gelegtes Vlies hält die Nacht am Beet um Cover Grad wärmer.
    // Feuchte Beete sind nachts oft zwei Grad kälter als der Hofplatz, darum reicht es für übliche Kulturen
    // durch einen Spätfrost, für wärmeliebende nur durch eine leichte Frostnacht. Obstbäume blühen ab
    // Bloom Wachstumstagen.
    public const int DefaultRule=1,Records=8,Count=99,Floor=-30,Tender=0,Common=-2,Severe=-5,Kept=3,Cover=4,Beds=4096,Bloom=6,Blossom=9,Fade=2;  // ↳ Legt DefaultRule, Records, Count, Floor, Tender, Common, Severe, Kept, Cover, Beds, Bloom, Blossom, Fade vom Typ int an
    public const decimal Fee=3;  // ↳ Initialisiert Fee mit 3
    static readonly int[] Cap=[0,18,30,DryLedger.MaxShortage];  // ↳ Initialisiert Cap mit [0,18,30,DryLedger.MaxShortage]

    public int Rule=DefaultRule;  // ↳ Initialisiert Rule mit DefaultRule
    // Erster Tag des laufenden Frühlings (0 außerhalb), Frostnächte, Tag, Stufe und Temperatur der letzten
    // Frostnacht, tiefste Nacht, höchste Stufe, Beetnächte mit Frost, erfrorene Stück bei der Ernte, Früchte
    // aller Obstbäume weniger nach Blütenfrost (das Feld heißt aus älteren Spielständen noch Apples), fehlende frostempfindliche Ware im Tal in Prozent und deren Höchstwert. Die Ernte
    // erfrorener Beete fällt oft erst in den Sommer und zählt bis zum nächsten Frühling dazu.
    public int Begin,Nights,Last,Level,Cold,Low,Peak,Bitten,Lost,Apples,Shortage,Most;  // ↳ Legt Begin, Nights, Last, Level, Cold, Low, Peak, Bitten, Lost, Apples, Shortage, Most vom Typ int an
    public decimal Paid;  // ↳ Legt Paid vom Typ decimal an
    // Freilandbeete unter Vlies im laufenden Frühling, aufsteigend nach Nummer.
    public List<int> Covered=[];  // ↳ Initialisiert Covered mit []
    public List<FrostEpisode> Past=[];  // ↳ Initialisiert Past mit []

    public static int StageOf(int low)=>low>=0?0:low<=Severe?3:low<=Common?2:1;  // ↳ StageOf liefert je nach low>=0 entweder 0 oder low<=Severe?3:low…
    public int StageOn(int day)=>Last>0&&day-Last<Kept?Level:0;  // ↳ StageOn liefert je nach Last>0&&day-Last<Kept entweder Level oder 0
    [JsonIgnore] public int Gap=>Rule==0?0:Shortage;  // ↳ Gap liefert je nach Rule==0 entweder 0 oder Shortage
    [JsonIgnore] public int Limit=>Cap[Rule];  // ↳ Limit liefert Cap[Rule]
    // Eine Frostnacht trifft junge Triebe sofort: Die Güte sinkt schon mit der ersten, Stück fehlen ab der zweiten.
    public (int Missing,int Grade) Toll(int frost)=>Rule switch{  // ↳ Toll liefert den passenden Fall für Rule
        1=>(frost>=2?1:0,frost>=1?-1:0),  // ↳ Für 1 gilt (frost>=2?1:0,frost>=1?-1:0)
        2=>(frost>=3?2:frost>=2?1:0,frost>=1?-1:0),  // ↳ Für 2 gilt (frost>=3?2:frost>=2?1:0,frost>=1?-1:0)
        3=>(frost>=3?3:frost>=2?2:frost>=1?1:0,frost>=1?-1:0),  // ↳ Für 3 gilt (frost>=3?3:frost>=2?2:frost>=1?1:0,frost>…
        _=>(0,0)  // ↳ Für _ gilt (0,0)
    };  // ↳ Ende von Toll
    // Früchte, die jeder Fruchtansatz des Jahres nach so vielen Nächten mit Blütenfrost verliert, gleich für jede Obstart.
    public int BlossomLoss(int nights)=>nights<=0?0:Rule switch{1=>1,2=>Math.Min(2,nights),3=>Math.Min(4,2*nights),_=>0};  // ↳ BlossomLoss liefert je nach nights<=0 entweder 0 oder Rule switch{1=>1…

    internal bool Valid(int day,int next)  // ↳ Definiert Valid mit Rückgabetyp bool
    {  // ↳ Beginn von Valid
        if(Rule is <0 or >3||Begin<0||Begin>day||Nights is <0 or >Count||Last<0||Last>day||  // ↳ Liefert false, falls Rule is <0 or >3||Begin<0||Begin>day||Ni…
           Level is <0 or >3||(Last==0)!=(Level==0)||(Last==0?Cold!=0:Cold is <Floor or >=0)||  // ↳ Ergänzt die Bedingung Rule is <0 or >3||Begin<0||Begin>day||Nigh…
           Low<Floor||Low>0||(Nights==0)!=(Low==0)||Peak is <0 or >3||(Nights==0)!=(Peak==0)||Nights>0&&Peak<Level||  // ↳ Verknüpft die Teilausdrücke mit <
           Bitten is <0 or >DryLedger.Counter||Lost is <0 or >DryLedger.Counter||Apples is <0 or >DryLedger.Counter||  // ↳ Ergänzt die Bedingung Rule is <0 or >3||Begin<0||Begin>day||Nigh…
           Shortage is <0 or >DryLedger.MaxShortage||Most is <0 or >DryLedger.MaxShortage||!Euro.Valid(Paid)||  // ↳ Ergänzt die Bedingung Rule is <0 or >3||Begin<0||Begin>day||Nigh…
           Covered is not {Count:<=Beds}||Begin==0&&Covered.Count>0||Past is not {Count:<=Records})return false;  // ↳ Ergänzt die Bedingung Rule is <0 or >3||Begin<0||Begin>day||Nigh…
        int previous=0;  // ↳ Initialisiert previous mit 0
        foreach(int id in Covered){  // ↳ Verarbeitet jedes id aus Covered
            if(id<=previous||id>=next)return false;  // ↳ Liefert false, falls id<=previous||id>=next
            previous=id;  // ↳ Setzt previous auf id
        }  // ↳ Ende von Schleife über Covered
        int last=day+1;  // ↳ Initialisiert last mit day+1
        foreach(var e in Past){  // ↳ Verarbeitet jedes e aus Past
            if(e==null||!e.Valid(day)||e.Start>=last)return false;  // ↳ Liefert false, falls e==null||!e.Valid(day)||e.Start>=last
            last=e.Start;  // ↳ Setzt last auf e.Start
        }  // ↳ Ende von Schleife über Past
        return Begin==0||Past.Count==0||Past[0].Start<Begin;  // ↳ Liefert Begin==0||Past.Count==0||Past[0]…
    }  // ↳ Ende von Valid
}  // ↳ Ende von FrostLedger

// Angebot für Vlies. Sites nennt die Beete in der Reihenfolge, in der es gelegt würde.
public sealed record FleeceOffer(int Beds,decimal Cost,int Room,IReadOnlyList<int> Sites,string Reason)  // ↳ Definiert den Datensatz FleeceOffer
{  // ↳ Beginn von FleeceOffer
    public bool Ok=>Reason=="";  // ↳ Ok liefert Reason==""
    internal int Day {get;init;}  // ↳ Definiert die Eigenschaft Day vom Typ int
    internal int Revision {get;init;}  // ↳ Definiert die Eigenschaft Revision vom Typ int
    internal decimal Cash {get;init;}  // ↳ Definiert die Eigenschaft Cash vom Typ decimal
    // Dasselbe Angebot am selben Stand des Hofes. Die Liste zählt nach Inhalt, nicht nach Objekt.
    public bool Equals(FleeceOffer? o)=>o is not null&&Beds==o.Beds&&Cost==o.Cost&&Room==o.Room&&Reason==o.Reason&&  // ↳ Equals liefert o is not null&&Beds==o.Beds&&Cost==o…
        Day==o.Day&&Revision==o.Revision&&Cash==o.Cash&&Sites.SequenceEqual(o.Sites);  // ↳ Verknüpft die Teilausdrücke mit ==
    public override int GetHashCode()=>HashCode.Combine(Beds,Cost,Room,Reason,Day,Revision,Cash,Sites.Count);  // ↳ GetHashCode liefert HashCode.Combine(Beds,Cost,Room,Reason,Day…
}  // ↳ Ende von FleeceOffer

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    public static string FrostStageName(int stage)=>stage switch{1=>"Frostnacht",2=>"Spätfrost",3=>"Strenger Spätfrost",_=>"Frostfrei"};  // ↳ FrostStageName liefert den passenden Fall für stage
    public int FrostRule=>S.Frost?.Rule??FrostLedger.DefaultRule;  // ↳ FrostRule liefert S.Frost?.Rule oder ersatzweise FrostLedger…
    public int FrostStage=>S.Frost?.StageOn(F.Day)??0;  // ↳ FrostStage liefert S.Frost?.StageOn(F… oder ersatzweise 0
    public int FrostNights=>S.Frost?.Nights??0;  // ↳ FrostNights liefert S.Frost?.Nights oder ersatzweise 0
    public int FrostLow=>S.Frost?.Low??0;  // ↳ FrostLow liefert S.Frost?.Low oder ersatzweise 0
    public IReadOnlyList<FrostEpisode> FrostHistory=>S.Frost?.Past??(IReadOnlyList<FrostEpisode>)Array.Empty<FrostEpisode>();  // ↳ FrostHistory liefert S.Frost?.Past oder ersatzweise (IReadOnlyList<Frost…
    public decimal FleecePaid=>S.Frost?.Paid??0;  // ↳ FleecePaid liefert S.Frost?.Paid oder ersatzweise 0
    public bool Fleeced(int site)=>S.Frost?.Covered.BinarySearch(site)>=0;  // ↳ Fleeced liefert S.Frost?.Covered.BinarySearch(site)>=0
    int FrostGap=>S.Frost?.Gap??0;  // ↳ FrostGap liefert S.Frost?.Gap oder ersatzweise 0
    // Der erste Frühling eines Hofes ist Schonzeit: Das Spiel beginnt am ersten Frühlingstag mit den häufigsten
    // Frostnächten, und die erste Saat soll den ersten Verkauf erreichen. Frostnächte werden nur gezählt.
    public bool FrostGrace=>F.Year==1;  // ↳ FrostGrace liefert F.Year==1
    bool FrostCounts=>FrostRule>0&&!FrostGrace;  // ↳ FrostCounts liefert FrostRule>0&&!FrostGrace

    // Die Nacht nach einem Tag: Klarer Himmel strahlt die meiste Wärme ab, Wolken, Regen und Dunst halten sie.
    public static int NightLow(float day,string weather)=>(int)Math.Floor(day-NightDrop(weather));  // ↳ Tageswert minus nächtliche Abkühlung, abgerundet.
    public static float NightDrop(string weather)=>weather switch{"sun"=>9f,"cloud"=>5f,_=>3f};  // ↳ Abkühlung bis zum Morgen, auch für den Tageslauf im Gewächshaus (BP-045.06).
    // Grenze der Kultur für die Nacht: Abgehärtete Kulturen erfrieren erst ab Severe, übliche ab Common,
    // wärmeliebende schon in der ersten Frostnacht. Eine Nacht unter der Grenze erfriert die Kultur.
    public static int FrostLimit(PlantRange range)=>range.Low<0?FrostLedger.Severe+1:range.Low>0?FrostLedger.Tender:FrostLedger.Common+1;  // ↳ FrostLimit liefert je nach range.Low<0 entweder FrostLedger… oder range.Low>0?Frost…
    public static int FrostLimit(string crop)=>Atlas.Profiles.TryGetValue(crop,out var p)?FrostLimit(PlantRange.For(p)):FrostLedger.Common+1;  // ↳ FrostLimit liefert je nach Atlas.Profiles… entweder FrostLimit… oder FrostLedger…
    // Die heutige Nacht am Hof. Der Tag ist bekannt, die Warnung deshalb genau. Außerhalb des Frühlings 0.
    public (int Low,int Stage) FrostTonight  // ↳ Definiert die Eigenschaft FrostTonight vom Typ (int Low,int Stage)
    {  // ↳ Beginn von FrostTonight
        get{  // ↳ Ergänzt die Deklaration von FrostTonight
            if(F.Season!=0)return (0,0);  // ↳ Liefert (0,0), falls F.Season!=0
            int low=Math.Max(FrostLedger.Floor,NightLow(ClimateAt(Home).Temperature,F.Weather));  // ↳ Initialisiert low mit den größeren Wert aus (FrostLedger.Floor,NightLow(ClimateAt(Home…
            return (low,FrostLedger.StageOf(low));  // ↳ Liefert (low,FrostLedger.StageOf(low))
        }  // ↳ Ende von get
    }  // ↳ Ende von FrostTonight
    // Die Nacht an einem Ort folgt der Nacht am Hof. Ein deutlich kühlerer oder wärmerer Platz verschiebt sie um
    // ein Drittel des Unterschieds im Tagesklima, höchstens zwei Grad nach unten und eines nach oben. So gilt die
    // Warnung des Talboten auch am Beet, nur Senken, Schatten und nasser Boden machen es dort kälter.
    int SiteNight(float site)  // ↳ Definiert SiteNight mit Rückgabetyp int
    {  // ↳ Beginn von SiteNight
        float home=ClimateAt(Home).Temperature;  // ↳ Initialisiert home mit ClimateAt(Home).Temperature
        return NightLow(home,F.Weather)+Math.Clamp((int)((site-home)/3f),-2,1);  // ↳ Liefert NightLow(home,F.Weather)+Math.Clamp((int)(…
    }  // ↳ Ende von SiteNight
    // Die heutige Nacht an einem Beet, mit Vlies um Cover Grad wärmer.
    public int BedNight(Tile t)=>By(t.Id) is {} site?SiteNight(ClimateAt(site).Temperature)+(Fleeced(t.Id)?FrostLedger.Cover:0):0;  // ↳ BedNight liefert je nach By(t.Id) is {} site entweder SiteNight… oder 0
    // Fällt die heutige Nacht an diesem Beet unter die Grenze seiner Kultur?
    public bool FrostThreat(Tile t)=>FrostCounts&&F.Season==0&&t.Crop!=""&&!t.Ready&&Outdoors(t)&&  // ↳ FrostThreat liefert FrostCounts&&F.Season==0&&t.Crop!=""&&!t…
        FrostTonight.Stage>0&&BedNight(t)<FrostLimit(t.Crop);  // ↳ Verknüpft die Teilausdrücke mit >
    // Bewahrt Vlies dieses Beet heute Nacht vor dem Erfrieren? Strenger Spätfrost dringt bei Wärmeliebendem durch.
    public bool FleeceSaves(Tile t)=>FrostThreat(t)&&!Fleeced(t.Id)&&BedNight(t)+FrostLedger.Cover>=FrostLimit(t.Crop);  // ↳ Prüft am einzelnen Beet, ob das Vlies die vorhergesagte Nacht tatsächlich abfangen kann.
    public bool FrostAftermath=>S.Frost is {} f&&f.Gap>0&&f.StageOn(F.Day)==0&&FrostTonight.Stage==0;  // ↳ FrostAftermath liefert S.Frost is {} f&&f.Gap>0&&f.StageOn(F.Day)…

    // Wie bei den anderen Wetterregeln: Eine laufende Zusage muss nach dem Laden denselben Preis ergeben.
    bool FrostRuleBound=>Selling&&(S.Frost is {Shortage:>0}||S.Dry is {} trust&&trust.Trust.Any(t=>t!=0));  // ↳ FrostRuleBound liefert Selling&&(S.Frost is {Shortage:>0}||S.Dry…
    public Result SetFrostRule(int level)  // ↳ Definiert SetFrostRule mit Rückgabetyp Result
    {  // ↳ Beginn von SetFrostRule
        if(level is <0 or >3)return No("Unbekannte Regelstufe.");  // ↳ Meldet die Ablehnung „Unbekannte Regelstufe.“, falls level is <0 or >3
        if(level==FrostRule)return Yes("Spätfrost · "+DryRuleNames[level]);  // ↳ Ruft Yes auf, falls level==FrostRule
        if(FrostRuleBound)return No(RuleBound);  // ↳ Ruft No mit RuleBound auf, falls FrostRuleBound
        var f=S.Frost??=new();  // ↳ Initialisiert f mit S.Frost??=new()
        f.Rule=level;  // ↳ Setzt f.Rule auf level
        if(level>0)f.Shortage=Math.Min(f.Shortage,f.Limit);  // ↳ Setzt f.Shortage auf den kleineren Wert aus (f.Shortage,f.Limit), falls level>0
        Revision++;  // ↳ Erhöht Revision um eins
        return Yes("Spätfrost · "+DryRuleNames[level]+(level==0?" · ohne Folgen für Hof und Markt":""));  // ↳ Ruft Yes auf
    }  // ↳ Ende von SetFrostRule

    // Ein Freilandbeet erfriert in einer Frostnacht, wenn seine eigene Nacht unter die Grenze der Kultur fällt.
    // Reife Ernte und Beete unter Glas bleiben unberührt, Vlies hält die Nacht um Cover Grad wärmer.
    public bool FrostBite(Tile t,LocalClimate site,PlantRange range)=>S.Frost is {Rule:>0} f&&f.Last==F.Day&&!FrostGrace&&  // ↳ FrostBite liefert S.Frost is {Rule:>0} f&&f.Last==F…
        t.Crop!=""&&!t.Ready&&Outdoors(t)&&SiteNight(site.Temperature)+(Fleeced(t.Id)?FrostLedger.Cover:0)<FrostLimit(range);  // ↳ Verknüpft die Teilausdrücke mit !=

    // Wie bei Trockenheit und Nässe zählt eine widerstandsfähige Hofsorte weniger Nächte.
    public (int Missing,int Grade) FrostToll(Tile t)=>History(t) is {Frost:>0} r&&S.Frost is {Rule:>0} f?f.Toll(StressNights(t,r.Frost)):(0,0);  // ↳ FrostToll liefert je nach History(t) is {Frost:>0}… entweder f.Toll(StressNigh… oder (0,0)
    // Erfrorene Stück, soweit sie über Trockenstress und Fäulnis derselben Ernte hinausgehen.
    public int FrostLoss(Tile t)=>TollLoss(t,Math.Max(DryToll(t).Missing,WetToll(t).Missing),FrostToll(t).Missing);  // ↳ FrostLoss liefert TollLoss(t,Math.Max(DryToll(t).Missing…
    // Wärmeliebende Baumfrüchte (Klima warm: Aprikose, Pfirsich, Granatapfel) leiden schon in einer einfachen Frostnacht,
    // alle übrigen Obstarten von Apfel bis Kirsche erst bei Spätfrost.
    int BlossomStage(FruitTree t)=>Atlas.Profiles.TryGetValue(FruitOf(By(t.Id)?.Cultivar).Key,out var p)&&p.Climate=="warm"?1:2;  // ↳ BlossomStage liefert je nach Atlas.Profiles… entweder 1 oder 2
    // Früchte, die der nächste Fruchtansatz dieses Baums nach Blütenfrost verliert.
    public int BlossomLoss(FruitTree t)=>S.Frost is {Rule:>0} f&&t.Frost>0?f.BlossomLoss(t.Frost):0;  // ↳ BlossomLoss liefert je nach S.Frost is {Rule:>0} f&&t… entweder f.BlossomLoss(t… oder 0

    // Frostempfindliche Ware fehlt im Tal zuerst. Verarbeitete Ware folgt ihrer Zutat zur Hälfte.
    static int FrostSensitivity(string good)  // ↳ Definiert FrostSensitivity mit Rückgabetyp int
    {  // ↳ Beginn von FrostSensitivity
        if(Atlas.Profiles.TryGetValue(good,out var plant)){  // ↳ Führt den Zweig aus, wenn Atlas.Profiles.TryGetValue(good,out var…
            var range=PlantRange.For(plant);  // ↳ Initialisiert range mit PlantRange.For(plant)
            return range.Low>0?150:range.Low<0?50:100;  // ↳ Liefert je nach range.Low>0 entweder 150 oder range.Low<0?50:10…
        }  // ↳ Ende von Bedingung Atlas.Profiles.TryGetValue(good…
        return Content.Recipe(good)&&Content.Goods.TryGetValue(good,out var jar)?FrostSensitivity(jar.Input)/2:0;  // ↳ Liefert je nach Content.Recipe(good… entweder FrostSensitivity… oder 0
    }  // ↳ Ende von FrostSensitivity

    void StartSpring(FrostLedger f)  // ↳ Definiert die Aktion StartSpring
    {  // ↳ Beginn von StartSpring
        f.Begin=F.Day;  // ↳ Setzt f.Begin auf F.Day
        f.Nights=f.Low=f.Peak=f.Bitten=f.Lost=f.Apples=f.Most=0;  // ↳ Setzt f.Nights auf f.Low=f.Peak=f.Bitten=f.Lost=f.Apples=f…
        f.Covered.Clear();  // ↳ Leert f.Covered
        foreach(var tree in S.Trees)tree.Frost=0;  // ↳ Verarbeitet jedes tree aus S.Trees
    }  // ↳ Ende von StartSpring
    // Am ersten Morgen nach dem Frühling. Vlies wird abgenommen, ein Frühling mit Spätfrost kommt in den Verlauf.
    void CloseSpring(FrostLedger f,Report report)  // ↳ Definiert die Aktion CloseSpring
    {  // ↳ Beginn von CloseSpring
        int start=f.Begin;  // ↳ Initialisiert start mit f.Begin
        if(f.Peak>=2){  // ↳ Führt den Zweig aus, wenn f.Peak>=2
            f.Past.Insert(0,new(start,f.Nights,f.Peak,f.Low,f.Bitten,f.Most,  // ↳ Ruft f.Past.Insert auf
                Average(F.Reports.Where(r=>r.Day<start).TakeLast(7)),  // ↳ Übergibt Average(F.Reports.Where(r=>r.Day<start)…
                Average(F.Reports.Where(r=>r.Day>=start).Append(report))));  // ↳ Übergibt Average(F.Reports.Where(r=>r.Day>=start)…
            if(f.Past.Count>FrostLedger.Records)f.Past.RemoveAt(FrostLedger.Records);  // ↳ Ruft f.Past.RemoveAt mit FrostLedger.Records auf, falls f.Past.Count>FrostLedger.Records
        }  // ↳ Ende von Bedingung f.Peak>=2
        if(f.Covered.Count>0)report.Log.Events.Add($"Der Frühling ist vorbei. Das Vlies von {(f.Covered.Count==1?"1 Beet":$"{f.Covered.Count} Beeten")} ist abgenommen.");  // ↳ Ergänzt $"Der Frühling ist vorbei. Das… in report.Log.Events, falls f.Covered.Count>0
        f.Begin=0;  // ↳ Setzt f.Begin auf 0
        f.Covered.Clear();  // ↳ Leert f.Covered
    }  // ↳ Ende von CloseSpring

    // Vor den Beeten: die Nacht nach dem heutigen Tag im Freiland am Hof. Liest nur das Klima des Tages.
    void FrostEvening()  // ↳ Definiert die Aktion FrostEvening
    {  // ↳ Beginn von FrostEvening
        var f=S.Frost??=new();  // ↳ Initialisiert f mit S.Frost??=new()
        if(F.Season!=0)return;  // ↳ Beendet den Aufruf, falls F.Season!=0
        if(f.Begin==0)StartSpring(f);  // ↳ Ruft StartSpring mit f auf, falls f.Begin==0
        var (low,stage)=FrostTonight;  // ↳ Setzt var (low,stage) auf FrostTonight
        if(stage==0)return;  // ↳ Beendet den Aufruf, falls stage==0
        f.Nights=Math.Min(FrostLedger.Count,f.Nights+1);  // ↳ Setzt f.Nights auf den kleineren Wert aus (FrostLedger.Count,f.Nights+1)
        f.Last=F.Day;f.Level=stage;f.Cold=low;  // ↳ Setzt f.Last auf F.Day
        f.Low=Math.Min(f.Low,low);f.Peak=Math.Max(f.Peak,stage);  // ↳ Setzt f.Low auf den kleineren Wert aus (f.Low,low)
        int blossoms=0;  // ↳ Initialisiert blossoms mit 0
        if(f.Rule>0&&!FrostGrace)  // ↳ Führt den Zweig aus, wenn f.Rule>0&&!FrostGrace
            foreach(var tree in S.Trees.Where(x=>x.Days>=FrostLedger.Bloom&&Sprouted(x)&&stage>=BlossomStage(x))){  // ↳ Nur ausgetriebene Bäume haben offene Blüten, ruhende Knospen bleiben frosthart.
                tree.Frost=Math.Min(FrostLedger.Blossom,tree.Frost+1);  // ↳ Setzt tree.Frost auf den kleineren Wert aus (FrostLedger.Blossom,tree.Frost+1)
                blossoms++;  // ↳ Erhöht blossoms um eins
            }  // ↳ Ende von Schleife über S.Trees.Where(x=>x.Days>…
        F.Log.Events.Add((f.Rule==0?$"{FrostStageName(stage)} · {low} °C in der Nacht am Hof.":FrostGrace?  // ↳ Ergänzt (f.Rule==0?$"{FrostStageName… in F.Log.Events
            $"{FrostStageName(stage)} · {low} °C am Hof. Im ersten Frühling des Hofes erfriert noch nichts.":stage switch{  // ↳ Ergänzt die Argumente von F.Log.Events.Add
            1=>$"Frostnacht · {low} °C am Hof. Im Freiland sind wärmeliebende Kulturen gefährdet.",  // ↳ Für 1 gilt $"Frostnacht · {low} °C am Hof. Im…
            2=>$"Spätfrost · {low} °C am Hof. Im Freiland sind auch übliche Kulturen und Blüten gefährdet.",  // ↳ Für 2 gilt $"Spätfrost · {low} °C am Hof. Im Freiland…
            _=>$"Strenger Spätfrost · {low} °C am Hof. Im Freiland sind auch abgehärtete Kulturen gefährdet."})+  // ↳ Für _ gilt $"Strenger Spätfrost · {low} °C am Hof. Im…
            (blossoms>0?$" Blüten an {(blossoms==1?"1 "+FruitOn(S.Trees.First(x=>x.Frost>0)).Tree:$"{blossoms} {TreeWords(S.Trees.Where(x=>x.Frost>0)).Trees}n")} erfroren.":""));  // ↳ Ergänzt die Argumente von F.Log.Events.Add
    }  // ↳ Ende von FrostEvening

    // Einmal je Tagesabschluss, nach Trockenheit und Nässe und vor dem Vertrauen der Haushalte.
    void FrostDawn(Report report)  // ↳ Definiert die Aktion FrostDawn
    {  // ↳ Beginn von FrostDawn
        var f=S.Frost??=new();  // ↳ Initialisiert f mit S.Frost??=new()
        if(F.Season!=0&&f.Begin>0)CloseSpring(f,report);  // ↳ Ruft CloseSpring auf, falls F.Season!=0&&f.Begin>0
        if(F.Season==0&&f.Begin==0)StartSpring(f);  // ↳ Ruft StartSpring mit f auf, falls F.Season==0&&f.Begin==0
        // Nach einer Nacht ab Spätfrost fehlt auf den anderen Höfen junge Ware. Die Lücke klingt langsam ab.
        bool bitten=f.Last==F.Day-1&&f.Level>=2&&!FrostGrace;  // ↳ Initialisiert bitten mit f.Last==F.Day-1&&f.Level>=2&&!FrostGrace
        f.Shortage=f.Rule>0&&bitten?Math.Min(Math.Max(f.Limit,f.Shortage),f.Shortage+3*f.Rule*f.Level):Math.Max(0,f.Shortage-FrostLedger.Fade);  // ↳ Setzt f.Shortage auf je nach f.Rule>0&&bitten entweder Math.Min(Math.Max… oder Math.Max(0,f…
        if(f.Shortage>f.Limit)f.Shortage=Math.Max(f.Limit,f.Shortage-FrostLedger.Fade);  // ↳ Setzt f.Shortage auf den größeren Wert aus (f.Limit,f.Shortage-FrostLedger.Fade), falls f.Shortage>f.Limit
        if(f.Begin>0)f.Most=Math.Max(f.Most,f.Shortage);  // ↳ Setzt f.Most auf den größeren Wert aus (f.Most,f.Shortage), falls f.Begin>0
        f.Covered.RemoveAll(id=>By(id)?.Kind!="bed");  // ↳ Ruft f.Covered.RemoveAll auf
    }  // ↳ Ende von FrostDawn

    // Für „Heute am Hof“: Freilandbeete, die heute Nacht erfrieren und die Vlies davor bewahrt, das gefährdetste zuerst.
    // Liest nur den Spielstand wie jede Auskunft zum nächsten Schritt. Hält auch Vlies die Nacht nicht ab oder reicht
    // die Kasse nicht für alle diese Beete, bleibt es bei der Warnung in Hofpost und Talbote, und die Zeile nennt die
    // nächste Arbeit. So steht dort nie ein Schritt, der sich nicht ausführen lässt.
    public StartStep? FrostStep()  // ↳ Bietet nur Frostschutz an, den der Hof auch bezahlen und wirksam einsetzen kann.
    {  // ↳ Beginn von FrostStep
        var open=F.Tiles.Where(FleeceSaves).OrderByDescending(t=>FrostLimit(t.Crop)).ThenBy(t=>t.Id).ToList();  // ↳ Initialisiert open mit eine Liste aus F.Tiles.Where(FleeceSaves)…
        if(open.Count==0||FleeceOffer(open.Count) is not {Ok:true} offer)return null;  // ↳ Liefert null, falls open.Count==0||FleeceOffer(open.Count)…
        var (low,stage)=FrostTonight;  // ↳ Setzt var (low,stage) auf FrostTonight
        return new(StartStage.Frost,"chain",open.Count==1?$"{Content.Goods[open[0].Crop].Name} erfriert heute Nacht":$"{open.Count} Beete erfrieren heute Nacht",  // ↳ Liefert eine neue Instanz mit (StartStage.Frost,"chain",open.Count=…
            $"{FrostStageName(stage)} mit {low} °C am Hof. Vlies hält die Nacht am Beet {FrostLedger.Cover} Grad wärmer und kostet "+  // ↳ Übergibt $"{FrostStageName(stage)} mit {low} °C am…
            $"{Euro.Show(offer.Cost)}. Öffne die Wirkungskette und lege es über {(open.Count==1?"das Beet":"die Beete")}.",open[0].Id,"",open.Count);  // ↳ Vervollständigt den Rückgabewert von FrostStep
    }  // ↳ Ende von FrostStep
    // Freilandbeete ohne Vlies, das gefährdetste zuerst: Beete, die Vlies heute Nacht vor dem Erfrieren bewahrt, dann
    // wärmeliebend vor üblich vor abgehärtet, bepflanzt vor leer. So deckt das Angebot aus „Heute am Hof“ genau diese ab.
    List<Tile> FleeceCandidates()=>F.Tiles.Where(t=>Outdoors(t)&&!Fleeced(t.Id))  // ↳ FleeceCandidates liefert eine Liste aus F.Tiles.Where(t=>Outdoors(t)&&!Fleeced(t…
        .OrderBy(t=>FleeceSaves(t)?0:1).ThenBy(t=>t.Crop==""||t.Ready?1:0).ThenByDescending(t=>t.Crop==""?int.MinValue:FrostLimit(t.Crop)).ThenBy(t=>t.Id).ToList();  // ↳ Ergänzt die Argumente von F.Tiles.Where(t=>Outdoors(t…
    // Vorschau und Buchung rechnen mit derselben Funktion.
    public FleeceOffer FleeceOffer(int beds)  // ↳ Definiert FleeceOffer mit Rückgabetyp FleeceOffer
    {  // ↳ Beginn von FleeceOffer
        bool open=FrostRule>0&&F.Season==0&&!FrostGrace;  // ↳ Initialisiert open mit FrostRule>0&&F.Season==0&&!FrostGrace
        var candidates=open?FleeceCandidates():[];  // ↳ Initialisiert candidates mit je nach open entweder FleeceCandidates(… oder []
        int room=candidates.Count;  // ↳ Initialisiert room mit candidates.Count
        decimal cost=Euro.Round(Math.Clamp(beds,0,FrostLedger.Beds)*FrostLedger.Fee);  // ↳ Initialisiert cost mit den gerundeten Wert aus (Math.Clamp(beds,0,FrostLedger.Beds…
        string reason=FrostRule==0?"Die Regel „Spätfrost“ ist aus. Vlies hätte keine Wirkung.":  // ↳ Initialisiert reason mit je nach FrostRule==0 entweder "Die Regel… oder F.Season!…
            F.Season!=0?"Vlies liegt nur im Frühling. Außerhalb des Frühlings droht kein Spätfrost.":  // ↳ Verknüpft die Teilausdrücke mit !=
            FrostGrace?"Im ersten Frühling des Hofes erfriert noch nichts. Vlies lohnt sich ab dem nächsten Frühling.":  // ↳ Ergänzt den Wert für reason
            room==0?(F.Tiles.Any(Outdoors)?"Alle Freilandbeete liegen bereits unter Vlies.":"Lege zuerst ein Beet im Freiland an."):  // ↳ Verknüpft die Teilausdrücke mit ==
            beds<1?"Mindestens ein Beet wählen.":  // ↳ Verknüpft die Teilausdrücke mit <
            beds>room?$"Ohne Vlies {(room==1?"ist nur noch 1 Beet":$"sind nur noch {room} Beete")}.":  // ↳ Verknüpft die Teilausdrücke mit >
            F.Money<cost?$"Für das Vlies fehlen {Euro.Show(cost-F.Money)}.":  // ↳ Verknüpft die Teilausdrücke mit <
            !WaterBudget(cost)?"Der heutige Buchungsrahmen ist ausgeschöpft.":"";  // ↳ Ergänzt den Wert für reason
        return new(beds,cost,room,candidates.Take(Math.Clamp(beds,0,room)).Select(t=>t.Id).ToList(),reason){Day=F.Day,Revision=Revision,Cash=F.Money};  // ↳ Liefert eine neue Instanz mit (beds,cost,room,candidates.Take(Math.Clamp…
    }  // ↳ Ende von FleeceOffer
    public Result LayFleece(int beds)=>ConfirmFleece(FleeceOffer(beds));  // ↳ LayFleece liefert ConfirmFleece(FleeceOffer(beds))

    // Gebucht wird nur das Angebot, das die Spielerin geprüft hat. Ein zweiter Klick oder ein inzwischen
    // geänderter Hof führt zurück zur Auswahl.
    public Result ConfirmFleece(FleeceOffer quote)  // ↳ Definiert ConfirmFleece mit Rückgabetyp Result
    {  // ↳ Beginn von ConfirmFleece
        if(quote==null)return No("Wähle die Beete erneut.");  // ↳ Meldet die Ablehnung „Wähle die Beete erneut.“, falls quote==null
        var offer=FleeceOffer(quote.Beds);  // ↳ Initialisiert offer mit FleeceOffer(quote.Beds)
        if(offer!=quote)return No("Die Beete oder die Kasse haben sich geändert. Prüfe das Angebot erneut.");  // ↳ Ruft No auf, falls offer!=quote
        if(!offer.Ok)return No(offer.Reason);  // ↳ Ruft No mit offer.Reason auf, falls !offer.Ok
        var f=S.Frost??=new();  // ↳ Initialisiert f mit S.Frost??=new()
        if(f.Begin==0)StartSpring(f);  // ↳ Ruft StartSpring mit f auf, falls f.Begin==0
        Pay("Vlies",offer.Cost);  // ↳ Ruft Pay auf
        f.Covered.AddRange(offer.Sites);  // ↳ Ruft f.Covered.AddRange mit offer.Sites auf
        f.Covered.Sort();  // ↳ Ruft f.Covered.Sort auf
        f.Paid=Math.Min(1_000_000_000m,f.Paid+offer.Cost);  // ↳ Setzt f.Paid auf den kleineren Wert aus (1_000_000_000m,f.Paid+offer.Cost)
        Revision++;  // ↳ Erhöht Revision um eins
        return Yes($"Vlies über {(offer.Beds==1?"1 Beet":$"{offer.Beds} Beete")} gelegt   ·   −{Euro.Show(offer.Cost)}");  // ↳ Ruft Yes auf
    }  // ↳ Ende von ConfirmFleece

    // Kurzfassung für Talbote, Hofpost und lokale Assistenz. Leer, solange nichts auffällt. Im ersten Frühling
    // des Hofes bleibt sie leer: Die Frostnächte stehen dann nur im Tagesbuch und im Kettenfenster.
    public string FrostHeadline()  // ↳ Definiert FrostHeadline mit Rückgabetyp string
    {  // ↳ Beginn von FrostHeadline
        if(S.Frost is not {} f||FrostGrace)return "";  // ↳ Liefert "", falls S.Frost is not {} f||FrostGrace
        var (low,tonight)=FrostTonight;  // ↳ Setzt var (low,tonight) auf FrostTonight
        int stage=f.StageOn(F.Day);  // ↳ Initialisiert stage mit f.StageOn(F.Day)
        if(stage==0&&tonight==0&&!FrostAftermath)return "";  // ↳ Liefert "", falls stage==0&&tonight==0&&!FrostAftermath
        string head=tonight>0?$"{FrostStageName(tonight)} erwartet · heute Nacht bis {low} °C":  // ↳ Initialisiert head mit je nach tonight>0 entweder $"{FrostStageName… oder stage>0?$"{FrostS…
            stage>0?$"{FrostStageName(stage)} · {f.Cold} °C in der Nacht nach Tag {f.Last}":"Nach dem Spätfrost";  // ↳ Verknüpft die Teilausdrücke mit >
        if(f.Rule==0)return tonight>0||stage>0?head:"";  // ↳ Liefert je nach tonight>0||stage>0 entweder head oder "", falls f.Rule==0
        int risk=tonight>0?F.Tiles.Count(FrostThreat):0;  // ↳ Initialisiert risk mit je nach tonight>0 entweder F.Tiles.Count… oder 0
        string beds=risk>0?$" · {(risk==1?"1 Beet":$"{risk} Beete")} gefährdet":"";  // ↳ Initialisiert beds mit je nach risk>0 entweder $" · {(risk==1?"1… oder ""
        string market=f.Gap>0?$" · frostempfindliche Ware im Tal {100-f.Gap} %":"";  // ↳ Initialisiert market mit je nach f.Gap>0 entweder $" · frostempfind… oder ""
        return head+beds+market;  // ↳ Liefert head+beds+market
    }  // ↳ Ende von FrostHeadline
    // Am Morgen eines Frühlingstags, dessen Nacht Frost bringt. Nur wenn die Regel Folgen hat.
    string? FrostNotice()  // ↳ Definiert FrostNotice mit Rückgabetyp string?
    {  // ↳ Beginn von FrostNotice
        if(!FrostCounts||F.Season!=0)return null;  // ↳ Liefert null, falls !FrostCounts||F.Season!=0
        var (low,stage)=FrostTonight;  // ↳ Setzt var (low,stage) auf FrostTonight
        if(stage==0)return null;  // ↳ Liefert null, falls stage==0
        int risk=F.Tiles.Count(FrostThreat);  // ↳ Initialisiert risk mit F.Tiles.Count(FrostThreat)
        return $"{FrostStageName(stage)} erwartet · heute Nacht bis {low} °C. "+(risk>0?  // ↳ Liefert $"{FrostStageName(stage)} erwartet · heute…
            $"{(risk==1?"1 Beet fällt":$"{risk} Beete fallen")} unter die Frostgrenze. Vlies hält die Nacht um {FrostLedger.Cover} Grad wärmer.":  // ↳ Vervollständigt den Rückgabewert von FrostNotice
            "Deine Beete im Freiland bleiben über ihrer Frostgrenze.");  // ↳ Vervollständigt den Rückgabewert von FrostNotice
    }  // ↳ Ende von FrostNotice
    public (decimal Before,decimal During,int Count) FrostResult()=>S.Frost is {Begin:>0} f&&f.Nights>0?SpellResult(F.Day-f.Begin+1):(0,0,0);  // ↳ FrostResult liefert je nach S.Frost is {Begin:>0}… entweder SpellResult(F… oder (0,0,0)

    // Die zwölf Glieder in der Reihenfolge ihrer Wirkung. Alle Werte stammen aus dem laufenden Spielstand.
    public CausalChain FrostChain()  // ↳ Definiert FrostChain mit Rückgabetyp CausalChain
    {  // ↳ Beginn von FrostChain
        var f=S.Frost;  // ↳ Initialisiert f mit S.Frost
        int rule=FrostRule,stage=FrostStage,gap=FrostGap;  // ↳ Legt rule, stage, gap vom Typ int an
        bool on=rule>0,spring=F.Season==0,grace=FrostGrace,counts=on&&!grace;  // ↳ Legt on, spring, grace, counts vom Typ bool an
        var (low,tonight)=FrostTonight;  // ↳ Setzt var (low,tonight) auf FrostTonight
        int alert=Math.Max(stage,tonight);  // ↳ Initialisiert alert mit den größeren Wert aus (stage,tonight)
        var open=F.Tiles.Where(Outdoors).ToList();  // ↳ Initialisiert open mit eine Liste aus F.Tiles.Where(Outdoors)
        var beds=open.Where(t=>t.Crop!="").ToList();  // ↳ Initialisiert beds mit eine Liste aus open.Where(t=>t.Crop!="")
        var growing=beds.Where(t=>!t.Ready).ToList();  // ↳ Initialisiert growing mit eine Liste aus beds.Where(t=>!t.Ready)
        int threat=growing.Count(FrostThreat),covered=open.Count(t=>Fleeced(t.Id));  // ↳ Legt threat, covered vom Typ int an
        int exposed=growing.Count(t=>!Fleeced(t.Id)&&FrostLimit(t.Crop)>FrostLedger.Severe+1);  // ↳ Initialisiert exposed mit growing.Count(t=>!Fleeced(t.Id…
        int warm=growing.Count(t=>FrostLimit(t.Crop)==FrostLedger.Tender),hardy=growing.Count(t=>FrostLimit(t.Crop)<=FrostLedger.Severe+1);  // ↳ Legt warm, hardy vom Typ int an
        var tolls=beds.Select(t=>(Bed:t,Toll:FrostToll(t),Frost:History(t)?.Frost??0)).ToList();  // ↳ Initialisiert tolls mit eine Liste aus beds.Select(t=>(Bed:t,Toll:FrostToll(t)…
        int bitten=tolls.Count(x=>x.Frost>0),worse=tolls.Count(x=>x.Toll.Grade<0),fewer=beds.Sum(FrostLoss);  // ↳ Legt bitten, worse, fewer vom Typ int an
        var trees=S.Trees;  // ↳ Initialisiert trees mit S.Trees
        int blooming=trees.Count(t=>t.Days>=FrostLedger.Bloom&&(F.Season!=0||Sprouted(t))),frozen=trees.Count(t=>t.Frost>0);  // ↳ Im Frühling zählen nur ausgetriebene Bäume als blühfähig.
        int blossomLoss=trees.Count==0?0:trees.Max(BlossomLoss);  // ↳ Initialisiert blossomLoss mit je nach trees.Count==0 entweder 0 oder trees.Max…
        var result=FrostResult();  // ↳ Initialisiert result mit FrostResult()
        string off="Regel „Spätfrost“ ist aus. Frostnächte werden gezählt, haben aber keine Folgen.";  // ↳ Initialisiert off mit "Regel „Spätfrost“ ist aus. Frostnächte…
        string mercy=grace?" Im ersten Frühling des Hofes werden Frostnächte nur gezählt. Ab dem nächsten Frühling haben sie Folgen.":"";  // ↳ Initialisiert mercy mit je nach grace entweder " Im ersten… oder ""
        List<ChainLink> links=[];  // ↳ Initialisiert links mit []

        links.Add(new("weather","Klare Frostnacht",  // ↳ Ergänzt new("weather","Klare Frostnacht"… in links
            !spring?"Spätfrost droht nur im Frühling":tonight>0?$"Heute Nacht bis {low} °C erwartet · {FrostStageName(tonight)}":  // ↳ Übergibt !spring?"Spätfrost droht nur im…
                stage>0?$"{FrostStageName(stage)} · {f!.Cold} °C in der Nacht nach Tag {f.Last}":$"Heute Nacht {low} °C erwartet · frostfrei",  // ↳ Verknüpft die Teilausdrücke mit >
            alert,  // ↳ Übergibt alert
            $"Die Nacht folgt dem Tag. Unter klarem Himmel fällt sie bis zu 9 Grad unter den Tageswert, unter Wolken 5, bei Regen, Nebel oder Schnee 3. Frost zählt nur im Frühling, wenn die Saat im Boden ist. Unter 0 °C gilt eine Frostnacht, ab {FrostLedger.Common} °C Spätfrost, ab {FrostLedger.Severe} °C strenger Spätfrost."+mercy,  // ↳ Übergibt $"Die Nacht folgt dem Tag. Unter klarem…
            !spring?"Im nächsten Frühling bringen klare Nächte der ersten Tage am ehesten Frost.":  // ↳ Übergibt !spring?"Im nächsten Frühling bringen…
                F.Forecast=="sun"?"Morgen ist es sonnig. Klare Nächte werden am kältesten.":$"Morgen ist es {Content.Weather[F.Forecast].ToLowerInvariant()}. Wolken und Niederschlag halten die Nacht wärmer.",  // ↳ Verknüpft die Teilausdrücke mit ==
            "paper",!spring?"außerhalb":$"{low} °C"));  // ↳ Übergibt "paper"

        links.Add(new("risk","Gefährdete Beete",  // ↳ Ergänzt new("risk","Gefährdete Beete",… in links
            growing.Count==0?"Keine junge Kultur im Freiland":tonight>0&&counts?$"{threat} von {growing.Count} Beeten fallen heute Nacht unter ihre Frostgrenze":  // ↳ Übergibt growing.Count==0?"Keine junge Kultur im…
                $"{warm} wärmeliebende, {growing.Count-warm-hardy} übliche und {hardy} abgehärtete Kulturen im Freiland",  // ↳ Ergänzt die Argumente von links.Add
            !counts||threat==0?0:threat*2<Math.Max(1,growing.Count)?2:3,  // ↳ Übergibt !counts||threat==0?0:threat*2<Math.Max(1…
            on?$"Jede Kultur hat eine Frostgrenze. Wärmeliebende wie Tomate, Bohne oder Zucchini erfrieren schon ab {FrostLedger.Tender-1} °C am Beet, übliche wie Möhre, Radieschen oder Mangold ab {FrostLedger.Common} °C, abgehärtete wie Salat, Spinat oder Erbse ab {FrostLedger.Severe} °C. Senken, Schatten und nasser Boden machen die Nacht am Beet bis zu 2 Grad kälter. Unter Glas erfriert nichts."+mercy:off,  // ↳ Übergibt on?$"Jede Kultur hat eine Frostgrenze.…
            warm>0?"Säe Wärmeliebendes erst, wenn die Nächte frostfrei bleiben, oder lege Vlies darüber.":"Abgehärtete Kulturen überstehen auch kalte Nächte am besten.",  // ↳ Übergibt warm>0?"Säe Wärmeliebendes erst, wenn die…
            "frost",threat==1?"1 Beet":$"{threat} Beete"));  // ↳ Übergibt "frost"

        links.Add(new("fleece","Aufwand für Frostschutz",  // ↳ Ergänzt new("fleece","Aufwand für… in links
            (open.Count==0?"Kein Freilandbeet":$"{covered} von {open.Count} Beeten unter Vlies")+$" · {Euro.Show(FrostLedger.Fee)} je Beet"+(FleecePaid>0?$" · bisher {Euro.Show(FleecePaid)}":""),  // ↳ Übergibt (open.Count==0?"Kein Freilandbeet":$"{cove…
            !counts||!spring||exposed==0?0:threat>0?3:tonight>0?2:0,  // ↳ Übergibt !counts||!spring||exposed=…
            on?$"Vlies hält die Nacht am Beet um {FrostLedger.Cover} Grad wärmer. Es wird je Frühling einmal bezahlt und am Ende des Frühlings abgenommen. Strenger Spätfrost dringt auch durch Vlies."+mercy:off,  // ↳ Übergibt on?$"Vlies hält die Nacht am Beet um…
            !spring?"Vlies gibt es wieder im nächsten Frühling.":exposed>0?$"{(exposed==1?"1 gefährdetes Beet liegt":$"{exposed} gefährdete Beete liegen")} noch ohne Vlies. Das Angebot beginnt bei den wärmeliebenden Kulturen.":  // ↳ Übergibt !spring?"Vlies gibt es wieder im nächsten…
                open.Count==0?"Lege zuerst ein Beet im Freiland an.":"Alle gefährdeten Freilandbeete sind geschützt.",  // ↳ Verknüpft die Teilausdrücke mit ==
            "frost",exposed==0?"geschützt":exposed==1?"1 Beet offen":$"{exposed} Beete offen"));  // ↳ Übergibt "frost"

        links.Add(new("bitten","Erfrorene Triebe",  // ↳ Ergänzt new("bitten","Erfrorene Triebe",… in links
            beds.Count==0?"Keine Kultur im Freiland":$"{bitten} von {beds.Count} Beeten mit Frostnächten",  // ↳ Übergibt beds.Count==0?"Keine Kultur im…
            !on?0:bitten==0?0:bitten*2<Math.Max(1,beds.Count)?2:3,  // ↳ Übergibt !on?0:bitten==0?0:bitten*2<Math.Max(1,beds…
            on?"Fällt die Nacht am Beet unter die Frostgrenze der Kultur, zählt sie eine Frostnacht. Die Nächte bleiben bis zur Ernte dieser Runde bestehen."+mercy:off,  // ↳ Übergibt on?"Fällt die Nacht am Beet unter die…
            "Im Pflanzenverlauf stehen die Frostnächte jeder Kultur. Die nächste Runde beginnt wieder ohne.",  // ↳ Übergibt "Im Pflanzenverlauf stehen die Frostnächte…
            "frost",bitten==1?"1 Beet":$"{bitten} Beete"));  // ↳ Übergibt "frost"

        links.Add(new("grade","Geringere Erntequalität",  // ↳ Ergänzt new("grade","Geringere… in links
            worse==0?"Keine Güte betroffen":worse==1?"1 Beet eine Güteklasse niedriger":$"{worse} Beete eine Güteklasse niedriger",  // ↳ Übergibt worse==0?"Keine Güte betroffen":worse=…
            worse==0?0:worse*2<Math.Max(1,beds.Count)?2:3,  // ↳ Übergibt worse==0?0:worse*2<Math.Max(1,beds.Count…
            on?"Schon nach der ersten Frostnacht verliert die Ernte dieser Runde eine Güteklasse. Ware geringerer Güte bringt 20 % weniger als Standardware."+  // ↳ Übergibt on?"Schon nach der ersten Frostnacht…
                (LinesDiffer?" Robuste eigene Linien vertragen ein bis zwei Nächte mehr, die empfindlichsten eine weniger.":""):off,  // ↳ Ergänzt die Argumente von links.Add
            "Erfrorene Triebe wachsen weiter, die Güte bleibt bis zur Ernte dieser Runde gemindert.",  // ↳ Übergibt "Erfrorene Triebe wachsen weiter, die Güte…
            "frost",worse==1?"1 Beet":$"{worse} Beete"));  // ↳ Übergibt "frost"

        links.Add(new("yield","Geringere Erntemenge",  // ↳ Ergänzt new("yield","Geringere… in links
            (fewer>0?$"{fewer} Stück weniger erwartet":"Keine Einbuße erwartet")+(f is {Lost:>0}?$" · bisher {f.Lost} Stück erfroren":""),  // ↳ Übergibt (fewer>0?$"{fewer} Stück weniger…
            !on?0:fewer>0?3:worse>0?1:0,  // ↳ Übergibt !on?0:fewer>0?3:worse>0?1:0
            on?$"Kulturen mit mehreren Stück je Ernte verlieren ab {(rule==3?"einer Frostnacht":"2 Frostnächten")} einzelne Stück. Bei lebenden Pflanzen bleibt ein Stück. Trockenstress, Fäulnis und Frost treffen dieselbe Ernte nicht doppelt, es gilt die größere Einbuße."+  // ↳ Ein vollständiger Verlust ist nur nach ausdrücklicher Freigabe am letzten Trieb möglich.
                (LinesDiffer?" Bei eigenen Linien verschiebt die Widerstandskraft auch diese Schwelle.":""):off,  // ↳ Ergänzt die Argumente von links.Add
            "Eine neue Aussaat nach den Frostnächten beginnt ohne Einbuße.",  // ↳ Übergibt "Eine neue Aussaat nach den Frostnächten…
            "harvest",fewer>0?$"−{fewer} Stück":"ohne Einbuße"));  // ↳ Übergibt "harvest"

        // Das Glied gilt für alle Obstbäume (BP-032.17, BP-034.03). Bis zum 23.12. sprachen Titel, Erklärung und Rat nur
        // von Äpfeln, und „bis 1 Äpfel weniger“ stand in der Mehrzahl, obwohl jede Frucht zählte.
        links.Add(new("blossom","Erfrorene Obstblüten",  // ↳ Titel für jede Obstart, bis zum 23.12. „Erfrorene Apfelblüten“.
            trees.Count==0?"Kein Obstbaum auf dem Hof":frozen==0?$"{blooming} von {trees.Count} {TreeWords(trees).Trees}n blühfähig · keine Blüte erfroren":  // ↳ Ohne Baum, ohne Blütenfrost oder mit der Zahl der Bäume nach ihrer Frucht.
                $"{frozen} von {trees.Count} {TreeWords(trees).Trees}n mit Blütenfrost · bis {FruitCount(trees,blossomLoss)} weniger je Ansatz"+(f is {Apples:>0}?$" · bisher {FruitCount(trees,f.Apples)} weniger":""),  // ↳ Zahl und Fruchtwort passen zusammen, etwa „bis 1 Apfel“ oder „bisher 3 Kirschen“.
            !counts||frozen==0?0:frozen*2<Math.Max(1,trees.Count)?2:3,  // ↳ Übergibt !counts||frozen==0?0:frozen*2<Math.Max(1…
            on?$"Ab Spätfrost erfrieren die Blüten blühfähiger Obstbäume, sobald sie nach der Winterruhe ausgetrieben haben, bei {TenderBlossoms} schon in einer einfachen Frostnacht. Jeder Fruchtansatz dieses Jahres trägt dann weniger Früchte: bei Leicht eine, bei Mittel eine je Nacht bis zwei, bei Stark zwei je Nacht bis vier. Mindestens eine Frucht bleibt."+mercy:off,  // ↳ Nennt die Frostschwelle je Obstart wie BlossomStage und die Einbuße je Regelstufe wie FrostLedger.BlossomLoss.
            $"Gegen Blütenfrost hilft kein Vlies. Ein passender Pollenspender derselben Frucht in der Nähe bringt je nach Sorte {PollenBonus} Früchte mehr je Ansatz.",  // ↳ Mehrertrag aus den Sorten wie in Orchard.ValidFruit, bis zum 23.12. pauschal „zwei Äpfel mehr“.
            "book",frozen==0?"ohne Blütenfrost":frozen==1?"1 Baum":$"{frozen} Bäume"));  // ↳ Übergibt "book"

        links.Add(new("supply","Sinkendes Marktangebot",  // ↳ Ergänzt new("supply","Sinkendes… in links
            on?$"Frostempfindliche Ware im Tal {100-gap} % des Üblichen":"Angebot unverändert",  // ↳ Übergibt on?$"Frostempfindliche Ware im Tal…
            gap==0?0:gap<10?1:gap<25?2:3,  // ↳ Übergibt gap==0?0:gap<10?1:gap<25?2:3
            on?$"Spätfrost trifft auch die anderen Höfe im Tal. Nach jeder Nacht ab {FrostLedger.Common} °C fehlt dort junge Ware, am meisten Wärmeliebendes. Die Lücke klingt danach täglich um {FrostLedger.Fade} Punkte ab."+mercy:off,  // ↳ Übergibt on?$"Spätfrost trifft auch die anderen…
            ScarceDemand?"Jeder Haushalt nimmt zurzeit ein Stück mehr pro Tag ab.":"Wer jetzt gesunde Ware aus Gewächshaus oder Vlies liefern kann, füllt eine Lücke, die andere Höfe hinterlassen.",  // ↳ Übergibt ScarceDemand?"Jeder Haushalt nimmt zurzeit…
            "buyers",$"{100-gap} %"));  // ↳ Übergibt "buyers"

        links.Add(PriceLink(on,off,"Der Tagespreis steigt mit der Lücke im Tal. Wärmeliebende Ware wie Tomaten oder Bohnen reagiert am stärksten, abgehärtete wie Salat oder Spinat am schwächsten. Eingekochtes folgt seiner Zutat zur Hälfte.",  // ↳ Ergänzt PriceLink(on,off,"Der Tagespreis… in links
            "Der Aufschlag gilt an Markt, Hofstand und Haustür. Er sinkt nach dem Frost täglich. Was jetzt gesund ist, verkauft sich besser als später."));  // ↳ Übergibt "Der Aufschlag gilt an Markt, Hofstand und…
        links.Add(MoodLink(off));  // ↳ Ergänzt MoodLink(off) in links

        var last=FrostHistory.Count>0?FrostHistory[0]:null;  // ↳ Initialisiert last mit je nach FrostHistory.Count>0 entweder FrostHistory[0] oder null
        links.Add(new("profit","Veränderte Rentabilität",  // ↳ Ergänzt new("profit","Veränderte… in links
            result.Count==0?(last!=null?$"Letzter Frühling mit Spätfrost · {Euro.Show(last.During,true)} je Tag, davor {Euro.Show(last.Before,true)}":"Noch kein Vergleich"):  // ↳ Übergibt result.Count==0?(last!=null?$"Letzter…
                $"{Euro.Show(result.During,true)} je Tag in diesem Frühling · davor {Euro.Show(result.Before,true)}"+(FleecePaid>0?$" · Vlies {Euro.Show(FleecePaid)}":""),  // ↳ Verknüpft die Teilausdrücke mit +
            result.Count==0?0:result.During<result.Before?2:1,  // ↳ Übergibt result.Count==0?0:result.During<result…
            "Höhere Preise stehen gegen Vlies, geringere Güte, erfrorene Stück und weniger Obst. Verglichen wird das durchschnittliche Tagesergebnis des Frühlings mit der Woche davor.",  // ↳ Übergibt "Höhere Preise stehen gegen Vlies,…
            "Unter Einnahmen und Ausgaben findest du die Buchung „Vlies“ neben den Verkaufserlösen.",  // ↳ Übergibt "Unter Einnahmen und Ausgaben findest du…
            "history",result.Count>0?Euro.Show(result.During,true):last!=null?Euro.Show(last.During,true):"kein Vergleich"));  // ↳ Übergibt "history"
        links.Add(RelationsLink(off));  // ↳ Ergänzt RelationsLink(off) in links

        string state=!on?"Regel aus · Verlauf ohne Folgen":grace&&spring?"Erster Frühling · Frostnächte ohne Folgen":  // ↳ Initialisiert state mit je nach !on entweder "Regel aus ·… oder grace&&spring?"Er…
            tonight>0?$"{FrostStageName(tonight)} erwartet · heute Nacht {low} °C":stage>0?$"{FrostStageName(stage)} · {f!.Cold} °C":  // ↳ Verknüpft die Teilausdrücke mit >
            FrostAftermath?"Erholung nach dem Spätfrost":spring?"Frühling · frostfrei":"Kein Spätfrost außerhalb des Frühlings";  // ↳ Ergänzt den Wert für state
        string summary=!on?off:grace?"Im ersten Frühling des Hofes zählt das Spiel Frostnächte nur. Ab dem nächsten Frühling treffen sie junge Kulturen, Obstblüten und das Angebot im Tal.":  // ↳ Initialisiert summary mit je nach !on entweder off oder grace?"Im ersten…
            alert==0&&!FrostAftermath?"Zurzeit droht kein Spätfrost. Die Kette beginnt mit der ersten Frostnacht im Frühling.":FrostHeadline()+".";  // ↳ Verknüpft die Teilausdrücke mit &&
        return new("frost","Spätfrost",state,summary,counts?alert:0,links);  // ↳ Liefert eine neue Instanz mit ("frost","Spätfrost",state,summary…
    }  // ↳ Ende von FrostChain
}  // ↳ Ende von Valley
