using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    // Betriebsübersicht im Hofbuch (BP-106.02). Geprüft werden der Weg aus dem Hofbuch, eine Zeile mit
    // Zeigen je Bereich, die Regeln für Bedienelemente, dass Lesen den Hof nicht verändert, und dass jedes
    // Zeigen an seinem Ziel ankommt. Die Werte selbst prüft die Kernprobe OK BETRIEBSÜBERSICHT.
    IEnumerable<int> OverviewChecks(){  // ↳ Definiert OverviewChecks mit Rückgabetyp IEnumerable<int>
        phase="Betriebsübersicht";  // ↳ Setzt phase auf "Betriebsübersicht"
        LoadWorld(Valley.Create(263));V.F.Money=400;Open("");yield return 0;  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        var quiet=ValleyStore.Encode(V);  // ↳ Initialisiert quiet mit ValleyStore.Encode(V)
        // Über die Übersicht zurück aufs Tagesbuch, gleich welche Seite eine frühere Probe offen ließ.
        Ui.OpenOverview();yield return 0;yield return 0;  // ↳ Ruft Ui.OpenOverview auf
        Hit("Übersicht Tagesbuch");yield return 0;yield return 0;  // ↳ Löst „Übersicht Tagesbuch“ im Test aus
        Must(Panel=="ledger"&&Ui.ReviewTab==0,"Zurück zum Tagesbuch");  // ↳ Prüft „Zurück zum Tagesbuch“
        // Die Hofbuchseite mit der neuen Schaltfläche in der unteren Reihe hält dieselben Regeln ein.
        int regions=Ui.AuditPremium();  // ↳ Initialisiert regions mit Ui.AuditPremium()
        Hit("Betriebsübersicht");yield return 0;yield return 0;  // ↳ Löst „Betriebsübersicht“ im Test aus
        var lines=V.Overview();  // ↳ Initialisiert lines mit V.Overview()
        Hit("Übersicht Absatz");yield return 0;  // ↳ Ohne Ernten und Saatplan gibt es keinen scheinbaren Verkauf.
        Must(Ui.DisplayedOutletReview==null&&!Ui.HasAction("Absatz zum Plan"),"Leere Absatzliste ohne Preis");  // ↳ Keine erfundenen Erntemengen.
        Hit("Absatz zur Übersicht");yield return 0;  // ↳ Der leere Hof bleibt erreichbar.
        Must(Panel=="ledger"&&Ui.ReviewTab==Hud.OverviewTab&&lines.Count==9&&lines.All(l=>Ui.HasAction("Übersicht "+l.Title)),"Eine Zeile je Bereich");  // ↳ Prüft „Eine Zeile je Bereich“
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        Must(ValleyStore.Encode(V).SequenceEqual(quiet),"Lesen änderte den Hof");  // ↳ Prüft „Lesen änderte den Hof“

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
        GD.Print($"OK BETRIEBSÜBERSICHT IM HOFBUCH · {lines.Count} Zeilen · {reached} Ziele erreicht · {jumps} Sprünge zum Beet · Sprung zur fehlenden Person · Lieferungen zum Lieferplan im Fachmarkt · Sprung zum gefährdeten Liefervertrag · gleiche Fehlmenge in Woche 2 im Hofbuch und Dorfhandel · Lesen ohne Wirkung · {regions} Bedienflächen geprüft");  // ↳ Gibt $"OK BETRIEBSÜBERSICHT IM… aus
        foreach(int frame in HarvestCalendarChecks())yield return frame;  // ↳ Prüft nach den bisherigen Sprüngen den Mehrtagesplan bis zur ersten Ernte.
    }  // ↳ Ende von OverviewChecks
}  // ↳ Ende von Main
