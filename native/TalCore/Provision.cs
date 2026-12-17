using System.Text.Json.Serialization;
using Bloom;
using static Bloom.Result;
namespace Tal;

public enum SupplyKind { Saatgut, Garten, Tierbedarf, Küche, Bauteile, Werkzeuge, Obstbäume, Großpackungen, Kräuter, Blütenstauden, Gehölze, Sträucher, Kübelpflanzen }
public sealed record SupplyItem(string Key,string Name,SupplyKind Kind,int Grams,int Millilitres,int Shelf,int Refill,string Use);
public sealed record BasketLine(string Key,int Units);
public sealed record ReceiptLine(string Key,int Units,decimal Price);
public sealed record SupplyLoad(int Start,int Units,int Grams,int Millilitres);
public sealed record SupplyOffer(ReceiptLine[] Lines,decimal Cost,int Grams,int Millilitres,string Block)
{
    public CargoLeg Leg {get;init;}
    public int Yard {get;init;}
    public bool InHall {get;init;}
    public decimal Reserve {get;init;}
}
public sealed record HaulEstimate(SupplyLoad[] Loads,int Capacity,int Kg,int Litres,double Metres,double Minutes,string Block);
public sealed class RetailStock
{
    public int Sold,Restocked,Received;
    public decimal Income,Cost;
    // Packs bought by village households. Separate from the player's receipts and booked expenses.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Village;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public decimal VillageIncome;
}
public sealed class CollectOrder
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public CargoLeg Leg;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Yard;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool InHall;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool Courier;
    [JsonIgnore] public bool FromShop=>Leg is CargoLeg.Shopping or CargoLeg.Direct;
    public List<ReceiptLine> Lines=[];
    public int Day,Delivered;
    public int Carrier=-1,Capacity,OnBoard;
    public bool Repeat;
    public int Total()=>Lines.Sum(l=>l.Units);
    public IEnumerable<(ReceiptLine Line,int Before,int Count)> Slice(int start,int count){
        foreach(var line in Lines){
            if(start>=line.Units){start-=line.Units;continue;}
            int take=Math.Min(count,line.Units-start);
            yield return (line,start,take);
            count-=take;start=0;
            if(count==0)yield break;
        }
    }
}
public sealed class RetailLedger
{
    public Dictionary<string,RetailStock> Shelves=[];
    public HashSet<string> Stars=[];
    public List<BasketLine> List=[];
    public CollectOrder? Order;
    public int Since;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Dictionary<string,int>? Planted;
    public const decimal InitialCash=240;
    public decimal Capital=InitialCash;
    public int Installed;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Dictionary<int,AssemblyState>? Works;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Dictionary<string,int>? Built;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public ShoppingCart? Cart;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public PurchaseSlip? LastSlip;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public List<HallGuest>? Guests;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public List<int>? Line;
    // Ordered packs on the road to the garden centre (SupplyChain.cs).
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public List<Inbound>? Incoming;
    // What the farm has ordered ahead from the suppliers, and whose vans came this morning (Preorders.cs).
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public List<Preorder>? Preorders;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public List<string>? Docked;
    // Receipt lines that may still go back, and the refund for the packs on the way to the market (Returns.cs).
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public List<Bought>? Recent;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public List<ReceiptLine>? Carried;
}

public sealed partial class Valley
{
    // Packaging mass, envelope volume and supplier cadence are game assumptions, not botanical measurements.
    static readonly Lazy<Dictionary<string,SupplyItem>> Products=new(()=>MakeRange().ToDictionary(p=>p.Key));
    public static IReadOnlyDictionary<string,SupplyItem> RangeGoods=>Products.Value;
    static IEnumerable<SupplyItem> MakeRange(){
        foreach(var (key,g) in Content.Goods.Where(k=>Content.Crop(k.Key)))
            yield return new(key,g.Name,SupplyKind.Saatgut,35,105,24,6,"Saatportion · Pflanzabstand bestimmt den Bedarf");
        yield return new("compost","Kompost",SupplyKind.Garten,3200,5000,16,4,"5-l-Beutel · eine Gabe für ein Beet");
        yield return new("wheat","Futterweizen",SupplyKind.Tierbedarf,750,1100,24,6,"Portion für die Hühner im Stall");
        foreach(var (id,card) in Library.Packaging){
            int ml=card.Container!.Ml;
            yield return new(id,card.Name,SupplyKind.Küche,100+ml/3,ml+280,24,6,$"{ml} ml · leeres Glas für die Einkochküche");
        }
        foreach(var card in Library.Cards.Values)
            if(card.Component is {} p)yield return new(card.Id,p.Label,SupplyKind.Bauteile,p.Grams,p.Millilitres,p.Shelf,p.Refill,p.Use);
        foreach(var card in Library.Cards.Values)
            if(card.Implement is {} tool)yield return new(card.Id,card.Name,SupplyKind.Werkzeuge,tool.Grams,tool.Millilitres,1,1,
                $"{Label(tool.Action)} · +{tool.Percent} % Arbeitstempo bei eigener Arbeit nach Abholung.");
        foreach(var product in GardenGoods())yield return product;
        yield return new("lamp","Leuchtenbausatz",SupplyKind.Bauteile,3600,6800,12,2,"Hofleuchte · beim Einzelbau automatisch verwenden");
    }
    RetailLedger Retail()=>S.Retail??=new(){Since=F.Day};
    // The garden centre follows the planting season with its ornamental plants. Seed, supplies, technology,
    // building parts and the fruit trees of the orchard course stay on sale all year. Every season offers
    // some pots. Paid goods and packs already in the cart are never withdrawn.
    static readonly int[] AllYear=[0,1,2,3],MildSeasons=[0,1,2],PlantingSeasons=[0,2,3];
    public static IReadOnlyList<int> OfferSeasons(SupplyKind kind)=>kind switch{
        SupplyKind.Kräuter or SupplyKind.Blütenstauden or SupplyKind.Kübelpflanzen=>MildSeasons,
        SupplyKind.Gehölze or SupplyKind.Sträucher=>PlantingSeasons,
        _=>AllYear
    };
    // What the hall shows on the rack. Off-season stock waits in the back room and is restocked as usual.
    public int OnDisplay(string key)=>InSeason(key)?OnShelf(key):0;
    public bool InSeason(string key)=>OfferSeasons(RangeGoods[key].Kind).Contains(F.Season);
    public string SeasonBlock(string key){
        if(InSeason(key))return "";
        var seasons=OfferSeasons(RangeGoods[key].Kind);
        int next=Enumerable.Range(1,3).Select(i=>(F.Season+i)%4).First(seasons.Contains);
        return $"{RangeGoods[key].Name} · im {Data.Book.Seasons[F.Season]} nicht im Sortiment. Wieder ab {Data.Book.Seasons[next]}.";
    }
    public CollectOrder? PendingPurchase=>S.Retail?.Order;
    public int OnShelf(string key){
        var stock=S.Retail?.Shelves.GetValueOrDefault(key);
        return RangeGoods[key].Shelf-InCart(key)+(stock?.Restocked??0)-(stock?.Sold??0)-(stock?.Village??0)-InBaskets(key);
    }
    public int InStore(string key)=>RangeGoods[key].Kind switch{
        SupplyKind.Werkzeuge=>S.Retail?.Shelves.GetValueOrDefault(key)?.Received??0,
        SupplyKind.Obstbäume=>(S.Retail?.Shelves.GetValueOrDefault(key)?.Received??0)-(S.Retail?.Planted?.GetValueOrDefault(key)??0),
        SupplyKind.Großpackungen=>F.Seeds[SeedOf(key)]/6,
        >=SupplyKind.Kräuter=>(S.Retail?.Shelves.GetValueOrDefault(key)?.Received??0)-S.Sites.Count(b=>b.Display==key),
        SupplyKind.Küche=>Packs.Left(key), SupplyKind.Saatgut=>F.Seeds[key],
        SupplyKind.Bauteile when key!="lamp"=>PartInventory(key),
        SupplyKind.Bauteile=>(S.Retail?.Shelves.GetValueOrDefault(key)?.Received??0)-(S.Retail?.Installed??0),
        _=>F.Items[key]
    };
    // The price without an offer (Bargains.cs). The retailer's purchase price and the ledger follow it.
    public decimal ListPrice(string key,int units)=>RangeGoods[key].Kind switch{
        SupplyKind.Werkzeuge=>Library.Cards[key].Implement!.Price*units,
        SupplyKind.Obstbäume=>Library.Cards[key].Orchard!.Price*units,
        SupplyKind.Großpackungen=>Game.PurchasePrice(SeedOf(key),6)*units,
        >=SupplyKind.Kräuter=>Pots[key].Price*units,
        SupplyKind.Küche=>PackQuote(key,units),
        SupplyKind.Bauteile when key!="lamp"=>Library.Cards[key].Component!.Price*units,
        SupplyKind.Bauteile=>Euro.Round(Spec.All[key].Price*.80m*units),
        _=>Game.PurchasePrice(key,units)
    };
    public Result SaveBasket(IEnumerable<BasketLine> rows){
        var copy=rows.Take(RangeGoods.Count+1).ToList();
        if(!BasketValid(copy))return No("Menge oder Artikel prüfen.");
        Retail().List=copy;Revision++;return Yes("Einkaufsliste gespeichert.");
    }
    // A list, a cart and a purchase from the rack hold at most one rack of an article. A receipt may also
    // come from a pre-order, which is larger (Preorders.cs).
    static bool BasketValid(List<BasketLine> rows,bool receipt=false)=>rows.Count<=RangeGoods.Count&&rows.All(r=>
        r is { Key:not null,Units:>0 }&&RangeGoods.TryGetValue(r.Key,out var item)&&
        r.Units<=(receipt?Math.Max(item.Shelf,PreorderLimit(item)):item.Shelf))&&
        rows.Select(r=>r.Key).Distinct().Count()==rows.Count;
    public Result StarProduct(string key){
        if(!RangeGoods.ContainsKey(key))return No("Unbekannter Artikel.");
        var stars=Retail().Stars;
        if(!stars.Add(key))stars.Remove(key);
        Revision++;return Yes(stars.Contains(key)?"Im Fachmarkt gemerkt.":"Aus den Favoriten entfernt.");
    }
    public SupplyOffer QuoteBasket(IEnumerable<BasketLine> requested)=>QuoteItems(requested,false);
    // Shared between the list preview and the final till. Glass sizes compete for
    // the same rack even when they are in different aisles or partly in the cart.
    (int Units,ShoppingBarrier Reason,string Message) ReceivingSpace(SupplyItem item,int jars){
        if(item.Kind==SupplyKind.Werkzeuge&&InStore(item.Key)>0)
            return (0,ShoppingBarrier.Owned,$"{item.Name} ist schon im Einsatz.");
        if(item.Kind!=SupplyKind.Küche)return (int.MaxValue,ShoppingBarrier.None,"");
        if(S.Workshops.Count==0)return (0,ShoppingBarrier.Kitchen,"Für die Gläser brauchst du eine Einkochküche.");
        int spaces=Math.Max(0,Rack-Packs.Stored-jars);
        return (spaces,ShoppingBarrier.Rack,$"Nur {spaces} weitere Plätze im Glasregal frei.");
    }
    SupplyOffer QuoteItems(IEnumerable<BasketLine> requested,bool held){
        var rows=requested.Take(RangeGoods.Count+1).ToList();
        if(!BasketValid(rows)||rows.Count==0)return new([],0,0,0,"Wähle Artikel und Menge.");
        var lines=rows.Select(l=>new ReceiptLine(l.Key,l.Units,ShelfPrice(l.Key,l.Units))).ToArray();
        decimal cost=lines.Sum(l=>l.Price);
        int jars=0;
        decimal jarCost=0;
        string? reason=PendingPurchase!=null?OpenOrderBlock:null;
        foreach(var l in lines){
            var key=l.Key;var product=RangeGoods[key];
            if(l.Units>(held?InCart(key):0))reason??=SeasonBlock(key) is {Length:>0} off?off:null;
            if(OnShelf(key)+(held?InCart(key):0)<l.Units)reason??=$"{product.Name} · nur {OnShelf(key)} am Markt. {RestockNote(key)}".TrimEnd();
            var room=ReceivingSpace(product,jars);
            if(l.Units>room.Units)reason??=room.Message;
            if(product.Kind==SupplyKind.Küche){jars+=l.Units;jarCost+=l.Price;}
            if((long)(S.Retail?.Shelves.GetValueOrDefault(key)?.Sold??0)+l.Units>100_000_000||
               (long)(product.Kind==SupplyKind.Küche?Packs.Bought.GetValueOrDefault(key):InStore(key))+l.Units>100_000_000||
               l.Price<=0)reason??="Bestandsgrenze erreicht.";
        }
        foreach(var packets in lines.Where(l=>RangeGoods[l.Key].Kind is SupplyKind.Saatgut or SupplyKind.Großpackungen).GroupBy(l=>SeedOf(l.Key)))
            if(F.Seeds[packets.Key]+packets.Sum(l=>l.Units*(l.Key==packets.Key?1:6))>100_000_000)reason??="Saatlager voll.";
        if(!Euro.Valid(Packs.Paid+jarCost)||!Euro.Valid((S.Retail?.Capital??RetailLedger.InitialCash)+cost)||!Euro.Valid(F.Log.Cost+cost))
            reason??="Buchungsgrenze erreicht.";
        if(F.Money<cost)reason??=$"Dir fehlen {Euro.Show(cost-F.Money)}.";
        return new(lines,cost,lines.Sum(l=>RangeGoods[l.Key].Grams*l.Units),
            lines.Sum(l=>RangeGoods[l.Key].Millilitres*l.Units),reason??""){InHall=held};
    }
    public Result Checkout(SupplyOffer quote){
        if(Player.Jobs.Any(j=>ShelfJob(j.Tool)))return No("Erst die Ware einpacken oder den Regalweg beenden.");
        if(quote?.Lines==null||quote.InHall||quote.Lines.Any(l=>l==null))return No("Bitte an der Kasse bestätigen.");
        var rows=quote.Lines.Select(l=>new BasketLine(l.Key,l.Units));
        var q=quote.Leg==CargoLeg.Direct?QuoteForSite(quote.Yard,rows,quote.Reserve):QuoteBasket(rows);
        return BookPurchase(q,quote);
    }
    Result BookPurchase(SupplyOffer q,SupplyOffer quote){
        if(q.Block!="")return No(q.Block);
        if(!SameManifest(q,quote))return No("Bestellung hat sich geändert. Angebot erneut prüfen.");
        var shop=Retail();
        Pay("Fachmarkt",q.Cost);
        KeepPurchase(q.Lines);
        shop.Capital+=q.Cost;
        foreach(var l in q.Lines){
            if(!shop.Shelves.TryGetValue(l.Key,out var stock))shop.Shelves[l.Key]=stock=new();
            stock.Sold+=l.Units;stock.Income+=l.Price;
        }
        shop.Order=Manifest(q);shop.Order.Day=F.Day;
        shop.LastSlip=new(F.Day,[..q.Lines],q.Yard);
        KeepReceipt(shop,q.Lines);
        // A project has its own bill of materials. A personal list counts outstanding packs,
        // even when a walk picked them in a different order or only one cartload fitted.
        if(q.Yard==0&&shop.List.Count>0){
            var bought=q.Lines.ToDictionary(l=>l.Key,l=>l.Units);
            shop.List=shop.List.Select(l=>l with{Units=l.Units-bought.GetValueOrDefault(l.Key)})
                .Where(l=>l.Units>0).ToList();
        }
        Revision++;
        return Yes($"Bezahlt · −{Euro.Show(q.Cost)} · {shop.Order.Total()} Stück warten am Fachmarkt.");
    }
    internal static bool SupplyJob(string tool)=>tool is "collect_goods" or "receive_goods";
    static (int Kg,int Litres) Dimensions(int limit)=>limit switch{
        BarrowLimit=>(65,85),BasketLimit=>(14,24),_=>(7,10)
    };
    // Sequential packing preserves the order of the receipt. A delivered prefix and a contiguous
    // cargo range are sufficient even for mixed orders split over multiple trips.
    static SupplyLoad PackTrip(CollectOrder o,int start,int capacity){
        var (kg,litres)=Dimensions(capacity);
        int g=0,ml=0,count=0;
        foreach(var (l,_,units) in o.Slice(start,capacity)){
            var p=RangeGoods[l.Key];
            int n=Math.Min(units,Math.Min((kg*1000-g)/p.Grams,(litres*1000-ml)/p.Millilitres));
            g+=p.Grams*n;ml+=p.Millilitres*n;count+=n;
            if(n!=units)break;
        }
        return new(start,count,g,ml);
    }
    public HaulEstimate EstimateHaul(SupplyOffer? draft,bool staff){
        int limit=TransportLimit(staff);
        var (kg,litres)=Dimensions(limit);
        var a=staff?Helper:Player;
        var o=draft==null?PendingPurchase:Manifest(draft);
        List<SupplyLoad> loads=[];
        double distance=0,time=0;
        HaulEstimate Done(string reason)=>new([..loads],limit,kg,litres,distance,time*ClockRate,reason);
        if(o==null||o.Lines.Count==0)return Done("Kein Einkauf vorgemerkt.");
        if(draft!=null&&(!BasketValid(o.Lines.Select(l=>new BasketLine(l.Key,l.Units)).ToList(),o.Leg==CargoLeg.Back)||
            o.Lines.Any(l=>(o.FromShop?ShelfPrice(l.Key,l.Units):0)!=l.Price)||FitsProject(o)!=""))return Done("Ungültige Transportposition.");
        if(o.Carrier>=0)return Done($"{S.People[o.Carrier].Name} ist bereits unterwegs.");
        var at=a.Next??a.At;
        var origin=PickupCell(o);var destination=DestinationOf(o).Door;
        var there=Map.Find(at,origin);
        var back=Map.Find(origin,destination);
        var again=Map.Find(destination,origin);
        if(there==null||back==null||again==null)return Done("Zugang zum Fachmarkt oder Lager freihalten.");
        void Walk(IEnumerable<Cell> cells){
            foreach(var next in cells){distance+=Map.Distance(at,next);time+=Map.Cost(at,next);at=next;}
        }
        for(int start=o.Delivered;start<o.Total();){
            var l=PackTrip(o,start,limit);
            if(l.Units==0)return Done("Ladehilfe mit größerer Tragkraft nötig.");
            Walk(loads.Count==0?there:again);Walk(back);
            time+=Handling(l.Units,true)+Handling(l.Units,false);
            loads.Add(l);start+=l.Units;
        }
        if(staff&&(!Shift||S.Trips>=4))return Done("Mira braucht eine gebuchte Schicht mit freiem Weg.");
        if(a.Jobs.Count!=0||a.Next!=null||a.Dispatch!=null||Trip?.Actor==a.Id||!staff&&S.Payload!=null)
            return Done($"{a.Name} muss zuerst die laufende Arbeit abschließen.");
        return Done("");
    }
    internal static double Handling(int units,bool pickup)=>(pickup?1.35:1.05)+units*.22;
    public const decimal CourierFee=3.50m;
    // One contracted trip. Mira joins at the pickup counter, carrying the same hand load
    // as a new player. There is no second delivery timer or instant inventory transfer.
    public int CourierUnits=>PendingPurchase is {FromShop:true,Carrier:-1} o&&!HelperPresent?
        PackTrip(o,o.Delivered,HandLimit).Units:0;
    public Result BookCourier(CollectOrder expected,int delivered){
        if(PendingPurchase is not {FromShop:true,Carrier:-1} o||o!=expected||o.Delivered!=delivered)
            return No("Lieferstand hat sich geändert. Bitte nochmals prüfen.");
        if(HelperPresent||Helper.Dispatch!=null||Trip?.Actor==1)return No("Mira ist bereits unterwegs oder für eine Schicht gebucht.");
        if(F.Money<CourierFee||!Euro.Valid(F.Log.Cost+CourierFee))return No("Für diesen Weg sind 3,50 € nötig.");
        if(CourierUnits==0||Map.Find(PickupCell(o),DestinationOf(o).Door)==null)return No("Ladung und Zugang prüfen.");
        Pay("Zustellung",CourierFee);
        o.Repeat=false;o.Courier=true;Helper.At=PickupCell(o);
        StartLoad(Helper,o);Revision++;
        return Yes($"Mira liefert eine Handladung für {Euro.Show(CourierFee)}. Dieser Weg wird zu Ende geführt.");
    }
    // A dock button can outlive a load or a change of carrier by a frame.
    // Bind it to this receipt and stage before touching either person's queue.
    public Result AssignPickup(CollectOrder expected,int delivered,bool staff,bool repeat){
        if(PendingPurchase is not {Carrier:-1,OnBoard:0} order||order!=expected||order.Delivered!=delivered)
            return No("Die Abholung hat sich geändert. Prüfe die Warenausgabe.");
        return CollectGoods(staff,repeat);
    }
    public Result PausePickup(CollectOrder expected,int delivered,int carrier,int onBoard){
        if(PendingPurchase is not {Courier:false} order||order!=expected||carrier is <0 or >1||
            order.Delivered!=delivered||order.Carrier!=carrier||order.OnBoard!=onBoard||onBoard>0&&!order.Repeat||
            !ValidCollection(S.People[carrier],order))return No("Die Fahrt hat sich geändert. Prüfe die Warenausgabe.");
        StopCollection(S.People[carrier]);
        return Yes(onBoard>0?"Laufende Ladung wird noch entladen.":"Ware kann neu zugeteilt werden.");
    }
    public Result CollectGoods(bool staff=false,bool repeat=true){
        var route=EstimateHaul(null,staff);
        if(route.Block!="")return No(route.Block);
        var o=PendingPurchase!;
        o.Repeat=repeat;StartLoad(staff?Helper:Player,o);
        Revision++;return Yes($"{(o.Leg==CargoLeg.Back?"Rückgabe":"Abholung")} · {route.Loads[0].Units} Stück auf dem ersten Weg.");
    }
    Cell PickupCell(CollectOrder o)=>o.InHall?Hall.Dock:Pickup(o).Door;
    TaskOrder GoodsTask(bool load,int units){
        var o=PendingPurchase!;
        var site=load?Pickup(o):DestinationOf(o);
        return new(load?"collect_goods":"receive_goods",load?PickupCell(o):site.Door,site.Id,Units:units);
    }
    void StartLoad(Agent a,CollectOrder o){
        if(a==Helper&&!o.Courier)S.Trips++;
        o.Carrier=a.Id;o.Capacity=o.Courier?HandLimit:TransportLimit(a==Helper);
        int n=PackTrip(o,o.Delivered,o.Capacity).Units;
        a.Jobs.Add(GoodsTask(true,n));a.Jobs.Add(GoodsTask(false,n));
    }
    bool StopCollection(Agent a){
        if(PendingPurchase is not {} o||o.Carrier!=a.Id)return false;
        if(o.Courier){Say("Die bezahlte Einzelfahrt wird noch abgeschlossen.");return true;}
        o.Repeat=false;Revision++;
        if(o.OnBoard>0){Say("Die laufende Fahrt endet am Ziel. Weitere Wege pausieren.");return true;}
        if(a==Helper&&Shift)S.Trips--;
        a.Jobs.Clear();a.Road.Clear();a.Work=0;o.Carrier=-1;o.Capacity=0;
        Say("Transport pausiert. Die Restmenge bleibt am Abholort.");return true;
    }
    Result Handover(Agent a,TaskOrder job){
        var o=PendingPurchase;
        if(o==null||o.Carrier!=a.Id||a.At!=job.Goal||!ValidCollection(a,o))
            throw new InvalidOperationException("Abholung und Auftrag passen nicht zusammen.");
        bool back=o.Leg==CargoLeg.Back;
        if(job.Tool=="collect_goods"){
            if(back)return LoadReturn(a,o,job);
            o.OnBoard=job.Units;PickUpParts(o);
            return Yes($"{job.Units} Stück verladen · {JourneyName(o.Leg,o.Yard)}.");
        }
        decimal refund=back?TakeBack(S.Retail!):0;
        if(!back)foreach(var (line,before,count) in o.Slice(o.Delivered,o.OnBoard)){
            var id=line.Key;
            switch(RangeGoods[id].Kind){
                case SupplyKind.Küche:
                    Packs.Bought[id]=Packs.Bought.GetValueOrDefault(id)+count;
                    // Apportion cents by cumulative quantity. The last part takes the exact remainder.
                    Packs.Paid+=Euro.Round(line.Price*(before+count)/line.Units)-Euro.Round(line.Price*before/line.Units);
                    break;
                case SupplyKind.Saatgut:F.Seeds[id]+=count;break;
                case SupplyKind.Großpackungen:F.Seeds[SeedOf(id)]+=count*6;break;
                case SupplyKind.Werkzeuge:case SupplyKind.Bauteile:case SupplyKind.Obstbäume:case >=SupplyKind.Kräuter:break;
                default:F.Items[id]+=count;break;
            }
            if(o.FromShop)S.Retail!.Shelves[id].Received+=count;
            PutDownParts(o,id,count);
        }
        o.Courier=false;o.Delivered+=o.OnBoard;o.OnBoard=0;o.Carrier=-1;o.Capacity=0;
        if(o.Delivered==o.Total()){
            S.Retail!.Order=null;
            return Yes(back?$"Rückgabe abgeschlossen · {job.Units} Stück abgegeben · +{Euro.Show(refund)}.":
                $"Einkauf eingelagert · alle {o.Total()} Stück sind jetzt nutzbar.");
        }
        if(o.Repeat&&(a==Player||Shift&&S.Trips<4))StartLoad(a,o);else o.Repeat=false;
        return Yes(back?$"{job.Units} Stück zurückgegeben · +{Euro.Show(refund)} · {o.Total()-o.Delivered} warten im Hauslager.":
            $"{job.Units} Stück entladen · {o.Total()-o.Delivered} warten am Abholort.");
    }
    bool ValidCollection(Agent a,CollectOrder o){
        if(o.Capacity is not (HandLimit or BasketLimit or BarrowLimit)||o.Capacity>TransportLimit(a==Helper)||
            a==Helper&&Shift&&S.Trips==0||a.Dispatch!=null||Trip?.Actor==a.Id||a==Player&&S.Payload!=null)return false;
        int n=PackTrip(o,o.Delivered,o.Capacity).Units;
        return n>0&&(o.OnBoard==0?a.Jobs.SequenceEqual([GoodsTask(true,n),GoodsTask(false,n)]):
            o.OnBoard==n&&a.Jobs.SequenceEqual([GoodsTask(false,n)]));
    }
    internal bool ValidRetail(){
        var shop=S.Retail;
        if(S.People.Any(a=>a.Jobs.Any(j=>SupplyJob(j.Tool))&&shop?.Order?.Carrier!=a.Id))return false;
        if(!ValidWorks()||!ValidCart()||!ValidNursery())return false;
        if(shop==null)return true;
        if(!ValidHall(shop)||!ValidSupply(shop)||!ValidPreorders(shop)||!ValidReturns(shop))return false;
        if(shop.Since<1||shop.Since>F.Day||!BasketValid(shop.List)||!shop.Stars.All(RangeGoods.ContainsKey)||!Euro.Valid(shop.Capital)||shop.Installed<0)return false;
        Dictionary<string,int> waiting=[];
        if(shop.Order is {} o){
            if(o.Day<shop.Since||o.Day>F.Day||o.Lines.Count==0||o.Lines.Count>RangeGoods.Count||
               !BasketValid(o.Lines.Select(l=>new BasketLine(l.Key,l.Units)).ToList(),o.FromShop||o.Leg==CargoLeg.Back)||
               o.Lines.Any(l=>o.FromShop?!PriceAllowed(l.Key,l.Units,l.Price):l.Price!=0)||o.Delivered<0||o.Delivered>=o.Total()||
               o.Carrier is <-1 or >1||o.OnBoard<0||o.Carrier<0&&(o.OnBoard!=0||o.Capacity!=0||o.Repeat)||
               o.Courier&&(o.Carrier!=1||Shift||o.Repeat||o.Capacity!=HandLimit||!o.FromShop)||
               o.InHall&&!o.FromShop||FitsProject(o)!=""||o.Carrier>=0&&!ValidCollection(S.People[o.Carrier],o))return false;
            if(o.FromShop)foreach(var (l,_,count) in o.Slice(o.Delivered,o.Total()))waiting.Add(l.Key,count);
            if(waiting.Where(p=>Library.Packaging.ContainsKey(p.Key)).Sum(p=>p.Value)+Packs.Stored>Rack)return false;
        }
        decimal cash=RetailLedger.InitialCash,income=0;
        foreach(var (key,line) in shop.Shelves){
            if(!RangeGoods.TryGetValue(key,out var item)||line.Sold is <0 or >100_000_000||line.Village is <0 or >100_000_000||
                line.Sold+line.Village==0||line.Village>0&&!VillageGoods(item.Kind)||
                item.Kind==SupplyKind.Werkzeuge&&line.Sold>1||line.Restocked<0||line.Restocked>line.Sold+line.Village||
                line.Sold+line.Village-line.Restocked>item.Shelf||
                line.Received<0||line.Received>line.Sold||line.Sold-line.Received!=waiting.GetValueOrDefault(key)||
                (line.Sold>0?line.Income<=0:line.Income!=0)||line.Income>100_000_000_000m||line.Income!=Euro.Round(line.Income)||
                line.VillageIncome<0||line.VillageIncome!=Euro.Round(line.VillageIncome)||(line.Village>0)!=(line.VillageIncome>0)||
                line.Cost!=line.Restocked*Euro.Round(ListPrice(key,1)*.65m))return false;
            // Takings lie between the list price and the largest quantity discount on the best offer day.
            decimal unit=ListPrice(key,1),least=unit*.90m*(100-MaxReduction)/100;
            if(line.Income>unit*line.Sold||line.Income<Euro.Round(least*line.Sold)-.01m*line.Sold||
               line.VillageIncome>unit*line.Village||line.VillageIncome<Euro.Round(least*line.Village)-.01m*line.Village)return false;
            income+=line.Income;cash+=line.Income+line.VillageIncome-line.Cost;waiting.Remove(key);
        }
        // Refunds for returned goods lower the takings of their racks (Returns.cs).
        decimal recorded=F.Log.Expense.GetValueOrDefault("Fachmarkt")-F.Log.Income.GetValueOrDefault(ReturnAccount)+
            F.Reports.Sum(r=>r.Log.Expense.GetValueOrDefault("Fachmarkt")-r.Log.Income.GetValueOrDefault(ReturnAccount));
        if(F.Day-F.Reports.Count<=shop.Since?recorded!=income:recorded>income)return false;
        return waiting.Count==0&&cash==shop.Capital&&RangeGoods.Values.Where(p=>p.Kind==SupplyKind.Bauteile).All(p=>InStore(p.Key)>=0);
    }
}
