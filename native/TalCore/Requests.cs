using Bloom;
using static Bloom.Result;
namespace Tal;

public sealed partial class Valley : IBuyerDelivery
{
    // Step runs before the valley removes yesterday's spoiled lots. Never offer them.
    public (int Units,int Grade) SelectBatch(string key,int limit) =>
        S.Lots.Where(l=>l.K==key&&l.Until>=F.Day&&!IngredientHeld(key,l.Q)&&Free(l)>0)
            .GroupBy(l=>l.Q)
            .Select(g=>(Units:Math.Min(limit,g.Sum(Free)),Grade:g.Key,Due:g.Min(l=>l.Until)))
            .OrderByDescending(x=>x.Units).ThenBy(x=>x.Due).ThenBy(x=>x.Grade)
            .Select(x=>(x.Units,x.Grade)).FirstOrDefault();

    // Local residents collect for the businesses. Their private accounts stay separate.
    public Agent Courier(Offer offer)=>S.People[offer.Buyer switch{
        "inn"=>2,"mill"=>3,"cafe"=>4,"market"=>5,_=>throw new InvalidDataException("Unbekannter Betrieb")
    }];
    public Result ToggleRequests(){
        F.Options.Opportunities=!F.Options.Opportunities;
        Revision++;
        return Yes(F.Options.Opportunities?"Ab morgen sind neue Anfragen möglich.":
            "Neue Anfragen pausiert. Laufende Angebote bleiben gültig.");
    }
    public Trade? RequestQuote(bool staff=false)=>F.World.Open is {} o?
        Quote(Market.Id,o.K,o.Grade,o.N,staff,o):null;

    internal bool MatchesRequest(TaskOrder job)=>F.World.Open is {} o&&job.Request==o.Id&&
        job.Id==Market.Id&&job.Goal==Market.Door&&job.K==o.K&&job.Q==o.Grade&&job.Units==o.N&&
        job.Buyer==Courier(o).Id;

    public bool AtCounter(Offer offer){
        var courier=Courier(offer);
        var seller=Helper.Jobs.FirstOrDefault()?.Request==offer.Id?Helper:Player;
        return seller.Jobs.FirstOrDefault() is {Tool:"sell"} job&&MatchesRequest(job)&&
            seller.At==job.Goal&&seller.Next==null&&seller.Work+1e-8>=Length(job)&&
            courier.Next==null&&courier.At==Counter(Market)&&
            courier.Jobs.FirstOrDefault()==new TaskOrder("meet",courier.At,Market.Id){Request=offer.Id}&&
            ValidDispatch();
    }

    // Verify the independent business RNG in O(log days), also for very old farms.
    static uint RegionSeed(uint seed,int draws){
        uint mul=1664525,inc=1013904223;
        unchecked{
            for(;draws>0;draws>>=1){
                if((draws&1)!=0)seed=seed*mul+inc;
                inc*=(mul+1);mul*=mul;
            }
        }
        return seed;
    }
    internal static bool ValidRequests(Farm f,uint initial){
        var w=f.World;
        var buyers=Content.Buyers;
        if(w.Draws<0||w.Draws>=f.Day||w.Seed!=RegionSeed(initial,w.Draws)||
            w.Deliveries<0||w.Deliveries>w.Draws||w.Deliveries!=f.Stats["orders"]||
            w.Relations.Any(e=>!buyers.ContainsKey(e.Key)||e.Value<1||!w.Last.ContainsKey(e.Key))||
            w.Relations.Values.Sum(n=>(long)n)!=w.Deliveries||
            w.Last.Any(e=>!buyers.ContainsKey(e.Key)||e.Value<2||e.Value>f.Day)||
            w.Last.Count>w.Draws||f.Day>1&&w.Wallet.Count!=buyers.Count||
            w.Memory.Concat(w.News).Concat(w.Trace).Any(line=>line.Length>512))return false;
        if(w.Open is not {} o)return true;
        int age=f.Day-(o.Until-2);
        if(age is <0 or >2||f.Reports.Count<=age||w.Draws<=w.Deliveries||
            !buyers.TryGetValue(o.Buyer,out var b)||!b.Wants.Contains(o.K)||o.Grade is <0 or >2||
            o.N<1||o.N>b.Limit||w.Last.GetValueOrDefault(o.Buyer)!=f.Day-age||
            o.Reward<1||w.Wallet.GetValueOrDefault(o.Buyer)<o.Reward)return false;
        // Recreate the opening price on the actual issue date, even after other sales.
        var history=f.Market[o.K].History;
        if(history.Count<=age)return false;
        var report=f.Reports[^(age+1)];
        decimal opening=history[^(age+1)]+report.Delta[o.K];
        return report.Day==f.Day-age-1&&opening is >0 and <=500&&
            Euro.Valid(o.Reward)&&(o.Cents?
                o.Reward==ValleyDirector.RewardFor(opening,o.N,o.Grade,b,w.Relations.GetValueOrDefault(o.Buyer)):
                opening==decimal.Truncate(opening)&&o.Reward==ValleyDirector.RewardFor((int)opening,o.N,o.Grade,b,w.Relations.GetValueOrDefault(o.Buyer)));
    }
}
