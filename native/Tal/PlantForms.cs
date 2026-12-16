using Godot;
using V=Godot.Vector3;
using static System.MathF;
namespace Tal;

public static partial class Crops
{
    internal static void Stress(Node3D bed)
    {
        if(bed.GetNodeOrNull<MeshInstance3D>("Kultur") is {} plant)Dress(plant,LeafState.Exposed);
    }

    sealed partial class Geometry
    {
        // Compound fans face the sky obliquely. Each pinna folds along its
        // rachis, so the blade still catches light from a side-on camera.
        void Pinna(V origin,V axis,V facing,float width,Color green,bool simple=false)
        {
            var a=axis.Normalized();
            var across=facing.Cross(a).Normalized();
            var normal=a.Cross(across);
            var mid=origin+axis*.46f;
            int k=positions.Count;
            Add(origin,normal,Tint(green,.67f),new(0,0),7);
            Add(mid-across*width,(normal-across*.46f).Normalized(),green,new(-1,.46f),7);
            Add(origin+axis,normal,Tint(green,1.08f),new(0,1),7);
            Add(mid+across*width,(normal+across*.46f).Normalized(),green,new(1,.46f),7);
            if(simple){Quad(k,k+1,k+2,k+3,true,false);return;}
            int rib=Add(mid+normal*(width*.31f),normal,Tint(green,1.23f),new(0,.46f),7);
            for(int j=0;j<4;j++)Face(rib,k+j,k+(j+1)%4,true,false);
            Quad(k,k+1,k+2,k+3,false,true);
        }

        void CarrotFrond(V root,V stem,V d,float s,Color green)
        {
            var side=d.Cross(Up);
            var bend=root+stem*.48f-d*(.024f*s)+side*(Rand(-.026f,.026f)*s);
            var tip=root+stem;
            Stalk(root,bend,.0053f*s,.0033f*s,new("7b9d3e"));
            Stalk(bend,tip,.0033f*s,.0016f*s,green);
            float roll=Rand(-.71f,.71f);
            float fan=Rand(.91f,1.19f)*s;
            int pairs=random.Next(5,9);
            for(int i=0;i<pairs;i++){
                float level=i/(float)(pairs-1);
                var axis=i<2?bend-root:tip-bend;
                var up=axis.Normalized();
                var flank=side.Rotated(up,roll*(level+.4f)+.21f*Sin(i));
                var facing=up.Cross(flank).Normalized();
                if(facing.Y<0)facing=-facing;
                for(int sign=-1;sign<=1;sign+=2){
                    float t=i<2?.61f+.23f*i:.079f+.77f*(i-2)/(pairs-3);
                    var start=(i<2?root:bend)+axis*(t+sign*.017f);
                    float length=fan*(.112f-.071f*level)*Rand(.88f,1.06f);
                    var pinna=(flank*(sign*(1-.39f*level))+up*(.38f+.52f*level))*length;
                    Pinna(start,pinna,facing,.0057f*s,green);
                    var fork=start+pinna*.46f+facing*(.0028f*s);
                    Pinna(fork,pinna*.34f+up*(length*.42f),facing,.0039f*s,green,true);
                    Pinna(fork,pinna*.38f-up*(length*.24f),facing,.004f*s,green,true);
                    if(level<.87f){
                        var rootlet=start+pinna*.23f+facing*(.0013f*s);
                        var branch=pinna*.26f+up*(length*.47f);
                        Pinna(rootlet,branch,facing,.004f*s,green,true);
                        Pinna(rootlet+branch*.47f,branch*.36f+pinna*.156f,facing,.003f*s,green,true);
                        Pinna(start+pinna*.71f,pinna*.19f-up*(length*.17f),facing,.0036f*s,green,true);
                    }
                }
            }
            Pinna(tip,(tip-bend)*.24f,(tip-bend).Cross(side).Normalized(),.008f*s,green);
        }

        // A loaded pedicel hangs from the same fork that bore the flower.
        // Keep the entire curve at distance so the fruit stays attached.
        void FruitStem(V fork,V shoulder,V end,float size)
        {
            var last=fork;
            for(int i=1;i<=4;i++){
                float t=.25f*i;
                var point=fork.Lerp(shoulder,t).Lerp(shoulder.Lerp(end,t),t);
                Stalk(last,point,.0037f*size,.0037f*size,new("62812c"));
                last=point;
            }
        }

        void Berry(V tip,float s,Color color)
        {
            int first=positions.Count;
            var berry=tip-Up*.059f*s;
            Bulb(berry,Up,.041f*s,.059f*s,color,12,8,.37f);
            for(int k=0;k<7;k++)
                Blade(tip+Up*.002f*s,(Dir(k*Tau/7)*.043f-Up*.009f)*s,.013f*s,new("698328"));
            for(int k=0;k<19;k++){
                float y=-.74f+k*.084f;
                float r=.040f*Sqrt(1-y*y)*(1+y*.37f);
                var seed=berry+Dir(k*Step)*(r*s)+Up*(y*.059f*s);
                Bulb(seed,Up,.0023f*s,.0039f*s,new("f8ce6d"),4,2,detail:true,organ:5);
            }
            LinkFruit(first,tip);
        }

        // A cane stays in its planting hole through all later growth stages.
        // Carry only the stem end of each jute loop with the shoot in the wind.
        void Cane(V root,V low,V high,float yaw,float internode)
        {
            var straw=new Color("c29b60").Lerp(new("a7894e"),.5f+.45f*Sin(3*yaw));
            var foot=root+Dir(yaw+.92f)*.094f-Up*.061f;
            float length=internode*9.52f+.21f;
            var tip=foot+Up*length+Dir(yaw)*.041f;
            Stalk(foot,tip,.0156f,.0128f,straw,false,8);
            for(int i=1;i<=6;i++){
                var node=foot.Lerp(tip,i*.147f+.032f*Sin(yaw+i));
                float r=.0173f-.00041f*i;
                Stalk(node-Up*.008f,node,r-.001f,r,Tint(straw,.64f),true,8);
                Stalk(node,node+Up*.007f,r,r-.001f,Tint(straw,1.21f),true,8);
            }
            int cap=Add(tip,Up,Tint(straw,.48f),default,8);
            for(int i=0;i<6;i++)Add(tip+Dir(i*Tau/6)*.0128f,Up,straw,default,8);
            for(int i=0;i<6;i++)Face(cap,cap+1+i,cap+1+(i+1)%6);
            void Loop(V shoot,float radius){
                var stake=foot.Lerp(tip,(shoot.Y-foot.Y)/length);
                var dir=(shoot-stake).Normalized();
                var side=dir.Cross(Up);
                var twine=new Color("aa7b47");
                void Thread(V a,V b,float u,float v,bool detail){
                    int first=positions.Count;
                    Stalk(a,b,.0031f,.0032f,twine,detail,9);
                    for(int i=first;i<positions.Count;i++)bladeCoordinates[i]=new((i-first)%2==0?u:v,0);
                }
                var cross=stake.Lerp(shoot,.5f)-Up*.009f;
                for(int sign=-1;sign<=1;sign+=2){
                    var a=stake+side*(sign*.016f);
                    var b=shoot-side*(sign*radius);
                    Thread(a,cross,0,.5f,false);Thread(cross,b,.5f,1,false);
                    Thread(a,stake-dir*.018f,0,0,false);
                    Thread(b,shoot+dir*radius,1,1,false);
                }
                Thread(cross,cross+side*.019f-Up*.033f,.5f,.5f,true);
                Thread(cross,cross-side*.009f-Up*.018f,.5f,.5f,true);
            }
            Loop(low,.016f);Loop(high,.009f);
        }

        // A shallow stem cavity, broad shoulders and a warmer blossom end.
        // The socket stays at the same vertex in both index buffers.
        void TomatoSkin(V stem,float r,Color color,float shape,float age)
        {
            const int slices=16,rings=10;
            int first=positions.Count;
            float h=r*(.84f+.21f*shape);
            float flutes=.012f+.057f*shape;
            float green=Math.Clamp((.87f-age)*1.6f,.035f,.43f);
            for(int j=0;j<=rings;j++){
                float latitude=PI*j/rings,y=Cos(latitude),span=Sin(latitude);
                float rise=h*(y-.88f-.12f*Pow(Max(y,0),18)+.039f*Pow(Max(-y,0),18));
                for(int k=0;k<slices;k++){
                    float a=Tau*k/slices,t=5*a+.63f*shape;
                    float lobe=flutes*(1+.37f*y);
                    float radius=r*span*(1+.076f*y)*(1+lobe*Cos(t));
                    var d=Dir(a);
                    var n=(d*span+Up*(y-.72f*Pow(Max(y,0),11))+
                        d.Cross(Up)*(5*lobe*Sin(t)*span)).Normalized();
                    var c=color.Lerp(new("789135"),green*Pow(Max(0,y),3));
                    var pos=stem+Up*rise+d*radius;
                    Add(pos,n,Tint(c,(.89f+.13f*y)*(1+.047f*Cos(t))),default,2);
                }
                if(j==0)continue;
                for(int k=0;k<slices;k++){
                    int u=first+j*slices+k,v=first+j*slices+(k+1)%slices;
                    Quad(u,v,v-slices,u-slices,true,false);
                    if(j%2==0&&k%2==0){
                        v=first+j*slices+(k+2)%slices;
                        Quad(u,v,v-slices*2,u-slices*2,false,true);
                    }
                }
            }
        }

        // Each curling tendril grows out of a runner node. It shares the
        // motion of the runner and does not inherit the adjacent leaf hinge.
        void Tendril(V joint,V d,float size,float spin)
        {
            var side=d.Cross(Up);
            var pole=(Up*.79f+d*.61f).Normalized();
            var across=side.Cross(pole);
            var neck=joint+(Up*.038f+d*.043f)*size;
            var green=new Color("a6b63e");
            Stalk(joint,neck,.0039f*size,.003f*size,green,true);
            var prev=neck;
            for(int j=1;j<=20;j++){
                float t=j/20f,theta=spin*t*Tau*2.35f;
                var loop=(side*Cos(theta)+across*Sin(theta))*(.019f-.01f*t)-side*.019f;
                var next=neck+(loop+pole*(.089f*t))*size;
                Stalk(prev,next,.0028f*size,.0024f*size,green,true);
                prev=next;
            }
        }

        // Rib grooves follow the meridians, easing into a flattened base
        // and a recessed calyx. The lowest vertex is the furrow attachment.
        void Rind(V center,float radius,float height,Color amber,float angle,int ribs)
        {
            int steps=ribs*4,first=positions.Count;
            const int bands=14;
            for(int j=0;j<=bands;j++){
                float t=PI*j/bands,reach=Sin(t),rise=-Cos(t);
                if(j==0||j==bands)reach=0;
                for(int k=0;k<steps;k++){
                    float a=Tau*k/steps;
                    float lobe=a*ribs+.39f*rise+.06f*Sin(3*a+angle);
                    float furrow=.5f+.5f*Cos(lobe);
                    float flute=furrow*furrow;
                    float r=reach*(1.096f-.169f*flute+.017f*Sin(3*a+angle))*(1-.043f*rise);
                    var d=Dir(a+angle);
                    var pt=center+d*(r*radius)+Up*((rise-.19f*Pow(Max(rise,0),9))*height);
                    var n=(d*reach*height+Up*rise*radius-
                        d.Cross(Up)*(.169f*ribs*furrow*Sin(lobe)*reach*height)).Normalized();
                    var c=Tint(amber,(.93f+.13f*rise)*(1-.18f*flute+.061f*Cos(a*3+angle)));
                    c=c.Lerp(new Color("775025"),.23f*Pow(Abs(rise),4));
                    Add(pt,n,c,new(r*Cos(a)*radius,r*Sin(a)*radius),2);
                }
                if(j==0)continue;
                for(int k=0;k<steps;k++){
                    int u=first+j*steps+k,v=first+j*steps+(k+1)%steps;
                    Quad(u,v,v-steps,u-steps,true,false);
                    if(k%2==0&&j%2==0){
                        v=first+j*steps+(k+2)%steps;
                        Quad(u,v,v-2*steps,u-2*steps,false,true);
                    }
                }
            }
        }

        void TomatoTruss(V node,float s,float angle,int level,int stage,bool trained)
        {
            var d=Dir(angle);
            float bearing=.5f+.5f*Sin(angle*2.7f+level*4.06f);
            int count=bearing<.36f?2:bearing<.8f?3:4;
            float load=(stage==3?.28f:1)*(.46f+.13f*count);
            var fork=node+(d*(trained?.296f:.227f)+Up*(.096f-.102f*load))*s;
            var arc=node.Lerp(fork,.52f)+Up*(.046f*s);
            Stalk(node,arc,.009f*s,.007f*s,new("69972f"));
            Stalk(arc,fork,.007f*s,.005f*s,new("79943b"));
            for(int k=0;k<count;k++){
                float sign=k%2==0?1:-1;
                var arm=d.Cross(Up)*(.098f*sign)+d*(.026f+k*.094f);
                var shoulder=fork+(arm*.82f+Up*.032f)*s;
                float age=Math.Clamp(.92f+.22f*bearing-.116f*level-.074f*k,0,1);
                var tip=fork+(arm-Up*(.033f+(.052f+.107f*age)*load)*(level==0?.62f:1))*s;
                if(stage==3&&age<.736f||level==3&&k==count-1){
                    var flower=fork+(arm+Up*.011f)*s;
                    Stalk(fork,flower,.004f*s,.002f*s,new("719033"));
                    Flower(flower,(d+Up*.25f).Normalized(),.048f*s,6,new("ffc834"),new("b88012"));
                    continue;
                }
                FruitStem(fork,shoulder,tip,s);
                // Lower trusses turn first. Unripe plants retain green fruit at the tip.
                var c=stage==3?new Color("75982e").Lerp(new("f39224"),Mathf.SmoothStep(.76f,.93f,age))
                .Lerp(new("eb3f12"),Mathf.SmoothStep(.88f,1f,age)*(level==0?.93f:.42f)):age<.64f?
                    new Color("849838").Lerp(new("f39a37"),age/.64f):
                    new Color("f39a37").Lerp(new("ec2a0b"),Math.Clamp((age-.64f)*4.84f,0,1));
                if(trained&&stage==3&&level<=1)
                    c=c.Lerp(new("ee4013"),Mathf.SmoothStep(.789f,.971f,age)*.84f);
                float r=(.049f+.034f*age)*s*(stage==3?(trained?.954f:.88f):1);
                int first=positions.Count;
                TomatoSkin(tip,r,c,.5f+.47f*Sin(angle*1.63f+k*2.9f),age);
                for(int q=0;q<5;q++){
                    var ray=Dir(q*Tau/5+angle);
                    var bend=tip+(ray*.32f+Up*.19f)*r;
                    Blade(tip,bend-tip,.153f*r,new("4b6728"));
                    Blade(bend,(ray*.52f-Up*(.17f+.055f*(q%3)))*r,.112f*r,new("688835"));
                }
                LinkFruit(first,tip);
            }
        }

        void Herb(V p,float s,float angle,int stage,bool chive){
            if(chive){
                for(int i=0;i<30;i++){
                    var d=Dir(i*Step+angle);
                    V root=p+d*(s*.034f),elbow=root+(Up*.18f+d*.029f)*s;
                    V tip=elbow+(Up*Rand(.08f,.23f)+d*Rand(.025f,.117f))*s;
                    Color c=Tint(new("4f9151"),Rand(.79f,1.21f));
                    Stalk(root,elbow,.0057f*s,.0046f*s,c);
                    Stalk(elbow,tip,.0046f*s,.001f*s,c);
                    if(stage==4&&i%14==0){
                        Bulb(tip,Up,.024f*s,.022f*s,new("af6eae"),6,4);
                        for(int j=0;j<12;j++){
                            var axis=(Dir(j*Step)+Up*(j/5f-.74f)).Normalized();
                            Bulb(tip+axis*s*.022f,axis,.0056f*s,.012f*s,new("e4a5d6"),4,2,detail:true);
                        }
                    }
                }
                return;
            }
            for(int j=0;j<4;j++){
                var d=Dir(angle+Step*j);
                var tip=p+(Up*(.42f-.046f*j)+d*(.05f+.029f*j))*s;
                Stalk(p,tip,.008f*s,.003f*s,new("83aa4e"));
                for(int i=0;i<5;i++){
                    var at=p.Lerp(tip,.33f+i*.16f);
                    var pair=Dir(angle+i*PI*.5f+Step*j);
                    for(int side=-1;side<=1;side+=2)
                        Leaf(at,pair*side,(.127f-.011f*i)*s,(.057f-.006f*i)*s,(i-1)*.012f*s,.037f*s,-.36f,
                            Tint(new("62ac32"),.81f+.081f*i),.02f);
                }
            }
        }

        void Greens(V p,float s,float angle,int stage,string form){
            bool beet=form=="beet",bulb=form=="kohlrabi",kale=form=="kale",
                chard=form=="chard",spinach=form=="spinach";
            var green=new Color(form switch{"beet"=>"446538","chard"=>"386e3a","kale"=>"3f6950","kohlrabi"=>"639567",_=>"417e36"});
            var stem=new Color(beet?"a5324d":chard?"ecc481":kale?"8faf80":bulb?"b2c764":"7eac45");
            float height=(kale?.53f:bulb?.21f:beet?.06f:0)*s;
            V heart=p+Up*height;
            if(kale||bulb)Stalk(p,heart,.025f*s,.017f*s,stem);
            if((beet||bulb)&&stage>=3){
                float r=(bulb?.12f:.089f)*s;
                Bulb(p+Up*s*(bulb?.138f:.044f),Up,r,r*.94f,beet?new("8c2345"):new("bace72"),12,8,.033f);
            }
            int leaves=kale?16:chard?10:spinach?13:8;
            for(int i=0;i<leaves;i++){
                float level=i/(float)leaves;
                var d=Dir(angle+i*Step);
                var origin=kale?p.Lerp(heart,.31f+.69f*level):heart;
                bool outer=level<.55f;
                float length=s*(1-.38f*level);
                var a=origin+(d*(spinach?.027f:.072f)+Up*(chard?.167f:spinach?.048f:.097f))*length;
                Stalk(origin,a,length*(chard?.017f:.008f),length*.006f,stem);
                float rise=spinach?.099f:chard?.33f:beet?.22f:kale?.182f:.178f;
                float reach=(kale?.266f:bulb?.197f:chard?.185f:.16f)*(outer?1.06f:.72f)*length;
                float tip=length*(rise*(.42f+level)+(outer?-.06f:.08f));
                Leaf(a,d,reach,length*(kale?.118f:chard?.097f:.072f),tip,.061f*length,
                    kale?.59f:.29f,Tint(green,Rand(.90f,1.18f)+.21f*level),kale?.41f:chard?.16f:.055f,kale?12:8);
                if(chard||beet||kale){
                    V mid=a+d*(.5f*reach)+Up*(tip*.5f+.062f*length);
                    Stalk(a,mid,.005f*length,.002f*length,stem,true);
                }
            }
        }

        void Pods(V p,float s,float angle,int stage,bool pea){
            // Set branch points and axils before flowers consume any randomness.
            var axils=new List<(V node,float bearing,float set,int count)>();
            int shoots=pea?random.Next(1,3):random.Next(3,5);
            float stature=(pea?.92f:.51f)*Rand(.87f,1.08f);
            var stem=new Color(pea?"799844":"568535");
            for(int j=0;j<shoots;j++){
                int nodes=pea?random.Next(6,9):random.Next(4,7);
                float turn=angle+j*Step+Rand(-.26f,.26f);
                V outward=Dir(turn),side=Dir(turn+PI*.5f);
                float reach=(pea?.13f:.196f)*Rand(.74f,1.13f);
                float rise=stature*(1-j*(pea?.19f:.082f));
                V prev=p;
                for(int i=1;i<=nodes;i++){
                    float t=(float)i/nodes;
                    var node=p+(Up*(rise*t)+outward*(reach*t*(1.55f-t*.55f))+
                        side*(.024f*Sin(t*Tau+j)+.013f*Cos(i*PI)))*s;
                    float girth=(.0094f-.0061f*t)*s;
                    Stalk(prev,node,girth+.001f*s,girth,stem);
                    prev=node;
                    float a=turn+i*(pea?PI+.24f:Step)+Rand(-.17f,.17f);
                    var d=Dir(a);
                    float size=s*(.76f+.26f*Sin(PI*t))*Rand(.86f,1.1f);
                    var end=node+(d*Rand(.081f,.119f)+Up*(.018f+.05f*t))*size;
                    Stalk(node,end,.0043f*s,.0026f*s,stem);
                    Color hue=Tint(new(pea?"719744":"4e8734"),Rand(.87f,1.12f));
                    if(pea){
                        // Paired leaflets and a terminal coiling tendril.
                        for(int k=-1;k<=1;k+=2){
                            Leaf(node.Lerp(end,.51f),Dir(a+1.24f*k),.086f*size,.038f*size,.024f*size,.026f*size,.25f,hue,.03f,8);
                            Leaf(end,Dir(a+.68f*k),.071f*size,.028f*size,.031f*size,.021f*size,.3f,Tint(hue,1.06f),.03f,8);
                        }
                        if(t>.45f){
                            var last=end;
                            var cross=Dir(a+PI*.5f);
                            for(int k=1;k<=13;k++){
                                float u=k/13f;
                                V tip=end+(d*(.092f*u)+Up*(.122f*u)+
                                    (cross*Sin(u*12)+Up*(Cos(u*12)-1))*(.017f*u))*s;
                                Stalk(last,tip,.0019f*s,.00136f*s,new("afc867"),true);last=tip;
                            }
                        }
                    }else{
                        for(int k=-1;k<=1;k++){
                            float length=k==0?.14f:.105f;
                            var ray=Dir(a+1.35f*k);
                            Leaf(end,ray,length*size,.054f*size,(-.02f+.054f*t)*size,
                                .035f*size,.29f,hue,.042f,8);
                        }
                    }
                    if(t>=.47f&&(i==nodes||i==nodes-1||random.NextDouble()<.68))
                        axils.Add((node,a+Rand(.33f,.92f),t,random.Next(1,3)));
                }
            }
            if(stage<3)return;
            foreach(var (node,a,t,count) in axils){
                var axis=Dir(a);
                var fork=node+(axis*Rand(.072f,.127f)+Up*.038f)*s;
                Stalk(node,fork,.0039f*s,.0023f*s,stem);
                for(int k=0;k<count;k++){
                    var d=Dir(a+.85f*(k-.42f));
                    var socket=fork+(d*.029f+Up*(.014f-.019f*k))*s;
                    Stalk(fork,socket,.0026f*s,.0019f*s,stem);
                    if(t==1||stage==3&&t>.68f){
                        Flower(socket,(Up+d).Normalized(),(pea?.028f:.021f)*s,5,
                            new(pea?"fff6e6":"ddaedb"),new("ddb85b"));
                        continue;
                    }
                    float maturity=stage==3?.36f:Math.Clamp(1.34f-.54f*t-.07f*k,.55f,1);
                    SplitPod(socket,d,s,pea,maturity);
                }
            }
        }

        // Two valves share the same rings, even in the distance mesh. The seam
        // bends with the axis. Developing seeds swell the skin from within.
        void SplitPod(V socket,V outward,float s,bool pea,float maturity){
            float length=(pea?.145f:.193f)*s*maturity*Rand(.85f,1.07f);
            float width=(pea?.016f:.0093f)*s*(.47f+.53f*maturity);
            float curve=Rand(.08f,.24f);
            int seeds=random.Next(4,8);
            var axis=(outward*Rand(.11f,.46f)-Up).Normalized();
            var across=outward.Cross(Up).Normalized();
            var face=across.Cross(axis).Normalized();
            var green=Tint(new(pea?"86ae39":"539337"),Rand(.9f,1.09f));
            var gold=new Color(pea?"b4cb53":"81a73e");
            int first=positions.Count;
            const int around=8,along=16;
            for(int i=0;i<=along;i++){
                float t=i/(float)along;
                V centre=socket+length*(axis*t+face*(curve*Sin(PI*t)-.055f*t*t));
                var arc=axis+face*(curve*PI*Cos(PI*t)-.11f*t);
                var flat=across.Cross(arc).Normalized();
                float envelope=Pow(Max(0,Sin(PI*t)),.42f);
                float swell=.84f+.16f*Cos(Tau*(t*seeds+.36f));
                float a=width*(.026f+envelope*(pea?1.06f:.89f));
                float b=width*(.026f+envelope*swell*(pea?.61f:.76f));
                for(int j=0;j<around;j++){
                    float u=j*Tau/around;
                    var n=(flat*(Cos(u)*b)+across*(Sin(u)*a)).Normalized();
                    var edge=centre+flat*(a*Cos(u))+across*(b*Sin(u));
                    float seam=j%4==0?.36f:0;
                    Add(edge,n,green.Lerp(gold,.17f*t+seam),new(t,j/(float)around),Pod);
                }
                if(i==0)continue;
                int row=first+i*around;
                for(int j=0;j<around;j++){
                    int next=(j+1)%around;
                    Quad(row-around+j,row+j,row+next,row-around+next,true,false);
                    if(i%2==0&&j%2==0){
                        next=(j+2)%around;
                        Quad(row-2*around+j,row+j,row+next,row-2*around+next,false,true);
                    }
                }
            }
        }

        void Courgette(V p,float s,float angle,int stage){
            for(int i=0;i<13;i++){
                var d=Dir(angle+Step*i);
                var fork=p+(d*Rand(.135f,.26f)+Up*Rand(.26f,.57f))*s;
                Stalk(p,fork,.024f*s,.013f*s,new("739741"));
                for(int j=-2;j<=2;j++){
                    var tip=Dir(angle+Step*i+j*.59f);
                    Leaf(fork,tip,(.234f-Abs(j)*.04f)*s,.087f*s,.056f*s,.072f*s,.22f,
                        Tint(new("497e50"),Rand(.88f,1.16f)),.21f,8);
                    Stalk(fork,fork+(tip*.11f+Up*.096f)*s,.004f*s,.0015f*s,new("a9ba8b"),true);
                }
            }
            if(stage<3)return;
            for(int i=0;i<6;i++){
                var d=Dir(angle+i*Tau/6);var axis=(d+Up*.38f).Normalized();
                var start=p+(Up*.12f+d*.048f)*s;
                var tip=start+axis*.30f*s;
                if(stage==4&&i%2==0){
                    Stalk(start,tip,.047f*s,.059f*s,new("2f652c"));
                    Bulb(tip,axis,.058f*s,.06f*s,new("507836"),10,6);
                    Bulb(tip+axis*.056f*s,axis,.012f*s,.01f*s,new("bb8639"));
                }else{
                    tip+=Up*.16f*s;
                    Stalk(p,tip,.012f*s,.01f*s,new("819642"));
                    Flower(tip,(Up+d*.75f).Normalized(),.085f*s,5,new("ffb01d"),new("de681b"));
                }
            }
        }
        void GardenForm(string model,V p,float s,float angle,int stage){
            switch(model){
                case "pea":case "bean":Pods(p,s,angle,stage,model=="pea");break;
                case "chive":case "basil":Herb(p,s,angle,stage,model=="chive");break;
                case "zucchini":Courgette(p,s,angle,stage);break;
                default:Greens(p,s,angle,stage,model);break;
            }
        }
    }
}

public partial class Hud
{
    void GardenIcon(string model,float x,float y,float size){
        float s=size*.01f;
        Vector2 P(float a,float b)=>new(x+s*a,y+s*b);
        void Stroke(float a,float b,float c,float d,float w,string col)=>DrawLine(P(a,b),P(c,d),new(col),Math.Max(1f,s*w),true);
        void Dot(float a,float b,float r,string col)=>DrawCircle(P(a,b),s*r,new(col),true,-1,true);
        void Blade(float angle,float length,float w,string col){
            var root=P(0,37);
            Vector2 d=new(Sin(angle),-Cos(angle)),n=d.Orthogonal()*w*s;
            var t=d*length*s;
            DrawColoredPolygon([root,root+t*.54f-n,root+t*.81f-n*.84f,root+t,root+t*.87f+n*.64f,root+t*.59f+n],new(col));
            DrawLine(root,root+t*.77f,new("b8cd75"),Math.Max(1f,s*2.15f),true);
        }
        if(model is "pea" or "bean" or "zucchini"){
            bool z=model=="zucchini";
            Stroke(-25,26,6,6,z?32:21,z?"366542":"629a3b");Stroke(4,8,27,-29,z?27:19,z?"396a47":"72a643");
            Dot(-25,26,z?16:11,z?"3e7446":"729435");Dot(25,-28,z?13:9,"719435");
            Stroke(22,-30,36,-43,7,"95a741");
            if(model=="pea")for(int i=0;i<5;i++)Dot(-22+11*i,24-8*i-i*i*.94f,7,"d2e968");
            else Stroke(-26,23,19,-27,4,"a0be64");
            if(model=="bean")Stroke(-37,8,5,-42,10,"8bbb49");
        }else{
            int n=model=="chive"?11:model=="basil"?4:6;
            for(int i=0;i<n;i++)Blade((i-n*.5f+.5f)*1.26f/n,80-Abs(i-n*.5f)*6,
                model=="chive"?2:14,model switch{"kale"=>"528072","chard"=>"397338","spinach"=>"529341","basil"=>"7ebf3e",_=>"69a254"});
            if(model is "beet" or "kohlrabi"){
                Dot(0,9,31,model=="beet"?"902744":"a5be4c");
                Dot(-8,-2,14,model=="beet"?"c84c60":"d1e578");
                if(model=="beet")Stroke(0,38,-8,47,5,"862440");
            }
            if(model=="chard")for(int k=-1;k<=1;k++)Stroke(0,36,23*k,-12,6,"e67c57");
            if(model=="kale")for(int i=0;i<6;i++)Dot(14*i-35,3*i%7-19,10,"498271");
            if(model=="chive"){Dot(9,-35,12,"bd7ac3");Dot(-13,-23,10,"c889cd");}
        }
    }
}
