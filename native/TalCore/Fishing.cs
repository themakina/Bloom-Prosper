using Bloom;
using static Bloom.Result;
namespace Tal;

public sealed record FishSpec(string Key,string Name,string Latin,decimal StockPrice,decimal Price,
    int Growth,int Breeding,int Minimum,string Jar,string Product,decimal JarPrice);

public sealed class Fishery
{
    // Deliberately separate from the desktop catalogue. Price curves share no random draws with weather.
    public static readonly FishSpec[] Species=[
        new("carp","Karpfen","Cyprinus carpio",3.20m,8.75m,6,4,50,"broth","Karpfenfond",12.95m),
        new("tench","Schleie","Tinca tinca",4.45m,11.50m,9,6,38,"aspic","Schleie in Aspik",16.75m)
    ];
    public bool Lake,Rod;
    public int LaterLake;
    public int Since;
    public List<Pool> Pools=[];
    public const decimal RodPrice=16.50m,Permit=2.50m,Bait=.65m;
    public static bool IsFish(string key)=>key is "carp" or "tench";
    public static bool IsProduct(string key)=>IsFish(key)||key is "broth" or "aspic";
    public static FishSpec SpeciesOf(string key)=>Species[key=="carp"?0:1];
    internal static void AddGoods(Catalog c){
        c.Buyers["inn"].Wants=[..c.Buyers["inn"].Wants,"carp","tench"];
        c.Buyers["market"].Wants=[..c.Buyers["market"].Wants,"broth","aspic"];
        foreach(var f in Species){
            c.Goods.Add(f.Key,new Good{Name=f.Name,Latin=f.Latin,Family="Teichfische",Base=f.Price,
                WeeklyDemand=true,Yield=Valley.BarrowLimit,Season=[2],Note="Frischfang. Am folgenden Tag zuletzt verkäuflich."});
            c.Goods.Add(f.Jar,new Good{Name=f.Product,Input=f.Key,Count=1,Ingredient=f.Name,Cost=1.85m,
                Base=f.JarPrice,Nights=1,Yield=1,Note="In der Hofküche verarbeitet."});
        }
    }
}

// One member of Young stores the accumulated growth of one animal. Adults of
// the same species are interchangeable. Purchases, births and exits must balance.
public sealed class StockGroup
{
    public int Adults,Clock,Added,Born,Caught,Given;
    public List<int> Young=[];
    public int Total=>Adults+Young.Count;
}

public sealed class Pool
{
    public int Id,Quality=86,Taken;
    public bool Fed,Cleaned,Reeds;
    public StockGroup Carp=new(),Tench=new();
    public StockGroup Group(string key)=>key=="carp"?Carp:Tench;
    public int Total=>Carp.Total+Tench.Total;
    public int Adults=>Carp.Adults+Tench.Adults;
    public static Pool Community(int id,uint seed)=>new(){
        Id=id,Carp=new(){Adults=5+(int)(seed%3)},Tench=new(){Adults=4+(int)(seed/3%3)}
    };
    internal static Pool Municipal(Site site,uint seed){
        var pool=Community(site.Id,seed);
        if(site.Basin>0){
            pool.Carp.Adults=site.Width;
            pool.Tench.Adults=3;
        }
        return pool;
    }
    public static int Limit(Site b)=>b.Kind=="lake"?b.Width*b.Depth/2+1:b.Modules*8;
    public int Capacity(Site b)=>Limit(b)-(Reeds?2*b.Modules:0);
    public int Catchable(string key,bool lake)=>Math.Max(0,lake?
        Math.Min(2-Taken,Group(key).Adults-2):Group(key).Adults);
    public int Grade=>Quality>=90?2:Quality>=60?1:0;
    public int Ration=>
        Math.Max(1,(Total+7)/8);
    public int Growth(FishSpec f,int season)=>Quality<f.Minimum?0:(season==3?0:1)+(Fed?1:0);
    public int NextQuality(Site b,string weather,int season){
        int density=Total*10/Limit(b);
        int delta=(b.Kind=="lake"?11:Reeds?12:6)-density+(weather=="rain"?6:0)
            -(season==1&&weather=="sun"?3:0)-(Fed?3:0);
        return Math.Clamp(Quality+delta,0,100);
    }
}

public sealed record FishQuote(TaskOrder Order,decimal Cost,int Grade,int Free,int Space,string Problem){
    public bool Ok=>Problem=="";
}

public sealed partial class Valley
{
    public Fishery Waters=>S.Fishery!;
    public Pool? PoolAt(int id)=>Waters.Pools.Find(p=>p.Id==id);
    internal static void InitFishery(State s,bool lake){
        var f=s.Farm;
        s.Fishery=new(){Since=f.Day,Lake=lake};
        foreach(var fish in Fishery.Species)
        foreach(string key in new[]{fish.Key,fish.Jar}){
            f.Market.Add(key,new());f.Bag.Add(key,new int[3]);f.House.Add(key,new int[3]);
        }
    }
    // Older maps grew the woods before reserving any water. Fit the municipal
    // site into untouched public land without re-rolling the grove or IDs.
    internal Site? VillageInfill(int id){
        var parcel=S.Land.Single(x=>x.Owner==1).Key;
        var centre=new Cell(parcel.X*24,parcel.Z*24);
        var taken=new HashSet<Cell>();
        foreach(var b in S.Sites.Where(b=>b.Owner>0)){
            taken.UnionWith(b.Cells());
            if(b.Entrance)taken.Add(b.Door);
        }
        var offsets=from dx in Enumerable.Range(-12,24)
                    from dz in Enumerable.Range(-12,24)
                    orderby dx*dx+dz*dz,dx,dz select centre.Offset(dx,dz);
        foreach(int basin in new[]{0,1,2})foreach(var pivot in offsets)for(int turn=0;turn<4;turn++){
            var b=new Site(id,"lake",pivot,(Market.Dir+turn)%4,1){Basin=basin}.Centred(pivot);
            if(!b.Door.Inside||Plot(b.Door)!=parcel||taken.Contains(b.Door))continue;
            if(b.Cells().Any(c=>!c.Inside||Plot(c)!=parcel||taken.Contains(c)))continue;
            var all=S.Sites.Append(b).ToList();
            var map=MapFor(all);
            if(map.Connected(Home.Door,all.Where(s=>s.Entrance).Select(s=>s.Door)))return b;
        }
        return null;
    }
    public Result AddVillageLake(){
        if(Waters.Lake)return No("Der Dorfsee ist bereits vorhanden.");
        if(Busy||Resting)return No("Beende zuerst die laufende Arbeit oder Ruhepause.");
        if(Populate(S.Seed,S.Name,S.Male,S.VillageEdition).VillageInfill(F.Next) is not {} lake)return No("Kein freies Gemeindeufer. Ein eigener Teich ist auf deinem Grundstück möglich.");
        var all=S.Sites.Append(lake).ToList();
        var map=MapFor(all);
        if(!Accessible(map,all)||S.People.Any(a=>lake.Has(a.At)||a.Next is Cell c&&lake.Has(c)))
            return No("Der Uferbereich wird gerade genutzt. Versuche es in ein paar Spielminuten erneut.");
        Waters.LaterLake=F.Next++;Waters.Lake=true;
        S.Sites.Add(lake);Waters.Pools.Add(Pool.Municipal(lake,S.Seed));
        Rebuild(map);
        return Yes("Die Gemeinde hat ihren Dorfsee geöffnet. Dein Hof bleibt unverändert.");
    }
    public Result BuyRod(){
        if(Waters.Rod)return No("Du besitzt bereits eine Angel.");
        if(!Euro.Valid(F.Log.Cost+Fishery.RodPrice))return No("Heutiger Buchungsrahmen ausgeschöpft.");
        if(F.Money<Fishery.RodPrice)return No($"Es fehlen {Euro.Show(Fishery.RodPrice-F.Money)}.");
        Pay("Ausrüstung",Fishery.RodPrice,"rod");Waters.Rod=true;Revision++;
        return Yes($"Angel gekauft   ·   −{Euro.Show(Fishery.RodPrice)}");
    }

    // The full lot stays together and has the usual mandatory walk to the store.
    internal static double CastTime(TaskOrder job)=>2+job.Units*(job.K=="carp"?4.5:6.5);
    public FishQuote PreviewFishing(int id,string tool,string key,int n=1)=>FishingQuote(id,tool,key,n,true);
    FishQuote FishingQuote(int id,string tool,string key,int n,bool preview){
        var site=By(id);
        var order=new TaskOrder(tool,site?.Door??default,id,key,Units:n);
        if(site==null||PoolAt(id) is not {} pool||!Fishery.IsFish(key))
            return new(order,0,0,0,0,"Wähle ein Gewässer und eine Fischart.");
        bool lake=site.Kind=="lake";
        int free=pool.Catchable(key,lake),space=pool.Capacity(site)-pool.Total;
        var fish=Fishery.SpeciesOf(key);
        decimal cost=tool switch{
            "fish_stock"=>fish.StockPrice*n,
            "fish_catch"=>Fishery.Bait*n+(lake&&pool.Taken==0?Fishery.Permit:0),
            "fish_feed"=>.80m*pool.Ration,"fish_filter"=>12.50m*site.Modules,_=>0};
        string problem=CheckFishing(order,site,pool,free,space,cost,true);
        if(preview&&problem==""&&(Player.Jobs.Count!=0||Player.Next!=null))problem="Beende zuerst die laufende Arbeit.";
        if(preview&&problem==""&&F.Minutes+Length(order)*ClockRate>=1440)problem="Zu wenig Zeit vor Mitternacht.";
        return new(order,cost,pool.Grade,free,space,problem);
    }
    string CheckFishing(TaskOrder j,Site b,Pool pool,int free,int space,decimal cost,bool checkout){
        int n=j.Units;
        bool lake=b.Kind=="lake";
        if(j.Goal!=b.Door||b.Owner!=(lake?1:0)||j!=new TaskOrder(j.Tool,b.Door,b.Id,j.K,Units:n)||
            !Fishery.IsFish(j.K)||n<1||lake&&j.Tool!="fish_catch")
            return "Kein gültiger Auftrag für dieses Gewässer.";
        switch(j.Tool){
            case "fish_catch":
                if(!Waters.Rod)return "Kaufe zuerst eine Angel.";
                if(lake&&pool.Taken>=2)return "Die Tagesmenge am Dorfsee ist erreicht.";
                if(n>free)return lake?"Zwei Alttiere je Art bleiben für die Fortpflanzung.":"Zu wenige ausgewachsene Fische.";
                if(n>LoadLimit)return "Der Fang passt nicht in den Korb.";
                if(n>Capacity-Stock)return $"Im Lager fehlen {n-(Capacity-Stock)} Plätze.";
                if(pool.Quality<30)return "Pflege zuerst das Gewässer.";
                break;
            case "fish_stock":
                if(n>space)return "Der Besatz übersteigt den Platz im Teich.";
                if(pool.Quality<Fishery.SpeciesOf(j.K).Minimum)return "Erst die Wasserqualität verbessern.";
                break;
            case "fish_filter":
                if(n!=1||pool.Reeds)return "Ein Pflanzfilter ist bereits vorhanden.";
                if(space<2*b.Modules)return $"Die Uferzone braucht {b.Modules*2} freie Plätze.";
                break;
            case "fish_clean":
                if(n!=1||pool.Quality==100||pool.Cleaned)return "Heute ist keine weitere Pflege nötig.";
                break;
            case "fish_feed":
                if(n!=1||pool.Total==0||pool.Fed)return "Nur einmal täglich bei Besatz zufüttern.";
                if(pool.Total==pool.Adults)return "Zufutter hilft nur beim Wachstum der Jungfische.";
                break;
            case "fish_give":
                if(pool.Total==0||n!=pool.Total)return "Der Besatz hat sich geändert. Prüfe die Abgabe erneut.";
                break;
            default:return "Unbekannte Arbeit am Gewässer.";
        }
        if(checkout&&cost>F.Money)return $"Es fehlen {Euro.Show(cost-F.Money)}.";
        if(checkout&&!Euro.Valid(F.Log.Cost+cost))return "Heutiger Buchungsrahmen ausgeschöpft.";
        return "";
    }

    public double FishingWalk(TaskOrder j){
        if(Map.Find(Player.At,j.Goal) is not {} road)return -1;
        double minutes=0;var p=Player.At;
        foreach(var step in road){minutes+=Map.Cost(p,step)*ClockRate;p=step;}
        return minutes;
    }
    public Result Fish(FishQuote plan){
        var j=plan.Order;
        var live=PreviewFishing(j.Id,j.Tool,j.K,j.Units);
        if(!live.Ok)return No(live.Problem);
        if(plan!=live)return No("Das Angebot hat sich geändert. Prüfe Besatz und Preis.");
        var walk=FishingWalk(j);
        if(walk<0)return No("Kein erreichbarer Uferzugang.");
        if(F.Minutes+walk+Length(j)*ClockRate/.8+.2>=1440)return No("Mit dem Weg zum Wasser reicht die Zeit heute nicht mehr.");
        Player.Jobs.Add(j);Revision++;
        return Yes($"{Label(j.Tool)}   ·   Abrechnung erst am Wasser.");
    }
    internal bool ValidFishing(TaskOrder j){
        if(PoolAt(j.Id) is not {} p||By(j.Id) is not {} b)return false;
        return CheckFishing(j,b,p,p.Catchable(j.K,b.Kind=="lake"),p.Capacity(b)-p.Total,0,false)=="";
    }
    Result FinishFishing(TaskOrder j){
        var p=PoolAt(j.Id)!;
        var b=By(j.Id)!;
        var quote=FishingQuote(j.Id,j.Tool,j.K,j.Units,false);
        string error=quote.Problem;
        if(Player.At!=b.Door||error!="")return No(error==""?"Ufer nicht erreicht.":error);
        int n=j.Units;
        var group=p.Group(j.K);
        string name=Content.Goods[j.K].Name;
        switch(j.Tool){
            case "fish_stock":
                Pay("Teichbesatz",quote.Cost);
                group.Added+=n;
                for(int i=0;i<n;i++)group.Young.Add(0);
                return Yes($"{n} × {name} eingesetzt   ·   −{Euro.Show(quote.Cost)}");
            case "fish_feed":
                Pay("Teichfutter",quote.Cost);
                p.Fed=true;
                return Yes($"Jungfische versorgt   ·   −{Euro.Show(quote.Cost)}");
            case "fish_filter":
                Pay("Pflanzfilter",quote.Cost);p.Reeds=true;
                return Yes($"Bepflanzte Uferzone   ·   {p.Capacity(b)} Plätze verbleiben   ·   −{Euro.Show(quote.Cost)}");
            case "fish_clean":
                p.Cleaned=true;p.Quality=Math.Min(100,p.Quality+28);
                return Yes($"Ufer gepflegt   ·   Wasserqualität {p.Quality} %");
            case "fish_give":
                foreach(var g in new[]{p.Carp,p.Tench}){
                    g.Given+=g.Total;g.Adults=0;g.Clock=0;g.Young.Clear();
                }
                p.Fed=false;
                return Yes($"{n} Fische unentgeltlich an die Teichwirtschaft abgegeben.");
            case "fish_catch":
                Pay("Angeln",quote.Cost);
                if(b.Kind=="lake")p.Taken+=n;
                group.Adults-=n;group.Caught+=n;
                if(group.Adults<2)group.Clock=0;
                int q=p.Grade,bag=Math.Min(F.Free(true),n);
                F.Bag[j.K][q]+=bag;F.House[j.K][q]+=n-bag;
                F.Collection[j.K]=F.Collection.GetValueOrDefault(j.K)+n;
                F.Log.Harvest[j.K]=F.Log.Harvest.GetValueOrDefault(j.K)+n;
                F.Log.Grades[q]+=n;
                S.Lots.Add(new(F.Next++,j.K,q,n,F.Day,F.Day+ShelfLife(j.K)-1){Source=j.Id});
                return Yes($"{n} × {name} im Korb   ·   bis Tag {F.Day+1}   ·   −{Euro.Show(quote.Cost)}");
            default:return No("Unbekannte Teicharbeit.");
        }
    }

    // Reproduction needs a real pair, free habitat and sustained water quality.
    // The two groups share the same capacity. Alternate priority on the last free spot.
    void PoolNight(){
        foreach(var p in Waters.Pools){
            var b=By(p.Id)!;
            int quality=p.NextQuality(b,F.Weather,F.Season);
            for(int i=0;i<2;i++){
                var f=Fishery.Species[(F.Day+i)%2];
                var g=p.Group(f.Key);
                int growth=p.Growth(f,F.Season);
                for(int ix=g.Young.Count-1;ix>=0;ix--){
                    g.Young[ix]+=growth;
                    if(g.Young[ix]<f.Growth)continue;
                    g.Young.RemoveAt(ix);g.Adults++;
                }
                if(g.Adults<2||p.Total>=p.Capacity(b)||p.Quality<65||F.Season==3)continue;
                if(++g.Clock<f.Breeding)continue;
                g.Clock=0;g.Young.Add(0);g.Born++;
                if(b.Owner==0&&F.Log.Events.Count<500)F.Log.Events.Add($"Teich {b.Id}   ·   Nachwuchs bei {Content.Goods[f.Key].Name}");
            }
            p.Quality=quality;p.Cleaned=false;p.Fed=false;p.Taken=0;
        }
    }

    internal static void ValidatePools(State s){
        var farm=s.Farm;
        var waters=s.Fishery!;
        var sites=s.Sites.Where(b=>b.Kind is "pond" or "lake").ToDictionary(b=>b.Id);
        void Check(bool valid){
            if(!valid)throw new InvalidDataException("Ungültige Fischerei oder Bestandsbilanz.");
        }
        Check(waters.Since>=1&&waters.Since<=farm.Day&&sites.Count==waters.Pools.Count&&
            sites.Values.Count(b=>b.Kind=="lake")== (waters.Lake?1:0));
        foreach(var spec in Fishery.Species)
            Check(waters.Pools.Sum(p=>(long)p.Group(spec.Key).Caught)<=farm.Collection.GetValueOrDefault(spec.Key));
        foreach(var p in waters.Pools){
            Check(sites.Remove(p.Id,out var b));
            bool lake=b!.Kind=="lake";
            var initial=Pool.Municipal(b,s.Seed);
            int max=p.Capacity(b);
            Check(p.Quality is >=0 and <=100&&p.Taken>=0&&p.Taken<=(lake?2:0)&&
                (!lake||!p.Fed&&!p.Cleaned&&!p.Reeds)&&(!p.Fed||p.Total>0));
            foreach(var spec in Fishery.Species){
                var g=p.Group(spec.Key);
                long start=lake?initial.Group(spec.Key).Adults:0;
                Check(g.Adults>=0&&g.Adults<=max&&g.Young.Count<=max&&g.Young.All(x=>x>=0&&x<spec.Growth)&&
                    g.Clock>=0&&g.Clock<spec.Breeding&&(g.Adults>=2||g.Clock==0)&&
                    g.Added>=0&&g.Born>=0&&g.Born<=farm.Day/spec.Breeding&&g.Caught>=0&&g.Given>=0&&
                    (!lake||g.Adults>=2&&g.Given==0&&g.Added==0)&&
                    start+g.Added+g.Born-g.Caught-g.Given==g.Total);
            }
            Check(p.Total<=max&&(!lake||p.Taken<=p.Carp.Caught+p.Tench.Caught));
        }
    }
}
