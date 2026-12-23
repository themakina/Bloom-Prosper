using Godot;  // ↳ Ausgabe der Marker
using Bloom;  // ↳ Ergebnisse des Kerns
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu

// BP-137.03 · Wechselnde Sätze der täglichen Hinweise im Client. Die Probe misst jeden der sechs Hinweise mit jeder Zeile
// aus Warnungen.psv gegen die zwei Zeilen der Hofpost-Karte und der Liste unter Meldungen, mit demselben Umbruch wie
// beim Zeichnen: Hinweise mit Zahl mit dreistelliger Zahl und mit genau eins, Schichtbeginn und Schichtende mit jedem
// Namen aus Personal.psv, spätester Uhrzeit und dreistelligem Lohn. Als Gegenprobe braucht der längste Hinweis doppelt
// mehr als zwei Zeilen. Danach spielt sie auf einem Hof mit einem Radieschenbeet die Erntereife: Die Karte zeigt den
// Hinweis mit dem Satz des Tages ganz, die Liste unter Meldungen ebenso. Eine Aushilfe beginnt die Schicht, ihre
// Meldung steht ganz in der Liste. Kurzlauf: --tal-hinweise.
public partial class Main  // ↳ Ergänzt die Bedienprobe
{  // ↳ Beginn von Main
    public IEnumerable<int> HintChecks(){  // ↳ Probe der Hinweise in Karte und Hofpost
        phase="Hinweise";  // ↳ Name des Abschnitts in den Meldungen
        void Do(Result r){Must(r.Ok,r.Message);Drain();}  // ↳ Befehl ausführen und die Arbeit abwarten
        void Night(string sky){V.F.Forecast=sky;var night=V.Finish();Must(night.Ok,night.Message);ObserveHof();}  // ↳ Tageswechsel mit vorgegebenem Wetter und Hofpost

        // Jeder Hinweis mit jeder Zeile passt in die zwei Zeilen von Karte und Liste.
        string wage=Euro.Show(999.99m);  // ↳ Dreistelliger Lohn, weit über einer Schicht von sechs Stunden
        List<string> texts=[],wide=[];  // ↳ Gemessene Texte und zu lange Texte
        foreach(var f in WarningBook.Hints)foreach(var r in WarningBook.Leads(f.Kind)){  // ↳ Alle Zeilen aller Hinweise
            if(f.Count){texts.Add(WarningBook.Compose(f.Kind,r.Text,("n","999")));texts.Add(WarningBook.Compose(f.Kind,r.One,("n","1")));}  // ↳ Mehrzahl und Einzahl
            else foreach(var a in Applicant.All)texts.Add(WarningBook.Compose(f.Kind,r.Text,("name",a.Name),("bis","20:00"),("lohn",wage)));  // ↳ Jeder Name aus Personal.psv
        }  // ↳ Ende der Zeilen
        foreach(var text in texts)if(Ui.CardLines(text)>Hud.CardRows||Ui.PostLines(text)>Hud.PostRows)wide.Add($"Karte {Ui.CardLines(text)}, Hofpost {Ui.PostLines(text)} Zeilen · {text}");  // ↳ Keine Auslassung „…“
        Must(wide.Count==0,$"{wide.Count} Hinweise zu lang · "+string.Join(" | ",wide.Take(6)));  // ↳ Nennt die ersten zu langen Texte
        string longest=texts.MaxBy(t=>t.Length)!,twice=longest+" "+longest;  // ↳ Gegenprobe mit dem längsten Text
        int twiceCard=Ui.CardLines(twice),twicePost=Ui.PostLines(twice);  // ↳ Seine Zeilen doppelt
        Must(twiceCard>Hud.CardRows&&twicePost>Hud.PostRows,$"Gegenprobe · doppelter Hinweis mit {twiceCard} und {twicePost} Zeilen");  // ↳ Die Messung erkennt zu lange Texte

        // Hof mit einem Radieschenbeet, eine Nacht vor der Reife.
        var farm=Valley.Create(61);LoadWorld(farm);V.F.Money=300;V.F.Seeds["radish"]=4;Open("");yield return 0;  // ↳ Neuer Hof mit Geld und Saat im Haus
        var cell=V.BedSpot()!.Value;Do(V.Order("hoe",cell));Do(V.Order("sow",cell,"radish"));  // ↳ Radieschen im Freiland
        ObserveHof();foreach(var t in V.F.Tiles){t.Age=t.Definition.Days-1;t.Soil.Moisture=100;}  // ↳ Hofpost ab hier, eine Nacht vor der Reife
        Night("sun");yield return 0;  // ↳ Über Nacht reift das Beet
        var ripe=News.FirstOrDefault(n=>n.Day==V.F.Day&&n.Kind==BulletinKind.Harvest&&n.Path=="harvest");  // ↳ Hinweis zur Erntereife
        Must(ripe!=null&&ripe.Text==V.CountText("reif",1)&&ripe.Text.EndsWith(" Prüfe den freien Lagerplatz.",StringComparison.Ordinal),"Erntereife ohne Hinweis des Tages · "+ripe?.Text);  // ↳ Einzahl, Anweisung wie bisher
        Ui.ForgetAnnouncements();Ui.Present(ripe!);Open("");yield return 0;yield return 0;  // ↳ Karte des Hinweises über dem Hof
        Must(Ui.Shown==ripe&&Ui.CardLines(Ui.Shown!.Text)<=Hud.CardRows,"Karte zur Erntereife · "+Ui.Shown?.Text);  // ↳ Ganzer Text auf der Karte
        Ui.AuditPremium();Hit("Meldung später");yield return 0;  // ↳ Regelprüfung der Karte, dann zurück zum Hof
        Open("inbox");yield return 0;yield return 0;  // ↳ Liste unter Meldungen
        Must(Panel=="inbox"&&News.Contains(ripe)&&Ui.PostLines(ripe!.Text)<=Hud.PostRows,"Erntereife unter Meldungen · "+ripe!.Text);  // ↳ Ganz in ihrer Zeile, den Hinweis selbst prüft schon die Probe oben
        Ui.AuditPremium();Open("");yield return 0;  // ↳ Regelprüfung der Liste

        // Eine Aushilfe beginnt die Schicht, ihre Meldung steht mit Name, Ende und Lohn in der Liste.
        Do(V.Engage("enno",Contract.Aushilfe));int start=(int)Math.Ceiling(V.F.Minutes/5)*5+10;Do(V.BookShift("enno",V.F.Day,start,120));  // ↳ Zwei Stunden ab gleich
        for(int i=0;i<240&&!V.Employee("enno")!.OnDuty;i++)V.Advance(1/Valley.ClockRate);  // ↳ Wartet in Spielminuten auf den Beginn
        var w=V.Employee("enno")!;string begun=V.ShiftText("schichtbeginn",w,("bis",Valley.Clock(start+120)),("lohn",Euro.Show(Valley.ShiftWage(w.Rate,120))));  // ↳ Satz des Tages
        var shift=News.FirstOrDefault(n=>n.Text==begun&&n.Path=="crew");  // ↳ Meldung zum Schichtbeginn
        Open("inbox");yield return 0;yield return 0;  // ↳ Liste unter Meldungen
        Must(w.OnDuty&&shift!=null&&Panel=="inbox"&&Ui.PostLines(shift.Text)<=Hud.PostRows,"Schichtbeginn unter Meldungen · "+begun);  // ↳ Ganz in ihrer Zeile
        Ui.AuditPremium();Open("");yield return 0;  // ↳ Regelprüfung der Liste
        GD.Print($"OK HINWEISE 3D · {texts.Count} Hinweise mit wechselndem Satz in den zwei Zeilen der Karte ({Hud.CardWidth} px) und der Liste unter Meldungen "+  // ↳ Marker der Clientprobe
            $"({Hud.PostWidth} px), mit dreistelliger Zahl, genau eins und jedem Namen aus Personal.psv, doppelter Hinweis mit {twiceCard} und {twicePost} Zeilen, "+  // ↳ Messung und Gegenprobe
            $"Erntereife mit Karte und Hofpost „{ripe.Text}“, Schichtbeginn unter Meldungen „{shift!.Text}“");  // ↳ Sätze aus dem Lauf
    }  // ↳ Ende von HintChecks
}  // ↳ Ende von Main
