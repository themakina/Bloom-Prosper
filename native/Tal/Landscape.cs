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
        return Min(Max(Abs(u-50)-14,Abs(v)-14),Max(Abs(u-52.5f)-9.5f,Abs(v+28)-16));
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
    sealed class Geometry
    {
        public readonly List<Vector3> Vertices = [], Normals = [];
        public readonly List<Color> Colors = [];
        public readonly List<int> Triangles = [];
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
        public ArrayMesh Bake(Material material)
        {
            using var arrays = new Godot.Collections.Array();
            arrays.Resize((int)Mesh.ArrayType.Max);
            arrays[(int)Mesh.ArrayType.Vertex] = Vertices.ToArray();
            arrays[(int)Mesh.ArrayType.Normal] = Normals.ToArray();
            arrays[(int)Mesh.ArrayType.Color] = Colors.ToArray();
            arrays[(int)Mesh.ArrayType.Index] = Triangles.ToArray();
            var mesh = new ArrayMesh();
            mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles,arrays);
            mesh.SurfaceSetMaterial(0,material);
            return mesh;
        }
    }

    // R holds coarse grass variation, G and B store independently oriented
    // short strokes. Seamless integer wrapping keeps the fields continuous.
    static Texture2D Turf(uint seed)
    {
        const int size=512;
        var pixels = new byte[size*size*3];
        int At(int x,int y) => ((x&(size-1)) + (y&(size-1))*size)*3;
        for(int y=0;y<size;y++) for(int x=0;x<size;x++) {
            int i=At(x,y);
            pixels[i] = (byte)(Hash(x,y,seed)*255);
            pixels[i+1] = (byte)(Hash(x,y,seed+6)*135);
            pixels[i+2] = (byte)(Hash(x,y,seed+21)*135);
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
        using var img = Image.CreateFromData(size,size,false,Image.Format.Rgb8,pixels);
        img.GenerateMipmaps();
        return ImageTexture.CreateFromImage(img);
    }

    // climate = summer dryness, autumn colour, winter frost, current rainfall.
    // The independently filtered cover map softens the shoulders of real paths
    // and gives objects contact with the ground without drawing a parcel grid.
    const string Grass = """
        shader_type spatial;
        render_mode cull_disabled, diffuse_burley;
        uniform sampler2D fibres : repeat_enable,filter_linear_mipmap;
        uniform sampler2D cover : repeat_disable,filter_linear;
        uniform vec4 climate;
        varying vec3 pos;
        void vertex() {
            pos = VERTEX;
        }
        void fragment() {
            vec2 p = pos.xz;
            vec3 grain = texture(fibres,p * .081).rgb;
            vec3 detail = texture(fibres,mat2(vec2(.036,-.018),vec2(.018,.036))*p).rgb;
            vec3 tuft = texture(fibres,p*.0043).rgb;
            vec2 drift = texture(fibres,p*.00032).rg;
            vec2 offset = (tuft.rg-vec2(.5,.3))*.45+(grain.gb-detail.gb)*.17;
            vec3 edge = texture(cover,(p+offset+vec2(37.))/74.).rgb;
            float density = .47*COLOR.r+.18*COLOR.g+.22*drift.r+.13*tuft.r;
            float patch = smoothstep(.16,.82,density+.19*(detail.r-grain.r));
            vec3 turf = mix(vec3(.153,.243,.115),vec3(.378,.455,.214),patch);
            float dry=smoothstep(.55,.78,density+.19*(drift.g-.3)+climate.x*.095);
            turf = mix(turf,vec3(.482,.393,.198),dry*.47);
            turf *= mix(vec3(1.),vec3(1.13,.97,.86),climate.x);
            turf = mix(turf,vec3(.394,.331,.176)*(.64+.55*patch),climate.y*(.48+.29*tuft.r));
            turf = mix(turf,vec3(.453,.402,.277),COLOR.b);
            // Irregular stand boundaries and moving cloud shade are purely visual.
            float tall = smoothstep(.42,.61,tuft.r*.47+.30*grain.r+.23*detail.r);
            float shade = .04+.06*sin(.073*p.x+.128*p.y+drift.g*2.3+TIME*.08);
            turf*=mix(vec3(.92,.97,.91),vec3(1.06,1.036,.96),tall);
            float light = .969 - shade + .033 * sin(.14*p.x+.20*p.y+sin(.23*p.x)+TIME*.27);
            float pattern = .24*(grain.r-.5) + .42*(grain.g-grain.b)
                          + .30*(detail.g-detail.b) + .135*(tuft.r-.5);
            // R gravel, G solid foundations and trunks, B cultivated soil.
            float wear = smoothstep(.015,.53,edge.r+.76*edge.b+.62*edge.g);
            vec3 earth = mix(vec3(.258,.191,.117),vec3(.427,.355,.252),edge.r);
            turf = mix(turf,earth,wear*.84);
            float frost = smoothstep(.15,.55,climate.z*(.33+.46*drift.r+.22*tuft.r-.25*COLOR.b));
            turf = mix(turf,vec3(.546,.581,.595),frost*.86);
            vec3 c = turf * COLOR.a * light * (1.+pattern) * (1.-.34*edge.g-.16*edge.b);
            c*=1.-climate.w*(.14+.15*wear);
            ALBEDO = OUTPUT_IS_SRGB ? c : pow(max(c,vec3(0.)),vec3(2.2));
            float film = smoothstep(.76,1.,climate.w)*smoothstep(.47,.71,detail.r*.54+grain.r*.46);
            SPECULAR = .10+.10*climate.w+.31*film;
            ROUGHNESS = .94-.19*climate.w-.43*film;
            NORMAL = normalize(NORMAL+(VIEW_MATRIX*vec4((grain.g-grain.r)*.25,0.,(grain.b-grain.r)*.25,0.)).xyz);
        }
        """;

    // No blending or per-pixel noise on these thin foreground surfaces.
    // Roots stay anchored, tips follow a moving gust. Shrink to ground level
    // before each clump leaves the visibility range of its parent sector.
    const string Meadow = """
        shader_type spatial;
        render_mode cull_disabled;
        uniform vec4 climate;
        uniform bool petals;
        uniform float reach = 48.;
        varying vec3 shade;
        void vertex() {
            vec3 anchor=MODEL_MATRIX[3].xyz;
            vec3 p=(MODEL_MATRIX*vec4(VERTEX,1.)).xyz;
            float d=distance(anchor,MAIN_CAM_INV_VIEW_MATRIX[3].xyz);
            float bloom=petals?1.-smoothstep(.15,.81,climate.y+climate.z):1.;
            float fade=(1.-smoothstep(reach*.58,reach,d))*bloom;
            float gust=sin(.59*p.x+.24*p.z+TIME*1.4)+.47*sin(p.z*1.61+TIME*2.7);
            float height=max(0.,VERTEX.y);
            vec2 displacement=height*gust*(.18+.16*climate.w)*vec2(.82,.43);
            VERTEX.xz+=vec2(dot(MODEL_MATRIX[0].xz,displacement),dot(MODEL_MATRIX[2].xz,displacement));
            VERTEX*=fade;
            VERTEX.y*=1.-.72*climate.z;
            float hue = sin(anchor.x*.43+anchor.z*.91+sin(anchor.x*.97));
            vec3 c=COLOR.rgb;
            if(!petals || COLOR.a<.5){
                c*=vec3(1.+hue*.12+.21*climate.x,1.+hue*.066,1.-hue*.045);
                c=mix(c,c*vec3(1.38,.83,.62),climate.y);
                c=mix(c,vec3(.498,.476,.384),climate.z*.8);
            }else if(COLOR.g>.53 && COLOR.b>.57){
                c*=mix(vec3(1.,.96,.84),vec3(1.,.74,.22),smoothstep(.05,.4,hue));
                c=mix(c,vec3(.61,.55,1.),smoothstep(.58,.93,-hue));
            }
            shade=c*(.83+.08*gust)*(1.-.13*climate.w);
        }
        void fragment() {
            if(!FRONT_FACING) NORMAL=-NORMAL;
            BACKLIGHT=shade*.14;
            ALBEDO=OUTPUT_IS_SRGB?shade:pow(max(shade,vec3(0.)),vec3(2.2));
            ROUGHNESS=.89;
            SPECULAR=.08;
        }
        """;

    const string Ripple = """
        shader_type spatial;
        render_mode cull_disabled;
        uniform sampler2D fibres : repeat_enable,filter_linear_mipmap;
        uniform sampler2D riverbank : repeat_disable,filter_linear;
        varying vec2 pos;
        float horizon(vec3 ray, float distance_m){
            vec2 uv=(pos+vec2(55.,91.)+ray.xz*distance_m)/vec2(144.,72.);
            float h=texture(riverbank,uv).r*38.;
            return smoothstep(-1.3,1.3,h-ray.y*distance_m);
        }
        void vertex() {
            pos = VERTEX.xz;
            VERTEX.y += .017 * sin(pos.x*1.07 + pos.y*.85 + TIME*1.54)
                      + .013 * cos(pos.x*.86 - pos.y*1.33 - TIME*1.20);
        }
        void fragment() {
            float t=TIME;
            float a=texture(fibres, pos*vec2(.0018,.009)+vec2(.0007,.0010)*t).r-.5;
            float b=texture(fibres, pos*vec2(.0021,-.0052)+vec2(.0003,.0009)*t).r-.5;
            vec3 n=normalize(vec3(.057*cos(pos.x*1.07+pos.y*.85+t*1.54)+a*.13,1.,b*.21+a*.09));
            NORMAL = normalize((VIEW_MATRIX * vec4(n,0.)).xyz);
            float sky = pow(1.-clamp(dot(NORMAL,VIEW),0.,1.),2.);
            float sparkle=smoothstep(.35,.76,a+b)*smoothstep(.2,.8,COLOR.r);
            vec3 c=mix(vec3(.251,.328,.271),vec3(.064,.189,.224),COLOR.r);
            c=mix(c,vec3(.277,.446,.483),.12+sky*.74);
            vec3 ray=reflect(-(INV_VIEW_MATRIX * vec4(VIEW,0.)).xyz,n);
            ray.y=max(.023,ray.y);
            float screen_tree=max(max(horizon(ray,4.),horizon(ray,8.)),max(horizon(ray,15.),horizon(ray,26.)));
            c=mix(c,vec3(.118,.203,.145),screen_tree*.78);
            c+=vec3(.042,.069,.069)*(a+b) + .196*sparkle;
            c*=.83+.18*texture(fibres,pos*.00022).r;
            ALBEDO = OUTPUT_IS_SRGB ? c : pow(c,vec3(2.2));
            ROUGHNESS=.34;
            SPECULAR=.16;
        }
        """;

    const string Rock = """
        shader_type spatial;
        render_mode cull_disabled;
        uniform sampler2D fibres: repeat_enable,filter_linear_mipmap;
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
            c*=.64+.36*dry;
            ALBEDO=OUTPUT_IS_SRGB?c:pow(c,vec3(2.2));
            ROUGHNESS=.53+.39*dry;
            SPECULAR=.28-.12*dry;
            NORMAL=normalize(NORMAL + (VIEW_MATRIX*vec4(grain.r-.5,grain.g-.4,grain.b-.4,0.)).xyz*.65);
        }
        """;

    const string Wind = """
        shader_type spatial;
        render_mode cull_disabled;
        uniform sampler2D fibres: repeat_enable,filter_linear_mipmap;
        uniform bool foliage;
        uniform bool evergreen;
        uniform vec4 climate;
        varying vec3 local;
        varying vec3 pigment;
        varying float coverage;
        void vertex(){
            local = VERTEX;
            vec3 tree = MODEL_MATRIX[3].xyz;
            float hue = sin(tree.x*5.31+tree.z*7.7);
            pigment=vec3(1.+hue*.14,1.+hue*.083,1.-hue*.115);
            if(foliage && !evergreen){
                vec3 copper=mix(vec3(1.75,.59,.56),vec3(1.54,.99,.51),.5+.5*hue);
                pigment*=mix(vec3(1.),copper,climate.y);
            }
            vec3 p=(MODEL_MATRIX*vec4(VERTEX,1.)).xyz;
            float gust=sin(.59*p.x+.24*p.z+TIME*1.4)+.47*sin(p.z*1.61-p.y*.6+TIME*2.7);
            VERTEX.xz+=COLOR.a*gust*vec2(.078,.039)*(1.+.63*climate.w);
            coverage=1.;
            if(foliage){
                // If the eye is in the windbreak, open just the sight line to the
                // selected ground position. Use the same eye in shadow passes.
                vec3 eye=MAIN_CAM_INV_VIEW_MATRIX[3].xyz;
                vec3 forward=-MAIN_CAM_INV_VIEW_MATRIX[2].xyz;
                vec3 offset=p-eye;
                float depth=max(dot(forward,offset),0.);
                float target=max(eye.y,0.)/max(-forward.y,.02);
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
            if(coverage<.999 && coverage<=fract(52.982*fract(dot(floor(FRAGCOORD.xy),vec2(.06711,.00584))))) discard;
            if(!FRONT_FACING) NORMAL=-NORMAL;
            if(foliage && COLOR.a>.01){
                vec3 axis=abs(cross(dFdx(local),dFdy(local)));
                vec2 uv=axis.z>max(axis.x,axis.y)?local.xy:(axis.y>axis.x?local.xz:local.yz);
                vec3 n=texture(fibres,uv*.022,-.65).rgb;
                vec3 coarse=texture(fibres,uv*.0077).rgb;
                float field=.43*n.r+.37*coarse.r+.20*n.g;
                float bare=evergreen?0.:climate.z*.24;
                if(field<.405+bare) discard;
                c*=pigment*(.39+.78*field+.38*(n.b-coarse.g));
                c=mix(c,vec3(.615,.635,.643),climate.z*smoothstep(.45,.87,field)*.82);
                NORMAL=normalize(NORMAL + (VIEW_MATRIX*vec4(n.r-.5,n.g-.4,n.b-.4,0.)).xyz*1.18);
            } else if(foliage){
                vec2 uv=vec2(local.x+.76*local.z,.27*local.y);
                c*=.81+texture(fibres,uv*.12).b*.49;
            } else {
                c=mix(c,c*vec3(1.26,.86,.72),climate.y);
                c=mix(c,vec3(.557,.496,.377),climate.z*.72);
            }
            c*=.70*(1.-.14*climate.w);
            ALBEDO=OUTPUT_IS_SRGB ? c : pow(c,vec3(2.2));
            ROUGHNESS=.87;
            SPECULAR=.14;
        }
        """;

    static ShaderMaterial Finish(string code,Texture2D? texture=null)
    {
        var material=new ShaderMaterial { Shader = new Shader { Code=code } };
        if (texture!=null) material.SetShaderParameter("fibres",texture);
        return material;
    }

    static float[] Grid()
    {
        var coords = new List<float>();
        for(int i=1;i<=88;i++) coords.Add(i);
        for(float p=90;p<336;p+=Math.Clamp((p-80)/13,2,9)) coords.Add(p);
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
    // drawing its boundaries. Each sector shares both meshes with its neighbours.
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
        public readonly List<Clump> Plants=[];
        public required MultiMesh Batch;
        public int Rate=100;
        public MultiMeshInstance3D Node=null!;
        public void Update(byte[] cells,Relief? relief=null)
        {
            int count=0;
            foreach(var plant in Plants)
                if(plant.Visible(cells) && (Rate==100 ||
                    (int)(MathF.Abs(plant.Pose.Origin.X*239.7f+plant.Pose.Origin.Z*151.3f)*100)%100<Rate)){
                    var pose=plant.Pose;
                    if(relief!=null)pose.Origin.Y=(float)relief.Sample(pose.Origin.X,pose.Origin.Z);
                    Batch.SetInstanceTransform(count++,pose);
                }
            Batch.VisibleInstanceCount=count;
        }
    }

    readonly List<Sector> sectors=[];
    readonly List<ShaderMaterial> climates=[];
    readonly byte[] mask=new byte[MaskWidth*MaskWidth*3], nextMask=new byte[MaskWidth*MaskWidth*3];
    ImageTexture? cover;
    Vector4 climate;
    static int Index(int x,int z)=>((z+Border+1)*MaskWidth+x+Border+1)*3;
    static Geometry GrassClump(Random random,bool flowers)
    {
        var m=new Geometry();
        if(flowers){
            // A small group of oxeye daisies or buttercups. The plant is one visual
            // detail, never a gatherable crop. Alpha marks the petals in the shader.
            for(int i=0;i<5;i++){
                float a=i*2.399963f;
                var foot=Radial(a)*(.085f+.045f*i);
                var stalk=foot+Up*(.162f+.072f*random.NextSingle())+Radial(a)*.033f;
                var w=Radial(a+1.57f)*.0065f;
                Color leaf=Tint(new("789443"),.9f);
                m.Leaf(foot+w,foot-w,stalk,Up,Tint(leaf,.48f),leaf);
                m.Leaf(foot*.35f-w,foot*.35f+w,foot+Up*.089f,Up,leaf,Tint(leaf,1.3f));
                Color petal=new("f5edce"),centre=new("e8ac36");
                for(int j=0;j<6;j++){
                    var d=Radial(a+Tau*j/6);
                    var width=d.Cross(Up)*.024f;
                    var tip=stalk+d*.059f+Up*.014f;
                    m.Leaf(tip+width,tip-width,stalk-Up*.004f,Up,petal,centre);
                }
            }
        }else{
            for(int i=0;i<7;i++){
                var foot=Radial(i*2.399963f)*(.037f*i)-Up*.006f;
                var hue=Tint(new("6a8845"),.71f+.43f*random.NextSingle());
                for(int j=0;j<4;j++){
                    var dir=Radial(j*1.57f+i*.67f);
                    var p=foot+dir*.016f;
                    var width=dir.Cross(Up)*(.009f+.012f*random.NextSingle());
                    float h=.093f+.157f*random.NextSingle();
                    var tip=p+(Up+dir*.42f)*h;
                    m.Leaf(p+width,p-width,tip,(Up+dir*.48f).Normalized(),Tint(hue,.62f),Tint(hue,1.33f));
                }
            }
        }
        return m;
    }

    int density=-1;
    internal int DrawnGrass => sectors.Sum(s=>s.Batch.VisibleInstanceCount);
    internal void Density(int level)
    {
        if (level==density) return;
        density=level;
        int range=level switch {0=>26,1=>40,2=>52,_=>68};
        foreach (var sector in sectors)
        {
            sector.Rate=level switch {0=>11,1=>37,2=>71,_=>100};
            sector.Node.VisibilityRangeEnd=range+10;
            sector.Update(mask,shown);
        }
        foreach (var m in meadowFinishes) m.SetShaderParameter("reach",(float)range);
    }

    readonly List<ShaderMaterial> meadowFinishes=[];
    void MeadowLayer(uint seed,bool flowers)
    {
        var material=Finish(Meadow);
        material.SetShaderParameter("petals",flowers);
        climates.Add(material);meadowFinishes.Add(material);
        var mesh=GrassClump(new Random(unchecked((int)seed)),flowers).Bake(material);
        for(int z0=-Border;z0<Border;z0+=Patch)for(int x0=-Border;x0<Border;x0+=Patch){
            var mm=new MultiMesh{Mesh=mesh,TransformFormat=MultiMesh.TransformFormatEnum.Transform3D};
            var sector=new Sector{Batch=mm};
            // Independent deterministic passes share one draw batch per sector.
            uint baseSeed=seed;
            for(int band=0;band<(flowers?2:5);band++){
            seed=baseSeed+(uint)(band*733);
            for(int z=z0;z<z0+Patch;z++)for(int x=x0;x<x0+Patch;x++){
                float drift=Noise(x*.21f,z*.21f,seed+7);
                float habitat=Noise(x*.089f,z*.089f,seed+1);
                float chance=flowers?Ramp(.47f,.78f,drift*.61f+habitat*.39f)*.64f
                    :.23f+.71f*Ramp(.21f,.66f,habitat*.43f+drift*.57f);
                if(Hash(x,z,seed+33)>chance)continue;
                float size=.64f+.35f*Hash(x,z,seed+19);
                float height=(.61f+.43f*drift+.67f*habitat)*size;
                if(!flowers && band>=2)height*=.81f;
                var at=new Vector3(x+Hash(x,z,seed+18),0,z+Hash(x,z,seed+6));
                var rot=new Basis(Up,Hash(x,z,seed+8)*Tau).Scaled(new(size,height,size));
                float margin=(flowers?.49f:.41f)*size;
                int left=(int)Floor(at.X-margin),right=(int)Floor(at.X+margin);
                int top=(int)Floor(at.Z-margin),bottom=(int)Floor(at.Z+margin);
                sector.Plants.Add(new(Index(left,top),Index(right,top),Index(left,bottom),
                    Index(right,bottom),new(rot,at)));
            }
            }
            seed=baseSeed;
            if(sector.Plants.Count==0){mm.Dispose();continue;}
            mm.InstanceCount=sector.Plants.Count;
            sector.Update(mask);
            sectors.Add(sector);
            sector.Node=new MultiMeshInstance3D{
                Name=(flowers?"Blüten":"Wiese")+x0+"_"+z0,Multimesh=mm,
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
    Material groundFinish=null!;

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
            2=>new Vector4(1-progress,.24f+.76f*Ramp(0,.64f,progress),.38f*late,wet),
            _=>new Vector4(0,1-.75f*progress,Max(farm.Weather=="snow"?1:0,
                (.42f+.43f*Ramp(0,.36f,progress))*(1-.88f*late)),wet)
        };
        if(climate!=colours){
            foreach(var mat in climates)mat.SetShaderParameter("climate",colours);
            climate=colours;
        }
        Array.Clear(nextMask);
        foreach(var site in valley.S.Sites){
            int channel=site.Kind=="path"?0:site.Grows?2:1;
            foreach(var p in site.Cells())nextMask[Index(p.X,p.Z)+channel]=255;
            if(site.Entrance&&site.Solid&&site.Door.Inside){
                int door=Index(site.Door.X,site.Door.Z);
                nextMask[door]=Math.Max(nextMask[door],(byte)180);
            }
        }
        bool terrainChanged=garden.Mesh==null||shown!=valley.S.Terrain;
        if(terrainChanged){
            garden.Mesh=Garden(valley).Bake(groundFinish);
            shown=valley.S.Terrain;
        }
        if(!terrainChanged&&mask.AsSpan().SequenceEqual(nextMask))return;
        foreach(var sector in sectors){
            if(terrainChanged){sector.Update(nextMask,shown);continue;}
            foreach(var plant in sector.Plants){
                if(plant.Visible(mask)==plant.Visible(nextMask))continue;
                sector.Update(nextMask,shown);
                break;
            }
        }
        nextMask.CopyTo(mask,0);
        using var img=Image.CreateFromData(MaskWidth,MaskWidth,false,Image.Format.Rgb8,mask);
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

    void Batch(string label,Geometry geometry,List<Transform3D> transforms,Material material,bool shadows)
    {
        if(transforms.Count==0)return;
        var mesh=geometry.Bake(material);
        // Keep culling local even when a ring of trees surrounds the camera.
        var sectors=new Dictionary<Vector2I,List<Transform3D>>();
        foreach(var t in transforms){
            var cell=new Vector2I((int)Floor(t.Origin.X/44),(int)Floor(t.Origin.Z/44));
            if(!sectors.TryGetValue(cell,out var list))sectors[cell]=list=[];
            list.Add(t);
        }
        foreach(var (cell,instances) in sectors){
            var group=new MultiMesh {
                TransformFormat=MultiMesh.TransformFormatEnum.Transform3D,
                Mesh=mesh, InstanceCount=instances.Count
            };
            for(int i=0;i<instances.Count;i++)group.SetInstanceTransform(i,instances[i]);
            AddChild(new MultiMeshInstance3D {
                Name=label+cell.X+"_"+cell.Y, Multimesh=group,
                CastShadow=shadows ? GeometryInstance3D.ShadowCastingSetting.On : GeometryInstance3D.ShadowCastingSetting.Off
            });
        }
    }

    public void Build(uint seed)
    {
        foreach(Node old in GetChildren()) { RemoveChild(old); old.QueueFree(); }
        var rng=new Random(unchecked((int)seed));
        var fibres=Turf(seed);
        sectors.Clear();
        climates.Clear();
        climate=default;
        Array.Clear(mask);
        var wind=Finish(Wind,fibres);
        var leafWind=Finish(Wind,fibres);
        leafWind.SetShaderParameter("foliage",true);
        var pineWind=Finish(Wind,fibres);
        pineWind.SetShaderParameter("foliage",true);
        pineWind.SetShaderParameter("evergreen",true);
        var soil=Finish(Grass,fibres);groundFinish=soil;AddChild(garden);
        using var empty=Image.CreateFromData(MaskWidth,MaskWidth,false,Image.Format.Rgb8,mask);
        cover=ImageTexture.CreateFromImage(empty);
        soil.SetShaderParameter("cover",cover);
        climates.AddRange([wind,leafWind,pineWind,soil]);
        var shade=new List<(Vector3 centre,float radius)>();
        List<Transform3D>[] trees=[[],[],[],[],[]];
        List<Transform3D> shrubs=[], flowers=[], reeds=[];
        float Range(float low,float high) => low+rng.NextSingle()*(high-low);
        Transform3D Place(Vector3 centre,float width,float height) =>
            new(new Basis(Up,Range(0,Tau)).Scaled(new(width,height,width)),centre);
        // Keep the southern sight line open when zooming between plots.
        for(int i=0;i<720;i++) {
            float x=Range(-117,117),z=Range(-120,115);
            float edge=Max(Abs(x),Abs(z));
            if(LotMargin(x,z,seed)<4||edge<40||z>32 && Abs(x)<32 && z<69)continue;
            if(Noise(x*.043f,z*.043f,seed+21)<.32f)continue;
            float y=Height(x,z,seed);
            if(y<-.03f)continue;
            bool distant=edge>73;
            if(!distant&&shade.Exists(c=> (c.centre.X-x)*(c.centre.X-x)+(c.centre.Z-z)*(c.centre.Z-z)<21))continue;
            bool pine=rng.NextSingle()<(edge>55?.57f:.21f);
            float size=Range(.65f,1.28f)*(distant?1.11f:1);
            int type=distant?(pine?4:3):(pine?2:rng.Next(2));
            Vector3 at=new(x,y,z);
            trees[type].Add(Place(at,size,size*Range(.81f,1.23f)));
            if(edge<110)shade.Add((at,(pine?2.3f:3.74f)*size));
        }
        Batch("Buchen",Broadleaf(rng,new("577633"),false),trees[0],leafWind,true);
        Batch("Ahorn",Broadleaf(rng,new("779133"),false),trees[1],leafWind,true);
        Batch("Fichten",Spruce(rng,false),trees[2],pineWind,true);
        Batch("Laubwald",Broadleaf(rng,new("526d37"),true),trees[3],leafWind,false);
        Batch("Nadelwald",Spruce(rng,true),trees[4],pineWind,false);
        for(int i=0;i<290;i++) {
            float x=Range(-54,54),z=Range(-59,51);
            if(LotMargin(x,z,seed)<2||Max(Abs(x),Abs(z))<38)continue;
            float y=Height(x,z,seed);
            if(y<-.23f)continue;
            var at=new Vector3(x,y,z);
            float size=Range(.35f,1.2f);
            shrubs.Add(Place(at,size,size*Range(.54f,1.12f)));
            shade.Add((at,size*1.5f));
        }
        var bush=new Geometry();
        for(int i=0;i<3;i++)Crown(bush,rng,Radial(2.07f*i)*.42f+Up*.31f,new(.7f,.76f,.7f),new("637f3d"),true);
        Batch("Gebüsch",bush,shrubs,leafWind,true);
        for(int i=0;i<2700;i++) {
            float x=Range(-26,61),z=Range(-73,-37.4f);
            float h=Height(x,z,seed);
            if(h>-.23f||h<-.91f||Noise(x*.27f,z*.27f,seed+19)<.46f)continue;
            reeds.Add(Place(new(x,h-.16f,z),Range(.65f,1.3f),Range(.72f,1.42f)));
        }
        Batch("Schilf",Verge(rng,true),reeds,wind,false);
        for(int i=0;i<650;i++) {
            float x=Range(-43,43),z=Range(-43,43);
            float edge=Max(Abs(x),Abs(z));
            if(edge>=38.3f && LotMargin(x,z,seed)>1 && Height(x,z,seed)>=0){
                flowers.Add(Place(new(x,Height(x,z,seed)-.05f,z),1,Range(.66f,1.26f)));
            }
        }
        MeadowLayer(seed+43,false);
        MeadowLayer(seed+102,true);
        Batch("Blumen",Verge(rng,false),flowers,wind,false);
        // The extra relief is purely visual and stays off the floodplain.
        var stoneGroups=new List<Transform3D>();
        for(int k=0;k<1100;k++){
            float x=Range(-24,57),z=Range(-78,-38.9f);
            float y=Height(x,z,seed);
            float slope=Abs(y-Height(x,z+1,seed));
            bool steep=slope>.55f && y>-.1f;
            if(LotMargin(x,z,seed)<3)continue;
            if(!steep && (y<-.74f || y>.06f))continue;
            if(Noise(x*.19f,z*.19f,seed+57)<.58f)continue;
            float baseSize=steep?Range(.63f,1.44f):Range(.17f,.61f);
            for(int j=0;j<3;j++){
                float sx=x+Range(-.7f,.7f)*baseSize,sz=z+Range(-.52f,.52f)*baseSize;
                float size=baseSize*(1-.28f*j);
                var contact=new Vector3(sx,Height(sx,sz,seed)-.19f*size,sz);
                stoneGroups.Add(Place(contact,size,size*Range(.66f,1.39f)));
                shade.Add((contact,size*1.12f));
            }
        }
        Batch("Ufersteine",Outcrop(rng),stoneGroups,Finish(Rock,fibres),true);
        AddChild(new MeshInstance3D {
            Name="Auenboden", Mesh=Ground(seed,shade).Bake(soil),
            CastShadow=GeometryInstance3D.ShadowCastingSetting.Off
        });
        var lakeMaterial=Finish(Ripple,fibres);
        lakeMaterial.SetShaderParameter("riverbank",Shore(seed,shade));
        AddChild(new MeshInstance3D {
            Name="See", Mesh=Water(seed).Bake(lakeMaterial),
            CastShadow=GeometryInstance3D.ShadowCastingSetting.Off
        });
    }
}
