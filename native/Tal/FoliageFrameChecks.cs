using Godot;  // ↳ Nutzt Knoten, Netze und Transformationen von Godot.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

public partial class Main  // ↳ Ergänzt die Clientproben um den Laubrahmen.
{  // ↳ Beginn von Main
    // Laub als Bildrahmen (BP-101.10). Geprüft werden die Zweige in der Schrägsicht des Schaugartens, eine freie
    // Bildmitte bei 4:3, 16:9 und 21:9, das vollständige Zurückziehen in Draufsicht, Beetansicht, weiter Übersicht und
    // bei ausgeschalteter Wahl, Laub, Blüte und Äpfel je Jahreszeit, Äpfel am Holz, keine Kollision, kein Schattenwurf
    // und ein unveränderter Spielstand. Die Lage wird gerechnet, ohne Bildausgabe; der Wind verschiebt Blätter um
    // wenige Zentimeter, die Prüfgrenze lässt dafür Luft.
    IEnumerable<int> FoliageFrameChecks(){  // ↳ Liefert die Bildschritte der Probe.
        phase="Laubrahmen";  // ↳ Benennt Fehlermeldungen dieser Probe.
        LoadWorld(Example());World.MorningView(V);yield return 0;  // ↳ Schaugarten im Sommermorgen, übliche Schrägsicht.
        var untouched=ValleyStore.Encode(V);  // ↳ Spielstand vor der Probe.
        int choice=(int)VisualSettings.Key.Frame,chosen=Graphics[VisualSettings.Key.Frame];  // ↳ Wahl vor der Probe, wird am Ende zurückgestellt.
        var frame=World.Frame;  // ↳ Der Laubrahmen dieser Spielwelt.
        void Show(){World.Camera(V,0,true);World.Display(V,0,false);}  // ↳ Kamera und Rahmen ohne Gleiten auf den neuen Stand.
        Graphics.Select(choice,1);World.ApplyVisuals(Graphics);Show();  // ↳ Wahl „An“.
        Must(frame.Enabled&&frame.Visible&&frame.Reach==1,"Zweige in der Schrägsicht");  // ↳ Voll im Bild.
        var size=GetViewport().GetVisibleRect().Size;  // ↳ Bildformat dieses Laufs.
        foreach(var (part,_,side) in frame.Parts){  // ↳ Jede Ecke hängt an der aktuellen Kamera.
            var pose=FoliageFrame.Pose(World.Eye.GlobalTransform,World.Eye.Fov,size.X/size.Y,side==0,1);  // ↳ Erwartete Lage.
            Must(((Node3D)part.GetParent()).GlobalTransform.IsEqualApprox(pose),"Zweig folgt der Kamera");  // ↳ Gleiche Lage wie berechnet.
            Must(part.CastShadow==GeometryInstance3D.ShadowCastingSetting.Off,"Zweig ohne Schattenwurf");  // ↳ Kein wandernder Schatten im Hof.
        }  // ↳ Ende von Schleife über Parts
        Must(frame.FindChildren("*","CollisionObject3D",true,false).Count==0,"Zweige ohne Kollision");  // ↳ Klicks und Wege bleiben unberührt.
        var material=OrchardTree.FrameMaterial(1,0);  // ↳ Sommerlaub des Rahmens.
        Must(material.GetShaderParameter("frame").AsBool()&&material.GetShaderParameter("vascular").As<Texture2D>()!=null,"Rahmenmaterial");  // ↳ Eigener Schalter, gleiche Blattadern wie am Baum.

        // Lage im Bild: jeder Blattpunkt außerhalb einer Ellipse über 86 % der Bildbreite und 52 % der Bildhöhe. Wie im
        // Zielbild bleibt das Laub im oberen Viertel und an den Seiten, links nur links, rechts nur rechts.
        float high=Mathf.Tan(Mathf.DegToRad(World.Eye.Fov)*.5f);  // ↳ Halbe Bildhöhe je Meter Abstand.
        int leaves=0,inside=0;  // ↳ Zahl der Blätter und der Punkte im 16:9-Bild.
        foreach(bool left in new[]{true,false}){  // ↳ Beide Zweige.
            var bough=OrchardTree.FrameBough(left);  // ↳ Gemeinsame Netze.
            using var arrays=bough.Leaves.SurfaceGetArrays(0);  // ↳ Punkte und Farben der Blätter.
            var points=arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array();  // ↳ Punkte im Zweigraum.
            leaves+=arrays[(int)Mesh.ArrayType.Color].AsColorArray().Count(c=>c.A<.001f);  // ↳ Jeder Blattansatz zählt ein Blatt.
            foreach(float aspect in new[]{4f/3,16f/9,21f/9}){  // ↳ Übliche Bildformate.
                var pose=FoliageFrame.Pose(Transform3D.Identity,World.Eye.Fov,aspect,left,1);  // ↳ Kamera im Ursprung, Blick nach -Z.
                var gone=FoliageFrame.Pose(Transform3D.Identity,World.Eye.Fov,aspect,left,0);  // ↳ Ganz zurückgezogen.
                foreach(var p in points){  // ↳ Jeder Blattpunkt.
                    var c=pose*p;  // ↳ Punkt im Kameraraum.
                    Must(c.Z< -1.5f,"Blatt zu nah am Auge");  // ↳ Vor der Kamera und weit weg von der Nahebene.
                    float x=c.X/(-c.Z*high*aspect),y=c.Y/(-c.Z*high);  // ↳ Lage im Bild von -1 bis 1.
                    Must((x/.86f)*(x/.86f)+(y/.52f)*(y/.52f)>=1,$"Blatt in der Bildmitte bei {aspect:F2}");  // ↳ Bildmitte frei wie im Zielbild, mit Luft für den Wind.
                    Must(left?x<0:x>0,"Zweig auf der falschen Bildseite");  // ↳ Jede Ecke bleibt auf ihrer Seite.
                    if(aspect==16f/9&&Mathf.Abs(x)<=1&&Mathf.Abs(y)<=1)inside++;  // ↳ Zählt sichtbare Blattpunkte.
                    var g=gone*p;  // ↳ Derselbe Punkt bei zurückgezogenem Zweig.
                    Must(Mathf.Abs(g.X/(-g.Z*high*aspect))>1.02f||Mathf.Abs(g.Y/(-g.Z*high))>1.02f,"Zurückgezogenes Blatt im Bild");  // ↳ Außerhalb des Sichtfelds.
                }  // ↳ Ende von Schleife über points
            }  // ↳ Ende von Schleife über Bildformate
        }  // ↳ Ende von Schleife über Zweige
        Must(leaves>600&&inside>leaves*6,"Zu wenig Laub im Bild");  // ↳ Ein dichter Rahmen, nicht nur einzelne Blätter.
        var fruit=OrchardTree.FrameBough(false);  // ↳ Der Apfelzweig.
        using(var limbs=fruit.Wood.SurfaceGetArrays(0)){  // ↳ Punkte des Holzes.
            var wood=limbs[(int)Mesh.ArrayType.Vertex].AsVector3Array();  // ↳ Rinde im Zweigraum.
            foreach(var apple in fruit.Apples)  // ↳ Jeder Apfel.
                Must(wood.Min(w=>w.DistanceTo(apple.Origin))<.02f,"Apfel ohne Fruchtholz");  // ↳ Der Stiel sitzt am Holz.
        }  // ↳ Ende von Ressourcenblock

        // Jahreszeiten: Winter ohne Laub, Frühling mit Blüte, Sommer und Herbst mit Äpfeln.
        bool Seen(int kind)=>frame.Parts.Any(p=>p.Kind==kind&&p.Part.Visible);  // ↳ Ist ein Teil dieser Rolle sichtbar?
        int season=V.F.Season;  // ↳ Jahreszeit des Schaugartens.
        frame.Follow(World.Eye,3,1,0);Must(!Seen(1)&&!Seen(2)&&!Seen(3)&&Seen(0),"Winterzweig");  // ↳ Nur Holz.
        frame.Follow(World.Eye,0,1,0);Must(Seen(1)&&Seen(2)&&!Seen(3),"Frühlingszweig");  // ↳ Laub und Blüte.
        frame.Follow(World.Eye,2,1,0);Must(Seen(1)&&!Seen(2)&&Seen(3),"Herbstzweig");  // ↳ Laub und Äpfel.
        frame.Follow(World.Eye,season,1,0);Must(frame.Season==season,"Jahreszeit des Hofs");  // ↳ Zurück zum Hof.

        // Zurückziehen: Draufsicht, Beetansicht, weite Übersicht und ausgeschaltete Wahl.
        World.Pitch=1.45f;Show();Must(!frame.Visible&&frame.Reach==0,"Zweige in der Draufsicht");  // ↳ Senkrecht von oben frei.
        World.MorningView(V);Show();Must(frame.Reach==1,"Zweige nach der Draufsicht");  // ↳ Kehrt zurück.
        var bed=V.S.Sites.First(s=>s.Grows&&s.Owner==0);  // ↳ Ein eigenes Beet.
        World.FrameBed(bed);Show();Must(!frame.Visible,"Zweige vor dem Beet");  // ↳ Nahansicht frei.
        World.Focus(WorldView.Locate(bed),70);World.Pitch=.6f;Show();Must(!frame.Visible,"Zweige in der Übersicht");  // ↳ Aus großer Höhe frei.
        World.MorningView(V);Show();Must(frame.Visible,"Zweige nach der Übersicht");  // ↳ Wieder im Bild.
        World.Display(V,.1f,false);Must(frame.Reach==1,"Zweige ruhen im Bild");  // ↳ Gleiten verändert den Zielwert nicht.
        Graphics.Select(choice,0);World.ApplyVisuals(Graphics);Show();Must(!frame.Enabled&&!frame.Visible,"Laubrahmen aus");  // ↳ Wahl „Aus“.
        Graphics.Select(choice,chosen);World.ApplyVisuals(Graphics);Show();  // ↳ Stellt die Wahl vor der Probe wieder her.
        Must(ValleyStore.Encode(V).SequenceEqual(untouched),"Laubrahmen änderte den Hof");  // ↳ Reine Darstellung.
        GD.Print($"OK LAUBRAHMEN · {leaves} Blätter und {fruit.Apples.Length} Äpfel an zwei Zweigen · Bildmitte frei bei 4:3, 16:9 und 21:9 · Draufsicht, Beet, Übersicht und Aus ohne Zweige · Winter, Frühling, Herbst · Spielstand unverändert");  // ↳ Ergebnis für das Prüfprotokoll.
        yield return 0;  // ↳ Ein Bild mit der wiederhergestellten Wahl.
    }  // ↳ Ende von FoliageFrameChecks
}  // ↳ Ende von Main
