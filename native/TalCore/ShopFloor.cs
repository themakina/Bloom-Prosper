using Bloom;
using static Bloom.Result;
namespace Tal;

public enum CartSize { Handkorb, Einkaufswagen, Transportwagen, Plattformwagen }
public sealed record ShoppingCart(CartSize Size,List<BasketLine> Lines)
{
    // A suggested drop-off, not a reservation. The till validates the destination again.
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)]
    public int Yard {get;init;}
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)]
    public bool NextOnly {get;init;}
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public decimal? Limit {get;init;}
}
public sealed record PurchaseSlip(int Day,ReceiptLine[] Lines,int Yard)
{
    // Part of this purchase went back to the garden centre (Returns.cs). The slip keeps what was bought.
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)]
    public bool Returned {get;init;}
}
public readonly record struct CartLoad(int Grams,int Millilitres,int MaxKg,int MaxLitres)
{
    public bool Fits=>Grams<=MaxKg*1000&&Millilitres<=MaxLitres*1000;
}

public sealed partial class Valley
{
    public ShoppingCart? Cart=>S.Retail?.Cart;
    public int InCart(string key)=>Cart?.Lines.Find(l=>l.Key==key)?.Units??0;
    public static CartLoad LoadOf(CartSize size,IEnumerable<BasketLine> lines){
        var (kg,litres)=size switch{
            CartSize.Handkorb=>(8,15),CartSize.Einkaufswagen=>(45,90),
            CartSize.Transportwagen=>(90,130),CartSize.Plattformwagen=>(180,300),_=>(0,0)
        };
        int g=0,ml=0;
        foreach(var line in lines){
            var p=RangeGoods[line.Key];
            g+=p.Grams*line.Units;ml+=p.Millilitres*line.Units;
        }
        return new(g,ml,kg,litres);
    }
    bool FreeToShop=>Player.Jobs.Count==0&&Player.Next==null&&Player.Dispatch==null&&Trip?.Actor!=0&&S.Payload==null;
    public Result TakeCart(CartSize? size){
        if(!FreeToShop||Player.At!=Hall.Service)return No("Gehe zuerst zur Wagenstation am Eingang.");
        if(size==null){
            if(Cart?.Lines.Count>0)return No("Zuerst bezahlen oder Ware zurückstellen.");
            if(Cart==null)return No("Kein Wagen ausgeliehen.");
            Retail().Cart=null;Revision++;return Yes("Wagen zurückgegeben.");
        }
        if(!Enum.IsDefined(size.Value))return No("Wähle eine Wagenart.");
        var lines=Cart?.Lines??[];
        if(!LoadOf(size.Value,lines).Fits)return No("Die Ladung passt nicht in diesen Wagen.");
        Retail().Cart=new(size.Value,lines){Yard=Cart?.Yard??0,NextOnly=Cart?.NextOnly??false,Limit=Cart?.Limit};Revision++;
        return Yes($"{size} bereit · wähle Ware am Regal.");
    }
    public Result SetCartLimit(decimal? amount){
        if(!FreeToShop||Cart==null)return No("Schließe den Weg ab und wähle einen Wagen.");
        if(amount is {} max&&!Euro.Valid(max))return No("Bitte einen gültigen Betrag in Euro und Cent wählen.");
        Retail().Cart=Cart with{Limit=amount};Revision++;
        return Yes(amount==null?"Wagenlimit aufgehoben.":"Wagenlimit · "+Euro.Show(amount.Value));
    }
    internal static bool ShelfJob(string action)=>action is "take_pack" or "give_back";
    internal bool ValidShelfJob(TaskOrder j)=>
        Cart!=null&&Player.Dispatch==null&&Trip?.Actor!=0&&S.Payload==null&&j.K!=null&&
        RangeGoods.TryGetValue(j.K,out var item)&&j.Units>0&&j.Units<=item.Shelf&&ShelfJob(j.Tool)&&
        j==new TaskOrder(j.Tool,Hall.Bay(j.K).Access,Market.Id,j.K,Units:j.Units)&&
        (j.Tool!="give_back"||j.Units<=InCart(j.K));

    // The shelf changes only on arrival. Recheck even when an offer was valid at click time.
    string ChangeCart(string key,int units,bool back,out List<BasketLine> after){
        after=[];
        if(Cart==null)return "Hole zuerst einen Korb oder Wagen am Eingang.";
        if(!RangeGoods.TryGetValue(key,out var product)||units<1||units>product.Shelf)return "Artikel oder Menge prüfen.";
        if(!back&&SeasonBlock(key) is {Length:>0} off)return off;
        if(!back&&OnShelf(key)<units)return $"Nur noch {OnShelf(key)} im Regal. {RestockNote(key)}".TrimEnd();
        int n=InCart(key)+(back?-units:units);
        if(n<0)return "Die Menge liegt nicht im Wagen.";
        after=[..Cart.Lines];
        int i=after.FindIndex(l=>l.Key==key);
        if(n==0)after.RemoveAt(i);
        else if(i<0)after.Add(new(key,n));
        else after[i]=new(key,n);
        if(n>product.Shelf||!LoadOf(Cart.Size,after).Fits)return "Weniger nehmen oder einen größeren Wagen holen.";
        return "";
    }
    public string ShelfBlock(string key,int units,bool back=false){
        if(!FreeToShop)return "Erst den aktuellen Weg abschließen.";
        if(!Hall.Indoors(Player.At))return "Gehe zuerst in den Fachmarkt.";
        return ChangeCart(key,units,back,out _);
    }
    public Result FetchItem(string key,int units,bool back=false){
        string why=ShelfBlock(key,units,back);
        if(why!="")return No(why);
        var target=Hall.Bay(key).Access;
        if(Map.Find(Player.At,target)==null)return No("Regal nicht erreichbar.");
        Player.Jobs.Add(new(back?"give_back":"take_pack",target,Market.Id,key,Units:units));Revision++;
        return Yes($"Zum Regal · {units} × {RangeGoods[key].Name} {(back?"zurückstellen":"einpacken")}.");
    }
    Result AtShelf(TaskOrder job){
        if(!ValidShelfJob(job)||Player.At!=job.Goal)return No("Wagen und Regal prüfen.");
        bool back=job.Tool=="give_back";
        string why=ChangeCart(job.K,job.Units,back,out var lines);
        if(why!="")return No(why);
        Retail().Cart=Cart! with{Lines=lines};
        return Yes($"{job.Units} × {RangeGoods[job.K].Name} {(back?"zurückgestellt":"im Wagen")} · "+
            (InSeason(job.K)?$"{OnShelf(job.K)} im Regal.":"außerhalb der Saison nicht mehr im Regal."));
    }
    public SupplyOffer TillQuote(int yard=0)=>AtCounter(Cart?.Lines??[],yard);
    SupplyOffer AtCounter(List<BasketLine> items,int yard){
        var q=QuoteItems(items,true);
        if(q.Block==""&&Cart?.Limit is {} max&&q.Cost>max)
            q=q with{Block=$"Wagenlimit {Euro.Show(max)}. Ware zurückstellen oder Limit ändern."};
        if(yard!=0){
            q=q with{Leg=CargoLeg.Direct,Yard=yard};
            if(q.Block=="")q=q with{Block=FitsProject(Manifest(q))};
        }
        return q;
    }
    public Result PayAtTill(SupplyOffer quote){
        if(!FreeToShop||Player.At!=Hall.Checkout)return No("Gehe zuerst zur Kasse.");
        if(quote is not {InHall:true})return No("Warenkorb erneut prüfen.");
        var result=BookPurchase(TillQuote(quote.Yard),quote);
        if(result.Ok){Retail().Cart=null;LeaveLine(0);}
        return result;
    }
    bool ValidCart(){
        if(S.Retail?.LastSlip is {} r){
            if(r.Day<S.Retail.Since||r.Day>F.Day||r.Yard<0||r.Lines is not {Length:>0}||
                !BasketValid(r.Lines.Select(l=>new BasketLine(l.Key,l.Units)).ToList(),true)||
                r.Lines.Any(l=>!PriceAllowed(l.Key,l.Units,l.Price)||!r.Returned&&S.Retail.Shelves.GetValueOrDefault(l.Key)?.Sold>=l.Units!=true))
                return false;
        }
        return Cart==null||(Cart.Limit==null||Euro.Valid(Cart.Limit.Value))&&Cart.Yard>=0&&Cart.Yard<F.Next&&(!Cart.NextOnly||Cart.Yard!=0)&&Enum.IsDefined(Cart.Size)&&Cart.Lines!=null&&BasketValid(Cart.Lines)&&
            Cart.Lines.All(l=>OnShelf(l.Key)>=0)&&LoadOf(Cart.Size,Cart.Lines).Fits;
    }
}