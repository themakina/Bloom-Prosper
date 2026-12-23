using Godot;  // ↳ Ausgabe der Marker
using Bloom;  // ↳ Ergebnisse des Kerns
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu

// BP-137.02 · Wechselnde Einleitungen der Warnungen im Client. Die Probe misst jede der fünf Warnungen mit jeder
// Einleitung aus Warnungen.psv gegen die zwei Zeilen der Hofpost-Karte und der Liste unter Meldungen, mit demselben
// Umbruch wie beim Zeichnen, und zeigt als Gegenprobe, dass die bisherige Meldung zu den Lieferwagen bei Schnee drei
// Zeilen brauchte. Danach spielt sie auf einem Hof mit Radieschenbeet zwei Schneetage im Winter: Die Karte zeigt die
// Warnung mit der Einleitung des Tages ganz, die Liste unter Meldungen ebenso, und der zweite Tag bringt eine andere
// Einleitung bei gleicher Handlungsanweisung. Kurzlauf: --tal-warnungen.
public partial class Main  // ↳ Ergänzt die Bedienprobe
{  // ↳ Beginn von Main
    public IEnumerable<int> WarningChecks(){  // ↳ Probe der Warnungen in Karte und Hofpost
        phase="Warnungen";  // ↳ Name des Abschnitts in den Meldungen
        void Do(Result r){Must(r.Ok,r.Message);Drain();}  // ↳ Befehl ausführen und die Arbeit abwarten
        void Night(string sky){V.F.Forecast=sky;var night=V.Finish();Must(night.Ok,night.Message);ObserveHof();}  // ↳ Tageswechsel mit vorgegebenem Wetter und Hofpost
        Bulletin? Snow()=>News.FirstOrDefault(n=>n.Day==V.F.Day&&n.Kind==BulletinKind.Warning&&n.Path=="nature");  // ↳ Heutige Warnung zum Schnee

        // Jede Warnung mit jeder Einleitung passt in die zwei Zeilen von Karte und Liste.
        int texts=0;  // ↳ Gemessene Warnungen
        foreach(var f in WarningBook.Warnings)foreach(var r in WarningBook.Leads(f.Kind)){  // ↳ Alle Einleitungen aller Warnungen, die Hinweise misst HintChecks
            string text=WarningBook.Compose(f.Kind,r.Text);  // ↳ Ganzer Text wie in der Hofpost
            Must(Ui.CardLines(text)<=Hud.CardRows&&Ui.PostLines(text)<=Hud.PostRows,$"Warnung zu lang · Karte {Ui.CardLines(text)}, Hofpost {Ui.PostLines(text)} Zeilen · {text}");texts++;  // ↳ Keine Auslassung „…“
        }  // ↳ Ende der Einleitungen
        string old=WarningBook.Compose("lieferwagen","Die Lieferwagen kommen heute nicht ins Tal.");  // ↳ Bisherige Meldung bis BP-137.02
        int oldCard=Ui.CardLines(old),oldPost=Ui.PostLines(old);  // ↳ Ihre Zeilen auf Karte und Liste
        Must(oldCard>Hud.CardRows&&oldPost>Hud.PostRows,$"Gegenprobe · bisherige Meldung mit {oldCard} und {oldPost} Zeilen");  // ↳ Die Messung erkennt zu lange Texte

        // Hof mit einem Beet im Freiland, dann zwei Schneetage im Winter.
        var farm=Valley.Create(61);LoadWorld(farm);V.F.Money=300;Open("");yield return 0;  // ↳ Neuer Hof mit Geld für Saat
        var cell=new Cell(0,0);Do(V.Order("hoe",cell));Do(V.Buy("radish",Planting.For(Valley.Content.Goods["radish"],0).Portions));Do(V.Order("sow",cell,"radish"));  // ↳ Radieschen im Freiland
        V.F.Calendar=3*V.F.Options.Length;Open("");yield return 0;  // ↳ Winter, nur dort fällt Schnee
        Night("snow");yield return 0;  // ↳ Erster Schneetag
        var first=Snow();  // ↳ Warnung des ersten Tages
        Must(first!=null&&first.Text==V.WarningText("schnee")&&first.Text.EndsWith(" Prüfe Kälte und Standort deiner Kulturen.",StringComparison.Ordinal),"Schneetag ohne Warnung · "+first?.Text);  // ↳ Einleitung des Tages, Anweisung wie bisher
        Ui.ForgetAnnouncements();Ui.Present(first!);Open("");yield return 0;yield return 0;  // ↳ Karte der Warnung über dem Hof
        Must(Ui.Shown==first&&Ui.HasAction("Meldung ansehen")&&Ui.CardLines(Ui.Shown!.Text)<=Hud.CardRows,"Karte zur Warnung · "+Ui.Shown?.Text);  // ↳ Ganzer Text auf der Karte
        Ui.AuditPremium();Hit("Meldung später");yield return 0;  // ↳ Regelprüfung der Karte, dann zurück zum Hof
        Open("inbox");yield return 0;yield return 0;  // ↳ Liste unter Meldungen
        Must(Panel=="inbox"&&News.Contains(first)&&!first!.Read&&Ui.PostLines(first!.Text)<=Hud.PostRows,"Warnung unter Meldungen · "+first!.Text);  // ↳ Ungelesen und ganz in ihrer Zeile, die Warnung selbst prüft schon die Probe oben
        Ui.AuditPremium();Open("");yield return 0;  // ↳ Regelprüfung der Liste
        Night("snow");yield return 0;  // ↳ Zweiter Schneetag
        var second=Snow();  // ↳ Warnung des zweiten Tages
        Must(second!=null&&second.Text==V.WarningText("schnee")&&second.Text!=first.Text&&  // ↳ Andere Einleitung
            second.Text.EndsWith(" Prüfe Kälte und Standort deiner Kulturen.",StringComparison.Ordinal),"zweiter Schneetag · "+second?.Text);  // ↳ Gleiche Handlungsanweisung
        GD.Print($"OK WARNUNGEN 3D · {texts} Warnungen mit Einleitung in den zwei Zeilen der Karte ({Hud.CardWidth} px) und der Liste unter Meldungen "+  // ↳ Marker der Clientprobe
            $"({Hud.PostWidth} px), bisherige Meldung zu den Lieferwagen bei Schnee mit {oldCard} und {oldPost} Zeilen, Schneetag mit Karte und Hofpost "+  // ↳ Gegenprobe und Karte
            $"„{first.Text}“, zweiter Schneetag „{V.WarningLead("schnee")}“");  // ↳ Einleitungen aus dem Lauf
    }  // ↳ Ende von WarningChecks
}  // ↳ Ende von Main
