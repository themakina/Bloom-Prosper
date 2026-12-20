using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public static partial class Architecture  // ↳ Definiert die Klasse Architecture
{  // ↳ Beginn von Architecture
    static ArrayMesh? slider,indicator;  // ↳ Legt slider, indicator vom Typ ArrayMesh? an

    // Hinges are local to the ridge. The two equal-length levers fold in
    // the plane between the sash and the purlin, even on a rotated house.
    internal const float Bay=GlassWidth/8;  // ↳ Initialisiert Bay mit GlassWidth/8
    static readonly Vector3 Pivot=new(-2*Bay,GlassEave+GlassRise+.033f,0);  // ↳ Initialisiert Pivot mit eine neue Instanz mit (-2*Bay,GlassEave+GlassRise+.033f,0)
    static readonly Vector3 Lip=new(0,-GlassRise*.5f,GlassDepth*.25f);  // ↳ Initialisiert Lip mit eine neue Instanz mit (0,-GlassRise*.5f,GlassDepth*.25f)
    static ArrayMesh? sash,link,cassette;  // ↳ Flügel, Scherenarm und Kassette des Schattiergewebes.
    // Dachflügel und Schattiergewebe zeigen die Lüftung und die Bahn aus dem Spielstand (BP-045.06, BP-045.07).
    internal sealed class RoofVent  // ↳ Definiert die Klasse RoofVent
    {  // ↳ Beginn von RoofVent
        const float Length=.393f;  // ↳ Initialisiert Length mit .393f
        internal const float Lift=.59f;  // ↳ Größter Winkel des Flügels im Bogenmaß, wie bisher bei voller Öffnung.
        readonly MeshInstance3D window,lower,upper,cloth,roll;  // ↳ Flügel, beide Scherenarme, Gewebebahn und ihre Kassette.
        readonly Site site;  // ↳ Legt site vom Typ Site an
        public float Angle {get;private set;}  // ↳ Definiert die Eigenschaft Angle vom Typ float
        public int Quarters {get;private set;}  // ↳ Ausgezogene Viertel der Bahn im Bild.
        internal float ClothFront=>ClothEdge(Quarters);  // ↳ Vordere Kante der Bahn in Hauskoordinaten.
        internal bool ClothShown=>cloth.Visible;  // ↳ Für die Probe: Die Bahn hängt sichtbar unter dem Dach.
        internal bool ClothFitted=>roll.Visible;  // ↳ Für die Probe: Die Kassette zeigt das gekaufte Gewebe.
        internal float ClothBack=>cloth.Position.Z;  // ↳ Für die Probe: hintere Kante an der Rückwand.
        internal float ClothDepth=>cloth.Scale.Z;  // ↳ Für die Probe: Tiefe der sichtbaren Bahn.
        internal Vector3 Base=>Pivot+Lip+new Vector3(.364f,-.076f,0);  // ↳ Base liefert Pivot+Lip+new Vector3(.364f,-.076f,0)
        internal Vector3 Tip=>window.Transform*(Lip+new Vector3(.364f,-.021f,0));  // ↳ Tip liefert window.Transform*(Lip+new Vector3(.364f,-…
        internal Vector3 Elbow=>lower.Transform*(Vector3.Up*Length);  // ↳ Elbow liefert lower.Transform*(Vector3.Up*Length)
        internal Vector3 End=>upper.Transform*(Vector3.Up*Length);  // ↳ End liefert upper.Transform*(Vector3.Up*Length)
        public RoofVent(Node3D model,Site glass,Valley v){  // ↳ Initialisiert eine Instanz von RoofVent
            site=glass;  // ↳ Setzt site auf glass
            if(sash==null){  // ↳ Führt den Zweig aus, wenn sash==null
                var leaf=new Builder();  // ↳ Initialisiert leaf mit ein neues Objekt vom Typ Builder
                leaf.RoofWindow();  // ↳ Ruft leaf.RoofWindow auf
                sash=leaf.Finish();  // ↳ Setzt sash auf leaf.Finish()
                var arm=new Builder();  // ↳ Initialisiert arm mit ein neues Objekt vom Typ Builder
                arm.Scissor(Length);  // ↳ Ruft arm.Scissor mit Length auf
                link=arm.Finish();  // ↳ Setzt link auf arm.Finish()
                var box=new Builder();  // ↳ Kassette des Gewebes.
                box.ClothCassette();  // ↳ Baut die Kassette einmal.
                cassette=box.Finish();  // ↳ Gemeinsames Netz für alle Gewächshäuser.
            }  // ↳ Ende von Bedingung sash==null
            window=new(){Name="Dachflügel",Mesh=sash,Position=Pivot};  // ↳ Setzt window auf eine neue Instanz mit ()
            lower=new(){Name="Unterarm",Mesh=link};  // ↳ Setzt lower auf eine neue Instanz mit ()
            upper=new(){Name="Oberarm",Mesh=link};  // ↳ Setzt upper auf eine neue Instanz mit ()
            // Die Bahn wirft keinen eigenen Schatten: Das Gewebe lässt die Hälfte des Lichts durch, das rechnet der Kern.
            cloth=new(){Name="Schattiergewebe",Mesh=Screen(),Visible=false,CastShadow=GeometryInstance3D.ShadowCastingSetting.Off};  // ↳ Eingezogen unsichtbar.
            roll=new(){Name="Gewebekassette",Mesh=cassette,Visible=false,Position=new(0,ClothHeight+.03f,ClothStart)};  // ↳ Erst nach dem Kauf sichtbar.
            model.AddChild(window);model.AddChild(lower);model.AddChild(upper);model.AddChild(cloth);model.AddChild(roll);  // ↳ Hängt Flügel, Arme, Bahn und Kassette ins Haus.
            Update(v,true);  // ↳ Ruft Update auf
        }  // ↳ Ende von RoofVent
        // Winkel des Flügels zur Öffnung aus dem Spielstand: 0 zu, 1 ganz offen.
        internal static float Opening(float share)=>Lift*Mathf.Clamp(share,0,1);  // ↳ Begrenzt fremde Werte auf den Hub der Schere.
        internal const float ClothHeight=GlassEave-.11f,ClothStart=-GlassDepth*.5f+.08f;  // ↳ Bahn knapp unter der Traufe, Kassette an der Rückwand.
        // Vordere Kante der Bahn: q Viertel decken die Reihen ab der Rückwand wie GlassRow im Kern.
        internal static float ClothEdge(int quarters)=>-.88f+1.76f*Math.Clamp(quarters,0,GlassRoom.Quarters)/GlassRoom.Quarters;  // ↳ Beettiefe 1,76 m um die Hausmitte.

        public void Update(Valley v,bool init=false){  // ↳ Folgt Lüftung und Gewebe aus dem Spielstand.
            float next=Opening(v.GlassOpening(site.Id));  // ↳ Hand ganz offen oder zu, der Öffner nach dem Tagesverlauf.
            int shade=v.GlassShade(site.Id);  // ↳ Ausgezogene Viertel in dieser Minute.
            bool fitted=v.GlassOf(site.Id)?.Cloth>0;  // ↳ Gewebe gekauft.
            if(roll.Visible!=fitted)roll.Visible=fitted;  // ↳ Kassette erst nach dem Einbau.
            if(init||!Mathf.IsEqualApprox(next,Angle))Pose(next);  // ↳ Bewegt Flügel und Schere nur bei einer Änderung.
            if(init||shade!=Quarters)Cover(shade);  // ↳ Zieht die Bahn nur bei einer Änderung neu.
        }  // ↳ Ende von Update
        internal void Pose(float angle){  // ↳ Definiert die Aktion Pose
            Angle=angle;  // ↳ Setzt Angle auf angle
            window.Rotation=new(-angle,0,0);  // ↳ Setzt window.Rotation auf eine neue Instanz mit (-angle,0,0)
            var delta=Tip-Base;  // ↳ Initialisiert delta mit Tip-Base
            var fold=Base+delta*.5f-Vector3.Right*Mathf.Sqrt(Length*Length-delta.LengthSquared()*.25f);  // ↳ Initialisiert fold mit Base+delta*.5f-Vector3.Right*Mathf.Sqrt…
            lower.Transform=new(new Basis(new Quaternion(Vector3.Up,(fold-Base).Normalized())),Base);  // ↳ Setzt lower.Transform auf eine neue Instanz mit (new Basis(new Quaternion(Vector3.Up,…
            upper.Transform=new(new Basis(new Quaternion(Vector3.Up,(Tip-fold).Normalized())),fold);  // ↳ Setzt upper.Transform auf eine neue Instanz mit (new Basis(new Quaternion(Vector3.Up,…
        }  // ↳ Ende von Pose
        // Die Bahn läuft waagerecht unter der Traufe von der Rückwand bis über die letzte überspannte Reihe.
        internal void Cover(int quarters){  // ↳ Stellt die Bahn auf q Viertel.
            Quarters=Math.Clamp(quarters,0,GlassRoom.Quarters);  // ↳ Nur gültige Viertel.
            cloth.Visible=Quarters>0;  // ↳ Eingezogen liegt das Gewebe in der Kassette.
            cloth.Position=new(0,ClothHeight,ClothStart);  // ↳ Knapp unter der Traufe, über jeder Kultur.
            cloth.Scale=new(1,1,Quarters>0?ClothFront-ClothStart:.001f);  // ↳ Tiefe der ausgezogenen Bahn, eingezogen fast null.
        }  // ↳ Ende von Cover
        static ArrayMesh? screen;  // ↳ Eine Bahn für alle Gewächshäuser.
        // Waagerechte Fläche über die Innenbreite, Tiefe 1 entlang +Z. Das Gewebe ist grün, halb durchsichtig und
        // wird vor dem Dachglas gezeichnet, damit die Scheiben darüber liegen.
        static ArrayMesh Screen(){  // ↳ Baut die Bahn einmal.
            if(screen!=null)return screen;  // ↳ Schon gebaut.
            float a=GlassWidth*.5f-.1f;  // ↳ Halbe Breite innen zwischen den Seitenwänden.
            var st=new SurfaceTool();st.Begin(Mesh.PrimitiveType.Triangles);  // ↳ Zwei Dreiecke.
            void Corner(float x,float z){st.SetNormal(Vector3.Up);st.SetUV(new(x,z));st.AddVertex(new(x,0,z));}  // ↳ Eckpunkt mit Normale nach oben.
            Corner(-a,0);Corner(a,0);Corner(a,1);Corner(-a,0);Corner(a,1);Corner(-a,1);  // ↳ Rechteck aus zwei Dreiecken.
            st.SetMaterial(new StandardMaterial3D{ResourceName="Schattiergewebe",AlbedoColor=new Color("567a5e",.62f),Roughness=.93f,  // ↳ Mattes grünes Gewebe.
                Transparency=BaseMaterial3D.TransparencyEnum.Alpha,CullMode=BaseMaterial3D.CullModeEnum.Disabled,RenderPriority=-1});  // ↳ Beidseitig, vor dem Glas gezeichnet.
            return screen=st.Commit();  // ↳ Gemeinsames Netz.
        }  // ↳ Ende von Screen
    }  // ↳ Ende von RoofVent

    static void SlidingDoor(Node3D model)  // ↳ Definiert die Aktion SlidingDoor
    {  // ↳ Beginn von SlidingDoor
        if(slider==null){  // ↳ Führt den Zweig aus, wenn slider==null
            var b=new Builder();  // ↳ Initialisiert b mit ein neues Objekt vom Typ Builder
            b.GlassLeaf();  // ↳ Ruft b.GlassLeaf auf
            slider=b.Finish();  // ↳ Setzt slider auf b.Finish()
        }  // ↳ Ende von Bedingung slider==null
        model.AddChild(new MeshInstance3D{Name="Schiebetür",Mesh=slider,Position=new(0,0,1.942f)});  // ↳ Hängt new MeshInstance3D{Name… in den Szenenbaum ein
    }  // ↳ Ende von SlidingDoor

    // Both trays use the same local soil and plant coordinates. Only the outdoor
    // frame extends down to the meadow, the glasshouse already has a raised floor.
    internal const float FieldLift=.26f, GlassLift=.28f, BoardTop=.118f;  // ↳ Legt FieldLift, GlassLift, BoardTop vom Typ float an
    internal static float BedLift(Site site)=>site.Kind=="glass"?GlassLift:site.Raised?FieldLift:0;  // ↳ BedLift liefert je nach site.Kind=="glass" entweder GlassLift oder site.Raised?Field…

    // The edging follows a continuous cultivated strip. Each bit
    // represents one metre, so staggered neighbours also leave their common
    // edge open. The greenhouse contains a separate tray on its raised floor.
    static readonly Dictionary<(int Edges,int Grain,bool Raised),ArrayMesh> edging=[];  // ↳ Initialisiert edging mit []
    internal static int BedEdges(Site bed,Dictionary<Cell,Site> map)  // ↳ Definiert BedEdges mit Rückgabetyp int
    {  // ↳ Beginn von BedEdges
        if(bed.Kind=="glass")return 255;  // ↳ Liefert 255, falls bed.Kind=="glass"
        int mask=0;  // ↳ Initialisiert mask mit 0
        for(int side=0;side<4;side++)for(int half=0;half<2;half++){  // ↳ Wiederholt den Schritt, solange side<4
            int dx=2*half-1,dz=3;  // ↳ Legt dx, dz vom Typ int an
            for(int i=0;i<((side-bed.Dir)&3);i++)(dx,dz)=(dz,-dx);  // ↳ Wiederholt den Schritt, solange i<((side-bed.Dir)&3)
            var outside=bed.At.Offset((dx+1)/2,(dz+1)/2);  // ↳ Initialisiert outside mit bed.At.Offset((dx+1)/2,(dz+1)/2)
            if(map.GetValueOrDefault(outside) is not {Kind:"bed",Form:null} other||other.Raised!=bed.Raised)mask|=1<<(side*2+half);  // ↳ Aktualisiert mask über |= mit 1<<(side*2+half), falls map.GetValueOrDefault(outside) is not…
        }  // ↳ Ende von Zählschleife
        return mask;  // ↳ Liefert mask
    }  // ↳ Ende von BedEdges
    internal static void EdgeBoards(Node3D bed,int mask,int variant,bool raised){  // ↳ Definiert die Aktion EdgeBoards
        if(mask==0)return;  // ↳ Beendet den Aufruf, falls mask==0
        var key=(mask,variant,raised);  // ↳ Initialisiert key mit (mask,variant,raised)
        if(!edging.TryGetValue(key,out var mesh)){  // ↳ Führt den Zweig aus, wenn !edging.TryGetValue(key,out var mesh)
            var b=new Builder(317+variant*269);  // ↳ Initialisiert b mit ein neues Objekt vom Typ Builder
            b.BedBoards(mask,raised?FieldLift:0);  // ↳ Ruft b.BedBoards auf
            edging[key]=mesh=b.Finish();  // ↳ Setzt edging[key] auf mesh=b.Finish()
        }  // ↳ Ende von Bedingung !edging.TryGetValue(key,out var…
        bed.AddChild(new MeshInstance3D{Mesh=mesh,Name="Beetrand"});  // ↳ Hängt new MeshInstance3D{Mesh=mesh… in den Szenenbaum ein
    }  // ↳ Ende von EdgeBoards

    sealed partial class Builder  // ↳ Definiert die Klasse Builder
    {  // ↳ Beginn von Builder
        public void BedBoards(int mask,float lift){  // ↳ Definiert die Aktion BedBoards
            for(int side=0;side<4;side++){  // ↳ Wiederholt den Schritt, solange side<4
                int flags=(mask>>(side*2))&3;  // ↳ Initialisiert flags mit (mask>>(side*2))&3
                if(flags==0)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls flags==0
                Face(0,0,side);  // ↳ Ruft Face auf
                bool cornerA=(mask&(2<<(((side+3)&3)*2)))!=0;  // ↳ Initialisiert cornerA mit (mask&(2<<(((side+3)&3)*2)))!=0
                bool cornerB=(mask&(1<<(((side+1)&3)*2)))!=0;  // ↳ Initialisiert cornerB mit (mask&(1<<(((side+1)&3)*2)))!=0
                float a=(flags&1)==0?0:cornerA?-.954f:-.999f;  // ↳ Initialisiert a mit je nach (flags&1)==0 entweder 0 oder cornerA?-.954f:-…
                float b=(flags&2)==0?0:cornerB?.954f:.999f;  // ↳ Initialisiert b mit je nach (flags&2)==0 entweder 0 oder cornerB?.954f:…
                var board=Vary(new("9f7652"),.174f);  // ↳ Initialisiert board mit Vary(new("9f7652"),.174f)
                float mid=(a+b)*.5f,h=Rand(.111f,.12f);  // ↳ Legt mid, h vom Typ float an
                // Recessed joints, darker wood at the soil line and continuous
                // corner posts. Keep all courses in the same cached mesh.
                if(lift>0){  // ↳ Führt den Zweig aus, wenn lift>0
                    float course=lift*.5f;  // ↳ Initialisiert course mit lift*.5f
                    for(int row=0;row<2;row++){  // ↳ Wiederholt den Schritt, solange row<2
                        float seam=-.044f-row*course;  // ↳ Initialisiert seam mit -.044f-row*course
                        Box(mid,seam-course*.5f,.973f,b-a,course,.042f,Tone(board,row==0?.93f:.77f));  // ↳ Ruft Box auf
                        Box(mid,seam,.995f,b-a,.009f,.003f,Tone(board,.48f));  // ↳ Ruft Box auf
                    }  // ↳ Ende von Zählschleife
                    Box(mid,-lift+.015f,.995f,b-a,.048f,.003f,Tone(board,.51f));  // ↳ Ruft Box auf
                }  // ↳ Ende von Bedingung lift>0
                Box(mid,(h-.044f)*.5f,.973f,b-a,h+.044f,.044f,board);  // ↳ Ruft Box auf
                Box(mid,h+.003f,.973f,b-a,.008f,.034f,Tone(board,1.18f));  // ↳ Ruft Box auf
                Box(mid,.021f,.996f,b-a,.042f,.002f,Tone(board,.64f));  // ↳ Ruft Box auf
                foreach(float x in new[]{a+.069f,b-.069f}){  // ↳ Verarbeitet jedes x aus new[]{a+.069f,b-.069f}
                    foreach(float y in new[]{.042f,.089f}){  // ↳ Verarbeitet jedes y aus new[]{.042f,.089f}
                        var pin=new Vector3(x,y,.994f);  // ↳ Initialisiert pin mit ein neues Objekt vom Typ Vector3
                        Turn(pin,pin+Z*.0035f,.0062f,.0057f,zinc,Coat.Iron,7);  // ↳ Ruft Turn auf
                    }  // ↳ Ende von Schleife über new[]{.042f,.089f}
                    float peg=x<a+.12f?a+.036f:b-.036f;  // ↳ Initialisiert peg mit je nach x<a+.12f entweder a+.036f oder b-.036f
                    float high=Rand(.143f,.196f);  // ↳ Initialisiert high mit Rand(.143f,.196f)
                    if(lift>0){  // ↳ Führt den Zweig aus, wenn lift>0
                        Box(peg,(h-lift)*.5f,.983f,.058f,h+lift+.018f,.033f,Tone(board,.83f));  // ↳ Ruft Box auf
                        var bolt=new Vector3(peg,-.114f,.998f);  // ↳ Initialisiert bolt mit ein neues Objekt vom Typ Vector3
                        Turn(bolt,bolt+Z*.002f,.009f,.008f,zinc,Coat.Iron,7);  // ↳ Ruft Turn auf
                    }  // ↳ Ende von Bedingung lift>0
                    Box(peg,(high-.035f)*.5f,.924f,.048f,high+.035f,.055f,Tone(board,.84f),Coat.Timber);  // ↳ Ruft Box auf
                    Box(peg,high,.924f,.041f,.005f,.048f,Tone(board,1.08f));  // ↳ Ruft Box auf
                }  // ↳ Ende von Schleife über new[]{a+.069f,b-.069f}
                if(cornerB&&(flags&2)!=0)  // ↳ Ruft Box auf, falls cornerB&&(flags&2)!=0
                    Box(.974f,.047f-lift*.5f,.974f,.042f,.19f+lift,.042f,Tone(board,.73f));  // ↳ Ruft Box auf
            }  // ↳ Ende von Zählschleife
            Face();  // ↳ Ruft Face auf
        }  // ↳ Ende von BedBoards
    }  // ↳ Ende von Builder
    static readonly Vector3 WellTube=new(-.207f,.538f,-.322f);  // ↳ Initialisiert WellTube mit eine neue Instanz mit (-.207f,.538f,-.322f)
    static void SightGauge(Node3D model,bool well)  // ↳ Definiert die Aktion SightGauge
    {  // ↳ Beginn von SightGauge
        if(indicator==null){  // ↳ Führt den Zweig aus, wenn indicator==null
            var b=new Builder();  // ↳ Initialisiert b mit ein neues Objekt vom Typ Builder
            b.FloatLevel();  // ↳ Ruft b.FloatLevel auf
            indicator=b.Finish();  // ↳ Setzt indicator auf b.Finish()
        }  // ↳ Ende von Bedingung indicator==null
        model.AddChild(new MeshInstance3D{Name="Pegel",Mesh=indicator,Position=well?WellTube:new(-.605f,.484f,.451f)});  // ↳ Hängt new MeshInstance3D{Name="Pegel"… in den Szenenbaum ein
    }  // ↳ Ende von SightGauge

    internal static Vector3 Outlet(int sign)=>new(sign*(GlassWidth*.5f+.036f),.154f,  // ↳ Outlet liefert eine neue Instanz mit (sign*(GlassWidth*.5f+.036f),.154f, sign*…
        sign*(GlassDepth*.5f+.064f));  // ↳ Übergibt sign*(GlassDepth*.5f+.064f)

    sealed partial class Builder  // ↳ Definiert die Klasse Builder
    {  // ↳ Beginn von Builder
        void GlassDrain(int side,Color frame)  // ↳ Definiert die Aktion GlassDrain
        {  // ↳ Beginn von GlassDrain
            // The sliding rail runs under the front channel. Brackets occupy
            // the remaining bays so that the door has a clear opening.
            const float a=GlassWidth*.5f;  // ↳ Initialisiert a mit GlassWidth*.5f
            var nozzle=Outlet(side);  // ↳ Initialisiert nozzle mit Outlet(side)
            var centre=new Vector3(0,GlassEave+.048f,nozzle.Z);  // ↳ Initialisiert centre mit ein neues Objekt vom Typ Vector3
            var rail=centre-X*a;  // ↳ Initialisiert rail mit centre-X*a
            Vector3 Arc(int j)=>Z*(.045f*side*Mathf.Cos(j*Mathf.Pi/8))-Y*(.041f*Mathf.Sin(j*Mathf.Pi/8));  // ↳ Definiert die lokale Funktion Arc
            for(int j=0;j<8;j++){  // ↳ Wiederholt den Schritt, solange j<8
                var p=rail+Arc(j);  // ↳ Initialisiert p mit rail+Arc(j)
                var q=rail+Arc(j+1);  // ↳ Initialisiert q mit rail+Arc(j+1)
                var n=Arc(j)+Arc(j+1);  // ↳ Initialisiert n mit Arc(j)+Arc(j+1)
                Panel(Coat.Iron,aluminium,n,p,q,q+X*GlassWidth,p+X*GlassWidth);  // ↳ Ruft Panel auf
                var lip=n.Normalized()*.0025f;  // ↳ Initialisiert lip mit n.Normalized()*.0025f
                Panel(Coat.Iron,zinc,-n,p-lip,q-lip,q+X*GlassWidth-lip,p+X*GlassWidth-lip);  // ↳ Ruft Panel auf
            }  // ↳ Ende von Zählschleife
            foreach(int i in new[]{0,8})Turn(rail+Arc(i),rail+Arc(i)+X*GlassWidth,.006f,.006f,zinc,Coat.Iron,6);  // ↳ Verarbeitet jedes i aus new[]{0,8}
            for(int j=-4;j<=4;j++){  // ↳ Wiederholt den Schritt, solange j<=4
                float x=j*Bay;  // ↳ Initialisiert x mit j*Bay
                if(side>0&&x> -1.68f&&x<.58f)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls side>0&&x> -1.68f&&x<.58f
                Beam(new(x,GlassEave-.062f,side*GlassDepth*.5f),centre+X*x-Y*.047f,.023f,.02f,frame,Coat.Iron);  // ↳ Ruft Beam auf
            }  // ↳ Ende von Zählschleife
            var spout=centre+X*(side*(a-.055f));  // ↳ Initialisiert spout mit centre+X*(side*(a-.055f))
            var bottom=spout with {Y=.244f};  // ↳ Initialisiert bottom mit eine Kopie von spout mit angepassten Werten
            Turn(spout-Y*.028f,spout-Y*.141f,.056f,.036f,frame);  // ↳ Ruft Turn auf
            Turn(spout-Y*.137f,bottom,.036f,.036f,frame,Coat.Iron,12,false);  // ↳ Ruft Turn auf
            var bend=nozzle-X*side*.043f;  // ↳ Initialisiert bend mit nozzle-X*side*.043f
            Turn(bottom,bend,.036f,.037f,frame,Coat.Iron,12,false);  // ↳ Ruft Turn auf
            Turn(bend,nozzle,.037f,.037f,frame,Coat.Iron,12,false);  // ↳ Ruft Turn auf
            Turn(nozzle-X*(side*.026f),nozzle,.041f,.042f,zinc,Coat.Iron,12,false);  // ↳ Ruft Turn auf
            Turn(nozzle-X*(side*.014f),nozzle-X*(side*.012f),.034f,.035f,shadow);  // ↳ Ruft Turn auf
            foreach(float y in new[]{.38f,1.21f,1.93f}){  // ↳ Verarbeitet jedes y aus new[]{.38f,1.21f,1.93f}
                Turn(bottom with{Y=y},bottom with{Y=y+.029f},.042f,.042f,aluminium);  // ↳ Ruft Turn auf
                Box(bottom.X,y+.013f,nozzle.Z-.042f*side,.027f,.034f,.071f,frame,Coat.Iron);  // ↳ Ruft Box auf
            }  // ↳ Ende von Schleife über new[]{.38f,1.21f,1.93f}
        }  // ↳ Ende von GlassDrain
        void RidgeCover(){  // ↳ Definiert die Aktion RidgeCover
            var ridge=Y*(GlassEave+GlassRise+.059f);  // ↳ Initialisiert ridge mit Y*(GlassEave+GlassRise+.059f)
            float a=GlassWidth*.5f;  // ↳ Initialisiert a mit GlassWidth*.5f
            for(int side=-1;side<=1;side+=2){  // ↳ Wiederholt den Schritt, solange side<=1
                var edge=ridge+Z*(side*.142f)-Y*.066f;  // ↳ Initialisiert edge mit ridge+Z*(side*.142f)-Y*.066f
                Panel(Coat.Iron,aluminium,Y,ridge-X*a,ridge+X*a,edge+X*a,edge-X*a);  // ↳ Ruft Panel auf
                Turn(edge-X*a,edge+X*a,.012f,.012f,zinc,Coat.Iron,6);  // ↳ Ruft Turn auf
            }  // ↳ Ende von Zählschleife
            for(int i=-4;i<=4;i++){  // ↳ Wiederholt den Schritt, solange i<=4
                var p=ridge+X*(i*Bay);  // ↳ Initialisiert p mit ridge+X*(i*Bay)
                Turn(p,p+Y*.018f,.016f,.013f,zinc,Coat.Iron,6);  // ↳ Ruft Turn auf
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von RidgeCover

        public void RoofWindow(){  // ↳ Definiert die Aktion RoofWindow
            var frame=new Color("54796c");  // ↳ Initialisiert frame mit ein neues Objekt vom Typ Color
            var right=X*(Bay-.025f);  // ↳ Initialisiert right mit X*(Bay-.025f)
            Panel(Coat.Glass,new("9fcacc"),Y,-right+Lip,right+Lip,right,-right);  // ↳ Ruft Panel auf
            foreach(int side in new[]{-1,1}){  // ↳ Verarbeitet jedes side aus new[]{-1,1}
                var start=side*right;  // ↳ Initialisiert start mit side*right
                Beam(start,start+Lip,.044f,.054f,frame,Coat.Iron);  // ↳ Ruft Beam auf
                Turn(start*.56f-X*.084f,start*.56f+X*.084f,.036f,.036f,brass);  // ↳ Ruft Turn auf
            }  // ↳ Ende von Schleife über new[]{-1,1}
            Beam(Lip-right,Lip+right,.052f,.055f,frame,Coat.Iron);  // ↳ Ruft Beam auf
            Beam(-right,right,.047f,.045f,frame,Coat.Iron);  // ↳ Ruft Beam auf
            Beam(Vector3.Zero,Lip,.029f,.042f,frame,Coat.Iron);  // ↳ Ruft Beam auf
            Box(.364f,Lip.Y-.017f,Lip.Z,.056f,.056f,.047f,aluminium,Coat.Iron);  // ↳ Ruft Box auf
        }  // ↳ Ende von RoofWindow
        // Aluminiumkassette, in die sich das Schattiergewebe an der Rückwand aufrollt, mit Haltern an beiden Seitenwänden.
        public void ClothCassette(){  // ↳ Kassette für Schattiergewebe.
            float a=GlassWidth*.5f-.1f;  // ↳ Halbe Breite innen.
            Box(0,0,0,2*a,.06f,.07f,aluminium,Coat.Iron);  // ↳ Kasten über die ganze Breite.
            Box(0,-.033f,.03f,2*a,.008f,.012f,new("4f7058"),Coat.Iron);  // ↳ Grüner Saum des aufgerollten Gewebes am Schlitz.
            foreach(int side in new[]{-1,1})Box(side*(a+.035f),.02f,-.02f,.07f,.1f,.04f,zinc,Coat.Iron);  // ↳ Halter an den Seitenwänden.
        }  // ↳ Ende von ClothCassette
        public void Scissor(float length){  // ↳ Definiert die Aktion Scissor
            Beam(Vector3.Zero,Y*length,.024f,.017f,aluminium,Coat.Iron);  // ↳ Ruft Beam auf
            Turn(-Z*.019f,Z*.019f,.021f,.021f,brass,Coat.Iron,8);  // ↳ Ruft Turn auf
        }  // ↳ Ende von Scissor
        public void FloatLevel(){  // ↳ Definiert die Aktion FloatLevel
            Turn(Vector3.Zero,Y*.88f,.015f,.015f,new("4193a0"),Coat.Stoneware,12);  // ↳ Ruft Turn auf
        }  // ↳ Ende von FloatLevel

        public void GlassLeaf(){  // ↳ Definiert die Aktion GlassLeaf
            var colour=new Color("49685f");  // ↳ Initialisiert colour mit ein neues Objekt vom Typ Color
            for(int side=-1;side<=1;side+=2){  // ↳ Wiederholt den Schritt, solange side<=1
                Box(.499f*side,1.207f,0,.061f,1.789f,.047f,colour,Coat.Iron);  // ↳ Ruft Box auf
                Box(0,1.207f+.863f*side,0,.962f,.063f,.045f,colour,Coat.Iron);  // ↳ Ruft Box auf
                Box(.391f*side,2.097f,0,.055f,.075f,.024f,zinc,Coat.Iron);  // ↳ Ruft Box auf
                Turn(new(.391f*side,2.126f,0),new(.391f*side,2.126f,.018f),.028f,.028f,iron,Coat.Iron,12);  // ↳ Ruft Turn auf
                Turn(new(.391f*side,2.126f,.018f),new(.391f*side,2.126f,.024f),.01f,.01f,brass,Coat.Iron,8);  // ↳ Ruft Turn auf
                Turn(new(.494f,1.143f+side*.119f,.018f),new(.494f,1.143f+side*.119f,.046f),.012f,.012f,brass);  // ↳ Ruft Turn auf
            }  // ↳ Ende von Zählschleife
            Turn(new(.494f,1.018f,.046f),new(.494f,1.268f,.046f),.01f,.01f,brass);  // ↳ Ruft Turn auf
            for(int r=0;r<8;r++)Box(0,.395f+r*.043f,.003f,.959f,.04f,.022f,Vary(colour),Coat.Iron);  // ↳ Wiederholt den Schritt, solange r<8
            Box(0,.735f,0,.961f,.043f,.045f,colour,Coat.Iron);  // ↳ Ruft Box auf
            Panel(Coat.Glass,new("9fcacc"),Z,new(-.48f,.751f,0),new(.48f,.751f,0),new(.48f,2.05f,0),new(-.48f,2.05f,0));  // ↳ Ruft Panel auf
        }  // ↳ Ende von GlassLeaf

        // A wound flexible hose, stand, couplings and a marked bypass tube.
        public void HoseReel()  // ↳ Definiert die Aktion HoseReel
        {  // ↳ Beginn von HoseReel
            var enamel=new Color("38615b");  // ↳ Initialisiert enamel mit ein neues Objekt vom Typ Color
            var rubber=new Color("384943");  // ↳ Initialisiert rubber mit ein neues Objekt vom Typ Color
            var hub=new Vector3(.482f,.435f,.51f);  // ↳ Initialisiert hub mit ein neues Objekt vom Typ Vector3
            foreach(float side in new[]{-1f,1f}){  // ↳ Verarbeitet jedes side aus new[]{-1f,1f}
                var bearing=hub+Z*(side*.146f);  // ↳ Initialisiert bearing mit hub+Z*(side*.146f)
                foreach(float s in new[]{-1f,1f}){  // ↳ Verarbeitet jedes s aus new[]{-1f,1f}
                    var foot=bearing-Y*.292f+X*(s*.165f);  // ↳ Initialisiert foot mit bearing-Y*.292f+X*(s*.165f)
                    Turn(foot,bearing,.016f,.017f,iron);  // ↳ Ruft Turn auf
                    Turn(foot-Z*.047f,foot+Z*.047f,.022f,.022f,rubber);  // ↳ Ruft Turn auf
                }  // ↳ Ende von Schleife über new[]{-1f,1f}
                var disk=hub+Z*(side*.104f);  // ↳ Initialisiert disk mit hub+Z*(side*.104f)
                Turn(disk-Z*.012f,disk+Z*.012f,.247f,.247f,enamel,Coat.Iron,28);  // ↳ Ruft Turn auf
                Turn(disk+Z*(side*.012f),disk+Z*(side*.019f),.181f,.167f,iron,Coat.Iron,22);  // ↳ Ruft Turn auf
                for(int j=0;j<7;j++){  // ↳ Wiederholt den Schritt, solange j<7
                    float a=j*Mathf.Tau/7;  // ↳ Initialisiert a mit j*Mathf.Tau/7
                    var ray=new Vector3(Mathf.Cos(a),Mathf.Sin(a),0);  // ↳ Initialisiert ray mit ein neues Objekt vom Typ Vector3
                    var p=disk+Z*(side*.019f);  // ↳ Initialisiert p mit disk+Z*(side*.019f)
                    Turn(p+ray*.039f,p+ray*.205f,.016f,.007f,brass,Coat.Iron,7,false);  // ↳ Ruft Turn auf
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Schleife über new[]{-1f,1f}
            Turn(hub-Z*.182f,hub+Z*.181f,.038f,.038f,iron);  // ↳ Ruft Turn auf
            Turn(hub+Z*.18f,hub+Z*.18f+Y*.117f,.015f,.013f,brass);  // ↳ Ruft Turn auf
            Turn(hub+Z*.18f+Y*.117f,hub+Z*.294f+Y*.117f,.022f,.022f,rubber);  // ↳ Ruft Turn auf
            var hose=new Color("b8903e");  // ↳ Initialisiert hose mit ein neues Objekt vom Typ Color
            Vector3 Coil(float t)=>hub+new Vector3(-Mathf.Sin(t),Mathf.Cos(t),0)*.208f+Z*(.081f-.027f*t/Mathf.Tau);  // ↳ Definiert die lokale Funktion Coil
            var last=Coil(0);  // ↳ Initialisiert last mit Coil(0)
            for(int i=1;i<=144;i++){  // ↳ Wiederholt den Schritt, solange i<=144
                var next=Coil(i*Mathf.Tau/24);  // ↳ Initialisiert next mit Coil(i*Mathf.Tau/24)
                Turn(last,next,.013f,.013f,hose,Coat.Stoneware,7,false);  // ↳ Ruft Turn auf
                last=next;  // ↳ Setzt last auf next
            }  // ↳ Ende von Zählschleife
            foreach(var p in new Vector3[]{new(.294f,.622f,.395f),new(.178f,.553f,.449f),new(.12f,.411f,.57f),  // ↳ Verarbeitet jedes p aus new Vector3[]{new(.294f,.622f,.395f),new(…
                new(.094f,.248f,.633f),new(-.024f,.165f,.682f),new(-.177f,.151f,.68f),new(-.298f,.212f,.68f),new(-.33f,.333f,.68f)}){  // ↳ Ergänzt die Deklaration von Schleife über new Vector3[]{new(.294f,…
                Turn(last,p,.014f,.014f,hose,Coat.Stoneware,9);  // ↳ Ruft Turn auf
                last=p;  // ↳ Setzt last auf p
            }  // ↳ Ende von Schleife über new Vector3[]{new(.294f,…
            Turn(last,new(-.33f,.403f,.68f),.026f,.028f,brass,Coat.Iron,12);  // ↳ Ruft Turn auf
            Box(-.605f,.922f,.415f,.109f,.964f,.023f,chalk,Coat.Iron);  // ↳ Ruft Box auf
            for(int i=0;i<=12;i++)  // ↳ Wiederholt den Schritt, solange i<=12
                Box(-.572f,.484f+.88f*i/12,.43f,i%2==0?.041f:.024f,.005f,.003f,iron,Coat.Iron);  // ↳ Ruft Box auf
            foreach(float y in new[]{.462f,1.39f}){  // ↳ Verarbeitet jedes y aus new[]{.462f,1.39f}
                Turn(new(-.605f,y,.18f),new(-.605f,y,.453f),.022f,.022f,brass);  // ↳ Ruft Turn auf
                Turn(new(-.605f,y-.024f,.451f),new(-.605f,y+.024f,.451f),.026f,.026f,brass);  // ↳ Ruft Turn auf
            }  // ↳ Ende von Schleife über new[]{.462f,1.39f}
            Turn(new(-.605f,.484f,.451f),new(-.605f,1.366f,.451f),.021f,.021f,reflect,Coat.Glass,12,false);  // ↳ Ruft Turn auf
        }  // ↳ Ende von HoseReel
    }  // ↳ Ende von Builder
}  // ↳ Ende von Architecture

public partial class WorldView  // ↳ Definiert die Klasse WorldView
{  // ↳ Beginn von WorldView
    readonly Dictionary<int,(MeshInstance3D Door,Architecture.RoofVent Vent)> panes=[];  // ↳ Initialisiert panes mit []
    MeshInstance3D? gauge,wellGauge;  // ↳ Legt gauge, wellGauge vom Typ MeshInstance3D? an
    internal float WellHeight=>wellGauge is {Visible:true}?wellGauge.Scale.Y:0;  // ↳ WellHeight liefert je nach wellGauge is… entweder wellGauge.Scale.Y oder 0
    internal float WaterHeight=>gauge is {Visible:true}?gauge.Scale.Y:0;  // ↳ WaterHeight liefert je nach gauge is {Visible:true} entweder gauge.Scale.Y oder 0
    internal float Slide(int id)=>-panes[id].Door.Position.X;  // ↳ Slide liefert -panes[id].Door.Position.X
    internal Architecture.RoofVent Vent(int id)=>panes[id].Vent;  // ↳ Vent liefert panes[id].Vent

    void GardenHardware(Valley v,float dt,bool paused)  // ↳ Definiert die Aktion GardenHardware
    {  // ↳ Beginn von GardenHardware
        static void Level(MeshInstance3D? tube,float fraction){  // ↳ Definiert die lokale Funktion Level
            if(tube==null)return;  // ↳ Beendet den Aufruf, falls tube==null
            tube.Visible=fraction>.0001f;  // ↳ Setzt tube.Visible auf fraction>.0001f
            if(tube.Visible)tube.Scale=new(1,Math.Min(1,fraction),1);  // ↳ Setzt tube.Scale auf eine neue Instanz mit (1,Math.Min(1,fraction),1), falls tube.Visible
        }  // ↳ Ende von Level
        var water=v.S.Water;  // ↳ Initialisiert water mit v.S.Water
        float reserve=(float)water.Reserve,well=(float)water.Well;  // ↳ Legt reserve, well vom Typ float an
        foreach(var a in v.S.People){  // ↳ Verarbeitet jedes a aus v.S.People
            var worker=people[a.Id];  // ↳ Initialisiert worker mit people[a.Id]
            if(!worker.Visible)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !worker.Visible
            reserve+=worker.ReserveChange;  // ↳ Ergänzt reserve um worker.ReserveChange
            well+=worker.WellChange;  // ↳ Ergänzt well um worker.WellChange
        }  // ↳ Ende von Schleife über v.S.People
        foreach(var figure in crew.Values){  // ↳ Verarbeitet jedes figure aus crew.Values
            if(!figure.Visible)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !figure.Visible
            reserve+=figure.ReserveChange;  // ↳ Ergänzt reserve um figure.ReserveChange
            well+=figure.WellChange;  // ↳ Ergänzt well um figure.WellChange
        }  // ↳ Ende von Schleife über crew.Values
        Level(gauge,reserve/water.TankCapacity);  // ↳ Ruft Level auf
        Level(wellGauge,well/water.WellCapacity);  // ↳ Ruft Level auf
        foreach(var (id,(door,vent)) in panes){  // ↳ Tür und Dach unabhängig auswerten.
            if(v.Player.Work>0&&v.AisleTarget(id)!=null){  // ↳ Auch beim Laden in Pause niemanden im Türblatt stehen lassen.
                if(!paused)vent.Update(v);  // ↳ Beim Betreten bleibt die Dachlüftung unabhängig.
                if(door.Position.X!=-1.039f)door.Position=new(-1.039f,0,door.Position.Z);  // ↳ Die Schiene bis hinter den Durchgang öffnen.
                continue;  // ↳ Solange der Gang belegt ist, hat die Person Vorrang.
            }  // ↳ Nach dem Austritt die gewohnte Schließbewegung verwenden.
            if(paused)continue;  // ↳ Sonstige Öffnungen bleiben unverändert.
            vent.Update(v);  // ↳ Ruft vent.Update mit v auf
            bool attend=false,inside=false;  // ↳ Legt attend, inside vom Typ bool an
            foreach(var person in v.S.People.Concat(CrewBodies(v))){  // ↳ Verarbeitet jedes person aus v.S.People.Concat(CrewBodies(v))
                if(person.Jobs.Count==0||person.Jobs[0].Id!=id)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls person.Jobs.Count==0||person.Jobs[0].Id!…
                var threshold=Grid(v.By(id)!.Door);  // ↳ Initialisiert threshold mit Grid(v.By(id)!.Door)
                if(Locate(person).DistanceSquaredTo(threshold)<4.84f)attend=true;  // ↳ Setzt attend auf true, falls Locate(person).DistanceSquaredTo…
                if(person.Action=="water"&&person.At==person.Jobs[0].Goal&&person.Work>.09)inside=true;  // ↳ Setzt inside auf true, falls person.Action=="water"&&person.At=…
            }  // ↳ Ende von Schleife über v.S.People.Concat(CrewBodies…
            float x=inside?-1.039f:Mathf.MoveToward(door.Position.X,attend?-1.039f:0,dt*1.51f);  // ↳ Initialisiert x mit je nach inside entweder -1.039f oder Mathf.MoveToward…
            if(x!=door.Position.X)door.Position=new(x,0,door.Position.Z);  // ↳ Setzt door.Position auf eine neue Instanz mit (x,0,door.Position.Z), falls x!=door.Position.X
        }  // ↳ Ende von GardenHardware
    }  // ↳ Ende von GardenHardware
}  // ↳ Ende von WorldView
