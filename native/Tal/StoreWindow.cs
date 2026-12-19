using Bloom;  // ↳ Importiert Bloom
using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    bool shopping,staffPickup,oneLoad,starsOnly,listedOnly;  // ↳ Legt shopping, staffPickup, oneLoad, starsOnly, listedOnly vom Typ bool an
    string product="",storeSearch="";  // ↳ Legt product, storeSearch vom Typ string an
    int storeQty=1,storePage,storeGroup,basketPage;  // ↳ Legt storeQty, storePage, storeGroup, basketPage vom Typ int an
    List<BasketLine> shoppingList=[];  // ↳ Initialisiert shoppingList mit []
    static readonly string[] aisles=["Alle Abteilungen",..Enum.GetNames<SupplyKind>()];  // ↳ Initialisiert aisles mit ["Alle Abteilungen",..Enum…
    SupplyOffer? checkout;  // ↳ Legt checkout vom Typ SupplyOffer? an
    HaulEstimate? haul;  // ↳ Legt haul vom Typ HaulEstimate? an
    bool storedOnly,supplyBoard;  // ↳ Legt storedOnly, supplyBoard vom Typ bool an
    bool shelfDetails;  // ↳ Wechselt innerhalb des Lieferplans zwischen Lieferanten und ausgewähltem Artikel.
    internal ShelfPlan? ShownShelf {get;private set;}  // ↳ Hält den sichtbaren Artikelvergleich für die Bedienprobe bereit.
    int deliverySite,quoteDay;  // ↳ Legt deliverySite, quoteDay vom Typ int an
    void OpenStore(string key="",int quantity=1){  // ↳ Definiert die Aktion OpenStore
        shelfDetails=false;ShownShelf=null;  // ↳ Verwirft die Artikelansicht des vorherigen Besuchs.
        materialSite=0;orderReserve=0;deliverySite=0;storedOnly=supplyBoard=false;  // ↳ Setzt materialSite auf 0
        App.Open("shop");shopping=true;staffPickup=oneLoad=listedOnly=starsOnly=false;  // ↳ Ruft App.Open mit "shop" auf
        storeSearch="";storePage=storeGroup=basketPage=storeOrder=0;  // ↳ Setzt storeSearch auf ""
        shoppingList=[..S.Retail?.List??[]];  // ↳ Setzt shoppingList auf [..S.Retail?.List??[]]
        product=key!=""?key:shoppingList.FirstOrDefault()?.Key??"radish";  // ↳ Setzt product auf je nach key!="" entweder key oder shoppingList…
        storeQty=key==""?shoppingList.Find(r=>r.Key==product)?.Units??1:Math.Clamp(quantity,1,Valley.RangeGoods[product].Shelf);  // ↳ Setzt storeQty auf je nach key=="" entweder shoppingList.Find… oder Math.Clamp…
        if(key!=""&&V.PendingPurchase==null)SetLine(key,storeQty);  // ↳ Ruft SetLine auf, falls key!=""&&V.PendingPurchase==null
        else RefreshCart();  // ↳ Führt den Alternativzweig aus
    }  // ↳ Ende von OpenStore
    decimal quotedMoney=-1;  // ↳ Initialisiert quotedMoney mit -1
    void RefreshCart(){  // ↳ Definiert die Aktion RefreshCart
        basketRows=[];  // ↳ Eine neue Warenkorbberechnung verwirft alle früheren Preisanteile.
        quoteDay=F.Day;  // ↳ Setzt quoteDay auf F.Day
        quotedMoney=F.Money;  // ↳ Setzt quotedMoney auf F.Money
        checkout=V.PendingPurchase!=null?null:deliverySite>0?V.QuoteForSite(deliverySite,shoppingList,orderReserve):V.QuoteBasket(shoppingList);  // ↳ Setzt checkout auf je nach V.PendingPurchase!=null entweder null oder deliverySite>0?V…
        haul=V.EstimateHaul(checkout,staffPickup);  // ↳ Setzt haul auf V.EstimateHaul(checkout,staffPickup)
    }  // ↳ Ende von RefreshCart
    void SetLine(string key,int count){  // ↳ Definiert die Aktion SetLine
        int index=shoppingList.FindIndex(l=>l.Key==key);  // ↳ Initialisiert index mit shoppingList.FindIndex(l=>l.Key==key)
        if(count==0){if(index>=0)shoppingList.RemoveAt(index);}  // ↳ Führt den Zweig aus, wenn count==0
        else if(index>=0)shoppingList[index]=new(key,count);  // ↳ Sonst gilt die Bedingung index>=0
        else {basketPage=shoppingList.Count/4;shoppingList.Add(new(key,count));}  // ↳ Führt den Alternativzweig aus
        RefreshCart();  // ↳ Ruft RefreshCart auf
    }  // ↳ Ende von SetLine
    static string ProductIcon(SupplyItem p)=>p.Kind switch{  // ↳ ProductIcon liefert den passenden Fall für p.Kind
        SupplyKind.Küche=>"jam",SupplyKind.Bauteile=>p.Key=="lamp"?"lamp":"build",  // ↳ Für SupplyKind.Küche gilt "jam"
        SupplyKind.Großpackungen=>Valley.SeedOf(p.Key),SupplyKind.Werkzeuge=>"hoe",>=SupplyKind.Obstbäume=>"sprout",_=>p.Key  // ↳ Für SupplyKind.Großpackungen gilt Valley.SeedOf(p.Key)
    };  // ↳ Ende von ProductIcon
    // BP-065.21 · The gold tag of a reduced article. Its text carries the reduction, colour alone does not.
    readonly List<string> offerPills=[];  // ↳ Initialisiert offerPills mit []
    internal IReadOnlyList<string> OfferPills=>offerPills;  // ↳ OfferPills liefert offerPills
    void OfferPill(string text,float x,float y,float w){  // ↳ Definiert die Aktion OfferPill
        offerPills.Add(text);  // ↳ Ergänzt text in offerPills
        Box(x,y,w,20,Ochre,10);  // ↳ Ruft Box auf
        T(text,x+7,y+10,w-14,13,Ink,true);  // ↳ Ruft T auf
    }  // ↳ Ende von OfferPill
    IReadOnlyList<IReadOnlyList<PricePart>> basketRows=[];  // ↳ Speichert nur die beim Öffnen geprüften Positionspreise.
    int basketIndex,basketRevision;  // ↳ Die gewählte Position gilt nur für den unveränderten Hofzustand.
    internal (int Units,decimal Price,decimal Total) BasketPriceView=>basketRows.Count==0||checkout==null?default:  // ↳ Ohne geprüfte Position erscheint kein Preis.
        (checkout.Lines[basketIndex].Units,basketRows[basketIndex].Sum(p=>p.Amount),checkout.Cost);  // ↳ Stellt der Bedienprobe die angezeigte Menge und beide Beträge bereit.
    void ExplainBasket(SupplyOffer quote){  // ↳ Zeigt die ausgewählte Position der Einkaufsliste mit den tatsächlich übernommenen Mengen.
        basketRows=V.BasketParts(quote);  // ↳ Prüft die vollständige Bestellung vor der Anzeige.
        if(basketRows.Count==0){RefreshCart();return;}  // ↳ Keine überholten Angaben bei geänderter Lieferfähigkeit.
        basketIndex=Math.Max(0,Array.FindIndex(quote.Lines,l=>l.Key==product));  // ↳ Beginnt beim gewählten Artikel oder der ersten Position.
        basketRevision=V.Revision;  // ↳ Ein späterer Zustandswechsel erfordert eine neue Prüfung.
    }  // ↳ Ende der Auswahl.
    void BasketPrices(SupplyOffer quote){  // ↳ Trennt die Preisprüfung von der verbindlichen Bestellung.
        Modal(176,100,1248,697,$"Fachmarkt   /   Tag {F.Day}   /   {Euro.Show(F.Money)}","Preise im Warenkorb");  // ↳ Behält Kasse und Angebotstag im Blick.
        LinkButton(1034,141,278,41,"Zurück zum Warenkorb",()=>basketRows=[]);  // ↳ Übernimmt weder neue Mengen noch einen Kauf.
        const int perPage=6;  // ↳ Lässt Platz für die Summe über alle Seiten.
        int page=basketIndex/perPage;  // ↳ Auch eine Auswahl auf einer späteren Seite öffnet den richtigen Abschnitt.
        PageBar("Positionen",212,238,505,basketRows.Count,page,perPage,n=>basketIndex=n*perPage);  // ↳ Blättert ausschließlich in der Erklärung.
        for(int i=page*perPage;i<Math.Min(basketRows.Count,(page+1)*perPage);i++){  // ↳ Übernimmt die Reihenfolge der Direktbestellung.
            int index=i,y=290+i%perPage*54;var line=quote.Lines[i];  // ↳ Verknüpft die Bedienfläche mit genau einer Position.
            var ink=RowFace(new(212,y,505,48),"Preisposition "+line.Key,()=>basketIndex=index,i==basketIndex);  // ↳ Die Einkaufsliste bleibt beim Umschalten unverändert.
            T($"{line.Units} × {Valley.RangeGoods[line.Key].Name}",222,y+24,330,17,ink);  // ↳ Nutzt die übernommene Stückzahl und den Namen aus dem Fachmarkt.
            T(Euro.Show(line.Price),554,y+24,153,17,ink,false,true,true);  // ↳ Vergleicht die Positionen zum tatsächlichen Endpreis.
        }  // ↳ Ende der Positionsliste.
        var view=BasketPriceView;var selected=quote.Lines[basketIndex];  // ↳ Greift für Einzelrechnung und Gesamtsumme auf dieselbe Bestellung zu.
        T(Valley.RangeGoods[selected.Key].Name,769,254,598,22,Green,false,true);  // ↳ Zeigt die im Warenkorb gewählte Ware.
        int bottom=DrawPriceRows(basketRows[basketIndex],769,323,598,43);  // ↳ Stellt regulären Preis, wirksame Staffel und Angebot als Centdifferenzen dar.
        T($"Preis für {view.Units} Stück",775,bottom+9,374,19,Ink,false,true);  // ↳ Die Summe gilt für die ganze Position.
        T(Euro.Show(view.Price),1167,bottom+9,194,19,Green,false,true,true);  // ↳ Summiert die sichtbaren Zeilen.
        string note=Valley.RangeGoods[selected.Key].Kind switch{  // ↳ Erklärt nur die für diesen Artikel passende Preisregel.
            SupplyKind.Großpackungen=>"Der Mengenrabatt gilt je Sechserpack. Mehrere Packungen werden dafür getrennt gerechnet.",  // ↳ Vermeidet die Erwartung einer zweiten Staffel ab zehn Einzelportionen.
            SupplyKind.Saatgut or SupplyKind.Küche=>"Für die Mengenstaffel zählt nur dieser Artikel. Ein Angebot gilt auf den Preis nach der Staffel.",  // ↳ Erklärt den Ansatz je Position.
            _=>"Für diesen Artikel gilt keine Mengenstaffel."  // ↳ Trennt den Stückpreis vom möglichen Tagesangebot.
        };  // ↳ Ende der Hinweise zur Staffel.
        Hint(note,769,519,593,Fade,17,24);  // ↳ Die Beträge selbst stammen ausschließlich aus der geprüften Bestellung.
        if(V.Off(selected.Key)>0)T(V.OfferNote(selected.Key),769,608,594,16,Green);  // ↳ Zeigt die Frist der wirksamen Aktion aus dem Angebotskalender.
        DrawLine(new(212,644),new(1367,644),Line,2);  // ↳ Trennt die Rechnung eines Artikels vom Gesamtpreis.
        T($"Gesamter Warenkorb   ·   {basketRows.Count} {(basketRows.Count==1?"Position":"Positionen")}",212,681,780,21,Ink,false,true);  // ↳ Zählt auch die Positionen auf weiteren Seiten.
        T(Euro.Show(view.Total),1080,681,287,23,Green,false,true,true);  // ↳ Übernimmt die Freigabesumme der Kasse.
        T("Hier zählen nur Mengen auf der Liste. Erst „Direkt bestellen“ löst den Kauf aus.",212,735,1141,18,Fade);  // ↳ Erklärt den Unterschied zwischen Auswahl, Übernahme und Bezahlung.
    }  // ↳ Ende der Fachmarktrechnung.

    void StoreWindow(){  // ↳ Definiert die Aktion StoreWindow
        // Offer days begin and end overnight, so a quote from yesterday is worked out again.
        if(quoteDay!=F.Day)RefreshCart();  // ↳ Ruft RefreshCart auf, falls quoteDay!=F.Day
        offerPills.Clear();  // ↳ Leert offerPills
        var order=V.PendingPurchase;  // ↳ Initialisiert order mit V.PendingPurchase
        var active=order?.Carrier>=0;  // ↳ Initialisiert active mit order?.Carrier>=0
        var paid=order!=null;  // ↳ Initialisiert paid mit order!=null
        // Das Angebot folgt der Kasse, damit Sperre, Kosten und Ausweg am Auslöser stimmen.
        if(quotedMoney!=F.Money){quotedMoney=F.Money;RefreshCart();}  // ↳ Führt den Zweig aus, wenn quotedMoney!=F.Money
        if(basketRows.Count>0&&basketRevision!=V.Revision)RefreshCart();  // ↳ Eine Änderung von Bestand oder Auftrag schließt die alte Rechnung.
        if(basketRows.Count>0&&checkout!=null){BasketPrices(checkout);return;}  // ↳ Während der Vorschau sind Bezahlen und Mengenänderungen ausgeblendet.
        Modal(90,50,1420,800,$"{S.Village}     /     Dorfplatz     /     {Euro.Show(F.Money)}",paid?"Transport & Ausgabe":deliverySite>0?"Material für Baustelle "+deliverySite:"Garten & Hof   ·   Fachmarkt");  // ↳ Ruft Modal auf
        // Der Lieferplan ist eine zweite Ansicht des Katalogs und deshalb ein Umschalter wie „Am Hof“.
        SwitchButton(616,85,166,42,"Lieferplan",()=>supplyBoard=!supplyBoard,supplyBoard,size:16,control:"Lieferplan",  // ↳ Ruft SwitchButton auf
            advice:"Wer beliefert welche Abteilung, wie lange dauert es und was ist unterwegs?");  // ↳ Übergibt "Wer beliefert welche Abteilung, wie lange…
        SwitchButton(799,85,166,42,"Am Hof",()=>{storedOnly=!storedOnly;storePage=0;},storedOnly,size:16,control:"Auf Lager");  // ↳ Ruft SwitchButton auf
        LinkButton(982,85,191,42,"Zum Regal   ↗",()=>{  // ↳ Ruft LinkButton auf
            if(!paid&&deliverySite==0&&!App.Act(V.SaveBasket(shoppingList)))return;  // ↳ Beendet den Aufruf, falls !paid&&deliverySite==0&&!App.Act(V…
            shopping=false;BeginVisit();cartTarget=deliverySite;tourPhase=false;guideTour=false;EnterHall(product,deliverySite);  // ↳ Setzt shopping auf false
        },size:16,advice:deliverySite==0?"Merkt deine Liste und zeigt das Regal in der Welt. Nimmt nichts aus dem Regal.":"Sieh dir das Regal zu deinem Bauprojekt an.");  // ↳ Ende von anonyme Funktion
        LinkButton(1189,85,191,42,"Handel & Vorräte",()=>{  // ↳ Wechselt vom Fachmarkt in den Handel.
            atlasDraft=true;shopping=false;  // ↳ Hält den offenen Entwurf für einen direkten Weg über den Hofatlas bereit.
        },size:16);  // ↳ Ende des Rückwegs in den Handel.
        if(supplyBoard){  // ↳ Führt den Zweig aus, wenn supplyBoard
            SupplyBoardView();  // ↳ Ruft SupplyBoardView auf
            // BP-065.22 · Pre-orders take the place of the basket here. A paid order is collected first.
            if(order==null&&deliverySite==0&&V.Preorders.Count>0)PreorderPanel(key=>{supplyBoard=false;Select(key);});  // ↳ Ruft PreorderPanel auf, falls order==null&&deliverySite==0&&V…
            else StoreReceipt(order,active,key=>{supplyBoard=false;Select(key);});  // ↳ Führt den Alternativzweig aus
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung supplyBoard
        shelfDetails=false;ShownShelf=null;  // ↳ Auch nach dem direkten Rückweg zum Katalog startet der Lieferplan mit der Übersicht.
        SearchField("retail.search",125,171,234,storeSearch,s=>{storeSearch=s;storePage=0;},"Artikel oder Verwendung");  // ↳ Ruft SearchField auf
        Choice("retail.section",368,171,202,aisles,storeGroup,n=>{storeGroup=n;storePage=0;},"Artikel nach Einsatzbereich auswählen.");  // ↳ Ruft Choice auf
        Choice("retail.order",580,171,164,["Name","Preis ↑","Preis ↓","Bestand","Zuletzt","Angebote"],storeOrder,n=>{storeOrder=n;storePage=0;},"Produktliste sortieren. „Angebote“ stellt reduzierte Artikel nach vorn.");  // ↳ Ruft Choice auf
        SwitchButton(754,171,131,38,"Favoriten",()=>{starsOnly=!starsOnly;storePage=0;},starsOnly,size:16);  // ↳ Ruft SwitchButton auf
        SwitchButton(896,171,131,38,"Auf Liste",()=>{listedOnly=!listedOnly;storePage=0;},listedOnly,size:16);  // ↳ Ruft SwitchButton auf
        var terms=DiscoverySearch.Prepare(storeSearch);  // ↳ Initialisiert terms mit DiscoverySearch.Prepare(storeSearch)
        bool Star(string key)=>S.Retail?.Stars.Contains(key)==true;  // ↳ Definiert die lokale Funktion Star
        var found=Valley.RangeGoods.Values.Where(p=>  // ↳ Initialisiert found mit Valley.RangeGoods.Values.Where(p=>…
            (!storedOnly||V.InStore(p.Key)>0)&&(storeGroup==0||(int)p.Kind+1==storeGroup)&&(!starsOnly||Star(p.Key))&&  // ↳ Verknüpft die Teilausdrücke mit &&
            (!listedOnly||shoppingList.Any(l=>l.Key==p.Key))&&  // ↳ Ergänzt die Argumente von Valley.RangeGoods.Values…
            (terms.Length==0||DiscoverySearch.Rank(DiscoverySearch.Normalize(p.Name),DiscoverySearch.Normalize(p.Name+" "+p.Kind+" "+p.Use+" "+V.ShopTerms(p)),terms)>=0))  // ↳ Ergänzt die Argumente von Valley.RangeGoods.Values…
            .OrderBy(p=>p.Name,StringComparer.CurrentCulture);  // ↳ Ergänzt die Argumente von Valley.RangeGoods.Values…
        var recent=V.HelpState.Shelf.Recent;  // ↳ Initialisiert recent mit V.HelpState.Shelf.Recent
        var matches=(storeOrder switch{  // ↳ Initialisiert matches mit ein Array aus (storeOrder switch{ 1=>found.OrderBy(p=>V…
            1=>found.OrderBy(p=>V.ShelfPrice(p.Key,1)),  // ↳ Für 1 gilt found.OrderBy(p=>V.ShelfPrice(p.Key,1))
            2=>found.OrderByDescending(p=>V.ShelfPrice(p.Key,1)),  // ↳ Für 2 gilt found.OrderByDescending(p=>V.ShelfPrice(p…
            3=>found.OrderByDescending(p=>V.OnDisplay(p.Key)),  // ↳ Für 3 gilt found.OrderByDescending(p=>V.OnDisplay(p…
            4=>found.Where(p=>recent.Contains("shop/"+p.Key)).OrderBy(p=>recent.IndexOf("shop/"+p.Key)),  // ↳ Für 4 gilt found.Where(p=>recent.Contains("shop/"+p…
            5=>found.OrderByDescending(p=>V.InSeason(p.Key)?V.Off(p.Key):0),  // ↳ Für 5 gilt found.OrderByDescending(p=>V.InSeason(p…
            _=>found.AsEnumerable()  // ↳ Für _ gilt found.AsEnumerable()
        }).ToArray();  // ↳ Ende von StoreWindow
        const int rows=7;  // ↳ Initialisiert rows mit 7
        int pages=Math.Max(1,(matches.Length+rows-1)/rows);  // ↳ Initialisiert pages mit den größeren Wert aus (1,(matches.Length+rows-1)/rows)
        storePage=Math.Min(storePage,pages-1);  // ↳ Setzt storePage auf den kleineren Wert aus (storePage,pages-1)
        void Select(string key){product=key;V.Remember("shop/"+key);storeQty=shoppingList.Find(l=>l.Key==key)?.Units??1;}  // ↳ Definiert die lokale Funktion Select
        T("ARTIKEL",127,245,237,14,Fade);  // ↳ Zeichnet den Text „ARTIKEL“
        T("REGAL   /   HOF",361,245,149,14,Fade);  // ↳ Zeichnet den Text „REGAL  /  HOF“
        T("STÜCK",503,245,92,14,Fade,false,false,true);  // ↳ Zeichnet den Text „STÜCK“
        int y=267;  // ↳ Initialisiert y mit 267
        foreach(var p in matches.Skip(storePage*rows).Take(rows)){  // ↳ Verarbeitet jedes p aus matches.Skip(storePage*rows).Take(rows)
            bool selected=p.Key==product;  // ↳ Initialisiert selected mit p.Key==product
            // Zeilen einer Liste: flach, die Auswahl trägt Fläche und Messingmarke.
            if(y>267)DrawLine(new(137,y-4),new(593,y-4),new Color(Edge,.34f),1);  // ↳ Ruft DrawLine auf, falls y>267
            var col=RowFace(new(125,y,480,56),"Artikel "+p.Key,()=>Select(p.Key),selected);  // ↳ Initialisiert col mit RowFace(new(125,y,480,56),"Artikel "+p.Key…
            Icon(ProductIcon(p),152,y+27,36);  // ↳ Ruft Icon auf
            T((Star(p.Key)?"●  ":"")+p.Name,182,y+18,172,16,col,false,true);  // ↳ Ruft T auf
            T(p.Kind.ToString(),182,y+39,172,14,Sub);  // ↳ Ruft T auf
            T($"{(V.InSeason(p.Key)?V.OnShelf(p.Key):"–")}    /    {V.InStore(p.Key)}",365,y+28,127,17,col);  // ↳ Ruft T auf
            bool reduced=V.Off(p.Key)>0&&V.InSeason(p.Key);  // ↳ Initialisiert reduced mit V.Off(p.Key)>0&&V.InSeason(p.Key)
            T(Euro.Show(V.ShelfPrice(p.Key,1)),488,y+(reduced?18:28),105,17,col,false,false,true);  // ↳ Ruft T auf
            if(reduced)OfferPill(V.OfferTag(p.Key),537,y+30,56);  // ↳ Ruft OfferPill auf, falls reduced
            y+=64;  // ↳ Ergänzt y um 64
        }  // ↳ Ende von Schleife über matches.Skip(storePage*rows)…
        if(matches.Length==0)Hint("Keine passenden Artikel. Entferne einen Filter oder wähle eine andere Abteilung.",132,301,411,Fade,19);  // ↳ Ruft Hint auf, falls matches.Length==0
        PageButton(125,731,87,41,"Zurück",()=>storePage--,  // ↳ Ruft PageButton auf
            blocked:(storePage>0)?null:"Du bist am Anfang der Liste.",size:16);  // ↳ Übergibt (storePage>0)?null:"Du bist am Anfang der…
        T($"{storePage+1} / {pages}    ·    {matches.Length} Artikel",217,752,284,17,Ink,true);  // ↳ Ruft T auf
        PageButton(510,731,95,41,"Weiter",()=>storePage++,  // ↳ Ruft PageButton auf
            blocked:(storePage+1<pages)?null:"Es gibt keine weiteren Einträge.",size:16);  // ↳ Übergibt (storePage+1<pages)?null:"Es gibt keine…
        var item=Valley.RangeGoods[product];  // ↳ Initialisiert item mit Valley.RangeGoods[product]
        Box(630,232,396,466,Pine,19);  // ↳ Ruft Box auf
        Icon(ProductIcon(item),686,287,79);  // ↳ Ruft Icon auf
        SheetLink(new(643,243,92,87),"shop/"+product);  // ↳ Ruft SheetLink auf
        T(item.Name,743,277,267,21,Milk,false,true);  // ↳ Ruft T auf
        T(V.InSeason(product)?$"{V.OnShelf(product)} im Regal   ·   {V.InStore(product)} am Hof":  // ↳ Ruft T auf
            $"Außerhalb der Saison   ·   {V.InStore(product)} am Hof",743,306,267,16,Sub);  // ↳ Ergänzt die Argumente von T
        if(V.InSeason(product)){  // ↳ Führt den Zweig aus, wenn V.InSeason(product)
            var outlook=V.Outlook(product);  // ↳ Initialisiert outlook mit V.Outlook(product)
            T(V.SupplyText(outlook),743,328,267,15,outlook.Gap!=null||outlook.Snow?Ochre:Sub);  // ↳ Leitet Text und Warnfarbe aus ein und derselben Lieferauskunft ab.
        }  // ↳ Ende von Bedingung V.InSeason(product)
        bool onOffer=V.Off(product)>0&&V.InSeason(product);  // ↳ Initialisiert onOffer mit V.Off(product)>0&&V.InSeason(product)
        if(onOffer){  // ↳ Führt den Zweig aus, wenn onOffer
            string tag=$"{V.OfferTag(product)}   ·   {V.OfferNote(product)}";  // ↳ Initialisiert tag mit $"{V.OfferTag(product)} · {V.OfferNote…
            OfferPill(tag,743,239,Math.Min(267,Body.GetStringSize(tag,fontSize:13).X+30));  // ↳ Ruft OfferPill auf
        }  // ↳ Ende von Bedingung onOffer
        Hint(V.InSeason(product)?item.Use:V.SeasonBlock(product),654,350,346,Milk,17,23);  // ↳ Ruft Hint auf
        T($"{Metric(item.Grams/1000d)} kg   ·   {Metric(item.Millilitres/1000d)} l je Packung",654,425,355,17,Sub);  // ↳ Ruft T auf
        // BP-065.22 · The rack holds item.Shelf. More than that comes as a pre-order from the supplier.
        int most=deliverySite==0?Math.Max(item.Shelf,Valley.PreorderLimit(item)):item.Shelf;  // ↳ Initialisiert most mit je nach deliverySite==0 entweder Math.Max(item… oder item.Shelf
        storeQty=Math.Min(storeQty,most);  // ↳ Setzt storeQty auf den kleineren Wert aus (storeQty,most)
        bool beyond=storeQty>item.Shelf;  // ↳ Initialisiert beyond mit storeQty>item.Shelf
        RangeField("retail.count","Stück",654,451,347,storeQty,1,most,n=>storeQty=n,dark:true);  // ↳ Ruft RangeField auf
        decimal price=V.ShelfPrice(product,storeQty);  // ↳ Initialisiert price mit V.ShelfPrice(product,storeQty)
        decimal saved=V.ShelfPrice(product,1)*storeQty-price;  // ↳ Initialisiert saved mit V.ShelfPrice(product,1)*storeQty-price
        T($"{Euro.Show(price)}   ·   "+(onOffer?$"statt {Euro.Show(V.ListPrice(product,storeQty))}":saved>0?$"{Euro.Show(saved)} gespart":item.Kind==SupplyKind.Saatgut?"Rabatt ab 5 und 10":item.Kind==SupplyKind.Küche?"Rabatt ab 6":"Stückpreis"),654,520,352,17,onOffer?Ochre:Milk);  // ↳ Ruft T auf
        int listed=shoppingList.Find(l=>l.Key==product)?.Units??0;  // ↳ Initialisiert listed mit shoppingList.Find(l… oder ersatzweise 0
        bool replace=listed>0;  // ↳ Initialisiert replace mit listed>0
        // Eine Haupthandlung je Zustand: Solange Artikel oder Menge noch nicht auf der Liste
        // stehen, ist es das Übernehmen. Stimmt die Liste, ist es das Bezahlen rechts.
        unlisted=!paid&&listed!=storeQty;  // ↳ Setzt unlisted auf !paid&&listed!=storeQty
        // Steht die gewählte Menge schon auf der Liste, zeigt die Schaltfläche das als erledigt.
        if(beyond)FaceButton(FaceRole.Secondary,new(654,550,346,45),replace?"Menge übernehmen":"Auf die Einkaufsliste",Nothing,false,false,17,"Auf die Liste",  // ↳ Ruft FaceButton auf, falls beyond
            $"Das Regal fasst {item.Shelf} Stück. Größere Mengen bestellst du darunter vor.");  // ↳ Übergibt $"Das Regal fasst {item.Shelf} Stück.…
        else if(!paid&&!unlisted)DoneButton(654,550,346,45,$"✓   {listed} Stück auf der Liste","Diese Menge steht bereits auf der Liste. Ändere die Stückzahl, um sie zu übernehmen.",17,"Auf die Liste");  // ↳ Sonst gilt die Bedingung !paid&&!unlisted
        else FaceButton(unlisted?FaceRole.Primary:FaceRole.Secondary,new(654,550,346,45),replace?"Menge übernehmen":"Auf die Einkaufsliste",()=>SetLine(product,storeQty),  // ↳ Führt den Alternativzweig aus
            false,!paid,17,"Auf die Liste",paid?"Hole zuerst die bezahlte Bestellung ab.":  // ↳ Übergibt false
            replace?"Übernimmt die gewählte Stückzahl auf die Liste. Kein Kauf.":"Setzt den Artikel auf die Liste. Kein Kauf und keine Reservierung.");  // ↳ Ergänzt die Argumente von FaceButton
        Button(654,609,182,41,Star(product)?"Favorit lösen":"Favorit merken",()=>App.Act(V.StarProduct(product)),false,true,true,16,"Artikel merken");  // ↳ Bietet „Artikel merken“ als Aktion an
        Button(846,609,154,41,"Entfernen",()=>SetLine(product,0),  // ↳ Bietet „Entfernen“ als Aktion an
            blocked:(replace&&!paid)?null:paid?"Der Einkauf ist bereits bezahlt.":"Der Artikel steht nicht auf der Liste.",dark:true,size:16,control:"Artikel entfernen");  // ↳ Übergibt (replace&&!paid)?null:paid?"Der Einkauf…
        // BP-065.22 · What the rack lacks today can be pre-ordered. The row takes the place of the note.
        var booked=deliverySite==0?V.PreorderOf(product):null;  // ↳ Initialisiert booked mit je nach deliverySite==0 entweder V.PreorderOf… oder null
        var wish=deliverySite==0&&booked==null&&Valley.PreorderLimit(item)>0&&storeQty>V.OnDisplay(product)?V.QuotePreorder(product,storeQty):null;  // ↳ Initialisiert wish mit je nach deliverySite==0&&booked=… entweder V.QuotePreorder… oder null
        // Out of season the row only appears when the supplier can deliver into the coming season.
        if(wish is {Block:not ""}&&!V.InSeason(product))wish=null;  // ↳ Setzt wish auf null, falls wish is {Block:not ""}&&!V.InSeason…
        if(booked!=null)  // ↳ Bietet „Vorbestellung ansehen“ als Aktion an, falls booked!=null
            Button(654,656,346,32,booked.Ready?"Vorbestellung abholbereit":"Vorbestellt   ·   Lieferung "+V.DayName(booked.Due),()=>supplyBoard=true,  // ↳ Bietet „Vorbestellung ansehen“ als Aktion an
                false,true,true,15,"Vorbestellung ansehen",V.PreorderLine(booked)+". Bezahlen oder streichen im Lieferplan.");  // ↳ Übergibt false
        else if(wish!=null)  // ↳ Sonst gilt die Bedingung wish!=null
            FaceButton(beyond&&wish.Block==""?FaceRole.Primary:FaceRole.Secondary,new(654,656,346,32),  // ↳ Ruft FaceButton auf
                wish.Block==""?"Vorbestellen   ·   Lieferung "+V.DayName(wish.Day):"Vorbestellen",()=>App.Act(V.PlacePreorder(wish),true),  // ↳ Übergibt wish.Block==""?"Vorbestellen · Lieferung "…
                false,wish.Block=="",15,"Vorbestellen",wish.Block!=""?wish.Block:  // ↳ Übergibt false
                $"{Valley.SupplierOf(product).The} bringt {wish.Units} Stück {V.DayName(wish.Day)} an die Ausgabe. Du zahlst {Euro.Show(wish.Price)} erst bei der Abholung.");  // ↳ Ergänzt die Argumente von FaceButton
        else T(paid?"Beleg bleibt bis zur letzten Entladung erhalten.":"Die Liste reserviert keine Ware.",649,677,356,15,Sub);  // ↳ Führt den Alternativzweig aus
        SupplyLink(product,650,693,354,true);  // ↳ Ruft SupplyLink auf
        if(deliverySite==0)Button(630,731,204,41,"Liste speichern",()=>App.Act(V.SaveBasket(shoppingList)),false,!paid,size:16,advice:paid?"Schließe die Lieferung zuerst ab.":"Merkt die Liste im Hof. Kein Kauf und keine Reservierung.");  // ↳ Bietet „Liste speichern“ als Aktion an, falls deliverySite==0
        else Button(630,731,204,41,"Zum Bauplan",()=>App.Inspect(deliverySite,true),size:16,advice:"Die persönliche Liste bleibt unverändert.");  // ↳ Führt den Alternativzweig aus
        RiskButton(847,731,179,41,"Liste leeren",()=>{shoppingList.Clear();basketPage=0;RefreshCart();},  // ↳ Ruft RiskButton auf
            blocked:(!paid&&shoppingList.Count>0)?null:paid?"Der Einkauf ist bereits bezahlt.":"Deine Einkaufsliste ist leer.",size:16);  // ↳ Übergibt (!paid&&shoppingList.Count>0…
        StoreReceipt(order,active,Select);  // ↳ Ruft StoreReceipt auf
    }  // ↳ Ende von StoreWindow
    // Kurzangaben am Auslöser „Direkt bestellen“ aus dem geprüften Angebot und der Kasse.
    bool unlisted;  // ↳ Legt unlisted vom Typ bool an
    SupplyOffer? payFor;  // ↳ Legt payFor vom Typ SupplyOffer? an
    decimal payMoney;  // ↳ Legt payMoney vom Typ decimal an
    ActionBrief payBrief;  // ↳ Legt payBrief vom Typ ActionBrief an
    ActionBrief PayBrief(SupplyOffer q){  // ↳ Definiert PayBrief mit Rückgabetyp ActionBrief
        if(ReferenceEquals(payFor,q)&&payMoney==F.Money)return payBrief;  // ↳ Liefert payBrief, falls ReferenceEquals(payFor,q)&&payMoney==F…
        payFor=q;payMoney=F.Money;  // ↳ Setzt payFor auf q
        int units=0;  // ↳ Initialisiert units mit 0
        foreach(var l in q.Lines)units+=l.Units;  // ↳ Verarbeitet jedes l aus q.Lines
        bool empty=q.Lines.Length==0,poor=F.Money<q.Cost,blocked=q.Block!="";  // ↳ Legt empty, poor, blocked vom Typ bool an
        string? way=null;  // ↳ Initialisiert way mit null
        if(empty)way="Links einen Artikel wählen und auf die Einkaufsliste setzen.";  // ↳ Setzt way auf "Links einen Artikel wählen und auf die…, falls empty
        else if(blocked){  // ↳ Sonst gilt die Bedingung blocked
            var scarce=q.Lines.FirstOrDefault(l=>V.InSeason(l.Key)&&V.OnShelf(l.Key)<l.Units);  // ↳ Initialisiert scarce mit den ersten Treffer oder den Standardwert aus q.Lines
            // Der Ausweg nennt den echten Liefertermin des Händlers statt einer festen Zeit.
            // What the rack lacks today can also be pre-ordered at the article (BP-065.22).
            bool order=scarce!=null&&deliverySite==0&&Valley.PreorderLimit(Valley.RangeGoods[scarce.Key])>0&&V.PreorderOf(scarce.Key)==null;  // ↳ Initialisiert order mit scarce!=null&&deliverySite==0&&Valley…
            way=scarce!=null?($"{Valley.RangeGoods[scarce.Key].Name} auf {V.OnShelf(scarce.Key)} Stück senken{(order?" oder am Artikel vorbestellen":"")}. "+V.RestockNote(scarce.Key)).TrimEnd():  // ↳ Setzt way auf je nach scarce!=null entweder ($"{Valley… oder poor?"Menge…
                poor?"Menge verringern oder zuerst Ernte über „Handel & Vorräte“ verkaufen.":  // ↳ Vervollständigt die Zuweisung an way
                "Den genannten Artikel anpassen oder von der Liste nehmen.";  // ↳ Vervollständigt die Zuweisung an way
        }  // ↳ Ende von Bedingung blocked
        return payBrief=new(  // ↳ Liefert payBrief=new( For:empty?null:$"{q.Lines…
            For:empty?null:$"{q.Lines.Length} Artikel   ·   {units} Stück   ·   "+V.JourneyName(q.Leg,q.Yard),  // ↳ Übergibt empty?null:$"{q.Lines.Length} Artikel ·…
            Cost:empty?null:Euro.Show(q.Cost)+(poor?"   ·   Kasse "+Euro.Show(F.Money):"   ·   danach "+Euro.Show(F.Money-q.Cost)),  // ↳ Übergibt empty?null:Euro.Show(q.Cost)+(poor?" ·…
            Effect:blocked?null:"Ware wartet bezahlt im Markt. Abholung folgt separat.",  // ↳ Übergibt blocked?null:"Ware wartet bezahlt im Markt…
            // Die Sperre nennt den Fehlbetrag bereits. Eine eigene Zeile bleibt für den Fall ohne Sperrtext.
            Needs:poor&&!empty&&!blocked?$"Es fehlen {Euro.Show(q.Cost-F.Money)}":null,  // ↳ Übergibt poor&&!empty&&!blocked?$"Es fehlen {Euro…
            Block:blocked?q.Block:null,Way:way);  // ↳ Übergibt blocked?q.Block:null
    }  // ↳ Ende von PayBrief
    // BP-065.03 · The delivery board: who supplies which department, how long it takes and what is on the road.
    internal string[] SupplyBoardLines()=>[..V.SupplyBoard().Select(r=>$"{r.Supplier.Name} · {r.Supplier.Range} · {r.Status} · {SupplyBoardNext(r)}")];  // ↳ SupplyBoardLines liefert [..V.SupplyBoard().Select(r=>$"{r.Supplier…
    string SupplyBoardNext(SupplyRow row)=>row.Next==0?(row.Held?"Ware in Körben":"Regale voll"):  // ↳ Vor dem Bezahlen fehlt die Ware am Regal, ohne dass bereits nachbestellt wird.
        V.DayName(row.Next)+(row.OnOrder>0?$"   ·   {row.OnOrder} unterwegs":"");  // ↳ Zählt nur bereits aufgegebene Bestellungen als unterwegs.
    internal string SupplyBoardRoad(){  // ↳ Definiert SupplyBoardRoad mit Rückgabetyp string
        var loads=V.Arrivals().GroupBy(a=>a.Day).Take(3).Select(day=>  // ↳ Initialisiert loads mit ein Array aus V.Arrivals().GroupBy(a=>a.Day).Take(3)…
            V.DayName(day.Key)+": "+string.Join(", ",day.Take(3).Select(a=>$"{a.Load.Units} × {Valley.RangeGoods[a.Load.Key].Name}"))+(day.Count()>3?" …":"")).ToArray();  // ↳ Verknüpft die Teilausdrücke mit +
        return loads.Length==0?"Nichts unterwegs. Der Händler bestellt jede Nacht nach, was in den Regalen fehlt.":string.Join("     ·     ",loads);  // ↳ Liefert je nach loads.Length==0 entweder "Nichts unterwegs… oder string.Join(" · "…
    }  // ↳ Ende von SupplyBoardRoad
    // BP-065.21 · Today's offers and what starts tomorrow, in one sentence each.
    internal string SupplyBoardOffers(){  // ↳ Definiert SupplyBoardOffers mit Rückgabetyp string
        var lines=V.BargainBoard().ToArray();  // ↳ Initialisiert lines mit ein Array aus V.BargainBoard()
        return lines.Length==0?"Heute kein Angebot. Angebotstage stehen hier einen Tag vorher, das Postfach meldet den ersten Tag.":string.Join("     ·     ",lines);  // ↳ Liefert je nach lines.Length==0 entweder "Heute kein… oder string.Join(" · "…
    }  // ↳ Ende von SupplyBoardOffers
    // BP-065.22 · Pre-orders of the farm, as the delivery board shows them, and the suppliers whose vans came this morning.
    internal string[] SupplyBoardPreorders()=>[..V.Preorders.Select(V.PreorderLine)];  // ↳ SupplyBoardPreorders liefert [..V.Preorders.Select(V.PreorderLine)]
    internal string SupplyBoardDocked()=>string.Join(", ",V.Deliveries.Select(s=>s.Name));  // ↳ SupplyBoardDocked liefert string.Join(", ",V.Deliveries.Select(s=>s…
    void PreorderPanel(Action<string> select){  // ↳ Definiert die Aktion PreorderPanel
        T("VORBESTELLUNGEN",1062,188,300,16,Green);  // ↳ Zeichnet den Text „VORBESTELLUNGEN“
        int y=225;  // ↳ Initialisiert y mit 225
        foreach(var p in V.Preorders){  // ↳ Verarbeitet jedes p aus V.Preorders
            var ink=RowCard(new(1060,y,284,58),"Vorbestellung "+p.Key,()=>select(p.Key),tip:"Zeigt den Artikel im Katalog.");  // ↳ Initialisiert ink mit RowCard(new(1060,y,284,58),"Vorbestellung…
            T($"{p.Units} × {Valley.RangeGoods[p.Key].Name}",1074,y+19,176,16,ink);  // ↳ Ruft T auf
            T(Euro.Show(p.Price),1252,y+19,82,16,ink,false,false,true);  // ↳ Ruft T auf
            T(p.Ready?$"abholbereit bis Tag {p.Until}":$"Lieferung {V.DayName(p.Due)} (Tag {p.Due})",1074,y+41,260,15,p.Ready?Green:Fade);  // ↳ Ruft T auf
            CancelButton(1354,y,96,58,"Streichen",()=>App.Act(V.CancelPreorder(p.Key),true),size:15,control:"Vorbestellung streichen "+p.Key,  // ↳ Ruft CancelButton auf
                advice:"Streicht die Vorbestellung. Das kostet nichts.");  // ↳ Übergibt "Streicht die Vorbestellung. Das kostet…
            y+=66;  // ↳ Ergänzt y um 66
        }  // ↳ Ende von Schleife über V.Preorders
        var ready=V.QuoteReady();  // ↳ Initialisiert ready mit V.QuoteReady()
        bool any=ready.Lines.Length>0;  // ↳ Initialisiert any mit ready.Lines.Length>0
        Hint($"Bezahlt wird bei der Abholung, zum Preis vom Bestelltag. Die Ware liegt {Valley.HoldDays} Tage an der Ausgabe und geht danach zurück.",1061,y+22,386,Fade,15,19);  // ↳ Ruft Hint auf
        if(any){  // ↳ Führt den Zweig aus, wenn any
            int units=ready.Lines.Sum(l=>l.Units);  // ↳ Initialisiert units mit die Summe für ready.Lines
            bool poor=F.Money<ready.Cost;  // ↳ Initialisiert poor mit F.Money<ready.Cost
            var brief=new ActionBrief(  // ↳ Initialisiert brief mit ein neues Objekt vom Typ ActionBrief
                For:$"{ready.Lines.Length} Vorbestellung{(ready.Lines.Length==1?"":"en")}   ·   {units} Stück",  // ↳ Übergibt $"{ready.Lines.Length} Vorbestellung{…
                Cost:Euro.Show(ready.Cost)+(poor?"   ·   Kasse "+Euro.Show(F.Money):"   ·   danach "+Euro.Show(F.Money-ready.Cost)),  // ↳ Übergibt Euro.Show(ready.Cost)+(poor?" · Kasse "…
                Effect:ready.Block==""?"Ware wartet bezahlt an der Ausgabe. Abholung folgt separat.":null,  // ↳ Übergibt ready.Block==""?"Ware wartet bezahlt an…
                Block:ready.Block!=""?ready.Block:null,  // ↳ Übergibt ready.Block!=""?ready.Block:null
                Way:ready.Block==""?null:poor?"Zuerst Ernte über „Handel & Vorräte“ verkaufen oder eine Vorbestellung streichen.":null);  // ↳ Übergibt ready.Block==""?null:poor?"Zuerst Ernte…
            Brief("Vorbestellung bezahlen",brief);  // ↳ Ruft Brief auf
            BriefLines(brief with{For=null},1061,602,388,15,18);  // ↳ Ruft BriefLines auf
        }  // ↳ Ende von Bedingung any
        Button(1061,764,388,46,any?"Bezahlen   ·   "+Euro.Show(ready.Cost):"Bezahlen",()=>{  // ↳ Bietet „Vorbestellung bezahlen“ als Aktion an
            if(App.Act(V.PayPreorders(ready),true)){if(App.Sound)App.Audio.Delivery();RefreshCart();}  // ↳ Führt den Zweig aus, wenn App.Act(V.PayPreorders(ready),true)
        },true,ready.Block=="",size:18,control:"Vorbestellung bezahlen",  // ↳ Ende von anonyme Funktion
            advice:!any?"Noch liegt keine Vorbestellung an der Ausgabe. Das Postfach meldet die Ankunft.":ready.Block!=""?ready.Block:"Du bezahlst jetzt. Danach startest du hier die Abholung.");  // ↳ Übergibt !any?"Noch liegt keine Vorbestellung an…
    }  // ↳ Ende von PreorderPanel
    internal (string State,string Detail) ShelfOption(ShelfPlan plan){  // ↳ Stellt die Ausgabe der regulären Regalprognose gegenüber, ohne Bestände zusammenzuzählen.
        string key=plan.Key;int wanted=plan.Wanted;  // ↳ Bezieht den Vergleich auf die ausgewählte Packung.
        if(deliverySite!=0)return ("Baustellenlieferung","Vorbestellungen sind nur für die Abholung am Fachmarkt möglich.");  // ↳ Bietet bei Direktlieferungen keine Abholung als Bauauftrag an.
        string Saving(int units,decimal price){  // ↳ Vergleicht dieselbe Stückzahl inklusive Mengenstaffel.
            decimal difference=V.ListPrice(key,units)-price;  // ↳ Der Listenpreis ist keine Zusage für einen späteren Kauf.
            return difference>0?$" · {Euro.Show(difference)} unter Listenpreis":"";  // ↳ Nennt den tatsächlichen Vorteil ohne weiteren Rabatt.
        }  // ↳ Ende des Preisvergleichs.
        if(V.PreorderOf(key) is {} p){  // ↳ Bezahlte oder verfallene Vorbestellungen verschwinden aus dieser Abfrage.
            string when=p.Ready?$"abholbereit bis Tag {p.Until}":$"Lieferung für Tag {p.Due} geplant";  // ↳ Berücksichtigt den tatsächlichen Termin einschließlich Verschiebungen.
            string rest=p.Units==wanted?"Deckt die Wunschmenge":p.Units<wanted?$"Zur Wunschmenge fehlen {wanted-p.Units} Stück":$"{p.Units-wanted} Stück mehr als gewünscht";  // ↳ Vergleicht nur mit der zugesagten Menge.
            return ($"Vorbestellt · {p.Units} Stück · {Euro.Show(p.Price)} bei Abholung · {when}",rest+Saving(p.Units,p.Price));  // ↳ Der bestätigte Betrag gilt auch nach Ende des Angebots.
        }  // ↳ Ende der Lieferzusage.
        if(V.PendingPurchase is {FromShop:true} order&&order.Lines.Find(l=>l.Key==key) is {} line){  // ↳ Ein bezahlter Posten wird nicht erneut als offene Vorbestellung angeboten.
            var stock=DockAmounts(order,line);  // ↳ Liest dieselben Belegabschnitte wie die Warenausgabe.
            return ($"Bezahlt · {line.Units} Stück · {Euro.Show(line.Price)}",$"{stock.Ready} bereit · {stock.Moving} unterwegs · {stock.Done} entladen");  // ↳ Trennt die Abholung vom regulären Nachschub.
        }  // ↳ Ende der bezahlten Bestellung.
        if(wanted<=plan.Available)return ("Menge heute im Regal verfügbar","Vorbestellen kannst du nur Mengen über dem heutigen Regalbestand.");  // ↳ Die Regalware ist noch nicht reserviert.
        var request=V.QuotePreorder(key,wanted);  // ↳ Nutzt dieselben Grenzen, Rabatte und Lieferzeiten wie der Artikel.
        if(request.Block!="")return ("Vorbestellung nicht möglich",request.Block);  // ↳ Übernimmt den echten Sperrgrund.
        return ($"Unverbindliche Anfrage · {request.Units} Stück · {Euro.Show(request.Price)} bei Abholung · geplant für Tag {request.Day}",  // ↳ Nennt den Preis für die ganze Wunschmenge.
            "Zum Vorbestellen zurück zum Artikel"+Saving(request.Units,request.Price));  // ↳ Erst die ausdrückliche Bestätigung bindet den Preis.
    }  // ↳ Ende des Bezugsvergleichs.
    void ShelfDetails(){  // ↳ Vergleicht den gewählten Artikel mit dem bereits laufenden und noch geplanten Nachschub.
        var item=Valley.RangeGoods[product];  // ↳ Verwendet die Auswahl aus dem Katalog auch bei einer noch nicht übernommenen Menge.
        var plan=V.PlanShelf(product,storeQty);ShownShelf=plan;  // ↳ Liest den aktuellen Stand neu, ohne eine Einkaufsliste zu schreiben.
        var d=plan.Delivery;  // ↳ Verwendet den Liefertermin der bestehenden Nachschubplanung.
        Box(125,233,437,252,Leaf,14);Box(575,233,451,252,Leaf,14);  // ↳ Trennt die Verfügbarkeit heute vom Nachbestellbedarf des Markts.
        T("Regal heute",147,263,390,21,Ink,false,true);  // ↳ Benennt die gegenwärtige Regalbelegung.
        T("Nachbestellung",597,263,408,21,Ink,false,true);  // ↳ Benennt die Aufteilung der fehlenden Packungen.
        void Value(int x,int y,string caption,int number){  // ↳ Stellt alle Packungsmengen bündig neben ihren Bezeichnungen dar.
            T(caption,x,y,303,16,Ink);  // ↳ Benennt die Menge ohne Abkürzungen.
            T(number.ToString(),x+309,y,82,17,Green,false,true,true);  // ↳ Zeigt auch echte Nullbestände an.
        }  // ↳ Ende der Mengenzeile.
        Value(147,302,"Plätze für diesen Artikel",item.Shelf);  // ↳ Die Grenze gilt je Artikel und ist keine gemeinsame Lagerfläche.
        Value(147,338,"In deinem Wagen",plan.Cart);  // ↳ Hält den unbezahlten Anteil des Hofs fest.
        Value(147,374,"In Körben der Kundschaft",plan.Baskets);  // ↳ Verwendet nur die Gesamtmenge noch nicht bezahlter Einkäufe.
        Value(147,410,"Im Regal",plan.Free);  // ↳ Zählt die vorhandenen Stücke auch außerhalb der Verkaufssaison.
        Value(147,451,"Heute im Verkauf",plan.Available);  // ↳ Schließt saisonal gesperrte Artikel aus.
        Value(597,302,"Noch aufzufüllen",d.Missing);  // ↳ Fasst die drei folgenden, getrennten Mengen zusammen.
        Value(597,338,"Davon unterwegs",d.OnOrder);  // ↳ Nennt nur die bereits bestellten Stücke.
        Value(597,374,"Heute Nacht geplant",d.Tonight);  // ↳ Berücksichtigt den bereits unterwegs befindlichen Teil.
        Value(597,410,"Später noch zu bestellen",d.Later);  // ↳ Zeigt den offenen Rest nach der nächsten Nacht.
        Value(597,451,"Höchstens je Nacht",item.Refill);  // ↳ Erklärt den Grund für mehrere Teillieferungen.
        T(d.Next==0?"Kein Nachschub ausstehend":$"Erster Nachschub voraussichtlich {V.DayName(d.Next)} · Tag {d.Next} · {d.Units} Stück",127,518,894,20,Ink,false,true);  // ↳ Beschreibt die erste Teilmenge, ohne sie erneut auf die offenen Bestellungen zu schlagen.
        string status=d.Next==0?"":!plan.NextInSeason?" Am Liefertag außerhalb der Saison.":  // ↳ Eine Anlieferung allein löst keine Saisonfreigabe aus.
            plan.Shortfall==1?" Nach der ersten Lieferung fehlt ein Stück.":plan.Shortfall>1?$" Nach der ersten Lieferung fehlen {plan.Shortfall} Stück.":  // ↳ Benennt die Restlücke nach dem ersten Termin.
            plan.Wanted>plan.Available?" Mit dem ersten Nachschub würde die Menge reichen.":"";  // ↳ Bereits vorhandene Mengen brauchen keine Lieferzusage.
        T($"Wunsch {plan.Wanted} · heute kaufbar {plan.Available}.{status}",127,557,894,16,Ink);  // ↳ Vergleicht die ausgewählte Menge statt einer möglicherweise abweichenden Liste.
        string reason=d.Gap is {} gap&&d.Next>gap.Until?$"Engpass bis Tag {gap.Until}. ":d.Snow?"Schnee kann die Lieferung verzögern. ":"";  // ↳ Nennt angekündigte Verzögerungen aus der Lieferplanung.
        string offer=plan.OfferEnds?$"Das heutige Angebot endet an Tag {plan.OfferUntil} vor der Lieferung.":  // ↳ Warnt vor dem Ablauf eines für diesen Artikel geltenden Nachlasses.
            !plan.InSeason?V.SeasonBlock(product):V.OfferNote(product);  // ↳ Erklärt gegebenenfalls den heutigen Sortimentswechsel oder das Angebotsende.
        Hint(reason+offer,127,594,894,plan.OfferEnds||!plan.InSeason||reason!=""?Rust:Green,16,20);  // ↳ Hält Angebotsdatum und Lieferdatum getrennt.
        var option=ShelfOption(plan);  // ↳ Die Warenausgabe bleibt vom Nachschub ins Regal getrennt.
        T(option.State,127,640,894,16,Ink);  // ↳ Kennzeichnet Anfrage, Zusage, Sperre oder bereits bezahlte Ware.
        T(option.Detail,127,670,894,16,Green);  // ↳ Zeigt Vergleich oder Restmenge in einer eigenen Zeile.
        string note=S.Retail==null?"Dorfbesuche starten etwa mit dem Speichern der Einkaufsliste.":  // ↳ Erklärt den bisher unbenutzten Fachmarkt.
            "Ware in Körben wird erst nach Bezahlung nachbestellt.";  // ↳ Stellt den Unterschied zwischen Warenkorb und Nachbestellung klar.
        Hint(note+" Vorschau ohne weitere Käufe oder Rückgaben. Keine Reservierung.",127,700,894,Fade,14,21);  // ↳ Nur die Vorschau ist unverbindlich.
        LinkButton(125,741,325,42,"Zurück zum Artikel",()=>supplyBoard=false);  // ↳ Erhält Artikel, Wunschmenge, Liste und Filter beim Rückweg.
        T(d.Supplier.Name,470,762,534,17,Fade,false,false,true);  // ↳ Nennt den zuständigen Lieferanten des ausgewählten Artikels.
    }  // ↳ Ende der Artikeldetails.
    void SupplyBoardView(){  // ↳ Definiert die Aktion SupplyBoardView
        ShownShelf=null;  // ↳ Verwirft beim Zurückschalten den zuvor sichtbaren Regalstand.
        string target=shelfDetails?"Alle Lieferanten":"Regal & Nachschub";  // ↳ Benennt die jeweils erreichbare Gegenseite.
        LinkButton(125,170,287,40,target,()=>shelfDetails=!shelfDetails,control:target);  // ↳ Wechselt nur links zwischen Artikel und Lieferanten.
        T(Valley.RangeGoods[product].Name,430,190,595,18,Ink,false,true);  // ↳ Zeigt, welcher Artikel aus dem Katalog geprüft wird.
        if(shelfDetails){ShelfDetails();return;}  // ↳ Lässt Warenkorb und persönliche Vorbestellungen rechts unverändert.
        T("LIEFERANT",145,245,200,14,Fade);  // ↳ Zeichnet den Text „LIEFERANT“
        T("ABTEILUNGEN",352,245,280,14,Fade);  // ↳ Zeichnet den Text „ABTEILUNGEN“
        T("STAND",640,245,196,14,Fade);  // ↳ Zeichnet den Text „STAND“
        T("NACHSCHUB",806,245,206,14,Fade,false,false,true);  // ↳ Zeichnet den Text „NACHSCHUB“
        int y=262;  // ↳ Initialisiert y mit 262
        foreach(var row in V.SupplyBoard()){  // ↳ Verarbeitet jedes row aus V.SupplyBoard()
            var from=row.Supplier;  // ↳ Initialisiert from mit row.Supplier
            // A supplier with an offer opens its first reduced department, otherwise its first one.
            var first=row.Deal is {} deal&&deal.From<=F.Day?V.LeadingKinds(deal).DefaultIfEmpty(from.Kinds[0]).First():from.Kinds[0];  // ↳ Initialisiert first mit je nach row.Deal is {} deal&&deal… entweder V.LeadingKinds… oder from.Kinds[0]
            RowCard(new(125,y,901,46),"Lieferant "+from.Key,()=>{supplyBoard=false;storeGroup=(int)first+1;storePage=0;},  // ↳ Ruft RowCard auf
                tip:$"Zeigt die Abteilung {first} im Katalog.");  // ↳ Übergibt $"Zeigt die Abteilung {first} im Katalog."
            T(from.Name,145,y+23,200,17,Ink,false,true);  // ↳ Ruft T auf
            T(from.Range,352,y+23,280,15,Fade);  // ↳ Ruft T auf
            T(row.Status,640,y+23,196,16,row.Gap!=null||row.Snow?Rust:Green);  // ↳ Ruft T auf
            T(SupplyBoardNext(row),806,y+23,206,16,Ink,false,false,true);  // ↳ Ruft T auf
            y+=52;  // ↳ Ergänzt y um 52
        }  // ↳ Ende von Schleife über V.SupplyBoard()
        T("ANGEBOTE",127,640,300,14,Fade);  // ↳ Zeichnet den Text „ANGEBOTE“
        Hint(SupplyBoardOffers(),127,661,890,Ink,16,20);  // ↳ Ruft Hint auf
        T("UNTERWEGS",127,706,300,14,Fade);  // ↳ Zeichnet den Text „UNTERWEGS“
        if(SupplyBoardDocked() is {Length:>0} docked)T("Heute früh geliefert: "+docked,437,706,580,14,Fade,false,false,true);  // ↳ Ruft T auf, falls SupplyBoardDocked() is {Length:>0}…
        T(SupplyBoardRoad(),127,727,890,16,Ink);  // ↳ Ruft T auf
        Hint("Schnee hält jede Lieferung einen Tag auf. Ab der zweiten Jahreszeit hat in jeder Jahreszeit ein Lieferant für einige Tage einen Engpass, das Postfach kündigt ihn zwei Tage vorher an. Angebotstage dauern drei Tage, vor dem Sortimentswechsel räumen die Gärtnereien zwei Tage lang.",127,752,890,Fade,15,19);  // ↳ Ruft Hint auf
    }  // ↳ Ende von SupplyBoardView
    void PlantFromShelf(string key){  // ↳ Definiert die Aktion PlantFromShelf
        if(V.InStore(key)<1){App.Tell("Erst die Ware am Haus abladen.");return;}  // ↳ Führt den Zweig aus, wenn V.InStore(key)<1
        App.SwitchTool("build");  // ↳ Ruft App.SwitchTool mit "build" auf
        App.Bays=App.DepthRows=1;App.Fine=App.PlanTurn=0;  // ↳ Setzt App.Bays auf App.DepthRows=1
        if(Valley.Potted(key)){App.Plan="pot";App.PotKey=key;App.Pivot=new(50,50);}  // ↳ Setzt einen Kübel ab dem ersten Klick frei auf die Wiese.
        else{App.Plan="apple";App.Sapling=key;}  // ↳ Führt den Alternativzweig aus
        App.GoHome();App.RefreshSite();  // ↳ Ruft App.GoHome auf
    }  // ↳ Ende von PlantFromShelf
    void StoreReceipt(CollectOrder? order,bool active,Action<string> select){  // ↳ Definiert die Aktion StoreReceipt
        var route=haul!;  // ↳ Initialisiert route mit haul!
        bool paid=order!=null;  // ↳ Initialisiert paid mit order!=null
        // BP-065.23 · Die Ware geht vom Hauslager zum Markt. Erst die Übergabe bringt das Geld zurück.
        bool giving=order?.Leg==CargoLeg.Back;  // ↳ Initialisiert giving mit order?.Leg==CargoLeg.Back
        var receipt=order?.Lines.ToArray()??checkout!.Lines;  // ↳ Initialisiert receipt mit order?.Lines.ToArray… oder ersatzweise checkout!.Lines
        int pages=Math.Max(1,(receipt.Length+3)/4);  // ↳ Initialisiert pages mit den größeren Wert aus (1,(receipt.Length+3)/4)
        basketPage=Math.Min(basketPage,pages-1);  // ↳ Setzt basketPage auf den kleineren Wert aus (basketPage,pages-1)
        T(giving?"RÜCKGABE   /   ZUM MARKT":paid?"BEZAHLT   /   ABHOLUNG":"WARENKORB",1062,188,234,16,Green);  // ↳ Ruft T auf
        if(!paid&&checkout is {Block:"",Lines.Length:>0} quote)  // ↳ Nur eine aktuell bestellbare Liste hat eine überprüfbare Rechnung.
            LinkButton(1183,170,111,36,"Preise",()=>ExplainBasket(quote),size:16,control:"Warenkorbpreise",advice:"Zeigt je Listenposition den Einzelpreis, den Mengenrabatt und das wirksame Angebot.");  // ↳ Der Verweis neben der Überschrift gilt für die übernommenen Mengen.
        Button(1301,170,69,36,"‹",()=>basketPage--,  // ↳ Bietet „‹“ als Aktion an
            blocked:(basketPage>0)?null:"Du bist am Anfang der Liste.");  // ↳ Übergibt (basketPage>0)?null:"Du bist am Anfang der…
        Button(1381,170,69,36,"›",()=>basketPage++,  // ↳ Bietet „›“ als Aktion an
            blocked:(basketPage+1<pages)?null:"Es gibt keine weiteren Einträge.");  // ↳ Übergibt (basketPage+1<pages)?null:"Es gibt keine…
        int y=225;  // ↳ Initialisiert y mit 225
        foreach(var l in receipt.Skip(4*basketPage).Take(4)){  // ↳ Verarbeitet jedes l aus receipt.Skip(4*basketPage).Take(4)
            if(y>225)DrawLine(new(1068,y-3),new(1442,y-3),new Color(Edge,.34f),1);  // ↳ Ruft DrawLine auf, falls y>225
            var ink=RowFace(new(1060,y,390,37),"Position "+l.Key,()=>select(l.Key),l.Key==product);  // ↳ Initialisiert ink mit RowFace(new(1060,y,390,37),"Position "+l…
            T($"{l.Units} × {Valley.RangeGoods[l.Key].Name}",1074,y+19,246,16,ink);  // ↳ Ruft T auf
            if(!giving)T(Euro.Show(l.Price),1311,y+19,128,16,ink,false,true,true);  // ↳ Ruft T auf, falls !giving
            y+=42;  // ↳ Ergänzt y um 42
        }  // ↳ Ende von Schleife über receipt.Skip(4*basketPage)…
        if(receipt.Length==0)Hint("Wähle links einen Artikel aus und setze ihn mit der gewünschten Stückzahl auf deine Liste.",1062,258,379,Fade,18,24);  // ↳ Ruft Hint auf, falls receipt.Length==0
        if(paid){  // ↳ Führt den Zweig aus, wenn paid
            T(giving?$"{order!.Total()-order.Delivered-order.OnBoard} im Lager   ·   {order.OnBoard} unterwegs   ·   {order.Delivered} abgegeben":  // ↳ Ruft T auf
                $"{order!.Total()-order.Delivered-order.OnBoard} bereit   ·   {order.OnBoard} unterwegs   ·   {order.Delivered} am Hof",1061,417,388,17,Green,false,true);  // ↳ Ergänzt die Argumente von T
        }else{  // ↳ Ende von Bedingung paid
            T($"{Metric(checkout!.Grams/1000d)} kg   ·   {Metric(checkout.Millilitres/1000d)} l   ·   {Euro.Show(checkout.Cost)}",1061,417,389,20,Green,false,true);  // ↳ Ruft T auf
        }  // ↳ Ende von Alternativzweig
        if(active){  // ↳ Führt den Zweig aus, wenn active
            var person=S.People[order!.Carrier];  // ↳ Initialisiert person mit S.People[order!.Carrier]
            T(person.Name+"   /   "+Valley.Label(person.Jobs[0].Tool),1061,472,389,18,Ink);  // ↳ Ruft T auf
            Hint(giving?order.OnBoard>0?"Beim Stoppen wird die aktuelle Ladung noch am Markt abgegeben.":"Ein Stopp lässt die Ware im Hauslager.":  // ↳ Ruft Hint auf
                order.OnBoard>0?"Beim Stoppen wird die aktuelle Ladung noch bis ans Haus gebracht.":"Ein Stopp lässt die Ware bezahlt am Markt.",1061,523,385,Fade,17,23);  // ↳ Verknüpft die Teilausdrücke mit >
            Button(1061,613,388,45,"Tour verfolgen",()=>{App.Open("");View.Track(person);},true);  // ↳ Bietet „Tour verfolgen“ als Aktion an
            CancelButton(1061,676,388,45,"Weitere Wege stoppen",()=>{V.Cancel(person==V.Helper);App.Act(Bloom.Result.Yes(V.Message));RefreshCart();},control:"Einkauf stoppen",  // ↳ Ruft CancelButton auf
                advice:giving?order.OnBoard>0?"Die aktuelle Ladung wird noch abgegeben. Der Rest bleibt im Hauslager.":"Die Ware bleibt im Hauslager. Du kannst die Rückgabe später fortsetzen oder an der Ausgabe beenden.":  // ↳ Übergibt giving?order.OnBoard>0?"Die aktuelle…
                    order.OnBoard>0?"Die aktuelle Ladung kommt noch ans Haus. Der Rest bleibt bezahlt am Markt.":"Die Ware bleibt bezahlt am Markt. Du kannst die Abholung später neu starten.");  // ↳ Verknüpft die Teilausdrücke mit >
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung active
        ChoiceButton(1061,447,182,41,"Selbst abholen",()=>{staffPickup=false;RefreshCart();},!staffPickup,size:16);  // ↳ Ruft ChoiceButton auf
        ChoiceButton(1254,447,195,41,"Mira beauftragen",()=>{staffPickup=true;RefreshCart();},staffPickup,size:16);  // ↳ Ruft ChoiceButton auf
        string capacity=route.Capacity switch{Valley.HandLimit=>"Hand",Valley.BasketLimit=>"Korb",_=>"Schubkarre"};  // ↳ Initialisiert capacity mit den passenden Fall für route.Capacity
        T($"{capacity}    ·    {route.Capacity} Stück   /   {route.Kg} kg   /   {route.Litres} l",1061,516,391,16,Ink);  // ↳ Ruft T auf
        if(route.Loads.Length>0){  // ↳ Führt den Zweig aus, wenn route.Loads.Length>0
            T($"{route.Loads.Length} Wege   ·   {Metric(route.Metres)} m   ·   ca. {Math.Ceiling(route.Minutes)} Min.",1061,545,390,17,Green);  // ↳ Ruft T auf
            var load=route.Loads[0];  // ↳ Initialisiert load mit route.Loads[0]
            T($"Erste Ladung   {load.Units} Stück   ·   {Metric(load.Grams/1000d)} kg",1061,574,390,16,Ink);  // ↳ Ruft T auf
        }  // ↳ Ende von Bedingung route.Loads.Length>0
        if(!paid){  // ↳ Führt den Zweig aus, wenn !paid
            // Am Auslöser: Kosten und Rest in der Kasse, Wirkung, Sperre und der konkrete Ausweg.
            var brief=PayBrief(checkout!);  // ↳ Initialisiert brief mit PayBrief(checkout!)
            Brief("Fachmarkt bezahlen",brief);  // ↳ Ruft Brief auf
            // Bis zu sechs Zeilen stehen frei über den beiden Schaltflächen.
            BriefLines(brief with{For=null},1061,602,388,15,18);  // ↳ Ruft BriefLines auf
            if(deliverySite==0)Button(1061,716,388,40,"Liste speichern & Route ansehen",()=>{  // ↳ Bietet „Liste speichern & Route ansehen“ als Aktion an, falls deliverySite==0
                if(!App.Act(V.SaveBasket(shoppingList)))return;  // ↳ Beendet den Aufruf, falls !App.Act(V.SaveBasket(shoppingList))
                ProjectTour(0,false);  // ↳ Ruft ProjectTour auf
            },false,shoppingList.Count>0,size:17,control:"Einkaufsroute",  // ↳ Ende von anonyme Funktion
                advice:shoppingList.Count==0?"Lege zuerst Artikel auf die Liste.":"Liste sichern, im Markt selbst abholen und erst an der Kasse zahlen.");  // ↳ Übergibt shoppingList.Count==0?"Lege zuerst Artikel…
            else T(orderReserve>0?$"Rücklage für den Materialkauf   ·   {Euro.Show(orderReserve)}":"Für den Regalweg im Bauplan „Marktroute“ wählen.",1061,736,388,15,Fade);  // ↳ Führt den Alternativzweig aus
            FaceButton(unlisted?FaceRole.Secondary:FaceRole.Confirm,new(1061,764,388,46),"Direkt bestellen   ·   "+Euro.Show(checkout!.Cost),()=>{  // ↳ Ruft FaceButton auf
                if(App.Act(V.Checkout(checkout),true)){if(App.Sound)App.Audio.Delivery();RefreshCart();}  // ↳ Führt den Zweig aus, wenn App.Act(V.Checkout(checkout),true)
            },false,checkout.Block=="",18,"Fachmarkt bezahlen",checkout.Block!=""?checkout.Block:"Du bezahlst jetzt. Abholung und Transport folgen separat.");  // ↳ Ende von anonyme Funktion
        }else if(staffPickup&&!V.Shift){  // ↳ Ende von Bedingung !paid
            Hint(route.Block!=""?route.Block:$"Noch {4-S.Trips} Wege in Miras Schicht. Rest bleibt im Markt.",1061,612,386,Ink,17,22);  // ↳ Ruft Hint auf
            bool afford=F.Money>=Valley.ShiftCost;  // ↳ Initialisiert afford mit F.Money>=Valley.ShiftCost
            Brief("Schicht buchen",new(For:"Mira · heute bis zu vier Marktwege",  // ↳ Ruft Brief auf
                Cost:Euro.Show(Valley.ShiftCost)+(afford?"   ·   danach "+Euro.Show(F.Money-Valley.ShiftCost):""),  // ↳ Übergibt Euro.Show(Valley.ShiftCost)+(afford?" ·…
                Needs:afford?null:$"Kasse {Euro.Show(F.Money)}   ·   es fehlen {Euro.Show(Valley.ShiftCost-F.Money)}",  // ↳ Übergibt afford?null:$"Kasse {Euro.Show(F.Money)} ·…
                Way:afford?null:"Selbst abholen kostet nichts. Oder zuerst Ernte verkaufen."));  // ↳ Übergibt afford?null:"Selbst abholen kostet nichts.…
            ConfirmButton(1061,688,388,48,"Mira buchen   ·   "+Euro.Show(Valley.ShiftCost),()=>{  // ↳ Ruft ConfirmButton auf
                if(App.Act(V.Hire(),true))RefreshCart();  // ↳ Ruft RefreshCart auf, falls App.Act(V.Hire(),true)
            },  // ↳ Ende von anonyme Funktion
                blocked:afford?null:$"Es fehlen {Bloom.Euro.Show(Valley.ShiftCost-F.Money)}. Prüfe die Hofkasse.",control:"Schicht buchen");  // ↳ Übergibt afford?null:$"Es fehlen {Bloom.Euro.Show…
        }else{  // ↳ Ende von Bedingung staffPickup&&!V.Shift
            Hint(route.Block!=""?route.Block:giving?"Das Geld kommt bei der Abgabe am Markt. Beenden kannst du die Rückgabe an der Ausgabe.":  // ↳ Ruft Hint auf
                staffPickup?$"Noch {4-S.Trips} Wege in Miras Schicht. Rest bleibt im Markt.":"Erst nach Entladung am Ziel ist die Ware nutzbar.",1061,612,386,Ink,17,22);  // ↳ Ergänzt die Argumente von Hint
            if(route.Loads.Length>1)SwitchButton(1061,665,388,38,"Nur eine Fahrt",()=>oneLoad=!oneLoad,oneLoad,size:16,control:"Teilabholung",  // ↳ Ruft SwitchButton auf, falls route.Loads.Length>1
                advice:oneLoad?"Es wird nur die erste Ladung geholt. Der Rest bleibt bezahlt am Markt.":"Alle Ladungen werden nacheinander geholt.");  // ↳ Übergibt oneLoad?"Es wird nur die erste Ladung…
            Button(1061,718,388,48,giving?"Rückgabe fortsetzen":"Abholung starten",()=>{  // ↳ Bietet „Abholung starten“ als Aktion an
                if(App.Act(V.CollectGoods(staffPickup,!oneLoad),true)){  // ↳ Führt den Zweig aus, wenn App.Act(V.CollectGoods(staffPickup…
                    App.Open("");View.Track(staffPickup?V.Helper:V.Player);  // ↳ Ruft App.Open mit "" auf
                }  // ↳ Ende von Bedingung App.Act(V.CollectGoods…
            },true,route.Block=="",control:"Abholung starten",advice:route.Block!=""?route.Block:giving?"Die Ware geht vom Hauslager zum Markt.":"Ware wird erst am Ziel nutzbar.");  // ↳ Ende von anonyme Funktion
        }  // ↳ Ende von Alternativzweig
        T(V.JourneyName(order?.Leg??checkout!.Leg,order?.Yard??checkout!.Yard),1061,paid?796:828,385,15,Fade);  // ↳ Ruft T auf
    }  // ↳ Ende von StoreReceipt
}  // ↳ Ende von Hud
