using Godot;
namespace Tal;

public static partial class Architecture
{
    // Riparian bank, deck, boulders, reeds and fish share the town's material library.
    internal static ArrayMesh Bank(Site b,bool filter){
        var mesh=new Builder();
        mesh.Shore(b.Width,b.Depth,filter,b.Kind=="lake");
        return mesh.Finish();
    }
    internal static ArrayMesh SwimMesh(string key){
        if(!bundles.TryGetValue(key,out var product)){
            var b=new Builder();b.FishBody(key);bundles.Add(key,product=b.Finish());
        }
        return product;
    }
    sealed partial class Builder
    {
        public void FishBody(string key){
            var back=key=="carp"?new Color("97734a"):new Color("48654b");
            var fin=key=="carp"?new Color("bc7339"):new Color("65754f");
            var belly=new Color("cec6a4");
            // Nose to caudal peduncle. One continuous elliptical section per station.
            float[] length=[.172f,.14f,.092f,.04f,-.044f,-.108f,-.15f];
            float[] radius=[.003f,.019f,.031f,.036f,.03f,.014f,.009f];
            Vector3 P(int j,int i){
                float a=i*Mathf.Tau/12;
                return new(length[j],.041f+radius[j]*1.37f*Mathf.Cos(a),radius[j]*Mathf.Sin(a));
            }
            for(int j=0;j<6;j++)for(int i=0;i<12;i++){
                var a=P(j,i);var q=P(j,i+1);
                var n=(a+q)*.5f-Y*.041f;
                Panel(Coat.Lime,Vary(n.Y>=0?back:belly,.13f),new(0,n.Y,n.Z),a,q,P(j+1,i+1),P(j+1,i));
            }
            for(int side=-1;side<=1;side+=2){
                Round(new(.122f,.054f,.024f*side),.006f,.006f,shadow);
                Panel(Coat.Lime,fin,Y,new(.068f,.039f,side*.022f),new(.012f,.02f,side*.066f),new(.021f,.034f,side*.021f));
                Panel(Coat.Lime,fin,side*Z,new(-.14f,.04f,0),new(-.209f,.096f,0),new(-.193f,.041f,0),new(-.206f,.004f,0));
                Panel(Coat.Lime,back,side*Z,new(.04f,.084f,0),new(-.046f,.108f,0),new(-.093f,.055f,0));
            }
        }
        public void Shore(float w,float d,bool planted,bool publicWater){
            Vector3 Edge(float t,float scale,float h)=>PoolView.Coast(t,w,d)*scale+Y*h;
            for(int i=0;i<PoolView.Segments;i++){
                float a=i*Mathf.Tau/PoolView.Segments,b=(i+1)*Mathf.Tau/PoolView.Segments;
                var bank=Vary(new("524e38"),.12f);
                Panel(Coat.Mineral,bank,Y,Edge(a,.938f,.05f),Edge(b,.938f,.05f),Edge(b,1.02f,.153f),Edge(a,1.02f,.153f));
                Panel(Coat.Mineral,Vary(new("544c32"),.12f),Y,Edge(a,1.02f,.153f),Edge(b,1.02f,.153f),Edge(b,1.085f+.025f*MathF.Sin(13*b),-.044f),Edge(a,1.085f+.025f*MathF.Sin(13*a),-.044f));
                var p=Edge(a,1,.117f);
                if(p.Z>0&&Math.Abs(p.X)<.81f)continue;
                if(rnd.NextDouble()<.55f)
                    Round(p,Rand(.061f,.17f),Rand(.038f,.108f),Vary(stone.Darkened(.19f),.32f));
                bool dense=planted&&p.Z<0;
                if(!dense&&MathF.Cos(4*a)<.35f&&i%5!=0)continue;
                float high=dense?.91f:.36f;
                for(int j=0;j<(dense?18:8);j++){
                    var root=p+new Vector3(Rand(-.098f,.098f),0,Rand(-.098f,.098f));
                    var tip=root+new Vector3(Rand(-.14f,.14f),Rand(high*.35f,high),Rand(-.14f,.14f));
                    var color=Vary(new("819543"),.26f);
                    Leaf(root,tip,.019f,color);
                    if(dense&&j%6==0){
                        Turn(root,tip,.008f,.005f,color,Coat.Lime,5,false);
                        Turn(tip,tip+(tip-root)*.18f,.021f,.014f,Vary(new("79532e")),Coat.Lime,6);
                    }
                }
            }
            // The exposed edge yields to gravel at the water line. Keep the landing clear.
            for(int i=0;i<PoolView.Segments;i++){
                float t=i*Mathf.Tau/PoolView.Segments;
                var rim=Edge(t,1.037f,.113f);
                if(rim.Z>0&&Math.Abs(rim.X)<.76f)continue;
                if(MathF.Sin(17*t)+MathF.Cos(5*t)>.68f)continue;
                for(int k=0;k<3;k++){
                    var root=Edge(t+k*.014f,1.023f+.011f*k,.137f-k*.02f);
                    Round(root,Rand(.024f,.059f),Rand(.018f,.041f),Vary(new Color("756453"),.33f));
                }
            }
            // Larch landing, galvanized caps and anti-slip treads at the real access side.
            float inset=publicWater&&d>4?1.39f:1.04f;
            for(int side=-1;side<=1;side+=2){
                Box(.49f*side,.088f,(d-inset)*.5f,.081f,.094f,inset,old);
                float z=d*.5f-inset+.115f;
                Turn(new(.547f*side,0,z),new(.547f*side,.32f,z),.072f,.071f,old,Coat.Timber);
                Turn(new(.547f*side,.32f,z),new(.547f*side,.34f,z),.074f,.075f,zinc);
            }
            int boards=publicWater?11:8;
            for(int k=0;k<boards;k++)
                Box(0,.154f,d*.5f-(k+.5f)*inset/boards,1.23f,.044f,inset/boards-.009f,Vary(new("ad8864")));
            if(publicWater){
                float z=d*.5f-.25f;
                foreach(float x in new[]{-.89f,-1.47f})Box(x,.57f,z,.053f,1.16f,.053f,zinc,Coat.Iron);
                Box(-1.18f,1.03f,z,.743f,.417f,.056f,reflect,Coat.Iron);
                Box(-1.18f,1.03f,z+.028f,.705f,.375f,.004f,chalk,Coat.Lime);
            }
            for(int j=0;j<15;j++){
                float x=(.54f+Rand(-.125f,.14f))*.5f*w,z=Rand(-.22f,.17f)*d;
                float r=Rand(.046f,.113f);
                Turn(new(x,.114f,z),new(x,.121f,z),r,r,Vary(new("5b813e"),.2f),Coat.Lime,10);
                if(j%5==1)Round(new(x,.146f,z),.033f,.037f,new("fff2e1"));
            }
        }
    }
}

public partial class PoolView : Node3D
{
    internal const int Segments=88;
    readonly List<MultiMesh> groups=[];
    ShaderMaterial surface=null!;
    float w,d;
    int variation;
    static float Curve(float t)=>Mathf.Sign(t)*Mathf.Pow(Mathf.Abs(t),.67f);
    internal static Vector3 Coast(float t,float width,float depth){
        float shape=.829f+.033f*MathF.Sin(5*t)+.019f*MathF.Cos(11*t)+.013f*MathF.Sin(17*t);
        return new(Curve(MathF.Cos(t))*width*.5f*shape,0,Curve(MathF.Sin(t))*depth*.5f*shape);
    }
    // A material-local clock freezes ripples at the same moment as the school of fish.
    static Shader? wave;
    const string WaveCode="""
        shader_type spatial;
        render_mode cull_disabled;
        uniform float clock;
        uniform float clarity;
        uniform float day = 1.;
        uniform float rain = 0.;
        uniform int detail = 1;
        varying vec2 coord;
        varying float radial;
        void vertex(){coord=VERTEX.xz;radial=UV.x;}
        // A distinct concentric impact in each cell. Time is local, including pauses.
        float rings(vec2 pos,float off){
            vec2 patch=floor(pos);
            float rnd=fract(sin(dot(patch,vec2(12.37,77.4)))*2975.91);
            float t=fract(clock*1.74+off+rnd);
            vec2 centre=vec2(.37+.26*rnd,.44+.13*sin(6.28*rnd));
            float d=length(fract(pos)-centre);
            float delta=d-.36*t;
            return cos(delta*87.)*(1.-smoothstep(.015,.098,abs(delta)))*(1.-t);
        }
        void fragment(){
            vec2 p=coord*1.7;
            p+=vec2(.107*sin(p.y*2.7+.61*clock+p.x*1.29),.093*sin(p.x*3.1-.73*clock+p.y*.92));
            float a=sin(dot(p,vec2(1.7,7.2))+clock*1.6+sin(p.x*3.-clock*.7)*1.3);
            float b=sin(dot(p,vec2(5.3,-4.4))-clock*1.3+sin(p.y*2.7+clock*.65));
            float c=detail>0?sin(14.1*p.y+9.4*p.x+clock*2.+2.6*b):0.;
            float impact=0.;
            if(detail>1 && rain>.01){
                impact=rain*(rings(coord*2.7,0.)+.74*rings(coord*3.19+.57,.31));
                if(detail>2)impact+=rain*.53*rings(coord*5.1+3.9,.65);
            }
            if(detail>2)c+=.53*sin(31.*p.y+18.*p.x+clock*2.4+3.1*b);
            float facing=1.-clamp(abs(dot(NORMAL,VIEW)),0.,1.);
            float shore=smoothstep(.58,.99,radial+.024*a);
            float shade=1.-.51*smoothstep(.86,1.,radial+.014*b);
            vec3 deep=mix(vec3(.169,.178,.087),vec3(.049,.154,.153),clarity);
            vec3 bottom=mix(vec3(.32,.25,.139),vec3(.183,.276,.189),clarity);
            vec3 tint=mix(deep,bottom,shore)*shade;
            float fresnel=.056+.59*pow(facing,2.45);
            vec3 sky=mix(vec3(.076,.122,.21),vec3(.45,.599,.661),day);
            float sheen=(a+b+.53*c)*.018;
            float crest=smoothstep(1.72,2.65,a+b+.65*c);
            vec3 col=mix(tint,sky,(fresnel+sheen)*shade)+vec3(.067,.093,.103)*crest;
            col+=vec3(.123,.151,.151)*impact;
            ALBEDO=OUTPUT_IS_SRGB ? col : pow(max(col,vec3(0.)),vec3(2.2));
            NORMAL=normalize(NORMAL+vec3(a*.038+impact*.22,b*.05+c*.024,0.));
            METALLIC=0.;
            ROUGHNESS=.32+.14*rain-.044*c;
            SPECULAR=.48;
        }
        """;
    public static PoolView Create(Site b,bool planted,bool preview=false){
        var water=new PoolView{w=b.Width,d=b.Depth,variation=b.Id%41};
        var bank=new MeshInstance3D{Name="Ufer",Mesh=Architecture.Bank(b,planted)};
        water.AddChild(bank);
        if(b.Kind=="lake")Architecture.Sign(bank,"DORFSEE",new(b.Width<4?-.965f:-1.18f,1.035f,b.Depth*.5f-.209f),.111f,new("215a58"));
        var centre=Vector3.Up*.109f;
        using var shape=new SurfaceTool();
        shape.Begin(Mesh.PrimitiveType.Triangles);
        for(int i=0;i<Segments;i++){
            shape.SetNormal(Vector3.Up);
            shape.SetUV(Vector2.Zero);
            shape.AddVertex(centre);
            shape.SetUV(Vector2.Right);
            shape.AddVertex(centre+Coast(i*Mathf.Tau/Segments,b.Width,b.Depth));
            shape.AddVertex(centre+Coast((i+1)*Mathf.Tau/Segments,b.Width,b.Depth));
        }
        water.surface=new ShaderMaterial{Shader=wave??=new Shader{Code=WaveCode}};
        water.AddChild(new MeshInstance3D{Name="Wasser",Mesh=shape.Commit(),MaterialOverride=water.surface,
            CastShadow=GeometryInstance3D.ShadowCastingSetting.Off});
        if(preview)return water;
        foreach(var f in Fishery.Species){
            var batch=new MultiMesh{Mesh=Architecture.SwimMesh(f.Key),TransformFormat=MultiMesh.TransformFormatEnum.Transform3D,
                InstanceCount=Pool.Limit(b),VisibleInstanceCount=0};
            water.groups.Add(batch);
            water.AddChild(new MultiMeshInstance3D{Name=f.Name,Multimesh=batch,
                CastShadow=GeometryInstance3D.ShadowCastingSetting.Off});
        }
        return water;
    }
    internal int Drawn=>groups.Sum(m=>m.VisibleInstanceCount);
    int lastDetail=-1;
    float lastRain=-1,lastDay=-1;
    internal void SurfaceWeather(int detail,float rain,float day)
    {
        if(lastDetail!=detail)surface.SetShaderParameter("detail",lastDetail=detail);
        if(lastRain!=rain)surface.SetShaderParameter("rain",lastRain=rain);
        if(lastDay!=day)surface.SetShaderParameter("day",lastDay=day);
    }
    public void ShowPool(Pool pool,float time,float distance){
        surface.SetShaderParameter("clock",time);
        surface.SetShaderParameter("clarity",pool.Quality*.01f);
        int slot=0;
        for(int n=0;n<2;n++){
            var species=n==0?pool.Carp:pool.Tench;
            var group=groups[n];
            group.VisibleInstanceCount=distance>35?0:species.Total;
            for(int i=0;i<group.VisibleInstanceCount;i++,slot++){
                float a=slot*2.39996f+variation+time*(.17f+.028f*(slot%5));
                float rx=w*(.12f+.031f*(slot%5)),rz=d*(.115f+.027f*(slot%6));
                float t=.09f*Mathf.Sin(2.4f*time+slot);
                float scale=i<species.Adults?1: .37f+.4f*species.Young[i-species.Adults]/Fishery.Species[n].Growth;
                var dir=new Basis(Vector3.Up,MathF.Atan2(-rz*MathF.Cos(a),-rx*MathF.Sin(a))+t);
                var at=new Vector3(rx*MathF.Cos(a),.111f+t*.024f,rz*MathF.Sin(a));
                group.SetInstanceTransform(i,new(dir.Scaled(Vector3.One*scale),at));
            }
        }
    }
}
