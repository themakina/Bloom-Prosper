using System.Text.Json.Serialization;
using Bloom;
using static Bloom.Result;
namespace Tal;

// Bloom World. Three farms beyond the map grow one crop at a time and deliver to the
// regional market. They choose among their own in-season crops, the kernel fixes growth
// time, quantity and the bounded supply. Nothing here touches the farm's stock or cash.
public sealed record FarmPlan(string Crop,int Sown,int Due,int Units,bool Final=false)
{
    internal bool Valid(int day)=>Crop!=null&&Valley.Content.Crop(Crop)&&Sown>=1&&Sown<=day&&Due>Sown&&Due-Sown<=40&&Units is >=1 and <=NeighbourFarm.MaxUnits;
}
public sealed class NeighbourFarm
{
    public const int Count=3,MaxUnits=5;
    public int Id,Deliveries,LastDay;
    // Day of the last rest. Between two deliveries a farm rests one day at most, whoever decides.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Rest;
    public long Units;
    public decimal Earned;
    public string Last="";
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public FarmPlan? Plan;
    internal static bool Valid(List<NeighbourFarm> farms,int day)=>farms is {Count:Count}&&
        farms.Select((f,i)=>f!=null&&f.Id==i&&f.Check(day)).All(ok=>ok);
    // A delivery is booked at dawn before any decision, so a rest on that day came after it.
    [JsonIgnore] public bool Rested=>Rest>0&&Rest>=LastDay;
    bool Check(int day)=>(Plan==null||Plan.Valid(day)&&Plan.Sown>Rest)&&Rest>=0&&Rest<=day&&Deliveries is >=0 and <=1_000_000&&Units>=Deliveries&&Units<=(long)Deliveries*MaxUnits&&
        Euro.Valid(Earned)&&Earned>=0&&Earned<=Units*500&&Last!=null&&(Deliveries==0?Last==""&&LastDay==0:Valley.Content.Crop(Last)&&LastDay>=2&&LastDay<=day);
}

public sealed partial class Valley
{
    static readonly (string Name,string[] Crops)[] Estates=[
        ("Hof Lindenau",["carrot","beet","radish","kohlrabi","kale","pumpkin","potato","onion","celery","broccoli"]),
        ("Gärtnerei Sonnenhang",["tomato","zucchini","bean","pea","basil","chive","sunflower","lavender","cucumber","watermelon","parsley","mint"]),
        ("Bachwiesenhof",["lettuce","spinach","chard","berry","lambslettuce","fennel","garlic","broadbean"])];
    public static string EstateName(int id)=>Estates[id].Name;
    public IReadOnlyList<NeighbourFarm> Neighbours=>S.Intelligence?.Farms??(IReadOnlyList<NeighbourFarm>)Array.Empty<NeighbourFarm>();
    internal HashSet<string> NeighbourArrivals(int day)=>Neighbours.Where(f=>f.LastDay==day).Select(f=>f.Last).ToHashSet();
    // The farm that decides today: an idle one, or the one whose decision of this morning may still be revised.
    internal NeighbourFarm? Planner=>S.Intelligence?.Farms is {} farms?
        farms.FirstOrDefault(f=>f.Plan is {Final:false} p&&p.Sown==F.Day)??farms.FirstOrDefault(f=>f.Plan==null&&f.Rest!=F.Day):null;
    internal IReadOnlyList<(string Key,decimal Price,int Days)> SeasonChoices(NeighbourFarm farm){
        var taken=Neighbours.Where(f=>f!=farm&&f.Plan!=null).Select(f=>f.Plan!.Crop).ToHashSet();
        return Estates[farm.Id].Crops.Where(k=>Content.Crop(k)&&F.Market.ContainsKey(k)&&!taken.Contains(k)&&
                Content.Goods[k].Season.Contains(F.Season))
            .Select(k=>(Key:k,Price:(F.Market[k].History.Count>0?F.Market[k].History[^1]:Content.Goods[k].Base)*(k==farm.Last?.85m:1),
                Days:Content.Goods[k].Days+2))
            .OrderByDescending(x=>x.Price/x.Days).ThenBy(x=>x.Key,StringComparer.Ordinal).Take(3).ToArray();
    }
    int HarvestUnits(NeighbourFarm farm)=>3+(int)(Mix(S.Seed,F.Day*17+farm.Id*5+911)%3);
    internal Result PlanNeighbour(NeighbourFarm farm,string crop){
        bool again=farm.Plan is {} old&&old.Sown==F.Day;
        if(farm.Plan!=null&&(!again||farm.Plan.Final))return No("Dieser Betrieb hat bereits entschieden.");
        if(farm.Rest==F.Day)return No("Dieser Betrieb ruht heute.");
        if(crop==NeighbourSeason.Fallow){
            if(farm.Rested)return No("Nach einem Ruhetag wird bis zur nächsten Lieferung angebaut.");
            Revision++;
            farm.Plan=null;farm.Rest=F.Day;
            return Yes($"{EstateName(farm.Id)} lässt die Fläche heute ruhen.");
        }
        Revision++;
        var pick=SeasonChoices(farm).FirstOrDefault(x=>x.Key==crop);
        if(pick.Key==null)return No("Diese Kultur passt nicht mehr zur Saison.");
        farm.Plan=new(crop,F.Day,F.Day+pick.Days,HarvestUnits(farm),again);
        return Yes($"{EstateName(farm.Id)} baut {Content.Goods[crop].Name} an. Lieferung an Tag {farm.Plan.Due}.");
    }
    // Arrivals only add regional supply after the day's opening prices and requests are fixed.
    void NeighbourDawn(){
        if(S.Intelligence?.Farms is not {} farms||Policy("world") is not {Mode:Assistance.Autonomous,CanOrder:true})return;
        foreach(var farm in farms){
            if(farm.Plan is not {} plan)continue;
            string good=Content.Goods[plan.Crop].Name;
            if(plan.Due==F.Day+1)AddNotice($"Morgen liefert {EstateName(farm.Id)} {plan.Units} × {good} an den Regionalmarkt.",BulletinKind.Market);
            if(plan.Due>F.Day)continue;
            decimal value=Math.Min(plan.Units*500m,Game.Value(plan.Crop,1,plan.Units));
            if(F.Options.Market&&F.Market.TryGetValue(plan.Crop,out var quote))quote.Supply=Math.Min(1_000_000,quote.Supply+plan.Units);
            farm.Plan=null;farm.Deliveries++;farm.Units+=plan.Units;farm.Last=plan.Crop;farm.LastDay=F.Day;
            if(Euro.Valid(farm.Earned+value))farm.Earned+=value;
            AddNotice($"{EstateName(farm.Id)} liefert {plan.Units} × {good} an den Regionalmarkt. Der Preis gibt heute nach.",BulletinKind.Market);
        }
    }
}

public sealed class NeighbourSeason:IBloomAdapter
{
    public const string Key="world.season",Fallow="fallow";
    public ActionSpec Spec {get;}=new(Key,"world",Pulse.NewDay,Authority.Dispatch,
        "Modus Autonom, ein Nachbarbetrieb ohne Kultur","Keine Hofkosten","Nachbarbetriebe wählen ihre nächste Kultur selbst",
        "Ihre Lieferung senkt den Regionalpreis dieser Ware für kurze Zeit","Eigene Saisonkulturen, feste Reifezeit, höchstens fünf Stück je Lieferung",
        ["market","climate","enterprise"],Priority:6){Daily=true,
        Brief="Du führst einen Nachbarhof und wählst seine nächste Kultur. Ziel: guter Erlös in kurzer Zeit. Vergleiche Preis und Reifezeit. Dieselbe Kultur zweimal nacheinander ist erlaubt, Abwechslung schont den Boden. Ruhen bringt keinen Erlös."};
    public Snapshot Read(Valley v,Intention i){
        if(i.Actor!=0)return Snapshot.Refuse("Kein Zugriff.","Hofleitung erforderlich.");
        var farms=v.S.Intelligence?.Farms;
        // Before the first decision the three farms exist only as a rule, not yet in the save.
        var farm=farms==null?new NeighbourFarm():v.Planner;
        if(farm==null)return Snapshot.Refuse("Alle Nachbarbetriebe haben eine Kultur im Feld oder ruhen heute.","Lieferungen kündigt der Talbote an.");
        string name=Valley.EstateName(farm.Id);
        var list=v.SeasonChoices(farm);
        if(list.Count==0)return Snapshot.Refuse($"{name} hat in dieser Jahreszeit keine Kultur.","Mit der nächsten Jahreszeit wählt der Betrieb wieder.");
        var options=list.Select(c=>new OptionNote(c.Key,
            $"{Valley.Content.Goods[c.Key].Name} · Lieferung in {c.Days} Tagen · Vortag {Euro.Show(Close(v,c.Key))}")).ToList();
        // One day of rest at most: after it the farm has to grow until its next delivery.
        if(!farm.Rested)options.Add(new(Fallow,"Keine Kultur · Fläche ruht einen Tag, kein Erlös"));
        string native=farm.Plan!=null&&options.Any(o=>o.Id==farm.Plan.Crop)?farm.Plan.Crop:options[0].Id;
        string facts=$"{name} · {v.SeasonName} · Tag {v.F.Day} · {v.PublicWeather} · zuletzt {(farm.Last==""?"keine Lieferung":Valley.Content.Goods[farm.Last].Name)}";
        string seal=facts+"/"+farm.Id+"/"+farm.Plan+"/"+string.Join("|",options.Select(o=>o.Label));
        return new(facts,"",seal,options,native,"Die Lieferung erhöht das Angebot am Regionalmarkt.","Der Talbote kündigt Lieferungen am Vortag an."){
            GardenFacts=facts,Settled=farm.Plan!=null};
        static decimal Close(Valley v,string key)=>v.F.Market[key].History.Count>0?v.F.Market[key].History[^1]:Valley.Content.Goods[key].Base;
    }
    public Result Check(Valley v,Intention i,OptionNote o)=>i.Actor!=0?No("Hofleitung erforderlich."):
        v.Policy("world").Mode!=Assistance.Autonomous?No("Nachbarbetriebe wirtschaften nur im Modus Autonom."):
        o.Id==Fallow||Valley.Content.Crop(o.Id)?Yes("Anbau geprüft."):No("Unbekannte Kultur.");
    public Result Execute(Valley v,Intention i,OptionNote o){
        var book=v.S.Intelligence??=new();
        book.Farms??=Enumerable.Range(0,NeighbourFarm.Count).Select(n=>new NeighbourFarm{Id=n}).ToList();
        return v.Planner is {} farm?v.PlanNeighbour(farm,o.Id):No("Alle Nachbarbetriebe haben eine Kultur im Feld.");
    }
}
