using Godot;  // ↳ Importiert Godot

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public static partial class Architecture  // ↳ Definiert die Klasse Architecture
{  // ↳ Beginn von Architecture
    // Diffuse scans are normalised to their measured mean so that paint colours
    // survive the material change. Rain darkens unsealed surfaces preferentially.
    static readonly Dictionary<Coat,(string Scan,Vector3 Mean,float Amount,float Strength)> coatings=new(){  // ↳ Initialisiert coatings mit eine neue Instanz mit ()
        [Coat.Run]=(Haven.Id("Erde","Auslauf"),new(.209f,.143f,.073f),.98f,.95f),  // ↳ Setzt [Coat.Run] auf (Haven.Id("Erde","Auslauf"),new(.209f,…
        [Coat.Slate]=(Haven.Id("Stein","Dach","bewittert"),new(.563f,.523f,.459f),.5f,.76f),  // ↳ Setzt [Coat.Slate] auf (Haven.Id("Stein","Dach","bewittert"),new(…
        [Coat.Siding]=(Haven.Id("Holz","Schalung"),new(.297f,.239f,.196f),.91f,.8f),  // ↳ Setzt [Coat.Siding] auf (Haven.Id("Holz","Schalung"),new(.297f,…
        [Coat.HallFloor]=(Haven.Id("Stein","Boden","Halle"),new(.201f,.188f,.176f),.67f,.66f),  // ↳ Setzt [Coat.HallFloor] auf (Haven.Id("Stein","Boden","Halle"),new(…
        [Coat.Asphalt]=(Haven.Id("Stein","Boden","Verkehr"),new(.356f,.353f,.333f),.82f,.91f),  // ↳ Setzt [Coat.Asphalt] auf (Haven.Id("Stein","Boden","Verkehr"),new(…
        [Coat.Lime]=(Haven.Id("Stein"),new(.549f,.527f,.457f),.53f,.37f),  // ↳ Setzt [Coat.Lime] auf (Haven.Id("Stein"),new(.549f,.527f,.457f),…
        [Coat.RiverStone]=(Haven.Id("Stein","Fels"),new(.397f,.365f,.272f),.83f,.86f),  // ↳ Setzt [Coat.RiverStone] auf (Haven.Id("Stein","Fels"),new(.397f,.365f,…
        [Coat.Mineral]=(Haven.Id("Stein"),new(.549f,.527f,.457f),.97f,.96f),  // ↳ Setzt [Coat.Mineral] auf (Haven.Id("Stein"),new(.549f,.527f,.457f),…
        [Coat.Timber]=(Haven.Id("Holz"),new(.417f,.383f,.341f),.57f,.56f),  // ↳ Setzt [Coat.Timber] auf (Haven.Id("Holz"),new(.417f,.383f,.341f),…
        [Coat.Joinery]=(Haven.Id("Holz","Beschlag"),new(.258f,.189f,.129f),.61f,.4f),  // ↳ Setzt [Coat.Joinery] auf (Haven.Id("Holz","Beschlag"),new(.258f,…
        [Coat.Brick]=(Haven.Id("Stein","Mauer"),new(.94f,.94f,.94f),1f,.98f),  // ↳ Setzt [Coat.Brick] auf (Haven.Id("Stein","Mauer"),new(.94f,.94f,…
        [Coat.Flagstone]=(Haven.Id("Stein","Boden"),new(.53f,.46f,.363f),.92f,.81f),  // ↳ Setzt [Coat.Flagstone] auf (Haven.Id("Stein","Boden"),new(.53f,.46f,…
        [Coat.Tile]=(Haven.Id("Stein","Dach"),new(.57f,.313f,.168f),.37f,.31f)  // ↳ Setzt [Coat.Tile] auf (Haven.Id("Stein","Dach"),new(.57f,.313f,…
    };  // ↳ Ende von Anfangswerte
    static readonly Dictionary<Coat,Material> materials=[];  // ↳ Initialisiert materials mit []
    static Shader? plaster,glazing,paving,woodFinish;  // ↳ Legt plaster, glazing, paving, woodFinish vom Typ Shader? an

    // Die Schieferprobe in ArtChecks liest die Flechtenregel direkt aus diesem Shader.
    internal const string CladdingCode="""
        shader_type spatial;
        render_mode diffuse_burley;
        global uniform vec4 bp_weather;
        global uniform vec4 bp_light;
        """+WeatherView.TradeRoof+"""
        uniform sampler2D layer_colour : repeat_enable, filter_linear_mipmap_anisotropic;
        uniform sampler2D layer_normal : repeat_enable, filter_linear_mipmap_anisotropic;
        uniform sampler2D layer_rough : repeat_enable, filter_linear_mipmap;
        """+SurfaceHistory.Coat+"""
        global uniform float bp_detail;
        #ifdef TIMBER
        uniform bool joinery=false;  // ↳ Die feine Holzaufnahme hat senkrechte Fasern, die Patina waagerechte.
        uniform sampler2D patina_colour : repeat_enable, filter_linear_mipmap_anisotropic;
        uniform sampler2D patina_normal : repeat_enable, filter_linear_mipmap_anisotropic;
        uniform sampler2D patina_rough : repeat_enable, filter_linear_mipmap;
        #endif
        uniform vec3 mean;
        uniform float strength;
        uniform float absorption;
        uniform bool paving_slab=false;
        uniform bool paint_peels=false;
        uniform bool poultry=false;
        uniform bool slate=false;
        #ifdef STONE
        uniform sampler2D layer_occlusion : repeat_enable, filter_linear_mipmap;
        uniform sampler2D layer_relief : repeat_enable, filter_linear_mipmap;
        #endif
        uniform float relief;
        varying float footing;
        varying vec3 place;
        void vertex(){
            history=finish_at(MODEL_MATRIX[3].xz);
            footing=1.-smoothstep(.015,.46,VERTEX.y);
            place=(MODEL_MATRIX*vec4(VERTEX,1.)).xyz;
        }
        void fragment(){
            float above=max(0.,dot(NORMAL,VIEW_MATRIX[1].xyz));
            float outdoors=open_air(place);
            vec4 climate=climate_at(place.xz);
            float film_water=retained_water(climate,bp_air.y);
            float wet=film_water*(.19+.81*above);
            float run=bp_weather.y*(1.-above)*.24;
            wet=clamp(wet+run,0.,1.);
            float film=outdoors*max(bp_weather.z,bp_air.z*.51)*smoothstep(.51,.85,above);
            vec2 uv=UV;
            #ifdef TIMBER
            if(joinery)uv=UV.yx;  // ↳ Richtet die feine Maserung entlang der Brettachse aus.
            #endif
            // Keep courses continuous. Break repetition only on large floor pours.
            if(paving_slab&&above>.7){
                vec2 flow=sin(place.zx*.57+sin(place.xz*.87));
                uv+=flow*.065;
            }
            #ifdef STONE
            // At grazing angles cap the displacement to a few millimetres.
            vec2 view_t=vec2(dot(VIEW,TANGENT),dot(VIEW,BINORMAL));
            float height=texture(layer_relief,uv).r;
            uv+=view_t*(height-.49)*.0065*(1.-smoothstep(6.,15.,length(VERTEX)));
            float joint=1.-smoothstep(.14,.49,height);
            float shade=texture(layer_occlusion,uv).r;
            wet=clamp(wet+film_water*joint*.4,0.,1.);
            AO=shade;
            #endif
            vec3 texel=texture(layer_colour,uv).rgb;
            vec3 grain=clamp(texel/mean,vec3(.14),vec3(1.68));
            if(slate)grain=mix(vec3(dot(grain,vec3(.333))),grain,.4);  // ↳ Schiefer behält die Struktur der Aufnahme, aber kaum ihre braunen Flecken, und bleibt so blaugrau wie im Zielbild.
            float rough=texture(layer_rough,uv).r;
            vec2 xy=texture(layer_normal,uv).rg;
            vec3 body=COLOR.rgb*mix(vec3(1.),grain,strength);
            if(paving_slab){
                float blend=smoothstep(-.54,.67,sin(place.x*1.14)+.82*cos(place.z*1.74));
                vec2 other=vec2(uv.y,-uv.x)*.71;
                body=mix(body,COLOR.rgb*clamp(texture(layer_colour,other).rgb/mean,vec3(.43),vec3(1.58)),blend*.71);
                rough=mix(rough,texture(layer_rough,other).r,blend*.71);
            }
            #ifdef STONE
            if(poultry){
                // Local metres keep the sheltered end and drip line under
                // the eave, even on a turned or relocated house.
                vec2 floor_pos=UV*2.3;
                float gutter=1.-smoothstep(.016,.16,abs(floor_pos.y+.641+.026*(xy.g-.5)));
                float trail=1.-smoothstep(.12,.49,abs(floor_pos.x+.13*sin(floor_pos.y*3.1)));
                float grit=texture(layer_relief,uv.yx*1.17+.24).r;
                float sheltered=1.-smoothstep(-.86,-.64,floor_pos.y);
                float compaction=trail*smoothstep(-.73,.14,floor_pos.y);
                float pool=clamp(.65-height+.21*(grit-.5)+.19*compaction+.31*gutter,0.,1.);
                float dew=film_water*smoothstep(.07,.38,pool)*(1.-sheltered);
                body*=.88+.23*grit+.18*shade-.17*dew;
                body=mix(body,vec3(.194,.153,.102)*grain,.29*compaction);
                body*=1.-.33*sheltered;
                wet=clamp(wet*(1.-.78*sheltered)+.39*dew,0.,1.);
                rough=mix(rough,.067,dew);
                xy=mix(xy,vec2(.5),dew*.74);
                film*=1.-sheltered;
            }
            if(paint_peels){
                float bare=smoothstep(.635,.798,.36*joint+.23*rough+.32*grain.g+.23*history.r+.23*footing);
                body=mix(body,vec3(.645,.558,.464)*grain,.75*bare);
                body*=.88+.12*smoothstep(.01,.53,height);
            }
            if(slate){
                // Moss persists in the actual slate relief. Offset the second
                // mineral sample in metres so the colonies span several courses.
                vec2 patch_uv=place.xz*.381+place.y*vec2(.09,.17)+.031*(xy-.5);
                float substrate=texture(layer_relief,patch_uv.yx).r;
                float speck=texture(layer_colour,patch_uv*4.3).g;
                float worn=.24*history.r+.12*climate.r+.096*climate.b;
                float split=.41*(1.-substrate)+.16*rough+.39*joint+.19*(1.-shade);
                float spores=texture(layer_relief,place.xz*1.1+patch_uv.yx*.37).r;
                float residue=.21*(sin(place.x*12.7+place.z*19.68)+sin(place.x*14.1-place.y*13.85))*.5;
                    float moss=smoothstep(.78,.95,split+worn+.35*(speck-.5)+.29*(spores-.5)+residue);  // ↳ Die Mooszone reicht etwas weiter als bisher, wie am Dach im Zielbild.
                    moss*=.61+.39*smoothstep(.3,.78,spores);
                // Moos wächst in Büscheln von wenigen Zentimetern statt als Fläche über ganze Platten.
                vec2 tuft_at=place.xz*13.+place.y*vec2(5.1,3.3);  // ↳ Zellen von knapp 8 cm auf Dach und Wand.
                vec2 tuft_cell=floor(tuft_at),tuft_mix=fract(tuft_at);  // ↳ Zelle und Lage darin.
                tuft_mix=tuft_mix*tuft_mix*(3.-2.*tuft_mix);  // ↳ Weicher Übergang zwischen den Zellecken.
                vec4 tuft_seed=fract(sin(dot(tuft_cell,vec2(127.1,311.7))+vec4(0.,127.1,311.7,438.8))*43758.55);  // ↳ Zufallswert je Zellecke, gleich für Nachbarzellen.
                float tuft=mix(mix(tuft_seed.x,tuft_seed.y,tuft_mix.x),mix(tuft_seed.z,tuft_seed.w,tuft_mix.x),tuft_mix.y);  // ↳ Wertrauschen zwischen 0 und 1.
                moss*=smoothstep(.3,.6,tuft);  // ↳ Etwa die Hälfte der Mooszone bleibt als Büschel stehen.
                // Gelbe Krustenflechten erscheinen nur noch als gesprenkelte Flecken. Die früheren Linien über ganze Platten entfallen.
                float lichen=smoothstep(.75,.854,.47*substrate+.23*grain.g+.47*spores)*smoothstep(.41,.66,speck);  // ↳ Flecken nach Untergrund, Sporen und Sprenkeln.
                body=mix(body,vec3(.82,.56,.18)*(.73+.52*speck),lichen*.55);  // ↳ Orangegelb wie die Gelbflechte im Zielbild statt Olivgelb.
                body=mix(body,vec3(.14,.18,.055)*(.54+1.06*grain.g),moss*.9);  // ↳ Dunkles Olivgrün, das in der Sonne nicht hellgrün leuchtet.
                // Laubflechten wie im Zielbild: Jede Raumzelle von 30 cm trägt höchstens eine Gruppe aus bis zu vier gelappten,
                // salbeigrünen Flecken, etwa drei von zehn Gruppen sind goldgelb. ArtChecks.SlateLichenChecks rechnet dieselbe Regel nach.
                vec3 colony_cell=floor(place/.3);  // ↳ Zelle in Weltmetern.
                vec3 colony_lot=fract(colony_cell*vec3(.1031,.1030,.0973));  // ↳ Erster Schritt der Zufallswerte je Zelle.
                colony_lot+=dot(colony_lot,colony_lot.yxz+33.33);  // ↳ Mischt die drei Achsen.
                colony_lot=fract((colony_lot.xxy+colony_lot.yxx)*colony_lot.zyx);  // ↳ Drei Zufallswerte zwischen 0 und 1.
                float reach=(.05+.06*colony_lot.y*colony_lot.y)*step(.3,colony_lot.z);  // ↳ 5 bis 11 cm Radius, drei von zehn Zellen bleiben frei.
                vec3 offset=place-(colony_cell+.25+.5*colony_lot)*.3;  // ↳ Abstand zur Mitte der Gruppe in der inneren Hälfte der Zelle.
                vec3 across=normalize((INV_VIEW_MATRIX*vec4(NORMAL,0.)).xyz);  // ↳ Flächennormale in Weltkoordinaten.
                vec3 level=cross(across,vec3(0.,1.,0.));  // ↳ Waagerechte Richtung in der Fläche.
                level=length(level)>.1?normalize(level):vec3(1.,0.,0.);  // ↳ Waagerechte Flächen nutzen die x-Achse.
                vec2 spot=vec2(dot(offset,level),dot(offset,cross(across,level)));  // ↳ Lage in der Fläche.
                float lift=dot(offset,across);  // ↳ Abstand der Fläche von der Mitte der Gruppe.
                float colony=0.;  // ↳ Deckung durch Laubflechten.
                if(reach>.001&&abs(lift)<reach){  // ↳ Nur Flächen, die die Kugel um die Mitte schneiden.
                    float scale=sqrt(1.-lift*lift/(reach*reach));  // ↳ Der Schnittkreis wird zum Rand der Kugel kleiner.
                    for(int k=0;k<4;k++){  // ↳ Ein mittlerer Fleck und drei Nachbarn.
                        float turn=6.2832*fract(colony_lot.x*(1.+1.618*float(k))+.37*float(k));  // ↳ Richtung des Nachbarflecks.
                        float lobe=reach*scale*(.35+.3*fract(colony_lot.y*7.13+.61*float(k)));  // ↳ Radius zwischen 35 und 65 Prozent der Gruppe.
                        vec2 gap=spot-(k==0?vec2(0.):reach*scale*.55*vec2(cos(turn),sin(turn)));  // ↳ Nachbarn liegen gut halb so weit außen.
                        float rim=lobe*(1.+.18*sin(9.*atan(gap.y,gap.x)+3.*turn)+.08*(speck-.5));  // ↳ Gelappter, leicht unruhiger Rand.
                        colony=max(colony,1.-smoothstep(rim-.004,rim+.002,length(gap)));  // ↳ Klare Kante wie bei Flechten.
                    }  // ↳ Ende der Flecken.
                }  // ↳ Ende der Gruppe.
                vec3 sage=mix(vec3(.46,.54,.42),vec3(.84,.60,.20),step(.7,colony_lot.x));  // ↳ Salbeigrün, drei von zehn Gruppen goldgelb.
                body=mix(body,sage*(.88+.24*speck),colony*.75);  // ↳ Die Platte schimmert leicht durch.
                wet=clamp(wet+.21*film_water*moss,0.,1.);
                // Local slope and splitting interrupt the low-angle wet reflection.
                vec3 facet=normalize(NORMAL+.3*(TANGENT*(xy.x-.5)+BINORMAL*(xy.y-.5)));
                vec3 mirror=mat3(INV_VIEW_MATRIX)*reflect(-VIEW,facet);
                float low=clamp(dot(mirror,bp_light.xyz),0.,1.);
                float shine=above*wet*bp_light.w*(1.-bp_weather.w)*(1.-moss)*(1.-film);
                vec3 sheen=vec3(1.,.809,.57)*(.43*pow(low,23.)+.55*pow(low,102.));
                sheen+=vec3(.091,.126,.159)*smoothstep(.08,.81,mirror.y);
                    sheen+=vec3(.654,.456,.172)*pow(low,7.)*smoothstep(.22,.74,grain.r);
                EMISSION=(OUTPUT_IS_SRGB?sheen:sheen*sheen)*shine;
                rough+=.17*moss+.11*lichen;
                // One slate samples a small part of the scan. Its seams must not
                // tint whole shingles, the laid courses already carry the joints.
                AO=mix(1.,shade,.4);
            }
            #endif
            #ifdef TIMBER
            // Sun-facing grain bleaches. Rain streaks darken the end grain and
            // damp boards just above the footings. Keep board UVs on rotation.
            if(joinery)xy=xy.yx;  // ↳ Führt die abgetasteten Porennormalen in den Tangentenraum des Bretts zurück.
            vec2 old_uv=UV*vec2(.83,1.22);  // ↳ Die Alterung folgt beim Umzug derselben Holzstelle.
            if(!joinery)old_uv+=fract(MODEL_MATRIX[3].xz*vec2(.277,.399));  // ↳ Bauholz behält seine ortsabhängige Patinavariante.
            float open_grain=clamp(.055+.145*above+.213*footing+.34*history.r+.117*history.g+.092*sin(place.x*.72+place.z*1.17),.03,.86);
            if(bp_detail>.5&&length(VERTEX)<43.){
                vec3 fib=texture(patina_colour,old_uv).rgb;
                vec3 ratio=clamp(fib/vec3(.375,.294,.223),vec3(.31),vec3(1.59));
                body*=mix(vec3(1.),ratio,open_grain*.83);
                body=mix(body,vec3(dot(body,vec3(.33,.51,.16)))*vec3(1.13,1.06,.96),open_grain*.41);
                rough=mix(rough,texture(patina_rough,old_uv).r,open_grain);
                xy=mix(xy,texture(patina_normal,old_uv).rg,open_grain);
                wet=clamp(wet+.39*footing*film_water*(1.-fib.g),0.,1.);
            }
            #endif
            // Pigment fades in direct light. At ground level deposits and
            // wear follow ground history even when an old house is moved.
            float sunward=clamp(dot(NORMAL,mat3(VIEW_MATRIX)*vec3(.39,.76,.42)),0.,1.);
            float bleaching=history.r*(.064+.211*sunward);
            vec3 pale=vec3(dot(body,vec3(.321,.559,.12)))*vec3(1.13,1.08,1.03);
            body=mix(body,pale,bleaching);
            float algae=footing*smoothstep(.175,.793,.35*history.r+history.b+.19*rough+.21*(1.-grain.g));
            body=mix(body,body*vec3(.53,.82,.39),algae);
            float rub=history.g*footing*smoothstep(.14,.92,grain.r);
            rough=clamp(rough+.087*history.r-.177*rub,.17,1.);
            body*=1.-.065*history.r+.14*rub;
            // Moisture gathers in open grain and in recessed stone joints.
            float soaked=outdoors*clamp(wet*(1.+absorption*(.84-grain.r)),0.,1.);
            body*=1.-.28*footing*clamp(grain.r,.4,1.)-soaked*(.114+.17*absorption);
            #ifdef STONE
            float seam=slate?.3:1.;
            body*=mix(1.-.34*seam,1.,shade)*mix(vec3(1.),vec3(.67,.78,.53),seam*joint*(.31+.36*history.r+.22*history.b));
            #endif
            body=mix(body,vec3(.705,.76,.809)*(.81+.19*grain.r),film*.86);
            ALBEDO=OUTPUT_IS_SRGB?body:pow(max(vec3(0.),body),vec3(2.2));
            ROUGHNESS=mix(.41+.55*rough-(.36-.18*absorption)*soaked,.87,film);
            NORMAL_MAP=vec3(xy,1.);
            NORMAL_MAP_DEPTH=relief*(1.-.28*wet);
            SPECULAR=.15+(.235-.12*absorption)*soaked;
            if(slate)ROUGHNESS=clamp(ROUGHNESS-.39*soaked*(1.-film),.19,.96);
        }
        """;  // ↳ Ergänzt das Feld CladdingCode

    // Transparent panes and backed windows have the same Fresnel response.
    // The reflected angle comes from the viewer. No copy of the framebuffer.
    const string WindowCode="""
        shader_type spatial;
        render_mode cull_disabled, diffuse_burley;
        global uniform vec4 bp_weather;
        global uniform vec4 bp_light;
        global uniform float bp_reflections;
        """+GardenReflection.Cast+"\n"+SurfaceHistory.Coat+"\n"+WorldView.Panorama+"""
        uniform float lamp = 0.;
        global uniform vec4 bp_wind;
        varying vec3 point;
        varying vec2 pane;
        void vertex(){
            history=finish_at(MODEL_MATRIX[3].xz);
            point=(MODEL_MATRIX*vec4(VERTEX,1.)).xyz;
            vec3 n=abs(NORMAL);
            // Across the bars and uphill, also when a pane faces diagonally into the garden.
            pane=vec2(n.x>.65?VERTEX.z:VERTEX.x,VERTEX.y/max(.31,length(n.xz)));
            pane+=fract(MODEL_MATRIX[3].xz*vec2(.739,.247)+NORMAL.xz*.38);
        }
        float grain(vec2 cell){
            vec3 u=fract(cell.xyx*vec3(.1325,.1273,.1668));
            u+=dot(u,u.yxz+17.127);
            return fract((u.x+u.z)*u.y);
        }
        void fragment(){
            if(!FRONT_FACING)NORMAL=-NORMAL;
            float falling=bp_weather.y;
            vec4 climate=climate_at(point.xz);
            float residue=retained_water(climate,bp_air.y);
            float drops=max(bp_air.x,.93*smoothstep(.34,.91,residue));
            float rain=max(falling,drops)*(1.-bp_air.z)*(1.-smoothstep(10.,31.,length(VERTEX)));
            vec2 curvature=UV*2.-1.;
            float slope=grain(floor(MODEL_MATRIX[3].xz));
            float sheet=grain(floor(pane*vec2(.96,.57)));
            vec2 bow=curvature*(.019+.023*slope)+vec2(.005,-.004)*(sheet-.5);
            NORMAL=normalize(NORMAL+TANGENT*bow.x+BINORMAL*bow.y);
            // Perlen, die auf dem Bildschirm kleiner als etwa anderthalb Bildpunkte wären, flimmern sonst als weißes Punkteraster
            // über dem ganzen Glasdach. Die Glasprobe in ArtChecks rechnet dieselbe Größe mit der echten Kamera nach.
            float blur=length(fwidth(pane*vec2(14.,10.)));  // ↳ Tropfenzellen je Bildpunkt, wächst mit Abstand, Schräglage und kleinerer Auflösung.
            float drop=0.;
            if(rain>.01){
                vec2 cell=pane*vec2(14.,10.);
                float id=grain(floor(cell));
                vec2 bead=fract(cell)-vec2(.23+.54*id,.56-.25*fract(id*7.));
                float h=dot(bead*vec2(.89,1.19),bead);
                float speck=(1.-smoothstep(.001,.007+.009*id,h))*step(.55,id)*(1.-smoothstep(.05,.15,blur));  // ↳ Knapp jede zweite Zelle trägt eine Perle, ab etwa fünf Bildpunkten Durchmesser ganz, unter anderthalb gar nicht mehr.
                // The smaller beads cling after a shower. Only flowing water leaves a track.
                vec2 lane=pane*vec2(6.7,1.41);
                float seed=grain(vec2(floor(lane.x),7.));
                float head=fract(lane.y+bp_wind.w*(.18+.41*seed)+seed*13.);
                float bend=fract(lane.x)-(.28+.39*seed)-.027*sin(lane.y*19.+seed*21.);
                float tail=(1.-smoothstep(.003,.031,abs(bend)))*smoothstep(.19,.22,head)
                           *(1.-smoothstep(.24,.89,head));
                vec2 front=vec2(bend,(head-.20)*3.1);
                float run=(1.-smoothstep(.0008,.009,dot(front,front))+.36*tail)*step(.39,seed)*falling;
                drop=min(1.,rain*speck+run);
                vec2 lens=(bead*speck*rain+front*run)*3.2;
                NORMAL=normalize(NORMAL+TANGENT*lens.x+BINORMAL*lens.y);
            }
            float f=pow(1.-clamp(dot(VIEW,NORMAL),0.,1.),4.);
            vec3 ray=normalize((INV_VIEW_MATRIX*vec4(reflect(-VIEW,NORMAL),0.)).xyz);
            float ripple=sin(dot(point,vec3(3.6,4.7,5.1)))*.01;
            float ridge=.065*sin(ray.x*5.+ray.z*3.)+.023*sin(ray.z*19.-ray.x*15.)+ripple;
            float treetop=.8*ridge+.041*sin(ray.x*34.+ray.z*38.+point.x*.05);
            float sky=smoothstep(ridge-.13,treetop+.14,ray.y);
            float tint=1.-smoothstep(-.21,.58,ray.y);
            vec3 glass=mix(vec3(.154,.268,.254),mix(vec3(.365,.616,.789),vec3(.689,.755,.761),tint),sky);
            glass=mix(glass,vec3(.587,.635,.674),bp_weather.w*.39);
            float solar=max(0.,dot(ray,bp_light.xyz));
            if(panoramas&&bp_reflections>.5&&ray.y>.01){
                vec3 real_sky=read_dome(ray,bp_light.xyz,bp_weather.w,0.);
                glass=mix(glass,real_sky,.91*smoothstep(.024,.23,ray.y)*bp_light.w);
            }
            vec3 gleam=vec3(1.,.836,.564)*(.41*pow(solar,89.)+.22*pow(solar,17.));
            glass+=gleam*bp_light.w*(1.-.87*bp_weather.w)*step(.5,bp_reflections);
            if(FRONT_FACING&&length(VERTEX)<36.)glass=garden_mirror(point,ray,glass);
            float reflectance=(.22+.64*f)*bp_light.w;
            float roof=abs(dot(NORMAL,VIEW_MATRIX[1].xyz));
            float fleeting=smoothstep(.39,.75,roof)*step(.5,bp_reflections)*bp_light.w;
            float glimmer=pow(max(0.,dot(ray,bp_light.xyz)),13.);
            float face_sun=max(0.,dot(NORMAL,mat3(VIEW_MATRIX)*bp_light.xyz));
            float sparkle=pow(max(0.,dot(ray,bp_light.xyz)),52.);
            float rim_light=1.-smoothstep(.002,.021,min(min(UV.x,1.-UV.x),min(UV.y,1.-UV.y)));
            reflectance*=bp_reflections>0.?1.:0.;
            float edge=1.-smoothstep(.22,.5,abs(UV.x-.5));
            float depth=1.-smoothstep(.01,.69,length((UV-.5)*vec2(.81,.95)));
            vec3 wall=mix(COLOR.rgb*.69,vec3(.201,.192,.156),depth*.73);
            vec3 lit=vec3(1.,.612,.269)*(.29+.58*depth+.13*edge)*lamp;
            // A shallow reveal projects the viewer into the recess behind
            // the pane. Side walls, a sill and pleated linen resolve at
            // different depths. The sun and the room lamp remain independent.
            #ifdef INTERIOR
            vec2 sight=vec2(dot(VIEW,TANGENT),dot(VIEW,BINORMAL))/max(.24,abs(dot(VIEW,NORMAL)));
            vec2 room=UV-sight*vec2(.24,.16);
            vec2 corner=min(room,1.-room);
            float inside=smoothstep(-.014,.042,min(corner.x,corner.y));
            vec3 casing=mix(vec3(.176,.144,.123),vec3(.318,.27,.198),step(room.y,.0));
            float seed=grain(floor(MODEL_MATRIX[3].xz));
            float line=1.-smoothstep(.018,.056,abs(room.y-.61));
            vec3 recess=mix(vec3(.187,.163,.132),vec3(.337,.264,.198),room.y*.67+.28*depth);
            recess*=1.-.41*line;
            wall=mix(casing,recess,inside);
            vec2 cloth=UV-sight*vec2(.066,.043);
            float part=abs(cloth.x-.5);
            float pleat=sin(94.*cloth.x+1.46*sin(cloth.y*3.1)+.26*seed);
            float hem=.051+.008*pleat;
            float curtain=smoothstep(.251,.28,part-.109*sin(cloth.y*3.03))*smoothstep(hem,hem+.018,cloth.y);
            vec3 linen=vec3(.559,.478,.362)*(.832+.168*pleat);
            wall=mix(wall,linen,curtain);
            lit*=mix(.67,1.,inside)*mix(1.,.51+.16*pleat,curtain);
            #endif
            // The damp edge of a cold pane clears towards the centre and in
            // direct sunlight. Rain on the exterior washes away superficial dust.
            vec2 border=min(UV,vec2(1.)-UV);
            float seal=1.-smoothstep(.0,.117,min(border.x,border.y));
            float cooling=max(bp_air.z,bp_air.x*(.53+.47*climate.r));
            float condensation=seal*clamp(cooling+residue*(1.-bp_light.w*.77)+.48*bp_weather.z,0.,1.);
            float marks=grain(floor(pane*73.));
            float stain=clamp(history.r*(.115+.28*seal)*marks+.081*history.g,0.,.39)*(1.-.76*falling);
            vec3 ink=mix(wall,glass,reflectance);
            #ifndef INTERIOR
            // The leaf canopy is seen through the sheet. Use reflection and dew
            // for the pane itself, independent of the interior light in a house.
            float streak=sin(pane.y*33.+sin(pane.x*58.))*.038;
            // Thin ripples in old rolled glass break the straight, uniformly
            // bright reflection into bands which move with the eye.
            float arch=sin(21.*pane.x+2.6*sin(pane.y*2.9)+point.z*2.1);
            float flash=smoothstep(.142,1.017,dot(ray,vec3(.16,.83,.47)));
            float facet=pow(clamp(.47+.25*arch+.28*sheet,0.,1.),5.);
            glass*=mix(vec3(.72,.79,.69),vec3(1.1),sky)*(.824+.31*sheet);  // ↳ Gespiegelter Himmel heller, aber ohne zusätzliches Blau, damit das Glas nicht bläulich milchig wirkt.
            // Cylinder-rolled sheets have a clear centre. The pinched
                    // perimeter catches the bright reflected sky at grazing angles.
                    float crown=1.-smoothstep(.03,.297,min(border.x,border.y));
                    float sheen=flash*(.11+.54*facet+.69*crown*crown)*fleeting;
                    float line=smoothstep(.68,.981,cos(47.*pane.x+.34*arch+.66*sheet));
                    float caulk=crown*line*residue;
            ink=mix(glass,vec3(.19,.328,.277),.11+streak);
            ink*=mix(.79,1.08,smoothstep(.07,.49,glass.g));
            lit=vec3(0.);
            #endif
            ink=mix(ink,vec3(.366,.299,.202),stain);
            ink=mix(ink,vec3(.66,.728,.712),.34*condensation);
            ALBEDO=OUTPUT_IS_SRGB?ink:pow(max(ink,vec3(.002)),vec3(2.2));
            float sunward=bp_light.w*(1.-.91*bp_weather.w)*step(.5,bp_reflections);
            vec3 radiance=glass*(.086+.26*drop+.24*reflectance)*bp_light.w+gleam*(.27+.92*drop)*sunward;
            #ifdef INTERIOR
            // A shaded pane still receives the diffuse courtyard light.
            float opening=smoothstep(.24,.83,bp_light.y);
            radiance+=(wall*(.139+.123*opening)+glass*(.15+.372*f)+.069*drop)*bp_light.w*(1.-.56*stain);
            #else
            vec3 caustic=vec3(1.,.855,.566)*sunward;
            radiance+=caustic*((.082+.22*residue)*glimmer+sparkle*.85+.2*drop+.24*rim_light);  // ↳ Perlen leuchten kaum noch von selbst, ihr Funkeln entsteht an der gekippten Normalen im Sonnenglanz.
            radiance+=glass*(fleeting*.167+sheen*.62);
            radiance+=caustic*residue*fleeting*(.35*facet+.25*drop+rim_light*.91+.51*caulk);  // ↳ Nasses Dach glänzt in Walzbändern und am Rand, die Perlen nur schwach.
            radiance+=caustic*fleeting*face_sun*residue*(.087+.54*rim_light+.27*drop);
            radiance+=caustic*.16*face_sun*smoothstep(.71,.96,marks)*residue;
            #endif
            EMISSION=lit+(OUTPUT_IS_SRGB?radiance:pow(max(radiance,vec3(0.)),vec3(2.2)));
            SPECULAR=.385;
            ROUGHNESS=.127+.072*drop+.24*condensation+.41*stain;
            // THROUGH
        }
        """;  // ↳ Ergänzt das Feld WindowCode

    const string MetalCode="""
        shader_type spatial;
        render_mode diffuse_burley, specular_schlick_ggx;
        global uniform vec4 bp_weather;
        global uniform vec4 bp_wind;
        uniform sampler2D oxide_colour : repeat_enable, filter_linear_mipmap;
        uniform sampler2D oxide_normal : repeat_enable, filter_linear_mipmap;
        uniform sampler2D oxide_rough : repeat_enable, filter_linear_mipmap;
        uniform sampler2D alloy_colour : repeat_enable, filter_linear_mipmap_anisotropic;
        uniform sampler2D alloy_normal : repeat_enable, filter_linear_mipmap_anisotropic;
        uniform sampler2D alloy_rough : repeat_enable, filter_linear_mipmap;
        """+SurfaceSet.Detail+"\n"+SurfaceHistory.Coat+"\n"+WeatherView.TradeRoof+"""
        varying vec3 surface_pos;
        void vertex(){
            history=finish_at(MODEL_MATRIX[3].xz);
            surface_pos=VERTEX;
        }
        void fragment(){
            vec3 up=VIEW_MATRIX[1].xyz;
            float top=clamp(dot(up,NORMAL),0.,1.);
            float near_view=1.-smoothstep(8.,39.,length(VERTEX));
            float zinc=1.-smoothstep(.043,.16,max(COLOR.r,COLOR.g)-min(COLOR.r,COLOR.b));
            vec2 sheet=vec2(dot(surface_pos,vec3(.774,.074,.633)),dot(surface_pos,vec3(.18,1.,-.21)));
            float bands=sin(dot(sheet,vec2(23.,5.8))+1.063*sin(sheet.y*13.));
            float flakes=sin(sheet.y*139.+bands*1.41)*sin(sheet.x*148.-bands);
            float scuffs=(.028*flakes+.014*sin(217.*sheet.x+bands))*near_view;
            float grime=1.-smoothstep(.01,.21,surface_pos.y+.016*bands);
            float outdoors=open_air((INV_VIEW_MATRIX*vec4(VERTEX,1.)).xyz);
            float rain=bp_weather.y;
            float trickle=sin(93.*sheet.x+1.23*sin(19.*surface_pos.y));
            float bead=smoothstep(.83,1.,trickle)*smoothstep(-.4,.51,sin(surface_pos.y*8.+bands+bp_wind.w*2.7));
            float film=retained_water(climate_at((INV_VIEW_MATRIX*vec4(VERTEX,1.)).xz),bp_air.y);
            float wet=outdoors*clamp(film*(.27+.73*top)+rain*(.23+bead*.51),0.,1.);
            float frost=outdoors*max(bp_weather.z,.54*bp_air.z)*smoothstep(.56,.94,top);
            vec3 base=COLOR.rgb*(.985+scuffs+.028*bands-.14*grime-.068*wet);
            float age=detail_weight(length(VERTEX));
            float exposure=clamp(.13+.32*history.r+.76*history.a+.16*history.b,0.,1.);
            float oxidation=0.;
            if(age>.001){
                vec2 patch=sheet*.68+fract(MODEL_MATRIX[3].xz*.746);
                vec3 fleck=texture(alloy_colour,patch).rgb;
                float variance=texture(alloy_rough,patch).r;
                float pitting=1.-smoothstep(.13,.25,fleck.g);
                oxidation=age*pitting*(1.-.86*zinc)*exposure*(.44+.36*grime+.2*variance);
                base*=1.+age*clamp((fleck.r-.24)*.76,-.145,.17);
                vec2 crust=patch*1.17;
                vec3 rust=texture(oxide_colour,crust).rgb;
                oxidation=max(oxidation,.51*age*exposure*smoothstep(.082,.27,rust.r-rust.g));
                base=mix(base,rust*vec3(.86,.61,.43),oxidation);
                scuffs+=.19*texture(oxide_rough,crust).r*oxidation;
                scuffs+=age*(.077+.098*history.g)*(variance-.59);
                NORMAL=surface_normal(VERTEX,NORMAL,patch,mix(texture(alloy_normal,patch).rg,texture(oxide_normal,crust).rg,oxidation)*2.-1.,age*.38);
            }
            base=mix(base,vec3(.695,.761,.819),.83*frost);
            ALBEDO=OUTPUT_IS_SRGB?base:pow(max(vec3(.001),base),vec3(2.2));
            float rolled=.438+scuffs*1.74+.031*bands+.041*grime;
            ROUGHNESS=mix(clamp(rolled-.073*zinc-.182*wet,.117,.59),.78,frost);
            METALLIC=(.23+.466*zinc)*(1.-frost)*(1.-oxidation);
            SPECULAR=.31+.12*wet;
            NORMAL=normalize(NORMAL+up*(scuffs*.51+rain*bead*.034));
        }
        """;  // ↳ Ergänzt das Feld MetalCode

    static Material Material(Coat type)  // ↳ Definiert Material mit Rückgabetyp Material
    {  // ↳ Beginn von Material
        if(materials.TryGetValue(type,out var saved))return saved;  // ↳ Liefert saved, falls materials.TryGetValue(type,out var saved…
        if(type==Coat.Terracotta)return materials[type]=Haven.Model(Haven.Prop.Pot).Parts.Single().Mesh.SurfaceGetMaterial(0);  // ↳ Liefert materials[type]=Haven.Model(Haven.Prop.Pot…, falls type==Coat.Terracotta
        if(coatings.TryGetValue(type,out var finish)){  // ↳ Führt den Zweig aus, wenn coatings.TryGetValue(type,out var finish…
            bool wood=type==Coat.Timber||type==Coat.Joinery;  // ↳ Initialisiert wood mit type==Coat.Timber||type==Coat.Joinery
            var shared=wood?(woodFinish??=new Shader{Code="#define TIMBER\n"+CladdingCode}):type is Coat.Flagstone or Coat.Brick or Coat.HallFloor or Coat.Slate or Coat.Siding or Coat.Run  // ↳ Initialisiert shared mit je nach wood entweder (woodFinish??=new… oder type is Coat…
                ?(paving??=new Shader{Code="#define STONE\n"+CladdingCode})  // ↳ Ergänzt den Wert für shared
                :(plaster??=new Shader{Code=CladdingCode});  // ↳ Ergänzt den Wert für shared
            var paint=new ShaderMaterial{Shader=shared,ResourceName=finish.Scan};  // ↳ Initialisiert paint mit ein neues Objekt vom Typ ShaderMaterial
            SurfaceHistory.Bind(paint);  // ↳ Ruft SurfaceHistory.Bind mit paint auf
            Haven.Bind(finish.Scan,paint,"layer");  // ↳ Ruft Haven.Bind auf
            paint.SetShaderParameter("poultry",type==Coat.Run);  // ↳ Ruft paint.SetShaderParameter auf
            if(wood)paint.SetShaderParameter("joinery",type==Coat.Joinery);  // ↳ Verbindet die Faserrichtung mit der gewählten Aufnahme für Möbel und Leisten.
            if(wood)Haven.Get("Holz","*","bewittert").Bind(paint,"patina");  // ↳ Ruft Bind auf, falls wood
            paint.SetShaderParameter("paving_slab",type is Coat.HallFloor or Coat.Asphalt);  // ↳ Ruft paint.SetShaderParameter auf
            paint.SetShaderParameter("paint_peels",type==Coat.Siding);  // ↳ Ruft paint.SetShaderParameter auf
            paint.SetShaderParameter("slate",type==Coat.Slate);  // ↳ Ruft paint.SetShaderParameter auf
            paint.SetShaderParameter("mean",finish.Mean);  // ↳ Ruft paint.SetShaderParameter auf
            paint.SetShaderParameter("strength",finish.Amount);  // ↳ Ruft paint.SetShaderParameter auf
            paint.SetShaderParameter("relief",finish.Strength);  // ↳ Ruft paint.SetShaderParameter auf
            paint.SetShaderParameter("absorption",type switch {  // ↳ Ruft paint.SetShaderParameter auf
                Coat.Run=>.42f,Coat.Timber=>.95f,Coat.Joinery=>.61f,Coat.Flagstone=>.27f,Coat.Tile=>.36f,_=>.7f });  // ↳ Für Coat.Run gilt .42f
            return materials[type]=paint;  // ↳ Liefert materials[type]=paint
        }  // ↳ Ende von Bedingung coatings.TryGetValue(type,out…
        if(type is Coat.Glass or Coat.Pane){  // ↳ Führt den Zweig aus, wenn type is Coat.Glass or Coat.Pane
            var shader=type==Coat.Pane?(glazing??=new Shader{Code="#define INTERIOR\n"+WindowCode}):  // ↳ Initialisiert shader mit je nach type==Coat.Pane entweder (glazing??=new… oder new Shader{Code…
                new Shader{Code=WindowCode.Replace("// THROUGH","ALPHA=clamp(.012+.35*f+.3*drop+.1*condensation+.14*stain+.05*seal+.102*rim_light+(.66*gleam.r+.035*sky)*bp_light.w*step(.5,bp_reflections)+fleeting*(.012+.28*glimmer+.029*sheet)+.18*sheen+.157*caulk,.034,.89);")};  // ↳ Klarglas wie im Zielbild: Grundtrübung, Perlen, Beschlag, Dichtrand, Dachschimmer und Walzglanz decken halb so stark, Sonnenglanz und streifender Blick bleiben.
            var pane=new ShaderMaterial{Shader=shader,ResourceName=type==Coat.Glass?"Klarglas":"Fenster"};  // ↳ Initialisiert pane mit ein neues Objekt vom Typ ShaderMaterial
            SurfaceHistory.Bind(pane);  // ↳ Ruft SurfaceHistory.Bind mit pane auf
            GardenReflection.Bind(pane);  // ↳ Ruft GardenReflection.Bind mit pane auf
            WorldView.MirrorSky(pane);  // ↳ Ruft WorldView.MirrorSky mit pane auf
            return materials[type]=pane;  // ↳ Liefert materials[type]=pane
        }  // ↳ Ende von Bedingung type is Coat.Glass or Coat.Pane
        if(type is Coat.Herb or Coat.Canvas){  // ↳ Führt den Zweig aus, wenn type is Coat.Herb or Coat.Canvas
            var sheet=new ShaderMaterial{Shader=new Shader{Code=type==Coat.Herb?BorderCode:WovenCode}};  // ↳ Initialisiert sheet mit ein neues Objekt vom Typ ShaderMaterial
            if(type==Coat.Herb){WindField.Bind(sheet);LeafPrint.Bind(sheet);}  // ↳ Führt den Zweig aus, wenn type==Coat.Herb
            else Haven.Get("Textil").Bind(sheet,"weave");  // ↳ Führt den Alternativzweig aus
            return materials[type]=sheet;  // ↳ Liefert materials[type]=sheet
        }  // ↳ Ende von Bedingung type is Coat.Herb or Coat.Canvas
        if(type==Coat.Stoneware)return materials[type]=new ShaderMaterial{  // ↳ Liefert materials[type]=new ShaderMaterial{…, falls type==Coat.Stoneware
            ResourceName="Glasierte Keramik",Shader=new Shader{Code="""
                shader_type spatial;
                global uniform vec4 bp_air;
                """+WeatherView.TradeRoof+"""
                varying float rings;
                void vertex(){ rings=sin(VERTEX.y*142.); }
                void fragment(){
                    float top=clamp(dot(NORMAL,VIEW_MATRIX[1].xyz),0.,1.);
                    float film=open_air((INV_VIEW_MATRIX*vec4(VERTEX,1.)).xyz)*bp_air.y*(.22+.78*top);
                    vec3 body=COLOR.rgb*(.972+.016*rings-.041*film);
                    ALBEDO=OUTPUT_IS_SRGB?body:pow(max(body,vec3(0.)),vec3(2.2));
                    SPECULAR=.34+.071*film;
                    ROUGHNESS=.32+.028*rings-.14*film;
                }
                """}};  // ↳ Ende von Anfangswerte
        if(type==Coat.Iron){  // ↳ Führt den Zweig aus, wenn type==Coat.Iron
            var metal=new ShaderMaterial{ResourceName="Beschläge und Zink",Shader=new Shader{Code=MetalCode}};  // ↳ Initialisiert metal mit ein neues Objekt vom Typ ShaderMaterial
            SurfaceHistory.Bind(metal);  // ↳ Ruft SurfaceHistory.Bind mit metal auf
            Haven.Get("Metall").Bind(metal,"alloy");  // ↳ Ruft Bind auf
            Haven.Get("Metall","*","bewittert").Bind(metal,"oxide");  // ↳ Ruft Bind auf
            return materials[type]=metal;  // ↳ Liefert materials[type]=metal
        }  // ↳ Ende von Bedingung type==Coat.Iron
        if(type is Coat.Furnish or Coat.Cushion or Coat.Lacquer or Coat.Hide or Coat.Chrome)return materials[type]=InteriorFinish(type);  // ↳ Möbel im Haus mit eigenem Material ohne Wetter
        if(type!=Coat.Linen)throw new InvalidOperationException("Material fehlt "+type);  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls type!=Coat.Linen
        var mat=new StandardMaterial3D{  // ↳ Initialisiert mat mit ein neues Objekt vom Typ StandardMaterial3D
            VertexColorUseAsAlbedo=true, VertexColorIsSrgb=true,  // ↳ Setzt VertexColorUseAsAlbedo auf true
            Roughness=.75f  // ↳ Setzt Roughness auf .75f
        };  // ↳ Ende von Anfangswerte
        if(type==Coat.Linen){  // ↳ Führt den Zweig aus, wenn type==Coat.Linen
            mat.EmissionEnabled=true;  // ↳ Setzt mat.EmissionEnabled auf true
            mat.Emission=new Color("f3bf85");  // ↳ Setzt mat.Emission auf ein neues Objekt vom Typ Color
            mat.EmissionEnergyMultiplier=0;  // ↳ Setzt mat.EmissionEnergyMultiplier auf 0
            mat.Roughness=.79f;  // ↳ Setzt mat.Roughness auf .79f
        }  // ↳ Ende von Bedingung type==Coat.Linen
        return materials[type]=mat;  // ↳ Liefert materials[type]=mat
    }  // ↳ Ende von Material

    static int lightStep=-1;  // ↳ Initialisiert lightStep mit -1
    public static void CottageDaylight(float daylight)  // ↳ Definiert die Aktion CottageDaylight
    {  // ↳ Beginn von CottageDaylight
        int step=Mathf.RoundToInt((1-Mathf.SmoothStep(.025f,.51f,daylight))*64);  // ↳ Initialisiert step mit Mathf.RoundToInt((1-Mathf.SmoothStep(.025f…
        if(lightStep==step)return;  // ↳ Beendet den Aufruf, falls lightStep==step
        lightStep=step;  // ↳ Setzt lightStep auf step
        if(materials.GetValueOrDefault(Coat.Pane) is ShaderMaterial glass)  // ↳ Ruft glass.SetShaderParameter auf, falls materials.GetValueOrDefault(Coat.Pane)…
            glass.SetShaderParameter("lamp",.94f*step/64);  // ↳ Ruft glass.SetShaderParameter auf
        if(materials.GetValueOrDefault(Coat.Linen) is StandardMaterial3D linen)  // ↳ Setzt linen.EmissionEnergyMultiplier auf .54f*step/64, falls materials.GetValueOrDefault(Coat.Linen)…
            linen.EmissionEnergyMultiplier=.54f*step/64;  // ↳ Setzt linen.EmissionEnergyMultiplier auf .54f*step/64
    }  // ↳ Ende von CottageDaylight
}  // ↳ Ende von Architecture
