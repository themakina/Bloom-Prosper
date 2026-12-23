using Godot;  // ↳ Importiert Godot
using Choice=Tal.VisualSettings.Key;  // ↳ Verwendet Choice als Kürzel für Tal.VisualSettings.Key
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Composites opaque 3D only. Glass, precipitation, labels and the independent
// CanvasLayer are drawn afterwards. No frame history or CPU readback is needed.
internal sealed class LensPass  // ↳ Definiert die Klasse LensPass
{  // ↳ Beginn von LensPass
    MeshInstance3D? quad;  // ↳ Legt quad vom Typ MeshInstance3D? an
    ShaderMaterial? material;  // ↳ Legt material vom Typ ShaderMaterial? an
    static Shader? filter,colourFilter;  // ↳ Legt filter, colourFilter vom Typ Shader? an
    internal bool DepthPass=>quad?.Visible==true&&material?.Shader==filter;  // ↳ DepthPass liefert quad?.Visible==true&&material?.Shader=…
    bool useFocus,useMotion;  // ↳ Legt useFocus, useMotion vom Typ bool an
    int airQuality;  // ↳ Legt airQuality vom Typ int an
    Vector3 layer=new(-1,-1,-1);  // ↳ Initialisiert layer mit eine neue Instanz mit (-1,-1,-1)
    public float Density=>Math.Max(0,layer.X);  // ↳ Density liefert den größeren Wert aus (0,layer.X)
    public void Air(float haze,float mist){  // ↳ Definiert die Aktion Air
        if(material==null)return;  // ↳ Beendet den Aufruf, falls material==null
        var next=new Vector3(airQuality==0?0:Math.Max(haze,mist),mist,airQuality);  // ↳ Initialisiert next mit ein neues Objekt vom Typ Vector3
        if(next.DistanceSquaredTo(layer)<.00001f)return;  // ↳ Beendet den Aufruf, falls next.DistanceSquaredTo(layer)<.00001f
        material.SetShaderParameter("aerosol",next);  // ↳ Ruft material.SetShaderParameter auf
        layer=next;  // ↳ Setzt layer auf next
    }  // ↳ Ende von Air
    // Share of the golden grade for bright mornings and late afternoons.
    // Noon, dusk, overcast skies and snow stay neutral.
    // Die tiefe Sonne vor dem Untergang erhält ebenfalls einen Goldton (BP-103.06).
    float golden=-1;  // ↳ Initialisiert golden mit -1
    public void Golden(float amount){  // ↳ Definiert die Aktion Golden
        if(material==null||Mathf.Abs(amount-golden)<.002f)return;  // ↳ Beendet den Aufruf, falls material==null||Mathf.Abs(amount-golden…
        material.SetShaderParameter("golden_hour",amount);  // ↳ Ruft material.SetShaderParameter auf
        golden=amount;  // ↳ Setzt golden auf amount
    }  // ↳ Ende von Golden
    Vector3 lastAim;  // ↳ Legt lastAim vom Typ Vector3 an
    float lastDistance=-1;  // ↳ Initialisiert lastDistance mit -1

    internal void Configure(Camera3D camera,VisualSettings cfg)  // ↳ Definiert die Aktion Configure
    {  // ↳ Beginn von Configure
        // In Compatibility 4.5.1 the scaled depth copy can leave the GL
        // framebuffer incomplete. Keep the scene at the requested scale and
        // compile out only the depth reads. Native fog and shadows remain.
        bool colourOnly=cfg.ScaledGl;  // ↳ Initialisiert colourOnly mit cfg.ScaledGl
        useFocus=!colourOnly&&cfg[Choice.Focus]!=0;  // ↳ Setzt useFocus auf !colourOnly&&cfg[Choice.Focus]!=0
        useMotion=cfg[Choice.Motion]!=0;  // ↳ Setzt useMotion auf cfg[Choice.Motion]!=0
        airQuality=colourOnly||cfg[Choice.Fog]==0?0:cfg[Choice.Lighting]+(cfg.Profile==5&&cfg[Choice.Lighting]==3?1:0);  // ↳ Setzt airQuality auf je nach colourOnly||cfg[Choice… entweder 0 oder cfg[Choice…
        bool enabled=airQuality>0||!colourOnly&&cfg[Choice.Occlusion]>0||cfg[Choice.Grade]>0||useFocus||useMotion;  // ↳ Initialisiert enabled mit airQuality>0||!colourOnly&&cfg[Choice…
        if(!enabled&&quad==null)return;  // ↳ Beendet den Aufruf, falls !enabled&&quad==null
        Shader shader=colourOnly?(colourFilter??=new Shader{Code="#define COLOUR_ONLY\n"+Code}):(filter??=new Shader{Code=Code});  // ↳ Initialisiert shader mit je nach colourOnly entweder (colourFilter??… oder (filter??=new…
        if(quad==null){  // ↳ Führt den Zweig aus, wenn quad==null
            material=new(){Shader=shader,RenderPriority=-126};  // ↳ Setzt material auf eine neue Instanz mit ()
            GardenReflection.BindRays(material);  // ↳ Ruft GardenReflection.BindRays mit material auf
            BloomAtmosphere.Bind(material);  // ↳ Ruft BloomAtmosphere.Bind mit material auf
            material.SetShaderParameter("haze_map",WeatherView.CloudNoise);  // ↳ Ruft material.SetShaderParameter auf
            quad=new(){  // ↳ Setzt quad auf eine neue Instanz mit ()
                Mesh=new QuadMesh{Size=new Vector2(2,2),FlipFaces=true},  // ↳ Setzt Mesh auf ein neues Objekt vom Typ QuadMesh
                Position=Vector3.Forward,MaterialOverride=material,  // ↳ Setzt Position auf Vector3.Forward
                IgnoreOcclusionCulling=true,ExtraCullMargin=900,Name="Szenenlicht",  // ↳ Setzt IgnoreOcclusionCulling auf true
                CastShadow=GeometryInstance3D.ShadowCastingSetting.Off  // ↳ Setzt CastShadow auf GeometryInstance3D.ShadowCastingSetting…
            };  // ↳ Ende von Anfangswerte
            camera.AddChild(quad);  // ↳ Hängt quad in den Szenenbaum ein
        }  // ↳ Ende von Bedingung quad==null
        if(material!.Shader!=shader){  // ↳ Führt den Zweig aus, wenn material!.Shader!=shader
            material.Shader=shader;Array.Clear(submitted);  // ↳ Setzt material.Shader auf shader
            GardenReflection.BindRays(material);  // ↳ Ruft GardenReflection.BindRays mit material auf
            BloomAtmosphere.Bind(material);  // ↳ Ruft BloomAtmosphere.Bind mit material auf
            material.SetShaderParameter("haze_map",WeatherView.CloudNoise);  // ↳ Ruft material.SetShaderParameter auf
            layer=new(-1,-1,-1);golden=-1;  // ↳ Setzt layer auf eine neue Instanz mit (-1,-1,-1)
        }  // ↳ Ende von Bedingung material!.Shader!=shader
        quad.Visible=enabled;  // ↳ Setzt quad.Visible auf enabled
        material!.SetShaderParameter("ao_level",cfg[Choice.Occlusion]);  // ↳ Ruft material!.SetShaderParameter auf
        material.SetShaderParameter("grade",cfg[Choice.Grade]);  // ↳ Ruft material.SetShaderParameter auf
        material.SetShaderParameter("bloom_amount",VisualSettings.Forward?0f:cfg[Choice.Glow]*.5f);  // ↳ Ruft material.SetShaderParameter auf
        material.SetShaderParameter("foliage_filter",!VisualSettings.Forward&&cfg[Choice.Samples]>0?cfg[Choice.Detail]/3f:0f);  // ↳ Ruft material.SetShaderParameter auf
        material.SetShaderParameter("motion",Vector2.Zero);  // ↳ Ruft material.SetShaderParameter auf
        material.SetShaderParameter("focal_distance",-1f);  // ↳ Ruft material.SetShaderParameter auf
        lastDistance=-1;lastAim=camera.GlobalBasis.Z;  // ↳ Setzt lastDistance auf -1
    }  // ↳ Ende von Configure

    internal void Frame(Camera3D camera,float distance,bool photo,float dt)  // ↳ Definiert die Aktion Frame
    {  // ↳ Beginn von Frame
        if(quad?.Visible!=true)return;  // ↳ Beendet den Aufruf, falls quad?.Visible!=true
        float focus=useFocus&&photo?distance:-1f;  // ↳ Die Tiefenschärfe ist ausschließlich für die Fotoansicht freigegeben.
        if(Mathf.Abs(lastDistance-focus)>.0001f){  // ↳ Auch kleine Zoomänderungen in der Nahansicht nachführen.
            material!.SetShaderParameter("focal_distance",focus);  // ↳ Beim Verlassen von F10 sofort neutrale Schärfe herstellen.
            lastDistance=focus;  // ↳ In ruhenden Bildern die Übergabe sparen.
        }  // ↳ Ende der Fokusanpassung.
        if(!useMotion)return;  // ↳ Beendet den Aufruf, falls !useMotion
        var basis=camera.GlobalBasis;  // ↳ Initialisiert basis mit camera.GlobalBasis
        var turn=basis.Z-lastAim;lastAim=basis.Z;  // ↳ Initialisiert turn mit basis.Z-lastAim
        var motion=new Vector2(basis.X.Dot(turn),-basis.Y.Dot(turn));  // ↳ Initialisiert motion mit ein neues Objekt vom Typ Vector2
        // Limit to a few pixels. Suppress cuts, pauses and the still view.
        if(photo||dt<=0||dt>.1f||turn.LengthSquared()>.0064f)motion=Vector2.Zero;  // ↳ Den vollen Richtungswechsel vor der Projektion prüfen, auch bei einem fast entgegengesetzten Blick.
        material!.SetShaderParameter("motion",(motion*(.0028f/Mathf.Max(.008f,dt))).LimitLength(.003f));  // ↳ Ruft material!.SetShaderParameter auf
    }  // ↳ Ende von Frame

    // Each gap belongs to a live canopy. Use the same world bounds as the
    // reflection map. Select the nearest four illuminated crowns without
    // allocating an array per frame or rebuilding the map on camera motion.
    readonly Vector4[] crowns=new Vector4[4];  // ↳ Initialisiert crowns mit new Vector4[4]
    readonly Vector4[] submitted=new Vector4[4];  // ↳ Initialisiert submitted mit new Vector4[4]
    static readonly StringName[] crownSlots=["crown_a","crown_b","crown_c","crown_d"];  // ↳ Initialisiert crownSlots mit ["crown_a","crown_b","crown_c","crown_d"]
    internal void Sunbreaks(GardenReflection map,Camera3D camera,Vector3 sun){  // ↳ Definiert die Aktion Sunbreaks
        if(material==null||quad?.Visible!=true||airQuality<2)return;  // ↳ Beendet den Aufruf, falls material==null||quad?.Visible!…
        Span<float> rank=stackalloc float[4];  // ↳ Initialisiert rank mit stackalloc float[4]
        rank.Fill(float.MaxValue);  // ↳ Ruft rank.Fill mit float.MaxValue auf
        Array.Clear(crowns);  // ↳ Leert Array
        var eye=camera.GlobalPosition;  // ↳ Initialisiert eye mit camera.GlobalPosition
        Vector3 ahead=-camera.GlobalBasis.Z;  // ↳ Initialisiert ahead mit -camera.GlobalBasis.Z
        foreach(var crown in map.Leaves){  // ↳ Verarbeitet jedes crown aus map.Leaves
            var origin=new Vector3(crown.X,crown.Y,crown.Z);  // ↳ Initialisiert origin mit ein neues Objekt vom Typ Vector3
            var midway=origin-sun*(crown.W*1.54f);  // ↳ Initialisiert midway mit origin-sun*(crown.W*1.54f)
            var to=midway-eye;  // ↳ Initialisiert to mit midway-eye
            float depth=to.Dot(ahead);  // ↳ Initialisiert depth mit to.Dot(ahead)
            if(depth< -4||depth>43)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls depth< -4||depth>43
            float score=to.LengthSquared()-.93f*depth*depth+.023f*(depth-13)*(depth-13);  // ↳ Initialisiert score mit to.LengthSquared()-.93f*depth*depth+.023f*…
            if(score>=rank[3])continue;  // ↳ Wechselt zum nächsten Durchlauf, falls score>=rank[3]
            int k=3;  // ↳ Initialisiert k mit 3
            while(k>0&&score<rank[k-1]){  // ↳ Wiederholt den Block, solange k>0&&score<rank[k-1]
                rank[k]=rank[k-1];crowns[k]=crowns[k-1];k--;  // ↳ Setzt rank[k] auf rank[k-1]
            }  // ↳ Ende von while-Schleife
            rank[k]=score;crowns[k]=crown;  // ↳ Setzt rank[k] auf score
        }  // ↳ Ende von Schleife über map.Leaves
        for(int i=0;i<4;i++)if(submitted[i]!=crowns[i]){  // ↳ Wiederholt den Schritt, solange i<4
            material.SetShaderParameter(crownSlots[i],crowns[i]);  // ↳ Ruft material.SetShaderParameter auf
            submitted[i]=crowns[i];  // ↳ Setzt submitted[i] auf crowns[i]
        }  // ↳ Ende von Bedingung submitted[i]!=crowns[i]
    }  // ↳ Ende von Sunbreaks

    // Die Grafikprobe liest die Farbabstimmung für sonniges Laub direkt aus diesem Shader.
    internal const string Code="""
        shader_type spatial;
        render_mode unshaded, cull_disabled, depth_draw_never, depth_test_disabled, fog_disabled, shadows_disabled;
        uniform sampler2D scene : hint_screen_texture, filter_linear, repeat_disable;
        #ifndef COLOUR_ONLY
        uniform sampler2D zbuffer : hint_depth_texture, filter_nearest, repeat_disable;
        #endif
        """+"\n"+WindField.Code+"\n"+BloomAtmosphere.Code+"""
        global uniform float bp_reflections;
        uniform sampler2D light_field : repeat_disable, filter_linear;
        uniform sampler2D haze_map : repeat_enable, filter_linear;
        uniform vec3 aerosol;
        uniform vec4 crown_a;
        uniform vec4 crown_b;
        uniform vec4 crown_c;
        uniform vec4 crown_d;
        uniform int ao_level;
        uniform int grade;
        uniform float bloom_amount;
        uniform float golden_hour;
        uniform float foliage_filter;
        global uniform float bp_detail;
        uniform float focal_distance = -1.;
        uniform vec2 motion;
        void vertex(){POSITION=vec4(VERTEX.xy,1.,1.);}
        // Godot 4.5 uses reverse Z. OpenGL uses [-1,1] clip depth and Vulkan [0,1].
        vec3 unproject(vec2 uv, float d, mat4 inv_proj){
            #if CURRENT_RENDERER == RENDERER_COMPATIBILITY
                d=d*2.-1.;
            #endif
            vec4 p=inv_proj*vec4(uv*2.-1.,d,1.);
            return p.xyz/max(p.w,.00001);
        }
        // Analytic integration of a scattering ribbon against a camera ray.
        // The projected distance is constant along the solar direction. A tree
        // behind the opaque surface, a bare tree or a cut tree contributes zero.
        float sunbreak(vec3 eye,vec3 ray,float reach,vec4 crown,vec3 side,float cosine,float denominator){
            if(crown.w<.18)return 0.;
            vec3 from= crown.xyz-eye;
            float offset=dot(from,side)/crown.w;
            if(abs(offset)>1.05)return 0.;
            float at=dot(from,ray-bp_light.xyz*cosine)/denominator;
            float travel=dot(from,bp_light.xyz)-at*cosine;
            if(at<.25||at>reach+crown.w||travel<-.2||travel>20.)return 0.;
            float crossing=1.-smoothstep(reach-.57*crown.w,reach+.77*crown.w,at);
            vec3 spot=eye+ray*at;
            vec4 field=climate_at(spot.xz);
            float above=spot.y-field.a*20.+4.;
            float column=smoothstep(.03,1.48,above)*(1.-smoothstep(4.6,8.8,above));
            if(column<.002)return 0.;
            float phase=dot(crown.xz,vec2(.727,.291));
            float bend=.017*sin(.49*bp_wind.w+phase)*bp_wind.z;
            float u=offset+bend;
            vec2 sample_uv=vec2(u*.88+phase,phase*.453);
            vec2 branch=textureLod(haze_map,sample_uv,0.).rg;
            vec2 twigs=textureLod(haze_map,sample_uv*vec2(4.83,1.7)+vec2(.28*bend,0.),0.).rg;
            float gap=smoothstep(.32,.68,.52*branch.g+.48*branch.r);
            float filters=smoothstep(.31,.77,.71*twigs.g+.29*twigs.r);
            float edge=1.-smoothstep(.48,1.05,abs(u));
            float fine=textureLod(haze_map,sample_uv*vec2(12.4,1.1)+vec2(.127*bend,.82),0.).r;
            float profile=(.09+.91*gap)*(.13+.87*filters)*(.43+.83*smoothstep(.32,.68,fine));
            float falloff=smoothstep(-.2,.92,travel)*(1.-smoothstep(4.,17.,travel));
            return profile*column*edge*crossing*falloff*smoothstep(.25,1.67,at)
                 *(1.-smoothstep(16.,33.,reach))*(.49+.43*field.r+.34*field.b);
        }
        void fragment(){
            vec2 uv=SCREEN_UV;
            vec3 c=textureLod(scene,uv,0.).rgb;
            #ifndef COLOUR_ONLY
            vec3 p=unproject(uv,textureLod(zbuffer,uv,0.).x,INV_PROJECTION_MATRIX);
            float depth=-p.z;
            vec2 px=1./VIEWPORT_SIZE;
            vec3 norm=cross(dFdx(p),dFdy(p));
            vec3 n=norm*inversesqrt(max(dot(norm,norm),1e-14));
            if(dot(n,p)>0.) n=-n;
            if(ao_level>0 && depth<92.){
                float radius=clamp(.16+depth*.021,.18,.94);
                float pix=min(40.,.5*PROJECTION_MATRIX[1][1]*radius*VIEWPORT_SIZE.y/max(depth,.2));
                // Two interleaved radii in world units. A fixed sequence keeps still objects stable.
                int count=ao_level==1?6:(ao_level==2?10:16);
                vec2 dir=vec2(.938,.3466);
                // Local bounce from surfaces facing the sample. Reuse the
                // obscurance taps. Only the finer presets read neighbouring colour.
                vec3 returned=vec3(0.);
                float sum=0.;
                for(int i=0;i<16;i++){
                    if(i>=count) break;
                    dir=mat2(vec2(-.73737,.67549),vec2(-.67549,-.73737))*dir;
                    float r=(float(i)+1.)/float(count);
                    vec2 at=uv+dir*px*pix*(.105+.895*r*r);
                    vec3 delta=unproject(at,textureLod(zbuffer,at,0.).x,INV_PROJECTION_MATRIX)-p;
                    float len2=max(dot(delta,delta),.000001);
                    float attenuation=max(0.,1.-len2/(radius*radius));
                    float plane=dot(n,delta)-.0035-radius*.008;
                    float occlusion=max(0.,plane*inversesqrt(len2)-.078)*attenuation*attenuation;
                    sum+=occlusion;
                    if(ao_level>1&&i%2==0){
                        vec3 bounce=textureLod(scene,at,0.).rgb;
                        returned+=occlusion*min(bounce,vec3(1.));
                    }
                }
                float range=1.-smoothstep(42.,92.,depth);
                float shade=min(.61,sum*(2.72/float(count)));
                vec3 lit=c*(1.-shade*range*(OUTPUT_IS_SRGB?.83:1.26));
                c=lit+c*returned*(range*bp_light.w*.92/float(count));
                // Trace just the missing last few centimetres of a shadow.
                // Bounded thickness keeps distant silhouettes from staining the path.
                vec3 to_sun=normalize(mat3(VIEW_MATRIX)*bp_light.xyz);
                float incidence=dot(to_sun,n);
                float direct=bp_light.w*(1.-.94*bp_weather.w)*smoothstep(.018,.19,bp_light.y);
                if(depth<38.&&incidence>.035&&direct>.03){
                    int taps=ao_level==1?4:(ao_level==2?6:9);
                    float span=min(.48,.084+depth*.0145);
                    float obstacle=0.;
                    vec3 offset=p+n*(.0032+depth*.00048);
                    for(int i=1;i<=9;i++){
                        if(i>taps)break;
                        float t=float(i)/float(taps);
                        vec3 trial=offset+to_sun*(t*span);
                        vec4 clip=PROJECTION_MATRIX*vec4(trial,1.);
                        vec2 at=clip.xy*(.5/max(clip.w,.01))+.5;
                        if(any(lessThan(at,vec2(.001)))||any(greaterThan(at,vec2(.999))))break;
                        vec3 front=unproject(at,textureLod(zbuffer,at,0.).x,INV_PROJECTION_MATRIX);
                        float separation=front.z-trial.z;
                        float thickness=span*(.21+.18*t);
                        float hit=smoothstep(.002+depth*.00032,.008+depth*.00075,separation)*
                            (1.-smoothstep(thickness*.54,thickness,separation));
                        obstacle=max(obstacle,hit*(1.-t*.52));
                    }
                    float shadow=direct*smoothstep(.035,.41,incidence)*obstacle*(1.-smoothstep(23.,38.,depth));
                    c*=1.-vec3(.332,.307,.261)*shadow*(OUTPUT_IS_SRGB?1.:1.76);
                }
            }
            // Integrate through a shallow layer measured from the actual terrain.
            if(aerosol.x>.01&&depth>1.){
                vec3 ray=mat3(INV_VIEW_MATRIX)*normalize(p);
                vec3 eye=INV_VIEW_MATRIX[3].xyz;
                float reach=min(length(p),46.);
                float height=mix(4.62,7.3,aerosol.y);
                vec2 drift=bp_clouds.zw;
                float fog=0.,sunlit=0.,filtered=0.,columns=0.;
                bool shadowed=aerosol.z>1.5&&bp_reflections>=1.5&&bp_light.y>.036&&bp_weather.w<.71;
                int steps=aerosol.z>3.5?11:(aerosol.z>1.5?6:3);
                int taps=aerosol.z>3.5?6:3;
                float cell=reach/float(steps);
                for(int i=0;i<11;i++){
                    if(i==steps)break;
                    vec3 at=eye+ray*(cell*(float(i)+.51));
                    vec4 climate=climate_at(at.xz);
                    float above=at.y-(climate.a*20.-4.);
                    float layer=(1.-smoothstep(.06,height,above))*smoothstep(-.54,-.02,above);
                    if(layer<.014)continue;
                    vec2 field=textureLod(haze_map,(at.xz-drift)*.045,0.).rg;
                    float particles=layer*mix(.24,1.,smoothstep(.29,.71,.67*field.x+.33*field.y));
                    particles*=.49+.58*climate.r+.44*climate.b+.25*bp_air.w;
                    float exposed=1.;
                float rim=0.;
                    if(shadowed){
                        // Match the travelling wind front used by the leaf vertices.
                        vec2 swing=breeze(at,.24,.53*climate.b)*.117;
                        for(int j=0;j<6;j++){
                            if(j==taps)break;
                            float t=(float(j)+.48)*7.8/float(taps);
                            vec3 beam=at+bp_light.xyz*t;
                            if(max(abs(beam.x),abs(beam.z))>=35.9)break;
                            vec2 pos=beam.xz/72.+.5;
                            float roof=textureLod(light_field,pos,0.).a*20.-4.;
                            float delta=beam.y-roof;
                        // Accumulate narrow shafts along the lit silhouette of real
                        // eaves and branches. Height data also masks light indoors.
                        rim=max(rim,smoothstep(-.04,.26,delta)*(1.-smoothstep(.26,1.34,delta)));
                        exposed*=smoothstep(-.18,.27,delta);
                            if(exposed<.02)break;
                            vec3 leaves=textureLod(light_field,pos-swing/72.,0.).rgb;
                            if(leaves.b>.03){
                                vec2 bounds=leaves.rg*(20./leaves.b)-4.;
                                float limb=smoothstep(bounds.y-.26,bounds.y+.22,beam.y)
                                    *(1.-smoothstep(bounds.x-.14,bounds.x+.28,beam.y));
                                float gap=textureLod(haze_map,(beam.xz-swing)*.71,0.).g;
                                float density=limb*leaves.b;
                            rim=max(rim,density*smoothstep(.29,.64,1.-gap));
                            exposed*=1.-density*mix(.19,.984,smoothstep(.28,.65,gap));
                            }
                        }
                    }
                    fog+=particles;
                    sunlit+=particles*exposed;
                if(shadowed&&exposed>.04){
                    vec2 intercept=at.xz+bp_light.xz*((3.87-at.y)/max(.14,bp_light.y));
                    vec2 drift_field=textureLod(haze_map,intercept*.14-drift*.058,0.).rg;
                    vec2 line_field=textureLod(haze_map,intercept*.553-drift*.068,0.).rg;
                    // Sample the sun's footprint through moving gaps. Mottling is
                    // coherent along light rays, stationary when the clock stops.
                    float gap=smoothstep(.48,.657,drift_field.g+.12*(drift_field.r-.5));
                    float beam=smoothstep(.36,.7,.76*line_field.g+.24*line_field.r);
                    columns+=particles*exposed*(gap*.51+rim*1.78)*(.21+.79*beam);
                }
                    filtered+=particles*exposed*exposed*clamp(1.6*field.y+.42*climate.b-.53,0.,1.);
                }
                vec3 cool=vec3(.55,.65,.733)*mix(.19,1.,bp_light.w);
                float glint=pow(max(0.,dot(ray,bp_light.xyz)),4.);
                float gain=bp_light.w*(1.-bp_weather.w)*(.72+.81*glint);
                vec3 gold=vec3(1.,.791,.428)*gain;
                float len=cell*aerosol.x;
                if(!OUTPUT_IS_SRGB){cool*=cool;gold*=gold;}
                float shafts=smoothstep(.04,.44,1.-bp_light.y)*smoothstep(.02,.18,bp_light.y);
                // Intercept the sun at a common height. Continuous bundles stay
                // attached to the swaying canopy when the camera orbits.
                vec3 sample_point=eye+ray*reach;
                if(shadowed&&shafts>.025&&reach<36.){
                    float h=climate_at(sample_point.xz).a*20.-4.;
                    float t=(h+4.4-sample_point.y)/max(.15,bp_light.y);
                    vec2 cut=sample_point.xz+bp_light.xz*t;
                    vec2 local=cut/72.+.5;
                    if(t>0.&&max(abs(cut.x),abs(cut.y))<35.){
                        vec3 mask=textureLod(light_field,local,0.).rgb;
                        float sky_open=1.-mask.b;
                        float pattern=textureLod(haze_map,(cut-drift*.28)*.43,0.).g;
                        float beam=smoothstep(.32,.68,pattern);
                        float lambert=max(0.,dot(n,mat3(VIEW_MATRIX)*bp_light.xyz));
                        float penumbra=mask.b*(1.-beam)*lambert*gain*shafts;
                        c*=1.-vec3(.42,.359,.243)*penumbra;
                        filtered+=beam*(1.-sky_open)*min(sunlit*1.65,5.);
                    }
                }
                if(shadowed&&aerosol.z>1.5&&reach<33.&&shafts>.01){
                float cosine=dot(ray,bp_light.xyz);
                vec3 across=cross(ray,bp_light.xyz);
                float denom=max(.004,dot(across,across));
                vec3 side=across*inversesqrt(denom);
                float streaks=sunbreak(eye,ray,reach,crown_a,side,cosine,denom)
                    +sunbreak(eye,ray,reach,crown_b,side,cosine,denom)
                    +sunbreak(eye,ray,reach,crown_c,side,cosine,denom)
                    +sunbreak(eye,ray,reach,crown_d,side,cosine,denom);
                float sun_fraction=smoothstep(.06,.68,sunlit/max(.03,fog));
                // Vorwärtsstreuung: Gegen die Sonne treten die Bahnen deutlicher hervor, mit der Sonne im Rücken bleiben sie wie bisher.
                float forward=smoothstep(-.1,.7,cosine);  // ↳ Null bei abgewandtem Blick, eins nahe der Sonnenrichtung (BP-103.06).
                float glow=1.-exp(-streaks*aerosol.x*shafts*(.28+sun_fraction)*mix(3.11,7.4,forward));  // ↳ Strahlen durch das Laub zeichnen sich im Gegenlicht deutlich ab, die Sättigung begrenzt helle Bündel (BP-103.06).
                c+=vec3(1.,.739,.273)*glow*gain*(OUTPUT_IS_SRGB?.56:.494);
            }
                float scatter=(.17*sunlit+.94*filtered+2.37*columns)*len*(.014+.128*shafts);
                c+=vec3(1.,.752,.413)*min(.29,(.34*filtered+2.67*columns)*len*.052)*shafts*gain;
                c=mix(c,cool,min(.28,1.-exp(-fog*len*.018)))+gold*min(.34,1.-exp(-scatter));
            }
            // Nur der Hintergrund auf dem Foto wird weich. Die Spielansicht bleibt auch am Rand scharf.
            if(focal_distance>0. && depth>focal_distance*1.22){
                float blur=smoothstep(focal_distance*1.22,focal_distance*2.7,depth);
                vec2 r=px*blur*2.3;
                vec3 b=textureLod(scene,uv+r,0.).rgb+textureLod(scene,uv-r,0.).rgb;
                r.x*=-1.;
                b+=textureLod(scene,uv+r,0.).rgb+textureLod(scene,uv-r,0.).rgb;
                c=mix(c,b*.25,blur*.69);
            } else
            #endif
            if(dot(motion,motion)>.00000008){
                c=mix(c,.5*(textureLod(scene,uv-motion,0.).rgb+textureLod(scene,uv+motion,0.).rgb),.36);
            }
            // Suppress sub-pixel shimmer in high-contrast alpha cutouts. A
            // horizontal or vertical edge prefers samples along the edge.
            if(foliage_filter>.01){
                vec2 step_px=vec2(1.)/VIEWPORT_SIZE;
                vec3 top=textureLod(scene,uv-vec2(0.,step_px.y),0.).rgb;
                vec3 bottom=textureLod(scene,uv+vec2(0.,step_px.y),0.).rgb;
                vec3 left=textureLod(scene,uv-vec2(step_px.x,0.),0.).rgb;
                vec3 right=textureLod(scene,uv+vec2(step_px.x,0.),0.).rgb;
                vec3 vertical=(top+bottom)*.5;
                vec3 horizontal=(left+right)*.5;
                float dx=abs(left.g-right.g),dy=abs(top.g-bottom.g);
                vec3 median=mix(horizontal,vertical,(dx+.031)/(dx+dy+.062));
                vec3 spike=abs(c-median);
                float fleck=smoothstep(.058,.271,max(spike.g,max(spike.r,spike.b)));
                c=mix(c,median,(.069+.524*fleck)*foliage_filter);
            }
            // Short optical falloff around existing highlights in Compatibility.
            // Sample the 3D colour buffer only. Text and controls stay untouched.
            if(bloom_amount>.0){
                vec3 spill=vec3(0.);
                vec2 ring=vec2(1.54,.72);
                for(int i=0;i<9;i++){
                    vec3 tap=textureLod(scene,uv+ring/VIEWPORT_SIZE,0.).rgb;
                    float bright=dot(tap,vec3(.23,.66,.11));
                    spill+=tap*smoothstep(.612,.896,bright);
                    ring=mat2(vec2(-.844,.759),vec2(-.759,-.844))*ring;
                }
                c+=spill*vec3(1.,.884,.68)*bloom_amount*.041;
            }
            if(grade!=0){
                if(!OUTPUT_IS_SRGB)c=pow(max(c,vec3(0.)),vec3(.4545));
                vec3 raw=c;  // ↳ Farbe vor der Abstimmung, sie bestimmt den eigenen Blauanteil des Laubs (BP-103.06).
                // Protect shadow detail. Filmic midtones and a soft shoulder on white plaster.
                float luminance=dot(c,vec3(.2126,.7152,.0722));
                // Gently compress very saturated highlights in sunlit grass.
                float chroma=max(c.g-max(c.b,c.r),0.);
                c=mix(c,vec3(luminance),.034+.135*smoothstep(.09,.34,chroma));
                vec3 film=c+(.52-c)*(-.38*c*(1.-c));
                film*=mix(vec3(.974,.995,1.031),vec3(1.029,1.007,.971),smoothstep(.2,.8,luminance));
                // Match the broad luminance range of foliage in raking light.
                // Roll the toe smoothly into black and keep overcast scenes diffuse.
                float sunlit=bp_light.w*(1.-bp_weather.w*.65);
                float mid=smoothstep(.031,.37,luminance)*(1.-smoothstep(.37,.84,luminance));
                film+=film*(1.-clamp(film,vec3(0.),vec3(1.)))*(.072-.241*sunlit*(1.-smoothstep(.21,.56,luminance)));
                float warm=sunlit*(1.-smoothstep(.252,.828,bp_light.y))*smoothstep(.06,.22,bp_light.y);
                float plant=smoothstep(.015,.178,c.g-c.b)*smoothstep(.002,.102,c.g-c.r);
                film*=mix(vec3(1.),vec3(1.017,.992,.886),warm);
                film*=mix(vec3(1.),vec3(.966,.965,.843),plant*sunlit);
                film-=vec3(.023,.026,.031)*mid*sunlit;
                film+=vec3(.141,.091,.029)*smoothstep(.402,.762,luminance)*warm;
                film+=sunlit*(luminance-.432)*.172*smoothstep(.014,.25,luminance);
                film+=vec3(.111,.083,.045)*sunlit*smoothstep(.51,.714,luminance);
                // Golden light of a bright morning or late afternoon. Shade turns olive
                // and brown instead of green, lit surfaces gain a warm shoulder.
                float shade_tone=1.-smoothstep(.12,.5,luminance);
                film*=mix(vec3(1.),vec3(1.057,.867,.752),golden_hour*shade_tone);
                film*=mix(vec3(1.),vec3(.976,.919,.838),golden_hour*(1.-shade_tone)*(1.-smoothstep(.5,.8,luminance)));
                film-=vec3(.023)*golden_hour*(1.-smoothstep(.08,.36,luminance));
                film+=vec3(.152,.071,.057)*golden_hour*smoothstep(.44,.8,luminance);
                film-=max(film-.77,vec3(0.))*.19;
                film+=vec3(.005,.008,.013)*(1.-smoothstep(.03,.27,luminance));
                c=mix(c,film,grade==1?.76:1.);
                if(grade==2)c=mix(vec3(luminance),c,1.076);
                // Sonniges Laub behält seinen eigenen Blauanteil. Die Abstimmung wärmt es weiter ein, drückt Blau zu Grün
                // aber nicht unter den Wert vor der Abstimmung, höchstens bis 0,40 wie der Rasen im Zielbild.
                float leafy=smoothstep(.04,.14,raw.g-raw.b)*smoothstep(-.06,.02,raw.g-raw.r)*sunlit;  // ↳ Voll für Gras und Laub in der Sonne, schwächer bei Wolken, null für Gelb, Grau und in der Nacht.
                c.b=mix(c.b,max(c.b,c.g*min(raw.b/max(raw.g,.02),.40)),leafy);  // ↳ Hebt nur Blau an, Rot und Grün bleiben gleich.
                if(!OUTPUT_IS_SRGB)c=pow(max(c,vec3(0.)),vec3(2.2));
            }
            ALBEDO=max(c,vec3(0.));
            ALPHA=1.;
        }
        """;  // ↳ Ergänzt das Feld Code
}  // ↳ Ende von LensPass
