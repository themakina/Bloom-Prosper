using System.Runtime.InteropServices.JavaScript;  // ↳ Importiert System.Runtime.InteropServices.JavaScript
using System.Runtime.Versioning;  // ↳ Importiert System.Runtime.Versioning
using System.Text.Json;  // ↳ Importiert System.Text.Json
using Bloom;  // ↳ Importiert Bloom
using Tal;  // ↳ Importiert Tal
[assembly:SupportedOSPlatform("browser")]  // ↳ Kennzeichnet die Deklaration mit SupportedOSPlatform("browser")

public static partial class Preview  // ↳ Definiert die Klasse Preview
{  // ↳ Beginn von Preview
    static Valley v=null!;  // ↳ Initialisiert v mit null!
    static bool Moving=>v.Busy||v.Player.Next!=null;  // ↳ Moving liefert v.Busy||v.Player.Next!=null
    static readonly JsonSerializerOptions Options=new(){PropertyNamingPolicy=JsonNamingPolicy.CamelCase};  // ↳ Initialisiert Options mit eine neue Instanz mit ()
    static string Json<T>(T value)=>JsonSerializer.Serialize(value,Options);  // ↳ Json liefert JsonSerializer.Serialize(value,Options)
    static int[] Pt(Cell c)=>[c.X,c.Z];  // ↳ Pt liefert [c.X,c.Z]
    static Cell Bed=>new(0,0);  // ↳ Bed liefert eine neue Instanz mit (0,0)
    public static void Main(){}  // ↳ Definiert die Aktion Main
    static void Begin(){  // ↳ Definiert die Aktion Begin
        v=Enumerable.Range(1,100).Select(i=>Valley.Create((uint)i)).First(a=>a.Hall.Turn==0);  // ↳ Setzt v auf Enumerable.Range(1,100).Select(i=>Valley…
        var walk=v.Order("walk",v.Hall.Service);  // ↳ Initialisiert walk mit v.Order("walk",v.Hall.Service)
        if(!walk.Ok)throw new InvalidOperationException(walk.Message);  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls !walk.Ok
        for(int i=0;i<2000&&Moving;i++)v.Advance(.1);  // ↳ Wiederholt den Schritt, solange i<2000&&Moving
        if(v.Player.At!=v.Hall.Service)throw new InvalidOperationException("Wagenstation nicht erreicht.");  // ↳ Bricht mit new InvalidOperationException… ab, falls v.Player.At!=v.Hall.Service
    }  // ↳ Ende von Begin
    [JSExport] public static string Load(){  // ↳ Definiert Load mit Rückgabetyp string
        try{  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
            Begin();  // ↳ Ruft Begin auf
            var goods=v.Hall.Bays.Select(b=>{  // ↳ Initialisiert goods mit v.Hall.Bays.Select(b=>{ var g=Valley…
                var g=Valley.RangeGoods[b.Product];  // ↳ Initialisiert g mit Valley.RangeGoods[b.Product]
                return new {g.Key,g.Name,kind=g.Kind.ToString(),g.Grams,g.Millilitres,g.Use,g.Shelf,b.Run,x=b.Shelf.X,z=b.Shelf.Z,  // ↳ Liefert new {g.Key,g.Name,kind=g.Kind.ToString(),g…
                  price=v.ShelfPrice(g.Key,1),tub=Valley.Potted(g.Key)||g.Kind==SupplyKind.Obstbäume};  // ↳ Vervollständigt den Rückgabewert von Load
            });  // ↳ Ende von anonyme Funktion
            return Json(new {goods,home=Pt(v.Home.Door),well=Pt(v.Well.Door),v.S.Seed,v.S.Village,  // ↳ Liefert Json(new {goods,home=Pt(v.Home.Door),well…
                carts=Enum.GetValues<CartSize>().Select(c=>new {name=c.ToString(),load=Valley.LoadOf(c,[])})});  // ↳ Ergänzt die Argumente von Json
        }catch(Exception e){return Json(new{error=e.ToString()});}  // ↳ Ende von geschützter Abschnitt
    }  // ↳ Ende von Load
    [JSExport] public static string Tick(double elapsed){  // ↳ Definiert Tick mit Rückgabetyp string
        if(Moving&&double.IsFinite(elapsed))v.Advance(Math.Clamp(elapsed,0,.4));  // ↳ Rückt die Simulation um Math.Clamp(elapsed,0,.4) vor, falls Moving&&double.IsFinite(elapsed)
        var a=v.Player;var job=a.Jobs.FirstOrDefault();  // ↳ Initialisiert a mit v.Player
        var action=a.Action;  // ↳ Initialisiert action mit a.Action
        return Json(new {a.X,a.Z,a.Metres,action,busy=Moving,n=a.Jobs.Count,task=job?.Tool,item=job?.K,  // ↳ Liefert Json(new {a.X,a.Z,a.Metres,action,busy…
            progress=job==null?0:Math.Clamp(a.Work/Math.Max(.01,Valley.Length(job)),0,1),  // ↳ Ergänzt die Argumente von Json
            goal=job==null?null:Pt(job.Goal),next=a.Next is {} next?Pt(next):null,  // ↳ Ergänzt die Argumente von Json
            t=(int)v.F.Minutes,rev=v.Revision,load=v.PendingPurchase?.OnBoard??0});  // ↳ Ergänzt die Argumente von Json
    }  // ↳ Ende von Tick
    [JSExport] public static string State(){  // ↳ Definiert State mit Rückgabetyp string
        var cart=v.Cart;var checkout=v.TillQuote();var order=v.PendingPurchase;  // ↳ Initialisiert cart mit v.Cart
        var list=v.ShoppingTarget(0);  // ↳ Initialisiert list mit v.ShoppingTarget(0)
        var plan=!Moving&&list.Count!=0&&cart!=null?v.PlanShopping(split:true):null;  // ↳ Initialisiert plan mit je nach !Moving&&list.Count!… entweder v.PlanShopping… oder null
        var haul=!Moving&&(order!=null||cart?.Lines.Count>0)?v.EstimateHaul(order!=null?null:checkout,false):null;  // ↳ Initialisiert haul mit je nach !Moving&&(order!… entweder v.EstimateHaul… oder null
        var bed=v.F.Tiles.FirstOrDefault();  // ↳ Initialisiert bed mit den ersten Treffer oder den Standardwert aus v.F.Tiles
        return Json(new{  // ↳ Liefert Json(new{ v.F.Money,v.F.Day,v.F.Weather,v…
            v.F.Money,v.F.Day,v.F.Weather,v.Message,at=Pt(v.Player.At),service=v.Player.At==v.Hall.Service,  // ↳ Ergänzt die Argumente von Json
            till=v.Player.At==v.Hall.Checkout,inside=v.Hall.Indoors(v.Player.At),cart=cart==null?-1:(int)cart.Size,  // ↳ Ergänzt die Argumente von Json
            size=cart==null?default:Valley.LoadOf(cart.Size,cart.Lines),checkout,  // ↳ Ergänzt die Argumente von Json
            stock=v.Hall.Bays.Select(b=>new[]{v.OnShelf(b.Product),v.InCart(b.Product),v.InStore(b.Product)}),  // ↳ Ergänzt die Argumente von Json
            list,plan=plan==null?null:new{plan.Block,plan.Metres,plan.Minutes,plan.Receipt.Cost,plan.Picks,plan.Gaps,path=plan.Path.Select(Pt)},  // ↳ Ergänzt die Argumente von Json
            haul,fee=Valley.CourierFee,slip=v.S.Retail?.LastSlip?.Lines,  // ↳ Ergänzt die Argumente von Json
            order=order==null?null:new{order.Lines,order.Delivered,order.OnBoard,order.Carrier,order.Courier,total=order.Total()},  // ↳ Ergänzt die Argumente von Json
            bed=bed==null?null:new{bed.Crop,bed.Feed,moisture=v.Game.Moisture(bed),bed.Ready,bed.Density},  // ↳ Ergänzt die Argumente von Json
            road=v.Player.Road.Select(Pt),  // ↳ Ergänzt die Argumente von Json
        });  // ↳ Ende von State
    }  // ↳ Ende von State
    [JSExport] public static string Info(string key,int units){  // ↳ Definiert Info mit Rückgabetyp string
        var p=Valley.RangeGoods[key];units=Math.Clamp(units,1,p.Shelf);  // ↳ Initialisiert p mit Valley.RangeGoods[key]
        var demand=p.Kind==SupplyKind.Saatgut?v.PlanSeed(key,0,1):null;  // ↳ Initialisiert demand mit je nach p.Kind==SupplyKind… entweder v.PlanSeed(key,0… oder null
        return Json(new{cost=v.ShelfPrice(key,units),why=v.ShelfBlock(key,units),back=v.ShelfBlock(key,units,true),  // ↳ Liefert Json(new{cost=v.ShelfPrice(key,units),why…
            demand,canPay=v.F.Money>=v.ShelfPrice(key,units)});  // ↳ Ergänzt die Argumente von Json
    }  // ↳ Ende von Info
    [JSExport] public static string Do(string op,string key,int n,int z){  // ↳ Definiert Do mit Rückgabetyp string
        Result Run(){  // ↳ Definiert die lokale Funktion Run
            if(op=="reset"){Begin();return Result.Yes("Ein neuer Besuch beginnt an der Wagenstation.");}  // ↳ Führt den Zweig aus, wenn op=="reset"
            if(op=="stop"){v.Cancel();return Result.Yes(v.Message);}  // ↳ Führt den Zweig aus, wenn op=="stop"
            if(Moving)return Result.No("Erst die aktuelle Arbeit beenden oder anhalten.");  // ↳ Liefert Result.No("Erst die aktuelle Arbeit…, falls Moving
            var h=v.Hall;  // ↳ Initialisiert h mit v.Hall
            switch(op){  // ↳ Wählt den Fall für op
                case "walk":return v.Order("walk",new(n,z));  // ↳ Behandelt den Wert "walk"
                case "station":return v.Order("walk",h.Service);  // ↳ Behandelt den Wert "station"
                case "cart":return v.TakeCart((CartSize)n);  // ↳ Behandelt den Wert "cart"
                case "back":case "take":return v.FetchItem(key,n,op=="back");  // ↳ Behandelt den Wert "back"
                case "till":return v.Order("walk",h.Checkout);  // ↳ Behandelt den Wert "till"
                case "pay":return v.PayAtTill(v.TillQuote());  // ↳ Behandelt den Wert "pay"
                case "list":{  // ↳ Behandelt den Wert "list"
                    var lines=v.ShoppingTarget(0).ToList();  // ↳ Initialisiert lines mit eine Liste aus v.ShoppingTarget(0)
                    int i=lines.FindIndex(l=>l.Key==key);  // ↳ Initialisiert i mit lines.FindIndex(l=>l.Key==key)
                    if(n==0){if(i>=0)lines.RemoveAt(i);}  // ↳ Führt den Zweig aus, wenn n==0
                    else if(i<0)lines.Add(new(key,n));else lines[i]=new(key,n);  // ↳ Sonst gilt die Bedingung i<0
                    return v.SaveBasket(lines);  // ↳ Liefert v.SaveBasket(lines)
                }  // ↳ Ende von Fallunterscheidung für op
                case "route":return v.StartShopping(v.PlanShopping(split:true));  // ↳ Behandelt den Wert "route"
                case "pickup":return v.CollectGoods();  // ↳ Behandelt den Wert "pickup"
                case "ship":return v.PendingPurchase is {} order?v.BookCourier(order,order.Delivered):Result.No("Keine offene Bestellung.");  // ↳ Behandelt den Wert "ship"
                case "hoe":case "feed":case "water":return v.Order(op,Bed);  // ↳ Behandelt den Wert "hoe"
                case "sow":return v.Order(op,Bed,key,n);  // ↳ Behandelt den Wert "sow"
                case "home":return v.Order("walk",v.Home.Door);  // ↳ Behandelt den Wert "home"
                default:return Result.No("Unbekannte Aktion.");  // ↳ Behandelt alle übrigen Werte
            }  // ↳ Ende von Fallunterscheidung für op
        }  // ↳ Ende von Run
        try{return Json(Run());}catch(Exception e)when(e is ArgumentException or KeyNotFoundException or InvalidOperationException){return Json(Result.No("Artikel, Ziel und Menge prüfen."));}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
    }  // ↳ Ende von Do
    [JSExport] public static string Save()=>Convert.ToBase64String(ValleyStore.Encode(v));  // ↳ Save liefert Convert.ToBase64String(ValleyStore.Encode…
    [JSExport] public static bool Resume(string encoded){  // ↳ Definiert Resume mit Rückgabetyp bool
        if(encoded.Length>2000000)return false;  // ↳ Liefert false, falls encoded.Length>2000000
        try{  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
            var copy=ValleyStore.Decode(Convert.FromBase64String(encoded));  // ↳ Initialisiert copy mit ValleyStore.Decode(Convert…
            if(copy.S.Seed!=v.S.Seed||copy.Hall.Turn!=0)return false;  // ↳ Liefert false, falls copy.S.Seed!=v.S.Seed||copy.Hall.Turn!=0
            v=copy;return true;  // ↳ Setzt v auf copy
        }catch(Exception e)when(e is InvalidDataException or FormatException or ArgumentException or JsonException){return false;}  // ↳ Ende von geschützter Abschnitt
    }  // ↳ Ende von Resume
}  // ↳ Ende von Preview
