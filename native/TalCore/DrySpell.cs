using System.Text.Json.Serialization;  // ↳ Importiert System.Text.Json.Serialization
using Bloom;  // ↳ Importiert Bloom
using static Bloom.Result;  // ↳ Importiert Bloom.Result
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Wirkungskette Trockenheit. Ein Hauptbuch für das ganze Tal, nur ganze Zahlen und Cent-Beträge.
// Die Kette liest das Wetter des Hofes und zieht selbst keine Zufallszahl. Stufe 0 behält die
// ursprüngliche Wirtschaft: Der Verlauf wird weiter gezählt, hat aber keine Folgen.
public sealed record DryEpisode(int Start,int Days,int Peak,int Low,int Shortage,decimal Water,int Thirst,  // ↳ Definiert den Datensatz DryEpisode
    decimal Before,decimal During)  // ↳ Übernimmt Before vom Typ decimal
{  // ↳ Beginn von DryEpisode
    internal bool Valid(int day)=>Start>=1&&Days>=DryLedger.Drought&&Start+Days<=day&&Peak is 2 or 3&&  // ↳ Valid liefert Start>=1&&Days>=DryLedger.Drought&&Start…
        Low is >=DryLedger.Floor and <=100&&Shortage is >=0 and <=DryLedger.MaxShortage&&Euro.Valid(Water)&&  // ↳ Ergänzt die Deklaration von Valid
        Thirst is >=0 and <=DryLedger.Counter&&Euro.Valid(Math.Abs(Before))&&Euro.Valid(Math.Abs(During));  // ↳ Ergänzt die Deklaration von Valid
}  // ↳ Ende von DryEpisode

public sealed class DryLedger  // ↳ Definiert die Klasse DryLedger
{  // ↳ Beginn von DryLedger
    public const int DefaultRule=1,Spell=4,Drought=7,Severe=12,Floor=20,MaxShortage=45,Tight=5,Scarce=10,  // ↳ Legt DefaultRule, Spell, Drought, Severe, Floor, MaxShortage, Tight, Scarce, TrustLimit, Quota, Counter, Records vom Typ int an
        TrustLimit=10,Quota=Irrigation.Quota,Counter=1_000_000,Records=8;  // ↳ Ergänzt das Feld DefaultRule
    static readonly int[] WellLoss=[0,2,3,4],Evaporation=[0,2,3,4],Cap=[0,18,30,MaxShortage],Resentment=[TrustLimit,TrustLimit,-5,-TrustLimit];  // ↳ Legt WellLoss, Evaporation, Cap, Resentment vom Typ int[] an
    static readonly decimal[] Rates=[.30m,.30m,.45m,.60m];  // ↳ Initialisiert Rates mit [.30m,.30m,.45m,.60m]

    public int Rule=DefaultRule;  // ↳ Initialisiert Rule mit DefaultRule
    // The supply was credited once at dawn. Changing difficulty cannot
    // recreate the missing litres or erase what has already been paid for.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public int? SupplyRule;  // ↳ Legt SupplyRule vom Typ int? an
    int MorningRule=>SupplyRule??Rule;  // ↳ MorningRule liefert SupplyRule oder ersatzweise Rule
    // Tage ohne Niederschlag, Grundwasserstand und fehlendes Angebot im Tal in Prozent.
    public int Days,Table=100,Shortage;  // ↳ Legt Days, Table, Shortage vom Typ int an
    // Verlauf der laufenden oder letzten Trockenzeit.
    public int Peak,Low=100,Top,Thirst,Lost,Bought;  // ↳ Legt Peak, Low, Top, Thirst, Lost, Bought vom Typ int an
    public decimal Paid;  // ↳ Legt Paid vom Typ decimal an
    // Haushalte 2 bis 5: Vertrauen sowie Stück und Güte seit dem letzten Morgen.
    public int[] Trust=[0,0,0,0],Served=[0,0,0,0],Graded=[0,0,0,0];  // ↳ Legt Trust, Served, Graded vom Typ int[] an
    public List<DryEpisode> Past=[];  // ↳ Initialisiert Past mit []

    public static int StageOf(int days)=>days<Spell?0:days<Drought?1:days<Severe?2:3;  // ↳ StageOf liefert je nach days<Spell entweder 0 oder days<Drought?1:da…
    [JsonIgnore] public int Stage=>StageOf(Days);  // ↳ Stage liefert StageOf(Days)
    // Anteil der üblichen Tagesmenge, den der Brunnen am Morgen nachliefert.
    [JsonIgnore] public int Yield=>MorningRule==0?100:Math.Max(30,100-(100-Table)*WellLoss[MorningRule]/4);  // ↳ Yield liefert je nach MorningRule==0 entweder 100 oder Math.Max(30,100-…
    [JsonIgnore] public int Well=>Quota*Yield/100;  // ↳ Well liefert Quota*Yield/100
    [JsonIgnore] public int Gap=>Rule==0?0:Shortage;  // ↳ Gap liefert je nach Rule==0 entweder 0 oder Shortage
    [JsonIgnore] public int Limit=>Cap[Rule];  // ↳ Limit liefert Cap[Rule]
    // Tiefster Stand, auf den ein leer ausgegangener Haushalt das Vertrauen senkt.
    public static int GrudgeOf(int rule)=>Resentment[rule];  // ↳ GrudgeOf liefert Resentment[rule]
    [JsonIgnore] public decimal Rate=>Rates[Stage];  // ↳ Rate liefert Rates[Stage]
    public int ExtraEvaporation(int root)=>Rule==0?0:root<=1?Stage*Evaporation[Rule]:(Stage*Evaporation[Rule]+1)/2;  // ↳ ExtraEvaporation liefert je nach Rule==0 entweder 0 oder root<=1?Stage*Eva…
    public (int Missing,int Grade) Toll(int thirst)=>Rule switch{  // ↳ Toll liefert den passenden Fall für Rule
        1=>(thirst>=5?1:0,thirst>=3?-1:0),  // ↳ Für 1 gilt (thirst>=5?1:0,thirst>=3?-1:0)
        2=>(thirst>=6?2:thirst>=3?1:0,thirst>=2?-1:0),  // ↳ Für 2 gilt (thirst>=6?2:thirst>=3?1:0,thirst>=2?-1:0)
        3=>(thirst>=6?3:thirst>=4?2:thirst>=2?1:0,thirst>=1?-1:0),  // ↳ Für 3 gilt (thirst>=6?3:thirst>=4?2:thirst>=2?1:0…
        _=>(0,0)  // ↳ Für _ gilt (0,0)
    };  // ↳ Ende von Toll

    internal bool Valid(int day)  // ↳ Definiert Valid mit Rückgabetyp bool
    {  // ↳ Beginn von Valid
        if(Rule is <0 or >3||SupplyRule is <0 or >3||Days<0||Days>day||Table is <Floor or >100||Shortage is <0 or >MaxShortage||  // ↳ Liefert false, falls Rule is <0 or >3||SupplyRule is <0 or…
           Peak is <0 or >3||Low is <Floor or >100||Top is <0 or >MaxShortage||  // ↳ Ergänzt die Bedingung Rule is <0 or >3||SupplyRule is <0 or…
           Thirst is <0 or >Counter||Lost is <0 or >Counter||Bought<0||Bought>Quota-Well||!Euro.Valid(Paid)||  // ↳ Ergänzt die Bedingung Rule is <0 or >3||SupplyRule is <0 or…
           Trust is not {Length:4}||Served is not {Length:4}||Graded is not {Length:4}||  // ↳ Ergänzt die Bedingung Rule is <0 or >3||SupplyRule is <0 or…
           Past is not {Count:<=Records})return false;  // ↳ Ergänzt die Bedingung Rule is <0 or >3||SupplyRule is <0 or…
        for(int i=0;i<4;i++)  // ↳ Wiederholt den Schritt, solange i<4
            if(Trust[i] is < -TrustLimit or >TrustLimit||Served[i] is <0 or >Counter||Math.Abs((long)Graded[i])>Served[i])return false;  // ↳ Liefert false, falls Trust[i] is < -TrustLimit or…
        int last=day+1;  // ↳ Initialisiert last mit day+1
        foreach(var e in Past){  // ↳ Verarbeitet jedes e aus Past
            if(e==null||!e.Valid(day)||e.Start+e.Days>last)return false;  // ↳ Liefert false, falls e==null||!e.Valid(day)||e.Start+e…
            last=e.Start;  // ↳ Setzt last auf e.Start
        }  // ↳ Ende von Schleife über Past
        return true;  // ↳ Liefert true
    }  // ↳ Ende von Valid
}  // ↳ Ende von DryLedger

public sealed record WaterDelivery(int Litres,decimal Rate,decimal Cost,int Room,string Reason)  // ↳ Definiert den Datensatz WaterDelivery
{  // ↳ Beginn von WaterDelivery
    public bool Ok=>Reason=="";  // ↳ Ok liefert Reason==""
    internal int Day {get;init;}  // ↳ Definiert die Eigenschaft Day vom Typ int
    internal int Revision {get;init;}  // ↳ Definiert die Eigenschaft Revision vom Typ int
    internal decimal Well {get;init;}  // ↳ Definiert die Eigenschaft Well vom Typ decimal
    internal decimal Cash {get;init;}  // ↳ Definiert die Eigenschaft Cash vom Typ decimal
}  // ↳ Ende von WaterDelivery

// Ein Glied der Kette mit dem aktuellen Wert aus der laufenden Simulation. Level 0 ist unauffällig,
// 3 ist kritisch. Action nennt das Ziel, an dem die Spielerin selbst eingreifen kann. Figure ist
// die Kurzfassung des Wertes für Übersichten.
public sealed record ChainLink(string Key,string Title,string Value,int Level,string Cause,string Advice,string Action="",string Figure="");  // ↳ Definiert den Datensatz ChainLink
public sealed record CausalChain(string Key,string Title,string State,string Summary,int Stage,IReadOnlyList<ChainLink> Links);  // ↳ Definiert den Datensatz CausalChain

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    public static readonly string[] DryRuleNames=["Aus","Leicht","Mittel","Stark"];  // ↳ Initialisiert DryRuleNames mit ["Aus","Leicht","Mittel","Stark"]
    public static string DryStageName(int stage)=>stage switch{1=>"Trockene Tage",2=>"Trockenperiode",3=>"Dürre",_=>"Normale Witterung"};  // ↳ DryStageName liefert den passenden Fall für stage
    public int DryRule=>S.Dry?.Rule??DryLedger.DefaultRule;  // ↳ DryRule liefert S.Dry?.Rule oder ersatzweise DryLedger.DefaultRul…
    public int DryDays=>S.Dry?.Days??0;  // ↳ DryDays liefert S.Dry?.Days oder ersatzweise 0
    public int DryStage=>DryLedger.StageOf(DryDays);  // ↳ DryStage liefert DryLedger.StageOf(DryDays)
    public int Groundwater=>S.Dry?.Table??100;  // ↳ Groundwater liefert S.Dry?.Table oder ersatzweise 100
    public int WellYield=>DryRule==0?100:S.Dry?.Yield??100;  // ↳ WellYield liefert je nach DryRule==0 entweder 100 oder S.Dry?.Yield??100
    public int WellAtDawn=>S.Dry?.Well??DryLedger.Quota;  // ↳ WellAtDawn liefert S.Dry?.Well oder ersatzweise DryLedger.Quota
    // Fehlendes Angebot im Tal in Prozent: die Lücken aus Trockenheit, Dauerregen und Spätfrost zusammen.
    public int RegionalShortage=>Math.Min(DryLedger.MaxShortage,DryGap+WetGap+FrostGap);  // ↳ RegionalShortage liefert den kleineren Wert aus (DryLedger.MaxShortage,DryGap+WetGap…
    // Ab dieser Lücke zählt eine Übergabe an einen Haushalt als Lieferung in der Knappheit.
    public bool TightSupply=>RegionalShortage>=DryLedger.Tight;  // ↳ TightSupply liefert RegionalShortage>=DryLedger.Tight
    public bool DryAftermath=>S.Dry is {Rule:>0} d&&d.Stage==0&&(d.Yield<100||d.Gap>0);  // ↳ DryAftermath liefert S.Dry is {Rule:>0} d&&d.Stage==0&&(d…
    public IReadOnlyList<DryEpisode> DryHistory=>S.Dry?.Past??(IReadOnlyList<DryEpisode>)Array.Empty<DryEpisode>();  // ↳ DryHistory liefert S.Dry?.Past oder ersatzweise (IReadOnlyList<DryEp…
    public decimal WaterPaid=>S.Dry?.Paid??0;  // ↳ WaterPaid liefert S.Dry?.Paid oder ersatzweise 0
    // Bedarf aller bepflanzten Beete und das Wasser in Brunnen, Kanne und Regentonne, jeweils in Litern.
    public (decimal Need,decimal Supply) WaterBalance=>  // ↳ WaterBalance liefert (F.Tiles.Where(t=>t.Crop!="").Sum(t=>…
        (F.Tiles.Where(t=>t.Crop!="").Sum(t=>(decimal)S.Water.Need(t)),S.Water.Well+S.Water.Can+S.Water.Reserve);  // ↳ Ergänzt die Deklaration von WaterBalance

    const string RuleBound="Schließe zuerst den laufenden Verkauf ab. Die Regel beeinflusst die Zusage.";  // ↳ Initialisiert RuleBound mit "Schließe zuerst den laufenden Verkauf ab.…
    // A live route must still reprice to its signed manifest after a reload.
    bool DryRuleBound=>Selling&&S.Dry is {} active&&(active.Shortage>0||  // ↳ DryRuleBound liefert Selling&&S.Dry is {} active&&(active…
        Trip is {Target:Village,Returning:false}&&active.Trust.Any(t=>t!=0));  // ↳ Verknüpft die Teilausdrücke mit &&
    public Result SetDryRule(int level)  // ↳ Definiert SetDryRule mit Rückgabetyp Result
    {  // ↳ Beginn von SetDryRule
        if(level is <0 or >3)return No("Unbekannte Regelstufe.");  // ↳ Meldet die Ablehnung „Unbekannte Regelstufe.“, falls level is <0 or >3
        if(level==DryRule)return Yes("Trockenperioden · "+DryRuleNames[level]);  // ↳ Ruft Yes mit "Trockenperioden · "… auf, falls level==DryRule
        if(DryRuleBound)return No(RuleBound);  // ↳ Ruft No mit RuleBound auf, falls DryRuleBound
        var d=S.Dry??=new();  // ↳ Initialisiert d mit S.Dry??=new()
        if(d.Table<100)d.SupplyRule??=d.Rule;  // ↳ Setzt d.SupplyRule nur dann auf d.Rule, wenn der Wert fehlt, falls d.Table<100
        d.Rule=level;  // ↳ Setzt d.Rule auf level
        if(d.SupplyRule==level)d.SupplyRule=null;  // ↳ Setzt d.SupplyRule auf null, falls d.SupplyRule==level
        // Die Lücke im Tal gilt sofort höchstens bis zur Grenze der neuen Stufe. Unter „Aus“ bleibt sie
        // unsichtbar erhalten und klingt täglich ab, damit Aus und Ein am selben Tag nichts verschenkt.
        if(level>0)d.Shortage=Math.Min(d.Shortage,d.Limit);  // ↳ Setzt d.Shortage auf den kleineren Wert aus (d.Shortage,d.Limit), falls level>0
        Revision++;  // ↳ Erhöht Revision um eins
        return Yes("Trockenperioden · "+DryRuleNames[level]+(level==0?" · ohne Folgen für Hof und Markt":""));  // ↳ Ruft Yes mit "Trockenperioden · "… auf
    }  // ↳ Ende von SetDryRule

    // Flachwurzler fehlen im Tal zuerst. Verarbeitete Ware folgt ihrer Zutat zur Hälfte.
    static int DrySensitivity(string good)  // ↳ Definiert DrySensitivity mit Rückgabetyp int
    {  // ↳ Beginn von DrySensitivity
        if(Atlas.Profiles.TryGetValue(good,out var plant))return plant.Root<=1?150:plant.Root==2?100:50;  // ↳ Liefert je nach plant.Root<=1 entweder 150 oder plant.Root=…, falls Atlas.Profiles.TryGetValue(good,out var…
        return Content.Recipe(good)&&Content.Goods.TryGetValue(good,out var jar)?DrySensitivity(jar.Input)/2:0;  // ↳ Liefert je nach Content.Recipe(good… entweder DrySensitivity… oder 0
    }  // ↳ Ende von DrySensitivity
    // Preisaufschlag einer Ware in Prozent. Jede Ursache wirkt auf die Waren, die ihr zuerst fehlen.
    public int Scarcity(string good)=>Math.Min(DryLedger.MaxShortage*3/2,  // ↳ Scarcity liefert den kleineren Wert aus (DryLedger.MaxShortage*3/2,…
        DryGap*DrySensitivity(good)/100+WetGap*WetSensitivity(good)/100+FrostGap*FrostSensitivity(good)/100);  // ↳ Übergibt DryGap*DrySensitivity(good)/100…
    bool ScarceDemand=>RegionalShortage>=DryLedger.Scarce;  // ↳ ScarceDemand liefert RegionalShortage>=DryLedger.Scarce

    bool Outdoors(Tile t)=>By(t.Id)?.Kind=="bed";  // ↳ Outdoors liefert By(t.Id)?.Kind=="bed"
    public int DryEvaporation(Tile t)=>S.Dry is {Rule:>0,Stage:>0} d&&t.Crop!=""&&!t.Ready&&Outdoors(t)?  // ↳ DryEvaporation liefert je nach S.Dry is {Rule:>0… entweder d.ExtraEvaporatio… oder 0
        d.ExtraEvaporation(Atlas.Profiles.TryGetValue(t.Crop,out var plant)?plant.Root:1):0;  // ↳ Ruft d.ExtraEvaporation auf
    bool DryStress(Tile t)=>S.Dry is {Rule:>0,Stage:>0}&&!t.Ready&&Outdoors(t);  // ↳ DryStress liefert S.Dry is {Rule:>0,Stage:>0}&&!t…
    public (int Missing,int Grade) DryToll(Tile t)=>History(t) is {Thirst:>0} r&&S.Dry is {Rule:>0} d?d.Toll(StressNights(t,r.Thirst)):(0,0);  // ↳ DryToll liefert je nach History(t) is {Thirst:>0}… entweder d.Toll(StressNigh… oder (0,0)
    // Tatsächlich fehlende Stück: Das letzte Stück einer Ernte bleibt immer erhalten.
    public int DryLoss(Tile t)=>TollLoss(t,0,DryToll(t).Missing);  // ↳ DryLoss liefert TollLoss(t,0,DryToll(t).Missing)

    public int Trust(int id)=>id is >=2 and <=5?S.Dry?.Trust[id-2]??0:0;  // ↳ Trust liefert je nach id is >=2 and <=5 entweder S.Dry?.Trust[id-2… oder 0
    public int TrustBonus(int id)=>ChainRules?Trust(id):0;  // ↳ TrustBonus liefert je nach ChainRules entweder Trust(id) oder 0
    public static string TrustName(int trust)=>trust switch{  // ↳ TrustName liefert den passenden Fall für trust
        <=-5=>"verstimmt",<0=>"abgekühlt",<3=>"neutral",<7=>"verbunden",_=>"eng verbunden"};  // ↳ Für <=-5 gilt "verstimmt"
    public int StandCeiling(int buyer,string good)=>TasteCeiling(buyer,good)+MemoryBound;  // ↳ Höchste gültige Gebotsgrenze, mit festem Spielraum für Erinnerungen, damit Zusagen über Mitternacht gültig bleiben (BP-083.05).
    internal int TasteCeiling(int buyer,string good)=>StandPricing.AgreementCap(Favorite(buyer,good))+LoyaltyBound(buyer)+SealBound(good)+FocusBound(good);  // ↳ Bisherige Grenze, bis zu der der Geschmack einer eigenen Linie das Gebot hebt.
    // Stufe und Treueaufschlag aus dem Kundenbuch der Hofchronik, leer bei Laufkundschaft.
    string Patronage(int id)=>PatronOf(id)?.Tier(F.Day) is int tier and >0?$", {Patron.Names[tier]} +{Loyalty(id)} %":"";  // ↳ Patronage liefert je nach PatronOf(id)?.Tier(F.Day)… entweder $", {Patron.Names… oder ""
    // Stimmung eines Haushalts am heutigen Tag. Sie erklärt, wohin sich das Vertrauen bewegt.
    public string Mood(int id)  // ↳ Definiert Mood mit Rückgabetyp string
    {  // ↳ Beginn von Mood
        if(id is <2 or >5)return "";  // ↳ Liefert "", falls id is <2 or >5
        var d=S.Dry;  // ↳ Initialisiert d mit S.Dry
        if(d==null||!ChainRules||!TightSupply)return "ausgeglichen";  // ↳ Liefert "ausgeglichen", falls d==null||!ChainRules||!TightSupply
        if(d.Served[id-2]>0)return d.Graded[id-2]<0?"versorgt, aber unzufrieden mit der Güte":d.Graded[id-2]>0?"begeistert von deiner Ware":"dankbar für deine Lieferung";  // ↳ Liefert je nach d.Graded[id-2]<0 entweder "versorgt, aber… oder d.Graded[id-2…, falls d.Served[id-2]>0
        return Pantry(id)>0?"angespannt, hat noch Vorrat":d.Trust[id-2]>Grudge?(d.Trust[id-2]>0?"enttäuscht, wartet auf deine Ware":"verärgert, wartet auf Ware"):"sucht Ware";  // ↳ Liefert je nach Pantry(id)>0 entweder "angespannt, hat… oder d.Trust[id-2…
    }  // ↳ Ende von Mood
    void NoteServed(int id,int units,int grade)  // ↳ Definiert die Aktion NoteServed
    {  // ↳ Beginn von NoteServed
        if(id is <2 or >5||units<=0||!ChainRules)return;  // ↳ Beendet den Aufruf, falls id is <2 or >5||units<=0||!ChainRules
        var d=S.Dry??=new();  // ↳ Initialisiert d mit S.Dry??=new()
        d.Served[id-2]=Math.Min(DryLedger.Counter,d.Served[id-2]+units);  // ↳ Setzt d.Served[id-2] auf den kleineren Wert aus (DryLedger.Counter,d.Served[id-2]+units)
        d.Graded[id-2]=Math.Clamp(d.Graded[id-2]+units*(grade-1),-d.Served[id-2],d.Served[id-2]);  // ↳ Setzt d.Graded[id-2] auf den begrenzten Wert aus (d.Graded[id-2]+units*(grade-1),-d.Served…
    }  // ↳ Ende von NoteServed

    static decimal Average(IEnumerable<Report> days)  // ↳ Definiert Average mit Rückgabetyp decimal
    {  // ↳ Beginn von Average
        var list=days.ToList();  // ↳ Initialisiert list mit eine Liste aus days
        return list.Count==0?0:Euro.Round(list.Sum(x=>x.Profit)/list.Count);  // ↳ Liefert je nach list.Count==0 entweder 0 oder Euro.Round(list…
    }  // ↳ Ende von Average
    // Durchschnittliches Tagesergebnis in der Trockenzeit und in der Woche davor.
    public (decimal Before,decimal During,int Count) DryResult()  // ↳ Definiert DryResult mit Rückgabetyp (decimal Before,decimal During,int Count)
    {  // ↳ Beginn von DryResult
        int days=DryDays;  // ↳ Initialisiert days mit DryDays
        if(days<DryLedger.Spell)return (0,0,0);  // ↳ Liefert (0,0,0), falls days<DryLedger.Spell
        int start=F.Day-days+1;  // ↳ Initialisiert start mit F.Day-days+1
        var during=F.Reports.Where(r=>r.Day>=start).ToList();  // ↳ Initialisiert during mit eine Liste aus F.Reports.Where(r=>r.Day>=start)
        return (Average(F.Reports.Where(r=>r.Day<start).TakeLast(7)),Average(during),during.Count);  // ↳ Liefert (Average(F.Reports.Where(r=>r.Day<start)…
    }  // ↳ Ende von DryResult

    // Einmal je Tagesabschluss, nach dem Wetterwechsel und vor der Preisänderung des Berichts.
    void DryDawn(Report report)  // ↳ Definiert die Aktion DryDawn
    {  // ↳ Beginn von DryDawn
        var d=S.Dry??=new();  // ↳ Initialisiert d mit S.Dry??=new()
        d.SupplyRule=null;  // ↳ Setzt d.SupplyRule auf null
        bool wet=F.Weather is "rain" or "snow";  // ↳ Initialisiert wet mit F.Weather is "rain" or "snow"
        int before=d.Stage;  // ↳ Initialisiert before mit d.Stage
        var events=report.Log.Events;  // ↳ Initialisiert events mit report.Log.Events
        if(wet){  // ↳ Führt den Zweig aus, wenn wet
            if(d.Peak>=2&&d.Days>=DryLedger.Drought){  // ↳ Führt den Zweig aus, wenn d.Peak>=2&&d.Days>=DryLedger.Drought
                int start=F.Day-d.Days;  // ↳ Initialisiert start mit F.Day-d.Days
                d.Past.Insert(0,new(start,d.Days,d.Peak,d.Low,d.Top,d.Paid,d.Thirst,  // ↳ Ruft d.Past.Insert auf
                    Average(F.Reports.Where(r=>r.Day<start).TakeLast(7)),  // ↳ Übergibt Average(F.Reports.Where(r=>r.Day<start)…
                    Average(F.Reports.Where(r=>r.Day>=start).Append(report))));  // ↳ Übergibt Average(F.Reports.Where(r=>r.Day>=start)…
                if(d.Past.Count>DryLedger.Records)d.Past.RemoveAt(DryLedger.Records);  // ↳ Ruft d.Past.RemoveAt mit DryLedger.Records auf, falls d.Past.Count>DryLedger.Records
            }  // ↳ Ende von Bedingung d.Peak>=2&&d.Days>=DryLedger…
            if(before>0)events.Add($"{(F.Weather=="rain"?"Regen":"Schnee")} beendet {(before==1?"die trockenen Tage":before==2?"die Trockenperiode":"die Dürre")} nach {d.Days} Tagen."+  // ↳ Ergänzt $"{(F.Weather=="rain"?"Regen":"S… in events, falls before>0
                (d.Rule>0&&(d.Table<100||d.Shortage>0)?" Grundwasser und Marktangebot erholen sich erst in den nächsten Tagen.":""));  // ↳ Ergänzt die Argumente von events.Add
            d.Days=0;  // ↳ Setzt d.Days auf 0
            d.Table=Math.Min(100,d.Table+(F.Weather=="rain"?12:6));  // ↳ Setzt d.Table auf den kleineren Wert aus (100,d.Table+(F.Weather=="rain"?12:6))
        }else{  // ↳ Ende von Bedingung wet
            d.Days=Math.Min(d.Days+1,F.Day);  // ↳ Setzt d.Days auf den kleineren Wert aus (d.Days+1,F.Day)
            int stage=d.Stage;  // ↳ Initialisiert stage mit d.Stage
            if(d.Days==DryLedger.Spell){d.Peak=0;d.Low=d.Table;d.Top=d.Shortage;d.Thirst=0;d.Paid=0;}  // ↳ Führt den Zweig aus, wenn d.Days==DryLedger.Spell
            if(stage>0)d.Table=Math.Max(DryLedger.Floor,d.Table-2*stage-(F.Season==1?1:F.Season==3?-1:0));  // ↳ Setzt d.Table auf den größeren Wert aus (DryLedger.Floor,d.Table-2*stage-(F.Season…, falls stage>0
            if(stage>before)events.Add(d.Rule==0?$"{DryStageName(stage)} · seit {d.Days} Tagen kein Niederschlag.":stage switch{  // ↳ Ergänzt d.Rule==0?$"{DryStageName(stage… in events, falls stage>before
                1=>$"Seit {d.Days} Tagen kein Niederschlag. Der Boden trocknet schneller aus, das Grundwasser beginnt zu sinken.",  // ↳ Für 1 gilt $"Seit {d.Days} Tagen kein Niederschlag.…
                2=>$"Trockenperiode · Tag {d.Days} ohne Niederschlag. Der Brunnen liefert weniger, im Tal wird die Ernte knapper.",  // ↳ Für 2 gilt $"Trockenperiode · Tag {d.Days} ohne…
                _=>$"Dürre · Tag {d.Days} ohne Niederschlag. Wasser ist knapp, die Preise für frische Ware steigen deutlich."});  // ↳ Für _ gilt $"Dürre · Tag {d.Days} ohne Niederschlag.…
        }  // ↳ Ende von Alternativzweig
        int now=d.Stage;  // ↳ Initialisiert now mit d.Stage
        d.Shortage=d.Rule>0&&now>=2?Math.Min(Math.Max(d.Limit,d.Shortage),d.Shortage+d.Rule*now):Math.Max(0,d.Shortage-3);  // ↳ Setzt d.Shortage auf je nach d.Rule>0&&now>=2 entweder Math.Min(Math.Max… oder Math.Max(0,d…
        if(d.Shortage>d.Limit)d.Shortage=Math.Max(d.Limit,d.Shortage-3);  // ↳ Setzt d.Shortage auf den größeren Wert aus (d.Limit,d.Shortage-3), falls d.Shortage>d.Limit
        WetDawn(report);  // ↳ Ruft WetDawn mit report auf
        FrostDawn(report);  // ↳ Ruft FrostDawn mit report auf
        EventDawn();  // ↳ Nachfrage am Termintag des Dorfkalenders, nach der Nachfrageregel des Kerns (BP-088.01).
        // Das Vertrauen folgt der gesamten Lücke im Tal, gleich ob Trockenheit, Nässe oder Frost sie verursacht.
        bool active=ChainRules,tight=TightSupply;  // ↳ Legt active, tight vom Typ bool an
        int grudge=Grudge;  // ↳ Initialisiert grudge mit Grudge
        for(int i=0;i<4;i++){  // ↳ Wiederholt den Schritt, solange i<4
            int trust=d.Trust[i];  // ↳ Initialisiert trust mit d.Trust[i]
            if(active&&tight){  // ↳ Führt den Zweig aus, wenn active&&tight
                if(d.Served[i]>0)trust+=1+Math.Sign(d.Graded[i]);  // ↳ Ergänzt trust um 1+Math.Sign(d.Graded[i]), falls d.Served[i]>0
                else if(trust>grudge&&Pantry(i+2)==0)trust--;  // ↳ Sonst gilt die Bedingung trust>grudge&&Pantry(i+2)==0
            }else if(active&&trust!=0&&F.Day%5==0)trust-=Math.Sign(trust);  // ↳ Ende von Bedingung active&&tight
            d.Trust[i]=Math.Clamp(trust,-DryLedger.TrustLimit,DryLedger.TrustLimit);  // ↳ Setzt d.Trust[i] auf den begrenzten Wert aus (trust,-DryLedger.TrustLimit,DryLedger…
            d.Served[i]=d.Graded[i]=0;  // ↳ Setzt d.Served[i] auf d.Graded[i]=0
        }  // ↳ Ende von Zählschleife
        if(d.Days>=DryLedger.Spell){  // ↳ Führt den Zweig aus, wenn d.Days>=DryLedger.Spell
            d.Peak=Math.Max(d.Peak,now);d.Low=Math.Min(d.Low,d.Table);d.Top=Math.Max(d.Top,d.Shortage);  // ↳ Setzt d.Peak auf den größeren Wert aus (d.Peak,now)
        }  // ↳ Ende von Bedingung d.Days>=DryLedger.Spell
        d.Bought=0;  // ↳ Setzt d.Bought auf 0
    }  // ↳ Ende von DryDawn
    // Nach Irrigation.Dawn: Der Brunnen füllt sich nur bis zur heutigen Ergiebigkeit.
    void DryWell()  // ↳ Definiert die Aktion DryWell
    {  // ↳ Beginn von DryWell
        if(S.Dry is not {} d)return;  // ↳ Beendet den Aufruf, falls S.Dry is not {} d
        d.Bought=0;  // ↳ Setzt d.Bought auf 0
        if(d.Well<S.Water.Well)S.Water.Well=d.Well;  // ↳ Setzt S.Water.Well auf d.Well, falls d.Well<S.Water.Well
    }  // ↳ Ende von DryWell

    // Vorschau und Buchung rechnen mit derselben Funktion. Geliefert wird höchstens die Menge,
    // die dem Brunnen heute gegenüber einem normalen Tag fehlt.
    public WaterDelivery WaterOffer(int litres)  // ↳ Definiert WaterOffer mit Rückgabetyp WaterDelivery
    {  // ↳ Beginn von WaterOffer
        var d=S.Dry;  // ↳ Initialisiert d mit S.Dry
        decimal rate=d?.Rate??0;  // ↳ Initialisiert rate mit d?.Rate oder ersatzweise 0
        int room=d==null||d.Rule==0?0:(int)Math.Min(DryLedger.Quota-d.Well-d.Bought,decimal.Floor(DryLedger.Quota-S.Water.Well));  // ↳ Initialisiert room mit je nach d==null||d.Rule==0 entweder 0 oder (int)Math.Min…
        room=Math.Max(0,room);  // ↳ Setzt room auf den größeren Wert aus (0,room)
        decimal cost=Euro.Round(Math.Max(0,litres)*rate);  // ↳ Initialisiert cost mit den gerundeten Wert aus (Math.Max(0,litres)*rate)
        string reason=d is {Rule:0}?"Bei ausgeschalteten Trockenperioden gibt es keine Wasserlieferung.":  // ↳ Initialisiert reason mit je nach d is {Rule:0} entweder "Bei ausgeschalte… oder d==null||d.Yield>…
            d==null||d.Yield>=100?"Der Brunnen liefert heute die volle Menge.":  // ↳ Verknüpft die Teilausdrücke mit ||
            litres<1?"Mindestens einen Liter bestellen.":  // ↳ Verknüpft die Teilausdrücke mit <
            room==0?(d.Bought>0?"Die heutige Fehlmenge ist bereits geliefert.":"Im Brunnen ist kein Platz für eine Lieferung."):  // ↳ Verknüpft die Teilausdrücke mit ==
            litres>room?$"Heute sind höchstens {room} l lieferbar.":  // ↳ Verknüpft die Teilausdrücke mit >
            F.Money<cost?$"Für die Lieferung fehlen {Euro.Show(cost-F.Money)}.":  // ↳ Verknüpft die Teilausdrücke mit <
            !WaterBudget(cost)?"Der heutige Buchungsrahmen ist ausgeschöpft.":"";  // ↳ Ergänzt den Wert für reason
        return new(litres,rate,cost,room,reason){Day=F.Day,Revision=Revision,Well=S.Water.Well,Cash=F.Money};  // ↳ Liefert eine neue Instanz mit (litres,rate,cost,room,reason)
    }  // ↳ Ende von WaterOffer
    public Result OrderWater(int litres)=>ConfirmWaterDelivery(WaterOffer(litres));  // ↳ OrderWater liefert ConfirmWaterDelivery(WaterOffer(litres))

    public Result ConfirmWaterDelivery(WaterDelivery quote)  // ↳ Definiert ConfirmWaterDelivery mit Rückgabetyp Result
    {  // ↳ Beginn von ConfirmWaterDelivery
        if(quote==null)return No("Wähle die Wassermenge erneut.");  // ↳ Meldet die Ablehnung „Wähle die Wassermenge erneut.“, falls quote==null
        int litres=quote.Litres;  // ↳ Initialisiert litres mit quote.Litres
        var offer=WaterOffer(litres);  // ↳ Initialisiert offer mit WaterOffer(litres)
        if(offer!=quote)return No("Der Vorrat oder das Angebot hat sich geändert. Prüfe die Menge erneut.");  // ↳ Ruft No auf, falls offer!=quote
        if(!offer.Ok)return No(offer.Reason);  // ↳ Ruft No mit offer.Reason auf, falls !offer.Ok
        var d=S.Dry!;  // ↳ Initialisiert d mit S.Dry!
        Pay("Wasserlieferung",offer.Cost);  // ↳ Ruft Pay auf
        S.Water.Well+=litres;  // ↳ Ergänzt S.Water.Well um litres
        d.Bought+=litres;  // ↳ Ergänzt d.Bought um litres
        d.Paid=Math.Min(1_000_000_000m,d.Paid+offer.Cost);  // ↳ Setzt d.Paid auf den kleineren Wert aus (1_000_000_000m,d.Paid+offer.Cost)
        Revision++;  // ↳ Erhöht Revision um eins
        return Yes($"{litres} l Wasser in den Brunnen geliefert   ·   −{Euro.Show(offer.Cost)}");  // ↳ Ruft Yes auf
    }  // ↳ Ende von ConfirmWaterDelivery

    // Kurzfassung für Talbote, Hofpost und lokale Assistenz. Leer, solange nichts auffällt.
    public string DryHeadline()  // ↳ Definiert DryHeadline mit Rückgabetyp string
    {  // ↳ Beginn von DryHeadline
        if(S.Dry is not {} d)return "";  // ↳ Liefert "", falls S.Dry is not {} d
        int stage=d.Stage;  // ↳ Initialisiert stage mit d.Stage
        if(stage==0&&!DryAftermath)return "";  // ↳ Liefert "", falls stage==0&&!DryAftermath
        string head=stage>0?$"{DryStageName(stage)} · Tag {d.Days} ohne Niederschlag":"Nach der Trockenheit";  // ↳ Initialisiert head mit je nach stage>0 entweder $"{DryStageName… oder "Nach der…
        if(d.Rule==0)return stage>0?head:"";  // ↳ Liefert je nach stage>0 entweder head oder "", falls d.Rule==0
        string well=d.Yield<100?$" · Brunnen {d.Well} von {DryLedger.Quota} l":"";  // ↳ Initialisiert well mit je nach d.Yield<100 entweder $" · Brunnen {d… oder ""
        string market=d.Gap>0?$" · Angebot im Tal {100-d.Gap} %":"";  // ↳ Initialisiert market mit je nach d.Gap>0 entweder $" · Angebot im… oder ""
        return head+well+market;  // ↳ Liefert head+well+market
    }  // ↳ Ende von DryHeadline
    // Nur an dem Tag, an dem eine Stufe beginnt oder der Niederschlag sie beendet.
    string? DryNotice()  // ↳ Definiert DryNotice mit Rückgabetyp string?
    {  // ↳ Beginn von DryNotice
        if(S.Dry is not {} d||d.Rule==0)return null;  // ↳ Liefert null, falls S.Dry is not {} d||d.Rule==0
        return d.Days switch{  // ↳ Liefert den passenden Fall für d.Days
            DryLedger.Spell=>"Trockene Tage · Beete trocknen schneller aus. Prüfe Gießplan und Wasservorrat.",  // ↳ Für DryLedger.Spell gilt "Trockene Tage · Beete trocknen schneller…
            DryLedger.Drought=>$"Trockenperiode · Der Brunnen liefert heute {d.Well} von {DryLedger.Quota} l. Flachwurzler zuerst gießen.",  // ↳ Für DryLedger.Drought gilt $"Trockenperiode · Der Brunnen liefert…
            DryLedger.Severe=>"Dürre · Wasser ist knapp und frische Ware im Tal gefragt. Prüfe Wasserlieferung und Verkauf.",  // ↳ Für DryLedger.Severe gilt "Dürre · Wasser ist knapp und frische Ware…
            _=>null  // ↳ Für _ gilt null
        };  // ↳ Ende von DryNotice
    }  // ↳ Ende von DryNotice

    public IReadOnlyList<CausalChain> Chains()=>[DroughtChain(),WetChain(),FrostChain(),HeatChain(),DownpourChain()];  // ↳ Chains liefert [DroughtChain(),WetChain(),FrostChain()…

    // Die zwölf Glieder in der Reihenfolge ihrer Wirkung. Alle Werte stammen aus dem laufenden Spielstand.
    public CausalChain DroughtChain()  // ↳ Definiert DroughtChain mit Rückgabetyp CausalChain
    {  // ↳ Beginn von DroughtChain
        var d=S.Dry;  // ↳ Initialisiert d mit S.Dry
        int rule=DryRule,stage=DryStage,days=DryDays,gap=DryGap;  // ↳ Legt rule, stage, days, gap vom Typ int an
        bool on=rule>0;  // ↳ Initialisiert on mit rule>0
        var beds=F.Tiles.Where(t=>t.Crop!=""&&Outdoors(t)).ToList();  // ↳ Initialisiert beds mit eine Liste aus F.Tiles.Where(t=>t.Crop!=""&&Outdoors(t))
        var growing=beds.Where(t=>!t.Ready).ToList();  // ↳ Initialisiert growing mit eine Liste aus beds.Where(t=>!t.Ready)
        int dryNow=growing.Count(t=>!Game.Wet(t));  // ↳ Initialisiert dryNow mit growing.Count(t=>!Game.Wet(t))
        var (need,supply)=WaterBalance;  // ↳ Setzt var (need,supply) auf WaterBalance
        int extraShallow=d?.ExtraEvaporation(1)??0,extraDeep=d?.ExtraEvaporation(3)??0;  // ↳ Legt extraShallow, extraDeep vom Typ int an
        var tolls=beds.Select(t=>(Bed:t,Toll:DryToll(t),Thirst:History(t)?.Thirst??0)).ToList();  // ↳ Initialisiert tolls mit eine Liste aus beds.Select(t=>(Bed:t,Toll:DryToll(t)…
        int stressed=tolls.Count(x=>x.Thirst>0),worse=tolls.Count(x=>x.Toll.Grade<0),fewer=beds.Sum(DryLoss),paused=tolls.Sum(x=>x.Thirst);  // ↳ Legt stressed, worse, fewer, paused vom Typ int an
        var result=DryResult();  // ↳ Initialisiert result mit DryResult()
        var offer=WaterOffer(1);  // ↳ Initialisiert offer mit WaterOffer(1)
        string off="Regel „Trockenperioden“ ist aus. Der Verlauf wird gezählt, hat aber keine Folgen.";  // ↳ Initialisiert off mit "Regel „Trockenperioden“ ist aus. Der…
        List<ChainLink> links=[];  // ↳ Initialisiert links mit []

        links.Add(new("weather","Längere Trockenperiode",  // ↳ Ergänzt new("weather","Längere… in links
            days>0?$"Tag {days} ohne Niederschlag · {DryStageName(stage)}":F.Weather is "rain" or "snow"?"Heute Niederschlag":"Noch kein trockener Tag gezählt",stage,  // ↳ Übergibt days>0?$"Tag {days} ohne Niederschlag ·…
            $"Jeder Tag ohne Regen oder Schnee zählt. Ab {DryLedger.Spell} Tagen gelten trockene Tage, ab {DryLedger.Drought} eine Trockenperiode, ab {DryLedger.Severe} Dürre.",  // ↳ Übergibt $"Jeder Tag ohne Regen oder Schnee zählt.…
            F.Forecast is "rain" or "snow"?"Für morgen ist Niederschlag angesagt. Dann beginnt die Erholung.":"Für morgen ist kein Niederschlag angesagt. Plane das Gießen für morgen mit ein.",  // ↳ Übergibt F.Forecast is "rain" or "snow"?"Für morgen…
            "paper",days==1?"1 Tag":$"{days} Tage"));  // ↳ Übergibt "paper"

        int yield=WellYield;  // ↳ Initialisiert yield mit WellYield
        links.Add(new("store","Sinkender Wasservorrat",  // ↳ Ergänzt new("store","Sinkender… in links
            on?$"Grundwasser {Groundwater} % · Brunnen {WellAtDawn} von {DryLedger.Quota} l am Morgen":$"Grundwasser {Groundwater} % · Brunnen unverändert",  // ↳ Übergibt on?$"Grundwasser {Groundwater} % · Brunnen…
            !on||yield>=100?0:yield>=90?1:yield>=75?2:3,  // ↳ Übergibt !on||yield>=100?0:yield>=90?1:yield>…
            on?"In trockenen Phasen sinkt das Grundwasser täglich, in Trockenperiode und Dürre schneller. Regen füllt es in Schritten wieder auf.":off,  // ↳ Übergibt on?"In trockenen Phasen sinkt das…
            Pump==null?"Eine Regenstation sammelt an Regentagen 24 l und überbrückt trockene Tage.":  // ↳ Übergibt Pump==null?"Eine Regenstation sammelt an…
                $"In der Regentonne stehen {Measures.Show(S.Water.Reserve,Unit.Litre)}. Fülle sie vor einer Trockenphase aus der Kanne auf.",  // ↳ Ergänzt die Argumente von links.Add
            Pump==null?"build_pump":"station",$"{WellAtDawn} von {DryLedger.Quota} l"));  // ↳ Übergibt Pump==null?"build_pump":"station"

        links.Add(new("evaporation","Höhere Verdunstung",  // ↳ Ergänzt new("evaporation","Höhere… in links
            on&&stage>0?$"+{Measures.Show(extraShallow/10m,Unit.Litre)} je Beet und Tag bei Flachwurzlern · +{Measures.Show(extraDeep/10m,Unit.Litre)} bei Tiefwurzlern":"Kein Zusatzverbrauch",  // ↳ Übergibt on&&stage>0?$"+{Measures.Show…
            on?stage:0,  // ↳ Übergibt on?stage:0
            on?"Trockene Luft entzieht dem Freiland zusätzlich Wasser. Flach wurzelnde Kulturen verlieren am meisten, unter Glas bleibt der Verbrauch gleich.":off,  // ↳ Übergibt on?"Trockene Luft entzieht dem Freiland…
            "Tief wurzelnde Kulturen wie Karotte, Tomate oder Rote Bete kommen mit weniger Wasser durch eine Trockenphase.",  // ↳ Übergibt "Tief wurzelnde Kulturen wie Karotte,…
            "book","+"+Measures.Show(on?extraShallow/10m:0,Unit.Litre)));  // ↳ Übergibt "book"

        links.Add(new("cost","Steigende Bewässerungskosten",  // ↳ Ergänzt new("cost","Steigende… in links
            $"Bedarf jetzt {Measures.Show(need,Unit.Litre)} · verfügbar {Measures.Show(supply,Unit.Litre)}"+  // ↳ Übergibt $"Bedarf jetzt {Measures.Show(need,Unit…
                (on&&yield<100?$" · Lieferung {Euro.Show(offer.Rate)} je l":"")+(WaterPaid>0?$" · bisher {Euro.Show(WaterPaid)}":""),  // ↳ Ergänzt die Argumente von links.Add
            !on?0:need>supply&&(stage>0||yield<100)?3:WaterPaid>0&&(stage>0||DryAftermath)?2:stage>0?1:0,  // ↳ Übergibt !on?0:need>supply&&(stage>0||yield<100…
            on?"Mehr Verdunstung und ein schwächerer Brunnen bedeuten mehr Gießgänge. Fehlendes Wasser kannst du gegen Geld liefern lassen. Je länger die Trockenheit, desto teurer der Liter.":off,  // ↳ Übergibt on?"Mehr Verdunstung und ein schwächerer…
            offer.Room>0?$"Heute sind bis zu {offer.Room} l Lieferung in den Brunnen möglich.":"Gieße zuerst die Beete mit dem höchsten Erlös. Ein Liter aus der Lieferung kostet mehr als einer aus dem Brunnen.",  // ↳ Übergibt offer.Room>0?$"Heute sind bis zu {offer…
            "delivery",on&&yield<100?$"{Euro.Show(offer.Rate)} je l":WaterPaid>0?Euro.Show(WaterPaid):"ohne Aufpreis"));  // ↳ Übergibt "delivery"

        links.Add(new("stress","Pflanzenstress",  // ↳ Ergänzt new("stress","Pflanzenstress",… in links
            growing.Count==0?"Keine wachsende Kultur im Freiland":$"{dryNow} von {growing.Count} Beeten jetzt zu trocken · {stressed} mit Trockenstress",  // ↳ Übergibt growing.Count==0?"Keine wachsende Kultur…
            !on?0:stressed==0&&dryNow==0?0:stressed==0?1:stressed*2<Math.Max(1,beds.Count)?2:3,  // ↳ Übergibt !on?0:stressed==0&&dryNow==0?0:stressed=…
            on?"Bleibt ein Freilandbeet in einer trockenen Phase über Nacht unter seinem Wasserbedarf, zählt die Kultur einen Tag Trockenstress. Die Tage bleiben bis zur Ernte dieser Runde bestehen.":off,  // ↳ Übergibt on?"Bleibt ein Freilandbeet in einer…
            dryNow>0?"Gieße die trockenen Beete vor Mitternacht. Dann entsteht heute kein weiterer Stresstag.":"Alle wachsenden Freilandbeete sind für heute versorgt.",  // ↳ Übergibt dryNow>0?"Gieße die trockenen Beete vor…
            "water",stressed==1?"1 Beet":$"{stressed} Beete"));  // ↳ Übergibt "water"

        links.Add(new("grade","Geringere Erntequalität",  // ↳ Ergänzt new("grade","Geringere… in links
            worse==0?"Keine Güte betroffen":worse==1?"1 Beet eine Güteklasse niedriger":$"{worse} Beete eine Güteklasse niedriger",  // ↳ Übergibt worse==0?"Keine Güte betroffen":worse=…
            worse==0?0:worse*2<Math.Max(1,beds.Count)?2:3,  // ↳ Übergibt worse==0?0:worse*2<Math.Max(1,beds.Count…
            on?$"Ab {(rule==1?3:rule==2?2:1)} Tagen Trockenstress verliert die Ernte dieser Runde eine Güteklasse. Ware geringerer Güte bringt 20 % weniger als Standardware."+  // ↳ Übergibt on?$"Ab {(rule==1?3:rule==2?2:1)} Tagen…
                (LinesDiffer?" Robuste eigene Linien vertragen ein bis zwei Tage mehr, die empfindlichsten einen weniger.":""):off,  // ↳ Ergänzt die Argumente von links.Add
            "Im Pflanzenverlauf siehst du die Stresstage jeder Kultur. Die nächste Runde beginnt wieder ohne Stresstage.",  // ↳ Übergibt "Im Pflanzenverlauf siehst du die…
            "nature",worse==1?"1 Beet":$"{worse} Beete"));  // ↳ Übergibt "nature"

        links.Add(new("yield","Geringere Erntemenge",  // ↳ Ergänzt new("yield","Geringere… in links
            (paused==0?"Kein Wachstumstag verloren":paused==1?"1 Wachstumstag verloren":$"{paused} Wachstumstage verloren")+(fewer>0?$" · {fewer} Stück weniger erwartet":"")+(d is {Lost:>0}?$" · bisher {d.Lost} Stück eingebüßt":""),  // ↳ Übergibt (paused==0?"Kein Wachstumstag…
            !on?0:fewer>0?3:paused>0?2:0,  // ↳ Übergibt !on?0:fewer>0?3:paused>0?2:0
            on?$"Ein Beet unter seinem Wasserbedarf wächst in dieser Nacht nicht. Jede Stressnacht verschiebt die Ernte um einen Tag. Kulturen mit mehreren Stück je Ernte verlieren ab {(rule==1?5:rule==2?3:2)} Stresstagen zusätzlich einzelne Stück. Bei lebenden Pflanzen bleibt ein Stück."+  // ↳ Ein vollständiger Verlust ist nur nach ausdrücklicher Freigabe am letzten Trieb möglich.
                (LinesDiffer?" Bei eigenen Linien verschiebt die Widerstandskraft auch diese Schwelle.":""):off,  // ↳ Ergänzt die Argumente von links.Add
            "Reicht das Wasser nicht für alle, versorge wenige Beete vollständig statt alle nur halb.",  // ↳ Übergibt "Reicht das Wasser nicht für alle,…
            "nature",fewer>0?$"−{fewer} Stück":paused==1?"1 Tag":$"{paused} Tage"));  // ↳ Übergibt "nature"

        links.Add(new("supply","Sinkendes Marktangebot",  // ↳ Ergänzt new("supply","Sinkendes… in links
            on?$"Angebot im Tal {100-gap} % des Üblichen":"Angebot unverändert",  // ↳ Übergibt on?$"Angebot im Tal {100-gap} % des…
            gap==0?0:gap<10?1:gap<25?2:3,  // ↳ Übergibt gap==0?0:gap<10?1:gap<25?2:3
            on?"Ab einer Trockenperiode ernten auch die anderen Höfe im Tal weniger. Das Angebot sinkt täglich und erholt sich nach dem Regen nur langsam.":off,  // ↳ Übergibt on?"Ab einer Trockenperiode ernten auch…
            ScarceDemand?"Jeder Haushalt nimmt zurzeit ein Stück mehr pro Tag ab.":"Wer jetzt liefern kann, füllt eine Lücke, die andere Höfe hinterlassen.",  // ↳ Übergibt ScarceDemand?"Jeder Haushalt nimmt zurzeit…
            "buyers",$"{100-gap} %"));  // ↳ Übergibt "buyers"

        links.Add(PriceLink(on,off,"Der Tagespreis steigt mit der Lücke im Tal. Flachwurzler wie Salat, Radieschen oder Erdbeeren reagieren am stärksten, Tiefwurzler am schwächsten. Eingekochtes folgt seiner Zutat zur Hälfte.",  // ↳ Ergänzt PriceLink(on,off,"Der Tagespreis… in links
            "Der Aufschlag gilt an Markt, Hofstand und Haustür. Er sinkt nach dem Regen täglich. Lagerware lässt sich jetzt besser verkaufen als später."));  // ↳ Übergibt "Der Aufschlag gilt an Markt, Hofstand und…
        links.Add(MoodLink(off));  // ↳ Ergänzt MoodLink(off) in links

        links.Add(new("profit","Veränderte Rentabilität",  // ↳ Ergänzt new("profit","Veränderte… in links
            result.Count==0?(DryHistory.Count>0?$"Letzte Trockenzeit · {Euro.Show(DryHistory[0].During,true)} je Tag, davor {Euro.Show(DryHistory[0].Before,true)}":"Noch kein Vergleich"):  // ↳ Übergibt result.Count==0?(DryHistory…
                $"{Euro.Show(result.During,true)} je Tag seit Beginn · davor {Euro.Show(result.Before,true)}"+(WaterPaid>0?$" · Wasser {Euro.Show(WaterPaid)}":""),  // ↳ Verknüpft die Teilausdrücke mit +
            result.Count==0?0:result.During<result.Before?2:1,  // ↳ Übergibt result.Count==0?0:result.During<result…
            "Höhere Preise stehen gegen Wasserkosten, geringere Güte und fehlende Stück. Verglichen wird das durchschnittliche Tagesergebnis der Trockenzeit mit der Woche davor.",  // ↳ Übergibt "Höhere Preise stehen gegen Wasserkosten,…
            "Unter Einnahmen und Ausgaben findest du die Buchung „Wasserlieferung“ neben den Verkaufserlösen.",  // ↳ Übergibt "Unter Einnahmen und Ausgaben findest du…
            "history",result.Count>0?Euro.Show(result.During,true):DryHistory.Count>0?Euro.Show(DryHistory[0].During,true):"kein Vergleich"));  // ↳ Übergibt "history"

        links.Add(RelationsLink(off));  // ↳ Ergänzt RelationsLink(off) in links

        string state=!on?"Regel aus · Verlauf ohne Folgen":stage>0?$"{DryStageName(stage)} · Tag {days}":DryAftermath?"Erholung nach der Trockenheit":"Normale Witterung";  // ↳ Initialisiert state mit je nach !on entweder "Regel aus ·… oder stage>0?$"{DrySta…
        string summary=!on?off:stage==0&&!DryAftermath?  // ↳ Initialisiert summary mit je nach !on entweder off oder stage==0&&!DryAft…
            "Zurzeit wirkt keine Trockenheit. Die Kette beginnt nach vier Tagen ohne Niederschlag.":  // ↳ Ergänzt den Wert für summary
            DryHeadline()+".";  // ↳ Verknüpft die Teilausdrücke mit +
        return new("drought","Trockenheit",state,summary,on?stage:0,links);  // ↳ Liefert eine neue Instanz mit ("drought","Trockenheit",state,summary…
    }  // ↳ Ende von DroughtChain

    // Preise, Stimmung und Beziehungen gehören zu jeder Kette, weil die Knappheit im Tal eine Größe ist.
    ChainLink PriceLink(bool on,string off,string cause,string advice)  // ↳ Definiert PriceLink mit Rückgabetyp ChainLink
    {  // ↳ Beginn von PriceLink
        var prices=Content.Goods.Keys.Where(k=>Produce(k)&&Scarcity(k)>0).OrderByDescending(Scarcity)  // ↳ Initialisiert prices mit eine Liste aus Content.Goods.Keys.Where(k=>Produce(k…
            .ThenByDescending(k=>F.Stock(k,0)+F.Stock(k,1)+F.Stock(k,2)).ThenBy(k=>k,StringComparer.Ordinal).Take(3).ToList();  // ↳ Ergänzt die Argumente von Content.Goods.Keys.Where(k…
        int top=prices.Count==0?0:Scarcity(prices[0]);  // ↳ Initialisiert top mit je nach prices.Count==0 entweder 0 oder Scarcity(prices[0…
        return new("price","Steigende Marktpreise",  // ↳ Liefert eine neue Instanz mit ("price","Steigende Marktpreise", prices…
            prices.Count==0?"Kein Aufschlag":string.Join(" · ",prices.Select(k=>$"{Content.Goods[k].Name} +{Scarcity(k)} %")),  // ↳ Übergibt prices.Count==0?"Kein Aufschlag":string…
            top==0?0:top<10?1:top<25?2:3,on?cause:off,advice,"market",$"+{top} %");  // ↳ Übergibt top==0?0:top<10?1:top<25?2:3
    }  // ↳ Ende von PriceLink
    ChainLink MoodLink(string off)  // ↳ Definiert MoodLink mit Rückgabetyp ChainLink
    {  // ↳ Beginn von MoodLink
        bool on=ChainRules,tight=TightSupply;  // ↳ Legt on, tight vom Typ bool an
        var people=Buyers.Select(a=>(a.Name,a.Id,Mood:Mood(a.Id))).ToList();  // ↳ Initialisiert people mit eine Liste aus Buyers.Select(a=>(a.Name,a.Id,Mood:Mood(a…
        int served=S.Dry==null?0:S.Dry.Served.Count(n=>n>0),waiting=people.Count(p=>p.Mood.Contains("wartet",StringComparison.Ordinal)||p.Mood.StartsWith("sucht",StringComparison.Ordinal));  // ↳ Legt served, waiting vom Typ int an
        return new("mood","Veränderte Kundenzufriedenheit",  // ↳ Liefert eine neue Instanz mit ("mood","Veränderte Kundenzufriedenheit",…
            !on||!tight?"Haushalte ausgeglichen":$"{served} {(served==1?"Haushalt":"Haushalte")} heute beliefert · {waiting} {(waiting==1?"wartet":"warten")} auf Ware",  // ↳ Übergibt !on||!tight?"Haushalte…
            !on||!tight?0:waiting>=3?3:waiting>0?2:1,  // ↳ Übergibt !on||!tight?0:waiting>=3?3:waiting>0?2:1
            on?"Ist die Ware im Tal knapp, merken sich die Haushalte, wer sie beliefert. Jeder Tag mit Lieferung bringt einen Punkt Vertrauen, beste Güte einen zweiten. Ware geringer Güte bringt keinen."+(Grudge<0?" Wer leer ausgeht und keinen Vorrat mehr hat, verliert Vertrauen.":""):off,  // ↳ Übergibt on?"Ist die Ware im Tal knapp, merken sich…
            string.Join(" · ",people.Select(p=>$"{p.Name} {p.Mood}")),  // ↳ Übergibt string.Join(" · ",people.Select(p=>$"{p…
            "buyers",!on||!tight?"ausgeglichen":waiting==1?"1 wartet":waiting>1?$"{waiting} warten":$"{served} beliefert");  // ↳ Übergibt "buyers"
    }  // ↳ Ende von MoodLink
    ChainLink RelationsLink(string off)  // ↳ Definiert RelationsLink mit Rückgabetyp ChainLink
    {  // ↳ Beginn von RelationsLink
        bool on=ChainRules;  // ↳ Initialisiert on mit ChainRules
        var people=Buyers.Select(a=>(a.Name,a.Id)).ToList();  // ↳ Initialisiert people mit eine Liste aus Buyers.Select(a=>(a.Name,a.Id))
        int best=people.Count==0?0:people.Max(p=>Trust(p.Id)),worst=people.Count==0?0:people.Min(p=>Trust(p.Id));  // ↳ Legt best, worst vom Typ int an
        return new("relations","Veränderte Geschäftsbeziehungen",  // ↳ Liefert eine neue Instanz mit ("relations","Veränderte…
            on?string.Join(" · ",people.Select(p=>$"{p.Name} {TrustName(Trust(p.Id))}{(TrustBonus(p.Id)!=0?$" {TrustBonus(p.Id):+0;-0} %":"")}{Patronage(p.Id)}")):  // ↳ Übergibt on?string.Join(" · ",people.Select(p=>$"{p…
                string.Join(" · ",people.Where(p=>Patronage(p.Id)!="").Select(p=>p.Name+" "+Patronage(p.Id)[2..]).Prepend("Vertrauen ohne Wirkung")),  // ↳ Ruft string.Join auf
            !on?0:worst<=-5?3:worst<0?2:best>=3?1:0,  // ↳ Übergibt !on?0:worst<=-5?3:worst<0?2:best>=3?1:0
            (on?"Vertrauen verändert, wie viel ein Haushalt am Hofstand und an der Haustür zu zahlen bereit ist, um bis zu 10 % nach oben oder unten. Ohne neue Knappheit klingt es alle fünf Tage um einen Punkt ab.":off)+  // ↳ Übergibt (on?"Vertrauen verändert, wie viel ein…
                " Die Treue der Stammkunden aus der Hofchronik kommt hinzu.",  // ↳ Vervollständigt den Rückgabewert von RelationsLink
            "Beliefere in der nächsten Knappheit zuerst die Haushalte, die dir wichtig sind. Wer dir vertraut, bietet auch danach mehr.",  // ↳ Übergibt "Beliefere in der nächsten Knappheit…
            "buyers",!on?"ohne Wirkung":best==0&&worst==0?"neutral":worst==best?$"{best:+0;-0} %":$"{worst:+0;-0} bis {best:+0;-0} %");  // ↳ Übergibt "buyers"
    }  // ↳ Ende von RelationsLink
}  // ↳ Ende von Valley
