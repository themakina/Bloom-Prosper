using System.Text.Json.Serialization;
using Bloom;
using static Bloom.Result;
namespace Tal;

// Wirkungskette Trockenheit. Ein Hauptbuch für das ganze Tal, nur ganze Zahlen und Cent-Beträge.
// Die Kette liest das Wetter des Hofes und zieht selbst keine Zufallszahl. Stufe 0 behält die
// ursprüngliche Wirtschaft: Der Verlauf wird weiter gezählt, hat aber keine Folgen.
public sealed record DryEpisode(int Start,int Days,int Peak,int Low,int Shortage,decimal Water,int Thirst,
    decimal Before,decimal During)
{
    internal bool Valid(int day)=>Start>=1&&Days>=DryLedger.Drought&&Start+Days<=day&&Peak is 2 or 3&&
        Low is >=DryLedger.Floor and <=100&&Shortage is >=0 and <=DryLedger.MaxShortage&&Euro.Valid(Water)&&
        Thirst is >=0 and <=DryLedger.Counter&&Euro.Valid(Math.Abs(Before))&&Euro.Valid(Math.Abs(During));
}

public sealed class DryLedger
{
    public const int DefaultRule=1,Spell=4,Drought=7,Severe=12,Floor=20,MaxShortage=45,Tight=5,Scarce=10,
        TrustLimit=10,Quota=Irrigation.Quota,Counter=1_000_000,Records=8;
    static readonly int[] WellLoss=[0,2,3,4],Evaporation=[0,2,3,4],Cap=[0,18,30,MaxShortage],Resentment=[TrustLimit,TrustLimit,-5,-TrustLimit];
    static readonly decimal[] Rates=[.30m,.30m,.45m,.60m];

    public int Rule=DefaultRule;
    // The supply was credited once at dawn. Changing difficulty cannot
    // recreate the missing litres or erase what has already been paid for.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public int? SupplyRule;
    int MorningRule=>SupplyRule??Rule;
    // Tage ohne Niederschlag, Grundwasserstand und fehlendes Angebot im Tal in Prozent.
    public int Days,Table=100,Shortage;
    // Verlauf der laufenden oder letzten Trockenzeit.
    public int Peak,Low=100,Top,Thirst,Lost,Bought;
    public decimal Paid;
    // Haushalte 2 bis 5: Vertrauen sowie Stück und Güte seit dem letzten Morgen.
    public int[] Trust=[0,0,0,0],Served=[0,0,0,0],Graded=[0,0,0,0];
    public List<DryEpisode> Past=[];

    public static int StageOf(int days)=>days<Spell?0:days<Drought?1:days<Severe?2:3;
    [JsonIgnore] public int Stage=>StageOf(Days);
    // Anteil der üblichen Tagesmenge, den der Brunnen am Morgen nachliefert.
    [JsonIgnore] public int Yield=>MorningRule==0?100:Math.Max(30,100-(100-Table)*WellLoss[MorningRule]/4);
    [JsonIgnore] public int Well=>Quota*Yield/100;
    [JsonIgnore] public int Gap=>Rule==0?0:Shortage;
    [JsonIgnore] public int Limit=>Cap[Rule];
    // Tiefster Stand, auf den ein leer ausgegangener Haushalt das Vertrauen senkt.
    public static int GrudgeOf(int rule)=>Resentment[rule];
    [JsonIgnore] public decimal Rate=>Rates[Stage];
    public int ExtraEvaporation(int root)=>Rule==0?0:root<=1?Stage*Evaporation[Rule]:(Stage*Evaporation[Rule]+1)/2;
    public (int Missing,int Grade) Toll(int thirst)=>Rule switch{
        1=>(thirst>=5?1:0,thirst>=3?-1:0),
        2=>(thirst>=6?2:thirst>=3?1:0,thirst>=2?-1:0),
        3=>(thirst>=6?3:thirst>=4?2:thirst>=2?1:0,thirst>=1?-1:0),
        _=>(0,0)
    };

    internal bool Valid(int day)
    {
        if(Rule is <0 or >3||SupplyRule is <0 or >3||Days<0||Days>day||Table is <Floor or >100||Shortage is <0 or >MaxShortage||
           Peak is <0 or >3||Low is <Floor or >100||Top is <0 or >MaxShortage||
           Thirst is <0 or >Counter||Lost is <0 or >Counter||Bought<0||Bought>Quota-Well||!Euro.Valid(Paid)||
           Trust is not {Length:4}||Served is not {Length:4}||Graded is not {Length:4}||
           Past is not {Count:<=Records})return false;
        for(int i=0;i<4;i++)
            if(Trust[i] is < -TrustLimit or >TrustLimit||Served[i] is <0 or >Counter||Math.Abs((long)Graded[i])>Served[i])return false;
        int last=day+1;
        foreach(var e in Past){
            if(e==null||!e.Valid(day)||e.Start+e.Days>last)return false;
            last=e.Start;
        }
        return true;
    }
}

public sealed record WaterDelivery(int Litres,decimal Rate,decimal Cost,int Room,string Reason)
{
    public bool Ok=>Reason=="";
    internal int Day {get;init;}
    internal int Revision {get;init;}
    internal decimal Well {get;init;}
    internal decimal Cash {get;init;}
}

// Ein Glied der Kette mit dem aktuellen Wert aus der laufenden Simulation. Level 0 ist unauffällig,
// 3 ist kritisch. Action nennt das Ziel, an dem die Spielerin selbst eingreifen kann. Figure ist
// die Kurzfassung des Wertes für Übersichten.
public sealed record ChainLink(string Key,string Title,string Value,int Level,string Cause,string Advice,string Action="",string Figure="");
public sealed record CausalChain(string Key,string Title,string State,string Summary,int Stage,IReadOnlyList<ChainLink> Links);

public sealed partial class Valley
{
    public static readonly string[] DryRuleNames=["Aus","Leicht","Mittel","Stark"];
    public static string DryStageName(int stage)=>stage switch{1=>"Trockene Tage",2=>"Trockenperiode",3=>"Dürre",_=>"Normale Witterung"};
    public int DryRule=>S.Dry?.Rule??DryLedger.DefaultRule;
    public int DryDays=>S.Dry?.Days??0;
    public int DryStage=>DryLedger.StageOf(DryDays);
    public int Groundwater=>S.Dry?.Table??100;
    public int WellYield=>DryRule==0?100:S.Dry?.Yield??100;
    public int WellAtDawn=>S.Dry?.Well??DryLedger.Quota;
    // Fehlendes Angebot im Tal in Prozent: die Lücken aus Trockenheit, Dauerregen und Spätfrost zusammen.
    public int RegionalShortage=>Math.Min(DryLedger.MaxShortage,DryGap+WetGap+FrostGap);
    // Ab dieser Lücke zählt eine Übergabe an einen Haushalt als Lieferung in der Knappheit.
    public bool TightSupply=>RegionalShortage>=DryLedger.Tight;
    public bool DryAftermath=>S.Dry is {Rule:>0} d&&d.Stage==0&&(d.Yield<100||d.Gap>0);
    public IReadOnlyList<DryEpisode> DryHistory=>S.Dry?.Past??(IReadOnlyList<DryEpisode>)Array.Empty<DryEpisode>();
    public decimal WaterPaid=>S.Dry?.Paid??0;
    // Bedarf aller bepflanzten Beete und das Wasser in Brunnen, Kanne und Regentonne, jeweils in Litern.
    public (decimal Need,decimal Supply) WaterBalance=>
        (F.Tiles.Where(t=>t.Crop!="").Sum(t=>(decimal)S.Water.Need(t)),S.Water.Well+S.Water.Can+S.Water.Reserve);

    const string RuleBound="Schließe zuerst den laufenden Verkauf ab. Die Regel beeinflusst die Zusage.";
    // A live route must still reprice to its signed manifest after a reload.
    bool DryRuleBound=>Selling&&S.Dry is {} active&&(active.Shortage>0||
        Trip is {Target:Village,Returning:false}&&active.Trust.Any(t=>t!=0));
    public Result SetDryRule(int level)
    {
        if(level is <0 or >3)return No("Unbekannte Regelstufe.");
        if(level==DryRule)return Yes("Trockenperioden · "+DryRuleNames[level]);
        if(DryRuleBound)return No(RuleBound);
        var d=S.Dry??=new();
        if(d.Table<100)d.SupplyRule??=d.Rule;
        d.Rule=level;
        if(d.SupplyRule==level)d.SupplyRule=null;
        // Die Lücke im Tal gilt sofort höchstens bis zur Grenze der neuen Stufe. Unter „Aus“ bleibt sie
        // unsichtbar erhalten und klingt täglich ab, damit Aus und Ein am selben Tag nichts verschenkt.
        if(level>0)d.Shortage=Math.Min(d.Shortage,d.Limit);
        Revision++;
        return Yes("Trockenperioden · "+DryRuleNames[level]+(level==0?" · ohne Folgen für Hof und Markt":""));
    }

    // Flachwurzler fehlen im Tal zuerst. Verarbeitete Ware folgt ihrer Zutat zur Hälfte.
    static int DrySensitivity(string good)
    {
        if(Atlas.Profiles.TryGetValue(good,out var plant))return plant.Root<=1?150:plant.Root==2?100:50;
        return Content.Recipe(good)&&Content.Goods.TryGetValue(good,out var jar)?DrySensitivity(jar.Input)/2:0;
    }
    // Preisaufschlag einer Ware in Prozent. Jede Ursache wirkt auf die Waren, die ihr zuerst fehlen.
    public int Scarcity(string good)=>Math.Min(DryLedger.MaxShortage*3/2,
        DryGap*DrySensitivity(good)/100+WetGap*WetSensitivity(good)/100+FrostGap*FrostSensitivity(good)/100);
    bool ScarceDemand=>RegionalShortage>=DryLedger.Scarce;

    bool Outdoors(Tile t)=>By(t.Id)?.Kind=="bed";
    public int DryEvaporation(Tile t)=>S.Dry is {Rule:>0,Stage:>0} d&&t.Crop!=""&&!t.Ready&&Outdoors(t)?
        d.ExtraEvaporation(Atlas.Profiles.TryGetValue(t.Crop,out var plant)?plant.Root:1):0;
    bool DryStress(Tile t)=>S.Dry is {Rule:>0,Stage:>0}&&!t.Ready&&Outdoors(t);
    public (int Missing,int Grade) DryToll(Tile t)=>History(t) is {Thirst:>0} r&&S.Dry is {Rule:>0} d?d.Toll(StressNights(t,r.Thirst)):(0,0);
    // Tatsächlich fehlende Stück: Das letzte Stück einer Ernte bleibt immer erhalten.
    public int DryLoss(Tile t)=>TollLoss(t,0,DryToll(t).Missing);

    public int Trust(int id)=>id is >=2 and <=5?S.Dry?.Trust[id-2]??0:0;
    public int TrustBonus(int id)=>ChainRules?Trust(id):0;
    public static string TrustName(int trust)=>trust switch{
        <=-5=>"verstimmt",<0=>"abgekühlt",<3=>"neutral",<7=>"verbunden",_=>"eng verbunden"};
    public int StandCeiling(int buyer,string good)=>StandPricing.AgreementCap(Favorite(buyer,good))+LoyaltyBound(buyer)+SealBound(good)+FocusBound(good);
    // Stufe und Treueaufschlag aus dem Kundenbuch der Hofchronik, leer bei Laufkundschaft.
    string Patronage(int id)=>PatronOf(id)?.Tier(F.Day) is int tier and >0?$", {Patron.Names[tier]} +{Loyalty(id)} %":"";
    // Stimmung eines Haushalts am heutigen Tag. Sie erklärt, wohin sich das Vertrauen bewegt.
    public string Mood(int id)
    {
        if(id is <2 or >5)return "";
        var d=S.Dry;
        if(d==null||!ChainRules||!TightSupply)return "ausgeglichen";
        if(d.Served[id-2]>0)return d.Graded[id-2]<0?"versorgt, aber unzufrieden mit der Güte":d.Graded[id-2]>0?"begeistert von deiner Ware":"dankbar für deine Lieferung";
        return Pantry(id)>0?"angespannt, hat noch Vorrat":d.Trust[id-2]>Grudge?(d.Trust[id-2]>0?"enttäuscht, wartet auf deine Ware":"verärgert, wartet auf Ware"):"sucht Ware";
    }
    void NoteServed(int id,int units,int grade)
    {
        if(id is <2 or >5||units<=0||!ChainRules)return;
        var d=S.Dry??=new();
        d.Served[id-2]=Math.Min(DryLedger.Counter,d.Served[id-2]+units);
        d.Graded[id-2]=Math.Clamp(d.Graded[id-2]+units*(grade-1),-d.Served[id-2],d.Served[id-2]);
    }

    static decimal Average(IEnumerable<Report> days)
    {
        var list=days.ToList();
        return list.Count==0?0:Euro.Round(list.Sum(x=>x.Profit)/list.Count);
    }
    // Durchschnittliches Tagesergebnis in der Trockenzeit und in der Woche davor.
    public (decimal Before,decimal During,int Count) DryResult()
    {
        int days=DryDays;
        if(days<DryLedger.Spell)return (0,0,0);
        int start=F.Day-days+1;
        var during=F.Reports.Where(r=>r.Day>=start).ToList();
        return (Average(F.Reports.Where(r=>r.Day<start).TakeLast(7)),Average(during),during.Count);
    }

    // Einmal je Tagesabschluss, nach dem Wetterwechsel und vor der Preisänderung des Berichts.
    void DryDawn(Report report)
    {
        var d=S.Dry??=new();
        d.SupplyRule=null;
        bool wet=F.Weather is "rain" or "snow";
        int before=d.Stage;
        var events=report.Log.Events;
        if(wet){
            if(d.Peak>=2&&d.Days>=DryLedger.Drought){
                int start=F.Day-d.Days;
                d.Past.Insert(0,new(start,d.Days,d.Peak,d.Low,d.Top,d.Paid,d.Thirst,
                    Average(F.Reports.Where(r=>r.Day<start).TakeLast(7)),
                    Average(F.Reports.Where(r=>r.Day>=start).Append(report))));
                if(d.Past.Count>DryLedger.Records)d.Past.RemoveAt(DryLedger.Records);
            }
            if(before>0)events.Add($"{(F.Weather=="rain"?"Regen":"Schnee")} beendet {(before==1?"die trockenen Tage":before==2?"die Trockenperiode":"die Dürre")} nach {d.Days} Tagen."+
                (d.Rule>0&&(d.Table<100||d.Shortage>0)?" Grundwasser und Marktangebot erholen sich erst in den nächsten Tagen.":""));
            d.Days=0;
            d.Table=Math.Min(100,d.Table+(F.Weather=="rain"?12:6));
        }else{
            d.Days=Math.Min(d.Days+1,F.Day);
            int stage=d.Stage;
            if(d.Days==DryLedger.Spell){d.Peak=0;d.Low=d.Table;d.Top=d.Shortage;d.Thirst=0;d.Paid=0;}
            if(stage>0)d.Table=Math.Max(DryLedger.Floor,d.Table-2*stage-(F.Season==1?1:F.Season==3?-1:0));
            if(stage>before)events.Add(d.Rule==0?$"{DryStageName(stage)} · seit {d.Days} Tagen kein Niederschlag.":stage switch{
                1=>$"Seit {d.Days} Tagen kein Niederschlag. Der Boden trocknet schneller aus, das Grundwasser beginnt zu sinken.",
                2=>$"Trockenperiode · Tag {d.Days} ohne Niederschlag. Der Brunnen liefert weniger, im Tal wird die Ernte knapper.",
                _=>$"Dürre · Tag {d.Days} ohne Niederschlag. Wasser ist knapp, die Preise für frische Ware steigen deutlich."});
        }
        int now=d.Stage;
        d.Shortage=d.Rule>0&&now>=2?Math.Min(Math.Max(d.Limit,d.Shortage),d.Shortage+d.Rule*now):Math.Max(0,d.Shortage-3);
        if(d.Shortage>d.Limit)d.Shortage=Math.Max(d.Limit,d.Shortage-3);
        WetDawn(report);
        FrostDawn(report);
        // Das Vertrauen folgt der gesamten Lücke im Tal, gleich ob Trockenheit, Nässe oder Frost sie verursacht.
        bool active=ChainRules,tight=TightSupply;
        int grudge=Grudge;
        for(int i=0;i<4;i++){
            int trust=d.Trust[i];
            if(active&&tight){
                if(d.Served[i]>0)trust+=1+Math.Sign(d.Graded[i]);
                else if(trust>grudge&&Pantry(i+2)==0)trust--;
            }else if(active&&trust!=0&&F.Day%5==0)trust-=Math.Sign(trust);
            d.Trust[i]=Math.Clamp(trust,-DryLedger.TrustLimit,DryLedger.TrustLimit);
            d.Served[i]=d.Graded[i]=0;
        }
        if(d.Days>=DryLedger.Spell){
            d.Peak=Math.Max(d.Peak,now);d.Low=Math.Min(d.Low,d.Table);d.Top=Math.Max(d.Top,d.Shortage);
        }
        d.Bought=0;
    }
    // Nach Irrigation.Dawn: Der Brunnen füllt sich nur bis zur heutigen Ergiebigkeit.
    void DryWell()
    {
        if(S.Dry is not {} d)return;
        d.Bought=0;
        if(d.Well<S.Water.Well)S.Water.Well=d.Well;
    }

    // Vorschau und Buchung rechnen mit derselben Funktion. Geliefert wird höchstens die Menge,
    // die dem Brunnen heute gegenüber einem normalen Tag fehlt.
    public WaterDelivery WaterOffer(int litres)
    {
        var d=S.Dry;
        decimal rate=d?.Rate??0;
        int room=d==null||d.Rule==0?0:(int)Math.Min(DryLedger.Quota-d.Well-d.Bought,decimal.Floor(DryLedger.Quota-S.Water.Well));
        room=Math.Max(0,room);
        decimal cost=Euro.Round(Math.Max(0,litres)*rate);
        string reason=d is {Rule:0}?"Bei ausgeschalteten Trockenperioden gibt es keine Wasserlieferung.":
            d==null||d.Yield>=100?"Der Brunnen liefert heute die volle Menge.":
            litres<1?"Mindestens einen Liter bestellen.":
            room==0?(d.Bought>0?"Die heutige Fehlmenge ist bereits geliefert.":"Im Brunnen ist kein Platz für eine Lieferung."):
            litres>room?$"Heute sind höchstens {room} l lieferbar.":
            F.Money<cost?$"Für die Lieferung fehlen {Euro.Show(cost-F.Money)}.":
            !WaterBudget(cost)?"Der heutige Buchungsrahmen ist ausgeschöpft.":"";
        return new(litres,rate,cost,room,reason){Day=F.Day,Revision=Revision,Well=S.Water.Well,Cash=F.Money};
    }
    public Result OrderWater(int litres)=>ConfirmWaterDelivery(WaterOffer(litres));

    public Result ConfirmWaterDelivery(WaterDelivery quote)
    {
        if(quote==null)return No("Wähle die Wassermenge erneut.");
        int litres=quote.Litres;
        var offer=WaterOffer(litres);
        if(offer!=quote)return No("Der Vorrat oder das Angebot hat sich geändert. Prüfe die Menge erneut.");
        if(!offer.Ok)return No(offer.Reason);
        var d=S.Dry!;
        Pay("Wasserlieferung",offer.Cost);
        S.Water.Well+=litres;
        d.Bought+=litres;
        d.Paid=Math.Min(1_000_000_000m,d.Paid+offer.Cost);
        Revision++;
        return Yes($"{litres} l Wasser in den Brunnen geliefert   ·   −{Euro.Show(offer.Cost)}");
    }

    // Kurzfassung für Talbote, Hofpost und lokale Assistenz. Leer, solange nichts auffällt.
    public string DryHeadline()
    {
        if(S.Dry is not {} d)return "";
        int stage=d.Stage;
        if(stage==0&&!DryAftermath)return "";
        string head=stage>0?$"{DryStageName(stage)} · Tag {d.Days} ohne Niederschlag":"Nach der Trockenheit";
        if(d.Rule==0)return stage>0?head:"";
        string well=d.Yield<100?$" · Brunnen {d.Well} von {DryLedger.Quota} l":"";
        string market=d.Gap>0?$" · Angebot im Tal {100-d.Gap} %":"";
        return head+well+market;
    }
    // Nur an dem Tag, an dem eine Stufe beginnt oder der Niederschlag sie beendet.
    string? DryNotice()
    {
        if(S.Dry is not {} d||d.Rule==0)return null;
        return d.Days switch{
            DryLedger.Spell=>"Trockene Tage · Beete trocknen schneller aus. Prüfe Gießplan und Wasservorrat.",
            DryLedger.Drought=>$"Trockenperiode · Der Brunnen liefert heute {d.Well} von {DryLedger.Quota} l. Flachwurzler zuerst gießen.",
            DryLedger.Severe=>"Dürre · Wasser ist knapp und frische Ware im Tal gefragt. Prüfe Wasserlieferung und Verkauf.",
            _=>null
        };
    }

    public IReadOnlyList<CausalChain> Chains()=>[DroughtChain(),WetChain(),FrostChain(),HeatChain(),DownpourChain()];

    // Die zwölf Glieder in der Reihenfolge ihrer Wirkung. Alle Werte stammen aus dem laufenden Spielstand.
    public CausalChain DroughtChain()
    {
        var d=S.Dry;
        int rule=DryRule,stage=DryStage,days=DryDays,gap=DryGap;
        bool on=rule>0;
        var beds=F.Tiles.Where(t=>t.Crop!=""&&Outdoors(t)).ToList();
        var growing=beds.Where(t=>!t.Ready).ToList();
        int dryNow=growing.Count(t=>!Game.Wet(t));
        var (need,supply)=WaterBalance;
        int extraShallow=d?.ExtraEvaporation(1)??0,extraDeep=d?.ExtraEvaporation(3)??0;
        var tolls=beds.Select(t=>(Bed:t,Toll:DryToll(t),Thirst:History(t)?.Thirst??0)).ToList();
        int stressed=tolls.Count(x=>x.Thirst>0),worse=tolls.Count(x=>x.Toll.Grade<0),fewer=beds.Sum(DryLoss),paused=tolls.Sum(x=>x.Thirst);
        var result=DryResult();
        var offer=WaterOffer(1);
        string off="Regel „Trockenperioden“ ist aus. Der Verlauf wird gezählt, hat aber keine Folgen.";
        List<ChainLink> links=[];

        links.Add(new("weather","Längere Trockenperiode",
            days>0?$"Tag {days} ohne Niederschlag · {DryStageName(stage)}":F.Weather is "rain" or "snow"?"Heute Niederschlag":"Noch kein trockener Tag gezählt",stage,
            $"Jeder Tag ohne Regen oder Schnee zählt. Ab {DryLedger.Spell} Tagen gelten trockene Tage, ab {DryLedger.Drought} eine Trockenperiode, ab {DryLedger.Severe} Dürre.",
            F.Forecast is "rain" or "snow"?"Für morgen ist Niederschlag angesagt. Dann beginnt die Erholung.":"Für morgen ist kein Niederschlag angesagt. Plane das Gießen für morgen mit ein.",
            "paper",days==1?"1 Tag":$"{days} Tage"));

        int yield=WellYield;
        links.Add(new("store","Sinkender Wasservorrat",
            on?$"Grundwasser {Groundwater} % · Brunnen {WellAtDawn} von {DryLedger.Quota} l am Morgen":$"Grundwasser {Groundwater} % · Brunnen unverändert",
            !on||yield>=100?0:yield>=90?1:yield>=75?2:3,
            on?"In trockenen Phasen sinkt das Grundwasser täglich, in Trockenperiode und Dürre schneller. Regen füllt es in Schritten wieder auf.":off,
            Pump==null?"Eine Regenstation sammelt an Regentagen 24 l und überbrückt trockene Tage.":
                $"In der Regentonne stehen {Measures.Show(S.Water.Reserve,Unit.Litre)}. Fülle sie vor einer Trockenphase aus der Kanne auf.",
            Pump==null?"build_pump":"station",$"{WellAtDawn} von {DryLedger.Quota} l"));

        links.Add(new("evaporation","Höhere Verdunstung",
            on&&stage>0?$"+{Measures.Show(extraShallow/10m,Unit.Litre)} je Beet und Tag bei Flachwurzlern · +{Measures.Show(extraDeep/10m,Unit.Litre)} bei Tiefwurzlern":"Kein Zusatzverbrauch",
            on?stage:0,
            on?"Trockene Luft entzieht dem Freiland zusätzlich Wasser. Flach wurzelnde Kulturen verlieren am meisten, unter Glas bleibt der Verbrauch gleich.":off,
            "Tief wurzelnde Kulturen wie Karotte, Tomate oder Rote Bete kommen mit weniger Wasser durch eine Trockenphase.",
            "book","+"+Measures.Show(on?extraShallow/10m:0,Unit.Litre)));

        links.Add(new("cost","Steigende Bewässerungskosten",
            $"Bedarf jetzt {Measures.Show(need,Unit.Litre)} · verfügbar {Measures.Show(supply,Unit.Litre)}"+
                (on&&yield<100?$" · Lieferung {Euro.Show(offer.Rate)} je l":"")+(WaterPaid>0?$" · bisher {Euro.Show(WaterPaid)}":""),
            !on?0:need>supply&&(stage>0||yield<100)?3:WaterPaid>0&&(stage>0||DryAftermath)?2:stage>0?1:0,
            on?"Mehr Verdunstung und ein schwächerer Brunnen bedeuten mehr Gießgänge. Fehlendes Wasser kannst du gegen Geld liefern lassen. Je länger die Trockenheit, desto teurer der Liter.":off,
            offer.Room>0?$"Heute sind bis zu {offer.Room} l Lieferung in den Brunnen möglich.":"Gieße zuerst die Beete mit dem höchsten Erlös. Ein Liter aus der Lieferung kostet mehr als einer aus dem Brunnen.",
            "delivery",on&&yield<100?$"{Euro.Show(offer.Rate)} je l":WaterPaid>0?Euro.Show(WaterPaid):"ohne Aufpreis"));

        links.Add(new("stress","Pflanzenstress",
            growing.Count==0?"Keine wachsende Kultur im Freiland":$"{dryNow} von {growing.Count} Beeten jetzt zu trocken · {stressed} mit Trockenstress",
            !on?0:stressed==0&&dryNow==0?0:stressed==0?1:stressed*2<Math.Max(1,beds.Count)?2:3,
            on?"Bleibt ein Freilandbeet in einer trockenen Phase über Nacht unter seinem Wasserbedarf, zählt die Kultur einen Tag Trockenstress. Die Tage bleiben bis zur Ernte dieser Runde bestehen.":off,
            dryNow>0?"Gieße die trockenen Beete vor Mitternacht. Dann entsteht heute kein weiterer Stresstag.":"Alle wachsenden Freilandbeete sind für heute versorgt.",
            "water",stressed==1?"1 Beet":$"{stressed} Beete"));

        links.Add(new("grade","Geringere Erntequalität",
            worse==0?"Keine Güte betroffen":worse==1?"1 Beet eine Güteklasse niedriger":$"{worse} Beete eine Güteklasse niedriger",
            worse==0?0:worse*2<Math.Max(1,beds.Count)?2:3,
            on?$"Ab {(rule==1?3:rule==2?2:1)} Tagen Trockenstress verliert die Ernte dieser Runde eine Güteklasse. Ware geringerer Güte bringt 20 % weniger als Standardware."+
                (LinesDiffer?" Robuste eigene Linien vertragen ein bis zwei Tage mehr, die empfindlichsten einen weniger.":""):off,
            "Im Pflanzenverlauf siehst du die Stresstage jeder Kultur. Die nächste Runde beginnt wieder ohne Stresstage.",
            "nature",worse==1?"1 Beet":$"{worse} Beete"));

        links.Add(new("yield","Geringere Erntemenge",
            (paused==0?"Kein Wachstumstag verloren":paused==1?"1 Wachstumstag verloren":$"{paused} Wachstumstage verloren")+(fewer>0?$" · {fewer} Stück weniger erwartet":"")+(d is {Lost:>0}?$" · bisher {d.Lost} Stück eingebüßt":""),
            !on?0:fewer>0?3:paused>0?2:0,
            on?$"Ein Beet unter seinem Wasserbedarf wächst in dieser Nacht nicht. Jede Stressnacht verschiebt die Ernte um einen Tag. Kulturen mit mehreren Stück je Ernte verlieren ab {(rule==1?5:rule==2?3:2)} Stresstagen zusätzlich einzelne Stück. Ein Stück bleibt immer erhalten."+
                (LinesDiffer?" Bei eigenen Linien verschiebt die Widerstandskraft auch diese Schwelle.":""):off,
            "Reicht das Wasser nicht für alle, versorge wenige Beete vollständig statt alle nur halb.",
            "nature",fewer>0?$"−{fewer} Stück":paused==1?"1 Tag":$"{paused} Tage"));

        links.Add(new("supply","Sinkendes Marktangebot",
            on?$"Angebot im Tal {100-gap} % des Üblichen":"Angebot unverändert",
            gap==0?0:gap<10?1:gap<25?2:3,
            on?"Ab einer Trockenperiode ernten auch die anderen Höfe im Tal weniger. Das Angebot sinkt täglich und erholt sich nach dem Regen nur langsam.":off,
            ScarceDemand?"Jeder Haushalt nimmt zurzeit ein Stück mehr pro Tag ab.":"Wer jetzt liefern kann, füllt eine Lücke, die andere Höfe hinterlassen.",
            "buyers",$"{100-gap} %"));

        links.Add(PriceLink(on,off,"Der Tagespreis steigt mit der Lücke im Tal. Flachwurzler wie Salat, Radieschen oder Erdbeeren reagieren am stärksten, Tiefwurzler am schwächsten. Eingekochtes folgt seiner Zutat zur Hälfte.",
            "Der Aufschlag gilt an Markt, Hofstand und Haustür. Er sinkt nach dem Regen täglich. Lagerware lässt sich jetzt besser verkaufen als später."));
        links.Add(MoodLink(off));

        links.Add(new("profit","Veränderte Rentabilität",
            result.Count==0?(DryHistory.Count>0?$"Letzte Trockenzeit · {Euro.Show(DryHistory[0].During,true)} je Tag, davor {Euro.Show(DryHistory[0].Before,true)}":"Noch kein Vergleich"):
                $"{Euro.Show(result.During,true)} je Tag seit Beginn · davor {Euro.Show(result.Before,true)}"+(WaterPaid>0?$" · Wasser {Euro.Show(WaterPaid)}":""),
            result.Count==0?0:result.During<result.Before?2:1,
            "Höhere Preise stehen gegen Wasserkosten, geringere Güte und fehlende Stück. Verglichen wird das durchschnittliche Tagesergebnis der Trockenzeit mit der Woche davor.",
            "Unter Einnahmen und Ausgaben findest du die Buchung „Wasserlieferung“ neben den Verkaufserlösen.",
            "history",result.Count>0?Euro.Show(result.During,true):DryHistory.Count>0?Euro.Show(DryHistory[0].During,true):"kein Vergleich"));

        links.Add(RelationsLink(off));

        string state=!on?"Regel aus · Verlauf ohne Folgen":stage>0?$"{DryStageName(stage)} · Tag {days}":DryAftermath?"Erholung nach der Trockenheit":"Normale Witterung";
        string summary=!on?off:stage==0&&!DryAftermath?
            "Zurzeit wirkt keine Trockenheit. Die Kette beginnt nach vier Tagen ohne Niederschlag.":
            DryHeadline()+".";
        return new("drought","Trockenheit",state,summary,on?stage:0,links);
    }

    // Preise, Stimmung und Beziehungen gehören zu jeder Kette, weil die Knappheit im Tal eine Größe ist.
    ChainLink PriceLink(bool on,string off,string cause,string advice)
    {
        var prices=Content.Goods.Keys.Where(k=>Produce(k)&&Scarcity(k)>0).OrderByDescending(Scarcity)
            .ThenByDescending(k=>F.Stock(k,0)+F.Stock(k,1)+F.Stock(k,2)).ThenBy(k=>k,StringComparer.Ordinal).Take(3).ToList();
        int top=prices.Count==0?0:Scarcity(prices[0]);
        return new("price","Steigende Marktpreise",
            prices.Count==0?"Kein Aufschlag":string.Join(" · ",prices.Select(k=>$"{Content.Goods[k].Name} +{Scarcity(k)} %")),
            top==0?0:top<10?1:top<25?2:3,on?cause:off,advice,"market",$"+{top} %");
    }
    ChainLink MoodLink(string off)
    {
        bool on=ChainRules,tight=TightSupply;
        var people=Buyers.Select(a=>(a.Name,a.Id,Mood:Mood(a.Id))).ToList();
        int served=S.Dry==null?0:S.Dry.Served.Count(n=>n>0),waiting=people.Count(p=>p.Mood.Contains("wartet",StringComparison.Ordinal)||p.Mood.StartsWith("sucht",StringComparison.Ordinal));
        return new("mood","Veränderte Kundenzufriedenheit",
            !on||!tight?"Haushalte ausgeglichen":$"{served} {(served==1?"Haushalt":"Haushalte")} heute beliefert · {waiting} {(waiting==1?"wartet":"warten")} auf Ware",
            !on||!tight?0:waiting>=3?3:waiting>0?2:1,
            on?"Ist die Ware im Tal knapp, merken sich die Haushalte, wer sie beliefert. Jeder Tag mit Lieferung bringt einen Punkt Vertrauen, beste Güte einen zweiten. Ware geringer Güte bringt keinen."+(Grudge<0?" Wer leer ausgeht und keinen Vorrat mehr hat, verliert Vertrauen.":""):off,
            string.Join(" · ",people.Select(p=>$"{p.Name} {p.Mood}")),
            "buyers",!on||!tight?"ausgeglichen":waiting==1?"1 wartet":waiting>1?$"{waiting} warten":$"{served} beliefert");
    }
    ChainLink RelationsLink(string off)
    {
        bool on=ChainRules;
        var people=Buyers.Select(a=>(a.Name,a.Id)).ToList();
        int best=people.Count==0?0:people.Max(p=>Trust(p.Id)),worst=people.Count==0?0:people.Min(p=>Trust(p.Id));
        return new("relations","Veränderte Geschäftsbeziehungen",
            on?string.Join(" · ",people.Select(p=>$"{p.Name} {TrustName(Trust(p.Id))}{(TrustBonus(p.Id)!=0?$" {TrustBonus(p.Id):+0;-0} %":"")}{Patronage(p.Id)}")):
                string.Join(" · ",people.Where(p=>Patronage(p.Id)!="").Select(p=>p.Name+" "+Patronage(p.Id)[2..]).Prepend("Vertrauen ohne Wirkung")),
            !on?0:worst<=-5?3:worst<0?2:best>=3?1:0,
            (on?"Vertrauen verändert, wie viel ein Haushalt am Hofstand und an der Haustür zu zahlen bereit ist, um bis zu 10 % nach oben oder unten. Ohne neue Knappheit klingt es alle fünf Tage um einen Punkt ab.":off)+
                " Die Treue der Stammkunden aus der Hofchronik kommt hinzu.",
            "Beliefere in der nächsten Knappheit zuerst die Haushalte, die dir wichtig sind. Wer dir vertraut, bietet auch danach mehr.",
            "buyers",!on?"ohne Wirkung":best==0&&worst==0?"neutral":worst==best?$"{best:+0;-0} %":$"{worst:+0;-0} bis {best:+0;-0} %");
    }
}
