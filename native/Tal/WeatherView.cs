using Godot;  // ↳ Importiert Godot
using System;  // ↳ Importiert System
using static System.MathF;  // ↳ Importiert System.MathF

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

/// <summary>Local weather presentation. Farm data and the simulation clock stay with WorldView.</summary>
public partial class WeatherView : Node3D  // ↳ Definiert die Klasse WeatherView mit Node3D
{  // ↳ Beginn von WeatherView
    const float Period=240;  // ↳ Initialisiert Period mit 240
    static readonly StringName ClockUniform="clock", CoverUniform="coverage",  // ↳ Legt ClockUniform, CoverUniform, SunUniform, StrengthUniform vom Typ StringName an
        SunUniform="daylight", StrengthUniform="amount";  // ↳ Ergänzt das Feld ClockUniform
    Camera3D eye=null!;  // ↳ Initialisiert eye mit null!
    MeshInstance3D rain=null!,snow=null!,horizon=null!;  // ↳ Legt rain, snow, horizon vom Typ MeshInstance3D an
    float elapsed,shower,flurry,cover;  // ↳ Legt elapsed, shower, flurry, cover vom Typ float an
    bool started, cloudsEnabled=true;  // ↳ Legt started, cloudsEnabled vom Typ bool an
    internal float Rain=>shower;  // ↳ Rain liefert shower
    int level;  // ↳ Legt level vom Typ int an
    float wetFilm;  // ↳ Legt wetFilm vom Typ float an
    internal float Flash {get;private set;}  // ↳ Definiert die Eigenschaft Flash vom Typ float
    internal float Wet(float soil)=>Math.Max(wetFilm,soil);  // ↳ Wet liefert den größeren Wert aus (wetFilm,soil)
    internal void Configure(int level,bool clouds)  // ↳ Definiert die Aktion Configure
    {  // ↳ Beginn von Configure
        this.level=level;  // ↳ Setzt this.level auf level
        cloudsEnabled=clouds;  // ↳ Setzt cloudsEnabled auf clouds
        float density=level switch {0=>.22f,1=>.57f,2=>.82f,_=>1};  // ↳ Initialisiert density mit den passenden Fall für level
        foreach(var layer in new[]{rain,snow})  // ↳ Verarbeitet jedes layer aus new[]{rain,snow}
            ((ShaderMaterial)layer.MaterialOverride).SetShaderParameter("density",density);  // ↳ Ruft SetShaderParameter auf
    }  // ↳ Ende von Configure

    public void Build(Camera3D camera)  // ↳ Definiert die Aktion Build
    {  // ↳ Beginn von Build
        eye=camera;  // ↳ Setzt eye auf camera
        // The visibility volume follows the observer. Individual drops remain in world space.
        rain=Precipitation("Regen",5200,false);  // ↳ Setzt rain auf Precipitation("Regen",5200,false)
        snow=Precipitation("Schnee",4100,true);  // ↳ Setzt snow auf Precipitation("Schnee",4100,true)
        horizon=CloudBand();  // ↳ Setzt horizon auf CloudBand()
        AddChild(horizon);  // ↳ Hängt horizon in den Szenenbaum ein
        AddChild(rain);  // ↳ Hängt rain in den Szenenbaum ein
        AddChild(snow);  // ↳ Hängt snow in den Szenenbaum ein
    }  // ↳ Ende von Build

    // Each occupied metre stores the real roof transform, including on diagonal plots.
    // The shader tests the two slopes, not a box around the occupied cells.
    internal const int MapSide=72;  // ↳ Initialisiert MapSide mit 72
    readonly List<(Site Site,float Height)> panes=[];  // ↳ Initialisiert panes mit []
    ImageTexture? shelter;  // ↳ Legt shelter vom Typ ImageTexture? an
    internal static void MarkRoof(Image image,Site site,float baseY)  // ↳ Definiert die Aktion MarkRoof
    {  // ↳ Beginn von MarkRoof
        var plane=new Color((float)site.X,(float)site.Z,baseY+Architecture.GlassEave+Architecture.GlassRise,  // ↳ Initialisiert plane mit ein neues Objekt vom Typ Color
            1+Mathf.DegToRad(site.Degrees));  // ↳ Übergibt 1+Mathf.DegToRad(site.Degrees)
        foreach(var c in site.Cells())if(c.Inside)  // ↳ Verarbeitet jedes c aus site.Cells()
            image.SetPixel(c.X+MapSide/2,c.Z+MapSide/2,plane);  // ↳ Ruft image.SetPixel auf
    }  // ↳ Ende von MarkRoof

    internal void UpdateRoofs(Valley v)  // ↳ Definiert die Aktion UpdateRoofs
    {  // ↳ Beginn von UpdateRoofs
        int count=0;  // ↳ Initialisiert count mit 0
        bool dirty=shelter==null;  // ↳ Initialisiert dirty mit shelter==null
        foreach(var site in v.S.Sites){  // ↳ Verarbeitet jedes site aus v.S.Sites
            if(site.Kind!="glass")continue;  // ↳ Wechselt zum nächsten Durchlauf, falls site.Kind!="glass"
            var here=(site,(float)v.Elevation(site.X,site.Z));  // ↳ Initialisiert here mit (site,(float)v.Elevation(site.X,site.Z))
            if(count==panes.Count){panes.Add(here);dirty=true;}  // ↳ Führt den Zweig aus, wenn count==panes.Count
            else if(panes[count]!=here){panes[count]=here;dirty=true;}  // ↳ Sonst gilt die Bedingung panes[count]!=here
            count++;  // ↳ Erhöht count um eins
        }  // ↳ Ende von Schleife über v.S.Sites
        if(!dirty&&panes.Count==count)return;  // ↳ Beendet den Aufruf, falls !dirty&&panes.Count==count
        panes.RemoveRange(count,panes.Count-count);  // ↳ Ruft panes.RemoveRange auf
        FitDrains(v);  // ↳ Ruft FitDrains mit v auf
        using var img=Image.CreateEmpty(MapSide,MapSide,false,Image.Format.Rgbaf);  // ↳ Initialisiert img mit Image.CreateEmpty(MapSide,MapSide,false…
        img.Fill(new(0,0,0,0));  // ↳ Ruft img.Fill mit new(0,0,0,0) auf
        foreach(var (site,baseY) in panes)MarkRoof(img,site,baseY);  // ↳ Setzt UpdateRoofs fort
        if(shelter!=null){shelter.Update(img);return;}  // ↳ Führt den Zweig aus, wenn shelter!=null
        shelter=ImageTexture.CreateFromImage(img);  // ↳ Setzt shelter auf ImageTexture.CreateFromImage(img)
        var profile=new Vector3(Architecture.GlassWidth*.5f,Architecture.GlassDepth*.5f,2*Architecture.GlassRise/Architecture.GlassDepth);  // ↳ Initialisiert profile mit ein neues Objekt vom Typ Vector3
        foreach(var layer in new[]{rain,snow}){  // ↳ Verarbeitet jedes layer aus new[]{rain,snow}
            var surface=(ShaderMaterial)layer.MaterialOverride;  // ↳ Initialisiert surface mit (ShaderMaterial)layer.MaterialOverride
            surface.SetShaderParameter("roof_map",shelter);  // ↳ Ruft surface.SetShaderParameter auf
            surface.SetShaderParameter("gable",profile);  // ↳ Ruft surface.SetShaderParameter auf
        }  // ↳ Ende von Schleife über new[]{rain,snow}
    }  // ↳ Ende von UpdateRoofs

    MeshInstance3D? drains;  // ↳ Legt drains vom Typ MeshInstance3D? an
    static Shader? drip;  // ↳ Legt drip vom Typ Shader? an
    float runoff;  // ↳ Legt runoff vom Typ float an
    internal int Outlets=>panes.Count*2;  // ↳ Outlets liefert panes.Count*2
    internal bool Flowing=>drains?.Visible==true;  // ↳ Flowing liefert drains?.Visible==true
    internal float Runoff=>runoff;  // ↳ Runoff liefert runoff
    internal static (Vector3 point,Vector2 axis) Mouth(Site glass,float height,int sign){  // ↳ Definiert Mouth mit Rückgabetyp (Vector3 point,Vector2 axis)
        var local=Architecture.Outlet(sign);  // ↳ Initialisiert local mit Architecture.Outlet(sign)
        var (x,z)=glass.Shape.World(local.X,local.Z);  // ↳ Setzt var (x,z) auf glass.Shape.World(local.X,local.Z)
        var (u,v)=glass.Shape.World(local.X+sign,local.Z);  // ↳ Setzt var (u,v) auf glass.Shape.World(local.X+sign,local.Z)
        return (new((float)x,height+local.Y,(float)z),new((float)(u-x),(float)(v-z)));  // ↳ Liefert (new((float)x,height+local.Y,(float)z),new…
    }  // ↳ Ende von Mouth

    // One static batch across all greenhouse outlets. Velocity follows the
    // rotated pipe. Every rebound starts at the end of the falling arc.
    void FitDrains(Valley valley){  // ↳ Definiert die Aktion FitDrains
        if(panes.Count==0){  // ↳ Führt den Zweig aus, wenn panes.Count==0
            if(drains!=null){drains.Visible=false;drains.Mesh=null;}  // ↳ Führt den Zweig aus, wenn drains!=null
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung panes.Count==0
        if(drains==null){  // ↳ Führt den Zweig aus, wenn drains==null
            drains=new MeshInstance3D{Name="Dachablauf",Visible=false,ExtraCullMargin=.55f,  // ↳ Setzt drains auf ein neues Objekt vom Typ MeshInstance3D
                MaterialOverride=new ShaderMaterial{Shader=drip??=new Shader{Code=RunoffCode}},  // ↳ Setzt MaterialOverride auf ein neues Objekt vom Typ ShaderMaterial
                CastShadow=GeometryInstance3D.ShadowCastingSetting.Off};  // ↳ Setzt CastShadow auf GeometryInstance3D.ShadowCastingSetting…
            AddChild(drains);  // ↳ Hängt drains in den Szenenbaum ein
        }  // ↳ Ende von Bedingung drains==null
        const int stream=23;  // ↳ Initialisiert stream mit 23
        int count=Outlets*stream,slot=0;  // ↳ Legt count, slot vom Typ int an
        var points=new Vector3[count*4];  // ↳ Initialisiert points mit new Vector3[count*4]
        var uv=new Vector2[count*4];  // ↳ Initialisiert uv mit new Vector2[count*4]
        var colors=new Color[count*4];  // ↳ Initialisiert colors mit new Color[count*4]
        var indices=new int[count*6];  // ↳ Initialisiert indices mit new int[count*6]
        foreach(var (site,baseY) in panes)foreach(int side in new[]{-1,1}){  // ↳ Setzt FitDrains fort
            var (point,dir)=Mouth(site,baseY,side);  // ↳ Setzt var (point,dir) auf Mouth(site,baseY,side)
            float floor=(float)valley.Elevation(point.X+dir.X*.085f,point.Z+dir.Y*.085f);  // ↳ Initialisiert floor mit (float)valley.Elevation(point.X+dir.X*…
            float fall=Math.Clamp(point.Y-floor,.035f,.43f);  // ↳ Initialisiert fall mit den begrenzten Wert aus (point.Y-floor,.035f,.43f)
            for(int i=0;i<stream;i++){  // ↳ Wiederholt den Schritt, solange i<stream
                int b=slot*4,j=slot*6;  // ↳ Legt b, j vom Typ int an
                for(int n=0;n<4;n++){  // ↳ Wiederholt den Schritt, solange n<4
                    points[b+n]=point;  // ↳ Setzt points[b+n] auf point
                    colors[b+n]=new(dir.X*.5f+.5f,dir.Y*.5f+.5f,fall,(i+.5f)/stream);  // ↳ Setzt colors[b+n] auf eine neue Instanz mit (dir.X*.5f+.5f,dir.Y*.5f+.5f,fall,(i+.5f…
                    uv[b+n]=new(n%2,n/2);  // ↳ Setzt uv[b+n] auf eine neue Instanz mit (n%2,n/2)
                }  // ↳ Ende von Zählschleife
                indices[j]=b;indices[j+1]=b+1;indices[j+2]=b+2;  // ↳ Setzt indices[j] auf b
                indices[j+3]=b+2;indices[j+4]=b+1;indices[j+5]=b+3;  // ↳ Setzt indices[j+3] auf b+2
                slot++;  // ↳ Erhöht slot um eins
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Schleife über new[]{-1,1}
        drains.Mesh=Assemble(points,uv,indices,colors);  // ↳ Setzt drains.Mesh auf Assemble(points,uv,indices,colors)
    }  // ↳ Ende von FitDrains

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
        """;  // ↳ Ergänzt das Feld RunoffCode

    public void UpdateWeather(float dt,string weather,float hour,bool paused,Wind wind)  // ↳ Definiert die Aktion UpdateWeather
    {  // ↳ Beginn von UpdateWeather
        float step=paused?0:Math.Max(0,dt);  // ↳ Initialisiert step mit je nach paused entweder 0 oder Math.Max(0,dt)
        elapsed=(elapsed+step)%Period;  // ↳ Setzt elapsed auf (elapsed+step)%Period
        float fade=started?step*.84f:1;  // ↳ Initialisiert fade mit je nach started entweder step*.84f oder 1
        float strength=Math.Clamp(.32f+wind.Speed*.059f+.09f*Sin(.63f*elapsed)+.054f*Sin(1.07f*elapsed),.33f,1);  // ↳ Initialisiert strength mit den begrenzten Wert aus (.32f+wind.Speed*.059f+.09f*Sin(…
        shower=Mathf.MoveToward(shower,weather=="rain"?strength:0,fade);  // ↳ Setzt shower auf Mathf.MoveToward(shower,weather=…
        runoff=Mathf.MoveToward(runoff,shower,started?step*(shower>runoff?.57f:.22f):1);  // ↳ Setzt runoff auf Mathf.MoveToward(runoff,shower…
        wetFilm=Mathf.MoveToward(wetFilm,shower,started?step*(shower>=wetFilm?.82f:.035f):1);  // ↳ Setzt wetFilm auf Mathf.MoveToward(wetFilm,shower…
        // One broad distant glow per storm pulse, with no strobing.
        float storm=weather=="rain"&&level>=2?Mathf.SmoothStep(11,17,wind.Gust):0;  // ↳ Initialisiert storm mit je nach weather=="rain"&&level>=2 entweder Mathf.SmoothStep… oder 0
        float period=elapsed%40;  // ↳ Initialisiert period mit elapsed%40
        float pulse=period<17?7.6f:31.38f;  // ↳ Initialisiert pulse mit je nach period<17 entweder 7.6f oder 31.38f
        Flash=storm*(1-Mathf.SmoothStep(.013f,.339f,MathF.Abs(period-pulse)));  // ↳ Setzt Flash auf storm*(1-Mathf.SmoothStep(.013f,.339f…
        flurry=Mathf.MoveToward(flurry,weather=="snow"?1:0,fade);  // ↳ Setzt flurry auf Mathf.MoveToward(flurry,weather=…
        float sky=weather switch { "rain"=>.98f,"snow"=>.91f,"cloud"=>.79f,"mist"=>.59f,_=>.26f };  // ↳ Initialisiert sky mit den passenden Fall für weather
        cover=Mathf.MoveToward(cover,sky,started?step*.58f:1);  // ↳ Setzt cover auf Mathf.MoveToward(cover,sky,started?step*…
        started=true;  // ↳ Setzt started auf true

        float sun=Math.Clamp(Sin((hour-5.3f)/14*PI)*1.6f,0,1);  // ↳ Initialisiert sun mit den begrenzten Wert aus (Sin((hour-5.3f)/14*PI)*1.6f,0,1)
        UpdateLayer(rain,shower,sun);  // ↳ Ruft UpdateLayer auf
        if(drains?.Mesh!=null)UpdateLayer(drains,level>0?runoff:0,sun);  // ↳ Ruft UpdateLayer auf, falls drains?.Mesh!=null
        UpdateLayer(snow,flurry,sun);  // ↳ Ruft UpdateLayer auf
        // Keep the translucent horizon out of the orthogonal/bird's-eye view entirely.
        var view=eye.GlobalTransform;  // ↳ Initialisiert view mit eye.GlobalTransform
        float lowestPitch=Sin(Mathf.DegToRad(eye.Fov*.5f)+.04f);  // ↳ Initialisiert lowestPitch mit Sin(Mathf.DegToRad(eye.Fov*.5f)+.04f)
        horizon.Visible=cloudsEnabled&&view.Basis.Z.Y<lowestPitch;  // ↳ Setzt horizon.Visible auf cloudsEnabled&&view.Basis.Z.Y<lowestPitch
        if(!horizon.Visible)return;  // ↳ Beendet den Aufruf, falls !horizon.Visible
        horizon.GlobalPosition=view.Origin;  // ↳ Setzt horizon.GlobalPosition auf view.Origin
        var cloud=(ShaderMaterial)horizon.MaterialOverride;  // ↳ Initialisiert cloud mit (ShaderMaterial)horizon.MaterialOverride
        cloud.SetShaderParameter(ClockUniform,elapsed);  // ↳ Ruft cloud.SetShaderParameter auf
        cloud.SetShaderParameter(CoverUniform,cover);  // ↳ Ruft cloud.SetShaderParameter auf
        cloud.SetShaderParameter(SunUniform,sun);  // ↳ Ruft cloud.SetShaderParameter auf
    }  // ↳ Ende von UpdateWeather

    void UpdateLayer(MeshInstance3D layer,float strength,float daylight)  // ↳ Definiert die Aktion UpdateLayer
    {  // ↳ Beginn von UpdateLayer
        layer.Visible=strength>.001f;  // ↳ Setzt layer.Visible auf strength>.001f
        if(!layer.Visible)return;  // ↳ Beendet den Aufruf, falls !layer.Visible
        var material=(ShaderMaterial)layer.MaterialOverride;  // ↳ Initialisiert material mit (ShaderMaterial)layer.MaterialOverride
        material.SetShaderParameter(ClockUniform,elapsed);  // ↳ Ruft material.SetShaderParameter auf
        material.SetShaderParameter(StrengthUniform,strength);  // ↳ Ruft material.SetShaderParameter auf
        material.SetShaderParameter(SunUniform,daylight);  // ↳ Ruft material.SetShaderParameter auf
    }  // ↳ Ende von UpdateLayer

    static ArrayMesh Assemble(Vector3[] points,Vector2[] uv,int[] indices,Color[]? seeds=null)  // ↳ Definiert Assemble mit Rückgabetyp ArrayMesh
    {  // ↳ Beginn von Assemble
        using var a=new Godot.Collections.Array();  // ↳ Initialisiert a mit ein neues Objekt vom Typ Godot.Collections.Array
        a.Resize((int)Mesh.ArrayType.Max);  // ↳ Ruft a.Resize auf
        a[(int)Mesh.ArrayType.Vertex]=points;  // ↳ Setzt a[(int)Mesh.ArrayType.Vertex] auf points
        a[(int)Mesh.ArrayType.TexUV]=uv;  // ↳ Setzt a[(int)Mesh.ArrayType.TexUV] auf uv
        a[(int)Mesh.ArrayType.Index]=indices;  // ↳ Setzt a[(int)Mesh.ArrayType.Index] auf indices
        if(seeds!=null)a[(int)Mesh.ArrayType.Color]=seeds;  // ↳ Setzt a[(int)Mesh.ArrayType.Color] auf seeds, falls seeds!=null
        var mesh=new ArrayMesh();  // ↳ Initialisiert mesh mit ein neues Objekt vom Typ ArrayMesh
        mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles,a);  // ↳ Ruft mesh.AddSurfaceFromArrays auf
        return mesh;  // ↳ Liefert mesh
    }  // ↳ Ende von Assemble

    static readonly Dictionary<(int,bool),ArrayMesh> sheets=[];  // ↳ Initialisiert sheets mit []
    static Shader? rainfall,cloudField;  // ↳ Legt rainfall, cloudField vom Typ Shader? an
    static Texture2D? densityMap;  // ↳ Legt densityMap vom Typ Texture2D? an
    static ArrayMesh Drops(int count,bool flakes)  // ↳ Definiert Drops mit Rückgabetyp ArrayMesh
    {  // ↳ Beginn von Drops
        var random=new Random(flakes?3277:1657);  // ↳ Initialisiert random mit ein neues Objekt vom Typ Random
        var points=new Vector3[count*4];  // ↳ Initialisiert points mit new Vector3[count*4]
        var uv=new Vector2[count*4];  // ↳ Initialisiert uv mit new Vector2[count*4]
        var colors=new Color[count*4];  // ↳ Initialisiert colors mit new Color[count*4]
        var indices=new int[count*6];  // ↳ Initialisiert indices mit new int[count*6]
        for(int i=0;i<count;i++){  // ↳ Wiederholt den Schritt, solange i<count
            int b=i*4,t=i*6;  // ↳ Legt b, t vom Typ int an
            Vector3 p=new(random.NextSingle(),random.NextSingle(),random.NextSingle());  // ↳ Initialisiert p mit eine neue Instanz mit (random.NextSingle(),random.NextSingle()…
            Color variation=new(random.NextSingle(),random.NextSingle(),random.NextSingle());  // ↳ Initialisiert variation mit eine neue Instanz mit (random.NextSingle(),random.NextSingle()…
            for(int j=0;j<4;j++){  // ↳ Wiederholt den Schritt, solange j<4
                points[b+j]=p;  // ↳ Setzt points[b+j] auf p
                colors[b+j]=variation;  // ↳ Setzt colors[b+j] auf variation
                uv[b+j]=new(j%2,j/2);  // ↳ Setzt uv[b+j] auf eine neue Instanz mit (j%2,j/2)
            }  // ↳ Ende von Zählschleife
            indices[t]=b;indices[t+1]=b+1;indices[t+2]=b+2;  // ↳ Setzt indices[t] auf b
            indices[t+3]=b+2;indices[t+4]=b+1;indices[t+5]=b+3;  // ↳ Setzt indices[t+3] auf b+2
        }  // ↳ Ende von Zählschleife
        return Assemble(points,uv,indices,colors);  // ↳ Liefert Assemble(points,uv,indices,colors)
    }  // ↳ Ende von Drops

    static MeshInstance3D Precipitation(string label,int count,bool flakes)  // ↳ Definiert Precipitation mit Rückgabetyp MeshInstance3D
    {  // ↳ Beginn von Precipitation
        if(!sheets.TryGetValue((count,flakes),out var mesh))sheets[(count,flakes)]=mesh=Drops(count,flakes);  // ↳ Setzt sheets[(count,flakes)] auf mesh=Drops(count,flakes), falls !sheets.TryGetValue((count,flakes),out…
        var mat=new ShaderMaterial {Shader=rainfall??=new Shader{Code=Fall}};  // ↳ Initialisiert mat mit ein neues Objekt vom Typ ShaderMaterial
        mat.SetShaderParameter("flakes",flakes);  // ↳ Ruft mat.SetShaderParameter auf
        return new(){  // ↳ Liefert eine neue Instanz mit ()
            Name=label,Visible=false,Mesh=mesh,MaterialOverride=mat,  // ↳ Setzt Name auf label
            // Shader displacement can reach the camera anywhere within the playable region.
            CustomAabb=new Aabb(new(-212,-52,-212),new(424,260,424)),  // ↳ Setzt CustomAabb auf ein neues Objekt vom Typ Aabb
            CastShadow=GeometryInstance3D.ShadowCastingSetting.Off  // ↳ Setzt CastShadow auf GeometryInstance3D.ShadowCastingSetting…
        };  // ↳ Ende von Anfangswerte
    }  // ↳ Ende von Precipitation

    // One static batch per type. Integer cycle counts keep all trajectories continuous
    // when the local clock wraps, even in long sessions. No per-frame geometry uploads.
    // The trade district turns in quarter turns independently from the farm.
    // Share one roof profile between particles, the cutaway floor and stock.
    internal static Vector2 DistrictAxis(int turn)=>turn switch{  // ↳ DistrictAxis liefert den passenden Fall für turn
        1=>Vector2.Down,2=>Vector2.Left,3=>Vector2.Up,_=>Vector2.Right  // ↳ Für 1 gilt Vector2.Down
    };  // ↳ Ende von DistrictAxis
    internal const string TradeRoof="""
        global uniform vec2 bp_district;
        global uniform float bp_district_shift;
        float trade_roof(vec2 point) {
            if(max(abs(point.x),abs(point.y))<41.5)return -12.;
            vec2 p=vec2(dot(point,bp_district),dot(point,vec2(-bp_district.y,bp_district.x))-bp_district_shift);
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

        """;  // ↳ Ergänzt das Feld TradeRoof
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
        """;  // ↳ Ergänzt das Feld Fall

    // A tileable, softly shaded density field for the thin strip visible just above the hills.
    // Precomputed once. Scrolling two scales costs only two texture reads per sky pixel.
    static Texture2D Density()  // ↳ Definiert Density mit Rückgabetyp Texture2D
    {  // ↳ Beginn von Density
        const int size=256;  // ↳ Initialisiert size mit 256
        var random=new Random(462);  // ↳ Initialisiert random mit ein neues Objekt vom Typ Random
        var cloud=new float[size*size];  // ↳ Initialisiert cloud mit new float[size*size]
        float amp=.48f;  // ↳ Initialisiert amp mit .48f
        for(int cells=4;cells<=128;cells*=2){  // ↳ Wiederholt den Schritt, solange cells<=128
            var grid=new float[cells*cells];  // ↳ Initialisiert grid mit new float[cells*cells]
            for(int i=0;i<grid.Length;i++)grid[i]=random.NextSingle();  // ↳ Wiederholt den Schritt, solange i<grid.Length
            float Sample(int x,int y)=>grid[(y%cells)*cells+x%cells];  // ↳ Definiert die lokale Funktion Sample
            for(int y=0;y<size;y++)for(int x=0;x<size;x++){  // ↳ Wiederholt den Schritt, solange y<size
                float sx=x*cells/(float)size,sy=y*cells/(float)size;  // ↳ Legt sx, sy vom Typ float an
                int a=(int)sx,b=(int)sy;  // ↳ Legt a, b vom Typ int an
                float u=sx-a,v=sy-b;  // ↳ Legt u, v vom Typ float an
                u*=u*(3-2*u);v*=v*(3-2*v);  // ↳ Multipliziert u mit u*(3-2*u)
                float low=Mathf.Lerp(Sample(a,b),Sample(a+1,b),u);  // ↳ Initialisiert low mit Mathf.Lerp(Sample(a,b),Sample(a+1,b),u)
                float high=Mathf.Lerp(Sample(a,b+1),Sample(a+1,b+1),u);  // ↳ Initialisiert high mit Mathf.Lerp(Sample(a,b+1),Sample(a+1,b+1),u…
                cloud[y*size+x]+=amp*Mathf.Lerp(low,high,v);  // ↳ Ergänzt cloud[y*size+x] um amp*Mathf.Lerp(low,high,v)
            }  // ↳ Ende von Zählschleife
            amp*=.54f;  // ↳ Multipliziert amp mit .54f
        }  // ↳ Ende von Zählschleife
        using var field=Image.CreateEmpty(size,size,false,Image.Format.Rgba8);  // ↳ Initialisiert field mit Image.CreateEmpty(size,size,false,Image…
        for(int y=0;y<size;y++)for(int x=0;x<size;x++){  // ↳ Wiederholt den Schritt, solange y<size
            float v=cloud[y*size+x];  // ↳ Initialisiert v mit cloud[y*size+x]
            float height=cloud[((y+4)%size)*size+x];  // ↳ Initialisiert height mit cloud[((y+4)%size)*size+x]
            field.SetPixel(x,y,new Color(v,Math.Clamp(.5f+(v-height)*1.5f,0,1),v));  // ↳ Ruft field.SetPixel auf
        }  // ↳ Ende von Zählschleife
        field.GenerateMipmaps();  // ↳ Ruft field.GenerateMipmaps auf
        return ImageTexture.CreateFromImage(field);  // ↳ Liefert ImageTexture.CreateFromImage(field)
    }  // ↳ Ende von Density

    MeshInstance3D CloudBand()  // ↳ Definiert CloudBand mit Rückgabetyp MeshInstance3D
    {  // ↳ Beginn von CloudBand
        const int segments=64;  // ↳ Initialisiert segments mit 64
        var points=new Vector3[2*(segments+1)];  // ↳ Initialisiert points mit new Vector3[2*(segments+1)]
        var uv=new Vector2[points.Length];  // ↳ Initialisiert uv mit new Vector2[points.Length]
        var indices=new int[segments*6];  // ↳ Initialisiert indices mit new int[segments*6]
        const float radius=530*.82f;  // ↳ Initialisiert radius mit 530*.82f
        for(int i=0;i<=segments;i++){  // ↳ Wiederholt den Schritt, solange i<=segments
            float t=(float)i/segments;  // ↳ Initialisiert t mit (float)i/segments
            int k=i*2,j=i*6;  // ↳ Legt k, j vom Typ int an
            points[k]=new Vector3(Cos(Tau*t),-.003f,Sin(Tau*t))*radius;  // ↳ Setzt points[k] auf new Vector3(Cos(Tau*t),-.003f,Sin(Tau*t)…
            points[k+1]=points[k]+Vector3.Up*(radius*.405f);  // ↳ Setzt points[k+1] auf points[k]+Vector3.Up*(radius*.405f)
            uv[k]=new(8*t,0);uv[k+1]=new(8*t,1);  // ↳ Setzt uv[k] auf eine neue Instanz mit (8*t,0)
            if(i==segments)break;  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls i==segments
            indices[j]=k;indices[j+1]=k+1;indices[j+2]=k+2;  // ↳ Setzt indices[j] auf k
            indices[j+3]=k+2;indices[j+4]=k+1;indices[j+5]=k+3;  // ↳ Setzt indices[j+3] auf k+2
        }  // ↳ Ende von Zählschleife
        var mat=new ShaderMaterial { Shader=cloudField??=new Shader{Code=Clouds},RenderPriority=-115 };  // ↳ Initialisiert mat mit ein neues Objekt vom Typ ShaderMaterial
        mat.SetShaderParameter("field",densityMap??=Density());  // ↳ Ruft mat.SetShaderParameter auf
        return new(){  // ↳ Liefert eine neue Instanz mit ()
            Name="Wolken",Mesh=Assemble(points,uv,indices),MaterialOverride=mat,  // ↳ Setzt Name auf "Wolken"
            CastShadow=GeometryInstance3D.ShadowCastingSetting.Off  // ↳ Setzt CastShadow auf GeometryInstance3D.ShadowCastingSetting…
        };  // ↳ Ende von Anfangswerte
    }  // ↳ Ende von CloudBand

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
        """;  // ↳ Ergänzt das Feld Clouds
}  // ↳ Ende von WeatherView

public partial class WeatherView  // ↳ Definiert die Klasse WeatherView
{  // ↳ Beginn von WeatherView
    // One instance buffer for the whole flock. These airborne visitors don't consume stock.
    MultiMeshInstance3D swifts=null!;  // ↳ Initialisiert swifts mit null!
    float flightTime;  // ↳ Legt flightTime vom Typ float an
    internal void MakeSwifts(){  // ↳ Definiert die Aktion MakeSwifts
        Vector3[] body=[new(0,0,-.119f),new(-.032f,0,-.021f),new(.032f,0,-.021f),  // ↳ Initialisiert body mit [new(0,0,-.119f),new(-.032f,0,-.021f),new(…
            new(-.027f,0,.146f),new(.027f,0,.146f),new(0,0,.094f),  // ↳ Ergänzt den Wert für body
            new(-.127f,.009f,-.062f),new(-.254f,.01f,.058f),new(-.108f,0,.022f),  // ↳ Ergänzt den Wert für body
            new(.127f,.009f,-.062f),new(.254f,.01f,.058f),new(.108f,0,.022f)];  // ↳ Ergänzt den Wert für body
        int[] tris=[0,1,2,1,3,5,1,5,2,2,5,4,0,6,8,6,7,8,0,8,1,0,9,11,9,10,11,0,11,2];  // ↳ Initialisiert tris mit [0,1,2,1,3,5,1,5,2,2,5,4,0,6,8,6,7,8,0,8,1…
        var mesh=Assemble(body,new Vector2[body.Length],tris);  // ↳ Initialisiert mesh mit Assemble(body,new Vector2[body.Length]…
        swifts=new MultiMeshInstance3D{  // ↳ Setzt swifts auf ein neues Objekt vom Typ MultiMeshInstance3D
            Name="Mauersegler",ExtraCullMargin=.21f,  // ↳ Setzt Name auf "Mauersegler"
            Multimesh=new MultiMesh{TransformFormat=MultiMesh.TransformFormatEnum.Transform3D,Mesh=mesh,  // ↳ Setzt Multimesh auf ein neues Objekt vom Typ MultiMesh
                UseCustomData=true,InstanceCount=5},  // ↳ Setzt UseCustomData auf true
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
                """}}};  // ↳ Ende von Anfangswerte
        AddChild(swifts);  // ↳ Hängt swifts in den Szenenbaum ein
    }  // ↳ Ende von MakeSwifts
    internal void Fly(float step,string sky,int season,float day){  // ↳ Definiert die Aktion Fly
        swifts.Visible=season is 0 or 1&&day>.24f&&sky is "sun" or "cloud";  // ↳ Setzt swifts.Visible auf season is 0 or 1&&day>.24f&&sky is "sun"…
        if(!swifts.Visible)return;  // ↳ Beendet den Aufruf, falls !swifts.Visible
        flightTime=(flightTime+step)%360;  // ↳ Setzt flightTime auf (flightTime+step)%360
        for(int i=0;i<5;i++){  // ↳ Wiederholt den Schritt, solange i<5
            // Analytic tangent, staggered arcs and short flapping bursts between glides.
            float t=flightTime*Tau/360f*(i<3?24:19)+.13f*i+(i<3?0:PI);  // ↳ Initialisiert t mit flightTime*Tau/360f*(i<3?24:19)+.13f*i+…
            float r=14+i*1.41f,h=10.4f+.41f*i;  // ↳ Legt r, h vom Typ float an
            var at=new Vector3(r*Cos(t),h+.8f*Sin(t*2),r*.68f*Sin(t)+2*Sin(3*t));  // ↳ Initialisiert at mit ein neues Objekt vom Typ Vector3
            var tangent=new Vector3(-r*Sin(t),1.6f*Cos(2*t),r*.68f*Cos(t)+6*Cos(3*t));  // ↳ Initialisiert tangent mit ein neues Objekt vom Typ Vector3
            var basis=Basis.LookingAt(tangent.Normalized(),Vector3.Up)*new Basis(Vector3.Forward,.35f*Cos(2*t));  // ↳ Initialisiert basis mit Basis.LookingAt(tangent.Normalized()…
            float beat=Sin(flightTime*Tau*(5+i/6f)+i)*Mathf.SmoothStep(-.2f,.74f,Sin(3*t+i));  // ↳ Initialisiert beat mit Sin(flightTime*Tau*(5+i/6f)+i)*Mathf…
            if(eye.Position.DistanceSquaredTo(at)<4)basis=basis.Scaled(Vector3.Zero);  // ↳ Setzt basis auf basis.Scaled(Vector3.Zero), falls eye.Position.DistanceSquaredTo(at)<4
            var position=new Transform3D(basis,at);  // ↳ Initialisiert position mit ein neues Objekt vom Typ Transform3D
            if(i==0)Scout=position;  // ↳ Setzt Scout auf position, falls i==0
            swifts.Multimesh.SetInstanceTransform(i,position);  // ↳ Ruft swifts.Multimesh.SetInstanceTransform auf
            swifts.Multimesh.SetInstanceCustomData(i,new(.51f+.45f*beat,0,0));  // ↳ Ruft swifts.Multimesh.SetInstanceCustomData auf
        }  // ↳ Ende von Zählschleife
    }  // ↳ Ende von Fly
    internal Transform3D Scout{get;private set;}  // ↳ Definiert die Eigenschaft Scout vom Typ Transform3D
    internal bool Applied=>swifts.Multimesh.GetInstanceTransform(0).IsEqualApprox(Scout);  // ↳ Applied liefert swifts.Multimesh.GetInstanceTransform(0)…
    internal bool Flying=>swifts.Visible;  // ↳ Flying liefert swifts.Visible
}  // ↳ Ende von WeatherView
