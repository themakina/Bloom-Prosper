using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Clientprobe für das Gamepad in Hofansicht und Ego-Ansicht (BP-100.08). Sticks, Trigger und Knöpfe werden als echte
// Eingaben an Godot gegeben und über dieselben Wege gelesen wie im Spiel: In der Hofansicht schiebt der linke Stick, der
// rechte dreht und neigt, die Trigger zoomen. In der Ego-Ansicht geht der linke Stick, der rechte lenkt den Blick.
public partial class Main  // ↳ Ergänzt die Clientproben um das Gamepad
{  // ↳ Beginn von Main
    internal IEnumerable<int> EgoPadChecks()  // ↳ Clientprobe für Sticks, Trigger und Knöpfe in beiden Ansichten
    {  // ↳ Beginn von EgoPadChecks
        if(!Testing)throw new InvalidOperationException("Gamepadprobe nur im isolierten Test.");  // ↳ Läuft nur im isolierten Test.
        phase="Egopad";  // ↳ Name der Probe in Fehlermeldungen.
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Frischer Hof wie in den übrigen Ego-Proben.
        var w=World;const float h=1f/60;  // ↳ Hofansicht und Bildzeit
        Open("");Paused=false;  // ↳ Kein Fenster blockiert Tasten und Kamera.
        void Stick(JoyAxis axis,float value){Input.ParseInputEvent(new InputEventJoypadMotion{Device=0,Axis=axis,AxisValue=value});Input.FlushBufferedEvents();}  // ↳ Echte Stickbewegung an Godot.
        void Rest(){foreach(var axis in new[]{JoyAxis.LeftX,JoyAxis.LeftY,JoyAxis.RightX,JoyAxis.RightY,JoyAxis.TriggerLeft,JoyAxis.TriggerRight})Stick(axis,0);}  // ↳ Sticks und Trigger in Ruhe.
        void Steer(){w.Move(PadMove(Vector2.Zero),h*Desk.Travel*.01f);PadLook(h);PadZoom(h);}  // ↳ Dieselben Aufrufe wie in _Process ohne gedrückte Taste.
        void Frame(){Steer();V.Advance(h);w.Display(V,h,false);w.Camera(V,h);}  // ↳ Ein Bild wie im Spiel ohne gedrückte Taste.
        void Look(){Steer();w.Camera(V,h);}  // ↳ Ein Bild bei angehaltener Spielzeit, nur Eingabe und Kamera.
        void Pad(JoyButton button,bool down){QaInput=true;_Input(new InputEventJoypadButton{ButtonIndex=button,Pressed=down});QaInput=false;}  // ↳ Echter Knopfdruck an die Eingabe.
        void Mouse(){QaInput=true;_Input(new InputEventMouseMotion{Relative=new(6,0),Position=EgoCentre+new Vector2(40,0)});QaInput=false;}  // ↳ Die Maus ein Stück bewegen.
        float rate=Desk.PadRate*.01f;  // ↳ Stick-Tempo des Fensterprofils, vor der Probe unverändert.
        // Hofansicht: Der linke Stick schiebt die Kamera wie W, halber Ausschlag halb so weit, der Spielstand bleibt.
        w.Focus(WorldView.Locate(V.Home)+new Vector3(3,0,4),25);w.Pitch=.6f;w.Camera(V,h,true);  // ↳ Ruhige Ausgangslage über dem Hof.
        var unmoved=ValleyStore.Encode(V);  // ↳ Spielstand vor Sticks und Triggern.
        Stick(JoyAxis.LeftY,-1);  // ↳ Linker Stick voll nach vorn.
        Must(Mathf.IsEqualApprox(Input.GetJoyAxis(0,JoyAxis.LeftY),-1),"Stick kommt bei Godot an");  // ↳ Die Probe liest denselben Wert wie das Spiel.
        var start=w.Target;for(int i=0;i<30;i++)Look();Rest();var byStick=w.Target-start;  // ↳ Eine halbe Sekunde mit dem Stick.
        start=w.Target;for(int i=0;i<30;i++){w.Move(new Vector2(0,-1),h*Desk.Travel*.01f);w.Camera(V,h);}var byKey=w.Target-start;  // ↳ Derselbe Weg wie W eine halbe Sekunde.
        Must(!w.Ego&&byKey.Length()>.5f&&(byStick-byKey).Length()<.02f*byKey.Length(),$"Linker Stick schiebt die Hofansicht wie W, {byStick.Length():0.0} statt {byKey.Length():0.0} m");  // ↳ Gleiche Richtung und Strecke.
        Stick(JoyAxis.LeftY,-.61f);start=w.Target;for(int i=0;i<30;i++)Look();Rest();  // ↳ Halber Weg zwischen Totzone und Anschlag.
        float half=(w.Target-start).Length()/byKey.Length();  // ↳ Anteil der Strecke von W.
        Must(Math.Abs(half-.5f)<.03f,$"Halber Ausschlag schiebt halb so weit, {half:0.00}");  // ↳ Stufenlos statt an oder aus.
        Must(PadAim&&Ui.CrosshairShown,"Nach dem Stick zeigt die Hofansicht das Fadenkreuz");  // ↳ A und X zielen sichtbar auf die Bildmitte.
        // Der rechte Stick dreht und neigt wie das Ziehen mit der Maus, höchstens so schnell wie Q, E und die Pfeiltasten.
        float yaw=w.Yaw,pitch=w.Pitch;  // ↳ Hofansicht vorher.
        Stick(JoyAxis.RightX,1);for(int i=0;i<30;i++)Look();Rest();  // ↳ Eine halbe Sekunde nach rechts.
        float hofTurned=Mathf.RadToDeg(Mathf.Wrap(yaw-w.Yaw,-Mathf.Pi,Mathf.Pi)),hofTurn=.5f*HofTurn*rate*InputScale*(Desk.FlipX?-1:1);  // ↳ Drehung und Erwartung in Grad.
        Must(Math.Abs(hofTurned-hofTurn)<1,$"Rechter Stick dreht die Hofansicht, {hofTurned:0} statt {hofTurn:0} Grad");  // ↳ Dieselbe Richtung wie die Maus nach rechts.
        Stick(JoyAxis.RightY,1);for(int i=0;i<12;i++)Look();Rest();  // ↳ Kurz nach unten.
        float steeper=Mathf.RadToDeg(w.Pitch-pitch),hofTilt=.2f*HofTilt*rate*InputScale*(Desk.FlipY?-1:1);  // ↳ Neigung und Erwartung in Grad.
        Must(Math.Abs(steeper-hofTilt)<1,$"Rechter Stick nach unten blickt steiler, {steeper:0} statt {hofTilt:0} Grad");  // ↳ Wie die Maus nach unten gezogen.
        // Die Trigger zoomen zur Bildmitte wie Bild auf und Bild ab, Zoomtempo und Zoom umkehren gelten.
        float far=w.Distance;Stick(JoyAxis.TriggerRight,1);for(int i=0;i<30;i++)Look();Rest();  // ↳ RT eine halbe Sekunde.
        float zoomed=w.Distance/far,zoomIn=MathF.Exp(-.5f*1.65f*ZoomScale);  // ↳ Abstand danach und Erwartung.
        Must(Math.Abs(zoomed-zoomIn)<.02f,$"RT zoomt heran, Abstand {zoomed:0.00} statt {zoomIn:0.00}");  // ↳ Wie Bild auf eine halbe Sekunde.
        Stick(JoyAxis.TriggerLeft,1);for(int i=0;i<30;i++)Look();Rest();  // ↳ LT eine halbe Sekunde.
        Must(Math.Abs(w.Distance/far-1)<.02f,$"LT zoomt wieder heraus, Abstand {w.Distance/far:0.00}");  // ↳ Zurück zum Ausgangsabstand.
        Must(ValleyStore.Encode(V).SequenceEqual(unmoved),"Sticks und Trigger ändern in der Hofansicht den Spielstand nicht");  // ↳ Nur die Kamera bewegt sich.
        // X öffnet am Fadenkreuz die Handgriffe, A wirkt wie ein Linksklick dort, B schließt wie Esc.
        w.Focus(WorldView.Locate(V.Home),22);w.Camera(V,h,true);  // ↳ Das Fadenkreuz liegt auf dem Wohnhaus.
        Pad(JoyButton.X,true);Pad(JoyButton.X,false);yield return 0;  // ↳ X drücken und loslassen.
        Must(Panel=="context"&&Selected==V.Home.Id&&Popup==EgoCentre,$"X öffnet in der Hofansicht die Handgriffe am Fadenkreuz, offen ist „{Panel}“");  // ↳ Wie ein Rechtsklick in der Bildmitte.
        Pad(JoyButton.B,true);Pad(JoyButton.B,false);yield return 0;  // ↳ B wie Esc.
        Must(Panel==""&&PadAim,"B schließt die Handgriffe, das Fadenkreuz bleibt");  // ↳ Weiter mit dem Gamepad.
        Pad(JoyButton.A,true);Pad(JoyButton.A,false);yield return 0;var byPad=(Panel,Selected);Open("");yield return 0;  // ↳ A am Fadenkreuz.
        MouseAt(EgoCentre);MouseAt(EgoCentre,false);yield return 0;var byMouse=(Panel,Selected);Open("");yield return 0;  // ↳ Derselbe Klick mit der Maus.
        Must(byPad==byMouse&&byPad.Panel!=""&&byPad.Selected==V.Home.Id,$"A wirkt in der Hofansicht wie ein Linksklick am Fadenkreuz, {byPad} statt {byMouse}");  // ↳ Dieselbe Karte des Wohnhauses.
        Must(!PadAim&&!Ui.CrosshairShown,"Der Mausklick nimmt das Fadenkreuz weg");  // ↳ Zurück zum Zeiger.
        // Ohne Fadenkreuz wählt A wie bisher die Leiste, Y wirkt dort nicht. B verlässt die Leiste.
        Pad(JoyButton.A,true);Pad(JoyButton.A,false);yield return 0;  // ↳ A ohne vorherigen Stick.
        Must(Ui.HasCursor&&!PadAim&&V.Player.Jobs.Count==0,"Ohne Fadenkreuz wählt A in der Hofansicht die Leiste");  // ↳ Wie bisher, kein Klick in die Welt.
        Pad(JoyButton.Y,true);Pad(JoyButton.Y,false);yield return 0;  // ↳ Y bei gewählter Leiste.
        Must(!w.Ego&&Ui.HasCursor,"Y wechselt die Ansicht nicht, solange die Leiste gewählt ist");  // ↳ Die Menüsteuerung bleibt.
        for(int i=0;i<3&&(Ui.HasCursor||Panel!="");i++){Pad(JoyButton.B,true);Pad(JoyButton.B,false);yield return 0;}  // ↳ B wie Esc, bis die Leiste verlassen ist.
        Must(!Ui.HasCursor&&Panel=="","B verlässt die Leiste");  // ↳ Zurück zum Hof.
        // Y wechselt wie die Taste in die Ego-Ansicht.
        Pad(JoyButton.Y,true);Pad(JoyButton.Y,false);yield return 0;UpdateEgoLook();  // ↳ Y drücken.
        Must(w.Ego,"Y wechselt in die Ego-Ansicht");  // ↳ Ausgangslage für die Ego-Proben.
        // Totzone: kleine Ruhewerte bewegen nichts.
        Stick(JoyAxis.LeftX,.15f);Stick(JoyAxis.RightY,.18f);  // ↳ Typische Ruhewerte abgenutzter Sticks.
        Must(PadStick(JoyAxis.LeftX,JoyAxis.LeftY)==Vector2.Zero&&PadStick(JoyAxis.RightX,JoyAxis.RightY)==Vector2.Zero,"Totzone");  // ↳ Keine Bewegung.
        Rest();  // ↳ Sticks loslassen.
        // Gehen mit dem linken Stick in Blickrichtung.
        var at=V.Player.At;  // ↳ Ausgangsfeld der Hofperson.
        var free=new[]{(1,0),(-1,0),(0,1),(0,-1)}.First(d=>Enumerable.Range(1,4).All(i=>V.Map.Free(new(at.X+d.Item1*i,at.Z+d.Item2*i))));  // ↳ Vier freie Felder in gerader Linie.
        w.Yaw=Mathf.Atan2(-free.Item1,-free.Item2);w.EgoPitch=0;  // ↳ Blick in diese Richtung.
        Stick(JoyAxis.LeftY,-1);  // ↳ Stick nach vorn.
        for(int i=0;i<60;i++)Frame();  // ↳ Eine Sekunde gehalten.
        Rest();for(int i=0;i<240&&(i==0||V.Player.Jobs.Count>0);i++)Frame();  // ↳ Loslassen, die Hofperson hält an.
        var walked=new Vector2(V.Player.At.X-at.X,V.Player.At.Z-at.Z);  // ↳ Zurückgelegter Weg.
        Must(walked.Dot(new Vector2(free.Item1,free.Item2))>=1&&V.Player.Jobs.Count==0,"Linker Stick geht in Blickrichtung und hält beim Loslassen");  // ↳ Über denselben Gehbefehl wie W.
        // Blick mit dem rechten Stick: rechts dreht nach rechts, unten senkt den Blick, Spielstand bleibt.
        var saved=ValleyStore.Encode(V);yaw=w.Yaw;pitch=w.EgoPitch;  // ↳ Stand vor dem Blicken.
        Stick(JoyAxis.RightX,1);for(int i=0;i<30;i++)Look();Rest();  // ↳ Eine halbe Sekunde nach rechts.
        float turned=Mathf.RadToDeg(Mathf.Wrap(yaw-w.Yaw,-Mathf.Pi,Mathf.Pi)),expected=.5f*PadTurn*rate*InputScale*(Desk.FlipX?-1:1);  // ↳ Drehung und Erwartung in Grad.
        Must(Math.Abs(turned-expected)<2,$"Rechter Stick dreht nach rechts, {turned:0} statt {expected:0} Grad");  // ↳ Wie die Maus nach rechts.
        Stick(JoyAxis.RightY,1);for(int i=0;i<12;i++)Look();Rest();  // ↳ Kurz nach unten.
        float lowered=Mathf.RadToDeg(pitch-w.EgoPitch),down=.2f*PadTilt*rate*InputScale*(Desk.FlipY?-1:1);  // ↳ Gesenkter Blick und Erwartung in Grad.
        Must(Math.Abs(lowered-down)<2&&ValleyStore.Encode(V).SequenceEqual(saved),$"Rechter Stick senkt den Blick ohne Spielstand, {lowered:0} statt {down:0} Grad");  // ↳ 0,2 Sekunden mal 95 Grad je Sekunde.
        bool flip=Desk.FlipY;Desk.FlipY=!flip;pitch=w.EgoPitch;  // ↳ Neigen umkehren wie in Steuerung & Touchpad.
        Stick(JoyAxis.RightY,1);for(int i=0;i<12;i++)Look();Rest();Desk.FlipY=flip;  // ↳ Wieder nach unten, Einstellung zurück.
        Must(w.EgoPitch>pitch,"Neigen umkehren gilt auch für den Stick");  // ↳ Umgekehrt hebt der Stick nach unten den Blick.
        // Knöpfe: A wirkt wie ein Linksklick am Fadenkreuz, X wie ein Rechtsklick, B schließt das Weltmenü wie bisher.
        void Aim(Vector3 point){for(int i=0;i<3;i++){w.Camera(V,h,true);var d=point-w.Eye.GlobalPosition;w.Turn(Mathf.RadToDeg(Mathf.Wrap(w.Yaw-Mathf.Atan2(-d.X,-d.Z),-Mathf.Pi,Mathf.Pi)),Mathf.RadToDeg(w.EgoPitch-Mathf.Atan2(d.Y,new Vector2(d.X,d.Z).Length())));}w.Camera(V,h,true);}  // ↳ Fadenkreuz auf einen Punkt richten, wie mit dem rechten Stick.
        var here=V.Player.At;var ground=new Cell(here.X+free.Item1*2,here.Z+free.Item2*2);  // ↳ Freies Feld zwei Schritte voraus.
        Must(V.Map.Free(ground),"Freies Feld voraus");  // ↳ Ziel für den Klick.
        Aim(w.OnGround(WorldView.Grid(ground) with{Y=0}));Pad(JoyButton.A,true);Pad(JoyButton.A,false);yield return 0;  // ↳ A drücken und loslassen.
        Must(w.Ego&&V.Player.Jobs.Count==1&&V.Player.Jobs[0] is {Tool:"walk"} step&&step.Goal==ground,"A schickt die Hofperson zum Boden am Fadenkreuz");  // ↳ Wie ein Linksklick.
        for(int i=0;i<600&&V.Player.Jobs.Count>0;i++)Frame();  // ↳ Hingehen.
        Aim(WorldView.Locate(V.Home)+Vector3.Up*.5f);Pad(JoyButton.X,true);yield return 0;  // ↳ Fadenkreuz aufs Wohnhaus, X drücken.
        Must(Panel=="context",$"X öffnet das Weltmenü am Fadenkreuz, offen ist „{Panel}“");  // ↳ Wie ein Rechtsklick.
        Pad(JoyButton.X,false);  // ↳ Loslassen erreicht die Eingabe auch bei offenem Menü.
        Pad(JoyButton.A,true);Pad(JoyButton.A,false);yield return 0;  // ↳ Mit offenem Menü bleibt A bei der Menüsteuerung.
        Must(Panel=="context"&&V.Player.Jobs.Count==0,"Mit offenem Weltmenü bedient A das Menü und klickt nicht in die Welt");  // ↳ Kein Weltauftrag.
        Pad(JoyButton.B,true);Pad(JoyButton.B,false);yield return 0;  // ↳ B wie Esc.
        if(Panel!=""){Pad(JoyButton.B,true);Pad(JoyButton.B,false);yield return 0;}  // ↳ Ein zweites B verlässt die Menüsteuerung, falls A sie geöffnet hat.
        Must(Panel==""&&w.Ego,"B schließt das Weltmenü, die Ego-Ansicht bleibt");  // ↳ Zurück zum Blick.
        // Ohne Mausblick erscheint das Fadenkreuz, sobald das Gamepad benutzt wird, die Maus nimmt es wieder weg.
        bool mouseLook=Desk.EgoMouse;Desk.EgoMouse=false;UpdateEgoLook();yield return 0;  // ↳ Kamera → Mausblick mit Fadenkreuz aus.
        Must(!EgoLook&&PadAim&&Ui.CrosshairShown,"Nach Sticks und Knöpfen zeigt das Fadenkreuz auch ohne Mausblick die Bildmitte");  // ↳ Zuletzt war das Gamepad in der Hand.
        Mouse();Must(!PadAim&&!Ui.CrosshairShown,"Mausbewegung nimmt das Fadenkreuz weg");  // ↳ Zurück zum sichtbaren Zeiger wie bisher.
        Stick(JoyAxis.RightX,.6f);Look();Rest();  // ↳ Kurz mit dem rechten Stick blicken.
        Must(PadAim&&Ui.CrosshairShown,"Der Stick zeigt ohne Mausblick das Fadenkreuz");  // ↳ A und X zielen sichtbar auf die Bildmitte.
        Mouse();Must(!PadAim&&!Ui.CrosshairShown,"Mausbewegung nimmt das Fadenkreuz wieder weg");  // ↳ Vor dem Knopfdruck ohne Fadenkreuz.
        var near=new[]{(1,0),(-1,0),(0,1),(0,-1)}.Select(d=>new Cell(V.Player.At.X+d.Item1*2,V.Player.At.Z+d.Item2*2)).First(c=>V.Map.Free(c));  // ↳ Ein freies Feld zwei Schritte entfernt.
        Aim(w.OnGround(WorldView.Grid(near) with{Y=0}));Pad(JoyButton.A,true);Pad(JoyButton.A,false);yield return 0;  // ↳ A ohne Mausblick drücken und loslassen.
        Must(PadAim&&Ui.CrosshairShown&&V.Player.Jobs.Count==1&&V.Player.Jobs[0] is {Tool:"walk"} plain&&plain.Goal==near,"Ohne Mausblick zeigt A das Fadenkreuz und klickt dort");  // ↳ Derselbe Klick an der Bildmitte.
        for(int i=0;i<600&&V.Player.Jobs.Count>0;i++)Frame();  // ↳ Hingehen.
        Desk.EgoMouse=mouseLook;UpdateEgoLook();yield return 0;  // ↳ Mausblick wieder wie vorher.
        Pad(JoyButton.Y,true);Pad(JoyButton.Y,false);yield return 0;UpdateEgoLook();Rest();  // ↳ Y führt zurück, Sticks in Ruhe für die folgenden Proben.
        Must(!w.Ego,"Y führt zurück in die Hofansicht");  // ↳ Wie die Taste Y.
        // Zurück führt wie H zum eigenen Hof.
        w.Target+=new Vector3(30,0,-30);w.Camera(V,h,true);  // ↳ Weit weg vom Wohnhaus.
        Pad(JoyButton.Back,true);Pad(JoyButton.Back,false);yield return 0;  // ↳ Zurück drücken.
        var home=WorldView.Locate(V.Home)+new Vector3(3,0,4);  // ↳ Ziel von „Zum eigenen Hof“.
        Must(new Vector2(w.Target.X-home.X,w.Target.Z-home.Z).Length()<.1f,"Zurück führt wie H zum eigenen Hof");  // ↳ Derselbe Befehl wie die Taste.
        // Stick-Tempo: Bei 200 Prozent dreht der rechte Stick doppelt so weit.
        Desk.PadRate=200;yaw=w.Yaw;Stick(JoyAxis.RightX,1);for(int i=0;i<30;i++)Look();Rest();Desk.PadRate=(int)MathF.Round(rate*100);  // ↳ Eine halbe Sekunde mit doppeltem Tempo.
        float fast=Mathf.RadToDeg(Mathf.Wrap(yaw-w.Yaw,-Mathf.Pi,Mathf.Pi)),twice=hofTurn*2/rate;  // ↳ Drehung und Erwartung in Grad.
        Must(Math.Abs(fast-twice)<1.5f,$"Stick-Tempo 200 Prozent dreht doppelt so weit, {fast:0} statt {twice:0} Grad");  // ↳ Eigene Empfindlichkeit des Gamepads.
        // Gamepadseite in der Tastenübersicht: Belegung, Stick-Tempo am Regler, im Fensterprofil gespeichert, Standardtempo.
        Ui.OpenKeys();yield return 0;yield return 0;  // ↳ F4 → Alle Tasten.
        Hit("Gamepad");yield return 0;yield return 0;  // ↳ Verweis im Fensterkopf.
        Must(Ui.PadView&&Ui.ShowsField("pad-rate")&&Hud.PadRows.Length==12,"Gamepadseite mit Belegung und Stick-Tempo");  // ↳ Zwölf Zeilen mit „A halten“, dem rechten Stick und RB, darunter der Regler.
        Ui.Widget<HSlider>("pad-rate").Value=150;yield return 0;  // ↳ Regler auf 150 Prozent.
        Must(Desk.PadRate==150,$"Stick-Tempo am Regler, {Desk.PadRate} Prozent");  // ↳ Gilt sofort.
        Hit("Tasten schließen");yield return 0;GetDesk(DeskSlot);  // ↳ Schließen speichert das Fensterprofil, danach neu laden.
        Must(Panel==""&&Desk.PadRate==150,"Stick-Tempo im Fensterprofil gespeichert");  // ↳ Wie die übrigen Kameraeinstellungen.
        Ui.OpenKeys();yield return 0;yield return 0;  // ↳ Wieder öffnen.
        Must(Ui.KeysOpen&&!Ui.PadView,"Die Übersicht öffnet wieder mit den Tasten");  // ↳ Tasten zuerst.
        Hit("Gamepad");yield return 0;Hit("Standardtempo");yield return 0;  // ↳ Stick-Tempo zurücksetzen.
        Must(Desk.PadRate==100,"Standardtempo setzt 100 Prozent");  // ↳ Nur das Stick-Tempo.
        Hit("Tastatur");yield return 0;  // ↳ Zurück zu den Tasten.
        Must(Ui.KeysOpen&&!Ui.PadView,"Tastatur führt zurück zu den Tasten");  // ↳ Dieselbe Übersicht.
        Open("");yield return 0;Desk.PadRate=(int)MathF.Round(rate*100);PersistDesk();  // ↳ Fensterprofil wie vor der Probe.
        var high=new Desk{PadRate=999};high.Clamp();var low=new Desk{PadRate=5};low.Clamp();  // ↳ Werte außerhalb des Reglers.
        var older=System.Text.Json.JsonSerializer.Deserialize<Desk>("{\"Travel\":120}")!;older.Clamp();  // ↳ Profil von vor dem Stick-Tempo.
        Must(high.PadRate==Desk.PadFast&&low.PadRate==Desk.PadSlow&&older.PadRate==100,"Stick-Tempo begrenzt, ältere Profile mit 100 Prozent");  // ↳ Laden bleibt sicher.
        // Werkzeug mit Seitenfenster nur mit dem Gamepad: Start und Steuerkreuz wählen „Beete“, der Stick zeigt das Fadenkreuz
        // neben dem Fenster, gehaltenes A malt mit der bewegten Kamera, RB legt das Beet an, X nimmt einen Strich zurück, B verwirft einen neuen Entwurf.
        // Das Steuerkreuz ändert die Breite, der gedrückte rechte Stick stellt Strich und Entwurf wieder her (BP-100.08).
        phase="Egopad Beetwerkzeug";LoadWorld(Valley.Create(263));yield return 0;w=World;  // ↳ Eigener Name in Fehlermeldungen, frische Wiese ohne Aufträge für das Beet.
        Open("");Paused=false;Rest();Mouse();  // ↳ Ohne Fenster und ohne Fadenkreuz beginnen.
        w.Focus(new(2.2f,0,3.05f),15);w.Pitch=1.23f;w.Yaw=0;w.Camera(V,h,true);yield return 0;  // ↳ Dieselbe freie Wiese wie die Probe der freien Beetkontur.
        decimal purse=V.F.Money;  // ↳ Ein ebenerdiges Beet kostet nur Handarbeit.
        Pad(JoyButton.Start,true);Pad(JoyButton.Start,false);yield return 0;  // ↳ Start wählt die Leiste.
        int presses=0;  // ↳ Zählt die Schritte mit dem Steuerkreuz.
        for(;presses<200&&Ui.HasCursor&&Ui.FocusLabel!="Beete";presses++){Pad(JoyButton.DpadDown,true);Pad(JoyButton.DpadDown,false);yield return 0;}  // ↳ Mit dem Steuerkreuz bis „Beete“.
        Must(Ui.FocusLabel=="Beete",$"Start und Steuerkreuz erreichen „Beete“, gewählt ist „{Ui.FocusLabel}“");  // ↳ Dieselbe Schaltfläche wie mit der Maus.
        Pad(JoyButton.A,true);Pad(JoyButton.A,false);yield return 0;yield return 0;  // ↳ A bestätigt die gewählte Schaltfläche.
        Must(Panel=="garden"&&Tool=="hoe"&&InkBed&&!Ui.HasCursor&&!PadAim,$"A öffnet das Beetwerkzeug noch ohne Fadenkreuz, offen ist „{Panel}“");  // ↳ Wie „Beete“ mit der Maus.
        Stick(JoyAxis.LeftX,.6f);Look();Rest();yield return 0;  // ↳ Kurz mit dem Stick zielen.
        Must(PadAim&&Ui.CrosshairShown&&!Ui.Covered(EgoCentre),"Neben dem Beetfenster zeigt der Stick das Fadenkreuz");  // ↳ Die Bildmitte liegt frei.
        // Steuerkreuz hoch und runter ändern wie Strg und Mausrad die Breite der nächsten Spitze, frei gemalt von Vorgabe zu
        // Vorgabe des Fensters, auch von einem Zwischenwert aus. Die Leiste bleibt dabei ungewählt (BP-100.08).
        int inkStart=InkWidth;Pad(JoyButton.DpadUp,true);Pad(JoyButton.DpadUp,false);yield return 0;  // ↳ Hoch drücken und loslassen.
        int inkUp=InkWidth;SetInkWidth(45);Pad(JoyButton.DpadUp,true);Pad(JoyButton.DpadUp,false);yield return 0;  // ↳ Von 45 cm aus eine Vorgabe höher.
        int inkOdd=InkWidth;Pad(JoyButton.DpadDown,true);Pad(JoyButton.DpadDown,false);yield return 0;  // ↳ Eine Vorgabe tiefer.
        Must(inkStart==100&&inkUp==200&&inkOdd==60&&InkWidth==30&&PadAim&&!Ui.HasCursor&&Panel=="garden",  // ↳ Dieselben Stufen wie die Felder 10 bis 300 im Beetfenster.
            $"Steuerkreuz ändert die Breite der Spitze, {inkStart} auf {inkUp} cm, von 45 auf {inkOdd} und {InkWidth} cm, Leiste gewählt: {Ui.HasCursor}");  // ↳ Nennt jede Stufe.
        Must(Ui.InkHint()=="Mit A und Stick malen, ↑ ↓ ändern die Breite, verbundene Enden füllen.","Vor dem ersten Strich nennt das Beetfenster A, Stick und Steuerkreuz · "+Ui.InkHint());  // ↳ Der Hinweis zeigt die Breite am Steuerkreuz.
        SetInkWidth(inkStart);yield return 0;  // ↳ Der folgende Strich malt mit der Ausgangsbreite von 1 m.
        var aimed=w.Target;  // ↳ Kameraziel zu Beginn des Strichs.
        var lint=Ui.FaceIssues.ToHashSet();  // ↳ Befunde der Bedienregeln vor dem Zeichnen mit dem Gamepad.
        Pad(JoyButton.A,true);yield return 0;  // ↳ A drücken und halten.
        Must(PadStroke&&SteerFree&&pressWorld,"Gehaltenes A beginnt am Fadenkreuz einen Strich, die Kamera bleibt beweglich");  // ↳ Anders als beim Ziehen mit der Maus.
        Stick(JoyAxis.LeftX,.6f);for(int i=0;i<40;i++){Look();PadFollow();yield return 0;}Rest();  // ↳ Halb nach rechts, der Strich folgt der Bildmitte.
        float drawn=(w.Target-aimed).Length();  // ↳ Weg der Kamera während des Strichs.
        float stroke=inkSamples.Count<2?0:new Vector2(inkSamples[^1].X-inkSamples[0].X,inkSamples[^1].Z-inkSamples[0].Z).Length()/100;  // ↳ Länge des Strichs in Metern zwischen erstem und letztem Punkt.
        Must(drawn>1&&Math.Abs(stroke-drawn)<.25f,$"Der Strich folgt dem Fadenkreuz, {stroke:0.00} m Strich bei {drawn:0.00} m Kamerafahrt");  // ↳ Die Bildmitte tastet den Boden unter der bewegten Kamera ab.
        Pad(JoyButton.A,false);yield return 0;yield return 0;  // ↳ Loslassen beendet den Strich am Fadenkreuz.
        Must(!pressWorld&&Draft!=null&&BedPreview is {Ready.Count:1,Skipped.Count:0,Painted.Length:1}&&BedPreview.Area>1.6&&Ui.HasAction("Beete anlegen")&&V.F.Money==purse&&!V.Busy,  // ↳ Ein zusammenhängendes Beet, länger als ein einzelner Abdruck.
            $"Mit A und Stick gemaltes Beet, {stroke:0.0} m Strich, {BedPreview?.Area:0.00} m² · {BedPreview?.Hint}");  // ↳ Nennt bei einer Sperre die Ursache.
        double painted=BedPreview!.Area;  // ↳ Fläche vor der Bestätigung.
        Pad(JoyButton.RightShoulder,true);Pad(JoyButton.RightShoulder,false);yield return 0;  // ↳ RB wie Enter.
        Must(V.Player.Jobs.Count==1&&V.Player.Jobs[0].Form is {Style:PlotStyle.InkBed} dug&&Math.Abs(dug.Area-painted)<.0001&&V.F.Money==purse,"RB legt das gemalte Beet an wie Enter");  // ↳ Derselbe Auftrag wie „Beete anlegen“.
        Stick(JoyAxis.LeftY,1);for(int i=0;i<30;i++)Look();Rest();  // ↳ Ein Stück weiter auf die freie Wiese.
        Pad(JoyButton.A,true);Stick(JoyAxis.LeftX,-1);for(int i=0;i<20;i++){Look();PadFollow();yield return 0;}Rest();Pad(JoyButton.A,false);yield return 0;  // ↳ Ein zweiter Strich.
        Must(Draft!=null&&Panel=="garden","Zweiter Strich als Entwurf");  // ↳ Noch nicht bestätigt.
        // X nimmt wie Strg + Z nur den letzten Strich zurück, der Entwurf davor bleibt (BP-100.08).
        double second=BedPreview?.Area??0;int steps=undoPoints.Count;  // ↳ Fläche und Rücknahmeschritte nach dem zweiten Strich.
        Pad(JoyButton.A,true);Stick(JoyAxis.LeftY,1);for(int i=0;i<15;i++){Look();PadFollow();yield return 0;}Rest();Pad(JoyButton.A,false);yield return 0;  // ↳ Ein dritter Strich weiter auf die Wiese.
        double third=BedPreview?.Area??0;  // ↳ Fläche mit dem dritten Strich.
        Must(third>second+.5&&undoPoints.Count==steps+1,$"Dritter Strich vergrößert den Entwurf, {second:0.00} auf {third:0.00} m²");  // ↳ Ein neuer Rücknahmeschritt.
        Pad(JoyButton.X,true);Pad(JoyButton.X,false);yield return 0;  // ↳ X drücken und loslassen.
        Must(Draft!=null&&Panel=="garden"&&undoPoints.Count==steps&&Math.Abs((BedPreview?.Area??0)-second)<.0001&&V.Player.Jobs.Count==1,  // ↳ Derselbe Schritt wie Strg + Z.
            $"X nimmt den dritten Strich zurück, {BedPreview?.Area:0.00} m² statt {third:0.00} m²");  // ↳ Der zweite Strich bleibt als Entwurf.
        // Der gedrückte rechte Stick stellt wie Strg + Y den zurückgenommenen Strich wieder her, X nimmt ihn erneut zurück (BP-100.08).
        Pad(JoyButton.RightStick,true);Pad(JoyButton.RightStick,false);yield return 0;  // ↳ Rechten Stick drücken und loslassen.
        double again=BedPreview?.Area??0;  // ↳ Fläche nach dem Wiederholen.
        Must(Draft!=null&&Panel=="garden"&&undoPoints.Count==steps+1&&!HasRedo&&Math.Abs(again-third)<.0001,$"Rechter Stick stellt den dritten Strich wieder her, {again:0.00} m² wie {third:0.00} m²");  // ↳ Derselbe Schritt wie Strg + Y.
        Must(Ui.InkHint()=="RB legt an. X nimmt zurück, der rechte Stick stellt wieder her.","Nach dem Strich nennt das Beetfenster RB, X und den rechten Stick · "+Ui.InkHint());  // ↳ Erklärt die nächsten Schritte.
        Must(!Ui.InkDetail().Contains("Enter")&&!Ui.InkDetail().Contains("Strg"),"Die untere Leiste nennt mit dem Gamepad keine Tasten · "+Ui.InkDetail());  // ↳ Dort steht die Fläche, die Zeile darunter nennt die Knöpfe.
        Pad(JoyButton.X,true);Pad(JoyButton.X,false);yield return 0;  // ↳ X nimmt den dritten Strich wieder zurück.
        Must(undoPoints.Count==steps&&HasRedo&&Math.Abs((BedPreview?.Area??0)-second)<.0001,"X nimmt den wiederhergestellten Strich erneut zurück");  // ↳ Zurück auf den zweiten Strich.
        var drawnIssues=Ui.FaceIssues.Except(lint).ToArray();Must(drawnIssues.Length==0,"Beetfenster mit Gamepadhinweis ohne Regelbefund · "+string.Join(" / ",drawnIssues));  // ↳ Der längere Hinweis mit X ragt in keine Schaltfläche.
        Pad(JoyButton.B,true);Pad(JoyButton.B,false);yield return 0;  // ↳ B wie Esc.
        Must(Draft==null&&Panel=="garden"&&V.Player.Jobs.Count==1&&Note=="Entwurf zurückgenommen. Der rechte Stick stellt ihn wieder her.",$"B verwirft den Entwurf, das Beetfenster bleibt offen, Meldung „{Note}“");  // ↳ Der angelegte Auftrag bleibt, die Meldung nennt den Weg zurück am Gamepad.
        Pad(JoyButton.RightStick,true);Pad(JoyButton.RightStick,false);yield return 0;  // ↳ Rechten Stick drücken wie Strg + Y.
        Must(Draft!=null&&Panel=="garden"&&Note=="Entwurf wiederhergestellt."&&Math.Abs((BedPreview?.Area??0)-second)<.0001,$"Rechter Stick stellt den verworfenen Entwurf wieder her, {BedPreview?.Area:0.00} m² · {Note}");  // ↳ Derselbe Entwurf wie vor B.
        Pad(JoyButton.B,true);Pad(JoyButton.B,false);yield return 0;  // ↳ Wieder verwerfen, die folgenden Werkzeuge beginnen leer.
        Must(Draft==null&&Panel=="garden","B verwirft den wiederhergestellten Entwurf");  // ↳ Wie zuvor.
        // Im Feinraster und im Meterpinsel ändert das Steuerkreuz die Breite in deren Stufen (BP-100.08).
        Hit("Fein 10 cm");yield return 0;int fine=FineRadius;Pad(JoyButton.DpadUp,true);Pad(JoyButton.DpadUp,false);yield return 0;int fineUp=FineRadius;  // ↳ Feinraster, eine Stufe breiter.
        Hit("Meterpinsel");yield return 0;SetBrush(0);Pad(JoyButton.DpadUp,true);Pad(JoyButton.DpadUp,false);yield return 0;int meter=BrushRadius;  // ↳ Meterpinsel, eine Stufe breiter.
        Must(Layout==PlotStyle.Paint&&fine==0&&fineUp==1&&meter==1&&!Ui.HasCursor&&Panel=="garden",$"Steuerkreuz ändert die Breite im Feinraster auf {10+20*fineUp} cm und im Meterpinsel auf Ø {2*meter+1} m");  // ↳ Dieselben Stufen wie Regler und Mausrad.
        SetBrush(0);Hit("Frei");yield return 0;  // ↳ Zurück zum freien Zeichnen mit schmalster Meterspitze.
        var tools=new List<string>();  // ↳ Werkzeugfenster, neben denen das Fadenkreuz erscheint.
        foreach(var (tool,label) in new[]{("sow","Saatgut"),("water","Gießen"),("build","Bauen")}){  // ↳ Saatgut, Gießen und Bauen wie die Beete.
            SwitchTool(tool);yield return 0;yield return 0;Stick(JoyAxis.LeftX,.6f);Look();Rest();  // ↳ Werkzeug wählen und kurz zielen.
            Must(PadAim&&Ui.CrosshairShown&&!Ui.Covered(EgoCentre),$"Neben dem Fenster „{Panel}“ zeigt der Stick das Fadenkreuz");  // ↳ Das Fenster lässt die Bildmitte frei.
            if(tool=="sow"){  // ↳ Ohne Pinsel wählt das Steuerkreuz wie bisher die Leiste.
                Pad(JoyButton.DpadUp,true);Pad(JoyButton.DpadUp,false);yield return 0;  // ↳ Hoch drücken und loslassen.
                Must(Ui.HasCursor&&Panel=="seeds","Neben dem Saatgut ohne Pinsel wählt das Steuerkreuz die Leiste");  // ↳ Wie F6.
                Pad(JoyButton.B,true);Pad(JoyButton.B,false);yield return 0;Stick(JoyAxis.LeftX,.6f);Look();Rest();  // ↳ B verlässt die Leiste, der Stick zielt wieder.
                Must(!Ui.HasCursor&&Panel=="seeds"&&PadAim,"B verlässt die Leiste, Saatgut bleibt offen");  // ↳ Das Werkzeug bleibt gewählt.
            }  // ↳ Ende der Probe ohne Pinsel.
            if(tool=="build"){  // ↳ Beim Bauen dreht LB den Entwurf wie R.
                int turn=PlanTurn;Pad(JoyButton.LeftShoulder,true);Pad(JoyButton.LeftShoulder,false);yield return 0;  // ↳ LB drücken und loslassen.
                Must(PlanTurn==(turn+1)%4&&Panel=="build","LB dreht den Bauentwurf wie R");  // ↳ Eine Vierteldrehung, das Bauen bleibt offen.
            }  // ↳ Ende der Drehprobe.
            tools.Add(label);  // ↳ Name des Werkzeugs für die Ergebniszeile.
        }  // ↳ Ende der Werkzeugfenster.
        // Mähpinsel ohne Seitenfenster: Das Steuerkreuz ändert die Breite, X nimmt nur den letzten Strich zurück, statt am
        // Fadenkreuz wie ein Rechtsklick den ganzen Entwurf zu verwerfen, der gedrückte rechte Stick stellt ihn wieder her (BP-100.08).
        SwitchTool("mowbrush");SetBrush(0);yield return 0;yield return 0;Stick(JoyAxis.LeftX,.6f);Look();Rest();  // ↳ Mähpinsel wählen und kurz zielen.
        Must(Panel==""&&Tool=="mowbrush"&&PadAim&&!Ui.HasCursor,"Mähpinsel mit Fadenkreuz");  // ↳ Ohne Seitenfenster wie ohne Werkzeug.
        for(int i=0;i<=FieldBrush.Limit;i++){Pad(JoyButton.DpadUp,true);Pad(JoyButton.DpadUp,false);yield return 0;}  // ↳ Einmal öfter als es Stufen gibt.
        int widest=BrushRadius;Pad(JoyButton.DpadDown,true);Pad(JoyButton.DpadDown,false);yield return 0;  // ↳ Eine Stufe schmaler.
        Must(widest==FieldBrush.Limit&&BrushRadius==FieldBrush.Limit-1&&!Ui.HasCursor&&Panel=="",$"Steuerkreuz ändert die Mähbreite bis Ø {2*widest+1} m und zurück auf Ø {2*BrushRadius+1} m");  // ↳ Dieselbe Grenze wie „+“.
        SetBrush(0);int mowSteps=undoPoints.Count;yield return 0;  // ↳ Schmale Spur und Rücknahmeschritte vor den Strichen.
        Pad(JoyButton.A,true);Stick(JoyAxis.LeftX,.6f);for(int i=0;i<20;i++){Look();PadFollow();yield return 0;}Rest();Pad(JoyButton.A,false);yield return 0;  // ↳ Erster Mähstrich.
        Pad(JoyButton.A,true);Stick(JoyAxis.LeftY,1);for(int i=0;i<15;i++){Look();PadFollow();yield return 0;}Rest();Pad(JoyButton.A,false);yield return 0;  // ↳ Zweiter Mähstrich.
        int mowDrawn=undoPoints.Count,mowPixels=LawnPixels;  // ↳ Schritte und Fläche mit beiden Strichen.
        Must(Draft!=null&&mowDrawn==mowSteps+2&&mowPixels>0,$"Zwei Mähstriche mit A und Stick, {mowDrawn-mowSteps} Schritte, {mowPixels} Pixel");  // ↳ Ausgangslage für die Rücknahme.
        Pad(JoyButton.X,true);Pad(JoyButton.X,false);yield return 0;  // ↳ X drücken und loslassen.
        Must(Draft!=null&&Panel==""&&Tool=="mowbrush"&&undoPoints.Count==mowDrawn-1&&HasRedo&&LawnPixels<mowPixels,$"X nimmt im Mähpinsel nur den zweiten Strich zurück, {undoPoints.Count-mowSteps} von {mowDrawn-mowSteps} Schritten, Fenster „{Panel}“");  // ↳ Wie Strg + Z, nicht wie ein Rechtsklick.
        Pad(JoyButton.RightStick,true);Pad(JoyButton.RightStick,false);yield return 0;  // ↳ Rechten Stick drücken.
        Must(undoPoints.Count==mowDrawn&&!HasRedo&&LawnPixels==mowPixels,$"Rechter Stick stellt im Mähpinsel den Strich wieder her, {LawnPixels} von {mowPixels} Pixeln");  // ↳ Wie Strg + Y.
        Pad(JoyButton.B,true);Pad(JoyButton.B,false);yield return 0;  // ↳ B verwirft den Mähentwurf wie Esc.
        Must(Draft==null&&Tool=="mowbrush","B verwirft den Mähentwurf");  // ↳ Der Pinsel bleibt gewählt.
        // Ein Fenster ohne Werkzeug bedient A wie bisher: Der Stick zeigt dort kein Fadenkreuz, A wählt die Schaltflächen.
        Open("paper");yield return 0;yield return 0;Stick(JoyAxis.LeftX,.6f);Look();Rest();  // ↳ Talbote neben dem Hof.
        Must(!PadAim&&!Ui.CrosshairShown,"Neben einem Fenster ohne Werkzeug bleibt der Zeiger");  // ↳ Lesen statt Klicken in die Welt.
        Pad(JoyButton.A,true);Pad(JoyButton.A,false);yield return 0;  // ↳ A wie bisher.
        Must(Panel=="paper"&&Ui.HasCursor&&V.Player.Jobs.Count==1,"Neben einem Fenster ohne Werkzeug wählt A die Schaltflächen");  // ↳ Kein Klick in die Welt.
        for(int i=0;i<3&&(Ui.HasCursor||Panel!="");i++){Pad(JoyButton.B,true);Pad(JoyButton.B,false);yield return 0;}  // ↳ B verlässt Auswahl und Fenster.
        Must(!Ui.HasCursor&&Panel=="","B schließt den Talboten");  // ↳ Zurück zum Hof.
        Mouse();Must(!PadAim&&!Ui.CrosshairShown,"Mausbewegung schaltet in der Hofansicht zurück zum Zeiger");  // ↳ Die folgenden Proben beginnen mit der Maus.
        GD.Print($"OK EGOPAD · Hofansicht: linker Stick schiebt wie W {byStick.Length():0.0} m, halber Ausschlag {half:0.00}, rechter Stick dreht {hofTurned:0} Grad und blickt {steeper:0} Grad steiler, RT zoomt auf {zoomed:0.00} und LT zurück, Spielstand unverändert, Fadenkreuz, X öffnet die Handgriffe am Wohnhaus, A wirkt wie ein Linksklick, ohne Fadenkreuz wählt A die Leiste, Y wechselt die Ansicht, Zurück führt zum Hof, Stick-Tempo 200 Prozent dreht {fast:0} Grad, Gamepadseite mit Stick-Tempo im Fensterprofil · Ego-Ansicht: Totzone, linker Stick geht {walked.Length():0} Felder in Blickrichtung und hält beim Loslassen, rechter Stick dreht {turned:0} Grad nach rechts und senkt den Blick um {lowered:0} Grad, Neigen umkehren gilt, Spielstand unverändert, A geht zum Boden am Fadenkreuz, X öffnet dort das Weltmenü, B schließt es, ohne Mausblick zeigen Stick und A das Fadenkreuz, die Maus nimmt es weg · Beetwerkzeug: Start und {presses} Schritte mit dem Steuerkreuz bis „Beete“, Fadenkreuz neben dem Fenster, gehaltenes A malt bei {drawn:0.0} m Kamerafahrt einen Strich von {stroke:0.0} m und {painted:0.00} m², ↑ und ↓ wählen die Breite {inkStart} auf {inkUp} cm und von 45 auf {inkOdd} cm, im Feinraster {10+20*fineUp} cm und im Meterpinsel Ø {2*meter+1} m, RB legt das Beet an, X nimmt den letzten Strich zurück, der rechte Stick stellt ihn wieder her, B verwirft einen neuen Entwurf und der rechte Stick holt ihn zurück, Fadenkreuz auch neben {string.Join(", ",tools)}, neben dem Saatgut wählt das Steuerkreuz die Leiste, LB dreht den Bauentwurf · Mähpinsel: Steuerkreuz bis Ø {2*widest+1} m, X nimmt den zweiten Strich zurück und der rechte Stick stellt ihn wieder her · neben dem Talboten wählt A die Schaltflächen");  // ↳ Ergebnis der Probe, auch für Werkzeuge mit Seitenfenster und den Mähpinsel.
    }  // ↳ Ende von EgoPadChecks
}  // ↳ Ende von Main
