using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Clientprobe für das Zeigen aus der Ego-Ansicht (BP-100.09). Sie geht über die gewöhnlichen Wege „Kamera zentrieren“
// im Objektfenster, die Taste für den Hof und den Fachmarkt auf der Minikarte und vergleicht mit der Hofansicht.
public partial class Main  // ↳ Ergänzt die Clientproben um das Zeigen in der Ego-Ansicht
{  // ↳ Beginn von Main
    internal IEnumerable<int> EgoShowChecks()  // ↳ Clientprobe für das Zeigen aus der Ego-Ansicht
    {  // ↳ Beginn von EgoShowChecks
        if(!Testing)throw new InvalidOperationException("Zeigeprobe nur im isolierten Test.");  // ↳ Läuft nur im isolierten Test.
        phase="Egozeigen";  // ↳ Name der Probe in Fehlermeldungen.
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Frischer Hof wie in den übrigen Ego-Proben.
        var w=World;const float h=1f/60;  // ↳ Hofansicht und Bildzeit
        Open("");Paused=false;  // ↳ Kein Fenster blockiert Tasten und Kamera.
        KeyPress(Key.Y);yield return 0;UpdateEgoLook();  // ↳ Taste Y schaltet in die Ego-Ansicht.
        Must(w.Ego,"Taste Y öffnet die Ego-Ansicht");  // ↳ Ausgangslage.
        void Frame(){V.Advance(h);w.Display(V,h,false);w.Camera(V,h);}  // ↳ Ein Bild Spielzeit mit Figur und Kamera.
        Vector3 Feet()=>WorldView.Locate(V.Player);  // ↳ Standort der Hofperson.
        float Heading(Vector3 p)=>Mathf.Atan2(-(p.X-Feet().X),-(p.Z-Feet().Z));  // ↳ Himmelsrichtung zum Ziel wie die Blickrichtung (−sin, −cos).
        float Off(Vector3 p)=>Mathf.RadToDeg(Math.Abs(Mathf.AngleDifference(w.Yaw,Heading(p))));  // ↳ Winkel zwischen Blick und Ziel in Grad.
        void Away(Vector3 p){w.Yaw=Mathf.Wrap(Heading(p)+Mathf.Pi,-Mathf.Pi,Mathf.Pi);w.EgoPitch=0;}  // ↳ Blick vom Ziel weg, wie nach eigenem Drehen.
        // Objekt in Sichtweite: „Kamera zentrieren“ im Objektfenster dreht den Blick zum Objekt.
        var near=V.S.Sites.Where(s=>s.Owner==0&&s.Kind is not ("path" or "fence" or "border")).Select(s=>(site:s,far:WorldView.Locate(s).DistanceTo(Feet())))  // ↳ Eigene Objekte mit Abstand.
            .Where(t=>t.far is >4 and <25).OrderBy(t=>t.far).Select(t=>t.site).FirstOrDefault();  // ↳ Das nächste Objekt zwischen vier und 25 Metern.
        Must(near!=null,"Objekt in Sichtweite für die Probe");  // ↳ Der frische Hof hat Haus, Brunnen und Beete in der Nähe.
        var spot=WorldView.Locate(near!);float before=spot.DistanceTo(Feet());  // ↳ Ort und Abstand des Objekts.
        Away(spot);Inspect(near!.Id,false);yield return 0;yield return 0;  // ↳ Objektfenster öffnen, ohne die Kamera zu bewegen.
        Must(w.Ego&&Off(spot)>170,"Vor dem Zeigen blickt die Hofperson vom Objekt weg");  // ↳ Ausgangslage für den Vergleich.
        Hit("Kamera zentrieren");yield return 0;  // ↳ Der gewöhnliche Weg „Zentrieren“ im Objektfenster.
        Must(w.Ego&&Off(spot)<1&&Selected==near.Id,$"Zentrieren dreht den Blick zum Objekt in der Ego-Ansicht ({Off(spot):F1}°)");  // ↳ Kein Sprung in die Hofansicht.
        Must(w.EgoPitch is <0 and >-1.25f,$"Blick gesenkt zum Objekt ({Mathf.RadToDeg(w.EgoPitch):F0}°)");  // ↳ Das Ziel liegt unter Augenhöhe.
        // Ein Ring über dem Bild markiert das gezeigte Ziel, auch wenn eine Wand oder Hecke davor steht (BP-100.09).
        yield return 0;var centre=GetViewport().GetVisibleRect().Size/2;  // ↳ Ein Bild mit Oberfläche, der Blick zeigt jetzt in die Bildmitte.
        Must(w.EgoMark is Vector3 ring&&new Vector2(ring.X-spot.X,ring.Z-spot.Z).Length()<.01f&&Ui.EgoMarkAt is Vector2 at&&at.DistanceTo(centre)<40,  // ↳ Ring am Objekt.
            $"Ring am gezeigten Objekt in der Bildmitte ({Ui.EgoMarkAt?.DistanceTo(centre):F0} px)");  // ↳ Der Ring steht über dem Ziel.
        Shot("ego-ring");  // ↳ Bildprobe des Rings, nur mit --tal-view.
        float yaw=w.Yaw;Open("");for(int i=0;i<120;i++)Frame();  // ↳ Zwei Sekunden ohne Eingabe.
        Must(w.Ego&&Mathf.IsEqualApprox(w.Yaw,yaw),"Der gezeigte Blick bleibt stehen");  // ↳ Kein Nachdrehen ohne Auftrag.
        Must(w.EgoMark!=null,"Der Ring steht nach zwei Sekunden noch");  // ↳ Er bleibt vier Sekunden.
        for(int i=0;i<150;i++)Frame();yield return 0;  // ↳ Zweieinhalb Sekunden weiter, dann ein Bild mit Oberfläche.
        Must(w.EgoMark==null&&Ui.EgoMarkAt==null,"Nach vier Sekunden verschwindet der Ring");  // ↳ Kein dauerhaftes Zeichen im Bild.
        // Danach führt die Taste vor zum gezeigten Objekt.
        for(int i=0;i<90;i++){w.Move(new Vector2(0,-1),h);Frame();}  // ↳ Anderthalb Sekunden Taste vor.
        for(int i=0;i<30;i++){w.Move(Vector2.Zero,h);Frame();}  // ↳ Loslassen und anhalten.
        float after=spot.DistanceTo(Feet());  // ↳ Abstand nach dem Gehen.
        Must(after<before-1,$"Die Taste vor führt zum gezeigten Objekt ({before:F1} → {after:F1} m)");  // ↳ Zeigen und Gehen passen zusammen.
        // Taste für den Hof: In Sichtweite dreht sich der Blick zum Wohnhaus.
        var home=WorldView.Locate(V.Home);bool sight=home.DistanceTo(Feet())<=WorldView.EgoSight;  // ↳ Das Wohnhaus liegt beim Start in Sichtweite.
        Must(sight,"Wohnhaus in Sichtweite");  // ↳ Sonst prüft die Probe den Sprung.
        Away(home);KeyPress(Shortcut("home"));yield return 0;  // ↳ Taste für den Hof wie im Spiel.
        Must(w.Ego&&Off(home)<1,$"Die Taste für den Hof dreht den Blick zum Wohnhaus ({Off(home):F1}°)");  // ↳ Kein Sprung über den Hof.
        Must(w.EgoMark is Vector3 house&&new Vector2(house.X-home.X,house.Z-home.Z).Length()<.01f,"Ring am Wohnhaus");  // ↳ Jeder Weg über den Blick setzt den Ring.
        // Fachmarkt auf der Minikarte: In Sichtweite dreht sich der Blick, weiter weg zeigt die Hofansicht die Regale.
        Open("");yield return 0;yield return 0;  // ↳ Minikarte ohne Seitenfenster.
        var entrance=WorldView.Grid(V.Hall.Entrance);bool hallNear=new Vector3(entrance.X,0,entrance.Z).DistanceTo(Feet())<=WorldView.EgoSight;  // ↳ Abstand zum Halleneingang.
        Away(entrance);Must(Ui.Click(Ui.MarketBadge.GetCenter()),"Fachmarkt auf der Minikarte");yield return 0;  // ↳ Klick auf den Einkaufswagen der Minikarte.
        if(hallNear)Must(w.Ego&&Off(entrance)<1,"Fachmarkt in Sichtweite: Blick zum Eingang");  // ↳ Nahe Halle.
        else Must(!w.Ego&&Mathf.IsEqualApprox(w.Distance,6.36f)&&new Vector2(w.Target.X-entrance.X,w.Target.Z-entrance.Z).Length()<.01f,"Ferner Fachmarkt: Sprung zu den Regalen wie aus der Hofansicht");  // ↳ Der Weg zeigt die Halle wieder (vorher blieb er in der Ego-Ansicht ohne Wirkung).
        float marketFar=new Vector3(entrance.X,0,entrance.Z).DistanceTo(Feet());  // ↳ Für die Meldung.
        // Ein ferner Ort springt wie bisher in die Hofansicht.
        if(!w.Ego){KeyPress(Key.Y);yield return 0;}  // ↳ Zurück in die Ego-Ansicht.
        Must(w.Ego,"Wieder in der Ego-Ansicht");  // ↳ Ausgangslage.
        w.Show(spot);Must(w.Ego&&w.EgoMark!=null,"Ring am nahen Objekt vor dem Sprung");  // ↳ Ein frischer Ring, der beim Sprung verschwinden muss.
        var distant=Feet()+new Vector3(WorldView.EgoSight+8,0,0);  // ↳ Ein Ort außerhalb der Sichtweite.
        w.Show(distant,20);  // ↳ Derselbe Weg wie „Arbeitsziel“, „Person zeigen“ und die Minikarte.
        Must(!w.Ego&&new Vector2(w.Target.X-distant.X,w.Target.Z-distant.Z).Length()<.01f&&Mathf.IsEqualApprox(w.Distance,20),"Ferner Ort: Sprung in die Hofansicht");  // ↳ Die Hofansicht zeigt das ferne Ziel.
        yield return 0;Must(w.EgoMark==null&&Ui.EgoMarkAt==null,"Kein Ring in der Hofansicht");  // ↳ Der Ring gehört nur zur Ego-Ansicht.
        // Die Hofansicht zentriert wie bisher.
        Inspect(near.Id,false);yield return 0;yield return 0;  // ↳ Dasselbe Objektfenster.
        Hit("Kamera zentrieren");yield return 0;  // ↳ Derselbe Weg aus der Hofansicht.
        Must(!w.Ego&&new Vector2(w.Target.X-spot.X,w.Target.Z-spot.Z).Length()<2.5f&&Selected==near.Id,"Hofansicht springt wie bisher zum Objekt");  // ↳ Rahmen und Abstand wie vor der Ego-Ansicht.
        Open("");yield return 0;  // ↳ Fenster schließen.
        GD.Print($"OK EGOZEIGEN · {near.Kind} {before:F1} → {after:F1} m · Ring am Ziel vier Sekunden, am Wohnhaus und nicht in der Hofansicht · Haus {home.DistanceTo(WorldView.Locate(V.Player)):F1} m · Fachmarkt {marketFar:F0} m {(hallNear?"Blick":"Sprung")}");  // ↳ Erfolgszeile der Probe.
    }  // ↳ Ende von EgoShowChecks
}  // ↳ Ende von Main
