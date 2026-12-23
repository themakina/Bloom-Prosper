using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    // Die Summen seit Beginn wachsen über Jahre in die Tausende. Measures.Count setzt den Tausenderpunkt (BP-105).
    internal string SinceStart()=>$"Seit Beginn    ·    {Measures.Count(F.Stats["sold"])} verkauft    ·    {Measures.Count(S.Spoiled)} verdorben    ·    "+  // ↳ Verkauf und Verderb als Zählwerte.
        $"{Measures.Show(S.Water.Total,Unit.Litre)} verbraucht    ·    {Measures.Count(S.Distance)} m zu Fuß";  // ↳ Wasser hat schon Tausenderpunkt, der Weg rundet wie bisher auf ganze Meter.
    int lotPage,purchaseCount=1;  // ↳ Legt lotPage, purchaseCount vom Typ int an
    string chosen="";  // ↳ Initialisiert chosen mit ""
    int grade;  // ↳ Legt grade vom Typ int an
    static string Cash(decimal x)=>Euro.Show(x,true);  // ↳ Cash liefert Euro.Show(x,true)
    string asking="";  // ↳ Initialisiert asking mit ""
    (Valley valley,int id,string item,int q)? askFor;  // ↳ Legt askFor vom Typ (Valley valley,int id,string item,int q)? an
    void Modal(float x,float y,float w,float h,string section,string title,bool close=true,float sectionWidth=0){  // ↳ Rahmen, Ortszeile, Titel, Schließen und Trennlinie eines großen Fensters.
        Card(x,y,w,h,Milk,22);  // ↳ Ruft Card auf
        T(Caps(section),x+30,y+32,sectionWidth>0?sectionWidth:w-110,15,Green);  // ↳ Ortszeile in Großbuchstaben mit Einheiten wie „72 × 72 m“, bei Reitern in derselben Höhe nur bis vor den ersten Reiter, sie wird dann kleiner statt hineinzulaufen.
        T(title,x+30,y+72,w-115,33,Ink,false,true);  // ↳ Ruft T auf
        if(close)Button(x+w-76,y+26,48,46,"×",()=>App.Open(""),size:25);  // ↳ Bietet „×“ als Aktion an, falls close
        DrawLine(new(x+30,y+102),new(x+w-30,y+102),Line,1.5f);  // ↳ Ruft DrawLine auf
    }  // ↳ Ende von Modal
    List<IGrouping<(string K,int Q),Lot>> SaleGroups()=>S.Lots.GroupBy(l=>(l.K,l.Q))  // ↳ Eine Zeile je Ware und Güte über alle Herkunftsorte.
        .OrderBy(g=>g.Min(x=>x.Until)).ThenBy(g=>g.Key.K).ToList();  // ↳ Die zuerst fälligen Gruppen stehen oben.
    internal void SelectHarvest(int bed){  // ↳ Die Auswahl betrifft alle freien Hauschargen derselben Ware und Güte.
        if(bed!=0&&V.SaleFromBed(bed) is {} selection){  // ↳ Die Ladefolge bleibt von der betrachteten Fläche unabhängig.
            (chosen,grade)=selection;  // ↳ Auch eine fehlende Ernte bleibt bis zur manuellen Auswahl sichtbar.
            lotPage=SaleGroups().FindIndex(g=>g.Key==selection)/5;  // ↳ Zur gleichen Seite wie bei der Auswahl aus dem Vorrat springen.
        }else if(grade<0){chosen="";grade=0;}  // ↳ Einen leeren Beetbezug beim nächsten normalen Öffnen verwerfen.
    }  // ↳ Ende der Vorauswahl.
    (Valley valley,int revision,string key,int quality,int amount,bool staff)? smallerKey;  // ↳ Merkt sich die letzte Auswahl auch ohne passendes Angebot.
    Trade? smallerQuote;  // ↳ Die Teilmenge bleibt eine unverbindliche Vorschau.
    Trade? SmallerMarketQuote(){  // ↳ Prüft die größte bezahlbare Menge für den Dorfmarkt.
        var key=(V,V.Revision,chosen,grade,App.Amount,App.Staff);  // ↳ Wechselt beim Laden, bei Bestandsänderungen oder einer neuen Auswahl.
        if(smallerKey==key)return smallerQuote;  // ↳ Wiederverwendet das Ergebnis beim Zeichnen.
        smallerKey=key;smallerQuote=null;  // ↳ Verwirft das Angebot der vorherigen Auswahl.
        decimal budget=V.Buyers.Max(a=>a.Wallet);  // ↳ Nur ein Haushalt kann die gesamte Lieferung übernehmen.
        decimal price=0;  // ↳ Ermittelt die Grenze mit denselben Stückpreisen wie der Dorfmarkt.
        for(int i=0;i<App.Amount;i++){  // ↳ Die gewählte Menge ist bereits auf die Traglast begrenzt.
            price+=V.Game.Price(chosen,grade,i);  // ↳ Berücksichtigt den Mengenabschlag für jedes zusätzliche Stück.
            if(price<=budget)continue;  // ↳ Bei ausreichendem Etat weiter bis zur gewählten Menge prüfen.
            if(i>0)smallerQuote=V.Offer(V.Market.Id,chosen,grade,i,App.Staff);  // ↳ Nur einmal Weg, Käufer und Verfügbarkeit ermitteln.
            break;  // ↳ Ist schon ein Stück zu teuer, bleibt der Vorschlag leer.
        }  // ↳ Ende der Preisprüfung.
        return smallerQuote;  // ↳ Die Freigabe erfolgt weiterhin über den normalen Marktverkauf.
    }  // ↳ Ende der Teilmengenprüfung.
    sealed record ReleaseQuestion(Valley Farm,int Revision,int Day,string Panel,string ActionLabel,string AcceptLabel,TradeLoss Loss,Func<TradeLoss?> Check,Action Accepted);  // ↳ Ausschließlich ein flüchtiger Entwurf in der geöffneten Ansicht.
    ReleaseQuestion? release;  // ↳ Ein früherer Klick ist kein allgemeiner Verzicht auf Vertragsware.
    internal TradeLoss? PendingLoss=>release?.Loss;  // ↳ Bezieht sich auf die tatsächlich angezeigte Rückfrage.
    internal bool KeepCargo(){  // ↳ Eine offene Rückfrage verwerfen, ohne das Gespräch oder die Mengenauswahl zu schließen.
        if(release==null)return false;release=null;return true;  // ↳ Weder ein Auftrag noch eine Absage an den Kunden.
    }  // ↳ Ende des Abbruchs.
    void OfferAfterCheck(Trade offer,Action confirmed)=>ReleaseAfterCheck(  // ↳ Hausanfrage, Markt und persönliche Gebote verwenden dieselbe Kontrolle.
        $"{offer.Units} × {Product(offer.K)} für {Euro.Show(offer.Price)}",()=>V.SaleLoss(offer),confirmed);  // ↳ Der schon angebotene Preis und die Ladung bleiben unverändert.
    void ReleaseAfterCheck(string action,Func<TradeLoss?> check,Action confirmed,string accept="Trotz Lücke verkaufen"){  // ↳ Nur ein zusätzlicher Fehlbestand braucht eine zweite ausdrückliche Entscheidung.
        if(release!=null)return;  // ↳ Ein Doppelklick auf den ursprünglichen Auftrag ist keine Freigabe.
        if(check() is not {} risk){confirmed();return;}  // ↳ Bei freier Ware bleibt der gewohnte direkte Weg erhalten.
        release=new(V,V.Revision,F.Day,App.Panel,action,accept,risk,check,confirmed);  // ↳ Eine einzelne Entscheidung genau an den gezeigten Hof und Auftrag binden.
    }  // ↳ Ende der Freigabevorbereitung.
    void CheckDispatch(string action,IEnumerable<int> units,Action confirmed){  // ↳ Tour, Lagerwechsel und Zutaten greifen auf dieselben freien Stücke zu.
        if(V.Deal==null){confirmed();return;}  // ↳ Ohne Verpflichtung genügt die gewohnte Auftragsprüfung.
        var chosenLots=units.ToArray();  // ↳ Je Einheit eine Kennung festhalten, auch bei mehreren Stücken derselben Charge.
        ReleaseAfterCheck(action,()=>V.CargoLoss(chosenLots),confirmed,"Trotz Lücke beauftragen");  // ↳ Auch Umlagern und Kochen können die spätere Abholung verhindern.
    }  // ↳ Ende der Auftragsprüfung.
    // Fehlmengen vor der Freigabe von Vertragsware und Rest einer kleineren Marktabnahme. Das Verb folgt der Zahl (BP-105.06).
    internal static string MoreMissing(int n)=>$"{n} zusätzlich {Measures.Verb(n,"fehlt","fehlen")}";  // ↳ Was der Verkauf dem Abholabend zusätzlich nimmt.
    internal static string AllMissing(int n)=>$"insgesamt {Measures.Verb(n,"fehlt","fehlen")} {n}";  // ↳ Fehlmenge am Abholabend nach dem Verkauf.
    internal static string BudgetRest(int units,int rest)=>$"Etat reicht für {units} Stück · {rest} {Measures.Verb(rest,"bleibt","bleiben")} frei";  // ↳ Kleinere Abnahme im Dorf und der freie Rest.
    void ReleaseCard(ReleaseQuestion ask){  // ↳ Die früheste durch den Verkauf verschlechterte Verpflichtung mit ihren wirklichen Bedingungen zeigen.
        var risk=ask.Loss;var d=risk.Contract;  // ↳ Ein zweiter Betrieb derselben Ware darf nicht mit dem früheren verwechselt werden.
        Modal(397,201,806,492,"Vor der Freigabe","Vertragsware abgeben?",false);  // ↳ Keine Bedienung der verdeckten Auswahl.
        T(ask.ActionLabel,432,338,736,21,Ink,false,true);  // ↳ Verkauf und früher vereinbarte Abholung getrennt benennen.
        T($"Tag {risk.Day} · {Valley.Content.Buyers[d.Buyer].Name} erwartet {d.Units} × {Product(d.K)}",432,382,736,19,Ink);  // ↳ Nennen des betroffenen Abends statt des ersten Vertrags.
        T($"Lager bis dahin · {risk.Before} → {risk.After} Stück · {MoreMissing(risk.Additional)}",432,426,736,18,Rust,false,true);  // ↳ Der Vergleich enthält nur freie, dann noch haltbare Hausware, „1 zusätzlich fehlt“ in der Einzahl.
        T($"Abholung aus Lager · {risk.PreviousPickup} → {risk.ExpectedPickup} Stück · {AllMissing(risk.Missing)}",432,469,736,17,Ink);  // ↳ Auch eine volle oder anteilige Mindestabnahme wird berücksichtigt, „insgesamt fehlt 1“ in der Einzahl.
        Hint($"Ohne Ersatz drohen bis zu {Euro.Show(d.Penalty)} Strafe an diesem Abend. Spätere Abende können ebenfalls betroffen sein. Künftige Ernten sind hier nicht eingerechnet.",432,508,736,Ink,17,24);  // ↳ Kein vorweggenommener Ausfall und keine zweite Strafe aus einem Plansaldo.
        CancelButton(432,606,320,51,"Ware behalten",()=>KeepCargo());  // ↳ Menge und Kundenauswahl bleiben bestehen.
        ConfirmButton(766,606,402,51,ask.AcceptLabel,()=>{  // ↳ Erst diese Handlung erlaubt das Übergehen der früheren Zusage.
            if(!ReferenceEquals(release,ask))return;release=null;  // ↳ Eine Wiederholung des alten Tastendrucks bleibt ohne Wirkung.
            if(ask.Farm!=V||ask.Day!=F.Day||ask.Panel!=App.Panel||ask.Revision!=V.Revision||ask.Check()!=ask.Loss){  // ↳ Veränderte Gefahr vor dem ersten Auftrag verwerfen.
                RetrySaleNotice();return;  // ↳ Im Ursprungsfenster das aktualisierte Angebot prüfen.
            }  // ↳ Ende der erneuten Prüfung.
            ask.Accepted();  // ↳ Die ursprüngliche Fachprüfung von Preis, Charge, Weg und Rechten bleibt zusätzlich verbindlich.
        },primary:true);  // ↳ Freigabe nur für diesen Auftrag.
    }  // ↳ Ende der Einzelentscheidung.
    internal string ShopDealStock {get;private set;}="";  // ↳ Sichtbare Deckung der nächsten Abholung, ohne Buchung oder Reservierung.
    void ReviewShopDeal(bool contract){  // ↳ Preise, Kaufanfragen und Abholabende teilen sich den Rückweg in denselben Verkauf.
        var farm=V;int amount=App.Amount,stand=App.OfferId;var offerKey=askFor;string price=asking;  // ↳ Nur die Eingabe merken, kein Angebot übernehmen.
        var previous=detailReturn;int packs=purchaseCount;  // ↳ Auch der Rückweg zum Ernteplan und die Einkaufsmenge gehören zum geöffneten Handel.
        var selection=(chosen,grade,lotPage);  // ↳ Auch ein Beet ohne passende Charge ist eine bewusste Auswahl mit Güte −1.
        if(contract){  // ↳ Beim Sprung zuerst die tatsächlich durch den Verkauf gefährdete Abholung wählen.
            var loss=checkedTrade is {} current&&current.K==chosen?V.SaleLoss(current):null;  // ↳ Ohne Verkaufsangebot weiterhin den ersten Termin dieser Ware zeigen.
            ShowOverview("deal");SelectAgreement(loss?.Contract??V.ContractFor(chosen)??V.Deal);DealByEvening=true;  // ↳ Den betroffenen Betrieb statt des zuerst fälligen Vertrags wählen.
            focusDeadline=loss?.Day??0;  // ↳ Auch die fünfte oder eine spätere Zeile gezielt aufschlagen.
        }  // ↳ Der Vertrag führt weiterhin zu den einzelnen Abholabenden.
        else{dealView=false;App.Open("village");}  // ↳ Die Anfrage oder der Preisvergleich darf nicht den zuletzt gelesenen Vertrag öffnen.
        detailReturn=(farm,"Zum Handel",()=>{  // ↳ Die allgemeine Menüsteuerung verwirft den Rückweg bei einem anderen Ziel.
            if(V!=farm)return;  // ↳ Eine alte Schaltfläche darf keinen Entwurf auf einen anderen Hof übertragen.
            App.Open("shop");detailReturn=previous;purchaseCount=packs;  // ↳ Der Fensterwechsel verwirft die bisherigen Angebote.
            (chosen,grade,lotPage)=selection;  // ↳ Der direkte Rückweg behält die Beetkultur. Verfügbarkeit und Traglast prüft der Handel erneut.
            App.Amount=amount;  // ↳ Der Handel begrenzt die Menge vor der neuen Preisprüfung auf freien Vorrat und aktuelle Tragkraft.
            App.OfferId=stand>0&&V.By(stand) is {Kind:"stand",Owner:0}?stand:0;  // ↳ Ein fehlender eigener Stand bleibt nicht als Ziel gewählt.
            askFor=offerKey;asking=price;  // ↳ Bei gewechselter Ware oder anderem Stand löscht der Handel den alten Wunschpreis.
        });  // ↳ Die Auswahl löst keinen Verkauf aus.
    }  // ↳ Ende des Rückwegs aus dem Dorfhandel.
    Trade? checkedTrade;  // ↳ Die Angebotsberechnung erzeugt nach jeder Änderung von Hof, Auswahl oder Revision ein neues Angebot.
    (int Stock,int After,string Warning,int Reduced) tradeRisk;  // ↳ Der Terminvergleich muss bei unverändertem Angebot nicht in jedem Bild laufen.
    void RetrySaleNotice(){  // ↳ Der nächste Klick soll sich auf den neu berechneten Stand beziehen.
        stallSignature=null;checkedTrade=null;  // ↳ Verwirft beide Angebote und die bisherige Vertragsauskunft.
        App.Tell("Die Deckung hat sich geändert. Prüfe Menge und Vertrag erneut.");  // ↳ Die Auswahl bleibt ohne Auftrag stehen.
    }  // ↳ Ende des Hinweises zur erneuten Prüfung.
    (int Next,int Gap,bool Partial,string Warning)? SaleImpact(Trade offer,bool refresh){  // ↳ Vergleicht nur die tatsächliche Verschlechterung durch diesen Verkauf.
        if(V.ContractFor(offer.K) is not {} deal)return null;  // ↳ Eine unbeteiligte Ware löst keine Rückfrage aus.
        var risk=refresh?V.TradeDealRisk(offer,false):tradeRisk;  // ↳ Auch bei identischer Ladung können andere Chargen inzwischen fehlen.
        if(risk.Warning=="")return null;  // ↳ Ein weiter sicherer Verkauf bleibt direkt möglich.
        return (deal.Next,Math.Max(0,deal.Units-risk.After),deal.AllowPartial,risk.Warning);  // ↳ Frist, angezeigte Fehlmenge und Abholregel gehören zur Entscheidung.
    }  // ↳ Ende des Vergleichs für den Bestätigungsklick.
    void ShortenOffer(int amount){  // ↳ Prüft vor der Übernahme auch die neu zugeteilten Chargen der kleineren Menge.
        var cut=V.Offer(V.Market.Id,chosen,grade,amount,App.Staff);  // ↳ Der Markt greift auf dieselbe Entnahmereihenfolge wie der Stand zu.
        if(cut==null&&localQuote is {} stand)cut=stand.UnitPrice>0  // ↳ Nur am Stand mögliche Verkäufe behalten ihren gewählten Stückpreis.
            ?V.StandOffer(stand.Stall,chosen,grade,amount,App.Staff,stand.UnitPrice)  // ↳ Fragt die Haushalte für die kleinere Ladung erneut an.
            :V.Offer(stand.Stall,chosen,grade,amount,App.Staff);  // ↳ Prüft die regionale Abnahme samt Hofzuschlag.
        if(cut==null||cut.Units!=amount||V.TradeDealRisk(cut,false).Warning!=""){RetrySaleNotice();return;}  // ↳ Kein unsicherer Vorschlag und kein stiller Wechsel der Menge.
        App.Amount=amount;  // ↳ Ändert allein die Auswahl, ohne einen Verkauf zu bestätigen.
    }  // ↳ Ende der Mengenprüfung.
    void ShopDeal(SupplyDeal d,Trade? offer){  // ↳ Markt und Hofstand verwenden für dieselbe Auswahl dieselben Chargen.
        if(offer==null){  // ↳ Ohne ausführbares Angebot zeigt die Übersicht nur den freien Hausbestand.
            int free=V.DealSale(chosen,grade,0).Stock;  // ↳ Kein Stück ist für einen neuen Verkauf ausgewählt.
            tradeRisk=(free,free,"",0);  // ↳ Entfernt Warnung und Kürzung der vorherigen Auswahl.
        }else if(!ReferenceEquals(checkedTrade,offer))tradeRisk=V.TradeDealRisk(offer);  // ↳ Wertet die tatsächliche Ladung des neuen Angebots aus.
        checkedTrade=offer;  // ↳ Auch ein fehlendes Angebot beendet die vorherige Vorschau.
        var (stock,after,warning,reduced)=tradeRisk;  // ↳ Ein gemeinsamer Vergleich liefert Anzeige und Mengenempfehlung.
        string when=d.Next==F.Day?"Heute Abend":$"Tag {d.Next} abends";  // ↳ Der nächste Termin bleibt auch bei einer späteren Warnung sichtbar.
        T($"{when}   ·   {d.Units} × {Product(d.K)}",212,155,417,18,Ink,false,true);  // ↳ Zeigt die vereinbarte Menge.
        T(DealMinimum(d.Grade)+"   ·   ohne künftige Ernte",212,182,417,16,Fade);  // ↳ Schließt ungesicherte Ernten ausdrücklich aus.
        int gap=Math.Max(0,d.Units-after);  // ↳ Zeigt die gesamte Lücke am nächsten Abend.
        bool later=gap==0&&warning!="";  // ↳ Der nächste Abend ist gedeckt, ein späterer verliert Ware.
        ShopDealStock=offer==null?"Kein Angebot für diese Auswahl":later?warning:$"Bis dahin haltbar im Haus   ·   {stock} frei";  // ↳ Unterscheidet eine nicht verfügbare Menge vom ausführbaren Verkauf.
        T(ShopDealStock,640,155,353,16,later?Rust:Ink);  // ↳ Der Warntext bleibt auch ohne Farbunterscheidung eindeutig.
        string outlook=after<stock?$"Nach Verkauf {after}":"Für diesen Abend";  // ↳ Unbeteiligte Ware ändert den Vorrat nicht.
        string state=gap==0?"reicht aus":gap==1?"1 fehlt":$"{gap} fehlen";  // ↳ Nennt die noch fehlende Menge in Stück.
        string detail=offer==null?$"{stock} frei · "+(gap>0?state:"ohne Verkauf"):later?$"Nach Verkauf {after} bis Tag {d.Next}":$"{outlook}   ·   {state}";  // ↳ Ohne Angebot wird nur der derzeitige Vorrat ausgewiesen.
        T(detail,640,182,353,16,gap>0?Rust:later||offer==null?Ink:Green);  // ↳ Eine Entwarnung gehört ausschließlich zur geprüften Ladung.
        if(reduced>0)Button(1001,147,178,43,$"Auf {reduced} kürzen",()=>ShortenOffer(reduced),size:16,control:"Verkaufsmenge kürzen",  // ↳ Der Vorschlag gilt erst nach erneuter Prüfung beim Klick.
            advice:"So fehlt an keinem offenen Abend mehr Lagerware als vor dem Verkauf.");  // ↳ Bereits vorhandene Lücken bleiben möglich.
        NoticeLink(1189,147,201,43,"Vertrag prüfen",()=>ReviewShopDeal(true),gap>0||later,size:16,  // ↳ Auch bei einer Folgefrist zur Abendansicht führen.
            control:"Vorrat zum Vertrag",advice:"Prüfe alle Termine mit der erwarteten Ernte vor dem Verkauf.");  // ↳ Der Vertrag zeigt den Stand ohne die unverbindliche Auswahl.
    }  // ↳ Ende der Vorratsanzeige.
    void Shop(){  // ↳ Definiert die Aktion Shop
        if(flowers!=null){FlowerWindow();return;}
        if(talk!=null){TalkWindow();return;}  // ↳ Führt den Zweig aus, wenn talk!=null
        if(materialSite>0&&V.By(materialSite) is {Kind:"yard"} yard){MaterialWindow(yard);return;}  // ↳ Führt den Zweig aus, wenn materialSite>0&&V.By(materialSite) is…
        if(shopping){StoreWindow();return;}  // ↳ Führt den Zweig aus, wenn shopping
        if(MarketPriceWindow())return;  // ↳ Zeigt die Einzelpreise anstelle der Verkaufsaktionen.
        if(compareAt!=0&&V.By(compareAt) is {Kind:"stand",Owner:0} focus&&V.FreeForSale(chosen,grade)>0){  // ↳ Nur eine verkaufbare Gruppe für den Gebotsvergleich übernehmen.
            CompareOffers(focus);return;  // ↳ Ruft CompareOffers mit focus auf
        }  // ↳ Ende von Bedingung compareAt!=0&&V.By(compareAt) is…
        void SelectSeller(bool staff){  // ↳ Definiert die lokale Funktion SelectSeller
            App.Staff=staff;  // ↳ Setzt App.Staff auf staff
            App.Amount=V.TransportLimit(staff);  // ↳ Setzt App.Amount auf V.TransportLimit(staff)
        }  // ↳ Ende von SelectSeller
        int lift=V.Deal==null?0:64;  // ↳ Schafft nur bei laufender Zusage Raum über den unveränderten Warenlisten.
        Modal(176,100-lift,1248,697+lift,$"{S.Village}     /     Tag {F.Day}     /     {Euro.Show(F.Money)}","Handel & Vorräte");  // ↳ Ruft Modal auf
        ReturnButton(1081,102-lift);  // ↳ Führt vom Vorrat zum zuvor gewählten Erntetag zurück.
        bool showFlowers=S.Bouquet!=null||grade>=0&&Valley.CutFlower(chosen);
        string villageTitle=showFlowers?"Dorfhandel":F.World.Open==null?"Dorfhandel   ·   Preise":"Dorfhandel   ·   Anfrage";
        NoticeLink(1021,141-lift,showFlowers?149:289,41,villageTitle,()=>ReviewShopDeal(false),F.World.Open!=null,control:"Dorfhandel");  // ↳ Auch nach dem Preisvergleich die zuvor gewählte Ladung wieder anbieten.
        if(showFlowers)NoticeLink(1180,141-lift,130,41,"Floristik",OpenFlowers,control:"Floristik",  // ↳ Hält den Zugang zur Floristik auf gleicher Höhe.
            advice:S.Bouquet==null?"Drei gleichwertige Stiele zum Strauß binden.":"Deinen Strauß prüfen, verkaufen oder lösen.");
        Button(211,214,78,36,"‹",()=>shopSeedPage--,  // ↳ Bietet „‹“ als Aktion an
            blocked:(shopSeedPage>0)?null:"Du bist am Anfang der Liste.",size:21,control:"Sortiment zurück");  // ↳ Übergibt (shopSeedPage>0)?null:"Du bist am Anfang…
        T($"Saatgut   {shopSeedPage+1} / {(Main.CropsList.Length+SeedRows-1)/SeedRows}",294,232,140,19,Ink,true,true);  // ↳ Ruft T auf
        Button(440,214,76,36,"›",()=>shopSeedPage++,  // ↳ Bietet „›“ als Aktion an
            blocked:((shopSeedPage+1)*SeedRows<Main.CropsList.Length)?null:"Es gibt keine weiteren Einträge.",size:21,control:"Sortiment weiter");  // ↳ Übergibt ((shopSeedPage+1)*SeedRows<Main.CropsList…
        LinkButton(560,141-lift,140,41,V.PendingPurchase==null?"Fachmarkt":V.Returning?"Rückgabe":"Abholung",()=>OpenStore(),false,control:"Fachmarkt");  // ↳ Ruft LinkButton auf
        LinkButton(712,141-lift,160,41,"Pflanzenbuch",()=>OpenPlant(Flora.Profiles[App.Crop].Ref));  // ↳ Ruft LinkButton auf
        LinkButton(884,141-lift,120,41,"Hofatlas",()=>OpenCatalog("sort.discovery"),false);  // ↳ Ruft LinkButton auf
        int i=0;  // ↳ Initialisiert i mit 0
        foreach(var key in Main.CropsList.Skip(shopSeedPage*SeedRows).Take(SeedRows).Append("compost")){  // ↳ Verarbeitet jedes key aus Main.CropsList.Skip(shopSeedPage*SeedRows)…
            int y=256+i++*39;  // ↳ Initialisiert y mit 256+i++*39
            // Today's price of the garden centre, which is lower on offer days (Bargains.cs).
            var price=V.ShelfPrice(key,purchaseCount);  // ↳ Initialisiert price mit V.ShelfPrice(key,purchaseCount)
            var name=key=="compost"?"Kompost":Valley.Content.Goods[key].Name;  // ↳ Initialisiert name mit je nach key=="compost" entweder "Kompost" oder Valley.Content…
            // Saatgut als ruhige Liste wie die Chargen daneben: Die ganze Zeile öffnet den Fachmarkt,
            // der Preis steht rechts in Messing statt auf einer eigenen Platte.
            if(i>1)DrawLine(new(222,y+1),new(506,y+1),new Color(Edge,.34f),1);  // ↳ Ruft DrawLine auf, falls i>1
            var ink=RowFace(new(212,y+2,304,37),"Einkauf "+key,()=>OpenStore(key,purchaseCount),false,true,"Öffnet die Liste ohne Zahlung. "+V.Spending(price)+(V.OfferNote(key) is {Length:>0} note?$" {note}.":""));  // ↳ Initialisiert ink mit RowFace(new(212,y+2,304,37),"Einkauf "+key…
            Icon(key,230,y+22,36);T(name,256,y+22,105,17,ink);  // ↳ Ruft Icon auf
            T("× "+(key=="compost"?F.Items[key]:F.Seeds[key]),368,y+22,48,18,Fade,true);  // ↳ Ruft T auf
            T(Euro.Show(price),419,y+22,88,17,Ochre,false,false,true);  // ↳ Ruft T auf
        }  // ↳ Ende von Schleife über Main.CropsList.Skip…
        RangeField("pack-size","Anzahl",212,622,294,purchaseCount,1,20,n=>purchaseCount=n,  // ↳ Ruft RangeField auf
            hint:"Eine Zeile öffnet den Warenkorb. Saatgut ab 5 Portionen mit 5 %, ab 10 mit 10 % Rabatt. Kompost bleibt zum Stückpreis.");  // ↳ Übergibt "Eine Zeile öffnet den Warenkorb. Saatgut…
        T(purchaseCount>=10?"10 % Rabatt auf Saatgut":purchaseCount>=5?"5 % Rabatt auf Saatgut":"Saatgut ab 5 Stück günstiger",214,692,292,16,Green,true);  // ↳ Ruft T auf
        // Das Saatgeschenk ist eine Platte, solange es wartet. Danach bleibt nur die Zeile.
        if(F.DailySeed)T("Saatgeschenk heute abgeholt",214,746,292,16,Fade,true);  // ↳ Zeichnet den Text „Saatgeschenk heute abgeholt“, falls F.DailySeed
        else Button(214,724,292,43,"+ 2 Radieschensamen   ·   täglich",()=>App.Act(V.Game.Gift()),size:16);  // ↳ Führt den Alternativzweig aus
        DrawLine(new(530,228),new(530,765),Line,2);  // ↳ Ruft DrawLine auf
        T($"Vorrat   {V.Stock} / {V.Capacity}",558,234,185,20,Ink,false,true);  // ↳ Ruft T auf
        NoticeLink(747,214,158,37,V.DueRoutes>0?$"Lieferungen · {V.DueRoutes}":"Lieferungen",()=>OpenFreight(),V.DueRoutes>0,control:"Lieferungen");  // ↳ Ruft NoticeLink auf
        var groups=SaleGroups();  // ↳ Die Vorauswahl und die Liste benutzen dieselbe Reihenfolge.
        if(grade>=0&&groups.All(g=>g.Key!=(chosen,grade))&&groups.Count>0){chosen=groups[0].Key.K;grade=groups[0].Key.Q;}  // ↳ Bei fehlender Beetkultur keine andere Ware anbieten.
        ShopDealStock="";  // ↳ Nach Vertragsende bleibt kein Hinweis des vorherigen Besuchs stehen.
        int available=groups.Count>0&&grade>=0?V.FreeForSale(chosen,grade):0,limit=Math.Min(available,V.TransportLimit(App.Staff));  // ↳ Prüft die Menge vor den Rückwegen für leere und gebundene Ware.
        if(limit==0&&(V.ContractFor(chosen)??V.Deal) is {} inactive)ShopDeal(inactive,null);  // ↳ Ohne Angebot bleibt die Vertragsübersicht erreichbar.
        lotPage=Math.Clamp(lotPage,0,Math.Max(0,(groups.Count-1)/5));  // ↳ Setzt lotPage auf den begrenzten Wert aus (lotPage,0,Math.Max(0,(groups.Count-1)/5))
        i=0;  // ↳ Setzt i auf 0
        foreach(var group in groups.Skip(lotPage*5).Take(5)){  // ↳ Verarbeitet jedes group aus groups.Skip(lotPage*5).Take(5)
            var (key,q)=group.Key;int y=262+i++*66;bool selected=chosen==key&&grade==q;  // ↳ Setzt var (key,q) auf group.Key
            // Chargen als Zeilen einer Liste: flach, die Auswahl trägt Fläche und Messingmarke.
            if(i>1)DrawLine(new(564,y-3),new(894,y-3),new Color(Edge,.34f),1);  // ↳ Ruft DrawLine auf, falls i>1
            var ink=RowFace(new(552,y,354,60),"Charge "+key+" "+q,()=>{chosen=key;grade=q;App.Amount=V.TransportLimit(App.Staff);},selected);  // ↳ Initialisiert ink mit RowFace(new(552,y,354,60),"Charge "+key+"…
            Icon(key,586,y+30,45);  // ↳ Ruft Icon auf
            T(Valley.Content.Goods[key].Name+"  ·  "+Valley.Content.Quality[q],619,y+18,212,18,ink);  // ↳ Ruft T auf
            int days=group.Min(x=>x.Until)-F.Day,total=group.Sum(x=>x.N),atHome=group.Sum(V.FreeForSale);  // ↳ Zwischen Gesamtbestand und verfügbarem Hausbestand unterscheiden.
            string due=days==0?"Heute fällig":days==1?"Morgen fällig":$"In {days} Tagen fällig";  // ↳ Initialisiert due mit je nach days==0 entweder "Heute fällig" oder days==1?"Morgen…
            if(group.First().Cultivar is {} cultivar&&group.All(l=>l.Cultivar==cultivar))due+="   ·   "+Valley.FruitName(cultivar);  // ↳ Eine Sorte nur für eine vollständig sortenreine Gruppe nennen.
            int blocked=group.Where(l=>l.HeldSince>0).Sum(l=>l.N);  // ↳ Initialisiert blocked mit die Summe für group.Where(l=>l.HeldSince>0)
            int cold=group.Sum(V.FreeCooled);  // ↳ Gekühlte Ware hat einen eigenen Absatzweg.
            if(cold>0)due=$"{atHome} Haus · {cold} gekühlt"+(atHome+cold<total?$" · {total-atHome-cold} gebunden":"");  // ↳ Zählt gesperrte, verladene und reservierte Stücke nur einmal.
            else if(blocked>0)due=$"{atHome} frei   ·   {blocked} gesperrt";  // ↳ Ohne freie Kühlware bleibt die Qualitätswarnung vorn.
            else if(atHome<total)due+=$"   ·   {total-atHome} gebunden";  // ↳ Sonst gilt die Bedingung atHome<total
            T(due,619,y+42,265,15,days==0?Rust:Fade);  // ↳ Ruft T auf
            T("× "+total,836,y+18,59,18,selected?Ochre:ink,false,false,true);  // ↳ Ruft T auf
        }  // ↳ Ende von Schleife über groups.Skip(lotPage*5).Take…
        if(groups.Count>5){  // ↳ Führt den Zweig aus, wenn groups.Count>5
            PageButton(554,595,92,34,"Zurück",()=>lotPage--,  // ↳ Ruft PageButton auf
                blocked:(lotPage>0)?null:"Du bist am Anfang der Liste.");  // ↳ Übergibt (lotPage>0)?null:"Du bist am Anfang der…
            T($"{lotPage+1} / {(groups.Count+4)/5}",652,612,145,16,Ink,true);  // ↳ Ruft T auf
            PageButton(810,595,92,34,"Weiter",()=>lotPage++,  // ↳ Ruft PageButton auf
                blocked:((lotPage+1)*5<groups.Count)?null:"Es gibt keine weiteren Einträge.");  // ↳ Übergibt ((lotPage+1)*5<groups.Count)?null:"Es gibt…
        }  // ↳ Ende von Bedingung groups.Count>5
        if(groups.Count==0){  // ↳ Führt den Zweig aus, wenn groups.Count==0
            Icon("basket",724,395,102);  // ↳ Ruft Icon auf
            // Der leere Vorrat nennt, was zum Spielstand passt: erster Verkauf, wartender Einkauf oder die nächste Ernte.
            bool waiting=V.PendingPurchase is {FromShop:true,Carrier:<0};  // ↳ Initialisiert waiting mit V.PendingPurchase is {FromShop:true…
            T(!V.HasSold?"Dein erster Verkauf":waiting?"Dein Einkauf wartet":"Noch keine Ware im Haus",562,488,333,23,Ink,true,true);  // ↳ Ruft T auf
            Hint(!V.HasSold?"Säe und gieße Radieschen. Ernte nach zwei Wachstumstagen. Sobald die Ware am Haus ist, kannst du sie verkaufen.":  // ↳ Ruft Hint auf
                waiting?"Die bezahlte Ware liegt am Fachmarkt. Oben über „Abholung“ startest du den Weg. Erst am Haus ist sie nutzbar.":  // ↳ Ergänzt die Argumente von Hint
                "Geerntete Ware erscheint hier, sobald sie am Haus liegt. Saatgut kaufst du links über den Preis nach.",570,524,320,Fade);  // ↳ Ergänzt die Argumente von Hint
        }  // ↳ Ende von Bedingung groups.Count==0
        bool free=!V.Busy&&V.Player.Next==null;  // ↳ Initialisiert free mit !V.Busy&&V.Player.Next==null
        bool largeBasket=F.Up["bag"]>0;  // ↳ Initialisiert largeBasket mit F.Up["bag"]>0
        T(!free&&!V.HasBarrow?"Karrenkauf nach Abschluss der Aufträge":"Transport   ·   Mira nutzt immer den Korb",554,651,352,16,Fade,true);  // ↳ Ruft T auf
        // Gekauftes Gerät steht als Zeile da, nur ein offener Kauf trägt eine Platte.
        if(largeBasket)T("Großer Korb   ·   14 Stück   ·   vorhanden",572,696,330,17,Sub);  // ↳ Zeichnet den Text „Großer Korb  ·  14 Stück  ·  vorhanden“, falls largeBasket
        else Button(554,674,352,43,"Großer Korb   ·   14 Stück   ·   45,00 €",  // ↳ Führt den Alternativzweig aus
            ()=>{if(App.Act(V.Upgrade(),true))SelectSeller(App.Staff);},  // ↳ Übergibt ()=>{if(App.Act(V.Upgrade(),true)…
            blocked:(!largeBasket&&F.Money>=Valley.BasketCost)?null:largeBasket?"Du besitzt bereits einen großen Korb.":$"Es fehlen {Bloom.Euro.Show(Valley.BasketCost-F.Money)}. Prüfe die Hofkasse.",size:17,advice:V.Spending(Valley.BasketCost)+" Erweitert Tragkraft und Vorrat.");  // ↳ Übergibt (!largeBasket&&F.Money>=Valley.BasketCost…
        if(V.HasBarrow)T("Schubkarre   ·   24 Stück   ·   vorhanden",572,746,330,17,Sub);  // ↳ Zeichnet den Text „Schubkarre  ·  24 Stück  ·  vorhanden“, falls V.HasBarrow
        else Button(554,724,352,43,$"Schubkarre   ·   24 Stück   ·   {Euro.Show(Valley.BarrowPrice)}",  // ↳ Führt den Alternativzweig aus
            ()=>{if(App.Act(V.BuyBarrow(),true))SelectSeller(App.Staff);},  // ↳ Übergibt ()=>{if(App.Act(V.BuyBarrow(),true)…
            blocked:(!V.HasBarrow&&free&&F.Money>=Valley.BarrowPrice)?null:V.HasBarrow?"Du besitzt bereits eine Schubkarre.":!free?"Warte bis zum Arbeitsende.":$"Es fehlen {Bloom.Euro.Show(Valley.BarrowPrice-F.Money)}. Prüfe die Hofkasse.",size:17,control:"Schubkarre kaufen",advice:V.Spending(Valley.BarrowPrice)+" Mehr Tragkraft für eigene Wege.");  // ↳ Übergibt (!V.HasBarrow&&free&&F.Money>=Valley…
        Box(929,220,463,548,Pine,18);  // ↳ Ruft Box auf
        T("Verkaufsweg",953,257,300,26,Milk,false,true);  // ↳ Zeichnet den Text „Verkaufsweg“
        T($"{(!App.Staff&&V.HasBarrow?"Schubkarre":"Korb")}   ·   {V.TransportLimit(App.Staff)} Stück",1135,257,233,17,Sub,false,false,true);  // ↳ Ruft T auf
        if(V.Shift){  // ↳ Führt den Zweig aus, wenn V.Shift
            ChoiceButton(953,291,190,43,S.Name,()=>SelectSeller(false),!App.Staff,true,true);  // ↳ Ruft ChoiceButton auf
            ChoiceButton(1151,291,217,43,$"Mira   ·   {Many(4-S.Trips,"Weg","Wege")}",()=>SelectSeller(true),  // ↳ Mira mit ihren übrigen Wegen, „1 Weg“ in der Einzahl (BP-105.06).
                blocked:(S.Trips<4)?null:"Mira hat ihre vier Fahrten verbraucht. Übernimm selbst oder warte auf die nächste Schicht.",selected:App.Staff,dark:true);  // ↳ Übergibt (S.Trips<4)?null:"Mira hat ihre vier…
        }else Button(953,291,415,43,"Mira buchen   ·   4 Wege heute   ·   18,00 €",()=>{if(App.Act(V.Hire(),true))SelectSeller(true);},  // ↳ Ende von Bedingung V.Shift
            blocked:(F.Money>=Valley.ShiftCost)?null:$"Es fehlen {Bloom.Euro.Show(Valley.ShiftCost-F.Money)}. Prüfe die Hofkasse.",dark:true,size:17,advice:V.Spending(Valley.ShiftCost)+" Die Schicht endet um Mitternacht.");  // ↳ Übergibt (F.Money>=Valley.ShiftCost)?null:$"Es…
        var stalls=S.Sites.Where(b=>b.Kind=="stand"&&b.Owner==0).OrderBy(b=>b.Id).ToList();  // ↳ Initialisiert stalls mit eine Liste aus S.Sites.Where(b=>b.Kind=="stand"&&b.Owner=…
        var stall=stalls.Find(x=>x.Id==App.OfferId)??stalls.FirstOrDefault();  // ↳ Initialisiert stall mit stalls.Find(x=>x.Id=… oder ersatzweise stalls.FirstOrDefaul…
        if(groups.Count==0){  // ↳ Führt den Zweig aus, wenn groups.Count==0
            Hint("Der Markt zahlt den Tagespreis. Am eigenen Stand kannst du Gebote vergleichen oder die regionale Abnahme mit 10 % Aufschlag wählen.",954,397,385,Sub,20,30);  // ↳ Ruft Hint auf
            Hint("Von Haus und Kühlraum aus sind auch Dorfrunden möglich. Bezahlt wird bei der Übergabe.",954,572,385,Milk,19,27);  // ↳ Ruft Hint auf
            Button(953,692,415,48,"Dorfmarkt ansehen",()=>{App.Open("");App.Focus(V.Market);},true);return;  // ↳ Bietet „Dorfmarkt ansehen“ als Aktion an
        }  // ↳ Ende von Bedingung groups.Count==0
        if(grade<0){  // ↳ Vom Beet ohne passenden Bestand aus keine andere Ware stillschweigend anbieten.
            App.Amount=0;  // ↳ Erst ein Klick auf eine bestehende Vorratsgruppe wählt eine Menge.
            T(Product(chosen),953,430,415,24,Milk,true,true);  // ↳ Die auf dem Beet gewählte Kultur bleibt erkennbar.
            Hint("Noch kein Vorrat dieser Kultur. Wähle eine andere Ware aus der Liste oder bringe die Ernte ins Haus.",976,488,368,Sub,18,26);  // ↳ Die Ernte auf dem Beet zählt nicht zum Lager.
            return;  // ↳ Ohne Ware kein Gebot.
        }  // ↳ Ende der leeren Auswahl.
        T($"{Product(chosen)} · {Valley.Content.Quality[grade]} · {available} frei im ganzen Hauslager",953,409,415,16,Sub);  // ↳ Den Umfang bei jeder Menge sichtbar halten, ohne ein bestimmtes Beet zu versprechen.
        if(limit<=0){  // ↳ Führt den Zweig aus, wenn limit<=0
            App.Amount=0;  // ↳ Setzt App.Amount auf 0
            Icon(chosen,1160,454,60);  // ↳ Unter der Mengenangabe bleibt die gesperrte Ware sichtbar.
            if(V.ColdSaleHint(chosen,grade) is {} chilled){  // ↳ Bietet die passende freie Charge vor Hinweisen auf andere gesperrte Partien an.
                T(chilled.Title,954,504,413,25,Milk,true,true);  // ↳ Nennt die freie Menge für diese Charge.
                Hint(chilled.Detail,976,552,368,Sub,18,26);  // ↳ Erklärt Direktlieferung und Umlagerung.
                Button(953,692,415,48,"Absatz prüfen",()=>EnterStep(chilled),true);return;  // ↳ Übernimmt genau die ausgewählte Charge ohne Buchung.
            }  // ↳ Nur bei fehlender freier Kühlware folgt die Sperrprüfung.
            var held=S.Lots.FirstOrDefault(l=>l.K==chosen&&l.Q==grade&&l.HeldSince>0);  // ↳ Initialisiert held mit den ersten Treffer oder den Standardwert aus S.Lots
            if(held!=null){  // ↳ Führt den Zweig aus, wenn held!=null
                T("Qualitätssperre",954,504,413,25,Milk,true,true);  // ↳ Zeichnet den Text „Qualitätssperre“
                Hint($"Charge #{held.Id} ist seit Tag {held.HeldSince} gesperrt. Die Haltbarkeit läuft weiter. Prüfe den Bestand vor einem Verkauf.",976,552,368,Sub,18,26);  // ↳ Ruft Hint auf
                Button(953,692,415,48,"Sperre prüfen",()=>OpenInspection(held.Id),true);return;  // ↳ Bietet „Sperre prüfen“ als Aktion an
            }  // ↳ Ende von Bedingung held!=null
            if(S.Bouquet is {} bouquet&&bouquet.K==chosen&&bouquet.Q==grade){
                T("Strauß reserviert",954,504,413,25,Milk,true,true);
                Hint("Unter Floristik siehst du die einzelnen Stiele, ihren Standort und ihre Haltbarkeit.",976,552,368,Sub,18,26);
                return;
            }
            T("Ware gebunden",954,504,413,25,Milk,true,true);  // ↳ Zeichnet den Text „Ware gebunden“
            Hint(V.IngredientHeld(chosen,grade)?"Diese Güte ist für die Küche oder einen Imbiss vorgemerkt.":"Die Ware ist unterwegs, gekühlt oder reserviert. Unter Lieferungen kannst du den Lagerort prüfen und direkt aus der Kühlzelle verkaufen.",976,552,368,Sub,18,26);  // ↳ Den Grund für die fehlende Verfügbarkeit erklären.
            Button(953,692,415,48,"Zum Chargenlager",()=>OpenFreight(2),true);  // ↳ Bietet „Zum Chargenlager“ als Aktion an
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung limit<=0
        App.Amount=Math.Clamp(App.Amount,1,limit);  // ↳ Setzt App.Amount auf den begrenzten Wert aus (App.Amount,1,limit)
        if(limit==1)T("Menge    ·    1 Stück verfügbar",953,377,400,18,Milk);  // ↳ Zeichnet den Text „Menge  ·  1 Stück verfügbar“, falls limit==1
        else RangeField("quantity","Menge",953,356,284,App.Amount,1,limit,n=>App.Amount=n,dark:true,hint:"Nur freie Ware bis zur Traglast. Die Übergabe erfolgt erst am Ziel.");  // ↳ Führt den Alternativzweig aus
        if(limit>1)Button(1251,353,117,43,"Maximum",()=>App.Amount=limit,  // ↳ Bietet „Maximum“ als Aktion an, falls limit>1
            blocked:(App.Amount<limit)?null:"Die maximal verfügbare Menge ist bereits ausgewählt.",dark:true,size:16);  // ↳ Übergibt (App.Amount<limit)?null:"Die maximal…
        var current=(V,stall?.Id??0,chosen,grade);  // ↳ Initialisiert current mit (V,stall?.Id??0,chosen,grade)
        if(askFor!=current){askFor=current;asking="";}  // ↳ Führt den Zweig aus, wenn askFor!=current
        decimal unit=0;  // ↳ Initialisiert unit mit 0
        bool custom=stall!=null&&asking.Trim()!="";  // ↳ Initialisiert custom mit stall!=null&&asking.Trim()!=""
        bool valid=!custom||Euro.TryUnit(asking,out unit);  // ↳ Initialisiert valid mit !custom||Euro.TryUnit(asking,out unit)
        QuoteMarket(stall,valid,unit);  // ↳ Ruft QuoteMarket auf
        if((V.ContractFor(chosen)??V.Deal) is {} contract)ShopDeal(contract,marketQuote??localQuote);  // ↳ Nutzt die freigabefähige Ladung auch bei einem reinen Hofstandsangebot.
        var bid=standBids.FirstOrDefault();  // ↳ Initialisiert bid mit den ersten Treffer oder den Standardwert aus standBids
        // Zwei Verkaufswege, eine Haupthandlung: das höhere Angebot führt, bei Gleichstand der Dorfmarkt.
        bool marketLeads=localQuote==null||marketQuote!=null&&marketQuote.Price>=localQuote.Price;  // ↳ Initialisiert marketLeads mit localQuote==null||marketQuote!…
        void Row(Site? b,int y){  // ↳ Definiert die lokale Funktion Row
            bool village=b==V.Market;  // ↳ Initialisiert village mit b==V.Market
            string name=village?"Dorfmarkt":stalls.Count>1?"Hofstand "+(stalls.IndexOf(b!)+1):"Hofstand";  // ↳ Initialisiert name mit je nach village entweder "Dorfmarkt" oder stalls.Count>1?"H…
            T(name,954,y+15,165,21,Milk,false,true);  // ↳ Ruft T auf
            if(!village&&b!=null){  // ↳ Führt den Zweig aus, wenn !village&&b!=null
                // Die Gebote der Haushalte gehören zum eigenen Stand: Der Verweis steht in seiner Zeile
                // direkt hinter dem Namen, der Wechsel zwischen mehreren Ständen als Pfeil davor.
                float after=954+Math.Min(165,display.GetStringSize(name,fontSize:Math.Min(24,(int)Math.Round(21*StylePrefs.Text*.01f))).X)+8;  // ↳ Initialisiert after mit 954+Math.Min(165,display.GetStringSize…
                if(stalls.Count>1){  // ↳ Führt den Zweig aus, wenn stalls.Count>1
                    Button(after,y,34,30,"›",()=>App.OfferId=stalls[(stalls.IndexOf(b)+1)%stalls.Count].Id,false,true,true,15,control:"Wechsel",advice:"Zum nächsten eigenen Hofstand wechseln.");  // ↳ Bietet „›“ als Aktion an
                    after+=40;  // ↳ Ergänzt after um 40
                }  // ↳ Ende von Bedingung stalls.Count>1
                LinkButton(after,y,142,30,"Kundengebote",()=>compareAt=b.Id,size:16,advice:"Vergleicht die Gebote der Haushalte für diesen Stand.");  // ↳ Ruft LinkButton auf
            }  // ↳ Ende von Bedingung !village&&b!=null
            var offer=village?marketQuote:localQuote;  // ↳ Initialisiert offer mit je nach village entweder marketQuote oder localQuote
            if(offer!=null){  // ↳ Führt den Zweig aus, wenn offer!=null
                if(village)LinkButton(1082,y,119,30,"Details",()=>ExplainMarket(offer),size:16,control:"Marktpreis erklären",advice:"Zeigt die Preisänderungen für jedes Stück dieser Fahrt.");  // ↳ Erklärt nur ein tatsächlich vorliegendes Angebot.
                T($"{Euro.Show(offer.Price)}",1204,y+14,161,23,Ochre,false,true,true);  // ↳ Ruft T auf
                T($"{S.People[offer.Buyer].Name}   ·   {Measures.Show(Decimals.From(offer.Metres),Unit.Metre)}   ·   ca. {Math.Ceiling(offer.Minutes)} Min.",954,y+48,410,17,Sub);  // ↳ Ruft T auf
                var shownImpact=SaleImpact(offer,false);  // ↳ Behält die im Fenster gezeigte Wirkung für genau diese Freigabe.
                Button(953,y+68,415,42,village?"Zum Markt bringen":"Vor Ort verkaufen",()=>{  // ↳ Ruft Button auf
                    if(shownImpact!=SaleImpact(offer,true)){RetrySaleNotice();return;}  // ↳ Ein anderer Lagerverlust muss vor dem Versand sichtbar sein.
                    AcceptSale(offer);  // ↳ Bei anderer Ware den Hofstand erneut prüfen lassen.
                },village==marketLeads,true,true);  // ↳ Ende von anonyme Funktion
            }else if(village&&App.Amount>1&&SmallerMarketQuote() is {} part){  // ↳ Eine kleinere Marktabnahme nur für frei verfügbare Ware anbieten.
                T(BudgetRest(part.Units,available-part.Units),954,y+48,410,17,Sub);  // ↳ Zeigt den freien Rest nach einem möglichen Verkauf, „1 bleibt frei“ in der Einzahl.
                Button(953,y+68,415,42,$"{part.Units} Stück für {Euro.Show(part.Price)} auswählen",()=>App.Amount=part.Units,  // ↳ Ändert nur die Auswahl und lässt beide Verkaufswege neu berechnen.
                    dark:true,control:"Teilmenge wählen",advice:"Kein Haushalt kann die ganze Menge bezahlen. Prüfe die kleinere Menge vor dem Verkauf.");  // ↳ Erst die anschließende Bestätigung startet den Transport.
            }else{  // ↳ Ende von Bedingung offer!=null
                var seller=App.Staff?V.Helper:V.Player;  // ↳ Initialisiert seller mit je nach App.Staff entweder V.Helper oder V.Player
                string reason=!village&&custom&&!valid?"Bitte einen Preis wie 3,50 eingeben.":  // ↳ Initialisiert reason mit je nach !village&&custom&&!valid entweder "Bitte einen… oder !village&&custom&…
                    !village&&custom&&bid is { Accepts:false }?bid.Reason+"   ·   Preis oder Menge anpassen.":b==null?"Zuerst einen eigenen Stand bauen.":V.Selling?"Ein Verkauf läuft.":V.IngredientHeld(chosen,grade)?"Für die Einkochküche reserviert.":seller.Jobs.Count!=0||seller.Next!=null?"Erst laufende Aufträge abschließen.":"Menge reduzieren oder Wege prüfen.";  // ↳ Verknüpft die Teilausdrücke mit &&
                T(reason,954,y+51,401,17,Sub);  // ↳ Ruft T auf
            }  // ↳ Ende von Alternativzweig
        }  // ↳ Ende von Row
        Row(V.Market,421);Row(stall,555);  // ↳ Ruft Row auf
        if(stall!=null){  // ↳ Führt den Zweig aus, wenn stall!=null
            T("€/Stück am Hof",954,707,142,17,Milk);  // ↳ Zeichnet den Text „€/Stück am Hof“
            SearchField("stand-price",1098,687,146,asking,t=>asking=t,"Automatisch");  // ↳ Ruft SearchField auf
            Button(1251,687,116,39,"Auto",()=>asking="",  // ↳ Bietet „Auto“ als Aktion an
                blocked:(custom)?null:"Der automatische Preis ist bereits aktiv.",dark:true,size:16);  // ↳ Übergibt (custom)?null:"Der automatische Preis ist…
            if(custom&&StandLoss>0)T($"Verlust vor Verkaufslohn   ·   {Euro.Show(StandLoss)}",954,745,413,17,Ochre,false,true);  // ↳ Warnt auch auf der direkten Handelskarte vor dem Verkauf unter den gebuchten Herstellkosten.
            else T(!custom?"Auto   ·   Regionalabnahme mit 10 % Aufschlag":bid==null?"Persönliches Angebot an einen Haushalt":$"{S.People[bid.Person].Name}   ·   {bid.Units} Bedarf   ·   {bid.Fresh} % Frische   ·   {Euro.Show(bid.Limit)}/St.",954,745,413,16,Sub);  // ↳ Ruft T auf
        }else{  // ↳ Ende von Bedingung stall!=null
            T(App.Staff?"Miras Zeit umfasst auch den Weg vom Dorf zum Haus.":"Zeiten bis zur Zahlung inkl. Abholung am Haus.",954,715,409,16,Sub);  // ↳ Ruft T auf
            T("Zuerst gehen freie Stücke mit kürzester Frist.",954,740,409,16,Sub);  // ↳ Die Reihenfolge folgt der Haltbarkeit, bei Gleichstand der Chargennummer.
        }  // ↳ Ende von Alternativzweig
    }  // ↳ Ende von Shop
    void Day()=>RestWindow();  // ↳ Day liefert RestWindow()
    void Ledger(){  // ↳ Definiert die Aktion Ledger
        if(reviewTab==EnterpriseTab){EnterpriseWindow();return;}  // ↳ Führt den Zweig aus, wenn reviewTab==EnterpriseTab
        if(reviewTab==ChronicleTab){ChronicleWindow();return;}  // ↳ Führt den Zweig aus, wenn reviewTab==ChronicleTab
        if(reviewTab==4){StudyWindow();return;}  // ↳ Führt den Zweig aus, wenn reviewTab==4
        if(reviewTab==ChainTab){ChainWindow();return;}  // ↳ Führt den Zweig aus, wenn reviewTab==ChainTab
        if(reviewTab==OverviewTab){OverviewWindow();return;}  // ↳ Führt den Zweig aus, wenn reviewTab==OverviewTab
        if(reviewTab==RulesTab){RulesWindow();return;}  // ↳ Führt den Zweig aus, wenn reviewTab==RulesTab
        if(reviewTab==HarvestCalendarTab){HarvestCalendarWindow();return;}  // ↳ Öffnet die eigene Hofbuchseite für anstehende Ernten.
        if(reviewTab==CausesTab){CausesWindow();return;}  // ↳ Führt den Zweig aus, wenn reviewTab==CausesTab
        if(reviewTab==3){FinanceWindow();return;}  // ↳ Führt den Zweig aus, wenn reviewTab==3
        if(reviewTab!=0){FarmReviewWindow();return;}  // ↳ Führt den Zweig aus, wenn reviewTab!=0
        Modal(300,104,1000,672,$"Jahr {F.Year}   /   {S.Village}","Hofbuch");  // ↳ Ruft Modal auf
        // Die Seiten des Hofbuchs stehen links als ruhige Liste in drei Gruppen. Das Hofbuch selbst hat
        // keine Haupthandlung. Eine Seite, die etwas Neues zeigt, bittet um Aufmerksamkeit.
        float y=232;  // ↳ Initialisiert y mit 232
        void Group(string title){T(title,334,y,222,14,Green);y+=18;}  // ↳ Definiert die lokale Funktion Group
        void Page(string icon,string title,string id,Action open,bool due=false,string? advice=null){  // ↳ Definiert die lokale Funktion Page
            if(due)Attend(id);  // ↳ Ruft Attend mit id auf, falls due
            var tint=Face(FaceRole.Navigation,new(326,y,236,40),id,open,false,true,advice);  // ↳ Initialisiert tint mit Face(FaceRole.Navigation,new(326,y,236,40)…
            Sign(icon,350,y+20,21,tint);  // ↳ Ruft Sign auf
            T(title,374,y+20,180,17,tint,false,true);  // ↳ Ruft T auf
            y+=42;  // ↳ Ergänzt y um 42
        }  // ↳ Ende von Page
        Group("LAGE");  // ↳ Ruft Group mit "LAGE" auf
        Page("home","Übersicht","Betriebsübersicht",()=>OpenOverview(),  // ↳ Ruft Page auf
            advice:"Kasse, Wasser, Pflanzen, Personal, Aufträge, Lieferungen, Lager, Ernte und Wetter mit Weg zur Ursache.");  // ↳ Übergibt "Kasse, Wasser, Pflanzen, Personal,…
        Page("moon","Heute Nacht","Heute Nacht",()=>reviewTab=2);  // ↳ Ruft Page auf
        Page("rain","Wirkungskette","Wirkungskette",()=>OpenChain(),V.DryStage>0||V.WetStage>0||V.ChainHeadline()!="",  // ↳ Ruft Page auf
            "Zeigt, wie Trockenheit, Dauerregen und Spätfrost auf Wasser, Ernte, Markt und Kundschaft wirken.");  // ↳ Übergibt "Zeigt, wie Trockenheit, Dauerregen und…
        y+=16;Group("GELD");  // ↳ Ergänzt y um 16
        Page("cash","Hofkasse","Hofkasse",()=>OpenFinance(),V.Bank.Loan!=null);  // ↳ Ruft Page auf
        Page("jobs","Betrieb","Betrieb",()=>OpenEnterprise(),  // ↳ Ruft Page auf
            advice:"Deckungsbeitrag je Produkt, Ergebnis, Bilanz, Anlagen und Prognose aus deinen Buchungen.");  // ↳ Übergibt "Deckungsbeitrag je Produkt, Ergebnis,…
        Page("clock","Zeitvergleich","Zeitvergleich",()=>reviewTab=1);  // ↳ Ruft Page auf
        y+=16;Group("HOF UND DORF");  // ↳ Ergänzt y um 16
        Page("compare","Beetvergleich","Beetvergleich",()=>OpenStudies(),V.Diary.Trials?.Runs.Any(t=>t.Running)==true);  // ↳ Ruft Page auf
        Page("shop",F.World.Open==null?"Dorfhandel":"Dorfhandel   ·   Anfrage","Dorfhandel",()=>App.Open("village"),F.World.Open!=null);  // ↳ Ruft Page auf
        Page("book","Hofchronik","Hofchronik",()=>OpenChronicle());  // ↳ Ruft Page auf
        Page("post","Der Talbote","Der Talbote",()=>App.Open("paper"));  // ↳ Ruft Page auf
        DrawLine(new(578,226),new(578,750),Line,1.5f);  // ↳ Ruft DrawLine auf
        // Rechts die letzten Tage, was seit Beginn geschah und die letzten Ereignisse.
        int days=Math.Min(6,F.Reports.Count+1);  // ↳ Initialisiert days mit den kleineren Wert aus (6,F.Reports.Count+1)
        decimal limit=Math.Max(1,Enumerable.Range(0,days).Max(i=>{  // ↳ Initialisiert limit mit den größeren Wert aus (1,Enumerable.Range(0,days).Max(i=>{ var…
            var day=i==0?F.Log:F.Reports[^i].Log;  // ↳ Initialisiert day mit je nach i==0 entweder F.Log oder F.Reports[^i].Log
            return Math.Abs(day.Gain-day.Cost);  // ↳ Liefert Math.Abs(day.Gain-day.Cost)
        }));  // ↳ Ende von anonyme Funktion
        string[] labels=["Tag","Einnahmen","Ausgaben","Ergebnis","Kasse"];  // ↳ Initialisiert labels mit ["Tag","Einnahmen","Ausgaben","Ergebnis"…
        static float Column(int k)=>k==0?604:700+(k-1)*142;  // ↳ Definiert die lokale Funktion Column
        for(int k=0;k<5;k++)T(labels[k],Column(k),240,k==0?92:130,17,Fade,k>0);  // ↳ Wiederholt den Schritt, solange k<5
        for(int i=0;i<days;i++){  // ↳ Wiederholt den Schritt, solange i<days
            int y0=278+i*38;var log=i==0?F.Log:F.Reports[^i].Log;  // ↳ Initialisiert y0 mit 278+i*38
            float span=58f*(float)((log.Gain-log.Cost)/limit);  // ↳ Initialisiert span mit 58f*(float)((log.Gain-log.Cost)/limit)
            if(span!=0)Box(1049+Math.Min(0,span),y0+13,Math.Abs(span),5,span>0?Green:Rust,2);  // ↳ Ruft Box auf, falls span!=0
            DrawLine(new(1049,y0+10),new(1049,y0+20),Fade,1.5f);  // ↳ Ruft DrawLine auf
            string[] values=[i==0?"Heute":(F.Day-i).ToString(),Euro.Show(log.Gain),Euro.Show(log.Cost),Cash(log.Gain-log.Cost),Euro.Show(i==0?F.Money:F.Reports[^i].Money)];  // ↳ Initialisiert values mit [i==0?"Heute":(F.Day-i).ToString(),Euro…
            for(int k=0;k<5;k++)T(values[k],Column(k),y0,k==0?92:130,19,i==0?Green:Ink,k>0);  // ↳ Wiederholt den Schritt, solange k<5
        }  // ↳ Ende von Zählschleife
        if(V.Bank.Drawn>0)T($"Heute   ·   Kredit {Euro.Show(F.Log.Borrowed)}   ·   Tilgung {Euro.Show(F.Log.Repaid)}   ·   nur Zinsen zählen im Ergebnis",604,496,652,16,Green);  // ↳ Ruft T auf, falls V.Bank.Drawn>0
        T(SinceStart(),604,524,652,17,Green);  // ↳ Summen seit Beginn mit Tausenderpunkt, etwa „10.777 m zu Fuß“.
        DrawLine(new(604,552),new(1256,552),Line,1.5f);  // ↳ Ruft DrawLine auf
        T("Letzte Ereignisse",604,582,300,16,Green);  // ↳ Zeichnet den Text „Letzte Ereignisse“
        if(S.Journal.Count==0)T("Hier erscheinen deine ersten Ernten, Käufe und Verkäufe.",604,612,652,17,Fade);  // ↳ Zeichnet den Text „Hier erscheinen deine ersten Ernten, Käufe und Verkäufe.“, falls S.Journal.Count==0
        int n=0;foreach(string text in S.Journal.Take(6))Gist(text,604,610+25*n++,652,16,Fade);  // ↳ Je Ereignis eine Zeile, lange Einträge enden am Satzende, der volle Text steht am Zeiger (BP-105.05).
    }  // ↳ Ende von Ledger
    ClosingStatement? finalReport;  // ↳ Beim Öffnen einmal aus dem eingefrorenen Hof berechnen.
    int closingTab,closingPage;  // ↳ Bilanz und Chronik haben getrennte Bedienwege.
    internal bool CloseStatement(){  // ↳ Escape und ein Wechsel des Spielstands schließen nur die Abschlussseite.
        if(finalReport==null)return false;  // ↳ Bei den normalen Speicherplätzen ändert sich nichts.
        finalReport=null;closingTab=closingPage=0;return true;  // ↳ Keine Daten der früheren Leitung im neuen Hof anzeigen.
    }
    void ShowStatement(ClosingStatement book){  // ↳ Diese Seite besitzt keinen schreibenden Fachbefehl.
        TabButton(504,232,286,42,"Schlussbilanz",()=>closingTab=0,closingTab==0,size:18);  // ↳ Der letzte gebuchte Abend und die Restschuld.
        TabButton(802,232,286,42,"Hofchronik",()=>closingTab=1,closingTab==1,size:18);  // ↳ Alle bis zum Aufgabeabend belegten Ereignisse.
        if(closingTab==0){  // ↳ Kurze Zeilen halten auch lange Geldbeträge vollständig sichtbar.
            void Entry(int y,string label,decimal? value){  // ↳ Fehlende Werte nie mit einer erfundenen Null ausweisen.
                T(label,512,y,286,17,Ink);  // ↳ Die Bedeutung steht direkt neben dem Betrag.
                T(value is decimal amount?Euro.Show(amount):"kein Tagesbeleg",800,y,284,17,Ink,false,false,true);  // ↳ Einheit und Vorzeichen bleiben Teil des Wertes.
            }
            var b=book.Balance;  // ↳ Bilanz mit denselben Buchwerten wie in der Hofkasse.
            T($"Tag {book.Day} · seit Tag {book.Since} in Sanierung",512,311,564,20,Rust,false,true);  // ↳ Kein Datum aus dem unbespielten Folgetag übernehmen.
            Entry(347,"Einnahmen des Tages",book.Revenue);  // ↳ Originalbeleg statt einer nachgerechneten Vorschau.
            Entry(378,"Ausgaben des Tages",book.Expense);  // ↳ Gebuchte Ausgaben sind kein pauschaler Verlust.
            Entry(409,"Kasse am Abend",book.Cash);  // ↳ Abschluss der letzten tatsächlich gespielten Periode.
            Entry(451,"Vorräte und Kulturen",b.Supplies+b.Growing+b.Goods);  // ↳ Einsatzmittel, laufende Kulturen und fertige Ware.
            Entry(482,"Anlagen zum Buchwert",b.Assets);  // ↳ Nach Wertminderung, ohne angenommene Verkäufe.
            Entry(513,"Vermögen mit Kasse",b.Total);  // ↳ Grundlage des Eigenkapitals.
            Entry(544,"Offene Kreditsumme",b.Debt);  // ↳ Der Kreditbetrag enthält keine künftigen Zinsen.
            Entry(575,"Eigenkapital",b.Equity);  // ↳ Die Bilanz enthält den Kredit genau einmal.
            Entry(617,"Zinsen zusätzlich offen",book.Interest);  // ↳ Gestundete Zinsen von den bilanzierten Schulden unterscheiden.
            Entry(648,"Zu zahlen insgesamt",b.Debt+book.Interest);  // ↳ Dieselbe Summe wie in der letzten Warnung.
        }else if(book.History.Count>0){  // ↳ Ohne geprüfte Ereignisse keine Einträge vortäuschen.
            PageBar("Ereignisse",506,299,578,book.History.Count,closingPage,1,p=>closingPage=p);  // ↳ Im letzten Jahr beginnen und bis zur Gründung zurückblättern.
            var line=book.History[closingPage];  // ↳ Ein Ereignis hat Platz für seinen Zusammenhang.
            T($"Tag {line.Day} · Jahr {line.Year} · {line.Kind}",514,380,560,17,Green);  // ↳ Zeitpunkt des tatsächlichen Ereignisses.
            Hint(line.Title,514,412,560,Ink,20,26);  // ↳ Titel unabhängig vom Beschreibungstext umbrechen.
            Hint(line.Text,514,490,560,Fade,17,23);  // ↳ Keine neu erfundene Erklärung für das Hofende.
        }else Hint("Für diesen Hof liegen keine Chronikeinträge vor.",514,373,556,Fade,18,24);  // ↳ Alte Spielstände ohne Chronik.
        Button(508,681,580,46,"Zu den Speicherplätzen",()=>CloseStatement(),size:18);  // ↳ Laden oder einen neuen Hof anlegen, keine weitere Simulation.
    }
    SeedInput seedPreview;  // ↳ Unveränderten Text bei der Anzeige nicht pro Bild neu berechnen
    internal string WorldSeedPreview=>seedPreview.Preview;  // ↳ Dieselbe Zahlenzeile für Vorschau und Bedienprobe
    internal string FarmWeatherText=>App.MustChoose?"":S.SeedWeather?"Wetter nach Welt-Seed":"Wetter nach Spielverlauf";  // ↳ Ohne aktiven Hof keine Regel der vorläufigen Welt ausgeben.
    Attire? closetDraft,priorDress;  // ↳ Aktuelle Anprobe und Ausgangswahl getrennt halten
    Agent? fittingOwner;  // ↳ Anprobe beim Wechsel der Person verwerfen
    ModelPreview? fittingView;  // ↳ Eine von der Welt unabhängige Drehansicht verwenden
    bool fittingRain;  // ↳ Regen nur in der Vorschau zuschalten
    float fittingTurn;  // ↳ Den Blickwinkel beim Wechsel der Farbe erhalten
    internal bool CloseCloset(){  // ↳ Temporäre Figur und Licht gemeinsam abbauen
        if(closetDraft==null)return false;  // ↳ Außerhalb der Anprobe bleibt Escape unverändert
        fittingView?.Close();fittingView=null;  // ↳ Den zusätzlichen Bildspeicher wieder freigeben
        closetDraft=priorDress=null;fittingOwner=null;  // ↳ Keine Bezüge auf den vorigen Spielstand behalten
        return true;  // ↳ Zurück zur Speicherplatzauswahl
    }  // ↳ Keine Änderung an der gespeicherten Kombination
    void BeginCloset(){  // ↳ Die aktive Garnitur als Ausgangspunkt zeigen
        fittingOwner=V.Player;priorDress=V.Player.Clothes;  // ↳ Auch unveränderte ältere Spielstände akzeptieren
        fittingTurn=0;fittingRain=F.Weather is "rain" or "snow";  // ↳ Mit den aktuellen Außenbedingungen beginnen
        TryClothes(priorDress??Attire.First(S.Male));  // ↳ Den Entwurf erst beim Anziehen speichern
    }  // ↳ Freiwillige Wahl ohne Besuchspflicht
    void TryClothes(Attire outfit){  // ↳ Nur auf eine Eingabe hin neu zuschneiden
        fittingView?.Close();closetDraft=outfit;  // ↳ Auch beim Fachwechsel beide Kombinationen bewahren
        var doll=new Person();doll.Dress(S.Male,0,outfit);  // ↳ Die echte Garderobe und Körpergeometrie übernehmen
        doll.FitSample(fittingRain,V.Player.MarksFor(outfit.Visiting));  // ↳ Flecken dem richtigen Fach entnehmen
        fittingView=new ModelPreview(this,doll);fittingView.Turn(fittingTurn,.92f);  // ↳ Nur das angeforderte Bild rendern
    }  // ↳ Das Modell auf dem Hof bleibt bis zur Bestätigung unverändert
    void ClosetPanel(Attire choice){  // ↳ Die aktuell ausgewählte Garnitur wird angezogen
        Modal(205,58,1190,782,"Hof   /   Figur","Garderobe");  // ↳ Vorschau und Wahl auf einer Seite halten
        bool visit=choice.Visiting;var set=choice.Active;  // ↳ Das ausgewählte Fach bestimmt den Schnitt
        string Marks(bool other)=>V.Player.MarksFor(other)==0?"sauber":"mit Erde";  // ↳ Den Zustand beider Garnituren kenntlich machen
        ChoiceButton(246,176,300,47,"Arbeit · "+Marks(false),()=>TryClothes(choice with{Visiting=false}),!visit,control:"Arbeitskleidung");  // ↳ Arbeitslatz und eigene Flecken zeigen
        ChoiceButton(558,176,300,47,"Freizeit · "+Marks(true),()=>TryClothes(choice with{Visiting=true}),visit,control:"Freizeitkleidung");  // ↳ Ein Besuch erlaubt beide Schnitte
        void Change(Garb item)=>TryClothes(visit?choice with{Leisure=item}:choice with{Work=item});  // ↳ Das andere Fach unverändert lassen
        void Row(int y,string label,int current,string[] options,Action<int> use){  // ↳ Direkte Wahl mit beschrifteten Tasten
            T(label,247,y+29,139,18,Ink);  // ↳ Alle Farben auch ohne Farberkennung unterscheiden
            float w=480f/options.Length;  // ↳ Die verfügbare Breite gleichmäßig verteilen
            for(int i=0;i<options.Length;i++){  // ↳ Die Reihenfolge folgt den geprüften Modellvarianten
                int k=i;  // ↳ Jeden Knopf fest an seinen Wert binden
                ChoiceButton(385+i*w,y,w-6,43,options[i],()=>use(k),current==i,size:16,control:label+" "+options[i]);  // ↳ Wahl durch Text und Markierung erkennbar machen
            }  // ↳ Sämtliche Varianten ohne Blättern erreichen
        }  // ↳ Gemeinsame Bedienung für Figur und Kleidung
        Row(240,"Hemd",set.Shirt,["Rot","Blau","Grün","Ocker","Lila","Wein"],i=>Change(set with{Shirt=i}));  // ↳ Farbe des Hemds unter der Jacke
        Row(295,"Hose",set.Pants,["Jeans","Erde","Moos"],i=>Change(set with{Pants=i}));  // ↳ Farbe der Hose mit passenden Nähten
        Row(350,"Regenjacke",set.Oilskin,["Gelb","Grün","Blau","Kupfer"],i=>Change(set with{Oilskin=i}));  // ↳ Ölzeug bei Regen und Schnee
        Row(405,"Kopf",set.Hat,["Kappe","Ohne","Mütze"],i=>Change(set with{Hat=i}));  // ↳ Das Haar ohne Kopfbedeckung prüfen
        T("Für beide Garnituren",247,487,610,21,Green,false,true);  // ↳ Gemeinsame Körpermerkmale klar abgrenzen
        Row(504,"Schultern",choice.Frame,["Schmal","Breit"],i=>TryClothes(choice with{Frame=i}));  // ↳ Das Gesicht unverändert lassen
        Row(559,"Hautton",choice.Skin,["Pfirsich","Honig","Bronze","Kastanie"],i=>TryClothes(choice with{Skin=i}));  // ↳ Den Teint unabhängig vom Stoff wählen
        Row(614,"Frisur",choice.Style,["Kurz","Zopf","Locken"],i=>TryClothes(choice with{Style=i}));  // ↳ Die Frisur für beide Schnitte festlegen
        Row(669,"Haarfarbe",choice.Hair,["Braun","Schwarz","Gold","Silber"],i=>TryClothes(choice with{Hair=i}));  // ↳ Auch die Brauen einfärben
        Box(888,176,470,335,new("e2eae3"),13);  // ↳ Heller ruhiger Grund hinter dem Modell
        DrawTextureRect(fittingView!.Picture,new(888,176,470,335),false);  // ↳ Richtige Proportionen des Vorschaubildes erhalten
        void Turn(float step){fittingTurn+=step;fittingView.Turn(step);}  // ↳ Kleidung auch von hinten betrachten
        Button(888,524,94,44,"‹",()=>Turn(-.6f),control:"Anprobe links");  // ↳ Den Blick nach links drehen
        ChoiceButton(994,524,256,44,"Regen zeigen",()=>{fittingRain=!fittingRain;TryClothes(choice);},fittingRain);  // ↳ Die Jacke auch bei Sonne prüfen
        Button(1262,524,96,44,"›",()=>Turn(.6f),control:"Anprobe rechts");  // ↳ Den Blick nach rechts drehen
        Hint("Bei Regen und Schnee trägst du draußen die gewählte Jacke. Am Morgen sind beide Garnituren sauber. Du kannst in beiden arbeiten und zu Besuch gehen.",892,600,455,Ink,18,25);  // ↳ Wetter und Dauer der Spuren erklären
        CancelButton(246,748,242,50,"Verwerfen",()=>CloseCloset());  // ↳ Die Figur auf dem Hof nicht ändern
        T("Beide Garnituren merken · kostenlos",504,780,460,17,Fade,true);  // ↳ Kosten und Umfang verdeutlichen
        ConfirmButton(978,748,380,50,visit?"Freizeitkleidung anziehen":"Arbeitskleidung anziehen",()=>{  // ↳ Die aktiv gewählte Garnitur übernehmen
            if(fittingOwner==null||closetDraft!=choice||!App.Act(V.Wear(fittingOwner,priorDress,choice)))return;  // ↳ Nur den angezeigten Entwurf übernehmen
            App.World.Redress(V);App.World.Display(V,0,false);App.Open("");  // ↳ Die laufende Tätigkeit mit neuer Kleidung fortsetzen
        },primary:true,control:"Anziehen");  // ↳ Zurück zum Hof
    }  // ↳ Die übrigen Hofdaten bleiben unverändert
    void Profiles(){  // ↳ Definiert die Aktion Profiles
        if(closetDraft!=null){ClosetPanel(closetDraft);return;}  // ↳ Die offene Anprobe belegt eine eigene Seite
        App.Field.Position=CentreOffset+new Vector2(628,350);  // ↳ Setzt App.Field.Position auf CentreOffset+new Vector2(628,350)
        App.Seed.Position=CentreOffset+new Vector2(628,451);  // ↳ Setzt App.Seed.Position auf CentreOffset+new Vector2(628,451)
        Modal(468,122,664,636,"Bloom & Prosper   /   Speicherplätze",App.Field.Visible?(App.Creating?"Neues Spiel":"Figur anpassen"):V.FarmClosed?"Der Hof ist aufgegeben":"Deine Spielstände",!App.MustChoose&&!V.FarmClosed);  // ↳ Ruft Modal auf
        if(App.Field.Visible){  // ↳ Führt den Zweig aus, wenn App.Field.Visible
            ChoiceButton(628,257,165,46,"Bäuerin",()=>App.Male=false,!App.Male);  // ↳ Ruft ChoiceButton auf
            ChoiceButton(806,257,165,46,"Bauer",()=>App.Male=true,App.Male);  // ↳ Ruft ChoiceButton auf
            T("Name",628,330,341,17,Fade);  // ↳ Zeichnet den Text „Name“
            if(App.Creating){  // ↳ Führt den Zweig aus, wenn App.Creating
                T("Welt-Seed · Zahl oder Text",628,431,341,17,Fade);  // ↳ Beide Eingabearten am Feld erklären
                if(seedPreview.Text!=App.Seed.Text)seedPreview=SeedInput.Read(App.Seed.Text);  // ↳ Änderungen einschließlich Zufallswahl sofort übernehmen
                T(WorldSeedPreview,516,520,562,17,seedPreview.Error==null?Green:Rust,true);  // ↳ Die Zahl zum Nachspielen oder den Sperrgrund vor dem Anlegen zeigen
                Button(508,535,208,40,"Neu würfeln",()=>App.Seed.Text=Main.RandomSeed().ToString(System.Globalization.CultureInfo.InvariantCulture));  // ↳ Nur die Weltzahl ändern und die Wetterwahl beibehalten.
                Toggle("seed.weather",728,537,356,"Wetter nach Welt-Seed",App.SeedWeather,value=>App.SeedWeather=value,  // ↳ Die Wetterfolge lässt sich nur bei der Gründung wählen.
                    "Ein hält das Tageswetter bei gleichem Welt-Seed und Kalender vergleichbar. Aus lässt auch die Hofarbeit die Wetterfolge beeinflussen.");  // ↳ Die tatsächliche Bodenfeuchte hängt weiterhin von der Pflege ab.
            }  // ↳ Ende von Bedingung App.Creating
            Hint(App.Creating?"Du startest mit 32,00 €, Brunnen, Handwerkzeug, vier Radieschen- und zwei Möhrensamen.":"Der Name und das Erscheinungsbild ändern sich auch im aktuellen Spiel.",516,593,562,Fade,18,25);  // ↳ Ruft Hint auf
            CancelButton(508,667,243,52,"Zurück",()=>App.Open("profiles"));  // ↳ Ruft CancelButton auf
            ConfirmButton(771,667,321,52,App.Creating?"Spiel starten":"Übernehmen",App.ConfirmPerson,blocked:App.Creating?seedPreview.Error:null,primary:true);  // ↳ Beim Anpassen einer bestehenden Figur bleibt das ausgeblendete Feld wirkungslos
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung App.Field.Visible
        if(App.GardenPreview){  // ↳ Führt den Zweig aus, wenn App.GardenPreview
            var choice=App.GardenTrial;  // ↳ Die bisherige Landhauswelt bleibt beim regulären Einstieg vorausgewählt.
            T("Schaugarten auswählen",508,261,580,25,Ink,false,true);  // ↳ Erst die Wahl eines freien Platzes startet eine Welt.
            ChoiceButton(509,293,184,45,"Landhaus",()=>App.GardenTrial=null,choice==null,size:16,control:"Garten Landhaus");  // ↳ Öffnet die bisherige Beschreibung ohne eine Welt zu laden.
            ChoiceButton(704,293,184,45,"Erbsen · Sorte",()=>App.GardenTrial=TrialQuestion.Variety,choice==TrialQuestion.Variety,size:16,control:"Garten Sorte");  // ↳ Bietet eine eigene Linie neben Handelssaat an.
            ChoiceButton(899,293,184,45,"Erbsen · Wasser",()=>App.GardenTrial=TrialQuestion.Irrigation,choice==TrialQuestion.Irrigation,size:16,control:"Garten Wasser");  // ↳ Zeigt die Gegenprobe mit gleicher Saat.
            string description=choice switch{  // ↳ Nennt die tatsächliche Ausgangslage vor dem Wechsel.
                TrialQuestion.Variety=>"A trägt Handelssaat, B eine eigene Erbsenlinie. Pflege beide gleich. Vergleiche nach der Ernte Reifezeit, Menge, Güte und Gießwasser im Hofbuch.",  // ↳ Der Ertrag steht erst mit der Ernte fest.
                TrialQuestion.Irrigation=>"Beide tragen dieselbe Erbsensaat. A bekam Brunnenwasser, B aufbereitetes Wasser. Vergleiche bei je 10 l die Salzfracht und später die Kosten.",  // ↳ Eine Aufbereitung verspricht keine bessere Güte.
                _=>"Ein Sommermorgen am Landhaus. Von der Terrasse führt der Weg zu Gemüse, Regenstation, Gewächshaus und Obstbäumen. Versorge das Huhn oder pflege die Kulturen.",  // ↳ Behält die bisherige freie Erkundung bei.
            };  // ↳ Ende der drei Vorschauen.
            Hint(description,510,363,570,Ink,18,26);  // ↳ Hält die Erläuterung von den Platzknöpfen getrennt.
            T("Eigener Spielstand · kein Übertrag auf deinen Hof",510,503,573,16,Green);  // ↳ Der ursprüngliche Hof erhält weder Ernte noch Kosten oder Guthaben.
            int free=0;  // ↳ Initialisiert free mit 0
            for(int i=1;i<=3;i++)if(!App.UsedSlots[i]){  // ↳ Wiederholt den Schritt, solange i<=3
                int target=i;  // ↳ Initialisiert target mit i
                Button(509+free++*195,537,186,51,$"Auf Platz {i}",()=>{if(App.GardenTrial==choice)App.StartExample(target);},false,control:"Schaugarten "+i);  // ↳ Die bestätigte Vorschau muss noch zur ausgewählten Variante gehören.
            }  // ↳ Ende von Bedingung !App.UsedSlots[i]
            if(free==0)Hint("Alle Plätze sind belegt. Für den Schaugarten brauchst du einen freien Platz.",510,551,576,Rust,17,23);  // ↳ Ohne freien Platz erscheint keine Startaktion.
            Button(509,653,582,48,"Zurück",()=>App.Open("profiles"),control:"Szenario abbrechen");  // ↳ Bietet „Zurück“ als Aktion an
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung App.GardenPreview
        if(App.BackupPreview is {} old){  // ↳ Führt den Zweig aus, wenn App.BackupPreview is {} old
            T($"Sicherung von Platz {old.Slot}",510,272,577,26,Ink,false,true);  // ↳ Ruft T auf
            Box(506,311,584,120,new("e5ece5"),11);  // ↳ Ruft Box auf
            T($"{old.Name}   ·   {old.Village}",527,340,538,22,Green,false,true);  // ↳ Ruft T auf
            T($"Tag {old.Day}   ·   {old.Minute/60:00}:{old.Minute%60:00} Uhr   ·   {Euro.Show(old.Cash)}",527,375,538,19,Ink);  // ↳ Ruft T auf
            T($"{old.Goods} Stück im Bestand   ·   {Many(old.Jobs,"Arbeitsschritt","Arbeitsschritte")} offen",527,406,538,17,Ink);  // ↳ Bestand und offene Arbeitsschritte in passender Einzahl (BP-105.06).
            Hint("Eine Kopie auf einem freien Platz lässt den aktuellen Hof und die Sicherung unverändert. Mit Laden kannst du dort weiterspielen.",512,466,572,Fade,18,26);  // ↳ Ruft Hint auf
            int count=0;  // ↳ Initialisiert count mit 0
            for(int i=1;i<=3;i++)if(i!=old.Slot&&!App.UsedSlots[i]){  // ↳ Wiederholt den Schritt, solange i<=3
                int target=i;  // ↳ Initialisiert target mit i
                Button(510+count++*294,569,280,52,$"Auf Platz {i} kopieren",()=>App.CopyTo(target),false);  // ↳ Ruft Button auf
            }  // ↳ Ende von Bedingung i!=old.Slot&&!App.UsedSlots[i]
            if(count==0)T("Alle Plätze belegt. Es wird nichts überschrieben.",510,594,572,19,Rust);  // ↳ Zeichnet den Text „Alle Plätze belegt. Es wird nichts überschrieben.“, falls count==0
            Button(510,662,576,48,"Zurück",()=>App.Open("profiles"));  // ↳ Bietet „Zurück“ als Aktion an
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung App.BackupPreview is {} old
        if(App.ReloadPrompt){  // ↳ Führt den Zweig aus, wenn App.ReloadPrompt
            T($"Spielstand {App.Slot} neu laden?",519,309,554,28,Ink,false,true);  // ↳ Ruft T auf
            Hint("Du kehrst zum letzten Speicherstand zurück. Alle Änderungen seit dem Speichern gehen verloren.",519,382,554,Ink,22,32);  // ↳ Ruft Hint auf
            Button(509,610,268,54,"Weiterspielen",()=>App.Open(""),true);  // ↳ Bietet „Weiterspielen“ als Aktion an
            RiskButton(791,610,298,54,"Stand neu laden",()=>App.Load(App.Slot));  // ↳ Ruft RiskButton auf
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung App.ReloadPrompt
        if(App.RemovePrompt){  // ↳ Führt den Zweig aus, wenn App.RemovePrompt
            Hint($"Spielstand {App.PendingSlot} samt Sicherung dauerhaft löschen? Alle Fortschritte dieses Spielstands gehen verloren.",519,328,554,Ink,23,34);  // ↳ Ruft Hint auf
            CancelButton(509,610,268,54,"Abbrechen",()=>App.Open("profiles"));  // ↳ Ruft CancelButton auf
            RiskButton(791,610,298,54,"Dauerhaft löschen",App.DeleteSlot,true);  // ↳ Ruft RiskButton auf
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung App.RemovePrompt
        if(V.FarmClosed&&finalReport is {} report){ShowStatement(report);return;}  // ↳ Der Abschluss bleibt ein Teil der gesperrten Spielstandsauswahl.
        // Bei der Platzwahl führt genau ein Platz: der erste belegte, sonst der erste freie.
        // Im laufenden Spiel ist „Jetzt speichern“ die Haupthandlung.
        int lead=0;  // ↳ Initialisiert lead mit 0
        if(App.MustChoose){  // ↳ Führt den Zweig aus, wenn App.MustChoose
            for(int k=1;k<=3&&lead==0;k++)if(App.UsedSlots[k])lead=k;  // ↳ Wiederholt den Schritt, solange k<=3&&lead==0
            if(lead==0)lead=1;  // ↳ Setzt lead auf 1, falls lead==0
        }  // ↳ Ende von Bedingung App.MustChoose
        for(int k=1;k<=3;k++){  // ↳ Wiederholt den Schritt, solange k<=3
            int i=k,y=245+(i-1)*95;  // ↳ Legt i, y vom Typ int an
            bool exists=App.UsedSlots[i];  // ↳ Initialisiert exists mit App.UsedSlots[i]
            Box(500,y,600,82,i==App.Slot&&!App.MustChoose?Deep:new("e5ece5"),12);  // ↳ Ruft Box auf
            var ink=i==App.Slot&&!App.MustChoose?Milk:Ink;  // ↳ Initialisiert ink mit je nach i==App.Slot&&!App… entweder Milk oder Ink
            T(i==App.Slot&&!App.MustChoose?"Aktives Spiel":$"Speicherplatz {i}",520,y+26,223,21,ink,false,true);  // ↳ Ruft T auf
            T(i==App.Slot&&!App.MustChoose?$"{S.Name}   ·   Tag {F.Day}   ·   {Euro.Show(F.Money)}":App.SlotNames[i],520,y+55,251,16,ink);  // ↳ Ruft T auf
            if(exists){  // ↳ Führt den Zweig aus, wenn exists
                Button(776,y+17,85,48,"Laden",()=>App.RequestLoad(i),i==lead,control:"Laden "+i);  // ↳ Bietet „Laden“ als Aktion an
                Button(869,y+17,110,48,"Sicherung",()=>App.PreviewBackup(i),  // ↳ Bietet „Sicherung“ als Aktion an
                    blocked:(App.Copies[i])?null:"Für diesen Spielstand ist noch keine Sicherung vorhanden.",size:16,control:"Sicherung "+i);  // ↳ Übergibt (App.Copies[i])?null:"Für diesen…
                RiskButton(987,y+17,98,48,"Löschen",()=>App.RequestDeletion(i),blocked:App.DeletionBlock(i),control:"Löschen "+i);  // ↳ Ruft RiskButton auf
            }else if(i==App.Slot&&!App.MustChoose){  // ↳ Die Datei des laufenden Hofs fehlt, etwa nach dem Löschen in einem zweiten Fenster.
                Button(776,y+17,309,48,"Hier weiterspielen",()=>App.CopyTo(i),blocked:V.FarmClosed?"Dieser Hof ist abgeschlossen.":null,size:16,control:"Kopie "+i,  // ↳ Legt den laufenden Hof wieder auf seinem Platz an, ein neuer Hof hätte hier keinen Platz.
                    advice:"Die Datei dieses Platzes fehlt. Speichert deinen laufenden Hof wieder hier.");  // ↳ Erklärt den Weg zurück (BP-006.04).
            }else{  // ↳ Freier Platz.
                bool copy=!App.MustChoose;  // ↳ Kopieren geht nur mit einem geöffneten Hof, in der Platzwahl ohne Hof entfällt es (BP-006.04).
                Button(776,y+17,copy?142:309,48,"Neues Spiel",()=>App.Personal(true,i),i==lead);  // ↳ Bietet „Neues Spiel“ als Aktion an, ohne Kopie über die ganze Breite.
                if(copy)Button(926,y+17,159,48,"Hier weiterspielen",()=>App.CopyTo(i),blocked:V.FarmClosed?"Dieser Hof ist abgeschlossen.":null,size:16,control:"Kopie "+i,  // ↳ Bietet „Hier weiterspielen“ als Aktion an.
                    advice:$"Speichert deinen Hof als Kopie auf Platz {i} und spielt dort weiter. Platz {App.Slot} bleibt beim letzten Speicherstand.");  // ↳ Sagt, was mit beiden Plätzen geschieht.
            }  // ↳ Ende von Alternativzweig
        }  // ↳ Ende von Zählschleife
        if(!App.MustChoose){  // ↳ Die Angaben gelten für den geöffneten Hof, nicht für die anderen Speicherplätze.
            T($"Dein Hof   ·   {AreaText(FarmArea)}     /     Welt-Seed   {S.Seed}",508,548,580,18,Fade);  // ↳ Lässt unter der Weltzahl Platz für die gespeicherte Wetterregel.
            T(FarmWeatherText,508,579,580,17,Fade);  // ↳ Zeigt auch bei älteren Höfen den Einfluss des Spielverlaufs.
        }  // ↳ Ende der Angaben zum aktiven Hof.
        if(V.FarmClosed){  // ↳ Geschlossene Höfe können betrachtet, aber nicht mehr umgestaltet werden.
            Button(505,600,584,50,"Bilanz und Chronik",()=>{closingTab=closingPage=0;finalReport=V.FinalStatement();},primary:true,size:19,advice:"Zeige den Abschluss und die belegten Ereignisse dieses Hofs.");  // ↳ Aus dem eingefrorenen Zustand lesen.
            T("Wähle einen Spielstand oder starte auf einem freien Platz.",507,694,580,16,Fade);  // ↳ Die drei Platzzeilen bleiben bedienbar.
            return;  // ↳ Änderungen der Figur und Kopieren als laufender Hof entfallen.
        }
        Button(505,600,193,50,"Figur anpassen",()=>App.Personal(false,App.Slot),  // ↳ Bietet „Figur anpassen“ als Aktion an
            blocked:(!App.MustChoose)?null:"Wähle zuerst einen Spielstand oder lege einen neuen Hof an.");  // ↳ Übergibt (!App.MustChoose)?null:"Wähle zuerst einen…
        Button(706,600,183,50,"Garderobe",BeginCloset,blocked:App.MustChoose?"Wähle zuerst einen Spielstand oder lege einen neuen Hof an.":null);  // ↳ Beide Garnituren im aktiven Hof erreichen
        Button(897,600,193,50,"Jetzt speichern",()=>App.Save(),  // ↳ Bietet „Jetzt speichern“ als Aktion an
            blocked:(!App.MustChoose)?null:"Wähle zuerst einen Spielstand oder lege einen neuen Hof an.",primary:true);  // ↳ Übergibt (!App.MustChoose)?null:"Wähle zuerst einen…
        Button(505,664,283,48,"Schaugarten testen",()=>App.PreviewGarden(),control:"Schaugarten");  // ↳ Startet immer bei der bisherigen Landhausvorschau.
        T("Freiwillig auf einem freien Platz",804,693,289,17,Fade);  // ↳ Zeichnet den Text „Freiwillig auf einem freien Platz“
    }  // ↳ Ende von Profiles
    void Help(){  // ↳ Definiert die Aktion Help
        if(mindOpen&&App.Panel=="options"){IntelligenceWindow();return;}  // ↳ Führt den Zweig aus, wenn mindOpen&&App.Panel=="options"
        if(soundOpen&&App.Panel=="options"){SoundWindow();return;}  // ↳ Führt den Zweig aus, wenn soundOpen&&App.Panel=="options"
        if(App.Panel=="help"&&waterBook){WaterWindow();return;}  // ↳ Führt den Zweig aus, wenn App.Panel=="help"&&waterBook
        if(App.Panel=="help"&&journey){JourneyWindow();return;}  // ↳ Führt den Zweig aus, wenn App.Panel=="help"&&journey
        if(App.Panel!="help"){GameMenu();return;}  // ↳ Führt den Zweig aus, wenn App.Panel!="help"
        Modal(405,104,790,684,"Bloom & Prosper    /    Dein Hof","Spielhilfe");  // ↳ Ruft Modal auf
        string[] rows=GameHelp();  // ↳ Zeilen der Spielhilfe mit den belegten Tasten.
        for(int i=0;i<rows.Length;i++)T(rows[i],441,242+i*42,719,19,Ink);  // ↳ Wiederholt den Schritt, solange i<rows.Length
        Button(441,711,348,48,"Möglichkeiten am Hof",()=>OpenJourney(),true);  // ↳ Bietet „Möglichkeiten am Hof“ als Aktion an
        Button(799,711,354,48,"Weiterspielen",()=>App.Open(""));  // ↳ Bietet „Weiterspielen“ als Aktion an
    }  // ↳ Ende von Help
    // Zeilen der Spielhilfe. Bisher standen dort WASD, Q / E, H, F und Tab fest. Jetzt kommen alle Tasten aus der Belegung unter F4 (BP-105.07).
    internal string[] GameHelp()=>["Beete wählen, eine Reihe ziehen und „Beete anlegen“ bestätigen.","Unter Saatgut eine Sorte wählen. Über die Beete ziehen.","Gießen holt bei Bedarf Wasser. Um Mitternacht wachsen versorgte Pflanzen.","Ernten wählen. Im Handel eine Charge und den Verkaufsort wählen.",$"Mit {Bound("build")} baust du auf eigenem Land. R dreht. {Bound("land")} öffnet den Landkauf.","Rechtsklick für Aktionen. Doppelklick zentriert die Ansicht.", $"{Bound("up")}{Bound("left")}{Bound("down")}{Bound("right")} verschiebt, Rad zoomt. {Bound("camera")} öffnet Winkel und Touchpad-Hilfe.",$"{Bound("ccw")} / {Bound("cw")} drehen, {Bound("rise")} / {Bound("lower")} neigen. {Bound("home")} zum Hof, {Bound("track")} folgen. Auftrag anklicken für Fokus.",$"{Bound("overview")} zeigt die Region. Leertaste pausiert. 1 / 2 / 3 wählen das Tempo.",$"{Bound("farm")} zeigt den Betrieb. {Bound("ledger")} öffnet das Hofbuch. Strg + F durchsucht den Hof.","F2 Spielstände, F5 Speichern, F6 Fokus, F8 Sperrgründe, F9 Laden, F10 Fotomodus."];  // ↳ Kamera, Hof, Folgen, Region, Bauen, Land, Betrieb und Hofbuch mit ihrer Taste.
    // Spielmenü: eine ruhige Liste mit genau einer Haupthandlung und zwei Gruppen. Was das Spiel an
    // seinem Ort anbietet, steht nur dort: „Hof durchsuchen“ und „Regenstation“ unter „Mehr“, die
    // Lichtautomatik an der Hofleuchte, der Hauptschalter für den Ton unter „Ton und Musik“.
    void GameMenu(){  // ↳ Definiert die Aktion GameMenu
        const float x=572,w=456;  // ↳ Legt x, w vom Typ float an
        Modal(540,94,520,712,"Bloom & Prosper    /    Dein Hof","Spielmenü");  // ↳ Ruft Modal auf
        Button(x,218,w,52,"Weiterspielen    Esc",()=>App.Open(""),true,control:"Weiterspielen");  // ↳ Bietet „Weiterspielen  Esc“ als Aktion an
        float y=298;  // ↳ Initialisiert y mit 298
        void Group(string title){T(title,x+4,y,w-8,14,Green);y+=18;}  // ↳ Definiert die lokale Funktion Group
        // Eine Zeile wie in der Navigation: Zeichen, Name und rechts das Kürzel. Öffnet sie ein
        // eigenes Fenster ohne Kürzel, steht dort der Pfeil der Navigation.
        void Row(string icon,string title,string? key,Action run,string? id=null,string? advice=null){  // ↳ Definiert die lokale Funktion Row
            var tint=Face(FaceRole.Navigation,new(x,y,w,42),id??title,run,false,true,advice);  // ↳ Initialisiert tint mit Face(FaceRole.Navigation,new(x,y,w,42)…
            Sign(icon,x+25,y+21,22,tint);  // ↳ Ruft Sign auf
            T(title,x+52,y+21,w-124,18,tint,false,true);  // ↳ Ruft T auf
            if(key!=null)Keycap(x+w-12,y+21,key,tint);  // ↳ Ruft Keycap auf, falls key!=null
            y+=44;  // ↳ Ergänzt y um 44
        }  // ↳ Ende von Row
        Group("SPIEL");  // ↳ Ruft Group mit "SPIEL" auf
        Row("save","Speichern","F5",()=>App.Save());  // ↳ Ruft Row auf
        Row("people","Spielstände und Spielfigur","F2",()=>App.Open("profiles"),"Spielfigur und Spielstände");  // ↳ Ruft Row auf
        Row("help","Spielhilfe","F1",()=>Explain("basics"));  // ↳ Ruft Row auf
        y+=16;Group("EINSTELLUNGEN");  // ↳ Ergänzt y um 16
        Row("settings","Bedienung und Tastenkürzel",KeyName(App.Shortcut("desk")),()=>App.Open("desk"),"Bedienung");  // ↳ Ruft Row auf
        Row("sun","Grafik und Leistung","",()=>App.Open("graphics"),"Grafik");  // ↳ Ruft Row auf
        Row("sound","Ton und Musik","",()=>soundOpen=true,advice:"Lautstärke für Musik, Umgebung, Arbeit und Hinweise. Dort schaltest du auch den Ton ganz ab.");  // ↳ Ruft Row auf
        Row("leaf","Bloom Intelligence","",OpenMind,advice:"Lokales Modell, Zuständigkeiten und Gesprächsverlauf.");  // ↳ Ruft Row auf
        // Umschalter zeigen ihren Zustand zusätzlich zum Text über Schieber, Fläche und Messingmarke.
        bool wide=DisplayServer.WindowGetMode()==DisplayServer.WindowMode.Fullscreen;  // ↳ Initialisiert wide mit DisplayServer.WindowGetMode()=…
        SwitchButton(x,y+6,w*.5f-5,44,"Vollbild    F11",()=>DisplayServer.WindowSetMode(wide?DisplayServer.WindowMode.Windowed:DisplayServer.WindowMode.Fullscreen),wide,size:17);  // ↳ Ruft SwitchButton auf
        SwitchButton(x+w*.5f+5,y+6,w*.5f-5,44,"Kamera direkt",()=>{App.QuickCamera=!App.QuickCamera;App.Preferences();},App.QuickCamera,size:17,  // ↳ Ruft SwitchButton auf
            advice:App.QuickCamera?"Die Kamera springt direkt zum Ziel. Ausgeschaltet gleitet sie weich nach.":"Die Kamera gleitet weich nach. Eingeschaltet springt sie direkt zum Ziel.");  // ↳ Übergibt App.QuickCamera?"Die Kamera springt direkt…
        y+=68;  // ↳ Ergänzt y um 68
        DrawLine(new(x,y),new(x+w,y),Line,1.5f);  // ↳ Ruft DrawLine auf
        y+=12;  // ↳ Ergänzt y um 12
        Row("exit","Speichern und beenden",null,App.Exit);  // ↳ Ruft Row auf
    }  // ↳ Ende von GameMenu
}  // ↳ Ende von Hud
