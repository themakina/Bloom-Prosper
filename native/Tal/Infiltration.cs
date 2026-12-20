using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public static partial class Crops  // ↳ Definiert die Klasse Crops
{  // ↳ Beginn von Crops
    // The pore water content comes exclusively from this bed. Neither rain
    // nor meadow humidity can wet the surface through a closed glass roof.
    static readonly ShaderMaterial?[] crusts=new ShaderMaterial?[101];  // ↳ Initialisiert crusts mit new ShaderMaterial?[101]
    static Shader? furrows;  // ↳ Legt furrows vom Typ Shader? an
    // The standard maps stay live until the entire requested level is ready.
    // Profile changes in flight select from the completed maps, never from an
    // earlier request. No material or texture is created per plot or per frame.
    static readonly Haven.Entry field=Haven.Select("Textur","Erde");  // ↳ Initialisiert field mit Haven.Select("Textur","Erde")
    internal static readonly string[] NearSoil=[  // ↳ Zwei Nahkarten und ein vollständiger hochauflösender Bodensatz.
        field.Channel("diff",2),field.Channel("nor_gl",2),  // ↳ Die bisherige Stufe Hoch bleibt bei 2K.
        field.Channel("diff",4),field.Channel("nor_gl",4),field.Channel("rough",4),  // ↳ Farbe, Normalen und Rauheit bilden den Anfang des 4K-Satzes.
        field.Channel("ao",4),field.Channel("disp",4)];  // ↳ Abschattung und Höhenprofil ergänzen die feinen Bodenstrukturen.
    static readonly MapFamily pigments=new(NearSoil[..2]);  // ↳ Hält bei höherer Auflösung das 2K-Paar zum direkten Zurückschalten bereit.
    static readonly MapFamily fineSoil=new(NearSoil[2..]);  // ↳ Stellt alle fünf Karten gemeinsam bereit.
    internal static bool SoilPending=>pigments.Pending||fineSoil.Pending;  // ↳ Die Profilprobe wartet auch auf abgewählte Karten.
    static SurfaceSet? soilSet;  // ↳ Legt soilSet vom Typ SurfaceSet? an
    internal static SurfaceSet Loam=>soilSet??=Haven.Get("Erde");  // ↳ Loam liefert soilSet??=Haven.Get("Erde")
    internal static void SoilQuality(int texture,int detail)  // ↳ Definiert die Aktion SoilQuality
    {  // ↳ Beginn von SoilQuality
        pigments.Request(texture>=2);  // ↳ Ruft pigments.Request mit texture>=2 auf
        fineSoil.Request(texture>=3&&detail>=3);  // ↳ Ruft fineSoil.Request mit texture>=3&&detail>=3 auf
        Retile();  // ↳ Ruft Retile auf
    }  // ↳ Ende von SoilQuality
    internal static void PollSoil()  // ↳ Definiert die Aktion PollSoil
    {  // ↳ Beginn von PollSoil
        // Drain both queues even when the colour pair has just arrived.
        bool loaded=pigments.Poll();  // ↳ Initialisiert loaded mit pigments.Poll()
        if(fineSoil.Poll()||loaded)Retile();  // ↳ Ruft Retile auf, falls fineSoil.Poll()||loaded
    }  // ↳ Ende von PollSoil
    static void Retile()  // ↳ Definiert die Aktion Retile
    {  // ↳ Beginn von Retile
        var next=Haven.Get("Erde");  // ↳ Initialisiert next mit Haven.Get("Erde")
        if(fineSoil.Ready)next=new(fineSoil[0],fineSoil[1],fineSoil[2],fineSoil[3],fineSoil[4]);  // ↳ Bindet nur den vollständigen und weiterhin gewählten 4K-Satz.
        else if(pigments.Ready)next=next with{Colour=pigments[0],Normal=pigments[1]};  // ↳ Nutzt bei Hoch die beiden Nahkarten neben den unveränderten Grundkarten.
        if(next==soilSet)return;  // ↳ Beendet den Aufruf, falls next==soilSet
        soilSet=next;  // ↳ Setzt soilSet auf next
        foreach(var skin in crusts)if(skin!=null)next.Bind(skin,"soil");  // ↳ Verarbeitet jedes skin aus crusts
    }  // ↳ Ende von Retile
    internal static ShaderMaterial FieldSkin(int moisture)  // ↳ Definiert FieldSkin mit Rückgabetyp ShaderMaterial
    {  // ↳ Beginn von FieldSkin
        int band=Math.Clamp(moisture,0,100);  // ↳ Initialisiert band mit den begrenzten Wert aus (moisture,0,100)
        if(crusts[band]!=null)return crusts[band]!;  // ↳ Liefert crusts[band]!, falls crusts[band]!=null
        var coat=SoilMoisture(band);  // ↳ Initialisiert coat mit SoilMoisture(band)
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
            uniform sampler2D strata : repeat_disable, filter_linear;  // ↳ Der Weltboden mischt benachbarte Standorte stetig.
            uniform sampler2D sand_colour : source_color, repeat_enable, filter_linear_mipmap_anisotropic;  // ↳ Heller Sand aus dem vorhandenen Ufersatz.
            uniform sampler2D sand_normal : hint_normal, repeat_enable, filter_linear_mipmap;  // ↳ Die Kornstruktur erhält eine eigene Lichtwirkung.
            uniform sampler2D sand_rough : repeat_enable, filter_linear_mipmap;  // ↳ Trockene Körner streuen Licht anders als Lehm.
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
                vec4 deposits=texture(living_soil,grain/(1.07*72.)+.5);  // ↳ Dieselbe Streu und derselbe Humus wie auf der gemähten Wiese.
                float humus=deposits.b;  // ↳ Dunkler Boden folgt dem bereits umgesetzten Anteil.
                vec2 organic=grain*.83+vec2(.159,.41);
                float mulch=texture(organic_rough,organic).r;
                float coarse=texture(soil_rough,grain).r;
                float pores=texture(soil_rough,UV*3.1+grain*.36).r;
                vec2 drift=vec2(coarse-pores,height-cavities)*.11;  // ↳ Feine Körner verschieben den weichen Saum statt gerader Rasterlinien.
                vec2 zone=grain/(1.07*6.)+vec2(6.)+drift;  // ↳ Die Furchen liegen weiterhin im Beet, die Bodenarten im Tal.
                vec2 f=fract(zone);  // ↳ Nur im Grenzbereich die Gewichte des Nachbarn einblenden.
                vec2 weights=.5*(smoothstep(vec2(0.),vec2(.26),f)+smoothstep(vec2(.74),vec2(1.),f));  // ↳ Kontinuierlicher Übergang mit flachem Auslauf.
                vec4 ground=texture(strata,(floor(zone)+weights)/12.);  // ↳ Die vier Bodenarten einzeln mischen statt Materialnummern zu interpolieren.
                vec2 dunes=grain*.77+vec2(.094,.348);  // ↳ Sandkörner schließen auch an schrägen Beetkanten ortsfest an.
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
                float chips=smoothstep(.01,.53,deposits.g)*smoothstep(.21,.68,mulch+.24*pores)*clay;  // ↳ Schnittgut und Laub decken die Krume nach der vorhandenen Streumenge ab.
                litter=max(litter,chips*.95);  // ↳ Dieselbe Streu nicht zweimal als Humus und Mulch auftragen.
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
                pigment=mix(pigment,texture(sand_colour,dunes).rgb*vec3(.94,.87,.76),ground.g*.78);  // ↳ Sand hebt sich vom dunkleren Grund ab, die Erdfurchen bleiben sichtbar.
                pigment*=vec3(1.)-ground.b*vec3(.31,.29,.25)+ground.a*vec3(.15,.02,-.06);  // ↳ Humus verdunkelt und Ton wärmt den vorhandenen Lehmton.
                rough=mix(rough,texture(sand_rough,dunes).r,ground.g);  // ↳ Auch auf feuchtem Sand gilt die vorhandene Wasserbilanz.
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
                broad=mix(broad,texture(sand_normal,dunes).rg*2.-1.,ground.g*.76);  // ↳ Die Korngröße folgt dem Sandanteil unter der Streu.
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
            """};  // ↳ Ende von Anfangswerte
        var skin=new ShaderMaterial{Shader=shader};  // ↳ Initialisiert skin mit ein neues Objekt vom Typ ShaderMaterial
        Loam.Bind(skin,"soil");  // ↳ Ruft Loam.Bind auf
        Haven.Get("Erde","Laub","feucht").Bind(skin,"organic");  // ↳ Ruft Bind auf
        Haven.Get("Erde","Ufer").Bind(skin,"sand");  // ↳ Vorhandene Farb-, Normalen- und Rauheitskarten des Sands gemeinsam verwenden.
        skin.SetShaderParameter("strata",SurfaceHistory.Strata());  // ↳ Alle Feuchtestufen sind an dieselbe Bodenkarte gebunden.
        skin.SetShaderParameter("living_soil",WindField.Soil());  // ↳ Ruft skin.SetShaderParameter auf
        skin.SetShaderParameter("treatment",WindField.SurfaceWork());  // ↳ Ruft skin.SetShaderParameter auf
        var c=coat.AlbedoColor;  // ↳ Initialisiert c mit coat.AlbedoColor
        skin.SetShaderParameter("tone",new Vector4(c.R,c.G,c.B,1));  // ↳ Ruft skin.SetShaderParameter auf
        skin.SetShaderParameter("moisture",new Vector3(band*.01f,coat.Roughness,coat.MetallicSpecular));  // ↳ Ruft skin.SetShaderParameter auf
        return crusts[band]=skin;  // ↳ Liefert crusts[band]=skin
    }  // ↳ Ende von FieldSkin
}  // ↳ Ende von Crops

public partial class WorldView  // ↳ Definiert die Klasse WorldView
{  // ↳ Beginn von WorldView
    // One transient wet edge on the existing furrow mesh. The simulation owns
    // moisture and the can. Only the completed dose changes the shared topcoat.
    internal float WaterMark(Site site)=>windMap.Stain(site);  // ↳ WaterMark liefert windMap.Stain(site)
    int wetBed;  // ↳ Legt wetBed vom Typ int an
    decimal wetBefore;  // ↳ Legt wetBefore vom Typ decimal an
    float soakFrom=-1;  // ↳ Initialisiert soakFrom mit -1
    internal int WetBed=>wetBed;  // ↳ WetBed liefert wetBed
    internal decimal WetStart=>wetBefore;  // ↳ WetStart liefert wetBefore
    internal bool Applied=>soakFrom>=0;  // ↳ Applied liefert soakFrom>=0
    MeshInstance3D? wetGround;  // ↳ Legt wetGround vom Typ MeshInstance3D? an
    ShaderMaterial? film;  // ↳ Legt film vom Typ ShaderMaterial? an
    internal Vector2 PourAt {get;private set;}  // ↳ Definiert die Eigenschaft PourAt vom Typ Vector2
    internal float WetRadius {get;private set;}  // ↳ Definiert die Eigenschaft WetRadius vom Typ float
    internal float WetOpacity {get;private set;}  // ↳ Definiert die Eigenschaft WetOpacity vom Typ float

    static ShaderMaterial MakeFilm(){  // ↳ Definiert MakeFilm mit Rückgabetyp ShaderMaterial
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
            """};  // ↳ Ende von Anfangswerte
        var layer=new ShaderMaterial{Shader=shader,RenderPriority=-3};  // ↳ Initialisiert layer mit ein neues Objekt vom Typ ShaderMaterial
        Haven.Get("Erde").Bind(layer,"soil");  // ↳ Ruft Haven.Get("Erde").Bind auf
        return layer;  // ↳ Liefert layer
    }  // ↳ Ende von MakeFilm

    void ClearPour(){  // ↳ Definiert die Aktion ClearPour
        if(IsInstanceValid(wetGround))wetGround!.MaterialOverlay=null;  // ↳ Setzt wetGround!.MaterialOverlay auf null, falls IsInstanceValid(wetGround)
        wetGround=null;wetBed=0;soakFrom=-1;WetRadius=WetOpacity=0;  // ↳ Setzt wetGround auf null
    }  // ↳ Ende von ClearPour
    void ShowPour(Person actor,int id){  // ↳ Definiert die Aktion ShowPour
        if(wetBed!=0&&(wetBed!=id&&id!=0||!IsInstanceValid(wetGround)||  // ↳ Ruft ClearPour auf, falls wetBed!=0&&(wetBed!=id&&id!…
            !topsoils.TryGetValue(wetBed,out var old)||old.node!=wetGround))ClearPour();  // ↳ Ergänzt die Bedingung wetBed!=0&&(wetBed!=id&&id!…
        var hit=Vector3.Zero;  // ↳ Initialisiert hit mit Vector3.Zero
        if(id!=0&&actor.Dose>0&&actor.AppliedLitres>0&&topsoils.TryGetValue(id,out var cover)){  // ↳ Führt den Zweig aus, wenn id!=0&&actor.Dose>0&&actor…
            // At the end the soil has taken up the dose. The final footprint
            // remains reconstructible when the stream is culled or after load.
            var point=Vector2.Zero;  // ↳ Initialisiert point mit Vector2.Zero
            if(actor.Specks>0&&actor.Poured<1){  // ↳ Führt den Zweig aus, wenn actor.Specks>0&&actor.Poured<1
                var local=cover.node.ToLocal(actor.Impact);  // ↳ Initialisiert local mit cover.node.ToLocal(actor.Impact)
                hit=new(local.X,local.Z,actor.Poured);  // ↳ Setzt hit auf eine neue Instanz mit (local.X,local.Z,actor.Poured)
                point=new Vector2(hit.X,hit.Y)*(1-Mathf.SmoothStep(.49f,1,actor.Poured));  // ↳ Setzt point auf new Vector2(hit.X,hit.Y)*(1-Mathf…
            }  // ↳ Ende von Bedingung actor.Specks>0&&actor.Poured<1
            if(Math.Abs(point.X)>.98f||Math.Abs(point.Y)>.98f)return;  // ↳ Beendet den Aufruf, falls Math.Abs(point.X)>.98f||Math.Abs(point.Y…
            if(wetBed!=id){  // ↳ Führt den Zweig aus, wenn wetBed!=id
                wetBed=id;wetBefore=cover.precise;wetGround=cover.node;  // ↳ Setzt wetBed auf id
                wetGround.MaterialOverlay=film??=MakeFilm();  // ↳ Setzt wetGround.MaterialOverlay auf film??=MakeFilm()
            }  // ↳ Ende von Bedingung wetBed!=id
            PourAt=point;  // ↳ Setzt PourAt auf point
            float litres=actor.AppliedLitres;  // ↳ Initialisiert litres mit actor.AppliedLitres
            WetRadius=.046f+.31f*Mathf.Sqrt(litres);  // ↳ Setzt WetRadius auf .046f+.31f*Mathf.Sqrt(litres)
            WetOpacity=Math.Clamp(litres*16,0,1);soakFrom=-1;  // ↳ Setzt WetOpacity auf den begrenzten Wert aus (litres*16,0,1)
        }else if(wetBed!=0&&id!=wetBed){  // ↳ Ende von Bedingung id!=0&&actor.Dose>0&&actor…
            // Cancellation releases the projection without marking the soil.
            if(topsoils[wetBed].precise<=wetBefore){ClearPour();return;}  // ↳ Führt den Zweig aus, wenn topsoils[wetBed].precise<=wetBefore
            if(soakFrom<0)soakFrom=clock;  // ↳ Setzt soakFrom auf clock, falls soakFrom<0
            float elapsed=(clock-soakFrom)/2.3f;  // ↳ Initialisiert elapsed mit (clock-soakFrom)/2.3f
            if(elapsed>=1){ClearPour();return;}  // ↳ Führt den Zweig aus, wenn elapsed>=1
            WetOpacity=1-Mathf.SmoothStep(0,1,elapsed);  // ↳ Setzt WetOpacity auf 1-Mathf.SmoothStep(0,1,elapsed)
        }else return;  // ↳ Ende von Bedingung wetBed!=0&&id!=wetBed
        float absorbed=1-WetOpacity;  // ↳ Initialisiert absorbed mit 1-WetOpacity
        film!.SetShaderParameter("pour",new Vector4(PourAt.X,PourAt.Y,WetRadius+.21f*absorbed,WetOpacity));  // ↳ Ruft film!.SetShaderParameter auf
        film.SetShaderParameter("absorbed",absorbed);  // ↳ Ruft film.SetShaderParameter auf
        film.SetShaderParameter("contact",hit);  // ↳ Ruft film.SetShaderParameter auf
    }  // ↳ Ende von ShowPour
}  // ↳ Ende von WorldView
