using Godot;
using V=Godot.Vector3;
using static System.MathF;
namespace Tal;

public static partial class Architecture
{
    // Use the very same tapered ridge caps for the mesh and the perches.
    const float HutEave=2.79f,HutRise=1.75f,HutSpan=5.747f;
    const float InnEave=5.39f,InnRise=2.36f,InnSpan=7.738f;
    const float CapLift=.035f,CapStart=.109f,CapEnd=.091f,CapLength=.43f;
    internal static V Perch(bool inn,float x){
        float width=inn?InnSpan:HutSpan;
        float cap=(.5f+x/width)*Ceiling(width/CapLength);
        float y=(inn?InnEave+InnRise:HutEave+HutRise)+CapLift;
        return new(x,y+Mathf.Lerp(CapStart,CapEnd,cap-Floor(cap)),0);
    }
}

// One shared rig and one draw for all the house sparrows. Each pair stays on
// its own ridge, away from the chimney. These are wild visitors, not livestock.
internal sealed class RidgeBirds
{
    static ArrayMesh? sparrow;
    readonly record struct Roost(Transform3D Roof,bool Inn,float Seed,int Side,bool Coop);
    readonly List<Roost> places=[];
    MultiMeshInstance3D flock=null!;
    internal int Count=>flock.Visible?flock.Multimesh.VisibleInstanceCount:0;
    internal void Build(Node3D world){
        flock=new MultiMeshInstance3D{
            Name="Haussperlinge",ExtraCullMargin=.21f,Visible=false,
            Multimesh=new MultiMesh{TransformFormat=MultiMesh.TransformFormatEnum.Transform3D,
                UseColors=true,UseCustomData=true,Mesh=sparrow??=Model(),InstanceCount=8,VisibleInstanceCount=0}
        };
        // Custom data without an instance colour draws black in the compatibility renderer.
        for(int i=0;i<flock.Multimesh.InstanceCount;i++)flock.Multimesh.SetInstanceColor(i,Colors.White);
        world.AddChild(flock);
    }
    internal void Place(Valley v,Dictionary<int,(Node3D model,string state)> view){
        places.Clear();
        foreach(var site in v.S.Sites){
            if(site.Kind is not ("hut" or "inn" or "coop")||!view.TryGetValue(site.Id,out var house))continue;
            if(places.Count+2>flock.Multimesh.InstanceCount)break;
            float seed=Wind.Noise(v.S.Seed,site.Id,217);
            places.Add(new(house.model.Transform,site.Kind=="inn",seed,-1,site.Kind=="coop"));
            places.Add(new(house.model.Transform,site.Kind=="inn",1-seed,1,site.Kind=="coop"));
        }
    }
    internal static Transform3D Pose(bool inn,int side,float seed,float time,out float wings){
        float period=23+seed*19;
        float t=time+seed*17;
        int leg=(int)(t/period);
        float flight=Math.Clamp((t-leg*period-period+1.06f)/1.06f,0,1);
        float turn=leg%2==0?1:-1;
        float f=flight*flight*(3-2*flight);
        float travel=turn*(1-2*f);
        float arc=Sin(PI*flight);
        float x=side*(.56f+.26f*seed-.34f*travel);
        var at=Architecture.Perch(inn,x);
        wings=Mathf.SmoothStep(0,.27f,arc);
        // Take off above the cap and land parallel to the ridge. Leg and wing
        // motion use the same phase as the centre of mass.
        at.Y+=arc*(.49f+.15f*seed);
        at.Z+=side*arc*arc*.34f;
        float yaw=-side*travel*1.41f+side*.23f*seed;
        var basis=new Basis(V.Up,yaw)*new Basis(V.Right,.36f*wings*Cos(PI*flight));
        return new(basis,at);
    }

    internal static Transform3D OverRun(Transform3D pose){
        // Share the bird's takeoff, pitch, feet and wing phase. A coop
        // has a lower ridge and it is offset from the middle of the site.
        var foot=pose.Origin;
        float x=-1.071f+.58f*foot.X;
        pose.Origin=Architecture.CoopPerch(x)+(foot-Architecture.Perch(false,foot.X));
        return pose;
    }

    internal void Show(int quality,int season,string weather,float daylight,float time){
        bool awake=quality>0&&daylight>.59f&&weather is "sun" or "cloud" or "mist";
        int count=0;
        if(awake)foreach(var site in places){
            if(site.Side>0&&(quality==1||season==3||weather=="mist"))continue;
            var pose=Pose(site.Inn,site.Side,site.Seed,time,out float wings);
            if(site.Coop)pose=OverRun(pose);
            flock.Multimesh.SetInstanceTransform(count,site.Roof*pose);
            flock.Multimesh.SetInstanceCustomData(count++,new(site.Seed,wings,site.Side>0?1:0,1));
        }
        if(flock.Multimesh.VisibleInstanceCount!=count)flock.Multimesh.VisibleInstanceCount=count;
        if(flock.Visible!=(count>0))flock.Visible=count>0;
    }

    static ArrayMesh Model(){
        using var shape=new SurfaceTool();
        shape.Begin(Mesh.PrimitiveType.Triangles);
        // A spindle between two anatomical landmarks, with separate normals
        // for feathers, chest, bill and claws. Forward is local -Z.
        void Feather(V a,V b,float w,float h,string tint,int bone=0,int steps=4,int sides=7){
            var v=(b-a).Normalized();
            var x=v.Cross(Abs(v.Y)>.95f?V.Forward:V.Up).Normalized();
            var y=v.Cross(x);
            var col=new Color(tint);
            void Point(int i,int j){
                float angle=j*Mathf.Tau/sides;
                float theta=(i/(float)steps-.5f)*PI;
                var radial=x*Cos(angle)*w+y*Sin(angle)*h;
                var normal=x*Cos(angle)/w+y*Sin(angle)/h;
                shape.SetNormal((normal*Cos(theta)+v*(Sin(theta)*2/a.DistanceTo(b))).Normalized());
                shape.SetColor(col);shape.SetUV(new(bone,i/(float)steps));
                shape.AddVertex(a.Lerp(b,.5f+.5f*Sin(theta))+radial*Cos(theta));
            }
            for(int i=0;i<steps;i++)for(int j=0;j<sides;j++){
                if(i!=0){Point(i,j);Point(i+1,j);Point(i,j+1);}
                if(i+1!=steps){Point(i+1,j);Point(i+1,j+1);Point(i,j+1);}
            }
        }
        Feather(new(0,.034f,.048f),new(0,.064f,-.044f),.027f,.032f,"bca685",0,8,13);
        Feather(new(0,.049f,.052f),new(0,.074f,-.022f),.023f,.019f,"69422b",0,6,9);
        Feather(new(0,.064f,-.035f),new(0,.11f,-.037f),.022f,.023f,"78452f",1,7,12);
        Feather(new(0,.093f,-.055f),new(0,.104f,-.023f),.013f,.009f,"9c9284",1);
        Feather(new(0,.078f,-.059f),new(0,.052f,-.039f),.016f,.009f,"302921",1);
        Feather(new(0,.087f,-.052f),new(0,.083f,-.073f),.0062f,.0052f,"332823",1);
        foreach(int sign in new[]{-1,1}){
            float s=sign;
            Feather(new(s*.017f,.077f,-.052f),new(s*.016f,.077f,-.015f),.007f,.012f,"e9d8b8",1);
            Feather(new(s*.017f,.086f,-.054f),new(s*.018f,.09f,-.015f),.005f,.006f,"352c25",1);
            Feather(new(s*.02f,.089f,-.048f),new(s*.02f,.089f,-.039f),.004f,.004f,"17140f",1);
            Feather(new(s*.023f,.091f,-.047f),new(s*.023f,.091f,-.045f),.001f,.001f,"dedac5",1,3,5);
            Feather(new(s*.01f,.029f,.002f),new(s*.01f,.001f,-.005f),.002f,.002f,"9c7452",2);
            Feather(new(s*.01f,.002f,.006f),new(s*.013f,.001f,-.017f),.0015f,.0015f,"886242",2);
            for(int k=0;k<4;k++){
                float u=(k+.5f)*.25f;
                Feather(new(s*.006f,.049f,.027f),new(s*u*.018f,.042f,.102f-.007f*u),.004f,.0023f,k%2==0?"604b3d":"463831",3);
            }
            Feather(new(s*.022f,.065f,-.028f),new(s*.018f,.052f,.05f),.011f,.023f,"805336",4,6,9);
            for(int k=0;k<9;k++){
                float u=k*.125f;
                float z=.081f-.033f*u;
                Feather(new(s*.027f,.065f,-.019f),new(s*(.012f+.011f*u),.066f-.035f*u,z),
                    .007f,.0052f,k%2==0?"40352c":"755339",4);
                Feather(new(s*.031f,.076f-.017f*u,-.011f),new(s*.032f,.071f-.031f*u,.023f),
                    .0031f,.0042f,k%3==0?"e0bf8a":"aa7148",4);
            }
        }
        shape.Index();
        shape.SetMaterial(new ShaderMaterial{Shader=new Shader{Code=Plumage}});
        return shape.Commit();
    }

    const string Plumage="""
        shader_type spatial;
        render_mode diffuse_burley;
        global uniform vec4 bp_wind;
        global uniform vec4 bp_air;
        global uniform vec4 bp_light;
        mat2 spin(float v){return mat2(vec2(cos(v),sin(v)),vec2(-sin(v),cos(v)));}
        void vertex(){
            float seconds=bp_wind.w;
            float seed=INSTANCE_CUSTOM.x;
            float fly=INSTANCE_CUSTOM.y;
            float beat=sin(seconds*53.+seed*21.);
            float phase=seconds*(1.81+seed*.63)+seed*31.;
            if(UV.x>.5&&UV.x<1.5){
                vec3 neck=vec3(0.,.068,-.03);
                mat2 turn=spin(.87*tanh(2.7*sin(phase+.4*cos(phase*1.65)))*(1.-fly));
                VERTEX.xz=turn*(VERTEX.xz-neck.xz)+neck.xz;
                NORMAL.xz=turn*NORMAL.xz;
                VERTEX.y-=.006*pow(abs(sin(phase*.8)),14.);
            }else if(UV.x>1.5&&UV.x<2.5){
                VERTEX.y+=fly*.022;
            }else if(UV.x>2.5&&UV.x<3.5){
                VERTEX.y+=.007*UV.y*sin(phase*1.93);
            }else if(UV.x>3.5){
                float side=sign(VERTEX.x);
                vec3 joint=vec3(side*.022,.064,-.018);
                mat2 swing=spin(-side*fly*1.34);
                mat2 flap=spin(side*fly*(.19+beat*.94));
                VERTEX-=joint;
                VERTEX.xz=swing*VERTEX.xz;
                VERTEX.xy=flap*VERTEX.xy;
                VERTEX+=joint;
                NORMAL.xz=swing*NORMAL.xz;
                NORMAL.xy=flap*NORMAL.xy;
            }
            COLOR.rgb=mix(COLOR.rgb,COLOR.rgb*vec3(.923,.991,1.083),INSTANCE_CUSTOM.z);
        }
        void fragment(){
            vec3 c=COLOR.rgb*(1.-.076*bp_air.y);
            ALBEDO=OUTPUT_IS_SRGB?c:pow(c,vec3(2.2));
            float edge=pow(1.-abs(dot(NORMAL,VIEW)),2.);
            float rim=max(.0,dot(NORMAL,mat3(VIEW_MATRIX)*bp_light.xyz));
            vec3 vane=(vec3(.926,.681,.391)*edge*(.23+.46*rim)+c*.14)*bp_light.w;
            EMISSION=OUTPUT_IS_SRGB?vane:vane*vane;
            ROUGHNESS=.836-.136*bp_air.y;
            SPECULAR=.127;
        }
        """;
}
