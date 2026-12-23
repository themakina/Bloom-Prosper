using System.Text.Json.Serialization;  // ↳ Neue Zähler entfallen im Spielstand, solange sie null sind.
using Bloom;  // ↳ Importiert Bloom
using static Bloom.Result;  // ↳ Importiert Bloom.Result
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public sealed record FishSpec(string Key,string Name,string Latin,decimal StockPrice,decimal Price,  // ↳ Definiert den Datensatz FishSpec
    int Growth,int Breeding,int Minimum,string Jar,string Product,decimal JarPrice);  // ↳ Übernimmt Growth vom Typ int

public sealed class Fishery  // ↳ Definiert die Klasse Fishery
{  // ↳ Beginn von Fishery
    // Deliberately separate from the desktop catalogue. Price curves share no random draws with weather.
    public static readonly FishSpec[] Species=[  // ↳ Initialisiert Species mit [ new("carp","Karpfen","Cyprinus carpio",3…
        new("carp","Karpfen","Cyprinus carpio",3.20m,8.75m,6,4,50,"broth","Karpfenfond",12.95m),  // ↳ Ergänzt das Feld Species
        new("tench","Schleie","Tinca tinca",4.45m,11.50m,9,6,38,"aspic","Schleie in Aspik",16.75m)  // ↳ Ergänzt das Feld Species
    ];  // ↳ Ergänzt das Feld Species
    public bool Lake,Rod;  // ↳ Legt Lake, Rod vom Typ bool an
    public int LaterLake;  // ↳ Legt LaterLake vom Typ int an
    public int Since;  // ↳ Legt Since vom Typ int an
    public List<Pool> Pools=[];  // ↳ Initialisiert Pools mit []
    public const decimal RodPrice=16.50m,Permit=2.50m,Bait=.65m;  // ↳ Legt RodPrice, Permit, Bait vom Typ decimal an
    public static bool IsFish(string key)=>key is "carp" or "tench";  // ↳ IsFish liefert key is "carp" or "tench"
    public static bool IsProduct(string key)=>IsFish(key)||key is "broth" or "aspic";  // ↳ IsProduct liefert IsFish(key)||key is "broth" or "aspic"
    public static FishSpec SpeciesOf(string key)=>Species[key=="carp"?0:1];  // ↳ SpeciesOf liefert Species[key=="carp"?0:1]
    internal static void AddGoods(Catalog c){  // ↳ Definiert die Aktion AddGoods
        c.Buyers["inn"].Wants=[..c.Buyers["inn"].Wants,"carp","tench"];  // ↳ Setzt c.Buyers["inn"].Wants auf [..c.Buyers["inn"].Wants,"carp","tench"]
        c.Buyers["market"].Wants=[..c.Buyers["market"].Wants,"broth","aspic"];  // ↳ Setzt c.Buyers["market"].Wants auf [..c.Buyers["market"].Wants,"broth"…
        foreach(var f in Species){  // ↳ Verarbeitet jedes f aus Species
            c.Goods.Add(f.Key,new Good{Name=f.Name,Latin=f.Latin,Family="Teichfische",Base=f.Price,  // ↳ Ergänzt f.Key in c.Goods
                WeeklyDemand=true,Yield=Valley.BarrowLimit,Season=[2],Note="Frischfang. Am folgenden Tag zuletzt verkäuflich."});  // ↳ Setzt WeeklyDemand auf true
            c.Goods.Add(f.Jar,new Good{Name=f.Product,Input=f.Key,Count=1,Ingredient=f.Name,Cost=1.85m,  // ↳ Ergänzt f.Jar in c.Goods
                Base=f.JarPrice,Nights=1,Yield=1,Note="In der Hofküche verarbeitet."});  // ↳ Setzt Base auf f.JarPrice
        }  // ↳ Ende von Schleife über Species
    }  // ↳ Ende von AddGoods
}  // ↳ Ende von Fishery

// One member of Young stores the accumulated growth of one animal. Adults of
// the same species are interchangeable. Purchases, births and exits must balance.
public sealed class StockGroup  // ↳ Definiert die Klasse StockGroup
{  // ↳ Beginn von StockGroup
    public int Adults,Clock,Added,Born,Caught,Given;  // ↳ Legt Adults, Clock, Added, Born, Caught, Given vom Typ int an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Died;  // ↳ Fische, die an Sauerstoffmangel verendet sind (BP-047.09, 047.10).
    public List<int> Young=[];  // ↳ Initialisiert Young mit []
    public int Total=>Adults+Young.Count;  // ↳ Total liefert Adults+Young.Count
}  // ↳ Ende von StockGroup

public sealed partial class Pool  // ↳ Definiert die Klasse Pool. Wasser, Geräte und Laub stehen in PondCare.cs.
{  // ↳ Beginn von Pool
    public int Id,Quality=86,Taken;  // ↳ Legt Id, Quality, Taken vom Typ int an
    public bool Fed,Cleaned,Reeds;  // ↳ Legt Fed, Cleaned, Reeds vom Typ bool an
    public StockGroup Carp=new(),Tench=new();  // ↳ Legt Carp, Tench vom Typ StockGroup an
    public StockGroup Group(string key)=>key=="carp"?Carp:Tench;  // ↳ Group liefert je nach key=="carp" entweder Carp oder Tench
    public int Total=>Carp.Total+Tench.Total;  // ↳ Total liefert Carp.Total+Tench.Total
    public int Adults=>Carp.Adults+Tench.Adults;  // ↳ Adults liefert Carp.Adults+Tench.Adults
    public static Pool Community(int id,uint seed)=>new(){  // ↳ Community liefert eine neue Instanz mit ()
        Id=id,Carp=new(){Adults=5+(int)(seed%3)},Tench=new(){Adults=4+(int)(seed/3%3)}  // ↳ Setzt Id auf id
    };  // ↳ Ende von Anfangswerte
    internal static Pool Municipal(Site site,uint seed){  // ↳ Definiert Municipal mit Rückgabetyp Pool
        var pool=Community(site.Id,seed);  // ↳ Initialisiert pool mit Community(site.Id,seed)
        if(site.Basin>0){  // ↳ Führt den Zweig aus, wenn site.Basin>0
            pool.Carp.Adults=site.Width;  // ↳ Setzt pool.Carp.Adults auf site.Width
            pool.Tench.Adults=3;  // ↳ Setzt pool.Tench.Adults auf 3
        }  // ↳ Ende von Bedingung site.Basin>0
        return pool;  // ↳ Liefert pool
    }  // ↳ Ende von Municipal
    public static int Limit(Site b)=>b.Kind=="lake"?b.Width*b.Depth/2+1:b.Modules*8;  // ↳ Limit liefert je nach b.Kind=="lake" entweder b.Width*b.Depth/2… oder b.Modules*8
    public int Capacity(Site b)=>Limit(b)-(Reeds?2*b.Modules:0);  // ↳ Capacity liefert Limit(b)-(Reeds?2*b.Modules:0)
    public int Catchable(string key,bool lake)=>Math.Max(0,lake?  // ↳ Catchable liefert den größeren Wert aus (0,lake? Math.Min(2-Taken,Group(key)…
        Math.Min(2-Taken,Group(key).Adults-2):Group(key).Adults);  // ↳ Ruft Math.Min auf
    public int Grade=>Quality>=90?2:Quality>=60?1:0;  // ↳ Grade liefert je nach Quality>=90 entweder 2 oder Quality>=60?1:0
    public int Ration=>  // ↳ Ration liefert den größeren Wert aus (1,(Total+7)/8)
        Math.Max(1,(Total+7)/8);  // ↳ Ruft Math.Max auf
    public int Growth(FishSpec f,int season)=>Quality<f.Minimum?0:(season==3?0:1)+(Fed?1:0);  // ↳ Growth liefert je nach Quality<f.Minimum entweder 0 oder (season==3?0:1)+…
    public int NextQuality(Site b,string weather,int season){  // ↳ Definiert NextQuality mit Rückgabetyp int
        int density=Total*10/Limit(b);  // ↳ Initialisiert density mit Total*10/Limit(b)
        int delta=(b.Kind=="lake"?11:Reeds?12:6)-density+(weather=="rain"?6:0)  // ↳ Initialisiert delta mit (b.Kind=="lake"?11:Reeds?12:6)-density+…
            -(season==1&&weather=="sun"?3:0)-FeedStrain;  // ↳ Futter belastet nach gefressener Menge und Resten (BP-047.11).
        return Math.Clamp(Quality+delta,0,100);  // ↳ Liefert den begrenzten Wert aus (Quality+delta,0,100)
    }  // ↳ Ende von NextQuality
}  // ↳ Ende von Pool

public sealed record FishQuote(TaskOrder Order,decimal Cost,int Grade,int Free,int Space,string Problem){  // ↳ Definiert den Datensatz FishQuote
    public bool Ok=>Problem=="";  // ↳ Ok liefert Problem==""
}  // ↳ Ende von FishQuote

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    public Fishery Waters=>S.Fishery!;  // ↳ Waters liefert S.Fishery!
    public Pool? PoolAt(int id)=>Waters.Pools.Find(p=>p.Id==id);  // ↳ PoolAt liefert Waters.Pools.Find(p=>p.Id==id)
    internal static void InitFishery(State s,bool lake){  // ↳ Definiert die Aktion InitFishery
        var f=s.Farm;  // ↳ Initialisiert f mit s.Farm
        s.Fishery=new(){Since=f.Day,Lake=lake};  // ↳ Setzt s.Fishery auf eine neue Instanz mit ()
        foreach(var fish in Fishery.Species)  // ↳ Verarbeitet jedes fish aus Fishery.Species
        foreach(string key in new[]{fish.Key,fish.Jar}){  // ↳ Verarbeitet jedes key aus new[]{fish.Key,fish.Jar}
            f.Market.Add(key,new());f.Bag.Add(key,new int[3]);f.House.Add(key,new int[3]);  // ↳ Ergänzt key in f.Market
        }  // ↳ Ende von Schleife über new[]{fish.Key,fish.Jar}
    }  // ↳ Ende von InitFishery
    // Older maps grew the woods before reserving any water. Fit the municipal
    // site into untouched public land without re-rolling the grove or IDs.
    internal Site? VillageInfill(int id){  // ↳ Definiert VillageInfill mit Rückgabetyp Site?
        var parcel=S.Land.Single(x=>x.Owner==1).Key;  // ↳ Initialisiert parcel mit S.Land.Single(x=>x.Owner==1).Key
        var centre=new Cell(parcel.X*24,parcel.Z*24);  // ↳ Initialisiert centre mit ein neues Objekt vom Typ Cell
        var taken=new HashSet<Cell>();  // ↳ Initialisiert taken mit ein neues Objekt vom Typ HashSet<Cell>
        foreach(var b in S.Sites.Where(b=>b.Owner>0)){  // ↳ Verarbeitet jedes b aus S.Sites.Where(b=>b.Owner>0)
            taken.UnionWith(b.Cells());  // ↳ Ruft taken.UnionWith mit b.Cells() auf
            if(b.Entrance)taken.Add(b.Door);  // ↳ Ergänzt b.Door in taken, falls b.Entrance
        }  // ↳ Ende von Schleife über S.Sites.Where(b=>b.Owner>0)
        var offsets=from dx in Enumerable.Range(-12,24)  // ↳ Initialisiert offsets mit from dx in Enumerable.Range(-12,24) from…
                    from dz in Enumerable.Range(-12,24)  // ↳ Ergänzt den Wert für offsets
                    orderby dx*dx+dz*dz,dx,dz select centre.Offset(dx,dz);  // ↳ Ergänzt den Wert für offsets
        foreach(int basin in new[]{0,1,2})foreach(var pivot in offsets)for(int turn=0;turn<4;turn++){  // ↳ Verarbeitet jedes basin aus new[]{0,1,2}
            var b=new Site(id,"lake",pivot,(Market.Dir+turn)%4,1){Basin=basin}.Centred(pivot);  // ↳ Initialisiert b mit new Site(id,"lake",pivot,(Market.Dir+turn…
            if(!b.Door.Inside||Plot(b.Door)!=parcel||taken.Contains(b.Door))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !b.Door.Inside||Plot(b.Door)!…
            if(b.Cells().Any(c=>!c.Inside||Plot(c)!=parcel||taken.Contains(c)))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls b.Cells().Any(c=>!c.Inside||Plot(c)!…
            var all=S.Sites.Append(b).ToList();  // ↳ Initialisiert all mit eine Liste aus S.Sites.Append(b)
            var map=MapFor(all);  // ↳ Initialisiert map mit MapFor(all)
            if(map.Connected(Home.Door,all.Where(s=>s.Entrance).Select(s=>s.Door)))return b;  // ↳ Liefert b, falls map.Connected(Home.Door,all.Where(s=>s…
        }  // ↳ Ende von Zählschleife
        return null;  // ↳ Liefert null
    }  // ↳ Ende von VillageInfill
    public Result AddVillageLake(){  // ↳ Definiert AddVillageLake mit Rückgabetyp Result
        if(Waters.Lake)return No("Der Dorfsee ist bereits vorhanden.");  // ↳ Meldet die Ablehnung „Der Dorfsee ist bereits vorhanden.“, falls Waters.Lake
        if(Busy||Resting)return No("Beende zuerst die laufende Arbeit oder Ruhepause.");  // ↳ Meldet die Ablehnung „Beende zuerst die laufende Arbeit oder Ruhepause.“, falls Busy||Resting
        if(Populate(S.Seed,S.Name,S.Male,S.VillageEdition).VillageInfill(F.Next) is not {} lake)return No("Kein freies Gemeindeufer. Ein eigener Teich ist auf deinem Grundstück möglich.");  // ↳ Ruft No auf, falls Populate(S.Seed,S.Name,S.Male,S…
        var all=S.Sites.Append(lake).ToList();  // ↳ Initialisiert all mit eine Liste aus S.Sites.Append(lake)
        var map=MapFor(all);  // ↳ Initialisiert map mit MapFor(all)
        if(!Accessible(map,all)||S.People.Any(a=>lake.Has(a.At)||a.Next is Cell c&&lake.Has(c)))  // ↳ Ruft No auf, falls !Accessible(map,all)||S.People.Any(a…
            return No("Der Uferbereich wird gerade genutzt. Versuche es in ein paar Spielminuten erneut.");  // ↳ Ruft No auf
        Waters.LaterLake=F.Next++;Waters.Lake=true;  // ↳ Setzt Waters.LaterLake auf F.Next++
        S.Sites.Add(lake);Waters.Pools.Add(Pool.Municipal(lake,S.Seed));  // ↳ Ergänzt lake in S.Sites
        Rebuild(map);  // ↳ Ruft Rebuild mit map auf
        return Yes("Die Gemeinde hat ihren Dorfsee geöffnet. Dein Hof bleibt unverändert.");  // ↳ Ruft Yes auf
    }  // ↳ Ende von AddVillageLake
    public Result BuyRod(){  // ↳ Definiert BuyRod mit Rückgabetyp Result
        if(Waters.Rod)return No("Du besitzt bereits eine Angel.");  // ↳ Meldet die Ablehnung „Du besitzt bereits eine Angel.“, falls Waters.Rod
        if(!Euro.Valid(F.Log.Cost+Fishery.RodPrice))return No("Heutiger Buchungsrahmen ausgeschöpft.");  // ↳ Meldet die Ablehnung „Heutiger Buchungsrahmen ausgeschöpft.“, falls !Euro.Valid(F.Log.Cost+Fishery.RodPrice)
        if(F.Money<Fishery.RodPrice)return No($"Es fehlen {Euro.Show(Fishery.RodPrice-F.Money)}.");  // ↳ Ruft No auf, falls F.Money<Fishery.RodPrice
        Pay("Ausrüstung",Fishery.RodPrice,"rod");Waters.Rod=true;Revision++;  // ↳ Ruft Pay auf
        return Yes($"Angel gekauft   ·   −{Euro.Show(Fishery.RodPrice)}");  // ↳ Ruft Yes auf
    }  // ↳ Ende von BuyRod

    // The full lot stays together and has the usual mandatory walk to the store.
    internal static double CastTime(TaskOrder job)=>2+job.Units*(job.K=="carp"?4.5:6.5);  // ↳ CastTime liefert 2+job.Units*(job.K=="carp"?4.5:6.5)
    // dose nennt bei Zufutter die Gabe in Zehnteln der Ration. 0 ist die volle Ration wie bisher.
    public FishQuote PreviewFishing(int id,string tool,string key,int n=1,int dose=0)=>FishingQuote(id,tool,key,n,true,dose);  // ↳ PreviewFishing liefert FishingQuote(id,tool,key,n,true,dose)
    FishQuote FishingQuote(int id,string tool,string key,int n,bool preview,int dose=0){  // ↳ Definiert FishingQuote mit Rückgabetyp FishQuote
        var site=By(id);  // ↳ Initialisiert site mit By(id)
        var order=new TaskOrder(tool,site?.Door??default,id,key,tool=="fish_feed"?dose:0,n);  // ↳ Nur Zufutter trägt die Gabe im Auftrag.
        if(site==null||PoolAt(id) is not {} pool||!Fishery.IsFish(key))  // ↳ Liefert eine neue Instanz mit (order,0,0,0,0,"Wähle ein Gewässer und…, falls site==null||PoolAt(id) is not {}…
            return new(order,0,0,0,0,"Wähle ein Gewässer und eine Fischart.");  // ↳ Liefert eine neue Instanz mit (order,0,0,0,0,"Wähle ein Gewässer und…
        bool lake=site.Kind=="lake";  // ↳ Initialisiert lake mit site.Kind=="lake"
        int free=pool.Catchable(key,lake),space=pool.Capacity(site)-pool.Total;  // ↳ Legt free, space vom Typ int an
        var fish=Fishery.SpeciesOf(key);  // ↳ Initialisiert fish mit Fishery.SpeciesOf(key)
        decimal cost=tool switch{  // ↳ Initialisiert cost mit den passenden Fall für tool
            "fish_stock"=>fish.StockPrice*n,  // ↳ Für "fish_stock" gilt fish.StockPrice*n
            "fish_catch"=>Fishery.Bait*n+(lake&&pool.Taken==0?Fishery.Permit:0),  // ↳ Für "fish_catch" gilt Fishery.Bait*n+(lake&&pool.Taken=…
            "fish_feed"=>dose is >=0 and <=9?FeedCost(pool,dose):0,"fish_filter"=>12.50m*site.Modules,_=>0};  // ↳ Zufutter kostet den Anteil der Ration, volle Ration wie bisher 0,80 € je Portion.
        string problem=CheckFishing(order,site,pool,free,space,cost,true);  // ↳ Initialisiert problem mit CheckFishing(order,site,pool,free,space…
        if(preview&&problem==""&&(Player.Jobs.Count!=0||Player.Next!=null))problem="Beende zuerst die laufende Arbeit.";  // ↳ Setzt problem auf "Beende zuerst die laufende Arbeit.", falls preview&&problem==""&&(Player.Jobs…
        if(preview&&problem==""&&F.Minutes+Length(order)*ClockRate>=1440)problem="Zu wenig Zeit vor Mitternacht.";  // ↳ Setzt problem auf "Zu wenig Zeit vor Mitternacht.", falls preview&&problem==""&&F.Minutes+Length…
        return new(order,cost,pool.Grade,free,space,problem);  // ↳ Liefert eine neue Instanz mit (order,cost,pool.Grade,free,space,problem)
    }  // ↳ Ende von FishingQuote
    string CheckFishing(TaskOrder j,Site b,Pool pool,int free,int space,decimal cost,bool checkout){  // ↳ Definiert CheckFishing mit Rückgabetyp string
        int n=j.Units;  // ↳ Initialisiert n mit j.Units
        bool lake=b.Kind=="lake";  // ↳ Initialisiert lake mit b.Kind=="lake"
        if(j.Goal!=b.Door||b.Owner!=(lake?1:0)||j!=new TaskOrder(j.Tool,b.Door,b.Id,j.K,j.Tool=="fish_feed"?j.Q:0,n)||  // ↳ Liefert "Kein gültiger Auftrag für dieses Gewässer…, falls j.Goal!=b.Door||b.Owner!=(lake?1:0)||j!…
            !Fishery.IsFish(j.K)||n<1||j.Q is <0 or >9||lake&&j.Tool!="fish_catch")  // ↳ Die Gabe liegt zwischen einem Zehntel und der vollen Ration.
            return "Kein gültiger Auftrag für dieses Gewässer.";  // ↳ Liefert "Kein gültiger Auftrag für dieses Gewässer…
        switch(j.Tool){  // ↳ Wählt den Fall für j.Tool
            case "fish_catch":  // ↳ Behandelt den Wert "fish_catch"
                if(!Waters.Rod)return "Kaufe zuerst eine Angel.";  // ↳ Liefert "Kaufe zuerst eine Angel.", falls !Waters.Rod
                if(lake&&pool.Taken>=2)return "Die Tagesmenge am Dorfsee ist erreicht.";  // ↳ Liefert "Die Tagesmenge am Dorfsee ist erreicht.", falls lake&&pool.Taken>=2
                if(n>free)return lake?"Zwei Alttiere je Art bleiben für die Fortpflanzung.":"Zu wenige ausgewachsene Fische.";  // ↳ Liefert je nach lake entweder "Zwei Alttiere je… oder "Zu wenige…, falls n>free
                if(n>LoadLimit)return "Der Fang passt nicht in den Korb.";  // ↳ Liefert "Der Fang passt nicht in den Korb.", falls n>LoadLimit
                if(n>Capacity-Stock)return n-(Capacity-Stock)==1?"Im Lager fehlt 1 Platz.":$"Im Lager fehlen {n-(Capacity-Stock)} Plätze.";  // ↳ Nennt fehlende Lagerplätze mit passender Einzahl (BP-105.06).
                if(pool.Quality<30)return "Pflege zuerst das Gewässer.";  // ↳ Liefert "Pflege zuerst das Gewässer.", falls pool.Quality<30
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            case "fish_stock":  // ↳ Behandelt den Wert "fish_stock"
                if(n>space)return "Der Besatz übersteigt den Platz im Teich.";  // ↳ Liefert "Der Besatz übersteigt den Platz im Teich…, falls n>space
                if(pool.Quality<Fishery.SpeciesOf(j.K).Minimum)return "Erst die Wasserqualität verbessern.";  // ↳ Liefert "Erst die Wasserqualität verbessern.", falls pool.Quality<Fishery.SpeciesOf(j.K)…
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            case "fish_filter":  // ↳ Behandelt den Wert "fish_filter"
                if(n!=1||pool.Reeds)return "Ein Pflanzfilter ist bereits vorhanden.";  // ↳ Liefert "Ein Pflanzfilter ist bereits vorhanden.", falls n!=1||pool.Reeds
                if(space<2*b.Modules)return $"Die Uferzone braucht {b.Modules*2} freie Plätze.";  // ↳ Liefert $"Die Uferzone braucht {b.Modules*2} freie…, falls space<2*b.Modules
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            case "fish_clean":  // ↳ Behandelt den Wert "fish_clean"
                if(n!=1||pool.Quality==100||pool.Cleaned)return "Heute ist keine weitere Pflege nötig.";  // ↳ Liefert "Heute ist keine weitere Pflege nötig.", falls n!=1||pool.Quality==100||pool.Cleaned
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            case "fish_feed":  // ↳ Behandelt den Wert "fish_feed"
                if(n!=1||pool.Total==0||pool.FedToday)return "Nur einmal täglich bei Besatz zufüttern.";  // ↳ Liefert "Nur einmal täglich bei Besatz zufüttern.", falls n!=1||pool.Total==0||pool.FedToday
                if(pool.Total==pool.Adults)return "Zufutter hilft nur beim Wachstum der Jungfische.";  // ↳ Liefert "Zufutter hilft nur beim Wachstum der…, falls pool.Total==pool.Adults
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            case "fish_probe":  // ↳ Wasser messen (BP-047.11)
                if(n!=1||pool.Probed==F.Day)return "Das Wasser ist heute bereits gemessen.";  // ↳ Eine Messung je Tag genügt, das Wasser ändert sich erst nachts.
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            case "fish_skim":  // ↳ Laub abschöpfen (BP-047.06)
                if(n!=1||pool.Floating==0)return "Auf dem Wasser schwimmt kein Laub.";  // ↳ Ohne Laub keine Arbeit.
                if(ReachableLeaves(b.Id)==0)return "Das Laub treibt außerhalb der Reichweite des Keschers.";  // ↳ Vom Steg aus reicht der Kescher drei Meter weit.
                if(LeafRoom(b)==0)return "Am Steg ist kein freier Boden für das Laub.";  // ↳ Das Laub braucht einen Ablageplatz am Ufer.
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            case "fish_give":  // ↳ Behandelt den Wert "fish_give"
                if(pool.Total==0||n!=pool.Total)return "Der Besatz hat sich geändert. Prüfe die Abgabe erneut.";  // ↳ Liefert "Der Besatz hat sich geändert. Prüfe die…, falls pool.Total==0||n!=pool.Total
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            default:return "Unbekannte Arbeit am Gewässer.";  // ↳ Behandelt alle übrigen Werte
        }  // ↳ Ende von Fallunterscheidung für j.Tool
        if(checkout&&cost>F.Money)return $"Es fehlen {Euro.Show(cost-F.Money)}.";  // ↳ Liefert $"Es fehlen {Euro.Show(cost-F.Money)}.", falls checkout&&cost>F.Money
        if(checkout&&!Euro.Valid(F.Log.Cost+cost))return "Heutiger Buchungsrahmen ausgeschöpft.";  // ↳ Liefert "Heutiger Buchungsrahmen ausgeschöpft.", falls checkout&&!Euro.Valid(F.Log.Cost+cost)
        return "";  // ↳ Liefert ""
    }  // ↳ Ende von CheckFishing

    public double FishingWalk(TaskOrder j){  // ↳ Definiert FishingWalk mit Rückgabetyp double
        if(Map.Find(Player.At,j.Goal) is not {} road)return -1;  // ↳ Liefert -1, falls Map.Find(Player.At,j.Goal) is not {}…
        double minutes=0;var p=Player.At;  // ↳ Initialisiert minutes mit 0
        foreach(var step in road){minutes+=Map.Cost(p,step)*ClockRate;p=step;}  // ↳ Verarbeitet jedes step aus road
        return minutes;  // ↳ Liefert minutes
    }  // ↳ Ende von FishingWalk
    public Result Fish(FishQuote plan){  // ↳ Definiert Fish mit Rückgabetyp Result
        var j=plan.Order;  // ↳ Initialisiert j mit plan.Order
        var live=PreviewFishing(j.Id,j.Tool,j.K,j.Units,j.Q);  // ↳ Vergleicht mit dem heutigen Angebot einschließlich der Futtergabe.
        if(!live.Ok)return No(live.Problem);  // ↳ Ruft No mit live.Problem auf, falls !live.Ok
        if(plan!=live)return No("Das Angebot hat sich geändert. Prüfe Besatz und Preis.");  // ↳ Meldet die Ablehnung „Das Angebot hat sich geändert. Prüfe Besatz und Preis.“, falls plan!=live
        var walk=FishingWalk(j);  // ↳ Initialisiert walk mit FishingWalk(j)
        if(walk<0)return No("Kein erreichbarer Uferzugang.");  // ↳ Meldet die Ablehnung „Kein erreichbarer Uferzugang.“, falls walk<0
        if(F.Minutes+walk+Length(j)*ClockRate/.8+.2>=1440)return No("Mit dem Weg zum Wasser reicht die Zeit heute nicht mehr.");  // ↳ Meldet die Ablehnung „Mit dem Weg zum Wasser reicht die Zeit heute nicht mehr.“, falls F.Minutes+walk+Length(j)*ClockRate/.8+…
        Player.Jobs.Add(j);Revision++;  // ↳ Ergänzt j in Player.Jobs
        return Yes($"{Label(j.Tool)}   ·   Abrechnung erst am Wasser.");  // ↳ Ruft Yes auf
    }  // ↳ Ende von Fish
    internal bool ValidFishing(TaskOrder j){  // ↳ Definiert ValidFishing mit Rückgabetyp bool
        if(PoolAt(j.Id) is not {} p||By(j.Id) is not {} b)return false;  // ↳ Liefert false, falls PoolAt(j.Id) is not {} p||By(j.Id) is…
        return CheckFishing(j,b,p,p.Catchable(j.K,b.Kind=="lake"),p.Capacity(b)-p.Total,0,false)=="";  // ↳ Liefert CheckFishing(j,b,p,p.Catchable(j.K,b.Kind=…
    }  // ↳ Ende von ValidFishing
    Result FinishFishing(TaskOrder j){  // ↳ Definiert FinishFishing mit Rückgabetyp Result
        var p=PoolAt(j.Id)!;  // ↳ Initialisiert p mit PoolAt(j.Id)!
        var b=By(j.Id)!;  // ↳ Initialisiert b mit By(j.Id)!
        var quote=FishingQuote(j.Id,j.Tool,j.K,j.Units,false,j.Q);  // ↳ Rechnet am Ufer mit derselben Gabe wie im Auftrag.
        string error=quote.Problem;  // ↳ Initialisiert error mit quote.Problem
        if(Player.At!=b.Door||error!="")return No(error==""?"Ufer nicht erreicht.":error);  // ↳ Ruft No auf, falls Player.At!=b.Door||error!=""
        int n=j.Units;  // ↳ Initialisiert n mit j.Units
        var group=p.Group(j.K);  // ↳ Initialisiert group mit p.Group(j.K)
        string name=Content.Goods[j.K].Name;  // ↳ Initialisiert name mit Content.Goods[j.K].Name
        switch(j.Tool){  // ↳ Wählt den Fall für j.Tool
            case "fish_stock":  // ↳ Behandelt den Wert "fish_stock"
                Pay("Teichbesatz",quote.Cost);  // ↳ Ruft Pay auf
                group.Added+=n;  // ↳ Ergänzt group.Added um n
                for(int i=0;i<n;i++)group.Young.Add(0);  // ↳ Wiederholt den Schritt, solange i<n
                return Yes($"{n} × {name} eingesetzt   ·   −{Euro.Show(quote.Cost)}");  // ↳ Ruft Yes auf
            case "fish_feed":  // ↳ Behandelt den Wert "fish_feed"
                Pay("Teichfutter",quote.Cost);  // ↳ Ruft Pay auf
                FeedPond(p,b,j.Q);  // ↳ Fresslust nach Wassertemperatur bestimmt Sättigung und Futterreste.
                return Yes((p.Fed?"Jungfische satt":"Jungfische versorgt")+(p.Rest>0?$"   ·   {PondCare.Tenths(p.Rest)} Portionen Futterreste":"   ·   ohne Futterreste")+$"   ·   −{Euro.Show(quote.Cost)}");  // ↳ Nennt Sättigung und Reste.
            case "fish_probe":{  // ↳ Wasser messen
                int warmth=(int)Math.Round(PondWater(p,b)*10);  // ↳ Thermometer am Steg, auf Zehntelgrad.
                p.Warmth??=warmth;p.Probed=F.Day;p.Probe=warmth;  // ↳ Hält Tag und Ergebnis fest.
                double t=warmth/10.0;  // ↳ Gemessene Temperatur.
                return Yes($"Wasser {PondCare.Tenths(warmth)} °C   ·   Fresslust {(int)Math.Round(PondCare.Appetite(t)*100)} %   ·   empfohlen {PondCare.Advice(t)*10} % der Ration");  // ↳ Nennt Messwert und Empfehlung.
            }  // ↳ Ende von fish_probe
            case "fish_skim":{  // ↳ Laub abschöpfen
                int room=LeafRoom(b),taken=0;  // ↳ Platz am Ufer und abgeschöpfte Menge.
                var leaves=p.Leaves!;  // ↳ Schwimmendes Laub, die Prüfung verlangt welches in Reichweite.
                for(int i=0;i<leaves.Count&&taken<room;i++){  // ↳ In Landereihenfolge, bis der Platz am Ufer erschöpft ist.
                    if(!InReach(b,leaves[i].Cell))continue;  // ↳ Nur Laub in Reichweite des Stegs.
                    int part=Math.Min(leaves[i].N,room-taken);taken+=part;  // ↳ Nimmt so viel, wie abgelegt werden kann.
                    leaves[i]=leaves[i] with{N=leaves[i].N-part};  // ↳ Verringert die Menge auf dem Wasser.
                }  // ↳ Ende von Zählschleife
                leaves.RemoveAll(l=>l.N==0);  // ↳ Entfernt leer gewordene Laubfelder.
                if(leaves.Count==0)p.Leaves=null;  // ↳ Ohne Laub entfällt die Liste.
                p.LeafOut+=taken;  // ↳ Laubbilanz des Teichs.
                PileLeaves(b,taken);  // ↳ Legt das Laub am Ufer ab, dort verrottet es zu Humus.
                int near=ReachableLeaves(b.Id),far=p.Floating-near;  // ↳ Was danach noch schwimmt.
                return Yes($"{PondCare.Kilos(taken)} Laub abgeschöpft und am Ufer abgelegt"+(near>0?$"   ·   {PondCare.Kilos(near)} finden am Steg keinen Platz":"")+(far>0?$"   ·   {PondCare.Kilos(far)} außer Reichweite":""));  // ↳ Nennt Menge, Verbleib und Rest im Teich.
            }  // ↳ Ende von fish_skim
            case "fish_filter":  // ↳ Behandelt den Wert "fish_filter"
                Pay("Pflanzfilter",quote.Cost);p.Reeds=true;  // ↳ Ruft Pay auf
                return Yes($"Bepflanzte Uferzone   ·   {(p.Capacity(b)==1?"1 Platz verbleibt":$"{p.Capacity(b)} Plätze verbleiben")}   ·   −{Euro.Show(quote.Cost)}");  // ↳ Ruft Yes auf
            case "fish_clean":  // ↳ Behandelt den Wert "fish_clean"
                p.Cleaned=true;p.Quality=Math.Min(100,p.Quality+28);  // ↳ Setzt p.Cleaned auf true
                return Yes($"Ufer gepflegt   ·   Wasserqualität {p.Quality} %");  // ↳ Ruft Yes auf
            case "fish_give":  // ↳ Behandelt den Wert "fish_give"
                foreach(var g in new[]{p.Carp,p.Tench}){  // ↳ Verarbeitet jedes g aus new[]{p.Carp,p.Tench}
                    g.Given+=g.Total;g.Adults=0;g.Clock=0;g.Young.Clear();  // ↳ Ergänzt g.Given um g.Total
                }  // ↳ Ende von Schleife über new[]{p.Carp,p.Tench}
                p.Fed=false;p.Dose=p.Rest=p.FeedLoad=0;  // ↳ Ohne Fische bleibt auch keine Futtergabe offen.
                return Yes($"{n} Fische unentgeltlich an die Teichwirtschaft abgegeben.");  // ↳ Ruft Yes auf
            case "fish_catch":  // ↳ Behandelt den Wert "fish_catch"
                Pay("Angeln",quote.Cost);  // ↳ Ruft Pay auf
                if(b.Kind=="lake")p.Taken+=n;  // ↳ Ergänzt p.Taken um n, falls b.Kind=="lake"
                group.Adults-=n;group.Caught+=n;  // ↳ Zieht n von group.Adults ab
                if(group.Adults<2)group.Clock=0;  // ↳ Setzt group.Clock auf 0, falls group.Adults<2
                int q=p.Grade,bag=Math.Min(F.Free(true),n);  // ↳ Legt q, bag vom Typ int an
                F.Bag[j.K][q]+=bag;F.House[j.K][q]+=n-bag;  // ↳ Ergänzt F.Bag[j.K][q] um bag
                F.Collection[j.K]=F.Collection.GetValueOrDefault(j.K)+n;  // ↳ Setzt F.Collection[j.K] auf F.Collection.GetValueOrDefault(j.K)+n
                F.Log.Harvest[j.K]=F.Log.Harvest.GetValueOrDefault(j.K)+n;  // ↳ Setzt F.Log.Harvest[j.K] auf F.Log.Harvest.GetValueOrDefault(j.K)+n
                F.Log.Grades[q]+=n;  // ↳ Ergänzt F.Log.Grades[q] um n
                Collect(j.K,q);  // ↳ Karpfen und Schleie aus Teich und Dorfsee kommen ins Sammelbuch (BP-090.05).
                S.Lots.Add(new(F.Next++,j.K,q,n,F.Day,F.Day+ShelfLife(j.K)-1){Source=j.Id});  // ↳ Ergänzt new(F.Next++,j.K,q,n,F.Day,F.Day… in S.Lots
                return Yes($"{n} × {name} im Korb   ·   bis Tag {F.Day+1}   ·   −{Euro.Show(quote.Cost)}");  // ↳ Ruft Yes auf
            default:return No("Unbekannte Teicharbeit.");  // ↳ Behandelt alle übrigen Werte
        }  // ↳ Ende von Fallunterscheidung für j.Tool
    }  // ↳ Ende von FinishFishing

    // Reproduction needs a real pair, free habitat and sustained water quality.
    // The two groups share the same capacity. Alternate priority on the last free spot.
    void PoolNight(){  // ↳ Definiert die Aktion PoolNight
        foreach(var p in Waters.Pools){  // ↳ Verarbeitet jedes p aus Waters.Pools
            var b=By(p.Id)!;  // ↳ Initialisiert b mit By(p.Id)!
            var (stress,deaths)=OwnPond(b)?PondNight(p,b):(false,0);  // ↳ Wasser, Eis, Strom, Laub und Sauerstoff der Nacht (BP-047.06, 047.09, 047.10).
            int quality=p.NextQuality(b,F.Weather,F.Season);  // ↳ Initialisiert quality mit p.NextQuality(b,F.Weather,F.Season)
            for(int i=0;i<2;i++){  // ↳ Wiederholt den Schritt, solange i<2
                var f=Fishery.Species[(F.Day+i)%2];  // ↳ Initialisiert f mit Fishery.Species[(F.Day+i)%2]
                var g=p.Group(f.Key);  // ↳ Initialisiert g mit p.Group(f.Key)
                int growth=stress?0:p.Growth(f,F.Season);  // ↳ Bei Sauerstoffmangel wächst kein Jungfisch.
                for(int ix=g.Young.Count-1;ix>=0;ix--){  // ↳ Wiederholt den Schritt, solange ix>=0
                    g.Young[ix]+=growth;  // ↳ Ergänzt g.Young[ix] um growth
                    if(g.Young[ix]<f.Growth)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls g.Young[ix]<f.Growth
                    g.Young.RemoveAt(ix);g.Adults++;  // ↳ Ruft g.Young.RemoveAt mit ix auf
                }  // ↳ Ende von Zählschleife
                if(stress||g.Adults<2||p.Total>=p.Capacity(b)||p.Quality<65||F.Season==3)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls g.Adults<2||p.Total>=p.Capacity(b)||p…
                if(++g.Clock<f.Breeding)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls ++g.Clock<f.Breeding
                g.Clock=0;g.Young.Add(0);g.Born++;  // ↳ Setzt g.Clock auf 0
                if(b.Owner==0&&F.Log.Events.Count<500)F.Log.Events.Add($"Teich {b.Id}   ·   Nachwuchs bei {Content.Goods[f.Key].Name}");  // ↳ Ergänzt $"Teich {b.Id} · Nachwuchs bei… in F.Log.Events, falls b.Owner==0&&F.Log.Events.Count<500
            }  // ↳ Ende von Zählschleife
            for(int k=0;k<deaths&&p.Total>0;k++)LoseFish(p,b);  // ↳ Starker Mangel kostet einen Fisch.
            p.Quality=quality;p.Cleaned=false;p.Fed=false;p.Taken=0;p.Dose=p.Rest=p.FeedLoad=0;  // ↳ Die Tagesarbeiten beginnen morgen neu.
        }  // ↳ Ende von Schleife über Waters.Pools
    }  // ↳ Ende von PoolNight

    internal static void ValidatePools(State s){  // ↳ Definiert die Aktion ValidatePools
        var farm=s.Farm;  // ↳ Initialisiert farm mit s.Farm
        var waters=s.Fishery!;  // ↳ Initialisiert waters mit s.Fishery!
        var sites=s.Sites.Where(b=>b.Kind is "pond" or "lake").ToDictionary(b=>b.Id);  // ↳ Initialisiert sites mit s.Sites.Where(b=>b.Kind is "pond" or…
        void Check(bool valid){  // ↳ Definiert die lokale Funktion Check
            if(!valid)throw new InvalidDataException("Ungültige Fischerei oder Bestandsbilanz.");  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls !valid
        }  // ↳ Ende von Check
        Check(waters.Since>=1&&waters.Since<=farm.Day&&sites.Count==waters.Pools.Count&&  // ↳ Prüft waters.Since>=1&&waters.Since<…
            sites.Values.Count(b=>b.Kind=="lake")== (waters.Lake?1:0));  // ↳ Verknüpft die Teilausdrücke mit ==
        foreach(var spec in Fishery.Species)  // ↳ Verarbeitet jedes spec aus Fishery.Species
            Check(waters.Pools.Sum(p=>(long)p.Group(spec.Key).Caught)<=farm.Collection.GetValueOrDefault(spec.Key));  // ↳ Prüft waters.Pools.Sum(p=>(long)p…
        foreach(var p in waters.Pools){  // ↳ Verarbeitet jedes p aus waters.Pools
            Check(sites.Remove(p.Id,out var b));  // ↳ Prüft sites.Remove(p.Id,out var b)
            bool lake=b!.Kind=="lake";  // ↳ Initialisiert lake mit b!.Kind=="lake"
            var initial=Pool.Municipal(b,s.Seed);  // ↳ Initialisiert initial mit Pool.Municipal(b,s.Seed)
            int max=p.Capacity(b);  // ↳ Initialisiert max mit p.Capacity(b)
            Check(p.Quality is >=0 and <=100&&p.Taken>=0&&p.Taken<=(lake?2:0)&&  // ↳ Prüft p.Quality is >=0 and <=100&&p…
                (!lake||!p.Fed&&!p.Cleaned&&!p.Reeds)&&(!p.Fed||p.Total>0));  // ↳ Ergänzt die Argumente von Check
            foreach(var spec in Fishery.Species){  // ↳ Verarbeitet jedes spec aus Fishery.Species
                var g=p.Group(spec.Key);  // ↳ Initialisiert g mit p.Group(spec.Key)
                long start=lake?initial.Group(spec.Key).Adults:0;  // ↳ Initialisiert start mit je nach lake entweder initial.Group… oder 0
                Check(g.Adults>=0&&g.Adults<=max&&g.Young.Count<=max&&g.Young.All(x=>x>=0&&x<spec.Growth)&&  // ↳ Prüft g.Adults>=0&&g.Adults<=max&&g…
                    g.Clock>=0&&g.Clock<spec.Breeding&&(g.Adults>=2||g.Clock==0)&&  // ↳ Verknüpft die Teilausdrücke mit >=
                    g.Added>=0&&g.Born>=0&&g.Born<=farm.Day/spec.Breeding&&g.Caught>=0&&g.Given>=0&&  // ↳ Verknüpft die Teilausdrücke mit >=
                    (!lake||g.Adults>=2&&g.Given==0&&g.Added==0)&&  // ↳ Ergänzt die Argumente von Check
                    g.Died>=0&&start+g.Added+g.Born-g.Caught-g.Given-g.Died==g.Total);  // ↳ Verknüpft die Teilausdrücke mit ==
            }  // ↳ Ende von Schleife über Fishery.Species
            Check(p.Total<=max&&(!lake||p.Taken<=p.Carp.Caught+p.Tench.Caught)&&ValidPondCare(p,b!,farm.Day));  // ↳ Prüft Besatzgrenze, Tageskarte und die Teichpflege mit Gerät, Bestand und Laubbilanz.
        }  // ↳ Ende von Schleife über waters.Pools
    }  // ↳ Ende von ValidatePools
}  // ↳ Ende von Valley
