using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    // Betriebsübersicht im Hofbuch (BP-106.02). Geprüft werden der Weg aus dem Hofbuch, eine Zeile mit
    // Zeigen je Bereich, die Regeln für Bedienelemente, dass Lesen den Hof nicht verändert, und dass jedes
    // Zeigen an seinem Ziel ankommt. Die Werte selbst prüft die Kernprobe OK BETRIEBSÜBERSICHT.
    IEnumerable<int> SupplyFocusChecks(){  // ↳ Aus dem Hofbuch zur tatsächlich verschobenen Nachbestellung und zurück.
        phase="Nachschub aus der Betriebsübersicht";int previous=Desk.Text;Desk.Text=120;  // ↳ Auch bei großer Schrift die zwei Wege nebeneinander prüfen.
        var farm=Valley.Create(263);farm.F.Options.Length=7;farm.F.Money=2000;var pause=farm.ShortageOfSeason(1)!;  // ↳ Der Baustoffhandel liefert in diesem Sommer verspätet.
        while(farm.F.Day<pause.From-2)Must(farm.Finish().Ok,"Morgen vor der Lieferpause");  // ↳ Die Fälligkeit des Bausatzes fällt in die Pause.
        string tree=Valley.Library.Varieties.Keys.First();  // ↳ Ein Baum einer anderen Bezugsquelle kommt vorher.
        Must(farm.Checkout(farm.QuoteBasket([new("lamp",1),new(tree,1)])).Ok&&farm.CollectGoods().Ok,"Nachschub für Baum und Bausatz");  // ↳ Keine erfundenen Lieferdaten.
        for(int i=0;i<5000&&farm.Busy;i++)farm.Advance(.1);  // ↳ Die beiden Einkäufe bis zum Hof bringen.
        Must(!farm.Busy&&farm.Finish().Ok,"Nacht mit beiden Nachbestellungen");  // ↳ Erst jetzt ist der Nachschub unterwegs.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(farm)));yield return 0;var raw=ValleyStore.Encode(V);  // ↳ Aus dem geladenen Zustand neu auswählen.
        Ui.OpenOverview();yield return 0;Hit("Übersicht Lieferungen");yield return 0;yield return 0;  // ↳ Der Markt öffnet mit dem passenden Artikel.
        Must(Ui.SupplyBoardOpen&&Ui.HighlightedOrder is {} picked&&picked.Load is {Key:"lamp",Units:1}&&picked.Load.Due==pause.From&&picked.Day==pause.Until+1,"Markierte Bestellung statt des früheren Baums");  // ↳ Artikel allein reicht als Nachweis nicht.
        Ui.AuditPremium();Hit("Regal & Nachschub");yield return 0;  // ↳ Dieselbe Ware am Regal prüfen.
        Must(Ui.ShownShelf is {Key:"lamp",Delivery.OnOrder:1}&&Ui.HasAction("Zur Betriebsübersicht"),"Regalauskunft der verschobenen Ware");  // ↳ Der Nachschub darf keine eigene Korbposition erzeugen.
        Hit("Zur Betriebsübersicht");yield return 0;yield return 0;  // ↳ Der Rückweg führt zur ursprünglichen Seite des Hofbuchs.
        Must(Panel=="ledger"&&Ui.ReviewTab==Hud.OverviewTab&&raw.SequenceEqual(ValleyStore.Encode(V)),"Lieferprüfung ohne Kauf, Zeitfortschritt oder Reservierung");  // ↳ Auch bei einer vorhandenen Lieferpause unverändert.
        Open("");yield return 0;Must(V.SignDeal(V.DealQuote("tomato"),true).Ok,"Gleichzeitig gefährdete Hofabholung");  // ↳ Ein Kundenvertrag hat einen anderen Zielort als der Nachschub.
        Ui.OpenOverview();yield return 0;yield return 0;Ui.AuditPremium();Hit("Übersicht Nachschub");yield return 0;  // ↳ Die zweite Auswahl im Lieferfeld.
        Must(Ui.HighlightedOrder?.Load.Key=="lamp","Auch neben dem Vertrag zur Marktbestellung");  // ↳ Keine versteckte Ablösung des früheren Weges.
        Hit("Zur Betriebsübersicht");yield return 0;Hit("Übersicht Lieferungen");yield return 0;yield return 0;  // ↳ Das primäre Ziel bleibt der gefährdete Vertrag.
        Must(Panel=="village"&&Ui.DealView,"Vorrang der Vertragslücke");Open("");yield return 0;  // ↳ Andere Besuche übernehmen den Lieferfokus nicht.
        LoadWorld(Valley.Create(263));yield return 0;Ui.OpenOverview();yield return 0;Hit("Übersicht Lieferungen");yield return 0;  // ↳ Neuer Hof und leere Lieferliste.
        Must(Ui.SupplyBoardOpen&&Ui.HighlightedOrder==null&&Ui.HasAction("Zur Betriebsübersicht"),"Leerer Lieferplan ohne vorige Markierung");  // ↳ Ohne Sendung kein vorgetäuschter Wareneingang.
        Open("");Desk.Text=previous;yield return 0;  // ↳ Ausgangsschrift für die folgenden Proben.
        GD.Print("OK LIEFERFOKUS 3D · Lieferzeile, verschobener Bausatz, Regal, Rückweg, gleichzeitige Vertragslücke und leerer Hof");  // ↳ Eigenständiger Nachweis des vollständigen Bedienwegs.
    }  // ↳ Ende der Lieferplanprobe.
    IEnumerable<int> OverviewChecks(){  // ↳ Definiert OverviewChecks mit Rückgabetyp IEnumerable<int>
        phase="Betriebsübersicht";  // ↳ Setzt phase auf "Betriebsübersicht"
        LoadWorld(Valley.Create(263));V.F.Money=400;Open("");yield return 0;  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        var quiet=ValleyStore.Encode(V);  // ↳ Initialisiert quiet mit ValleyStore.Encode(V)
        // Über die Übersicht zurück aufs Tagesbuch, gleich welche Seite eine frühere Probe offen ließ.
        Ui.OpenOverview();yield return 0;yield return 0;  // ↳ Ruft Ui.OpenOverview auf
        Hit("Übersicht Tagesbuch");yield return 0;yield return 0;  // ↳ Löst „Übersicht Tagesbuch“ im Test aus
        Must(Panel=="ledger"&&Ui.ReviewTab==0,"Zurück zum Tagesbuch");  // ↳ Prüft „Zurück zum Tagesbuch“
        // F1 und Kurzhilfe erklären das Tagesbuch mit der Liste der Seiten, bis zum 23.12. kam dort der Zeitvergleich (BP-136.01).
        Must(Ui.ContextKey=="hofbuch"&&Ui.ContextTip==Explanation.All["hofbuch"].Here.Split(". ")[0],"Kurzhilfe im Tagesbuch · "+Ui.ContextTip);  // ↳ Die Kurzhilfe nennt den ersten Schritt im Tagesbuch statt des Wegs ins Hofbuch.
        KeyPress(Key.F1);yield return 0;  // ↳ Öffnet die Hilfe zum offenen Tagesbuch.
        Must(Ui.Explaining&&Ui.GuideTopic=="hofbuch","F1 im Tagesbuch · "+Ui.GuideTopic);  // ↳ F1 erklärt das Tagesbuch statt des Zeitvergleichs.
        KeyPress(Key.Escape);yield return 0;  // ↳ Esc schließt nur die Hilfe.
        Must(Panel=="ledger"&&!Ui.Explaining&&Ui.ReviewTab==0&&Ui.RoleOf("Zeitvergleich")==FaceRole.Navigation,"Esc lässt das Tagesbuch offen");  // ↳ Die Seitenleiste bleibt sichtbar.
        Hit("Zeitvergleich");yield return 0;yield return 0;  // ↳ Wechselt auf den Zeitvergleich.
        Must(Ui.ReviewTab==1&&Ui.ContextKey=="history","Zeitvergleich behält sein Thema · "+Ui.ContextKey);  // ↳ Nur das Tagesbuch bekam ein neues Thema.
        Hit("Tagesbuch");yield return 0;yield return 0;  // ↳ Der Verweis im Fensterkopf führt zurück.
        Must(Panel=="ledger"&&Ui.ReviewTab==0&&Ui.ContextKey=="hofbuch","Zurück ins Tagesbuch mit seinem Thema");  // ↳ Danach misst die Probe die Seite wie bisher.
        // Die Hofbuchseite mit der neuen Schaltfläche in der unteren Reihe hält dieselben Regeln ein.
        int regions=Ui.AuditPremium();  // ↳ Initialisiert regions mit Ui.AuditPremium()
        Hit("Betriebsübersicht");yield return 0;yield return 0;  // ↳ Löst „Betriebsübersicht“ im Test aus
        var lines=V.Overview();  // ↳ Initialisiert lines mit V.Overview()
        Hit("Übersicht Absatz");yield return 0;  // ↳ Ohne Ernten und Saatplan gibt es keinen scheinbaren Verkauf.
        Must(Ui.DisplayedOutletReview==null&&!Ui.HasAction("Absatz zum Plan"),"Leere Absatzliste ohne Preis");  // ↳ Keine erfundenen Erntemengen.
        Must(Ui.ContextKey=="uebersicht"&&Ui.ContextTip=="Säe ein Beet aus oder merke eine freie Fläche im Saatplan","Kurzhilfe im leeren Absatz · "+Ui.ContextTip);  // ↳ Ohne Ernte der Weg zur ersten statt der Zeilen der Übersicht (BP-136.01).
        Hit("Absatz zur Übersicht");yield return 0;  // ↳ Der leere Hof bleibt erreichbar.
        Must(Panel=="ledger"&&Ui.ReviewTab==Hud.OverviewTab&&lines.Count==9&&lines.All(l=>Ui.HasAction("Übersicht "+l.Title)),"Eine Zeile je Bereich");  // ↳ Prüft „Eine Zeile je Bereich“
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        Must(ValleyStore.Encode(V).SequenceEqual(quiet),"Lesen änderte den Hof");  // ↳ Prüft „Lesen änderte den Hof“
        // F1 und Kurzhilfe erklären die Betriebsübersicht. Bis zum 23.12. kam dort der Zeitvergleich (BP-136.01).
        Ui.OpenOverview();yield return 0;yield return 0;  // ↳ Die Seite mit den neun Zeilen.
        Must(Ui.ContextKey=="uebersicht"&&Ui.ContextTip==Explanation.All["uebersicht"].Here.Split(". ")[0],"Kurzhilfe der Betriebsübersicht · "+Ui.ContextTip);  // ↳ Der Schritt auf der Seite statt des Wegs dorthin.
        KeyPress(Key.F1);yield return 0;  // ↳ Hilfe zur offenen Seite.
        Must(Ui.Explaining&&Ui.GuideTopic=="uebersicht","F1 auf der Betriebsübersicht · "+Ui.GuideTopic);  // ↳ Das Thema der Übersicht.
        KeyPress(Key.Escape);yield return 0;  // ↳ Schließt nur die Hilfe.
        Must(Panel=="ledger"&&!Ui.Explaining&&Ui.ReviewTab==Hud.OverviewTab&&Ui.HasAction("Übersicht Absatz"),"Esc lässt die Betriebsübersicht offen");  // ↳ Zurück auf der Übersicht.
        // Die Hofsuche öffnet die drei Seiten unter ihrem Namen direkt, wie Zeitvergleich und Hofchronik (BP-136.01).
        foreach(var (page,tab,topic) in new[]{("Betriebsübersicht",Hud.OverviewTab,"uebersicht"),("Betriebsregeln",Hud.RulesTab,"regeln"),("Ursachen",Hud.CausesTab,"ursachen")}){  // ↳ Name, Seite und Thema.
            Open("find");yield return 0;  // ↳ Hofsuche öffnen.
            var search=Ui.Widget<LineEdit>("global");  // ↳ Dasselbe Suchfeld wie im Spiel.
            search.GrabFocus();search.Text=page;search.EmitSignal(LineEdit.SignalName.TextChanged,page);yield return 0;  // ↳ Den Namen der Seite eintippen.
            Must(Ui.HasAction("Treffer "+page),"Hofsuche findet "+page);  // ↳ Der Treffer steht auf der ersten Seite.
            Hit("Treffer "+page);yield return 0;yield return 0;  // ↳ Den Treffer wählen.
            Must(Panel=="ledger"&&Ui.ReviewTab==tab&&Ui.ContextKey==topic,"Hofsuche öffnet "+page+" · "+Ui.ContextKey);  // ↳ Seite und Thema stimmen.
            Open("");yield return 0;  // ↳ Zurück in die Hofansicht.
        }  // ↳ Ende der drei Seiten

        int reached=0;  // ↳ Initialisiert reached mit 0
        foreach(var line in lines){  // ↳ Verarbeitet jedes line aus lines
            Open("ledger");yield return 0;  // ↳ Ruft Open mit "ledger" auf
            Ui.OpenOverview();yield return 0;yield return 0;  // ↳ Ruft Ui.OpenOverview auf
            Hit("Übersicht "+line.Title);yield return 0;yield return 0;  // ↳ Ruft Hit auf
            bool ok=line.Target switch{  // ↳ Initialisiert ok mit den passenden Fall für line.Target
                "finance"=>Panel=="ledger"&&Ui.ReviewTab==3,  // ↳ Für "finance" gilt Panel=="ledger"&&Ui.ReviewTab==3
                "staff"=>Panel=="staff",  // ↳ Für "staff" gilt Panel=="staff"
                "tasks"=>Panel=="staff"&&Ui.StaffPage==1,  // ↳ Für "tasks" gilt Panel=="staff"&&Ui.StaffPage==1
                "freight"=>Panel=="shop"&&Ui.SupplyBoardOpen,  // ↳ Für "freight" gilt Panel=="shop"&&Ui.SupplyBoardOpen
                "deal"=>Panel=="village"&&Ui.DealView,  // ↳ Für "deal" gilt Panel=="village"&&Ui.DealView
                "store"=>Panel=="shop",  // ↳ Für "store" gilt Panel=="shop"
                "harvest"=>Tool=="harvest",  // ↳ Für "harvest" gilt Tool=="harvest"
                "plants"=>Tool=="water"&&Panel=="waterplan",  // ↳ Für "plants" gilt Tool=="water"&&Panel=="waterplan"
                "causes"=>Panel=="ledger"&&Ui.ReviewTab==Hud.CausesTab,  // ↳ Für "causes" gilt Panel=="ledger"&&Ui.ReviewTab==Hud…
                var t=>Panel=="ledger"&&Ui.ReviewTab==Hud.ChainTab&&"chain:"+Ui.ChainName==t  // ↳ Für var t gilt Panel=="ledger"&&Ui.ReviewTab==Hud…
            };  // ↳ Ende von Schleife über lines
            Must(ok,$"Ziel {line.Target} für {line.Title}");  // ↳ Prüft ok
            reached++;  // ↳ Erhöht reached um eins
            if(Tool!="look")SwitchTool("look");  // ↳ Ruft SwitchTool mit "look" auf, falls Tool!="look"
            Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        }  // ↳ Ende von Schleife über lines
        // Zwei Beete, eines trocken: Kritische Pflanzen nennt das Beet, und "Zum Beet" führt in der Hofansicht dorthin.
        var beds=new List<int>();  // ↳ Initialisiert beds mit ein neues Objekt vom Typ List<int>
        for(int z=0;z<=12&&beds.Count<2;z+=2)for(int x=-2;x<=12&&beds.Count<2;x+=2){  // ↳ Wiederholt den Schritt, solange z<=12&&beds.Count<2
            var c=new Cell(x,z);  // ↳ Initialisiert c mit ein neues Objekt vom Typ Cell
            if(!V.Order("hoe",c).Ok)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !V.Order("hoe",c).Ok
            for(int i=0;V.Busy&&i<4000;i++)V.Advance(.4);  // ↳ Wiederholt den Schritt, solange V.Busy&&i<4000
            Must(V.Order("sow",c,"radish").Ok,"Aussaat");  // ↳ Prüft „Aussaat“
            for(int i=0;V.Busy&&i<4000;i++)V.Advance(.4);  // ↳ Wiederholt den Schritt, solange V.Busy&&i<4000
            beds.Add(V.At(c)!.Id);  // ↳ Ergänzt V.At(c)!.Id in beds
        }  // ↳ Ende von Zählschleife
        Must(beds.Count==2,"Zwei Beete");  // ↳ Prüft „Zwei Beete“
        foreach(int id in beds)V.F.Find(id)!.Soil.Moisture=5;  // ↳ Verarbeitet jedes id aus beds
        Open("ledger");yield return 0;  // ↳ Ruft Open mit "ledger" auf
        Ui.OpenOverview();yield return 0;yield return 0;  // ↳ Ruft Ui.OpenOverview auf
        int planText=Desk.Text;Desk.Text=120;var untouched=ValleyStore.Encode(V);  // ↳ Große Schrift und Vergleich mit exakt demselben Spielstand.
        Hit("Übersicht Absatz");yield return 0;yield return 0;  // ↳ Öffnet die Auswertung zweier bepflanzter Beete.
        var offer=Ui.DisplayedOutletReview??throw new InvalidOperationException("Absatz fehlt");  // ↳ Die erste sichtbare Zeile trägt eine echte Kultur.
        Must(Ui.ContextTip=="Wähle links eine Kultur und vergleiche Preis und Kaufanfrage mit der frühesten Reife","Kurzhilfe im Absatz · "+Ui.ContextTip);  // ↳ Mit Ernte der Vergleich auf dieser Seite (BP-136.01).
        var date=V.HarvestCalendar().Single(d=>d.Day==offer.Day);  // ↳ Vergleiche mit dem tatsächlichen Ernteplan.
        Must(offer is {Plan:null,Crop:"radish"}&&offer.Market.Unit==V.Game.Price(offer.Crop,offer.Grade)&&  // ↳ Heutiges erstes Stück statt Preisversprechen.
            offer.Units==date.Beds.Where(t=>t.ForStorage&&t.Crop.Grade==offer.Grade).Sum(t=>t.Crop.Units),"Preis und Menge derselben Güte");  // ↳ Beide Radieschenbeete sind Teil des Plans.
        regions+=Ui.AuditPremium();Hit("Absatz zum Plan");yield return 0;yield return 0;  // ↳ Öffnet genau den zugehörigen Termin.
        Must(Ui.ReviewTab==Hud.HarvestCalendarTab&&Ui.HasAction("Erntebeet "+offer.Bed),"Zum passenden Erntetag");  // ↳ Der ausgewählte Ort muss auf der sichtbaren Seite stehen.
        Hit("Ernteplan Übersicht");yield return 0;  // ↳ Verwendet die bestehende Rückkehrkennung.
        Must(Ui.DisplayedOutletReview==offer&&untouched.SequenceEqual(ValleyStore.Encode(V)),"Absatz bleibt ohne Buchung");  // ↳ Prüfung und Rückweg lösen keine Ware aus.
        Hit("Absatz zur Übersicht");Desk.Text=planText;yield return 0;  // ↳ Stellt die Schrift des übrigen Tests wieder her.
        GD.Print("OK ABSATZBLICK · zwei Beete, Tagespreis je Güte und Sprung zum Erntetag bei 120 %, zurück ohne Buchung");  // ↳ Trennt den Vergleich von den Verkaufswegen des Saatentwurfs.
        var placed=V.Overview().Where(l=>l.Site>0).ToList();  // ↳ Initialisiert placed mit eine Liste aus V.Overview().Where(l=>l.Site>0)
        Must(placed.Any(l=>l.Key=="plants"&&beds.Contains(l.Site))&&placed.All(l=>Ui.HasAction("Übersicht Ort "+l.Title)),"Kritisches Beet mit Ort");  // ↳ Prüft „Kritisches Beet mit Ort“
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
        int jumps=0;  // ↳ Initialisiert jumps mit 0
        foreach(var line in placed){  // ↳ Verarbeitet jedes line aus placed
            Open("ledger");yield return 0;  // ↳ Ruft Open mit "ledger" auf
            Ui.OpenOverview();yield return 0;yield return 0;  // ↳ Ruft Ui.OpenOverview auf
            Hit("Übersicht Ort "+line.Title);yield return 0;yield return 0;  // ↳ Ruft Hit auf
            Must(Panel=="info"&&Selected==line.Site,$"Ort {line.Site} für {line.Title}");  // ↳ Prüft Panel=="info"&&Selected==line…
            jumps++;  // ↳ Erhöht jumps um eins
            Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        }  // ↳ Ende von Schleife über placed
        // Tomke fehlt heute: Personal nennt sie, und "Zur Person" öffnet sie im Fenster Personal.
        Must(V.Engage("tomke",Contract.Vollzeit).Ok,"Tomke eingestellt");  // ↳ Prüft „Tomke eingestellt“
        V.S.Staff!.Crew.First(w=>w.Key=="tomke").Sick=V.F.Day;  // ↳ Setzt V.S.Staff!.Crew.First(w=>w.Key… auf V.F.Day
        Open("ledger");yield return 0;  // ↳ Ruft Open mit "ledger" auf
        Ui.OpenOverview();yield return 0;yield return 0;  // ↳ Ruft Ui.OpenOverview auf
        Must(V.Overview().Single(l=>l.Key=="staff").Person=="tomke"&&Ui.HasAction("Übersicht Person Personal"),"Fehlende Person mit Verweis");  // ↳ Prüft „Fehlende Person mit Verweis“
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
        Hit("Übersicht Person Personal");yield return 0;yield return 0;  // ↳ Löst „Übersicht Person Personal“ im Test aus
        Must(Panel=="staff"&&Ui.StaffView.Person=="tomke","Zur Person");  // ↳ Prüft „Zur Person“
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        // Liefervertrag über Tomaten ohne Ware im Haus: Lieferungen ist wichtig, und Zeigen öffnet den Vertrag im Dorfhandel.
        Must(V.SignDeal(V.DealQuote("tomato")).Ok,"Liefervertrag geschlossen");  // ↳ Prüft „Liefervertrag geschlossen“
        Open("ledger");yield return 0;  // ↳ Ruft Open mit "ledger" auf
        Ui.OpenOverview();yield return 0;yield return 0;  // ↳ Ruft Ui.OpenOverview auf
        var freight=V.Overview().Single(l=>l.Key=="freight");  // ↳ Initialisiert freight mit den eindeutigen Treffer aus V.Overview()
        var d=V.Deal!;  // ↳ Verwendet die echte Liefermenge des abgeschlossenen Tomatenvertrags.
        Must(freight.Level==2&&freight.Target=="deal"&&freight.Value.Contains($"Woche 1, Tag {d.Next}")&&  // ↳ Zeigt die unmittelbar fehlende Lieferung als wichtig.
            freight.Cause.Contains($"{d.Units} von {d.Units} fehlen")&&Ui.HasAction("Übersicht Lieferungen"),"Gefährdete Vertragslieferung · "+freight.Cause);  // ↳ Prüft die konkrete Fehlmenge und den zugehörigen Sprung.
        regions+=Ui.AuditPremium();  // ↳ Prüft die Bedienflächen der Übersicht mit Vertragswarnung.
        Hit("Übersicht Lieferungen");yield return 0;yield return 0;  // ↳ Öffnet die laufende Wochenliste über die Lieferzeile.
        Must(Panel=="village"&&Ui.DealView&&Ui.DealRiskLine.Contains("Erste Lücke in Woche 1"),"Zum ersten gefährdeten Abholabend");  // ↳ Der Dorfhandel muss denselben Termin zeigen.
        Open("");yield return 0;  // ↳ Kehrt vor dem Einlagern zum Hof zurück.
        for(int i=0;i<d.Units;i++){  // ↳ Hält genau die erste Lieferung bereit.
            V.F.Bag[d.K][d.Grade]++;  // ↳ Ergänzt die Bestandsmenge für die richtige Güte.
            V.S.Lots.Add(new(V.F.Next++,d.K,d.Grade,1,V.F.Day,V.F.Day+Valley.ShelfLife(d.K)-1));  // ↳ Verwendet die reguläre Haltbarkeit jeder Tomate.
        }  // ↳ Ende der ersten Wochenmenge.
        Ui.OpenOverview();yield return 0;yield return 0;  // ↳ Öffnet die aktualisierte Betriebsübersicht.
        freight=V.Overview().Single(l=>l.Key=="freight");  // ↳ Liest die gefährdete Folgewoche in derselben Zeile.
        Must(freight.Level==1&&freight.Target=="deal"&&freight.Value.Contains($"Woche 2, Tag {d.Next+Valley.DealEvery}")&&  // ↳ Trotz voller erster Lieferung bleibt die spätere Lücke sichtbar.
            freight.Cause.Contains($"{d.Units} von {2*d.Units} fehlen"),"Fehlmenge in Woche zwei · "+freight.Cause);  // ↳ Der Hausbestand darf nur einer Lieferung zugerechnet werden.
        Hit("Übersicht Lieferungen");yield return 0;yield return 0;  // ↳ Verfolgt die spätere Warnung bis zur offenen Woche.
        Must(Panel=="village"&&Ui.DealView&&Ui.DealRiskLine.Contains("Erste Lücke in Woche 2")&&  // ↳ Vergleicht das Sprungziel mit der Warnung im Hofbuch.
            Ui.DealRows[1].Balance==-d.Units&&Ui.DealRows[1].Day==d.Next+Valley.DealEvery,"Gleicher Fehlbestand am zweiten Abholabend");  // ↳ Prüft Tag und Saldo in der gezeichneten Tabelle.
        Hit("Kaufanfragen");yield return 0;yield return 0;  // ↳ Löst „Kaufanfragen“ im Test aus
        Must(!Ui.DealView,"Zurück zu den Anfragen");  // ↳ Prüft „Zurück zu den Anfragen“
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        GD.Print($"OK BETRIEBSÜBERSICHT IM HOFBUCH · F1 und Kurzhilfe erklären Tagesbuch, Übersicht und Absatz, der Zeitvergleich behält sein Thema · Hofsuche öffnet Übersicht, Regeln und Ursachen · {lines.Count} Zeilen · {reached} Ziele erreicht · {jumps} Sprünge zum Beet · Sprung zur fehlenden Person · Lieferungen zum Lieferplan im Fachmarkt · Sprung zum gefährdeten Liefervertrag · gleiche Fehlmenge in Woche 2 im Hofbuch und Dorfhandel · Lesen ohne Wirkung · {regions} Bedienflächen geprüft");  // ↳ Gibt $"OK BETRIEBSÜBERSICHT IM… aus
        foreach(int frame in SupplyFocusChecks())yield return frame;  // ↳ Die zusätzliche Marktprüfung arbeitet auf einem eigenen Hof.
        foreach(int frame in HarvestCalendarChecks())yield return frame;  // ↳ Prüft nach den bisherigen Sprüngen den Mehrtagesplan bis zur ersten Ernte.
    }  // ↳ Ende von OverviewChecks
}  // ↳ Ende von Main
