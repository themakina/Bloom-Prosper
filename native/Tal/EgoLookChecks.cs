using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Clientprobe für den Mausblick der Ego-Ansicht (BP-100.04). Sie läuft ohne Bildschirm: Mauswege, Tasten und Klicks
// gehen als Ereignisse durch die reguläre Eingabe, der gefangene Zeiger steht als Zustand EgoLook zur Prüfung bereit.
public partial class Main  // ↳ Ergänzt die Clientproben um den Mausblick
{  // ↳ Beginn von Main
    internal IEnumerable<int> EgoLookChecks()  // ↳ Clientprobe des Mausblicks
    {  // ↳ Beginn von EgoLookChecks
        if(!Testing)throw new InvalidOperationException("Mausblickprobe nur im isolierten Test.");  // ↳ Läuft nur im isolierten Test.
        phase="Egomaus";  // ↳ Name der Probe in Fehlermeldungen.
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Frischer Hof wie in der Probe der Ego-Ansicht.
        var w=World;const float h=1f/60;  // ↳ Hofansicht und Bildzeit
        Open("");Paused=false;  // ↳ Kein Fenster hält den Zeiger fest.
        // Mausweg, Tasten und Klicks wie vom Gerät, nur mit fester Position abseits der Bildmitte.
        var corner=new Vector2(12,12);  // ↳ Ein Klick hier träfe ohne Mausblick die Ecke des Bildes.
        void Look(Vector2 travel){QaInput=true;try{_Input(new InputEventMouseMotion{Relative=travel,ScreenRelative=travel,Position=corner});}finally{QaInput=false;}}  // ↳ Mausweg in Bildpunkten.
        void Hold(Key key,bool down){QaInput=true;try{_Input(new InputEventKey{Keycode=key,Pressed=down,AltPressed=down&&key==Key.Alt});}finally{QaInput=false;}}  // ↳ Taste drücken oder loslassen.
        void Click(MouseButton button,bool twice=false){  // ↳ Drücken und Loslassen an der Ecke.
            QaInput=true;  // ↳ Erlaubt die Eingabe im isolierten Test.
            try{_Input(new InputEventMouseButton{Position=corner,ButtonIndex=button,Pressed=true,DoubleClick=twice});_Input(new InputEventMouseButton{Position=corner,ButtonIndex=button,Pressed=false});}  // ↳ Beide Hälften des Klicks.
            finally{QaInput=false;}  // ↳ Die Erlaubnis gilt nur für diesen Klick.
        }  // ↳ Ende von Click
        // Blick auf einen Punkt richten und prüfen, ob die Auswahl genau dort das Objekt findet.
        bool Aim(Site site){  // ↳ Richtet die Bildmitte auf ein Objekt.
            var point=w.OnGround(WorldView.Locate(site))+Vector3.Up*.7f;  // ↳ Etwas über dem Boden, damit Mauern und Beete getroffen werden.
            for(int i=0;i<2;i++){  // ↳ Zweimal, weil das Auge mit dem Blick ein paar Zentimeter wandert.
                var to=point-w.Eye.GlobalPosition;  // ↳ Richtung vom Auge zum Objekt.
                w.Yaw=Mathf.Atan2(-to.X,-to.Z);w.EgoPitch=Mathf.Atan2(to.Y,new Vector2(to.X,to.Z).Length());  // ↳ Himmelsrichtung und Neigung dorthin.
                w.Camera(V,h,true);  // ↳ Kamera auf dem neuen Blick.
            }  // ↳ Ende von Schleife über zwei Durchgänge
            return ToCell(EgoCentre,out var picked)!=null&&picked?.Id==site.Id;  // ↳ Die gewöhnliche Auswahl findet das Objekt in der Bildmitte.
        }  // ↳ Ende von Aim
        Must(Desk.EgoMouse,"Mausblick ist voreingestellt");  // ↳ Neue Fensterprofile schalten ihn ein.
        w.Focus(WorldView.Locate(V.Player),24);w.Pitch=.85f;w.Yaw=.4f;w.Camera(V,h,true);  // ↳ Bekannte Hofansicht über der Hofperson.
        var saved=ValleyStore.Encode(V);  // ↳ Spielstand vor dem Mausblick.
        UpdateEgoLook();Must(!EgoLook,"Hofansicht ohne Mausblick");  // ↳ Außerhalb der Ego-Ansicht bleibt der Zeiger frei.
        KeyPress(Key.Y);yield return 0;  // ↳ Taste Y schaltet um.
        UpdateEgoLook();w.Camera(V,h,true);  // ↳ Zeiger und Kamera auf dem neuen Stand.
        Must(w.Ego&&EgoLook&&Note.Contains("Alt zeigt den Zeiger"),"Taste Y fängt den Zeiger und nennt die Bedienung");  // ↳ Hinweis in der Meldungszeile.
        // Der Mausweg dreht und neigt den Blick, das Drehgefühl gilt mit.
        float yaw=w.Yaw,pitch=w.EgoPitch;  // ↳ Blick vor dem Mausweg.
        Look(new Vector2(100,0));  // ↳ 100 Bildpunkte nach rechts.
        Must(Mathf.IsEqualApprox(Mathf.Wrap(yaw-w.Yaw,-Mathf.Pi,Mathf.Pi),Mathf.DegToRad(16*InputScale)),"Maus nach rechts dreht nach rechts");  // ↳ 0,16 Grad je Bildpunkt.
        Look(new Vector2(0,50));  // ↳ 50 Bildpunkte nach unten.
        Must(Mathf.IsEqualApprox(pitch-w.EgoPitch,Mathf.DegToRad(8*InputScale))&&!orbit&&!pan&&!padDrag,"Maus nach unten senkt den Blick ohne Ziehen");  // ↳ Senkt den Blick, kein Kameragriff.
        Must(w.Tilt==Mathf.RoundToInt(-Mathf.RadToDeg(w.EgoPitch)),"Neigung am Kompass zeigt den eigenen Blick");  // ↳ Grad nach unten wie in der Hofansicht.
        float distance=w.Distance;  // ↳ Abstand der Hofansicht für die Rückkehr.
        Click(MouseButton.WheelUp);Click(MouseButton.Middle);  // ↳ Rad und mittlere Taste.
        Must(w.Ego&&w.Distance==distance&&!orbit&&EgoLook,"Rad und mittlere Taste ohne Wirkung im Mausblick");  // ↳ Weder Zoom noch Drehgriff.
        // Alt halten gibt den Zeiger frei, der Mausweg bewegt dann nur den Zeiger.
        Hold(Key.Alt,true);  // ↳ Alt gedrückt.
        yaw=w.Yaw;Look(new Vector2(80,0));  // ↳ Mausweg mit freiem Zeiger.
        Must(!EgoLook&&Mathf.IsEqualApprox(yaw,w.Yaw),"Alt zeigt den Zeiger");  // ↳ Der Blick bleibt stehen.
        Hold(Key.Alt,false);Must(EgoLook,"Loslassen von Alt fängt den Zeiger wieder");  // ↳ Zurück im Mausblick.
        // Rechtsklick öffnet die Handgriffe des Objekts in der Bildmitte, gleich wo der Zeiger zuletzt stand.
        Site? aimed=null;  // ↳ Objekt, das die Probe anvisiert.
        var feet=WorldView.Locate(V.Player);  // ↳ Standort der Hofperson.
        foreach(var site in V.S.Sites.OrderBy(s=>WorldView.Locate(s).DistanceTo(feet))){  // ↳ Nächste Objekte zuerst.
            float away=WorldView.Locate(site).DistanceTo(feet);  // ↳ Entfernung zur Hofperson.
            if(away<3||away>16||!Aim(site))continue;  // ↳ Nicht zu nah, nicht zu weit und frei sichtbar.
            Click(MouseButton.Right);UpdateEgoLook();  // ↳ Rechtsklick an der Ecke.
            if(Panel=="context"&&Selected==site.Id&&Popup==EgoCentre){aimed=site;break;}  // ↳ Weltmenü dieses Objekts an der Bildmitte.
            Open("");UpdateEgoLook();  // ↳ Personen, Möbel oder Markthalle haben eigene Wege: nächstes Objekt versuchen.
        }  // ↳ Ende von Schleife über die Objekte
        Must(aimed!=null,"Rechtsklick öffnet die Handgriffe am Fadenkreuz");  // ↳ Mindestens ein Objekt in Sichtweite.
        Must(!EgoLook,"Weltmenü gibt den Zeiger frei");  // ↳ Die Einträge lassen sich mit der Maus wählen.
        Open("");UpdateEgoLook();Must(EgoLook,"Nach dem Weltmenü wieder Mausblick");  // ↳ Menü geschlossen, Zeiger gefangen.
        // Linksklick prüft das Objekt am Fadenkreuz, ein Doppelklick verlässt die Ego-Ansicht nicht.
        Must(Aim(aimed!),"Objekt erneut anvisiert");  // ↳ Gleicher Blick wie vor dem Rechtsklick.
        Click(MouseButton.Left);  // ↳ Linksklick an der Ecke.
        Must(Panel=="info"&&Selected==aimed!.Id&&w.Ego,"Linksklick prüft das Objekt am Fadenkreuz");  // ↳ Objektkarte ohne Kamerasprung.
        UpdateEgoLook();Must(!EgoLook,"Objektkarte gibt den Zeiger frei");  // ↳ Die Karte lässt sich bedienen.
        Open("");UpdateEgoLook();Click(MouseButton.Left,true);  // ↳ Doppelklick im Mausblick.
        Must(w.Ego&&Panel=="info"&&Selected==aimed!.Id,"Doppelklick bleibt in der Ego-Ansicht");  // ↳ Wie ein einfacher Klick, ohne Sprung zum Objekt.
        Open("");UpdateEgoLook();  // ↳ Karte schließen.
        // Kameramenü der Ego-Ansicht: Blickneigung, Mausblick abschalten, Einstellung bleibt im Fensterprofil.
        StartMenu("camera");yield return 0;yield return 0;  // ↳ Öffnet das Kameramenü.
        UpdateEgoLook();Must(!EgoLook,"Kameramenü gibt den Zeiger frei");  // ↳ Schaltflächen sind bedienbar.
        Must(Ui.ShowsField("ego-mouse")&&Ui.ShowsField("ego-tilt")&&!Ui.ShowsField("view-range")&&Ui.Shows("Ego-Ansicht"),"Kameramenü der Ego-Ansicht");  // ↳ Blickneigung und Schalter statt Abstand.
        Ui.Widget<HSlider>("ego-tilt").Value=20;yield return 0;  // ↳ Blick 20 Grad nach oben.
        Must(MathF.Abs(Mathf.RadToDeg(w.EgoPitch)-20)<.6f,"Blickneigung im Kameramenü");  // ↳ Das Feld setzt den eigenen Blick.
        Ui.Widget<CheckButton>("ego-mouse").ButtonPressed=false;yield return 0;  // ↳ Mausblick abschalten.
        Must(!Desk.EgoMouse,"Mausblick abschalten");  // ↳ Schalter wirkt sofort.
        Open("");yield return 0;UpdateEgoLook();  // ↳ Menü schließen, das Fensterprofil wird gespeichert.
        yaw=w.Yaw;Look(new Vector2(60,0));  // ↳ Mausweg ohne Mausblick.
        Must(!EgoLook&&Mathf.IsEqualApprox(yaw,w.Yaw),"Ohne Mausblick bleibt der Zeiger frei");  // ↳ Die Maus bewegt nur den Zeiger.
        GetDesk(DeskSlot);Must(!Desk.EgoMouse,"Schalter bleibt im Fensterprofil");  // ↳ Neu geladenes Profil.
        Desk.EgoMouse=true;PersistDesk();UpdateEgoLook();Must(EgoLook,"Mausblick wieder an");  // ↳ Zurück zur Voreinstellung.
        Must(ValleyStore.Encode(V).SequenceEqual(saved),"Mausblick, Weltmenü und Objektkarte ändern keinen Spielstand");  // ↳ Nur Ansicht und Bedienung.
        // F1 ohne Fenster erklärt die Ego-Ansicht selbst, vorher kamen die ersten Schritte der Hofansicht (BP-136.01).
        KeyPress(Key.F1);yield return 0;UpdateEgoLook();  // ↳ F1 im Mausblick.
        Must(w.Ego&&Ui.Explaining&&Ui.GuideTopic=="ego"&&!EgoLook,"F1 erklärt die Ego-Ansicht · "+Ui.GuideTopic);  // ↳ Eigenes Thema, die Hilfe gibt den Zeiger frei.
        KeyPress(Key.Escape);yield return 0;UpdateEgoLook();  // ↳ Hilfe schließen.
        Must(w.Ego&&!Ui.Explaining&&EgoLook,"Nach der Hilfe wieder Mausblick");  // ↳ Die Ansicht bleibt, der Zeiger wird wieder gefangen.
        // Einsteiger sehen im Band über dem Hof weiter Rat und Warnungen. Die Anleitung der Ego-Ansicht steht nur hinter F1.
        var guide=V.HelpState;  // ↳ Hilfeeinstellung vor der Bandprobe merken.
        UpdateGuidance(()=>V.ConfigureGuide(guide with{Level=HelpLevel.Einsteiger,Prompt=true,Advice=true,Read=[..guide.Read,"basics"]}));  // ↳ Stufe Einsteiger mit Aufforderung und Rat. Gelesene erste Schritte lassen statt der Begrüßung das Band zu.
        NoteTime=0;yield return 0;yield return 0;  // ↳ Ohne Meldung zeichnet der Hof das Band neu.
        bool band=Ui.HasAction("Lernschritt");  // ↳ Zeigt das Band gerade einen Hinweis?
        if(band){Must(Ui.Named("Lernschritt"),"Hinweis im Band bedienbar");yield return 0;}  // ↳ Der Hinweis öffnet sein Thema.
        Must(!band||Ui.Explaining&&Ui.GuideTopic!="ego","Band in der Ego-Ansicht zeigt Rat statt Anleitung · "+Ui.GuideTopic);  // ↳ Sonst stünde dort den ganzen Gang „W geht in Blickrichtung“.
        if(Ui.Explaining){KeyPress(Key.Escape);yield return 0;}  // ↳ Hilfe wieder schließen.
        UpdateGuidance(()=>V.ConfigureGuide(guide));yield return 0;UpdateEgoLook();  // ↳ Alte Hilfeeinstellung zurück.
        Must(w.Ego&&EgoLook&&V.HelpState.Level==guide.Level,"Nach der Bandprobe wieder Mausblick und alte Stufe");  // ↳ Der Linksklick danach braucht den gefangenen Zeiger.
        // Linksklick auf freien Boden: Die Hofperson geht zum Punkt am Fadenkreuz.
        var at=V.Player.At;  // ↳ Ausgangsfeld der Hofperson.
        var free=new[]{(1,0),(-1,0),(0,1),(0,-1)}.First(d=>Enumerable.Range(1,4).All(i=>V.Map.Free(new(at.X+d.Item1*i,at.Z+d.Item2*i))));  // ↳ Vier freie Felder in gerader Linie.
        w.Yaw=Mathf.Atan2(-free.Item1,-free.Item2);w.EgoPitch=-.55f;w.Camera(V,h,true);  // ↳ Blick schräg auf den Boden etwa zwei Meter voraus.
        var ground=ToCell(EgoCentre,out var none);  // ↳ Feld unter dem Fadenkreuz.
        Must(ground is Cell&&none==null&&ground!=at,"Freier Boden am Fadenkreuz");  // ↳ Kein Objekt, nicht das eigene Feld.
        Click(MouseButton.Left);  // ↳ Linksklick an der Ecke.
        Must(V.Player.Jobs.Count==1&&V.Player.Jobs[0] is {Tool:"walk"} walk&&walk.Goal==ground&&w.Ego,"Linksklick auf den Boden geht zum Fadenkreuz");  // ↳ Gewöhnlicher Gehbefehl.
        KeyPress(Key.Y);yield return 0;UpdateEgoLook();  // ↳ Zurück zur Hofansicht.
        Must(!w.Ego&&!EgoLook,"Rückkehr gibt den Zeiger frei");  // ↳ Außerhalb der Ego-Ansicht bleibt der Zeiger frei.
        GD.Print("OK EGOMAUS · Taste Y fängt den Zeiger, Maus dreht und neigt, Alt gibt den Zeiger frei, Rechtsklick öffnet die Handgriffe am Fadenkreuz, Linksklick prüft dort oder geht zum Boden, Doppelklick bleibt, Fenster geben den Zeiger frei, Kameramenü mit Blickneigung und Schalter im Fensterprofil, Spielstand unverändert, F1 erklärt die Ego-Ansicht, das Hinweisband zeigt Einsteigern weiter den Rat");  // ↳ Ergebniszeile
    }  // ↳ Ende von EgoLookChecks
}  // ↳ Ende von Main
