using Godot;

namespace Tal;

/// <summary>Coop-local flock. The poses have no authority over the animal or inventory records.</summary>
public partial class BirdView : Node3D
{
    // Geometry is modelled in millimetres. Each moving part uses a single vertex-coloured mesh.
    readonly record struct Ring(float Y,float W,float D,float Z=0,float X=0);
    static readonly Vector3 Up=Vector3.Up, Front=Vector3.Back;
    static Basis Pitch(float a)=>new(Vector3.Right,a);
    static Basis Yaw(float a)=>new(Up,a);
    static readonly StandardMaterial3D finish=new(){VertexColorUseAsAlbedo=true,VertexColorIsSrgb=true,
        Roughness=.85f,CullMode=BaseMaterial3D.CullModeEnum.Back};

    sealed class Shape
    {
        readonly List<Vector3> vertices=[], normals=[];
        readonly List<Color> colours=[];
        readonly List<int> indices=[];

        public void Form(string colour,params Ring[] rings)=>Profile(colour,14,rings);
        // Lathe a sequence of offset ellipses, or bend the cross-sections along a feather shaft.
        public void Profile(string colour,int sides,Ring[] rings,bool curve=false)
        {
            var c=new Color(colour);
            int start=vertices.Count;
            for(int j=0;j<rings.Length;j++){
                var r=rings[j];
                var before=rings[Math.Max(0,j-1)];
                var after=rings[Math.Min(rings.Length-1,j+1)];
                var center=new Vector3(r.X,r.Y,r.Z);
                var axis=new Vector3(after.X-before.X,after.Y-before.Y,after.Z-before.Z);
                Vector3 x=Vector3.Right,z=Front;
                if(curve){
                    var tangent=axis.Normalized();
                    z=(MathF.Abs(tangent.X)>.94f?Front:x).Cross(tangent).Normalized();
                    x=tangent.Cross(z);
                }
                for(int i=0;i<sides;i++){
                    var t=i*MathF.Tau/sides;
                    float a=MathF.Sin(t), b=MathF.Cos(t);
                    var p=center+x*(a*r.W)+z*(b*r.D);
                    var up=axis+x*(a*(after.W-before.W))+z*(b*(after.D-before.D));
                    var n=(x*(b*r.W)-z*(a*r.D)).Cross(up).Normalized();
                    vertices.Add(p*.001f);
                    normals.Add(n);
                    colours.Add(c);
                    if(j==0)continue;
                    int l=start+(j-1)*sides+i, right=start+(j-1)*sides+(i+1)%sides;
                    indices.Add(l);indices.Add(l+sides);indices.Add(right);
                    indices.Add(right);indices.Add(l+sides);indices.Add(right+sides);
                }
            }
        }
        public void Oval(string colour,float x,float y,float z,float w,float h,float d,int sides=8)
        {
            Profile(colour,sides,[new(y-h,.05f,.05f,z,x),new(y-h*.72f,w*.7f,d*.7f,z,x),
                new(y,w,d,z,x),new(y+h*.72f,w*.7f,d*.7f,z,x),new(y+h,.05f,.05f,z,x)]);
        }
        public void Shaft(string colour,Vector3 a,Vector3 b,float w,float end)
        {
            Profile(colour,6,[new(a.Y,w,w,a.Z,a.X),new(b.Y,end,end,b.Z,b.X)],true);
        }
        public ArrayMesh Bake()
        {
            using var a=new Godot.Collections.Array();
            a.Resize((int)Mesh.ArrayType.Max);
            a[(int)Mesh.ArrayType.Vertex]=vertices.ToArray();
            a[(int)Mesh.ArrayType.Normal]=normals.ToArray();
            a[(int)Mesh.ArrayType.Color]=colours.ToArray();
            a[(int)Mesh.ArrayType.Index]=indices.ToArray();
            var mesh=new ArrayMesh();
            mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles,a);
            mesh.SurfaceSetMaterial(0,finish);
            return mesh;
        }
    }
    readonly record struct Plumage(string Chest,string Wing,string Covert,string Collar,string Tail);
    static readonly Plumage[] patterns=[
        new("a15a31","763b26","bc713e","d48c46","402b27"),
        new("beaf92","a9977d","cbbc9e","cabc9d","786f64"),
        new("3a4143","202e35","535855","c7a982","203234"),
        new("402e28","813c22","b46229","db8533","163335"),
        new("d6b053","ad7740","cfa34f","debb6b","ad783f"),
        new("a37847","855837","b5884f","c5a268","664a38")
    ];
    sealed record Parts(ArrayMesh Body,ArrayMesh Neck,ArrayMesh Head,ArrayMesh Foot,ArrayMesh[] Wings);
    static readonly Dictionary<int,Parts> forms=[];
    static Parts Model(int variant)
    {
        if(forms.TryGetValue(variant,out var ready))return ready;
        var p=patterns[variant];
        bool chick=variant==4, cock=variant==3, young=variant>=4;
        var body=new Shape();
        Shape[] wings=[new(),new()];
        body.Form(p.Chest,new(-107,2,4,0),new(-92,64,96,6),new(-52,97,145),
            new(-8,108,165,-5),new(38,99,150,-11),new(75,73,118,-19),new(90,35,75,-16),new(94,2,4,-13));
        foreach(int s in new[]{-1,1}){
            body.Oval(p.Chest,s*42,-75,-6,39,48,53);
            var wing=wings[s<0?0:1];
            // Overlapping flight feathers behind each rounded wing.
            for(int i=0;i<5;i++){
                float edge=s*(89+MathF.Sin(i*.67f)*12);
                wing.Profile(i%2==0?p.Wing:p.Tail,8,[
                    new(48,17,24,39,edge*.89f), new(15+i*8,22,25,-40,edge),
                    new(-37+i*21,12,15,-101-i*13,edge*.85f),new(-52+i*22,.1f,.1f,-122-i*14,edge*.65f)
                ],true);
            }
            wing.Oval(p.Wing,s*90,14,2,34,61,97,12);
            wing.Oval(p.Covert,s*91,35,19,32,49,82,12);
            for(int i=0;i<4;i++)wing.Oval(i%2==0?p.Covert:p.Wing,s*119,21+i*6,39-24*i,3,14,12);
        }
        // Short fanned tail on the hens. Paired, longer curved sickles on roosters.
        for(int i=-2;i<=2;i++){
            float x=i*17;
            float top=(chick?80:157)-Math.Abs(i)*15;
            var shade=i%2==0?p.Tail:p.Wing;
            body.Profile(shade,8,[new(0,18,18,-87,x),new(53,26,34,-143,x*1.14f),
                new(top-17,20,16,-202,x*1.43f),new(top,.1f,.1f,-207,x*1.57f)],true);
        }
        if(cock)foreach(int s in new[]{-1,1})for(int i=0;i<3;i++){
            float x=s*(9+i*19),h=206-i*27;
            body.Profile(i==0?"235052":i==1?p.Tail:"31434a",8,[
                new(46,12,19,-102,x),new(h-54,18,21,-160,x*1.12f),new(h-24,18,20,-179,x*1.15f),
                new(h-6,16,19,-198,x*1.18f),new(h,15,17,-217,x*1.21f),
                new(h-1,14,15,-237,x*1.28f),new(h-7,14,12,-252,x*1.34f),
                new(h-24,13,11,-273,x*1.5f),new(h-46,11,10,-288,x*1.58f),
                new(h-71,8,7,-296,x*1.62f),new(h-106,.1f,.1f,-302,x*1.65f)
            ],true);
        }
        var neck=new Shape();
        neck.Form(p.Collar,new(-48,31,42),new(-9,92,87),new(35,81,73,11),new(82,60,55,26),
            new(117,40,44,47),new(145,36,36,63),new(157,9,9,63));
        if(!young)for(int i=0;i<16;i++){
            float x=MathF.Sin(i*MathF.Tau/16),z=MathF.Cos(i*MathF.Tau/16);
            var streak=new Color(p.Collar).Lerp(new Color(p.Wing),i%3==0?.63f:.33f);
            float drop=-27+7*(i%3);
            neck.Profile(streak.ToHtml(false),7,[new(drop,1,1,86*z,93*x),
                new(drop+9,7,6,86*z,93*x),new(23,8,7,76*z+6,80*x),new(96,1,1,40*z+34,49*x)]);
        }
        var head=new Shape();
        head.Form(p.Collar,new(-47,1,1),new(-36,33,40,4),new(-15,43,52,5),new(10,45,54,4),
            new(33,34,44,1),new(44,17,23),new(46,1,1));
        head.Profile("de9c36",10,[new(-5,23,17,42),new(-7,17,11,66),new(-17,.1f,.1f,94)],true);
        head.Profile("9b5521",7,[new(-16,15,7,44),new(-18,.1f,.1f,87)],true);
        foreach(int s in new[]{-1,1}){
            if(!young){
                head.Oval("b43527",s*11,cock?-50:-39,39,9,cock?34:18,16);
                head.Oval("aa3728",s*38,-5,18,10,19,26);
                head.Oval("f1dbc0",s*42,-13,-5,5,11,9);
            }
            head.Oval("d68d30",s*44,6,23,6,10,11);
            head.Oval("141616",s*48,6,24,4,7,7);
            head.Oval("ffefd1",s*51,9,26,2,2,2);
        }
        if(!young){
            head.Oval("b82020",0,43,-5,11,cock?26:14,58,12);
            for(int i=-2;i<=2;i++){
                float y=cock?92:71;
                head.Profile("ce3023",8,[new(38,11,13,16*i),new(51,9,11,16*i-5),
                    new(y-6*Math.Abs(i),1,1,16*i-16)]);
            }
        }
        var foot=new Shape();
        foot.Shaft("bc802e",new(0,6,0),new(0,80,-13),6,9);
        foot.Shaft("c38c38",new(0,80,-13),new(0,162,20),9,15);
        for(int i=-1;i<=1;i++)foot.Shaft("d19a48",new(0,8,0),new(i*27,4,55-Math.Abs(i)*12),5,2);
        foot.Shaft("b37930",new(0,8,0),new(0,4,-23),4,2);
        return forms[variant]=new(body.Bake(),neck.Bake(),head.Bake(),foot.Bake(),[wings[0].Bake(),wings[1].Bake()]);
    }

    static MeshInstance3D Part(Node3D owner,Mesh? mesh,string name,Vector3 position=default)
    {
        var node=new MeshInstance3D{Mesh=mesh,Name=name,Position=position};
        owner.AddChild(node);
        return node;
    }

    // Each short route reserves both ends until landing. Only adjacent, non-crossing
    // routes are used. With twice as many rest points as birds, new arrivals always fit.
    const int Columns=6;
    static Vector3 Point(int i)=>new((i%Columns-2.5f)*.84f+.033f*MathF.Sin(i*1.72f),
        0,(i<Columns?.488f:1.524f)+.082f*MathF.Cos(i*4.25f));
    static readonly Vector3 Nest=new(-1.98f,0,-.224f);
    static float Smooth(float value)
    {
        float t=Math.Clamp(value,0,1);
        return t*t*(3-2*t);
    }

    sealed partial class Actor
    {
        public readonly int Id;
        public readonly Node3D Root;
        readonly MeshInstance3D body,head,neck,left,right;
        readonly Random rng;
        int spot=-1,next=-1,variant=-1;
        float yaw,wait,step,progress,clock,peckAt,scale;
        float Roll(float low,float high)=>Mathf.Lerp(low,high,rng.NextSingle());

        public Actor(BirdView parent,int id)
        {
            Id=id;
            rng=new Random(id^0x2a5a7065);
            clock=Roll(0,15);
            yaw=Roll(-2.2f,2.2f);
            Root=new Node3D{Name="Huhn"+id};
            parent.AddChild(Root);
            for(int i=0;i<2;i++)wings[i]=Part(Root,null,i==0?"Flügel links":"Flügel rechts");
            body=Part(Root,null,"Gefieder");head=Part(Root,null,"Kopf");neck=Part(Root,null,"Hals");
            left=Part(Root,null,"Links");right=Part(Root,null,"Rechts");
        }

        public int Reserved=>spot<0?0:(1<<spot)|(next<0?0:1<<next);

        void Rest()
        {
            bowlChecked=false;
            next=-1;
            progress=0;
            wait=Roll(1.7f,4.7f);
            peckAt=clock+Roll(.36f,wait-.91f);
        }

        public void Update(Bird bird,bool brood,float dt,ref int occupied,Flock family,bool night,bool rain)
        {
            int plumage=bird.Adult?bird.Male?3:Id%3:bird.Growth<Bird.Mature/2?4:5;
            if(variant!=plumage){
                variant=plumage;
                var mesh=Model(variant);
                for(int i=0;i<2;i++)wings[i].Mesh=mesh.Wings[i];
                body.Mesh=mesh.Body;head.Mesh=mesh.Head;neck.Mesh=mesh.Neck;
                left.Mesh=right.Mesh=mesh.Foot;
            }
            float size=bird.Adult?(bird.Male?1.088f:.951f+.011f*(Id%6)):
                .309f+bird.Growth*(.58f/Bird.Mature);
            if(dt==0&&scale==size&&brood==(spot<0))return;
            if(size!=scale){scale=size;Root.Scale=Vector3.One*size;}
            clock+=dt;
            float walk=0;
            if(brood){
                // Incubation reserves the nest. Its egg does not belong to the market stock.
                visit=-1;repose=0;serving=0;sip=contactPhase=0;
                spot=next=-1;
                Root.Position=Nest;
                yaw=.12f;
            }else{
                if(spot<0){
                    spot=rng.Next(Columns*2);
                    while((occupied&(1<<spot))!=0)spot=(spot+1)%(Columns*2);
                    Root.Position=Point(spot);
                    Rest();
                }
                if(Activity(family,night,rain,dt,ref walk)){
                    occupied|=Reserved;
                    Pose(walk,sip,false);
                    return;
                }
                wait-=dt;
                if(wait<=0&&next<0){
                    int first=rng.Next(3);
                    for(int i=0;i<3;i++){
                        int candidate=((i+first)%3) switch {
                            0=>spot%Columns==0?-1:spot-1,
                            1=>spot%Columns==Columns-1?-1:spot+1,
                            _=>spot<Columns?spot+Columns:spot-Columns
                        };
                        if(candidate<0||(occupied&(1<<candidate))!=0)continue;
                        next=candidate;
                        break;
                    }
                    if(next<0)Rest();
                }
                if(next>=0){
                    var a=Point(spot);var b=Point(next);
                    var dir=b-a;
                    float target=MathF.Atan2(dir.X,dir.Z);
                    float turn=Mathf.AngleDifference(yaw,target);
                    float change=Math.Clamp(turn,-dt*4.5f,dt*4.5f);
                    yaw+=change;
                    if(MathF.Abs(turn)>.07f){
                        step+=MathF.Abs(change)*.62f;
                        walk=Smooth(MathF.Abs(turn)*2);
                    }else{
                        progress=Math.Min(1,progress+dt*WalkSpeed()/dir.Length());
                        var newAt=a.Lerp(b,Smooth(progress));
                        step+=newAt.DistanceTo(Root.Position)/(.265f*scale);
                        Root.Position=newAt;
                        walk=Smooth(progress*6)*Smooth((1-progress)*6);
                        if(progress>=1){spot=next;Rest();}
                    }
                }
            }
            occupied|=Reserved;
            float t=clock-peckAt;
            float dip=brood||next>=0||t<0||t>.76f?0:
                Smooth(t/.16f)*Smooth((.76f-t)/.16f)*(.93f-.07f*MathF.Cos((t-.05f)*MathF.Tau/.26f));
            Pose(walk,dip,brood);
        }

        float WalkSpeed()=>.33f+.026f*(Id%5)+.063f*scale;

        void Pose(float walk,float dip,bool brood)
        {
            float beat=step*MathF.Tau;
            float sway=MathF.Sin(beat)*walk;
            float breathing=MathF.Sin(clock*3.1f);
            float tilt=.026f+.203f*dip+.063f*walk;
            float y=brood?.153f:.216f-(variant==4?.001f:.016f)*dip;
            y-=.069f*repose+.009f*soaked;
            var center=new Vector3(sway*.009f,y+.003f*breathing+.004f*MathF.Cos(beat*2)*walk,0);
            Root.Rotation=new(0,yaw,0);
            body.Transform=new(Pitch(tilt)*new Basis(Front,sway*.045f),center);
            Feathers(walk,dip,brood);
            var pivot=body.Transform*new Vector3(0,.024f,.074f);
            float neckPitch=dip*(variant==4?1.72f:1.86f)+.085f*sway+.02f*breathing*(1-dip);
            var look=Yaw((.32f*MathF.Sin(2.23f*clock)+.14f*MathF.Sin(5.8f*clock))*(1-dip));
            look=Yaw(repose*(Id%2==0?1.94f:-1.94f))*look;
            var face=look*Pitch(dip*1.35f+.052f*breathing+.62f*repose)*new Basis(Front,.062f*MathF.Sin(clock*2.7f));
            neckPitch=NeckAngle(neckPitch+repose*1.13f,pivot,face);
            neck.Transform=new(look*Pitch(neckPitch),pivot);
            var headAt=neck.Transform*new Vector3(0,.142f,.063f);
            head.Transform=new(variant==4?face.Scaled(Vector3.One*1.37f):face,headAt);

            left.Visible=right.Visible=!brood&&repose<.83f;
            if(brood)return;
            for(int i=0;i<2;i++){
                var foot=i==0?left:right;
                float cycle=(step+i*.5f)%1,air=MathF.Max(0,cycle*2-1);
                // One half-cycle in ground contact. Derive stride from translation, not elapsed time.
                float forward=cycle<=.5f?.06625f-.265f*cycle:-.06625f+.1325f*Smooth(air);
                foot.Transform=new(Pitch(.16f*MathF.Sin(air*MathF.Tau)*walk),
                    new Vector3((i*2-1)*.041f,.029f*MathF.Sin(air*MathF.PI)*walk,forward*walk));
            }
        }
    }

    static ArrayMesh? fixtures,grain,water,egg;
    static void Equipment()
    {
        if(fixtures!=null)return;
        var straw=new Shape();
        var bowl=new Shape();
        var surface=new Shape();
        var wheat=new Shape();
        var shell=new Shape();
        // Hollow straw basket with interwoven bundles.
        straw.Form("89602d",new(9,.1f,.1f),new(10,193,166),new(87,232,189),new(92,205,163),
            new(49,171,139),new(44,.1f,.1f));
        for(int i=0;i<72;i++){
            float a=i*MathF.Tau/72;
            float y=58+27*MathF.Sin(i*1.89f);
            var start=new Vector3(211*MathF.Sin(a),y,173*MathF.Cos(a));
            var end=new Vector3(226*MathF.Sin(a+.32f),y+23,187*MathF.Cos(a+.32f));
            straw.Shaft((i%3) switch{0=>"deb163",1=>"af7932",_=>"cd9848"},start,end,9,6);
        }
        nestMesh=straw.Bake();
        // Shallow, rolled-rim galvanized dishes. The dark base is visible when empty.
        foreach(float x in new[]{1600,2280}){
            bowl.Profile("7c8b87",24,[new(3,.1f,.1f,-260,x),new(4,215,119,-260,x),
                new(118,257,151,-260,x),new(124,253,148,-260,x),
                new(119,240,136,-260,x),new(20,201,101,-260,x),new(19,.1f,.1f,-260,x)]);
            bowl.Profile("b3c2bb",24,[new(113,255,149,-260,x),new(116,262,156,-260,x),
                new(125,261,155,-260,x),new(128,244,141,-260,x),new(119,240,135,-260,x)]);
        }
        fixtures=bowl.Bake();
        surface.Profile("589eac",24,[new(-8,232,128),new(0,235,132),new(1,.1f,.1f)]);
        water=surface.Bake();
        wheat.Form("be893d",new(-7,234,130),new(1,235,131),new(12,178,94),new(26,.1f,.1f));
        for(int i=0;i<33;i++){
            float t=i*2.40f,r=MathF.Sqrt((i+.5f)/33);
            wheat.Oval(i%2==0?"dba448":"ecc878",205*r*MathF.Sin(t),30-23*r,108*r*MathF.Cos(t),7,6,9,5);
        }
        grain=wheat.Bake();
        shell.Profile("f4dfb6",10,[new(-29,1,1),new(-21,17,17),new(-8,23,23),new(4,22,22),
            new(22,14,14),new(32,1,1)]);
        egg=shell.Bake();
    }

    static ArrayMesh? nestMesh;
    MeshInstance3D? feedLevel;
    MeshInstance3D waterLevel=null!;
    MultiMesh eggs=null!;
    readonly List<Actor> flockView=new(Flock.Capacity);
    void Setup()
    {
        Equipment();
        Part(this,fixtures!,"Tröge");
        var nest=Part(this,nestMesh!,"Legenest",Nest);
        feedLevel=Part(this,grain!,"Weizen");
        waterLevel=Part(this,water!,"Trinkwasser");
        eggs=new MultiMesh{TransformFormat=MultiMesh.TransformFormatEnum.Transform3D,Mesh=egg,
            InstanceCount=Flock.NestCapacity+1,VisibleInstanceCount=0};
        for(int i=0;i<eggs.InstanceCount;i++){
            float angle=2.40f*i, radius=.042f*MathF.Sqrt(i);
            eggs.SetInstanceTransform(i,new Transform3D(Yaw(angle)*Pitch(.67f+MathF.Sin(i)*.45f),
                new Vector3(MathF.Sin(angle)*radius,.073f,MathF.Cos(angle)*radius*.84f)));
        }
        nest.AddChild(new MultiMeshInstance3D{Name="Eier",Multimesh=eggs});
    }
    static void SetLevel(MeshInstance3D item,float x,int units)
    {
        item.Visible=units>0;
        if(!item.Visible)return;
        item.Position=new(x,.021f+.026f*units,-.26f);
        item.Scale=new(.85f+.05f*units,1,.75f+.083f*units);
    }

    internal void Brush(WindField field)
    {
        foreach(var bird in flockView)if(bird.Root.Visible)field.Touch(bird.Root.GlobalPosition,.36f);
    }

    public void Display(Flock flock,float dt,bool night=false,bool rain=false)
    {
        if(feedLevel==null)Setup();
        SetLevel(feedLevel!,1.6f,flock.Feed);
        SetLevel(waterLevel,2.28f,flock.Water);
        eggs.VisibleInstanceCount=flock.Eggs.Count+(flock.Brood>0?1:0);
        int occupied=0;
        for(int i=flockView.Count-1;i>=0;i--){
            var view=flockView[i];
            bool present=false;
            foreach(var bird in flock.Birds)if(bird.Id==view.Id){present=true;break;}
            if(!present){
                view.Root.Hide();view.Root.QueueFree();flockView.RemoveAt(i);
            }else occupied|=view.Reserved;
        }
        foreach(var bird in flock.Birds){
            Actor? view=null;
            foreach(var item in flockView)if(item.Id==bird.Id){view=item;break;}
            if(view==null){view=new Actor(this,bird.Id);flockView.Add(view);}
            view.Update(bird,flock.Brood>0&&bird.Id==flock.BroodMother,dt,ref occupied,flock,night,rain);
        }
    }
}
