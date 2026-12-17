using Godot;
using Bloom;
namespace Tal;

public partial class Hud
{
    int hallTab,rackCount=1,cartPage,cartTarget;
    string useItem="";
    string rackKey="pea",compareRack="";
    bool singleJourney;
    // BP-065.23 · The return desk at the dispatch counter: what goes back and how much of it.
    bool returnDesk;
    int returnPage;
    readonly Dictionary<string,int> returnPick=[];
    (int Rev,Cell At,Cell? Next,bool Busy,string Picks,SupplyOffer? Offer,HaulEstimate? Path)? returnDraft;
    Valley? walkSession;
    static readonly string[] hallSteps=["Wagen","Regal","Kasse","Ausgabe","Route"];
    bool Walking=>V.Player.Next!=null||V.Player.Jobs.Count>0;
    void BeginVisit(){
        if(walkSession==V)return;
        walkSession=V;cartPage=cartTarget=0;rackCount=1;rackKey="pea";compareRack="";
        editLimit=null;singleJourney=false;splitTour=false;tourPhase=V.Cart?.NextOnly??false;
        cartTarget=V.Cart?.Yard??0;routeCache=null;markStop=null;
        guideTour=false;useItem="";
        returnDesk=false;returnPage=0;returnPick.Clear();returnDraft=null;
    }
    void EnterHall(string key="",int yard=0){
        BeginVisit();
        App.Open("hall");
        if(yard!=0)cartTarget=yard;
        if(key!=""){ShowBay(key);return;}
        if(V.PendingPurchase!=null){SelectHall(3);return;}
        if(ShoppingNow||V.Cart!=null&&V.ShoppingTarget(cartTarget,tourPhase).Count!=0){ShowTour();return;}
        if(V.Cart!=null){SelectHall(V.Player.At==V.Hall.Checkout?2:1);return;}
        SelectHall(0);
        if(!Walking&&V.Player.At!=V.Hall.Service)WalkShop(V.Hall.Service);
    }
    void WalkShop(Cell goal){
        if(!App.Act(V.Order("walk",goal)))return;
        View.Track(V.Player);View.Distance=10;View.Pitch=1.03f;View.Yaw=-V.Hall.Turn*Mathf.Pi*.5f;
    }
    void SelectHall(int tab){
        editLimit=null;hallTab=tab;cartPage=0;markStop=null;
        if(tab==4){ShowTour();return;}
        var point=tab switch{0=>V.Hall.Service,1=>V.Hall.Bay(rackKey).Access,2=>V.Hall.Checkout,_=>V.Hall.Dock};
        View.ShelfView(point);
        View.Centre.Mark(V.Hall,point,tab==1?Valley.RangeGoods[rackKey].Name:hallSteps[tab]);
    }
    void ShowBay(string key){
        rackKey=key;
        var needed=V.ShoppingTarget(cartTarget,tourPhase).FirstOrDefault(l=>l.Key==key)?.Units;
        rackCount=Math.Clamp((needed??1)-V.InCart(key),1,Valley.RangeGoods[key].Shelf);
        SelectHall(1);
    }
    internal void MarketObject(Cell c,bool inspect=false){
        BeginVisit();
        var h=V.Hall;var q=h.Local(c);
        if(App.Panel!="hall"){App.Open("hall");hallTab=0;}
        if(h.Bay(c) is {} bay)ShowBay(bay.Product);
        else if(c==h.Carts||c==h.Service)SelectHall(0);
        else if(c==h.Counter||c==h.Checkout||c==h.World(45,5))SelectHall(2);
        else if(q is {X:>=42 and <=44,Z:>=8 and <=10})SelectHall(3);
        else if(q.X==43&&q.Z is 1 or 2){
            SelectHall(0);
            if(!inspect&&!Walking)WalkShop(h.Indoors(V.Player.At)?h.World(41,1):h.Service);
        }else if(!V.Map.Free(c)){
            App.Tell("Hier stehen Wände oder Lagerregale. Den Gang vor dem Regal auswählen.");return;
        }else if(inspect)View.ShelfView(c);
        else if(!Walking)WalkShop(c);
        else App.Tell("Noch unterwegs. Bei Bedarf den Weg im Arbeitsplan stoppen.");
    }
    void HallPanel(){
        BeginVisit();
        if(cartTarget!=0&&V.By(cartTarget)?.Kind!="yard"){cartTarget=0;tourPhase=false;}
        var cart=V.Cart;
        bool atHall=V.Hall.Indoors(V.Player.At);
        Side("Fachmarkt   /   "+S.Village,hallTab switch{0=>"Willkommen",1=>"Am Regal",2=>"Einkauf",4=>"Einkaufsroute",_=>"Warenausgabe"},577);
        int x=Left;
        for(int i=0;i<hallSteps.Length;i++){
            int tab=i,width=i==3?77:i==0?66:62;
            TabButton(x,220,width,35,hallSteps[i],()=>SelectHall(tab),tab==hallTab,size:15,control:"Gang "+tab,
                advice:i==4?"Liste, Weg und Gewicht prüfen. Auf Wunsch mehrere Regale in einem Gang besuchen.":null);
            x+=width+4;
        }
        if(editLimit!=null&&cart!=null&&!Walking){CartLimitPanel();return;}
        if(hallTab==0){
            bool withList=V.ShoppingTarget(cartTarget,tourPhase).Count>0;
            var best=withList?V.SuggestedCart(cartTarget,tourPhase):null;
            T(withList?best==null?"Liste auf mehrere Wagen aufteilen":"Für die Liste reicht ein "+best:"Kostenlos ausleihen   ·   nur im Markt",Left,279,Span,17,Green);
            int y=305;
            foreach(var size in Enum.GetValues<CartSize>()){
                var q=Valley.LoadOf(size,cart?.Lines??[]);
                ChoiceButton(Left,y,Span,41,$"{size}    ·    {q.MaxKg} kg   /   {q.MaxLitres} l",()=>{
                    if(!App.Act(V.TakeCart(size)))return;
                    if(withList&&guideTour)ShowTour();else ShowBay(rackKey);
                },cart?.Size==size,V.Player.At==V.Hall.Service&&!Walking&&q.Fits,size:17,control:"Wagen "+size,
                    advice:Walking?"Warte, bis die Person am Ziel ist.":V.Player.At!=V.Hall.Service?"Gehe zuerst zur Wagenstation.":!q.Fits?"Gewicht oder Volumen zu groß. Stelle Ware zurück oder wähle einen größeren Wagen.":"Kostenlose Leihe im Markt. Keine Änderung der Tragkraft am Hof.");
                y+=49;
            }
            if(V.Player.At!=V.Hall.Service||Walking)
                Button(Left,508,Span,42,Walking?"Zur laufenden Arbeit":"Zur Wagenstation gehen",()=>{
                    if(Walking)View.Track(V.Player);else WalkShop(V.Hall.Service);
                },true,control:"Zur Wagenstation");
            else if(cart!=null)
                Button(Left,508,Span,42,"Leeren Wagen zurückgeben",()=>App.Act(V.TakeCart(null)),false,cart.Lines.Count==0,advice:"Stelle alle Waren zurück oder bezahle an der Kasse.");
            else T("Wähle jetzt einen Korb oder Wagen.",Left,527,Span,17,Ink);
            Hint(Walking?(App.Paused?"Pausiert. Oben mit 1× weitergehen.":"Die Türen öffnen auf dem Weg automatisch. Erst an der Station einen Wagen nehmen."):
                "Regal anklicken, einpacken und an der Kasse bezahlen. Dein Wagen bleibt beim Verlassen im Markt.",Left,574,Span,Fade,16,19);
        }else if(hallTab==1)RackPanel(atHall);
        else if(hallTab==2)TillPanel();
        else if(hallTab==4)TourPanel();
        else DockPanel();
        Button(Left,644,169,35,"Katalog & Suche",()=>{OpenStore();product=rackKey;storeQty=shoppingList.Find(l=>l.Key==product)?.Units??1;},size:15,control:"Regalsuche");
        Button(Left+177,644,170,35,Walking?"Person folgen":"Haus ansehen",()=>{
            if(Walking)View.Track(V.Player);else{App.Open("");App.GoHome();}
        },size:16);
    }
    void RackPanel(bool atHall){
        var product=Valley.RangeGoods[rackKey];var slot=V.Hall.Bay(rackKey);
        int stock=V.OnDisplay(rackKey);
        Icon(ProductIcon(product),Left+24,296,44);
        T(product.Name,Left+57,282,Span-58,21,Ink,false,true);
        T($"Gang {slot.Run+1:00}   ·   {product.Kind}   ·   {stock} vorrätig",Left+57,310,Span-58,16,Green);
        Hint(product.Use,Left,338,Span,Fade,15,17);
        RangeField("hall.count","Stück",Left,378,Span,rackCount,1,product.Shelf,n=>rackCount=n);
        T($"{Metric(product.Grams*rackCount/1000d)} kg   ·   {Metric(product.Millilitres*rackCount/1000d)} l   ·   {Euro.Show(V.ShelfPrice(rackKey,rackCount))}",Left,437,Span,19,Green);
        string why=V.ShelfBlock(rackKey,rackCount);
        if(!atHall||V.Cart==null){
            Button(Left,461,Span,40,V.Cart==null?"Wagen am Eingang holen":"Zum Markt gehen",()=>{
                SelectHall(0);if(!Walking&&V.Player.At!=V.Hall.Service)WalkShop(V.Hall.Service);
            },
                blocked:(!Walking)?null:"Die Figur ist beschäftigt. Prüfe den Arbeitsplan.",primary:true);
        }else{
            Button(Left,461,168,40,"Einpacken",()=>Fetch(false),true,why=="",control:"Einpacken",advice:why!=""?why:"Reserviert die Menge erst am Regal. Bezahlt wird an der Kasse.");
            Button(Left+177,461,170,40,"Zurückstellen",()=>Fetch(true),false,V.ShelfBlock(rackKey,rackCount,true)=="",size:16,control:"Rückgabe",advice:V.ShelfBlock(rackKey,rackCount,true) is {Length:>0} block?block:"Gibt die Menge am Regal wieder zum Verkauf frei.");
        }
        Hint(RackStatus(),Left,522,Span,why!=""?Rust:Fade,15,17);
        if(compareRack!=""&&compareRack!=rackKey){
            var other=Valley.RangeGoods[compareRack];
            T($"Vergleich   {other.Name}   ·   {Euro.Show(V.ShelfPrice(compareRack,1))} / Stk."+(V.Off(compareRack)>0?"   ·   "+V.OfferTag(compareRack):""),Left,569,Span,16,Ink);
        }else T(RackPrice(),Left,569,Span,16,Ink);
        string? need=V.ShoppingTarget(cartTarget,tourPhase).FirstOrDefault(l=>V.InCart(l.Key)<l.Units)?.Key;
        SwitchButton(Left,590,129,39,compareRack==rackKey?"Lösen":"Vergleichen",()=>compareRack=compareRack==rackKey?"":rackKey,compareRack==rackKey,size:15);
        Button(Left+136,590,211,39,need==null?"Wagen & Kasse":"Liste   ›   "+Valley.RangeGoods[need].Name,()=>{
            if(need==null)SelectHall(2);else ShowBay(need);
        },size:16,control:"Liste weiter");
        void Fetch(bool back){
            if(App.Act(V.FetchItem(rackKey,rackCount,back)))View.Track(V.Player);
        }
    }
    // The price line of the rack. On offer days it names the end of the offer and the list price.
    internal string RackPrice()=>V.Off(rackKey)>0?
        $"{V.OfferNote(rackKey)}   ·   {Euro.Show(V.ShelfPrice(rackKey,1))} statt {Euro.Show(V.ListPrice(rackKey,1))}":
        $"Einzelpreis   {Euro.Show(V.ShelfPrice(rackKey,1))}    ·    {V.InCart(rackKey)} im Wagen";
    // The line below the rack buttons: the reason for a block, a villager on the way or the next delivery.
    internal string RackStatus(){
        string why=V.ShelfBlock(rackKey,rackCount);
        if(why!="")return why;
        // Someone from the village is heading for this rack. With little stock the first one there gets the pack.
        if(V.ShopperFor(rackKey) is {} rival)return $"{rival.Name} ist auf dem Weg zu diesem Regal. Wer zuerst dort ist, bekommt die Packung.";
        // A rack that lacks packs says when the supplier fills it again.
        string restock=V.RestockNote(rackKey);
        return restock!=""?$"Im Wagen {V.InCart(rackKey)} · am Hof {V.InStore(rackKey)}. {restock}":
            $"Im Wagen {V.InCart(rackKey)} · am Hof {V.InStore(rackKey)} · Zahlung erst an der Kasse.";
    }
    // The line at the single till in words. Empty while the farm neither waits nor keeps anyone waiting.
    internal string TillLineNote(){
        var line=V.TillLine;int place=V.TillPlace(0);
        if(place>0)return $"Platz {place+1} in der Schlange · {S.People[line[place-1]].Name} ist vor dir. Du rückst automatisch auf.";
        if(place==0&&line.Count>1)return $"{S.People[line[1]].Name} wartet hinter dir und geht nach einer Weile ohne Einkauf.";
        if(place<0&&line.Count==1)return $"{S.People[line[0]].Name} bezahlt gerade. Mit Ware stellst du dich hinten an.";
        if(place<0&&line.Count>1)return $"{line.Count} Kunden stehen an der Kasse an. Mit Ware stellst du dich hinten an.";
        return "";
    }
    void TillPanel(){
        var cart=V.Cart;
        var q=V.TillQuote(cartTarget);
        T(cart!=null?$"{cart.Size}   ·   {q.Lines.Sum(l=>l.Units)} Stück":"Dein Wagen ist leer",Left,279,Span,20,Ink,false,true);
        if(V.Cart is {} c){
            var load=Valley.LoadOf(c.Size,c.Lines);
            T($"{Metric(q.Grams/1000d)} / {load.MaxKg} kg    ·    {Metric(q.Millilitres/1000d)} / {load.MaxLitres} l",Left,306,Span,16,Green);
        }
        LinesPanel(q.Lines,325);
        var sites=S.Sites.Where(b=>b.Kind=="yard").ToList();
        if(sites.Count>0)Choice("hall.target",Left,455,Span,["Zum Hauslager",..sites.Select(b=>b.Spec.Name+" "+b.Id)],
            1+sites.FindIndex(b=>b.Id==cartTarget),i=>{cartTarget=i==0?0:sites[i-1].Id;tourPhase=false;},"Nur passende Materialien direkt zur Baustelle liefern.");
        else T("Ziel    ·    Hauslager",Left,472,Span,16,Fade);
        T($"{Euro.Show(q.Cost)}    ·    Rest {Euro.Show(F.Money-q.Cost)}",Left,517,cart==null?Span:232,16,Ink);
        if(cart!=null)SwitchButton(Left+237,499,110,33,cart.Limit is {} cap?Euro.Show(cap):"Limit",ChooseLimit,cart.Limit!=null,!Walking,size:14,control:"Kassenlimit",advice:Walking?"Beende den Weg zuerst.":"Betrag für den Wagen festlegen oder lösen.");
        bool here=V.Player.At==V.Hall.Checkout&&!Walking;
        string line=TillLineNote();
        bool waiting=V.TillPlace(0)>0;
        Hint(waiting?line:Walking?"Noch unterwegs. Bezahlen erst an der Kasse.":q.Block!=""?q.Block:line!=""?line:
            "Die bezahlte Ware wartet an der Ausgabe. Transport ist ein eigener Schritt.",Left,544,Span,q.Block!=""&&!waiting?Rust:Fade,15,18);
        if(q.Lines.Length==0)Button(Left,590,Span,41,"Zu den Regalen",()=>SelectHall(1),true);
        else if(waiting)CancelButton(Left,590,Span,41,"Schlange verlassen",()=>{
            V.Cancel();App.Act(Result.Yes("Du hast die Schlange verlassen. Deine Ware bleibt im Wagen."));
        },control:"Schlange verlassen",advice:"Gibt deinen Platz frei. Du kannst dich später wieder anstellen.");
        else if(!here)Button(Left,590,Span,41,"Zur Kasse gehen",()=>WalkShop(V.Hall.Checkout),true,!Walking,control:"Kassenweg",advice:Walking?"Die Person ist noch unterwegs.":
            V.TillLine.Count>0?"Zur Kasse gehen. Du stellst dich hinten an und bezahlst erst nach deiner Bestätigung.":"Zur Kasse gehen. Du bezahlst erst nach deiner Bestätigung.");
        else ConfirmButton(Left,590,Span,41,"Bezahlen   ·   "+Euro.Show(q.Cost),()=>{
            if(!App.Act(V.PayAtTill(q),true))return;
            if(App.Sound)App.Audio.Delivery();
            SelectHall(3);
        },true,q.Block=="",control:"An der Kasse bezahlen",advice:q.Block!=""?q.Block:"Bucht den angezeigten Betrag und legt die Ware an der Ausgabe bereit.");
    }
    void LinesPanel(IReadOnlyList<ReceiptLine> lines,int y){
        int pages=Math.Max(1,(lines.Count+2)/3);
        cartPage=Math.Clamp(cartPage,0,pages-1);
        foreach(var l in lines.Skip(cartPage*3).Take(3)){
            int width=pages>1?289:Span;
            bool delivered=hallTab==3&&V.PendingPurchase==null;
            // Farm transports and returns carry no price of their own.
            ChoiceButton(Left,y,width,35,$"{l.Units} × {Valley.RangeGoods[l.Key].Name}"+(l.Price==0?"":"     "+Euro.Show(l.Price)),()=>{
                if(delivered)useItem=l.Key;else ShowBay(l.Key);
            },delivered&&l.Key==useItem,size:15,control:"Wagenposten "+l.Key,advice:delivered?"Zeigt die Verwendung der Ware am Hof.":"Zeigt das Regal im Markt.");
            y+=40;
        }
        if(pages>1){
            Button(Left+296,325,51,35,"‹",()=>cartPage--,
                blocked:(cartPage>0)?null:"Du bist am Anfang der Liste.");
            T($"{cartPage+1}/{pages}",Left+296,383,51,15,Ink,true);
            Button(Left+296,405,51,35,"›",()=>cartPage++,
                blocked:(cartPage+1<pages)?null:"Es gibt keine weiteren Einträge.");
        }
    }
    void DockPanel(){
        var o=V.PendingPurchase;
        if(o==null){
            if(returnDesk){ReturnPanel();return;}
            if(S.Retail?.LastSlip is {} r){
                T($"Letzter Beleg   ·   Tag {r.Day}    ·    {Euro.Show(r.Lines.Sum(l=>l.Price))}",Left,286,Span,19,Ink);
                if(!r.Lines.Any(l=>l.Key==useItem))useItem=r.Lines[0].Key;
                LinesPanel(r.Lines,325);
                var use=Valley.RangeGoods[useItem];
                var back=V.Returnables();
                if(back.Count>0){
                    T($"Rückgabe unbenutzter Vorräte bis Tag {back[0].Until}",Left,466,Span,15,Green);
                    Button(Left,481,Span,41,"Ware zurückgeben",()=>{returnDesk=true;returnPage=0;returnPick.Clear();returnDraft=null;},size:17,control:"Rückgabe",
                        advice:$"Saatgut, Gläser, Kompost und Futter gehen binnen {Valley.ReturnDays} Tagen zum bezahlten Preis zurück.");
                }else Hint((r.Returned?"Ein Teil dieses Einkaufs ging an den Fachmarkt zurück. ":"")+"Entladen · "+use.Name+" · "+use.Use,Left,460,Span,Green,15,17);
                Button(Left,534,Span,43,"Beleg als neue Liste öffnen",()=>{
                    OpenStore();shoppingList=r.Lines.Select(l=>new BasketLine(l.Key,l.Units)).ToList();RefreshCart();
                },control:"Nachbestellen");
                if(V.By(r.Yard) is {Kind:"yard"} yard)
                    Button(Left,585,Span,42,"Zur Baustelle",()=>App.Inspect(yard.Id,true),true);
                else SupplyLink(useItem,Left,585,Span);
            }else Hint("Hier werden bezahlte Einkäufe verladen. Nimm dir zuerst einen Wagen am Eingang.",Left,303,Span,Fade);
            return;
        }
        bool giving=o.Leg==CargoLeg.Back;
        T(V.JourneyName(o.Leg,o.Yard),Left,281,Span,19,Ink,false,true);
        T(giving?$"Rückgabe · Tag {o.Day} · "+(o.OnBoard>0?Euro.Show(V.RefundOnBoard)+" bei Abgabe":"Geld bei Abgabe"):
            $"Beleg   ·   Tag {o.Day}   ·   {Euro.Show(o.Lines.Sum(l=>l.Price))}",Left,310,Span,16,Green);
        LinesPanel(o.Lines,325);
        T($"{o.Total()-o.Delivered-o.OnBoard} bereit   ·   {o.OnBoard} unterwegs   ·   {o.Delivered} {(giving?"abgegeben":"entladen")}",Left,469,Span,16,Ink);
        int delivered=o.Delivered;
        if(o.Carrier>=0){
            int who=o.Carrier,onBoard=o.OnBoard;
            string name=who==0?"Du":V.Helper.Name;
            bool waiting=onBoard==0;
            Hint(o.Courier?"Mira liefert die bezahlte Handladung. Die Fahrt endet am Ziel.":
                waiting?name+" · Bis zur Verladung kann die Fahrt neu zugeteilt werden.":
                name+(o.Repeat?" · Weitere Fahrten folgen automatisch.":giving?" · Die Ladung wird noch abgegeben. Der Rest wartet im Hauslager.":" · Die Ladung wird noch entladen. Der Rest wartet hier."),
                Left,501,Span,Fade,16,19);
            Button(Left,553,Span,39,waiting&&!o.Courier?giving?"Rückgabe freigeben":"Abholung freigeben":"Weitere Fahrten stoppen",
                ()=>App.Act(V.PausePickup(o,delivered,who,onBoard)),
                blocked:!o.Courier&&(waiting||o.Repeat)?null:giving?"Die laufende Ladung wird noch abgegeben.":"Die laufende Ladung wird noch entladen.",
                size:16,control:"Fahrten pausieren");
            Button(Left,598,Span,35,"Zum Transport",()=>View.Track(S.People[who]),true,size:16);
            return;
        }
        var route=CachedRoute(o);
        if(route.Block!="")Hint(route.Block,Left,498,Span,Rust,15,18);
        else{
            var load=route.Loads[0];
            T($"{route.Loads.Length} Fahrten · {Metric(route.Metres)} m · ca. {Math.Ceiling(route.Minutes)} Min.",Left,497,Span,16,Green);
            T($"Zuerst {load.Units} Stk.   {Metric(load.Grams/1000d)} / {route.Kg} kg   {Metric(load.Millilitres/1000d)} / {route.Litres} l",Left,520,Span,16,Fade);
        }
        SwitchButton(Left,543,168,37,singleJourney?"Nur eine Fahrt":"Alle Fahrten",()=>singleJourney=!singleJourney,
            blocked:(route.Loads.Length>1)?null:"Alles passt in eine einzige Fahrt.",on:singleJourney,size:16);
        if(giving)CancelButton(Left+177,543,170,37,"Rückgabe beenden",()=>App.Act(V.EndTransfer()),size:16,control:"Rückgabe beenden",
            advice:"Die restlichen Wege entfallen. Was noch im Hauslager liegt, bleibt dort und kann später wieder zurückgehen.");
        else Button(Left+177,543,170,37,"Transport planen",()=>OpenStore(),size:16);
        int n=V.CourierUnits;
        if(n>0)Button(Left+172,590,175,42,$"Mira · {n} Stk. · 3,50 €",()=>{
            if(App.Act(V.BookCourier(o,delivered),true))View.Track(V.Helper);
        },false,F.Money>=Valley.CourierFee,size:15,control:"Einzellieferung",advice:F.Money<Valley.CourierFee?"Das Geld für die Einzelfahrt fehlt. Selbst abholen kostet nichts.":"Mira liefert eine Handladung. Restmengen bleiben abholbereit.");
        else if(V.Shift){
            bool free=S.Trips<4&&V.Helper.Jobs.Count==0&&V.Helper.Next==null;
            Button(Left+172,590,175,42,$"Mira · {4-S.Trips} Wege",()=>{
                if(App.Act(V.AssignPickup(o,delivered,true,!singleJourney),true))View.Track(V.Helper);
            },enabled:free,size:15,control:"Mira ab Rampe",
                advice:!free?"Kein Weg in dieser Schicht frei.":giving?"In der gebuchten Schicht zum Markt bringen lassen.":"In der gebuchten Schicht abholen lassen.");
        }
        Button(Left,590,n>0||V.Shift?165:Span,42,!giving?"Selbst verladen":n>0||V.Shift?"Selbst bringen":"Selbst zurückbringen",()=>{
            if(App.Act(V.AssignPickup(o,delivered,false,!singleJourney),true))View.Track(V.Player);
        },true,route.Block=="",size:17,control:"Ab Rampe",advice:route.Block!=""?route.Block:giving?"Arbeitszeit für den Weg zum Hauslager, die Verladung und den Weg zum Markt einplanen.":
            "Arbeitszeit für Hinweg, Verladung, Heimweg und Entladung einplanen.");
    }
    // BP-065.23 · The return desk. Rows come from the receipts of the last days, the refund from the core.
    void SetReturn(string key,int units){
        if(units<=0)returnPick.Remove(key);else returnPick[key]=units;
    }
    (SupplyOffer? Offer,HaulEstimate? Path) ReturnDraft(IReadOnlyList<ReturnRow> rows){
        var picks=rows.Where(r=>returnPick.GetValueOrDefault(r.Key)>0).Select(r=>new BasketLine(r.Key,returnPick[r.Key])).ToList();
        string sign=string.Join("|",picks.Select(l=>l.Key+":"+l.Units));
        if(returnDraft is {} d&&d.Rev==V.Revision&&d.At==V.Player.At&&d.Next==V.Player.Next&&d.Busy==Walking&&d.Picks==sign)return (d.Offer,d.Path);
        var offer=picks.Count==0?null:V.QuoteReturn(picks);
        var path=offer is {Block:""}?V.EstimateHaul(offer,false):null;
        returnDraft=(V.Revision,V.Player.At,V.Player.Next,Walking,sign,offer,path);
        return (offer,path);
    }
    internal string[] ReturnLines()=>[..V.Returnables().Select(r=>$"{Valley.RangeGoods[r.Key].Name} · {returnPick.GetValueOrDefault(r.Key)} von {r.Units} · bis Tag {r.Until}")];
    internal bool ReturnDeskOpen=>returnDesk&&hallTab==3&&App.Panel=="hall";
    void ReturnPanel(){
        var rows=V.Returnables();
        T("Rückgabe an den Markt",Left,283,258,19,Ink,false,true);
        Button(Left+267,261,80,30,"Beleg",()=>returnDesk=false,size:15,control:"Rückgabe schließen",advice:"Zurück zum letzten Beleg.");
        Hint($"Unbenutzte Vorräte nimmt der Markt {Valley.ReturnDays} Tage lang zum bezahlten Preis zurück.",Left,311,Span,Fade,15,17);
        foreach(string gone in returnPick.Keys.Where(k=>!rows.Any(r=>r.Key==k)).ToArray())returnPick.Remove(gone);
        int pages=Math.Max(1,(rows.Count+3)/4);
        returnPage=Math.Clamp(returnPage,0,pages-1);
        int y=349;
        foreach(var r in rows.Skip(returnPage*4).Take(4)){
            string key=r.Key;int most=r.Units;
            int pick=Math.Min(returnPick.GetValueOrDefault(key),most);
            SetReturn(key,pick);
            T(Valley.RangeGoods[key].Name,Left,y+14,198,16,Ink);
            T(most==0?$"bis Tag {r.Until} · nichts frei":$"bis Tag {r.Until} · höchstens {most}",Left,y+32,198,15,most==0?Rust:Fade);
            Button(Left+204,y,40,36,"−",()=>SetReturn(key,pick-1),blocked:pick>0?null:"Von diesem Artikel ist nichts gewählt.",control:"Rückgabe weniger "+key);
            Button(Left+249,y,50,36,pick.ToString(),()=>SetReturn(key,pick==most?0:most),blocked:most>0?null:"Nichts davon liegt unverbraucht und frei im Hauslager.",size:16,
                control:"Rückgabe alle "+key,advice:"Wechselt zwischen allem und nichts.");
            Button(Left+304,y,43,36,"+",()=>SetReturn(key,pick+1),blocked:pick<most?null:most==0?"Nichts davon liegt unverbraucht und frei im Hauslager.":
                "Mehr steht nicht auf dem Beleg oder liegt nicht frei im Hauslager.",control:"Rückgabe mehr "+key);
            y+=41;
        }
        if(rows.Count==0)Hint("Zurzeit steht nichts auf einem Beleg der letzten Tage.",Left,366,Span,Fade,16,19);
        if(pages>1){
            Button(Left+267,513,36,28,"‹",()=>returnPage--,blocked:returnPage>0?null:"Du bist am Anfang der Liste.",control:"Rückgabe zurück");
            Button(Left+311,513,36,28,"›",()=>returnPage++,blocked:returnPage+1<pages?null:"Es gibt keine weiteren Einträge.",control:"Rückgabe weiter");
        }
        var (offer,path)=ReturnDraft(rows);
        string block=offer==null?"Wähle mit + die Ware, die zurückgehen soll.":offer.Block!=""?offer.Block:path!.Block;
        T(offer==null?"Noch nichts gewählt":offer.Block!=""?"Rückgabe prüfen":$"{offer.Lines.Sum(l=>l.Units)} Stück   ·   Erstattung {Euro.Show(offer.Cost)}",Left,532,pages>1?258:Span,17,Ink);
        if(offer!=null&&block!="")Hint(block,Left,554,Span,Rust,15,17);
        else if(path!=null)Hint($"{(path.Loads.Length==1?"1 Fahrt":path.Loads.Length+" Fahrten")} · {Metric(path.Metres)} m · ca. {Math.Ceiling(path.Minutes)} Min. · Geld bei Abgabe",Left,554,Span,Green,15,17);
        else Hint("Das Geld kommt bei der Abgabe am Markt.",Left,554,Span,Fade,15,17);
        bool crew=V.Shift;
        if(crew){
            bool free=S.Trips<4&&V.Helper.Jobs.Count==0&&V.Helper.Next==null;
            Button(Left+172,590,175,42,$"Mira · {4-S.Trips} Wege",()=>{
                if(App.Act(V.StartReturn(offer!,true),true)){returnDesk=false;returnPick.Clear();View.Track(V.Helper);}
            },false,free&&offer is {Block:""},size:15,control:"Rückgabe mit Mira",
                advice:offer is not {Block:""}?block:free?"Mira bringt die Ware in der gebuchten Schicht zum Markt.":"Kein Weg in dieser Schicht frei.");
        }
        Button(Left,590,crew?165:Span,42,crew?"Selbst bringen":"Selbst zurückbringen",()=>{
            if(App.Act(V.StartReturn(offer!),true)){returnDesk=false;returnPick.Clear();View.Track(V.Player);}
        },true,block=="",size:17,control:"Rückgabe starten",advice:block!=""?block:"Du holst die Ware im Hauslager und gibst sie am Fachmarkt ab. Das Geld kommt bei der Abgabe.");
    }
    (CollectOrder Order,int Rev,Cell At,Cell? Next,bool Busy,HaulEstimate Path)? dockRoute;
    HaulEstimate CachedRoute(CollectOrder o){
        if(dockRoute is {} r&&r.Order==o&&r.Rev==V.Revision&&r.At==V.Player.At&&r.Next==V.Player.Next&&r.Busy==Walking)return r.Path;
        var path=V.EstimateHaul(null,false);
        dockRoute=(o,V.Revision,V.Player.At,V.Player.Next,Walking,path);
        return path;
    }
}
