using Godot;
using System.IO;
using V=Godot.Vector3;
using static System.MathF;
namespace Tal;

public static partial class Crops
{
    // One embedded, immutable set. Blender is needed only for authoring.
    // The detailed and distant index buffers share the same vertices.
    readonly record struct Sample(V Position,V Normal,float U,float T);
    sealed record Organ(int Rows,int Columns,Sample[] Points,ushort[] Near,ushort[] Far);
    static class Botany
    {
        internal static readonly Organ[] Library=Read();
        static Organ[] Read()
        {
            using var stream=typeof(Crops).Assembly.GetManifestResourceStream("Tal.Gartenformen")
                ??throw new InvalidDataException("Gartenformen fehlen");
            using var r=new BinaryReader(stream);
            if(!r.ReadBytes(8).AsSpan().SequenceEqual("BPBOT01\0"u8))throw new InvalidDataException("Gartenformen · Version");
            V Vector()=>new(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
            ushort[] ReadFaces(int count,int length){
                var data=new ushort[count*3];
                for(int i=0;i<data.Length;i++){
                    data[i]=r.ReadUInt16();
                    if(data[i]>=length)throw new InvalidDataException("Gartenformen · Index");
                }
                return data;
            }
            var forms=new Organ[20];
            for(int i=0;i<forms.Length;i++){
                int rows=r.ReadUInt16(),cols=r.ReadUInt16(),n=r.ReadUInt16(),near=r.ReadUInt16(),far=r.ReadUInt16();
                if(n<9||n>2500||far==0||far>=near||(i<8?rows!=0||cols!=0:rows*cols!=n||cols<5))
                    throw new InvalidDataException("Gartenformen · Aufbau");
                var points=new Sample[n];
                for(int j=0;j<n;j++){
                    var p=new Sample(Vector(),Vector(),r.ReadSingle(),r.ReadSingle());
                    if(!p.Position.IsFinite()||!p.Normal.IsFinite()||p.Normal.LengthSquared()<.94f||
                        !float.IsFinite(p.U)||!float.IsFinite(p.T))throw new InvalidDataException("Gartenformen · Stützpunkt");
                    points[j]=p;
                }
                forms[i]=new(rows,cols,points,ReadFaces(near,n),ReadFaces(far,n));
            }
            if(stream.Position!=stream.Length)throw new InvalidDataException("Gartenformen · Länge");
            return forms;
        }
    }

    sealed partial class Geometry
    {
        void Connect(Organ form,int start){
            void Faces(ushort[] indices,bool close){
                for(int j=0;j<indices.Length;j+=3)
                    Face(start+indices[j],start+indices[j+1],start+indices[j+2],close,!close);
            }
            Faces(form.Near,true);Faces(form.Far,false);
        }

        // Grow the Blender rest pose along the plant-specific midrib. Derive
        // new normals from the bent surface, including the inside of a head.
        void Lamina(int species,V root,V forward,float reach,float width,float height,float arch,float curl,
            Color ink,float tilt,float edge,float twist,float asymmetry,float weight)
        {
            int id=(variant+(int)((edge+1)*11.25f))&3;
            var form=Botany.Library[8+4*species+id];
            int start=positions.Count;
            V side=new(-forward.Z,0,forward.X);
            bool head=species==1;
            float amplitude=head?3.13f:4f;
            float wrap=head?width*curl:0;
            float correction=head?.51f:1;
            for(int row=0;row<form.Rows;row++){
                float t=row/(float)(form.Rows-1);
                float rise=height*t+arch*amplitude*t*(1-t);
                float run=reach*t+wrap*(.861f*Sin(t*PI)-.224f*t*t*t);
                float derivative=reach+wrap*(.861f*PI*Cos(t*PI)-.672f*t*t);
                V along=(forward*derivative+Up*(height+arch*amplitude*(1-2*t))).Normalized();
                V top=side.Cross(along).Normalized();
                V centre=root+forward*run+Up*rise+
                    side*(width*(asymmetry*Sin(PI*t)+(head?.173f*edge*t*t:0)));
                float turn=(tilt+twist*t+.064f*edge*Sin(4*t))*correction;
                float roll=head?.29f*curl:curl+.31f;
                Color pigment=Tint(ink,weight*(.605f+.426f*t));
                for(int j=0;j<form.Columns;j++){
                    var point=form.Points[row*form.Columns+j];
                    var p=point.Position;
                    float wing=Abs(point.U);
                    float ridge=roll*p.X*p.X+p.X*turn+.037f*Sin(18*t+edge)*p.X;
                    var at=centre+width*(side*p.X+along*p.Y+top*(p.Z+ridge));
                    var n=(top*(.31f+.69f*point.Normal.Z)+side*(point.Normal.X-turn-2*roll*p.X)
                        +along*point.Normal.Y).Normalized();
                    var c=Tint(pigment,(.97f+.06f*point.U+.074f*point.Normal.Z)*(1-.093f*wing*wing));
                    if(wing<.01f)c=c.Lerp(new("cfda8c"),.12f);
                    if(head)c=c.Lerp(new("e6f4a1"),.47f*(1-t)*Max(0,1-2.95f*wing));
                    if(species==2){
                        float marble=Sin(7*point.U+5*t+edge)*Cos(9*t-2*point.U);
                        c=c.Lerp(new("a6c58e"),.37f*Max(marble,0));
                    }
                    Add(at,n,c,new(point.U,point.T),1);
                }
            }
            for(int row=1;row<form.Rows-1;row++)for(int col=0;col<form.Columns;col++){
                int i=start+row*form.Columns+col;
                V along=positions[i+form.Columns]-positions[i-form.Columns];
                V span=positions[i+(col<form.Columns-1?1:0)]-positions[i-(col>0?1:0)];
                V face=span.Cross(along).Normalized();
                if(face.Dot(normals[i])<0)face=-face;
                normals[i]=normals[i].Lerp(face,.79f).Normalized();
            }
            Connect(form,start);
            blades.Add((start,positions.Count,(species==0?2:0)+(tilt<0?1:0)));
        }

        void FruitBody(V pivot,float radius,float height,Color pigment,float spin,int id,float age)
        {
            bool gourd=id>=4;
            int first=positions.Count;
            var organ=Botany.Library[id];
            var x=Dir(spin);
            var z=x.Cross(Up);
            foreach(var sample in organ.Points){
                var p=sample.Position;
                var n=sample.Normal;
                var here=pivot+(x*p.X+z*p.Z)*radius+Up*(p.Y*height);
                var normal=(x*n.X+z*n.Z+Up*(n.Y*radius/height)).Normalized();
                float lat=sample.T;
                var hue=Tint(pigment,.947f+.107f*lat-(gourd?.143f:.043f)*sample.U*sample.U);
                if(gourd)hue=hue.Lerp(new("775025"),.27f*Pow(Abs(lat),4));
                else{
                    float cap=Pow(Max(0,lat),3)*Math.Clamp((.98f-age)*1.58f,.054f,.52f);
                    hue=hue.Lerp(new("728833"),cap);
                    float scar=Mathf.SmoothStep(.912f,1f,-lat);
                    hue=hue.Lerp(new("734121"),.47f*scar);
                }
                Add(here,normal,hue,new(p.X*radius,p.Z*radius),2);
            }
            Connect(organ,first);
        }
    }
}
