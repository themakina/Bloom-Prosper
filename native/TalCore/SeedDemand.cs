using Bloom;
namespace Tal;

public sealed record SeedDemand(int Beds,int Required,int Free,int Ordered,int Basket,int Missing,
    int OpenBeds,BasketLine[] Target,decimal Price,decimal? LoosePrice,int Uncovered);

public sealed partial class Valley
{
    public const int SeedPlanBeds=Cell.Count; // A section requires at least one separate metre cell.
    // One parcel always holds a whole number of portions. Mix loose and six-packs
    // using the checkout prices, including line discounts. Never buy surplus for a rebate.
    public SeedDemand PlanSeed(string crop,int density,int beds){
        if(!Content.Crop(crop)||!Planting.Valid(density)||beds is <1 or >SeedPlanBeds)
            throw new ArgumentOutOfRangeException(nameof(beds),"Kultur, Pflanzabstand oder Beetanzahl prüfen.");
        var reserved=Player.Jobs.Concat(StaffSowing).Where(j=>j.Tool=="sow").Select(j=>j.Id).ToHashSet();
        var availableBeds=F.Tiles.Where(t=>t.Crop==""&&!reserved.Contains(t.Id)).OrderBy(t=>t.Id).ToArray();
        var pattern=Planting.For(Content.Goods[crop],density);
        int required=availableBeds.Take(beds).Sum(t=>pattern.On(t.SquareMetres).Portions)+Math.Max(0,beds-availableBeds.Length)*pattern.Portions;
        int free=FreeSeed(crop);
        int ordered=0;
        string pack="bulk."+crop;
        if(PendingPurchase is {FromShop:true} order){
            int remaining=order.Total()-order.Delivered;
            ordered=InShipment(order,crop,order.Delivered,remaining)+6*InShipment(order,pack,order.Delivered,remaining);
        }
        int singles=InCart(crop),bundles=InCart(pack);
        int held=singles+6*bundles;
        int missing=Math.Max(0,required-free-ordered-held);
        int available=OnShelf(crop),bulks=OnShelf(pack);
        decimal Price(int n,int bulk)=>(n==0?0:ShelfPrice(crop,n))+(bulk==0?0:ShelfPrice(pack,bulk));
        decimal? loose=missing<=available?Price(singles+missing,bundles):null;
        int best=0,looseCount=singles,packCount=bundles;
        decimal total=Price(singles,bundles);
        for(int i=0;i<=Math.Min(missing/6,bulks);i++){
            int n=Math.Min(available,missing-i*6);
            int portions=n+6*i;
            decimal price=Price(singles+n,bundles+i);
            if(portions<best||portions==best&&price>total)continue;
            best=portions;total=price;looseCount=singles+n;packCount=bundles+i;
        }
        List<BasketLine> target=[];
        if(looseCount>0)target.Add(new(crop,looseCount));
        if(packCount>0)target.Add(new(pack,packCount));
        int open=availableBeds.Length;
        return new(beds,required,free,ordered,held,missing,open,[..target],total,loose,missing-best);
    }
}
