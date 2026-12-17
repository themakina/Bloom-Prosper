using Bloom;
namespace Tal;

public sealed record Grocery(int Household,int Lot,string K,int Q,int N,int Bought,int Until);
public sealed record StandBid(int Person,int Units,decimal Limit,double Metres,int Fresh,int Likes,int Supplies,string Reason)
{
    public bool Accepts=>Reason=="";
    // Aufschlag oder Abschlag in Prozent aus dem Vertrauen des Haushalts.
    public int Trust {get;init;}
    public int DemandBoost {get;init;}
    internal int BidPoints {get;init;}
    internal double Wait {get;init;}
    public int Loyal {get;init;}
    // Prozentpunkte für ein gültiges Schausiegel des Erzeugnisses.
    public int Seal {get;init;}
    // Prozentpunkte für einen laufenden Schwerpunkt des Hofs in der Schauklasse des Erzeugnisses.
    public int Focus {get;init;}
}

public sealed record StandSheet(IReadOnlyList<StandBid> Bids,IReadOnlyDictionary<int,Trade> Deals,Trade? Preferred);

// Percentage points relative to the market value of the complete lot.
// A sixth unit of household need is possible only during regional scarcity.
internal static class StandPricing
{
    internal const int Preference=21, Need=3;
    internal const decimal MaxUnit=200m;
    internal static int NormalCap(bool liked)=>124+(liked?Preference:0);
    internal static int AgreementCap(bool liked)=>NormalCap(liked)+Need+DryLedger.TrustLimit;

    internal static int Basic(int fresh,int preference,int needed,int stored,double metres)=>
        97+preference+fresh*12/100+Need*needed-4*stored-(int)Math.Min(14,metres*.25);
}

public sealed partial class Valley
{
    // Bounded household inventory. Only the regional outlets can forward
    // bulk purchases. A direct, individually priced sale needs a real buyer.
    public const int CupboardSize=6;
    public int Pantry(int id)=>S.Flow?.Food.Where(x=>x.Household==id).Sum(x=>x.N)??0;
    public int Consumption(int id)=>id switch{2=>3,3=>2,4=>1,5=>2,_=>0};
    void ReceiveFood(int id,IEnumerable<(Lot lot,int n)> stock,bool regional){
        int space=CupboardSize-Pantry(id);
        foreach(var (l,n) in stock){
            int stored=Math.Min(space,n);
            if(stored>0)Ledger.Food.Add(new(id,l.Origin,l.K,l.Q,stored,F.Day,l.Until));
            NoteServed(id,n,l.Q);
            Ledger.Purchases+=n;
            if(regional)Ledger.Forwarded+=n-stored;
            else if(n>stored)throw new InvalidOperationException("Vorratsplatz fehlt.");
            space-=stored;
        }
    }
    void Meals(){
        for(int id=2;id<=5;id++){
            int need=Consumption(id);
            foreach(var food in Ledger.Food.Where(x=>x.Household==id).OrderBy(x=>x.Until).ThenBy(x=>x.Lot).ToArray()){
                if(need==0)break;
                int n=Math.Min(need,food.N);
                need-=n;Ledger.Used+=n;
                int index=Ledger.Food.IndexOf(food);
                if(n==food.N)Ledger.Food.RemoveAt(index);else Ledger.Food[index]=food with{N=food.N-n};
            }
        }
        Ledger.Discarded+=Ledger.Food.Where(g=>g.Until<=F.Day).Sum(g=>g.N);
        Ledger.Food.RemoveAll(g=>g.Until<=F.Day);
    }
    static bool ValidMeals(State s,Logistics p){
        if(p.Food.Count>4*CupboardSize||p.Purchases<0||p.Used<0||p.Discarded<0||p.Forwarded<0||
           p.Food.Any(g=>g.Household is <2 or >5||g.Lot<1||g.Lot>=s.Farm.Next||g.N is <1 or >CupboardSize||
               g.Q is <0 or >2||!Produce(g.K)||g.Bought<1||g.Bought>s.Farm.Day||g.Until<s.Farm.Day||g.Until-g.Bought>365))return false;
        return p.Food.GroupBy(g=>g.Household).All(group=>group.Sum(g=>g.N)<=CupboardSize)&&
            p.Purchases==(long)p.Used+p.Discarded+p.Forwarded+p.Food.Sum(g=>g.N)&&p.Purchases<=p.Sales;
    }

    // Only the input price is a player's choice. Each household weighs the
    // same lots that would be dispatched, its current needs and its walk.
    public IReadOnlyList<StandBid> Bids(int id,string k,int q,int n,decimal ask){
        if(By(id) is not {Kind:"stand",Owner:0} stand||!Produce(k)||q is <0 or >2||n is <1 or >24||
            !Euro.Valid(ask)||AvailableStock(k,q)<n||IngredientHeld(k,q))return [];
        var lots=Allocate(k,q,n).Select(key=>FindLot(key)!).ToArray();
        if(lots.Length!=n)return [];
        var age=lots.Sum(FreshPercent)/n;
        decimal market=Game.Value(k,q,n);
        var offers=new List<StandBid>();
        int seal=Seal(k),focus=Focus(k);
        foreach(var a in Buyers){
            int same=S.Flow?.Food.Where(x=>x.Household==a.Id&&x.K==k).Sum(x=>x.N)??0;
            int demand=Demand(a.Id),like=Favorite(a.Id,k)?StandPricing.Preference:0;
            var route=CustomerPath(a,stand);
            double distance=route?.Metres??0;
            int basic=StandPricing.Basic(age,like,demand,same,distance);
            // Do not let a negative relationship create more headroom for the
            // daily focus, or a positive one displace an earned demand bonus.
            int boost=DemandPull(k,like>0,basic);
            int trust=TrustBonus(a.Id),loyal=Loyalty(a.Id);
            int points=basic+boost+trust+loyal+seal+focus;
            decimal value=Euro.Round(market*points/100);
            decimal budget=Math.Min(value,a.Wallet);
            decimal limit=Math.Min(StandPricing.MaxUnit,decimal.Floor(budget*100/n)/100);
            string reason=route==null?"Kein Zugang":demand<n?"Vorrat reicht":a.Wallet<ask*n?"Etat zu klein":
                limit<ask?"Preis zu hoch":"";
            offers.Add(new(a.Id,demand,limit,distance,age,like,same,reason){Wait=route?.Seconds??0,Trust=trust,DemandBoost=boost,Loyal=loyal,Seal=seal,Focus=focus,BidPoints=points});
        }
        return offers.OrderByDescending(x=>x.Accepts).ThenByDescending(x=>x.Limit).ThenBy(x=>x.Metres).ThenBy(x=>x.Person).ToArray();
    }
    // One quote for the whole comparison. There is no cache in the
    // simulation: Ship obtains a new quote for the actual selected customer.
    public StandSheet CompareStand(int id,string key,int q,int units,bool staff,decimal ask){
        var bids=Bids(id,key,q,units,ask);
        var deals=new Dictionary<int,Trade>();
        Trade? preferred=null;
        var seller=staff?Helper:Player;
        if(bids.Any(b=>b.Accepts)&&CanSell(seller,staff)&&units<=TransportLimit(staff)&&
           SellerPath(seller,By(id)!) is {} walk){
            foreach(var bid in bids){
                decimal price=ask==0?bid.Limit:ask;
                if(!bid.Accepts||price<=0||price>bid.Limit)continue;
                double minutes=(Math.Max(walk.Seconds,bid.Wait)+Duration("sell"))*ClockRate;
                var deal=new Trade(id,bid.Person,key,q,units,price*units,walk.Metres,minutes,staff)
                    {UnitPrice=price,SelectedBuyer=bid.Person,BidPoints=bid.BidPoints};
                deals.Add(bid.Person,deal);
                if(preferred==null&&ask>0)preferred=deal with{SelectedBuyer=0};
            }
        }
        return new(bids,deals,preferred);
    }

    // Acceptance survives midnight. Never allow a forged price above the
    // strongest possible individual bid, even when reloading a night trip.
    internal bool AgreedAtStand(TaskOrder sale,Site stand,decimal market){
        if(stand.Kind!="stand"||stand.Owner!=0||sale.Buyer is <2 or >5||!Euro.Valid(sale.UnitPrice))return false;
        decimal due=sale.UnitPrice*sale.Units;
        if(!sale.Direct)return sale.BidPoints==0&&due<=market+Bonus(sale,market);
        // Legacy tasks predate the two weather-related modifiers. Never give
        // such a task new price headroom just because the format was extended.
        int limit=sale.BidPoints==0?
            StandPricing.NormalCap(Favorite(sale.Buyer,sale.K))+LoyaltyBound(sale.Buyer):sale.BidPoints;
        if(limit<=0||limit>StandCeiling(sale.Buyer,sale.K)||sale.UnitPrice>StandPricing.MaxUnit)return false;
        return sale.Request==0&&sale.Cents&&sale.Units<=CupboardSize-Pantry(sale.Buyer)&&
            due<=Euro.Round(market*limit/100);
    }
}
