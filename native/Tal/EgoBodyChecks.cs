using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Clientprobe für Hände und Werkzeug im Bild (BP-100.05). Sie läuft ohne Bildschirm und prüft, was die Kamera sehen würde:
// welche Teile der eigenen Figur nur Schatten werfen, ob Hände und Gerät im Sichtfeld liegen und wie die Blickneigung folgt.
public partial class Main  // ↳ Ergänzt die Clientproben um die eigene Figur in der Ego-Ansicht
{  // ↳ Beginn von Main
    internal IEnumerable<int> EgoBodyChecks()  // ↳ Clientprobe für Hände und Werkzeug im Bild
    {  // ↳ Beginn von EgoBodyChecks
        if(!Testing)throw new InvalidOperationException("Handprobe nur im isolierten Test.");  // ↳ Läuft nur im isolierten Test.
        phase="Egohaende";  // ↳ Name der Probe in Fehlermeldungen.
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Frischer Hof wie in den übrigen Ego-Proben.
        var w=World;const float h=1f/60;  // ↳ Hofansicht und Bildzeit
        Open("");Paused=false;  // ↳ Kein Fenster blockiert Tasten und Kamera.
        w.Focus(WorldView.Locate(V.Player),24);w.Pitch=.85f;w.Yaw=.4f;w.Camera(V,h,true);  // ↳ Bekannte Hofansicht über der Hofperson.
        var saved=ValleyStore.Encode(V);  // ↳ Spielstand vor dem Umschalten.
        KeyPress(Key.Y);yield return 0;  // ↳ Taste Y schaltet in die Ego-Ansicht.
        w.Display(V,h,false);w.Camera(V,h,true);  // ↳ Figur und Auge auf dem aktuellen Stand.
        var self=w.FigureOf(V,V.Player)!;  // ↳ Die eigene Figur.
        var only=GeometryInstance3D.ShadowCastingSetting.ShadowsOnly;var full=GeometryInstance3D.ShadowCastingSetting.On;  // ↳ Nur Schatten oder ganz sichtbar.
        GeometryInstance3D Part(string name)=>self.GetNode<GeometryInstance3D>(name);  // ↳ Teil der Figur nach seinem Namen.
        string[] hidden=["Kopf","Arbeitshemd","Gürtel","Oberschenkel0","Unterschenkel1","Stiefel0","Stiefel1","Ärmel0","Ärmel1"],shown=["Handschuh0","Handschuh1","Hacke","Gießkanne","Erntekorb"];  // ↳ Verdeckende und sichtbare Teile.
        Must(w.Ego&&self.Visible&&self.EgoBodyShown&&hidden.All(n=>Part(n).CastShadow==only)&&shown.All(n=>Part(n).CastShadow==full),"Kopf, Rumpf, Beine und Oberarme nur als Schatten, Unterarme und Geräte sichtbar");  // ↳ Die Figur bleibt gezeichnet und wirft ihren ganzen Schatten.
        w.Turn(90,0);for(int i=0;i<40;i++){w.Display(V,h,false);w.Camera(V,h);}  // ↳ Blick um 90 Grad drehen und zwei Drittel Sekunden stehen.
        Must(new Vector3(MathF.Sin(self.Rotation.Y),0,MathF.Cos(self.Rotation.Y)).Dot(w.EgoFacing)>.95f,"Stehende Figur dreht sich mit dem Blick");  // ↳ Hände bleiben vor dem Auge.
        Must(ValleyStore.Encode(V).SequenceEqual(saved),"Eigene Figur im Bild ändert keinen Spielstand");  // ↳ Nur Darstellung.
        // Arbeit zwei Felder voraus: Blick und Hände während der Arbeit verfolgen.
        void Frame(){V.Advance(h);w.Display(V,h,false);w.Camera(V,h);}  // ↳ Ein Bild Spielzeit mit Figur und Kamera.
        bool Working()=>V.Player.Next==null&&V.Player.Work>0&&V.Player.Jobs.Count>0&&V.Player.Jobs[0].Tool!="walk";  // ↳ Die Hofperson steht und arbeitet.
        Node3D? Tool()=>new[]{"Hacke","Gießkanne","Saattüte","Holzhammer","Erntekorb","Arbeitsgerät"}.Select(n=>self.GetNode<Node3D>(n)).FirstOrDefault(t=>t.IsVisibleInTree());  // ↳ Gerät in der Hand.
        bool InView(Vector3 at)=>w.Eye.IsPositionInFrustum(at);  // ↳ Liegt der Punkt im Sichtfeld der Kamera?
        var at=V.Player.At;  // ↳ Ausgangsfeld der Hofperson.
        var free=new[]{(1,0),(-1,0),(0,1),(0,-1)}.First(d=>Enumerable.Range(1,4).All(i=>V.Map.Free(new(at.X+d.Item1*i,at.Z+d.Item2*i))));  // ↳ Vier freie Felder in gerader Linie.
        float before=-.1f;w.Yaw=Mathf.Atan2(-free.Item1,-free.Item2);w.EgoPitch=before;w.Camera(V,h,true);  // ↳ Blick fast waagerecht in diese Richtung.
        var first=new Cell(at.X+free.Item1*2,at.Z+free.Item2*2);  // ↳ Freies Feld für die erste Arbeit.
        Must(V.Order("hoe",first).Ok,"Boden lockern für die Probe");  // ↳ Gewöhnlicher Auftrag wie aus dem Weltmenü.
        for(int i=0;i<900&&!Working();i++)Frame();  // ↳ Hingehen bis zum Arbeitsbeginn.
        Must(Working(),"Hofperson arbeitet");  // ↳ Die Arbeit hat begonnen.
        for(int i=0;i<30&&Working();i++)Frame();  // ↳ Eine halbe Sekunde, in der sich der Blick senkt.
        int frames=0,hands=0,tools=0;float lowest=0;  // ↳ Zähler für Bilder mit Händen und Gerät im Sichtfeld.
        while(Working()&&frames<600){  // ↳ Den Rest der Arbeit Bild für Bild prüfen.
            Frame();frames++;  // ↳ Nächstes Bild.
            if(!Working())break;  // ↳ Die Arbeit endet mitten im Bild.
            if(InView(self.HandAt(0))&&InView(self.HandAt(1)))hands++;  // ↳ Beide Hände im Bild.
            if(Tool() is VisualInstance3D tool&&InView(tool.GlobalTransform*tool.GetAabb().GetCenter()))tools++;  // ↳ Gerät im Bild.
            lowest=Math.Min(lowest,w.EgoPitch);  // ↳ Tiefste Blickneigung.
        }  // ↳ Ende von Schleife über die Arbeit
        var facing=new Vector3(MathF.Sin(self.Rotation.Y),0,MathF.Cos(self.Rotation.Y));var look=-w.Eye.GlobalBasis.Z with{Y=0};  // ↳ Richtung der Figur und waagerechter Blick.
        Must(frames>=20&&hands>=frames*85/100&&tools>=frames*85/100,"Hände und Gerät bei der Arbeit im Bild");  // ↳ Mindestens 85 Prozent der Arbeitsbilder zeigen beide.
        Must(lowest<before-.3f&&look.Normalized().Dot(facing)>.9f,"Blick senkt sich zur Arbeit in Richtung der Figur");  // ↳ Mindestens 17 Grad tiefer, Blick in Arbeitsrichtung.
        for(int i=0;i<150;i++)Frame();  // ↳ Zweieinhalb Sekunden ohne Arbeit.
        Must(V.Player.Jobs.Count==0&&MathF.Abs(w.EgoPitch-before)<.01f,"Nach der Arbeit kehrt der Blick zurück");  // ↳ Die vorige Neigung gilt wieder.
        // Zweite Arbeit: Wer selbst blickt, behält seinen Blick auch nach der Arbeit.
        var here=V.Player.At;bool again=false;  // ↳ Standort nach der ersten Arbeit.
        foreach(var (dx,dz) in new[]{(1,0),(-1,0),(0,1),(0,-1)}){  // ↳ Vier Richtungen um die Hofperson.
            for(int r=3;r<=5&&!again;r++)again=V.Order("hoe",new Cell(here.X+dx*r,here.Z+dz*r)).Ok;  // ↳ Das erste freie Feld neben dem neuen Beet.
            if(again)break;  // ↳ Eine zweite Arbeit genügt.
        }  // ↳ Ende von Schleife über die Richtungen
        Must(again,"Zweite Arbeit für die Probe");  // ↳ Noch ein Beet lockern.
        for(int i=0;i<900&&!Working();i++)Frame();  // ↳ Hingehen.
        for(int i=0;i<12&&Working();i++)Frame();  // ↳ Der Blick beginnt zu sinken.
        Must(Working(),"Zweite Arbeit läuft");  // ↳ Noch mitten in der Arbeit.
        w.Turn(0,-25);float own=w.EgoPitch;  // ↳ Eigener Blick 25 Grad nach oben wie mit Maus oder Pfeiltaste.
        for(int i=0;i<30;i++)Frame();  // ↳ Eine halbe Sekunde weiter.
        Must(MathF.Abs(w.EgoPitch-own)<.001f,"Eigener Blick hat bei der Arbeit Vorrang");  // ↳ Kein Ziehen nach unten.
        for(int i=0;i<200;i++)Frame();  // ↳ Bis nach der Arbeit.
        Must(V.Player.Jobs.Count==0&&MathF.Abs(w.EgoPitch-own)<.001f,"Eigener Blick bleibt nach der Arbeit");  // ↳ Kein Zurückspringen.
        // Weniger Bewegung: Das Spiel ruft die Kamera dann jedes Bild ohne Nachgleiten. Das Auge wippt beim Gehen weniger,
        // der Blick springt zu Arbeitsbeginn einmal zu den Händen und bleibt während der Arbeit stehen.
        float Bob(bool calm){  // ↳ Schwankung der Augenhöhe über den Füßen in Metern bei anderthalb Sekunden Gehen.
            float low=9,high=-9;var start=V.Player.At;  // ↳ Kleinste und größte Augenhöhe, Ausgangsfeld.
            var way=new[]{(1,0),(-1,0),(0,1),(0,-1)}.First(d=>Enumerable.Range(1,5).All(i=>V.Map.Free(new(start.X+d.Item1*i,start.Z+d.Item2*i))));  // ↳ Freie Richtung.
            w.Yaw=Mathf.Atan2(-way.Item1,-way.Item2);w.EgoPitch=0;  // ↳ Blick in diese Richtung.
            for(int i=0;i<120;i++){w.Move(new Vector2(0,-1),h);V.Advance(h);w.Display(V,h,false);w.Camera(V,h,calm);if(i>=30){float y=w.Eye.GlobalPosition.Y-self.GlobalPosition.Y;low=Math.Min(low,y);high=Math.Max(high,y);}}  // ↳ Taste vor halten.
            for(int i=0;i<120&&(V.Player.Jobs.Count>0||V.Player.Next!=null);i++){w.Move(Vector2.Zero,h);V.Advance(h);w.Display(V,h,false);w.Camera(V,h,calm);}  // ↳ Loslassen und anhalten.
            return high-low;  // ↳ Spannweite der Augenhöhe.
        }  // ↳ Ende von Bob
        float bob=Bob(false),calmBob=Bob(true);  // ↳ Gewöhnlich und mit ruhiger Kamera.
        Must(bob>0&&calmBob<bob*.5f,"Weniger Bewegung dämpft das Wippen beim Gehen");  // ↳ Höchstens halb so viel Auf und Ab.
        here=V.Player.At;again=false;  // ↳ Standort für die dritte Arbeit.
        foreach(var (dx,dz) in new[]{(1,0),(-1,0),(0,1),(0,-1)}){for(int r=2;r<=5&&!again;r++)again=V.Order("hoe",new Cell(here.X+dx*r,here.Z+dz*r)).Ok;if(again)break;}  // ↳ Noch ein freies Feld.
        Must(again,"Dritte Arbeit für die Probe");  // ↳ Arbeit mit ruhiger Kamera.
        w.EgoPitch=before;  // ↳ Blick wieder fast waagerecht.
        for(int i=0;i<900&&!Working();i++){V.Advance(h);w.Display(V,h,false);w.Camera(V,h,true);}  // ↳ Hingehen mit ruhiger Kamera.
        float cut=w.EgoPitch,swing=0;int calmFrames=0,calmHands=0;  // ↳ Blick zu Arbeitsbeginn.
        while(Working()&&calmFrames<600){V.Advance(h);w.Display(V,h,false);w.Camera(V,h,true);if(!Working())break;calmFrames++;swing=Math.Max(swing,MathF.Abs(w.EgoPitch-cut));if(InView(self.HandAt(0))&&InView(self.HandAt(1)))calmHands++;}  // ↳ Rest der Arbeit.
        Must(calmFrames>=20&&cut<before-.3f&&swing<.001f&&calmHands>=calmFrames*85/100,"Weniger Bewegung: ein Schnitt zu den Händen, dann ruhiger Blick");  // ↳ Kein Mitgehen mit den Händen.
        for(int i=0;i<60;i++){V.Advance(h);w.Display(V,h,false);w.Camera(V,h,true);}  // ↳ Eine Sekunde nach der Arbeit.
        Must(V.Player.Jobs.Count==0&&MathF.Abs(w.EgoPitch-before)<.001f,"Weniger Bewegung: ein Schnitt zurück nach der Arbeit");  // ↳ Die vorige Neigung gilt wieder.
        // Zurück in die Hofansicht: Die ganze Figur ist wieder zu sehen.
        KeyPress(Key.Y);yield return 0;w.Display(V,h,false);w.Camera(V,h,true);  // ↳ Taste Y schaltet zurück.
        Must(!w.Ego&&!self.EgoBodyShown&&hidden.All(n=>Part(n).CastShadow==full)&&self.Visible,"Rückkehr zeigt die ganze Figur");  // ↳ Kopf, Rumpf und Beine wieder im Bild.
        GD.Print($"OK EGOHÄNDE · Kopf, Rumpf, Beine und Oberarme nur als Schatten, Unterarme, Hände und Geräte im Bild, stehend dreht die Figur mit dem Blick, bei der Arbeit Hände in {hands} von {frames} Bildern und Gerät in {tools}, Blick senkt sich bis {Mathf.RadToDeg(lowest):0}° in Arbeitsrichtung und kehrt danach zurück, eigener Blick hat Vorrang, Wippen beim Gehen {bob*1000:0} mm und mit Weniger Bewegung {calmBob*1000:0} mm, dort ein Schnitt zu den Händen ohne Mitgehen, Rückkehr zeigt die ganze Figur, Spielstand unverändert");  // ↳ Ergebniszeile
    }  // ↳ Ende von EgoBodyChecks
}  // ↳ Ende von Main
