using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Clientprobe für den Fachmarkt aus der Ego-Ansicht (BP-100.07). Sie geht über den gewöhnlichen Marktweg in die Halle
// und prüft, dass Fenster, Hallenseiten und Wareneingang die Kamera in den Augen der Hofperson lassen.
public partial class Main  // ↳ Ergänzt die Clientproben um den Fachmarkt in der Ego-Ansicht
{  // ↳ Beginn von Main
    internal IEnumerable<int> EgoHallChecks()  // ↳ Clientprobe für den Fachmarkt aus der Ego-Ansicht
    {  // ↳ Beginn von EgoHallChecks
        if(!Testing)throw new InvalidOperationException("Hallenprobe nur im isolierten Test.");  // ↳ Läuft nur im isolierten Test.
        phase="Egohalle";  // ↳ Name der Probe in Fehlermeldungen.
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Frischer Hof wie in den übrigen Ego-Proben.
        var w=World;const float h=1f/60;  // ↳ Hofansicht und Bildzeit
        Open("");Paused=false;  // ↳ Kein Fenster blockiert Tasten und Kamera.
        KeyPress(Key.Y);yield return 0;UpdateEgoLook();  // ↳ Taste Y schaltet in die Ego-Ansicht.
        void Frame(){V.Advance(h);w.Display(V,h,false);w.Camera(V,h);}  // ↳ Ein Bild Spielzeit mit Figur und Kamera.
        // Der gewöhnliche Weg in den Fachmarkt: Fenster auf, die Hofperson geht zur Wagenstation.
        Ui.VisitMarket();yield return 0;  // ↳ Wie Markt in der Seitenleiste.
        Must(w.Ego&&Panel=="hall"&&V.Player.Jobs.Count==1&&V.Player.Jobs[0] is {Tool:"walk"} way&&way.Goal==V.Hall.Service,"Gang zum Fachmarkt bleibt in der Ego-Ansicht");  // ↳ Kein Sprung in die Hallenansicht.
        int frames=0,along=0;bool kept=true;  // ↳ Bilder unterwegs, davon mit Blick in Laufrichtung, Ego-Ansicht durchgehend.
        for(int i=0;i<12000&&V.Player.Jobs.Count>0;i++){  // ↳ Bis zur Wagenstation.
            Frame();kept&=w.Ego;  // ↳ Ein Bild weiter.
            if(V.Player.Next is Cell next&&i>=60){var step=new Vector3(next.X-V.Player.At.X,0,next.Z-V.Player.At.Z).Normalized();frames++;if(step.Dot(w.EgoFacing)>.7f)along++;}  // ↳ Blick und Laufrichtung.
        }  // ↳ Ende des Wegs
        Must(kept&&V.Player.At==V.Hall.Service&&V.Hall.Contains(V.Player.At),"Hofperson steht an der Wagenstation, die Ego-Ansicht blieb");  // ↳ Angekommen.
        Must(frames>=300&&along>=frames*7/10,"Unterwegs schaut der Blick in die Laufrichtung");  // ↳ Wie bei Wegen aus dem Menü.
        // Schilder in Augenhöhe: Direkt davor blendet das Wagenschild aus, aus der Hofansicht bleibt es sichtbar.
        var signs=w.Centre.FindChildren("*","Label3D",true,false).OfType<Label3D>().ToList();  // ↳ Alle Schilder der Halle.
        var cart=signs.Single(s=>s.Text=="WAGEN");var till=signs.Single(s=>s.Text.StartsWith("KASSE"));  // ↳ Wagen- und Kassenschild.
        float near=w.Eye.GlobalPosition.DistanceTo(cart.GlobalPosition);  // ↳ Abstand vom Auge an der Wagenstation.
        float fade=cart.VisibilityRangeBegin;  // ↳ Ausblendabstand, gemerkt für die Meldung nach dem Neuladen.
        Must(near<cart.VisibilityRangeBegin&&till.VisibilityRangeBegin==cart.VisibilityRangeBegin&&cart.VisibilityRangeBegin<4,"Wagenschild direkt vor dem Auge ausgeblendet");  // ↳ Ab vier Metern, also in jeder Hofansicht, sichtbar.
        // Hallenseiten und Wareneingang lassen Ort und Blick.
        float yaw=w.Yaw,pitch=w.EgoPitch;  // ↳ Blick an der Wagenstation.
        Ui.MarketObject(V.Hall.Checkout);yield return 0;w.Camera(V,h);  // ↳ Kasse in der Halle wählen.
        Must(w.Ego&&Panel=="hall"&&Mathf.IsEqualApprox(w.Yaw,yaw)&&Mathf.IsEqualApprox(w.EgoPitch,pitch),"Kassenseite ohne Kamerasprung");  // ↳ Kein Regalblick von oben.
        Ui.OpenReceiving();yield return 0;w.Camera(V,h);  // ↳ Wareneingang wie über den Lieferplan.
        Must(w.Ego&&Panel=="hall"&&Mathf.IsEqualApprox(w.Yaw,yaw),"Wareneingang ohne Drehung");  // ↳ Keine halbe Drehung.
        // Einkaufen: Wagen nehmen und am Regal einpacken. Das Fenster folgt der Hofperson, die Ego-Ansicht bleibt dabei.
        Open("");yield return 0;Ui.VisitMarket();yield return 0;  // ↳ Fenster neu öffnen, die Hofperson steht schon an der Wagenstation.
        Hit("Wagen Einkaufswagen");yield return 0;  // ↳ Kostenloser Wagen wie im gewöhnlichen Einkauf.
        Ui.MarketObject(V.Hall.Bay("compost").Shelf,true);yield return 0;  // ↳ Kompostregal wählen, ohne Regalblick von oben.
        Must(w.Ego&&Panel=="hall"&&V.Cart!=null,"Wagen und Regal ohne Kamerasprung");  // ↳ Wagen genommen, Blick unverändert.
        Hit("Einpacken");yield return 0;  // ↳ Die Hofperson geht selbst zum Regal und packt ein.
        Must(w.Ego&&V.Player.Jobs.Count>0,"Einpacken lässt die Ego-Ansicht stehen");  // ↳ Bisher sprang die Kamera hier zur Verfolgung von oben.
        int fetch=0;  // ↳ Bilder vom Wagen bis zur Ware im Wagen.
        for(int i=0;i<12000&&V.Player.Jobs.Count>0;i++){Frame();kept&=w.Ego;fetch++;}  // ↳ Weg zum Regal und Griff ins Regal.
        Must(kept&&V.InCart("compost")>0,"Ware im Wagen, die Ego-Ansicht blieb");  // ↳ Der Einkauf selbst bleibt unverändert.
        Open("");UpdateEgoLook();  // ↳ Fenster schließen.
        Must(EgoLook,"Nach dem Fenster gilt wieder der Mausblick");  // ↳ Der Zeiger wird wieder gefangen.
        // In der Halle mit W einen Schritt weiter.
        var from=V.Player.At;  // ↳ Wagenstation.
        var free=new[]{(1,0),(-1,0),(0,1),(0,-1)}.First(d=>V.Map.Free(new(from.X+d.Item1,from.Z+d.Item2))&&V.Map.Free(new(from.X+d.Item1*2,from.Z+d.Item2*2)));  // ↳ Freier Gang.
        w.Yaw=Mathf.Atan2(-free.Item1,-free.Item2);w.EgoPitch=0;  // ↳ Blick in den Gang.
        for(int i=0;i<40;i++){w.Move(new Vector2(0,-1),h);Frame();}  // ↳ Taste vor halten.
        for(int i=0;i<240&&(i==0||V.Player.Jobs.Count>0);i++){w.Move(Vector2.Zero,h);Frame();}  // ↳ Loslassen und anhalten.
        Must(V.Player.At!=from&&V.Hall.Contains(V.Player.At)&&w.Ego,"Mit W durch den Gang der Halle");  // ↳ Schritte über denselben Gehbefehl.
        yaw=w.Yaw;w.Track(V.Player);w.Camera(V,h);  // ↳ Wie „Zur laufenden Arbeit“ und jedes Fenster, das der Hofperson folgt.
        Must(w.Ego&&Mathf.IsEqualApprox(w.Yaw,yaw),"Folgen der eigenen Figur bleibt in der Ego-Ansicht");  // ↳ Kein Wechsel und keine Drehung.
        // Zurück in die Hofansicht: Dort springt der Marktweg wie bisher zur Verfolgung von oben.
        KeyPress(Key.Y);yield return 0;UpdateEgoLook();  // ↳ Taste Y führt zurück.
        Must(!w.Ego&&!EgoLook,"Rückkehr in die Hofansicht");  // ↳ Zeiger frei.
        // Einer anderen Figur folgen und die Nahansicht bleiben Blicke von außen.
        w.EnterEgo();w.Track(V.Helper);  // ↳ Wie „Folgen“ bei Mira.
        Must(!w.Ego&&w.Tracking(V.Helper),"Folgen einer anderen Figur verlässt die Ego-Ansicht");  // ↳ Wie bisher.
        w.EnterEgo();w.CloseUp(V.Player);  // ↳ Wie „Nahansicht“ in der Personenliste.
        Must(!w.Ego&&w.InCloseUp,"Nahansicht der eigenen Figur verlässt die Ego-Ansicht");  // ↳ Wie bisher.
        w.StopCloseUp();  // ↳ Zurück zur Hofansicht.
        // Ein ausdrückliches Folgen der eigenen Figur führt wie die Taste F aus der Ego-Ansicht hinter sie (BP-100.07).
        bool Behind()=>!w.Ego&&w.Follow&&w.Tracking(V.Player);  // ↳ Hofansicht, die der eigenen Figur folgt.
        w.EnterEgo();Open("jobs");yield return 0;  // ↳ Arbeitsplan mit der Zeile der Hofperson.
        Must(V.Player.Jobs.Count==0&&Ui.HasAction("Verfolgen")&&!w.Follow,"Verfolgen im Arbeitsplan");  // ↳ Ohne Auftrag bietet die Zeile das Verfolgen an.
        Hit("Verfolgen");yield return 0;  // ↳ Der Klick des Spielers.
        Must(Behind(),"Verfolgen der eigenen Figur verlässt die Ego-Ansicht");  // ↳ Bisher blieb die Ansicht unverändert.
        Open("");w.EnterEgo();Open("find");yield return 0;  // ↳ Hofsuche aus der Ego-Ansicht.
        var find=Ui.Widget<LineEdit>("global");string self=V.Player.Name;  // ↳ Suchfeld und Name der eigenen Figur.
        find.GrabFocus();find.Text=self;find.EmitSignal(LineEdit.SignalName.TextChanged,self);yield return 0;  // ↳ Wie eine Eingabe über die Tastatur.
        Must(Ui.HasAction("Treffer "+self),"Hofsuche findet die eigene Figur");  // ↳ Der Treffer steht in der Liste.
        Hit("Treffer "+self);yield return 0;  // ↳ Den Treffer wählen.
        Must(Panel==""&&Behind(),"Treffer der eigenen Figur verlässt die Ego-Ansicht");  // ↳ Wie Verfolgen.
        w.EnterEgo();Meet(V.Player,GetViewport().GetVisibleRect().Size/2);yield return 0;  // ↳ Personenkarte der eigenen Figur in der Bildmitte.
        Must(w.Ego&&Panel=="context"&&Met==V.Player,"Personenkarte in der Ego-Ansicht");  // ↳ Die Karte öffnet, ohne die Ansicht zu wechseln.
        Hit("Person folgen");yield return 0;  // ↳ „Folgen“ auf der Karte.
        Must(Panel==""&&Behind(),"Folgen auf der eigenen Personenkarte verlässt die Ego-Ansicht");  // ↳ Dieselbe Regel für alle drei Wege.
        LoadWorld(Valley.Create(263));yield return 0;w=World;  // ↳ Frischer Hof ohne Wagen für den Vergleich, mit neu gebauter Hofansicht.
        Ui.VisitMarket();yield return 0;  // ↳ Derselbe Weg aus der Hofansicht.
        Must(!w.Ego&&Panel=="hall"&&Mathf.IsEqualApprox(w.Distance,10)&&Mathf.IsEqualApprox(w.Pitch,1.03f),"Hofansicht verfolgt den Marktweg wie bisher");  // ↳ Unverändertes Verhalten außerhalb der Ego-Ansicht.
        Open("");  // ↳ Fenster schließen.
        GD.Print($"OK EGOHALLE · Markt öffnet den Fachmarkt und die Hofperson geht in der Ego-Ansicht zur Wagenstation, Blick in Laufrichtung in {along} von {frames} Bildern, Kasse und Wareneingang ohne Kamerasprung, Wagen und Einpacken am Kompostregal in der Ego-Ansicht ({fetch} Bilder), Wagen- und Kassenschild unter {fade*100:0} cm ausgeblendet (Auge {near*100:0} cm vor dem Wagenschild), Mausblick nach dem Fenster, Schritt mit W durch den Gang, Folgen der eigenen Figur nach einem Auftrag bleibt, Verfolgen im Arbeitsplan, Treffer in der Hofsuche und Folgen auf der eigenen Personenkarte führen hinter sie, Folgen von Mira und Nahansicht verlassen die Ego-Ansicht, Hofansicht verfolgt den Marktweg wie bisher");  // ↳ Ergebniszeile der Probe.
    }  // ↳ Ende von EgoHallChecks
}  // ↳ Ende von Main
