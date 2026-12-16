using Godot;
using Choice=Tal.VisualSettings.Key;
namespace Tal;

// Composites opaque 3D only. Glass, precipitation, labels and the independent
// CanvasLayer are drawn afterwards. No frame history or CPU readback is needed.
internal sealed class LensPass
{
    MeshInstance3D? quad;
    ShaderMaterial? material;
    static Shader? filter;
    bool useFocus,useMotion;
    bool lastPhoto;
    Vector3 lastAim;
    float lastDistance=-1;

    internal void Configure(Camera3D camera,VisualSettings cfg)
    {
        useFocus=cfg[Choice.Focus]!=0;
        useMotion=cfg[Choice.Motion]!=0;
        bool enabled=cfg[Choice.Occlusion]>0||cfg[Choice.Grade]>0||useFocus||useMotion;
        if(!enabled&&quad==null)return;
        if(quad==null){
            material=new(){Shader=filter??=new Shader {Code=Code},RenderPriority=-126};
            quad=new(){
                Mesh=new QuadMesh{Size=new Vector2(2,2),FlipFaces=true},
                Position=Vector3.Forward,MaterialOverride=material,
                IgnoreOcclusionCulling=true,ExtraCullMargin=900,Name="Szenenlicht",
                CastShadow=GeometryInstance3D.ShadowCastingSetting.Off
            };
            camera.AddChild(quad);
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
        uniform sampler2D zbuffer : hint_depth_texture, filter_nearest, repeat_disable;
        global uniform vec4 bp_light;
        global uniform vec4 bp_weather;
        uniform int ao_level;
        uniform int grade;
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
                float shade=min(.46,sum*(1.85/float(count)));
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
            if(focal_distance>0. && depth>focal_distance*1.22){
                float blur=smoothstep(focal_distance*1.22,focal_distance*2.7,depth);
                vec2 r=px*blur*2.3;
                vec3 b=textureLod(scene,uv+r,0.).rgb+textureLod(scene,uv-r,0.).rgb;
                r.x*=-1.;
                b+=textureLod(scene,uv+r,0.).rgb+textureLod(scene,uv-r,0.).rgb;
                c=mix(c,b*.25,blur*.69);
            } else if(dot(motion,motion)>.00000008){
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
                film+=clamp(film*(1.-film),vec3(0.),vec3(.25))*.114;
                film-=max(film-.77,vec3(0.))*.19;
                film+=vec3(.009,.013,.021)*(1.-smoothstep(.03,.33,luminance));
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
