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
    static readonly Nursery<(string key,int stage,int variant,int density)> Plants = new(1_240_000);
    static readonly ArrayMesh?[] wild=new ArrayMesh?[3];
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

    // Age, harvest eligibility and dampness are supplied by the simulation. No per-plant process.
    public static Node3D Model(string crop,int phase,bool wet,bool weeds,int variant)=>Model(crop,phase,wet,weeds,variant,0);
    public static Node3D Model(string crop,int phase,bool wet,bool weeds,int variant,int density)
    {
        int v = (variant % 3 + 3) % 3;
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
        if(!Plants.TryGetValue((crop,stage,v,density),out var vines))
            Plants[(crop,stage,v,density)] = vines = new Geometry(v).Grow(crop,stage,across,deep);
        bed.AddChild(new MeshInstance3D { Name = "Kultur", Mesh = vines, ExtraCullMargin = .12f });
        return bed;
    }

    // Shared dry geometry. Eleven bounded material steps replace the per-crop
    // watering threshold for appearance only. No soil or plant state is mutated.
    static readonly StandardMaterial3D?[] moisture = new StandardMaterial3D?[11];
    internal static StandardMaterial3D Topcoat(int level)
    {
        int band=Math.Clamp(level,0,10);
        if(moisture[band] is {} found)return found;
        var surface=(StandardMaterial3D)Soil(false).Duplicate();
        float saturation=band*.1f;
        surface.AlbedoColor=Colors.White.Lerp(new Color(.57f,.575f,.633f),MathF.Sqrt(saturation));
        surface.Roughness=.96f-.395f*saturation;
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
        return -.012f+edge*(.113f-ridge+uneven);
    }

    static StandardMaterial3D Soil(bool wet)
    {
        if((wet ? wetSoil : drySoil) is { } existing)return existing;
        var result=new StandardMaterial3D {
            VertexColorUseAsAlbedo=true, VertexColorIsSrgb=true, Roughness=wet?.62f:.96f,
            MetallicSpecular=wet?.25f:.12f, CullMode=BaseMaterial3D.CullModeEnum.Disabled
        };
        SurfaceSet.Load("farm_soil").Bind(result,.81f);
        if(wet)wetSoil=result; else drySoil=result;
        return result;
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
            if(flexibility>0){
                arrays[(int)Mesh.ArrayType.TexUV]=bladeCoordinates.ToArray();
                arrays[(int)Mesh.ArrayType.TexUV2]=surfaceType.ToArray();
            }
            using var lods=new Godot.Collections.Dictionary();
            if(distant.Count>0 && distant.Count<near.Count)lods[.026f]=distant.ToArray();
            mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles,arrays,null,lods);
            mesh.SurfaceSetMaterial(0,material);
            return mesh;
        }

        float Height(float x,float z)=>Topsoil(x,z,variant);
        V SoilPoint(float x,float z)=>new(x,Height(x,z),z);
        static float AxisDistance(float coordinate,int rows,float length)
        {
            float index=(coordinate/length+.5f)*rows-.5f;
            return (index-Round(index))*length/rows;
        }
        static float Occlusion(float x,float z,int across,int deep)
        {
            if(across==0)return 0;
            float dx=AxisDistance(x,across,1.77f),dz=AxisDistance(z,deep,1.76f);
            return Exp(-140f*(dx*dx+dz*dz));
        }
        public ArrayMesh Ground(bool wet,int across,int deep)
        {
            var earth = new Color(wet?"afafb8":"fffaf1");
            const int count=32, stride=count+1;
            for(int j=0;j<=count;j++)for(int i=0;i<=count;i++){
                float u=i*1.94f/count-.97f, v=j*1.94f/count-.97f;
                float x=u+Rand(-.012f,.012f)*(i==0||i==count?0:1);
                float z=v+Rand(-.012f,.012f)*(j==0||j==count?0:1);
                var p=SoilPoint(x,z);
                float pocket=Occlusion(x,z,across,deep);
                p.Y-=pocket*.022f;
                V n=new V(Height(x-.03f,z)-Height(x+.03f,z),.063f,Height(x,z-.03f)-Height(x,z+.03f)).Normalized();
                int a=Add(p,n,Tint(earth,Rand(.94f,1.04f)*(.76f+p.Y*2.05f)*(1-.56f*pocket)));
                if(i>0&&j>0)Quad(a,a-1,a-1-stride,a-stride,true,false);
                if(i>=2&&j>=2&&i%2==0&&j%2==0)Quad(a,a-2,a-2-2*stride,a-2*stride,false,true);
            }
            for(int i=0;i<88;i++){
                var p=SoilPoint(Rand(-.89f,.89f),Rand(-.90f,.90f));
                float size=Rand(.011f,.032f);
                var c=Tint(earth,Rand(.62f,1.37f));
                Bulb(p,Up,size,size*.71f,c,4,2,detail:true);
            }
            // Exposed roots and fragments between the planting rows.
            for(int i=0;i<14;i++){
                var p=SoilPoint(Rand(-.83f,.83f),Rand(-.83f,.83f));
                var d=Dir(Rand(0,Tau));
                var a=p+d*Rand(.038f,.068f);
                a.Y=Height(a.X,a.Z)+.007f;
                var b=a+(d+Dir(i*Step)*.63f)*Rand(.028f,.056f);
                b.Y=Height(b.X,b.Z)-.003f;
                var straw=new Color("fff4a2");
                Stalk(p,a,.005f,.004f,straw,true);
                Stalk(a,b,.004f,.002f,straw,true);
            }
            return Bake(Soil(wet));
        }

        public ArrayMesh Thistles()
        {
            flexibility=.043f;
            for(int i=0;i<9;i++){
                var p=SoilPoint(Rand(-.74f,.74f),Rand(-.8f,.8f))-Up*.016f;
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
                  float taper=0,float lobes=0,bool detail=false)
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
                    Add(pos,n,Tint(c,(.88f+.14f*h)*(1+g)),new(pos.X-p.X,pos.Z-p.Z),2);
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
            Bulb(center,axis,disk,disk*.32f,heart,count>=16?16:8,4);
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
                Bulb(seed,axis,.056f*disk,.06f*disk,new("ac752f"),4,2,detail:true);
            }
        }

        public ArrayMesh Grow(string key,int stage,int across,int deep)
        {
            habit=key;
            var spec=Valley.Atlas.Profiles[key];
            flexibility=.049f-.022f*Math.Clamp(spec.Height/180f,0,1);
            if(key is "pumpkin" or "zucchini" or "lettuce")flexibility*=.66f;
            for(int j=0;j<deep;j++)for(int i=0;i<across;i++){
                // Changing the previous plant's geometry must never move its neighbours.
                random=new Random(1451+variant*751+i*67+j*13);
                float x=(i+.5f-across*.5f)*(1.77f/across)+Rand(-.023f,.023f);
                float z=(j+.5f-deep*.5f)*(1.76f/deep)+Rand(-.026f,.026f);
                var p=SoilPoint(x,z)-Up*.033f;
                float s=(stage switch{1=>.26f,2=>.655f,3=>.875f,_=>1})*Rand(.89f,1.083f);
                float a=Rand(0,Tau);
                float width=Rand(.84f,1.13f),height=Rand(.91f,1.12f);
                var lean=Dir(a+1.83f)*Rand(.014f,.093f);
                int first=positions.Count;
                float baseFlex=flexibility;
                flexibility*=Rand(.79f,1.18f);
                if(stage==1)Seedling(p,a,key);
                else switch(key){
                    case "radish": Roots(p,s,a,false,stage);break;
                    case "carrot": Roots(p,s,a,true,stage);break;
                    case "lettuce": Lettuce(p,s,a);break;
                    case "berry": Strawberry(p,s,a,stage);break;
                    case "tomato": Tomatoes(p,s,a,stage);break;
                    case "pumpkin": Pumpkin(p,s,a,stage);break;
                    case "lavender": Lavender(p,s,a,stage);break;
                    case "sunflower": Sunflower(p,s,a,stage);break;
                    default: GardenForm(Valley.Atlas.Profiles[key].Model,p,s,a,stage);break;
                }
                flexibility=baseFlex;
                // The same affine growth habit is repeated at each phenophase.
                var shape=new V(width,height,width);
                for(int n=first;n<positions.Count;n++){
                    // Alpha carries a local index. The opaque shader reads four bytes per root.
                    colors[n]=new(colors[n],(1+j*across+i)/255f);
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
        void Roots(V p,float s,float angle,bool carrot,int stage)
        {
            float radius=(carrot?.045f:.062f)*s;
            if(stage>=3){
                Bulb(p+Up*radius*.14f,Up,radius,radius*1.24f,carrot?new("f48322"):new("bc2343"),10,6,.16f);
                p+=Up*radius*1.05f;
            }
            for(int i=0;i<6;i++){
                var d=Dir(angle+Step*i);
                float h=s*(carrot?Rand(.23f,.405f):Rand(.13f,.23f));
                var stem=(d*(s*Rand(.058f,.138f))+Up*h);
                var c=Tint(carrot?new("59933d"):new("6d9b43"),Rand(.87f,1.12f));
                if(!carrot){
                    var tip=p+stem*.47f;
                    Stalk(p,tip,.0044f*s,.0033f*s,c);
                    Leaf(tip,d,s*.109f,s*.057f,h*.52f,.046f*s,-.22f,c,.32f,8);
                }else{
                    Stalk(p,p+stem,.0053f*s,.0026f*s,new("69972e"));
                    var side=d.Cross(Up);
                    for(int k=0;k<6;k++){
                        float t=.31f+k*.115f;
                        float length=(.09f-.007f*k)*s;
                        for(int sign=-1;sign<=1;sign+=2){
                            var start=p+stem*t;
                            var v=(side*sign+d*.23f+Up*.44f)*length;
                            Blade(start,v,.014f*s,c,k%2==0);
                            Blade(start+v*.45f,(Up+d*.3f+side*(sign*.18f))*(.44f*length),.006f*s,c,true);
                        }
                    }
                    Blade(p+stem,stem*.13f,.012f*s,c);
                }
            }
        }
        void Lettuce(V p,float s,float angle)
        {
            for(int i=0;i<17;i++){
                float t=i/16f;
                var d=Dir(angle+i*Step);
                var color=new Color("408232").Lerp(new("b1c651"),t);
                float width=.109f-.045f*t;
                Leaf(p+Up*(.071f*s*t),d,s*(.213f-.19f*t),width*s,s*(.083f+.066f*t),
                    s*(.138f-.081f*t),.55f,Tint(color,Rand(.93f,1.06f)),.25f,8);
            }
            Bulb(p+Up*.155f*s,Up,.047f*s,.064f*s,new("bfce52"),8,4);
        }
        void Strawberry(V p,float s,float angle,int stage)
        {
            for(int j=0;j<6;j++){
                var a=angle+j*Step;
                var d=Dir(a);
                var center=p+(d*Rand(.07f,.145f)+Up*Rand(.128f,.25f))*s;
                Stalk(p,center,.005f*s,.003f*s,new("68802b"));
                for(int k=-1;k<=1;k++){
                    var green=Tint(new("427936"),Rand(.9f,1.12f));
                    Leaf(center,Dir(a+k*1.37f),.116f*s,.054f*s,.014f*s,.032f*s,-.31f,green,.23f,6);
                }
            }
            if(stage<3)return;
            for(int j=0;j<6;j++){
                var d=Dir(angle+1.23f+j*Step);
                var top=p+(d*Rand(.12f,.231f)+Up*Rand(.226f,.316f))*s;
                bool ripe=stage==4 && j<4;
                if(!ripe){
                    Stalk(p,top,.004f*s,.002f*s,new("62812c"));
                    Flower(top, (d*.58f+Up).Normalized(),s*.044f,5,new("fffbed"),new("fcc945"));
                    continue;
                }
                var e=top+d*.031f*s-Up*.068f*s;
                var prev=p;
                for(int i=1;i<=5;i++){
                    float t=i*.2f;
                    var point=p.Lerp(top,t).Lerp(top.Lerp(e,t),t);
                    Stalk(prev,point,.0035f*s,.0035f*s,new("62812c"));prev=point;
                }
                int fruitBase=positions.Count;
                var berry=e-Up*.059f*s;
                Bulb(berry,Up,.041f*s,.059f*s,j%3==0?new("e84425"):new("bd1720"),12,8,.37f);
                for(int k=0;k<7;k++)
                    Blade(e+Up*.002f*s,(Dir(k*Tau/7)*.043f-Up*.009f)*s,.013f*s,new("698328"));
                for(int k=0;k<19;k++){
                    float y=-.74f+k*.084f;
                    float r=.040f*Sqrt(1-y*y)*(1+y*.37f);
                    var seed=berry+Dir(k*Step)*(r*s)+Up*(y*.059f*s);
                    Bulb(seed,Up,.0023f*s,.0039f*s,new("f8ce6d"),4,2,detail:true);
                }
                LinkFruit(fruitBase,e);
            }
        }
        void Tomatoes(V p,float s,float angle,int stage)
        {
            V main=p;
            Color green=new("447633");
            for(int j=0;j<9;j++){
                var d=Dir(angle+j*Step);
                var next=p+(Up*(j+1)*.134f+Dir(angle+.29f*j)*(.017f*(j+1))+d*.012f)*s;
                Stalk(main,next,s*(.021f-j*.0017f),s*(.019f-j*.0017f),green);
                main=next;
                if(j==0)continue;
                var branch=main+(d*(.344f-.016f*j)+Up*Rand(.112f,.208f))*s;
                Stalk(main,branch,.009f*s,.004f*s,green);
                var side=d.Cross(Up);
                for(int k=0;k<3;k++){
                    var bud=main.Lerp(branch,.35f+k*.29f);
                    for(int sign=-1;sign<=1;sign+=2){
                        var e=(side*sign+d*.54f).Normalized();
                        Leaf(bud,e,.128f*s,.063f*s,-.052f*s,.05f*s,-.33f,
                            Tint(green,Rand(.83f,1.26f)),.34f,6);
                    }
                }
                Leaf(branch,d,.12f*s,.051f*s,-.084f*s,.042f*s,-.31f,new("5f8c36"),.36f);
                if(stage<3||j%2!=1)continue;
                var cluster=main+(d*.23f+Up*.04f)*s;
                Stalk(main,cluster,.007f*s,.004f*s,new("69972f"));
                for(int k=0;k<3;k++){
                    var tip=cluster+(side*((k-1)*.111f)+d*(k==1?.105f:.014f)-Up*Rand(.076f,.16f))*s;
                    Stalk(cluster,tip,.004f*s,.002f*s,new("719033"));
                    if(stage==3&&k!=1||j==7&&k==2){
                        Flower(tip,(d+Up*.25f).Normalized(),.048f*s,6,new("ffc834"),new("b88012"));
                        continue;
                    }
                    var c=stage==3?new Color("96ab37"):k==1?new Color("dc5026"):new Color("b72b1b");
                    float r=Rand(.056f,.071f)*s*(stage==3?.66f:1);
                    int fruitBase=positions.Count;
                    Bulb(tip-Up*r*.7f,Up,r,.89f*r,c,14,8,.014f,.021f);
                    for(int q=0;q<5;q++){
                        var ray=Dir(q*Tau/5+angle+.36f*j);
                        var bend=tip+(ray*.32f+Up*.19f)*r;
                        Blade(tip+Up*.11f*r,bend-tip-Up*.11f*r,.153f*r,new("4b6728"));
                        Blade(bend,(ray*.52f-Up*(.17f+.055f*(q%3)))*r,.112f*r,new("688835"));
                    }
                    LinkFruit(fruitBase,tip);
                }
            }
        }
        void Pumpkin(V p,float s,float angle,int stage)
        {
            var fruit=Dir(angle);
            for(int i=0;i<8;i++){
                var d=Dir(angle+.52f+i*Step);
                var baseLeaf=p+(d*Rand(.101f,.20f)+Up*Rand(.13f,.365f))*s;
                var green=Tint(new("4f7934"),Rand(.9f,1.19f));
                Stalk(p,baseLeaf,.015f*s,.009f*s,green);
                Leaf(baseLeaf,d,.235f*s,.17f*s,-.04f*s,.105f*s,-.42f,green,.24f,8);
                for(int sign=-1;sign<=1;sign+=2){
                    var e=Dir(angle+.52f+i*Step+sign*.94f);
                    Leaf(baseLeaf,e,.185f*s,.098f*s,-.037f*s,.085f*s,-.52f,green,.18f);
                }
            }
            if(stage<3)return;
            var tendril=p+fruit*.25f*s+Up*.045f*s;
            Stalk(p,tendril,.013f*s,.017f*s,new("85952d"));
            float radius=stage==4?Rand(.175f,.236f):.098f;
            var center=tendril+Up*(radius*.72f-.028f);
            Bulb(center,Up,radius,radius*.79f,stage==4?new("f58a20"):new("a4aa2a"),32,10,-.04f,.074f);
            var nub=center+Up*radius*.7f;
            var top=nub+(Up*.108f-fruit*.043f)*s;
            Stalk(nub,top,.033f*s,.013f*s,new("57652c"));
            for(int j=0;j<2;j++){
                var d=Dir(angle+Step*(j+1));
                var flower=p+(d*.292f+Up*Rand(.15f,.27f))*s;
                Stalk(p,flower,.009f*s,.006f*s,new("779238"));
                Flower(flower,(d+Up).Normalized(),.101f*s,6,new("ffb420"),new("e9720c"));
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
                        Blade(bud,(Up*.111f+(d+side*k)*.047f)*s,.017f*s,color,j%2==1);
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
                Leaf(start,side,(.256f-j*.008f)*s,.125f*s,-.085f*s,.089f*s,-.49f,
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
