using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    int hallTab,rackCount=1,cartPage,cartTarget;  // ↳ Legt hallTab, rackCount, cartPage, cartTarget vom Typ int an
    string useItem="";  // ↳ Initialisiert useItem mit ""
    string rackKey="pea",compareRack="";  // ↳ Legt rackKey, compareRack vom Typ string an
    bool singleJourney;  // ↳ Legt singleJourney vom Typ bool an
    // BP-065.23 · An der Ausgabe die Waren und Mengen für den Rückweg festlegen.
    bool returnDesk;  // ↳ Legt returnDesk vom Typ bool an
    int returnPage;  // ↳ Legt returnPage vom Typ int an
    readonly Dictionary<string,int> returnPick=[];  // ↳ Initialisiert returnPick mit []
    (int Rev,Cell At,Cell? Next,bool Busy,string Picks,SupplyOffer? Offer,HaulEstimate? Path)? returnDraft;  // ↳ Legt returnDraft vom Typ (int Rev,Cell At,Cell? Next,bool Busy… an
    Valley? walkSession;  // ↳ Legt walkSession vom Typ Valley? an
    static readonly string[] hallSteps=["Wagen","Regal","Kasse","Ausgabe","Route"];  // ↳ Initialisiert hallSteps mit ["Wagen","Regal","Kasse","Ausgabe","Route"…
    bool Walking=>V.Player.Next!=null||V.Player.Jobs.Count>0;  // ↳ Walking liefert V.Player.Next!=null||V.Player.Jobs.Count>0
    void BeginVisit(){  // ↳ Definiert die Aktion BeginVisit
        if(walkSession==V)return;  // ↳ Beendet den Aufruf, falls walkSession==V
        walkSession=V;cartPage=cartTarget=0;rackCount=1;rackKey="pea";compareRack="";  // ↳ Setzt walkSession auf V
        editLimit=null;singleJourney=false;splitTour=false;tourPhase=V.Cart?.NextOnly??false;  // ↳ Setzt editLimit auf null
        cartTarget=V.Cart?.Yard??0;routeCache=null;markStop=null;  // ↳ Setzt cartTarget auf V.Cart?.Yard oder ersatzweise 0
        guideTour=false;useItem="";  // ↳ Setzt guideTour auf false
        returnDesk=false;returnPage=0;returnPick.Clear();returnDraft=null;  // ↳ Setzt returnDesk auf false
    }  // ↳ Ende von BeginVisit
    void EnterHall(string key="",int yard=0){  // ↳ Definiert die Aktion EnterHall
        BeginVisit();  // ↳ Ruft BeginVisit auf
        App.Open("hall");  // ↳ Ruft App.Open mit "hall" auf
        if(yard!=0)cartTarget=yard;  // ↳ Setzt cartTarget auf yard, falls yard!=0
        if(key!=""){ShowBay(key);return;}  // ↳ Führt den Zweig aus, wenn key!=""
        if(V.PendingPurchase!=null){SelectHall(3);return;}  // ↳ Führt den Zweig aus, wenn V.PendingPurchase!=null
        if(ShoppingNow||V.Cart!=null&&V.ShoppingTarget(cartTarget,tourPhase).Count!=0){ShowTour();return;}  // ↳ Führt den Zweig aus, wenn ShoppingNow||V.Cart!=null&&V…
        if(V.Cart!=null){SelectHall(V.Player.At==V.Hall.Checkout?2:1);return;}  // ↳ Führt den Zweig aus, wenn V.Cart!=null
        SelectHall(0);  // ↳ Ruft SelectHall mit 0 auf
        if(!Walking&&V.Player.At!=V.Hall.Service)WalkShop(V.Hall.Service);  // ↳ Ruft WalkShop mit V.Hall.Service auf, falls !Walking&&V.Player.At!=V.Hall.Service
    }  // ↳ Ende von EnterHall
    void WalkShop(Cell goal){  // ↳ Definiert die Aktion WalkShop
        if(!App.Act(V.Order("walk",goal)))return;  // ↳ Beendet den Aufruf, falls !App.Act(V.Order("walk",goal))
        if(View.Ego)return;  // ↳ In der Ego-Ansicht folgt der Blick dem Weg aus den Augen der Hofperson (BP-100.07).
        View.Track(V.Player);View.Distance=10;View.Pitch=1.03f;View.Yaw=-V.Hall.Turn*Mathf.Pi*.5f;  // ↳ Ruft View.Track mit V.Player auf
    }  // ↳ Ende von WalkShop
    void SelectHall(int tab){  // ↳ Definiert die Aktion SelectHall
        dockSeed=null;  // ↳ Wer die Hallenseite selbst wechselt, verlässt die Vorauswahl des Saatplans.
        courierOrder=null;editLimit=null;hallTab=tab;cartPage=0;markStop=null;  // ↳ Setzt editLimit auf null
        if(tab==4){ShowTour();return;}  // ↳ Führt den Zweig aus, wenn tab==4
        var point=tab switch{0=>V.Hall.Service,1=>V.Hall.Bay(rackKey).Access,2=>V.Hall.Checkout,_=>V.Hall.Dock};  // ↳ Initialisiert point mit den passenden Fall für tab
        View.ShelfView(point);  // ↳ Ruft View.ShelfView mit point auf
        View.Centre.Mark(V.Hall,point,tab==1?Valley.RangeGoods[rackKey].Name:hallSteps[tab]);  // ↳ Ruft View.Centre.Mark auf
    }  // ↳ Ende von SelectHall
    void ShowBay(string key){  // ↳ Definiert die Aktion ShowBay
        rackKey=key;  // ↳ Setzt rackKey auf key
        var needed=V.ShoppingTarget(cartTarget,tourPhase).FirstOrDefault(l=>l.Key==key)?.Units;  // ↳ Initialisiert needed mit V.ShoppingTarget(cartTarget,tourPhase)…
        rackCount=Math.Clamp((needed??1)-V.InCart(key),1,Valley.RangeGoods[key].Shelf);  // ↳ Setzt rackCount auf den begrenzten Wert aus ((needed??1)-V.InCart(key),1,Valley…
        SelectHall(1);  // ↳ Ruft SelectHall mit 1 auf
    }  // ↳ Ende von ShowBay
    internal void MarketObject(Cell c,bool inspect=false){  // ↳ Definiert die Aktion MarketObject
        BeginVisit();  // ↳ Ruft BeginVisit auf
        receivingView=false;  // ↳ Ein direkt angeklicktes Regal öffnet wieder die reguläre Objektseite.
        var h=V.Hall;var q=h.Local(c);  // ↳ Initialisiert h mit V.Hall
        if(App.Panel!="hall"){App.Open("hall");hallTab=0;}  // ↳ Führt den Zweig aus, wenn App.Panel!="hall"
        if(h.Bay(c) is {} bay)ShowBay(bay.Product);  // ↳ Ruft ShowBay mit bay.Product auf, falls h.Bay(c) is {} bay
        else if(c==h.Carts||c==h.Service)SelectHall(0);  // ↳ Sonst gilt die Bedingung c==h.Carts||c==h.Service
        else if(c==h.Counter||c==h.Checkout||c==h.World(45,5))SelectHall(2);  // ↳ Sonst gilt die Bedingung c==h.Counter||c==h.Checkout||c==h.World(45…
        else if(q is {X:>=42 and <=44,Z:>=8 and <=10})SelectHall(3);  // ↳ Sonst gilt die Bedingung q is {X:>=42 and <=44,Z:>=8 and <=10}
        else if(q.X==43&&q.Z is 1 or 2){  // ↳ Sonst gilt die Bedingung q.X==43&&q.Z is 1 or 2
            SelectHall(0);  // ↳ Ruft SelectHall mit 0 auf
            if(!inspect&&!Walking)WalkShop(h.Indoors(V.Player.At)?h.World(41,1):h.Service);  // ↳ Ruft WalkShop auf, falls !inspect&&!Walking
        }else if(!V.Map.Free(c)){  // ↳ Ende von Bedingung q.X==43&&q.Z is 1 or 2
            App.Tell("Hier stehen Wände oder Lagerregale. Den Gang vor dem Regal auswählen.");return;  // ↳ Ruft App.Tell auf
        }else if(inspect)View.ShelfView(c);  // ↳ Ende von Bedingung !V.Map.Free(c)
        else if(!Walking)WalkShop(c);  // ↳ Sonst gilt die Bedingung !Walking
        else App.Tell("Noch unterwegs. Bei Bedarf den Weg im Arbeitsplan stoppen.");  // ↳ Führt den Alternativzweig aus
    }  // ↳ Ende von MarketObject
    bool receivingView;  // ↳ Nur ein bewusster Wechsel vom Lieferplan führt in die Lageransicht.
    internal void OpenReceiving(){  // ↳ Richtet die Ansicht auf den rückwärtigen Gang, ohne eine Fahrt zu starten.
        App.Open("hall");receivingView=true;View.Centre.Mark(V.Hall,null,"");  // ↳ Die Einkaufsliste bleibt als unbestätigter Entwurf im Katalog.
        if(View.Ego)return;  // ↳ Die Ego-Ansicht behält Ort und Blick, auch keine halbe Drehung (BP-100.07).
        View.ShelfView(V.Hall.World(46,8));View.Distance=6.1f;View.Pitch=.91f;View.Yaw+=Mathf.Pi;  // ↳ Gegenüber der Trennwand bleiben Annahme und Lager gleichzeitig im Bild.
    }  // ↳ Ende des Kamerawechsels.
    void ReceivingPanel(){  // ↳ Die Anzeige unterscheidet die tatsächlichen Liefervorgänge von der Einräumbewegung.
        Side("Fachmarkt   /   "+S.Village,"Wareneingang",577);  // ↳ Ein schmaler Streifen lässt die Lagerarbeit sichtbar.
        var key=CentreView.ReceivingSupplier(V);  // ↳ Anzeige und Person beziehen sich auf denselben Lieferanten.
        T("Heute geliefert",Left,237,Span,18,Green,false,true);  // ↳ Nur die eingelaufenen Wagen zählen.
        int y=269;  // ↳ Bis zu sieben echte Lieferanten passen untereinander.
        foreach(var source in V.Deliveries){  // ↳ Keine Prognose und keine Bestellungen für morgen einblenden.
            bool active=source.Key==key;  // ↳ Auch ohne Farberkennung steht ein Pfeil vor dem aktuellen Namen.
            T((active?"→ ":"")+source.Name,Left,y,Span,17,active?Green:Ink,false,active);y+=26;  // ↳ Namen und aktive Zuordnung bleiben erhalten.
        }  // ↳ Ende der Lieferliste.
        if(y==269)T("Bisher keine Lieferung",Left,y,Span,17,Ink);  // ↳ Nach einem Tageswechsel kann die Liste leer werden.
        Hint(key==null?"Einräumen an Liefertagen von 7 bis 10.30 Uhr.":"Der Pfeil zeigt, welche Lieferung gerade eingeräumt wird.",Left,460,Span,Green,16,20);  // ↳ Erklärt auch die Zeit außerhalb der Schicht.
        Hint("Die Ware zählt schon bei der Ankunft. Vorbestellungen liegen gesondert an der Ausgabe.",Left,522,Span,Ink,16,20);  // ↳ Keine zusätzliche Wartezeit für den Hof.
        Button(Left,616,Span,44,"Zurück zum Lieferplan",()=>{  // ↳ Die Rückkehr öffnet keine zweite Bestellung.
            App.Open("shop");shopping=true;SelectStorePane(StorePane.Supply);RefreshCart();  // ↳ Rechnet nach verstrichener Zeit die Vorschau zum neuen Tagespreis.
        },size:17,control:"Zurück zum Lieferplan");  // ↳ Ein stabiler Zugriff für die Bedienprobe.
    }  // ↳ Ende der Lageransicht.
    void HallPanel(){  // ↳ Definiert die Aktion HallPanel
        BeginVisit();  // ↳ Ruft BeginVisit auf
        if(receivingView){ReceivingPanel();return;}  // ↳ Keine verdeckten Schaltflächen der übrigen Hallenwege.
        if(cartTarget!=0&&V.By(cartTarget)?.Kind!="yard"){cartTarget=0;tourPhase=false;}  // ↳ Führt den Zweig aus, wenn cartTarget!=0&&V.By(cartTarget)?.Kind!…
        var cart=V.Cart;  // ↳ Initialisiert cart mit V.Cart
        bool atHall=V.Hall.Indoors(V.Player.At);  // ↳ Initialisiert atHall mit V.Hall.Indoors(V.Player.At)
        Side("Fachmarkt   /   "+S.Village,hallTab switch{0=>"Willkommen",1=>"Am Regal",2=>"Einkauf",4=>"Einkaufsroute",_=>"Warenausgabe"},577);  // ↳ Ruft Side auf
        int x=Left;  // ↳ Initialisiert x mit Left
        for(int i=0;i<hallSteps.Length;i++){  // ↳ Wiederholt den Schritt, solange i<hallSteps.Length
            int tab=i,width=i==3?77:i==0?66:62;  // ↳ Legt tab, width vom Typ int an
            TabButton(x,220,width,35,hallSteps[i],()=>SelectHall(tab),tab==hallTab,size:15,control:"Gang "+tab,  // ↳ Ruft TabButton auf
                advice:i==4?"Liste, Weg und Gewicht prüfen. Auf Wunsch mehrere Regale in einem Gang besuchen.":null);  // ↳ Übergibt i==4?"Liste, Weg und Gewicht prüfen. Auf…
            x+=width+4;  // ↳ Ergänzt x um width+4
        }  // ↳ Ende von Zählschleife
        if(editLimit!=null&&cart!=null&&!Walking){CartLimitPanel();return;}  // ↳ Führt den Zweig aus, wenn editLimit!=null&&cart!=null&&!Walking
        if(hallTab==0){  // ↳ Führt den Zweig aus, wenn hallTab==0
            bool withList=V.ShoppingTarget(cartTarget,tourPhase).Count>0;  // ↳ Initialisiert withList mit V.ShoppingTarget(cartTarget,tourPhase)…
            var best=withList?V.SuggestedCart(cartTarget,tourPhase):null;  // ↳ Initialisiert best mit je nach withList entweder V.SuggestedCart… oder null
            T(withList?best==null?"Liste auf mehrere Wagen aufteilen":"Für die Liste reicht ein "+best:"Kostenlos ausleihen   ·   nur im Markt",Left,279,Span,17,Green);  // ↳ Ruft T auf
            int y=305;  // ↳ Initialisiert y mit 305
            foreach(var size in Enum.GetValues<CartSize>()){  // ↳ Verarbeitet jedes size aus Enum.GetValues<CartSize>()
                var q=Valley.LoadOf(size,cart?.Lines??[]);  // ↳ Initialisiert q mit Valley.LoadOf(size,cart?.Lines??[])
                ChoiceButton(Left,y,Span,41,$"{size}    ·    {q.MaxKg} kg   /   {q.MaxLitres} l",()=>{  // ↳ Ruft ChoiceButton auf
                    if(!App.Act(V.TakeCart(size)))return;  // ↳ Beendet den Aufruf, falls !App.Act(V.TakeCart(size))
                    if(withList&&guideTour)ShowTour();else ShowBay(rackKey);  // ↳ Ruft ShowTour auf, falls withList&&guideTour
                },cart?.Size==size,V.Player.At==V.Hall.Service&&!Walking&&q.Fits,size:17,control:"Wagen "+size,  // ↳ Ende von anonyme Funktion
                    advice:Walking?"Warte, bis die Person am Ziel ist.":V.Player.At!=V.Hall.Service?"Gehe zuerst zur Wagenstation.":!q.Fits?"Gewicht oder Volumen zu groß. Stelle Ware zurück oder wähle einen größeren Wagen.":"Kostenlose Leihe im Markt. Keine Änderung der Tragkraft am Hof.");  // ↳ Übergibt Walking?"Warte, bis die Person am Ziel ist…
                y+=49;  // ↳ Ergänzt y um 49
            }  // ↳ Ende von Schleife über Enum.GetValues<CartSize>()
            if(V.Player.At!=V.Hall.Service||Walking)  // ↳ Bietet „Zur Wagenstation“ als Aktion an, falls V.Player.At!=V.Hall.Service||Walking
                Button(Left,508,Span,42,Walking?"Zur laufenden Arbeit":"Zur Wagenstation gehen",()=>{  // ↳ Bietet „Zur Wagenstation“ als Aktion an
                    if(Walking)View.Track(V.Player);else WalkShop(V.Hall.Service);  // ↳ Ruft View.Track mit V.Player auf, falls Walking
                },true,control:"Zur Wagenstation");  // ↳ Ende von anonyme Funktion
            else if(cart!=null)  // ↳ Sonst gilt die Bedingung cart!=null
                Button(Left,508,Span,42,"Leeren Wagen zurückgeben",()=>App.Act(V.TakeCart(null)),false,cart.Lines.Count==0,advice:"Stelle alle Waren zurück oder bezahle an der Kasse.");  // ↳ Bietet „Leeren Wagen zurückgeben“ als Aktion an
            else T("Wähle jetzt einen Korb oder Wagen.",Left,527,Span,17,Ink);  // ↳ Führt den Alternativzweig aus
            Hint(Walking?(App.Paused?"Pausiert. Oben mit 1× weitergehen.":"Die Türen öffnen auf dem Weg automatisch. Erst an der Station einen Wagen nehmen."):  // ↳ Ruft Hint auf
                "Regal anklicken, einpacken und an der Kasse bezahlen. Dein Wagen bleibt beim Verlassen im Markt.",Left,574,Span,Fade,16,19);  // ↳ Ergänzt die Argumente von Hint
        }else if(hallTab==1)RackPanel(atHall);  // ↳ Ende von Bedingung hallTab==0
        else if(hallTab==2)TillPanel();  // ↳ Sonst gilt die Bedingung hallTab==2
        else if(hallTab==4)TourPanel();  // ↳ Sonst gilt die Bedingung hallTab==4
        else DockPanel();  // ↳ Führt den Alternativzweig aus
        Button(Left,644,169,35,"Katalog & Suche",()=>{OpenStore(pane:StorePane.Articles);product=rackKey;storeQty=shoppingList.Find(l=>l.Key==product)?.Units??1;},size:15,control:"Regalsuche");  // ↳ Öffnet die Artikelsuche am gewählten Regal auch während einer Abholung.
        Button(Left+177,644,170,35,Walking?"Person folgen":"Haus ansehen",()=>{  // ↳ Ruft Button auf
            if(Walking)View.Track(V.Player);else{App.Open("");App.GoHome();}  // ↳ Ruft View.Track mit V.Player auf, falls Walking
        },size:16);  // ↳ Ende von anonyme Funktion
    }  // ↳ Ende von HallPanel
    (Valley Farm,ShoppingCart Cart,int Day,int Calendar,int Length,string Key,int Units,string Take,string Back)? rackState;  // ↳ Hof, Warenkorb, Kalender, Menge und beide Sperren bestimmen die Regalvorschau.
    (decimal Total,decimal? Add,decimal? Back) rackPrices;  // ↳ Speichert ausschließlich die angezeigten Beträge bis zur nächsten Änderung.
    void RackPanel(bool atHall){  // ↳ Definiert die Aktion RackPanel
        var product=Valley.RangeGoods[rackKey];var slot=V.Hall.Bay(rackKey);  // ↳ Initialisiert product mit Valley.RangeGoods[rackKey]
        int stock=V.OnDisplay(rackKey);  // ↳ Initialisiert stock mit V.OnDisplay(rackKey)
        Icon(ProductIcon(product),Left+24,296,44);  // ↳ Ruft Icon auf
        T(product.Name,Left+57,282,Span-58,21,Ink,false,true);  // ↳ Ruft T auf
        T($"Gang {slot.Run+1:00}   ·   {product.Kind}   ·   {stock} vorrätig",Left+57,310,Span-58,16,Green);  // ↳ Ruft T auf
        string why=V.ShelfBlock(rackKey,rackCount),backWhy=V.ShelfBlock(rackKey,rackCount,true);  // ↳ Einpacken und Zurückstellen können unabhängig voneinander möglich sein.
        string measures=$"{Metric(product.Grams*rackCount/1000d)} kg · {Metric(product.Millilitres*rackCount/1000d)} l";  // ↳ Das Gewicht und Volumen gelten weiterhin für die ausgewählte Menge.
        string takeTip=why,backTip=backWhy;  // ↳ Eine gesperrte Handlung behält den Grund aus dem Fachsystem.
        if(atHall&&V.Cart is {} cart&&(why==""||backWhy=="")){  // ↳ Beim Betrachten ohne Wagen bleibt die bisherige Warenbeschreibung sichtbar.
            var state=(V,cart,F.Day,F.Calendar,F.Options.Length,rackKey,rackCount,why,backWhy);  // ↳ Änderungen an der Wagenfüllung erzeugen im Spiel einen neuen Wagenstand.
            if(rackState!=state){rackPrices=V.RackChanges(rackKey,rackCount);rackState=state;}  // ↳ Ein unbewegter Blick aufs Regal berechnet den Warenkorb nicht in jedem Bild erneut.
            string Row(int y,string action,decimal? change,string reason,string help){  // ↳ Getrennte Spalten halten die Geldbeträge auch bei größerer Schrift lesbar.
                T(action,Left,y,116,15,Ink,false,true);  // ↳ Beide Richtungen stehen in der Reihenfolge der Knöpfe untereinander.
                if(change is not {} delta){T("nicht möglich",Left+121,y,Span-121,15,Fade);return reason;}  // ↳ Keine Preisauskunft für eine gesperrte Richtung.
                decimal total=rackPrices.Total+delta;string difference=Cash(delta),end="→ "+Euro.Show(total);  // ↳ Das Vorzeichen bezeichnet die Änderung, der Pfeil den vollständigen neuen Wagenpreis.
                bool over=total>Math.Min(cart.Limit??F.Money,F.Money);  // ↳ Eine mögliche Entnahme garantiert noch keine ausreichende Kasse.
                T(difference,Left+118,y,102,15,Ink,false,false,true);  // ↳ Die Differenz enthält alle Cent der Mengenstaffel und des Angebots.
                T(end,Left+222,y,Span-222,15,over?Rust:Green,false,true,true);  // ↳ Rechts steht der neue Gesamtbetrag einschließlich anderer Artikel.
                return $"Wagen {difference} {end}. "+(over?"Über Budget. ":"")+help+" "+product.Use;  // ↳ Dieselben Werte und der bisherige Verwendungszweck bleiben über den Knopf zugänglich.
            }  // ↳ Ende einer Vergleichszeile.
            takeTip=Row(338,"Einpacken",rackPrices.Add,why,"Reservierung am Regal. Zahlung erst an der Kasse.");  // ↳ Eine weitere Packung kann den Preis der bereits gewählten Packungen ändern.
            backTip=Row(361,"Zurück",rackPrices.Back,backWhy,"Gibt die Menge am Regal wieder zum Verkauf frei.");  // ↳ Auch die Rücknahme kann eine Mengenstufe verlassen.
            T(measures,Left,437,158,15,Ink);  // ↳ Trennt das Gewicht der ausgewählten Menge vom aktuellen Wagenpreis.
            T("Wagen "+Euro.Show(rackPrices.Total),Left+160,437,Span-160,15,Green,false,true,true);  // ↳ Bezugsbetrag vor beiden möglichen Änderungen.
        }else{  // ↳ Ohne mögliche Änderung bleibt die unverbindliche Preisauskunft für die gewählte Menge erhalten.
            Hint(product.Use,Left,338,Span,Fade,15,17);  // ↳ Zeigt die Warenerklärung beim ersten Blick und bei gesperrtem Regal.
            T($"{measures} · {Euro.Show(V.ShelfPrice(rackKey,rackCount))}",Left,437,Span,18,Green);  // ↳ Der reine Mengenpreis gilt ohne weitere Wagenpositionen.
        }  // ↳ Ende der Preisanzeige.
        RangeField("hall.count","Stück",Left,378,Span,rackCount,1,product.Shelf,n=>rackCount=n);  // ↳ Ruft RangeField auf
        if(!atHall||V.Cart==null){  // ↳ Führt den Zweig aus, wenn !atHall||V.Cart==null
            Button(Left,461,Span,40,V.Cart==null?"Wagen am Eingang holen":"Zum Markt gehen",()=>{  // ↳ Ruft Button auf
                SelectHall(0);if(!Walking&&V.Player.At!=V.Hall.Service)WalkShop(V.Hall.Service);  // ↳ Ruft SelectHall mit 0 auf
            },  // ↳ Ende von anonyme Funktion
                blocked:(!Walking)?null:"Die Figur ist beschäftigt. Prüfe den Arbeitsplan.",primary:true);  // ↳ Übergibt (!Walking)?null:"Die Figur ist beschäftigt…
        }else{  // ↳ Ende von Bedingung !atHall||V.Cart==null
            Button(Left,461,168,40,"Einpacken",()=>Fetch(false),true,why=="",control:"Einpacken",advice:takeTip);  // ↳ Erläutert die Wirkung auf den Wagen vor dem Gang zum Regal.
            Button(Left+177,461,170,40,"Zurückstellen",()=>Fetch(true),false,backWhy=="",size:16,control:"Rückgabe",advice:backTip);  // ↳ Dieselbe Sperre gilt für den Knopf und die zugehörige Preiszeile.
        }  // ↳ Ende von Alternativzweig
        Hint(RackStatus(),Left,522,Span,why!=""?Rust:Fade,15,17);  // ↳ Ruft Hint auf
        if(compareRack!=""&&compareRack!=rackKey){  // ↳ Führt den Zweig aus, wenn compareRack!=""&&compareRack!=rackKey
            var other=Valley.RangeGoods[compareRack];  // ↳ Initialisiert other mit Valley.RangeGoods[compareRack]
            T($"Vergleich   {other.Name}   ·   {Euro.Show(V.ShelfPrice(compareRack,1))} / Stk."+(V.Off(compareRack)>0?"   ·   "+V.OfferTag(compareRack):""),Left,569,Span,16,Ink);  // ↳ Ruft T auf
        }else T(RackPrice(),Left,569,Span,16,Ink);  // ↳ Ende von Bedingung compareRack!=""&&compareRack!…
        string? need=V.ShoppingTarget(cartTarget,tourPhase).FirstOrDefault(l=>V.InCart(l.Key)<l.Units)?.Key;  // ↳ Initialisiert need mit V.ShoppingTarget(cartTarget,tourPhase)…
        SwitchButton(Left,590,129,39,compareRack==rackKey?"Lösen":"Vergleichen",()=>compareRack=compareRack==rackKey?"":rackKey,compareRack==rackKey,size:15);  // ↳ Ruft SwitchButton auf
        Button(Left+136,590,211,39,need==null?"Wagen & Kasse":"Liste   ›   "+Valley.RangeGoods[need].Name,()=>{  // ↳ Bietet „Liste weiter“ als Aktion an
            if(need==null)SelectHall(2);else ShowBay(need);  // ↳ Ruft SelectHall mit 2 auf, falls need==null
        },size:16,control:"Liste weiter");  // ↳ Ende von anonyme Funktion
        void Fetch(bool back){  // ↳ Definiert die lokale Funktion Fetch
            if(App.Act(V.FetchItem(rackKey,rackCount,back)))View.Track(V.Player);  // ↳ Ruft View.Track mit V.Player auf, falls App.Act(V.FetchItem(rackKey,rackCount…
        }  // ↳ Ende von Fetch
    }  // ↳ Ende von RackPanel
    // The price line of the rack. On offer days it names the end of the offer and the list price.
    internal string RackPrice()=>V.Off(rackKey)>0?  // ↳ RackPrice liefert je nach V.Off(rackKey)>0 entweder $"{V.OfferNote… oder $"Einzelpreis…
        $"{V.OfferNote(rackKey)}   ·   {Euro.Show(V.ShelfPrice(rackKey,1))} statt {Euro.Show(V.ListPrice(rackKey,1))}":  // ↳ Ergänzt die Deklaration von RackPrice
        $"Einzelpreis   {Euro.Show(V.ShelfPrice(rackKey,1))}    ·    {V.InCart(rackKey)} im Wagen";  // ↳ Ergänzt die Deklaration von RackPrice
    // The line below the rack buttons: the reason for a block, a villager on the way or the next delivery.
    internal string RackStatus(){  // ↳ Definiert RackStatus mit Rückgabetyp string
        string why=V.ShelfBlock(rackKey,rackCount);  // ↳ Initialisiert why mit V.ShelfBlock(rackKey,rackCount)
        if(why!="")return why;  // ↳ Liefert why, falls why!=""
        // Someone from the village is heading for this rack. With little stock the first one there gets the pack.
        if(V.ShopperFor(rackKey) is {} rival)return $"{rival.Name} ist auf dem Weg zu diesem Regal. Wer zuerst dort ist, bekommt die Packung.";  // ↳ Liefert $"{rival.Name} ist auf dem Weg zu diesem…, falls V.ShopperFor(rackKey) is {} rival
        // A rack that lacks packs says when the supplier fills it again.
        string restock=V.RestockNote(rackKey);  // ↳ Initialisiert restock mit V.RestockNote(rackKey)
        return restock!=""?$"Im Wagen {V.InCart(rackKey)} · am Hof {V.InStore(rackKey)}. {restock}":  // ↳ Liefert je nach restock!="" entweder $"Im Wagen {V… oder $"Im Wagen {V…
            $"Im Wagen {V.InCart(rackKey)} · am Hof {V.InStore(rackKey)} · Zahlung erst an der Kasse.";  // ↳ Vervollständigt den Rückgabewert von RackStatus
    }  // ↳ Ende von RackStatus
    // The line at the single till in words. Empty while the farm neither waits nor keeps anyone waiting.
    internal string TillLineNote(){  // ↳ Definiert TillLineNote mit Rückgabetyp string
        var line=V.TillLine;int place=V.TillPlace(0);  // ↳ Initialisiert line mit V.TillLine
        if(place>0)return $"Platz {place+1} in der Schlange · {S.People[line[place-1]].Name} ist vor dir. Du rückst automatisch auf.";  // ↳ Liefert $"Platz {place+1} in der Schlange · {S…, falls place>0
        if(place==0&&line.Count>1)return $"{S.People[line[1]].Name} wartet hinter dir und geht nach einer Weile ohne Einkauf.";  // ↳ Liefert $"{S.People[line[1]].Name} wartet hinter…, falls place==0&&line.Count>1
        if(place<0&&line.Count==1)return $"{S.People[line[0]].Name} bezahlt gerade. Mit Ware stellst du dich hinten an.";  // ↳ Liefert $"{S.People[line[0]].Name} bezahlt gerade.…, falls place<0&&line.Count==1
        if(place<0&&line.Count>1)return $"{line.Count} Kunden stehen an der Kasse an. Mit Ware stellst du dich hinten an.";  // ↳ Liefert $"{line.Count} Kunden stehen an der Kasse…, falls place<0&&line.Count>1
        return "";  // ↳ Liefert ""
    }  // ↳ Ende von TillLineNote
    void TillPanel(){  // ↳ Definiert die Aktion TillPanel
        var cart=V.Cart;  // ↳ Initialisiert cart mit V.Cart
        var q=V.TillQuote(cartTarget);  // ↳ Initialisiert q mit V.TillQuote(cartTarget)
        T(cart!=null?$"{cart.Size}   ·   {q.Lines.Sum(l=>l.Units)} Stück":"Dein Wagen ist leer",Left,279,Span,20,Ink,false,true);  // ↳ Ruft T auf
        if(V.Cart is {} c){  // ↳ Führt den Zweig aus, wenn V.Cart is {} c
            var load=Valley.LoadOf(c.Size,c.Lines);  // ↳ Initialisiert load mit Valley.LoadOf(c.Size,c.Lines)
            T($"{Metric(q.Grams/1000d)} / {load.MaxKg} kg    ·    {Metric(q.Millilitres/1000d)} / {load.MaxLitres} l",Left,306,Span,16,Green);  // ↳ Ruft T auf
        }  // ↳ Ende von Bedingung V.Cart is {} c
        LinesPanel(q.Lines,325);  // ↳ Ruft LinesPanel auf
        var sites=S.Sites.Where(b=>b.Kind=="yard").ToList();  // ↳ Initialisiert sites mit eine Liste aus S.Sites.Where(b=>b.Kind=="yard")
        if(sites.Count>0)Choice("hall.target",Left,455,Span,["Zum Hauslager",..sites.Select(b=>b.Spec.Name+" "+b.Id)],  // ↳ Ruft Choice auf, falls sites.Count>0
            1+sites.FindIndex(b=>b.Id==cartTarget),i=>{cartTarget=i==0?0:sites[i-1].Id;tourPhase=false;},"Nur passende Materialien direkt zur Baustelle liefern.");  // ↳ Übergibt 1+sites.FindIndex(b=>b.Id==cartTarget)
        else T("Ziel    ·    Hauslager",Left,472,Span,16,Fade);  // ↳ Führt den Alternativzweig aus
        T($"{Euro.Show(q.Cost)}    ·    Rest {Euro.Show(F.Money-q.Cost)}",Left,517,cart==null?Span:232,16,Ink);  // ↳ Ruft T auf
        if(cart!=null)SwitchButton(Left+237,499,110,33,cart.Limit is {} cap?Euro.Show(cap):"Limit",ChooseLimit,cart.Limit!=null,!Walking,size:14,control:"Kassenlimit",advice:Walking?"Beende den Weg zuerst.":"Betrag für den Wagen festlegen oder lösen.");  // ↳ Ruft SwitchButton auf, falls cart!=null
        bool here=V.Player.At==V.Hall.Checkout&&!Walking;  // ↳ Initialisiert here mit V.Player.At==V.Hall.Checkout&&!Walking
        string line=TillLineNote();  // ↳ Initialisiert line mit TillLineNote()
        bool waiting=V.TillPlace(0)>0;  // ↳ Initialisiert waiting mit V.TillPlace(0)>0
        Hint(waiting?line:Walking?"Noch unterwegs. Bezahlen erst an der Kasse.":q.Block!=""?q.Block:line!=""?line:  // ↳ Ruft Hint auf
            "Die bezahlte Ware wartet an der Ausgabe. Transport ist ein eigener Schritt.",Left,544,Span,q.Block!=""&&!waiting?Rust:Fade,15,18);  // ↳ Ergänzt die Argumente von Hint
        if(q.Lines.Length==0)Button(Left,590,Span,41,"Zu den Regalen",()=>SelectHall(1),true);  // ↳ Bietet „Zu den Regalen“ als Aktion an, falls q.Lines.Length==0
        else if(waiting)CancelButton(Left,590,Span,41,"Schlange verlassen",()=>{  // ↳ Sonst gilt die Bedingung waiting
            V.Cancel();App.Act(Result.Yes("Du hast die Schlange verlassen. Deine Ware bleibt im Wagen."));  // ↳ Ruft V.Cancel auf
        },control:"Schlange verlassen",advice:"Gibt deinen Platz frei. Du kannst dich später wieder anstellen.");  // ↳ Ende von anonyme Funktion
        else if(!here)Button(Left,590,Span,41,"Zur Kasse gehen",()=>WalkShop(V.Hall.Checkout),true,!Walking,control:"Kassenweg",advice:Walking?"Die Person ist noch unterwegs.":  // ↳ Sonst gilt die Bedingung !here
            V.TillLine.Count>0?"Zur Kasse gehen. Du stellst dich hinten an und bezahlst erst nach deiner Bestätigung.":"Zur Kasse gehen. Du bezahlst erst nach deiner Bestätigung.");  // ↳ Verknüpft die Teilausdrücke mit >
        else ConfirmButton(Left,590,Span,41,"Bezahlen   ·   "+Euro.Show(q.Cost),()=>{  // ↳ Führt den Alternativzweig aus
            if(!App.Act(V.PayAtTill(q),true))return;  // ↳ Beendet den Aufruf, falls !App.Act(V.PayAtTill(q),true)
            if(App.Sound)App.Audio.Delivery();  // ↳ Ruft App.Audio.Delivery auf, falls App.Sound
            SelectHall(3);  // ↳ Ruft SelectHall mit 3 auf
        },true,q.Block=="",control:"An der Kasse bezahlen",advice:q.Block!=""?q.Block:"Bucht den angezeigten Betrag und legt die Ware an der Ausgabe bereit.");  // ↳ Ende von anonyme Funktion
    }  // ↳ Ende von TillPanel
    internal static (int Ready,int Moving,int Done) DockAmounts(CollectOrder o,ReceiptLine line){  // ↳ Dieselben Belegabschnitte wie bei Verladung und Wareneingang lesen.
        int Count(int start,int n)=>n==0?0:o.Slice(start,n).Where(x=>x.Line==line).Sum(x=>x.Count);  // ↳ Auch eine nur teilweise abgeholte Position aufteilen.
        int done=Count(0,o.Delivered),moving=Count(o.Delivered,o.OnBoard);  // ↳ Bereits entladene und aktuell getragene Stücke auseinanderhalten.
        return (line.Units-done-moving,moving,done);  // ↳ Nur der Rest dieser Position wartet an der Ausgabe.
    }  // ↳ Ende der Mengenanzeige.
    internal string PickupNote(CollectOrder o){  // ↳ Bei einer laufenden Abholung nur die tatsächlich zugeteilte Fahrt beziffern.
        var carrier=S.People[o.Carrier];  // ↳ Den aktuellen Träger aus dem Auftrag übernehmen.
        int now=o.OnBoard>0?o.OnBoard:carrier.Jobs[0].Units;  // ↳ Vor dem Verladen gilt die bestätigte Menge des Abholauftrags.
        int left=o.Total()-o.Delivered-now;  // ↳ Die erste oder laufende Fahrt nicht noch einmal zum Rest zählen.
        string next=left==0?"":o.Repeat&&(o.Carrier==0||S.Trips<4)?$" Rest {left} · Weiterfahrt geplant.":$" Rest {left} an der Ausgabe.";  // ↳ Keine Folgefahrt über Miras Schichtgrenze hinaus versprechen.
        if(o.Slot is {} slot)return $"Mira · {now} Stück · {slot.Label()} · bezahlt."+next;  // ↳ Auch nach dem Laden bleiben Termin und wartender Rest sichtbar.
        if(o.Courier)return $"Mira · {now} Stück · Einzelfahrt bezahlt ({Euro.Show(Valley.CourierFee)})."+next;  // ↳ Den gesonderten Lieferpreis vom schon bezahlten Warenwert trennen.
        string who=o.Carrier==0?"Du holst":carrier.Name+" holt";  // ↳ Die Zuständigkeit nach einer Übergabe oder einem Neustart neu anzeigen.
        return $"{who} {now} Stück."+next+(o.OnBoard==0?" Vor Verladung wechselbar.":"");  // ↳ Die Zuständigkeit lässt sich nur vor dem Verladen ändern.
    }  // ↳ Ende der Fahrtauskunft.
    void LinesPanel(IReadOnlyList<ReceiptLine> lines,int y){  // ↳ Definiert die Aktion LinesPanel
        int pages=Math.Max(1,(lines.Count+2)/3);  // ↳ Initialisiert pages mit den größeren Wert aus (1,(lines.Count+2)/3)
        cartPage=Math.Clamp(cartPage,0,pages-1);  // ↳ Setzt cartPage auf den begrenzten Wert aus (cartPage,0,pages-1)
        var pickup=hallTab==3&&V.PendingPurchase is {FromShop:true} paid?paid:null;  // ↳ Rückgaben, Hoftransporte und unbezahlte Wagen behalten ihre eigene Ansicht.
        int width=pages>1?289:Span;  // ↳ Den Platz für das Blättern auf jeder Seite gleich lassen.
        int col=Left+width-144;  // ↳ Drei feste Mengenspalten neben dem Artikelnamen.
        if(pickup!=null){  // ↳ Erst ab der Bezahlung gibt es einen verbindlichen Beleg.
            T("Artikel",Left,y+5,120,14,Fade);  // ↳ Die Artikel bleiben in der Reihenfolge des Belegs.
            T("Bereit",col,y+5,48,14,Ink,true);  // ↳ Diese Menge steht an der Rampe.
            T("Fahrt",col+48,y+5,48,14,Ink,true);  // ↳ Diese Menge ist verladen.
            T("Ziel",col+96,y+5,48,14,Green,true);  // ↳ Diese Menge ist bereits am Ziel entladen.
            y+=18;  // ↳ Die erste Zeile beginnt unter den Spaltenköpfen.
        }  // ↳ Ende der Kopfzeile.
        foreach(var l in lines.Skip(cartPage*3).Take(3)){  // ↳ Verarbeitet jedes l aus lines.Skip(cartPage*3).Take(3)
            if(pickup!=null){  // ↳ Gemischte Bestellungen dürfen keine bereits entladenen Stücke als offen zeigen.
                var (ready,moving,done)=DockAmounts(pickup,l);  // ↳ Bei jedem Bild nach der aktuellen Ladung aufteilen.
                string article=$"{l.Units} × {Valley.RangeGoods[l.Key].Name}";  // ↳ Die ursprüngliche Kaufmenge bleibt sichtbar.
                bool marked=done<l.Units&&dockSeed is {} pick&&pick.Order==pickup&&pick.Key==l.Key&&ReferenceEquals(pick.Plan,V.Diary.Sowing);  // ↳ Nur die offene Position des aktuellen Saatwunsches hervorheben.
                ChoiceButton(Left,y,width-148,33,article,()=>ShowBay(l.Key),selected:marked,size:15,control:"Wagenposten "+l.Key,  // ↳ Der direkte Weg zum Regal bleibt erhalten.
                    advice:$"{article} · {Euro.Show(l.Price)} bezahlt. {ready} bereit, {moving} unterwegs, {done} entladen. Zum Regal.");  // ↳ Ganzer Artikelname und Positionspreis bleiben abrufbar.
                T(ready.ToString(),col,y+17,48,16,Ink,true);  // ↳ Wartende Stücke dieser Ware.
                T(moving.ToString(),col+48,y+17,48,16,Ink,true);  // ↳ Nur die aktuelle Ladung dieser Ware.
                T(done.ToString(),col+96,y+17,48,16,Green,true);  // ↳ Entladene Stücke dieser Ware.
                y+=37;continue;  // ↳ Auch drei Artikel passen über die Gesamtzeile.
            }  // ↳ Ende der bezahlten Position.
            bool delivered=hallTab==3&&V.PendingPurchase==null;  // ↳ Initialisiert delivered mit hallTab==3&&V.PendingPurchase==null
            // Hoftransporte und Rückgaben erzeugen keinen eigenen Kaufpreis.
            ChoiceButton(Left,y,width,35,$"{l.Units} × {Valley.RangeGoods[l.Key].Name}"+(l.Price==0?"":"     "+Euro.Show(l.Price)),()=>{  // ↳ Ruft ChoiceButton auf
                if(delivered)useItem=l.Key;else ShowBay(l.Key);  // ↳ Setzt useItem auf l.Key, falls delivered
            },delivered&&l.Key==useItem,size:15,control:"Wagenposten "+l.Key,advice:delivered?"Zeigt die Verwendung der Ware am Hof.":"Zeigt das Regal im Markt.");  // ↳ Ende von anonyme Funktion
            y+=40;  // ↳ Ergänzt y um 40
        }  // ↳ Ende von Schleife über lines.Skip(cartPage*3).Take…
        if(pages>1){  // ↳ Führt den Zweig aus, wenn pages>1
            Button(Left+296,325,51,35,"‹",()=>cartPage--,  // ↳ Bietet „‹“ als Aktion an
                blocked:(cartPage>0)?null:"Du bist am Anfang der Liste.");  // ↳ Übergibt (cartPage>0)?null:"Du bist am Anfang der…
            T($"{cartPage+1}/{pages}",Left+296,383,51,15,Ink,true);  // ↳ Ruft T auf
            Button(Left+296,405,51,35,"›",()=>cartPage++,  // ↳ Bietet „›“ als Aktion an
                blocked:(cartPage+1<pages)?null:"Es gibt keine weiteren Einträge.");  // ↳ Übergibt (cartPage+1<pages)?null:"Es gibt keine…
        }  // ↳ Ende von Bedingung pages>1
    }  // ↳ Ende von LinesPanel
    CollectOrder? courierOrder;  // ↳ Der Entwurf gehört nur zu dieser noch nicht verladenen Bestellung.
    CourierSlot courierSlot;  // ↳ Die bloße Wahl ist keine Buchung und reserviert noch keine Aushilfe.
    int courierDelivered,courierMinutes;  // ↳ Erneut prüfen, wenn zwischenzeitlich eine andere Fahrt ankommt.
    static readonly int[] courierStarts=[0,540,780,1020];  // ↳ Zuerst die bisherige Sofortfahrt, dann drei Lieferfenster am heutigen Tag.
    static readonly string[] courierHours=courierStarts.Select(t=>new CourierSlot(1,t,1).Label()).ToArray();  // ↳ Einheitliche Uhrzeiten vor und nach der Freigabe.
    string[] courierSizes=[];  // ↳ Nur tragbare Mengen anbieten.
    string courierCargo="";  // ↳ Ladung aus der tatsächlich vereinbarten Reihenfolge.
    Result courierCheck;  // ↳ Angebot der im selben Bild sichtbaren Fahrt.
    (CollectOrder Order,int Revision,CourierSlot Slot,decimal Money,bool Past)? courierStamp;  // ↳ Die Wegsuche nur bei Änderungen wiederholen.
    void CourierPanel(CollectOrder order,int maximum){  // ↳ Macht eine kostenpflichtige Teilzustellung an der Warenausgabe ausdrücklich wählbar.
        var slot=courierSlot;int delivered=order.Delivered;  // ↳ Bindet die Bestätigung an genau die sichtbare Fahrt.
        var key=(order,V.Revision,slot,F.Money,slot.Start>0&&F.Minutes>slot.Start);  // ↳ Am Fensterbeginn kann die Wahl auch ohne andere Hofänderung verfallen.
        if(courierStamp!=key){  // ↳ Beim Wechsel von Zeit oder Menge Preise und Wege neu prüfen.
            courierStamp=key;courierCheck=V.QuoteCourier(order,delivered,slot,out courierMinutes);  // ↳ Nur die fachliche Prüfung bestimmt die Freigabe.
            courierCargo=string.Join(" · ",order.Slice(delivered,slot.Units).Select(l=>$"{l.Count} × {Valley.RangeGoods[l.Line.Key].Name}"));  // ↳ Die Bestellung wird in ihrer ursprünglichen Reihenfolge geteilt.
        }  // ↳ Ende der Wegprüfung.
        T("Mira · eine Fahrt heute",Left,282,Span,20,Ink,false,true);  // ↳ Keine gebuchte Schicht und keine weitere automatische Fahrt.
        T("Lieferfenster",Left,324,184,16,Fade);T("Ladung",Left+198,324,Span-198,16,Fade);  // ↳ Zeit und Umfang werden unabhängig gewählt.
        Choice("courier.start",Left,343,188,courierHours,Array.IndexOf(courierStarts,slot.Start),i=>courierSlot=courierSlot with{Start=courierStarts[i]},  // ↳ Sofort oder ein späterer Start am heutigen Tag.
            "Mira ist ab der Buchung reserviert. Das Laden beginnt zu Beginn des Fensters. Die Ankunft hängt vom Weg ab.");  // ↳ Keine garantierte Ankunft bei späteren Änderungen vortäuschen.
        if(courierSizes.Length!=maximum)courierSizes=Enumerable.Range(1,maximum).Select(n=>$"{n} Stück").ToArray();  // ↳ Die volle Handladung bleibt die Vorgabe.
        Choice("courier.units",Left+198,343,Span-198,courierSizes,slot.Units-1,i=>courierSlot=courierSlot with{Units=i+1},  // ↳ Auch eine Teilmenge kostet eine vollständige Fahrt.
            "Die ersten Stücke laut Ausgabe. Den Rest später selbst abholen oder gesondert zustellen lassen.");  // ↳ Den Unterschied zur automatischen Weiterfahrt erklären.
        T(courierCargo,Left,409,Span,16,Ink,false,true);  // ↳ Den Anfang des Ladungsverzeichnisses anzeigen.
        T($"An der Ausgabe bleiben {order.Total()-delivered-slot.Units} Stück",Left,437,Span,16,Ink);  // ↳ Keine weitere Fahrt wird stillschweigend gebucht.
        if(courierCheck.Ok){  // ↳ Nur gültige Fahrten erhalten eine Zeitprognose.
            T($"Ab Verladung ca. {courierMinutes} Min.",Left,475,Span,17,Green);  // ↳ Anfahrt von der Ausgabe und Entladung sind enthalten.
            Hint("Mira ist ab Buchung belegt. Die Fahrt lässt sich nicht abbrechen.",Left,507,Span,Fade,16,20);  // ↳ Die Reservierung und Zahlung erfolgen sofort.
        }else Hint(courierCheck.Message,Left,475,Span,Rust,16,20);  // ↳ Abgelaufene Fenster und fehlende Mittel direkt erläutern.
        Button(Left,551,Span,42,$"Zustellen · {Euro.Show(Valley.CourierFee)}",()=>{  // ↳ Nur dieser zweite Klick darf kostenpflichtig werden.
            if(courierOrder!=order||courierSlot!=slot||courierDelivered!=delivered){App.Tell("Prüfe die geänderte Fahrt erneut.");return;}  // ↳ Keine Bestätigung aus einem alten Bild übernehmen.
            if(App.Act(V.BookCourier(order,delivered,slot),true)){courierOrder=null;View.Track(V.Helper);}  // ↳ Der Kern prüft auch den neuen Zeitpunkt und die noch freie Menge.
        },primary:true,blocked:courierCheck.Ok?null:courierCheck.Message,size:17,control:"Zustellung buchen",advice:courierCargo);  // ↳ Vollständige Ladung auch bei langen Artikelnamen lesbar lassen.
        Button(Left,600,Span,37,"Zur Ausgabe",()=>courierOrder=null,size:16,control:"Zustellung abbrechen");  // ↳ Vorher jederzeit kostenfrei zur Selbstabholung zurück.
    }  // ↳ Ende der freiwilligen Fahrtauswahl.
    void DockPanel(){  // ↳ Definiert die Aktion DockPanel
        var o=V.PendingPurchase;  // ↳ Initialisiert o mit V.PendingPurchase
        if(o==null){  // ↳ Führt den Zweig aus, wenn o==null
            if(returnDesk){ReturnPanel();return;}  // ↳ Führt den Zweig aus, wenn returnDesk
            if(S.Retail?.LastSlip is {} r){  // ↳ Führt den Zweig aus, wenn S.Retail?.LastSlip is {} r
                T($"Letzter Beleg   ·   Tag {r.Day}    ·    {Euro.Show(r.Lines.Sum(l=>l.Price))}",Left,286,Span,19,Ink);  // ↳ Ruft T auf
                if(!r.Lines.Any(l=>l.Key==useItem))useItem=r.Lines[0].Key;  // ↳ Setzt useItem auf r.Lines[0].Key, falls !r.Lines.Any(l=>l.Key==useItem)
                LinesPanel(r.Lines,325);  // ↳ Ruft LinesPanel auf
                var use=Valley.RangeGoods[useItem];  // ↳ Initialisiert use mit Valley.RangeGoods[useItem]
                var back=V.Returnables();  // ↳ Initialisiert back mit V.Returnables()
                if(back.Count>0){  // ↳ Führt den Zweig aus, wenn back.Count>0
                    T($"Rückgabe unbenutzter Vorräte bis Tag {back[0].Until}",Left,466,Span,15,Green);  // ↳ Ruft T auf
                    Button(Left,481,Span,41,"Ware zurückgeben",()=>{returnDesk=true;returnPage=0;returnPick.Clear();returnDraft=null;},size:17,control:"Rückgabe",  // ↳ Bietet „Ware zurückgeben“ als Aktion an
                        advice:$"Saatgut, Gläser, Kompost und Futter gehen binnen {Valley.ReturnDays} Tagen zum bezahlten Preis zurück.");  // ↳ Übergibt $"Saatgut, Gläser, Kompost und Futter…
                }else Hint((r.Returned?"Ein Teil dieses Einkaufs ging an den Fachmarkt zurück. ":"")+"Entladen · "+use.Name+" · "+use.Use,Left,460,Span,Green,15,17);  // ↳ Ende von Bedingung back.Count>0
                Button(Left,534,Span,43,"Beleg als neue Liste öffnen",()=>{  // ↳ Bietet „Beleg als neue Liste öffnen“ als Aktion an
                    var key=useItem;OpenStore(pane:StorePane.Basket);  // ↳ Behält die am Schalter ausgewählte Belegposition beim Fensterwechsel.
                    shoppingList=r.Lines.Select(l=>new BasketLine(l.Key,l.Units)).ToList();  // ↳ Überträgt ausschließlich die Positionen dieses Belegs in den Entwurf.
                    int index=shoppingList.FindIndex(l=>l.Key==key);  // ↳ Dieselbe Position kann auf einer anderen Warenkorbseite stehen.
                    if(index>=0){product=key;storeQty=shoppingList[index].Units;basketPage=index/4;}  // ↳ Zeigt den gewählten Artikel mit seiner Belegmenge.
                    RefreshCart();  // ↳ Berechnet das heutige Angebot ohne erneute Bestellung.
                },control:"Nachbestellen");  // ↳ Ende von anonyme Funktion
                if(V.By(r.Yard) is {Kind:"yard"} yard)  // ↳ Bietet „Zur Baustelle“ als Aktion an, falls V.By(r.Yard) is {Kind:"yard"} yard
                    Button(Left,585,Span,42,"Zur Baustelle",()=>App.Inspect(yard.Id,true),true);  // ↳ Bietet „Zur Baustelle“ als Aktion an
                else SupplyLink(useItem,Left,585,Span);  // ↳ Führt den Alternativzweig aus
            }else Hint("Hier werden bezahlte Einkäufe verladen. Nimm dir zuerst einen Wagen am Eingang.",Left,303,Span,Fade);  // ↳ Ende von Bedingung S.Retail?.LastSlip is {} r
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung o==null
        int n=V.CourierUnits;  // ↳ Ein belegter Träger oder ein Rücktransport erlaubt keine zweite Zustellung.
        if(courierOrder==o&&o.Delivered==courierDelivered&&courierSlot.Day==F.Day&&courierSlot.Units<=n){CourierPanel(o,n);return;}  // ↳ Einen fremden oder erledigten Entwurf nicht auf den Rest übertragen.
        courierOrder=null;  // ↳ Die Ausgabe bleibt bei geänderter Belegung erreichbar.
        bool giving=o.Leg==CargoLeg.Back;  // ↳ Initialisiert giving mit o.Leg==CargoLeg.Back
        T(V.JourneyName(o.Leg,o.Yard),Left,281,Span,19,Ink,false,true);  // ↳ Ruft T auf
        T(giving?$"Rückgabe · Tag {o.Day} · "+(o.OnBoard>0?Euro.Show(V.RefundOnBoard)+" bei Abgabe":"Geld bei Abgabe"):  // ↳ Ruft T auf
            o.FromShop?$"Bezahlt   ·   Tag {o.Day}   ·   {Euro.Show(o.Lines.Sum(l=>l.Price))}":$"Hoftransport   ·   Tag {o.Day}",Left,310,Span,16,Green);  // ↳ Nur Einkäufe sind bereits bezahlt, ein interner Transport kostet keinen Kaufpreis.
        LinesPanel(o.Lines,325);  // ↳ Ruft LinesPanel auf
        T($"{o.Total()-o.Delivered-o.OnBoard} bereit   ·   {o.OnBoard} unterwegs   ·   {o.Delivered} {(giving?"abgegeben":"entladen")}",Left,469,Span,16,Ink);  // ↳ Ruft T auf
        int delivered=o.Delivered;  // ↳ Initialisiert delivered mit o.Delivered
        if(o.Carrier>=0){  // ↳ Führt den Zweig aus, wenn o.Carrier>=0
            int who=o.Carrier,onBoard=o.OnBoard;  // ↳ Legt who, onBoard vom Typ int an
            string name=who==0?"Du":V.Helper.Name;  // ↳ Initialisiert name mit je nach who==0 entweder "Du" oder V.Helper.Name
            bool waiting=onBoard==0;  // ↳ Initialisiert waiting mit onBoard==0
            Hint(o.FromShop?PickupNote(o):  // ↳ Die laufende Abholung mit Träger, Stückzahl und verbleibender Menge erklären.
                waiting?name+" · Bis zur Verladung kann die Fahrt neu zugeteilt werden.":  // ↳ Ergänzt die Argumente von Hint
                name+(o.Repeat?" · Weitere Fahrten folgen automatisch.":giving?" · Die Ladung wird noch abgegeben. Der Rest wartet im Hauslager.":" · Die Ladung wird noch entladen. Der Rest wartet hier."),  // ↳ Verknüpft die Teilausdrücke mit +
                Left,501,Span,Fade,16,19);  // ↳ Übergibt Left
            bool last=o.FromShop&&!waiting&&delivered+onBoard==o.Total();  // ↳ Erst nach der Verladung des ganzen Einkaufs entfällt auch bei automatischer Wiederholung jede weitere Abholung.
            Button(Left,553,Span,39,last?"Letzte Ladung unterwegs":waiting&&!o.Courier?giving?"Rückgabe freigeben":"Abholung freigeben":"Weitere Fahrten stoppen",  // ↳ Vor dem Verladen bleibt der Wechsel möglich.
                ()=>App.Act(V.PausePickup(o,delivered,who,onBoard)),  // ↳ Den aktuellen Abholstand beim Anhalten erneut prüfen.
                blocked:last?"Alles ist verladen. Es folgt keine weitere Fahrt.":!o.Courier&&(waiting||o.Repeat)?null:giving?"Die laufende Ladung wird noch abgegeben.":"Die laufende Ladung wird noch entladen.",  // ↳ Keine wirkungslose Pause nach der letzten Verladung anbieten.
                size:16,control:"Fahrten pausieren");  // ↳ Übergibt 16
            Button(Left,598,Span,35,"Zum Transport",()=>View.Track(S.People[who]),true,size:16);  // ↳ Bietet „Zum Transport“ als Aktion an
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung o.Carrier>=0
        var route=CachedRoute(o);  // ↳ Initialisiert route mit CachedRoute(o)
        var mira=V.Shift&&S.Trips<4&&V.Helper.Jobs.Count==0&&V.Helper.Next==null?CachedRoute(o,true):null;  // ↳ Kein zusätzlicher Weg für die bezahlte Einzelfahrt oder eine belegte Schicht.
        int need=mira is {Block:""}?mira.Loads.Length:0,freeTrips=4-S.Trips;  // ↳ Bedarf für alle Restpositionen und mögliche Wege der Schicht trennen.
        bool multiple=route.Block==""&&route.Loads.Length>1||need>1&&freeTrips>1;  // ↳ Auch mit eigenem Karren muss sich Miras erste Handladung einzeln wählen lassen.
        if(route.Block!="")Hint(route.Block,Left,498,Span,Rust,15,18);  // ↳ Ruft Hint auf, falls route.Block!=""
        else{  // ↳ Führt den Alternativzweig aus
            var load=route.Loads[0];  // ↳ Initialisiert load mit route.Loads[0]
            T($"{Many(route.Loads.Length,"Fahrt","Fahrten")} · {Metric(route.Metres)} m · ca. {Math.Ceiling(route.Minutes)} Min.",Left,497,Span,16,Green);  // ↳ Nach einer Teilabholung auch eine einzelne verbleibende Fahrt korrekt benennen.
            T($"Zuerst {load.Units} Stk.   {Metric(load.Grams/1000d)} / {route.Kg} kg   {Metric(load.Millilitres/1000d)} / {route.Litres} l",Left,520,Span,16,Fade);  // ↳ Ruft T auf
        }  // ↳ Ende von Alternativzweig
        SwitchButton(Left,543,168,37,singleJourney?"Nur eine Fahrt":"Alle Fahrten",()=>singleJourney=!singleJourney,  // ↳ Ruft SwitchButton auf
            blocked:multiple?null:"Kein weiterer Weg zur Auswahl.",on:singleJourney,size:16);  // ↳ Den Schalter nur für eine echte Folgefahrt freigeben.
        if(giving)CancelButton(Left+177,543,170,37,"Rückgabe beenden",()=>App.Act(V.EndTransfer()),size:16,control:"Rückgabe beenden",  // ↳ Ruft CancelButton auf, falls giving
            advice:"Die restlichen Wege entfallen. Was noch im Hauslager liegt, bleibt dort und kann später wieder zurückgehen.");  // ↳ Übergibt "Die restlichen Wege entfallen. Was noch…
        else Button(Left+177,543,170,37,"Transport planen",()=>OpenPickupPlan(o),size:16,  // ↳ Übernimmt den gemerkten Saatposten bei diesem Hallenkauf.
            advice:dockSeed?.Order==o?"Öffnet den bezahlten Einkauf. Über die Saat gelangst du zur Aussaat und zum Bedarf.":null);  // ↳ Die Warenübergabe braucht eine eigene Bestätigung.
        if(n>0)Button(Left+172,590,175,42,"Mira · 3,50 €  ›",()=>{  // ↳ Zuerst das Lieferfenster mit der möglichen Handladung anzeigen.
            courierOrder=o;courierDelivered=delivered;courierSlot=new(F.Day,0,n);courierStamp=null;  // ↳ Nur eine ausdrückliche Bestätigung reserviert die Fahrt.
        },size:15,control:"Einzellieferung",advice:"Menge und Lieferfenster wählen. Jede bestätigte Fahrt kostet 3,50 €.");  // ↳ Bei Geldmangel erklärt die nächste Ansicht die gesperrte Buchung.
        else if(V.Shift){  // ↳ Sonst gilt die Bedingung V.Shift
            int trips=singleJourney?1:Math.Min(freeTrips,need);  // ↳ Nur die tatsächlich beauftragbaren Wege anzeigen.
            string label=need==0?"Mira · belegt":$"Mira · {Many(trips,"Fahrt","Fahrten")}";  // ↳ Die Anzahl passt auch bei schmaler Seitenleiste in die bisherige Schaltfläche.
            string note=need==0?mira?.Block??"Kein Weg in dieser Schicht frei.":  // ↳ Eine fehlende Verbindung mit dem Grund aus der Vorschau erklären.
                $"{Many(need,"Fahrt","Fahrten")} für den Rest · {Many(freeTrips,"Weg","Wege")} frei. "+  // ↳ Den gesamten Bedarf auch bei einer Einzelfahrt nennen.
                (giving?"Zum Markt bringen.":"In der Schicht abholen.")+(trips<need?" Ein Teil bleibt am Abholort.":"");  // ↳ Bei knappem Schichtkontingent auf die Restmenge hinweisen.
            Button(Left+172,590,175,42,label,()=>{  // ↳ Die vorhandene Schaltfläche und ihren Fokus beibehalten.
                if(App.Act(V.AssignPickup(o,delivered,true,!singleJourney),true))View.Track(V.Helper);  // ↳ Erst nach ausdrücklichem Auftrag die aktuelle Schicht verwenden.
            },enabled:need>0,size:15,control:"Mira ab Rampe",advice:note);  // ↳ Keine Fahrt bei ungültiger Vorschau anbieten.
        }  // ↳ Ende von Bedingung V.Shift
        Button(Left,590,n>0||V.Shift?165:Span,42,!giving?"Selbst verladen":n>0||V.Shift?"Selbst bringen":"Selbst zurückbringen",()=>{  // ↳ Bietet „Ab Rampe“ als Aktion an
            if(App.Act(V.AssignPickup(o,delivered,false,!singleJourney),true))View.Track(V.Player);  // ↳ Ruft View.Track mit V.Player auf, falls App.Act(V.AssignPickup(o,delivered,false…
        },true,route.Block=="",size:17,control:"Ab Rampe",advice:route.Block!=""?route.Block:giving?"Arbeitszeit für den Weg zum Hauslager, die Verladung und den Weg zum Markt einplanen.":  // ↳ Ende von anonyme Funktion
            "Arbeitszeit für Hinweg, Verladung, Heimweg und Entladung einplanen.");  // ↳ Ergänzt die Argumente von Button
    }  // ↳ Ende von DockPanel
    // BP-065.23 · Die Ausgabe liest die gültigen Belege und fragt die Erstattung beim Kern ab.
    void SetReturn(string key,int units){  // ↳ Definiert die Aktion SetReturn
        if(units<=0)returnPick.Remove(key);else returnPick[key]=units;  // ↳ Entfernt key aus returnPick, falls units<=0
    }  // ↳ Ende von SetReturn
    (SupplyOffer? Offer,HaulEstimate? Path) ReturnDraft(IReadOnlyList<ReturnRow> rows){  // ↳ Definiert ReturnDraft mit Rückgabetyp (SupplyOffer? Offer,HaulEstimate? Path)
        var picks=rows.Where(r=>returnPick.GetValueOrDefault(r.Key)>0).Select(r=>new BasketLine(r.Key,returnPick[r.Key])).ToList();  // ↳ Initialisiert picks mit eine Liste aus rows.Where(r=>returnPick.GetValueOrDefault…
        string sign=string.Join("|",picks.Select(l=>l.Key+":"+l.Units));  // ↳ Initialisiert sign mit string.Join("|",picks.Select(l=>l.Key+":"…
        if(returnDraft is {} d&&d.Rev==V.Revision&&d.At==V.Player.At&&d.Next==V.Player.Next&&d.Busy==Walking&&d.Picks==sign)return (d.Offer,d.Path);  // ↳ Liefert (d.Offer,d.Path), falls returnDraft is {} d&&d.Rev==V…
        var offer=picks.Count==0?null:V.QuoteReturn(picks);  // ↳ Initialisiert offer mit je nach picks.Count==0 entweder null oder V.QuoteReturn…
        var path=offer is {Block:""}?V.EstimateHaul(offer,false):null;  // ↳ Initialisiert path mit je nach offer is {Block:""} entweder V.EstimateHaul… oder null
        returnDraft=(V.Revision,V.Player.At,V.Player.Next,Walking,sign,offer,path);  // ↳ Setzt returnDraft auf (V.Revision,V.Player.At,V.Player.Next…
        return (offer,path);  // ↳ Liefert (offer,path)
    }  // ↳ Ende von ReturnDraft
    internal string[] ReturnLines()=>[..V.Returnables().Select(r=>$"{Valley.RangeGoods[r.Key].Name} · {returnPick.GetValueOrDefault(r.Key)} von {r.Units} · bis Tag {r.Until}")];  // ↳ ReturnLines liefert [..V.Returnables().Select(r=>$"{Valley…
    internal bool ReturnDeskOpen=>returnDesk&&hallTab==3&&App.Panel=="hall";  // ↳ ReturnDeskOpen liefert returnDesk&&hallTab==3&&App.Panel=="hall"
    void ReturnPanel(){  // ↳ Definiert die Aktion ReturnPanel
        var rows=V.Returnables();  // ↳ Initialisiert rows mit V.Returnables()
        T("Rückgabe an den Markt",Left,283,258,19,Ink,false,true);  // ↳ Zeichnet den Text „Rückgabe an den Markt“
        Button(Left+267,261,80,30,"Beleg",()=>returnDesk=false,size:15,control:"Rückgabe schließen",advice:"Zurück zum letzten Beleg.");  // ↳ Bietet „Beleg“ als Aktion an
        Hint($"Unbenutzte Vorräte nimmt der Markt {Valley.ReturnDays} Tage lang zum bezahlten Preis zurück.",Left,311,Span,Fade,15,17);  // ↳ Ruft Hint auf
        foreach(string gone in returnPick.Keys.Where(k=>!rows.Any(r=>r.Key==k)).ToArray())returnPick.Remove(gone);  // ↳ Verarbeitet jedes gone aus returnPick.Keys.Where(k=>!rows.Any(r=>r…
        int pages=Math.Max(1,(rows.Count+3)/4);  // ↳ Initialisiert pages mit den größeren Wert aus (1,(rows.Count+3)/4)
        returnPage=Math.Clamp(returnPage,0,pages-1);  // ↳ Setzt returnPage auf den begrenzten Wert aus (returnPage,0,pages-1)
        int y=349;  // ↳ Initialisiert y mit 349
        foreach(var r in rows.Skip(returnPage*4).Take(4)){  // ↳ Verarbeitet jedes r aus rows.Skip(returnPage*4).Take(4)
            string key=r.Key;int most=r.Units;  // ↳ Initialisiert key mit r.Key
            int pick=Math.Min(returnPick.GetValueOrDefault(key),most);  // ↳ Initialisiert pick mit den kleineren Wert aus (returnPick.GetValueOrDefault(key),most)
            SetReturn(key,pick);  // ↳ Ruft SetReturn auf
            T(Valley.RangeGoods[key].Name,Left,y+14,198,16,Ink);  // ↳ Ruft T auf
            T(most==0?$"bis Tag {r.Until} · nichts frei":$"bis Tag {r.Until} · höchstens {most}",Left,y+32,198,15,most==0?Rust:Fade);  // ↳ Ruft T auf
            Button(Left+204,y,40,36,"−",()=>SetReturn(key,pick-1),blocked:pick>0?null:"Von diesem Artikel ist nichts gewählt.",control:"Rückgabe weniger "+key);  // ↳ Bietet „−“ als Aktion an
            Button(Left+249,y,50,36,pick.ToString(),()=>SetReturn(key,pick==most?0:most),blocked:most>0?null:"Nichts davon liegt unverbraucht und frei im Hauslager.",size:16,  // ↳ Bietet „Wechselt zwischen allem und nichts.“ als Aktion an
                control:"Rückgabe alle "+key,advice:"Wechselt zwischen allem und nichts.");  // ↳ Übergibt "Rückgabe alle "+key
            Button(Left+304,y,43,36,"+",()=>SetReturn(key,pick+1),blocked:pick<most?null:most==0?"Nichts davon liegt unverbraucht und frei im Hauslager.":  // ↳ Bietet „+“ als Aktion an
                "Mehr steht nicht auf dem Beleg oder liegt nicht frei im Hauslager.",control:"Rückgabe mehr "+key);  // ↳ Ergänzt die Argumente von Button
            y+=41;  // ↳ Ergänzt y um 41
        }  // ↳ Ende von Schleife über rows.Skip(returnPage*4).Take…
        if(rows.Count==0)Hint("Zurzeit steht nichts auf einem Beleg der letzten Tage.",Left,366,Span,Fade,16,19);  // ↳ Zeigt den Hinweis „Zurzeit steht nichts auf einem Beleg der letzten Tage.“, falls rows.Count==0
        if(pages>1){  // ↳ Führt den Zweig aus, wenn pages>1
            Button(Left+267,513,36,28,"‹",()=>returnPage--,blocked:returnPage>0?null:"Du bist am Anfang der Liste.",control:"Rückgabe zurück");  // ↳ Bietet „‹“ als Aktion an
            Button(Left+311,513,36,28,"›",()=>returnPage++,blocked:returnPage+1<pages?null:"Es gibt keine weiteren Einträge.",control:"Rückgabe weiter");  // ↳ Bietet „›“ als Aktion an
        }  // ↳ Ende von Bedingung pages>1
        var (offer,path)=ReturnDraft(rows);  // ↳ Setzt var (offer,path) auf ReturnDraft(rows)
        string block=offer==null?"Wähle mit + die Ware, die zurückgehen soll.":offer.Block!=""?offer.Block:path!.Block;  // ↳ Initialisiert block mit je nach offer==null entweder "Wähle mit + die… oder offer.Block!…
        T(offer==null?"Noch nichts gewählt":offer.Block!=""?"Rückgabe prüfen":$"{offer.Lines.Sum(l=>l.Units)} Stück   ·   Erstattung {Euro.Show(offer.Cost)}",Left,532,pages>1?258:Span,17,Ink);  // ↳ Ruft T auf
        if(offer!=null&&block!="")Hint(block,Left,554,Span,Rust,15,17);  // ↳ Ruft Hint auf, falls offer!=null&&block!=""
        else if(path!=null)Hint($"{(path.Loads.Length==1?"1 Fahrt":path.Loads.Length+" Fahrten")} · {Metric(path.Metres)} m · ca. {Math.Ceiling(path.Minutes)} Min. · Geld bei Abgabe",Left,554,Span,Green,15,17);  // ↳ Sonst gilt die Bedingung path!=null
        else Hint("Das Geld kommt bei der Abgabe am Markt.",Left,554,Span,Fade,15,17);  // ↳ Führt den Alternativzweig aus
        bool crew=V.Shift;  // ↳ Initialisiert crew mit V.Shift
        if(crew){  // ↳ Führt den Zweig aus, wenn crew
            bool free=S.Trips<4&&V.Helper.Jobs.Count==0&&V.Helper.Next==null;  // ↳ Initialisiert free mit S.Trips<4&&V.Helper.Jobs.Count==0&&V…
            Button(Left+172,590,175,42,"Mira · "+Many(4-S.Trips,"Weg","Wege"),()=>{  // ↳ Bietet „Rückgabe mit Mira“ als Aktion an
                if(App.Act(V.StartReturn(offer!,true),true)){returnDesk=false;returnPick.Clear();View.Track(V.Helper);}  // ↳ Führt den Zweig aus, wenn App.Act(V.StartReturn(offer!,true),true)
            },false,free&&offer is {Block:""},size:15,control:"Rückgabe mit Mira",  // ↳ Ende von anonyme Funktion
                advice:offer is not {Block:""}?block:free?"Mira bringt die Ware in der gebuchten Schicht zum Markt.":"Kein Weg in dieser Schicht frei.");  // ↳ Übergibt offer is not {Block:""}?block:free?"Mira…
        }  // ↳ Ende von Bedingung crew
        Button(Left,590,crew?165:Span,42,crew?"Selbst bringen":"Selbst zurückbringen",()=>{  // ↳ Bietet „Rückgabe starten“ als Aktion an
            if(App.Act(V.StartReturn(offer!),true)){returnDesk=false;returnPick.Clear();View.Track(V.Player);}  // ↳ Führt den Zweig aus, wenn App.Act(V.StartReturn(offer!),true)
        },true,block=="",size:17,control:"Rückgabe starten",advice:block!=""?block:"Du holst die Ware im Hauslager und gibst sie am Fachmarkt ab. Das Geld kommt bei der Abgabe.");  // ↳ Ende von anonyme Funktion
    }  // ↳ Ende von DockPanel
    (CollectOrder Order,int Delivered,int Rev,Cell At,Cell? Next,bool Busy,int Limit,HaulEstimate Path)? dockRoute,dockHelperRoute;  // ↳ Pro Person nur die letzte Vorschau merken.
    HaulEstimate CachedRoute(CollectOrder o,bool staff=false){  // ↳ Beide Vorschauen verwenden dieselbe Lastrechnung wie der tatsächliche Auftrag.
        var actor=staff?V.Helper:V.Player;var cache=staff?dockHelperRoute:dockRoute;  // ↳ Eigene Wege und Schichtwege getrennt halten.
        bool busy=actor.Next!=null||actor.Jobs.Count>0;int limit=V.TransportLimit(staff);  // ↳ Eine vergebene Schubkarre kann die eigene Tragkraft ändern.
        if(cache is {} r&&r.Order==o&&r.Delivered==o.Delivered&&r.Rev==V.Revision&&r.At==actor.At&&r.Next==actor.Next&&  // ↳ Nach einer Entladung nur noch die verbliebenen Positionen planen.
            r.Busy==busy&&r.Limit==limit)return r.Path;  // ↳ Im unveränderten Fenster keine neue Wegsuche ausführen.
        var path=V.EstimateHaul(null,staff);  // ↳ Die Schichtvorschau nur bei verfügbarer Aushilfe anfordern.
        cache=(o,o.Delivered,V.Revision,actor.At,actor.Next,busy,limit,path);  // ↳ Den aktuellen Weg mit seinem Abholstand verbinden.
        if(staff)dockHelperRoute=cache;else dockRoute=cache;  // ↳ Der andere Träger behält seine eigene Vorschau.
        return path;  // ↳ Nur die Anzeige benötigt diese Kopie.
    }  // ↳ Ende der Rampenvorschau.
}  // ↳ Ende von Hud
