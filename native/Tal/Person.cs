using Godot;  // ↳ Importiert Godot
using System;  // ↳ Importiert System
using System.Collections.Generic;  // ↳ Importiert System.Collections.Generic

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

/// <summary>A metre-scale, distance-driven farm worker. Forward is local +Z.</summary>
public partial class Person : Node3D  // ↳ Definiert die Klasse Person mit Node3D
{  // ↳ Beginn von Person
    // Dress forms and tool profiles are in millimetres. Each moving part uses
    // one indexed mesh, including the trim and fabric folds.
    readonly record struct Ring(float Y,float XRadius,float Depth,float Z=0,float X=0);  // ↳ Definiert den Datensatz Ring
    static readonly Vector3 Up = Vector3.Up, Front = Vector3.Back;  // ↳ Legt Up, Front vom Typ Vector3 an
    static Basis Pitch(float a) => new(Vector3.Right,a);  // ↳ Pitch liefert eine neue Instanz mit (Vector3.Right,a)
    static Basis Twist(float a) => new(Up,a);  // ↳ Twist liefert eine neue Instanz mit (Up,a)
    static Basis Roll(float a) => new(Front,a);  // ↳ Roll liefert eine neue Instanz mit (Front,a)

    static Basis Upright(Vector3 axis)  // ↳ Definiert Upright mit Rückgabetyp Basis
    {  // ↳ Beginn von Upright
        var y=axis.Normalized();  // ↳ Initialisiert y mit axis.Normalized()
        var x=y.Cross(MathF.Abs(y.Z)>.98f?Up:Front).Normalized();  // ↳ Initialisiert x mit y.Cross(MathF.Abs(y.Z)>.98f?Up:Front)…
        return new(x,y,x.Cross(y));  // ↳ Liefert eine neue Instanz mit (x,y,x.Cross(y))
    }  // ↳ Ende von Upright

    sealed partial class Skin  // ↳ Definiert die Klasse Skin
    {  // ↳ Beginn von Skin
        readonly List<Vector3> coords=[], normals=[];  // ↳ Legt coords, normals vom Typ List<Vector3> an
        readonly List<Color> colors=[];  // ↳ Initialisiert colors mit []
        readonly List<int> indices=[];  // ↳ Initialisiert indices mit []
        public void Form(string colour,params Ring[] rings) => Loft(colour,16,Basis.Identity,Vector3.Zero,rings);  // ↳ Form liefert Loft(colour,16,Basis.Identity,Vector3.Zero…
        public void Hollow(string colour,params Ring[] rings) => Loft(colour,24,Basis.Identity,Vector3.Zero,rings,false);  // ↳ Hollow liefert Loft(colour,24,Basis.Identity,Vector3.Zero…
        void Loft(string colour,int sides,Basis axes,Vector3 offset,Ring[] rings,bool capped=true)  // ↳ Definiert die Aktion Loft
        {  // ↳ Beginn von Loft
            var c=Paint(colour);  // ↳ Initialisiert c mit Paint(colour)
            if(rings[0].Y>rings[^1].Y) Array.Reverse(rings);  // ↳ Ruft Array.Reverse mit rings auf, falls rings[0].Y>rings[^1].Y
            var first=rings[0];  // ↳ Initialisiert first mit rings[0]
            var last=rings[^1];  // ↳ Initialisiert last mit rings[^1]
            int begin=coords.Count;  // ↳ Initialisiert begin mit coords.Count
            for(int j=0;j<rings.Length;j++){  // ↳ Wiederholt den Schritt, solange j<rings.Length
                var r=rings[j];  // ↳ Initialisiert r mit rings[j]
                var before=rings[Math.Max(0,j-1)];  // ↳ Initialisiert before mit rings[Math.Max(0,j-1)]
                var after=rings[Math.Min(rings.Length-1,j+1)];  // ↳ Initialisiert after mit rings[Math.Min(rings.Length-1,j+1)]
                for(int i=0;i<sides;i++){  // ↳ Wiederholt den Schritt, solange i<sides
                    var t=MathF.Tau*i/sides;  // ↳ Initialisiert t mit MathF.Tau*i/sides
                    float a=MathF.Sin(t), b=MathF.Cos(t);  // ↳ Legt a, b vom Typ float an
                    var p=new Vector3(r.X+a*r.XRadius,r.Y,r.Z+b*r.Depth);  // ↳ Initialisiert p mit ein neues Objekt vom Typ Vector3
                    var up=new Vector3(after.X-before.X+a*(after.XRadius-before.XRadius),after.Y-before.Y,  // ↳ Initialisiert up mit ein neues Objekt vom Typ Vector3
                                       after.Z-before.Z+b*(after.Depth-before.Depth));  // ↳ Übergibt after.Z-before.Z+b*(after.Depth-before…
                    var n=new Vector3(b*r.XRadius,0,-a*r.Depth).Cross(up).Normalized();  // ↳ Initialisiert n mit new Vector3(b*r.XRadius,0,-a*r.Depth)…
                    coords.Add((offset+axes*p)*.001f);  // ↳ Ergänzt (offset+axes*p)*.001f in coords
                    var normal=axes*n;  // ↳ Initialisiert normal mit axes*n
                    normals.Add(normal);  // ↳ Ergänzt normal in normals
                    // Soft occlusion beneath cuffs, overlapping panels and the hat brim.
                    // A slight variation of the fibres keeps shadowed cloth from reading as a flat colour.
                    float shade=.947f+.05f*b+.024f*MathF.Sin(i*2.7f+j*1.1f)+.21f*MathF.Min(0,normal.Y);  // ↳ Initialisiert shade mit .947f+.05f*b+.024f*MathF.Sin(i*2.7f+j*1.1f…
                    colors.Add(new Color(c.R*shade,c.G*shade,c.B*shade,c.A));  // ↳ Ergänzt new Color(c.R*shade,c.G*shade,c… in colors
                    if(j==0)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls j==0
                    int l=begin+sides*(j-1)+i, rnext=begin+sides*(j-1)+(i+1)%sides;  // ↳ Legt l, rnext vom Typ int an
                    indices.Add(l);indices.Add(l+sides);indices.Add(rnext);  // ↳ Ergänzt l in indices
                    indices.Add(rnext);indices.Add(l+sides);indices.Add(rnext+sides);  // ↳ Ergänzt rnext in indices
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Zählschleife
            // Flat caps duplicate perimeter normals, avoiding radial seams at cuffs.
            void Cap(Ring ring,bool top)  // ↳ Definiert die lokale Funktion Cap
            {  // ↳ Beginn von Cap
                if(ring.XRadius<.2f||ring.Depth<.2f)return;  // ↳ Beendet den Aufruf, falls ring.XRadius<.2f||ring.Depth<.2f
                int index=coords.Count, edge=top?index-sides:begin;  // ↳ Legt index, edge vom Typ int an
                for(int i=0;i<sides;i++){  // ↳ Wiederholt den Schritt, solange i<sides
                    coords.Add(coords[edge+i]);  // ↳ Ergänzt coords[edge+i] in coords
                    colors.Add(top?c:c.Darkened(.21f));normals.Add(top?axes.Y:-axes.Y);  // ↳ Ergänzt top?c:c.Darkened(.21f) in colors
                    if(i>=2){indices.Add(index);indices.Add(index+i-(top?0:1));indices.Add(index+i-(top?1:0));}  // ↳ Führt den Zweig aus, wenn i>=2
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Cap
            if(capped){Cap(last,true);Cap(first,false);}  // ↳ Führt den Zweig aus, wenn capped
        }  // ↳ Ende von Loft
        public void Dot(string colour,float x,float y,float z,float w,float h,float d,int sides=9)  // ↳ Definiert die Aktion Dot
        {  // ↳ Beginn von Dot
            Loft(colour,sides,Basis.Identity,new Vector3(x,y,z),[  // ↳ Ruft Loft auf
                new(-h,.08f,.08f),new(-h*.76f,w*.65f,d*.65f),new(0,w,d),  // ↳ Ergänzt die Argumente von Loft
                new(h*.76f,w*.65f,d*.65f),new(h,.08f,.08f)]);  // ↳ Ergänzt die Argumente von Loft
        }  // ↳ Ende von Dot
        public void Rod(string colour,Vector3 from,Vector3 to,float radius,float end=0)  // ↳ Definiert die Aktion Rod
        {  // ↳ Beginn von Rod
            if(end==0)end=radius;  // ↳ Setzt end auf radius, falls end==0
            Loft(colour,8,Upright(to-from),from,[new(0,radius,radius),new((to-from).Length(),end,end)]);  // ↳ Ruft Loft auf
        }  // ↳ Ende von Rod
        public void Curve(string colour,float radius,params Vector3[] points)  // ↳ Definiert die Aktion Curve
        {  // ↳ Beginn von Curve
            for(int i=1;i<points.Length;i++) Rod(colour,points[i-1],points[i],radius);  // ↳ Wiederholt den Schritt, solange i<points.Length
        }  // ↳ Ende von Curve
        // Sewn seams and shallow ridges on curved surfaces. A strip is two triangles
        // per segment, avoiding a separate mesh or material per detail.
        public void Trim(string colour,Vector3 halfWidth,Vector3 face,params Vector3[] path)  // ↳ Definiert die Aktion Trim
        {  // ↳ Beginn von Trim
            var pigment=Paint(colour);  // ↳ Initialisiert pigment mit Paint(colour)
            for(int i=0;i<path.Length;i++){  // ↳ Wiederholt den Schritt, solange i<path.Length
                int k=coords.Count;  // ↳ Initialisiert k mit coords.Count
                coords.Add((path[i]-halfWidth)*.001f);  // ↳ Ergänzt (path[i]-halfWidth)*.001f in coords
                coords.Add((path[i]+halfWidth)*.001f);  // ↳ Ergänzt (path[i]+halfWidth)*.001f in coords
                colors.Add(pigment);colors.Add(pigment);  // ↳ Ergänzt pigment in colors
                normals.Add(face);normals.Add(face);  // ↳ Ergänzt face in normals
                if(i==0)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls i==0
                int a=k-2,b=k-1,c=k,d=k+1;  // ↳ Legt a, b, c, d vom Typ int an
                if(halfWidth.Cross(path[i]-path[i-1]).Dot(face)>0)(b,c)=(c,b);  // ↳ Setzt (b,c) auf (c,b), falls halfWidth.Cross(path[i]-path[i-1]).Dot…
                indices.Add(a);indices.Add(b);indices.Add(c);  // ↳ Ergänzt a in indices
                indices.Add(c);indices.Add(b);indices.Add(d);  // ↳ Ergänzt c in indices
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Trim
        // Shape the entire skull as one smooth surface. Features use millimetres,
        // matching eyelids and spectacle rims even with different jaw profiles.
        public void Face(bool male,int variant,string tone){  // ↳ Definiert die Aktion Face
            const int columns=40;  // ↳ Initialisiert columns mit 40
            float jaw=(male?58:51)+variant%4-2;  // ↳ Initialisiert jaw mit (male?58:51)+variant%4-2
            float lift=variant%3-1;  // ↳ Initialisiert lift mit variant%3-1
            float chin=(variant/3)%5-2;  // ↳ Initialisiert chin mit (variant/3)%5-2
            Ring[] rings=[  // ↳ Initialisiert rings mit [ new(1,19,23,48+chin),new(7,32,41,40+chin…
                new(1,19,23,48+chin),new(7,32,41,40+chin),new(15,42,52,32+chin),  // ↳ Ergänzt den Wert für rings
                new(23,jaw,62,20),new(34,.5f*(jaw+63),71,14),new(43,64,76,11),  // ↳ Ergänzt den Wert für rings
                new(57,69,82,6),new(68,73,84,5),new(77,74,85,4),new(87,75,83,4),  // ↳ Ergänzt den Wert für rings
                new(95,75,83,3),new(104,76,87,3),new(114,76,89,3),  // ↳ Ergänzt den Wert für rings
                new(131,79,91,2),new(151,78,90),new(179,67,73),  // ↳ Ergänzt den Wert für rings
                new(193,48,54),new(203,23,36),new(207,4,8)];  // ↳ Ergänzt den Wert für rings
            int offset=coords.Count;  // ↳ Initialisiert offset mit coords.Count
            var c=Paint(tone);  // ↳ Initialisiert c mit Paint(tone)
            static float Falloff(float a,float b)=>MathF.Exp(-a*a-b*b);  // ↳ Definiert die lokale Funktion Falloff
            for(int j=0;j<rings.Length;j++){  // ↳ Wiederholt den Schritt, solange j<rings.Length
                var row=rings[j];  // ↳ Initialisiert row mit rings[j]
                for(int i=0;i<columns;i++){  // ↳ Wiederholt den Schritt, solange i<columns
                    // Keep more of the vertex budget in the front hemisphere.
                    float a=MathF.Tau*i/columns;  // ↳ Initialisiert a mit MathF.Tau*i/columns
                    a-=.388f*MathF.Sin(a);  // ↳ Zieht .388f*MathF.Sin(a) von a ab
                    float x=row.XRadius*MathF.Sin(a),y=row.Y;  // ↳ Legt x, y vom Typ float an
                    float z=row.Z+row.Depth*MathF.Cos(a),side=Math.Abs(x);  // ↳ Legt z, side vom Typ float an
                    float shadow=.99f;  // ↳ Initialisiert shadow mit .99f
                    if(z>0){  // ↳ Führt den Zweig aus, wenn z>0
                        float socket=Falloff((side-29)/16,(y-90)/9);  // ↳ Initialisiert socket mit Falloff((side-29)/16,(y-90)/9)
                        float brow=Falloff((side-28)/21,(y-106-lift)/9);  // ↳ Initialisiert brow mit Falloff((side-28)/21,(y-106-lift)/9)
                        float cheek=Falloff((side-41)/21,(y-69)/13);  // ↳ Initialisiert cheek mit Falloff((side-41)/21,(y-69)/13)
                        float lip=Falloff(side/22,(y-42)/7);  // ↳ Initialisiert lip mit Falloff(side/22,(y-42)/7)
                        float bridge=Falloff(side/11,(y-83)/23);  // ↳ Initialisiert bridge mit Falloff(side/11,(y-83)/23)
                        z+=4.2f*cheek+1.9f*brow-5.7f*socket+1.7f*lip+6*bridge;  // ↳ Ergänzt z um 4.2f*cheek+1.9f*brow-5…
                        z-=2.2f*Falloff((side-20)/5,(y-49)/12);  // ↳ Zieht 2.2f*Falloff((side-20)/5,(y-49… von z ab
                        shadow-=.17f*socket+.12f*Falloff(side/20,(y-57)/5)+.08f*Falloff(side/22,(y-27)/6);  // ↳ Zieht .17f*socket+.12f*Falloff… von shadow ab
                    }  // ↳ Ende von Bedingung z>0
                    coords.Add(new Vector3(x,y,z)*.001f);  // ↳ Ergänzt new Vector3(x,y,z)*.001f in coords
                    normals.Add(Vector3.Zero);  // ↳ Ergänzt Vector3.Zero in normals
                    colors.Add(new Color(c.R*shadow,c.G*shadow,c.B*shadow,c.A));  // ↳ Ergänzt new Color(c.R*shadow,c.G*shadow… in colors
                    if(j==0)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls j==0
                    int k=offset+(j-1)*columns+i;  // ↳ Initialisiert k mit offset+(j-1)*columns+i
                    int m=k+(i==columns-1?1-columns:1);  // ↳ Initialisiert m mit k+(i==columns-1?1-columns:1)
                    indices.AddRange([k,k+columns,m,m,k+columns,m+columns]);  // ↳ Ruft indices.AddRange auf
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Zählschleife
            for(int j=0;j<rings.Length;j++)for(int i=0;i<columns;i++){  // ↳ Wiederholt den Schritt, solange j<rings.Length
                int idx=offset+j*columns+i;  // ↳ Initialisiert idx mit offset+j*columns+i
                var tangent=coords[i==columns-1?idx-columns+1:idx+1]-coords[i==0?idx+columns-1:idx-1];  // ↳ Initialisiert tangent mit coords[i==columns-1?idx-columns+1:idx+1…
                var up=coords[j==rings.Length-1?idx:idx+columns]-coords[j==0?idx:idx-columns];  // ↳ Initialisiert up mit coords[j==rings.Length-1?idx:idx+columns…
                normals[idx]=tangent.Cross(up).Normalized();  // ↳ Setzt normals[idx] auf tangent.Cross(up).Normalized()
            }  // ↳ Ende von Zählschleife
            for(int k=2;k<columns;k++)indices.AddRange([offset,offset+k-1,offset+k]);  // ↳ Wiederholt den Schritt, solange k<columns
        }  // ↳ Ende von Face

        public void Lock(string color,float radius,Vector3 start,Vector3 bend,Vector3 tip){  // ↳ Definiert die Aktion Lock
            var a=start;  // ↳ Initialisiert a mit start
            for(int i=1;i<=4;i++){  // ↳ Wiederholt den Schritt, solange i<=4
                float t=i*.25f;  // ↳ Initialisiert t mit i*.25f
                var b=start.Lerp(bend,t).Lerp(bend.Lerp(tip,t),t);  // ↳ Initialisiert b mit start.Lerp(bend,t).Lerp(bend.Lerp(tip,t),t…
                Rod(color,a,b,radius*(1.13f-t+.25f),radius*(1.13f-t));  // ↳ Ruft Rod auf
                a=b;  // ↳ Setzt a auf b
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Lock
        public void Apple(float x,float y,float z,int variant)  // ↳ Definiert die Aktion Apple
        {  // ↳ Beginn von Apple
            var at=new Vector3(x,y,z);  // ↳ Initialisiert at mit ein neues Objekt vom Typ Vector3
            var rot=Twist(variant*2.39996f)*Roll((variant%3-1)*.19f);  // ↳ Initialisiert rot mit Twist(variant*2.39996f)*Roll((variant%3-1…
            string colour=(variant%5) switch{1=>"a63822",2=>"c14922",4=>"df5628",_=>"ba2824"};  // ↳ Initialisiert colour mit den passenden Fall für (variant%5)
            Loft(colour,12,rot,at,[new(-34,16,16),new(-29,27,26),new(-10,36,35),new(10,41,39),  // ↳ Ruft Loft auf
                new(25,36,34),new(33,26,25),new(35,20,19),new(31,11,10)]);  // ↳ Ergänzt die Argumente von Loft
            Rod("624424",at+rot*new Vector3(0,27,0),at+rot*new Vector3(8,56,1),3,2);  // ↳ Ruft Rod auf
            Loft("578132",7,rot,at,[new(47,3,3,0,6),new(53,15,8,2,23),new(59,10,5,4,36),new(62,1,1,5,41)]);  // ↳ Ruft Loft auf
        }  // ↳ Ende von Apple
        public void Egg(float x,float y,float z,int variant)  // ↳ Definiert die Aktion Egg
        {  // ↳ Beginn von Egg
            string shell=(variant%4) switch{1=>"cc9665",2=>"f7eada",_=>"eac192"};  // ↳ Initialisiert shell mit den passenden Fall für (variant%4)
            var tilt=Twist(variant*2.39f)*Roll(variant%2==0?.21f:-.15f);  // ↳ Initialisiert tilt mit Twist(variant*2.39f)*Roll(variant%2==0?…
            Loft(shell,12,tilt,new(x,y,z),[new(-32,2,2),new(-29,12,12),new(-21,20,20),  // ↳ Ruft Loft auf
                new(-11,24,24),new(-3,24.5f,24.5f),new(13,21,21),new(25,14,14),new(32,6,6),new(33,1,1)]);  // ↳ Ergänzt die Argumente von Loft
        }  // ↳ Ende von Egg
        public void Preserve(float x,float y,float z,bool sauce)  // ↳ Definiert die Aktion Preserve
        {  // ↳ Beginn von Preserve
            // Narrow, taller tomato bottles and squat, cloth-covered preserve jars.
            float w=sauce?30:37,h=sauce?141:90,neck=sauce?16:33;  // ↳ Legt w, h, neck vom Typ float an
            string ink=sauce?"ab3922":"8d2144",lid=sauce?"d99835":"a9304a";  // ↳ Legt ink, lid vom Typ string an
            var at=new Vector3(x,y,z);  // ↳ Initialisiert at mit ein neues Objekt vom Typ Vector3
            Loft(ink,14,Basis.Identity,at,[new(0,w-4,w-4),new(7,w,w),new(h*.77f,w,w),  // ↳ Ruft Loft auf
                new(h*.88f,neck,neck),new(h,neck,neck)]);  // ↳ Ergänzt die Argumente von Loft
            Loft("efddae",14,Basis.Identity,at,[new(h*.18f,w+1,w+1),new(h*.61f,w+1,w+1)]);  // ↳ Ruft Loft auf
            Dot(ink,x,y+h*.39f,z+w,12,12,2);  // ↳ Ruft Dot auf
            Dot("607f40",x+5,y+h*.39f+12,z+w,7,3,2);  // ↳ Ruft Dot auf
            Loft(lid,14,Basis.Identity,at,[new(h-6,neck+2,neck+2),new(h+6,neck+3,neck+3)]);  // ↳ Ruft Loft auf
            if(!sauce){  // ↳ Führt den Zweig aus, wenn !sauce
                Loft("f2ddba",14,Basis.Identity,at,[new(71,41,41),new(78,36,36),new(91,39,39),new(97,33,33)]);  // ↳ Ruft Loft auf
                Rod("b33650",at+new Vector3(-30,98,0),at+new Vector3(30,98,0),4);  // ↳ Ruft Rod auf
                Rod("b33650",at+new Vector3(0,98,-30),at+new Vector3(0,98,30),4);  // ↳ Ruft Rod auf
            }  // ↳ Ende von Bedingung !sauce
            Rod("f7c994",at+new Vector3(-w*.68f,8,w*.74f),at+new Vector3(-w*.68f,h*.73f,w*.74f),1.6f);  // ↳ Ruft Rod auf
        }  // ↳ Ende von Preserve
        public ArrayMesh Bake(Material material)  // ↳ Definiert Bake mit Rückgabetyp ArrayMesh
        {  // ↳ Beginn von Bake
            var data=new Godot.Collections.Array();  // ↳ Initialisiert data mit ein neues Objekt vom Typ Godot.Collections.Array
            data.Resize((int)Mesh.ArrayType.Max);  // ↳ Ruft data.Resize auf
            data[(int)Mesh.ArrayType.Vertex]=coords.ToArray();  // ↳ Setzt data[(int)Mesh.ArrayType… auf ein Array aus coords
            data[(int)Mesh.ArrayType.Normal]=normals.ToArray();  // ↳ Setzt data[(int)Mesh.ArrayType… auf ein Array aus normals
            data[(int)Mesh.ArrayType.Color]=colors.ToArray();  // ↳ Setzt data[(int)Mesh.ArrayType.Color… auf ein Array aus colors
            data[(int)Mesh.ArrayType.Index]=indices.ToArray();  // ↳ Setzt data[(int)Mesh.ArrayType.Index… auf ein Array aus indices
            var mesh=new ArrayMesh();  // ↳ Initialisiert mesh mit ein neues Objekt vom Typ ArrayMesh
            mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles,data);  // ↳ Ruft mesh.AddSurfaceFromArrays auf
            mesh.SurfaceSetMaterial(0,material);  // ↳ Ruft mesh.SurfaceSetMaterial auf
            return mesh;  // ↳ Liefert mesh
        }  // ↳ Ende von Bake
    }  // ↳ Ende von Skin

    sealed class Pair  // ↳ Definiert die Klasse Pair
    {  // ↳ Beginn von Pair
        public Node3D Thigh=null!,Shin=null!,Boot=null!,Sleeve=null!,Arm=null!;  // ↳ Legt Thigh, Shin, Boot, Sleeve, Arm vom Typ Node3D an
        public Vector3 Grip,FromGrip,FromAnkle,Unadjusted;  // ↳ Legt Grip, FromGrip, FromAnkle, Unadjusted vom Typ Vector3 an
        public bool Stance;  // ↳ Legt Stance vom Typ bool an
    }  // ↳ Ende von Pair
    readonly Pair[] sides=[new(),new()];  // ↳ Initialisiert sides mit [new(),new()]
    Node3D hips=null!,shirt=null!,head=null!,hoe=null!,can=null!,basket=null!,mallet=null!,packet=null!;  // ↳ Legt hips, shirt, head, hoe, can, basket, mallet, packet vom Typ Node3D an
    Node3D seedling=null!,pickedFruit=null!,lids=null!;  // ↳ Legt seedling, pickedFruit, lids vom Typ Node3D an
    MeshInstance3D cargo=null!,implement=null!,accessory=null!;  // ↳ Legt cargo, implement, accessory vom Typ MeshInstance3D an
    ArrayMesh waterMesh=null!,grainMesh=null!;  // ↳ Legt waterMesh, grainMesh vom Typ ArrayMesh an
    readonly Dictionary<string,Mesh> equipment=[];  // ↳ Initialisiert equipment mit []
    Material fabric=null!;  // ↳ Initialisiert fabric mit null!
    string loadedKind="";  // ↳ Initialisiert loadedKind mit ""
    int loadedUnits;  // ↳ Legt loadedUnits vom Typ int an
    float basketScale=1;  // ↳ Initialisiert basketScale mit 1
    readonly MeshInstance3D[] drops=new MeshInstance3D[5];  // ↳ Initialisiert drops mit new MeshInstance3D[5]
    float width,phaseBias,priorTime=-1;  // ↳ Legt width, phaseBias, priorTime vom Typ float an
    internal float HeadHeight=>Math.Clamp(head.Position.Y+.069f,.77f,1.62f);  // ↳ HeadHeight liefert den begrenzten Wert aus (head.Position.Y+.069f,.77f,1.62f)
    const string Leather="67432c", Sole="302c2a", Copper="d5a866", Thread="b99c6b", Steel="676a68";  // ↳ Legt Leather, Sole, Copper, Thread, Steel vom Typ string an

    static readonly Ring[] FieldCap=[new(132,90,109,-5),new(171,93,110,-6),new(198,78,87,-9),new(219,44,55,-11),new(225,14,17,-11)];  // ↳ Innenprofil der Kappe für Sicht- und Passprobe
    static readonly Ring[] SoftCap=[new(131,87,107,-3),new(160,91,107,-4),new(188,82,94,-3),new(218,49,59),new(226,11,18)];  // ↳ Dieselbe Stoffkontur beim Prüfen und Zeichnen verwenden
    static void HairStyle(Skin h,int style,bool covered,string hair,string cloth){  // ↳ Neue Frisuren lassen den Nacken über dem Regenkragen frei
        if(covered)h.Form(hair,new(46,36,35,-52),new(85,69,55,-44),new(131,79,79,-19),new(154,80,94,-4),new(188,68,77,-6),new(209,42,46,-6),new(216,8,10,-6));  // ↳ Unter dem Stoff die oberen Strähnen enger zusammenlegen
        else h.Form(hair,new(46,36,35,-52),new(85,69,55,-44),new(131,83,82,-23),new(154,84,98,-2),new(188,75,85),new(209,47,51),new(217,8,10));  // ↳ Ohne Kopfbedeckung das volle Volumen zeigen
        if(style==2){  // ↳ Kurze Locken am Hinterkopf unter dem Mützenrand
            for(int row=0;row<3;row++)for(int i=-4;i<=4;i++){  // ↳ Versetzte Reihen mit freien Ohren und freiem Nacken
                float phi=(i+.24f*(row%2))*.32f;  // ↳ Den Hinterkopf bis zur Schläfe umschließen
                h.Dot(hair,MathF.Sin(phi)*(60+6*row),64+21*row,-39-MathF.Cos(phi)*54,17,17,19,10);  // ↳ Die Oberkante bleibt unter dem Mützenrand
            }  // ↳ Gleiches Volumen für alle Haarfarben
        }else if(style==1){  // ↳ Den Zopf im Nacken zu einem geflochtenen Knoten binden
            h.Dot(hair,0,87,-107,44,35,43,12);  // ↳ Den Ansatz unter der Kappe und über dem Kragen halten
            h.Form(cloth,new(76,46,44,-109),new(86,46,44,-109));  // ↳ Ein Band aus demselben Stoff wie das Hemd verwenden
            for(int n=0;n<8;n++){  // ↳ Abwechselnd versetzte Strähnen um den Haarknoten legen
                float a=n*MathF.Tau/8;  // ↳ Gleichmäßig am Hinterkopf verteilen
                h.Dot(hair,MathF.Cos(a)*32,86+MathF.Sin(a)*21,-135-5*(n%2),16,15,19,12);  // ↳ Die geflochtene Struktur von hinten erkennbar machen
            }  // ↳ Nacken und Rücken bleiben frei
        }  // ↳ Der Kurzschnitt benötigt keine Ergänzung
    }  // ↳ Die Schläfen sind Teil der Gesichtsgeometrie

    static Skin Head(bool male,int variant,string complexion,string hair,string cloth,Attire? attire)  // ↳ Den Kopf auf Frisur und Kopfbedeckung abstimmen
    {  // ↳ Beginn von Head
        var h=new Skin();  // ↳ Initialisiert h mit ein neues Objekt vom Typ Skin
        h.Form(complexion,new(-47,53,50),new(-15,44,47),new(38,43,46,-7));  // ↳ Ruft h.Form auf
        h.Face(male,variant,complexion);  // ↳ Ruft h.Face auf
        float nose=variant%3-1;  // ↳ Initialisiert nose mit variant%3-1
        h.Form(complexion,new(59,6,6,94),new(66,10+nose,13,96+nose),new(73,9,13,94),  // ↳ Ruft h.Form auf
            new(85,7,10,89),new(95,7,9,87),new(107,8,7,86));  // ↳ Übergibt new(85,7,10,89)
        string lip=male?"92584b":"a95850";  // ↳ Initialisiert lip mit je nach male entweder "92584b" oder "a95850"
        h.Dot(lip,0,38.5f,87,17,3.8f,4.2f,14);  // ↳ Ruft h.Dot auf
        foreach(int s in new[]{-1,1}){  // ↳ Verarbeitet jedes s aus new[]{-1,1}
            h.Lock(lip,2.4f,new(0,43,90),new(6*s,45,91),new(s*19,43.3f,84));  // ↳ Ruft h.Lock auf
            h.Curve("683832",.94f,new(0,41,91),new(s*8,41.4f,90),new(s*19,43.3f,84));  // ↳ Ruft h.Curve auf
            h.Dot(complexion,73*s,78,-3,13,24,14);  // ↳ Ruft h.Dot auf
            h.Dot("aa6f57",80*s,79,3,6,13,7);  // ↳ Ruft h.Dot auf
            h.Lock(complexion,3,new(77*s,96,10),new(92*s,97,5),new(81*s,67,12));  // ↳ Ruft h.Lock auf
            h.Dot(complexion,9*s,66,95,6+nose,5.3f,7);  // ↳ Ruft h.Dot auf
            h.Dot("683e37",8*s,63,100,2.8f,1.52f,2);  // ↳ Ruft h.Dot auf
            // Upper and lower lids with a recessed tear line and glint.
            h.Dot("e8dace",30*s,90,79,13,5.8f,5.6f,12);  // ↳ Ruft h.Dot auf
            h.Dot("393229",29*s,90,84,5.55f,5.42f,2,12);  // ↳ Ruft h.Dot auf
            h.Dot(male?"506150":"67472f",29*s,90,85,4.94f,4.96f,1.51f,12);  // ↳ Ruft h.Dot auf
            h.Dot("272524",29*s,90,86,2.9f,3.55f,1.4f,12);  // ↳ Ruft h.Dot auf
            h.Dot("fff8eb",29*s-1.6f,92,87.6f,1.15f,1.1f,.5f);  // ↳ Ruft h.Dot auf
            h.Curve(complexion,2,new(16*s,91,86),new(24*s,96,85),new(35*s,95,81),new(45*s,91,73));  // ↳ Ruft h.Curve auf
            h.Curve(complexion,1.9f,new(17*s,89,86),new(27*s,84,85),new(37*s,85,81),new(45*s,91,73));  // ↳ Ruft h.Curve auf
            h.Curve(hair,1.04f,new(17*s,91,86),new(25*s,95,86),new(35*s,94,83),new(44*s,91,75));  // ↳ Ruft h.Curve auf
            float arch=variant%3-1+(s>0?.6f:0);  // ↳ Initialisiert arch mit variant%3-1+(s>0?.6f:0)
            h.Lock(hair,male?3.25f:2.18f,new(16*s,107+arch,89),new(33*s,111+arch,89),new(51*s,103+arch,69));  // ↳ Ruft h.Lock auf
            h.Lock(hair,1.05f,new(18*s,108+arch,90),new(34*s,112+arch,88),new(50*s,104+arch,71));  // ↳ Ruft h.Lock auf
            h.Dot(hair,71*s,111,-6,9,31,37);  // ↳ Ruft h.Dot auf
            // Soft temple wisps break up the hairline below the hat.
            for(int i=0;i<5;i++){  // ↳ Wiederholt den Schritt, solange i<5
                float q=MathF.Sin(i*2.7f+variant*3.1f);  // ↳ Initialisiert q mit MathF.Sin(i*2.7f+variant*3.1f)
                h.Lock(hair,2.07f+.37f*q,new((57+3*i)*s,137,71-i*12),  // ↳ Ruft h.Lock auf
                    new((76+6*q)*s,114+q*7,57-i*9),new((68+5*q)*s,82+16*q,32-8*i));  // ↳ Übergibt new((76+6*q)*s,114+q*7,57-i*9)
            }  // ↳ Ende von Zählschleife
            if(male&&variant!=3){  // ↳ Führt den Zweig aus, wenn male&&variant!=3
                h.Curve(hair,7,new(70*s,88,16),new(62*s,48,37),new(45*s,23,60),new(22*s,12,73),new(0,10,82));  // ↳ Ruft h.Curve auf
                for(int k=0;k<6;k++)  // ↳ Wiederholt den Schritt, solange k<6
                    h.Lock(hair,2.6f,new(s*(65-k*4),42-k*3,45+k*5),new(s*(42-k*5),9,68+k*3),new(s*(24-k*4),4-k%2,76+k));  // ↳ Ruft h.Lock auf
                h.Rod(hair,new(3*s,51,88),new(23*s,46,83),4,2);  // ↳ Ruft h.Rod auf
            }else if(!male){  // ↳ Ende von Bedingung male&&variant!=3
                h.Dot(Copper,78*s,61,3,5,6,5);  // ↳ Ruft h.Dot auf
                h.Curve(hair,4,new(70*s,138,39),new(73*s,109,31),new(68*s,84,35),new(70*s,57,20));  // ↳ Ruft h.Curve auf
            }  // ↳ Ende von Bedingung !male
        }  // ↳ Ende von Schleife über new[]{-1,1}
        if(attire!=null)HairStyle(h,attire.Style,attire.Active.Hat!=1,hair,cloth);  // ↳ Die gewählte Frisur auf die aktuelle Kopfbedeckung abstimmen
        else{  // ↳ Unveränderte Formen für Altstände und Dorffiguren
            h.Form(hair,new(42,36,35,-52),new(85,69,55,-44),new(131,83,82,-23),  // ↳ Ruft h.Form auf
                   new(154,84,98,-2),new(188,75,85),new(209,47,51),new(217,8,10));  // ↳ Übergibt new(154,84,98,-2)
            if(!male){  // ↳ Bestehende Figuren behalten den bisherigen langen Zopf
                h.Dot(hair,0,66,-112,53,51,56,12);  // ↳ Ruft h.Dot auf
                h.Form(cloth,new(63,41,39,-106),new(76,43,35,-106));  // ↳ Ruft h.Form auf
                for(int n=0;n<6;n++){  // ↳ Wiederholt den Schritt, solange n<6
                    h.Dot(hair,(n%2-.5f)*24,39-n*27,-99-n*5,33-n*2,31,30-n*2);  // ↳ Ruft h.Dot auf
                    h.Dot("573c2b",(n%2-.5f)*31,40-n*27,-120-n*3,19-n,20,10);  // ↳ Ruft h.Dot auf
                }  // ↳ Ende von Zählschleife
                h.Form(cloth,new(-95,26,22,-127),new(-83,27,24,-127));  // ↳ Ruft h.Form auf
                h.Form(hair,new(-142,23,13,-146),new(-91,17,14,-129));  // ↳ Ruft h.Form auf
            }  // ↳ Ende von Bedingung !male
        }  // ↳ Beide Modelle nutzen dasselbe Gesicht
        if(variant%4==2){  // ↳ Führt den Zweig aus, wenn variant%4==2
            foreach(int side in new[]{-1,1}){  // ↳ Verarbeitet jedes side aus new[]{-1,1}
                for(int k=0;k<14;k++){  // ↳ Wiederholt den Schritt, solange k<14
                    Vector3 Rim(int n){  // ↳ Definiert die lokale Funktion Rim
                        float a=n*MathF.Tau/14;  // ↳ Initialisiert a mit n*MathF.Tau/14
                        return new(side*(31+21*MathF.Cos(a)),89+15*MathF.Sin(a),96-5*MathF.Cos(a));  // ↳ Liefert eine neue Instanz mit (side*(31+21*MathF.Cos(a)),89+15*MathF.Sin…
                    }  // ↳ Ende von Rim
                    h.Rod("56412b",Rim(k),Rim(k+1),1.7f);  // ↳ Ruft h.Rod auf
                }  // ↳ Ende von Zählschleife
                h.Curve("543f2d",1.6f,new(52*side,91,91),new(73*side,96,51),new(77*side,95,-7));  // ↳ Ruft h.Curve auf
            }  // ↳ Ende von Schleife über new[]{-1,1}
            h.Rod("b38853",new(-11,91,100),new(11,91,100),1.5f);  // ↳ Ruft h.Rod auf
        }  // ↳ Ende von Bedingung variant%4==2
        if(attire==null?variant%3==0:attire.Active.Hat==0){  // ↳ Die Kappe bleibt die anfängliche Kopfbedeckung
            string cap=male?"234452":"19786f";  // ↳ Initialisiert cap mit je nach male entweder "234452" oder "19786f"
            h.Form(cap,FieldCap);  // ↳ Geprüfte Kappenkontur verwenden
            h.Form("263b44",new(124,79,61,101),new(128,86,69,101),new(134,78,58,100));  // ↳ Ruft h.Form auf
            h.Form(cap,new(128,79,65,101),new(133,87,68,101),new(140,72,48,92));  // ↳ Ruft h.Form auf
            h.Hollow("213d42",new(130,92,111,-6),new(138,92,111,-6));  // ↳ Ruft h.Hollow auf
            h.Dot(cap,0,226,-11,11,6,11);  // ↳ Ruft h.Dot auf
            h.Curve("e2f5ea",2.5f,new(-12,165,104),new(1,159,106),new(12,178,101));  // ↳ Ruft h.Curve auf
            foreach(int side in new[]{-1,1})  // ↳ Verarbeitet jedes side aus new[]{-1,1}
                h.Curve("477073",1.3f,new(side*48,140,87),new(side*44,184,80),new(side*23,213,50),new(0,225,-10));  // ↳ Ruft h.Curve auf
        }else if(attire?.Active.Hat==2||attire==null&&male){  // ↳ Die Stoffmütze ist unabhängig vom Gesicht wählbar
            h.Form(cloth,SoftCap);  // ↳ Geprüfte Mützenkontur verwenden
            h.Form(cloth,new(121,70,53,100),new(126,79,56,102),new(139,74,51,75));  // ↳ Ruft h.Form auf
            h.Dot(cloth,0,226,0,13,6,13);  // ↳ Ruft h.Dot auf
            h.Form(Leather,new(131,88,108,-3),new(145,90,109,-3));  // ↳ Ruft h.Form auf
        }else if(attire==null){  // ↳ Das alte Stirnband der übrigen Figuren beibehalten
            h.Form(cloth,new(131,85,105,-6),new(149,88,107,-5),new(156,86,103,-4));  // ↳ Ruft h.Form auf
        }  // ↳ Ende von Alternativzweig
        return h;  // ↳ Liefert h
    }  // ↳ Ende von Head

    public void Build(bool male,int variant)=>Dress(male,variant,null);  // ↳ Die übrigen Figuren behalten ihre bisherige Garderobe
    internal void Dress(bool male,int variant,Attire? attire)  // ↳ Die gewählte Kombination nur beim Wechsel neu aufbauen
    {  // ↳ Beginn von Build
        foreach(Node n in GetChildren()){RemoveChild(n);n.QueueFree();}  // ↳ Verarbeitet jedes n aus GetChildren()
        variant&=0x7fffffff;  // ↳ Aktualisiert variant über &= mit 0x7fffffff
        phaseBias=(variant%19)*1.31f;  // ↳ Setzt phaseBias auf (variant%19)*1.31f
        width=(attire?.Frame==1||attire==null&&male)?.189f:.166f;  // ↳ Beide Schulterbreiten stehen jeder Figur offen
        priorTime=-1;  // ↳ Setzt priorTime auf -1
        Assemble(male,variant,attire);  // ↳ Körperform und Garnitur gemeinsam anpassen
        cargo=new MeshInstance3D{Name="Verkaufsware"};  // ↳ Setzt cargo auf ein neues Objekt vom Typ MeshInstance3D
        basket.AddChild(cargo);  // ↳ Hängt cargo in den Szenenbaum ein
        loadedKind="";loadedUnits=0;basketScale=1;barrow=false;cart=null;secondCount=0;  // ↳ Setzt loadedKind auf ""
        Pose(0,0,"idle",0);  // ↳ Ruft Pose auf
        priorTime=-1;  // ↳ Setzt priorTime auf -1
    }  // ↳ Ende von Build

    /// <summary>Render the consignment only when its product or quantity changes.</summary>
    // A mixed harvest is defined by the ordered lot IDs. Remember the mesh
    // through every frame of the walk, and rebuild only when the load changes.
    readonly string[] contents=new string[Valley.BarrowLimit];  // ↳ Initialisiert contents mit new string[Valley.BarrowLimit]
    int lastLot,lotCount;  // ↳ Legt lastLot, lotCount vom Typ int an
    internal int DrawnUnits=>cargo.IsVisibleInTree()?loadedUnits:0;  // ↳ DrawnUnits liefert je nach cargo.IsVisibleInTree() entweder loadedUnits oder 0
    internal string DrawnGood(int at)=>at<DrawnUnits?contents[at]:"";  // ↳ DrawnGood liefert je nach at<DrawnUnits entweder contents[at] oder ""
    internal bool HandlingSample=>previousAction=="water_sample"&&implement.Visible;  // ↳ HandlingSample liefert previousAction=="water_sample"&&implement…
    internal bool FillingCan=>previousAction=="fill"&&can.Visible;  // ↳ FillingCan liefert previousAction=="fill"&&can.Visible
    internal bool HandlingCrop=>previousAction=="harvest"&&implement.Visible;  // ↳ HandlingCrop liefert previousAction=="harvest"&&implement…
    internal string DrawnPose=>previousAction;  // ↳ Für Spielproben: gezeichnete Haltung im letzten Bild, etwa „cook“ am Herd oder „sit“ im Sessel.
    internal bool BasketShown=>basket.IsVisibleInTree();  // ↳ Für Proben: Korb in der Hand, etwa bei Jonas auf der Mehlrunde (BP-058.18).
    internal void PrepareParcel(){  // ↳ Nur die Einräumkraft trägt im Korb ein neutrales Paket aus der heutigen Lieferung.
        var parcel=new Skin();  // ↳ Die eigene Person erhält das Modell einmalig vor dem ersten Gang.
        parcel.Form("bc8553",new(54,110,78),new(220,110,78),new(234,95,66));  // ↳ Das Packstück bleibt innerhalb der Korböffnung und ragt über den Rand.
        parcel.Form("ead9ab",new(181,112,80),new(207,112,80));  // ↳ Die helle Banderole hebt sich vom Paket ab.
        parcel.Form("f8f2dc",new(234,58,32),new(236,58,32));  // ↳ Das Paketetikett enthält weder einen erfundenen Preis noch eine Mengenangabe.
        cargo.Mesh=parcel.Bake(fabric);  // ↳ Die Tragepose blendet das Paket beim leeren Rückweg aus.
    }  // ↳ Waren und Ladungszähler der Spielfigur bleiben unverändert.
    internal void HarvestCargo(Valley v)=>MixedCargo(v,v.S.Payload,v.LoadLimit>Valley.HandLimit);  // ↳ HarvestCargo liefert MixedCargo(v,v.S.Payload,v…
    internal void MixedCargo(Valley v,List<int>? ids,bool big){  // ↳ Definiert die Aktion MixedCargo
        int n=ids?.Count??0,id=n>0?ids![^1]:0;  // ↳ Legt n, id vom Typ int an
        basketScale=big?1.19f:1;  // ↳ Setzt basketScale auf je nach big entweder 1.19f oder 1
        if(loadedKind=="mixed"&&lotCount==n&&lastLot==id)return;  // ↳ Beendet den Aufruf, falls loadedKind=="mixed"&&lotCount=…
        lotCount=n;lastLot=id;  // ↳ Setzt lotCount auf n
        int units=0;  // ↳ Initialisiert units mit 0
        if(n>0)foreach(var lot in v.S.Lots){  // ↳ Führt den Zweig aus, wenn n>0
            if(!ids!.Contains(lot.Id))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !ids!.Contains(lot.Id)
            for(int i=0;i<lot.N;i++)contents[units++]=lot.K;  // ↳ Wiederholt den Schritt, solange i<lot.N
        }  // ↳ Ende von Schleife über v.S.Lots
        loadedKind="mixed";  // ↳ Setzt loadedKind auf "mixed"
        FillBaskets(units);  // ↳ Ruft FillBaskets mit units auf
    }  // ↳ Ende von MixedCargo

    public void Cargo(string goods,int units,bool big)  // ↳ Definiert die Aktion Cargo
    {  // ↳ Beginn von Cargo
        basketScale=big?1.19f:1;  // ↳ Setzt basketScale auf je nach big entweder 1.19f oder 1
        units=Math.Clamp(units,0,barrow?Valley.BarrowLimit:big?Valley.BasketLimit:Valley.HandLimit);  // ↳ Setzt units auf den begrenzten Wert aus (units,0,barrow?Valley…
        if(loadedKind==goods&&loadedUnits==units&&secondCount==(barrow?Math.Max(0,units-12):0))return;  // ↳ Beendet den Aufruf, falls loadedKind==goods&&loadedUnits=…
        loadedKind=goods;  // ↳ Setzt loadedKind auf goods
        Array.Fill(contents,goods,0,units);  // ↳ Ruft Array.Fill auf
        FillBaskets(units);  // ↳ Ruft FillBaskets mit units auf
    }  // ↳ Ende von Cargo

    void FillBaskets(int units){  // ↳ Definiert die Aktion FillBaskets
        loadedUnits=units;  // ↳ Setzt loadedUnits auf units
        secondCount=barrow?Math.Max(0,units-12):0;  // ↳ Setzt secondCount auf je nach barrow entweder Math.Max(0… oder 0
        cargo.Mesh=Pack(0,units-secondCount);  // ↳ Setzt cargo.Mesh auf Pack(0,units-secondCount)
        if(barrow)extraCargo.Mesh=Pack(12,secondCount);  // ↳ Setzt extraCargo.Mesh auf Pack(12,secondCount), falls barrow
    }  // ↳ Ende von FillBaskets
    Mesh? Pack(int start,int count){  // ↳ Definiert Pack mit Rückgabetyp Mesh?
        if(count==0)return null;  // ↳ Liefert null, falls count==0
        string common=contents[start];  // ↳ Initialisiert common mit contents[start]
        for(int i=1;i<count;i++)if(contents[start+i]!=common)return ProduceMesh("",count,start);  // ↳ Wiederholt den Schritt, solange i<count
        return CargoMesh(common,count);  // ↳ Liefert CargoMesh(common,count)
    }  // ↳ Ende von Pack
    Mesh? CargoMesh(string goods,int units)=>ProduceMesh(goods,units,0);  // ↳ CargoMesh liefert ProduceMesh(goods,units,0)

    Mesh? ProduceMesh(string goods,int units,int start)  // ↳ Definiert ProduceMesh mit Rückgabetyp Mesh?
    {  // ↳ Beginn von ProduceMesh
        if(units<=0)return null;  // ↳ Liefert null, falls units<=0
        var lot=new Skin();  // ↳ Initialisiert lot mit ein neues Objekt vom Typ Skin
        if(goods=="apple")lot.Form("b2844b",new(-45,181,114),new(units<4?-21:5,203,133));  // ↳ Ruft lot.Form auf, falls goods=="apple"
        if(goods=="egg"){  // ↳ Führt den Zweig aus, wenn goods=="egg"
            lot.Form("c4944c",new(-45,177,112),new(7,195,123));  // ↳ Ruft lot.Form auf
            for(int j=0;j<20;j++){  // ↳ Wiederholt den Schritt, solange j<20
                var axis=Twist(j*2.4f);  // ↳ Initialisiert axis mit Twist(j*2.4f)
                lot.Rod(j%3==0?"ffe7a4":"e5bc70",axis*new Vector3(65,7,41),axis*new Vector3(92,19,-64),3);  // ↳ Ruft lot.Rod auf
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Bedingung goods=="egg"
        for(int i=0;i<units;i++){  // ↳ Wiederholt den Schritt, solange i<units
            string item=goods.Length==0?contents[start+i]:goods;  // ↳ Initialisiert item mit je nach goods.Length==0 entweder contents[start+i] oder goods
            if(item.StartsWith("pack.",StringComparison.Ordinal)){PackageShape(lot,item,i);continue;}  // ↳ Führt den Zweig aus, wenn item.StartsWith("pack.",StringComparison…
            if(Fishery.IsFish(item)){  // ↳ Führt den Zweig aus, wenn Fishery.IsFish(item)
                float along=(i%3-1)*67,level=31+i/3*45;  // ↳ Legt along, level vom Typ float an
                string scale=item=="carp"?"ae8251":"667b44";  // ↳ Initialisiert scale mit je nach item=="carp" entweder "ae8251" oder "667b44"
                lot.Dot(scale,5,level,along,131,32,31);  // ↳ Ruft lot.Dot auf
                lot.Dot("dbceaa",12,level,along+17,86,17,14);  // ↳ Ruft lot.Dot auf
                lot.Dot("212925",98,level+22,along+9,6,6,6);  // ↳ Ruft lot.Dot auf
                lot.Rod(scale,new(-102,level,along),new(-155,level+23,along),6,15);  // ↳ Ruft lot.Rod auf
                lot.Rod(scale,new(-102,level,along),new(-155,level-22,along),6,15);  // ↳ Ruft lot.Rod auf
                continue;  // ↳ Wechselt zum nächsten Durchlauf
            }  // ↳ Ende von Bedingung Fishery.IsFish(item)
            if(goods.Length==0&&(item=="egg"||Valley.Content.Recipe(item))){  // ↳ Führt den Zweig aus, wenn goods.Length==0&&(item=="egg"||Valley…
                // Only a uniform crate needs the full packing grid.
                float angleInLot=i*MathF.Tau/units;  // ↳ Initialisiert angleInLot mit i*MathF.Tau/units
                float px=120*MathF.Sin(angleInLot),pz=80*MathF.Cos(angleInLot);  // ↳ Legt px, pz vom Typ float an
                if(item=="egg")lot.Egg(px,35,pz,i);  // ↳ Ruft lot.Egg auf, falls item=="egg"
                else lot.Preserve(px,-27,pz,item is "sauce" or "broth");  // ↳ Führt den Alternativzweig aus
                continue;  // ↳ Wechselt zum nächsten Durchlauf
            }  // ↳ Ende von Bedingung goods.Length==0&&(item=…
            if(goods=="egg"||Valley.Content.Recipe(goods)){  // ↳ Führt den Zweig aus, wenn goods=="egg"||Valley.Content.Recipe…
                int columns=Math.Min(units,units>8?5:units>6?4:3);  // ↳ Initialisiert columns mit den kleineren Wert aus (units,units>8?5:units>6?4:3)
                int rows=(units+columns-1)/columns,row=i/columns;  // ↳ Legt rows, row vom Typ int an
                int rowCount=Math.Min(columns,units-row*columns);  // ↳ Initialisiert rowCount mit den kleineren Wert aus (columns,units-row*columns)
                float across=(i%columns-(rowCount-1)*.5f)*80;  // ↳ Initialisiert across mit (i%columns-(rowCount-1)*.5f)*80
                float along=(row-(rows-1)*.5f)*79;  // ↳ Initialisiert along mit (row-(rows-1)*.5f)*79
                if(goods=="egg")lot.Egg(across,35,along,i);  // ↳ Ruft lot.Egg auf, falls goods=="egg"
                else lot.Preserve(across,-27,along,goods is "sauce" or "broth");  // ↳ Führt den Alternativzweig aus
                continue;  // ↳ Wechselt zum nächsten Durchlauf
            }  // ↳ Ende von Bedingung goods=="egg"||Valley.Content…
            float angle=(i-1)*MathF.Tau/Math.Max(1,Math.Min(8,units-1));  // ↳ Initialisiert angle mit (i-1)*MathF.Tau/Math.Max(1,Math.Min(8…
            float ring=i==0?0:i<9?1:.53f;  // ↳ Initialisiert ring mit je nach i==0 entweder 0 oder i<9?1:.53f
            if(i>=9)angle=(i-9)*MathF.Tau/5+.33f;  // ↳ Setzt angle auf (i-9)*MathF.Tau/5+.33f, falls i>=9
            float x=148*ring*MathF.Sin(angle),z=99*ring*MathF.Cos(angle);  // ↳ Legt x, z vom Typ float an
            float y=(units<4?12:38)+(i>=9?55:0);  // ↳ Initialisiert y mit (units<4?12:38)+(i>=9?55:0)
            if(item=="apple")lot.Apple(x,y,z,i);  // ↳ Ruft lot.Apple auf, falls item=="apple"
            else if(item is "lavender" or "sunflower" or "phacelia" or "rose" or "lily" or "zinnia" or "cosmos" or Valley.Wildflower){  // ↳ Schnittblumen und Phacelia tragen Stiel und Blüte.
                lot.Rod("497241",new(x,y,z),new(x+28,y+142,z),7);  // ↳ Ruft lot.Rod auf
                if(item is "lavender" or "phacelia")lot.Dot(item=="phacelia"?"6f72c4":"9866ad",x+26,y+143,z,22,57,24);  // ↳ Setzt die Blütenähre, Phacelia blauviolett
                else if(item=="rose"){lot.Dot("a8233b",x+26,y+146,z,29,27,29);lot.Dot("7a1428",x+26,y+158,z,13,12,13);}  // ↳ Rote Rosenblüte mit dunklem Herz
                else if(item=="lily"){lot.Dot("f3eedd",x+26,y+150,z,40,24,40);lot.Dot("e0bf4c",x+26,y+156,z,12,10,12);}  // ↳ Weißer Trichter mit gelbem Schlund
                else if(item=="zinnia"){lot.Dot("d1314f",x+26,y+148,z,31,20,31);lot.Dot("e3b52a",x+26,y+156,z,9,8,9);}  // ↳ Flacher karminroter Zinnienkopf mit gelber Mitte
                else if(item=="cosmos"){lot.Dot("e98bbd",x+26,y+150,z,35,12,35);lot.Dot("e2b324",x+26,y+154,z,11,9,11);}  // ↳ Offene rosa Blüte mit gelber Scheibe
                else if(item==Valley.Wildflower){lot.Dot("f4f1e6",x+18,y+146,z,20,10,20);lot.Dot("7a4fae",x+32,y+152,z+9,11,20,11);lot.Dot("d8261c",x+27,y+153,z-9,17,10,17);}  // ↳ Margerite, Wiesensalbei und Mohn
                else {  // ↳ Führt den Alternativzweig aus
                    lot.Dot("eab337",x+26,y+142,z,47,49,26);  // ↳ Ruft lot.Dot auf
                    lot.Dot("744627",x+26,y+142,z+17,30,30,16);  // ↳ Ruft lot.Dot auf
                }  // ↳ Ende von Alternativzweig
            }else if(item is "beet" or "kohlrabi"){  // ↳ Ende von Bedingung item is "lavender" or…
                lot.Dot(item=="beet"?"842943":"a5be64",x,y,z,47,43,47);  // ↳ Ruft lot.Dot auf
                lot.Dot("598433",x+8,y+53,z+6,25,30,17);  // ↳ Ruft lot.Dot auf
            }else if(item is "pea" or "bean" or "zucchini" or "cucumber" or "broadbean" or "chili"){  // ↳ Ende von Bedingung item is "beet" or "kohlrabi"
                float w=item switch{"zucchini"=>28,"cucumber"=>22,"broadbean"=>15,"chili"=>9,_=>11};  // ↳ Chilischoten sind die schmalsten Stangen im Korb.
                for(int t=-1;t<2;t++)lot.Rod(item switch{"zucchini"=>"367044","cucumber"=>"4d7d3b","chili"=>"b3201b",_=>"7fa14a"},new(x+t*13,y-8,z-48),new(x+18+t*13,y+54,z+38),w,w*(item=="chili"?.35f:.7f));  // ↳ Rote Chilis laufen spitz zu, die übrigen Hülsen und Früchte nur leicht.
            }else if(item is "chard" or "basil" or "chive" or "spinach" or "kale" or "lambslettuce" or "parsley" or "mint" or "oilradish"){  // ↳ Ende von Bedingung item is "pea" or "bean" or…
                for(int t=-2;t<=2;t++){  // ↳ Wiederholt den Schritt, solange t<=2
                    lot.Rod(item=="chard"?"dc7854":"93ae4e",new(x,y,z),new(x+t*16,y+78,z+t*8),6,4);  // ↳ Ruft lot.Rod auf
                    if(item!="chive")lot.Dot(item=="kale"?"346346":"649240",x+t*17,y+74,z+t*8,21,34,11);  // ↳ Ruft lot.Dot auf, falls item!="chive"
                }  // ↳ Ende von Zählschleife
            }else if(item is "carrot" or "parsnip" or "scorzonera"){  // ↳ Möhre, Pastinake und Schwarzwurzel liegen als Wurzel mit grünem Schopf im Korb.
                lot.Rod(item switch{"parsnip"=>"e6d9b0","scorzonera"=>"3b2e26",_=>"df8938"},new(x,y-18,z-17),new(x+12,y+64,z+26),8,item switch{"parsnip"=>26,"scorzonera"=>14,_=>22});  // ↳ Die Pastinake ist cremeweiß und breit, die Schwarzwurzel dunkel und schlank.
                lot.Dot("629545",x+16,y+90,z+38,21,32,14);  // ↳ Ruft lot.Dot auf
            }else if(item=="leek"){  // ↳ Lauch liegt als Stange mit weißem Schaft und grünen Blättern im Korb.
                lot.Rod("e9ecd6",new(x,y-18,z-17),new(x+10,y+44,z+14),13,13);  // ↳ Weißer Schaft.
                lot.Rod("4f7d4a",new(x+10,y+44,z+14),new(x+20,y+92,z+40),12,7);  // ↳ Blaugrüne Blätter am oberen Ende.
            }else{  // ↳ Ende von Bedingung item=="carrot"
                string colour=item switch{"tomato"=>"c4432d","lettuce"=>"8eb252",  // ↳ Initialisiert colour mit den passenden Fall für item
                    "berry"=>"b3242b","pumpkin"=>"d47824","watermelon"=>"3d6b35","potato"=>"b8955e",  // ↳ Für "berry" gilt "b3242b"
                    "onion"=>"c79a52","garlic"=>"ece4d2","celery"=>"c9c29a","fennel"=>"dde5c0","broccoli"=>"3f6e3a","paprika"=>"c8321e","aubergine"=>"4a2448","radicchio"=>"8c2440",  // ↳ Gemüsepaprika liegt reif und rot, die Aubergine dunkelviolett im Korb.
                    "romanesco"=>"9cc04f",_=>"bf3d5a"};  // ↳ Romanesco liegt hellgrün auf dem Stand
                float r=item switch{"pumpkin"=>56,"watermelon"=>58,"lettuce"=>49,"broccoli"=>40,"romanesco"=>38,"celery"=>40,"fennel"=>38,  // ↳ Initialisiert r mit den passenden Fall für item
                    "tomato"=>37,"radicchio"=>40,"aubergine"=>36,"paprika"=>34,"onion"=>27,"potato"=>26,"berry"=>23,"garlic"=>22,_=>28};  // ↳ Die Paprika ist etwas kleiner als eine Fleischtomate, die Aubergine liegt dazwischen.
                lot.Dot(colour,x,y,z,r,r*.91f,r);  // ↳ Ruft lot.Dot auf
                lot.Dot("5e863c",x+6,y+r*.87f,z,21,item=="radish"?33:7,13);  // ↳ Ruft lot.Dot auf
            }  // ↳ Ende von Alternativzweig
        }  // ↳ Ende von Zählschleife
        return lot.Bake(fabric);  // ↳ Liefert lot.Bake(fabric)
    }  // ↳ Ende von ProduceMesh

    // Only the person performing a task needs its utensils. Reuse the mesh for later orders.
    void Hold(MeshInstance3D hand,string kind,Basis axes,Vector3 centre)  // ↳ Definiert die Aktion Hold
    {  // ↳ Beginn von Hold
        if(!equipment.TryGetValue(kind,out var model)){  // ↳ Führt den Zweig aus, wenn !equipment.TryGetValue(kind,out var…
            var m=new Skin();  // ↳ Initialisiert m mit ein neues Objekt vom Typ Skin
            switch(kind){  // ↳ Wählt den Fall für kind
                case "mow":case "prune":case "companion":GardenTool(m,kind);break;  // ↳ Behandelt den Wert "mow"
                case "egg":m.Egg(0,0,0,0);break;  // ↳ Behandelt den Wert "egg"
                case "jam":case "sauce":m.Preserve(0,0,0,kind=="sauce");break;  // ↳ Behandelt den Wert "jam"
                case "rod":  // ↳ Behandelt den Wert "rod"
                    m.Rod("69402a",new(0,0,-203),new(0,0,124),15);  // ↳ Ruft m.Rod auf
                    m.Rod("223b3b",new(0,0,110),new(0,0,1070),11,7);  // ↳ Ruft m.Rod auf
                    m.Rod("416670",new(0,0,1060),new(0,0,2060),7,3);  // ↳ Ruft m.Rod auf
                    m.Rod("ecaf43",new(0,0,2020),new(0,0,2080),5);  // ↳ Ruft m.Rod auf
                    m.Rod("798986",new(-35,-62,-25),new(35,-62,-25),38);  // ↳ Ruft m.Rod auf
                    m.Rod("354e4a",new(0,-52,-25),new(0,0,-25),11);  // ↳ Ruft m.Rod auf
                    for(int i=1;i<=5;i++)m.Rod("a5adb0",new(0,0,400*i),new(0,0,400*i+11),11-i);  // ↳ Wiederholt den Schritt, solange i<=5
                    break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
                case "line":  // ↳ Behandelt den Wert "line"
                    m.Rod("d3e2d5",new(0,0,0),new(0,1000,0),1.25f);  // ↳ Ruft m.Rod auf
                    m.Dot("eb6438",0,18,0,18,27,18);  // ↳ Ruft m.Dot auf
                    m.Rod("fff3d4",new(0,26,0),new(0,67,0),5);  // ↳ Ruft m.Rod auf
                    break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
                case "vial":  // ↳ Behandelt den Wert "vial"
                    m.Form("c6dee3",new(-72,32,32),new(42,35,35),new(61,20,20),new(74,20,20));  // ↳ Ruft m.Form auf
                    m.Form("68adb9",new(-63,34,34),new(-8,36,36));  // ↳ Ruft m.Form auf
                    m.Form("2a5b66",new(71,24,24),new(91,24,24));  // ↳ Ruft m.Form auf
                    for(int i=0;i<4;i++)m.Rod("fff3d4",new(4,i*15-15,-35),new(20,i*15-15,-29),2);  // ↳ Wiederholt den Schritt, solange i<4
                    break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
                case "pail":  // ↳ Behandelt den Wert "pail"
                    m.Hollow("408a93",new(-110,110,110),new(129,149,149),new(129,142,142),new(-100,103,103));  // ↳ Ruft m.Hollow auf
                    m.Form("c4d2cb",new(125,152,152),new(142,152,152));  // ↳ Ruft m.Form auf
                    m.Form("446863",new(76,136,136),new(81,137,137));  // ↳ Ruft m.Form auf
                    m.Curve("829a99",5,new(-141,90,0),new(-93,240,0),new(93,240,0),new(141,90,0));  // ↳ Ruft m.Curve auf
                    break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
                case "brush":  // ↳ Behandelt den Wert "brush"
                    m.Form("cda76a",new(-54,82,37),new(-24,74,33));  // ↳ Ruft m.Form auf
                    m.Form("824929",new(-24,81,39),new(-8,81,39),new(-2,73,32));  // ↳ Ruft m.Form auf
                    m.Curve("ae7d46",11,new(-47,-7,0),new(-35,14,0),new(35,14,0),new(47,-7,0));  // ↳ Ruft m.Curve auf
                    break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
                case "grain":  // ↳ Behandelt den Wert "grain"
                    m.Form("c69e68",new(-93,57,51),new(-70,83,70),new(22,79,67),new(52,59,48),new(86,68,58));  // ↳ Ruft m.Form auf
                    m.Form("687c45",new(-59,85,72),new(-18,83,71));  // ↳ Ruft m.Form auf
                    m.Form("f0ce99",new(68,71,59),new(89,73,61));  // ↳ Ruft m.Form auf
                    for(int i=-2;i<=2;i++)  // ↳ Wiederholt den Schritt, solange i<=2
                        m.Dot("ebc364",i*18,91,0,20,7,51-3*i*i);  // ↳ Ruft m.Dot auf
                    break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
                case "pan":  // ↳ Behandelt den Wert "pan"
                    m.Hollow("9b502d",new(-76,101,101),new(-57,118,118),new(56,126,126),  // ↳ Ruft m.Hollow auf
                        new(55,119,119),new(-38,113,113));  // ↳ Übergibt new(55,119,119)
                    m.Form("da8d47",new(39,128,128),new(51,128,128));  // ↳ Ruft m.Form auf
                    m.Form("98402f",new(-76,103,103),new(20,119,119));  // ↳ Ruft m.Form auf
                    m.Rod(Steel,new(102,14,0),new(185,32,0),13);  // ↳ Ruft m.Rod auf
                    m.Rod("754629",new(152,29,0),new(258,46,0),18);  // ↳ Ruft m.Rod auf
                    m.Rod("ddad6d",new(151,29,0),new(160,30,0),19);  // ↳ Ruft m.Rod auf
                    break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
                case "spoon":  // ↳ Behandelt den Wert "spoon"
                    m.Dot("bd8c55",0,16,0,26,38,12);  // ↳ Ruft m.Dot auf
                    m.Rod("bc8651",new(0,26,0),new(0,291,0),9,15);  // ↳ Ruft m.Rod auf
                    break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
                case "book":  // ↳ Behandelt den Wert "book"
                    m.Form("385c45",new(-11,125,94),new(0,130,97));  // ↳ Ruft m.Form auf
                    m.Form("f3e5b7",new(0,125,91),new(9,124,91));  // ↳ Ruft m.Form auf
                    for(int i=-2;i<=2;i++)  // ↳ Wiederholt den Schritt, solange i<=2
                        m.Rod("84725c",new(-65,10,i*20),new(71,10,i*20),2);  // ↳ Ruft m.Rod auf
                    m.Rod(Copper,new(-54,12,74),new(54,12,74),6);  // ↳ Ruft m.Rod auf
                    break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
                case "pencil":  // ↳ Behandelt den Wert "pencil"
                    m.Rod("604330",new(0,0,0),new(0,21,0),1.5f,6);  // ↳ Ruft m.Rod auf
                    m.Rod("ecad42",new(0,20,0),new(0,164,0),6);  // ↳ Ruft m.Rod auf
                    break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
                default:throw new ArgumentException(nameof(kind));  // ↳ Behandelt alle übrigen Werte
            }  // ↳ Ende von Fallunterscheidung für kind
            equipment.Add(kind,model=m.Bake(fabric));  // ↳ Ergänzt kind in equipment
        }  // ↳ Ende von Bedingung !equipment.TryGetValue(kind,out…
        hand.Visible=true;  // ↳ Setzt hand.Visible auf true
        if(hand.Mesh!=model)hand.Mesh=model;  // ↳ Setzt hand.Mesh auf model, falls hand.Mesh!=model
        hand.Transform=new(axes,centre);  // ↳ Setzt hand.Transform auf eine neue Instanz mit (axes,centre)
    }  // ↳ Ende von Hold

    // Two-link IK keeps boot contact independent of the body sway. Elbows bend to the
    // side so both hands can reach the same handle without crossing the torso.
    static void Reach(Node3D a,Node3D b,Vector3 start,Vector3 target,Vector3 pole,float upper,float lower)  // ↳ Definiert die Aktion Reach
    {  // ↳ Beginn von Reach
        var offset=target-start;  // ↳ Initialisiert offset mit target-start
        var axis=offset.Normalized();  // ↳ Initialisiert axis mit offset.Normalized()
        float length=Math.Clamp(offset.Length(),MathF.Abs(upper-lower)+.001f,upper+lower-.0001f);  // ↳ Initialisiert length mit den begrenzten Wert aus (offset.Length(),MathF.Abs(upper-lower)+…
        var bend=(pole-axis*pole.Dot(axis)).Normalized();  // ↳ Initialisiert bend mit (pole-axis*pole.Dot(axis)).Normalized()
        float along=(upper*upper-lower*lower+length*length)/(2*length);  // ↳ Initialisiert along mit (upper*upper-lower*lower+length*length)/…
        var joint=start+axis*along+bend*MathF.Sqrt(MathF.Max(0,upper*upper-along*along));  // ↳ Initialisiert joint mit start+axis*along+bend*MathF.Sqrt(MathF.Max…
        a.Transform=new(Upright(start-joint),start);  // ↳ Setzt a.Transform auf eine neue Instanz mit (Upright(start-joint),start)
        b.Transform=new(Upright(joint-(start+axis*length)),joint);  // ↳ Setzt b.Transform auf eine neue Instanz mit (Upright(joint-(start+axis*length)),joint)
    }  // ↳ Ende von Reach
    static float Smooth(float u){ u=Math.Clamp(u,0,1);return u*u*(3-2*u); }  // ↳ Definiert Smooth mit Rückgabetyp float
    float gait,blendTime,blendDuration=.15f;  // ↳ Legt gait, blendTime, blendDuration vom Typ float an
    string previousAction="";  // ↳ Initialisiert previousAction mit ""
    Transform3D fromHips;  // ↳ Legt fromHips vom Typ Transform3D an
    Basis fromShoulder,fromHead;  // ↳ Legt fromShoulder, fromHead vom Typ Basis an

    // Keep the intended support point (heel or toe) fixed while rolling the
    // sole. Boot soles extend 76 mm behind and 198 mm ahead of the ankle.
    static Vector3 RollContact(float angle)  // ↳ Definiert RollContact mit Rückgabetyp Vector3
    {  // ↳ Beginn von RollContact
        float z=angle<0?-.076f:.198f;  // ↳ Initialisiert z mit je nach angle<0 entweder -.076f oder .198f
        var pivot=new Vector3(0,-.091f,z);  // ↳ Initialisiert pivot mit ein neues Objekt vom Typ Vector3
        return pivot-Pitch(angle)*pivot;  // ↳ Liefert pivot-Pitch(angle)*pivot
    }  // ↳ Ende von RollContact

    public void Pose(float seconds,float walkMetres,string action,float workProgress,string product="")  // ↳ Definiert die Aktion Pose
    {  // ↳ Beginn von Pose
        if(hips==null)return;  // ↳ Beendet den Aufruf, falls hips==null
        if(action is "uproot" or "loosen_soil")action="weed";  // ↳ Beide Handgriffe setzen in Bodennähe an.
        if(action=="clear_wood")action="prune";  // ↳ Die Baumsäge folgt dem Arbeitsgriff für den Gehölzschnitt.  // ↳ Setzt action auf "weed", falls action=="uproot"
        action=Posture(action,seconds,workProgress);  // ↳ Tätigkeiten ohne eigene Pose zuordnen und Ruhe- und Gestenuhr führen (BodyLanguage.cs)
        float dt=seconds-priorTime;  // ↳ Initialisiert dt mit seconds-priorTime
        bool reset=priorTime<0||dt<0;  // ↳ Initialisiert reset mit priorTime<0||dt<0
        BalanceLoad(action,dt,reset);  // ↳ Schritt und Oberkörper erhalten die Last aus demselben Bild.
        bool carryingCan=action is "carry_can" or "hold_can";  // ↳ Initialisiert carryingCan mit action is "carry_can" or "hold_can"
        float walking=action is "walk" or "carry" or "carry_can"?1:0;  // ↳ Initialisiert walking mit je nach action is "walk" or… entweder 1 oder 0
        if(atTap&&action is "fill" or "store"){  // ↳ Führt den Zweig aus, wenn atTap&&action is "fill" or "store"
            walkMetres+=approach*stepIn;  // ↳ Ergänzt walkMetres um approach*stepIn
            walking=Math.Min(1,approach*2.7f)*MathF.Sin(stepIn*MathF.PI);  // ↳ Setzt walking auf Math.Min(1,approach*2.7f)*MathF.Sin…
        }  // ↳ Ende von Bedingung atTap&&action is "fill" or…
        if(glassVisit&&action=="water"){  // ↳ Führt den Zweig aus, wenn glassVisit&&action=="water"
            walkMetres+=1.09f*stepIn;  // ↳ Ergänzt walkMetres um 1.09f*stepIn
            walking=MathF.Sin(stepIn*MathF.PI);  // ↳ Setzt walking auf MathF.Sin(stepIn*MathF.PI)
            workProgress=Math.Clamp((workProgress-.22f)/.56f,0,1);  // ↳ Setzt workProgress auf den begrenzten Wert aus ((workProgress-.22f)/.56f,0,1)
        }  // ↳ Ende von Bedingung glassVisit&&action=="water"
        SeatHeading(ref walkMetres,ref walking);  // ↳ Ruft SeatHeading auf
        if(reset)blendTime=1;  // ↳ Setzt blendTime auf 1, falls reset
        else if(action!=previousAction){  // ↳ Sonst gilt die Bedingung action!=previousAction
            // Crossfade the body and IK goals, never interpolate the limb lengths.
            fromHips=hips.Transform;fromShoulder=shirt.Basis;fromHead=head.Basis;  // ↳ Setzt fromHips auf hips.Transform
            foreach(var pair in sides){pair.FromGrip=pair.Grip;pair.FromAnkle=pair.Unadjusted;}  // ↳ Verarbeitet jedes pair aus sides
            bool crouched=action=="nurse"||fromHips.Origin.Y<.79f||action is "plant" or "sow" or "feed" or "harvest" or "weed";  // ↳ Initialisiert crouched mit action=="nurse"||fromHips.Origin.Y<…
            blendDuration=crouched?.266f:walking>0?.125f:.164f;  // ↳ Setzt blendDuration auf je nach crouched entweder .266f oder walking>0?.125f:…
            blendTime=0;  // ↳ Setzt blendTime auf 0
        }  // ↳ Ende von Bedingung action!=previousAction
        previousAction=action;  // ↳ Setzt previousAction auf action
        blendTime=Math.Min(1,blendTime+Math.Max(0,dt));  // ↳ Setzt blendTime auf den kleineren Wert aus (1,blendTime+Math.Max(0,dt))
        float blend=Smooth(blendTime/blendDuration);  // ↳ Initialisiert blend mit Smooth(blendTime/blendDuration)
        float footBlend=Smooth(blendTime/.13f);  // ↳ Initialisiert footBlend mit Smooth(blendTime/.13f)
        gait=reset?walking:Mathf.MoveToward(gait,walking,MathF.Max(0,dt)*7.4f);  // ↳ Setzt gait auf je nach reset entweder walking oder Mathf.MoveToward…
        priorTime=seconds;  // ↳ Setzt priorTime auf seconds
        // Walking has no timed work phase, so the incoming quotient may be 0 / 0.
        float p=float.IsFinite(workProgress)?Math.Clamp(workProgress,0,1):0;  // ↳ Initialisiert p mit je nach float.IsFinite… entweder Math.Clamp… oder 0
        float envelope=Smooth(p/.17f)*Smooth((1-p)/.17f);  // ↳ Initialisiert envelope mit Smooth(p/.17f)*Smooth((1-p)/.17f)
        float t=seconds+phaseBias;  // ↳ Initialisiert t mit seconds+phaseBias
        // A planted foot moves back in object space by the distance the body advanced.
        const float stride=1.28f;  // ↳ Initialisiert stride mit 1.28f
        float cycle=walkMetres/stride;  // ↳ Initialisiert cycle mit walkMetres/stride
        cycle-=MathF.Floor(cycle);  // ↳ Zieht MathF.Floor(cycle) von cycle ab
        float beat=cycle*MathF.Tau, sway=MathF.Sin(beat)*gait;  // ↳ Legt beat, sway vom Typ float an
        float breath=MathF.Sin(t*1.94f);  // ↳ Initialisiert breath mit MathF.Sin(t*1.94f)
        float rest=action is "idle" or "greet"?MathF.Sin(t*.85f+.35f):0;  // ↳ Initialisiert rest mit je nach action is "idle" or… entweder MathF.Sin(t*.85f+… oder 0
        // Nearby neighbours alternate an open-hand gesture with an answering nod.
        float part=(seconds+phaseBias*.36f)%8;  // ↳ Initialisiert part mit (seconds+phaseBias*.36f)%8
        if(((int)MathF.Round(phaseBias/1.31f)&1)!=0)part=(part+4)%8;  // ↳ Setzt part auf (part+4)%8, falls ((int)MathF.Round(phaseBias/1.31f)&1)!=0
        float gesture=action=="greet"?Smooth(part/.64f)*Smooth((2.91f-part)/.81f):0;  // ↳ Initialisiert gesture mit je nach action=="greet" entweder Smooth(part/.64f… oder 0
        float nod=action=="greet"?Smooth((part-5)/.26f)*Smooth((5.64f-part)/.34f):0;  // ↳ Initialisiert nod mit je nach action=="greet" entweder Smooth((part-5)/… oder 0
        bool picking=action=="pick", planting=action=="plant";  // ↳ Legt picking, planting vom Typ bool an
        bool tending=action is "nurse" or "prune" or "mow";  // ↳ Initialisiert tending mit action is "nurse" or "prune" or "mow"
        bool dig=action=="hoe", low=action is "sow" or "harvest" or "feed" or "weed" or "plant" or "nurse", build=action=="build";  // ↳ Legt dig, low, build vom Typ bool an
        bool watering=carryingCan||action is "water" or "fill" or "store" or "hen_water", loaded=action is "carry" or "sell" or "load" or "deliver" or "holding";  // ↳ Legt watering, loaded vom Typ bool an
        bool wheeling=barrow&&loaded;  // ↳ Initialisiert wheeling mit barrow&&loaded
        bool nest=action is "hen_collect" or "hen_breed", grain=action=="hen_feed";  // ↳ Legt nest, grain vom Typ bool an
        bool signing=action is "hen_hen" or "hen_rooster" or "hen_give";  // ↳ Initialisiert signing mit action is "hen_hen" or "hen_rooster" or…
        // Resolve fruit motion by order progress so a reloaded order resumes at the same pose.
        float lower=planting?Smooth(p/.44f):0;  // ↳ Initialisiert lower mit je nach planting entweder Smooth(p/.44f) oder 0
        if(planting)envelope=lower*Smooth((1-p)/.24f);  // ↳ Setzt envelope auf lower*Smooth((1-p)/.24f), falls planting
        float lean=planting?.362f*envelope:0;  // ↳ Initialisiert lean mit je nach planting entweder .362f*envelope oder 0
        float pickUp=picking?Smooth(p/.34f):0;  // ↳ Initialisiert pickUp mit je nach picking entweder Smooth(p/.34f) oder 0
        float transfer=picking?Smooth((p-.43f)/.35f):0;  // ↳ Initialisiert transfer mit je nach picking entweder Smooth((p-.43f)/… oder 0
        float stretch=pickUp-transfer;  // ↳ Initialisiert stretch mit pickUp-transfer
        float pull=.5f-.5f*MathF.Cos(p*MathF.Tau*2);  // ↳ Initialisiert pull mit .5f-.5f*MathF.Cos(p*MathF.Tau*2)
        float work=low?1:action switch{  // ↳ Initialisiert work mit je nach low entweder 1 oder action switch{…
            "mow"=>.18f,"prune"=>-.058f,"hoe"=>.371f+.217f*pull,"build"=>.4f,"water"=>.2f,"fill"=>.25f,  // ↳ Für "mow" gilt .18f
            "hen_water" or "hen_feed"=>.12f,"hen_care"=>.26f+.08f*pull,  // ↳ Für "hen_water" or "hen_feed" gilt .12f
            "hen_collect" or "hen_breed"=>.18f,"cook" or "jar"=>.14f,_=>0f};  // ↳ Für "hen_collect" or… gilt .18f
        float setDown=action=="load"?1-Smooth(p/.84f):action=="deliver"?Smooth(p/.84f):action=="sell"?envelope:0;  // ↳ Initialisiert setDown mit je nach action=="load" entweder 1-Smooth(p/.84f) oder action=="deliver"…
        float bend=wheeling?.12f+.47f*setDown:loaded?.35f*setDown:work*envelope;  // ↳ Initialisiert bend mit je nach wheeling entweder .12f+.47f*setDown oder loaded?.35f*setDo…
        float crouch=bend*(low?.450f:wheeling?.29f:.213f);  // ↳ Initialisiert crouch mit bend*(low?.450f:wheeling?.29f:.213f)
        float lift=1-pull;  // ↳ Initialisiert lift mit 1-pull
        float load=carryingCan?startingLitres/Math.Max(.1f,capacity):loaded?.56f+.44f*effort:shopping!=null?.39f:0;  // ↳ Initialisiert load mit je nach carryingCan entweder startingLitres/Ma… oder loaded?.56f+…
        var origin=new Vector3(-sway*.029f+.025f*rest,.966f-gait*(.042f+(.015f-.006f*effort)*MathF.Cos(beat*2))-crouch-.009f*load-.019f*effort,  // ↳ Initialisiert origin mit ein neues Objekt vom Typ Vector3
                                -.13f*bend+lean-.014f*load);  // ↳ Übergibt -.13f*bend+lean-.014f*load
        var waist=Twist(-.085f*MathF.Cos(beat)*gait-.041f*rest)*Roll(.037f*sway-.032f*rest)*Pitch(.54f*bend);  // ↳ Initialisiert waist mit Twist(-.085f*MathF.Cos(beat)*gait-…
        SeatHips(ref origin,ref waist,breath);  // ↳ Ruft SeatHips auf
        Contrapposto(ref origin,ref waist);  // ↳ Im ruhigen Stand das Becken über das Standbein verlagern
        if(blend<1){  // ↳ Führt den Zweig aus, wenn blend<1
            origin=fromHips.Origin.Lerp(origin,blend);  // ↳ Setzt origin auf fromHips.Origin.Lerp(origin,blend)
            waist=fromHips.Basis.Slerp(waist,blend);  // ↳ Setzt waist auf fromHips.Basis.Slerp(waist,blend)
        }  // ↳ Ende von Bedingung blend<1
        Span<float> strides=stackalloc float[2];  // ↳ Keine neuen Laufzeitobjekte pro Schritt anlegen.
        for(int i=0;i<2;i++){  // ↳ Vor dem Oberkörper beide belasteten Füße auf die Geländeoberfläche setzen.
            int side=i*2-1;var pair=sides[i];  // ↳ Der Versatz der Beine beträgt einen halben Schritt.
            float phase=(cycle+.5f*i)%1;  // ↳ Initialisiert phase mit (cycle+.5f*i)%1
            float swing=MathF.Max(0,phase*2-1);  // ↳ Initialisiert swing mit den größeren Wert aus (0,phase*2-1)
            float air=MathF.Sin(swing*MathF.PI);  // ↳ Initialisiert air mit MathF.Sin(swing*MathF.PI)
            float strideZ=phase<=.5f?.32f-1.28f*phase:-.32f+.64f*Smooth(swing);  // ↳ Initialisiert strideZ mit je nach phase<=.5f entweder .32f-1.28f*phase oder -.32f+.64f*Smooth…
            strides[i]=strideZ;  // ↳ Den zugehörigen Abstand für die Gegenbewegung der Arme merken.
            float toe=gait*(phase<.5f  // ↳ Initialisiert toe mit gait*(phase<.5f ?-.14f*(1-Smooth(phase/…
                ?-.14f*(1-Smooth(phase/.078f))+.22f*Smooth((phase-.39f)/.11f)  // ↳ Ergänzt den Wert für toe
                :.22f-.36f*swing+.185f*MathF.Sin(swing*MathF.Tau));  // ↳ Ergänzt den Wert für toe
            float step=air*air*.078f*gait;  // ↳ Initialisiert step mit air*air*.078f*gait
            float yaw=side*(.109f+.245f*bend-.035f*gait);  // ↳ Initialisiert yaw mit side*(.109f+.245f*bend-.035f*gait)
            var ankle=new Vector3(side*(.11f-.031f*gait+.061f*bend),.091f+step,  // ↳ Initialisiert ankle mit new Vector3(side*(.11f-.031f*gait+…
                gait*strideZ+(1-gait)*side*(.05f+.082f*bend))+Twist(yaw)*RollContact(toe);  // ↳ Übergibt gait*strideZ+(1-gait)*side*(.05f+…
            ankle=SeatFoot(side,ankle);  // ↳ Setzt ankle auf SeatFoot(side,ankle)
            if(planting&&i==1)ankle+=new Vector3(0,.066f*MathF.Sin(envelope*MathF.PI),lean*.91f);  // ↳ Ergänzt ankle um new Vector3(0,.066f*MathF.Sin…, falls planting&&i==1
            if(footBlend<1){  // ↳ Führt den Zweig aus, wenn footBlend<1
                // ↳ Den Fuß vor dem Abstellen kurz anheben, damit die Sohle nicht über den Boden schleift.
                var previous=pair.FromAnkle;  // ↳ Initialisiert previous mit pair.FromAnkle
                float clearance=Math.Min(.061f,previous.DistanceTo(ankle)*.23f)*MathF.Sin(footBlend*MathF.PI);  // ↳ Initialisiert clearance mit Math.Min(.061f,previous.DistanceTo(ankle)*…
                var next=previous.Lerp(ankle,footBlend);  // ↳ Initialisiert next mit previous.Lerp(ankle,footBlend)
                next.Y=Math.Max(next.Y,.091f+RollContact(toe).Y)+clearance;  // ↳ Setzt next.Y auf Math.Max(next.Y,.091f+RollContact(toe).Y)…
                ankle=next;  // ↳ Setzt ankle auf next
            }  // ↳ Ende von Bedingung footBlend<1
            pair.Unadjusted=ankle;  // ↳ Setzt pair.Unadjusted auf ankle
            var boot=FootSupport(ref ankle,yaw,toe);  // ↳ Initialisiert boot mit FootSupport(ref ankle,yaw,toe)
            pair.Boot.Transform=new(boot,ankle);  // ↳ Gedrehte Schuhe an die ausgeglichene Knöchelhöhe setzen.
            pair.Stance=gait>.71f&&phase is >=.09f and <.39f&&footBlend>.92f;  // ↳ Nur das Standbein hinterlässt einen Abdruck.
            if(gait>0&&seat==0&&floor!=null){  // ↳ An Böschungen beide Beine an einer gemeinsamen Hüfte halten.
                var hip=origin+waist*new Vector3(side*.088f,0,0);  // ↳ Die seitliche Gewichtsverlagerung verändert die Reichweite beider Beine.
                var diff=hip-ankle;  // ↳ Ausschließlich die nötige Höhe verändern, nie die Beinlängen.
                float reach=MathF.Sqrt(Math.Max(0,.889f*.889f-diff.X*diff.X-diff.Z*diff.Z));  // ↳ Einen Millimeter Reserve vor dem ganz gestreckten Knie belassen.
                origin.Y-=Math.Max(0,diff.Y-reach);  // ↳ Die tiefere erreichbare Standposition gilt auch für Rumpf und getragene Last.
            }  // ↳ Ende der Haltungskorrektur.
        }  // ↳ Ende der Fußarbeit.
        hips.Transform=new(waist,origin);  // ↳ Setzt hips.Transform auf eine neue Instanz mit (waist,origin)
        float pitch=.044f+.052f*gait-.011f*breath+bend*(low?1.17f:1.04f)-.048f*load+.103f*effort+(shopping is not null and not CartSize.Handkorb?.106f:0)-.1f*seat;  // ↳ Initialisiert pitch mit .044f+.052f*gait-.011f*breath+bend*(low?1…
        float twist=(.128f-.075f*load)*MathF.Cos(beat)*gait+(low?.155f*MathF.Sin(p*MathF.Tau):0)-.14f*stretch+.057f*rest;  // ↳ Initialisiert twist mit (.128f-.075f*load)*MathF.Cos(beat)*gait+…
        var shoulder=Twist(twist+.106f*gesture+.14f*headLead)*Pitch(pitch)*Roll(-.042f*sway+.039f*rest);  // ↳ Initialisiert shoulder mit Twist(twist+.106f*gesture+.14f*headLead…
        shoulder=Carriage(shoulder,action);  // ↳ Weite Blicke, Gesten und Gegenneigung der Schultern ergänzen
        if(blend<1)shoulder=fromShoulder.Slerp(shoulder,blend);  // ↳ Setzt shoulder auf fromShoulder.Slerp(shoulder,blend), falls blend<1
        var spine=origin+waist.Y*(.05f+.004f*breath)-shoulder.Y*.032f;  // ↳ Initialisiert spine mit origin+waist.Y*(.05f+.004f*breath…
        shirt.Transform=new(shoulder,spine);  // ↳ Setzt shirt.Transform auf eine neue Instanz mit (shoulder,spine)
        var neck=spine+shoulder*new Vector3(0,.531f,.008f);  // ↳ Initialisiert neck mit spine+shoulder*new Vector3(0,.531f,.008f)
        float down=action=="prune"?-.44f:action=="mow"?.29f:(signing||action is "cook" or "jar")?.49f:grain||nest?.27f:0;  // ↳ Initialisiert down mit je nach action=="prune" entweder -.44f oder action=="mow"?…
        float glance=.15f*MathF.Sin(.94f*t)+.06f*MathF.Sin(t*1.71f);  // ↳ Initialisiert glance mit .15f*MathF.Sin(.94f*t)+.06f*MathF.Sin(t*1…
        var look=Twist(-.03f*sway+(1-gait)*glance*Drift-.27f*stretch+.72f*headLead)*  // ↳ Gesteuerte Blicke dämpfen das gleichmäßige Kopfpendeln
            Pitch(.024f+.132f*nod+.022f*breath+.69f*bend-.44f*stretch+.54f*transfer+down*envelope+.074f*load)*  // ↳ Ruft Pitch auf
            Roll(.029f*rest-.017f*sway);  // ↳ Ruft Roll mit .029f*rest-.017f*sway auf
        look=Regard(look,action);  // ↳ Blickziel, Nicken und Kopfhaltung zur Geste ergänzen
        if(blend<1)look=fromHead.Slerp(look,blend);  // ↳ Setzt look auf fromHead.Slerp(look,blend), falls blend<1
        head.Transform=new(look,neck);  // ↳ Setzt head.Transform auf eine neue Instanz mit (look,neck)
        // A brief, staggered blink, driven only by the same pause-aware visual clock.
        float blinkTime=(t+.73f)%(3.97f+.11f*phaseBias);  // ↳ Initialisiert blinkTime mit (t+.73f)%(3.97f+.11f*phaseBias)
        float blink=Smooth(blinkTime/.062f)*Smooth((.164f-blinkTime)/.085f);  // ↳ Initialisiert blink mit Smooth(blinkTime/.062f)*Smooth((…
        lids.Visible=blink>.07f;  // ↳ Setzt lids.Visible auf blink>.07f
        if(lids.Visible)lids.Transform=new(Basis.FromScale(new(1,blink,1)),new(0,.098f-.008f*blink,0));  // ↳ Setzt lids.Transform auf eine neue Instanz mit (Basis.FromScale(new(1,blink,1)),new(0,…, falls lids.Visible

        hoe.Visible=dig;mallet.Visible=build;can.Visible=watering;basket.Visible=loaded||picking||nest||action=="harvest";  // ↳ Setzt hoe.Visible auf dig
        cargo.Visible=loaded||action=="harvest";  // ↳ Setzt cargo.Visible auf loaded||action=="harvest"
        implement.Visible=accessory.Visible=false;  // ↳ Setzt implement.Visible auf accessory.Visible=false
        seedling.Visible=planting;  // ↳ Setzt seedling.Visible auf planting
        pickedFruit.Visible=picking&&p>=.35f;  // ↳ Setzt pickedFruit.Visible auf picking&&p>=.35f
        Vector3 branch=new(-.173f,1.827f,.469f);  // ↳ Initialisiert branch mit eine neue Instanz mit (-.173f,1.827f,.469f)
        Vector3 release=default;  // ↳ Initialisiert release mit default
        packet.Visible=action=="sow";  // ↳ Setzt packet.Visible auf action=="sow"
        if(action=="water_sample"){  // ↳ Führt den Zweig aus, wenn action=="water_sample"
            float sampleLift=Smooth((p-.18f)/.43f)*Smooth((1-p)/.25f);  // ↳ Initialisiert sampleLift mit Smooth((p-.18f)/.43f)*Smooth((1-p)/.25f)
            Hold(implement,"vial",Pitch(.11f-.25f*sampleLift),new(-.11f,1.026f+.298f*sampleLift,.484f-.186f*sampleLift));  // ↳ Ruft Hold auf
        }else if(action=="fish_catch"){  // ↳ Ende von Bedingung action=="water_sample"
            float cast=Smooth(p/.17f),liftRod=Smooth((p-.81f)/.17f);  // ↳ Legt cast, liftRod vom Typ float an
            float slope=.99f-.78f*cast+.64f*liftRod+.031f*MathF.Sin(16*p);  // ↳ Initialisiert slope mit .99f-.78f*cast+.64f*liftRod+.031f*MathF…
            Hold(implement,"rod",Pitch(-slope),new(.036f,1.069f+.086f*liftRod,.382f));  // ↳ Ruft Hold auf
            var tip=implement.Transform*new Vector3(0,0,2.073f);  // ↳ Initialisiert tip mit implement.Transform*new Vector3(0,0,2.073f…
            var sink=new Vector3(.072f,.123f+.009f*MathF.Sin(t*4),2.28f);  // ↳ Initialisiert sink mit ein neues Objekt vom Typ Vector3
            var bob=(tip-Up*.63f).Lerp(sink,cast*(1-liftRod));  // ↳ Initialisiert bob mit (tip-Up*.63f).Lerp(sink,cast*(1-liftRod))
            var axis=tip-bob;  // ↳ Initialisiert axis mit tip-bob
            Hold(accessory,"line",Upright(axis)*Basis.FromScale(new Vector3(1,axis.Length(),1)),bob);  // ↳ Ruft Hold auf
        }else if(action=="fish_pail"){  // ↳ Ende von Bedingung action=="fish_catch"
            Hold(implement,"pail",Pitch(1.76f*envelope),new(.03f,.879f+.122f*envelope,.407f));  // ↳ Ruft Hold auf
        }else if(action=="hen_care"){  // ↳ Ende von Bedingung action=="fish_pail"
            // Brush the edge of the enclosure rather than reaching for a bird elsewhere in the run.
            var grip=new Vector3(-.14f+.112f*MathF.Sin(2*MathF.Tau*p),.995f+.03f*pull,.528f);  // ↳ Initialisiert grip mit ein neues Objekt vom Typ Vector3
            var brushPoint=new Vector3(-.248f,.844f,.148f).Lerp(grip,envelope);  // ↳ Initialisiert brushPoint mit new Vector3(-.248f,.844f,.148f).Lerp(grip…
            Hold(implement,"brush",Roll(.14f*MathF.Cos(2*MathF.Tau*p)),brushPoint);  // ↳ Ruft Hold auf
        }else if(signing){  // ↳ Ende von Bedingung action=="hen_care"
            // Check the transfer note at the gate. The animal is only added after payment.
            Hold(implement,"book",Pitch(-.37f)*Roll(.06f),new(.033f,1.031f+.086f*envelope,.348f));  // ↳ Ruft Hold auf
            float pen=.031f*MathF.Sin(p*MathF.Tau*5);  // ↳ Initialisiert pen mit .031f*MathF.Sin(p*MathF.Tau*5)
            var nib=implement.Transform*new Vector3(pen,.012f+.048f*(1-envelope),.043f-.086f*p);  // ↳ Initialisiert nib mit implement.Transform*new Vector3(pen,.012f+…
            Hold(accessory,"pencil",Pitch(-.34f)*Roll(.54f),nib);  // ↳ Ruft Hold auf
        }else if(grain){  // ↳ Ende von Bedingung signing
            var liftPoint=new Vector3(-.03f+.082f*MathF.Sin(p*MathF.Tau),1.03f+.245f*envelope,.332f+.237f*envelope);  // ↳ Initialisiert liftPoint mit ein neues Objekt vom Typ Vector3
            Hold(implement,"grain",Pitch(.17f+(1.75f+.16f*pull)*envelope),liftPoint);  // ↳ Ruft Hold auf
        }else if(nest){  // ↳ Ende von Bedingung grain
            // A fertilised egg travels towards the nest, the collection reverses that path.
            basket.Transform=new(Roll(-.045f),new Vector3(.136f,.998f,.369f));  // ↳ Setzt basket.Transform auf eine neue Instanz mit (Roll(-.045f),new Vector3(.136f,.998f,…
            float u=Smooth((p-.25f)/.48f);  // ↳ Initialisiert u mit Smooth((p-.25f)/.48f)
            float back=action=="hen_collect"?u:1-u;  // ↳ Initialisiert back mit je nach action=="hen_collect" entweder u oder 1-u
            var arc=new Vector3(-.133f,1.011f,.627f).Lerp(new(-.003f,1.067f,.374f),back);  // ↳ Initialisiert arc mit new Vector3(-.133f,1.011f,.627f).Lerp(new…
            arc.Y+=.19f*MathF.Sin(back*MathF.PI);  // ↳ Ergänzt arc.Y um .19f*MathF.Sin(back*MathF.PI)
            Hold(implement,"egg",Roll(.28f-.63f*back),arc);  // ↳ Ruft Hold auf
            implement.Visible=p>=.235f&&p<=.756f;  // ↳ Setzt implement.Visible auf p>=.235f&&p<=.756f
        }else if(action=="cook"){  // ↳ Ende von Bedingung nest
            Hold(implement,"pan",Roll(.038f*pull),new(.012f,1.014f+.041f*envelope,.358f));  // ↳ Ruft Hold auf
            float circle=p*MathF.Tau*2.5f;  // ↳ Initialisiert circle mit p*MathF.Tau*2.5f
            var scoop=implement.Position+new Vector3(.069f*MathF.Sin(circle),.029f+(1-envelope)*.082f,.069f*MathF.Cos(circle));  // ↳ Initialisiert scoop mit implement.Position+new Vector3(.069f*MathF…
            Hold(accessory,"spoon",Roll(.38f)*Pitch(-.093f),scoop);  // ↳ Ruft Hold auf
        }else if(action=="jar"){  // ↳ Ende von Bedingung action=="cook"
            float liftJar=Smooth((p-.14f)/.53f);  // ↳ Initialisiert liftJar mit Smooth((p-.14f)/.53f)
            Hold(implement,product is "sauce" or "broth"?"sauce":"jam",Twist(.51f*MathF.Sin(MathF.Tau*p)),  // ↳ Ruft Hold auf
                new(0,1.049f+.16f*liftJar-.19f*Smooth((p-.71f)/.29f),.54f-.246f*liftJar));  // ↳ Übergibt new(0,1.049f+.16f*liftJar-.19f*Smooth((p-…
        }else if(planting){  // ↳ Ende von Bedingung action=="jar"
            float settle=Smooth((p-.44f)/.12f);  // ↳ Initialisiert settle mit Smooth((p-.44f)/.12f)
            // The planting site is the centre of the adjacent cell. Once placed the
            // sapling remains there while the actor rises and steps back.
            seedling.Transform=new(Roll(.12f*(1-lower)),new Vector3(0,.866f-.831f*lower-.065f*settle,.389f+.611f*lower));  // ↳ Setzt seedling.Transform auf eine neue Instanz mit (Roll(.12f*(1-lower)),new Vector3(0,.866f-…
        }else if(picking){  // ↳ Ende von Bedingung planting
            basket.Transform=new(Roll(-.028f),new Vector3(.127f,1.005f-.032f*stretch,.386f));  // ↳ Setzt basket.Transform auf eine neue Instanz mit (Roll(-.028f),new Vector3(.127f,1.005f-…
            release=basket.Transform*new Vector3(-.057f,.105f,0);  // ↳ Setzt release auf basket.Transform*new Vector3(-.057f,.105f…
        }else if(action=="harvest"){  // ↳ Ende von Bedingung picking
            float lowerBasket=Smooth(p/.24f)*Smooth((1-p)/.19f);  // ↳ Initialisiert lowerBasket mit Smooth(p/.24f)*Smooth((1-p)/.19f)
            if(barrow){  // ↳ Führt den Zweig aus, wenn barrow
                var turn=Twist(clearTurn*lowerBasket);  // ↳ Initialisiert turn mit Twist(clearTurn*lowerBasket)
                groundOffset=LocalFloor(turn*new Vector3(0,0,Offset+Axle.Z));  // ↳ Setzt groundOffset auf LocalFloor(turn*new Vector3(0,0,Offset…
                Push(walkMetres,lowerBasket);  // ↳ Ruft Push auf
                cart!.Transform=new Transform3D(turn,Vector3.Zero)*cart.Transform;  // ↳ Setzt cart!.Transform auf new Transform3D(turn,Vector3.Zero)*cart…
                basket.Transform=new Transform3D(turn,Vector3.Zero)*basket.Transform;  // ↳ Setzt basket.Transform auf new Transform3D(turn,Vector3.Zero)*basket…
            }else{  // ↳ Ende von Bedingung barrow
                var ground=new Vector3(.415f,0,.252f);  // ↳ Initialisiert ground mit ein neues Objekt vom Typ Vector3
                ground.Y=LocalFloor(ground)+.139f*basketScale;  // ↳ Setzt ground.Y auf LocalFloor(ground)+.139f*basketScale
                basket.Transform=new(Basis.Identity.Scaled(Vector3.One*basketScale),  // ↳ Setzt basket.Transform auf eine neue Instanz mit (Basis.Identity.Scaled(Vector3…
                    new Vector3(0,1.005f,.375f).Lerp(ground,lowerBasket));  // ↳ Übergibt new Vector3(0,1.005f,.375f).Lerp(ground…
            }  // ↳ Ende von Alternativzweig
        }else if(packet.Visible){  // ↳ Ende von Bedingung action=="harvest"
            var grip=origin+new Vector3(.228f,-.076f,.135f+.38f*envelope);  // ↳ Initialisiert grip mit origin+new Vector3(.228f,-.076f,.135f+…
            packet.Transform=new(Twist(-.43f)*Roll(.42f*envelope),grip);  // ↳ Setzt packet.Transform auf eine neue Instanz mit (Twist(-.43f)*Roll(.42f*envelope),grip)
        }else if(dig){  // ↳ Ende von Bedingung packet.Visible
            float height=.083f+(1-envelope)*.32f+.285f*lift;  // ↳ Initialisiert height mit .083f+(1-envelope)*.32f+.285f*lift
            var edge=new Vector3(-.136f,height,.866f+.123f*lift+.069f*MathF.Sin(p*MathF.Tau*2));  // ↳ Initialisiert edge mit ein neues Objekt vom Typ Vector3
            var angle=new Vector3(.21f,.971f-.23f*lift,-.53f).Normalized();  // ↳ Initialisiert angle mit new Vector3(.21f,.971f-.23f*lift,-.53f)…
            hoe.Transform=new(Upright(angle),edge);  // ↳ Setzt hoe.Transform auf eine neue Instanz mit (Upright(angle),edge)
        }else if(build){  // ↳ Ende von Bedingung dig
            float strike=Smooth(.5f+.5f*MathF.Cos(p*MathF.Tau*4));  // ↳ Initialisiert strike mit Smooth(.5f+.5f*MathF.Cos(p*MathF.Tau*4))
            var hand=new Vector3(-.23f,1.15f-.30f*envelope+.20f*strike,.49f-.13f*strike);  // ↳ Initialisiert hand mit ein neues Objekt vom Typ Vector3
            mallet.Transform=new(Pitch(1.38f-1.6f*strike),hand);  // ↳ Setzt mallet.Transform auf eine neue Instanz mit (Pitch(1.38f-1.6f*strike),hand)
        }else if(loaded){  // ↳ Ende von Bedingung build
            float sell=action=="sell"?envelope:0;  // ↳ Initialisiert sell mit je nach action=="sell" entweder envelope oder 0
            if(wheeling)Push(walkMetres,setDown);  // ↳ Ruft Push auf, falls wheeling
            else basket.Transform=new(Roll(.024f*sway).Scaled(Vector3.One*basketScale),  // ↳ Führt den Alternativzweig aus
                origin+new Vector3(0,.041f+.073f*sell-.185f*setDown,.375f+.04f*sell+.05f*setDown));  // ↳ Übergibt origin+new Vector3(0,.041f+.073f*sell-…
        }else if(carryingCan){  // ↳ Ende von Bedingung loaded
            var carried=origin+new Vector3(-.041f+.023f*sway,-.024f-.037f*load,.383f+.009f*MathF.Cos(beat)*gait);  // ↳ Initialisiert carried mit origin+new Vector3(-.041f+.023f*sway,-…
            can.Transform=new(Roll(.062f*sway)*(Pitch(.018f+.026f*gait*MathF.Sin(beat*2))),carried);  // ↳ Setzt can.Transform auf eine neue Instanz mit (Roll(.062f*sway)*(Pitch(.018f+…
        }else if(watering){  // ↳ Ende von Bedingung carryingCan
            var position=origin+new Vector3(-.046f+.072f*MathF.Sin(MathF.Tau*p),-.045f,.395f-.038f*envelope);  // ↳ Initialisiert position mit origin+new Vector3(-.046f+.072f*MathF.Sin…
            if(action=="store")position.Y+=.21f*envelope;  // ↳ Ergänzt position.Y um .21f*envelope, falls action=="store"
            if(action=="fill"){  // ↳ Führt den Zweig aus, wenn action=="fill"
                position.Y-=.092f*envelope;  // ↳ Zieht .092f*envelope von position.Y ab
                if(atTap)position=position.Lerp(source-new Vector3(0,.315f,.044f),stepIn);  // ↳ Setzt position auf position.Lerp(source-new Vector3(0,.315f,…, falls atTap
            }  // ↳ Ende von Bedingung action=="fill"
            if(action=="hen_water")position.Y+=.318f*envelope;  // ↳ Ergänzt position.Y um .318f*envelope, falls action=="hen_water"
            can.Transform=new(Pitch(action=="fill"?.015f:PourAngle(p,envelope)),position);  // ↳ Setzt can.Transform auf eine neue Instanz mit (Pitch(action=="fill"?.015f:PourAngle(p…
        }  // ↳ Ende von Bedingung watering
        if(tending)Tend(action,p,envelope);  // ↳ Ruft Tend auf, falls tending
        bool held=tending||dig||watering;  // ↳ Initialisiert held mit tending||dig||watering
        SetGrasp(held||loaded||picking||build,held);  // ↳ Ruft SetGrasp auf
        if(held)FitHands(action,tending?implement:dig?hoe:can,spine,shoulder,blend);  // ↳ Ruft FitHands auf, falls held
        for(int j=0;j<drops.Length;j++){  // ↳ Wiederholt den Schritt, solange j<drops.Length
            var drop=drops[j];  // ↳ Initialisiert drop mit drops[j]
            drop.Visible=grain?envelope>.85f:!waterDetail&&Dose>0&&(action is "water" or "hen_water")&&Flowing(p,false);  // ↳ Setzt drop.Visible auf je nach grain entweder envelope>.85f oder !waterDetail&&Dos…
            if(!drop.Visible)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !drop.Visible
            var mesh=grain?grainMesh:waterMesh;  // ↳ Initialisiert mesh mit je nach grain entweder grainMesh oder waterMesh
            if(drop.Mesh!=mesh)drop.Mesh=mesh;  // ↳ Setzt drop.Mesh auf mesh, falls drop.Mesh!=mesh
            var spout=grain?implement.Transform*new Vector3(0,.089f,0):can.Transform*RoseTip;  // ↳ Initialisiert spout mit je nach grain entweder implement… oder can.Transform*Ros…
            float f=(p*5+j/(float)drops.Length)%1;  // ↳ Initialisiert f mit (p*5+j/(float)drops.Length)%1
            var landing=spout+Front*(grain?.48f:glassVisit?.38f:.24f);  // ↳ Initialisiert landing mit spout+Front*(grain?.48f:glassVisit?.38f:…
            float endY=grain?.044f:LocalFloor(landing)+.009f;  // ↳ Initialisiert endY mit je nach grain entweder .044f oder LocalFloor…
            drop.Position=new(spout.X+(grain?(j-2)*.049f*f:0),Mathf.Lerp(spout.Y,endY,f*f),Mathf.Lerp(spout.Z,landing.Z,f));  // ↳ Setzt drop.Position auf eine neue Instanz mit (spout.X+(grain?(j-2)*.049f*f:0),Mathf…
        }  // ↳ Ende von Zählschleife

        Vector3 gripShift=default;  // ↳ Initialisiert gripShift mit default
        for(int i=0;i<2;i++){  // ↳ Wiederholt den Schritt, solange i<2
            int side=i*2-1;  // ↳ Initialisiert side mit i*2-1
            var pair=sides[i];  // ↳ Initialisiert pair mit sides[i]
            var ankle=pair.Boot.Position;float strideZ=strides[i];  // ↳ Stand und gemeinsamer Hüftausgleich wurden bereits für beide Seiten bestimmt.
            var leg=origin+waist*new Vector3(side*.088f,0,0);  // ↳ Initialisiert leg mit origin+waist*new Vector3(side*.088f,0,0)
            Reach(pair.Thigh,pair.Shin,leg,ankle,new(side*(.12f+.74f*bend),0,1),.447f,.443f);  // ↳ Ruft Reach auf

            var start=spine+shoulder*new Vector3(side*width,.429f,0);  // ↳ Initialisiert start mit spine+shoulder*new Vector3(side*width,…
            float travel=-strideZ*gait;  // ↳ Initialisiert travel mit -strideZ*gait
            var palm=start+new Vector3(side*(.056f+.008f*breath),-.576f+.082f*gait+.062f*travel+.018f*side*rest,  // ↳ Initialisiert palm mit start+new Vector3(side*(.056f+.008f*breath…
                .089f+.025f*side*rest+travel*.78f);  // ↳ Übergibt .089f+.025f*side*rest+travel*.78f
            if(action=="greet"&&i==0)  // ↳ Setzt palm auf palm.Lerp(start+new Vector3(side*(.068f+…, falls action=="greet"&&i==0
                palm=palm.Lerp(start+new Vector3(side*(.068f+.092f*MathF.Sin(3.2f*part)),  // ↳ Setzt palm auf palm.Lerp(start+new Vector3(side*(.068f+…
                    -.142f+.057f*MathF.Sin(5.6f*part),.332f+.044f*MathF.Cos(3*part)),gesture);  // ↳ Übergibt -.142f+.057f*MathF.Sin(5.6f*part)
            if(wheeling)palm=cart!.Transform*frame.Transform*new Vector3(side*.249f,.617f,-.613f);  // ↳ Setzt palm auf cart!.Transform*frame.Transform*new…, falls wheeling
            else if(loaded)palm=basket.Transform*new Vector3(side*.215f,.032f,0);  // ↳ Sonst gilt die Bedingung loaded
            if(build&&i==0)palm=mallet.Position;  // ↳ Setzt palm auf mallet.Position, falls build&&i==0
            if(action=="water_sample"&&i==0)palm=implement.Position;  // ↳ Setzt palm auf implement.Position, falls action=="water_sample"&&i==0
            else if(action=="fish_catch"){  // ↳ Sonst gilt die Bedingung action=="fish_catch"
                palm=implement.Transform*(i==0?new Vector3(-.013f,.004f,-.113f):new Vector3(.013f,0,.112f));  // ↳ Setzt palm auf implement.Transform*(i==0?new Vector3(-…
            }else if(action=="fish_pail"){  // ↳ Ende von Bedingung action=="fish_catch"
                palm=implement.Transform*new Vector3(.105f*side,.152f,0);  // ↳ Setzt palm auf implement.Transform*new Vector3(.105f*side…
            }else if(signing||action=="cook"){  // ↳ Ende von Bedingung action=="fish_pail"
                var grip=signing?new Vector3(.1f,0,0):new Vector3(.191f,.036f,0);  // ↳ Initialisiert grip mit je nach signing entweder new Vector3(.1f,0… oder new Vector3(.191f…
                palm=i==1?implement.Transform*grip:accessory.Transform*new Vector3(0,signing?.067f:.184f,0);  // ↳ Setzt palm auf je nach i==1 entweder implement… oder accessory…
            }else if(grain){  // ↳ Ende von Bedingung signing||action=="cook"
                palm=implement.Transform*new Vector3(side*.072f,i==0?-.029f:.007f,.01f);  // ↳ Setzt palm auf implement.Transform*new Vector3(side*.072f…
            }else if(nest){  // ↳ Ende von Bedingung grain
                if(i==1)palm=basket.Transform*new Vector3(.18f,.035f,-.046f);  // ↳ Setzt palm auf basket.Transform*new Vector3(.18f,.035f,-…, falls i==1
                else palm=palm.Lerp(implement.Position+new Vector3(-.031f,.036f,-.018f),  // ↳ Führt den Alternativzweig aus
                        Smooth(p/.24f)*Smooth((1-p)/.25f));  // ↳ Übergibt Smooth(p/.24f)*Smooth((1-p)/.25f)
            }else if(action=="hen_care"){  // ↳ Ende von Bedingung nest
                palm=i==0?implement.Position+Up*.023f:palm.Lerp(new(.206f,1.011f,.497f),envelope);  // ↳ Setzt palm auf je nach i==0 entweder implement… oder palm.Lerp(new(…
            }else if(action=="jar"){  // ↳ Ende von Bedingung action=="hen_care"
                palm=implement.Position+new Vector3(side*.062f,i==0?.019f:.067f,0);  // ↳ Setzt palm auf implement.Position+new Vector3(side*.062f…
            }else if(picking){  // ↳ Ende von Bedingung action=="jar"
                if(i==1)palm=basket.Transform*new Vector3(.178f,.031f,-.044f);  // ↳ Setzt palm auf basket.Transform*new Vector3(.178f,.031f,-…, falls i==1
                else {  // ↳ Führt den Alternativzweig aus
                    var raised=branch+new Vector3(0,-.041f,-.041f);  // ↳ Initialisiert raised mit branch+new Vector3(0,-.041f,-.041f)
                    var lowered=release+new Vector3(-.051f,.008f,0);  // ↳ Initialisiert lowered mit release+new Vector3(-.051f,.008f,0)
                    var hand=palm.Lerp(raised,pickUp).Lerp(lowered,transfer);  // ↳ Initialisiert hand mit palm.Lerp(raised,pickUp).Lerp(lowered…
                    hand.Y+=.058f*MathF.Sin(MathF.PI*pickUp);  // ↳ Ergänzt hand.Y um .058f*MathF.Sin(MathF…
                    hand.Z+=.182f*MathF.Sin(MathF.PI*pickUp)+.061f*MathF.Sin(MathF.PI*transfer);  // ↳ Ergänzt hand.Z um .182f*MathF.Sin(MathF…
                    palm=hand.Lerp(palm,Smooth((p-.81f)/.19f));  // ↳ Setzt palm auf hand.Lerp(palm,Smooth((p-.81f)/.19f))
                    var fruit=hand+new Vector3(0,.041f,.041f).Lerp(new(.051f,-.008f,0),transfer);  // ↳ Initialisiert fruit mit hand+new Vector3(0,.041f,.041f).Lerp(new(…
                    float drop=Smooth((p-.79f)/.1f);  // ↳ Initialisiert drop mit Smooth((p-.79f)/.1f)
                    pickedFruit.Transform=new(Roll(-.38f*Smooth((p-.35f)/.09f)),fruit-Up*(.116f*drop));  // ↳ Setzt pickedFruit.Transform auf eine neue Instanz mit (Roll(-.38f*Smooth((p-.35f)/.09f))…
                }  // ↳ Ende von Alternativzweig
            }else if(planting){  // ↳ Ende von Bedingung picking
                // Support the burlap root ball, lower the stem, press soil and release it.
                var grip=seedling.Transform*(i==0?new Vector3(-.076f,.141f,-.072f):new Vector3(.022f,.241f,-.02f));  // ↳ Initialisiert grip mit seedling.Transform*(i==0?new Vector3(-…
                if(i==0){  // ↳ Führt den Zweig aus, wenn i==0
                    float press=Smooth((p-.47f)/.08f);  // ↳ Initialisiert press mit Smooth((p-.47f)/.08f)
                    grip=grip.Lerp(new(-.136f,.115f+.049f*pull,.526f+lean),press);  // ↳ Setzt grip auf grip.Lerp(new(-.136f,.115f+.049f*pull,…
                }  // ↳ Ende von Bedingung i==0
                palm=palm.Lerp(grip,Smooth((.83f-p)/.1f));  // ↳ Setzt palm auf palm.Lerp(grip,Smooth((.83f-p)/.1f))
            }else if(low){  // ↳ Ende von Bedingung planting
                float depth=.105f+.186f*(i==0?pull:1-pull);  // ↳ Initialisiert depth mit .105f+.186f*(i==0?pull:1-pull)
                var reach=new Vector3(side*.158f+.047f*MathF.Cos(p*MathF.Tau),  // ↳ Initialisiert reach mit ein neues Objekt vom Typ Vector3
                                      depth,.529f+.048f*MathF.Sin(p*MathF.Tau));  // ↳ Übergibt depth
                if(action=="harvest"){  // ↳ Führt den Zweig aus, wenn action=="harvest"
                    var grip=barrow?cart!.Transform*frame.Transform*new Vector3(side*.249f,.617f,-.613f):  // ↳ Initialisiert grip mit je nach barrow entweder cart!.Transform*f… oder basket.Transform*…
                        basket.Transform*new Vector3(side*.215f,.032f,0);  // ↳ Verknüpft die Teilausdrücke mit *
                    var root=new Vector3(-.106f,0,.515f);  // ↳ Initialisiert root mit ein neues Objekt vom Typ Vector3
                    root.Y=LocalFloor(root)+.094f;  // ↳ Setzt root.Y auf LocalFloor(root)+.094f
                    var dest=basket.Transform*new Vector3(-.08f,.127f,0);  // ↳ Initialisiert dest mit basket.Transform*new Vector3(-.08f,.127f,0…
                    float u=Smooth((p-.38f)/.34f);  // ↳ Initialisiert u mit Smooth((p-.38f)/.34f)
                    var liftTo=root.Lerp(dest,u)+Up*(MathF.Sin(MathF.PI*u)*.224f);  // ↳ Initialisiert liftTo mit root.Lerp(dest,u)+Up*(MathF.Sin(MathF.PI*u…
                    float pick=Smooth((p-.15f)/.2f)*Smooth((.885f-p)/.145f);  // ↳ Initialisiert pick mit Smooth((p-.15f)/.2f)*Smooth((.885f-p)/…
                    palm=i==0?grip.Lerp(liftTo,pick):grip;  // ↳ Setzt palm auf je nach i==0 entweder grip.Lerp(liftTo… oder grip
                    if(i==0&&p>=.373f&&p<=.818f&&product!=""){  // ↳ Führt den Zweig aus, wenn i==0&&p>=.373f&&p<=.818f&&product!=""
                        if(!equipment.TryGetValue(product,out var crop))  // ↳ Ergänzt product in equipment, falls !equipment.TryGetValue(product,out var…
                            equipment.Add(product,crop=CargoMesh(product,1)!);  // ↳ Ergänzt product in equipment
                        implement.Mesh=crop;  // ↳ Setzt implement.Mesh auf crop
                        implement.Transform=new(Roll(.33f*u),liftTo-Up*(.036f+.135f*Smooth((p-.72f)/.09f)));  // ↳ Setzt implement.Transform auf eine neue Instanz mit (Roll(.33f*u),liftTo-Up*(.036f+…
                        implement.Visible=true;  // ↳ Setzt implement.Visible auf true
                    }  // ↳ Ende von Bedingung i==0&&p>=.373f&&p<=…
                }else if(action=="sow"){  // ↳ Ende von Bedingung action=="harvest"
                    // Draw seeds with the right hand, then scatter them across the bed.
                    var pinch=packet.Transform*new Vector3(-.052f,.094f,.012f);  // ↳ Initialisiert pinch mit packet.Transform*new Vector3(-.052f,.094f,…
                    reach=i==0?pinch.Lerp(reach,Smooth(1.38f-1.35f*pull)):packet.Position;  // ↳ Setzt reach auf je nach i==0 entweder pinch.Lerp(reach… oder packet.Position
                }  // ↳ Ende von Bedingung action=="sow"
                if(action!="harvest")palm=palm.Lerp(reach,envelope);  // ↳ Setzt palm auf palm.Lerp(reach,envelope), falls action!="harvest"
                if(action=="sow"&&i==1)palm=packet.Position;  // ↳ Setzt palm auf packet.Position, falls action=="sow"&&i==1
            }  // ↳ Ende von Bedingung low
            palm=GesturePalm(side,palm);  // ↳ Hand für Geste, Handarbeit oder Essen, Sitz und Werkzeug haben danach Vorrang
            palm=SeatHand(side,origin,palm);  // ↳ Setzt palm auf SeatHand(side,origin,palm)
            if(held)palm=WorkGrip(action,side);  // ↳ Setzt palm auf WorkGrip(action,side), falls held
            if(shopping is {} push&&action is "walk" or "idle")palm=CartContact(push,side,palm);  // ↳ Setzt palm auf CartContact(push,side,palm), falls shopping is {} push&&action is "walk" or…
            var grasp=pair.Grip=!held&&blend<1?pair.FromGrip.Lerp(palm,blend):palm;  // ↳ Initialisiert grasp mit pair.Grip=!held&&blend<1?pair.FromGrip…
            gripShift+=(grasp-palm)*.5f;  // ↳ Ergänzt gripShift um (grasp-palm)*.5f
            Reach(pair.Sleeve,pair.Arm,start,grasp,Elbow(side),.307f,.317f);  // ↳ Armkette zur Hand, der Ellbogen zeigt je nach Geste in seine Richtung
            if(held)WrapHandle(action,i);  // ↳ Drehung und Handwurzel der Gerätehand folgen dem endgültigen Ellbogen.
        }  // ↳ Ende von Zählschleife
        if(blend<1){  // ↳ Führt den Zweig aus, wenn blend<1
            // Belt-to-hand pickup. Both hands and the shared load enter together.
            if(basket.Visible&&!wheeling&&action!="harvest")basket.Position+=gripShift;  // ↳ Ergänzt basket.Position um gripShift, falls basket.Visible&&!wheeling&&action!…
            if(watering)can.Position+=gripShift;  // ↳ Ergänzt can.Position um gripShift, falls watering
            if(dig)hoe.Position+=gripShift;  // ↳ Ergänzt hoe.Position um gripShift, falls dig
            if(implement.Visible)implement.Position+=gripShift;  // ↳ Ergänzt implement.Position um gripShift, falls implement.Visible
            if(accessory.Visible)accessory.Position+=gripShift;  // ↳ Ergänzt accessory.Position um gripShift, falls accessory.Visible
        }  // ↳ Ende von Bedingung blend<1
        ShowLevel(p);  // ↳ Ruft ShowLevel mit p auf
        SurfaceAction(action,p,envelope);  // ↳ Ruft SurfaceAction auf
    }  // ↳ Ende von Pose
}  // ↳ Ende von Person
