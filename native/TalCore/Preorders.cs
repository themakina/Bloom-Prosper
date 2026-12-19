using System.Text.Json.Serialization;  // ↳ Importiert System.Text.Json.Serialization
using Bloom;  // ↳ Importiert Bloom
using static Bloom.Result;  // ↳ Importiert Bloom.Result
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// BP-065.22 · A pre-order asks a supplier for more than the rack holds today. The packs come with the
// supplier's next delivery, wait at the dispatch counter and are paid when they are collected, at the
// price of the day of the order. They never stand on a rack: the retailer pays the supplier out of the
// sale. Number of pre-orders, quantity and holding time are game assumptions.
public sealed record Preorder(string Key,int Units,decimal Price,int Placed,int Due)  // ↳ Definiert den Datensatz Preorder
{  // ↳ Beginn von Preorder
    // The packs stand at the dispatch counter since the morning of Due.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool Ready {get;init;}  // ↳ Definiert die Eigenschaft Ready vom Typ bool
    // The last day on which the counter keeps them.
    [JsonIgnore] public int Until=>Due+Valley.HoldDays;  // ↳ Until liefert Due+Valley.HoldDays
}  // ↳ Ende von Preorder
// What the garden centre promises for a pre-order placed now. Block names the reason when it refuses.
public sealed record PreorderTerms(string Key,int Units,decimal Price,int Day,string Block);  // ↳ Definiert den Datensatz PreorderTerms

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    public const int MaxPreorders=3,HoldDays=3;  // ↳ Legt MaxPreorders, HoldDays vom Typ int an
    // The longest lead time, the longest shortage and the morning after it.
    public const int MaxPreorderWait=8;  // ↳ Initialisiert MaxPreorderWait mit 8
    static readonly IReadOnlyList<Preorder> NoPreorders=[];  // ↳ Initialisiert NoPreorders mit []
    public IReadOnlyList<Preorder> Preorders=>S.Retail?.Preorders??NoPreorders;  // ↳ Preorders liefert S.Retail?.Preorders oder ersatzweise NoPreorders
    public Preorder? PreorderOf(string key)=>S.Retail?.Preorders?.Find(p=>p.Key==key);  // ↳ PreorderOf liefert S.Retail?.Preorders?.Find(p=>p.Key==key)
    // A tool is a single piece from the rack. Everything else comes by the box: twice the rack, eight at least.
    public static int PreorderLimit(SupplyItem item)=>item.Kind==SupplyKind.Werkzeuge?0:Math.Max(8,item.Shelf*2);  // ↳ PreorderLimit liefert je nach item.Kind==SupplyKind… entweder 0 oder Math.Max(8,item…
    // The morning the supplier names for an order placed today. Lead time, snow in the forecast and its shortage count.
    public int PreorderDay(string key){  // ↳ Definiert PreorderDay mit Rückgabetyp int
        var from=SupplierOf(key);  // ↳ Initialisiert from mit SupplierOf(key)
        return Expected(from,F.Day+from.Days);  // ↳ Liefert Expected(from,F.Day+from.Days)
    }  // ↳ Ende von PreorderDay
    int JarsAhead(string? except)=>Preorders.Where(p=>p.Key!=except&&RangeGoods[p.Key].Kind==SupplyKind.Küche).Sum(p=>p.Units)+  // ↳ JarsAhead liefert Preorders.Where(p=>p.Key!…
        (PendingPurchase is {FromShop:true} o?o.Slice(o.Delivered,o.Total()).Where(x=>RangeGoods[x.Line.Key].Kind==SupplyKind.Küche).Sum(x=>x.Count):0);  // ↳ Ergänzt die Deklaration von JarsAhead
    public PreorderTerms QuotePreorder(string key,int units){  // ↳ Definiert QuotePreorder mit Rückgabetyp PreorderTerms
        PreorderTerms Refuse(string why)=>new(key??"",units,0,0,why);  // ↳ Definiert die lokale Funktion Refuse
        if(key==null||!RangeGoods.TryGetValue(key,out var item))return Refuse("Unbekannter Artikel.");  // ↳ Liefert Refuse("Unbekannter Artikel."), falls key==null||!RangeGoods.TryGetValue(key…
        int limit=PreorderLimit(item);  // ↳ Initialisiert limit mit PreorderLimit(item)
        if(limit==0)return Refuse($"{item.Name} gibt es nur einzeln aus dem Regal.");  // ↳ Liefert Refuse($"{item.Name} gibt es nur einzeln…, falls limit==0
        if(units<1||units>limit)return Refuse($"Eine Vorbestellung fasst höchstens {limit} Stück.");  // ↳ Liefert Refuse($"Eine Vorbestellung fasst…, falls units<1||units>limit
        if(PreorderOf(key)!=null)return Refuse($"Für {item.Name} läuft schon eine Vorbestellung.");  // ↳ Liefert Refuse($"Für {item.Name} läuft schon eine…, falls PreorderOf(key)!=null
        if(Preorders.Count>=MaxPreorders)return Refuse($"Der Fachmarkt führt höchstens {MaxPreorders} Vorbestellungen für dich.");  // ↳ Liefert Refuse($"Der Fachmarkt führt höchstens…, falls Preorders.Count>=MaxPreorders
        if(units<=OnDisplay(key))return Refuse($"{OnDisplay(key)} Stück stehen im Regal. Vorbestellen kannst du, was heute fehlt.");  // ↳ Liefert Refuse($"{OnDisplay(key)} Stück stehen im…, falls units<=OnDisplay(key)
        int day=PreorderDay(key);  // ↳ Initialisiert day mit PreorderDay(key)
        if(!OfferSeasons(item.Kind).Contains(SeasonOn(day)))  // ↳ Liefert Refuse($"{item.Name} · am Liefertag (Tag…, falls !OfferSeasons(item.Kind).Contains…
            return Refuse($"{item.Name} · am Liefertag (Tag {day}) nicht im Sortiment.");  // ↳ Liefert Refuse($"{item.Name} · am Liefertag (Tag…
        var room=ReceivingSpace(item,JarsAhead(null));  // ↳ Initialisiert room mit ReceivingSpace(item,JarsAhead(null))
        if(units>room.Units)return Refuse(room.Message);  // ↳ Liefert Refuse(room.Message), falls units>room.Units
        decimal price=ShelfPrice(key,units);  // ↳ Initialisiert price mit ShelfPrice(key,units)
        if(price<=0||!Euro.Valid(price))return Refuse("Bestandsgrenze erreicht.");  // ↳ Liefert Refuse("Bestandsgrenze erreicht."), falls price<=0||!Euro.Valid(price)
        return new(key,units,price,day,"");  // ↳ Liefert eine neue Instanz mit (key,units,price,day,"")
    }  // ↳ Ende von QuotePreorder
    public Result PlacePreorder(PreorderTerms terms){  // ↳ Definiert PlacePreorder mit Rückgabetyp Result
        if(terms==null)return No("Vorbestellung prüfen.");  // ↳ Meldet die Ablehnung „Vorbestellung prüfen.“, falls terms==null
        var now=QuotePreorder(terms.Key,terms.Units);  // ↳ Initialisiert now mit QuotePreorder(terms.Key,terms.Units)
        if(now.Block!="")return No(now.Block);  // ↳ Ruft No mit now.Block auf, falls now.Block!=""
        if(now!=terms)return No("Preis oder Liefertag haben sich geändert. Vorbestellung erneut prüfen.");  // ↳ Ruft No auf, falls now!=terms
        (Retail().Preorders??=[]).Add(new(now.Key,now.Units,now.Price,F.Day,now.Day));  // ↳ Ergänzt new(now.Key,now.Units,now.Price… in (Retail().Preorders??=[])
        Revision++;  // ↳ Erhöht Revision um eins
        return Yes($"Vorbestellt · {now.Units} × {RangeGoods[now.Key].Name} · Lieferung {DayName(now.Day)} · {Euro.Show(now.Price)} bei Abholung.");  // ↳ Ruft Yes auf
    }  // ↳ Ende von PlacePreorder
    public Result CancelPreorder(string key){  // ↳ Definiert CancelPreorder mit Rückgabetyp Result
        if(S.Retail?.Preorders is not {} list||list.Find(p=>p.Key==key) is not {} gone)return No("Keine Vorbestellung für diesen Artikel.");  // ↳ Meldet die Ablehnung „Keine Vorbestellung für diesen Artikel.“, falls S.Retail?.Preorders is not {} list||list…
        list.Remove(gone);  // ↳ Entfernt gone aus list
        if(list.Count==0)S.Retail.Preorders=null;  // ↳ Setzt S.Retail.Preorders auf null, falls list.Count==0
        Revision++;  // ↳ Erhöht Revision um eins
        return Yes($"Vorbestellung gestrichen · {gone.Units} × {RangeGoods[gone.Key].Name}.");  // ↳ Ruft Yes auf
    }  // ↳ Ende von CancelPreorder
    // The receipt for pre-orders that wait at the dispatch counter. Their packs never stood on a rack,
    // so neither the rack nor the season is asked. The price is the one agreed on the day of the order.
    public SupplyOffer QuoteReady(IEnumerable<string> keys){  // ↳ Definiert QuoteReady mit Rückgabetyp SupplyOffer
        SupplyOffer Refuse(string why)=>new([],0,0,0,why){InHall=true};  // ↳ Definiert die lokale Funktion Refuse
        List<ReceiptLine> lines=[];List<Preorder> reservations=[];  // ↳ Initialisiert lines mit []
        foreach(string key in (keys??[]).Take(MaxPreorders+1)){  // ↳ Verarbeitet jedes key aus (keys??[]).Take(MaxPreorders+1)
            if(key==null||PreorderOf(key) is not {Ready:true} p||lines.Exists(l=>l.Key==key))return Refuse("Vorbestellung prüfen.");  // ↳ Liefert Refuse("Vorbestellung prüfen."), falls key==null||PreorderOf(key) is not…
            reservations.Add(p);lines.Add(new(p.Key,p.Units,p.Price));  // ↳ Ergänzt new(p.Key,p.Units,p.Price) in lines
        }  // ↳ Ende von Schleife über (keys??[]).Take(MaxPreorders…
        if(lines.Count==0)return Refuse("Keine Vorbestellung liegt zur Abholung bereit.");  // ↳ Liefert Refuse("Keine Vorbestellung liegt zur…, falls lines.Count==0
        decimal cost=lines.Sum(l=>l.Price),jarCost=0;  // ↳ Legt cost, jarCost vom Typ decimal an
        int jars=0;  // ↳ Initialisiert jars mit 0
        string? reason=PendingPurchase!=null?OpenOrderBlock:null;  // ↳ Initialisiert reason mit je nach PendingPurchase!=null entweder OpenOrderBlock oder null
        foreach(var l in lines){  // ↳ Verarbeitet jedes l aus lines
            var product=RangeGoods[l.Key];  // ↳ Initialisiert product mit RangeGoods[l.Key]
            var room=ReceivingSpace(product,jars);  // ↳ Initialisiert room mit ReceivingSpace(product,jars)
            if(l.Units>room.Units)reason??=room.Message;  // ↳ Setzt reason nur dann auf room.Message, wenn der Wert fehlt, falls l.Units>room.Units
            if(product.Kind==SupplyKind.Küche){jars+=l.Units;jarCost+=l.Price;}  // ↳ Führt den Zweig aus, wenn product.Kind==SupplyKind.Küche
            if((long)(S.Retail?.Shelves.GetValueOrDefault(l.Key)?.Sold??0)+l.Units>100_000_000||  // ↳ Setzt reason nur dann auf "Bestandsgrenze erreicht.", wenn der Wert fehlt, falls (long)(S.Retail?.Shelves…
               (long)(product.Kind==SupplyKind.Küche?Packs.Bought.GetValueOrDefault(l.Key):InStore(l.Key))+l.Units>100_000_000)reason??="Bestandsgrenze erreicht.";  // ↳ Verknüpft die Teilausdrücke mit >
        }  // ↳ Ende von Schleife über lines
        foreach(var packets in lines.Where(l=>RangeGoods[l.Key].Kind is SupplyKind.Saatgut or SupplyKind.Großpackungen).GroupBy(l=>SeedOf(l.Key)))  // ↳ Verarbeitet jedes packets aus lines.Where(l=>RangeGoods[l.Key].Kind is…
            if(F.Seeds[packets.Key]+packets.Sum(l=>l.Units*(l.Key==packets.Key?1:6))>100_000_000)reason??="Saatlager voll.";  // ↳ Setzt reason nur dann auf "Saatlager voll.", wenn der Wert fehlt, falls F.Seeds[packets.Key]+packets.Sum(l=>l…
        if(!Euro.Valid(Packs.Paid+jarCost)||!Euro.Valid((S.Retail?.Capital??RetailLedger.InitialCash)+cost)||!Euro.Valid(F.Log.Cost+cost))  // ↳ Setzt reason nur dann auf "Buchungsgrenze erreicht.", wenn der Wert fehlt, falls !Euro.Valid(Packs.Paid+jarCost)||!Euro…
            reason??="Buchungsgrenze erreicht.";  // ↳ Setzt reason nur dann auf "Buchungsgrenze erreicht.", wenn der Wert fehlt
        if(F.Money<cost)reason??=$"Dir fehlen {Euro.Show(cost-F.Money)}.";  // ↳ Setzt reason nur dann auf $"Dir fehlen {Euro.Show(cost-F…, wenn der Wert fehlt, falls F.Money<cost
        return new([..lines],cost,lines.Sum(l=>RangeGoods[l.Key].Grams*l.Units),  // ↳ Liefert eine neue Instanz mit ([..lines],cost,lines.Sum(l=>RangeGoods[l…
            lines.Sum(l=>RangeGoods[l.Key].Millilitres*l.Units),reason??""){InHall=true,Reservations=reservations};  // ↳ Übergibt lines.Sum(l=>RangeGoods[l.Key]…
    }  // ↳ Ende von QuoteReady
    public SupplyOffer QuoteReady()=>QuoteReady(Preorders.Where(p=>p.Ready).Select(p=>p.Key));  // ↳ QuoteReady liefert QuoteReady(Preorders.Where(p=>p.Ready)…
    // Paying turns the pre-orders into one paid order at the dispatch counter. From here on the usual pickup applies.
    public Result PayPreorders(SupplyOffer quote){  // ↳ Definiert PayPreorders mit Rückgabetyp Result
        if(quote?.Lines==null||!quote.InHall||quote.Lines.Any(l=>l==null))return No("Vorbestellung prüfen.");  // ↳ Meldet die Ablehnung „Vorbestellung prüfen.“, falls quote?.Lines==null||!quote.InHall||quote…
        if(Player.Jobs.Any(j=>ShelfJob(j.Tool)))return No("Erst die Ware einpacken oder den Regalweg beenden.");  // ↳ Meldet die Ablehnung „Erst die Ware einpacken oder den Regalweg beenden.“, falls Player.Jobs.Any(j=>ShelfJob(j.Tool))
        var q=QuoteReady(quote.Lines.Select(l=>l.Key));  // ↳ Initialisiert q mit QuoteReady(quote.Lines.Select(l=>l.Key))
        if(q.Block!="")return No(q.Block);  // ↳ Ruft No mit q.Block auf, falls q.Block!=""
        if(!SameManifest(q,quote))return No("Vorbestellung hat sich geändert. Bitte erneut prüfen.");  // ↳ Meldet die Ablehnung „Vorbestellung hat sich geändert. Bitte erneut prüfen.“, falls !SameManifest(q,quote)
        var shop=Retail();  // ↳ Initialisiert shop mit Retail()
        Pay("Fachmarkt",q.Cost);  // ↳ Ruft Pay auf
        KeepPurchase(q.Lines);  // ↳ Ruft KeepPurchase mit q.Lines auf
        shop.Capital+=q.Cost;  // ↳ Ergänzt shop.Capital um q.Cost
        foreach(var l in q.Lines){  // ↳ Verarbeitet jedes l aus q.Lines
            if(!shop.Shelves.TryGetValue(l.Key,out var stock))shop.Shelves[l.Key]=stock=new();  // ↳ Setzt shop.Shelves[l.Key] auf stock=new(), falls !shop.Shelves.TryGetValue(l.Key,out var…
            // The supplier is paid out of this sale. The packs pass through the books without touching the rack.
            decimal wholesale=Euro.Round(ListPrice(l.Key,1)*.65m)*l.Units;  // ↳ Initialisiert wholesale mit Euro.Round(ListPrice(l.Key,1)*.65m)*l…
            stock.Sold+=l.Units;stock.Income+=l.Price;  // ↳ Ergänzt stock.Sold um l.Units
            stock.Restocked+=l.Units;stock.Cost+=wholesale;shop.Capital-=wholesale;  // ↳ Ergänzt stock.Restocked um l.Units
        }  // ↳ Ende von Schleife über q.Lines
        shop.Order=Manifest(q);shop.Order.Day=F.Day;  // ↳ Setzt shop.Order auf Manifest(q)
        shop.LastSlip=new(F.Day,[..q.Lines],0);  // ↳ Setzt shop.LastSlip auf eine neue Instanz mit (F.Day,[..q.Lines],0)
        KeepReceipt(shop,q.Lines);  // ↳ Ruft KeepReceipt auf
        shop.Preorders!.RemoveAll(p=>q.Lines.Any(l=>l.Key==p.Key));  // ↳ Ruft shop.Preorders!.RemoveAll auf
        if(shop.Preorders.Count==0)shop.Preorders=null;  // ↳ Setzt shop.Preorders auf null, falls shop.Preorders.Count==0
        if(shop.List.Count>0){  // ↳ Führt den Zweig aus, wenn shop.List.Count>0
            var bought=q.Lines.ToDictionary(l=>l.Key,l=>l.Units);  // ↳ Initialisiert bought mit q.Lines.ToDictionary(l=>l.Key,l=>l.Units)
            shop.List=shop.List.Select(l=>l with{Units=l.Units-bought.GetValueOrDefault(l.Key)}).Where(l=>l.Units>0).ToList();  // ↳ Setzt shop.List auf eine Liste aus shop.List.Select(l=>l with{Units=l…
        }  // ↳ Ende von Bedingung shop.List.Count>0
        Revision++;  // ↳ Erhöht Revision um eins
        return Yes($"Bezahlt · −{Euro.Show(q.Cost)} · {shop.Order.Total()} Stück warten an der Ausgabe.");  // ↳ Ruft Yes auf
    }  // ↳ Ende von PayPreorders
    // Part of the nightly delivery (SupplyChain.cs): pre-orders arrive with their supplier, snow and a
    // shortage hold them back like every other load. What nobody collects goes back after the holding time.
    void SettlePreorders(RetailLedger shop,HashSet<string> vans){  // ↳ Definiert die Aktion SettlePreorders
        if(shop.Preorders is not {} list)return;  // ↳ Beendet den Aufruf, falls shop.Preorders is not {} list
        bool snow=F.Weather=="snow";  // ↳ Initialisiert snow mit F.Weather=="snow"
        var gap=ShortageOn(F.Day);  // ↳ Initialisiert gap mit ShortageOn(F.Day)
        for(int i=list.Count-1;i>=0;i--){  // ↳ Wiederholt den Schritt, solange i>=0
            var p=list[i];  // ↳ Initialisiert p mit list[i]
            if(p.Ready){if(F.Day>p.Until)list.RemoveAt(i);continue;}  // ↳ Führt den Zweig aus, wenn p.Ready
            if(p.Due>F.Day)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls p.Due>F.Day
            var from=SupplierOf(p.Key);  // ↳ Initialisiert from mit SupplierOf(p.Key)
            if(snow)list[i]=p with{Due=F.Day+1};  // ↳ Setzt list[i] auf eine Kopie von p mit angepassten Werten, falls snow
            else if(gap!=null&&gap.Supplier==from)list[i]=p with{Due=gap.Until+1};  // ↳ Sonst gilt die Bedingung gap!=null&&gap.Supplier==from
            else{list[i]=p with{Due=F.Day,Ready=true};vans.Add(from.Key);}  // ↳ Führt den Alternativzweig aus
        }  // ↳ Ende von Zählschleife
        if(list.Count==0)shop.Preorders=null;  // ↳ Setzt shop.Preorders auf null, falls list.Count==0
    }  // ↳ Ende von SettlePreorders
    // Lines for the market mailbox on the morning they matter.
    public IEnumerable<string> PreorderNews(){  // ↳ Definiert PreorderNews mit Rückgabetyp IEnumerable<string>
        foreach(var p in Preorders){  // ↳ Verarbeitet jedes p aus Preorders
            string what=$"{p.Units} × {RangeGoods[p.Key].Name}";  // ↳ Initialisiert what mit $"{p.Units} × {RangeGoods[p.Key].Name}"
            if(p.Ready&&p.Due==F.Day)  // ↳ Gibt $"Vorbestellung abholbereit · {what} für… als nächsten Wert aus, falls p.Ready&&p.Due==F.Day
                yield return $"Vorbestellung abholbereit · {what} für {Euro.Show(p.Price)} · bis Tag {p.Until} an der Ausgabe zurückgelegt. Bezahlen im Lieferplan des Fachmarkts.";  // ↳ Gibt $"Vorbestellung abholbereit · {what} für… als nächsten Wert aus
            else if(p.Ready&&p.Until==F.Day)  // ↳ Sonst gilt die Bedingung p.Ready&&p.Until==F.Day
                yield return $"Letzter Tag · Vorbestellung {what} liegt nur noch heute an der Ausgabe. Bezahlen im Lieferplan des Fachmarkts.";  // ↳ Gibt $"Letzter Tag · Vorbestellung {what} liegt… als nächsten Wert aus
            // Only a load that would have been here by now without snow or a shortage, not one that is due tomorrow anyway.
            else if(!p.Ready&&p.Due==F.Day+1&&F.Weather=="snow"&&p.Due>p.Placed+SupplierOf(p.Key).Days)  // ↳ Sonst gilt die Bedingung !p.Ready&&p.Due==F.Day+1&&F.Weather=…
                yield return $"Schnee · Vorbestellung {what} kommt frühestens morgen früh.";  // ↳ Gibt $"Schnee · Vorbestellung {what} kommt… als nächsten Wert aus
        }  // ↳ Ende von Schleife über Preorders
    }  // ↳ Ende von PreorderNews
    // One line per pre-order for the delivery board.
    public string PreorderLine(Preorder p)=>$"{p.Units} × {RangeGoods[p.Key].Name} · {Euro.Show(p.Price)} · "+  // ↳ PreorderLine liefert $"{p.Units} × {RangeGoods[p.Key].Name} ·…
        (p.Ready?$"abholbereit bis Tag {p.Until}":$"Lieferung {DayName(p.Due)} (Tag {p.Due})");  // ↳ Ergänzt die Deklaration von PreorderLine
    // The suppliers whose vans came this morning, in their fixed order. The delivery board names them.
    public IEnumerable<Supplier> Deliveries=>S.Retail?.Docked is {} keys?Suppliers.Where(s=>keys.Contains(s.Key)):[];  // ↳ Deliveries liefert je nach S.Retail?.Docked is {}… entweder Suppliers.Where(s… oder []
    bool ValidPreorders(RetailLedger shop){  // ↳ Definiert ValidPreorders mit Rückgabetyp bool
        if(shop.Docked is {} vans&&(vans.Count==0||!vans.SequenceEqual(Suppliers.Select(s=>s.Key).Where(vans.Contains))))return false;  // ↳ Liefert false, falls shop.Docked is {} vans&&(vans.Count=…
        if(shop.Preorders is not {} list)return true;  // ↳ Liefert true, falls shop.Preorders is not {} list
        if(list.Count==0||list.Count>MaxPreorders||list.Any(p=>p==null)||list.Select(p=>p.Key).Distinct().Count()!=list.Count)return false;  // ↳ Liefert false, falls list.Count==0||list.Count>MaxPreorders||…
        foreach(var p in list)  // ↳ Verarbeitet jedes p aus list
            if(p.Key==null||!RangeGoods.TryGetValue(p.Key,out var item)||p.Units<1||p.Units>PreorderLimit(item)||  // ↳ Liefert false, falls p.Key==null||!RangeGoods.TryGetValue(p…
               p.Price<=0||!PriceAllowed(p.Key,p.Units,p.Price)||p.Placed<shop.Since||p.Placed>F.Day||p.Due<=p.Placed||  // ↳ Verknüpft die Teilausdrücke mit <=
               (p.Ready?p.Due>F.Day||F.Day>p.Until:p.Due<=F.Day||p.Due>F.Day+MaxPreorderWait))return false;  // ↳ Ergänzt die Bedingung p.Key==null||!RangeGoods.TryGetValue(p.Key…
        return true;  // ↳ Liefert true
    }  // ↳ Ende von ValidPreorders
}  // ↳ Ende von Valley
