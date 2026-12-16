using Godot;
using static System.MathF;

namespace Tal;

public partial class Landscape
{
    // Place a shorter layer on the open side of a boundary. Scan only when
    // occupied cells or the terrain change. The alpha channel is water only.
    uint borderSeed;
    MultiMesh fringeMesh=null!;
    MultiMeshInstance3D fringeNode=null!;
    internal int FringeUpdates {get;private set;}
    internal int VergeCount=>fringeMesh.VisibleInstanceCount;
    internal bool RootedFringe {get;private set;}
    void EdgeLayer(uint seed)
    {
        borderSeed=seed;
        fringeMesh=new MultiMesh{Mesh=GrassClump(new Random((int)seed),false,0,true).Bake(),
            TransformFormat=MultiMesh.TransformFormatEnum.Transform3D};
        fringeNode=new MultiMeshInstance3D{Name="Wiesenrand",Multimesh=fringeMesh,
            MaterialOverride=meadowFinishes[0],ExtraCullMargin=.21f,
            CastShadow=GeometryInstance3D.ShadowCastingSetting.Off};
        AddChild(fringeNode);
    }
    bool OpenCell(int x,int z){
        int i=Index(x,z);
        return (nextMask[i]|nextMask[i+1]|nextMask[i+2])==0;
    }
    bool EdgesChanged(){
        for(int i=0;i<mask.Length;i+=4)
            if(mask[i]!=nextMask[i]||mask[i+1]!=nextMask[i+1]||mask[i+2]!=nextMask[i+2])return true;
        return false;
    }
    void GrowEdges(){
        if(fringeMesh==null)return;
        List<Transform3D> tufts=[];
        void Run(int x,int z,int dx,int dz){
            if(OpenCell(x+dx,z+dz))return;
            uint key=borderSeed+(uint)((dx+2*dz+3)*79);
            float strength=Hash(x,z,key+13);
            int steps=density switch{0=>1,1=>2,2=>3,_=>4};
            for(int i=0;i<steps;i++){
                uint k=key+(uint)(i*11);
                if(Hash(x,z,k)>.64f+.33f*strength)continue;
                // The first tuft has the same location in all detail profiles.
                float across=(.24f*i+Hash(x,z,k+1)*.84f)%1f-.5f;
                float scale=.43f+.41f*Hash(x,z,k+2);
                float rise=.22f+.36f*strength+.14f*Hash(x,z,k+3);
                float offset=.5f-.112f*scale-.164f*Hash(x,z,k+4);
                float px=x+.5f+dx*offset+dz*across,pz=z+.5f+dz*offset-dx*across;
                var rotation=new Basis(Up,Hash(x,z,k+5)*Tau).Scaled(new(scale,rise,scale));
                tufts.Add(new(rotation,new(px,(float)(shown?.Sample(px,pz)??0),pz)));
            }
        }
        for(int z=-Border;z<Border;z++)for(int x=-Border;x<Border;x++){
            if(!OpenCell(x,z))continue;
            Run(x,z,-1,0);Run(x,z,1,0);Run(x,z,0,-1);Run(x,z,0,1);
        }
        if(fringeMesh.InstanceCount<tufts.Count)fringeMesh.InstanceCount=tufts.Count+128;
        RootedFringe=true;
        for(int i=0;i<tufts.Count;i++){
            var p=tufts[i].Origin;
            RootedFringe&=OpenCell((int)Floor(p.X),(int)Floor(p.Z))&&p.IsFinite();
            fringeMesh.SetInstanceTransform(i,tufts[i]);
        }
        fringeMesh.VisibleInstanceCount=tufts.Count;
        fringeNode.Visible=tufts.Count>0;
        FringeUpdates++;
    }

    // Each variant has two cheaper index buffers on the same stem positions.
    // Alpha carries a growth phase per tuft or a flower head mask.
    static Geometry GrassClump(Random random,bool flowers,int form,bool margin=false)
    {
        var m=new Geometry();
        float Next(float a,float b)=>a+(b-a)*random.NextSingle();
        const float turn=2.399963f;
        var leaf=new Color("759448");
        void Blade(Vector3 start,Vector3 run,float h,float width,Color ink,bool far,bool outline,float phase)
        {
            Vector3 outwards=run.Normalized(),side=outwards.Cross(Up);
            var ridge=start+Up*(h*.65f)+run*.26f;
            var tip=start+Up*h+run;
            var n=(Up*.51f-outwards).Normalized();
            var crease=ridge-outwards*(width*.31f);
            int b=m.Add(start-side*width,n,Tint(ink,.43f,phase));
            m.Add(start+side*width,n,Tint(ink,.5f,phase));
            m.Add(ridge+side*(width*.78f),(n+side*.36f).Normalized(),Tint(ink,.93f,phase));
            m.Add(ridge-side*(width*.78f),(n-side*.36f).Normalized(),Tint(ink,.85f,phase));
            m.Add(tip,(Up-outwards*.3f).Normalized(),Tint(ink,1.27f,phase));
            m.Add(crease,n,Tint(ink,1.17f,phase));
            m.Face(b,b+1,b+5);m.Face(b+1,b+2,b+5);m.Face(b,b+5,b+3);
            m.Face(b+3,b+5,b+4);m.Face(b+5,b+2,b+4);
            if(far)m.Far(b,b+1,b+4);
            if(outline)m.Horizon(b,b+1,b+4);
        }
        void Stem(Vector3 foot,Vector3 tip,float width,Color c,float phase,bool far,bool outline)
        {
            var side=(tip-foot).Normalized().Cross(Vector3.Back).Normalized();
            var w=side*width;
            int b=m.Add(foot-w,Up,Tint(c,.6f,phase));
            m.Add(foot+w,Up,Tint(c,.69f,phase));
            m.Add(tip+w*.53f,Up,Tint(c,1.07f,phase));
            m.Add(tip-w*.53f,Up,Tint(c,.92f,phase));
            m.Quad(b,b+1,b+2,b+3);
            if(far){m.Far(b,b+1,b+2);m.Far(b,b+2,b+3);}
            if(outline){m.Horizon(b,b+1,b+2);m.Horizon(b,b+2,b+3);}
        }
        void Clover(Vector3 foot,float a,float phase)
        {
            var start=foot+Radial(a)*.021f+Up*Next(.032f,.079f);
            Stem(foot,start,.0023f,leaf,phase,false,false);
            var green=new Color("50803e");
            for(int j=0;j<3;j++){
                var d=Radial(j*Tau/3+a);
                float r=Next(.032f,.048f);
                var w=d.Cross(Up)*r;
                int b=m.Add(start,Up,Tint(green,.57f,phase));
                foreach(float t in new[]{.42f,.77f,1f}){
                    var center=start+d*(r*t)+Up*(r*.23f*t*t);
                    var rim=w*(t==1?.25f:.43f);
                    var marking=t==.77f?new Color("97b35f"):green;
                    m.Add(center-rim+Up*.005f,(Up-w*5).Normalized(),Tint(marking,1.07f,phase));
                    m.Add(center-d*(t==1?.005f:.002f),Up,Tint(marking,.85f,phase));
                    m.Add(center+rim+Up*.005f,(Up+w*5).Normalized(),Tint(marking,1.03f,phase));
                }
                m.Face(b,b+1,b+2);m.Face(b,b+2,b+3);
                for(int k=b+1;k<=b+4;k+=3){m.Quad(k,k+1,k+4,k+3);m.Quad(k+1,k+2,k+5,k+4);}
            }
        }
        if(flowers){
            int heads=3+form%3;
            for(int i=0;i<heads;i++){
                float a=i*turn+Next(-.51f,.51f);
                int type=(form+(i==2?1:0))%3;
                var foot=Radial(a)*Next(.06f,.261f)-Up*.009f;
                var stalk=foot+Up*Next(.167f,.307f)+Radial(a)*.047f;
                Stem(foot,stalk,.0032f,leaf,0,true,i<2);
                for(int j=0;j<3;j++)
                    Blade(foot.Lerp(stalk,.17f*j),Radial(a+j*turn)*Next(.043f,.082f),Next(.03f,.08f),.012f,leaf,false,false,0);
                var n=(Up+Radial(a)*Next(.1f,.68f)).Normalized();
                var u=n.Cross(Vector3.Back).Normalized();
                var v=n.Cross(u);
                var petal=new Color(type==0?"fff9ec":type==1?"ffca36":"8892e4");
                var pollen=new Color(type==2?"514e80":"d88422");
                int count=type==0?13:type==1?5:9;
                float r=Next(.033f,.052f)*(type==1?.77f:1);
                int disc=m.Add(stalk+n*.009f,n,new(type==2?"47375d":"ffb637"));
                for(int j=0;j<count;j++){
                    float t=(j+Next(-.056f,.056f))*Tau/count;
                    var d=u*Cos(t)+v*Sin(t);
                    var side=d.Cross(n)*(r*(type==1?.54f:.19f));
                    var tip=stalk+d*r+n*Next(.001f,.014f);
                    var fold=stalk.Lerp(tip,.64f)+n*(type==1?-.004f:.006f);
                    int b=m.Add(stalk+d*(r*.25f)+n*.005f,n,pollen);
                    m.Add(fold-side,(n-d*.3f).Normalized(),petal);
                    m.Add(fold+side,(n+d*.3f).Normalized(),petal);
                    m.Add(tip-side*.72f,n,petal);
                    m.Add(tip+d*(type==2?-.006f:.003f),n,petal);
                    m.Add(tip+side*.72f,n,petal);
                    m.Face(b,b+1,b+2);m.Quad(b+1,b+3,b+4,b+2);m.Face(b+2,b+4,b+5);
                    m.Face(disc,b,disc+1+((j+1)%count)*6);
                    m.Far(disc,b+3,b+5);
                    if(i<2&&(type==1||j%2==0))m.Horizon(disc,b+3,b+5);
                }
            }
        }else{
            int count=margin?6:10+form%4;
            for(int i=0;i<count;i++){
                float a=i*turn+Next(-.29f,.29f),phase=Next(0,.99f);
                var foot=Radial(a)*((margin?.044f:.096f)*Sqrt(i))-Up*(margin?.012f:.009f);
                var ink=new Color((i+form)%4==0?"97a750":form%2==0?"708f41":"628847");
                var hue=Tint(ink,Next(.74f,1.09f));
                float h=Next(.081f,.228f)*(i==1?1.32f:1);
                int blades=3+(i+form)%3;
                for(int j=0;j<blades;j++){
                    var dir=Radial(j*turn+a*.67f);
                    var p=foot+dir*.012f;
                    Blade(p,dir*Next(.035f,.101f),h*Next(.45f,1.14f),Next(.005f,.013f),hue,j<2,j==0,phase);
                }
                if(!margin&&i==1&&form!=2){
                    var end=foot+Up*(h*1.23f)+Radial(a)*.042f;
                    var husk=new Color(form%2==0?"bdac6c":"a1ac64");
                    Stem(foot,end,.0036f,husk,phase,true,false);
                    for(int j=0;j<8;j++){
                        var p=end.Lerp(foot,.029f*j);
                        var d=Radial(j*turn);
                        var seed=p+d*(form%2==0?.005f:.007f+.003f*j)+Up*Next(.012f,.026f);
                        Blade(p,d*(seed-p).Dot(d),seed.Y-p.Y,.004f,husk,j%2==0,false,phase);
                    }
                }
            }
            // A low, irregular second cohort links the taller tussocks. These
            // fine blades only belong to the closest index buffer. Giving
            // each form its own stream preserves all established roots.
            if(!margin){
                // Photographed side shoots in curved, world-oriented fans.
                // Each footprint has its own direction, bow and length. They
                // share the existing wind and trampling field of the 3D blades.
                ReadOnlySpan<(int x,int y,int w,int h,int root)> shoots=[
                    (709,678,180,339,797),(430,699,202,318,540),(361,28,122,294,405),
                    (549,366,187,196,667),(281,411,191,142,370),(44,697,134,316,106)];
                var fans=new Random(34367+9127*form);
                for(int j=0;j<7;j++){
                    var patch=shoots[(form+j)%shoots.Length];
                    float angle=turn*j+.7f*fans.NextSingle();
                    var foot=Radial(angle)*(.328f*Sqrt(fans.NextSingle()))-Up*.012f;
                    var ray=Radial(angle+fans.NextSingle()*3);
                    var across=ray.Cross(Up);
                    float len=(.117f+.142f*fans.NextSingle())*(patch.w>patch.h?.62f:1);
                    float phase=fans.NextSingle();
                    float arc=len*(.14f+phase*.47f);
                    var ink=new Color("54712f").Lerp(new Color("90a345"),fans.NextSingle());
                    for(int row=0;row<4;row++){
                        float v=row/3f;
                        for(int col=0;col<3;col++){
                            float u=col*.5f;
                            float x=(patch.x+patch.w*u-patch.root)*len/patch.h;
                            var pos=foot+Up*len*v+across*x+ray*(v*v*arc+x*x*2.9f);
                            var normal=(Up*(.32f+v)-ray*.65f+across*(x*4.9f)).Normalized();
                            int b=m.Add(pos,normal,Tint(ink,.55f+.64f*v,phase));
                            m.GrassUV(new Vector2(patch.x+patch.w*u,patch.y+patch.h*(1-v))/1024f);
                            if(row>0&&col>0)m.Quad(b-4,b-3,b,b-1);
                        }
                    }
                }
                var shortBlades=new Random(6517+form*733);
                for(int i=0;i<38;i++){
                    float a=turn*i+.72f*shortBlades.NextSingle();
                    var root=Radial(a)*(.416f*Sqrt(shortBlades.NextSingle()))-Up*.007f;
                    var dir=Radial(6.28f*shortBlades.NextSingle());
                    var side=dir.Cross(Up)*(.0038f+.0067f*shortBlades.NextSingle());
                    float h=.041f+.069f*shortBlades.NextSingle();
                    float t=shortBlades.NextSingle();
                    var tip=root+Up*h+dir*(h*(.35f+t*.42f));
                    var n=(Up*.63f-dir).Normalized();
                    var green=new Color("426933").Lerp(new Color("91a548"),t);
                    int k=m.Add(root-side,n,Tint(green,.42f,t));
                    m.Add(root+side,n,Tint(green,.53f,t));
                    m.Add(tip,(Up-dir*.54f).Normalized(),Tint(green,1.21f,t));
                    m.Face(k,k+1,k+2);
                }
            }
            for(int i=0;i<(margin?1:2+form%3);i++)
                Clover(Radial(turn*i)*(margin?.059f:.174f)-Up*.007f,turn*i,Next(0,.99f));
        }
        return m;
    }
}
