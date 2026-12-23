using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Person  // ↳ Definiert die Klasse Person
{  // ↳ Beginn von Person
    internal static readonly Vector3 RoseTip=new(0,.131f,.486f);  // ↳ Initialisiert RoseTip mit eine neue Instanz mit (0,.131f,.486f)
    internal static readonly Vector3 RoseAxis=new Vector3(0,29,49).Normalized();  // ↳ Initialisiert RoseAxis mit new Vector3(0,29,49).Normalized()
    static readonly Vector3 acrossRose=RoseAxis.Cross(Vector3.Right);  // ↳ Initialisiert acrossRose mit RoseAxis.Cross(Vector3.Right)
    static Vector2 Port(int i){  // ↳ Definiert Port mit Rückgabetyp Vector2
        if(i==0)return Vector2.Zero;  // ↳ Liefert Vector2.Zero, falls i==0
        // Opposing sectors alternate to keep a small dose centred, too.
        int n=i<=6?6:10,j=i<=6?i-1:i-7;  // ↳ Legt n, j vom Typ int an
        float a=(j/2+(j%2)*(n/2)+.5f)*MathF.Tau/n;  // ↳ Initialisiert a mit (j/2+(j%2)*(n/2)+.5f)*MathF.Tau/n
        return new Vector2(MathF.Cos(a),MathF.Sin(a))*(i<=6?.021f:.0435f);  // ↳ Liefert new Vector2(MathF.Cos(a),MathF.Sin(a))*(i<…
    }  // ↳ Ende von Port
    static Vector3 RoseOffset(Vector2 p)=>Vector3.Right*p.X+acrossRose*p.Y;  // ↳ RoseOffset liefert Vector3.Right*p.X+acrossRose*p.Y
    internal static Vector3 Nozzle(int i)=>RoseTip+RoseOffset(Port(i));  // ↳ Nozzle liefert RoseTip+RoseOffset(Port(i))

    sealed partial class Skin  // ↳ Definiert die Klasse Skin
    {  // ↳ Beginn von Skin
        public void ShowerHead(){  // ↳ Definiert die Aktion ShowerHead
            var basePoint=new Vector3(0,102,437);  // ↳ Initialisiert basePoint mit ein neues Objekt vom Typ Vector3
            float length=(RoseTip*1000-basePoint).Length();  // ↳ Initialisiert length mit (RoseTip*1000-basePoint).Length()
            var basis=Upright(RoseAxis);  // ↳ Initialisiert basis mit Upright(RoseAxis)
            Loft(Copper,30,basis,basePoint,[  // ↳ Ruft Loft auf
                new(0,19,19),new(14,24,24),new(length-6,57,57),new(length,56,56)],false);  // ↳ Ergänzt die Argumente von Loft
            Loft("966130",30,basis,basePoint,[new(length-7,58,58),new(length-3,58,58),  // ↳ Ruft Loft auf
                new(length,56,56),new(length,54,54)],false);  // ↳ Ergänzt die Argumente von Loft
            // Recessed back plate stays behind all seventeen real apertures.
            Loft("422d1f",30,basis,basePoint,[new(length-6,54,54),new(length-4,54,54)]);  // ↳ Ruft Loft auf
            var face=Paint("d2a158");  // ↳ Initialisiert face mit Paint("d2a158")
            var edge=Paint("8d602b");  // ↳ Initialisiert edge mit Paint("8d602b")
            void Piece(Vector2 a,Vector2 b,Vector2 centre){  // ↳ Definiert die lokale Funktion Piece
                var inner=centre+(a-centre).Normalized()*.0037f;  // ↳ Initialisiert inner mit centre+(a-centre).Normalized()*.0037f
                var next=centre+(b-centre).Normalized()*.0037f;  // ↳ Initialisiert next mit centre+(b-centre).Normalized()*.0037f
                int first=coords.Count;  // ↳ Initialisiert first mit coords.Count
                foreach(var p in new[]{a,b,next,inner}){  // ↳ Verarbeitet jedes p aus new[]{a,b,next,inner}
                    coords.Add(RoseTip+RoseOffset(p));normals.Add(RoseAxis);  // ↳ Ergänzt RoseTip+RoseOffset(p) in coords
                    colors.Add(colors.Count-first<2?face:edge);  // ↳ Ergänzt colors.Count-first<2?face:edge in colors
                }  // ↳ Ende von Schleife über new[]{a,b,next,inner}
                bool reverse=(b-a).Cross(next-a)>0;  // ↳ Initialisiert reverse mit (b-a).Cross(next-a)>0
                int i=first,j=i+1,k=i+2,l=i+3;  // ↳ Legt i, j, k, l vom Typ int an
                if(reverse){(i,k)=(k,i);}  // ↳ Führt den Zweig aus, wenn reverse
                indices.AddRange([i,j,k,i,k,l]);  // ↳ Ruft indices.AddRange mit [i,j,k,i,k,l] auf
            }  // ↳ Ende von Piece
            Vector2 Point(int t,float r)=>Vector2.Right.Rotated(MathF.Tau*t/60)*r;  // ↳ Definiert die lokale Funktion Point
            for(int j=0;j<60;j++)Piece(Point(j,.011f),Point(j+1,.011f),Vector2.Zero);  // ↳ Wiederholt den Schritt, solange j<60
            for(int i=1;i<17;i++){  // ↳ Wiederholt den Schritt, solange i<17
                var centre=Port(i);  // ↳ Initialisiert centre mit Port(i)
                float low=i<=6?.011f:.031f,high=i<=6?.031f:.055f;  // ↳ Legt low, high vom Typ float an
                int steps=i<=6?10:6;  // ↳ Initialisiert steps mit je nach i<=6 entweder 10 oder 6
                int start=(int)MathF.Floor(centre.Angle()*60/MathF.Tau/steps)*steps;  // ↳ Initialisiert start mit (int)MathF.Floor(centre.Angle()*60/MathF…
                for(int j=start;j<start+steps;j++){  // ↳ Wiederholt den Schritt, solange j<start+steps
                    Piece(Point(j,low),Point(j+1,low),centre);  // ↳ Ruft Piece auf
                    Piece(Point(j+1,high),Point(j,high),centre);  // ↳ Ruft Piece auf
                }  // ↳ Ende von Zählschleife
                for(int j=0;j<4;j++){  // ↳ Wiederholt den Schritt, solange j<4
                    float a=Mathf.Lerp(low,high,j*.25f),b=Mathf.Lerp(low,high,(j+1)*.25f);  // ↳ Legt a, b vom Typ float an
                    Piece(Point(start,b),Point(start,a),centre);  // ↳ Ruft Piece auf
                    Piece(Point(start+steps,a),Point(start+steps,b),centre);  // ↳ Ruft Piece auf
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von ShowerHead
    }  // ↳ Ende von Skin

    Node3D level=null!;  // ↳ Initialisiert level mit null!
    float startingLitres,change,capacity;  // ↳ Legt startingLitres, change, capacity vom Typ float an
    bool atTap,glassVisit,transferring;  // ↳ Legt atTap, glassVisit, transferring vom Typ bool an
    float wellFactor;  // ↳ Legt wellFactor vom Typ float an
    internal float WellChange=>can.Visible?(startingLitres-RenderedLitres)*wellFactor:0;  // ↳ WellChange liefert je nach can.Visible entweder (startingLitres-R… oder 0
    float stepIn,approach;  // ↳ Legt stepIn, approach vom Typ float an
    internal Vector3? Fixture {get;private set;}  // ↳ Definiert die Eigenschaft Fixture vom Typ Vector3?
    internal bool CarryingCan=>previousAction is "carry_can" or "hold_can"&&can.Visible;  // ↳ CarryingCan liefert previousAction is "carry_can" or…
    internal float ReserveChange=>transferring&&can.Visible?startingLitres-RenderedLitres:0;  // ↳ ReserveChange liefert je nach transferring&&can.Visible entweder startingLitres-Re… oder 0
    internal Vector3 Inlet=>Position+Basis*(can.Transform*new Vector3(0,.134f,.044f));  // ↳ Inlet liefert Position+Basis*(can.Transform*new Vector3…
    internal Vector3 Impact {get;private set;}  // ↳ Definiert die Eigenschaft Impact vom Typ Vector3
    // The path ends at the door. A short forward and backward step belongs to
    // the work animation only. Its phase is also reconstructed after a load.
    internal Vector3 WorkPosition(Valley v,Agent a){  // ↳ Definiert WorkPosition mit Rückgabetyp Vector3
        var at=WorldView.Locate(a);  // ↳ Initialisiert at mit WorldView.Locate(a)
        atTap=glassVisit=false;stepIn=approach=0;Fixture=null;  // ↳ Setzt atTap auf glassVisit=false
        if(StairStep(v,a,ref at))return at;  // ↳ Im Eigenheim über die Treppe hinauf und oben am Stück (BP-021.31).
        if(SeatStep(v,a,ref at))return at;  // ↳ Liefert at, falls SeatStep(v,a,ref at)
        if(a.Work>0&&a.Jobs is [{Tool:"aisle"} visit]&&v.By(visit.Id) is {} glass){  // ↳ Erst von der Wegzelle zur Mitte des Eingangs, dann gerade zwischen den Tischen.
            var front=Vector3.Back.Rotated(Up,Mathf.DegToRad(-glass.Degrees));  // ↳ Der Eingang dreht sich mit der freien Gebäudelage.
            double outside=Valley.AisleApproach(glass);  // ↳ Dieselbe Strecke wie in der Wegbilanz.
            var landing=WorldView.Locate(glass)+front*(float)Valley.GlassLanding;  // ↳ In der Mitte des Vorplatzes einbiegen.
            return a.Work<outside?at.Lerp(landing,(float)(a.Work/outside)):landing-front*(float)(a.Work-outside);  // ↳ Kein Schnitt durch die seitlichen Scheiben.
        }  // ↳ Der reguläre Gießweg benutzt weiterhin seine eigene Handbewegung.
        at=Rounded(a,at);  // ↳ Unterwegs die Ecken des Zellenwegs zu Bögen runden (BodyLanguage.cs)
        at=Swerved(a,at);  // ↳ Bei Gegenverkehr rechts halten, um Stehende herumgehen (BodyLanguage.cs)
        if(a.Next!=null||a.Jobs.FirstOrDefault() is not {} job||job.Tool!=a.Action||  // ↳ Liefert at, falls a.Next!=null||a.Jobs.FirstOrDefault() is…
            job.Tool is not ("water" or "fill" or "draw_well" or "purify" or "draw_tank" or "store")||  // ↳ Ergänzt die Bedingung a.Next!=null||a.Jobs.FirstOrDefault() is…
            v.By(job.Id) is not {} house||a.At!=house.Door)return at;  // ↳ Ruft v.By mit job.Id auf
        float phase=(float)(a.Work/Valley.Length(job));  // ↳ Initialisiert phase mit (float)(a.Work/Valley.Length(job))
        if(job.Tool!="water"){  // ↳ Führt den Zweig aus, wenn job.Tool!="water"
            atTap=true;  // ↳ Setzt atTap auf true
            bool pour=job.Tool=="store";  // ↳ Initialisiert pour mit job.Tool=="store"
            var mount=pour?Architecture.ReturnBowl:house.Kind=="well"?Architecture.WellLip:Architecture.TapLip;  // ↳ Initialisiert mount mit je nach pour entweder Architecture… oder house.Kind=…
            var frame=new Basis(Up,Mathf.DegToRad(-house.Degrees));  // ↳ Initialisiert frame mit ein neues Objekt vom Typ Basis
            var lip=WorldView.Locate(house)+frame*mount;  // ↳ Initialisiert lip mit WorldView.Locate(house)+frame*mount
            var stance=lip+frame.Z*(pour?.98f:.39f);  // ↳ Initialisiert stance mit lip+frame.Z*(pour?.98f:.39f)
            stance.Y=at.Y;  // ↳ Setzt stance.Y auf at.Y
            lip.Y+=(float)v.Elevation(house.X,house.Z);  // ↳ Ergänzt lip.Y um (float)v.Elevation(house.X…
            Fixture=lip;  // ↳ Setzt Fixture auf lip
            stepIn=Smooth(phase/.215f)*Smooth((1-phase)/.215f);  // ↳ Setzt stepIn auf Smooth(phase/.215f)*Smooth((1-phase)/.215f…
            approach=at.DistanceTo(stance);  // ↳ Setzt approach auf at.DistanceTo(stance)
            return at.Lerp(stance,stepIn);  // ↳ Liefert at.Lerp(stance,stepIn)
        }  // ↳ Ende von Bedingung job.Tool!="water"
        if(house.Kind!="glass")return at;  // ↳ Liefert at, falls house.Kind!="glass"
        glassVisit=true;  // ↳ Setzt glassVisit auf true
        stepIn=Smooth(phase/.274f)*Smooth((1-phase)/.274f);  // ↳ Setzt stepIn auf Smooth(phase/.274f)*Smooth((1-phase)/.274f…
        var normal=Vector3.Back.Rotated(Up,Mathf.DegToRad(-house.Degrees));  // ↳ Initialisiert normal mit Vector3.Back.Rotated(Up,Mathf.DegToRad…
        return at.Lerp(WorldView.Locate(house)+normal*1.41f,stepIn);  // ↳ Liefert at.Lerp(WorldView.Locate(house)+normal*1…
    }  // ↳ Ende von WorkPosition
    float PourStrength=>MathF.Sqrt(Math.Clamp((float)Dose/5.75f,0,1));  // ↳ PourStrength liefert MathF.Sqrt(Math.Clamp((float)Dose/5.75f,0…
    float FlowPhase(float p,bool filling){  // ↳ Definiert FlowPhase mit Rückgabetyp float
        if(atTap)return (p-.22f)/.56f;  // ↳ Liefert (p-.22f)/.56f, falls atTap
        if(filling)return (p-.09f)/.82f;  // ↳ Liefert (p-.09f)/.82f, falls filling
        // A small splash only opens a few holes for a short interval.
        // Keep the entire stroke between entering and leaving the doorway.
        float duration=(glassVisit?.45f:.69f)*Math.Min(1,.385f+.85f*PourStrength);  // ↳ Initialisiert duration mit (glassVisit?.45f:.69f)*Math.Min(1,.385f+…
        return .5f+(p-.5f)/duration;  // ↳ Liefert .5f+(p-.5f)/duration
    }  // ↳ Ende von FlowPhase
    internal float Poured=>Math.Clamp(FlowPhase(Phase,false),0,1);  // ↳ Poured liefert den begrenzten Wert aus (FlowPhase(Phase,false),0,1)
    bool Flowing(float p,bool filling)=>FlowPhase(p,filling) is >0 and <1;  // ↳ Flowing liefert FlowPhase(p,filling) is >0 and <1
    Vector3 source;  // ↳ Legt source vom Typ Vector3 an
    internal float RenderedLitres {get;private set;}  // ↳ Definiert die Eigenschaft RenderedLitres vom Typ float
    internal float AppliedLitres=>Math.Max(0,startingLitres-RenderedLitres);  // ↳ AppliedLitres liefert den größeren Wert aus (0,startingLitres-RenderedLitres)

    // Doses are projections only. The farm debits water once the task finishes.
    internal void WaterMotion(Valley v,TaskOrder? job,bool carry)  // ↳ Definiert die Aktion WaterMotion
    {  // ↳ Beginn von WaterMotion
        var water=v.S.Water;  // ↳ Initialisiert water mit v.S.Water
        startingLitres=(float)water.Can;  // ↳ Setzt startingLitres auf (float)water.Can
        capacity=water.LitresPerCan;  // ↳ Setzt capacity auf water.LitresPerCan
        transferring=job?.Tool is "draw_tank" or "store";  // ↳ Setzt transferring auf job?.Tool is "draw_tank" or "store"
        wellFactor=job?.Tool switch{  // ↳ Setzt wellFactor auf den passenden Fall für job?.Tool
            "fill" or "draw_well"=>1,"purify"=>(float)new WaterRecipe(1,0,true).Input,_=>0  // ↳ Für "fill" or "draw_well" gilt 1
        };  // ↳ Ende von WaterMotion
        change=carry?0:job?.Tool switch{  // ↳ Setzt change auf je nach carry entweder 0 oder job?.Tool switch{…
            "fill"=>(float)Math.Min(water.Well,water.LitresPerCan-water.Can),  // ↳ Für "fill" gilt (float)Math.Min(water.Well,water…
            "draw_well" or "draw_tank" or "purify"=>job.Units*.1f,  // ↳ Für "draw_well" or "draw_tank"… gilt job.Units*.1f
            "store"=>(float)-Math.Min(water.Can,water.TankCapacity-water.Reserve),  // ↳ Für "store" gilt (float)-Math.Min(water.Can,water…
            _=>(float)-Dose  // ↳ Für _ gilt (float)-Dose
        };  // ↳ Ende von WaterMotion
        if(Fixture is {} tap)source=Basis.Inverse()*(tap-Position);  // ↳ Setzt source auf Basis.Inverse()*(tap-Position), falls Fixture is {} tap
    }  // ↳ Ende von WaterMotion
    // The projected full mark leaves headroom under the rolled lip. Solve the
    // horizontal section of the elliptical body in can coordinates. Integrating
    // a circular segment at each end also handles a partly dry bottom.
    const float Low=-.124f,High=.111f,Full=.85f;  // ↳ Legt Low, High, Full vom Typ float an
    static float Segment(float z,float width){  // ↳ Definiert Segment mit Rückgabetyp float
        if(z<=-width)return 0;  // ↳ Liefert 0, falls z<=-width
        if(z>=width)return z;  // ↳ Liefert z, falls z>=width
        float u=z/width,s=MathF.Sqrt(Math.Max(0,1-u*u));  // ↳ Legt u, s vom Typ float an
        return z*(.5f+(MathF.Asin(u)+u*s)/MathF.PI)+width*(2/(3*MathF.PI))*s*s*s;  // ↳ Liefert z*(.5f+(MathF.Asin(u)+u*s)/MathF.PI)…
    }  // ↳ Ende von Segment

    internal static float WaterPlane(Vector3 n,float fraction){  // ↳ Definiert WaterPlane mit Rückgabetyp float
        float width=new Vector2(n.X*.119f,n.Z*.138f).Length();  // ↳ Initialisiert width mit new Vector2(n.X*.119f,n.Z*.138f).Length()
        float bottom=Low*n.Y,top=High*n.Y;  // ↳ Legt bottom, top vom Typ float an
        float area=(top-bottom)*Full*fraction;  // ↳ Initialisiert area mit (top-bottom)*Full*fraction
        if(area>=width&&area<=top-bottom-width)return bottom+area;  // ↳ Liefert bottom+area, falls area>=width&&area<=top-bottom-width
        float lo=bottom-width,hi=top+width;  // ↳ Legt lo, hi vom Typ float an
        for(int i=0;i<16;i++){  // ↳ Wiederholt den Schritt, solange i<16
            float mid=(lo+hi)*.5f;  // ↳ Initialisiert mid mit (lo+hi)*.5f
            float volume=Segment(mid-bottom,width)-Segment(mid-top,width);  // ↳ Initialisiert volume mit Segment(mid-bottom,width)-Segment(mid-top…
            if(volume<area)lo=mid;else hi=mid;  // ↳ Setzt lo auf mid, falls volume<area
        }  // ↳ Ende von Zählschleife
        return (lo+hi)*.5f;  // ↳ Liefert (lo+hi)*.5f
    }  // ↳ Ende von WaterPlane

    static Shader? surfaceShader;  // ↳ Legt surfaceShader vom Typ Shader? an
    ShaderMaterial pool=null!;  // ↳ Initialisiert pool mit null!
    MeshInstance3D WaterSurface(){  // ↳ Definiert WaterSurface mit Rückgabetyp MeshInstance3D
        surfaceShader??=new(){Code="""
            shader_type spatial;
            render_mode cull_disabled, specular_schlick_ggx;
            uniform vec4 plane;
            uniform float pulse;
            varying vec3 local;
            void vertex(){
                VERTEX.y=(plane.w-dot(plane.xz,VERTEX.xz))/plane.y;
                local=VERTEX;
                NORMAL=plane.xyz;
            }
            void fragment(){
                float r=length(local.xz/vec2(.119,.138));
                if(r>1.||local.y<-.124||local.y>.111)discard;
                float dst=distance(local.xz,vec2(0.,.044));
                float crest=sin(dst*185.-pulse*116.)*step(.00001,pulse)*(1.-smoothstep(.0,.121,dst));
                float rim=smoothstep(.924,1.,r);
                float fleck=pow(max(0.,crest),4.)*.52;
                ALBEDO=mix(vec3(.026,.135,.172),vec3(.39,.73,.77),rim*.45+fleck);
                ROUGHNESS=.14+.083*crest;
                SPECULAR=.69;
            }
            """};  // ↳ Ende von Anfangswerte
        pool=new(){Shader=surfaceShader};  // ↳ Setzt pool auf eine neue Instanz mit ()
        var lake=new MeshInstance3D{Name="Wasserstand",Mesh=new PlaneMesh{Size=new(.24f,.28f)},  // ↳ Initialisiert lake mit ein neues Objekt vom Typ MeshInstance3D
            MaterialOverride=pool,CastShadow=GeometryInstance3D.ShadowCastingSetting.Off,  // ↳ Setzt MaterialOverride auf pool
            CustomAabb=new Aabb(-.12f,Low,-.14f,.24f,High-Low,.28f)};  // ↳ Setzt CustomAabb auf ein neues Objekt vom Typ Aabb
        can.AddChild(lake);  // ↳ Hängt lake in den Szenenbaum ein
        return lake;  // ↳ Liefert lake
    }  // ↳ Ende von WaterSurface

    float Projection(float p)=>Math.Clamp(startingLitres+change*Smooth(Math.Clamp(FlowPhase(p,change>0),0,1)),0,capacity);  // ↳ Projection liefert den begrenzten Wert aus (startingLitres+change*Smooth(Math.Clamp…
    float PourAngle(float p,float envelope){  // ↳ Definiert PourAngle mit Rückgabetyp float
        float remaining=Projection(p)/Math.Max(.1f,capacity);  // ↳ Initialisiert remaining mit Projection(p)/Math.Max(.1f,capacity)
        return Mathf.Lerp(.035f,.188f+.53f*MathF.Pow(1-remaining,1.16f),envelope);  // ↳ Liefert Mathf.Lerp(.035f,.188f+.53f*MathF.Pow…
    }  // ↳ Ende von PourAngle
    internal Vector3 FillSurface {get;private set;}  // ↳ Definiert die Eigenschaft FillSurface vom Typ Vector3
    internal float PlaneError {get;private set;}  // ↳ Definiert die Eigenschaft PlaneError vom Typ float
    void ShowLevel(float progress)  // ↳ Definiert die Aktion ShowLevel
    {  // ↳ Beginn von ShowLevel
        if(!can.Visible)return;  // ↳ Beendet den Aufruf, falls !can.Visible
        RenderedLitres=Projection(progress);  // ↳ Setzt RenderedLitres auf Projection(progress)
        level.Visible=RenderedLitres>.004f;  // ↳ Setzt level.Visible auf RenderedLitres>.004f
        var normal=can.Basis.Inverse()*Up;  // ↳ Initialisiert normal mit can.Basis.Inverse()*Up
        float cut=WaterPlane(normal,RenderedLitres/Math.Max(.1f,capacity));  // ↳ Initialisiert cut mit WaterPlane(normal,RenderedLitres/Math.Max(…
        float y=Math.Clamp((cut-normal.Z*.044f)/normal.Y,Low,High);  // ↳ Initialisiert y mit den begrenzten Wert aus ((cut-normal.Z*.044f)/normal.Y,Low,High)
        FillSurface=can.Transform*new Vector3(0,y,.044f);  // ↳ Setzt FillSurface auf can.Transform*new Vector3(0,y,.044f)
        PlaneError=Math.Abs(FillSurface.Y-can.Position.Y-cut);  // ↳ Setzt PlaneError auf Math.Abs(FillSurface.Y-can.Position.Y-cut)
        if(!level.Visible)return;  // ↳ Beendet den Aufruf, falls !level.Visible
        pool.SetShaderParameter("plane",new Vector4(normal.X,normal.Y,normal.Z,cut));  // ↳ Ruft pool.SetShaderParameter auf
        pool.SetShaderParameter("pulse",change>0&&Flowing(progress,true)?progress:0);  // ↳ Ruft pool.SetShaderParameter auf
    }  // ↳ Ende von ShowLevel
}  // ↳ Ende von Person
