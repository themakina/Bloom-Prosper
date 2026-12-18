using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public sealed record SeedDemand(int Beds,int Required,int Free,int Ordered,int Basket,int Missing,  // ↳ Definiert den Datensatz SeedDemand
    int OpenBeds,BasketLine[] Target,decimal Price,decimal? LoosePrice,int Uncovered);  // ↳ Übernimmt OpenBeds vom Typ int

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    public const int SeedPlanBeds=Cell.Count; // A section requires at least one separate metre cell.  // ↳ Initialisiert SeedPlanBeds mit Cell.Count
    // One parcel always holds a whole number of portions. Mix loose and six-packs
    // using the checkout prices, including line discounts. Never buy surplus for a rebate.
    public SeedDemand PlanSeed(string crop,int density,int beds){  // ↳ Definiert PlanSeed mit Rückgabetyp SeedDemand
        if(!Content.Crop(crop)||!Planting.Valid(density)||beds is <1 or >SeedPlanBeds)  // ↳ Lehnt die Eingabe mit ArgumentOutOfRangeException ab, falls !Content.Crop(crop)||!Planting.Valid…
            throw new ArgumentOutOfRangeException(nameof(beds),"Kultur, Pflanzabstand oder Beetanzahl prüfen.");  // ↳ Lehnt die Eingabe mit ArgumentOutOfRangeException ab
        var reserved=Player.Jobs.Concat(StaffSowing).Where(j=>j.Tool=="sow").Select(j=>j.Id).ToHashSet();  // ↳ Initialisiert reserved mit Player.Jobs.Concat(StaffSowing).Where(j=>j…
        var availableBeds=F.Tiles.Where(t=>t.Crop==""&&!reserved.Contains(t.Id)).OrderBy(t=>t.Id).ToArray();  // ↳ Initialisiert availableBeds mit ein Array aus F.Tiles.Where(t=>t.Crop==""&&!reserved…
        var pattern=Planting.For(Content.Goods[crop],density);  // ↳ Initialisiert pattern mit Planting.For(Content.Goods[crop],density)
        int required=availableBeds.Take(beds).Sum(t=>pattern.On(t.SquareMetres).Portions)+Math.Max(0,beds-availableBeds.Length)*pattern.Portions;  // ↳ Initialisiert required mit availableBeds.Take(beds).Sum(t=>pattern.On…
        int free=FreeSeed(crop);  // ↳ Initialisiert free mit FreeSeed(crop)
        int ordered=0;  // ↳ Initialisiert ordered mit 0
        string pack="bulk."+crop;  // ↳ Initialisiert pack mit "bulk."+crop
        if(PendingPurchase is {FromShop:true} order){  // ↳ Führt den Zweig aus, wenn PendingPurchase is {FromShop:true} order
            int remaining=order.Total()-order.Delivered;  // ↳ Initialisiert remaining mit order.Total()-order.Delivered
            ordered=InShipment(order,crop,order.Delivered,remaining)+6*InShipment(order,pack,order.Delivered,remaining);  // ↳ Setzt ordered auf InShipment(order,crop,order.Delivered…
        }  // ↳ Ende von Bedingung PendingPurchase is…
        int singles=InCart(crop),bundles=InCart(pack);  // ↳ Legt singles, bundles vom Typ int an
        int held=singles+6*bundles;  // ↳ Initialisiert held mit singles+6*bundles
        int missing=Math.Max(0,required-free-ordered-held);  // ↳ Initialisiert missing mit den größeren Wert aus (0,required-free-ordered-held)
        int available=OnShelf(crop),bulks=OnShelf(pack);  // ↳ Legt available, bulks vom Typ int an
        decimal Price(int n,int bulk)=>(n==0?0:ShelfPrice(crop,n))+(bulk==0?0:ShelfPrice(pack,bulk));  // ↳ Definiert die lokale Funktion Price
        decimal? loose=missing<=available?Price(singles+missing,bundles):null;  // ↳ Initialisiert loose mit je nach missing<=available entweder Price(singles… oder null
        int best=0,looseCount=singles,packCount=bundles;  // ↳ Legt best, looseCount, packCount vom Typ int an
        decimal total=Price(singles,bundles);  // ↳ Initialisiert total mit Price(singles,bundles)
        for(int i=0;i<=Math.Min(missing/6,bulks);i++){  // ↳ Wiederholt den Schritt, solange i<=Math.Min(missing/6,bulks)
            int n=Math.Min(available,missing-i*6);  // ↳ Initialisiert n mit den kleineren Wert aus (available,missing-i*6)
            int portions=n+6*i;  // ↳ Initialisiert portions mit n+6*i
            decimal price=Price(singles+n,bundles+i);  // ↳ Initialisiert price mit Price(singles+n,bundles+i)
            if(portions<best||portions==best&&price>total)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls portions<best||portions=…
            best=portions;total=price;looseCount=singles+n;packCount=bundles+i;  // ↳ Setzt best auf portions
        }  // ↳ Ende von Zählschleife
        List<BasketLine> target=[];  // ↳ Initialisiert target mit []
        if(looseCount>0)target.Add(new(crop,looseCount));  // ↳ Ergänzt new(crop,looseCount) in target, falls looseCount>0
        if(packCount>0)target.Add(new(pack,packCount));  // ↳ Ergänzt new(pack,packCount) in target, falls packCount>0
        int open=availableBeds.Length;  // ↳ Initialisiert open mit availableBeds.Length
        return new(beds,required,free,ordered,held,missing,open,[..target],total,loose,missing-best);  // ↳ Liefert eine neue Instanz mit (beds,required,free,ordered,held,missing…
    }  // ↳ Ende von PlanSeed
}  // ↳ Ende von Valley
