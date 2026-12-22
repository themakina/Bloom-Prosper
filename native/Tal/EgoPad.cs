using Godot;  // ↳ Importiert Godot

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Gamepad in der Ego-Ansicht (BP-100.08): Der linke Stick geht wie W, A, S und D, der rechte lenkt den Blick wie die Maus.
// A und X wirken ohne offenes Fenster am Fadenkreuz, das ohne Mausblick erscheint, sobald das Gamepad benutzt wird.
// Außerhalb der Ego-Ansicht bleibt alles wie bisher.
public partial class Main  // ↳ Ergänzt die Eingabe um die Sticks eines Gamepads
{  // ↳ Beginn von Main
    const float PadDead=.22f;  // ↳ Totzone der Sticks: Kleine Ruhewerte abgenutzter Sticks bewegen nichts.
    const float PadTurn=150f,PadTilt=95f;  // ↳ Grad je Sekunde bei voll ausgelenktem Stick, bevor das Drehgefühl dazukommt.
    bool padAim;  // ↳ Das Gamepad wurde in der Ego-Ansicht zuletzt benutzt, die Maus seitdem nicht.
    InputEventMouseButton? padClick;  // ↳ Der gerade weitergegebene Klick eines Knopfs, er schaltet das Zielen mit dem Gamepad nicht ab.

    // Ohne Mausblick zielt das Gamepad auf die Bildmitte: Sticks, A und X schalten Fadenkreuz und Zeigerauswahl dorthin,
    // Mausbewegung, Mausklick und die Hofansicht schalten sie zurück zum Zeiger. Mit offenem Fenster gilt immer der Zeiger.
    internal bool EgoPadAim=>padAim&&World is {Ego:true}&&!EgoLook&&Panel==""&&Ui!=null&&!Ui.HasCursor;  // ↳ Fadenkreuz ohne Mausblick (BP-100.08).

    // Stärkste Auslenkung eines Sticks über alle verbundenen Gamepads. Ohne gemeldetes Gamepad gilt Gerät 0.
    static Vector2 PadStick(JoyAxis x,JoyAxis y){  // ↳ Liefert die Auslenkung nach der Totzone, höchstens 1.
        var best=Vector2.Zero;  // ↳ Stärkste Auslenkung bisher.
        var pads=Input.GetConnectedJoypads();  // ↳ Alle verbundenen Gamepads.
        int count=Math.Max(1,pads.Count);  // ↳ Mindestens Gerät 0 abfragen.
        for(int i=0;i<count;i++){  // ↳ Jedes Gamepad einmal.
            int device=pads.Count==0?0:pads[i];  // ↳ Geräte-Nummer.
            var v=new Vector2(Input.GetJoyAxis(device,x),Input.GetJoyAxis(device,y));  // ↳ Auslenkung dieses Sticks.
            if(v.LengthSquared()>best.LengthSquared())best=v;  // ↳ Das stärker ausgelenkte Gamepad gilt.
        }  // ↳ Ende der Schleife über die Gamepads
        float length=best.Length();  // ↳ Stärke der Auslenkung.
        if(length<PadDead)return Vector2.Zero;  // ↳ Innerhalb der Totzone bewegt sich nichts.
        return best/length*Math.Min(1,(length-PadDead)/(1-PadDead));  // ↳ Ab der Totzone weich von null bis voll.
    }  // ↳ Ende von PadStick

    // Linker Stick: Gangrichtung wie die Tasten, nur in der Ego-Ansicht.
    internal Vector2 EgoPadWalk()=>World!=null&&World.Ego?PadStick(JoyAxis.LeftX,JoyAxis.LeftY):Vector2.Zero;  // ↳ Vorn ist oben am Stick wie W.

    // Rechter Stick: Drehen und Neigen wie mit der Maus. Drehgefühl und Umkehren der Achsen gelten mit.
    internal void EgoPadLook(float dt){  // ↳ Wird je Bild mit der Bildzeit aufgerufen.
        if(World==null||!World.Ego){padAim=false;return;}  // ↳ Nur in der Ego-Ansicht, in der Hofansicht endet das Zielen mit dem Gamepad.
        var look=PadStick(JoyAxis.RightX,JoyAxis.RightY);  // ↳ Auslenkung des rechten Sticks.
        if(look!=Vector2.Zero||PadStick(JoyAxis.LeftX,JoyAxis.LeftY)!=Vector2.Zero)padAim=true;  // ↳ Wer mit dem Gamepad geht oder blickt, zielt mit der Bildmitte.
        if(look!=Vector2.Zero)RotateInput(look.X*dt*PadTurn,look.Y*dt*PadTilt);  // ↳ Rechts dreht nach rechts, unten senkt den Blick.
    }  // ↳ Ende von EgoPadLook

    // Knöpfe in der Ego-Ansicht ohne offenes Fenster: A wirkt wie ein Linksklick, X wie ein Rechtsklick am Fadenkreuz.
    // Das Loslassen folgt immer dem Drücken, auch wenn sich inzwischen ein Fenster oder das Weltmenü geöffnet hat.
    readonly HashSet<JoyButton> padHeld=[];  // ↳ Knöpfe, deren Drücken als Mausklick weitergegeben wurde.
    bool EgoPadButton(InputEvent e){  // ↳ Wird vor der Menüsteuerung der Knöpfe gefragt.
        if(e is InputEventMouseMotion{Relative:var moved}&&moved!=Vector2.Zero||e is InputEventMouseButton mouse&&mouse!=padClick)padAim=false;  // ↳ Wer die Maus bewegt oder klickt, zielt wieder mit dem Zeiger.
        if(e is not InputEventJoypadButton pad||pad.ButtonIndex is not (JoyButton.A or JoyButton.X))return false;  // ↳ Nur A und X.
        if(pad.Pressed&&(World is not {Ego:true}||Panel!=""||Ui.HasCursor||Ui.Editing||V.Resting||Photo))return false;  // ↳ Mit Fenster oder Menü bedienen die Knöpfe wie bisher die Menüs.
        if(!pad.Pressed&&!padHeld.Remove(pad.ButtonIndex))return false;  // ↳ Loslassen nur nach einem weitergegebenen Drücken.
        if(pad.Pressed&&!padHeld.Add(pad.ButtonIndex))return true;  // ↳ Ein wiederholtes Drücken ohne Loslassen zählt nicht doppelt.
        var centre=EgoCentre;  // ↳ Bildmitte unter dem Fadenkreuz.
        using var click=new InputEventMouseButton{ButtonIndex=pad.ButtonIndex==JoyButton.A?MouseButton.Left:MouseButton.Right,Pressed=pad.Pressed,Position=centre,GlobalPosition=centre};  // ↳ Mausklick am Fadenkreuz.
        padClick=click;padAim=true;  // ↳ Der Knopf zielt mit der Bildmitte, sein eigener Klick schaltet das nicht ab.
        _Input(click);  // ↳ Derselbe Weg wie ein Klick mit der Maus.
        padClick=null;  // ↳ Weitere Mausklicks gelten wieder als Maus.
        GetViewport().SetInputAsHandled();return true;  // ↳ Die Menüsteuerung sieht diesen Knopf nicht.
    }  // ↳ Ende von EgoPadButton
}  // ↳ Ende von Main
