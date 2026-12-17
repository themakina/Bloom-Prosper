using System.Text.Json.Serialization;
using Bloom;
using static Bloom.Result;
namespace Tal;

// Wirkungskette Dauerregen. Ein zweites Hauptbuch neben der Trockenheit, ebenfalls nur ganze Zahlen
// und Cent-Beträge. Die Kette liest das Wetter des Hofes und zieht selbst keine Zufallszahl.
// Knappheit und Vertrauen teilt sie mit der Trockenheit: Beide Lücken ergeben das Angebot im Tal.
public sealed record WetEpisode(int Start,int Days,int Peak,int Shortage,int Rot,decimal Before,decimal During)
{
    internal bool Valid(int day)=>Start>=1&&Days>=1&&Start+Days<=day&&Peak is 2 or 3&&
        Shortage is >=0 and <=DryLedger.MaxShortage&&Rot is >=0 and <=DryLedger.Counter&&
        Euro.Valid(Math.Abs(Before))&&Euro.Valid(Math.Abs(During));
}

public sealed class WetLedger
{
    public const int DefaultRule=1,Damp=5,Rain=8,Flood=11,Top=11,Soggy=93,Perishable=5,Records=8,Beds=4096;
    public const decimal Fee=8;
    static readonly int[] Cap=[0,18,30,DryLedger.MaxShortage];

    public int Rule=DefaultRule;
    // Nässe im Boden des Tals, Tage der laufenden nassen Phase und fehlendes Angebot in Prozent.
    public int Soak,Days,Shortage;
    // Verlauf der laufenden oder letzten nassen Phase. Risen ist der Tag, an dem zuletzt eine höhere Stufe begann.
    public int Peak,Most,Rot,Lost,Risen;
    public decimal Paid;
    // Freilandbeete mit Drainage, aufsteigend nach Nummer.
    public List<int> Drained=[];
    public List<WetEpisode> Past=[];

    public static int StageOf(int soak)=>soak<Damp?0:soak<Rain?1:soak<Flood?2:3;
    // Regen hebt die Nässe um Gain, jeder Tag ohne Niederschlag senkt sie um Drying, Schnee um 1. Nach vier
    // Tagen ohne Niederschlag liegt sie deshalb immer unter Damp: Nässe und Trockenheit laufen nie zugleich.
    public const int Gain=3,Drying=2;
    public static int Change(string weather)=>weather switch{"rain"=>Gain,"snow"=>-1,_=>-Drying};
    [JsonIgnore] public int Stage=>StageOf(Soak);
    [JsonIgnore] public int Gap=>Rule==0?0:Shortage;
    [JsonIgnore] public int Limit=>Cap[Rule];
    public (int Missing,int Grade) Toll(int rot)=>Rule switch{
        1=>(rot>=4?1:0,rot>=2?-1:0),
        2=>(rot>=5?2:rot>=3?1:0,rot>=2?-1:0),
        3=>(rot>=6?3:rot>=4?2:rot>=2?1:0,rot>=1?-1:0),
        _=>(0,0)
    };

    internal bool Valid(int day,int next)
    {
        if(Rule is <0 or >3||Soak is <0 or >Top||Days<0||Days>day||(Days==0)!=(Stage==0)||Shortage is <0 or >DryLedger.MaxShortage||
           Peak is <0 or >3||Days>0&&Peak<Stage||Most is <0 or >DryLedger.MaxShortage||Rot is <0 or >DryLedger.Counter||
           Lost is <0 or >DryLedger.Counter||Risen<0||Risen>day||!Euro.Valid(Paid)||
           Drained is not {Count:<=Beds}||Past is not {Count:<=Records})return false;
        int previous=0;
        foreach(int id in Drained){
            if(id<=previous||id>=next)return false;
            previous=id;
        }
        int last=day+1;
        foreach(var e in Past){
            if(e==null||!e.Valid(day)||e.Start+e.Days>last)return false;
            last=e.Start;
        }
        return true;
    }
}

// Angebot für eine Drainage. Sites nennt die Beete in der Reihenfolge, in der sie gelegt würden.
public sealed record DrainageOffer(int Beds,decimal Cost,int Room,IReadOnlyList<int> Sites,string Reason)
{
    public bool Ok=>Reason=="";
    internal int Day {get;init;}
    internal int Revision {get;init;}
    internal decimal Cash {get;init;}
    // Dasselbe Angebot am selben Stand des Hofes. Die Liste zählt nach Inhalt, nicht nach Objekt.
    public bool Equals(DrainageOffer? o)=>o is not null&&Beds==o.Beds&&Cost==o.Cost&&Room==o.Room&&Reason==o.Reason&&
        Day==o.Day&&Revision==o.Revision&&Cash==o.Cash&&Sites.SequenceEqual(o.Sites);
    public override int GetHashCode()=>HashCode.Combine(Beds,Cost,Room,Reason,Day,Revision,Cash,Sites.Count);
}

public sealed partial class Valley
{
    public static string WetStageName(int stage)=>stage switch{1=>"Nasse Tage",2=>"Dauerregen",3=>"Land unter",_=>"Normale Witterung"};
    public int WetRule=>S.Wet?.Rule??WetLedger.DefaultRule;
    public int Soak=>S.Wet?.Soak??0;
    public int WetStage=>WetLedger.StageOf(Soak);
    public int WetDays=>S.Wet?.Days??0;
    public bool WetAftermath=>S.Wet is {} w&&w.Stage==0&&w.Gap>0;
    public IReadOnlyList<WetEpisode> WetHistory=>S.Wet?.Past??(IReadOnlyList<WetEpisode>)Array.Empty<WetEpisode>();
    public decimal DrainagePaid=>S.Wet?.Paid??0;
    public bool Drained(int site)=>S.Wet?.Drained.BinarySearch(site)>=0;
    int DryGap=>S.Dry?.Gap??0;
    int WetGap=>S.Wet?.Gap??0;
    // Vertrauen und Stimmung der Haushalte gelten, sobald eine der Wetterregeln Folgen hat.
    bool ChainRules=>DryRule>0||WetRule>0||FrostRule>0;
    // Die Kette, deren Lage der Talbote zuerst nennt. Bei ruhiger Lage die Trockenheit.
    // Ohne Trockenheit, Nässe und Spätfrost führt ein angesagter oder fallender Gewitterguss, solange die Regel „Dauerregen“ gilt,
    // sonst eine Hitzewelle. So öffnet die Hofpost zur Hitzewelle die Kette Hitze.
    public string LeadingChain=>ChainHeadline() is {Length:>0} head?(head==FrostHeadline()?"frost":head==WetHeadline()?"wet":"drought"):
        StormHeadline()!=""?"downpour":HeatWaveHeadline()!=""?"heat":"drought";
    // Schlagzeile für Talbote und Einstieg: die Lage der drei Ketten, sonst ein Gewitterguss mit Folgen.
    public string StormHeadline()=>ChainHeadline()==""&&WetRule>0?DownpourHeadline():"";
    public CausalChain Chain(string key)=>key switch{"wet"=>WetChain(),"frost"=>FrostChain(),"heat"=>HeatChain(),"downpour"=>DownpourChain(),_=>DroughtChain()};
    // Die Ursache der größten Lücke bestimmt, wie tief ein leer ausgegangener Haushalt das Vertrauen senkt.
    int Grudge=>DryLedger.GrudgeOf(FrostGap>DryGap&&FrostGap>WetGap?FrostRule:DryGap>=WetGap?DryRule:WetRule);

    // Wie bei den Trockenperioden: Eine laufende Zusage muss nach dem Laden denselben Preis ergeben.
    bool WetRuleBound=>Selling&&(S.Wet is {Shortage:>0}||S.Dry is {} trust&&trust.Trust.Any(t=>t!=0));
    public Result SetWetRule(int level)
    {
        if(level is <0 or >3)return No("Unbekannte Regelstufe.");
        if(level==WetRule)return Yes("Dauerregen · "+DryRuleNames[level]);
        if(WetRuleBound)return No(RuleBound);
        var w=S.Wet??=new();
        w.Rule=level;
        // Wie bei der Trockenheit: Die Lücke gilt sofort höchstens bis zur Grenze der neuen Stufe.
        if(level>0)w.Shortage=Math.Min(w.Shortage,w.Limit);
        Revision++;
        return Yes("Dauerregen · "+DryRuleNames[level]+(level==0?" · ohne Folgen für Hof und Markt":""));
    }

    // Alle Wetterregeln in einem Schritt, damit eine Vorgabe der Spielregeln ganz oder gar nicht gilt.
    public Result SetChainRules(int dry,int wet,int frost)
    {
        if(dry is <0 or >3||wet is <0 or >3||frost is <0 or >3)return No("Unbekannte Regelstufe.");
        // Erst prüfen, dann setzen: Während einer Zusage bleibt jede gebundene Regel gesperrt.
        if(dry!=DryRule&&DryRuleBound||wet!=WetRule&&WetRuleBound||frost!=FrostRule&&FrostRuleBound)return No(RuleBound);
        SetDryRule(dry);
        SetWetRule(wet);
        SetFrostRule(frost);
        return Yes($"Trockenperioden · {DryRuleNames[dry]}   ·   Dauerregen · {DryRuleNames[wet]}   ·   Spätfrost · {DryRuleNames[frost]}");
    }

    // Verderbliche Ware fehlt im Tal zuerst. Verarbeitete Ware folgt ihrer Zutat zur Hälfte.
    static int WetSensitivity(string good)
    {
        if(Atlas.Profiles.ContainsKey(good)){
            int keep=ShelfLife(good);
            return keep<=WetLedger.Perishable?150:keep<=9?100:50;
        }
        return Content.Recipe(good)&&Content.Goods.TryGetValue(good,out var jar)?WetSensitivity(jar.Input)/2:0;
    }

    // Wie viele Nässestufen ein Beet verträgt, bevor sich Wasser an den Wurzeln staut. Sand leitet am
    // besten ab, Ton am schlechtesten. Verdichteter Boden, eine Senke und verderbliche Kulturen vertragen
    // je eine Stufe weniger, eine Drainage zwei mehr.
    public int DrainageOf(Tile t)
    {
        if(By(t.Id) is not {} site)return 3;
        var centre=CentreOf(site);
        int stages=ClimateGrid.GroundAt(S.Seed,centre) switch{SoilKind.Sand=>2,SoilKind.Ton=>0,_=>1};
        if(FloraAt(centre).Compaction>74)stages--;
        if(Sunken(site))stages--;
        if(t.Crop!=""&&ShelfLife(t.Crop)<=WetLedger.Perishable)stages--;
        return Math.Min(3,Math.Max(0,stages)+(Drained(t.Id)?2:0));
    }
    // In eine Senke läuft bei Regen das Wasser der Umgebung. Gemessen wird wie in der Feuchtekarte an der Mitte
    // des Beets, nur das Gelände der Erdarbeiten zählt. Ohne Erdarbeiten ist das Tal eben und keine Senke da.
    bool Sunken(Site site)=>S.Terrain!=null&&Climate.Lie(CentreOf(site)).Hollow>ClimateGrid.Sink;
    public bool Sunken(Tile t)=>By(t.Id) is {Kind:"bed"} site&&Sunken(site);
    public string BedSoil(Tile t)=>By(t.Id) is {} site?ClimateGrid.GroundAt(S.Seed,CentreOf(site)) switch{
        SoilKind.Sand=>"Sand",SoilKind.Humus=>"Humus",SoilKind.Ton=>"Ton",_=>"Lehm"}:"";
    // Ab welcher Stufe sich im Beet Wasser staut, in Worten für Pflanzenverlauf und Angebot.
    public static string ToleranceName(int stages)=>stages switch{<=0=>"ab nassen Tagen",1=>"ab Dauerregen",2=>"erst bei Land unter",_=>"gar nicht"};
    // Steht das Beet bei diesem Wasserstand heute im Wasser?
    public bool Waterlogged(Tile t,int water)=>S.Wet is {Rule:>0,Stage:>0} w&&t.Crop!=""&&water>=WetLedger.Soggy&&Outdoors(t)&&w.Stage>DrainageOf(t);
    public bool Waterlogged(Tile t)=>Waterlogged(t,Game.Moisture(t));
    // Eigene Linien zählen die Fäulnisnächte nach ihrer Widerstandskraft wie die Stresstage einer Trockenperiode.
    public (int Missing,int Grade) WetToll(Tile t)=>History(t) is {Rot:>0} r&&S.Wet is {Rule:>0} w?w.Toll(StressNights(t,r.Rot)):(0,0);
    // Stück, die eine Wetterfolge über Dauerschaden und eine vorrangige Folge hinaus kostet. Gerechnet wird
    // mit der Ernteprognose des Anbaukerns, damit Vorschau, Ernte und Zähler dieselbe Mindesternte kennen.
    int TollLoss(Tile t,int before,int toll)
    {
        if(t.Crop==""||toll<=before||History(t) is not {} r)return 0;
        int other=Nature.Damage>0?r.Missing:0,bred=BredYield(t,r);
        return Game.ProjectedYield(t,Math.Max(other,before)-bred)-Game.ProjectedYield(t,Math.Max(other,toll)-bred);
    }
    // Tatsächlich verfaulte Stück, soweit sie über den Trockenstress derselben Ernte hinausgehen.
    public int WetLoss(Tile t)=>TollLoss(t,DryToll(t).Missing,WetToll(t).Missing);

    // Durchschnittliches Tagesergebnis einer Phase von heute zurück und in der Woche davor.
    (decimal Before,decimal During,int Count) SpellResult(int days)
    {
        int start=F.Day-days+1;
        var during=F.Reports.Where(r=>r.Day>=start).ToList();
        return (Average(F.Reports.Where(r=>r.Day<start).TakeLast(7)),Average(during),during.Count);
    }
    public (decimal Before,decimal During,int Count) WetResult()=>WetDays==0?(0,0,0):SpellResult(WetDays);

    // Einmal je Tagesabschluss, nach der Trockenheit und vor dem Vertrauen der Haushalte.
    void WetDawn(Report report)
    {
        var w=S.Wet??=new();
        int before=w.Stage;
        w.Soak=Math.Clamp(w.Soak+WetLedger.Change(F.Weather),0,WetLedger.Top);
        int now=w.Stage;
        var events=report.Log.Events;
        if(now>0){
            if(w.Days==0){w.Peak=0;w.Most=w.Shortage;w.Rot=0;}
            w.Days=Math.Min(w.Days+1,F.Day);
            if(now>w.Peak){
                w.Peak=now;w.Risen=F.Day;
                events.Add(w.Rule==0?$"{WetStageName(now)} · der Boden ist gesättigt.":now switch{
                    1=>"Nasse Tage · Der Boden ist gesättigt. Auf schwerem Boden staut sich das Wasser an den Wurzeln.",
                    2=>"Dauerregen · Auch Lehm und Humus stauen jetzt Wasser. Verderbliche Ware wird im Tal knapper.",
                    _=>"Land unter · Selbst sandiger Boden nimmt nichts mehr auf. Reifes ernten und Drainage prüfen."});
            }
        }else if(w.Days>0){
            int start=F.Day-w.Days;
            if(w.Peak>=2){
                w.Past.Insert(0,new(start,w.Days,w.Peak,w.Most,w.Rot,
                    Average(F.Reports.Where(r=>r.Day<start).TakeLast(7)),
                    Average(F.Reports.Where(r=>r.Day>=start).Append(report))));
                if(w.Past.Count>WetLedger.Records)w.Past.RemoveAt(WetLedger.Records);
            }
            events.Add($"Der Boden ist abgetrocknet. {(w.Peak==1?"Die nassen Tage enden":w.Peak==2?"Der Dauerregen endet":"Das Land ist wieder frei")} nach {w.Days} Tagen."+
                (w.Gap>0?" Das Angebot verderblicher Ware erholt sich erst in den nächsten Tagen.":""));
            w.Days=0;
        }
        w.Shortage=w.Rule>0&&now>=2?Math.Min(Math.Max(w.Limit,w.Shortage),w.Shortage+w.Rule*now):Math.Max(0,w.Shortage-3);
        if(w.Shortage>w.Limit)w.Shortage=Math.Max(w.Limit,w.Shortage-3);
        if(w.Days>0)w.Most=Math.Max(w.Most,w.Shortage);
        w.Drained.RemoveAll(id=>By(id)?.Kind!="bed");
    }

    // Freilandbeete ohne Drainage, das gefährdetste zuerst: schwerer Boden vor leichtem, bepflanzt vor leer.
    List<Tile> DrainCandidates()=>F.Tiles.Where(t=>Outdoors(t)&&!Drained(t.Id))
        .OrderBy(DrainageOf).ThenBy(t=>t.Crop==""?1:0).ThenBy(t=>t.Id).ToList();
    // Vorschau und Buchung rechnen mit derselben Funktion.
    public DrainageOffer DrainOffer(int beds)
    {
        var open=WetRule==0?[]:DrainCandidates();
        int room=open.Count;
        decimal cost=Euro.Round(Math.Clamp(beds,0,WetLedger.Beds)*WetLedger.Fee);
        string reason=WetRule==0?"Die Regel „Dauerregen“ ist aus. Eine Drainage hätte keine Wirkung.":
            room==0?(F.Tiles.Any(Outdoors)?"Alle Freilandbeete haben bereits eine Drainage.":"Lege zuerst ein Beet im Freiland an."):
            beds<1?"Mindestens ein Beet wählen.":
            beds>room?$"Ohne Drainage {(room==1?"ist nur noch 1 Beet":$"sind nur noch {room} Beete")}.":
            F.Money<cost?$"Für die Drainage fehlen {Euro.Show(cost-F.Money)}.":
            !WaterBudget(cost)?"Der heutige Buchungsrahmen ist ausgeschöpft.":"";
        return new(beds,cost,room,open.Take(Math.Clamp(beds,0,room)).Select(t=>t.Id).ToList(),reason){Day=F.Day,Revision=Revision,Cash=F.Money};
    }
    public Result LayDrainage(int beds)=>ConfirmDrainage(DrainOffer(beds));

    // Gebucht wird nur das Angebot, das die Spielerin geprüft hat. Ein zweiter Klick oder ein inzwischen
    // geänderter Hof führt zurück zur Auswahl.
    public Result ConfirmDrainage(DrainageOffer quote)
    {
        if(quote==null)return No("Wähle die Beete erneut.");
        var offer=DrainOffer(quote.Beds);
        if(offer!=quote)return No("Die Beete oder die Kasse haben sich geändert. Prüfe das Angebot erneut.");
        if(!offer.Ok)return No(offer.Reason);
        var w=S.Wet??=new();
        Pay("Drainage",offer.Cost);
        w.Drained.AddRange(offer.Sites);
        w.Drained.Sort();
        w.Paid=Math.Min(1_000_000_000m,w.Paid+offer.Cost);
        Revision++;
        return Yes($"Drainage in {(offer.Beds==1?"1 Beet":$"{offer.Beds} Beeten")} gelegt   ·   −{Euro.Show(offer.Cost)}");
    }

    // Kurzfassung für Talbote, Hofpost und lokale Assistenz. Leer, solange nichts auffällt.
    public string WetHeadline()
    {
        if(S.Wet is not {} w)return "";
        int stage=w.Stage;
        if(stage==0&&!WetAftermath)return "";
        string head=stage>0?$"{WetStageName(stage)} · Tag {w.Days} der Nässe":"Nach dem Dauerregen";
        if(w.Rule==0)return stage>0?head:"";
        int logged=F.Tiles.Count(t=>t.Crop!=""&&Outdoors(t)&&stage>DrainageOf(t));
        string beds=logged>0?$" · {(logged==1?"1 Beet":$"{logged} Beete")} in Staunässe":"";
        string market=w.Gap>0?$" · verderbliche Ware im Tal {100-w.Gap} %":"";
        return head+beds+market;
    }
    // Eine Zeile für Talbote und Einstieg. Eine laufende Trockenperiode, ein laufender Dauerregen oder Spätfrost
    // steht immer vorn. Darunter zählt die größere Lücke im Tal, trockene oder nasse Tage und Frostnächte wiegen
    // wie eine Lücke von 10 %. Eine Regel, die aus ist, zählt nur mit und steht hinten.
    public string ChainHeadline()
    {
        string dry=DryHeadline(),wet=WetHeadline(),frost=FrostHeadline();
        static int Weight(int rule,int stage,int gap)=>rule==0?0:stage>=2?100+stage:stage==1?Math.Max(gap,DryLedger.Scarce):Math.Max(gap,1);
        int a=Weight(DryRule,DryStage,DryGap),b=Weight(WetRule,WetStage,WetGap);
        string pair=dry==""||wet==""?dry+wet:b>a||b==a&&WetStage>0?wet:dry;
        if(frost==""||pair=="")return pair+frost;
        // Spätfrost zählt mit der Stufe der heutigen oder einer der letzten Nächte.
        int alert=Math.Max(FrostStage,FrostTonight.Stage),c=Weight(FrostRule,alert,FrostGap),p=pair==wet?b:a;
        return c>p||c==p&&alert>0?frost:pair;
    }
    // Nur an dem Tag, an dem in der laufenden nassen Phase eine höhere Stufe beginnt.
    string? WetNotice()
    {
        if(S.Wet is not {Rule:>0,Days:>0} w||w.Risen!=F.Day)return null;
        int logged=F.Tiles.Count(t=>t.Crop!=""&&Outdoors(t)&&w.Stage>DrainageOf(t));
        return w.Peak switch{
            1=>"Nasse Tage · Schwerer Boden staut das Wasser. Prüfe, welche Beete auf Ton stehen.",
            2=>logged>0?$"Dauerregen · {(logged==1?"1 Beet steht":$"{logged} Beete stehen")} im Wasser. Ernte Reifes und prüfe die Drainage.":
                "Dauerregen · Deine Beete halten stand. Verderbliche Ware wird im Tal knapper.",
            _=>"Land unter · Auch leichter Boden staut Wasser. Frische Ware ist im Tal gefragt."
        };
    }

    // Die zwölf Glieder in der Reihenfolge ihrer Wirkung. Alle Werte stammen aus dem laufenden Spielstand.
    public CausalChain WetChain()
    {
        var w=S.Wet;
        int rule=WetRule,stage=WetStage,soak=Soak,days=WetDays,gap=WetGap;
        bool on=rule>0;
        var open=F.Tiles.Where(Outdoors).ToList();
        var beds=open.Where(t=>t.Crop!="").ToList();
        int logged=beds.Count(t=>Waterlogged(t)),drained=open.Count(t=>Drained(t.Id));
        // Gefährdet ist ein Beet ohne Drainage, das spätestens bei Dauerregen Wasser staut.
        int exposed=open.Count(t=>!Drained(t.Id)&&DrainageOf(t)<2);
        var tolls=beds.Select(t=>(Bed:t,Toll:WetToll(t),Rot:History(t)?.Rot??0)).ToList();
        int rotten=tolls.Count(x=>x.Rot>0),worse=tolls.Count(x=>x.Toll.Grade<0),fewer=beds.Sum(WetLoss);
        int mildew=Nature.Infestation>0?beds.Count(t=>History(t)?.Infection>=26):0;
        var result=WetResult();
        var offer=DrainOffer(1);
        string off="Regel „Dauerregen“ ist aus. Der Verlauf wird gezählt, hat aber keine Folgen.";
        List<ChainLink> links=[];

        links.Add(new("weather","Anhaltender Regen",
            stage>0?$"{WetStageName(stage)} · Tag {days} · Nässe {soak} von {WetLedger.Top}":soak>0?$"Nässe {soak} von {WetLedger.Top} · noch keine nasse Phase":"Boden abgetrocknet",stage,
            $"Jeder Regentag hebt die Nässe um {WetLedger.Gain} Punkte. Jeder Tag ohne Niederschlag senkt sie um {WetLedger.Drying}, ein Schneetag um 1. Ab {WetLedger.Damp} Punkten gelten nasse Tage, ab {WetLedger.Rain} Dauerregen, ab {WetLedger.Flood} steht das Land unter Wasser.",
            F.Forecast=="rain"?"Für morgen ist wieder Regen angesagt. Ernte Reifes heute und prüfe die Drainage.":
                F.Forecast=="snow"?"Für morgen ist Schnee angesagt. Der Boden trocknet nur langsam ab.":"Für morgen ist kein Regen angesagt. Der Boden trocknet weiter ab.",
            "paper",stage>0?(days==1?"1 Tag":$"{days} Tage"):$"{soak} von {WetLedger.Top}"));

        links.Add(new("ground","Gesättigter Boden",
            (F.Weather=="rain"?"Regen versorgt heute das Freiland":$"Oberboden zu {S.Water.OpenGround} % gesättigt")+$" · Grundwasser {Groundwater} %",
            on&&stage>0?1:0,
            "Regen sättigt den Oberboden, füllt die Regentonne und hebt das Grundwasser. Er beendet jede Trockenheit. Erst wenn der Boden nichts mehr aufnimmt, wird Wasser zur Last.",
            Pump==null?"Eine Regenstation sammelt an Regentagen 24 l und überbrückt die nächsten trockenen Tage.":
                $"In der Regentonne stehen {Measures.Show(S.Water.Reserve,Unit.Litre)}. Die Automatik gießt bei Regen nur unter Glas.",
            Pump==null?"build_pump":"station",$"{S.Water.OpenGround} %"));

        links.Add(new("roots","Staunässe an den Wurzeln",
            beds.Count==0?"Keine Kultur im Freiland":$"{logged} von {beds.Count} Beeten stehen jetzt im Wasser",
            !on?0:logged==0?0:logged*2<Math.Max(1,beds.Count)?2:3,
            on?"Ton staut Wasser schon an nassen Tagen, Lehm und Humus bei Dauerregen, Sand erst, wenn das Land unter Wasser steht. Verdichteter Boden, eine Senke und verderbliche Kulturen wie Salat, Erdbeere oder Tomate vertragen je eine Stufe weniger.":off,
            "Bodenart und Senke eines Beets stehen im Pflanzenverlauf. Betritt nasse Beete möglichst nicht, denn Tritte verdichten den Boden.",
            "soggy",logged==1?"1 Beet":$"{logged} Beete"));

        links.Add(new("drain","Aufwand für Entwässerung",
            (open.Count==0?"Kein Freilandbeet":$"{drained} von {open.Count} Beeten mit Drainage")+$" · {Euro.Show(WetLedger.Fee)} je Beet"+(DrainagePaid>0?$" · bisher {Euro.Show(DrainagePaid)}":""),
            !on||exposed==0?0:logged>0?3:stage>0?2:0,
            on?"Eine Drainage leitet stehendes Wasser ab. Ein Beet mit Drainage verträgt zwei Nässestufen mehr. Sie wird einmal bezahlt und bleibt, solange das Beet besteht.":off,
            exposed>0?$"{(exposed==1?"1 gefährdetes Beet hat":$"{exposed} gefährdete Beete haben")} noch keine Drainage. Das Angebot beginnt beim schwersten Boden.":
                open.Count==0?"Lege zuerst ein Beet im Freiland an.":"Alle gefährdeten Freilandbeete sind geschützt.",
            "soggy",exposed==0?"geschützt":exposed==1?"1 Beet offen":$"{exposed} Beete offen"));

        links.Add(new("rot","Fäulnis und Pilzdruck",
            beds.Count==0?"Keine Kultur im Freiland":$"{rotten} von {beds.Count} Beeten mit Fäulnisnächten"+(mildew>0?$" · {mildew} mit Blattbefall":""),
            !on?0:rotten==0?0:rotten*2<Math.Max(1,beds.Count)?2:3,
            on?"Steht ein Freilandbeet über Nacht im Wasser, zählt die Kultur eine Fäulnisnacht. Die Nächte bleiben bis zur Ernte dieser Runde bestehen."+
                (Nature.Infestation>0?" Mit der Regel „Schädlinge & Pilze“ fördert die feuchte Luft zusätzlich Blattbefall.":""):off,
            logged>0?"Ernte reife Beete noch heute. Jede weitere Nacht im Wasser zählt.":"Zurzeit steht kein Beet im Wasser.",
            "harvest",rotten==1?"1 Beet":$"{rotten} Beete"));

        links.Add(new("grade","Geringere Erntequalität",
            worse==0?"Keine Güte betroffen":worse==1?"1 Beet eine Güteklasse niedriger":$"{worse} Beete eine Güteklasse niedriger",
            worse==0?0:worse*2<Math.Max(1,beds.Count)?2:3,
            on?$"Ab {(rule==3?"einer Fäulnisnacht":"2 Fäulnisnächten")} verliert die Ernte dieser Runde eine Güteklasse. Ware geringerer Güte bringt 20 % weniger als Standardware."+
                (LinesDiffer?" Robuste eigene Linien vertragen ein bis zwei Nächte mehr, die empfindlichsten eine weniger.":""):off,
            "Im Pflanzenverlauf siehst du die Fäulnisnächte jeder Kultur. Die nächste Runde beginnt wieder ohne.",
            "soggy",worse==1?"1 Beet":$"{worse} Beete"));

        links.Add(new("yield","Geringere Erntemenge",
            (fewer>0?$"{fewer} Stück weniger erwartet":"Keine Einbuße erwartet")+(w is {Lost:>0}?$" · bisher {w.Lost} Stück verfault":""),
            !on?0:fewer>0?3:worse>0?1:0,
            on?$"Kulturen mit mehreren Stück je Ernte verlieren ab {(rule==1?4:rule==2?3:2)} Fäulnisnächten einzelne Stück. Ein Stück bleibt immer erhalten. Trockenstress und Fäulnis treffen dieselbe Ernte nicht doppelt, es gilt die größere Einbuße."+
                (LinesDiffer?" Bei eigenen Linien verschiebt die Widerstandskraft auch diese Schwelle.":""):off,
            "Reife Kulturen faulen weiter, solange sie im Wasser stehen. Ernte sie zuerst.",
            "harvest",fewer>0?$"−{fewer} Stück":"ohne Einbuße"));

        links.Add(new("supply","Sinkendes Marktangebot",
            on?$"Verderbliche Ware im Tal {100-gap} % des Üblichen":"Angebot unverändert",
            gap==0?0:gap<10?1:gap<25?2:3,
            on?"Bei Dauerregen verfault auch auf den anderen Höfen ein Teil der Ernte. Das Angebot sinkt täglich und erholt sich nach der Nässe nur langsam.":off,
            ScarceDemand?"Jeder Haushalt nimmt zurzeit ein Stück mehr pro Tag ab.":"Wer jetzt trockene, gesunde Ware liefern kann, füllt eine Lücke, die andere Höfe hinterlassen.",
            "buyers",$"{100-gap} %"));

        links.Add(PriceLink(on,off,"Der Tagespreis steigt mit der Lücke im Tal. Verderbliche Ware wie Salat, Erdbeeren oder Tomaten reagiert am stärksten, lagerfähige am schwächsten. Eingekochtes folgt seiner Zutat zur Hälfte.",
            "Der Aufschlag gilt an Markt, Hofstand und Haustür. Er sinkt nach der Nässe täglich. Was jetzt reif und gesund ist, verkauft sich besser als später."));
        links.Add(MoodLink(off));

        var last=WetHistory.Count>0?WetHistory[0]:null;
        links.Add(new("profit","Veränderte Rentabilität",
            result.Count==0?(last!=null?$"Letzte nasse Phase · {Euro.Show(last.During,true)} je Tag, davor {Euro.Show(last.Before,true)}":"Noch kein Vergleich"):
                $"{Euro.Show(result.During,true)} je Tag seit Beginn · davor {Euro.Show(result.Before,true)}"+(DrainagePaid>0?$" · Drainage {Euro.Show(DrainagePaid)}":""),
            result.Count==0?0:result.During<result.Before?2:1,
            "Höhere Preise stehen gegen Drainage, geringere Güte und verfaulte Stück. Verglichen wird das durchschnittliche Tagesergebnis der nassen Phase mit der Woche davor.",
            "Unter Einnahmen und Ausgaben findest du die Buchung „Drainage“ neben den Verkaufserlösen.",
            "history",result.Count>0?Euro.Show(result.During,true):last!=null?Euro.Show(last.During,true):"kein Vergleich"));
        links.Add(RelationsLink(off));

        string state=!on?"Regel aus · Verlauf ohne Folgen":stage>0?$"{WetStageName(stage)} · Tag {days}":WetAftermath?"Erholung nach dem Dauerregen":"Normale Witterung";
        string summary=!on?off:stage==0&&!WetAftermath?
            "Zurzeit wirkt keine Nässe. Die Kette beginnt nach zwei Regentagen in Folge.":
            WetHeadline()+".";
        return new("wet","Dauerregen",state,summary,on?stage:0,links);
    }
}
