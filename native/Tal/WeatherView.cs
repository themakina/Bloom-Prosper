using Godot;
using System;
using static System.MathF;

namespace Tal;

/// <summary>Local weather presentation. Farm data and the simulation clock stay with WorldView.</summary>
public partial class WeatherView : Node3D
{
    const float Period=240;
    static readonly StringName ClockUniform="clock", CoverUniform="coverage",
        SunUniform="daylight", StrengthUniform="amount";
    Camera3D eye=null!;
    MeshInstance3D rain=null!,snow=null!,horizon=null!;
    float elapsed,shower,flurry,cover;
    bool started, cloudsEnabled=true;
    internal float Rain=>shower;
    int level;
    float wetFilm;
    internal float Flash {get;private set;}
    internal float Wet(float soil)=>Math.Max(wetFilm,soil);
    internal void Configure(int level,bool clouds)
    {
        this.level=level;
        cloudsEnabled=clouds;
        float density=level switch {0=>.22f,1=>.57f,2=>.82f,_=>1};
        foreach(var layer in new[]{rain,snow})
            ((ShaderMaterial)layer.MaterialOverride).SetShaderParameter("density",density);
    }

    public void Build(Camera3D camera)
    {
        eye=camera;
        // The visibility volume follows the observer. Individual drops remain in world space.
        rain=Precipitation("Regen",5200,false);
        snow=Precipitation("Schnee",4100,true);
        horizon=CloudBand();
        AddChild(horizon);
        AddChild(rain);
        AddChild(snow);
    }

    // Each occupied metre stores the real roof transform, including on diagonal plots.
    // The shader tests the two slopes, not a box around the occupied cells.
    internal const int MapSide=72;
    readonly List<(Site Site,float Height)> panes=[];
    ImageTexture? shelter;
    internal static void MarkRoof(Image image,Site site,float baseY)
    {
        var plane=new Color((float)site.X,(float)site.Z,baseY+Architecture.GlassEave+Architecture.GlassRise,
            1+Mathf.DegToRad(site.Degrees));
        foreach(var c in site.Cells())if(c.Inside)
            image.SetPixel(c.X+MapSide/2,c.Z+MapSide/2,plane);
    }

    internal void UpdateRoofs(Valley v)
    {
        int count=0;
        bool dirty=shelter==null;
        foreach(var site in v.S.Sites){
            if(site.Kind!="glass")continue;
            var here=(site,(float)v.Elevation(site.X,site.Z));
            if(count==panes.Count){panes.Add(here);dirty=true;}
            else if(panes[count]!=here){panes[count]=here;dirty=true;}
            count++;
        }
        if(!dirty&&panes.Count==count)return;
        panes.RemoveRange(count,panes.Count-count);
        FitDrains(v);
        using var img=Image.CreateEmpty(MapSide,MapSide,false,Image.Format.Rgbaf);
        img.Fill(new(0,0,0,0));
        foreach(var (site,baseY) in panes)MarkRoof(img,site,baseY);
        if(shelter!=null){shelter.Update(img);return;}
        shelter=ImageTexture.CreateFromImage(img);
        var profile=new Vector3(Architecture.GlassWidth*.5f,Architecture.GlassDepth*.5f,2*Architecture.GlassRise/Architecture.GlassDepth);
        foreach(var layer in new[]{rain,snow}){
            var surface=(ShaderMaterial)layer.MaterialOverride;
            surface.SetShaderParameter("roof_map",shelter);
            surface.SetShaderParameter("gable",profile);
        }
    }

    MeshInstance3D? drains;
    static Shader? drip;
    float runoff;
    internal int Outlets=>panes.Count*2;
    internal bool Flowing=>drains?.Visible==true;
    internal float Runoff=>runoff;
    internal static (Vector3 point,Vector2 axis) Mouth(Site glass,float height,int sign){
        var local=Architecture.Outlet(sign);
        var (x,z)=glass.Shape.World(local.X,local.Z);
        var (u,v)=glass.Shape.World(local.X+sign,local.Z);
        return (new((float)x,height+local.Y,(float)z),new((float)(u-x),(float)(v-z)));
    }

    // One static batch across all greenhouse outlets. Velocity follows the
    // rotated pipe. Every rebound starts at the end of the falling arc.
    void FitDrains(Valley valley){
        if(panes.Count==0){
            if(drains!=null){drains.Visible=false;drains.Mesh=null;}
            return;
        }
        if(drains==null){
            drains=new MeshInstance3D{Name="Dachablauf",Visible=false,ExtraCullMargin=.55f,
                MaterialOverride=new ShaderMaterial{Shader=drip??=new Shader{Code=RunoffCode}},
                CastShadow=GeometryInstance3D.ShadowCastingSetting.Off};
            AddChild(drains);
        }
        const int stream=23;
        int count=Outlets*stream,slot=0;
        var points=new Vector3[count*4];
        var uv=new Vector2[count*4];
        var colors=new Color[count*4];
        var indices=new int[count*6];
        foreach(var (site,baseY) in panes)foreach(int side in new[]{-1,1}){
            var (point,dir)=Mouth(site,baseY,side);
            float floor=(float)valley.Elevation(point.X+dir.X*.085f,point.Z+dir.Y*.085f);
            float fall=Math.Clamp(point.Y-floor,.035f,.43f);
            for(int i=0;i<stream;i++){
                int b=slot*4,j=slot*6;
                for(int n=0;n<4;n++){
                    points[b+n]=point;
                    colors[b+n]=new(dir.X*.5f+.5f,dir.Y*.5f+.5f,fall,(i+.5f)/stream);
                    uv[b+n]=new(n%2,n/2);
                }
                indices[j]=b;indices[j+1]=b+1;indices[j+2]=b+2;
                indices[j+3]=b+2;indices[j+4]=b+1;indices[j+5]=b+3;
                slot++;
            }
        }
        drains.Mesh=Assemble(points,uv,indices,colors);
    }

    const string RunoffCode="""
        shader_type spatial;
        render_mode unshaded, cull_disabled, depth_draw_never;
        uniform float clock;
        uniform float amount;
        uniform float daylight;
        varying float opacity;
        void vertex(){
            vec3 source=VERTEX;
            vec3 axis=normalize(vec3(COLOR.r*2.-1.,0.,COLOR.g*2.-1.));
            float h=COLOR.b;
            float seed=fract(COLOR.a*41.7+dot(source.xz,vec2(.237,.43)));
            float phase=fract(clock*3.+COLOR.a+dot(source.xz,vec2(.153,.73)));
            float secs=sqrt(2.*h/9.81);
            float span=secs*mix(.24,.54,amount);
            float hit=clamp(secs*3.,.22,.84);
            float u=min(1.,phase/hit);
            float bounce=max(0.,(phase-hit)/(1.-hit));
            vec3 launch=axis*span;
            vec3 fan=axis*(.051+.047*seed)+cross(axis,vec3(0.,1.,0.))*(seed-.5)*.164;
            vec3 y=vec3(0.,1.,0.);
            VERTEX+=launch*u-y*(h*u*u)+fan*bounce+y*(.062+.17*seed)*bounce*(1.-bounce);
            vec3 eye=MAIN_CAM_INV_VIEW_MATRIX[3].xyz;
            vec3 tangent=phase<hit?normalize(launch-y*2.*u*h):normalize(fan+y*.19*(1.-2.*bounce));
            vec3 side=cross(tangent,VERTEX-eye);
            float r=(.004+amount*.011)*(1.-.52*bounce);
            VERTEX+=side/max(.001,length(side))*r*(UV.x-.5)+tangent*r*(phase<hit?2.45:.97)*(UV.y-.5);
            opacity=(.31+.46*amount)*(.46+.54*daylight)*step(seed,amount*1.65)*
                (1.-smoothstep(.72,1.,bounce))*(1.-smoothstep(8.,29.,length(eye-source)));
        }
        void fragment(){
            vec2 p=2.*(UV-.5);
            float edge=1.-smoothstep(.26,1.,dot(p,p));
            vec3 c=mix(vec3(.39,.66,.77),vec3(.95,.976,1.),smoothstep(-.4,.51,p.x));
            ALBEDO=OUTPUT_IS_SRGB?c:c*c;
            ALPHA=edge*opacity;
        }
        """;

    public void UpdateWeather(float dt,string weather,float hour,bool paused,Wind wind)
    {
        float step=paused?0:Math.Max(0,dt);
        elapsed=(elapsed+step)%Period;
        float fade=started?step*.84f:1;
        float strength=Math.Clamp(.32f+wind.Speed*.059f+.09f*Sin(.63f*elapsed)+.054f*Sin(1.07f*elapsed),.33f,1);
        shower=Mathf.MoveToward(shower,weather=="rain"?strength:0,fade);
        runoff=Mathf.MoveToward(runoff,shower,started?step*(shower>runoff?.57f:.22f):1);
        float dew=Math.Max(0,.23f-.09f*MathF.Abs(hour-6.45f));
        wetFilm=Mathf.MoveToward(wetFilm,Math.Max(dew,shower),started?step*(shower>=wetFilm?.82f:.035f):1);
        // One broad distant glow per storm pulse, with no strobing.
        float storm=weather=="rain"&&level>=2?Mathf.SmoothStep(11,17,wind.Gust):0;
        float period=elapsed%40;
        float pulse=period<17?7.6f:31.38f;
        Flash=storm*(1-Mathf.SmoothStep(.013f,.339f,MathF.Abs(period-pulse)));
        flurry=Mathf.MoveToward(flurry,weather=="snow"?1:0,fade);
        float sky=weather switch { "rain"=>.98f,"snow"=>.91f,"cloud"=>.79f,"mist"=>.59f,_=>.26f };
        cover=Mathf.MoveToward(cover,sky,started?step*.58f:1);
        started=true;

        float sun=Math.Clamp(Sin((hour-5.3f)/14*PI)*1.6f,0,1);
        UpdateLayer(rain,shower,sun);
        if(drains?.Mesh!=null)UpdateLayer(drains,level>0?runoff:0,sun);
        UpdateLayer(snow,flurry,sun);
        // Keep the translucent horizon out of the orthogonal/bird's-eye view entirely.
        var view=eye.GlobalTransform;
        float lowestPitch=Sin(Mathf.DegToRad(eye.Fov*.5f)+.04f);
        horizon.Visible=cloudsEnabled&&view.Basis.Z.Y<lowestPitch;
        if(!horizon.Visible)return;
        horizon.GlobalPosition=view.Origin;
        var cloud=(ShaderMaterial)horizon.MaterialOverride;
        cloud.SetShaderParameter(ClockUniform,elapsed);
        cloud.SetShaderParameter(CoverUniform,cover);
        cloud.SetShaderParameter(SunUniform,sun);
    }

    void UpdateLayer(MeshInstance3D layer,float strength,float daylight)
    {
        layer.Visible=strength>.001f;
        if(!layer.Visible)return;
        var material=(ShaderMaterial)layer.MaterialOverride;
        material.SetShaderParameter(ClockUniform,elapsed);
        material.SetShaderParameter(StrengthUniform,strength);
        material.SetShaderParameter(SunUniform,daylight);
    }

    static ArrayMesh Assemble(Vector3[] points,Vector2[] uv,int[] indices,Color[]? seeds=null)
    {
        using var a=new Godot.Collections.Array();
        a.Resize((int)Mesh.ArrayType.Max);
        a[(int)Mesh.ArrayType.Vertex]=points;
        a[(int)Mesh.ArrayType.TexUV]=uv;
        a[(int)Mesh.ArrayType.Index]=indices;
        if(seeds!=null)a[(int)Mesh.ArrayType.Color]=seeds;
        var mesh=new ArrayMesh();
        mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles,a);
        return mesh;
    }

    static readonly Dictionary<(int,bool),ArrayMesh> sheets=[];
    static Shader? rainfall,cloudField;
    static Texture2D? densityMap;
    static ArrayMesh Drops(int count,bool flakes)
    {
        var random=new Random(flakes?3277:1657);
        var points=new Vector3[count*4];
        var uv=new Vector2[count*4];
        var colors=new Color[count*4];
        var indices=new int[count*6];
        for(int i=0;i<count;i++){
            int b=i*4,t=i*6;
            Vector3 p=new(random.NextSingle(),random.NextSingle(),random.NextSingle());
            Color variation=new(random.NextSingle(),random.NextSingle(),random.NextSingle());
            for(int j=0;j<4;j++){
                points[b+j]=p;
                colors[b+j]=variation;
                uv[b+j]=new(j%2,j/2);
            }
            indices[t]=b;indices[t+1]=b+1;indices[t+2]=b+2;
            indices[t+3]=b+2;indices[t+4]=b+1;indices[t+5]=b+3;
        }
        return Assemble(points,uv,indices,colors);
    }

    static MeshInstance3D Precipitation(string label,int count,bool flakes)
    {
        if(!sheets.TryGetValue((count,flakes),out var mesh))sheets[(count,flakes)]=mesh=Drops(count,flakes);
        var mat=new ShaderMaterial {Shader=rainfall??=new Shader{Code=Fall}};
        mat.SetShaderParameter("flakes",flakes);
        return new(){
            Name=label,Visible=false,Mesh=mesh,MaterialOverride=mat,
            // Shader displacement can reach the camera anywhere within the playable region.
            CustomAabb=new Aabb(new(-212,-52,-212),new(424,260,424)),
            CastShadow=GeometryInstance3D.ShadowCastingSetting.Off
        };
    }

    // One static batch per type. Integer cycle counts keep all trajectories continuous
    // when the local clock wraps, even in long sessions. No per-frame geometry uploads.
    // The trade district turns in quarter turns independently from the farm.
    // Share one roof profile between particles, the cutaway floor and stock.
    internal static Vector2 DistrictAxis(int turn)=>turn switch{
        1=>Vector2.Down,2=>Vector2.Left,3=>Vector2.Up,_=>Vector2.Right
    };
    internal const string TradeRoof="""
        global uniform vec2 bp_district;
        float trade_roof(vec2 point) {
            if(max(abs(point.x),abs(point.y))<41.5)return -12.;
            vec2 p=vec2(dot(point,bp_district),dot(point,vec2(-bp_district.y,bp_district.x)));
            if(p.x>43.08&&p.x<61.92&&p.y>=-11.725&&p.y<11.975)
                return p.y< -9.975?4.515:4.68;
            if((abs(p.y-2.)<2.37&&abs(p.x-42.85)<1.)||
               (abs(p.y-9.32)<2.16&&abs(p.x-42.72)<1.215))return 3.36;
            if(abs(p.y+26.51)<14.92){
                float across=abs(abs(p.x-52.96)-4.);
                if(across<3.49)return 4.49-1.15*across/3.49;
            }
            return -12.;
        }
        float open_air(vec3 world){
            float roof=trade_roof(world.xz);
            return smoothstep(-.095,-.012,world.y-roof);
        }

        """;
    const string Fall="""
        shader_type spatial;
        render_mode unshaded, cull_disabled, depth_draw_never, fog_disabled;
        global uniform vec4 bp_wind;
        """+TradeRoof+"""
        uniform sampler2D roof_map : filter_nearest, repeat_disable;
        uniform vec3 gable;
        uniform bool flakes;
        uniform float clock;
        uniform float amount;
        uniform float density=1.0;
        uniform float daylight;
        varying float opacity;
        float outside(vec3 p,float margin) {
            vec2 uv=p.xz/vec2(textureSize(roof_map,0))+vec2(.5);
            if(any(lessThan(uv,vec2(0.)))||any(greaterThanEqual(uv,vec2(1.))))return smoothstep(.0,.11,p.y-margin-trade_roof(p.xz));
            vec4 r=textureLod(roof_map,uv,0.);
            if(r.a<.5)return 1.;
            vec2 dir=vec2(cos(r.a-1.),sin(r.a-1.));
            vec2 rel=p.xz-r.xy;
            vec2 d=abs(vec2(dot(dir,rel),dot(vec2(-dir.y,dir.x),rel)));
            if(any(greaterThan(d,gable.xy+vec2(.034))))return 1.;
            return smoothstep(.0,.11,p.y-margin-r.b+d.y*gable.z);
        }
        void vertex() {
            vec3 eye = INV_VIEW_MATRIX[3].xyz;
            vec3 anchor = eye - INV_VIEW_MATRIX[2].xyz*12.0;
            float t = clock / 240.0;
            vec3 cycles = flakes ? vec3(4.,-floor(6.+COLOR.r*5.),2.)
                                 : vec3(12.,-floor(48.+COLOR.r*29.),5.);
            vec3 raw = VERTEX * 40.0 + cycles * (40.0*t);
            vec2 air=bp_wind.xy*min(9.,bp_wind.z);
            raw.xz+=air*(.19*sin(6.283*t*18.+COLOR.g*3.)+.157*sin(6.283*t*7.));
            if (flakes) {
                float phase = 6.283185*(t*floor(26.+COLOR.g*25.)+COLOR.b);
                raw.xz += vec2(sin(phase), cos(phase*2.0)) * vec2(.43, .23);
                raw.y += sin(phase+.73)*.155;
            }
            vec3 delta = mod(raw - anchor + vec3(20.),vec3(40.))-vec3(20.);
            vec3 point = anchor + delta;
            float range_m = length(point-eye);
            float edge = max(abs(delta.x),max(abs(delta.y),abs(delta.z)));
            float visible = smoothstep(1.3,4.,range_m) * (1.-smoothstep(15.,20.,edge))
                          * smoothstep(.015,.43,point.y);
            if(visible>0. && COLOR.g<=density)
                visible*=outside(point,flakes?.038:.155+.165*COLOR.g);
            vec2 off = (UV - vec2(.5))*step(COLOR.g,density);
            if (flakes) {
                float diameter = (.022 + .031*COLOR.g) + range_m * .0014;
                point += (INV_VIEW_MATRIX[0].xyz * off.x + INV_VIEW_MATRIX[1].xyz * off.y) * diameter;
                opacity = (.36 + .53*COLOR.b) * (1.-.52*smoothstep(8.,30.,range_m));
            } else {
                vec3 tangent=normalize(vec3(air.x*.38,-9.,air.y*.38));
                vec3 side = cross(tangent,point-eye);
                side *= inversesqrt(max(.00001,dot(side,side)));
                float width = .003 + range_m * .0013;
                point += tangent * (off.y*(.31+.33*COLOR.g)) + side*(off.x*width);
                opacity = .16 + .26*COLOR.b;
            }
            opacity *= amount * visible * (.62 + .38 * daylight);
            VERTEX = point;
        }
        void fragment() {
            vec2 p = (UV-.5)*2.;
            float edge = flakes ? 1.-smoothstep(.15,1.,dot(p,p))
                                : (1.-abs(p.x))*(1.-smoothstep(.48,1.,abs(p.y)));
            vec3 tint = mix(vec3(.48,.62,.81),flakes ? vec3(.99,1.,1.) : vec3(.82,.92,1.),daylight);
            ALBEDO = OUTPUT_IS_SRGB ? tint : pow(tint,vec3(2.2));
            ALPHA = clamp(opacity*edge,0.,1.);
        }
        """;

    // A tileable, softly shaded density field for the thin strip visible just above the hills.
    // Precomputed once. Scrolling two scales costs only two texture reads per sky pixel.
    static Texture2D Density()
    {
        const int size=256;
        var random=new Random(462);
        var cloud=new float[size*size];
        float amp=.48f;
        for(int cells=4;cells<=128;cells*=2){
            var grid=new float[cells*cells];
            for(int i=0;i<grid.Length;i++)grid[i]=random.NextSingle();
            float Sample(int x,int y)=>grid[(y%cells)*cells+x%cells];
            for(int y=0;y<size;y++)for(int x=0;x<size;x++){
                float sx=x*cells/(float)size,sy=y*cells/(float)size;
                int a=(int)sx,b=(int)sy;
                float u=sx-a,v=sy-b;
                u*=u*(3-2*u);v*=v*(3-2*v);
                float low=Mathf.Lerp(Sample(a,b),Sample(a+1,b),u);
                float high=Mathf.Lerp(Sample(a,b+1),Sample(a+1,b+1),u);
                cloud[y*size+x]+=amp*Mathf.Lerp(low,high,v);
            }
            amp*=.54f;
        }
        using var field=Image.CreateEmpty(size,size,false,Image.Format.Rgba8);
        for(int y=0;y<size;y++)for(int x=0;x<size;x++){
            float v=cloud[y*size+x];
            float height=cloud[((y+4)%size)*size+x];
            field.SetPixel(x,y,new Color(v,Math.Clamp(.5f+(v-height)*1.5f,0,1),v));
        }
        field.GenerateMipmaps();
        return ImageTexture.CreateFromImage(field);
    }

    MeshInstance3D CloudBand()
    {
        const int segments=64;
        var points=new Vector3[2*(segments+1)];
        var uv=new Vector2[points.Length];
        var indices=new int[segments*6];
        const float radius=530*.82f;
        for(int i=0;i<=segments;i++){
            float t=(float)i/segments;
            int k=i*2,j=i*6;
            points[k]=new Vector3(Cos(Tau*t),-.003f,Sin(Tau*t))*radius;
            points[k+1]=points[k]+Vector3.Up*(radius*.405f);
            uv[k]=new(8*t,0);uv[k+1]=new(8*t,1);
            if(i==segments)break;
            indices[j]=k;indices[j+1]=k+1;indices[j+2]=k+2;
            indices[j+3]=k+2;indices[j+4]=k+1;indices[j+5]=k+3;
        }
        var mat=new ShaderMaterial { Shader=cloudField??=new Shader{Code=Clouds},RenderPriority=-115 };
        mat.SetShaderParameter("field",densityMap??=Density());
        return new(){
            Name="Wolken",Mesh=Assemble(points,uv,indices),MaterialOverride=mat,
            CastShadow=GeometryInstance3D.ShadowCastingSetting.Off
        };
    }

    const string Clouds="""
        shader_type spatial;
        render_mode unshaded, cull_disabled, depth_draw_never, fog_disabled;
        uniform sampler2D field : repeat_enable, filter_linear_mipmap;
        uniform float clock;
        uniform vec3 sun_dir;
        uniform vec4 sky_time;
        uniform float overcast;
        uniform float coverage;
        uniform float daylight;
        void fragment() {
            vec3 ray=normalize(-(INV_VIEW_MATRIX*vec4(VIEW,0.)).xyz);
            float horizon=clamp(1.-ray.y*3.1,0.,1.);
            float sun=max(0.,dot(ray,sun_dir));
            vec2 uv = vec2(UV.x, UV.y*.93);
            float phase = clock/240.;
            vec2 base = texture(field,uv - vec2(phase,0.)).rg;
            // Eight and seventeen repeats keep the skyline seamless without duplicating a sector.
            vec2 fine = texture(field,uv*vec2(2.125,2.) + vec2(.14-phase*3.,.38)).rg;
            float density = .77*base.r + .23*fine.r;
            float edge = mix(.66,.34,coverage);
            float clouds = smoothstep(edge-.10,edge+.18,density);
            float shading = .32*(base.g-.5) + .09*(fine.g-.5);
            vec3 top = mix(vec3(.158,.217,.34),vec3(1.,.992,.96),daylight);
            vec3 low = mix(vec3(.075,.112,.187),vec3(.586,.662,.73),daylight);
            float light = clamp(1.07-coverage*.72 + shading-.51*(density-.44),0.,1.);
            vec3 tint = mix(low,top,light) + vec3(.18,.05,-.027)*daylight*(1.-daylight)*4.;
            float rim=sky_time.y*(1.-overcast);
            vec3 air=mix(vec3(.033,.077,.156),vec3(.39,.67,.842),sky_time.x);
            air=mix(air,vec3(.54,.62,.75),sky_time.z*.66);
            air=mix(air,vec3(.86,.819,.72),horizon*sky_time.x*.63);
            air=mix(air,vec3(1.,.61,.26),rim*(.25+.74*pow(sun,5.)));
            vec2 sky_cell=floor(uv*vec2(330.,215.));
            float pin=fract(sin(dot(sky_cell,vec2(62.21,17.13)))*12437.21);
            air+=step(.997,pin)*sky_time.w*.61*smoothstep(.03,.20,ray.y);
            vec3 disc=mix(vec3(1.,.81,.49),vec3(.70,.84,1.),sky_time.w);
            air+=disc*(pow(sun,135.)*.38+pow(sun,6800.)*.86)*(1.-overcast);
            tint=mix(tint,vec3(1.,.75,.54),rim*light*.49);
            float opacity=smoothstep(.02,.14,UV.y)*(1.-smoothstep(.67,1.,UV.y));
            vec3 sky=mix(air,tint,clouds*.94);
            ALBEDO = OUTPUT_IS_SRGB ? sky : pow(sky,vec3(2.2));
            ALPHA = opacity;
        }
        """;
}

public partial class WeatherView
{
    // One instance buffer for the whole flock. These airborne visitors don't consume stock.
    MultiMeshInstance3D swifts=null!;
    float flightTime;
    internal void MakeSwifts(){
        Vector3[] body=[new(0,0,-.119f),new(-.032f,0,-.021f),new(.032f,0,-.021f),
            new(-.027f,0,.146f),new(.027f,0,.146f),new(0,0,.094f),
            new(-.127f,.009f,-.062f),new(-.254f,.01f,.058f),new(-.108f,0,.022f),
            new(.127f,.009f,-.062f),new(.254f,.01f,.058f),new(.108f,0,.022f)];
        int[] tris=[0,1,2,1,3,5,1,5,2,2,5,4,0,6,8,6,7,8,0,8,1,0,9,11,9,10,11,0,11,2];
        var mesh=Assemble(body,new Vector2[body.Length],tris);
        swifts=new MultiMeshInstance3D{
            Name="Mauersegler",ExtraCullMargin=.21f,
            Multimesh=new MultiMesh{TransformFormat=MultiMesh.TransformFormatEnum.Transform3D,Mesh=mesh,
                UseCustomData=true,InstanceCount=5},
            MaterialOverride=new ShaderMaterial{Shader=new Shader{Code="""
                shader_type spatial;
                render_mode cull_disabled, unshaded;
                void vertex(){
                    float span=max(abs(VERTEX.x)-.022,0.);
                    float flap=(INSTANCE_CUSTOM.r-.5)*1.6;
                    VERTEX.y+=sin(flap)*span;
                    VERTEX.x*=cos(flap);
                }
                void fragment(){ ALBEDO=vec3(.078,.106,.145); }
                """}}};
        AddChild(swifts);
    }
    internal void Fly(float step,string sky,int season,float day){
        swifts.Visible=season is 0 or 1&&day>.24f&&sky is "sun" or "cloud";
        if(!swifts.Visible)return;
        flightTime=(flightTime+step)%360;
        for(int i=0;i<5;i++){
            // Analytic tangent, staggered arcs and short flapping bursts between glides.
            float t=flightTime*Tau/360f*(i<3?24:19)+.13f*i+(i<3?0:PI);
            float r=14+i*1.41f,h=10.4f+.41f*i;
            var at=new Vector3(r*Cos(t),h+.8f*Sin(t*2),r*.68f*Sin(t)+2*Sin(3*t));
            var tangent=new Vector3(-r*Sin(t),1.6f*Cos(2*t),r*.68f*Cos(t)+6*Cos(3*t));
            var basis=Basis.LookingAt(tangent.Normalized(),Vector3.Up)*new Basis(Vector3.Forward,.35f*Cos(2*t));
            float beat=Sin(flightTime*Tau*(5+i/6f)+i)*Mathf.SmoothStep(-.2f,.74f,Sin(3*t+i));
            if(eye.Position.DistanceSquaredTo(at)<4)basis=basis.Scaled(Vector3.Zero);
            var position=new Transform3D(basis,at);
            if(i==0)Scout=position;
            swifts.Multimesh.SetInstanceTransform(i,position);
            swifts.Multimesh.SetInstanceCustomData(i,new(.51f+.45f*beat,0,0));
        }
    }
    internal Transform3D Scout{get;private set;}
    internal bool Applied=>swifts.Multimesh.GetInstanceTransform(0).IsEqualApprox(Scout);
    internal bool Flying=>swifts.Visible;
}
