using Godot;  // ↳ Importiert Godot

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

/// <summary>Coop-local flock. The poses have no authority over the animal or inventory records.</summary>
public partial class BirdView : Node3D  // ↳ Definiert die Klasse BirdView mit Node3D
{  // ↳ Beginn von BirdView
    // Geometry is modelled in millimetres. Each moving part uses a single vertex-coloured mesh.
    readonly record struct Ring(float Y,float W,float D,float Z=0,float X=0);  // ↳ Definiert den Datensatz Ring
    static readonly Vector3 Up=Vector3.Up, Front=Vector3.Back;  // ↳ Legt Up, Front vom Typ Vector3 an
    static Basis Pitch(float a)=>new(Vector3.Right,a);  // ↳ Pitch liefert eine neue Instanz mit (Vector3.Right,a)
    static Basis Yaw(float a)=>new(Up,a);  // ↳ Yaw liefert eine neue Instanz mit (Up,a)
    static readonly StandardMaterial3D finish=new(){VertexColorUseAsAlbedo=true,VertexColorIsSrgb=true,  // ↳ Initialisiert finish mit eine neue Instanz mit ()
        Roughness=.85f,CullMode=BaseMaterial3D.CullModeEnum.Back};  // ↳ Setzt Roughness auf .85f

    sealed class Shape  // ↳ Definiert die Klasse Shape
    {  // ↳ Beginn von Shape
        readonly List<Vector3> vertices=[], normals=[];  // ↳ Legt vertices, normals vom Typ List<Vector3> an
        readonly List<Color> colours=[];  // ↳ Initialisiert colours mit []
        readonly List<int> indices=[];  // ↳ Initialisiert indices mit []

        public void Form(string colour,params Ring[] rings)=>Profile(colour,14,rings);  // ↳ Form liefert Profile(colour,14,rings)
        // Lathe a sequence of offset ellipses, or bend the cross-sections along a feather shaft.
        public void Profile(string colour,int sides,Ring[] rings,bool curve=false)  // ↳ Definiert die Aktion Profile
        {  // ↳ Beginn von Profile
            var c=new Color(colour);  // ↳ Initialisiert c mit ein neues Objekt vom Typ Color
            int start=vertices.Count;  // ↳ Initialisiert start mit vertices.Count
            for(int j=0;j<rings.Length;j++){  // ↳ Wiederholt den Schritt, solange j<rings.Length
                var r=rings[j];  // ↳ Initialisiert r mit rings[j]
                var before=rings[Math.Max(0,j-1)];  // ↳ Initialisiert before mit rings[Math.Max(0,j-1)]
                var after=rings[Math.Min(rings.Length-1,j+1)];  // ↳ Initialisiert after mit rings[Math.Min(rings.Length-1,j+1)]
                var center=new Vector3(r.X,r.Y,r.Z);  // ↳ Initialisiert center mit ein neues Objekt vom Typ Vector3
                var axis=new Vector3(after.X-before.X,after.Y-before.Y,after.Z-before.Z);  // ↳ Initialisiert axis mit ein neues Objekt vom Typ Vector3
                Vector3 x=Vector3.Right,z=Front;  // ↳ Legt x, z vom Typ Vector3 an
                if(curve){  // ↳ Führt den Zweig aus, wenn curve
                    var tangent=axis.Normalized();  // ↳ Initialisiert tangent mit axis.Normalized()
                    z=(MathF.Abs(tangent.X)>.94f?Front:x).Cross(tangent).Normalized();  // ↳ Setzt z auf (MathF.Abs(tangent.X)>.94f?Front:x).Cross…
                    x=tangent.Cross(z);  // ↳ Setzt x auf tangent.Cross(z)
                }  // ↳ Ende von Bedingung curve
                for(int i=0;i<sides;i++){  // ↳ Wiederholt den Schritt, solange i<sides
                    var t=i*MathF.Tau/sides;  // ↳ Initialisiert t mit i*MathF.Tau/sides
                    float a=MathF.Sin(t), b=MathF.Cos(t);  // ↳ Legt a, b vom Typ float an
                    var p=center+x*(a*r.W)+z*(b*r.D);  // ↳ Initialisiert p mit center+x*(a*r.W)+z*(b*r.D)
                    var up=axis+x*(a*(after.W-before.W))+z*(b*(after.D-before.D));  // ↳ Initialisiert up mit axis+x*(a*(after.W-before.W))+z*(b*(after…
                    var n=(x*(b*r.W)-z*(a*r.D)).Cross(up).Normalized();  // ↳ Initialisiert n mit (x*(b*r.W)-z*(a*r.D)).Cross(up).Normalized…
                    vertices.Add(p*.001f);  // ↳ Ergänzt p*.001f in vertices
                    normals.Add(n);  // ↳ Ergänzt n in normals
                    colours.Add(c);  // ↳ Ergänzt c in colours
                    if(j==0)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls j==0
                    int l=start+(j-1)*sides+i, right=start+(j-1)*sides+(i+1)%sides;  // ↳ Legt l, right vom Typ int an
                    indices.Add(l);indices.Add(l+sides);indices.Add(right);  // ↳ Ergänzt l in indices
                    indices.Add(right);indices.Add(l+sides);indices.Add(right+sides);  // ↳ Ergänzt right in indices
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Profile
        public void Oval(string colour,float x,float y,float z,float w,float h,float d,int sides=8)  // ↳ Definiert die Aktion Oval
        {  // ↳ Beginn von Oval
            Profile(colour,sides,[new(y-h,.05f,.05f,z,x),new(y-h*.72f,w*.7f,d*.7f,z,x),  // ↳ Ruft Profile auf
                new(y,w,d,z,x),new(y+h*.72f,w*.7f,d*.7f,z,x),new(y+h,.05f,.05f,z,x)]);  // ↳ Ergänzt die Argumente von Profile
        }  // ↳ Ende von Oval
        public void Shaft(string colour,Vector3 a,Vector3 b,float w,float end)  // ↳ Definiert die Aktion Shaft
        {  // ↳ Beginn von Shaft
            Profile(colour,6,[new(a.Y,w,w,a.Z,a.X),new(b.Y,end,end,b.Z,b.X)],true);  // ↳ Ruft Profile auf
        }  // ↳ Ende von Shaft
        public ArrayMesh Bake()  // ↳ Definiert Bake mit Rückgabetyp ArrayMesh
        {  // ↳ Beginn von Bake
            using var a=new Godot.Collections.Array();  // ↳ Initialisiert a mit ein neues Objekt vom Typ Godot.Collections.Array
            a.Resize((int)Mesh.ArrayType.Max);  // ↳ Ruft a.Resize auf
            a[(int)Mesh.ArrayType.Vertex]=vertices.ToArray();  // ↳ Setzt a[(int)Mesh.ArrayType.Vertex] auf ein Array aus vertices
            a[(int)Mesh.ArrayType.Normal]=normals.ToArray();  // ↳ Setzt a[(int)Mesh.ArrayType.Normal] auf ein Array aus normals
            a[(int)Mesh.ArrayType.Color]=colours.ToArray();  // ↳ Setzt a[(int)Mesh.ArrayType.Color] auf ein Array aus colours
            a[(int)Mesh.ArrayType.Index]=indices.ToArray();  // ↳ Setzt a[(int)Mesh.ArrayType.Index] auf ein Array aus indices
            var mesh=new ArrayMesh();  // ↳ Initialisiert mesh mit ein neues Objekt vom Typ ArrayMesh
            mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles,a);  // ↳ Ruft mesh.AddSurfaceFromArrays auf
            mesh.SurfaceSetMaterial(0,finish);  // ↳ Ruft mesh.SurfaceSetMaterial auf
            return mesh;  // ↳ Liefert mesh
        }  // ↳ Ende von Bake
    }  // ↳ Ende von Shape
    readonly record struct Plumage(string Chest,string Wing,string Covert,string Collar,string Tail);  // ↳ Definiert den Datensatz Plumage
    static readonly Plumage[] patterns=[  // ↳ Initialisiert patterns mit [ new("a15a31","763b26","bc713e","d48c46"…
        new("a15a31","763b26","bc713e","d48c46","402b27"),  // ↳ Ergänzt das Feld patterns
        new("beaf92","a9977d","cbbc9e","cabc9d","786f64"),  // ↳ Ergänzt das Feld patterns
        new("3a4143","202e35","535855","c7a982","203234"),  // ↳ Ergänzt das Feld patterns
        new("402e28","813c22","b46229","db8533","163335"),  // ↳ Ergänzt das Feld patterns
        new("d6b053","ad7740","cfa34f","debb6b","ad783f"),  // ↳ Ergänzt das Feld patterns
        new("a37847","855837","b5884f","c5a268","664a38")  // ↳ Ergänzt das Feld patterns
    ];  // ↳ Ergänzt das Feld patterns
    sealed record Parts(ArrayMesh Body,ArrayMesh Neck,ArrayMesh Head,ArrayMesh Foot,ArrayMesh[] Wings);  // ↳ Definiert den Datensatz Parts
    static readonly Dictionary<int,Parts> forms=[];  // ↳ Initialisiert forms mit []
    static Parts Model(int variant)  // ↳ Definiert Model mit Rückgabetyp Parts
    {  // ↳ Beginn von Model
        if(forms.TryGetValue(variant,out var ready))return ready;  // ↳ Liefert ready, falls forms.TryGetValue(variant,out var ready)
        var p=patterns[variant];  // ↳ Initialisiert p mit patterns[variant]
        bool chick=variant==4, cock=variant==3, young=variant>=4;  // ↳ Legt chick, cock, young vom Typ bool an
        var body=new Shape();  // ↳ Initialisiert body mit ein neues Objekt vom Typ Shape
        Shape[] wings=[new(),new()];  // ↳ Initialisiert wings mit [new(),new()]
        body.Form(p.Chest,new(-107,2,4,0),new(-92,64,96,6),new(-52,97,145),  // ↳ Ruft body.Form auf
            new(-8,108,165,-5),new(38,99,150,-11),new(75,73,118,-19),new(90,35,75,-16),new(94,2,4,-13));  // ↳ Übergibt new(-8,108,165,-5)
        foreach(int s in new[]{-1,1}){  // ↳ Verarbeitet jedes s aus new[]{-1,1}
            body.Oval(p.Chest,s*42,-75,-6,39,48,53);  // ↳ Ruft body.Oval auf
            var wing=wings[s<0?0:1];  // ↳ Initialisiert wing mit wings[s<0?0:1]
            // Overlapping flight feathers behind each rounded wing.
            for(int i=0;i<5;i++){  // ↳ Wiederholt den Schritt, solange i<5
                float edge=s*(89+MathF.Sin(i*.67f)*12);  // ↳ Initialisiert edge mit s*(89+MathF.Sin(i*.67f)*12)
                wing.Profile(i%2==0?p.Wing:p.Tail,8,[  // ↳ Ruft wing.Profile auf
                    new(48,17,24,39,edge*.89f), new(15+i*8,22,25,-40,edge),  // ↳ Ergänzt die Argumente von wing.Profile
                    new(-37+i*21,12,15,-101-i*13,edge*.85f),new(-52+i*22,.1f,.1f,-122-i*14,edge*.65f)  // ↳ Ergänzt die Argumente von wing.Profile
                ],true);  // ↳ Ergänzt die Argumente von wing.Profile
            }  // ↳ Ende von Zählschleife
            wing.Oval(p.Wing,s*90,14,2,34,61,97,12);  // ↳ Ruft wing.Oval auf
            wing.Oval(p.Covert,s*91,35,19,32,49,82,12);  // ↳ Ruft wing.Oval auf
            for(int i=0;i<4;i++)wing.Oval(i%2==0?p.Covert:p.Wing,s*119,21+i*6,39-24*i,3,14,12);  // ↳ Wiederholt den Schritt, solange i<4
        }  // ↳ Ende von Schleife über new[]{-1,1}
        // Short fanned tail on the hens. Paired, longer curved sickles on roosters.
        for(int i=-2;i<=2;i++){  // ↳ Wiederholt den Schritt, solange i<=2
            float x=i*17;  // ↳ Initialisiert x mit i*17
            float top=(chick?80:157)-Math.Abs(i)*15;  // ↳ Initialisiert top mit (chick?80:157)-Math.Abs(i)*15
            var shade=i%2==0?p.Tail:p.Wing;  // ↳ Initialisiert shade mit je nach i%2==0 entweder p.Tail oder p.Wing
            body.Profile(shade,8,[new(0,18,18,-87,x),new(53,26,34,-143,x*1.14f),  // ↳ Ruft body.Profile auf
                new(top-17,20,16,-202,x*1.43f),new(top,.1f,.1f,-207,x*1.57f)],true);  // ↳ Ergänzt die Argumente von body.Profile
        }  // ↳ Ende von Zählschleife
        if(cock)foreach(int s in new[]{-1,1})for(int i=0;i<3;i++){  // ↳ Führt den Zweig aus, wenn cock
            float x=s*(9+i*19),h=206-i*27;  // ↳ Legt x, h vom Typ float an
            body.Profile(i==0?"235052":i==1?p.Tail:"31434a",8,[  // ↳ Ruft body.Profile auf
                new(46,12,19,-102,x),new(h-54,18,21,-160,x*1.12f),new(h-24,18,20,-179,x*1.15f),  // ↳ Ergänzt die Argumente von body.Profile
                new(h-6,16,19,-198,x*1.18f),new(h,15,17,-217,x*1.21f),  // ↳ Ergänzt die Argumente von body.Profile
                new(h-1,14,15,-237,x*1.28f),new(h-7,14,12,-252,x*1.34f),  // ↳ Ergänzt die Argumente von body.Profile
                new(h-24,13,11,-273,x*1.5f),new(h-46,11,10,-288,x*1.58f),  // ↳ Ergänzt die Argumente von body.Profile
                new(h-71,8,7,-296,x*1.62f),new(h-106,.1f,.1f,-302,x*1.65f)  // ↳ Ergänzt die Argumente von body.Profile
            ],true);  // ↳ Ergänzt die Argumente von body.Profile
        }  // ↳ Ende von Zählschleife
        var neck=new Shape();  // ↳ Initialisiert neck mit ein neues Objekt vom Typ Shape
        neck.Form(p.Collar,new(-48,31,42),new(-9,92,87),new(35,81,73,11),new(82,60,55,26),  // ↳ Ruft neck.Form auf
            new(117,40,44,47),new(145,36,36,63),new(157,9,9,63));  // ↳ Übergibt new(117,40,44,47)
        if(!young)for(int i=0;i<16;i++){  // ↳ Führt den Zweig aus, wenn !young
            float x=MathF.Sin(i*MathF.Tau/16),z=MathF.Cos(i*MathF.Tau/16);  // ↳ Legt x, z vom Typ float an
            var streak=new Color(p.Collar).Lerp(new Color(p.Wing),i%3==0?.63f:.33f);  // ↳ Initialisiert streak mit new Color(p.Collar).Lerp(new Color(p.Wing)…
            float drop=-27+7*(i%3);  // ↳ Initialisiert drop mit -27+7*(i%3)
            neck.Profile(streak.ToHtml(false),7,[new(drop,1,1,86*z,93*x),  // ↳ Ruft neck.Profile auf
                new(drop+9,7,6,86*z,93*x),new(23,8,7,76*z+6,80*x),new(96,1,1,40*z+34,49*x)]);  // ↳ Ergänzt die Argumente von neck.Profile
        }  // ↳ Ende von Zählschleife
        var head=new Shape();  // ↳ Initialisiert head mit ein neues Objekt vom Typ Shape
        head.Form(p.Collar,new(-47,1,1),new(-36,33,40,4),new(-15,43,52,5),new(10,45,54,4),  // ↳ Ruft head.Form auf
            new(33,34,44,1),new(44,17,23),new(46,1,1));  // ↳ Übergibt new(33,34,44,1)
        head.Profile("de9c36",10,[new(-5,23,17,42),new(-7,17,11,66),new(-17,.1f,.1f,94)],true);  // ↳ Ruft head.Profile auf
        head.Profile("9b5521",7,[new(-16,15,7,44),new(-18,.1f,.1f,87)],true);  // ↳ Ruft head.Profile auf
        foreach(int s in new[]{-1,1}){  // ↳ Verarbeitet jedes s aus new[]{-1,1}
            if(!young){  // ↳ Führt den Zweig aus, wenn !young
                head.Oval("b43527",s*11,cock?-50:-39,39,9,cock?34:18,16);  // ↳ Ruft head.Oval auf
                head.Oval("aa3728",s*38,-5,18,10,19,26);  // ↳ Ruft head.Oval auf
                head.Oval("f1dbc0",s*42,-13,-5,5,11,9);  // ↳ Ruft head.Oval auf
            }  // ↳ Ende von Bedingung !young
            head.Oval("d68d30",s*44,6,23,6,10,11);  // ↳ Ruft head.Oval auf
            head.Oval("141616",s*48,6,24,4,7,7);  // ↳ Ruft head.Oval auf
            head.Oval("ffefd1",s*51,9,26,2,2,2);  // ↳ Ruft head.Oval auf
        }  // ↳ Ende von Schleife über new[]{-1,1}
        if(!young){  // ↳ Führt den Zweig aus, wenn !young
            head.Oval("b82020",0,43,-5,11,cock?26:14,58,12);  // ↳ Ruft head.Oval auf
            for(int i=-2;i<=2;i++){  // ↳ Wiederholt den Schritt, solange i<=2
                float y=cock?92:71;  // ↳ Initialisiert y mit je nach cock entweder 92 oder 71
                head.Profile("ce3023",8,[new(38,11,13,16*i),new(51,9,11,16*i-5),  // ↳ Ruft head.Profile auf
                    new(y-6*Math.Abs(i),1,1,16*i-16)]);  // ↳ Ergänzt die Argumente von head.Profile
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Bedingung !young
        var foot=new Shape();  // ↳ Initialisiert foot mit ein neues Objekt vom Typ Shape
        foot.Shaft("bc802e",new(0,6,0),new(0,80,-13),6,9);  // ↳ Ruft foot.Shaft auf
        foot.Shaft("c38c38",new(0,80,-13),new(0,162,20),9,15);  // ↳ Ruft foot.Shaft auf
        for(int i=-1;i<=1;i++)foot.Shaft("d19a48",new(0,8,0),new(i*27,4,55-Math.Abs(i)*12),5,2);  // ↳ Wiederholt den Schritt, solange i<=1
        foot.Shaft("b37930",new(0,8,0),new(0,4,-23),4,2);  // ↳ Ruft foot.Shaft auf
        return forms[variant]=new(body.Bake(),neck.Bake(),head.Bake(),foot.Bake(),[wings[0].Bake(),wings[1].Bake()]);  // ↳ Liefert forms[variant]=new(body.Bake(),neck.Bake()…
    }  // ↳ Ende von Model

    static MeshInstance3D Part(Node3D owner,Mesh? mesh,string name,Vector3 position=default)  // ↳ Definiert Part mit Rückgabetyp MeshInstance3D
    {  // ↳ Beginn von Part
        var node=new MeshInstance3D{Mesh=mesh,Name=name,Position=position};  // ↳ Initialisiert node mit ein neues Objekt vom Typ MeshInstance3D
        owner.AddChild(node);  // ↳ Hängt node in den Szenenbaum ein
        return node;  // ↳ Liefert node
    }  // ↳ Ende von Part

    // Each short route reserves both ends until landing. Only adjacent, non-crossing
    // routes are used. With twice as many rest points as birds, new arrivals always fit.
    const int Columns=6;  // ↳ Initialisiert Columns mit 6
    static Vector3 Point(int i)=>new((i%Columns-2.5f)*.84f+.033f*MathF.Sin(i*1.72f),  // ↳ Point liefert eine neue Instanz mit ((i%Columns-2.5f)*.84f+.033f*MathF.Sin(i*1…
        0,(i<Columns?.488f:1.524f)+.082f*MathF.Cos(i*4.25f));  // ↳ Übergibt 0
    static readonly Vector3 Nest=new(-1.98f,0,-.224f);  // ↳ Initialisiert Nest mit eine neue Instanz mit (-1.98f,0,-.224f)
    static float Smooth(float value)  // ↳ Definiert Smooth mit Rückgabetyp float
    {  // ↳ Beginn von Smooth
        float t=Math.Clamp(value,0,1);  // ↳ Initialisiert t mit den begrenzten Wert aus (value,0,1)
        return t*t*(3-2*t);  // ↳ Liefert t*t*(3-2*t)
    }  // ↳ Ende von Smooth

    sealed partial class Actor  // ↳ Definiert die Klasse Actor
    {  // ↳ Beginn von Actor
        public readonly int Id;  // ↳ Legt Id vom Typ int an
        public readonly Node3D Root;  // ↳ Legt Root vom Typ Node3D an
        readonly MeshInstance3D body,head,neck,left,right;  // ↳ Legt body, head, neck, left, right vom Typ MeshInstance3D an
        readonly Random rng;  // ↳ Legt rng vom Typ Random an
        int spot=-1,next=-1,variant=-1;  // ↳ Legt spot, next, variant vom Typ int an
        float yaw,wait,step,progress,clock,peckAt,scale;  // ↳ Legt yaw, wait, step, progress, clock, peckAt, scale vom Typ float an
        float Roll(float low,float high)=>Mathf.Lerp(low,high,rng.NextSingle());  // ↳ Roll liefert Mathf.Lerp(low,high,rng.NextSingle())

        public Actor(BirdView parent,int id)  // ↳ Initialisiert eine Instanz von Actor
        {  // ↳ Beginn von Actor
            Id=id;  // ↳ Setzt Id auf id
            rng=new Random(id^0x2a5a7065);  // ↳ Setzt rng auf ein neues Objekt vom Typ Random
            clock=Roll(0,15);  // ↳ Setzt clock auf Roll(0,15)
            yaw=Roll(-2.2f,2.2f);  // ↳ Setzt yaw auf Roll(-2.2f,2.2f)
            Root=new Node3D{Name="Huhn"+id};  // ↳ Setzt Root auf ein neues Objekt vom Typ Node3D
            parent.AddChild(Root);  // ↳ Hängt Root in den Szenenbaum ein
            for(int i=0;i<2;i++)wings[i]=Part(Root,null,i==0?"Flügel links":"Flügel rechts");  // ↳ Wiederholt den Schritt, solange i<2
            body=Part(Root,null,"Gefieder");head=Part(Root,null,"Kopf");neck=Part(Root,null,"Hals");  // ↳ Setzt body auf Part(Root,null,"Gefieder")
            left=Part(Root,null,"Links");right=Part(Root,null,"Rechts");  // ↳ Setzt left auf Part(Root,null,"Links")
        }  // ↳ Ende von Actor

        public int Reserved=>spot<0?0:(1<<spot)|(next<0?0:1<<next);  // ↳ Reserved liefert je nach spot<0 entweder 0 oder (1<<spot)|…

        void Rest()  // ↳ Definiert die Aktion Rest
        {  // ↳ Beginn von Rest
            bowlChecked=false;  // ↳ Setzt bowlChecked auf false
            next=-1;  // ↳ Setzt next auf -1
            progress=0;  // ↳ Setzt progress auf 0
            wait=Roll(1.7f,4.7f);  // ↳ Setzt wait auf Roll(1.7f,4.7f)
            peckAt=clock+Roll(.36f,wait-.91f);  // ↳ Setzt peckAt auf clock+Roll(.36f,wait-.91f)
            Plan();  // ↳ Gewohnheit für die Rast wählen: Scharren, Putzen, Flügelschlagen und mehr (HenHabits.cs)
        }  // ↳ Ende von Rest

        public void Update(Bird bird,bool brood,float dt,ref int occupied,Flock family,bool night,bool rain)  // ↳ Definiert die Aktion Update
        {  // ↳ Beginn von Update
            int plumage=bird.Adult?bird.Male?3:Id%3:bird.Growth<Bird.Mature/2?4:5;  // ↳ Initialisiert plumage mit je nach bird.Adult entweder bird.Male?3:Id%3 oder bird.Growth<Bird…
            if(variant!=plumage){  // ↳ Führt den Zweig aus, wenn variant!=plumage
                variant=plumage;  // ↳ Setzt variant auf plumage
                var mesh=Model(variant);  // ↳ Initialisiert mesh mit Model(variant)
                for(int i=0;i<2;i++)wings[i].Mesh=mesh.Wings[i];  // ↳ Wiederholt den Schritt, solange i<2
                body.Mesh=mesh.Body;head.Mesh=mesh.Head;neck.Mesh=mesh.Neck;  // ↳ Setzt body.Mesh auf mesh.Body
                left.Mesh=right.Mesh=mesh.Foot;  // ↳ Setzt left.Mesh auf right.Mesh=mesh.Foot
            }  // ↳ Ende von Bedingung variant!=plumage
            float size=bird.Adult?(bird.Male?1.088f:.951f+.011f*(Id%6)):  // ↳ Initialisiert size mit je nach bird.Adult entweder (bird.Male?1… oder .309f+bird…
                .309f+bird.Growth*(.58f/Bird.Mature);  // ↳ Verknüpft die Teilausdrücke mit +
            if(dt==0&&scale==size&&brood==(spot<0))return;  // ↳ Beendet den Aufruf, falls dt==0&&scale==size&&brood==(spot<0)
            if(size!=scale){scale=size;Root.Scale=Vector3.One*size;}  // ↳ Führt den Zweig aus, wenn size!=scale
            clock+=dt;  // ↳ Ergänzt clock um dt
            Tick(dt,night,brood);  // ↳ Wetterhaltung, Blicke, Hahnenschrei und Gewohnheit fortschreiben (HenHabits.cs)
            float walk=0;  // ↳ Initialisiert walk mit 0
            if(brood){  // ↳ Führt den Zweig aus, wenn brood
                // Incubation reserves the nest. Its egg does not belong to the market stock.
                visit=-1;repose=0;serving=0;sip=contactPhase=0;  // ↳ Setzt visit auf -1
                spot=next=-1;  // ↳ Setzt spot auf next=-1
                Root.Position=Nest;  // ↳ Setzt Root.Position auf Nest
                yaw=.12f;  // ↳ Setzt yaw auf .12f
            }else{  // ↳ Ende von Bedingung brood
                if(spot<0){  // ↳ Führt den Zweig aus, wenn spot<0
                    spot=rng.Next(Columns*2);  // ↳ Setzt spot auf rng.Next(Columns*2)
                    while((occupied&(1<<spot))!=0)spot=(spot+1)%(Columns*2);  // ↳ Wiederholt den Block, solange (occupied&(1<<spot))!=0
                    Root.Position=Point(spot);  // ↳ Setzt Root.Position auf Point(spot)
                    Rest();  // ↳ Ruft Rest auf
                }  // ↳ Ende von Bedingung spot<0
                if(Activity(family,night,rain,dt,ref walk)){  // ↳ Führt den Zweig aus, wenn Activity(family,night,rain,dt,ref walk)
                    occupied|=Reserved;  // ↳ Aktualisiert occupied über |= mit Reserved
                    Pose(walk,sip,false);  // ↳ Ruft Pose auf
                    return;  // ↳ Beendet den Aufruf
                }  // ↳ Ende von Bedingung Activity(family,night,rain,dt…
                wait-=dt;  // ↳ Zieht dt von wait ab
                if(wait<=0&&next<0){  // ↳ Führt den Zweig aus, wenn wait<=0&&next<0
                    int first=rng.Next(3);  // ↳ Initialisiert first mit rng.Next(3)
                    for(int i=0;i<3;i++){  // ↳ Wiederholt den Schritt, solange i<3
                        int candidate=((i+first)%3) switch {  // ↳ Initialisiert candidate mit den passenden Fall für ((i+first)%3)
                            0=>spot%Columns==0?-1:spot-1,  // ↳ Für 0 gilt je nach spot%Columns==0 entweder -1 oder spot-1
                            1=>spot%Columns==Columns-1?-1:spot+1,  // ↳ Für 1 gilt je nach spot%Columns==Columns-1 entweder -1 oder spot+1
                            _=>spot<Columns?spot+Columns:spot-Columns  // ↳ Für _ gilt je nach spot<Columns entweder spot+Columns oder spot-Columns
                        };  // ↳ Ende von Zählschleife
                        if(candidate<0||(occupied&(1<<candidate))!=0)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls candidate<0||(occupied&(1<<candidate))!…
                        next=candidate;  // ↳ Setzt next auf candidate
                        break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
                    }  // ↳ Ende von Zählschleife
                    if(next<0)Rest();  // ↳ Ruft Rest auf, falls next<0
                }  // ↳ Ende von Bedingung wait<=0&&next<0
                if(next>=0){  // ↳ Führt den Zweig aus, wenn next>=0
                    var a=Point(spot);var b=Point(next);  // ↳ Initialisiert a mit Point(spot)
                    var dir=b-a;  // ↳ Initialisiert dir mit b-a
                    float target=MathF.Atan2(dir.X,dir.Z);  // ↳ Initialisiert target mit MathF.Atan2(dir.X,dir.Z)
                    float turn=Mathf.AngleDifference(yaw,target);  // ↳ Initialisiert turn mit Mathf.AngleDifference(yaw,target)
                    float change=Math.Clamp(turn,-dt*4.5f,dt*4.5f);  // ↳ Initialisiert change mit den begrenzten Wert aus (turn,-dt*4.5f,dt*4.5f)
                    yaw+=change;  // ↳ Ergänzt yaw um change
                    if(MathF.Abs(turn)>.07f){  // ↳ Führt den Zweig aus, wenn MathF.Abs(turn)>.07f
                        step+=MathF.Abs(change)*.62f;  // ↳ Ergänzt step um MathF.Abs(change)*.62f
                        walk=Smooth(MathF.Abs(turn)*2);  // ↳ Setzt walk auf Smooth(MathF.Abs(turn)*2)
                    }else{  // ↳ Ende von Bedingung MathF.Abs(turn)>.07f
                        progress=Math.Min(1,progress+dt*WalkSpeed()/dir.Length());  // ↳ Setzt progress auf den kleineren Wert aus (1,progress+dt*WalkSpeed()/dir.Length())
                        var newAt=a.Lerp(b,Smooth(progress));  // ↳ Initialisiert newAt mit a.Lerp(b,Smooth(progress))
                        step+=newAt.DistanceTo(Root.Position)/(.265f*scale);  // ↳ Ergänzt step um newAt.DistanceTo(Root.Position…
                        Root.Position=newAt;  // ↳ Setzt Root.Position auf newAt
                        walk=Smooth(progress*6)*Smooth((1-progress)*6);  // ↳ Setzt walk auf Smooth(progress*6)*Smooth((1-progress)*6)
                        if(progress>=1){spot=next;Rest();}  // ↳ Führt den Zweig aus, wenn progress>=1
                    }  // ↳ Ende von Alternativzweig
                }  // ↳ Ende von Bedingung next>=0
            }  // ↳ Ende von Alternativzweig
            occupied|=Reserved;  // ↳ Aktualisiert occupied über |= mit Reserved
            float t=clock-peckAt;  // ↳ Initialisiert t mit clock-peckAt
            float dip=brood||next>=0||t<0||t>.76f?0:  // ↳ Initialisiert dip mit je nach brood||next>=0||t<0||t>… entweder 0 oder Smooth(t/.16f…
                Smooth(t/.16f)*Smooth((.76f-t)/.16f)*(.93f-.07f*MathF.Cos((t-.05f)*MathF.Tau/.26f));  // ↳ Verknüpft die Teilausdrücke mit *
            Pose(walk,dip,brood);  // ↳ Ruft Pose auf
        }  // ↳ Ende von Update

        float WalkSpeed()=>.33f+.026f*(Id%5)+.063f*scale;  // ↳ WalkSpeed liefert .33f+.026f*(Id%5)+.063f*scale

        void Pose(float walk,float dip,bool brood)  // ↳ Definiert die Aktion Pose
        {  // ↳ Beginn von Pose
            walk=Math.Max(walk,gait.Shuffle);dip=Math.Max(dip,gait.Dip);  // ↳ Trippeln und Pickstöße der Gewohnheit
            float beat=step*MathF.Tau;  // ↳ Initialisiert beat mit step*MathF.Tau
            float sway=MathF.Sin(beat)*walk;  // ↳ Initialisiert sway mit MathF.Sin(beat)*walk
            float breathing=MathF.Sin(clock*3.1f);  // ↳ Initialisiert breathing mit MathF.Sin(clock*3.1f)
            float tilt=.026f+.203f*dip+.063f*walk+gait.Tilt;  // ↳ Neigung nach vorn beim Picken, Gehen und in der Gewohnheit
            float y=brood?.153f:.216f-(variant==4?.001f:.016f)*dip;  // ↳ Initialisiert y mit je nach brood entweder .153f oder .216f-(variant=…
            y-=.069f*repose+.009f*soaked+gait.Lower-gait.Lift;  // ↳ Tiefer im Schlaf, nass, im Sandbad und höher beim Aufrichten
            var center=new Vector3(sway*.009f+gait.Shift,y+.003f*breathing+.004f*MathF.Cos(beat*2)*walk,0);  // ↳ Körpermitte, auf einem Bein über das Standbein verlagert
            Root.Rotation=new(0,yaw,0);  // ↳ Setzt Root.Rotation auf eine neue Instanz mit (0,yaw,0)
            body.Transform=new(Pitch(tilt)*new Basis(Front,sway*.045f+gait.Lean)*Fluff,center);  // ↳ Körper geneigt, zur Seite gelegt und bei Kälte aufgeplustert
            Feathers(walk,dip,brood);  // ↳ Ruft Feathers auf
            var pivot=body.Transform*new Vector3(0,.024f,.074f);  // ↳ Initialisiert pivot mit body.Transform*new Vector3(0,.024f,.074f)
            float neckPitch=dip*(variant==4?1.72f:1.86f)+.085f*sway+.02f*breathing*(1-dip)+gait.NeckPitch;  // ↳ Initialisiert neckPitch mit dip*(variant==4?1.72f:1.86f)+.085f*sway+…
            var look=Yaw(gait.NeckYaw+glanceYaw*(1-dip)*(1-gait.Busy)*(1-repose));  // ↳ Ruckartige Blicke, außer beim Picken, in einer Gewohnheit mit dem Kopf und im Schlaf
            look=Yaw(repose*(Id%2==0?1.94f:-1.94f))*look;  // ↳ Setzt look auf Yaw(repose*(Id%2==0?1.94f:-1.94f))*look
            var face=look*Yaw(gait.HeadYaw)*Pitch(dip*1.35f+.052f*breathing+.62f*repose+gait.FacePitch)*  // ↳ Kopf zum Boden, zum Flügel oder zum Himmel
                new Basis(Front,cock*(1-gait.Busy)*(1-repose)+.025f*MathF.Sin(clock*2.7f)+gait.FaceRoll);  // ↳ Kopf schräg gelegt, um mit einem Auge zu schauen
            neckPitch=NeckAngle(neckPitch+repose*1.13f,pivot,face);  // ↳ Setzt neckPitch auf NeckAngle(neckPitch+repose*1.13f,pivot…
            var headAt=Reach(look,neckPitch,pivot,dip);  // ↳ Hals mit Kopfnicken beim Gehen und eingezogen bei Kälte, Kopf am Halsende (HenHabits.cs)
            head.Transform=new(variant==4?face.Scaled(Vector3.One*1.37f):face,headAt);  // ↳ Setzt head.Transform auf eine neue Instanz mit (variant==4?face.Scaled(Vector3.One*1.37f…

            left.Visible=right.Visible=!brood&&repose<.83f&&gait.Lower<.055f;  // ↳ Füße verschwinden beim Brüten, im Schlaf und im Sandbad unter dem Gefieder
            if(brood)return;  // ↳ Beendet den Aufruf, falls brood
            for(int i=0;i<2;i++){  // ↳ Wiederholt den Schritt, solange i<2
                var foot=i==0?left:right;  // ↳ Initialisiert foot mit je nach i==0 entweder left oder right
                float cycle=(step+i*.5f)%1,air=MathF.Max(0,cycle*2-1);  // ↳ Legt cycle, air vom Typ float an
                // One half-cycle in ground contact. Derive stride from translation, not elapsed time.
                float forward=cycle<=.5f?.06625f-.265f*cycle:-.06625f+.1325f*Smooth(air);  // ↳ Initialisiert forward mit je nach cycle<=.5f entweder .06625f-… oder -.06625f+…
                foot.Transform=new(Pitch(.16f*MathF.Sin(air*MathF.Tau)*walk),  // ↳ Setzt foot.Transform auf eine neue Instanz mit (Pitch(.16f*MathF.Sin(air*MathF.Tau)*walk)…
                    new Vector3((i*2-1)*.041f,.029f*MathF.Sin(air*MathF.PI)*walk,forward*walk));  // ↳ Übergibt new Vector3((i*2-1)*.041f,.029f*MathF.Sin…
                foot.Transform=Leg(i,foot.Transform);  // ↳ Scharren, Strecken und angezogenes Bein ersetzen den Schritt (HenHabits.cs)
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Pose
    }  // ↳ Ende von Actor

    static ArrayMesh? fixtures,grain,water,egg;  // ↳ Legt fixtures, grain, water, egg vom Typ ArrayMesh? an
    static void Equipment()  // ↳ Definiert die Aktion Equipment
    {  // ↳ Beginn von Equipment
        if(fixtures!=null)return;  // ↳ Beendet den Aufruf, falls fixtures!=null
        var straw=new Shape();  // ↳ Initialisiert straw mit ein neues Objekt vom Typ Shape
        var bowl=new Shape();  // ↳ Initialisiert bowl mit ein neues Objekt vom Typ Shape
        var surface=new Shape();  // ↳ Initialisiert surface mit ein neues Objekt vom Typ Shape
        var wheat=new Shape();  // ↳ Initialisiert wheat mit ein neues Objekt vom Typ Shape
        var shell=new Shape();  // ↳ Initialisiert shell mit ein neues Objekt vom Typ Shape
        // Hollow straw basket with interwoven bundles.
        straw.Form("89602d",new(9,.1f,.1f),new(10,193,166),new(87,232,189),new(92,205,163),  // ↳ Ruft straw.Form auf
            new(49,171,139),new(44,.1f,.1f));  // ↳ Übergibt new(49,171,139)
        for(int i=0;i<72;i++){  // ↳ Wiederholt den Schritt, solange i<72
            float a=i*MathF.Tau/72;  // ↳ Initialisiert a mit i*MathF.Tau/72
            float y=58+27*MathF.Sin(i*1.89f);  // ↳ Initialisiert y mit 58+27*MathF.Sin(i*1.89f)
            var start=new Vector3(211*MathF.Sin(a),y,173*MathF.Cos(a));  // ↳ Initialisiert start mit ein neues Objekt vom Typ Vector3
            var end=new Vector3(226*MathF.Sin(a+.32f),y+23,187*MathF.Cos(a+.32f));  // ↳ Initialisiert end mit ein neues Objekt vom Typ Vector3
            straw.Shaft((i%3) switch{0=>"deb163",1=>"af7932",_=>"cd9848"},start,end,9,6);  // ↳ Ruft straw.Shaft auf
        }  // ↳ Ende von Zählschleife
        nestMesh=straw.Bake();  // ↳ Setzt nestMesh auf straw.Bake()
        // Shallow, rolled-rim galvanized dishes. The dark base is visible when empty.
        foreach(float x in new[]{1600,2280}){  // ↳ Verarbeitet jedes x aus new[]{1600,2280}
            bowl.Profile("7c8b87",24,[new(3,.1f,.1f,-260,x),new(4,215,119,-260,x),  // ↳ Ruft bowl.Profile auf
                new(118,257,151,-260,x),new(124,253,148,-260,x),  // ↳ Ergänzt die Argumente von bowl.Profile
                new(119,240,136,-260,x),new(20,201,101,-260,x),new(19,.1f,.1f,-260,x)]);  // ↳ Ergänzt die Argumente von bowl.Profile
            bowl.Profile("b3c2bb",24,[new(113,255,149,-260,x),new(116,262,156,-260,x),  // ↳ Ruft bowl.Profile auf
                new(125,261,155,-260,x),new(128,244,141,-260,x),new(119,240,135,-260,x)]);  // ↳ Ergänzt die Argumente von bowl.Profile
        }  // ↳ Ende von Schleife über new[]{1600,2280}
        fixtures=bowl.Bake();  // ↳ Setzt fixtures auf bowl.Bake()
        surface.Profile("589eac",24,[new(-8,232,128),new(0,235,132),new(1,.1f,.1f)]);  // ↳ Ruft surface.Profile auf
        water=surface.Bake();  // ↳ Setzt water auf surface.Bake()
        wheat.Form("be893d",new(-7,234,130),new(1,235,131),new(12,178,94),new(26,.1f,.1f));  // ↳ Ruft wheat.Form auf
        for(int i=0;i<33;i++){  // ↳ Wiederholt den Schritt, solange i<33
            float t=i*2.40f,r=MathF.Sqrt((i+.5f)/33);  // ↳ Legt t, r vom Typ float an
            wheat.Oval(i%2==0?"dba448":"ecc878",205*r*MathF.Sin(t),30-23*r,108*r*MathF.Cos(t),7,6,9,5);  // ↳ Ruft wheat.Oval auf
        }  // ↳ Ende von Zählschleife
        grain=wheat.Bake();  // ↳ Setzt grain auf wheat.Bake()
        shell.Profile("f4dfb6",10,[new(-29,1,1),new(-21,17,17),new(-8,23,23),new(4,22,22),  // ↳ Ruft shell.Profile auf
            new(22,14,14),new(32,1,1)]);  // ↳ Ergänzt die Argumente von shell.Profile
        egg=shell.Bake();  // ↳ Setzt egg auf shell.Bake()
    }  // ↳ Ende von Equipment

    static ArrayMesh? nestMesh;  // ↳ Legt nestMesh vom Typ ArrayMesh? an
    MeshInstance3D? feedLevel;  // ↳ Legt feedLevel vom Typ MeshInstance3D? an
    MeshInstance3D waterLevel=null!;  // ↳ Initialisiert waterLevel mit null!
    MultiMesh eggs=null!;  // ↳ Initialisiert eggs mit null!
    readonly List<Actor> flockView=new(Flock.Capacity);  // ↳ Initialisiert flockView mit eine neue Instanz mit (Flock.Capacity)
    void Setup()  // ↳ Definiert die Aktion Setup
    {  // ↳ Beginn von Setup
        Equipment();  // ↳ Ruft Equipment auf
        Part(this,fixtures!,"Tröge");  // ↳ Ruft Part auf
        var nest=Part(this,nestMesh!,"Legenest",Nest);  // ↳ Initialisiert nest mit Part(this,nestMesh!,"Legenest",Nest)
        feedLevel=Part(this,grain!,"Weizen");  // ↳ Setzt feedLevel auf Part(this,grain!,"Weizen")
        waterLevel=Part(this,water!,"Trinkwasser");  // ↳ Setzt waterLevel auf Part(this,water!,"Trinkwasser")
        eggs=new MultiMesh{TransformFormat=MultiMesh.TransformFormatEnum.Transform3D,Mesh=egg,  // ↳ Setzt eggs auf ein neues Objekt vom Typ MultiMesh
            InstanceCount=Flock.NestCapacity+Flock.ClutchSize,VisibleInstanceCount=0};  // ↳ Volles Nest und drei Bruteier oder ein einzelnes Brutei
        for(int i=0;i<eggs.InstanceCount;i++){  // ↳ Wiederholt den Schritt, solange i<eggs.InstanceCount
            float angle=2.40f*i, radius=.042f*MathF.Sqrt(i);  // ↳ Legt angle, radius vom Typ float an
            eggs.SetInstanceTransform(i,new Transform3D(Yaw(angle)*Pitch(.67f+MathF.Sin(i)*.45f),  // ↳ Ruft eggs.SetInstanceTransform auf
                new Vector3(MathF.Sin(angle)*radius,.073f,MathF.Cos(angle)*radius*.84f)));  // ↳ Übergibt new Vector3(MathF.Sin(angle)*radius,.073f…
        }  // ↳ Ende von Zählschleife
        nest.AddChild(new MultiMeshInstance3D{Name="Eier",Multimesh=eggs});  // ↳ Hängt new MultiMeshInstance3D{Name… in den Szenenbaum ein
    }  // ↳ Ende von Setup
    static void SetLevel(MeshInstance3D item,float x,int units)  // ↳ Definiert die Aktion SetLevel
    {  // ↳ Beginn von SetLevel
        item.Visible=units>0;  // ↳ Setzt item.Visible auf units>0
        if(!item.Visible)return;  // ↳ Beendet den Aufruf, falls !item.Visible
        item.Position=new(x,.021f+.026f*units,-.26f);  // ↳ Setzt item.Position auf eine neue Instanz mit (x,.021f+.026f*units,-.26f)
        item.Scale=new(.85f+.05f*units,1,.75f+.083f*units);  // ↳ Setzt item.Scale auf eine neue Instanz mit (.85f+.05f*units,1,.75f+.083f*units)
    }  // ↳ Ende von SetLevel

    internal void Brush(WindField field)  // ↳ Definiert die Aktion Brush
    {  // ↳ Beginn von Brush
        foreach(var bird in flockView)if(bird.Root.Visible)field.Touch(bird.Root.GlobalPosition,.36f);  // ↳ Verarbeitet jedes bird aus flockView
    }  // ↳ Ende von Brush

    public void Display(Flock flock,float dt,bool night=false,bool rain=false)  // ↳ Definiert die Aktion Display
    {  // ↳ Beginn von Display
        if(feedLevel==null)Setup();  // ↳ Ruft Setup auf, falls feedLevel==null
        SetLevel(feedLevel!,1.6f,flock.Feed);  // ↳ Ruft SetLevel auf
        SetLevel(waterLevel,2.28f,flock.Water);  // ↳ Ruft SetLevel auf
        eggs.VisibleInstanceCount=flock.Eggs.Count+(flock.Brood>0?1:0)+flock.Clutch;  // ↳ Zeigt auch Einzelbrut und Bruteier im Brutnest
        int occupied=0;  // ↳ Initialisiert occupied mit 0
        for(int i=flockView.Count-1;i>=0;i--){  // ↳ Wiederholt den Schritt, solange i>=0
            var view=flockView[i];  // ↳ Initialisiert view mit flockView[i]
            bool present=false;  // ↳ Initialisiert present mit false
            foreach(var bird in flock.Birds)if(bird.Id==view.Id){present=true;break;}  // ↳ Verarbeitet jedes bird aus flock.Birds
            if(!present){  // ↳ Führt den Zweig aus, wenn !present
                view.Root.Hide();view.Root.QueueFree();flockView.RemoveAt(i);  // ↳ Ruft view.Root.Hide auf
            }else occupied|=view.Reserved;  // ↳ Ende von Bedingung !present
        }  // ↳ Ende von Zählschleife
        foreach(var bird in flock.Birds){  // ↳ Verarbeitet jedes bird aus flock.Birds
            Actor? view=null;  // ↳ Initialisiert view mit null
            foreach(var item in flockView)if(item.Id==bird.Id){view=item;break;}  // ↳ Verarbeitet jedes item aus flockView
            if(view==null){view=new Actor(this,bird.Id);flockView.Add(view);}  // ↳ Führt den Zweig aus, wenn view==null
            view.Weather=Air;  // ↳ Wetterlage für Plustern, Hitze und Sandbad
            view.Watcher=Nearest(view.Root.Position);  // ↳ Nächster Mensch, zu dem das Huhn hinsieht (HenHabits.cs)
            view.Update(bird,flock.Broody(bird.Id),dt,ref occupied,flock,night,rain);  // ↳ Die Glucke im Brutnest sitzt wie bei der Einzelbrut auf dem Nest
        }  // ↳ Ende von Schleife über flock.Birds
    }  // ↳ Ende von Display
}  // ↳ Ende von BirdView
