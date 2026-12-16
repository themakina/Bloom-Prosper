using Godot;
using System;
using System.Collections.Generic;
using V = Godot.Vector3;
using static System.MathF;

namespace Tal;

/// <summary>Visualisation only. The farm supplies the living tree and the count of saleable fruit.</summary>
public static partial class OrchardTree
{
    static readonly V Up=V.Up;
    const float Golden=2.39996323f;
    static V Radial(float a)=>new(Cos(a),0,Sin(a));
    static Color Light(Color c,float k,float wind=0)=>new(c.R*k,c.G*k,c.B*k,wind);
    static readonly Dictionary<(int kind,bool wild),Tree> Models=[];
    static readonly Dictionary<(int season,int rings,int fruit),ShaderMaterial> Materials=[];
    static readonly Dictionary<string,ArrayMesh> skins=[];
    sealed record Tree(ArrayMesh Wood, ArrayMesh Leaves, ArrayMesh Bloom, ArrayMesh Cut, V[] Stems);

    public static Node3D Model(int variant,int age,int apples,int season,bool wild)=>Model(variant,age,apples,season,wild,null);
    public static Node3D Model(int variant,int age,int apples,int season,bool wild,OrchardSpec? orchard,int rings=0,int cut=-1)
    {
        int kind=(variant%5+5)%5;
        int stage=Math.Clamp(age,0,3);
        int count=Math.Clamp(apples,0,6);
        season=Math.Clamp(season,0,3);
        if(!Models.TryGetValue((kind,wild),out var tree))
            Models[(kind,wild)]=tree=new Nursery(kind,wild).Grow();
        var result=new Node3D { Name=wild?"Laubbaum":"Apfelbaum" };
        // Young trees are narrow while growing towards the light.
        float spread=stage switch{0=>.154f,1=>.365f,2=>.68f,_=>1};
        float height=stage switch{0=>.258f,1=>.49f,2=>.74f,_=>1};
        spread*=(float)(orchard?.Crown??1);
        bool healing=cut is >=0 and <6;
        float renewal=healing?cut/6f:1;
        spread*=.71f+.29f*renewal;
        height*=.78f+.22f*renewal;
        var shape=new V(spread,height,spread);
        void Surface(string name,ArrayMesh mesh,int tint) => result.AddChild(new MeshInstance3D {
            Name=name, Mesh=mesh, MaterialOverride=Material(tint,tint==-1?rings:0,count), Scale=shape, ExtraCullMargin=.13f
        });
        Surface("Äste",tree.Wood,-1);
        if(healing)Surface("Schnittstellen",tree.Cut,-4);
        if(season!=3) Surface("Laub",tree.Leaves,season);
        if(season==0 && !wild && stage>=2 && count==0) Surface("Blüte",tree.Bloom,-2);
        if(count>0) {
            string hue=orchard?.Color??"c01c19";
            if(!skins.TryGetValue(hue,out var apple))skins.Add(hue,apple=Fruit(hue));
            // The compatibility renderer packs instance colour and custom
            // data together. Without a colour of its own the fruit turns black.
            var bunch=new MultiMesh {
                TransformFormat=MultiMesh.TransformFormatEnum.Transform3D, Mesh=apple, UseColors=true, UseCustomData=true, InstanceCount=count
            };
            for(int i=0;i<count;i++){
                var stem=Socket(kind,i,shape,wild);
                bunch.SetInstanceTransform(i,stem);
                bunch.SetInstanceColor(i,Colors.White);
                // Height and distance from the trunk of the bough that carries the fruit.
                bunch.SetInstanceCustomData(i,new(stem.Origin.Y/8,Wind.Noise(91,i,kind),
                    Sqrt(stem.Origin.X*stem.Origin.X+stem.Origin.Z*stem.Origin.Z)/8,0));
            }
            result.AddChild(new MultiMeshInstance3D {
                Name="Äpfel", Multimesh=bunch, MaterialOverride=Material(-3,0,count), ExtraCullMargin=.13f
            });
        }
        return result;
    }

    internal static Transform3D Socket(int kind,int i,V shape,bool wild=false)
    {
        float size=.88f+.19f*Wind.Noise(557,kind,i);
        return new(new Basis(Up,i*Golden).Scaled(V.One*size),Models[(kind,wild)].Stems[i]*shape);
    }

    static Vector4 air=new(.48f,0,0,0);
    static Shader? canopyShader;
    internal static void Breeze(Vector4 next)
    {
        air=next;
        foreach(var style in Materials.Values)style.SetShaderParameter("air",air);
    }

    static ShaderMaterial Material(int season,int rings,int fruit)
    {
        if(Materials.TryGetValue((season,rings,fruit),out var material))return material;
        material=new ShaderMaterial { Shader=canopyShader??=new Shader {
            Code=Canopy.Replace("render_mode cull_disabled, diffuse_burley;","render_mode cull_disabled, diffuse_burley;\n"+Elasticity()) } };
        WindField.Bind(material);
        TreeFinish.Bind(material);
        LeafPrint.Bind(material);
        material.SetShaderParameter("vascular",Venation.Atlas());
        material.SetShaderParameter("girth",Math.Clamp(rings,0,14)*.029f);
        material.SetShaderParameter("load_bend",fruit*.015f);
        material.SetShaderParameter("season",season);
        material.SetShaderParameter("air",air);
        Materials[(season,rings,fruit)]=material;
        return material;
    }

    // One wood, three bodies: the trunk barely gives and swings slowly, a
    // bough gives more towards its end and swings faster, a leaf follows at
    // once. All from the same table that describes the crops in the beds.
    internal static (float Trunk,float Bough,float Leaf,float TrunkPeriod,float TrunkSettle,float BoughPeriod,float Ring,float Spring) Limbs()
    {
        var wood=PlantMechanics.Of("apple");
        return (.18f*(1-wood.Stem),1.2f*(1-wood.Stem),.0717f*(.4f+wood.Leaf),wood.Period,wood.Settle,
            .45f*wood.Period,.6f+2.6f*wood.Spring,wood.Spring);
    }
    static string Elasticity()
    {
        var limbs=Limbs();
        static string N(float v)=>v.ToString("0.0#####",System.Globalization.CultureInfo.InvariantCulture);
        return $"const float trunk_give={N(limbs.Trunk)};\nconst float bough_give={N(limbs.Bough)};\n"+
            $"const float leaf_give={N(limbs.Leaf)};\nconst float trunk_period={N(limbs.TrunkPeriod)};\n"+
            $"const float trunk_settle={N(limbs.TrunkSettle)};\nconst float bough_period={N(limbs.BoughPeriod)};\n"+
            $"const float bough_ring={N(limbs.Ring)};\nconst float wood_spring={N(limbs.Spring)};\n";
    }

    const string Canopy="""
        shader_type spatial;
        render_mode cull_disabled, diffuse_burley;
        """+WindField.Code+"\n"+TreeFinish.Code+"\n"+FruitFinish.Water+"\n"+LeafPrint.Code+"""
        uniform sampler2D vascular : filter_linear_mipmap_anisotropic, repeat_disable;
        varying vec3 local_axis;
        uniform float girth;
        uniform float load_bend;
        uniform int season;
        uniform vec4 air;
        varying float coverage;
        varying float leaf_u;
        varying vec3 local;
        void vertex(){
            local_axis=NORMAL;
            if(season==-1)VERTEX+=NORMAL*girth*UV.x;
            local=VERTEX;
            vec3 tree=MODEL_MATRIX[3].xyz;
            vec3 world=(MODEL_MATRIX*vec4(VERTEX,1.)).xyz;
            bool pendant=season==-3;
            vec3 joint=pendant?tree:world;
            float level=pendant?INSTANCE_CUSTOM.r*8.:max(0.,world.y-tree.y);
            vec4 zone=surroundings(joint.xz);
            vec3 phase=phenology(tree.xz);
            leaf_u=COLOR.a;
            float anchor=clamp(level*.024,0.,.23);
            float free_end=season==-1||pendant?anchor:mix(anchor,.89,leaf_u*leaf_u);
            float turn=sin(3.35*bp_wind.w+joint.z*1.7+joint.y*4.2);
            // Trunk, boughs and leaves answer the same gust in their own
            // time. The trunk swings back slowly once the crest has passed.
            vec2 heading;
            vec3 gust;
            vec2 sway=breeze_front(joint,.54,zone.r,heading,gust);
            vec2 stem=(sway-heading*rebound(gust,trunk_period,trunk_settle)*wood_spring*gust.x*.34)*level*trunk_give;
            // A bough gives more the further it reaches from the trunk. It
            // answers a little earlier and springs back up and down faster.
            float limb=smoothstep(.35,2.4,pendant?INSTANCE_CUSTOM.b*8.:length(world.xz-tree.xz));
            limb*=limb*bough_give;
            float own=bough_period*(1.+.1*sin(dot(joint.xz,vec2(.9,.7))+joint.y*.6));
            float spring_back=rebound(vec3(gust.x,mod(gust.y+.23,gust.z),gust.z),own,own*bough_ring)*wood_spring*gust.x;
            vec2 branch=breeze(joint,.43-.33*free_end,zone.r);
            vec2 move=stem+(sway*.6-heading*spring_back*.5)*limb+branch*free_end*leaf_give;
            // Free leaf ends also tremble across the air.
            move+=vec2(-heading.y,heading.x)*turn*free_end*free_end*.011*length(branch);
            move+=vec2(.121,.081)*zone.g*free_end*(1.-smoothstep(.97,2.38,level));
            float fall=free_end*free_end*(turn*.013*length(branch)-.039*air.y-.168*air.w);
            fall+=limb*.6*spring_back;
            fall-=load_bend*smoothstep(.64,2.96,level);
            if(pendant){
                vec2 swing=branch*.134+vec2(.042,-.033)*sin(4.61*bp_wind.w+19.*INSTANCE_CUSTOM.g);
                float lever=max(0.,-local.y);
                move+=swing*lever;
                fall+=lever*dot(swing,swing)*.5;
                COLOR.rgb*=vec3(1.,.91+.18*INSTANCE_CUSTOM.g,.99);
            }
            // Fruit and branch use different bases. Apply the same motion in
            // world metres at their join, including on a young or pruned tree.
            vec3 scale2=vec3(dot(MODEL_MATRIX[0].xyz,MODEL_MATRIX[0].xyz),
                dot(MODEL_MATRIX[1].xyz,MODEL_MATRIX[1].xyz),dot(MODEL_MATRIX[2].xyz,MODEL_MATRIX[2].xyz));
            VERTEX+=transpose(mat3(MODEL_MATRIX))*vec3(move.x,fall,move.y)/max(scale2,vec3(.001));
            // Fade only obstacles between the eye and the ground target. A tree
            // under inspection remains visible. No per-tree per-frame scripts.
            vec3 eye=MAIN_CAM_INV_VIEW_MATRIX[3].xyz;
            vec3 forward=-MAIN_CAM_INV_VIEW_MATRIX[2].xyz;
            float focus=bp_focus.w;
            float selected=distance(bp_focus.xz,tree.xz);
            vec3 offset=world-eye;
            float depth=max(dot(forward,offset),0.);
            float target_gap=focus-depth;
            float sight=length(offset-depth*forward);
            float gate=smoothstep(1.7,2.4,selected)*smoothstep(1.,2.,target_gap);
            float hide=gate*(1.-smoothstep(.41+.022*depth,.56+.026*depth,sight));
            // A close branch should frame a distant work site. Measure
            // its apparent extent in the camera, so zooming or using a
            // wider screen does not push a twig across the active bed.
            // Keep its real silhouette in orthographic shadow passes.
            if(PROJECTION_MATRIX[3].w<.5&&gate>.001&&depth>.001){
                vec2 local_eye=abs(vec2(dot(offset,MAIN_CAM_INV_VIEW_MATRIX[0].xyz),
                                         dot(offset,MAIN_CAM_INV_VIEW_MATRIX[1].xyz)));
                vec2 screen=local_eye*abs(vec2(PROJECTION_MATRIX[0][0],PROJECTION_MATRIX[1][1]))/depth;
                float edge=length(screen*vec2(.987,.871));
                float near_eye=1.-smoothstep(.2,.48,depth/max(focus,.1));
                float clear=1.-smoothstep(.905,1.07,edge);
                hide=max(hide,gate*near_eye*clear);
            }
            coverage=min(1.-hide,smoothstep(.57,1.43,length(offset)));
            if(season>=0){
                float leaf_age=fract(UV.x*13.17);
                float light=smoothstep(.31,2.77,length(local.xz)+.26*local.y);
                COLOR.rgb*=mix(vec3(.48,.53,.49),vec3(1.04,1.08,.97),light);
                COLOR.rgb*=vec3(.78+.18*leaf_age,.89+.12*leaf_age,.91+.19*leaf_age);
                NORMAL.xz+=.057*(move+branch*.38)*leaf_u;
                NORMAL=normalize(NORMAL);
                // Shed whole leaves and clear foliage by twig, not by
                // alternating pixels in the middle of the sight line.
                coverage=smoothstep(.86*leaf_age,.14+.86*leaf_age,coverage);
                coverage*=smoothstep(leaf_age*.91,.09+leaf_age*.91,phase.x);
            }
            if(season==-2)coverage*=phase.z;
            if(season==0) COLOR.rgb*=vec3(1.17,1.13,1.08);
            if(season==2){
                vec3 rust=mix(vec3(.71,.22,.075),vec3(.92,.66,.145),clamp(.19+UV.x*.84,0.,1.));
                COLOR.rgb=mix(COLOR.rgb,rust*clamp(COLOR.g*1.65,.43,1.),phase.y);
            }
            COLOR.rgb*=season<0 && UV.y>1.5 ? .96 : .81;
            if(!OUTPUT_IS_SRGB) COLOR.rgb=pow(COLOR.rgb,vec3(2.2));
        }
        void fragment(){
            if(coverage<.999 && coverage<=fract(52.982*fract(dot(floor(FRAGCOORD.xy),vec2(.06711,.00584))))) discard;
            if(!FRONT_FACING) NORMAL=-NORMAL;
            vec3 ink=COLOR.rgb;
            bool fruit=season<0 && UV.y>1.5;
            float rough=fruit?.39:season<0?.84:.77;
            if(season==-1){
                vec3 grain=bark(local,normalize(local_axis),VERTEX,NORMAL,rough);
                ink*=OUTPUT_IS_SRGB?grain:grain*grain;
            }
            if(season>=0) {
                float closeup=detail_weight(length(VERTEX));
                float rim=abs(UV.y);
                vec2 leaf=vec2(.5+UV.y*.486,.013+.974*leaf_u);
                float key=floor(fract(UV.x*17.159)*4.);
                vec2 sheet=vec2(mod(key,2.),floor(.5*key));
                vec4 v=texture(vascular,(sheet+leaf)*.5);
                float teeth=.042+.035*sin(leaf_u*113.+UV.y*5.+key);
                if(rim>1.-teeth*closeup*(1.-smoothstep(.04,.19,fwidth(rim))))discard;
                float vein=max(.44*pow(max(1.-rim,0.),9.),v.r)*closeup;
                NORMAL=surface_normal(VERTEX,NORMAL,leaf,v.gb*2.-1.,(FRONT_FACING?.58:-.58)*closeup);
                float wax=0.,thickness=0.;
                if(closeup>.003)
                    leaf_tissue(vec2(UV.y,leaf_u),key,VERTEX,FRONT_FACING?1.:-1.,closeup,NORMAL,ink,wax,thickness);
                float sky=clamp(dot(NORMAL,VIEW_MATRIX[1].xyz),0.,1.);
                float sun=max(0.,dot(-NORMAL,mat3(VIEW_MATRIX)*bp_light.xyz))*bp_light.w;
                ink*=.81+.16*sky+.17*sun+.29*vein+closeup*(v.a-.5)*.24;
                // With back lighting, the edges and the thin mesophyll
                // transmit more light than the midrib. Flash is strongest
                // at the wet, rolled edge and varies with the actual eye.
                float thin=(1.-.6*vein)*(1.-.41*thickness);
                float cuticle=smoothstep(.31,.97,rim)*closeup;
                float outdoor=bp_light.w*(1.-.93*bp_weather.w);
                vec3 sheen=mat3(INV_VIEW_MATRIX)*reflect(-VIEW,NORMAL);
                float glint=pow(max(0.,dot(sheen,bp_light.xyz)),46.);
                float trace=pow(1.-clamp(abs(dot(NORMAL,VIEW)),0.,1.),3.);
                vec3 sap=ink*vec3(1.48,1.27,.68)*thin*(.24*sun+.17*trace);
                vec3 flash=vec3(1.,.876,.52)*((.123+.32*air.y)*glint+.096*cuticle*sun);
                EMISSION=(sap+(OUTPUT_IS_SRGB?flash:flash*flash))*outdoor;
                BACKLIGHT=ink*vec3(1.18,1.07,.69)*(.31+.51*sun)*thin;
                ink+=ink*.228*pow(1.-clamp(abs(dot(VIEW,NORMAL)),0.,1.),3.);
                rough=.614+.117*v.r+.57*wax;
            }
            if(fruit&&length(VERTEX)<10.){
                float spots=sin(local.x*821.+local.z*603.)*cos(local.y*953.-local.z*517.);
                float stripe=sin(93.*local.x+87.*local.z+sin(local.y*65.));
                float stem_end=smoothstep(-.129,-.045,local.y);
                ink=mix(ink,vec3(.74,.52,.179),.14*stem_end+.21*smoothstep(.89,.993,spots));
                ink*=1.+.039*stripe;
            }
            float moisture=dew_amount();
            if((fruit||season>=0)&&moisture>.015&&length(VERTEX)<8.)
                ink+=dew(local,moisture,NORMAL,VIEW,VIEW_MATRIX[1].xyz,rough)*(1.-smoothstep(4.,8.,length(VERTEX)));
            float frost=air.w*smoothstep(.72,.97,dot(NORMAL,VIEW_MATRIX[1].xyz));
            ALBEDO=mix(ink*(1.-air.y*.078),vec3(.82,.87,.94),frost*.84);
            ROUGHNESS=max(.13,rough-.16*moisture);
            SPECULAR=fruit?.39:(season<0?.12:.17);
        }
        """;

    // LOD changes only the index buffer. Leaves share their midribs and do not
    // require additional transparent cards, textures or separate scene nodes.
    sealed class Geometry
    {
        public readonly List<V> Vertices=[], Normals=[];
        readonly List<Color> colors=[];
        readonly List<Vector2> uv=[];
        readonly List<int> indices=[], far=[];
        public int Add(V p,V n,Color c,float tint=0,float edge=0)
        {
            Vertices.Add(p); Normals.Add(n); colors.Add(c); uv.Add(new(tint,edge));
            return Vertices.Count-1;
        }
        public void Face(int a,int b,int c,bool detail=false)
        {
            indices.Add(a); indices.Add(b); indices.Add(c);
            if(!detail) {far.Add(a);far.Add(b);far.Add(c);}
        }
        public void Coarse(int a,int b,int c){far.Add(a);far.Add(b);far.Add(c);}
        public void Quad(int a,int b,int c,int d){Face(a,b,c);Face(a,c,d);}
        public ArrayMesh Bake(V scale)
        {
            for(int i=0;i<Vertices.Count;i++) {
                Vertices[i]*=scale;
                Normals[i]=(Normals[i]/scale).Normalized();
            }
            using var arrays=new Godot.Collections.Array();
            arrays.Resize((int)Mesh.ArrayType.Max);
            arrays[(int)Mesh.ArrayType.Vertex]=Vertices.ToArray();
            arrays[(int)Mesh.ArrayType.Normal]=Normals.ToArray();
            arrays[(int)Mesh.ArrayType.Color]=colors.ToArray();
            arrays[(int)Mesh.ArrayType.TexUV]=uv.ToArray();
            arrays[(int)Mesh.ArrayType.Index]=indices.ToArray();
            var mesh=new ArrayMesh();
            using var lods=new Godot.Collections.Dictionary();
            if(indices.Count>far.Count && far.Count>0)lods[.011f]=far.ToArray();
            mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles,arrays,null,lods);
            return mesh;
        }
    }

    static ArrayMesh Fruit(string hue)
    {
        var m=new Geometry();
        const int sides=17;
        for(int j=0;j<=11;j++){
            float a=j*PI/11;
            for(int i=0;i<sides;i++){
                float b=i*Tau/sides;
                var dir=Radial(b);
                float r=.109f*Sin(a)*(1+.09f*Cos(a)+.045f*Sin(5*b));
                float h=.104f*Cos(a)-.143f-.021f*Pow(Cos(a),9);
                var color=new Color(hue).Lerp(new Color(hue=="c01c19"?"fe6b25":"ffcb5e"),.28f*(1+Cos(b+a)));
                var n=(dir*Sin(a)+Up*Cos(a)).Normalized();
                int v=m.Add(dir*r+Up*h,n,Light(color,1,.084f),0,2);
                if(j>0){
                    int w=i==sides-1?v-sides+1:v+1;
                    m.Quad(v-sides,w-sides,w,v);
                }
            }
        }
        Pedicel(m);
        return m.Bake(V.One);
    }
sealed class Nursery
    {
        readonly int kind;
        readonly bool wild,birch;
        readonly Random rng;
        readonly Geometry wood=new(),leaves=new(),bloom=new(),cuts=new();
        readonly V[] stems=new V[6];
        readonly Color bark,green;
        float Range(float low,float high) => low+(high-low)*rng.NextSingle();

        public Nursery(int kind,bool wild)
        {
            this.kind=kind;
            this.wild=wild;
            birch=wild&&(kind==1 || kind==4);
            rng=new Random(7319+kind*113+(wild?67:0));
            bark=birch?new("d8d0b9"):wild?new("66513f"):new("79503c");
            green=new Color(kind switch{
                0=>"638337", 1=>"678735", 2=>"4f7332", 3=>"738b39", _=>"65843d"
            });
        }

        // Connected taper sections follow a bent leader instead of a straight pole.
        void Branch(V from,V to,float r,float end,int sides=5,bool detail=false)
        {
            var axis=(to-from).Normalized();
            var tangent=axis.Cross(Abs(axis.Z)>.91f?V.Right:V.Back).Normalized();
            var bitangent=axis.Cross(tangent);
            int start=wood.Vertices.Count;
            float shading=birch && rng.NextSingle()<.21f?.64f:1;
            for(int i=0;i<sides;i++){
                float a=i*Tau/sides;
                var dir=tangent*Cos(a)+bitangent*Sin(a);
                float hue=shading*Range(.78f,1.08f);
                float ridge=1+.088f*Sin(a*5+from.Y*1.13f)+.037f*Sin(a*9+to.X);
                int v=wood.Add(from+dir*(r*ridge),dir,Light(bark,hue,from.Y*.025f),r);
                wood.Add(to+dir*(end*ridge),dir,Light(bark,hue*.95f,to.Y*.025f),end);
                int next=i==sides-1?start:v+2;
                wood.Face(v,v+1,next+1,detail);wood.Face(v,next+1,next,detail);
            }
        }

        void Petals(V at,V near)
        {
            var normal=(near+Up*.75f).Normalized();
            var side=normal.Cross(Abs(normal.Z)>.91f?V.Right:V.Back).Normalized();
            var tilt=normal.Cross(side);
            var centre=Light(new("f4b863"),1,0);
            float blush=.5f+.5f*Sin(29*at.X+12*at.Z);
            var edge=Light(new Color("fff7ec").Lerp(new("f9b9be"),blush*.68f),1,.86f);
            int mid=bloom.Add(at,normal,centre);
            for(int j=0;j<5;j++) {
                float a=j*Tau/5+blush;
                var rad=side*Cos(a)+tilt*Sin(a);
                float r=.052f+.009f*Sin(a*3+at.Y);
                var w=normal.Cross(rad)*(.48f*r);
                var p=at+rad*r+normal*(.017f+.009f*Cos(a));
                var shoulder=at.Lerp(p,.73f);
                int v=bloom.Add(shoulder-w,(normal+rad*.31f).Normalized(),edge);
                bloom.Add(shoulder+w,(normal-rad*.33f).Normalized(),edge);
                bloom.Add(p+normal*.003f,normal,edge);
                bloom.Add(at+rad*.018f+normal*.011f,normal,Light(new("ffe0d3"),.97f,.38f));
                bloom.Face(mid,v,v+3,true);bloom.Face(mid,v+3,v+1,true);
                bloom.Face(v,v+2,v+3,true);bloom.Face(v+3,v+2,v+1,true);
                bloom.Coarse(mid,v,v+1);
                int u=bloom.Add(at+rad*.009f+normal*.023f,normal,Light(new("ffce56"),1,.39f));
                bloom.Add(at+rad*.009f+normal*.024f+w*.12f,normal,centre);
                bloom.Face(mid,u,u+1,true);
            }
        }

        void Leaf(V start,V ray,V outward,Color tint,float warmth)
        {
            var lateral=ray.Cross(Up).Normalized();
            var normal=(Up*.79f+outward*.52f+lateral*Range(-.49f,.49f)).Normalized();
            float size=ray.Length();
            var width=lateral*size*(birch?.344f:.253f);
            var fold=Up*Range(.012f,.056f);
            float tilt=Sin(73.31f*start.Y+18.19f*start.Z);
            float shade=.67f+.24f*Math.Clamp(start.Y*.23f,0,1)+.09f*normal.Y;
            // Keep the petiole pivot and the broadest part of the blade in
            // both index buffers. Recess the midrib between rolled shoulders.
            int leaf=leaves.Add(start,normal,Light(tint,.54f*shade,0),warmth);
            for(int i=1;i<=3;i++){
                float t=.244f*i;
                float spread=birch?(i==1?1.17f:i==2?.82f:.49f):i==1?.76f:i==2?1:.73f;
                var centre=start+ray*t+fold*(.79f*Sin(PI*t))+lateral*(.084f*size*tilt*Sin(PI*t));
                var side=width*spread+Up*(size*.074f*tilt*(2*t-.44f));
                var roll=fold*(i==2?.28f:.19f)+Up*(tilt*.027f*size*Cos(13*t));
                var vein=Light(tint,(.87f+.37f*t)*shade,t);
                int v=leaves.Add(centre+side+roll,(normal-lateral*.34f).Normalized(),Light(tint,(.69f+.47f*t)*shade,t),warmth,1);
                leaves.Add(centre,normal,vein,warmth);
                leaves.Add(centre-side+roll,(normal+lateral*.28f).Normalized(),Light(tint,(.78f+.37f*t)*shade,t),warmth,-1);
                if(i==1){
                    leaves.Face(leaf,v,v+1,true);
                    leaves.Face(leaf,v+1,v+2,true);
                }else for(int k=0;k<2;k++){
                    leaves.Face(v+k-3,v+k,v+k+1,true);
                    leaves.Face(v+k+1,v+k-2,v+k-3,true);
                }
            }
            int tip=leaves.Add(start+ray,normal,Light(tint,1.21f*shade,1),warmth);
            leaves.Face(tip-3,tip,tip-2,true);leaves.Face(tip-2,tip,tip-1,true);
            leaves.Coarse(leaf,leaf+4,leaf+6);
            leaves.Coarse(leaf+4,tip,leaf+6);
        }

        void Spray(V basePoint,V tip,float warmth)
        {
            var outward=(tip-basePoint).Normalized();
            Branch(basePoint,tip,.013f,.004f,3);
            float shade=Range(.78f,1.15f)*(.95f+.12f*outward.Y);
            int blades=12+(int)(5.95f*Abs(Sin(13*tip.Y+11*tip.X)));
            for(int i=0;i<blades;i++){
                float t=.1f+.9f*i/(blades-1);
                float a=i*Golden+warmth*Tau;
                var side=Radial(a);
                var start=basePoint.Lerp(tip,t);
                var ray=side*Range(.098f,.209f)+outward*.063f+Up*Range(birch?-.192f:-.098f,.116f);
                ray*=1.05f+.185f*Sin(3.43f*i+warmth*Tau);
                Leaf(start,ray,(outward+side*.4f).Normalized(),Light(green,shade*Range(.81f,1.11f)),warmth);
            }
            if(rng.NextSingle()<.61f){
                var a=tip+outward*.147f;
                var b=a+outward*.038f+Up*.089f;
                Branch(tip,a,.006f,.003f,3);
                Branch(a,b,.003f,.002f,3);
                Petals(a,outward);
                Petals(b,outward);
            }
        }

        void Tuft(V centre,V along,float hue)
        {
            for(int k=0;k<6;k++){
                var direction=Radial(k*Golden+hue*Tau);
                var tip=centre+direction*Range(.33f,.57f)+along*.14f+
                    Up*(Range(-.15f,.18f)+(k%2==0?.33f:birch?-.63f:-.34f));
                Spray(centre,tip,Math.Clamp(hue+Range(-.18f,.18f),0,1));
            }
        }

        void Cut(V p,V axis,float radius)
        {
            axis=axis.Normalized();
            var x=axis.Cross(Up).Normalized();
            var y=x.Cross(axis);
            var q=p+axis*.211f;
            int cap=cuts.Add(q,axis,new("f4c478"));
            for(int k=0;k<9;k++){
                var dir=x*Cos(k*Tau/8)+y*Sin(k*Tau/8);
                int a=cuts.Add(p+dir*radius,dir,bark);
                cuts.Add(q+dir*radius*.81f,dir,bark);
                cuts.Add(q+dir*radius*.81f,axis,new("c6854a"));
                if(k>0){
                    cuts.Quad(a-3,a-2,a+1,a);
                    cuts.Face(cap,a-1,a+2);
                }
            }
        }

        public Tree Grow()
        {
            var lean=Radial(Range(0,Tau));
            float width=birch?.133f:wild?.25f:.185f;
            var elbow=Up*.72f+lean*.119f;
            var fork=Up*1.35f-lean*.048f;
            Branch(-Up*.12f,elbow,width*1.38f,width,11);
            Branch(elbow-Up*.066f,fork,width*1.09f,width*.91f,9);
            for(int i=0;i<5;i++)
                Branch(Up*.27f+lean*.05f,Radial(i*Tau/5)*width*2.83f-Up*.081f,
                       width*.76f,.04f,6);
            V previous=fork;
            float phase=Range(.79f,1.79f);
            for(int i=0;i<10;i++) {
                float t=i/10f;
                V centre=fork+Up*(t*2.97f+.25f)+Radial(i*.75f)*.185f;
                Branch(previous-Up*.081f,centre,width*(.92f-.76f*t),width*(.85f-.76f*t),7);
                previous=centre;
                float angle=phase+i*Golden;
                var outward=Radial(angle);
                var tangent=outward.Cross(Up);
                float radius=(1.68f-(wild?.32f:.66f)*Pow(t,2))*Range(.92f,1.08f);
                var joint=centre+outward*(radius*.52f)+tangent*Range(-.29f,.29f)+Up*Range(.23f,.58f);
                var end=joint+outward*(radius*.42f)+Up*Range(.28f,.62f);
                float branch=width*(.64f-.4f*t);
                Branch(centre, joint,branch,branch*.63f,7);
                if(i%2==0)Cut(joint,tangent+outward*.39f+Up*.77f,branch*.52f);
                Branch(joint-outward*.041f,end,branch*.68f,branch*.38f);
                for(int k=-1;k<=1;k++){
                    var begin=k==0?end:joint.Lerp(end,.29f);
                    var sprig=begin+outward*(k==0?.21f:.23f)+tangent*(k*.73f)+Up*Range(.13f,.66f);
                    Branch(begin,sprig,branch*.47f,.019f);
                    Tuft(sprig,outward,Range(.07f,.93f));
                }
                if(i<6){
                    var stem=end+outward*.56f-Up*(i%2==0?.39f:.16f);
                    Branch(end,stem,.032f,.012f,5);
                    stems[i]=stem;
                    for(int j=0;j<12;j++){
                        var start=end.Lerp(stem,(j+.3f)/12);
                        var ray=Radial(j*Golden)*.216f+Up*.093f;
                        Leaf(start,ray,outward,green,.51f);
                    }
                }
            }
            Tuft(previous,Up,.68f);
            var tip=previous+Up*.63f;
            Branch(previous,tip,.032f,.009f,4);
            Tuft(tip,Up,.94f);

            // Tight radial bounds keep neighbouring trees and roofs predictable.
            float radiusTarget=wild?(birch?2.79f:3.4f+kind*.103f):2.53f+kind*.075f;
            float top=wild?(birch?8.34f:7.46f+kind*.235f):5.19f+kind*.13f;
            float maximum=0,height=0;
            foreach(var p in leaves.Vertices){
                maximum=Max(maximum,p.X*p.X+p.Z*p.Z);
                height=Max(height,p.Y);
            }
            var scale=new V(radiusTarget/Sqrt(maximum),top/height,radiusTarget/Sqrt(maximum));
            for(int i=0;i<stems.Length;i++)stems[i]*=scale;
            return new(wood.Bake(scale),leaves.Bake(scale),bloom.Bake(scale),cuts.Bake(scale),stems);
        }
    }
}
