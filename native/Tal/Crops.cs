using Godot;
using System;
using System.Collections.Generic;
using V = Godot.Vector3;
using static System.MathF;

namespace Tal;

/// <summary>Two batched surfaces per planted bed. Shared geometry depends only on the visual state.</summary>
public static partial class Crops
{
    const float Step = 2.39996323f; // Golden angle between successive leaves.
    static readonly V Up = V.Up;
    static readonly Nursery<(int variant,bool wet,int across,int deep)> Earth = new(220_000);
    static readonly Nursery<(string key,int stage,int variant,int density,bool trained)> Plants = new(1_240_000);
    const int Variants=4;
    static readonly ArrayMesh?[] wild=new ArrayMesh?[Variants];
    static StandardMaterial3D? drySoil, wetSoil;

    // Bounded by actual vertices. A change of scene must not pin every age,
    // planting density and variety ever visited. Godot keeps live instances alive.
    sealed class Nursery<TKey>(int limit) where TKey:notnull
    {
        readonly LinkedList<TKey> usage=new();
        readonly Dictionary<TKey,(ArrayMesh Mesh,LinkedListNode<TKey> Entry,int Weight)> entries=[];
        int vertices;
        internal bool TryGetValue(TKey key,out ArrayMesh mesh)
        {
            if(!entries.TryGetValue(key,out var value)){mesh=null!;return false;}
            usage.Remove(value.Entry);
            usage.AddLast(value.Entry);
            mesh=value.Mesh;
            return true;
        }
        internal ArrayMesh this[TKey key]
        {
            set {
                int weight=value.SurfaceGetArrayLen(0);
                while(usage.First is {} head&&vertices+weight>limit){
                    vertices-=entries[head.Value].Weight;
                    usage.RemoveFirst();
                    entries.Remove(head.Value);
                }
                entries.Add(key,(value,usage.AddLast(key),weight));
                vertices+=weight;
            }
        }
    }

    // A block of 2 × 2 adjacent beds uses all four forms, regardless of build
    // order. Signed shifts keep the two-metre grid continuous across zero.
    internal static int Variant(uint seed,Cell at)
    {
        int column=at.X>>1, row=at.Z>>1;
        int step=(seed&4)==0?1:-1;
        return (column*step+row*2+(int)(seed&3)) & (Variants-1);
    }

    // Age, harvest eligibility and dampness are supplied by the simulation. No per-plant process.
    public static Node3D Model(string crop,int phase,bool wet,bool weeds,int variant)=>Model(crop,phase,wet,weeds,variant,0);
    public static Node3D Model(string crop,int phase,bool wet,bool weeds,int variant,int density,bool sheltered=false)
    {
        int v=variant & (Variants-1);
        int stage = Math.Clamp(phase,0,4);
        var bed = new Node3D { Name = "Beet" };
        // Species spacing controls planting holes and contact shadows as well as root position.
        var pattern=crop==""?default:Bloom.Planting.For(Valley.Content.Goods[crop],density);
        var (across,deep)=(pattern.Across,pattern.Rows);
        if(!Earth.TryGetValue((v,wet,across,deep),out var soil))
            Earth[(v,wet,across,deep)]=soil=new Geometry(v).Ground(wet,across,deep);
        bed.AddChild(new MeshInstance3D { Name = "Krume", Mesh = soil });
        if(weeds)bed.AddChild(new MeshInstance3D{
            Name="Beikraut",Mesh=wild[v]??=new Geometry(v).Thistles(),ExtraCullMargin=.11f
        });
        if(stage==0 || across==0)return bed;
        bool trained=sheltered&&crop=="tomato"&&stage>1;
        if(!Plants.TryGetValue((crop,stage,v,density,trained),out var vines))
            Plants[(crop,stage,v,density,trained)] = vines = new Geometry(v).Grow(crop,stage,across,deep,trained);
        bed.AddChild(new MeshInstance3D { Name = "Kultur", Mesh = vines, ExtraCullMargin = .12f });
        return bed;
    }

    // The metered can changes one percentage point per tenth of a litre.
    // Share materials across all beds and only create the exact levels used.
    static readonly StandardMaterial3D?[] moisture = new StandardMaterial3D?[101];
    internal static StandardMaterial3D Topcoat(int level)=>SoilMoisture(Math.Clamp(level,0,10)*10);
    internal static StandardMaterial3D SoilMoisture(int percent)
    {
        int band=Math.Clamp(percent,0,100);
        if(moisture[band] is {} found)return found;
        var surface=(StandardMaterial3D)Soil(false).Duplicate();
        float saturation=band*.01f;
        surface.AlbedoColor=Colors.White.Lerp(new Color(.46f,.49f,.543f),saturation*(1.26f-.26f*saturation));
        surface.Roughness=.97f-.51f*saturation;
        surface.MetallicSpecular=.12f+.19f*saturation;
        return moisture[band]=surface;
    }

    // All plants, stones and weed roots use exactly the same soil function.
    internal static float Topsoil(float x,float z,int variant)
    {
        float rim=.941f+.015f*Sin(35*z+6*x)+.009f*Sin(29*x-19*z);
        float edge=Math.Clamp((rim-Max(Abs(x),Abs(z)))*8.5f,0,1);
        float ridge=.025f*Cos((x+.012f*Sin(z*6+variant))*14.28f);
        float uneven=.009f*Sin(x*31+z*13+variant)+.006f*Cos(z*39-x*9);
        float meeting=Mathf.SmoothStep(.884f,1,Max(Abs(x),Abs(z)));
        return Mathf.Lerp(MathF.Max(.049f,-.012f+edge*(.113f-ridge+uneven)),.061f,meeting);
    }

    static StandardMaterial3D Soil(bool wet)
    {
        if((wet ? wetSoil : drySoil) is { } existing)return existing;
        var result=new StandardMaterial3D {
            VertexColorUseAsAlbedo=true, VertexColorIsSrgb=true, Roughness=wet?.62f:.96f,
            MetallicSpecular=wet?.25f:.12f, CullMode=BaseMaterial3D.CullModeEnum.Disabled
        };
        Haven.Get("Erde").Bind(result,.81f);
        if(wet)wetSoil=result; else drySoil=result;
        return result;
    }

    // What the leaf shader reads of a species at one growth stage. A young
    // plant is shorter and swings faster.
    internal static (float Give,byte Swing,byte Temper,float Period) Sway(string crop,int stage)
    {
        var plant=PlantMechanics.Of(crop);
        float size=stage switch{1=>.26f,2=>.655f,3=>.875f,_=>1};
        float period=.3f+(plant.Period-.3f)*Pow(size,.8f);
        byte swing=(byte)Math.Clamp((int)Round(period*63.75f),1,255);
        byte temper=(byte)((int)Round(plant.Spring*15)*16+(int)Round(plant.Leaf*15));
        return (plant.Give,swing,temper,period);
    }

    static V Dir(float a)=>new(Cos(a),0,Sin(a));
    static Color Tint(Color c,float b)=>new(Math.Clamp(c.R*b,0,1),Math.Clamp(c.G*b,0,1),Math.Clamp(c.B*b,0,1));

    sealed partial class Geometry(int variant)
    {
        Random random = new(27419 + variant*1103);
        readonly List<V> positions=[], normals=[];
        readonly List<Color> colors=[];
        readonly List<int> near=[], distant=[];
        float Rand(float a,float b)=>a+random.NextSingle()*(b-a);
        int Add(V p,V n,Color c,Vector2 uv=default,int kind=0)
        {
            if(flexibility>0){
                bladeCoordinates.Add(uv);
                surfaceType.Add(new(kind,flexibility));
            }
            positions.Add(p); normals.Add(n); colors.Add(c);
            return positions.Count-1;
        }
        void Face(int a,int b,int c,bool detailed=true,bool far=true)
        {
            var n=(positions[b]-positions[a]).Cross(positions[c]-positions[a]);
            if(n.LengthSquared()<1e-16f)return;
            if(n.Dot(normals[a]+normals[b]+normals[c])>0)(b,c)=(c,b);
            if(detailed){near.Add(a);near.Add(b);near.Add(c);}
            if(far){distant.Add(a);distant.Add(b);distant.Add(c);}
        }
        void Quad(int a,int b,int c,int d,bool detailed=true,bool far=true)
        {
            Face(a,b,c,detailed,far);Face(a,c,d,detailed,far);
        }
        // One pivot for every contiguous shoot. Four bytes per vertex keep the
        // position identical in all detail levels without making a mesh per bed.
        readonly List<(int first,V point)> roots=[];
        // A hinge includes its stalk, forks and leaflets. Four bytes describe
        // the signed lever in its vertical plane, maximum angle and compass bearing.
        readonly List<(int first,int end,V pivot,V ray,float bend)> joints=[];
        void Hinge(int first,V origin,V direction,float bend)=>
            joints.Add((first,positions.Count,origin,direction,bend));

        // Mark the rigid gourd and the part of its stem above the runner.
        // Its lowest vertex already includes the variety's height and lean.
        readonly List<(int start,int neck,int bottom,int end,V root)> gourds=[];
        byte[] BranchBuffer(){
            var encoded=new byte[positions.Count*4];
            static byte Pack(float metres)=>(byte)Math.Clamp(Round(128+metres*160),0,255);
            foreach(var (first,end,pivot,ray,bend) in joints){
                byte angle=(byte)Round(bend*510);
                byte bearing=(byte)Round((Atan2(ray.Z,ray.X)/Tau+.5f)*255);
                for(int n=first;n<end;n++){
                    var arm=positions[n]-pivot;
                    int i=n*4;
                    encoded[i]=Pack(ray.Dot(arm));encoded[i+1]=Pack(arm.Y);
                    encoded[i+2]=angle;encoded[i+3]=bearing;
                }
            }
            foreach(var (start,neck,bottom,end,root) in gourds){
                var foot=positions[bottom];
                byte x=Pack(foot.X-root.X),z=Pack(foot.Z-root.Z);
                byte rest=(byte)Math.Clamp(Round((foot.Y+.062f)*1000),0,255);
                for(int n=start;n<end;n++){
                    if(n<neck&&(n-start)%2==0)continue;
                    encoded[n*4]=x;encoded[n*4+1]=z;
                    encoded[n*4+2]=(byte)(240+variant);encoded[n*4+3]=rest;
                }
            }
            return encoded;
        }

        // Keep one sky column per 25 mm and shoot, independent of plant yaw.
        // This is a soft, local canopy occlusion term for diffuse light only.
        // One bake per mesh variant, shared by every plot and both LODs.
        readonly List<(int first,int end,int profile)> blades=[];
        byte[] Tissue()
        {
            var data=new byte[positions.Count*4];
            foreach(var (first,end,profile) in blades)
                for(int i=first;i<end;i++)data[i*4]=(byte)(profile+1);
            if(swing!=0)for(int i=0;i<positions.Count;i++){data[i*4+2]=swing;data[i*4+3]=temper;}
            const int n=64;
            var sky=new float[n*n];
            for(int t=0;t<roots.Count;t++){
                Array.Clear(sky);
                var (from,basePoint)=roots[t];
                int until=t==roots.Count-1?positions.Count:roots[t+1].first;
                int Column(V p){
                    int x=Math.Clamp((int)(32+(p.X-basePoint.X)*40),2,n-3);
                    int z=Math.Clamp((int)(32+(p.Z-basePoint.Z)*40),2,n-3);
                    return x+z*n;
                }
                for(int i=from;i<until;i++){
                    if(data[4*i]==0&&surfaceType[i].X!=7)continue;
                    var p=positions[i];
                    int cell=Column(p);
                    sky[cell]=Max(sky[cell],p.Y);
                }
                for(int i=from;i<until;i++){
                    var p=positions[i];
                    int k=Column(p);
                    float Cap(int offset)=>Math.Clamp((sky[k+offset]-p.Y-.012f)*11,0,1);
                    float shade=Cap(0)*2+Cap(1)+Cap(-1)+Cap(n)+Cap(-n)+
                        Cap(n*2-2)+Cap(n*2+2)+Cap(-2*n-2)+Cap(-2*n+2);
                    data[4*i+1]=(byte)Math.Clamp(Round(shade*25.5f),0,255);
                }
            }
            return data;
        }

        byte[] PivotBuffer(){
            var bytes=new byte[positions.Count*4];
            var pairs=System.Runtime.InteropServices.MemoryMarshal.Cast<byte,Half>(bytes.AsSpan());
            for(int i=0;i<roots.Count;i++){
                var (first,point)=roots[i];
                int end=i+1<roots.Count?roots[i+1].first:positions.Count;
                Half x=(Half)point.X,z=(Half)point.Z;
                for(int n=first;n<end;n++){pairs[n*2]=x;pairs[n*2+1]=z;}
            }
            return bytes;
        }
        ArrayMesh Bake(Material material)
        {
            var mesh=new ArrayMesh();
            using var arrays=new Godot.Collections.Array();
            arrays.Resize((int)Mesh.ArrayType.Max);
            arrays[(int)Mesh.ArrayType.Vertex]=positions.ToArray();
            arrays[(int)Mesh.ArrayType.Normal]=normals.ToArray();
            arrays[(int)Mesh.ArrayType.Color]=colors.ToArray();
            arrays[(int)Mesh.ArrayType.Index]=near.ToArray();
            if(material is StandardMaterial3D){
                float offset=variant*.371f;
                arrays[(int)Mesh.ArrayType.TexUV]=positions.ConvertAll(p=>new Vector2(p.X*.56f+offset,p.Z*.56f-offset)).ToArray();
                arrays[(int)Mesh.ArrayType.Tangent]=SurfaceSet.Planar(normals);
            }
            Mesh.ArrayFormat format=0;
            if(flexibility>0){
                arrays[(int)Mesh.ArrayType.Custom0]=PivotBuffer();
                format=Mesh.ArrayFormat.FormatCustom0|
                    (Mesh.ArrayFormat)((long)Mesh.ArrayCustomFormat.RgHalf<<(int)Mesh.ArrayFormat.FormatCustom0Shift);
                if(joints.Count!=0){
                    arrays[(int)Mesh.ArrayType.Custom1]=BranchBuffer();
                    format|=Mesh.ArrayFormat.FormatCustom1|
                        (Mesh.ArrayFormat)((long)Mesh.ArrayCustomFormat.Rgba8Unorm<<(int)Mesh.ArrayFormat.FormatCustom1Shift);
                }
                if(Field!=null){
                    arrays[(int)Mesh.ArrayType.Custom3]=FieldBuffer(Field);
                    format|=Mesh.ArrayFormat.FormatCustom3|
                        (Mesh.ArrayFormat)((long)Mesh.ArrayCustomFormat.Rgba8Unorm<<(int)Mesh.ArrayFormat.FormatCustom3Shift);
                }
                arrays[(int)Mesh.ArrayType.Custom2]=Tissue();
                format|=Mesh.ArrayFormat.FormatCustom2|
                    (Mesh.ArrayFormat)((long)Mesh.ArrayCustomFormat.Rgba8Unorm<<(int)Mesh.ArrayFormat.FormatCustom2Shift);
                arrays[(int)Mesh.ArrayType.TexUV]=bladeCoordinates.ToArray();
                arrays[(int)Mesh.ArrayType.TexUV2]=surfaceType.ToArray();
            }
            using var lods=new Godot.Collections.Dictionary();
            if(distant.Count>0 && distant.Count<near.Count)lods[.026f]=distant.ToArray();
            mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles,arrays,null,lods,format);
            mesh.SurfaceSetMaterial(0,material);
            return mesh;
        }

        float Height(float x,float z)=>Stations==null?Topsoil(x,z,variant):GardenHeight(x,z,variant);
        V SoilPoint(float x,float z)=>new(x,Height(x,z),z);
        // The same seed displaces a plant and its hollow. Keep row spacing
        // plausible even on the widest/most densely planted beds.
        Vector2 Station(int i,int j,int across,int deep)
        {
            uint h=unchecked((uint)(i*45137+j*86171+variant*7691+12821));
            h=unchecked((h^(h>>13))*0x85ebca6bu);
            h=unchecked((h^(h>>16))*0xc2b2ae35u);
            float dx=((h&65535)/32767.5f-1)*Min(.068f,.228f/across);
            float dz=((h>>16)/32767.5f-1)*Min(.062f,.225f/deep);
            return new((i+.5f-across*.5f)*(1.77f/across)+dx,(j+.5f-deep*.5f)*(1.76f/deep)+dz);
        }
        float Occlusion(float x,float z,int across,int deep)
        {
            if(across==0)return 0;
            int i=Math.Clamp((int)((x/1.77f+.5f)*across),0,across-1);
            int j=Math.Clamp((int)((z/1.76f+.5f)*deep),0,deep-1);
            float r=Station(i,j,across,deep).DistanceSquaredTo(new(x,z));
            return .74f*Exp(-160f*r)+.26f*Exp(-24f*r);
        }
        public ArrayMesh Ground(bool wet,int across,int deep)
        {
            var earth = new Color(wet?"f0ebe9":"fffaf1");
            const int count=32, stride=count+1;
            for(int j=0;j<=count;j++)for(int i=0;i<=count;i++){
                float u=i*2f/count-1, v=j*2f/count-1;
                float x=u+Rand(-.012f,.012f)*(i==0||i==count?0:1);
                float z=v+Rand(-.012f,.012f)*(j==0||j==count?0:1);
                var p=SoilPoint(x,z);
                float pocket=Occlusion(x,z,across,deep);
                p.Y-=pocket*(.016f-.005f*pocket)*(1-Mathf.SmoothStep(.83f,1,Max(Abs(x),Abs(z))));
                V n=new V(Height(x-.03f,z)-Height(x+.03f,z),.063f,Height(x,z-.03f)-Height(x,z+.03f)).Normalized();
                float rim=Math.Clamp((Max(Abs(x),Abs(z))-.80f)*6.25f,0,1);
                var edge=earth.Lerp(new Color("bdaf83"),rim*(.6f+.28f*Sin(31*x-18*z)));
                int a=Add(p,n,Tint(edge,Rand(.94f,1.04f)*(.76f+p.Y*2.05f)*(1-.55f*pocket)));
                if(i>0&&j>0)Quad(a,a-1,a-1-stride,a-stride,true,false);
                if(i>=2&&j>=2&&i%2==0&&j%2==0)Quad(a,a-2,a-2-2*stride,a-2*stride,false,true);
            }
            // The roots of each stone or piece of litter sample the actual
            // triangulated soil including planting hollows and vertex jitter.
            V Surface(float x,float z){
                int column=Math.Clamp((int)((x+1)*count*.5f),1,count-2);
                int row=Math.Clamp((int)((z+1)*count*.5f),1,count-2);
                for(int j=row-1;j<=row+1;j++)for(int i=column-1;i<=column+1;i++){
                    int k=j*stride+i;
                    var a=positions[k];
                    var b=positions[k+stride+1];
                    var u=b-a;
                    for(int t=0;t<2;t++){
                        var v=positions[k+(t==0?1:stride)]-a;
                        float den=u.X*v.Z-v.X*u.Z;
                        float w=((x-a.X)*v.Z-(z-a.Z)*v.X)/den;
                        float h=((z-a.Z)*u.X-(x-a.X)*u.Z)/den;
                        if(w>=-.00001f&&h>=-.00001f&&h+w<=1.00001f)return a+u*w+v*h;
                    }
                }
                return SoilPoint(x,z);
            }
            for(int i=0;i<156;i++){
                var p=Surface(Rand(-.89f,.89f),Rand(-.89f,.89f));
                bool mineral=i%6==0;
                var c=mineral?new Color("63574b").Lerp(new("ab9d87"),Rand(.07f,1)):earth;
                c=Tint(c,Rand(.71f,1.08f));
                float rx=i>=84?Rand(.006f,.018f):Rand(.012f,.043f),rz=rx*Rand(.58f,1),h=rx*Rand(.31f,.83f);
                var axis=Dir(Rand(0,Tau));
                var side=axis.Cross(Up);
                int countSides=i>=84?4:5+i%3,start=positions.Count;
                for(int j=0;j<countSides;j++){
                    float a=Tau*j/countSides;
                    var d=(axis*(rx*Cos(a))+side*(rz*Sin(a)))*Rand(.83f,1.09f);
                    var floor=Surface(p.X+d.X,p.Z+d.Z);
                    var n=d.Normalized();
                    Add(floor-Up*.006f,n,new Color(Tint(c,.49f),mineral?.48f:1));
                    var shoulder=p+d*Rand(.64f,.91f)+Up*h*Rand(.42f,.83f);
                    Add(shoulder,(n+Up*.75f).Normalized(),new Color(Tint(c,Rand(.78f,1.06f)),mineral?.48f:1));
                }
                int peak=Add(p+Up*h,Up,new Color(c,mineral?.48f:1));
                for(int j=0;j<countSides;j++){
                    int a=start+2*j,b=start+2*((j+1)%countSides);
                    Quad(a,b,b+1,a+1,true,false);
                    Face(a+1,b+1,peak,true,false);
                }
            }
            // Smaller loose crumbs are grouped near stone pockets and furrow breaks.
            // One mesh contains both the near scatter and the clear distant ridges.
            for(int j=0;j<93;j++){
                float sx=Rand(-.914f,.914f),sz=Rand(-.914f,.914f);
                int nearby=random.Next(2,7);
                for(int i=0;i<nearby;i++){
                    var centre=Surface(sx+Rand(-.052f,.052f),sz+Rand(-.052f,.052f));
                    float r=Rand(.0024f,.014f),length=Rand(.56f,1.96f);
                    var x=Dir(Rand(0,Tau));var z=x.Cross(Up);
                    var dust=earth.Lerp(new("9a886a"),Rand(.07f,.45f));
                    bool grit=Rand(0,1)<.27f;
                    if(grit)dust=new Color("5b5146").Lerp(new("baa684"),Rand(.02f,.86f));
                    var tint=Tint(dust,Rand(.71f,1.11f));
                    float layer=grit?.48f:1;
                    int first=positions.Count;
                    for(int k=0;k<4;k++){
                        float a=k*Tau/4;
                        var side=x*(length*Cos(a))+z*Sin(a);
                        var at=centre+side*r;
                        var p=Surface(at.X,at.Z);
                        Add(p-Up*.0018f,(side+Up*.44f).Normalized(),new Color(Tint(tint,.61f),layer));
                    }
                    Add(centre+Up*(r*Rand(.56f,.92f)),Up,new Color(tint,layer));
                    for(int k=0;k<4;k++)Face(first+k,first+(k+1)%4,first+4,true,false);
                }
            }
            for(int i=0;i<32;i++){
                var p=Surface(Rand(-.816f,.816f),Rand(-.816f,.816f));
                var d=Dir(Rand(0,Tau));
                var side=d.Cross(Up);
                float size=Rand(.036f,.105f),bend=Rand(-.024f,.024f);
                int first=positions.Count;
                bool husk=i%3==0;
                var straw=husk?new Color("996134"):new Color("ceac67");
                float width=husk?.017f:.0046f;
                for(int j=0;j<5;j++){
                    float t=j*.25f;
                    var mid=p+d*(t*size)+side*(t*t*bend);
                    var fold=side*width*(.13f+.87f*Sin(PI*(.02f+.98f*t)));
                    var center=Surface(mid.X,mid.Z);
                    float lift=.003f*Sin(PI*t);
                    var c=Tint(straw,Rand(.77f,1.01f));
                    Add(Surface(mid.X-fold.X,mid.Z-fold.Z)+Up*(.002f+lift),Up,new Color(c,.2f));
                    Add(center+Up*(.001f+lift*2),Up,new Color(Tint(c,.72f),.2f));
                    Add(Surface(mid.X+fold.X,mid.Z+fold.Z)+Up*(.002f+lift),Up,new Color(c,.2f));
                    if(j==0)continue;
                    int k=first+j*3;
                    Quad(k-3,k-2,k+1,k,true,false);
                    Quad(k-2,k-1,k+2,k+1,true,false);
                }
            }
            return Bake(Soil(wet));
        }

        public ArrayMesh Thistles()
        {
            flexibility=.043f;
            for(int i=0;i<9;i++){
                var at=Stations?[i]??new Vector2(Rand(-.74f,.74f),Rand(-.8f,.8f));
                var p=SoilPoint(at.X,at.Y)-Up*.016f;
                roots.Add((positions.Count,p));
                var tip=p+Dir(i)*.047f+Up*Rand(.18f,.39f);
                Stalk(p,tip,.008f,.003f,new("8b8b31"));
                for(int j=0;j<9;j++)
                    Blade(p.Lerp(tip,j*.075f),Dir(j*Step+i)*Rand(.064f,.132f)+Up*Rand(.01f,.09f),.021f,new("9eaf38"));
                Flower(tip,Up,.048f,10,new("facc36"),new("b5780b"));
            }
            return Bake(Leaves());
        }

        static (V a,V b) Basis(V axis)
        {
            V a=axis.Cross(Abs(axis.Y)<.95f ? Up : V.Forward).Normalized();
            return(a,axis.Cross(a));
        }
        void Stalk(V from,V to,float r,float end,Color c,bool detail=false, int organ=0)
        {
            var (a,b)=Basis((to-from).Normalized());
            int start=positions.Count;
            const int sides=6;
            for(int i=0;i<sides;i++){
                float t=i*Tau/sides;
                var n=a*Cos(t)+b*Sin(t);
                Add(from+n*r,n,Tint(c,.74f),default,organ);Add(to+n*end,n,c,default,organ);
            }
            for(int i=0;i<sides;i++){
                int m=start+i*2,n=start+(i+1)%sides*2;
                Quad(m,m+1,n+1,n,true,false);
                if(!detail&&i%2==0){n=start+(i+2)%sides*2;Quad(m,m+1,n+1,n,false,true);}
            }
        }
        void Bulb(V p,V axis,float radius,float height,Color c,int slices=8,int rings=4,
                  float taper=0,float lobes=0,bool detail=false,int organ=2)
        {
            var (u,v)=Basis(axis);
            int start=positions.Count;
            for(int j=0;j<=rings;j++){
                float h=-Cos(PI*j/rings),rad=Sin(PI*j/rings)*(1+h*taper);
                if(j==0||j==rings)rad=0;
                for(int i=0;i<slices;i++){
                    float a=Tau*i/slices,g=Sin(8*a)*lobes;
                    var direction=u*Cos(a)+v*Sin(a);
                    var n=(direction*(rad*height)+axis*((h-taper*rad*rad)*radius)
                            -(v*Cos(a)-u*Sin(a))*(8*Cos(8*a)*lobes*rad*height)).Normalized();
                    var pos=p+axis*(height*h)+direction*(radius*rad*(1+g));
                    Add(pos,n,Tint(c,(.88f+.14f*h)*(1+g)),new(pos.X-p.X,pos.Z-p.Z),organ);
                }
            }
            for(int j=1;j<=rings;j++)for(int i=0;i<slices;i++){
                int a=start+j*slices+i,b=start+j*slices+(i+1)%slices;
                Quad(a,b,b-slices,a-slices,true,false);
                int span=rings>=4?2:1;
                if(detail||i%2!=0||j%span!=0)continue;
                int width=slices>=8?2:1;
                b=start+j*slices+(i+width)%slices;
                Quad(a,b,b-span*slices,a-span*slices,false,true);
                if(width==1){
                    int next=start+j*slices+(i+2)%slices;
                    Quad(b,next,next-span*slices,b-span*slices,false,true);
                }
            }
        }
        void Blade(V root,V d,float width,Color color,bool detail=false)
        {
            var n=Abs(d.Normalized().Y)<.99f ? Up : V.Forward;
            var side=n.Cross(d).Normalized()*width;
            var mid=root+d*.52f;
            int a=Add(root,n,Tint(color,.63f));
            Add(mid+side,(n+side*6).Normalized(),color);
            Add(root+d,n,Tint(color,1.08f));
            Add(mid-side,(n-side*6).Normalized(),color);
            Quad(a,a+1,a+2,a+3,true,!detail);
        }

        void Flower(V center,V axis,float size,int count,Color color,Color heart)
        {
            var (u,v)=Basis(axis);
            float disk=size*(count>=16?.49f:.33f);
            Bulb(center,axis,disk,disk*.32f,heart,count>=16?16:8,4,organ:0);
            for(int i=0;i<count;i++){
                float a=i*Tau/count;
                var d=u*Cos(a)+v*Sin(a);
                float width=count>=16 ? 2.62f : 3.8f;
                var w=(u*-Sin(a)+v*Cos(a))*size*Min(.33f,width/count);
                var tip=center+d*size*Rand(.88f,1.07f)+axis*size*Rand(-.22f,.14f);
                var mid=center+d*size*.69f+axis*size*Rand(.012f,.114f);
                int Petal(V point,V normal,Color hue) =>
                    Add(point,normal,hue,new(point.X-center.X,point.Z-center.Z),4);
                int k=Petal(center+d*disk*.74f,axis,count>=16 ? new Color("c76410") : Tint(color,.77f));
                if(count>=16){
                    // Asymmetrical ligules around the floret disk, two rows per ray.
                    var ridge=axis*size*Rand(.035f,.066f);
                    var skew=d*size*Rand(.075f,.161f);
                    Petal(mid-w,(axis-d*.21f).Normalized(),Tint(color,.89f));
                    Petal(tip-w*.48f-skew,axis,Tint(color,.96f));
                    Petal(tip+ridge*.43f,axis,color);
                    Petal(tip+w*.53f-skew*.72f,axis,Tint(color,.96f));
                    Petal(mid+w,(axis+d*.26f).Normalized(),Tint(color,.86f));
                    Petal(mid+ridge,axis,Tint(color,1.05f));
                    for(int j=0;j<6;j++)Face(k+j,k+(j+1)%6,k+6,true,false);
                    Quad(k,k+1,k+3,k+5,false,true);
                    continue;
                }
                if(count==5){
                    // Rounded, overlapping strawberry blossom petals.
                    var lap=w*1.13f;
                    Petal(mid-lap,axis,Tint(color,.93f));
                    Petal(tip-lap*.64f-d*(size*.073f),axis,color);
                    Petal(tip,axis,color);
                    Petal(tip+lap*.64f-d*(size*.073f),axis,color);
                    Petal(mid+lap,axis,Tint(color,.96f));
                    Petal(mid+axis*size*.067f,axis,color);
                    for(int j=0;j<6;j++)Face(k+j,k+(j+1)%6,k+6,true,false);
                    Quad(k,k+1,k+3,k+5,false,true);
                    continue;
                }
                Petal(mid-w,(axis-d*.32f).Normalized(),Tint(color,.96f));
                Petal(tip,axis,color);
                Petal(mid+w,(axis+d*.15f).Normalized(),Tint(color,1.04f));
                Petal(mid+axis*size*.075f,axis,Tint(color,count>=16?.99f:1.04f));
                for(int j=0;j<4;j++)Face(k+j,k+(j+1)%4,k+4,true,false);
                Quad(k,k+1,k+2,k+3,false,true);
            }
            if(count>=16)for(int j=0;j<61;j++){
                float r=Sqrt(j/61f);
                var seed=center+(u*Cos(j*Step)+v*Sin(j*Step))*(disk*.91f*r)+axis*(disk*.315f*Sqrt(1-r*r));
                Bulb(seed,axis,.056f*disk,.06f*disk,new("ac752f"),4,2,detail:true,organ:0);
            }
        }

        public ArrayMesh Grow(string key,int stage,int across,int deep,bool trained=false)
        {
            habit=key;
            // The table that decides about wind damage also moves the plant:
            // how far it gives, how slowly it swings and how freely its leaves play.
            var sway=Sway(key,stage);
            flexibility=sway.Give;
            swing=sway.Swing;
            temper=sway.Temper;
            int plantCount=Stations?.Length??across*deep;
            for(int index=0;index<plantCount;index++){
                int i=index%across,j=index/across;
                // Changing the previous plant's geometry must never move its neighbours.
                random=new Random(1451+variant*751+i*67+j*13);
                var station=Stations?[j*across+i]??Station(i,j,across,deep);
                var p=SoilPoint(station.X,station.Y)-Up*.033f;
                float s=(stage switch{1=>.26f,2=>.655f,3=>.875f,_=>1})*Rand(.89f,1.083f);
                float a=Rand(0,Tau);
                float width=Rand(.84f,1.13f),height=Rand(.91f,1.12f);
                spanScale=width;riseScale=height;
                var lean=Dir(a+1.83f)*Rand(.014f,.093f);
                int first=positions.Count;
                roots.Add((first,p));
                int hingeStart=joints.Count;
                float baseFlex=flexibility;
                flexibility*=Rand(.79f,1.18f);
                if(stage==1)Seedling(p,a,key);
                else switch(key){
                    case "radish": Roots(p,s,a,false,stage);break;
                    case "carrot": Roots(p,s,a,true,stage);break;
                    case "lettuce": Lettuce(p,s,a,stage);break;
                    case "berry": Strawberry(p,s,a,stage);break;
                    case "tomato": Tomatoes(p,s,a,stage,trained);break;
                    case "pumpkin": Pumpkin(p,s,a,stage);break;
                    case "lavender": Lavender(p,s,a,stage);break;
                    case "sunflower": Sunflower(p,s,a,stage);break;
                    default: CatalogueForm(key,p,s,a,stage);break;
                }
                flexibility=baseFlex;
                // The same affine growth habit is repeated at each phenophase.
                var shape=new V(width,height,width);
                for(int h=hingeStart;h<joints.Count;h++){
                    var hinge=joints[h];
                    var offset=hinge.pivot-p;
                    hinge.pivot=p+offset*shape+lean*offset.Y;
                    joints[h]=hinge;
                }
                for(int n=first;n<positions.Count;n++){
                    // Alpha carries a local index. The opaque shader reads four bytes per root.
                    colors[n]=new(colors[n],(Field==null?1+index:129+index%PlantSignals.Block)/255f);
                    var q=positions[n]-p;
                    positions[n]=p+q*shape+lean*q.Y;
                    var norm=normals[n];
                    normals[n]=new V(norm.X/width,(norm.Y-lean.Dot(norm)/width)/height,norm.Z/width).Normalized();
                    if(surfaceType[n].X==4)bladeCoordinates[n]*=width;
                    else if(MathF.Round(surfaceType[n].X) is 2 or 5){
                        float type=MathF.Round(surfaceType[n].X);
                        float lever=(surfaceType[n].X-type);
                        var offset=bladeCoordinates[n]*width+new Vector2(lean.X,lean.Z)*lever;
                        bladeCoordinates[n]=offset;
                        surfaceType[n]=new(type+lever*height,surfaceType[n].Y);
                    }
                }
            }
            return Bake(Leaves());
        }
        // The root stays embedded in its own furrow. A carrot has a flat,
        // sometimes green shoulder, a radish a swollen neck with a pale heel.
        V Shoulder(V p,float s,float angle,bool carrot,int stage)
        {
            float fullness=Rand(.87f,1.08f),rib=Rand(.029f,.083f),narrow=Rand(.83f,1);
            float emerge=Rand(.79f,1.12f);
            var body=carrot?new Color("d86d22").Lerp(new("ea9134"),Rand(0,1)):
                new Color("97222e").Lerp(new("da233b"),Rand(.07f,.88f));
            var bud=carrot?body.Lerp(new("77823a"),Rand(.18f,.71f)):new Color("d9655c");
            if(stage==2)return p+Up*.023f;
            float radius=(carrot?.039f:.057f)*s*fullness*(stage==3?.76f:1);
            float depth=(carrot?.115f:.073f)*s;
            float exposed=radius*emerge*(carrot?.58f:.91f);
            var x=Dir(angle);
            var z=x.Cross(Up);
            // The root sits in the planting hollow. Even a small young
            // carrot still needs its green collar above the surrounding soil.
            var centre=p+Up*Max((carrot?.011f:-.006f)/riseScale,.043f/riseScale-exposed);
            ReadOnlySpan<float> profile=carrot?[.43f,.68f,.9f,.99f,1,.92f,.67f,.32f,0]:
                [.085f,.38f,.76f,.91f,1,.93f,.73f,.37f,0];
            float HeightAt(int row)=>row<=4?depth*(row*.25f-1):exposed*Sin((row-4)*PI/8);
            int start=positions.Count;
            const int columns=18;
            for(int j=0;j<=8;j++){
                float h=HeightAt(j);
                int a=Math.Max(0,j-1),b=Math.Min(8,j+1);
                float rise=HeightAt(b)-HeightAt(a),slope=radius*(profile[b]-profile[a]);
                var ink=j<3&&!carrot?new Color("efdeb9").Lerp(body,j*.44f):j>5?body.Lerp(bud,(j-5)/3f):body;
                for(int i=0;i<columns;i++){
                    float t=i*Tau/columns;
                    float groove=Cos(4*t+angle+.17f*j);
                    var radial=x*Cos(t)+z*(narrow*Sin(t));
                    var normal=((x*Cos(t)+z*(Sin(t)/narrow))*rise-Up*slope).Normalized();
                    var q=centre+Up*h+radial*(radius*profile[j]*(1+rib*groove))+x*(.085f*h);
                    Add(q,normal,Tint(ink,(.82f+.033f*j)*(1+.053f*groove)),new(i/(float)columns,j*.125f),6);
                }
                if(j==0)continue;
                for(int i=0;i<columns;i++){
                    int u=start+j*columns+i,v=start+j*columns+(i+1)%columns;
                    Quad(u,v,v-columns,u-columns,true,false);
                    if((j&1)!=0||(i&1)!=0)continue;
                    v=start+j*columns+(i+2)%columns;
                    Quad(u,v,v-2*columns,u-2*columns,false,true);
                }
            }
            return centre+Up*(exposed-.009f*s)+x*(exposed*.085f);
        }

        void Roots(V p,float s,float angle,bool carrot,int stage)
        {
            p=Shoulder(p,s,angle,carrot,stage);
            int shoots=carrot?random.Next(7,10):random.Next(8,12);
            float spread=Rand(.86f,1.21f),erect=Rand(.83f,1.09f);
            float petiole=Rand(0,1);
            // Outer leaves emerge first. A new stage adds inner shoots without
            // changing the compass bearing or curvature of the established ones.
            int visible=shoots-(stage==2?2:stage==3?1:0);
            for(int i=0;i<visible;i++){
                float age=i/(float)(shoots-1);
                var d=Dir(angle+Step*i+Rand(-.19f,.19f));
                float h=(carrot?Rand(.326f,.501f):Rand(.21f,.339f))*s*erect;
                float reach=s*spread*(carrot?Rand(.174f,.263f):Rand(.146f,.218f))*(1-.74f*age);
                var stem=d*reach+Up*(h*(.69f+.47f*age));
                var c=Tint(carrot?new("709337"):new("478230"),Rand(.88f,1.09f));
                c=c.Lerp(new Color("a4be54"),age*.29f);
                int first=positions.Count;
                if(carrot)CarrotFrond(p,stem,d,s,c);
                else{
                    var tip=p+stem*.48f;
                    var middle=p+stem*.19f+Up*.012f*s;
                    var blush=new Color("a9af54").Lerp(new("a04c51"),petiole*(1-age*.66f));
                    Stalk(p,middle,.0058f*s,.0046f*s,blush);
                    Stalk(middle,tip,.0046f*s,.0033f*s,blush.Lerp(c,.68f));
                    Leaf(tip,d,s*(.201f-.099f*age),s*Rand(.081f,.111f),h*(.314f+.393f*age),
                         (.051f-.023f*age)*s,Rand(-.25f,.21f),c,.129f,24);
                }
                Hinge(first,p,d,(carrot?.322f:.371f)-.151f*age);
            }
        }
        void Lettuce(V p,float s,float angle,int stage)
        {
            // The outside leaves spread while the youngest leaves close over the heart.
            int wrappers=random.Next(8,12), head=random.Next(11,16);
            float cup=Rand(.69f,1.22f),rim=Rand(.79f,1.24f),turn=Step+Rand(-.138f,.138f);
            float rimFlush=Math.Clamp((1.014f-rim)*5.76f,0,.90f);
            float close=stage==2?.18f:stage==3?.62f:1;
            var shade=new Color("316c30").Lerp(new("608e35"),Rand(0,1));
            int grown=wrappers+(int)(head*(.47f+.53f*close));
            Stalk(p,p+Up*.129f*s,.023f*s,.015f*s,new("abcd66"));
            for(int i=0;i<grown;i++){
                float t=Math.Clamp((i-wrappers+2f)/(head+1),0,1);
                var d=Dir(angle+i*turn+Rand(-.14f,.14f));
                float fold=t*close, spread=Rand(.89f,1.09f);
                var color=shade.Lerp(new("a7c44e"),Math.Clamp(.128f*i/wrappers+.59f*t,0,1));
                var from=p+Up*s*(.028f+.052f*t)+d*(.019f*s*t);
                float rise=i<wrappers?Rand(.082f,.154f):.167f+.099f*cup*t;
                int start=positions.Count;
                Leaf(from,d,s*spread*(.307f-.081f*t-.147f*fold),
                    (.169f-.064f*t)*s*spread,s*rise*(1.09f+.15f*t),s*(.087f+.034f*fold),
                    .25f+.57f*t*cup,Tint(color,Rand(.91f,1.065f)),.197f*rim,18);
                if(rimFlush>0)for(int k=start;k<positions.Count;k++){
                    var at=bladeCoordinates[k];
                    float red=rimFlush*(1-.85f*t)*Mathf.SmoothStep(.49f,1,at.Y+.27f*Abs(at.X));
                    colors[k]=colors[k].Lerp(new("893834"),red);
                }
                Hinge(start,from,d,.079f+.11f*(1-t)*cup);
            }
            if(stage>=3){
                int layers=stage==4?7:4;
                for(int j=0;j<layers;j++){
                    var d=Dir(angle+(j+grown)*turn);
                    float u=j/(float)layers;
                    // Curl the young leaves over the head in opposite arcs.
                    var from=p+Up*(.079f+.038f*u)*s;
                    float breadth=(.052f-.025f*u)*s;
                    int first=positions.Count;
                    Leaf(from,d,breadth*.93f,breadth,s*(.117f-.025f*u),
                        s*(.067f-.031f*u),1.01f-.163f*u,Tint(new("bfd957"),.96f+.12f*u),.155f,10);
                    Hinge(first,from,d,.067f);
                }
                // Older leaves spread under the upright wrappers. Append them
                // after the heart so all existing leaf shapes keep their seed.
                for(int i=0;i<4;i++){
                    var d=Dir(angle+(i+.41f)*Tau/4+Rand(-.19f,.19f));
                    var basePoint=p+Up*.042f*s;
                    int first=positions.Count;
                    Leaf(basePoint,d,Rand(.365f,.418f)*s,Rand(.153f,.196f)*s,
                        .061f*s,.083f*s,.21f,Tint(shade,Rand(.83f,1.04f)),.184f,14);
                    Hinge(first,basePoint,d,.103f);
                }
            }
        }
        void Strawberry(V p,float s,float angle,int stage)
        {
            int leafCount=random.Next(5,8);
            float arch=Rand(.88f,1.08f);
            var petiole=new Color("7d9031").Lerp(new("975036"),Rand(.09f,.64f));
            var leafInk=new Color("387336").Lerp(new("699738"),Rand(.09f,.71f));
            for(int j=0;j<leafCount;j++){
                float age=j/(leafCount-1f),a=angle+j*Step+Rand(-.19f,.19f);
                var d=Dir(a);
                float rise=(.129f+.113f*age)*Rand(.93f,1.19f)*arch;
                var centre=p+(d*((.197f-.118f*age)*Rand(.81f,1.09f))+Up*rise)*s;
                var bend=p.Lerp(centre,.51f)+Up*(.018f*s);
                int start=positions.Count;
                Stalk(p,bend,.0051f*s,.0041f*s,petiole);
                Stalk(bend,centre,.0041f*s,.0033f*s,petiole.Lerp(leafInk,.65f));
                float spread=Rand(.97f,1.35f),fan=Rand(.89f,1.1f)*(1.08f-.22f*age);
                for(int k=-1;k<=1;k++){
                    var green=Tint(leafInk,Rand(.83f,1.08f)+age*.1f);
                    float length=(k==0?.151f:.119f)*fan*Rand(.96f,1.08f);
                    Leaf(centre,Dir(a+k*spread+Rand(-.08f,.08f)),length*s,.062f*fan*s,
                        (.004f+.042f*age)*s,Rand(.022f,.038f)*s,-.31f,green,.12f,12);
                }
                Hinge(start,p,d,.327f-.157f*age);
            }
            if(stage<3)return;
            int trusses=random.Next(2,5);
            float turn=Rand(1.02f,1.53f);
            for(int j=0;j<trusses;j++){
                var d=Dir(angle+turn+j*Step+Rand(-.29f,.29f));
                int arms=random.Next(2,4);
                float height=Rand(.161f,.203f);
                var fork=p+(d*Rand(.11f,.153f)+Up*height)*s;
                var shoulder=p.Lerp(fork,.56f)+Up*(.026f*s);
                Stalk(p,shoulder,.005f*s,.0042f*s,petiole);
                Stalk(shoulder,fork,.0042f*s,.0037f*s,new("68802b"));
                for(int k=0;k<arms;k++){
                    float age=Math.Clamp(1-.15f*j-.195f*k+.071f*Sin(angle+2*j),0,1);
                    float load=(stage==4?.74f+.3f*age:.49f)*Rand(.9f,1.04f);
                    float side=k switch{0=>-.085f,1=>.079f,_=>0};
                    var ray=d*(k==2?.172f:.092f)+d.Cross(Up)*side;
                    var top=fork+(ray+Up*Rand(.069f,.11f))*s;
                    if(stage==3?age<.89f:age<.53f){
                        Stalk(fork,top,.0037f*s,.002f*s,new("62812c"));
                        Flower(top,(d*.58f+Up).Normalized(),s*.044f,5,new("fffbed"),new("fcc945"));
                        continue;
                    }
                    var end=top+(d*.045f-Up*(.09f*load))*s;
                    FruitStem(fork,top,end,s);
                    var ink=stage==3?new Color("bfd179"):age<.69f?
                        new Color("efcd7b").Lerp(new("ee5336"),(age-.53f)/.16f):
                        new Color("ee5336").Lerp(new("9f1323"),(age-.69f)/.31f);
                    Berry(end,s*load,ink);
                }
            }
        }

        void Tomatoes(V p,float s,float angle,int stage,bool trained)
        {
            V main=p;
            Color green=new("35682d");
            // Draw all foliage first. Flower petals and fruit consume different
            // random samples and must never reposition a later branch.
            Span<V> joints=stackalloc V[4];
            float turn=Step+Rand(-.14f,.14f), arch=Rand(-.26f,.34f);
            int pairs=random.Next(3,5);
            // Leaves on indeterminate plants part around fruit-bearing trusses.
            float internode=Rand(.163f,.195f);
            // A cordon grown under glass sets its lower clusters in front of
            // the foliage and carries its tips up towards the pitched roof.
            // Keep the roots, cultivar, stake feet and spacing unchanged.
            if(trained){
                internode=(.195f+.011f*Sin(angle*2.7f))/riseScale;
                s=Math.Min(1.02f,s+(stage==3?.103f:.047f));
            }
            for(int j=0;j<9;j++){
                var d=Dir(angle+j*turn);
                var next=p+(Up*(j+1)*internode+Dir(angle+arch*j)*(.013f*(j+1))+d*Rand(.007f,.019f))*s;
                Stalk(main,next,s*(.021f-j*.0017f),s*(.019f-j*.0017f),green);
                main=next;
                if(j==0)continue;
                if(j is 3 or 4 or 6 or 8)joints[j/2-1]=main;
                float reach=(.404f-.016f*j)*Rand(.84f,1.16f);
                var branch=main+(d*reach+Up*(Rand(.124f,.236f)+(trained?.044f:0)))*s;
                var bend=main.Lerp(branch,.55f)+Up*(.048f*s);
                int first=positions.Count;
                Stalk(main,bend,.009f*s,.006f*s,green);
                Stalk(bend,branch,.006f*s,.003f*s,green);
                var side=d.Cross(Up);
                int leaflets=j>=7?2:random.Next(2,5);
                for(int k=0;k<leaflets;k++){
                    float along=.21f+.59f*k/(leaflets-1);
                    var bud=along<.55f?main.Lerp(bend,along/.55f):bend.Lerp(branch,(along-.55f)/.45f);
                    for(int sign=-1;sign<=1;sign+=2){
                        var e=(side*sign+d*(.22f+.26f*k)).Normalized();
                        float size=s*(.84f+.12f*k)*Rand(.87f,1.135f);
                        float breadth=j<=5?.089f:.078f;
                        Leaf(bud,e,.174f*size,breadth*size,-.039f*size,.065f*size,-.33f,
                            Tint(green,Rand(.83f,1.26f)),.19f,10);
                    }
                }
                Leaf(branch,d,(j<=5?.243f:.209f)*s,.081f*s,-.082f*s,.061f*s,-.31f,new("618e36"),.22f,10);
                // Intercalary leaflets on the lower rachis share its hinge.
                // Use the branch angle for variation without rerolling trusses.
                if(j<=5)for(int sign=-1;sign<=1;sign+=2){
                    var ray=(side*sign-d*.37f).Normalized();
                    float twist=Sin(angle+j+sign);
                    Lamina(0,main.Lerp(bend,.63f),ray,.123f*s,.055f*s,-.031f*s,.038f*s,-.27f,
                        Tint(green,1.18f),.14f*sign,twist,twist*.18f,.04f*sign,1);
                }
                Hinge(first,main,d,.376f-.015f*j);
            }
            Cane(p,joints[0],joints[2],angle,internode);
            if(stage>=3)for(int j=0;j<pairs;j++){
                float facing=angle+(j==0?3:2*j+2)*turn+.81f;
                if(trained&&j<2)facing=Atan2(p.Z,p.X)+.49f*Sin(facing)+(j==0?.51f:-.51f);
                TomatoTruss(joints[j],s,facing,j,stage,trained);
            }
        }
        float spanScale,riseScale;
        void Pumpkin(V p,float s,float angle,int stage)
        {
            // Jointed runners remain attached to their own crown. Place each leaf on a petiole.
            float bend=Rand(-.56f,.56f), spread=Rand(.88f,1.11f);
            int nodes=random.Next(5,7);
            var stem=new Color("7c9737");
            var joint=p;
            V socket=p, flower=p;
            for(int side=0;side<2;side++){
                joint=p;
                for(int i=0;i<nodes-side;i++){
                    var d=Dir(angle+side*2.83f+bend*i*.41f);
                    var next=joint+d*(s*.091f*spread)+Up*s*(i==0?.058f:.009f*Sin(i*2.04f));
                    Stalk(joint,next,.014f*s,.011f*s,stem);
                    joint=next;
                    var outwards=Dir(angle+side*2.83f+bend*i*.41f+(i%2==0?1:-1)*Rand(.83f,1.68f));
                    float size=s*(1-.076f*i)*Rand(.89f,1.11f);
                    // Leave headroom for the arched leaf blade above the joint.
                    // Even the tallest habit must fit the signed hinge buffer.
                    float reach=Min(.192f/spanScale,Rand(.141f,.207f)*size);
                    float rise=Min(.568f/riseScale,Rand(.338f,.638f)*size);
                    var petiole=joint+outwards*reach+Up*rise;
                    var elbow=joint.Lerp(petiole,.57f)+Up*(.032f*size);
                    int first=positions.Count;
                    Stalk(joint,elbow,.014f*size,.010f*size,stem);
                    Stalk(elbow,petiole,.010f*size,.007f*size,stem);
                    var green=Tint(new("4f7934"),Rand(.84f,1.15f));
                    Leaf(petiole,outwards,.342f*size,.259f*size,-.081f*size,.126f*size,-.37f,green,.17f,14);
                    Hinge(first,joint,outwards,.276f-.017f*i);
                    if(i==nodes-2||i==1)Tendril(joint,outwards,size,side==0?1:-1);
                    if(i==nodes-2&&side==0)socket=joint;
                    if(i==nodes-2&&side==1)flower=joint;
                }
            }
            if(stage<3)return;
            var axis=Dir(angle+bend*1.54f);
            float radius=Rand(.198f,.269f)*s*(stage==4?1:.56f),h=radius*Rand(.75f,.91f);
            var center=p+(socket-p+axis*(radius+.056f*s)).LimitLength(.74f/spanScale);
            var basePoint=p+(center-p)*spanScale;
            center.Y=p.Y+(Height(basePoint.X,basePoint.Z)-p.Y)/riseScale+h*.94f;
            var nub=center+Up*(h*.794f);
            var tip=nub+(Up*.061f-axis*.049f)*s;
            var neck=center-axis*(radius*1.09f)+Up*h*.58f;
            int startStem=positions.Count;
            Stalk(socket,neck,.012f*s,.017f*s,stem);
            int startNeck=positions.Count;
            Stalk(neck,tip,.017f*s,.022f*s,stem);
            Stalk(tip,nub,.022f*s,.036f*s,new("596e28"));
            for(int i=0;i<6;i++){
                var cap=nub+Dir(angle+i*Tau/6)*(.35f*radius)+Up*(.059f*h);
                Stalk(tip.Lerp(nub,.36f),cap,.011f*s,.003f*s,new("878432"),true);
            }
            int bottom=positions.Count;
            var colour=stage==4?new Color("d87319").Lerp(new("f5a132"),Rand(0,1)):new("96a438");
            Rind(center,radius,h,colour,angle,9+(int)(Abs(Sin(angle*3.1f))*4));
            gourds.Add((startStem,startNeck,bottom,positions.Count,p));
            var bud=flower+(-axis*.116f+Up*Rand(.228f,.364f))*s;
            Stalk(flower,bud,.011f*s,.007f*s,stem);
            Flower(bud,(Up-axis*.58f).Normalized(),.11f*s,5,new("ffc137"),new("ed7c10"));
            // Late blossoms branch independently of the fruit on the other runner.
            if(Sin(angle*13f)>.04f){
                var tip2=flower+(axis.Cross(Up)*.22f+Up*.309f)*s;
                Stalk(flower,tip2,.009f*s,.007f*s,stem);
                Flower(tip2,(Up+axis*.88f).Normalized(),.082f*s,5,new("ffce2c"),new("ed7c10"));
            }
            // Low crown leaves fill the gaps between the two runners, away
            // from the fruit. The stem and lamina wilt around the same base.
            for(int sign=-1;sign<=1;sign+=2){
                var ray=Dir(angle+sign*1.52f+bend*.23f);
                var tipLeaf=p+(ray*.193f+Up*Rand(.239f,.317f))*s;
                int first=positions.Count;
                Stalk(p,tipLeaf,.015f*s,.009f*s,stem);
                Leaf(tipLeaf,ray,.393f*s,.276f*s,-.077f*s,.096f*s,-.34f,
                    Tint(new("497637"),Rand(.88f,1.06f)),.17f,14);
                Hinge(first,p,ray,.212f);
            }
        }
        void Lavender(V p,float s,float angle,int stage)
        {
            for(int i=0;i<26;i++){
                var d=Dir(angle+i*Step);
                float r=Sqrt(i/26f);
                var color=Tint(new("72917b"),Rand(.85f,1.11f));
                var shaft=(d*(.245f*r)+Up*(Rand(.43f,.64f)-r*r*.21f))*s;
                var end=p+shaft;
                Stalk(p,end,.005f*s,.0033f*s,color);
                var n=shaft.Normalized();
                var side=d.Cross(Up);
                for(int j=0;j<4;j++){
                    var bud=p+shaft*(.12f+.128f*j);
                    for(int k=-1;k<=1;k+=2)
                        Blade(bud,(Up*.115f+(d+side*k)*(.071f-.004f*j))*s,.022f*s,color,j==3);
                }
                if(stage<3)continue;
                var violet=Tint(stage==4?new("8861bb"):new("776197"),Rand(.84f,1.22f));
                Bulb(end,n,.015f*s,.053f*s,violet,6,4,-.17f);
                if(stage==4)for(int j=-1;j<=1;j++){
                    var petal=end+n*(.034f*j*s)+Dir(angle+i+j*Step)*.009f*s;
                    Bulb(petal,n,.014f*s,.02f*s,Tint(violet,Rand(1.05f,1.22f)),4,2,detail:true);
                }
            }
        }
        void Sunflower(V p,float s,float angle,int stage)
        {
            var green=new Color("538335");
            var d=Dir(angle);
            var top=p+(Up*Rand(1.4f,1.89f)+d*.069f)*s;
            Stalk(p,top,.026f*s,.019f*s,green);
            for(int j=0;j<10;j++){
                var side=Dir(angle+j*Step);
                var bud=p.Lerp(top,.164f+.079f*j);
                var start=bud+(side*.116f+Up*.067f)*s;
                Stalk(bud,start,.008f*s,.005f*s,green);
                Leaf(start,side,(.306f-j*.012f)*s,.146f*s,-.085f*s,.089f*s,-.49f,
                    Tint(green,Rand(.82f,1.17f)),.1f,8);
            }
            if(stage<3){
                Bulb(top+Up*(.018f*s),Up,.065f*s,.075f*s,new("6e8e34"),8,4);
                for(int j=0;j<6;j++){
                    var young=Dir(angle+Step*j);
                    Leaf(top-Up*(.031f*s),young,.078f*s,.045f*s,.125f*s,.012f*s,.48f,new("7c9f39"),.1f,4);
                }
                return;
            }
            V face=Dir(1.26f+Rand(-.35f,.35f));
            var axis=(face+Up*Rand(.41f,.84f)).Normalized();
            var center=top+axis*.089f*s;
            Stalk(top,center,.02f*s,.025f*s,green);
            Bulb(center-axis*.037f*s,axis,.112f*s,.072f*s,new("759440"),12,4);
            if(stage==4){
                Flower(center-axis*.013f*s,axis,.188f*s,22,new("db8314"),new("613c1a"));
                Flower(center,axis,.207f*s,25,new("ffbd19"),new("5a381e"));
            }
            else
                Flower(center,axis,.118f*s,18,new("e4b322"),new("90811c"));
        }
    }
}
