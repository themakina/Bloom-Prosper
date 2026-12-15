using Godot;
using static System.MathF;

namespace Tal;

public partial class Landscape
{
    // A whole patch shares one indexed mesh. The coarse index buffer drops the
    // secondary blades and the rolled edges, keeping the botanical silhouette.
    static Geometry GrassClump(Random random,bool flowers)
    {
        var m=new Geometry();
        float Next(float a,float b)=>a+(b-a)*random.NextSingle();
        const float turn=2.399963f;
        var leaf=new Color("789944");
        void Blade(Vector3 start,Vector3 run,float h,float width,Color ink,bool far,bool outline=false)
        {
            var w=run.Cross(Up).Normalized()*width;
            var tip=start+Up*h+run;
            var mid=start+Up*(h*.65f)+run*.29f;
            var n=(Up*.7f-run.Normalized()).Normalized();
            int b=m.Add(start-w,n,Tint(ink,.51f));
            m.Add(start+w,n,Tint(ink,.56f));
            m.Add(mid+w*.65f,n,ink);
            m.Add(mid-w*.65f,n,ink);
            m.Add(tip,(Up-run).Normalized(),Tint(ink,1.29f));
            m.Quad(b,b+1,b+2,b+3);
            m.Face(b+3,b+2,b+4);
            if(far)m.Far(b,b+1,b+4);
            if(outline)m.Horizon(b,b+1,b+4);
        }
        if(flowers){
            for(int i=0;i<4;i++){
                float a=i*turn;
                var foot=Radial(a)*(.043f+.057f*i)-Up*.009f;
                var stalk=foot+Up*Next(.18f,.296f)+Radial(a)*.052f;
                var w=Radial(a+1.57f)*.003f;
                int stem=m.Add(foot-w,Up,Tint(leaf,.5f));
                m.Add(foot+w,Up,Tint(leaf,.5f));
                m.Add(stalk+w,Up,leaf);
                m.Add(stalk-w,Up,leaf);
                m.Quad(stem,stem+1,stem+2,stem+3);
                m.Far(stem,stem+1,stem+2);
                if(i<2)m.Horizon(stem,stem+1,stem+2);
                for(int j=0;j<3;j++)
                    Blade(foot.Lerp(stalk,.18f*j),Radial(a+j*turn)*Next(.043f,.082f),Next(.03f,.08f),.012f,leaf,false);
                var n=(Up+Radial(a)*Next(.1f,.68f)).Normalized();
                var u=n.Cross(Vector3.Back).Normalized();
                var v=n.Cross(u);
                var petal=new Color("fff9ec");
                var pollen=new Color("d48a22");
                int count=i%2==0?10:8;
                float radius=Next(.033f,.052f);
                int disc=m.Add(stalk+n*.009f,n,new("ffbe39"));
                for(int j=0;j<count;j++){
                    float t=j*Tau/count;
                    var d=u*Cos(t)+v*Sin(t);
                    var h=d.Cross(n)*(radius*.193f);
                    var tip=stalk+d*radius+n*Next(.002f,.013f);
                    int b=m.Add(stalk+d*(radius*.32f)+n*.005f,n,pollen);
                    m.Add(tip-h,n,petal);
                    m.Add(tip+d*.004f,n,petal);
                    m.Add(tip+h,n,petal);
                    m.Face(b,b+1,b+2);m.Face(b,b+2,b+3);
                    m.Face(disc,b,disc+1+((j+1)%count)*4);
                    if(i!=3)m.Far(disc,b+1,b+3);
                    if(i<2&&j%2==0)m.Horizon(disc,b+1,b+3);
                }
            }
        }else{
            for(int i=0;i<11;i++){
                float a=i*turn;
                var foot=Radial(a)*(.089f*Sqrt(i))-Up*.007f;
                var hue=Tint(new(i%4==0?"87a340":"698942"),Next(.76f,1.06f));
                float h=Next(.075f,.211f)*(i==1?1.52f:1);
                for(int j=0;j<4;j++){
                    var dir=Radial(j*turn+a*.67f);
                    var p=foot+dir*.012f;
                    Blade(p,dir*Next(.04f,.114f),h*Next(.45f,1.14f),Next(.005f,.012f),hue,j<2,j==0);
                }
                if(i==1){
                    var end=foot+Up*(h*1.23f)+Radial(a)*.042f;
                    var husk=new Color("c4ae67");
                    m.Leaf(foot+Vector3.Right*.004f,foot-Vector3.Right*.004f,end,Up,hue,husk);
                    for(int j=0;j<7;j++){
                        var p=end.Lerp(foot,.022f*j);
                        var d=Radial(j*turn);
                        m.Leaf(p-d.Cross(Up)*.004f,p+d.Cross(Up)*.004f,p+d*.009f+Up*.024f,Up,husk,new("d7c176"));
                    }
                }
            }
            // Low three-lobed clover below the longer grass.
            for(int i=0;i<3;i++){
                var start=Radial(turn*i)*.168f+Up*Next(.022f,.052f);
                for(int j=0;j<3;j++){
                    var d=Radial(i+Tau*j/3);
                    var w=d.Cross(Up)*.017f;
                    int baseIndex=m.Add(start,Up,Tint(leaf,.59f));
                    m.Add(start+d*.028f+w,Up,leaf);
                    m.Add(start+d*.04f+Up*.011f,Up,Tint(leaf,1.14f));
                    m.Add(start+d*.028f-w,Up,leaf);
                    m.Quad(baseIndex,baseIndex+1,baseIndex+2,baseIndex+3);
                }
            }
        }
        return m;
    }
}
