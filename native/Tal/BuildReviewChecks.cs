using Godot;  // ↳ Bindet Tastatureingaben und die Prüfausgabe ein.
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu.

public partial class Main  // ↳ Erweitert die laufende Spielprobe um den Vergleich der Bauweisen.
{  // ↳ Beginn der Bauprobe.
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
        GD.Print("OK BAUVERGLEICH · sechs Bauarten, neun Lagermodule, Grundriss, Geldlücke, Einkauf, Lieferung, Montagezeit, Laden und fertiger Hofstand");  // ↳ Protokolliert den bestandenen Abschnitt der Spielprobe.
    }  // ↳ Ende des Durchlaufs bis zur letzten Montage.
}  // ↳ Ende der Bauprobe.
