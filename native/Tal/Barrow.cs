using Godot;

namespace Tal;

public partial class Person
{
    // One cached frame and one tyre per model. The wooden tub is built from
    // individual weathered slats, with a steel support frame and brass fixings.
    sealed partial class Skin
    {
        void Panel(string paint,Vector3 a,Vector3 b,Vector3 c,Vector3 d)
        {
            Color colour=new(paint);
            Vector3 normal=(b-a).Cross(c-a).Normalized();
            int j=coords.Count;
            coords.Add(a*.001f);coords.Add(b*.001f);coords.Add(c*.001f);coords.Add(d*.001f);
            for(int i=0;i<4;i++){normals.Add(normal);colors.Add(colour);}
            indices.Add(j);indices.Add(j+2);indices.Add(j+1);
            indices.Add(j);indices.Add(j+3);indices.Add(j+2);
        }

        // A trapezoidal board defined by its centre plane and its actual thickness.
        void Slat(string paint,Vector3 a,Vector3 b,Vector3 c,Vector3 d,float thickness)
        {
            var n=(b-a).Cross(c-a).Normalized()*thickness*.5f;
            Panel(paint,a+n,b+n,c+n,d+n);
            Panel(paint,a-n,d-n,c-n,b-n);
            Panel("704528",a+n,a-n,b-n,b+n);
            Panel("916138",b+n,b-n,c-n,c+n);
            Panel("dca263",c+n,c-n,d-n,d+n);
            Panel("825229",d+n,d-n,a-n,a+n);
        }

        public void Tub()
        {
            const string Steel="34534d", Worn="6f8980", Oak="916039";
            for(int i=-2;i<=2;i++){
                float x=i*89;
                Slat(i%2==0?Oak:"a67141",new(x-44,467,-227),new(x+44,467,-227),
                    new(x+44,467,319),new(x-44,467,319),29);
            }
            foreach(int s in new[]{-1,1}){
                // Tapered horizontal boards. The front is broader at the lip.
                for(int j=0;j<3;j++){
                    int y=457+j*71,x=s*(223+j*25),z=-226-j*26;
                    int nx=x+s*24;
                    string paint=j switch{0=>"995328",1=>"b4723c",_=>"ba7f48"};
                    Slat(paint,new(x,y,z),new(x,y,93-z),new(nx,y+68,118-z),new(nx,y+68,z-25),19);
                    float end=s<0?z:93-z,nextEnd=s<0?z-25:118-z;
                    float w=MathF.Abs(x),u=MathF.Abs(nx);
                    Slat(paint,new(-w,y,end),new(w,y,end),new(u,y+68,nextEnd),new(-u,y+68,nextEnd),18);
                    for(int k=0;k<3;k++){
                        int h=k*16+11;
                        float dx=s*(11+.34f*h)+x;
                        Rod(k%2==0?"cb9053":"98592e",new(dx,y+h,z+55+k*29),new(dx,y+h+1,231-k*57),1.25f);
                    }
                }
                // Front fork, axle bolts and the feet just behind the load.
                var shaft=new Vector3(s*183,425,-194);
                Rod(Oak,new(s*260,644,-676),shaft,23,26);
                Rod("573929",new(s*260,645,-677),new(s*237,580,-532),25,25);
                Rod(Copper,new(s*237,580,-532),new(s*235,576,-523),26);
                Rod(Steel,shaft,new(s*108,395,192),24);
                Rod(Steel,new(s*108,395,192),new(s*73,182,505),24,21);
                Rod(Worn,new(s*85,182,505),new(s*101,182,505),16);
                Curve(Steel,17,shaft,new(s*198,17,-205),new(s*198,17,-94),new(s*155,405,85));
                Rod(Steel,new(s*192,167,-202),new(-s*145,393,12),11);
                foreach(int dir in new[]{-1,1}){
                    var basePoint=new Vector3(s*232,451,45+dir*235);
                    var rimPoint=new Vector3(s*306,669,45+dir*310);
                    Rod(Steel,basePoint,rimPoint,14);
                    foreach(float t in new[]{.17f,.49f,.81f}){
                        var bolt=basePoint.Lerp(rimPoint,t);
                        Dot(Copper,bolt.X+s*14,bolt.Y,bolt.Z,6,9,9);
                    }
                }
                Rod(Worn,new(s*300,668,-307),new(s*300,668,400),9);
                Rod(Worn,new(-302,668,s<0?-307:400),new(302,668,s<0?-307:400),9);
            }
            foreach(int z in new[]{-187,154})Rod(Steel,new(-242,435,z),new(242,435,z),23);
            Rod(Steel,new(-88,182,505),new(88,182,505),24);
        }

        public void Tyre()
        {
            // Profile revolves around the axle. Ribs and spokes turn with the tyre.
            Loft("282c29",32,Roll(MathF.PI/2),Vector3.Zero,
                [new(-42,123,123),new(-48,146,146),new(-34,173,173),new(0,180,180),
                 new(34,173,173),new(48,146,146),new(42,123,123),new(-42,123,123)],false);
            Loft("ba7941",32,Roll(MathF.PI/2),Vector3.Zero,
                [new(-39,105,105),new(-41,129,129),new(41,129,129),new(39,105,105),new(-39,105,105)],false);
            for(int n=0;n<24;n++){
                var turn=Pitch(MathF.Tau*n/24);
                Rod("434844",turn*new Vector3(-30,173,5),turn*new Vector3(30,173,-6),6);
                if(n%3==0)Rod("c49158",turn*new Vector3(0,18,0),turn*new Vector3(0,119,0),9,7);
            }
            Rod("965733",new(-44,0,0),new(44,0,0),41);
            Rod("c8975d",new(-49,0,0),new(49,0,0),32);
        }
    }

    const float Radius=.182f, Offset=.745f;
    static readonly Vector3 Axle=new(0,Radius,.505f);
    static ArrayMesh? cartMesh,rimMesh;
    Node3D? cart;
    Node3D frame=null!,tyre=null!,extraBasket=null!;
    MeshInstance3D extraCargo=null!;
    bool barrow;
    internal bool gatherAtBed;
    int secondCount;
    float groundOffset,clearTurn;

    // Ground origin at the centre, local +Z towards the tyre. 0.62 × 1.41 m.
    public static Node3D ParkedBarrow()
    {
        if(cartMesh==null||rimMesh==null){
            var surface=new StandardMaterial3D{VertexColorUseAsAlbedo=true,VertexColorIsSrgb=true,Roughness=.86f};
            var timber=new Skin();timber.Tub();cartMesh=timber.Bake(surface);
            var tyreSkin=new Skin();tyreSkin.Tyre();rimMesh=tyreSkin.Bake(surface);
        }
        var model=new Node3D{Name="Schubkarre"};
        model.AddChild(new MeshInstance3D{Name="Mulde",Mesh=cartMesh});
        model.AddChild(new MeshInstance3D{Name="Rad",Mesh=rimMesh,Position=Axle});
        return model;
    }

    public void Barrow(bool pushing,WayMap? map=null)
    {
        barrow=pushing;
        if(!pushing){
            if(cart!=null)cart.Visible=false;
            return;
        }
        if(cart==null){
            cart=ParkedBarrow();AddChild(cart);
            frame=cart.GetChild<Node3D>(0);tyre=cart.GetChild<Node3D>(1);
            extraBasket=new MeshInstance3D{Name="Zusatzkorb",Mesh=((MeshInstance3D)basket).Mesh};
            extraCargo=new MeshInstance3D{Name="Zusatzladung"};
            extraBasket.AddChild(extraCargo);cart.AddChild(extraBasket);
        }
        cart.Visible=true;
        groundOffset=0;
        if(map!=null){
            Steer(map);
            var contact=Position+Basis*new Vector3(0,0,Offset+Axle.Z);
            var cell=new Cell(Mathf.FloorToInt(contact.X),Mathf.FloorToInt(contact.Z));
            // Match the raised paving used by WorldView. The tyre may have reached
            // the next cell even while the worker is still on the previous surface.
            groundOffset=(floor?.Contact(contact.X,contact.Z)??(map.Speed(cell)>1.5?.077f:0f))-Position.Y;
        }
    }

    void Push(float walkMetres,float setDown)
    {
        // Pivot the load around the axle. Rotation follows actual travel, including pauses.
        cart!.Transform=new(Basis.Identity,new Vector3(0,groundOffset,Offset));
        var tip=Pitch(.215f*(1-setDown)-groundOffset*.85f);
        frame.Transform=new(tip,Axle-tip*Axle);
        tyre.Transform=new(Pitch((walkMetres/Radius)%MathF.Tau),Axle);
        float scale=secondCount>0?.896f:1f;
        float z=secondCount>0?-.112f:.046f;
        var basis=Basis.Identity.Scaled(Vector3.One*scale);
        float y=.489f+.139f*scale;
        basket.Transform=cart.Transform*frame.Transform*new Transform3D(basis,new(0,y,z));
        extraBasket.Visible=secondCount>0;
        if(extraBasket.Visible)extraBasket.Transform=frame.Transform*new Transform3D(basis,new(0,y,.203f));
    }

    void Steer(WayMap map)
    {
        // The portals are usually half a metre from the wall. Turn the worker
        // and the load together to occupy a clear aisle alongside the entrance.
        var position=Position;
        bool Open(float angle){
            float dx=MathF.Sin(angle),dz=MathF.Cos(angle);
            // Separating axes of the two rectangles and of each obstacle cell.
            // A corner can clip a rim even when all centre-line probes are clear.
            float ax=MathF.Abs(dx),az=MathF.Abs(dz),cellRadius=(ax+az)*.5f;
            bool Clear(float start,float end,float halfWidth){
                float half=(end-start)*.5f;
                float cx=position.X+dx*(start+half),cz=position.Z+dz*(start+half);
                float rx=az*halfWidth+ax*half,rz=ax*halfWidth+az*half;
                for(int x=Mathf.FloorToInt(cx-rx);x<=Mathf.FloorToInt(cx+rx);x++)
                for(int z=Mathf.FloorToInt(cz-rz);z<=Mathf.FloorToInt(cz+rz);z++){
                    if(map.Free(new Cell(x,z)))continue;
                    float a=x+.5f-cx,b=z+.5f-cz;
                    if(MathF.Abs(a*dz-b*dx)<halfWidth+cellRadius&&
                       MathF.Abs(a*dx+b*dz)<half+cellRadius)return false;
                }
                return true;
            }
            return Clear(.015f,1.28f,.33f)&&Clear(1.24f,1.44f,.11f);
        }
        float yaw=Rotation.Y;
        clearTurn=0;
        if(Open(yaw)){
            if(gatherAtBed){
                for(int i=1;i<=8;i++){
                    float a=.1075f*i;
                    if(!Open(yaw+a))break;
                    clearTurn=a;
                }
            }
            return;
        }
        for(int i=1;i<=16;i++){
            float delta=i*Mathf.Pi/16;
            if(Open(yaw+delta)){Rotation=new(0,yaw+delta,0);return;}
            if(Open(yaw-delta)){Rotation=new(0,yaw-delta,0);return;}
        }
        // Try the cardinal centre lines of especially narrow passages.
        for(int i=0;i<4;i++)if(Open(i*Mathf.Pi*.5f)){Rotation=new(0,i*Mathf.Pi*.5f,0);return;}
    }
}
