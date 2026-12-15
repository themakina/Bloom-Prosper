using Godot;
using System;
using System.Collections.Generic;

namespace Tal;

/// <summary>A metre-scale, distance-driven farm worker. Forward is local +Z.</summary>
public partial class Person : Node3D
{
    // Dress forms and tool profiles are in millimetres. Each moving part uses
    // one indexed mesh, including the trim and fabric folds.
    readonly record struct Ring(float Y,float XRadius,float Depth,float Z=0,float X=0);
    static readonly Vector3 Up = Vector3.Up, Front = Vector3.Back;
    static Basis Pitch(float a) => new(Vector3.Right,a);
    static Basis Twist(float a) => new(Up,a);
    static Basis Roll(float a) => new(Front,a);

    static Basis Upright(Vector3 axis)
    {
        var y=axis.Normalized();
        var x=y.Cross(MathF.Abs(y.Z)>.98f?Up:Front).Normalized();
        return new(x,y,x.Cross(y));
    }

    sealed partial class Skin
    {
        readonly List<Vector3> coords=[], normals=[];
        readonly List<Color> colors=[];
        readonly List<int> indices=[];
        public void Form(string colour,params Ring[] rings) => Loft(colour,16,Basis.Identity,Vector3.Zero,rings);
        public void Hollow(string colour,params Ring[] rings) => Loft(colour,24,Basis.Identity,Vector3.Zero,rings,false);
        void Loft(string colour,int sides,Basis axes,Vector3 offset,Ring[] rings,bool capped=true)
        {
            var c=new Color(colour);
            if(rings[0].Y>rings[^1].Y) Array.Reverse(rings);
            var first=rings[0];
            var last=rings[^1];
            int begin=coords.Count;
            for(int j=0;j<rings.Length;j++){
                var r=rings[j];
                var before=rings[Math.Max(0,j-1)];
                var after=rings[Math.Min(rings.Length-1,j+1)];
                for(int i=0;i<sides;i++){
                    var t=MathF.Tau*i/sides;
                    float a=MathF.Sin(t), b=MathF.Cos(t);
                    var p=new Vector3(r.X+a*r.XRadius,r.Y,r.Z+b*r.Depth);
                    var up=new Vector3(after.X-before.X+a*(after.XRadius-before.XRadius),after.Y-before.Y,
                                       after.Z-before.Z+b*(after.Depth-before.Depth));
                    var n=new Vector3(b*r.XRadius,0,-a*r.Depth).Cross(up).Normalized();
                    coords.Add((offset+axes*p)*.001f);
                    var normal=axes*n;
                    normals.Add(normal);
                    // Soft occlusion beneath cuffs, overlapping panels and the hat brim.
                    // A slight variation of the fibres keeps shadowed cloth from reading as a flat colour.
                    float shade=.947f+.05f*b+.024f*MathF.Sin(i*2.7f+j*1.1f)+.21f*MathF.Min(0,normal.Y);
                    colors.Add(new Color(c.R*shade,c.G*shade,c.B*shade));
                    if(j==0)continue;
                    int l=begin+sides*(j-1)+i, rnext=begin+sides*(j-1)+(i+1)%sides;
                    indices.Add(l);indices.Add(l+sides);indices.Add(rnext);
                    indices.Add(rnext);indices.Add(l+sides);indices.Add(rnext+sides);
                }
            }
            // Flat caps duplicate perimeter normals, avoiding radial seams at cuffs.
            void Cap(Ring ring,bool top)
            {
                if(ring.XRadius<.2f||ring.Depth<.2f)return;
                int index=coords.Count, edge=top?index-sides:begin;
                for(int i=0;i<sides;i++){
                    coords.Add(coords[edge+i]);
                    colors.Add(top?c:c.Darkened(.21f));normals.Add(top?axes.Y:-axes.Y);
                    if(i>=2){indices.Add(index);indices.Add(index+i-(top?0:1));indices.Add(index+i-(top?1:0));}
                }
            }
            if(capped){Cap(last,true);Cap(first,false);}
        }
        public void Dot(string colour,float x,float y,float z,float w,float h,float d,int sides=9)
        {
            Loft(colour,sides,Basis.Identity,new Vector3(x,y,z),[
                new(-h,.08f,.08f),new(-h*.76f,w*.65f,d*.65f),new(0,w,d),
                new(h*.76f,w*.65f,d*.65f),new(h,.08f,.08f)]);
        }
        public void Rod(string colour,Vector3 from,Vector3 to,float radius,float end=0)
        {
            if(end==0)end=radius;
            Loft(colour,8,Upright(to-from),from,[new(0,radius,radius),new((to-from).Length(),end,end)]);
        }
        public void Curve(string colour,float radius,params Vector3[] points)
        {
            for(int i=1;i<points.Length;i++) Rod(colour,points[i-1],points[i],radius);
        }
        // Sewn seams and shallow ridges on curved surfaces. A strip is two triangles
        // per segment, avoiding a separate mesh or material per detail.
        public void Trim(string colour,Vector3 halfWidth,Vector3 face,params Vector3[] path)
        {
            var pigment=new Color(colour);
            for(int i=0;i<path.Length;i++){
                int k=coords.Count;
                coords.Add((path[i]-halfWidth)*.001f);
                coords.Add((path[i]+halfWidth)*.001f);
                colors.Add(pigment);colors.Add(pigment);
                normals.Add(face);normals.Add(face);
                if(i==0)continue;
                int a=k-2,b=k-1,c=k,d=k+1;
                if(halfWidth.Cross(path[i]-path[i-1]).Dot(face)>0)(b,c)=(c,b);
                indices.Add(a);indices.Add(b);indices.Add(c);
                indices.Add(c);indices.Add(b);indices.Add(d);
            }
        }
        public void Apple(float x,float y,float z,int variant)
        {
            var at=new Vector3(x,y,z);
            var rot=Twist(variant*2.39996f)*Roll((variant%3-1)*.19f);
            string colour=(variant%5) switch{1=>"a63822",2=>"c14922",4=>"df5628",_=>"ba2824"};
            Loft(colour,12,rot,at,[new(-34,16,16),new(-29,27,26),new(-10,36,35),new(10,41,39),
                new(25,36,34),new(33,26,25),new(35,20,19),new(31,11,10)]);
            Rod("624424",at+rot*new Vector3(0,27,0),at+rot*new Vector3(8,56,1),3,2);
            Loft("578132",7,rot,at,[new(47,3,3,0,6),new(53,15,8,2,23),new(59,10,5,4,36),new(62,1,1,5,41)]);
        }
        public void Egg(float x,float y,float z,int variant)
        {
            string shell=(variant%4) switch{1=>"cc9665",2=>"f7eada",_=>"eac192"};
            var tilt=Twist(variant*2.39f)*Roll(variant%2==0?.21f:-.15f);
            Loft(shell,12,tilt,new(x,y,z),[new(-32,2,2),new(-29,12,12),new(-21,20,20),
                new(-11,24,24),new(-3,24.5f,24.5f),new(13,21,21),new(25,14,14),new(32,6,6),new(33,1,1)]);
        }
        public void Preserve(float x,float y,float z,bool sauce)
        {
            // Narrow, taller tomato bottles and squat, cloth-covered preserve jars.
            float w=sauce?30:37,h=sauce?141:90,neck=sauce?16:33;
            string ink=sauce?"ab3922":"8d2144",lid=sauce?"d99835":"a9304a";
            var at=new Vector3(x,y,z);
            Loft(ink,14,Basis.Identity,at,[new(0,w-4,w-4),new(7,w,w),new(h*.77f,w,w),
                new(h*.88f,neck,neck),new(h,neck,neck)]);
            Loft("efddae",14,Basis.Identity,at,[new(h*.18f,w+1,w+1),new(h*.61f,w+1,w+1)]);
            Dot(ink,x,y+h*.39f,z+w,12,12,2);
            Dot("607f40",x+5,y+h*.39f+12,z+w,7,3,2);
            Loft(lid,14,Basis.Identity,at,[new(h-6,neck+2,neck+2),new(h+6,neck+3,neck+3)]);
            if(!sauce){
                Loft("f2ddba",14,Basis.Identity,at,[new(71,41,41),new(78,36,36),new(91,39,39),new(97,33,33)]);
                Rod("b33650",at+new Vector3(-30,98,0),at+new Vector3(30,98,0),4);
                Rod("b33650",at+new Vector3(0,98,-30),at+new Vector3(0,98,30),4);
            }
            Rod("f7c994",at+new Vector3(-w*.68f,8,w*.74f),at+new Vector3(-w*.68f,h*.73f,w*.74f),1.6f);
        }
        public ArrayMesh Bake(Material material)
        {
            var data=new Godot.Collections.Array();
            data.Resize((int)Mesh.ArrayType.Max);
            data[(int)Mesh.ArrayType.Vertex]=coords.ToArray();
            data[(int)Mesh.ArrayType.Normal]=normals.ToArray();
            data[(int)Mesh.ArrayType.Color]=colors.ToArray();
            data[(int)Mesh.ArrayType.Index]=indices.ToArray();
            var mesh=new ArrayMesh();
            mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles,data);
            mesh.SurfaceSetMaterial(0,material);
            return mesh;
        }
    }

    sealed class Pair
    {
        public Node3D Thigh=null!,Shin=null!,Boot=null!,Sleeve=null!,Arm=null!;
        public Vector3 Grip,FromGrip,FromAnkle,Unadjusted;
    }
    readonly Pair[] sides=[new(),new()];
    Node3D hips=null!,shirt=null!,head=null!,hoe=null!,can=null!,basket=null!,mallet=null!,packet=null!;
    Node3D seedling=null!,pickedFruit=null!,lids=null!;
    MeshInstance3D cargo=null!,implement=null!,accessory=null!;
    ArrayMesh waterMesh=null!,grainMesh=null!;
    readonly Dictionary<string,Mesh> equipment=[];
    Material fabric=null!;
    string loadedKind="";
    int loadedUnits;
    float basketScale=1;
    readonly MeshInstance3D[] drops=new MeshInstance3D[5];
    float width,phaseBias,priorTime=-1;
    const string Leather="67432c", Sole="302c2a", Copper="d5a866", Thread="b99c6b", Steel="676a68";

    static Skin Head(bool male,int variant,string complexion,string hair,string cloth)
    {
        var h=new Skin();
        h.Form(complexion,new(-47,53,50),new(-15,44,47),new(38,43,46,-7));
        h.Form(complexion,new(1,19,23,48),new(11,38,47,37),new(23,male?59:51,63,20),
            new(45,64,76,11),new(66,72,85,5),
            new(85,75,83,5),new(97,74,82,3),new(112,76,89,3),new(147,79,91,1),
            new(182,65,68),new(202,23,36));
        h.Form(complexion,new(59,7,7,91),new(67,12,13,95),new(74,10,13,93),new(93,7,10,87),new(111,6,6,86));
        h.Dot(male?"92584b":"a95850",0,39,86,18,4,4);
        h.Curve("7d4139",1.3f,new(-18,42,84),new(0,41,90),new(18,42,84));
        foreach(int s in new[]{-1,1}){
            h.Dot(complexion,73*s,78,-5,12,23,12);
            h.Dot("aa6f57",80*s,79,1,6,12,7);
            h.Dot("804e43",8*s,63,100,3,1.8f,2);
            h.Dot("e8dace",30*s,90,80,13.4f,5.9f,5);
            h.Dot(male?"506150":"67472f",29*s,90,84,5.5f,5.5f,3);
            h.Dot("272524",29*s,90,86,3.1f,4.2f,2);
            h.Dot("fff8eb",29*s-1.6f,92,88,1.35f,1.35f,1);
            h.Curve(hair,1.5f,new(17*s,91,86),new(30*s,96,83),new(44*s,92,74));
            h.Curve(hair,male?3.1f:2.4f,new(17*s,107,89),new(34*s,109,84),new(50*s,104,69));
            h.Dot(hair,71*s,111,-6,9,31,37);
            if(male&&variant!=3){
                h.Curve(hair,8,new(70*s,88,16),new(62*s,48,37),new(45*s,23,60),new(22*s,12,73),new(0,10,75));
                h.Rod(hair,new(3*s,51,88),new(23*s,46,83),4,2);
            }else if(!male){
                h.Dot(Copper,78*s,61,3,5,6,5);
                h.Curve(hair,4,new(70*s,138,39),new(73*s,109,31),new(68*s,84,35),new(70*s,57,20));
            }
        }
        h.Form(hair,new(42,36,35,-52),new(85,69,55,-44),new(131,83,82,-23),
               new(154,84,98,-2),new(188,75,85),new(209,47,51),new(217,8,10));
        if(!male){
            h.Dot(hair,0,66,-112,53,51,56,12);
            h.Form(cloth,new(63,41,39,-106),new(76,43,35,-106));
            for(int n=0;n<6;n++){
                h.Dot(hair,(n%2-.5f)*24,39-n*27,-99-n*5,33-n*2,31,30-n*2);
                h.Dot("573c2b",(n%2-.5f)*31,40-n*27,-120-n*3,19-n,20,10);
            }
            h.Form(cloth,new(-95,26,22,-127),new(-83,27,24,-127));
            h.Form(hair,new(-142,23,13,-146),new(-91,17,14,-129));
        }
        if(variant%3==0){
            string cap=male?"234452":"19786f";
            h.Form(cap,new(132,90,109,-5),new(171,93,110,-6),new(198,78,87,-9),new(219,44,55,-11),new(225,14,17,-11));
            h.Form("263b44",new(124,79,61,101),new(128,86,69,101),new(134,78,58,100));
            h.Form(cap,new(128,79,65,101),new(133,87,68,101),new(140,72,48,92));
            h.Hollow("213d42",new(130,92,111,-6),new(138,92,111,-6));
            h.Dot(cap,0,226,-11,11,6,11);
            h.Curve("e2f5ea",2.5f,new(-12,165,104),new(1,159,106),new(12,178,101));
            foreach(int side in new[]{-1,1})
                h.Curve("477073",1.3f,new(side*48,140,87),new(side*44,184,80),new(side*23,213,50),new(0,225,-10));
        }else if(male){
            h.Form(cloth,new(131,87,107,-3),new(160,91,107,-4),new(188,82,94,-3),new(218,49,59),new(226,11,18));
            h.Form(cloth,new(121,70,53,100),new(126,79,56,102),new(139,74,51,75));
            h.Dot(cloth,0,226,0,13,6,13);
            h.Form(Leather,new(131,88,108,-3),new(145,90,109,-3));
        }else{
            h.Form(cloth,new(131,85,105,-6),new(149,88,107,-5),new(156,86,103,-4));
        }
        return h;
    }

    public void Build(bool male,int variant)
    {
        foreach(Node n in GetChildren()){RemoveChild(n);n.QueueFree();}
        variant&=0x7fffffff;
        phaseBias=(variant%19)*1.31f;
        width=male?.189f:.166f;
        priorTime=-1;
        Material material=fabric=new StandardMaterial3D{VertexColorUseAsAlbedo=true,VertexColorIsSrgb=true,
            Roughness=.85f,CullMode=BaseMaterial3D.CullModeEnum.Back};
        MeshInstance3D Add(string label,ArrayMesh mesh){
            var n=new MeshInstance3D{Name=label,Mesh=mesh};
            AddChild(n);return n;
        }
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
        hips=Add("Gürtel",pelvis.Bake(material));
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
            chest.Curve(denim,20,new(94*side,349,115),new(113*side,441,85),new(119*side,492,9),
                         new(115*side,464,-74),new(48*side,313,-120),new(12*side,129,-94));
            chest.Trim(Thread,new(1.7f,0,0),Front,new(93*side,353,136),new(100*side,386,126),new(113*side,443,106),new(119*side,497,38));
            chest.Trim(stitch,new(2.5f,0,0),-Front,new(115*side,474,-92),new(48*side,316,-140),new(12*side,130,-114));
            chest.Curve(Copper,4,new(79*side,400,123),new(107*side,400,124),new(123*side,398,117));
            chest.Dot(Copper,99*side,375,132,11,11,6);
            chest.Dot(Leather,99*side,375,138,4,4,2);
        }
        shirt=Add("Arbeitshemd",chest.Bake(material));
        head=Add("Kopf",Head(male,variant,skin,hair,cloth).Bake(material));
        var closed=new Skin();
        foreach(int s in new[]{-1,1}){
            closed.Dot(skin,30*s,0,81,14,8,9,12);
            closed.Curve(hair,1.3f,new(17*s,1,86),new(30*s,-2,91),new(43*s,2,80));
        }
        lids=new MeshInstance3D{Name="Augenlider",Mesh=closed.Bake(material),Visible=false};
        head.AddChild(lids);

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
        var boot=new Skin();
        boot.Form(Leather,new(-73,56,136,59),new(-46,62,134,60),new(-12,57,115,48),new(17,52,74,10),new(48,51,58));
        boot.Form(Sole,new(-91,58,137,61),new(-65,64,141,61));
        boot.Form("a17a4f",new(-65,63,140,61),new(-60,63,140,61));
        boot.Form("513b2c",new(-59,56,53,144),new(-34,55,51,144),new(-28,46,44,138),new(-17,41,38,129));
        boot.Curve("a97048",2.3f,new(-48,-34,141),new(-30,-18,129),new(0,-11,126),
            new(30,-18,129),new(48,-34,141));
        boot.Form(Sole,new(-91,58,51,-25),new(-67,57,50,-25));
        var upper=new Skin();
        upper.Form(cloth,new(37,18,28),new(31,35,48),new(13,54,60),new(-24,63,70),new(-82,60,65),
                   new(-131,52,57),new(-150,59,62),new(-161,55,57),new(-180,58,63),new(-209,51,52));
        upper.Form(skin,new(-194,44,46),new(-264,43,44),new(-317,39,41),new(-338,30,31));
        upper.Form("ccb28a",new(-175,58,64),new(-184,61,66),new(-201,56,60),new(-219,54,58));
        upper.Form("947550",new(-199,57,61),new(-204,57,61));
        var jeans=pants.Bake(material);var shins=calf.Bake(material);var boots=boot.Bake(material);
        var sleeves=upper.Bake(material);
        for(int i=0;i<2;i++){
            var side=sides[i];
            var arm=new Skin();
            arm.Form(skin,new(26,35,39),new(-31,45,49),new(-87,45,44),new(-212,28,30),new(-262,28,27));
            arm.Form("ac7949",new(-220,37,37),new(-270,31,30),new(-288,28,40),
                     new(-312,27,41),new(-326,23,34));
            for(int f=0;f<4;f++){
                int sideSign=1-i*2;
                float z=(f-1.5f)*19,len=f switch{0=>43,1=>54,2=>59,_=>52};
                arm.Rod(f%2==0?"b47f50":"a77548",new(0,-313,z),new(sideSign*6,-312-len,z),13,10);
                arm.Dot("955d37",sideSign*7,-312-len,z,9,10,9);
            }
            arm.Dot("bd8e66",(1-2*i)*22,-301,27,15,38,19);
            arm.Form(Leather,new(-207,39,40),new(-233,39,39));
            arm.Form(Copper,new(-225,40,41),new(-230,40,40));
            side.Thigh=Add("Oberschenkel"+i,jeans);side.Shin=Add("Unterschenkel"+i,shins);
            side.Boot=Add("Stiefel"+i,boots);side.Sleeve=Add("Ärmel"+i,sleeves);side.Arm=Add("Handschuh"+i,arm.Bake(material));
        }

        var paper=new Skin();
        paper.Form("d8b381",new(-43,44,17),new(45,53,20),new(82,51,13));
        paper.Form("52754d",new(59,54,18),new(74,54,16));
        paper.Dot("48764a",-9,11,19,20,25,6);
        paper.Dot("89a659",13,25,19,13,18,6);
        packet=Add("Saattüte",paper.Bake(material));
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
        seedling=Add("Jungbaum",sapling.Bake(material));
        var picked=new Skin();
        picked.Apple(0,0,0,0);
        pickedFruit=Add("Pflückapfel",picked.Bake(material));
        var tool=new Skin();
        tool.Form("9faeb0",new(0,19,19),new(1145,16,16));
        tool.Form("1a6466",new(782,19,19),new(1126,21,21));
        tool.Form("ec954c",new(1119,22,22),new(1150,20,20));
        tool.Form(Steel,new(0,28,26),new(88,22,22));
        tool.Form("55595a",new(-54,112,8,-38),new(0,108,14,-24),new(46,45,20));
        tool.Form("c4cbc6",new(-60,113,6,-38),new(-48,113,8,-38));
        hoe=Add("Hacke",tool.Bake(material));
        var hammer=new Skin();
        hammer.Form("a67344",new(-106,18,19),new(227,15,19));
        hammer.Rod(Steel,new(0,209,-59),new(0,209,71),29);
        hammer.Rod("898e8e",new(0,209,61),new(0,209,76),33);
        mallet=Add("Holzhammer",hammer.Bake(material));

        var jug=new Skin();
        jug.Form("118678",new(-145,116,143),new(-122,131,152),new(112,130,148),new(134,117,131));
        foreach(int y in new[]{-131,81,129})jug.Form("95aaa1",new(y,134,154),new(y+7,134,154));
        jug.Rod("28766b",new(0,-89,110),new(0,109,451),44,17);
        jug.Rod(Copper,new(0,102,437),new(0,131,484),19,59);
        jug.Curve("3c5653",13,new(-113,90,7),new(-110,186,7),new(-66,230,7),new(66,230,7),
            new(110,186,7),new(113,90,7));
        jug.Curve("3c5653",12,new(0,-32,-132),new(0,28,-236),new(0,147,-209),new(0,163,-110));
        can=Add("Gießkanne",jug.Bake(material));
        var water=new Skin();
        for(int i=-2;i<=2;i++)water.Dot("a7dbdf",i*14,i%2*28,(i*i%3)*15,7,19,7,6);
        waterMesh=water.Bake(material);
        var grains=new Skin();
        for(int i=-2;i<=2;i++)grains.Dot(i%2==0?"eab550":"ffc974",i*12,i%2*13,(i*i%3)*13,5,6,5,5);
        grainMesh=grains.Bake(material);
        for(int n=0;n<drops.Length;n++)drops[n]=Add("Streugut"+n,waterMesh);
        equipment.Clear();
        implement=new MeshInstance3D{Name="Arbeitsgerät"};
        accessory=new MeshInstance3D{Name="Zubehör"};
        AddChild(implement);AddChild(accessory);

        var weave=new Skin();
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
        basket=Add("Erntekorb",weave.Bake(material));
        cargo=new MeshInstance3D{Name="Verkaufsware"};
        basket.AddChild(cargo);
        loadedKind="";loadedUnits=0;basketScale=1;barrow=false;cart=null;secondCount=0;
        Pose(0,0,"idle",0);
        priorTime=-1;
    }

    /// <summary>Render the consignment only when its product or quantity changes.</summary>
    // A mixed harvest is defined by the ordered lot IDs. Remember the mesh
    // through every frame of the walk, and rebuild only when the load changes.
    readonly string[] contents=new string[Valley.BarrowLimit];
    int lastLot,lotCount;
    internal int DrawnUnits=>cargo.IsVisibleInTree()?loadedUnits:0;
    internal string DrawnGood(int at)=>at<DrawnUnits?contents[at]:"";
    internal bool HandlingSample=>previousAction=="water_sample"&&implement.Visible;
    internal bool FillingCan=>previousAction=="fill"&&can.Visible;
    internal bool HandlingCrop=>previousAction=="harvest"&&implement.Visible;
    internal void HarvestCargo(Valley v){
        var ids=v.S.Payload;
        int n=ids?.Count??0,id=n>0?ids![^1]:0;
        bool big=v.LoadLimit>Valley.HandLimit;
        basketScale=big?1.19f:1;
        if(loadedKind=="mixed"&&lotCount==n&&lastLot==id)return;
        lotCount=n;lastLot=id;
        int units=0;
        if(n>0)foreach(var lot in v.S.Lots){
            if(!ids!.Contains(lot.Id))continue;
            for(int i=0;i<lot.N;i++)contents[units++]=lot.K;
        }
        loadedKind="mixed";
        FillBaskets(units);
    }

    public void Cargo(string goods,int units,bool big)
    {
        basketScale=big?1.19f:1;
        units=Math.Clamp(units,0,barrow?Valley.BarrowLimit:big?Valley.BasketLimit:Valley.HandLimit);
        if(loadedKind==goods&&loadedUnits==units&&secondCount==(barrow?Math.Max(0,units-12):0))return;
        loadedKind=goods;
        Array.Fill(contents,goods,0,units);
        FillBaskets(units);
    }

    void FillBaskets(int units){
        loadedUnits=units;
        secondCount=barrow?Math.Max(0,units-12):0;
        cargo.Mesh=Pack(0,units-secondCount);
        if(barrow)extraCargo.Mesh=Pack(12,secondCount);
    }
    Mesh? Pack(int start,int count){
        if(count==0)return null;
        string common=contents[start];
        for(int i=1;i<count;i++)if(contents[start+i]!=common)return ProduceMesh("",count,start);
        return CargoMesh(common,count);
    }
    Mesh? CargoMesh(string goods,int units)=>ProduceMesh(goods,units,0);

    Mesh? ProduceMesh(string goods,int units,int start)
    {
        if(units<=0)return null;
        var lot=new Skin();
        if(goods=="apple")lot.Form("b2844b",new(-45,181,114),new(units<4?-21:5,203,133));
        if(goods=="egg"){
            lot.Form("c4944c",new(-45,177,112),new(7,195,123));
            for(int j=0;j<20;j++){
                var axis=Twist(j*2.4f);
                lot.Rod(j%3==0?"ffe7a4":"e5bc70",axis*new Vector3(65,7,41),axis*new Vector3(92,19,-64),3);
            }
        }
        for(int i=0;i<units;i++){
            string item=goods.Length==0?contents[start+i]:goods;
            if(item.StartsWith("pack.",StringComparison.Ordinal)){PackageShape(lot,item,i);continue;}
            if(Fishery.IsFish(item)){
                float along=(i%3-1)*67,level=31+i/3*45;
                string scale=item=="carp"?"ae8251":"667b44";
                lot.Dot(scale,5,level,along,131,32,31);
                lot.Dot("dbceaa",12,level,along+17,86,17,14);
                lot.Dot("212925",98,level+22,along+9,6,6,6);
                lot.Rod(scale,new(-102,level,along),new(-155,level+23,along),6,15);
                lot.Rod(scale,new(-102,level,along),new(-155,level-22,along),6,15);
                continue;
            }
            if(goods.Length==0&&(item=="egg"||Valley.Content.Recipe(item))){
                // Only a uniform crate needs the full packing grid.
                float angleInLot=i*MathF.Tau/units;
                float px=120*MathF.Sin(angleInLot),pz=80*MathF.Cos(angleInLot);
                if(item=="egg")lot.Egg(px,35,pz,i);
                else lot.Preserve(px,-27,pz,item is "sauce" or "broth");
                continue;
            }
            if(goods=="egg"||Valley.Content.Recipe(goods)){
                int columns=Math.Min(units,units>8?5:units>6?4:3);
                int rows=(units+columns-1)/columns,row=i/columns;
                int rowCount=Math.Min(columns,units-row*columns);
                float across=(i%columns-(rowCount-1)*.5f)*80;
                float along=(row-(rows-1)*.5f)*79;
                if(goods=="egg")lot.Egg(across,35,along,i);
                else lot.Preserve(across,-27,along,goods is "sauce" or "broth");
                continue;
            }
            float angle=(i-1)*MathF.Tau/Math.Max(1,Math.Min(8,units-1));
            float ring=i==0?0:i<9?1:.53f;
            if(i>=9)angle=(i-9)*MathF.Tau/5+.33f;
            float x=148*ring*MathF.Sin(angle),z=99*ring*MathF.Cos(angle);
            float y=(units<4?12:38)+(i>=9?55:0);
            if(item=="apple")lot.Apple(x,y,z,i);
            else if(item is "lavender" or "sunflower"){
                lot.Rod("497241",new(x,y,z),new(x+28,y+142,z),7);
                if(item=="lavender")lot.Dot("9866ad",x+26,y+143,z,22,57,24);
                else {
                    lot.Dot("eab337",x+26,y+142,z,47,49,26);
                    lot.Dot("744627",x+26,y+142,z+17,30,30,16);
                }
            }else if(item is "beet" or "kohlrabi"){
                lot.Dot(item=="beet"?"842943":"a5be64",x,y,z,47,43,47);
                lot.Dot("598433",x+8,y+53,z+6,25,30,17);
            }else if(item is "pea" or "bean" or "zucchini"){
                float w=item=="zucchini"?28:11;
                for(int t=-1;t<2;t++)lot.Rod(item=="zucchini"?"367044":"7fa14a",new(x+t*13,y-8,z-48),new(x+18+t*13,y+54,z+38),w,w*.7f);
            }else if(item is "chard" or "basil" or "chive" or "spinach" or "kale"){
                for(int t=-2;t<=2;t++){
                    lot.Rod(item=="chard"?"dc7854":"93ae4e",new(x,y,z),new(x+t*16,y+78,z+t*8),6,4);
                    if(item!="chive")lot.Dot(item=="kale"?"346346":"649240",x+t*17,y+74,z+t*8,21,34,11);
                }
            }else if(item=="carrot"){
                lot.Rod("df8938",new(x,y-18,z-17),new(x+12,y+64,z+26),8,22);
                lot.Dot("629545",x+16,y+90,z+38,21,32,14);
            }else{
                string colour=item switch{"tomato"=>"c4432d","lettuce"=>"8eb252",
                    "berry"=>"b3242b","pumpkin"=>"d47824",_=>"bf3d5a"};
                float r=item switch{"pumpkin"=>56,"lettuce"=>49,"tomato"=>37,"berry"=>23,_=>28};
                lot.Dot(colour,x,y,z,r,r*.91f,r);
                lot.Dot("5e863c",x+6,y+r*.87f,z,21,item=="radish"?33:7,13);
            }
        }
        return lot.Bake(fabric);
    }

    // Only the person performing a task needs its utensils. Reuse the mesh for later orders.
    void Hold(MeshInstance3D hand,string kind,Basis axes,Vector3 centre)
    {
        if(!equipment.TryGetValue(kind,out var model)){
            var m=new Skin();
            switch(kind){
                case "egg":m.Egg(0,0,0,0);break;
                case "jam":case "sauce":m.Preserve(0,0,0,kind=="sauce");break;
                case "rod":
                    m.Rod("69402a",new(0,0,-203),new(0,0,124),15);
                    m.Rod("223b3b",new(0,0,110),new(0,0,1070),11,7);
                    m.Rod("416670",new(0,0,1060),new(0,0,2060),7,3);
                    m.Rod("ecaf43",new(0,0,2020),new(0,0,2080),5);
                    m.Rod("798986",new(-35,-62,-25),new(35,-62,-25),38);
                    m.Rod("354e4a",new(0,-52,-25),new(0,0,-25),11);
                    for(int i=1;i<=5;i++)m.Rod("a5adb0",new(0,0,400*i),new(0,0,400*i+11),11-i);
                    break;
                case "line":
                    m.Rod("d3e2d5",new(0,0,0),new(0,1000,0),1.25f);
                    m.Dot("eb6438",0,18,0,18,27,18);
                    m.Rod("fff3d4",new(0,26,0),new(0,67,0),5);
                    break;
                case "vial":
                    m.Form("c6dee3",new(-72,32,32),new(42,35,35),new(61,20,20),new(74,20,20));
                    m.Form("68adb9",new(-63,34,34),new(-8,36,36));
                    m.Form("2a5b66",new(71,24,24),new(91,24,24));
                    for(int i=0;i<4;i++)m.Rod("fff3d4",new(4,i*15-15,-35),new(20,i*15-15,-29),2);
                    break;
                case "pail":
                    m.Hollow("408a93",new(-110,110,110),new(129,149,149),new(129,142,142),new(-100,103,103));
                    m.Form("c4d2cb",new(125,152,152),new(142,152,152));
                    m.Form("446863",new(76,136,136),new(81,137,137));
                    m.Curve("829a99",5,new(-141,90,0),new(-93,240,0),new(93,240,0),new(141,90,0));
                    break;
                case "brush":
                    m.Form("cda76a",new(-54,82,37),new(-24,74,33));
                    m.Form("824929",new(-24,81,39),new(-8,81,39),new(-2,73,32));
                    m.Curve("ae7d46",11,new(-47,-7,0),new(-35,14,0),new(35,14,0),new(47,-7,0));
                    break;
                case "grain":
                    m.Form("c69e68",new(-93,57,51),new(-70,83,70),new(22,79,67),new(52,59,48),new(86,68,58));
                    m.Form("687c45",new(-59,85,72),new(-18,83,71));
                    m.Form("f0ce99",new(68,71,59),new(89,73,61));
                    for(int i=-2;i<=2;i++)
                        m.Dot("ebc364",i*18,91,0,20,7,51-3*i*i);
                    break;
                case "pan":
                    m.Hollow("9b502d",new(-76,101,101),new(-57,118,118),new(56,126,126),
                        new(55,119,119),new(-38,113,113));
                    m.Form("da8d47",new(39,128,128),new(51,128,128));
                    m.Form("98402f",new(-76,103,103),new(20,119,119));
                    m.Rod(Steel,new(102,14,0),new(185,32,0),13);
                    m.Rod("754629",new(152,29,0),new(258,46,0),18);
                    m.Rod("ddad6d",new(151,29,0),new(160,30,0),19);
                    break;
                case "spoon":
                    m.Dot("bd8c55",0,16,0,26,38,12);
                    m.Rod("bc8651",new(0,26,0),new(0,291,0),9,15);
                    break;
                case "book":
                    m.Form("385c45",new(-11,125,94),new(0,130,97));
                    m.Form("f3e5b7",new(0,125,91),new(9,124,91));
                    for(int i=-2;i<=2;i++)
                        m.Rod("84725c",new(-65,10,i*20),new(71,10,i*20),2);
                    m.Rod(Copper,new(-54,12,74),new(54,12,74),6);
                    break;
                case "pencil":
                    m.Rod("604330",new(0,0,0),new(0,21,0),1.5f,6);
                    m.Rod("ecad42",new(0,20,0),new(0,164,0),6);
                    break;
                default:throw new ArgumentException(nameof(kind));
            }
            equipment.Add(kind,model=m.Bake(fabric));
        }
        hand.Visible=true;
        if(hand.Mesh!=model)hand.Mesh=model;
        hand.Transform=new(axes,centre);
    }

    // Two-link IK keeps boot contact independent of the body sway. Elbows bend to the
    // side so both hands can reach the same handle without crossing the torso.
    static void Reach(Node3D a,Node3D b,Vector3 start,Vector3 target,Vector3 pole,float upper,float lower)
    {
        var offset=target-start;
        var axis=offset.Normalized();
        float length=Math.Clamp(offset.Length(),MathF.Abs(upper-lower)+.001f,upper+lower-.0001f);
        var bend=(pole-axis*pole.Dot(axis)).Normalized();
        float along=(upper*upper-lower*lower+length*length)/(2*length);
        var joint=start+axis*along+bend*MathF.Sqrt(MathF.Max(0,upper*upper-along*along));
        a.Transform=new(Upright(start-joint),start);
        b.Transform=new(Upright(joint-(start+axis*length)),joint);
    }
    static float Smooth(float u){ u=Math.Clamp(u,0,1);return u*u*(3-2*u); }
    float gait,blendTime,blendDuration=.15f;
    string previousAction="";
    Transform3D fromHips;
    Basis fromShoulder,fromHead;

    // Keep the intended support point (heel or toe) fixed while rolling the
    // sole. Boot soles extend 76 mm behind and 198 mm ahead of the ankle.
    static Vector3 RollContact(float angle)
    {
        float z=angle<0?-.076f:.198f;
        var pivot=new Vector3(0,-.091f,z);
        return pivot-Pitch(angle)*pivot;
    }

    public void Pose(float seconds,float walkMetres,string action,float workProgress,string product="")
    {
        if(hips==null)return;
        float dt=seconds-priorTime;
        bool reset=priorTime<0||dt<0;
        float walking=action is "walk" or "carry"?1:0;
        if(reset)blendTime=1;
        else if(action!=previousAction){
            // Crossfade the body and IK goals, never interpolate the limb lengths.
            fromHips=hips.Transform;fromShoulder=shirt.Basis;fromHead=head.Basis;
            foreach(var pair in sides){pair.FromGrip=pair.Grip;pair.FromAnkle=pair.Unadjusted;}
            bool crouched=fromHips.Origin.Y<.79f||action is "plant" or "sow" or "feed" or "harvest" or "weed";
            blendDuration=crouched?.266f:walking>0?.125f:.164f;
            blendTime=0;
        }
        previousAction=action;
        blendTime=Math.Min(1,blendTime+Math.Max(0,dt));
        float blend=Smooth(blendTime/blendDuration);
        float footBlend=Smooth(blendTime/.13f);
        gait=reset?walking:Mathf.MoveToward(gait,walking,MathF.Max(0,dt)*7.4f);
        priorTime=seconds;
        // Walking has no timed work phase, so the incoming quotient may be 0 / 0.
        float p=float.IsFinite(workProgress)?Math.Clamp(workProgress,0,1):0;
        float envelope=Smooth(p/.17f)*Smooth((1-p)/.17f);
        float t=seconds+phaseBias;
        // A planted foot moves back in object space by the distance the body advanced.
        const float stride=1.28f;
        float cycle=walkMetres/stride;
        cycle-=MathF.Floor(cycle);
        float beat=cycle*MathF.Tau, sway=MathF.Sin(beat)*gait;
        float breath=MathF.Sin(t*1.94f);
        float rest=action is "idle" or "greet"?MathF.Sin(t*.85f+.35f):0;
        // Nearby neighbours alternate an open-hand gesture with an answering nod.
        float part=(seconds+phaseBias*.36f)%8;
        if(((int)MathF.Round(phaseBias/1.31f)&1)!=0)part=(part+4)%8;
        float gesture=action=="greet"?Smooth(part/.64f)*Smooth((2.91f-part)/.81f):0;
        float nod=action=="greet"?Smooth((part-5)/.26f)*Smooth((5.64f-part)/.34f):0;
        bool picking=action=="pick", planting=action=="plant";
        bool dig=action=="hoe", low=action is "sow" or "harvest" or "feed" or "weed" or "plant", build=action=="build";
        bool watering=action is "water" or "fill" or "store" or "hen_water", loaded=action is "carry" or "sell" or "load" or "deliver" or "holding";
        bool wheeling=barrow&&loaded;
        bool nest=action is "hen_collect" or "hen_breed", grain=action=="hen_feed";
        bool signing=action is "hen_hen" or "hen_rooster" or "hen_give";
        // Resolve fruit motion by order progress so a reloaded order resumes at the same pose.
        float lower=planting?Smooth(p/.44f):0;
        if(planting)envelope=lower*Smooth((1-p)/.24f);
        float lean=planting?.362f*envelope:0;
        float pickUp=picking?Smooth(p/.34f):0;
        float transfer=picking?Smooth((p-.43f)/.35f):0;
        float stretch=pickUp-transfer;
        float pull=.5f-.5f*MathF.Cos(p*MathF.Tau*2);
        float work=low?1:action switch{
            "hoe"=>.371f+.217f*pull,"build"=>.4f,"water"=>.2f,"fill"=>.25f,
            "hen_water" or "hen_feed"=>.12f,"hen_care"=>.26f+.08f*pull,
            "hen_collect" or "hen_breed"=>.18f,"cook" or "jar"=>.14f,_=>0f};
        float setDown=action=="load"?1-Smooth(p/.84f):action=="deliver"?Smooth(p/.84f):action=="sell"?envelope:0;
        float bend=wheeling?.12f+.47f*setDown:loaded?.35f*setDown:work*envelope;
        float crouch=bend*(low?.450f:wheeling?.29f:.213f);
        float lift=1-pull;
        float load=loaded?1:0;
        var origin=new Vector3(-sway*.029f+.025f*rest,.966f-gait*(.042f+.015f*MathF.Cos(beat*2))-crouch-.009f*load,
                                -.13f*bend+lean-.014f*load);
        var waist=Twist(-.085f*MathF.Cos(beat)*gait-.041f*rest)*Roll(.037f*sway-.032f*rest)*Pitch(.54f*bend);
        if(blend<1){
            origin=fromHips.Origin.Lerp(origin,blend);
            waist=fromHips.Basis.Slerp(waist,blend);
        }
        hips.Transform=new(waist,origin);
        float pitch=.044f+.052f*gait-.011f*breath+bend*(low?1.17f:1.04f)-.048f*load;
        float twist=(.128f-.075f*load)*MathF.Cos(beat)*gait+(low?.155f*MathF.Sin(p*MathF.Tau):0)-.14f*stretch+.057f*rest;
        var shoulder=Twist(twist+.106f*gesture)*Pitch(pitch)*Roll(-.042f*sway+.039f*rest);
        if(blend<1)shoulder=fromShoulder.Slerp(shoulder,blend);
        var spine=origin+waist.Y*(.05f+.004f*breath)-shoulder.Y*.032f;
        shirt.Transform=new(shoulder,spine);
        var neck=spine+shoulder*new Vector3(0,.531f,.008f);
        float down=(signing||action is "cook" or "jar")?.49f:grain||nest?.27f:0;
        float glance=.15f*MathF.Sin(.94f*t)+.06f*MathF.Sin(t*1.71f);
        var look=Twist(-.03f*sway+(1-gait)*glance-.27f*stretch)*
            Pitch(.024f+.132f*nod+.022f*breath+.69f*bend-.44f*stretch+.54f*transfer+down*envelope+.074f*load)*
            Roll(.029f*rest-.017f*sway);
        if(blend<1)look=fromHead.Slerp(look,blend);
        head.Transform=new(look,neck);
        // A brief, staggered blink, driven only by the same pause-aware visual clock.
        float blinkTime=(t+.73f)%(3.97f+.11f*phaseBias);
        float blink=Smooth(blinkTime/.062f)*Smooth((.164f-blinkTime)/.085f);
        lids.Visible=blink>.07f;
        if(lids.Visible)lids.Transform=new(Basis.FromScale(new(1,blink,1)),new(0,.098f-.008f*blink,0));

        hoe.Visible=dig;mallet.Visible=build;can.Visible=watering;basket.Visible=loaded||picking||nest||action=="harvest";
        cargo.Visible=loaded||action=="harvest";
        implement.Visible=accessory.Visible=false;
        seedling.Visible=planting;
        pickedFruit.Visible=picking&&p>=.35f;
        Vector3 branch=new(-.173f,1.827f,.469f);
        Vector3 release=default;
        packet.Visible=action=="sow";
        if(action=="water_sample"){
            float sampleLift=Smooth((p-.18f)/.43f)*Smooth((1-p)/.25f);
            Hold(implement,"vial",Pitch(.11f-.25f*sampleLift),new(-.11f,1.026f+.298f*sampleLift,.484f-.186f*sampleLift));
        }else if(action=="fish_catch"){
            float cast=Smooth(p/.17f),liftRod=Smooth((p-.81f)/.17f);
            float slope=.99f-.78f*cast+.64f*liftRod+.031f*MathF.Sin(16*p);
            Hold(implement,"rod",Pitch(-slope),new(.036f,1.069f+.086f*liftRod,.382f));
            var tip=implement.Transform*new Vector3(0,0,2.073f);
            var sink=new Vector3(.072f,.123f+.009f*MathF.Sin(t*4),2.28f);
            var bob=(tip-Up*.63f).Lerp(sink,cast*(1-liftRod));
            var axis=tip-bob;
            Hold(accessory,"line",Upright(axis)*Basis.FromScale(new Vector3(1,axis.Length(),1)),bob);
        }else if(action=="fish_pail"){
            Hold(implement,"pail",Pitch(1.76f*envelope),new(.03f,.879f+.122f*envelope,.407f));
        }else if(action=="hen_care"){
            // Brush the edge of the enclosure rather than reaching for a bird elsewhere in the run.
            var grip=new Vector3(-.14f+.112f*MathF.Sin(2*MathF.Tau*p),.995f+.03f*pull,.528f);
            var brushPoint=new Vector3(-.248f,.844f,.148f).Lerp(grip,envelope);
            Hold(implement,"brush",Roll(.14f*MathF.Cos(2*MathF.Tau*p)),brushPoint);
        }else if(signing){
            // Check the transfer note at the gate. The animal is only added after payment.
            Hold(implement,"book",Pitch(-.37f)*Roll(.06f),new(.033f,1.031f+.086f*envelope,.348f));
            float pen=.031f*MathF.Sin(p*MathF.Tau*5);
            var nib=implement.Transform*new Vector3(pen,.012f+.048f*(1-envelope),.043f-.086f*p);
            Hold(accessory,"pencil",Pitch(-.34f)*Roll(.54f),nib);
        }else if(grain){
            var liftPoint=new Vector3(-.03f+.082f*MathF.Sin(p*MathF.Tau),1.03f+.245f*envelope,.332f+.237f*envelope);
            Hold(implement,"grain",Pitch(.17f+(1.75f+.16f*pull)*envelope),liftPoint);
        }else if(nest){
            // A fertilised egg travels towards the nest, the collection reverses that path.
            basket.Transform=new(Roll(-.045f),new Vector3(.136f,.998f,.369f));
            float u=Smooth((p-.25f)/.48f);
            float back=action=="hen_collect"?u:1-u;
            var arc=new Vector3(-.133f,1.011f,.627f).Lerp(new(-.003f,1.067f,.374f),back);
            arc.Y+=.19f*MathF.Sin(back*MathF.PI);
            Hold(implement,"egg",Roll(.28f-.63f*back),arc);
            implement.Visible=p>=.235f&&p<=.756f;
        }else if(action=="cook"){
            Hold(implement,"pan",Roll(.038f*pull),new(.012f,1.014f+.041f*envelope,.358f));
            float circle=p*MathF.Tau*2.5f;
            var scoop=implement.Position+new Vector3(.069f*MathF.Sin(circle),.029f+(1-envelope)*.082f,.069f*MathF.Cos(circle));
            Hold(accessory,"spoon",Roll(.38f)*Pitch(-.093f),scoop);
        }else if(action=="jar"){
            float liftJar=Smooth((p-.14f)/.53f);
            Hold(implement,product is "sauce" or "broth"?"sauce":"jam",Twist(.51f*MathF.Sin(MathF.Tau*p)),
                new(0,1.049f+.16f*liftJar-.19f*Smooth((p-.71f)/.29f),.54f-.246f*liftJar));
        }else if(planting){
            float settle=Smooth((p-.44f)/.12f);
            // The planting site is the centre of the adjacent cell. Once placed the
            // sapling remains there while the actor rises and steps back.
            seedling.Transform=new(Roll(.12f*(1-lower)),new Vector3(0,.866f-.831f*lower-.065f*settle,.389f+.611f*lower));
        }else if(picking){
            basket.Transform=new(Roll(-.028f),new Vector3(.127f,1.005f-.032f*stretch,.386f));
            release=basket.Transform*new Vector3(-.057f,.105f,0);
        }else if(action=="harvest"){
            float lowerBasket=Smooth(p/.24f)*Smooth((1-p)/.19f);
            if(barrow){
                var turn=Twist(clearTurn*lowerBasket);
                groundOffset=LocalFloor(turn*new Vector3(0,0,Offset+Axle.Z));
                Push(walkMetres,lowerBasket);
                cart!.Transform=new Transform3D(turn,Vector3.Zero)*cart.Transform;
                basket.Transform=new Transform3D(turn,Vector3.Zero)*basket.Transform;
            }else{
                var ground=new Vector3(.415f,0,.252f);
                ground.Y=LocalFloor(ground)+.139f*basketScale;
                basket.Transform=new(Basis.Identity.Scaled(Vector3.One*basketScale),
                    new Vector3(0,1.005f,.375f).Lerp(ground,lowerBasket));
            }
        }else if(packet.Visible){
            var grip=origin+new Vector3(.228f,-.076f,.135f+.38f*envelope);
            packet.Transform=new(Twist(-.43f)*Roll(.42f*envelope),grip);
        }else if(dig){
            float height=.083f+(1-envelope)*.32f+.285f*lift;
            var edge=new Vector3(-.136f,height,.866f+.123f*lift+.069f*MathF.Sin(p*MathF.Tau*2));
            var angle=new Vector3(.21f,.971f-.23f*lift,-.53f).Normalized();
            hoe.Transform=new(Upright(angle),edge);
        }else if(build){
            float strike=Smooth(.5f+.5f*MathF.Cos(p*MathF.Tau*4));
            var hand=new Vector3(-.23f,1.15f-.30f*envelope+.20f*strike,.49f-.13f*strike);
            mallet.Transform=new(Pitch(1.38f-1.6f*strike),hand);
        }else if(loaded){
            float sell=action=="sell"?envelope:0;
            if(wheeling)Push(walkMetres,setDown);
            else basket.Transform=new(Roll(.024f*sway).Scaled(Vector3.One*basketScale),
                origin+new Vector3(0,.041f+.073f*sell-.185f*setDown,.375f+.04f*sell+.05f*setDown));
        }else if(watering){
            var position=origin+new Vector3(-.046f+.072f*MathF.Sin(MathF.Tau*p),-.045f,.395f-.038f*envelope);
            if(action=="store")position.Y+=.21f*envelope;
            if(action=="fill")position.Y-=.092f*envelope;
            if(action=="hen_water")position.Y+=.318f*envelope;
            can.Transform=new(Pitch(action=="fill"?.015f:.08f+(action=="hen_water"?.72f:1.01f)*envelope),position);
        }
        for(int j=0;j<drops.Length;j++){
            var drop=drops[j];
            drop.Visible=(grain||!details&&Dose>0&&action is "water" or "hen_water")&&envelope>.85f;
            if(!drop.Visible)continue;
            var mesh=grain?grainMesh:waterMesh;
            if(drop.Mesh!=mesh)drop.Mesh=mesh;
            var spout=grain?implement.Transform*new Vector3(0,.089f,0):can.Transform*new Vector3(0,.131f,.486f);
            float f=(p*5+j/(float)drops.Length)%1;
            drop.Position=new(spout.X+(grain?(j-2)*.049f*f:0),.044f+(spout.Y-.044f)*(1-f*f),spout.Z+(grain?.48f:.18f)*f);
        }

        Vector3 gripShift=default;
        for(int i=0;i<2;i++){
            int side=i*2-1;
            var pair=sides[i];
            float phase=(cycle+.5f*i)%1;
            float swing=MathF.Max(0,phase*2-1);
            float air=MathF.Sin(swing*MathF.PI);
            float strideZ=phase<=.5f?.32f-1.28f*phase:-.32f+.64f*Smooth(swing);
            float toe=gait*(phase<.5f
                ?-.14f*(1-Smooth(phase/.078f))+.22f*Smooth((phase-.39f)/.11f)
                :.22f-.36f*swing+.185f*MathF.Sin(swing*MathF.Tau));
            float step=air*air*.078f*gait;
            float yaw=side*(.109f+.245f*bend-.035f*gait);
            var ankle=new Vector3(side*(.11f-.031f*gait+.061f*bend),.091f+step,
                gait*strideZ+(1-gait)*side*(.05f+.082f*bend))+Twist(yaw)*RollContact(toe);
            if(planting&&i==1)ankle+=new Vector3(0,.066f*MathF.Sin(envelope*MathF.PI),lean*.91f);
            if(footBlend<1){
                // Lift the settling foot, rather than dragging it over the ground.
                var previous=pair.FromAnkle;
                float clearance=Math.Min(.061f,previous.DistanceTo(ankle)*.23f)*MathF.Sin(footBlend*MathF.PI);
                var next=previous.Lerp(ankle,footBlend);
                next.Y=Math.Max(next.Y,.091f+RollContact(toe).Y)+clearance;
                ankle=next;
            }
            pair.Unadjusted=ankle;
            var boot=FootSupport(ref ankle,yaw,toe);
            var leg=origin+waist*new Vector3(side*.088f,0,0);
            Reach(pair.Thigh,pair.Shin,leg,ankle,new(side*(.12f+.74f*bend),0,1),.447f,.443f);
            pair.Boot.Transform=new(boot,ankle);

            var start=spine+shoulder*new Vector3(side*width,.429f,0);
            float travel=-strideZ*gait;
            var palm=start+new Vector3(side*(.056f+.008f*breath),-.576f+.082f*gait+.062f*travel+.018f*side*rest,
                .089f+.025f*side*rest+travel*.78f);
            if(action=="greet"&&i==0)
                palm=palm.Lerp(start+new Vector3(side*(.068f+.092f*MathF.Sin(3.2f*part)),
                    -.142f+.057f*MathF.Sin(5.6f*part),.332f+.044f*MathF.Cos(3*part)),gesture);
            if(wheeling)palm=cart!.Transform*frame.Transform*new Vector3(side*.249f,.617f,-.613f);
            else if(loaded)palm=basket.Transform*new Vector3(side*.215f,.032f,0);
            if(dig)palm=hoe.Transform*new Vector3(0,i==0?.784f:1.032f,0);
            if(watering)palm=can.Transform*(i==0?new Vector3(-.08f,.23f,.008f):new Vector3(.021f,.112f,-.208f));
            if(build&&i==0)palm=mallet.Position;
            if(action=="water_sample"&&i==0)palm=implement.Position;
            else if(action=="fish_catch"){
                palm=implement.Transform*(i==0?new Vector3(-.013f,.004f,-.113f):new Vector3(.013f,0,.112f));
            }else if(action=="fish_pail"){
                palm=implement.Transform*new Vector3(.105f*side,.152f,0);
            }else if(signing||action=="cook"){
                var grip=signing?new Vector3(.1f,0,0):new Vector3(.191f,.036f,0);
                palm=i==1?implement.Transform*grip:accessory.Transform*new Vector3(0,signing?.067f:.184f,0);
            }else if(grain){
                palm=implement.Transform*new Vector3(side*.072f,i==0?-.029f:.007f,.01f);
            }else if(nest){
                if(i==1)palm=basket.Transform*new Vector3(.18f,.035f,-.046f);
                else palm=palm.Lerp(implement.Position+new Vector3(-.031f,.036f,-.018f),
                        Smooth(p/.24f)*Smooth((1-p)/.25f));
            }else if(action=="hen_care"){
                palm=i==0?implement.Position+Up*.023f:palm.Lerp(new(.206f,1.011f,.497f),envelope);
            }else if(action=="jar"){
                palm=implement.Position+new Vector3(side*.062f,i==0?.019f:.067f,0);
            }else if(picking){
                if(i==1)palm=basket.Transform*new Vector3(.178f,.031f,-.044f);
                else {
                    var raised=branch+new Vector3(0,-.041f,-.041f);
                    var lowered=release+new Vector3(-.051f,.008f,0);
                    var hand=palm.Lerp(raised,pickUp).Lerp(lowered,transfer);
                    hand.Y+=.058f*MathF.Sin(MathF.PI*pickUp);
                    hand.Z+=.182f*MathF.Sin(MathF.PI*pickUp)+.061f*MathF.Sin(MathF.PI*transfer);
                    palm=hand.Lerp(palm,Smooth((p-.81f)/.19f));
                    var fruit=hand+new Vector3(0,.041f,.041f).Lerp(new(.051f,-.008f,0),transfer);
                    float drop=Smooth((p-.79f)/.1f);
                    pickedFruit.Transform=new(Roll(-.38f*Smooth((p-.35f)/.09f)),fruit-Up*(.116f*drop));
                }
            }else if(planting){
                // Support the burlap root ball, lower the stem, press soil and release it.
                var grip=seedling.Transform*(i==0?new Vector3(-.076f,.141f,-.072f):new Vector3(.022f,.241f,-.02f));
                if(i==0){
                    float press=Smooth((p-.47f)/.08f);
                    grip=grip.Lerp(new(-.136f,.115f+.049f*pull,.526f+lean),press);
                }
                palm=palm.Lerp(grip,Smooth((.83f-p)/.1f));
            }else if(low){
                float depth=.105f+.186f*(i==0?pull:1-pull);
                var reach=new Vector3(side*.158f+.047f*MathF.Cos(p*MathF.Tau),
                                      depth,.529f+.048f*MathF.Sin(p*MathF.Tau));
                if(action=="harvest"){
                    var grip=barrow?cart!.Transform*frame.Transform*new Vector3(side*.249f,.617f,-.613f):
                        basket.Transform*new Vector3(side*.215f,.032f,0);
                    var root=new Vector3(-.106f,0,.515f);
                    root.Y=LocalFloor(root)+.094f;
                    var dest=basket.Transform*new Vector3(-.08f,.127f,0);
                    float u=Smooth((p-.38f)/.34f);
                    var liftTo=root.Lerp(dest,u)+Up*(MathF.Sin(MathF.PI*u)*.224f);
                    float pick=Smooth((p-.15f)/.2f)*Smooth((.885f-p)/.145f);
                    palm=i==0?grip.Lerp(liftTo,pick):grip;
                    if(i==0&&p>=.373f&&p<=.818f&&product!=""){
                        if(!equipment.TryGetValue(product,out var crop))
                            equipment.Add(product,crop=CargoMesh(product,1)!);
                        implement.Mesh=crop;
                        implement.Transform=new(Roll(.33f*u),liftTo-Up*(.036f+.135f*Smooth((p-.72f)/.09f)));
                        implement.Visible=true;
                    }
                }else if(action=="sow"){
                    // Draw seeds with the right hand, then scatter them across the bed.
                    var pinch=packet.Transform*new Vector3(-.052f,.094f,.012f);
                    reach=i==0?pinch.Lerp(reach,Smooth(1.38f-1.35f*pull)):packet.Position;
                }
                if(action!="harvest")palm=palm.Lerp(reach,envelope);
                if(action=="sow"&&i==1)palm=packet.Position;
            }
            var grasp=pair.Grip=blend<1?pair.FromGrip.Lerp(palm,blend):palm;
            gripShift+=(grasp-palm)*.5f;
            Reach(pair.Sleeve,pair.Arm,start,grasp,new Vector3(side*.34f,-.47f,-.83f),.307f,.317f);
        }
        if(blend<1){
            // Belt-to-hand pickup. Both hands and the shared load enter together.
            if(basket.Visible&&!wheeling&&action!="harvest")basket.Position+=gripShift;
            if(watering)can.Position+=gripShift;
            if(dig)hoe.Position+=gripShift;
            if(implement.Visible)implement.Position+=gripShift;
            if(accessory.Visible)accessory.Position+=gripShift;
        }
        SurfaceAction(action,p,envelope);
    }
}
