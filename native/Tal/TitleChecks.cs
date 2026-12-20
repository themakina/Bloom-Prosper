using Godot;  // ↳ Nutzt Tasten, Fenstergröße und Ausgabe von Godot.
using Bloom;  // ↳ Nutzt Hofstand und Gründung des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

public partial class Main  // ↳ Ergänzt die Clientproben um das Titelbild.
{  // ↳ Beginn von Main
    // Titelbild mit Hauptmenü aus Spielersicht (BP-006.03). Beim Start liegt es vor dem Hof und hält die Zeit an.
    // Enter, Esc und „Weiterspielen“ führen ins Spiel, F6 und Tab wählen eine Zeile, die Zeilen führen zu Spielständen,
    // Spielmenü und Spielhilfe. Ein neuer Hof heißt „Spiel beginnen“. Über einer Platzwahl, in der Nachtruhe und
    // beim aufgegebenen Hof bleibt es aus. In drei Fensterformaten und drei Skalierungen gelten die Bedienregeln,
    // eine Meldung verdeckt keine Zeile.
    IEnumerable<int> TitleChecks(){  // ↳ Liefert die Bildschritte der Probe.
        phase="Titelbild";  // ↳ Benennt Fehlermeldungen dieser Probe.
        static bool Plate(FaceInfo f)=>f.Hit>=0&&f.Role is FaceRole.Secondary or FaceRole.Primary;  // ↳ Platten zählen als Haupt- oder Nebenaktion.
        string[] rows=["Spielstände","Einstellungen","Spielhilfe","Spiel beenden"];  // ↳ Wege des Hauptmenüs neben der Haupthandlung.
        int issues=Ui.FaceIssues.Count;  // ↳ Befunde der Bedienregeln vor dieser Probe.

        // Begonnener Hof: Titelbild vor dem Hof, Zeit steht, eine Haupthandlung, vier Wege, kein Hinweisband.
        LoadWorld(Example());World.MorningView(V);yield return 0;  // ↳ Schaugarten am Landhaus mit Beeten und Verlauf.
        ShowTitle();yield return 0;yield return 0;  // ↳ Derselbe Aufruf wie beim Programmstart.
        Must(Panel=="title"&&Frozen,"Titelbild vor dem Hof · "+Panel);  // ↳ Das Titelbild liegt offen und hält die Zeit an.
        int day=V.F.Day;double minutes=V.F.Minutes;Simulate(1f);  // ↳ Eine Sekunde Spielzeit versuchen.
        Must(V.F.Day==day&&V.F.Minutes==minutes,"Zeit steht unter dem Titelbild");  // ↳ Der Hof läuft erst nach dem Weiterspielen.
        var plates=Ui.Faces.Where(Plate).Select(f=>f.Id).ToArray();  // ↳ Alle Platten des Titelbilds.
        Must(plates.Length==1&&Ui.RoleOf("Weiterspielen")==FaceRole.Primary&&Ui.TitleLead=="Weiterspielen","Eine Haupthandlung · "+string.Join(", ",plates));  // ↳ Genau „Weiterspielen“ ist Hauptaktion.
        Must(rows.All(r=>Ui.RoleOf(r)==FaceRole.Navigation),"Wege als Zeilen · "+string.Join(", ",rows.Where(r=>Ui.RoleOf(r)!=FaceRole.Navigation)));  // ↳ Die übrigen Wege sind ruhige Zeilen.
        Must(Ui.TitleFarm==$"{V.S.Name} in {V.S.Village}"&&Ui.TitleDate.Contains($"Tag {V.F.Day}",StringComparison.Ordinal)&&Ui.TitleDate.Contains(Euro.Show(V.F.Money),StringComparison.Ordinal),"Stand des Hofs · "+Ui.TitleFarm+" · "+Ui.TitleDate);  // ↳ Figur, Ort, Tag und Kasse.
        Must(!Ui.HasAction("Kontexthilfe")&&!Ui.HasAction("Karte")&&!Ui.HasAction("Markthalle"),"Kein Hinweisband und keine Navigation über dem Titelbild");  // ↳ Nur das Hauptmenü ist bedienbar.
        Must(Ui.Covered(GetViewport().GetVisibleRect().Size*new Vector2(.8f,.5f)),"Klicks erreichen den Hof nicht");  // ↳ Auch rechts neben der Spalte fängt das Titelbild Klicks ab.
        int regions=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Trefferflächen im Bild und ohne Überlagerung.

        // Enter führt ins Spiel, danach läuft die Zeit.
        KeyPress(Key.Enter);yield return 0;  // ↳ Taste wie beim Programmstart.
        Must(Panel==""&&!Frozen,"Enter spielt weiter · "+Panel);  // ↳ Hof frei und Zeit läuft.
        // Esc führt ebenfalls ins Spiel und öffnet nicht das Spielmenü.
        ShowTitle();yield return 0;  // ↳ Titelbild erneut.
        KeyPress(Key.Escape);yield return 0;  // ↳ Esc über dem Titelbild.
        Must(Panel=="","Esc spielt weiter · "+Panel);  // ↳ Das Spielmenü bleibt zu.
        // F6 setzt den Fokus auf die Haupthandlung, Tab auf die erste Zeile. Enter löst die gewählte Zeile aus.
        ShowTitle();yield return 0;  // ↳ Titelbild erneut.
        KeyPress(Key.F6);yield return 0;KeyPress(Key.Tab);yield return 0;  // ↳ Zweiter Eintrag der Fokusfolge.
        Must(Ui.HasCursor,"Tastaturfokus im Titelbild");  // ↳ Die Zeile ist sichtbar gewählt.
        KeyPress(Key.Enter);yield return 0;  // ↳ Enter auf der gewählten Zeile.
        Must(Panel=="profiles","F6, Tab und Enter öffnen die Spielstände · "+Panel);  // ↳ Enter folgt dem Fokus statt weiterzuspielen.
        // Die übrigen Wege mit der Maus.
        foreach(var (row,panel) in new[]{("Spielstände","profiles"),("Einstellungen","options")}){  // ↳ Zeilen, die ein Fenster öffnen.
            Open("");ShowTitle();yield return 0;  // ↳ Vom Hof zurück zum Titelbild.
            Hit(row);yield return 0;yield return 0;  // ↳ Klick auf die Zeile.
            Must(Panel==panel,$"{row} öffnet {Panel}");  // ↳ Das vorhandene Fenster öffnet sich.
        }  // ↳ Ende der Wege
        Must(Ui.HasAction("Weiterspielen")&&Ui.HasAction("Grafik"),"Spielmenü aus dem Titelbild");  // ↳ Einstellungen im Spielmenü erreichbar.
        Open("");ShowTitle();yield return 0;  // ↳ Titelbild erneut.
        Hit("Spielhilfe");yield return 0;yield return 0;  // ↳ Hilfe über dem Titelbild.
        Must(Ui.Explaining&&Panel=="title","Spielhilfe liegt über dem Titelbild");  // ↳ Das Titelbild bleibt darunter offen.
        KeyPress(Key.Escape);yield return 0;yield return 0;  // ↳ Hilfe schließen.
        Must(!Ui.Explaining&&Panel=="title"&&Ui.HasAction("Weiterspielen"),"Nach der Spielhilfe zurück im Titelbild");  // ↳ Das Hauptmenü bleibt erreichbar.
        Must(Ui.HasAction("Spiel beenden"),"Beenden im Hauptmenü");  // ↳ Beenden wird angeboten, aber hier nicht ausgelöst.
        Hit("Weiterspielen");yield return 0;  // ↳ Mausklick auf die Haupthandlung.
        Must(Panel==""&&!Frozen,"Weiterspielen schließt");  // ↳ Hof frei.

        // Kein Titelbild über einer Platzwahl und in der Nachtruhe.
        Open("profiles");ShowTitle();yield return 0;  // ↳ Wie nach einem Ladefehler.
        Must(Panel=="profiles","Platzwahl geht vor · "+Panel);  // ↳ Die Platzwahl bleibt offen.
        Open("");Must(V.StartRest(V.F.Day+1,420).Ok,"Nachtruhe beginnen");ShowTitle();yield return 0;  // ↳ Hof in der Nachtruhe.
        Must(Panel==""&&V.Resting,"Nachtruhe geht vor · "+Panel);  // ↳ Kein Titelbild über der Nacht.

        // Neuer Hof: Die Haupthandlung heißt „Spiel beginnen“, nach Enter folgt die Begrüßung.
        LoadWorld(Valley.NewFarm(17));yield return 0;  // ↳ Frisch gegründeter Hof wie beim ersten Programmstart.
        ShowTitle();yield return 0;yield return 0;  // ↳ Titelbild zum neuen Hof.
        Must(Ui.TitleFresh&&Ui.TitleLead=="Spiel beginnen"&&Ui.TitleFarm=="Neuer Hof in "+V.S.Village&&Ui.HasAction("Weiterspielen"),"Neuer Hof · "+Ui.TitleLead+" · "+Ui.TitleFarm);  // ↳ Beschriftung für den Spielbeginn.
        Must(!Ui.HasAction("Einstieg zeigen"),"Begrüßung erst nach dem Titelbild");  // ↳ Die Begrüßung liegt nicht über dem Hauptmenü.
        KeyPress(Key.Enter);yield return 0;yield return 0;  // ↳ Spiel beginnen.
        Must(Panel==""&&Ui.HasAction("Einstieg zeigen"),"Begrüßung nach Spiel beginnen");  // ↳ Der Lernweg beginnt wie bisher.

        // Formate und Skalierungen: Bedienregeln, Lage im Bild und eine Meldung ohne verdeckte Zeile.
        var before=GetWindow().Size;var desk=Desk;int views=0;  // ↳ Fenster und Darstellung vor der Probe.
        Vector2I[] formats=RequestedFormat() is {} only?[only]:[new(1280,720),new(1920,1080),new(2560,1080)];  // ↳ Kleines Fenster, Full HD und Ultrawide.
        (int hud,int size,int text,bool still)[] scales=[(100,100,100,false),(100,113,120,true),(80,80,90,false)];  // ↳ Normal, groß mit Kontrast und klein.
        LoadWorld(Example());World.MorningView(V);yield return 0;  // ↳ Begonnener Hof für alle Formate.
        foreach(var format in formats){  // ↳ Jedes Fensterformat.
            foreach(int frame in UseFormat(format))yield return frame;  // ↳ Fenstergröße setzen und abwarten.
            foreach(var (hud,size,text,still) in scales){  // ↳ Jede Skalierung.
                Desk=new(){HudSize=hud,Size=size,Text=text,Still=still,Contrast=still,CompactNav=still};  // ↳ Darstellung wie in der Probe der Schaltflächen.
                Open("");ShowTitle();yield return 0;yield return 0;  // ↳ Titelbild in diesem Format.
                Must(Panel=="title","Titelbild bei "+format);  // ↳ Geöffnet.
                views+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Alle Ziele im Bild, keine Überlagerung.
                Tell("Probe · Die Meldung steht unter der Spalte und verdeckt keine Zeile.");yield return 0;  // ↳ Meldung wie beim Programmstart.
                Ui.AuditFaces();NoteTime=0;  // ↳ Die Meldung verdeckt keine Schaltfläche.
            }  // ↳ Ende der Skalierungen
        }  // ↳ Ende der Formate
        Desk=desk;Open("");GetWindow().Size=before;  // ↳ Darstellung und Fenster zurücksetzen.
        for(int i=0;i<4;i++)yield return 0;  // ↳ Neue Fenstergröße abwarten.
        Must(Ui.FaceIssues.Count==issues,"Bedienregeln · "+string.Join(" | ",Ui.FaceIssues.Skip(issues)));  // ↳ Keine neuen Befunde.
        GD.Print($"OK TITELBILD · vor dem Hof beim Start, Zeit steht · eine Haupthandlung und {rows.Length} Wege · Enter und Esc spielen weiter, F6, Tab und Enter folgen dem Fokus · Spielstände, Spielmenü und Spielhilfe erreichbar · neuer Hof mit „Spiel beginnen“ und Begrüßung danach · nicht über Platzwahl und Nachtruhe · {formats.Length} Formate × {scales.Length} Skalierungen mit {views} Zielen ohne Überlagerung, {regions} im Grundbild");  // ↳ Meldet die bestandene Probe.
    }  // ↳ Ende von TitleChecks
}  // ↳ Ende von Main
