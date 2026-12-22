using Godot;  // ↳ Nutzt Tasten, Fenstergröße und Ausgabe von Godot.
using Bloom;  // ↳ Nutzt Hofstand und Gründung des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

public partial class Main  // ↳ Ergänzt die Clientproben um das Titelbild.
{  // ↳ Beginn von Main
    // Titelbild mit Hauptmenü aus Spielersicht (BP-006.03, BP-006.04). Beim Start liegt es vor dem Hof und hält die
    // Zeit an. Enter, Esc und „Weiterspielen“ führen ins Spiel, F6 und Tab wählen eine Zeile. Die Zeilen öffnen rechts
    // die Seiten Neues Spiel, Spielstand laden, Einstellungen und Mitwirkende oder die Spielhilfe. Ein neuer Hof heißt
    // „Spiel beginnen“. Über einer Platzwahl, in der Nachtruhe und beim aufgegebenen Hof bleibt es aus. In drei
    // Fensterformaten und drei Skalierungen gelten auf jeder Seite und in der Tastenübersicht die Bedienregeln,
    // eine Meldung verdeckt keine Zeile.
    IEnumerable<int> TitleChecks(){  // ↳ Liefert die Bildschritte der Probe.
        phase="Titelbild";  // ↳ Benennt Fehlermeldungen dieser Probe.
        static bool Plate(FaceInfo f)=>f.Hit>=0&&f.Role is FaceRole.Secondary or FaceRole.Primary;  // ↳ Platten zählen als Haupt- oder Nebenaktion.
        string[] rows=["Neues Spiel","Spielstand laden","Einstellungen","Spielhilfe","Mitwirkende","Spiel beenden"];  // ↳ Wege des Hauptmenüs neben der Haupthandlung.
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
        Must(Panel=="title"&&Ui.TitleView==Hud.TitlePage.New,"F6, Tab und Enter öffnen „Neues Spiel“ · "+Panel+" · "+Ui.TitleView);  // ↳ Enter folgt dem Fokus statt weiterzuspielen.
        // Die übrigen Seiten mit der Maus. Jede Zeile öffnet ihre Seite neben der Spalte, die Zeit steht weiter.
        Open("");ShowTitle();yield return 0;  // ↳ Vom Hof zurück zum Titelbild, es beginnt bei der Spalte.
        Must(Ui.TitleView==Hud.TitlePage.Menu,"Titelbild beginnt bei der Spalte · "+Ui.TitleView);  // ↳ Keine Seite aus dem letzten Besuch.
        foreach(var (row,page,way) in new[]{("Spielstand laden",Hud.TitlePage.Load,"Spielstände verwalten"),("Einstellungen",Hud.TitlePage.Settings,"Grafik und Leistung"),  // ↳ Zeile, Seite und ein Weg darauf.
            ("Mitwirkende",Hud.TitlePage.Credits,"Lizenztexte"),("Neues Spiel",Hud.TitlePage.New,"Spielstände verwalten")}){  // ↳ Alle vier Seiten nacheinander.
            Hit(row);yield return 0;yield return 0;  // ↳ Klick auf die Zeile.
            Must(Panel=="title"&&Frozen&&Ui.TitleView==page&&Ui.Shows(way),$"{row} öffnet die Seite · {Panel} · {Ui.TitleView}");  // ↳ Seite offen, Zeit steht.
            Must(Ui.RoleOf(row)==FaceRole.Navigation&&Ui.FaceOf(row).Mode.HasFlag(FaceMode.Selected),"Zeile der offenen Seite ausgewählt · "+row);  // ↳ Die Spalte zeigt, welche Seite offen ist.
        }  // ↳ Ende der Seiten
        Hit("Neues Spiel");yield return 0;  // ↳ Zweiter Klick auf dieselbe Zeile.
        Must(Ui.TitleView==Hud.TitlePage.Menu&&Panel=="title","Zweiter Klick schließt die Seite · "+Ui.TitleView);  // ↳ Zurück zur Spalte.
        Hit("Einstellungen");yield return 0;KeyPress(Key.Escape);yield return 0;  // ↳ Esc auf einer Seite.
        Must(Ui.TitleView==Hud.TitlePage.Menu&&Panel=="title","Esc schließt zuerst die Seite · "+Panel);  // ↳ Esc führt erst mit geschlossener Seite ins Spiel.
        Hit("Mitwirkende");yield return 0;KeyPress(Key.Enter);yield return 0;  // ↳ Enter auf einer Seite ohne gewählte Zeile.
        Must(Panel=="title"&&Ui.TitleView==Hud.TitlePage.Credits,"Enter auf einer Seite spielt nicht weiter · "+Panel);  // ↳ Enter bleibt dort ohne Wirkung.
        Hit("Seite schließen");yield return 0;  // ↳ Schließen im Kopf der Seite.
        Must(Ui.TitleView==Hud.TitlePage.Menu&&Panel=="title","× schließt die Seite · "+Ui.TitleView);  // ↳ Zurück zur Spalte.
        Hit("Spielhilfe");yield return 0;yield return 0;  // ↳ Hilfe über dem Titelbild.
        Must(Ui.Explaining&&Panel=="title","Spielhilfe liegt über dem Titelbild");  // ↳ Das Titelbild bleibt darunter offen.
        KeyPress(Key.Escape);yield return 0;yield return 0;  // ↳ Hilfe schließen.
        Must(!Ui.Explaining&&Panel=="title"&&Ui.HasAction("Weiterspielen"),"Nach der Spielhilfe zurück im Titelbild");  // ↳ Das Hauptmenü bleibt erreichbar.
        Must(Ui.HasAction("Spiel beenden"),"Beenden im Hauptmenü");  // ↳ Beenden wird angeboten, aber hier nicht ausgelöst.
        Hit("Weiterspielen");yield return 0;  // ↳ Mausklick auf die Haupthandlung.
        Must(Panel==""&&!Frozen,"Weiterspielen schließt");  // ↳ Hof frei.
        foreach(int frame in MainMenuChecks())yield return frame;  // ↳ Laden, Gründen, Einstellungen und Rückwege (BP-006.04).
        foreach(int frame in KeyChecks())yield return frame;  // ↳ Übersicht der Tastenbelegung (BP-105.07).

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
        Hit("Neues Spiel");yield return 0;yield return 0;  // ↳ Seite „Neues Spiel“ beim ersten Start.
        Must(Ui.TitleView==Hud.TitlePage.New&&Ui.Shows("Spielstände verwalten"),"Neues Spiel beim ersten Start");  // ↳ Beide Wege sind erklärt.
        Hit("Neues Spiel");yield return 0;  // ↳ Seite wieder schließen, Enter gilt nur über der Spalte.
        KeyPress(Key.Enter);yield return 0;yield return 0;  // ↳ Spiel beginnen.
        Must(Panel==""&&Ui.HasAction("Einstieg zeigen"),"Begrüßung nach Spiel beginnen");  // ↳ Der Lernweg beginnt wie bisher.

        // Jeder Urheber auf der Seite „Mitwirkende und Lizenzen“ steht in der Lizenzdatei von Poly Haven (BP-006.04).
        string licenses=LicenseFolder()??"";  // ↳ Aus dem Projekt gestartet liegt der Ordner unter native.
        string havenFile=System.IO.Path.Combine(licenses,"Poly-Haven.txt");  // ↳ Lizenzdatei der Oberflächen und Modelle.
        Must(licenses!=""&&System.IO.File.Exists(havenFile),"Lizenzordner mit Poly-Haven.txt");  // ↳ Sonst wäre „Lizenztexte öffnen“ gesperrt.
        string haven=System.IO.File.ReadAllText(havenFile);  // ↳ Text der Lizenzdatei.
        string[] authors=Hud.HavenAuthors.Replace(" und ",", ").Split(", ");  // ↳ Einzelne Namen aus der Aufzählung.
        foreach(var name in authors)Must(haven.Contains(name),"Urheber in Poly-Haven.txt · "+name);  // ↳ Kein Name ohne Beleg in der Lizenzdatei.

        // Formate und Skalierungen: Bedienregeln, Lage im Bild und eine Meldung ohne verdeckte Zeile.
        var before=GetWindow().Size;var desk=Desk;int views=0;  // ↳ Fenster und Darstellung vor der Probe.
        Hud.TitlePage[] pages=[Hud.TitlePage.Menu,Hud.TitlePage.New,Hud.TitlePage.Load,Hud.TitlePage.Settings,Hud.TitlePage.Credits];  // ↳ Spalte und vier Seiten.
        Vector2I[] formats=RequestedFormat() is {} only?[only]:[new(1280,720),new(1920,1080),new(2560,1080)];  // ↳ Kleines Fenster, Full HD und Ultrawide.
        (int hud,int size,int text,bool still)[] scales=[(100,100,100,false),(100,113,120,true),(80,80,90,false)];  // ↳ Normal, groß mit Kontrast und klein.
        LoadWorld(Example());World.MorningView(V);yield return 0;  // ↳ Begonnener Hof für alle Formate.
        foreach(var format in formats){  // ↳ Jedes Fensterformat.
            foreach(int frame in UseFormat(format))yield return frame;  // ↳ Fenstergröße setzen und abwarten.
            foreach(var (hud,size,text,still) in scales){  // ↳ Jede Skalierung.
                Desk=new(){HudSize=hud,Size=size,Text=text,Still=still,Contrast=still,CompactNav=still};  // ↳ Darstellung wie in der Probe der Schaltflächen.
                Open("");ShowTitle();yield return 0;yield return 0;  // ↳ Titelbild in diesem Format.
                Must(Panel=="title","Titelbild bei "+format);  // ↳ Geöffnet.
                foreach(var page in pages){  // ↳ Spalte allein und jede Seite.
                    if(page==Hud.TitlePage.Menu)Ui.TitleHome();else Ui.ShowTitlePage(page);  // ↳ Spalte allein oder Seite wie über ihre Zeile.
                    yield return 0;yield return 0;  // ↳ Seite zeichnen lassen.
                    views+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Alle Ziele im Bild, keine Überlagerung.
                    if(page==Hud.TitlePage.Credits)Must(Ui.CreditEnd<=716,$"Mitwirkende über der Schaltfläche · {Ui.CreditEnd}");  // ↳ Der Text endet vor „Lizenztexte öffnen“.
                    Tell("Probe · Die Meldung steht unter der Spalte und verdeckt keine Zeile.");yield return 0;  // ↳ Meldung wie beim Programmstart.
                    Ui.AuditFaces();NoteTime=0;  // ↳ Die Meldung verdeckt keine Schaltfläche.
                }  // ↳ Ende der Seiten
                Ui.OpenKeys();yield return 0;yield return 0;  // ↳ Übersicht der Tasten in diesem Format.
                Must(Ui.KeysOpen,"Tastenübersicht bei "+format);  // ↳ Geöffnet.
                views+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Alle Zeilen im Bild, keine Überlagerung.
                Must(Ui.Named("Gamepad"),"Gamepadseite erreichbar bei "+format);yield return 0;yield return 0;  // ↳ Verweis im Fensterkopf (BP-100.08).
                Must(Ui.PadView,"Gamepadseite bei "+format);  // ↳ Geöffnet.
                views+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Tabelle, Regler und Schaltflächen im Bild, keine Überlagerung.
            }  // ↳ Ende der Skalierungen
        }  // ↳ Ende der Formate
        Desk=desk;PlayOn();GetWindow().Size=before;  // ↳ Darstellung und Fenster zurücksetzen, ohne Rückweg ins Titelbild.
        for(int i=0;i<4;i++)yield return 0;  // ↳ Neue Fenstergröße abwarten.
        Must(Ui.FaceIssues.Count==issues,"Bedienregeln · "+string.Join(" | ",Ui.FaceIssues.Skip(issues)));  // ↳ Keine neuen Befunde.
        GD.Print($"OK TITELBILD · vor dem Hof beim Start, Zeit steht · eine Haupthandlung und {rows.Length} Wege · Enter und Esc spielen weiter, F6, Tab und Enter folgen dem Fokus · vier Seiten neben der Spalte, Esc und × schließen sie zuerst · {authors.Length} Urheber von Poly Haven belegt · Spielhilfe erreichbar · neuer Hof mit „Spiel beginnen“ und Begrüßung danach · nicht über Platzwahl und Nachtruhe · {formats.Length} Formate × {scales.Length} Skalierungen mit {views} Zielen ohne Überlagerung, {regions} im Grundbild");  // ↳ Meldet die bestandene Probe.
    }  // ↳ Ende von TitleChecks

    // Hauptmenü mit Spielständen und Einstellungen (BP-006.04) auf drei eigenen Testplätzen: Platz 1 ist das aktive
    // Spiel, Platz 3 ein zweiter Hof, Platz 2 frei. „Laden“ sichert Platz 1 und lädt Platz 3, „Neues Spiel“ gründet
    // nur auf dem freien Platz und bietet bei vollen Plätzen nichts zum Überschreiben an. In der Verwaltung erklärt
    // „Hier weiterspielen“ die Kopie auf den freien Platz, entfällt ohne geöffneten Hof und legt die fehlende Datei des
    // laufenden Hofs auf seinem Platz wieder an. Die Einstellungen ändern
    // Lautstärke, Musik und Grafikstufe wie die Fenster. Fenster aus dem Hauptmenü führen beim Schließen dorthin zurück,
    // „Weiterspielen“ im Tonfenster führt ins Spiel, im Spiel schließen die Fenster wie bisher.
    IEnumerable<int> MainMenuChecks(){  // ↳ Liefert die Bildschritte der Probe.
        phase="Hauptmenü";int issues=Ui.FaceIssues.Count;  // ↳ Benennt Fehlermeldungen und merkt die bisherigen Befunde.
        var primary=Store;int slot=Slot;bool sound=Sound;var mix=Audio.Mix;var heard=(mix.All,mix.Music,mix.Tunes);  // ↳ Speicher, Platz und Ton vor der Probe.
        int profile=Graphics.Profile;var picture=Graphics.Copy();  // ↳ Grafikprofil vor der Probe.
        Store=new(System.IO.Path.Combine(QaDir,"hauptmenue",Guid.NewGuid().ToString("N")));  // ↳ Eigene Plätze, keine fremden Teststände.
        try{  // ↳ Stellt Speicher, Ton und Grafik auch bei einem Fehler zurück.
            Slot=1;LoadWorld(Example());World.MorningView(V);Must(Save(false),"Hof auf Platz 1 sichern");  // ↳ Aktives Spiel auf Platz 1.
            var first=V.S.Seed;int day=V.F.Day;var other=Valley.Create(734);Store.Create(3,other);  // ↳ Zweiter Hof auf Platz 3, Platz 2 bleibt frei.
            ShowTitle();yield return 0;yield return 0;  // ↳ Titelbild wie beim Programmstart.
            // Spielstand laden: das aktive Spiel ohne Laden, der zweite Hof mit „Laden“, der freie Platz mit „Neues Spiel“.
            Hit("Spielstand laden");yield return 0;yield return 0;  // ↳ Seite öffnen.
            Must(Panel=="title"&&Frozen&&Ui.TitleView==Hud.TitlePage.Load,"Seite Spielstand laden · "+Ui.TitleView);  // ↳ Zeit steht weiter.
            Must(!Ui.Shows("Laden 1")&&Ui.HasAction("Laden 3")&&Ui.HasAction("Neu auf 2")&&Ui.HasAction("Spielstände verwalten"),"Wege je Platz");  // ↳ Jeder Platz bietet seinen nächsten Schritt.
            Must(Ui.RoleOf("Laden 3")==FaceRole.Secondary&&Ui.Faces.Count(f=>f.Hit>=0&&f.Role==FaceRole.Primary)==1,"Laden als Nebenhandlung");  // ↳ „Weiterspielen“ bleibt die einzige Haupthandlung.
            Ui.AuditPremium();Ui.AuditFaces();  // ↳ Trefferflächen im Bild und ohne Überlagerung.
            Hit("Spielstände verwalten");yield return 0;yield return 0;  // ↳ Vorhandenes Fenster der Spielstände.
            Must(Panel=="profiles"&&TitleWaiting,"Verwalten öffnet die Spielstände · "+Panel);  // ↳ Mit Rückweg ins Hauptmenü.
            // Freier Platz: „Hier weiterspielen“ sagt beim Zeigen, was mit beiden Plätzen geschieht (BP-006.04).
            Must(Ui.HasAction("Kopie 2")&&Ui.TipFor("Kopie 2")=="Speichert deinen Hof als Kopie auf Platz 2 und spielt dort weiter. Platz 1 bleibt beim letzten Speicherstand.",  // ↳ Kopie mit Erklärung.
                "Hier weiterspielen erklärt die Kopie · "+Ui.TipFor("Kopie 2"));  // ↳ Nennt den gezeigten Text.
            loaded=false;yield return 0;  // ↳ Platzwahl ohne geöffneten Hof wie nach einem Ladefehler.
            Must(!Ui.Shows("Kopie 2")&&Ui.HasAction("Neues Spiel")&&Ui.Faces.First(f=>f.Id=="Neues Spiel").Bounds.Size.X>Ui.Faces.First(f=>f.Id=="Laden 3").Bounds.Size.X*3,"Ohne geöffneten Hof keine Kopie, Neues Spiel über die ganze Breite");  // ↳ Keine gesperrte Schaltfläche ohne Zweck.
            loaded=true;yield return 0;  // ↳ Der Hof ist wieder geöffnet.
            // Fehlt die Datei des laufenden Hofs, bietet sein Platz nur „Hier weiterspielen“ und legt ihn dort wieder an.
            Store.Delete(Store.PreviewSlot(1));RefreshSlots();yield return 0;  // ↳ Wie nach dem Löschen in einem zweiten Fenster.
            Must(Ui.HasAction("Kopie 1")&&Ui.TipFor("Kopie 1").StartsWith("Die Datei dieses Platzes fehlt.",StringComparison.Ordinal)&&Ui.Faces.Count(f=>f.Id=="Neues Spiel")==1,"Aktiver Platz ohne Datei · "+Ui.TipFor("Kopie 1"));  // ↳ Kein neuer Hof über dem laufenden, nur Platz 2 bietet die Gründung.
            Hit("Kopie 1");yield return 0;yield return 0;  // ↳ Hof wieder auf Platz 1 anlegen.
            Must(Slot==1&&Store.Exists(1)&&Store.Load(1).S.Seed==first&&Panel=="profiles","Laufender Hof wieder auf Platz 1 · "+Panel);  // ↳ Derselbe Hof, das Fenster bleibt offen.
            KeyPress(Key.Escape);yield return 0;yield return 0;  // ↳ Fenster mit Esc schließen.
            Must(Panel=="title"&&Ui.TitleView==Hud.TitlePage.Load&&!TitleWaiting,"Esc führt aus den Spielständen ins Hauptmenü · "+Panel);  // ↳ Die Seite bleibt offen.
            Hit("Laden 3");yield return 0;yield return 0;  // ↳ Zweiten Hof laden.
            Must(Slot==3&&Panel==""&&!Frozen&&V.S.Seed==other.S.Seed,$"Laden aus dem Hauptmenü · Platz {Slot} · {Panel}");  // ↳ Das Spiel läuft mit dem geladenen Hof.
            var kept=Store.Load(1);  // ↳ Vorher geöffneter Hof aus der Datei.
            Must(kept.S.Seed==first&&kept.F.Day==day&&Store.Exists(3)&&!Store.Exists(2),"Platz 1 gesichert, Platz 2 frei");  // ↳ Nichts geht verloren, nichts wird angelegt.
            // Neues Spiel: nur der freie Platz, die Gründung nutzt das vorhandene Formular.
            ShowTitle();yield return 0;yield return 0;  // ↳ Titelbild zum geladenen Hof.
            Must(Ui.TitleView==Hud.TitlePage.Menu,"Titelbild beginnt nach dem Laden bei der Spalte · "+Ui.TitleView);  // ↳ Keine alte Seite.
            Hit("Neues Spiel");yield return 0;yield return 0;  // ↳ Seite öffnen.
            Must(Ui.TitleView==Hud.TitlePage.New&&Ui.RoleOf("Neues Spiel 2")==FaceRole.Primary&&!Ui.Shows("Neues Spiel 1")&&!Ui.Shows("Neues Spiel 3"),"Nur der freie Platz");  // ↳ Belegte Plätze bieten keine Gründung.
            Ui.AuditPremium();Ui.AuditFaces();  // ↳ Trefferflächen im Bild und ohne Überlagerung.
            Hit("Neues Spiel 2");yield return 0;yield return 0;  // ↳ Gründung auf Platz 2.
            Must(Panel=="profiles"&&Creating&&PendingSlot==2&&Field.Visible,"Gründung auf Platz 2 · "+Panel);  // ↳ Formular mit Name und Welt-Seed.
            Field.Text="Mira";Seed.Text="263";yield return 0;  // ↳ Name und Welt-Seed eintragen.
            Hit("Spiel starten");yield return 0;yield return 0;  // ↳ Hof gründen.
            Must(Slot==2&&Panel==""&&V.S.Seed==263&&Store.Load(1).S.Seed==first&&Store.Load(3).S.Seed==other.S.Seed,"Neuer Hof im Spiel, andere Plätze unverändert · "+Panel);  // ↳ Neuer Hof ohne Rückweg ins Titelbild.
            ShowTitle();yield return 0;yield return 0;Hit("Neues Spiel");yield return 0;yield return 0;  // ↳ Alle drei Plätze belegt.
            Must(!Ui.Shows("Neues Spiel 1")&&!Ui.Shows("Neues Spiel 2")&&!Ui.Shows("Neues Spiel 3")&&Ui.HasAction("Spielstände verwalten"),"Volle Plätze ohne Gründung");  // ↳ Kein Weg zum Überschreiben.
            Ui.AuditFaces();  // ↳ Hinweis statt Schaltflächen ohne Überlagerung.
            // Einstellungen: dieselben Werte wie in den Fenstern für Ton und Grafik.
            Hit("Einstellungen");yield return 0;yield return 0;  // ↳ Seite öffnen.
            Ui.Widget<HSlider>("title.all").Value=60;yield return 0;  // ↳ Gesamtlautstärke verschieben.
            Must(Audio.Mix.All==60,"Gesamtlautstärke aus dem Hauptmenü · "+Audio.Mix.All);  // ↳ Wert übernommen.
            Ui.Widget<CheckButton>("title.tunes").ButtonPressed=false;yield return 0;  // ↳ Musik ausschalten.
            Must(!Audio.Mix.Tunes,"Musik aus dem Hauptmenü ausgeschaltet");  // ↳ Schalter übernommen.
            Hit("Stufe 0");yield return 0;Must(Graphics.Profile==0,"Grafikstufe Niedrig");  // ↳ Stufe wie im Grafikfenster.
            Hit("Stufe 2");yield return 0;  // ↳ Zweite Stufe wählen.
            Must(Graphics.Profile==2&&Ui.FaceOf("Stufe 2").Mode.HasFlag(FaceMode.Selected),"Grafikstufe Hoch ausgewählt");  // ↳ Auswahl sichtbar.
            Ui.AuditPremium();Ui.AuditFaces();  // ↳ Regler, Schalter und Stufen ohne Überlagerung.
            // Rückwege: Fenster aus dem Hauptmenü führen dorthin zurück, die Seite bleibt offen.
            Hit("Grafik und Leistung");yield return 0;yield return 0;  // ↳ Grafikfenster.
            Must(Panel=="graphics"&&TitleWaiting,"Grafikfenster aus dem Hauptmenü · "+Panel);  // ↳ Mit Rückweg.
            Hit("Zurück zum Spiel");yield return 0;yield return 0;  // ↳ Haupthandlung des Grafikfensters, hier „Zurück zum Hauptmenü“.
            Must(Panel=="title"&&Ui.TitleView==Hud.TitlePage.Settings,"Grafikfenster führt ins Hauptmenü zurück · "+Panel);  // ↳ Einstellungsseite wieder offen.
            Hit("Ton und Musik");yield return 0;yield return 0;  // ↳ Tonfenster.
            Must(Panel=="options"&&Ui.HasAction("Standardwerte"),"Tonfenster aus dem Hauptmenü · "+Panel);  // ↳ Alle fünf Regler dort.
            Hit("Zurück");yield return 0;yield return 0;  // ↳ Zurück aus dem Tonfenster.
            Must(Panel=="title","Zurück aus dem Tonfenster ins Hauptmenü · "+Panel);  // ↳ Nicht ins Spielmenü.
            Hit("Bedienung und Darstellung");yield return 0;yield return 0;  // ↳ Fenster der Bedienung.
            Must(Panel=="desk"&&!Ui.KeysOpen,"Bedienung aus dem Hauptmenü · "+Panel);  // ↳ Ohne Tastenübersicht.
            Hit("Speichern und schließen");yield return 0;yield return 0;  // ↳ Haupthandlung der Bedienung.
            Must(Panel=="title","Bedienung führt ins Hauptmenü zurück · "+Panel);  // ↳ Rückweg.
            Hit("Ton und Musik");yield return 0;yield return 0;Hit("Weiterspielen");yield return 0;yield return 0;  // ↳ Weiterspielen im Tonfenster.
            Must(Panel==""&&!Frozen&&!TitleWaiting,"Weiterspielen im Tonfenster führt ins Spiel · "+Panel);  // ↳ Kein Umweg über das Titelbild.
            Open("graphics");yield return 0;Hit("Zurück zum Spiel");yield return 0;  // ↳ Grafikfenster aus dem Spiel.
            Must(Panel=="","Grafikfenster im Spiel schließt wie bisher · "+Panel);  // ↳ Unverändertes Verhalten im Spiel.
            Must(Ui.FaceIssues.Count==issues,"Bedienregeln · "+string.Join(" | ",Ui.FaceIssues.Skip(issues)));  // ↳ Keine neuen Befunde.
            GD.Print("OK HAUPTMENÜ · Laden sichert Platz 1 und lädt Platz 3 · Neues Spiel nur auf freiem Platz, volle Plätze ohne Überschreiben · Hier weiterspielen erklärt die Kopie, entfällt ohne geöffneten Hof und legt die fehlende Datei des laufenden Hofs wieder an · Lautstärke, Musik und Grafikstufe wie in den Fenstern · Ton, Grafik, Bedienung und Spielstände führen ins Hauptmenü zurück · Weiterspielen im Tonfenster ins Spiel");  // ↳ Meldet die bestandene Probe samt Kopie auf freie Plätze und Wiederanlage des laufenden Hofs.
        }finally{  // ↳ Zustand der übrigen Proben.
            Store=primary;Slot=slot;Sound=sound;mix.All=heard.All;mix.Music=heard.Music;mix.Tunes=heard.Tunes;Audio.ApplyMix();  // ↳ Speicher, Platz und Ton zurück.
            Audio.UpdateSound(V,.3f,true,Sound);  // ↳ Lässt die Sperre nach dem Hörbeispiel ablaufen. Im Prüflauf vergeht Tonzeit nur auf Aufruf, sonst bliebe das erste Hörbeispiel der Tonprobe stumm.
            Graphics.Preset(profile);for(int i=0;i<picture.Length;i++)Graphics.Select(i,picture[i]);ApplyGraphics();  // ↳ Grafikprofil mit Einzelwerten zurück.
        }  // ↳ Ende der Rückstellung
    }  // ↳ Ende von MainMenuChecks

    // Tastenbelegung als Übersicht (BP-105.07): aus dem Hauptmenü und aus der Bedienung erreichbar, alle belegbaren
    // Tasten in zwei Spalten. Eine belegte Taste nennt ihre Funktion, R und nicht belegbare Tasten nennen den Grund,
    // Esc und ein zweiter Klick brechen ab. „Standardtasten“ setzt nur die Tasten zurück.
    IEnumerable<int> KeyChecks(){  // ↳ Liefert die Bildschritte der Probe.
        phase="Tastenbelegung";int issues=Ui.FaceIssues.Count;var desk=Desk;  // ↳ Befunde und Bedienprofil vor der Probe.
        Desk=new(){Size=92,Text=110};LoadWorld(Example());World.MorningView(V);yield return 0;  // ↳ Profil mit eigenen Werten, die erhalten bleiben müssen.
        ShowTitle();yield return 0;yield return 0;  // ↳ Titelbild wie beim Programmstart.
        Hit("Einstellungen");yield return 0;Hit("Tastenbelegung");yield return 0;yield return 0;  // ↳ Weg aus dem Hauptmenü.
        Must(Panel=="desk"&&Ui.KeysOpen&&TitleWaiting,"Übersicht aus dem Hauptmenü · "+Panel);  // ↳ Mit Rückweg.
        var missing=Bindings.Where(b=>!Ui.HasAction("Taste "+b.Id)).Select(b=>b.Id).ToArray();  // ↳ Funktionen ohne Zeile.
        Must(missing.Length==0,"Alle Tasten in der Übersicht · "+string.Join(", ",missing));  // ↳ Jede belegbare Funktion hat eine Zeile.
        Must(Ui.Locked("Standardtasten")&&Ui.RoleOf("Tasten schließen")==FaceRole.Primary,"Standardtasten ohne Abweichung gesperrt");  // ↳ Nur eine Haupthandlung.
        Ui.AuditPremium();Ui.AuditFaces();  // ↳ Alle Zeilen im Bild und ohne Überlagerung.
        Hit("Taste find");yield return 0;  // ↳ Zeile „Hof durchsuchen“ wählen.
        Must(Listening&&Bindings[Mapping].Id=="find"&&Ui.FaceOf("Taste find").Mode.HasFlag(FaceMode.Selected),"Zeile wartet auf die Taste");  // ↳ Sichtbar ausgewählt.
        KeyPress(Key.W);yield return 0;  // ↳ Taste von „Kamera vor“.
        Must(Listening&&BindingHelp=="Belegt mit „Kamera vor“. Wähle eine andere Taste.","Belegte Taste nennt die Funktion · "+BindingHelp);  // ↳ Grund mit Funktion.
        KeyPress(Key.R);yield return 0;  // ↳ Feste Drehtaste.
        Must(Listening&&BindingHelp=="R dreht beim Bauen und bleibt frei.","R bleibt frei · "+BindingHelp);  // ↳ Grund für R.
        KeyPress(Key.Key1);yield return 0;  // ↳ Ziffern sind nicht belegbar.
        Must(Listening&&BindingHelp=="Diese Taste ist nicht belegbar.","Nicht belegbare Taste · "+BindingHelp);  // ↳ Grund für andere Tasten.
        KeyPress(Key.P);yield return 0;  // ↳ Freie Taste.
        Must(!Listening&&Shortcut("find")==Key.P&&BindingHelp=="Gespeichert"&&Ui.HasAction("Standardtasten"),"Neue Taste übernommen");  // ↳ Übernommen, Zurücksetzen jetzt möglich.
        Must(Ui.Shows("Taste find"),"Zeile mit neuer Taste");  // ↳ Die Zeile bleibt sichtbar.
        Hit("Taste cw");yield return 0;KeyPress(Key.Escape);yield return 0;  // ↳ Warten mit Esc beenden.
        Must(!Listening&&Panel=="desk"&&Ui.KeysOpen&&Shortcut("cw")==Key.E&&BindingHelp=="Abgebrochen","Esc bricht ab · "+Panel);  // ↳ Fenster bleibt offen, Taste unverändert.
        Hit("Taste up");yield return 0;Hit("Taste up");yield return 0;  // ↳ Zweiter Klick auf dieselbe Zeile.
        Must(!Listening,"Zweiter Klick bricht ab");  // ↳ Kein Warten mehr.
        Hit("Standardtasten");yield return 0;  // ↳ Alle Tasten zurück.
        Must(Shortcut("find")==Key.L&&Desk.Keys.Count==0&&Desk.Size==92&&Desk.Text==110&&Ui.Locked("Standardtasten"),"Standardtasten setzen nur die Tasten zurück");  // ↳ Fenster und Schrift bleiben.
        Hit("Zurück zur Bedienung");yield return 0;  // ↳ Zurück zum Fenster „Bedienung“.
        Must(Panel=="desk"&&!Ui.KeysOpen&&Ui.HasAction("Alle Tasten")&&Ui.HasAction("Taste ändern"),"Zurück zur Bedienung");  // ↳ Bisherige Auswahlliste bleibt.
        Ui.AuditFaces();  // ↳ Verweis neben der Überschrift ohne Überlagerung.
        Hit("Alle Tasten");yield return 0;  // ↳ Weg aus der Bedienung.
        Must(Ui.KeysOpen,"Alle Tasten aus der Bedienung");  // ↳ Übersicht offen.
        Hit("Tasten schließen");yield return 0;yield return 0;  // ↳ Haupthandlung der Übersicht.
        Must(Panel=="title","Schließen führt ins Hauptmenü zurück · "+Panel);  // ↳ Rückweg.
        PlayOn();yield return 0;KeyPress(Key.F4);yield return 0;  // ↳ Im Spiel öffnet F4 die Bedienung.
        Must(Panel=="desk"&&!Ui.KeysOpen,"F4 öffnet die Bedienung wie bisher · "+Panel);  // ↳ Ohne Übersicht.
        // Hilfe und Hinweise nennen die belegten Tasten. Bisher standen dort immer W, A, S, D, Y, X, H, F und Tab (BP-105.07).
        Must(Hud.KeyName(Key.Home)=="Pos1"&&Hud.KeyName(Key.End)=="Ende"&&Hud.KeyName(Key.Pageup)=="Bild↑","Tastennamen auf Deutsch");  // ↳ Pos1 und Ende wie Bild↑ in Übersicht und Hinweisen.
        foreach(var id in Explanation.KeyIds)Must(Hud.KeyName(Bindings.Single(b=>b.Id==id).Default)==Explanation.Keyed("{"+id+"}"),"Standardtaste im Wegweiser · "+id);  // ↳ Kern und Tastenübersicht nennen dieselben Standardtasten.
        Hit("Alle Tasten");yield return 0;  // ↳ Übersicht im Spiel.
        Hit("Taste up");yield return 0;KeyPress(Key.O);yield return 0;Hit("Taste ego");yield return 0;KeyPress(Key.P);yield return 0;  // ↳ „Kamera vor“ auf O, Ego-Ansicht auf P.
        var ego=Explanation.All["ego"];string[] rows=Ui.GameHelp();  // ↳ Anleitung der Ego-Ansicht und Spielhilfe.
        Must(Shortcut("up")==Key.O&&Shortcut("ego")==Key.P&&ego.Steps.StartsWith("O geht in Blickrichtung, S zurück, A und D zur Seite.")&&ego.Steps.Contains(" P oder Kamera → Ego-Ansicht ")&&  // ↳ Anleitung mit den neuen Tasten.
            V.Possibilities().Single(e=>e.Key=="ego").Detail.StartsWith("Gehe mit O, A, S und D ")&&rows.Contains("OASD verschiebt, Rad zoomt. C öffnet Winkel und Touchpad-Hilfe.")&&  // ↳ Möglichkeiten und Spielhilfe.
            rows.Contains("Q / E drehen, ↑ / ↓ neigen. H zum Hof, F folgen. Auftrag anklicken für Fokus."),"Hilfe nennt die belegten Tasten · "+ego.Steps[..60]+" · "+string.Join(" | ",rows));  // ↳ Unveränderte Tasten bleiben stehen.
        Hit("Tasten schließen");yield return 0;  // ↳ Übersicht im Spiel schließen.
        Must(Panel=="","Im Spiel schließt die Übersicht ins Spiel · "+Panel);  // ↳ Kein Titelbild.
        Desk.EgoMouse=false;KeyPress(Key.P);yield return 0;  // ↳ Ohne Mausblick über die neue Taste in die Ego-Ansicht.
        Must(World.Ego&&Note=="Ego-Ansicht · O, A, S und D gehen, P führt zurück.","Meldung nennt die belegten Tasten · "+Note);  // ↳ Die Meldung beim Wechsel.
        KeyPress(Key.P);yield return 0;Must(!World.Ego,"Neue Taste führt zurück");  // ↳ Zurück in die Hofansicht.
        Desk=desk;  // ↳ Bedienprofil zurück.
        Must(Explanation.All["ego"].Steps.StartsWith("W geht in Blickrichtung")&&Ui.GameHelp().Contains("WASD verschiebt, Rad zoomt. C öffnet Winkel und Touchpad-Hilfe."),"Standardtasten nach dem Zurücksetzen");  // ↳ Mit dem alten Profil wieder W, A, S und D.
        Must(Ui.FaceIssues.Count==issues,"Bedienregeln · "+string.Join(" | ",Ui.FaceIssues.Skip(issues)));  // ↳ Keine neuen Befunde.
        GD.Print($"OK TASTENBELEGUNG · {Bindings.Length} Tasten in zwei Spalten · aus Hauptmenü und Bedienung · belegte Taste nennt „Kamera vor“, R und Ziffern mit Grund · Esc und zweiter Klick brechen ab · Standardtasten lassen Fenster und Schrift unverändert · Anleitung, Möglichkeiten, Spielhilfe und Meldung der Ego-Ansicht nennen die belegten Tasten");  // ↳ Meldet die bestandene Probe.
    }  // ↳ Ende von KeyChecks
}  // ↳ Ende von Main
