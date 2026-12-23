using Godot;  // ↳ Importiert Godot

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Landscape  // ↳ Definiert die Klasse Landscape
{  // ↳ Beginn von Landscape
    // Two different scales and a quarter turn break repeated patches. The
    // normal axes turn with the second scan. The outer bank falls back to the
    // same pigments as the floodplain when individual blades become subpixel.
    // Grass and soil query the same gutters. Only the terrain receives the
    // sub-centimetre rim. A whole clump bends at its roots in the vertex pass.
    const string Drainage = """
        vec2 gutter_flow(vec2 p,float water,float d){
            if(water<=.42||d>=34.||max(abs(p.x),abs(p.y))>=34.9)return vec2(0.);
            vec2 gutter=vec2(.947,0.)/74.;
            vec2 site=(p+vec2(37.))/74.;
            vec3 walls=textureLod(cover,site+gutter,0.).rgb+textureLod(cover,site-gutter,0.).rgb+
                       textureLod(cover,site+gutter.yx,0.).rgb+textureLod(cover,site-gutter.yx,0.).rgb;
            float flow=clamp(.65*walls.b+.94*walls.g+.51*walls.r,0.,1.);
            flow*=smoothstep(.48,.82,water)*(1.-smoothstep(27.,34.,d));
            float depression=.427+.179*sin(3.21*p.x+sin(4.06*p.y))+.196*cos(4.82*p.y+.91*p.x);
            depression+=.095*cos(10.36*p.x-7.11*p.y)+.08*sin(4.38*p.x+12.65*p.y);
            return vec2(flow,flow*smoothstep(.33,.69,depression+.15*(water-.74)));
        }
        """;  // ↳ Ergänzt das Feld Drainage
    // Die Grafikprobe liest den Wasserfilm der Wiese direkt aus diesem Geländeshader.
    internal const string Grass = """
        shader_type spatial;
        render_mode cull_disabled, diffuse_burley;
        uniform sampler2D fibres : repeat_enable,filter_linear_mipmap;
        uniform sampler2D living_soil : filter_linear,repeat_disable;
        uniform sampler2D ground_water : filter_linear,repeat_disable;
        uniform sampler2D loam : repeat_enable,filter_linear_mipmap_anisotropic;
        uniform sampler2D cover : repeat_disable,filter_linear;
        uniform sampler2D open_soil : repeat_disable,filter_linear;
        uniform sampler2D footing : repeat_disable,filter_linear;
        uniform bool offsite=false;
        uniform sampler2D sod_colour : repeat_enable,filter_linear_mipmap_anisotropic;
        uniform sampler2D sod_normal : repeat_enable,filter_linear_mipmap_anisotropic;
        uniform sampler2D sod_rough : repeat_enable,filter_linear_mipmap;
        uniform sampler2D meadow_colour : repeat_enable,filter_linear_mipmap_anisotropic;
        uniform sampler2D meadow_normal : repeat_enable,filter_linear_mipmap_anisotropic;
        uniform sampler2D meadow_rough : repeat_enable,filter_linear_mipmap;
        """+Drainage+"\n"+WindField.Code+"\n"+WindField.Imprint+"""
        global uniform float bp_reflections;
        """+GardenReflection.Cast+"""
        uniform int detail = 1;
        global uniform vec4 bp_air;
        global uniform float bp_detail;
        uniform sampler2D litter_colour : repeat_enable,filter_linear_mipmap_anisotropic;
        uniform sampler2D litter_normal : repeat_enable,filter_linear_mipmap_anisotropic;
        uniform sampler2D litter_rough : repeat_enable,filter_linear_mipmap;
        uniform vec4 climate;
        varying vec3 pos;
        void vertex() {
            pos = VERTEX;
        }
        void fragment() {
            vec2 p=pos.xz;
            vec2 drift=texture(fibres,p*.00032).rg;
            vec3 tuft=texture(fibres,p*.0043).rgb;
            vec4 grass=texture(fibres,p*.051);
            vec3 grain=grass.rgb;
            float d=length(VERTEX);
            float density=.41*COLOR.r+.21*COLOR.g+.23*drift.r+.15*tuft.r;
            vec2 offset=(tuft.rg-vec2(.5,.3))*.36+(grain.gb-grain.bg)*.15;
            vec4 border=texture(cover,(p+offset+vec2(37.))/74.);
            vec3 edge=border.rgb;
            float patch=smoothstep(.17,.83,density+.12*(tuft.g-grain.g));
            float wear=smoothstep(.04,.68,edge.r+.72*edge.b+.78*edge.g);
            if(max(abs(p.x),abs(p.y))<36.)wear=max(wear,smoothstep(.3,.7,texture(open_soil,p/72.+.5).r));  // ↳ Offene Erde in Zehntelmetern mit rundem Rand (BP-046.03).
            // Moss, straw and young blades grow through a common root layer.
            vec3 turf=mix(vec3(.129,.222,.102),vec3(.328,.424,.154),patch);
            float dry=smoothstep(.56,.79,density+.17*(drift.g-.3)+climate.x*.113);
            turf=mix(turf,vec3(.47,.392,.192),dry*.44);
            turf*=mix(vec3(1.),vec3(1.11,.98,.91),climate.x);
            turf=mix(turf,vec3(.392,.349,.178)*(.64+.56*patch),climate.y*(.42+.21*tuft.r));
            turf=mix(turf,vec3(.423,.39,.288),COLOR.b);
            vec4 zone=surroundings(p);
            // Short grass keeps green stubble and a light scatter of clippings.
            // A worn route is separately driven by the traffic map below.
            float clipped=(1.-smoothstep(.18,.69,zone.b))*(1.-smoothstep(.02,.38,wear));
            float track=(1.-zone.b)*.65*(1.-clipped)+zone.g*.24;
            turf=mix(turf,vec3(.34,.268,.152),clamp(track,0.,1.));
            vec3 earth=mix(vec3(.238,.169,.107),vec3(.449,.351,.258),edge.r);
            turf=mix(turf,earth,wear*.91);
            vec3 stubble=mix(vec3(.171,.243,.073),vec3(.439,.481,.196),tuft.g);
            turf=mix(turf,stubble*(.79+.41*grain.g),clipped*.91);
            float actual=0.;  // ↳ Außerhalb des Hofrasters gibt es keine gespeicherte Streu.
            if(max(abs(p.x),abs(p.y))<36.){
                vec4 layer=texture(living_soil,p/72.+.5);  // ↳ Ein gemeinsamer Zugriff für Humus, Spuren, Moos und Streu.
                actual=layer.g;  // ↳ Die Nahansicht verwendet dieselbe Menge wie die Fernfarbe.
                turf=mix(turf,vec3(.17,.266,.11)*(.57+.94*tuft.g),layer.r*(1.-wear));
                turf=mix(turf,vec3(.434,.271,.103),layer.g*smoothstep(.21,.8,tuft.b));  // ↳ Auch bei geringer Detailstufe bleibt echte Streu sichtbar.
                turf=mix(turf,vec3(.234,.194,.128),layer.a*.63);
                turf*=1.-layer.b*.13;
            }
            // Project a softly travelling cloud field along the same sun and
            // wind axes as the canopy. It has come as far as the wind of each
            // moment carried it. The clock stops while the game is paused.
            vec2 cast=p-bp_light.xz*(16.-pos.y)/max(.23,bp_light.y);
            vec2 movement=bp_clouds.xy;
            float cloud=texture(fibres,(cast-movement)*.00076).r;
            float shade=smoothstep(.29,.64,cloud)*bp_weather.w*bp_light.w;
            float light=1.-.24*shade-.052*(1.-patch);
            float contact=clamp(edge.g+.55*edge.b,0.,1.);
            turf*=1.-.14*smoothstep(.04,.49,contact)*(1.-smoothstep(.49,.95,contact));
            float fringe=smoothstep(.09,.52,wear)*(1.-smoothstep(.59,.88,wear));
            turf=mix(turf,vec3(.296,.241,.15)*(.83+.34*grain.r),fringe*tuft.b*.57);
            float frozen=max(climate.z,bp_weather.z);
            float powder=clamp(.24+.44*drift.r+.29*tuft.r+.21*zone.r-.19*wear-.17*COLOR.b,0.,1.);
            float frost=smoothstep(.135,.56,frozen*powder);
            float blend=smoothstep(.35,.75,density+.32*(tuft.r-.5)+.17*(grain.b-.36));
            blend*=1.-.68*wear;
            vec2 warp=vec2(drift.x-drift.y,tuft.g-.47)*.174;
            vec2 uv=p*.434+offset*.044+warp;
            vec2 uv2=vec2(-p.y,p.x)*.629+offset*.042-warp.yx;
            if(offsite)uv=p*.071+warp*.53+offset*.19;
            vec3 a=texture(sod_colour,uv).rgb;
            if(offsite)a*=vec3(.969,.986,1.59);
            vec3 b=texture(meadow_colour,uv2).rgb;
            vec3 fibres_rgb=mix(a*vec3(2.32,2.64,4.1),b*vec3(1.69,1.94,2.85),blend);
            float nearby=1.-smoothstep(29.,102.,d);
            // The same photographed blades as the base colour, at a
            // shorter scale and with a shallow view-dependent parallax.
            float close=1.-smoothstep(3.+bp_detail,10.+6.*bp_detail,d);
            vec2 straw=texture(fibres,p*.212+warp*.13).gb;
            vec3 cut=vec3(0.);
            if(detail>0&&close>.001){
                vec3 ray=(INV_VIEW_MATRIX*vec4(VIEW,0.)).xyz;
                vec2 flow=p*.841+warp.yx*.57+ray.xz*(.031*(straw.x-straw.y));
                cut=texture(sod_colour,flow).rgb;
            }
            vec3 root=mix(vec3(dot(fibres_rgb,vec3(.26,.64,.1))),fibres_rgb,.43);
            turf*=mix(vec3(1.),clamp(root,vec3(.16),vec3(2.1)),.61+.25*nearby);
            float tips=smoothstep(.15,.83,straw.x+.32*straw.y);
            float undergrowth=close*(1.-wear)*(1.-frost)*zone.b;
            if(detail>0){
                float relief=clamp(dot(cut,vec3(.78,1.53,.39)),.31,1.43);
                turf*=mix(vec3(1.),vec3(.81,.8,.713)+vec3(.44,.49,.58)*(relief-.33)+.125*tips,undergrowth);
            }
            vec3 crust=mix(vec3(.569,.601,.612),vec3(.821,.852,.881),bp_weather.z);
            turf=mix(turf,crust*(.86+.15*grain.g+.091*root.g),frost*.951);
            // Break the turf into islands of worn clay beside well-used paths,
            // bed shoulders and thresholds. Keep the grain fixed in metres.
            float exposed=smoothstep(.22,.72,wear+.57*track+.42*(grain.r-.5)+.28*(tuft.g-.34))*(1.-frost);
            vec3 clay=texture(loam,p*.81+warp*.74).rgb;
            float lumps=clamp(dot(clay,vec3(.69,1.37,.52)),0.,1.);
            turf=mix(turf,clay*mix(vec3(.87,.86,.74),vec3(1.37,1.46,1.49),edge.r),exposed*.86);
            float rough=.91;
            vec2 slope=vec2(0.);
            if(detail>0 && d<103.){
                slope=texture(sod_normal,uv).rg*2.-1.;
                rough=texture(sod_rough,uv).r;
                if(detail>1){
                    vec2 m=texture(meadow_normal,uv2).rg*2.-1.;
                    slope=mix(slope,vec2(m.y,-m.x),blend);
                    rough=mix(rough,texture(meadow_rough,uv2).r,blend);
                }
                if(detail>2){
                    slope+=(texture(sod_normal,uv*3.1).rg-.5)*.25;
                }
                slope*=nearby*(.646-.33*frost);
                slope+=(straw-.357)*(.28*undergrowth);
            }
            // A dry covered bed interrupts the film even when the meadow
            // outside still reflects the sky. A watered bed darkens its own rim.
            // Open ground dries at the pace of its field. Beyond the valley
            // the valley value takes over within the last two metres.
            float field_water=texture(ground_water,p/72.+.5).r;
            float ground=mix(field_water,climate.w,smoothstep(34.,36.,max(abs(p.x),abs(p.y))));
            float water=max(ground,bp_weather.x)*(1.-edge.b)+border.a;
            float level=smoothstep(.48,.95,water);
            float evenness=smoothstep(.94,.997,dot(NORMAL,VIEW_MATRIX[1].xyz));
            if(!offsite&&evenness<.999){  // ↳ Erdterrassen zeigen ihre angeschnittenen Flanken nur am echten Hang.
                float bank=(1.-evenness)*(1.-frost)*(1.-edge.b)*(1.-edge.g);  // ↳ Wasserflächen, Bebauung und Schnee behalten ihre eigene Deckung.
                float seam=sin(pos.y*31.4+.97*tuft.g+.36*drift.r);  // ↳ Die Schichtung folgt der aktuellen Welthöhe statt der Kamerarichtung.
                vec3 stratum=clay*(vec3(1.16,1.08,.94)+.14*seam);  // ↳ Schwach wechselnde Erdlagen auf derselben Textur.
                turf=mix(turf,stratum,bank*(.48+.18*lumps));  // ↳ Gras zum flachen Rand hin stehen lassen.
                rough=mix(rough,.84+.08*tuft.g,bank);  // ↳ Feuchte und Abfluss wirken danach wie auf den übrigen Hängen.
            }  // ↳ Ebene Höfe bleiben unverändert.
            float basin=grass.a*.42+tuft.r*.33+grain.r*.25+.186*wear;
            basin+=.094*sin(p.x*3.71+tuft.g*3.4)*cos(p.y*3.12+grass.r*2.7);
            basin+=exposed*(.194-.24*lumps);
            // Runoff collects along a foundation and around the actual entrance.
            // Sample neighbouring occupancy without adding persistent terrain.
            vec2 drain=gutter_flow(p,water,d)*(1.-edge.b)*(1.-edge.g);
            float runoff=drain.x;
            float channel=smoothstep(.237,.677,drain.y+.119*(lumps-.5));
            basin+=runoff*(.099+.153*tuft.g)+.081*zone.g;
            basin+=.19*channel+.123*(.53-lumps)*runoff;
            turf=mix(turf,clay*vec3(.946,1.05,1.13),channel*(1.-frost)*.96);
            float film=evenness*level*smoothstep(.81-.26*level,.869-.244*level,basin)*(1.-frost);
            film*=max(.28,max(.89*runoff,wear))*(1.-edge.b)*(1.-edge.g);
            film=max(film,channel*evenness*(1.-frost)*smoothstep(.42,.745,water));
            // Fallen leaves collect below actual crown silhouettes. The autumn
            // layer spreads further over open ground but never covers a path.
            float shadow=1.-smoothstep(.59,.986,COLOR.a);
            float debris=max(clamp(shadow+.27*zone.r+.42*climate.y,0.,1.),smoothstep(.01,.38,actual));  // ↳ Streu und vorhandenen saisonalen Laubfall nicht addieren.
            float litter=smoothstep(.22,.77,debris+.36*(tuft.g-.45))*(1.-wear)*(1.-frost);
            if(litter>.01&&bp_detail>.5&&d<94.){
                vec2 patch=p*.53+warp*.45+offset*.08;
                vec3 humus=texture(litter_colour,patch).rgb;
                float fraction=litter*(.43+.4*climate.y+.15*grain.g)*(1.-smoothstep(65.,94.,d));
                turf=mix(turf,humus*vec3(.67,.69,.65),fraction);
                slope=mix(slope,texture(litter_normal,patch).rg*2.-1.,fraction*.83);
                rough=mix(rough,texture(litter_rough,patch).r,fraction);
                film*=1.-fraction;
            }
            vec3 c=turf*COLOR.a*light*(1.-.33*edge.g-.14*edge.b);
            c*=1.-water*(.105+.155*wear+.135*exposed);
            c*=1.-.17*exposed*(1.-lumps);
            slope*=1.-.39*exposed;
            slope*=1.-.709*channel;
            c*=1.-.19*border.a*fringe;
            c*=1.-runoff*(.24+.116*grain.g);
            float glint=pow(1.-clamp(dot(NORMAL,VIEW),0.,1.),3.);
            if(film>.05&&bp_weather.y>.03&&d<19.){
                // One short-lived impact per patch with independent timing and centre.
                vec2 rain=mat2(vec2(1.69,1.26),vec2(-1.26,1.69))*p;
                vec3 seed=fract(floor(rain).xyx*vec3(.1031,.11369,.13787));
                seed+=dot(seed,seed.yzx+19.19);
                seed=fract((seed.xxy+seed.yzz)*seed.zyx);
                float age=fract(bp_wind.w*(1.09+1.23*seed.y)+seed.z);
                vec2 wave=fract(rain)-.5-(seed.xy-.5)*.294;
                float crest=length(wave)-age*.29;
                vec2 impact=wave*cos(109.*crest)*(1.-smoothstep(.0,.065,abs(crest)))*(1.-age)*1.73;
                NORMAL=normalize(NORMAL+(VIEW_MATRIX*vec4(impact.x,0.,impact.y,0.)).xyz*(film*bp_weather.y));
            }
            // Ohne Spiegelungen bleibt der matte Wasserton. Ab „Himmel“ leuchtet weiter unten
            // der gespiegelte Himmel selbst, sonst färbt ihn das warme Sonnenlicht grau wie Schnee.
            c=mix(c,vec3(.285,.391,.453),film*(.18+.56*glint)*(1.-step(.5,bp_reflections)));  // ↳ Nur bei „Spiegelungen: Aus“ (BP-103.03).
            if(max(abs(p.x),abs(p.y))<36.){
                float base=texture(footing,p/72.+.5).r;
                c*=1.-base*(.34+.08*water);
                film*=1.-.56*base;
            }
            float track_wet=smoothstep(.35,.76,water);
            if(d<22.&&(track_wet>.01||frost>.01)){
                float step_mark=print_mask(p,bp_wind.w)*(1.-smoothstep(13.,22.,d));
                c*=1.-step_mark*max(.35*track_wet,.46*frost);
                film*=1.-step_mark*.91;
                rough=mix(rough,.47,step_mark);
            }
            if(film>.023&&bp_reflections>.5){  // ↳ Stehendes Wasser zeigt ab „Himmel“ in jeder Entfernung den Himmel (BP-103.03).
                vec3 base=mat3(INV_VIEW_MATRIX)*NORMAL;
                vec3 ripple=normalize(base+vec3(slope.x,0.,-slope.y)*.055);
                vec3 ray=reflect(-(mat3(INV_VIEW_MATRIX)*VIEW),ripple);
                vec3 sky=mix(vec3(.717,.784,.85),vec3(.121,.406,.673),.85*max(0.,ray.y));  // ↳ Etwas heller als reines Zenitblau, Farbton und Sättigung wie die Pfützen im Zielbild.
                // Bei tiefer Sonne leuchtet nur der Himmel zur Sonne hin golden. Abgewandt bleibt das Wasser blau.
                float low_sun=(1.-smoothstep(.252,.828,bp_light.y))*(1.-bp_weather.w);
                float sunward=pow(clamp(dot(ray,normalize(bp_light.xyz+vec3(0.,.0001,0.))),0.,1.),3.);  // ↳ Eins in Sonnenrichtung, null im Rücken der Sonne.
                sky=mix(sky,vec3(.79,.742,.61),.62*low_sun*sunward);  // ↳ Die Startansicht am Morgen blickt von der Sonne weg und spiegelt Blau.
                sky=mix(sky,vec3(.559,.61,.65),bp_weather.w)*bp_light.w;
                float mirror=step(1.5,bp_reflections)*(1.-smoothstep(24.,38.,d));  // ↳ Gartenformen nur nah und ab „Himmel & Ufer“.
                if(mirror>0.)sky=mix(sky,garden_mirror(pos,ray,sky),mirror);  // ↳ Die Formen blenden mit der Entfernung weich aus.
                float image=film*mix(.18+.56*glint,.78+.2*glint,mirror)*(1.-bp_air.z);  // ↳ Ferne Pfützen spiegeln schwächer, wie vorher der matte Wasserton.
                EMISSION=(OUTPUT_IS_SRGB?sky:sky*sky)*image;
                c*=1.-image;
            }
            ALBEDO=OUTPUT_IS_SRGB?c:pow(max(c,vec3(0.)),vec3(2.2));
            SPECULAR=.092+.084*water+.26*film;
            ROUGHNESS=mix(.59+.39*rough-.14*water,.146,film);
            NORMAL=normalize(NORMAL+(VIEW_MATRIX*vec4(slope.x,0.,-slope.y,0.)).xyz*(1.-film));
        }
        """;  // ↳ Ergänzt das Feld Grass

    void PrepareGround(ShaderMaterial material)  // ↳ Definiert die Aktion PrepareGround
    {  // ↳ Beginn von PrepareGround
        WindField.BindGround(material);  // ↳ Ruft WindField.BindGround mit material auf
        GardenReflection.Bind(material);  // ↳ Ruft GardenReflection.Bind mit material auf
        material.SetShaderParameter("loam",Haven.Get("Erde").Colour);  // ↳ Ruft material.SetShaderParameter auf
        Haven.Ground(material);  // ↳ Ruft Haven.Ground mit material auf
        Haven.Bind(Haven.Id("Gras","Wiese"),material,"meadow");  // ↳ Ruft Haven.Bind auf
        Haven.Get("Erde","Laub").Bind(material,"litter");  // ↳ Ruft Bind auf
    }  // ↳ Ende von PrepareGround

    internal void ReliefQuality(int option)  // ↳ Definiert die Aktion ReliefQuality
    {  // ↳ Beginn von ReliefQuality
        ((ShaderMaterial)groundFinish).SetShaderParameter("detail",option);  // ↳ Ruft ((ShaderMaterial….SetShaderParameter auf
    }  // ↳ Ende von ReliefQuality
}  // ↳ Ende von Landscape
