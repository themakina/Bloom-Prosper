using Godot;  // ↳ Importiert Godot

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Gamepad in Hofansicht und Ego-Ansicht (BP-100.08). In der Hofansicht schiebt der linke Stick die Kamera wie W, A, S
// und D, der rechte dreht und neigt wie das Ziehen mit der Maus, die Trigger zoomen. In der Ego-Ansicht geht der linke
// Stick, der rechte lenkt den Blick. A und X wirken ohne offenes Fenster am Fadenkreuz in der Bildmitte, das erscheint,
// sobald das Gamepad benutzt wird. Neben dem Seitenfenster eines Werkzeugs klickt A dort ebenfalls, gehalten zieht es wie
// die Maustaste, während die Sticks die Kamera weiterbewegen. LB dreht wie R, RB bestätigt wie Enter (Navigation.PadKey).
// In Werkzeugen mit Strichen nimmt X wie Strg + Z zurück, der gedrückte rechte Stick stellt wie Strg + Y wieder her.
// Bei rundem Pinsel ändert das Steuerkreuz hoch und runter die Breite der nächsten Spitze wie Strg und Mausrad.
// Y wechselt die Ansicht, Zurück führt zum Hof, beides über dieselben Befehle wie die Tasten.
public partial class Main  // ↳ Ergänzt die Eingabe um die Sticks eines Gamepads
{  // ↳ Beginn von Main
    const float PadDead=.22f;  // ↳ Totzone der Sticks: Kleine Ruhewerte abgenutzter Sticks bewegen nichts.
    const float TriggerDead=.1f;  // ↳ Totzone der Trigger: Ein leicht aufliegender Finger zoomt nicht.
    const float PadTurn=150f,PadTilt=95f;  // ↳ Grad je Sekunde in der Ego-Ansicht bei voll ausgelenktem Stick, vor Stick-Tempo und Drehgefühl.
    const float HofTurn=92f,HofTilt=57f;  // ↳ Grad je Sekunde in der Hofansicht, so schnell wie Q und E sowie die Pfeiltasten.
    bool padAim;  // ↳ Das Gamepad wurde zuletzt benutzt, die Maus seitdem nicht.
    InputEventMouseButton? padClick;  // ↳ Der gerade weitergegebene Klick eines Knopfs, er schaltet das Zielen mit dem Gamepad nicht ab.

    // Ohne Mausblick zielt das Gamepad auf die Bildmitte: Sticks, Trigger, A und X schalten Fadenkreuz und Zeigerauswahl
    // dorthin, in der Hofansicht wie in der Ego-Ansicht. Mausbewegung und Mausklick schalten zurück zum Zeiger.
    // Mit offenem Fenster oder Menü gilt der Zeiger, außer neben dem Seitenfenster eines Werkzeugs bei freier Bildmitte.
    internal bool PadAim=>padAim&&World!=null&&!EgoLook&&Ui!=null&&!Ui.HasCursor&&PadWorld;  // ↳ Fadenkreuz ohne Mausblick (BP-100.08), auch neben Beeten, Saatgut, Gießen und Bauen.

    // Werkzeuge mit eigenem Seitenfenster wie Beete, Saatgut, Gießen, Bauen, Gelände, Zonen und Land nehmen wie mit der
    // Maus Klicks in die Welt an, solange ihr Fenster die Bildmitte frei lässt. Jedes andere Fenster und das Weltmenü
    // bedienen die Knöpfe wie bisher. Open setzt das Werkzeug bei allen übrigen Fenstern auf „look“ zurück.
    internal bool PadWorld=>Panel==""||Tool!="look"&&Hud.IsSide(Panel)&&!Ui.Covered(EgoCentre);  // ↳ Ohne Fenster wie bisher, sonst nur ein Werkzeug, dessen Fenster die Bildmitte nicht verdeckt.

    // Zurücknehmen und Wiederholen mit X und dem gedrückten rechten Stick: neben dem Seitenfenster eines Werkzeugs und im
    // Pinsel ohne Seitenfenster wie dem Mähpinsel. Ohne Werkzeug öffnet X am Fadenkreuz weiter die Handgriffe.
    internal bool PadSteps=>(Panel!=""||Brush)&&PadWorld;  // ↳ Dieselbe Bedingung für X und den rechten Stick in PadKey (BP-100.08).

    // Breite mit dem Steuerkreuz: Im Werkzeug mit rundem Pinsel, beim frei gemalten Beet nur, wenn das Fenster eine Breite
    // zeigt. Die Kontur hat keine. Sonst wählt das Steuerkreuz wie bisher die Leiste.
    internal bool PadBrushWidth=>RoundBrush&&PadWorld&&(!InkBed||InkMode=="Malen"||Eraser);  // ↳ Mähpinsel und Beete mit Pinsel in 1 m, 10 cm und frei (BP-100.08).

    // Stelle, auf die Umrandung, Vorschau und Fensterprüfung zielen: im Mausblick und beim Zielen mit dem Gamepad die
    // Bildmitte, sonst der Mauszeiger.
    internal Vector2 AimPoint=>EgoLook||PadAim?EgoCentre:GetViewport().GetMousePosition();  // ↳ Ein Zielpunkt für Hover, ShowPlan und die Prüfung auf ein Fenster darüber.

    // Ein mit A begonnener Weltgriff. Solange A gehalten wird, nehmen Kamera und Ego-Ansicht die Sticks weiter an und der
    // Griff folgt dem Fadenkreuz, so zieht das Gamepad Beete, Flächen und Wege wie die gehaltene Maustaste.
    internal bool PadStroke=>pressWorld&&padHeld.Contains(JoyButton.A);  // ↳ Der laufende Griff begann mit A, das noch nicht losgelassen ist.

    // Je Bild während eines Gamepadgriffs dieselbe Spur wie bei einer Mausbewegung, nur an der Bildmitte. Ein Fenster
    // über der Bildmitte unterbricht den Strich wie bei der Maus.
    internal void PadFollow(){if(PadStroke)TrackPointer(EgoCentre);}  // ↳ Ohne Mausmeldung tastet die Bildmitte die Welt unter der bewegten Kamera ab.

    // Stärkste Auslenkung eines Sticks über alle verbundenen Gamepads. Ohne gemeldetes Gamepad gilt Gerät 0.
    static Vector2 PadStick(JoyAxis x,JoyAxis y){  // ↳ Liefert die Auslenkung nach der Totzone, höchstens 1.
        var best=Vector2.Zero;  // ↳ Stärkste Auslenkung bisher.
        foreach(int device in PadDevices()){  // ↳ Jedes Gamepad einmal.
            var v=new Vector2(Input.GetJoyAxis(device,x),Input.GetJoyAxis(device,y));  // ↳ Auslenkung dieses Sticks.
            if(v.LengthSquared()>best.LengthSquared())best=v;  // ↳ Das stärker ausgelenkte Gamepad gilt.
        }  // ↳ Ende der Schleife über die Gamepads
        float length=best.Length();  // ↳ Stärke der Auslenkung.
        if(length<PadDead)return Vector2.Zero;  // ↳ Innerhalb der Totzone bewegt sich nichts.
        return best/length*Math.Min(1,(length-PadDead)/(1-PadDead));  // ↳ Ab der Totzone weich von null bis voll.
    }  // ↳ Ende von PadStick

    // Stärkster Druck eines Triggers über alle verbundenen Gamepads, nach der Totzone von 0 bis 1.
    static float PadTrigger(JoyAxis axis){  // ↳ Liefert den Druck eines Triggers.
        float best=0;  // ↳ Stärkster Druck bisher.
        foreach(int device in PadDevices())best=Math.Max(best,Input.GetJoyAxis(device,axis));  // ↳ Das stärker gedrückte Gamepad gilt.
        return best<TriggerDead?0:Math.Min(1,(best-TriggerDead)/(1-TriggerDead));  // ↳ Ab der Totzone weich von null bis voll.
    }  // ↳ Ende von PadTrigger

    // Geräte-Nummern aller verbundenen Gamepads, ohne gemeldetes Gamepad nur Gerät 0.
    static IEnumerable<int> PadDevices(){  // ↳ Liefert die abzufragenden Geräte.
        var pads=Input.GetConnectedJoypads();  // ↳ Alle verbundenen Gamepads.
        if(pads.Count==0){yield return 0;yield break;}  // ↳ Mindestens Gerät 0 abfragen.
        foreach(int device in pads)yield return device;  // ↳ Jedes gemeldete Gamepad.
    }  // ↳ Ende von PadDevices

    // Linker Stick zusammen mit W, A, S und D. In der Ego-Ansicht zählt wie bisher nur die Richtung. In der Hofansicht
    // schiebt der Stick die Kamera stufenlos, voll ausgelenkt so schnell wie eine Taste, beides zusammen nie schneller.
    internal Vector2 PadMove(Vector2 keys){  // ↳ Liefert die Achse für World.Move.
        var stick=PadStick(JoyAxis.LeftX,JoyAxis.LeftY);  // ↳ Vorn ist oben am Stick wie W.
        if(stick!=Vector2.Zero)padAim=true;  // ↳ Wer mit dem Gamepad geht oder schiebt, zielt mit der Bildmitte.
        if(World!=null&&World.Ego)return (keys+stick).Normalized();  // ↳ Die Hofperson geht über denselben Gehbefehl in diese Richtung.
        return (keys.Normalized()+stick).LimitLength(1);  // ↳ Die Hofansicht übernimmt die Stärke der Auslenkung.
    }  // ↳ Ende von PadMove

    // Rechter Stick: in der Ego-Ansicht der eigene Blick, in der Hofansicht Drehen und Neigen der Kamera wie beim Ziehen
    // mit der Maus, nach unten also steiler. Stick-Tempo, Drehgefühl und das Umkehren der Achsen gelten mit.
    internal void PadLook(float dt){  // ↳ Wird je Bild mit der Bildzeit aufgerufen.
        if(World==null)return;  // ↳ Ohne Hof nichts zu drehen.
        var look=PadStick(JoyAxis.RightX,JoyAxis.RightY);  // ↳ Auslenkung des rechten Sticks.
        if(look==Vector2.Zero)return;  // ↳ Stick in Ruhe.
        padAim=true;float rate=dt*Desk.PadRate*.01f;  // ↳ Zielen mit der Bildmitte, Stick-Tempo aus dem Fensterprofil.
        if(World.Ego)RotateInput(look.X*rate*PadTurn,look.Y*rate*PadTilt);  // ↳ Rechts dreht nach rechts, unten senkt den Blick.
        else RotateInput(look.X*rate*HofTurn,look.Y*rate*HofTilt);  // ↳ Dieselbe Richtung wie die Maus, höchstens so schnell wie die Tasten.
    }  // ↳ Ende von PadLook

    // Trigger: rechts heran, links heraus, zur Bildmitte wie Bild auf und Bild ab. In der Ego-Ansicht zoomen sie nicht, wie beim
    // Mausrad nennt die Meldungszeile dann einmal den Weg zur Hofansicht (BP-100.03).
    internal void PadZoom(float dt){  // ↳ Wird je Bild mit der Bildzeit aufgerufen.
        float zoom=PadTrigger(JoyAxis.TriggerRight)-PadTrigger(JoyAxis.TriggerLeft);  // ↳ Beide gedrückt heben sich auf.
        if(zoom==0||World==null||World.ZoomRefused())return;  // ↳ Zoom gibt es nur in der Hofansicht, in der Ego-Ansicht kommt einmal der Hinweis.
        padAim=true;  // ↳ Das Fadenkreuz zeigt, wohin gezoomt wird.
        World.Zoom(EgoCentre,MathF.Exp(-dt*zoom*ZoomScale*1.65f));  // ↳ Derselbe Zoom wie mit Bild auf und Bild ab, Zoomtempo und Zoom umkehren gelten.
    }  // ↳ Ende von PadZoom

    // Knöpfe ohne offenes Fenster: A wirkt wie ein Linksklick, X wie ein Rechtsklick am Fadenkreuz. In der Hofansicht gilt A
    // erst nach Sticks oder Triggern als Klick, vorher wählt es wie bisher die Leiste. X öffnet die Handgriffe immer.
    // Im Seitenfenster eines Werkzeugs klickt A ebenso am Fadenkreuz und zieht gehalten. X nimmt dort über PadKey wie
    // Strg + Z den letzten Strich oder Punkt zurück.
    // Das Loslassen folgt immer dem Drücken, auch wenn sich inzwischen ein Fenster oder das Weltmenü geöffnet hat.
    readonly HashSet<JoyButton> padHeld=[];  // ↳ Knöpfe, deren Drücken als Mausklick weitergegeben wurde.
    bool EgoPadButton(InputEvent e){  // ↳ Wird vor der Menüsteuerung der Knöpfe gefragt.
        if(e is InputEventMouseMotion{Relative:var moved}&&moved!=Vector2.Zero||e is InputEventMouseButton mouse&&mouse!=padClick)padAim=false;  // ↳ Wer die Maus bewegt oder klickt, zielt wieder mit dem Zeiger.
        if(e is not InputEventJoypadButton pad||pad.ButtonIndex is not (JoyButton.A or JoyButton.X))return false;  // ↳ Nur A und X.
        if(pad.Pressed&&(World==null||Ui.HasCursor||Ui.Editing||V.Resting||Photo||(pad.ButtonIndex==JoyButton.X?Panel!=""||Brush:!PadWorld)))return false;  // ↳ Mit Fenster oder Menü bedienen die Knöpfe wie bisher die Menüs, A klickt auch neben dem Seitenfenster eines Werkzeugs. X bleibt im Pinsel ohne Seitenfenster bei PadKey und nimmt dort zurück.
        if(pad.Pressed&&pad.ButtonIndex==JoyButton.A&&!World.Ego&&!padAim)return false;  // ↳ In der Hofansicht ohne Fadenkreuz wählt A die Leiste.
        if(!pad.Pressed&&!padHeld.Remove(pad.ButtonIndex))return false;  // ↳ Loslassen nur nach einem weitergegebenen Drücken.
        if(pad.Pressed&&!padHeld.Add(pad.ButtonIndex))return true;  // ↳ Ein wiederholtes Drücken ohne Loslassen zählt nicht doppelt.
        var centre=EgoCentre;  // ↳ Bildmitte unter dem Fadenkreuz.
        using var click=new InputEventMouseButton{ButtonIndex=pad.ButtonIndex==JoyButton.A?MouseButton.Left:MouseButton.Right,Pressed=pad.Pressed,Position=centre,GlobalPosition=centre};  // ↳ Mausklick am Fadenkreuz.
        padClick=click;padAim=true;  // ↳ Der Knopf zielt mit der Bildmitte, sein eigener Klick schaltet das nicht ab.
        _Input(click);  // ↳ Derselbe Weg wie ein Klick mit der Maus.
        padClick=null;  // ↳ Weitere Mausklicks gelten wieder als Maus.
        GetViewport().SetInputAsHandled();return true;  // ↳ Die Menüsteuerung sieht diesen Knopf nicht.
    }  // ↳ Ende von EgoPadButton
    // Steuerkreuz hoch und runter im Werkzeug mit rundem Pinsel: breitere und schmalere Spitze für den nächsten Strich, über
    // denselben Weg wie Strg und Mausrad. Frei gemalte Beete springen von Vorgabe zu Vorgabe des Fensters.
    bool PadWidthButton(InputEvent e){  // ↳ Wird vor der Menüsteuerung der Knöpfe gefragt.
        if(e is not InputEventJoypadButton{ButtonIndex:JoyButton.DpadUp or JoyButton.DpadDown} pad||Photo||Ui.HasCursor||Ui.Editing||!PadBrushWidth)return false;  // ↳ Mit gewählter Leiste oder ohne Pinsel bleibt das Steuerkreuz bei der Menüsteuerung.
        if(pad.Pressed&&!pressWorld)StepBrush(pad.ButtonIndex==JoyButton.DpadUp?1:-1,true);  // ↳ Hoch breiter, runter schmaler. Ein laufender Strich behält seine Breite.
        GetViewport().SetInputAsHandled();return true;  // ↳ Auch Loslassen und ein Druck während des Strichs wählen nicht die Leiste.
    }  // ↳ Ende von PadWidthButton
}  // ↳ Ende von Main
