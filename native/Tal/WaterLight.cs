using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// The same winds, skylight, clock and precipitation drive both the large
// peripheral water and the fish ponds. Do not sample a viewport texture.
internal static class WaterLight  // ↳ Definiert die Klasse WaterLight
{  // ↳ Beginn von WaterLight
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
        """;  // ↳ Ergänzt das Feld Code
}  // ↳ Ende von WaterLight

// Bake small plan views of real opaque meshes once, in local space. The
// active map follows their placement and rotation. No camera readback or
// second scene render. A live tree may lose its crown in winter.
internal sealed class GardenReflection  // ↳ Definiert die Klasse GardenReflection
{  // ↳ Beginn von GardenReflection
    const int Density=4,Side=72*Density;  // ↳ Legt Density, Side vom Typ int an
    static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Mesh,Relief> cache=new();  // ↳ Initialisiert cache mit eine neue Instanz mit ()
    readonly record struct Stamp(Mesh Mesh,Transform3D Pose,bool Tree);  // ↳ Definiert den Datensatz Stamp
    readonly record struct Spot(Vector3 Point,Color Tint);  // ↳ Definiert den Datensatz Spot
    sealed class Relief  // ↳ Definiert die Klasse Relief
    {  // ↳ Beginn von Relief
        public readonly List<Spot> Points=[];  // ↳ Initialisiert Points mit []
        public Relief(Mesh mesh)  // ↳ Initialisiert eine Instanz von Relief
        {  // ↳ Beginn von Relief
            var box=mesh.GetAabb();  // ↳ Initialisiert box mit mesh.GetAabb()
            int w=Math.Max(1,Mathf.CeilToInt(box.Size.X*Density));  // ↳ Initialisiert w mit den größeren Wert aus (1,Mathf.CeilToInt(box.Size.X*Density))
            int h=Math.Max(1,Mathf.CeilToInt(box.Size.Z*Density));  // ↳ Initialisiert h mit den größeren Wert aus (1,Mathf.CeilToInt(box.Size.Z*Density))
            var grid=new Spot[w*h];  // ↳ Initialisiert grid mit new Spot[w*h]
            Vector2 Grid(Vector3 at)=>new((at.X-box.Position.X)*Density,(at.Z-box.Position.Z)*Density);  // ↳ Definiert die lokale Funktion Grid
            for(int i=0;i<mesh.GetSurfaceCount();i++){  // ↳ Wiederholt den Schritt, solange i<mesh.GetSurfaceCount()
                if(mesh.SurfaceGetMaterial(i)?.ResourceName is "Klarglas" or "Fenster")continue;  // ↳ Wechselt zum nächsten Durchlauf, falls mesh.SurfaceGetMaterial(i)?.ResourceName…
                using var arrays=mesh.SurfaceGetArrays(i);  // ↳ Initialisiert arrays mit mesh.SurfaceGetArrays(i)
                var p=arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array();  // ↳ Initialisiert p mit arrays[(int)Mesh.ArrayType.Vertex]…
                var colours=arrays[(int)Mesh.ArrayType.Color].AsColorArray();  // ↳ Initialisiert colours mit arrays[(int)Mesh.ArrayType.Color]…
                var indices=arrays[(int)Mesh.ArrayType.Index].AsInt32Array();  // ↳ Initialisiert indices mit arrays[(int)Mesh.ArrayType.Index]…
                for(int k=0;k<indices.Length;k+=3){  // ↳ Wiederholt den Schritt, solange k<indices.Length
                    int j=indices[k];  // ↳ Initialisiert j mit indices[k]
                    var a=p[j];var b=p[indices[k+1]];var c=p[indices[k+2]];  // ↳ Initialisiert a mit p[j]
                    var o=Grid(a);var u=Grid(b)-o;var v=Grid(c)-o;  // ↳ Initialisiert o mit Grid(a)
                    float det=u.Cross(v);  // ↳ Initialisiert det mit u.Cross(v)
                    if(Math.Abs(det)<.00001f)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls Math.Abs(det)<.00001f
                    int x0=Math.Max(0,Mathf.CeilToInt(o.X+Math.Min(0,Math.Min(u.X,v.X))-.5f));  // ↳ Initialisiert x0 mit den größeren Wert aus (0,Mathf.CeilToInt(o.X+Math.Min(0,Math.Min…
                    int x1=Math.Min(w-1,Mathf.FloorToInt(o.X+Math.Max(0,Math.Max(u.X,v.X))-.5f));  // ↳ Initialisiert x1 mit den kleineren Wert aus (w-1,Mathf.FloorToInt(o.X+Math.Max(0,Math…
                    int z0=Math.Max(0,Mathf.CeilToInt(o.Y+Math.Min(0,Math.Min(u.Y,v.Y))-.5f));  // ↳ Initialisiert z0 mit den größeren Wert aus (0,Mathf.CeilToInt(o.Y+Math.Min(0,Math.Min…
                    int z1=Math.Min(h-1,Mathf.FloorToInt(o.Y+Math.Max(0,Math.Max(u.Y,v.Y))-.5f));  // ↳ Initialisiert z1 mit den kleineren Wert aus (h-1,Mathf.FloorToInt(o.Y+Math.Max(0,Math…
                    for(int z=z0;z<=z1;z++)for(int x=x0;x<=x1;x++){  // ↳ Wiederholt den Schritt, solange z<=z1
                        var d=new Vector2(x+.5f,z+.5f)-o;  // ↳ Initialisiert d mit new Vector2(x+.5f,z+.5f)-o
                        float s=d.Cross(v)/det,t=u.Cross(d)/det;  // ↳ Legt s, t vom Typ float an
                        if(s<0||t<0||s+t>1)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls s<0||t<0||s+t>1
                        var at=a+(b-a)*s+(c-a)*t;  // ↳ Initialisiert at mit a+(b-a)*s+(c-a)*t
                        if(at.Y<=grid[z*w+x].Point.Y)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls at.Y<=grid[z*w+x].Point.Y
                        grid[z*w+x]=new(at,colours.Length>j?colours[j]:new Color("594b3d"));  // ↳ Setzt grid[z*w+x] auf eine neue Instanz mit (at,colours.Length>j?colours[j]:new Color…
                    }  // ↳ Ende von Zählschleife
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Zählschleife
            foreach(var spot in grid)if(spot.Point.Y>.13f)Points.Add(spot);  // ↳ Verarbeitet jedes spot aus grid
        }  // ↳ Ende von Relief
    }  // ↳ Ende von Relief

    // The volume needs the *underside* of a crown as well as the top.
    // Keep tree height premultiplied by coverage for interpolated gaps.
    static ImageTexture? shadows;  // ↳ Legt shadows vom Typ ImageTexture? an
    static ImageTexture Shade(){  // ↳ Definiert Shade mit Rückgabetyp ImageTexture
        if(shadows!=null)return shadows;  // ↳ Liefert shadows, falls shadows!=null
        using var img=Image.CreateEmpty(Side,Side,false,Image.Format.Rgba8);  // ↳ Initialisiert img mit Image.CreateEmpty(Side,Side,false,Image…
        img.Fill(new(0,0,0,0));  // ↳ Ruft img.Fill mit new(0,0,0,0) auf
        return shadows=ImageTexture.CreateFromImage(img);  // ↳ Liefert shadows=ImageTexture.CreateFromImage(img)
    }  // ↳ Ende von Shade
    public static void BindRays(ShaderMaterial material)=>material.SetShaderParameter("light_field",Shade());  // ↳ BindRays liefert material.SetShaderParameter("light_field"…
    static ImageTexture? map;  // ↳ Legt map vom Typ ImageTexture? an
    static ImageTexture Field(){  // ↳ Definiert Field mit Rückgabetyp ImageTexture
        if(map!=null)return map;  // ↳ Liefert map, falls map!=null
        using var img=Image.CreateEmpty(Side,Side,false,Image.Format.Rgba8);  // ↳ Initialisiert img mit Image.CreateEmpty(Side,Side,false,Image…
        img.Fill(new(0,0,0,0));  // ↳ Ruft img.Fill mit new(0,0,0,0) auf
        return map=ImageTexture.CreateFromImage(img);  // ↳ Liefert map=ImageTexture.CreateFromImage(img)
    }  // ↳ Ende von Field
    public static void Bind(ShaderMaterial material)=>material.SetShaderParameter("neighbours",Field());  // ↳ Bind liefert material.SetShaderParameter("neighbours"…
    byte[] heights=[], blockers=[];  // ↳ Legt heights, blockers vom Typ byte[] an
    readonly List<Stamp> cached=[],next=[];  // ↳ Legt cached, next vom Typ List<Stamp> an
    internal readonly List<Vector4> Leaves=[];  // ↳ Initialisiert Leaves mit []
    internal int Changes {get;private set;}  // ↳ Definiert die Eigenschaft Changes vom Typ int
    internal bool Active=>heights.Length!=0;  // ↳ Active liefert heights.Length!=0
    internal void Clear(){  // ↳ Definiert die Aktion Clear
        heights=[];blockers=[];  // ↳ Setzt heights auf []
        cached.Clear();Leaves.Clear();  // ↳ Leert cached
        next.Clear();  // ↳ Leert next
    }  // ↳ Ende von Clear
    static int Cell(float p)=>Mathf.FloorToInt((p+36)*Density);  // ↳ Cell liefert Mathf.FloorToInt((p+36)*Density)
    internal float TopAt(Vector3 at)=>heights[(Cell(at.Z)*Side+Cell(at.X))*4+3]*20f/255-4;  // ↳ TopAt liefert heights[(Cell(at.Z)*Side+Cell(at.X))*4+3…
    public void Update<TState>(Valley v,Dictionary<int,(Node3D model,TState state)> view)  // ↳ Liest für Spiegelungen nur die aktuellen Modellknoten.
    {  // ↳ Beginn von Update
        next.Clear();  // ↳ Leert next
        foreach(var site in v.S.Sites){  // ↳ Verarbeitet jedes site aus v.S.Sites
            bool tree=site.Kind is "wood" or "apple";  // ↳ Initialisiert tree mit site.Kind is "wood" or "apple"
            if(!tree&&site.Kind is not ("hut" or "house" or "inn" or "shed" or "coop" or "kitchen" or "market" or "stand" or "well" or "terrace" or "parasol"))continue;  // ↳ Ein versetztes Schirmdach spiegelt sich am eigenen Ort und mit seiner Drehung im Wasser.
            if(!view.TryGetValue(site.Id,out var entry))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !view.TryGetValue(site.Id,out var entry)
            var model=entry.model;  // ↳ Initialisiert model mit entry.model
            if(tree){  // ↳ Führt den Zweig aus, wenn tree
                if(model.GetNodeOrNull<MeshInstance3D>("Laub") is {} crown)  // ↳ Ergänzt new(crown.Mesh,model… in next, falls model.GetNodeOrNull<MeshInstance3D>…
                    next.Add(new(crown.Mesh,model.Transform*crown.Transform,true));  // ↳ Ergänzt new(crown.Mesh,model… in next
            }else if(model is MeshInstance3D building)next.Add(new(building.Mesh,model.Transform,false));  // ↳ Ende von Bedingung tree
        }  // ↳ Ende von Schleife über v.S.Sites
        if(Active&&cached.SequenceEqual(next))return;  // ↳ Beendet den Aufruf, falls Active&&cached.SequenceEqual(next)
        cached.Clear();Leaves.Clear();cached.AddRange(next);  // ↳ Leert cached
        if(Active){Array.Clear(heights);Array.Clear(blockers);}  // ↳ Führt den Zweig aus, wenn Active
        else {heights=new byte[Side*Side*4];blockers=new byte[heights.Length];}  // ↳ Führt den Alternativzweig aus
        foreach(var (mesh,pose,tree) in next){  // ↳ Setzt Update fort
            float bottom=0;  // ↳ Initialisiert bottom mit 0
            if(tree){  // ↳ Führt den Zweig aus, wenn tree
                var canopy=pose*mesh.GetAabb();  // ↳ Initialisiert canopy mit pose*mesh.GetAabb()
                bottom=canopy.Position.Y;  // ↳ Setzt bottom auf canopy.Position.Y
                var top=canopy.GetCenter()+Vector3.Up*(canopy.Size.Y*.31f);  // ↳ Initialisiert top mit canopy.GetCenter()+Vector3.Up*(canopy.Size…
                Leaves.Add(new(top.X,top.Y,top.Z,.235f*(canopy.Size.X+canopy.Size.Z)));  // ↳ Ergänzt new(top.X,top.Y,top.Z,.235f*… in Leaves
            }  // ↳ Ende von Bedingung tree
            byte under=(byte)Math.Clamp(Mathf.RoundToInt((bottom+4)*12.75f),0,255);  // ↳ Initialisiert under mit (byte)Math.Clamp(Mathf.RoundToInt((bottom…
            foreach(var spot in cache.GetValue(mesh,static m=>new Relief(m)).Points){  // ↳ Verarbeitet jedes spot aus cache.GetValue(mesh,static m=>new Relief(m…
                var p=pose*spot.Point;  // ↳ Initialisiert p mit pose*spot.Point
                int x=Cell(p.X),z=Cell(p.Z);  // ↳ Legt x, z vom Typ int an
                if((uint)x>=Side||(uint)z>=Side)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls (uint)x>=Side||(uint)z>=Side
                int j=(z*Side+x)*4;  // ↳ Initialisiert j mit (z*Side+x)*4
                int y=Math.Clamp(Mathf.RoundToInt((p.Y+4)*12.75f),0,255);  // ↳ Initialisiert y mit den begrenzten Wert aus (Mathf.RoundToInt((p.Y+4)*12.75f),0,255)
                if(tree){  // ↳ Führt den Zweig aus, wenn tree
                    blockers[j]=(byte)Math.Max(y,blockers[j]);  // ↳ Setzt blockers[j] auf (byte)Math.Max(y,blockers[j])
                    blockers[j+1]=blockers[j+2]==0?under:Math.Min(under,blockers[j+1]);  // ↳ Setzt blockers[j+1] auf je nach blockers[j+2]==0 entweder under oder Math.Min(under…
                    blockers[j+2]=255;  // ↳ Setzt blockers[j+2] auf 255
                }else blockers[j+3]=(byte)Math.Max(y,blockers[j+3]);  // ↳ Ende von Bedingung tree
                if(y<=heights[j+3])continue;  // ↳ Wechselt zum nächsten Durchlauf, falls y<=heights[j+3]
                Color ink=spot.Tint.Lerp(tree?new("456139"):new("866949"),tree?.32f:.43f);  // ↳ Initialisiert ink mit spot.Tint.Lerp(tree?new("456139"):new…
                heights[j]=(byte)ink.R8;heights[j+1]=(byte)ink.G8;heights[j+2]=(byte)ink.B8;heights[j+3]=(byte)y;  // ↳ Setzt heights[j] auf (byte)ink.R8
            }  // ↳ Ende von Schleife über cache.GetValue(mesh,static m…
        }  // ↳ Ende von Update
        using var image=Image.CreateFromData(Side,Side,false,Image.Format.Rgba8,heights);  // ↳ Initialisiert image mit Image.CreateFromData(Side,Side,false,Image…
        Field().Update(image);  // ↳ Ruft Field().Update mit image auf
        using var light=Image.CreateFromData(Side,Side,false,Image.Format.Rgba8,blockers);  // ↳ Initialisiert light mit Image.CreateFromData(Side,Side,false,Image…
        Shade().Update(light);  // ↳ Ruft Shade().Update mit light auf
        Changes++;  // ↳ Erhöht Changes um eins
    }  // ↳ Ende von Update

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
        """;  // ↳ Ergänzt das Feld Cast
}  // ↳ Ende von GardenReflection
