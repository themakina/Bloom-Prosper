using Godot;  // ↳ Importiert Godot

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    // Last client probe. Only the in-memory test world is replaced. No slot is saved.
    IEnumerable<int> LensChecks(){  // ↳ Die wirklichen Shaderwerte nach Rad, Touchpad und Dachausweichbewegung prüfen.
        LoadWorld(Valley.Create(263));Open("");yield return 0;  // ↳ Im isolierten Hof vom Hausdach aus starten.
        const float step=1f/60;var w=World;  // ↳ Die Eingabefolge mit fester Bildzeit nachvollziehen.
        var settings=new VisualSettings();settings.Preset(1);  // ↳ Das gespeicherte Profil unangetastet lassen.
        settings.Select((int)VisualSettings.Key.Scale,2);settings.Select((int)VisualSettings.Key.Motion,1);  // ↳ Nativer Tiefenpfad und weicher Schwenk.
        settings.Select((int)VisualSettings.Key.Focus,1);w.ApplyVisuals(settings);  // ↳ Die Schärfentiefe bewusst aktivieren.
        var pass=(ShaderMaterial)w.Eye.GetNode<MeshInstance3D>("Szenenlicht").MaterialOverride;  // ↳ Werte aus dem tatsächlich gebundenen Material lesen.
        float FocusValue()=>pass.GetShaderParameter("focal_distance").AsSingle();  // ↳ Tiefe der scharfen Ebene in Metern.
        Vector2 Smear()=>pass.GetShaderParameter("motion").AsVector2();  // ↳ Verschiebung der beiden Bewegungsproben.
        var home=WorldView.Locate(V.Home);var point=home+Vector3.Forward*3.9f;  // ↳ Der niedrige freie Orbit würde hier durch das Dach laufen.
        void Pose(float pitch,float angle){  // ↳ Eine freie Kamera ohne Figurenverfolgung ausrichten.
            w.Focus(point,4);w.Pitch=pitch;w.Yaw=angle;w.Camera(V,step,true);w.Display(V,step,false);  // ↳ Dach und Gelände vor der Messung berücksichtigen.
        }  // ↳ Ende der Ausrichtung.
        Pose(.19f,0);float lifted=w.Eye.Position.DistanceTo(w.Look);  // ↳ In der freien Ansicht ist der Blickpunkt am Boden.
        Must(lifted>4.9f,"Ausweichweg über dem Dach fehlt");  // ↳ Eine echte Abweichung vom nominellen Abstand verlangen.
        var before=ValleyStore.Encode(V);KeyPress(Key.F10);yield return 0;  // ↳ Fotos über die wirkliche Taste aktivieren.
        Must(Photo&&!Ui.Visible&&Mathf.Abs(FocusValue()-lifted)<.001f,$"Dachfokus {FocusValue():F3} statt {lifted:F3} m");  // ↳ Der Blickpunkt selbst darf nicht in die Unschärfe geraten.
        Shot("dachfokus");  // ↳ Bei aktivierter Bildprobe das Motiv mit angehobenem Auge ausgeben.
        var cursor=GetViewport().GetVisibleRect().Size*.5f;  // ↳ Zoomanker in der Bildmitte.
        void Send(InputEvent input){  // ↳ Wie im regulären Eingabetest nur während dieser Übergabe Spielereignisse zulassen.
            QaInput=true;try{_Input(input);}finally{QaInput=false;input.Dispose();}  // ↳ Auch bei einer Ausnahme die Eingabesicherung herstellen.
        }  // ↳ Ende der Eingabe.
        Send(new InputEventMouseButton{Position=cursor,ButtonIndex=MouseButton.WheelDown,Factor=4,Pressed=true});  // ↳ In einem schnellen Impuls aus dem Nahbereich fahren.
        Must(w.Distance>5,"Radfahrt aus dem Dach");  // ↳ Der echte Eingabepfad muss die Entfernung verändern.
        int frames=0;  // ↳ Nur wirklich geprüfte Zwischenlagen zählen.
        void Travel(int hz){  // ↳ Schnelle Annäherung und Entfernung mit verschiedenen Zeitschritten.
            for(int i=0;i<hz/3;i++){  // ↳ Ein Drittel einer Sekunde pro Bewegung verfolgen.
                float dt=1f/hz;w.Camera(V,dt);w.Display(V,dt,false);  // ↳ Den aktiven Filter pro Lage mit der Kamera aktualisieren.
                Must(Mathf.Abs(FocusValue()-w.Eye.Position.DistanceTo(w.Look))<.001f&&Smear()==Vector2.Zero,"Schärfe bei "+hz+" Hz");  // ↳ Keine Schwenkspur in einer Fotoaufnahme.
                frames++;  // ↳ Jeder Wert hat die Abstandsprüfung bestanden.
            }  // ↳ Ende der Zwischenlagen.
        }  // ↳ Ende des Zoomabschnitts.
        Travel(30);float outer=w.Distance;  // ↳ Die zweite Eingabe muss die Richtung wechseln.
        Send(new InputEventMagnifyGesture{Position=cursor,Factor=2});Must(w.Distance<outer,"Touchpad zurück");Travel(144);  // ↳ Die Gegenfahrt per Zweifingergeste prüfen.
        KeyPress(Key.F10);yield return 0;Must(!Photo&&Ui.Visible&&FocusValue()==-1,"Fotoeffekt bleibt nach Rückkehr aktiv");  // ↳ Die scharfe Spielansicht und die Oberfläche wiederherstellen.
        Pose(1.1f,0);Pose(1.1f,.03f);Must(Smear()!=Vector2.Zero&&Smear().Length()<.0031f,"Behutsamer Schwenk");  // ↳ Normale Bewegung bleibt sichtbar und begrenzt.
        w.Eye.RotateObjectLocal(Vector3.Up,Mathf.Pi-.02f);w.Display(V,step,false);  // ↳ Kurz vor der Gegenrichtung ist die zweidimensionale Projektion wieder sehr klein.
        Must(Smear()==Vector2.Zero,"Kameraschnitt zeichnet nach");  // ↳ Auch ein Richtungswechsel um eine halbe Drehung ist ein Schnitt.
        settings.Select((int)VisualSettings.Key.Focus,0);w.ApplyVisuals(settings);  // ↳ Die Fotooption direkt am Profil ausschalten.
        Pose(.19f,0);KeyPress(Key.F10);yield return 0;Must(FocusValue()==-1&&Smear()==Vector2.Zero,"Foto ohne Unschärfe");  // ↳ Das abgeschaltete Objektiv bleibt ausgeschaltet.
        Shot("objektiv-neutral");KeyPress(Key.F10);w.ApplyVisuals(Graphics);yield return 0;  // ↳ Die ursprüngliche Grafikeinstellung wiederherstellen.
        Must(before.SequenceEqual(ValleyStore.Encode(V)),"Kameraprüfung ohne Hofänderung");  // ↳ Die Eingabefolge darf keine Arbeit auslösen.
        GD.Print($"OK OBJEKTIV · Dachabstand {lifted:F3} m statt 4 m, {frames} Zoomlagen, Rad, Touchpad, F10, Schwenk und Schnitt");  // ↳ Die Anzahl geprüfter Zwischenlagen und die echte Dachhöhe angeben.
    }  // ↳ Ende der Objektivprüfung.
    internal void CameraChecks()  // ↳ Definiert die Aktion CameraChecks
    {  // ↳ Beginn von CameraChecks
        if(!Testing)throw new InvalidOperationException("Kameraprobe nur im isolierten Test.");  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls !Testing
        phase="Kamera";  // ↳ Setzt phase auf "Kamera"
        LoadWorld(Valley.Create(263));  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        var w=World;  // ↳ Initialisiert w mit World
        var home=w.GetChildren().OfType<MeshInstance3D>().Single(m=>m.Position.IsEqualApprox(WorldView.Locate(V.Home)));  // ↳ Initialisiert home mit den eindeutigen Treffer aus w.GetChildren()…
        var sky=w.GetChildren().OfType<WeatherView>().Single();  // ↳ Initialisiert sky mit den eindeutigen Treffer aus w.GetChildren()…
        sky.Fly(0,"sun",0,1);var bird=sky.Scout;  // ↳ Ruft sky.Fly auf
        sky.Fly(0,"sun",0,1);Must(sky.Flying&&bird==sky.Scout,"Pause über dem Hof");  // ↳ Ruft sky.Fly auf
        sky.Fly(.1f,"sun",0,1);Must(bird!=sky.Scout&&sky.Scout.Origin.Y>9&&(!pictures||sky.Applied),"Flugbahn");  // ↳ Ruft sky.Fly auf
        sky.Fly(.1f,"rain",0,1);Must(!sky.Flying,"Regenflug");  // ↳ Ruft sky.Fly auf
        sky.Fly(.1f,"sun",3,1);Must(!sky.Flying,"Winter");  // ↳ Ruft sky.Fly auf
        sky.Fly(.1f,"sun",1,0);Must(!sky.Flying,"Nacht");  // ↳ Ruft sky.Fly auf
        foreach(var site in V.S.Sites.Where(s=>s.Kind is "hut" or "house" or "well" or "market" or "inn")){  // ↳ Verarbeitet jedes site aus V.S.Sites.Where(s=>s.Kind is "hut" or…
            var part=w.GetChildren().OfType<MeshInstance3D>().Single(m=>m.Position.IsEqualApprox(WorldView.Locate(site)));  // ↳ Initialisiert part mit den eindeutigen Treffer aus w.GetChildren()…
            var bounds=part.Transform*part.GetAabb();  // ↳ Initialisiert bounds mit part.Transform*part.GetAabb()
            Must(bounds.Size.X<=site.W+.005f&&bounds.Size.Z<=site.D+.005f&&bounds.End.Y>1,"Grundriss "+site.Kind);  // ↳ Prüft bounds.Size.X<=site.W+…
        }  // ↳ Ende von Schleife über V.S.Sites.Where(s=>s.Kind is…
        GD.Print("OK Landhaus · Grundrisse, Flugbewegung, Pause, Regen, Nacht und Winter");  // ↳ Gibt "OK Landhaus · Grundrisse,… aus
        var start=new Vector3(3,0,3);  // ↳ Initialisiert start mit ein neues Objekt vom Typ Vector3
        const float h=1f/60;  // ↳ Initialisiert h mit 1f/60
        void Pose(Vector3 centre,float distance,float pitch,float yaw=0){  // ↳ Definiert die lokale Funktion Pose
            w.Focus(centre,distance);w.Pitch=pitch;w.Yaw=yaw;w.Camera(V,h,true);  // ↳ Ruft w.Focus auf
        }  // ↳ Ende von Pose
        Vector3 GroundAt(Vector2 p)=>w.Ground(p)??throw new InvalidOperationException("Bodenanker fehlt.");  // ↳ Definiert die lokale Funktion GroundAt

        Pose(start,24,.85f);  // ↳ Ruft Pose auf
        var cursor=GetViewport().GetVisibleRect().Size*new Vector2(.6125f,.51333f);  // ↳ Initialisiert cursor mit GetViewport().GetVisibleRect().Size*new…
        var anchor=GroundAt(cursor);  // ↳ Initialisiert anchor mit GroundAt(cursor)
        for(int i=0;i<5;i++)w.Zoom(cursor,.84f);  // ↳ Wiederholt den Schritt, solange i<5
        for(int i=0;i<120;i++){  // ↳ Wiederholt den Schritt, solange i<120
            w.Camera(V,h);  // ↳ Ruft w.Camera auf
            Must(GroundAt(cursor).DistanceTo(anchor)<.003f,"Zoomanker driftet");  // ↳ Prüft „Zoomanker driftet“
        }  // ↳ Ende von Zählschleife
        var end=cursor+new Vector2(40,39);  // ↳ Initialisiert end mit cursor+new Vector2(40,39)
        w.Pan(cursor,end);  // ↳ Ruft w.Pan auf
        for(int i=0;i<120;i++)w.Camera(V,h);  // ↳ Wiederholt den Schritt, solange i<120
        Must(GroundAt(end).DistanceTo(anchor)<.003f,"Ziehen verliert den Bodenpunkt");  // ↳ Prüft „Ziehen verliert den Bodenpunkt“

        void Send(InputEvent input){  // ↳ Definiert die lokale Funktion Send
            QaInput=true;  // ↳ Setzt QaInput auf true
            try{_Input(input);}finally{QaInput=false;input.Dispose();}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        }  // ↳ Ende von Send
        Pose(start,24,.85f);  // ↳ Ruft Pose auf
        var old=ValleyStore.Encode(V);  // ↳ Initialisiert old mit ValleyStore.Encode(V)
        Send(new InputEventMouseButton{Position=cursor,ButtonIndex=MouseButton.WheelUp,Factor=.5f,Pressed=true});  // ↳ Ruft Send auf
        Must(w.Distance<24&&w.Distance>24*.84f,"Teilimpuls");  // ↳ Prüft „Teilimpuls“
        float zoom=w.Distance;  // ↳ Initialisiert zoom mit w.Distance
        Send(new InputEventMouseButton{Position=cursor,ButtonIndex=MouseButton.WheelDown,AltPressed=true,Pressed=true});  // ↳ Ruft Send auf
        Must(w.Pitch<.84f&&w.Distance==zoom,"Alt und Rad");  // ↳ Prüft „Alt und Rad“
        Send(new InputEventMouseButton{Position=cursor,ButtonIndex=MouseButton.WheelUp,ShiftPressed=true,Pressed=true});  // ↳ Ruft Send auf
        Must(w.Yaw<0&&w.Distance==zoom,"Umschalt und Rad");  // ↳ Prüft „Umschalt und Rad“
        Send(new InputEventMagnifyGesture{Position=cursor,Factor=1.2f});  // ↳ Ruft Send auf
        Must(w.Distance<zoom,"Zweifingerzoom");  // ↳ Prüft „Zweifingerzoom“
        zoom=w.Distance;  // ↳ Setzt zoom auf w.Distance
        float heading=w.Yaw;  // ↳ Initialisiert heading mit w.Yaw
        Send(new InputEventPanGesture{Position=cursor,Delta=new(1,-.4f)});  // ↳ Ruft Send auf
        Must(w.Yaw<heading&&w.Distance<zoom,"Zweifingerbewegung");  // ↳ Prüft „Zweifingerbewegung“
        zoom=w.Distance;  // ↳ Setzt zoom auf w.Distance
        Send(new InputEventPanGesture{Position=new(300,60),Delta=new(0,1)});  // ↳ Ruft Send auf
        Must(w.Distance==zoom,"Kein Zoom auf der Leiste");  // ↳ Prüft „Kein Zoom auf der Leiste“
        float pitchBefore=w.Pitch;  // ↳ Initialisiert pitchBefore mit w.Pitch
        Send(new InputEventMouseButton{Position=cursor,ButtonIndex=MouseButton.Left,AltPressed=true,Pressed=true});  // ↳ Ruft Send auf
        Send(new InputEventMouseMotion{Position=cursor,Relative=new(24,18)});  // ↳ Ruft Send auf
        Send(new InputEventMouseButton{Position=cursor,ButtonIndex=MouseButton.Left,Pressed=false});  // ↳ Ruft Send auf
        Must(!padDrag&&w.Pitch>pitchBefore&&old.SequenceEqual(ValleyStore.Encode(V)),"Orbit ohne Weltauftrag");  // ↳ Prüft „Orbit ohne Weltauftrag“
        Send(new InputEventMouseButton{Position=cursor,ButtonIndex=MouseButton.Middle,Pressed=true});  // ↳ Ruft Send auf
        Send(new InputEventMouseMotion{Position=cursor,Relative=new(0,2000)});  // ↳ Ruft Send auf
        Send(new InputEventMouseButton{Position=cursor,ButtonIndex=MouseButton.Middle,Pressed=false});  // ↳ Ruft Send auf
        Must(!orbit&&w.Pitch==1.53f,"Neigungsgrenze");  // ↳ Prüft „Neigungsgrenze“
        Desk.FlipX=Desk.FlipY=Desk.FlipZoom=true;  // ↳ Setzt Desk.FlipX auf Desk.FlipY=Desk.FlipZoom=true
        Desk.ZoomRate=50;  // ↳ Setzt Desk.ZoomRate auf 50
        Pose(start,24,.85f);  // ↳ Ruft Pose auf
        Send(new InputEventMouseButton{Position=cursor,ButtonIndex=MouseButton.WheelUp,Factor=1,Pressed=true});  // ↳ Ruft Send auf
        Must(Math.Abs(w.Distance-24/MathF.Sqrt(.84f))<.001,"Zoomrichtung und Tempo");  // ↳ Prüft „Zoomrichtung und Tempo“
        Send(new InputEventPanGesture{Position=cursor,Delta=new(1,-1),AltPressed=true});  // ↳ Ruft Send auf
        Must(w.Yaw>0&&w.Pitch<.85f,"Invertierte Touchpad-Achsen");  // ↳ Prüft „Invertierte Touchpad-Achsen“
        Desk.FlipX=Desk.FlipY=Desk.FlipZoom=false;Desk.ZoomRate=100;  // ↳ Setzt Desk.FlipX auf Desk.FlipY=Desk.FlipZoom=false
        Mapping=Array.FindIndex(Bindings,b=>b.Id=="cw");Listening=true;  // ↳ Setzt Mapping auf Array.FindIndex(Bindings,b=>b.Id=="cw")
        using(var remap=new InputEventKey{Keycode=Key.O,Pressed=true})Must(ShortcutEvent(remap)&&Shortcut("cw")==Key.O,"Drehtaste");  // ↳ Begrenzt die Lebensdauer von var remap=new InputEventKey{Keycode=Key.O…
        Desk.Keys.Remove("cw");Mapping=0;PersistDesk();  // ↳ Entfernt "cw" aus Desk.Keys
        zoom=w.Distance;  // ↳ Setzt zoom auf w.Distance
        GD.Print("OK Touchpad · invertierte Achsen, Zoomtempo, Tastenwechsel und Profil");  // ↳ Gibt "OK Touchpad · invertierte… aus
        Open("shop");  // ↳ Ruft Open mit "shop" auf
        Send(new InputEventMagnifyGesture{Position=cursor,Factor=.55f});  // ↳ Ruft Send auf
        Must(w.Distance==zoom,"Kein Zoom im Handel");  // ↳ Prüft „Kein Zoom im Handel“
        Open("");  // ↳ Ruft Open mit "" auf
        SwitchPhoto();  // ↳ Ruft SwitchPhoto auf
        Send(new InputEventPanGesture{Position=cursor,Delta=new(0,1)});  // ↳ Ruft Send auf
        Must(w.Distance>zoom,"Touchpad im Fotomodus");SwitchPhoto();  // ↳ Prüft „Touchpad im Fotomodus“
        GD.Print("OK Orbit · Teilimpuls, Alt, Umschalt, Radziehen, Gesten, Eingabeschutz und Fotomodus");  // ↳ Gibt "OK Orbit · Teilimpuls, Alt,… aus

        // Synthetic time steps compare travel distance, not rendering performance.
        foreach(int hz in new[]{30,60,144}){  // ↳ Verarbeitet jedes hz aus new[]{30,60,144}
            Pose(start,20,.9f);  // ↳ Ruft Pose auf
            float dt=1f/hz;  // ↳ Initialisiert dt mit 1f/hz
            for(int i=0;i<hz;i++){w.Move(Vector2.Right,dt);w.Camera(V,dt);}  // ↳ Wiederholt den Schritt, solange i<hz
            for(int i=0;i<hz;i++)w.Camera(V,dt);  // ↳ Wiederholt den Schritt, solange i<hz
            Must(w.Look.DistanceTo(start+Vector3.Right*14.2f)<.003f,"Schwenk bei "+hz+" Hz");  // ↳ Prüft w.Look.DistanceTo(start+Vector3…
        }  // ↳ Ende von Schleife über new[]{30,60,144}

        Pose(new(-17,0,(float)V.Home.Z-4),4,.19f);  // ↳ Ruft Pose auf
        bool crossed=false;  // ↳ Initialisiert crossed mit false
        for(int i=0;i<420;i++){  // ↳ Wiederholt den Schritt, solange i<420
            float prev=w.Eye.Position.Y;  // ↳ Initialisiert prev mit w.Eye.Position.Y
            w.Move(Vector2.Right,h);w.Camera(V,h);  // ↳ Ruft w.Move auf
            var p=w.Eye.Position;  // ↳ Initialisiert p mit w.Eye.Position
            Must(p.Y>=1.49f&&Math.Abs(prev-p.Y)<.12f,"Sprung bei der Dachüberfahrt");  // ↳ Prüft „Sprung bei der Dachüberfahrt“
            if(p.X>=V.Home.At.X&&p.X<V.Home.At.X+V.Home.W){  // ↳ Führt den Zweig aus, wenn p.X>=V.Home.At.X&&p.X<V.Home.At.X+V.Home…
                crossed=true;  // ↳ Setzt crossed auf true
                Must(p.Y>=home.GetAabb().End.Y+.1f,"Kamera im Dach");  // ↳ Prüft „Kamera im Dach“
            }  // ↳ Ende von Bedingung p.X>=V.Home.At.X&&p.X<V.Home.At…
        }  // ↳ Ende von Zählschleife
        Must(crossed,"Dach verfehlt");  // ↳ Prüft „Dach verfehlt“
        foreach(float pitch in new[]{.19f,1.53f})for(int i=0;i<72;i++){  // ↳ Verarbeitet jedes pitch aus new[]{.19f,1.53f}
            Pose(new(35,0,-35),110,pitch,i*Mathf.Pi/36);  // ↳ Ruft Pose auf
            var p=w.Eye.Position;  // ↳ Initialisiert p mit w.Eye.Position
            Must(p.IsFinite()&&p.Y>=Landscape.Height(p.X,p.Z,V.S.Seed)+1.49f,"Geländefreiheit");  // ↳ Prüft „Geländefreiheit“
        }  // ↳ Ende von Zählschleife

        // From behind the home, the entrance lies behind its visible rear wall.
        int n=home.Mesh.GetSurfaceCount();  // ↳ Initialisiert n mit home.Mesh.GetSurfaceCount()
        var original=Enumerable.Range(0,n).Select(home.GetSurfaceOverrideMaterial).ToArray();  // ↳ Initialisiert original mit ein Array aus Enumerable.Range(0,n).Select(home…
        var shared=Enumerable.Range(0,n).Select(home.Mesh.SurfaceGetMaterial).ToArray();  // ↳ Initialisiert shared mit ein Array aus Enumerable.Range(0,n).Select(home.Mesh…
        Pose(start,12,.19f,Mathf.Pi);  // ↳ Ruft Pose auf
        w.Follow=true;w.Camera(V,h,true);  // ↳ Setzt w.Follow auf true
        Must(n>0&&shared.Any(s=>s is ShaderMaterial),"Keine Materialprobe");  // ↳ Prüft „Keine Materialprobe“
        for(int i=0;i<n;i++){  // ↳ Wiederholt den Schritt, solange i<n
            Must(home.GetSurfaceOverrideMaterial(i) is StandardMaterial3D faded&&faded.AlbedoColor.A<.05f,  // ↳ Prüft „Figur verdeckt“
                "Figur verdeckt");  // ↳ Übergibt "Figur verdeckt"
            Must(home.Mesh.SurfaceGetMaterial(i)==shared[i]&&shared[i]!=home.GetSurfaceOverrideMaterial(i)  // ↳ Prüft „Gemeinsames Material verändert“
                &&(shared[i] is not StandardMaterial3D paint||paint.AlbedoColor.A>.1f),"Gemeinsames Material verändert");  // ↳ Ergänzt die Argumente von Must
        }  // ↳ Ende von Zählschleife
        w.Follow=false;  // ↳ Setzt w.Follow auf false
        for(int i=0;i<30;i++)w.Camera(V,h);  // ↳ Wiederholt den Schritt, solange i<30
        for(int i=0;i<n;i++)Must(home.GetSurfaceOverrideMaterial(i)==original[i],"Dach bleibt durchsichtig");  // ↳ Wiederholt den Schritt, solange i<n
        GD.Print("OK KAMERA · Zoomanker · Ziehen · 30/60/144 Hz · Dach · 144 Geländeproben · Durchsicht");  // ↳ Gibt "OK KAMERA · Zoomanker · Ziehen… aus
    }  // ↳ Ende von CameraChecks

    // Ego-Ansicht (BP-100.03): Umschalten, Auge im Kopf, Blick, Gehen über den Gehbefehl, Rückkehr, Spielstand unverändert.
    internal IEnumerable<int> EgoChecks()  // ↳ Clientprobe der Ego-Ansicht
    {  // ↳ Beginn von EgoChecks
        if(!Testing)throw new InvalidOperationException("Egoprobe nur im isolierten Test.");  // ↳ Läuft nur im isolierten Test.
        phase="Ego";  // ↳ Setzt phase auf "Ego"
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Frischer Hof wie in der Kameraprobe.
        var w=World;const float h=1f/60;  // ↳ Hofansicht und Bildzeit
        Open("");Paused=false;  // ↳ Kein Fenster blockiert Tasten und Kamera.
        w.Focus(WorldView.Locate(V.Player),24);w.Pitch=.85f;w.Yaw=.4f;w.Camera(V,h,true);  // ↳ Bekannte Hofansicht über der Hofperson.
        var saved=ValleyStore.Encode(V);  // ↳ Spielstand vor dem Umschalten.
        KeyPress(Key.Y);yield return 0;  // ↳ Taste Y schaltet um.
        Must(w.Ego&&!w.Follow,"Taste schaltet in die Ego-Ansicht");  // ↳ Die Ego-Ansicht ist aktiv.
        w.Camera(V,h,true);w.Display(V,h,false);w.Camera(V,h,true);  // ↳ Figur und Auge auf dem aktuellen Stand.
        var self=w.FigureOf(V,V.Player)!;  // ↳ Die eigene Figur.
        var head=self.GlobalPosition+Vector3.Up*self.HeadHeight;  // ↳ Kopfhöhe der Figur.
        Must(w.Eye.GlobalPosition.DistanceTo(head)<.3f&&self.Visible&&self.EgoBodyShown&&Mathf.IsEqualApprox(w.Eye.Fov,68f),"Auge im Kopf der Hofperson");  // ↳ Auge auf Kopfhöhe, Kopf und Rumpf nur als Schatten (BP-100.05), weiter Bildwinkel.
        var gaze=-w.Eye.GlobalBasis.Z;  // ↳ Tatsächliche Blickrichtung der Kamera.
        Must(gaze.Dot(new Vector3(-MathF.Sin(.4f),0,-MathF.Cos(.4f)))>.95f,"Blick in die bisherige Himmelsrichtung");  // ↳ Die Himmelsrichtung bleibt beim Wechsel erhalten.
        float yaw=w.Yaw,pitch=w.EgoPitch,distance=w.Distance;  // ↳ Blick vor dem Drehen.
        var centre=GetViewport().GetVisibleRect().Size*.5f;  // ↳ Bildmitte unter dem Fadenkreuz.
        void Wheel(){var wheel=new InputEventMouseButton{Position=centre,ButtonIndex=MouseButton.WheelUp,Factor=1,Pressed=true};QaInput=true;try{_Input(wheel);}finally{QaInput=false;wheel.Dispose();}}  // ↳ Ein echter Radimpuls über denselben Eingabeweg wie die Maus.
        w.Turn(30,0);w.Turn(0,10);Wheel();  // ↳ Drehen, Neigen und ein Zoomversuch mit dem Mausrad.
        Must(Mathf.IsEqualApprox(Mathf.Wrap(yaw-w.Yaw,-Mathf.Pi,Mathf.Pi),Mathf.DegToRad(30))&&Mathf.IsEqualApprox(pitch-w.EgoPitch,Mathf.DegToRad(10))&&w.Distance==distance,"Blick drehen und neigen, Zoom nur in der Hofansicht");  // ↳ Drehen und Neigen wirken auf den eigenen Blick.
        // Bisher blieb der Zoomversuch stumm. Jetzt nennt die Meldungszeile einmal je Besuch den Weg zur Hofansicht (BP-100.03).
        Must(w.EgoNote==WorldView.ZoomNote&&w.EgoNote.Contains(Hud.KeyName(Shortcut("ego"))),$"Mausrad nennt den Weg zur Hofansicht, Meldung „{w.EgoNote}“");  // ↳ Hinweis mit der belegten Taste.
        w.EgoNote="";w.Zoom(centre,.5f);Wheel();  // ↳ Weitere Versuche im selben Besuch, mit den Zoomtasten und dem Rad.
        Must(w.Distance==distance&&w.EgoNote=="","Der Zoomhinweis kommt je Besuch nur einmal");  // ↳ Gehaltene Tasten und weiteres Scrollen wiederholen ihn nicht.
        Must(ValleyStore.Encode(V).SequenceEqual(saved),"Umschalten und Blicken ändern keinen Spielstand");  // ↳ Die Ansicht gehört nicht zum Spielstand.
        // Eine freie Richtung wählen und mit der Taste für vorwärts gehen.
        var at=V.Player.At;  // ↳ Ausgangsfeld der Hofperson.
        var free=new[]{(1,0),(-1,0),(0,1),(0,-1)}.First(d=>Enumerable.Range(1,4).All(i=>V.Map.Free(new(at.X+d.Item1*i,at.Z+d.Item2*i))));  // ↳ Vier freie Felder in gerader Linie.
        w.Yaw=Mathf.Atan2(-free.Item1,-free.Item2);w.EgoPitch=0;  // ↳ Blick genau in diese Richtung.
        var startAt=WorldView.Locate(V.Player);  // ↳ Standort vor dem Gehen.
        var axis=new Vector2(0,-1);  // ↳ Taste vor
        for(int i=0;i<90;i++){w.Move(axis,h);V.Advance(h);w.Display(V,h,false);w.Camera(V,h);}  // ↳ Anderthalb Sekunden die Taste halten.
        var walked=WorldView.Locate(V.Player)-startAt;  // ↳ Zurückgelegter Weg.
        Must(walked.Dot(new Vector3(free.Item1,0,free.Item2))>.9f&&V.Player.Jobs.All(j=>j.Tool=="walk"),"Gehen in Blickrichtung über den Gehbefehl");  // ↳ Die Person geht vorwärts, nur Gehaufträge.
        Must(w.Eye.GlobalPosition.DistanceTo(w.FigureOf(V,V.Player)!.GlobalPosition+Vector3.Up*self.HeadHeight)<.3f,"Auge folgt beim Gehen");  // ↳ Die Kamera bleibt im Kopf.
        var release=WorldView.Locate(V.Player);  // ↳ Ort beim Loslassen.
        for(int i=0;i<120&&(V.Player.Jobs.Count>0||V.Player.Next!=null);i++){w.Move(Vector2.Zero,h);V.Advance(h);w.Display(V,h,false);w.Camera(V,h);}  // ↳ Taste losgelassen.
        Must(V.Player.Jobs.Count==0&&V.Player.Next==null&&WorldView.Locate(V.Player).DistanceTo(release)<1.5f,"Anhalten nach dem begonnenen Schritt");  // ↳ Die Person bleibt kurz nach dem Loslassen stehen.
        // Ein Weg aus dem Menü: Der Blick dreht in die Laufrichtung, hier zurück zum Ausgangsfeld.
        Must(V.Order("walk",at).Ok,"Weg zurück zum Ausgangsfeld");  // ↳ Gewöhnlicher Gehbefehl wie „Hingehen“.
        for(int i=0;i<42;i++){V.Advance(h);w.Display(V,h,false);w.Camera(V,h);}  // ↳ Siebzig Hundertstel Sekunden unterwegs.
        var back=-w.Eye.GlobalBasis.Z with{Y=0};  // ↳ Blickrichtung auf dem Boden.
        Must(back.Normalized().Dot(new Vector3(-free.Item1,0,-free.Item2))>.6f,"Blick folgt dem Weg aus dem Menü");  // ↳ Der Blick zeigt in die neue Laufrichtung.
        for(int i=0;i<240&&(V.Busy||V.Player.Next!=null);i++){V.Advance(h);w.Display(V,h,false);w.Camera(V,h);}  // ↳ Bis zur Ankunft.
        // Zurück in die Hofansicht über dem neuen Standort.
        KeyPress(Key.Y);yield return 0;  // ↳ Taste Y schaltet zurück.
        Must(!w.Ego&&w.FigureOf(V,V.Player)!.Visible&&Mathf.IsEqualApprox(w.Eye.Fov,44f)&&Mathf.IsEqualApprox(w.Distance,24)&&Mathf.IsEqualApprox(w.Pitch,.85f),"Rückkehr zur Hofansicht");  // ↳ Abstand, Neigung und Bildwinkel wie vorher, Figur sichtbar.
        Must(new Vector2(w.Target.X,w.Target.Z).DistanceTo(new Vector2(WorldView.Locate(V.Player).X,WorldView.Locate(V.Player).Z))<.05f,"Hofansicht über dem neuen Standort");  // ↳ Die Hofansicht kreist um den Ort der Person.
        // Feste Ansichten, Sprünge und Folgen beenden die Ego-Ansicht.
        w.EnterEgo();w.Viewpoint(40,28);Must(!w.Ego,"Feste Ansicht beendet die Ego-Ansicht");  // ↳ Schräg-Ansicht aus dem Kameramenü.
        w.EnterEgo();w.Focus(WorldView.Locate(V.Home),20);Must(!w.Ego,"Sprung beendet die Ego-Ansicht");  // ↳ Zum Hof oder zu einem Suchtreffer springen.
        w.EnterEgo();KeyPress(Key.F);yield return 0;Must(!w.Ego&&w.Follow,"Folgen aus der Ego-Ansicht");  // ↳ F führt hinter die eigene Figur.
        w.Follow=false;  // ↳ Verfolgung beenden.
        // Kameramenü: Schaltfläche Ego-Ansicht.
        StartMenu("camera");yield return 0;yield return 0;  // ↳ Öffnet das Kameramenü.
        Hit("Ego-Ansicht");yield return 0;yield return 0;  // ↳ Schaltfläche im Kameramenü.
        Must(w.Ego,"Kameramenü schaltet in die Ego-Ansicht");  // ↳ Dieselbe Umschaltung wie die Taste.
        // Ein neuer Besuch nennt den Hinweis wieder, auch für die Trigger eines Gamepads (BP-100.08).
        void Trigger(float value){Input.ParseInputEvent(new InputEventJoypadMotion{Device=0,Axis=JoyAxis.TriggerRight,AxisValue=value});Input.FlushBufferedEvents();}  // ↳ Echte Triggerstellung an Godot.
        float eyeDistance=w.Distance;w.EgoNote="";Trigger(1);PadZoom(h);Trigger(0);  // ↳ RT voll gedrückt, derselbe Aufruf wie je Bild.
        Must(w.Distance==eyeDistance&&w.EgoNote==WorldView.ZoomNote,"RT nennt im neuen Besuch den Weg zur Hofansicht");  // ↳ Kein Zoom, aber der Hinweis.
        w.EgoNote="";  // ↳ Die folgende Probe liest ihre eigene Meldung.
        Open("");yield return 0;  // ↳ Menü schließen.
        // Arbeit wird durch Gehen nie ersetzt.
        var spot=new Cell(at.X+free.Item1*3,at.Z+free.Item2*3);  // ↳ Freies Feld für ein neues Beet.
        Must(V.Order("hoe",spot).Ok||V.Order("fill",V.Well.Door).Ok,"Arbeit für die Egoprobe");  // ↳ Ein Beet anlegen oder ersatzweise Wasser holen.
        var work=V.Player.Jobs.ToArray();  // ↳ Aufträge vor dem Gehversuch.
        for(int i=0;i<12;i++){w.Move(axis,h);w.Camera(V,h);}  // ↳ Taste vor bei laufender Arbeit.
        Must(V.Player.Jobs.SequenceEqual(work)&&w.EgoNote=="Erst den laufenden Auftrag abschließen.","Arbeit bleibt bei Ego-Schritten");  // ↳ Gehen ersetzt nie Arbeit und nennt den Grund.
        w.LeaveEgo();  // ↳ Zurück zur Hofansicht.
        // Ohne Mausblick geht das Rad den gewohnten Weg über die Kamera, auch dort kommt der Hinweis (BP-100.03).
        bool look=Desk.EgoMouse;Desk.EgoMouse=false;w.EnterEgo();yield return 0;  // ↳ Neuer Besuch mit freiem Zeiger.
        distance=w.Distance;w.EgoNote="";Wheel();  // ↳ Radimpuls über Kameraeingabe und Zoom.
        Must(!EgoLook&&w.Distance==distance&&w.EgoNote==WorldView.ZoomNote,"Mausrad ohne Mausblick nennt den Weg zur Hofansicht");  // ↳ Derselbe Hinweis wie im Mausblick.
        // Rechts ziehen verschiebt nur die Hofansicht. Bisher blieb der Zug mit freiem Zeiger in der Ego-Ansicht stumm (BP-100.03).
        void Pointer(InputEvent input){QaInput=true;try{_Input(input);}finally{QaInput=false;input.Dispose();}}  // ↳ Echte Mausereignisse über denselben Eingabeweg wie im Spiel.
        void RightKey(bool down,Vector2 at)=>Pointer(new InputEventMouseButton{Position=at,GlobalPosition=at,ButtonIndex=MouseButton.Right,Pressed=down});  // ↳ Rechte Maustaste drücken oder loslassen.
        void Pull(Vector2 from,Vector2 to)=>Pointer(new InputEventMouseMotion{Position=to,GlobalPosition=to,Relative=to-from,ButtonMask=MouseButtonMask.Right});  // ↳ Zeigerweg mit gedrückter rechter Taste.
        w.Yaw=Mathf.Atan2(-free.Item1,-free.Item2);w.EgoPitch=0;w.Turn(0,-69);w.Camera(V,h,true);var held=w.Target;w.EgoNote="";  // ↳ Eigener Blick steil über die freie Linie zum Himmel, er hat Vorrang vor dem Blick zur laufenden Arbeit.
        var grip=Enumerable.Range(0,64).Select(i=>centre*new Vector2((i%8+.5f)/4,(i/8+.5f)/8)).FirstOrDefault(at=>!Ui.Covered(at)&&TargetCell(at,"look",out var site)==null&&site==null,-Vector2.One);  // ↳ Erster Punkt der oberen Bildhälfte mit freiem Himmel, dort öffnet der Rechtsklick kein Weltmenü.
        Must(grip.X>=0,"Freier Himmel für den Rechtsklick");  // ↳ Ohne freien Punkt wäre die folgende Probe ein Klick auf ein Objekt.
        RightKey(true,grip);Pull(grip,grip+new Vector2(4,0));  // ↳ Rechtsklick mit kurzem Zucken.
        Must(pan&&w.EgoNote==""&&w.Target==held,$"Rechtsklick mit kurzem Zucken bleibt still, Zug {pan}, verdeckt {Ui.Covered(grip)}, Meldung „{w.EgoNote}“, Fenster „{Panel}“ bei {grip}");  // ↳ Unter der Schwelle kein Hinweis.
        Pull(grip+new Vector2(4,0),grip+new Vector2(84,30));  // ↳ Ein echter Zug nach rechts unten.
        Must(w.EgoNote==WorldView.PanNote&&w.EgoNote.Contains(Hud.KeyName(Shortcut("ego")))&&w.Target==held&&w.Ego,$"Rechts ziehen nennt den Weg zur Hofansicht, Meldung „{w.EgoNote}“");  // ↳ Kein Verschieben, aber der Hinweis mit der belegten Taste.
        w.EgoNote="";Pull(grip+new Vector2(84,30),grip+new Vector2(164,30));RightKey(false,grip+new Vector2(164,30));  // ↳ Weiterziehen und loslassen.
        Must(!pan&&w.EgoNote==""&&w.Target==held,"Der Hinweis zum Verschieben kommt je Besuch nur einmal");  // ↳ Weiteres Ziehen wiederholt ihn nicht.
        w.LeaveEgo();w.EnterEgo();w.Yaw=Mathf.Atan2(-free.Item1,-free.Item2);w.EgoPitch=0;w.Turn(0,-69);w.Camera(V,h,true);held=w.Target;  // ↳ Neuer Besuch, wieder mit eigenem Blick zum Himmel.
        RightKey(true,grip);Pull(grip,grip+new Vector2(0,40));RightKey(false,grip+new Vector2(0,40));  // ↳ Ein Zug nach unten.
        Must(w.EgoNote==WorldView.PanNote&&w.Target==held,"Rechts ziehen nennt im neuen Besuch den Weg zur Hofansicht");  // ↳ Der Hinweis gilt je Besuch.
        w.LeaveEgo();Desk.EgoMouse=look;yield return 0;  // ↳ Zurück zur Hofansicht, Einstellung wie vorher.
        GD.Print("OK EGOANSICHT · Taste Y und Kameramenü, Auge im Kopf, Blick drehen und neigen, Mausrad mit und ohne Mausblick, Zoomtasten und RT nennen einmal je Besuch die Hofansicht, Rechts ziehen ohne Mausblick nennt sie nach einem echten Zug einmal je Besuch, Gehen und Anhalten über den Gehbefehl, Blick folgt dem Weg aus dem Menü, Arbeit bleibt, Spielstand unverändert, Rückkehr zur Hofansicht");  // ↳ Belegzeile der Clientprobe.
    }  // ↳ Ende von EgoChecks
}  // ↳ Ende von Main
