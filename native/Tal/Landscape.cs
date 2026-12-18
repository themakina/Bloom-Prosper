using Godot;
using System;
using System.Collections.Generic;
using static System.MathF;

namespace Tal;

// The parcel simulation owns the editable central floodplain. Everything outside
// its bounds is non-interactive landscape, regenerated from the world seed.
public partial class Landscape : Node3D
{
    const float WaterLevel = -.48f;
    static readonly Vector3 Up = Vector3.Up;

    static float Hash(int x, int z, uint seed)
    {
        unchecked {
            uint n = (uint)x*0x91548839u ^ (uint)z*0xc683e11du ^ seed;
            n ^= n >> 16;
            n *= 0x7feb352du;
            n ^= n >> 15;
            n *= 0x846ca68bu;
            n ^= n >> 16;
            return (n >> 8) * (1f / 16777216);
        }
    }

    static float Ramp(float a, float b, float value)
    {
        float t = Math.Clamp((value-a)/(b-a), 0, 1);
        return t*t*(3-2*t);
    }

    static float Noise(float x, float z, uint seed)
    {
        int i = (int)Floor(x), j = (int)Floor(z);
        float u = Ramp(0,1,x-i), v = Ramp(0,1,z-j);
        return (Hash(i,j,seed)*(1-u) + Hash(i+1,j,seed)*u)*(1-v)
             + (Hash(i,j+1,seed)*(1-u) + Hash(i+1,j+1,seed)*u)*v;
    }

    // The approach is level. Ease the generated hills back in outside the public parcel.
    static float LotMargin(float x,float z,uint seed){
        (float u,float v)=Valley.VillageTurn(seed) switch{1=>(z,-x),2=>(-x,-z),3=>(-z,x),_=>(x,z)};
        return Min(Max(Abs(u-50)-14,Abs(v)-14),Max(Abs(u-52.5f)-9.5f,Max(MarketHall.DistrictLimit-v,v+12)));
    }
    public static float Height(float x, float z, uint seed)
    {
        float edge = Max(Abs(x),Abs(z)) - 36;
        if (edge <= 0) return 0;
        float relief = Noise(x*.034f,z*.034f,seed);
        float ridge = Noise(x*.0109f,z*.0109f,seed+7);
        float roughness = Noise(x*.138f,z*.138f,seed+2);
        float h = Ramp(0,21,edge)*(.3f + 3.8f*relief + .35f*roughness)
                + Ramp(10,96,edge)*(3 + 25*ridge + 4*relief)
                + Ramp(58,212,edge)*(9+42*ridge + 8*relief);
        if (z < -36 && z > -80 && x > -29 && x < 63) {
            float vignette = Ramp(41,32,Abs(x-17))*Ramp(20,15,Abs(z+55));
            float u=(x-17)/34f, v=(z+55)/13.6f;
            v += vignette*(.185f*Sin(u*7)+.09f*Cos(u*12)-.065f*Sin(v*6));
            float radius = Sqrt(u*u + v*v) + vignette*((relief-.5f)*.63f + (roughness-.5f)*.28f);
            h *= 1-vignette*(1-Ramp(.9f,1.52f,radius));
            h -= 2.45f * vignette * Ramp(1.15f,.46f,radius) * Ramp(0,5,edge);
        }
        return h*Ramp(0,8,LotMargin(x,z,seed));
    }

    // One smooth, indexed patch at each resolution. No per-blade or per-tree nodes.
    sealed partial class Geometry
    {
        public readonly List<Vector3> Vertices = [], Normals = [];
        public readonly List<Color> Colors = [];
        public readonly List<int> Triangles = [];
        readonly List<int> distant=[],skyline=[];
        List<Vector2>? meadowUV;
        public void GrassUV(Vector2 coord){
            meadowUV??=[];
            while(meadowUV.Count<Vertices.Count-1)meadowUV.Add(Vector2.Zero);
            meadowUV.Add(coord);
        }
        public void Horizon(int a,int b,int c){skyline.Add(a);skyline.Add(b);skyline.Add(c);}
        public void Far(int a,int b,int c){distant.Add(a);distant.Add(b);distant.Add(c);}
        public int Add(Vector3 position, Vector3 normal, Color color)
        {
            Vertices.Add(position); Normals.Add(normal); Colors.Add(color);
            return Vertices.Count-1;
        }
        public void Face(int a,int b,int c)
        {
            Triangles.Add(a); Triangles.Add(b); Triangles.Add(c);
        }
        public void Quad(int a,int b,int c,int d){Face(a,b,c);Face(a,c,d);}
        public void Leaf(Vector3 a,Vector3 b,Vector3 c,Vector3 normal,Color baseColor,Color tip)
        {
            int i=Add(a,normal,baseColor);
            Add(b,normal,baseColor); Add(c,normal,tip); Face(i,i+1,i+2);
        }
        public ArrayMesh Bake(Material? material=null,bool sward=false)
        {
            using var arrays = new Godot.Collections.Array();
            arrays.Resize((int)Mesh.ArrayType.Max);
            arrays[(int)Mesh.ArrayType.Vertex] = Vertices.ToArray();
            arrays[(int)Mesh.ArrayType.Normal] = Normals.ToArray();
            arrays[(int)Mesh.ArrayType.Color] = Colors.ToArray();
            arrays[(int)Mesh.ArrayType.Index] = Triangles.ToArray();
            if(meadowUV!=null){
                while(meadowUV.Count<Vertices.Count)meadowUV.Add(Vector2.Zero);
                arrays[(int)Mesh.ArrayType.TexUV]=meadowUV.ToArray();
            }
            var mesh = new ArrayMesh();
            using var lods=new Godot.Collections.Dictionary();
            if(distant.Count>0)lods[sward?.023f:.012f]=distant.ToArray();
            if(skyline.Count>0)lods[sward?.052f:.031f]=skyline.ToArray();
            mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles,arrays,null,lods);
            if(material!=null)mesh.SurfaceSetMaterial(0,material);
            return mesh;
        }
    }

    // R holds coarse grass variation, G and B store independently oriented
    // short strokes. Seamless integer wrapping keeps the fields continuous.
    static Texture2D Turf(uint seed)
    {
        const int size=512;
        var pixels = new byte[size*size*4];
        int At(int x,int y) => ((x&(size-1)) + (y&(size-1))*size)*4;
        for(int y=0;y<size;y++) for(int x=0;x<size;x++) {
            int i=At(x,y);
            pixels[i] = (byte)(Hash(x,y,seed)*255);
            pixels[i+1] = (byte)(Hash(x,y,seed+6)*135);
            pixels[i+2] = (byte)(Hash(x,y,seed+21)*135);
            // Smooth, seamless variation in the water film between tufts.
            float a=Tau*x/size,b=Tau*y/size;
            pixels[i+3]=(byte)(126+43*Sin(7*a+4*b)+35*Cos(13*b-6*a)+31*Sin(17*a+11*b));
        }
        var rng = new Random(unchecked((int)seed));
        for(int k=0;k<71000;k++) {
            int x=rng.Next(size),y=rng.Next(size), channel=k%2+1;
            float a=rng.NextSingle()*Tau;
            int length=rng.Next(2,7);
            int shade=rng.Next(20,178);
            for (int j=0;j<length;j++)
                pixels[At(x+(int)(j*Cos(a)), y+(int)(j*Sin(a)))+channel] = (byte)(shade+11*j);
        }
        using var img = Image.CreateFromData(size,size,false,Image.Format.Rgba8,pixels);
        img.GenerateMipmaps();
        return ImageTexture.CreateFromImage(img);
    }

    // No blending or per-pixel noise on these thin foreground surfaces.
    // Roots stay anchored, tips follow a moving gust. Shrink to ground level
    // before each clump leaves the visibility range of its parent sector.
    const string Meadow = """
        shader_type spatial;
        render_mode cull_disabled;
        uniform vec4 climate;
        """+WindField.Code+"\n"+SurfaceSet.Detail+"""
        global uniform vec4 bp_air;
        uniform sampler2D sward_colour : filter_linear_mipmap_anisotropic, repeat_disable;
        uniform sampler2D sward_normal : filter_linear_mipmap_anisotropic, repeat_disable;
        uniform sampler2D sward_rough : filter_linear_mipmap, repeat_disable;
        uniform sampler2D sward_mask : filter_linear_mipmap_anisotropic, repeat_disable;
        uniform sampler2D cover : repeat_disable,filter_linear;
        uniform sampler2D ground_water : filter_linear,repeat_disable;
        """+Drainage+"""
        uniform bool petals;
        uniform bool understorey=false;
        uniform float reach = 48.;
        varying float dewdrop;
        varying vec3 shade;
        void vertex() {
            dewdrop=0.;
            vec3 anchor=MODEL_MATRIX[3].xyz;
            vec3 p=(MODEL_MATRIX*vec4(VERTEX,1.)).xyz;
            float d=distance(anchor,MAIN_CAM_INV_VIEW_MATRIX[3].xyz);
            float toss=fract(dot(anchor.xz,vec2(51.629,23.147)));
            float bloom=petals?1.-smoothstep(.05,.62,climate.y+climate.z+toss*.17):1.;
            float limit=understorey?min(42.,reach*.82)*(.89+.11*toss):reach*(.74+.26*toss);
            float fade=(1.-smoothstep(limit*.66,limit,d))*bloom;
            if(fade<.0001){
                VERTEX=vec3(0.);
                shade=vec3(0.);
            }else{
                vec4 zone=surroundings(p.xz);
                // Shared root phase bends a stem together with its attached
                // seeds. Vary neighbouring blades even on repeated meshes.
                float growth=fract(5.173*COLOR.a+2.331*toss);
                if(!petals){
                    VERTEX.y*=.67+.61*growth;
                    // Independent, coherent lean per root. Colour.a encodes
                    // the tuft, including the stalk supporting its seed.
                    vec2 lean=vec2(sin(29.3*growth),cos(31.7*growth));
                    VERTEX.xz+=lean*(.147*max(VERTEX.y,0.));
                }
                float height=max(0.,VERTEX.y);
                vec2 flow=breeze(p,petals?.085:.015,zone.r);
                float gust=length(flow);
                // Wet blades lean together, with rooted bases and slower tips.
                float rain_load=climate.w*height*(.73+.27*toss);
                if(petals&&max(abs(anchor.x),abs(anchor.z))<35.99){
                    vec4 root=texelFetch(habitat,ivec2(floor(anchor.xz+36.)),0);
                    zone.ba=root.ba*1.4285714;
                }
                fade*=petals?smoothstep(.087,.84,zone.a):1.;
                vec2 displacement=height*(flow*(.245+height*.29)+zone.g*vec2(.71,.37));
                if(!petals&&max(abs(anchor.x),abs(anchor.z))<35.99){
                    // The cut line belongs to the root, not to a leaning tip.
                    float base_height=texelFetch(habitat,ivec2(floor(anchor.xz+36.)),0).b*1.4285714;
                    zone.b=mix(zone.b,base_height,1.-smoothstep(.25,.68,min(base_height,zone.b)));
                }
                VERTEX.y*=zone.b*(1.-.88*zone.g)*(1.-.36*rain_load);
                if(!petals&&d<34.&&climate.w>.42){
                    float flow=gutter_flow(understorey?p.xz:anchor.xz,climate.w,d).y;
                    float pressed=smoothstep(.19,.664,flow);
                    VERTEX.y*=1.-.991*pressed;
                    displacement*=1.-.823*pressed;
                }
                displacement+=rain_load*vec2(.073,.032);
                VERTEX.xz+=vec2(dot(MODEL_MATRIX[0].xz,displacement),dot(MODEL_MATRIX[2].xz,displacement));
                if(understorey)VERTEX.y*=fade;else VERTEX*=fade;
                VERTEX.y*=1.-.72*max(climate.z,bp_weather.z);
                vec2 soil=understorey?p.xz:anchor.xz;
                float hue=sin(soil.x*.43+soil.y*.91+sin(soil.x*.97));
                vec3 c=COLOR.rgb;
                if(!petals || COLOR.a<.5){
                    c*=vec3(1.+hue*.12+.21*climate.x,1.+hue*.066,1.-hue*.045);
                    c=mix(c,c*vec3(1.38,.83,.62),climate.y);
                    c=mix(c,vec3(.498,.476,.384),climate.z*.8);
            c=mix(c,vec3(.78,.804,.84),bp_weather.z*smoothstep(.22,.88,toss+height));
                }else if(COLOR.g>.53 && COLOR.b>.57){
                    c*=mix(vec3(1.,.96,.84),vec3(1.,.74,.22),smoothstep(.05,.4,hue));
                    c=mix(c,vec3(.61,.55,1.),smoothstep(.58,.93,-hue));
                }
                // Damp ground darkens the turf by the moisture of its own
                // field, beyond the valley grid by the valley value.
                float field_water=textureLod(ground_water,soil/72.+.5,0.).r;
                float ground=mix(field_water,climate.w,smoothstep(34.,36.,max(abs(soil.x),abs(soil.y))));
                shade=c*(.845+.046*gust+.084*toss)*(1.-.208*ground);
                if(petals&&COLOR.a>.5)shade*=1.18;
                if(!petals){
                    // Slow colour fields bind young and old shoots into swathes.
                    float stand=sin(soil.x*.78+sin(soil.y*.59))+sin(soil.y*1.34+.31*soil.x);
                    float moss=sin(soil.x*3.1+sin(soil.y*4.73))+.62*cos(soil.y*2.15+.81*soil.x);
            stand+=moss*.62;
            shade*=mix(vec3(.562,.672,.787),vec3(1.112,1.041,.891),smoothstep(-1.4,1.72,stand));
                }
                shade*=mix(.574,1.138,smoothstep(.0,understorey?.112:.159,height));
                if(!petals)shade*=mix(vec3(.82,.92,.78),vec3(1.09,1.07,.91),growth);
                dewdrop=smoothstep(.06,.206,height)*smoothstep(.51,.96,growth);
                if(understorey)shade*=vec3(.817,.879,.924);
            }
        }
        void fragment() {
            vec3 up=VIEW_MATRIX[1].xyz;
            vec3 face=dot(NORMAL,up)<0.?-NORMAL:NORMAL;
            NORMAL=normalize(face+up*.48);
            vec3 fibre=shade;
            float wax=0.;
            if(UV.x>.001){
                // Alpha holds the blade mask with coverage kept at .44 per mip level.
                float alpha=texture(sward_mask,UV).a;
                if(alpha<.44)discard;
                float near_view=detail_weight(length(VERTEX));
                vec3 stalk=texture(sward_colour,UV).rgb;
                float light=dot(stalk,vec3(.21,.7,.09));
                vec3 ink=clamp(stalk/vec3(.333,.402,.163),vec3(.39),vec3(1.63));
                fibre*=mix(vec3(1.),mix(ink,vec3(.45+light*1.72),.4),.84);
                vec2 patch_normal=texture(sward_normal,UV).rg*2.-1.;
                NORMAL=surface_normal(VERTEX,NORMAL,UV,patch_normal,near_view*.88);
                wax=near_view*(texture(sward_rough,UV).r-.8);
            }
            BACKLIGHT=fibre*vec3(1.,.992,.71)*(.25+.277*dewdrop);
            float dew=.72*dewdrop*max(bp_air.x,climate.w*.69)*bp_light.w*(1.-bp_weather.w);
            vec3 ray=mat3(INV_VIEW_MATRIX)*reflect(-VIEW,NORMAL);
            vec3 sparkle=vec3(1.,.89,.62)*dew*pow(max(0.,dot(ray,bp_light.xyz)),38.);
        float sparkle_tip=pow(clamp(dot(ray,bp_light.xyz),0.,1.),102.);
        sparkle+=vec3(1.,.873,.527)*sparkle_tip*min(1.,dewdrop*1.35)*dew*2.1;
            EMISSION=OUTPUT_IS_SRGB?shade*.064+sparkle:shade*shade*.022+sparkle*sparkle;
            ALBEDO=OUTPUT_IS_SRGB?fibre:pow(max(fibre,vec3(0.)),vec3(2.2));
            float film=max(bp_air.x,bp_air.y)*(1.-climate.z)*(1.-bp_air.z);
            float rim=1.-abs(dot(NORMAL,VIEW));
            ALBEDO+=vec3(.025,.037,.036)*rim*rim*film*bp_light.w;
            float glint=film*dewdrop;
            ROUGHNESS=clamp(.84+.44*wax-.29*film-.32*glint,.17,.97);
            SPECULAR=.066+.121*film+.196*glint;
        }
        """;

    const string Ripple = """
        shader_type spatial;
        render_mode cull_disabled;
        uniform sampler2D fibres : repeat_enable,filter_linear_mipmap;
        """+WaterLight.Code+"""
        uniform sampler2D riverbank : repeat_disable,filter_linear;
        varying vec2 pos;
        float horizon(vec3 ray, float distance_m){
            vec2 uv=(pos+vec2(55.,91.)+ray.xz*distance_m)/vec2(144.,72.);
            float h=texture(riverbank,uv).r*38.;
            return smoothstep(-1.3,1.3,h-ray.y*distance_m);
        }
        void vertex() {
            pos = VERTEX.xz;
            VERTEX.y += .017 * sin(pos.x*1.07 + pos.y*.85 + bp_wind.w*1.54)
                      + .013 * cos(pos.x*.86 - pos.y*1.33 - bp_wind.w*1.20);
        }
        void fragment() {
            float t=bp_wind.w;
            float a=texture(fibres, pos*vec2(.0018,.009)+vec2(.0007,.0010)*t).r-.5;
            float b=texture(fibres, pos*vec2(.0021,-.0052)+vec2(.0003,.0009)*t).r-.5;
            vec3 n=normalize(vec3(.057*cos(pos.x*1.07+pos.y*.85+t*1.54)+a*.13,1.,b*.21+a*.09));
            n.xz+=capillary(pos)*.61;
            if(bp_weather.y>.03)n.z+=.064*bp_weather.y*rings(pos*1.7,.34);
            n=normalize(n);
            NORMAL = normalize((VIEW_MATRIX * vec4(n,0.)).xyz);
            float sky = pow(1.-clamp(dot(NORMAL,VIEW),0.,1.),2.);
            float sparkle=smoothstep(.35,.76,a+b)*smoothstep(.2,.8,COLOR.r);
            vec3 c=mix(vec3(.251,.328,.271),vec3(.064,.189,.224),COLOR.r);

            vec3 ray=reflect(-(INV_VIEW_MATRIX * vec4(VIEW,0.)).xyz,n);
            ray.y=max(.023,ray.y);
            float screen_tree=0.;
            if(bp_reflections>.5)c=mix(c,atmosphere(ray),.094+sky*.68);
            if(bp_reflections>1.5)screen_tree=max(horizon(ray,8.),horizon(ray,19.));
            if(bp_reflections>2.5)screen_tree=max(screen_tree,max(horizon(ray,4.),horizon(ray,29.)));
            if(bp_reflections<.5)sparkle=0.;
            c=mix(c,vec3(.118,.203,.145),screen_tree*.78);
            c+=vec3(.042,.069,.069)*(a+b) + .196*sparkle;
            c*=.83+.18*texture(fibres,pos*.00022).r;
            ALBEDO = OUTPUT_IS_SRGB ? c : pow(max(c,vec3(0.)),vec3(2.2));
            ROUGHNESS=.34;
            SPECULAR=.16;
        }
        """;

    const string Rock = """
        shader_type spatial;
        render_mode cull_disabled;
        uniform sampler2D fibres: repeat_enable,filter_linear_mipmap;
        uniform sampler2D rock_colour : repeat_enable,filter_linear_mipmap_anisotropic;
        uniform sampler2D rock_normal : repeat_enable,filter_linear_mipmap_anisotropic;
        uniform sampler2D rock_rough : repeat_enable,filter_linear_mipmap;
        global uniform vec4 bp_weather;
        global uniform vec4 bp_air;
        """+SurfaceSet.Detail+"""
        varying vec3 pos;
        void vertex(){
            pos=(MODEL_MATRIX*vec4(VERTEX,1.)).xyz;
        }
        void fragment(){
            if(!FRONT_FACING) NORMAL=-NORMAL;
            vec3 grain=texture(fibres,(pos.xz+pos.y*vec2(.73,.83))*.044).rgb;
            float layer = sin((pos.y+.23*pos.x+.17*pos.z)*24.+grain.r*5.);
            vec3 c=COLOR.rgb*(.51+.27*grain.g+.026*layer+.108*(grain.r-grain.b));
            float dry=smoothstep(-.48,-.17,pos.y+.046*grain.g);
            float upward=max(0.,dot(NORMAL,VIEW_MATRIX[1].xyz));
            float rain=bp_air.y*(.46+.54*upward);
            float moss=clamp(.19+.57*(1.-dry)+.36*upward+.24*rain,0.,1.);
            vec3 n=abs((INV_VIEW_MATRIX*vec4(NORMAL,0.)).xyz);
            vec2 uv=pos.xz*.78+pos.y*vec2(.19,.42);
            if(n.y<max(n.x,n.z))uv=(n.x>n.z?pos.zy:pos.xy)*.78;
            vec3 rough_rock=texture(rock_colour,uv).rgb;
            c=mix(c,rough_rock*(.65+.24*grain.g),.33+.46*moss);
            c*=(.64+.36*dry)*(1.-.19*rain);
            c=mix(c,vec3(.81,.85,.89),bp_weather.z*smoothstep(.35,.91,upward));
            ALBEDO=OUTPUT_IS_SRGB?c:pow(c,vec3(2.2));
            ROUGHNESS=.38+.21*dry+.34*texture(rock_rough,uv).r-.23*rain;
            SPECULAR=.28-.12*dry+.09*rain;
            NORMAL=surface_normal(VERTEX,NORMAL,uv,texture(rock_normal,uv).rg*2.-1.,detail_weight(length(VERTEX))*.88);
        }
        """;

    const string Wind = """
        shader_type spatial;
        render_mode cull_disabled;
        uniform sampler2D fibres: repeat_enable,filter_linear_mipmap;
        """+WindField.Code+"\n"+TreeFinish.Code+"""
        uniform bool foliage;
        uniform bool evergreen;
        uniform sampler2D twigs : repeat_enable,filter_linear_mipmap;
        uniform vec4 climate;
        varying vec3 local;
        varying vec3 pigment;
        varying float coverage;
        varying vec3 local_axis;
        varying float foliage_density;
        void vertex(){
            local = VERTEX;
            local_axis=NORMAL;
            vec3 tree = MODEL_MATRIX[3].xyz;
            float hue = sin(tree.x*5.31+tree.z*7.7);
            pigment=vec3(1.+hue*.14,1.+hue*.083,1.-hue*.115);
            foliage_density=1.;
            if(foliage && !evergreen){
                vec3 phase=phenology(tree.xz);
                foliage_density=phase.x;
                vec3 copper=mix(vec3(1.75,.59,.56),vec3(1.54,.99,.51),.5+.5*hue);
                pigment*=mix(vec3(1.),copper,phase.y);
            }
            vec3 p=(MODEL_MATRIX*vec4(VERTEX,1.)).xyz;
            vec4 zone=surroundings(p.xz);
            vec2 flow=breeze(p,.42-.35*COLOR.a,zone.r);
            vec2 offset_world=flow*(.118*COLOR.a+.0027*max(p.y,0.));
            VERTEX.xz+=vec2(dot(MODEL_MATRIX[0].xz,offset_world),dot(MODEL_MATRIX[2].xz,offset_world));
            VERTEX.y-=COLOR.a*bp_season.z*(evergreen?.121:.063);
            coverage=1.;
            if(foliage){
                // If the eye is in the windbreak, open just the sight line to the
                // selected ground position. Use the same eye in shadow passes.
                vec3 eye=MAIN_CAM_INV_VIEW_MATRIX[3].xyz;
                vec3 forward=-MAIN_CAM_INV_VIEW_MATRIX[2].xyz;
                vec3 offset=p-eye;
                float depth=max(dot(forward,offset),0.);
                float target=bp_focus.w;
                float lateral=length(offset-depth*forward);
                float along=1.-smoothstep(target-3.,target,depth);
                float centre=1.-smoothstep(1.85+.071*depth,2.52+.103*depth,lateral);
                vec3 trunk=tree-eye;
                trunk.y=max(abs(trunk.y+5.)-5.,0.);
                coverage=min(smoothstep(6.,6.45,length(trunk)),1.-along*centre);
            }
        }
        void fragment(){
            vec3 c=COLOR.rgb;
            float rough=.87;
            if(coverage<.999 && coverage<=fract(52.982*fract(dot(floor(FRAGCOORD.xy),vec2(.06711,.00584))))) discard;
            if(!FRONT_FACING) NORMAL=-NORMAL;
            if(foliage && COLOR.a>.01){
                vec3 axis=abs(cross(dFdx(local),dFdy(local)));
                vec2 uv=axis.z>max(axis.x,axis.y)?local.xy:(axis.y>axis.x?local.xz:local.yz);
                vec3 n=texture(fibres,uv*.022,-.65).rgb;
                vec3 coarse=texture(fibres,uv*.0077).rgb;
                float field=.43*n.r+.37*coarse.r+.20*n.g;
                float bare=(1.-foliage_density)*.71;
                float silhouette=field;
                if(!evergreen){
                    vec3 spray=texture(twigs,uv*.482+coarse.rg*.016,-.28).rgb;
                    float canopy_lod=1.-smoothstep(29.,95.,length(VERTEX));
                    silhouette=mix(field,.43*field+.57*spray.r,canopy_lod);
                    c*=1.+canopy_lod*(.48*(spray.g-.48)+.24*(spray.b-.42));
                }
                if(silhouette<.397+bare) discard;
                c*=vec3(.751,.89,.82)*pigment*(.39+.81*field+.343*(n.b-coarse.g));
                c=mix(c,vec3(.615,.635,.643),climate.z*smoothstep(.45,.87,field)*.82);
                NORMAL=normalize(NORMAL + (VIEW_MATRIX*vec4(n.r-.5,n.g-.4,n.b-.4,0.)).xyz*1.18);
            } else if(foliage){
                c*=bark(local,normalize(local_axis),VERTEX,NORMAL,rough);
            } else {
                c=mix(c,c*vec3(1.26,.86,.72),climate.y);
                c=mix(c,vec3(.557,.496,.377),climate.z*.72);
            }
            c*=.761*(1.-.14*bp_air.y);
            ALBEDO=OUTPUT_IS_SRGB ? c : pow(max(vec3(0.),c),vec3(2.2));
            BACKLIGHT=ALBEDO*(COLOR.a>.01?.26:0.);
            ROUGHNESS=rough;
            SPECULAR=.14;
        }
        """;

    static readonly Dictionary<string,Shader> programs=[];
    // Programs and surface scans survive a farm change. Their per-farm bindings
    // must be released while the render server can still free the texture RIDs.
    readonly List<ShaderMaterial> finishes=[];
    public override void _Notification(int what)
    {
        if(what!=NotificationPredelete)return;
        foreach(var material in finishes)material.Dispose();
        finishes.Clear();
        cover?.Dispose();
        Contacts.Dispose();
    }

    ShaderMaterial Finish(string code,Texture2D? texture=null)
    {
        if(!programs.TryGetValue(code,out var shader))programs[code]=shader=new Shader{Code=code};
        var material=new ShaderMaterial { Shader=shader };
        finishes.Add(material);
        if (texture!=null) material.SetShaderParameter("fibres",texture);
        if(code==Meadow||code==Wind||code==Grass)WindField.Bind(material);
        if(code==Meadow){
            material.SetShaderParameter("cover",cover??throw new InvalidOperationException("Geländemaske fehlt"));
            Haven.Get("Gras","Halme").Bind(material,"sward");
            WindField.BindWater(material);
            material.SetShaderParameter("sward_mask",GD.Load<Texture2D>("res://Surfaces/grass_bermuda_01_alpha_1k.jpg"));
        }
        if(code==Ripple)WorldView.MirrorSky(material);
        if(code==Rock)Haven.Get("Stein","Fels").Bind(material,"rock");
        if(code==Wind){TreeFinish.Bind(material);material.SetShaderParameter("twigs",Thicket());}
        return material;
    }

    static float[] Grid()
    {
        var coords = new List<float>();
        for(int i=1;i<=42;i++) coords.Add(i);
        for(float p=44;p<336;p+=Math.Clamp((p-37)/13,2,9)) coords.Add(p);
        var half = coords.ToArray();
        coords.Clear();
        for(int i=half.Length-1;i>=0;i--) coords.Add(-half[i]);
        coords.Add(0); coords.AddRange(half);
        return coords.ToArray();
    }

    static Geometry Ground(uint seed, List<(Vector3 centre,float radius)> shade)
    {
        var m = new Geometry();
        var axis = Grid();
        int n=axis.Length;
        var elevation=new float[n*n];
        var occlusion=new float[n*n];
        Array.Fill(occlusion,1f);
        int FirstIndex(float x) {
            int k=Array.BinarySearch(axis,x);
            return k<0?~k:k;
        }
        // Rasterise just the few grid points below each crown.
        foreach(var (centre,radius) in shade) {
            int left=FirstIndex(centre.X-radius), back=FirstIndex(centre.Z-radius);
            for(int j=back;j<n && axis[j]<=centre.Z+radius;j++)
            for(int i=left;i<n && axis[i]<=centre.X+radius;i++) {
                float dx=axis[i]-centre.X,dz=axis[j]-centre.Z;
                float light=.56f+.44f*Ramp(0,radius*radius,dx*dx+dz*dz);
                occlusion[i+j*n]=Min(occlusion[i+j*n],light);
            }
        }
        for(int j=0;j<n;j++)for(int i=0;i<n;i++)
            elevation[i+j*n]=Height(axis[i],axis[j],seed);
        for(int j=0;j<n;j++)for(int i=0;i<n;i++) {
            int v=i+j*n;
            int l=Math.Max(i-1,0),r=Math.Min(i+1,n-1),b=Math.Max(j-1,0),f=Math.Min(j+1,n-1);
            float x=axis[i],z=axis[j], h=elevation[v];
            var normal=new Vector3((elevation[l+j*n]-elevation[r+j*n])/(axis[r]-axis[l]),1,
                (elevation[i+b*n]-elevation[i+f*n])/(axis[f]-axis[b])).Normalized();
            float warmth=Noise(x*.084f,z*.084f,seed+2), fine=Noise(x*.45f,z*.45f,seed+1);
            float bank=Max(Ramp(.03f,-.41f,h),.68f*Ramp(.86f,.53f,normal.Y));
            m.Add(new(x,h,z),normal,new(warmth,fine,bank,occlusion[v]));
            if(i>0&&j>0&&!(x>-36&&x<=36&&z>-36&&z<=36))m.Quad(v-n-1,v-n,v,v-1);
        }
        return m;
    }

    // A compact elevation field for approximating reflections. Its values are
    // rebuilt from the generated hills and tree cover, never from a backdrop.
    static Texture2D Shore(uint seed,List<(Vector3 centre,float radius)> shade)
    {
        const int w=256,h=128;
        var pixels=new byte[w*h];
        static byte Pack(float y)=>(byte)Math.Clamp((y-WaterLevel)*255/38,0,255);
        for(int i=0;i<w;i++)for(int j=0;j<h;j++)
            pixels[i+j*w]=Pack(Height((i+.5f)*144/w-55,(j+.5f)*72/h-91,seed));
        foreach(var (p,radius) in shade) {
            if(radius<1.6f)continue;
            int left=Math.Max(0,(int)Floor((p.X-radius+55)*w/144));
            int back=Math.Max(0,(int)Floor((p.Z-radius+91)*h/72));
            int right=Math.Min(w,(int)Ceiling((p.X+radius+55)*w/144));
            int front=Math.Min(h,(int)Ceiling((p.Z+radius+91)*h/72));
            for(int j=back;j<front;j++)for(int i=left;i<right;i++){
                float dx=(i+.5f)*144/w-55-p.X,dz=(j+.5f)*72/h-91-p.Z;
                float r=(dx*dx+dz*dz)/(radius*radius);
                if(r<1)pixels[i+j*w]=Math.Max(pixels[i+j*w],Pack(p.Y+(6+radius)*(1-r*.52f)));
            }
        }
        using var img=Image.CreateFromData(w,h,false,Image.Format.R8,pixels);
        return ImageTexture.CreateFromImage(img);
    }

    static Geometry Water(uint seed)
    {
        var m=new Geometry();
        const int width=177;
        for(int j=0;j<=88;j++)for(int i=0;i<width;i++) {
            float x=-27 + i*.5f,z=-80 + j*.5f;
            float depth=WaterLevel-Height(x,z,seed);
            int v=m.Add(new(x,WaterLevel,z),Up,new(Ramp(-.07f,1.22f,depth),0,0));
            if(i>0&&j>0)m.Quad(v-width-1,v-width,v,v-1);
        }
        return m;
    }
static Vector3 Radial(float angle)=>new(Cos(angle),0,Sin(angle));
    static Color Tint(Color c,float value,float motion=0) =>
        new(c.R*value,c.G*value,c.B*value,motion);

    static Geometry Outcrop(Random rng)
    {
        // Weathered stones are embedded in the bank. Offset, irregular rings
        // give each block a different tilted top profile and a mossy crown.
        var m=new Geometry();
        Color slate=new("938d7b"), lichen=new("9a996e");
        const int sides=9;
        var centre=new Vector3(.13f,.64f,-.2f);
        int cap=m.Add(centre,Up,Tint(lichen,.88f));
        for(int j=0;j<4;j++)for(int i=0;i<sides;i++){
            float a=Tau*i/sides+.12f*j;
            float r=(j==0?.86f:j==3?.61f:1)*(.81f+rng.NextSingle()*.37f);
            float h=(j==0?-.64f:j==1?.04f:j==2?.31f:.535f)+rng.NextSingle()*.13f;
            Vector3 at=Radial(a)*new Vector3(r,1,r*.73f)+Up*h;
            if(j==3)at+=new Vector3(.15f,.0f,-.17f);
            var n=(Radial(a)+Up*(j==0?-.23f:j==3?2.36f:.56f)).Normalized();
            float shade=.68f+.076f*j+.1f*rng.NextSingle();
            int v=m.Add(at,n,Tint(j==3&&rng.NextSingle()>.35f?lichen:slate,shade));
            int next=i==sides-1 ? v-sides+1 : v+1;
            if(j>0)m.Quad(v-sides,next-sides,next,v);
            if(j==3)m.Face(cap,v,next);
        }
        return m;
    }

    // Every bough has a tapered cross section. Shared normals across each ring
    // and a little variation along the bark prevent a faceted trunk silhouette.
    static void Limb(Geometry m, Vector3 start, Vector3 end, float r0, float r1, int sides)
    {
        var axis=(end-start).Normalized();
        var side=axis.Cross(Abs(axis.Z)>.8f ? Vector3.Right : Vector3.Back).Normalized();
        var other=axis.Cross(side);
        Color wood=new("71523a");
        int begin=m.Vertices.Count;
        for(int i=0;i<sides;i++) {
            float a=Tau*i/sides;
            var n=side*Cos(a)+other*Sin(a);
            float stripe=.91f+.10f*Cos(a*2)+.09f*Sin(a*5);
            m.Add(start+n*r0,n,Tint(wood,stripe*.76f));
            m.Add(end+n*r1,n,Tint(wood,stripe));
            int j=begin+2*i, k=begin+2*((i+1)%sides);
            m.Quad(j,j+1,k+1,k);
        }
    }

    // A branch tip consists of a continuous irregular inner canopy and small,
    // individually oriented sprays. Its underside is shaded by the foliage above.
    static void Crown(Geometry m,Random rng,Vector3 centre,Vector3 size,Color leaves,bool small)
    {
        int sides=small?5:7;
        const int rings=2;
        float phase=rng.NextSingle()*Tau;
        int bottom=m.Add(centre-Up*size.Y,Vector3.Down,Tint(leaves,.51f,.35f));
        int top=m.Add(centre+Up*size.Y,Up,Tint(leaves,1.19f,.72f));
        for(int r=0;r<rings;r++) {
            float y=Sin((r+1)*PI/(rings+1)-PI*.5f);
            for (int i=0;i<sides;i++) {
                var outward=Radial(phase+i*Tau/sides+r*.21f)*Sqrt(1-y*y) + Up*y;
                int v=m.Add(centre+outward*size*(.77f+rng.NextSingle()*.53f),
                    (outward+Up*.44f).Normalized(),
                    Tint(leaves,.73f+y*.27f+rng.NextSingle()*.27f,.43f+.16f*y));
                int next=i==sides-1 ? v-sides+1 : v+1;
                if(r==0)m.Face(bottom,next,v);
                else m.Quad(v-sides,next-sides,next,v);
                if(r==rings-1)m.Face(top,v,next);
            }
        }
        for(int k=0;k<(small?9:20);k++) {
            float angle=phase+k*2.399963f;
            float y=rng.NextSingle()*1.94f-.97f;
            var radial=Radial(angle)*Sqrt(1-y*y)+Up*y;
            var normal=(radial+Up*.56f).Normalized();
            float scale=(.39f+rng.NextSingle()*.23f)*size.X;
            var at=centre+radial*size*.78f;
            var side=radial.Cross(Up).Normalized()*scale*.55f;
            var dir=(radial+Up*.24f)*scale;
            var lift=Up*scale*(rng.NextSingle()-.6f);
            float shade=.86f+y*.24f+rng.NextSingle()*.31f;
            Color shadow=Tint(leaves,shade*.82f,.48f), sun=Tint(leaves,shade*1.12f,.75f);
            var sideA=at-side+lift;
            var sideB=at+side-lift;
            m.Leaf(sideA,sideB,at+side*.4f+dir,normal,shadow,sun);
            if(!small)m.Leaf(sideB,sideA+dir*.42f,at-side*.79f+dir*.92f,normal,shadow,sun);
        }
    }

    static Geometry Broadleaf(Random rng, Color foliage,bool small)
    {
        var m=new Geometry();
        var lean=Radial(Tau*rng.NextSingle())*(small?.39f:.46f);
        Vector3 basePoint=Up*-.56f, crotch=Up*(small?1.98f:2.31f)+lean;
        Limb(m,basePoint,crotch,.27f,.17f,small?5:11);
        Limb(m,crotch,Up*5.7f+lean*1.7f,.17f,.07f,small?4:8);
        if(!small)for(int root=0;root<5;root++)
            Limb(m,Up*.43f+lean*.17f,Radial(root*1.26f)*.54f-Up*.17f,.17f,.081f,6);
        int boughs=small?6:8;
        for(int k=0;k<boughs;k++) {
            float height=(float)k/boughs;
            float angle=k*2.399963f+rng.NextSingle()*.21f;
            var start=crotch+Up*(height*2.58f)+lean*(height*.58f);
            var side=Radial(angle+PI/2);
            var dir=Radial(angle);
            var mid=start+dir*(1.31f-height*.54f)+Up*(.57f+rng.NextSingle()*.56f);
            Limb(m,start,mid,.115f-height*.056f,.048f,small?3:6);
            int forks=small?1:2;
            for(int j=0;j<forks;j++) {
                var end=mid+dir*(.73f-height*.34f)+side*(j==0?.58f:-.68f)+Up*(.54f+rng.NextSingle()*.68f);
                if(!small)Limb(m,mid,end,.058f,.016f,4);
                float width=small?1.99f:1.04f+rng.NextSingle()*.49f;
                Crown(m,rng,end,new(width,width*(.84f+.42f*height),width*.91f),
                    Tint(foliage,.89f+.20f*height+.11f*rng.NextSingle()),small);
            }
        }
        Crown(m,rng,lean*1.42f+Up*7.3f,new(1.7f,1.64f,1.58f),Tint(foliage,1.05f),small);
        return m;
    }

    // Whorls with sagging midribs, pointed tips and offset featherlets.
    static Geometry Spruce(Random rng,bool small)
    {
        var m=new Geometry();
        Limb(m,-Up*.46f,Up*11.4f,.22f,.022f,small?4:8);
        Color needles=new("375537");
        int count=small?56:64;
        for(int i=0;i<count;i++) {
            float t=(float)i/count;
            float angle=i*2.399963f+rng.NextSingle()*.51f;
            var dir=Radial(angle);
            var side=Radial(angle+.5f*PI);
            float spread=(1-t)*2.12f+.21f;
            var root=Up*(1.85f+t*9.1f);
            Vector3 At(float u)=>root+dir*(spread*u)+Up*((.78f*t-.48f)*u-.82f*Sin(PI*u));
            var tip=At(1);
            var bend=At(.42f);
            var light=Tint(needles,.91f+t*.3f+rng.NextSingle()*.2f,.37f);
            var shadow=Tint(needles,.57f+t*.16f,.19f);
            int segments=small?2:5;
            for(int k=0;k<segments;k++) {
                float u=(float)k/segments;
                var origin=At(u);
                var end=At((k+1f)/segments);
                float width=spread*(.59f-.52f*u);
                for(int sign=-1;sign<=1;sign+=2) {
                    var normal=(Up+dir*.65f+side*(sign*.62f)).Normalized();
                    var fan=side*sign*width;
                    var point=origin+fan+dir*(.23f*spread)+Up*(.29f*u-.19f+rng.NextSingle()*.17f);
                    m.Leaf(origin,end,point,normal,shadow,light);
                    if(!small && k<3) {
                        var inner=origin+fan*.53f-Up*.12f;
                        m.Leaf(origin,inner,point+Up*.12f,normal,shadow,light);
                        m.Leaf(inner,end,point+dir*.21f-Up*.28f,normal,shadow,light);
                    }
                }
            }
            if(!small && i%4==0)Limb(m,root,bend,.043f,.014f,4);
            m.Leaf(root,bend+side*.17f,tip,(dir+Up).Normalized(),shadow,light);
        }
        return m;
    }

    // The short meadow layers use the same metre grid as WayMap, without
    // drawing its boundaries. Several tuft and flower forms share a material.
    const int Span=72, Border=Span/2, MaskWidth=Span+2, Patch=12;
    // A clump can straddle cell edges. Test all touched cells, including the
    // maximum wind bend, to keep blades and flowers clear of beds and paths.
    readonly record struct Clump(int A,int B,int C,int D,Transform3D Pose)
    {
        static bool Free(byte[] pixels,int i)=>pixels[i]==0&&pixels[i+1]==0&&pixels[i+2]==0;
        public bool Visible(byte[] cells)=>Free(cells,A)&&Free(cells,B)&&Free(cells,C)&&Free(cells,D);
    }
    sealed class Sector
    {
        public required Clump[] Plants;
        public required MultiMesh Batch;
        public Vector3 Center;
        public float Floor,Ceiling;
        public int Rate=100;
        public int SodIndex=-1;
        public bool LowGrass=>SodIndex>=0;
        public MultiMeshInstance3D Node=null!;
        public void Update(byte[] cells,Relief? relief=null)
        {
            int count=0;
            Floor=float.MaxValue;Ceiling=float.MinValue;
            foreach(var plant in Plants)
                if(plant.Visible(cells) && (Rate==100 ||
                    (int)(MathF.Abs(plant.Pose.Origin.X*239.7f+plant.Pose.Origin.Z*151.3f)*100)%100<Rate)){
                    var pose=plant.Pose;
                    if(relief!=null){
                    float x=pose.Origin.X,z=pose.Origin.Z;
                    pose.Origin.Y=(float)relief.Sample(x,z);
                    if(LowGrass){
                        // Tilt the sward with graded land, maintaining its mowing cell.
                        float dx=(float)(relief.Sample(x+.5f,z)-relief.Sample(x-.5f,z));
                        float dz=(float)(relief.Sample(x,z+.5f)-relief.Sample(x,z-.5f));
                        var tilt=new Basis(new Vector3(1,dx,0),Up,new Vector3(0,dz,1));
                        pose.Basis=tilt*pose.Basis;
                    }
                }
                    Floor=Min(Floor,pose.Origin.Y);Ceiling=Max(Ceiling,pose.Origin.Y);
                    Batch.SetInstanceTransform(count++,pose);
                }
            Batch.VisibleInstanceCount=count;
            if(count==0)Floor=Ceiling=0;
            // MultiMesh bounds otherwise include unused transforms and can
            // extend from a distant patch back to the origin of the map.
            Batch.CustomAabb=new Aabb(new(Center.X-Patch/2-1,Floor-.3f,Center.Z-Patch/2-1),
                new(Patch+2,Ceiling-Floor+1.75f,Patch+2));
        }
    }

    readonly List<Sector> sectors=[];
    readonly List<ShaderMaterial> climates=[];
    readonly byte[] mask=new byte[MaskWidth*MaskWidth*4], nextMask=new byte[MaskWidth*MaskWidth*4];
    ImageTexture? cover;
    Vector4 climate;
    static int Index(int x,int z)=>((z+Border+1)*MaskWidth+x+Border+1)*4;
    int density=-1,range=48;
    internal void CullMeadow(Vector3 eye)
    {
        // The vertex shader has already faded everything beyond this range.
        foreach(var s in sectors){
            var center=s.Center;
            float dx=Max(0,Abs(center.X-eye.X)-Patch/2);
            float dz=Max(0,Abs(center.Z-eye.Z)-Patch/2);
            float dy=Max(0,Max(s.Floor-eye.Y,eye.Y-s.Ceiling));
            float reach=s.LowGrass?Min(42f,range*.82f):range;
            bool show=s.Batch.VisibleInstanceCount>0&&dx*dx+dz*dz+dy*dy<reach*reach;
            if(s.Node.Visible!=show)s.Node.Visible=show;
        }
    }
    internal int DrawnGrass => sectors.Sum(s=>s.Batch.VisibleInstanceCount);
    internal bool MeadowReadsGround=>meadowFinishes.Count>0&&meadowFinishes.All(m=>m.GetShaderParameter("ground_water").As<Texture2D>()==WindField.Water());
    internal void Density(int level)
    {
        if (level==density) return;
        density=level;
        range=level switch {0=>26,1=>40,2=>52,_=>68};
        foreach (var sector in sectors)
        {
            sector.Rate=level switch {0=>13,1=>46,2=>75,_=>100};
            if(sector.LowGrass){
                sector.Rate=100;
                sector.Batch.Mesh=sodForms[level].Value[sector.SodIndex];
            }
            sector.Node.VisibilityRangeEnd=range+10;
            sector.Node.LodBias=level switch{0=>.47f,1=>.74f,2=>1.22f,_=>1.81f};
            if(sector.LowGrass)sector.Node.LodBias=level switch{0=>.3f,1=>.92f,2=>1.16f,_=>1.51f};
            sector.Update(mask,shown);
        }
        GrowEdges();
        foreach (var m in meadowFinishes) m.SetShaderParameter("reach",(float)range);
    }

    readonly List<ShaderMaterial> meadowFinishes=[];
    sealed record PatchData(int X,int Z,Clump[] Plants);
    sealed record Sward(uint Seed,ArrayMesh[] Forms,List<PatchData> Patches);
    static readonly Sward?[] lastSward=new Sward?[2];
    static Sward Clumps(uint seed,bool flowers)
    {
        int key=flowers?1:0;
        if(lastSward[key] is {} old&&old.Seed==seed)return old;
        List<PatchData> patches=[];
        var random=new Random(unchecked((int)seed));
        var forms=Enumerable.Range(0,6).Select(n=>GrassClump(random,flowers,n).Bake()).ToArray();
        for(int z0=-Border;z0<Border;z0+=Patch)for(int x0=-Border;x0<Border;x0+=Patch){
            List<Clump> clumps=[];
            // Independent deterministic passes share one draw batch per sector.
            uint baseSeed=seed;
            for(int band=0;band<(flowers?2:5);band++){
            seed=baseSeed+(uint)(band*733);
            for(int z=z0;z<z0+Patch;z++)for(int x=x0;x<x0+Patch;x++){
                float drift=Noise(x*.21f,z*.21f,seed+7);
                float habitat=Noise(x*.089f,z*.089f,seed+1);
                float chance=flowers?Ramp(.47f,.78f,drift*.61f+habitat*.39f)*.76f
                    :.39f+.60f*Ramp(.21f,.66f,habitat*.43f+drift*.57f);
                if(Hash(x,z,seed+33)>chance)continue;
                float size=.63f+.57f*Hash(x,z,seed+19);
                float height=(.61f+.43f*drift+.67f*habitat)*size;
                if(!flowers)height*=band>=2?.93f:1.17f;
                    else height*=.86f+.48f*drift;
                var at=new Vector3(x+Hash(x,z,seed+18),0,z+Hash(x,z,seed+6));
                var rot=new Basis(Up,Hash(x,z,seed+8)*Tau).Scaled(new(size,height,size));
                float margin=(flowers?.49f:.518f)*size;
                int left=(int)Floor(at.X-margin),right=(int)Floor(at.X+margin);
                int top=(int)Floor(at.Z-margin),bottom=(int)Floor(at.Z+margin);
                clumps.Add(new(Index(left,top),Index(right,top),Index(left,bottom),
                    Index(right,bottom),new(rot,at)));
            }
            }
            seed=baseSeed;
            if(clumps.Count!=0)patches.Add(new(x0,z0,clumps.ToArray()));
        }
        return lastSward[key]=new(seed,forms,patches);
    }

    // Share immutable placements and index buffers only. Never retain or
    // share a scene's visibility mask, altitude or mutable weather material.
    void MeadowLayer(uint seed,bool flowers)
    {
        var material=Finish(Meadow);
        material.SetShaderParameter("petals",flowers);
        climates.Add(material);meadowFinishes.Add(material);
        var source=Clumps(seed,flowers);
        foreach(var (x0,z0,plants) in source.Patches){
            var form=source.Forms[(int)(Hash(x0,z0,seed+511)*source.Forms.Length)];
            var mm=new MultiMesh{Mesh=form,TransformFormat=MultiMesh.TransformFormatEnum.Transform3D,
                InstanceCount=plants.Length};
            var sector=new Sector{Plants=plants,Batch=mm,Center=new(x0+Patch/2,0,z0+Patch/2)};
            sector.Update(mask);
            sectors.Add(sector);
            sector.Node=new MultiMeshInstance3D{
                Name=(flowers?"Blüten":"Wiese")+x0+"_"+z0,Multimesh=mm,MaterialOverride=material,
                VisibilityRangeEnd=59,ExtraCullMargin=.18f,
                CastShadow=GeometryInstance3D.ShadowCastingSetting.Off
            };
            AddChild(sector.Node);
        }
    }

    // Only the visual data changes. Doors, real travel times, ownership and
    // planting restrictions still come from the simulation. No per-frame rebuild.
    readonly MeshInstance3D garden=new(){Name="Hofboden",CastShadow=GeometryInstance3D.ShadowCastingSetting.Off};
    Relief? shown;
    internal readonly GroundContact Contacts=new();
    ShaderMaterial groundFinish=null!;
    internal void GroundShadows(Dictionary<int,(Node3D model,string state)> view)=>Contacts.Update(view,groundFinish);

    // Matching edge positions, texture coordinates and triangle winding keep the
    // permanent surroundings joined to the independently replaceable inner mesh.
    static Geometry Garden(Valley v)
    {
        var g=new Geometry();
        uint seed=v.S.Seed;
        const int n=73;
        float H(int x,int z)=>(float)v.Elevation(x,z);
        for(int z=-36;z<=36;z++)for(int x=-36;x<=36;x++){
            float y=H(x,z);
            var normal=new Vector3(H(x-1,z)-H(x+1,z),2,H(x,z-1)-H(x,z+1)).Normalized();
            float bank=Mathf.Clamp((1-normal.Y)*11,0,.92f);
            int k=g.Add(new(x,y,z),normal,new(Noise(x*.084f,z*.084f,seed+2),Noise(x*.45f,z*.45f,seed+1),bank,1));
            if(x>-36&&z>-36)g.Quad(k-n-1,k-n,k,k-1);
        }
        return g;
    }

    public void Sync(Valley valley)
    {
        var farm=valley.F;
        float progress=(farm.Date-1f)/Max(1,farm.Options.Length-1);
        float heat=Ramp(.46f,1,progress),late=Ramp(.67f,1,progress);
        float wet=valley.S.Water.OpenGround*.01f;
        var colours=farm.Season switch{
            0=>new Vector4(.36f*heat,0,0,wet),
            1=>new Vector4(.36f+.64f*heat,.24f*late,0,wet),
            2=>new Vector4(1-progress,.24f+.76f*Ramp(0,.64f,progress),.235f*late,wet),
            _=>new Vector4(0,1-.75f*progress,(.235f+.112f*Ramp(0,.36f,progress))*(1-.88f*late),wet)
        };
        if(climate!=colours){
            foreach(var mat in climates)mat.SetShaderParameter("climate",colours);
            climate=colours;
        }
        Array.Clear(nextMask);
        foreach(var site in valley.S.Sites){
            int channel=site.Kind=="path"?0:site.Grows?2:1;
            // The fourth channel lets the damp margin of a plot meet the turf
            // without treating the glasshouse as exposed ground.
            int moisture=site.Grows?(valley.F.Find(site.Id)?.Soil.Moisture??0):0;
            foreach(var p in site.Cells()){
                int i=Index(p.X,p.Z);
                nextMask[i+channel]=255;
                if(site.Grows)nextMask[i+3]=(byte)(moisture*255/100);
            }
            if(site.Entrance&&site.Solid&&site.Door.Inside){
                int door=Index(site.Door.X,site.Door.Z);
                nextMask[door]=Math.Max(nextMask[door],(byte)180);
            }
        }
        bool terrainChanged=garden.Mesh==null||shown!=valley.S.Terrain;
        if(terrainChanged){
            garden.Mesh=Garden(valley).Bake();
            shown=valley.S.Terrain;
        }
        bool unchanged=!terrainChanged&&mask.AsSpan().SequenceEqual(nextMask);
        if(!unchanged||coverDay!=valley.CoverRevision)RefreshBrush(valley);
        if(unchanged)return;
        foreach(var sector in sectors){
            if(terrainChanged){sector.Update(nextMask,shown);continue;}
            foreach(var plant in sector.Plants){
                if(plant.Visible(mask)==plant.Visible(nextMask))continue;
                sector.Update(nextMask,shown);
                break;
            }
        }
        if(terrainChanged||EdgesChanged())GrowEdges();
        nextMask.CopyTo(mask,0);
        using var img=Image.CreateFromData(MaskWidth,MaskWidth,false,Image.Format.Rgba8,mask);
        cover!.Update(img);
    }

    // Tall swathes at the outer verge and reed beds on the waterline.
    static Geometry Verge(Random rng,bool reeds)
    {
        var m=new Geometry();
        Color[] petals=[new("fff8e4"),new("edc650"),new("b99cc3"),new("e6e5bb")];
        int clumps = reeds?17:37;
        bool flowers=!reeds;
        Color grass = reeds?new("8d9b52"):new("849944");
        for(int i=0;i<clumps;i++) {
            float a=rng.NextSingle()*Tau;
            var basePos=Radial(a)*Sqrt(rng.NextSingle())*(reeds?.47f:1.78f);
            var hue=Tint(grass,.69f+.33f*rng.NextSingle());
            float length=(.56f+.44f*rng.NextSingle())*(reeds?1.18f:.52f);
            for(int j=0;j<(flowers?7:4);j++){
                var dir=Radial(j*2.399963f+a);
                var p=basePos+dir*(flowers?.11f:.04f);
                var w=dir.Cross(Up)*(reeds?.029f:.027f);
                var tip=p+(Up+dir*.56f)*length;
                m.Leaf(p+w,p-w,tip,(Up+dir*.6f).Normalized(),Tint(hue,.56f),
                    Tint(hue,1.22f,reeds?.53f:.36f));
            }
            if(flowers && i%3==0) {
                var p=basePos+Up*(length+.095f);
                m.Leaf(basePos-Vector3.Right*.013f,basePos+Vector3.Right*.013f,p,Up,Tint(hue,.8f),Tint(hue,.96f,.29f));
                var petal=Tint(petals[rng.Next(petals.Length)],1,.29f);
                for(int j=0;j<5;j++){
                    var d=Radial(a+j*Tau/5);
                    var w=d.Cross(Up)*.047f;
                    m.Leaf(p-w,p+w,p+d*.074f+Up*.03f,Up,petal,petal);
                }
            }
        }
        return m;
    }

    public void Build(uint seed)
    {
        foreach(Node old in GetChildren()) { RemoveChild(old); old.QueueFree(); }
        var vista=lastVista?.Seed==seed?lastVista:lastVista=Surroundings(seed);
        var fibres=vista.Grain;
        sectors.Clear();
        climates.Clear();meadowFinishes.Clear();density=-1;
        climate=default;
        Array.Clear(mask);
        var wind=Finish(Wind,fibres);
        var leafWind=Finish(Wind,fibres);
        leafWind.SetShaderParameter("foliage",true);
        var pineWind=Finish(Wind,fibres);
        pineWind.SetShaderParameter("foliage",true);
        pineWind.SetShaderParameter("evergreen",true);
        var soil=Finish(Grass,fibres);groundFinish=soil;PrepareGround(soil);
        garden.MaterialOverride=soil;AddChild(garden);
        using var empty=Image.CreateFromData(MaskWidth,MaskWidth,false,Image.Format.Rgba8,mask);
        cover=ImageTexture.CreateFromImage(empty);
        soil.SetShaderParameter("cover",cover);
        soil.SetShaderParameter("living_soil",WindField.Soil());
        GrowWild(seed,leafWind,wind);
        climates.AddRange([wind,leafWind,pineWind,soil]);
        MeadowLayer(seed+43,false);
        MeadowLayer(seed+102,true);
        SodLayer(seed+371);
        EdgeLayer(seed+233);
        Mount(vista,soil,leafWind,pineWind,wind);
    }
}
