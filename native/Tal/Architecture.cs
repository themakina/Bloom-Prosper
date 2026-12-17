using Godot;
using System;
using System.Collections.Generic;

namespace Tal;

/// <summary>Metres, +Z entrance, origin at the ground under the centre. Geometry is visual only.</summary>
public static partial class Architecture
{
    // These are also the endpoints of the worker's stream in local coordinates.
    internal static readonly Vector3 WellLip=new(.183f,1.116f,.701f),
        TapLip=new(.237f,1.116f,.701f),ReturnBowl=new(.237f,.402f,.676f);
    internal const float GlassWidth=4.783f,GlassDepth=3.76f,GlassEave=2.112f,GlassRise=.939f;
    // One instance per building, one draw surface per material. The stock belongs to
    // the simulation. A stall only displays the number of items that fit on its table.
    static readonly Dictionary<(string,int),ArrayMesh> cache = new();
    static readonly Dictionary<ArrayMesh,Vector2[]> soles=[];
    static Mesh? lantern;
    public static Node3D Model(string kind,int stock=0,string crop="")
    {
        int variation = kind switch {
            "house"=> (stock & int.MaxValue)%15,
            "hut"=>15+(stock & int.MaxValue)%5,
            "inn"=>20+(stock & int.MaxValue)%5,
            "terrace"=>(stock & int.MaxValue)%12,
            "border"=>(stock & int.MaxValue)%12,
            "shed"=>Math.Clamp(stock,1,27),
            _=>0
        };
        if(!cache.TryGetValue((kind,variation),out var mesh)){
            var b=new Builder();
            switch(kind){
                case "house" when variation<5: b.Home(6,6,variation,false,false);break;
                case "hut" or "house" or "inn": b.VillageHouse((HouseForm)(variation/5),variation%5);break;
                case "market": b.Stall(true);break;
                case "stand": b.Stall(false);break;
                case "fence": b.Fence();break;
                case "pump": b.Pump();break;
                case "shed":
                    int bays=1+(variation-1)%3,rows=1+(variation-1)%9/3;
                    b.Storage(bays,rows);
                    if(variation>9)b.Refrigeration(bays,rows,variation>18);
                    break;
                case "coop": b.Coop();break;
                case "kitchen": b.PreservingHouse();break;
                case "well": b.Well();break;
                case "lamp" or "lantern": b.Lamp();break;
                case "border": b.Border(variation);break;
                case "terrace": b.Terrace(variation);break;
                case "glass": b.Glasshouse();break;
                default: throw new ArgumentOutOfRangeException(nameof(kind),kind,"Unbekannter Gebäudetyp");
            }
            mesh=b.Finish();
            cache[(kind,variation)]=mesh;
            soles[mesh]=b.Sole();
        }
        var model=new MeshInstance3D{ Name=kind, Mesh=mesh };
        bases.Add(model,soles[mesh]);
        if(kind=="glass")SlidingDoor(model);
        if(kind=="shed"){
            int bays=1+(variation-1)%3,rows=1+(variation-1)%9/3;
            Haven.Place(model,Haven.Prop.Hose,new(2*bays-.279f,.94f,1.5f*rows-1.511f),Mathf.Pi*.5f);
        }
        if(kind is "pump" or "well")SightGauge(model,kind=="well");
        if(kind is "lamp" or "lantern"){
            var lamp=new OmniLight3D{
                Name="Light", Position=new(.28f,2.52f,0), OmniRange=7.8f,
                LightColor=new Color("ffce81"), LightEnergy=3.0f, Visible=false
            };
            // The illuminated panes inherit the same visibility as the light source.
            lantern??=new BoxMesh{
                Size=new(.37f,.043f,.158f),
                Material=new StandardMaterial3D{ShadingMode=BaseMaterial3D.ShadingModeEnum.Unshaded,
                    AlbedoColor=new Color("fff3be")}
            };
            lamp.AddChild(new MeshInstance3D{Mesh=lantern,Position=Y*.064f,
                CastShadow=GeometryInstance3D.ShadowCastingSetting.Off});
            model.AddChild(lamp);
        }
        if(kind is "market" or "stand" && stock>0) Display(model,kind=="market",stock,crop);
        return model;
    }

    enum Coat { Lime, Timber, Iron, Glass, Mineral, Pane, Linen, Brick, Tile, Joinery, Flagstone, Canvas, Stoneware, Herb, RiverStone, Terracotta, Slate, Siding, HallFloor, Asphalt, Run }
    sealed class Batch
    {
        public readonly List<Vector3> position=[],normal=[];
        public readonly List<Vector2> uv=[];
        public readonly List<Color> color=[];
        public readonly List<int> indices=[],far=[],silhouette=[];
        public readonly List<(int Start,int End)> closeOnly=[];
        public void Add(Vector3 p,Vector3 n,Vector2 u,Color c){
            position.Add(p);normal.Add(n);uv.Add(u);color.Add(c);
        }
        public void Attach(ArrayMesh mesh,Coat coat){
            using var a=new Godot.Collections.Array();
            a.Resize((int)Mesh.ArrayType.Max);
            a[(int)Mesh.ArrayType.Vertex]=position.ToArray();
            a[(int)Mesh.ArrayType.Normal]=normal.ToArray();
            a[(int)Mesh.ArrayType.Color]=color.ToArray();
            a[(int)Mesh.ArrayType.TexUV]=uv.ToArray();
            a[(int)Mesh.ArrayType.Index]=indices.ToArray();
            if(coatings.ContainsKey(coat)||coat is Coat.Glass or Coat.Pane or Coat.Terracotta)
                a[(int)Mesh.ArrayType.Tangent]=SurfaceSet.Frames(position,normal,uv,indices);
            if(closeOnly.Count>0&&far.Count==0){
                int i=0;
                foreach(var (start,end) in closeOnly){
                    for(;i<start;i++)far.Add(indices[i]);
                    i=end;
                }
                for(;i<indices.Count;i++)far.Add(indices[i]);
            }
            using var lods=new Godot.Collections.Dictionary();
            if(far.Count>0&&far.Count<indices.Count)lods[.011f]=far.ToArray();
            if(silhouette.Count>0&&silhouette.Count<far.Count)lods[.024f]=silhouette.ToArray();
            mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles,a,null,lods);
            mesh.SurfaceSetMaterial(mesh.GetSurfaceCount()-1,Material(coat));
        }
    }
    static readonly Vector3 X=Vector3.Right,Y=Vector3.Up,Z=Vector3.Back;
    static readonly Color
        timber=new("805438"),oak=new("9f7148"),old=new("563b2b"),shadow=new("382a24"),
        chalk=new("f5e6ca"),stone=new("928574"),iron=new("435153"),zinc=new("536464"),
        brass=new("dbab5e"),tile=new("ac5336"),window=new("37525a"),reflect=new("65929e");
    static Color Tone(Color c,float s)=>new(c.R*s,c.G*s,c.B*s);
    sealed partial class Builder
    {
        readonly Random rnd;
        public Builder(int seed=7313){rnd=new(seed);}
        readonly Dictionary<Coat,Batch> surfaces=[];
        Basis basis=Basis.Identity;
        Vector3 origin;
        float Rand(float lo,float hi)=>lo+(hi-lo)*rnd.NextSingle();
        Color Vary(Color c,float range=.085f)=>Tone(c,Rand(1-range,1+range));
        public ArrayMesh Finish(){
            var m=new ArrayMesh();
            foreach(var pair in surfaces)pair.Value.Attach(m,pair.Key);
            return m;
        }
        void Face(float x=0,float z=0,int turns=0){
            origin=new(x,0,z);basis=new Basis(Y,turns*Mathf.Pi*.5f);
        }
        // Godot front faces wind clockwise. Desired outside normal determines winding.
        void Panel(Coat coat,Color col,Vector3 outside,Vector3 a,Vector3 b,Vector3 c,Vector3? last=null,float shade=1)
        {
            if(!surfaces.TryGetValue(coat,out var s)){s=new Batch();surfaces.Add(coat,s);}
            var d=last??c;
            Vector3 cross=(b-a).Cross(c-a);
            if(cross.LengthSquared()<1e-14f)return;
            bool flip=cross.Dot(outside)>0;
            var n=basis*(flip?cross:-cross).Normalized();
            float w=a.DistanceTo(b),h=a.DistanceTo(d);
            var u=new Vector2(w*.59f,0);
            var v=new Vector2(0,h*.59f);
            if((coat is Coat.Timber or Coat.Joinery)&&h>w){u=new(0,w*.95f);v=new(h*.54f,0);}
            var p=new Vector2((s.position.Count%571)*.027f,(s.position.Count%349)*.043f);
            if(coat is Coat.Tile or Coat.Slate){p*=.34f;u*=.169f;v*=.211f;}
            if(coat==Coat.Flagstone){u*=.53f;v*=.53f;}
            if(coat is Coat.Pane or Coat.Glass){p=Vector2.Zero;u=Vector2.Right;v=Vector2.Down;}
            int i=s.position.Count;
            // Mortar courses keep the same height over the triangular gable.
            Vector2 UV(Vector3 q,Vector2 flat)=>coat switch{
                Coat.Run=>new(q.X/2.3f,q.Z/2.3f),
                Coat.Brick=>new(q.X*.4f,-q.Y*.4f),
                Coat.Siding=>new(q.X*.637f,-q.Y*.637f),
                Coat.HallFloor when Math.Abs(outside.Y)>.001f=>new(q.X*.5f,q.Z*.5f),
                Coat.Asphalt when Math.Abs(outside.Y)>.001f=>new(q.X/3,q.Z/3),
                _=>flat
            };
            s.Add(origin+basis*a,n,UV(a,p),Tone(col,shade));
            s.Add(origin+basis*b,n,UV(b,p+u),Tone(col,shade));
            s.Add(origin+basis*c,n,UV(c,p+u+v),col);
            s.indices.Add(i);s.indices.Add(i+(flip?2:1));s.indices.Add(i+(flip?1:2));
            if(last.HasValue){
                s.Add(origin+basis*d,n,UV(d,p+v),col);
                s.indices.Add(i);s.indices.Add(i+(flip?3:2));s.indices.Add(i+(flip?2:3));
            }
        }
        void Prism(Vector3 centre,Vector3 right,Vector3 up,Vector3 front,Color c,Coat coat)
        {
            void Side(Vector3 outAxis,Vector3 a,Vector3 b){
                var p=centre+outAxis;
                Panel(coat,c,outAxis,p-a-b,p+a-b,p+a+b,p-a+b,coat==Coat.Iron?1:.94f);
            }
            Side(front,right,up);Side(-front,right,up);Side(right,front,up);Side(-right,front,up);
            Side(up,right,front);Side(-up,right,front);
        }
        void Box(float x,float y,float z,float w,float h,float d,Color c,Coat coat=Coat.Timber)
            =>Prism(new(x,y,z),X*(w*.5f),Y*(h*.5f),Z*(d*.5f),c,coat);
        void Beam(Vector3 a,Vector3 b,float w,float d,Color c,Coat coat=Coat.Timber)
        {
            var axis=(b-a).Normalized();
            var across=(Math.Abs(axis.Z)<.99f?axis.Cross(Z):axis.Cross(Y)).Normalized();
            Prism((a+b)*.5f,across*(w*.5f),(b-a)*.5f,across.Cross(axis)*(d*.5f),c,coat);
        }
        // Rounded metalwork, pottery, cut stone and produce all use the same revolved profiles.
        void Turn(Vector3 a,Vector3 b,float r,float end,Color c,Coat coat=Coat.Iron,int sides=10,bool cap=true,bool inner=false)
        {
            var axis=(b-a).Normalized();
            var e=axis.Cross(Math.Abs(axis.Z)<.99f?Z:X).Normalized();var f=axis.Cross(e);
            Vector3 Radial(int i)=>e*Mathf.Cos(Mathf.Tau*i/sides)+f*Mathf.Sin(Mathf.Tau*i/sides);
            for(int i=0;i<sides;i++){
                var l=Radial(i);var q=Radial(i+1);
                Panel(coat,c,inner?-l-q:l+q,a+l*r,a+q*r,b+q*end,b+l*end);
                if(!cap)continue;
                if(end>0)Panel(coat,c,axis,b,b+l*end,b+q*end);
                if(r>0)Panel(coat,c,-axis,a,a+l*r,a+q*r);
            }
        }
        void Round(Vector3 p,float r,float h,Color c){
            const int bands=5,sides=8;
            Vector3 n(float u,float v)=>new(MathF.Cos(u)*MathF.Cos(v),MathF.Sin(v),MathF.Sin(u)*MathF.Cos(v));
            Vector3 Pos(Vector3 normal)=>p+new Vector3(normal.X*r,normal.Y*h,normal.Z*r);
            for(int i=0;i<bands;i++)for(int j=0;j<sides;j++){
                float u=Mathf.Tau*j/sides,v=Mathf.Pi*(i/(float)bands-.5f);
                var a=n(u,v);var b=n(u+Mathf.Tau/sides,v);
                var d=n(u,v+Mathf.Pi/bands);var e=n(u+Mathf.Tau/sides,v+Mathf.Pi/bands);
                if(i==0){a=d;d=b;}
                Panel(Coat.Lime,c,a+b+e,Pos(a),Pos(b),Pos(e),i==0||i==bands-1?null:Pos(d),.87f);
            }
        }

        // Overlapping ceramic rows, weathered eaves, ridge caps and zinc downpipes.
        void Roof(float w,float d,float eave,float rise,Color colour,bool gutter=true,bool patina=false,bool slate=false)
        {
            float a=w*.5f,b=d*.5f;
            var shell=slate?Coat.Slate:Coat.Tile;
            int rows=(int)Math.Ceiling(Math.Sqrt(b*b+rise*rise)/(slate?.256:.34));
            int count=(int)Math.Ceiling(w/(slate?.264:.206));
            float spacing=w/count;
            foreach(int side in new[]{-1,1}){
                Vector3 ridge=Y*(eave+rise),edge=new(0,eave,b*side);
                var n=new Vector3(0,b,rise*side).Normalized();
                Prism((edge+ridge)*.5f-n*.048f,X*a,(ridge-edge)*.5f,n*.055f,old,Coat.Timber);
                Box(0,eave-.07f,b*side,w,.16f,.098f,timber);
                for(int row=0;row<rows;row++){
                    var lo=edge.Lerp(ridge,(float)row/rows)+n*.035f;
                    var hi=edge.Lerp(ridge,(float)(row+1)/rows)+n*.014f;
                    bool shifted=slate&&(row&1)!=0;
                    for(int i=0;i<count+(shifted?1:0);i++){
                        float x=-a+(i-(shifted?.5f:0))*spacing;
                        // Split slate comes from one quarry. Keep each course close in tone.
                        Color clay=Vary(colour,slate?.055f:.12f);
                        if(patina){
                            // Mineral staining along the drip edge and at overlaps.
                            float wear=.35f+.29f*MathF.Sin(i*.51f+row*.89f)+.22f*MathF.Cos(i*.87f-row*.94f);
                            clay=clay.Lerp(new Color("645440"),Math.Max(0,wear)*(slate?row==0?.46f:.15f:row==0?.79f:.38f));
                        }
                        float start=Math.Max(x,-a),finish=Math.Min(x+spacing,a);
                        Pantile(lo,hi,n,start,finish-start,clay,patina,row,i,shell);
                    }
                }
                foreach(int dir in new[]{-1,1})
                    Beam(edge+X*(dir*a),ridge+X*(dir*a),.155f,.11f,old);
                if(gutter){
                    float z=(b+.094f)*side;
                    Turn(new(-a,eave-.067f,z),new(a,eave-.067f,z),.066f,.066f,zinc,Coat.Iron,8);
                    float px=(a-.53f)*side;
                    var knee=new Vector3(px,eave-.34f,z-side*.44f);
                    Turn(new(px,eave-.063f,z),knee,.047f,.047f,zinc);
                    Turn(knee,new(px,.12f,knee.Z),.047f,.047f,zinc);
                    Drainage(a,eave,z,side,knee);
                    for(float y=.58f;y<eave-.33f;y+=1.24f)Turn(new(px,y,knee.Z),new(px,y+.055f,knee.Z),.059f,.059f,iron);
                }
            }
            int beginning=surfaces[shell].indices.Count;
            int caps=(int)Math.Ceiling(w/CapLength);
            float top=eave+rise+CapLift;
            for(int i=0;i<caps;i++){
                float x=-a+i*w/caps;
                Turn(new(x,top,0),new(x+w/caps,top,0),CapStart,CapEnd,Vary(colour),shell,10);
            }
            var roof=surfaces[shell];
            // The ridge stays intact across both roof pitches at every distance.
            for(int i=beginning;i<roof.indices.Count;i++){
                roof.far.Add(roof.indices[i]);
                roof.silhouette.Add(roof.indices[i]);
            }
        }
        void Window(float x,float y,float width,float height,Color paint,bool shutters,bool flowers=false)
        {
            Box(x,y,.035f,width+.18f,height+.18f,.084f,old);
            Box(x,y,.087f,width+.09f,height+.084f,.064f,chalk);
            // The dark lower pane and sky-lit transom reflect a different part of the landscape.
            Panel(Coat.Pane,new Color("688591"),Z,new(x-width/2,y-height/2,.132f),
                new(x+width/2,y-height/2,.132f),new(x+width/2,y+height/2,.132f),new(x-width/2,y+height/2,.132f),.32f);
            Box(x,y,.158f,.043f,height,.04f,chalk);
            Box(x,y+.15f,.158f,width,.038f,.04f,chalk);
            Box(x,y-height*.5f-.085f,.12f,width+.32f,.11f,.285f,stone,Coat.Lime);
            Box(x,y+height*.5f+.106f,.082f,width+.26f,.09f,.19f,timber);
            if(shutters)foreach(int side in new[]{-1,1}){
                float at=x+side*(width*.5f+.281f);
                Box(at,y,.051f,.365f,height+.086f,.08f,Tone(paint,.66f));
                for(int k=-1;k<=1;k++)Box(at+k*.115f,y,.094f,.109f,height+.052f,.025f,Vary(paint));
                foreach(float f in new[]{-.365f,.365f})Box(at,y+height*f,.114f,.385f,.068f,.026f,paint);
            }
            if(!flowers)return;
            float box=y-height*.5f;
            Box(x,box-.047f,.232f,width+.046f,.178f,.197f,timber);
            Box(x,box+.032f,.232f,width+.11f,.051f,.24f,oak);
            for(int j=0;j<7;j++){
                var p=new Vector3(x+(j-3)*width*.137f,box+Rand(.099f,.156f),.244f+Rand(-.045f,.058f));
                Round(p,.093f,.082f,Vary(new Color("657838"),.17f));
                Blossom(p+Y*.078f+Z*Rand(.02f,.075f),.063f,Vary(j%3==0?chalk:new Color("c6433c")),j*1.7f);
            }
        }
        // The narrow trellis is part of the facade. It never yields harvestable goods.
        void Trellis(float x,float y,float tilt)
        {
            foreach(float side in new[]{-1f,1f})Box(x+side*.093f,y*.48f,.093f,.028f,y*.954f,.03f,timber);
            for(float pos=.33f;pos<y;pos+=.249f)Box(x,pos,.119f,.281f,.027f,.036f,timber);
            for(int vine=0;vine<3;vine++){
                Vector3 p=new(x,.061f,.147f);
                int nodes=vine==0?25:17;
                for(int i=1;i<=nodes;i++){
                    float ratio=i/25f;
                    Vector3 q=new(x+MathF.Sin(ratio*12+vine*4)*.076f+tilt*ratio*ratio*ratio,
                        y*ratio,.153f+Rand(-.026f,.066f));
                    Beam(p,q,.012f,.012f,new Color("6b6433"));
                    for(int j=0;i>2&&j<4;j++){
                        Vector3 leaf=q+new Vector3((j%2==0?1:-1)*Rand(.064f,.142f),Rand(-.182f,.063f),Rand(.015f,.088f));
                        var tint=Vary(j==1?new Color("748041"):new Color("4a6431"),.195f);
                        Leaf(q,leaf,Rand(.04f,.068f),tint);
                    }
                    p=q;
                }
            }
        }
        void Door(float height,float width,Color paint,bool pane)
        {
            Box(0,height*.5f+.065f,.031f,width+.24f,height+.13f,.102f,old);
            int n=(int)MathF.Round(width/.164f);
            for(int i=0;i<n;i++)Box(-width*.5f+width*(i+.5f)/n,height*.5f,.1f,width/n-.007f,height,.062f,Vary(paint));
            Box(0,height+.106f,.105f,width+.401f,.165f,.222f,timber);
            foreach(float y in new[]{.331f,height-.16f}){
                Box(0,y,.145f,width,.104f,.048f,Tone(paint,.91f));
                Box(-width*.46f,y,.178f,.231f,.046f,.032f,iron,Coat.Iron);
            }
            if(pane){
                Box(0,1.52f,.147f,.565f,.601f,.045f,oak);
                Box(0,1.52f,.173f,.477f,.507f,.025f,window,Coat.Iron);
                Box(0,1.52f,.194f,.027f,.511f,.026f,chalk);
                Box(0,1.52f,.194f,.482f,.027f,.026f,chalk);
            }
            Turn(new(width*.365f,1,.128f),new(width*.365f,1,.207f),.061f,.037f,brass);
            Box(0,.086f,.19f,width+.47f,.172f,.39f,stone,Coat.Lime);
        }
        void Foundation(float w,float d,float y)
        {
            Box(0,y/2,0,w+.07f,y,d+.07f,Tone(stone,.7f),Coat.Lime);
            for(int k=0;k<4;k++){
                bool front=k%2==0;
                float z=(front?d:w)*.5f;
                Face(front?0:k==1?z:-z,front?k==0?z:-z:0,k);
                float span=front?w:d;
                for(int row=0;row<2;row++){
                    float a=-span*.5f;
                    while(a<span*.5f-.01f){
                        float l=Math.Min(Rand(.27f,.67f),span*.5f-a);
                        if(span*.5f-a-l<.15f)l=span*.5f-a;
                        Box(a+l*.5f,y*(row+.5f)*.5f,.025f,l-.012f,y*.5f-.014f,Rand(.068f,.092f),Vary(stone,.16f),Coat.Lime);
                        a+=l;
                    }
                }
            }
            Face();
        }
        // A small standing-seam dormer. Its side cheeks taper into the pitched roof.
        void Dormer(float x,float h,float z,Color render,Color frame)
        {
            float y=h+1.66f;
            float peak=y+.371f;
            var slate=new Color("4c5d5e");
            Box(x,h+1.089f,z-.057f,1.22f,1.142f,.114f,render,Coat.Lime);
            Panel(Coat.Lime,render,Z,new(x-.61f,y,z),new(x+.61f,y,z),new(x,peak,z));
            for(int side=-1;side<=1;side+=2){
                float at=x+side*.61f;
                Panel(Coat.Lime,render,X*side,new(at,h+.5f,z),new(at,y,z),new(at,y,.33f));
                Box(at,h+1.108f,z,.083f,1.12f,.101f,frame);
                var edge=new Vector3(x+side*.707f,y,z+.189f);
                var tip=new Vector3(x,peak,z+.189f);
                var rail=edge-tip;
                Prism((edge+tip)*.5f-Z*.994f,rail*.5f,Y*.042f,Z*.995f,slate,Coat.Iron);
                Beam(edge,tip,.091f,.091f,old);
                for(int seam=1;seam<=3;seam++){
                    var p=tip+rail*(seam*.313f)+Y*.042f;
                    Beam(p,p-Z*1.964f,.026f,.018f,Tone(slate,1.25f),Coat.Iron);
                }
            }
            Box(x,y-.054f,z,1.246f,.103f,.091f,frame);
            Box(x,h+1.159f,z+.015f,.79f,.829f,.043f,old);
            Box(x,h+1.159f,z+.043f,.694f,.736f,.024f,chalk);
            Panel(Coat.Iron,reflect,Z,new(x-.303f,h+.853f,z+.069f),new(x+.303f,h+.853f,z+.069f),
                new(x+.303f,h+1.479f,z+.069f),new(x-.303f,h+1.479f,z+.069f),.343f);
            Box(x,h+1.159f,z+.069f,.034f,.675f,.033f,chalk);
            Box(x,h+1.159f,z+.069f,.651f,.037f,.034f,chalk);
            Turn(new(x,peak,z+.21f),new(x,peak,.056f),.051f,.048f,slate,Coat.Iron,9);
        }
        // Wrought-iron bracket, brass edge and a carved wheat sheaf for the village inn.
        void InnSign(float z)
        {
            var black=new Color("2a3333");
            var gold=new Color("eab561");
            var board=new Color("30463f");
            Box(0,4.629f,z+.236f,.138f,.088f,.474f,black,Coat.Iron);
            Box(0,4.46f,z+.077f,.142f,.388f,.112f,black,Coat.Iron);
            Beam(new(0,4.303f,z+.098f),new(0,4.623f,z+.416f),.066f,.065f,black,Coat.Iron);
            float front=z+.425f;
            Turn(new(-.565f,4.643f,front),new(.565f,4.643f,front),.029f,.029f,black);
            foreach(int side in new[]{-1,1}){
                Turn(new(.563f*side,4.64f,front),new(.625f*side,4.64f,front),.051f,.031f,gold);
                Turn(new(.324f*side,4.625f,front),new(.324f*side,4.179f,front),.019f,.019f,black);
            }
            Turn(new(0,3.911f,front-.069f),new(0,3.911f,front),.555f,.556f,old,Coat.Timber,28);
            Turn(new(0,3.911f,front),new(0,3.911f,front+.037f),.536f,.526f,gold,Coat.Iron,28);
            Turn(new(0,3.911f,front+.037f),new(0,3.911f,front+.062f),.486f,.482f,board,Coat.Timber,28);
            for(int stalk=-1;stalk<=1;stalk++){
                var foot=new Vector3(-stalk*.115f,3.575f,front+.079f);
                var top=new Vector3(stalk*.249f,4.24f-Math.Abs(stalk)*.125f,front+.079f);
                var along=(top-foot).Normalized();
                var across=along.Cross(Z);
                Turn(foot,top,.015f,.011f,gold,Coat.Iron,6);
                for(int j=0;j<4;j++)foreach(int side in new[]{-1,1}){
                    var p=top-along*(j*.066f+.084f);
                    var other=p+across*(side*.065f)+along*.081f;
                    Turn(p,other,.031f,.008f,gold,Coat.Iron,7);
                }
            }
            Box(0,3.735f,front+.098f,.195f,.061f,.033f,brass,Coat.Iron);
        }
        void GardenPot(float x,float z,Color petals)
        {
            var clay=new Color("ab6241");
            Crock(new(x,0,z),.193f,.343f,clay);
            for(int i=0;i<16;i++){
                float angle=i*2.39f;
                var p=new Vector3(x,.334f,z);
                var dir=new Vector3(Mathf.Cos(angle),0,Mathf.Sin(angle));
                Lamina(p,p+dir*Rand(.135f,.208f)+Y*Rand(.063f,.29f),Y+dir*.43f,.049f,Vary(new Color("596f37")),false);
                if(i%2==0){
                    var tip=p+dir*.125f+Y*Rand(.168f,.351f);
                    Beam(p,tip,.009f,.009f,new Color("688140"));
                    Blossom(tip,.059f,Vary(petals),angle);
                }
            }
        }
        // Cascades rooted inside the railing or sill. Leaves do not extend into a path cell.
        void Garland(float x,float y,float z,float w,float drop,Color petals)
        {
            var baseColour=new Color("465c29");
            int stems=(int)(w/.135f);
            for(int j=0;j<stems;j++){
                float at=x-w*.5f+w*(j+.5f)/stems;
                var start=new Vector3(at,y,z);
                var last=start;
                float length=drop*Rand(.44f,1);
                for(int i=1;i<=5;i++){
                    var p=start+new Vector3(Mathf.Sin(i+j)*.043f,-length*i/5,.04f*Mathf.Sin(Mathf.Pi*i/5));
                    Beam(last,p,.011f,.011f,baseColour);
                    for(int side=-1;side<=1;side+=2){
                        var tint=Vary(i==1?new Color("799144"):baseColour,.19f);
                        Lamina(p,p+new Vector3(side*Rand(.046f,.119f),Rand(-.101f,.056f),Rand(.023f,.047f)),Z+Y*.42f,.043f,tint,false);
                    }
                    if(i==1||i==3&&j%2==0){
                        var flower=p+new Vector3(.027f*MathF.Cos(j),.061f*MathF.Sin(j*5.13f),.063f);
                        Beam(p,flower,.005f,.005f,baseColour);
                        Coneflower(flower,(Z+Y*.317f).Normalized(),.052f,Vary(petals),7,j*1.56f+i);
                    }
                    last=p;
                }
            }
        }
        void CottageBench(float z,float side)
        {
            float x=side*1.423f;
            foreach(int k in new[]{-1,1}){
                float at=x+.63f*k;
                Box(at,.463f,z+.152f,.093f,.918f,.085f,old);
                Box(at,.231f,z+.422f,.085f,.456f,.085f,timber);
                Box(at,.401f,z+.301f,.092f,.081f,.377f,timber);
            }
            for(int k=0;k<3;k++){
                Box(x,.481f,z+.18f+.117f*k,1.548f,.064f,.108f,Vary(oak));
                Box(x,.688f+k*.094f,z+.202f,1.548f,.079f,.046f,Vary(timber));
            }
        }
        // The small cottage has recessed openings. The six panes sit behind a
        // limewashed reveal, with a folded curtain between the mullions and glass.
        void CottageWall(float span,float h,bool front,bool flowers,Color paint,Color plaster)
        {
            const float top=2.025f,bottom=.945f;
            float spanX=front?1.54f:.932f;
            float half=front?.436f:.391f;
            void Wall(float l,float r,float lo,float hi,float shadow)
                =>Panel(Coat.Mineral,plaster,Z,new(l,lo,0),new(r,lo,0),new(r,hi,0),new(l,hi,0),shadow);
            Wall(-span/2,span/2,.443f,bottom,.77f);
            Wall(-span/2,span/2,top,h,.98f);
            Wall(-span/2,-spanX-half,bottom,top,.97f);
            Wall(spanX+half,span/2,bottom,top,.97f);
            Wall(-spanX+half,spanX-half,bottom,top,.97f);
            Box(0,.485f,.032f,span-.168f,.058f,.092f,Vary(stone),Coat.Mineral);
            foreach(int wing in new[]{-1,1}){
                float x=wing*spanX;
                Box(x,1.485f,-.175f,2*half+.045f,1.10f,.034f,new Color("4a676b"),Coat.Pane);
                foreach(int dir in new[]{-1,1}){
                    float edge=x+dir*half;
                    Box(edge+dir*.025f,1.485f,-.071f,.058f,1.098f,.162f,Tone(plaster,.81f),Coat.Mineral);
                    Box(edge-dir*.018f,1.485f,-.023f,.047f,1.086f,.056f,chalk);
                    // Tied linen drapes. Their edges taper towards the middle.
                    Vector3 Cloth(int j,float y,float amount)=>new(edge-dir*(.014f+amount*j/6),y,-.115f+.014f*(j%2));
                    for(int i=0;i<6;i++){
                        var linen=Tone(new Color("bdaf95"),i%2==0?.93f:.68f);
                        var p=Cloth(i,1.354f,.081f);
                        var q=Cloth(i+1,1.354f,.081f);
                        Panel(Coat.Linen,linen,Z,p,q,Cloth(i+1,top,.287f),Cloth(i,top,.287f),.71f);
                        Panel(Coat.Linen,linen,Z,Cloth(i,bottom,.211f),Cloth(i+1,bottom,.211f),q,p,.52f);
                    }
                    Box(x,1.485f+dir*.526f,-.026f,half*2,.056f,.062f,chalk);
                    Box(x,1.485f+dir*.168f,-.009f,half*2,.028f,.043f,chalk);
                    if(!front)continue;
                    // Each shutter clears both the window reveal and the door jamb.
                    float at=edge+dir*.248f;
                    for(int j=-1;j<=1;j++)
                        Box(at+j*.118f,1.484f,.04f,.113f,1.083f,.056f,Vary(paint,.109f));
                    foreach(int k in new[]{-1,1}){
                        float y=1.485f+k*.382f;
                        Box(at,y,.08f,.361f,.085f,.039f,Vary(paint));
                        Box(at-dir*.10f,y,.106f,.213f,.032f,.018f,iron,Coat.Iron);
                        Turn(new(edge+dir*.044f,y-.064f,.098f),new(edge+dir*.044f,y+.064f,.098f),.013f,.013f,iron,Coat.Iron,6);
                    }
                    Beam(new(at-dir*.134f,1.139f,.084f),new(at+dir*.134f,1.834f,.084f),.056f,.031f,Vary(paint));
                }
                Panel(Coat.Glass,new Color("9bb2bf"),Z,new(x-half,bottom,-.06f),new(x+half,bottom,-.06f),
                    new(x+half,top,-.06f),new(x-half,top,-.06f),.29f);
                Box(x,1.485f,.003f,.047f,1.045f,.058f,chalk);
                Box(x,bottom-.052f,.025f,half*2+.171f,.103f,.381f,Vary(stone),Coat.Mineral);
                Box(x,top+.064f,-.018f,half*2+.274f,.128f,.281f,Vary(timber));
                if(!flowers)continue;
                // Tapered clay window box, iron brackets and trailing flowers.
                Box(x,.931f,.195f,.821f,.156f,.203f,new Color("a75b3b"),Coat.Mineral);
                Box(x,1.006f,.194f,.868f,.049f,.244f,new Color("bc6c4a"),Coat.Mineral);
                Box(x,1.032f,.189f,.768f,.01f,.174f,shadow);
                foreach(int k in new[]{-1,1}){
                    float u=x+.277f*k;
                    Box(u,.797f,.171f,.047f,.05f,.347f,iron,Coat.Iron);
                    Box(u,.894f,.329f,.045f,.218f,.028f,iron,Coat.Iron);
                    Beam(new(u,.631f,.011f),new(u,.791f,.276f),.038f,.032f,iron,Coat.Iron);
                }
                for(int j=0;j<20;j++){
                    var root=new Vector3(x+Rand(-.35f,.35f),1.032f,Rand(.139f,.258f));
                    var bud=root+new Vector3(Rand(-.079f,.079f),Rand(.08f,.226f),Rand(.012f,.116f));
                    var stem=Vary(new Color("536835"),.213f);
                    Beam(root,bud,.006f,.006f,stem);
                    for(int i=0;i<3;i++){
                        float angle=i*2.35f+j;
                        var leaf=root.Lerp(bud,.18f+i*.21f);
                        Leaf(leaf,leaf+new Vector3(.087f*Mathf.Cos(angle),Rand(-.038f,.074f),.08f*Mathf.Sin(angle)),.037f,Vary(stem));
                    }
                    if(j%2==0){
                        var petals=Vary(j%6==0?chalk:new Color("be3941"));
                        for(int i=0;i<5;i++){
                            float a=i*Mathf.Tau/5+j;
                            Leaf(bud,bud+new Vector3(Mathf.Cos(a)*.047f,Mathf.Sin(a)*.044f,.017f),.019f,petals);
                        }
                        Round(bud+Z*.013f,.011f,.013f,brass);
                    }
                }
            }
        }
        void CottageDoor(Color paint)
        {
            const float width=.94f;
            Door(2.121f,width,paint,true);
            Box(0,1.52f,.187f,.466f,.503f,.003f,new Color("304648"),Coat.Pane);
            // Recessed lower panel, brass handle and iron kick strip.
            foreach(int side in new[]{-1,1}){
                Box(side*.361f,.735f,.145f,.053f,.693f,.034f,Tone(paint,1.126f));
                Box(0,.735f+side*.343f,.145f,.767f,.066f,.034f,Tone(paint,1.126f));
                float y=side>0?1.962f:.33f;
                for(int i=0;i<3;i++)Turn(new(-.527f+i*.089f,y,.194f),new(-.527f+i*.089f,y,.204f),.009f,.009f,brass,Coat.Iron,6);
            }
            Box(0,.226f,.134f,width,.074f,.029f,iron,Coat.Iron);
            Turn(new(.344f,1,.213f),new(.201f,1,.213f),.017f,.023f,brass);
            Box(.344f,.923f,.168f,.072f,.172f,.016f,iron,Coat.Iron);
            Box(0,.034f,.444f,1.267f,.068f,.189f,new Color("a7947b"),Coat.Mineral);
            // Folded zinc drip cover fixed to a pair of small knee braces.
            var joint=new Vector3(0,2.426f,.065f);
            var span=new Vector3(0,-.157f,.424f);
            Prism(joint+span*.5f,X*.778f,Y*.032f,span*.5f,zinc,Coat.Iron);
            for(int j=-2;j<=2;j++){
                var p=joint+X*(j*.365f)+Y*.037f;
                Beam(p,p+span,.019f,.019f,iron,Coat.Iron);
            }
            foreach(int k in new[]{-1,1})
                Beam(new(k*.612f,2.053f,.023f),new(k*.612f,2.241f,.399f),.066f,.066f,timber);
        }
        // Volumes stay inside the plot. The entrance faces +Z, aligned with the door cell.
        static readonly Color graphite=new("34444f"), aluminium=new("b6cad2"), concrete=new("c8c9c4");
        void Glazing(float x,float low,float width,float height,int lights,float offset=.06f)
        {
            float y=low+height*.5f;
            Box(x,y,offset,width+.1f,height+.1f,.099f,graphite,Coat.Iron);
            var glass=new Color("3b5f6e");
            float bay=width/lights;
            for(int i=0;i<lights;i++){
                float at=x-width*.5f+bay*(i+.5f);
                Box(at,y,offset+.056f,bay-.044f,height,.013f,Vary(glass,.13f),Coat.Pane);
                // Recessed blind behind the reflected sky.
                float l=at-bay*.5f+.027f,z=offset+.064f;
                for(int blind=0;blind<2;blind++){
                    float yBlind=low+height-.041f-.078f*blind;
                    Box(at,yBlind,z+.008f,bay-.044f,.058f,.009f,new("716865"),Coat.Linen);
                }
                if(i==0)for(int j=0;j<4;j++)
                    Box(l+.027f+j*.042f,y,z+.004f,.041f,height,.004f,Vary(new("a29987"),.11f),Coat.Linen);
            }
            Box(x,low-.059f,offset+.026f,width+.17f,.042f,.193f,aluminium,Coat.Iron);
        }
        void Cladding(float x,float bottom,float top,float span,Color cedar){
            float h=top-bottom;
            int n=(int)Math.Ceiling(span/.121f);
            Box(x,top-h/2,.016f,span,h,.03f,Tone(cedar,.35f));
            for(int j=0;j<n;j++)
                Box(x+span*((j+.5f)/n-.5f),top-h/2,.046f,span/n-.014f,h,.061f,Vary(cedar,.13f));
        }
        void StandingSeam(float w,float d,float level,float slope,Color metal)
        {
            // The orthogonal cross section runs continuously to the gutter.
            Vector3 axis=Z+Y*slope,normal=(Y-Z*slope).Normalized();
            Vector3 pivot=Y*level;
            Prism(pivot,X*(w*.5f),normal*.082f,axis*(d*.5f),metal,Coat.Iron);
            int ribs=(int)Math.Ceiling(w/.433f);
            for(int i=0;i<=ribs;i++){
                float x=(i/(float)ribs-.5f)*w;
                Prism(pivot+X*x+normal*.092f,X*.013f,normal*.022f,axis*(d*.5f),Tone(metal,1.32f),Coat.Iron);
            }
            foreach(int k in new[]{-1,1}){
                Prism(pivot+axis*(k*d*.5f),X*(w*.5f),normal*.113f,axis*.024f,graphite,Coat.Iron);
                Prism(pivot+axis*(k*d*.5f)-Y*.123f,X*(w*.5f-.08f),normal*.027f,axis*.042f,new("d19a68"),Coat.Timber);
            }
            var back=pivot-axis*(d*.5f)-Y*.067f;
            Turn(back-X*(w*.5f),back+X*(w*.5f),.061f,.061f,graphite);
            var pipe=back+X*(w*.5f-.447f);
            Turn(pipe,pipe with{Y=.12f},.047f,.047f,graphite);
        }
        public void Home(float w,float d,int variant,bool modest,bool inn)
        {
            var cedar=new Color(new[]{"c78a52","b78156","a76d49","c69669","aa845f"}[variant]);
            var plaster=new Color(new[]{"e0dfd4","dcdad4","cfdbda","dbd2c5","cbd4da"}[variant]);
            var accent=inn?new Color("137674"):new Color(new[]{"16756e","466773","405256","a75238","416f68"}[variant]);
            bool upper=inn||!modest&&variant%2==1;
            float width=w-.86f,depth=d-1.42f,ex=width*.5f,ez=depth*.5f;
            const float floor=.225f;
            float h=inn?3.13f:2.86f;
            float slope=upper?0:modest?.139f:.086f;
            Box(0,.098f,0,width+.07f,.29f,depth+.045f,concrete,Coat.Mineral);
            Box(0,(floor+h)/2,0,width,h-floor,depth,plaster,Coat.Lime);
            if(!upper){
                for(int k=-1;k<=1;k+=2)
                    Panel(Coat.Lime,plaster,X*k,new(k*ex,h,-ez),new(k*ex,h,ez),new(k*ex,h+2*ez*slope,ez));
                Box(0,h+ez*slope,ez-.022f,width,2*ez*slope,.044f,plaster,Coat.Lime);
            }
            foreach(int i in new[]{0,1,2,3}){
                bool wide=i%2==0;
                Face(wide?0:i==1?ex:-ex,wide?i==0?ez:-ez:0,i);
                float span=wide?width:depth;
                if(i==0){
                    float entry=inn?.02f:.51f;
                    Cladding(entry-.05f,floor,h+2*slope*ez-.015f,1.75f,cedar);
                    Box(entry,1.309f,.117f,1.055f,2.188f,.105f,graphite,Coat.Iron);
                    Box(entry,1.3f,.174f,.92f,2.116f,.023f,accent,Coat.Iron);
                    Glazing(entry-.205f,.502f,.246f,1.645f,1,.141f);
                    Box(entry+.333f,1.248f,.227f,.032f,.486f,.062f,aluminium,Coat.Iron);
                    Box(entry-.71f,1.414f,.119f,.134f,.292f,.084f,graphite,Coat.Iron);
                    Box(entry-.71f,1.449f,.163f,.099f,.129f,.015f,aluminium,Coat.Iron);
                    float left=entry-.925f+span*.5f-.54f,right=span*.5f-entry-1.36f;
                    Glazing(-span*.5f+.273f+left*.5f,.462f,left,1.823f,left>2?3:2);
                    Glazing(span*.5f-.265f-right*.5f,inn?.462f:.855f,right,inn?1.823f:1.43f,inn?3:1);
                    Box(0,.061f,.418f,span-.119f,.122f,.567f,concrete,Coat.Mineral);
                    for(int j=0;j<6;j++)
                        Box(0,.161f,.063f+.09f*j,span-.155f,.079f,.084f,Vary(cedar));
                    Box(0,2.576f,.321f,span+.066f,.129f,.685f,inn?accent:graphite,Coat.Iron);
                    Box(0,2.505f,.322f,span-.054f,.034f,.619f,cedar);
                    if(inn){
                        Box(0,2.688f,.636f,span,.307f,.079f,accent,Coat.Iron);
                        for(int j=0;j<4;j++)
                            Box(-span*.5f+.23f+.129f*j,2.69f,.679f,.069f,.208f,.02f,plaster,Coat.Lime);
                    }
                    GardenPot(-ex+.31f,.401f,new("f6784e"));GardenPot(ex-.354f,.417f,new("fcbe36"));
                    if(!inn){
                        Box(-1.449f,.332f,.374f,1.236f,.395f,.359f,graphite,Coat.Iron);
                        Garland(-1.449f,.54f,.523f,1.115f,.168f,new("f96473"));
                    }
                }else{
                    Cladding(-span*.313f,floor,h-.019f,.372f*span,cedar);
                    Glazing(.146f*span,inn?.483f:.805f,.503f*span,inn?1.938f:1.49f,wide||inn?3:2);
                    if(i==2)Glazing(-.302f*span,.943f,.678f,1.32f,1,.103f);
                }
            }
            Face();
            if(upper){
                Box(0,h+.029f,0,width+.369f,.18f,depth+.382f,graphite,Coat.Iron);
                float fw=width-.525f,fd=depth-.754f;
                Box(.16f,h+1.482f,-.329f,fw,2.75f,fd,plaster,Coat.Lime);
                for(int i=0;i<4;i++){
                    bool wide=i%2==0;
                    Face(.16f+(wide?0:i==1?fw/2:-fw/2),-.329f+(wide?i==0?fd/2:-fd/2:0),i);
                    float span=wide?fw:fd;
                    Cladding(-span*.318f,h+.131f,h+2.848f,.33f*span,cedar);
                    Glazing(-span*.308f,h+.638f,.225f*span,1.718f,inn?2:1,.096f);
                    Glazing(span*.163f,h+.346f,.489f*span,2.038f,inn?4:2);
                    if(i==0){
                        Box(0,h+.151f,.578f,fw+.187f,.184f,1.222f,plaster,Coat.Lime);
                        Box(0,h+.741f,1.142f,fw,1,.026f,new("82b8b8"),Coat.Glass);
                        Box(0,h+1.234f,1.142f,fw+.048f,.047f,.044f,graphite,Coat.Iron);
                        for(int n=0;n<=4;n++)Box(fw*(n*.25f-.5f),h+.735f,1.142f,.038f,1,.046f,graphite,Coat.Iron);
                        foreach(int k in new[]{-1,1}){
                            Box(k*fw*.5f,h+.741f,.579f,.023f,1,1.132f,new("82b8b8"),Coat.Glass);
                            Box(k*fw*.5f,h+1.234f,.579f,.044f,.047f,1.148f,graphite,Coat.Iron);
                        }
                    }
                }
                Face(.16f,-.329f);
                StandingSeam(fw+.468f,fd+.513f,h+2.942f,0,new("53636c"));
            }else StandingSeam(width+.562f,depth+.735f,h+ez*slope+.082f,slope,new(modest?"495c67":"596671"));
            Face();
        }
        void Chimney(float x,float z,float y)
        {
            Box(x,y+.825f,z,.615f,1.65f,.559f,Tone(stone,.87f),Coat.Lime);
            for(int j=0;j<7;j++){
                for(int k=-1;k<=1;k+=2){
                    Box(x+k*.148f,y+.72f+j*.14f,z,.289f,.127f,.582f,Vary(new Color("9b6147")),Coat.Lime);
                }
            }
            Box(x,y+1.732f,z,.714f,.104f,.682f,stone,Coat.Lime);
            foreach(float at in new[]{-.151f,.151f}){
                Turn(new(x+at,y+1.732f,z),new(x+at,y+1.99f,z),.113f,.1f,tile,Coat.Lime);
                Turn(new(x+at,y+1.98f,z),new(x+at,y+2.037f,z),.121f,.121f,tile,Coat.Lime);
                Turn(new(x+at,y+2.037f,z),new(x+at,y+2.041f,z),.089f,.089f,shadow,Coat.Lime,10,false);
                Panel(Coat.Lime,shadow,Y,new(x+at-.065f,y+2.041f,z-.065f),new(x+at+.065f,y+2.041f,z-.065f),
                    new(x+at+.065f,y+2.041f,z+.065f),new(x+at-.065f,y+2.041f,z+.065f));
            }
        }
        // Slatted door assembly shared by all sizes of garden store.
        public void Shed()
        {
            Box(0,.058f,.151f,2.911f,.116f,.359f,concrete,Coat.Mineral);
            Box(0,1.264f,.086f,2.631f,2.388f,.1f,graphite,Coat.Iron);
            var paint=new Color("496a66");
            for(int j=0;j<14;j++){
                float h=.212f+j*.158f;
                Box(0,h,.148f,2.471f,.15f,.064f,Vary(paint,.047f),Coat.Iron);
                Box(0,h+.062f,.182f,2.47f,.013f,.009f,Tone(paint,1.31f),Coat.Iron);
            }
            Glazing(0,1.621f,2.205f,.262f,4,.216f);
            foreach(int k in new[]{-1,1})
                Box(k*1.272f,1.211f,.174f,.109f,2.293f,.079f,aluminium,Coat.Iron);
            Box(0,.72f,.2f,.37f,.066f,.068f,graphite,Coat.Iron);
            Box(0,2.408f,.144f,2.746f,.131f,.203f,graphite,Coat.Iron);
        }
        // The entire run is part of the footprint. Its floor is the landscape at y=0.
        // The flock, nest contents and troughs are attached separately by the world view.
        public void Coop()
        {
            // The litter is slightly above the foundation and follows
            // the yard's orientation. Keep the hatch and gate clear.
            Panel(Coat.Run,new Color("81562e"),Y,new(-2.87f,.007f,-2.36f),new(2.87f,.007f,-2.36f),
                new(2.87f,.007f,2.36f),new(-2.87f,.007f,2.36f));
            const float x=2.515f, rear=-2.251f, front=-.804f, eave=CoopEave;
            var red=new Color("c95032");
            var trim=new Color("e6dac1");
            var slate=new Color("424d54");
            Box(0,1.04f,-1.527f,2*x,1.65f,front-rear,shadow);
            foreach(int side in new[]{-1,1}){
                float end=side*x;
                for(int p=-1;p<=1;p++)
                    Box(p*x,.157f,-1.53f+side*.65f,.208f,.314f,.19f,stone,Coat.Lime);
                // Narrow gable, timber bracing and a louvred vent on each end.
                Face(end,-1.527f,side);
                Box(0,1.07f,0,1.478f,1.615f,.076f,red);
                Panel(Coat.Timber,red,Z,new(-.74f,eave,.032f),new(.74f,eave,.032f),new(0,2.52f,.032f));
                Box(0,1.75f,.05f,1.493f,.11f,.068f,trim);
                Box(0,1.19f,.065f,.621f,.59f,.08f,trim);
                for(int row=0;row<5;row++)
                    Prism(new(0,.977f+row*.102f,.121f),X*.269f,new(0,.051f,-.023f),new(0,.011f,.023f),old,Coat.Timber);
                Face(0,side>0?front:rear,side>0?0:2);
                Weatherboards(x,red);
                foreach(int dir in new[]{-1,1}){
                    Box(dir*x,1.052f,.05f,.114f,1.624f,.105f,trim);
                    float pane=dir*1.526f;
                    Window(pane,1.034f,1.079f,.772f,red,false);
                    foreach(float jamb in new[]{-.519f,.519f}){
                        Box(pane+jamb,1.034f,.141f,.059f,.858f,.054f,Vary(chalk,.13f));
                        for(int j=0;j<2;j++)Box(pane+jamb,.797f+.452f*j,.171f,.048f,.058f,.024f,iron,Coat.Iron);
                    }
                    if(side>0&&dir<0){
                        Climber(-2.246f,1.72f,1,new("f9d8bd"));
                        Climber(-1.961f,.89f,1,new("ffc4b7"));
                    }
                }
                Box(0,1.795f,.067f,5.17f,.11f,.083f,trim);
                if(side>0)ZincPail(new(-1.414f,0,.343f));
                Box(0,.266f,.081f,5.195f,.143f,.111f,old);
                if(side<0){
                    Box(0,.958f,.064f,1.097f,1.276f,.045f,trim);
                    for(int i=-2;i<=2;i++)Box(i*.195f,.938f,.091f,.19f,1.148f,.042f,Vary(timber));
                    foreach(float y in new[]{.501f,1.42f})Box(-.346f,y,.124f,.373f,.056f,.032f,iron,Coat.Iron);
                    Box(.344f,.947f,.137f,.178f,.077f,.033f,brass,Coat.Iron);
                }
            }
            Face(0,CoopRidge);
            Roof(CoopSpan,1.73f,eave,CoopRise,slate,true,true,true);
            // Raised sliding pop door, open hatch and a cleated ramp.
            Face(0,front);
            Box(0,.66f,.075f,.603f,.664f,.077f,new Color("211a14"));
            for(int j=-2;j<=2;j++)Box(j*.11f,1.346f,.1f,.106f,.647f,.045f,Vary(oak));
            foreach(int side in new[]{-1,1}){
                Box(side*.327f,.991f,.125f,.081f,1.386f,.076f,trim);
                Box(0,1.344f+side*.237f,.144f,.545f,.073f,.05f,timber);
                Box(side*.197f,1.344f+side*.237f,.183f,.131f,.052f,.026f,iron,Coat.Iron);
                Turn(new(side*.392f,1.531f,.182f),new(side*.392f,1.64f,.182f),.019f,.019f,zinc,Coat.Iron,8);
            }
            Vector3 slope=new(0,-.303f,.568f),normal=new Vector3(0,.568f,.303f).Normalized();
            Vector3 start=new(0,.309f,.123f);
            Prism(start+slope*.5f,X*.328f,normal*.027f,slope*.5f,oak,Coat.Timber);
            for(int i=1;i<=5;i++)
                Prism(start+slope*(i/6f)+normal*.043f,X*.314f,normal*.019f,slope*.036f,timber,Coat.Timber);
            // Thin dark mesh leaves the birds in view at grazing camera angles.
            void RunFence(float span,int bays,int sharedEnd=0)
            {
                for(int i=0;i<=bays;i++){
                    if(sharedEnd<0&&i==0||sharedEnd>0&&i==bays)continue;
                    float post=span*((float)i/bays-.5f);
                    Box(post,.455f,0,.098f,.91f,.103f,Vary(oak));
                    Box(post,.924f,0,.108f,.041f,.111f,old);
                }
                foreach(float y in new[]{.101f,.817f})Box(0,y,-.028f,span,.079f,.066f,timber);
                var wire=new Color("636657");
                for(int i=1;i<6;i++)Box(0,.097f+i*.119f,.01f,span,.009f,.009f,wire,Coat.Iron);
                int wires=(int)MathF.Ceiling(span/.128f);
                for(int i=1;i<wires;i++)Box(span*((float)i/wires-.5f),.454f,.013f,.009f,.711f,.009f,wire,Coat.Iron);
            }
            foreach(int side in new[]{-1,1}){
                Face(side*2.88f,0,side);RunFence(4.79f,4);
                Face(side*2.70f,-2.371f,2);RunFence(.36f,1,-side);
                Face(side*1.829f,2.37f);RunFence(2.102f,2,side);
            }
            Face(0,2.37f);
            for(int j=-5;j<=5;j++)
                Box(j*.127f,.418f,0,.093f,.758f,.055f,Vary(oak));
            foreach(float y in new[]{.191f,.727f}){
                Box(0,y,.051f,1.368f,.097f,.056f,old);
                Box(-.604f,y,.092f,.371f,.052f,.029f,iron,Coat.Iron);
            }
            Beam(new(-.643f,.229f,.052f),new(.642f,.688f,.052f),.086f,.056f,timber);
            Box(.668f,.726f,.097f,.269f,.044f,.035f,brass,Coat.Iron);
            Face();
        }

        public void PreservingHouse()
        {
            const float width=4.236f,depth=2.662f,eave=2.505f,rise=1.245f;
            var plaster=new Color("f0f3e8");
            var paint=new Color("416860");
            var clay=new Color("49616c");
            Box(0,eave/2,0,width,eave,depth,plaster,Coat.Lime);
            Foundation(width,depth,.478f);
            foreach(int side in new[]{-1,1}){
                Face(side*width*.5f,0,side);
                Panel(Coat.Lime,plaster,Z,new(-depth/2,eave,0),new(depth/2,eave,0),new(0,eave+rise,0));
                foreach(int end in new[]{-1,1}){
                    float x=end*depth/2;
                    for(int course=0;course<14;course++){
                        float brick=course%2==0?.317f:.143f;
                        Box(x-end*(brick*.5f-.048f),.55f+course*.138f,.028f,brick,.126f,.137f,Vary(clay),Coat.Lime);
                        Box(x,.55f+course*.138f,.129f-brick*.5f,.113f,.126f,.347f-brick*.46f,Vary(clay),Coat.Lime);
                    }
                    Beam(new(x,eave,.058f),new(0,eave+rise*.86f,.058f),.113f,.089f,timber);
                }
                Box(0,eave-.07f,.05f,depth+.13f,.114f,.108f,old);
                Window(0,1.434f,1.004f,1.149f,paint,true);
                Window(0,2.934f,.521f,.416f,paint,false);
            }
            Face(0,-depth/2,2);
            Window(-.996f,1.455f,1.177f,.945f,paint,false);
            Window(.996f,1.455f,1.177f,.945f,paint,false);
            Face();
            Roof(4.765f,3.456f,eave,rise,clay);
            Chimney(-1.154f,-.68f,2.716f);
            Face(0,depth/2);
            Door(2.065f,1.027f,paint,true);
            Window(-1.321f,1.47f,.932f,1.041f,paint,false,true);
            GardenPot(-1.085f,.373f,new Color("e7a434"));
            // Copper canopy, folded seams and timber brackets.
            Vector3 top=new(0,2.406f,.028f),slope=new(0,-.215f,.587f);
            Prism(top+slope*.5f,X*.78f,Y*.033f,slope*.5f,paint,Coat.Iron);
            for(int j=-2;j<=2;j++){
                var seam=top+X*(j*.365f)+Y*.037f;
                Beam(seam,seam+slope,.02f,.017f,Tone(paint,1.32f),Coat.Iron);
            }
            Box(0,2.176f,.611f,1.58f,.073f,.048f,Tone(paint,1.15f),Coat.Iron);
            foreach(int side in new[]{-1,1})
                Beam(new(.67f*side,1.919f,.052f),new(.67f*side,2.172f,.521f),.052f,.052f,timber);
            // Empty stoneware and glass jars on an open drying rack. No saleable stock here.
            const float centre=1.307f;
            Box(centre,1.464f,.031f,1.18f,1.442f,.096f,shadow);
            foreach(int side in new[]{-1,1})Box(centre+side*.597f,1.466f,.166f,.079f,1.456f,.284f,paint);
            for(int row=0;row<=3;row++){
                float y=.776f+row*.461f;
                Box(centre,y,.191f,1.312f,.072f,.352f,Vary(oak));
                if(row==3)break;
                for(int i=-2;i<=2;i++){
                    Vector3 p=new(centre+i*.209f,y+.036f,.215f);
                    float h=Rand(.144f,.217f);
                    Color c=(row+i)%3==0?chalk:new Color("94ada1");
                    Turn(p,p+Y*h,.071f,.082f,c,Coat.Lime,9,false);
                    Turn(p+Y*h,p+Y*(h+.042f),.082f,.057f,c,Coat.Lime,9,false);
                    Turn(p+Y*(h+.042f),p+Y*(h+.082f),.057f,.061f,c,Coat.Lime,9);
                    Turn(p+Y*(h+.082f),p+Y*(h+.084f),.048f,.048f,old,Coat.Lime,9);
                }
            }
            Face();
        }
        void WellRing()
        {
            // The damp plinth extends below the graded terrain, including the downhill lip.
            Box(0,-.076f,.017f,1.708f,.222f,1.738f,new("5f6055"),Coat.Mineral);
            Box(0,.053f,.017f,1.725f,.08f,1.756f,concrete,Coat.Mineral);
            for(int i=-1;i<=1;i+=2){
                Box(.841f*i,.095f,.017f,.04f,.008f,1.70f,new("9e9989"),Coat.Mineral);
                Box(0,.095f,.878f*i+.017f,1.71f,.008f,.025f,new("9e9989"),Coat.Mineral);
            }
            Box(0,.11f,.097f,1.148f,.072f,1.251f,graphite,Coat.Iron);
            Box(0,.257f,.291f,.94f,.207f,1.069f,new("3f5659"),Coat.Iron);
            for(int i=-1;i<=1;i+=2){
                Box(.498f*i,.322f,.29f,.112f,.397f,1.148f,concrete,Coat.Mineral);
                Box(0,.322f,.29f+.537f*i,.906f,.397f,.079f,concrete,Coat.Mineral);
            }
            // A rolled rim, short rails and a trapped drain under the strainer.
            var edge=new Color("565040");
            for(int i=-1;i<=1;i+=2){
                Box(i*.482f,.522f,.29f,.119f,.024f,1.161f,edge,Coat.Flagstone);
                Box(0,.522f,.29f+.537f*i,.863f,.024f,.086f,edge,Coat.Flagstone);
                Box(0,.368f,.304f+.418f*i,.911f,.023f,.039f,iron,Coat.Iron);
                Box(i*.44f,.414f,.292f,.007f,.105f,1.001f,new("666251"),Coat.Mineral);
            }
            Turn(new(0,.358f,.32f),new(0,.369f,.32f),.181f,.172f,graphite,Coat.Iron,24);
            Turn(new(0,.369f,.32f),new(0,.37f,.32f),.149f,.149f,new("151f1d"),Coat.Iron,24);
            // Drain grate, no water is taken from the player's stock to dress the model.
            for(int j=-7;j<=7;j++)
                Box(j*.057f,.379f,.304f,.033f,.021f,.948f,aluminium,Coat.Iron);
        }
        public void Well()
        {
            WellRing();
            var enamel=new Color("2c6058");
            var stem=new Vector3(0,0,-.469f);
            Turn(stem+Y*.085f,stem+Y*.182f,.287f,.283f,graphite,Coat.Iron,24);
            Turn(stem+Y*.18f,stem+Y*.285f,.228f,.179f,enamel,Coat.Iron,24);
            for(int i=0;i<8;i++){
                var foot=stem+Y*.181f+X.Rotated(Y,i*Mathf.Tau/8)*.248f;
                Turn(foot,foot+Y*.022f,.021f,.02f,brass,Coat.Iron,6);
                Turn(foot+Y*.022f,foot+Y*.032f,.012f,.011f,graphite);
            }
            var tube=WellTube;
            var one=Y*.88f;
            Box(tube.X,tube.Y+.44f,tube.Z-.026f,.126f,.932f,.018f,chalk,Coat.Iron);
            for(int i=0;i<=12;i++)
                Box(tube.X-.042f,tube.Y+i*.88f/12,tube.Z-.014f,i%2==0?.038f:.019f,.006f,.006f,graphite,Coat.Iron);
            foreach(var end in new[]{tube,tube+one}){
                Turn(new(0,end.Y,-.469f),end,.032f,.032f,enamel);
                Turn(end-Y*.031f,end+Y*.031f,.034f,.034f,brass,Coat.Iron,12);
            }
            Turn(tube,tube+one,.023f,.023f,reflect,Coat.Glass,12,false);
            Turn(stem+Y*.271f,stem+Y*1.49f,.165f,.137f,enamel,Coat.Iron,24);
            foreach(float y in new[]{.288f,1.091f,1.381f,1.491f})
                Turn(stem+Y*y,stem+Y*(y+.047f),.181f,.181f,aluminium,Coat.Iron,16);
            var head=stem+Y*1.54f;
            Turn(head,head+Y*.158f,.14f,.086f,enamel,Coat.Iron,20);
            Turn(head-Z*.151f,head+Z*.151f,.081f,.081f,graphite,Coat.Iron,16);
            Turn(head+Z*.151f,head+Z*.174f,.056f,.048f,brass,Coat.Iron,6);
            Turn(head+Z*.174f,head+Z*.186f,.029f,.029f,graphite);
            Turn(head+Y*.158f,head+Y*.198f,.094f,.072f,graphite,Coat.Iron,20);
            var elbow=WellLip+Y*.151f;
            Turn(stem+Y*1.278f,elbow,.084f,.054f,aluminium);
            Turn(elbow+Y*.036f,WellLip,.057f,.057f,aluminium);
            Turn(WellLip+Y*.025f,WellLip,.062f,.062f,brass);
            Turn(WellLip,WellLip-Y*.003f,.044f,.044f,graphite);
            Turn(stem+Y*.866f,elbow-Z*.244f,.028f,.023f,enamel,Coat.Iron);
            var lever=head+new Vector3(.384f,-.176f,0);
            Turn(head,lever,.058f,.044f,graphite);
            Turn(lever,lever+new Vector3(.32f,-.358f,0),.044f,.031f,graphite);
            var grip=new Vector3(.675f,1.034f,-.469f);
            var axis=new Vector3(.165f,-.187f,0);
            Turn(grip,grip+axis,.044f,.044f,new("a37545"),Coat.Joinery,16);
            foreach(var tip in new[]{grip,grip+axis})
                Turn(tip-axis*.048f,tip+axis*.048f,.047f,.047f,brass,Coat.Iron,16);
        }
        public void Glasshouse()
        {
            float w=GlassWidth,d=GlassDepth,h=GlassEave;
            float a=w*.5f,b=d*.5f,ridge=h+GlassRise;
            var frame=new Color("38574b");
            var glazing=new Color("9fcacc");
            Foundation(w-.082f,d-.082f,.296f);
            Box(0,.139f,0,w,.278f,d,new Color("5b4330"),Coat.Lime);
            Box(0,.062f,b+.171f,1.067f,.154f,.348f,new Color("948577"),Coat.Flagstone);
            for(int edge=0;edge<2;edge++){
                float side=edge==0?1:-1;
                float z=b*side,x=a*side;
                if(side<0)Box(0,.328f,z,w,.093f,.092f,frame,Coat.Iron);
                else foreach(int k in new[]{-1,1})
                    Box(k*(a+.46f)/2,.328f,z,a-.46f,.093f,.092f,frame,Coat.Iron);
                Box(0,h,z,w,.072f,.083f,frame,Coat.Iron);
                if(side<0)Box(0,1.212f,z,w,.051f,.059f,frame,Coat.Iron);
                else foreach(int k in new[]{-1,1})
                    Box(k*(a+.46f)/2,1.212f,z,a-.46f,.051f,.059f,frame,Coat.Iron);
                Box(x,.328f,0,.092f,.093f,d,frame,Coat.Iron);
                Box(x,h,0,.088f,.088f,d,frame,Coat.Iron);
                Box(x,1.206f,0,.061f,.063f,d,frame,Coat.Iron);
                Beam(new(x,.323f,z),new(x,h,0),.046f,.053f,frame,Coat.Iron);
                for(int i=0;i<=8;i++){
                    float u=-a+w*i/8f;
                    if(side<0||i!=4)Box(u,h/2,z,.046f,h,.061f,frame,Coat.Iron);
                    var end=side>0&&i==2?new Vector3(u,h+GlassRise*.5f,z*.5f):new Vector3(u,ridge,0);
                    Beam(new(u,h,z),end,.047f,.056f,frame,Coat.Iron);
                }
                for(int j=-2;j<=2;j++){
                    float u=b*j/3f;
                    float top=h+(1-Math.Abs(j)/3f)*GlassRise;
                    Box(x,top/2,u,.057f,top,.046f,frame,Coat.Iron);
                }
                Box(0,(h+ridge)/2,z*.5f,w,.054f,.062f,frame,Coat.Iron);
                // Individually bowed panes between actual rails. The two missing
                // upper bays are occupied only by the hinged sash in Conservatory.
                for(int i=0;i<8;i++){
                    float l=-a+i*Bay,r=l+Bay;
                    if(side>0&&i==3)r=-.47f;
                    if(side>0&&i==4)l=.47f;
                    for(int tier=0;tier<2;tier++){
                        float bottom=tier==0?.336f:1.212f,top=tier==0?1.212f:h;
                        Panel(Coat.Glass,glazing,Z*side,new(l,bottom,z),new(r,bottom,z),new(r,top,z),new(l,top,z));
                        if(tier==1&&side>0&&i is 1 or 2)continue;
                        float start=tier*.5f,end=start+.5f;
                        Vector3 RoofPoint(float dx,float t)=>new(dx,h+GlassRise*t,z*(1-t));
                        float first=-a+i*Bay;
                        Panel(Coat.Glass,glazing,Y,RoofPoint(first,start),RoofPoint(first+Bay,start),
                            RoofPoint(first+Bay,end),RoofPoint(first,end));
                    }
                }
                for(int j=-3;j<3;j++){
                    float lo=b*j/3f,hi=b*(j+1)/3f;
                    Panel(Coat.Glass,glazing,X*side,new(x,.336f,lo),new(x,.336f,hi),new(x,h,hi),new(x,h,lo));
                    var topLo=new Vector3(x,h+GlassRise*(1-Math.Abs(j)/3f),lo);
                    var topHi=new Vector3(x,h+GlassRise*(1-Math.Abs(j+1)/3f),hi);
                    if(j==-3||j==2)
                        Panel(Coat.Glass,glazing,X*side,new(x,h,lo),new(x,h,hi),j==-3?topHi:topLo);
                    else Panel(Coat.Glass,glazing,X*side,new(x,h,lo),new(x,h,hi),topHi,topLo);
                }
                if(side>0)Box(-2*Bay+.364f,h+GlassRise*.5f-.037f,z*.5f,.054f,.062f,.052f,aluminium,Coat.Iron);
                Bench(1.546f*side,b,frame);
                GlassDrain((int)side,frame);
            }
            Box(0,ridge,0,w,.105f,.131f,frame,Coat.Iron);
            RidgeCover();
            foreach(int k in new[]{-1,1})Box(.476f*k,1.203f,b,.042f,1.816f,.068f,frame,Coat.Iron);
            Box(-.524f,2.128f,b+.033f,2.176f,.045f,.055f,aluminium,Coat.Iron);
            Box(-.524f,.304f,b+.042f,2.176f,.021f,.067f,graphite,Coat.Iron);
        }
        public void Lamp()
        {
            float x=-.136f;
            void Ring(float lo,float hi,float r,float end,Color c)=>Turn(new(x,lo,0),new(x,hi,0),r,end,c,Coat.Iron,12);
            Ring(0,.091f,.18f,.18f,graphite);
            Ring(.091f,.448f,.098f,.082f,graphite);
            Ring(.448f,2.658f,.069f,.046f,graphite);
            Ring(.464f,.482f,.083f,.083f,aluminium);
            Box(.174f,2.649f,0,.634f,.096f,.203f,graphite,Coat.Iron);
            Box(.28f,2.589f,0,.368f,.027f,.152f,aluminium,Coat.Iron);
        }
        public void Stall(bool village)
        {
            float w=village?4.947f:2.95f,d=village?2.798f:1.829f;
            float a=w/2-.224f,b=d/2-.207f;
            Color canopy=new(village?"178881":"305e6a");
            // Single tensioned, pitched canopy on a powder-coated aluminium stand.
            foreach(int side in new[]{-1,1}){
                foreach(int end in new[]{-1,1}){
                    float x=side*a,z=end*b;
                    Box(x,1.13f,z,.087f,2.26f,.087f,graphite,Coat.Iron);
                    Box(x,.116f,z,.118f,.232f,.118f,aluminium,Coat.Iron);
                    Beam(new(x,1.929f,z),new(x-side*.321f,2.223f,z),.052f,.055f,graphite,Coat.Iron);
                }
                Box(0,2.224f,b*side,w-.041f,.111f,.086f,graphite,Coat.Iron);
                Box(side*a,2.224f,0,.092f,.103f,d-.152f,graphite,Coat.Iron);
            }
            Vector3 Cloth(float x,float t)=>new(x,2.297f+.178f*t,d*(t-.5f));
            Vector3 Flap(float t)=>Cloth((t-.5f)*w,1)-Y*.239f;
            Panel(Coat.Lime,canopy,Y,Cloth(-w/2,0),Cloth(w/2,0),Cloth(w/2,1),Cloth(-w/2,1));
            Box(0,2.266f,0,w,.053f,d-.011f,canopy,Coat.Lime);
            foreach(int side in new[]{-1,1}){
                float x=side*w/2;
                Panel(Coat.Lime,canopy,X*side,Cloth(x,0)-Y*.06f,Cloth(x,1)-Y*.239f,Cloth(x,1),Cloth(x,0));
            }
            Panel(Coat.Lime,canopy,Z,Flap(0),Flap(1),Cloth(w/2,1),Cloth(-w/2,1));
            Box(0,2.243f,d*.5f,w,.031f,.029f,new("f4c27a"),Coat.Lime);
            float span=2*a-.26f,zTable=b-.267f;
            Box(0,.784f,zTable,span+.139f,.078f,.804f,oak);
            foreach(int dir in new[]{-1,1}){
                float x=(span/2-.068f)*dir;
                Box(x,.38f,zTable,.094f,.76f,.665f,old);
                Box(0,.382f,zTable-.268f,span,.114f,.081f,timber);
            }
            int boards=(int)MathF.Ceiling(span/.179f);
            for(int i=0;i<boards;i++)
                Box(span*((i+.5f)/boards-.5f),.42f,zTable+.302f,span/boards-.008f,.716f,.048f,Vary(timber));
            Box(0,.173f,zTable+.336f,span+.065f,.11f,.045f,oak);
            Box(0,.703f,zTable+.336f,span+.065f,.101f,.045f,oak);
            int boxes=village?6:3;
            float step=span/boxes;
            for(int j=0;j<boxes;j++){
                float x=step*(j+.5f-boxes*.5f);
                float width=step-.044f;
                Box(x,.857f,zTable,width,.063f,.604f,shadow);
                foreach(int side in new[]{-1,1}){
                    for(int row=0;row<2;row++){
                        Box(x,.903f+.077f*row,zTable+side*.291f,width,.066f,.032f,oak);
                        Box(x+side*(width*.5f-.019f),.933f,zTable,.038f,.186f,.564f,timber);
                    }
                }
            }
        }
        public void Fence()
        {
            foreach(float side in new[]{-1f,1f}){
                float x=.438f*side;
                Box(x,.545f,0,.119f,1.09f,.132f,Vary(oak));
                Box(x,1.108f,0,.124f,.043f,.134f,old);
                foreach(float y in new[]{.394f,.861f})
                    Turn(new(x,y,.107f),new(x,y,.137f),.017f,.017f,iron,Coat.Iron,6);
            }
            foreach(float y in new[]{.394f,.861f})
                Box(0,y,.098f,.991f,.111f,.064f,timber);
        }
        public void Pump()
        {
            // A steel stand raises the barrel above the gravity-fed discharge hose.
            var green=new Color("426353");
            var alloy=new Color("adb3ad");
            Box(0,.061f,0,1.89f,.122f,1.72f,stone,Coat.Lime);
            foreach(float side in new[]{-1f,1f}){
                Box(-.33f+.351f*side,.226f,-.04f,.107f,.212f,.781f,timber);
                Box(-.33f,.336f,-.04f+.32f*side,.966f,.097f,.185f,oak);
            }
            Vector3 Tank(float y)=>new(-.33f,y,-.04f);
            Wheel(Tank(0),green,Coat.Iron,32,(0,.386f),(.422f,.386f),(.434f,.402f),(.431f,.433f),
                (.45f,.763f),(.473f,1.17f),(.481f,1.457f),(.469f,1.491f),(.371f,1.532f),(.088f,1.54f));
            HoseReel();
            foreach(float y in new[]{.411f,.714f,1.28f,1.431f}){
                float r=.449f+.051f*(y-.386f);
                Turn(Tank(y),Tank(y+.049f),r,r,zinc,Coat.Iron,24);
            }
            Turn(Tank(1.529f),Tank(1.936f),.091f,.091f,alloy,Coat.Iron);
            Turn(Tank(1.932f),Tank(2.223f),.093f,.618f,zinc,Coat.Iron,18,false);
            Turn(Tank(1.942f),Tank(2.223f),.089f,.609f,alloy,Coat.Iron,18,false,true);
            Turn(Tank(2.201f),Tank(2.248f),.631f,.631f,iron,Coat.Iron,18,false);
            Turn(Tank(.535f),new(-.33f,.535f,.686f),.045f,.045f,brass);
            Turn(new(-.33f,.535f,.68f),new(-.33f,.387f,.68f),.048f,.048f,brass);
            Turn(new(-.33f,.535f,.555f),new(-.33f,.647f,.555f),.023f,.023f,zinc);
            Turn(new(-.439f,.647f,.555f),new(-.221f,.647f,.555f),.024f,.024f,new Color("b24837"));
            // Fill spout above the open recovery bowl, connected back to the pump.
            var elbow=TapLip+Y*.128f;
            Turn(new(.573f,elbow.Y,-.147f),elbow-Z*.533f,.033f,.033f,zinc);
            Turn(elbow-Z*.533f,elbow,.035f,.035f,brass);
            Turn(elbow+Y*.023f,TapLip,.034f,.038f,brass);
            Turn(TapLip+Y*.021f,TapLip,.046f,.046f,zinc);
            Turn(TapLip,TapLip-Y*.003f,.031f,.031f,graphite);
            var sink=ReturnBowl;
            Turn(sink-Y*.054f,sink-Y*.232f,.041f,.053f,alloy);
            Turn(sink-Y*.224f,new(.412f,.178f,-.147f),.046f,.046f,zinc);
            Wheel(sink,alloy,Coat.Iron,24,(.043f,-.091f),(.163f,-.019f),(.181f,.038f),(.19f,.04f),(.192f,.051f),
                (.172f,.051f),(.15f,.003f),(.037f,-.075f));
            Turn(sink-Y*.08f,sink-Y*.074f,.04f,.04f,graphite);
            // Controller, distribution pipe and a small tilted photovoltaic panel.
            Turn(new(.573f,.121f,-.147f),new(.573f,1.574f,-.147f),.057f,.057f,zinc);
            Turn(new(.046f,.643f,-.147f),new(.572f,.643f,-.147f),.039f,.039f,iron);
            Turn(new(.412f,.619f,-.147f),new(.412f,.112f,-.147f),.042f,.042f,iron);
            Box(.572f,1.035f,-.037f,.449f,.497f,.213f,alloy,Coat.Iron);
            Box(.572f,1.091f,.071f,.316f,.187f,.025f,window,Coat.Iron);
            Turn(new(.668f,.884f,.055f),new(.668f,.884f,.1f),.04f,.04f,iron);
            Vector3 centre=new(.575f,1.592f,-.156f);
            Vector3 facing=new(0,.8f,.6f), vertical=new(0,.6f,-.8f);
            Prism(centre,X*.391f,facing*.035f,vertical*.615f,alloy,Coat.Iron);
            for(int i=0;i<4;i++)for(int j=0;j<6;j++){
                var p=centre+X*((i-1.5f)*.181f)+vertical*((j-2.5f)*.191f)+facing*.039f;
                Prism(p,X*.087f,facing*.011f,vertical*.093f,new Color("283c53"),Coat.Iron);
            }
        }
        void Leaf(Vector3 origin,Vector3 tip,float width,Color c){
            var direction=(tip-origin).Normalized();
            Lamina(origin,tip,Mathf.Abs(direction.Y)>.89f?Z:Y,width,c,false);
        }
        // A single apple with a recessed stem on the blossom axis. The stall repeats
        // this mesh once per displayed unit, independent of the number of crates.
        void Apple()
        {
            ReadOnlySpan<float> radii=[.002f,.044f,.068f,.087f,.093f,.079f,.053f,.025f,.001f];
            ReadOnlySpan<float> levels=[-.092f,-.103f,-.085f,-.04f,.003f,.044f,.066f,.059f,.041f];
            const int n=16;
            for(int j=0;j<n;j++){
                float a=j*Mathf.Tau/n,b=(j+1)*Mathf.Tau/n;
                static Vector3 Rim(float angle,float r,float y){
                    float lobe=Mathf.Cos(angle*5);
                    float radius=r*(1+.035f*lobe);
                    return new(Mathf.Cos(angle)*radius,y+.003f*lobe,Mathf.Sin(angle)*radius);
                }
                float blush=Math.Max(0,Mathf.Cos(a+.61f));
                var skin=new Color("a9201a").Lerp(new Color("db782b"),blush*blush);
                for(int i=1;i<levels.Length;i++){
                    var p=Rim(a,radii[i-1],levels[i-1]);
                    var q=Rim(b,radii[i-1],levels[i-1]);
                    var r=Rim(b,radii[i],levels[i]);
                    var t=Rim(a,radii[i],levels[i]);
                    var outwards=i<=1?-Y:i>=7?Y:new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));
                    Panel(Coat.Lime,Tone(skin,i<4?.81f+i*.039f:1),outwards,p,q,r,t,.956f);
                }
            }
            Turn(Y*.037f,new(.018f,.109f,-.012f),.006f,.004f,old,Coat.Timber,6);
            Leaf(new(.012f,.085f,-.005f),new(-.074f,.119f,.014f),.03f,new Color("758235"));
        }
        // A single packaged item, measured from the inside floor of the stall's crate.
        // No lettering, so these labels remain legible as coloured shapes at a distance.
        void Preserve(bool jam)
        {
            const float floor=-.106f;
            var fruit=jam?new Color("882338"):new Color("c6411e");
            var lid=jam?new Color("983146"):new Color("376044");
            var edge=new Color("a6c2b9");
            void Ring(float lo,float hi,float r,float end,Color c,Coat coat=Coat.Iron)
                =>Turn(Y*lo,Y*hi,r,end,c,coat,16,false);
            Ring(floor,-.087f,.075f,.086f,edge);
            Ring(-.087f,.101f,.081f,.081f,fruit,Coat.Lime);
            Ring(.101f,.123f,.081f,.065f,fruit,Coat.Lime);
            Ring(-.087f,.102f,.086f,.086f,edge,Coat.Glass);
            Ring(.102f,.13f,.086f,.069f,edge,Coat.Glass);
            Ring(-.027f,.069f,.087f,.087f,chalk,Coat.Lime);
            Ring(-.025f,-.019f,.088f,.088f,lid);
            Ring(.061f,.067f,.088f,.088f,lid);
            // Berry or tomato medallion. The top rim catches the light on the approach.
            Round(new(0,.018f,.086f),.027f,.028f,Tone(fruit,1.21f));
            Leaf(new(0,.039f,.096f),new(.033f,.056f,.092f),.012f,new Color("477238"));
            Turn(Y*.121f,Y*.154f,.077f,.077f,lid,Coat.Iron,16);
            Ring(.148f,.155f,.079f,.079f,brass);
            Turn(Y*.155f,Y*.157f,.036f,.036f,chalk,Coat.Lime,12);
        }
        void Egg()
        {
            // A moulded pulp cup keeps the pale shell visible above the bench slats.
            var pulp=new Color("b49772");
            Turn(-Y*.106f,-Y*.037f,.047f,.077f,pulp,Coat.Lime,10);
            Turn(-Y*.037f,-Y*.011f,.077f,.077f,Tone(pulp,1.11f),Coat.Lime,10,false);
            ReadOnlySpan<float> r=[.028f,.055f,.063f,.059f,.045f,.024f,0];
            ReadOnlySpan<float> y=[-.037f,-.014f,.011f,.042f,.077f,.103f,.112f];
            for(int i=1;i<r.Length;i++)
                Turn(Y*y[i-1],Y*y[i],r[i-1],r[i],Tone(chalk,.79f+.035f*i),Coat.Lime,14,false);
        }
        public void Produce(string crop)
        {
            var green=new Color("6d8935");
            var light=new Color("98af49");
            if(Fishery.IsFish(crop)){FishBody(crop);return;}
            if(crop=="apple"){Apple();return;}
            if(crop=="egg"){Egg();return;}
            if(Valley.Content.Recipe(crop)){Preserve(crop is "jam" or "aspic" or "beetjar");return;}
            if(crop is "sunflower" or "lavender"){
                int count=crop=="sunflower"?1:7;
                for(int i=0;i<count;i++){
                    var blossom=new Vector3(count==1?0:(i-3)*.028f,Rand(.061f,.134f),Rand(.021f,.081f));
                    Turn(new(0,-.077f,-.114f),blossom,.008f,.009f,green,Coat.Lime,5,false);
                    if(count==1){
                        Round(blossom,.055f,.054f,new Color("5b3821"));
                        for(int k=0;k<15;k++)
                            Leaf(blossom,blossom+new Vector3(Mathf.Cos(k*Mathf.Tau/15),Mathf.Sin(k*Mathf.Tau/15),0)*.136f,.026f,new Color("f5b136"));
                    }else{
                        Round(blossom,.019f,.05f,Vary(new Color("875ca8")));
                    }
                }
            }else if(crop is "kohlrabi" or "beet"){
                bool red=crop=="beet";
                Round(Vector3.Zero,.103f,.087f,red?new Color("852d44"):light);
                Turn(-Y*.063f,-Y*.135f+X*.028f,.026f,.003f,red?new Color("652735"):chalk,Coat.Lime,7);
                for(int n=-2;n<=2;n++){
                    var stem=new Vector3(.045f*n,.126f,Rand(-.065f,.065f));
                    Turn(Y*.062f,stem,.009f,.006f,red?new Color("ad3e51"):light,Coat.Lime,6);
                    Leaf(stem,stem+Y*.05f+X*(.019f*n),.026f,green);
                }
            }else if(crop is "bean" or "pea" or "zucchini" or "cucumber" or "broadbean"){
                bool squash=crop is "zucchini" or "cucumber";
                for(int j=0;j<(squash?2:8);j++){
                    float r=squash?.054f:crop=="bean"?.013f:.021f;
                    var m=new Vector3(squash?(j-.5f)*.1f:Rand(-.09f,.09f),squash?0:j*.012f-.044f,0);
                    var end=m+new Vector3(.011f,.027f,-.104f);
                    var col=Vary(squash?new Color(crop=="cucumber"?"4d7d3b":"426331"):crop is "bean" or "broadbean"?green:light);
                    Turn(m+new Vector3(-.021f,0,.101f),m,r*.67f,r,col,Coat.Lime,9);
                    Turn(m,end,r,r*.49f,col,Coat.Lime,9);
                    Turn(end,end-Y*.014f-X*.022f,r*.5f,.008f,green,Coat.Lime,6);
                }
            }else if(crop is "kale" or "chard" or "spinach" or "basil" or "chive" or "lambslettuce" or "parsley" or "mint" or "broccoli"){
                bool thin=crop=="chive";
                for(int j=0;j<(thin?27:13);j++){
                    var stem=new Vector3(Rand(-.045f,.045f),.012f,Rand(-.025f,.033f));
                    var tip=new Vector3(Rand(-.114f,.114f),Rand(.108f,.172f),Rand(-.093f,.093f));
                    var col=Vary(crop is "kale" or "broccoli"?new Color("346346"):green);
                    Turn(-Y*.111f+stem*.48f,stem,thin?.004f:.009f,.005f,crop=="chard"?new Color("d76246"):light,Coat.Lime,5);
                    if(thin)Turn(stem,tip,.004f,.002f,col,Coat.Lime,5);else Leaf(stem,tip,crop=="basil"?.023f:.044f,col);
                }
            }else if(crop=="carrot"){
                for(int j=-1;j<=1;j++){
                    var top=new Vector3(j*.071f,.051f,-.061f);
                    Turn(new(.052f*j,-.045f,.122f),top,.008f,.045f,Vary(new Color("eb7920")),Coat.Lime,9);
                    Leaf(top,top+Y*.116f+X*(.037f*j),.032f,green);
                }
            }else if(crop=="lettuce"){
                Round(Vector3.Zero,.093f,.101f,light);
                for(int i=0;i<14;i++){
                    float a=i*Mathf.Tau/14;
                    Leaf(-Y*.081f,new Vector3(Mathf.Cos(a)*.126f,Rand(.052f,.13f),Mathf.Sin(a)*.119f),.058f,i%2==0?light:green);
                }
            }else if(crop=="pumpkin"){
                for(int i=0;i<8;i++){
                    float a=i*Mathf.Tau/8;
                    Round(new Vector3(Mathf.Cos(a)*.06f,0,Mathf.Sin(a)*.06f),.062f,.096f,Vary(new Color("d38421")));
                }
                Turn(Y*.062f,Y*.144f,.021f,.012f,old,Coat.Timber,6);
            }else{
                bool berry=crop=="berry",radish=crop=="radish";
                int n=berry?11:3;
                for(int i=0;i<n;i++){
                    float r=berry?.035f:.064f;
                    var p=new Vector3(Mathf.Cos(i*2.39f)*.061f,berry?i*.009f-.028f:i*.028f-.013f,Mathf.Sin(i*2.39f)*.061f);
                    Round(p,r,r*(berry?1.27f:.922f),Vary(new Color(radish?"b22b4a":berry?"9a2736":"c73d26")));
                    if(radish)Turn(p-Y*r,p-Y*.106f,.019f,.002f,chalk,Coat.Lime,5);
                    float span=radish?.105f:berry?.023f:.044f;
                    Leaf(p+Y*r*.796f,p+Y*(r+span)+X*.022f,span*.38f,green);
                }
            }
        }
    }
    static readonly Dictionary<string,ArrayMesh> bundles=[];
    static void Display(Node3D booth,bool village,int units,string crop)
    {
        bool packaged=Fishery.IsFish(crop)||crop=="egg"||Valley.Content.Recipe(crop);
        if(!packaged&&crop!="apple"&&!Valley.Content.Crop(crop))return;
        if(!bundles.TryGetValue(crop,out var product)){
            var b=new Builder();b.Produce(crop);
            product=b.Finish();bundles.Add(crop,product);
        }
        int count=Math.Min(units,village?24:14);
        var group=new MultiMesh{ TransformFormat=MultiMesh.TransformFormatEnum.Transform3D, Mesh=product, InstanceCount=count };
        int crates=village?6:3;
        float span=(village?4.947f:2.95f)-.708f,step=span/crates;
        float zTable=(village?2.798f:1.829f)*.5f-.474f;
        for(int j=0;j<count;j++){
            float x=step*(j%crates+.5f-crates*.5f);
            int shelf=j/crates;
            float dx=shelf==4?0:shelf%2==0?-.134f:.134f;
            float dz=shelf==4?0:shelf<2?.13f:-.13f;
            var p=new Vector3(x+dx,shelf==4&&!packaged?1.09f:.995f,zTable+dz);
            if(Fishery.IsFish(crop)){dx=0;dz=.186f-shelf*.107f;p=new(x,.996f,zTable+dz);}
            float turn=crop=="apple"?j*2.39f:Mathf.Sin(j*1.6f)*.218f;
            group.SetInstanceTransform(j,new Transform3D(new Basis(Y,turn),p));
        }
        booth.AddChild(new MultiMeshInstance3D{Name="Auslage",Multimesh=group});
    }
}
