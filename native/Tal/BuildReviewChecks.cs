using Godot;  // ↳ Bindet Tastatureingaben und die Prüfausgabe ein.
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu.

public partial class Main  // ↳ Erweitert die laufende Spielprobe um den Vergleich der Bauweisen.
{  // ↳ Beginn der Bauprobe.
    IEnumerable<int> ObjectAdviceChecks(){  // ↳ Objektwahl, Warnung und Wechsel in die jeweils ausführbare Ansicht erproben.
        IEnumerable<int> Read(int id){  // ↳ Immer am Inspektor des konkreten Objekts beginnen.
            Inspect(id,false);yield return 0;KeyPress(Key.F1);yield return 0;  // ↳ Die tatsächliche Kontexthilfe öffnen.
            if(Ui.HasAction("Folgen prüfen")){Hit("Folgen prüfen");yield return 0;}  // ↳ Dem aktiven Werkzeug zur Entscheidung folgen.
            Hit("Am Objekt prüfen");yield return 0;Ui.AuditSheet();  // ↳ Alle Schaltflächen auf Überlagerung prüfen.
        }  // ↳ Ende des gemeinsamen Einstiegs.
        LoadWorld(Valley.Create(263));V.F.Money=500;yield return 0;  // ↳ Ein eigenes Gebäude mit genug Kapital für den Vergleich vorbereiten.
        Must(V.Build("shed",new(4,3)).Ok,"Eigener Schuppen");  // ↳ Auf dem Hof einen echten Schuppen bauen.
        int shed=V.At(new(4,3))!.Id;  // ↳ Dieselbe Zuordnung nach dem Wechsel verlangen.
        foreach(int f in Read(shed))yield return f;  // ↳ Zunächst gibt es keine Anlage.
        Must(Ui.HasAction("Kühlzellenpreis prüfen")&&!Ui.HasAction("Zum Solardach")&&!Ui.HasAction("Servicepreis prüfen"),"Ohne Zelle nur Einbau");  // ↳ Kein Solarangebot ohne Kühlzelle.
        Hit("Zum Schuppenausbau");yield return 0;Hit("Zelle einbauen");yield return 0;  // ↳ Erst die tatsächliche Kaufhandlung verbucht den Einbau.
        Must(V.Cold(shed)!=null&&V.SetUpkeepRule(true).Ok,"Kühlung und Verschleiß");  // ↳ Die freiwillige Regel einschalten.
        V.S.Upkeep!.Wear[shed]=Valley.WearFail;var quote=V.ServiceQuote(shed);  // ↳ Den teureren Reparaturfall herstellen.
        decimal money=V.F.Money;  // ↳ Die Vorschau darf den Schuppen noch nicht reparieren.
        foreach(int f in Read(shed))yield return f;  // ↳ Eine ausgefallene Kühlzelle erneut untersuchen.
        Hit("Servicepreis prüfen");yield return 0;Must(Ui.AfterPurchase?.Cash==money-quote.Cost&&V.Broken(shed)&&V.F.Money==money,"Nur Reparaturvorschau");  // ↳ Die aktuelle Zahl der Felder und die Ausfallstufe bestimmen den Preis.
        Hit("Zurück zur Ausgabe");yield return 0;Hit("Zum Schuppenausbau");yield return 0;  // ↳ Der Wegweiser führt zum passenden Reiter.
        Must(Ui.ColdTab==2,"Wartungsreiter");Hit("Wartung");yield return 0;  // ↳ Die Instandsetzung erst auf ausdrücklichen Wunsch auslösen.
        Must(!V.Broken(shed)&&V.F.Money==money-quote.Cost&&V.S.Upkeep.Repairs==1,"Eine Reparatur zum angekündigten Preis");  // ↳ Keine Doppelbuchung durch den Rückweg.
        foreach(int f in Read(shed))yield return f;  // ↳ Die reparierte Kühlzelle meldet frischen Zustand.
        Must(!Ui.HasAction("Servicepreis prüfen")&&!Ui.HasAction("Speicherpreis prüfen"),"Keine Wartung oder Batterie ohne Anlass");  // ↳ Der Speicher braucht zuerst ein Dach.
        Hit("Zum Solardach");yield return 0;Must(Ui.ColdTab==1&&Ui.BatteryView.Site==shed,"Richtiger Schuppen");  // ↳ Den Standort erhalten.
        GD.Print("OK TECHNIKWEG · F1, eigener Kühlraum, Vergleich und Reparatur genau einmal, Solaransicht und Sperre ohne Dach");  // ↳ Den technischen Pfad getrennt belegen.
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Die Bodenprüfung auf einem frischen Hof starten.
        foreach(var (x,crop) in new[]{(0,"radish"),(2,"pea")}){  // ↳ Zwei Kulturen bei gleicher Feuchte prüfen.
            var at=new Cell(x,0);Must(V.Order("hoe",at).Ok,"Beet");Drain();  // ↳ Zwei getrennte Beete anlegen.
            if(V.F.Seeds.GetValueOrDefault(crop)==0)Must(V.Buy(crop).Ok,"Saatvorrat");  // ↳ Freie Saatportion besorgen.
            Must(V.Order("sow",at,crop).Ok,"Pflanzen");Drain();  // ↳ Die Kultur wächst tatsächlich im gewählten Beet.
            var tile=V.F.Find(V.At(at)!.Id)!;tile.Soil.Moisture=15;  // ↳ Gleicher Trockenwert für die erste Gegenprobe.
            V.S.Wet=null;foreach(int f in Read(tile.Id))yield return f;  // ↳ Ohne laufende Regenphase starten.
            Must(Ui.HasAction("Zur Beetarbeit")&&!Ui.HasAction("Zum Drainageangebot"),"Bedarf statt Drainage");  // ↳ Nur den zum Boden passenden Weg zeigen.
            Hit("Zur Beetarbeit");yield return 0;Must(Panel=="info"&&Selected==tile.Id&&Ui.HasAction("Beet gießen")&&!V.Busy,"Noch keine Arbeit");  // ↳ Zum richtigen Teil gelangen, ohne schon zu gießen.
            tile.Soil.Moisture=96;foreach(int f in Read(tile.Id))yield return f;  // ↳ Allein die hohe Feuchte löst keine Staunässe aus.
            Must(!Ui.HasAction("Zur Beetarbeit")&&!Ui.HasAction("Zum Drainageangebot"),"Hoher Messwert allein genügt nicht");  // ↳ Gegen unzutreffende Kaufempfehlung absichern.
            Hit("Zum Beetstandort");yield return 0;Must(Ui.MeasuredSite==tile.Id,"Passender Messpunkt");  // ↳ Die Stelle bleibt ausgewählt.
            V.S.Wet=new(){Soak=WetLedger.Flood,Days=4,Peak=3};  // ↳ Dieselbe Feuchte bei laufender Staunässe prüfen.
            Must(V.Waterlogged(tile),"Nässebedingung erfüllt");foreach(int f in Read(tile.Id))yield return f;  // ↳ Die Simulation bestätigt den Befund.
            Must(!Ui.HasAction("Zur Beetarbeit")&&Ui.HasAction("Zum Drainageangebot"),"Bei Staunässe kein Gießvorschlag");  // ↳ Auf die geeignete Abhilfe verweisen.
            Hit("Zum Drainageangebot");yield return 0;Must(Ui.ChainName=="wet"&&V.DrainagePaid==0&&V.S.Water.Total==0,"Nur Liste geöffnet");  // ↳ Keine Drainage oder Gießmenge unbemerkt verbuchen.
            Open("");yield return 0;  // ↳ Die Entscheidung wieder freigeben.
        }  // ↳ Ende der beiden Kulturen.
        GD.Print("OK BODENWEG · Radieschen und Erbsen, Bedarf bei 15 %, 96 % mit und ohne Staunässe, Standort und Drainage ohne Kauf");  // ↳ Die Messwerte sind kontrollierte Prüffälle.
    }  // ↳ Ende der objektgebundenen Probe.
    IEnumerable<int> ExpenseChecks(){  // ↳ Eine heute bezahlbare Stückliste kann die morgige Schicht gefährden.
        LoadWorld(Valley.Create(884));yield return 0;  // ↳ Unabhängig vom fertiggestellten Hofstand prüfen.
        var whole=V.ReviewBuild(new Site(0,"stand",new(0,3),0,0));  // ↳ Den Preis aus dem aktuellen Angebot übernehmen.
        V.F.Money=whole.Cost+Valley.ShiftCost-.01m;  // ↳ Nach dem Gesamtkauf fehlt morgen genau ein Cent.
        Must(V.PlanMira(1<<Valley.Weekday(V.F.Day+1)).Ok,"Verkaufshilfe für morgen");  // ↳ Eine echte Verpflichtung im Wochenplan eintragen.
        var before=ValleyStore.Encode(V);  // ↳ Die gesamte Welt gegen unerwünschte Buchungen absichern.
        Hit("Bauen");yield return 0;Hit("Hofstand");yield return 0;  // ↳ Beim realen Bauangebot beginnen.
        SpeedMode(2);Hit("Bauvergleich");yield return 0;Hit("Zukauf prüfen");yield return 0;  // ↳ Die ganze Materialliste einschließlich Folgekosten ansehen.
        Ui.AuditSheet();Must(Frozen&&Ui.AfterPurchase?.Short is {Low:-.01m} gap&&gap.Day==V.F.Day+1&&V.Forecast().Short==null,"Erster Engpass durch den Kauf");  // ↳ Der Hof ohne Ausgabe bleibt zahlungsfähig.
        Hit("Kleineren Zukauf prüfen");yield return 0;Hit("Zukauf prüfen");yield return 0;  // ↳ Über den direkten Rückweg einen Bauschritt wählen.
        Must(Ui.AfterPurchase is {Short:null} plan&&plan.Wages==Valley.ShiftCost&&plan.Cash==V.F.Money-Ui.ReviewPage!.Cost,"Kleinere Bestellung mit gedeckter Schicht");  // ↳ Den Lohn einmal ansetzen.
        Hit("Zurück zur Ausgabe");yield return 0;KeyPress(Key.Escape);yield return 0;  // ↳ Ohne Wahl eines Bauplatzes zum Entwurf zurückkehren.
        Must(!Paused&&Speed==2&&Panel=="build"&&Ui.AfterPurchase==null,"Geschwindigkeit nach Vergleich");  // ↳ Die vorübergehende Lesepause ganz auflösen.
        SpeedMode(0);KeyPress(Key.F1);yield return 0;  // ↳ Diesmal beginnt die Hilfe in einer echten Pause.
        if(Ui.HasAction("Folgen prüfen")){Hit("Folgen prüfen");yield return 0;}  // ↳ F1 kann bereits eine fokussierte Aktion erklären.
        Hit("Ausgabe prüfen");yield return 0;Ui.AuditSheet();  // ↳ Den Sofortauftrag getrennt vom Materialbedarf prüfen.
        Must(Ui.AfterPurchase?.Cash==V.AfterExpense(whole.Plan.Turnkey)?.Cash&&V.AfterExpense(V.F.Money+.01m)==null,"Direktpreis und ungedeckte Zahlung");  // ↳ Einen heute unmöglichen Kauf nicht hochrechnen.
        KeyPress(Key.Escape);yield return 0;  // ↳ Den Wegweiser schließen.
        Must(Paused&&Speed==2&&Panel=="build"&&before.SequenceEqual(ValleyStore.Encode(V)),"Pause, Schicht und Kasse unverändert");  // ↳ Weder planen noch buchen.
        SpeedMode(1);Open("");yield return 0;  // ↳ Den nächsten Prüfweg unabhängig starten.
        LoadWorld(Valley.Create(884));yield return 0;  // ↳ Jetzt einen sperrenden Personaltermin ohne Bauauftrag prüfen.
        int tomorrow=V.F.Day+1;  // ↳ Der erste Dienst liegt im Prüfzeitraum.
        Must(V.Engage("tomke",Contract.Aushilfe).Ok&&V.BookShift("tomke",tomorrow,480,120).Ok,"Einzelne Schicht buchen");  // ↳ Der Lohn fällt beim tatsächlichen Arbeitsbeginn an.
        var booked=ValleyStore.Encode(V);  // ↳ Auch eine abgelehnte zweite Buchung darf nichts eintragen.
        Must(!V.BookShift("tomke",tomorrow,600,120).Ok,"Belegte Person kann keine zweite Schicht bekommen");  // ↳ Die tatsächliche Freigabe erneut prüfen.
        Ui.Explain("crew");yield return 0;Hit("Folgen prüfen");yield return 0;Hit("Eigener Betrag");yield return 0;  // ↳ Freie Ausgaben auch beim Personal prüfen.
        TypeAmount("help.expense","24,181");yield return 0;Must(!Ui.HasAction("Eigene Woche prüfen"),"Nur ganze Cent");  // ↳ Ungültige Eingabe sperrt die Rechnung.
        TypeAmount("help.expense","24,19");yield return 0;Ui.AuditSheet();Hit("Eigene Woche prüfen");yield return 0;  // ↳ Die Schicht kostet 7,82 Euro.
        Must(Ui.AfterPurchase is {Wages:7.82m,Short:{Low:-.01m}}&&booked.SequenceEqual(ValleyStore.Encode(V)),"Keine Doppelbelegung, ein Cent fehlt");  // ↳ Nur die gebuchte Schicht zählt.
        Hit("Zurück zur Ausgabe");yield return 0;TypeAmount("help.expense","24.18");yield return 0;Hit("Eigene Woche prüfen");yield return 0;  // ↳ Die Korrektur mit Punkt zum exakten Grenzbetrag prüfen.
        Must(Ui.AfterPurchase is {Short:null,Low:0}&&booked.SequenceEqual(ValleyStore.Encode(V)),"Genau bis zum Schichtlohn gedeckt");  // ↳ Die Vorschau ändert den Dienstplan nicht.
        KeyPress(Key.Escape);yield return 0;  // ↳ Die offene Hilfe aus der Prüfung entfernen.
        GD.Print("OK AUSGABENWAHL · Belegte Schicht, Einzelabrechnung, Centgrenze, ungültige Eingabe und Korrektur ohne Buchung");  // ↳ Die persönliche Eingabe getrennt belegen.
        GD.Print("OK KAUFWOCHE · Gesamtbedarf, ein Cent vor der Schicht, kleinerer Schritt, F1 mit Sofortpreis, Tempo und Pause ohne Buchung");  // ↳ Den erprobten Umfang festhalten.
    }  // ↳ Ende des Kostenvergleichs.
    IEnumerable<int> BuildReviewChecks(){  // ↳ Spielt die Bauplanung bis zum betriebsbereiten Stand durch.
        LoadWorld(Valley.Create(884));yield return 0;  // ↳ Öffnet den Testhof mit seinem tatsächlichen Spielstand.
        var kinds=Spec.Buildable.Where(Valley.HasAssembly).ToArray();  // ↳ Ermittelt alle Bauarten mit Materialliste direkt aus dem Baumenü.
        Must(kinds.Length==6,"Alle Baupläne mit Montage");  // ↳ Prüft „Alle Baupläne mit Montage“.
        foreach(string kind in kinds){  // ↳ Vergleicht jeden vorhandenen Bauplan mit seiner ersten Bauphase.
            var site=new Site(0,kind,new(0,3),0,0);  // ↳ Legt den unverbindlichen Grundriss immer an dieselbe Position.
            var full=V.ReviewBuild(site);  // ↳ Liest den Gesamtbedarf vor der Platzwahl.
            var next=V.ReviewBuild(site,true);  // ↳ Liest nur den ersten Schritt des gleichen Gebäudes.
            Must(full.Cost==full.Plan.Materials&&next.Cost<full.Cost&&full.Plan.Step==0&&full.Plan.Total==3,"Vollständiger Materialwert für "+kind);  // ↳ Prüft „Vollständiger Materialwert für “.
            Must(Math.Abs(full.Minutes-full.Plan.Remaining*Valley.ClockRate)<1e-6&&next.NextMinutes<full.Minutes,"Montagezeit für "+kind);  // ↳ Prüft „Montagezeit für “.
            Must(full.Supply.All(s=>s.Buy==s.Need&&s.Local+s.Home+s.Delivery==0),"Keine fremden Reservierungen für "+kind);  // ↳ Prüft „Keine fremden Reservierungen für “.
            if(kind!="shed")continue;  // ↳ Beschränkt die Prüfung mehrerer Module auf den Schuppen.
            var nine=V.ReviewBuild(site with{Extension=2,ExtraRows=2});  // ↳ Schaltet auf drei Tore mit je drei Reihen um.
            Must(nine.Cost==9*full.Cost&&nine.Plan.Total==27&&nine.NextMinutes==full.NextMinutes&&Math.Abs(nine.Minutes-9*full.Minutes)<1e-6,"Neun Lagermodule und nur ein erster Schritt");  // ↳ Prüft „Neun Lagermodule und nur ein erster Schritt“.
            Must(nine.Advice.Contains("fehlen"),"Geldlücke beim großen Lager");  // ↳ Prüft „Geldlücke beim großen Lager“.
        }  // ↳ Ende des Vergleichs aller Bauweisen.
        Must(V.S.Sites.All(b=>b.Kind!="yard")&&V.F.Money==32&&V.Cart==null&&V.PendingPurchase==null,"Vergleichen bleibt kostenlos");  // ↳ Prüft „Vergleichen bleibt kostenlos“.
        V.F.Money=500;  // ↳ Gibt dem Hof genügend Geld für die vollständige Bestellung.
        World.Focus(new(0,0,3),23);World.Pitch=1.15f;World.Yaw=0;World.Camera(V,0,true);yield return 0;  // ↳ Richtet die Ansicht auf den Bauplatz des Hofstands.
        Hit("Bauen");yield return 0;Hit("Hofstand");yield return 0;  // ↳ Öffnet das Baumenü und wählt den Hofstand.
        Must(Ui.ToolHelp("stand").Risk.Contains("Bauvergleich"),"Weg zur Stückliste direkt in der Hofstandhilfe");  // ↳ Kontrolliert den Zugang aus der Anleitung zum Hofstand.
        Hit("Bauvergleich");yield return 0;  // ↳ Wählt „Bauvergleich“ und lässt die Ansicht aktualisieren.
        Must(Ui.Explaining&&Ui.ReviewPage?.Plan.Step==0&&Anchor==null,"Material vor dem ersten Klick auf die Wiese");  // ↳ Prüft „Material vor dem ersten Klick auf die Wiese“.
        Hit("Ein Bauschritt");yield return 0;  // ↳ Wählt „Ein Bauschritt“ und lässt die Ansicht aktualisieren.
        var one=Ui.ReviewPage!;  // ↳ Merkt sich den Materialbedarf für die Standfüße.
        Must(one.Supply.Single() is {Need:2,Buy:2}&&Math.Abs(one.NextMinutes-2.4*Valley.ClockRate)<1e-6,"Zwei Steine und die Zeit für die Standfüße");  // ↳ Prüft „Zwei Steine und die Zeit für die Standfüße“.
        Hit("Restlicher Bau");yield return 0;  // ↳ Wählt „Restlicher Bau“ und lässt die Ansicht aktualisieren.
        var fullStand=Ui.ReviewPage!;  // ↳ Merkt sich den gesamten Entwurf für den Vergleich mit dem Kassenbeleg.
        Must(fullStand.Supply.Length==4&&fullStand.Cost>one.Cost,"Alle Baustoffe und die gesamte offene Summe");  // ↳ Prüft „Alle Baustoffe und die gesamte offene Summe“.
        KeyPress(Key.Escape);yield return 0;  // ↳ Schließt die Anleitung über die Escape-Taste.
        Must(!Ui.Explaining&&Ui.ReviewPage==null&&Panel=="build"&&Plan=="stand"&&Anchor==null,"Zurück zum Grundriss ohne Reservierung");  // ↳ Prüft „Zurück zum Grundriss ohne Reservierung“.
        Plot(0,3);yield return 0;  // ↳ Wählt den Bauplatz mit dem Mauszeiger in der Welt.
        var prior=Proposed(Anchor!.Value);  // ↳ Hält Lage und Maße des angeklickten Entwurfs fest.
        Hit("Bauvergleich");yield return 0;Hit("Bauvergleich schließen");yield return 0;  // ↳ Öffnet und schließt den Vergleich mit den sichtbaren Bedienelementen.
        Must(prior==Proposed(Anchor!.Value)&&SiteCheck(prior).Ok,"Lage und Größe bleiben nach dem Vergleich erhalten");  // ↳ Prüft „Lage und Größe bleiben nach dem Vergleich erhalten“.
        Hit("Eigenbau");yield return 0;  // ↳ Wählt „Eigenbau“ und lässt die Ansicht aktualisieren.
        var yard=V.S.Sites.Single(b=>b.Kind=="yard");  // ↳ Liest die abgesteckte Baustelle aus der Welt.
        Must(V.F.Money==500&&!V.Assemble(yard.Id).Ok,"Abstecken bindet den Platz und noch kein Geld");  // ↳ Prüft „Abstecken bindet den Platz und noch kein Geld“.
        Must(Ui.ToolHelp("construction").Steps.Contains("Gesamter Rest"),"Die Baustellenhilfe erklärt beide Umfänge");  // ↳ Prüft die Anleitung für den abgesteckten Hofstand.
        Hit("Bauvergleich");yield return 0;Hit("Ein Bauschritt");yield return 0;  // ↳ Wählt den ersten Bauschritt am abgesteckten Hofstand.
        Must(Ui.ReviewPage!.Supply.SequenceEqual(one.Supply),"Gleicher erster Schritt vor und nach dem Abstecken");  // ↳ Prüft „Gleicher erster Schritt vor und nach dem Abstecken“.
        Hit("Zum Materialbedarf");yield return 0;  // ↳ Wählt „Zum Materialbedarf“ und lässt die Ansicht aktualisieren.
        Must(Panel=="shop"&&!Ui.Explaining&&V.PendingPurchase==null,"Aus der Stückliste zur Materialprüfung ohne Einkauf");  // ↳ Prüft „Aus der Stückliste zur Materialprüfung ohne Einkauf“.
        Open("");yield return 0;  // ↳ Schließt die Budgetvorschau ohne Bestellung.
        var order=V.QuoteForSite(yard.Id,V.ShoppingFor(yard.Id));  // ↳ Berechnet das reale Angebot für genau diese Baustelle.
        Must(order.Cost==fullStand.Cost&&V.Checkout(order).Ok,"Der tatsächliche Einkauf entspricht dem Vergleich");  // ↳ Prüft „Der tatsächliche Einkauf entspricht dem Vergleich“.
        var paid=V.F.Money;  // ↳ Merkt sich den Saldo unmittelbar nach dem Kauf.
        Must(V.ReviewBuild(yard) is {Cost:0} delivery&&delivery.Supply.All(x=>x.Delivery==x.Need),"Kein zweiter Kauf vor der Lieferung");  // ↳ Prüft „Kein zweiter Kauf vor der Lieferung“.
        Must(V.CollectGoods().Ok,"Bezahlte Ware abholen");  // ↳ Prüft „Bezahlte Ware abholen“.
        Drain();  // ↳ Lässt die Spielfigur die Lieferung abschließen.
        Must(V.PendingPurchase==null&&V.ReviewBuild(yard).Supply.All(x=>x.Local==x.Need),"Alle Teile sind auf der Baustelle");  // ↳ Prüft „Alle Teile sind auf der Baustelle“.
        Must(V.Assemble(yard.Id,false).Ok,"Ersten Schritt beginnen");  // ↳ Prüft „Ersten Schritt beginnen“.
        for(int i=0;i<4000&&V.Player.Work==0&&V.Busy;i++)V.Advance(.1/Valley.ClockRate);  // ↳ Lässt den Weg in Zehntel-Spielminuten bis zum Beginn der Montage verstreichen.
        var started=V.ReviewBuild(yard);  // ↳ Liest die Restzeit während der laufenden Montage ab.
        Must(V.Busy&&started.NextMinutes>0&&started.NextMinutes<one.NextMinutes,"Angefangene Arbeit zählt nur einmal");  // ↳ Prüft „Angefangene Arbeit zählt nur einmal“.
        Drain();  // ↳ Lässt die Spielfigur den ersten Arbeitsschritt beenden.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Speichert die teilweise montierte Baustelle und lädt sie erneut.
        var rest=V.ReviewBuild(V.By(yard.Id)!);  // ↳ Vergleicht die aktualisierte Stückliste mit der ersten Schätzung.
        Must(rest.Plan.Step==1&&rest.Supply.Length==3&&rest.Cost==0&&Math.Abs(rest.Minutes+one.NextMinutes-fullStand.Minutes)<1e-6,"Restmenge und Arbeitszeit nach dem Laden");  // ↳ Prüft „Restmenge und Arbeitszeit nach dem Laden“.
        Must(V.Assemble(yard.Id).Ok,"Verbleibende Teile montieren");  // ↳ Prüft „Verbleibende Teile montieren“.
        Drain();  // ↳ Schließt den restlichen Bau in der Spielwelt ab.
        Must(V.By(yard.Id)?.Kind=="stand"&&V.F.Money==paid,"Nutzbarer Hofstand ohne zweite Abbuchung");  // ↳ Prüft „Nutzbarer Hofstand ohne zweite Abbuchung“.
        foreach(int frame in ObjectAdviceChecks())yield return frame;  // ↳ Die Objekthilfe einschließlich der Folgefenster absichern.
        foreach(int frame in ExpenseChecks())yield return frame;  // ↳ Beide Zugänge zur Wochenrechnung prüfen.
        GD.Print("OK BAUVERGLEICH · sechs Bauarten, neun Lagermodule, Grundriss, Geldlücke, Einkauf, Lieferung, Montagezeit, Laden und fertiger Hofstand");  // ↳ Protokolliert den bestandenen Abschnitt der Spielprobe.
    }  // ↳ Ende des Durchlaufs bis zur letzten Montage.
}  // ↳ Ende der Bauprobe.
