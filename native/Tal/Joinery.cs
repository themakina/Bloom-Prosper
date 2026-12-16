using Godot;
namespace Tal;

public static partial class Architecture
{
    sealed partial class Builder
    {
        // Local section in metres. A repeated ring gives a crisp change of
        // normal, a sequence of different radii a soft rolled lip. Work from
        // the underside up and then back into the hollow part.
        void Wheel(Vector3 foot,Color tint,Coat finish,int facets,params (float r,float y)[] section)
        {
            if(!surfaces.TryGetValue(finish,out var s))surfaces[finish]=s=new();
            int stride=facets+1,first=s.position.Count;
            float arc=0;
            Vector2 Point(int n)=>new(section[n].r,section[n].y);
            for(int k=0;k<section.Length;k++){
                var here=Point(k);
                var prev=k==0?Vector2.Zero:here-Point(k-1);
                var next=k==section.Length-1?Vector2.Zero:Point(k+1)-here;
                var tangent=(prev.Normalized()+next.Normalized()).Normalized();
                arc+=prev.Length();
                float tone=.91f+.08f*tangent.X+.06f*tangent.Y;
                for(int i=0;i<=facets;i++){
                    var spoke=X*Mathf.Cos(Mathf.Tau*i/facets)+Z*Mathf.Sin(Mathf.Tau*i/facets);
                    var normal=spoke*tangent.Y-Y*tangent.X;
                    s.Add(origin+basis*(foot+spoke*here.X+Y*here.Y),basis*normal,
                        new(i/(float)facets,arc),Tone(tint,tone));
                    if(i==0||k==0||prev.IsZeroApprox())continue;
                    int f=first+(k-1)*stride+i-1;
                    if(section[k-1].r>0){s.indices.Add(f);s.indices.Add(f+1);s.indices.Add(f+stride);}
                    if(here.X>0){s.indices.Add(f+1);s.indices.Add(f+stride+1);s.indices.Add(f+stride);}
                }
            }
        }

        // Chamfered seat and tabletop boards. Run the grain along the long axis
        // through the whole piece, bevel the eight outer edges in the section.
        void Lath(Vector3 centre,Vector3 along,Vector3 across,float depth,Color color)
        {
            var n=along.Cross(across).Normalized();
            float bevel=MathF.Min(.004f,depth*.18f);
            var a=across*.5f;
            var b=n*(depth*.5f);
            var x=a-across.Normalized()*bevel;
            var y=b-n*bevel;
            var edge=new[]{a+y,x+b,-x+b,-a+y,-a-y,-x-b,x-b,a-y};
            var start=centre-along*.5f;
            var end=centre+along*.5f;
            for(int i=0;i<8;i++){
                var l=edge[i];var r=edge[(i+1)%8];
                Panel(Coat.Joinery,color,l+r,start+l,end+l,end+r,start+r);
                Panel(Coat.Joinery,Tone(color,.77f),along,end,end+l,end+r);
                Panel(Coat.Joinery,Tone(color,.77f),-along,start,start+l,start+r);
            }
        }

        void BistroSeat(float x,float z,float angle,Color metal)
        {
            var previous=basis;var anchor=origin;
            origin+=basis*(X*x+Z*z);
            basis*=new Basis(Y,angle);
            Color wood=new("b78454");
            foreach(int side in new[]{-1,1}){
                var at=X*(.211f*side);
                var front=at+Z*.187f;
                var back=at-Z*.186f;
                var hip=at+Y*.421f-Z*.167f;
                var shoulder=hip+Y*.464f-Z*.102f;
                Turn(front,hip,.014f,.013f,metal);
                Turn(back-X*.025f*side,at+Y*.421f+Z*.169f-X*.025f*side,.014f,.014f,metal);
                Turn(hip,shoulder,.014f,.013f,metal);
                Turn(hip,at+Y*.421f+Z*.193f,.015f,.014f,metal);
                Turn(at-Z*.006f+Y*.21f-X*.037f*side,at-Z*.006f+Y*.21f+X*.019f*side,.013f,.013f,brass);
                Turn(front,front+Y*.024f,.019f,.018f,shadow);
                Turn(back-X*.025f*side,back-X*.025f*side+Y*.024f,.019f,.018f,shadow);
            }
            Turn(new(-.19f,.14f,-.068f),new(.19f,.14f,-.068f),.01f,.01f,metal);
            for(int i=0;i<7;i++){
                float v=i/6f;
                var p=Y*(.439f+.017f*Mathf.Pow(2*v-1,2))+Z*((v-.5f)*.38f);
                Lath(p,X*.474f,Z*.056f,.022f,Vary(wood));
            }
            for(int j=0;j<4;j++){
                var p=Y*(.607f+.075f*j)-Z*(.181f+.0165f*j);
                Lath(p,X*.486f,new(0,.064f,-.014f),.02f,Vary(wood));
                for(int h=-1;h<=1;h+=2){
                    var pin=p+X*(.211f*h);
                    Turn(pin+Z*.009f,pin+Z*.014f,.006f,.005f,brass,Coat.Iron,8);
                }
            }
            basis=previous;origin=anchor;
        }

        void BistroTable(Color metal)
        {
            Wheel(Vector3.Zero,metal,Coat.Iron,24,(0,0),(.306f,0),(.316f,.031f),(.302f,.044f),(.13f,.057f),
                (.083f,.113f),(.068f,.12f),(.058f,.156f),(.052f,.613f),(.081f,.65f),(.086f,.696f));
            foreach(float x in new[]{-.245f,.245f})Box(x,.69f,0,.035f,.042f,.824f,metal,Coat.Iron);
            foreach(float z in new[]{-.201f,.201f})Box(0,.65f,z,.555f,.043f,.038f,metal,Coat.Iron);
            Box(0,.65f,0,.055f,.04f,.453f,metal,Coat.Iron);
            for(int j=-5;j<=5;j++){
                float r=j*.086f;
                float length=2*MathF.Sqrt(.496f*.496f-r*r);
                var colour=Vary(new Color("bb8554"));
                if(j==0){
                    foreach(float d in new[]{-.264f,.264f})
                        Lath(new(d,.726f,0),X*.464f,Z*.081f,.03f,colour);
                    continue;
                }
                Lath(new(0,.726f,r),X*length,Z*.081f,.03f,colour);
            }
            Wheel(Y*.742f,brass,Coat.Iron,20,(.026f,0),(.046f,0),(.043f,.004f),(.026f,.005f));
            foreach(int side in new[]{-1,1}){
                var saucer=new Vector3(.221f*side,.741f,.138f*side);
                var glaze=side>0?new Color("426f70"):new Color("ead7b8");
                Wheel(saucer,glaze,Coat.Stoneware,18,(.049f,0),(.082f,.009f),(.083f,.014f),(.056f,.008f),(0,.008f));
                Wheel(saucer,glaze,Coat.Stoneware,20,(.026f,.008f),(.029f,.012f),(.036f,.022f),
                    (.044f,.079f),(.044f,.084f),(.04f,.084f),(.038f,.065f),(.023f,.018f),(0,.018f));
                Turn(saucer+Y*.061f,saucer+Y*.063f,.038f,.038f,old,Coat.Stoneware,20);
                Vector3 Loop(float t)=>saucer+X*(side*(.035f+.031f*Mathf.Sin(t)))+Y*(.05f-.022f*Mathf.Cos(t));
                for(int i=0;i<10;i++)Turn(Loop(i*.31416f),Loop((i+1)*.31416f),.004f,.004f,glaze,Coat.Stoneware,6,false);
            }
        }

        void Parasol(Color canvas)
        {
            Turn(Y*.09f,Y*2.42f,.024f,.02f,timber,Coat.Joinery,16);
            Turn(Y*1.87f,Y*1.946f,.035f,.032f,brass);
            Wheel(Y*2.375f,brass,Coat.Iron,16,(.064f,0),(.064f,.018f),(.031f,.027f),(.023f,.063f),(0,.07f));
            const int ribs=10;
            Vector3 Dir(int i)=>new(Mathf.Cos(i*Mathf.Tau/ribs),0,Mathf.Sin(i*Mathf.Tau/ribs));
            for(int i=0;i<ribs;i++){
                var beam=Dir(i);
                var edge=Dir(i+1);
                var tint=i%2==0?canvas:new Color("edddba");
                Vector3 Cloth(float u,float v){
                    float slump=Mathf.Sin(Mathf.Pi*u);
                    return beam.Lerp(edge,u)*(1.218f*v)+Y*(2.38f-v*(.209f+.115f*v+.041f*slump));
                }
                for(int j=0;j<4;j++){
                    float u=j*.25f,w=u+.25f;
                    for(int k=0;k<4;k++){
                        float r=k*.25f,r2=r+.25f;
                        var q=Cloth(u,r);var b=Cloth(u,r2);var c=Cloth(w,r2);
                        Panel(Coat.Canvas,tint,Y,q,b,c,k==0?null:Cloth(w,r),.94f);
                        if(j==0){
                            Turn(q-Y*.017f,b-Y*.017f,.012f,.011f,oak,Coat.Joinery,7,false);
                            Turn(q+Y*.002f,b+Y*.002f,.003f,.003f,chalk,Coat.Canvas,5,false);
                        }
                    }
                    Vector3 Hem(float t)=>Cloth(t,1)-Y*(.103f+.038f*Mathf.Sin(t*Mathf.Pi));
                    Panel(Coat.Canvas,tint,beam,Cloth(u,1),Cloth(w,1),Hem(w),Hem(u),.9f);
                    Turn(Hem(u),Hem(w),.004f,.004f,chalk,Coat.Canvas,6,false);
                }
                Turn(Y*1.91f,Cloth(0,.5f)-Y*.016f,.009f,.01f,oak,Coat.Joinery,7);
                Turn(Cloth(0,1)-Y*.018f,Cloth(0,1)+beam*.016f-Y*.018f,.015f,.011f,brass);
            }
        }

        public void Terrace(int variant)
        {
            int season=variant/3;
            var colour=new Color(new[]{"32786f","a45639","4e647e"}[variant%3]);
            var frame=new Color("304947");
            Box(0,-.015f,0,3.97f,.116f,2.96f,new("766751"),Coat.Mineral);
            PatioFlags();
            origin=TerraceTable;
            BistroTable(frame);
            BistroSeat(TerraceChair.X,TerraceChair.Y,TerraceChairTurn,frame);
            BistroSeat(.806f,-.078f,-1.38f,frame);
            Parasol(colour);
            Face();
            TerraceFlowers(season,colour);
            Hortensia(new(1.603f,.076f,.878f),season,true);
            Hortensia(new(-1.164f,.076f,-1.053f),season,false);
        }
    }
}
