using static Bloom.Result;
[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("Tal.Core")]
namespace Bloom;

public sealed partial class Game
{
    readonly Catalog content;
    public Catalog Book=>content;
    public Farm S {get;}
    public Game(Farm? farm=null,uint seed=3741):this(farm,seed,Data.Book){}
    public Game(Farm? farm,uint seed,Catalog catalog)
    {
        content=catalog;
        S=farm??Data.Copy(Book.Start);
        foreach(var t in S.Tiles)t.LocalBook=Book;
        if(farm==null){
            S.Schema=4;
            S.World.Seed=seed^0x18b06a15u;
            S.Rng=seed;
            foreach(var o in S.Orders)o.Customer=(int)(Rand()*Book.Customers.Length);
        }
    }
    double Rand(){
        S.Rng=unchecked(S.Rng*1664525u+1013904223u);
        return S.Rng/4294967296d;
    }
    static void Add(Dictionary<string,int> values,string key,int n)=>values[key]=values.GetValueOrDefault(key)+n;
    static void Add(Dictionary<string,decimal> values,string key,decimal n)=>values[key]=values.GetValueOrDefault(key)+n;
    // The only place that moves farm money. A cost object (article or product and its quantity)
    // may accompany the entry. Observers read the finished entry and never book themselves.
    internal Action<string,decimal,string,int>? Posted;
    internal void BookMoney(string name,decimal value,string item="",int units=0)
    {
        if (value is < -1_000_000_000m or > 1_000_000_000m || !Euro.Valid(Math.Abs(value)) ||
            !Euro.Valid(S.Money + value)) throw new ArgumentOutOfRangeException(nameof(value));
        S.Money+=value;
        Add(value<0?S.Log.Expense:S.Log.Income,name,Math.Abs(value));
        Posted?.Invoke(name,value,item,units);
    }
    // A transfer of principal affects liquidity, never sales or operating profit.
    // Validate the entire transfer before the first write.
    internal bool TransferCredit(decimal principal,decimal charge){
        var log=S.Log;
        if(principal is < -200 or >200||charge is <0 or >8||
           !Euro.Valid(Math.Abs(principal))||!Euro.Valid(charge)||
           !Euro.Valid(S.Money+principal-charge)||!Euro.Valid(log.Cost+charge)||
           !Euro.Valid(log.Borrowed+Math.Max(0,principal))||
           !Euro.Valid(log.Repaid+Math.Max(0,-principal)))return false;
        S.Money+=principal;
        if(principal>0)log.Borrowed+=principal;
        else log.Repaid-=principal;
        if(charge>0)BookMoney("Kreditzinsen",-charge);
        return true;
    }
    bool Put(string k,int q,int n)
    {
        if(n>S.Free(true)+S.Free(false))return false;
        int a=Math.Min(n,S.Free(true));
        S.Bag[k][q]+=a; S.House[k][q]+=n-a;
        return true;
    }
    void Take(string k,int q,int n)
    {
        int a=Math.Min(n,S.Bag[k][q]);
        S.Bag[k][q]-=a;S.House[k][q]-=n-a;
    }
    public Result Eat(string k,int q){
        if(!Book.Goods.ContainsKey(k)||q is <0 or >2||S.Stock(k,q)<1)return No("Keine Portion verfügbar.");
        Take(k,q,1);
        return Yes("Eine Portion verbraucht.");
    }
    public Result Transfer(string k,int q,int n,bool fromBag)
    {
        if(!Book.Goods.ContainsKey(k)||q is <0 or >2||n<1||S.Free(!fromBag)<n)return No("Zu wenig Platz.");
        var src=fromBag?S.Bag:S.House;
        var dst=fromBag?S.House:S.Bag;
        if(src[k][q]<n)return No("Nicht genug Vorrat.");
        src[k][q]-=n;dst[k][q]+=n;return Yes($"{n} umgelagert");
    }
    public decimal Cost(string k)=>Book.Crop(k)?Book.Goods[k].Seed:
        Book.Upgrades.TryGetValue(k,out var u)?u.Levels.ElementAtOrDefault(S.Up[k]):Book.Supplies.GetValueOrDefault(k)?.Cost??0;
    // The local wholesaler discounts seeds by 5% for 5–9 packs and 10% from 10.
    // Pricing and checkout both round once per line, never once per seed.
    public decimal PurchasePrice(string key,int units){
        if(units is <1 or >99)return 0;
        decimal total=Cost(key)*units;
        if(Deliveries==null||!Book.Crop(key))return total;
        return Euro.Round(total*(units>=10?.90m:units>=5?.95m:1m));
    }
    public Result Buy(string k,int n=1)
    {
        decimal cost=Cost(k);
        bool seed=Book.Crop(k),up=Book.Upgrades.ContainsKey(k);
        if(!Euro.Valid(cost)||cost==0||n is <1 or >99||up&&n!=1)return No("Kauf nicht möglich.");
        decimal total=PurchasePrice(k,n);
        if(!Euro.Valid(total)||total<=0||S.Money<total)return No("Zu wenig Geld.");
        (seed?S.Seeds:up?S.Up:S.Items)[k]+=n;
        BookMoney(seed?"Saatgut":up?"Ausbau":"Hofbedarf",-total,k,n);
        return Yes($"{(up?"Ausgebaut":"Eingekauft")}  ·  −{Euro.Show(total)}");
    }
    public decimal Price(string k,int q=1,int extra=0)=>Unit(k,q,extra,Deliveries!=null);
    // Preisaufschlüsselung (BP-066.05): dieselben Faktoren wie Unit, Schritt für Schritt aufmultipliziert.
    // Jeder Eintrag nennt den Einfluss mit seinem Prozentsatz und den Preis nach diesem Schritt.
    // Der letzte Preis ist genau Price(k,q,extra), damit die Zeilen auf den Cent aufgehen.
    public IReadOnlyList<(string Label,decimal Price)> PriceSteps(string k,int q=1,int extra=0){
        var g=Book.Goods[k];var m=S.Market[k];
        var steps=new List<(string Label,decimal Price)>{("Grundpreis",g.Base)};
        decimal p=g.Base;
        void Step(string label,decimal factor){
            if(factor==1)return;
            p*=factor;
            int percent=(int)Math.Round((factor-1)*100,MidpointRounding.AwayFromZero);
            steps.Add(($"{label} {(percent>=0?"+":"−")}{Math.Abs(percent)} %",p));
        }
        if(S.Options.Market){
            Step("Nachfrage am Markt",Decimals.From(m.Interest));
            if(g.Season.Contains(S.Season))Step("Jahreszeit",1.12m);
            if(S.Weather=="rain"&&k is "lettuce" or "berry")Step("Regenwetter",1.12m);
            int scarce=Math.Clamp(Scarcity?.Invoke(k)??0,0,100);
            if(scarce>0)Step("Knappheit im Tal",(100m+scarce)/100);
            decimal market=Math.Max(.55m,1-m.Supply*.032m),all=Math.Max(.55m,1-(m.Supply+extra)*.032m);
            Step("Angebot am Markt",market);
            if(all!=market)Step("Menge dieser Fahrt",all/market);
        }
        Step("Güte "+(q<Book.Quality.Length?Book.Quality[q]:q.ToString()),q==0?.8m:q==1?1:1.35m);
        steps[^1]=(steps[^1].Label,Price(k,q,extra));
        return steps;
    }
    decimal Unit(string k,int q,int extra,bool cents)
    {
        var g=Book.Goods[k];var m=S.Market[k];
        // A regional shortage raises the daily price. Without the hook the factor is exactly one.
        int scarce=S.Options.Market?Math.Clamp(Scarcity?.Invoke(k)??0,0,100):0;
        double d=!S.Options.Market?1:m.Interest*(g.Season.Contains(S.Season)?1.12:1)*(S.Weather=="rain"&&k is "lettuce" or "berry"?1.12:1);
        if(scarce>0)d*=1+scarce*.01;
        double factor=!S.Options.Market?1:Math.Max(.55,1-(m.Supply+extra)*.032);
        if(!cents)return Math.Max(1,(int)Math.Floor(.5+(double)g.Base*d*factor*(q==0?.8:q==1?1:1.35)));
        decimal demand=S.Options.Market?Decimals.From(m.Interest)*(g.Season.Contains(S.Season)?1.12m:1)*
            (S.Weather=="rain"&&k is "lettuce" or "berry"?1.12m:1):1;
        if(scarce>0)demand=demand*(100+scarce)/100;
        decimal supply=S.Options.Market?Math.Max(.55m,1-(m.Supply+extra)*.032m):1;
        return Math.Max(.01m,Euro.Round(g.Base*demand*supply*(q==0?.8m:q==1?1:1.35m)));
    }
    internal decimal LegacyValue(string k,int q,int n)=>Enumerable.Range(0,n).Sum(i=>Unit(k,q,i,false));
    public decimal Value(string k,int q,int n)=>Enumerable.Range(0,n).Sum(i=>Price(k,q,i));
    public Result Sell(string k,int q,int n)
    {
        if(!Book.Goods.ContainsKey(k)||q is <0 or >2||n<1||S.Stock(k,q)<n)return No("Nicht genügend Waren.");
        return BookSale(k,q,n,Value(k,q,n));
    }
    // Check the entire handover before splitting it across stock rows or bonus accounts.
    internal bool CanCreditSale(decimal value, int units) =>
        units > 0 && value > 0 && Euro.Valid(value) && Euro.Valid(S.Money + value) &&
        Euro.Valid(S.Stats["revenue"] + value) && Euro.Valid(S.Stats["sold"] + units) &&
        Euro.Valid(S.Log.Gain + value);

    internal Result BookSale(string k,int q,int n,decimal value){
        if(!Book.Goods.ContainsKey(k)||q is <0 or >2||
            !CanCreditSale(value,n)||
            S.Stock(k,q)<n)return No("Ungültige Abrechnung.");
        Take(k,q,n);
        if(S.Options.Market)S.Market[k].Supply+=n;
        S.Stats["sold"]+=n;S.Stats["revenue"]+=value;
        Add(S.Log.Sales,k,n);BookMoney("Markt",value,k,n);
        return Yes($"+{value} Münzen");
    }
    public Result Cook(string k,int q)=>CookWithStock(k,q,null);
    internal Result CookWithStock(string k,int q,Func<bool>? takeContainer)
    {
        if(!Book.Recipe(k)||!Euro.Valid(Book.Goods[k].Cost)||q is <0 or >2||S.Up["kitchen"]==0)return No("Wähle ein Rezept in der Küche.");
        var g=Book.Goods[k];
        if(S.Kitchen.Count>=3*S.Up["kitchen"])return No("Alle Küchenplätze sind belegt.");
        if(S.Money<g.Cost||S.Stock(g.Input,q)<g.Count)return No("Zutaten gleicher Qualität oder Münzen fehlen.");
        if(g.RequiresContainer&&takeContainer?.Invoke()!=true)return No("Das passende Gebinde fehlt.");
        Take(g.Input,q,g.Count); BookMoney("Verarbeitung",-g.Cost,k,1);
        S.Kitchen.Add(new(){Id=S.Next++,K=k,Q=q,Left=g.Nights});
        return Yes(g.Name+" angesetzt.");
    }
    public Result Collect(int id)
    {
        var j=S.Kitchen.Find(b=>b.Id==id);
        if(j==null||j.Left!=0)return No("Kein fertiges Glas.");
        if(!Put(j.K,j.Q,1))return No("Das Glas wartet, bis Platz ist.");
        S.Kitchen.Remove(j);return Yes("+1 "+Book.Goods[j.K].Name);
    }
    public Result Hens(string action)
    {
        var c=S.Chickens;
        if(action=="pet"){
            if(c.Pet)return No("Schon gestreichelt.");
            c.Pet=true;c.Joy=Math.Min(100,c.Joy+8);return Yes("Zutrauen gewonnen");
        }
        if(action=="feed"){
            if(c.Fed||S.Items["wheat"]<1)return No(c.Fed?"Schon gefüttert.":"Futter gibt es am Markt.");
            c.Fed=true;S.Items["wheat"]--;return Yes("Greta und Rosi haben gefressen.");
        }
        if(action!="collect"||c.Eggs==0)return No("Das Nest ist leer.");
        if(!Put("egg",1,c.Eggs))return No("Zu wenig Platz im Lager.");
        int n=c.Eggs;c.Eggs=0;S.Stats["eggs"]+=n;Add(S.Log.Harvest,"egg",n);S.Log.Grades[1]+=n;
        return Yes($"+{n} Eier");
    }
    public Result Gift(){
        if(S.DailySeed)return No("Morgen gibt es wieder Saatgut.");
        S.DailySeed=true;S.Seeds["radish"]+=2;return Yes("+2 Radieschensamen");
    }
    public Result Claim(string id)
    {
        var g=Book.Goals.FirstOrDefault(e=>e.Id==id);
        if(g==null||S.Claimed.Contains(id)||S.Stats[g.Stat]<g.Need||!Euro.Valid(g.Reward)||!Euro.Valid(S.Money+g.Reward))return No("Diese Prämie ist noch nicht verfügbar.");
        S.Claimed.Add(id);S.Fame+=2;BookMoney("Meilensteine",g.Reward);return Yes($"+{g.Reward} Münzen");
    }
    public Result Deliver(int id)
    {
        var o=S.Orders.Find(e=>e.Id==id);
        if(o==null||S.Amount(o.K)<o.N||!Euro.Valid(o.Reward)||!Euro.Valid(S.Money+o.Reward))return No("Die Lieferung ist noch unvollständig.");
        Fulfil(o.K,o.N,o.Reward);S.Orders.Remove(o);return Yes($"+{o.Reward} Münzen");
    }
    void Fulfil(string k,int n,decimal value){
        int left=n;
        for(int q=0;q<3;q++){
            int qty=Math.Min(left,S.Stock(k,q));Take(k,q,qty);left-=qty;
        }
        CreditOrder(k,n,value);
    }
    void CreditOrder(string k,int n,decimal value){
        S.Fame+=2;Add(S.Log.Sales,k,n);S.Stats["orders"]++;BookMoney("Lieferungen",value,k,n);
    }
    // BP-066.06 · A contract delivery is a sale on the deliveries account, possibly across several grades.
    // It is no request: the request count, its fame and the buyer relations stay with the requests.
    internal Result BookDelivery(string k,(int Q,int N)[] parts,decimal value){
        int n=parts.Sum(p=>p.N);
        if(!Book.Goods.ContainsKey(k)||parts.Length==0||parts.Select(p=>p.Q).Distinct().Count()!=parts.Length||
            parts.Any(p=>p.Q is <0 or >2||p.N<1||S.Stock(k,p.Q)<p.N)||!CanCreditSale(value,n))return No("Ungültige Abrechnung.");
        foreach(var (q,m) in parts)Take(k,q,m);
        if(S.Options.Market)S.Market[k].Supply+=n;
        S.Stats["sold"]+=n;S.Stats["revenue"]+=value;
        Add(S.Log.Sales,k,n);BookMoney("Lieferungen",value,k,n);
        return Yes(Euro.Show(value,true)+" für die Vertragslieferung");
    }
    void TopUpOrders()
    {
        var goods=Book.Goods.Keys.Where(k=>S.Up["kitchen"]!=0||!Book.Recipe(k)).ToArray();
        while(S.Orders.Count<3){
            var k=goods[(int)(Rand()*goods.Length)];
            int n=2+(int)(Rand()*4);
            S.Orders.Add(new(){Id=S.Next++,N=n,K=k,Customer=(int)(Rand()*Book.Customers.Length),Reward=Deliveries==null?Math.Ceiling(Book.Goods[k].Base*n*1.52m):Euro.Round(Book.Goods[k].Base*n*1.52m)});
        }
    }
}
