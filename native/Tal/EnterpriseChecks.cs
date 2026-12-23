using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Client probe for the Betriebsrechnung (BP-069, BP-071, BP-122). An honest new farm goes from
// the purchase through growing, storage and wage to the sale. After every stage the Betrieb pages
// of the ledger must show what the statements of the core say. Looking never changes the farm.
public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    IEnumerable<int> ShopMarketReturn(byte[] requested){  // ↳ Trennt den Verweis zur offenen Anfrage vom gezielten Blick in den Hausvertrag.
        phase="Rückweg aus dem Dorfhandel";LoadWorld(ValleyStore.Decode(requested));yield return 0;  // ↳ Der bereits ausgeloste Auftrag bleibt mit seiner ursprünglichen Preiszusage erhalten.
        V.F.Money=500;Must(V.Build("stand",new(7,7)).Ok&&V.Build("stand",new(0,5)).Ok,"Zwei wählbare Hofstände");  // ↳ Der zuletzt gewählte Stand ist absichtlich nicht der erste Treffer.
        int stand=V.At(new(0,5))!.Id;Must(V.Hire().Ok&&V.BuyBarrow().Ok,"Mira mit Korb und eigene Schubkarre");  // ↳ Der spätere Wechsel der Lieferperson verringert die Traglast.
        void Apples(){  // ↳ Die Vorratsauswahl unterscheidet sich von der Anfrage nach Radieschen.
            V.F.Bag["apple"][1]+=3;V.S.Lots.Add(new(V.F.Next++,"apple",1,3,V.F.Day,V.F.Day+Valley.ShelfLife("apple")-1));  // ↳ Je Charge drei freie Äpfel einer einzigen Güte.
        }  // ↳ Ende der Vorratsvorbereitung.
        Apples();Apples();Apples();var before=ValleyStore.Encode(V);  // ↳ Alle bewussten Anschaffungen und neun Äpfel sind vor dem ersten Klick im Vergleichsstand.
        Open("shop");yield return 0;Hit("Charge apple 1");yield return 0;Hit("Wechsel");yield return 0;  // ↳ Wählt den zweiten Hofstand für eine andere Ware als die Anfrage.
        Must(Amount==9&&OfferId==stand&&!Staff&&V.F.World.Open is {K:"radish"},"Anfrage und ausgewählte Standware unterscheiden");  // ↳ Der eigene Wagen fasst die gesamte Ladung.
        Ui.Widget<SpinBox>("quantity.number").Value=1;Ui.Widget<SpinBox>("pack-size.number").Value=5;yield return 0;yield return 0;  // ↳ Verkauf und geplanter Saatguteinkauf haben verschiedene Mengen.
        var price=Ui.Widget<LineEdit>("stand-price");price.Text="3,50";price.EmitSignal(LineEdit.SignalName.TextChanged,price.Text);yield return 0;yield return 0;  // ↳ Der Preis gehört nur zu diesem Stand und dieser Güte.
        void Back(int count,byte[] state){  // ↳ Prüft die sichtbaren Eingaben nach dem tatsächlichen Rücksprung.
            Must(Panel=="shop"&&OfferId==stand&&Amount==count&&Ui.Widget<SpinBox>("quantity.number").Value==count&&  // ↳ Interne Auswahl und sichtbare Stückzahl müssen nach der Begrenzung übereinstimmen.
                Ui.Widget<SpinBox>("pack-size.number").Value==5&&Ui.Widget<LineEdit>("stand-price").Text=="3,50","Rückweg zum zweiten Stand mit "+count+" Äpfeln, Einzelpreis und Saatmenge");  // ↳ Ein Warenwechsel würde die eigene Preisvorgabe verwerfen.
            Must(!V.Busy&&!V.Selling&&state.SequenceEqual(ValleyStore.Encode(V)),"Nachschlagen verändert Auftrag, Ware oder Kasse");  // ↳ Schließt die Reservierung und den unbemerkten Versand ebenso aus wie eine Vorauszahlung.
        }  // ↳ Ende der Rückwegkontrolle.
        Hit("Vorrat zum Vertrag");yield return 0;Must(Ui.DealView&&Ui.DealByEvening,"Vertragsverweis öffnet die Abholabende");  // ↳ Stellt den konkurrierenden Reiter mit der normalen Händleraktion ein.
        Hit("Zum Handel");yield return 0;yield return 0;Back(1,before);  // ↳ Auch der bisherige Rückweg bleibt erhalten.
        Hit("Dorfhandel");yield return 0;yield return 0;  // ↳ Derselbe Vorrat führt jetzt zur Anfrage und nicht erneut zum Vertrag.
        Must(Panel=="village"&&!Ui.DealView&&Ui.ChartProduct=="radish"&&Ui.HasAction("Lieferung starten"),"Offene Radieschenanfrage statt altem Vertragsreiter");  // ↳ Der sichtbare Auftrag ist an die angefragte Ware gebunden.
        Hit("Liefervertrag");yield return 0;Hit("Zum Handel");yield return 0;yield return 0;Back(1,before);  // ↳ Ein nachträglicher Reiterwechsel setzt die absichtlich kleine Ladung nicht zurück.
        Ui.Widget<SpinBox>("quantity.number").Value=8;yield return 0;yield return 0;Back(8,before);  // ↳ Die neue Wahl überschreitet Miras Korb, aber nicht die eigene Traglast.
        Hit("Dorfhandel");yield return 0;Must(!Ui.DealView&&Ui.ChartProduct=="radish","Erneut zur Anfrage");  // ↳ Der zuletzt gewählte Liefervertrag darf sich nicht wieder vordrängen.
        Hit("Auftrag an Mira");yield return 0;Hit("Zum Handel");yield return 0;yield return 0;  // ↳ Nur die Lieferperson wechseln, ohne eine Lieferung zu starten.
        Must(Staff&&V.TransportLimit(true)==6,"Mira mit kleinem Korb");Back(6,before);  // ↳ Der gespeicherte Mengenwunsch darf die neue Traglast nicht überschreiten.
        Hit("Dorfhandel");yield return 0;  // ↳ Während der Einsicht können weitere Stücke für den Verkauf gesperrt werden.
        foreach(var lot in V.S.Lots.Where(l=>l.K=="apple").Take(2).ToArray())Must(V.CommitReview(V.PlanReview(lot.Id,lot.N)).Ok,"Zwei Apfelchargen sperren");  // ↳ Echte Qualitätsprüfung reduziert die freie Menge ohne Verkauf.
        var held=ValleyStore.Encode(V);Hit("Zum Handel");yield return 0;yield return 0;  // ↳ Nur die beiden beabsichtigten Sperren dürfen den Spielstand verändert haben.
        Must(V.FreeForSale("apple",1)==3,"Drei freie Äpfel");Back(3,held);  // ↳ Die Restmenge begrenzt jetzt stärker als die Traglast.
        LoadWorld(Valley.Create(263));yield return 0;Apples();var fresh=ValleyStore.Encode(V);  // ↳ Auf dem nächsten Hof gibt es weder Vertrag noch offene Kaufanfrage.
        Open("village");yield return 0;Hit("Liefervertrag");yield return 0;Hit("Zum Handel");yield return 0;  // ↳ Die allgemeine Navigation darf keinen alten Stand oder Rückweg übernehmen.
        Hit("Charge apple 1");yield return 0;Ui.Widget<SpinBox>("quantity.number").Value=2;yield return 0;yield return 0;  // ↳ Auch beim reinen Preisvergleich ist eine Teilmenge zulässig.
        Hit("Dorfhandel");yield return 0;Must(!Ui.DealView&&Ui.ChartProduct=="apple"&&!Ui.HasAction("Lieferung starten"),"Ohne Anfrage zum Preis der ausgewählten Ware");  // ↳ Keine erfundene Anfrage und kein stehen gebliebener Vertragsreiter.
        Hit("Zum Handel");yield return 0;yield return 0;  // ↳ Die Rückkehr gilt nur für diesen Hof.
        Must(Panel=="shop"&&Amount==2&&OfferId==0&&!Staff&&fresh.SequenceEqual(ValleyStore.Encode(V)),"Zwei Äpfel ohne Auftrag nach Hofwechsel");  // ↳ Keine Übernahme der früheren Schicht oder des fremden Standes.
        GD.Print("OK ANFRAGERÜCKWEG 3D · Anfrage und Preise nach Vertragsansicht, ein Apfel zu 3,50 € am zweiten Stand, fünf Saatportionen, acht auf sechs mit Mira und drei nach Sperre, keine Buchung");  // ↳ Meldet alle tatsächlich über die Menüs geprüften Rückwege.
        Open("");Must(V.SignDeal(V.DealQuote("radish")).Ok,"Hausvertrag für den zweiten Rückweg");  // ↳ Auf dem frischen Hof liegen bisher nur drei Äpfel.
        Cell seedBed=new(0,0);V.F.Seeds["pea"]++;  // ↳ Die Erbsen wachsen erst noch und haben keine Verkaufscharge.
        Must(V.Order("hoe",seedBed).Ok,"Erbsenbeet anlegen");Drain();  // ↳ Die spätere Auswahl kommt aus dem echten Inspektor.
        Must(V.Order("sow",seedBed,"pea").Ok,"Erbsen säen");Drain();  // ↳ Die Äpfel bleiben frei und wären als falsche Ersatzware verkäuflich.
        Inspect(V.At(seedBed)!.Id,false);yield return 0;KeyPress(Shortcut("shop"));yield return 0;yield return 0;  // ↳ Über die belegte Handelstaste vom Beet zur noch fehlenden Ernte.
        Must(Panel=="shop"&&Amount==0&&V.FreeForSale("apple",1)==3,"Noch keine Erbsen im Haus, drei freie Äpfel");  // ↳ Eine Menge von null muss trotz anderer verfügbarer Ware möglich sein.
        var emptyState=ValleyStore.Encode(V);  // ↳ Beide Wege dienen nur dem Nachschlagen.
        foreach(var link in new[]{"Dorfhandel","Vorrat zum Vertrag","Dorfhandel"}){  // ↳ Der letzte Preisaufruf prüft die Warenart auch nach der Vertragsansicht.
            Hit(link);yield return 0;yield return 0;  // ↳ Die Angebotsseite liest die betreffende Kultur vom Handel.
            Must(Panel=="village"&&(link=="Dorfhandel"?!Ui.DealView&&Ui.ChartProduct=="pea":Ui.DealView&&Ui.DealByEvening),"Erbsenpreis oder Vertrag aus leerer Ernteauswahl");  // ↳ Ohne Marktanfrage muss die Preiskurve zu den Erbsen gehören.
            Hit("Zum Handel");yield return 0;yield return 0;  // ↳ Der ausdrückliche Rückweg muss die leere Ernteauswahl bewahren.
            Must(Panel=="shop"&&Amount==0&&!Ui.HasAction("Zum Markt bringen")&&emptyState.SequenceEqual(ValleyStore.Encode(V)),"Keine Äpfel statt fehlender Erbsen nach "+link);  // ↳ Auch ein Stück aus einem anderen Vorrat wäre ein unerwünschter Wechsel.
        }  // ↳ Erst eine eigene Wahl hebt die Bindung an die fehlende Ernte auf.
        Hit("Charge apple 1");yield return 0;yield return 0;  // ↳ Der Wechsel zur vorhandenen Ware bleibt möglich.
        Must(Amount==3&&emptyState.SequenceEqual(ValleyStore.Encode(V)),"Drei Äpfel erst nach eigener Wahl");  // ↳ Keine Reservierung oder Zahlung durch die Auswahl.
        GD.Print("OK LEERE ERNTE 3D · Erbsenbeet ohne Vorrat, Preise und Vertrag, drei Äpfel erst nach eigener Wahl");  // ↳ Prüft die Rückwege unabhängig von der Mengenbegrenzung vorhandener Ware.
    }  // ↳ Ende der Gegenprobe zum Mengenverlust beim Nachschlagen.
    IEnumerable<int> RequestDeadlineChecks(){  // ↳ Dieselbe Ernte wird am Markt angefragt und am Haus erwartet.
        phase="Anfragefrist";LoadWorld(Valley.Create(263));yield return 0;  // ↳ Der feste Hof erzeugt die Anfrage selbst.
        var terms=V.DealQuote("radish");Must(V.SignDeal(terms).Ok,"Vertrag vor der ersten Anfrage");  // ↳ Die Abholung ist bereits vereinbart.
        while(V.F.Day<terms.First-1)Must(V.Finish().Ok,"Vorabend der Lieferung");  // ↳ Erst am Vorabend wird ein Radieschen verfügbar.
        void Add(){  // ↳ Eine frische Einzelcharge in Haus und Warenbuch bereitstellen.
            V.F.Bag[terms.K][terms.Grade]++;  // ↳ Jede Charge steht genau einmal im Bestand.
            V.S.Lots.Add(new(V.F.Next++,terms.K,terms.Grade,1,V.F.Day,V.F.Day+Valley.ShelfLife(terms.K)-1));  // ↳ Die ältere Charge bleibt zuerst an der Reihe.
        }  // ↳ Ende der Vorbereitung eines Stücks.
        Add();Must(V.Finish().Ok&&V.F.World.Open is {K:"radish",N:1},"Kaufanfrage am Abholtag");  // ↳ Der Markt fragt genau das eine freie Stück an.
        var saved=ValleyStore.Encode(V);decimal cash=V.F.Money,reward=V.F.World.Open!.Reward;  // ↳ Dieselbe Ausgangslage für beide Freigaben sichern.
        const string warning="Vertrag Tag 4 · Lager −1";  // ↳ Auch bei einer bestehenden Lücke verschärft der Verkauf die Fehlmenge.
        Open("village");yield return 0;Hit("Kaufanfragen");yield return 0;  // ↳ Den regulären Zugang zum Angebot nehmen.
        Must(Ui.RequestWarning==warning&&Ui.HasAction("Lieferung starten")&&saved.SequenceEqual(ValleyStore.Encode(V)),"Anfrage warnt ohne Buchung oder Sperre");  // ↳ Vor dem ersten Klick bleibt die Ware frei.
        Ui.AuditPremium();for(int i=0;i<terms.Units;i++)Add();  // ↳ Der Markt kann jetzt unabhängig von der Hausabholung beliefert werden.
        Hit("Lieferung starten");yield return 0;yield return 0;  // ↳ Bei derselben ältesten Charge hat sich nur die Vertragsdeckung geändert.
        Must(!V.Selling&&Panel=="village"&&Ui.RequestWarning==""&&V.F.Money==cash,"Neue Deckung vor dem Versand anzeigen");  // ↳ Ein überholter Hinweis darf keine Fahrt starten.
        Hit("Lieferung starten");yield return 0;Drain();  // ↳ Das aktualisierte Angebot bleibt frei wählbar.
        Must(V.F.Money==cash+reward&&V.DealStock(terms.K,terms.Grade)==terms.Units,"Markt lässt volle Hausmenge übrig");  // ↳ Die Verkaufsfahrt nimmt nur das tatsächlich bestellte Stück.
        LoadWorld(ValleyStore.Decode(saved));Open("village");yield return 0;Hit("Kaufanfragen");yield return 0;  // ↳ Wieder nur ein Stück, diesmal mit bewusster Entscheidung für den Markt.
        Must(Ui.RequestWarning==warning,"Vertragslücke nach Laden");Hit("Lieferung starten");yield return 0;  // ↳ Der sichtbare Hinweis sperrt den Verkauf nicht.
        Must(!V.Selling&&Ui.PendingLoss?.Day==V.F.Day&&saved.SequenceEqual(ValleyStore.Encode(V)),"Anfrage erst nach sichtbarer Freigabe");  // ↳ Das erneute Lesen der Warnung allein gibt noch keine Ware ab.
        Hit("Trotz Lücke verkaufen");yield return 0;  // ↳ Erst nach bewusster Entscheidung für die Kaufanfrage reservieren.
        Must(V.Selling&&V.F.Money==cash&&V.DealStock(terms.K,terms.Grade)==0,"Reserviert und noch nicht bezahlt");  // ↳ Eine Ware kann nicht zugleich am Haus abgeholt werden.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;Drain();  // ↳ Auch über das Laden bleibt die konkrete Zusage erhalten.
        Must(V.F.Money==cash+reward&&V.Stock==0&&V.Finish().Ok&&V.Deal is {Done:0,Missed:1},"Nur am Markt geliefert");  // ↳ Der Hausbesuch scheitert an der vorher verkauften Ware.
        var log=V.F.Reports[^1].Log;  // ↳ Die beiden Tagesbuchungen müssen getrennt bleiben.
        Must(log.Income.GetValueOrDefault("Lieferungen")==reward&&log.Expense.GetValueOrDefault("Vertragsstrafe")==terms.Penalty,"Eine Marktzahlung und eine Ausfallstrafe");  // ↳ Weder ein doppelter Erlös noch eine zweite Strafe.
        GD.Print("OK ANFRAGEFRIST 3D · Hausabholung und Marktanfrage am selben Tag · neue Deckung erneut geprüft · Versand, Laden und einmalige Abrechnung");  // ↳ Meldet beide Entscheidungen nach dem letzten Abgleich.
        foreach(var frame in ShopMarketReturn(saved))yield return frame;  // ↳ Nutzt eine getrennte Kopie der echten Anfrage vor dem Verkauf.
    }  // ↳ Ende der Anfrageprobe.
    // BP-065.30 · Anlässe der Anfragen: Der Dorfhandel zeigt unter der Anfrage einen Anlass, der zu Betrieb, Ware,
    // Jahreszeit und Jahr passt. Der Talbote nennt Betrieb und Anlass, wenn der Zeiger auf dem Verweis „Anfrage“ ruht.
    public IEnumerable<int> OccasionChecks(){  // ↳ Probe der Anlässe im Dorfhandel und im Talboten
        phase="Anlässe";LoadWorld(Valley.Create(263));yield return 0;  // ↳ Fester Hof ohne Vertrag
        for(int i=0;i<30&&V.F.World.Open==null;i++){  // ↳ Höchstens dreißig Tage bis zur ersten Anfrage
            if(V.Stock==0){V.F.Bag["radish"][1]++;V.S.Lots.Add(new(V.F.Next++,"radish",1,1,V.F.Day,V.F.Day+Valley.ShelfLife("radish")-1));}  // ↳ Ein frisches Radieschen in Bestand und Warenbuch
            Must(V.Finish().Ok,"Tag bis zur Anfrage");  // ↳ Nacht mit Nachfrage aus dem Dorf
        }  // ↳ Ende der Tage
        var o=V.F.World.Open;  // ↳ Offene Anfrage der Mühle
        Must(o is {Buyer:"mill",K:"radish"},"Anfrage der Mühle nach Radieschen");  // ↳ Nur die Mühle fragt Radieschen an
        string occasion=V.RequestOccasion(o!);  // ↳ Anlass aus dem Kern
        Must(RequestBook.All.Any(r=>r.Buyer=="mill"&&r.Text==occasion),"Anlass aus der Tabelle · "+occasion);  // ↳ Nicht der alte feste Satz
        var saved=ValleyStore.Encode(V);  // ↳ Spielstand vor dem Anzeigen
        Open("village");yield return 0;Hit("Kaufanfragen");yield return 0;  // ↳ Regulärer Weg zur Anfrage
        Must(Ui.RequestWarning==""&&Ui.RequestLine==occasion,"Anlass im Dorfhandel · "+Ui.RequestLine);  // ↳ Ohne Warnung steht der Anlass unter der Anfrage
        Open("paper");yield return 0;yield return 0;  // ↳ Der Talbote mit dem Verweis auf die Anfrage
        string tip=Ui.TipFor("Dorfhandel");  // ↳ Hinweis des Verweises „Anfrage“
        Must(tip==$"{Valley.Content.Buyers["mill"].Name}: {occasion}","Anlass im Talboten · "+tip);  // ↳ Betrieb und Anlass
        Must(saved.SequenceEqual(ValleyStore.Encode(V)),"Anzeige verändert den Spielstand");  // ↳ Lesen bucht nichts und zieht nichts
        LoadWorld(ValleyStore.Decode(saved));yield return 0;Open("village");yield return 0;Hit("Kaufanfragen");yield return 0;  // ↳ Nach dem Laden
        Must(Ui.RequestLine==occasion,"Anlass nach dem Laden · "+Ui.RequestLine);  // ↳ Derselbe Satz
        var wide=RequestBook.All.Where(r=>Ui.Rows(r.Text,484,17).Count>1).Select(r=>r.Text).ToList();  // ↳ Sätze, die nicht in die Zeile passen
        Must(wide.Count==0,"Anlass bricht um · "+string.Join(" | ",wide));  // ↳ Jeder Anlass passt in eine Zeile der Karte
        GD.Print($"OK ANLÄSSE IM DORFHANDEL · „{occasion}“ unter der Anfrage und im Talboten, nach dem Laden gleich, alle {RequestBook.All.Count} Anlässe in einer Zeile");  // ↳ Marker für das Register
    }  // ↳ Ende der Probe der Anlässe
    IEnumerable<int> SaleDeadlineChecks(){  // ↳ Vergleicht zwei Verkaufsmengen bei aufeinanderfolgenden Vertragsabenden.
        phase="Verkaufsfrist";LoadWorld(Valley.Create(263));yield return 0;  // ↳ Beginnt auf einem eigenen Hof ohne fremde Aufträge.
        V.F.Money=500;Must(V.Build("stand",new(0,5)).Ok,"Hofstand für den zweiten Verkaufsweg");  // ↳ Beide Angebote entnehmen dieselben freien Chargen.
        var terms=V.DealQuote("radish",new(2,1));  // ↳ Vereinbart zwei vollständige Abholungen mit einem Tag Abstand.
        Must(terms is {Units:8,First:4,Last:5}&&V.SignDeal(terms).Ok,"Je acht Radieschen an Tag vier und fünf");  // ↳ Hält Menge und Termine der Gegenprobe fest.
        while(V.F.Day<terms.First)Must(V.Finish().Ok,"Bis zur ersten Abholung");  // ↳ Die Ware kommt frisch am Abholtag ins Haus.
        for(int i=0;i<17;i++){  // ↳ Genau ein Stück bleibt über beide Abholungen hinaus frei.
            V.F.Bag[terms.K][terms.Grade]++;  // ↳ Zählt eine verfügbare Einheit in Vertragsgüte.
            V.S.Lots.Add(new(V.F.Next++,terms.K,terms.Grade,1,V.F.Day,V.F.Day+Valley.ShelfLife(terms.K)-1));  // ↳ Gibt jedem Stück einen eigenen haltbaren Warenbeleg.
        }  // ↳ Ende der Vorratsvorbereitung.
        var before=ValleyStore.Encode(V);LoadWorld(ValleyStore.Decode(before));  // ↳ Die Vorschau beginnt mit einem gültigen gespeicherten Hof.
        Open("shop");yield return 0;Hit("Charge radish 1");yield return 0;  // ↳ Wählt die echte Handelszeile.
        Ui.Widget<HSlider>("quantity").Value=2;yield return 0;yield return 0;  // ↳ Der erste Abend bleibt gedeckt, am zweiten fehlt ein Stück.
        const string warning="Vertrag Tag 5 · Lager −1";  // ↳ Erwartet ausschließlich den ersten schlechter gedeckten Abend.
        Must(Amount==2&&Ui.ShopDealStock==warning,"Folgefrist vor Verkauf sichtbar · "+Ui.ShopDealStock);  // ↳ Der erste Abend allein wäre irreführend.
        Must(Ui.HasAction("Zum Markt bringen")&&Ui.HasAction("Vor Ort verkaufen")&&Ui.HasAction("Verkaufsmenge kürzen"),"Beide Wege bleiben wählbar");  // ↳ Die Warnung erzwingt keine Kürzung.
        Ui.AuditPremium();Hit("Verkaufsmenge kürzen");yield return 0;yield return 0;  // ↳ Ändert die Auswahl nur auf ausdrücklichen Wunsch.
        Must(Amount==1&&Ui.ShopDealStock.Contains("17 frei")&&!Ui.HasAction("Verkaufsmenge kürzen"),"Ein Stück bleibt ohne spätere Lücke verkäuflich");  // ↳ Der Hinweis verschwindet bei ausreichendem Vorrat.
        Ui.Widget<HSlider>("quantity").Value=2;yield return 0;yield return 0;  // ↳ Wählt die größere Menge erneut.
        Must(Ui.ShopDealStock==warning&&before.SequenceEqual(ValleyStore.Encode(V)),"Mengenvergleich ohne Auftrag, Zahlung oder Reservierung");  // ↳ Der Warnhinweis berührt die Hofdaten nicht.
        decimal cash=V.F.Money,price=V.Offer(V.Market.Id,terms.K,terms.Grade,2)!.Price;  // ↳ Hält den tatsächlichen Preis des Marktangebots fest.
        Hit("Zum Markt bringen");yield return 0;  // ↳ Gibt die größere Ladung trotz Hinweis bewusst frei.
        Must(!V.Selling&&Ui.PendingLoss is {Day:5,Additional:1}&&before.SequenceEqual(ValleyStore.Encode(V)),"Ungebuchte Marktentscheidung");  // ↳ Der betroffene Folgeabend ist bereits vor dem Auftrag bekannt.
        Ui.AuditPremium();Hit("Ware behalten");yield return 0;yield return 0;  // ↳ Ohne Abgabe zur selben Menge zurückkehren.
        Must(Amount==2&&before.SequenceEqual(ValleyStore.Encode(V)),"Abbruch ohne Mengenverlust");  // ↳ Auch die Marktladung bleibt bis zur erneuten Bestätigung frei.
        Hit("Zum Markt bringen");yield return 0;Hit("Trotz Lücke verkaufen");yield return 0;  // ↳ Die bewusste Abgabe erzeugt den eigentlichen Marktauftrag.
        Must(V.Selling&&V.F.Money==cash&&V.DealStock(terms.K,terms.Grade)==15,"Reservierung vor der Zahlung");  // ↳ Nur die zwei ausgewählten Stücke sind unterwegs.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;Drain();  // ↳ Setzt den Marktweg nach Laden bis zur Übergabe fort.
        Must(V.F.Money==cash+price&&V.Stock==15&&V.RemainingDealWeeks()[1].Evening.Missing==1,"Ein Verkauf und ein fehlendes Stück am zweiten Abend");  // ↳ Vergleicht den Hinweis mit dem verbleibenden Vertrag.
        Must(V.Finish().Ok&&V.Deal is {Done:1,Missed:0,Next:5}&&V.Stock==7,"Erster Abend vollständig beliefert");  // ↳ Die frühere Lieferung kostet acht Stück.
        Must(V.Finish().Ok&&V.Deal==null&&V.Stock==7&&V.F.Reports[^1].Log.Expense.GetValueOrDefault("Vertragsstrafe")==terms.Penalty,"Zweite Vollabholung fällt tatsächlich aus");  // ↳ Die sieben verbliebenen Stücke bleiben im Haus.
        GD.Print("OK VERKAUFSFRIST 3D · Tag 5 bei zwei Stück gefährdet · ein Stück ohne Lücke · Marktverkauf nach Laden und beide Abende geprüft");  // ↳ Meldet den vollständigen Bedienweg.
    }  // ↳ Ende der Fristprobe.
    IEnumerable<int> StandDeadlineChecks(){  // ↳ Unterscheidet die bestehende Lücke von der Entnahme am eigenen Stand.
        LoadWorld(Valley.Create(263));yield return 0;V.F.Money=500;  // ↳ Beginnt unabhängig von der Marktprobe.
        Must(V.Build("stand",new(0,5)).Ok,"Hofstand für Teilabholung");  // ↳ Nutzt die reguläre regionale Abnahme.
        var q=V.DealQuote("radish",new(2,1),true);Must(V.SignDeal(q).Ok,"Teilabholung zulassen");  // ↳ Die Mühle nimmt auch einen Rest mit.
        while(V.F.Day<q.First)Must(V.Finish().Ok,"Erster Teilabholtag");  // ↳ Beide Fristen liegen in der Haltbarkeit.
        for(int i=0;i<16;i++){  // ↳ Nur fünfzehn der sechzehn Stücke erfüllen die Mindestgüte.
            int grade=i==0?0:1;V.F.Bag[q.K][grade]++;  // ↳ Die einzelne niedrigere Güte bleibt frei verkäuflich.
            V.S.Lots.Add(new(V.F.Next++,q.K,grade,1,V.F.Day,V.F.Day+Valley.ShelfLife(q.K)-1));  // ↳ Hält beide Güten getrennt.
        }  // ↳ Ende der Vorratsvorbereitung.
        var saved=ValleyStore.Encode(V);Open("shop");yield return 0;Hit("Charge radish 0");yield return 0;  // ↳ Wählt zunächst die ungeeignete Charge.
        Must(V.RemainingDealWeeks()[1].Evening.Missing==1&&Ui.ShopDealStock.Contains("15 frei")&&!Ui.HasAction("Verkaufsmenge kürzen"),"Mindergüte verändert die Lücke nicht");  // ↳ Keine Warnung für die bereits fehlende Einheit.
        Hit("Charge radish 1");yield return 0;Ui.Widget<HSlider>("quantity").Value=2;yield return 0;yield return 0;  // ↳ Wählt zwei tatsächlich benötigte Stücke.
        Must(Ui.ShopDealStock=="Vertrag Tag 5 · Lager −2"&&!Ui.HasAction("Verkaufsmenge kürzen")&&saved.SequenceEqual(ValleyStore.Encode(V)),"Nur die zwei zusätzlichen Fehlstücke anzeigen");  // ↳ Selbst ein Stück würde die Lücke vergrößern.
        var stand=V.S.Sites.Single(b=>b.Kind=="stand"&&b.Owner==0);decimal price=V.Offer(stand.Id,q.K,1,2)!.Price,cash=V.F.Money;  // ↳ Prüft den Hofstandspreis einschließlich Zuschlag.
        Hit("Vor Ort verkaufen");yield return 0;  // ↳ Die anteilige Abholung gegen die schon bestehende Lücke zeigen.
        Must(!V.Selling&&Ui.PendingLoss is {Day:5,Additional:2,Missing:3,ExpectedPickup:5},"Zwei zusätzliche Fehlstücke, fünf verbleibende Abholstücke");  // ↳ Die alte Fehlmenge wird nicht nochmals dem Verkauf angelastet.
        Hit("Trotz Lücke verkaufen");yield return 0;Must(V.Selling&&V.F.Money==cash,"Hofverkauf erst bei Übergabe buchen");  // ↳ Der Hinweis sperrt die bestätigte Fahrt nicht.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;Drain();  // ↳ Schließt genau diese Übergabe nach dem Laden ab.
        Must(V.F.Money==cash+price&&V.RemainingDealWeeks()[1].Evening is {Missing:3,ExpectedPickup:5},"Eine bestehende und zwei weitere fehlende Einheiten");  // ↳ Der zweite Abend darf fünf Stück erwarten.
        Must(V.Finish().Ok&&V.Deal is {Done:1,Missed:0}&&V.Finish().Ok&&V.Deal==null,"Beide Abende abgerechnet");  // ↳ Lässt zuerst die acht und dann die fünf Stück abholen.
        var log=V.F.Reports[^1].Log;  // ↳ Vergleicht die Abrechnung des zweiten Abends mit der Prognose.
        Must(log.Sales.GetValueOrDefault(q.K)==5&&log.Income.GetValueOrDefault("Lieferungen")==5*q.Price/q.Units&&log.Expense.GetValueOrDefault("Vertragsstrafe")==q.Penalty&&  // ↳ Fünf vereinbarte Stückpreise und eine einzige Ausfallstrafe.
            V.Stock==1&&V.FreeForSale(q.K,0)==1,"Teilzahlung und unberührte Mindergüte");  // ↳ Die ungeeignete Charge blieb bei beiden Abholungen im Haus.
        GD.Print("OK TEILFRIST 3D · Hofstand meldet zwei zusätzlich fehlende Stücke · fünf bezahlt, einmal Strafe, Mindergüte bleibt");  // ↳ Bestätigt den zweiten Verkaufsweg.
    }  // ↳ Ende des Vergleichs mit vorhandener Fehlmenge.
    IEnumerable<int> LiveOfferChecks(){  // ↳ Prüft die letzte Freigabe bei knapper Kaufkraft und veränderter Ersatzware.
        LoadWorld(Valley.Create(263));yield return 0;V.F.Money=500;V.F.Options.Market=false;  // ↳ Der feste Listenpreis trennt Bestandsänderungen von Preisschwankungen.
        Must(V.BuyBarrow().Ok,"Schubkarre für die volle Ladung");  // ↳ Der Spieler kann alle 24 Stück transportieren.
        var q=V.DealQuote("radish",new(2,1));Must(V.SignDeal(q).Ok,"Zwei Abholungen für den Angebotswechsel");  // ↳ Die Fristen an Tag vier und fünf benötigen zusammen sechzehn Stück.
        for(int i=0;i<24;i++){  // ↳ Alle Chargen halten bis zum zweiten Vertragsabend.
            V.F.Bag[q.K][1]++;  // ↳ Legt jeweils eine Einheit in Vertragsgüte bereit.
            V.S.Lots.Add(new(V.F.Next++,q.K,1,1,V.F.Day,V.F.Day+Valley.ShelfLife(q.K)-1));  // ↳ Die letzten Chargen lassen sich unabhängig von der Verkaufsladung sperren.
        }  // ↳ Ende des Vorratsaufbaus.
        var start=ValleyStore.Encode(V);Open("shop");yield return 0;Hit("Charge radish 1");yield return 0;yield return 0;  // ↳ Die Maximalmenge übersteigt das Geld jedes Haushalts.
        Must(Amount==24&&!Ui.HasAction("Zum Markt bringen")&&!Ui.HasAction("Verkaufsmenge kürzen")&&Ui.ShopDealStock.Contains("Kein Angebot")&&  // ↳ Ohne Käufer darf keine angebotene Ladung vorgetäuscht werden.
            start.SequenceEqual(ValleyStore.Encode(V)),"Kein Angebot für die volle Schubkarre · "+Ui.ShopDealStock);  // ↳ Die unbestätigte Auswahl ist buchungsfrei.
        Ui.Widget<HSlider>("quantity").Value=9;yield return 0;yield return 0;  // ↳ Bei neun verkauften Stücken fehlt eines am zweiten Abend.
        Must(Ui.ShopDealStock=="Vertrag Tag 5 · Lager −1"&&Ui.HasAction("Verkaufsmenge kürzen"),"Acht Stück noch ohne Lücke");  // ↳ Das alte Kürzungsziel liegt bei acht.
        void HoldLast()=>Must(V.CommitReview(V.PlanReview(V.S.Lots.Last(l=>l.HeldSince==0).Id,1)).Ok,"Andere Charge sperren");  // ↳ Ändert nur die freie Reserve unmittelbar vor dem Klick.
        HoldLast();var held=ValleyStore.Encode(V);Hit("Verkaufsmenge kürzen");yield return 0;yield return 0;  // ↳ Wählt den nun überholten Vorschlag.
        Must(Amount==9&&Ui.ShopDealStock=="Vertrag Tag 5 · Lager −2"&&held.SequenceEqual(ValleyStore.Encode(V)),"Unsichere Kürzung verworfen");  // ↳ Die acht Stück dürfen nicht ungefragt übernommen werden.
        Hit("Verkaufsmenge kürzen");yield return 0;yield return 0;  // ↳ Die neue Empfehlung muss separat gewählt werden.
        Must(Amount==7&&!Ui.HasAction("Verkaufsmenge kürzen"),"Sieben Stück decken beide Abende");  // ↳ Nach dem Verkauf blieben genau sechzehn frei.
        var offer=V.Offer(V.Market.Id,q.K,1,7)!;HoldLast();var again=ValleyStore.Encode(V);  // ↳ Preis und Verkaufschargen bleiben gleich, nur ein weiteres Ersatzstück entfällt.
        Must(offer==V.Offer(V.Market.Id,q.K,1,7),"Gleicher Käufer, Preis und gleiche Ladung");  // ↳ Schließt die gewöhnliche Sperre bei einer geänderten Ladung aus.
        Hit("Zum Markt bringen");yield return 0;yield return 0;  // ↳ Versucht den inzwischen riskanten Verkauf über den bisherigen Knopf.
        Must(!V.Selling&&Ui.ShopDealStock=="Vertrag Tag 5 · Lager −1"&&again.SequenceEqual(ValleyStore.Encode(V)),"Neue Lücke vor Freigabe zeigen");  // ↳ Der erste Klick auf den alten Stand bucht nichts.
        decimal cash=V.F.Money;Hit("Zum Markt bringen");yield return 0;Hit("Trotz Lücke verkaufen");yield return 0;Drain();  // ↳ Nach erneuter Prüfung bleibt die Entscheidung beim Spieler.
        Must(V.F.Money==cash+offer.Price&&V.DealStock(q.K,1)==15,"Bestätigte Ladung genau einmal bezahlt");  // ↳ Die beiden gesperrten Stücke bleiben außerhalb der Deckung.
        GD.Print("OK ANGEBOTSWECHSEL 3D · volle Karre ohne Käufer · alte Kürzung verworfen · neue Vertragslücke vor erneuter Marktfreigabe");  // ↳ Meldet nur den vollständig geprüften Bedienweg.
    }  // ↳ Ende der Prüfung am Verkaufsfenster.
    IEnumerable<int> SeedFrostChecks(){  // ↳ Prüft den bereits erreichten Frostabend auf einem noch unbesäten Beet.
        var original=V;var test=ValleyStore.Decode(ValleyStore.Encode(V));  // ↳ Die spätere Ernteprobe behält ihren Hof ohne zusätzlichen Vertrag.
        Must(test.RememberSowing(test.F.Tiles.Single().Id,"tomato",0).Ok&&test.SignDeal(test.DealQuote("tomato",new(4,2),true,quantity:1)).Ok,"Saatplan und vier einzelne Abholungen");  // ↳ Bei passender Güte kann jeweils ein Stück zum Termin eingeplant werden.
        foreach(bool frost in new[]{true,false}){  // ↳ Beide Gegenproben haben denselben Standort und dieselbe Wettervorhersage.
            if(!frost)Must(test.SetFrostRule(0).Ok,"Frostwirkung zum Vergleich ausschalten");  // ↳ Ändert nur die Wirkung der kalten Nacht.
            var before=ValleyStore.Encode(test);LoadWorld(ValleyStore.Decode(before));yield return 0;  // ↳ Der Saatplan und die Fristen müssen in beiden Einstellungen erhalten bleiben.
            SwitchTool("sow");yield return 0;Hit("Saatplan öffnen");yield return 0;Hit("Absatz prüfen");yield return 0;Hit("Absatz Abholung");yield return 0;  // ↳ Benutzt ausschließlich die erreichbaren Abholansichten.
            int total=0;  // ↳ Doppelzählung über spätere Abende ausschließen.
            for(int i=0;i<4;i++){  // ↳ Jeder Abend hat seine eigene Frist.
                if(i>0){Hit("Spätere Abholung");yield return 0;}  // ↳ Die Ware wird erst am ersten passenden Termin abgezogen.
                var row=Ui.DisplayedOutlet??throw new InvalidOperationException("Abholabend fehlt");var plan=row.Plan;  // ↳ Nur die sichtbaren Werte lesen.
                Must(plan.Frost==frost&&plan.Grade==(frost?0:1)&&row.Evening.Day==V.F.Day+3+2*i&&row.Evening.Grade==1,"Güte und Frost am Abholabend "+(i+1));  // ↳ Die Mindestgüte bleibt trotz anderer Wetterregel gleich.
                Must(row.Evening.Planned==(!frost&&row.Evening.Day>=plan.Earliest&&total<plan.Units?1:0),"Keine verfrühte oder doppelte Abholung");  // ↳ Ein späterer Überschuss darf die erste Lücke nicht verdecken.
                total+=row.Evening.Planned;Ui.AuditPremium();  // ↳ Auch die letzte Seite muss bedienbar bleiben.
            }  // ↳ Ende der vier Abendansichten.
            Must(Ui.DisplayedOutlet is {} last&&total==(frost?0:last.Plan.Units)&&last.Plan.Unsecured==last.Plan.Units-total&&  // ↳ Die offene Menge ändert sich erst bei ausreichender Güte.
                last.Plan.Reason.Contains("Güte zu niedrig")==frost&&before.SequenceEqual(ValleyStore.Encode(V)),"Grund und Restmenge ohne Änderung des Hofes");  // ↳ Die Übersicht darf weder ernten noch bezahlen.
        }  // ↳ Ende des Vergleichs mit und ohne Güteverlust.
        LoadWorld(original);yield return 0;  // ↳ Die vorhandene Probe setzt vor der tatsächlichen Aussaat fort.
        GD.Print("OK SAATFROST 3D · vier Abende vor der Aussaat, Frost und Güte B, Vergleich mit A, Laden, keine Buchung");  // ↳ Nur nach beiden vollständigen Folgen ausgeben.
    }  // ↳ Ende des Vergleichs im Saatplan.
    IEnumerable<int> ColdWaitPath(int site){  // ↳ Gleiche Charge und derselbe Termin unter drei realen Kühlstufen.
        int target=V.S.Lots.Single(l=>l.Store==site).Until+1;var raw=ValleyStore.Encode(V);decimal money=V.F.Money;  // ↳ Heute nach Hause gebracht verdirbt die Ware einen Tag zu früh.
        Choose("deal.count",0);yield return 0;Choose("deal.first",target-V.F.Day-1);yield return 0;  // ↳ Ein noch nicht unterschriebener Abend.
        Hit("Abholkühlung");yield return 0;yield return 0;Ui.AuditPremium();  // ↳ Die Kühlfrist erscheint neben der unveränderten heutigen Fahrt.
        Must(Ui.ShiftEvening==target&&Ui.PickupReview is {Wait.Nights:3,After.Stock:0}&&Ui.WaitHint.Contains($"ab Tag {V.F.Day+3}")&&  // ↳ Ein Dritteltag pro Nacht reicht erst am dritten Morgen.
            raw.SequenceEqual(ValleyStore.Encode(V)),"Drei Kühlnächte ohne vorweggenommene Lieferung");  // ↳ Die Prognose löst weder Fahrt noch Vertrag aus.
        Hit("Kühlplan prüfen");yield return 0;yield return 0;Ui.AuditPremium();Choose("cold.mode",0);yield return 0;  // ↳ Abschalten am tatsächlich ausgewählten Standort.
        Hit("Zur Abholung");yield return 0;yield return 0;  // ↳ Liefertermin und Chargenkennung bleiben bestehen.
        Must(Ui.ShiftEvening==target&&Ui.PickupReview?.Wait is {Ready:0,Reason:"Aus"}&&Ui.WaitHint.Contains("Aus"),"Keine Verlängerung ohne Kühlung");  // ↳ Kein eingefrorener Hinweis.
        Hit("Kühlplan prüfen");yield return 0;Choose("cold.mode",2);yield return 0;Hit("Zur Abholung");yield return 0;yield return 0;  // ↳ Zwei Dritteltage je Nacht im Intensivbetrieb.
        Must(Ui.PickupReview is {Wait.Nights:2,After.Stock:0}&&Ui.WaitHint.Contains($"ab Tag {V.F.Day+2}")&&V.Deal==null&&V.Trip==null,"Intensivbetrieb mit früherem Heimweg ohne Zusage");  // ↳ Auch die schnellere Alternative bucht nichts.
        Hit("Kühlplan prüfen");yield return 0;Choose("cold.mode",1);yield return 0;  // ↳ Die bewusste Änderung selbst ist ein echter Auftrag an den Regler.
        Must(V.Cold(site)?.Mode==1&&V.F.Money==money&&V.Deal==null&&V.Trip==null,"Stufe wiederhergestellt, keine Buchung");  // ↳ Die Auswahl stellt weder Geld noch Fahrt bereit.
        var changed=ValleyStore.Encode(V);Hit("Zur Abholung");yield return 0;yield return 0;  // ↳ Nur die anschließende Navigation muss vollständig schreibfrei sein.
        Hit("Zurück zum Vertrag");yield return 0;yield return 0;  // ↳ Das normale Angebot wird wieder sichtbar.
        Must(Ui.DealRows.Single().Day==target&&changed.SequenceEqual(ValleyStore.Encode(V)),"Rückkehr zum unveränderten Angebot");  // ↳ Weder Vertragswunsch noch Hof ändern sich auf dem Rückweg.
        GD.Print("OK KÜHLFRIST 3D · drei Nächte, abgeschaltet keine Verlängerung, intensiv zwei Nächte, Rückweg zur Offerte ohne Fahrt");  // ↳ Nachweis des Bedienwegs.
    }  // ↳ Ende des Kühlvergleichs.
    IEnumerable<int> ColdTransitPath(){  // ↳ Derselbe Ladeschein wird ein einziges Mal auf der Wiese bestätigt.
        const string k="radish";decimal cash=V.F.Money;  // ↳ Die Heimfahrt ist kein Verkauf und erzeugt keine Abrechnung.
        for(int i=0;i<5000&&V.Trip is {Loaded:false};i++)V.Advance(.05);  // ↳ Den tatsächlichen Umschlag abwarten.
        V.Advance(.25);Must(V.Trip is {Loaded:true,Returning:false},"Schuppen mit Ware verlassen");  // ↳ Auch eine begonnene Wegstrecke muss erhalten bleiben.
        var underway=ValleyStore.Encode(V);  // ↳ Zwei voneinander unabhängige Enden für denselben Spielstand.
        foreach(bool recall in new[]{true,false}){  // ↳ Zurück zur Kühlzelle oder mit der gleichen Lieferung zum Haus.
            LoadWorld(ValleyStore.Decode(underway));yield return 0;  // ↳ Körperposition, Charge und Zeit aus der gespeicherten Fahrt.
            if(recall){Open("shop");yield return 0;Hit("Lieferungen");yield return 0;Hit("Resttour abbrechen");yield return 0;}  // ↳ Über das bestehende Lieferfenster den Rückweg beauftragen.
            Open("village");yield return 0;if(!Ui.DealView){Hit("Liefervertrag");yield return 0;}  // ↳ Ohne Unterbrechung der laufenden Aufgabe in die Vorschau zurückkehren.
            Choose("price-history",Array.IndexOf(Valley.Content.Goods.Keys.Where(Valley.Produce).ToArray(),k));yield return 0;  // ↳ Der Bezug ist die tatsächlich geladene Kultur.
            Choose("deal.first",0);yield return 0;Choose("deal.count",1);yield return 0;Choose("deal.interval",0);yield return 0;  // ↳ Die beiden Abende erneut im Angebot einstellen.
            Choose("deal.quantity",1);yield return 0;Choose("deal.partial",1);yield return 0;var raw=ValleyStore.Encode(V);  // ↳ Eine zweite Fahrt darf auch im Angebotsweg nicht möglich sein.
            Hit("Abholkühlung");yield return 0;yield return 0;Ui.AuditPremium();  // ↳ Lesbare Ladungsangabe bei 120 Prozent.
            Must(Ui.PickupReview is {Trip:null,After:null,Inbound:{Loaded:true,Chosen:1,Minutes:>0}}&&Ui.DealRows[0].Evening.Stock==2&&  // ↳ Die unveränderte Hausmenge bleibt sichtbar.
                !Ui.HasAction("Heimfahrt prüfen")&&!Ui.HasAction("Abholhilfe")&&!Ui.HasAction("Selbst fahren"),"Laufende Fahrt nicht doppelt einplanen");  // ↳ Kein Wechsel des Fahrers auf dem Weg.
            Choose("deal.shifts",1);yield return 0;yield return 0;  // ↳ Der erste Abend muss zwei Radieschen für den nächsten verbrauchen.
            if(recall)Must(Ui.PickupReview is {Inbound:{Returning:true,Arrival:null}}&&Ui.InboundLine.Contains("Schuppen"),"Rückfahrt ohne Hauszugang");  // ↳ Bei Abbruch gibt es keine fiktive Deckung.
            else Must(Ui.PickupReview is {Inbound:{Returning:false,Arrival:{Stock:1,ExpectedPickup:1}}}&&Ui.InboundLine.Contains("zum Haus"),"Ein Stück nach der ersten Abholung");  // ↳ Vergleich mit derselben Teilmenge wie vor dem Senden.
            Must(Ui.DealRows[1].Evening.Stock==0&&raw.SequenceEqual(ValleyStore.Encode(V)),"Vorschau bleibt ohne Buchung");  // ↳ Vor der Ankunft besteht die gesamte zweite Lücke.
            Open("");Drain();yield return 0;  // ↳ Die tatsächliche Fahrt beenden und ohne weitere Aufträge abrechnen.
            Must(V.DealStock(k,1)==(recall?2:3)&&V.F.Money==cash&&V.Deal==null,"Nur bei Ankunft im Haus verfügbar");  // ↳ Keine Reservierung und keine Zahlung über den Vergleich.
        }  // ↳ Für die anschließende Probe liegt die Ware nach der zweiten Fahrt im Haus.
        GD.Print("OK HEIMLADUNG 3D · bestätigte Fahrt nach Laden, Abbruch im Handel, zwei Abende, Teilmenge erst im Haus, kein zweiter Auftrag");  // ↳ Beide Enden der einmal gestarteten Tour.
    }  // ↳ Ende des Vergleichs einer laufenden Heimfahrt.
    IEnumerable<int> ColdContractChecks(){  // ↳ Eine echte Rückfahrt vor der Unterschrift, bei großer Schrift.
        phase="Kühlware zur Abholung";int previous=Desk.Text;Desk.Text=120;  // ↳ Prüft auch die Terminwahl neben dem neuen Titel.
        var farm=Valley.Create(263);farm.F.Money=600;const string k="radish";  // ↳ Ein Radieschen aus der Kühlung ergänzt zwei am Haus.
        Must(farm.Build("shed",new(4,3)).Ok,"Lager für die Vertragsware");int cold=farm.At(new(4,3))!.Id;  // ↳ Eigener erreichbarer Standort.
        Must(farm.Install(cold).Ok,"Kühlung für ein Stück");farm.F.Bag[k][1]+=3;  // ↳ Die Charge startet am Haus.
        for(int n=0;n<3;n++)farm.S.Lots.Add(new(farm.F.Next++,k,1,1,farm.F.Day,farm.F.Day+Valley.ShelfLife(k)-1));  // ↳ Je eine eigene Kennung mit normaler Haltbarkeit.
        Must(farm.Send(farm.PlanFreight(new(0,cold,1))).Ok,"Radieschen einlagern");  // ↳ Regulärer Hinweg, danach Vorschau ohne Buchung.
        for(int i=0;i<5000&&farm.Busy;i++)farm.Advance(.1);  // ↳ Die Tour muss vollständig ankommen.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(farm)));yield return 0;  // ↳ Der Kühlort stammt aus dem Spielstand.
        Open("village");yield return 0;if(!Ui.DealView){Hit("Liefervertrag");yield return 0;}  // ↳ Normaler Einstieg über die Vertragsware.
        Choose("price-history",Array.IndexOf(Valley.Content.Goods.Keys.Where(Valley.Produce).ToArray(),k));yield return 0;  // ↳ Der Kühlknopf folgt der Kultur.
        foreach(int frame in ColdWaitPath(cold))yield return frame;  // ↳ Zuerst die Dauer bis zur nötigen Haltbarkeit am gleichen Schuppen prüfen.
        Choose("deal.first",0);yield return 0;Choose("deal.count",1);yield return 0;Choose("deal.interval",0);yield return 0;  // ↳ Morgen und übermorgen.
        Choose("deal.quantity",1);yield return 0;Choose("deal.partial",1);yield return 0;var saved=ValleyStore.Encode(V);  // ↳ Je zwei Stück, Teilmengen erwünscht.
        Hit("Abholkühlung");yield return 0;Ui.AuditPremium();  // ↳ Sichtbarer Direktweg vor jeder Zusage.
        Must(Ui.PickupReview is {Trip.Count:1,After.Stock:3,After.ExpectedPickup:2}&&Ui.DealRows[0].Evening.Stock==2,"Kühlware zählt erst nach der Heimfahrt");  // ↳ Vergleich und unverändertes Angebot nebeneinander.
        Choose("deal.shifts",1);yield return 0;Hit("Abholhilfe");yield return 0;  // ↳ Ungedeckte Schicht am Folgetermin nicht erfinden.
        Must(Ui.PickupReview is {After:null}&&!Ui.HasAction("Heimfahrt prüfen"),"Mira ohne Schicht");  // ↳ Kein Absprung mit einem nicht ausführbaren Angebot.
        Hit("Selbst fahren");yield return 0;Must(Ui.PickupReview is {After.Stock:1,After.ExpectedPickup:1},"Genau eine Teilmenge verbleibt");  // ↳ Die erste Abholung wird nicht doppelt verplant.
        Hit("Heimfahrt prüfen");yield return 0;Ui.AuditPremium();Hit("Zur Abholung");yield return 0;yield return 0;  // ↳ Rückweg ohne Buchung zum ausgewählten Abend.
        Must(Ui.ShiftEvening==3&&Ui.PickupReview is {After.ExpectedPickup:1}&&saved.SequenceEqual(ValleyStore.Encode(V)),"Gleicher Entwurf ohne Reservierung");  // ↳ Weder unterschrieben noch bezahlt.
        Hit("Heimfahrt prüfen");yield return 0;Hit("Umlagern");yield return 0;  // ↳ Erst der bestätigte Ladeschein startet die Fahrt.
        Must(V.Trip!=null&&V.Deal==null,"Nur Heimfahrt gestartet");  // ↳ Noch keine Abholung und kein zusätzlicher Auftrag.
        foreach(int frame in ColdTransitPath())yield return frame;  // ↳ Der Weg endet beim Haus wie in der anschließenden Bestandsprüfung.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Der frische Hausbestand muss dem Vergleich entsprechen.
        var actual=V.DealQuote(k,new(2,1){Start=1},true,quantity:2);  // ↳ Gleiche Konditionen nach Ankunft.
        Must(actual.Weeks[1].Evening is {Stock:1,ExpectedPickup:1}&&V.Deal==null,"Echte Hausmenge und Rest nach Laden");  // ↳ Keine automatische Zusage durch die Fahrt.
        Desk.Text=previous;GD.Print("OK ABHOLKÜHLUNG 3D · zwei Termine, Schichtsperre, Ladeschein mit Rückweg und echte Heimfahrt vor Zusage");  // ↳ Eigener sichtbarer Nachweis.
    }  // ↳ Ende der gekühlten Vertragsware.
    IEnumerable<int> ReservedSaleChecks(){  // ↳ Zwei Abnehmer derselben Ware müssen vor Zusage des eigenen Gebots auseinandergehalten werden.
        phase="Vorrang der Abholung";LoadWorld(Valley.Create(263));yield return 0;  // ↳ Derselbe erste Tag wie bei der gemeinsamen Kernprüfung.
        V.F.Money=500;Must(V.Build("stand",new(0,5)).Ok,"Hofstand für Gebotsfreigabe");  // ↳ Der Stand macht den Verkauf an einzelne Haushalte zugänglich.
        const string k="pumpkin";V.F.Bag[k][1]+=2;V.S.Lots.Add(new(V.F.Next++,k,1,2,1,Valley.ShelfLife(k)));  // ↳ Je ein haltbarer Kürbis für beide Abende.
        Must(V.SignDeal(V.DealQuote(k,new(1,7){Start=1},quantity:1,buyer:"inn")).Ok,"Zusage an den Gasthof");  // ↳ Erste Abholung an Tag zwei.
        Must(V.SignDeal(V.DealQuote(k,new(1,7){Start=2},quantity:1,buyer:"mill")).Ok,"Zusage an die Mühle");  // ↳ Jede Entnahme betrifft erst die zweite Abholung.
        var before=ValleyStore.Encode(V);Open("shop");yield return 0;Hit("Charge pumpkin 1");yield return 0;  // ↳ Die echte Charge im Verkaufsfenster auswählen.
        Ui.Widget<HSlider>("quantity").Value=1;yield return 0;yield return 0;  // ↳ Mit einem Stück bleibt der erste Abend vollständig gedeckt.
        Must(Ui.ShopDealStock=="Vertrag Tag 3 · Lager −1","Verkaufswarnung für die Mühle");  // ↳ Die Fälligkeit des Gasthofs darf nicht als Risiko erscheinen.
        Hit("Vorrat zum Vertrag");yield return 0;yield return 0;Must(Ui.DealRows.Single().Day==3,"Abholplan der Mühle");  // ↳ Tatsächliche Verpflichtung zur Kontrolle öffnen.
        Hit("Zum Handel");yield return 0;yield return 0;Hit("Kundengebote");yield return 0;yield return 0;  // ↳ Über den vorgesehenen Rückweg zum Gebot für dieselbe Ladung.
        var field=Ui.Widget<LineEdit>("bids.price");field.Text="0,01";field.EmitSignal(LineEdit.SignalName.TextChanged,field.Text);  // ↳ Eine günstige, centgenaue Zusage schaffen.
        yield return 0;yield return 0;int buyer=V.CompareStand(V.At(new(0,5))!.Id,k,1,1,false,.01m).Deals.Keys.First();  // ↳ Wirklich interessierten Käufer bestimmen.
        string bid="Zusage "+buyer;Hit(bid);yield return 0;yield return 0;  // ↳ Die erste Zusage öffnet nur die Gegenüberstellung.
        Must(Ui.PendingLoss is {Day:3,Contract.Buyer:"mill",Additional:1}&&!V.Selling&&before.SequenceEqual(ValleyStore.Encode(V)),"Nur die Mühle verliert ihren Kürbis");  // ↳ Kein Reservieren während der Entscheidungsphase.
        KeyPress(Key.Escape);yield return 0;yield return 0;Must(Amount==1&&Ui.HasAction(bid)&&Ui.PendingLoss==null,"Zurück zum selben Gebot");  // ↳ Die Tastatur verwirft nur die zusätzliche Freigabe.
        Hit(bid);yield return 0;Hit("Trotz Lücke verkaufen");yield return 0;Must(V.Selling,"Ausdrückliche Zusage am Stand");  // ↳ Der einzelne Käufer darf jetzt die Einheit beanspruchen.
        decimal cash=V.F.Money;LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;Drain();  // ↳ Auch nach dem Laden bleibt die Ladung gegenüber beiden Verträgen gebunden.
        Must(V.F.Money==cash+.01m&&V.Stock==1&&V.Finish().Ok&&V.Finish().Ok&&V.Stock==0&&V.Deal?.Buyer=="mill","Ein Verkauf und die erste Abholung");  // ↳ Der Gasthof erhält das verbliebene Stück.
        Must(V.Finish().Ok&&V.Deal==null&&V.F.Reports[^1].Log.Expense.GetValueOrDefault("Vertragsstrafe")>0,"Tatsächlicher Fehlabend der Mühle");  // ↳ Der vorher angezeigte Abend fällt ohne Ersatz wirklich aus.
        GD.Print("OK ABHOLVORRANG 3D · Zwei Kürbisse, Gasthof und Mühle · Gebot abgebrochen und bestätigt · nach Laden nur Tag 3 verfehlt");  // ↳ Belegt den gemeinsamen Weg aus Handel und Vertragsprüfung.
    }  // ↳ Ende der konkurrierenden Zusagen.
    IEnumerable<int> ServiceBudgetChecks(){  // ↳ Vom Vergleich zu zwei echten Zahlungen mit Rückweg und neuer Reihenfolge.
        phase="Wartungsprognose";int font=Desk.Text;Desk.Text=120;const string tool="werk.brause";  // ↳ Bei großer Schrift und gleichzeitigem Abholplan prüfen.
        LoadWorld(Valley.Create(263));yield return 0;V.F.Money=500;  // ↳ Eigener Hof ohne fremde Ausgaben.
        Must(V.Build("shed",new(4,3)).Ok,"Wartungsschuppen");int site=V.At(new(4,3))!.Id;  // ↳ Tatsächlicher Anlagenstandort.
        Must(V.Install(site).Ok&&V.SetUpkeepRule(true).Ok&&V.Checkout(V.QuoteBasket([new(tool,1)])).Ok&&V.CollectGoods().Ok,"Kühlzelle und Brause");Drain();  // ↳ Erst am Hof stehen beide Positionen zur Verfügung.
        Must(V.SignDeal(V.DealQuote("radish"),true).Ok,"Abholungen bleiben erreichbar");  // ↳ Eine vorhandene Abholung darf der neuen Taste nicht weichen.
        V.S.Upkeep!.Wear[site]=99;V.S.Upkeep.Tools=new(){[tool]=70};  // ↳ Grenzstand unmittelbar vor einer teureren Reparatur.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;var saved=ValleyStore.Encode(V);decimal cash=V.F.Money;  // ↳ Der Vergleich beginnt auf einem gültigen geladenen Hof.
        Open("ledger");yield return 0;Hit("Betrieb");yield return 0;Hit("Prognose");yield return 0;Ui.AuditPremium();  // ↳ Üblicher Einstieg aus dem Hofbuch.
        Hit("Abholungen");yield return 0;Hit("Wartungsprognose");yield return 0;yield return 0;Ui.AuditPremium();  // ↳ Abholungen sind eine unabhängige Alternative.
        Must(Ui.ShownPickup==null&&Ui.ShownServicePlan is {Today:2.92m,Tomorrow:10.79m}&&Ui.ShownServiceItem?.Site==site,"Beide Beträge und zuerst die gefährdete Kühlung");  // ↳ Keine doppelte Ausgabe.
        Hit("Zur Kühlanlage");yield return 0;yield return 0;Ui.AuditPremium();  // ↳ Zum vorhandenen Wartungsknopf.
        Must(Ui.ColdTab==2&&Ui.HasAction("Wartung")&&saved.SequenceEqual(ValleyStore.Encode(V)),"Vergleich und Wechsel ohne Buchung");  // ↳ Erst der folgende Klick darf zahlen.
        Hit("Wartung");yield return 0;Hit("Zur Prognose");yield return 0;yield return 0;  // ↳ Die gewartete Anlage wandert in der Liste nach hinten.
        Must(Ui.ShownServiceItem is {Wear:0} item&&item.Site==site&&Ui.ShownServicePlan?.Today==.29m&&V.F.Money==cash-2.63m,"Bemerkte Anlage und offener Werkzeugpreis");  // ↳ Neue Reihenfolge darf das Ziel nicht wechseln.
        Choose("upkeep.order",0);yield return 0;Must(Ui.ShownServiceItem?.Tool==tool,"Jetzt Brause ausgewählt");  // ↳ Bleibende Wartung gezielt auswählen.
        Hit("Zu den Werkzeugen");yield return 0;yield return 0;Ui.AuditPremium();Hit("Werkzeug warten "+tool);yield return 0;  // ↳ Der Werkzeugauftrag bleibt die einzige Buchungsstelle.
        Hit("Zur Prognose");yield return 0;yield return 0;  // ↳ Nur die abgearbeitete Vorschau muss leer sein.
        Must(Ui.ShownServicePlan is {Today:0,Tomorrow:0}&&Ui.ShownServiceItem?.Tool==tool&&V.F.Money==cash-2.92m,"Zwei Zahlungsvorgänge statt einer Sammelbuchung");  // ↳ Die Schaltfläche selbst bucht nicht.
        Hit("Wartungsprognose");yield return 0;Must(Ui.ShownServicePlan==null&&Ui.HasAction("Abholungen"),"Zurück zum Kassenvergleich");  // ↳ Kein versteckter Wechsel in eine andere Prognose.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Entnommene Beträge müssen dauerhaft übereinstimmen.
        Must(V.ServiceOutlook().Today==0&&V.F.Log.Expense["Instandhaltung"]==2.92m&&V.S.Upkeep!.Services==2,"Beide Wartungen nach Laden");  // ↳ Einmal je Gerät.
        Desk.Text=font;GD.Print("OK WARTUNGSPLAN 3D · 120 % Schrift, Abholungen, Wartung statt Reparatur, beide Aufträge mit Rückkehr, 2,92 € nach Laden");  // ↳ Eigener Bediennachweis.
    }  // ↳ Ende der Kostenprobe.
    IEnumerable<int> PickupBudgetChecks(){  // ↳ Der Finanzvergleich muss auch bei einem zweiten Vertrag auf die richtige Seite führen.
        phase="Abholbudget";int previous=Desk.Text;Desk.Text=120;LoadWorld(Valley.Create(263));yield return 0;  // ↳ Fünf tägliche Termine und ein weiterer Betrieb am letzten Abend der Woche.
        var first=V.DealQuote("pumpkin",new(5,1){Start=1},quantity:1,buyer:"inn");Must(V.SignDeal(first).Ok,"Abholungen an Tag zwei bis sechs");  // ↳ Die fünfte Pflicht steht auf der zweiten Seite.
        var other=V.DealQuote("pumpkin",new(1,7){Start=6,Spot=true},true,quantity:2,buyer:"mill");Must(V.SignDeal(other).Ok,"Am siebten Tag holt die Mühle ab");  // ↳ Die Minderlieferung muss zum passenden Betrieb führen.
        var before=ValleyStore.Encode(V);LoadWorld(ValleyStore.Decode(before));yield return 0;  // ↳ Der Rückweg wird im geladenen Stand geprüft.
        Open("ledger");yield return 0;Hit("Betrieb");yield return 0;Hit("Prognose");yield return 0;  // ↳ Auf dem echten Weg durch das Hofbuch.
        Hit("Abholungen");yield return 0;Ui.AuditPremium();Hit("Abholbudget Tag 6");yield return 0;  // ↳ Vergleich mit der fünften Lieferung.
        Must(Ui.ShownPickup is {Units:0,Sales:0,Bonus:0,Deadline.Day:6} risk&&risk.FeeLimit==first.Penalty,"Mögliche Strafe am richtigen Abend");  // ↳ Die Forderung wurde noch nicht gebucht.
        Hit("Abholabend prüfen");yield return 0;yield return 0;Ui.AuditPremium();  // ↳ Der erste Betrieb muss zur letzten Seite der Planung führen.
        Must(Panel=="village"&&Ui.DealByEvening&&Ui.FirstVisibleDealRow==4&&Ui.DealRows[4].Day==6,"Später Abend auf der zweiten Seite");  // ↳ Kein Sprung zur ersten offenen Woche.
        Hit("Zur Prognose");yield return 0;yield return 0;Must(Ui.ShownPickup?.Deadline.Day==6,"Gewählter Tag nach Rückkehr");  // ↳ Rückkehr soll nicht erneut die erste Zeile wählen.
        Hit("Abholbudget Tag 7");yield return 0;Must(Ui.ShownPickup?.Contract.Buyer=="mill","Nächster Abnehmer");  // ↳ Beide holen Kürbisse ab.
        Hit("Abholabend prüfen");yield return 0;yield return 0;Must(Ui.DealRows.Single().Day==7,"Wirklich der einzelne Termin der Mühle");  // ↳ Die frühere Abholung darf nicht die Auswahl verdrängen.
        Hit("Zur Prognose");yield return 0;yield return 0;Hit("Kassenvergleich");yield return 0;  // ↳ Auch der normale Prognoseweg muss erreichbar bleiben.
        Must(Ui.ShownPickup==null&&Ui.EnterpriseView.Tab==4&&before.SequenceEqual(ValleyStore.Encode(V)),"Kein Kassen- oder Warenzugriff bei der Prüfung");  // ↳ Einsehen und Blättern sind keine Unterschrift.
        Desk.Text=previous;LoadWorld(Valley.Create(263));yield return 0;  // ↳ Alte Schrift wiederherstellen.
        GD.Print("OK ABHOLBUDGET 3D · 120 % · Prognose, fünfter Abend auf Seite zwei, anderer Betrieb, Rückkehr zur Auswahl nach Laden ohne Buchung");  // ↳ Erst nach den beiden vollständigen Wegen melden.
    }  // ↳ Ende der Prüfung aus dem Hofbuch.
    IEnumerable<int> StakeChecks(){  // ↳ Die Eurowerte müssen unmittelbar auf eine andere Vereinbarung reagieren.
        phase="Abholanteil";int previous=Desk.Text;Desk.Text=120;LoadWorld(Valley.Create(263));yield return 0;  // ↳ Alte Höfe verwenden ohne Auswahl die bisherige volle Stufe.
        V.F.Money=200;var before=ValleyStore.Encode(V);Open("village");yield return 0;if(!Ui.DealView){Hit("Liefervertrag");yield return 0;}  // ↳ Bis zur ausdrücklichen Zusage bleibt die Kasse unberührt.
        Choose("price-history",Array.IndexOf(Valley.Content.Goods.Keys.Where(Valley.Produce).ToArray(),"radish"));yield return 0;  // ↳ Ein bekannter Abnahmepreis für acht Stück.
        Choose("deal.first",0);yield return 0;Choose("deal.count",1);yield return 0;Choose("deal.interval",0);yield return 0;  // ↳ Für zwei tägliche Abende die vollständige Bonussumme vergleichen.
        var levels=Ui.Widget<OptionButton>("deal.stake");var plan=Ui.DealRows.ToArray();  // ↳ Die fachliche Lücke darf von der Geldregel nicht abhängen.
        bool Shown(decimal fee,decimal bonus)=>Ui.DealRiskFigures.Contains(Euro.Show(fee))&&Ui.DealRiskFigures.Contains(Euro.Show(bonus));  // ↳ Stets beide Seiten des Angebots prüfen.
        Must(levels.Visible&&levels.Selected==4&&levels.ItemCount==5&&Shown(30.30m,24.24m),"Bisheriger voller Anteil");  // ↳ Kein stiller Verzicht auf den bisher zugesagten Bonus.
        Choose("deal.stake",0);Hit("Liefervertrag schließen");yield return 0;Must(V.Deal==null&&Shown(6.06m,4.85m),"Kleinste Stufe braucht neue Bestätigung");  // ↳ Der alte Knopf darf die neue Auswahl nicht binden.
        Choose("deal.stake",1);yield return 0;Ui.AuditPremium();  // ↳ Bei 10 Prozent Strafe beträgt die Prämie vier Prozent der Gesamtsumme.
        Must(Shown(12.12m,9.70m)&&Ui.DealRows.SequenceEqual(plan)&&before.SequenceEqual(ValleyStore.Encode(V)),"Gleiche Abendfolge bei geänderter Strafe und Prämie");  // ↳ Keine Änderung der Machbarkeitsprüfung oder der Warenverwendung.
        Hit("Liefervertrag schließen");yield return 0;LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Damit die folgende Zahlung wirklich aus der gesicherten Vereinbarung stammt.
        Open("village");yield return 0;if(!Ui.DealView){Hit("Liefervertrag");yield return 0;}  // ↳ Die Auswahl darf jetzt nicht mehr veränderbar sein.
        Must(!levels.Visible&&Shown(12.12m,9.70m)&&V.Deal!.Schedule.Stake==40&&V.Finish().Ok&&V.Finish().Ok&&V.F.Money==187.88m,"Ein Ausfall ohne rückwirkende Änderung");  // ↳ Die zweite Lieferung ist zu diesem Zeitpunkt noch offen.
        Desk.Text=previous;LoadWorld(Valley.Create(263));yield return 0;  // ↳ Die folgenden Proben starten ohne Restverpflichtung.
        GD.Print("OK ABHOLANTEIL 3D · 120 % · volle und kleinste Stufe, unveränderte Terminfolge, 12,12 Euro Strafe statt 30,30 nach Laden");  // ↳ Erst nach dem tatsächlichen ersten Fehltermin melden.
    }  // ↳ Ende der Stufenprobe.
    IEnumerable<int> LongSeriesChecks(){  // ↳ Eine lange Vertragsfolge bleibt in derselben Karte seitenweise lesbar.
        phase="Abholjahr";int previous=Desk.Text;Desk.Text=120;LoadWorld(Valley.Create(263));yield return 0;  // ↳ Die Bedienelemente werden bei großer Schrift geprüft.
        V.F.Money=200;var before=ValleyStore.Encode(V);Open("village");yield return 0;if(!Ui.DealView){Hit("Liefervertrag");yield return 0;}  // ↳ Die längste Folge beginnt morgen.
        Choose("price-history",Array.IndexOf(Valley.Content.Goods.Keys.Where(Valley.Produce).ToArray(),"pumpkin"));yield return 0;  // ↳ Einen tatsächlich gefragten Artikel auswählen.
        Choose("deal.first",0);yield return 0;Choose("deal.interval",0);yield return 0;Choose("deal.count",111);yield return 0;  // ↳ Den längsten täglich belegbaren Zeitraum ausnutzen.
        var pages=Ui.Widget<OptionButton>("deal.page");Ui.AuditPremium();  // ↳ Die Seitenwahl liegt außerhalb der bisherigen Bedientasten.
        Must(Ui.DealRows.Count==112&&pages.ItemCount==28&&pages.GetItemText(0).Contains("Lücke")&&Ui.Widget<OptionButton>("deal.first").ItemCount==1&&Ui.Widget<OptionButton>("deal.interval").ItemCount==1,"112 Abende und kein unbelegbarer Folgetag");  // ↳ Nur ein täglicher Beginn am Folgetag füllt den ganzen Zeitraum.
        Choose("deal.page",27);yield return 0;Hit("Vertrag je Abend");yield return 0;Ui.AuditPremium();  // ↳ Der Wechsel der Rechnungsweise behält die sichtbaren Tage.
        Must(Ui.FirstVisibleDealRow==108&&Ui.DealRows[108].Day==110&&Ui.DealRows[^1].Day==113&&before.SequenceEqual(ValleyStore.Encode(V)),"Letzte vier Abende ohne Buchung");  // ↳ Keine Verkürzung auf die erste angezeigte Seite.
        Choose("deal.count",4);yield return 0;Choose("deal.interval",6);yield return 0;  // ↳ Nach Rücknahme der Zahl steht der Wochenabstand wieder zur Verfügung.
        Must(Ui.DealRows.Count==5&&pages.Selected==0&&pages.ItemCount==2&&Ui.DealRows[^1].Day==30,"Fünfter Abend auf eigener Seite");  // ↳ Die Seitenzahl passt sich an.
        Hit("Liefervertrag schließen");yield return 0;LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Jetzt erst liegen fünf verbindliche Abende vor.
        Open("village");yield return 0;if(!Ui.DealView){Hit("Liefervertrag");yield return 0;}Choose("deal.page",1);yield return 0;  // ↳ Nach Laden den letzten Abend erneut aufrufen.
        Must(Ui.FirstVisibleDealRow==4&&V.Deal?.Schedule.Count==5&&Ui.DealRows[4].Day==30&&V.F.Money==200,"Feste fünf Wochen nach Laden");  // ↳ Es wird erst bei einer Übergabe abgerechnet.
        var active=ValleyStore.Encode(V);Hit("Abholdienste");yield return 0;yield return 0;  // ↳ Fünfter Termin eines gespeicherten Vertrags ohne zusätzliche Schichten.
        Must(Ui.ShiftEvening==30&&Ui.HasAction("Bewerbungen")&&Ui.ShownShifts.Count==0,"Später Abend ohne fiktive Erntekräfte");Ui.AuditPremium();  // ↳ Auch der kleine Hof kann Hilfe suchen.
        Hit("Zurück zum Vertrag");yield return 0;Must(Ui.FirstVisibleDealRow==4&&active.SequenceEqual(ValleyStore.Encode(V)),"Zurück zur fünften Abholung");  // ↳ Die bereits unterschriebene Folge bleibt unverändert.
        Desk.Text=previous;LoadWorld(Valley.Create(263));yield return 0;  // ↳ Andere Verträge starten ohne Seitenauswahl.
        GD.Print("OK ABHOLJAHR 3D · 120 % · 28 Seiten mit 112 Terminen, Abholung bis Tag 113, Rückwahl auf fünf Wochen und letzter Termin nach Laden");  // ↳ Erst nach der tatsächlich gewählten letzten Seite anzeigen.
    }  // ↳ Ende der Langzeitprobe.
    IEnumerable<int> MarketRateChecks(){  // ↳ Der Spielweg beginnt ausdrücklich mit dem bisherigen Festpreis.
        phase="Abholkurs";int previous=Desk.Text;Desk.Text=120;LoadWorld(Valley.Create(263));yield return 0;  // ↳ Gespeicherte Einstellungen anderer Höfe bleiben unberührt.
        V.F.Money=200;V.F.Options.Market=true;const string k="pumpkin";  // ↳ Der Vergleich verwendet echte Kursänderungen am Abend.
        V.F.Bag[k][1]+=2;V.S.Lots.Add(new(V.F.Next++,k,1,2,1,Valley.ShelfLife(k)));  // ↳ Ein Stück fehlt bei der ersten Abholung.
        var raw=ValleyStore.Encode(V);Open("village");yield return 0;if(!Ui.DealView){Hit("Liefervertrag");yield return 0;}  // ↳ Der Angebotsvergleich darf keine Ware reservieren.
        Choose("price-history",Array.IndexOf(Valley.Content.Goods.Keys.Where(Valley.Produce).ToArray(),k));yield return 0;  // ↳ Ware und Käufer getrennt auswählen.
        Choose("deal.buyer",1);yield return 0;Choose("deal.quantity",2);yield return 0;Choose("deal.partial",1);yield return 0;  // ↳ Drei für die Mühle mit Teilzahlung.
        Choose("deal.first",0);yield return 0;Choose("deal.count",1);yield return 0;Choose("deal.interval",0);yield return 0;  // ↳ Bereits morgen und am Folgetag abrechnen.
        Must(Ui.Widget<OptionButton>("deal.rate").Selected==0,"Festpreis als Vorgabe");Choose("deal.rate",1);Hit("Liefervertrag schließen");yield return 0;  // ↳ Eine alte Taste unmittelbar nach dem Wechsel ist unzulässig.
        Must(V.Deal==null&&Ui.DealSummary.Contains("Tagespreis")&&raw.SequenceEqual(ValleyStore.Encode(V)),"Neue Regel braucht neue Freigabe");Ui.AuditPremium();  // ↳ Die Vorschau bleibt auch bei großer Schrift erreichbar.
        Hit("Liefervertrag schließen");yield return 0;Must(V.Deal?.Schedule.Spot==true&&V.Finish().Ok,"Tagespreis gewählt");  // ↳ Keine Vorabzahlung beim Abschluss.
        var d=V.Deal!;decimal unit=V.PickupPrice(d)/3;Must(V.Finish().Ok,"Erste Teilzahlung");  // ↳ Die tatsächliche Übergabe betrifft nur zwei Kürbisse.
        var saved=ValleyStore.Encode(V);LoadWorld(ValleyStore.Decode(saved));yield return 0;Open("village");yield return 0;if(!Ui.DealView){Hit("Liefervertrag");yield return 0;}  // ↳ Die Abrechnung muss den Vorabend überdauern.
        Must(!Ui.Widget<OptionButton>("deal.rate").Visible&&V.F.Money==200+2*unit-d.Penalty,"Kein rückwirkender Preiswechsel");  // ↳ Preiswahl endet bei Unterschrift.
        string today=Ui.DealUnitLine;Choose("deal.receipt",1);yield return 0;Ui.AuditPremium();  // ↳ Den tatsächlich bezahlten Betrag rechts in der Karte aufrufen.
        Must(Ui.DealUnitLine==$"2 × {Euro.Show(unit)} = {Euro.Show(2*unit)}"&&saved.SequenceEqual(ValleyStore.Encode(V)),"Beleg über zwei Stück ohne erneute Zahlung");  // ↳ Der frühere Kurs darf kein heutiger Preis sein.
        Choose("deal.receipt",0);yield return 0;Must(Ui.DealUnitLine==today&&V.Finish().Ok&&V.Deal==null&&V.F.Money==200+2*unit-2*d.Penalty,"Zurück zur Vorschau und zweiter Abend ohne Ware");  // ↳ Der ausgefallene Folgetag zahlt keinen Bonus.
        Desk.Text=previous;LoadWorld(Valley.Create(263));yield return 0;  // ↳ Keine geänderte Schrift oder Vereinbarung für die nächste Probe behalten.
        GD.Print("OK ABHOLKURS 3D · 120 % · Festpreis als Vorgabe, Wechsel, Teilzahlung von zwei Stück, alter Beleg nach Laden und heutiger Vergleich ohne Buchung");  // ↳ Erst nach dem tatsächlichen Menüweg protokollieren.
    }  // ↳ Ende der Tagespreisprobe.
    IEnumerable<int> FollowOfferChecks(){  // ↳ Das Folgeangebot führt über dieselben Kontrollen wie ein neuer Liefervertrag.
        phase="Folgevertrag";int previous=Desk.Text;Desk.Text=120;LoadWorld(Valley.Create(263));yield return 0;  // ↳ Der zusätzliche Einstieg muss neben die Reiter passen.
        var far=V.DealQuote("pumpkin",new(2,14){Start=2},true,2,3,"mill");Must(V.SignDeal(far).Ok,"Laufzeit mit fernem Anschluss");  // ↳ Tag drei und siebzehn, anschließend wäre Tag 31 fällig.
        Open("village");yield return 0;if(!Ui.DealView){Hit("Liefervertrag");yield return 0;}  // ↳ Die reale Karte der Mühle öffnen.
        Must(!Ui.HasAction("Folgevertrag prüfen")&&Ui.BlockReason("Folgevertrag prüfen").Contains("Ab Tag 3"),"Zeitpunkt der frühesten Prüfung");  // ↳ Keine stillschweigende Verkürzung auf 28 Tage.
        LoadWorld(Valley.Create(263));yield return 0;V.F.Money=200;  // ↳ Eine kürzere Folge mit einer freien und einer bereits vergebenen Abholung.
        var first=V.DealQuote("pumpkin",new(2,2){Start=1,PartialFrom=2},true,2,3,"mill");Must(V.SignDeal(first).Ok,"Erster Vertrag mit Teilgrenze");  // ↳ Abende zwei und vier.
        var other=V.DealQuote("pumpkin",new(1,7){Start=7},quantity:1,buyer:"inn");Must(V.SignDeal(other).Ok,"Tag acht am Hof belegt");  // ↳ Nur der zweite Folgeabend fällt auf diese Übergabe.
        var before=ValleyStore.Encode(V);Open("village");yield return 0;if(!Ui.DealView){Hit("Liefervertrag");yield return 0;}  // ↳ Keine Zahlung bei der Prüfung.
        Ui.AuditPremium();Hit("Folgevertrag prüfen");yield return 0;yield return 0;Ui.AuditPremium();  // ↳ Die vollständige Eingabe wird zu einer normalen neuen Vereinbarung.
        Must(Ui.DealRows.Select(x=>x.Day).SequenceEqual(new[]{6,8})&&Ui.BlockReason("Liefervertrag schließen").Contains("Tag 8"),"Zweite Abholung kollidiert trotz freiem Beginn");  // ↳ Eine spätere Doppelbelegung verhindert die Zusage.
        Choose("deal.slot",0);yield return 0;Must(before.SequenceEqual(ValleyStore.Encode(V)),"Entwurf verworfen, alter Vertrag besteht");  // ↳ Die laufenden Pflichten bleiben unangetastet.
        Hit("Folgevertrag prüfen");yield return 0;Choose("deal.first",5);yield return 0;  // ↳ Der Spieler verschiebt die Folge ausdrücklich auf sieben und neun.
        Must(Ui.HasAction("Liefervertrag schließen")&&before.SequenceEqual(ValleyStore.Encode(V)),"Freie Fristen sind noch kein Vertrag");  // ↳ Bis zur Unterschrift bleibt alles umkehrbar.
        Hit("Liefervertrag schließen");yield return 0;yield return 0;LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Den tatsächlich unterschriebenen Folgeauftrag wieder einlesen.
        var series=V.Contracts.ToArray();Must(series.Length==3&&series[0].Next==2&&series[2].Next==8&&V.F.Money==200,"Ursprüngliche Abende und Kasse erhalten");  // ↳ Die neue Folge ersetzt oder verschiebt keine frühere Pflicht.
        Must(series[1] is {Buyer:"mill",K:"pumpkin",Next:7,Grade:2,Units:3,AllowPartial:true,Schedule:{Count:2,Every:2,PartialFrom:2}}&&series[1].Price==first.Price,"Güte, Menge, Grenze und Preis am selben Tag");  // ↳ Die Wahl des zweiten Käufers darf nicht auf das Gasthaus zurückfallen.
        Desk.Text=previous;LoadWorld(Valley.Create(263));yield return 0;  // ↳ Nachfolgende Proben beginnen ohne Vertragsreste.
        GD.Print("OK FOLGEVERTRAG 3D · 120 % · Anschluss ab Tag 3, Tag 8 belegt, Entwurf verworfen, Mühle mit Teilgrenze an Tag 7 und 9 nach Laden");  // ↳ Erst nach Vergleich aller drei Verträge melden.
    }  // ↳ Ende der Anschlussprüfung.
    IEnumerable<int> EndAgreementChecks(){  // ↳ Öffnet die Kündigung bei zwei aktiven Zusagen und behält den anderen Vertrag.
        phase="Vertragsende";int previous=Desk.Text;Desk.Text=120;LoadWorld(Valley.Create(263));yield return 0;  // ↳ Prüft beide Wege in großer Schrift.
        var q=V.DealQuote("tomato",new(3,2){Start=1},quantity:2);Must(V.SignDeal(q).Ok,"Drei Abholungen ab morgen");  // ↳ Abende zwei, vier und sechs.
        var other=V.DealQuote("radish",new(1,7){Start=2},quantity:1,buyer:"mill");Must(V.SignDeal(other).Ok,"Dritte Nacht für die Mühle");  // ↳ Die fremde Abholung muss unabhängig bleiben.
        V.F.Money=200;var before=ValleyStore.Encode(V);Open("village");yield return 0;if(!Ui.DealView){Hit("Liefervertrag");yield return 0;}  // ↳ Der Dorfhandel öffnet den frühesten Abend.
        Hit("Vertrag kündigen");yield return 0;Ui.AuditPremium();  // ↳ Die Vorschau allein hat keine Wirkung.
        Must(Ui.ExitSummary.Contains("Tag 6 → Tag 2")&&Ui.DealRows.Count==3&&before.SequenceEqual(ValleyStore.Encode(V)),"Vorher und nachher ohne Kündigung");  // ↳ Der ursprüngliche Kalender bleibt bis zur Freigabe lesbar.
        Hit("Behalten");yield return 0;Must(Ui.HasAction("Vertrag kündigen")&&before.SequenceEqual(ValleyStore.Encode(V)),"Abbruch ohne Buchung");  // ↳ Das bloße Öffnen oder Zurückgehen gibt keine Ware frei.
        Hit("Vertrag kündigen");yield return 0;Choose("deal.slot",1);yield return 0;  // ↳ Wechselt direkt zur zweiten Vereinbarung.
        Must(!Ui.HasAction("Kündigung bestätigen")&&!Ui.HasAction("Vertrag kündigen")&&before.SequenceEqual(ValleyStore.Encode(V)),"Kein fremder oder veralteter Antrag");  // ↳ Die Einzelabholung ist bereits ihr letzter verbindlicher Abend.
        Choose("deal.slot",0);yield return 0;Hit("Vertrag kündigen");yield return 0;Hit("Kündigung bestätigen");yield return 0;yield return 0;  // ↳ Den richtigen Antrag nach erneutem Lesen bestätigen.
        Must(V.F.Money==200&&V.Contracts.Count()==2&&Ui.DealRows.Single().Day==2&&!Ui.HasAction("Vertrag kündigen"),"Nur die späteren Termine entfallen");  // ↳ Kein Vorschuss und keine Kündigungsgebühr.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;Open("village");yield return 0;if(!Ui.DealView){Hit("Liefervertrag");yield return 0;}  // ↳ Nach Laden denselben verbindlichen Rest sehen.
        Must(Ui.DealRiskLine.Contains("Gekündigt")&&Ui.DealRows.Single().Day==2&&V.Finish().Ok&&V.Finish().Ok,"Letzte Abholung trotz Kündigung");  // ↳ Ohne Ware wird die bestehende Fehlmengenregel fällig.
        Must(V.Deal?.K=="radish"&&V.F.Money==200-q.Penalty,"Mühle bleibt, Strafe nur für den letzten Abend");  // ↳ Der zweite Abnehmer hat seinen Termin nicht verloren.
        Desk.Text=previous;LoadWorld(Valley.Create(263));yield return 0;  // ↳ Für die nächste Probe einen frischen Hof öffnen.
        GD.Print("OK VERTRAGSENDE 3D · 120 % · Tag 6 auf Tag 2, Behalten, Vertragswechsel, Freigabe, Laden, eine Strafe, Mühle bleibt");  // ↳ Protokolliert erst das wirksame Vertragsende.
    }  // ↳ Ende der Bedienprobe.
    IEnumerable<int> ParallelDealChecks(){  // ↳ Zwei gesonderte Preisangebote für die fünf Kürbisse desselben Hofes.
        phase="Parallele Abholung";int previous=Desk.Text;Desk.Text=120;  // ↳ Kontrolliert die eigentliche Vertragskarte auch bei großer Schrift.
        LoadWorld(Valley.Create(263));yield return 0;V.F.Money=200;const string k="pumpkin";  // ↳ Gasthaus und Mühle suchen beide Kürbisse.
        for(int i=0;i<5;i++){V.F.Bag[k][1]++;V.S.Lots.Add(new(V.F.Next++,k,1,1,V.F.Day,V.F.Day+Valley.ShelfLife(k)-1));}  // ↳ Fünf freie Stücke für vier Termine zu je zwei.
        Open("village");yield return 0;if(!Ui.DealView){Hit("Liefervertrag");yield return 0;}  // ↳ Über den Dorfhandel zur Wahl des Abnehmers.
        Choose("price-history",Array.IndexOf(Valley.Content.Goods.Keys.Where(Valley.Produce).ToArray(),k));yield return 0;  // ↳ Die Warenwahl bestimmt die tatsächlich interessierten Käufer.
        var buyers=Ui.Widget<OptionButton>("deal.buyer");  // ↳ Echte Liste der an dieser Ware interessierten Betriebe.
        Must(buyers.Visible&&buyers.ItemCount==2&&buyers.GetItemText(1)==Valley.Content.Buyers["mill"].Name,"Beide Kürbisabnehmer sichtbar");  // ↳ Kein erfundener Interessent.
        Choose("deal.buyer",1);yield return 0;Choose("deal.count",1);yield return 0;Choose("deal.interval",1);yield return 0;  // ↳ Mühle zuerst mit zwei Terminen im Zweitagesabstand.
        Choose("deal.first",1);yield return 0;Choose("deal.quantity",1);yield return 0;Choose("deal.partial",1);yield return 0;  // ↳ Ab zwei Tagen Vorlauf auch einzelne Stücke annehmen lassen.
        var millPrice=Ui.DealUnitLine;Hit("Liefervertrag schließen");yield return 0;yield return 0;  // ↳ Diese Zusage bleibt beim Öffnen eines weiteren Entwurfs bestehen.
        var slots=Ui.Widget<OptionButton>("deal.slot");var saved=ValleyStore.Encode(V);  // ↳ Die Vertragsauswahl bleibt ohne eigene Buchung.
        Must(V.Deal is {Buyer:"mill",Next:3}&&slots.ItemCount==2&&slots.GetItemText(1).Contains("Neuer Vertrag"),"Neuen Vertrag öffnen");  // ↳ Ein Vertrag und eine freie Auswahl.
        Choose("deal.slot",1);yield return 0;Choose("deal.count",1);yield return 0;Choose("deal.interval",1);yield return 0;  // ↳ Zweites Angebot der gleichen Ware zu anderen Bedingungen.
        Choose("deal.quantity",1);yield return 0;Choose("deal.first",1);yield return 0;  // ↳ Beide Abende sind durch die Mühle belegt.
        Must(buyers.Selected==0&&Ui.DealUnitLine!=millPrice&&!Ui.HasAction("Liefervertrag schließen")&&Ui.BlockReason("Liefervertrag schließen").Contains("Tag 3"),"Eigener Preis und gesperrter Hausabend");  // ↳ Die Sperre nennt den ersten Konflikt.
        Choose("deal.first",0);yield return 0;Ui.AuditPremium();  // ↳ Am Tag vor der Mühle kann das Gasthaus abholen.
        Must(Ui.DealConflict.Contains("Tag 5")&&Ui.DealRows[1].Evening.ExpectedPickup==0&&saved.SequenceEqual(ValleyStore.Encode(V)),"Verdrängung vor Unterschrift ohne Zahlung");  // ↳ Die eigene zweite Abholung und der spätere Nachteil sind sichtbar.
        Hit("Liefervertrag schließen");yield return 0;yield return 0;  // ↳ Erst das ausdrücklich gelesene Risiko erlaubt die Unterschrift.
        Must(slots.ItemCount==3&&slots.Selected==0&&V.Contracts.Count()==2,"Chronologische Umsortierung nach Abschluss");  // ↳ Das früher fällige Gasthaus steht nun vorn.
        Choose("deal.slot",1);yield return 0;Hit("Vertrag je Abend");yield return 0;  // ↳ Wechsel zur schon vorher bestätigten Mühle.
        Must(Ui.DealRows.Select(w=>w.Evening.ExpectedPickup).SequenceEqual(new[]{2,1})&&Ui.DealUnitLine==millPrice,"Mühle behält Preis und die letzte Teilmenge");  // ↳ Die übrige Ware wird nicht doppelt verwendet.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;Open("village");yield return 0;if(!Ui.DealView){Hit("Liefervertrag");yield return 0;}  // ↳ Beim Wiedereinstieg ist die erste Fälligkeit aktiv.
        Must(Ui.DealRows.Select(w=>w.Day).SequenceEqual(new[]{2,4})&&Ui.DealRows[1].Evening.Stock==1,"Gemeinsamer Lagerplan nach Laden");  // ↳ Nur die Mühle darf das letzte einzelne Stück annehmen.
        var inn=V.Contracts.First();var mill=V.Contracts.Last();  // ↳ Getrennte Festpreise und Strafen vor dem ersten Wechsel sichern.
        while(V.F.Day<=5)Must(V.Finish().Ok,"Vier Abholabende bestätigen");  // ↳ Vom Tageswechsel bis zur letzten Teillieferung.
        Must(V.Deal==null&&V.Stock==0&&V.F.Money==200+inn.Price+mill.Price*1.5m-inn.Penalty-mill.Penalty,"Getrennte Zahlungen und Fehltermine");  // ↳ Kein Bonus und keine Nachlieferung.
        Desk.Text=previous;LoadWorld(Valley.Create(263));yield return 0;  // ↳ Weiter ohne geänderte Schrift oder zusätzliche Verträge.
        GD.Print("OK PARALLELABHOLUNG 3D · 120 % · Kürbis für Gasthaus und Mühle, belegter Abend, Warnung vor Tag 5, Vertragswechsel, Laden und fünf bezahlte Stücke");  // ↳ Beleg für beide tatsächlich bedienten Abnehmer.
    }  // ↳ Ende der parallelen Vertragswahl.
    IEnumerable<int> DealQuantityChecks(){  // ↳ Zeigt am selben Vorrat den Unterschied zwischen kleiner Zusage und erlaubter Teilmenge.
        phase="Abholmenge";int previous=Desk.Text;Desk.Text=120;  // ↳ Prüft die beiden benachbarten Auswahllisten in großer Schrift.
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Ein unabhängiger Vertrag ohne frühere Bedienwahl.
        const string k="radish";var cycle=new DealCycle(2,1);  // ↳ Die fünf vorhandenen Stück bleiben bis zum zweiten Termin frisch.
        for(int i=0;i<5;i++){  // ↳ Jedes Stück erhält einen eigenen Lagerbeleg.
            V.F.Bag[k][1]++;V.S.Lots.Add(new(V.F.Next++,k,1,1,V.F.Day,V.F.Day+Valley.ShelfLife(k)-1));  // ↳ Echte Bestandsführung für beide Abende.
        }  // ↳ Ende des Anfangsvorrats.
        Open("village");yield return 0;if(!Ui.DealView){Hit("Liefervertrag");yield return 0;}  // ↳ Derselbe Einstieg wie über den Dorfhandel.
        void Product(string key)=>Choose("price-history",Array.IndexOf(Valley.Content.Goods.Keys.Where(Valley.Produce).ToArray(),key));  // ↳ Wechselt die Ware über das sichtbare Feld.
        Product(k);yield return 0;Choose("deal.count",1);yield return 0;Choose("deal.interval",0);yield return 0;  // ↳ Zwei aufeinanderfolgende Lieferabende wählen.
        var amount=Ui.Widget<OptionButton>("deal.quantity");var before=ValleyStore.Encode(V);  // ↳ Die Prüfung darf selbst keine Änderung speichern.
        Must(amount.Visible&&amount.ItemCount==8&&amount.Selected==7&&Ui.DealRows[0].Balance==-3,"Voller Bedarf als Vorgabe");  // ↳ Ohne Änderung gilt die frühere Zusage.
        var font=amount.GetThemeFont("font");int size=(int)Math.Round(Botanical.BodySize*1.2);  // ↳ Misst die tatsächliche Schrift des Mengenfelds.
        Must(Enumerable.Range(0,8).All(i=>font.GetStringSize(amount.GetItemText(i),fontSize:size).X<=amount.Size.X-36),"Stückzahl lesbar bei großer Schrift");  // ↳ Rand und Pfeil müssen frei bleiben.
        Choose("deal.quantity",1);yield return 0;Must(Ui.DealRows[1].Balance==1,"Zweimal zwei Stück sicher im Haus");  // ↳ Die Vorschau zählt keinen doppelten Vorrat.
        Product("tomato");yield return 0;Product(k);yield return 0;Must(amount.Selected==7,"Voreinstellung nach Warenwechsel");  // ↳ Die Wahl gilt nur für die zuletzt geprüfte Ware.
        Choose("deal.quantity",2);Hit("Liefervertrag schließen");yield return 0;  // ↳ Absichtlich den alten Knopf im Bild der Mengenänderung treffen.
        Must(V.Deal==null&&Note.Contains("Angebot hat sich geändert")&&before.SequenceEqual(ValleyStore.Encode(V)),"Keine alte Unterschrift nach Mengenwahl");  // ↳ Erst nach erneuter Vorschau bestätigen.
        Choose("deal.partial",1);yield return 0;var q=V.DealQuote(k,cycle,true,quantity:3);  // ↳ Drei Stück je Abend vereinbaren und fehlende Ware getrennt regeln.
        Must(amount.Selected==2&&Ui.DealRows.SequenceEqual(q.Weeks)&&Ui.DealRows[1].Evening.ExpectedPickup==2&&Ui.DealUnitLine==$"3 × {Euro.Show(q.Rate!.Unit)} = {Euro.Show(q.Price)}","Preis und tatsächliche Teillieferung");  // ↳ Die Anzeige verwendet die neue Menge bis zum Stückpreis.
        Ui.AuditPremium();Hit("Liefervertrag schließen");yield return 0;  // ↳ Erst jetzt darf eine Zusage entstehen.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Open("village");yield return 0;if(!Ui.DealView){Hit("Liefervertrag");yield return 0;}  // ↳ Vertrag mit unveränderter Wahl öffnen.
        Must(!amount.Visible&&V.Deal is {Units:3,AllowPartial:true}&&Ui.DealRows.SequenceEqual(q.Weeks),"Feste Menge nach Laden");  // ↳ Die Auswahl bleibt während der Laufzeit gesperrt.
        while(V.F.Day<q.First)Must(V.Finish().Ok,"Bis zur ersten kleinen Abholung");  // ↳ Abends zählt nur die tatsächliche Übergabe.
        Must(V.Finish().Ok&&V.Stock==2&&V.F.Reports[^1].Log.Income.GetValueOrDefault("Lieferungen")==q.Price,"Erste Zahlung für drei Stück");  // ↳ Erst die vollständige Rate abrechnen.
        Must(V.Finish().Ok&&V.Stock==0&&V.F.Reports[^1].Log.Income.GetValueOrDefault("Lieferungen")==2*q.Rate!.Unit&&  // ↳ Für fehlende Ware gibt es keinen Erlös.
            V.F.Reports[^1].Log.Expense.GetValueOrDefault("Vertragsstrafe")==q.Penalty,"Zwei Stück bezahlt und einmal Strafe");  // ↳ Die vereinbarte Menge bestimmt die Strafe.
        Desk.Text=previous;LoadWorld(Valley.Create(263));yield return 0;  // ↳ Gibt den Folgeproben einen frischen Hof.
        Desk.Text=120;V.F.Money=200;  // ↳ Ein eigener Hof hält die neue Untergrenze von der bisherigen Teilregel getrennt.
        for(int i=0;i<3;i++){  // ↳ Genau drei Stück reichen für die niedrigere der beiden Mindestzahlen.
            V.F.Bag[k][1]++;V.S.Lots.Add(new(V.F.Next++,k,1,1,V.F.Day,V.F.Day+Valley.ShelfLife(k)-1));  // ↳ Echte freie Hausware in passender Güte.
        }  // ↳ Ende des Testvorrats.
        Open("village");yield return 0;if(!Ui.DealView){Hit("Liefervertrag");yield return 0;}  // ↳ Wieder über den Dorfhandel zum Angebot.
        Product(k);yield return 0;Choose("deal.count",1);yield return 0;Choose("deal.interval",0);yield return 0;  // ↳ Die Ware hält bis zum Folgetag.
        before=ValleyStore.Encode(V);var rule=Ui.Widget<OptionButton>("deal.partial");  // ↳ Die gesamte Wahl bleibt bis zur Unterschrift unverbindlich.
        Choose("deal.partial",4);yield return 0;Ui.AuditPremium();  // ↳ Vier als Untergrenze statt der drei vorhandenen Stücke wählen.
        Must(rule.GetItemText(4)=="Ab 4 Stück"&&Ui.DealPlanNote.Contains("Unter 4 Stück")&&Ui.DealRows[0].Evening.ExpectedPickup==0&&Ui.DealRows[1].Evening.Stock==3,"Keine Entnahme unter der Mindestzahl");  // ↳ Drei freie Stücke verbleiben für den nächsten Abend.
        Choose("deal.quantity",3);yield return 0;Must(rule.ItemCount==4&&rule.Selected==0,"Unpassende Teilgrenze zurückgesetzt");  // ↳ Vier ist jetzt die volle Menge.
        Choose("deal.partial",3);Hit("Liefervertrag schließen");yield return 0;  // ↳ Der alte Knopf darf keine andere Mindestzahl festschreiben.
        Must(V.Deal==null&&before.SequenceEqual(ValleyStore.Encode(V))&&Ui.DealRows[0].Evening.ExpectedPickup==3,"Neue Teilgrenze vor Unterschrift zeigen");  // ↳ Geänderte Zusage erst mit erneuter Bestätigung.
        Hit("Liefervertrag schließen");yield return 0;LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Das feste Angebot nach dem Laden wieder öffnen.
        Open("village");yield return 0;if(!Ui.DealView){Hit("Liefervertrag");yield return 0;}  // ↳ Die Vorschau ist nun unveränderlich.
        Must(!rule.Visible&&V.Deal is {Units:4,Schedule.PartialFrom:3}&&Ui.DealRows[0].Evening.ExpectedPickup==3,"Feste Teilgrenze nach Laden");  // ↳ Angebot und Abholplan müssen dieselbe Untergrenze nennen.
        var due=V.Deal!;while(V.F.Day<=due.Signed+due.Schedule.Lead)Must(V.Finish().Ok,"Bis einschließlich Teilabholung");  // ↳ Nur den ersten Termin abrechnen.
        Must(V.Stock==0&&V.F.Money==200+3*due.Rate!.Unit-due.Penalty,"Drei Stück bezahlt, eine Strafe");  // ↳ Kein Bonus und keine doppelte Zahlung.
        Desk.Text=previous;LoadWorld(Valley.Create(263));yield return 0;  // ↳ Den nächsten Prüfhof ohne Altvertrag beginnen.
        GD.Print("OK TEILGRENZE 3D · 120 % · unter vier keine Abholung, Mindestwahl bei Mengenwechsel zurückgesetzt, drei von vier nach Laden bezahlt");  // ↳ Von der Auswahl bis zur einmaligen Zahlung.
        GD.Print("OK ABHOLMENGE 3D · 120 % · Warenwechsel, erneute Vorschau, dreimal Stückpreis und zwei Stück mit Strafe nach Laden");  // ↳ Kennzeichnet das Ende beider echten Zahlungen.
    }  // ↳ Ende der Prüfung zur Mengenwahl.
    IEnumerable<int> DealFirstChecks(){  // ↳ Prüft den ersten Abholabend über die sichtbare Vertragswahl.
        phase="Erste Hausabholung";int previous=Desk.Text;Desk.Text=120;  // ↳ Die Auswahl muss auch mit großer Schrift lesbar bleiben.
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Startet auf einem eigenen Hof ohne laufende Zusagen.
        var cycle=new DealCycle(2,2){Start=5};var q=V.DealQuote("radish",cycle);  // ↳ Der Hof soll am letzten Frischetag und zwei Tage später liefern.
        int until=V.F.Day+Valley.ShelfLife(q.K)-1;  // ↳ Die Haltbarkeit folgt dem echten Warenkatalog.
        Must(q is {Ok:true,Grade:1,Units:8,First:6,Last:8}&&until==6,"Radieschen bis einschließlich Tag sechs");  // ↳ Verankert beide Termine unabhängig von der Anzeige.
        for(int i=0;i<q.Units;i++){  // ↳ Genau eine Abholung ist aus dem vorhandenen Vorrat möglich.
            V.F.Bag[q.K][q.Grade]++;  // ↳ Legt jeweils ein Radieschen in den Bestand.
            V.S.Lots.Add(new(V.F.Next++,q.K,q.Grade,1,V.F.Day,until));  // ↳ Jede Charge besitzt einen eigenen Frischebeleg.
        }  // ↳ Die acht Stück sind weder verkauft noch gebunden.
        Open("village");yield return 0;if(!Ui.DealView){Hit("Liefervertrag");yield return 0;}  // ↳ Öffnet das Angebot unabhängig vom zuletzt benutzten Reiter.
        Choose("price-history",Array.IndexOf(Valley.Content.Goods.Keys.Where(Valley.Produce).ToArray(),q.K));yield return 0;  // ↳ Wählt die frische Ware im Dorfhandel.
        var first=Ui.Widget<OptionButton>("deal.first");var font=first.GetThemeFont("font");  // ↳ Liest die tatsächlich dargestellte Auswahl und ihre Schrift aus.
        Must(first.Visible&&first.Selected==2&&first.ItemCount==28&&Ui.DealRows[0].Day==4,"Drei Tage Vorlauf als Vorgabe");  // ↳ Die bisherige Frist bleibt ohne Eingriff erhalten.
        for(int i=0;i<28;i++){  // ↳ Prüft alle zulässigen Abende einzeln.
            string text=first.GetItemText(i);  // ↳ Die Meldung muss den Kalendertag statt nur der Wartezeit nennen.
            Must(text.Contains($"Erste Abholung · Tag {2+i}")&&font.GetStringSize(text,fontSize:(int)Math.Round(Botanical.BodySize*1.2)).X<=first.Size.X-36,text);  // ↳ Lässt Platz für Pfeil und Ränder bei 120 Prozent.
        }  // ↳ Ende der Beschriftungsprüfung.
        Ui.AuditPremium();var before=ValleyStore.Encode(V);decimal cash=V.F.Money;  // ↳ Vergleicht die folgenden Ansichten mit demselben Hof.
        var gaps=Ui.Widget<OptionButton>("deal.interval");  // ↳ Vergleicht die wirkliche Auswahl mit den angebotenen Abständen.
        Must(gaps.ItemCount==28&&gaps.Selected==6,"Wochenabstand bei 28 möglichen Intervallen");  // ↳ Der Normalfall bleibt eine Woche.
        Choose("deal.first",0);yield return 0;Choose("deal.interval",0);yield return 0;  // ↳ Schon morgen eine erste Abholung mit kurzer Frist anfordern.
        Must(Ui.DealRows.Select(w=>w.Day).SequenceEqual(new[]{2,3,4,5})&&Ui.DealRows[0].Evening.ExpectedPickup==8,"Täglich ab morgen");  // ↳ Die haltbare Ladung steht am ersten Abend bereit.
        Choose("deal.first",14);yield return 0;Choose("deal.interval",7);yield return 0;  // ↳ Beide neuen Bereiche unabhängig voneinander bedienen.
        Must(Ui.DealRows.Select(w=>w.Day).SequenceEqual(new[]{16,24,32,40})&&Ui.DealRows[0].Expiring==8,"Acht Tage zwischen vier Spätterminen");  // ↳ Der Hausvorrat ist vor der Abholung verdorben.
        Choose("deal.first",27);yield return 0;Choose("deal.interval",27);yield return 0;Ui.AuditPremium();  // ↳ Die äußerste Frist bleibt vor Bestätigung änderbar.
        Must(Ui.DealRows.Select(w=>w.Day).SequenceEqual(new[]{29,57,85,113})&&before.SequenceEqual(ValleyStore.Encode(V)),"Längste Terminfolge ohne Buchung");  // ↳ Kontrolliert auch die Kalenderfolge über die Jahresgrenze.
        GD.Print("OK LANGFRIST 3D · täglich ab morgen, 15 Tage Vorlauf mit acht Tagen Abstand, 28 Tage bis Tag 113, Verfall und Rückwahl");  // ↳ Prüft die Anzeige vor der folgenden echten Bestätigung.
        Choose("deal.first",4);yield return 0;Choose("deal.count",1);yield return 0;Choose("deal.interval",1);yield return 0;  // ↳ Umfang und Rhythmus nach dem Vorlauf einstellen.
        Must(first.Selected==4&&Ui.DealRows.SequenceEqual(V.DealQuote(q.K,cycle).Weeks)&&Ui.DealRows[0].Evening.ExpectedPickup==8&&  // ↳ Die acht Stück reichen am letzten gültigen Abend.
            Ui.DealRiskLine.Contains("Lücke bei Termin 2")&&Ui.DealRows[1].Day==8,"Erster Termin bleibt bei geändertem Rhythmus gedeckt");  // ↳ Erst der zweite Termin fällt aus.
        Hit("Vertrag je Abend");yield return 0;Choose("deal.first",5);yield return 0;  // ↳ Verschiebt die erste Abholung um genau einen Tag über die Frist.
        Must(Ui.DealByEvening&&Ui.DealRows[0] is {Day:7,Expiring:8,Evening:{Stock:0,Missing:8,ExpectedPickup:0}}&&  // ↳ Abgelaufene Radieschen dürfen keinen einzigen Bedarf mehr decken.
            Ui.DealRows[1].Day==9&&Ui.DealRiskLine.Contains("Lücke bei Termin 1"),"Verderb verschiebt die erste Lücke");  // ↳ Auch der Folgeabend verschiebt sich.
        Ui.AuditPremium();Hit("Vertrag Gesamtplan");yield return 0;  // ↳ Kehrt zur kumulierten Ansicht zurück.
        Must(!Ui.DealByEvening&&Ui.DealRows[1].Balance==-16&&first.Selected==5,"Zwei fehlende Lieferungen im Gesamtplan");  // ↳ Kein Stück darf aus der vorigen Wahl übernommen werden.
        Choose("deal.first",4);Hit("Liefervertrag schließen");yield return 0;  // ↳ Bestätigt absichtlich noch die vorherige Schaltfläche vor dem nächsten Bild.
        Must(V.Deal==null&&Note.Contains("Angebot hat sich geändert")&&before.SequenceEqual(ValleyStore.Encode(V)),"Veraltete Zusage ohne Buchung abgewiesen");  // ↳ Auch Geld, Zeit und Ware müssen unverändert bleiben.
        Must(first.Selected==4&&Ui.DealRows[0] is {Day:6,Expiring:0,Evening.ExpectedPickup:8},"Neue Zusage erst nach frischer Vorschau");  // ↳ Die Rückwahl macht die vorhandenen Stücke wieder nutzbar.
        Hit("Liefervertrag schließen");yield return 0;  // ↳ Erst jetzt den geprüften Vertrag annehmen.
        Must(!first.Visible&&V.Deal is {Next:6,Done:0} deal&&deal.Schedule==cycle&&deal.Price==q.Price&&V.F.Money==cash&&V.Stock==8,"Zusagen ohne vorgezogene Abholung");  // ↳ Frist und Preis bleiben fest, Zahlung und Entnahme folgen erst später.
        var saved=ValleyStore.Encode(V);LoadWorld(ValleyStore.Decode(saved));yield return 0;  // ↳ Prüft die Zusage über den regulären Ladeweg.
        Open("village");yield return 0;if(!Ui.DealView){Hit("Liefervertrag");yield return 0;}  // ↳ Zeigt den laufenden Vertrag erneut.
        Hit("Vertrag je Abend");yield return 0;Ui.AuditPremium();  // ↳ Die Abendansicht ist weiterhin lesbar und rein informativ.
        Must(!first.Visible&&!Ui.HasAction("Liefervertrag schließen")&&V.Deal is {Next:6} restored&&restored.Schedule==cycle&&  // ↳ Eine laufende Zusage darf nicht erneut verhandelbar sein.
            Ui.DealRows[0].Day==6&&Ui.DealRows[1].Day==8&&saved.SequenceEqual(ValleyStore.Encode(V)),"Feste Termine nach Laden");  // ↳ Bestätigt den unveränderten Hof mit beiden Abholabenden.
        while(V.F.Day<6)Must(V.Finish().Ok,"Bis zur vereinbarten Abholung");  // ↳ Lässt insbesondere den früheren Standardtermin verstreichen.
        Must(V.Stock==8&&V.Deal is {Next:6,Done:0}&&V.Finish().Ok&&V.Stock==0&&V.Deal is {Done:1,Next:8}&&  // ↳ Die Übergabe geschieht erst am gewählten Abend vor dem Verderb.
            V.F.Reports[^1].Log.Income.GetValueOrDefault("Lieferungen")==q.Price,"Erste Zahlung an Tag sechs");  // ↳ Vergleicht die tatsächliche Buchung mit der Preiszusage.
        Desk.Text=previous;LoadWorld(Valley.Create(263));yield return 0;  // ↳ Gibt die ursprüngliche Schriftgröße an die übrigen Proben zurück.
        GD.Print("OK ERSTTERMIN 3D · 120 % · Tag 6 gedeckt, Tag 7 verdorben · alte Zusage abgewiesen · nach Laden bezahlt und nächster Termin Tag 8");  // ↳ Bestätigt die Bedienung erst nach der echten Abholung.
    }  // ↳ Ende der Terminprobe.
    IEnumerable<int> DealCycleChecks(){  // ↳ Wählt die Laufzeit im Dorf und verfolgt die echte Abholung bis ins Buch.
        static bool Fits(OptionButton field){  // ↳ Kontrolliert jede Auswahl auch bei 120 Prozent Schriftgröße.
            int size=(int)Math.Round(Botanical.BodySize*1.2);  // ↳ Entspricht der Größenberechnung im Dorfhandel.
            var font=field.GetThemeFont("font");  // ↳ Verwendet die echte Schrift der Auswahlfelder.
            return Enumerable.Range(0,field.ItemCount).All(i=>font.GetStringSize(field.GetItemText(i),fontSize:size).X<=field.Size.X-36);  // ↳ Reserviert die beiden Innenränder sowie Ausklapppfeil und Abstand.
        }  // ↳ Ende der Breitenprüfung.
        phase="Vertragswahl";  // ↳ Ordnet mögliche Fehler dem neuen Bedienweg zu.
        foreach(bool once in new[]{true,false}){  // ↳ Vergleicht eine Abholung mit drei Terminen im Zweitagesabstand.
            LoadWorld(Valley.Create(263));yield return 0;  // ↳ Jeder Vergleich beginnt mit demselben freien Hof.
            var cycle=new DealCycle(once?1:3,once?Valley.DealEvery:2);  // ↳ Der einzelne Abend braucht keinen wählbaren Abstand.
            var q=V.DealQuote("tomato",cycle);  // ↳ Bezieht den Abnahmepreis aus dem unveränderten Markt.
            for(int i=0;i<q.Units;i++){  // ↳ Legt genau eine Lieferung für den ersten Abend bereit.
                (V.F.Free(true)>0?V.F.Bag:V.F.House)[q.K][q.Grade]++;  // ↳ Befüllt den verfügbaren Platz im Haus.
                V.S.Lots.Add(new(V.F.Next++,q.K,q.Grade,1,V.F.Day,V.F.Day+Valley.ShelfLife(q.K)-1));  // ↳ Jedes Stück erhält eine eigene Haltbarkeit.
            }  // ↳ Ende der ersten Lieferung.
            Open("village");yield return 0;Hit("Liefervertrag");yield return 0;Ui.ChartGood(q.K);yield return 0;  // ↳ Öffnet das echte Angebot.
            var count=Ui.Widget<OptionButton>("deal.count");var interval=Ui.Widget<OptionButton>("deal.interval");  // ↳ Prüft die beiden sichtbaren Auswahlfelder.
            Must(count.Visible&&interval.Visible&&count.Selected==3&&interval.Selected==6&&Ui.DealRows.Count==4,"Vorgabe vier wöchentliche Termine");  // ↳ Auch ein neuer Hof startet wie bisher.
            Must(Fits(count)&&Fits(interval)&&count.GetGlobalRect().End.X<=interval.GetGlobalRect().Position.X,"Termine und Abstände bei großer Schrift vollständig lesbar");  // ↳ Prüft die Felder vor der ersten Änderung.
            Ui.AuditPremium();Choose("deal.count",cycle.Count-1);yield return 0;  // ↳ Wählt die Abholzahl per Godot-Signal.
            if(!once){Choose("deal.interval",cycle.Every-1);yield return 0;}  // ↳ Verkürzt die Abstände auf zwei Tage.
            Must(interval.Visible!=once&&Ui.DealRows.SequenceEqual(V.DealQuote(q.K,cycle).Weeks),"Abstand nur bei mehreren Abholungen und passende Vorschau");  // ↳ Vergleicht alle sichtbaren Fristen mit dem aktuellen Angebot.
            Must(Ui.DealRiskLine.Contains(once?"Voraussichtlich gedeckt":"Lücke bei Termin 2"),"Eine einzige Lieferung gedeckt");  // ↳ Kein Vorrat deckt mehrere Abende.
            var before=ValleyStore.Encode(V);Hit("Vertrag je Abend");yield return 0;  // ↳ Bereits das Angebot zeigt die am jeweiligen Abend nutzbare Menge.
            Must(Ui.DealByEvening&&Ui.DealRows[0].Evening.ExpectedPickup==q.Units&&Ui.DealRows.Skip(1).All(w=>w.Evening.ExpectedPickup==0),  // ↳ Eine Charge reicht für die erste Abholung.
                "Abendansicht verwendet die Ware nur einmal");  // ↳ Spätere Zeilen enthalten kein bereits ausgeliefertes Stück.
            Ui.AuditPremium();Hit("Vertrag Gesamtplan");yield return 0;  // ↳ Beide Ansichten bleiben beim Wechsel ohne Buchung.
            Must(!Ui.DealByEvening&&before.SequenceEqual(ValleyStore.Encode(V)),"Unverändertes Angebot nach dem Ansichtswechsel");  // ↳ Der Entwurf bleibt bestehen.
            Ui.AuditPremium();Hit("Liefervertrag schließen");yield return 0;  // ↳ Nimmt die gewählten Termine nach der Flächenprüfung an.
            Must(!count.Visible&&!interval.Visible&&V.Deal?.Schedule==cycle,"Termine nach Abschluss fest");  // ↳ Eine bestehende Zusage ist nicht editierbar.
            LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Lädt die Zusage vor der ersten Abholung.
            while(V.F.Day<=q.First)Must(V.Finish().Ok,"Tag bis zur ersten Abholung");  // ↳ Der Hof liefert im normalen Tagesabschluss.
            var income=V.F.Reports[^1].Log.Income;  // ↳ Liest die gebuchten Einnahmen des tatsächlichen Abends.
            Must(income.GetValueOrDefault("Lieferungen")==q.Price&&income.GetValueOrDefault("Vertragsbonus")==(once?q.Bonus:0),"Bonus nur bei vollständiger Lieferung");  // ↳ Der Einzeltermin bringt den gesamten vereinbarten Bonus.
            if(once){Must(V.Deal==null,"Einmalige Zusage abgeschlossen");continue;}  // ↳ Es darf keinen zweiten Anspruch geben.
            LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Übernimmt die erste bestätigte Abholung.
            Ui.OpenOverview();yield return 0;yield return 0;Hit("Übersicht Lieferungen");yield return 0;yield return 0;  // ↳ Folgt der Warnung zum nächsten offenen Abend.
            Must(Ui.DealView&&Ui.DealRiskLine.Contains("Lücke bei Termin 2")&&Ui.DealRows.Count==2&&  // ↳ Die Nummerierung läuft nach dem Laden weiter.
                Ui.DealRows[0].Day==q.First+2&&Ui.DealRows[1].Day==q.Last,"Zwei offene Termine nach Laden");  // ↳ Auch das Ende der Zusage bleibt unverändert.
            Ui.AuditPremium();  // ↳ Kontrolliert die geöffnete Vertragsansicht.
        }  // ↳ Ende der beiden vollständigen Bedienwege.
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Ein neuer Vertrag hat am nächsten Abend genügend Ware trotz eines früheren Ausfalls.
        var offer=V.DealQuote("tomato",new(2,1));Must(V.SignDeal(offer).Ok,"Zwei aufeinanderfolgende Abende");  // ↳ Je sechs Stück sind zugesagt.
        while(V.F.Day<offer.First)Must(V.Finish().Ok,"Tag vor dem ersten Abholabend");  // ↳ Heute bleibt die erste Menge knapp.
        V.F.Seeds[offer.K]++;Must(Act(V.Order("hoe",new(0,0))),"Vertragsbeet");Drain();  // ↳ Legt die fehlende Menge als noch ausstehende Ernte an.
        Must(Act(V.Order("sow",new(0,0),offer.K)),"Tomaten säen");Drain();  // ↳ Die Ernte gehört zum gleichen Produkt.
        var bed=V.F.Tiles.Single();bed.Age=bed.Definition.Days-1;bed.Soil.Moisture=100;  // ↳ Das Beet wird frühestens am zweiten Termin reif.
        V.F.Bag[offer.K][1]+=4;  // ↳ Vier heute verfügbare Tomaten sind für sich allein zu wenig.
        for(int i=0;i<4;i++)V.S.Lots.Add(new(V.F.Next++,offer.K,1,1,V.F.Day,V.F.Day+Valley.ShelfLife(offer.K)-1));  // ↳ Jede echte Charge hält bis zum zweiten Abend.
        var state=ValleyStore.Encode(V);LoadWorld(ValleyStore.Decode(state));yield return 0;  // ↳ Beide Ansichten müssen aus dem gespeicherten Hof folgen.
        Open("village");yield return 0;if(!Ui.DealView){Hit("Liefervertrag");yield return 0;}  // ↳ Regulärer Weg über den Dorfhandel.
        Must(!Ui.DealByEvening&&Ui.DealRows[1].Balance==-6,"Gesamtplan nach Laden mit sechs fehlenden Stück");  // ↳ Im Gesamtplan bleibt die erste ausgefallene Lieferung sichtbar.
        Hit("Vertrag je Abend");yield return 0;Ui.AuditPremium();  // ↳ Der Spieler erkennt die lieferbare Folgefrist separat.
        Must(Ui.DealByEvening&&Ui.DealRows[0].Evening is {Missing:2,ExpectedPickup:0}&&Ui.DealRows[1].Evening is {Stock:4,Growing:2,Missing:0,ExpectedPickup:6},  // ↳ Nur die erste Zeile ist unvollständig.
            "Vier freie und zwei erwartete Stück reichen für den zweiten Abend");  // ↳ Der Tabellenwechsel darf keine Ware erfinden.
        Hit("Vertrag Gesamtplan");yield return 0;  // ↳ Zurück zum kumulierten Soll.
        Must(!Ui.DealByEvening&&state.SequenceEqual(ValleyStore.Encode(V)),"Beide Ansichten bleiben ohne Buchung");  // ↳ Die laufende Zusage bleibt unverändert.
        GD.Print("OK ABHOLABENDE IM SPIEL · Gesamtplan und Einzelabende vor und nach Zusage · zweite Abholung trotz Saldo −6 · Laden ohne Buchung");  // ↳ Belegt die Bedienwege des Vertragsplans.
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Die Teilmenge muss ausdrücklich vor dem Abschluss gewählt werden.
        V.F.Money=200;var request=V.DealQuote("tomato",new(2,1),true);  // ↳ Nur drei der sechs zugesagten Tomaten liegen im Haus.
        V.F.Bag[request.K][1]+=3;  // ↳ Die freie Menge hält bis zum ersten Abend.
        for(int i=0;i<3;i++)V.S.Lots.Add(new(V.F.Next++,request.K,1,1,V.F.Day,V.F.Day+Valley.ShelfLife(request.K)-1));  // ↳ Dieselben drei Stücke dürfen am Folgeabend nicht ein zweites Mal zählen.
        Open("village");yield return 0;if(!Ui.DealView){Hit("Liefervertrag");yield return 0;}  // ↳ Wieder über das normale Vertragsfenster einsteigen.
        Ui.ChartGood(request.K);yield return 0;Choose("deal.count",1);yield return 0;Choose("deal.interval",0);yield return 0;  // ↳ Zwei Termine mit einem Tag Abstand.
        var choice=Ui.Widget<OptionButton>("deal.partial");var unsigned=ValleyStore.Encode(V);  // ↳ Die Wahl erfolgt vor jeder Buchung.
        Must(choice.Visible&&choice.Selected==0&&Fits(choice)&&Ui.DealPayment.Contains("bleibt im Haus")&&Ui.DealRows[0].Evening.ExpectedPickup==0,"Nur vollständig als Vorgabe");  // ↳ Auch bei großer Schrift muss die Auswahl passen.
        Choose("deal.partial",1);yield return 0;Ui.AuditPremium();  // ↳ Die Umschaltung öffnet die einzelnen Abholabende.
        Must(Ui.DealByEvening&&Ui.DealRows[0].Evening.ExpectedPickup==3&&Ui.DealRows[1].Evening.Stock==0&&  // ↳ Der zweite Termin kann nicht auf die drei Tomaten zurückgreifen.
            Ui.DealPlanNote.Contains("Teilmenge möglich")&&Ui.DealSummary.Contains("je bis "+Euro.Show(request.Price))&&  // ↳ Die Vorschau darf weder eine Zahlung bestätigen noch die volle Rate versprechen.
            Ui.DealPayment.Contains(Euro.Show(request.Price/request.Units))&&unsigned.SequenceEqual(ValleyStore.Encode(V)),"Unverbindliche Teilmenge mit Stückpreis");  // ↳ Der angezeigte Preis gilt pro Stück.
        Choose("deal.partial",0);yield return 0;Must(Ui.DealPlanNote.Contains("Nur volle Mengen")&&Ui.DealRows[0].Evening.ExpectedPickup==0,"Rückkehr zur Vollregel");  // ↳ Die Wahl bleibt bis zur Zusage umkehrbar.
        Choose("deal.partial",1);yield return 0;Hit("Liefervertrag schließen");yield return 0;  // ↳ Erst dieser Schritt bindet die gewählte Variante.
        Must(!choice.Visible&&V.Deal is {AllowPartial:true,Rate.AllowPartial:true},"Teilabholung nach Abschluss fest");  // ↳ Eine bestehende Zusage lässt sich nicht umstellen.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Das aktive Angebot muss mit dem unterschriebenen Stückpreis zurückkehren.
        while(V.F.Day<=request.First)Must(V.Finish().Ok,"Tag bis zur Teilabholung");  // ↳ Die tatsächliche Teilmenge am ersten Termin abholen.
        var paid=3*request.Price/request.Units;var snapshot=ValleyStore.Encode(V);  // ↳ Verkaufserlös unabhängig von der Kasse berechnen.
        LoadWorld(ValleyStore.Decode(snapshot));yield return 0;Open("village");yield return 0;  // ↳ Die letzte Teilzahlung wird aus dem gespeicherten Beleg ausgewiesen.
        if(!Ui.DealView){Hit("Liefervertrag");yield return 0;}  // ↳ Die Wahl bleibt auch beim erneuten Öffnen bindend.
        Must(V.Deal is {Done:0,Missed:1,Pickups:[{Units:3}]}&&V.F.Money==200+paid-request.Penalty&&  // ↳ Nur der Teilbetrag und die einmalige Strafe verändern die Kasse.
            Ui.DealSummary.Contains("1 mit Lücke")&&Ui.DealSummary.Contains("bis "+Euro.Show(request.Price))&&  // ↳ Ein unvollständiger Termin ist von den drei fehlenden Stücken zu unterscheiden.
            Ui.DealRows.Single().Evening is {AllowPartial:true,Missing:6}&&snapshot.SequenceEqual(ValleyStore.Encode(V)),"Beleg nach Laden ohne Nachforderung");  // ↳ Der letzte Abend fordert nur die neu zugesagte Menge.
        Ui.AuditPremium();  // ↳ Auch der feste Beleg darf keine andere Bedienfläche überlagern.
        GD.Print("OK TEILABHOLUNG IM SPIEL · nur vollständig voreingestellt · Stückpreis und Rückwahl · drei von sechs übergeben · nach Laden eine Strafe, kein Nachholen");  // ↳ Belegt die tatsächliche Entscheidung und ihren Ausgang.
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Je eine volle Ladung B, A und Premium mit gleicher Haltbarkeit.
        var grades=new DealCycle(3,1);const string goods="jam";  // ↳ Die Ware bleibt über alle drei Abende haltbar.
        int portion=V.DealQuote(goods).Units;  // ↳ Der Abnehmer legt die Menge fest.
        for(int g=0;g<3;g++)for(int i=0;i<portion;i++){  // ↳ Für alle Güten denselben Umfang einlagern.
            (V.F.Free(true)>0?V.F.Bag:V.F.House)[goods][g]++;  // ↳ Die Charge gehört zum Hausbestand.
            V.S.Lots.Add(new(V.F.Next++,goods,g,1,V.F.Day,V.F.Day+Valley.ShelfLife(goods)-1));  // ↳ Jedes Stück ist einzeln belegt.
        }  // ↳ Alle drei Güten stehen bereit.
        Open("village");yield return 0;if(!Ui.DealView){Hit("Liefervertrag");yield return 0;}  // ↳ Der Weg führt über den Dorfhandel.
        Choose("price-history",Array.IndexOf(Valley.Content.Goods.Keys.Where(Valley.Produce).ToArray(),goods));yield return 0;  // ↳ Wechselt die Vertragsware im sichtbaren Feld.
        Choose("deal.count",2);yield return 0;Choose("deal.interval",0);yield return 0;  // ↳ Drei tägliche Termine.
        var field=Ui.Widget<OptionButton>("deal.grade");var draft=ValleyStore.Encode(V);  // ↳ Der Vergleich darf weder Ware noch Geld binden.
        Must(field.Visible&&Fits(field)&&field.Selected==1&&Ui.DealRiskLine.Contains("Lücke bei Termin 3"),"Vorgabe A, dritte Abholung offen");  // ↳ Auch mit großer Schrift passen alle Güten.
        Choose("deal.grade",0);yield return 0;Ui.AuditPremium();  // ↳ B öffnet den gesamten Bestand.
        Must(Ui.DealRiskLine.Contains("Voraussichtlich gedeckt")&&Ui.DealRows.Last().Balance==0,"B oder besser für drei Abende");  // ↳ Jedes Stück zählt genau einmal.
        Choose("deal.grade",2);yield return 0;Ui.AuditPremium();  // ↳ Premium lässt zwei weitere Abende offen.
        var high=V.DealQuote(goods,grades,grade:2);string math=$"{portion} × {Euro.Show(high.Rate!.Unit)} = {Euro.Show(high.Price)}";  // ↳ Die sichtbare Rechnung entspricht dem Angebot.
        Must(Ui.DealUnitLine==math&&Ui.DealRiskLine.Contains("Lücke bei Termin 2")&&Ui.DealRows.SequenceEqual(high.Weeks),"Premium mit Preis und erster Lücke");  // ↳ Die vorherige Auswahl darf nicht im Zwischenspeicher bleiben.
        Hit("Marktverlauf für Güte A");yield return 0;Must(!field.Visible&&Ui.DealUnitLine=="","Marktverlauf getrennt von der Gütewahl");  // ↳ Die Historie zeigt weiterhin A.
        Hit("Vertragspreis");yield return 0;Must(field.Selected==2&&Ui.DealUnitLine==math&&draft.SequenceEqual(ValleyStore.Encode(V)),"Unverbindliche Rückkehr zur Preisgrundlage");  // ↳ Kein Preiswechsel durch den Vergleich.
        Hit("Liefervertrag schließen");yield return 0;Must(!field.Visible&&V.Deal?.Grade==2,"Premium nach Zusage gebunden");  // ↳ Die Wahl ist jetzt gesperrt.
        while(V.F.Day<=high.First)Must(V.Finish().Ok,"Premium abholen");  // ↳ Erster Termin mit vollständiger Menge.
        var saved=ValleyStore.Encode(V);LoadWorld(ValleyStore.Decode(saved));yield return 0;  // ↳ Tagespreis darf den Festpreis nicht ersetzen.
        Ui.OpenOverview();yield return 0;yield return 0;Hit("Übersicht Lieferungen");yield return 0;yield return 0;  // ↳ Aus der Betriebsübersicht zur ersten offenen Lücke.
        Must(Ui.DealView&&!field.Visible&&Ui.DealUnitLine==math&&Ui.DealRiskLine.Contains("Lücke bei Termin 2")&&  // ↳ Der Abschluss bleibt in Anzeige und Auswahl bindend.
            V.Deal is {Grade:2,Done:1}&&V.DealStock(goods,0)==2*portion&&V.DealStock(goods,2)==0&&saved.SequenceEqual(ValleyStore.Encode(V)),"Mindestgüte und Restmenge nach Laden");  // ↳ Minderware bleibt frei.
        Ui.AuditPremium();  // ↳ Prüft die Beschriftung der laufenden Zusage.
        GD.Print("OK MINDESTGÜTE IM SPIEL · B vollständig, A Lücke 3, Premium Lücke 2 · Preisvergleich, Abholung und Sprung nach Laden");  // ↳ Marker der sichtbaren Auswahl.
        GD.Print("OK VERTRAGSWAHL IM SPIEL · vier Wochen voreingestellt · Einzelabholung mit Bonus · drei Termine alle zwei Tage · nach Laden zur Lücke bei Termin 2");  // ↳ Dokumentiert die geprüften Auswahlwege.
    }  // ↳ Ende der Vertragswahlprobe.
    IEnumerable<int> RepaymentChecks(){  // ↳ Vergleicht identische Schulden und die Rückkehr zur Kreditfähigkeit mit und ohne Verfahren.
        foreach(bool procedure in new[]{false,true}){  // ↳ Steuert die Schleife mit bool procedure in new[]{false,true})
            LoadWorld(Valley.Create(263));yield return 0;  // ↳ Öffnet den Testhof mit seinem tatsächlichen Spielstand.
            Open("ledger");yield return 0;  // ↳ Ruft Open auf.
            Hit("Hofkasse");yield return 0;Hit("Normal");yield return 0;  // ↳ Wählt „Hofkasse“ und lässt die Ansicht aktualisieren.
            Ui.Widget<CheckButton>("credit.aid").ButtonPressed=false;yield return 0;  // ↳ Ergänzt RepaymentChecks um Ui.Widget<CheckButton>("credit.aid")…
            Ui.Widget<CheckButton>("credit.crisis").ButtonPressed=procedure;yield return 0;  // ↳ Ergänzt RepaymentChecks um Ui.Widget<CheckButton>("credit.crisi…
            var hint=Ui.RepaymentExample(V.Bank);  // ↳ Ermittelt hint für RepaymentChecks.
            Must(hint.Rate.Contains(Euro.Show(12.75m))&&hint.Rate.Contains("Tag 8")&&hint.Result.Contains("weder")&&  // ↳ Prüft „weder“.
                hint.Result.Contains("Tag 15")==procedure&&V.Bank.Rules.Risk==CreditRisk.Off&&V.F.Money==32,"Vergleich bleibt ein Beispiel bis zur Bestätigung");  // ↳ Ruft hint.Result.Contains auf.
            Hit("Regeln speichern");yield return 0;Open("");yield return 0;  // ↳ Wählt „Regeln speichern“ und lässt die Ansicht aktualisieren.
            Must(!V.Bank.Rules.Aid&&V.Bank.Rules.Insolvency==procedure&&!V.Bank.Rules.Closure,"Regeln getrennt übernommen");  // ↳ Prüft „Regeln getrennt übernommen“.
            Must(V.AcceptFinance(V.FinancePlan(CreditAction.Borrow,25,2)).Ok,"Gleicher Vertrag");  // ↳ Prüft „Gleicher Vertrag“.
            var creditState=ValleyStore.Encode(V);  // ↳ Sichert die Bücher direkt nach Auszahlung und vor dem ersten Bau.
            Open("ledger");yield return 0;Hit("Betrieb");yield return 0;Hit("Bilanz");yield return 0;  // ↳ Prüft die echte Navigation zur Kennzahl.
            Must(Ui.EnterpriseEquity=="71,3 %"&&creditState.SequenceEqual(ValleyStore.Encode(V)),"62 € Eigenkapital bei 87 € Vermögen ohne Zusatzbuchung");  // ↳ Der Kredit erhöht das Vermögen und bleibt eine Schuld.
            Open("");yield return 0;  // ↳ Setzt die Bauprobe mit unveränderten Konten fort.
            for(int i=0;i<4;i++)Must(V.Build("lamp",new(i+2,4)).Ok,"Hofleuchte");  // ↳ Steuert die Schleife mit int…
            Must(V.F.Money==1&&!V.FinancePlan(CreditAction.Defer).Ok&&!V.FinancePlan(CreditAction.Extend).Ok,"Keine der beiden Hilfen verfügbar");  // ↳ Prüft „Keine der beiden Hilfen verfügbar“.
            while(V.F.Day<15)Must(V.Finish().Ok,"Tagesabschluss bis zum Ende der Schonfrist");  // ↳ Steuert die Schleife mit V.F.Day<15)Must(V.Finish().Ok,"Tagesabschluss…
            Must(V.Bank.Cases==0&&V.Bank.Loan?.Balance==25.25m,"Gleiche Ausgangsschuld vor dem Stichtag");  // ↳ Prüft „Gleiche Ausgangsschuld vor dem Stichtag“.
            LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Öffnet den Testhof mit seinem tatsächlichen Spielstand.
            Must(V.Finish().Ok&&V.Bank.Cases==(procedure?1:0)&&V.Bank.Loan?.Crisis==(procedure?15:0)&&V.F.Money==1,"Nur die Verfahrensoption eröffnet eine Sanierung");  // ↳ Prüft „Nur die Verfahrensoption eröffnet eine Sanierung“.
            foreach(var lamp in V.S.Sites.Where(s=>s.Kind=="lamp"&&s.Owner==0).ToArray())  // ↳ Steuert die Schleife mit var lamp in…
                Must(V.SellParts(V.Buyback(lamp.Id)).Ok,"Rückkauf der Leuchte");  // ↳ Prüft „Rückkauf der Leuchte“.
            var close=V.FinancePlan(CreditAction.Settle);  // ↳ Ermittelt close für RepaymentChecks.
            Must(V.AcceptFinance(close).Ok&&!V.AcceptFinance(close).Ok&&V.F.Money==9.35m&&V.Bank.Funds==200.25m,"Genau eine Tilgung und gleiche Endstände");  // ↳ Prüft „Genau eine Tilgung und gleiche Endstände“.
            LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Öffnet den Testhof mit seinem tatsächlichen Spielstand.
            int again=procedure?44:17;  // ↳ Setzt again auf procedure?44:17;
            Must(V.Bank.NextApplication==again&&!V.FarmClosed&&V.Bank.Loan==null,"Sperrfrist nach Tilgung");  // ↳ Prüft „Sperrfrist nach Tilgung“.
            while(V.F.Day<again){  // ↳ Steuert die Schleife mit V.F.Day<again)
                Must(!V.FinancePlan(CreditAction.Borrow,5,2).Ok&&V.Finish().Ok,"Sperrfrist bis zum letzten Tag");  // ↳ Prüft „Sperrfrist bis zum letzten Tag“.
            }  // ↳ Ende von RepaymentChecks
            Must(V.FinancePlan(CreditAction.Borrow,5,2).Ok,"Erneut kreditfähig");  // ↳ Prüft „Erneut kreditfähig“.
        }  // ↳ Ende von RepaymentChecks
        GD.Print("OK REGELVERGLEICH · zwei Höfe ohne Aufschub, je 25 € und vier Lampen, Verfahren nur am zweiten Hof, je 9,35 € übrig, neuer Antrag an Tag 17 oder 44");  // ↳ Protokolliert den bestandenen Abschnitt der Spielprobe.
    }  // ↳ Ende von RepaymentChecks
    IEnumerable<int> EnterpriseChecks(){  // ↳ Definiert EnterpriseChecks mit Rückgabetyp IEnumerable<int>
        phase="Betrieb";  // ↳ Setzt phase auf "Betrieb"
        var primary=Store;int slot=Slot;Store=new(System.IO.Path.Combine(QaDir,"betrieb"));  // ↳ Initialisiert primary mit Store
        LoadWorld(Valley.Create(263));Open("");yield return 0;  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        byte[] untouched=ValleyStore.Encode(V);  // ↳ Initialisiert untouched mit ValleyStore.Encode(V)
        string[] spans=["Heute","7 Tage","28 Tage",Valley.BookWindow+" Tage"];  // ↳ Initialisiert spans mit ["Heute","7 Tage","28 Tage",Valley…
        void Page(string name,int tab){  // ↳ Definiert die lokale Funktion Page
            Hit(name);Must(Panel=="ledger"&&Ui.EnterpriseView.Tab==tab,"Seite "+name);  // ↳ Ruft Hit mit name auf
        }  // ↳ Ende von Page
        void Balanced(string when){  // ↳ Definiert die lokale Funktion Balanced
            var b=V.Balance();  // ↳ Initialisiert b mit V.Balance()
            Must(b.Unexplained==0&&b.Equity==b.Opening+b.Earned&&b.Total==b.Cash+b.Supplies+b.Growing+b.Goods+b.Assets,"Bilanz "+when);  // ↳ Prüft b.Unexplained==0&&b.Equity==b…
            foreach(int days in new[]{1,7,Valley.BookWindow}){  // ↳ Verarbeitet jedes days aus new[]{1,7,Valley.BookWindow}
                var e=V.Earnings(days);  // ↳ Initialisiert e mit V.Earnings(days)
                Must(e.CashChange==e.Result+e.Depreciation+e.Disposal-e.Invested-e.StockChange+e.Funding,$"Kassenbrücke {days} Tage "+when);  // ↳ Prüft e.CashChange==e.Result+e…
            }  // ↳ Ende von Schleife über new[]{1,7,Valley.BookWindow}
        }  // ↳ Ende von Balanced
        string Statements()=>System.Text.Json.JsonSerializer.Serialize(new object[]{  // ↳ Definiert die lokale Funktion Statements
            V.ProductResults(),V.ProductResults(7),V.Earnings(1),V.Earnings(7),V.Balance(),V.AssetRegister(),V.SaleNotes(),V.SupplyCosts(),V.GrowingCosts(),  // ↳ Ruft V.ProductResults auf
            V.Forecast(),V.ForecastHistory,V.ForecastChecks(),V.WeekChecks()},Data.Json);  // ↳ Ruft V.Forecast auf
        // The forecast page lists the week of the core, every sentence and every compared evening.
        void Outlook(string when){  // ↳ Definiert die lokale Funktion Outlook
            var f=V.Forecast();  // ↳ Initialisiert f mit V.Forecast()
            Must(Ui.EnterpriseView.Tab==4&&Ui.ForecastView.Days==f.Days.Count&&Ui.ForecastView.Sentences==V.ExplainForecast(f).Count&&  // ↳ Prüft Ui.EnterpriseView.Tab==4&&Ui…
                Ui.ForecastView.Checks==V.ForecastChecks().Count,"Prognoseseite "+when);  // ↳ Verknüpft die Teilausdrücke mit ==
        }  // ↳ Ende von Outlook

        // The ledger leads to the Betrieb pages and back. A new farm shows its opening balance.
        Open("ledger");yield return 0;  // ↳ Ruft Open mit "ledger" auf
        Must(Ui.HasAction("Zeitvergleich")&&Ui.HasAction("Heute Nacht")&&Ui.HasAction("Hofkasse")&&Ui.HasAction("Hofchronik"),"Hofbuch behält seine Ansichten");  // ↳ Prüft „Hofbuch behält seine Ansichten“
        int controls=Ui.AuditPremium();Shot("betrieb-hofbuch");  // ↳ Initialisiert controls mit Ui.AuditPremium()
        Hit("Betrieb");yield return 0;  // ↳ Löst „Betrieb“ im Test aus
        Must(Panel=="ledger"&&Frozen&&Ui.EnterpriseView is {Tab:0,Span:7,Rows:0,Product:""}&&spans.All(s=>Ui.HasAction("Betrieb "+s)),"Leere Produktseite mit vier Zeiträumen");  // ↳ Prüft „Leere Produktseite mit vier Zeiträumen“
        controls+=Ui.AuditPremium();Shot("betrieb-leer");  // ↳ Ergänzt controls um Ui.AuditPremium()
        Page("Ergebnis",1);yield return 0;controls+=Ui.AuditPremium();  // ↳ Ruft Page auf
        Must(Ui.EnterpriseArea=="Ergebnis je m² · 576 m² Hoffläche · 0,00 €","Neuer Hof mit belegtem Nullergebnis");  // ↳ Ein leerer Hof hat bereits eine eigene Parzelle.
        Page("Bilanz",2);yield return 0;controls+=Ui.AuditPremium();Shot("betrieb-eroeffnung");  // ↳ Ruft Page auf
        var open=V.Balance();  // ↳ Initialisiert open mit V.Balance()
        decimal seeds=V.SupplyCosts().Sum(x=>x.Amount);  // ↳ Initialisiert seeds mit die Summe für V.SupplyCosts()
        Must(open is {Cash:32,Growing:0,Goods:0,Debt:0,Earned:0,Unexplained:0,Since:1}&&seeds==30&&open.Supplies==seeds&&open.Equity==62,"Eröffnungsbilanz");  // ↳ Prüft „Eröffnungsbilanz“
        Must(Ui.EnterpriseEquity=="100 %","Neuer Hof ohne Kredit");  // ↳ Zu Beginn ist das gesamte ausgewiesene Vermögen eigenfinanziert.
        Page("Anlagen",3);yield return 0;controls+=Ui.AuditPremium();  // ↳ Ruft Page auf
        Must(Ui.EnterpriseView.Rows==0,"Noch keine Anlagen");  // ↳ Prüft „Noch keine Anlagen“
        Page("Prognose",4);yield return 0;controls+=Ui.AuditPremium();Shot("betrieb-prognose-leer");  // ↳ Ruft Page auf
        Outlook("des leeren Hofs");  // ↳ Ruft Outlook mit "des leeren Hofs" auf
        Must(V.Forecast() is {Cash:32,Fixed:0,Units:0,Low:32,High:32,Short:null}&&Ui.ForecastView.Checks==0,"Leerer Hof ohne Zahlungen und Ernte");  // ↳ Prüft „Leerer Hof ohne Zahlungen und Ernte“
        KeyPress(Key.F1);yield return 0;  // ↳ Ruft KeyPress mit Key.F1 auf
        Must(Ui.Explaining&&Ui.GuideTopic=="enterprise","Kontexthilfe des Betriebs");Ui.AuditSheet();Shot("betrieb-hilfe");  // ↳ Prüft „Kontexthilfe des Betriebs“
        KeyPress(Key.Escape);yield return 0;  // ↳ Ruft KeyPress mit Key.Escape auf
        Hit("Hofkasse");yield return 0;  // ↳ Löst „Hofkasse“ im Test aus
        Must(Ui.RoleOf("Kassenstand")==FaceRole.Tab&&!Ui.HasAction("Kühlkosten"),"Hofkasse mit eigenem Kassenreiter");  // ↳ Prüft den Wechsel aus der Betriebsrechnung.
        Hit("Kassenstand");yield return 0;controls+=Ui.AuditPremium();  // ↳ Öffnet die Nachtkosten über ihren eigenen Reiter.
        Must(Panel=="ledger"&&Ui.HasAction("Kühlkosten")&&!Ui.HasAction("Anlagen"),"Weg zur Hofkasse");  // ↳ Prüft „Weg zur Hofkasse“
        Hit("Zum Hofbuch");yield return 0;Hit("Betrieb");yield return 0;  // ↳ Löst „Zum Hofbuch“ im Test aus
        Hit("Zeitvergleich");yield return 0;  // ↳ Löst „Zeitvergleich“ im Test aus
        Must(Panel=="ledger"&&Ui.HasAction("Tagesbuch")&&!Ui.HasAction("Anlagen"),"Weg zum Zeitvergleich");  // ↳ Prüft „Weg zum Zeitvergleich“
        Hit("Tagesbuch");yield return 0;Hit("Betrieb");yield return 0;  // ↳ Löst „Tagesbuch“ im Test aus
        Hit("Zum Hofbuch");yield return 0;  // ↳ Löst „Zum Hofbuch“ im Test aus
        Must(Panel=="ledger"&&Ui.HasAction("Betrieb")&&!Ui.HasAction("Betrieb Heute"),"Zurück im Tagesbuch");  // ↳ Prüft „Zurück im Tagesbuch“
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        Ui.Explain("enterprise");yield return 0;Hit("Folgen prüfen");yield return 0;Hit("Entscheidung öffnen");yield return 0;  // ↳ Ruft Ui.Explain mit "enterprise" auf
        Must(Panel=="ledger"&&Ui.EnterpriseView.Tab==0&&Ui.HasAction("Betrieb Heute"),"Hofrat führt zum Betrieb");  // ↳ Prüft „Hofrat führt zum Betrieb“
        (string Hit,int Tab)[] finds=[("Deckungsbeitrag",0),("Ergebnisrechnung",1),("Bilanz",2),("Anlagen und Abschreibung",3),("Kassenprognose",4)];  // ↳ Initialisiert finds mit [("Deckungsbeitrag",0),("Ergebnisrechnung"…
        foreach(var (word,tab) in finds){  // ↳ Setzt EnterpriseChecks fort
            Open("find");yield return 0;  // ↳ Ruft Open mit "find" auf
            var global=Ui.Widget<LineEdit>("global");  // ↳ Initialisiert global mit Ui.Widget<LineEdit>("global")
            global.GrabFocus();global.Text=word;global.EmitSignal(LineEdit.SignalName.TextChanged,global.Text);yield return 0;  // ↳ Ruft global.GrabFocus auf
            Hit("Treffer "+word);yield return 0;  // ↳ Ruft Hit mit "Treffer "+word auf
            Must(Panel=="ledger"&&Ui.EnterpriseView.Tab==tab,"Hofsuche führt zu "+word);  // ↳ Prüft Panel=="ledger"&&Ui…
        }  // ↳ Ende von EnterpriseChecks
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        Must(ValleyStore.Encode(V).SequenceEqual(untouched),"Lesen ändert den Hof nicht");  // ↳ Prüft „Lesen ändert den Hof nicht“
        GD.Print("OK KOSTENRECHNUNG FENSTER · Hofbuch, Hofrat, Hofsuche und Kontexthilfe führen hinein · 5 Seiten, 4 Zeiträume, Wege zu Hofkasse und Zeitvergleich · Eröffnungsbilanz ",  // ↳ Gibt "OK KOSTENRECHNUNG FENSTER ·… aus
            Euro.Show(open.Equity)," aus ",Euro.Show(open.Cash)," Kasse und ",Euro.Show(seeds)," Saatgut · ",controls," Bedienflächen ohne Überlagerung · unveränderter Hof");  // ↳ Übergibt Euro.Show(open.Equity)

        // Purchase. One radish seed at the counter and compost from the garden centre become supplies, not costs.
        phase="Betrieb Einkauf";  // ↳ Setzt phase auf "Betrieb Einkauf"
        Must(Act(V.Buy("radish")),"Saatkauf");  // ↳ Prüft „Saatkauf“
        var basket=V.QuoteBasket([new("compost",1)]);  // ↳ Initialisiert basket mit V.QuoteBasket([new("compost",1)])
        Must(Act(V.Checkout(basket)),"Kasse im Fachmarkt");  // ↳ Prüft „Kasse im Fachmarkt“
        Must(Act(V.CollectGoods()),"Abholung");Drain();  // ↳ Prüft „Abholung“
        decimal seed=Valley.Content.Goods["radish"].Seed,bought=seed+basket.Cost;  // ↳ Legt seed, bought vom Typ decimal an
        var stocked=V.Balance();  // ↳ Initialisiert stocked mit V.Balance()
        Must(stocked.Cash==32-bought&&stocked.Supplies==seeds+bought&&stocked.Earned==0&&V.Earnings(1) is {Result:0,Running.Length:0}&&  // ↳ Prüft „Einkauf ist Vorrat und noch kein Aufwand“
            stocked.Equity==open.Equity,"Einkauf ist Vorrat und noch kein Aufwand");  // ↳ Verknüpft die Teilausdrücke mit ==
        Balanced("nach dem Einkauf");  // ↳ Ruft Balanced mit "nach dem Einkauf" auf

        // Growing. Seed and compost move from the supplies onto the beds.
        phase="Betrieb Anbau";  // ↳ Setzt phase auf "Betrieb Anbau"
        Cell[] beds=[new(0,0),new(-2,0),new(-4,0)];  // ↳ Initialisiert beds mit [new(0,0),new(-2,0),new(-4,0)]
        foreach(var p in beds){  // ↳ Verarbeitet jedes p aus beds
            Must(Act(V.Order("hoe",p)),"Beet");Drain();  // ↳ Prüft „Beet“
            Must(Act(V.Order("sow",p,"radish")),"Saat");Drain();  // ↳ Prüft „Saat“
            if(!V.Game.Wet(V.F.Find(V.At(p)!.Id)!)){Must(Act(V.Order("water",p)),"Gießen");Drain();}  // ↳ Führt den Zweig aus, wenn !V.Game.Wet(V.F.Find(V.At(p)!.Id)!)
        }  // ↳ Ende von Schleife über beds
        Must(Act(V.Order("feed",beds[0])),"Düngen");Drain();  // ↳ Prüft „Düngen“
        decimal growing=3*seed+basket.Cost;  // ↳ Initialisiert growing mit 3*seed+basket.Cost
        var sown=V.Balance();  // ↳ Initialisiert sown mit V.Balance()
        Must(sown.Growing==growing&&sown.Supplies==seeds+bought-growing&&sown.Earned==0&&sown.Equity==open.Equity&&  // ↳ Prüft „Saat und Kompost liegen auf den Beeten“
            V.GrowingCosts().Single()==new AmountLine("Radieschen",growing),"Saat und Kompost liegen auf den Beeten");  // ↳ Verknüpft die Teilausdrücke mit ==
        Open("ledger");yield return 0;Hit("Betrieb");yield return 0;Page("Bilanz",2);yield return 0;Ui.AuditPremium();Shot("betrieb-anbau");  // ↳ Ruft Open mit "ledger" auf
        // The forecast names the earliest harvest of the three beds at today's market price and their cost so far.
        Page("Prognose",4);yield return 0;Ui.AuditPremium();Shot("betrieb-prognose-anbau");  // ↳ Ruft Page auf
        Outlook("nach der Aussaat");  // ↳ Ruft Outlook mit "nach der Aussaat" auf
        var ahead=V.Forecast();  // ↳ Initialisiert ahead mit V.Forecast()
        int sowDay=V.F.Day;  // ↳ Initialisiert sowDay mit V.F.Day
        Must(ahead.Beds==3&&ahead.Units>=3&&ahead.Harvest>0&&ahead.HarvestCost==growing&&ahead.Fixed==0&&ahead.Low==V.F.Money&&ahead.High==V.F.Money+ahead.Harvest&&  // ↳ Prüft „Prognose der drei Beete“
            ahead.Days.Single(d=>d.Beds>0).Day==sowDay+Valley.Content.Goods["radish"].Days,"Prognose der drei Beete");  // ↳ Verknüpft die Teilausdrücke mit ==
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        for(int i=0;i<6&&!V.F.Tiles.All(t=>t.Ready);i++){  // ↳ Wiederholt den Schritt, solange i<6&&!V.F.Tiles.All(t=>t.Ready)
            foreach(var p in beds)  // ↳ Verarbeitet jedes p aus beds
                if(V.F.Find(V.At(p)!.Id) is {Ready:false} bed&&!V.Game.Wet(bed)){Must(Act(V.Order("water",p)),"Gießen");Drain();}  // ↳ Führt den Zweig aus, wenn V.F.Find(V.At(p)!.Id) is {Ready:false}…
            var night=V.Finish();Must(night.Ok,night.Message);ObserveHof();  // ↳ Initialisiert night mit V.Finish()
            Balanced("in der Nacht zu Tag "+V.F.Day);  // ↳ Ruft Balanced auf
        }  // ↳ Ende von Zählschleife
        Must(V.F.Tiles.Count==3&&V.F.Tiles.All(t=>t.Ready),"Beete werden reif");  // ↳ Prüft „Beete werden reif“
        var beforeCrew=ValleyStore.Encode(V);  // ↳ Den ursprünglichen Verkaufsvergleich nach der Lohnprobe mit denselben reifen Beeten fortsetzen.
        Must(V.Engage("enno",Contract.Aushilfe).Ok&&V.SetDuties("enno",0,false).Ok&&V.BookShift("enno",V.F.Day,300,120).Ok,"Nur Ernte durch Enno");  // ↳ Zwei Ernten werden gemeinsam zum Haus getragen.
        V.Advance(1);var paidShift=V.Payroll.Single().Amount;  // ↳ Die einmalige Zahlung für die angetretene Schicht feststellen.
        foreach(var pos in beds.Take(2))Must(V.AssignStaff("enno","harvest",V.At(pos)!.Id).Ok,"Gemeinsame Ernte");  // ↳ Das dritte Beet bleibt unverändert.
        V.Advance(60);ObserveHof();  // ↳ Den vollständigen Weg bis zur Ablieferung abwarten.
        decimal storedPay=paidShift-V.Earnings(1).IdleLabour;  // ↳ Den Lohnanteil unabhängig vom Lager über den noch ungenutzten Schichtbetrag ermitteln.
        decimal storedCost=2*seed+basket.Cost+storedPay;  // ↳ Nur das erste der beiden Beete trägt Kompostkosten.
        Must(storedPay>0&&V.Employee("enno")!.Load==null&&V.ProductResultOf("radish",1) is {Wage:0,Sold:0} crop&&crop.StoredLabour==storedPay&&crop.StoredCost==storedCost,"Arbeitslohn in zwei Ernten ohne Verkauf");  // ↳ Gebundene Arbeit ist kein Verkaufslohn.
        Balanced("nach Sammelernte");  // ↳ Keine zweite Belastung beim Verteilen des Lohns.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Open("");yield return 0;  // ↳ Die beiden Chargen aus dem Spielstand übernehmen.
        var afterCrew=ValleyStore.Encode(V);  // ↳ Ein Wechsel des Zeitraums darf keinen Buchungssatz auslösen.
        Open("ledger");yield return 0;Hit("Betrieb");yield return 0;Hit("Warum Radieschen");yield return 0;  // ↳ Den regulären Produktbericht lesen.
        string labour=$"Bestand heute · {Euro.Show(storedCost)} Kosten, davon {Euro.Show(storedPay)} Arbeitslohn";  // ↳ Die tatsächlich sichtbaren Beträge mit der Zahlung vergleichen.
        Must(Ui.EnterpriseStoredPay==labour,"Herstelllohn im Wochenbericht");Ui.AuditPremium();  // ↳ Die Lohnzeile auch nach dem Laden prüfen.
        Hit("Betrieb Heute");yield return 0;  // ↳ Der Filter gilt nur für Bewegungen, der Bestand bleibt gleich.
        Must(Ui.EnterpriseStoredPay==labour&&afterCrew.SequenceEqual(ValleyStore.Encode(V)),"Arbeitslohn bleibt beim Zeitraumwechsel unverändert");  // ↳ Die Anzeige bleibt rein lesend.
        GD.Print("OK SAMMELLOHN 3D · zwei Ernten, ein Schichtlohn, Laden und Zeitraumwechsel · ",labour);  // ↳ Den ermittelten Betrag für den Nachweis nennen.
        Open("");LoadWorld(ValleyStore.Decode(beforeCrew));yield return 0;  // ↳ Dieselben drei reifen Beete vor dem Verkauf verwenden.
        Must(V.Order("harvest",beds[0]).Ok,"Ware für Miras Nachtverkauf");Drain();  // ↳ Hier erntet die Spielfigur allein.
        var lateLot=V.S.Lots.Single(l=>l.K=="radish");Must(V.Hire().Ok,"Verkaufsschicht vor Mitternacht");  // ↳ Nur ein bezahlter Dienst.
        V.F.Minutes=1439;var lateOffer=V.Offer(V.Market.Id,lateLot.K,lateLot.Q,1,true)!;  // ↳ Der Weg ist länger als eine Spielminute.
        Must(V.Ship(lateOffer).Ok,"Marktauftrag vor Mitternacht");V.Advance(1/Valley.ClockRate);  // ↳ Die Vergabe selbst bringt noch kein Geld.
        Must(V.Selling&&!V.Shift,"Verkauf nach Dienstende noch unterwegs");  // ↳ Der folgende Tag hat noch keine bezahlte Schicht.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;Drain();  // ↳ Erst nach dem Laden beim Käufer ankommen.
        Open("ledger");yield return 0;Hit("Betrieb");yield return 0;Hit("Betrieb Heute");yield return 0;  // ↳ Die Anzeige des tatsächlichen Verkaufstags aufrufen.
        Must(Ui.EnterpriseView is {Tab:0,Span:1,Product:"radish"}&&V.ProductResultOf("radish",1) is {Wage:0} soldToday&&soldToday.Revenue==lateOffer.Price,"Heute nur Verkauf");  // ↳ Der Kaufpreis trifft am Morgen ein.
        Hit("Betrieb 7 Tage");yield return 0;Ui.AuditPremium();  // ↳ Der größere Zeitraum enthält auch die bezahlte Schicht.
        Must(Ui.EnterpriseView is {Span:7,Product:"radish"}&&V.ProductResultOf("radish",7) is {Wage:18m} lateWeek&&lateWeek.Revenue==lateOffer.Price&&Ui.EnterpriseView.Reasons==V.ExplainProduct("radish",7).Count,"Schichtlohn im Wochenvergleich");  // ↳ Die Produktseite verwendet die ursprünglichen 18 Euro genau einmal.
        Balanced("nach dem Verkauf über Mitternacht");  // ↳ Die Umbuchung darf keine zusätzliche Ausgabe auslösen.
        GD.Print("OK NACHTVERKAUF 3D · unterwegs geladen, Tagesumsatz ohne neuen Lohn, Woche mit genau 18 Euro Verkaufslohn");  // ↳ Die Bedienung im Hofbuch festhalten.
        Open("");LoadWorld(ValleyStore.Decode(beforeCrew));yield return 0;  // ↳ Mit der bisherigen Handernte und allen Verkaufskontrollen fortfahren.
        foreach(var p in beds){Must(Act(V.Order("harvest",p)),"Ernte");Drain();}  // ↳ Verarbeitet jedes p aus beds
        var lots=V.S.Lots.Where(l=>l.K=="radish").OrderBy(l=>l.Id).ToArray();  // ↳ Initialisiert lots mit ein Array aus V.S.Lots.Where(l=>l.K=="radish").OrderBy(l…
        var reaped=V.Balance();  // ↳ Initialisiert reaped mit V.Balance()
        Must(lots.Length==3&&reaped.Growing==0&&reaped.Goods==growing&&lots.Sum(V.CostOf)==growing&&V.CostOf(lots[0])==seed+basket.Cost&&  // ↳ Prüft „Ernte trägt Saat und Kompost als Herstellkosten“
            V.ProductResultOf("radish") is {Sold:0,Stored:>0} stored&&stored.StoredCost==growing,"Ernte trägt Saat und Kompost als Herstellkosten");  // ↳ Ruft V.ProductResultOf mit "radish" auf
        Open("ledger");yield return 0;Hit("Betrieb");yield return 0;  // ↳ Ruft die Produktauswertung vor dem ersten Verkauf auf.
        Must(Ui.EnterpriseSpoilage=="Verderb nicht berechenbar","Lagerware ohne Abgang");  // ↳ Reiner Lagerbestand liefert keine Quote.
        Open("");yield return 0;  // ↳ Kehrt ohne Buchung zur Ernte zurück.
        int harvestDay=V.F.Day;  // ↳ Initialisiert harvestDay mit V.F.Day

        // Sale by hand. Two lots go to the market on the day of the harvest, the fed one stays in the store.
        phase="Betrieb Verkauf";  // ↳ Setzt phase auf "Betrieb Verkauf"
        decimal own=0,ownCost=0;int ownUnits=0;  // ↳ Legt own, ownCost vom Typ decimal an
        foreach(var lot in lots.Skip(1)){  // ↳ Verarbeitet jedes lot aus lots.Skip(1)
            if(V.Offer(V.Market.Id,lot.K,lot.Q,lot.N) is not {} offer||offer.Units!=lot.N)throw new InvalidOperationException(phase+" · kein Marktangebot");  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls V.Offer(V.Market.Id,lot.K,lot.Q,lot.N)…
            ownCost+=V.CostOf(lot);ownUnits+=lot.N;  // ↳ Ergänzt ownCost um V.CostOf(lot)
            Must(Act(V.Ship(offer)),"Verkauf");Drain();ObserveHof();own+=offer.Price;  // ↳ Prüft „Verkauf“
        }  // ↳ Ende von Schleife über lots.Skip(1)
        var byHand=V.ProductResultOf("radish",1)!;  // ↳ Initialisiert byHand mit V.ProductResultOf("radish",1)!
        Must(byHand.Sold==ownUnits&&byHand.Revenue==own&&byHand.Cost==ownCost&&byHand.Wage==0&&byHand.Margin==own-ownCost&&byHand.Margin>0&&  // ↳ Prüft „Deckungsbeitrag der eigenen Verkäufe“
            byHand.Stored==lots[0].N&&byHand.StoredCost==seed+basket.Cost&&V.ExplainProduct("radish",1)[0].Contains("bringt Gewinn"),"Deckungsbeitrag der eigenen Verkäufe");  // ↳ Verknüpft die Teilausdrücke mit ==
        Open("ledger");yield return 0;Hit("Betrieb");yield return 0;  // ↳ Ruft Open mit "ledger" auf
        Must(Ui.EnterpriseView is {Tab:0,Span:7,Rows:1,Product:"radish"}&&Ui.HasAction("Warum Radieschen")&&  // ↳ Prüft „Produktseite nennt jeden Grund“
            Ui.EnterpriseView.Reasons==V.ExplainProduct("radish",7).Count,"Produktseite nennt jeden Grund");  // ↳ Verknüpft die Teilausdrücke mit ==
        Must(Ui.EnterpriseSpoilage==$"Verdorben 0 von {ownUnits} · 0 %","Rest im Lager zählt nicht als Verkauf");  // ↳ Nur die zwei verkauften Chargen zählen zur Bezugsmenge.
        Ui.AuditPremium();Shot("betrieb-gewinn");  // ↳ Ruft Ui.AuditPremium auf
        var beforeArea=ValleyStore.Encode(V);  // ↳ Hält den Zustand nach dem zweiten Verkauf fest.
        Page("Ergebnis",1);yield return 0;  // ↳ Öffnet die Betriebsrechnung über die vorhandene Registerkarte.
        string perMetre=((own-ownCost)/576m).ToString("0.00####",System.Globalization.CultureInfo.GetCultureInfo("de-DE"));  // ↳ Rechnet aus beiden Verkaufspreisen und den entnommenen Loskosten nach.
        Must(Ui.EnterpriseArea==$"Ergebnis je m² · 576 m² Hoffläche · {perMetre} €","Wochenergebnis je Quadratmeter");  // ↳ Nutzt die gesamte eigene Parzelle einschließlich Haus und Wege.
        Hit("Betrieb Heute");yield return 0;Ui.AuditPremium();  // ↳ Wechselt tatsächlich den Zeitraum im Ergebnisfenster.
        Must(Ui.EnterpriseView.Span==1&&Ui.EnterpriseArea.EndsWith(" · "+perMetre+" €")&&beforeArea.SequenceEqual(ValleyStore.Encode(V)),"Flächenwert am Verkaufstag ohne Buchung");  // ↳ Beide Verkaufsvorgänge liegen vollständig im heutigen Zeitraum.
        GD.Print("OK HOFFLÄCHE IM SPIEL · 576 m² · leere Bücher und zwei Verkäufe · heute und sieben Tage · ",perMetre," € je m² · Hof unverändert");  // ↳ Vermerkt die sichtbare Kennzahl des durchgespielten Hofs.
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf

        // Storage and wage. The stored radish spends a night in the farm store. Mira carries it to the market, her shift costs more than it earns.
        phase="Betrieb Lager und Lohn";  // ↳ Setzt phase auf "Betrieb Lager und Lohn"
        var over=V.Finish();Must(over.Ok,over.Message);ObserveHof();  // ↳ Initialisiert over mit V.Finish()
        Balanced("nach der Nacht im Lager");  // ↳ Ruft Balanced auf
        var kept=V.S.Lots.Single(l=>l.K=="radish");  // ↳ Initialisiert kept mit den eindeutigen Treffer aus V.S.Lots
        Must(V.F.Day==harvestDay+1&&V.CostOf(kept)==seed+basket.Cost&&V.Balance().Goods==seed+basket.Cost,"Ware behält ihre Herstellkosten über Nacht");  // ↳ Prüft „Ware behält ihre Herstellkosten über Nacht“
        Must(Act(V.Hire()),"Mira einstellen");  // ↳ Prüft „Mira einstellen“
        if(V.Offer(V.Market.Id,kept.K,kept.Q,kept.N,true) is not {} carried||carried.Units!=kept.N)throw new InvalidOperationException(phase+" · kein Marktangebot für Mira");  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls V.Offer(V.Market.Id,kept.K,kept.Q,kept.N…
        Must(Act(V.Ship(carried)),"Mira verkauft");Drain();ObserveHof();  // ↳ Prüft „Mira verkauft“
        var today=V.ProductResultOf("radish",1)!;  // ↳ Initialisiert today mit V.ProductResultOf("radish",1)!
        var reason=V.ExplainProduct("radish",1);  // ↳ Initialisiert reason mit V.ExplainProduct("radish",1)
        Must(today.Sold==kept.N&&today.Revenue==carried.Price&&today.Cost==seed+basket.Cost&&today.Wage==Valley.ShiftCost&&  // ↳ Prüft „Miras Schicht macht das Stück zum Verlust“
            today.Margin==carried.Price-seed-basket.Cost-Valley.ShiftCost&&today.Margin<0&&reason[0].Contains("bringt Verlust")&&  // ↳ Verknüpft die Teilausdrücke mit ==
            reason[0].Contains("Größter Posten ist der Verkaufslohn"),"Miras Schicht macht das Stück zum Verlust");  // ↳ Sucht "Größter Posten ist der… in reason[0]
        var week=V.Earnings(7);  // ↳ Initialisiert week mit V.Earnings(7)
        var total=V.ProductResultOf("radish")!;  // ↳ Initialisiert total mit V.ProductResultOf("radish")!
        Must(total.Revenue==own+carried.Price&&total.Cost==growing&&total.Wage==Valley.ShiftCost&&week.Revenue==total.Revenue&&week.Goods==growing&&  // ↳ Prüft „Ergebnis seit dem ersten Tag“
            week.Wage==Valley.ShiftCost&&week.IdleLabour==0&&week.Running.Length==0&&week.Contribution==total.Margin&&week.Result==total.Margin&&  // ↳ Verknüpft die Teilausdrücke mit ==
            week.CashChange==V.F.Money-32,"Ergebnis seit dem ersten Tag");  // ↳ Verknüpft die Teilausdrücke mit ==
        Balanced("nach dem Verkauf");  // ↳ Ruft Balanced mit "nach dem Verkauf" auf

        // The window shows today's loss, the week and the balance from the same bookings.
        Open("ledger");yield return 0;Hit("Betrieb");yield return 0;  // ↳ Ruft Open mit "ledger" auf
        Hit("Betrieb Heute");yield return 0;  // ↳ Löst „Betrieb Heute“ im Test aus
        Must(Ui.EnterpriseView is {Tab:0,Span:1,Rows:1,Product:"radish"}&&Ui.EnterpriseView.Reasons==reason.Count,"Heute mit Verlust und allen Gründen");  // ↳ Prüft „Heute mit Verlust und allen Gründen“
        Ui.AuditPremium();Shot("betrieb-verlust");  // ↳ Ruft Ui.AuditPremium auf
        int savedText=Desk.Text;Desk.Text=120;var ledgerBefore=ValleyStore.Encode(V);  // ↳ Beide Vergleichsspalten müssen mit der größten Schrift bedienbar sein.
        Hit("Zeiten vergleichen");yield return 0;Ui.AuditPremium();  // ↳ Ausgangspunkt ist die Produktkarte mit dem gebuchten Verkaufslohn.
        Must(Ui.ProductTime is {Key:"radish",Days:1,Current:{} current,Previous:{} prior}&&prior.From==harvestDay&&  // ↳ Der Erntetag wird nicht nochmals zum Folgetag gerechnet.
            prior.Margin==byHand.Margin&&current.Wage==Valley.ShiftCost&&current.AfterLoss==today.Margin&&  // ↳ Die Beträge stammen aus den vorigen beiden Verkäufen, nicht aus einer Preisschätzung.
            Ui.ProductTime.Change==today.Margin-byHand.Margin,"Eigener Verkauf und Schicht im Zeitvergleich");  // ↳ Ein Wechsel vom Überschuss zum Verlust bleibt erkennbar.
        Hit("Abschnitt 56");yield return 0;Ui.AuditPremium();  // ↳ Für zwei volle 56-Tage-Zeiträume ist dieser Hof zu jung.
        Must(Ui.ProductTime is {Days:56,Change:null,Current:null,Previous:null},"Fehlende Zeiträume bleiben offen");  // ↳ Kein fiktiver Vergleich mit einem Startwert von null.
        Hit("Abschnitt 1");yield return 0;Hit("Zur Produktliste");yield return 0;Ui.AuditPremium();  // ↳ Zurück zur alten Produktauswahl ohne eine Buchung.
        Must(Ui.ProductTime==null&&Ui.EnterpriseView is {Span:1,Product:"radish"}&&ledgerBefore.SequenceEqual(ValleyStore.Encode(V)),"Unveränderte Produktauswahl und Bücher");  // ↳ Der Vergleich verändert weder Vorräte noch Geschäftszahlen.
        GD.Print("OK PRODUKTZEIT 3D · Radieschen, Vortag und laufender Tag, Verkaufslohn, fehlendes Vorjahr und Rückweg bei 120 %");  // ↳ Eigenständiger Nachweis der Bedienung.
        Desk.Text=savedText;  // ↳ Die anschließenden Vergleiche laufen mit der bisherigen Schrift.
        Hit("Betrieb 7 Tage");yield return 0;  // ↳ Löst „Betrieb 7 Tage“ im Test aus
        Must(Ui.EnterpriseView is {Span:7,Rows:1}&&Ui.EnterpriseView.Reasons==V.ExplainProduct("radish",7).Count,"Woche");  // ↳ Prüft „Woche“
        Hit("Warum Radieschen");yield return 0;  // ↳ Löst „Warum Radieschen“ im Test aus
        Must(Ui.EnterpriseSpoilage==$"Verdorben 0 von {lots.Sum(l=>l.N)} · 0 %","Wochenquote mit beiden Verkaufstagen");  // ↳ Die Auswahl wechselt zurück zum längeren Zeitraum.
        Must(Ui.EnterpriseView.Product=="radish","Warum bleibt beim Produkt");  // ↳ Prüft „Warum bleibt beim Produkt“
        Page("Ergebnis",1);yield return 0;Ui.AuditPremium();Shot("betrieb-ergebnis");  // ↳ Ruft Page auf
        Page("Bilanz",2);yield return 0;Ui.AuditPremium();Shot("betrieb-bilanz");  // ↳ Ruft Page auf
        // Forecast against the evenings: the day of the harvest closed within its range, lifted by the two sales.
        Page("Prognose",4);yield return 0;Ui.AuditPremium();Shot("betrieb-prognose");  // ↳ Ruft Page auf
        Outlook("nach Ernte und Verkauf");  // ↳ Ruft Outlook auf
        var evenings=V.ForecastChecks();  // ↳ Initialisiert evenings mit V.ForecastChecks()
        var reaping=evenings.Single(c=>c.Day==harvestDay);  // ↳ Initialisiert reaping mit den eindeutigen Treffer aus evenings
        Must(evenings.Count==V.F.Day-2&&evenings.All(c=>c.Verdict==0&&c.Paid==c.Planned)&&reaping.Income==own&&reaping.Actual==reaping.Low+own&&  // ↳ Prüft „Vorhersage und Verlauf bis zur Ernte“
            reaping.Actual<reaping.High&&evenings.Where(c=>c.Day!=harvestDay).All(c=>c.Actual==c.Low),"Vorhersage und Verlauf bis zur Ernte");  // ↳ Verknüpft die Teilausdrücke mit <
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf

        // An investment is no expense. The lamp appears among the assets and leaves the result untouched.
        phase="Betrieb Anlage";  // ↳ Setzt phase auf "Betrieb Anlage"
        decimal result=V.Balance().Earned,lamp=Spec.All["lamp"].Price;  // ↳ Legt result, lamp vom Typ decimal an
        Must(Act(V.Build("lamp",new(-6,5))),"Leuchte");Drain();  // ↳ Prüft „Leuchte“
        var built=V.Balance();  // ↳ Initialisiert built mit V.Balance()
        Must(built.Earned==result&&built.Assets==lamp&&V.Earnings(1).Invested==lamp&&V.AssetRegister().Single() is {Kind:"wege",Worn:0} card&&card.Cost==lamp,"Leuchte steht unter den Anlagen");  // ↳ Prüft „Leuchte steht unter den Anlagen“
        Balanced("nach dem Bau");  // ↳ Ruft Balanced mit "nach dem Bau" auf
        Open("ledger");yield return 0;Hit("Betrieb");yield return 0;Page("Anlagen",3);yield return 0;  // ↳ Ruft Open mit "ledger" auf
        Must(Ui.EnterpriseView.Rows==1,"Anlagenliste");Ui.AuditPremium();Shot("betrieb-anlagen");  // ↳ Prüft „Anlagenliste“

        // Save and load keep every figure.
        phase="Betrieb Speichern";  // ↳ Setzt phase auf "Betrieb Speichern"
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        string before=Statements();  // ↳ Initialisiert before mit Statements()
        Slot=3;Must(Save(false),"Speichern");  // ↳ Setzt Slot auf 3
        var farm=V;Load(3);yield return 0;ObserveHof();  // ↳ Initialisiert farm mit V
        Must(V!=farm&&!Store.Recovered&&Statements()==before&&ValleyStore.Encode(V).SequenceEqual(ValleyStore.Encode(farm)),"Betriebsrechnung nach dem Laden");  // ↳ Prüft „Betriebsrechnung nach dem Laden“
        Balanced("nach dem Laden");  // ↳ Ruft Balanced mit "nach dem Laden" auf
        Open("ledger");yield return 0;Hit("Betrieb");yield return 0;  // ↳ Ruft Open mit "ledger" auf
        Must(Ui.EnterpriseView is {Tab:0,Rows:1,Product:"radish"}&&Ui.HasAction("Warum Radieschen"),"Betrieb nach dem Laden öffnen");  // ↳ Prüft „Betrieb nach dem Laden öffnen“
        Page("Prognose",4);yield return 0;Outlook("nach dem Laden");  // ↳ Ruft Page auf
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        GD.Print("OK KOSTENRECHNUNG VORSCHAU · Prognoseseite: 3 Beete frühestens an Tag ",sowDay+Valley.Content.Goods["radish"].Days," mit ",Euro.Show(ahead.Harvest)," Marktwert bei ",Euro.Show(ahead.HarvestCost),  // ↳ Gibt "OK KOSTENRECHNUNG VORSCHAU ·… aus
            " Herstellkosten · ",evenings.Count," Abende gegen ihre Vorhersage, alle im Rahmen · Erntetag ",Euro.Show(reaping.Actual)," in der Spanne ",Euro.Show(reaping.Low)," bis ",Euro.Show(reaping.High),  // ↳ Übergibt " Herstellkosten · "
            " · sieben Tage, alle Sätze und der Vergleich im Fenster · gespeichert und geladen");  // ↳ Übergibt " · sieben Tage, alle Sätze und der…
        GD.Print("OK KOSTENRECHNUNG SPIEL · Einkauf ",Euro.Show(bought)," als Vorrat · 3 Beete mit ",Euro.Show(growing)," Herstellkosten · eigene Verkäufe ",Euro.Show(byHand.Margin,true),  // ↳ Gibt „OK KOSTENRECHNUNG SPIEL · Einkauf “ aus
            " · eine Nacht im Lager · Miras Schicht ",Euro.Show(Valley.ShiftCost)," macht ihr Radieschen zu ",Euro.Show(today.Margin,true)," · Ergebnis ",Euro.Show(week.Result,true),  // ↳ Übergibt " · eine Nacht im Lager · Miras Schicht "
            " · Leuchte ",Euro.Show(lamp)," als Anlage · Bilanz ohne Differenz an ",V.F.Day," Tagen · gespeichert und geladen");  // ↳ Übergibt " · Leuchte "

        // Ernteversicherung. The farm search leads to the policy in the till. Two insured beds, radish and a
        // dense carrot, go without water in dry days; the harvest shows the claims, listed after loading.
        phase="Betrieb Versicherung";  // ↳ Setzt phase auf "Betrieb Versicherung"
        for(int i=0;i<8&&V.DryStage>0;i++){Drain();V.F.Forecast="rain";var wet=V.Finish();Must(wet.Ok,wet.Message);ObserveHof();}  // ↳ Wiederholt den Schritt, solange i<8&&V.DryStage>0
        Open("find");yield return 0;  // ↳ Ruft Open mit "find" auf
        var search=Ui.Widget<LineEdit>("global");  // ↳ Initialisiert search mit Ui.Widget<LineEdit>("global")
        search.GrabFocus();search.Text="Ernteversicherung";search.EmitSignal(LineEdit.SignalName.TextChanged,search.Text);yield return 0;  // ↳ Ruft search.GrabFocus auf
        Must(Ui.HasAction("Treffer Versicherungspolice"),"Hofsuche findet die Police unter Ernteversicherung");  // ↳ Prüft „Hofsuche findet die Police unter Ernteversicherung“
        Hit("Treffer Versicherungspolice");yield return 0;  // ↳ Löst „Treffer Versicherungspolice“ im Test aus
        Must(Panel=="ledger"&&Ui.CoverView is {Open:true,Claims:0}&&Ui.HasAction("Police abschließen")&&!V.Insured&&V.CoverBlock()==null,"Hofsuche führt zur Ernteversicherung");  // ↳ Prüft „Hofsuche führt zur Ernteversicherung“
        // F1 und Kurzhilfe erklären auf der Seite Versicherung die Police. Bisher kam dort die Hofkasse mit dem Kredit (BP-136.01).
        Must(Ui.ContextKey=="cover"&&Ui.ContextTip==Explanation.All["cover"].Here.Split(". ")[0],"Kurzhilfe der Versicherung · "+Ui.ContextTip);  // ↳ Der Schritt auf der Seite statt des Wegs dorthin.
        KeyPress(Key.F1);yield return 0;  // ↳ Hilfe zur offenen Seite.
        Must(Ui.Explaining&&Ui.GuideTopic=="cover","F1 auf der Versicherung · "+Ui.GuideTopic);  // ↳ Das Thema der Police.
        KeyPress(Key.Escape);yield return 0;  // ↳ Schließt nur die Hilfe.
        Must(Panel=="ledger"&&!Ui.Explaining&&Ui.CoverView is {Open:true,Claims:0}&&Ui.HasAction("Police abschließen"),"Esc lässt die Versicherung offen");  // ↳ Zurück auf der Police.
        int policyText=Desk.Text;Desk.Text=120;yield return 0;  // ↳ Zwei Tarife müssen auch bei großer Schrift erreichbar bleiben.
        Ui.AuditPremium();Shot("kasse-versicherung-leer");  // ↳ Vor dem Kauf ist der Hof unverändert.
        decimal policyCash=V.F.Money;Hit("Mit Spätfrost");yield return 0;  // ↳ Auswahl vor der eigentlichen Zusage.
        Must(!V.Insured&&V.F.Money==policyCash&&Ui.HasAction("Mit Spätfrost abschließen")&&!Ui.HasAction("Police abschließen"),"Tarifwahl ohne Abschluss");  // ↳ Keine Buchung oder doppelte Schaltfläche.
        Ui.AuditPremium();Hit("Grunddeckung");yield return 0;  // ↳ Die Entscheidung muss ohne Beitrag umkehrbar sein.
        Must(!V.Insured&&Ui.HasAction("Police abschließen")&&!Ui.HasAction("Mit Spätfrost abschließen"),"Rückkehr zur Grunddeckung");  // ↳ Der bestätigte Tarif ist eindeutig.
        Hit("Mit Spätfrost");yield return 0;Hit("Mit Spätfrost abschließen");yield return 0;  // ↳ Wählt die neue Police über den Hofkassenreiter.
        Must(V.Cover is {Running:true,Frost:true,Adjustment:0}&&V.F.Money==policyCash&&!Ui.HasAction("Police abschließen")&&!Ui.HasAction("Mit Spätfrost abschließen"),"Zusatzschutz nur einmal und ohne Anzahlung");  // ↳ Vor der ersten Nacht wird kein Beitrag fällig.
        Ui.AuditPremium();Hit("Police beenden");yield return 0;  // ↳ Kehrt zur freien Wahl zurück.
        Must(!V.Insured&&Ui.HasAction("Mit Spätfrost")&&Ui.HasAction("Police abschließen")&&!Ui.HasAction("Mit Spätfrost abschließen")&&V.F.Money==policyCash,"Keine Belastung bei Kündigung vor der ersten Nacht");  // ↳ Prüft die Rückkehr zur Grunddeckung.
        Desk.Text=policyText;yield return 0;  // ↳ Bewahrt die ursprüngliche Schriftgröße für die übrige Partie.  // ↳ Ruft Ui.AuditPremium auf
        Hit("Schadensbelege");yield return 0;  // ↳ Wechselt vor dem ersten Vertrag zum leeren Belegblick.
        Must(Ui.CoverView is {Open:true,Claims:0}&&!Ui.HasAction("Police abschließen")&&!V.Insured,"Belege schließen keine Police ab");  // ↳ Bestätigt die Trennung von Vertrag und Belegen.
        Hit("Police");yield return 0;  // ↳ Kehrt zum geprüften Angebot zurück.
        Hit("Police abschließen");yield return 0;  // ↳ Löst „Police abschließen“ im Test aus
        Must(V.Cover is {Running:true} policy&&policy.Since==V.F.Day&&Ui.HasAction("Police beenden")&&!Ui.HasAction("Police abschließen"),"Police über die Hofkasse abgeschlossen");  // ↳ Prüft „Police über die Hofkasse abgeschlossen“
        Must(V.Cover is {Frost:false},"Tarifwechsel ohne stillen Frostschutz");  // ↳ Das vorige Wahlmerkmal ist nach dem neuen Abschluss gelöscht.
        GD.Print("OK FROSTPOLICE 3D · F1 und Kurzhilfe erklären die Versicherung · zwei Deckungen bei 120 %, Abschluss, Kündigung vor der ersten Nacht und Grunddeckung ohne Anzahlung");  // ↳ Erfasst den vollständigen Bedienweg.
        Open("");yield return 0;  // ↳ Kehrt zum Hof zurück.
        Must(Act(V.SetDryRule(3)),"Trockenperioden stark");  // ↳ Prüft „Trockenperioden stark“
        for(int i=0;i<10&&V.DryStage==0;i++){Drain();V.F.Forecast="sun";var dry=V.Finish();Must(dry.Ok,dry.Message);ObserveHof();}  // ↳ Wiederholt den Schritt, solange i<10&&V.DryStage==0
        Must(V.DryStage>0,"trockene Tage");  // ↳ Prüft „trockene Tage“
        Must(Act(V.Order("sow",beds[0],"radish")),"Saat versichert");Drain();  // ↳ Prüft „Saat versichert“
        Must(Act(V.Order("sow",beds[1],"carrot",1)),"dichte Saat versichert");Drain();  // ↳ Prüft „dichte Saat versichert“
        decimal premium=V.CoverTonight,charged=0;  // ↳ Legt premium, charged vom Typ decimal an
        Must(V.CoveredBeds==2&&premium>0&&V.Forecast(1).Days[0].Cover==premium,"Beitrag für zwei Beete angekündigt");  // ↳ Prüft „Beitrag für zwei Beete angekündigt“
        for(int i=0;i<2;i++){  // ↳ Wiederholt den Schritt, solange i<2
            decimal due=V.CoverTonight;  // ↳ Initialisiert due mit V.CoverTonight
            Drain();V.F.Forecast="sun";var dry=V.Finish();Must(dry.Ok,dry.Message);ObserveHof();  // ↳ Ruft Drain auf
            Must(V.F.Reports[^1].Log.Expense.GetValueOrDefault(CropCover.Premium)==due,"Beitrag der Nacht gebucht");  // ↳ Prüft „Beitrag der Nacht gebucht“
            charged+=due;  // ↳ Ergänzt charged um due
        }  // ↳ Ende von Zählschleife
        for(int i=0;i<8&&!beds.Take(2).All(p=>V.F.Find(V.At(p)!.Id)!.Ready);i++){  // ↳ Wiederholt den Schritt, solange i<8&&!beds.Take(2).All(p=>V.F.Find(V.At(p…
            foreach(var p in beds.Take(2))if(V.F.Find(V.At(p)!.Id) is {Ready:false} bed&&!V.Game.Wet(bed)){Must(Act(V.Order("water",p)),"Gießen");Drain();}  // ↳ Verarbeitet jedes p aus beds.Take(2)
            Drain();var night=V.Finish();Must(night.Ok,night.Message);ObserveHof();  // ↳ Ruft Drain auf
            charged+=V.F.Reports[^1].Log.Expense.GetValueOrDefault(CropCover.Premium);  // ↳ Ergänzt charged um V.F.Reports[^1].Log.Expense…
        }  // ↳ Ende von Zählschleife
        decimal refund=beds.Take(2).Sum(p=>V.ClaimFor(V.F.Find(V.At(p)!.Id)!)?.Paid??0);  // ↳ Initialisiert refund mit die Summe für beds.Take(2)
        foreach(var p in beds.Take(2)){Must(Act(V.Order("harvest",p)),"Ernte");Drain();}  // ↳ Verarbeitet jedes p aus beds.Take(2)
        Must(V.Cover is {Cases:>=1} cover&&cover.Claims==refund&&refund>0&&cover.Premiums==charged,"Schadensfälle erstattet");  // ↳ Prüft „Schadensfälle erstattet“
        int cases=V.Cover!.Cases;  // ↳ Initialisiert cases mit V.Cover!.Cases
        Balanced("mit Ernteversicherung");  // ↳ Ruft Balanced auf
        Open("ledger");yield return 0;Hit("Hofkasse");yield return 0;Hit("Versicherung");yield return 0;  // ↳ Ruft Open mit "ledger" auf
        Must(Ui.HasAction("Police beenden")&&Ui.CoverView.Claims==0,"Police und Schadensbelege getrennt");  // ↳ Zählt nur tatsächlich angezeigte Belege.
        Hit("Schadensbelege");yield return 0;  // ↳ Öffnet die echten Fälle nach der Ernte.
        Must(!Ui.HasAction("Police beenden")&&V.Insured,"Die Belegansicht bietet keine Kündigung an");  // ↳ Die bereits abgeschlossene Police bleibt wirksam.
        Must(Ui.CoverView.Open&&Ui.CoverView.Claims==cases,"Schadensbelege in der Hofkasse");  // ↳ Prüft „Schadensbelege in der Hofkasse“
        Ui.AuditPremium();Shot("kasse-versicherung");  // ↳ Ruft Ui.AuditPremium auf
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        string insured=Statements();  // ↳ Initialisiert insured mit Statements()
        Slot=3;Must(Save(false),"Speichern mit Police");  // ↳ Setzt Slot auf 3
        var held=V;Load(3);yield return 0;ObserveHof();  // ↳ Initialisiert held mit V
        Must(V!=held&&!Store.Recovered&&Statements()==insured&&ValleyStore.Encode(V).SequenceEqual(ValleyStore.Encode(held))&&V.Cover is {Running:true} reloaded&&reloaded.Cases==cases,"Police nach dem Laden");  // ↳ Prüft „Police nach dem Laden“
        Open("ledger");yield return 0;Hit("Hofkasse");yield return 0;Hit("Versicherung");yield return 0;  // ↳ Ruft Open mit "ledger" auf
        Hit("Schadensbelege");yield return 0;  // ↳ Kontrolliert dieselben Erstattungen nach Laden über den regulären Bedienweg.
        Must(Ui.CoverView.Open&&Ui.CoverView.Claims==cases,"Hofkasse nach dem Laden");  // ↳ Prüft „Hofkasse nach dem Laden“
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        GD.Print("OK ERNTEVERSICHERUNG KASSE · Hofsuche führt zur Police · Abschluss in der Hofkasse · ",Euro.Show(premium)," Beitrag je Nacht für 2 Beete wie angekündigt · ",  // ↳ Gibt "OK ERNTEVERSICHERUNG KASSE ·… aus
            Euro.Show(charged)," Beiträge, ",Euro.Show(refund)," erstattet für ",cases==1?"einen Schadensfall":cases+" Schadensfälle"," · Belege in der Hofkasse · gespeichert und geladen");  // ↳ Übergibt Euro.Show(charged)

        // Haushaltsbuch. The farm search finds it under "Etat", the households tab leads there too. Every household
        // lists the days the core keeps, the demand of the village is the one of the core, and the planning button
        // selects the household for a tour. Looking changes nothing, the book survives saving and loading.
        phase="Betrieb Haushalte";  // ↳ Setzt phase auf "Betrieb Haushalte"
        Open("find");yield return 0;  // ↳ Ruft Open mit "find" auf
        var budgetSearch=Ui.Widget<LineEdit>("global");  // ↳ Initialisiert budgetSearch mit Ui.Widget<LineEdit>("global")
        budgetSearch.GrabFocus();budgetSearch.Text="Etat";budgetSearch.EmitSignal(LineEdit.SignalName.TextChanged,budgetSearch.Text);yield return 0;  // ↳ Ruft budgetSearch.GrabFocus auf
        Must(Ui.HasAction("Treffer Haushaltsbuch")&&Ui.HasAction("Treffer Etat"),"Hofsuche findet Haushaltsbuch und Begriff unter Etat");  // ↳ Prüft „Hofsuche findet Haushaltsbuch und Begriff unter Etat“
        Hit("Treffer Haushaltsbuch");yield return 0;  // ↳ Löst „Treffer Haushaltsbuch“ im Test aus
        byte[] looked=ValleyStore.Encode(V);  // ↳ Initialisiert looked mit ValleyStore.Encode(V)
        var goods=V.VillageDemand();  // ↳ Initialisiert goods mit V.VillageDemand()
        int listed=0,wanted=0;decimal pay=0,atFarm=0,atShop=0;  // ↳ Legt listed, wanted vom Typ int an
        foreach(var b in V.Buyers){  // ↳ Verarbeitet jedes b aus V.Buyers
            Hit("Haushaltsbuch "+b.Id);yield return 0;  // ↳ Ruft Hit mit "Haushaltsbuch "+b.Id auf
            int days=V.BudgetOf(b.Id).Count(e=>e.Day>V.F.Day-HouseholdBook.Week);  // ↳ Initialisiert days mit V.BudgetOf(b.Id).Count(e=>e.Day>V.F…
            Must(Panel=="freight"&&Ui.BudgetView is {Open:true} view&&view.Household==b.Id&&view.Days==days&&days==HouseholdBook.Week&&  // ↳ Prüft Panel=="freight"&&Ui.BudgetView…
                view.Goods==Math.Min(9,goods.Count)&&goods.Count>0,"Haushaltsbuch von "+b.Name);  // ↳ Verknüpft die Teilausdrücke mit ==
            var sums=V.BudgetWeek(b.Id);  // ↳ Initialisiert sums mit V.BudgetWeek(b.Id)
            listed+=days;pay+=sums.Income;atFarm+=sums.Farm;atShop+=sums.Shop;  // ↳ Ergänzt listed um days
            if(wanted==0&&V.Demand(b.Id)>0)wanted=b.Id;  // ↳ Setzt wanted auf b.Id, falls wanted==0&&V.Demand(b.Id)>0
        }  // ↳ Ende von Schleife über V.Buyers
        Hit("Wochenvergleich");yield return 0;  // ↳ Öffnet den Vergleich über die sichtbare Schaltfläche.
        foreach(var b in V.Buyers){  // ↳ Wechselt mit offenem Vergleich alle vier Haushalte durch.
            Hit("Haushaltsbuch "+b.Id);yield return 0;  // ↳ Wählt den Haushalt wie in der Tagesliste.
            Must(Ui.ShownBudget==V.CompareBudget(b.Id)&&Ui.HasAction("Buch liefern "+b.Id),"Zeitvergleich und Lieferweg im Haushaltsbuch");  // ↳ Prüft die gezeichneten Werte und die weiter erreichbare Tourplanung.
            Ui.AuditPremium();  // ↳ Prüft die sichtbaren Bedienelemente der Vergleichsseite auf Kollisionen.
        }  // ↳ Ende der vier Vergleiche.
        Hit("Tagesliste");yield return 0;  // ↳ Kehrt zu den Einzelbuchungen zurück.
        Must(Ui.ShownBudget==null&&Ui.BudgetView.Days==7,"Tagesliste nach Wochenvergleich");  // ↳ Schließt eine stehen gebliebene Vorschau aus.
        Must(V.VillageDemand().Sum(g=>g.Units)==goods.Sum(g=>g.Units)&&goods.All(g=>g.Units==g.Shares.Sum(s=>s.Units)),"Nachfrage im Dorf wie im Kern");  // ↳ Prüft „Nachfrage im Dorf wie im Kern“
        // Die Erklärung des Aufschlags bleibt bei jeder Länge im Fenster: Bis drei Zeilen steht sie unten, längere rücken hinauf.
        string longest=string.Join(" ",Enumerable.Repeat("Schausiegel und Schwerpunkt geben je Ware bis zu 14 % dazu.",5));  // ↳ Initialisiert longest mit string.Join(" ",Enumerable.Repeat…
        Must(V.Buyers.All(b=>Ui.DoorTop(V.ExplainDoor(b.Id))==712)&&Ui.DoorTop(longest)<712,"Erklärung des Aufschlags im Fenster · "+Ui.DoorTop(longest));  // ↳ Prüft V.Buyers.All(b=>Ui.DoorTop(V…
        // Preisaufschlüsselung (BP-066.05): Ein Klick auf eine Ware zeigt ihren Preis für den gewählten Haushalt Zeile für Zeile.
        var priced=goods[0];int buyer=V.Buyers.Last().Id;  // ↳ Initialisiert priced mit goods[0]
        Hit("Haushaltsbuch "+buyer);yield return 0;  // ↳ Ruft Hit mit "Haushaltsbuch "+buyer auf
        Hit("Preis "+priced.K);yield return 0;yield return 0;  // ↳ Ruft Hit mit "Preis "+priced.K auf
        var price=Ui.PriceView;  // ↳ Initialisiert price mit Ui.PriceView
        Must(price.Good==priced.K&&price.Household==buyer&&price.Lines>=2&&price.Sum==priced.Shares.Single(s=>s.Household==buyer).Top,  // ↳ Prüft price.Good==priced.K&&price…
            $"Preisaufschlüsselung im Haushaltsbuch · {price.Lines} Zeilen, {price.Sum}");  // ↳ Übergibt $"Preisaufschlüsselung im Haushaltsbuch ·…
        Ui.AuditPremium();  // ↳ Ruft Ui.AuditPremium auf
        Hit("Zurück zur Nachfrage");yield return 0;  // ↳ Löst „Zurück zur Nachfrage“ im Test aus
        Must(Ui.PriceView.Good==""&&Ui.BudgetView.Goods==Math.Min(9,goods.Count),"Zurück zur Nachfrage im Dorf");  // ↳ Prüft „Zurück zur Nachfrage im Dorf“
        Ui.AuditPremium();Shot("haushaltsbuch");  // ↳ Ruft Ui.AuditPremium auf
        Must(ValleyStore.Encode(V).SequenceEqual(looked),"Ansehen ändert den Hof nicht");  // ↳ Prüft „Ansehen ändert den Hof nicht“
        Must(wanted>0,"Ein Haushalt hat Bedarf");  // ↳ Prüft „Ein Haushalt hat Bedarf“
        Hit("Haushaltsbuch "+wanted);yield return 0;  // ↳ Ruft Hit auf
        var share=V.VillageDemand().SelectMany(g=>g.Shares).Where(x=>x.Household==wanted).Sum(x=>x.Units);  // ↳ Initialisiert share mit die Summe für V.VillageDemand().SelectMany(g=>g.Shares)…
        Hit("Buch liefern "+wanted);yield return 0;  // ↳ Ruft Hit mit "Buch liefern "+wanted auf
        Must(Panel=="freight"&&!Ui.BudgetView.Open&&Ui.FreightMask==1<<(wanted-2),"Planen wählt den Haushalt für die Tour");  // ↳ Prüft „Planen wählt den Haushalt für die Tour“
        var round=V.PlanFreight(new(0,Valley.Village,V.LoadLimit,Mask:Ui.FreightMask));  // ↳ Initialisiert round mit V.PlanFreight(new(0,Valley.Village,V…
        Must(round.CanStart&&round.Lines.All(l=>l.Person==wanted)&&round.Count<=share,"Dorfrunde für den Haushalt · "+round.Reason);  // ↳ Prüft round.CanStart&&round.Lines.All…
        decimal purse=V.S.People[wanted].Wallet,spentBefore=V.BudgetOf(wanted)[^1].Farm;  // ↳ Legt purse, spentBefore vom Typ decimal an
        Must(Act(V.Send(round)),"Dorfrunde");Drain();ObserveHof();  // ↳ Prüft „Dorfrunde“
        decimal delivered=round.Lines.Sum(l=>l.Value);  // ↳ Initialisiert delivered mit die Summe für round.Lines
        Must(V.BudgetOf(wanted)[^1] is {} now&&now.Day==V.F.Day&&now.Farm==spentBefore+delivered&&V.S.People[wanted].Wallet==purse-delivered,"Dorfrunde im Haushaltsbuch");  // ↳ Prüft „Dorfrunde im Haushaltsbuch“
        Open("freight");yield return 0;  // ↳ Ruft Open mit "freight" auf
        Hit("Haushalte");yield return 0;  // ↳ Löst „Haushalte“ im Test aus
        Hit("Haushaltsbuch");yield return 0;  // ↳ Löst „Haushaltsbuch“ im Test aus
        Must(Ui.BudgetView is {Open:true} back&&back.Household==wanted&&back.Days==HouseholdBook.Week,"Vom Reiter Haushalte zurück ins Buch");  // ↳ Prüft „Vom Reiter Haushalte zurück ins Buch“
        Hit("Zu den Haushalten");yield return 0;  // ↳ Löst „Zu den Haushalten“ im Test aus
        Must(Panel=="freight"&&!Ui.BudgetView.Open&&Ui.HasAction("Haushaltsbuch"),"Zurück zu den Haushalten");  // ↳ Prüft „Zurück zu den Haushalten“
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        var books=V.Buyers.Select(b=>V.BudgetOf(b.Id).ToArray()).ToArray();  // ↳ Initialisiert books mit ein Array aus V.Buyers.Select(b=>V.BudgetOf(b.Id)…
        Slot=3;Must(Save(false),"Speichern mit Haushaltsbuch");  // ↳ Setzt Slot auf 3
        var booked=V;Load(3);yield return 0;ObserveHof();  // ↳ Initialisiert booked mit V
        Must(V!=booked&&!Store.Recovered&&ValleyStore.Encode(V).SequenceEqual(ValleyStore.Encode(booked))&&  // ↳ Prüft „Haushaltsbuch nach dem Laden“
            V.Buyers.Select(b=>V.BudgetOf(b.Id)).Zip(books).All(x=>x.First.SequenceEqual(x.Second)),"Haushaltsbuch nach dem Laden");  // ↳ Ruft All auf
        Open("find");yield return 0;  // ↳ Ruft Open mit "find" auf
        budgetSearch=Ui.Widget<LineEdit>("global");  // ↳ Setzt budgetSearch auf Ui.Widget<LineEdit>("global")
        budgetSearch.GrabFocus();budgetSearch.Text="Haushaltsbuch";budgetSearch.EmitSignal(LineEdit.SignalName.TextChanged,budgetSearch.Text);yield return 0;  // ↳ Ruft budgetSearch.GrabFocus auf
        Hit("Treffer Haushaltsbuch");yield return 0;  // ↳ Löst „Treffer Haushaltsbuch“ im Test aus
        Must(Ui.BudgetView is {Open:true,Days:HouseholdBook.Week} again&&again.Household==wanted,"Haushaltsbuch nach dem Laden geöffnet");  // ↳ Prüft „Haushaltsbuch nach dem Laden geöffnet“
        Hit("Wochenvergleich");yield return 0;  // ↳ Öffnet den Wochenvergleich erneut nach Dorfrunde und Laden.
        Must(Ui.ShownBudget==V.CompareBudget(wanted)&&Ui.ShownBudget.Current.Closing==purse-delivered,"Wochenvergleich nach dem Laden");  // ↳ Verlangt den geänderten Etat genau des belieferten Haushalts.
        GD.Print("OK WOCHENVERGLEICH FENSTER · vier Haushalte, Tagesliste, Dorfrunde und erneutes Laden");  // ↳ Meldet die erfolgreiche Bedienfolge separat.
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        GD.Print("OK HAUSHALTSBUCH FENSTER · Hofsuche unter Etat und Reiter Haushalte führen hinein · ",V.Buyers.Count()," Haushalte mit ",listed,  // ↳ Gibt "OK HAUSHALTSBUCH FENSTER ·… aus
            " Tagen wie im Kern · ",Euro.Show(pay)," Lohn, ",Euro.Show(atFarm)," bei dir und ",Euro.Show(atShop)," im Fachmarkt in 7 Tagen · Nachfrage im Dorf für ",  // ↳ Übergibt " Tagen wie im Kern · "
            goods.Count," Waren wie im Kern · Erklärung des Aufschlags im Fenster · Preisaufschlüsselung auf den Cent · Planen wählt ",V.S.People[wanted].Name,", die Dorfrunde bringt ",round.Count," Stück für ",Euro.Show(delivered),  // ↳ Übergibt goods.Count
            " und steht als Ausgabe im Buch · Ansehen ändert nichts · gespeichert und geladen");  // ↳ Übergibt " und steht als Ausgabe im Buch · Ansehen…

        // Reine Blätterprobe an einer verworfenen Kopie. Nur die beiden echten Ernten oben werden gebucht und gespeichert.
        var claimExample=held.Cover!.Recent.Last();  // ↳ Verwendet einen echten Schadensbeleg als Vorlage für eine volle Liste.
        var pageSample=ValleyStore.Decode(ValleyStore.Encode(held));  // ↳ Lässt die geladene Kasse und die gespeicherten Originalbelege unberührt.
        pageSample.Cover!.Recent=Enumerable.Range(1,CropCover.Records).Select(n=>claimExample with{Bed=n}).ToList();  // ↳ Füllt für die reine Anzeigeprobe alle acht verfügbaren Plätze.
        pageSample.Cover.Cases=CropCover.Records;  // ↳ Setzt die Fallzahl des Anzeigeaufbaus.
        LoadWorld(pageSample);Open("ledger");yield return 0;  // ↳ Lädt den getrennten Aufbau nur zum Blättern.
        Hit("Hofkasse");yield return 0;Hit("Versicherung");yield return 0;Hit("Schadensbelege");yield return 0;  // ↳ Benutzt die sichtbaren Reiter.
        Must(Ui.CoverView.Claims==3&&!Ui.HasAction("Schadensbelege zurück"),"Erste Seite der Belege");  // ↳ Am Anfang gibt es keine vorige Seite.
        Hit("Schadensbelege weiter");yield return 0;Ui.AuditPremium();  // ↳ Prüft die erreichbaren Pfeile auf der mittleren Seite.
        Must(Ui.CoverView.Claims==3,"Mittlere Seite der Belege");  // ↳ Auch die zweite Seite ist voll.
        Hit("Schadensbelege weiter");yield return 0;  // ↳ Öffnet die beiden ältesten Einzelbelege.
        Must(Ui.CoverView.Claims==2&&!Ui.HasAction("Schadensbelege weiter"),"Letzte Seite der Belege");  // ↳ Schließt eine leere vierte Seite aus.
        Hit("Schadensbelege zurück");yield return 0;  // ↳ Blättert zur vollen mittleren Seite zurück.
        Must(Ui.CoverView.Claims==3&&V.F.Money==held.F.Money&&V.Insured,"Belege lesen ändert weder Police noch Geld");  // ↳ Der reine Blick auf Belege löst keine Zahlung aus.
        Open("");yield return 0;  // ↳ Verlässt den Anzeigeaufbau ohne Speicherung.
        GD.Print("OK SCHADENSBELEGE · Anzeigeprobe mit 8 Einträgen · 3, 3 und 2 · vor und zurück ohne Buchung");  // ↳ Trennt die volle Anzeigeliste vom echten Vertragstest.

        // The show garden predates the books. It receives an opening balance and keeps its accounts in play.
        phase="Betrieb Altstand";  // ↳ Setzt phase auf "Betrieb Altstand"
        LoadWorld(Example());Open("");yield return 0;  // ↳ Ruft LoadWorld mit Example() auf
        var first=V.Balance();  // ↳ Initialisiert first mit V.Balance()
        var register=V.AssetRegister();  // ↳ Initialisiert register mit V.AssetRegister()
        decimal morning=V.F.Log.Gain-V.F.Log.Cost;  // ↳ Initialisiert morning mit V.F.Log.Gain-V.F.Log.Cost
        Must(V.BooksSince==V.F.Day&&first.Unexplained==0&&first.Earned==morning&&first.Cash==V.F.Money&&first.Assets>0&&register.Count>8&&  // ↳ Prüft „Stille Eröffnungsbilanz im Schaugarten“
            first.Equity==first.Opening+morning&&V.ProductResults().All(r=>!r.Active),"Stille Eröffnungsbilanz im Schaugarten");  // ↳ Verknüpft die Teilausdrücke mit ==
        Open("ledger");yield return 0;Hit("Betrieb");yield return 0;Ui.AuditPremium();  // ↳ Ruft Open mit "ledger" auf
        foreach(string span in spans){Hit("Betrieb "+span);yield return 0;Ui.AuditPremium();}  // ↳ Verarbeitet jedes span aus spans
        Page("Ergebnis",1);yield return 0;Ui.AuditPremium();  // ↳ Ruft Page auf
        Page("Bilanz",2);yield return 0;Ui.AuditPremium();Shot("betrieb-schaugarten-bilanz");  // ↳ Ruft Page auf
        Page("Anlagen",3);yield return 0;Ui.AuditPremium();Shot("betrieb-schaugarten-anlagen");  // ↳ Ruft Page auf
        int pages=(register.Count+7)/8;  // ↳ Initialisiert pages mit (register.Count+7)/8
        Must(Ui.EnterpriseView.Rows==register.Count&&Ui.HasAction("Anlagen und Abschreibung weiter"),"Mehrseitige Anlagenliste");  // ↳ Prüft „Mehrseitige Anlagenliste“
        for(int i=1;i<pages;i++){Hit("Anlagen und Abschreibung weiter");yield return 0;Ui.AuditPremium();}  // ↳ Wiederholt den Schritt, solange i<pages
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        int start=V.F.Day;  // ↳ Initialisiert start mit V.F.Day
        for(int i=0;i<3;i++){  // ↳ Wiederholt den Schritt, solange i<3
            Drain();  // ↳ Ruft Drain auf
            var night=V.Finish();Must(night.Ok,night.Message);ObserveHof();  // ↳ Initialisiert night mit V.Finish()
            Balanced("im Schaugarten an Tag "+V.F.Day);  // ↳ Ruft Balanced auf
        }  // ↳ Ende von Zählschleife
        var run=V.Earnings(4);  // ↳ Initialisiert run mit V.Earnings(4)
        var later=V.Balance();  // ↳ Initialisiert later mit V.Balance()
        Must(V.F.Day==start+3&&run.Depreciation>0&&later.Assets<first.Assets+run.Invested&&later.Earned==run.Result&&later.Equity==first.Opening+run.Result,"Abschreibung und Ergebnis im laufenden Schaugarten");  // ↳ Prüft „Abschreibung und Ergebnis im laufenden Schaugarten“
        Open("ledger");yield return 0;Hit("Betrieb");yield return 0;Ui.AuditPremium();  // ↳ Ruft Open mit "ledger" auf
        Page("Ergebnis",1);yield return 0;Ui.AuditPremium();Shot("betrieb-schaugarten-ergebnis");  // ↳ Ruft Page auf
        Page("Prognose",4);yield return 0;Ui.AuditPremium();Shot("betrieb-schaugarten-prognose");  // ↳ Ruft Page auf
        Outlook("im Schaugarten");  // ↳ Ruft Outlook mit "im Schaugarten" auf
        Must(V.ForecastChecks().Count==2&&V.ForecastHistory.Count==3&&V.ForecastChecks().All(c=>c.Paid==c.Planned),"Schaugarten vergleicht zwei Abende");  // ↳ Prüft „Schaugarten vergleicht zwei Abende“
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        string kept2=Statements();  // ↳ Initialisiert kept2 mit Statements()
        Slot=2;Must(Save(false),"Schaugarten speichern");  // ↳ Setzt Slot auf 2
        var garden=V;Load(2);yield return 0;  // ↳ Initialisiert garden mit V
        Must(V!=garden&&!Store.Recovered&&Statements()==kept2&&ValleyStore.Encode(V).SequenceEqual(ValleyStore.Encode(garden)),"Schaugarten nach dem Laden");  // ↳ Prüft „Schaugarten nach dem Laden“
        GD.Print("OK KOSTENRECHNUNG ALTSTAND · Schaugarten erhält am Morgen von Tag ",start," eine Eröffnungsbilanz über ",Euro.Show(first.Opening)," · ",register.Count," Anlagen auf ",pages," Seiten · 3 Tage im Spiel · Abschreibung ",  // ↳ Gibt "OK KOSTENRECHNUNG ALTSTAND ·… aus
            Euro.Show(run.Depreciation)," · Ergebnis ",Euro.Show(run.Result,true)," · Bilanz ohne Differenz · gespeichert und geladen");  // ↳ Übergibt Euro.Show(run.Depreciation)
        Open("");Store=primary;Slot=slot;  // ↳ Ruft Open mit "" auf

        // Betriebsaufgabe as an optional rule next to recovery: the contract names it, and a farm that stays
        // unable to pay leaves only the save slots. The window cannot be closed and time stands still.
        phase="Betrieb Betriebsaufgabe";  // ↳ Setzt phase auf "Betrieb Betriebsaufgabe"
        LoadWorld(Valley.Create(263));Open("");yield return 0;  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        Open("ledger");yield return 0;  // ↳ Ruft Open mit "ledger" auf
        Hit("Hofkasse");yield return 0;  // ↳ Löst „Hofkasse“ im Test aus
        Hit("Normal");yield return 0;  // ↳ Löst „Normal“ im Test aus
        bool early;try{early=Ui.Widget<CheckButton>("credit.closure").Visible;}catch(KeyNotFoundException){early=false;}  // ↳ Legt early vom Typ bool an
        Must(!early,"Betriebsaufgabe nur mit Sanierung");  // ↳ Prüft „Betriebsaufgabe nur mit Sanierung“
        Ui.Widget<CheckButton>("credit.crisis").ButtonPressed=true;yield return 0;yield return 0;  // ↳ Setzt Ui.Widget<CheckButton>("credit… auf true
        Must(Ui.Widget<CheckButton>("credit.closure") is {Visible:true,ButtonPressed:false},"Schalter Betriebsaufgabe neben der Sanierung, anfangs aus");  // ↳ Prüft „Schalter Betriebsaufgabe neben der Sanierung, anfangs aus“
        Ui.AuditPremium();  // ↳ Ruft Ui.AuditPremium auf
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        Must(V.SetMoneyRules(new(CreditRisk.Normal,true,true,true)).Ok&&V.AcceptFinance(V.FinancePlan(CreditAction.Borrow,25,2)).Ok,"Kredit mit Betriebsaufgabe");  // ↳ Prüft „Kredit mit Betriebsaufgabe“
        Open("ledger");yield return 0;  // ↳ Ruft Open mit "ledger" auf
        Hit("Hofkasse");yield return 0;  // ↳ Löst „Hofkasse“ im Test aus
        Hit("Kreditregeln");yield return 0;  // ↳ Löst „Kreditregeln“ im Test aus
        Must(Panel=="ledger"&&Ui.HasAction("Zum Vertrag"),"Kreditregeln nennen den Vertrag");  // ↳ Prüft „Kreditregeln nennen den Vertrag“
        Ui.AuditPremium();  // ↳ Ruft Ui.AuditPremium auf
        Open("");V.F.Money=1;yield return 0;  // ↳ Ruft Open mit "" auf
        for(int guard=0;guard<37&&V.F.Day<37;guard++)Must(V.Finish().Ok,"Tagesabschluss bis zur Restrukturierung");  // ↳ Echte Frist aus dem geltenden Vertrag.
        Open("ledger");yield return 0;Hit("Hofkasse");yield return 0;Hit("Ratenplan");yield return 0;  // ↳ Die letzte Woche über den normalen Ratenplan öffnen.
        Must(V.Restructuring() is {Deadline:43,Shortfall:>0}&&Ui.HasAction("Restrukturierung prüfen"),"Letzte sieben Abende im Ratenplan");  // ↳ Ein Blick auf die Lücke löst keinen Verkauf aus.
        Ui.AuditPremium();Hit("Restrukturierung prüfen");yield return 0;Ui.AuditPremium();  // ↳ Freiwillige Entscheidung zwischen Verkauf und Abwarten.
        Open("");yield return 0;  // ↳ Ohne einen Auftrag endet später der Betrieb.
        // In der letzten Woche nennen Prognoseseite und Hofrat das Ende des Hofs am Abend von Tag 43 (BP-071.08, BP-072.06).
        // Bis zum 23.12. stand auf der Seite die Kasse des letzten Abends und im Vergleich „bleiben … ohne weitere Einnahmen“.
        var unchanged=ValleyStore.Encode(V);  // ↳ Seite und Vergleich buchen nichts.
        Open("ledger");yield return 0;Hit("Betrieb");yield return 0;Hit("Prognose");yield return 0;  // ↳ Auf dem echten Weg durch das Hofbuch.
        var closing=V.Forecast();  // ↳ Dieselbe Rechnung wie die Seite.
        Must(closing is {Closing:43,ClosingAfterSale:43}&&Ui.EnterpriseView.Tab==4&&Ui.CashShown=="Hof endet am Abend von Tag 43"&&  // ↳ Kachel „Kasse ohne Verkauf“.
            Ui.ForecastView.Sentences==V.ExplainForecast(closing).Count&&  // ↳ Alle Sätze stehen auf der Seite.
            V.ExplainForecast(closing).Contains("Ohne Verkäufe endet der Hof am Abend von Tag 43, weil dann eine ganze Woche keine Sanierungsrate geflossen ist."),  // ↳ Mit dem Grund.
            $"Prognose mit dem Ende des Hofs · {Ui.CashShown}");Ui.AuditPremium();  // ↳ Regelprüfung der Seite.
        Open("");yield return 0;Ui.Explain("bank");yield return 0;Hit("Folgen prüfen");yield return 0;Hit("Eigener Betrag");yield return 0;  // ↳ Eigene Ausgabe unter „Kosten und Folgen“ der Hofkasse.
        TypeAmount("help.expense","0,50");yield return 0;Hit("Eigene Woche prüfen");yield return 0;  // ↳ Ein kleiner Kauf mit 1 € in der Kasse.
        Must(Ui.AfterPurchase is {Closing:43}&&Ui.ExpenseWhy=="Ohne weitere Einnahmen endet der Hof am Abend von Tag 43, weil eine ganze Woche keine Sanierungsrate fließt."&&  // ↳ Das Ende vor der Kasse.
            unchanged.SequenceEqual(ValleyStore.Encode(V)),$"Hofrat mit dem Ende des Hofs · {Ui.ExpenseWhy}");Ui.AuditSheet();  // ↳ Ohne Buchung, Regelprüfung des Blatts.
        KeyPress(Key.Escape);yield return 0;Open("");yield return 0;  // ↳ Hilfe schließen, zurück zum Hof.
        GD.Print("OK SANIERUNGSPROGNOSE IM SPIEL · In der letzten Woche nennt die Kachel „Kasse ohne Verkauf“ „Hof endet am Abend von Tag 43“, die Prognose den Grund und der Vergleich einer eigenen Ausgabe von ",  // ↳ Eigene Zeile für den Nachweis.
            Euro.Show(.5m)," unter „Kosten und Folgen“ das Ende vor der Kasse, ohne Buchung");  // ↳ Fortsetzung.
        // Am letzten Abend ohne Rate nennen Kopf und Kassenstand der Hofkasse den Fehlbetrag bis 8,01 €, das Ruhefenster den Satz
        // des Kerns, und „Hofkasse öffnen“ führt zum Ratenplan (BP-072.06). Bis zum 23.12. stand im Kopf „Restkasse“ in Grün,
        // das Ruhefenster schwieg, und sein Weg zur Hofkasse führte zu den Steuern.
        for(int guard=0;guard<6&&V.F.Day<43;guard++)Must(V.Finish().Ok,"Tagesabschluss bis zum letzten Abend");  // ↳ Mit 1 € in der Kasse fließt keine Rate.
        Open("ledger");yield return 0;Hit("Hofkasse");yield return 0;Hit("Kassenstand");yield return 0;  // ↳ Kassenstand mit der Schätzung für heute Nacht.
        decimal lastGap=Financing.ProtectedCash+.01m-V.F.Money;  // ↳ Bis 8,01 € fehlt, was nicht in der Kasse liegt, Zahlungen davor gibt es hier keine.
        Must(V.F.Day==43&&V.ClosingDay()==43&&lastGap>0&&Ui.CashEstimate=="Fehlbetrag geschätzt   "+Euro.Show(lastGap)&&  // ↳ Kopf der Hofkasse.
            Ui.CashHint.StartsWith("Heute ist der letzte Abend ohne Sanierungsrate.",StringComparison.Ordinal),$"Letzter Abend im Kassenstand · {Ui.CashEstimate} · {Ui.CashHint}");Ui.AuditPremium();  // ↳ Hinweis und Regelprüfung.
        Open("day");yield return 0;Hit("Morgen");yield return 0;  // ↳ Ruhe bis morgen am letzten Abend.
        Must(Ui.RestInfo==V.NightBill(V.ForecastNight().Cost)&&Ui.RestInfo.StartsWith("Heute ist der letzte Abend ohne Sanierungsrate",StringComparison.Ordinal)&&Ui.HasAction("Hofkasse öffnen"),  // ↳ Derselbe Satz wie im Kern.
            "Ruhefenster am letzten Abend · "+Ui.RestInfo);Ui.AuditPremium();  // ↳ Regelprüfung mit dem Hinweis.
        Hit("Hofkasse öffnen");yield return 0;  // ↳ Zum Ratenplan mit der Restrukturierung.
        Must(Panel=="ledger"&&Ui.HasAction("Restrukturierung prüfen"),"Ruhefenster führt zum Ratenplan");  // ↳ Nicht zu den Steuern.
        GD.Print("OK SANIERUNGSABEND IM SPIEL · Kassenstand am letzten Abend mit „Fehlbetrag geschätzt   ",Euro.Show(lastGap),"“ und dem Ende des Hofs, Ruhefenster mit dem Satz des Kerns, „Hofkasse öffnen“ führt zum Ratenplan mit „Restrukturierung prüfen“");  // ↳ Eigene Zeile für den Nachweis.
        Open("");yield return 0;  // ↳ Zurück zum Hof, der Abend folgt.
        for(int guard=0;guard<90&&!V.FarmClosed;guard++)Must(V.Finish().Ok,"Tagesabschluss bis zur Betriebsaufgabe");  // ↳ Wiederholt den Schritt, solange guard<90&&!V.FarmClosed
        Simulate(.1f);yield return 0;yield return 0;  // ↳ Ruft Simulate mit .1f auf
        Must(V.FarmClosed&&V.Bank.Closed>=43&&Panel=="profiles"&&!Ui.HasAction("×")&&Note.StartsWith("Betriebsaufgabe an Tag "+V.Bank.Closed),  // ↳ Prüft V.FarmClosed&&V.Bank.Closed>…
            $"Nur Spielstände nach der Betriebsaufgabe · {Panel} · {Note}");  // ↳ Übergibt $"Nur Spielstände nach der Betriebsaufgabe…
        Ui.AuditPremium();  // ↳ Ruft Ui.AuditPremium auf
        var frozen=ValleyStore.Encode(V);  // ↳ Die beiden Registerkarten haben keine wirtschaftliche Wirkung.
        Hit("Bilanz und Chronik");yield return 0;Ui.AuditPremium();  // ↳ Zum tatsächlichen Abschlussabend.
        Must(Ui.HasAction("Schlussbilanz")&&Ui.HasAction("Hofchronik")&&!Ui.HasAction("Jetzt speichern"),"Zwei Abschlussseiten");  // ↳ Kein Überschreiben des letzten spielbaren Hofs.
        Hit("Hofchronik");yield return 0;Ui.AuditPremium();  // ↳ Vollständiger Eintrag statt abgeschnittener Kurzmeldung.
        KeyPress(Key.Escape);yield return 0;yield return 0;  // ↳ Die Auswahl der Spielstände muss offen bleiben.
        Must(Panel=="profiles"&&Ui.HasAction("Bilanz und Chronik")&&!Ui.HasAction("Figur anpassen"),"Rückkehr zur Platzwahl");  // ↳ Der geschlossene Betrieb bleibt eingefroren.
        Hit("Bilanz und Chronik");yield return 0;Hit("Hofchronik");yield return 0;Hit("Schlussbilanz");yield return 0;Hit("Zu den Speicherplätzen");yield return 0;  // ↳ Gegenprobe über die ausdrückliche Rückkehr.
        Must(frozen.SequenceEqual(ValleyStore.Encode(V)),"Abschlussansichten ohne neue Buchung oder Meldung");  // ↳ Eigentum, Zeit und Belege bleiben erhalten.
        GD.Print("OK SCHLUSSBILANZ 3D · Restrukturierung, Bauteilverkauf ohne Zusage, Bilanz, Chronik und beide Rückwege ohne Folgebuchung");  // ↳ Erst nach der Rückkehr zur Platzwahl belegt.
        int closedOn=V.F.Day;Open("");Simulate(.1f);yield return 0;yield return 0;  // ↳ Initialisiert closedOn mit V.F.Day
        Must(Panel=="profiles"&&V.F.Day==closedOn,"Kein Weiterspielen nach der Betriebsaufgabe");  // ↳ Prüft „Kein Weiterspielen nach der Betriebsaufgabe“
        GD.Print("OK BETRIEBSAUFGABE IM SPIEL · Schalter erst neben der Sanierung und anfangs aus, Vertrag nennt die Regel, Aufgabe an Tag ",V.Bank.Closed,", danach nur Laden oder ein neues Spiel, die Zeit steht still");  // ↳ Gibt "OK BETRIEBSAUFGABE IM SPIEL ·… aus
        LoadWorld(Valley.Create(263));Open("");yield return 0;  // ↳ Ruft LoadWorld mit Valley.Create(263) auf

        // Verschleiß und Wartung: the rule is switched on in the cold room, the cell shows its wear and the price of the
        // next service. A fresh cell needs none, a worn one is serviced, a failed one repaired, each booked once.
        phase="Betrieb Wartung";  // ↳ Setzt phase auf "Betrieb Wartung"
        V.F.Money=500;  // ↳ Setzt V.F.Money auf 500
        Must(V.Build("shed",new(4,3)).Ok,"Schuppen für die Kühlzelle");  // ↳ Prüft „Schuppen für die Kühlzelle“
        int coldId=V.At(new(4,3))!.Id;  // ↳ Initialisiert coldId mit V.At(new(4,3))!.Id
        Must(V.Install(coldId).Ok,"Kühlzelle");  // ↳ Prüft „Kühlzelle“
        Inspect(coldId,false);yield return 0;  // ↳ Ruft Inspect auf
        Hit("Kühltechnik");yield return 0;  // ↳ Löst „Kühltechnik“ im Test aus
        Hit("Kühlung Ausbau & Wartung");yield return 0;yield return 0;  // ↳ Die Wartungsregel und die Reparatur liegen auf der Ausbauseite.
        Must(!V.UpkeepRule&&!Ui.HasAction("Wartung"),"Ohne Regel keine Wartung");  // ↳ Prüft „Ohne Regel keine Wartung“
        Ui.Widget<CheckButton>("cold.wear").ButtonPressed=true;yield return 0;yield return 0;  // ↳ Setzt Ui.Widget<CheckButton>("cold… auf true
        Must(V.UpkeepRule&&!Ui.HasAction("Wartung"),"Frische Zelle braucht keine Wartung");  // ↳ Prüft „Frische Zelle braucht keine Wartung“
        Ui.AuditPremium();  // ↳ Ruft Ui.AuditPremium auf
        V.S.Upkeep!.Wear[coldId]=80;yield return 0;  // ↳ Setzt V.S.Upkeep!.Wear[coldId] auf 80
        decimal beforeService=V.F.Money;  // ↳ Initialisiert beforeService mit V.F.Money
        Hit("Wartung");yield return 0;  // ↳ Löst „Wartung“ im Test aus
        Must(V.WearOf(coldId)==0&&V.F.Money==beforeService-2.63m&&V.F.Log.Expense.GetValueOrDefault("Instandhaltung")==2.63m,"Wartung bucht einmal");  // ↳ Prüft „Wartung bucht einmal“
        V.S.Upkeep.Wear[coldId]=Valley.WearFail;yield return 0;  // ↳ Setzt V.S.Upkeep.Wear[coldId] auf Valley.WearFail
        Must(V.Broken(coldId)&&Ui.HasAction("Wartung"),"Ausgefallene Zelle zeigt die Reparatur");  // ↳ Prüft „Ausgefallene Zelle zeigt die Reparatur“
        Ui.AuditPremium();  // ↳ Ruft Ui.AuditPremium auf
        Hit("Wartung");yield return 0;  // ↳ Löst „Wartung“ im Test aus
        Must(!V.Broken(coldId)&&V.S.Upkeep.Repairs==1&&V.S.Upkeep.Spent==13.13m,"Reparatur");  // ↳ Prüft „Reparatur“
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Ruft LoadWorld auf
        Must(V.UpkeepRule&&V.S.Upkeep!.Services==1&&V.S.Upkeep.Repairs==1,"Wartung nach Speichern und Laden");  // ↳ Prüft „Wartung nach Speichern und Laden“
        GD.Print("OK WARTUNG IM SPIEL · Schalter im Kühlraum, frische Zelle ohne Wartung, Wartung 2,63 € und Reparatur 10,50 € je einmal gebucht, Regelprüfung der Bedienflächen, Speichern und Laden");  // ↳ Gibt "OK WARTUNG IM SPIEL · Schalter… aus
        Open("");phase="Werkzeugwartung";yield return 0;  // ↳ Auf demselben Hof die Verbindung zur gewählten Regel im Kühlraum prüfen.
        const string nozzle="werk.brause";  // ↳ Die Werkzeugwartung an einem Gerät mit eindeutigem Preis ablesen.
        Must(V.Checkout(V.QuoteBasket([new(nozzle,1),new("werk.pinsel",1),new("werk.sichel",1),new("werk.hippe",1),new("werk.gabel",1),new("werk.pinzette",1)])).Ok,"Sechs Werkzeuge kaufen");  // ↳ Die zweite Werkzeugseite muss erreichbar sein.
        for(int i=0;i<6&&V.FarmTools().Count()<6;i++){Must(V.CollectGoods().Ok,"Abholung der Werkzeuge");Drain();}  // ↳ Auch kleinere Ladungen bis zum Haus bringen.
        Must(V.FarmTools().Count()==6&&V.ToolWear(nozzle)==0,"Anlieferung ohne Verschleiß");  // ↳ Erst eine erfolgreiche Arbeit zählt.
        Cell workBed=new(0,0);Must(V.Order("hoe",workBed).Ok,"Beet für die Brause");Drain();  // ↳ Ein eigenes Beet bearbeiten.
        Must(V.Order("sow",workBed,"radish").Ok,"Saat für die Brause");Drain();  // ↳ Die unveränderte Kultur wird von Hand gepflegt.
        Must(V.Irrigate(workBed,workBed,1m).Ok,"Ein Liter mit Brause");Drain();  // ↳ Einen tatsächlichen Einsatz ausführen.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Open("");yield return 0;  // ↳ Die Wartung nach Laden prüfen.
        Open("ledger");yield return 0;Hit("Betrieb");yield return 0;Page("Anlagen",3);yield return 0;  // ↳ Zum gewohnten Anlagenverzeichnis wechseln.
        Hit("Werkzeuge am Hof");yield return 0;Ui.AuditPremium();  // ↳ Den Zustand auf der ersten Werkzeugseite lesen.
        Must(Ui.EnterpriseView.Rows==6&&Ui.HasAction("Werkzeug warten "+nozzle)&&V.ToolWear(nozzle)==1,"Die Brause hat einen Einsatz");  // ↳ Die Übernahme aus dem Spielstand in der Geräteliste prüfen.
        Hit("Werkzeuge am Hof weiter");yield return 0;Ui.AuditPremium();Hit("Werkzeuge am Hof zurück");yield return 0;  // ↳ Die sechste Position muss über die zweite Seite erreichbar sein.
        decimal toolCash=V.F.Money;Hit("Werkzeugverschleiß");yield return 0;  // ↳ Die gemeinsame Hofregel von der Geräteseite aus abschalten.
        Must(!V.UpkeepRule&&V.ToolWear(nozzle)==1&&!Ui.HasAction("Werkzeug warten "+nozzle),"Ohne Regel bleibt der alte Stand erhalten");  // ↳ Keine kostenlose Wartung durch Umschalten.
        Hit("Werkzeugverschleiß");yield return 0;Hit("Werkzeug warten "+nozzle);yield return 0;  // ↳ Beim Einschalten bleibt die bereits genutzte Brause wartbar.
        Must(V.F.Money==toolCash-.29m&&V.ToolWear(nozzle)==0&&V.S.Upkeep!.Spent==13.42m&&!Ui.HasAction("Werkzeug warten "+nozzle),"Werkzeug und Kühlung gemeinsam abgerechnet");  // ↳ Keine zweite Wartung derselben unbenutzten Brause.
        Hit("Zur Anlagenliste");yield return 0;Ui.AuditPremium();  // ↳ Zum bisherigen Anlagenverzeichnis zurückkehren.
        GD.Print("OK WERKZEUGPFLEGE 3D · sechs Geräte, zwei Seiten, Schalter wie im Kühlraum, Laden und einmal 0,29 € für die Brause");  // ↳ Die Wartung über das tatsächliche Hofbuch nachweisen.
        LoadWorld(Valley.Create(263));Open("");yield return 0;  // ↳ Ruft LoadWorld mit Valley.Create(263) auf

        // Liefervertrag: the village trade shows terms and outlook before signing, afterwards the state of the deliveries.
        phase="Betrieb Liefervertrag";  // ↳ Setzt phase auf "Betrieb Liefervertrag"
        V.F.Money=200;  // ↳ Setzt V.F.Money auf 200
        Open("village");yield return 0;  // ↳ Ruft Open mit "village" auf
        Hit("Liefervertrag");yield return 0;  // ↳ Löst „Liefervertrag“ im Test aus
        Ui.ChartGood("tomato");yield return 0;  // ↳ Ruft Ui.ChartGood mit "tomato" auf
        var terms=V.DealQuote("tomato");  // ↳ Initialisiert terms mit V.DealQuote("tomato")
        Must(Ui.DealView&&terms.Ok&&terms.Outlook=="Unrealistisch"&&Ui.HasAction("Liefervertrag schließen"),"Vertragsangebot mit Machbarkeit");  // ↳ Prüft „Vertragsangebot mit Machbarkeit“
        Must(Ui.DealRiskLine.Contains("Woche 1")&&Ui.DealRiskLine.EndsWith($"Tag {terms.First}"),"Ohne Ware ist der erste Abend gefährdet");  // ↳ Prüft die tatsächlich gezeichnete Warnung vor Abschluss.
        for(int i=0;i<terms.Units+1;i++){  // ↳ Liefert genau die erste Wochenmenge in einzelnen haltbaren Chargen.
            (V.F.Free(true)>0?V.F.Bag:V.F.House)["tomato"][terms.Grade]++;  // ↳ Hält den Bestand für das spätere Speichern konsistent.
            V.S.Lots.Add(new(V.F.Next++,"tomato",terms.Grade,1,V.F.Day,V.F.Day+Valley.ShelfLife("tomato")-1));  // ↳ Legt zu jedem Stück eine eigene Charge an.
        }  // ↳ Ende der Lagerfüllung.
        Ui.ChartGood("tomato");yield return 0;  // ↳ Aktualisiert das Angebot nach der gezielten Änderung des Testbestands.
        Must(Ui.DealRows.Select(w=>w.Expiring).SequenceEqual([0,1,0,0]),"Ein Reststück verfällt vor Woche zwei");  // ↳ Nur die nicht benötigte Tomate schafft es nicht bis zur zweiten Abholung.
        Must(Ui.DealRiskLine.Contains("Woche 2")&&Ui.DealRiskLine.EndsWith($"Tag {terms.First+Valley.DealEvery}")&&V.Deal==null&&V.F.Money==200,"Zweite Frist vor der Zusage ohne Buchung");  // ↳ Zeigt die erste verbleibende Lücke vor dem verbindlichen Klick.
        Ui.AuditPremium();  // ↳ Ruft Ui.AuditPremium auf
        Hit("Liefervertrag schließen");yield return 0;  // ↳ Löst „Liefervertrag schließen“ im Test aus
        Must(V.Deal is {Done:0,K:"tomato"} deal&&deal.Price==terms.Price&&deal.Next==terms.First&&!Ui.HasAction("Liefervertrag schließen"),"Vertrag geschlossen");  // ↳ Prüft „Vertrag geschlossen“
        Must(Ui.DealRows.Count==4&&Ui.DealRows[0].Balance==1&&Ui.DealRows[1].Expiring==1&&Ui.DealRiskLine.Contains("Erste Lücke in Woche 2"),"Erste Lücke nach Annahme unverändert");  // ↳ Kontrolliert den Wechsel vom Angebot zum laufenden Vertrag.
        Ui.AuditPremium();  // ↳ Ruft Ui.AuditPremium auf
        Hit("Kaufanfragen");yield return 0;  // ↳ Löst „Kaufanfragen“ im Test aus
        Must(!Ui.DealView,"Zurück zu den Anfragen");  // ↳ Prüft „Zurück zu den Anfragen“
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Ruft LoadWorld auf
        Must(V.Deal is {Done:0,K:"tomato"} signed&&signed.Next==terms.First,"Vertrag nach Speichern und Laden");  // ↳ Prüft „Vertrag nach Speichern und Laden“
        for(int day=V.F.Day;day<=terms.First+Valley.DealEvery;day++)Must(V.Finish().Ok,"Abholung und Ausfall am jeweiligen Abend");  // ↳ Verbraucht den vorhandenen Vorrat und lässt den zweiten Termin ausfallen.
        var remainingSave=ValleyStore.Encode(V);  // ↳ Sichert den Stand nach beiden Abholabenden vor dem erneuten Öffnen.
        LoadWorld(ValleyStore.Decode(remainingSave));Open("village");yield return 0;  // ↳ Ruft den Dorfhandel mit dem geladenen Vertrag auf.
        Hit("Liefervertrag");yield return 0;  // ↳ Wählt erneut die Wochenansicht statt der Kaufanfragen.
        Must(Ui.ChartProduct=="tomato","Zum Vertrag nach dem Laden den passenden Marktpreis zeigen");  // ↳ Das Preisdiagramm öffnet mit der Vertragsware.
        Ui.ChartGood("radish");yield return 0;  // ↳ Lässt einen bewussten Warenvergleich zu.
        Must(Ui.ChartProduct=="radish"&&V.Deal?.K=="tomato","Freie Marktauswahl ändert den Vertrag nicht");  // ↳ Die Preisansicht bindet keine neue Ware.
        Open("");yield return 0;Open("village");yield return 0;  // ↳ Öffnet den noch ausgewählten Vertragsreiter erneut.
        Must(Ui.ChartProduct=="tomato","Beim erneuten Öffnen wieder die Vertragsware auswählen");  // ↳ Auch der Direkteinstieg zeigt die richtige Ware.
        Must(V.Deal is {Done:1,Missed:1}&&Ui.DealRows.Count==2&&Ui.DealRows[0]==new DealWeek(3,terms.First+2*Valley.DealEvery,0,0,terms.Units,new(0,0,terms.Units))&&  // ↳ Die dritte Vertragswoche startet ohne Restschuld oder bereits verbrauchte Ware.
            Ui.DealRows[1]==new DealWeek(4,terms.Last,0,0,2*terms.Units,new(0,0,terms.Units))&&Ui.DealRiskLine.Contains("Erste Lücke in Woche 3"),"Offene Wochen drei und vier nach Laden");  // ↳ Prüft die gezeichneten Werte und die erste noch gefährdete Frist.
        Must(!Ui.HasAction("Liefervertrag schließen")&&remainingSave.SequenceEqual(ValleyStore.Encode(V)),"Vertragsansicht ohne erneute Zusage oder Buchung");  // ↳ Bestätigt die rein lesende Ansicht am gespeicherten Spielzustand.
        Ui.AuditPremium();  // ↳ Prüft die aktiven Bedienflächen auch mit nur noch zwei Wochen.
        LoadWorld(Valley.Create(263));Open("");yield return 0;  // ↳ Startet ohne vorherige Lagerbestände oder Vertrag.
        V.F.Seeds["tomato"]++;  // ↳ Sichert die Saat für das einzelne Vertragsbeet.
        Must(Act(V.Order("hoe",new(0,0))),"Vertragsbeet");Drain();  // ↳ Legt ein echtes Beet an.
        Must(Act(V.Order("sow",new(0,0),"tomato")),"Vertragssaat");Drain();  // ↳ Besät die Fläche mit der Vertragsware.
        var thirsty=V.F.Tiles.Single();  // ↳ Genau dieses Beet liefert zum ersten Termin.
        thirsty.Age=thirsty.Definition.Days-Valley.DealLead;thirsty.Water=false;thirsty.Soil.SetMoisture(0);  // ↳ Ohne heutiges Gießen verschiebt sich die früheste Reife.
        Open("village");yield return 0;Hit("Liefervertrag");yield return 0;Ui.ChartGood("tomato");yield return 0;  // ↳ Ruft die Vorschau über den Dorfhandel auf.
        Must(Ui.DealRows[0].WaterRisk>0&&Ui.DealHarvestNote.Contains("ohne Wasser heute"),"Trockenes Beet gefährdet den ersten Termin");  // ↳ Der Hinweis steht neben den echten Wochenwerten.
        Ui.AuditPremium();Hit("Liefervertrag schließen");yield return 0;  // ↳ Kontrolliert die verfügbare Breite vor der Zusage.
        Must(V.Deal!=null&&Ui.DealRows[0].WaterRisk>0,"Warnung im laufenden Vertrag");  // ↳ Auch nach Annahme bleibt die Pflege nötig.
        Open("");yield return 0;Must(Act(V.Order("water",new(0,0))),"Vertragsbeet gießen");Drain();  // ↳ Der reale Gießauftrag behebt das Defizit.
        Open("village");yield return 0;Hit("Liefervertrag");yield return 0;  // ↳ Öffnet die laufende Lieferung nach Erledigung erneut.
        Must(Ui.DealRows[0] is {WaterRisk:0,Growing:>0}&&Ui.DealHarvestNote.Contains("Einlagerung"),"Gießen beseitigt das Wasserrisiko, Ernte bleibt geschätzt");  // ↳ Die Ernte wird weiterhin nicht als Bestand verbucht.
        LoadWorld(Valley.Create(263));Open("");yield return 0;  // ↳ Beginnt die Zeitprobe ohne Vorbelegung des Korbs.
        var timely=V.DealQuote("tomato");Must(V.SignDeal(timely).Ok,"Vertrag für den Zeitvergleich");  // ↳ Verwendet dieselbe fällige Menge wie im Kern.
        while(V.F.Day<timely.First)Must(V.Finish().Ok,"Zum ersten Abholtag");  // ↳ Keine Vorwegnahme künftiger Standorte und Schichten.
        V.F.Seeds["tomato"]++;Must(Act(V.Order("hoe",new(0,0))),"Zeitprobe Beet");Drain();  // ↳ Legt am Abholtag ein echtes Beet an.
        Must(Act(V.Order("sow",new(0,0),"tomato")),"Zeitprobe Saat");Drain();  // ↳ Der Weg vom Beet zum Haus gehört zur Rechnung.
        var readyToday=V.F.Tiles.Single();readyToday.Age=readyToday.Definition.Days;  // ↳ Gibt für die Zeitprobe nur die Reife vor.
        void AddTomato(){  // ↳ Legt ein zusätzliches freies Stück in Vertragsgüte ins Lager.
            V.F.Bag["tomato"][1]++;  // ↳ Verbucht die Ware im Korb des Hofbestands.
            V.S.Lots.Add(new(V.F.Next++,"tomato",1,1,V.F.Day,V.F.Day+Valley.ShelfLife("tomato")-1));  // ↳ Legt dieselbe Menge als frische Charge an.
        }  // ↳ Ende der Vergleichscharge.
        for(int i=1;i<timely.Units;i++)AddTomato();  // ↳ Bis zur vollständigen Deckung fehlt genau eine Tomate.
        Open("village");yield return 0;Hit("Liefervertrag");yield return 0;  // ↳ Öffnet den Vertrag mit anfänglich ausreichender Zeit.
        Must(Ui.DealTimeLine.Contains("Ernte und Rückweg"),"Rücktransport gehört zur Schätzung");  // ↳ Eine persönliche Ernte könnte noch rechtzeitig eintreffen.
        V.F.Minutes=1439.95;Open("village");yield return 0;  // ↳ Derselbe Vertrag nach verstrichener Zeit und ohne geänderte Ware.
        Must(Ui.DealTimeLine.Contains("Zeit knapp")&&!V.Busy,"Kurz vor Mitternacht warnen, keinen Auftrag starten");  // ↳ Zeigt die Zeitwarnung ohne Reservierung.
        Ui.AuditPremium();AddTomato();Open("village");yield return 0;  // ↳ Eine weitere freie Charge ersetzt den Weg.
        Must(Ui.DealTimeLine==""&&V.Deal is {Done:0,Missed:0},"Ausreichender Vorrat entfernt den Zeithinweis vor der Abholung");  // ↳ Der Termin bleibt offen.
        AddTomato();var tradeSave=ValleyStore.Encode(V);LoadWorld(ValleyStore.Decode(tradeSave));  // ↳ Ein Stück über der heutigen Zusage nach einem echten Ladevorgang.
        Open("shop");yield return 0;Hit("Charge tomato 1");yield return 0;Ui.AuditPremium();  // ↳ Die volle Traglast würde einen Teil des Vertragsvorrats verbrauchen.
        Must(Ui.ShopDealStock.Contains($"{timely.Units+1} frei")&&Ui.HasAction("Verkaufsmenge kürzen"),"Haltbarer Vorrat vor dem Verkauf");  // ↳ Das reife Beet zählt erst nach Einlagerung.
        Hit("Verkaufsmenge kürzen");yield return 0;  // ↳ Ändert nur die Auswahl.
        Must(Amount==1&&!Ui.HasAction("Verkaufsmenge kürzen"),"Genau ein Stück über dem Bedarf");  // ↳ Die reduzierte Fahrt verschlechtert die Deckung nicht.
        Hit("Vorrat zum Vertrag");yield return 0;Ui.AuditPremium();  // ↳ Zeigt die vollständige Terminfolge.
        Must(Panel=="village"&&Ui.DealView&&Ui.DealByEvening&&Ui.ChartProduct=="tomato"&&Ui.DealRows[0].Evening.Stock==timely.Units+1,"Vom Vorrat zur richtigen Abendansicht");  // ↳ Derselbe freie Vorrat erscheint im Plan.
        Hit("Zum Handel");yield return 0;  // ↳ Nutzt den bestehenden Rückweg.
        Must(Panel=="shop"&&Amount==1&&tradeSave.SequenceEqual(ValleyStore.Encode(V)),"Gekürzte Auswahl ohne Buchung erhalten");  // ↳ Weder Verkauf noch Abholung auslösen.
        GD.Print("OK VERTRAGSVORRAT IM SPIEL · ein Stück über Soll nach Laden, Menge kürzen, Abendansicht und Rückweg ohne Buchung");  // ↳ Kennzeichnet den geprüften Bedienweg.
        LoadWorld(Valley.Create(263));Open("");yield return 0;  // ↳ Bereitet die Frostprobe mit einer eigenen Farm vor.
        var picking=V.DealQuote("tomato",new(2,1),true);Must(V.SignDeal(picking).Ok,"Teilmenge für die heutige Ernte");  // ↳ Zwei beteiligte Abende halten die Zusage nach der ersten Abholung offen.
        while(V.F.Day<picking.First)Must(V.Finish().Ok,"Tag vor der Teilernte");  // ↳ Heute muss die Ernte zurück ins Haus.
        V.F.Seeds["tomato"]++;Must(Act(V.Order("hoe",new(0,0))),"Beet für zwei weitere Stücke");Drain();  // ↳ Kurzer Weg am Haus.
        Must(Act(V.Order("sow",new(0,0),"tomato")),"Saat für die Teilernte");Drain();  // ↳ Die Ernte nutzt die tatsächliche Kultur.
        var little=V.F.Tiles.Single();little.Age=little.Definition.Days;AddTomato();  // ↳ Zwei Stück reif, ein Stück im Haus, sechs fällig.
        var harvestSave=ValleyStore.Encode(V);LoadWorld(ValleyStore.Decode(harvestSave));yield return 0;  // ↳ Der Hinweis entsteht aus dem geladenen Hof.
        Open("village");yield return 0;if(!Ui.DealView){Hit("Liefervertrag");yield return 0;}  // ↳ Der Zeitvergleich steht unter dem Abholplan.
        Hit("Vertrag je Abend");yield return 0;Ui.AuditPremium();  // ↳ Die einzelne Abholung zeigt die tatsächlich erreichbare Menge.
        Must(Ui.DealTripLine.Contains("Teilernte +2")&&Ui.DealTripLine.Contains("danach fehlen 3")&&Ui.DealTimeLine.Contains("Ernte und Rückweg")&&  // ↳ Menge und Weg müssen gemeinsam sichtbar sein.
            Ui.DealRows[0].Evening.ExpectedPickup==3&&harvestSave.SequenceEqual(ValleyStore.Encode(V)),"Teilernte und fehlende Stücke ohne Buchung");  // ↳ Die Vorschau gibt keinen Auftrag.
        V.F.Minutes=1439.95;Open("village");yield return 0;Ui.AuditPremium();  // ↳ Zeit bis Tagesende verkürzen, ohne die Menge zu ändern.
        Must(Ui.DealTripLine.Contains("Teilernte +2")&&Ui.DealTimeLine.Contains("Zeit knapp")&&!V.Busy,"Auch vor einer späten Teilernte warnen");  // ↳ Keine automatische Fahrt.
        LoadWorld(Valley.Create(263));Open("");yield return 0;  // ↳ Die nachfolgende Frostprobe hat wieder einen eigenen Hof.
        GD.Print("OK TEILERNTE IM SPIEL · Termin heute mit zwei zusätzlichen Stück und drei fehlenden · Wegschätzung und Zeitwarnung nach Laden");  // ↳ Sichtbarer Nachweis der Teilernte.
        Must(V.SetChainRules(0,0,1).Ok,"Frostregel für den Vertragsvergleich");  // ↳ Trennt die heutige Frostwirkung von weiteren Wetterfolgen.
        for(int i=1;i<=56;i++){V.F.Forecast=i==56?"sun":i%3==0?"rain":"cloud";Must(V.Finish().Ok,"Zweiter Frühling im Dorfhandel");}  // ↳ Lässt die Schonzeit regulär enden.
        V.F.Money=400;V.F.Seeds["tomato"]++;  // ↳ Die Bedingungen entsprechen der Gegenprobe im Kern.
        Must(Act(V.Order("hoe",new(0,0))),"Frostprobe Beet");Drain();  // ↳ Bereitet ein Freilandbeet vor.
        foreach(int frame in SeedFrostChecks())yield return frame;  // ↳ Vor der Aussaat dieselbe Kälteprognose im Saatplan prüfen.
        Must(Act(V.Order("sow",new(0,0),"tomato")),"Frostprobe Saat");Drain();  // ↳ Sät die Vertragsware aus.
        var coldBed=V.F.Tiles.Single();coldBed.Age=coldBed.Definition.Days-Valley.DealLead;  // ↳ Die Reife fällt genau auf den ersten Abholabend.
        coldBed.Water=false;coldBed.Soil.SetMoisture(0);  // ↳ Dieselbe Ernte ist durch Wassermangel und Kälte gefährdet.
        var coldDeal=V.DealQuote("tomato");  // ↳ Verwendet die echte Liefermenge des Abnehmers.
        for(int i=1;i<coldDeal.Units;i++)AddTomato();  // ↳ Genau ein benötigtes Stück ist noch auf dem Beet.
        Open("village");yield return 0;Hit("Liefervertrag");yield return 0;Ui.ChartGood("tomato");yield return 0;  // ↳ Öffnet das unverbindliche Angebot.
        Must(Ui.DealRows[0] is {WarnWater:true,WarnFrost:true,NightRisk:1}&&Ui.DealHarvestNote.Contains("F Frost")&&Ui.DealHarvestNote.Contains("W Wassermangel"),"Gemeinsames Risiko für dasselbe Stück");  // ↳ Der Plan zählt die zwei Ursachen nur einmal.
        Ui.AuditPremium();Hit("Liefervertrag schließen");yield return 0;  // ↳ Die Warnung verhindert keine freiwillige Zusage.
        Open("");yield return 0;Must(Act(V.Order("water",new(0,0))),"Frostbeet gießen");Drain();  // ↳ Eine echte Pflegehandlung beseitigt nur das Wasserrisiko.
        Open("village");yield return 0;Hit("Liefervertrag");yield return 0;  // ↳ Der Vertrag zeigt den neuen Zustand desselben Beets.
        Must(Ui.DealRows[0] is {WarnWater:false,WarnFrost:true,NightRisk:1}&&Ui.DealHarvestNote.Contains("Frostrisiko heute Nacht"),"Frost bleibt nach Gießen bestehen");  // ↳ Kein Wetterversprechen für spätere Nächte.
        Must(V.Overview().Single(l=>l.Key=="freight").Cause.Contains("Frost"),"Gleiche Frostwarnung im Hofbuch");  // ↳ Der Sprung zum Vertrag erklärt dieselbe Gefahr.
        AddTomato();Open("village");yield return 0;  // ↳ Die letzte freie Lagereinheit ersetzt die Ernte.
        Must(Ui.DealRows.All(w=>w.NightRisk==0)&&Ui.DealHarvestNote.Contains("Einlagerung"),"Passende Ersatzware hebt die Warnung auf");  // ↳ Der tatsächliche Frost auf dem Beet löst keine pauschale Warnung aus.
        foreach(int frame in DealCycleChecks())yield return frame;  // ↳ Prüft zusätzlich die Wahl und die laufenden Termine nach dem Laden.
        foreach(int frame in ColdContractChecks())yield return frame;  // ↳ Kühllager und Hausabholung gemeinsam prüfen.
        foreach(int frame in ReservedSaleChecks())yield return frame;  // ↳ Auch ein frei gewähltes Gebot muss den zweiten Abnehmer beachten.
        foreach(int frame in ServiceBudgetChecks())yield return frame;  // ↳ Freiwillige Kosten mit den späteren Buchungen abgleichen.
        foreach(int frame in PickupBudgetChecks())yield return frame;  // ↳ Die alternative Vorschau für die kommenden sieben Tage mit der Vertragskarte abgleichen.
        foreach(int frame in StakeChecks())yield return frame;  // ↳ Freiwillige Bonus- und Strafwahl vor der Laufzeitprobe prüfen.
        foreach(int frame in LongSeriesChecks())yield return frame;  // ↳ Die größte Zahl an Abenden und den Rückweg zum Wochenplan prüfen.
        foreach(int frame in MarketRateChecks())yield return frame;  // ↳ Die neue Auswahl und frühere Einnahmen in derselben Karte prüfen.
        foreach(int frame in FollowOfferChecks())yield return frame;  // ↳ Prüft die freiwillige Fortsetzung vor der Kündigungsprobe.
        foreach(int frame in EndAgreementChecks())yield return frame;  // ↳ Die Kündigung vor dem regulären Parallelvertrag prüfen.
        foreach(int frame in ParallelDealChecks())yield return frame;  // ↳ Prüft mehrere Zusagen vor den bisherigen Einzelmengen.
        foreach(int frame in DealQuantityChecks())yield return frame;  // ↳ Kontrolliert die freie Menge und die Abrechnung nach dem Laden.
        foreach(int frame in DealFirstChecks())yield return frame;  // ↳ Prüft anschließend den Vorlauf und die Haltbarkeit am ersten Abholabend.
        foreach(int frame in RequestDeadlineChecks())yield return frame;  // ↳ Eine echte Kaufanfrage vor der Hausabholung prüfen.
        foreach(int frame in OccasionChecks())yield return frame;  // ↳ Anlass der Anfrage im Dorfhandel und im Talboten (BP-065.30).
        foreach(int frame in SaleDeadlineChecks())yield return frame;  // ↳ Prüft die Folgefrist am echten Marktangebot.
        foreach(int frame in StandDeadlineChecks())yield return frame;  // ↳ Prüft den Hofstand und die bestehende Fehlmenge bei Teilabholung.
        foreach(int frame in LiveOfferChecks())yield return frame;  // ↳ Prüft Änderungen bis zum letzten Klick.
        GD.Print("OK LIEFERVERTRAG IM SPIEL · Frost und Wasser für dasselbe Stück, Entwarnung durch Ersatzware · Zeit knapp vor Mitternacht, Entwarnung durch Lagerware · Ein Reststück verfällt vor Woche zwei · Wasserrisiko vor und nach Zusage, nach Gießen behoben · Bedingungen und Machbarkeit im Dorfhandel, erste Lücke von Woche 1 auf 2 verschoben, Vertrag einmal geschlossen, Regelprüfung der Bedienflächen, Speichern und Laden · offene Wochen 3 und 4, erste Lücke in Woche 3");  // ↳ Bestätigt den verbleibenden Wochenplan im geladenen Dorfhandel.
        LoadWorld(Valley.Create(263));Open("");yield return 0;  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
    }  // ↳ Ende von EnterpriseChecks
}  // ↳ Ende von Main
