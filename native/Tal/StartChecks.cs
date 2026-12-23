using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    // Für Spielproben: Sperrgrund oder Kurzinfo einer Schaltfläche im letzten Bild.
    internal int GoalSeedBed=>seedArea;  // ↳ Liest in der Bedienprobe die tatsächliche Flächenauswahl des Saatfensters.
    internal string TipFor(string label)=>hints.LastOrDefault(h=>h.label==label).tip??"";  // ↳ TipFor liefert hints.LastOrDefault… oder ersatzweise ""
    internal string FocusName=>HasCursor&&cursor<hits.Count?hits[cursor].label:"";  // ↳ Liest für die Tastaturprobe den aktiven Handgriff aus.
    internal string BlockName=>reasonIndex>=0?hints.Where(t=>!t.allowed).ElementAtOrDefault(reasonIndex).label??"":"";  // ↳ Liest den tatsächlich markierten Sperrgrund aus.
    internal bool Locked(string label)=>hints.Any(h=>h.label==label&&!h.allowed);  // ↳ Locked liefert ob es einen Treffer in hints gibt
    internal Bulletin? Shown=>announcement;  // ↳ Shown liefert announcement
    internal string CardPath=>announcement?.Path??"";  // ↳ CardPath liefert announcement?.Path oder ersatzweise ""
}  // ↳ Ende von Hud

public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    // Klick in die Welt wie mit der Maus. Ein verdecktes Ziel gilt als Fehler.
    void Tap(Vector2 p){  // ↳ Definiert die Aktion Tap
        QaInput=true;  // ↳ Setzt QaInput auf true
        Must(!Ui.Covered(p),"Ziel in der Welt verdeckt "+p);  // ↳ Prüft !Ui.Covered(p)
        _Input(new InputEventMouseButton{Position=p,ButtonIndex=MouseButton.Left,Pressed=true});  // ↳ Ruft _Input auf
        _Input(new InputEventMouseButton{Position=p,ButtonIndex=MouseButton.Left,Pressed=false});  // ↳ Ruft _Input auf
        QaInput=false;  // ↳ Setzt QaInput auf false
    }  // ↳ Ende von Tap
    // Die Zeit vergeht wie im Spiel, mit Meldungen, Morgengruß und Beobachtung des Hofs.
    void PassTime(){  // ↳ Definiert die Aktion PassTime
        for(int i=0;i<20000&&(V.Busy||V.Resting);i++)Simulate(.1f);  // ↳ Wiederholt den Schritt, solange i<20000&&(V.Busy||V.Resting)
        Must(!V.Busy&&!V.Resting,"Arbeit hängt");  // ↳ Prüft „Arbeit hängt“
    }  // ↳ Ende von PassTime
    Vector2 OnScreen(Vector3 place)=>World.Eye.UnprojectPosition(World.OnGround(place));  // ↳ OnScreen liefert World.Eye.UnprojectPosition(World.OnGround…

    IEnumerable<int> MeadowFocusChecks(){  // ↳ Verfolgt die Tastaturwahl bei wechselnden Sperren im Lernweg und an einer Kultur.
        var saved=Desk;var window=GetWindow();var area=window.ContentScaleSize;var aspect=window.ContentScaleAspect;  // ↳ Bewahrt das bisherige Profil und die logische Anzeigefläche.
        bool dummy=DisplayServer.GetName()=="headless";  // ↳ Eine logische Probe zählt nicht als gerendertes Fenster.
        if(dummy){  // ↳ Das quadratische Hilfsfenster würde den engen unteren Rand nicht abbilden.
            window.ContentScaleSize=new(1600,900);window.ContentScaleAspect=Window.ContentScaleAspectEnum.Keep;yield return 0;yield return 0;  // ↳ Prüft die verfügbare Höhe des normalen Hofbilds.
        }else if(RequestedFormat() is {} format)foreach(int frame in UseFormat(format))yield return frame;  // ↳ Kontrolliert im Grafiklauf die tatsächlich erreichte Fenstergröße.
        var prior=Ui.FaceIssues.ToHashSet();int targets=0;  // ↳ Zählt nur neu hinzugekommene Befunde.
        Desk=new(){HudSize=100,Size=113,Text=120,Still=true,Contrast=true,CompactNav=true,ColourAssist=true};  // ↳ Kombiniert große Fenster und Schrift mit hohem Kontrast und Farbzeichen.
        Desk.Keys["find"]=(long)Key.P;  // ↳ Eine alternative Suchtaste deckt unerwünschte Weltbefehle in Textfeldern auf.
        LoadWorld(Valley.Create(263));Open("");Paused=true;yield return 0;yield return 0;  // ↳ Beginnt vor der ersten Bestellung auf einem eigenen Prüfhof.
        void SelectControl(string label){  // ↳ Benutzt ausschließlich die echten Eingabewege für den Tastaturfokus.
            Ui.ClearCursor();KeyPress(Key.F6);  // ↳ Beginnt vorne in der Tabulatorfolge.
            for(int i=0;i<Ui.Faces.Count&&Ui.FocusName!=label;i++)KeyPress(Key.Tab);  // ↳ Sucht höchstens einmal durch die gesamte sichtbare Ansicht.
            Must(Ui.FocusName==label,"Nicht über Tab erreichbar · "+label);  // ↳ Kein direkter Zugriff darf einen unerreichbaren Knopf verdecken.
        }  // ↳ Ende der Tastaturwahl.
        Hit("Einstieg zeigen");yield return 0;Hit("Beete");yield return 0;  // ↳ Aktiviert den Lernweg und die Beetzeichnung.
        Hit("Meterpinsel");yield return 0;  // ↳ Prüft die fremde Auswahl wie bisher mit einem ganzen Bodenmeter.
        World.Focus(new(13,0,1),20);World.Yaw=.62f;World.Pitch=.87f;World.Camera(V,0,true);yield return 0;  // ↳ Zeigt fremden Grund mit gedrehter Kamera.
        Plot(14,0);yield return 0;yield return 0;targets+=Ui.AuditFaces();Shot("fokus-wiese");  // ↳ Prüft den Rückweg direkt über der Werkzeugleiste.
        void CheckBubble(){  // ↳ Der goldene Lernhinweis ist selbst keine Taste und entgeht dadurch der üblichen Trefferprüfung.
            Must(Ui.ControlBubble.HasArea()&&!Ui.Faces.Any(f=>f.Hit>=0&&Ui.ControlBubble.Intersects(f.Bounds)),"Lernhinweis frei über der Werkzeugleiste · "+Ui.Pointer.Label);  // ↳ Auch die Kürzel über den Werkzeugen müssen sichtbar bleiben.
        }  // ↳ Ende der Sichtprüfung.
        CheckBubble();  // ↳ Der Hinweis zur Wiese kann sonst das Kürzel für Handel verdecken.
        for(int i=0;i<Ui.Faces.Count&&Ui.BlockName!="Beete anlegen";i++)KeyPress(Key.F8);  // ↳ Durchläuft die Sperren des fertigen Entwurfs.
        yield return 0;Must(Ui.BlockName=="Beete anlegen"&&Ui.ShowingReason,"F8 erklärt die fremde Auswahl");  // ↳ Der Grund bleibt vor dem nächsten Klick sichtbar.
        KeyPress(Key.Enter);yield return 0;Must(Ui.Explaining&&Ui.GuideTopic=="garden","Hilfe zum gesperrten Beet");  // ↳ Eingabe öffnet die Erklärung und bucht nichts.
        KeyPress(Key.Escape);yield return 0;Must(!Ui.Explaining&&Draft!=null&&!V.Busy,"Esc verlässt nur die Hilfe");  // ↳ Der Entwurf bleibt nach der Erklärung erhalten.
        SelectControl("Zur Wiese");yield return 0;targets+=Ui.AuditFaces();  // ↳ Misst die Schaltfläche beim Tastaturfokus.
        KeyPress(Key.Escape);yield return 0;Must(Draft!=null&&!Ui.HasCursor&&Tool=="hoe","Esc löst nur den Fokus");  // ↳ Ein erster Abbruch löscht die Zeichnung nicht.
        SelectControl("Zur Wiese");KeyPress(Key.Enter);yield return 0;yield return 0;  // ↳ Löst die Zeichnung erst nach bewusster Bestätigung.
        Must(Draft==null&&Ui.Pointer.Kind==Hud.AimKind.Meadow&&Ui.PointerBounds.HasArea()&&!V.Busy&&Mathf.IsEqualApprox(World.Yaw,.62f),"Freie Wiese bei gleicher Blickrichtung");  // ↳ Die Kamera behält den gewählten Winkel bei.
        Tap(Ui.PointerBounds.GetCenter());yield return 0;yield return 0;targets+=Ui.AuditFaces();  // ↳ Prüft auch die jetzt verfügbare Bestätigung gegen die Werkzeugleiste.
        CheckBubble();  // ↳ Auch die Bestätigung des ersten freien Beets braucht ihren eigenen Platz.
        Must(BedPreview is {Ready.Count:1,Skipped.Count:0},"Freier Entwurf nach der Rückkehr");  // ↳ Das gezeigte Ziel lässt sich wirklich auswählen.
        KeyPress(Key.Escape);yield return 0;Must(Draft==null&&Panel=="garden"&&!V.Busy,"Esc löst nur den Entwurf");  // ↳ Die aktuelle Werkzeugwahl bleibt erhalten.
        KeyPress(Key.Escape);yield return 0;Must(Panel==""&&Tool=="look","Esc beendet das Werkzeug");  // ↳ Erst ein weiterer Tastendruck schließt das Fenster.
        V.F.Money=600;  // ↳ Deckt den Aufbau der Mischkultur ab.
        Must(V.PrepareBeds([new(0,0),new(3,3)],PlotStyle.Oval).Ok,"Rundbeet");Drain();  // ↳ Legt einen zusammenhängenden Umriss an.
        Must(V.SplitBed(V.S.Sites.Single(b=>b.Kind=="bed").Id,false,2).Ok,"Bereiche für die Pflege");  // ↳ Beide Kulturen erhalten eine eigene Auswahl.
        var left=V.At(new(0,1))!;var right=V.At(new(3,1))!;  // ↳ Hält die Ziele während der Fensterwechsel fest.
        Must(V.Order("sow",left.At,"radish").Ok,"Aussaat");Drain();  // ↳ Die linke Seite benötigt Pflege.
        var tile=V.F.Find(left.Id)!;V.History(tile)!.Insects=70;V.F.Items["compost"]=1;  // ↳ Düngen und Pflegen stehen unmittelbar nebeneinander zur Wahl.
        Inspect(left.Id,false);yield return 0;yield return 0;targets+=Ui.AuditFaces();Shot("fokus-pflege");  // ↳ Erfasst das Fenster in der Ausgangslage.
        SelectControl("Beet düngen");yield return 0;  // ↳ Der Fokus steht auf der letzten Kompostportion.
        V.F.Items["compost"]=0;yield return 0;yield return 0;  // ↳ Der Vorrat entfällt zwischen Auswahl und Eingabe.
        Must(!Ui.HasCursor&&Ui.BlockName=="Beet düngen"&&Ui.ShowingReason,"Vorratsverlust erklärt die gewählte Aktion");  // ↳ Die nachrückende Pflege darf den Fokus nicht erben.
        KeyPress(Key.Enter);yield return 0;  // ↳ Bestätigt bei gesperrter Wahl ausschließlich die Erklärung.
        Must(Ui.Explaining&&Ui.GuideTopic=="feed"&&!V.Busy&&V.History(tile)!.Insects==70&&UprootTarget==0,"Kein Pflegeauftrag durch nachrückende Aktion");  // ↳ Das trockene Beet darf die Komposthilfe nicht zur Gießhilfe umlenken.
        KeyPress(Key.Escape);yield return 0;Must(Panel=="info"&&Target?.Id==left.Id&&!Ui.Explaining,"Beetauswahl nach der Sperre");  // ↳ Die Hilfe schließt vor der Karte.
        KeyPress(Key.K,true);yield return 0;  // ↳ Öffnet die Wissenssuche über dem Beet.
        var search=Ui.Widget<LineEdit>("knowledge.find");search.GrabFocus();yield return 0;  // ↳ Die Texteingabe besitzt jetzt den Fokus.
        KeyPress(Key.P);KeyPress(Key.H);KeyPress(Key.Space);yield return 0;  // ↳ Simuliert Suche, Hofkamera und Pause im Textfeld.
        Must(Ui.Explaining&&Panel=="info"&&Target?.Id==left.Id&&Paused,"Keine Welttasten im Suchfeld");  // ↳ Fenster und Spieltempo bleiben unverändert.
        KeyPress(Key.Escape);yield return 0;Must(!Ui.Explaining&&Panel=="info"&&Shortcut("find")==Key.P,"Eigene Tastenbelegung");  // ↳ Schließt ausschließlich die Wissenssuche.
        KeyPress(Key.P);yield return 0;Must(Panel=="find","Alternative Suchtaste nach dem Fensterwechsel");  // ↳ Außerhalb des Textfelds reagiert die persönliche Taste.
        Inspect(left.Id,false);yield return 0;  // ↳ Kehrt zum unveränderten Pflegeziel zurück.
        SelectControl("Pflanzen pflegen");yield return 0;  // ↳ Wählt die gewünschte Arbeit ausdrücklich aus.
        V.F.Items["compost"]=1;yield return 0;Must(Ui.FocusName=="Pflanzen pflegen","Nachschub erhält die Wahl");  // ↳ Die erneut freie Düngung verschiebt den Listenplatz der Pflege.
        KeyPress(Key.Enter);yield return 0;Drain();yield return 0;  // ↳ Führt ausschließlich die ausgewählte Pflege aus.
        Must(V.History(tile)!.Insects==7&&V.F.Items["compost"]==1&&!tile.Feed,"Gezielte Einzelpflege über die Tastatur");  // ↳ Der Vorrat und die Düngung bleiben unverändert.
        Hit("Standort");yield return 0;Hit("Natur Pflanzenverlauf");yield return 0;  // ↳ Auch mit aktivem Lernweg sind die Reiter erreichbar.
        targets+=Ui.AuditFaces();Shot("fokus-verlauf");  // ↳ Prüft die Kopfzeile und das Hinweisband.
        Open("");yield return 0;Context(left,GetViewport().GetVisibleRect().Size*.5f);yield return 0;  // ↳ Öffnet die Handgriffe am selben Objekt.
        targets+=Ui.AuditFaces();KeyPress(Key.Escape);yield return 0;  // ↳ Prüft und schließt das Kontextmenü.
        Must(Panel==""&&!V.Busy,"Kontext ohne Auftrag verlassen");  // ↳ Die Pflege darf sich nicht wiederholen.
        Must(V.Buy("pea",4).Ok&&V.Order("sow",right.At,"pea").Ok,"Erbsen für hohe Karte");Drain();  // ↳ Das zweite Beet bietet zusätzlich die Zucht an.
        Inspect(right.Id,false);yield return 0;yield return 0;targets+=Ui.AuditFaces();  // ↳ Prüft die letzte Zeile der hohen Pflanzenkarte.
        Inspect(left.Id,false);yield return 0;  // ↳ Vergleicht am selben Radieschen die Unterstützungsstufen.
        foreach(var level in Enum.GetValues<HelpLevel>()){  // ↳ Hält Schrift und Kontrast für alle vier Stufen gleich.
            V.ConfigureGuide(V.HelpState with{Level=level});yield return 0;targets+=Ui.AuditFaces();  // ↳ Vermisst die sichtbaren Ziele der gewählten Einstellung.
            SelectControl("Pflanzen pflegen");yield return 0;KeyPress(Key.Escape);yield return 0;  // ↳ Die Tastaturwahl bleibt auch ohne automatische Hinweise erreichbar.
            Must(!Ui.HasCursor&&Target?.Id==left.Id&&!V.Busy,"Fokus lösen bei "+level);  // ↳ Keine Stufe darf eine Behandlung ohne Eingabe erteilen.
        }  // ↳ Ende des Stufenvergleichs.
        var found=Ui.FaceIssues.Except(prior).ToArray();Must(found.Length==0,string.Join(" / ",found));  // ↳ Meldet Kürzungen, Kontrastfehler und überlappende Ziele.
        GD.Print($"OK BEETFOKUS 3D · {(dummy?"logisch":window.Size.ToString())} · {GetViewport().GetVisibleRect().Size} · {targets} Ziele · 120 % Schrift, Hochkontrast, Farbzeichen, vier Stufen, F8, Tab, Esc, Vorratswechsel");  // ↳ Trennt die logische Probe vom echten Fenstermaß.
        Desk=saved;Paused=false;  // ↳ Stellt das ursprüngliche Bedienprofil wieder her.
        if(dummy){window.ContentScaleSize=area;window.ContentScaleAspect=aspect;yield return 0;yield return 0;}  // ↳ Gibt die Testfläche an die übrigen Proben zurück.
    }  // ↳ Ende der Format- und Eingabeprobe.

    // Der Qualitätsmaßstab: Ein neuer Spieler erreicht ohne Anleitung von außen den ersten Verkauf.
    // Die Probe klickt im geführten Teil ausschließlich, was das Spiel selbst markiert.
    IEnumerable<int> WorldSeedChecks(){  // ↳ Echte Weltanlage außerhalb der übrigen Testspielstände
        phase="Welt-Seed";  // ↳ Fehler im Eingabeweg ausweisen
        Must(SeedInput.Read("000263") is {Number:263,Error:null}&&SeedInput.Read("0") is {Number:0,Error:null}&&  // ↳ Führende Nullen und Untergrenze beibehalten
            SeedInput.Read("4294967295") is {Number:uint.MaxValue,Error:null},"Zahlenschlüssel einschließlich Obergrenze");  // ↳ Alle 32 Bit bleiben verwendbar
        Must(SeedInput.Read(" Frühlingswiese ") is {Number:1683439629,Error:null}&&  // ↳ Unabhängiger Vergleichswert des zusammengesetzten Umlauts
            SeedInput.Read("FrühlingswiesE").Number==3443249600,"Großschreibung bleibt unterscheidbar");  // ↳ Keine sprachabhängige Umwandlung
        var primary=Store;int slot=Slot;  // ↳ Vorherige Testplätze für die nächsten Proben bewahren
        Store=new(System.IO.Path.Combine(QaDir,"weltseed",Guid.NewGuid().ToString("N")));  // ↳ Auch bei einer Wiederholung nur eigene neue Plätze verwenden
        try{  // ↳ Die Auswahl auch bei einem vorzeitigen Testende zurückstellen
            Slot=1;LoadWorld(Valley.Create(263));Must(Save(false),"Ausgangshof sichern");  // ↳ Einen bestehenden Hof als Gegenprobe behalten
            Store.Create(3,Valley.Create(734));Open("profiles");yield return 0;yield return 0;  // ↳ Den mittleren Speicherplatz frei lassen
            Hit("Neues Spiel");yield return 0;Hit("Bauer");yield return 0;  // ↳ Dieselbe Auswahl wie im Spiel benutzen
            Field.Text="Lenn";  // ↳ Die Namenswahl soll beim Würfeln bestehen bleiben
            foreach(string invalid in new[]{"   ","4294967296","123456789012345","-1",new string('a',129)}){  // ↳ Auch eine unbemerkt gekürzte Eingabe würde den Test verletzen
                Seed.Text=invalid;yield return 0;  // ↳ Vorschau und Schaltfläche neu zeichnen
                Must(Ui.Locked("Spiel starten")&&!Store.Exists(2)&&Slot==1&&V.S.Seed==263,"Ungültiger Schlüssel gesperrt");  // ↳ Kein Platzwechsel vor der Bestätigung
            }  // ↳ Ende der ungültigen Eingaben
            Hit("Neu würfeln");yield return 0;  // ↳ Frische Zufallszahl nur vorschlagen
            Must(uint.TryParse(Seed.Text,out _)&&Field.Text=="Lenn"&&Male&&PendingSlot==2&&!Store.Exists(2),"Zufall bewahrt Profil und Ziel");  // ↳ Keine vorzeitige Weltanlage
            Seed.Text="Fru\u0308hlingswiese";yield return 0;  // ↳ Getrenntes Trema über das echte Eingabefeld
            Must(Ui.HasAction("Spiel starten")&&Ui.WorldSeedPreview=="Zum Nachspielen · 1683439629","Textschlüssel vor Freigabe");  // ↳ Numerische Vorschau auf Gleichheit prüfen
            Hit("Spiel starten");yield return 0;  // ↳ Erst dieser Klick darf den neuen Platz belegen
            var saved=Store.Load(2);var replay=Valley.NewFarm(1683439629,"Lenn",true);  // ↳ Numerischer Schlüssel ohne Eingabetext
            Must(Slot==2&&V.S.Seed==1683439629&&saved.S.Seed==V.S.Seed&&saved.S.Male&&saved.Player.Name=="Lenn"&&  // ↳ Schlüssel und Figur müssen auch nach dem Laden erhalten bleiben
                Store.Load(1).S.Seed==263&&Store.Load(3).S.Seed==734&&saved.S.VillageEdition==2&&  // ↳ Bestehende Spielstände und neue Dorfversion unterscheiden
                saved.Hall.Shift==replay.Hall.Shift&&saved.S.Sites.Select(s=>s.At).SequenceEqual(replay.S.Sites.Select(s=>s.At)),"Zahl wiederholt die gespeicherte Welt");  // ↳ Tatsächliche Bebauung statt nur den Schlüssel vergleichen
            GD.Print("OK WELTSEED · Frühlingswiese → 1683439629 · NFC, Zahlengrenzen, Sperren, Würfeln, Platz 2, Laden und numerische Wiederholung");  // ↳ Nachweis der vollständigen Eingabefolge
        }finally{Store=primary;Slot=slot;}  // ↳ Keine fremden Teststände bearbeiten
    }  // ↳ Ende der Weltanlageprobe

    IEnumerable<int> SeedWeatherChecks(){  // ↳ Prüft beide Wetterregeln über die echte Hofgründung mit demselben Welt-Seed.
        phase="Wetterwahl";var primary=Store;int slot=Slot,scale=Desk.Text;  // ↳ Bewahrt Speicherziel und Schriftgröße der übrigen Proben.
        Store=new(System.IO.Path.Combine(QaDir,"wetterwahl",Guid.NewGuid().ToString("N")));  // ↳ Verwendet drei eigene Testplätze ohne Zugriff auf persönliche Höfe.
        try{  // ↳ Stellt die Einstellungen auch bei abgebrochener Probe wieder her.
            Desk.Text=120;Slot=1;LoadWorld(Valley.Create(263));Must(Save(false),"Ausgangshof sichern");  // ↳ Der alte Hof bleibt im bisherigen Wettermodus.
            const string fixedText="Wetter nach Welt-Seed",freeText="Wetter nach Spielverlauf";  // ↳ Erwartet unterscheidbare Angaben zu den beiden gespeicherten Regeln.
            Open("profiles");yield return 0;yield return 0;  // ↳ Wartet auf die tatsächlichen Speicherplätze.
            Must(!V.S.SeedWeather&&Ui.FarmWeatherText==freeText,"Bisheriges Wetter am Ausgangshof");  // ↳ Eine neue Voreinstellung darf die alte Welt nicht umstellen.
            Hit("Neues Spiel");yield return 0;  // ↳ Öffnet die Gründung vor dem ersten Abbruch.
            var weather=Ui.Widget<CheckButton>("seed.weather");var dice=Ui.ActionArea("Neu würfeln");  // ↳ Ermittelt die realen Bedienflächen im Speicherfenster.
            Must(weather.Visible&&weather.ButtonPressed&&weather.Text==fixedText&&dice.HasArea()&&dice.End.X<=weather.GetGlobalRect().Position.X,  // ↳ Der Schalter startet rechts neben dem Würfelknopf eingeschaltet.
                "Wetterwahl neben dem Würfelknopf");Ui.AuditPremium();  // ↳ Prüft die belegten Flächen bei 120 Prozent Schriftgröße.
            weather.ButtonPressed=false;yield return 0;Hit("Zurück");yield return 0;  // ↳ Verwirft die Änderung vor jeder Gründung.
            Must(!weather.Visible&&!Creating&&Slot==1&&!Store.Exists(2)&&!Store.Exists(3)&&Ui.FarmWeatherText==freeText,"Abbruch ohne neuen Hof");  // ↳ Der Abbruch darf keinen freien Platz belegen.
            Hit("Neues Spiel");yield return 0;  // ↳ Die abgebrochene Einstellung darf nicht als neue Vorgabe dienen.
            Must(weather.Visible&&weather.ButtonPressed&&SeedWeather,"Wetterwahl nach Abbruch wieder eingeschaltet");  // ↳ Prüft sowohl die Anzeige als auch die noch ungespeicherte Wahl.
            int seeded=PendingSlot;Seed.Text="734";yield return 0;Hit("Spiel starten");yield return 0;  // ↳ Übernimmt den vorgeschlagenen Modus auf dem ersten freien Platz.
            Must(Slot==seeded&&V.S.Seed==734&&V.S.SeedWeather&&Store.Load(seeded).S.SeedWeather,"Weltwetter bei der ersten Gründung gespeichert");  // ↳ Schon der unmittelbar angelegte Spielstand muss die Wahl enthalten.
            Open("profiles");yield return 0;Must(Ui.FarmWeatherText==fixedText,"Weltwetter im Profil");  // ↳ Zeigt die tatsächliche Regel des ersten neuen Hofes.
            Hit("Neues Spiel");yield return 0;int variable=PendingSlot;  // ↳ Nutzt den verbliebenen freien Platz für die Gegenprobe.
            weather.ButtonPressed=false;Seed.Text="-1";yield return 0;Hit("Neu würfeln");yield return 0;  // ↳ Der ungültige Schlüssel macht das Ersetzen durch eine neue Zahl eindeutig.
            Must(uint.TryParse(Seed.Text,out _)&&!weather.ButtonPressed&&!SeedWeather&&Ui.HasAction("Spiel starten")&&!Store.Exists(variable),  // ↳ Würfeln verändert die gewählte Wetterregel und den Speicherplatz nicht.
                "Neuer Schlüssel bei weiterhin ausgeschaltetem Weltwetter");  // ↳ Die gültige Zahl erlaubt wieder die Gründung.
            Seed.Text="734";yield return 0;Hit("Spiel starten");yield return 0;  // ↳ Gründet den zweiten Hof mit identischer Zahl und ausgeschalteter Option.
            Must(variable!=seeded&&Slot==variable&&V.S.Seed==734&&!V.S.SeedWeather&&!Store.Load(variable).S.SeedWeather,"Spielverlauf trotz gleicher Zahl");  // ↳ Die Wetterregel ist unabhängig von der Wahl des Welt-Seeds.
            foreach(int target in new[]{seeded,variable}){  // ↳ Wechselt in beide Richtungen durch die sichtbare Platzauswahl.
                Open("profiles");yield return 0;Hit("Jetzt speichern");yield return 0;Hit("Laden "+target);yield return 0;  // ↳ Schreibt die aktuelle Welt und lädt die jeweils andere.
                Must(Slot==target&&V.S.Seed==734&&V.S.SeedWeather==(target==seeded)&&!Store.Recovered,"Wetterregel nach Laden von Platz "+target);  // ↳ Prüft den Hauptstand und schließt das Laden einer Sicherung aus.
                Open("profiles");yield return 0;Ui.AuditPremium();  // ↳ Kontrolliert nach dem Wechsel auch die sichtbare Zuordnung.
                Must(Ui.FarmWeatherText==(target==seeded?fixedText:freeText),"Aktive Wetterregel nach Hofwechsel");  // ↳ Die letzte Gründungswahl darf hier nicht die Anzeige bestimmen.
                Hit("Figur anpassen");yield return 0;Must(!weather.Visible,"Keine Wetteränderung beim Anpassen der Figur");  // ↳ Die Gründungsoption steht einem bestehenden Hof nicht zur Verfügung.
                Hit("Zurück");yield return 0;  // ↳ Verlässt die Profilbearbeitung ohne Änderung.
            }  // ↳ Beide Höfe wurden regulär gespeichert und geladen.
            Must(Store.Load(1).S is {Seed:263,SeedWeather:false},"Ausgangshof unverändert");  // ↳ Kontrolliert zusätzlich den dritten Speicherplatz.
            GD.Print("OK WETTERWAHL 3D · 120 % · Abbruch und Neuöffnung, Würfeln, zwei Höfe mit Seed 734, beide Wetterregeln gespeichert und geladen");  // ↳ Belegt die Bedienung und Speicherung, keine mehrjährige Wetterstatistik.
        }finally{Store=primary;Slot=slot;Desk.Text=scale;}  // ↳ Gibt die Testumgebung an die nächste Probe zurück.
    }  // ↳ Ende der Wetterwahl.
    IEnumerable<int> StartChecks(){  // ↳ Definiert StartChecks mit Rückgabetyp IEnumerable<int>
        if(!Testing)throw new InvalidOperationException("Nur im isolierten Testhof.");  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls !Testing
        foreach(int frame in MeadowFocusChecks())yield return frame;  // ↳ Prüft die Fokuswechsel vor der unabhängigen Lernwegprobe.
        if(OS.GetCmdlineUserArgs().Contains("--tal-fokus"))yield break;  // ↳ Der gesonderte Grafiklauf misst nur die betroffenen Ansichten.
        foreach(var frame in SeedWeatherChecks())yield return frame;  // ↳ Prüft die Gründungsoption getrennt von der vorhandenen Schlüsselprobe.
        foreach(var frame in WorldSeedChecks())yield return frame;  // ↳ Weltanlage vor dem eigentlichen Hofeinstieg prüfen
        foreach(var frame in BrushGuideChecks())yield return frame;  // ↳ Prüft die Korrektur eines Pinselentwurfs auf einem eigenen Hof.
        phase="Einstieg";  // ↳ Setzt phase auf "Einstieg"
        LoadWorld(Valley.Create(263));Open("");yield return 0;yield return 0;  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        var untouched=ValleyStore.Encode(V);  // ↳ Initialisiert untouched mit ValleyStore.Encode(V)
        Must(Ui.HasAction("Einstieg zeigen")&&Ui.HasAction("Einstieg frei")&&Ui.HasAction("Lernwege")&&!Ui.HasAction("Nächster Schritt")&&  // ↳ Prüft „Begrüßung auf dem leeren Hof“
            Ui.Pointer.Kind==Hud.AimKind.None&&Ui.StartLine=="","Begrüßung auf dem leeren Hof");  // ↳ Verknüpft die Teilausdrücke mit ==
        int regions=Ui.AuditPremium();  // ↳ Initialisiert regions mit Ui.AuditPremium()
        Must(untouched.SequenceEqual(ValleyStore.Encode(V)),"Begrüßung verändert den Hof");  // ↳ Prüft „Begrüßung verändert den Hof“

        // Das Wohnhaus nennt den fehlenden Schritt und führt zum Tagesplan.
        Inspect(V.Home.Id,false);yield return 0;yield return 0;  // ↳ Ruft Inspect auf
        Must(Ui.Locked("Haus Verkauf")&&Ui.TipFor("Haus Verkauf").Contains("Ernte zuerst")&&Ui.HasAction("Haus Ausruhen"),"Wohnhaus erklärt den gesperrten Verkauf");  // ↳ Prüft „Wohnhaus erklärt den gesperrten Verkauf“
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
        Hit("Haus Ausruhen");yield return 0;  // ↳ Löst „Haus Ausruhen“ im Test aus
        Must(Panel=="day"&&!V.Resting&&V.F.Day==1,"Ausruhen am Haus öffnet nur den Tagesplan");  // ↳ Prüft „Ausruhen am Haus öffnet nur den Tagesplan“
        Open("");yield return 0;yield return 0;  // ↳ Ruft Open mit "" auf

        // Frei spielen: keine Markierungen, aber der nächste Schritt bleibt lesbar.
        Hit("Einstieg frei");yield return 0;yield return 0;  // ↳ Löst „Einstieg frei“ im Test aus
        Must(V.HelpState.Course==""&&V.Lesson==null&&!Ui.HasAction("Einstieg frei")&&Ui.HasAction("Nächster Schritt")&&Ui.HasAction("Einstieg zeigen")&&  // ↳ Prüft „Frei spielen behält den nächsten Schritt“
            Ui.StartLine==V.NextStep().Title&&Ui.Pointer.Kind==Hud.AimKind.None,"Frei spielen behält den nächsten Schritt");  // ↳ Verknüpft die Teilausdrücke mit ==
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
        var meadow=V.BedSpot() ?? throw new InvalidOperationException("Keine freie Wiese am Haus");  // ↳ Initialisiert meadow mit V.BedSpot() oder ersatzweise throw new InvalidOpe…
        var grass=OnScreen(new(meadow.X+1,0,meadow.Z+1));  // ↳ Initialisiert grass mit OnScreen(new(meadow.X+1,0,meadow.Z+1))
        Hit("Ernten");yield return 0;yield return 0;  // ↳ Löst „Ernten“ im Test aus
        Must(Ui.StartLine=="Lege dein erstes Beet an","Falsches Werkzeug behält den Hinweis");  // ↳ Prüft „Falsches Werkzeug behält den Hinweis“
        Tap(grass);yield return 0;  // ↳ Ruft Tap mit grass auf
        Must(Note.Contains("„Beete“")&&!V.Busy,"Ernten auf der Wiese nennt den Weg");  // ↳ Prüft „Ernten auf der Wiese nennt den Weg“
        Must(News.Any(n=>n is {Kind:BulletinKind.Warning,Read:true}&&n.Text.Contains("„Beete“"))&&News.All(n=>n.Read),"Abgelehnter Klick zählt als ungelesene Meldung");  // ↳ Prüft „Abgelehnter Klick zählt als ungelesene Meldung“
        NoteTime=0;yield return 0;yield return 0;  // ↳ Setzt NoteTime auf 0
        Hit("Nächster Schritt");yield return 0;yield return 0;  // ↳ Löst „Nächster Schritt“ im Test aus
        Must(Tool=="hoe"&&Draft==null&&!V.Busy&&V.F.Money==32&&V.F.Tiles.Count==0,"Der Einstieg wählt nur das Werkzeug");  // ↳ Prüft „Der Einstieg wählt nur das Werkzeug“
        Hit("Meterpinsel");yield return 0;  // ↳ Behält die bisherige Beetgröße für die anschließende Bewässerungsprobe.
        Tap(grass);yield return 0;yield return 0;  // ↳ Ruft Tap mit grass auf
        var freeEye=(World.Target,World.Distance,World.Yaw,World.Pitch);  // ↳ Kamera vor dem ersten Beet ohne Lernweg (BP-136.07).
        Hit("Beete anlegen");yield return 0;  // ↳ Löst „Beete anlegen“ im Test aus
        Must(V.Busy&&V.F.Tiles.Count==0,"Beet bestätigt");  // ↳ Prüft „Beet bestätigt“
        Must(freeEye==(World.Target,World.Distance,World.Yaw,World.Pitch),"Ohne Lernweg bleibt die Kamera beim ersten Beet stehen");  // ↳ Nur der Lernweg fährt heran.
        PassTime();NoteTime=0;yield return 0;yield return 0;  // ↳ Ruft PassTime auf
        Must(V.F.Tiles.Count==1&&Tool=="hoe"&&Ui.StartLine=="Säe auf dem freien Beet aus"&&Ui.HasAction("Nächster Schritt"),"Nach der Arbeit folgt der nächste Hinweis");  // ↳ Prüft „Nach der Arbeit folgt der nächste Hinweis“
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
        var bed=V.F.Tiles[0];  // ↳ Initialisiert bed mit V.F.Tiles[0]
        var soil=OnScreen(WorldView.Locate(V.By(bed.Id)!));  // ↳ Initialisiert soil mit OnScreen(WorldView.Locate(V.By(bed.Id)!))
        Hit("Ernten");yield return 0;yield return 0;  // ↳ Löst „Ernten“ im Test aus
        Tap(soil);yield return 0;  // ↳ Ruft Tap mit soil auf
        Must(Note.Contains("„Saatgut“")&&!V.Busy,"Ernten auf dem leeren Beet nennt die Aussaat");  // ↳ Prüft „Ernten auf dem leeren Beet nennt die Aussaat“
        NoteTime=0;yield return 0;yield return 0;  // ↳ Setzt NoteTime auf 0
        Hit("Nächster Schritt");yield return 0;yield return 0;  // ↳ Löst „Nächster Schritt“ im Test aus
        Must(Panel=="seeds"&&!V.Busy&&bed.Crop=="","Der Einstieg sät nicht selbst");  // ↳ Prüft „Der Einstieg sät nicht selbst“
        var beforeBank=ValleyStore.Encode(V);  // ↳ Initialisiert beforeBank mit ValleyStore.Encode(V)
        Hit("Saatgutbank");yield return 0;yield return 0;  // ↳ Löst „Saatgutbank“ im Test aus
        Must(Panel=="seedbank"&&Valley.SeedCrop(Ui.SeedBankView.Crop),"Saatgutbank aus dem Saatmenü");  // ↳ Prüft „Saatgutbank aus dem Saatmenü“
        int seedTabs=0;  // ↳ Initialisiert seedTabs mit 0
        foreach(string tab in new[]{"Merkmale","Stammbaum","Zuchthistorie","Kreuzen"}){  // ↳ Verarbeitet jedes tab aus new[]{"Merkmale","Stammbaum"…
            Hit("Zucht "+tab);yield return 0;yield return 0;  // ↳ Ruft Hit mit "Zucht "+tab auf
            Must(Ui.SeedBankView.Tab==seedTabs++,"Angezeigte Zuchtseite "+tab);  // ↳ Prüft Ui.SeedBankView.Tab==seedTabs++
            Ui.AuditPremium();  // ↳ Ruft Ui.AuditPremium auf
        }  // ↳ Ende von Schleife über new[]{"Merkmale","Stammbaum"…
        Hit("Zur Aussaat");yield return 0;yield return 0;  // ↳ Löst „Zur Aussaat“ im Test aus
        Must(Panel=="seeds"&&beforeBank.SequenceEqual(ValleyStore.Encode(V)),"Saat ansehen und zurück ohne Buchung");  // ↳ Prüft „Saat ansehen und zurück ohne Buchung“
        GD.Print("OK SAATGUTBANK 3D · Saatmenü, Merkmale, Stammbaum, Historie, Kreuzen und Rückkehr · unveränderter Hof");  // ↳ Gibt "OK SAATGUTBANK 3D · Saatmenü,… aus
        Must(Valley.SeedCrop(Crop)&&Ui.HasAction(Valley.Content.Goods[Crop].Name),"Gewählte Saat bleibt sichtbar");  // ↳ Prüft „Gewählte Saat bleibt sichtbar“
        for(int page=0;page<CropsList.Length&&!Ui.HasAction("Radieschen")&&Ui.HasAction("Saat zurück");page++){  // ↳ Wiederholt den Schritt, solange page<CropsList.Length&&!Ui.HasAction…
            Hit("Saat zurück");yield return 0;yield return 0;  // ↳ Löst „Saat zurück“ im Test aus
        }  // ↳ Ende von Zählschleife
        string tip=Ui.TipFor("Radieschen");  // ↳ Initialisiert tip mit Ui.TipFor("Radieschen")
        Must(tip.Contains("reif nach 2 Nächten")&&tip.Contains("Bodenfeuchte")&&tip.Contains("Saatportionen frei"),"Kurzinfo der Saatzeile · "+tip);  // ↳ Prüft tip.Contains("reif nach 2…
        Hit("Radieschen");yield return 0;yield return 0;  // ↳ Löst „Radieschen“ im Test aus
        Tap(soil);yield return 0;  // ↳ Ruft Tap mit soil auf
        Must(V.Busy,"Aussaat");  // ↳ Prüft „Aussaat“
        PassTime();NoteTime=0;Open("");  // ↳ Ruft PassTime auf
        yield return 0;yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
        // Die Freischaltung „Aussäen“ wartete hinter dem Werkzeug. Jetzt ist das Beet belegt und sie entfällt.
        Must(News.Any(n=>n is {Kind:BulletinKind.Discovery,Path:"sow"})&&Ui.CardPath=="water"&&Ui.HasAction("Meldung ansehen")&&  // ↳ Prüft News.Any(n=>n is…
            Ui.StartLine=="Radieschen braucht Wasser","Erledigte Freischaltung bleibt stehen · "+Ui.CardPath);  // ↳ Verknüpft die Teilausdrücke mit ==
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
        Hit("Nächster Schritt");yield return 0;yield return 0;  // ↳ Löst „Nächster Schritt“ im Test aus
        Must(Tool=="water"&&!V.Busy,"Der Einstieg gießt nicht selbst");  // ↳ Prüft „Der Einstieg gießt nicht selbst“
        Tap(soil);yield return 0;  // ↳ Ruft Tap mit soil auf
        PassTime();NoteTime=0;Open("");  // ↳ Ruft PassTime auf
        yield return 0;yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
        // Gegossen ist gegossen. Eine andere, noch gültige Karte darf folgen.
        Must(Ui.CardPath is not ("water" or "sow")&&(Ui.Shown is not {} left||V.StillCurrent(left))&&Ui.StartLine=="Radieschen wächst","Erledigte Gießmeldung bleibt stehen · "+Ui.CardPath);  // ↳ Prüft Ui.CardPath is not ("water" or…
        Hit("Nächster Schritt");yield return 0;  // ↳ Löst „Nächster Schritt“ im Test aus
        Must(Panel=="day"&&!V.Resting&&V.F.Day==1&&V.F.Money==32,"Der Einstieg beginnt keine Nacht");  // ↳ Prüft „Der Einstieg beginnt keine Nacht“
        // Ein zweites Beet nebenher: Solange gearbeitet wird, gibt es nichts anzuklicken. Danach ist das neue Beet an der Reihe.
        Open("");yield return 0;yield return 0;  // ↳ Ruft Open mit "" auf
        var second=V.BedSpot() ?? throw new InvalidOperationException("Keine zweite freie Wiese am Haus");  // ↳ Initialisiert second mit V.BedSpot() oder ersatzweise throw new InvalidOpe…
        Hit("Beete");yield return 0;yield return 0;  // ↳ Löst „Beete“ im Test aus
        Hit("Meterpinsel");yield return 0;  // ↳ Bereitet das zweite Beet mit derselben Größe vor.
        Tap(OnScreen(new(second.X+1,0,second.Z+1)));yield return 0;yield return 0;  // ↳ Ruft Tap auf
        Hit("Beete anlegen");yield return 0;  // ↳ Löst „Beete anlegen“ im Test aus
        Open("");NoteTime=0;yield return 0;yield return 0;  // ↳ Ruft Open mit "" auf
        Must(V.Busy&&Ui.StartLine==V.Player.Name+" arbeitet noch"&&!Ui.HasAction("Nächster Schritt"),"Laufende Arbeit ohne Wartehinweis · "+Ui.StartLine);  // ↳ Prüft V.Busy&&Ui.StartLine==V.Player…
        PassTime();NoteTime=0;yield return 0;yield return 0;  // ↳ Ruft PassTime auf
        Must(V.F.Tiles.Count==2&&Ui.StartLine=="Säe auf dem freien Beet aus"&&Ui.HasAction("Nächster Schritt"),"Zweites Beet ohne Hinweis · "+Ui.StartLine);  // ↳ Prüft V.F.Tiles.Count==2&&Ui.StartLine…

        // Geführt: Die Probe kennt nur den Zeiger. Sie weiß nichts über Werkzeuge, Fenster oder Reihenfolge.
        LoadWorld(Valley.Create(263));Open("");yield return 0;yield return 0;  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        Hit("Einstieg zeigen");yield return 0;yield return 0;  // ↳ Löst „Einstieg zeigen“ im Test aus
        Must(Ui.FirstSaleGuided&&V.F.Money==32&&!V.Busy&&V.F.Tiles.Count==0&&Ui.Pointer is {Kind:Hud.AimKind.Control,Label:"Beete"}&&Ui.PointerBounds.HasArea(),  // ↳ Prüft „Lernweg markiert die erste Schaltfläche“
            "Lernweg markiert die erste Schaltfläche");  // ↳ Übergibt "Lernweg markiert die erste Schaltfläche"
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
        // Ein fremdes Fenster verdeckt das Ziel. Dann zeigt der Zeiger auf dessen Schließen.
        Open("help");yield return 0;yield return 0;  // ↳ Ruft Open mit "help" auf
        Must(Ui.PointerBounds.HasArea()&&Ui.Click(Ui.PointerBounds.GetCenter()),"Zeiger im fremden Fenster");  // ↳ Prüft „Zeiger im fremden Fenster“
        yield return 0;yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
        Must(Panel==""&&Ui.Pointer.Label=="Beete","Fremdes Fenster über den Zeiger geschlossen");  // ↳ Prüft „Fremdes Fenster über den Zeiger geschlossen“
        int clicks=0,waits=0;  // ↳ Legt clicks, waits vom Typ int an
        int freeBubbles=0,tightBubbles=0,besideWindow=0;float tightCover=0;  // ↳ Sprechblasen ohne und mit Überdeckung, davon neben einem Seitenfenster (BP-136.07).
        Cell meadowSpot=default;float wasWide=0,nowWide=0,heightPx=0,bedView=0;  // ↳ Erstes Beet in Pixeln vor und nach dem Heranfahren der Kamera (BP-136.07).
        float rim=0;  // ↳ Abstand der Figur vom Rand des ersten Beets nach dem Umgraben (BP-136.07).
        bool house=false;  // ↳ Initialisiert house mit false
        var path=new List<string>();  // ↳ Initialisiert path mit ein neues Objekt vom Typ List<string>
        var kinds=new HashSet<Hud.AimKind>();  // ↳ Initialisiert kinds mit ein neues Objekt vom Typ HashSet<Hud.AimKind>
        for(int guard=0;guard<160&&!V.HasSold;guard++){  // ↳ Wiederholt den Schritt, solange guard<160&&!V.HasSold
            Must(V.F.Money==32,"Die Führung hat gebucht");  // ↳ Prüft „Die Führung hat gebucht“
            var step=V.NextStep();  // ↳ Initialisiert step mit V.NextStep()
            // Nach dem Umgraben stand die Figur auf der Zelle des ersten Beets und verdeckte einen Teil davon. Ohne Auftrag tritt sie hinter das Beet (BP-136.07).
            if(rim==0&&V.F.Tiles.Count==1&&!V.Busy&&V.Player.Jobs.Count==0&&V.Player.Next==null){  // ↳ Einmal, sobald das erste Beet fertig ist.
                var form=V.At(V.Player.At) is {Kind:"bed"} first?first.Form:null;  // ↳ Die Figur steht im Kern weiter auf der Beetzelle.
                Must(form!=null&&Person.Soil(form,out _,out _),"Figur steht nach dem Umgraben nicht am ersten Beet");  // ↳ Ausgangslage der Probe.
                Person.Soil(form!,out var centre,out var reach);  // ↳ Mitte und Rand der Erde wie beim Schritt der Figur.
                for(int i=0;i<20;i++){World.Display(V,.05f,false);yield return 0;}  // ↳ Eine Sekunde Bild, der Schritt dauert gut eine halbe.
                var off=(World.Actor(V.Player).Position-centre) with{Y=0};var away=(centre-World.Eye.GlobalPosition) with{Y=0};  // ↳ Lage der Figur zur Beetmitte und Blick der Kamera.
                Must(off.Length()>reach+.2f&&off.Normalized().Dot(away.Normalized())>.7f,"Figur verdeckt das erste Beet · "+off+" · Rand "+reach);  // ↳ Außerhalb der Erde und hinter dem Beet, von der Kamera aus gesehen.
                rim=off.Length()-reach;  // ↳ Abstand vom Rand für das Protokoll.
            }  // ↳ Ende der Prüfung nach dem Umgraben
            if(!house&&step.Stage==StartStage.Stock){  // ↳ Führt den Zweig aus, wenn !house&&step.Stage==StartStage.Stock
                house=true;  // ↳ Setzt house auf true
                Inspect(V.Home.Id,false);yield return 0;yield return 0;  // ↳ Ruft Inspect auf
                Must(Ui.HasAction("Haus Verkauf")&&!Ui.Locked("Haus Verkauf")&&Ui.Pointer.Label=="Handel","Wohnhaus bietet den Verkauf an");  // ↳ Prüft „Wohnhaus bietet den Verkauf an“
                regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
            }  // ↳ Ende von Bedingung !house&&step.Stage==StartStage…
            var aim=Ui.Pointer;  // ↳ Initialisiert aim mit Ui.Pointer
            if(aim.Kind==Hud.AimKind.None){  // ↳ Führt den Zweig aus, wenn aim.Kind==Hud.AimKind.None
                Must(V.Busy||V.Resting,"Kein Ziel ohne laufende Arbeit · "+step.Stage);  // ↳ Prüft V.Busy||V.Resting
                // Die Rückmeldung weicht nach wenigen Sekunden. Dann steht an ihrer Stelle, worauf man wartet.
                NoteTime=0;yield return 0;yield return 0;  // ↳ Setzt NoteTime auf 0
                Must(V.Resting||Ui.StartLine==V.NextStep().Title,"Wartezeit ohne Erklärung · "+V.NextStep().Stage+" · "+Ui.StartLine);  // ↳ Prüft V.Resting||Ui.StartLine==V…
                waits++;PassTime();NoteTime=0;yield return 0;yield return 0;  // ↳ Erhöht waits um eins
                continue;  // ↳ Wechselt zum nächsten Durchlauf
            }  // ↳ Ende von Bedingung aim.Kind==Hud.AimKind.None
            var box=Ui.PointerBounds;  // ↳ Initialisiert box mit Ui.PointerBounds
            string name=aim.Kind switch{Hud.AimKind.Control=>aim.Label,Hud.AimKind.Bed=>"Beet",_=>"Wiese"};  // ↳ Initialisiert name mit den passenden Fall für aim.Kind
            Must(box.HasArea()&&aim.Caption!="","Ziel ohne Lage · "+name);  // ↳ Prüft box.HasArea()&&aim.Caption!=""
            // Die Sprechblase sucht eine Lage, die keine andere Schaltfläche und keine Beschriftung verdeckt (BP-136.07).
            if(aim.Kind==Hud.AimKind.Control&&Ui.ControlBubble.HasArea()){  // ↳ Nur gezeichnete Blasen an Schaltflächen.
                var bubble=Ui.ControlBubble;  // ↳ Tatsächlich gezeichnete Lage.
                Must(aim.Label=="×"||!Ui.Faces.Any(f=>f.Hit>=0&&f.Id=="×"&&f.Bounds.Intersects(bubble)),"Sprechblase verdeckt ein Schließen-Kreuz · "+name);  // ↳ Fenster bleiben schließbar.
                if(aim.Label=="Zum Markt bringen")Must(Ui.BubbleCover==0,"Sprechblase verdeckt Schaltfläche oder Beschriftung im Handel · "+bubble);  // ↳ Der Fund aus dem Durchspielen: „Hofstand“ unter der Blase.
                if(aim.Label=="Ausruhen"&&Panel!=""){Must(Ui.BubbleCover==0,"Sprechblase verdeckt den Kopf des Seitenfensters · "+bubble);besideWindow++;}  // ↳ Der zweite Fund: Halten, Einklappen und Schließen unter der Blase.
                if(Ui.BubbleCover==0)freeBubbles++;else{tightBubbles++;tightCover=Math.Max(tightCover,Ui.BubbleCover);}  // ↳ Zählt freie und knappe Lagen für das Protokoll.
            }  // ↳ Ende der Sprechblase
            // Die Schaltfläche trägt dieselbe Aufmerksamkeitsmarke wie in jedem anderen Fenster.
            if(aim.Kind==Hud.AimKind.Control&&Ui.HasAction(aim.Label))Must((Ui.ModeOf(aim.Label)&FaceMode.Attention)!=0,"Markierte Schaltfläche ohne Aufmerksamkeitsmarke · "+name);  // ↳ Prüft (Ui.ModeOf(aim.Label)&FaceMode…, falls aim.Kind==Hud.AimKind.Control&&Ui…
            // Vor dem Auftrag für das erste Beet: Kamera ankommen lassen und die Breite des Beets im Bild messen.
            bool firstBed=aim.Kind==Hud.AimKind.Control&&aim.Label=="Beete anlegen"&&V.F.Tiles.Count==0&&!V.Player.Jobs.Any(j=>j.Tool=="hoe");  // ↳ Der Auftrag für das erste Beet.
            var eye=(World.Yaw,World.Pitch,World.Distance);  // ↳ Blick vor dem Auftrag.
            if(firstBed){World.Camera(V,0,true);wasWide=Wide(new(meadowSpot.X+.5f,0,meadowSpot.Z+.5f));}  // ↳ Ein Klick malt das Beet um die Mitte des markierten Quadratmeters.
            if(aim.Kind==Hud.AimKind.Meadow)meadowSpot=aim.Spot;  // ↳ Merkt die markierte Wiese.
            if(aim.Kind==Hud.AimKind.Control)Must(Ui.Click(box.GetCenter()),"Markierte Schaltfläche reagiert nicht · "+name);  // ↳ Prüft Ui.Click(box.GetCenter()), falls aim.Kind==Hud.AimKind.Control
            else Tap(box.GetCenter());  // ↳ Führt den Alternativzweig aus
            clicks++;path.Add(name);kinds.Add(aim.Kind);  // ↳ Erhöht clicks um eins
            yield return 0;yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
            if(firstBed){  // ↳ Nach „Beete anlegen“ fährt die Kamera an die geplante Fläche heran (BP-136.07).
                var form=V.Player.Jobs.Single(j=>j.Tool=="hoe").Form!;  // ↳ Genau ein geplantes Beet aus einem Klick.
                var centre=new Vector3(form.Centre.X,0,form.Centre.Y);  // ↳ Mitte der geplanten Erde.
                Must(World.Target.DistanceTo(centre)<.05f&&Mathf.IsEqualApprox(World.Distance,Math.Min(eye.Distance,Hud.FirstBedView))&&World.Distance<eye.Distance&&  // ↳ Ziel und Abstand.
                    World.Yaw==eye.Yaw&&World.Pitch==Math.Max(eye.Pitch,Hud.FirstBedTilt)&&!World.Follow,"Kamera fährt nicht an das erste Beet · "+World.Target+" "+World.Distance);  // ↳ Blickrichtung bleibt, die Neigung wird höchstens steiler.
                World.Camera(V,0,true);bedView=World.Distance;  // ↳ Endstand ohne Nachlauf.
                nowWide=Wide(centre);heightPx=GetViewport().GetVisibleRect().Size.Y;  // ↳ Breite im Bild am Ziel der Fahrt.
                Must(nowWide>=.15f*heightPx&&nowWide>=2*wasWide,"Erstes Beet bleibt klein · "+wasWide+" → "+nowWide+" px");  // ↳ Gut ein Sechstel der Bildhöhe statt eines Flecks.
            }  // ↳ Ende der Prüfung des ersten Beets
        }  // ↳ Ende von Zählschleife
        Must(nowWide>0&&rim>0,"Lernweg ohne erstes Beet");  // ↳ Beide Messungen am ersten Beet haben stattgefunden.
        Must(V.HasSold&&V.F.Money>32&&house&&kinds.Count==3&&waits>=4,"Kein Erlös über die markierten Ziele");  // ↳ Prüft „Kein Erlös über die markierten Ziele“
        // Im Verlauf stehen alle Handgriffe. Ungelesen ist nur, was der Hof von sich aus meldet.
        int unread=News.Count(n=>!n.Read);  // ↳ Initialisiert unread mit News.Count(n=>!n.Read)
        Must(News.Count(n=>n.Kind==BulletinKind.Farm)>=8&&News.Where(n=>!n.Read).All(n=>n.Kind is not (BulletinKind.Farm or BulletinKind.Warning))&&unread is >0 and <=8,  // ↳ Prüft News.Count(n=>n.Kind=…
            "Eigene Rückmeldungen füllen den Zähler · "+unread);  // ↳ Übergibt "Eigene Rückmeldungen füllen den Zähler ·…
        for(int i=0;i<12&&V.Lesson!=null;i++)yield return 0;  // ↳ Wiederholt den Schritt, solange i<12&&V.Lesson!=null
        NoteTime=0;yield return 0;yield return 0;  // ↳ Setzt NoteTime auf 0
        var done=V.HelpState;  // ↳ Initialisiert done mit V.HelpState
        Must(V.Lesson==null&&done.Steps["start"]==Valley.Courses["start"].Steps.Length&&done.Progress("start").Skipped==0,"Lernweg endet nicht mit dem Erlös");  // ↳ Prüft „Lernweg endet nicht mit dem Erlös“
        // Die Karte nennt das nächste Ziel selbst. Solange sie steht, schweigt die Zeile darunter.
        Must(Ui.Celebrating&&Ui.HasAction("Erfolg Weg")&&Ui.HasAction("Erfolg Beete")&&Ui.HasAction("Erfolg Möglichkeiten")&&Ui.HasAction("Erfolg schließen")&&  // ↳ Prüft Ui.Celebrating&&Ui.HasAction…
            Ui.Pointer.Kind==Hud.AimKind.None&&!Ui.HasAction("Nächster Schritt")&&Ui.CardPath is not ("sow" or "water" or "stock"),"Erfolgskarte nach dem ersten Verkauf · "+Ui.CardPath);  // ↳ Verknüpft die Teilausdrücke mit ==
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
        decimal earned=V.F.Money-32;  // ↳ Initialisiert earned mit V.F.Money-32
        GD.Print($"OK ERSTVERKAUF 3D · {clicks} Klicks nur auf markierte Ziele · {string.Join(" › ",path)} · Erlös {Euro.Show(earned)} · {regions} Bedienziele ohne Überlagerung · {unread} ungelesene Meldungen · ",  // ↳ Gibt $"OK ERSTVERKAUF 3D · {clicks}… aus
            "Begrüßung, freier Einstieg, Sperrgründe, Kurzinfos, erledigte Karten und Erfolgskarte");  // ↳ Übergibt "Begrüßung, freier Einstieg, Sperrgründe,…
        Must(freeBubbles>0&&besideWindow>0&&freeBubbles+tightBubbles>=clicks/2,"Sprechblasen im Lernweg gezählt · "+freeBubbles+"/"+tightBubbles+"/"+besideWindow);  // ↳ Die Zählung hat die Blasen und den Fall mit Seitenfenster tatsächlich gesehen.
        GD.Print($"OK SPRECHBLASE · {freeBubbles} von {freeBubbles+tightBubbles} Sprechblasen im ersten Verkauf verdecken keine Schaltfläche und keine Beschriftung · "+  // ↳ Zusammenfassung für das Protokoll (BP-136.07).
            "bei „Ausruhen“ bleiben die Knöpfe des offenen Seitenfensters frei, bei „Zum Markt bringen“ bleibt „Hofstand“ lesbar · kein Schließen-Kreuz verdeckt"+(tightBubbles>0?$" · höchstens {tightCover:0} px² verdeckt":""));  // ↳ Knappe Lagen bleiben sichtbar benannt.
        GD.Print($"OK ERSTES BEET NAH · Lernweg fährt nach „Beete anlegen“ auf {bedView:0} m an das erste Beet heran · ein Meter Beet {wasWide:0} → {nowWide:0} px bei {heightPx:0} px Bildhöhe · "+  // ↳ Zusammenfassung für das Protokoll (BP-136.07).
            $"Blickrichtung bleibt, Neigung mindestens 46° · ohne Lernweg bleibt die Kamera stehen · nach dem Umgraben tritt die Figur hinter das Beet, {rim:0.00} m vom Rand");  // ↳ Beide Wege der Probe und der Schritt vom Beet.
        foreach(var frame in GrowthChecks())yield return frame;  // ↳ Verarbeitet jedes frame aus GrowthChecks()
    }  // ↳ Ende von StartChecks
    // Breite eines Beets von einem Meter im Bild: zwei Punkte einen halben Meter links und rechts der Mitte, quer zur Blickrichtung.
    float Wide(Vector3 centre){  // ↳ Liefert den Abstand in Pixeln.
        var right=World.Eye.GlobalTransform.Basis.X with{Y=0};  // ↳ Waagerecht quer zum Blick.
        right=right.Normalized()*.5f;  // ↳ Halber Meter.
        return OnScreen(centre-right).DistanceTo(OnScreen(centre+right));  // ↳ Projektion beider Ränder.
    }  // ↳ Ende von Wide

    IEnumerable<int> BrushGuideChecks(){  // ↳ Folgt bei einer gesperrten Fläche der tatsächlichen Bedienung im Lernweg.
        LoadWorld(Valley.Create(263));Open("");yield return 0;yield return 0;  // ↳ Beginnt vor dem ersten Beet mit der Begrüßung.
        Hit("Einstieg zeigen");yield return 0;yield return 0;  // ↳ Schaltet die Führung bis zum ersten Verkauf ein.
        Must(V.Build("path",new(2,0)).Ok,"Kiesweg für die Pinselprobe");  // ↳ Legt ein belegtes Feld mitten in die spätere Spur.
        World.Focus(new(2,0,1),20);World.Pitch=.87f;World.Yaw=0;World.Camera(V,0,true);yield return 0;  // ↳ Hält beide Inseln außerhalb der Menüflächen.
        Hit("Beete");yield return 0;yield return 0;  // ↳ Öffnet den Pinsel auf dem unbestellten Hof.
        Hit("Meterpinsel");yield return 0;  // ↳ Prüft ganze Felder am Kiesweg und die bisherige Radiererführung.
        var money=V.F.Money;  // ↳ Der Weg ist bezahlt und alle folgenden Entwürfe müssen kostenlos bleiben.
        void Blocked(int ready){  // ↳ Die Sperre gilt auch dann, wenn eine getrennte Insel frei wäre.
            Must(BedPreview is {Skipped.Count:1} plan&&plan.Ready.Count==ready&&Ui.Locked("Beete anlegen")&&  // ↳ Vergleicht tatsächliche Inseln und gesperrte Bestätigung.
                Ui.TipFor("Beete anlegen").Contains("Kiesweg"),"Gesperrter Pinsel nennt den Kiesweg");  // ↳ Fordert den konkreten Grund direkt am gesperrten Knopf.
            Must(Ui.Pointer is {Label:"Radierer"}&&Ui.PointerBounds.HasArea()&&Ui.Pointer.Caption.Contains("Radier"),  // ↳ Prüft Hilfetext und klickbares Ziel unabhängig vom Sperrgrund.
                "Lernweg führt zum Radierer bei "+ready+" freien Inseln");  // ↳ Nennt im Fehlerfall den geprüften Zustand.
        }  // ↳ Ende der gemeinsamen Gegenprobe.
        SketchInput(new(0,0),new(4,0));yield return 0;yield return 0;  // ↳ Eine einzige Insel schneidet den Weg und ist vollständig gesperrt.
        Blocked(0);  // ↳ Noch kein Beet ist bereit.
        Plot(0,3);yield return 0;yield return 0;  // ↳ Eine zweite Insel liegt ganz auf freier Wiese.
        Blocked(1);  // ↳ Auch die freie Insel darf nicht allein beauftragt werden.
        Must(Ui.Click(Ui.PointerBounds.GetCenter()),"Radierer über den Zeiger wählen");yield return 0;yield return 0;  // ↳ Klickt die markierte Schaltfläche wie im Lernweg.
        Must(Eraser&&Ui.Pointer.Caption.Contains("Radiere"),"Hinweis zum Ausradieren am Weg");  // ↳ Der aktive Radierer braucht einen Auftrag auf der Fläche.
        Plot(2,0);yield return 0;yield return 0;  // ↳ Entfernt nur den belegten Meter aus dem Entwurf.
        Must(BedPreview is {Ready.Count:3,Skipped.Count:0}&&Ui.Pointer.Label=="Beete anlegen"&&!Ui.Locked("Beete anlegen"),  // ↳ Die beiden Hälften und die freie Insel sind jetzt zulässig.
            "Pinsel nach dem Radieren bestätigen");  // ↳ Die Hilfe muss selbst wieder zur Bestätigung wechseln.
        SketchInput(new(0,0),new(4,0));yield return 0;  // ↳ Radiert beide Hälften neben dem Weg.
        Plot(0,3);yield return 0;yield return 0;  // ↳ Entfernt auch die letzte freie Insel.
        Must(Draft==null&&Eraser&&Ui.Pointer.Label=="Malen","Leerer Radierer verweist auf Malen");  // ↳ Ein Klick auf eine Wiese würde jetzt noch kein Beet zeichnen.
        Hit("Malen");yield return 0;yield return 0;  // ↳ Kehrt über die markierte Taste zum Zeichnen zurück.
        Must(Ui.Pointer.Kind==Hud.AimKind.Meadow,"Malen führt zur freien Wiese");  // ↳ Erst der aktive Pinsel bekommt ein Ziel in der Welt.
        Plot(0,3);yield return 0;yield return 0;  // ↳ Beginnt einen neuen Entwurf ohne Sperre.
        Must(Ui.Pointer.Label=="Beete anlegen"&&!Ui.Locked("Beete anlegen"),"Freie Wiese direkt bestätigen");  // ↳ Prüft die freie Fläche unabhängig vom Radieren.
        Must(Ui.Locked("Beetgruppe")&&Draft!=null,"Reiterwechsel schützt den freien Entwurf");  // ↳ Der Wechsel erfordert eine bewusste Entscheidung über die Markierung.
        Hit("Lösen");yield return 0;Hit("Beetgruppe");yield return 0;  // ↳ Löst die Zeichnung ausdrücklich vor dem Wechsel.
        Hit("Rechteck");yield return 0;yield return 0;  // ↳ Prüft die Rückkehr zur Wiese mit dem Gruppenwerkzeug.
        Must(!Eraser&&Draft==null&&Ui.Pointer.Kind==Hud.AimKind.Meadow,"Rechteck führt zurück auf die Wiese");  // ↳ Verhindert einen alten Hinweis auf den Radierer.
        Plot(0,2);yield return 0;yield return 0;  // ↳ Wählt ein freies Rechteck neben dem Weg.
        Must(Ui.Pointer.Label=="Beete anlegen"&&!Ui.Locked("Beete anlegen")&&!V.Busy&&V.F.Tiles.Count==0&&V.F.Money==money,  // ↳ Kein Lernschritt darf den Bau selbst auslösen.
            "Freies Rechteck ohne automatische Buchung");  // ↳ Die Entscheidung bleibt bei der spielenden Person.
        GD.Print("OK PINSEL LERNWEG 3D · Kiesweg, ganz und teilweise gesperrt, Radierer, freie Inseln, Rechteck ohne Auftrag");  // ↳ Markiert die erfolgreich abgeschlossene Bedienprobe.
        Hit("Lösen");yield return 0;Plot(2,0);yield return 0;yield return 0;  // ↳ Dasselbe Wegstück blockiert jetzt das gesamte Rechteck.
        Must(Ui.Pointer.Label=="Lösen"&&Ui.Locked("Beete anlegen")&&Ui.TipFor("Beete anlegen").Contains("Belegt"),"Belegtes Rechteck nennt Grund und Rückweg");  // ↳ Der Zeiger darf nicht auf die gesperrte Bestätigung führen.
        Hit("Lösen");yield return 0;Plot(0,0,2,0);yield return 0;yield return 0;  // ↳ Eine Hälfte bleibt nutzbar, die andere liegt auf dem Kiesweg.
        Must(BedPreview is {Ready.Count:1,Skipped.Count:1}&&Ui.Pointer.Label=="Beete anlegen"&&Ui.Pointer.Caption.Contains("nur die freien"),"Rechteck bietet ausdrücklich die freie Teilmenge an");  // ↳ Ein Raster darf im Gegensatz zum Pinsel einzelne Beete auslassen.
        Hit("Lösen");yield return 0;  // ↳ Die Teilmenge wird nicht beauftragt.
        var meadow=V.BedSpot()??throw new InvalidOperationException("Eigene Wiese für die Rückkehr fehlt");  // ↳ Verwendet dieselbe Erreichbarkeitsprüfung wie der Lernweg.
        foreach(string shape in new[]{"Rechteck","Pinsel"}){  // ↳ Führt beide Werkzeuge von der Nachbarparzelle zurück zum Hof.
            if(shape=="Pinsel"){Hit("Einzelformen");yield return 0;}  // ↳ Kehrt über den Reiter zum Pinsel für einzelne Beetformen zurück.
            Hit(shape);yield return 0;  // ↳ Behält das gewählte Werkzeug bis zum nächsten gültigen Entwurf.
            if(shape=="Pinsel"){Hit("Meterpinsel");yield return 0;}  // ↳ Prüft die Grundstücksgrenze an ganzen Metern.
            World.Focus(new(13,0,1),20);World.Yaw=.62f;World.Camera(V,0,true);yield return 0;  // ↳ Blickt mit gedrehter Kamera auf die Grundstücksgrenze.
            if(PaintBed){  // ↳ Ein Strich über die Grenze muss sich weiterhin ausbessern lassen.
                SketchInput(new(11,0),new(14,0));yield return 0;yield return 0;  // ↳ Der erste Meter des zusammenhängenden Strichs gehört zum eigenen Hof.
                Must(Ui.Pointer.Label=="Radierer"&&!Ui.HasAction("Zur Wiese")&&Draft!.Contains(new(11,0)),"Eigenen Teil des Grenzstrichs erhalten");  // ↳ Die Korrektur behält Vorrang vor dem vollständigen Lösen.
                Hit("Lösen");yield return 0;  // ↳ Verwirft den Strich erst nach ausdrücklicher Auswahl.
            }  // ↳ Ende der Probe an der Grundstücksgrenze.
            Plot(14,0);yield return 0;yield return 0;  // ↳ Markiert nur fremden Boden.
            Must(Ui.Pointer.Label=="Zur Wiese"&&Ui.PointerBounds.HasArea()&&Ui.Locked("Beete anlegen")&&Ui.TipFor("Beete anlegen").Contains("Wiese am Haus"),shape+" · Rückweg von fremdem Grund");  // ↳ Sperrgrund und nächster Klick müssen zusammenpassen.
            Must(Ui.Click(Ui.PointerBounds.GetCenter()),"Zur eigenen Wiese über den Lernweg");World.Camera(V,0,true);yield return 0;yield return 0;  // ↳ Folgt der markierten Schaltfläche zur geprüften Alternative.
            Must(Draft==null&&!Eraser&&Ui.Pointer.Kind==Hud.AimKind.Meadow&&Ui.Pointer.Spot==meadow&&Ui.PointerBounds.HasArea()&&!Ui.PointerHidden,shape+" · eigene Wiese sichtbar");  // ↳ Erst jetzt darf das neue Ziel in der Welt erscheinen.
            Tap(Ui.PointerBounds.GetCenter());yield return 0;yield return 0;  // ↳ Klickt tatsächlich auf das vorgeschlagene Feld.
            Must(BedPreview is {Ready.Count:1,Skipped.Count:0}&&Ui.Pointer.Label=="Beete anlegen"&&!V.Busy&&V.F.Tiles.Count==0&&V.F.Money==money,shape+" · freier Neuentwurf ohne Buchung");  // ↳ Kamera und Vorschlag allein dürfen keine Arbeit auslösen.
            Hit("Lösen");yield return 0;  // ↳ Beendet jeden Durchlauf mit leerer Zeichnung.
        }  // ↳ Ende der beiden Rückwege.
        GD.Print("OK EIGENE WIESE 3D · Randstrich erhalten, gesperrtes und gemischtes Rechteck, Pinsel und Raster mit gedrehter Kamera zurück zum freien Platz");  // ↳ Bestätigt die geprüften Korrekturen und die Rückkehr ohne Auftrag.
    }  // ↳ Ende von BrushGuideChecks.

    // Dritter Abschnitt: Der Hof läuft. Die Zeile nennt, was heute ansteht. Ihr Knopf wählt das Werkzeug oder öffnet das Fenster, mehr nicht.
    IEnumerable<int> GoalChecks(){  // ↳ Spielt die freiwilligen Anschlüsse an den ersten Hofaufbau getrennt durch.
        var prior=ValleyStore.Encode(V);  // ↳ Erhält den zuvor geprüften Stand für die übrigen Lernwege.
        LoadWorld(Valley.Create(263));V.F.Stats["sold"]=Valley.SeasonedSales;V.F.Seeds["pea"]=0;  // ↳ Ein etablierter Betrieb braucht für den ersten Erbsenversuch zunächst Saat.
        V.ConfigureGuide(V.HelpState with{Prompt=false,Advice=false});  // ↳ Schaltet nur die allgemeine Aufforderung dieser Probe ab.
        decimal balance=V.F.Money;int stock=V.Stock;double time=V.F.Minutes;  // ↳ Eine Wahl allein darf weder Einkauf noch Spielzeit auslösen.
        Ui.GoalMenu();yield return 0;yield return 0;  // ↳ Öffnet den gleichen Reiter wie in den Möglichkeiten.
        int areas=Ui.AuditPremium();  // ↳ Prüft die Bedienflächen der drei Wege und den Rückweg.
        Hit("Ziel wählen trial");yield return 0;  // ↳ Prüft den Einkaufseinstieg bei fehlender Saat.
        Must(Panel=="seeds"&&Crop=="pea"&&Ui.PlanningSeed&&V.HelpState.Goal=="trial","Ohne Erbsensaat zum Bedarf");  // ↳ Keine automatische Bestellung auslösen.
        Open("");NoteTime=0;yield return 0;yield return 0;  // ↳ Die gespeicherte Wahl bleibt in der freien Hinweiszeile erreichbar.
        Must(Ui.HasAction("Zum Vorhaben"),"Hinweis zum gewählten Vorhaben");  // ↳ Allgemeine Tipps sind keine Voraussetzung für das persönliche Ziel.
        Hit("Vorhaben ausblenden");yield return 0;  // ↳ Die Markierung lässt sich unabhängig vom Ziel verbergen.
        Must(V.HelpState is {Goal:"trial",GoalHidden:true}&&!Ui.HasAction("Zum Vorhaben"),"Ziel bleibt erhalten und ist ausgeblendet");  // ↳ Das erneute Öffnen übernimmt nur die hinterlegte Wahl.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Open("");yield return 0;  // ↳ Bewahrt die Wahl ohne einen veralteten Beetverweis.
        Must(!Ui.HasAction("Zum Vorhaben")&&V.HelpState.GoalHidden,"Verborgener Hinweis nach dem Laden");  // ↳ Die Anzeige bleibt freiwillig.
        Ui.GoalMenu();yield return 0;Hit("Zielhinweis wechseln");yield return 0;  // ↳ Verwendet die Einstellungen in derselben Übersicht.
        Must(!V.HelpState.GoalHidden,"Hinweis wieder sichtbar");  // ↳ Die markierte Linie bleibt dieselbe.
        Hit("Ziel wählen dispatch");yield return 0;  // ↳ Wechselt vom Garten zur Versorgung des Dorfes.
        Must(V.HelpState.Goal=="dispatch"&&Panel=="freight"&&V.Trip==null,"Ohne Vorrat keine Dorftour");  // ↳ Der Weg führt zum Bestand statt zu einer Zusage.
        Ui.GoalMenu();yield return 0;Hit("Ziel wählen balance");yield return 0;  // ↳ Öffnet das vorhandene Wasserbuch.
        Must(V.HelpState.Goal=="balance"&&Ui.HasAction("Wasserbilanz beginnen")&&V.S.Water.Quality==null,"Wasserbilanz nur anbieten");  // ↳ Das Angebot ändert keine Wasserregel.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Open("");NoteTime=0;yield return 0;yield return 0;  // ↳ Ein gespeichertes Ziel verweist nach einer Pause auf den aktuellen Zustand.
        Hit("Zum Vorhaben");yield return 0;  // ↳ Die Rückkehr soll unmittelbar die passende Ansicht zeigen.
        Must(Ui.HasAction("Wasserbilanz beginnen"),"Nach Laden zurück zur Wasserbilanz");  // ↳ Bewahrt die Entscheidung über die Aktivierung.
        Ui.GoalMenu();yield return 0;Hit("Ziel lösen");yield return 0;Hit("Ziele schließen");yield return 0;  // ↳ Der freie Hof bleibt ohne aktive Aufgabe spielbar.
        Must(Panel==""&&V.HelpState.Goal==null&&!V.Busy&&V.F.Money==balance&&V.Stock==stock&&Math.Abs(V.F.Minutes-time)<.001,"Zielwechsel ohne Auftrag, Ware, Geld oder Zeit");  // ↳ Auch die unbestätigten Wege haben keine Buchung ausgelöst.
        V.F.Bag["apple"][1]+=3;  // ↳ Drei echte Stücke für den Weg aus dem Ziel in den Handel vorgeben.
        V.S.Lots.Add(new(V.F.Next++,"apple",1,3,V.F.Day,V.F.Day+Valley.ShelfLife("apple")-1));  // ↳ Bei fälliger Ware hat die Warnung Vorrang vor dem Ziel.
        Ui.GoalMenu();yield return 0;Hit("Ziel wählen dispatch");yield return 0;yield return 0;  // ↳ Das Ziel mit lieferbarer Ware erneut wählen.
        Must(Panel=="freight"&&Ui.HasAction("Absatz bestätigen")&&V.Trip==null,"Erreichbarer Absatzweg ohne Auftrag");  // ↳ Das Angebot verlangt weiterhin Bestätigung.
        foreach(var buyer in V.Buyers)buyer.Wallet=0;  // ↳ Die Haushalte haben bei weiter bestehendem Bedarf kein Budget.
        var poor=ValleyStore.Encode(V);  // ↳ Alle Zustände direkt vor dem erneuten Aufruf festhalten.
        Ui.GoalMenu();yield return 0;Hit("Ziel wählen dispatch");yield return 0;yield return 0;  // ↳ Die neue Kaufkraft gilt auch für das gespeicherte Vorhaben.
        Must(Ui.HasAction("Liefern 2")&&!Ui.HasAction("Absatz bestätigen")&&poor.SequenceEqual(ValleyStore.Encode(V)),"Bei leerer Haushaltskasse nur Bedarf prüfen");  // ↳ Keine Verkaufszusage, Belastung oder Buchung.
        for(int i=1;i<Valley.ShelfLife("apple");i++)V.Advance(1440/Valley.ClockRate);  // ↳ Das echte Ablaufdatum ohne Änderung der Chargendaten erreichen.
        Must(V.S.Lots.Single().Until==V.F.Day,"Letzter Verkaufstag der Äpfel");  // ↳ Die Gegenprobe braucht eine weiterhin vorhandene fällige Charge.
        Open("");NoteTime=0;yield return 0;yield return 0;  // ↳ Den Hof mit heute fälliger Ware anzeigen.
        Must(!Ui.HasAction("Zum Vorhaben")&&V.HelpState.Goal=="dispatch","Fälligkeit verdrängt nur den Zielhinweis");  // ↳ Kein Löschen der Wahl bei einer Warnung.
        foreach(var frame in FreeGoalChecks())yield return frame;  // ↳ Wechselt am letzten nutzbaren Tag der Äpfel in den freien Hof.
        GD.Print("OK HOFZIELE · Aufbaukarte, Bedarf, Absatz und Wasser, ausblenden, laden und lösen ohne Buchung · ",areas," Bedienflächen");  // ↳ Belegt die Bedienwege getrennt vom gespeicherten Zustand.
        LoadWorld(ValleyStore.Decode(prior));Open("");yield return 0;  // ↳ Der nächste Ablauf beginnt mit dem normalen aufgebauten Hof.
    }  // ↳ Ende der Zielprobe.
    IEnumerable<int> FreeGoalChecks(){  // ↳ Verwendet dieselbe fällige Ware wie der Absatzversuch und den öffentlichen Zugang über Mehr.
        V.ConfigureGuide(V.HelpState with{Prompt=true});  // ↳ Die Tageszeile bleibt für die Warnprobe eingeschaltet, der freiwillige Hofrat bleibt aus.
        var goods=V.S.Lots.Single();var funds=V.F.Money;var clock=V.F.Minutes;  // ↳ Die Rückkehr darf weder Zeit noch Ware kosten.
        Hit("Mehr");yield return 0;Hit("Möglichkeiten");yield return 0;Hit("Vorhaben wechseln");yield return 0;  // ↳ Öffnet die Auswahl auch bei verdrängtem Zielband.
        Must(Ui.HasAction("Vorhaben Frist")&&Ui.HasAction("Vorhaben pausieren"),"Fälligkeit bleibt bei der Zielwahl sichtbar");  // ↳ Prüft die Handlung an der Warnung.
        Ui.AuditPremium();Hit("Vorhaben pausieren");yield return 0;yield return 0;  // ↳ Spielt ohne aufgedrängte Aufgabe weiter.
        Must(Panel==""&&V.HelpState is {Goal:"dispatch",GoalHidden:true}&&!Ui.HasAction("Zum Vorhaben")&&Ui.StartLine.Contains("heute Nacht"),"Freies Spiel behält Warnung und Vorhaben · "+Ui.StartLine);  // ↳ Die Tageszeile bleibt trotz abgeschaltetem Hofrat aktiv.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Open("");NoteTime=0;yield return 0;yield return 0;  // ↳ Stellt die echte Pause nach einem Hofwechsel wieder her.
        Hit("Mehr");yield return 0;Hit("Möglichkeiten");yield return 0;Hit("Vorhaben wechseln");yield return 0;  // ↳ Verwendet den sichtbaren Rückweg nach dem Laden.
        Must(!Ui.HasAction("Vorhaben pausieren")&&V.HelpState.GoalHidden,"Pausiertes Ziel bleibt ausgeblendet");  // ↳ Es gibt keinen zweiten Pauseknopf.
        Hit("Vorhaben Frist");yield return 0;Must(Panel=="farm"&&V.HelpState.GoalHidden,"Warnung führt zum Betrieb");  // ↳ Die Prüfung lässt das Vorhaben ruhen.
        Open("");yield return 0;Hit("Mehr");yield return 0;Hit("Möglichkeiten");yield return 0;Hit("Vorhaben wechseln");yield return 0;  // ↳ Kehrt über dieselbe Auswahl zur gespeicherten Karte zurück.
        Hit("Ziel wählen dispatch");yield return 0;yield return 0;  // ↳ Die gewählte Karte berechnet den Absatzweg neu.
        Must(Panel=="freight"&&V.HelpState is {Goal:"dispatch",GoalHidden:false}&&V.Trip==null&&!V.Busy&&V.S.Lots.Single()==goods&&V.F.Money==funds&&V.F.Minutes==clock,"Rückkehr ohne Lieferung oder Zeitverbrauch");  // ↳ Eine Vorschau ist keine Lieferfreigabe.
        GD.Print("OK VORHABENPAUSE · freie Rückkehr, Frist im Betrieb, Laden und Wiederanheften ohne Buchung");  // ↳ Belegt ausschließlich den automatisierten Bedienweg.
    }  // ↳ Ende der Rückkehrprobe.
    IEnumerable<int> PeaGoalChecks(){  // ↳ Prüft das Vorhaben nach Wachstum, Rückbau und neuer Beetwahl unabhängig vom ersten Hof.
        var prior=ValleyStore.Encode(V);  // ↳ Bewahrt den Hof des vorherigen Bedienwegs.
        void Work(Bloom.Result result){Must(result.Ok,result.Message);Drain();}  // ↳ Verwendet die regulären Aufträge und wartet jeweils auf ihren Abschluss.
        IEnumerable<int> ReturnToGoal(){  // ↳ Erzwingt eine Rückkehr ausschließlich über das gespeicherte Vorhaben.
            LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Open("");NoteTime=0;yield return 0;yield return 0;  // ↳ Entfernt die alte Fensterauswahl und lädt alle Beetkennungen neu.
            Must(V.HelpState.Goal=="trial"&&Ui.HasAction("Zum Vorhaben"),"Erbsenvorhaben nach dem Laden erreichbar");  // ↳ Nutzt den sichtbaren Hinweis auf dem Hof.
            int stock=V.Stock,seeds=V.F.Seeds["pea"];decimal cash=V.F.Money;  // ↳ Merkt sich die vorhandenen Mittel vor dem Öffnen.
            Hit("Zum Vorhaben");yield return 0;yield return 0;  // ↳ Lässt die Oberfläche den nächsten Schritt selbst bestimmen.
            Must(!V.Busy&&V.Stock==stock&&V.F.Seeds["pea"]==seeds&&V.F.Money==cash,"Vorhaben startet keinen Auftrag und verbraucht nichts");  // ↳ Eine bloße Rückkehr darf auch keine Ernte auslösen.
        }  // ↳ Ende der Rückkehr über die Ziellinie.
        LoadWorld(Valley.Create(263));V.F.Stats["sold"]=Valley.SeasonedSales;  // ↳ Beginnt wie die übrigen Zielproben auf einem eingeführten Hof.
        V.ConfigureGuide(V.HelpState with{Prompt=false,Advice=false});  // ↳ Die freiwillige Zielmarkierung benötigt keine allgemeinen Ratschläge.
        var at=new Cell(0,0);Work(V.Buy("pea"));Work(V.Order("hoe",at));Work(V.Order("sow",at,"pea"));  // ↳ Die einzige gekaufte Portion steht jetzt auf dem Beet.
        int old=V.At(at)!.Id;Ui.GoalMenu();yield return 0;yield return 0;Hit("Ziel wählen trial");yield return 0;  // ↳ Wählt den bestehenden Weg über die Zielkarte.
        Must(Panel=="seedbank"&&Ui.SeedBankView.Crop=="pea"&&Ui.SeedBankView.Mother==old,"Wachsende Handelssaat zur Saatgutbank");  // ↳ Die eigene Linie fehlt noch.
        Open("");  // ↳ Lässt die Erbsen auf dem Hof ausreifen.
        for(int i=0;i<Valley.Content.Goods["pea"].Days+8&&!V.CanSaveSeed(V.F.Find(old)!).Ok;i++)GrowTestDay(Work);  // ↳ Pflegt das Beet durch die beiden zusätzlichen Reifetage.
        Must(V.CanSaveSeed(V.F.Find(old)!).Ok&&V.FreeSeed("pea")==0,"Eigene Saat liegt noch auf dem Beet");  // ↳ Bisher hätte die Ziellinie an dieser Stelle zu einem Kauf geführt.
        foreach(var frame in ReturnToGoal())yield return frame;  // ↳ Die Saatreife muss die vorherige Auswahl ablösen.
        Must(Panel=="info"&&Selected==old&&Ui.HasAction("Saat gewinnen"),"Reife Hülsen am Beet statt zusätzlichem Einkauf");  // ↳ Erst ein weiterer Klick entscheidet zwischen Saat und Ernte.
        Hit("Saat gewinnen");Drain();Open("");Work(V.Dismantle(old));  // ↳ Nimmt die Saat tatsächlich und entfernt das inzwischen leere Beet.
        foreach(var frame in ReturnToGoal())yield return frame;  // ↳ Kein Sprung zur verschwundenen Mutterpflanze.
        Must(Panel=="garden"&&Tool=="hoe"&&V.By(old)==null&&V.FreeSeed("pea")>0,"Mit eigener Saat fehlt nun ein Beet");  // ↳ Bietet eine neue Fläche ohne Buchung an.
        Open("");var replacement=new Cell(3,0);Work(V.Order("hoe",replacement));  // ↳ Legt ein Ersatzbeet an einem anderen Standort an.
        foreach(var frame in ReturnToGoal())yield return frame;  // ↳ Die Ziellinie muss die neue Fläche statt des früheren Standorts verwenden.
        Must(Panel=="seeds"&&Crop=="pea"&&!Ui.PlanningSeed&&Ui.GoalSeedBed==V.At(replacement)!.Id,"Erbsenaussaat am neuen Beet");  // ↳ Die Fläche ist gewählt, aber weiterhin leer.
        LoadWorld(Valley.PeaGarden());V.F.Stats["sold"]=Valley.SeasonedSales;  // ↳ Ein unabhängiger Hof besitzt bereits zwei unterschiedlich bestellte Erbsenbeete.
        V.ConfigureGuide(V.HelpState with{Prompt=false,Advice=false});  // ↳ Vermeidet die Begrüßung während der persönlichen Zielprobe.
        var pair=V.Diary.Trials!.Runs.Single();Work(V.EndTrial(pair.Number));  // ↳ Lässt beide Pflanzen für eine neue Beobachtung verfügbar.
        Ui.GoalMenu();yield return 0;yield return 0;Hit("Ziel wählen trial");yield return 0;yield return 0;  // ↳ Das Ziel soll nur den passenden Vergleich vorbereiten.
        Must(Panel=="ledger"&&Ui.HasAction("Beobachtung starten")&&!V.Diary.Trials!.Runs.Any(r=>r.Running),"Zwei Linien werden ohne automatischen Versuch vorgeschlagen");  // ↳ Keine Beobachtung vor Freigabe.
        Hit("Beobachtung starten");yield return 0;  // ↳ Verwendet die echte Bestätigung des Beetvergleichs.
        var run=V.Diary.Trials!.Runs.Single(r=>r.Running);  // ↳ Prüft die tatsächlich erfasste Frage und beide gewählten Beetnummern.
        Must(run.Question==TrialQuestion.Variety&&run.A.Id==pair.A.Id&&run.B.Id==pair.B.Id&&!run.SameSeed,"Passende Linien ohne manuelle Neuwahl");  // ↳ Ein allgemeiner Bewässerungsvergleich wäre hier falsch.
        foreach(var frame in ReturnToGoal())yield return frame;  // ↳ Holt den frisch begonnenen Versuch aus dem geladenen Hof.
        Must(Panel=="ledger"&&Ui.HasAction("Beide auf Karte")&&Ui.HasAction("Zuchtbuch")&&V.Diary.Trials!.Runs.Single(r=>r.Running).Number==run.Number,"Laufender Sortenvergleich statt zweitem Start");  // ↳ Behält die vorhandene Beobachtung bei.
        LoadWorld(ValleyStore.Decode(prior));Open("");yield return 0;  // ↳ Führt die folgende Bedienprobe auf dem ursprünglichen Hof fort.
    }  // ↳ Ende des Erbsenvorhabens.
    IEnumerable<int> RoutineChecks(){  // ↳ Definiert RoutineChecks mit Rückgabetyp IEnumerable<int>
        phase="Hofalltag";  // ↳ Setzt phase auf "Hofalltag"
        int regions=0;  // ↳ Initialisiert regions mit 0
        var seen=new List<StartStage>();  // ↳ Initialisiert seen mit ein neues Objekt vom Typ List<StartStage>
        // Die Zeile holt die Auskunft höchstens viermal je Sekunde neu. Ein Bild der Probe zählt 0,2 Sekunden.
        // Nach einem Eingriff von außen wartet die Probe darum einige Bilder.
        IEnumerable<int> Calm(){NoteTime=0;Open("");SwitchTool("look");for(int i=0;i<4;i++)yield return 0;}  // ↳ Definiert die lokale Funktion Calm
        // Prüft die Zeile zum Schritt der Auskunft und einmal je Stufe, wohin ihr Knopf führt.
        IEnumerable<int> Line(StartStep step,bool again=false){  // ↳ Definiert die lokale Funktion Line
            Must(Ui.StartLine==step.Title&&Ui.Pointer.Kind==Hud.AimKind.None,"Zeile im Hofalltag · "+step.Stage+" · "+step.Title+" · "+Ui.StartLine);  // ↳ Prüft Ui.StartLine==step.Title&&Ui…
            if(step.Waiting){Must(!Ui.HasAction("Nächster Schritt"),"Wartezeile mit Knopf · "+step.Stage);yield break;}  // ↳ Führt den Zweig aus, wenn step.Waiting
            Must(Ui.StartHead=="HEUTE AM HOF"&&Ui.HasAction("Nächster Schritt")&&Ui.HasAction("Schritt ausblenden")&&!Ui.HasAction("Einstieg zeigen")&&  // ↳ Prüft Ui.StartHead=="HEUTE AM HOF"&&Ui…
                Ui.TipFor("Nächster Schritt")==step.Detail,"Kopf, Knöpfe und Kurzinfo der Zeile · "+step.Stage+" · "+Ui.StartHead);  // ↳ Verknüpft die Teilausdrücke mit ==
            if(seen.Contains(step.Stage)&&!again)yield break;  // ↳ Beendet die Folge, falls seen.Contains(step.Stage)&&!again
            if(!seen.Contains(step.Stage))seen.Add(step.Stage);  // ↳ Ergänzt step.Stage in seen, falls !seen.Contains(step.Stage)
            regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
            decimal cash=V.F.Money;  // ↳ Initialisiert cash mit V.F.Money
            var order=V.PendingPurchase;  // ↳ Initialisiert order mit V.PendingPurchase
            Hit("Nächster Schritt");yield return 0;yield return 0;  // ↳ Löst „Nächster Schritt“ im Test aus
            Must(V.F.Money==cash&&!V.Busy&&!V.Resting&&V.PendingPurchase==order,"Die Zeile handelt selbst · "+step.Stage);  // ↳ Prüft V.F.Money==cash&&!V.Busy&&!V…
            Must(step.Stage switch{  // ↳ Prüft step.Stage switch{ StartStage…
                StartStage.Ripe=>Tool=="harvest",  // ↳ Für StartStage.Ripe gilt Tool=="harvest"
                StartStage.Water=>Tool=="water",  // ↳ Für StartStage.Water gilt Tool=="water"
                StartStage.Weed=>Tool=="weed",  // ↳ Für StartStage.Weed gilt Tool=="weed"
                StartStage.Bed=>Tool=="hoe",  // ↳ Für StartStage.Bed gilt Tool=="hoe"
                StartStage.Seed=>Panel=="seeds",  // ↳ Für StartStage.Seed gilt Panel=="seeds"
                StartStage.Stock or StartStage.SeedShop or StartStage.Pickup or StartStage.Fodder=>Panel=="shop",  // ↳ Für StartStage.Stock or… gilt Panel=="shop"
                StartStage.Grow or StartStage.Tomorrow or StartStage.DryWell=>Panel=="day",  // ↳ Für StartStage.Grow or… gilt Panel=="day"
                StartStage.Coop or StartStage.Eggs=>Panel=="flock"&&Target?.Id==step.Site,  // ↳ Für StartStage.Coop or… gilt Panel=="flock"&&Target?.Id==step.Site
                StartStage.Bank or StartStage.Frost=>Panel=="ledger",  // ↳ Für StartStage.Bank or… gilt Panel=="ledger"
                _=>false},"Ziel der Zeile · "+step.Stage+" · "+Panel+" "+Tool);  // ↳ Für _ gilt false
            if(step.Stage is StartStage.Fodder or StartStage.SeedShop&&step.Item!="")  // ↳ Prüft Ui.HasAction("Fachmarkt…, falls step.Stage is StartStage.Fodder or…
                Must(Ui.HasAction("Fachmarkt bezahlen")&&Ui.HasAction("Position "+step.Item),"Entwurf im Fachmarkt · "+step.Item);  // ↳ Prüft Ui.HasAction("Fachmarkt…
            regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
        }  // ↳ Ende von Line
        // Alltag ohne Eingriff, bis jede Arbeit einmal an der Reihe war: säen, gießen, ruhen, ernten, verkaufen.
        StartStage[] daily=[StartStage.Seed,StartStage.Water,StartStage.Grow,StartStage.Ripe,StartStage.Stock];  // ↳ Initialisiert daily mit [StartStage.Seed,StartStage.Water…
        int first=V.F.Day;  // ↳ Initialisiert first mit V.F.Day
        for(int guard=0;guard<160&&V.F.Day<first+12&&!daily.All(seen.Contains);guard++){  // ↳ Wiederholt den Schritt, solange guard<160&&V.F.Day<first+12&&!daily.All…
            foreach(var frame in Calm())yield return frame;  // ↳ Verarbeitet jedes frame aus Calm()
            var step=V.NextStep();  // ↳ Initialisiert step mit V.NextStep()
            foreach(var frame in Line(step))yield return frame;  // ↳ Verarbeitet jedes frame aus Line(step)
            Open("");SwitchTool("look");  // ↳ Ruft Open mit "" auf
            Obey(step);  // ↳ Ruft Obey mit step auf
        }  // ↳ Ende von Zählschleife
        Must(daily.All(seen.Contains),$"Alltag bis Tag {V.F.Day} ohne {string.Join(", ",daily.Where(d=>!seen.Contains(d)))} · {string.Join(" › ",seen)}");  // ↳ Prüft daily.All(seen.Contains)
        int days=V.F.Day-first;  // ↳ Initialisiert days mit V.F.Day-first
        for(int guard=0;guard<40&&V.NextStep().Tool!="rest";guard++)Obey(V.NextStep());  // ↳ Wiederholt den Schritt, solange guard<40&&V.NextStep().Tool!="rest"
        foreach(var frame in Calm())yield return frame;  // ↳ Verarbeitet jedes frame aus Calm()
        var quiet=V.NextStep();  // ↳ Initialisiert quiet mit V.NextStep()
        Must(quiet is {Stage:StartStage.Grow,Title:"Für heute ist alles versorgt"}&&Ui.StartLine==quiet.Title,"Ruhiger Tag · "+quiet.Stage+" · "+Ui.StartLine);  // ↳ Prüft quiet is {Stage:StartStage.Grow…
        // Leerlauf: Die Zeile fragt den Hof nicht in jedem Bild. 60 Bilder der Probe sind 12 Sekunden.
        int asked=Ui.LineRefreshes;  // ↳ Initialisiert asked mit Ui.LineRefreshes
        long idle=0;  // ↳ Initialisiert idle mit 0
        for(int i=0;i<60;i++){yield return 0;idle=Math.Max(idle,Ui.DrawBytes);}  // ↳ Wiederholt den Schritt, solange i<60
        asked=Ui.LineRefreshes-asked;  // ↳ Setzt asked auf Ui.LineRefreshes-asked
        Must(asked is >=1 and <=48,"Auskünfte in 12 Sekunden · "+asked);  // ↳ Prüft asked is >=1 and <=48
        // Mit gewähltem Werkzeug weicht die Zeile dem Hinweis zum Werkzeug.
        SwitchTool("water");yield return 0;yield return 0;  // ↳ Ruft SwitchTool mit "water" auf
        Must(Ui.StartLine==""&&!Ui.HasAction("Nächster Schritt"),"Zeile neben einem gewählten Werkzeug");  // ↳ Prüft „Zeile neben einem gewählten Werkzeug“

        // Unkraut: Die Zeile wählt „Jäten“ und zeigt das Beet. Gejätet wird mit dem eigenen Klick.
        var bed=V.F.Tiles.First(t=>t.Crop!=""&&!t.Ready);  // ↳ Initialisiert bed mit V.F.Tiles.First(t=>t.Crop!=""&&!t.Ready)
        bed.Weed=true;  // ↳ Setzt bed.Weed auf true
        foreach(var frame in Calm())yield return frame;  // ↳ Verarbeitet jedes frame aus Calm()
        var weeds=V.NextStep();  // ↳ Initialisiert weeds mit V.NextStep()
        Must(weeds is {Stage:StartStage.Weed,Title:"Unkraut auf einem Beet"}&&weeds.Site==bed.Id,"Unkraut in der Auskunft · "+weeds.Stage);  // ↳ Prüft weeds is {Stage:StartStage.Weed…
        foreach(var frame in Line(weeds,true))yield return frame;  // ↳ Verarbeitet jedes frame aus Line(weeds,true)
        // Lag das Beet außerhalb des Bildes, holt die Zeile es heran. Die Probe wartet, bis die Kamera steht.
        Vector2 spot=default;  // ↳ Initialisiert spot mit default
        var screen=GetViewport().GetVisibleRect().Size;  // ↳ Initialisiert screen mit GetViewport().GetVisibleRect().Size
        var safe=new Rect2(screen.X*.06f,screen.Y*.2f,screen.X*.88f,screen.Y*.62f);  // ↳ Initialisiert safe mit ein neues Objekt vom Typ Rect2
        for(int i=0,still=0;i<900&&still<6;i++){  // ↳ Wiederholt den Schritt, solange i<900&&still<6
            yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
            var now=OnScreen(WorldView.Locate(V.By(bed.Id)!));  // ↳ Initialisiert now mit OnScreen(WorldView.Locate(V.By(bed.Id)!))
            still=now.DistanceTo(spot)<.25f&&safe.HasPoint(now)?still+1:0;  // ↳ Setzt still auf je nach now.DistanceTo(spot)<… entweder still+1 oder 0
            spot=now;  // ↳ Setzt spot auf now
        }  // ↳ Ende von Zählschleife
        Must(Tool=="weed"&&safe.HasPoint(spot),$"Beet nach dem Knopf der Zeile nicht im Bild · {spot} · {Tool}");  // ↳ Prüft Tool=="weed"&&safe.HasPoint(spot…
        Tap(spot);yield return 0;  // ↳ Ruft Tap mit spot auf
        Must(V.Busy&&V.Player.Jobs.Any(j=>j.Tool=="weed"&&j.Id==bed.Id),$"Jäten mit dem eigenen Klick · {Tool} · {Panel} · {spot} · {V.Message}");  // ↳ Prüft V.Busy&&V.Player.Jobs.Any(j=>j…
        PassTime();  // ↳ Ruft PassTime auf
        foreach(var frame in Calm())yield return frame;  // ↳ Verarbeitet jedes frame aus Calm()
        Must(!bed.Weed&&Ui.StartLine==quiet.Title,"Nach dem Jäten · "+Ui.StartLine);  // ↳ Prüft !bed.Weed&&Ui.StartLine==quiet…

        // Stall: Die Zeile öffnet den Stall, sobald sich dort etwas auffüllen lässt. Fehlt das Futter am Hof, liegt es als Entwurf im Fachmarkt.
        decimal purse=V.F.Money;  // ↳ Initialisiert purse mit V.F.Money
        V.F.Money=400;  // ↳ Setzt V.F.Money auf 400
        Must(new Cell[]{new(4,1),new(-9,0),new(9,7),new(-8,7),new(12,-4)}.Any(p=>V.Build("coop",p).Ok),"Kein Platz für den Stall");  // ↳ Prüft „Kein Platz für den Stall“
        int coop=V.S.Flocks.Single().Id;  // ↳ Initialisiert coop mit V.S.Flocks.Single().Id
        Must(V.Poultry(coop,"hen").Ok,"Henne zieht nicht ein");  // ↳ Prüft „Henne zieht nicht ein“
        PassTime();  // ↳ Ruft PassTime auf
        V.F.Items["wheat"]=0;  // ↳ Setzt V.F.Items["wheat"] auf 0
        foreach(var frame in Calm())yield return frame;  // ↳ Verarbeitet jedes frame aus Calm()
        var care=V.NextStep();  // ↳ Initialisiert care mit V.NextStep()
        Must(care is {Stage:StartStage.Coop,Title:"Im Stall fehlen Futter und Wasser"}&&care.Site==coop,"Stall in der Auskunft · "+care.Stage+" · "+care.Title);  // ↳ Prüft care is {Stage:StartStage.Coop…
        foreach(var frame in Line(care,true))yield return frame;  // ↳ Verarbeitet jedes frame aus Line(care,true)
        Open("");SwitchTool("look");  // ↳ Ruft Open mit "" auf
        Obey(care);  // ↳ Ruft Obey mit care auf
        foreach(var frame in Calm())yield return frame;  // ↳ Verarbeitet jedes frame aus Calm()
        var fodder=V.NextStep();  // ↳ Initialisiert fodder mit V.NextStep()
        Must(fodder is {Stage:StartStage.Fodder,Item:"wheat",Units:1},"Futterkauf in der Auskunft · "+fodder.Stage);  // ↳ Prüft fodder is {Stage:StartStage…
        foreach(var frame in Line(fodder,true))yield return frame;  // ↳ Verarbeitet jedes frame aus Line(fodder,true)
        // Lässt sich im Stall nichts auffüllen, weicht die Zeile vor der Nachtruhe dem Hinweis auf den Stall.
        var able=ValleyStore.Encode(V);  // ↳ Initialisiert able mit ValleyStore.Encode(V)
        V.F.Money=0;  // ↳ Setzt V.F.Money auf 0
        foreach(var frame in Calm())yield return frame;  // ↳ Verarbeitet jedes frame aus Calm()
        Must(V.NextStep().Tool=="rest"&&Ui.StartLine==""&&!Ui.HasAction("Nächster Schritt"),"Nachtruhe trotz unversorgtem Stall · "+V.NextStep().Stage+" · "+Ui.StartLine);  // ↳ Prüft V.NextStep().Tool=="rest"&&Ui…
        LoadWorld(ValleyStore.Decode(able));  // ↳ Ruft LoadWorld auf
        for(int guard=0;guard<12&&V.NextStep().Tool!="rest";guard++)Obey(V.NextStep());  // ↳ Wiederholt den Schritt, solange guard<12&&V.NextStep().Tool!="rest"
        Must(V.S.Flocks[0] is {Feed:1,Water:1}&&V.F.Items["wheat"]==0,"Stall über die Auskunft versorgt");  // ↳ Prüft „Stall über die Auskunft versorgt“
        // Nach der versorgten Nacht liegt ein Ei im Nest. Erst wird der Stall versorgt, dann nennt die Zeile das Ei. Im Stall führt „Eier sammeln“.
        V.F.Items["wheat"]=4;  // ↳ Setzt V.F.Items["wheat"] auf 4
        Obey(V.NextStep());  // ↳ Ruft Obey mit V.NextStep() auf
        Must(V.S.Flocks[0] is {Eggs.Count:1,Feed:0,Water:0},"Kein Ei nach der versorgten Nacht");  // ↳ Prüft „Kein Ei nach der versorgten Nacht“
        for(int guard=0;guard<24&&V.NextStep().Stage!=StartStage.Eggs;guard++){  // ↳ Wiederholt den Schritt, solange guard<24&&V.NextStep().Stage!=StartStage…
            Must(V.NextStep().Tool!="rest","Nachtruhe vor dem Ei im Nest · "+V.NextStep().Title);  // ↳ Prüft V.NextStep().Tool!="rest"
            Obey(V.NextStep());  // ↳ Ruft Obey mit V.NextStep() auf
        }  // ↳ Ende von Zählschleife
        foreach(var frame in Calm())yield return frame;  // ↳ Verarbeitet jedes frame aus Calm()
        var nest=V.NextStep();  // ↳ Initialisiert nest mit V.NextStep()
        Must(nest is {Stage:StartStage.Eggs,Title:"Im Nest liegt ein Ei"}&&nest.Site==coop&&V.S.Flocks[0] is {Feed:1,Water:1},"Ei in der Auskunft · "+nest.Stage+" · "+nest.Title);  // ↳ Prüft nest is {Stage:StartStage.Eggs…
        foreach(var frame in Line(nest,true))yield return frame;  // ↳ Verarbeitet jedes frame aus Line(nest,true)
        Must(Ui.HasAction("Eier sammeln")&&Ui.RoleOf("Eier sammeln")==FaceRole.Primary,"Eier sammeln führt im Stall nicht · "+Ui.RoleOf("Eier sammeln"));  // ↳ Prüft Ui.HasAction("Eier sammeln")&&Ui…
        Hit("Eier sammeln");yield return 0;  // ↳ Löst „Eier sammeln“ im Test aus
        Must(V.Busy&&V.Player.Jobs.Any(j=>j.Tool=="hen_collect"),"Eier sammeln mit dem eigenen Klick · "+V.Message);  // ↳ Prüft V.Busy&&V.Player.Jobs.Any(j=>j…
        PassTime();  // ↳ Ruft PassTime auf
        foreach(var frame in Calm())yield return frame;  // ↳ Verarbeitet jedes frame aus Calm()
        Must(V.S.Flocks[0].Eggs.Count==0&&V.AvailableStock("egg",0)+V.AvailableStock("egg",1)+V.AvailableStock("egg",2)==1&&V.NextStep().Stage!=StartStage.Eggs,  // ↳ Prüft V.S.Flocks[0].Eggs.Count==0&&V…
            "Ei nach dem Sammeln · "+V.NextStep().Stage);  // ↳ Übergibt "Ei nach dem Sammeln · "+V.NextStep()…

        // Apfelbaum: Die Zeile nennt trockene Wurzeln und reife Äpfel, wählt das Werkzeug und holt den Baum ins Bild.
        // Gegossen und gepflückt wird mit dem eigenen Klick auf den Baum.
        for(int guard=0;guard<24&&V.NextStep().Tool!="rest";guard++)Obey(V.NextStep());  // ↳ Wiederholt den Schritt, solange guard<24&&V.NextStep().Tool!="rest"
        decimal held=V.F.Money;  // ↳ Initialisiert held mit V.F.Money
        V.F.Money=400;  // ↳ Setzt V.F.Money auf 400
        var yard=V.By(V.F.Tiles[0].Id)!.At;  // ↳ Initialisiert yard mit V.By(V.F.Tiles[0].Id)!.At
        var plots=from dx in Enumerable.Range(-6,13) from dz in Enumerable.Range(-6,13) let cell=new Cell(yard.X+dx,yard.Z+dz) orderby Math.Abs(dx)+Math.Abs(dz) select cell;  // ↳ Initialisiert plots mit from dx in Enumerable.Range(-6,13) from dz…
        Must(plots.Any(p=>V.Build("apple",p).Ok),"Kein Platz für den Apfelbaum");  // ↳ Prüft „Kein Platz für den Apfelbaum“
        PassTime();  // ↳ Ruft PassTime auf
        V.F.Money=held;  // ↳ Setzt V.F.Money auf held
        var tree=V.S.Trees.Single();  // ↳ Initialisiert tree mit den eindeutigen Treffer aus V.S.Trees
        if(V.F.Weather=="rain")V.F.Weather="sun";  // ↳ Setzt V.F.Weather auf "sun", falls V.F.Weather=="rain"
        // Wartet, bis der Baum nach dem Knopf der Zeile ruhig im Bild steht, und klickt ihn an.
        IEnumerable<int> Reach(string tool){  // ↳ Definiert die lokale Funktion Reach
            spot=default;  // ↳ Setzt spot auf default
            for(int i=0,still=0;i<900&&still<6;i++){  // ↳ Wiederholt den Schritt, solange i<900&&still<6
                yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
                var now=OnScreen(WorldView.Locate(V.By(tree.Id)!));  // ↳ Initialisiert now mit OnScreen(WorldView.Locate(V.By(tree.Id)!))
                still=now.DistanceTo(spot)<.25f&&safe.HasPoint(now)?still+1:0;  // ↳ Setzt still auf je nach now.DistanceTo(spot)<… entweder still+1 oder 0
                spot=now;  // ↳ Setzt spot auf now
            }  // ↳ Ende von Zählschleife
            Must(Tool==tool&&safe.HasPoint(spot),$"Baum nach dem Knopf der Zeile nicht im Bild · {spot} · {Tool}");  // ↳ Prüft Tool==tool&&safe.HasPoint(spot)
            Tap(spot);yield return 0;  // ↳ Ruft Tap mit spot auf
        }  // ↳ Ende von Reach
        tree.Moisture=0;  // ↳ Setzt tree.Moisture auf 0
        foreach(var frame in Calm())yield return frame;  // ↳ Verarbeitet jedes frame aus Calm()
        var roots=V.NextStep();  // ↳ Initialisiert roots mit V.NextStep()
        Must(roots is {Stage:StartStage.Water,Title:"Der Apfelbaum braucht Wasser"}&&roots.Site==tree.Id,"Trockener Baum in der Auskunft · "+roots.Stage+" · "+roots.Title);  // ↳ Prüft roots is {Stage:StartStage.Water…
        foreach(var frame in Line(roots,true))yield return frame;  // ↳ Verarbeitet jedes frame aus Line(roots,true)
        foreach(var frame in Reach("water"))yield return frame;  // ↳ Verarbeitet jedes frame aus Reach("water")
        Must(V.Busy&&V.Player.Jobs.Any(j=>j.Tool=="roots"&&j.Id==tree.Id),$"Baum gießen mit dem eigenen Klick · {Tool} · {Panel} · {spot} · {V.Message}");  // ↳ Prüft V.Busy&&V.Player.Jobs.Any(j=>j…
        PassTime();  // ↳ Ruft PassTime auf
        Must(tree.Moisture>0&&V.NextStep().Site!=tree.Id,"Nach dem Gießen des Baums · "+V.NextStep().Title);  // ↳ Prüft tree.Moisture>0&&V.NextStep()…
        // Ein Baum trägt frühestens nach neun Nächten. Bis Tag 10 folgt der Hof weiter der Auskunft.
        for(int guard=0;guard<300&&(V.F.Day<10||V.NextStep().Tool!="rest");guard++)Obey(V.NextStep());  // ↳ Wiederholt den Schritt, solange guard<300&&(V.F.Day<10||V.NextStep().Tool!…
        Must(V.F.Day>=10,"Hof zu jung für einen tragenden Baum · Tag "+V.F.Day);  // ↳ Prüft V.F.Day>=10
        tree.Days=9;tree.Fruit=4;tree.RipeDay=V.F.Day-2;  // ↳ Setzt tree.Days auf 9
        foreach(var frame in Calm())yield return frame;  // ↳ Verarbeitet jedes frame aus Calm()
        var apples=V.NextStep();  // ↳ Initialisiert apples mit V.NextStep()
        Must(apples is {Stage:StartStage.Ripe,Title:"Der Apfelbaum trägt 4 reife Äpfel"}&&apples.Site==tree.Id&&apples.Detail.EndsWith("In 4 Tagen fallen die Äpfel vom Baum."),  // ↳ Prüft apples is {Stage:StartStage.Ripe…
            "Reife Äpfel in der Auskunft · "+apples.Stage+" · "+apples.Title);  // ↳ Übergibt "Reife Äpfel in der Auskunft · "+apples…
        foreach(var frame in Line(apples,true))yield return frame;  // ↳ Verarbeitet jedes frame aus Line(apples,true)
        foreach(var frame in Reach("harvest"))yield return frame;  // ↳ Verarbeitet jedes frame aus Reach("harvest")
        Must(V.Busy&&V.Player.Jobs.Any(j=>j.Tool=="pick"&&j.Id==tree.Id),$"Äpfel pflücken mit dem eigenen Klick · {Tool} · {Panel} · {spot} · {V.Message}");  // ↳ Prüft V.Busy&&V.Player.Jobs.Any(j=>j…
        PassTime();  // ↳ Ruft PassTime auf
        foreach(var frame in Calm())yield return frame;  // ↳ Verarbeitet jedes frame aus Calm()
        Must(tree.Fruit==0&&V.F.Amount("apple")==4&&V.NextStep().Site!=tree.Id,"Nach dem Pflücken · "+V.NextStep().Title);  // ↳ Prüft tree.Fruit==0&&V.F.Amount…

        // Rate: Zwei Tage vor der Fälligkeit und ohne Deckung steht sie vor der Nachtruhe. Die Zeile öffnet die Hofkasse.
        Must(V.SetMoneyRules(new(CreditRisk.Normal,true,false)).Ok&&V.AcceptFinance(V.FinancePlan(CreditAction.Borrow,25,2)).Ok,"Kredit");  // ↳ Prüft „Kredit“
        var loan=V.Bank.Loan!;  // ↳ Initialisiert loan mit V.Bank.Loan!
        for(int guard=0;guard<300&&(V.F.Day<loan.Due-2||V.NextStep().Tool!="rest");guard++)Obey(V.NextStep());  // ↳ Wiederholt den Schritt, solange guard<300&&(V.F.Day<loan.Due-2||V.NextStep…
        Must(V.F.Day==loan.Due-2&&V.Bank.Loan==loan,"Zwei Tage vor der Rate");  // ↳ Prüft „Zwei Tage vor der Rate“
        V.F.Money=loan.Next.Total-3;  // ↳ Setzt V.F.Money auf loan.Next.Total-3
        foreach(var frame in Calm())yield return frame;  // ↳ Verarbeitet jedes frame aus Calm()
        var rate=V.NextStep();  // ↳ Initialisiert rate mit V.NextStep()
        Must(rate is {Stage:StartStage.Bank,Title:"Für die Rate fehlen 3,00 €"},"Rate in der Auskunft · "+rate.Stage+" · "+rate.Title);  // ↳ Prüft rate is {Stage:StartStage.Bank…
        foreach(var frame in Line(rate,true))yield return frame;  // ↳ Verarbeitet jedes frame aus Line(rate,true)
        Must(V.Bank.Loan==loan&&V.F.Money==loan.Next.Total-3,"Die Zeile zahlt keine Rate");  // ↳ Prüft „Die Zeile zahlt keine Rate“

        // Gespeichert und geladen. Danach lässt sich die Zeile abschalten und wieder einschalten. Experten sehen sie nicht.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));  // ↳ Ruft LoadWorld auf
        foreach(var frame in Calm())yield return frame;  // ↳ Verarbeitet jedes frame aus Calm()
        Must(V.NextStep()==rate&&Ui.StartLine==rate.Title&&Ui.StartHead=="HEUTE AM HOF","Zeile nach dem Laden · "+Ui.StartLine);  // ↳ Prüft V.NextStep()==rate&&Ui.StartLine…
        Hit("Schritt ausblenden");yield return 0;  // ↳ Löst „Schritt ausblenden“ im Test aus
        Must(!V.HelpState.Prompt&&Note.Contains("Unterstützung"),"Zeile im Hofalltag abschalten");  // ↳ Prüft „Zeile im Hofalltag abschalten“
        foreach(var frame in Calm())yield return frame;  // ↳ Verarbeitet jedes frame aus Calm()
        Must(Ui.StartLine==""&&!Ui.HasAction("Nächster Schritt"),"Abgeschaltete Zeile im Hofalltag");  // ↳ Prüft „Abgeschaltete Zeile im Hofalltag“
        UpdateGuidance(()=>V.ConfigureGuide(V.HelpState with{Prompt=true,Level=HelpLevel.Experte}));  // ↳ Ruft UpdateGuidance auf
        foreach(var frame in Calm())yield return frame;  // ↳ Verarbeitet jedes frame aus Calm()
        Must(Ui.StartLine==""&&!Ui.HasAction("Nächster Schritt"),"Zeile für Experten");  // ↳ Prüft „Zeile für Experten“
        UpdateGuidance(()=>V.ConfigureGuide(V.HelpState with{Level=HelpLevel.Standard}));  // ↳ Ruft UpdateGuidance auf
        foreach(var frame in Calm())yield return frame;  // ↳ Verarbeitet jedes frame aus Calm()
        Must(Ui.StartLine==rate.Title&&Ui.HasAction("Nächster Schritt"),"Zeile wieder eingeschaltet · "+Ui.StartLine);  // ↳ Prüft Ui.StartLine==rate.Title&&Ui…
        GD.Print($"OK HOFALLTAG 3D · {seen.Count} Zeilen mit eigenem Ziel · {string.Join(" › ",seen)} · {regions} Bedienziele ohne Überlagerung · ",  // ↳ Gibt $"OK HOFALLTAG 3D · {seen.Count}… aus
            $"{days} Tage Alltag ohne Eingriff, Kasse danach {Euro.Show(purse)} · Leerlauf höchstens {idle} Bytes je Bild, {asked} Auskünfte in 12 Sekunden · ",  // ↳ Übergibt $"{days} Tage Alltag ohne Eingriff, Kasse…
            "die Zeile wählt Werkzeuge und öffnet Fenster, gejätet, gefüttert, gesammelt, gekauft und gezahlt wird nur mit dem eigenen Klick · ",  // ↳ Übergibt "die Zeile wählt Werkzeuge und öffnet…
            "Apfelbaum mit trockenen Wurzeln und reifen Äpfeln: gegossen und gepflückt mit dem eigenen Klick auf den Baum · Speichern und Laden, abschaltbar, nicht für Experten");  // ↳ Übergibt "Apfelbaum mit trockenen Wurzeln und…
    }  // ↳ Ende von RoutineChecks

    // Spielt ohne Oberfläche weiter: führt wie ein Spieler den Befehl aus, den die Auskunft nennt, und wartet die Arbeit ab.
    void Obey(StartStep step){  // ↳ Definiert die Aktion Obey
        Trade Sale(){  // ↳ Definiert die lokale Funktion Sale
            var lot=V.S.Lots.Where(l=>V.Uncommitted(l)>0).OrderBy(l=>l.Until).First();  // ↳ Initialisiert lot mit V.S.Lots.Where(l=>V.Uncommitted(l)>0)…
            return V.Offer(V.Market.Id,lot.K,lot.Q,Math.Min(V.AvailableStock(lot.K,lot.Q),V.TransportLimit(false))) ?? throw new InvalidOperationException("Kein Angebot am Dorfmarkt");  // ↳ Liefert V.Offer(V.Market.Id… oder ersatzweise throw new InvalidOpe…
        }  // ↳ Ende von Sale
        // Im Stall erledigt der Spieler den einen Handgriff, den das Fenster hervorhebt. Der Stall nimmt je Gang eine Arbeit an.
        Bloom.Result Care(){  // ↳ Definiert die lokale Funktion Care
            if(V.HerdAt(step.Site) is {} herd)return V.Lacking(herd)>0?V.Herding(herd.Id,"pas_water"):V.Herding(herd.Id,"pas_hay",units:1);  // ↳ Im Offenstall zuerst die Tränke, sonst ein Heuballen (BP-052.02).
            var flock=V.S.Flocks.Single(f=>f.Id==step.Site);  // ↳ Initialisiert flock mit den eindeutigen Treffer aus V.S.Flocks
            if(step.Stage==StartStage.Eggs)return V.Poultry(flock.Id,"collect");  // ↳ Liefert V.Poultry(flock.Id,"collect"), falls step.Stage==StartStage.Eggs
            if(flock.Feed<flock.Need&&V.F.Items["wheat"]>=flock.Need-flock.Feed)return V.Poultry(flock.Id,"feed");  // ↳ Liefert V.Poultry(flock.Id,"feed"), falls flock.Feed<flock.Need&&V.F.Items["wheat"…
            if(flock.Water<flock.Need&&V.S.Water.Can+V.S.Water.Well>=flock.Need-flock.Water)return V.Poultry(flock.Id,"water");  // ↳ Liefert V.Poultry(flock.Id,"water"), falls flock.Water<flock.Need&&V.S.Water.Can+V…
            return Bloom.Result.No("Im Stall ließ sich nichts auffüllen.");  // ↳ Liefert Bloom.Result.No("Im Stall ließ sich nichts…
        }  // ↳ Ende von Care
        var result=step.Tool switch{  // ↳ Initialisiert result mit den passenden Fall für step.Tool
            "hoe"=>V.Order("hoe",V.BedSpot() ?? throw new InvalidOperationException("Keine freie Wiese am Haus")),  // ↳ Für "hoe" gilt V.Order("hoe",V.BedSpot() ?? throw new…
            "sow"=>V.Order("sow",V.By(step.Site)!.At,V.F.Seeds.Keys.First(k=>Valley.Content.Crop(k)&&V.FreeSeed(k)>0)),  // ↳ Für "sow" gilt V.Order("sow",V.By(step.Site)!.At,V.F…
            "water" or "harvest" or "weed"=>V.Order(step.Tool,V.By(step.Site)!.At),  // ↳ Für "water" or "harvest" or… gilt V.Order(step.Tool,V.By(step.Site)!.At)
            "rest"=>V.Finish(),  // ↳ Für "rest" gilt V.Finish()
            "coop"=>Care(),  // ↳ Für "coop" gilt Care()
            "hive"=>V.Beekeeping(step.Site,"bee_feed"),  // ↳ Am Bienenstand mit knappem Vorrat gibt die Probe Winterfutter (BP-052.01).
            "shop" when step.Stage==StartStage.Stock=>V.Ship(Sale()),  // ↳ Für "shop" gilt V.Ship(Sale())
            "shop" when step.Stage==StartStage.Pickup=>V.CollectGoods(),  // ↳ Für "shop" gilt V.CollectGoods()
            "shop" when step.Item!=""=>V.Checkout(V.QuoteBasket([new(step.Item,step.Units)])),  // ↳ Für "shop" gilt V.Checkout(V.QuoteBasket([new(step.Item…
            "shop" when step is {Stage:StartStage.SeedShop,Item:""}=>V.Game.Gift(),  // ↳ Für "shop" gilt V.Game.Gift()
            ""=>Bloom.Result.Yes(""),  // ↳ Für "" gilt Bloom.Result.Yes("")
            _=>throw new InvalidOperationException("Die Probe kennt den Schritt nicht · "+step.Stage)  // ↳ Für _ gilt throw new InvalidOperationException("Die…
        };  // ↳ Ende von Obey
        Must(result.Ok,"Befehl abgelehnt · "+step.Stage+" · "+result.Message);  // ↳ Prüft result.Ok
        PassTime();  // ↳ Ruft PassTime auf
    }  // ↳ Ende von Obey

    // Zweiter Abschnitt: Vom ersten Verkauf zum laufenden Hof. Geführt klickt die Probe wieder nur, was das Spiel markiert.
    // Geld bewegt sich dabei allein durch den eigenen Klick auf „Direkt bestellen“ und durch den Verkauf.
    IEnumerable<int> StoreGuideChecks(byte[] saved){  // ↳ Prüft manuelle Umwege unabhängig vom vollständig geführten Lauf.
        LoadWorld(ValleyStore.Decode(saved));Open("");yield return 0;yield return 0;  // ↳ Lädt den Hof unmittelbar vor dem Lernwegkauf.
        decimal cash=V.F.Money;  // ↳ Kein Reiterwechsel darf Geld bewegen.
        Hit("Handel");yield return 0;Hit("Einkauf radish");yield return 0;yield return 0;  // ↳ Erstellt den Saatentwurf erneut im geladenen Lernweg.
        Must(Ui.Pointer.Label=="Fachmarkt bezahlen","Kaufziel nach dem Laden");  // ↳ Der Entwurf startet bei der Freigabe.
        Hit("Lieferplan");yield return 0;yield return 0;  // ↳ Verlässt die Kasse vor der Zahlung.
        Must(Ui.Pointer.Label=="Marktkorb"&&Ui.HasAction("Marktkorb")&&!Ui.HasAction("Fachmarkt bezahlen"),"Lernweg zeigt zum Warenkorb");  // ↳ Keine Markierung auf einem verdeckten Ziel.
        Hit("Marktkorb");yield return 0;Hit("Warenkorbpreise");yield return 0;yield return 0;  // ↳ Prüft auch die Preisaufschlüsselung.
        Must(Ui.Pointer.Label=="Zurück zum Warenkorb"&&V.F.Money==cash,"Lernweg verlässt die Preisansicht ohne Zahlung");  // ↳ Nur der Rückweg ist sinnvoll.
        Hit("Zurück zum Warenkorb");yield return 0;Hit("Fachmarkt bezahlen");yield return 0;  // ↳ Bezahlt erst nach dem Rücksprung zum Beleg.
        Hit("Marktartikel");yield return 0;yield return 0;  // ↳ Öffnet die Suche statt des bezahlten Belegs.
        Must(Ui.Pointer.Label=="Marktkorb"&&Ui.HasAction("Marktkorb")&&!Ui.HasAction("Abholung starten"),"Lernweg zeigt zur Abholung");  // ↳ Keine vorzeitige Transportfreigabe.
        Hit("Marktkorb");yield return 0;yield return 0;  // ↳ Der nächste geführte Klick öffnet den Beleg.
        Must(Ui.Pointer.Label=="Abholung starten"&&Ui.HasAction("Abholung starten")&&V.PendingPurchase is {Carrier:<0}&&V.F.Money<cash,"Bezahlte Ware wartet an der Ausgabe");  // ↳ Die Freigabe zum Transport erfolgt separat.
        GD.Print("OK MARKTWEG 3D · geladener Lernweg, Lieferplan, Preise, Warenkorb, Zahlung und Abholung");  // ↳ Trennt die manuellen Umwege von der Klickzahl des geführten Laufs.
    }  // ↳ Verändert den ursprünglich geprüften Lernweg nicht.
    // Unter zwölf Verkäufen baut der Spieler nach „Dein Hof läuft“ ein leeres Beet über „Abbauen“ ab. Die Zeile bleibt beim Alltag,
    // statt wieder „Lege ein weiteres Beet an“ und die Einstiegsziele zu nennen. Die Karte und der Lernweg kehren nicht zurück (BP-136.09).
    IEnumerable<int> LeanChecks(){
        var kept=ValleyStore.Encode(V);  // ↳ Danach geht die Probe auf dem unveränderten Hof weiter.
        var spare=V.F.Tiles.FirstOrDefault(t=>V.CanRemoveSite(t.Id).Ok);  // ↳ Ein abgeerntetes Beet ohne Auftrag.
        Must(spare!=null&&V.F.Stats["sold"]<Valley.SeasonedSales&&V.F.Settled==0,"Leeres Beet auf dem laufenden Hof");  // ↳ Laufend nur über drei Beete und den Einkauf.
        Inspect(spare!.Id,false);yield return 0;Hit("Abbauen");yield return 0;Hit("Bestätigen");yield return 0;  // ↳ Der echte zweistufige Abbauweg im Fenster des Beets.
        Open("");NoteTime=0;yield return 0;yield return 0;  // ↳ Zurück zur Hofansicht ohne Meldung über der Zeile.
        var step=V.NextStep();  // ↳ Die Auskunft nach dem Abbau.
        Must(V.F.Tiles.Count==Valley.StarterBeds-1&&V.Established&&V.F.Settled==V.F.Day&&step.Stage!=StartStage.Expand&&!Ui.Celebrating&&V.Lesson==null&&  // ↳ Kein Ausbauschritt, keine Karte, kein Lernweg.
            Ui.StartLine==step.Title&&(step.Waiting||Ui.StartHead=="HEUTE AM HOF"&&Ui.HasAction("Nächster Schritt")),"Zeile nach dem Abbau eines Beets · "+Ui.StartHead+" · "+Ui.StartLine);  // ↳ Statt „BEETE 2/3“ steht weiter der Alltag.
        LoadWorld(ValleyStore.Decode(kept));Open("");yield return 0;yield return 0;  // ↳ Hof vor dem Abbau für die übrigen Proben.
    }  // ↳ Ende von LeanChecks

    IEnumerable<int> GrowthChecks(){  // ↳ Definiert GrowthChecks mit Rückgabetyp IEnumerable<int>
        phase="Hofaufbau";  // ↳ Setzt phase auf "Hofaufbau"
        byte[]? storeLesson=null;  // ↳ Sichert später die Ausgangslage für die getrennte Reiterprobe.
        decimal start=V.F.Money;  // ↳ Initialisiert start mit V.F.Money
        Must(Ui.Celebrating&&V.HasSold&&!V.Established&&V.HelpState.Course=="start","Ausgangslage nach dem ersten Verkauf");  // ↳ Prüft „Ausgangslage nach dem ersten Verkauf“
        Hit("Erfolg Weg");yield return 0;yield return 0;  // ↳ Löst „Erfolg Weg“ im Test aus
        Must(Ui.StartGuided&&!Ui.FirstSaleGuided&&V.HelpState.Course=="grow"&&!Ui.Celebrating&&!Ui.HasAction("Erfolg Weg")&&Ui.Pointer is {Kind:Hud.AimKind.Control,Label:"Beete"}&&  // ↳ Prüft „Erfolgskarte startet den zweiten Lernweg“
            V.F.Money==start&&!V.Busy&&V.F.Tiles.Count==1,"Erfolgskarte startet den zweiten Lernweg");  // ↳ Verknüpft die Teilausdrücke mit ==
        int regions=Ui.AuditPremium();  // ↳ Initialisiert regions mit Ui.AuditPremium()
        int clicks=0,waits=0,shown=0;  // ↳ Legt clicks, waits, shown vom Typ int an
        decimal spent=0;  // ↳ Initialisiert spent mit 0
        bool fetched=false,away=false;  // ↳ Legt fetched, away vom Typ bool an
        var path=new List<string>();  // ↳ Initialisiert path mit ein neues Objekt vom Typ List<string>
        int ahead=0;  // ↳ Zählt Bilder, in denen der Lernweg schon während der Beetarbeit bei der Aussaat steht (BP-136.09).
        bool stopped=false;  // ↳ Einmal bricht die Probe die bestellten Beete mit „Stopp“ ab (BP-136.09).
        for(int guard=0;guard<400&&!V.Established;guard++){  // ↳ Wiederholt den Schritt, solange guard<400&&!V.Established
            var step=V.NextStep();  // ↳ Initialisiert step mit V.NextStep()
            var aim=Ui.Pointer;  // ↳ Initialisiert aim mit Ui.Pointer
            // Lernband und Zeiger widersprechen sich nicht: Zeigt der Pfeil auf „Saatgut“, verlangt der Lernweg keine Beete mehr.
            Must(!(V.Lesson?.Topic=="garden"&&aim is {Kind:Hud.AimKind.Control,Label:"Saatgut"}),"Lernweg verlangt Beete, während der Zeiger zur Aussaat führt");  // ↳ Das Band oben nennt sonst noch „weitere Beete“.
            if(V.Lesson?.Topic=="sow"&&V.F.Tiles.Count<Valley.StarterBeds)ahead++;  // ↳ Bestellte Beete werden noch gegraben, der Lernweg steht schon bei der Aussaat.
            if(!stopped&&ahead>0&&Ui.HasAction("Stopp")){  // ↳ Beim ersten Mal bricht die Probe die bestellten Beete neben der Hofperson ab.
                stopped=true;decimal held=V.F.Money;  // ↳ Kasse vor dem Abbruch.
                Hit("Stopp");yield return 0;yield return 0;  // ↳ Wie ein Klick auf „Stopp“.
                Must(V.Lesson?.Topic=="garden"&&!V.Player.Jobs.Any(j=>j.Tool=="hoe")&&V.NextStep().Tool=="hoe"&&V.F.Money==held,"Nach „Stopp“ nennt der Lernweg wieder die Beete · "+V.Lesson?.Topic);  // ↳ Lernweg und Zeile verlangen wieder Beete, gebucht wird nichts.
                NoteTime=0;yield return 0;yield return 0;  // ↳ Die Rückmeldung zum Abbruch weicht dem Band.
                Must(Ui.HasAction("Lernschritt")&&!(Ui.Pointer is {Kind:Hud.AimKind.Control,Label:"Saatgut"}),"Band und Zeiger nach „Stopp“ · "+Ui.Pointer.Label);  // ↳ Das Band nennt den Beetschritt, der Zeiger führt nicht zur Aussaat.
                continue;  // ↳ Danach legt die Probe die Beete erneut über die markierten Ziele an.
            }  // ↳ Ende des Abbruchs
            if(aim.Kind==Hud.AimKind.None||!Ui.PointerBounds.HasArea()){  // ↳ Führt den Zweig aus, wenn aim.Kind==Hud.AimKind.None||!Ui…
                // Ein Beet außerhalb des Bildes oder unter der Hinweiszeile: Die Zeile bietet an, es zu zeigen.
                if(Ui.PointerHidden){  // ↳ Führt den Zweig aus, wenn Ui.PointerHidden
                    // Eine frische Rückmeldung steht kurz an derselben Stelle. Danach folgt das Angebot.
                    NoteTime=0;yield return 0;yield return 0;  // ↳ Setzt NoteTime auf 0
                    Must(Ui.HasAction("Ziel zeigen")&&Ui.StartLine==step.Title,"Verdecktes Ziel ohne Angebot · "+step.Stage);  // ↳ Prüft Ui.HasAction("Ziel zeigen")&&Ui…
                    Hit("Ziel zeigen");shown++;  // ↳ Löst „Ziel zeigen“ im Test aus
                    for(int i=0;i<240&&(Ui.PointerHidden||!Ui.PointerBounds.HasArea());i++)yield return 0;  // ↳ Wiederholt den Schritt, solange i<240&&(Ui.PointerHidden||!Ui…
                    Must(!Ui.PointerHidden&&Ui.PointerBounds.HasArea(),"Ziel bleibt außerhalb des Bildes · "+step.Stage);  // ↳ Prüft !Ui.PointerHidden&&Ui…
                    continue;  // ↳ Wechselt zum nächsten Durchlauf
                }  // ↳ Ende von Bedingung Ui.PointerHidden
                Must(V.Busy||V.Resting,"Kein Ziel ohne laufende Arbeit · "+step.Stage+" · "+Panel);  // ↳ Prüft V.Busy||V.Resting
                NoteTime=0;yield return 0;yield return 0;  // ↳ Setzt NoteTime auf 0
                Must(V.Resting||Ui.StartLine==V.NextStep().Title,"Wartezeit ohne Erklärung · "+V.NextStep().Stage+" · "+Ui.StartLine);  // ↳ Prüft V.Resting||Ui.StartLine==V…
                if(step.Stage==StartStage.PickupWork){fetched=true;Must(V.PendingPurchase is {Carrier:0}&&!V.HasBought,"Abholung läuft nicht");}  // ↳ Führt den Zweig aus, wenn step.Stage==StartStage.PickupWork
                waits++;PassTime();NoteTime=0;yield return 0;yield return 0;  // ↳ Erhöht waits um eins
                continue;  // ↳ Wechselt zum nächsten Durchlauf
            }  // ↳ Ende von Bedingung aim.Kind==Hud.AimKind.None||!Ui…
            // Einmal schaut die Probe weg: Das markierte Beet liegt dann außerhalb des Bildes.
            if(!away&&aim.Kind==Hud.AimKind.Bed){  // ↳ Führt den Zweig aus, wenn !away&&aim.Kind==Hud.AimKind.Bed
                away=true;  // ↳ Setzt away auf true
                World.Focus(WorldView.Locate(V.Market),25);  // ↳ Ruft World.Focus auf
                for(int i=0;i<240&&!Ui.PointerHidden;i++)yield return 0;  // ↳ Wiederholt den Schritt, solange i<240&&!Ui.PointerHidden
                Must(Ui.PointerHidden&&!Ui.PointerBounds.HasArea(),"Beet außerhalb des Bildes bleibt markiert");  // ↳ Prüft „Beet außerhalb des Bildes bleibt markiert“
                continue;  // ↳ Wechselt zum nächsten Durchlauf
            }  // ↳ Ende von Bedingung !away&&aim.Kind==Hud.AimKind.Bed
            var box=Ui.PointerBounds;  // ↳ Initialisiert box mit Ui.PointerBounds
            string name=aim.Kind switch{Hud.AimKind.Control=>aim.Label,Hud.AimKind.Bed=>"Beet",_=>"Wiese"};  // ↳ Initialisiert name mit den passenden Fall für aim.Kind
            Must(aim.Caption!="","Ziel ohne Beschriftung · "+name);  // ↳ Prüft aim.Caption!=""
            decimal cash=V.F.Money;  // ↳ Initialisiert cash mit V.F.Money
            if(aim.Kind==Hud.AimKind.Control&&Ui.HasAction(aim.Label))Must((Ui.ModeOf(aim.Label)&FaceMode.Attention)!=0,"Markierte Schaltfläche ohne Aufmerksamkeitsmarke · "+name);  // ↳ Prüft (Ui.ModeOf(aim.Label)&FaceMode…, falls aim.Kind==Hud.AimKind.Control&&Ui…
            if(aim.Kind==Hud.AimKind.Control)Must(Ui.Click(box.GetCenter()),"Markierte Schaltfläche reagiert nicht · "+name);  // ↳ Prüft Ui.Click(box.GetCenter()), falls aim.Kind==Hud.AimKind.Control
            else Tap(box.GetCenter());  // ↳ Führt den Alternativzweig aus
            clicks++;  // ↳ Erhöht clicks um eins
            if(path.Count==0||path[^1]!=name)path.Add(name);  // ↳ Ergänzt name in path, falls path.Count==0||path[^1]!=name
            yield return 0;yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
            if(name=="Fachmarkt bezahlen"){  // ↳ Führt den Zweig aus, wenn name=="Fachmarkt bezahlen"
                spent+=cash-V.F.Money;  // ↳ Ergänzt spent um cash-V.F.Money
                Must(spent>0&&V.PendingPurchase is {FromShop:true,Carrier:<0}&&!V.HasBought,"Bezahlung im Fachmarkt");  // ↳ Prüft „Bezahlung im Fachmarkt“
                regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
            }else Must(V.F.Money==cash,"Die Führung hat gebucht · "+name);  // ↳ Ende von Bedingung name=="Fachmarkt bezahlen"
            if(name=="Einkauf radish")storeLesson=ValleyStore.Encode(V);  // ↳ Hält den Lernweg vor der ersten echten Zahlung fest.
            if(name=="Einkauf radish")Must(Panel=="shop"&&V.PendingPurchase==null&&Ui.Pointer.Label=="Fachmarkt bezahlen","Der Preis öffnet nur den Fachmarkt");  // ↳ Prüft „Der Preis öffnet nur den Fachmarkt“, falls name=="Einkauf radish"
        }  // ↳ Ende von Zählschleife
        Must(V.Established&&spent>0&&fetched&&shown>0&&V.HasBought&&V.F.Tiles.Count>=Valley.StarterBeds&&V.F.Stats["sold"]>=Valley.StarterSales&&waits>=5,"Kein laufender Hof über die markierten Ziele");  // ↳ Prüft „Kein laufender Hof über die markierten Ziele“
        Must(ahead>0,"Lernweg wartet auf fertige Beete");  // ↳ Mit den bestellten Beeten geht der Lernweg wie die Zeile zur Aussaat (BP-136.09).
        Must(stopped,"Abbruch der bestellten Beete nicht geprüft");  // ↳ „Stopp“ stand während der Beetarbeit bereit (BP-136.09).
        foreach(string must in new[]{"Beete","Wiese","Beete anlegen","Saatgut","Beet","Handel","Einkauf radish","Fachmarkt bezahlen","Abholung starten","Ausruhen","Ernten","Zum Markt bringen"})  // ↳ Verarbeitet jedes must aus new[]{"Beete","Wiese","Beete anlegen"…
            Must(path.Contains(must),"Weg ohne "+must+" · "+string.Join(" › ",path));  // ↳ Prüft path.Contains(must)
        for(int i=0;i<12&&V.Lesson!=null;i++)yield return 0;  // ↳ Wiederholt den Schritt, solange i<12&&V.Lesson!=null
        NoteTime=0;yield return 0;yield return 0;  // ↳ Setzt NoteTime auf 0
        var done=V.HelpState;  // ↳ Initialisiert done mit V.HelpState
        Must(V.Lesson==null&&done.Steps["grow"]==Valley.Courses["grow"].Steps.Length&&done.Progress("grow").Skipped==0,"Zweiter Lernweg endet nicht mit dem laufenden Hof");  // ↳ Prüft „Zweiter Lernweg endet nicht mit dem laufenden Hof“
        Must(Ui.Celebrating&&Ui.HasAction("Aufbau Chronik")&&Ui.HasAction("Aufbau Möglichkeiten")&&Ui.HasAction("Aufbau Lernwege")&&Ui.HasAction("Aufbau schließen")&&  // ↳ Prüft „Karte zum laufenden Hof“
            !Ui.HasAction("Erfolg Weg")&&Ui.Pointer.Kind==Hud.AimKind.None&&!Ui.HasAction("Nächster Schritt"),"Karte zum laufenden Hof");  // ↳ Ergänzt die Argumente von Must
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
        decimal settled=V.F.Money;  // ↳ Initialisiert settled mit V.F.Money
        int day=V.F.Day;  // ↳ Initialisiert day mit V.F.Day
        Must(Ui.HasAction("Aufbau Sorte")&&Ui.HasAction("Aufbau Dorf")&&Ui.HasAction("Aufbau Wasser"),"Drei freiwillige Wege auf der Aufbaukarte");  // ↳ Die bisherigen Ausgänge bleiben parallel erreichbar.
        Hit("Aufbau Chronik");yield return 0;yield return 0;  // ↳ Löst „Aufbau Chronik“ im Test aus
        Must(Panel=="ledger"&&!Ui.Celebrating&&V.F.Money==settled,"Karte öffnet die Hofchronik");  // ↳ Prüft „Karte öffnet die Hofchronik“
        Open("");NoteTime=0;yield return 0;yield return 0;  // ↳ Ruft Open mit "" auf
        // Der Zeiger endet mit dem Hofaufbau. Die Zeile bleibt und nennt, was heute am Hof ansteht.
        var today=V.NextStep();  // ↳ Initialisiert today mit V.NextStep()
        Must(!Ui.Celebrating&&!Ui.HasAction("Aufbau Chronik")&&Ui.Pointer.Kind==Hud.AimKind.None&&!Ui.StartGuided&&Ui.StartLine==today.Title&&  // ↳ Prüft !Ui.Celebrating&&!Ui.HasAction…
            (today.Waiting||Ui.StartHead=="HEUTE AM HOF"&&Ui.HasAction("Nächster Schritt")),"Zeile nach dem Hofaufbau · "+Ui.StartHead+" · "+Ui.StartLine);  // ↳ Ergänzt die Argumente von Must
        // Gespeichert und geladen: Der Hof gilt weiter als eingespielt, die Karte kehrt nicht zurück, die Zeile nennt denselben Schritt.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Open("");yield return 0;yield return 0;  // ↳ Ruft LoadWorld auf
        Must(V.Established&&!Ui.Celebrating&&V.NextStep()==today&&Ui.StartLine==today.Title,"Laufender Hof nach dem Laden · "+Ui.StartLine);  // ↳ Prüft V.Established&&!Ui…
        foreach(var frame in LeanChecks())yield return frame;  // ↳ Ein Beet abbauen, danach gilt wieder der unveränderte Hof (BP-136.09).
        foreach(var frame in GoalChecks())yield return frame;  // ↳ Der laufende Hof bietet denselben Einstieg auch nach dem Laden an.
        foreach(var frame in PeaGoalChecks())yield return frame;  // ↳ Prüft nach den allgemeinen Hofzielen die Rückkehr zum Erbsenbeet.
        foreach(var frame in RoutineChecks())yield return frame;  // ↳ Verarbeitet jedes frame aus RoutineChecks()
        foreach(var frame in StoreGuideChecks(storeLesson!))yield return frame;  // ↳ Lädt erst nach der Prüfung aller markierten Ziele den früheren Kaufzeitpunkt.

        // Frei gespielt: Ohne Lernweg führt die Zeile durch denselben Abschnitt. Sie wählt Werkzeuge und öffnet Fenster, mehr nicht.
        LoadWorld(Valley.Create(263));Open("");yield return 0;yield return 0;  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        Hit("Einstieg frei");yield return 0;yield return 0;  // ↳ Löst „Einstieg frei“ im Test aus
        for(int guard=0;guard<60&&!V.HasSold;guard++)Obey(V.NextStep());  // ↳ Wiederholt den Schritt, solange guard<60&&!V.HasSold
        Must(V.HasSold&&V.HelpState.Course=="","Freier Hof ohne ersten Verkauf");  // ↳ Prüft „Freier Hof ohne ersten Verkauf“
        NoteTime=0;yield return 0;yield return 0;  // ↳ Setzt NoteTime auf 0
        Must(Ui.Celebrating&&!Ui.HasAction("Nächster Schritt")&&Ui.StartLine=="","Erfolgskarte im freien Spiel");  // ↳ Prüft „Erfolgskarte im freien Spiel“
        Hit("Erfolg schließen");yield return 0;yield return 0;  // ↳ Löst „Erfolg schließen“ im Test aus
        Must(!Ui.Celebrating&&Ui.StartLine=="Lege 2 weitere Beete an"&&Ui.StartHead=="BEETE 1/3   ·   EINKAUF 0/1   ·   VERKAUFT 1/4"&&  // ↳ Prüft !Ui.Celebrating&&Ui.StartLine=…
            Ui.HasAction("Nächster Schritt")&&Ui.HasAction("Einstieg zeigen")&&Ui.HasAction("Schritt ausblenden")&&Ui.Pointer.Kind==Hud.AimKind.None,  // ↳ Ruft Ui.HasAction mit "Nächster Schritt" auf
            "Zeile nach dem ersten Verkauf · "+Ui.StartLine+" · "+Ui.StartHead);  // ↳ Übergibt "Zeile nach dem ersten Verkauf · "+Ui…
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
        decimal free=V.F.Money;  // ↳ Initialisiert free mit V.F.Money
        Hit("Nächster Schritt");yield return 0;yield return 0;  // ↳ Löst „Nächster Schritt“ im Test aus
        Must(Tool=="hoe"&&Draft==null&&!V.Busy&&V.F.Tiles.Count==1&&V.F.Money==free,"Die Zeile legt kein Beet an");  // ↳ Prüft „Die Zeile legt kein Beet an“
        Open("");SwitchTool("look");yield return 0;yield return 0;  // ↳ Ruft Open mit "" auf
        for(int guard=0;guard<60&&V.NextStep().Stage!=StartStage.Buy;guard++)Obey(V.NextStep());  // ↳ Wiederholt den Schritt, solange guard<60&&V.NextStep().Stage!=StartStage…
        var buy=V.NextStep();  // ↳ Initialisiert buy mit V.NextStep()
        NoteTime=0;Open("");SwitchTool("look");yield return 0;yield return 0;  // ↳ Setzt NoteTime auf 0
        Must(buy is {Stage:StartStage.Buy,Item:"radish"}&&Ui.StartLine=="Kaufe Saatgut nach"&&Ui.StartHead=="✓ BEETE   ·   EINKAUF 0/1   ·   VERKAUFT 1/4"&&Ui.HasAction("Nächster Schritt"),  // ↳ Prüft buy is {Stage:StartStage.Buy…
            "Zeile zum Einkauf · "+buy.Stage+" · "+Ui.StartLine+" · "+Ui.StartHead);  // ↳ Übergibt "Zeile zum Einkauf · "+buy.Stage+" · "+Ui…
        // Knappe Kasse: Die Zeile legt nur auf die Liste, was sich bezahlen lässt. „Direkt bestellen“ bleibt damit frei.
        var roomy=ValleyStore.Encode(V);  // ↳ Initialisiert roomy mit ValleyStore.Encode(V)
        foreach(string key in V.F.Seeds.Keys.ToList())V.F.Seeds[key]=0;  // ↳ Verarbeitet jedes key aus V.F.Seeds.Keys.ToList()
        V.F.Money=V.ShelfPrice("radish",2);  // ↳ Setzt V.F.Money auf V.ShelfPrice("radish",2)
        var scant=V.NextStep();  // ↳ Initialisiert scant mit V.NextStep()
        yield return 0;yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
        Must(scant is {Stage:StartStage.Buy,Item:"radish",Units:2}&&V.F.Tiles.Count==Valley.StarterBeds&&Ui.HasAction("Nächster Schritt"),  // ↳ Prüft scant is {Stage:StartStage.Buy…
            "Kaufmenge bei knapper Kasse · "+scant.Stage+" · "+scant.Units);  // ↳ Übergibt "Kaufmenge bei knapper Kasse · "+scant…
        Hit("Nächster Schritt");yield return 0;yield return 0;  // ↳ Löst „Nächster Schritt“ im Test aus
        Must(Panel=="shop"&&Ui.HasAction("Fachmarkt bezahlen")&&Ui.HasAction("Position radish")&&V.PendingPurchase==null,"Entwurf über der Kasse");  // ↳ Prüft „Entwurf über der Kasse“
        Hit("Fachmarkt bezahlen");yield return 0;yield return 0;  // ↳ Löst „Fachmarkt bezahlen“ im Test aus
        Must(V.PendingPurchase is {FromShop:true} small&&small.Total()==scant.Units&&V.F.Money==0,"Bestellung bei knapper Kasse");  // ↳ Prüft „Bestellung bei knapper Kasse“
        LoadWorld(ValleyStore.Decode(roomy));Open("");SwitchTool("look");  // ↳ Ruft LoadWorld auf
        NoteTime=0;yield return 0;yield return 0;  // ↳ Setzt NoteTime auf 0
        Must(V.NextStep()==buy&&V.PendingPurchase==null&&Ui.StartLine=="Kaufe Saatgut nach"&&Ui.HasAction("Nächster Schritt"),"Stand nach der Kassenprobe · "+Ui.StartLine);  // ↳ Prüft V.NextStep()==buy&&V…
        free=V.F.Money;  // ↳ Setzt free auf V.F.Money
        Hit("Nächster Schritt");yield return 0;yield return 0;  // ↳ Löst „Nächster Schritt“ im Test aus
        Must(Panel=="shop"&&Ui.HasAction("Fachmarkt bezahlen")&&Ui.HasAction("Position radish")&&V.PendingPurchase==null&&V.F.Money==free&&!V.Busy,"Die Zeile kauft nicht selbst");  // ↳ Prüft „Die Zeile kauft nicht selbst“
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
        Hit("Fachmarkt bezahlen");yield return 0;yield return 0;  // ↳ Löst „Fachmarkt bezahlen“ im Test aus
        Must(V.PendingPurchase is {FromShop:true,Carrier:<0} order&&order.Total()==buy.Units&&V.F.Money<free&&Ui.HasAction("Abholung starten"),"Bezahlen mit dem eigenen Klick");  // ↳ Prüft „Bezahlen mit dem eigenen Klick“
        Must(News.First(n=>n.Text.StartsWith("Bezahlt ·")) is {Kind:BulletinKind.Market,Read:true},"Eigene Bezahlung zählt als ungelesene Meldung");  // ↳ Prüft „Eigene Bezahlung zählt als ungelesene Meldung“
        // Mit bezahlter Ware gespeichert und geladen: Die Zeile führt weiter zur Abholung.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Open("");yield return 0;yield return 0;  // ↳ Ruft LoadWorld auf
        Must(V.PendingPurchase!=null&&!Ui.Celebrating&&Ui.StartLine=="Hole deinen Einkauf ab"&&Ui.HasAction("Nächster Schritt"),"Abholung nach dem Laden · "+Ui.StartLine);  // ↳ Prüft V.PendingPurchase!=null&&!Ui…
        Hit("Nächster Schritt");yield return 0;yield return 0;  // ↳ Löst „Nächster Schritt“ im Test aus
        Must(Panel=="shop"&&Ui.HasAction("Abholung starten")&&V.PendingPurchase is {Carrier:<0}&&!V.Busy,"Die Zeile startet keine Abholung");  // ↳ Prüft „Die Zeile startet keine Abholung“
        Hit("Abholung starten");yield return 0;  // ↳ Löst „Abholung starten“ im Test aus
        NoteTime=0;yield return 0;yield return 0;  // ↳ Setzt NoteTime auf 0
        Must(V.Busy&&Panel==""&&Ui.StartLine==V.Player.Name+" holt den Einkauf"&&!Ui.HasAction("Nächster Schritt"),"Abholung ohne Wartehinweis · "+Ui.StartLine);  // ↳ Prüft V.Busy&&Panel==""&&Ui.StartLine=…
        PassTime();NoteTime=0;yield return 0;yield return 0;  // ↳ Ruft PassTime auf
        Must(V.HasBought&&V.PendingPurchase==null&&Ui.StartHead.StartsWith("✓ BEETE   ·   ✓ EINKAUF"),"Einkauf am Haus · "+Ui.StartHead);  // ↳ Prüft V.HasBought&&V.PendingPurchase=…
        // Die Zeile lässt sich abschalten. Der Hinweis nennt, wo sie wieder eingeschaltet wird, und die Wahl bleibt im Spielstand.
        Hit("Schritt ausblenden");yield return 0;  // ↳ Löst „Schritt ausblenden“ im Test aus
        Must(!V.HelpState.Prompt&&Note.Contains("Unterstützung")&&ValleyStore.Decode(ValleyStore.Encode(V)).HelpState is {Prompt:false,Level:HelpLevel.Individuell},"Zeile abschalten");  // ↳ Prüft „Zeile abschalten“
        NoteTime=0;yield return 0;yield return 0;  // ↳ Setzt NoteTime auf 0
        Must(Ui.StartLine==""&&!Ui.HasAction("Nächster Schritt")&&!Ui.HasAction("Schritt ausblenden"),"Abgeschaltete Zeile bleibt stehen");  // ↳ Prüft „Abgeschaltete Zeile bleibt stehen“
        UpdateGuidance(()=>V.ConfigureGuide(V.HelpState with{Prompt=true}));yield return 0;yield return 0;  // ↳ Ruft UpdateGuidance auf
        Must(Ui.HasAction("Nächster Schritt")&&Ui.StartLine==V.NextStep().Title,"Zeile wieder eingeschaltet");  // ↳ Prüft „Zeile wieder eingeschaltet“
        GD.Print($"OK HOFAUFBAU 3D · {clicks} Klicks nur auf markierte Ziele · {string.Join(" › ",path)} · verdecktes Beet {shown}-mal gezeigt · Einkauf {Euro.Show(spent)} · ",  // ↳ Gibt $"OK HOFAUFBAU 3D · {clicks}… aus
            $"Kasse {Euro.Show(start)} → {Euro.Show(settled)} an Tag {day} · {regions} Bedienziele ohne Überlagerung · ",  // ↳ Übergibt $"Kasse {Euro.Show(start)} → {Euro.Show…
            "zweiter Lernweg geht mit den bestellten Beeten wie der Zeiger zur Aussaat und nach „Stopp“ zurück zu den Beeten, Karte zum laufenden Hof, nach „Abbauen“ eines Beets bleibt die Zeile beim Alltag, freie Zeile mit Zielen, Fachmarkt und Abholung nur als Fenster, Kaufmenge bei knapper Kasse, Speichern und Laden, Zeile abschaltbar");  // ↳ Übergibt die geprüften Bedienwege, zuerst den zweiten Lernweg mit den bestellten und den abgebrochenen Beeten.
    }  // ↳ Ende von GrowthChecks
}  // ↳ Ende von Main
