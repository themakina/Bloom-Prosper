using System.Text.Json.Serialization;
using Bloom;
using static Bloom.Result;
namespace Tal;

// Wirkungskette Spätfrost. Ein drittes Hauptbuch neben Trockenheit und Dauerregen, nur ganze Zahlen und
// Cent-Beträge, keine eigene Zufallszahl. Die Nacht folgt dem Tagesklima des Hofes: Unter klarem Himmel fällt
// sie am tiefsten. Spät heißt hier: im Frühling, wenn die Saat schon im Boden ist. Die Stufen folgen den
// Frostgrenzen der Kulturen. Knappheit und Vertrauen teilt die Kette mit den beiden anderen.
public sealed record FrostEpisode(int Start,int Nights,int Peak,int Low,int Bitten,int Shortage,decimal Before,decimal During)
{
    internal bool Valid(int day)=>Start>=1&&Start<=day&&Nights is >=1 and <=FrostLedger.Count&&Peak is 2 or 3&&
        Low is >=FrostLedger.Floor and <0&&Bitten is >=0 and <=DryLedger.Counter&&Shortage is >=0 and <=DryLedger.MaxShortage&&
        Euro.Valid(Math.Abs(Before))&&Euro.Valid(Math.Abs(During));
}

public sealed class FrostLedger
{
    // Unter Tender Grad sind wärmeliebende Kulturen gefährdet, ab Common übliche, ab Severe auch abgehärtete. Eine Frostnacht bestimmt
    // Kept Tage lang die Lage im Tal. Doppelt gelegtes Vlies hält die Nacht am Beet um Cover Grad wärmer.
    // Feuchte Beete sind nachts oft zwei Grad kälter als der Hofplatz, darum reicht es für übliche Kulturen
    // durch einen Spätfrost, für wärmeliebende nur durch eine leichte Frostnacht. Apfelbäume blühen ab
    // Bloom Wachstumstagen.
    public const int DefaultRule=1,Records=8,Count=99,Floor=-30,Tender=0,Common=-2,Severe=-5,Kept=3,Cover=4,Beds=4096,Bloom=6,Blossom=9,Fade=2;
    public const decimal Fee=3;
    static readonly int[] Cap=[0,18,30,DryLedger.MaxShortage];

    public int Rule=DefaultRule;
    // Erster Tag des laufenden Frühlings (0 außerhalb), Frostnächte, Tag, Stufe und Temperatur der letzten
    // Frostnacht, tiefste Nacht, höchste Stufe, Beetnächte mit Frost, erfrorene Stück bei der Ernte, Äpfel
    // weniger nach Blütenfrost, fehlende frostempfindliche Ware im Tal in Prozent und deren Höchstwert. Die Ernte
    // erfrorener Beete fällt oft erst in den Sommer und zählt bis zum nächsten Frühling dazu.
    public int Begin,Nights,Last,Level,Cold,Low,Peak,Bitten,Lost,Apples,Shortage,Most;
    public decimal Paid;
    // Freilandbeete unter Vlies im laufenden Frühling, aufsteigend nach Nummer.
    public List<int> Covered=[];
    public List<FrostEpisode> Past=[];

    public static int StageOf(int low)=>low>=0?0:low<=Severe?3:low<=Common?2:1;
    public int StageOn(int day)=>Last>0&&day-Last<Kept?Level:0;
    [JsonIgnore] public int Gap=>Rule==0?0:Shortage;
    [JsonIgnore] public int Limit=>Cap[Rule];
    // Eine Frostnacht trifft junge Triebe sofort: Die Güte sinkt schon mit der ersten, Stück fehlen ab der zweiten.
    public (int Missing,int Grade) Toll(int frost)=>Rule switch{
        1=>(frost>=2?1:0,frost>=1?-1:0),
        2=>(frost>=3?2:frost>=2?1:0,frost>=1?-1:0),
        3=>(frost>=3?3:frost>=2?2:frost>=1?1:0,frost>=1?-1:0),
        _=>(0,0)
    };
    // Äpfel, die jeder Fruchtansatz des Jahres nach so vielen Nächten mit Blütenfrost verliert.
    public int BlossomLoss(int nights)=>nights<=0?0:Rule switch{1=>1,2=>Math.Min(2,nights),3=>Math.Min(4,2*nights),_=>0};

    internal bool Valid(int day,int next)
    {
        if(Rule is <0 or >3||Begin<0||Begin>day||Nights is <0 or >Count||Last<0||Last>day||
           Level is <0 or >3||(Last==0)!=(Level==0)||(Last==0?Cold!=0:Cold is <Floor or >=0)||
           Low<Floor||Low>0||(Nights==0)!=(Low==0)||Peak is <0 or >3||(Nights==0)!=(Peak==0)||Nights>0&&Peak<Level||
           Bitten is <0 or >DryLedger.Counter||Lost is <0 or >DryLedger.Counter||Apples is <0 or >DryLedger.Counter||
           Shortage is <0 or >DryLedger.MaxShortage||Most is <0 or >DryLedger.MaxShortage||!Euro.Valid(Paid)||
           Covered is not {Count:<=Beds}||Begin==0&&Covered.Count>0||Past is not {Count:<=Records})return false;
        int previous=0;
        foreach(int id in Covered){
            if(id<=previous||id>=next)return false;
            previous=id;
        }
        int last=day+1;
        foreach(var e in Past){
            if(e==null||!e.Valid(day)||e.Start>=last)return false;
            last=e.Start;
        }
        return Begin==0||Past.Count==0||Past[0].Start<Begin;
    }
}

// Angebot für Vlies. Sites nennt die Beete in der Reihenfolge, in der es gelegt würde.
public sealed record FleeceOffer(int Beds,decimal Cost,int Room,IReadOnlyList<int> Sites,string Reason)
{
    public bool Ok=>Reason=="";
    internal int Day {get;init;}
    internal int Revision {get;init;}
    internal decimal Cash {get;init;}
    // Dasselbe Angebot am selben Stand des Hofes. Die Liste zählt nach Inhalt, nicht nach Objekt.
    public bool Equals(FleeceOffer? o)=>o is not null&&Beds==o.Beds&&Cost==o.Cost&&Room==o.Room&&Reason==o.Reason&&
        Day==o.Day&&Revision==o.Revision&&Cash==o.Cash&&Sites.SequenceEqual(o.Sites);
    public override int GetHashCode()=>HashCode.Combine(Beds,Cost,Room,Reason,Day,Revision,Cash,Sites.Count);
}

public sealed partial class Valley
{
    public static string FrostStageName(int stage)=>stage switch{1=>"Frostnacht",2=>"Spätfrost",3=>"Strenger Spätfrost",_=>"Frostfrei"};
    public int FrostRule=>S.Frost?.Rule??FrostLedger.DefaultRule;
    public int FrostStage=>S.Frost?.StageOn(F.Day)??0;
    public int FrostNights=>S.Frost?.Nights??0;
    public int FrostLow=>S.Frost?.Low??0;
    public IReadOnlyList<FrostEpisode> FrostHistory=>S.Frost?.Past??(IReadOnlyList<FrostEpisode>)Array.Empty<FrostEpisode>();
    public decimal FleecePaid=>S.Frost?.Paid??0;
    public bool Fleeced(int site)=>S.Frost?.Covered.BinarySearch(site)>=0;
    int FrostGap=>S.Frost?.Gap??0;
    // Der erste Frühling eines Hofes ist Schonzeit: Das Spiel beginnt am ersten Frühlingstag mit den häufigsten
    // Frostnächten, und die erste Saat soll den ersten Verkauf erreichen. Frostnächte werden nur gezählt.
    public bool FrostGrace=>F.Year==1;
    bool FrostCounts=>FrostRule>0&&!FrostGrace;

    // Die Nacht nach einem Tag: Klarer Himmel strahlt die meiste Wärme ab, Wolken, Regen und Dunst halten sie.
    public static int NightLow(float day,string weather)=>(int)Math.Floor(day-weather switch{"sun"=>9f,"cloud"=>5f,_=>3f});
    // Grenze der Kultur für die Nacht: Abgehärtete Kulturen erfrieren erst ab Severe, übliche ab Common,
    // wärmeliebende schon in der ersten Frostnacht. Eine Nacht unter der Grenze erfriert die Kultur.
    public static int FrostLimit(PlantRange range)=>range.Low<0?FrostLedger.Severe+1:range.Low>0?FrostLedger.Tender:FrostLedger.Common+1;
    public static int FrostLimit(string crop)=>Atlas.Profiles.TryGetValue(crop,out var p)?FrostLimit(PlantRange.For(p)):FrostLedger.Common+1;
    // Die heutige Nacht am Hof. Der Tag ist bekannt, die Warnung deshalb genau. Außerhalb des Frühlings 0.
    public (int Low,int Stage) FrostTonight
    {
        get{
            if(F.Season!=0)return (0,0);
            int low=Math.Max(FrostLedger.Floor,NightLow(ClimateAt(Home).Temperature,F.Weather));
            return (low,FrostLedger.StageOf(low));
        }
    }
    // Die Nacht an einem Ort folgt der Nacht am Hof. Ein deutlich kühlerer oder wärmerer Platz verschiebt sie um
    // ein Drittel des Unterschieds im Tagesklima, höchstens zwei Grad nach unten und eines nach oben. So gilt die
    // Warnung des Talboten auch am Beet, nur Senken, Schatten und nasser Boden machen es dort kälter.
    int SiteNight(float site)
    {
        float home=ClimateAt(Home).Temperature;
        return NightLow(home,F.Weather)+Math.Clamp((int)((site-home)/3f),-2,1);
    }
    // Die heutige Nacht an einem Beet, mit Vlies um Cover Grad wärmer.
    public int BedNight(Tile t)=>By(t.Id) is {} site?SiteNight(ClimateAt(site).Temperature)+(Fleeced(t.Id)?FrostLedger.Cover:0):0;
    // Fällt die heutige Nacht an diesem Beet unter die Grenze seiner Kultur?
    public bool FrostThreat(Tile t)=>FrostCounts&&F.Season==0&&t.Crop!=""&&!t.Ready&&Outdoors(t)&&
        FrostTonight.Stage>0&&BedNight(t)<FrostLimit(t.Crop);
    // Bewahrt Vlies dieses Beet heute Nacht vor dem Erfrieren? Strenger Spätfrost dringt bei Wärmeliebendem durch.
    public bool FleeceSaves(Tile t)=>FrostThreat(t)&&!Fleeced(t.Id)&&BedNight(t)+FrostLedger.Cover>=FrostLimit(t.Crop);
    public bool FrostAftermath=>S.Frost is {} f&&f.Gap>0&&f.StageOn(F.Day)==0&&FrostTonight.Stage==0;

    // Wie bei den anderen Wetterregeln: Eine laufende Zusage muss nach dem Laden denselben Preis ergeben.
    bool FrostRuleBound=>Selling&&(S.Frost is {Shortage:>0}||S.Dry is {} trust&&trust.Trust.Any(t=>t!=0));
    public Result SetFrostRule(int level)
    {
        if(level is <0 or >3)return No("Unbekannte Regelstufe.");
        if(level==FrostRule)return Yes("Spätfrost · "+DryRuleNames[level]);
        if(FrostRuleBound)return No(RuleBound);
        var f=S.Frost??=new();
        f.Rule=level;
        if(level>0)f.Shortage=Math.Min(f.Shortage,f.Limit);
        Revision++;
        return Yes("Spätfrost · "+DryRuleNames[level]+(level==0?" · ohne Folgen für Hof und Markt":""));
    }

    // Ein Freilandbeet erfriert in einer Frostnacht, wenn seine eigene Nacht unter die Grenze der Kultur fällt.
    // Reife Ernte und Beete unter Glas bleiben unberührt, Vlies hält die Nacht um Cover Grad wärmer.
    public bool FrostBite(Tile t,LocalClimate site,PlantRange range)=>S.Frost is {Rule:>0} f&&f.Last==F.Day&&!FrostGrace&&
        t.Crop!=""&&!t.Ready&&Outdoors(t)&&SiteNight(site.Temperature)+(Fleeced(t.Id)?FrostLedger.Cover:0)<FrostLimit(range);

    // Wie bei Trockenheit und Nässe zählt eine widerstandsfähige Hofsorte weniger Nächte.
    public (int Missing,int Grade) FrostToll(Tile t)=>History(t) is {Frost:>0} r&&S.Frost is {Rule:>0} f?f.Toll(StressNights(t,r.Frost)):(0,0);
    // Erfrorene Stück, soweit sie über Trockenstress und Fäulnis derselben Ernte hinausgehen.
    public int FrostLoss(Tile t)=>TollLoss(t,Math.Max(DryToll(t).Missing,WetToll(t).Missing),FrostToll(t).Missing);
    // Äpfel, die der nächste Fruchtansatz dieses Baums nach Blütenfrost verliert.
    public int BlossomLoss(FruitTree t)=>S.Frost is {Rule:>0} f&&t.Frost>0?f.BlossomLoss(t.Frost):0;

    // Frostempfindliche Ware fehlt im Tal zuerst. Verarbeitete Ware folgt ihrer Zutat zur Hälfte.
    static int FrostSensitivity(string good)
    {
        if(Atlas.Profiles.TryGetValue(good,out var plant)){
            var range=PlantRange.For(plant);
            return range.Low>0?150:range.Low<0?50:100;
        }
        return Content.Recipe(good)&&Content.Goods.TryGetValue(good,out var jar)?FrostSensitivity(jar.Input)/2:0;
    }

    void StartSpring(FrostLedger f)
    {
        f.Begin=F.Day;
        f.Nights=f.Low=f.Peak=f.Bitten=f.Lost=f.Apples=f.Most=0;
        f.Covered.Clear();
        foreach(var tree in S.Trees)tree.Frost=0;
    }
    // Am ersten Morgen nach dem Frühling. Vlies wird abgenommen, ein Frühling mit Spätfrost kommt in den Verlauf.
    void CloseSpring(FrostLedger f,Report report)
    {
        int start=f.Begin;
        if(f.Peak>=2){
            f.Past.Insert(0,new(start,f.Nights,f.Peak,f.Low,f.Bitten,f.Most,
                Average(F.Reports.Where(r=>r.Day<start).TakeLast(7)),
                Average(F.Reports.Where(r=>r.Day>=start).Append(report))));
            if(f.Past.Count>FrostLedger.Records)f.Past.RemoveAt(FrostLedger.Records);
        }
        if(f.Covered.Count>0)report.Log.Events.Add($"Der Frühling ist vorbei. Das Vlies von {(f.Covered.Count==1?"1 Beet":$"{f.Covered.Count} Beeten")} ist abgenommen.");
        f.Begin=0;
        f.Covered.Clear();
    }

    // Vor den Beeten: die Nacht nach dem heutigen Tag im Freiland am Hof. Liest nur das Klima des Tages.
    void FrostEvening()
    {
        var f=S.Frost??=new();
        if(F.Season!=0)return;
        if(f.Begin==0)StartSpring(f);
        var (low,stage)=FrostTonight;
        if(stage==0)return;
        f.Nights=Math.Min(FrostLedger.Count,f.Nights+1);
        f.Last=F.Day;f.Level=stage;f.Cold=low;
        f.Low=Math.Min(f.Low,low);f.Peak=Math.Max(f.Peak,stage);
        int blossoms=0;
        if(f.Rule>0&&!FrostGrace&&stage>=2)
            foreach(var tree in S.Trees.Where(x=>x.Days>=FrostLedger.Bloom)){
                tree.Frost=Math.Min(FrostLedger.Blossom,tree.Frost+1);
                blossoms++;
            }
        F.Log.Events.Add((f.Rule==0?$"{FrostStageName(stage)} · {low} °C in der Nacht am Hof.":FrostGrace?
            $"{FrostStageName(stage)} · {low} °C am Hof. Im ersten Frühling des Hofes erfriert noch nichts.":stage switch{
            1=>$"Frostnacht · {low} °C am Hof. Im Freiland sind wärmeliebende Kulturen gefährdet.",
            2=>$"Spätfrost · {low} °C am Hof. Im Freiland sind auch übliche Kulturen und Blüten gefährdet.",
            _=>$"Strenger Spätfrost · {low} °C am Hof. Im Freiland sind auch abgehärtete Kulturen gefährdet."})+
            (blossoms>0?$" Blüten an {(blossoms==1?"1 Apfelbaum":$"{blossoms} Apfelbäumen")} erfroren.":""));
    }

    // Einmal je Tagesabschluss, nach Trockenheit und Nässe und vor dem Vertrauen der Haushalte.
    void FrostDawn(Report report)
    {
        var f=S.Frost??=new();
        if(F.Season!=0&&f.Begin>0)CloseSpring(f,report);
        if(F.Season==0&&f.Begin==0)StartSpring(f);
        // Nach einer Nacht ab Spätfrost fehlt auf den anderen Höfen junge Ware. Die Lücke klingt langsam ab.
        bool bitten=f.Last==F.Day-1&&f.Level>=2&&!FrostGrace;
        f.Shortage=f.Rule>0&&bitten?Math.Min(Math.Max(f.Limit,f.Shortage),f.Shortage+3*f.Rule*f.Level):Math.Max(0,f.Shortage-FrostLedger.Fade);
        if(f.Shortage>f.Limit)f.Shortage=Math.Max(f.Limit,f.Shortage-FrostLedger.Fade);
        if(f.Begin>0)f.Most=Math.Max(f.Most,f.Shortage);
        f.Covered.RemoveAll(id=>By(id)?.Kind!="bed");
    }

    // Für „Heute am Hof“: Freilandbeete, die heute Nacht erfrieren und die Vlies davor bewahrt, das gefährdetste zuerst.
    // Liest nur den Spielstand wie jede Auskunft zum nächsten Schritt. Hält auch Vlies die Nacht nicht ab oder reicht
    // die Kasse nicht für alle diese Beete, bleibt es bei der Warnung in Hofpost und Talbote, und die Zeile nennt die
    // nächste Arbeit. So steht dort nie ein Schritt, der sich nicht ausführen lässt.
    public StartStep? FrostStep()
    {
        var open=F.Tiles.Where(FleeceSaves).OrderByDescending(t=>FrostLimit(t.Crop)).ThenBy(t=>t.Id).ToList();
        if(open.Count==0||FleeceOffer(open.Count) is not {Ok:true} offer)return null;
        var (low,stage)=FrostTonight;
        return new(StartStage.Frost,"chain",open.Count==1?$"{Content.Goods[open[0].Crop].Name} erfriert heute Nacht":$"{open.Count} Beete erfrieren heute Nacht",
            $"{FrostStageName(stage)} mit {low} °C am Hof. Vlies hält die Nacht am Beet {FrostLedger.Cover} Grad wärmer und kostet "+
            $"{Euro.Show(offer.Cost)}. Öffne die Wirkungskette und lege es über {(open.Count==1?"das Beet":"die Beete")}.",open[0].Id,"",open.Count);
    }
    // Freilandbeete ohne Vlies, das gefährdetste zuerst: Beete, die Vlies heute Nacht vor dem Erfrieren bewahrt, dann
    // wärmeliebend vor üblich vor abgehärtet, bepflanzt vor leer. So deckt das Angebot aus „Heute am Hof“ genau diese ab.
    List<Tile> FleeceCandidates()=>F.Tiles.Where(t=>Outdoors(t)&&!Fleeced(t.Id))
        .OrderBy(t=>FleeceSaves(t)?0:1).ThenBy(t=>t.Crop==""||t.Ready?1:0).ThenByDescending(t=>t.Crop==""?int.MinValue:FrostLimit(t.Crop)).ThenBy(t=>t.Id).ToList();
    // Vorschau und Buchung rechnen mit derselben Funktion.
    public FleeceOffer FleeceOffer(int beds)
    {
        bool open=FrostRule>0&&F.Season==0&&!FrostGrace;
        var candidates=open?FleeceCandidates():[];
        int room=candidates.Count;
        decimal cost=Euro.Round(Math.Clamp(beds,0,FrostLedger.Beds)*FrostLedger.Fee);
        string reason=FrostRule==0?"Die Regel „Spätfrost“ ist aus. Vlies hätte keine Wirkung.":
            F.Season!=0?"Vlies liegt nur im Frühling. Außerhalb des Frühlings droht kein Spätfrost.":
            FrostGrace?"Im ersten Frühling des Hofes erfriert noch nichts. Vlies lohnt sich ab dem nächsten Frühling.":
            room==0?(F.Tiles.Any(Outdoors)?"Alle Freilandbeete liegen bereits unter Vlies.":"Lege zuerst ein Beet im Freiland an."):
            beds<1?"Mindestens ein Beet wählen.":
            beds>room?$"Ohne Vlies {(room==1?"ist nur noch 1 Beet":$"sind nur noch {room} Beete")}.":
            F.Money<cost?$"Für das Vlies fehlen {Euro.Show(cost-F.Money)}.":
            !WaterBudget(cost)?"Der heutige Buchungsrahmen ist ausgeschöpft.":"";
        return new(beds,cost,room,candidates.Take(Math.Clamp(beds,0,room)).Select(t=>t.Id).ToList(),reason){Day=F.Day,Revision=Revision,Cash=F.Money};
    }
    public Result LayFleece(int beds)=>ConfirmFleece(FleeceOffer(beds));

    // Gebucht wird nur das Angebot, das die Spielerin geprüft hat. Ein zweiter Klick oder ein inzwischen
    // geänderter Hof führt zurück zur Auswahl.
    public Result ConfirmFleece(FleeceOffer quote)
    {
        if(quote==null)return No("Wähle die Beete erneut.");
        var offer=FleeceOffer(quote.Beds);
        if(offer!=quote)return No("Die Beete oder die Kasse haben sich geändert. Prüfe das Angebot erneut.");
        if(!offer.Ok)return No(offer.Reason);
        var f=S.Frost??=new();
        if(f.Begin==0)StartSpring(f);
        Pay("Vlies",offer.Cost);
        f.Covered.AddRange(offer.Sites);
        f.Covered.Sort();
        f.Paid=Math.Min(1_000_000_000m,f.Paid+offer.Cost);
        Revision++;
        return Yes($"Vlies über {(offer.Beds==1?"1 Beet":$"{offer.Beds} Beete")} gelegt   ·   −{Euro.Show(offer.Cost)}");
    }

    // Kurzfassung für Talbote, Hofpost und lokale Assistenz. Leer, solange nichts auffällt. Im ersten Frühling
    // des Hofes bleibt sie leer: Die Frostnächte stehen dann nur im Tagesbuch und im Kettenfenster.
    public string FrostHeadline()
    {
        if(S.Frost is not {} f||FrostGrace)return "";
        var (low,tonight)=FrostTonight;
        int stage=f.StageOn(F.Day);
        if(stage==0&&tonight==0&&!FrostAftermath)return "";
        string head=tonight>0?$"{FrostStageName(tonight)} erwartet · heute Nacht bis {low} °C":
            stage>0?$"{FrostStageName(stage)} · {f.Cold} °C in der Nacht nach Tag {f.Last}":"Nach dem Spätfrost";
        if(f.Rule==0)return tonight>0||stage>0?head:"";
        int risk=tonight>0?F.Tiles.Count(FrostThreat):0;
        string beds=risk>0?$" · {(risk==1?"1 Beet":$"{risk} Beete")} gefährdet":"";
        string market=f.Gap>0?$" · frostempfindliche Ware im Tal {100-f.Gap} %":"";
        return head+beds+market;
    }
    // Am Morgen eines Frühlingstags, dessen Nacht Frost bringt. Nur wenn die Regel Folgen hat.
    string? FrostNotice()
    {
        if(!FrostCounts||F.Season!=0)return null;
        var (low,stage)=FrostTonight;
        if(stage==0)return null;
        int risk=F.Tiles.Count(FrostThreat);
        return $"{FrostStageName(stage)} erwartet · heute Nacht bis {low} °C. "+(risk>0?
            $"{(risk==1?"1 Beet fällt":$"{risk} Beete fallen")} unter die Frostgrenze. Vlies hält die Nacht um {FrostLedger.Cover} Grad wärmer.":
            "Deine Beete im Freiland bleiben über ihrer Frostgrenze.");
    }
    public (decimal Before,decimal During,int Count) FrostResult()=>S.Frost is {Begin:>0} f&&f.Nights>0?SpellResult(F.Day-f.Begin+1):(0,0,0);

    // Die zwölf Glieder in der Reihenfolge ihrer Wirkung. Alle Werte stammen aus dem laufenden Spielstand.
    public CausalChain FrostChain()
    {
        var f=S.Frost;
        int rule=FrostRule,stage=FrostStage,gap=FrostGap;
        bool on=rule>0,spring=F.Season==0,grace=FrostGrace,counts=on&&!grace;
        var (low,tonight)=FrostTonight;
        int alert=Math.Max(stage,tonight);
        var open=F.Tiles.Where(Outdoors).ToList();
        var beds=open.Where(t=>t.Crop!="").ToList();
        var growing=beds.Where(t=>!t.Ready).ToList();
        int threat=growing.Count(FrostThreat),covered=open.Count(t=>Fleeced(t.Id));
        int exposed=growing.Count(t=>!Fleeced(t.Id)&&FrostLimit(t.Crop)>FrostLedger.Severe+1);
        int warm=growing.Count(t=>FrostLimit(t.Crop)==FrostLedger.Tender),hardy=growing.Count(t=>FrostLimit(t.Crop)<=FrostLedger.Severe+1);
        var tolls=beds.Select(t=>(Bed:t,Toll:FrostToll(t),Frost:History(t)?.Frost??0)).ToList();
        int bitten=tolls.Count(x=>x.Frost>0),worse=tolls.Count(x=>x.Toll.Grade<0),fewer=beds.Sum(FrostLoss);
        var trees=S.Trees;
        int blooming=trees.Count(t=>t.Days>=FrostLedger.Bloom),frozen=trees.Count(t=>t.Frost>0);
        int blossomLoss=trees.Count==0?0:trees.Max(BlossomLoss);
        var result=FrostResult();
        string off="Regel „Spätfrost“ ist aus. Frostnächte werden gezählt, haben aber keine Folgen.";
        string mercy=grace?" Im ersten Frühling des Hofes werden Frostnächte nur gezählt. Ab dem nächsten Frühling haben sie Folgen.":"";
        List<ChainLink> links=[];

        links.Add(new("weather","Klare Frostnacht",
            !spring?"Spätfrost droht nur im Frühling":tonight>0?$"Heute Nacht bis {low} °C erwartet · {FrostStageName(tonight)}":
                stage>0?$"{FrostStageName(stage)} · {f!.Cold} °C in der Nacht nach Tag {f.Last}":$"Heute Nacht {low} °C erwartet · frostfrei",
            alert,
            $"Die Nacht folgt dem Tag. Unter klarem Himmel fällt sie bis zu 9 Grad unter den Tageswert, unter Wolken 5, bei Regen, Nebel oder Schnee 3. Frost zählt nur im Frühling, wenn die Saat im Boden ist. Unter 0 °C gilt eine Frostnacht, ab {FrostLedger.Common} °C Spätfrost, ab {FrostLedger.Severe} °C strenger Spätfrost."+mercy,
            !spring?"Im nächsten Frühling bringen klare Nächte der ersten Tage am ehesten Frost.":
                F.Forecast=="sun"?"Morgen ist es sonnig. Klare Nächte werden am kältesten.":$"Morgen ist es {Content.Weather[F.Forecast].ToLowerInvariant()}. Wolken und Niederschlag halten die Nacht wärmer.",
            "paper",!spring?"außerhalb":$"{low} °C"));

        links.Add(new("risk","Gefährdete Beete",
            growing.Count==0?"Keine junge Kultur im Freiland":tonight>0&&counts?$"{threat} von {growing.Count} Beeten fallen heute Nacht unter ihre Frostgrenze":
                $"{warm} wärmeliebende, {growing.Count-warm-hardy} übliche und {hardy} abgehärtete Kulturen im Freiland",
            !counts||threat==0?0:threat*2<Math.Max(1,growing.Count)?2:3,
            on?$"Jede Kultur hat eine Frostgrenze. Wärmeliebende wie Tomate, Bohne oder Zucchini erfrieren schon ab {FrostLedger.Tender-1} °C am Beet, übliche wie Möhre, Radieschen oder Mangold ab {FrostLedger.Common} °C, abgehärtete wie Salat, Spinat oder Erbse ab {FrostLedger.Severe} °C. Senken, Schatten und nasser Boden machen die Nacht am Beet bis zu 2 Grad kälter. Unter Glas erfriert nichts."+mercy:off,
            warm>0?"Säe Wärmeliebendes erst, wenn die Nächte frostfrei bleiben, oder lege Vlies darüber.":"Abgehärtete Kulturen überstehen auch kalte Nächte am besten.",
            "frost",threat==1?"1 Beet":$"{threat} Beete"));

        links.Add(new("fleece","Aufwand für Frostschutz",
            (open.Count==0?"Kein Freilandbeet":$"{covered} von {open.Count} Beeten unter Vlies")+$" · {Euro.Show(FrostLedger.Fee)} je Beet"+(FleecePaid>0?$" · bisher {Euro.Show(FleecePaid)}":""),
            !counts||!spring||exposed==0?0:threat>0?3:tonight>0?2:0,
            on?$"Vlies hält die Nacht am Beet um {FrostLedger.Cover} Grad wärmer. Es wird je Frühling einmal bezahlt und am Ende des Frühlings abgenommen. Strenger Spätfrost dringt auch durch Vlies."+mercy:off,
            !spring?"Vlies gibt es wieder im nächsten Frühling.":exposed>0?$"{(exposed==1?"1 gefährdetes Beet liegt":$"{exposed} gefährdete Beete liegen")} noch ohne Vlies. Das Angebot beginnt bei den wärmeliebenden Kulturen.":
                open.Count==0?"Lege zuerst ein Beet im Freiland an.":"Alle gefährdeten Freilandbeete sind geschützt.",
            "frost",exposed==0?"geschützt":exposed==1?"1 Beet offen":$"{exposed} Beete offen"));

        links.Add(new("bitten","Erfrorene Triebe",
            beds.Count==0?"Keine Kultur im Freiland":$"{bitten} von {beds.Count} Beeten mit Frostnächten",
            !on?0:bitten==0?0:bitten*2<Math.Max(1,beds.Count)?2:3,
            on?"Fällt die Nacht am Beet unter die Frostgrenze der Kultur, zählt sie eine Frostnacht. Die Nächte bleiben bis zur Ernte dieser Runde bestehen."+mercy:off,
            "Im Pflanzenverlauf stehen die Frostnächte jeder Kultur. Die nächste Runde beginnt wieder ohne.",
            "frost",bitten==1?"1 Beet":$"{bitten} Beete"));

        links.Add(new("grade","Geringere Erntequalität",
            worse==0?"Keine Güte betroffen":worse==1?"1 Beet eine Güteklasse niedriger":$"{worse} Beete eine Güteklasse niedriger",
            worse==0?0:worse*2<Math.Max(1,beds.Count)?2:3,
            on?"Schon nach der ersten Frostnacht verliert die Ernte dieser Runde eine Güteklasse. Ware geringerer Güte bringt 20 % weniger als Standardware."+
                (LinesDiffer?" Robuste eigene Linien vertragen ein bis zwei Nächte mehr, die empfindlichsten eine weniger.":""):off,
            "Erfrorene Triebe wachsen weiter, die Güte bleibt bis zur Ernte dieser Runde gemindert.",
            "frost",worse==1?"1 Beet":$"{worse} Beete"));

        links.Add(new("yield","Geringere Erntemenge",
            (fewer>0?$"{fewer} Stück weniger erwartet":"Keine Einbuße erwartet")+(f is {Lost:>0}?$" · bisher {f.Lost} Stück erfroren":""),
            !on?0:fewer>0?3:worse>0?1:0,
            on?$"Kulturen mit mehreren Stück je Ernte verlieren ab {(rule==3?"einer Frostnacht":"2 Frostnächten")} einzelne Stück. Ein Stück bleibt immer erhalten. Trockenstress, Fäulnis und Frost treffen dieselbe Ernte nicht doppelt, es gilt die größere Einbuße."+
                (LinesDiffer?" Bei eigenen Linien verschiebt die Widerstandskraft auch diese Schwelle.":""):off,
            "Eine neue Aussaat nach den Frostnächten beginnt ohne Einbuße.",
            "harvest",fewer>0?$"−{fewer} Stück":"ohne Einbuße"));

        links.Add(new("blossom","Erfrorene Apfelblüten",
            trees.Count==0?"Kein Apfelbaum auf dem Hof":frozen==0?$"{blooming} von {trees.Count} Apfelbäumen blühfähig · keine Blüte erfroren":
                $"{frozen} von {trees.Count} Apfelbäumen mit Blütenfrost · bis {blossomLoss} Äpfel weniger je Ansatz"+(f is {Apples:>0}?$" · bisher {f.Apples} Äpfel weniger":""),
            !counts||frozen==0?0:frozen*2<Math.Max(1,trees.Count)?2:3,
            on?$"Ab Spätfrost erfrieren die Blüten blühfähiger Apfelbäume. Jeder Fruchtansatz dieses Jahres trägt dann weniger Äpfel: bei Leicht einen, bei Mittel einen je Nacht bis zwei, bei Stark zwei je Nacht bis vier. Mindestens ein Apfel bleibt."+mercy:off,
            "Gegen Blütenfrost hilft kein Vlies. Ein zweiter Baum in der Nähe bestäubt und bringt zwei Äpfel mehr je Ansatz.",
            "book",frozen==0?"ohne Blütenfrost":frozen==1?"1 Baum":$"{frozen} Bäume"));

        links.Add(new("supply","Sinkendes Marktangebot",
            on?$"Frostempfindliche Ware im Tal {100-gap} % des Üblichen":"Angebot unverändert",
            gap==0?0:gap<10?1:gap<25?2:3,
            on?$"Spätfrost trifft auch die anderen Höfe im Tal. Nach jeder Nacht ab {FrostLedger.Common} °C fehlt dort junge Ware, am meisten Wärmeliebendes. Die Lücke klingt danach täglich um {FrostLedger.Fade} Punkte ab."+mercy:off,
            ScarceDemand?"Jeder Haushalt nimmt zurzeit ein Stück mehr pro Tag ab.":"Wer jetzt gesunde Ware aus Gewächshaus oder Vlies liefern kann, füllt eine Lücke, die andere Höfe hinterlassen.",
            "buyers",$"{100-gap} %"));

        links.Add(PriceLink(on,off,"Der Tagespreis steigt mit der Lücke im Tal. Wärmeliebende Ware wie Tomaten oder Bohnen reagiert am stärksten, abgehärtete wie Salat oder Spinat am schwächsten. Eingekochtes folgt seiner Zutat zur Hälfte.",
            "Der Aufschlag gilt an Markt, Hofstand und Haustür. Er sinkt nach dem Frost täglich. Was jetzt gesund ist, verkauft sich besser als später."));
        links.Add(MoodLink(off));

        var last=FrostHistory.Count>0?FrostHistory[0]:null;
        links.Add(new("profit","Veränderte Rentabilität",
            result.Count==0?(last!=null?$"Letzter Frühling mit Spätfrost · {Euro.Show(last.During,true)} je Tag, davor {Euro.Show(last.Before,true)}":"Noch kein Vergleich"):
                $"{Euro.Show(result.During,true)} je Tag in diesem Frühling · davor {Euro.Show(result.Before,true)}"+(FleecePaid>0?$" · Vlies {Euro.Show(FleecePaid)}":""),
            result.Count==0?0:result.During<result.Before?2:1,
            "Höhere Preise stehen gegen Vlies, geringere Güte, erfrorene Stück und weniger Äpfel. Verglichen wird das durchschnittliche Tagesergebnis des Frühlings mit der Woche davor.",
            "Unter Einnahmen und Ausgaben findest du die Buchung „Vlies“ neben den Verkaufserlösen.",
            "history",result.Count>0?Euro.Show(result.During,true):last!=null?Euro.Show(last.During,true):"kein Vergleich"));
        links.Add(RelationsLink(off));

        string state=!on?"Regel aus · Verlauf ohne Folgen":grace&&spring?"Erster Frühling · Frostnächte ohne Folgen":
            tonight>0?$"{FrostStageName(tonight)} erwartet · heute Nacht {low} °C":stage>0?$"{FrostStageName(stage)} · {f!.Cold} °C":
            FrostAftermath?"Erholung nach dem Spätfrost":spring?"Frühling · frostfrei":"Kein Spätfrost außerhalb des Frühlings";
        string summary=!on?off:grace?"Im ersten Frühling des Hofes zählt das Spiel Frostnächte nur. Ab dem nächsten Frühling treffen sie junge Kulturen, Apfelblüten und das Angebot im Tal.":
            alert==0&&!FrostAftermath?"Zurzeit droht kein Spätfrost. Die Kette beginnt mit der ersten Frostnacht im Frühling.":FrostHeadline()+".";
        return new("frost","Spätfrost",state,summary,counts?alert:0,links);
    }
}
