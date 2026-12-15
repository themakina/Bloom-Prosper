using Bloom;
using static Bloom.Result;
namespace Tal;

// A study lives for one pause only. Each row points to an ordinary executable
// quote. Unit ids bind FEFO sales to the very stock displayed to the player.
public sealed record SalePath(Manifest? Delivery,Trade? CounterSale,int[] Stock,int Due,int Day,double Start){
    public int Count=>Stock.Length;
    public decimal Value=>Delivery?.Value??CounterSale!.Price;
    public double Minutes=>Delivery?.Minutes??CounterSale!.Minutes;
    public double Budget=>Delivery?.Budget??(CounterSale!.Minutes+Valley.Turnaround(1));
    public int Required=>(int)Math.Ceiling(Budget);
    public double Metres=>Delivery?.Metres??CounterSale!.Metres;
    public bool Staff=>Delivery?.Options.Staff??CounterSale!.Staff;
    public int[] Buyers=>Delivery!=null?Delivery.Legs.Skip(1).Select(x=>x.Person).ToArray():[CounterSale!.Buyer];
}
public enum PathPriority { Revenue, Deadline, Distance, Expiry }
public sealed record WindowHelp(int? MoreTime,int? FewerUnits,int MaxUnits,int Shortest);
public sealed record SalesStudy(IReadOnlyList<SalePath> Options,string Note){
    // Use integer planning minutes rounded up. The same bound is shown by
    // the controls. No fresh path searches while changing the time slider.
    public WindowHelp? Adapt(int minutes,int minimum,SalePath? same=null){
        var rows=Select(PathPriority.Deadline,1440,1,same);
        if(rows.Length==0||rows.Any(x=>x.Count>=minimum&&x.Required<=minutes))return null;
        var enough=rows.FirstOrDefault(x=>x.Count>=minimum);
        return new(enough==null?null:enough.Required,
            rows.Where(x=>x.Required<=minutes).Max(x=>(int?)x.Count),
            rows.Max(x=>x.Count),rows[0].Required);
    }
    public SalePath[] Select(PathPriority order,int minutes,int minimum,SalePath? same=null){
        if(minutes<1||minutes>1440||minimum is <1 or >Valley.BarrowLimit)return [];
        var feasible=Options.Where(x=>x.Count>=minimum&&x.Required<=minutes);
        if(same!=null){
            // A count and product name alone cannot identify a load. Keep
            // different dates, varieties and grades separate, including splits.
            int[] cargo=same.Stock.Order().ToArray();
            feasible=feasible.Where(x=>x.Count==same.Count&&cargo.SequenceEqual(x.Stock.Order()));
        }
        var sorted=order switch{
            PathPriority.Revenue=>feasible.OrderByDescending(x=>x.Value).ThenBy(x=>x.Minutes),
            PathPriority.Deadline=>feasible.OrderBy(x=>x.Budget).ThenByDescending(x=>x.Value),
            PathPriority.Distance=>feasible.OrderBy(x=>x.Metres).ThenByDescending(x=>x.Value),
            PathPriority.Expiry=>feasible.OrderByDescending(x=>x.Due).ThenByDescending(x=>x.Value),
            _=>throw new ArgumentOutOfRangeException(nameof(order))
        };
        return sorted.ThenBy(x=>x.Metres).ToArray();
    }
}
public sealed partial class Valley
{
    public SalesStudy CompareSales(Shipment q){
        if(q.Target!=Village||q.Mask is <1 or >15||q.Limit<1||q.Limit>TransportLimit(q.Staff)||q.Lot<0||
           q.Lot!=0&&FindLot(q.Lot)?.Store!=q.Source||Depot(q.Source)==null)
            return new([],"Bitte Lager, Menge und Haushalte prüfen.");
        var courier=q.Staff?Helper:Player;
        if(!CanSell(courier,q.Staff)||Resting||Player.Dispatch!=null||Helper.Dispatch!=null)
            return new([],"Erst den laufenden Auftrag abschließen oder eine freie Person wählen.");
        List<SalePath> offers=[];
        int Due(int[] ids)=>ids.Count(i=>FindLot(i)!.Until==F.Day);
        // Always include the current draft first. Two filters can result in
        // the same doors, goods and prices. Keep that route only once.
        var shared=new QuoteRoutes();
        for(int mask=q.Mask;mask>0;mask=(mask-1)&q.Mask){
            foreach(bool fast in new[]{q.Fastest,!q.Fastest}){
                var trip=QuoteFreight(q with{Mask=mask,Fastest=fast},shared);
                if(!trip.CanStart||offers.Any(o=>o.Delivery is {} other&&other.Lines.SequenceEqual(trip.Lines)))continue;
                int[] ids=trip.Lines.SelectMany(line=>Enumerable.Repeat(line.Lot,line.N)).ToArray();
                offers.Add(new(trip,null,ids,Due(ids),F.Day,F.Minutes));
            }
        }
        SalesStudy Done(string note)=>new(offers.AsReadOnly(),note);
        if(q.Source!=0)return Done("Aus der Kühlung direkt ins Dorf. Markt und Stand holen am Haus ab.");
        if(q.Mask!=15)return Done("Bei eingeschränkter Zielwahl werden nur die gewählten Haushalte verglichen.");
        var available=S.Lots.Where(l=>l.Store==0&&Uncommitted(l)>0&&(q.Lot==0||l.Id==q.Lot)&&!IngredientHeld(l.K,l.Q)).ToArray();
        if(available.Length==0)return Done("Keine freie Ware für diese Auswahl.");
        var first=available[0];
        if(available.Any(l=>l.K!=first.K||l.Q!=first.Q))
            return Done("Für Markt und Hofstand eine einzelne Charge wählen. Mischladungen gehen direkt ins Dorf.");
        int units=Math.Min(q.Limit,available.Sum(Uncommitted));
        int[] stock=Allocate(first.K,first.Q,units).ToArray();
        if(stock.Length!=units||q.Lot!=0&&stock.Any(id=>id!=q.Lot))
            return Done("Markt und Stand geben ältere Chargen zuerst ab. Diese Charge lässt sich direkt zustellen.");
        int shops=offers.Count;
        foreach(var shop in S.Sites.Where(s=>s.Id==Market.Id||s.Owner==0&&s.Kind=="stand").OrderBy(s=>s.Id)){
            var offer=Offer(shop.Id,first.K,first.Q,units,q.Staff);
            if(offer==null||offer.Units!=units||F.Minutes+offer.Minutes+Turnaround(1)>=1440-1e-8)continue;
            offers.Add(new(null,offer,stock,Due(stock),F.Day,F.Minutes));
        }
        return Done(offers.Count==shops?"Keine passende Marktabnahme vor Mitternacht. Menge oder Zeit prüfen.":
            "Markt und eigene Stände zum Tagespreis. Individuelle Gebote findest du im Handel.");
    }
    public Result TakeSale(SalePath chosen){
        const string old="Die Auswahl hat sich geändert. Bitte neu vergleichen.";
        if(chosen.Day!=F.Day||chosen.Start!=F.Minutes||(chosen.Delivery==null)==(chosen.CounterSale==null))return No(old);
        if(chosen.Delivery is {} trip){
            if(trip.Options.Target!=Village||trip.Lines.Any(l=>l.N is <1 or >BarrowLimit)||
                !trip.Lines.SelectMany(l=>Enumerable.Repeat(l.Lot,l.N)).SequenceEqual(chosen.Stock))return No(old);
            return FindRoute(trip.Options) is {} template?SendPlan(template.Id,trip):Send(trip);
        }
        var trade=chosen.CounterSale!;
        if(trade.Units is <1 or >BarrowLimit||trade.Request!=0||trade.UnitPrice!=0||F.Minutes+chosen.Budget>=1440-1e-8||
            !Allocate(trade.K,trade.Q,trade.Units).SequenceEqual(chosen.Stock)||chosen.Count!=trade.Units)return No(old);
        return Ship(trade);
    }
}
