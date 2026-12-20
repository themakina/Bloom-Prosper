using Godot;  // ↳ Nutzt Knoten, Netze und Materialien von Godot.
using System;  // ↳ Nutzt Math und Random.
using System.Collections.Generic;  // ↳ Sammelt Teile und Aufhängepunkte der Äpfel.
using V = Godot.Vector3;  // ↳ Kürzt Vector3 wie im Obstbaum ab.
using static System.MathF;  // ↳ Nutzt Sin, Cos, Tan und Asin ohne Klassennamen.

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu.

// Laub als Bildrahmen (BP-101.10). Zwei Zweige eines Apfelbaums hängen an den oberen Bildecken vor der Kamera. Sie
// sind reine Darstellung ohne Kollision, Spielstand oder Ernte und nutzen Holz, Laub, Blüte, Äpfel, Wind und
// Jahreszeit der Obstbäume. Beim Heranzoomen, in der Draufsicht und der weiten Übersicht ziehen sie sich aus dem Bild.
public static partial class OrchardTree  // ↳ Ergänzt den Obstbaum um die Zweige des Bildrahmens.
{  // ↳ Beginn von OrchardTree
    // Ein Rahmenzweig in eigenen Koordinaten: Aufhängung im Ursprung, Äpfel als Aufhängepunkte ihres Stiels.
    internal sealed record Bough(ArrayMesh Wood,ArrayMesh Leaves,ArrayMesh? Bloom,Transform3D[] Apples);  // ↳ Hält die gebackenen Netze eines Zweigs.
    static readonly Bough?[] frameBoughs=new Bough?[2];  // ↳ Beide Zweige entstehen nur einmal je Programmlauf.
    internal static Bough FrameBough(bool left)=>  // ↳ Liefert den linken Laubzweig oder den rechten Apfelzweig.
        frameBoughs[left?0:1]??=new Nursery(left?3:0,left?9137:4421,left?.7f:1).Frame(left);  // ↳ Links feines, helles Laub wie im Zielbild, rechts das Grün der Gartenäpfel.

    // Rahmenmaterialien liegen mit der Ringzahl -1 im gemeinsamen Speicher, so erreicht Breeze auch sie.
    internal static ShaderMaterial FrameMaterial(int season,int fruit)  // ↳ Liefert das Material eines Rahmenteils.
    {  // ↳ Beginn von FrameMaterial
        if(Materials.TryGetValue((season,-1,fruit),out var material))return material;  // ↳ Nutzt ein schon angelegtes Material.
        material=(ShaderMaterial)Material(season,0,fruit).Duplicate();  // ↳ Übernimmt Shader, Wind, Rinde und Blattadern der Bäume.
        material.SetShaderParameter("frame",true);  // ↳ Kein Ausdünnen vor dem Auge, feste Blühzeit.
        return Materials[(season,-1,fruit)]=material;  // ↳ Merkt das Material für Jahreszeitwechsel und Wind.
    }  // ↳ Ende von FrameMaterial
    internal static ArrayMesh Apple(string hue)  // ↳ Liefert das gemeinsame Apfelnetz einer Farbe.
    {  // ↳ Beginn von Apple
        if(!skins.TryGetValue(hue,out var apple))skins.Add(hue,apple=Fruit(hue));  // ↳ Legt das Netz beim ersten Bedarf an.
        return apple;  // ↳ Dasselbe Netz wie an den Bäumen im Garten.
    }  // ↳ Ende von Apple

    sealed partial class Nursery  // ↳ Ergänzt die Baumschule um einzelne Rahmenzweige.
    {  // ↳ Beginn von Nursery
        public Nursery(int kind,int seed,float fine):this(kind,false){rng=new Random(seed);this.fine=fine;}  // ↳ Eigener Startwert und eigenes Blattmaß je Zweig.

        // Entwurfsmaß im Bild: x zur Bildmitte, y nach oben, t zum Auge, in Metern ab der Aufhängung. Das Modell steht
        // um FoliageFrame.Tilt gegen die Bildebene geneigt. In der üblichen Schrägsicht zeigt sein Oben zum Himmel.
        static V Lay(float x,float y,float t)  // ↳ Rechnet einen Entwurfspunkt in Modellkoordinaten um.
        {  // ↳ Beginn von Lay
            float c=Cos(FoliageFrame.Tilt),s=Sin(FoliageFrame.Tilt);  // ↳ Neigung der Zweigebene.
            return new(x,y*c+t*s,t*c-y*s);  // ↳ Dreht um die waagerechte Bildachse zurück.
        }  // ↳ Ende von Lay

        void Limb(V[] points,float thick,float thin,int sides)  // ↳ Verbindet Punkte zu einem sich verjüngenden Ast.
        {  // ↳ Beginn von Limb
            for(int i=0;i+1<points.Length;i++){  // ↳ Geht die Abschnitte von der Aufhängung zur Spitze durch.
                float a=thick+(thin-thick)*i/(points.Length-1),b=thick+(thin-thick)*(i+1)/(points.Length-1);  // ↳ Radius am Anfang und Ende.
                var back=i==0?V.Zero:(points[i]-points[i-1]).Normalized()*a*.6f;  // ↳ Überlappt den vorigen Abschnitt, damit keine Fuge entsteht.
                Branch(points[i]-back,points[i+1],a,b,sides);  // ↳ Zeichnet den Abschnitt mit Rinde.
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Limb

        void Shoot(V from,V to,V outward,int count)  // ↳ Setzt Blätter an einen hängenden Trieb wie an den Fruchtzweigen.
        {  // ↳ Beginn von Shoot
            Branch(from,to,.014f,.005f,4);  // ↳ Der Trieb selbst.
            for(int j=0;j<count;j++){  // ↳ Verteilt die Blätter über die Länge.
                var start=from.Lerp(to,(j+.3f)/count);  // ↳ Ansatzpunkt am Trieb.
                var ray=(Radial(j*Golden)*Range(.15f,.22f)+Up*.093f)*fine;  // ↳ Blattrichtung im goldenen Winkel, Länge nach dem Blattmaß des Zweigs.
                Leaf(start,ray,outward,Light(green,Range(.86f,1.08f)),Range(.3f,.7f));  // ↳ Blatt mit leicht wechselnder Farbe.
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Shoot

        public Bough Frame(bool left)  // ↳ Lässt den linken Laubzweig oder den rechten Apfelzweig wachsen.
        {  // ↳ Beginn von Frame
            float inward=left?1:-1;  // ↳ Spiegelt den Entwurf für die rechte Bildecke.
            V P(float x,float y,float t)=>Lay(inward*x,y,t);  // ↳ Entwurfspunkt in Modellkoordinaten.
            var along=P(1,0,0);  // ↳ Richtung zur Bildmitte.
            var apples=new List<Transform3D>();  // ↳ Aufhängepunkte der Äpfel.
            // Jeder Laubtrieb als Paar aus Ansatz und Spitze im Entwurfsmaß. Unter dem Hauptast bleibt die Unterkante
            // über einer Linie, die zur Bildmitte hin ansteigt; so bleibt die Mitte frei, auch mit dem Wind.
            void Sprays(float[] pairs){  // ↳ Setzt Laubtriebe aus je sechs Zahlen: Ansatz x, y, t und Spitze x, y, t.
                for(int i=0;i+5<pairs.Length;i+=6)  // ↳ Je ein Trieb.
                    Spray(P(pairs[i],pairs[i+1],pairs[i+2]),P(pairs[i+3],pairs[i+4],pairs[i+5]),Range(.12f,.88f));  // ↳ Trieb mit Blättern und gelegentlich Blüten.
            }  // ↳ Ende von Sprays
            if(left){  // ↳ Dichtes Laub in der linken oberen Ecke.
                // Der Hauptast liegt hinter der Kopfleiste. Die meisten Triebe hängen in den freien Winkel zwischen
                // Kopfleiste, Hofmenü und Bildmitte, einige ragen über die Kopfleiste an den oberen Bildrand.
                V[] limb=[P(-.5f,.3f,-.5f),P(.15f,.02f,-.25f),P(.75f,-.14f,-.05f),P(1.3f,-.24f,.05f),P(1.9f,-.3f,.1f)];  // ↳ Hauptast von außerhalb des Bildes nach innen.
                Limb(limb,.062f,.01f,9);  // ↳ Kräftig an der Aufhängung, dünn an der Spitze.
                Limb([limb[1],P(.3f,-.45f,0),P(.36f,-.85f,.1f)],.03f,.007f,6);  // ↳ Nebenast an der linken Bildkante abwärts.
                Limb([limb[2],P(1f,-.42f,.05f),P(1.15f,-.55f,.1f)],.026f,.008f,6);  // ↳ Nebenast, der in den freien Winkel hängt.
                Limb([limb[3],P(1.5f,-.45f,.08f)],.022f,.008f,6);  // ↳ Kurzer Nebenast unter der Astmitte.
                Sprays([1.9f,-.3f,.1f,2.05f,-.42f,.14f, 1.75f,-.28f,.08f,1.8f,-.5f,.12f, 1.6f,-.27f,.07f,1.55f,-.55f,.12f,  // ↳ Triebe an der Spitze des Hauptasts.
                    1.45f,-.26f,.06f,1.62f,-.48f,.1f, 1.3f,-.24f,.05f,1.28f,-.58f,.1f, 1.5f,-.45f,.08f,1.4f,-.62f,.12f,  // ↳ Triebe in der Astmitte.
                    1.15f,-.21f,.03f,1.05f,-.55f,.08f, 1f,-.42f,.05f,.95f,-.68f,.1f, 1.15f,-.55f,.1f,1.25f,-.66f,.12f,  // ↳ Triebe am hängenden Nebenast.
                    1f,-.18f,0f,.88f,-.45f,.05f, .85f,-.16f,-.03f,.9f,-.6f,.06f, 1.2f,-.22f,.04f,1.4f,-.38f,.08f,  // ↳ Triebe am Rand des Hofmenüs.
                    1.65f,-.28f,.08f,1.9f,-.4f,.12f, 1.3f,-.24f,.05f,1.45f,0f,0f, 1.6f,-.27f,.07f,1.75f,-.05f,.02f,  // ↳ Triebe zur Bildmitte und über die Kopfleiste.
                    .9f,-.15f,-.03f,1.05f,.1f,-.08f, 1.9f,-.3f,.1f,2f,-.12f,.08f, .75f,-.14f,-.05f,.55f,-.4f,.02f,  // ↳ Triebe am oberen Bildrand und zur Ecke.
                    .5f,-.05f,-.15f,.3f,-.3f,-.08f, .3f,-.45f,0f,.5f,-.7f,.05f, .36f,-.85f,.1f,.45f,-.98f,.12f,  // ↳ Triebe an der linken Bildkante.
                    .15f,.02f,-.25f,.45f,.15f,-.2f, .6f,-.1f,-.08f,.7f,.12f,-.1f]);  // ↳ Triebe an der Aufhängung.
                Shoot(limb[^1],P(2f,-.45f,.16f),along,7);  // ↳ Kurzer hängender Trieb an der Spitze.
            }else{  // ↳ Apfelzweig in der rechten oberen Ecke.
                V[] limb=[P(-.45f,.32f,-.45f),P(-.05f,.05f,-.22f),P(.32f,-.16f,-.04f),P(.6f,-.3f,.08f)];  // ↳ Kürzerer Ast, der in die Ecke ragt.
                Limb(limb,.05f,.012f,8);  // ↳ Verjüngt sich zur Spitze.
                Sprays([.6f,-.3f,.08f,.85f,-.38f,.12f, .45f,-.22f,.02f,.62f,-.05f,-.02f, .32f,-.16f,-.04f,.4f,.08f,-.08f,  // ↳ Laub an der Spitze und über den Äpfeln.
                    .15f,-.05f,-.12f,.05f,-.35f,-.05f, -.05f,.05f,-.22f,.2f,.12f,-.2f, .5f,-.25f,.05f,.58f,-.6f,.14f]);  // ↳ Laub an der Aufhängung und unter dem Ast.
                Shoot(P(.05f,-.05f,0),P(.12f,-.8f,.12f),along,11);  // ↳ Hängender Trieb an der rechten Bildkante.
                (float X,float Y,float T)[] stalks=[(.22f,-.34f,.1f),(.38f,-.45f,.04f),(.48f,-.36f,.16f),(.3f,-.56f,.14f)];  // ↳ Vier Äpfel unter dem Ast.
                for(int i=0;i<stalks.Length;i++){  // ↳ Jeder Apfel hängt an kurzem Fruchtholz.
                    var (x,y,t)=stalks[i];  // ↳ Entwurfspunkt des Stielansatzes.
                    var stalk=P(x,y,t);  // ↳ Stielansatz im Modell.
                    Branch(P(x-.03f,y+.16f,t-.04f),stalk,.012f,.006f,4);  // ↳ Fruchtholz vom Ast zum Apfel.
                    apples.Add(new(new Basis(Up,i*Golden).Scaled(V.One*Range(.54f,.62f)),stalk));  // ↳ Kleinerer Apfel, damit er neben den Blättern nicht übergroß wirkt.
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Bedingung left
            return new(wood.Bake(V.One),leaves.Bake(V.One),bloom.Vertices.Count>0?bloom.Bake(V.One):null,apples.ToArray());  // ↳ Rahmenzweige bleiben in Metern, ohne Kronenmaßstab.
        }  // ↳ Ende von Frame
    }  // ↳ Ende von Nursery
}  // ↳ Ende von OrchardTree

// Hält beide Rahmenzweige und führt sie in jedem Bild mit der Kamera.
internal sealed partial class FoliageFrame : Node3D  // ↳ Definiert den Laubrahmen als eigenen Knoten der Spielwelt.
{  // ↳ Beginn von FoliageFrame
    internal const float Depth=3.2f;  // ↳ Abstand der Aufhängung vor dem Auge in Metern.
    internal const float Tilt=.7f;  // ↳ Neigung der Zweigebene, passend zur üblichen Schrägsicht von 40 Grad.
    const float Wide=16f/9;  // ↳ Bildformat, für das die Zweige entworfen sind.
    readonly Node3D[] sides=[new(){Name="Links"},new(){Name="Rechts"}];  // ↳ Linker Laubzweig und rechter Apfelzweig.
    readonly List<(GeometryInstance3D Part,int Kind,int Side)> parts=[];  // ↳ Teile mit Rolle (Holz, Laub, Blüte, Äpfel) und Seite.
    int season=-1;  // ↳ Zuletzt gezeigte Jahreszeit, -1 vor dem ersten Bild.
    internal bool Enabled {get;private set;}  // ↳ Wahl „Laubrahmen“ in den Grafikeinstellungen.
    internal float Reach {get;private set;}  // ↳ 0 ganz zurückgezogen, 1 ganz im Bild.
    internal int Season=>season;  // ↳ Für die Clientprobe.
    internal IReadOnlyList<(GeometryInstance3D Part,int Kind,int Side)> Parts=>parts;  // ↳ Für die Clientprobe.

    public FoliageFrame(){Name="Laubrahmen";Visible=false;foreach(var side in sides)AddChild(side);}  // ↳ Unsichtbar bis zum ersten Bild mit eingeschalteter Wahl.

    internal void Enable(bool on){Enabled=on;if(!on){Reach=0;Visible=false;}}  // ↳ Aus nimmt die Zweige sofort aus dem Bild.

    void Build()  // ↳ Legt Holz, Laub, Blüte und Äpfel beider Zweige einmal an.
    {  // ↳ Beginn von Build
        for(int i=0;i<2;i++){  // ↳ Links und rechts.
            var bough=OrchardTree.FrameBough(i==0);  // ↳ Gemeinsame Netze aus der Baumschule.
            var holder=sides[i];  // ↳ Knoten der Bildecke.
            int side=i;  // ↳ Seite für die Liste der Teile.
            void Add(GeometryInstance3D part,int kind){  // ↳ Hängt ein Teil ohne Schattenwurf ein.
                part.CastShadow=GeometryInstance3D.ShadowCastingSetting.Off;  // ↳ Ein Zweig an der Kamera wirft keinen wandernden Schatten auf den Hof.
                part.ExtraCullMargin=.13f;  // ↳ Raum für die Bewegung im Wind wie bei den Bäumen.
                holder.AddChild(part);parts.Add((part,kind,side));  // ↳ In die Szene und in die Liste.
            }  // ↳ Ende von Add
            Add(new MeshInstance3D{Name="Holz",Mesh=bough.Wood},0);  // ↳ Äste und Triebe.
            Add(new MeshInstance3D{Name="Laub",Mesh=bough.Leaves},1);  // ↳ Blätter.
            if(bough.Bloom is {} bloom)Add(new MeshInstance3D{Name="Blüte",Mesh=bloom},2);  // ↳ Apfelblüten für den Frühling.
            if(bough.Apples.Length==0)continue;  // ↳ Nur der rechte Zweig trägt Äpfel.
            // Wie an den Bäumen braucht jede Instanz eine eigene Farbe, sonst wird der Apfel im Compatibility-Renderer schwarz.
            var bunch=new MultiMesh{TransformFormat=MultiMesh.TransformFormatEnum.Transform3D,Mesh=OrchardTree.Apple("c01c19"),  // ↳ Rote Äpfel wie im Zielbild.
                UseColors=true,UseCustomData=true,InstanceCount=bough.Apples.Length};  // ↳ Farbe und Schwingdaten je Apfel.
            for(int k=0;k<bough.Apples.Length;k++){  // ↳ Jeder Apfel an seinem Stiel.
                var at=bough.Apples[k];  // ↳ Lage des Stielansatzes.
                bunch.SetInstanceTransform(k,at);  // ↳ Hängt den Apfel an den Stiel.
                bunch.SetInstanceColor(k,Colors.White);  // ↳ Neutrale Instanzfarbe.
                bunch.SetInstanceCustomData(k,new(.12f,Wind.Noise(91,k,7),at.Origin.Length()/8,0));  // ↳ Höhe, Zufall und Abstand vom Ast für das Pendeln.
            }  // ↳ Ende von Zählschleife
            Add(new MultiMeshInstance3D{Name="Äpfel",Multimesh=bunch},3);  // ↳ Alle Äpfel in einem Zeichenaufruf.
        }  // ↳ Ende von Zählschleife
    }  // ↳ Ende von Build

    void Dress(int next)  // ↳ Stellt Material und Sichtbarkeit auf die Jahreszeit um.
    {  // ↳ Beginn von Dress
        season=next;  // ↳ Merkt die gezeigte Jahreszeit.
        bool fruiting=next is 1 or 2;  // ↳ Äpfel hängen im Sommer und Herbst.
        foreach(var (part,kind,side) in parts){  // ↳ Alle Teile beider Zweige.
            int fruit=fruiting&&side==1?OrchardTree.FrameBough(false).Apples.Length:0;  // ↳ Fruchtlast biegt den Apfelzweig wie am Baum.
            part.Visible=kind switch{1=>next!=3,2=>next==0,3=>fruiting,_=>true};  // ↳ Winter ohne Laub, Blüte nur im Frühling.
            part.MaterialOverride=OrchardTree.FrameMaterial(kind switch{0=>-1,1=>next,2=>-2,_=>-3},kind is 1 or 3?fruit:0);  // ↳ Rinde, Laub der Jahreszeit, Blüte oder Frucht.
        }  // ↳ Ende von Schleife über parts
    }  // ↳ Ende von Dress

    internal void Follow(Camera3D eye,int next,float wanted,float dt)  // ↳ Führt die Zweige mit der Kamera und blendet sie ein oder aus.
    {  // ↳ Beginn von Follow
        if(!Enabled){Visible=false;return;}  // ↳ Ausgeschaltet bleibt nichts im Bild.
        if(parts.Count==0)Build();  // ↳ Netze erst beim ersten Bedarf erzeugen.
        if(next!=season)Dress(next);  // ↳ Jahreszeit wechselt Laub, Blüte und Äpfel.
        Reach=dt<=0?wanted:Mathf.Lerp(Reach,wanted,1-Exp(-3.5f*dt));  // ↳ Gleitet in etwa einer halben Sekunde, bei einem Kamerasprung sofort.
        if(Math.Abs(Reach-wanted)<.002f)Reach=wanted;  // ↳ Rastet am Ziel ein.
        Visible=Reach>.002f;  // ↳ Ganz zurückgezogen wird nichts gezeichnet.
        if(!Visible)return;  // ↳ Keine Lage für unsichtbare Zweige berechnen.
        var size=eye.GetViewport().GetVisibleRect().Size;  // ↳ Aktuelles Bildformat.
        float aspect=size.Y>0?size.X/size.Y:Wide;  // ↳ Ohne Fenster gilt 16:9.
        var view=eye.GlobalTransform;  // ↳ Lage der Kamera nach ihrer Bewegung in diesem Bild.
        for(int i=0;i<2;i++)sides[i].GlobalTransform=Pose(view,eye.Fov,aspect,i==0,Reach);  // ↳ Hängt beide Zweige an ihre Bildecke.
    }  // ↳ Ende von Follow

    // Lage eines Zweigs bei gegebener Kamera: Aufhängung knapp außerhalb der oberen Bildecke in fester Tiefe. Schmale
    // Bilder verkleinern den Zweig, damit die Bildmitte frei bleibt. Beim Zurückziehen wandert er schräg nach außen.
    internal static Transform3D Pose(Transform3D eye,float fov,float aspect,bool left,float reach)  // ↳ Rechnet die Lage eines Zweigs aus.
    {  // ↳ Beginn von Pose
        float high=Tan(Mathf.DegToRad(fov)*.5f);  // ↳ Halbe Bildhöhe je Meter Abstand.
        float size=Math.Clamp(aspect/Wide,.55f,1);  // ↳ Breitere Bilder behalten die Entwurfsgröße.
        float side=left?-1:1;  // ↳ Linke oder rechte Ecke.
        var corner=new V(side*high*aspect*Depth,high*Depth,-Depth);  // ↳ Bildecke in der Tiefe der Aufhängung.
        var hang=new V(side*.12f,.08f,0)*size;  // ↳ Aufhängung knapp außerhalb des Bildes.
        var away=new V(side*2.4f,1.5f,0)*(size*(1-reach));  // ↳ Zurückgezogen liegt der ganze Zweig außerhalb des Sichtfelds.
        var basis=eye.Basis.Orthonormalized()*new Basis(V.Right,Tilt)*Basis.FromScale(V.One*size);  // ↳ Zweigebene gegen die Bildebene geneigt.
        return new(basis,eye*(corner+hang+away));  // ↳ Von Kamerakoordinaten in die Welt.
    }  // ↳ Ende von Pose
}  // ↳ Ende von FoliageFrame

public partial class WorldView  // ↳ Verbindet den Laubrahmen mit Kamera und Grafikwahl.
{  // ↳ Beginn von WorldView
    readonly FoliageFrame frame=new();  // ↳ Die beiden Rahmenzweige vor der Kamera.
    internal FoliageFrame Frame=>frame;  // ↳ Für die Clientprobe.

    // Wie weit der Rahmen ins Bild reicht: voll in der üblichen Schrägsicht, ganz zurück beim Heranzoomen, dicht über
    // dem Boden, in der Draufsicht, in der weiten Übersicht, im Gang des Fachmarkts und bei Beet- oder Fassadenansicht.
    // Liest nur den Zustand der Kamera.
    internal float FrameReach(Valley v)  // ↳ Liefert den gewünschten Anteil zwischen 0 und 1.
    {  // ↳ Beginn von FrameReach
        if(closeBed!=0||facadeHeight>0)return 0;  // ↳ Beim Heranholen eines Beets oder einer Fassade bleibt die Sicht frei.
        var eye=Eye.GlobalPosition;  // ↳ Tatsächliche Kameraposition nach der Dachfreiheit.
        if(CentreView.InAisle(centre.ToLocal(eye),centre.ToLocal(Look)))return 0;  // ↳ Im Gang des Fachmarkts hängt kein Zweig.
        float ground=Math.Max(0,Landscape.Height(eye.X,eye.Z,v.S.Seed))+Rise(eye.X,eye.Z);  // ↳ Boden unter der Kamera wie im Kameraführer.
        float pitch=Asin(Math.Clamp(Eye.GlobalBasis.Z.Y,-1,1));  // ↳ Neigung nach unten aus der Blickrichtung.
        return Mathf.SmoothStep(7,10,radius)*(1-Mathf.SmoothStep(38,55,radius))*  // ↳ Nicht beim Heranzoomen und nicht in der weiten Übersicht.
            (1-Mathf.SmoothStep(1.12f,1.32f,pitch))*Mathf.SmoothStep(2.5f,4,eye.Y-ground);  // ↳ Nicht senkrecht von oben und nicht dicht über dem Boden.
    }  // ↳ Ende von FrameReach
}  // ↳ Ende von WorldView
