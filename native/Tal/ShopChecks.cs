using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Kontrolliert die Angebotszeilen mit der geladenen Spielschrift.
{  // ↳ Beginn der Regalprüfung.
    internal (SeedOutlet Plan,OutletPickup Evening)? DisplayedOutlet {get;private set;}  // ↳ Hält im Test nur die vom Abholfenster wirklich gezeichnete Zeile fest.
    internal int ViewedSeedPage=>seedPage;  // ↳ Liest für die Rückwegprobe die Listenposition unabhängig von der gewählten Kultur.
    internal int AuditStorePane(string tab){  // ↳ Misst den echten Fensterrahmen und die sichtbaren Reiter.
        if(WindowCard() is not {} card||card.Size.X>980||card.Position.X-CentreOffset.X<540)throw new InvalidOperationException("Fachmarkt verdeckt zu viel Karte · "+tab);  // ↳ Links bleibt mindestens ein Drittel des Grundlayouts frei.
        if(clipped.Count!=0)throw new InvalidOperationException("Gekürzte Fachmarktziele · "+string.Join(", ",clipped));  // ↳ Große Schrift muss auch auf dynamischen Reiterbeschriftungen passen.
        var selected=Faces.Where(f=>f.Role==FaceRole.Tab&&f.Mode.HasFlag(FaceMode.Selected)).Select(f=>f.Id);  // ↳ Vergleicht die sichtbaren Reitermarkierungen mit dem bedienten Ziel.
        if(tab!=""&&!selected.SequenceEqual([tab]))throw new InvalidOperationException("Reitermarkierung · "+tab+" · "+string.Join(", ",selected));  // ↳ Pro Aufgabe ist genau ein Reiter aktiv.
        return AuditPremium();  // ↳ Alle Eingabefelder und Trefferflächen müssen erreichbar bleiben.
    }  // ↳ Die allgemeine Überlagerungsprüfung bleibt zusätzlich aktiv.
    internal (string State,string Detail) CheckShelfOption(){  // ↳ Nutzt den aktuell angezeigten Regalplan.
        var text=ShelfOption(ShownShelf??throw new InvalidOperationException("Regalansicht fehlt."));  // ↳ Keine Berechnung für ein verdecktes Fenster.
        if(StylePrefs.Text!=120||Body.GetHeight(19)>30||Body.GetStringSize(text.State,fontSize:19).X>894||Body.GetStringSize(text.Detail,fontSize:19).X>894)  // ↳ Die Schriftgröße ist auf 16 plus drei Punkte begrenzt.
            throw new InvalidOperationException($"Regalvergleich bei großer Schrift prüfen · {text}");  // ↳ Zeigt die betroffene Zeile im Fehlerfall.
        AuditPremium();return text;  // ↳ Prüft zusätzlich alle Schaltflächen und Eingabefelder auf Überschneidungen.
    }  // ↳ Ende der Schriftprobe.
}  // ↳ Ende der Oberflächenprüfung.

public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    IEnumerable<int> ShelfOrderChecks(){  // ↳ Verfolgt Anfrage, Lieferzusage und bezahlte Ware über das Ende eines Angebots hinweg.
        phase="Regalvergleich";int previous=Desk.Text;Desk.Text=120;  // ↳ Nutzt die größte Schrift für alle Zustände.
        var farm=Valley.Create(263);farm.F.Options.Length=7;farm.F.Money=2000;farm.S.Barrow=true;  // ↳ Die Schubkarre genügt für die spätere Abholung.
        var sale=Enumerable.Range(1,12).Select(farm.OfferOfWindow).First(o=>o is {Supplier.Key:"land"})!;  // ↳ Verwendet die echte Kalenderaktion des Landhandels.
        while(farm.F.Day<sale.Until)Must(farm.Finish().Ok,"Letzter Angebotstag");  // ↳ Die Lieferung erfolgt erst nach dem Angebot.
        LoadWorld(farm);Open("");yield return 0;  // ↳ Übergibt den vorbereiteten Hof an das laufende Spiel.
        Must(V.Checkout(V.QuoteBasket([new("compost",2)])).Ok&&V.CollectGoods().Ok,"Zwei Kompostbeutel kaufen");Drain();  // ↳ Erzwingt echten Nachschub unabhängig von der Vorbestellung.
        IEnumerable<int> Article(int count){  // ↳ Öffnet den Katalog über den Lieferanten.
            Inspect(V.Market.Id,true);yield return 0;Hit("Fachmarkt");yield return 0;Hit("Lieferplan");yield return 0;  // ↳ Prüft den normalen Bedienweg.
            Hit("Lieferant land");yield return 0;Hit("Artikel compost");yield return 0;  // ↳ Wählt den rabattierten Artikel.
            Ui.Widget<HSlider>("retail.count").Value=count;yield return 0;yield return 0;  // ↳ Die Menge ist eine Anfrage ohne Zahlung.
        }  // ↳ Ende der Artikelauswahl.
        foreach(int frame in Article(20))yield return frame;  // ↳ Fragt mehr als die sechzehn Regalplätze an.
        var request=V.QuotePreorder("compost",20);var before=ValleyStore.Encode(V);  // ↳ Die Vorschau selbst darf keine Buchung erzeugen.
        string amount=Bloom.Euro.Show(request.Price),saved=Bloom.Euro.Show(V.ListPrice("compost",20)-request.Price);  // ↳ Vergleicht dieselbe Menge und denselben Artikel.
        Hit("Lieferplan");yield return 0;Hit("Regal & Nachschub");yield return 0;  // ↳ Vergleicht beide Beschaffungswege.
        var ask=Ui.CheckShelfOption();  // ↳ Prüft auch die Textbreite bei maximaler Schrift.
        Must(Ui.ShownShelf is {Available:14,Shortfall:4,OfferEnds:true}&&ask.State.Contains("Anfrage")&&ask.State.Contains(amount)&&  // ↳ Zwei nachgelieferte Beutel reichen nicht für zwanzig.
            ask.State.Contains("Tag "+request.Day)&&ask.Detail.Contains(saved)&&before.SequenceEqual(ValleyStore.Encode(V)),"Anfrage mit Preis ohne Bestellung");  // ↳ Keine automatische Vorbestellung.
        Hit("Zurück zum Artikel");yield return 0;Hit("Vorbestellen");yield return 0;  // ↳ Nur die ausdrückliche Bestätigung bindet den Angebotspreis.
        Ui.Widget<HSlider>("retail.count").Value=22;yield return 0;yield return 0;  // ↳ Ändert nur den heutigen Wunsch.
        Hit("Vorbestellung ansehen");yield return 0;Hit("Regal & Nachschub");yield return 0;  // ↳ Öffnet die bestehende Zusage.
        var booked=Ui.CheckShelfOption();  // ↳ Die neue Menge ersetzt die Zusage nicht.
        Must(booked.State.Contains("Vorbestellt · 20 Stück")&&booked.State.Contains(amount)&&booked.Detail.Contains("fehlen 2 Stück")&&Ui.ShownShelf?.Shortfall==6,"Zusage und Regallücke getrennt");  // ↳ Sechs fehlen im Regal, zwei in der Vorbestellung.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Open("");yield return 0;  // ↳ Prüft den gebundenen Preis nach dem Laden.
        for(int i=0;i<Valley.MaxPreorderWait&&V.PreorderOf("compost") is {Ready:false};i++)Must(V.Finish().Ok,"Lieferung abwarten");  // ↳ Berücksichtigt eine mögliche Verzögerung.
        foreach(int frame in Article(22))yield return frame;  // ↳ Der laufende Regalpreis hat sich inzwischen geändert.
        Hit("Vorbestellung ansehen");yield return 0;Hit("Regal & Nachschub");yield return 0;  // ↳ Zeigt den tatsächlich zugesagten Abholpreis.
        var ready=Ui.CheckShelfOption();decimal money=V.F.Money;  // ↳ Hält den Geldstand vor der Zahlung fest.
        Must(V.PreorderOf("compost") is {Ready:true} p&&ready.State.Contains("abholbereit bis Tag "+p.Until)&&ready.State.Contains(amount)&&  // ↳ Die Haltefrist beginnt am echten Liefertag.
            ready.Detail.Contains(saved)&&V.ShelfPrice("compost",20)>request.Price&&V.OnShelf("compost")==16,"Regal aufgefüllt und Angebotspreis erhalten");  // ↳ Die zwanzig Beutel an der Ausgabe kommen nicht ins Regal.
        Hit("Vorbestellungen");yield return 0;yield return 0;  // ↳ Trennt den Lieferstand vom bestätigten Auftrag.
        Ui.AuditStorePane("Vorbestellungen");  // ↳ Auch mit großer Schrift bleiben Zahlungs- und Stornotasten getrennt.
        Hit("Vorbestellung bezahlen");yield return 0;  // ↳ Bucht den bestätigten Preis.
        Must(Ui.HasAction("Abholung starten")&&!Ui.Shows("Vorbestellungen"),"Nach Zahlung erscheint die Abholung");  // ↳ Der leere Auftragsreiter darf nicht stehen bleiben.
        Must(Ui.RoleOf("Abholung starten")==FaceRole.Primary&&Ui.RoleOf("Vorbestellen")==FaceRole.Secondary,  // ↳ Der verbliebene Mengenentwurf darf die bezahlte Abholung nicht verdrängen.
            "Abholung vor erneuter Vorbestellung");  // ↳ Die Bestellung über Regalgröße bleibt als Nebenhandlung verfügbar.
        Hit("Regal & Nachschub");yield return 0;  // ↳ Prüft die bereits bezahlte Menge erneut im Regalvergleich.
        Must(Ui.CheckShelfOption().State.Contains("Bezahlt · 20 Stück")&&V.F.Money==money-request.Price&&V.Preorders.Count==0,"Zahlung einmalig");  // ↳ Eine bezahlte Bestellung ist keine Anfrage.
        Hit("Marktkorb");yield return 0;  // ↳ Kehrt zum belegten Transport zurück.
        Hit("Abholung starten");Drain();yield return 0;  // ↳ Holt die Bestellung vollständig ab.
        Must(V.PendingPurchase==null&&V.InStore("compost")==22&&V.OnShelf("compost")==16,"Getrennte Bestände nach Abholung");  // ↳ Beide Lieferwege enden an ihrem tatsächlichen Ziel.
        Desk.Text=previous;GD.Print($"OK REGALVERGLEICH 3D · 14 im Regal, 2 nachgeliefert, 20 vorbestellt zu {amount}, {saved} unter Liste, 22 gewünscht, Abholung und Schrift 120 %");  // ↳ Stellt die ursprüngliche Schriftgröße wieder her.
    }  // ↳ Ende der Vorbestellprobe.
    IEnumerable<int> SettleAndCarry(string back=""){  // ↳ Definiert SettleAndCarry mit Rückgabetyp IEnumerable<int>
        Hit("Fachmarkt bezahlen");yield return 0;  // ↳ Löst „Fachmarkt bezahlen“ im Test aus
        Must(V.PendingPurchase is {OnBoard:0,Delivered:0},"Ware muss am Markt warten");  // ↳ Prüft „Ware muss am Markt warten“
        Hit("Abholung starten");Drain();yield return 0;  // ↳ Löst „Abholung starten“ im Test aus
        Must(V.PendingPurchase==null&&V.Player.At==V.Home.Door,"Ware ins Haus");  // ↳ Prüft „Ware ins Haus“
        World.Follow=false;  // ↳ Setzt World.Follow auf false
        if(back!=""){Open(back);yield return 0;}  // ↳ Führt den Zweig aus, wenn back!=""
    }  // ↳ Ende von SettleAndCarry
    IEnumerable<int> SeedOutletChecks(int area){  // ↳ Nutzt den echten, noch nicht bezahlten Erbsenplan vor dem Wechsel in den Fachmarkt.
        var saved=ValleyStore.Encode(V);var camera=World.Target;int previous=Desk.Text;  // ↳ Ein Vergleich aller gespeicherten Werte erkennt auch unsichtbare Buchungen.
        Desk.Text=120;yield return 0;  // ↳ Die beiden benachbarten Handlungen mit großer Schrift prüfen.
        int controls=Ui.AuditPremium();  // ↳ Erfasst Überschneidungen und Ausreißer auf dem Saatplan.
        Hit("Absatz prüfen");yield return 0;  // ↳ Erst die Schaltfläche öffnet die freiwillige Vorschau.
        Must(!Ui.HasAction("Saatliste prüfen")&&!Ui.HasAction("Aussaat freigeben")&&Ui.HasAction("Zum Saatplan"),"Absatz ohne Kauf und Aussaat");  // ↳ Verdeckte Handlungen dürfen nicht erreichbar bleiben.
        controls+=Ui.AuditPremium();  // ↳ Prüft die Übersicht mit den drei Quellen.
        foreach(string source in new[]{"Absatz Ernte","Absatz Lager","Absatz Abholung"}){  // ↳ Jeder fachliche Wert muss in seine Erläuterung führen.
            Hit(source);yield return 0;  // ↳ Die Prüfung nutzt dieselben Schaltflächen wie die Hofleitung.
            Must(Ui.HasAction("Zur Absatzübersicht")&&!Ui.HasAction("Zum Saatplan"),"Quelle öffnen · "+source);  // ↳ Die Quelle erhält eine eigene Rückstufe.
            controls+=Ui.AuditPremium();  // ↳ Auch in den drei Detailansichten müssen alle Bedienflächen erreichbar sein.
            if(source=="Absatz Lager")KeyPress(Key.Escape);else Hit("Zur Absatzübersicht");  // ↳ Taste und Schaltfläche führen beide zurück.
            yield return 0;  // ↳ Neu gezeichnete Ziele vor der nächsten Aktion abwarten.
        }  // ↳ Ende der Quellenprobe.
        Hit("Zum Saatplan");yield return 0;  // ↳ Rückkehr zur selben gemerkten Fläche.
        Hit("Absatz prüfen");yield return 0;KeyPress(Key.Escape);yield return 0;  // ↳ Auch Escape darf nicht direkt bis zur allgemeinen Saatwahl springen.
        Must(Ui.PlanningSeed&&Ui.HasAction("Saatliste prüfen")&&V.Diary.Sowing?.Site==area&&Crop=="pea"&&Density==1&&World.Target==camera,"Rückkehr zur Erbsensaat");  // ↳ Ansicht, Dichte und Beet bleiben erhalten.
        Must(!V.Busy&&saved.SequenceEqual(ValleyStore.Encode(V)),"Absatzprüfung verändert den Hof");  // ↳ Zeit, Kasse, Ware und Aufträge müssen vollständig übereinstimmen.
        Desk.Text=previous;yield return 0;  // ↳ Für den anschließenden Einkauf die ursprüngliche Schriftgröße wiederherstellen.
        GD.Print($"OK SAATABSATZ 3D · Erbsen, drei Quellen, Rückweg per Taste und Schaltfläche, Hof unverändert · {controls} Bedienflächen");  // ↳ Nur den abgeschlossenen Bedienweg belegen.
    }  // ↳ Ende der Absatzprüfung im Spiel.
    IEnumerable<int> SeedPickupChecks(byte[] empty){  // ↳ Öffnet beide Vertragsvarianten am selben leeren Teilbeet mit großer Schrift.
        int controls=0;  // ↳ Zählt die geprüften Trefferflächen aller sechs Terminansichten.
        foreach(bool partial in new[]{false,true}){  // ↳ Verwendet zweimal dieselbe Ausgangskopie.
            var farm=ValleyStore.Decode(empty);  // ↳ Beginnt vor der Aussaat auf der rechten Teilfläche.
            Must(farm.RememberSowing(farm.At(new(3,0))!.Id,"pea",0).Ok&&farm.SignDeal(farm.DealQuote("pea",new(3,1),partial)).Ok,"Vier Quadratmeter und drei Abende");  // ↳ Erzeugt einen echten Saatplan und die gewünschte Vertragswahl.
            LoadWorld(ValleyStore.Decode(ValleyStore.Encode(farm)));yield return 0;  // ↳ Nutzt die nach dem Laden gültigen Termine und Mengen.
            SwitchTool("sow");yield return 0;Hit("Saatplan öffnen");yield return 0;yield return 0;  // ↳ Ruft das gewählte Beet über den normalen Bedienweg auf.
            var before=ValleyStore.Encode(V);  // ↳ Schließt Zeitfortschritt, Reservierung und Buchung während der Vorschau aus.
            Hit("Absatz prüfen");yield return 0;Hit("Absatz Abholung");yield return 0;yield return 0;  // ↳ Öffnet den ersten Termin vor der Reife.
            void Row(int offset,int ready,int take,int missing){  // ↳ Prüft ausschließlich die aktuell gezeichnete Zeile.
                var shown=Ui.DisplayedOutlet??throw new InvalidOperationException("Abholung fehlt");  // ↳ Verlangt einen vorhandenen Abend.
                var row=shown.Evening;  // ↳ Vergleicht Menge, Abholregel und Bedarf getrennt.
                Must(shown.Plan.Units==2&&row.Day==V.F.Day+offset&&row.Partial==partial&&row is {Stock:0,Growing:0,Required:6}&&  // ↳ Prüft Tag, Vertragsart und fehlende Alternativware.
                    row.PlanReady==ready&&row.Planned==take&&row.Missing==missing,$"Saatplan Tag {row.Day} · passend {row.PlanReady}, Abholung {row.Planned}, fehlen {row.Missing}");  // ↳ Erkennt eine verschwundene oder doppelt verplante Teilmenge.
                controls+=Ui.AuditPremium();  // ↳ Prüft Bildschirmgrenzen und Überschneidungen der Bedienflächen.
            }  // ↳ Ende der Prüfung einer Ansicht.
            Row(3,0,0,6);  // ↳ Die Saat ist am ersten Termin noch nicht reif.
            Hit("Spätere Abholung");yield return 0;yield return 0;Row(4,2,partial?2:0,4);  // ↳ Zwei Stück passen, aber nur ein Vertrag erlaubt die Übergabe.
            Hit("Spätere Abholung");yield return 0;yield return 0;Row(5,partial?0:2,0,partial?6:4);  // ↳ Nach der Teilübergabe ist die Ernte verbraucht.
            Hit("Zur Absatzübersicht");yield return 0;Hit("Zum Saatplan");yield return 0;yield return 0;  // ↳ Kehrt zum gleichen gemerkten Plan zurück.
            Must(Ui.PlanningSeed&&before.SequenceEqual(ValleyStore.Encode(V)),"Beide Vertragswege ohne Wirkung auf den Hof");  // ↳ Bestätigt die unverbindliche Ansicht.
        }  // ↳ Ende der beiden Spielerwege.
        GD.Print($"OK ABHOLPLAN 3D · drei Termine, Voll- und Teilabholung, zwei passende Erbsen, unveränderter Hof · {controls} Bedienflächen bei 120 % Schrift");  // ↳ Meldet den geprüften Weg durch die Terminansicht.
    }  // ↳ Ende des Abholvergleichs.
    IEnumerable<int> SeedNeighbourChecks(){  // ↳ Vergleicht eine echte Nachbarlieferung mit dem gespeicherten Saatplan.
        phase="Saatplan und Nachbarhöfe";int previous=Desk.Text;Desk.Text=120;  // ↳ Übliche maximale Textgröße für beide Seiten prüfen.
        try{  // ↳ Die Schrift wird auch nach einer fehlgeschlagenen Gegenprobe zurückgesetzt.
            var farm=Valley.Create(263);  // ↳ Dieser Hof hat zum Start noch keine fremde Anbauentscheidung.
            Must(farm.ConfigureMind("world",new(Assistance.Autonomous)).Ok&&farm.Finish().Ok,"Betriebe wählen am Morgen");  // ↳ Kein externer Modellaufruf und kein künstlich eingetragener Plan.
            var neighbour=farm.Neighbours.Single(f=>f.Plan!=null);var delivery=neighbour.Plan!;  // ↳ Der heutige Plan gehört genau einem Betrieb.
            LoadWorld(farm);Open("");yield return 0;  // ↳ Einen spielbaren Hof mit dem echten Betriebsplan öffnen.
            Must(V.Order("hoe",new(0,0)).Ok,"Beet für Nachbarvergleich");Drain();  // ↳ Die Fläche befindet sich in Spielerbesitz.
            int site=V.F.Tiles.Single().Id;  // ↳ Der Abgleich bleibt auf genau dieses Beet beschränkt.
            Must(V.RememberSowing(site,delivery.Crop,0).Ok,"Dieselbe Kultur planen");  // ↳ Eine spätere Ernte ersetzt keine bereits verplante Abholung.
            var expected=V.SowingOutlet(V.Diary.Sowing!)!;  // ↳ Die Spielberechnung liefert die Grenzen unabhängig vom Fenster.
            Must(delivery.Due>=expected.Earliest&&delivery.Due<=expected.Until,"Fremde Lieferung innerhalb der Haltbarkeit");  // ↳ Der Testfall braucht eine echte Überschneidung.
            IEnumerable<int> Read(string timing,string advice){  // ↳ Führt bei jeder Variante über dieselben Bedienelemente.
                var saved=ValleyStore.Encode(V);LoadWorld(ValleyStore.Decode(saved));yield return 0;  // ↳ Nur geladene Pläne werden angezeigt.
                SwitchTool("sow");yield return 0;Hit("Saatplan öffnen");yield return 0;Hit("Absatz prüfen");yield return 0;  // ↳ Den Entwurf weder bestätigen noch verwerfen.
                Ui.AuditPremium();Hit("Nachbarhöfe");yield return 0;yield return 0;Ui.AuditPremium();  // ↳ Die fünfte Wahl und den Rückweg auf Kollisionen prüfen.
                Must(Ui.ShownNeighbourTiming==timing&&Ui.ShownNeighbourAdvice.Contains(advice),"Nachbarlieferung · "+Ui.ShownNeighbourTiming+" · "+Ui.ShownNeighbourAdvice);  // ↳ Die Anzeige darf feste Marktpreise oder eine Pause nicht als Knappheit erklären.
                Hit("Zur Absatzübersicht");yield return 0;Hit("Zum Saatplan");yield return 0;  // ↳ Zurück zur ursprünglichen Beetwahl.
                Must(Ui.HasAction("Absatz prüfen")&&saved.SequenceEqual(ValleyStore.Encode(V)),"Nur lesen, ohne Reservierung oder Zeitfortschritt");  // ↳ Schließt auch eine neue Betriebsentscheidung aus.
            }  // ↳ Die nächste Variante lädt ihren eigenen Zustand.
            foreach(var frame in Read("In Verkaufszeit",$"{delivery.Units} Stück mehr"))yield return frame;  // ↳ Der heutige Plan nennt genau die Menge dieses Betriebs.
            V.F.Options.Market=false;  // ↳ Die Lieferung bleibt, ihre Preiswirkung entfällt.
            foreach(var frame in Read("In Verkaufszeit","Marktregel ist aus"))yield return frame;  // ↳ Trotz gleicher Kultur kein Hinweis auf fallende Preise.
            V.F.Options.Market=true;  // ↳ Die nächste Gegenprobe isoliert die Freigabe.
            Must(V.ConfigureMind("world",new(Assistance.Classic)).Ok,"Betriebe anhalten");  // ↳ Ein gespeicherter Plan allein löst keine Lieferung aus.
            foreach(var frame in Read("","Planung aus"))yield return frame;  // ↳ Kein aktiver Liefertermin nach Entzug.
            Must(V.ConfigureMind("world",new(Assistance.Autonomous)).Ok,"Betriebe fortsetzen");  // ↳ Die ursprüngliche Lieferung kann nun stattfinden.
            while(V.F.Day<delivery.Due)Must(V.Finish().Ok,"Bis zur Lieferung");  // ↳ Der echte Tageswechsel bucht den Verkauf des Nachbarn.
            var arrived=V.Neighbours.Single(f=>f.Id==neighbour.Id);  // ↳ Nach mehreren Ladevorgängen zählt die aktuelle Instanz.
            Must(arrived.Last==delivery.Crop&&arrived.LastDay==delivery.Due&&arrived.Units==delivery.Units,"Lieferung gemäß Voransicht");  // ↳ Geplante Stückzahl und Lieferdatum müssen der Buchung entsprechen.
            GD.Print("OK SAATNACHBARN · Nachbarplan, Haltbarkeit, Festpreis, Freigabe, Laden und Ankunft");  // ↳ Erst nach der tatsächlichen Lieferung bestätigen.
        }finally{Desk.Text=previous;}  // ↳ Weitere Prüfungen starten mit der ursprünglichen Schrift.
    }  // ↳ Die nächste Probe verwendet ihren eigenen Hof.
    IEnumerable<int> SeedMarketChecks(Cell right){  // ↳ Prüft die gezeichneten Verkaufswege am bereits geladenen Erbsenplan mit zwei Terminen.
        var before=ValleyStore.Encode(V);int controls=0;  // ↳ Jede Ansicht bleibt bis zum bewusst ausgelösten Rodungsauftrag buchungsfrei.
        void Shown(int open,byte[] expected){  // ↳ Die Prüfwerte stammen aus dem offenen Fenster, nicht aus einem neuen Aufruf der Absatzprognose.
            var plan=Ui.DisplayedSeedMarket??throw new InvalidOperationException("Verkaufswege fehlen");  // ↳ Eine andere Unterseite erfüllt den Nachweis nicht.
            Must(plan.Units==6&&plan.Allocated==6-open&&plan.Unsecured==open&&plan.Grade==1&&  // ↳ Alle sechs Erbsen gehören genau einer der beiden Mengen an.
                plan.Market.Unit==V.Game.Price("pea",1)&&plan.Market is {Home:0,Cold:0,Local:0,Requested:0},"Verkaufswege und Tagespreis bei "+open+" offenen Erbsen");  // ↳ Die wachsende Nachbarkultur ist noch kein heutiger Vorrat.
            Must(Ui.HasAction("Zur Absatzübersicht")&&!Ui.HasAction("Aussaat freigeben")&&expected.SequenceEqual(ValleyStore.Encode(V)),"Verkaufswege buchen weder Ware noch Geld");  // ↳ Schließt auch einen versehentlichen Saatauftrag und Zeitfortschritt aus.
            controls+=Ui.AuditPremium();  // ↳ Auch bei großer Schrift bleibt der Rückweg im sichtbaren Fenster erreichbar.
        }  // ↳ Ende der Kontrolle einer gezeichneten Seite.
        Hit("Absatz prüfen");yield return 0;Hit("Verkaufswege");yield return 0;yield return 0;Shown(2,before);Shot("absatzwege");  // ↳ Der ursprüngliche Bedienweg bleibt erhalten.
        var direct=Ui.DisplayedSeedMarket!;Ui.OpenOverview();yield return 0;Hit("Übersicht Absatz");yield return 0;  // ↳ Derselbe Entwurf aus dem Hofbuch.
        Must(Ui.DisplayedOutletReview is {Crop:"pea",Plan:{} copy}&&copy.Market==direct.Market&&copy.Unsecured==2&&copy.Allocated==4,"Zwei offene Erbsen auch im Hofbuch");  // ↳ Keine Doppelzählung der vier verplanten Stücke.
        controls+=Ui.AuditPremium();Hit("Absatz zum Plan");yield return 0;yield return 0;Shown(2,before);  // ↳ Preis, Chargen und Restmenge müssen beim Sprung in den Saatplan gleich bleiben.
        GD.Print("OK ABSATZSPRUNG · sechs Erbsen im Entwurf, vier verplant, zwei offen, identischer Preis und Vorrat im Saatplan");  // ↳ Verbindet die beiden echten Bedienwege.  // ↳ Zwei der sechs Erbsen sind zunächst keiner Abholung zugeordnet.
        Must(V.Order("uproot",right).Ok,"Rodung neben dem Saatplan");var pending=ValleyStore.Encode(V);  // ↳ Der Auftrag sperrt die beiden Stücke aus dem wachsenden Nachbarbeet.
        yield return 0;yield return 0;Shown(0,pending);  // ↳ Das geöffnete Fenster muss die volle Zuordnung ohne erneuten Klick anzeigen.
        V.Cancel();var restored=ValleyStore.Encode(V);yield return 0;yield return 0;Shown(2,restored);  // ↳ Nach dem Abbruch bleiben wieder zwei geplante Stücke frei.
        Hit("Zur Absatzübersicht");yield return 0;Hit("Zum Saatplan");yield return 0;  // ↳ Beide Rückwege mit den angezeigten Schaltflächen durchlaufen.
        Must(Ui.DisplayedSeedMarket==null&&Ui.PlanningSeed&&Desk.Text==120&&restored.SequenceEqual(ValleyStore.Encode(V)),"Verkaufswege verlassen, Saatplan erhalten");  // ↳ Kein alter Marktwert und keine Buchung durch den Rückweg.
        GD.Print($"OK SAATMARKT 3D · sechs geplant, zwei offen, keine offen bei Rodung, zwei nach Abbruch · Tagespreis und Rückweg · {controls} Bedienflächen bei 120 % Schrift");  // ↳ Erst nach der vollständigen Rückkehr protokollieren.
    }  // ↳ Ende der sichtbaren Verkaufswege.
    IEnumerable<int> SeedRequestChecks(){  // ↳ Eine echte Kaufanfrage mit offenem Planrest, freier Ware und Vertragsbedarf vergleichen.
        phase="Saatplan und Anfragemenge";int previous=Desk.Text;Desk.Text=120;  // ↳ Die zusätzliche Zeile bei großer Schrift prüfen.
        try{  // ↳ Die Schriftwahl auch beim Scheitern wiederherstellen.
            const string key="radish";  // ↳ Im normalen Beet reift ein Radieschen in zwei Nächten.
            foreach(var (wanted,grade,late) in new[]{(2,1,false),(1,1,false),(1,0,false),(1,1,true),(1,0,true)}){  // ↳ Bei derselben Kultur Menge, Güte und Frist einzeln und gemeinsam unterscheiden.
                LoadWorld(Valley.Create(263));yield return 0;  // ↳ Alle Fälle verwenden denselben Weltstart.
                V.F.Bag[key][grade]+=wanted;  // ↳ Die Charge bestimmt die tatsächlich angefragte Güte der Mühle.
                for(int i=0;i<wanted;i++)V.S.Lots.Add(new(V.F.Next++,key,grade,1,V.F.Day,Valley.ShelfLife(key)));  // ↳ Jedes Stück hat eine gültige Charge vom Gründungstag.
                Must(V.Finish().Ok&&V.F.World.Open is {K:key} order&&order.Grade==grade&&order.N==wanted,"Mühle fragt die verfügbare Menge an");  // ↳ Frist, Preis und Güte stammen aus der echten Anfrage.
                if(late)Must(V.Finish().Ok,"Erst am Folgetag planen");  // ↳ Ein Tag später reift die gleiche Sorte nach Ablauf der unveränderten Frist.
                Must(V.Order("hoe",new(0,0)).Ok,"Beet für die Anfrage");Drain();  // ↳ Eine normale Beetfläche anlegen.
                Must(V.RememberSowing(V.F.Tiles.Single().Id,key,0).Ok,"Ein Radieschen planen");  // ↳ Derselbe Entwurf wird in beiden Fenstern gelesen.
                var forecast=V.MarketOverview().Single();  // ↳ Nur der Entwurf enthält die geplante Kultur.
                Must(forecast.TooLate==late&&forecast.WrongGrade==(grade!=1)&&forecast.Market.Requested==wanted,"Frist und Güte unabhängig in der Betriebsübersicht");  // ↳ Fünf Gegenproben mit sichtbaren Anfragen.  // ↳ Die Vorschau soll noch keine Aussaat beauftragen.
                IEnumerable<int> Read(int home,int allocated,string expected){  // ↳ Nach jedem Zustandswechsel vom gespeicherten Hof aus neu öffnen.
                    var before=ValleyStore.Encode(V);LoadWorld(ValleyStore.Decode(before));yield return 0;  // ↳ Beim Laden müssen Marktanfrage und Saatplan erhalten bleiben.
                    SwitchTool("sow");yield return 0;Hit("Saatplan öffnen");yield return 0;Hit("Absatz prüfen");yield return 0;Hit("Verkaufswege");yield return 0;yield return 0;  // ↳ Den normalen Weg zur Mengenprüfung verwenden.
                    var p=Ui.DisplayedSeedMarket??throw new InvalidOperationException("Verkaufswege fehlen");  // ↳ Die tatsächliche Ansicht mit den Voraussetzungen vergleichen.
                    Must(p.Units==1&&p.Allocated==allocated&&p.Unsecured==1-allocated&&p.Market.Home==home&&p.Market.Cold==0,"Vorrat und offene Planmenge getrennt");  // ↳ Ware im Haus wird dem Plan nicht zugeschlagen.
                    Must(p.Grade==1&&p.Market.Requested==wanted&&p.Market.RequestGrade==grade&&p.Market.Until==p.Earliest-(late?1:0)&&  // ↳ Das Angebot gilt genau bis zur Reife oder bis zum Vortag.
                        Ui.DisplayedSeedFit==expected,"Menge, Frist und Güte · "+Ui.DisplayedSeedFit);  // ↳ Eine offene Anfrage ist noch keine Abnahme.
                    Must(p.Market.Warn==(home>0&&allocated==0)&&p.Market.Advice.Contains("Überschuss möglich")==p.Market.Warn,"Überschusswarnung nur bei freier Ware und offener Planmenge");  // ↳ Nach dem Verkauf bleibt die offene Ernte sichtbar.
                    Ui.AuditPremium();Hit("Zur Absatzübersicht");yield return 0;Hit("Zum Saatplan");yield return 0;  // ↳ Beide Rückwege bleiben bei großer Schrift erreichbar.
                    Must(Ui.PlanningSeed&&before.SequenceEqual(ValleyStore.Encode(V)),"Mengenprüfung ohne Buchung");  // ↳ Auch ein passender Plan ist keine Zusage.
                }  // ↳ Ende der Ansichtsprüfung.
                if(late||grade!=1){  // ↳ Eine ausreichende Menge beseitigt weder einen Fristfehler noch die falsche Güte.
                    string expected=late?(grade==1?"Frist endet vor der Ernte.":"Frist zu früh und Güte unpassend."):"Andere Güte als erwartet.";  // ↳ Bei zwei Hindernissen beide Ursachen sichtbar machen.
                    foreach(var frame in Read(1,0,expected))yield return frame;  // ↳ Der Auftrag bleibt trotz unpassender Nachfrage unverändert.
                }else if(wanted==2){  // ↳ Die freie Menge verkaufen und den verbleibenden Bedarf neu ablesen.
                    foreach(var frame in Read(2,0,"Zu wenig. Vorrat prüfen."))yield return frame;  // ↳ Vorhandene Ware kann helfen, ihre freie Stückzahl sichert die Lieferung nicht.
                    var sale=V.Offer(V.Market.Id,key,1,2)??throw new InvalidOperationException("Marktverkauf fehlt");  // ↳ Den Tagespreis statt des Anfragebetrags benutzen.
                    var cash=V.F.Money;Open("shop");yield return 0;Hit("Charge radish 1");yield return 0;  // ↳ Vom Saatplan zur echten Verkaufsauswahl.
                    Ui.Widget<HSlider>("quantity").Value=2;yield return 0;yield return 0;  // ↳ Die beiden letzten frei verkäuflichen Stück wählen.
                    Must(sale.Units==2&&Amount==2&&Ui.HasAction("Zum Markt bringen"),"Marktweg für beide Radieschen");  // ↳ Kein Direktverkauf am Transport vorbei.
                    Hit("Zum Markt bringen");yield return 0;Must(V.Selling&&V.F.Money==cash,"Bis zur Übergabe nur reserviert");Drain();  // ↳ Den Weg vollständig ausführen.
                    Must(V.Stock==0&&V.F.Money==cash+sale.Price,"Letzte Ware zum angekündigten Marktpreis abgegeben");  // ↳ Erst danach die unveränderte offene Ernte prüfen.
                    foreach(var frame in Read(0,0,"Offene Menge zu klein."))yield return frame;  // ↳ Ein geplantes Stück reicht für zwei verlangte Stücke nicht.
                }else{  // ↳ Ein einzelnes Stück genügt nur ohne konkurrierenden Vertragsbedarf.
                    foreach(var frame in Read(1,0,"Menge reicht. Verkauf offen."))yield return frame;  // ↳ Gleichheit ist kein Mengenmangel.
                    Must(V.SignDeal(V.DealQuote(key,new(1,7),true)).Ok,"Teilabholung vereinbaren");  // ↳ Die Abholung darf auch eine kleinere Ernte einplanen.
                    foreach(var frame in Read(1,1,"Zu wenig. Vorrat prüfen."))yield return frame;  // ↳ Die bereits eingeplante Ernte nicht für die Anfrage doppelt zählen.
                }  // ↳ Ende des jeweiligen Mengenfalls.
            }  // ↳ Menge, Frist, Güte und die kombinierte Abweichung sind geprüft.
            GD.Print("OK SAATMENGE 3D · ein Radieschen für zwei angefragt, vor und nach Marktverkauf, Gleichstand und Vertragsbedarf bei 120 %");  // ↳ Die Prüfung betrifft die Vorschau, keine künftige Abnahme.
            GD.Print("OK SAATANFRAGE 3D · Radieschen bei gleicher und abweichender Güte, Ernte am letzten Tag und einen Tag zu spät, Warnung nach Verkauf aus, Planmenge weiter offen");  // ↳ Erfordert echte Anfragen, Verkauf und gespeicherte Vergleichshöfe.
        }finally{Desk.Text=previous;}  // ↳ Die bisherige Schriftwahl erneut verwenden.
    }  // ↳ Ende der Mengenprüfung.
    IEnumerable<int> SeedEveningChecks(){  // ↳ Verfolgt die beiden Abholabende eines unterschriebenen Erbsenvertrags im geladenen Hof.
        phase="Saatplan und Abholabende";int previous=Desk.Text;Desk.Text=120;  // ↳ Nutzt große Schrift auf beiden Seiten.
        LoadWorld(Valley.Create(263));V.F.Money=520;V.F.Seeds["pea"]+=8;yield return 0;  // ↳ Wiederholt die Ausgangslage der Vertragsprobe im Kern.
        Must(V.PrepareBeds([new(0,0),new(4,0),new(4,4),new(0,4)],PlotStyle.Polygon,raised:true).Ok,"Erbsenbeet anlegen");Drain();  // ↳ Baut ein zusammenhängendes Beet im Spiel.
        int site=V.At(new(0,0))!.Id;Must(V.SplitBed(site,false,3).Ok,"Beet in zwölf und vier Quadratmeter teilen");Drain();  // ↳ Links bleibt die größere Planfläche frei.
        var empty=ValleyStore.Encode(V);  // ↳ Hält die beiden leeren Flächen für die gesonderte Teilmengenprobe fest.
        var right=V.At(new(3,0))!.At;Must(V.Order("sow",right,"pea").Ok,"Rechte Teilfläche ansäen");Drain();  // ↳ Zwei Stück stammen aus der bestehenden Kultur.
        Must(V.RememberSowing(site,"pea",0).Ok&&V.SignDeal(V.DealQuote("pea",new(2,1))).Ok,"Saat merken und zwei Abende vereinbaren");  // ↳ Sechs weitere Stück stammen nur aus dem Entwurf.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Die Bedienprobe beginnt erst nach dem Laden.
        SwitchTool("sow");yield return 0;Hit("Saatplan öffnen");yield return 0;yield return 0;  // ↳ Übernimmt die gespeicherte Kultur und den gewählten Teilbereich.
        var before=ValleyStore.Encode(V);int day=V.F.Day,stock=V.Stock,seeds=V.FreeSeed("pea");  // ↳ Unabhängige Ausgangswerte für Uhr, Vorrat und freie Saat.
        var minutes=V.F.Minutes;decimal cash=V.F.Money;int controls=0;  // ↳ Auch das Blättern darf keine Zeit oder Kosten auslösen.
        void Unchanged(){  // ↳ Prüft die sichtbaren Werte und den vollständigen Hof einschließlich Aufträgen.
            Must(V.F.Day==day&&V.F.Minutes==minutes&&V.F.Money==cash&&V.Stock==stock&&V.FreeSeed("pea")==seeds&&  // ↳ Trennt unverbindliche Schätzungen vom echten Bestand.
                !V.Busy&&before.SequenceEqual(ValleyStore.Encode(V)),"Abendansicht verändert Zeit, Ware, Kasse oder Aufträge");  // ↳ Selbst eine ungewollte Reservierung fällt auf.
        }  // ↳ Ende der Zustandsprüfung.
        void Evening(bool second){  // ↳ Vergleicht beide Seiten mit unabhängigen Mengen und absoluten Tagen.
            var shown=Ui.DisplayedOutlet??throw new InvalidOperationException("Abholabend nicht gezeichnet");  // ↳ Keine zweite Berechnung im Test.
            Must(shown.Plan is {Units:6,Allocated:4,Unsecured:2,Required:12,Pickups.Count:2},"Sechs erwartet, vier benötigt, zwei offen");  // ↳ Die Gesamtangabe muss auf beiden Seiten gleich sein.
            Must(shown.Evening.Day==day+(second?4:3)&&shown.Evening is {Required:6,Grade:1,Stock:0}&&  // ↳ Der erste Abend liegt vor der Reife und der zweite auf dem Erntetag.
                (second?shown.Evening is {Growing:2,Planned:4,Missing:0}:shown.Evening is {Growing:0,Planned:0,Missing:6}),"Abend, Bestand und Restbedarf");  // ↳ Die bestehende Aussaat darf nicht doppelt zur Verfügung stehen.
            Must(Ui.HasAction("Frühere Abholung")==second&&Ui.HasAction("Spätere Abholung")!=second&&Ui.HasAction("Zur Absatzübersicht"),"Richtige Blättergrenze");  // ↳ Am Listenende ist nur die tatsächlich mögliche Richtung aktiv.
            controls+=Ui.AuditPremium();Unchanged();  // ↳ Prüft die Trefferflächen und den unberührten Spielstand.
        }  // ↳ Ende der einzelnen Abendprüfung.
        Hit("Absatz prüfen");yield return 0;Hit("Absatz Abholung");yield return 0;yield return 0;Evening(false);  // ↳ Erster Termin nach dem Laden.
        Hit("Spätere Abholung");yield return 0;yield return 0;Evening(true);  // ↳ Die Ernte reicht am zweiten Abend zusammen mit der bestehenden Kultur.
        Hit("Frühere Abholung");yield return 0;yield return 0;Evening(false);  // ↳ Der Rückweg zeigt wieder den ungedeckten ersten Abend.
        Hit("Spätere Abholung");yield return 0;yield return 0;Evening(true);  // ↳ Hält die zweite Seite für die Änderung der Warenbindung offen.
        Must(V.Order("uproot",right).Ok,"Rodung für die Gegenprobe vormerken");  // ↳ Ändert allein im Prüfhof die Verfügbarkeit der bereits wachsenden Erbsen.
        var reserved=ValleyStore.Encode(V);yield return 0;yield return 0;  // ↳ Lässt die offene Ansicht ohne neuen Klick zeichnen.
        Must(Ui.DisplayedOutlet is {} current&&current.Evening.Day==day+4&&current.Evening is {Growing:0,Planned:6,Missing:0}&&  // ↳ Die gerodete Teilfläche darf keine Menge mehr beisteuern.
            current.Plan.Unsecured==0&&reserved.SequenceEqual(ValleyStore.Encode(V)),"Vorgemerkte Rodung aktualisiert den sichtbaren zweiten Abend");  // ↳ Die Anzeige selbst verändert auch den neuen Zustand nicht.
        V.Cancel();yield return 0;yield return 0;  // ↳ Hebt die absichtliche Bindung wieder auf.
        Must(Ui.DisplayedOutlet is {} restored&&restored.Evening.Day==day+4&&restored.Evening.Planned==4&&restored.Plan.Unsecured==2,"Abbruch gibt die bisherige Ernte frei");  // ↳ Die aktuelle Seite wird erneut aus dem Hof berechnet.
        var after=ValleyStore.Encode(V);Hit("Zur Absatzübersicht");yield return 0;Hit("Zum Saatplan");yield return 0;yield return 0;  // ↳ Kehrt zum ursprünglichen Entwurf zurück.
        Must(Ui.PlanningSeed&&V.Diary.Sowing?.Site==site&&Crop=="pea"&&Density==0&&after.SequenceEqual(ValleyStore.Encode(V)),"Zurück zum unveränderten Saatplan");  // ↳ Kein Kauf und keine Aussaat durch das Schließen.
        foreach(var frame in SeedMarketChecks(right))yield return frame;  // ↳ Derselbe Saatplan zeigt seine verbleibende Menge auch auf der Marktseite.
        foreach(var frame in SeedPickupChecks(empty))yield return frame;  // ↳ Behält die große Schrift auch für den Vergleich der Vertragsvarianten.
        Desk.Text=previous;GD.Print($"OK ABHOLABENDE 3D · sechs Erbsen, vier zur Abholung, zwei offen · beide Termine nach Laden, Rückweg, Rodung und Abbruch · {controls} Bedienflächen bei 120 % Schrift");  // ↳ Gibt den Nachweis erst nach dem vollständigen Rückweg aus.
    }  // ↳ Ende der Prüfung über die sichtbaren Abholseiten.
    IEnumerable<int> SeedReturnChecks(){  // ↳ Prüft die Rückkehr über die tatsächlichen Schaltflächen nach einem Einkauf.
        phase="Saatplan";LoadWorld(Valley.Create(263));V.F.Money=500;yield return 0;  // ↳ Verwendet einen eigenen Testhof.
        Must(V.PrepareBeds([new(0,0),new(4,0),new(4,4),new(0,4)],PlotStyle.Polygon).Ok,"Beet anlegen");Drain();  // ↳ Bereitet zwei unterschiedlich große Bereiche vor.
        int left=V.At(new(0,0))!.Id;Must(V.SplitBed(left,false,1).Ok,"Beet teilen");  // ↳ Der kleinere Bereich erhält die erste Kennung.
        int right=V.At(new(3,0))!.Id;Crop="pea";Density=1;Inspect(right,true);yield return 0;  // ↳ Wählt den großen Bereich und das enge Muster.
        Hit("Saatgut wählen");yield return 0;Hit("Saatgut nachkaufen");yield return 0;  // ↳ Merkt den Bereich über den Beetinspektor.
        Must(V.Diary.Sowing?.Site==right&&!Ui.HasAction("Aussaat freigeben"),"Keine Saat am Hof");  // ↳ Ohne Vorrat darf kein Auftrag entstehen.
        foreach(int frame in SeedOutletChecks(right))yield return frame;  // ↳ Prüft die Vorschau vor dem unveränderten Ablauf für Einkauf und Rückkehr.
        Hit("Saatliste prüfen");yield return 0;  // ↳ Öffnet den passenden Sechserpack ohne Kauf.
        Must(V.PendingPurchase==null&&V.InStore("pea")==0,"Liste ist kein Auftrag");  // ↳ Kontrolliert den unverbindlichen Einkaufsentwurf.
        foreach(var frame in SettleAndCarry())yield return frame;  // ↳ Bezahlt über die Kasse und holt die Saat ab.
        decimal balance=V.F.Money;LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Startet nach der Entladung neu.
        Crop="radish";Density=0;SwitchTool("sow");yield return 0;  // ↳ Beginnt nach dem Laden bewusst ohne ausgewählten Bereich.
        Hit("Saatgut nachkaufen");yield return 0;  // ↳ Öffnet die freie Mengenplanung trotz vorhandenem Erbsenplan.
        World.Focus(new(2,0,2),12);World.Pitch=1.25f;World.Yaw=0;World.Camera(V,0,true);yield return 0;  // ↳ Richtet die Kamera so aus, dass beide Flächen frei anklickbar sind.
        int free=V.FreeSeed("radish");  // ↳ Verfügbare Saat macht einen versehentlichen Direktauftrag erkennbar.
        Must(free>=3&&Ui.HasAction("Alle freien Beete"),"Saatbedarf · Freie Planung mit genügend Radieschen");  // ↳ Kein vorausgewähltes Ziel darf die Mengenkarte ersetzen.
        Mouse(Soil(right));MouseAt(Soil(left));MouseAt(Soil(right),false);yield return 0;  // ↳ Klick und Flächenauswahl dürfen auch ohne Ziel keine Saat binden.
        Must(!V.Busy&&Drag==null&&V.FreeSeed("radish")==free&&V.Diary.Sowing?.Site==right&&V.F.Money==balance,"Saatbedarf · Weltklick ohne Ziel");  // ↳ Bewahrt auch das bestehende Vorhaben einer anderen Kultur.
        Hit("Zur Saatwahl");yield return 0;Hit("Saatplan öffnen");yield return 0;  // ↳ Wechselt vom allgemeinen Bedarf zurück zum gespeicherten Zuschnitt.
        Must(Crop=="pea"&&Density==1&&Selected==right&&V.FreeSeed("pea")==6&&!V.Busy,"Rückkehr zur Teilfläche");  // ↳ Nur die Vorschau ist aktiv.
        World.Focus(new(2,0,2),12);World.Pitch=1.25f;World.Yaw=0;World.Camera(V,0,true);yield return 0;  // ↳ Bringt beide Teilflächen neben dem geöffneten Saatplan in Reichweite.
        Vector2 Soil(int id){  // ↳ Verwendet die echte Kamera und die aktuelle Höhe des gewählten Teilbeets.
            var site=V.By(id)!;var point=World.Eye.UnprojectPosition(World.OnGround(WorldView.Locate(site))+Vector3.Up*Architecture.BedLift(site));  // ↳ Projiziert eine Stelle im Inneren der jeweiligen Fläche.
            Must(!Ui.Covered(point)&&ToCell(point) is {} cell&&V.At(cell)?.Id==id,"Saatplan · sichtbares Weltziel "+id);  // ↳ Ein verdeckter oder falscher Treffer würde eine wertlose Gegenprobe erzeugen.
            return point;  // ↳ Liefert die echte Mausposition im Spielfenster.
        }  // ↳ Ende der Zielprüfung.
        var here=Soil(right);var other=Soil(left);var camera=World.Target;  // ↳ Trennt den gemerkten Bereich vom kleineren Nachbarbeet.
        Mouse(here);  // ↳ Ein Klick auf Erde darf den noch offenen Saatplan nicht umgehen.
        Must(!V.Busy&&V.FreeSeed("pea")==6,"Saatplan · Weltklick hat ohne Freigabe Saat reserviert");  // ↳ Belegt bereits den ersten ungewollten Auftrag vor jeder weiteren Eingabe.
        Mouse(other);MouseAt(other);MouseAt(here,false);yield return 0;  // ↳ Prüft die Nachbarfläche und das Ziehen über beide Bereiche.
        Must(Drag==null&&!V.Busy&&V.FreeSeed("pea")==6&&V.Diary.Sowing?.Site==right&&Selected==right&&World.Target==camera&&Ui.HasAction("Aussaat freigeben"),"Saatplan · Auswahl und Saat nach Weltklick und Ziehen");  // ↳ Nur die ausdrückliche Schaltfläche darf säen.
        KeyPress(Key.Escape);yield return 0;  // ↳ Geht wie „Zur Saatwahl“ nur um eine Stufe zurück.
        Must(Panel=="seeds"&&Crop=="pea"&&Density==1&&Selected==right&&World.Target==camera&&Ui.HasAction("Saatplan öffnen")&&!Ui.HasAction("Aussaat freigeben"),"Saatplan · Rückweg zur Saatwahl");  // ↳ Weder das Ziel noch der persönliche Abstand dürfen verloren gehen.
        Hit("Saatplan öffnen");yield return 0;  // ↳ Kehrt zum unveränderten Bereich zurück und prüft die Menge erneut.
        // Die Teilfläche liegt in Grundgröße, vergrößert und links angedockt genau auf ihrem Beet. Das Fenster zeichnet sie nicht selbst,
        // die Regel „Weltmarke im Fenster“ bleibt ohne Befund (BP-105.05).
        var rules=Ui.FaceIssues.ToHashSet();int deskSize=Desk.Size,deskDock=Desk.Dock;  // ↳ Befunde vor der Probe und die Lage des Fensters.
        try{  // ↳ Stellt die Lage des Fensters auch nach einem Fehlschlag wieder her.
            foreach(var (size,dock) in new[]{(100,1),(113,1),(100,-1)}){  // ↳ Grundgröße rechts, vergrößert rechts, links angedockt.
                Desk.Size=size;Desk.Dock=dock;Ui.DrawnForms=[];yield return 0;yield return 0;  // ↳ Ein Bild meldet an, das nächste zeichnet.
                var forms=Ui.DrawnForms.Where(f=>f.Tint==Hud.Mint).ToArray();Ui.AuditFaces();  // ↳ Grüne Umrisse im Bild, im offenen Saatplan nur die angemeldete Teilfläche, und Regeln der Ansicht.
                Rect2 area=Box(V.By(right)!.Form!.Rim.Select(v=>World.Eye.UnprojectPosition(World.OnGround(new(v.X,.13f,v.Y))))),drawn=forms.Length>0?Box(forms[^1].Points):default;  // ↳ Rand der Teilfläche in Umrisshöhe und zuletzt gezeichneter Umriss.
                var found=Ui.FaceIssues.Where(i=>!rules.Contains(i)||i.StartsWith("Weltmarke im Fenster",StringComparison.Ordinal)).ToArray();  // ↳ Neue Befunde und jede Weltmarke im Fenster, auch aus Bildern vor der Probe: Die Regel meldet in jedem Bild.
                Must(Ui.PlanningSeed&&area.Position.DistanceTo(drawn.Position)<2&&area.End.DistanceTo(drawn.End)<2&&found.Length==0,  // ↳ Saatplan offen, Umriss deckt die Teilfläche, keine Regel meldet.
                    $"Teilfläche im Saatplan · {size} % {(dock<0?"links":"rechts")} · Umriss {drawn} · Fläche {area} · "+string.Join(" / ",found));  // ↳ Nennt Lage und Befunde.
            }  // ↳ Ende der drei Lagen.
        }finally{Desk.Size=deskSize;Desk.Dock=deskDock;Ui.DrawnForms=null;}  // ↳ Weitere Proben beginnen in der gewohnten Lage.
        yield return 0;GD.Print("OK TEILFLÄCHE IM SAATPLAN · Umriss genau auf dem Beet in Grundgröße, vergrößert und links angedockt, ohne Weltmarke im Fenster");  // ↳ Nachweis für den Umriss aus dem Weltdurchgang.
        Hit("Aussaat freigeben");Drain();yield return 0;  // ↳ Gibt einmal den Auftrag für die ausgesuchte Teilfläche.
        Must(V.F.Find(right) is {Crop:"pea",Density:1}&&V.F.Find(left)?.Crop==""&&V.F.Money==balance&&V.Diary.Sowing==null,"Bereich und Kassenstand");  // ↳ Lässt die Nachbarfläche frei.
        GD.Print("OK SAATPLAN 3D · Bereich wählen, Sechserpack prüfen, bezahlen, abholen, laden, Saatplan öffnen und nur rechts dicht säen");  // ↳ Meldet die vollständige Bedienfolge.
        GD.Print("OK SAATSPERRE · Bedarf mit und ohne Ziel, Weltklick und Ziehen ohne Auftrag, Rückweg per Taste und Schaltfläche, nur nach Freigabe säen");  // ↳ Bestätigt die Eingabegrenze nach der tatsächlichen Aussaat.
    }  // ↳ Ende der Bedienprobe.
    IEnumerable<int> SeedPartChecks(){  // ↳ Prüft die Rückkehr über den Nutzungslink der noch ausstehenden Packung.
        phase="Saat nach Teilabholung";LoadWorld(Valley.Create(263));V.F.Money=500;yield return 0;  // ↳ Verwendet einen eigenen Hof ohne gespeicherte Liste.
        Must(V.PrepareBeds([new(0,0),new(4,0),new(4,4),new(0,4)],PlotStyle.Polygon).Ok,"Beet für zwei Fahrten");Drain();  // ↳ Bereitet die Teilfläche vor.
        int left=V.At(new(0,0))!.Id;Must(V.SplitBed(left,false,1).Ok,"Teilung vor dem Einkauf");  // ↳ Links bleibt die kleinere Fläche frei.
        int right=V.At(new(3,0))!.Id;Must(V.RememberSowing(right,"pea",1).Ok,"Dichte Aussaat merken");  // ↳ Der rechte Bereich braucht sechs Portionen.
        var bill=V.QuoteBasket([new("pea",1),new("compost",3),new("bulk.pea",1)]);  // ↳ Die Handladung trennt Einzelportion und Großpackung.
        Must(V.Checkout(bill).Ok&&V.CollectGoods(repeat:false).Ok,"Erste Ladung abholen");Drain();  // ↳ Die zweite Ladung wartet bezahlt am Markt.
        decimal balance=V.F.Money;LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Ladestand und Zahlung müssen bestehen bleiben.
        Crop="radish";Density=0;SwitchTool("sow");yield return 0;Hit("Saatplan öffnen");yield return 0;  // ↳ Eine fremde Saatwahl darf den Merkzettel nicht ersetzen.
        Must(V.ReviewSowing().Demand is {Free:1,Ordered:6,Missing:0}&&!Ui.HasAction("Aussaat freigeben")&&!Ui.HasAction("Saatliste prüfen"),"Teilabholung vor Freigabe");  // ↳ Weder neu bestellen noch vorzeitig säen.
        var partial=ValleyStore.Encode(V);  // ↳ Behält die bisherige Probe mit freier Fläche als unabhängige Fortsetzung.
        foreach(var frame in OccupiedSeedChecks(left,right,balance))yield return frame;  // ↳ Prüft die gleiche Bestellung mit belegtem Ziel.
        LoadWorld(ValleyStore.Decode(partial));yield return 0;  // ↳ Kehrt zum unberührten Zwischenstand nach der ersten Fahrt zurück.
        SwitchTool("sow");yield return 0;Hit("Saatplan öffnen");yield return 0;  // ↳ Setzt die reguläre Abholung über den bekannten Weg fort.
        Hit("Transport und Ausgabe");yield return 0;  // ↳ Öffnet den Fachmarkt über den gemerkten Saatplan.
        Must(Ui.HasAction("Nutzung bulk.pea")&&Ui.HasAction("Abholung starten"),"Noch offene Sechserpackung im Fachmarkt");  // ↳ Die Einzelportion ist bereits am Hof.
        Hit("Nutzung bulk.pea");yield return 0;  // ↳ Der Artikel muss unmittelbar zum richtigen Bereich zurückführen.
        Must(Selected==right&&Crop=="pea"&&Density==1&&V.F.Money==balance&&!V.Busy,"Rückweg ohne neue Zahlung oder Fahrt");  // ↳ Die Auswahl allein löst keine Buchung aus.
        Hit("Transport und Ausgabe");yield return 0;Hit("Abholung starten");Drain();yield return 0;  // ↳ Erst jetzt wird die Restabholung freigegeben.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;SwitchTool("sow");yield return 0;Hit("Saatplan öffnen");yield return 0;  // ↳ Nach dem zweiten Laden gibt es keine offene Fracht mehr.
        Must(V.PendingPurchase==null&&!Ui.HasAction("Transport und Ausgabe")&&V.FreeSeed("pea")==7,"Lieferung abgeschlossen");  // ↳ Veraltete Transportwege dürfen nicht angeboten werden.
        Hit("Aussaat freigeben");Drain();yield return 0;  // ↳ Der Handgriff beansprucht sechs Portionen im gewählten Bereich.
        Must(V.F.Find(right) is {Crop:"pea",Density:1}&&V.F.Find(left)?.Crop==""&&V.FreeSeed("pea")==1&&V.F.Money==balance,"Teilabholung und Saatrest");  // ↳ Die freie Einzelportion bleibt am Hof.
        GD.Print("OK SAATREST 3D · Einzelportion am Hof, offene Sechserpackung, Rückweg, zweite Abholung, zweimal geladen und nur rechts gesät");  // ↳ Kennzeichnet die vollständige Rückkehr.
    }  // ↳ Ende der Probe nach Teilabholung.
    IEnumerable<int> OccupiedSeedChecks(int left,int right,decimal balance){  // ↳ Verbindet die Teilabholung mit einer zwischenzeitlich anderen Kultur.
        phase="Belegter Saatplan";Open("");  // ↳ Verlässt den Merkzettel ohne Freigabe.
        V.F.Seeds["radish"]=6;  // ↳ Stellt Saat für die konkurrierende Nutzung des großen Bereichs bereit.
        Must(V.Order("sow",V.By(right)!.At,"radish",0).Ok,"Andere Kultur auf der gemerkten Fläche");Drain();  // ↳ Belegt das rechte Beet vor der zweiten Abholung.
        var occupied=ValleyStore.Encode(V);  // ↳ Sichert die offene Bestellung zusammen mit der neuen Kultur.
        LoadWorld(ValleyStore.Decode(occupied));yield return 0;SwitchTool("sow");yield return 0;Hit("Saatplan öffnen");yield return 0;  // ↳ Prüft den Weg nach dem Laden.
        Must(V.ReviewSowing().Block.Contains("belegt")&&!Ui.HasAction("Aussaat freigeben")&&!Ui.HasAction("Saatliste prüfen"),"Belegtes Ziel sperrt Kauf und Aussaat");  // ↳ Nur die bezahlte Abholung bleibt sinnvoll.
        Must(V.OrderedSeed("pea")==6&&V.OrderedSeed("radish")==0&&V.OrderedSeed("compost")==0,"Restmenge ohne fremde Artikel");  // ↳ Rechnet nur die offene Erbsenpackung in Saatportionen um.
        Must(Ui.HasAction("Transport und Ausgabe"),"Bezahlte Saat bei belegter Fläche unerreichbar");  // ↳ Die Sperre der Fläche darf den Weg zur Ausgabe nicht abschneiden.
        Hit("Transport und Ausgabe");yield return 0;Hit("Nutzung bulk.pea");yield return 0;  // ↳ Folgt der noch offenen Sechserpackung zurück zum Saatplan.
        Must(Selected==right&&Crop=="pea"&&Density==1&&V.F.Money==balance&&!V.Busy&&!Ui.HasAction("Aussaat freigeben"),"Rückkehr zur belegten Fläche ohne Auftrag");  // ↳ Kein Ersatzbeet und keine zweite Zahlung.
        LoadWorld(Valley.Create(264));yield return 0;SwitchTool("sow");yield return 0;  // ↳ Ein anderer Hof darf die Auswahl nicht erben.
        Must(V.Diary.Sowing==null&&V.PendingPurchase==null&&Selected==0&&!Ui.HasAction("Saatplan öffnen")&&!Ui.HasAction("Transport und Ausgabe"),"Kein Saatplan auf fremdem Hof");  // ↳ Verlangt die hofeigene Auswahl.
        LoadWorld(ValleyStore.Decode(occupied));yield return 0;SwitchTool("sow");yield return 0;Hit("Saatplan öffnen");yield return 0;  // ↳ Lädt wieder den Hof mit dem belegten Ziel.
        Hit("Transport und Ausgabe");yield return 0;Hit("Abholung starten");Drain();yield return 0;  // ↳ Erst dieser ausdrückliche Auftrag holt die Restmenge ab.
        SwitchTool("sow");yield return 0;Hit("Saatplan öffnen");yield return 0;  // ↳ Der ursprüngliche Bereich bleibt trotz vollständiger Lieferung belegt.
        Must(!Ui.HasAction("Transport und Ausgabe")&&!Ui.HasAction("Aussaat freigeben")&&V.FreeSeed("pea")==7&&V.F.Find(left)!.Crop=="","Keine automatische Ersatzfläche");  // ↳ Bezahlt und geliefert bedeutet keine Aussaat.
        Hit("Anderes Beet wählen");yield return 0;  // ↳ Verlässt den gesperrten Saatplan über den Weg zur Auswahl.
        Must(Tool=="look"&&Panel==""&&Crop=="pea"&&Density==1&&V.Diary.Sowing?.Site==right&&!V.Busy,"Beetwechsel wartet auf eine ausdrückliche Auswahl");  // ↳ Der nächste Klick löst keine Aussaat aus.
        Inspect(left,true);yield return 0;Hit("Saatgut wählen");yield return 0;Hit("Saatgut nachkaufen");yield return 0;  // ↳ Wählt den freien Bereich ausdrücklich mit der gemerkten Kultur.
        Must(V.Diary.Sowing is {Crop:"pea",Density:1} plan&&plan.Site==left&&V.ReviewSowing().Demand?.Required==2&&!V.Busy,"Neuer Flächenbedarf mit altem Abstand");  // ↳ Die kleinere Teilfläche braucht zwei Portionen.
        Hit("Aussaat freigeben");Drain();yield return 0;  // ↳ Erteilt den neuen Auftrag erst nach der Prüfung.
        Must(V.F.Find(right)?.Crop=="radish"&&V.F.Find(left) is {Crop:"pea",Density:1}&&V.FreeSeed("pea")==5&&V.F.Money==balance&&V.PendingPurchase==null,"Bereich neu gewählt und einmal bezahlt");  // ↳ Prüft Saatverbrauch, Belegung und Kasse.
        GD.Print("OK SAATUMWEG 3D · belegtes Ziel, Restabholung, Hofwechsel und freie Teilfläche erst nach neuer Wahl mit gemerktem Abstand gesät");  // ↳ Belegt die gesonderte Fortsetzung mit aktivem Flächenschutz.
    }  // ↳ Ende der Probe zur belegten Teilfläche.
    IEnumerable<int> SmallerMarketChecks(){  // ↳ Prüft die Auswahl im echten Handelsfenster vor der Freigabe.
        phase="Teilmenge am Dorfmarkt";  // ↳ Ordnet mögliche Bedienfehler dem richtigen Fenster zu.
        foreach(int n in new[]{0,3,1,2}){  // ↳ Prüft fehlenden, vollen und knapp ausreichenden Etat.
            var farm=Valley.Create(263);  // ↳ Gleiche Ware und Preise bei wechselnden Geldbörsen verwenden.
            decimal price=farm.Game.Value("carrot",1,n);  // ↳ Ein Haushalt kann genau diese Anzahl bezahlen.
            foreach(var buyer in farm.Buyers)buyer.Wallet=buyer.Id==2?price:0;  // ↳ Ein Zusammenlegen der Etats ausschließen.
            farm.F.Bag["carrot"][1]=3;  // ↳ Drei frei verfügbare Möhren bereitstellen.
            for(int i=0;i<3;i++)farm.S.Lots.Add(new(farm.F.Next++,"carrot",1,1,1,Valley.ShelfLife("carrot")));  // ↳ Gültige einzelne Chargen anlegen.
            LoadWorld(farm);yield return 0;  // ↳ Der Wechsel muss alte Preisvorschläge verwerfen.
            Open("shop");yield return 0;Hit("Charge carrot 1");yield return 0;  // ↳ Die ganze Menge im Handel auswählen.
            Must(Amount==3&&Ui.HasAction("Teilmenge wählen")==(n is 1 or 2)&&Ui.HasAction("Zum Markt bringen")==(n==3),"Teilmenge passend zum Etat");  // ↳ Keine falsche Freigabe bei leerer oder voller Geldbörse.
            if(n is 0 or 3)continue;  // ↳ Nur die beiden Teillieferungen tatsächlich ausführen.
            var before=ValleyStore.Encode(V);decimal cash=V.F.Money;  // ↳ Geld und Vorrat vor der Auswahl sichern.
            Hit("Teilmenge wählen");yield return 0;  // ↳ Die angezeigte Menge übernehmen.
            Must(Amount==n&&Ui.HasAction("Zum Markt bringen")&&!Ui.HasAction("Teilmenge wählen")&&before.SequenceEqual(ValleyStore.Encode(V)),"Vorschau ohne Auftrag");  // ↳ Nur der Regler darf sich ändern.
            Hit("Zum Markt bringen");yield return 0;  // ↳ Erst nach Bestätigung zum Markt aufbrechen.
            Must(V.Busy&&V.F.Money==cash&&V.Stock==3,"Keine Vorabzahlung");  // ↳ Die Übergabe abwarten.
            LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Drain();yield return 0;  // ↳ Den Auftrag im geladenen Spiel abschließen.
            Must(V.Stock==3-n&&V.F.Money==cash+price&&V.S.People[2].Wallet==0&&V.BudgetOf(2).Single().Farm==price,"Restbestand und Gegenkonto");  // ↳ Nur die gewählte Menge darf bezahlt sein.
        }  // ↳ Ende der vier Etatgrenzen.
        GD.Print("OK TEILMENGE 3D · 0 bis 3 Stück · Auswahl ohne Buchung · Freigabe, Laden, Rest und Gegenkonto");  // ↳ Bestätigt die Bedienfolge.
    }  // ↳ Ende der Marktprobe.
    IEnumerable<int> FlowerChecks(){
        phase="Floristik";
        var farm=Valley.Create(263);
        farm.F.Money=250;
        Must(farm.Build("stand",new Cell(0,5)).Ok,"Eigener Hofstand");
        foreach(var buyer in farm.Buyers)buyer.Wallet=200;
        const string key="sunflower";
        farm.F.House[key][1]=3;
        for(int i=0;i<3;i++)farm.S.Lots.Add(new(farm.F.Next++,key,1,1,1,Valley.ShelfLife(key)));
        LoadWorld(farm);yield return 0;
        var before=ValleyStore.Encode(V);
        Open("shop");yield return 0;Hit("Charge sunflower 1");yield return 0;
        int controls=Ui.AuditPremium();
        Hit("Floristik");yield return 0;yield return 0;
        controls+=Ui.AuditPremium();
        Must(Ui.HasAction("Strauß binden")&&before.SequenceEqual(ValleyStore.Encode(V)),"Vorschau frei");
        KeyPress(Key.Escape);yield return 0;
        Must(Panel=="shop"&&Ui.HasAction("Floristik")&&before.SequenceEqual(ValleyStore.Encode(V)),"Zurück zur Auswahl");
        Hit("Floristik");yield return 0;Hit("Strauß binden");yield return 0;
        Must(V.S.Bouquet is {Phase:BouquetPhase.Binding}&&V.FreeForSale(key,1)==0,"Alle Stiele reserviert");
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Drain();yield return 0;
        Must(V.S.Bouquet is {Phase:BouquetPhase.Bound},"Auftrag nach Laden ausgeführt");
        Open("shop");yield return 0;Hit("Floristik");yield return 0;yield return 0;
        controls+=Ui.AuditPremium();
        int stall=V.S.Sites.Single(site=>site.Kind=="stand").Id;
        var quote=V.BouquetOffer(stall)!;
        Must(quote!=null&&Ui.HasAction("Strauß verkaufen")&&Ui.HasAction("Strauß lösen"),"Verkauf oder Freigabe");
        decimal money=V.F.Money;
        Hit("Strauß verkaufen");yield return 0;
        Must(V.S.Bouquet is {Phase:BouquetPhase.Transit}&&money==V.F.Money,"Kein Vorschuss");
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Drain();yield return 0;
        Must(V.S.Bouquet==null&&V.Stock==0&&V.F.Money==money+quote!.Price&&V.Pantry(quote.Buyer)==0,"Blumen bezahlt und nicht verzehrt");
        GD.Print($"OK FLORISTIK 3D · drei Sonnenblumen, Vorschau, Esc, Binden und Verkauf nach Laden, {controls} Bedienflächen");
    }
    IEnumerable<int> RemainderChecks(){  // ↳ Prüft die Entscheidung zwischen einer kleinen Runde und einer größeren Auswahl.
        phase="Teilladung im Tourplan";  // ↳ Ordnet mögliche Bedienfehler der Vorschau zu.
        var farm=Valley.Create(263);  // ↳ Beginnt mit allen vier Haushalten.
        farm.F.Bag["carrot"][1]=6;  // ↳ Die Ware füllt eine Handladung.
        for(int i=0;i<6;i++)farm.S.Lots.Add(new(farm.F.Next++,"carrot",1,1,1,Valley.ShelfLife("carrot")));  // ↳ Jeder Zugang erhält seine eigene Herkunft.
        farm.S.People[2].Wallet=farm.PlanFreight(new(0,Valley.Village,1,Mask:1)).Value;  // ↳ Die erste Tür kann genau ein Stück abnehmen.
        LoadWorld(farm);yield return 0;  // ↳ Erneuert auch den vorherigen Entwurf.
        Open("shop");yield return 0;Hit("Lieferungen");yield return 0;  // ↳ Der Handelsweg führt direkt zur Planung.
        var before=ValleyStore.Encode(V);  // ↳ Der Vergleich darf weder reservieren noch verkaufen.
        foreach(int id in new[]{3,4,5}){  // ↳ Schränkt die Vorschau auf eine Tür ein.
            Ui.Widget<CheckButton>("tour.b"+id).ButtonPressed=false;yield return 0;  // ↳ Verwendet dieselben Schalter wie im Spiel.
        }  // ↳ Ende der Haushaltswahl.
        Must(Ui.TourLimitNote=="Kaufkraft begrenzt · 5 Stück übrig"&&Ui.HasAction("Dorfrunde starten"),"Begründete, freigabefähige Teilladung");  // ↳ Der Ladeschein nennt keine einzelnen Geldbeträge.
        Ui.AuditPremium();Hit("Alle Haushalte prüfen");yield return 0;yield return 0;  // ↳ Aktiviert die übrigen Haushalte ohne die Fahrt zu starten.
        Must(Ui.TourLimitNote==""&&!Ui.HasAction("Alle Haushalte prüfen")&&Enumerable.Range(2,4).All(i=>Ui.Widget<CheckButton>("tour.b"+i).ButtonPressed)&&  // ↳ Nach der Erweiterung entfällt der alte Hinweis.
            before.SequenceEqual(ValleyStore.Encode(V)),"Geänderte Auswahl ohne Reservierung");  // ↳ Der gesamte Hof bleibt unverändert.
        Hit("Dorfrunde starten");yield return 0;  // ↳ Erst die ausdrückliche Bestätigung vergibt die Fahrt.
        Must(V.Trip is {Units:6},"Sechs Stück für die erweiterte Auswahl");  // ↳ Die alte Teilmenge darf nicht übernommen werden.
        Drain();yield return 0;  // ↳ Wartet alle tatsächlichen Übergaben ab.
        Must(V.Trip==null&&V.Stock==0,"Ware nach der Dorfrunde vollständig abgesetzt");  // ↳ Kontrolliert den realen Abgang.
        GD.Print("OK TEILLADUNG 3D · fünf Stück übrig, Haushalte erweitern, sechs Stück erst nach Freigabe ausliefern");  // ↳ Bestätigt die vollständige Bedienfolge.
    }  // ↳ Ende der Bedienprobe für Teilladungen.
    IEnumerable<int> StoreTabChecks(){  // ↳ Prüft die sichtbaren Reiter und echte Rückwege mit großer Schrift.
        phase="Fachmarktreiter";int previous=Desk.Text;Desk.Text=120;  // ↳ Belastet den verfügbaren Platz im Dialog.
        LoadWorld(Valley.Create(263));Open("");yield return 0;  // ↳ Beginnt ohne Waren im Korb.
        Hit("Handel");yield return 0;Hit("Fachmarkt");yield return 0;Hit("Weiter");yield return 0;  // ↳ Wählt die zweite Katalogseite.
        string[] VisibleItems()=>Ui.Faces.Where(f=>f.Id.StartsWith("Artikel ")&&f.Hit>=0).Select(f=>f.Id).ToArray();  // ↳ Vergleicht die tatsächlich erreichbaren Treffer.
        var page=VisibleItems();int targets=Ui.AuditStorePane("Marktartikel");  // ↳ Misst Fenster und Treffer statt nur den Reiterzustand.
        Must(page.Length>=7&&!Ui.Shows("Fachmarkt bezahlen")&&!Ui.Shows("Vorbestellungen"),"Nur Katalog und gültige Reiter");  // ↳ Ohne Auftrag erscheint kein leerer Vorbestellreiter.
        Hit("Lieferplan");yield return 0;Hit("Marktartikel");yield return 0;  // ↳ Verändert dabei weder Sortierung noch Seite.
        Must(page.SequenceEqual(VisibleItems()),"Katalogseite nach Rückkehr");  // ↳ Eine Rückkehr zur ersten Seite wäre hier falsch.
        var search=Ui.Widget<LineEdit>("retail.search");  // ↳ Nutzt das Suchfeld wie im Spiel.
        search.Text="Erbse";search.EmitSignal(LineEdit.SignalName.TextChanged,search.Text);yield return 0;  // ↳ Schränkt die Liste auf Erbsen ein.
        Hit("Artikel pea");yield return 0;Hit("Auf die Liste");yield return 0;  // ↳ Merkt eine Einzelportion als Entwurf.
        Ui.Widget<HSlider>("retail.count").Value=3;yield return 0;  // ↳ Die abweichende Wunschmenge bleibt unverbindlich.
        var before=ValleyStore.Encode(V);  // ↳ Vergleicht den vollständigen Hof vor und nach den Reiterwechseln.
        Hit("Marktkorb");yield return 0;yield return 0;targets+=Ui.AuditStorePane("Marktkorb");  // ↳ Prüft die Mengenkarte neben dem Beleg.
        Must(!search.Visible&&Ui.HasAction("Position pea")&&Ui.HasAction("Fachmarkt bezahlen")&&!Ui.HasAction("Artikel pea"),"Nur Kasse aktiv");  // ↳ Kein unsichtbarer Suchtreffer empfängt Eingaben.
        Hit("Lieferplan");yield return 0;yield return 0;targets+=Ui.AuditStorePane("Lieferplan");  // ↳ Prüft die Lieferantenansicht ohne Kassenspalte.
        Must(!Ui.Shows("Fachmarkt bezahlen")&&!Ui.Shows("Auf die Liste")&&!Ui.Shows("Position pea"),"Keine verdeckte Buchung");  // ↳ Weder Entwurf noch Kauf sind im Lieferplan anklickbar.
        Hit("Regal & Nachschub");yield return 0;  // ↳ Die Vorschau gehört zum gewählten Artikel.
        Must(Ui.ShownShelf==V.PlanShelf("pea",3),"Entwurf für den Nachschub");  // ↳ Die Anfrage berücksichtigt die offene Mengenwahl.
        Hit("Zurück zum Artikel");yield return 0;yield return 0;  // ↳ Öffnet wieder dieselbe Suche.
        Must(search.Visible&&search.Text=="Erbse"&&Ui.Widget<HSlider>("retail.count").Value==3&&before.SequenceEqual(ValleyStore.Encode(V)),"Suche, Entwurf und Hof unverändert");  // ↳ Prüft auch die fehlende Buchung.
        Hit("Marktkorb");yield return 0;Hit("Warenkorbpreise");yield return 0;  // ↳ Erklärt nur die gespeicherte Menge.
        Must(Ui.BasketPriceView.Units==1,"Offene Mengenwahl wurde nicht übernommen");  // ↳ Keine automatische Mengenübernahme.
        KeyPress(Key.K,true);yield return 0;Choose("knowledge.kind",5);yield return 0;  // ↳ Öffnet Wissen aus der Preisansicht.
        var query=Ui.Widget<LineEdit>("knowledge.find");query.Text="Leuchtenbausatz";query.EmitSignal(LineEdit.SignalName.TextChanged,query.Text);yield return 0;  // ↳ Sucht einen anderen Artikel.
        Hit("Wissen shop/lamp");yield return 0;Hit("Wissen öffnen");yield return 0;yield return 0;  // ↳ Führt aus dem Wissen zum wirklichen Treffer.
        Must(Ui.HasAction("Artikel lamp")&&Ui.HasAction("Auf die Liste")&&!Ui.Shows("Zurück zum Warenkorb"),"Wissensziel im Katalog");  // ↳ Der alte Preisdialog darf das Ziel nicht verdecken.
        Hit("Marktkorb");yield return 0;  // ↳ Kehrt zum ursprünglichen Entwurf zurück.
        Must(Ui.HasAction("Position pea")&&!Ui.Shows("Position lamp")&&V.PendingPurchase==null&&V.F.Money==32,"Wissen wahrt die Liste");  // ↳ Das Nachschlagen legt keine Ware in den Korb.
        Desk.Text=previous;Open("");yield return 0;  // ↳ Übergibt die alte Schriftgröße an die Folgeproben.
        GD.Print($"OK FACHMARKTREITER 3D · 970 Breite, {targets} Ziele, Seite, Suche, Mengenentwurf, Wissen und Warenkorb ohne Kauf");  // ↳ Meldet die geprüften Wege.
    }  // ↳ Schließt den unabhängigen Reiterwechsel ab.
    IEnumerable<int> SeedBasketBackChecks(){  // ↳ Prüft den unbezahlten Einkaufsentwurf unabhängig von den Abholungsproben.
        phase="Rückweg vom Saatkauf";int previous=Desk.Text;Desk.Text=120;  // ↳ Beide Eingabearten verwenden die große Spielschrift.
        if(RequestedFormat() is {} format)foreach(int frame in UseFormat(format))yield return frame;  // ↳ Nutzt auf Wunsch die echte Fenstergröße des jeweiligen Prüflaufs.
        var issues=new List<string>();int controls=0;  // ↳ Sammelt Abweichungen beider Wege, ohne eine fehlende Bedienfläche zu übergehen.
        try{  // ↳ Stellt die Schriftgröße auch bei einer Abweichung wieder her.
            foreach(bool keyboard in new[]{false,true}){  // ↳ Jede Eingabeart beginnt auf einem neuen, identischen Hof.
                string input=keyboard?"Tastatur":"Maus";  // ↳ Nennt im Prüfprotokoll den tatsächlich benutzten Weg.
                LoadWorld(Valley.Create(263));V.F.Money=500;yield return 0;  // ↳ Der Preis ist bezahlbar, es wird aber nichts gekauft.
                Must(V.PrepareBeds([new(0,0),new(4,0),new(4,4),new(0,4)],PlotStyle.Polygon).Ok,"Beet für den Saatrückweg");Drain();  // ↳ Erzeugt ein echtes teilbares Beet.
                int left=V.At(new(0,0))!.Id;Must(V.SplitBed(left,false,1).Ok,"Saatrückweg · Teilung");  // ↳ Links verbleibt die kleinere Vergleichsfläche.
                int right=V.At(new(3,0))!.Id;Crop="pea";Density=1;Inspect(right,true);yield return 0;  // ↳ Nur der rechte Bereich braucht sechs Portionen der dichten Erbsensaat.
                IEnumerable<int> Activate(string label){  // ↳ Bedient sichtbare Eingabeziele ohne direkten Aufruf ihrer Aktionen.
                    if(keyboard){  // ↳ Die Tastatur erreicht ihre Ziele über die reguläre Fokusreihenfolge.
                        if(!Ui.HasCursor)KeyPress(Key.F6);  // ↳ Behält eine bereits vorhandene Rückkehrmarkierung bei.
                        for(int i=0;i<=Ui.Faces.Count&&Ui.FocusName!=label;i++)KeyPress(Key.Tab);  // ↳ Prüft, dass jede aufgerufene Fläche per Tab erreichbar ist.
                        yield return 0;Must(Ui.FocusName==label,"Tastaturziel fehlt · "+label);KeyPress(Key.Enter);  // ↳ Aktiviert erst nach dem Zeichnen der Markierung.
                    }else{  // ↳ Die Maus nutzt die wirkliche Position bei großer Schrift.
                        var at=Ui.Spot(label)??throw new InvalidOperationException("Mausziel fehlt · "+label);  // ↳ Kein Ersatzklick außerhalb der sichtbaren Fläche.
                        MouseAt(at);MouseAt(at,false);  // ↳ Sendet getrenntes Drücken und Loslassen an das Spielfenster.
                    }  // ↳ Ende der Bedienung für genau ein Ziel.
                    yield return 0;yield return 0;  // ↳ Wartet auch auf die erneute Anordnung der Eingabefelder.
                }  // ↳ Ende des normalen Bedienwegs.
                foreach(int f in Activate("Saatgut wählen"))yield return f;  // ↳ Übernimmt die rechte Teilfläche aus dem Beetfenster.
                int ownPage=Ui.ViewedSeedPage;  // ↳ Die Seite der Erbse muss von der zuletzt besuchten Seite unterscheidbar sein.
                foreach(int f in Activate(Ui.HasAction("Saat weiter")?"Saat weiter":"Saat zurück"))yield return f;  // ↳ Blättert zur Orientierung, ohne die Kultur zu wechseln.
                int page=Ui.ViewedSeedPage;Must(page!=ownPage&&Crop=="pea"&&Density==1,"Saatseite vor Einkauf");  // ↳ Belegt die vom Standard abweichende Listenposition.
                World.Focus(new(1.75f,0,2.4f),13);World.Pitch=1.07f;World.Yaw=.26f;World.Camera(V,0,true);  // ↳ Beide Bereiche bleiben im selbst gewählten Blick, statt das rechte Beet neu zu zentrieren.
                foreach(int f in Activate("Saatgut nachkaufen"))yield return f;  // ↳ Erst dieser Schritt merkt die Wahl im Gartenbuch.
                Must(Ui.PlanningSeed&&V.Diary.Sowing is {Crop:"pea",Density:1} plan&&plan.Site==right&&V.ReviewSowing().Demand?.Required==6,"Erbsensaat am richtigen Ziel");  // ↳ Der Weg beginnt mit genau einem geplanten Sechserpack.
                controls+=Ui.AuditPremium();var camera=World.Target;var before=ValleyStore.Encode(V);  // ↳ Vergleicht den vollständigen Hof einschließlich Kosten, Saat und Arbeitsliste.
                foreach(int f in Activate("Saatliste prüfen"))yield return f;  // ↳ Öffnet den noch unbezahlten Korb aus dem Saatplan.
                Must(Ui.HasAction("Nutzung bulk.pea")&&Ui.HasAction("Fachmarkt bezahlen"),"Rückweg am Erbsenartikel");  // ↳ Die Gegenprobe ist nur mit tatsächlich bestellbarer Ware aussagekräftig.
                controls+=Ui.AuditStorePane("Marktkorb");  // ↳ Prüft den Kassenreiter und seine Beschriftungen bei großer Schrift.
                foreach(int f in Activate("Marktartikel"))yield return f;  // ↳ Prüft die Katalogposition auch über den Fensterwechsel hinweg.
                var search=Ui.Widget<LineEdit>("retail.search");search.Text="e";search.EmitSignal(LineEdit.SignalName.TextChanged,search.Text);yield return 0;yield return 0;  // ↳ Setzt einen realen Suchfilter mit mehr als einer Ergebnisseite.
                foreach(int f in Activate("Weiter"))yield return f;  // ↳ Wechselt von der ersten zur zweiten Trefferseite.
                string[] Articles()=>Ui.Faces.Where(x=>x.Hit>=0&&x.Id.StartsWith("Artikel ",StringComparison.Ordinal)).Select(x=>x.Id).ToArray();  // ↳ Vergleicht sichtbare Artikel statt einer angenommenen Seitennummer.
                var rows=Articles();Must(rows.Length>1&&Ui.HasAction("Zurück"),"Gefilterte zweite Katalogseite");  // ↳ Ein leerer Katalog ist keine aussagekräftige Gegenprobe.
                foreach(int f in Activate("Marktkorb"))yield return f;  // ↳ Das Blättern verändert weder die gewählte Position noch die Menge.
                foreach(int f in Activate("Nutzung bulk.pea"))yield return f;  // ↳ Nutzt den bestehenden Rückweg am angezeigten Sechserpack.
                Must(Ui.PlanningSeed&&Selected==right&&Crop=="pea"&&Density==1&&Ui.HasAction("Saatliste prüfen"),input+" · falscher Saatplan");  // ↳ Eine zufällige andere freie Fläche ist kein Ersatz.
                if(!World.Target.IsEqualApprox(camera))issues.Add(input+" · Kamera springt von "+camera+" auf "+World.Target);  // ↳ Die Rückkehr ist kein neuer Zentrierungsauftrag.
                if(Ui.ViewedSeedPage!=page)issues.Add(input+" · Saatseite "+(page+1)+" wird "+(Ui.ViewedSeedPage+1));  // ↳ Nach dem Rückweg muss die durchblätterte Seite erhalten bleiben.
                if(keyboard&&Ui.FocusName!="Saatliste prüfen")issues.Add(input+" · Rückkehrfokus fehlt am Ausgangsknopf");  // ↳ Die Tastatur soll direkt am auslösenden Handgriff weiterarbeiten können.
                foreach(int f in Activate("Saatliste prüfen"))yield return f;  // ↳ Öffnet denselben unveränderten Einkaufsentwurf erneut.
                foreach(int f in Activate("Marktartikel"))yield return f;  // ↳ Der Wechsel zur Artikelliste ist keine neue Suche.
                if(Ui.Widget<LineEdit>("retail.search").Text!="e"||!rows.SequenceEqual(Articles()))issues.Add(input+" · Filter oder zweite Artikelseite verloren");  // ↳ Eine leere Suche und die erste Seite wären eine andere Ansicht.
                foreach(int f in Activate("Marktkorb"))yield return f;  // ↳ Gibt keine Zahlung frei.
                foreach(int f in Activate("Nutzung bulk.pea"))yield return f;  // ↳ Auch die zweite Rückkehr bleibt am selben Beet.
                Must(!V.Busy&&V.PendingPurchase==null&&V.FreeSeed("pea")==0&&before.SequenceEqual(ValleyStore.Encode(V)),input+" · Vorschau verändert den Hof");  // ↳ Keine Doppelbuchung, Vormerkung oder stille Änderung der Einkaufsliste.
                controls+=Ui.AuditPremium();  // ↳ Verifiziert die zurückgekehrten Bedienflächen am unveränderten Plan.
            }  // ↳ Ende der getrennten Maus- und Tastaturfolgen.
            Must(issues.Count==0,"Saatrückweg · "+string.Join(" | ",issues));  // ↳ Meldet alle verlorenen Zustände beider Eingabearten gemeinsam.
            GD.Print($"OK SAATRÜCKWEG · {GetWindow().Size} · 120 % Schrift · Maus und Tastatur · Teilfläche, Dichte, Saatseite, Suche, Artikelseite, Kamera und Fokus · {controls} Bedienflächen ohne Buchung");  // ↳ Protokolliert ausschließlich die wirklich verwendete Fenstergröße.
        }finally{Desk.Text=previous;}  // ↳ Beeinflusst die nachfolgenden Verkaufsproben nicht.
    }  // ↳ Ende der Gegenprobe zum unbezahlten Saatentwurf.
    IEnumerable<int> RackDifferenceChecks(){  // ↳ Vergleicht beide Regalhandlungen mit der tatsächlichen Kasse, auch am Angebotstag.
        int previous=Desk.Text;Desk.Text=120;phase="Preisvergleich am Regal";  // ↳ Nutzt dieselbe schmale Seitenleiste bei vergrößerter Schrift.
        try{  // ↳ Der nächste Prüfhof soll seine bisherigen Einstellungen behalten.
            foreach(bool reduced in new[]{false,true}){  // ↳ Zuerst ohne Angebot, danach mit zusätzlichem Tagesnachlass auf die Mengenstaffel.
                var farm=Valley.Create(263);farm.F.Options.Length=7;farm.F.Money=500;int percent=0;  // ↳ Dieselbe Ausgangslage wie an der Kasse des Saatguthauses.
                if(reduced){  // ↳ Der Kalender bestimmt die Aktion ohne Eingriff in die Preise.
                    var offer=Enumerable.Range(1,40).Select(farm.OfferOfWindow).First(o=>o?.Supplier.Key=="saat")!;  // ↳ Greift nur auf einen tatsächlich stattfindenden Angebotstag zu.
                    while(farm.F.Day<offer.From)Must(farm.Finish().Ok,"Bis zum Angebot des Saatguthauses spielen");  // ↳ Die Lieferungen des Markts laufen regulär weiter.
                    percent=offer.Percent;  // ↳ Die unabhängige Erwartung rundet erst den Staffelpreis und danach die Angebotsstufe.
                }  // ↳ Ende der Kalendervorbereitung.
                LoadWorld(farm);Open("");yield return 0;  // ↳ Setzt den vorherigen Wagen und die Marktauswahl vollständig zurück.
                Hit("Markthalle");Drain();yield return 0;Hit("Wagen Einkaufswagen");yield return 0;  // ↳ Ein echter Wagen erlaubt neben der Saat einen weiteren Artikel.
                decimal cash=V.F.Money,extra=0;  // ↳ Vor der Bestätigung darf auch ein mehrteiliger Wagen keine Zahlung auslösen.
                if(reduced){  // ↳ Mit Kompost zeigt die Summe wirklich den gesamten Wagen statt nur die Saatposition.
                    Ui.MarketObject(V.Hall.Bay("compost").Shelf,true);yield return 0;Hit("Einpacken");Drain();yield return 0;  // ↳ Legt eine zweite Warengruppe in den Wagen.
                    extra=V.TillQuote().Cost;Must(extra>0&&V.Off("compost")==0,"Kompost ohne Saatrabatt");  // ↳ Nimmt diesen unberührten Betrag in beide Endpreise auf.
                }  // ↳ Ende der zweiten Warenposition.
                decimal FourOrFive(decimal line)=>extra+Bloom.Euro.Round(line*(100-percent)/100);  // ↳ Wendet die Tagesstufe auf den bereits gerundeten Positionspreis an.
                decimal four=FourOrFive(42m),five=FourOrFive(49.88m),change=five-four;  // ↳ Fünfmal 10,50 Euro abzüglich fünf Prozent ergibt 49,875 Euro vor Rundung.
                Must(V.Off("pea")==percent&&V.SetCartLimit(five).Ok,"Wagenlimit auf den exakten Fünferpreis setzen");  // ↳ Gerade die letzte Packung muss noch in das Budget passen.
                Ui.MarketObject(V.Hall.Bay("pea").Shelf,true);yield return 0;  // ↳ Am selben Regal werden später beide Richtungen geprüft.
                Ui.Widget<SpinBox>("hall.count.number").Value=4;yield return 0;yield return 0;  // ↳ Die erste Auswahl liegt noch unter der Mengenstaffel.
                Hit("Einpacken");Drain();yield return 0;  // ↳ Die Figur entnimmt vier Portionen und bezahlt noch nichts.
                LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Ui.MarketObject(V.Hall.Bay("pea").Shelf,true);yield return 0;yield return 0;  // ↳ Ein erneuter Besuch zeigt als Auswahl wieder ein Stück.
                Must(V.InCart("pea")==4&&V.TillQuote().Cost==four&&V.Cart?.Limit==five,"Vier Portionen und Wagenlimit nach Laden");  // ↳ Die Mengenstaffel gilt für die ganze Position.
                var pristine=ValleyStore.Encode(V);int controls=Ui.AuditPremium();yield return 0;  // ↳ Der Vergleich selbst bleibt ohne Wirkung.
                void Price(string action,decimal delta,decimal total){  // ↳ Die Erklärung des echten Knopfes muss dieselben Zahlen wie die Regalzeile ausgeben.
                    string wanted=Bloom.Euro.Show(delta,true)+" → "+Bloom.Euro.Show(total);  // ↳ Bezieht die Richtung auf den unveränderten Wagen vor dem Klick.
                    Must(Ui.HasAction(action)&&Ui.TipFor(action).Contains(wanted),$"Regal {action} · erwartet {wanted} · angezeigt {Ui.TipFor(action)}");  // ↳ Die alte Ansicht nennt hier nur die Reservierung.
                }  // ↳ Ende des Abgleichs mit der sichtbaren Bedienhilfe.
                Price("Einpacken",change,five);Must(pristine.SequenceEqual(ValleyStore.Encode(V)),"Vergleichen ohne Eingriff");  // ↳ Ohne Aktion steigt der Betrag nur um 7,88 Euro.
                Hit("Einpacken");Drain();yield return 0;yield return 0;  // ↳ Erreicht genau die erste Mengenschwelle.
                Must(V.TillQuote() is {Block:""} atLimit&&atLimit.Cost==five&&V.InCart("pea")==5,"Fünf Portionen zum angezeigten Endbetrag");  // ↳ Das Limit ist bis zum letzten Cent nutzbar.
                Price("Rückgabe",-change,four);controls+=Ui.AuditPremium();  // ↳ Zurückstellen nimmt den Mengenrabatt auch für die übrigen vier Stück zurück.
                Hit("Rückgabe");Drain();yield return 0;yield return 0;  // ↳ Tatsächlich eine Portion am selben Regal zurückstellen.
                Must(V.TillQuote().Cost==four&&V.InCart("pea")==4&&V.F.Money==cash,"Rückweg auf vier ohne Zahlung");  // ↳ Die Differenz muss auch rückwärts stimmen.
                Price("Einpacken",change,five);Hit("Einpacken");Drain();yield return 0;  // ↳ Die kontrollierte Menge für die wirkliche Zahlung wiederherstellen.
                Hit("Gang 2");yield return 0;Hit("Kassenweg");Drain();yield return 0;  // ↳ Erst am Ende darf eine Zahlung erfolgen.
                Must(V.F.Money==cash&&V.TillQuote().Cost==five&&V.PendingPurchase==null,"Vorschau bis zur Kasse unverbindlich");  // ↳ Weder Regal noch Kassenweg buchen Geld.
                Hit("An der Kasse bezahlen");yield return 0;  // ↳ Der echte Kassenbeleg entscheidet über den Endbetrag.
                Must(V.S.Retail!.LastSlip is {} bill&&bill.Lines.Sum(l=>l.Price)==five&&bill.Lines.Single(l=>l.Key=="pea").Price==five-extra&&  // ↳ Summiert unabhängig alle bezahlten Zeilen einschließlich des Komposts.
                    V.F.Money==cash-five&&V.PendingPurchase!=null&&controls>0,"Ein Beleg und eine Zahlung zum Wagenpreis");  // ↳ Verhindert einen abweichenden Betrag bei der Übergabe an die Ausgabe.
            }  // ↳ Beide Kalenderlagen sind vollständig durchgespielt.
            GD.Print("OK REGALDIFFERENZ · 120 % Schrift, vier und fünf Erbsenportionen, 7,88 € hin und zurück, Tagesangebot mit Kompost, Laden, Wagenlimit und Kassenbeleg");  // ↳ Der Marker gilt erst nach beiden Zahlungen.
        }finally{Desk.Text=previous;}  // ↳ Stellt die vorgefundene Schriftgröße wieder her.
    }  // ↳ Ende der Regalprobe.
    IEnumerable<int> CourierChecks(){  // ↳ Verfolgt eine einzelne bezahlte Handladung und die eigene Abholung des Rests.
        phase="Zeitfenster an der Ausgabe";int previous=Desk.Text;Desk.Text=120;  // ↳ Die verfügbare Breite an der Rampe mit vergrößerter Schrift prüfen.
        LoadWorld(Valley.Create(37));yield return 0;V.F.Money=100;int stock=V.InStore("pea");  // ↳ Auf diesem Hof ist Mira noch nicht für eine Schicht gebucht.
        Must(V.Checkout(V.QuoteBasket([new("pea",4)])).Ok,"Vier Erbsenportionen zur Ausgabe");  // ↳ Echte Zahlung für Ware, die noch nicht genutzt werden kann.
        decimal cash=V.F.Money;var before=ValleyStore.Encode(V);  // ↳ Eine reine Fahrtauskunft kostet nichts.
        Ui.MarketObject(V.Hall.Dock,true);yield return 0;Hit("Einzellieferung");yield return 0;  // ↳ An der Ausgabe den zweiten Transportweg öffnen.
        Must(Ui.Widget<OptionButton>("courier.start").Selected==0&&Ui.Widget<OptionButton>("courier.units").Selected==3,"Sofortige volle Ladung voreingestellt");  // ↳ Der bisherige Weg bleibt als Ausgangswahl erhalten.
        Choose("courier.start",1);Choose("courier.units",1);yield return 0;Ui.AuditPremium();  // ↳ Zwei Stück im ersten späteren Lieferfenster wählen.
        Hit("Zustellung abbrechen");yield return 0;  // ↳ Vor der Zahlung ist der Rückweg frei.
        Must(before.SequenceEqual(ValleyStore.Encode(V))&&Ui.HasAction("Ab Rampe"),"Keine Bindung durch die Vorschau");  // ↳ Noch kein Geld und keine reservierte Zeit.
        Hit("Einzellieferung");yield return 0;Choose("courier.start",1);Choose("courier.units",1);yield return 0;  // ↳ Die Wahl bewusst erneut treffen.
        Hit("Zustellung buchen");yield return 0;yield return 0;  // ↳ Erst die ausdrückliche Freigabe darf belasten.
        Must(V.PendingPurchase is {Slot:{Units:2,Start:540},OnBoard:0} o&&Ui.PickupNote(o).Contains("9–12 Uhr")&&  // ↳ Die Anzeige muss zum gespeicherten Termin passen.
            V.F.Money==cash-Valley.CourierFee&&!Ui.HasAction("Ab Rampe")&&!Ui.HasAction("Zustellung buchen"),"Eine Fahrt bezahlt, keine zweite Vergabe");  // ↳ Solange Mira wartet, bleibt der bezahlte Auftrag gebunden.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Ui.MarketObject(V.Hall.Dock,true);yield return 0;  // ↳ Die Wartezeit muss auch nach Laden gelten.
        V.Advance((539-V.F.Minutes)/Valley.ClockRate);yield return 0;  // ↳ Die letzte volle Minute vor neun kontrollieren.
        Must(V.InStore("pea")==stock&&V.PendingPurchase is {OnBoard:0,Delivered:0}&&V.Helper.Work==0,"Vor neun wartet die ganze Bestellung");  // ↳ Weder Verladung noch Einlagerung vorwegnehmen.
        Drain();yield return 0;yield return 0;  // ↳ Die bezahlte Teilladung bis zum Haus begleiten.
        Must(V.PendingPurchase is {Delivered:2,Carrier:-1,Slot:null}&&V.InStore("pea")==stock+2&&Ui.HasAction("Ab Rampe"),"Zwei am Hof und zwei an der Ausgabe");  // ↳ Der zweite Transport bleibt eine eigene Entscheidung.
        Hit("Einzellieferung");yield return 0;Choose("courier.start",1);yield return 0;  // ↳ Ein bereits begonnenes Fenster darf nicht wieder angeboten werden.
        Must(Ui.Locked("Zustellung buchen"),"Verstrichener Start gesperrt");Hit("Zustellung abbrechen");yield return 0;  // ↳ Ohne weitere Kosten zur Eigenabholung.
        Hit("Ab Rampe");Drain();yield return 0;  // ↳ Erst die eigene Rückkehr vervollständigt die Bestellung.
        Must(V.PendingPurchase==null&&V.InStore("pea")==stock+4&&V.F.Money==cash-Valley.CourierFee,"Vier Portionen nach genau einer bezahlten Fahrt");  // ↳ Durch das Aufteilen entsteht keine Doppelbuchung.
        Desk.Text=previous;LoadWorld(Valley.Create(263));yield return 0;  // ↳ Den nächsten Einkauf unabhängig beginnen.
        GD.Print("OK LIEFERFENSTER 3D · 120 %, Vorschau und Abbruch, zwei ab neun, Laden, Start gesperrt, Rest selbst abgeholt, einmal 3,50 €");  // ↳ Belegt die Freigabe und beide Wareneingänge.
    }  // ↳ Ende des Vergleichs an der Ausgabe.
    IEnumerable<int> ShopChecks(){  // ↳ Definiert ShopChecks mit Rückgabetyp IEnumerable<int>
        foreach(int frame in CourierChecks())yield return frame;  // ↳ Prüft die Zustellung und Selbstabholung im Fachmarkt.
        foreach(int frame in RackDifferenceChecks())yield return frame;  // ↳ Prüft den Preis vor der Entnahme im gezielten Einkaufslauf und im vollständigen Spieltest.
        foreach(int frame in SeedBasketBackChecks())yield return frame;  // ↳ Prüft den Rückweg vor den bestehenden Warenkorb- und Abholungsproben.
        foreach(int frame in StoreTabChecks())yield return frame;  // ↳ Prüft die Navigation vor den fachlichen Einkaufswegen.
        foreach(var frame in FlowerChecks())yield return frame;
        foreach(var frame in RemainderChecks())yield return frame;  // ↳ Prüft die alternative Abnahme über die Dorfrunde.
        foreach(var frame in SmallerMarketChecks())yield return frame;  // ↳ Prüft den Weg zur Teilmenge vor dem Fachmarkteinkauf.
        foreach(var frame in ShelfOrderChecks())yield return frame;  // ↳ Prüft den Bezugsvergleich mit echter Vorbestellung.
        foreach(var frame in SeedPartChecks())yield return frame;  // ↳ Prüft den Rückweg bei gemischten Packungen.
        foreach(var frame in SeedNeighbourChecks())yield return frame;  // ↳ Prüft Anbauentscheidungen vor dem nächsten Saatplan.
        foreach(var frame in SeedRequestChecks())yield return frame;  // ↳ Die Kaufanfrage im selben Fachmarktlauf wie die Abholplanung prüfen.
        foreach(var frame in SeedEveningChecks())yield return frame;  // ↳ Prüft zusätzlich zwei feste Abholungen im geladenen Saatplan.
        foreach(var frame in SeedReturnChecks())yield return frame;  // ↳ Prüft zunächst die unterbrochene Aussaat.
        phase="Fachmarkt";  // ↳ Setzt phase auf "Fachmarkt"
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        Inspect(V.Market.Id,true);yield return 0;  // ↳ Ruft Inspect auf
        Hit("Fachmarkt");yield return 0;  // ↳ Löst „Fachmarkt“ im Test aus
        var search=Ui.Widget<LineEdit>("retail.search");  // ↳ Initialisiert search mit Ui.Widget<LineEdit>("retail.search")
        search.Text="Erbse";search.EmitSignal(LineEdit.SignalName.TextChanged,"Erbse");yield return 0;  // ↳ Setzt search.Text auf "Erbse"
        Hit("Artikel pea");yield return 0;Hit("Artikel merken");yield return 0;Hit("Auf die Liste");yield return 0;  // ↳ Löst „Artikel pea“ im Test aus
        Hit("Liste speichern");yield return 0;  // ↳ Löst „Liste speichern“ im Test aus
        Must(V.InStore("pea")==0&&V.F.Money==32&&V.S.Retail!.Stars.Contains("pea"),"Nur Liste");  // ↳ Prüft „Nur Liste“
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Ruft LoadWorld auf
        Hit("Handel");yield return 0;Hit("Fachmarkt");yield return 0;  // ↳ Löst „Handel“ im Test aus
        Hit("Marktkorb");yield return 0;  // ↳ Zeigt die gespeicherte Liste nach dem Laden.
        Hit("Position pea");yield return 0;Hit("Fachmarkt bezahlen");yield return 0;  // ↳ Löst „Position pea“ im Test aus
        decimal balance=V.F.Money;  // ↳ Initialisiert balance mit V.F.Money
        World.Display(V,0,true);  // ↳ Ruft World.Display auf
        Must(V.FreeSeed("pea")==0&&World.ParcelAt(V.Market.Id)&&!Ui.HasAction("Fachmarkt bezahlen"),"Übergabeort");  // ↳ Prüft „Übergabeort“
        Hit("Abholung starten");yield return 0;  // ↳ Löst „Abholung starten“ im Test aus
        for(int i=0;i<2000&&V.PendingPurchase is {OnBoard:0};i++)V.Advance(.05);  // ↳ Wiederholt den Schritt, solange i<2000&&V.PendingPurchase is {OnBoard:0}
        V.Advance(.75);World.Display(V,0,true);  // ↳ Rückt die Simulation um .75 vor
        Must(V.PendingPurchase is {OnBoard:1}&&!World.ParcelAt(V.Market.Id)&&V.FreeSeed("pea")==0,"Einkauf in Bewegung");  // ↳ Prüft „Einkauf in Bewegung“
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Ruft LoadWorld auf
        Drain();yield return 0;  // ↳ Ruft Drain auf
        Must(V.FreeSeed("pea")==1&&V.F.Money==balance&&V.PendingPurchase==null&&V.Player.At==V.Home.Door,"Entladen nach Laden");  // ↳ Prüft „Entladen nach Laden“
        GD.Print("OK FACHMARKT 3D · Dorfplatz → Suche → Merken → gespeicherte Liste → Kasse → Paket am Schalter → Heimweg → Neuladen → Hauslager");  // ↳ Gibt "OK FACHMARKT 3D · Dorfplatz →… aus
        foreach(var frame in BasketPriceChecks())yield return frame;  // ↳ Kontrolliert die Preise vor dem Direktkauf.
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        Hit("Bauen");yield return 0;Hit("Hofleuchte");yield return 0;Hit("Bausatz planen");yield return 0;  // ↳ Löst „Bauen“ im Test aus
        foreach(var frame in SettleAndCarry())yield return frame;  // ↳ Verarbeitet jedes frame aus SettleAndCarry()
        Must(V.F.Money==20.80m&&V.InStore("lamp")==1,"Bausatzpreis");  // ↳ Prüft „Bausatzpreis“
        Must(V.Build("lamp",new(0,0)).Ok&&V.F.Money==20.80m,"Leuchtenmontage");  // ↳ Prüft „Leuchtenmontage“
        var lamp=V.At(new(0,0))!;  // ↳ Initialisiert lamp mit V.At(new(0,0))!
        V.F.Minutes=1320;World.Display(V,0,true);  // ↳ Setzt V.F.Minutes auf 1320
        Must(World.Bulb(lamp.Id),"Hoflicht fehlt");  // ↳ Prüft „Hoflicht fehlt“
        Inspect(lamp.Id,false);yield return 0;Hit("Leuchtenschalter");  // ↳ Ruft Inspect auf
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Drain();World.Display(V,0,true);  // ↳ Ruft LoadWorld auf
        Must(!World.Bulb(lamp.Id)&&V.S.Lights,"Einzelschalter");  // ↳ Prüft „Einzelschalter“
        V.F.Money=200;Must(V.Build("pump",new(0,3)).Ok,"Station");  // ↳ Setzt V.F.Money auf 200
        int pump=V.Pump!.Id;  // ↳ Initialisiert pump mit V.Pump!.Id
        Inspect(pump,true);yield return 0;Hit("Regenzulauf");Drain();  // ↳ Ruft Inspect auf
        V.F.Forecast="rain";Must(V.Finish().Ok,"Tageswechsel");  // ↳ Setzt V.F.Forecast auf "rain"
        World.Display(V,0,true);  // ↳ Ruft World.Display auf
        Must(!V.Connected(pump)&&V.S.Water.Reserve==0&&World.TapAngle(pump)>1.5f,"Sperrventil und Hebelstellung");  // ↳ Prüft „Sperrventil und Hebelstellung“
        Must(V.SetFixture(pump,true).Ok,"Zulauf öffnen");Drain();  // ↳ Prüft „Zulauf öffnen“
        V.F.Forecast="rain";Must(V.Finish().Ok,"Regen");  // ↳ Setzt V.F.Forecast auf "rain"
        World.Display(V,0,true);  // ↳ Ruft World.Display auf
        Must(V.S.Water.Reserve==24&&World.TapAngle(pump)==0,"Fangmenge und Stellung");  // ↳ Prüft „Fangmenge und Stellung“
        GD.Print("OK OBJEKTE · Lampenbausatz 11,20 € · nach Laden einzeln ausgeschaltet · Ventil geschlossen 0 l, offen 24 l bei Regen");  // ↳ Gibt "OK OBJEKTE · Lampenbausatz 11… aus
    }  // ↳ Ende von ShopChecks
    IEnumerable<int> BasketPriceChecks(){  // ↳ Erwartet nachvollziehbare Preisanteile einer echten Bestellung.
        var v=Valley.Create(263);v.F.Money=200;  // ↳ Genug Guthaben auch für den Wechsel der Rabattstufe.
        Must(v.SaveBasket([new("carrot",5),new("lamp",1)]).Ok,"Fünf Portionen für die Preisprüfung");  // ↳ Nur die erste der beiden Positionen erreicht die Mengenstaffel.
        LoadWorld(v);yield return 0;Hit("Handel");yield return 0;Hit("Fachmarkt");yield return 0;yield return 0;  // ↳ Öffnet die gespeicherte Liste über den Handel.
        Hit("Marktkorb");yield return 0;yield return 0;  // ↳ Prüft den jeweiligen Warenkorb im eigenen Reiter.
        Must(Ui.HasAction("Position carrot")&&Ui.HasAction("Fachmarkt bezahlen"),"Bestellbare Menge liegt im Warenkorb");  // ↳ Trennt den fehlenden Preisweg von einer Kaufsperre.
        Must(Ui.HasAction("Warenkorbpreise"),"Staffel und Angebotsabzug vor dem Kauf erklären");  // ↳ Die Gesamtsumme allein begründet noch keinen Abzug.
        var before=ValleyStore.Encode(V);  // ↳ Vor dem Kauf dürfen weder Ware noch Geld abgehen.
        int controls=Ui.AuditPremium();  // ↳ Der Preisverweis muss neben der Seitenauswahl erreichbar sein.
        Hit("Warenkorbpreise");yield return 0;yield return 0;  // ↳ Öffnet die erste Position.
        Must(Ui.BasketPriceView==(5,33.25m,44.45m)&&!Ui.HasAction("Fachmarkt bezahlen"),"Fünferstaffel und Bausatz ohne Kauf");  // ↳ Beide Preise zusammen ergeben den angezeigten Warenkorb.
        controls+=Ui.AuditStorePane("");Hit("Preisposition lamp");yield return 0;  // ↳ Die Auswahl wechselt ohne Änderung der Liste.
        Must(Ui.BasketPriceView==(1,11.20m,44.45m),"Leuchte ohne Saatrabatt");  // ↳ Keine Übertragung der Preisstaffel auf einen anderen Artikel.
        Hit("Zurück zum Warenkorb");yield return 0;yield return 0;  // ↳ Die ursprüngliche Produktauswahl bleibt erhalten.
        Ui.Widget<HSlider>("retail.count").Value=10;yield return 0;yield return 0;  // ↳ Ändert zunächst nur die noch unbestätigte Menge.
        Hit("Warenkorbpreise");yield return 0;yield return 0;  // ↳ Erklärt nur die im Warenkorb übernommene Menge.
        Must(Ui.BasketPriceView==(5,33.25m,44.45m),"Mengenentwurf ist keine Listenänderung");  // ↳ Der Regler allein darf die Rechnung nicht verändern.
        Hit("Zurück zum Warenkorb");yield return 0;yield return 0;Hit("Auf die Liste");yield return 0;yield return 0;  // ↳ Übernimmt zehn Portionen ausdrücklich.
        Hit("Warenkorbpreise");yield return 0;yield return 0;  // ↳ Prüft die geänderte Liste vor Bestätigung erneut.
        Must(Ui.BasketPriceView==(10,63m,74.20m)&&before.SequenceEqual(ValleyStore.Encode(V)),"Zehnerstaffel ohne Buchung");  // ↳ Der frühere Rabatt darf nicht zusätzlich abgezogen werden.
        V.F.Money=1;yield return 0;yield return 0;  // ↳ Entzieht vor Bestätigung die Deckung.
        Must(Ui.BasketPriceView==default&&!Ui.HasAction("Warenkorbpreise")&&!Ui.HasAction("Fachmarkt bezahlen"),"Kein gültiges Angebot nach Kassenänderung");  // ↳ Eine gesperrte Liste erhält keine veralteten Preise.
        V.F.Money=200;yield return 0;yield return 0;  // ↳ Stellt die Deckung für die aktuelle Bestellung wieder her.
        Hit("Fachmarkt bezahlen");yield return 0;  // ↳ Bezahlt nur über die ursprüngliche Bestellaktion.
        Must(V.F.Money==125.80m&&V.PendingPurchase?.Lines.Sum(l=>l.Price)==74.20m&&!Ui.HasAction("Warenkorbpreise"),"Genau die bestätigte Liste bezahlt");  // ↳ Der bezahlte Beleg wird nicht mit heutigen Preisen neu erklärt.
        LoadWorld(Valley.Create(263));yield return 0;Hit("Handel");yield return 0;Hit("Fachmarkt");yield return 0;  // ↳ Prüft den leeren Start ohne Übernahme alter Einzelpreise.
        Hit("Marktkorb");yield return 0;yield return 0;  // ↳ Prüft den jeweiligen Warenkorb im eigenen Reiter.
        Must(!Ui.HasAction("Warenkorbpreise")&&!Ui.HasAction("Fachmarkt bezahlen"),"Leerer Warenkorb ohne Bestellpreis");  // ↳ Kein Zugriff auf die vorige Liste.
        v=Valley.Create(263);v.F.Money=500;  // ↳ Öffnet eine mehrseitige Einkaufsliste am Vortag des ersten Saatangebots.
        var deal=Enumerable.Range(1,40).Select(v.OfferOfWindow).First(o=>o is {Supplier.Key:"saat"})!;  // ↳ Nutzt den bestehenden Kalender ohne eine Aktion zu erfinden.
        while(v.F.Day<deal.From-1)Must(v.Finish().Ok,"Tag vor dem Saatangebot");  // ↳ Erreicht den letzten Tag zum regulären Listenpreis.
        Must(v.SaveBasket([new("radish",1),new("lettuce",1),new("tomato",1),new("berry",1),new("pumpkin",1),new("lavender",1),new("carrot",5)]).Ok,"Sieben Preispositionen");  // ↳ Die letzte Position kombiniert beide Rabattarten.
        LoadWorld(v);yield return 0;Hit("Handel");yield return 0;Hit("Fachmarkt");yield return 0;  // ↳ Wählt die identische Liste vor und nach dem Angebot.
        Hit("Marktkorb");yield return 0;yield return 0;  // ↳ Prüft den jeweiligen Warenkorb im eigenen Reiter.
        Hit("Warenkorbpreise");yield return 0;yield return 0;controls+=Ui.AuditPremium();  // ↳ Prüft die zusätzlichen Flächen zum Blättern.
        Hit("Positionen weiter");yield return 0;Must(Ui.BasketPriceView.Price==33.25m,"Fünferstaffel vor Angebotsbeginn");  // ↳ Die zweite Seite enthält die fünf Saatportionen.
        Must(V.Finish().Ok,"Wechsel zum Angebotstag");ObserveHof();yield return 0;yield return 0;  // ↳ Eine offene Erklärung muss nach Mitternacht verfallen.
        Must(Ui.BasketPriceView==default&&Ui.HasAction("Warenkorbpreise"),"Preiswechsel schließt alte Erklärung");  // ↳ Die neue Rechnung ist erst nach erneuter Auswahl sichtbar.
        Hit("Warenkorbpreise");yield return 0;Hit("Positionen weiter");yield return 0;  // ↳ Öffnet dieselbe Position unter den neuen Bedingungen.
        Must(Ui.BasketPriceView.Price==Bloom.Euro.Round(33.25m*(100-deal.Percent)/100)&&Ui.BasketPriceView.Price<33.25m,"Tagesangebot nach der Staffel");  // ↳ Der Rabatt mindert die bereits gestaffelte Position.
        GD.Print("OK WARENKORBPREIS 3D · 5 auf 10 Portionen, 44,45 € auf 74,20 €, Kassenänderung, leere Liste, Angebot auf Seite 2, ",controls," Bedienflächen ohne Überlagerung");  // ↳ Meldet die gültigen Bedienwege der Vorschau.
    }  // ↳ Ende der Probe zur Preisstaffel.
}  // ↳ Ende von Main
