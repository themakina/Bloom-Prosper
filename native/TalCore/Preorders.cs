using System.Text.Json.Serialization;
using Bloom;
using static Bloom.Result;
namespace Tal;

// BP-065.22 · A pre-order asks a supplier for more than the rack holds today. The packs come with the
// supplier's next delivery, wait at the dispatch counter and are paid when they are collected, at the
// price of the day of the order. They never stand on a rack: the retailer pays the supplier out of the
// sale. Number of pre-orders, quantity and holding time are game assumptions.
public sealed record Preorder(string Key,int Units,decimal Price,int Placed,int Due)
{
    // The packs stand at the dispatch counter since the morning of Due.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool Ready {get;init;}
    // The last day on which the counter keeps them.
    [JsonIgnore] public int Until=>Due+Valley.HoldDays;
}
// What the garden centre promises for a pre-order placed now. Block names the reason when it refuses.
public sealed record PreorderTerms(string Key,int Units,decimal Price,int Day,string Block);

public sealed partial class Valley
{
    public const int MaxPreorders=3,HoldDays=3;
    // The longest lead time, the longest shortage and the morning after it.
    public const int MaxPreorderWait=8;
    static readonly IReadOnlyList<Preorder> NoPreorders=[];
    public IReadOnlyList<Preorder> Preorders=>S.Retail?.Preorders??NoPreorders;
    public Preorder? PreorderOf(string key)=>S.Retail?.Preorders?.Find(p=>p.Key==key);
    // A tool is a single piece from the rack. Everything else comes by the box: twice the rack, eight at least.
    public static int PreorderLimit(SupplyItem item)=>item.Kind==SupplyKind.Werkzeuge?0:Math.Max(8,item.Shelf*2);
    // The morning the supplier names for an order placed today. Lead time, snow in the forecast and its shortage count.
    public int PreorderDay(string key){
        var from=SupplierOf(key);
        return Expected(from,F.Day+from.Days);
    }
    int JarsAhead(string? except)=>Preorders.Where(p=>p.Key!=except&&RangeGoods[p.Key].Kind==SupplyKind.Küche).Sum(p=>p.Units)+
        (PendingPurchase is {FromShop:true} o?o.Slice(o.Delivered,o.Total()).Where(x=>RangeGoods[x.Line.Key].Kind==SupplyKind.Küche).Sum(x=>x.Count):0);
    public PreorderTerms QuotePreorder(string key,int units){
        PreorderTerms Refuse(string why)=>new(key??"",units,0,0,why);
        if(key==null||!RangeGoods.TryGetValue(key,out var item))return Refuse("Unbekannter Artikel.");
        int limit=PreorderLimit(item);
        if(limit==0)return Refuse($"{item.Name} gibt es nur einzeln aus dem Regal.");
        if(units<1||units>limit)return Refuse($"Eine Vorbestellung fasst höchstens {limit} Stück.");
        if(PreorderOf(key)!=null)return Refuse($"Für {item.Name} läuft schon eine Vorbestellung.");
        if(Preorders.Count>=MaxPreorders)return Refuse($"Der Fachmarkt führt höchstens {MaxPreorders} Vorbestellungen für dich.");
        if(units<=OnDisplay(key))return Refuse($"{OnDisplay(key)} Stück stehen im Regal. Vorbestellen kannst du, was heute fehlt.");
        int day=PreorderDay(key);
        if(!OfferSeasons(item.Kind).Contains(SeasonOn(day)))
            return Refuse($"{item.Name} · am Liefertag (Tag {day}) nicht im Sortiment.");
        var room=ReceivingSpace(item,JarsAhead(null));
        if(units>room.Units)return Refuse(room.Message);
        decimal price=ShelfPrice(key,units);
        if(price<=0||!Euro.Valid(price))return Refuse("Bestandsgrenze erreicht.");
        return new(key,units,price,day,"");
    }
    public Result PlacePreorder(PreorderTerms terms){
        if(terms==null)return No("Vorbestellung prüfen.");
        var now=QuotePreorder(terms.Key,terms.Units);
        if(now.Block!="")return No(now.Block);
        if(now!=terms)return No("Preis oder Liefertag haben sich geändert. Vorbestellung erneut prüfen.");
        (Retail().Preorders??=[]).Add(new(now.Key,now.Units,now.Price,F.Day,now.Day));
        Revision++;
        return Yes($"Vorbestellt · {now.Units} × {RangeGoods[now.Key].Name} · Lieferung {DayName(now.Day)} · {Euro.Show(now.Price)} bei Abholung.");
    }
    public Result CancelPreorder(string key){
        if(S.Retail?.Preorders is not {} list||list.Find(p=>p.Key==key) is not {} gone)return No("Keine Vorbestellung für diesen Artikel.");
        list.Remove(gone);
        if(list.Count==0)S.Retail.Preorders=null;
        Revision++;
        return Yes($"Vorbestellung gestrichen · {gone.Units} × {RangeGoods[gone.Key].Name}.");
    }
    // The receipt for pre-orders that wait at the dispatch counter. Their packs never stood on a rack,
    // so neither the rack nor the season is asked. The price is the one agreed on the day of the order.
    public SupplyOffer QuoteReady(IEnumerable<string> keys){
        SupplyOffer Refuse(string why)=>new([],0,0,0,why){InHall=true};
        List<ReceiptLine> lines=[];
        foreach(string key in (keys??[]).Take(MaxPreorders+1)){
            if(key==null||PreorderOf(key) is not {Ready:true} p||lines.Exists(l=>l.Key==key))return Refuse("Vorbestellung prüfen.");
            lines.Add(new(p.Key,p.Units,p.Price));
        }
        if(lines.Count==0)return Refuse("Keine Vorbestellung liegt zur Abholung bereit.");
        decimal cost=lines.Sum(l=>l.Price),jarCost=0;
        int jars=0;
        string? reason=PendingPurchase!=null?OpenOrderBlock:null;
        foreach(var l in lines){
            var product=RangeGoods[l.Key];
            var room=ReceivingSpace(product,jars);
            if(l.Units>room.Units)reason??=room.Message;
            if(product.Kind==SupplyKind.Küche){jars+=l.Units;jarCost+=l.Price;}
            if((long)(S.Retail?.Shelves.GetValueOrDefault(l.Key)?.Sold??0)+l.Units>100_000_000||
               (long)(product.Kind==SupplyKind.Küche?Packs.Bought.GetValueOrDefault(l.Key):InStore(l.Key))+l.Units>100_000_000)reason??="Bestandsgrenze erreicht.";
        }
        foreach(var packets in lines.Where(l=>RangeGoods[l.Key].Kind is SupplyKind.Saatgut or SupplyKind.Großpackungen).GroupBy(l=>SeedOf(l.Key)))
            if(F.Seeds[packets.Key]+packets.Sum(l=>l.Units*(l.Key==packets.Key?1:6))>100_000_000)reason??="Saatlager voll.";
        if(!Euro.Valid(Packs.Paid+jarCost)||!Euro.Valid((S.Retail?.Capital??RetailLedger.InitialCash)+cost)||!Euro.Valid(F.Log.Cost+cost))
            reason??="Buchungsgrenze erreicht.";
        if(F.Money<cost)reason??=$"Dir fehlen {Euro.Show(cost-F.Money)}.";
        return new([..lines],cost,lines.Sum(l=>RangeGoods[l.Key].Grams*l.Units),
            lines.Sum(l=>RangeGoods[l.Key].Millilitres*l.Units),reason??""){InHall=true};
    }
    public SupplyOffer QuoteReady()=>QuoteReady(Preorders.Where(p=>p.Ready).Select(p=>p.Key));
    // Paying turns the pre-orders into one paid order at the dispatch counter. From here on the usual pickup applies.
    public Result PayPreorders(SupplyOffer quote){
        if(quote?.Lines==null||!quote.InHall||quote.Lines.Any(l=>l==null))return No("Vorbestellung prüfen.");
        if(Player.Jobs.Any(j=>ShelfJob(j.Tool)))return No("Erst die Ware einpacken oder den Regalweg beenden.");
        var q=QuoteReady(quote.Lines.Select(l=>l.Key));
        if(q.Block!="")return No(q.Block);
        if(!SameManifest(q,quote))return No("Vorbestellung hat sich geändert. Bitte erneut prüfen.");
        var shop=Retail();
        Pay("Fachmarkt",q.Cost);
        KeepPurchase(q.Lines);
        shop.Capital+=q.Cost;
        foreach(var l in q.Lines){
            if(!shop.Shelves.TryGetValue(l.Key,out var stock))shop.Shelves[l.Key]=stock=new();
            // The supplier is paid out of this sale. The packs pass through the books without touching the rack.
            decimal wholesale=Euro.Round(ListPrice(l.Key,1)*.65m)*l.Units;
            stock.Sold+=l.Units;stock.Income+=l.Price;
            stock.Restocked+=l.Units;stock.Cost+=wholesale;shop.Capital-=wholesale;
        }
        shop.Order=Manifest(q);shop.Order.Day=F.Day;
        shop.LastSlip=new(F.Day,[..q.Lines],0);
        KeepReceipt(shop,q.Lines);
        shop.Preorders!.RemoveAll(p=>q.Lines.Any(l=>l.Key==p.Key));
        if(shop.Preorders.Count==0)shop.Preorders=null;
        if(shop.List.Count>0){
            var bought=q.Lines.ToDictionary(l=>l.Key,l=>l.Units);
            shop.List=shop.List.Select(l=>l with{Units=l.Units-bought.GetValueOrDefault(l.Key)}).Where(l=>l.Units>0).ToList();
        }
        Revision++;
        return Yes($"Bezahlt · −{Euro.Show(q.Cost)} · {shop.Order.Total()} Stück warten an der Ausgabe.");
    }
    // Part of the nightly delivery (SupplyChain.cs): pre-orders arrive with their supplier, snow and a
    // shortage hold them back like every other load. What nobody collects goes back after the holding time.
    void SettlePreorders(RetailLedger shop,HashSet<string> vans){
        if(shop.Preorders is not {} list)return;
        bool snow=F.Weather=="snow";
        var gap=ShortageOn(F.Day);
        for(int i=list.Count-1;i>=0;i--){
            var p=list[i];
            if(p.Ready){if(F.Day>p.Until)list.RemoveAt(i);continue;}
            if(p.Due>F.Day)continue;
            var from=SupplierOf(p.Key);
            if(snow)list[i]=p with{Due=F.Day+1};
            else if(gap!=null&&gap.Supplier==from)list[i]=p with{Due=gap.Until+1};
            else{list[i]=p with{Due=F.Day,Ready=true};vans.Add(from.Key);}
        }
        if(list.Count==0)shop.Preorders=null;
    }
    // Lines for the market mailbox on the morning they matter.
    public IEnumerable<string> PreorderNews(){
        foreach(var p in Preorders){
            string what=$"{p.Units} × {RangeGoods[p.Key].Name}";
            if(p.Ready&&p.Due==F.Day)
                yield return $"Vorbestellung abholbereit · {what} für {Euro.Show(p.Price)} · bis Tag {p.Until} an der Ausgabe zurückgelegt. Bezahlen im Lieferplan des Fachmarkts.";
            else if(p.Ready&&p.Until==F.Day)
                yield return $"Letzter Tag · Vorbestellung {what} liegt nur noch heute an der Ausgabe. Bezahlen im Lieferplan des Fachmarkts.";
            // Only a load that would have been here by now without snow or a shortage, not one that is due tomorrow anyway.
            else if(!p.Ready&&p.Due==F.Day+1&&F.Weather=="snow"&&p.Due>p.Placed+SupplierOf(p.Key).Days)
                yield return $"Schnee · Vorbestellung {what} kommt frühestens morgen früh.";
        }
    }
    // One line per pre-order for the delivery board.
    public string PreorderLine(Preorder p)=>$"{p.Units} × {RangeGoods[p.Key].Name} · {Euro.Show(p.Price)} · "+
        (p.Ready?$"abholbereit bis Tag {p.Until}":$"Lieferung {DayName(p.Due)} (Tag {p.Due})");
    // The suppliers whose vans came this morning, in their fixed order. The delivery board names them.
    public IEnumerable<Supplier> Deliveries=>S.Retail?.Docked is {} keys?Suppliers.Where(s=>keys.Contains(s.Key)):[];
    bool ValidPreorders(RetailLedger shop){
        if(shop.Docked is {} vans&&(vans.Count==0||!vans.SequenceEqual(Suppliers.Select(s=>s.Key).Where(vans.Contains))))return false;
        if(shop.Preorders is not {} list)return true;
        if(list.Count==0||list.Count>MaxPreorders||list.Any(p=>p==null)||list.Select(p=>p.Key).Distinct().Count()!=list.Count)return false;
        foreach(var p in list)
            if(p.Key==null||!RangeGoods.TryGetValue(p.Key,out var item)||p.Units<1||p.Units>PreorderLimit(item)||
               p.Price<=0||!PriceAllowed(p.Key,p.Units,p.Price)||p.Placed<shop.Since||p.Placed>F.Day||p.Due<=p.Placed||
               (p.Ready?p.Due>F.Day||F.Day>p.Until:p.Due<=F.Day||p.Due>F.Day+MaxPreorderWait))return false;
        return true;
    }
}
