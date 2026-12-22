using Godot;  // ↳ Nutzt Projekteinstellungen und Dateizugriff von Godot.
using Bloom;  // ↳ Nutzt Ergebnisse des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

public partial class Main  // ↳ Ergänzt die Clientproben um Jahreszeit und Startbild.
{  // ↳ Beginn von Main
    // Jahreszeitenwechsel aus Spielersicht (BP-103.18). Auf einem Hof mit Jahreszeiten von sieben Tagen erscheint am
    // ersten Sommermorgen die Karte zur neuen Jahreszeit, „Ansehen“ führt zum Talboten mit derselben Saisonware, die
    // Meldung gilt danach als gelesen und erscheint nach dem Laden nicht erneut. Für alle vier Jahreszeiten passt der
    // Text in die vier Zeilen der Karte. Dazu das Startbild beim Programmstart (BP-118.02) aus den Projekteinstellungen.
    IEnumerable<int> SeasonChecks(){  // ↳ Liefert die Bildschritte der Probe.
        phase="Jahreszeit";  // ↳ Benennt Fehlermeldungen dieser Probe.
        var start=Valley.Create(263);start.F.Options.Length=7;  // ↳ Kurze Jahreszeiten wie in der Probe der Dorfschau.
        LoadWorld(start);Open("");yield return 0;  // ↳ Frischer Hof am ersten Frühlingstag.
        int issues=Ui.FaceIssues.Count;  // ↳ Befunde der Bedienregeln vor dieser Probe.
        void Night(){var night=V.Finish();Must(night.Ok,night.Message);ObserveHof();}  // ↳ Schließt einen Tag ab und lässt die Oberfläche beobachten.
        Bulletin[] Turns()=>News.Where(n=>n.Kind==BulletinKind.Market&&n.Path=="season").ToArray();  // ↳ Meldungen zur Jahreszeit, neueste zuerst.

        // Letzter Frühlingstag ohne Meldung, dann der erste Sommermorgen mit Karte.
        while(V.F.Date<V.F.Options.Length){Night();yield return 0;}  // ↳ Bis zum letzten Tag des Frühlings.
        Must(Turns().Length==0,"Der erste Frühling beginnt ohne Meldung");  // ↳ Spielbeginn meldet keine Jahreszeit.
        Ui.ForgetAnnouncements();  // ↳ Ältere Karten aus dem Frühling treten zurück.
        Night();Open("");yield return 0;yield return 0;  // ↳ Erster Sommermorgen in der Hofansicht.
        var summer=Turns().Single();  // ↳ Genau eine Meldung zum Sommer.
        string tip=Ui.ControlTip("Meldung ansehen");  // ↳ Der Hinweis der Schaltfläche enthält den Text der Karte.
        Must(V.F.Season==1&&summer.Day==V.F.Day&&!summer.Read&&summer.Text.StartsWith("Sommer im Tal · ",StringComparison.Ordinal),"Hofpost zum Sommer · "+summer.Text);  // ↳ Ungelesen mit Titel.
        Must(Ui.HasAction("Meldung ansehen")&&Ui.HasAction("Meldung später")&&tip.StartsWith("Saisonware bringt im Dorf ",StringComparison.Ordinal),"Karte zum Sommer · "+tip);  // ↳ Die Karte zeigt die Saisonware.
        int regions=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Trefferflächen ohne Überlagerung, Beschriftung ungekürzt.
        Hit("Meldung ansehen");yield return 0;yield return 0;  // ↳ Folgt der Karte.
        Must(Panel=="paper"&&Turns().Single().Read&&V.Edition().Contains(V.SeasonHeadline()),"Karte öffnet den Talboten mit der Jahreszeit");  // ↳ Dieselbe Saisonware in der Zeitung.
        regions+=Ui.AuditPremium();  // ↳ Prüft auch den Talboten.
        Open("");yield return 0;  // ↳ Zurück zur Hofansicht.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Open("");yield return 0;ObserveHof();yield return 0;yield return 0;  // ↳ Speichern und laden.
        Must(!Ui.HasAction("Meldung ansehen")&&Turns().Length==1&&Turns()[0].Read,"Nach dem Laden keine zweite Karte");  // ↳ Die gelesene Meldung bleibt einmal im Verlauf.

        // Herbst, Winter und Frühling: jede Meldung passt in die vier Zeilen der Karte.
        int lines=Ui.SeasonLines(summer);  // ↳ Zeilen des Sommertexts.
        Must(lines<=4,$"Sommertext braucht {lines} Zeilen");  // ↳ Die Karte kürzt nicht.
        for(int i=0;i<3;i++){  // ↳ Drei weitere Wechsel.
            while(V.F.Date<V.F.Options.Length){Night();yield return 0;}  // ↳ Letzter Tag der laufenden Jahreszeit.
            Night();yield return 0;  // ↳ Erster Morgen der nächsten.
            var note=Turns()[0];int need=Ui.SeasonLines(note);  // ↳ Neueste Meldung und ihr Platzbedarf.
            Must(note.Day==V.F.Day&&note.Text.StartsWith(V.SeasonName+" im Tal · ",StringComparison.Ordinal)&&need<=4,$"{V.SeasonName} · {need} Zeilen · {note.Text}");  // ↳ Titel und höchstens vier Zeilen.
            lines=Math.Max(lines,need);  // ↳ Merkt den längsten Text.
        }  // ↳ Ende der Wechsel
        Must(V.F.Year==2&&Turns().Length==4,"Vier Meldungen bis zum zweiten Frühling");  // ↳ Sommer, Herbst, Winter und Frühling.
        Must(Ui.FaceIssues.Count==issues,"Bedienregeln · "+string.Join(" | ",Ui.FaceIssues.Skip(issues)));  // ↳ Keine neuen Befunde.
        GD.Print($"OK JAHRESZEIT KARTE · Karte am ersten Sommermorgen mit Saisonware, Ansehen öffnet den Talboten, gelesen, nach dem Laden nicht erneut · vier Jahreszeiten in höchstens {lines} Zeilen · {regions} Bedienflächen ohne Überlagerung");  // ↳ Meldet die bestandene Probe.

        // Startbild: eigenes Bild statt des Godot-Logos auf der Grundfarbe des Spiels.
        string image=ProjectSettings.GetSetting("application/boot_splash/image").AsString();  // ↳ Pfad des Startbilds.
        Must(image=="res://Art/splash.png"&&Godot.FileAccess.FileExists(image),"Startbild vorhanden · "+image);  // ↳ Das Bild liegt im Projekt.
        using(var file=Godot.FileAccess.Open(image,Godot.FileAccess.ModeFlags.Read)){  // ↳ Liest nur den Kopf der PNG-Datei.
            byte[] head=file.GetBuffer(24);  // ↳ Signatur und Kopfblock mit Breite und Höhe.
            int Big(int at)=>head[at]<<24|head[at+1]<<16|head[at+2]<<8|head[at+3];  // ↳ PNG speichert Zahlen mit dem höchsten Byte zuerst.
            Must(head.Length==24&&head[1]=='P'&&head[2]=='N'&&head[3]=='G'&&Big(16)==640&&Big(20)==360,"Startbild als PNG mit 640 × 360 Pixeln");  // ↳ Godot lädt das Startbild nur als PNG.
        }  // ↳ Ende des Dateizugriffs
        Must(ProjectSettings.GetSetting("application/boot_splash/show_image").AsBool()&&ProjectSettings.GetSetting("application/boot_splash/stretch_mode").AsInt32()==0&&  // ↳ Bild in Originalgröße.
            ProjectSettings.GetSetting("application/boot_splash/bg_color").AsColor().IsEqualApprox(Botanical.Pine),"Startbild in Originalgröße auf Kiefergrün");  // ↳ Grund in der Farbe der Spielfenster.
        GD.Print("OK STARTBILD · eigenes Bild 640 × 360 in Originalgröße auf der Grundfarbe der Fenster statt des Godot-Logos");  // ↳ Meldet die bestandene Probe.
        Open("");  // ↳ Hinterlässt die Hofansicht.
    }  // ↳ Ende von SeasonChecks
}  // ↳ Ende von Main
