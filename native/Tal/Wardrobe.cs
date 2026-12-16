using Godot;
namespace Tal;

public partial class Person
{
    // Static meshes only. Every pose, carried object and tool remains independent.
    static readonly Dictionary<(bool,int),Dictionary<string,ArrayMesh>> clothes=[];
    static readonly Dictionary<string,ArrayMesh> sharedTools=[];
    static Material? wool;
    int residue=-1;
    ShaderMaterial? overalls;
    internal int Marks=>residue;
    void Stain(int amount)
    {
        if(residue==amount)return;
        residue=amount;
        if(overalls==null){
            if(amount==0)return;
            // Keep the scans and meshes shared. Only workers who touch
            // soil need an individual material parameter.
            overalls=(ShaderMaterial)fabric.Duplicate();
            ((MeshInstance3D)shirt).MaterialOverride=overalls;
            foreach(var pair in sides)
                foreach(var part in new[]{pair.Boot,pair.Shin,pair.Thigh,pair.Arm})
                    ((MeshInstance3D)part).MaterialOverride=overalls;
            foreach(var cuff in cuffs)cuff.MaterialOverride=overalls;
        }
        overalls.SetShaderParameter("soil_load",amount*.01f);
    }
    Dictionary<string,ArrayMesh> outfit=null!;
    bool weatherproof;

    // A material index in vertex alpha keeps one surface per articulated
    // body part. Local coordinates hold the weave still when the arms swing.
    enum Finish { Plain, Cotton, Denim, Hide, Rubber, Wax, Enamel, CopperAlloy, Steelwork, Skin, Hair, Eye, Willow, Wood }
    sealed partial class Skin
    {
        // A continuous double-thickness strap. The normal turns around the
        // shoulder, from the front buckle to the diagonally braced back.
        public void Strap(string color,float sign){
            Vector3[] spine=[new(94,352,126),new(101,395,116),new(113,439,95),
                new(117,463,69),new(120,481,26),new(119,480,-25),new(114,463,-73),
                new(97,428,-98),new(48,313,-125),new(12,129,-108)];
            const int steps=12;
            int first=coords.Count;
            var c=Paint(color);
            for(int j=0;j<spine.Length;j++){
                var centre=spine[j] with{X=spine[j].X*sign};
                var tangent=spine[Math.Min(j+1,spine.Length-1)]-spine[Math.Max(j-1,0)];
                tangent.X*=sign;tangent=tangent.Normalized();
                var outwards=Vector3.Right.Cross(tangent).Normalized();
                var horizontal=tangent.Cross(outwards);
                for(int i=0;i<steps;i++){
                    float a=MathF.Tau*i/steps;
                    float x=MathF.Sin(a),z=MathF.Cos(a);
                    var position=centre+horizontal*(21*x)+outwards*(8*z);
                    var shade=MathF.Abs(x)>.84f&&z>0?Paint(Thread):c;
                    coords.Add(position*.001f);colors.Add(shade);
                    normals.Add((horizontal*x*8+outwards*z*21).Normalized());
                    if(j==0)continue;
                    int k=first+(j-1)*steps+i,m=k+(i==steps-1?1-steps:1);
                    indices.AddRange([k,k+steps,m,m,k+steps,m+steps]);
                }
            }
        }
        public Finish Surface=Finish.Plain;
        Color Paint(string code){
            var kind=code switch {
                Copper or "d2a158" or "8d602b" or "966130" or "b38853"=>Finish.CopperAlloy,
                Steel or "34534d" or "6f8980" or "95aaa1" or "55595a" or "c4cbc6" or "9faeb0" or "898e8e"=>Finish.Steelwork,
                "118678" or "153e39" or "28766b" or "3c5653" or "1a6466"=>Finish.Enamel,
                "ac7048" or "ce906e" or "864f38" or "e0ac85" or "aa6f57"=>Finish.Skin,
                "362519" or "9a6840" or "281f1b" or "5d3c27"=>Finish.Hair,
                "393229" or "e8dace" or "506150" or "67472f" or "272524" or "fff8eb"=>Finish.Eye,
                Leather or "ac7949" or "955d37" or "935e39" or "bd8e66" or "b88550" or "b47f50" or "a77548" or "996142" or "553b2b"=>Finish.Hide,
                Sole or "282c29"=>Finish.Rubber,
                "605247" or "354958" or "84725b" or "567084"=>Finish.Denim,
                "d6a039" or "37736a" or "446675" or "b76439" or "2b474c"=>Finish.Wax,
                Thread or "234452" or "19786f" or "437589" or "df6243" or "246561" or
                    "ba7538" or "655378" or "53604b" or "884542"=>Finish.Cotton,
                _=>Surface
            };
            return new Color(new Color(code),(int)kind/255f);
        }
    }

    static ShaderMaterial Tailoring(){
        var cloth=new ShaderMaterial{ResourceName="Arbeitskleidung und Geräte",Shader=new Shader{Code="""
        shader_type spatial;
        render_mode diffuse_burley, specular_schlick_ggx;
        global uniform vec4 bp_weather;
        global uniform vec4 bp_air;
            global uniform vec4 bp_wind;
            uniform float soil_load=0.;
            uniform sampler2D earth_colour : repeat_enable,filter_linear_mipmap;
        uniform sampler2D denim_colour : repeat_enable,filter_linear_mipmap_anisotropic;
        uniform sampler2D denim_normal : repeat_enable,filter_linear_mipmap_anisotropic;
        uniform sampler2D denim_rough : repeat_enable,filter_linear_mipmap;
        uniform sampler2D wood_colour : repeat_enable,filter_linear_mipmap_anisotropic;
        uniform sampler2D wood_normal : repeat_enable,filter_linear_mipmap;
        uniform sampler2D wood_rough : repeat_enable,filter_linear_mipmap;
        uniform sampler2D cotton_colour : repeat_enable,filter_linear_mipmap;
        uniform sampler2D cotton_normal : repeat_enable,filter_linear_mipmap;
        uniform sampler2D cotton_rough : repeat_enable,filter_linear_mipmap;
        uniform sampler2D steel_colour : repeat_enable,filter_linear_mipmap;
        uniform sampler2D steel_normal : repeat_enable,filter_linear_mipmap;
        uniform sampler2D steel_rough : repeat_enable,filter_linear_mipmap;
        """+SurfaceSet.Detail+"""
        varying vec3 local;
        varying float grade;
        void vertex(){
            local=VERTEX;
            grade=round(COLOR.a*255.);
                if(grade==11.&&VERTEX.z>.081&&COLOR.g<.57){
                    // Iris motion precedes the broader turns of the neck.
                    float g=bp_wind.w;
                    VERTEX.x+=.00134*clamp(3.1*sin(g*1.14+.7*sin(.73*g)),-1.,1.);
                    VERTEX.y+=.00049*sin(g*.71);
                }
        }
        void fragment(){
            vec3 ink=COLOR.rgb;
            float top=clamp(dot(NORMAL,VIEW_MATRIX[1].xyz),0.,1.);
            float drops=bp_weather.y*(.23+.77*top);
            float rim=1.-clamp(dot(NORMAL,VIEW),0.,1.);
            float close=1.-smoothstep(4.,14.,length(VERTEX));
            float micro=detail_weight(length(VERTEX));
            vec2 uv=vec2(dot(local,vec3(.817,.067,.577)),local.y);
            float rough=.78,metal=0.,coat=.15;
            float scatter=0.;
            int type=int(grade+.5);
            float blur=max(length(dFdx(uv)),length(dFdy(uv)));
            float fine=1.-smoothstep(.0012,.0048,blur);
            float texture_grain=sin(dot(uv,vec2(736.,37.)))*sin(dot(uv,vec2(71.,683.)));
            if(type==1||type==2||type==5){
                float weave=sin(dot(uv,vec2(543.,type==1?17.:614.)));
                float tuck=cos(137.*uv.y+2.42*sin(uv.x*37.)+1.63*sin(uv.y*57.+uv.x*34.));
                float lint=(.055*weave+.023*texture_grain)*fine;
                float bends=tuck*smoothstep(-.37,.82,sin(uv.x*61.+uv.y*93.));
                ink*=1.+lint+.042*close*bends;
                ink*=1.-(type==5?.084:.26)*drops;
                ink+=vec3(.064,.061,.057)*rim*rim*(1.-drops);
                rough=(type==5?.54:.861)+lint-(type==5?.31:.11)*drops;
                coat=type==5?.23+.21*drops:.127;
                NORMAL=normalize(NORMAL+VIEW_MATRIX[1].xyz*(lint+.068*bends*close));
                if(micro>.01){
                    vec2 weave_uv=uv*1.35+vec2(.11*local.z,.009*bends*close);
                    vec3 fibre=type==1?texture(cotton_colour,weave_uv*3.1).rgb*.642:texture(denim_colour,weave_uv).rgb;
                    float yarn=(dot(fibre,vec3(.29,.57,.14))-.421)*micro;
                    ink*=1.+clamp(yarn*(type==2?1.17:.66),-.26,.22);
                    rough=clamp(rough+.14*micro*((type==1?texture(cotton_rough,weave_uv*3.1).r:texture(denim_rough,weave_uv).r)-.65),.23,.99);
                    NORMAL=surface_normal(VERTEX,NORMAL,weave_uv,(type==1?texture(cotton_normal,weave_uv*3.1).rg:texture(denim_normal,weave_uv).rg)*2.-1.,micro*(type==5?.16:.47));
                }
                scatter=.038;
            }else if(type==3||type==4){
                float seam=sin(125.*uv.y+sin(41.*uv.x)+.31*texture_grain);
                float clay=1.-smoothstep(-.097,-.039,local.y+.008*seam);
                ink*=.97+.052*texture_grain*fine+.056*seam*close-.21*drops;
                if(type==4)ink=mix(ink,vec3(.235,.162,.109),clay*(.24+.38*bp_weather.x));
                rough=(type==3?.612:.821)-.242*drops+.061*seam*close;
                coat=.22;
            }else if(type>=6&&type<=8){
                float roll=sin(127.*local.y+.58*sin(uv.x*31.));
                float brush=texture_grain*fine;
                ink*=.98+.028*roll*close+.026*brush;
                metal=type==6?.184:type==7?.77:.668;
                rough=(type==6?.272:.383)+.037*brush+.037*roll*close-.115*drops;
                if(micro>.01){
                    vec2 steel_uv=uv*vec2(.97,1.42)+vec2(.37*local.z,.054);
                    vec3 wear=texture(steel_colour,steel_uv).rgb;
                    float amount=micro*(type==6?.32:.85);
                    ink*=1.+amount*clamp(wear.r-.24,-.19,.25);
                    rough+=amount*(texture(steel_rough,steel_uv).r-.49)*.26;
                    NORMAL=surface_normal(VERTEX,NORMAL,steel_uv,texture(steel_normal,steel_uv).rg*2.-1.,.51*amount);
                }
                coat=.43;
            }else if(type==9){
                float cheek=1.-smoothstep(.003,.043,length(vec2(abs(local.x)-.048,local.y-.063)));
                ink*=mix(vec3(1.),vec3(1.09,.92,.905),cheek);
                float socket=length(vec2(abs(local.x)-.03,local.y-.089));
                    float pore=sin(uv.x*1932.+texture_grain)*cos(uv.y*2101.);
                    float root=1.-smoothstep(.004,.028,socket);
                    float freckles=smoothstep(.72,.93,pore+texture_grain*.26)*cheek;
                    ink*=1.-.065*root+(.033*pore-.137*freckles)*fine;
                    ink*=mix(vec3(1.),vec3(1.04,.91,.89),.37*root);
                    ink*=1.-.14*smoothstep(.12,.153,local.y)*step(.047,local.z);
                ink+=vec3(.067,.029,.016)*rim*rim;
                scatter=.143;
                rough=.596+.022*texture_grain*fine-.112*drops;
                coat=.231;
            }else if(type==10){
                float lock=sin(593.*uv.x+2.31*sin(34.*local.y));
                float band=sin(318.*uv.x+.57*sin(53.*local.y));
                    ink*=.99+(.19*lock+.09*texture_grain)*fine+.1*band*close-.206*drops;
                ink+=vec3(.059,.043,.028)*rim*rim;
                coat=.21;
                rough=.47+.12*lock*fine-.12*drops;
            }else if(type==11){
                coat=.41;rough=.193;
            }else if(type==12){
                float cane=cos(339.*uv.x+3.*sin(197.*uv.y));
                ink*=1.+.11*cane*fine-.21*drops;
                rough=.762-.22*drops;
                }else if(type==13){
                    vec2 board=vec2(local.z+.819*local.x,local.y+.193*local.x)*1.41;
                    vec3 grain=texture(wood_colour,board).rgb;
                    float water=bp_air.y*(.47+.53*top);
                    ink*=mix(vec3(1.),clamp(grain/vec3(.417,.383,.341),vec3(.36),vec3(1.43)),.87*micro);
                    ink*=1.-.221*water;
                    rough=.46+.44*texture(wood_rough,board).r-.27*water;
                    NORMAL=surface_normal(VERTEX,NORMAL,board,texture(wood_normal,board).rg*2.-1.,.61*micro);
            }
            if(soil_load>.001 && micro>.001 && type>=1 && type<=5){
                    float ankle=type==4?1.:1.-smoothstep(-.075,.064,local.y);
                    float exposure=(type==3||type==4)?.94:.49;
                    float stop_y=.38*soil_load-.037;
                    vec2 at=vec2(local.x+.57*local.z,local.y+.17*local.z);
                    vec3 grit=texture(earth_colour,at*3.51+local.zz*.26).rgb;
                    float spray=texture(earth_colour,at*8.9).g;
                    float mud=smoothstep(.35,.68,(grit.r+spray)*.63+soil_load*.314);
                    float wet=mix(.78,.57,bp_air.y);
                    float zone=1.-smoothstep(stop_y-.16,stop_y+.07,local.y);
                    float mask=exposure*max(ankle,zone)*micro*clamp(soil_load*3.61,0.,1.)*(.146+mud*.79);
                    ink=mix(ink,grit*wet,mask);
                    rough=mix(rough,.81-.46*bp_air.y,mask);
                }
                ALBEDO=OUTPUT_IS_SRGB?ink:pow(max(ink,vec3(0.)),vec3(2.2));
            BACKLIGHT=ALBEDO*vec3(1.,.616,.483)*scatter;
            ROUGHNESS=rough;
            METALLIC=metal;
            SPECULAR=coat;
        }
        """}};
        Haven.Get("Textil","Kleidung").Bind(cloth,"denim");
        Haven.Get("Textil").Bind(cloth,"cotton");
        Haven.Bind(Haven.Id("Holz"),cloth,"wood");
        cloth.SetShaderParameter("earth_colour",Haven.Get("Erde").Colour);
        Haven.Get("Metall").Bind(cloth,"steel");
        return cloth;
    }

    void Assemble(bool male,int variant)
    {
        fabric=wool??=Tailoring();
        overalls=null;residue=-1;
        int identity=variant%60;
        if(!clothes.TryGetValue((male,identity),out var chosen)){
            clothes[(male,identity)]=chosen=Tailor(male,identity,width,fabric);
        }
        if(sharedTools.Count==0)MakeTools(fabric);
        outfit=chosen;
        MeshInstance3D Attach(string label,ArrayMesh? mesh=null,Node? parent=null){
            var n=new MeshInstance3D{Name=label,Mesh=mesh??outfit.GetValueOrDefault(label)??sharedTools[label]};
            (parent??this).AddChild(n);return n;
        }
        hips=Attach("Gürtel");
        shirt=Attach("Arbeitshemd");
        head=Attach("Kopf");
        lids=Attach("Augenlider",parent:head);lids.Visible=false;
        for(int i=0;i<2;i++){
            var side=sides[i];
            side.Thigh=Attach("Oberschenkel"+i);side.Shin=Attach("Unterschenkel"+i);
            side.Boot=Attach("Stiefel"+i);side.Sleeve=Attach("Ärmel"+i);side.Arm=Attach("Handschuh"+i);
        }
        for(int i=0;i<2;i++){
            cuffs[i]=Attach("Regenbund"+i,outfit["Manschette"],sides[i].Arm);
            cuffs[i].Visible=false;
        }
        weatherproof=false;
        packet=Attach("Saattüte");seedling=Attach("Jungbaum");pickedFruit=Attach("Pflückapfel");
        hoe=Attach("Hacke");mallet=Attach("Holzhammer");can=Attach("Gießkanne");
        level=WaterSurface();
        waterMesh=sharedTools["Wasser"];grainMesh=sharedTools["Korn"];
        for(int n=0;n<drops.Length;n++)drops[n]=Attach("Streugut"+n,waterMesh);
        equipment.Clear();
        implement=new MeshInstance3D{Name="Arbeitsgerät"};
        accessory=new MeshInstance3D{Name="Zubehör"};
        AddChild(implement);AddChild(accessory);
        basket=Attach("Erntekorb");
    }

    static Dictionary<string,ArrayMesh> Tailor(bool male,int variant,float width,Material material)
    {
        var kit=new Dictionary<string,ArrayMesh>();
        void Add(string key,ArrayMesh mesh)=>kit.Add(key,mesh);
        var cloth=(variant%6) switch{0=>male?"437589":"df6243",1=>"246561",2=>"ba7538",3=>"655378",4=>"53604b",_=>"884542"};
        var skin=(variant%5) switch{1=>"ac7048",2=>"ce906e",3=>"864f38",_=>"e0ac85"};
        var hair=(variant%4) switch{1=>"362519",2=>"9a6840",3=>"281f1b",_=>"5d3c27"};
        var denim=variant%3==1?"605247":"354958";
        var stitch=variant%3==1?"84725b":"567084";
        var pelvis=new Skin();
        pelvis.Form(denim,new(-85,109,91,-8),new(-45,164,119,-16),new(20,168,120,-16),new(115,142,101));
        pelvis.Form(Leather,new(90,153,110),new(125,146,106));
        pelvis.Dot(Copper,0,108,109,28,16,5);
        pelvis.Dot("684427",0,108,112,20,11,4);
        pelvis.Rod(Copper,new(-9,108,116),new(22,108,116),2.6f);
        foreach(int s in new[]{-1,1}){
            pelvis.Form(stitch,new(78,11,6,89,s*74),new(133,11,6,89,s*74));
            pelvis.Curve(stitch,3,new(101*s,86,80),new(121*s,48,70),new(154*s,22,32));
            pelvis.Form(stitch,new(-19,46,16,-111,s*78),new(2,59,19,-111,s*78),new(72,52,15,-97,s*78));
            pelvis.Rod(Thread,new(38*s,58,-116),new(119*s,58,-114),2);
        }
        pelvis.Form(Leather,new(0,46,30,39,154),new(87,58,33,39,147));
        pelvis.Form("925530",new(48,58,35,39,147),new(90,59,33,39,147));
        pelvis.Dot(Copper,163,61,72,5,6,6);
        Add("Gürtel",pelvis.Bake(material));
        var chest=new Skin();
        float shoulder=width*1000;
        chest.Form(cloth,new(76,133,98),new(136,148,104),new(151,154,112),
            new(164,143,109),new(171,149,106),new(223,143,108),new(323,shoulder-15,126,9),
            new(386,shoulder-11,126,3),new(429,shoulder+3,101,-8),new(454,shoulder-11,91,-10),
            new(473,shoulder-38,83,-8),new(496,86,73),new(504,60,55));
        chest.Form(cloth,new(468,87,81),new(495,79,78),new(516,81,77));
        // Soft-shell work shirt with a short zip and contrasting collar.
        chest.Form("213942",new(471,83,86),new(486,87,93),new(512,80,81));
        chest.Form("5c8888",new(503,82,84),new(508,82,84));
        chest.Rod(Steel,new(0,412,122),new(0,496,94),3);
        chest.Dot("dbe4e3",0,479,102,5,9,4);
        chest.Form(denim,new(112,105,24,84),new(170,123,33,101),new(280,122,34,112),new(391,118,30,118));
        chest.Form(stitch,new(228,24,9,143),new(248,67,13,141),new(328,71,16,141));
        chest.Curve("b79866",1.9f,new(-64,314,148),new(-60,249,148),new(0,233,152),
            new(60,249,148),new(64,314,148));
        chest.Curve(stitch,4,new(-111,384,128),new(-51,384,146),new(0,384,150),new(51,384,146),new(111,384,128));
        chest.Rod(Thread,new(-65,327,145),new(65,327,145),2);
        chest.Rod("584b40",new(39,308,148),new(39,366,147),5);
        chest.Rod(Copper,new(39,357,147),new(39,367,147),5);
        chest.Rod(cloth,new(0,387,128),new(0,468,75),7);
        chest.Dot("d4bd9b",0,414,119,6,6,6);
        foreach(float side in new[]{-1f,1f}){
            chest.Strap(denim,side);
            chest.Curve(Copper,4,new(79*side,400,123),new(107*side,400,124),new(123*side,398,117));
            chest.Dot(Copper,99*side,375,132,11,11,6);
            chest.Dot(Leather,99*side,375,138,4,4,2);
        }
        // The neck overlaps both rings even in a deep crouch.
        chest.Form(skin,new(471,54,58),new(498,52,55),new(535,47,51,-3),new(553,43,46,-6));
        Add("Arbeitshemd",chest.Bake(material));
        Add("Kopf",Head(male,variant,skin,hair,cloth).Bake(material));
        var closed=new Skin();
        foreach(int s in new[]{-1,1}){
            closed.Dot(skin,30*s,0,81,14,8,9,12);
            closed.Curve(hair,1.3f,new(17*s,1,86),new(30*s,-2,91),new(43*s,2,80));
        }
        Add("Augenlider",closed.Bake(material));

        var pants=new Skin();
        pants.Form(denim,new(24,62,68),new(-44,87,96),new(-114,87,96),new(-292,69,79),
                   new(-342,72,72),new(-358,65,68),new(-383,61,67),new(-409,68,62),new(-448,62,66),new(-476,55,57),
                   new(-496,38,42),new(-506,9,10));
        pants.Form(stitch,new(-302,48,13,64),new(-334,43,17,64),
                   new(-409,49,15,54),new(-428,30,10,57));
        var calf=new Skin();
        calf.Form(denim,new(61,14,16),new(48,41,43),new(27,55,59),new(-4,62,66),
                  new(-48,59,64),new(-94,66,71,-8),
                  new(-182,60,64,-11),new(-218,64,61),new(-251,55,57),new(-322,48,53));
        calf.Form(Leather,new(-236,65,72,-4),new(-338,56,64),new(-368,62,67),new(-380,56,60),
            new(-403,60,63),new(-420,57,57),new(-451,56,61));
        calf.Form(Sole,new(-226,68,76,-4),new(-247,67,73,-4));
        calf.Form("996142",new(-232,69,77,-4),new(-239,69,76,-4));
        calf.Form("553b2b",new(-274,34,11,60),new(-351,27,13,61),new(-438,30,15,57));
        foreach(int s in new[]{-1,1}){
            var outward=Vector3.Right*s;
            pants.Trim(stitch,new(0,0,3.8f),outward,new(88*s,-50,0),new(88*s,-114,0),
                new(70*s,-292,0),new(73*s,-342,0),new(66*s,-358,0),new(62*s,-383,0));
            pants.Trim("8c8469",new(2,0,0),Front,new(38*s,-333,75),new(42*s,-400,65),
                new(38*s,-421,64));
            calf.Trim("975d42",new(0,0,4),outward,new(65*s,-246,0),new(57*s,-338,0),
                new(63*s,-368,0),new(57*s,-380,0),new(61*s,-403,0));
            for(int i=0;i<4;i++){
                int y=-304-30*i;
                calf.Dot(Copper,s*27,y,65,5,6,5);
                calf.Curve("b38350",2.4f,new(s*27,y,68),new(0,y-14,77),new(-s*27,y-30,68));
            }
        }
        var boot=new Skin{Surface=Finish.Hide};
        boot.Form(Leather,new(-73,56,136,59),new(-46,62,134,60),new(-12,57,115,48),new(17,52,74,10),new(48,51,58));
        boot.Form(Sole,new(-91,58,137,61),new(-65,64,141,61));
        boot.Form("a17a4f",new(-65,63,140,61),new(-60,63,140,61));
        boot.Form("513b2c",new(-59,56,53,144),new(-34,55,51,144),new(-28,46,44,138),new(-17,41,38,129));
        boot.Curve("a97048",2.3f,new(-48,-34,141),new(-30,-18,129),new(0,-11,126),
            new(30,-18,129),new(48,-34,141));
        boot.Form(Sole,new(-91,58,51,-25),new(-67,57,50,-25));
        for(int i=0;i<8;i++){
            float z=-35+i*28;
            float radius=61*MathF.Sqrt(1-Mathf.Pow((z-61)/142,2));
            boot.Rod("4b433a",new(-radius,-83,z),new(radius,-83,z),6.9f);
        }
        foreach(int s in new[]{-1,1}){
            boot.Trim("c0986e",new(0,1.54f,0),new(s,0,0),
                new(s*48,-53,-31),new(s*61,-53,7),new(s*63,-53,63),
                new(s*59,-53,105),new(s*46,-53,151),new(s*32,-53,175));
        }
        var upper=new Skin();
        upper.Form(cloth,new(37,18,28),new(31,35,48),new(13,54,60),new(-24,63,70),new(-82,60,65),
                   new(-131,52,57),new(-150,59,62),new(-161,55,57),new(-180,58,63),new(-209,51,52));
        upper.Form(skin,new(-194,44,46),new(-264,43,44),new(-317,39,41),new(-338,30,31));
        upper.Form("ccb28a",new(-175,58,64),new(-184,61,66),new(-201,56,60),new(-219,54,58));
        upper.Form("947550",new(-199,57,61),new(-204,57,61));
        var jeans=pants.Bake(material);var shins=calf.Bake(material);var boots=boot.Bake(material);
        var sleeves=upper.Bake(material);
        for(int i=0;i<2;i++){

            Add("Oberschenkel"+i,jeans);Add("Unterschenkel"+i,shins);
            Add("Stiefel"+i,boots);Add("Ärmel"+i,sleeves);Add("Handschuh"+i,Glove(skin,i,false,material));
            Add("Griff"+i,Glove(skin,i,true,material));
        }

        Oilskin(kit,material,width,variant);
        return kit;
    }

    static void MakeTools(Material material)
    {
        void Add(string key,ArrayMesh mesh)=>sharedTools.Add(key,mesh);
        var paper=new Skin();
        paper.Form("d8b381",new(-43,44,17),new(45,53,20),new(82,51,13));
        paper.Form("52754d",new(59,54,18),new(74,54,16));
        paper.Dot("48764a",-9,11,19,20,25,6);
        paper.Dot("89a659",13,25,19,13,18,6);
        Add("Saattüte",paper.Bake(material));
        var sapling=new Skin();
        sapling.Form("694629",new(0,54,49),new(47,79,73),new(107,83,80),new(127,55,50),new(136,26,22));
        sapling.Form("ad874a",new(2,57,51),new(48,83,77),new(94,87,83),new(101,83,79));
        sapling.Form("775029",new(95,89,85),new(103,88,84));
        sapling.Curve("6a472d",10,new(0,115,0),new(-5,300,0),new(14,490,5),new(7,632,5));
        for(int j=0;j<7;j++){
            float s=j%2==0?1:-1;
            var fork=new Vector3(j<3?0:8,292+j*40,2);
            var tip=fork+new Vector3(s*(130-13*j),94-j*8,j%3*36-18);
            sapling.Rod("736137",fork,tip,6,2.4f);
            for(int k=0;k<4;k++){
                var leaf=fork.Lerp(tip,.46f+.177f*k);
                float d=s*(k%2==0?1:-1);
                sapling.Form(k%2==0?"669136":"89ad44",
                    new(leaf.Y,1,1,leaf.Z,leaf.X),
                    new(leaf.Y+18,24,17,leaf.Z+d*12,leaf.X+d*25),
                    new(leaf.Y+35,17,9,leaf.Z+d*17,leaf.X+d*39),
                    new(leaf.Y+43,1,1,leaf.Z+d*21,leaf.X+d*56));
            }
        }
        Add("Jungbaum",sapling.Bake(material));
        var picked=new Skin();
        picked.Apple(0,0,0,0);
        Add("Pflückapfel",picked.Bake(material));
        var tool=new Skin();
        tool.Form("9faeb0",new(0,19,19),new(1145,16,16));
        tool.Form("1a6466",new(782,19,19),new(1126,21,21));
        tool.Form("ec954c",new(1119,22,22),new(1150,20,20));
        tool.Form(Steel,new(0,28,26),new(88,22,22));
        tool.Form("55595a",new(-54,112,8,-38),new(0,108,14,-24),new(46,45,20));
        tool.Form("c4cbc6",new(-60,113,6,-38),new(-48,113,8,-38));
        Add("Hacke",tool.Bake(material));
        var hammer=new Skin();
        hammer.Form("a67344",new(-106,18,19),new(227,15,19));
        hammer.Rod(Steel,new(0,209,-59),new(0,209,71),29);
        hammer.Rod("898e8e",new(0,209,61),new(0,209,76),33);
        Add("Holzhammer",hammer.Bake(material));

        var jug=new Skin();
        jug.Hollow("118678",new(-145,116,143),new(-122,131,152),new(112,130,148),new(134,117,131),
            new(134,111,125),new(111,124,142),new(-113,124,146),new(-134,111,133));
        jug.Form("153e39",new(-146,116,141),new(-129,113,132));
        foreach(int y in new[]{-131,81,129})jug.Hollow("95aaa1",new(y,134,154),new(y+7,134,154),new(y+7,113,129));
        jug.Rod("28766b",new(0,-89,110),new(0,109,451),44,17);
        jug.ShowerHead();
        for(int s=-1;s<=1;s+=2){
            for(int j=0;j<=6;j++){
                float h=-107+j*26;
                float x=(130.7f-.004f*h)*s;
                jug.Rod("95aaa1",new(x,h,-9),new(x,h,j%2==0?25:9),1.6f);
            }
            jug.Dot(Copper,131*s,91,7,5,11,11);
            jug.Dot("95aaa1",134*s,91,7,3,7,7);
        }
        jug.Rod("95aaa1",new(0,96,124),new(0,52,332),4.6f);
        jug.Curve("3c5653",13,new(-113,90,7),new(-110,186,7),new(-66,230,7),new(66,230,7),
            new(110,186,7),new(113,90,7));
        jug.Curve("3c5653",12,new(0,-32,-132),new(0,28,-236),new(0,147,-209),new(0,163,-110));
        Add("Gießkanne",jug.Bake(material));
        var water=new Skin();
        for(int i=-2;i<=2;i++)water.Dot("a7dbdf",i*14,i%2*28,(i*i%3)*15,7,19,7,6);
        Add("Wasser",water.Bake(material));
        var grains=new Skin();
        for(int i=-2;i<=2;i++)grains.Dot(i%2==0?"eab550":"ffc974",i*12,i%2*13,(i*i%3)*13,5,6,5,5);
        Add("Korn",grains.Bake(material));
        var weave=new Skin{Surface=Finish.Willow};
        weave.Hollow("9c6935",new(-139,171,113),new(26,228,153),
                     new(32,218,148),new(-47,184,114));
        weave.Form("84613e",new(-139,171,113),new(-45,200,133));
        for(int i=0;i<=7;i++){
            float y=-138+i*23,x=176+i*8,d=117+i*6;
            weave.Hollow(i%2==0?"cb984e":"dab46b",new(y,x,d),new(y+13,x+3,d+2));
        }
        for(int i=0;i<18;i++){
            float a=MathF.Tau*i/18;
            weave.Rod("b58141",new(174*MathF.Sin(a),-139,117*MathF.Cos(a)),new(235*MathF.Sin(a),38,161*MathF.Cos(a)),6);
        }
        weave.Hollow("925b32",new(23,236,164),new(36,240,167),new(44,228,157),
                     new(42,214,145),new(23,218,145));
        Add("Erntekorb",weave.Bake(material));
    }
}
