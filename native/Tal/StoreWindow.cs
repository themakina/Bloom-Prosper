using Bloom;
using Godot;
namespace Tal;

public partial class Hud
{
    bool shopping,staffPickup,oneLoad,starsOnly,listedOnly;
    string product="",storeSearch="";
    int storeQty=1,storePage,storeGroup,basketPage;
    List<BasketLine> shoppingList=[];
    static readonly string[] aisles=["Alle Abteilungen",..Enum.GetNames<SupplyKind>()];
    SupplyOffer? checkout;
    HaulEstimate? haul;
    bool storedOnly,supplyBoard;
    int deliverySite,quoteDay;
    void OpenStore(string key="",int quantity=1){
        materialSite=0;orderReserve=0;deliverySite=0;storedOnly=supplyBoard=false;
        App.Open("shop");shopping=true;staffPickup=oneLoad=listedOnly=starsOnly=false;
        storeSearch="";storePage=storeGroup=basketPage=storeOrder=0;
        shoppingList=[..S.Retail?.List??[]];
        product=key!=""?key:shoppingList.FirstOrDefault()?.Key??"radish";
        storeQty=key==""?shoppingList.Find(r=>r.Key==product)?.Units??1:Math.Clamp(quantity,1,Valley.RangeGoods[product].Shelf);
        if(key!=""&&V.PendingPurchase==null)SetLine(key,storeQty);
        else RefreshCart();
    }
    decimal quotedMoney=-1;
    void RefreshCart(){
        quoteDay=F.Day;
        quotedMoney=F.Money;
        checkout=V.PendingPurchase!=null?null:deliverySite>0?V.QuoteForSite(deliverySite,shoppingList,orderReserve):V.QuoteBasket(shoppingList);
        haul=V.EstimateHaul(checkout,staffPickup);
    }
    void SetLine(string key,int count){
        int index=shoppingList.FindIndex(l=>l.Key==key);
        if(count==0){if(index>=0)shoppingList.RemoveAt(index);}
        else if(index>=0)shoppingList[index]=new(key,count);
        else {basketPage=shoppingList.Count/4;shoppingList.Add(new(key,count));}
        RefreshCart();
    }
    static string ProductIcon(SupplyItem p)=>p.Kind switch{
        SupplyKind.Küche=>"jam",SupplyKind.Bauteile=>p.Key=="lamp"?"lamp":"build",
        SupplyKind.Großpackungen=>Valley.SeedOf(p.Key),SupplyKind.Werkzeuge=>"hoe",>=SupplyKind.Obstbäume=>"sprout",_=>p.Key
    };
    // BP-065.21 · The gold tag of a reduced article. Its text carries the reduction, colour alone does not.
    readonly List<string> offerPills=[];
    internal IReadOnlyList<string> OfferPills=>offerPills;
    void OfferPill(string text,float x,float y,float w){
        offerPills.Add(text);
        Box(x,y,w,20,Ochre,10);
        T(text,x+7,y+10,w-14,13,Ink,true);
    }
    void StoreWindow(){
        // Offer days begin and end overnight, so a quote from yesterday is worked out again.
        if(quoteDay!=F.Day)RefreshCart();
        offerPills.Clear();
        var order=V.PendingPurchase;
        var active=order?.Carrier>=0;
        var paid=order!=null;
        // Das Angebot folgt der Kasse, damit Sperre, Kosten und Ausweg am Auslöser stimmen.
        if(quotedMoney!=F.Money){quotedMoney=F.Money;RefreshCart();}
        Modal(90,50,1420,800,$"{S.Village}     /     Dorfplatz     /     {Euro.Show(F.Money)}",paid?"Transport & Ausgabe":deliverySite>0?"Material für Baustelle "+deliverySite:"Garten & Hof   ·   Fachmarkt");
        // Der Lieferplan ist eine zweite Ansicht des Katalogs und deshalb ein Umschalter wie „Am Hof“.
        SwitchButton(616,85,166,42,"Lieferplan",()=>supplyBoard=!supplyBoard,supplyBoard,size:16,control:"Lieferplan",
            advice:"Wer beliefert welche Abteilung, wie lange dauert es und was ist unterwegs?");
        SwitchButton(799,85,166,42,"Am Hof",()=>{storedOnly=!storedOnly;storePage=0;},storedOnly,size:16,control:"Auf Lager");
        Button(982,85,191,42,"Zum Regal   ↗",()=>{
            if(!paid&&deliverySite==0&&!App.Act(V.SaveBasket(shoppingList)))return;
            shopping=false;BeginVisit();cartTarget=deliverySite;tourPhase=false;guideTour=false;EnterHall(product,deliverySite);
        },size:16,advice:deliverySite==0?"Merkt deine Liste und zeigt das Regal in der Welt. Nimmt nichts aus dem Regal.":"Sieh dir das Regal zu deinem Bauprojekt an.");
        CancelButton(1189,85,191,42,"Handel & Vorräte",()=>shopping=false,size:16);
        if(supplyBoard){
            SupplyBoardView();
            // BP-065.22 · Pre-orders take the place of the basket here. A paid order is collected first.
            if(order==null&&deliverySite==0&&V.Preorders.Count>0)PreorderPanel(key=>{supplyBoard=false;Select(key);});
            else StoreReceipt(order,active,key=>{supplyBoard=false;Select(key);});
            return;
        }
        SearchField("retail.search",125,171,234,storeSearch,s=>{storeSearch=s;storePage=0;},"Artikel oder Verwendung");
        Choice("retail.section",368,171,202,aisles,storeGroup,n=>{storeGroup=n;storePage=0;},"Artikel nach Einsatzbereich auswählen.");
        Choice("retail.order",580,171,164,["Name","Preis ↑","Preis ↓","Bestand","Zuletzt","Angebote"],storeOrder,n=>{storeOrder=n;storePage=0;},"Produktliste sortieren. „Angebote“ stellt reduzierte Artikel nach vorn.");
        SwitchButton(754,171,131,38,"Favoriten",()=>{starsOnly=!starsOnly;storePage=0;},starsOnly,size:16);
        SwitchButton(896,171,131,38,"Auf Liste",()=>{listedOnly=!listedOnly;storePage=0;},listedOnly,size:16);
        var terms=DiscoverySearch.Prepare(storeSearch);
        bool Star(string key)=>S.Retail?.Stars.Contains(key)==true;
        var found=Valley.RangeGoods.Values.Where(p=>
            (!storedOnly||V.InStore(p.Key)>0)&&(storeGroup==0||(int)p.Kind+1==storeGroup)&&(!starsOnly||Star(p.Key))&&
            (!listedOnly||shoppingList.Any(l=>l.Key==p.Key))&&
            (terms.Length==0||DiscoverySearch.Rank(DiscoverySearch.Normalize(p.Name),DiscoverySearch.Normalize(p.Name+" "+p.Kind+" "+p.Use+" "+V.ShopTerms(p)),terms)>=0))
            .OrderBy(p=>p.Name,StringComparer.CurrentCulture);
        var recent=V.HelpState.Shelf.Recent;
        var matches=(storeOrder switch{
            1=>found.OrderBy(p=>V.ShelfPrice(p.Key,1)),
            2=>found.OrderByDescending(p=>V.ShelfPrice(p.Key,1)),
            3=>found.OrderByDescending(p=>V.OnDisplay(p.Key)),
            4=>found.Where(p=>recent.Contains("shop/"+p.Key)).OrderBy(p=>recent.IndexOf("shop/"+p.Key)),
            5=>found.OrderByDescending(p=>V.InSeason(p.Key)?V.Off(p.Key):0),
            _=>found.AsEnumerable()
        }).ToArray();
        const int rows=7;
        int pages=Math.Max(1,(matches.Length+rows-1)/rows);
        storePage=Math.Min(storePage,pages-1);
        void Select(string key){product=key;V.Remember("shop/"+key);storeQty=shoppingList.Find(l=>l.Key==key)?.Units??1;}
        T("ARTIKEL",127,245,237,14,Fade);
        T("REGAL   /   HOF",361,245,149,14,Fade);
        T("STÜCK",503,245,92,14,Fade,false,false,true);
        int y=267;
        foreach(var p in matches.Skip(storePage*rows).Take(rows)){
            bool selected=p.Key==product;
            // Zeilen einer Liste: flach, die Auswahl trägt Fläche und Messingmarke.
            if(y>267)DrawLine(new(137,y-4),new(593,y-4),new Color(Edge,.34f),1);
            var col=RowFace(new(125,y,480,56),"Artikel "+p.Key,()=>Select(p.Key),selected);
            Icon(ProductIcon(p),152,y+27,36);
            T((Star(p.Key)?"●  ":"")+p.Name,182,y+18,172,16,col,false,true);
            T(p.Kind.ToString(),182,y+39,172,14,Sub);
            T($"{(V.InSeason(p.Key)?V.OnShelf(p.Key):"–")}    /    {V.InStore(p.Key)}",365,y+28,127,17,col);
            bool reduced=V.Off(p.Key)>0&&V.InSeason(p.Key);
            T(Euro.Show(V.ShelfPrice(p.Key,1)),488,y+(reduced?18:28),105,17,col,false,false,true);
            if(reduced)OfferPill(V.OfferTag(p.Key),537,y+30,56);
            y+=64;
        }
        if(matches.Length==0)Hint("Keine passenden Artikel. Entferne einen Filter oder wähle eine andere Abteilung.",132,301,411,Fade,19);
        PageButton(125,731,87,41,"Zurück",()=>storePage--,
            blocked:(storePage>0)?null:"Du bist am Anfang der Liste.",size:16);
        T($"{storePage+1} / {pages}    ·    {matches.Length} Artikel",217,752,284,17,Ink,true);
        PageButton(510,731,95,41,"Weiter",()=>storePage++,
            blocked:(storePage+1<pages)?null:"Es gibt keine weiteren Einträge.",size:16);
        var item=Valley.RangeGoods[product];
        Box(630,232,396,466,Pine,19);
        Icon(ProductIcon(item),686,287,79);
        SheetLink(new(643,243,92,87),"shop/"+product);
        T(item.Name,743,277,267,21,Milk,false,true);
        T(V.InSeason(product)?$"{V.OnShelf(product)} im Regal   ·   {V.InStore(product)} am Hof":
            $"Außerhalb der Saison   ·   {V.InStore(product)} am Hof",743,306,267,16,Sub);
        if(V.InSeason(product)){
            var outlook=V.Outlook(product);
            T(V.SupplyLine(product),743,328,267,15,outlook.Gap!=null||outlook.Snow?Ochre:Sub);
        }
        bool onOffer=V.Off(product)>0&&V.InSeason(product);
        if(onOffer){
            string tag=$"{V.OfferTag(product)}   ·   {V.OfferNote(product)}";
            OfferPill(tag,743,239,Math.Min(267,Body.GetStringSize(tag,fontSize:13).X+30));
        }
        Hint(V.InSeason(product)?item.Use:V.SeasonBlock(product),654,350,346,Milk,17,23);
        T($"{Metric(item.Grams/1000d)} kg   ·   {Metric(item.Millilitres/1000d)} l je Packung",654,425,355,17,Sub);
        // BP-065.22 · The rack holds item.Shelf. More than that comes as a pre-order from the supplier.
        int most=deliverySite==0?Math.Max(item.Shelf,Valley.PreorderLimit(item)):item.Shelf;
        storeQty=Math.Min(storeQty,most);
        bool beyond=storeQty>item.Shelf;
        RangeField("retail.count","Stück",654,451,347,storeQty,1,most,n=>storeQty=n,dark:true);
        decimal price=V.ShelfPrice(product,storeQty);
        decimal saved=V.ShelfPrice(product,1)*storeQty-price;
        T($"{Euro.Show(price)}   ·   "+(onOffer?$"statt {Euro.Show(V.ListPrice(product,storeQty))}":saved>0?$"{Euro.Show(saved)} gespart":item.Kind==SupplyKind.Saatgut?"Rabatt ab 5 und 10":item.Kind==SupplyKind.Küche?"Rabatt ab 6":"Stückpreis"),654,520,352,17,onOffer?Ochre:Milk);
        int listed=shoppingList.Find(l=>l.Key==product)?.Units??0;
        bool replace=listed>0;
        // Eine Haupthandlung je Zustand: Solange Artikel oder Menge noch nicht auf der Liste
        // stehen, ist es das Übernehmen. Stimmt die Liste, ist es das Bezahlen rechts.
        unlisted=!paid&&listed!=storeQty;
        // Steht die gewählte Menge schon auf der Liste, zeigt die Schaltfläche das als erledigt.
        if(beyond)FaceButton(FaceRole.Secondary,new(654,550,346,45),replace?"Menge übernehmen":"Auf die Einkaufsliste",Nothing,false,false,17,"Auf die Liste",
            $"Das Regal fasst {item.Shelf} Stück. Größere Mengen bestellst du darunter vor.");
        else if(!paid&&!unlisted)DoneButton(654,550,346,45,$"✓   {listed} Stück auf der Liste","Diese Menge steht bereits auf der Liste. Ändere die Stückzahl, um sie zu übernehmen.",17,"Auf die Liste");
        else FaceButton(unlisted?FaceRole.Primary:FaceRole.Secondary,new(654,550,346,45),replace?"Menge übernehmen":"Auf die Einkaufsliste",()=>SetLine(product,storeQty),
            false,!paid,17,"Auf die Liste",paid?"Hole zuerst die bezahlte Bestellung ab.":
            replace?"Übernimmt die gewählte Stückzahl auf die Liste. Kein Kauf.":"Setzt den Artikel auf die Liste. Kein Kauf und keine Reservierung.");
        Button(654,609,182,41,Star(product)?"Favorit lösen":"Favorit merken",()=>App.Act(V.StarProduct(product)),false,true,true,16,"Artikel merken");
        Button(846,609,154,41,"Entfernen",()=>SetLine(product,0),
            blocked:(replace&&!paid)?null:paid?"Der Einkauf ist bereits bezahlt.":"Der Artikel steht nicht auf der Liste.",dark:true,size:16,control:"Artikel entfernen");
        // BP-065.22 · What the rack lacks today can be pre-ordered. The row takes the place of the note.
        var booked=deliverySite==0?V.PreorderOf(product):null;
        var wish=deliverySite==0&&booked==null&&Valley.PreorderLimit(item)>0&&storeQty>V.OnDisplay(product)?V.QuotePreorder(product,storeQty):null;
        // Out of season the row only appears when the supplier can deliver into the coming season.
        if(wish is {Block:not ""}&&!V.InSeason(product))wish=null;
        if(booked!=null)
            Button(654,656,346,32,booked.Ready?"Vorbestellung abholbereit":"Vorbestellt   ·   Lieferung "+V.DayName(booked.Due),()=>supplyBoard=true,
                false,true,true,15,"Vorbestellung ansehen",V.PreorderLine(booked)+". Bezahlen oder streichen im Lieferplan.");
        else if(wish!=null)
            FaceButton(beyond&&wish.Block==""?FaceRole.Primary:FaceRole.Secondary,new(654,656,346,32),
                wish.Block==""?"Vorbestellen   ·   Lieferung "+V.DayName(wish.Day):"Vorbestellen",()=>App.Act(V.PlacePreorder(wish),true),
                false,wish.Block=="",15,"Vorbestellen",wish.Block!=""?wish.Block:
                $"{Valley.SupplierOf(product).The} bringt {wish.Units} Stück {V.DayName(wish.Day)} an die Ausgabe. Du zahlst {Euro.Show(wish.Price)} erst bei der Abholung.");
        else T(paid?"Beleg bleibt bis zur letzten Entladung erhalten.":"Die Liste reserviert keine Ware.",649,677,356,15,Sub);
        SupplyLink(product,650,693,354,true);
        if(deliverySite==0)Button(630,731,204,41,"Liste speichern",()=>App.Act(V.SaveBasket(shoppingList)),false,!paid,size:16,advice:paid?"Schließe die Lieferung zuerst ab.":"Merkt die Liste im Hof. Kein Kauf und keine Reservierung.");
        else Button(630,731,204,41,"Zum Bauplan",()=>App.Inspect(deliverySite,true),size:16,advice:"Die persönliche Liste bleibt unverändert.");
        RiskButton(847,731,179,41,"Liste leeren",()=>{shoppingList.Clear();basketPage=0;RefreshCart();},
            blocked:(!paid&&shoppingList.Count>0)?null:paid?"Der Einkauf ist bereits bezahlt.":"Deine Einkaufsliste ist leer.",size:16);
        StoreReceipt(order,active,Select);
    }
    // Kurzangaben am Auslöser „Direkt bestellen“ aus dem geprüften Angebot und der Kasse.
    bool unlisted;
    SupplyOffer? payFor;
    decimal payMoney;
    ActionBrief payBrief;
    ActionBrief PayBrief(SupplyOffer q){
        if(ReferenceEquals(payFor,q)&&payMoney==F.Money)return payBrief;
        payFor=q;payMoney=F.Money;
        int units=0;
        foreach(var l in q.Lines)units+=l.Units;
        bool empty=q.Lines.Length==0,poor=F.Money<q.Cost,blocked=q.Block!="";
        string? way=null;
        if(empty)way="Links einen Artikel wählen und auf die Einkaufsliste setzen.";
        else if(blocked){
            var scarce=q.Lines.FirstOrDefault(l=>V.InSeason(l.Key)&&V.OnShelf(l.Key)<l.Units);
            // Der Ausweg nennt den echten Liefertermin des Händlers statt einer festen Zeit.
            // What the rack lacks today can also be pre-ordered at the article (BP-065.22).
            bool order=scarce!=null&&deliverySite==0&&Valley.PreorderLimit(Valley.RangeGoods[scarce.Key])>0&&V.PreorderOf(scarce.Key)==null;
            way=scarce!=null?($"{Valley.RangeGoods[scarce.Key].Name} auf {V.OnShelf(scarce.Key)} Stück senken{(order?" oder am Artikel vorbestellen":"")}. "+V.RestockNote(scarce.Key)).TrimEnd():
                poor?"Menge verringern oder zuerst Ernte über „Handel & Vorräte“ verkaufen.":
                "Den genannten Artikel anpassen oder von der Liste nehmen.";
        }
        return payBrief=new(
            For:empty?null:$"{q.Lines.Length} Artikel   ·   {units} Stück   ·   "+V.JourneyName(q.Leg,q.Yard),
            Cost:empty?null:Euro.Show(q.Cost)+(poor?"   ·   Kasse "+Euro.Show(F.Money):"   ·   danach "+Euro.Show(F.Money-q.Cost)),
            Effect:blocked?null:"Ware wartet bezahlt im Markt. Abholung folgt separat.",
            // Die Sperre nennt den Fehlbetrag bereits. Eine eigene Zeile bleibt für den Fall ohne Sperrtext.
            Needs:poor&&!empty&&!blocked?$"Es fehlen {Euro.Show(q.Cost-F.Money)}":null,
            Block:blocked?q.Block:null,Way:way);
    }
    // BP-065.03 · The delivery board: who supplies which department, how long it takes and what is on the road.
    internal string[] SupplyBoardLines()=>[..V.SupplyBoard().Select(r=>$"{r.Supplier.Name} · {r.Supplier.Range} · {r.Status} · {SupplyBoardNext(r)}")];
    string SupplyBoardNext(SupplyRow row)=>row.Next==0?"Regale voll":V.DayName(row.Next)+(row.OnOrder>0?$"   ·   {row.OnOrder} unterwegs":"");
    internal string SupplyBoardRoad(){
        var loads=V.Arrivals().GroupBy(a=>a.Day).Take(3).Select(day=>
            V.DayName(day.Key)+": "+string.Join(", ",day.Take(3).Select(a=>$"{a.Load.Units} × {Valley.RangeGoods[a.Load.Key].Name}"))+(day.Count()>3?" …":"")).ToArray();
        return loads.Length==0?"Nichts unterwegs. Der Händler bestellt jede Nacht nach, was in den Regalen fehlt.":string.Join("     ·     ",loads);
    }
    // BP-065.21 · Today's offers and what starts tomorrow, in one sentence each.
    internal string SupplyBoardOffers(){
        var lines=V.BargainBoard().ToArray();
        return lines.Length==0?"Heute kein Angebot. Angebotstage stehen hier einen Tag vorher, das Postfach meldet den ersten Tag.":string.Join("     ·     ",lines);
    }
    // BP-065.22 · Pre-orders of the farm, as the delivery board shows them, and the suppliers whose vans came this morning.
    internal string[] SupplyBoardPreorders()=>[..V.Preorders.Select(V.PreorderLine)];
    internal string SupplyBoardDocked()=>string.Join(", ",V.Deliveries.Select(s=>s.Name));
    void PreorderPanel(Action<string> select){
        T("VORBESTELLUNGEN",1062,188,300,16,Green);
        int y=225;
        foreach(var p in V.Preorders){
            var ink=RowCard(new(1060,y,284,58),"Vorbestellung "+p.Key,()=>select(p.Key),tip:"Zeigt den Artikel im Katalog.");
            T($"{p.Units} × {Valley.RangeGoods[p.Key].Name}",1074,y+19,176,16,ink);
            T(Euro.Show(p.Price),1252,y+19,82,16,ink,false,false,true);
            T(p.Ready?$"abholbereit bis Tag {p.Until}":$"Lieferung {V.DayName(p.Due)} (Tag {p.Due})",1074,y+41,260,15,p.Ready?Green:Fade);
            CancelButton(1354,y,96,58,"Streichen",()=>App.Act(V.CancelPreorder(p.Key),true),size:15,control:"Vorbestellung streichen "+p.Key,
                advice:"Streicht die Vorbestellung. Das kostet nichts.");
            y+=66;
        }
        var ready=V.QuoteReady();
        bool any=ready.Lines.Length>0;
        Hint($"Bezahlt wird bei der Abholung, zum Preis vom Bestelltag. Die Ware liegt {Valley.HoldDays} Tage an der Ausgabe und geht danach zurück.",1061,y+22,386,Fade,15,19);
        if(any){
            int units=ready.Lines.Sum(l=>l.Units);
            bool poor=F.Money<ready.Cost;
            var brief=new ActionBrief(
                For:$"{ready.Lines.Length} Vorbestellung{(ready.Lines.Length==1?"":"en")}   ·   {units} Stück",
                Cost:Euro.Show(ready.Cost)+(poor?"   ·   Kasse "+Euro.Show(F.Money):"   ·   danach "+Euro.Show(F.Money-ready.Cost)),
                Effect:ready.Block==""?"Ware wartet bezahlt an der Ausgabe. Abholung folgt separat.":null,
                Block:ready.Block!=""?ready.Block:null,
                Way:ready.Block==""?null:poor?"Zuerst Ernte über „Handel & Vorräte“ verkaufen oder eine Vorbestellung streichen.":null);
            Brief("Vorbestellung bezahlen",brief);
            BriefLines(brief with{For=null},1061,602,388,15,18);
        }
        Button(1061,764,388,46,any?"Bezahlen   ·   "+Euro.Show(ready.Cost):"Bezahlen",()=>{
            if(App.Act(V.PayPreorders(ready),true)){if(App.Sound)App.Audio.Delivery();RefreshCart();}
        },true,ready.Block=="",size:18,control:"Vorbestellung bezahlen",
            advice:!any?"Noch liegt keine Vorbestellung an der Ausgabe. Das Postfach meldet die Ankunft.":ready.Block!=""?ready.Block:"Du bezahlst jetzt. Danach startest du hier die Abholung.");
    }
    void SupplyBoardView(){
        T("LIEFERANT",145,245,200,14,Fade);
        T("ABTEILUNGEN",352,245,280,14,Fade);
        T("STAND",640,245,196,14,Fade);
        T("NACHSCHUB",806,245,206,14,Fade,false,false,true);
        int y=262;
        foreach(var row in V.SupplyBoard()){
            var from=row.Supplier;
            // A supplier with an offer opens its first reduced department, otherwise its first one.
            var first=row.Deal is {} deal&&deal.From<=F.Day?V.LeadingKinds(deal).DefaultIfEmpty(from.Kinds[0]).First():from.Kinds[0];
            RowCard(new(125,y,901,46),"Lieferant "+from.Key,()=>{supplyBoard=false;storeGroup=(int)first+1;storePage=0;},
                tip:$"Zeigt die Abteilung {first} im Katalog.");
            T(from.Name,145,y+23,200,17,Ink,false,true);
            T(from.Range,352,y+23,280,15,Fade);
            T(row.Status,640,y+23,196,16,row.Gap!=null||row.Snow?Rust:Green);
            T(SupplyBoardNext(row),806,y+23,206,16,Ink,false,false,true);
            y+=52;
        }
        T("ANGEBOTE",127,640,300,14,Fade);
        Hint(SupplyBoardOffers(),127,661,890,Ink,16,20);
        T("UNTERWEGS",127,706,300,14,Fade);
        if(SupplyBoardDocked() is {Length:>0} docked)T("Heute früh geliefert: "+docked,437,706,580,14,Fade,false,false,true);
        T(SupplyBoardRoad(),127,727,890,16,Ink);
        Hint("Schnee hält jede Lieferung einen Tag auf. Ab der zweiten Jahreszeit hat in jeder Jahreszeit ein Lieferant für einige Tage einen Engpass, das Postfach kündigt ihn zwei Tage vorher an. Angebotstage dauern drei Tage, vor dem Sortimentswechsel räumen die Gärtnereien zwei Tage lang.",127,752,890,Fade,15,19);
    }
    void PlantFromShelf(string key){
        if(V.InStore(key)<1){App.Tell("Erst die Ware am Haus abladen.");return;}
        App.SwitchTool("build");
        App.Bays=App.DepthRows=1;App.Fine=App.PlanTurn=0;
        if(Valley.Potted(key)){App.Plan="pot";App.PotKey=key;}
        else{App.Plan="apple";App.Sapling=key;}
        App.GoHome();App.RefreshSite();
    }
    void StoreReceipt(CollectOrder? order,bool active,Action<string> select){
        var route=haul!;
        bool paid=order!=null;
        // BP-065.23 · A return travels the other way: from the house store to the market, and the money comes at the end.
        bool giving=order?.Leg==CargoLeg.Back;
        var receipt=order?.Lines.ToArray()??checkout!.Lines;
        int pages=Math.Max(1,(receipt.Length+3)/4);
        basketPage=Math.Min(basketPage,pages-1);
        T(giving?"RÜCKGABE   /   ZUM MARKT":paid?"BEZAHLT   /   ABHOLUNG":"WARENKORB",1062,188,234,16,Green);
        Button(1301,170,69,36,"‹",()=>basketPage--,
            blocked:(basketPage>0)?null:"Du bist am Anfang der Liste.");
        Button(1381,170,69,36,"›",()=>basketPage++,
            blocked:(basketPage+1<pages)?null:"Es gibt keine weiteren Einträge.");
        int y=225;
        foreach(var l in receipt.Skip(4*basketPage).Take(4)){
            if(y>225)DrawLine(new(1068,y-3),new(1442,y-3),new Color(Edge,.34f),1);
            var ink=RowFace(new(1060,y,390,37),"Position "+l.Key,()=>select(l.Key),l.Key==product);
            T($"{l.Units} × {Valley.RangeGoods[l.Key].Name}",1074,y+19,246,16,ink);
            if(!giving)T(Euro.Show(l.Price),1311,y+19,128,16,ink,false,true,true);
            y+=42;
        }
        if(receipt.Length==0)Hint("Wähle links einen Artikel aus und setze ihn mit der gewünschten Stückzahl auf deine Liste.",1062,258,379,Fade,18,24);
        if(paid){
            T(giving?$"{order!.Total()-order.Delivered-order.OnBoard} im Lager   ·   {order.OnBoard} unterwegs   ·   {order.Delivered} abgegeben":
                $"{order!.Total()-order.Delivered-order.OnBoard} bereit   ·   {order.OnBoard} unterwegs   ·   {order.Delivered} am Hof",1061,417,388,17,Green,false,true);
        }else{
            T($"{Metric(checkout!.Grams/1000d)} kg   ·   {Metric(checkout.Millilitres/1000d)} l   ·   {Euro.Show(checkout.Cost)}",1061,417,389,20,Green,false,true);
        }
        if(active){
            var person=S.People[order!.Carrier];
            T(person.Name+"   /   "+Valley.Label(person.Jobs[0].Tool),1061,472,389,18,Ink);
            Hint(giving?order.OnBoard>0?"Beim Stoppen wird die aktuelle Ladung noch am Markt abgegeben.":"Ein Stopp lässt die Ware im Hauslager.":
                order.OnBoard>0?"Beim Stoppen wird die aktuelle Ladung noch bis ans Haus gebracht.":"Ein Stopp lässt die Ware bezahlt am Markt.",1061,523,385,Fade,17,23);
            Button(1061,613,388,45,"Tour verfolgen",()=>{App.Open("");View.Track(person);},true);
            CancelButton(1061,676,388,45,"Weitere Wege stoppen",()=>{V.Cancel(person==V.Helper);App.Act(Bloom.Result.Yes(V.Message));RefreshCart();},control:"Einkauf stoppen",
                advice:giving?order.OnBoard>0?"Die aktuelle Ladung wird noch abgegeben. Der Rest bleibt im Hauslager.":"Die Ware bleibt im Hauslager. Du kannst die Rückgabe später fortsetzen oder an der Ausgabe beenden.":
                    order.OnBoard>0?"Die aktuelle Ladung kommt noch ans Haus. Der Rest bleibt bezahlt am Markt.":"Die Ware bleibt bezahlt am Markt. Du kannst die Abholung später neu starten.");
            return;
        }
        ChoiceButton(1061,447,182,41,"Selbst abholen",()=>{staffPickup=false;RefreshCart();},!staffPickup,size:16);
        ChoiceButton(1254,447,195,41,"Mira beauftragen",()=>{staffPickup=true;RefreshCart();},staffPickup,size:16);
        string capacity=route.Capacity switch{Valley.HandLimit=>"Hand",Valley.BasketLimit=>"Korb",_=>"Schubkarre"};
        T($"{capacity}    ·    {route.Capacity} Stück   /   {route.Kg} kg   /   {route.Litres} l",1061,516,391,16,Ink);
        if(route.Loads.Length>0){
            T($"{route.Loads.Length} Wege   ·   {Metric(route.Metres)} m   ·   ca. {Math.Ceiling(route.Minutes)} Min.",1061,545,390,17,Green);
            var load=route.Loads[0];
            T($"Erste Ladung   {load.Units} Stück   ·   {Metric(load.Grams/1000d)} kg",1061,574,390,16,Ink);
        }
        if(!paid){
            // Am Auslöser: Kosten und Rest in der Kasse, Wirkung, Sperre und der konkrete Ausweg.
            var brief=PayBrief(checkout!);
            Brief("Fachmarkt bezahlen",brief);
            // Bis zu sechs Zeilen stehen frei über den beiden Schaltflächen.
            BriefLines(brief with{For=null},1061,602,388,15,18);
            if(deliverySite==0)Button(1061,716,388,40,"Liste speichern & Route ansehen",()=>{
                if(!App.Act(V.SaveBasket(shoppingList)))return;
                ProjectTour(0,false);
            },false,shoppingList.Count>0,size:17,control:"Einkaufsroute",
                advice:shoppingList.Count==0?"Lege zuerst Artikel auf die Liste.":"Liste sichern, im Markt selbst abholen und erst an der Kasse zahlen.");
            else T(orderReserve>0?$"Rücklage für den Materialkauf   ·   {Euro.Show(orderReserve)}":"Für den Regalweg im Bauplan „Marktroute“ wählen.",1061,736,388,15,Fade);
            FaceButton(unlisted?FaceRole.Secondary:FaceRole.Confirm,new(1061,764,388,46),"Direkt bestellen   ·   "+Euro.Show(checkout!.Cost),()=>{
                if(App.Act(V.Checkout(checkout),true)){if(App.Sound)App.Audio.Delivery();RefreshCart();}
            },false,checkout.Block=="",18,"Fachmarkt bezahlen",checkout.Block!=""?checkout.Block:"Du bezahlst jetzt. Abholung und Transport folgen separat.");
        }else if(staffPickup&&!V.Shift){
            Hint(route.Block!=""?route.Block:$"Noch {4-S.Trips} Wege in Miras Schicht. Rest bleibt im Markt.",1061,612,386,Ink,17,22);
            bool afford=F.Money>=Valley.ShiftCost;
            Brief("Schicht buchen",new(For:"Mira · heute bis zu vier Marktwege",
                Cost:Euro.Show(Valley.ShiftCost)+(afford?"   ·   danach "+Euro.Show(F.Money-Valley.ShiftCost):""),
                Needs:afford?null:$"Kasse {Euro.Show(F.Money)}   ·   es fehlen {Euro.Show(Valley.ShiftCost-F.Money)}",
                Way:afford?null:"Selbst abholen kostet nichts. Oder zuerst Ernte verkaufen."));
            ConfirmButton(1061,688,388,48,"Mira buchen   ·   "+Euro.Show(Valley.ShiftCost),()=>{
                if(App.Act(V.Hire(),true))RefreshCart();
            },
                blocked:afford?null:$"Es fehlen {Bloom.Euro.Show(Valley.ShiftCost-F.Money)}. Prüfe die Hofkasse.",control:"Schicht buchen");
        }else{
            Hint(route.Block!=""?route.Block:giving?"Das Geld kommt bei der Abgabe am Markt. Beenden kannst du die Rückgabe an der Ausgabe.":
                staffPickup?$"Noch {4-S.Trips} Wege in Miras Schicht. Rest bleibt im Markt.":"Erst nach Entladung am Ziel ist die Ware nutzbar.",1061,612,386,Ink,17,22);
            if(route.Loads.Length>1)SwitchButton(1061,665,388,38,"Nur eine Fahrt",()=>oneLoad=!oneLoad,oneLoad,size:16,control:"Teilabholung",
                advice:oneLoad?"Es wird nur die erste Ladung geholt. Der Rest bleibt bezahlt am Markt.":"Alle Ladungen werden nacheinander geholt.");
            Button(1061,718,388,48,giving?"Rückgabe fortsetzen":"Abholung starten",()=>{
                if(App.Act(V.CollectGoods(staffPickup,!oneLoad),true)){
                    App.Open("");View.Track(staffPickup?V.Helper:V.Player);
                }
            },true,route.Block=="",control:"Abholung starten",advice:route.Block!=""?route.Block:giving?"Die Ware geht vom Hauslager zum Markt.":"Ware wird erst am Ziel nutzbar.");
        }
        T(V.JourneyName(order?.Leg??checkout!.Leg,order?.Yard??checkout!.Yard),1061,paid?796:828,385,15,Fade);
    }
}
