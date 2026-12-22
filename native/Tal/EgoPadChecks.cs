using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Clientprobe für das Gamepad in der Ego-Ansicht (BP-100.08). Die Sticks werden als echte Eingaben an Godot gegeben
// und über dieselben Wege gelesen wie im Spiel: linker Stick zum Gehen, rechter Stick für den Blick.
public partial class Main  // ↳ Ergänzt die Clientproben um das Gamepad in der Ego-Ansicht
{  // ↳ Beginn von Main
    internal IEnumerable<int> EgoPadChecks()  // ↳ Clientprobe für Sticks in der Ego-Ansicht
    {  // ↳ Beginn von EgoPadChecks
        if(!Testing)throw new InvalidOperationException("Gamepadprobe nur im isolierten Test.");  // ↳ Läuft nur im isolierten Test.
        phase="Egopad";  // ↳ Name der Probe in Fehlermeldungen.
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Frischer Hof wie in den übrigen Ego-Proben.
        var w=World;const float h=1f/60;  // ↳ Hofansicht und Bildzeit
        Open("");Paused=false;  // ↳ Kein Fenster blockiert Tasten und Kamera.
        void Stick(JoyAxis axis,float value){Input.ParseInputEvent(new InputEventJoypadMotion{Device=0,Axis=axis,AxisValue=value});Input.FlushBufferedEvents();}  // ↳ Echte Stickbewegung an Godot.
        void Rest(){foreach(var axis in new[]{JoyAxis.LeftX,JoyAxis.LeftY,JoyAxis.RightX,JoyAxis.RightY})Stick(axis,0);}  // ↳ Beide Sticks in Ruhe.
        void Frame(){w.Move(EgoPadWalk(),h);EgoPadLook(h);V.Advance(h);w.Display(V,h,false);w.Camera(V,h);}  // ↳ Ein Bild wie im Spiel ohne gedrückte Taste.
        void Look(){w.Move(EgoPadWalk(),h);EgoPadLook(h);w.Camera(V,h);}  // ↳ Ein Bild bei angehaltener Spielzeit, nur Eingabe und Kamera.
        // In der Hofansicht bleiben die Sticks ohne Wirkung.
        Stick(JoyAxis.LeftY,-1);Stick(JoyAxis.RightX,1);  // ↳ Beide Sticks voll ausgelenkt.
        Must(Mathf.IsEqualApprox(Input.GetJoyAxis(0,JoyAxis.LeftY),-1),"Stick kommt bei Godot an");  // ↳ Die Probe liest denselben Wert wie das Spiel.
        var target=w.Target;float yaw=w.Yaw;  // ↳ Hofansicht vorher.
        for(int i=0;i<30;i++)Frame();  // ↳ Eine halbe Sekunde.
        Must(!w.Ego&&EgoPadWalk()==Vector2.Zero&&w.Target.IsEqualApprox(target)&&Mathf.IsEqualApprox(w.Yaw,yaw),"Hofansicht ohne Stickwirkung");  // ↳ Unverändert wie bisher.
        Rest();KeyPress(Key.Y);yield return 0;UpdateEgoLook();  // ↳ Taste Y schaltet in die Ego-Ansicht.
        Must(w.Ego,"Ego-Ansicht");  // ↳ Ausgangslage.
        // Totzone: kleine Ruhewerte bewegen nichts.
        Stick(JoyAxis.LeftX,.15f);Stick(JoyAxis.RightY,.18f);  // ↳ Typische Ruhewerte abgenutzter Sticks.
        Must(EgoPadWalk()==Vector2.Zero&&PadStick(JoyAxis.RightX,JoyAxis.RightY)==Vector2.Zero,"Totzone");  // ↳ Keine Bewegung.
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
        var saved=ValleyStore.Encode(V);yaw=w.Yaw;float pitch=w.EgoPitch;  // ↳ Stand vor dem Blicken.
        Stick(JoyAxis.RightX,1);for(int i=0;i<30;i++)Look();Rest();  // ↳ Eine halbe Sekunde nach rechts.
        float turned=Mathf.RadToDeg(Mathf.Wrap(yaw-w.Yaw,-Mathf.Pi,Mathf.Pi)),expected=.5f*PadTurn*InputScale*(Desk.FlipX?-1:1);  // ↳ Drehung und Erwartung in Grad.
        Must(Math.Abs(turned-expected)<2,$"Rechter Stick dreht nach rechts, {turned:0} statt {expected:0} Grad");  // ↳ Wie die Maus nach rechts.
        Stick(JoyAxis.RightY,1);for(int i=0;i<12;i++)Look();Rest();  // ↳ Kurz nach unten.
        float lowered=Mathf.RadToDeg(pitch-w.EgoPitch),down=.2f*PadTilt*InputScale*(Desk.FlipY?-1:1);  // ↳ Gesenkter Blick und Erwartung in Grad.
        Must(Math.Abs(lowered-down)<2&&ValleyStore.Encode(V).SequenceEqual(saved),$"Rechter Stick senkt den Blick ohne Spielstand, {lowered:0} statt {down:0} Grad");  // ↳ 0,2 Sekunden mal 95 Grad je Sekunde.
        bool flip=Desk.FlipY;Desk.FlipY=!flip;pitch=w.EgoPitch;  // ↳ Neigen umkehren wie in Steuerung & Touchpad.
        Stick(JoyAxis.RightY,1);for(int i=0;i<12;i++)Look();Rest();Desk.FlipY=flip;  // ↳ Wieder nach unten, Einstellung zurück.
        Must(w.EgoPitch>pitch,"Neigen umkehren gilt auch für den Stick");  // ↳ Umgekehrt hebt der Stick nach unten den Blick.
        // Knöpfe: A wirkt wie ein Linksklick am Fadenkreuz, X wie ein Rechtsklick, B schließt das Weltmenü wie bisher.
        void Pad(JoyButton button,bool down){QaInput=true;_Input(new InputEventJoypadButton{ButtonIndex=button,Pressed=down});QaInput=false;}  // ↳ Echter Knopfdruck an die Eingabe.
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
        void Mouse(){QaInput=true;_Input(new InputEventMouseMotion{Relative=new(6,0),Position=EgoCentre+new Vector2(40,0)});QaInput=false;}  // ↳ Die Maus ein Stück bewegen.
        Must(!EgoLook&&EgoPadAim&&Ui.CrosshairShown,"Nach Sticks und Knöpfen zeigt das Fadenkreuz auch ohne Mausblick die Bildmitte");  // ↳ Zuletzt war das Gamepad in der Hand.
        Mouse();Must(!EgoPadAim&&!Ui.CrosshairShown,"Mausbewegung nimmt das Fadenkreuz weg");  // ↳ Zurück zum sichtbaren Zeiger wie bisher.
        Stick(JoyAxis.RightX,.6f);Look();Rest();  // ↳ Kurz mit dem rechten Stick blicken.
        Must(EgoPadAim&&Ui.CrosshairShown,"Der Stick zeigt ohne Mausblick das Fadenkreuz");  // ↳ A und X zielen sichtbar auf die Bildmitte.
        Mouse();Must(!EgoPadAim&&!Ui.CrosshairShown,"Mausbewegung nimmt das Fadenkreuz wieder weg");  // ↳ Vor dem Knopfdruck ohne Fadenkreuz.
        var near=new[]{(1,0),(-1,0),(0,1),(0,-1)}.Select(d=>new Cell(V.Player.At.X+d.Item1*2,V.Player.At.Z+d.Item2*2)).First(c=>V.Map.Free(c));  // ↳ Ein freies Feld zwei Schritte entfernt.
        Aim(w.OnGround(WorldView.Grid(near) with{Y=0}));Pad(JoyButton.A,true);Pad(JoyButton.A,false);yield return 0;  // ↳ A ohne Mausblick drücken und loslassen.
        Must(EgoPadAim&&Ui.CrosshairShown&&V.Player.Jobs.Count==1&&V.Player.Jobs[0] is {Tool:"walk"} plain&&plain.Goal==near,"Ohne Mausblick zeigt A das Fadenkreuz und klickt dort");  // ↳ Derselbe Klick an der Bildmitte.
        for(int i=0;i<600&&V.Player.Jobs.Count>0;i++)Frame();  // ↳ Hingehen.
        Desk.EgoMouse=mouseLook;UpdateEgoLook();yield return 0;  // ↳ Mausblick wieder wie vorher.
        KeyPress(Key.Y);yield return 0;UpdateEgoLook();Rest();  // ↳ Zurück zur Hofansicht, Sticks in Ruhe für die folgenden Proben.
        Must(!w.Ego,"Rückkehr in die Hofansicht");  // ↳ Wie bisher.
        GD.Print($"OK EGOPAD · Sticks ohne Wirkung in der Hofansicht, Totzone, linker Stick geht {walked.Length():0} Felder in Blickrichtung und hält beim Loslassen, rechter Stick dreht {turned:0} Grad nach rechts und senkt den Blick um {lowered:0} Grad, Neigen umkehren gilt, Spielstand unverändert, A geht zum Boden am Fadenkreuz, X öffnet dort das Weltmenü, B schließt es, ohne Mausblick zeigen Stick und A das Fadenkreuz, die Maus nimmt es weg");  // ↳ Ergebnis der Probe.
    }  // ↳ Ende von EgoPadChecks
}  // ↳ Ende von Main
