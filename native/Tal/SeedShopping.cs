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
        if(!PlanningSeed)return false;  // ↳ Die übrigen Fenster behalten ihre eigenen Rückwege.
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
        shoppingList.RemoveAll(l=>Valley.SeedOf(l.Key)==key);  // ↳ Ruft shoppingList.RemoveAll auf
        shoppingList.AddRange(d.Target);  // ↳ Ruft shoppingList.AddRange mit d.Target auf
        product=d.Target[0].Key;storeQty=d.Target[0].Units;basketPage=(shoppingList.Count-d.Target.Length)/4;  // ↳ Setzt product auf d.Target[0].Key
        RefreshCart();  // ↳ Ruft RefreshCart auf
    }  // ↳ Ende der Übernahme.
    void SeedPickup(string crop){  // ↳ Behält beim Weg vom Saatbedarf zum Transport die passende Packung im Blick.
        Launch("pickup");  // ↳ Der bisherige Weg entscheidet zwischen Hallenausgabe und Fachmarkt.
        if(!shopping||V.PendingPurchase is not {FromShop:true,InHall:false} order)return;  // ↳ Lässt Halleneinkäufe, Baustofftransporte und Rückgaben unverändert.
        int index=order.Lines.FindIndex(line=>Valley.SeedOf(line.Key)==crop&&DockAmounts(order,line).Done<line.Units);  // ↳ Überspringt vollständig ausgeladene Posten derselben Kultur.
        if(index<0)return;  // ↳ Fremde Restlieferungen ändern die Artikelauswahl nicht.
        product=order.Lines[index].Key;basketPage=index/4;  // ↳ Zeigt die offene Belegzeile und den passenden Rückweg zur Saat.
        storeQty=shoppingList.Find(line=>line.Key==product)?.Units??1;  // ↳ Übernimmt nur die bereits gemerkte Einkaufsmenge und löst keinen Nachkauf aus.
    }  // ↳ Ende der Artikelauswahl für die Abholung.
    void SeedSupply(string crop){  // ↳ Wählt eine offene Saatbestellung oder den Nachschub der gesuchten Kultur.
        var request=V.Preorders.FirstOrDefault(p=>Valley.SeedOf(p.Key)==crop);  // ↳ Berücksichtigt Einzelportionen und Großpackungen.
        OpenStore(pane:request==null?StorePane.Supply:StorePane.Preorders);  // ↳ Bereitet die Sichtprüfung vor, ohne die Einkaufsliste zu ergänzen.
        product=request?.Key??crop;storeQty=request?.Units??1;  // ↳ Zeigt Menge und Packung der Zusage am richtigen Artikel.
    }  // ↳ Weder Vorbestellung noch Zahlung erfolgen automatisch.
    void SeedDraftPanel(SeedDraft plan){  // ↳ Zeigt den gemerkten Saatplan und die erreichbaren Folgeschritte.
        var review=V.ReviewSowing();  // ↳ Liest auch während einer Abholung die aktuelle Restmenge.
        var name=Valley.Content.Goods[plan.Crop].Name;  // ↳ Nutzt den Anzeigenamen aus dem gemeinsamen Katalog.
        Side("Saatplan",$"Bereich {plan.Site}",608);  // ↳ Unterscheidet auch gleich große Teile eines Beets.
        T(name,Left,235,Span,20,Green,false,true);  // ↳ Hält die Kultur auch nach einer zwischenzeitlichen Belegung sichtbar.
        var pattern=Planting.For(Valley.Content.Goods[plan.Crop],plan.Density);  // ↳ Bewahrt die gemerkte Pflanzdichte auch bei einem gesperrten Ziel.
        string spacing=plan.Density==-2?"Einzelpflanze":$"{pattern.PitchCm} × {pattern.RowCm} cm";  // ↳ Einzelsaat belegt nur einen Platz je Grundmuster.
        void Pickup()=>Button(Left,507,Span,40,"Transport und Ausgabe",()=>SeedPickup(plan.Crop));  // ↳ Zeigt den vorhandenen Beleg ohne Bestellung oder Fahrt.
        if(review.Demand is {} d&&V.By(plan.Site) is {} b){  // ↳ Nur eine freie, unveränderte Fläche hat einen belastbaren Bedarf.
            T($"{F.Find(plan.Site)!.SquareMetres:0.##} m²   ·   {spacing}   ·   {d.Required} × Saat",Left,269,Span,17,Ink);  // ↳ Nennt die gerundete Menge der gewählten Teilfläche.
            T($"{d.Free} frei   ·   {d.Ordered} bezahlt, noch offen",Left,306,Span,16,Ink);  // ↳ Bereits entladene Ware zählt nur noch zum freien Vorrat.
            T($"{d.Basket} im Wagen   ·   {review.Preordered} vorbestellt",Left,335,Span,16,Ink);  // ↳ Unbezahlte Packungen sind noch nicht nutzbar.
            T($"Noch zu besorgen   ·   {d.Missing} Portionen",Left,369,Span,17,Green);  // ↳ Zeigt nur den ungedeckten Rest.
            if(b.Form is {} shape)MarkForm(shape,Mint,.36f,3,b.Raised);  // ↳ Kennzeichnet die konkrete Fläche bei einem geteilten Beet.
            if(d.Target.Length>0)T($"Saatliste {Euro.Show(d.Price)}   ·   Budget {Euro.Show(F.Money)}",Left,400,Span,16,d.Price>F.Money?Rust:Ink);  // ↳ Prüft die aktuellen Preise und den Kassenstand.
            if(V.PendingPurchase!=null)Pickup();  // ↳ Eine Teilabholung wird am bestehenden Auftrag fortgesetzt.
            else if(d.Missing>0&&d.Uncovered<d.Missing)Button(Left,507,Span,40,"Einkaufsliste prüfen",()=>{  // ↳ Öffnet nur für zusätzlich verfügbare Mengen eine Liste.
                if(V.Diary.Sowing==plan&&V.ReviewSowing().Demand is {} now&&now.Uncovered<now.Missing&&V.PendingPurchase==null)SeedBasket(plan.Crop,now);  // ↳ Berücksichtigt Änderungen seit der Anzeige.
                else App.Tell("Der Bedarf hat sich geändert. Prüfe den Saatplan.");  // ↳ Verhindert einen veralteten Mengenvorschlag.
            },control:"Saatliste prüfen");  // ↳ Noch kein Einkauf.
            else if(d.Basket>0)Button(Left,507,Span,40,"Wagen an der Kasse prüfen",()=>Launch("checkout"));  // ↳ Bietet den bestehenden Wagen an.
            else if(review.Preordered>0||d.Uncovered>0)Button(Left,507,Span,40,review.Preordered>0?"Vorbestellungen prüfen":"Lieferplan prüfen",()=>SeedSupply(plan.Crop));  // ↳ Direkt zum offenen Auftrag oder zu den Lieferanten der gemerkten Kultur.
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
        Hint(review.Block==""?"Erst die Freigabe beauftragt die Aussaat.":review.Block,Left,434,Span,review.Block==""?Green:Rust,15,19);  // ↳ Zeigt die konkrete Ursache, bevor die Fläche beauftragt wird.
        Button(Left,560,Span,42,"Aussaat freigeben",()=>{  // ↳ Trennt die eigentliche Freigabe von der Rückkehr zur Fläche.
            if(App.Act(V.FinishSeedDraft(plan,true)))App.Open("");  // ↳ Schließt erst nach erfolgreicher Planung.
        },primary:true,blocked:review.Block==""?null:review.Block,control:"Aussaat freigeben");  // ↳ Dieselbe Sperre gilt für Tastatur und Maus.
        Button(Left,614,Span,38,"Zur Saatwahl",()=>BackFromSeedDemand());  // ↳ Prüft den gewählten Bereich beim tatsächlichen Rückweg erneut.
        Button(Left,664,Span,38,"Saatplan verwerfen",()=>{  // ↳ Entfernt nur den Merkzettel.
            if(App.Act(V.FinishSeedDraft(plan,false))){planningSeed=false;seedArea=0;}  // ↳ Warenkorb, Vorräte und bezahlte Lieferungen bleiben erhalten.
        },advice:"Deine Einkäufe und Bestellungen bleiben erhalten.");  // ↳ Erläutert die begrenzte Wirkung.
        if(refocusSeed){  // ↳ Legt den Fokus erst nach dem Aufbau der gültigen Bedienflächen fest.
            cursor=hits.FindLastIndex(h=>h.label=="Saatliste prüfen");keyboardMenu=App.Panel;refocusSeed=false;  // ↳ Fehlt die Einkaufstaste, bleibt auch die Freigabe ohne Fokus.
        }  // ↳ Ende der einmaligen Rückkehrmarkierung.
    }  // ↳ Ende der flächenbezogenen Saatplanung.
    void SeedDemandPanel(){  // ↳ Definiert die Aktion SeedDemandPanel
        if(seedArea!=0&&V.Diary.Sowing is {} plan&&plan.Site==seedArea){SeedDraftPanel(plan);return;}  // ↳ Ein gemerkter Bereich hat seine eigene Bedarfsrechnung.
        string key=App.Crop;  // ↳ Initialisiert key mit App.Crop
        var d=V.PlanSeed(key,App.Density,desiredBeds);  // ↳ Initialisiert d mit V.PlanSeed(key,App.Density,desiredBeds)
        Side("Saatgut   /   "+Valley.Content.Goods[key].Name,"Bedarf & Einkauf",577);  // ↳ Ruft Side auf
        Button(Left,219,168,36,"Zur Saatwahl",()=>BackFromSeedDemand(),size:16);  // ↳ Führt aus der Mengenplanung zurück zur Saatpalette.
        Button(Left+177,219,170,36,$"Freie Beete · {d.OpenBeds}",()=>desiredBeds=Math.Min(Valley.SeedPlanBeds,d.OpenBeds),false,d.OpenBeds>0,size:15,  // ↳ Bietet „Alle freien Beete“ als Aktion an
            control:"Alle freien Beete",advice:d.OpenBeds>0?"Passe die Rechnung an alle freien Beete an. Es wird nichts gesät.":"Lege ein Beet an oder ernte zuerst. Schon verplante Beete zählen nicht.");  // ↳ Übergibt "Alle freien Beete"
        RangeField("seed.plots","Beete",Left,267,Span,desiredBeds,1,Valley.SeedPlanBeds,n=>desiredBeds=n);  // ↳ Ruft RangeField auf
        T($"{d.Beds} Bereiche   ·   {d.Required} Portionen benötigt",Left,323,Span,17,Ink);  // ↳ Ruft T auf
        T($"{d.Free} frei   ·   {d.Ordered} bezahlt   ·   {d.Basket} im Wagen",Left,352,Span,16,Green);  // ↳ Ruft T auf
        T(d.Preordered>0?$"{d.Preordered} vorbestellt · {d.Missing} fehlen":$"Noch zu besorgen   ·   {d.Missing} Portionen",Left,383,Span,d.Preordered>0?16:19,Ink,false,true);  // ↳ Ruft T auf
        string mix=string.Join(" + ",d.Target.Select(l=>l.Units+(l.Key==key?" einzeln":" Sechserpack")));  // ↳ Initialisiert mix mit string.Join(" + ",d.Target.Select(l=>l…
        if(mix!=""){  // ↳ Führt den Zweig aus, wenn mix!=""
            T($"{mix}   ·   {Euro.Show(d.Price)}",Left,414,Span,17,Green);  // ↳ Ruft T auf
            T(d.LoosePrice is decimal only?$"Ohne neue Großpackung   ·   {Euro.Show(only)}":"Zu wenige Einzelportionen am Regal.",Left,441,Span,15,Fade);  // ↳ Ruft T auf
        }else T(d.Free>=d.Required?"Vorrat reicht aus.":d.Ordered>0?"Bezahlte Saat erst entladen.":d.Preordered>0?"Vorbestellungen prüfen.":"Noch keine passende Packung.",Left,418,Span,16,Green);  // ↳ Unterscheidet verfügbare, bezahlte und vorbestellte Saat.
        string detail=d.Uncovered>0?$"{d.Uncovered} Portionen bleiben offen. {V.RestockNote(key)}".TrimEnd():  // ↳ Initialisiert detail mit je nach d.Uncovered>0 entweder $"{d.Uncovered}… oder d.Beds>d…
            d.Beds>d.OpenBeds?$"Für diesen Plan fehlen noch {d.Beds-d.OpenBeds} freie Beete. Du kannst im Voraus einkaufen.":  // ↳ Verknüpft die Teilausdrücke mit >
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
