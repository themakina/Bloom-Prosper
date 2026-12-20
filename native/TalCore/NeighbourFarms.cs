using System.Text.Json.Serialization;  // ↳ Importiert System.Text.Json.Serialization
using Bloom;  // ↳ Importiert Bloom
using static Bloom.Result;  // ↳ Importiert Bloom.Result
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Bloom World. Three farms beyond the map grow one crop at a time and deliver to the
// regional market. They choose among their own in-season crops, the kernel fixes growth
// time, quantity and the bounded supply. Nothing here touches the farm's stock or cash.
public sealed record FarmPlan(string Crop,int Sown,int Due,int Units,bool Final=false)  // ↳ Definiert den Datensatz FarmPlan
{  // ↳ Beginn von FarmPlan
    internal bool Valid(int day)=>Crop!=null&&Valley.Content.Crop(Crop)&&Sown>=1&&Sown<=day&&Due>Sown&&Due-Sown<=40&&Units is >=1 and <=NeighbourFarm.MaxUnits;  // ↳ Valid liefert Crop!=null&&Valley.Content.Crop(Crop…
}  // ↳ Ende von FarmPlan
public sealed class NeighbourFarm  // ↳ Definiert die Klasse NeighbourFarm
{  // ↳ Beginn von NeighbourFarm
    public const int Count=3,MaxUnits=5;  // ↳ Legt Count, MaxUnits vom Typ int an
    public int Id,Deliveries,LastDay;  // ↳ Legt Id, Deliveries, LastDay vom Typ int an
    // Day of the last rest. Between two deliveries a farm rests one day at most, whoever decides.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Rest;  // ↳ Legt Rest vom Typ int an
    public long Units;  // ↳ Legt Units vom Typ long an
    public decimal Earned;  // ↳ Legt Earned vom Typ decimal an
    public string Last="";  // ↳ Initialisiert Last mit ""
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public FarmPlan? Plan;  // ↳ Legt Plan vom Typ FarmPlan? an
    internal static bool Valid(List<NeighbourFarm> farms,int day)=>farms is {Count:Count}&&  // ↳ Valid liefert farms is {Count:Count}&& farms.Select((f,i…
        farms.Select((f,i)=>f!=null&&f.Id==i&&f.Check(day)).All(ok=>ok);  // ↳ Ruft All mit ok=>ok auf
    // A delivery is booked at dawn before any decision, so a rest on that day came after it.
    [JsonIgnore] public bool Rested=>Rest>0&&Rest>=LastDay;  // ↳ Rested liefert Rest>0&&Rest>=LastDay
    bool Check(int day)=>(Plan==null||Plan.Valid(day)&&Plan.Sown>Rest)&&Rest>=0&&Rest<=day&&Deliveries is >=0 and <=1_000_000&&Units>=Deliveries&&Units<=(long)Deliveries*MaxUnits&&  // ↳ Check liefert (Plan==null||Plan.Valid(day)&&Plan…
        Euro.Valid(Earned)&&Earned>=0&&Earned<=Units*500&&Last!=null&&(Deliveries==0?Last==""&&LastDay==0:Valley.Content.Crop(Last)&&LastDay>=2&&LastDay<=day);  // ↳ Ruft Euro.Valid mit Earned auf
}  // ↳ Ende von NeighbourFarm

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    static readonly (string Name,string[] Crops)[] Estates=[  // ↳ Initialisiert Estates mit [ ("Hof Lindenau",["carrot","beet"…
        ("Hof Lindenau",["carrot","beet","radish","kohlrabi","kale","pumpkin","potato","onion","celery","broccoli","leek","parsnip","scorzonera"]),  // ↳ Hof Lindenau baut auch die Wintergemüse Lauch, Pastinake und Schwarzwurzel an.
        ("Gärtnerei Sonnenhang",["tomato","zucchini","bean","pea","basil","chive","sunflower","lavender","cucumber","watermelon","parsley","mint","paprika","chili","aubergine"]),  // ↳ Ergänzt das Feld Estates
        ("Bachwiesenhof",["lettuce","spinach","chard","berry","lambslettuce","fennel","garlic","broadbean","radicchio"])];  // ↳ Der Bachwiesenhof baut auch Radicchio an.
    public static string EstateName(int id)=>Estates[id].Name;  // ↳ EstateName liefert Estates[id].Name
    public IReadOnlyList<NeighbourFarm> Neighbours=>S.Intelligence?.Farms??(IReadOnlyList<NeighbourFarm>)Array.Empty<NeighbourFarm>();  // ↳ Neighbours liefert S.Intelligence?… oder ersatzweise (IReadOnlyList<Neigh…
    internal HashSet<string> NeighbourArrivals(int day)=>Neighbours.Where(f=>f.LastDay==day).Select(f=>f.Last).ToHashSet();  // ↳ NeighbourArrivals liefert Neighbours.Where(f=>f.LastDay==day).Select…
    // The farm that decides today: an idle one, or the one whose decision of this morning may still be revised.
    internal NeighbourFarm? Planner=>S.Intelligence?.Farms is {} farms?  // ↳ Planner liefert je nach S.Intelligence?.Farms is… entweder farms.FirstOrDefa… oder null
        farms.FirstOrDefault(f=>f.Plan is {Final:false} p&&p.Sown==F.Day)??farms.FirstOrDefault(f=>f.Plan==null&&f.Rest!=F.Day):null;  // ↳ Verknüpft die Teilausdrücke mit ??
    internal IReadOnlyList<(string Key,decimal Price,int Days)> SeasonChoices(NeighbourFarm farm){  // ↳ Definiert SeasonChoices mit Rückgabetyp IReadOnlyList<(string Key,decimal Price…
        var taken=Neighbours.Where(f=>f!=farm&&f.Plan!=null).Select(f=>f.Plan!.Crop).ToHashSet();  // ↳ Initialisiert taken mit Neighbours.Where(f=>f!=farm&&f.Plan!=null)…
        return Estates[farm.Id].Crops.Where(k=>Content.Crop(k)&&F.Market.ContainsKey(k)&&!taken.Contains(k)&&  // ↳ Liefert ein Array aus Estates[farm.Id].Crops.Where(k=>Content…
                Content.Goods[k].Season.Contains(F.Season))  // ↳ Sucht F.Season in Content.Goods[k].Season
            .Select(k=>(Key:k,Price:(F.Market[k].History.Count>0?F.Market[k].History[^1]:Content.Goods[k].Base)*(k==farm.Last?.85m:1),  // ↳ Ergänzt die Argumente von Estates[farm.Id].Crops.Where…
                Days:Content.Goods[k].Days+2))  // ↳ Übergibt Content.Goods[k].Days+2
            .OrderByDescending(x=>x.Price/x.Days).ThenBy(x=>x.Key,StringComparer.Ordinal).Take(3).ToArray();  // ↳ Ergänzt die Argumente von Estates[farm.Id].Crops.Where…
    }  // ↳ Ende von SeasonChoices
    int HarvestUnits(NeighbourFarm farm)=>3+(int)(Mix(S.Seed,F.Day*17+farm.Id*5+911)%3);  // ↳ HarvestUnits liefert 3+(int)(Mix(S.Seed,F.Day*17+farm.Id*5+911…
    internal Result PlanNeighbour(NeighbourFarm farm,string crop){  // ↳ Definiert PlanNeighbour mit Rückgabetyp Result
        bool again=farm.Plan is {} old&&old.Sown==F.Day;  // ↳ Initialisiert again mit farm.Plan is {} old&&old.Sown==F.Day
        if(farm.Plan!=null&&(!again||farm.Plan.Final))return No("Dieser Betrieb hat bereits entschieden.");  // ↳ Meldet die Ablehnung „Dieser Betrieb hat bereits entschieden.“, falls farm.Plan!=null&&(!again||farm.Plan…
        if(farm.Rest==F.Day)return No("Dieser Betrieb ruht heute.");  // ↳ Meldet die Ablehnung „Dieser Betrieb ruht heute.“, falls farm.Rest==F.Day
        if(crop==NeighbourSeason.Fallow){  // ↳ Führt den Zweig aus, wenn crop==NeighbourSeason.Fallow
            if(farm.Rested)return No("Nach einem Ruhetag wird bis zur nächsten Lieferung angebaut.");  // ↳ Ruft No auf, falls farm.Rested
            Revision++;  // ↳ Erhöht Revision um eins
            farm.Plan=null;farm.Rest=F.Day;  // ↳ Setzt farm.Plan auf null
            return Yes($"{EstateName(farm.Id)} lässt die Fläche heute ruhen.");  // ↳ Ruft Yes auf
        }  // ↳ Ende von Bedingung crop==NeighbourSeason.Fallow
        Revision++;  // ↳ Erhöht Revision um eins
        var pick=SeasonChoices(farm).FirstOrDefault(x=>x.Key==crop);  // ↳ Initialisiert pick mit den ersten Treffer oder den Standardwert aus SeasonChoices(farm)
        if(pick.Key==null)return No("Diese Kultur passt nicht mehr zur Saison.");  // ↳ Meldet die Ablehnung „Diese Kultur passt nicht mehr zur Saison.“, falls pick.Key==null
        farm.Plan=new(crop,F.Day,F.Day+pick.Days,HarvestUnits(farm),again);  // ↳ Setzt farm.Plan auf eine neue Instanz mit (crop,F.Day,F.Day+pick.Days,HarvestUnits…
        return Yes($"{EstateName(farm.Id)} baut {Content.Goods[crop].Name} an. Lieferung an Tag {farm.Plan.Due}.");  // ↳ Ruft Yes auf
    }  // ↳ Ende von PlanNeighbour
    // Arrivals only add regional supply after the day's opening prices and requests are fixed.
    void NeighbourDawn(){  // ↳ Definiert die Aktion NeighbourDawn
        if(S.Intelligence?.Farms is not {} farms||Policy("world") is not {Mode:Assistance.Autonomous,CanOrder:true})return;  // ↳ Beendet den Aufruf, falls S.Intelligence?.Farms is not {}…
        foreach(var farm in farms){  // ↳ Verarbeitet jedes farm aus farms
            if(farm.Plan is not {} plan)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls farm.Plan is not {} plan
            string good=Content.Goods[plan.Crop].Name;  // ↳ Initialisiert good mit Content.Goods[plan.Crop].Name
            if(plan.Due==F.Day+1)AddNotice($"Morgen liefert {EstateName(farm.Id)} {plan.Units} × {good} an den Regionalmarkt.",BulletinKind.Market);  // ↳ Ruft AddNotice auf, falls plan.Due==F.Day+1
            if(plan.Due>F.Day)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls plan.Due>F.Day
            decimal before=Game.Price(plan.Crop);  // ↳ Den ersten Stückpreis unmittelbar vor dieser Lieferung festhalten.
            decimal value=Math.Min(plan.Units*500m,Game.Value(plan.Crop,1,plan.Units));  // ↳ Initialisiert value mit den kleineren Wert aus (plan.Units*500m,Game.Value(plan.Crop,1…
            if(F.Options.Market&&F.Market.TryGetValue(plan.Crop,out var quote))quote.Supply=Math.Min(1_000_000,quote.Supply+plan.Units);  // ↳ Setzt quote.Supply auf den kleineren Wert aus (1_000_000,quote.Supply+plan.Units), falls F.Options.Market&&F.Market.TryGetValue…
            farm.Plan=null;farm.Deliveries++;farm.Units+=plan.Units;farm.Last=plan.Crop;farm.LastDay=F.Day;  // ↳ Setzt farm.Plan auf null
            if(Euro.Valid(farm.Earned+value))farm.Earned+=value;  // ↳ Ergänzt farm.Earned um value, falls Euro.Valid(farm.Earned+value)
            decimal after=Game.Price(plan.Crop);  // ↳ Die tatsächliche Änderung auf den Cent prüfen, auch an der Preisuntergrenze.
            string effect=before==after?$"unverändert {Euro.Show(after)}":$"von {Euro.Show(before)} auf {Euro.Show(after)}";  // ↳ Nur die Wirkung dieser Lieferung nennen, nicht die Änderung zum Vortag.
            AddNotice($"{EstateName(farm.Id)} liefert {plan.Units} × {good} an den Regionalmarkt. Stückpreis für Güte {Content.Quality[1]} {effect}.",BulletinKind.Market);  // ↳ Bei festen Preisen keinen Preisrückgang melden.
        }  // ↳ Ende von Schleife über farms
    }  // ↳ Ende von NeighbourDawn
}  // ↳ Ende von Valley

public sealed class NeighbourSeason:IBloomAdapter  // ↳ Definiert die Klasse NeighbourSeason mit IBloomAdapter
{  // ↳ Beginn von NeighbourSeason
    public const string Key="world.season",Fallow="fallow";  // ↳ Legt Key, Fallow vom Typ string an
    public ActionSpec Spec {get;}=new(Key,"world",Pulse.NewDay,Authority.Dispatch,  // ↳ Definiert die Eigenschaft Spec vom Typ ActionSpec
        "Modus Autonom, ein Nachbarbetrieb ohne Kultur","Keine Hofkosten","Nachbarbetriebe wählen ihre nächste Kultur selbst",  // ↳ Übergibt "Modus Autonom, ein Nachbarbetrieb ohne…
        "Ihre Lieferung senkt den Regionalpreis dieser Ware für kurze Zeit","Eigene Saisonkulturen, feste Reifezeit, höchstens fünf Stück je Lieferung",  // ↳ Übergibt "Ihre Lieferung senkt den Regionalpreis…
        ["market","climate","enterprise"],Priority:6){Daily=true,  // ↳ Übergibt ["market","climate","enterprise"]
        Brief="Du führst einen Nachbarhof und wählst seine nächste Kultur. Ziel: guter Erlös in kurzer Zeit. Vergleiche Preis und Reifezeit. Dieselbe Kultur zweimal nacheinander ist erlaubt, Abwechslung schont den Boden. Ruhen bringt keinen Erlös."};  // ↳ Setzt Brief auf "Du führst einen Nachbarhof und wählst…
    public Snapshot Read(Valley v,Intention i){  // ↳ Definiert Read mit Rückgabetyp Snapshot
        if(i.Actor!=0)return Snapshot.Refuse("Kein Zugriff.","Hofleitung erforderlich.");  // ↳ Liefert Snapshot.Refuse("Kein Zugriff."…, falls i.Actor!=0
        var farms=v.S.Intelligence?.Farms;  // ↳ Initialisiert farms mit v.S.Intelligence?.Farms
        // Before the first decision the three farms exist only as a rule, not yet in the save.
        var farm=farms==null?new NeighbourFarm():v.Planner;  // ↳ Initialisiert farm mit je nach farms==null entweder new NeighbourFarm… oder v.Planner
        if(farm==null)return Snapshot.Refuse("Alle Nachbarbetriebe haben eine Kultur im Feld oder ruhen heute.","Lieferungen kündigt der Talbote an.");  // ↳ Liefert Snapshot.Refuse("Alle Nachbarbetriebe…, falls farm==null
        string name=Valley.EstateName(farm.Id);  // ↳ Initialisiert name mit Valley.EstateName(farm.Id)
        var list=v.SeasonChoices(farm);  // ↳ Initialisiert list mit v.SeasonChoices(farm)
        if(list.Count==0)return Snapshot.Refuse($"{name} hat in dieser Jahreszeit keine Kultur.","Mit der nächsten Jahreszeit wählt der Betrieb wieder.");  // ↳ Liefert Snapshot.Refuse($"{name} hat in dieser…, falls list.Count==0
        var options=list.Select(c=>new OptionNote(c.Key,  // ↳ Initialisiert options mit eine Liste aus list.Select(c=>new OptionNote(c.Key,…
            $"{Valley.Content.Goods[c.Key].Name} · Lieferung in {c.Days} Tagen · Vortag {Euro.Show(Close(v,c.Key))}")).ToList();  // ↳ Übergibt $"{Valley.Content.Goods[c.Key].Name} ·…
        // One day of rest at most: after it the farm has to grow until its next delivery.
        if(!farm.Rested)options.Add(new(Fallow,"Keine Kultur · Fläche ruht einen Tag, kein Erlös"));  // ↳ Ergänzt new(Fallow,"Keine Kultur ·… in options, falls !farm.Rested
        string native=farm.Plan!=null&&options.Any(o=>o.Id==farm.Plan.Crop)?farm.Plan.Crop:options[0].Id;  // ↳ Initialisiert native mit je nach farm.Plan!=null&&options… entweder farm.Plan.Crop oder options[0].Id
        string facts=$"{name} · {v.SeasonName} · Tag {v.F.Day} · {v.PublicWeather} · zuletzt {(farm.Last==""?"keine Lieferung":Valley.Content.Goods[farm.Last].Name)}";  // ↳ Initialisiert facts mit $"{name} · {v.SeasonName} · Tag {v.F.Day}…
        string seal=facts+"/"+farm.Id+"/"+farm.Plan+"/"+string.Join("|",options.Select(o=>o.Label));  // ↳ Initialisiert seal mit facts+"/"+farm.Id+"/"+farm.Plan+"/"+string…
        return new(facts,"",seal,options,native,"Die Lieferung erhöht das Angebot am Regionalmarkt.","Der Talbote kündigt Lieferungen am Vortag an."){  // ↳ Liefert eine neue Instanz mit (facts,"",seal,options,native,"Die…
            GardenFacts=facts,Settled=farm.Plan!=null};  // ↳ Setzt GardenFacts auf facts
        static decimal Close(Valley v,string key)=>v.F.Market[key].History.Count>0?v.F.Market[key].History[^1]:Valley.Content.Goods[key].Base;  // ↳ Definiert die lokale Funktion Close
    }  // ↳ Ende von Read
    public Result Check(Valley v,Intention i,OptionNote o)=>i.Actor!=0?No("Hofleitung erforderlich."):  // ↳ Check liefert je nach i.Actor!=0 entweder No("Hofleitung… oder v.Policy("world")…
        v.Policy("world").Mode!=Assistance.Autonomous?No("Nachbarbetriebe wirtschaften nur im Modus Autonom."):  // ↳ Verknüpft die Teilausdrücke mit !=
        o.Id==Fallow||Valley.Content.Crop(o.Id)?Yes("Anbau geprüft."):No("Unbekannte Kultur.");  // ↳ Verknüpft die Teilausdrücke mit ||
    public Result Execute(Valley v,Intention i,OptionNote o){  // ↳ Definiert Execute mit Rückgabetyp Result
        var book=v.S.Intelligence??=new();  // ↳ Initialisiert book mit v.S.Intelligence??=new()
        book.Farms??=Enumerable.Range(0,NeighbourFarm.Count).Select(n=>new NeighbourFarm{Id=n}).ToList();  // ↳ Setzt book.Farms nur dann auf Enumerable.Range(0…, wenn der Wert fehlt
        return v.Planner is {} farm?v.PlanNeighbour(farm,o.Id):No("Alle Nachbarbetriebe haben eine Kultur im Feld.");  // ↳ Liefert je nach v.Planner is {} farm entweder v.PlanNeighbour… oder No("Alle…
    }  // ↳ Ende von Execute
}  // ↳ Ende von NeighbourSeason
