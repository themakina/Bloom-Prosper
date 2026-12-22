using Godot;  // ↳ Importiert Godot
using V=Godot.Vector3;  // ↳ Verwendet V als Kürzel für Godot.Vector3
using static System.MathF;  // ↳ Importiert System.MathF
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public static partial class Crops  // ↳ Definiert die Klasse Crops
{  // ↳ Beginn von Crops
    internal static void Stress(Node3D bed)  // ↳ Definiert die Aktion Stress
    {  // ↳ Beginn von Stress
        if(bed.GetNodeOrNull<MeshInstance3D>("Kultur") is {} plant)Dress(plant,LeafState.Exposed);  // ↳ Ruft Dress auf, falls bed.GetNodeOrNull<MeshInstance3D>…
    }  // ↳ Ende von Stress

    sealed partial class Geometry  // ↳ Definiert die Klasse Geometry
    {  // ↳ Beginn von Geometry
        // Compound fans face the sky obliquely. Each pinna folds along its
        // rachis, so the blade still catches light from a side-on camera.
        void Pinna(V origin,V axis,V facing,float width,Color green,bool simple=false)  // ↳ Definiert die Aktion Pinna
        {  // ↳ Beginn von Pinna
            var a=axis.Normalized();  // ↳ Initialisiert a mit axis.Normalized()
            var across=facing.Cross(a).Normalized();  // ↳ Initialisiert across mit facing.Cross(a).Normalized()
            var normal=a.Cross(across);  // ↳ Initialisiert normal mit a.Cross(across)
            var mid=origin+axis*.46f;  // ↳ Initialisiert mid mit origin+axis*.46f
            int k=positions.Count;  // ↳ Initialisiert k mit positions.Count
            Add(origin,normal,Tint(green,.67f),new(0,0),7);  // ↳ Ruft Add auf
            Add(mid-across*width,(normal-across*.46f).Normalized(),green,new(-1,.46f),7);  // ↳ Ruft Add auf
            Add(origin+axis,normal,Tint(green,1.08f),new(0,1),7);  // ↳ Ruft Add auf
            Add(mid+across*width,(normal+across*.46f).Normalized(),green,new(1,.46f),7);  // ↳ Ruft Add auf
            if(simple){Quad(k,k+1,k+2,k+3,true,false);return;}  // ↳ Führt den Zweig aus, wenn simple
            int rib=Add(mid+normal*(width*.31f),normal,Tint(green,1.23f),new(0,.46f),7);  // ↳ Initialisiert rib mit Add(mid+normal*(width*.31f),normal,Tint…
            for(int j=0;j<4;j++)Face(rib,k+j,k+(j+1)%4,true,false);  // ↳ Wiederholt den Schritt, solange j<4
            Quad(k,k+1,k+2,k+3,false,true);  // ↳ Ruft Quad auf
        }  // ↳ Ende von Pinna

        void CarrotFrond(V root,V stem,V d,float s,Color green)  // ↳ Definiert die Aktion CarrotFrond
        {  // ↳ Beginn von CarrotFrond
            var side=d.Cross(Up);  // ↳ Initialisiert side mit d.Cross(Up)
            var bend=root+stem*.48f-d*(.024f*s)+side*(Rand(-.026f,.026f)*s);  // ↳ Initialisiert bend mit root+stem*.48f-d*(.024f*s)+side*(Rand(-…
            var tip=root+stem;  // ↳ Initialisiert tip mit root+stem
            Stalk(root,bend,.0053f*s,.0033f*s,new("7b9d3e"));  // ↳ Ruft Stalk auf
            Stalk(bend,tip,.0033f*s,.0016f*s,green);  // ↳ Ruft Stalk auf
            float roll=Rand(-.71f,.71f);  // ↳ Initialisiert roll mit Rand(-.71f,.71f)
            float fan=Rand(1.05f,1.32f)*s;  // ↳ Initialisiert fan mit Rand(1.05f,1.32f)*s
            int pairs=random.Next(5,9);  // ↳ Initialisiert pairs mit random.Next(5,9)
            for(int i=0;i<pairs;i++){  // ↳ Wiederholt den Schritt, solange i<pairs
                float level=i/(float)(pairs-1);  // ↳ Initialisiert level mit i/(float)(pairs-1)
                var axis=i<2?bend-root:tip-bend;  // ↳ Initialisiert axis mit je nach i<2 entweder bend-root oder tip-bend
                var up=axis.Normalized();  // ↳ Initialisiert up mit axis.Normalized()
                var flank=side.Rotated(up,roll*(level+.4f)+.21f*Sin(i));  // ↳ Initialisiert flank mit side.Rotated(up,roll*(level+.4f)+.21f*Sin…
                var facing=up.Cross(flank).Normalized();  // ↳ Initialisiert facing mit up.Cross(flank).Normalized()
                if(facing.Y<0)facing=-facing;  // ↳ Setzt facing auf -facing, falls facing.Y<0
                for(int sign=-1;sign<=1;sign+=2){  // ↳ Wiederholt den Schritt, solange sign<=1
                    float t=i<2?.61f+.23f*i:.079f+.77f*(i-2)/(pairs-3);  // ↳ Initialisiert t mit je nach i<2 entweder .61f+.23f*i oder .079f+.77f*(i-2)/…
                    var start=(i<2?root:bend)+axis*(t+sign*.017f);  // ↳ Initialisiert start mit (i<2?root:bend)+axis*(t+sign*.017f)
                    float length=fan*(.112f-.071f*level)*Rand(.88f,1.06f);  // ↳ Initialisiert length mit fan*(.112f-.071f*level)*Rand(.88f,1.06f)
                    var pinna=(flank*(sign*(1-.39f*level))+up*(.38f+.52f*level))*length;  // ↳ Initialisiert pinna mit (flank*(sign*(1-.39f*level))+up*(.38f+…
                    Pinna(start,pinna,facing,.0072f*s,green);  // ↳ Ruft Pinna auf
                    var fork=start+pinna*.46f+facing*(.0028f*s);  // ↳ Initialisiert fork mit start+pinna*.46f+facing*(.0028f*s)
                    Pinna(fork,pinna*.34f+up*(length*.42f),facing,.0039f*s,green,true);  // ↳ Ruft Pinna auf
                    Pinna(fork,pinna*.38f-up*(length*.24f),facing,.004f*s,green,true);  // ↳ Ruft Pinna auf
                    if(level<.87f){  // ↳ Führt den Zweig aus, wenn level<.87f
                        var rootlet=start+pinna*.23f+facing*(.0013f*s);  // ↳ Initialisiert rootlet mit start+pinna*.23f+facing*(.0013f*s)
                        var branch=pinna*.26f+up*(length*.47f);  // ↳ Initialisiert branch mit pinna*.26f+up*(length*.47f)
                        Pinna(rootlet,branch,facing,.004f*s,green,true);  // ↳ Ruft Pinna auf
                        Pinna(rootlet+branch*.47f,branch*.36f+pinna*.156f,facing,.003f*s,green,true);  // ↳ Ruft Pinna auf
                        Pinna(start+pinna*.71f,pinna*.19f-up*(length*.17f),facing,.0036f*s,green,true);  // ↳ Ruft Pinna auf
                    }  // ↳ Ende von Bedingung level<.87f
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Zählschleife
            Pinna(tip,(tip-bend)*.24f,(tip-bend).Cross(side).Normalized(),.008f*s,green);  // ↳ Ruft Pinna auf
        }  // ↳ Ende von CarrotFrond

        // A loaded pedicel hangs from the same fork that bore the flower.
        // Keep the entire curve at distance so the fruit stays attached.
        void FruitStem(V fork,V shoulder,V end,float size)  // ↳ Definiert die Aktion FruitStem
        {  // ↳ Beginn von FruitStem
            var last=fork;  // ↳ Initialisiert last mit fork
            for(int i=1;i<=4;i++){  // ↳ Wiederholt den Schritt, solange i<=4
                float t=.25f*i;  // ↳ Initialisiert t mit .25f*i
                var point=fork.Lerp(shoulder,t).Lerp(shoulder.Lerp(end,t),t);  // ↳ Initialisiert point mit fork.Lerp(shoulder,t).Lerp(shoulder.Lerp…
                Stalk(last,point,.0037f*size,.0037f*size,new("62812c"));  // ↳ Ruft Stalk auf
                last=point;  // ↳ Setzt last auf point
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von FruitStem

        void Berry(V tip,float s,Color color)  // ↳ Definiert die Aktion Berry
        {  // ↳ Beginn von Berry
            int first=positions.Count;  // ↳ Initialisiert first mit positions.Count
            var berry=tip-Up*.059f*s;  // ↳ Initialisiert berry mit tip-Up*.059f*s
            Bulb(berry,Up,.041f*s,.059f*s,color,12,8,.37f);  // ↳ Ruft Bulb auf
            for(int k=0;k<7;k++)  // ↳ Wiederholt den Schritt, solange k<7
                Blade(tip+Up*.002f*s,(Dir(k*Tau/7)*.043f-Up*.009f)*s,.013f*s,new("698328"));  // ↳ Ruft Blade auf
            for(int k=0;k<19;k++){  // ↳ Wiederholt den Schritt, solange k<19
                float y=-.74f+k*.084f;  // ↳ Initialisiert y mit -.74f+k*.084f
                float r=.040f*Sqrt(1-y*y)*(1+y*.37f);  // ↳ Initialisiert r mit .040f*Sqrt(1-y*y)*(1+y*.37f)
                var seed=berry+Dir(k*Step)*(r*s)+Up*(y*.059f*s);  // ↳ Initialisiert seed mit berry+Dir(k*Step)*(r*s)+Up*(y*.059f*s)
                Bulb(seed,Up,.0023f*s,.0039f*s,new("f8ce6d"),4,2,detail:true,organ:5);  // ↳ Ruft Bulb auf
            }  // ↳ Ende von Zählschleife
            LinkFruit(first,tip);  // ↳ Ruft LinkFruit auf
        }  // ↳ Ende von Berry

        // A cane stays in its planting hole through all later growth stages.
        // Carry only the stem end of each jute loop with the shoot in the wind.
        void Cane(V root,V low,V high,float yaw,float internode)  // ↳ Definiert die Aktion Cane
        {  // ↳ Beginn von Cane
            var straw=new Color("c29b60").Lerp(new("a7894e"),.5f+.45f*Sin(3*yaw));  // ↳ Initialisiert straw mit new Color("c29b60").Lerp(new("a7894e"),.5f…
            var foot=root+Dir(yaw+.92f)*.094f-Up*.061f;  // ↳ Initialisiert foot mit root+Dir(yaw+.92f)*.094f-Up*.061f
            float length=internode*9.52f+.21f;  // ↳ Initialisiert length mit internode*9.52f+.21f
            var tip=foot+Up*length+Dir(yaw)*.041f;  // ↳ Initialisiert tip mit foot+Up*length+Dir(yaw)*.041f
            Stalk(foot,tip,.0156f,.0128f,straw,false,8);  // ↳ Ruft Stalk auf
            for(int i=1;i<=6;i++){  // ↳ Wiederholt den Schritt, solange i<=6
                var node=foot.Lerp(tip,i*.147f+.032f*Sin(yaw+i));  // ↳ Initialisiert node mit foot.Lerp(tip,i*.147f+.032f*Sin(yaw+i))
                float r=.0173f-.00041f*i;  // ↳ Initialisiert r mit .0173f-.00041f*i
                Stalk(node-Up*.008f,node,r-.001f,r,Tint(straw,.64f),true,8);  // ↳ Ruft Stalk auf
                Stalk(node,node+Up*.007f,r,r-.001f,Tint(straw,1.21f),true,8);  // ↳ Ruft Stalk auf
            }  // ↳ Ende von Zählschleife
            int cap=Add(tip,Up,Tint(straw,.48f),default,8);  // ↳ Initialisiert cap mit Add(tip,Up,Tint(straw,.48f),default,8)
            for(int i=0;i<6;i++)Add(tip+Dir(i*Tau/6)*.0128f,Up,straw,default,8);  // ↳ Wiederholt den Schritt, solange i<6
            for(int i=0;i<6;i++)Face(cap,cap+1+i,cap+1+(i+1)%6);  // ↳ Wiederholt den Schritt, solange i<6
            void Loop(V shoot,float radius){  // ↳ Definiert die lokale Funktion Loop
                var stake=foot.Lerp(tip,(shoot.Y-foot.Y)/length);  // ↳ Initialisiert stake mit foot.Lerp(tip,(shoot.Y-foot.Y)/length)
                var dir=(shoot-stake).Normalized();  // ↳ Initialisiert dir mit (shoot-stake).Normalized()
                var side=dir.Cross(Up);  // ↳ Initialisiert side mit dir.Cross(Up)
                var twine=new Color("aa7b47");  // ↳ Initialisiert twine mit ein neues Objekt vom Typ Color
                void Thread(V a,V b,float u,float v,bool detail){  // ↳ Definiert die lokale Funktion Thread
                    int first=positions.Count;  // ↳ Initialisiert first mit positions.Count
                    Stalk(a,b,.0031f,.0032f,twine,detail,9);  // ↳ Ruft Stalk auf
                    for(int i=first;i<positions.Count;i++)bladeCoordinates[i]=new((i-first)%2==0?u:v,0);  // ↳ Wiederholt den Schritt, solange i<positions.Count
                }  // ↳ Ende von Thread
                var cross=stake.Lerp(shoot,.5f)-Up*.009f;  // ↳ Initialisiert cross mit stake.Lerp(shoot,.5f)-Up*.009f
                for(int sign=-1;sign<=1;sign+=2){  // ↳ Wiederholt den Schritt, solange sign<=1
                    var a=stake+side*(sign*.016f);  // ↳ Initialisiert a mit stake+side*(sign*.016f)
                    var b=shoot-side*(sign*radius);  // ↳ Initialisiert b mit shoot-side*(sign*radius)
                    Thread(a,cross,0,.5f,false);Thread(cross,b,.5f,1,false);  // ↳ Ruft Thread auf
                    Thread(a,stake-dir*.018f,0,0,false);  // ↳ Ruft Thread auf
                    Thread(b,shoot+dir*radius,1,1,false);  // ↳ Ruft Thread auf
                }  // ↳ Ende von Zählschleife
                Thread(cross,cross+side*.019f-Up*.033f,.5f,.5f,true);  // ↳ Ruft Thread auf
                Thread(cross,cross-side*.009f-Up*.018f,.5f,.5f,true);  // ↳ Ruft Thread auf
            }  // ↳ Ende von Loop
            Loop(low,.016f);Loop(high,.009f);  // ↳ Ruft Loop auf
        }  // ↳ Ende von Cane

        // The socket on the subdivided fruit is also a vertex in the
        // control cage. Picking it in both LODs keeps the pedicel connected.
        void TomatoSkin(V stem,float r,Color color,float shape,float age)  // ↳ Definiert die Aktion TomatoSkin
        {  // ↳ Beginn von TomatoSkin
            int id=(variant+(int)(shape*3.999f))&3;  // ↳ Initialisiert id mit (variant+(int)(shape*3.999f))&3
            FruitBody(stem,r,r*(.987f+.145f*shape),color,shape*Tau,id,age);  // ↳ Ruft FruitBody auf
        }  // ↳ Ende von TomatoSkin

        // Each curling tendril grows out of a runner node. It shares the
        // motion of the runner and does not inherit the adjacent leaf hinge.
        void Tendril(V joint,V d,float size,float spin)  // ↳ Definiert die Aktion Tendril
        {  // ↳ Beginn von Tendril
            var side=d.Cross(Up);  // ↳ Initialisiert side mit d.Cross(Up)
            var pole=(Up*.79f+d*.61f).Normalized();  // ↳ Initialisiert pole mit (Up*.79f+d*.61f).Normalized()
            var across=side.Cross(pole);  // ↳ Initialisiert across mit side.Cross(pole)
            var neck=joint+(Up*.038f+d*.043f)*size;  // ↳ Initialisiert neck mit joint+(Up*.038f+d*.043f)*size
            var green=new Color("a6b63e");  // ↳ Initialisiert green mit ein neues Objekt vom Typ Color
            Stalk(joint,neck,.0039f*size,.003f*size,green,true);  // ↳ Ruft Stalk auf
            var prev=neck;  // ↳ Initialisiert prev mit neck
            for(int j=1;j<=20;j++){  // ↳ Wiederholt den Schritt, solange j<=20
                float t=j/20f,theta=spin*t*Tau*2.35f;  // ↳ Legt t, theta vom Typ float an
                var loop=(side*Cos(theta)+across*Sin(theta))*(.019f-.01f*t)-side*.019f;  // ↳ Initialisiert loop mit (side*Cos(theta)+across*Sin(theta))*(…
                var next=neck+(loop+pole*(.089f*t))*size;  // ↳ Initialisiert next mit neck+(loop+pole*(.089f*t))*size
                Stalk(prev,next,.0028f*size,.0024f*size,green,true);  // ↳ Ruft Stalk auf
                prev=next;  // ↳ Setzt prev auf next
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Tendril

        void Rind(V center,float radius,float height,Color amber,float angle,int ribs)  // ↳ Definiert die Aktion Rind
        {  // ↳ Beginn von Rind
            FruitBody(center,radius,height,amber,angle,4+Math.Clamp(ribs-9,0,3),1f);  // ↳ Ruft FruitBody auf
        }  // ↳ Ende von Rind

        void TomatoTruss(V node,float s,float angle,int level,int stage,bool trained)  // ↳ Definiert die Aktion TomatoTruss
        {  // ↳ Beginn von TomatoTruss
            var d=Dir(angle);  // ↳ Initialisiert d mit Dir(angle)
            float bearing=.5f+.5f*Sin(angle*2.7f+level*4.06f);  // ↳ Initialisiert bearing mit .5f+.5f*Sin(angle*2.7f+level*4.06f)
            int count=bearing<.36f?2:bearing<.8f?3:4;  // ↳ Initialisiert count mit je nach bearing<.36f entweder 2 oder bearing<.8f?3:4
            float load=(stage==3?.28f:1)*(.46f+.13f*count);  // ↳ Initialisiert load mit (stage==3?.28f:1)*(.46f+.13f*count)
            var fork=node+(d*(trained?.217f:.187f)+Up*(.096f-.102f*load))*s;  // ↳ Initialisiert fork mit node+(d*(trained?.217f:.187f)+Up*(.096f-…
            var arc=node.Lerp(fork,.52f)+Up*(.046f*s);  // ↳ Initialisiert arc mit node.Lerp(fork,.52f)+Up*(.046f*s)
            Stalk(node,arc,.009f*s,.007f*s,new("69972f"));  // ↳ Ruft Stalk auf
            Stalk(arc,fork,.007f*s,.005f*s,new("79943b"));  // ↳ Ruft Stalk auf
            for(int k=0;k<count;k++){  // ↳ Wiederholt den Schritt, solange k<count
                float sign=k%2==0?1:-1;  // ↳ Initialisiert sign mit je nach k%2==0 entweder 1 oder -1
                var arm=d.Cross(Up)*((.081f+.014f*Sin(angle+2.4f*k))*sign)+d*(.017f+k*.082f);  // ↳ Initialisiert arm mit d.Cross(Up)*((.081f+.014f*Sin(angle+2.4f*k…
                var shoulder=fork+(arm*.82f+Up*.032f)*s;  // ↳ Initialisiert shoulder mit fork+(arm*.82f+Up*.032f)*s
                float age=Math.Clamp(.92f+.22f*bearing-.116f*level-.074f*k,0,1);  // ↳ Initialisiert age mit den begrenzten Wert aus (.92f+.22f*bearing-.116f*level-.074f*k,0,1…
                var tip=fork+(arm-Up*(.033f+(.052f+.107f*age)*load)*(level==0?.62f:1))*s;  // ↳ Initialisiert tip mit fork+(arm-Up*(.033f+(.052f+.107f*age)*load…
                if(stage==3&&age<.736f||level==3&&k==count-1){  // ↳ Führt den Zweig aus, wenn stage==3&&age<.736f||level==3&&k=…
                    var flower=fork+(arm+Up*.011f)*s;  // ↳ Initialisiert flower mit fork+(arm+Up*.011f)*s
                    Stalk(fork,flower,.004f*s,.002f*s,new("719033"));  // ↳ Ruft Stalk auf
                    Flower(flower,(d+Up*.25f).Normalized(),.048f*s,6,new("ffc834"),new("b88012"));  // ↳ Ruft Flower auf
                    continue;  // ↳ Wechselt zum nächsten Durchlauf
                }  // ↳ Ende von Bedingung stage==3&&age<.736f||level==3&&k…
                FruitStem(fork,shoulder,tip,s);  // ↳ Ruft FruitStem auf
                // Lower trusses turn first. Unripe plants retain green fruit at the tip.
                var c=stage==3?new Color("75982e").Lerp(new("f39224"),Mathf.SmoothStep(.76f,.93f,age))  // ↳ Initialisiert c mit je nach stage==3 entweder new Color… oder age<.64f? new…
                .Lerp(new("eb3f12"),Mathf.SmoothStep(.88f,1f,age)*(level==0?.93f:.42f)):age<.64f?  // ↳ Ergänzt die Argumente von new Color("75982e").Lerp(new…
                    new Color("849838").Lerp(new("f39a37"),age/.64f):  // ↳ Ruft Lerp auf
                    new Color("f39a37").Lerp(new("ec2a0b"),Math.Clamp((age-.64f)*4.84f,0,1));  // ↳ Ruft Lerp auf
                if(trained&&stage==3&&level<=1)  // ↳ Setzt c auf c.Lerp(new("ee4013"),Mathf.SmoothStep(…, falls trained&&stage==3&&level<=1
                    c=c.Lerp(new("ee4013"),Mathf.SmoothStep(.789f,.971f,age)*.84f);  // ↳ Setzt c auf c.Lerp(new("ee4013"),Mathf.SmoothStep(…
                float r=(.039f+.029f*age)*(.944f+.102f*Sin(.77f*angle+k*3.91f))*s*(stage==3?(trained?.954f:.88f):1);  // ↳ Initialisiert r mit (.039f+.029f*age)*(.944f+.102f*Sin(…
                int first=positions.Count;  // ↳ Initialisiert first mit positions.Count
                TomatoSkin(tip,r,c,.5f+.47f*Sin(angle*1.63f+k*2.9f),age);  // ↳ Ruft TomatoSkin auf
                for(int q=0;q<5;q++){  // ↳ Wiederholt den Schritt, solange q<5
                    var ray=Dir(q*Tau/5+angle);  // ↳ Initialisiert ray mit Dir(q*Tau/5+angle)
                    var bend=tip+(ray*.31f+Up*.179f)*r;  // ↳ Initialisiert bend mit tip+(ray*.31f+Up*.179f)*r
                    Blade(tip,bend-tip,.153f*r,new("4b6728"));  // ↳ Ruft Blade auf
                    var tiplet=(ray*.36f-Up*(.079f+.041f*(q%3)))*r;  // ↳ Initialisiert tiplet mit (ray*.36f-Up*(.079f+.041f*(q%3)))*r
                    Blade(bend,tiplet,.108f*r,new("688835"));  // ↳ Ruft Blade auf
                    Blade(bend+tiplet,(ray*.219f+Up*(.071f+.108f*Sin(q*2.7f)))*r,.046f*r,new("879737"));  // ↳ Ruft Blade auf
                }  // ↳ Ende von Zählschleife
                LinkFruit(first,tip);  // ↳ Ruft LinkFruit auf
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von TomatoTruss

        void Herb(V p,float s,float angle,int stage,bool chive){  // ↳ Definiert die Aktion Herb
            if(chive){  // ↳ Führt den Zweig aus, wenn chive
                for(int i=0;i<30;i++){  // ↳ Wiederholt den Schritt, solange i<30
                    var d=Dir(i*Step+angle);  // ↳ Initialisiert d mit Dir(i*Step+angle)
                    // Broader tufts of hollow shoots. Inner blades stay upright.
                    float fan=(i%5)*.25f;  // ↳ Initialisiert fan mit (i%5)*.25f
                    V root=p+d*(s*.039f),elbow=root+(Up*.18f+d*(.026f+.033f*fan))*s;  // ↳ Legt root, elbow vom Typ V an
                    V tip=elbow+(Up*Rand(.08f,.23f)+d*(Rand(.025f,.117f)+.048f*fan))*s;  // ↳ Initialisiert tip mit elbow+(Up*Rand(.08f,.23f)+d*(Rand(.025f,…
                    Color c=Tint(new("4f9151"),Rand(.79f,1.21f));  // ↳ Initialisiert c mit Tint(new("4f9151"),Rand(.79f,1.21f))
                    Stalk(root,elbow,.0066f*s,.0052f*s,c);  // ↳ Ruft Stalk auf
                    Stalk(elbow,tip,.0052f*s,.0016f*s,c);  // ↳ Ruft Stalk auf
                    if(stage==4&&i%14==0){  // ↳ Führt den Zweig aus, wenn stage==4&&i%14==0
                        Bulb(tip,Up,.024f*s,.022f*s,new("af6eae"),6,4);  // ↳ Ruft Bulb auf
                        for(int j=0;j<12;j++){  // ↳ Wiederholt den Schritt, solange j<12
                            var axis=(Dir(j*Step)+Up*(j/5f-.74f)).Normalized();  // ↳ Initialisiert axis mit (Dir(j*Step)+Up*(j/5f-.74f)).Normalized()
                            Bulb(tip+axis*s*.022f,axis,.0056f*s,.012f*s,new("e4a5d6"),4,2,detail:true);  // ↳ Ruft Bulb auf
                        }  // ↳ Ende von Zählschleife
                    }  // ↳ Ende von Bedingung stage==4&&i%14==0
                }  // ↳ Ende von Zählschleife
                return;  // ↳ Beendet den Aufruf
            }  // ↳ Ende von Bedingung chive
            for(int j=0;j<4;j++){  // ↳ Wiederholt den Schritt, solange j<4
                var d=Dir(angle+Step*j);  // ↳ Initialisiert d mit Dir(angle+Step*j)
                var tip=p+(Up*(.42f-.046f*j)+d*(.05f+.029f*j))*s;  // ↳ Initialisiert tip mit p+(Up*(.42f-.046f*j)+d*(.05f+.029f*j))*s
                Stalk(p,tip,.008f*s,.003f*s,new("83aa4e"));  // ↳ Ruft Stalk auf
                for(int i=0;i<5;i++){  // ↳ Wiederholt den Schritt, solange i<5
                    var at=p.Lerp(tip,.33f+i*.16f);  // ↳ Initialisiert at mit p.Lerp(tip,.33f+i*.16f)
                    var pair=Dir(angle+i*PI*.5f+Step*j);  // ↳ Initialisiert pair mit Dir(angle+i*PI*.5f+Step*j)
                    for(int side=-1;side<=1;side+=2)  // ↳ Wiederholt den Schritt, solange side<=1
                        Leaf(at,pair*side,(.155f-.016f*i)*s,(.069f-.008f*i)*s,(i-1)*.012f*s,.037f*s,-.36f,  // ↳ Ruft Leaf auf
                            Tint(new("62ac32"),.81f+.081f*i),.02f);  // ↳ Übergibt Tint(new("62ac32"),.81f+.081f*i)
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Herb

        void Greens(V p,float s,float angle,int stage,string form){  // ↳ Definiert die Aktion Greens
            bool beet=form=="beet",bulb=form=="kohlrabi",kale=form=="kale",  // ↳ Legt beet, bulb, kale, chard, spinach vom Typ bool an
                chard=form=="chard",spinach=form=="spinach";  // ↳ Ergänzt den Wert für beet
            var green=new Color(form switch{"beet"=>"446538","chard"=>"386e3a","kale"=>"3f6950","kohlrabi"=>"639567",_=>"417e36"});  // ↳ Initialisiert green mit ein neues Objekt vom Typ Color
            var stem=new Color(beet?"a5324d":chard?"ecc481":kale?"8faf80":bulb?"b2c764":"7eac45");  // ↳ Initialisiert stem mit ein neues Objekt vom Typ Color
            float height=(kale?.53f:bulb?.21f:beet?.06f:0)*s;  // ↳ Initialisiert height mit (kale?.53f:bulb?.21f:beet?.06f:0)*s
            V heart=p+Up*height;  // ↳ Initialisiert heart mit p+Up*height
            if(kale||bulb)Stalk(p,heart,.025f*s,.017f*s,stem);  // ↳ Ruft Stalk auf, falls kale||bulb
            if((beet||bulb)&&stage>=3){  // ↳ Führt den Zweig aus, wenn (beet||bulb)&&stage>=3
                float r=(bulb?.12f:.089f)*s;  // ↳ Initialisiert r mit (bulb?.12f:.089f)*s
                Bulb(p+Up*s*(bulb?.138f:.044f),Up,r,r*.94f,beet?new("8c2345"):new("bace72"),12,8,.033f);  // ↳ Ruft Bulb auf
            }  // ↳ Ende von Bedingung (beet||bulb)&&stage>=3
            int leaves=kale?16:chard?10:spinach?13:8;  // ↳ Initialisiert leaves mit je nach kale entweder 16 oder chard?10:spinach?…
            for(int i=0;i<leaves;i++){  // ↳ Wiederholt den Schritt, solange i<leaves
                float level=i/(float)leaves;  // ↳ Initialisiert level mit i/(float)leaves
                var d=Dir(angle+i*Step);  // ↳ Initialisiert d mit Dir(angle+i*Step)
                var origin=kale?p.Lerp(heart,.31f+.69f*level):heart;  // ↳ Initialisiert origin mit je nach kale entweder p.Lerp(heart,.31f… oder heart
                bool outer=level<.55f;  // ↳ Initialisiert outer mit level<.55f
                float length=s*(1-.38f*level);  // ↳ Initialisiert length mit s*(1-.38f*level)
                var a=origin+(d*(spinach?.027f:.072f)+Up*(chard?.167f:spinach?.048f:.097f))*length;  // ↳ Initialisiert a mit origin+(d*(spinach?.027f:.072f)+Up*(chard?…
                Stalk(origin,a,length*(chard?.017f:.008f),length*.006f,stem);  // ↳ Ruft Stalk auf
                float rise=spinach?.099f:chard?.33f:beet?.22f:kale?.182f:.178f;  // ↳ Initialisiert rise mit je nach spinach entweder .099f oder chard?.33f:beet?…
                float reach=(kale?.266f:bulb?.197f:chard?.185f:.16f)*(outer?1.27f:.78f)*length;  // ↳ Initialisiert reach mit (kale?.266f:bulb?.197f:chard?.185f:.16f)*…
                float tip=length*(rise*(.42f+level)+(outer?-.06f:.08f));  // ↳ Initialisiert tip mit length*(rise*(.42f+level)+(outer?-.06f:…
                Leaf(a,d,reach,length*(kale?.139f:chard?.119f:spinach?.089f:.084f),tip,.061f*length,  // ↳ Ruft Leaf auf
                    kale?.59f:.29f,Tint(green,Rand(.90f,1.18f)+.21f*level),kale?.41f:chard?.16f:.055f,kale?12:8);  // ↳ Übergibt kale?.59f:.29f
                if(chard||beet||kale){  // ↳ Führt den Zweig aus, wenn chard||beet||kale
                    V mid=a+d*(.5f*reach)+Up*(tip*.5f+.062f*length);  // ↳ Initialisiert mid mit a+d*(.5f*reach)+Up*(tip*.5f+.062f*length)
                    Stalk(a,mid,.005f*length,.002f*length,stem,true);  // ↳ Ruft Stalk auf
                }  // ↳ Ende von Bedingung chard||beet||kale
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Greens

        int podFlowers,greenPods,ripePods;  // ↳ Zählt die tatsächlich gezeichneten Blüten und Hülsen je Modell, getrennt vom Erntebestand.
        void Pods(V p,float s,float angle,int stage,bool pea){  // ↳ Definiert die Aktion Pods
            // Set branch points and axils before flowers consume any randomness.
            var axils=new List<(V node,float bearing,float set,int count)>();  // ↳ Initialisiert axils mit ein neues Objekt vom Typ List<(V node,float bearing,float set,int…
            int shoots=pea?random.Next(1,3):random.Next(3,5);  // ↳ Initialisiert shoots mit je nach pea entweder random.Next(1,3) oder random.Next(3,5)
            float stature=(pea?.92f:.51f)*Rand(.87f,1.08f);  // ↳ Initialisiert stature mit (pea?.92f:.51f)*Rand(.87f,1.08f)
            var stem=new Color(pea?"799844":"568535");  // ↳ Initialisiert stem mit ein neues Objekt vom Typ Color
            for(int j=0;j<shoots;j++){  // ↳ Wiederholt den Schritt, solange j<shoots
                int nodes=pea?random.Next(6,9):random.Next(4,7);  // ↳ Initialisiert nodes mit je nach pea entweder random.Next(6,9) oder random.Next(4,7)
                float turn=angle+j*Step+Rand(-.26f,.26f);  // ↳ Initialisiert turn mit angle+j*Step+Rand(-.26f,.26f)
                V outward=Dir(turn),side=Dir(turn+PI*.5f);  // ↳ Legt outward, side vom Typ V an
                float reach=(pea?.13f:.196f)*Rand(.74f,1.13f);  // ↳ Initialisiert reach mit (pea?.13f:.196f)*Rand(.74f,1.13f)
                float rise=stature*(1-j*(pea?.19f:.082f));  // ↳ Initialisiert rise mit stature*(1-j*(pea?.19f:.082f))
                V prev=p;  // ↳ Initialisiert prev mit p
                for(int i=1;i<=nodes;i++){  // ↳ Wiederholt den Schritt, solange i<=nodes
                    float t=(float)i/nodes;  // ↳ Initialisiert t mit (float)i/nodes
                    var node=p+(Up*(rise*t)+outward*(reach*t*(1.55f-t*.55f))+  // ↳ Initialisiert node mit p+(Up*(rise*t)+outward*(reach*t*(1.55f-t*…
                        side*(.024f*Sin(t*Tau+j)+.013f*Cos(i*PI)))*s;  // ↳ Verknüpft die Teilausdrücke mit *
                    float girth=(.0094f-.0061f*t)*s;  // ↳ Initialisiert girth mit (.0094f-.0061f*t)*s
                    Stalk(prev,node,girth+.001f*s,girth,stem);  // ↳ Ruft Stalk auf
                    prev=node;  // ↳ Setzt prev auf node
                    float a=turn+i*(pea?PI+.24f:Step)+Rand(-.17f,.17f);  // ↳ Initialisiert a mit turn+i*(pea?PI+.24f:Step)+Rand(-.17f,.17f)
                    var d=Dir(a);  // ↳ Initialisiert d mit Dir(a)
                    float size=s*(.76f+.26f*Sin(PI*t))*Rand(.86f,1.1f);  // ↳ Initialisiert size mit s*(.76f+.26f*Sin(PI*t))*Rand(.86f,1.1f)
                    var end=node+(d*Rand(.081f,.119f)+Up*(.018f+.05f*t))*size;  // ↳ Initialisiert end mit node+(d*Rand(.081f,.119f)+Up*(.018f+.05f*t…
                    Stalk(node,end,.0043f*s,.0026f*s,stem);  // ↳ Ruft Stalk auf
                    Color hue=Tint(new(pea?"719744":"4e8734"),Rand(.87f,1.12f));  // ↳ Initialisiert hue mit Tint(new(pea?"719744":"4e8734"),Rand(.87f…
                    if(pea){  // ↳ Führt den Zweig aus, wenn pea
                        // Paired leaflets and a terminal coiling tendril.
                        for(int k=-1;k<=1;k+=2){  // ↳ Wiederholt den Schritt, solange k<=1
                            Leaf(node.Lerp(end,.51f),Dir(a+1.24f*k),.105f*size,.046f*size,.024f*size,.026f*size,.25f,hue,.03f,8);  // ↳ Ruft Leaf auf
                            Leaf(end,Dir(a+.68f*k),.086f*size,.034f*size,.031f*size,.021f*size,.3f,Tint(hue,1.06f),.03f,8);  // ↳ Ruft Leaf auf
                        }  // ↳ Ende von Zählschleife
                        if(t>.45f){  // ↳ Führt den Zweig aus, wenn t>.45f
                            var last=end;  // ↳ Initialisiert last mit end
                            var cross=Dir(a+PI*.5f);  // ↳ Initialisiert cross mit Dir(a+PI*.5f)
                            for(int k=1;k<=13;k++){  // ↳ Wiederholt den Schritt, solange k<=13
                                float u=k/13f;  // ↳ Initialisiert u mit k/13f
                                V tip=end+(d*(.092f*u)+Up*(.122f*u)+  // ↳ Initialisiert tip mit end+(d*(.092f*u)+Up*(.122f*u)+ (cross*Sin…
                                    (cross*Sin(u*12)+Up*(Cos(u*12)-1))*(.017f*u))*s;  // ↳ Verknüpft die Teilausdrücke mit *
                                Stalk(last,tip,.0019f*s,.00136f*s,new("afc867"),true);last=tip;  // ↳ Ruft Stalk auf
                            }  // ↳ Ende von Zählschleife
                        }  // ↳ Ende von Bedingung t>.45f
                    }else{  // ↳ Ende von Bedingung pea
                        for(int k=-1;k<=1;k++){  // ↳ Wiederholt den Schritt, solange k<=1
                            float length=k==0?.165f:.123f;  // ↳ Initialisiert length mit je nach k==0 entweder .165f oder .123f
                            var ray=Dir(a+1.35f*k);  // ↳ Initialisiert ray mit Dir(a+1.35f*k)
                            Leaf(end,ray,length*size,.064f*size,(-.02f+.054f*t)*size,  // ↳ Ruft Leaf auf
                                .035f*size,.29f,hue,.042f,8);  // ↳ Übergibt .035f*size
                        }  // ↳ Ende von Zählschleife
                    }  // ↳ Ende von Alternativzweig
                    if(t>=.47f&&(i==nodes||i==nodes-1||random.NextDouble()<.68))  // ↳ Ergänzt (node,a+Rand(.33f,.92f),t,random… in axils, falls t>=.47f&&(i==nodes||i==nodes-1||random…
                        axils.Add((node,a+Rand(.33f,.92f),t,random.Next(1,3)));  // ↳ Ergänzt (node,a+Rand(.33f,.92f),t,random… in axils
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Zählschleife
            if(stage<3)return;  // ↳ Beendet den Aufruf, falls stage<3
            foreach(var (node,a,t,count) in axils){  // ↳ Setzt Pods fort
                var axis=Dir(a);  // ↳ Initialisiert axis mit Dir(a)
                var fork=node+(axis*Rand(.072f,.127f)+Up*.038f)*s;  // ↳ Initialisiert fork mit node+(axis*Rand(.072f,.127f)+Up*.038f)*s
                Stalk(node,fork,.0039f*s,.0023f*s,stem);  // ↳ Ruft Stalk auf
                for(int k=0;k<count;k++){  // ↳ Wiederholt den Schritt, solange k<count
                    var d=Dir(a+.85f*(k-.42f));  // ↳ Initialisiert d mit Dir(a+.85f*(k-.42f))
                    var socket=fork+(d*.029f+Up*(.014f-.019f*k))*s;  // ↳ Initialisiert socket mit fork+(d*.029f+Up*(.014f-.019f*k))*s
                    Stalk(fork,socket,.0026f*s,.0019f*s,stem);  // ↳ Ruft Stalk auf
                    if(t==1||stage==3&&t>.68f){  // ↳ Führt den Zweig aus, wenn t==1||stage==3&&t>.68f
                        podFlowers++;  // ↳ Zählt die Blüte an diesem Ansatz vor dem Zeichnen der Blütenblätter.
                        Flower(socket,(Up+d).Normalized(),(pea?.028f:.021f)*s,5,  // ↳ Ruft Flower auf
                            new(pea?"fff6e6":"ddaedb"),new("ddb85b"));  // ↳ Übergibt new(pea?"fff6e6":"ddaedb")
                        continue;  // ↳ Wechselt zum nächsten Durchlauf
                    }  // ↳ Ende von Bedingung t==1||stage==3&&t>.68f
                    float maturity=stage==3?.36f:Math.Clamp(1.34f-.54f*t-.07f*k,.55f,1);  // ↳ Initialisiert maturity mit je nach stage==3 entweder .36f oder Math.Clamp(1.34f-…
                    if(stage==3)greenPods++;else ripePods++;  // ↳ Unterscheidet kleine und ausgewachsene Hülsen an den tatsächlichen Fruchtstielen.
                    SplitPod(socket,d,s,pea,maturity);  // ↳ Ruft SplitPod auf
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Pods
        }  // ↳ Ende von Pods

        // Two valves share the same rings, even in the distance mesh. The seam
        // bends with the axis. Developing seeds swell the skin from within.
        void SplitPod(V socket,V outward,float s,bool pea,float maturity){  // ↳ Definiert die Aktion SplitPod
            float length=(pea?.145f:.193f)*s*maturity*Rand(.85f,1.07f);  // ↳ Initialisiert length mit (pea?.145f:.193f)*s*maturity*Rand(.85f,1…
            float width=(pea?.016f:.0093f)*s*(.47f+.53f*maturity);  // ↳ Initialisiert width mit (pea?.016f:.0093f)*s*(.47f+.53f*maturity)
            float curve=Rand(.08f,.24f);  // ↳ Initialisiert curve mit Rand(.08f,.24f)
            int seeds=random.Next(4,8);  // ↳ Initialisiert seeds mit random.Next(4,8)
            var axis=(outward*Rand(.11f,.46f)-Up).Normalized();  // ↳ Initialisiert axis mit (outward*Rand(.11f,.46f)-Up).Normalized()
            var across=outward.Cross(Up).Normalized();  // ↳ Initialisiert across mit outward.Cross(Up).Normalized()
            var face=across.Cross(axis).Normalized();  // ↳ Initialisiert face mit across.Cross(axis).Normalized()
            var green=Tint(new(pea?"86ae39":"539337"),Rand(.9f,1.09f));  // ↳ Initialisiert green mit Tint(new(pea?"86ae39":"539337"),Rand(.9f,1…
            var gold=new Color(pea?"b4cb53":"81a73e");  // ↳ Initialisiert gold mit ein neues Objekt vom Typ Color
            int first=positions.Count;  // ↳ Initialisiert first mit positions.Count
            const int around=8,along=16;  // ↳ Legt around, along vom Typ int an
            for(int i=0;i<=along;i++){  // ↳ Wiederholt den Schritt, solange i<=along
                float t=i/(float)along;  // ↳ Initialisiert t mit i/(float)along
                V centre=socket+length*(axis*t+face*(curve*Sin(PI*t)-.055f*t*t));  // ↳ Initialisiert centre mit socket+length*(axis*t+face*(curve*Sin(PI*t…
                var arc=axis+face*(curve*PI*Cos(PI*t)-.11f*t);  // ↳ Initialisiert arc mit axis+face*(curve*PI*Cos(PI*t)-.11f*t)
                var flat=across.Cross(arc).Normalized();  // ↳ Initialisiert flat mit across.Cross(arc).Normalized()
                float envelope=Pow(Max(0,Sin(PI*t)),.42f);  // ↳ Initialisiert envelope mit Pow(Max(0,Sin(PI*t)),.42f)
                float swell=.84f+.16f*Cos(Tau*(t*seeds+.36f));  // ↳ Initialisiert swell mit .84f+.16f*Cos(Tau*(t*seeds+.36f))
                float a=width*(.026f+envelope*(pea?1.06f:.89f));  // ↳ Initialisiert a mit width*(.026f+envelope*(pea?1.06f:.89f))
                float b=width*(.026f+envelope*swell*(pea?.61f:.76f));  // ↳ Initialisiert b mit width*(.026f+envelope*swell*(pea?.61f:.76f…
                for(int j=0;j<around;j++){  // ↳ Wiederholt den Schritt, solange j<around
                    float u=j*Tau/around;  // ↳ Initialisiert u mit j*Tau/around
                    var n=(flat*(Cos(u)*b)+across*(Sin(u)*a)).Normalized();  // ↳ Initialisiert n mit (flat*(Cos(u)*b)+across*(Sin(u)*a))…
                    var edge=centre+flat*(a*Cos(u))+across*(b*Sin(u));  // ↳ Initialisiert edge mit centre+flat*(a*Cos(u))+across*(b*Sin(u))
                    float seam=j%4==0?.36f:0;  // ↳ Initialisiert seam mit je nach j%4==0 entweder .36f oder 0
                    Add(edge,n,green.Lerp(gold,.17f*t+seam),new(t,j/(float)around),Pod);  // ↳ Ruft Add auf
                }  // ↳ Ende von Zählschleife
                if(i==0)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls i==0
                int row=first+i*around;  // ↳ Initialisiert row mit first+i*around
                for(int j=0;j<around;j++){  // ↳ Wiederholt den Schritt, solange j<around
                    int next=(j+1)%around;  // ↳ Initialisiert next mit (j+1)%around
                    Quad(row-around+j,row+j,row+next,row-around+next,true,false);  // ↳ Ruft Quad auf
                    if(i%2==0&&j%2==0){  // ↳ Führt den Zweig aus, wenn i%2==0&&j%2==0
                        next=(j+2)%around;  // ↳ Setzt next auf (j+2)%around
                        Quad(row-2*around+j,row+j,row+next,row-2*around+next,false,true);  // ↳ Ruft Quad auf
                    }  // ↳ Ende von Bedingung i%2==0&&j%2==0
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von SplitPod

        void Courgette(V p,float s,float angle,int stage){  // ↳ Definiert die Aktion Courgette
            for(int i=0;i<13;i++){  // ↳ Wiederholt den Schritt, solange i<13
                var d=Dir(angle+Step*i);  // ↳ Initialisiert d mit Dir(angle+Step*i)
                var fork=p+(d*Rand(.135f,.26f)+Up*Rand(.26f,.57f))*s;  // ↳ Initialisiert fork mit p+(d*Rand(.135f,.26f)+Up*Rand(.26f,.57f)…
                Stalk(p,fork,.024f*s,.013f*s,new("739741"));  // ↳ Ruft Stalk auf
                for(int j=-2;j<=2;j++){  // ↳ Wiederholt den Schritt, solange j<=2
                    var tip=Dir(angle+Step*i+j*.59f);  // ↳ Initialisiert tip mit Dir(angle+Step*i+j*.59f)
                    Leaf(fork,tip,(.279f-Abs(j)*.044f)*s,.102f*s,.056f*s,.072f*s,.22f,  // ↳ Ruft Leaf auf
                        Tint(new("497e50"),Rand(.88f,1.16f)),.21f,8);  // ↳ Übergibt Tint(new("497e50"),Rand(.88f,1.16f))
                    Stalk(fork,fork+(tip*.11f+Up*.096f)*s,.004f*s,.0015f*s,new("a9ba8b"),true);  // ↳ Ruft Stalk auf
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Zählschleife
            if(stage<3)return;  // ↳ Beendet den Aufruf, falls stage<3
            for(int i=0;i<6;i++){  // ↳ Wiederholt den Schritt, solange i<6
                var d=Dir(angle+i*Tau/6);var axis=(d+Up*.38f).Normalized();  // ↳ Initialisiert d mit Dir(angle+i*Tau/6)
                var start=p+(Up*.12f+d*.048f)*s;  // ↳ Initialisiert start mit p+(Up*.12f+d*.048f)*s
                var tip=start+axis*.30f*s;  // ↳ Initialisiert tip mit start+axis*.30f*s
                if(stage==4&&i%2==0){  // ↳ Führt den Zweig aus, wenn stage==4&&i%2==0
                    Stalk(start,tip,.047f*s,.059f*s,new("2f652c"));  // ↳ Ruft Stalk auf
                    Bulb(tip,axis,.058f*s,.06f*s,new("507836"),10,6);  // ↳ Ruft Bulb auf
                    Bulb(tip+axis*.056f*s,axis,.012f*s,.01f*s,new("bb8639"));  // ↳ Ruft Bulb auf
                }else{  // ↳ Ende von Bedingung stage==4&&i%2==0
                    tip+=Up*.16f*s;  // ↳ Ergänzt tip um Up*.16f*s
                    Stalk(p,tip,.012f*s,.01f*s,new("819642"));  // ↳ Ruft Stalk auf
                    Flower(tip,(Up+d*.75f).Normalized(),.085f*s,5,new("ffb01d"),new("de681b"));  // ↳ Ruft Flower auf
                }  // ↳ Ende von Alternativzweig
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Courgette
        void GardenForm(string model,V p,float s,float angle,int stage){  // ↳ Definiert die Aktion GardenForm
            switch(model){  // ↳ Wählt den Fall für model
                case "pea":case "bean":Pods(p,s,angle,stage,model=="pea");break;  // ↳ Behandelt den Wert "pea"
                case "chive":case "basil":Herb(p,s,angle,stage,model=="chive");break;  // ↳ Behandelt den Wert "chive"
                case "zucchini":Courgette(p,s,angle,stage);break;  // ↳ Behandelt den Wert "zucchini"
                default:Greens(p,s,angle,stage,model);break;  // ↳ Behandelt alle übrigen Werte
            }  // ↳ Ende von Fallunterscheidung für model
        }  // ↳ Ende von GardenForm
        // A catalogue crop borrows the habit of a related form. Its own height and,
        // once grown, the harvested organ tell it apart from that form in the bed.
        void CatalogueForm(string key,V p,float s,float angle,int stage){  // ↳ Definiert die Aktion CatalogueForm
            if(CutFlowerForm(key,p,s,angle,stage))return;  // ↳ Rosen und Lilien wachsen in eigener Gestalt, siehe BloomForms.cs
            var plant=Valley.Atlas.Profiles[key];  // ↳ Initialisiert plant mit Valley.Atlas.Profiles[key]
            string model=plant.Model;  // ↳ Initialisiert model mit plant.Model
            if(key==model){GardenForm(model,p,s,angle,stage);return;}  // ↳ Führt den Zweig aus, wenn key==model
            float size=Math.Clamp(Sqrt(plant.Height/(float)Valley.Atlas.Profiles[model].Height),.62f,1.45f);  // ↳ Initialisiert size mit den begrenzten Wert aus (Sqrt(plant.Height/(float)Valley.Atlas…
            habit=model;  // ↳ Setzt habit auf model
            GardenForm(model,p,s*size,angle,stage);  // ↳ Ruft GardenForm auf
            habit=key;  // ↳ Setzt habit auf key
            if(stage<3)return;  // ↳ Beendet den Aufruf, falls stage<3
            float g=s*(stage==3?.78f:1);  // ↳ Initialisiert g mit s*(stage==3?.78f:1)
            var d=Dir(angle);  // ↳ Initialisiert d mit Dir(angle)
            switch(key){  // ↳ Wählt den Fall für key
                case "onion":Bulb(p+Up*(.012f*g),Up,.03f*g,.026f*g,new("c99a52"),8,4,.18f);break;  // ↳ Behandelt den Wert "onion"
                case "garlic":Bulb(p+Up*(.01f*g),Up,.024f*g,.022f*g,new("ebe3d1"),8,4,.12f,.035f);break;  // ↳ Behandelt den Wert "garlic"
                case "fennel":Bulb(p+Up*(.02f*g),Up,.036f*g,.03f*g,new("e2e8c6"),8,4,.1f);break;  // ↳ Behandelt den Wert "fennel"
                case "celery":Bulb(p+Up*(.008f*g),Up,.04f*g,.026f*g,new("cdc59b"),8,4,0,.04f);break;  // ↳ Behandelt den Wert "celery"
                case "potato":  // ↳ Behandelt den Wert "potato"
                    for(int i=0;i<3;i++)  // ↳ Wiederholt den Schritt, solange i<3
                        Flower(p+Up*(Rand(.33f,.42f)*g*size)+Dir(angle+i*2.1f)*(.05f*g),Up,.012f*g,5,new("f1ebf6"),new("e8c13c"));  // ↳ Ruft Flower auf
                    break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
                case "broccoli":  // ↳ Behandelt den Wert "broccoli"
                    for(int i=0;i<5;i++)  // ↳ Wiederholt den Schritt, solange i<5
                        Bulb(p+Up*(.25f*g*size)+Dir(angle+i*1.26f)*(i==0?0:.022f*g),Up,.022f*g,.018f*g,new("3d6b39"),6,3,0,.08f);  // ↳ Ruft Bulb auf
                    break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
                case "watermelon":Bulb(p+d*(.11f*g)+Up*(.05f*g),Up,.07f*g,.055f*g,new("3e6c35"),10,5,0,.03f);break;  // ↳ Behandelt den Wert "watermelon"
                case "cucumber":  // ↳ Behandelt den Wert "cucumber"
                    for(int i=0;i<2;i++){  // ↳ Wiederholt den Schritt, solange i<2
                        var at=p+Dir(angle+1.3f+i*2.4f)*(.09f*g)+Up*(.018f*g);  // ↳ Initialisiert at mit p+Dir(angle+1.3f+i*2.4f)*(.09f*g)+Up*(…
                        Stalk(at,at+Dir(angle+.4f+i*2.4f)*(.075f*g)+Up*(.006f*g),.011f*g,.009f*g,new("4d7d3b"),false,2);  // ↳ Ruft Stalk auf
                    }  // ↳ Ende von Zählschleife
                    break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
                case "broadbean":  // ↳ Behandelt den Wert "broadbean"
                    for(int i=0;i<3;i++){  // ↳ Wiederholt den Schritt, solange i<3
                        var at=p+Up*(Rand(.3f,.5f)*g*size)+Dir(angle+i*2.1f)*(.03f*g);  // ↳ Initialisiert at mit p+Up*(Rand(.3f,.5f)*g*size)+Dir(angle+i*2…
                        Stalk(at,at-Up*(.06f*g)+Dir(angle+i*2.1f)*(.012f*g),.008f*g,.006f*g,new("5f8a3a"),false,2);  // ↳ Ruft Stalk auf
                    }  // ↳ Ende von Zählschleife
                    break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
                case "romanesco":  // ↳ Romanesco: ein hellgrüner Mittelkegel mit sieben kleinen Kegeln in einer Spirale
                    Bulb(p+Up*(.28f*g*size),Up,.017f*g,.032f*g,new("9cc04f"),6,4,-.55f);  // ↳ Mittelkegel, die negative Verjüngung macht die Spitze
                    for(int i=0;i<7;i++){  // ↳ Sieben Röschen im Abstand des goldenen Winkels
                        var side=Dir(angle+i*2.39f);  // ↳ Richtung des Röschens
                        float r=.022f*g*(1-i*.07f);  // ↳ Weiter oben werden die Röschen kleiner
                        Bulb(p+Up*((.235f+i*.006f)*g*size)+side*(.03f*g*(1-i*.08f)),(Up+side*.45f).Normalized(),r*.6f,r,new("9cc04f"),6,3,-.5f);  // ↳ Spitzes Röschen, leicht nach außen geneigt
                    }  // ↳ Ende von Zählschleife
                    break;  // ↳ Verlässt den aktuellen Fall
                case "oilradish":  // ↳ Ölrettich: vier hohe Blütentriebe mit kleinen weißlila Kreuzblüten über der Blattrosette
                    for(int i=0;i<4;i++){  // ↳ Ein Trieb je Viertel
                        var side=Dir(angle+i*1.57f);  // ↳ Richtung des Triebs
                        var top=p+side*(.06f*g)+Up*(Rand(.36f,.44f)*g*size);  // ↳ Höhe der Blütentraube
                        Stalk(p+side*(.02f*g),top,.006f*g,.004f*g,new("6f8f3f"));  // ↳ Blütentrieb
                        Flower(top,Up,.02f*g,4,new("efe6f5"),new("d8c26a"));  // ↳ Kreuzblüte mit vier Blütenblättern
                        Flower(top-Up*(.05f*g)+Dir(angle+i*1.57f+.8f)*(.015f*g),Up,.017f*g,4,new("e3d3ef"),new("d8c26a"));  // ↳ Zweite Blüte tiefer am Trieb
                    }  // ↳ Ende von Zählschleife
                    break;  // ↳ Verlässt den aktuellen Fall
                case "phacelia":  // ↳ Phacelia: drei Triebe mit eingerollten blauvioletten Blütenwickeln
                    for(int i=0;i<3;i++){  // ↳ Drei Triebe im gleichen Abstand
                        var side=Dir(angle+i*2.1f);  // ↳ Richtung des Triebs
                        var top=p+side*(.035f*g)+Up*(Rand(.30f,.36f)*g*size);  // ↳ Ansatz des Blütenwickels
                        Stalk(p+side*(.015f*g),top,.007f*g,.005f*g,new("6d8a45"));  // ↳ Trieb
                        for(int k=0;k<5;k++){  // ↳ Fünf Knospen entlang der Windung
                            float turn=k*.55f;  // ↳ Fortschritt auf der Windung
                            Bulb(top+side*(Sin(turn)*.03f*g)+Up*((1-Cos(turn))*.025f*g),Up,.009f*g*(1-k*.1f),.008f*g,new("6f72c4"),6,3);  // ↳ Knospe, zur Spitze hin kleiner
                        }  // ↳ Ende von Zählschleife
                    }  // ↳ Ende von Zählschleife
                    break;  // ↳ Verlässt den aktuellen Fall
                case "paprika":  // ↳ Gemüsepaprika: drei kantige Früchte hängen unter den Trieben.
                    for(int j=0;j<3;j++){  // ↳ Je eine Frucht an den drei unteren Trieben der Kräuterform.
                        var shoot=Dir(angle+Step*j);  // ↳ Richtung des Triebs wie in Herb.
                        var tip=p+(Up*(.42f-.046f*j)+shoot*(.05f+.029f*j))*(s*size);  // ↳ Spitze desselben Triebs.
                        var knot=p.Lerp(tip,.58f+.06f*j)+shoot*(.018f*g);  // ↳ Ansatz der Frucht am Trieb.
                        var axis=(shoot*.22f-Up).Normalized();  // ↳ Die Frucht hängt leicht nach außen.
                        var body=knot+axis*(.05f*g);  // ↳ Mitte der Frucht unter dem Ansatz.
                        bool ripe=stage==4&&j!=1;  // ↳ Reife Pflanzen tragen rote und noch eine grüne Frucht.
                        Stalk(knot,body-axis*(.03f*g),.0045f*g,.0035f*g,new("4f7a32"));  // ↳ Kurzer grüner Fruchtstiel.
                        Bulb(body,axis,.03f*g,Rand(.034f,.04f)*g,Tint(new(ripe?"c8321e":"3f7a32"),Rand(.92f,1.06f)),10,5,-.16f,.05f);  // ↳ Breite Schultern, gerippte Seiten, grün oder rot.
                    }  // ↳ Ende von Zählschleife
                    break;  // ↳ Verlässt den aktuellen Fall
                case "chili":  // ↳ Cayenne-Chili: schmale, spitze Schoten hängen an allen vier Trieben.
                    for(int i=0;i<7;i++){  // ↳ Sieben Schoten am Strauch.
                        int j=i%4;var shoot=Dir(angle+Step*j);  // ↳ Trieb der Schote wie in Herb.
                        var tip=p+(Up*(.42f-.046f*j)+shoot*(.05f+.029f*j))*(s*size);  // ↳ Spitze desselben Triebs.
                        var knot=p.Lerp(tip,.5f+.1f*(i/4)+.04f*j)+shoot*(.012f*g);  // ↳ Ansatz der Schote am Trieb.
                        var bend=knot+shoot*(.016f*g)-Up*(.045f*g);  // ↳ Die Schote biegt sich erst nach außen.
                        var end=bend-Up*(Rand(.04f,.055f)*g)+shoot*(.006f*g);  // ↳ Dann hängt die Spitze nach unten.
                        var colour=Tint(new(stage==4&&i!=5?"b3201b":"4a7d2e"),Rand(.9f,1.08f));  // ↳ Reif rot, eine Schote noch grün.
                        Stalk(knot,bend,.0085f*g,.0072f*g,colour,false,2);  // ↳ Oberer Teil der Schote.
                        Stalk(bend,end,.0072f*g,.0012f*g,colour,false,2);  // ↳ Spitz zulaufender unterer Teil.
                    }  // ↳ Ende von Zählschleife
                    break;  // ↳ Verlässt den aktuellen Fall
                case "leek":  // ↳ Lauch: ein dicker weißer Schaft trägt die Blätter.
                    Stalk(p,p+Up*(.11f*g),.02f*g,.017f*g,Tint(new("e6ead0"),Rand(.95f,1.04f)),false,2);  // ↳ Weißer Schaft aus Blattscheiden.
                    Stalk(p+Up*(.11f*g),p+Up*(.15f*g),.017f*g,.014f*g,new("8aa86a"),false,2);  // ↳ Hellgrüner Übergang zu den Blättern.
                    break;  // ↳ Verlässt den aktuellen Fall
                case "parsnip":Bulb(p+Up*(.006f*g),Up,.034f*g,.024f*g,new("e6d9b0"),8,4,0,.04f);break;  // ↳ Pastinake: die cremeweiße Schulter der Wurzel schaut aus dem Boden.
                case "scorzonera":Bulb(p+Up*(.004f*g),Up,.018f*g,.016f*g,new("3b2e26"),8,4,0,.04f);break;  // ↳ Schwarzwurzel: eine schlanke, dunkle Wurzelschulter am Boden.
                case "radicchio":Bulb(p+Up*(.035f*g),Up,.05f*g,.045f*g,Tint(new("8c2440"),Rand(.94f,1.05f)),10,5,0,.04f);break;  // ↳ Radicchio: ein fester, weinroter Kopf in der Rosette.
                case "aubergine":  // ↳ Aubergine: zwei schwere, längliche Früchte hängen an den unteren Trieben.
                    for(int j=0;j<2;j++){  // ↳ Je eine Frucht am ersten und dritten Trieb der Kräuterform.
                        var shoot=Dir(angle+Step*(j*2));  // ↳ Richtung des Triebs wie in Herb.
                        var tip=p+(Up*(.42f-.092f*j)+shoot*(.05f+.058f*j))*(s*size);  // ↳ Spitze desselben Triebs.
                        var knot=p.Lerp(tip,.55f)+shoot*(.02f*g);  // ↳ Ansatz der Frucht am Trieb.
                        var axis=(shoot*.3f-Up).Normalized();  // ↳ Die schwere Frucht hängt fast senkrecht.
                        bool ripe=stage==4;  // ↳ Erst die reife Pflanze trägt glänzend violette Früchte.
                        Bulb(knot+axis*(.008f*g),axis,.016f*g,.012f*g,new("4f7a32"),6,3,0,.06f);  // ↳ Grüner Kelch über der Frucht.
                        Stalk(knot+axis*(.012f*g),knot+axis*(.1f*g),.022f*g,.03f*g,Tint(new(ripe?"4a2448":"6a4a78"),Rand(.92f,1.06f)),false,2);  // ↳ Länglicher Fruchtkörper, unten dicker.
                    }  // ↳ Ende von Zählschleife
                    break;  // ↳ Verlässt den aktuellen Fall
            }  // ↳ Ende von Fallunterscheidung für key
        }  // ↳ Ende von CatalogueForm
    }  // ↳ Ende von Geometry
}  // ↳ Ende von Crops

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    void GardenIcon(string model,float x,float y,float size,string key=""){  // ↳ Zeichnet das Zeichen einer Beetkultur, key unterscheidet Kulturen mit gleichem Vorbild.
        float s=size*.01f;  // ↳ Initialisiert s mit size*.01f
        Vector2 P(float a,float b)=>new(x+s*a,y+s*b);  // ↳ Definiert die lokale Funktion P
        void Stroke(float a,float b,float c,float d,float w,string col)=>DrawLine(P(a,b),P(c,d),new(col),Math.Max(1f,s*w),true);  // ↳ Definiert die lokale Funktion Stroke
        void Dot(float a,float b,float r,string col)=>DrawCircle(P(a,b),s*r,new(col),true,-1,true);  // ↳ Definiert die lokale Funktion Dot
        void Blade(float angle,float length,float w,string col){  // ↳ Definiert die lokale Funktion Blade
            var root=P(0,37);  // ↳ Initialisiert root mit P(0,37)
            Vector2 d=new(Sin(angle),-Cos(angle)),n=d.Orthogonal()*w*s;  // ↳ Legt d, n vom Typ Vector2 an
            var t=d*length*s;  // ↳ Initialisiert t mit d*length*s
            DrawColoredPolygon([root,root+t*.54f-n,root+t*.81f-n*.84f,root+t,root+t*.87f+n*.64f,root+t*.59f+n],new(col));  // ↳ Ruft DrawColoredPolygon auf
            DrawLine(root,root+t*.77f,new("b8cd75"),Math.Max(1f,s*2.15f),true);  // ↳ Ruft DrawLine auf
        }  // ↳ Ende von Blade
        if(model is "pea" or "bean" or "zucchini"){  // ↳ Führt den Zweig aus, wenn model is "pea" or "bean" or "zucchini"
            bool z=model=="zucchini";  // ↳ Initialisiert z mit model=="zucchini"
            Stroke(-25,26,6,6,z?32:21,z?"366542":"629a3b");Stroke(4,8,27,-29,z?27:19,z?"396a47":"72a643");  // ↳ Ruft Stroke auf
            Dot(-25,26,z?16:11,z?"3e7446":"729435");Dot(25,-28,z?13:9,"719435");  // ↳ Ruft Dot auf
            Stroke(22,-30,36,-43,7,"95a741");  // ↳ Ruft Stroke auf
            if(model=="pea")for(int i=0;i<5;i++)Dot(-22+11*i,24-8*i-i*i*.94f,7,"d2e968");  // ↳ Führt den Zweig aus, wenn model=="pea"
            else Stroke(-26,23,19,-27,4,"a0be64");  // ↳ Führt den Alternativzweig aus
            if(model=="bean")Stroke(-37,8,5,-42,10,"8bbb49");  // ↳ Ruft Stroke auf, falls model=="bean"
        }else{  // ↳ Ende von Bedingung model is "pea" or "bean" or…
            int n=model=="chive"?11:model=="basil"?4:6;  // ↳ Initialisiert n mit je nach model=="chive" entweder 11 oder model=="basil"?4:…
            for(int i=0;i<n;i++)Blade((i-n*.5f+.5f)*1.26f/n,80-Abs(i-n*.5f)*6,  // ↳ Wiederholt den Schritt, solange i<n
                model=="chive"?2:14,model switch{"kale"=>"528072","chard"=>"397338","spinach"=>"529341","basil"=>"7ebf3e",_=>"69a254"});  // ↳ Übergibt model=="chive"?2:14
            if(model is "beet" or "kohlrabi"){  // ↳ Führt den Zweig aus, wenn model is "beet" or "kohlrabi"
                Dot(0,9,31,model=="beet"?"902744":"a5be4c");  // ↳ Ruft Dot auf
                Dot(-8,-2,14,model=="beet"?"c84c60":"d1e578");  // ↳ Ruft Dot auf
                if(model=="beet")Stroke(0,38,-8,47,5,"862440");  // ↳ Ruft Stroke auf, falls model=="beet"
            }  // ↳ Ende von Bedingung model is "beet" or "kohlrabi"
            if(model=="chard")for(int k=-1;k<=1;k++)Stroke(0,36,23*k,-12,6,"e67c57");  // ↳ Führt den Zweig aus, wenn model=="chard"
            if(model=="kale")for(int i=0;i<6;i++)Dot(14*i-35,3*i%7-19,10,"498271");  // ↳ Führt den Zweig aus, wenn model=="kale"
            if(model=="chive"){Dot(9,-35,12,"bd7ac3");Dot(-13,-23,10,"c889cd");}  // ↳ Führt den Zweig aus, wenn model=="chive"
        }  // ↳ Ende von Alternativzweig
        if(key=="paprika"){Stroke(-1,-4,2,-11,5,"4f7a32");Dot(0,12,18,"c8321e");Dot(-7,5,6,"e8664f");}  // ↳ Eine rote Paprikafrucht vor den Blättern unterscheidet sie vom Basilikum.
        if(key=="chili")for(int k=-1;k<=1;k+=2)Stroke(11*k,-6,17*k,30,7,"b3201b");  // ↳ Zwei rote Schoten unterscheiden das Chili von Paprika und Basilikum.
        if(key=="aubergine"){Stroke(0,-2,0,40,19,"4a2448");Dot(0,-4,8,"4f7a32");}  // ↳ Eine längliche, violette Frucht mit grünem Kelch unterscheidet die Aubergine.
        if(key=="leek"){Stroke(0,40,0,8,15,"e6ead0");Stroke(0,8,0,-6,12,"8aa86a");}  // ↳ Ein dicker weißer Schaft unterscheidet den Lauch vom Schnittlauch.
        if(key=="parsnip"){Stroke(0,30,0,56,13,"e6d9b0");Dot(0,32,12,"efe5c4");}  // ↳ Eine cremeweiße Wurzel unter den Blättern unterscheidet die Pastinake vom Spinat.
        if(key=="scorzonera")Stroke(0,30,0,60,8,"3b2e26");  // ↳ Eine schlanke, dunkle Wurzel unterscheidet die Schwarzwurzel.
        if(key=="radicchio"){Dot(0,14,24,"8c2440");Stroke(0,30,0,2,3,"eadfe2");}  // ↳ Ein weinroter Kopf mit heller Rippe unterscheidet den Radicchio.
    }  // ↳ Ende von GardenIcon
}  // ↳ Ende von Hud
