using Bloom;  // ↳ Importiert Bloom
using static Bloom.Result;  // ↳ Importiert Bloom.Result
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public enum CartSize { Handkorb, Einkaufswagen, Transportwagen, Plattformwagen }  // ↳ Definiert die Aufzählung CartSize
public sealed record ShoppingCart(CartSize Size,List<BasketLine> Lines)  // ↳ Definiert den Datensatz ShoppingCart
{  // ↳ Beginn von ShoppingCart
    // A suggested drop-off, not a reservation. The till validates the destination again.
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)]  // ↳ Definiert die Eigenschaft Yard vom Typ int
    public int Yard {get;init;}  // ↳ Ergänzt die Deklaration von Yard
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)]  // ↳ Definiert die Eigenschaft NextOnly vom Typ bool
    public bool NextOnly {get;init;}  // ↳ Ergänzt die Deklaration von NextOnly
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]  // ↳ Definiert die Eigenschaft Limit vom Typ decimal?
    public decimal? Limit {get;init;}  // ↳ Ergänzt die Deklaration von Limit
}  // ↳ Ende von ShoppingCart
public sealed record PurchaseSlip(int Day,ReceiptLine[] Lines,int Yard)  // ↳ Definiert den Datensatz PurchaseSlip
{  // ↳ Beginn von PurchaseSlip
    // Ein Teil des Einkaufs ging zurück. Auf dem Beleg bleiben die ursprünglichen Mengen nachvollziehbar.
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)]  // ↳ Definiert die Eigenschaft Returned vom Typ bool
    public bool Returned {get;init;}  // ↳ Ergänzt die Deklaration von Returned
}  // ↳ Ende von PurchaseSlip
public readonly record struct CartLoad(int Grams,int Millilitres,int MaxKg,int MaxLitres)  // ↳ Definiert den Datensatz CartLoad
{  // ↳ Beginn von CartLoad
    public bool Fits=>Grams<=MaxKg*1000&&Millilitres<=MaxLitres*1000;  // ↳ Fits liefert Grams<=MaxKg*1000&&Millilitres<…
}  // ↳ Ende von CartLoad

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    public ShoppingCart? Cart=>S.Retail?.Cart;  // ↳ Cart liefert S.Retail?.Cart
    public int InCart(string key)=>Cart?.Lines.Find(l=>l.Key==key)?.Units??0;  // ↳ InCart liefert Cart?.Lines.Find(l… oder ersatzweise 0
    public static CartLoad LoadOf(CartSize size,IEnumerable<BasketLine> lines){  // ↳ Definiert LoadOf mit Rückgabetyp CartLoad
        var (kg,litres)=size switch{  // ↳ Setzt var (kg,litres) auf den passenden Fall für size
            CartSize.Handkorb=>(8,15),CartSize.Einkaufswagen=>(45,90),  // ↳ Für CartSize.Handkorb gilt (8,15)
            CartSize.Transportwagen=>(90,130),CartSize.Plattformwagen=>(180,300),_=>(0,0)  // ↳ Für CartSize.Transportwagen gilt (90,130)
        };  // ↳ Ende von LoadOf
        int g=0,ml=0;  // ↳ Legt g, ml vom Typ int an
        foreach(var line in lines){  // ↳ Verarbeitet jedes line aus lines
            var p=RangeGoods[line.Key];  // ↳ Initialisiert p mit RangeGoods[line.Key]
            g+=p.Grams*line.Units;ml+=p.Millilitres*line.Units;  // ↳ Ergänzt g um p.Grams*line.Units
        }  // ↳ Ende von Schleife über lines
        return new(g,ml,kg,litres);  // ↳ Liefert eine neue Instanz mit (g,ml,kg,litres)
    }  // ↳ Ende von LoadOf
    bool FreeToShop=>Player.Jobs.Count==0&&Player.Next==null&&Player.Dispatch==null&&Trip?.Actor!=0&&S.Payload==null;  // ↳ FreeToShop liefert Player.Jobs.Count==0&&Player.Next=…
    public Result TakeCart(CartSize? size){  // ↳ Definiert TakeCart mit Rückgabetyp Result
        if(!FreeToShop||Player.At!=Hall.Service)return No("Gehe zuerst zur Wagenstation am Eingang.");  // ↳ Meldet die Ablehnung „Gehe zuerst zur Wagenstation am Eingang.“, falls !FreeToShop||Player.At!=Hall.Service
        if(size==null){  // ↳ Führt den Zweig aus, wenn size==null
            if(Cart?.Lines.Count>0)return No("Zuerst bezahlen oder Ware zurückstellen.");  // ↳ Meldet die Ablehnung „Zuerst bezahlen oder Ware zurückstellen.“, falls Cart?.Lines.Count>0
            if(Cart==null)return No("Kein Wagen ausgeliehen.");  // ↳ Meldet die Ablehnung „Kein Wagen ausgeliehen.“, falls Cart==null
            Retail().Cart=null;Revision++;return Yes("Wagen zurückgegeben.");  // ↳ Setzt Retail().Cart auf null
        }  // ↳ Ende von Bedingung size==null
        if(!Enum.IsDefined(size.Value))return No("Wähle eine Wagenart.");  // ↳ Meldet die Ablehnung „Wähle eine Wagenart.“, falls !Enum.IsDefined(size.Value)
        var lines=Cart?.Lines??[];  // ↳ Initialisiert lines mit Cart?.Lines oder ersatzweise []
        if(!LoadOf(size.Value,lines).Fits)return No("Die Ladung passt nicht in diesen Wagen.");  // ↳ Meldet die Ablehnung „Die Ladung passt nicht in diesen Wagen.“, falls !LoadOf(size.Value,lines).Fits
        Retail().Cart=new(size.Value,lines){Yard=Cart?.Yard??0,NextOnly=Cart?.NextOnly??false,Limit=Cart?.Limit};Revision++;  // ↳ Setzt Retail().Cart auf eine neue Instanz mit (size.Value,lines)
        return Yes($"{size} bereit · wähle Ware am Regal.");  // ↳ Ruft Yes auf
    }  // ↳ Ende von TakeCart
    public Result SetCartLimit(decimal? amount){  // ↳ Definiert SetCartLimit mit Rückgabetyp Result
        if(!FreeToShop||Cart==null)return No("Schließe den Weg ab und wähle einen Wagen.");  // ↳ Meldet die Ablehnung „Schließe den Weg ab und wähle einen Wagen.“, falls !FreeToShop||Cart==null
        if(amount is {} max&&!Euro.Valid(max))return No("Bitte einen gültigen Betrag in Euro und Cent wählen.");  // ↳ Meldet die Ablehnung „Bitte einen gültigen Betrag in Euro und Cent wählen.“, falls amount is {} max&&!Euro.Valid(max)
        Retail().Cart=Cart with{Limit=amount};Revision++;  // ↳ Setzt Retail().Cart auf eine Kopie von Cart mit angepassten Werten
        return Yes(amount==null?"Wagenlimit aufgehoben.":"Wagenlimit · "+Euro.Show(amount.Value));  // ↳ Ruft Yes auf
    }  // ↳ Ende von SetCartLimit
    internal static bool ShelfJob(string action)=>action is "take_pack" or "give_back";  // ↳ ShelfJob liefert action is "take_pack" or "give_back"
    internal bool ValidShelfJob(TaskOrder j)=>  // ↳ ValidShelfJob liefert Cart!=null&&Player.Dispatch==null&&Trip?…
        Cart!=null&&Player.Dispatch==null&&Trip?.Actor!=0&&S.Payload==null&&j.K!=null&&  // ↳ Verknüpft die Teilausdrücke mit &&
        RangeGoods.TryGetValue(j.K,out var item)&&j.Units>0&&j.Units<=item.Shelf&&ShelfJob(j.Tool)&&  // ↳ Ruft RangeGoods.TryGetValue auf
        j==new TaskOrder(j.Tool,Hall.Bay(j.K).Access,Market.Id,j.K,Units:j.Units)&&  // ↳ Verknüpft die Teilausdrücke mit ==
        (j.Tool!="give_back"||j.Units<=InCart(j.K));  // ↳ Ergänzt die Deklaration von ValidShelfJob

    // The shelf changes only on arrival. Recheck even when an offer was valid at click time.
    string ChangeCart(string key,int units,bool back,out List<BasketLine> after){  // ↳ Definiert ChangeCart mit Rückgabetyp string
        after=[];  // ↳ Setzt after auf []
        if(Cart==null)return "Hole zuerst einen Korb oder Wagen am Eingang.";  // ↳ Liefert "Hole zuerst einen Korb oder Wagen am…, falls Cart==null
        if(!RangeGoods.TryGetValue(key,out var product)||units<1||units>product.Shelf)return "Artikel oder Menge prüfen.";  // ↳ Liefert "Artikel oder Menge prüfen.", falls !RangeGoods.TryGetValue(key,out var…
        if(!back&&SeasonBlock(key) is {Length:>0} off)return off;  // ↳ Liefert off, falls !back&&SeasonBlock(key) is {Length:>0}…
        if(!back&&OnShelf(key)<units)return $"Nur noch {OnShelf(key)} im Regal. {RestockNote(key)}".TrimEnd();  // ↳ Liefert $"Nur noch {OnShelf(key)} im Regal.…, falls !back&&OnShelf(key)<units
        int n=InCart(key)+(back?-units:units);  // ↳ Initialisiert n mit InCart(key)+(back?-units:units)
        if(n<0)return "Die Menge liegt nicht im Wagen.";  // ↳ Liefert "Die Menge liegt nicht im Wagen.", falls n<0
        after=[..Cart.Lines];  // ↳ Setzt after auf [..Cart.Lines]
        int i=after.FindIndex(l=>l.Key==key);  // ↳ Initialisiert i mit after.FindIndex(l=>l.Key==key)
        if(n==0)after.RemoveAt(i);  // ↳ Ruft after.RemoveAt mit i auf, falls n==0
        else if(i<0)after.Add(new(key,n));  // ↳ Sonst gilt die Bedingung i<0
        else after[i]=new(key,n);  // ↳ Führt den Alternativzweig aus
        if(n>product.Shelf||!LoadOf(Cart.Size,after).Fits)return "Weniger nehmen oder einen größeren Wagen holen.";  // ↳ Liefert "Weniger nehmen oder einen größeren Wagen…, falls n>product.Shelf||!LoadOf(Cart.Size,after…
        return "";  // ↳ Liefert ""
    }  // ↳ Ende von ChangeCart
    public string ShelfBlock(string key,int units,bool back=false){  // ↳ Definiert ShelfBlock mit Rückgabetyp string
        if(!FreeToShop)return "Erst den aktuellen Weg abschließen.";  // ↳ Liefert "Erst den aktuellen Weg abschließen.", falls !FreeToShop
        if(!Hall.Indoors(Player.At))return "Gehe zuerst in den Fachmarkt.";  // ↳ Liefert "Gehe zuerst in den Fachmarkt.", falls !Hall.Indoors(Player.At)
        return ChangeCart(key,units,back,out _);  // ↳ Liefert ChangeCart(key,units,back,out _)
    }  // ↳ Ende von ShelfBlock
    public Result FetchItem(string key,int units,bool back=false){  // ↳ Definiert FetchItem mit Rückgabetyp Result
        string why=ShelfBlock(key,units,back);  // ↳ Initialisiert why mit ShelfBlock(key,units,back)
        if(why!="")return No(why);  // ↳ Ruft No mit why auf, falls why!=""
        var target=Hall.Bay(key).Access;  // ↳ Initialisiert target mit Hall.Bay(key).Access
        if(Map.Find(Player.At,target)==null)return No("Regal nicht erreichbar.");  // ↳ Meldet die Ablehnung „Regal nicht erreichbar.“, falls Map.Find(Player.At,target)==null
        Player.Jobs.Add(new(back?"give_back":"take_pack",target,Market.Id,key,Units:units));Revision++;  // ↳ Ergänzt new(back?"give_back":"take_pack"… in Player.Jobs
        return Yes($"Zum Regal · {units} × {RangeGoods[key].Name} {(back?"zurückstellen":"einpacken")}.");  // ↳ Ruft Yes auf
    }  // ↳ Ende von FetchItem
    Result AtShelf(TaskOrder job){  // ↳ Definiert AtShelf mit Rückgabetyp Result
        if(!ValidShelfJob(job)||Player.At!=job.Goal)return No("Wagen und Regal prüfen.");  // ↳ Meldet die Ablehnung „Wagen und Regal prüfen.“, falls !ValidShelfJob(job)||Player.At!=job.Goal
        bool back=job.Tool=="give_back";  // ↳ Initialisiert back mit job.Tool=="give_back"
        string why=ChangeCart(job.K,job.Units,back,out var lines);  // ↳ Initialisiert why mit ChangeCart(job.K,job.Units,back,out var…
        if(why!="")return No(why);  // ↳ Ruft No mit why auf, falls why!=""
        Retail().Cart=Cart! with{Lines=lines};  // ↳ Setzt Retail().Cart auf eine Kopie von Cart! mit angepassten Werten
        return Yes($"{job.Units} × {RangeGoods[job.K].Name} {(back?"zurückgestellt":"im Wagen")} · "+  // ↳ Ruft Yes auf
            (InSeason(job.K)?$"{OnShelf(job.K)} im Regal.":"außerhalb der Saison nicht mehr im Regal."));  // ↳ Ergänzt die Argumente von Yes
    }  // ↳ Ende von AtShelf
    public SupplyOffer TillQuote(int yard=0)=>AtCounter(Cart?.Lines??[],yard);  // ↳ TillQuote liefert AtCounter(Cart?.Lines??[],yard)
    SupplyOffer AtCounter(List<BasketLine> items,int yard){  // ↳ Definiert AtCounter mit Rückgabetyp SupplyOffer
        var q=QuoteItems(items,true);  // ↳ Initialisiert q mit QuoteItems(items,true)
        if(q.Block==""&&Cart?.Limit is {} max&&q.Cost>max)  // ↳ Setzt q auf eine Kopie von q mit angepassten Werten, falls q.Block==""&&Cart?.Limit is {} max&&q…
            q=q with{Block=$"Wagenlimit {Euro.Show(max)}. Ware zurückstellen oder Limit ändern."};  // ↳ Setzt q auf eine Kopie von q mit angepassten Werten
        if(yard!=0){  // ↳ Führt den Zweig aus, wenn yard!=0
            q=q with{Leg=CargoLeg.Direct,Yard=yard};  // ↳ Setzt q auf eine Kopie von q mit angepassten Werten
            if(q.Block=="")q=q with{Block=FitsProject(Manifest(q))};  // ↳ Setzt q auf eine Kopie von q mit angepassten Werten, falls q.Block==""
        }  // ↳ Ende von Bedingung yard!=0
        return q;  // ↳ Liefert q
    }  // ↳ Ende von AtCounter
    public Result PayAtTill(SupplyOffer quote){  // ↳ Definiert PayAtTill mit Rückgabetyp Result
        if(!FreeToShop||Player.At!=Hall.Checkout)return No("Gehe zuerst zur Kasse.");  // ↳ Meldet die Ablehnung „Gehe zuerst zur Kasse.“, falls !FreeToShop||Player.At!=Hall.Checkout
        if(quote is not {InHall:true})return No("Warenkorb erneut prüfen.");  // ↳ Meldet die Ablehnung „Warenkorb erneut prüfen.“, falls quote is not {InHall:true}
        var result=BookPurchase(TillQuote(quote.Yard),quote);  // ↳ Initialisiert result mit BookPurchase(TillQuote(quote.Yard),quote)
        if(result.Ok){Retail().Cart=null;LeaveLine(0);}  // ↳ Führt den Zweig aus, wenn result.Ok
        return result;  // ↳ Liefert result
    }  // ↳ Ende von PayAtTill
    bool ValidCart(){  // ↳ Definiert ValidCart mit Rückgabetyp bool
        if(S.Retail?.LastSlip is {} r){  // ↳ Führt den Zweig aus, wenn S.Retail?.LastSlip is {} r
            if(r.Day<S.Retail.Since||r.Day>F.Day||r.Yard<0||r.Lines is not {Length:>0}||  // ↳ Liefert false, falls r.Day<S.Retail.Since||r.Day>F.Day||r…
                !BasketValid(r.Lines.Select(l=>new BasketLine(l.Key,l.Units)).ToList(),true)||  // ↳ Ergänzt die Bedingung r.Day<S.Retail.Since||r.Day>F.Day||r…
                r.Lines.Any(l=>!PriceAllowed(l.Key,l.Units,l.Price)||!r.Returned&&S.Retail.Shelves.GetValueOrDefault(l.Key)?.Covers(l.Units,l.Price)!=true))  // ↳ Vor der ersten Rückgabe muss auch der Händler den bezahlten Betrag ausweisen.
                return false;  // ↳ Liefert false
        }  // ↳ Ende von Bedingung S.Retail?.LastSlip is {} r
        return Cart==null||(Cart.Limit==null||Euro.Valid(Cart.Limit.Value))&&Cart.Yard>=0&&Cart.Yard<F.Next&&(!Cart.NextOnly||Cart.Yard!=0)&&Enum.IsDefined(Cart.Size)&&Cart.Lines!=null&&BasketValid(Cart.Lines)&&  // ↳ Liefert Cart==null||(Cart.Limit==null||Euro.Valid…
            Cart.Lines.All(l=>OnShelf(l.Key)>=0)&&LoadOf(Cart.Size,Cart.Lines).Fits;  // ↳ Ruft Cart.Lines.All mit l=>OnShelf(l.Key)>=0 auf
    }  // ↳ Ende von ValidCart
}  // ↳ Ende von Valley
