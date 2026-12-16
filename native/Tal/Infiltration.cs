using Godot;
namespace Tal;

public static partial class Crops
{
    // The pore water content comes exclusively from this bed. Neither rain
    // nor meadow humidity can wet the surface through a closed glass roof.
    static readonly ShaderMaterial?[] crusts=new ShaderMaterial?[101];
    static Shader? furrows;
    // The standard maps stay live until the entire requested level is ready.
    // Profile changes in flight select from the completed maps, never from an
    // earlier request. No material or texture is created per plot or per frame.
    internal static readonly string[] NearSoil=["res://Surfaces/farm_soil_diff_2k.jpg",
        "res://Surfaces/farm_soil_nor_gl_2k.jpg","res://Surfaces/farm_soil_disp_4k.jpg"];
    static int requested=-1;
    static readonly Texture2D?[] fineSoil=new Texture2D?[3];
    static readonly bool[] waiting=new bool[3];
    static SurfaceSet? soilSet;
    internal static SurfaceSet Loam=>soilSet??=SurfaceSet.Load("farm_soil");
    internal static void SoilQuality(int texture,int detail)
    {
        int quality=texture>=2?detail>=3&&texture==3?3:2:0;
        if(requested==quality)return;
        requested=quality;
        for(int i=0;i<quality;i++){
            if(fineSoil[i]!=null||waiting[i])continue;
            waiting[i]=ResourceLoader.LoadThreadedRequest(NearSoil[i],"Texture2D")==Error.Ok;
            if(!waiting[i])GD.PushWarning("Feines Bodenrelief nicht verfügbar. Verwende die Grundtextur.");
        }
        Retile();
    }
    internal static void PollSoil()
    {
        bool changed=false;
        for(int i=0;i<waiting.Length;i++){
            if(!waiting[i])continue;
            var state=ResourceLoader.LoadThreadedGetStatus(NearSoil[i]);
            if(state==ResourceLoader.ThreadLoadStatus.InProgress)continue;
            waiting[i]=false;
            if(state==ResourceLoader.ThreadLoadStatus.Loaded){
                fineSoil[i]=ResourceLoader.LoadThreadedGet(NearSoil[i]) as Texture2D;
                changed=true;
            }else GD.PushWarning("Die große Bodenkarte konnte nicht geladen werden. Die Grundtextur bleibt aktiv.");
        }
        if(changed)Retile();
    }
    static void Retile()
    {
        var next=SurfaceSet.Load("farm_soil");
        if(requested>=2&&fineSoil[0] is {} pigment&&fineSoil[1] is {} relief){
            next=next with{Colour=pigment,Normal=relief};
            if(requested==3&&fineSoil[2]!=null)next=next with{Height=fineSoil[2]};
        }
        if(next==soilSet)return;
        soilSet=next;
        foreach(var skin in crusts)if(skin!=null)next.Bind(skin,"soil");
    }
    internal static ShaderMaterial FieldSkin(int moisture)
    {
        int band=Math.Clamp(moisture,0,100);
        if(crusts[band]!=null)return crusts[band]!;
        var coat=SoilMoisture(band);
        var shader=furrows??=new Shader{Code="""
            shader_type spatial;
            render_mode cull_disabled, diffuse_burley, specular_schlick_ggx;
            uniform sampler2D soil_colour : source_color, repeat_enable, filter_linear_mipmap_anisotropic;
            uniform sampler2D soil_normal : hint_normal, repeat_enable, filter_linear_mipmap_anisotropic;
            uniform sampler2D soil_rough : repeat_enable, filter_linear_mipmap;
            uniform sampler2D soil_relief : repeat_enable, filter_linear_mipmap;
            uniform sampler2D soil_occlusion : repeat_enable, filter_linear_mipmap;
            uniform sampler2D organic_colour : source_color, repeat_enable, filter_linear_mipmap_anisotropic;
            uniform sampler2D organic_normal : hint_normal, repeat_enable, filter_linear_mipmap;
            uniform sampler2D organic_rough : repeat_enable, filter_linear_mipmap;
            uniform sampler2D living_soil : repeat_disable, filter_linear;
            uniform sampler2D treatment : repeat_disable, filter_nearest;
            varying flat vec4 work_mark;
            """+SurfaceSet.Detail+"""
            global uniform vec4 bp_weather;
            global uniform vec4 bp_light;
            uniform vec4 tone;
            uniform vec3 moisture;
            varying vec3 local;
            varying vec2 grain;
            void vertex(){
                local=VERTEX;
                ivec2 root=clamp(ivec2(floor(MODEL_MATRIX[3].xz+36.0001)),ivec2(0),ivec2(71));
                work_mark=texelFetch(treatment,root,0);
                grain=(MODEL_MATRIX*vec4(VERTEX,1.)).xz*1.07;
            }
            void fragment(){
                float close=detail_weight(length(VERTEX));
                vec2 sight=vec2(dot(TANGENT,VIEW),dot(BINORMAL,VIEW));
                float grazing=clamp(dot(NORMAL,VIEW),.39,1.);
                vec2 shift=sight*(close*.012/grazing);
                float height=texture(soil_relief,UV).r;
                vec2 coord=UV+shift*(height-.48);
                if(bp_detail>1.5&&close>.03){
                    // Find the intersection with the photographed clods. Use explicit
                    // gradients while neighbouring pixels exit at different levels.
                    vec2 dx=dFdx(UV),dy=dFdy(UV);
                    float layers=bp_detail>2.5?9.:5.;
                    float t=.88;
                    float step_height=.76/layers;
                    float previous=-.18;
                    for(int i=0;i<=9;i++){
                        if(float(i)>layers)break;
                        vec2 at=UV+shift*(t-.48);
                        float delta=textureGrad(soil_relief,at,dx,dy).r-t;
                        if(delta>=0.){
                            t+=step_height*clamp(delta/max(delta-previous,.0001),0.,1.);
                            break;
                        }
                        previous=delta;
                        t-=step_height;
                    }
                    coord=UV+shift*(t-.48);
                }
                height=texture(soil_relief,coord).r;
                float cavities=texture(soil_occlusion,coord).r;
                float rough=texture(soil_rough,coord).r;
                float humus=texture(living_soil,grain/(1.07*72.)+.5).b;
                vec2 organic=grain*.83+vec2(.159,.41);
                float mulch=texture(organic_rough,organic).r;
                float coarse=texture(soil_rough,grain).r;
                float pores=texture(soil_rough,UV*3.1+grain*.36).r;
                float crest=smoothstep(.058,.136,local.y+.036*(coarse-.53));
                float shoulder=smoothstep(.78,.97,max(abs(local.x),abs(local.z)));
                float straw=1.-step(.32,COLOR.a);
                float pebble=step(.32,COLOR.a)*(1.-step(.64,COLOR.a));
                float clay=1.-straw-pebble;
                float rim=1.-shoulder;
                float slope=1.-smoothstep(.064,.118,local.y);
                // Between the ridges pores fill first. A dry raised crumb
                // retains a powdery scattering layer longer than the trough.
                float reservoir=clamp(.41*slope+.24*coarse+.19*pores+.38*(1.-height)+.09*(1.-cavities),0.,1.);
                float litter=clay*smoothstep(.45,.86,humus+.19*shoulder+.29*mulch+.18*pores)*.72;
                float roof=step(.5,work_mark.b);
                float compost=clamp(2.*(work_mark.b-roof*(128./255.)),0.,1.);
                float area=work_mark.g*1.275;
                float edge=length(local.xz*vec2(1.11,.86))+.115*(coarse-.53)+.057*(pores-.58);
                float seep=work_mark.r*(1.-smoothstep(.59*area,.039+area,edge))*clay;
                float water=clamp(moisture.x+.01*work_mark.a+seep*.33,0.,1.);
                litter=mix(litter,.91,compost*clay*smoothstep(.22,.74,pores)*.72);
                float dew=smoothstep(.19,.89,water*(.74+.66*reservoir));
                float pool=smoothstep(.56,.96,water)*smoothstep(.65,.93,reservoir)*rim*clay;
                float dust=(1.-smoothstep(.05,.46,water))*(.33+.67*crest)*clay;
                vec3 soil=texture(soil_colour,coord).rgb;
                vec3 grains=texture(soil_colour,grain).rgb;
                vec3 pigment=mix(soil,grains,.09+.18*shoulder);
                // Soil is darker after saturation. Retain the local colour of
                // dried mineral fragments and the warmer husk inclusions.
                float fleck=smoothstep(.43,.64,pores*.49+coarse*.34+cavities*.17);
                pigment*=mix(vec3(.94,.91,.89),vec3(1.11,1.12,1.1),fleck);
                pigment=mix(pigment,texture(organic_colour,organic).rgb,litter);
                pigment*=mix(tone.rgb,vec3(1.),.38+.24*height+.14*crest);
                pigment*=mix(vec3(1.),vec3(.75,.74,.71),dew);
                pigment*=1.-seep*(.38-.12*crest)-.13*compost*clay;
                pigment*=vec3(1.09,1.015,.96)*(.87+.32*height);
                pigment=mix(pigment,vec3(.53,.392,.267)*(OUTPUT_IS_SRGB?1.:.32),dust*.28);
                vec3 tinted=OUTPUT_IS_SRGB?COLOR.rgb:pow(COLOR.rgb,vec3(2.2));
                vec3 solid=vec3((.76+.37*coarse)*(1.-water*(.32-.11*pebble)));
                // The camera ray and the light ray share one height field. A clod
                // can only cast onto a lower sample, so the lit side stays intact.
                float horizon=0.;
                vec3 beam=mat3(VIEW_MATRIX)*bp_light.xyz;
                float sun_angle=dot(beam,NORMAL);
                if(close>.025&&sun_angle>.027&&bp_light.w>.05&&clay>.5){
                    vec2 forward=vec2(dot(TANGENT,beam),dot(BINORMAL,beam));
                    vec2 dx=dFdx(coord),dy=dFdy(coord);
                    int taps=bp_detail>2.5?6:bp_detail>1.5?4:2;
                    for(int sample_id=1;sample_id<=6;sample_id++){
                        if(sample_id>taps)break;
                        float dist=float(sample_id)*.106;
                        float obstacle=textureGrad(soil_relief,coord+forward*(.016*dist),dx,dy).r;
                        float cover=obstacle-height-.026-dist*sun_angle*.82;
                        horizon=max(horizon,smoothstep(.005,.15,cover)*(1.-dist*.51));
                    }
                    horizon*=close*bp_light.w*(1.-bp_weather.w)*smoothstep(.028,.22,sun_angle);
                }
                float contact=clamp(.19+.67*cavities+.31*height,.34,1.14);
                float pore_light=mix(1.,contact,clay*close)*(1.-horizon*.54);
                float spark=smoothstep(.68,.92,height)*smoothstep(.61,.86,pores)*close;
                pigment*=mix(vec3(1.),vec3(.977,1.01,1.079),close)*(pore_light+.23*spark);
                ALBEDO=tinted*mix(solid,pigment,clay)*(.855+.256*pores);
                // BC5 normal maps have two channels. Reconstruct the third
                // explicitly so rough clods never turn into black grazing facets.
                vec2 broad=texture(soil_normal,coord).rg*2.-1.;
                broad=mix(broad,texture(organic_normal,organic).rg*2.-1.,litter);
                vec2 detail=(texture(soil_normal,coord*3.1).rg*2.-1.)*close;
                vec2 slopes=broad+.316*detail;
                slopes*=mix(.72,1.,smoothstep(.096,.78,grazing));
                NORMAL_MAP=.5+.5*normalize(vec3(slopes,sqrt(max(.165,1.-dot(slopes,slopes)))));
                NORMAL_MAP_DEPTH=mix(.29,.879,clay)*(1.-pool*.86);
                ROUGHNESS=clamp(moisture.y*.64+.38*mix(rough,mulch,litter)+dust*.11+.18*straw,.46,.99)-pool*.21-seep*.094;
                SPECULAR=clamp(moisture.z*.75+.06*dew+.12*pool-.13*straw,.06,.42);
                AO=clamp(.83+.16*crest+.19*pebble+.11*pores,.4,1.)*mix(1.,.43+.57*cavities,clay);
                float crystals=bp_weather.z*(1.-roof)*(1.-seep)*smoothstep(.17,.76,cavities+.22*crest);
                float veil=crystals*smoothstep(.28,.92,dot(NORMAL,VIEW_MATRIX[1].xyz));
                vec3 winter=vec3(.72,.778,.82)*(.89+.214*pores);
                ALBEDO=mix(ALBEDO,OUTPUT_IS_SRGB?winter:pow(winter,vec3(2.2)),veil);
                NORMAL_MAP_DEPTH*=1.-.73*veil;
                ROUGHNESS=mix(ROUGHNESS,.77,veil);
                AO_LIGHT_AFFECT=.19;
            }
            """};
        var skin=new ShaderMaterial{Shader=shader};
        Loam.Bind(skin,"soil");
        SurfaceSet.Load("brown_mud_leaves_01").Bind(skin,"organic");
        skin.SetShaderParameter("living_soil",WindField.Soil());
        skin.SetShaderParameter("treatment",WindField.SurfaceWork());
        var c=coat.AlbedoColor;
        skin.SetShaderParameter("tone",new Vector4(c.R,c.G,c.B,1));
        skin.SetShaderParameter("moisture",new Vector3(band*.01f,coat.Roughness,coat.MetallicSpecular));
        return crusts[band]=skin;
    }
}

public partial class WorldView
{
    // One transient wet edge on the existing furrow mesh. The simulation owns
    // moisture and the can. Only the completed dose changes the shared topcoat.
    internal float WaterMark(Site site)=>windMap.Stain(site);
    int wetBed;
    decimal wetBefore;
    float soakFrom=-1;
    internal int WetBed=>wetBed;
    internal decimal WetStart=>wetBefore;
    internal bool Applied=>soakFrom>=0;
    MeshInstance3D? wetGround;
    ShaderMaterial? film;
    internal Vector2 PourAt {get;private set;}
    internal float WetRadius {get;private set;}
    internal float WetOpacity {get;private set;}

    static ShaderMaterial MakeFilm(){
        var shader=new Shader{Code="""
            shader_type spatial;
            render_mode depth_draw_never, cull_disabled, specular_schlick_ggx;
            uniform sampler2D soil_colour : source_color, repeat_enable, filter_linear_mipmap_anisotropic;
            uniform sampler2D soil_normal : hint_normal, repeat_enable, filter_linear_mipmap_anisotropic;
            uniform sampler2D soil_rough : repeat_enable, filter_linear_mipmap;
            uniform vec4 pour;
            uniform float absorbed;
            uniform vec3 contact;
            varying vec3 local;
            void vertex(){
                local=VERTEX;
                VERTEX+=NORMAL*.00065;
            }
            void fragment(){
                vec2 d=local.xz-pour.xy;
                float coarse=texture(soil_rough,UV).r;
                float pores=texture(soil_rough,UV*3.1).r;
                // Water collects between ridges and spreads further along them.
                float radius=length(d*vec2(1.11,.86));
                float crest=clamp((local.y-.086)*10.,-.24,.4);
                float edge=radius+crest*.063+.115*(coarse-.53)+.057*(pores-.58);
                float radius_hit=distance(local.xz,contact.xy);
                float pooled=(1.-smoothstep(.02,.171,radius_hit))*step(.0001,contact.z);
                float ripple=pooled*max(0.,sin(radius_hit*118.-contact.z*96.+pores*3.));
                float wet=(1.-smoothstep(pour.z*.68,pour.z+.033,edge))*pour.w;
                float shine=clamp(.65+.25*pooled-crest-.38*absorbed,.04,1.);
                NORMAL_MAP=texture(soil_normal,UV).rgb;
                NORMAL_MAP_DEPTH=.79-.34*shine+.16*ripple;
                ALBEDO=texture(soil_colour,UV).rgb*vec3(.30,.34,.36)*clamp(COLOR.r,.25,1.);
                ROUGHNESS=clamp(coarse*.65+.26-.42*shine-.11*ripple,.10,.65);
                SPECULAR=.29+.21*shine+.36*ripple;
                ALPHA=wet*(.66+.16*pooled);
            }
            """};
        var layer=new ShaderMaterial{Shader=shader,RenderPriority=-3};
        SurfaceSet.Load("farm_soil").Bind(layer,"soil");
        return layer;
    }

    void ClearPour(){
        if(IsInstanceValid(wetGround))wetGround!.MaterialOverlay=null;
        wetGround=null;wetBed=0;soakFrom=-1;WetRadius=WetOpacity=0;
    }
    void ShowPour(Person actor,int id){
        if(wetBed!=0&&(wetBed!=id&&id!=0||!IsInstanceValid(wetGround)||
            !topsoils.TryGetValue(wetBed,out var old)||old.node!=wetGround))ClearPour();
        var hit=Vector3.Zero;
        if(id!=0&&actor.Dose>0&&actor.AppliedLitres>0&&topsoils.TryGetValue(id,out var cover)){
            // At the end the soil has taken up the dose. The final footprint
            // remains reconstructible when the stream is culled or after load.
            var point=Vector2.Zero;
            if(actor.Specks>0&&actor.Poured<1){
                var local=cover.node.ToLocal(actor.Impact);
                hit=new(local.X,local.Z,actor.Poured);
                point=new Vector2(hit.X,hit.Y)*(1-Mathf.SmoothStep(.49f,1,actor.Poured));
            }
            if(Math.Abs(point.X)>.98f||Math.Abs(point.Y)>.98f)return;
            if(wetBed!=id){
                wetBed=id;wetBefore=cover.precise;wetGround=cover.node;
                wetGround.MaterialOverlay=film??=MakeFilm();
            }
            PourAt=point;
            float litres=actor.AppliedLitres;
            WetRadius=.046f+.31f*Mathf.Sqrt(litres);
            WetOpacity=Math.Clamp(litres*16,0,1);soakFrom=-1;
        }else if(wetBed!=0&&id!=wetBed){
            // Cancellation releases the projection without marking the soil.
            if(topsoils[wetBed].precise<=wetBefore){ClearPour();return;}
            if(soakFrom<0)soakFrom=clock;
            float elapsed=(clock-soakFrom)/2.3f;
            if(elapsed>=1){ClearPour();return;}
            WetOpacity=1-Mathf.SmoothStep(0,1,elapsed);
        }else return;
        float absorbed=1-WetOpacity;
        film!.SetShaderParameter("pour",new Vector4(PourAt.X,PourAt.Y,WetRadius+.21f*absorbed,WetOpacity));
        film.SetShaderParameter("absorbed",absorbed);
        film.SetShaderParameter("contact",hit);
    }
}
