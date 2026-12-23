using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    bool planningSeed;  // ↳ Legt planningSeed vom Typ bool an
    sealed record SeedBasketOrigin(SeedDraft Plan,int Page);  // ↳ Merkt nur den Ausgang der Ansicht, keine Preise oder Bestände.
    SeedBasketOrigin? seedOrigin;  // ↳ Gilt nur auf dem direkten Weg zwischen Saatbedarf und unbezahltem Korb.
    bool refocusSeed;  // ↳ Wartet auf die tatsächlich verfügbaren Tasten der neu geprüften Saatplanung.
    internal bool PlanningSeed=>planningSeed&&App.Panel=="seeds";  // ↳ Im Saatbedarf ist die Welt nur zur Orientierung sichtbar.
    internal bool BackFromSeedDemand(){  // ↳ Escape und die Rückkehrtasten verwenden dieselbe Prüfung.
        if(!PlanningSeed)return false;  // ↳ Nur der geöffnete Saatplan besitzt diesen Rückweg.
        if(seedOutlet!=OutletPage.Closed){BackFromOutlet();return true;}  // ↳ Esc führt von der Quelle zur Übersicht und dann zum unveränderten Saatplan.
        if(seedArea!=0&&(V.Diary.Sowing?.Site!=seedArea||V.ReviewSowing().Demand==null))seedArea=0;  // ↳ Löst nur eine überholte Auswahl, ohne den gemerkten Saatplan zu löschen.
        planningSeed=false;return true;  // ↳ Behält Kultur, Dichte, Seitennummer und Kameraziel bei.
    }  // ↳ Ende der Rückkehr zur Saatwahl.
    int desiredBeds=1;  // ↳ Initialisiert desiredBeds mit 1
    int seedArea;  // ↳ Null steht für eine freie Mengenplanung ohne festes Beet.
    BedSlice? seedSlice;  // ↳ Eine Teilung kann den bisherigen Bereich trotz gleicher Kennung ersetzen.
    void ChooseSeedsAt(Site site){  // ↳ Übernimmt die genaue Kennung aus Inspektor oder Kontextmenü.
        App.SwitchTool("sow");  // ↳ Öffnet die normale Saatwahl mit allen Kulturen und Pflanzabständen.
        if(F.Find(site.Id) is {Crop:""}){seedArea=site.Id;seedSlice=site.Form?.Slice;}  // ↳ Hält den beim Öffnen gewählten Zuschnitt für die Saatwahl fest.
    }  // ↳ Ende der Saatwahl am Beet.
    void ResumeSeedPlan(SeedDraft plan,SeedBasketOrigin? origin=null,bool keyboard=false){  // ↳ Unterscheidet die Rückkehr vom erstmaligen Öffnen des gemerkten Beets.
        seedOrigin=origin;refocusSeed=origin!=null&&keyboard;  // ↳ Die Maus benötigt keine Tastaturmarkierung.
        App.Crop=plan.Crop;App.Density=plan.Density;SyncSeeds();  // ↳ Zeigt wieder die ursprüngliche Kultur auf ihrer Seite.
        seedArea=plan.Site;seedSlice=plan.Slice;planningSeed=true;desiredBeds=1;  // ↳ Behält beim Wiedereinstieg den ursprünglich gemerkten Zuschnitt.
        if(origin!=null){seedPage=origin.Page;App.Selected=plan.Site;return;}  // ↳ Behält die durchblätterte Seite und den Blickwinkel ohne erneute Zentrierung.
        if(V.By(plan.Site) is {} b&&b.Form?.Slice==plan.Slice)App.Focus(b);  // ↳ Nach einer Vereinigung wird keine Ersatzfläche fokussiert.
    }  // ↳ Ende des Wiedereinstiegs.
    void SeedBasket(string key,SeedDemand d){  // ↳ Nutzt für beide Rechenwege denselben unverbindlichen Einkaufsentwurf.
        var origin=PlanningSeed&&seedArea!=0&&V.Diary.Sowing is {} plan&&plan.Site==seedArea&&plan.Crop==key&&V.PendingPurchase==null?new SeedBasketOrigin(plan,seedPage):null;  // ↳ Eine freie Mengenplanung ist kein flächenbezogener Rückweg.
        bool resume=origin!=null&&ReferenceEquals(seedOrigin?.Plan,origin.Plan);  // ↳ Auch ein neu angelegter inhaltsgleicher Plan beginnt mit einer eigenen Suche.
        var filters=(storeSearch,storePage,storeGroup,storeOrder,listedOnly,starsOnly,storedOnly);  // ↳ Hält nur die letzte Katalogansicht über den normalen Marktaufruf fest.
        OpenStore(pane:StorePane.Basket);  // ↳ Baut den Korb weiterhin aus den aktuellen Posten auf.
        seedOrigin=origin;  // ↳ Erst nach dem Menüwechsel gilt der neu gewählte Rückweg.
        if(resume)(storeSearch,storePage,storeGroup,storeOrder,listedOnly,starsOnly,storedOnly)=filters;  // ↳ Der Katalog begrenzt die Seite wieder anhand der aktuellen Treffer.
        shoppingList.RemoveAll(l=>Valley.SeedOf(l.Key)==key&&!Valley.IsTradeVariety(l.Key));  // ↳ Ersetzt Einzelportionen und Großpackungen der Kultur, Sortensaat im Wagen bleibt und zählt im Bedarf mit.
        shoppingList.AddRange(d.Target);  // ↳ Ruft shoppingList.AddRange mit d.Target auf
        product=d.Target[0].Key;storeQty=d.Target[0].Units;basketPage=(shoppingList.Count-d.Target.Length)/4;  // ↳ Setzt product auf d.Target[0].Key
        RefreshCart();  // ↳ Ruft RefreshCart auf
    }  // ↳ Ende der Übernahme.
    (CollectOrder Order,SeedDraft? Plan,string Crop,string Key)? dockSeed;  // ↳ Nur beim direkten Weg vom Saatbedarf zur Ausgabe gilt diese Vorauswahl.
    static int OpenSeedLine(CollectOrder order,string crop)=>order.Lines.FindIndex(line=>  // ↳ Beide Einkaufswege prüfen denselben noch offenen Belegposten.
        Valley.SeedOf(line.Key)==crop&&DockAmounts(order,line).Done<line.Units);  // ↳ Eine entladene Einzelportion verdeckt keine ausstehende Großpackung.
    void SeedPickup(string crop){  // ↳ Behält beim Weg vom Saatbedarf zum Transport die passende Packung im Blick.
        Launch("pickup");  // ↳ Der bisherige Weg entscheidet zwischen Hallenausgabe und Fachmarkt.
        if(V.PendingPurchase is not {FromShop:true} order)return;  // ↳ Rückgaben und Hoftransporte behalten ihre eigenen Wege.
        int index=OpenSeedLine(order,crop);  // ↳ Eine laufende Fahrt zählt erst nach dem Entladen als erledigt.
        if(index<0){App.Tell("Für diese Kultur ist keine Saat mehr unterwegs. Prüfe die übrige Lieferung.");return;}  // ↳ Andere Artikel nicht als passende Saat kennzeichnen.
        if(order.InHall&&App.Panel=="hall"){  // ↳ Die Kasse führt zuerst an die Rampe.
            dockSeed=(order,V.Diary.Sowing,crop,order.Lines[index].Key);cartPage=index/3;  // ↳ In der Halle stehen drei Positionen auf jeder Seite.
        }else if(shopping)ShowPickupLine(order,index);  // ↳ Der Fachmarkt öffnet den Marktkorb unmittelbar.
    }  // ↳ Ende der Artikelauswahl für die Abholung.
    void ShowPickupLine(CollectOrder order,int index){  // ↳ Nur eine Belegposition hervorheben, niemals einen Artikel nachbestellen.
        product=order.Lines[index].Key;basketPage=index/4;  // ↳ Im Marktkorb stehen vier Positionen auf jeder Seite.
        storeQty=shoppingList.Find(line=>line.Key==product)?.Units??1;  // ↳ Übernimmt nur die bereits gemerkte Einkaufsmenge und löst keinen Nachkauf aus.
    }  // ↳ Ende der Belegauswahl.
    void OpenPickupPlan(CollectOrder order){  // ↳ An der Rampe kann sich die Ladung seit der ersten Anzeige geändert haben.
        if(V.PendingPurchase!=order){App.Tell("Die Abholung hat sich geändert. Prüfe die Ausgabe erneut.");return;}  // ↳ Kein Wechsel auf eine fremde oder abgeschlossene Bestellung.
        var target=dockSeed;OpenStore();  // ↳ Alle bisherigen Wege ohne Saatwunsch öffnen weiterhin den normalen Transportplan.
        if(target is not {} pick||pick.Order!=order)return;  // ↳ Keine Übernahme von einem anderen Auftrag oder Hof.
        int index=ReferenceEquals(pick.Plan,V.Diary.Sowing)?OpenSeedLine(order,pick.Crop):-1;  // ↳ Nur den noch gültigen Wunsch weiterverfolgen.
        if(index<0){  // ↳ Ist diese Saat schon angekommen, bleibt die tatsächlich offene Ware im Blick.
            index=order.Lines.FindIndex(line=>DockAmounts(order,line).Done<line.Units);  // ↳ Die erste noch nicht entladene Position ist der Ersatzweg.
            App.Tell("Die Auswahl hat sich geändert. Prüfe die restliche Lieferung.");  // ↳ Die Änderung ausdrücklich nennen.
        }  // ↳ Ende der Ersatzwahl.
        if(index>=0)ShowPickupLine(order,index);  // ↳ Ohne Geld-, Waren- oder Auftragsbuchung zum passenden Nutzungslink.
    }  // ↳ Ende der Rückkehr in den Marktkorb.
    void SeedSupply(string crop){  // ↳ Wählt eine offene Saatbestellung oder den Nachschub der gesuchten Kultur.
        var request=V.Preorders.FirstOrDefault(p=>Valley.SeedOf(p.Key)==crop);  // ↳ Berücksichtigt Einzelportionen und Großpackungen.
        OpenStore(pane:request==null?StorePane.Supply:StorePane.Preorders);  // ↳ Bereitet die Sichtprüfung vor, ohne die Einkaufsliste zu ergänzen.
        product=request?.Key??crop;storeQty=request?.Units??1;  // ↳ Zeigt Menge und Packung der Zusage am richtigen Artikel.
    }  // ↳ Weder Vorbestellung noch Zahlung erfolgen automatisch.
    enum OutletPage {Closed,Overview,Harvest,Stock,Pickup,Market,Farms}  // ↳ Die Absatzseiten sind nur Ansicht und gehören nicht in den Spielstand.
    OutletPage seedOutlet;  // ↳ Die bestehende Saatplanung bleibt auch beim Lesen geöffnet.
    int pickupIndex;  // ↳ Nur der ausgewählte Abend wird gemerkt, keine Zahlen aus einer veralteten Vorschau.
    SeedOutlet? shownSeedMarket;  // ↳ Nur die Bedienprobe liest die gerade gezeichnete Prognose.
    internal SeedOutlet? DisplayedSeedMarket=>PlanningSeed&&seedOutlet==OutletPage.Market?shownSeedMarket:null;  // ↳ Außerhalb der Ansicht gibt es keinen aktuellen Marktblick.
    void BackFromOutlet(){  // ↳ Maustaste und Escape nutzen dieselben Schritte.
        seedOutlet=seedOutlet==OutletPage.Overview?OutletPage.Closed:OutletPage.Overview;  // ↳ Die Rückkehr ändert weder Aussaat noch Einkauf.
    }  // ↳ Ende des Rückwegs.
    void SeedOutletPanel(SeedDraft plan){  // ↳ Alle Zahlen aus derselben aktuellen Berechnung für genau diesen Bereich lesen.
        Side("Saatplan   /   Absatz",seedOutlet switch{OutletPage.Harvest=>"Erste Ernte",OutletPage.Stock=>"Lager und Beete",OutletPage.Pickup=>"Abholung",OutletPage.Market=>"Verkaufswege",OutletPage.Farms=>"Nachbarhöfe",_=>"Absatz prüfen"},608);  // ↳ Gleiche Position und Größe wie beim Saatplan.
        T($"{Valley.Content.Goods[plan.Crop].Name}   ·   Bereich {plan.Site}",Left,238,Span,18,Green,false,true);  // ↳ Die ausgewählte Teilfläche bleibt erkennbar.
        if(App.Testing){shownSeedMarket=null;DisplayedSeedFit="";}  // ↳ Auch bei inzwischen belegtem Beet keine veralteten Angaben melden.
        if(V.SowingOutlet(plan) is not {} p){  // ↳ Ein belegtes oder verändertes Ziel zeigt keine alten Zahlen.
            Hint("Die Fläche passt nicht mehr zum Saatplan. Prüfe das Beet und wähle einen freien Bereich.",Left,300,Span,Rust,17,25);  // ↳ Der Saatplan bietet die erneute Wahl an.
            Button(Left,655,Span,44,"Zum Saatplan",()=>seedOutlet=OutletPage.Closed);return;  // ↳ Keine andere Fläche automatisch auswählen.
        }  // ↳ Ende der Prüfung des Saatziels.
        if(seedOutlet==OutletPage.Overview){  // ↳ Das Ergebnis wird vor den vier zugänglichen Quellen gezeigt.
            Box(Left,260,Span,70,Pine,12);  // ↳ Menge und Bedeutung gemeinsam hervorheben.
            T($"{p.Unsecured} von {p.Units} Stück",Left+14,281,Span-28,22,Milk,false,true);  // ↳ Auch bei vollständig zuordenbarer Ernte bleibt der Bezugswert sichtbar.
            T("ohne feste Abnahme",Left+14,311,Span-28,17,Milk);  // ↳ Ein Absatzrisiko ist kein sicherer Verderb.
            Button(Left,336,Span,39,$"Erste Ernte · {p.Units} Stück  ›",()=>seedOutlet=OutletPage.Harvest,size:17,control:"Absatz Ernte");  // ↳ Die Quelle erläutert Saatbeginn, Güte und Frische.
            Button(Left,379,Span,39,$"Lager heute · {p.Storage} frei  ›",()=>seedOutlet=OutletPage.Stock,size:17,control:"Absatz Lager");  // ↳ Freie Plätze und verfügbare Ware auseinanderhalten.
            Button(Left,422,Span,39,p.Pickups.Count==0?"Kein Vertrag dafür  ›":$"Für Abholung · bis zu {p.Allocated}  ›",()=>seedOutlet=OutletPage.Pickup,size:17,control:"Absatz Abholung");  // ↳ Die Zuordnung hängt von Frist und Güte ab.
            Button(Left,465,Span,39,"Verkaufswege  ›",()=>seedOutlet=OutletPage.Market,size:17,control:"Verkaufswege",advice:"Heutigen Preis, freie Vorräte und Kaufanfragen mit der geplanten Ernte vergleichen.");  // ↳ Auch bei vollständig zugeteilter Ernte lässt sich der Markt prüfen.
            Button(Left,508,Span,39,"Nachbarhöfe  ›",()=>seedOutlet=OutletPage.Farms,size:17,control:"Nachbarhöfe",advice:"Geplante Lieferungen derselben Kultur am Regionalmarkt mit deiner ersten Ernte vergleichen.");  // ↳ Erschließt die freiwillige Planung ohne Eingriff in die Betriebsführung.
            Hint(p.Reason,Left,565,Span,p.Frost?Rust:Ink,16,22);  // ↳ Die Fachlogik liefert die konkrete Einschränkung dieses Plans.
            T("Schätzung   ·   keine Reservierung",Left,634,Span,15,Fade);  // ↳ Die Ansicht gibt weder Ware noch Geld frei.
        }else if(seedOutlet==OutletPage.Farms){  // ↳ Zeigt auch beim Wechsel der Freigabe immer den aktuellen Plan.
            NeighbourOutlet(plan.Crop,p);  // ↳ Die Ernte stammt aus demselben Entwurf wie bei den Vertragsabholungen.
        }else if(seedOutlet==OutletPage.Market){  // ↳ Dieselbe Saatprognose liefert die derzeitigen Marktdaten.
            SeedMarketPanel(p);  // ↳ Der gemeinsame Rückweg führt wieder zur Absatzübersicht.
        }else if(seedOutlet==OutletPage.Harvest){  // ↳ Zeigt die Annahmen der ersten Ernte und den Rechenweg für den offenen Rest.
            T($"Bei Saat heute an Tag {F.Day}",Left,288,Span,18,Ink);  // ↳ Der Saatbeginn ist eine Annahme.
            T($"Frühestens an Tag {p.Earliest}",Left,328,Span,19,Green,false,true);  // ↳ Der Erntetermin kann sich bei ausbleibender Pflege verschieben.
            T($"{p.Units} Stück   ·   Güte {Valley.Content.Quality[p.Grade]}",Left,365,Span,17,Ink);  // ↳ Menge und Güte gehören zur gleichen Ernte.
            Hint($"Bei guter Pflege und sofortiger Ernte im Haus ohne Kühlung bis einschließlich Tag {p.Until} nutzbar.",Left,405,Span,Ink,16,23);  // ↳ Den letzten nutzbaren Tag ausdrücklich einschließen.
            T(p.Frost?"Frost gefährdet die Ernte.":"Wetter und Pflege können das ändern.",Left,493,Span,16,p.Frost?Rust:Fade);  // ↳ Auch bei gutem Wetter keine Ernte garantieren.
            Hint($"Von {p.Units} Stück passen bis zu {p.Allocated} zu Abholungen. Für {p.Unsecured} Stück ist der Absatz noch offen.",Left,538,Span,Ink,17,24);  // ↳ Die Differenz bleibt nachvollziehbar.
        }else if(seedOutlet==OutletPage.Stock){  // ↳ Vorrat und Kapazität gelten für den heutigen Bestand.
            T($"Heute {p.Storage} freie Plätze",Left,290,Span,20,Green,false,true);  // ↳ Kein Lagerplatz wird für den Erntetag reserviert.
            Hint("Freie Kapazität im Hoflager. Bis zur Ernte kann sich der Platz ändern.",Left,333,Span,Ink,16,23);  // ↳ Erläutert die zeitliche Grenze der Auskunft.
            T($"Im Haus frei   ·   {p.Stock} Stück",Left,410,Span,18,Ink);  // ↳ Nur verfügbare Ware derselben Kultur berücksichtigen.
            Hint(p.Pickups.Count==0?"Alle Güten zählen. Gebundene Ware bleibt außen vor.":"Ab der Mindestgüte des Vertrags. Gebundene Ware zählt nicht.",Left,449,Span,Ink,16,23);  // ↳ Mindestgüte nur bei einem Vertrag voraussetzen.
            if(p.Pickups.Count>0){  // ↳ Eine Vertragsprognose braucht einen Abholtermin.
                T($"Andere Beete   ·   {p.Growing} Stück",Left,538,Span,18,Ink);  // ↳ Noch wachsende Ware nicht als Lagerbestand zählen.
                Hint("Passende Ernten für die Termine zählen je einmal. Geschützte Zucht bleibt frei.",Left,577,Span,Fade,16,22);  // ↳ Keine Mehrfachdeckung derselben prognostizierten Ernte.
            }  // ↳ Ende der Bestandsauskunft.
        }else if(p.Pickups.Count==0){  // ↳ Nachfrage allein stellt keine Zusage dar.
            T("Noch keine feste Abnahme",Left,299,Span,20,Ink,false,true);  // ↳ Ohne Termin ist die gesamte Menge offen.
            Hint("Für diese Kultur gibt es keinen offenen Abholtermin. Prüfe vor dem Verkauf die Nachfrage im Dorf.",Left,355,Span,Ink,17,25);  // ↳ Die nächste Entscheidung bleibt bei der Hofleitung.
            Hint("Was die Haushalte heute ausgeben können, ist keine Zahlungszusage für den Erntetag.",Left,496,Span,Fade,16,24);  // ↳ Keine Fortschreibung eines Tagesbudgets.
        }else{  // ↳ Jeder vereinbarte Abend kann einzeln nachgerechnet werden.
            pickupIndex=Math.Clamp(pickupIndex,0,p.Pickups.Count-1);  // ↳ Auf Änderungen der verbleibenden Termine reagieren.
            var pick=p.Pickups[pickupIndex];  // ↳ Alle Teilmengen gehören zum selben Termin.
            if(App.Testing)DisplayedOutlet=(p,pick);  // ↳ Die Probe liest dieselben Werte wie die Anzeige, ohne die Prognose erneut anzufordern.
            T($"Alle Termine   ·   {p.Required} Stück nötig",Left,277,Span,17,Ink);  // ↳ Gesamte Verpflichtung von der einzelnen Abholung trennen.
            Button(Left,304,52,40,"‹",()=>pickupIndex--,enabled:pickupIndex>0,control:"Frühere Abholung");  // ↳ Die erste Abholung besitzt keinen Vorgänger.
            T($"Tag {pick.Day}   ·   {pickupIndex+1}/{p.Pickups.Count}",Left+56,324,Span-112,17,Green,true,true);  // ↳ Tag und Position in der Folge der Abende.
            Button(Left+Span-52,304,52,40,"›",()=>pickupIndex++,enabled:pickupIndex+1<p.Pickups.Count,control:"Spätere Abholung");  // ↳ Nur noch vereinbarte Termine anbieten.
            T($"{pick.Required} Stück ab Güte {Valley.Content.Quality[pick.Grade]}",Left,378,Span,17,Ink);  // ↳ Menge und Mindestgüte laut Vertrag.
            T($"Im Haus {pick.Stock}   ·   aus Beeten {pick.Growing}",Left,409,Span,16,Ink);  // ↳ Trennt Lager und bereits angebaute Ware vom Saatplan.
            T($"Aus dem Plan passend   ·   {pick.PlanReady}",Left,440,Span,16,Ink);  // ↳ Zeigt auch passende Stücke, die für eine volle Übergabe nicht reichen.
            T($"Davon zur Abholung   ·   {pick.Planned}",Left,472,Span,17,Green,false,true);  // ↳ Nennt nur den voraussichtlich abgeholten Anteil aus dem Plan.
            T($"Zur Vollmenge fehlen   ·   {pick.Missing}",Left,504,Span,16,pick.Missing>0?Rust:Ink);  // ↳ Vergleicht die geforderte Menge mit allen passenden Quellen vor der Abholung.
            T(pick.PartialFrom is int threshold?$"Teilabholung ab {threshold} Stück":pick.Partial?"Teilabholung vereinbart":"Nur vollständige Abholung",Left,536,Span,16,Ink,false,true);  // ↳ Der Plan nennt die tatsächliche Mindestzahl am Abholtag.
            Hint("Nur frische Ware ab Mindestgüte zählt. Das Dorfbudget sichert keinen späteren Verkauf.",Left,565,Span,Fade,15,20);  // ↳ Unterscheidet die feste Abnahme von ungesicherter Nachfrage im Dorf.
        }  // ↳ Ende der Quellansichten.
        Button(Left,655,Span,44,seedOutlet==OutletPage.Overview?"Zum Saatplan":"Zur Absatzübersicht",BackFromOutlet,true);  // ↳ Kein möglicher Direktkauf und keine Aussaat auf der Vorschauseite.
    }  // ↳ Ende der Absatzvorschau.
    internal string DisplayedSeedFit {get;private set;}="";  // ↳ Die Bedienprobe liest den tatsächlich gezeichneten Hinweis.
    internal string ShownNeighbourTiming {get;private set;}="";  // ↳ Die Probe liest den tatsächlich angezeigten Zeitvergleich.
    internal string ShownNeighbourAdvice {get;private set;}="";  // ↳ Hält nur den sichtbaren Hinweis fest, keine eigene Marktprognose.
    void NeighbourOutlet(string crop,SeedOutlet plan){  // ↳ Vergleicht die öffentlichen Betriebspläne mit der ersten Ernte einer einzigen Kultur.
        ShownNeighbourTiming="";  // ↳ Ein Wechsel von Kultur oder Freigabe darf keine alte Warnung zeigen.
        T($"Ernte ab Tag {plan.Earliest} · {plan.Unsecured} Stück offen",Left,278,Span,17,Green,false,true);  // ↳ Berücksichtigt die voraussichtliche Deckung des Hausvertrags.
        T($"Im Haus bis Tag {plan.Until} ohne Kühlung",Left,305,Span,16,Ink);  // ↳ Die Zeitspanne gilt für sofortiges Ernten und Einlagern.
        bool active=V.NeighboursAct;  // ↳ Verwendet dieselbe Freigabe wie die Lieferungen beim Tageswechsel: Bloom World im Modus Täglich automatisch oder die Nachbarhöfe am Markt der Börse (BP-086.02).
        int y=344,overlap=0;  // ↳ Drei öffentliche Betriebe teilen sich den freien Kartenbereich.
        if(active)foreach(var farm in V.Neighbours){  // ↳ Jeder Betrieb erscheint einmal, auch bei ruhender Fläche.
            var delivery=farm.Plan;  // ↳ Ein Lieferentwurf kann sich bis zum Tageswechsel noch ändern.
            bool same=delivery?.Crop==crop;  // ↳ Nur dieselbe Ware erhöht an diesem Markt das eigene Angebotsvolumen.
            T(Valley.EstateName(farm.Id),Left,y,Span,17,same?Green:Ink,false,true);  // ↳ Nennt die Quelle der Information.
            string line="Keine Lieferung geplant";  // ↳ Ein fehlender Anbauplan ist keine Zusage eines leeren Marktes.
            if(delivery!=null){  // ↳ Der Talbote kann den vorläufigen Plan erst kurz vor der Ankunft bestätigen.
                int due=Math.Max(F.Day+1,delivery.Due);  // ↳ Nach einer Pause ist eine überfällige Sendung frühestens morgen möglich.
                string item=Valley.Content.Goods[delivery.Crop].Name;  // ↳ Verwendet die vertraute Kulturbezeichnung aus dem Katalog.
                line=$"{item} · {delivery.Units} Stück · Tag {due}";  // ↳ Ein Liefertermin gehört zum fremden Betrieb, nicht zum Hofvertrag.
                if(same){  // ↳ Nur beim passenden Artikel den Vergleich zur eigenen Ernte ergänzen.
                    ShownNeighbourTiming=due<plan.Earliest?"Vor Ernte":due>plan.Until?"Nach Lagerfrist":"In Verkaufszeit";  // ↳ Beide Tage an den Rändern gehören zur Haltbarkeit.
                    if(due>=plan.Earliest&&due<=plan.Until)overlap+=delivery.Units;  // ↳ Geschätzter Zufluss am Regionalmarkt ohne Abzug von freier Ernte.
                    line=$"{ShownNeighbourTiming} · {delivery.Units} St. · Tag {due}";  // ↳ Die gewählte Kultur steht im Kopf der Seite.
                }  // ↳ Abweichende Kulturen behalten ihren Namen.
            }  // ↳ Auch eine Ruhephase bleibt sichtbar.
            T(line,Left,y+25,Span,15,same?Green:Ink);y+=62;  // ↳ Pro Betrieb zwei Zeilen bei vergrößerter Schrift reservieren.
        }  // ↳ Die Marktregeln gelten für alle drei Betriebe gemeinsam.
        ShownNeighbourAdvice=!active?(V.Tape!=null?"Planung aus. Die Nachbarhöfe ruhen. Zulassen im Talboten unter Börse im Tal → Nachbarhöfe.":  // ↳ Mit Börse führt der Weg über deren Fenster (BP-086.02).
            "Planung aus. Unter Bloom Intelligence → Bereiche → Bloom World kannst du Täglich automatisch wählen."):  // ↳ Die Freigabe bleibt freiwillig.
            V.Neighbours.Count==0?"Noch keine Anbaupläne. Prüfe nach dem Tageswechsel erneut.":  // ↳ Beim ersten Start liegt noch keine Betriebsentscheidung vor.
            !F.Options.Market?"Die Marktregel ist aus. Fremde Lieferungen ändern den Preis nicht.":  // ↳ Bei festen Preisen ist kein Knappheitseffekt zu erwarten.
            overlap==0?"Keine passende Lieferung in dieser Zeit geplant. Der Preis kann sich trotzdem ändern.":  // ↳ Auch Haushalte und andere Ereignisse beeinflussen den Markt.
            plan.Unsecured==0?"Deine Ernte ist für Abholungen geplant. Prüfe die Vertragsfristen.":  // ↳ Eine mögliche Vertragsdeckung ist kein Verkauf.
            $"{overlap} Stück mehr am Markt möglich. Prüfe den Tagespreis vor dem Verkauf.";  // ↳ Kein fiktiver Preis für einen künftigen Tag.
        Hint(ShownNeighbourAdvice,Left,y,Span,Ink,16,22);  // ↳ Der Vergleich bleibt auch ohne aktive Nachbarhöfe verständlich.
        T("Planung · kein Preisversprechen",Left,634,Span,15,Fade);  // ↳ Die lokale Modellwahl kann sich am Saatabend noch ändern.
    }  // ↳ Eine reine Vorschau lässt freie Ware, Preise und Zusagen unangetastet.
    void SeedMarketPanel(SeedOutlet plan){  // ↳ Heute bekannte Werte für genau die geplante Kultur zeigen.
        if(App.Testing)shownSeedMarket=plan;  // ↳ Auf dieselbe Anzeige greifen die Bedienproben nach jeder Änderung zu.
        var m=plan.Market;  // ↳ Preise und Bestände nicht im Fenster nachrechnen.
        Box(Left,260,Span,72,Pine,12);  // ↳ Die Güte bezieht sich ausschließlich auf den heutigen Vergleichspreis.
        T($"Markt heute · Güte {Valley.Content.Quality[plan.Grade]}",Left+14,280,Span-28,16,Milk);  // ↳ Die erwartete Güte kann von der gefragten Güte abweichen.
        T($"{Euro.Show(m.Unit)} fürs erste Stück",Left+14,310,Span-28,21,Milk,false,true);  // ↳ Kein Hochrechnen auf die gesamte Ernte.
        T($"Ernte ab Tag {plan.Earliest} · {plan.Units} Stück",Left,353,Span,17,Green,false,true);  // ↳ Der Ernteplan umfasst auch den für Abholungen vorgesehenen Anteil.
        T($"Für Vertrag geplant {plan.Allocated} · offen {plan.Unsecured}",Left,379,Span,16,Ink);  // ↳ Nur der zweite Wert steht für die unverbindliche Anfrage zur Diskussion.
        T($"Frei (alle Güten) · Haus {m.Home} · kalt {m.Cold}",Left,405,Span,16,Ink);  // ↳ Alle Güten zählen und die Orte bleiben getrennt.
        T($"Heute in Dorfvorräte · {m.Local} Stück",Left,431,Span,16,Ink);  // ↳ Käufe der Haushalte sind keine Prognose des Bedarfs.
        if(m.Requested>0){  // ↳ Eine laufende Kaufanfrage ist kein Liefervertrag.
            bool late=m.Until<plan.Earliest,wrong=m.RequestGrade!=plan.Grade;  // ↳ Nur die erste Ernte des gewählten Beets mit der Anfrage vergleichen.
            T($"Kaufanfrage bis Tag {m.Until}",Left,461,Span,17,late?Rust:Green,false,true);  // ↳ Die Frist bleibt auch bei einer späteren Ernte erkennbar.
            T($"{m.Requested} Stück · Güte {Valley.Content.Quality[m.RequestGrade]}",Left,487,Span,16,wrong?Rust:Ink);  // ↳ Die Anfrage verlangt die bezeichnete Güte.
            T($"Gesamtbetrag · {Euro.Show(m.Reward)}",Left,513,Span,16,Ink);  // ↳ Der Betrag gilt für die vollständige Menge.
            bool shortfall=plan.Unsecured<m.Requested;  // ↳ Die Anfrage verlangt die volle Menge und die Vertragsplanung bleibt bestehen.
            string fit=late&&wrong?"Frist zu früh und Güte unpassend.":late?"Frist endet vor der Ernte.":wrong?"Andere Güte als erwartet.":  // ↳ Die Menge allein kann weder eine zu späte Ernte noch die falsche Güte ausgleichen.
                !shortfall?"Menge reicht. Verkauf offen.":m.Home>0||m.Cold>0?"Zu wenig. Vorrat prüfen.":"Offene Menge zu klein.";  // ↳ Freie Ware aller Güten ist ohne Frischeprüfung und Weg keine sichere Ergänzung.
            T(fit,Left,539,Span,15,late||wrong||shortfall?Rust:Fade);  // ↳ Auch eine passende Menge garantiert keinen Verkauf.
            if(App.Testing)DisplayedSeedFit=fit;  // ↳ Den Hinweis erst beim Zeichnen der vorhandenen Anfrage festhalten.
        }else{  // ↳ Ohne passende Anfrage keine angebliche Vergütung anzeigen.
            T("Keine freie Kaufanfrage",Left,456,Span,18,Green,false,true);  // ↳ Nur Anfragen für diese Kultur zählen.
            Hint("Prüfe nach der Ernte im Dorfhandel, wer dann noch Ware sucht.",Left,492,Span,Ink,16,23);  // ↳ Heutige Käufe sichern keine spätere Nachfrage.
        }  // ↳ Ende der Angaben zur Anfrage.
        Hint(m.Advice,Left,565,Span,m.Warn?Rust:Ink,16,22);  // ↳ Die Fachlogik erläutert die Bedeutung des noch offenen Absatzes.
        T("Kein Preisversprechen für die Ernte",Left,635,Span,15,Fade);  // ↳ Kein Angebot, keine Reservierung und keine Buchung.
    }  // ↳ Ende des Marktvergleichs im Saatplan.
    // Zahlen im Saatbedarf, im Saatplan und im Wegweiser zur Aussaat. Eine Portion, ein Bereich und ein freies Beet stehen in der
    // Einzahl, das Verb folgt derselben Zahl (BP-105.06). Die Proben lesen dieselben Sätze.
    internal static string SeedNeed(int beds,int required)=>$"{Many(beds,"Bereich","Bereiche")}   ·   {Many(required,"Portion","Portionen")} benötigt";  // ↳ Etwa „1 Bereich · 1 Portion benötigt“.
    internal static string StillToGet(int missing)=>$"Noch zu besorgen   ·   {Many(missing,"Portion","Portionen")}";  // ↳ Ungedeckter Rest der Saat.
    internal static string PreorderGap(int preordered,int missing)=>$"{preordered} vorbestellt · {missing} {(missing==1?"fehlt":"fehlen")}";  // ↳ Vorbestellte und noch fehlende Portionen.
    internal static string Uncovered(int n)=>n==1?"1 Portion bleibt offen.":$"{n} Portionen bleiben offen.";  // ↳ Was weder Lager noch Regal decken.
    internal static string BedsShort(int n)=>n==1?"Für diesen Plan fehlt noch 1 freies Beet.":$"Für diesen Plan fehlen noch {n} freie Beete.";  // ↳ Fehlende freie Beete des Plans.
    internal static string Lacking(int n)=>n==1?"Es fehlt 1.":$"Es fehlen {n}.";  // ↳ Schlusssatz im Wegweiser zur Aussaat.
    internal static string FreePortions(int n)=>$"{Many(n,"Portion","Portionen")} frei";  // ↳ Freie Saat oder Wolle, etwa „1 Portion frei“.
    void SeedDraftPanel(SeedDraft plan){  // ↳ Zeigt entweder den Saatplan oder seine lesende Absatzprüfung.
        if(seedOutlet!=OutletPage.Closed){SeedOutletPanel(plan);return;}  // ↳ Die Aktionen des verdeckten Saatplans bleiben unerreichbar.
        var review=V.ReviewSowing();  // ↳ Liest auch während einer Abholung die aktuelle Restmenge.
        var name=Valley.Content.Goods[plan.Crop].Name;  // ↳ Nutzt den Anzeigenamen aus dem gemeinsamen Katalog.
        // Kohl in laufender Kohlpause: Die Warnung steht vor der Freigabe über den Bodenzeilen (BP-040.04).
        SeedPauseWarning=V.SowingPause(plan);  // ↳ Leer ohne Kohl in der Pause oder nach einer Änderung der Fläche.
        string[] pause=[];int pauseSize=15;  // ↳ Zeilen und Grad der Warnung.
        if(SeedPauseWarning!=""){var flow=Flow(SeedPauseWarning+".",Span,15);pause=[..flow.Lines];pauseSize=flow.Shown;}  // ↳ Eigene Kopie in einem Grad, weil Rows seinen Puffer beim nächsten Aufruf neu füllt.
        int dy=pause.Length==0?0:pause.Length*20+6;  // ↳ Platz für die Warnung. Ohne sie bleibt das Fenster wie bisher.
        Side("Saatplan",$"Bereich {plan.Site}",608+dy);  // ↳ Unterscheidet auch gleich große Teile eines Beets und wächst mit der Warnung.
        T(name,Left,235,Span,20,Green,false,true);  // ↳ Hält die Kultur auch nach einer zwischenzeitlichen Belegung sichtbar.
        var pattern=Planting.For(Valley.Content.Goods[plan.Crop],plan.Density);  // ↳ Bewahrt die gemerkte Pflanzdichte auch bei einem gesperrten Ziel.
        string spacing=plan.Density==-2?"Einzelpflanze":$"{pattern.PitchCm} × {pattern.RowCm} cm";  // ↳ Einzelsaat belegt nur einen Platz je Grundmuster.
        void Pickup()=>Button(Left,507+dy,Span,40,"Transport und Ausgabe",()=>SeedPickup(plan.Crop));  // ↳ Zeigt den vorhandenen Beleg ohne Bestellung oder Fahrt.
        if(review.Demand is {} d&&V.By(plan.Site) is {} b){  // ↳ Nur eine freie, unveränderte Fläche hat einen belastbaren Bedarf.
            T($"{F.Find(plan.Site)!.SquareMetres:0.##} m²   ·   {spacing}   ·   {d.Required} × Saat",Left,269,Span,17,Ink);  // ↳ Nennt die gerundete Menge der gewählten Teilfläche.
            T($"{d.Free} frei   ·   {d.Ordered} bezahlt, noch offen",Left,306,Span,16,Ink);  // ↳ Bereits entladene Ware zählt nur noch zum freien Vorrat.
            T($"{d.Basket} im Wagen   ·   {review.Preordered} vorbestellt",Left,335,Span,16,Ink);  // ↳ Unbezahlte Packungen sind noch nicht nutzbar.
            T(StillToGet(d.Missing),Left,369,Span,17,Green);  // ↳ Zeigt nur den ungedeckten Rest, eine Portion in der Einzahl.
            if(b.Form is {} shape)PanelForm(shape,Mint,b.Raised);  // ↳ Kennzeichnet die konkrete Fläche eines geteilten Beets. Der Weltdurchgang zeichnet sie unter dem Fenster auf das Beet.
            if(d.Target.Length>0)T($"Saatliste {Euro.Show(d.Price)}   ·   Budget {Euro.Show(F.Money)}",Left,400,Span,16,d.Price>F.Money?Rust:Ink);  // ↳ Prüft die aktuellen Preise und den Kassenstand.
            if(V.PendingPurchase!=null)Pickup();  // ↳ Eine Teilabholung wird am bestehenden Auftrag fortgesetzt.
            else if(d.Missing>0&&d.Uncovered<d.Missing)Button(Left,507+dy,Span,40,"Einkaufsliste prüfen",()=>{  // ↳ Öffnet nur für zusätzlich verfügbare Mengen eine Liste.
                if(V.Diary.Sowing==plan&&V.ReviewSowing().Demand is {} now&&now.Uncovered<now.Missing&&V.PendingPurchase==null)SeedBasket(plan.Crop,now);  // ↳ Berücksichtigt Änderungen seit der Anzeige.
                else App.Tell("Der Bedarf hat sich geändert. Prüfe den Saatplan.");  // ↳ Verhindert einen veralteten Mengenvorschlag.
            },control:"Saatliste prüfen");  // ↳ Noch kein Einkauf.
            else if(d.Basket>0)Button(Left,507+dy,Span,40,"Wagen an der Kasse prüfen",()=>Launch("checkout"));  // ↳ Bietet den bestehenden Wagen an.
            else if(review.Preordered>0||d.Uncovered>0)Button(Left,507+dy,Span,40,review.Preordered>0?"Vorbestellungen prüfen":"Lieferplan prüfen",()=>SeedSupply(plan.Crop));  // ↳ Direkt zum offenen Auftrag oder zu den Lieferanten der gemerkten Kultur.
        }else{  // ↳ Der Sperrgrund betrifft die Fläche, bereits bezahlte Saat darf weiter abgeholt werden.
            int ordered=V.OrderedSeed(plan.Crop);  // ↳ Prüft die offene Lieferung genau dieser Kultur.
            T($"Gemerkte Pflanzung   ·   {spacing}",Left,269,Span,17,Ink);  // ↳ Zeigt das bisherige Muster ohne fiktiven Flächenbedarf.
            T($"{V.FreeSeed(plan.Crop)} frei   ·   {ordered} bezahlt, noch offen",Left,306,Span,16,Ink);  // ↳ Trennt den freien Hofvorrat von der offenen Abholung.
            Button(Left,355,Span,40,"Anderes Beet wählen",()=>{  // ↳ Lässt die neue Fläche ausdrücklich durch den Spieler bestimmen.
                App.Open("");  // ↳ Kehrt zur Auswahl zurück und beendet das Aussaatwerkzeug vor dem nächsten Klick.
                App.Tell("Freien Bereich doppelt anklicken, dann Saatgut wählen und Bedarf & Einkauf öffnen.");  // ↳ Nennt den Weg zur erneuten Bedarfsprüfung.
            },advice:"Kultur und Abstand bleiben gewählt. Erst Bedarf & Einkauf merkt die neue Fläche.");  // ↳ Ein bloßer Wechsel der Ansicht ersetzt den Saatplan nicht.
            if(ordered>0)Pickup();  // ↳ Keine fremde Restlieferung als offene Saat anzeigen.
        }  // ↳ Ende der Bedarfsvorschau.
        var soil=review.Block==""?V.SowingSoil(plan):null;  // ↳ Bodenwärme in Saattiefe nur für eine freie, gültige Fläche (BP-103.15).
        for(int i=0;i<pause.Length;i++)T(pause[i],Left,434+20*i,Span,pauseSize,Rust,exact:true);  // ↳ Kohlpause in Rostrot über den Bodenzeilen, alle Zeilen in einem Grad.
        if(soil!=null)SoilLines(plan,soil,dy);  // ↳ Messung, Tagesmittel und Warnung ersetzen den allgemeinen Hinweis, unter der Kohlpause.
        else Hint(review.Block==""?"Erst die Freigabe beauftragt die Aussaat.":review.Block,Left,434+dy,Span,review.Block==""?Green:Rust,15,19);  // ↳ Zeigt die konkrete Ursache, bevor die Fläche beauftragt wird.
        string release=soil?.Cold==true?"Der Boden ist zu kalt, die Saat bekäme Kälte. Die Freigabe bleibt möglich.":"Erst die Freigabe beauftragt die Aussaat.";  // ↳ Hinweis zur Bodenwärme wie bisher.
        Button(Left,560+dy,Span,42,"Aussaat freigeben",()=>{  // ↳ Trennt die eigentliche Freigabe von der Rückkehr zur Fläche.
            if(App.Act(V.FinishSeedDraft(plan,true)))App.Open("");  // ↳ Schließt erst nach erfolgreicher Planung.
        },primary:true,blocked:review.Block==""?null:review.Block,control:"Aussaat freigeben",  // ↳ Dieselbe Sperre gilt für Tastatur und Maus.
            advice:SeedPauseWarning==""?release:SeedPauseWarning+". "+release);  // ↳ Nennt beim Zeigen zuerst die Kohlpause und warnt, ohne die Entscheidung abzunehmen.
        Button(Left,614+dy,168,38,"Zur Saatwahl",()=>BackFromSeedDemand(),size:16);  // ↳ Erhält den bisherigen direkten Rückweg.
        Button(Left+177,614+dy,170,38,"Absatz prüfen",()=>{seedOutlet=OutletPage.Overview;pickupIndex=0;},  // ↳ Der konkrete Saatplan liefert Kultur, Beet und Dichte.
            blocked:review.Demand==null?"Wähle zuerst ein freies Beet.":null,size:16,advice:"Erste Ernte, freie Lagerplätze und Abholungen prüfen. Es wird nichts reserviert.");  // ↳ Fehlende Saat sperrt die Vorschau nicht.
        Button(Left,664+dy,Span,38,"Saatplan verwerfen",()=>{  // ↳ Entfernt nur den Merkzettel.
            if(App.Act(V.FinishSeedDraft(plan,false))){planningSeed=false;seedArea=0;}  // ↳ Warenkorb, Vorräte und bezahlte Lieferungen bleiben erhalten.
        },advice:"Deine Einkäufe und Bestellungen bleiben erhalten.");  // ↳ Erläutert die begrenzte Wirkung.
        if(refocusSeed){  // ↳ Legt den Fokus erst nach dem Aufbau der gültigen Bedienflächen fest.
            cursor=hits.FindLastIndex(h=>h.label=="Saatliste prüfen");keyboardMenu=App.Panel;refocusSeed=false;  // ↳ Fehlt die Einkaufstaste, bleibt auch die Freigabe ohne Fokus.
        }  // ↳ Ende der einmaligen Rückkehrmarkierung.
    }  // ↳ Ende der flächenbezogenen Saatplanung.
    internal SowingSoil? DisplayedSoil {get;private set;}  // ↳ Die Bedienprobe liest die tatsächlich gezeichneten Zeilen.
    internal string SeedPauseWarning{get;private set;}="";  // ↳ Zuletzt im Saatplan gezeigte Warnung zur Kohlpause, leer ohne Warnung (BP-040.04).
    // BP-103.15: Drei Zeilen zur Bodenwärme in Saattiefe und daneben der Handgriff aus dem Weltmenü. Die Texte stammen aus
    // dem Kern, Verfügbarkeit, Sperrgrund und Dauer aus demselben Eintrag wie beim Rechtsklick aufs Beet.
    void SoilLines(SeedDraft plan,SowingSoil soil,int dy=0){  // ↳ Zeichnet Messung, Tagesmittel und Warnung, um dy tiefer unter einer Kohlpause.
        if(App.Testing)DisplayedSoil=soil;  // ↳ Hält fest, was gezeichnet wurde.
        bool measure=soil.Verdict is not (SoilVerdict.Sheltered or SoilVerdict.Hardy)&&(SeedDepth.Of(App.Crop) is not {} chosen||chosen.Crop==plan.Crop);  // ↳ Nur für Wärmekeimer im Freiland und in der Tiefe der geplanten Kultur.
        T(soil.Headline,Left,434+dy,measure?Span-SoilButton-8:Span,16,Ink);  // ↳ Tiefe, Uhrzeit und Messwert oder die Keimgrenze.
        T(soil.Facts,Left,461+dy,Span,15,Ink);  // ↳ Tagesmittel und Oberfläche am Nachmittag neben dem Messwert.
        T(soil.Advice,Left,484+dy,Span,15,soil.Cold?Rust:soil.Verdict==SoilVerdict.Warm?Green:Ink);  // ↳ Warnung, Freigabe oder der nächste Schritt.
        if(measure&&V.By(plan.Site) is {} site)Deed(site,"soil_probe",Left+Span-SoilButton,417+dy,SoilButton,32,false,15,control:"Bodentemperatur messen",label:"Messen");  // ↳ Derselbe Handgriff wie im Weltmenü.
    }  // ↳ Ende der Bodenzeilen.
    const float SoilButton=96;  // ↳ Breite der Messtaste neben der ersten Bodenzeile.
    void SeedDemandPanel(){  // ↳ Definiert die Aktion SeedDemandPanel
        if(seedArea!=0&&V.Diary.Sowing is {} plan&&plan.Site==seedArea){SeedDraftPanel(plan);return;}  // ↳ Ein gemerkter Bereich hat seine eigene Bedarfsrechnung.
        string key=App.Crop;  // ↳ Initialisiert key mit App.Crop
        var d=V.PlanSeed(key,App.Density,desiredBeds);  // ↳ Initialisiert d mit V.PlanSeed(key,App.Density,desiredBeds)
        Side("Saatgut   /   "+Valley.Content.Goods[key].Name,"Bedarf & Einkauf",577);  // ↳ Ruft Side auf
        Button(Left,219,168,36,"Zur Saatwahl",()=>BackFromSeedDemand(),size:16);  // ↳ Führt aus der Mengenplanung zurück zur Saatpalette.
        Button(Left+177,219,170,36,$"Freie Beete · {d.OpenBeds}",()=>desiredBeds=Math.Min(Valley.SeedPlanBeds,d.OpenBeds),false,d.OpenBeds>0,size:15,  // ↳ Bietet „Alle freien Beete“ als Aktion an
            control:"Alle freien Beete",advice:d.OpenBeds>0?"Passe die Rechnung an alle freien Beete an. Es wird nichts gesät.":"Lege ein Beet an oder ernte zuerst. Schon verplante Beete zählen nicht.");  // ↳ Übergibt "Alle freien Beete"
        RangeField("seed.plots","Beete",Left,267,Span,desiredBeds,1,Valley.SeedPlanBeds,n=>desiredBeds=n);  // ↳ Ruft RangeField auf
        T(SeedNeed(d.Beds,d.Required),Left,323,Span,17,Ink);  // ↳ Bereiche und benötigte Portionen in passender Zahl.
        T($"{d.Free} frei   ·   {d.Ordered} bezahlt   ·   {d.Basket} im Wagen",Left,352,Span,16,Green);  // ↳ Ruft T auf
        T(d.Preordered>0?PreorderGap(d.Preordered,d.Missing):StillToGet(d.Missing),Left,383,Span,d.Preordered>0?16:19,Ink,false,true);  // ↳ Vorbestellte und fehlende Portionen oder der ungedeckte Rest.
        string mix=string.Join(" + ",d.Target.Select(l=>l.Units+(l.Key==key?" einzeln":" Sechserpack")));  // ↳ Initialisiert mix mit string.Join(" + ",d.Target.Select(l=>l…
        if(mix!=""){  // ↳ Führt den Zweig aus, wenn mix!=""
            T($"{mix}   ·   {Euro.Show(d.Price)}",Left,414,Span,17,Green);  // ↳ Ruft T auf
            T(d.LoosePrice is decimal only?$"Ohne neue Großpackung   ·   {Euro.Show(only)}":"Zu wenige Einzelportionen am Regal.",Left,441,Span,15,Fade);  // ↳ Ruft T auf
        }else T(d.Free>=d.Required?"Vorrat reicht aus.":d.Ordered>0?"Bezahlte Saat erst entladen.":d.Preordered>0?"Vorbestellungen prüfen.":"Noch keine passende Packung.",Left,418,Span,16,Green);  // ↳ Unterscheidet verfügbare, bezahlte und vorbestellte Saat.
        string detail=d.Uncovered>0?$"{Uncovered(d.Uncovered)} {V.RestockNote(key)}".TrimEnd():  // ↳ Offene Portionen mit Hinweis zur Nachlieferung, sonst fehlende Beete, Geld oder der Satz zur Liste.
            d.Beds>d.OpenBeds?BedsShort(d.Beds-d.OpenBeds)+" Du kannst im Voraus einkaufen.":  // ↳ Fehlende freie Beete, eines in der Einzahl.
            d.Price>F.Money?$"Dir fehlen {Euro.Show(d.Price-F.Money)} allein für diese Sorte. Du kannst die Liste trotzdem planen.":  // ↳ Verknüpft die Teilausdrücke mit >
            "Die Liste übernimmt die Menge für diese Sorte samt Wageninhalt. Andere Artikel bleiben erhalten.";  // ↳ Ergänzt den Wert für detail
        Hint(detail,Left,473,Span,d.Uncovered>0||d.Price>F.Money?Rust:Fade,15,18);  // ↳ Ruft Hint auf
        if(V.PendingPurchase!=null)Button(Left,540,Span,42,V.Returning?"Rückgabe ansehen":"Bezahlte Lieferung ansehen",()=>SeedPickup(key),true);  // ↳ Ruft Button auf, falls V.PendingPurchase!=null
        else if(d.Missing>d.Uncovered&&d.Target.Length>0)Button(Left,540,Span,42,"Einkaufsliste prüfen",()=>{  // ↳ Sonst gilt die Bedingung d.Missing>0&&d.Target.Length>0
            var now=V.PlanSeed(key,App.Density,desiredBeds);  // ↳ Prüft die aktuelle Teilmenge auch nach Lieferung oder Storno.
            if(now.Missing>now.Uncovered&&V.PendingPurchase==null)SeedBasket(key,now);  // ↳ Überträgt nur tatsächlich zusätzlich benötigte Packungen.
            else App.Tell("Der Saatbedarf hat sich geändert. Bitte erneut prüfen.");  // ↳ Ersetzt keine Einkaufsliste mit einem überholten Bedarf.
        },true,control:"Saatliste prüfen",advice:"Öffnet einen Entwurf. Die gespeicherte Liste ändert sich erst beim Speichern.");  // ↳ Ende von anonyme Funktion
        else if(d.Basket>0)Button(Left,540,Span,42,"Wagen an der Kasse prüfen",()=>Launch("checkout"),true);  // ↳ Sonst gilt die Bedingung d.Basket>0
        else if(d.Free<d.Required&&(d.Preordered>0||d.Uncovered>0))Button(Left,540,Span,42,d.Preordered>0?"Vorbestellungen prüfen":"Lieferplan prüfen",()=>SeedSupply(key),true);  // ↳ Öffnet den angekündigten Fachmarktreiter für die ausgewählte Kultur.
        else if(d.OpenBeds==0)Button(Left,540,Span,42,"Beet planen",()=>App.SwitchTool("hoe"),true);  // ↳ Sonst gilt die Bedingung d.OpenBeds==0
        else Button(Left,540,Span,42,"Zur Aussaat",()=>BackFromSeedDemand(),true);  // ↳ Öffnet die Saatwahl ohne einen Arbeitsauftrag.
        Button(Left,593,168,39,"Handel öffnen",()=>{  // ↳ Bietet „Handel öffnen“ als Aktion an
            shopSeedPage=Array.IndexOf(Main.CropsList,key)/SeedRows;App.Open("shop");  // ↳ Setzt shopSeedPage auf Array.IndexOf(Main.CropsList,key)/SeedRows
        },size:16,advice:"Preis und Mengen im Handel ansehen.");  // ↳ Ende von anonyme Funktion
        Button(Left+177,593,170,39,"Pflanzenbuch",()=>OpenPlant(Flora.Profiles[key].Ref),size:16);  // ↳ Bietet „Pflanzenbuch“ als Aktion an
        T("Gezählt wird die gewählte Pflanzdichte.",Left,660,Span,15,Fade);  // ↳ Zeichnet den Text „Gezählt wird die gewählte Pflanzdichte.“
    }  // ↳ Ende von SeedDemandPanel

    // One link from a shelf, a receipt or the home inventory. It only opens the
    // destination. Planting, building and consumption still require explicit input.
    // Im Fachmarktfenster (dark) steht er leise neben Liste und Bezahlen. Am Beleg
    // der Ausgabe ist er der naheliegende nächste Schritt.
    void SupplyLink(string key,int x,int y,int width,bool dark=false){  // ↳ Definiert die Aktion SupplyLink
        var item=Valley.RangeGoods[key];  // ↳ Initialisiert item mit Valley.RangeGoods[key]
        string crop=Valley.SeedOf(key);  // ↳ Initialisiert crop mit Valley.SeedOf(key)
        bool seed=Valley.Content.Crop(crop);  // ↳ Initialisiert seed mit Valley.Content.Crop(crop)
        int free=seed?V.FreeSeed(crop):V.InStore(key);  // ↳ Initialisiert free mit je nach seed entweder V.FreeSeed(crop) oder V.InStore(key)
        bool tree=Valley.Potted(key)||item.Kind==SupplyKind.Obstbäume;  // ↳ Initialisiert tree mit Valley.Potted(key)||item.Kind==SupplyKind…
        bool atHand=free>0;  // ↳ Initialisiert atHand mit free>0
        string text=tree?"Im Garten platzieren":seed?"Aussaat und Bedarf öffnen":key switch{  // ↳ Initialisiert text mit je nach tree entweder "Im Garten… oder seed?"Aussaat und…
            "compost"=>"Düngen auswählen","wheat"=>"Hühnerstall ansehen","lamp"=>"Hofleuchte planen",  // ↳ Für "compost" gilt "Düngen auswählen"
            _=>item.Kind==SupplyKind.Küche?"Einkochküche ansehen":item.Kind==SupplyKind.Werkzeuge?"Passende Arbeit öffnen":"Bauplan ansehen"  // ↳ Für _ gilt je nach item.Kind==SupplyKind… entweder "Einkochküche… oder item.Kind=…
        };  // ↳ Ende von SupplyLink
        bool can=atHand||seed;  // ↳ Initialisiert can mit atHand||seed
        string label=can?text:"Erst nach Entladung nutzbar";  // ↳ Initialisiert label mit je nach can entweder text oder "Erst nach…
        bool keyboard=HasCursor;  // ↳ Merkt die Bedienart vor dem Aufheben der Markierung durch die Eingabetaste.
        Button(x,y,width,dark?32:42,label,()=>{  // ↳ Ruft Button auf
            if(tree){PlantFromShelf(key);return;}  // ↳ Führt den Zweig aus, wenn tree
            if(seed){  // ↳ Führt den Zweig aus, wenn seed
                if(V.Diary.Sowing is {} wish&&wish.Crop==crop){  // ↳ Der Beleg zur passenden Kultur bietet die Rückkehr zur unterbrochenen Aussaat.
                    var origin=ReferenceEquals(seedOrigin?.Plan,wish)&&V.PendingPurchase==null&&V.ReviewSowing().Demand!=null?seedOrigin:null;  // ↳ Ein überholtes Beet erhält keine alte Auswahl zurück.
                    App.SwitchTool("sow");ResumeSeedPlan(wish,origin,keyboard);return;  // ↳ Öffnet nur die Prüfung, ohne die Aussaat freizugeben.
                }  // ↳ Ende der Rückkehr über den Beleg.
                if(App.Crop!=crop)App.Density=App.Desk.SeedDensity(crop);  // ↳ Nur eine andere Kultur übernimmt ihre eigene Vorgabe.
                App.Crop=crop;App.GoHome();App.SwitchTool("sow");  // ↳ Behält beim erneuten Öffnen den gewählten Abstand bei.
                var d=V.PlanSeed(crop,App.Density,1);  // ↳ Initialisiert d mit V.PlanSeed(crop,App.Density,1)
                planningSeed=d.Free<d.Required||d.OpenBeds==0;desiredBeds=1;  // ↳ Setzt planningSeed auf d.Free<d.Required||d.OpenBeds==0
                return;  // ↳ Beendet den Aufruf
            }  // ↳ Ende von Bedingung seed
            if(key=="lamp"){App.GoHome();App.StartBuilding("lamp");App.RefreshSite();return;}  // ↳ Führt den Zweig aus, wenn key=="lamp"
            if(item.Kind==SupplyKind.Werkzeuge){  // ↳ Führt den Zweig aus, wenn item.Kind==SupplyKind.Werkzeuge
                string tool=Db.Cards[key].Implement!.Action;  // ↳ Initialisiert tool mit Db.Cards[key].Implement!.Action
                if(tool=="mow"){App.GoHome();App.SwitchTool("mow");}  // ↳ Beginnt die Flächenauswahl am Hof ohne vorzeitige Mahd.
                else if(tool is "nurse" or "uproot"){  // ↳ Sucht eine eigene Kultur, für die die Arbeit jetzt zulässig ist.
                    var plot=V.S.Sites.FirstOrDefault(b=>b.Owner==0&&b.Grows&&V.CanTend(tool,b.At).Ok);  // ↳ Berücksichtigt Befall und laufende Beetvergleiche.
                    if(plot==null){App.Tell(tool=="nurse"?"Keine Kultur braucht gerade Pflege.":"Keine Kultur zum Entfernen verfügbar.");return;}  // ↳ Erklärt, warum kein Beet geöffnet werden kann.
                    if(tool=="nurse"){OpenNature(plot);climateTab=1;}  // ↳ Öffnet den Pflanzenverlauf mit Pflegeknopf.
                    else App.Inspect(plot.Id,true);  // ↳ Die Entfernung erfordert weiterhin die ausdrückliche Bestätigung am Beet.
                }  // ↳ Ende der Beetwahl.
                else Launch(tool switch{"cross" or "save_seed"=>"breeding","pick" or "prune"=>"apple","plant"=>"supplies","mount"=>"construction","hoe"=>"garden",_=>tool});  // ↳ Öffnet für die Baumsäge den Obstbaum mit „Krone & Standort“ und für die Brause die Gießhilfe.
                App.Tell(item.Use);return;  // ↳ Ruft App.Tell mit item.Use auf
            }  // ↳ Ende von Bedingung item.Kind==SupplyKind.Werkzeuge
            if(key=="compost")App.GoHome();  // ↳ Ruft App.GoHome auf, falls key=="compost"
            Launch(key switch{"compost"=>"feed","wheat"=>"coop",_=>item.Kind==SupplyKind.Küche?"kitchen":"construction"});  // ↳ Ruft Launch auf
        },!dark,can,dark,dark?15:16,tree?"Gartenplatz":"Nutzung "+key,  // ↳ Ende von anonyme Funktion
            !can?"Noch kein freier Bestand am Hof. Bezahlen und in der Ausgabe abholen.":item.Use);  // ↳ Übergibt !can?"Noch kein freier Bestand am Hof.…
    }  // ↳ Ende von SupplyLink
}  // ↳ Ende von Hud
