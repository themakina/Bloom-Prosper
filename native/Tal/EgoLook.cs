using Godot;  // ↳ Importiert Godot

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Mausblick in der Ego-Ansicht (BP-100.04). Solange nichts anderes die Maus braucht, ist der Zeiger gefangen:
// Die Maus lenkt den Blick, ein Fadenkreuz markiert die Bildmitte, und beide Maustasten wirken dort wie ein
// Klick mit sichtbarem Zeiger. Fenster, Menüs, Eingabefelder und die gehaltene Alt-Taste geben den Zeiger frei,
// danach fängt ihn die Ego-Ansicht von selbst wieder. Ausschalten lässt er sich im Kameramenü der Ego-Ansicht.
public partial class Main  // ↳ Ergänzt die Steuerung um den Mausblick
{  // ↳ Beginn von Main
    internal bool EgoLook {get;private set;}  // ↳ Der Zeiger ist gefangen und die Maus lenkt den Blick.
    bool egoAlt;  // ↳ Alt wird gehalten und zeigt den Zeiger, solange die Taste unten ist.
    const float EgoMouse=.16f;  // ↳ Grad Drehung je Bildpunkt Mausweg, das Drehgefühl im Kameramenü kommt hinzu.
    internal Vector2 EgoCentre=>GetViewport().GetVisibleRect().Size*.5f;  // ↳ Bildmitte, auf die das Fadenkreuz zeigt.

    // Taste und Kameramenü schalten über diesen Weg um. Beim Betreten nennt die Meldungszeile die Bedienung.
    internal void ToggleEgo(){  // ↳ Wechselt zwischen Hofansicht und Ego-Ansicht.
        World.ToggleEgo();  // ↳ Die Kamera wechselt wie bisher.
        if(!World.Ego)return;  // ↳ Die Rückkehr zur Hofansicht braucht keinen Hinweis.
        string back=Hud.KeyName(Shortcut("ego"));  // ↳ Taste für den Rückweg mit demselben Zeichen wie in der Tastenübersicht (BP-105.07).
        Tell(Desk.EgoMouse?$"Ego-Ansicht · Die Maus lenkt den Blick, Alt zeigt den Zeiger, {back} führt zurück.":Explanation.Keyed("Ego-Ansicht · {up}, {left}, {down} und {right} gehen, ")+back+" führt zurück.");  // ↳ Ein Satz statt eines Fensters, auch ohne Mausblick mit den belegten Tasten.
    }  // ↳ Ende von ToggleEgo

    // Braucht gerade etwas anderes die Maus, bleibt der Zeiger frei. Jede offene Ansicht über dem Hof zählt dazu.
    bool EgoLookWanted=>World!=null&&World.Ego&&Desk.EgoMouse&&!egoAlt&&V!=null&&loaded&&!leaving&&!V.Resting&&  // ↳ Nur in der Ego-Ansicht eines geladenen Hofs.
        Panel==""&&!Photo&&!Listening&&!Field.Visible&&!RemovePrompt&&!ReloadPrompt&&!GardenPreview&&BackupPreview==null&&  // ↳ Kein Fenster, keine Fotoansicht und keine Abfrage.
        siteDrag==null&&Ui!=null&&!Ui.Editing&&!Ui.Explaining&&!Ui.WindowDragging;  // ↳ Kein Eingabefeld, keine Erklärung und kein gezogenes Fenster.

    // Pro Bild: Zeiger fangen oder freigeben. Begonnene Kameragriffe enden bei jedem Wechsel.
    void UpdateEgoLook(){  // ↳ Gleicht den Zeiger mit der aktuellen Lage ab.
        if(egoAlt&&!Testing&&!Input.IsKeyPressed(Key.Alt))egoAlt=false;  // ↳ Ein beim Fensterwechsel verlorenes Loslassen von Alt heilt sich selbst.
        bool wanted=EgoLookWanted;  // ↳ Soll die Maus gerade den Blick lenken?
        if(wanted==EgoLook)return;  // ↳ Unverändert: nichts zu tun.
        EgoLook=wanted;padDrag=pan=orbit=false;  // ↳ Kein Drehen oder Verschieben läuft über den Wechsel hinaus weiter.
        if(Testing)return;  // ↳ Die isolierten Proben laufen ohne Bildschirm und ohne echten Zeiger.
        Input.MouseMode=wanted?Input.MouseModeEnum.Captured:Input.MouseModeEnum.Visible;  // ↳ Fängt den Zeiger oder zeigt ihn wieder.
        if(!wanted)GetViewport().WarpMouse(EgoCentre);  // ↳ Der freie Zeiger erscheint dort, wo das Fadenkreuz war, in Bildpunkten dieser Ansicht.
    }  // ↳ Ende von UpdateEgoLook

    // Eingaben im Mausblick. Liefert true, wenn das Ereignis damit verbraucht ist.
    bool EgoLookInput(InputEvent e){  // ↳ Wird vor jeder anderen Eingabe gefragt.
        if(e is InputEventKey{Keycode:Key.Alt} alt){egoAlt=alt.Pressed;UpdateEgoLook();return false;}  // ↳ Alt halten zeigt den Zeiger, Loslassen fängt ihn wieder.
        if(!EgoLook)return false;  // ↳ Mit freiem Zeiger gilt die gewohnte Bedienung.
        if(e is InputEventMouseMotion move){  // ↳ Mausweg lenkt den Blick.
            var travel=move.ScreenRelative==Vector2.Zero?move.Relative:move.ScreenRelative;  // ↳ Unskalierter Mausweg, gleich bei jeder Fenstergröße.
            RotateInput(travel.X*EgoMouse,travel.Y*EgoMouse);  // ↳ Drehgefühl und Umkehren wie beim Ziehen mit der Maus.
            GetViewport().SetInputAsHandled();return true;  // ↳ Kein Ziehen, Verschieben und keine Vorschau am alten Zeigerort.
        }  // ↳ Ende von Bedingung Mausweg
        if(e is not InputEventMouseButton m)return false;  // ↳ Tasten der Tastatur laufen wie gewohnt weiter.
        if(m.ButtonIndex is MouseButton.WheelUp or MouseButton.WheelDown&&m.Pressed)World.ZoomRefused();  // ↳ Das Rad zoomt hier nicht, die Meldungszeile nennt einmal den Weg zur Hofansicht (BP-100.03).
        if(m.ButtonIndex is not (MouseButton.Left or MouseButton.Right)){GetViewport().SetInputAsHandled();return true;}  // ↳ Rad und mittlere Taste haben im Mausblick sonst keine Aufgabe.
        m.Position=m.GlobalPosition=EgoCentre;m.DoubleClick=false;  // ↳ Klick genau am Fadenkreuz, ein Doppelklick springt nicht aus der Ego-Ansicht.
        return false;  // ↳ Die gewohnte Behandlung wählt, prüft oder öffnet das Weltmenü an dieser Stelle.
    }  // ↳ Ende von EgoLookInput
}  // ↳ Ende von Main

public partial class Hud  // ↳ Ergänzt die Oberfläche um Fadenkreuz und Kameramenü der Ego-Ansicht
{  // ↳ Beginn von Hud
    // Fadenkreuz in der Bildmitte: ein heller Ring mit dunkler Kante und einem Punkt, auf hellem und dunklem Grund lesbar.
    void EgoCrosshair(){  // ↳ Zeichnet das Fadenkreuz.
        if(!CrosshairShown)return;  // ↳ Nur im Mausblick oder beim Zielen mit dem Gamepad und bei sichtbarer Oberfläche.
        DrawSetTransform(Vector2.Zero,0,Vector2.One);  // ↳ Bildschirmpunkte ohne Versatz eines Fensters.
        var centre=ScreenSize*.5f;float scale=Math.Clamp(ScreenSize.Y/900,.8f,2.4f);  // ↳ Mitte und Größe nach Bildhöhe.
        DrawArc(centre,7.5f*scale,0,Mathf.Tau,32,new Color(0,0,0,.55f),3.4f*scale,true);  // ↳ Dunkle Kante unter dem Ring.
        DrawArc(centre,7.5f*scale,0,Mathf.Tau,32,new Color(Milk,.92f),1.6f*scale,true);  // ↳ Heller Ring.
        DrawCircle(centre,1.9f*scale,new Color(0,0,0,.55f));DrawCircle(centre,1.2f*scale,Milk);  // ↳ Punkt genau in der Mitte.
    }  // ↳ Ende von EgoCrosshair

    // Ring am Ziel nach „Zeigen“, „Zentrieren“ oder H in der Ego-Ansicht (BP-100.09). Er liegt über dem Bild und bleibt darum auch
    // hinter Wänden und Hecken sichtbar. Ein Strich darüber weist von oben auf das Ziel, wie die Marke beim Folgen.
    void EgoTargetMark(){  // ↳ Zeichnet den Ring am gezeigten Ziel.
        EgoMarkAt=null;  // ↳ Ohne Ring in diesem Bild bleibt für die Probe kein alter Punkt stehen.
        if(View.EgoMark is not Vector3 point||!Visible||View.Eye.IsPositionBehind(point))return;  // ↳ Nur in der Ego-Ansicht, kurz nach dem Zeigen und vor dem Auge.
        var p=View.Eye.UnprojectPosition(point);  // ↳ Bildpunkt des Ziels.
        if(p.X<0||p.Y<0||p.X>ScreenSize.X||p.Y>ScreenSize.Y)return;  // ↳ Ein Ziel neben dem Bild bekommt keinen Ring am Rand.
        DrawSetTransform(Vector2.Zero,0,Vector2.One);  // ↳ Bildschirmpunkte ohne Versatz eines Fensters.
        float scale=Math.Clamp(ScreenSize.Y/900,.8f,2.4f),fade=View.EgoMarkFade,r=20*scale;  // ↳ Größe nach Bildhöhe wie das Fadenkreuz, Deckkraft nach der Restzeit.
        DrawArc(p,r,0,Mathf.Tau,48,new Color(0,0,0,.5f*fade),5f*scale,true);  // ↳ Dunkle Kante unter dem Ring, lesbar auf hellem Grund.
        DrawArc(p,r,0,Mathf.Tau,48,new Color(Ochre,fade),2.8f*scale,true);  // ↳ Ockerfarbener Ring wie die Marke beim Folgen.
        var top=p+new Vector2(0,-r-3*scale);  // ↳ Oberkante des Rings.
        DrawLine(top+new Vector2(0,-16*scale),top,new Color(0,0,0,.5f*fade),5f*scale,true);  // ↳ Dunkle Kante unter dem Strich.
        DrawLine(top+new Vector2(0,-16*scale),top,new Color(Ochre,fade),2.8f*scale,true);  // ↳ Der Strich weist von oben auf das Ziel.
        EgoMarkAt=p;  // ↳ Für die Probe: Der Ring steht in diesem Bild an dieser Stelle.
    }  // ↳ Ende von EgoTargetMark
    internal Vector2? EgoMarkAt {get;private set;}  // ↳ Bildpunkt des Rings im zuletzt gezeichneten Bild, sonst leer.

    // Fadenkreuz im Bild: im Mausblick und, wenn zuletzt das Gamepad benutzt wurde, in beiden Ansichten (BP-100.08).
    internal bool CrosshairShown=>(App.EgoLook||App.PadAim)&&Visible;  // ↳ Dieselbe Bedingung für Zeichnen und Probe, beim Gamepad auch in der Hofansicht.

    // Für Proben: Steht ein Feld dieser Kennung im aktuellen Bild?
    internal bool ShowsField(string id)=>live.Contains(id);  // ↳ Gleiche Liste, die Eingaben nur an sichtbare Felder weitergibt.

    // Kameramenü in der Ego-Ansicht: nur, was für den eigenen Blick gilt (BP-100.04).
    void EgoCameraPanel(){  // ↳ Zeichnet das Kameramenü für die Ego-Ansicht.
        Button(Left,226,104,42,"Bodennah",()=>View.Viewpoint(18,9),size:16);  // ↳ Feste Ansichten führen zurück in die Hofansicht.
        Button(1319,226,107,42,"Schräg",()=>View.Viewpoint(40,28),size:16);  // ↳ Wie im Kameramenü der Hofansicht.
        Button(1436,226,117,42,"Draufsicht",()=>View.Viewpoint(86,49),size:16);  // ↳ Wie im Kameramenü der Hofansicht.
        RangeField("ego-tilt","Blickneigung",Left,286,Span,Mathf.RoundToInt(Mathf.RadToDeg(View.EgoPitch)),-70,70,n=>View.EgoPitch=Mathf.DegToRad(n),"°");  // ↳ Positiv nach oben, wie der eigene Kopf.
        RangeField("view-bearing","Richtung",Left,338,Span,WorldView.Bearing(View.Yaw),0,359,n=>View.Yaw=-Mathf.DegToRad(n),"°");  // ↳ Dieselbe Himmelsrichtung wie in der Hofansicht.
        Toggle("ego-mouse",Left,392,Span,"Mausblick mit Fadenkreuz",StylePrefs.EgoMouse,x=>StylePrefs.EgoMouse=x,"Die Maus lenkt den Blick, Klicks wirken am Fadenkreuz. Alt halten zeigt den Zeiger.");  // ↳ Gilt für dieses Fensterprofil.
        RangeField("view-speed","Drehgefühl",Left,442,Span,App.CameraSpeed,30,180,n=>App.CameraSpeed=n,"%",5);  // ↳ Gilt auch für den Mausblick.
        T($"Blick   {View.Heading:000}°    ·    Neigung   {View.Tilt}°",Left,506,Span,17,Green);  // ↳ Neigung nach unten in Grad, wie am Kompass.
        T($"{Bound("up")}, {Bound("left")}, {Bound("down")} und {Bound("right")} gehen, Rechtsklick für Handgriffe.",Left,533,Span,16,Ink);  // ↳ Kurz die Bedienung mit den belegten Tasten, bisher fest W, A, S und D (BP-105.07).
        T("Alt halten zeigt den Mauszeiger.",Left,555,Span,16,Ink);  // ↳ Weg zu Leisten und Schaltflächen.
        ChoiceButton(Left,575,150,38,"Ego-Ansicht",App.ToggleEgo,true,size:16,control:"Ego-Ansicht",advice:"Zurück zur Hofansicht über der Hofperson. Taste "+Bound("ego")+".");  // ↳ Gewählt, ein Klick führt zurück. Der Rat nennt die belegte Taste (BP-105.07).
        Button(Left+158,575,Span-158,38,"Steuerung & Touchpad",()=>settingsCamera=true,size:16);  // ↳ Umkehren, Tempo und Tastenbelegung.
        Button(Left,624,161,42,"Nach Norden",()=>View.Yaw=0,size:16);  // ↳ Blick nach Norden.
        Button(1380,624,173,42,"Zum Hof",App.GoHome,true);  // ↳ Sprung zum Hof beendet die Ego-Ansicht.
    }  // ↳ Ende von EgoCameraPanel
}  // ↳ Ende von Hud
