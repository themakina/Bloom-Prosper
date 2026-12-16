using Godot;
namespace Tal;

// The same winds, skylight, clock and precipitation drive both the large
// peripheral water and the fish ponds. Do not sample a viewport texture.
internal static class WaterLight
{
    public const string Code="""
        global uniform vec4 bp_light;
        global uniform vec4 bp_wind;
        global uniform vec4 bp_weather;
        global uniform float bp_reflections;
        """+WorldView.Panorama+"""
        float rings(vec2 pos,float off){
            vec2 patch=floor(pos);
            float rnd=fract(sin(dot(patch,vec2(12.37,77.4)))*2975.91);
            float t=fract(bp_wind.w*1.74+off+rnd);
            vec2 centre=vec2(.37+.26*rnd,.44+.13*sin(6.28*rnd));
            float d=length(fract(pos)-centre);
            float delta=d-.36*t;
            return cos(delta*87.)*(1.-smoothstep(.015,.098,abs(delta)))*(1.-t);
        }
        vec3 atmosphere(vec3 ray){
            float clear=1.-bp_weather.w;
            vec3 horizon=mix(vec3(.067,.092,.19),vec3(.684,.778,.798),bp_light.w);
            vec3 zenith=mix(vec3(.039,.068,.137),vec3(.19,.447,.638),bp_light.w);
            vec3 sky=mix(horizon,zenith,clamp(.11+ray.y*.97,0.,1.));
            sky=mix(sky,horizon*vec3(.82,.88,.946),bp_weather.w*.87);
            if(panoramas&&bp_reflections>.5&&bp_light.w>.05&&ray.y>0.){
                vec3 dome=read_dome(ray,bp_light.xyz,bp_weather.w,0.);
                sky=mix(sky,dome,.81*smoothstep(.03,.24,ray.y)*bp_light.w);
            }
            float line=clamp(dot(ray,normalize(bp_light.xyz+vec3(0.,.0001,0.))),0.,1.);
            return sky+vec3(1.,.87,.57)*clear*bp_light.w*(.23*pow(line,26.)+.61*pow(line,210.));
        }
        vec2 capillary(vec2 p){
            vec2 d=bp_wind.xy;
            float a=dot(d,p)*13.-bp_wind.w*3.;
            float b=dot(vec2(-d.y,d.x),p)*6.+bp_wind.w*2.74;
            return vec2(sin(a+.73*sin(b)),cos(.61*a+1.17*b))*min(.08,bp_wind.z*.0061);
        }
        """;
}

// Bake small plan views of real opaque meshes once, in local space. The
// active map follows their placement and rotation. No camera readback or
// second scene render. A live tree may lose its crown in winter.
internal sealed class GardenReflection
{
    const int Density=4,Side=72*Density;
    static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Mesh,Relief> cache=new();
    readonly record struct Stamp(Mesh Mesh,Transform3D Pose,bool Tree);
    readonly record struct Spot(Vector3 Point,Color Tint);
    sealed class Relief
    {
        public readonly List<Spot> Points=[];
        public Relief(Mesh mesh)
        {
            var box=mesh.GetAabb();
            int w=Math.Max(1,Mathf.CeilToInt(box.Size.X*Density));
            int h=Math.Max(1,Mathf.CeilToInt(box.Size.Z*Density));
            var grid=new Spot[w*h];
            Vector2 Grid(Vector3 at)=>new((at.X-box.Position.X)*Density,(at.Z-box.Position.Z)*Density);
            for(int i=0;i<mesh.GetSurfaceCount();i++){
                if(mesh.SurfaceGetMaterial(i)?.ResourceName is "Klarglas" or "Fenster")continue;
                using var arrays=mesh.SurfaceGetArrays(i);
                var p=arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array();
                var colours=arrays[(int)Mesh.ArrayType.Color].AsColorArray();
                var indices=arrays[(int)Mesh.ArrayType.Index].AsInt32Array();
                for(int k=0;k<indices.Length;k+=3){
                    int j=indices[k];
                    var a=p[j];var b=p[indices[k+1]];var c=p[indices[k+2]];
                    var o=Grid(a);var u=Grid(b)-o;var v=Grid(c)-o;
                    float det=u.Cross(v);
                    if(Math.Abs(det)<.00001f)continue;
                    int x0=Math.Max(0,Mathf.CeilToInt(o.X+Math.Min(0,Math.Min(u.X,v.X))-.5f));
                    int x1=Math.Min(w-1,Mathf.FloorToInt(o.X+Math.Max(0,Math.Max(u.X,v.X))-.5f));
                    int z0=Math.Max(0,Mathf.CeilToInt(o.Y+Math.Min(0,Math.Min(u.Y,v.Y))-.5f));
                    int z1=Math.Min(h-1,Mathf.FloorToInt(o.Y+Math.Max(0,Math.Max(u.Y,v.Y))-.5f));
                    for(int z=z0;z<=z1;z++)for(int x=x0;x<=x1;x++){
                        var d=new Vector2(x+.5f,z+.5f)-o;
                        float s=d.Cross(v)/det,t=u.Cross(d)/det;
                        if(s<0||t<0||s+t>1)continue;
                        var at=a+(b-a)*s+(c-a)*t;
                        if(at.Y<=grid[z*w+x].Point.Y)continue;
                        grid[z*w+x]=new(at,colours.Length>j?colours[j]:new Color("594b3d"));
                    }
                }
            }
            foreach(var spot in grid)if(spot.Point.Y>.13f)Points.Add(spot);
        }
    }

    // The volume needs the *underside* of a crown as well as the top.
    // Keep tree height premultiplied by coverage for interpolated gaps.
    static ImageTexture? shadows;
    static ImageTexture Shade(){
        if(shadows!=null)return shadows;
        using var img=Image.CreateEmpty(Side,Side,false,Image.Format.Rgba8);
        img.Fill(new(0,0,0,0));
        return shadows=ImageTexture.CreateFromImage(img);
    }
    public static void BindRays(ShaderMaterial material)=>material.SetShaderParameter("light_field",Shade());
    static ImageTexture? map;
    static ImageTexture Field(){
        if(map!=null)return map;
        using var img=Image.CreateEmpty(Side,Side,false,Image.Format.Rgba8);
        img.Fill(new(0,0,0,0));
        return map=ImageTexture.CreateFromImage(img);
    }
    public static void Bind(ShaderMaterial material)=>material.SetShaderParameter("neighbours",Field());
    byte[] heights=[], blockers=[];
    readonly List<Stamp> cached=[],next=[];
    internal readonly List<Vector4> Leaves=[];
    internal int Changes {get;private set;}
    internal bool Active=>heights.Length!=0;
    internal void Clear(){
        heights=[];blockers=[];
        cached.Clear();Leaves.Clear();
        next.Clear();
    }
    static int Cell(float p)=>Mathf.FloorToInt((p+36)*Density);
    internal float TopAt(Vector3 at)=>heights[(Cell(at.Z)*Side+Cell(at.X))*4+3]*20f/255-4;
    public void Update(Valley v,Dictionary<int,(Node3D model,string state)> view)
    {
        next.Clear();
        foreach(var site in v.S.Sites){
            bool tree=site.Kind is "wood" or "apple";
            if(!tree&&site.Kind is not ("hut" or "house" or "inn" or "shed" or "coop" or "kitchen" or "market" or "stand" or "well" or "terrace"))continue;
            if(!view.TryGetValue(site.Id,out var entry))continue;
            var model=entry.model;
            if(tree){
                if(model.GetNodeOrNull<MeshInstance3D>("Laub") is {} crown)
                    next.Add(new(crown.Mesh,model.Transform*crown.Transform,true));
            }else if(model is MeshInstance3D building)next.Add(new(building.Mesh,model.Transform,false));
        }
        if(Active&&cached.SequenceEqual(next))return;
        cached.Clear();Leaves.Clear();cached.AddRange(next);
        if(Active){Array.Clear(heights);Array.Clear(blockers);}
        else {heights=new byte[Side*Side*4];blockers=new byte[heights.Length];}
        foreach(var (mesh,pose,tree) in next){
            float bottom=0;
            if(tree){
                var canopy=pose*mesh.GetAabb();
                bottom=canopy.Position.Y;
                var top=canopy.GetCenter()+Vector3.Up*(canopy.Size.Y*.31f);
                Leaves.Add(new(top.X,top.Y,top.Z,.235f*(canopy.Size.X+canopy.Size.Z)));
            }
            byte under=(byte)Math.Clamp(Mathf.RoundToInt((bottom+4)*12.75f),0,255);
            foreach(var spot in cache.GetValue(mesh,static m=>new Relief(m)).Points){
                var p=pose*spot.Point;
                int x=Cell(p.X),z=Cell(p.Z);
                if((uint)x>=Side||(uint)z>=Side)continue;
                int j=(z*Side+x)*4;
                int y=Math.Clamp(Mathf.RoundToInt((p.Y+4)*12.75f),0,255);
                if(tree){
                    blockers[j]=(byte)Math.Max(y,blockers[j]);
                    blockers[j+1]=blockers[j+2]==0?under:Math.Min(under,blockers[j+1]);
                    blockers[j+2]=255;
                }else blockers[j+3]=(byte)Math.Max(y,blockers[j+3]);
                if(y<=heights[j+3])continue;
                Color ink=spot.Tint.Lerp(tree?new("456139"):new("866949"),tree?.32f:.43f);
                heights[j]=(byte)ink.R8;heights[j+1]=(byte)ink.G8;heights[j+2]=(byte)ink.B8;heights[j+3]=(byte)y;
            }
        }
        using var image=Image.CreateFromData(Side,Side,false,Image.Format.Rgba8,heights);
        Field().Update(image);
        using var light=Image.CreateFromData(Side,Side,false,Image.Format.Rgba8,blockers);
        Shade().Update(light);
        Changes++;
    }

    public const string Cast="""
        uniform sampler2D neighbours : repeat_disable, filter_linear;
        vec3 garden_mirror(vec3 p,vec3 ray,vec3 sky){
            if(bp_reflections<1.5||ray.y>.87||ray.y<-.79)return sky;
            float quality=step(2.5,bp_reflections);
            vec3 tint=sky;
            float light=0.;
            for(int i=0;i<12;i++){
                if(i==7&&quality<.5)break;
                float r=float(i)*mix(1.63,1.,quality);
                float t=.87+r*(.523+.129*r);
                vec3 at=p+ray*t;
                if(max(abs(at.x),abs(at.z))>=35.9)break;
                vec4 hit=textureLod(neighbours,at.xz/72.+.5,0.);
                float roof=hit.a*20.-4.;
                float mirror_mask=smoothstep(-.19,.28,roof-at.y)*smoothstep(.082,.18,hit.a);
                if(mirror_mask<=light)continue;
                float shade=.441+.174*smoothstep(-.1,1.56,at.y)+.123*smoothstep(-1.,0.,at.y-roof);
                tint=mix(tint,hit.rgb*shade,(mirror_mask-light)*.89*(1.-smoothstep(10.,25.,t)));
                light=mirror_mask;
                if(light>.976)break;
            }
            return tint;
        }
        """;
}
