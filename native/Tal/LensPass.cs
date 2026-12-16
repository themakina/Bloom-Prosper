using Godot;
using Choice=Tal.VisualSettings.Key;
namespace Tal;

// Composites opaque 3D only. Glass, precipitation, labels and the independent
// CanvasLayer are drawn afterwards. No frame history or CPU readback is needed.
internal sealed class LensPass
{
    MeshInstance3D? quad;
    ShaderMaterial? material;
    static Shader? filter,colourFilter;
    internal bool DepthPass=>quad?.Visible==true&&material?.Shader==filter;
    bool useFocus,useMotion;
    bool lastPhoto;
    int airQuality;
    Vector3 layer=new(-1,-1,-1);
    public float Density=>Math.Max(0,layer.X);
    public void Air(float haze,float mist){
        if(material==null)return;
        var next=new Vector3(airQuality==0?0:Math.Max(haze,mist),mist,airQuality);
        if(next.DistanceSquaredTo(layer)<.00001f)return;
        material.SetShaderParameter("aerosol",next);
        layer=next;
    }
    Vector3 lastAim;
    float lastDistance=-1;

    internal void Configure(Camera3D camera,VisualSettings cfg)
    {
        // In Compatibility 4.5.1 the scaled depth copy can leave the GL
        // framebuffer incomplete. Keep the scene at the requested scale and
        // compile out only the depth reads. Native fog and shadows remain.
        bool colourOnly=cfg.ScaledGl;
        useFocus=!colourOnly&&cfg[Choice.Focus]!=0;
        useMotion=cfg[Choice.Motion]!=0;
        airQuality=colourOnly||cfg[Choice.Fog]==0?0:cfg[Choice.Lighting];
        bool enabled=airQuality>0||!colourOnly&&cfg[Choice.Occlusion]>0||cfg[Choice.Grade]>0||useFocus||useMotion;
        if(!enabled&&quad==null)return;
        Shader shader=colourOnly?(colourFilter??=new Shader{Code="#define COLOUR_ONLY\n"+Code}):(filter??=new Shader{Code=Code});
        if(quad==null){
            material=new(){Shader=shader,RenderPriority=-126};
            GardenReflection.Bind(material);
            material.SetShaderParameter("haze_map",WeatherView.CloudNoise);
            quad=new(){
                Mesh=new QuadMesh{Size=new Vector2(2,2),FlipFaces=true},
                Position=Vector3.Forward,MaterialOverride=material,
                IgnoreOcclusionCulling=true,ExtraCullMargin=900,Name="Szenenlicht",
                CastShadow=GeometryInstance3D.ShadowCastingSetting.Off
            };
            camera.AddChild(quad);
        }
        if(material!.Shader!=shader){
            material.Shader=shader;
            GardenReflection.Bind(material);
            material.SetShaderParameter("haze_map",WeatherView.CloudNoise);
            layer=new(-1,-1,-1);
        }
        quad.Visible=enabled;
        material!.SetShaderParameter("ao_level",cfg[Choice.Occlusion]);
        material.SetShaderParameter("grade",cfg[Choice.Grade]);
        material.SetShaderParameter("motion",Vector2.Zero);
        material.SetShaderParameter("focal_distance",-1f);
        lastDistance=-1;lastAim=camera.GlobalBasis.Z;
    }

    internal void Frame(Camera3D camera,float distance,bool photo,float dt)
    {
        if(quad?.Visible!=true)return;
        if(useFocus&&(photo!=lastPhoto||Mathf.Abs(lastDistance-distance)>.02f)){
            material!.SetShaderParameter("focal_distance",photo?distance:-1f);
            lastPhoto=photo;lastDistance=distance;
        }
        if(!useMotion)return;
        var basis=camera.GlobalBasis;
        var turn=basis.Z-lastAim;lastAim=basis.Z;
        var motion=new Vector2(basis.X.Dot(turn),-basis.Y.Dot(turn));
        // Limit to a few pixels. Suppress cuts, pauses and the still view.
        if(photo||dt<=0||motion.LengthSquared()>.0064f)motion=Vector2.Zero;
        material!.SetShaderParameter("motion",(motion*(.0028f/Mathf.Max(.008f,dt))).LimitLength(.003f));
    }

    const string Code="""
        shader_type spatial;
        render_mode unshaded, cull_disabled, depth_draw_never, depth_test_disabled, fog_disabled, shadows_disabled;
        uniform sampler2D scene : hint_screen_texture, filter_linear, repeat_disable;
        #ifndef COLOUR_ONLY
        uniform sampler2D zbuffer : hint_depth_texture, filter_nearest, repeat_disable;
        #endif
        global uniform vec4 bp_light;
        global uniform vec4 bp_weather;
        global uniform vec4 bp_wind;
        uniform sampler2D neighbours : repeat_disable, filter_linear;
        uniform sampler2D haze_map : repeat_enable, filter_linear;
        uniform vec3 aerosol;
        uniform int ao_level;
        uniform int grade;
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
        void fragment(){
            vec2 uv=SCREEN_UV;
            vec3 c=textureLod(scene,uv,0.).rgb;
            // Recover fine stems and grain after MSAA and render scaling. Limit the
            // luminance correction near silhouettes, moving edges and bright glass.
            if(grade>0&&bp_detail>.5&&dot(motion,motion)<.0000019){
                vec2 dx=vec2(1./VIEWPORT_SIZE.x,0.);
                vec2 dy=vec2(0.,1./VIEWPORT_SIZE.y);
                vec3 around=.25*(textureLod(scene,uv+dx,0.).rgb+textureLod(scene,uv-dx,0.).rgb+
                    textureLod(scene,uv+dy,0.).rgb+textureLod(scene,uv-dy,0.).rgb);
                float y=dot(c,vec3(.21,.72,.07));
                float diff=y-dot(around,vec3(.21,.72,.07));
                float gain=(.29+.113*bp_detail)*(1.-smoothstep(.064,.31,abs(diff)));
                c*=1.+clamp(diff*gain/max(.105,y),-.113,.134);
            }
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
                float shade=min(.54,sum*(2.18/float(count)));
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
                    c*=1.-vec3(.266,.244,.208)*shadow*(OUTPUT_IS_SRGB?1.:1.76);
                }
            }
            // Integrate light through a shallow layer of humid air. Buildings
            // and trees above the solar ray break it up at garden scale.
            if(aerosol.x>.01&&depth>3.){
                vec3 ray=mat3(INV_VIEW_MATRIX)*normalize(p);
                vec3 eye=INV_VIEW_MATRIX[3].xyz;
                float reach=min(length(p),41.);
                float height=mix(3.2,6.7,aerosol.y);
                if(min(eye.y,eye.y+ray.y*reach)<height){
                    vec2 drift=bp_wind.xy*(.037+.013*bp_wind.z)*bp_wind.w;
                    float fog=0.,sunlit=0.;
                    int steps=aerosol.z>1.5?6:3;
                    for(int i=0;i<6;i++){
                        if(i==steps)break;
                        vec3 at=eye+ray*(reach*(float(i)+.51)/float(steps));
                        float layer=(1.-smoothstep(.15,height,at.y))*smoothstep(-2.,-.3,at.y);
                        if(layer<.014)continue;
                        vec2 field=textureLod(haze_map,(at.xz-drift)*.045,0.).rg;
                        float particles=layer*mix(.17,1.,smoothstep(.29,.71,.67*field.x+.33*field.y));
                        float exposed=1.;
                        if(aerosol.z>1.5&&bp_light.y>.036&&bp_weather.w<.71){
                            for(int j=0;j<3;j++){
                                vec3 beam=at+bp_light.xyz*(1.12+float(j)*2.12);
                                if(max(abs(beam.x),abs(beam.z))>=36.)break;
                                float block=textureLod(neighbours,beam.xz/72.+.5,0.).a*20.-4.;
                                exposed*=smoothstep(-.53,.61,beam.y-block);
                            }
                        }
                        fog+=particles;
                        sunlit+=particles*exposed;
                    }
                    vec3 cool=vec3(.586,.672,.736)*mix(.19,1.,bp_light.w);
                    float glint=pow(max(0.,dot(ray,bp_light.xyz)),4.);
                    float gain=bp_light.w*(1.-bp_weather.w)*(.43+.83*glint);
                    vec3 gold=vec3(.991,.773,.531)*gain;
                    float len=reach*aerosol.x/float(steps);
                    if(!OUTPUT_IS_SRGB){cool*=cool;gold*=gold;}
                    float scattered=sunlit*len;
                float shafts=smoothstep(.04,.44,1.-bp_light.y)*smoothstep(.02,.18,bp_light.y);
                c=mix(c,cool,min(.24,fog*len*.016))+gold*min(.32,scattered*(.011+.031*shafts));
                }
            }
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
            if(grade!=0){
                if(!OUTPUT_IS_SRGB)c=pow(max(c,vec3(0.)),vec3(.4545));
                // Protect shadow detail. Filmic midtones and a soft shoulder on white plaster.
                float luminance=dot(c,vec3(.2126,.7152,.0722));
                // Gently compress very saturated highlights in sunlit grass.
                float chroma=max(c.g-max(c.b,c.r),0.);
                c=mix(c,vec3(luminance),.034+.135*smoothstep(.09,.34,chroma));
                vec3 film=c+(.52-c)*(-.19*c*(1.-c));
                film*=mix(vec3(.974,.995,1.031),vec3(1.029,1.007,.971),smoothstep(.2,.8,luminance));
                // Match the broad luminance range of foliage in raking light.
                // Roll the toe smoothly into black and keep overcast scenes diffuse.
                float sunlit=bp_light.w*(1.-bp_weather.w*.65);
                float mid=smoothstep(.031,.37,luminance)*(1.-smoothstep(.37,.84,luminance));
                film+=film*(1.-clamp(film,vec3(0.),vec3(1.)))*(.077-.263*sunlit*(1.-smoothstep(.21,.56,luminance)));
                float warm=sunlit*(1.-smoothstep(.23,.72,bp_light.y))*smoothstep(.06,.22,bp_light.y);
                float plant=smoothstep(.015,.178,c.g-c.b)*smoothstep(.002,.102,c.g-c.r);
                film*=mix(vec3(1.),vec3(.931,.924,.776),warm);
                film*=mix(vec3(1.),vec3(.937,.928,.803),plant*sunlit);
                film+=vec3(.021,.017,.007)*mid*sunlit;
                film+=vec3(.072,.048,.019)*smoothstep(.38,.72,luminance)*warm;
                film+=sunlit*(luminance-.43)*.109*smoothstep(.014,.22,luminance);
                film-=max(film-.77,vec3(0.))*.19;
                film+=vec3(.005,.008,.013)*(1.-smoothstep(.03,.27,luminance));
                c=mix(c,film,grade==1?.76:1.);
                if(grade==2)c=mix(vec3(luminance),c,1.075);
                vec2 d=(uv-.5)*vec2(.96,.81);
                c*=1.-.075*smoothstep(.07,.38,dot(d,d));
                if(!OUTPUT_IS_SRGB)c=pow(max(c,vec3(0.)),vec3(2.2));
            }
            ALBEDO=max(c,vec3(0.));
            ALPHA=1.;
        }
        """;
}
