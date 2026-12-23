using System.Text.Json.Serialization;  // ↳ Importiert System.Text.Json.Serialization
using Bloom;  // ↳ Importiert Bloom
using static Bloom.Result;  // ↳ Importiert Bloom.Result
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public enum SupplyKind { Saatgut, Garten, Tierbedarf, Küche, Bauteile, Werkzeuge, Obstbäume, Großpackungen, Kräuter, Blütenstauden, Gehölze, Sträucher, Kübelpflanzen }  // ↳ Definiert die Aufzählung SupplyKind
public sealed record SupplyItem(string Key,string Name,SupplyKind Kind,int Grams,int Millilitres,int Shelf,int Refill,string Use);  // ↳ Definiert den Datensatz SupplyItem
public sealed record BasketLine(string Key,int Units);  // ↳ Definiert den Datensatz BasketLine
public sealed record ReceiptLine(string Key,int Units,decimal Price);  // ↳ Definiert den Datensatz ReceiptLine
public sealed record SupplyLoad(int Start,int Units,int Grams,int Millilitres);  // ↳ Definiert den Datensatz SupplyLoad
public sealed record SupplyOffer(ReceiptLine[] Lines,decimal Cost,int Grams,int Millilitres,string Block)  // ↳ Definiert den Datensatz SupplyOffer
{  // ↳ Beginn von SupplyOffer
    public CargoLeg Leg {get;init;}  // ↳ Definiert die Eigenschaft Leg vom Typ CargoLeg
    public int Yard {get;init;}  // ↳ Definiert die Eigenschaft Yard vom Typ int
    public bool InHall {get;init;}  // ↳ Definiert die Eigenschaft InHall vom Typ bool
    internal IReadOnlyList<Preorder>? Reservations {get;init;}  // ↳ Die Freigabe gehört nur zu den unveränderlichen Zusagen dieser Vorschau.
    internal IReadOnlyList<Bought>? Receipts {get;init;}  // ↳ Ein neuer Restbeleg verlangt auch bei gleicher Erstattung eine neue Bestätigung.
    public decimal Reserve {get;init;}  // ↳ Definiert die Eigenschaft Reserve vom Typ decimal
}  // ↳ Ende von SupplyOffer
public sealed record HaulEstimate(SupplyLoad[] Loads,int Capacity,int Kg,int Litres,double Metres,double Minutes,string Block);  // ↳ Definiert den Datensatz HaulEstimate
public sealed class RetailStock  // ↳ Definiert die Klasse RetailStock
{  // ↳ Beginn von RetailStock
    public int Sold,Restocked,Received;  // ↳ Legt Sold, Restocked, Received vom Typ int an
    public decimal Income,Cost;  // ↳ Legt Income, Cost vom Typ decimal an
    internal bool Covers(int units,decimal amount)=>  // ↳ Nur die Käufe des Hofs zählen, Dorfkunden haben getrennte Beträge.
        Sold==units?Income==amount:Sold>units&&Income>amount;  // ↳ Bei älteren Verkäufen außerhalb des Belegfensters bleibt ein positiver Restumsatz.
    // Packs bought by village households. Separate from the player's receipts and booked expenses.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Village;  // ↳ Legt Village vom Typ int an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public decimal VillageIncome;  // ↳ Legt VillageIncome vom Typ decimal an
}  // ↳ Ende von RetailStock
public readonly record struct CourierSlot(int Day,int Start,int Units){  // ↳ Für die bezahlte Fahrt bleiben Tag, Beginn in Spielminuten und Teilmenge zusammen.
    public const int Window=180;  // ↳ Die geplante Zustellung hat ab dem Ladebeginn drei Spielstunden Zeit.
    [JsonIgnore] public bool Valid=>Start is 0 or 540 or 780 or 1020&&Units is >=1 and <=Valley.HandLimit;  // ↳ Null steht für die bisherige sofortige Verladung.
    public string Label()=>Start==0?"Sofort":$"{Start/60}–{(Start+Window)/60} Uhr";  // ↳ Verwendet dieselben Zeiten im Entwurf und auf dem Auftrag.
}  // ↳ Ende des Lieferfensters.
public sealed class CollectOrder  // ↳ Definiert die Klasse CollectOrder
{  // ↳ Beginn von CollectOrder
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public CargoLeg Leg;  // ↳ Legt Leg vom Typ CargoLeg an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Yard;  // ↳ Legt Yard vom Typ int an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool InHall;  // ↳ Legt InHall vom Typ bool an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool Courier;  // ↳ Legt Courier vom Typ bool an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public CourierSlot? Slot;  // ↳ Bisherige Sofortfahrten ohne Teilung brauchen keinen zusätzlichen Speicherwert.
    [JsonIgnore] public bool FromShop=>Leg is CargoLeg.Shopping or CargoLeg.Direct;  // ↳ FromShop liefert Leg is CargoLeg.Shopping or CargoLeg…
    public List<ReceiptLine> Lines=[];  // ↳ Initialisiert Lines mit []
    public int Day,Delivered;  // ↳ Legt Day, Delivered vom Typ int an
    public int Carrier=-1,Capacity,OnBoard;  // ↳ Legt Carrier, Capacity, OnBoard vom Typ int an
    public bool Repeat;  // ↳ Legt Repeat vom Typ bool an
    public int Total()=>Lines.Sum(l=>l.Units);  // ↳ Total liefert die Summe für Lines
    public IEnumerable<(ReceiptLine Line,int Before,int Count)> Slice(int start,int count){  // ↳ Definiert Slice mit Rückgabetyp IEnumerable<(ReceiptLine Line,int Before…
        foreach(var line in Lines){  // ↳ Verarbeitet jedes line aus Lines
            if(start>=line.Units){start-=line.Units;continue;}  // ↳ Führt den Zweig aus, wenn start>=line.Units
            int take=Math.Min(count,line.Units-start);  // ↳ Initialisiert take mit den kleineren Wert aus (count,line.Units-start)
            yield return (line,start,take);  // ↳ Gibt (line,start,take) als nächsten Wert aus
            count-=take;start=0;  // ↳ Zieht take von count ab
            if(count==0)yield break;  // ↳ Beendet die Folge, falls count==0
        }  // ↳ Ende von Schleife über Lines
    }  // ↳ Ende von Slice
}  // ↳ Ende von CollectOrder
public sealed class RetailLedger  // ↳ Definiert die Klasse RetailLedger
{  // ↳ Beginn von RetailLedger
    public Dictionary<string,RetailStock> Shelves=[];  // ↳ Initialisiert Shelves mit []
    [JsonConverter(typeof(SortedNames))]public HashSet<string> Stars=[];  // ↳ Initialisiert Stars mit []
    public List<BasketLine> List=[];  // ↳ Initialisiert List mit []
    public CollectOrder? Order;  // ↳ Legt Order vom Typ CollectOrder? an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public ShelfSale? Surplus;  // ↳ Merkt den einen am Morgen ausgewählten Restposten auch nach dem ersten Verkauf.
    public int Since;  // ↳ Legt Since vom Typ int an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Dictionary<string,int>? Planted;  // ↳ Legt Planted vom Typ Dictionary<string,int>? an
    public const decimal InitialCash=240;  // ↳ Initialisiert InitialCash mit 240
    public decimal Capital=InitialCash;  // ↳ Initialisiert Capital mit InitialCash
    public int Installed;  // ↳ Legt Installed vom Typ int an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Dictionary<int,AssemblyState>? Works;  // ↳ Legt Works vom Typ Dictionary<int,AssemblyState>? an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Dictionary<string,int>? Built;  // ↳ Legt Built vom Typ Dictionary<string,int>? an
    // Einbauten je Haus (BP-021.32): Kennung des Hauses → Karte des Einbaus → Anzahl. Fehlt bei Höfen ohne Einbau.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Dictionary<int,Dictionary<string,int>>? Fitted;  // ↳ Die verbauten Teile fehlen im Hauslager, bis der Einbau wieder gelöst ist.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public ShoppingCart? Cart;  // ↳ Legt Cart vom Typ ShoppingCart? an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public PurchaseSlip? LastSlip;  // ↳ Legt LastSlip vom Typ PurchaseSlip? an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public List<HallGuest>? Guests;  // ↳ Legt Guests vom Typ List<HallGuest>? an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public List<int>? Line;  // ↳ Legt Line vom Typ List<int>? an
    // Ordered packs on the road to the garden centre (SupplyChain.cs).
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public List<Inbound>? Incoming;  // ↳ Legt Incoming vom Typ List<Inbound>? an
    // What the farm has ordered ahead from the suppliers, and whose vans came this morning (Preorders.cs).
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public List<Preorder>? Preorders;  // ↳ Legt Preorders vom Typ List<Preorder>? an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public List<string>? Docked;  // ↳ Legt Docked vom Typ List<string>? an
    // Noch gültige Belegpositionen und Erstattung für Ware auf dem Weg zum Markt (Returns.cs).
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public List<Bought>? Recent;  // ↳ Legt Recent vom Typ List<Bought>? an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public List<ReceiptLine>? Carried;  // ↳ Legt Carried vom Typ List<ReceiptLine>? an
}  // ↳ Ende von RetailLedger

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    // Packaging mass, envelope volume and supplier cadence are game assumptions, not botanical measurements.
    static readonly Lazy<Dictionary<string,SupplyItem>> Products=new(()=>MakeRange().ToDictionary(p=>p.Key));  // ↳ Initialisiert Products mit eine neue Instanz mit (()=>MakeRange().ToDictionary(p=>p.Key))
    public static IReadOnlyDictionary<string,SupplyItem> RangeGoods=>Products.Value;  // ↳ RangeGoods liefert Products.Value
    static IEnumerable<SupplyItem> MakeRange(){  // ↳ Definiert MakeRange mit Rückgabetyp IEnumerable<SupplyItem>
        foreach(var (key,g) in Content.Goods.Where(k=>Content.Crop(k.Key)))  // ↳ Setzt MakeRange fort
            yield return new(key,g.Name,SupplyKind.Saatgut,35,105,24,6,"Saatportion · Pflanzabstand bestimmt den Bedarf");  // ↳ Gibt new(key,g.Name,SupplyKind.Saatgut,35,105… als nächsten Wert aus
        yield return new("compost","Kompost",SupplyKind.Garten,3200,5000,16,4,"5-l-Beutel · eine Gabe für ein Beet");  // ↳ Gibt new("compost","Kompost",SupplyKind.Garten… als nächsten Wert aus
        yield return new("wheat","Futterweizen",SupplyKind.Tierbedarf,750,1100,24,6,"Portion für die Hühner im Stall");  // ↳ Gibt new("wheat","Futterweizen",SupplyKind… als nächsten Wert aus
        foreach(var (id,card) in Library.Packaging){  // ↳ Setzt MakeRange fort
            int ml=card.Container!.Ml;  // ↳ Initialisiert ml mit card.Container!.Ml
            yield return new(id,card.Name,SupplyKind.Küche,100+ml/3,ml+280,24,6,$"{ml} ml · leeres Glas für die Einkochküche");  // ↳ Gibt new(id,card.Name,SupplyKind.Küche,100+ml/3… als nächsten Wert aus
        }  // ↳ Ende von MakeRange
        foreach(var card in Library.Cards.Values)  // ↳ Verarbeitet jedes card aus Library.Cards.Values
            if(card.Component is {} p)yield return new(card.Id,p.Label,SupplyKind.Bauteile,p.Grams,p.Millilitres,p.Shelf,p.Refill,p.Use);  // ↳ Gibt new(card.Id,p.Label,SupplyKind.Bauteile,p… als nächsten Wert aus, falls card.Component is {} p
        foreach(var card in Library.Cards.Values)  // ↳ Verarbeitet jedes card aus Library.Cards.Values
            if(card.Implement is {} tool)yield return new(card.Id,card.Name,SupplyKind.Werkzeuge,tool.Grams,tool.Millilitres,1,1,  // ↳ Gibt new(card.Id,card.Name,SupplyKind.Werkzeuge… als nächsten Wert aus, falls card.Implement is {} tool
                $"{Label(tool.Action)} · +{tool.Percent} % Arbeitstempo bei eigener Arbeit nach Abholung.");  // ↳ Übergibt $"{Label(tool.Action)} · +{tool.Percent} %…
        foreach(var product in GardenGoods())yield return product;  // ↳ Verarbeitet jedes product aus GardenGoods()
        yield return new("lamp","Leuchtenbausatz",SupplyKind.Bauteile,3600,6800,12,2,"Hofleuchte · beim Einzelbau automatisch verwenden");  // ↳ Gibt new("lamp","Leuchtenbausatz",SupplyKind… als nächsten Wert aus
        foreach(var product in VarietyGoods())yield return product;  // ↳ Handelssorten (BP-036.04) stehen zuletzt, damit Regale und Dorfeinkäufe bestehender Höfe gleich bleiben.
    }  // ↳ Ende von MakeRange
    RetailLedger Retail()=>S.Retail??=new(){Since=F.Day};  // ↳ Retail liefert S.Retail??=new(){Since=F.Day}
    // The garden centre follows the planting season with its ornamental plants. Seed, supplies, technology,
    // building parts and the fruit trees of the orchard course stay on sale all year. Every season offers
    // some pots. Paid goods and packs already in the cart are never withdrawn.
    static readonly int[] AllYear=[0,1,2,3],MildSeasons=[0,1,2],PlantingSeasons=[0,2,3];  // ↳ Legt AllYear, MildSeasons, PlantingSeasons vom Typ int[] an
    public static IReadOnlyList<int> OfferSeasons(SupplyKind kind)=>kind switch{  // ↳ OfferSeasons liefert den passenden Fall für kind
        SupplyKind.Kräuter or SupplyKind.Blütenstauden or SupplyKind.Kübelpflanzen=>MildSeasons,  // ↳ Für SupplyKind.Kräuter or… gilt MildSeasons
        SupplyKind.Gehölze or SupplyKind.Sträucher=>PlantingSeasons,  // ↳ Für SupplyKind.Gehölze or… gilt PlantingSeasons
        _=>AllYear  // ↳ Für _ gilt AllYear
    };  // ↳ Ende von OfferSeasons
    // What the hall shows on the rack. Off-season stock waits in the back room and is restocked as usual.
    public int OnDisplay(string key)=>InSeason(key)?OnShelf(key):0;  // ↳ OnDisplay liefert je nach InSeason(key) entweder OnShelf(key) oder 0
    public bool InSeason(string key)=>OfferSeasons(RangeGoods[key].Kind).Contains(F.Season);  // ↳ InSeason liefert OfferSeasons(RangeGoods[key].Kind)…
    public string SeasonBlock(string key){  // ↳ Definiert SeasonBlock mit Rückgabetyp string
        if(InSeason(key))return "";  // ↳ Liefert "", falls InSeason(key)
        var seasons=OfferSeasons(RangeGoods[key].Kind);  // ↳ Initialisiert seasons mit OfferSeasons(RangeGoods[key].Kind)
        int next=Enumerable.Range(1,3).Select(i=>(F.Season+i)%4).First(seasons.Contains);  // ↳ Initialisiert next mit Enumerable.Range(1,3).Select(i=>(F.Season…
        return $"{RangeGoods[key].Name} · im {Data.Book.Seasons[F.Season]} nicht im Sortiment. Wieder ab {Data.Book.Seasons[next]}.";  // ↳ Liefert $"{RangeGoods[key].Name} · im {Data.Book…
    }  // ↳ Ende von SeasonBlock
    public CollectOrder? PendingPurchase=>S.Retail?.Order;  // ↳ PendingPurchase liefert S.Retail?.Order
    public int OnShelf(string key){  // ↳ Definiert OnShelf mit Rückgabetyp int
        var stock=S.Retail?.Shelves.GetValueOrDefault(key);  // ↳ Initialisiert stock mit S.Retail?.Shelves.GetValueOrDefault(key)
        return RangeGoods[key].Shelf-InCart(key)+(stock?.Restocked??0)-(stock?.Sold??0)-(stock?.Village??0)-InBaskets(key);  // ↳ Liefert RangeGoods[key].Shelf-InCart(key)+(stock?…
    }  // ↳ Ende von OnShelf
    public int InStore(string key)=>RangeGoods[key].Kind switch{  // ↳ InStore liefert den passenden Fall für RangeGoods[key].Kind
        SupplyKind.Werkzeuge=>S.Retail?.Shelves.GetValueOrDefault(key)?.Received??0,  // ↳ Für SupplyKind.Werkzeuge gilt S.Retail?.Shelves… oder ersatzweise 0
        SupplyKind.Obstbäume=>(S.Retail?.Shelves.GetValueOrDefault(key)?.Received??0)-(S.Retail?.Planted?.GetValueOrDefault(key)??0),  // ↳ Für SupplyKind.Obstbäume gilt (S.Retail?.Shelves.GetValueOrDefault(key)?…
        SupplyKind.Großpackungen=>F.Seeds[SeedOf(key)]/6,  // ↳ Für SupplyKind.Großpackungen gilt F.Seeds[SeedOf(key)]/6
        >=SupplyKind.Kräuter=>(S.Retail?.Shelves.GetValueOrDefault(key)?.Received??0)-S.Sites.Count(b=>b.Display==key),  // ↳ Für >=SupplyKind.Kräuter gilt (S.Retail?.Shelves.GetValueOrDefault(key)?…
        SupplyKind.Saatgut when IsTradeVariety(key)=>VarietyStock(key),  // ↳ Eine Handelssorte zählt nur ihre eigene Linie, nicht das ganze Saatlager der Kultur.
        SupplyKind.Küche=>Packs.Left(key), SupplyKind.Saatgut=>F.Seeds[key],  // ↳ Für SupplyKind.Küche gilt Packs.Left(key)
        SupplyKind.Bauteile when key!="lamp"=>PartInventory(key),  // ↳ Für SupplyKind.Bauteile gilt PartInventory(key)
        SupplyKind.Bauteile=>(S.Retail?.Shelves.GetValueOrDefault(key)?.Received??0)-(S.Retail?.Installed??0),  // ↳ Für SupplyKind.Bauteile gilt (S.Retail?.Shelves.GetValueOrDefault(key)?…
        _=>F.Items[key]  // ↳ Für _ gilt F.Items[key]
    };  // ↳ Ende von InStore
    // The price without an offer (Bargains.cs). The retailer's purchase price and the ledger follow it.
    public decimal ListPrice(string key,int units)=>RangeGoods[key].Kind switch{  // ↳ ListPrice liefert den passenden Fall für RangeGoods[key].Kind
        SupplyKind.Werkzeuge=>Library.Cards[key].Implement!.Price*units,  // ↳ Für SupplyKind.Werkzeuge gilt Library.Cards[key].Implement!.Price*units
        SupplyKind.Obstbäume=>Library.Cards[key].Orchard!.Price*units,  // ↳ Für SupplyKind.Obstbäume gilt Library.Cards[key].Orchard!.Price*units
        SupplyKind.Großpackungen=>Game.PurchasePrice(SeedOf(key),6)*units,  // ↳ Für SupplyKind.Großpackungen gilt Game.PurchasePrice(SeedOf(key),6)*units
        >=SupplyKind.Kräuter=>Pots[key].Price*units,  // ↳ Für >=SupplyKind.Kräuter gilt Pots[key].Price*units
        SupplyKind.Küche=>PackQuote(key,units),  // ↳ Für SupplyKind.Küche gilt PackQuote(key,units)
        SupplyKind.Bauteile when key!="lamp"=>Library.Cards[key].Component!.Price*units,  // ↳ Für SupplyKind.Bauteile gilt Library.Cards[key].Component!.Price*units
        SupplyKind.Bauteile=>Euro.Round(Spec.All[key].Price*.80m*units),  // ↳ Für SupplyKind.Bauteile gilt den gerundeten Wert aus (Spec.All[key].Price*.80m*units)
        _=>Game.PurchasePrice(SeedOf(key),units)  // ↳ Saat einer Handelssorte kostet wie die Saat ihrer Grundkultur, samt Staffel.
    };  // ↳ Ende von ListPrice
    public Result SaveBasket(IEnumerable<BasketLine> rows){  // ↳ Definiert SaveBasket mit Rückgabetyp Result
        var copy=rows.Take(RangeGoods.Count+1).ToList();  // ↳ Initialisiert copy mit eine Liste aus rows.Take(RangeGoods.Count+1)
        if(!BasketValid(copy,receipt:true))return No("Menge oder Artikel prüfen.");  // ↳ Meldet die Ablehnung „Menge oder Artikel prüfen.“, falls !BasketValid(copy,receipt:true)
        Retail().List=copy;Revision++;return Yes("Einkaufsliste gespeichert.");  // ↳ Setzt Retail().List auf copy
    }  // ↳ Ende von SaveBasket
    // Eine Wunschliste darf auch die Vorbestellmenge vom Beleg enthalten.
    // Am Regal gilt weiterhin die Regalgröße. Eine Rückgabe kann mehrere Belege umfassen.
    static bool BasketValid(List<BasketLine> rows,bool receipt=false,bool returning=false)=>rows.Count<=RangeGoods.Count&&rows.All(r=>  // ↳ BasketValid liefert rows.Count<=RangeGoods.Count&&rows.All(r=>…
        r is { Key:not null,Units:>0 }&&RangeGoods.TryGetValue(r.Key,out var item)&&  // ↳ Verknüpft die Teilausdrücke mit &&
        r.Units<=(returning?ReturnLimit(item):receipt?Math.Max(item.Shelf,PreorderLimit(item)):item.Shelf))&&  // ↳ Verknüpft die Teilausdrücke mit <=
        rows.Select(r=>r.Key).Distinct().Count()==rows.Count;  // ↳ Verknüpft die Teilausdrücke mit ==
    public Result StarProduct(string key){  // ↳ Definiert StarProduct mit Rückgabetyp Result
        if(!RangeGoods.ContainsKey(key))return No("Unbekannter Artikel.");  // ↳ Meldet die Ablehnung „Unbekannter Artikel.“, falls !RangeGoods.ContainsKey(key)
        var stars=Retail().Stars;  // ↳ Initialisiert stars mit Retail().Stars
        if(!stars.Add(key))stars.Remove(key);  // ↳ Entfernt key aus stars, falls !stars.Add(key)
        Revision++;return Yes(stars.Contains(key)?"Im Fachmarkt gemerkt.":"Aus den Favoriten entfernt.");  // ↳ Erhöht Revision um eins
    }  // ↳ Ende von StarProduct
    public SupplyOffer QuoteBasket(IEnumerable<BasketLine> requested)=>QuoteItems(requested,false);  // ↳ QuoteBasket liefert QuoteItems(requested,false)
    // Shared between the list preview and the final till. Glass sizes compete for
    // the same rack even when they are in different aisles or partly in the cart.
    (int Units,ShoppingBarrier Reason,string Message) ReceivingSpace(SupplyItem item,int jars){  // ↳ Definiert ReceivingSpace mit Rückgabetyp (int Units,ShoppingBarrier Reason,string…
        if(item.Kind==SupplyKind.Werkzeuge&&InStore(item.Key)>0)  // ↳ Ein Werkzeug, das der Hof schon im Einsatz hat, kommt kein zweites Mal in den Korb, der Grund lautet „… · schon im Einsatz.“
            return (0,ShoppingBarrier.Owned,$"{item.Name} · schon im Einsatz.");  // ↳ Wie die übrigen Gründe am Regal ohne Verb, das zu Grabespaten wie zu Saatgutsiebe passen müsste. Bis zum 23.12. „… ist schon im Einsatz“.
        if(item.Kind!=SupplyKind.Küche)return (int.MaxValue,ShoppingBarrier.None,"");  // ↳ Liefert (int.MaxValue,ShoppingBarrier.None,""), falls item.Kind!=SupplyKind.Küche
        if(S.Workshops.Count==0)return (0,ShoppingBarrier.Kitchen,"Für die Gläser brauchst du eine Einkochküche.");  // ↳ Liefert (0,ShoppingBarrier.Kitchen,"Für die Gläser…, falls S.Workshops.Count==0
        int spaces=Math.Max(0,Rack-Packs.Stored-jars);  // ↳ Initialisiert spaces mit den größeren Wert aus (0,Rack-Packs.Stored-jars)
        return (spaces,ShoppingBarrier.Rack,$"Nur {spaces} weitere Plätze im Glasregal frei.");  // ↳ Liefert (spaces,ShoppingBarrier.Rack,$"Nur…
    }  // ↳ Ende von ReceivingSpace
    SupplyOffer QuoteItems(IEnumerable<BasketLine> requested,bool held){  // ↳ Definiert QuoteItems mit Rückgabetyp SupplyOffer
        var rows=requested.Take(RangeGoods.Count+1).ToList();  // ↳ Initialisiert rows mit eine Liste aus requested.Take(RangeGoods.Count+1)
        if(!BasketValid(rows,receipt:!held)||rows.Count==0)return new([],0,0,0,"Wähle Artikel und Menge.");  // ↳ Liefert eine neue Instanz mit ([],0,0,0,"Wähle Artikel und Menge."), falls !BasketValid(rows,receipt:!held)||rows.Count==0
        var lines=rows.Select(l=>new ReceiptLine(l.Key,l.Units,ShelfPrice(l.Key,l.Units))).ToArray();  // ↳ Initialisiert lines mit ein Array aus rows.Select(l=>new ReceiptLine(l.Key,l…
        return QuotePurchase(lines,held);  // ↳ Übergibt die aktuellen Regalpreise an dieselbe Prüfung wie die Ausgabe.
    }  // ↳ Ende der Regalabfrage.
    SupplyOffer QuotePurchase(ReceiptLine[] lines,bool held,IReadOnlyList<Preorder>? reservations=null){  // ↳ Verwendet die übergebenen Positionspreise einschließlich eventueller früherer Zusagen.
        decimal cost=0,jarCost=0;int jars=0,grams=0,volume=0;  // ↳ Addiert bereits gerundete Beträge und die tatsächlichen Transportmaße.
        Dictionary<string,int>? seeds=null;  // ↳ Nur Saatposten brauchen die gemeinsame Grenze für Einzelportionen und Großpackungen.
        string? reason=PendingPurchase!=null?OpenOrderBlock:null;  // ↳ Eine bestehende Lieferung hat Vorrang vor allen weiteren Sperrgründen.
        foreach(var l in lines){  // ↳ Prüft jede Position einmal in der gewählten Reihenfolge.
            var key=l.Key;var product=RangeGoods[key];  // ↳ Nutzt denselben Artikel für Bestand, Platz und Gewicht.
            cost+=l.Price;grams+=product.Grams*l.Units;volume+=product.Millilitres*l.Units;  // ↳ Ermittelt die Summen auch bei einer gesperrten Vorschau.
            if(reservations==null){  // ↳ Für Ware an der Ausgabe gelten weder die heutige Saison noch der freie Regalbestand.
                int cart=held?InCart(key):0;  // ↳ An der Hallenkasse gehört der eigene Wagen zur verfügbaren Menge.
                if(l.Units>cart)reason??=SeasonBlock(key) is {Length:>0} off?off:null;  // ↳ Bereits eingepackte Ware behält ihre Freigabe.
                if(l.Units>product.Shelf)reason??=$"{product.Name} · für {l.Units} Stück bitte vorbestellen.";  // ↳ Zeigt die vollständige Wunschmenge samt aktuellem Preis, sperrt aber den Direktkauf.
                int free=OnShelf(key);  // ↳ Derselbe Regalwert gilt für Prüfung und Rückmeldung.
                if(free+cart<l.Units)reason??=$"{product.Name} · nur {free} am Markt. {RestockNote(key)}".TrimEnd();  // ↳ Nennt den nächsten Nachschub.
            }  // ↳ Ende der Regalprüfung.
            if(product.Kind is SupplyKind.Saatgut or SupplyKind.Großpackungen){  // ↳ Rechnet alle Packungen in die Lagergröße der jeweiligen Kultur um.
                string crop=SeedOf(key);seeds??=[];  // ↳ Legt die Mengenliste erst bei der ersten Kultur an.
                seeds[crop]=seeds.GetValueOrDefault(crop)+l.Units*(product.Kind==SupplyKind.Großpackungen?6:1);  // ↳ Einzelportionen, Sorten und Sechserpackungen teilen dasselbe Saatlager der Kultur.
            }  // ↳ Ende der Saatzählung.
            var room=ReceivingSpace(product,jars);  // ↳ Initialisiert room mit ReceivingSpace(product,jars)
            if(l.Units>room.Units)reason??=room.Message;  // ↳ Setzt reason nur dann auf room.Message, wenn der Wert fehlt, falls l.Units>room.Units
            if(product.Kind==SupplyKind.Küche){jars+=l.Units;jarCost+=l.Price;}  // ↳ Führt den Zweig aus, wenn product.Kind==SupplyKind.Küche
            if((long)(S.Retail?.Shelves.GetValueOrDefault(key)?.Sold??0)+l.Units>100_000_000||  // ↳ Setzt reason nur dann auf "Bestandsgrenze erreicht.", wenn der Wert fehlt, falls (long)(S.Retail?.Shelves…
               (long)(product.Kind==SupplyKind.Küche?Packs.Bought.GetValueOrDefault(key):InStore(key))+l.Units>100_000_000||  // ↳ Verknüpft die Teilausdrücke mit >
               l.Price<=0)reason??="Bestandsgrenze erreicht.";  // ↳ Verknüpft die Teilausdrücke mit <=
        }  // ↳ Ende von Schleife über lines
        if(seeds!=null)foreach(var (crop,units) in seeds)  // ↳ Prüft die gemeinsame Saatmenge nach den Einzelgrenzen wie bisher.
            if(F.Seeds[crop]+units>100_000_000)reason??="Saatlager voll.";  // ↳ Die erste Sperre bleibt erhalten.
        if(!Euro.Valid(Packs.Paid+jarCost)||!Euro.Valid((S.Retail?.Capital??RetailLedger.InitialCash)+cost)||!Euro.Valid(F.Log.Cost+cost))  // ↳ Setzt reason nur dann auf "Buchungsgrenze erreicht.", wenn der Wert fehlt, falls !Euro.Valid(Packs.Paid+jarCost)||!Euro…
            reason??="Buchungsgrenze erreicht.";  // ↳ Setzt reason nur dann auf "Buchungsgrenze erreicht.", wenn der Wert fehlt
        int kept=S.Retail?.Recent?.Count??0;  // ↳ Die bisherigen Ansprüche bleiben bis zum Fristende erhalten.
        if(kept+lines.Length>MaxReceipts&&kept+lines.Count(l=>Returnable(l.Key))>MaxReceipts)  // ↳ Prüft bei Platzmangel nur rückgabefähige Positionen, auch für Abholungen an der Kasse.
            reason??="Kein Platz für weitere Rückgabebelege. Erst Ware zurückgeben oder die Frist abwarten.";  // ↳ Stoppt vor Zahlung und Warenübergabe.
        if(F.Money<cost)reason??=$"Dir fehlen {Euro.Show(cost-F.Money)}.";  // ↳ Setzt reason nur dann auf $"Dir fehlen {Euro.Show(cost-F…, wenn der Wert fehlt, falls F.Money<cost
        return new(lines,cost,grams,volume,reason??""){InHall=held,Reservations=reservations};  // ↳ Hält bestätigte Vorbestellungen von gewöhnlichen Kassenbelegen getrennt.
    }  // ↳ Ende von QuoteItems
    public Result Checkout(SupplyOffer quote){  // ↳ Definiert Checkout mit Rückgabetyp Result
        if(Player.Jobs.Any(j=>ShelfJob(j.Tool)))return No("Erst die Ware einpacken oder den Regalweg beenden.");  // ↳ Meldet die Ablehnung „Erst die Ware einpacken oder den Regalweg beenden.“, falls Player.Jobs.Any(j=>ShelfJob(j.Tool))
        if(quote?.Lines==null||quote.InHall||quote.Lines.Any(l=>l==null))return No("Bitte an der Kasse bestätigen.");  // ↳ Meldet die Ablehnung „Bitte an der Kasse bestätigen.“, falls quote?.Lines==null||quote.InHall||quote…
        var rows=quote.Lines.Select(l=>new BasketLine(l.Key,l.Units));  // ↳ Initialisiert rows mit quote.Lines.Select(l=>new BasketLine(l.Key…
        var q=quote.Leg==CargoLeg.Direct?QuoteForSite(quote.Yard,rows,quote.Reserve):QuoteBasket(rows);  // ↳ Initialisiert q mit je nach quote.Leg==CargoLeg… entweder QuoteForSite… oder QuoteBasket(rows)
        return BookPurchase(q,quote);  // ↳ Liefert BookPurchase(q,quote)
    }  // ↳ Ende von Checkout
    Result BookPurchase(SupplyOffer q,SupplyOffer quote){  // ↳ Definiert BookPurchase mit Rückgabetyp Result
        if(q.Block!="")return No(q.Block);  // ↳ Ruft No mit q.Block auf, falls q.Block!=""
        if(!SameManifest(q,quote))return No("Bestellung hat sich geändert. Angebot erneut prüfen.");  // ↳ Meldet die Ablehnung „Bestellung hat sich geändert. Angebot erneut prüfen.“, falls !SameManifest(q,quote)
        var shop=Retail();  // ↳ Initialisiert shop mit Retail()
        Pay("Fachmarkt",q.Cost);  // ↳ Ruft Pay auf
        KeepPurchase(q.Lines);  // ↳ Ruft KeepPurchase mit q.Lines auf
        shop.Capital+=q.Cost;  // ↳ Ergänzt shop.Capital um q.Cost
        foreach(var l in q.Lines){  // ↳ Verarbeitet jedes l aus q.Lines
            if(!shop.Shelves.TryGetValue(l.Key,out var stock))shop.Shelves[l.Key]=stock=new();  // ↳ Setzt shop.Shelves[l.Key] auf stock=new(), falls !shop.Shelves.TryGetValue(l.Key,out var…
            stock.Sold+=l.Units;stock.Income+=l.Price;  // ↳ Ergänzt stock.Sold um l.Units
        }  // ↳ Ende von Schleife über q.Lines
        shop.Order=Manifest(q);shop.Order.Day=F.Day;  // ↳ Setzt shop.Order auf Manifest(q)
        KeepEstablished();shop.LastSlip=new(F.Day,[..q.Lines],q.Yard);  // ↳ Der neue Zettel ersetzt einen zurückgegebenen Einkauf, ein laufender Hof bleibt laufend (BP-136.09).
        KeepReceipt(shop,q.Lines);  // ↳ Ruft KeepReceipt auf
        // A project has its own bill of materials. A personal list counts outstanding packs,
        // even when a walk picked them in a different order or only one cartload fitted.
        if(q.Yard==0&&shop.List.Count>0){  // ↳ Führt den Zweig aus, wenn q.Yard==0&&shop.List.Count>0
            var bought=q.Lines.ToDictionary(l=>l.Key,l=>l.Units);  // ↳ Initialisiert bought mit q.Lines.ToDictionary(l=>l.Key,l=>l.Units)
            shop.List=shop.List.Select(l=>l with{Units=l.Units-bought.GetValueOrDefault(l.Key)})  // ↳ Setzt shop.List auf eine Liste aus shop.List.Select(l=>l with{Units=l…
                .Where(l=>l.Units>0).ToList();  // ↳ Ergänzt die Argumente von shop.List.Select(l=>l…
        }  // ↳ Ende von Bedingung q.Yard==0&&shop.List.Count>0
        Revision++;  // ↳ Erhöht Revision um eins
        return Yes($"Bezahlt · −{Euro.Show(q.Cost)} · {shop.Order.Total()} Stück warten am Fachmarkt.");  // ↳ Ruft Yes auf
    }  // ↳ Ende von BookPurchase
    internal static bool SupplyJob(string tool)=>tool is "collect_goods" or "receive_goods";  // ↳ SupplyJob liefert tool is "collect_goods" or "receive_goods"
    static (int Kg,int Litres) Dimensions(int limit)=>limit switch{  // ↳ Dimensions liefert den passenden Fall für limit
        BarrowLimit=>(BarrowKg,85),BasketLimit=>(14,24),_=>(7,10)  // ↳ Die Schubkarre trägt BarrowKg Kilogramm und 85 Liter.
    };  // ↳ Ende von Dimensions
    // Sequential packing preserves the order of the receipt. A delivered prefix and a contiguous
    // cargo range are sufficient even for mixed orders split over multiple trips.
    static SupplyLoad PackTrip(CollectOrder o,int start,int capacity){  // ↳ Definiert PackTrip mit Rückgabetyp SupplyLoad
        var (kg,litres)=Dimensions(capacity);  // ↳ Setzt var (kg,litres) auf Dimensions(capacity)
        int g=0,ml=0,count=0;  // ↳ Legt g, ml, count vom Typ int an
        foreach(var (l,_,units) in o.Slice(start,capacity)){  // ↳ Setzt PackTrip fort
            var p=RangeGoods[l.Key];  // ↳ Initialisiert p mit RangeGoods[l.Key]
            int n=Math.Min(units,Math.Min((kg*1000-g)/p.Grams,(litres*1000-ml)/p.Millilitres));  // ↳ Initialisiert n mit den kleineren Wert aus (units,Math.Min((kg*1000-g)/p.Grams,…
            g+=p.Grams*n;ml+=p.Millilitres*n;count+=n;  // ↳ Ergänzt g um p.Grams*n
            if(n!=units)break;  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls n!=units
        }  // ↳ Ende von PackTrip
        return new(start,count,g,ml);  // ↳ Liefert eine neue Instanz mit (start,count,g,ml)
    }  // ↳ Ende von PackTrip
    public HaulEstimate EstimateHaul(SupplyOffer? draft,bool staff){  // ↳ Definiert EstimateHaul mit Rückgabetyp HaulEstimate
        int limit=TransportLimit(staff);  // ↳ Initialisiert limit mit TransportLimit(staff)
        var (kg,litres)=Dimensions(limit);  // ↳ Setzt var (kg,litres) auf Dimensions(limit)
        var a=staff?Helper:Player;  // ↳ Initialisiert a mit je nach staff entweder Helper oder Player
        var o=draft==null?PendingPurchase:Manifest(draft);  // ↳ Initialisiert o mit je nach draft==null entweder PendingPurchase oder Manifest(draft)
        List<SupplyLoad> loads=[];  // ↳ Initialisiert loads mit []
        double distance=0,time=0;  // ↳ Legt distance, time vom Typ double an
        HaulEstimate Done(string reason)=>new([..loads],limit,kg,litres,distance,time*ClockRate,reason);  // ↳ Definiert die lokale Funktion Done
        if(o==null||o.Lines.Count==0)return Done("Kein Einkauf vorgemerkt.");  // ↳ Liefert Done("Kein Einkauf vorgemerkt."), falls o==null||o.Lines.Count==0
        if(draft!=null&&(!BasketValid(o.Lines.Select(l=>new BasketLine(l.Key,l.Units)).ToList(),returning:o.Leg==CargoLeg.Back)||  // ↳ Liefert Done("Ungültige Transportposition."), falls draft!=null&&(!BasketValid(o.Lines…
            o.Lines.Any(l=>(o.FromShop?ShelfPrice(l.Key,l.Units):0)!=l.Price)||FitsProject(o)!=""))return Done("Ungültige Transportposition.");  // ↳ Ruft o.Lines.Any auf
        if(o.Carrier>=0)return Done($"{S.People[o.Carrier].Name} ist bereits unterwegs.");  // ↳ Liefert Done($"{S.People[o.Carrier].Name} ist…, falls o.Carrier>=0
        var at=a.Next??a.At;  // ↳ Initialisiert at mit a.Next oder ersatzweise a.At
        var origin=PickupCell(o);var destination=DestinationOf(o).Door;  // ↳ Initialisiert origin mit PickupCell(o)
        var there=Map.Find(at,origin);  // ↳ Initialisiert there mit Map.Find(at,origin)
        var back=Map.Find(origin,destination);  // ↳ Initialisiert back mit Map.Find(origin,destination)
        var again=Map.Find(destination,origin);  // ↳ Initialisiert again mit Map.Find(destination,origin)
        if(there==null||back==null||again==null)return Done("Zugang zum Fachmarkt oder Lager freihalten.");  // ↳ Liefert Done("Zugang zum Fachmarkt oder Lager…, falls there==null||back==null||again==null
        void Walk(IEnumerable<Cell> cells){  // ↳ Definiert die lokale Funktion Walk
            foreach(var next in cells){distance+=Map.Distance(at,next);time+=Map.Cost(at,next);at=next;}  // ↳ Verarbeitet jedes next aus cells
        }  // ↳ Ende von Walk
        for(int start=o.Delivered;start<o.Total();){  // ↳ Wiederholt den Schritt, solange start<o.Total()
            var l=PackTrip(o,start,limit);  // ↳ Initialisiert l mit PackTrip(o,start,limit)
            if(l.Units==0)return Done("Ladehilfe mit größerer Tragkraft nötig.");  // ↳ Liefert Done("Ladehilfe mit größerer Tragkraft…, falls l.Units==0
            Walk(loads.Count==0?there:again);Walk(back);  // ↳ Ruft Walk auf
            time+=Handling(l.Units,true)+Handling(l.Units,false);  // ↳ Ergänzt time um Handling(l.Units,true)…
            loads.Add(l);start+=l.Units;  // ↳ Ergänzt l in loads
        }  // ↳ Ende von Zählschleife
        if(staff&&(!Shift||S.Trips>=4))return Done("Mira braucht eine gebuchte Schicht mit freiem Weg.");  // ↳ Liefert Done("Mira braucht eine gebuchte Schicht…, falls staff&&(!Shift||S.Trips>=4)
        if(a.Jobs.Count!=0||a.Next!=null||a.Dispatch!=null||Trip?.Actor==a.Id||!staff&&S.Payload!=null)  // ↳ Liefert Done($"{a.Name} muss zuerst die laufende…, falls a.Jobs.Count!=0||a.Next!=null||a…
            return Done($"{a.Name} muss zuerst die laufende Arbeit abschließen.");  // ↳ Liefert Done($"{a.Name} muss zuerst die laufende…
        return Done("");  // ↳ Liefert Done("")
    }  // ↳ Ende von EstimateHaul
    internal static double Handling(int units,bool pickup)=>(pickup?1.35:1.05)+units*.22;  // ↳ Handling liefert (pickup?1.35:1.05)+units*.22
    public const decimal CourierFee=3.50m;  // ↳ Initialisiert CourierFee mit 3.50m
    // One contracted trip. Mira joins at the pickup counter, carrying the same hand load
    // as a new player. There is no second delivery timer or instant inventory transfer.
    public int CourierUnits=>PendingPurchase is {FromShop:true,Carrier:-1} o&&!HelperPresent?  // ↳ CourierUnits liefert je nach PendingPurchase is… entweder PackTrip(o,o… oder 0
        PackTrip(o,o.Delivered,HandLimit).Units:0;  // ↳ Ruft PackTrip auf
    public Result QuoteCourier(CollectOrder expected,int delivered,CourierSlot slot,out int minutes){  // ↳ Die bezahlte Fahrt beginnt an der Ausgabe und hat keinen vorherigen Hofweg.
        minutes=0;  // ↳ Eine ungültige Fahrt erhält keine Zeitangabe.
        if(PendingPurchase is not {FromShop:true,Carrier:-1} o||o!=expected||o.Delivered!=delivered)  // ↳ Meldet die Ablehnung „Lieferstand hat sich geändert. Bitte nochmals prüfen.“, falls PendingPurchase is not {FromShop:true…
            return No("Lieferstand hat sich geändert. Bitte nochmals prüfen.");  // ↳ Meldet die Ablehnung „Lieferstand hat sich geändert. Bitte nochmals prüfen.“
        if(HelperPresent||Helper.Dispatch!=null||Trip?.Actor==1)return No("Mira ist bereits unterwegs oder für eine Schicht gebucht.");  // ↳ Meldet die Ablehnung „Mira ist bereits unterwegs oder für eine Schicht gebucht.“, falls HelperPresent||Helper.Dispatch!…
        if(F.Money<CourierFee||!Euro.Valid(F.Log.Cost+CourierFee))return No("Für diesen Weg sind 3,50 € nötig.");  // ↳ Meldet die Ablehnung „Für diesen Weg sind 3,50 € nötig.“, falls F.Money<CourierFee||!Euro.Valid(F.Log…
        if(!slot.Valid||slot.Day!=F.Day||slot.Start>0&&slot.Start<F.Minutes)return No("Wähle ein späteres Fenster oder die Sofortfahrt.");  // ↳ Kein rückwirkender Beginn oder automatisches Verschieben auf morgen.
        if(slot.Units>CourierUnits)return No("Prüfe die Menge und Miras Tragkraft.");  // ↳ Sowohl Stückzahl als auch Gewicht und Volumen begrenzen jede Teilmenge.
        var at=PickupCell(o);var path=Map.Find(at,DestinationOf(o).Door);  // ↳ Abholung am richtigen Ausgang und Übergabe am vereinbarten Lager.
        if(path==null)return No("Halte den Weg von der Ausgabe zum Ziel frei.");  // ↳ Ohne Weg weder Fahrerbindung noch Zahlung.
        double seconds=Handling(slot.Units,true)+Handling(slot.Units,false);  // ↳ Beide tatsächlichen Ladevorgänge berücksichtigen.
        foreach(var next in path){seconds+=Map.Cost(at,next);at=next;}  // ↳ Gleiche Straßen und Wegezeiten wie während der Fahrt.
        minutes=(int)Math.Ceiling(seconds*ClockRate);  // ↳ Volle Spielminuten als Schätzung nach heutigem Weg.
        if(slot.Start>0&&minutes>CourierSlot.Window)return No("Weg zu lang für das Fenster. Wähle die Sofortfahrt.");  // ↳ Keine planmäßig zu späte Lieferung anbieten.
        return Yes("Einzelfahrt möglich.");  // ↳ Die Vorschau löst keine Verladung aus.
    }  // ↳ Ende der Auftragsprüfung.
    public Result BookCourier(CollectOrder expected,int delivered)=>BookCourier(expected,delivered,new(F.Day,0,CourierUnits));  // ↳ Die bisherige Buchung bleibt die sofortige volle Handladung.
    public Result BookCourier(CollectOrder expected,int delivered,CourierSlot slot){  // ↳ Ein bezahlter Auftrag gilt nur für diese eine Ladung.
        var check=QuoteCourier(expected,delivered,slot,out _);if(!check.Ok)return check;  // ↳ Route, Verfügbarkeit, Preis und Tageszeit vor der Abbuchung erneut prüfen.
        var o=PendingPurchase!;o.Slot=slot.Start==0&&slot.Units==CourierUnits?null:slot;  // ↳ Das Standardformat auch bei ausdrücklicher Rückwahl bewahren.
        Pay("Zustellung",CourierFee);  // ↳ Ruft Pay auf
        o.Repeat=false;o.Courier=true;Helper.At=PickupCell(o);  // ↳ Setzt o.Repeat auf false
        StartLoad(Helper,o);Revision++;  // ↳ Ruft StartLoad auf
        return Yes($"Mira · {slot.Units} Stück · {slot.Label()} · {Euro.Show(CourierFee)} bezahlt.");  // ↳ Ruft Yes auf
    }  // ↳ Ende von BookCourier
    // A dock button can outlive a load or a change of carrier by a frame.
    // Bind it to this receipt and stage before touching either person's queue.
    public Result AssignPickup(CollectOrder expected,int delivered,bool staff,bool repeat){  // ↳ Definiert AssignPickup mit Rückgabetyp Result
        if(PendingPurchase is not {Carrier:-1,OnBoard:0} order||order!=expected||order.Delivered!=delivered)  // ↳ Meldet die Ablehnung „Die Abholung hat sich geändert. Prüfe die Warenausgabe.“, falls PendingPurchase is not {Carrier:-1…
            return No("Die Abholung hat sich geändert. Prüfe die Warenausgabe.");  // ↳ Meldet die Ablehnung „Die Abholung hat sich geändert. Prüfe die Warenausgabe.“
        return CollectGoods(staff,repeat);  // ↳ Liefert CollectGoods(staff,repeat)
    }  // ↳ Ende von AssignPickup
    public Result PausePickup(CollectOrder expected,int delivered,int carrier,int onBoard){  // ↳ Definiert PausePickup mit Rückgabetyp Result
        if(PendingPurchase is not {Courier:false} order||order!=expected||carrier is <0 or >1||  // ↳ Meldet die Ablehnung „Die Fahrt hat sich geändert. Prüfe die Warenausgabe.“, falls PendingPurchase is not {Courier:false}…
            order.Delivered!=delivered||order.Carrier!=carrier||order.OnBoard!=onBoard||onBoard>0&&!order.Repeat||  // ↳ Verknüpft die Teilausdrücke mit !=
            !ValidCollection(S.People[carrier],order))return No("Die Fahrt hat sich geändert. Prüfe die Warenausgabe.");  // ↳ Ergänzt die Bedingung PendingPurchase is not {Courier:false}…
        StopCollection(S.People[carrier]);  // ↳ Ruft StopCollection mit S.People[carrier] auf
        return Yes(onBoard>0?"Laufende Ladung wird noch entladen.":"Ware kann neu zugeteilt werden.");  // ↳ Ruft Yes auf
    }  // ↳ Ende von PausePickup
    public Result CollectGoods(bool staff=false,bool repeat=true){  // ↳ Definiert CollectGoods mit Rückgabetyp Result
        var route=EstimateHaul(null,staff);  // ↳ Initialisiert route mit EstimateHaul(null,staff)
        if(route.Block!="")return No(route.Block);  // ↳ Ruft No mit route.Block auf, falls route.Block!=""
        var o=PendingPurchase!;  // ↳ Initialisiert o mit PendingPurchase!
        o.Repeat=repeat;StartLoad(staff?Helper:Player,o);  // ↳ Setzt o.Repeat auf repeat
        Revision++;return Yes($"{(o.Leg==CargoLeg.Back?"Rückgabe":"Abholung")} · {route.Loads[0].Units} Stück auf dem ersten Weg.");  // ↳ Erhöht Revision um eins
    }  // ↳ Ende von CollectGoods
    Cell PickupCell(CollectOrder o)=>o.InHall?Hall.Dock:Pickup(o).Door;  // ↳ PickupCell liefert je nach o.InHall entweder Hall.Dock oder Pickup(o).Door
    TaskOrder GoodsTask(bool load,int units){  // ↳ Definiert GoodsTask mit Rückgabetyp TaskOrder
        var o=PendingPurchase!;  // ↳ Initialisiert o mit PendingPurchase!
        var site=load?Pickup(o):DestinationOf(o);  // ↳ Initialisiert site mit je nach load entweder Pickup(o) oder DestinationOf(o)
        return new(load?"collect_goods":"receive_goods",load?PickupCell(o):site.Door,site.Id,Units:units);  // ↳ Liefert eine neue Instanz mit (load?"collect_goods":"receive_goods"…
    }  // ↳ Ende von GoodsTask
    void StartLoad(Agent a,CollectOrder o){  // ↳ Definiert die Aktion StartLoad
        if(a==Helper&&!o.Courier)S.Trips++;  // ↳ Erhöht S.Trips um eins, falls a==Helper&&!o.Courier
        o.Carrier=a.Id;o.Capacity=o.Courier?HandLimit:TransportLimit(a==Helper);  // ↳ Setzt o.Carrier auf a.Id
        int n=o.Slot?.Units??PackTrip(o,o.Delivered,o.Capacity).Units;  // ↳ Initialisiert n mit PackTrip(o,o.Delivered,o.Capacity).Units
        a.Jobs.Add(GoodsTask(true,n));a.Jobs.Add(GoodsTask(false,n));  // ↳ Ergänzt GoodsTask(true,n) in a.Jobs
    }  // ↳ Ende von StartLoad
    bool StopCollection(Agent a){  // ↳ Definiert StopCollection mit Rückgabetyp bool
        if(PendingPurchase is not {} o||o.Carrier!=a.Id)return false;  // ↳ Liefert false, falls PendingPurchase is not {} o||o.Carrier!…
        if(o.Courier){Say("Die bezahlte Einzelfahrt wird noch abgeschlossen.");return true;}  // ↳ Führt den Zweig aus, wenn o.Courier
        o.Repeat=false;Revision++;  // ↳ Setzt o.Repeat auf false
        if(o.OnBoard>0){Say("Die laufende Fahrt endet am Ziel. Weitere Wege pausieren.");return true;}  // ↳ Führt den Zweig aus, wenn o.OnBoard>0
        if(a==Helper&&Shift)S.Trips--;  // ↳ Verringert S.Trips um eins, falls a==Helper&&Shift
        a.Jobs.Clear();a.Road.Clear();a.Work=0;o.Carrier=-1;o.Capacity=0;  // ↳ Leert a.Jobs
        Say("Transport pausiert. Die Restmenge bleibt am Abholort.");return true;  // ↳ Ruft Say auf
    }  // ↳ Ende von StopCollection
    Result Handover(Agent a,TaskOrder job){  // ↳ Definiert Handover mit Rückgabetyp Result
        var o=PendingPurchase;  // ↳ Initialisiert o mit PendingPurchase
        if(o==null||o.Carrier!=a.Id||a.At!=job.Goal||!ValidCollection(a,o))  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls o==null||o.Carrier!=a.Id||a.At!=job…
            throw new InvalidOperationException("Abholung und Auftrag passen nicht zusammen.");  // ↳ Lehnt die Eingabe mit InvalidOperationException ab
        bool back=o.Leg==CargoLeg.Back;  // ↳ Initialisiert back mit o.Leg==CargoLeg.Back
        if(job.Tool=="collect_goods"){  // ↳ Führt den Zweig aus, wenn job.Tool=="collect_goods"
            if(back)return LoadReturn(a,o,job);  // ↳ Liefert LoadReturn(a,o,job), falls back
            o.OnBoard=job.Units;PickUpParts(o);  // ↳ Setzt o.OnBoard auf job.Units
            return Yes($"{job.Units} Stück verladen · {JourneyName(o.Leg,o.Yard)}.");  // ↳ Ruft Yes auf
        }  // ↳ Ende von Bedingung job.Tool=="collect_goods"
        decimal refund=back?TakeBack(S.Retail!):0;  // ↳ Initialisiert refund mit je nach back entweder TakeBack(S… oder 0
        if(!back)foreach(var (line,before,count) in o.Slice(o.Delivered,o.OnBoard)){  // ↳ Führt den Zweig aus, wenn !back
            var id=line.Key;  // ↳ Initialisiert id mit line.Key
            // Apportion cents by cumulative quantity. The last part takes the exact remainder.
            StoreSupply(id,count,Euro.Round(line.Price*(before+count)/line.Units)-Euro.Round(line.Price*before/line.Units));  // ↳ Gemeinsamer Eingang ins Lager wie für die Mitbringsel der Orte (BP-012.08), Gläser tragen ihren Preisanteil.
            if(o.FromShop)S.Retail!.Shelves[id].Received+=count;  // ↳ Ergänzt S.Retail!.Shelves[id].Received um count, falls o.FromShop
            PutDownParts(o,id,count);  // ↳ Ruft PutDownParts auf
        }  // ↳ Ende von Handover
        o.Courier=false;o.Slot=null;o.Delivered+=o.OnBoard;o.OnBoard=0;o.Carrier=-1;o.Capacity=0;  // ↳ Setzt o.Courier auf false
        if(o.Delivered==o.Total()){  // ↳ Führt den Zweig aus, wenn o.Delivered==o.Total()
            S.Retail!.Order=null;  // ↳ Setzt S.Retail!.Order auf null
            return Yes(back?$"Rückgabe abgeschlossen · {job.Units} Stück abgegeben · +{Euro.Show(refund)}.":  // ↳ Ruft Yes auf
                $"Einkauf eingelagert · alle {o.Total()} Stück sind jetzt nutzbar.");  // ↳ Ergänzt die Argumente von Yes
        }  // ↳ Ende von Bedingung o.Delivered==o.Total()
        if(o.Repeat&&(a==Player||Shift&&S.Trips<4))StartLoad(a,o);else o.Repeat=false;  // ↳ Ruft StartLoad auf, falls o.Repeat&&(a==Player||Shift&&S.Trips<4)
        return Yes(back?$"{job.Units} Stück zurückgegeben · +{Euro.Show(refund)} · {o.Total()-o.Delivered} warten im Hauslager.":  // ↳ Ruft Yes auf
            $"{job.Units} Stück entladen · {o.Total()-o.Delivered} warten am Abholort.");  // ↳ Ergänzt die Argumente von Yes
    }  // ↳ Ende von Handover
    // Eingang gekaufter Stück ins Lager des Hofs, für den Fachmarkt und die Mitbringsel aus den Orten (BP-012.08) gleich.
    // paid ist der Preisanteil genau dieser Stück. Ihn tragen nur Gläser und Flaschen im Gebinderegal mit.
    void StoreSupply(string id,int count,decimal paid){  // ↳ Ein Eingang für jede Art des Sortiments.
        switch(RangeGoods[id].Kind){  // ↳ Wählt den Fall für RangeGoods[id].Kind
            case SupplyKind.Küche:  // ↳ Behandelt den Wert SupplyKind.Küche
                Packs.Bought[id]=Packs.Bought.GetValueOrDefault(id)+count;  // ↳ Setzt Packs.Bought[id] auf Packs.Bought.GetValueOrDefault(id)+count
                Packs.Paid+=paid;  // ↳ Preisanteil dieser Gläser für den Wert des Gebinderegals.
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            case SupplyKind.Saatgut when IsTradeVariety(id):ReceiveVariety(id,count);break;  // ↳ Sortensaat landet als eigene Linie in der Saatgutbank und im Saatlager der Kultur.
            case SupplyKind.Saatgut:F.Seeds[id]+=count;break;  // ↳ Behandelt den Wert SupplyKind.Saatgut
            case SupplyKind.Großpackungen:F.Seeds[SeedOf(id)]+=count*6;break;  // ↳ Behandelt den Wert SupplyKind.Großpackungen
            case SupplyKind.Werkzeuge:case SupplyKind.Bauteile:case SupplyKind.Obstbäume:case >=SupplyKind.Kräuter:break;  // ↳ Behandelt den Wert SupplyKind.Werkzeuge
            default:F.Items[id]+=count;break;  // ↳ Behandelt alle übrigen Werte
        }  // ↳ Ende von Fallunterscheidung für RangeGoods[id].Kind
    }  // ↳ Ende von StoreSupply
    bool ValidCollection(Agent a,CollectOrder o){  // ↳ Definiert ValidCollection mit Rückgabetyp bool
        if(o.Capacity is not (HandLimit or BasketLimit or BarrowLimit)||o.Capacity>TransportLimit(a==Helper)||  // ↳ Liefert false, falls o.Capacity is not (HandLimit or…
            a==Helper&&Shift&&S.Trips==0||a.Dispatch!=null||Trip?.Actor==a.Id||a==Player&&S.Payload!=null)return false;  // ↳ Verknüpft die Teilausdrücke mit &&
        int n=PackTrip(o,o.Delivered,o.Capacity).Units;  // ↳ Für alte Wege gilt weiterhin die volle verfügbare Ladung.
        if(o.Slot is {} slot){  // ↳ Nur Mira darf im bezahlten Auftrag eine kleinere Ladung oder ein Zeitfenster haben.
            if(!o.Courier||!slot.Valid||slot.Day<o.Day||slot.Day>F.Day||slot.Units>n||slot.Start==0&&slot.Units==n)return false;  // ↳ Die Wahl muss innerhalb des bezahlten Restbestands liegen.
            if(slot.Day==F.Day&&slot.Start>F.Minutes&&(o.OnBoard!=0||a.Work!=0||a.At!=PickupCell(o)||a.Next!=null||a.Road.Count!=0))return false;  // ↳ Vor dem Termin wartet die unverladene Fahrt an der Ausgabe.
            n=slot.Units;  // ↳ Die Prüfung beider Arbeitsaufträge bezieht sich auf die tatsächlich vereinbarte Menge.
        }  // ↳ Ende der Sonderprüfung.
        return n>0&&(o.OnBoard==0?a.Jobs.SequenceEqual([GoodsTask(true,n),GoodsTask(false,n)]):  // ↳ Liefert n>0&&(o.OnBoard==0?a.Jobs.SequenceEqual(…
            o.OnBoard==n&&a.Jobs.SequenceEqual([GoodsTask(false,n)]));  // ↳ Verknüpft die Teilausdrücke mit &&
    }  // ↳ Ende von ValidCollection
    internal bool ValidRetail(){  // ↳ Definiert ValidRetail mit Rückgabetyp bool
        var shop=S.Retail;  // ↳ Initialisiert shop mit S.Retail
        if(S.People.Any(a=>a.Jobs.Any(j=>SupplyJob(j.Tool))&&shop?.Order?.Carrier!=a.Id))return false;  // ↳ Liefert false, falls S.People.Any(a=>a.Jobs.Any(j=>SupplyJob…
        if(!ValidWorks()||!ValidCart()||!ValidNursery())return false;  // ↳ Liefert false, falls !ValidWorks()||!ValidCart(…
        if(shop==null)return true;  // ↳ Liefert true, falls shop==null
        if(!ValidShelfSale(shop))return false;  // ↳ Verwirft fremde Aktionstage und unpassende Regalumsätze vor der Kassenprüfung.
        if(!ValidHall(shop)||!ValidSupply(shop)||!ValidPreorders(shop)||!ValidReturns(shop))return false;  // ↳ Liefert false, falls !ValidHall(shop)||!ValidSupply(shop…
        if(shop.Since<1||shop.Since>F.Day||!BasketValid(shop.List,receipt:true)||!shop.Stars.All(RangeGoods.ContainsKey)||!Euro.Valid(shop.Capital)||shop.Installed<0)return false;  // ↳ Liefert false, falls shop.Since<1||shop.Since>F…
        Dictionary<string,int> waiting=[];  // ↳ Initialisiert waiting mit []
        if(shop.Order is {} o){  // ↳ Führt den Zweig aus, wenn shop.Order is {} o
            if(o.Day<shop.Since||o.Day>F.Day||o.Lines.Count==0||o.Lines.Count>RangeGoods.Count||  // ↳ Liefert false, falls o.Day<shop.Since||o.Day>F.Day||o.Lines…
               !BasketValid(o.Lines.Select(l=>new BasketLine(l.Key,l.Units)).ToList(),o.FromShop,returning:o.Leg==CargoLeg.Back)||  // ↳ Ergänzt die Bedingung o.Day<shop.Since||o.Day>F.Day||o.Lines…
               o.Lines.Any(l=>o.FromShop?!PriceAllowed(l.Key,l.Units,l.Price):l.Price!=0)||o.Delivered<0||o.Delivered>=o.Total()||  // ↳ Ruft o.Lines.Any auf
               o.Carrier is <-1 or >1||o.OnBoard<0||o.Carrier<0&&(o.OnBoard!=0||o.Capacity!=0||o.Repeat)||  // ↳ Ergänzt die Bedingung o.Day<shop.Since||o.Day>F.Day||o.Lines…
               o.Slot!=null&&!o.Courier||o.Courier&&(o.Carrier!=1||Shift||o.Repeat||o.Capacity!=HandLimit||!o.FromShop)||  // ↳ Verknüpft die Teilausdrücke mit &&
               o.InHall&&!o.FromShop||FitsProject(o)!=""||o.Carrier>=0&&!ValidCollection(S.People[o.Carrier],o))return false;  // ↳ Verknüpft die Teilausdrücke mit &&
            if(o.FromShop&&shop.LastSlip is {} paid&&(paid.Returned||paid.Day!=o.Day||paid.Yard!=o.Yard||  // ↳ Ein bezahlter Einkauf bleibt bis zur letzten Entladung der jüngste Kauf. Alte Stände dürfen ohne Beleg laden.
               !paid.Lines.SequenceEqual(o.Lines)))return false;  // ↳ Vergleicht auch nach der ersten Fahrt die vollständige Bestellung mit allen bezahlten Preisen.
            if(o.FromShop)foreach(var (l,_,count) in o.Slice(o.Delivered,o.Total()))waiting.Add(l.Key,count);  // ↳ Führt den Zweig aus, wenn o.FromShop
            if(waiting.Where(p=>Library.Packaging.ContainsKey(p.Key)).Sum(p=>p.Value)+Packs.Stored>Rack)return false;  // ↳ Liefert false, falls waiting.Where(p=>Library.Packaging…
        }  // ↳ Ende von Bedingung shop.Order is {} o
        decimal cash=RetailLedger.InitialCash,income=0;  // ↳ Legt cash, income vom Typ decimal an
        foreach(var (key,line) in shop.Shelves){  // ↳ Setzt ValidRetail fort
            if(!RangeGoods.TryGetValue(key,out var item)||line.Sold is <0 or >100_000_000||line.Village is <0 or >100_000_000||  // ↳ Liefert false, falls !RangeGoods.TryGetValue(key,out var item…
                line.Sold+line.Village==0||line.Village>0&&!VillageGoods(item.Kind)||  // ↳ Verknüpft die Teilausdrücke mit ==
                item.Kind==SupplyKind.Werkzeuge&&line.Sold>1||line.Restocked<0||line.Restocked>line.Sold+line.Village||  // ↳ Verknüpft die Teilausdrücke mit &&
                line.Sold+line.Village-line.Restocked>item.Shelf||  // ↳ Verknüpft die Teilausdrücke mit >
                line.Received<0||line.Received>line.Sold||line.Sold-line.Received!=waiting.GetValueOrDefault(key)||  // ↳ Verknüpft die Teilausdrücke mit <
                (line.Sold>0?line.Income<=0:line.Income!=0)||line.Income>100_000_000_000m||line.Income!=Euro.Round(line.Income)||  // ↳ Ergänzt die Bedingung !RangeGoods.TryGetValue(key,out var item…
                line.VillageIncome<0||line.VillageIncome!=Euro.Round(line.VillageIncome)||(line.Village>0)!=(line.VillageIncome>0)||  // ↳ Verknüpft die Teilausdrücke mit <
                line.Cost!=line.Restocked*SupplierUnitCost(key))return false;  // ↳ Verknüpft die Teilausdrücke mit !=
            // Takings lie between the list price and the largest quantity discount on the best offer day.
            decimal unit=ListPrice(key,1),least=unit*.90m*(100-MaxReduction)/100;  // ↳ Legt unit, least vom Typ decimal an
            if(line.Income>unit*line.Sold||line.Income<Euro.Round(least*line.Sold)-.01m*line.Sold||  // ↳ Liefert false, falls line.Income>unit*line.Sold||line…
               line.VillageIncome>unit*line.Village||line.VillageIncome<Euro.Round(least*line.Village)-.01m*line.Village)return false;  // ↳ Verknüpft die Teilausdrücke mit >
            income+=line.Income;cash+=line.Income+line.VillageIncome-line.Cost;waiting.Remove(key);  // ↳ Ergänzt income um line.Income
        }  // ↳ Ende von ValidRetail
        // Eine Erstattung mindert den Erlös des jeweiligen Regals (Returns.cs).
        decimal recorded=F.Log.Expense.GetValueOrDefault("Fachmarkt")-F.Log.Income.GetValueOrDefault(ReturnAccount)+  // ↳ Initialisiert recorded mit F.Log.Expense.GetValueOrDefault…
            F.Reports.Sum(r=>r.Log.Expense.GetValueOrDefault("Fachmarkt")-r.Log.Income.GetValueOrDefault(ReturnAccount));  // ↳ Ruft F.Reports.Sum mit r=>r.Log.Expense… auf
        if(F.Day-F.Reports.Count<=shop.Since?recorded!=income:recorded>income)return false;  // ↳ Liefert false, falls F.Day-F.Reports.Count<=shop…
        return waiting.Count==0&&cash==shop.Capital&&RangeGoods.Values.Where(p=>p.Kind==SupplyKind.Bauteile).All(p=>InStore(p.Key)>=0);  // ↳ Liefert waiting.Count==0&&cash==shop…
    }  // ↳ Ende von ValidRetail
}  // ↳ Ende von Valley
