using System.Runtime.InteropServices.JavaScript;
using System.Runtime.Versioning;
using System.Text.Json;
using Bloom;
using Tal;
[assembly:SupportedOSPlatform("browser")]

public static partial class Preview
{
    static Valley v=null!;
    static bool Moving=>v.Busy||v.Player.Next!=null;
    static readonly JsonSerializerOptions Options=new(){PropertyNamingPolicy=JsonNamingPolicy.CamelCase};
    static string Json<T>(T value)=>JsonSerializer.Serialize(value,Options);
    static int[] Pt(Cell c)=>[c.X,c.Z];
    static Cell Bed=>new(0,0);
    public static void Main(){}
    static void Begin(){
        v=Enumerable.Range(1,100).Select(i=>Valley.Create((uint)i)).First(a=>a.Hall.Turn==0);
        var walk=v.Order("walk",v.Hall.Service);
        if(!walk.Ok)throw new InvalidOperationException(walk.Message);
        for(int i=0;i<2000&&Moving;i++)v.Advance(.1);
        if(v.Player.At!=v.Hall.Service)throw new InvalidOperationException("Wagenstation nicht erreicht.");
    }
    [JSExport] public static string Load(){
        try{
            Begin();
            var goods=v.Hall.Bays.Select(b=>{
                var g=Valley.RangeGoods[b.Product];
                return new {g.Key,g.Name,kind=g.Kind.ToString(),g.Grams,g.Millilitres,g.Use,g.Shelf,b.Run,x=b.Shelf.X,z=b.Shelf.Z,
                  price=v.ShelfPrice(g.Key,1),tub=Valley.Potted(g.Key)||g.Kind==SupplyKind.Obstbäume};
            });
            return Json(new {goods,home=Pt(v.Home.Door),well=Pt(v.Well.Door),v.S.Seed,v.S.Village,
                carts=Enum.GetValues<CartSize>().Select(c=>new {name=c.ToString(),load=Valley.LoadOf(c,[])})});
        }catch(Exception e){return Json(new{error=e.ToString()});}
    }
    [JSExport] public static string Tick(double elapsed){
        if(Moving&&double.IsFinite(elapsed))v.Advance(Math.Clamp(elapsed,0,.4));
        var a=v.Player;var job=a.Jobs.FirstOrDefault();
        var action=a.Action;
        return Json(new {a.X,a.Z,a.Metres,action,busy=Moving,n=a.Jobs.Count,task=job?.Tool,item=job?.K,
            progress=job==null?0:Math.Clamp(a.Work/Math.Max(.01,Valley.Length(job)),0,1),
            goal=job==null?null:Pt(job.Goal),next=a.Next is {} next?Pt(next):null,
            t=(int)v.F.Minutes,rev=v.Revision,load=v.PendingPurchase?.OnBoard??0});
    }
    [JSExport] public static string State(){
        var cart=v.Cart;var checkout=v.TillQuote();var order=v.PendingPurchase;
        var list=v.ShoppingTarget(0);
        var plan=!Moving&&list.Count!=0&&cart!=null?v.PlanShopping(split:true):null;
        var haul=!Moving&&(order!=null||cart?.Lines.Count>0)?v.EstimateHaul(order!=null?null:checkout,false):null;
        var bed=v.F.Tiles.FirstOrDefault();
        return Json(new{
            v.F.Money,v.F.Day,v.F.Weather,v.Message,at=Pt(v.Player.At),service=v.Player.At==v.Hall.Service,
            till=v.Player.At==v.Hall.Checkout,inside=v.Hall.Indoors(v.Player.At),cart=cart==null?-1:(int)cart.Size,
            size=cart==null?default:Valley.LoadOf(cart.Size,cart.Lines),checkout,
            stock=v.Hall.Bays.Select(b=>new[]{v.OnShelf(b.Product),v.InCart(b.Product),v.InStore(b.Product)}),
            list,plan=plan==null?null:new{plan.Block,plan.Metres,plan.Minutes,plan.Receipt.Cost,plan.Picks,plan.Gaps,path=plan.Path.Select(Pt)},
            haul,fee=Valley.CourierFee,slip=v.S.Retail?.LastSlip?.Lines,
            order=order==null?null:new{order.Lines,order.Delivered,order.OnBoard,order.Carrier,order.Courier,total=order.Total()},
            bed=bed==null?null:new{bed.Crop,bed.Feed,moisture=v.Game.Moisture(bed),bed.Ready,bed.Density},
            road=v.Player.Road.Select(Pt),
        });
    }
    [JSExport] public static string Info(string key,int units){
        var p=Valley.RangeGoods[key];units=Math.Clamp(units,1,p.Shelf);
        var demand=p.Kind==SupplyKind.Saatgut?v.PlanSeed(key,0,1):null;
        return Json(new{cost=v.ShelfPrice(key,units),why=v.ShelfBlock(key,units),back=v.ShelfBlock(key,units,true),
            demand,canPay=v.F.Money>=v.ShelfPrice(key,units)});
    }
    [JSExport] public static string Do(string op,string key,int n,int z){
        Result Run(){
            if(op=="reset"){Begin();return Result.Yes("Ein neuer Besuch beginnt an der Wagenstation.");}
            if(op=="stop"){v.Cancel();return Result.Yes(v.Message);}
            if(Moving)return Result.No("Erst die aktuelle Arbeit beenden oder anhalten.");
            var h=v.Hall;
            switch(op){
                case "walk":return v.Order("walk",new(n,z));
                case "station":return v.Order("walk",h.Service);
                case "cart":return v.TakeCart((CartSize)n);
                case "back":case "take":return v.FetchItem(key,n,op=="back");
                case "till":return v.Order("walk",h.Checkout);
                case "pay":return v.PayAtTill(v.TillQuote());
                case "list":{
                    var lines=v.ShoppingTarget(0).ToList();
                    int i=lines.FindIndex(l=>l.Key==key);
                    if(n==0){if(i>=0)lines.RemoveAt(i);}
                    else if(i<0)lines.Add(new(key,n));else lines[i]=new(key,n);
                    return v.SaveBasket(lines);
                }
                case "route":return v.StartShopping(v.PlanShopping(split:true));
                case "pickup":return v.CollectGoods();
                case "ship":return v.PendingPurchase is {} order?v.BookCourier(order,order.Delivered):Result.No("Keine offene Bestellung.");
                case "hoe":case "feed":case "water":return v.Order(op,Bed);
                case "sow":return v.Order(op,Bed,key,n);
                case "home":return v.Order("walk",v.Home.Door);
                default:return Result.No("Unbekannte Aktion.");
            }
        }
        try{return Json(Run());}catch(Exception e)when(e is ArgumentException or KeyNotFoundException or InvalidOperationException){return Json(Result.No("Artikel, Ziel und Menge prüfen."));}
    }
    [JSExport] public static string Save()=>Convert.ToBase64String(ValleyStore.Encode(v));
    [JSExport] public static bool Resume(string encoded){
        if(encoded.Length>2000000)return false;
        try{
            var copy=ValleyStore.Decode(Convert.FromBase64String(encoded));
            if(copy.S.Seed!=v.S.Seed||copy.Hall.Turn!=0)return false;
            v=copy;return true;
        }catch(Exception e)when(e is InvalidDataException or FormatException or ArgumentException or JsonException){return false;}
    }
}
