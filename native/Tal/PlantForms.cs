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
        void CarrotFrond(V root,V stem,V d,float s,Color green)
        {
            var bend=root+stem*.48f-d*(.022f*s);
            var tip=root+stem;
            Stalk(root,bend,.0053f*s,.0033f*s,new("69972e"));
            Stalk(bend,tip,.0033f*s,.0016f*s,green);
            var side=d.Cross(Up);
            for(int i=0;i<6;i++){
                var axis=i<2?bend-root:tip-bend;
                var start=i<2?root.Lerp(bend,.63f+.2f*i):bend.Lerp(tip,.09f+.22f*(i-2));
                var up=axis.Normalized();
                float length=(.099f-.01f*i)*s;
                for(int sign=-1;sign<=1;sign+=2){
                    var pinna=(side*sign+up*(.41f+.11f*i))*length;
                    Blade(start,pinna,.009f*s,green);
                    // The paired fine divisions disappear before the silhouette.
                    var fork=start+pinna*.44f;
                    Blade(fork,pinna*.34f+up*(length*.42f),.006f*s,green,true);
                    Blade(fork,pinna*.38f-up*(length*.21f),.005f*s,green,true);
                }
            }
            Blade(tip,(tip-bend)*.24f,.008f*s,green);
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
                Bulb(seed,Up,.0023f*s,.0039f*s,new("f8ce6d"),4,2,detail:true);
            }
            LinkFruit(first,tip);
        }

        void TomatoTruss(V node,float s,float angle,int level,int stage)
        {
            var d=Dir(angle);
            float bearing=.5f+.5f*Sin(angle*2.7f+level*4.06f);
            int count=bearing<.36f?2:bearing<.8f?3:4;
            float load=(stage==3?.28f:1)*(.46f+.13f*count);
            var fork=node+(d*.172f+Up*(.079f-.091f*load))*s;
            var arc=node.Lerp(fork,.52f)+Up*(.046f*s);
            Stalk(node,arc,.009f*s,.007f*s,new("69972f"));
            Stalk(arc,fork,.007f*s,.005f*s,new("79943b"));
            for(int k=0;k<count;k++){
                float sign=k%2==0?1:-1;
                var arm=d.Cross(Up)*(.094f*sign)+d*(.023f+k*.082f);
                var shoulder=fork+(arm*.82f+Up*.032f)*s;
                float age=Math.Clamp(.92f+.22f*bearing-.116f*level-.074f*k,0,1);
                var tip=fork+(arm-Up*(.033f+(.052f+.107f*age)*load))*s;
                if(stage==3&&age<.82f||level==3&&k==count-1){
                    var flower=fork+(arm+Up*.011f)*s;
                    Stalk(fork,flower,.004f*s,.002f*s,new("719033"));
                    Flower(flower,(d+Up*.25f).Normalized(),.048f*s,6,new("ffc834"),new("b88012"));
                    continue;
                }
                FruitStem(fork,shoulder,tip,s);
                var c=stage==3?new Color("96ab37"):age<.64f?
                    new Color("849838").Lerp(new("f39a37"),age/.64f):
                    new Color("f39a37").Lerp(new("bb2319"),Math.Clamp((age-.64f)*3.94f,0,1));
                float r=(.044f+.028f*age)*s*(stage==3?.61f:1);
                int first=positions.Count;
                Bulb(tip-Up*r*.82f,Up,r,.89f*r,c,14,8,.014f,.021f);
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
            float height=pea?.95f:.48f;
            for(int j=0;j<(pea?2:4);j++){
                var stem=Dir(angle+Step*j);
                var top=p+(Up*height*Rand(.82f,1.07f)+stem*Rand(.06f,.16f))*s;
                Stalk(p,top,.009f*s,.003f*s,new("779839"));
                for(int i=0;i<6;i++){
                    var node=p.Lerp(top,.23f+.151f*i);var d=Dir(angle+i*Step+j);
                    var end=node+(d*.094f+Up*.041f)*s;
                    Stalk(node,end,.004f*s,.003f*s,new("699939"));
                    for(int k=-1;k<=1;k++){
                        if(pea&&k==0)continue;
                        var dir=Dir(angle+i*Step+j+.97f*k);
                        Leaf(end,dir,(pea?.087f:.116f)*s,(pea?.038f:.056f)*s,.032f*s,.042f*s,
                            .22f,Tint(new(pea?"719744":"4e8734"),Rand(.87f,1.14f)),.03f);
                    }
                    if(pea&&i>3){
                        V a=end;
                        for(int k=0;k<8;k++){
                            var next=end+(d*(k*.016f)+Up*(k*.013f)+Dir(k*1.04f)*.018f)*s;
                            Stalk(a,next,.0017f*s,.0012f*s,new("a4bf60"),true);a=next;
                        }
                    }
                    if(i<2||stage<3)continue;
                    if(stage==3||i==5)Flower(end,(Up+d).Normalized(),.028f*s,5,new(pea?"fff6e6":"ddaedb"),new("ddb85b"));
                    else {
                        Color c=Tint(new(pea?"84a338":"538529"),Rand(.87f,1.09f));
                        // Each cross section follows the enclosing pod. The beans
                        // form subtle swellings in the two valves, never loose beads.
                        V last=end;
                        float radius=.003f*s;
                        for(int joint=1;joint<=9;joint++){
                            float t=joint/9f;
                            var next=end+(d*(.067f*t+.019f*Sin(t*PI))-Up*(.167f*t))*s;
                            float girth=s*(.0015f+(.009f+.003f*Cos(t*PI*10))*Pow(Sin(PI*t*.999f),.54f));
                            Stalk(last,next,radius,girth,c,organ:Pod);
                            radius=girth;last=next;
                        }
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
