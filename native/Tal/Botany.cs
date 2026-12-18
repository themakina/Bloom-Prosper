using Godot;  // ↳ Importiert Godot
using System.IO;  // ↳ Importiert System.IO
using V=Godot.Vector3;  // ↳ Verwendet V als Kürzel für Godot.Vector3
using static System.MathF;  // ↳ Importiert System.MathF
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public static partial class Crops  // ↳ Definiert die Klasse Crops
{  // ↳ Beginn von Crops
    // One embedded, immutable set. Blender is needed only for authoring.
    // The detailed and distant index buffers share the same vertices.
    readonly record struct Sample(V Position,V Normal,float U,float T);  // ↳ Definiert den Datensatz Sample
    sealed record Organ(int Rows,int Columns,Sample[] Points,ushort[] Near,ushort[] Far);  // ↳ Definiert den Datensatz Organ
    static class Botany  // ↳ Definiert die Klasse Botany
    {  // ↳ Beginn von Botany
        internal static readonly Organ[] Library=Read();  // ↳ Initialisiert Library mit Read()
        static Organ[] Read()  // ↳ Definiert Read mit Rückgabetyp Organ[]
        {  // ↳ Beginn von Read
            using var stream=typeof(Crops).Assembly.GetManifestResourceStream("Tal.Gartenformen")  // ↳ Initialisiert stream mit typeof(Crops)… oder ersatzweise throw new InvalidDat…
                ??throw new InvalidDataException("Gartenformen fehlen");  // ↳ Ergänzt den Wert für stream
            using var r=new BinaryReader(stream);  // ↳ Initialisiert r mit ein neues Objekt vom Typ BinaryReader
            if(!r.ReadBytes(8).AsSpan().SequenceEqual("BPBOT01\0"u8))throw new InvalidDataException("Gartenformen · Version");  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls !r.ReadBytes(8).AsSpan().SequenceEqual…
            V Vector()=>new(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());  // ↳ Definiert die lokale Funktion Vector
            ushort[] ReadFaces(int count,int length){  // ↳ Definiert die lokale Funktion ReadFaces
                var data=new ushort[count*3];  // ↳ Initialisiert data mit new ushort[count*3]
                for(int i=0;i<data.Length;i++){  // ↳ Wiederholt den Schritt, solange i<data.Length
                    data[i]=r.ReadUInt16();  // ↳ Setzt data[i] auf r.ReadUInt16()
                    if(data[i]>=length)throw new InvalidDataException("Gartenformen · Index");  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls data[i]>=length
                }  // ↳ Ende von Zählschleife
                return data;  // ↳ Liefert data
            }  // ↳ Ende von ReadFaces
            var forms=new Organ[20];  // ↳ Initialisiert forms mit new Organ[20]
            for(int i=0;i<forms.Length;i++){  // ↳ Wiederholt den Schritt, solange i<forms.Length
                int rows=r.ReadUInt16(),cols=r.ReadUInt16(),n=r.ReadUInt16(),near=r.ReadUInt16(),far=r.ReadUInt16();  // ↳ Legt rows, cols, n, near, far vom Typ int an
                if(n<9||n>2500||far==0||far>=near||(i<8?rows!=0||cols!=0:rows*cols!=n||cols<5))  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls n<9||n>2500||far==0||far>=near||…
                    throw new InvalidDataException("Gartenformen · Aufbau");  // ↳ Lehnt die Eingabe mit InvalidDataException ab
                var points=new Sample[n];  // ↳ Initialisiert points mit new Sample[n]
                for(int j=0;j<n;j++){  // ↳ Wiederholt den Schritt, solange j<n
                    var p=new Sample(Vector(),Vector(),r.ReadSingle(),r.ReadSingle());  // ↳ Initialisiert p mit ein neues Objekt vom Typ Sample
                    if(!p.Position.IsFinite()||!p.Normal.IsFinite()||p.Normal.LengthSquared()<.94f||  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls !p.Position.IsFinite()||!p.Normal…
                        !float.IsFinite(p.U)||!float.IsFinite(p.T))throw new InvalidDataException("Gartenformen · Stützpunkt");  // ↳ Ergänzt die Bedingung !p.Position.IsFinite()||!p.Normal.IsFinite…
                    points[j]=p;  // ↳ Setzt points[j] auf p
                }  // ↳ Ende von Zählschleife
                forms[i]=new(rows,cols,points,ReadFaces(near,n),ReadFaces(far,n));  // ↳ Setzt forms[i] auf eine neue Instanz mit (rows,cols,points,ReadFaces(near,n)…
            }  // ↳ Ende von Zählschleife
            if(stream.Position!=stream.Length)throw new InvalidDataException("Gartenformen · Länge");  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls stream.Position!=stream.Length
            return forms;  // ↳ Liefert forms
        }  // ↳ Ende von Read
    }  // ↳ Ende von Botany

    sealed partial class Geometry  // ↳ Definiert die Klasse Geometry
    {  // ↳ Beginn von Geometry
        void Connect(Organ form,int start){  // ↳ Definiert die Aktion Connect
            void Faces(ushort[] indices,bool close){  // ↳ Definiert die lokale Funktion Faces
                for(int j=0;j<indices.Length;j+=3)  // ↳ Wiederholt den Schritt, solange j<indices.Length
                    Face(start+indices[j],start+indices[j+1],start+indices[j+2],close,!close);  // ↳ Ruft Face auf
            }  // ↳ Ende von Faces
            Faces(form.Near,true);Faces(form.Far,false);  // ↳ Ruft Faces auf
        }  // ↳ Ende von Connect

        // Grow the Blender rest pose along the plant-specific midrib. Derive
        // new normals from the bent surface, including the inside of a head.
        void Lamina(int species,V root,V forward,float reach,float width,float height,float arch,float curl,  // ↳ Definiert die Aktion Lamina
            Color ink,float tilt,float edge,float twist,float asymmetry,float weight)  // ↳ Übernimmt ink vom Typ Color
        {  // ↳ Beginn von Lamina
            int id=(variant+(int)((edge+1)*11.25f))&3;  // ↳ Initialisiert id mit (variant+(int)((edge+1)*11.25f))&3
            var form=Botany.Library[8+4*species+id];  // ↳ Initialisiert form mit Botany.Library[8+4*species+id]
            int start=positions.Count;  // ↳ Initialisiert start mit positions.Count
            V side=new(-forward.Z,0,forward.X);  // ↳ Initialisiert side mit eine neue Instanz mit (-forward.Z,0,forward.X)
            bool head=species==1;  // ↳ Initialisiert head mit species==1
            float amplitude=head?3.13f:4f;  // ↳ Initialisiert amplitude mit je nach head entweder 3.13f oder 4f
            float wrap=head?width*curl:0;  // ↳ Initialisiert wrap mit je nach head entweder width*curl oder 0
            float correction=head?.51f:1;  // ↳ Initialisiert correction mit je nach head entweder .51f oder 1
            for(int row=0;row<form.Rows;row++){  // ↳ Wiederholt den Schritt, solange row<form.Rows
                float t=row/(float)(form.Rows-1);  // ↳ Initialisiert t mit row/(float)(form.Rows-1)
                float rise=height*t+arch*amplitude*t*(1-t);  // ↳ Initialisiert rise mit height*t+arch*amplitude*t*(1-t)
                float run=reach*t+wrap*(.861f*Sin(t*PI)-.224f*t*t*t);  // ↳ Initialisiert run mit reach*t+wrap*(.861f*Sin(t*PI)-.224f*t*t*t)
                float derivative=reach+wrap*(.861f*PI*Cos(t*PI)-.672f*t*t);  // ↳ Initialisiert derivative mit reach+wrap*(.861f*PI*Cos(t*PI)-.672f*t*t)
                V along=(forward*derivative+Up*(height+arch*amplitude*(1-2*t))).Normalized();  // ↳ Initialisiert along mit (forward*derivative+Up*(height…
                V top=side.Cross(along).Normalized();  // ↳ Initialisiert top mit side.Cross(along).Normalized()
                V centre=root+forward*run+Up*rise+  // ↳ Initialisiert centre mit root+forward*run+Up*rise+ side*(width*…
                    side*(width*(asymmetry*Sin(PI*t)+(head?.173f*edge*t*t:0)));  // ↳ Verknüpft die Teilausdrücke mit *
                float turn=(tilt+twist*t+.064f*edge*Sin(4*t))*correction;  // ↳ Initialisiert turn mit (tilt+twist*t+.064f*edge*Sin(4*t)…
                float roll=head?.29f*curl:curl+.31f;  // ↳ Initialisiert roll mit je nach head entweder .29f*curl oder curl+.31f
                Color pigment=Tint(ink,weight*(.605f+.426f*t));  // ↳ Initialisiert pigment mit Tint(ink,weight*(.605f+.426f*t))
                for(int j=0;j<form.Columns;j++){  // ↳ Wiederholt den Schritt, solange j<form.Columns
                    var point=form.Points[row*form.Columns+j];  // ↳ Initialisiert point mit form.Points[row*form.Columns+j]
                    var p=point.Position;  // ↳ Initialisiert p mit point.Position
                    float wing=Abs(point.U);  // ↳ Initialisiert wing mit Abs(point.U)
                    float ridge=roll*p.X*p.X+p.X*turn+.037f*Sin(18*t+edge)*p.X;  // ↳ Initialisiert ridge mit roll*p.X*p.X+p.X*turn+.037f*Sin(18*t+edge…
                    var at=centre+width*(side*p.X+along*p.Y+top*(p.Z+ridge));  // ↳ Initialisiert at mit centre+width*(side*p.X+along*p.Y+top*(p.Z…
                    var n=(top*(.31f+.69f*point.Normal.Z)+side*(point.Normal.X-turn-2*roll*p.X)  // ↳ Initialisiert n mit (top*(.31f+.69f*point.Normal.Z)+side*…
                        +along*point.Normal.Y).Normalized();  // ↳ Ergänzt die Argumente von (top*(.31f+.69f*point.Normal…
                    var c=Tint(pigment,(.97f+.06f*point.U+.074f*point.Normal.Z)*(1-.093f*wing*wing));  // ↳ Initialisiert c mit Tint(pigment,(.97f+.06f*point.U+…
                    if(wing<.01f)c=c.Lerp(new("cfda8c"),.12f);  // ↳ Setzt c auf c.Lerp(new("cfda8c"),.12f), falls wing<.01f
                    if(head)c=c.Lerp(new("e6f4a1"),.47f*(1-t)*Max(0,1-2.95f*wing));  // ↳ Setzt c auf c.Lerp(new("e6f4a1"),.47f*(1-t)*Max(0,1-2…, falls head
                    if(species==2){  // ↳ Führt den Zweig aus, wenn species==2
                        float marble=Sin(7*point.U+5*t+edge)*Cos(9*t-2*point.U);  // ↳ Initialisiert marble mit Sin(7*point.U+5*t+edge)*Cos(9*t-2*point.U)
                        c=c.Lerp(new("a6c58e"),.37f*Max(marble,0));  // ↳ Setzt c auf c.Lerp(new("a6c58e"),.37f*Max(marble,0))
                    }  // ↳ Ende von Bedingung species==2
                    Add(at,n,c,new(point.U,point.T),1);  // ↳ Ruft Add auf
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Zählschleife
            for(int row=1;row<form.Rows-1;row++)for(int col=0;col<form.Columns;col++){  // ↳ Wiederholt den Schritt, solange row<form.Rows-1
                int i=start+row*form.Columns+col;  // ↳ Initialisiert i mit start+row*form.Columns+col
                V along=positions[i+form.Columns]-positions[i-form.Columns];  // ↳ Initialisiert along mit positions[i+form.Columns]-positions[i-form…
                V span=positions[i+(col<form.Columns-1?1:0)]-positions[i-(col>0?1:0)];  // ↳ Initialisiert span mit positions[i+(col<form.Columns-1?1:0)…
                V face=span.Cross(along).Normalized();  // ↳ Initialisiert face mit span.Cross(along).Normalized()
                if(face.Dot(normals[i])<0)face=-face;  // ↳ Setzt face auf -face, falls face.Dot(normals[i])<0
                normals[i]=normals[i].Lerp(face,.79f).Normalized();  // ↳ Setzt normals[i] auf normals[i].Lerp(face,.79f).Normalized()
            }  // ↳ Ende von Zählschleife
            Connect(form,start);  // ↳ Ruft Connect auf
            blades.Add((start,positions.Count,(species==0?2:0)+(tilt<0?1:0)));  // ↳ Ergänzt (start,positions.Count,(species=… in blades
        }  // ↳ Ende von Lamina

        void FruitBody(V pivot,float radius,float height,Color pigment,float spin,int id,float age)  // ↳ Definiert die Aktion FruitBody
        {  // ↳ Beginn von FruitBody
            bool gourd=id>=4;  // ↳ Initialisiert gourd mit id>=4
            int first=positions.Count;  // ↳ Initialisiert first mit positions.Count
            var organ=Botany.Library[id];  // ↳ Initialisiert organ mit Botany.Library[id]
            var x=Dir(spin);  // ↳ Initialisiert x mit Dir(spin)
            var z=x.Cross(Up);  // ↳ Initialisiert z mit x.Cross(Up)
            foreach(var sample in organ.Points){  // ↳ Verarbeitet jedes sample aus organ.Points
                var p=sample.Position;  // ↳ Initialisiert p mit sample.Position
                var n=sample.Normal;  // ↳ Initialisiert n mit sample.Normal
                var here=pivot+(x*p.X+z*p.Z)*radius+Up*(p.Y*height);  // ↳ Initialisiert here mit pivot+(x*p.X+z*p.Z)*radius+Up*(p.Y*height)
                var normal=(x*n.X+z*n.Z+Up*(n.Y*radius/height)).Normalized();  // ↳ Initialisiert normal mit (x*n.X+z*n.Z+Up*(n.Y*radius/height))…
                float lat=sample.T;  // ↳ Initialisiert lat mit sample.T
                var hue=Tint(pigment,.947f+.107f*lat-(gourd?.143f:.043f)*sample.U*sample.U);  // ↳ Initialisiert hue mit Tint(pigment,.947f+.107f*lat-(gourd?.143f:…
                if(gourd)hue=hue.Lerp(new("775025"),.27f*Pow(Abs(lat),4));  // ↳ Setzt hue auf hue.Lerp(new("775025"),.27f*Pow(Abs(lat),4…, falls gourd
                else{  // ↳ Führt den Alternativzweig aus
                    float cap=Pow(Max(0,lat),3)*Math.Clamp((.98f-age)*1.58f,.054f,.52f);  // ↳ Initialisiert cap mit Pow(Max(0,lat),3)*Math.Clamp((.98f-age)*1…
                    hue=hue.Lerp(new("728833"),cap);  // ↳ Setzt hue auf hue.Lerp(new("728833"),cap)
                    float scar=Mathf.SmoothStep(.912f,1f,-lat);  // ↳ Initialisiert scar mit Mathf.SmoothStep(.912f,1f,-lat)
                    hue=hue.Lerp(new("734121"),.47f*scar);  // ↳ Setzt hue auf hue.Lerp(new("734121"),.47f*scar)
                }  // ↳ Ende von Alternativzweig
                Add(here,normal,hue,new(p.X*radius,p.Z*radius),2);  // ↳ Ruft Add auf
            }  // ↳ Ende von Schleife über organ.Points
            Connect(organ,first);  // ↳ Ruft Connect auf
        }  // ↳ Ende von FruitBody
    }  // ↳ Ende von Geometry
}  // ↳ Ende von Crops
