using Godot;

namespace Tal;

public static partial class Architecture
{
    // Diffuse scans are normalised to their measured mean so that paint colours
    // survive the material change. Rain darkens unsealed surfaces preferentially.
    static readonly Dictionary<Coat,(string Scan,Vector3 Mean,float Amount,float Strength)> coatings=new(){
        [Coat.Lime]=("grey_plaster",new(.549f,.527f,.457f),.53f,.37f),
        [Coat.Mineral]=("grey_plaster",new(.549f,.527f,.457f),.97f,.96f),
        [Coat.Timber]=("rough_wood",new(.417f,.383f,.341f),.57f,.56f),
        [Coat.Joinery]=("fine_grained_wood",new(.258f,.189f,.129f),.61f,.4f),
        [Coat.Flagstone]=("mixed_stone_tiles",new(.53f,.46f,.363f),.92f,.81f),
        [Coat.Tile]=("clay_roof_tiles_02",new(.57f,.313f,.168f),.37f,.31f)
    };
    static readonly Dictionary<Coat,Material> materials=[];
    static Shader? plaster,glazing,paving;

    const string CladdingCode="""
        shader_type spatial;
        render_mode diffuse_burley;
        global uniform vec4 bp_weather;
        uniform sampler2D layer_colour : repeat_enable, filter_linear_mipmap_anisotropic;
        uniform sampler2D layer_normal : repeat_enable, filter_linear_mipmap_anisotropic;
        uniform sampler2D layer_rough : repeat_enable, filter_linear_mipmap;
        uniform vec3 mean;
        uniform float strength;
        uniform float absorption;
        #ifdef STONE
        uniform sampler2D layer_occlusion : repeat_enable, filter_linear_mipmap;
        uniform sampler2D layer_relief : repeat_enable, filter_linear_mipmap;
        #endif
        uniform float relief;
        varying float footing;
        void vertex(){
            footing=1.-smoothstep(.015,.46,VERTEX.y);
        }
        void fragment(){
            float above=max(0.,dot(NORMAL,VIEW_MATRIX[1].xyz));
            float wet=bp_weather.x*(.19+.81*above);
            float run=bp_weather.y*(1.-above)*.24;
            wet=clamp(wet+run,0.,1.);
            float film=bp_weather.z*smoothstep(.51,.85,above);
            vec2 uv=UV;
            #ifdef STONE
            // At grazing angles cap the displacement to a few millimetres.
            vec2 view_t=vec2(dot(VIEW,TANGENT),dot(VIEW,BINORMAL));
            float height=texture(layer_relief,uv).r;
            uv+=view_t*(height-.49)*.0065*(1.-smoothstep(6.,15.,length(VERTEX)));
            float joint=1.-smoothstep(.14,.49,height);
            float shade=texture(layer_occlusion,uv).r;
            wet=clamp(wet+bp_weather.x*joint*.4,0.,1.);
            AO=shade;
            #endif
            vec3 texel=texture(layer_colour,uv).rgb;
            vec3 grain=clamp(texel/mean,vec3(.33),vec3(1.68));
            float rough=texture(layer_rough,uv).r;
            vec2 xy=texture(layer_normal,uv).rg;
            vec3 body=COLOR.rgb*mix(vec3(1.),grain,strength);
            // Moisture gathers in open grain and in recessed stone joints.
            float soaked=clamp(wet*(1.+absorption*(.84-grain.r)),0.,1.);
            body*=1.-.28*footing*clamp(grain.r,.4,1.)-soaked*(.114+.17*absorption);
            #ifdef STONE
            body*=mix(.66,1.,shade)*mix(vec3(1.),vec3(.67,.78,.53),joint*.61);
            #endif
            body=mix(body,vec3(.705,.76,.809)*(.81+.19*grain.r),film*.86);
            ALBEDO=OUTPUT_IS_SRGB?body:pow(max(vec3(0.),body),vec3(2.2));
            ROUGHNESS=mix(.41+.55*rough-(.36-.18*absorption)*soaked,.87,film);
            NORMAL_MAP=vec3(xy,1.);
            NORMAL_MAP_DEPTH=relief*(1.-.28*wet);
            SPECULAR=.15+(.235-.12*absorption)*soaked;
        }
        """;

    // Transparent panes and backed windows have the same Fresnel response.
    // The reflected angle comes from the viewer. No copy of the framebuffer.
    const string WindowCode="""
        shader_type spatial;
        render_mode cull_disabled, diffuse_burley;
        global uniform vec4 bp_weather;
        global uniform vec4 bp_light;
        global uniform float bp_reflections;
        uniform float lamp = 0.;
        global uniform vec4 bp_wind;
        varying vec3 point;
        varying vec2 pane;
        void vertex(){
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
            float rain=max(falling,.47*smoothstep(.43,.92,bp_weather.x))*(1.-smoothstep(6.,25.,length(VERTEX)));
            float drop=0.;
            if(rain>.01){
                vec2 cell=pane*vec2(14.,10.);
                float id=grain(floor(cell));
                vec2 bead=fract(cell)-vec2(.23+.54*id,.56-.25*fract(id*7.));
                float h=dot(bead*vec2(.89,1.19),bead);
                float speck=(1.-smoothstep(.001,.007+.009*id,h))*step(.32,id);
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
                NORMAL=normalize(NORMAL+vec3((bead*speck*rain+front*run)*3.2,0.));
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
            float reflectance=(.22+.64*f)*bp_light.w;
            reflectance*=bp_reflections>0.?1.:0.;
            float edge=1.-smoothstep(.22,.5,abs(UV.x-.5));
            float depth=1.-smoothstep(.01,.69,length((UV-.5)*vec2(.81,.95)));
            vec3 wall=mix(COLOR.rgb*.69,vec3(.201,.192,.156),depth*.73);
            vec3 lit=vec3(1.,.612,.269)*(.29+.58*depth+.13*edge)*lamp;
            vec3 ink=mix(wall,glass,reflectance);
            ALBEDO=OUTPUT_IS_SRGB?ink:pow(ink,vec3(2.2));
            EMISSION=lit+glass*(.04+.09*drop)*bp_light.w;
            SPECULAR=.385;
            ROUGHNESS=.167+.057*drop;
            // THROUGH
        }
        """;

    static Material Material(Coat type)
    {
        if(materials.TryGetValue(type,out var saved))return saved;
        if(coatings.TryGetValue(type,out var finish)){
            var shared=type==Coat.Flagstone
                ?(paving??=new Shader{Code="#define STONE\n"+CladdingCode})
                :(plaster??=new Shader{Code=CladdingCode});
            var paint=new ShaderMaterial{Shader=shared,ResourceName=finish.Scan};
            SurfaceSet.Load(finish.Scan).Bind(paint,"layer");
            paint.SetShaderParameter("mean",finish.Mean);
            paint.SetShaderParameter("strength",finish.Amount);
            paint.SetShaderParameter("relief",finish.Strength);
            paint.SetShaderParameter("absorption",type switch {
                Coat.Timber=>.95f,Coat.Joinery=>.61f,Coat.Flagstone=>.27f,Coat.Tile=>.36f,_=>.7f });
            return materials[type]=paint;
        }
        if(type is Coat.Glass or Coat.Pane){
            var shader=type==Coat.Pane?(glazing??=new Shader{Code=WindowCode}):
                new Shader{Code=WindowCode.Replace("// THROUGH","ALPHA=.132+.28*f+.135*drop;")};
            return materials[type]=new ShaderMaterial{Shader=shader,ResourceName=type==Coat.Glass?"Klarglas":"Fenster"};
        }
        if(type is Coat.Herb or Coat.Canvas){
            var sheet=new ShaderMaterial{Shader=new Shader{Code=type==Coat.Herb?BorderCode:WovenCode}};
            if(type==Coat.Herb)WindField.Bind(sheet);
            return materials[type]=sheet;
        }
        if(type==Coat.Stoneware)return materials[type]=new ShaderMaterial{
            ResourceName="Glasierte Keramik",Shader=new Shader{Code="""
                shader_type spatial;
                global uniform vec4 bp_weather;
                varying float rings;
                void vertex(){ rings=sin(VERTEX.y*142.); }
                void fragment(){
                    float top=clamp(dot(NORMAL,VIEW_MATRIX[1].xyz),0.,1.);
                    float film=bp_weather.x*(.22+.78*top);
                    vec3 body=COLOR.rgb*(.972+.016*rings-.041*film);
                    ALBEDO=OUTPUT_IS_SRGB?body:pow(max(body,vec3(0.)),vec3(2.2));
                    SPECULAR=.34+.071*film;
                    ROUGHNESS=.32+.028*rings-.14*film;
                }
                """}};
        var mat=new StandardMaterial3D{
            VertexColorUseAsAlbedo=true, VertexColorIsSrgb=true,
            Roughness=type==Coat.Iron?.358f:.75f,
            Metallic=type==Coat.Iron?.62f:0
        };
        if(type==Coat.Brick){
            mat.AlbedoTexture=Brickwork();
            mat.TextureFilter=BaseMaterial3D.TextureFilterEnum.LinearWithMipmapsAnisotropic;
            mat.Roughness=.91f;
        }
        if(type==Coat.Linen){
            mat.EmissionEnabled=true;
            mat.Emission=new Color("f3bf85");
            mat.EmissionEnergyMultiplier=0;
            mat.Roughness=.79f;
        }
        return materials[type]=mat;
    }

    static int lightStep=-1;
    public static void CottageDaylight(float daylight)
    {
        int step=Mathf.RoundToInt((1-Mathf.SmoothStep(.025f,.51f,daylight))*64);
        if(lightStep==step)return;
        lightStep=step;
        if(materials.GetValueOrDefault(Coat.Pane) is ShaderMaterial glass)
            glass.SetShaderParameter("lamp",.94f*step/64);
        if(materials.GetValueOrDefault(Coat.Linen) is StandardMaterial3D linen)
            linen.EmissionEnergyMultiplier=.54f*step/64;
    }
}
