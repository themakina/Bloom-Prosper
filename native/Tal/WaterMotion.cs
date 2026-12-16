using Godot;
namespace Tal;

public partial class Person
{
    internal static readonly Vector3 RoseTip=new(0,.131f,.486f);
    internal static readonly Vector3 RoseAxis=new Vector3(0,29,49).Normalized();
    static readonly Vector3 acrossRose=RoseAxis.Cross(Vector3.Right);
    static Vector2 Port(int i){
        if(i==0)return Vector2.Zero;
        // Opposing sectors alternate to keep a small dose centred, too.
        int n=i<=6?6:10,j=i<=6?i-1:i-7;
        float a=(j/2+(j%2)*(n/2)+.5f)*MathF.Tau/n;
        return new Vector2(MathF.Cos(a),MathF.Sin(a))*(i<=6?.021f:.0435f);
    }
    static Vector3 RoseOffset(Vector2 p)=>Vector3.Right*p.X+acrossRose*p.Y;
    internal static Vector3 Nozzle(int i)=>RoseTip+RoseOffset(Port(i));

    sealed partial class Skin
    {
        public void ShowerHead(){
            var basePoint=new Vector3(0,102,437);
            float length=(RoseTip*1000-basePoint).Length();
            var basis=Upright(RoseAxis);
            Loft(Copper,30,basis,basePoint,[
                new(0,19,19),new(14,24,24),new(length-6,57,57),new(length,56,56)],false);
            Loft("966130",30,basis,basePoint,[new(length-7,58,58),new(length-3,58,58),
                new(length,56,56),new(length,54,54)],false);
            // Recessed back plate stays behind all seventeen real apertures.
            Loft("422d1f",30,basis,basePoint,[new(length-6,54,54),new(length-4,54,54)]);
            var face=Paint("d2a158");
            var edge=Paint("8d602b");
            void Piece(Vector2 a,Vector2 b,Vector2 centre){
                var inner=centre+(a-centre).Normalized()*.0037f;
                var next=centre+(b-centre).Normalized()*.0037f;
                int first=coords.Count;
                foreach(var p in new[]{a,b,next,inner}){
                    coords.Add(RoseTip+RoseOffset(p));normals.Add(RoseAxis);
                    colors.Add(colors.Count-first<2?face:edge);
                }
                bool reverse=(b-a).Cross(next-a)>0;
                int i=first,j=i+1,k=i+2,l=i+3;
                if(reverse){(i,k)=(k,i);}
                indices.AddRange([i,j,k,i,k,l]);
            }
            Vector2 Point(int t,float r)=>Vector2.Right.Rotated(MathF.Tau*t/60)*r;
            for(int j=0;j<60;j++)Piece(Point(j,.011f),Point(j+1,.011f),Vector2.Zero);
            for(int i=1;i<17;i++){
                var centre=Port(i);
                float low=i<=6?.011f:.031f,high=i<=6?.031f:.055f;
                int steps=i<=6?10:6;
                int start=(int)MathF.Floor(centre.Angle()*60/MathF.Tau/steps)*steps;
                for(int j=start;j<start+steps;j++){
                    Piece(Point(j,low),Point(j+1,low),centre);
                    Piece(Point(j+1,high),Point(j,high),centre);
                }
                for(int j=0;j<4;j++){
                    float a=Mathf.Lerp(low,high,j*.25f),b=Mathf.Lerp(low,high,(j+1)*.25f);
                    Piece(Point(start,b),Point(start,a),centre);
                    Piece(Point(start+steps,a),Point(start+steps,b),centre);
                }
            }
        }
    }

    Node3D level=null!;
    float startingLitres,change,capacity;
    bool atTap,glassVisit,transferring;
    float wellFactor;
    internal float WellChange=>can.Visible?(startingLitres-RenderedLitres)*wellFactor:0;
    float stepIn,approach;
    internal Vector3? Fixture {get;private set;}
    internal bool CarryingCan=>previousAction is "carry_can" or "hold_can"&&can.Visible;
    internal float ReserveChange=>transferring&&can.Visible?startingLitres-RenderedLitres:0;
    internal Vector3 Inlet=>Position+Basis*(can.Transform*new Vector3(0,.134f,.044f));
    internal Vector3 Impact {get;private set;}
    // The path ends at the door. A short forward and backward step belongs to
    // the work animation only. Its phase is also reconstructed after a load.
    internal Vector3 WorkPosition(Valley v,Agent a){
        var at=WorldView.Locate(a);
        atTap=glassVisit=false;stepIn=approach=0;Fixture=null;
        if(SeatStep(v,a,ref at))return at;
        if(a.Next!=null||a.Jobs.FirstOrDefault() is not {} job||job.Tool!=a.Action||
            job.Tool is not ("water" or "fill" or "draw_well" or "purify" or "draw_tank" or "store")||
            v.By(job.Id) is not {} house||a.At!=house.Door)return at;
        float phase=(float)(a.Work/Valley.Length(job));
        if(job.Tool!="water"){
            atTap=true;
            bool pour=job.Tool=="store";
            var mount=pour?Architecture.ReturnBowl:house.Kind=="well"?Architecture.WellLip:Architecture.TapLip;
            var frame=new Basis(Up,Mathf.DegToRad(-house.Degrees));
            var lip=WorldView.Locate(house)+frame*mount;
            var stance=lip+frame.Z*(pour?.98f:.39f);
            stance.Y=at.Y;
            lip.Y+=(float)v.Elevation(house.X,house.Z);
            Fixture=lip;
            stepIn=Smooth(phase/.215f)*Smooth((1-phase)/.215f);
            approach=at.DistanceTo(stance);
            return at.Lerp(stance,stepIn);
        }
        if(house.Kind!="glass")return at;
        glassVisit=true;
        stepIn=Smooth(phase/.274f)*Smooth((1-phase)/.274f);
        var normal=Vector3.Back.Rotated(Up,Mathf.DegToRad(-house.Degrees));
        return at.Lerp(WorldView.Locate(house)+normal*1.41f,stepIn);
    }
    float PourStrength=>MathF.Sqrt(Math.Clamp((float)Dose/5.75f,0,1));
    float FlowPhase(float p,bool filling){
        if(atTap)return (p-.22f)/.56f;
        if(filling)return (p-.09f)/.82f;
        // A small splash only opens a few holes for a short interval.
        // Keep the entire stroke between entering and leaving the doorway.
        float duration=(glassVisit?.45f:.69f)*Math.Min(1,.385f+.85f*PourStrength);
        return .5f+(p-.5f)/duration;
    }
    internal float Poured=>Math.Clamp(FlowPhase(Phase,false),0,1);
    bool Flowing(float p,bool filling)=>FlowPhase(p,filling) is >0 and <1;
    Vector3 source;
    internal float RenderedLitres {get;private set;}
    internal float AppliedLitres=>Math.Max(0,startingLitres-RenderedLitres);

    // Doses are projections only. The farm debits water once the task finishes.
    internal void WaterMotion(Valley v,TaskOrder? job,bool carry)
    {
        var water=v.S.Water;
        startingLitres=(float)water.Can;
        capacity=water.LitresPerCan;
        transferring=job?.Tool is "draw_tank" or "store";
        wellFactor=job?.Tool switch{
            "fill" or "draw_well"=>1,"purify"=>(float)new WaterRecipe(1,0,true).Input,_=>0
        };
        change=carry?0:job?.Tool switch{
            "fill"=>(float)Math.Min(water.Well,water.LitresPerCan-water.Can),
            "draw_well" or "draw_tank" or "purify"=>job.Units*.1f,
            "store"=>(float)-Math.Min(water.Can,water.TankCapacity-water.Reserve),
            _=>(float)-Dose
        };
        if(Fixture is {} tap)source=Basis.Inverse()*(tap-Position);
    }
    // The projected full mark leaves headroom under the rolled lip. Solve the
    // horizontal section of the elliptical body in can coordinates. Integrating
    // a circular segment at each end also handles a partly dry bottom.
    const float Low=-.124f,High=.111f,Full=.85f;
    static float Segment(float z,float width){
        if(z<=-width)return 0;
        if(z>=width)return z;
        float u=z/width,s=MathF.Sqrt(Math.Max(0,1-u*u));
        return z*(.5f+(MathF.Asin(u)+u*s)/MathF.PI)+width*(2/(3*MathF.PI))*s*s*s;
    }

    internal static float WaterPlane(Vector3 n,float fraction){
        float width=new Vector2(n.X*.119f,n.Z*.138f).Length();
        float bottom=Low*n.Y,top=High*n.Y;
        float area=(top-bottom)*Full*fraction;
        if(area>=width&&area<=top-bottom-width)return bottom+area;
        float lo=bottom-width,hi=top+width;
        for(int i=0;i<16;i++){
            float mid=(lo+hi)*.5f;
            float volume=Segment(mid-bottom,width)-Segment(mid-top,width);
            if(volume<area)lo=mid;else hi=mid;
        }
        return (lo+hi)*.5f;
    }

    static Shader? surfaceShader;
    ShaderMaterial pool=null!;
    MeshInstance3D WaterSurface(){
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
            """};
        pool=new(){Shader=surfaceShader};
        var lake=new MeshInstance3D{Name="Wasserstand",Mesh=new PlaneMesh{Size=new(.24f,.28f)},
            MaterialOverride=pool,CastShadow=GeometryInstance3D.ShadowCastingSetting.Off,
            CustomAabb=new Aabb(-.12f,Low,-.14f,.24f,High-Low,.28f)};
        can.AddChild(lake);
        return lake;
    }

    float Projection(float p)=>Math.Clamp(startingLitres+change*Smooth(Math.Clamp(FlowPhase(p,change>0),0,1)),0,capacity);
    float PourAngle(float p,float envelope){
        float remaining=Projection(p)/Math.Max(.1f,capacity);
        return Mathf.Lerp(.035f,.188f+.53f*MathF.Pow(1-remaining,1.16f),envelope);
    }
    internal Vector3 FillSurface {get;private set;}
    internal float PlaneError {get;private set;}
    void ShowLevel(float progress)
    {
        if(!can.Visible)return;
        RenderedLitres=Projection(progress);
        level.Visible=RenderedLitres>.004f;
        var normal=can.Basis.Inverse()*Up;
        float cut=WaterPlane(normal,RenderedLitres/Math.Max(.1f,capacity));
        float y=Math.Clamp((cut-normal.Z*.044f)/normal.Y,Low,High);
        FillSurface=can.Transform*new Vector3(0,y,.044f);
        PlaneError=Math.Abs(FillSurface.Y-can.Position.Y-cut);
        if(!level.Visible)return;
        pool.SetShaderParameter("plane",new Vector4(normal.X,normal.Y,normal.Z,cut));
        pool.SetShaderParameter("pulse",change>0&&Flowing(progress,true)?progress:0);
    }
}
