using Godot;
using static System.MathF;

namespace Tal;

public partial class Landscape
{
    // Place a shorter layer on the open side of a boundary. Scan only when
    // occupied cells or the terrain change. The alpha channel is water only.
    uint borderSeed;
    MultiMesh fringeMesh=null!;
    const int Lavender=4;
    readonly Cohort[] wildflowers=new Cohort[5];
    internal int WaysideBlooms=>wildflowers.Sum(c=>c.Count);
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
        for(int i=0;i<wildflowers.Length;i++){
            var form=GrassClump(new Random(unchecked((int)seed+i*179)),true,i,true).Bake();
            var batch=new MultiMesh{Mesh=form,TransformFormat=MultiMesh.TransformFormatEnum.Transform3D};
            wildflowers[i]=new(batch);
            AddChild(new MultiMeshInstance3D{
                Multimesh=batch,MaterialOverride=meadowFinishes[1],Name="Wegsaum"+i,
                VisibilityRangeEnd=43,ExtraCullMargin=.23f,
                CastShadow=GeometryInstance3D.ShadowCastingSetting.DoubleSided
            });
        }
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
        foreach(var group in wildflowers)group.Poses.Clear();
        bool drift;
        void Run(int x,int z,int dx,int dz){
            if(OpenCell(x+dx,z+dz))return;
            uint key=borderSeed+(uint)((dx+2*dz+3)*79);
            float strength=Hash(x,z,key+13);
            // Follow the open side of existing beds and walls. The path mask
            // has priority at every doorway. Denser profiles add smaller companions.
            int neighbour=Index(x+dx,z+dz);
            if((nextMask[neighbour]==0||strength>.68f)&&strength>.15f&&density>0){
                float tint=Noise(x*.274f,z*.274f,key+53)+.29f*(Hash(x,z,key+29)-.5f);
                int form=tint<.302f?0:tint<.582f?1:2;
                int groups=1+(density>=2&&strength>.39f?1:0)+(density==3&&strength>.64f?1:0);
                for(int j=0;j<groups;j++){
                    float along=(Hash(x,z,key+(uint)j+19)*.33f-.31f)+j*.186f;
                    float offset=.113f+Hash(x,z,key+(uint)j+27)*.178f;
                    float px=x+.5f+dx*offset+dz*along,pz=z+.5f+dz*offset-dx*along;
                    float size=(.76f+.48f*Hash(x,z,key+(uint)j+29))*(j==0?1:.73f);
                    float rise=(.791f+.87f*strength)*size;
                    var spin=new Basis(Up,Hash(x,z,key+(uint)j+31)*Tau).Scaled(new(size,rise,size));
                    int group=j>0&&strength>.57f?(form+1)%3:form;
                    if(group==1&&Hash(x,z,key+59)>.49f)group=3;
                    wildflowers[group].Poses.Add(new(spin,new(px,(float)(shown?.Sample(px,pz)??0),pz)));
                }
                // One outer patch per free cell, even where several borders
                // meet. Coarse noise repeats the colour along the verge. The
                // extra row faces the meadow, away from the path or bed.
                if(!drift&&strength>.37f){
                    drift=true;
                    float hue=Noise(x*.21f,z*.21f,borderSeed+167);
                    int accent=hue<.36f?0:hue>.64f?1:Lavender;
                    int companions=density>=2&&strength>.72f?2:1;
                    for(int j=0;j<companions;j++){
                        uint k=key+83+(uint)j*7;
                        float along=(j==0?1:-1)*(.167f+.117f*Hash(x,z,k));
                        float offset=-.12f+.135f*Hash(x,z,k+1);
                        float px=x+.5f+dx*offset+dz*along,pz=z+.5f+dz*offset-dx*along;
                        float size=(j==0?.79f:.61f)+.21f*Hash(x,z,k+2);
                        var spin=new Basis(Up,Hash(x,z,k+3)*Tau).Scaled(new(size,size*(.86f+.36f*strength),size));
                        int species=j==0?accent:hue<.5f?1:0;
                        wildflowers[species].Poses.Add(new(spin,new(px,(float)(shown?.Sample(px,pz)??0),pz)));
                    }
                }
            }
            int steps=density switch{0=>1,1=>2,2=>3,_=>4};
            for(int i=0;i<steps;i++){
                uint k=key+(uint)(i*11);
                if(Hash(x,z,k)>.64f+.33f*strength)continue;
                // The first tuft has the same location in all detail profiles.
                float across=(.24f*i+Hash(x,z,k+1)*.84f)%1f-.5f;
                float scale=.43f+.41f*Hash(x,z,k+2);
                float rise=.31f+.46f*strength+.15f*Hash(x,z,k+3);
                float offset=.5f-.112f*scale-.164f*Hash(x,z,k+4);
                float px=x+.5f+dx*offset+dz*across,pz=z+.5f+dz*offset-dx*across;
                var rotation=new Basis(Up,Hash(x,z,k+5)*Tau).Scaled(new(scale,rise,scale));
                tufts.Add(new(rotation,new(px,(float)(shown?.Sample(px,pz)??0),pz)));
            }
        }
        for(int z=-Border;z<Border;z++)for(int x=-Border;x<Border;x++){
            if(!OpenCell(x,z))continue;
            drift=false;
            Run(x,z,-1,0);Run(x,z,1,0);Run(x,z,0,-1);Run(x,z,0,1);
        }
        if(fringeMesh.InstanceCount<tufts.Count)fringeMesh.InstanceCount=tufts.Count+128;
        RootedFringe=true;
        foreach(var group in wildflowers){
            foreach(var placement in group.Poses){
                var p=placement.Origin;
                RootedFringe&=p.IsFinite()&&OpenCell((int)Floor(p.X),(int)Floor(p.Z));
            }
            group.Upload();
        }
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
        // Cow parsley. The small heads sit on separate spokes of the same
        // umbel. Keep the primary rays and the outer silhouette in the LODs.
        void Umbel(Vector3 foot,float a,int index){
            var lean=Radial(a)*Next(.047f,.144f);
            var elbow=foot+Up*Next(.22f,.39f)+lean*.39f;
            var crown=elbow+Up*Next(.079f,.202f)+lean;
            var green=new Color("547338");
            Stem(foot,elbow,.0056f,green,0,true,index==0);
            Stem(elbow,crown,.0041f,green,0,true,index==0);
            for(int j=0;j<4;j++){
                var start=foot.Lerp(elbow,.18f+.227f*j);
                var d=Radial(a+j*turn);
                var axis=d*Next(.109f,.196f)+Up*Next(.04f,.147f);
                Stem(start,start+axis,.0028f,green,0,j==1,false);
                var side=d.Cross(Up);
                for(int pair=0;pair<5;pair++){
                    var stem=start+axis*(.14f+pair*.149f);
                    for(int sign=-1;sign<=1;sign+=2){
                        var end=stem+(side*sign+d*.59f)*(.053f-.006f*pair)+Up*.016f;
                        var tone=Tint(green,Next(.74f,1.31f),0);
                        var width=d*(.012f-pair*.0014f);
                        int b=m.Add(stem,Up,Tint(green,.52f,0));
                        var mid=stem.Lerp(end,.61f)+Up*.014f;
                        m.Add(mid-width,Up,tone);
                        m.Add(mid+width,Up,tone);
                        m.Add(end,(Up+d*.48f).Normalized(),Tint(tone,1.23f,0));
                        m.Face(b,b+1,b+2);m.Face(b+1,b+3,b+2);
                        if(pair%2==0)m.Far(b,b+1,b+3);
                    }
                }
            }
            float radius=Next(.061f,.097f);
            var skew=Radial(Next(0,Tau));
            for(int j=0;j<11;j++){
                var ray=Radial(a+j*turn);
                float r=radius*Sqrt((j+.36f)/11);
                var head=crown+ray*r+Up*(.059f+.013f*ray.Dot(skew)-r*r*2.7f);
                Stem(crown,head,.0018f,green,0,j%3==0,false);
                float spread=Next(.016f,.03f);
                int eye=m.Add(head,Up,new("eee1b6"));
                for(int q=0;q<7;q++){
                    var axis=Radial(a+q*Tau/7);
                    float h=Next(.002f,.011f);
                    var tip=head+axis*spread+Up*h;
                    var width=axis.Cross(Up)*(.46f*spread);
                    var ink=new Color(q%3==1?"eee9db":"fffcec");
                    m.Add(tip-width,Up,ink);m.Add(tip+width,Up,ink);
                    m.Face(eye,eye+1+2*q,eye+2+2*q);
                }
                m.Far(eye+1,eye+5,eye+9);m.Far(eye+1,eye+9,eye+12);
                if(index==0||j%2==1)m.Horizon(eye+1,eye+5,eye+10);
            }
        }
        if(flowers&&margin&&form==Lavender){
            // Silvery opposite leaves below compact spikes. A tapered core
            // carries the colour through both LODs as the small lips drop out.
            var grey=new Color("7c987e");
            for(int i=0;i<7;i++){
                float a=i*turn+Next(-.22f,.22f);
                var ray=Radial(a);
                float spread=Sqrt(i/7f);
                var root=ray*(spread*.082f)-Up*.009f;
                var tip=root+Up*(Next(.522f,.603f)-.166f*spread)+ray*(.132f*spread);
                var baseBud=root.Lerp(tip,.69f);
                bool outline=i%2==0;
                Stem(root,baseBud,.0048f,grey,0,true,outline);
                for(int pair=0;pair<3;pair++){
                    var node=root.Lerp(baseBud,.09f+pair*.203f);
                    var d=Radial(a+pair*PI*.5f);
                    for(int sign=-1;sign<=1;sign+=2)
                        Blade(node,d*(sign*Next(.059f,.114f)),Next(.061f,.13f),
                            .011f,grey,pair==1,outline&&pair==1,0);
                }
                int start=m.Add(baseBud,Up,new("51365e"));
                var middle=baseBud.Lerp(tip,.44f);
                for(int k=0;k<4;k++){
                    var n=Radial(a+k*PI*.5f);
                    m.Add(middle+n*.023f,(n+Up*.44f).Normalized(),new("8258c0"));
                }
                int peak=m.Add(tip,Up,new("b180e1"));
                for(int k=0;k<4;k++){
                    int u=start+1+k,v=start+1+(k+1)%4;
                    m.Face(start,u,v);m.Face(peak,v,u);
                    m.Far(start,u,v);m.Far(peak,v,u);
                    if(outline){m.Horizon(start,u,v);m.Horizon(peak,v,u);}
                }
                for(int tier=0;tier<5;tier++){
                    var at=baseBud.Lerp(tip,.06f+tier*.18f);
                    for(int k=0;k<3;k++){
                        var d=Radial(a+k*Tau/3+tier*1.04f);
                        var side=d.Cross(Up)*.011f;
                        var lip=at+Up*.014f+d*(.029f-tier*.0026f);
                        int b=m.Add(at,d,new("553e80"));
                        var purple=Tint(new("895bca"),Next(.86f,1.08f),1);
                        m.Add(lip-side,Up,purple);m.Add(lip+Up*.018f,d,new("bb84f1"));
                        m.Add(lip+side,Up,purple);
                        m.Quad(b,b+1,b+2,b+3);
                    }
                }
            }
        }else if(flowers&&margin&&form==3){
            for(int i=0;i<4;i++)Umbel(Radial(turn*i)*Next(.037f,.188f)-Up*.008f,Next(0,Tau),i);
        }else if(flowers&&margin&&form==2){
            // Slender whorls on arching meadow sage. Build each flower lip
            // around its calyx and preserve the individual spikes at distance.
            for(int i=0;i<9;i++){
                var direction=Radial(i*turn+Next(-.28f,.28f));
                var foot=direction*Next(.012f,.114f)-Up*.008f;
                var tip=foot+Up*Next(.339f,.704f)+direction*Next(.056f,.163f);
                Stem(foot,tip,.0043f,leaf,0,true,i%2==0);
                for(int j=0;j<5;j++)
                    Blade(foot.Lerp(tip,.058f*j),Radial(j*turn+i)*Next(.064f,.123f),Next(.051f,.146f),Next(.009f,.019f),new("687541"),false,false,0);
                for(int j=0;j<8;j++){
                    float r=.029f-j*.00179f;
                    var at=foot.Lerp(tip,.621f+j*.053f);
                    for(int k=0;k<3;k++){
                        var d=Radial(k*Tau/3+j*1.029f+i);
                        var w=d.Cross(Up)*r*.38f;
                        var lip=at+Up*(.009f+j*.00081f)+d*r;
                        var ink=Tint(new Color(k==1?"8852b2":"67469c"),Next(.86f,1.22f),1);
                        int b=m.Add(at-Up*.007f,d,new("553457"));
                        m.Add(lip-w,(Up+d*.11f).Normalized(),ink);
                        m.Add(lip+Up*.016f,d,new("c0a3ed"));
                        m.Add(lip+w,(Up+d*.11f).Normalized(),ink);
                        m.Quad(b,b+1,b+2,b+3);
                        if(k==0||j%2==1)m.Far(b,b+1,b+3);
                        if(k==0&&j%2==0)m.Horizon(b,b+1,b+3);
                    }
                }
            }
        }else if(flowers){
            int heads=margin?form==0?5:9:3+form%3;
            for(int i=0;i<heads;i++){
                float a=i*turn+Next(-.51f,.51f);
                int type=margin?form==0?3:0:(form+(i==2?1:0))%3;
                var foot=Radial(a)*Next(.06f,.261f)-Up*.009f;
                var stalk=foot+Up*(margin?Next(.193f,.604f):Next(.169f,.313f))+Radial(a)*.073f;
                bool outline=margin||i<2;
                Stem(foot,stalk,.0032f,leaf,0,true,outline);
                for(int j=0;j<3;j++)
                    Blade(foot.Lerp(stalk,.17f*j),Radial(a+j*turn)*Next(.043f,.082f),Next(.03f,.08f),.012f,leaf,false,false,0);
                var n=(Up+Radial(a)*Next(.1f,.68f)).Normalized();
                var u=n.Cross(Vector3.Back).Normalized();
                var v=n.Cross(u);
                var petal=new Color(type==3?i%2==0?"e1371a":"ed4d26":type==0?"fff9ec":type==1?"ffca36":"8892e4");
                var pollen=new Color(type==3?"4b252a":type==2?"514e80":"d88422");
                int count=type==3?5:type==0?13:type==1?5:9;
                float r=Next(.029f,.058f)*(type==3?1.36f:type==1?.77f:1);
                int disc=m.Add(stalk+n*.009f,n,new(type==3?"32191b":type==2?"47375d":"ffb637"));
                for(int j=0;j<count;j++){
                    float t=(j+Next(-.056f,.056f))*Tau/count;
                    var d=u*Cos(t)+v*Sin(t);
                    var side=d.Cross(n)*(r*(type==3?.63f:type==1?.54f:.19f));
                    var tip=stalk+d*r+n*(type==3?Next(.016f,.038f):Next(.001f,.014f));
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
                    if(!margin&&outline&&(type==1||j%2==0))m.Horizon(disc,b+3,b+5);
                }
                if(margin){
                    // Closed outlines instead of isolated petals in the last LOD.
                    int Tip(int j)=>disc+5+6*(j*count/5);
                    for(int j=1;j<4;j++)m.Horizon(Tip(0),Tip(j),Tip(j+1));
                }
            }
        }else{
            int count=margin?6:10+form%4;
            for(int i=0;i<count;i++){
                float a=i*turn+Next(-.29f,.29f),phase=Next(0,.99f);
                var foot=Radial(a)*((margin?.044f:.096f)*Sqrt(i))-Up*(margin?.012f:.009f);
                var ink=new Color((i+form)%4==0?"97a750":form%2==0?"708f41":"628847");
                var hue=Tint(ink,Next(.74f,1.09f));
                float h=Next(.095f,.263f)*(i==1?1.32f:1);
                int blades=3+(i+form)%3;
                for(int j=0;j<blades;j++){
                    var dir=Radial(j*turn+a*.67f);
                    var p=foot+dir*.012f;
                    Blade(p,dir*Next(.035f,.101f),h*Next(.45f,1.14f),Next(.006f,.015f),hue,j<2,j==0,phase);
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
            // Ribwort grows as scattered basal rosettes between grass
            // clumps. The petiole, lamina and flower stems use one motion
            // phase and the same cut height as the neighbouring sward.
            if(!margin&&form is 1 or 3 or 5){
                var herbs=new Random(4073+form*811);
                float H()=>herbs.NextSingle();
                int plants=form==1?3:1;
                for(int p=0;p<plants;p++){
                    var centre=Radial(turn*p+.39f)*(.127f+.093f*H())-Up*.009f;
                    var green=new Color("376238").Lerp(new Color("709434"),H()*.82f);
                    float phase=H(),angle=H()*Tau;
                    for(int j=0;j<8;j++){
                        var d=Radial(j*turn+angle+.69f*H());
                        var side=d.Cross(Up);
                        float spread=.073f+H()*.103f;
                        float length=.067f+H()*.123f;
                        float w=.011f+H()*.018f;
                        float droop=j*.004f+H()*.03f;
                        var n=(Up*.83f-d*.41f).Normalized();
                        int root=m.Add(centre,n,Tint(green,.42f,phase));
                        for(int k=0;k<4;k++){
                            float t=.19f+.217f*k;
                            float width=w*(k switch{0=>.33f,1=>.87f,2=>1f,_=>.57f});
                            var mid=centre+d*(spread*t)+Up*(length*t+Sin(PI*t)*droop);
                            var edge=mid+Up*(width*.24f);
                            int v=m.Add(edge-side*width,(n+side*.317f).Normalized(),Tint(green,.61f+.47f*t,phase));
                            m.Add(mid,n,Tint(green,.764f+.55f*t,phase));
                            m.Add(edge+side*width,(n-side*.29f).Normalized(),Tint(green,.54f+.59f*t,phase));
                            if(k==0){m.Face(root,v,v+1);m.Face(root,v+1,v+2);}
                            else{m.Quad(v-3,v-2,v+1,v);m.Quad(v-2,v-1,v+2,v+1);}
                        }
                        int tip=m.Add(centre+d*spread+Up*length,n,Tint(green,1.08f,phase));
                        m.Face(tip-3,tip-2,tip);m.Face(tip-2,tip-1,tip);
                        if(j<5){
                            m.Far(root,root+7,root+9);
                            m.Far(root+7,tip,root+9);
                        }
                    }
                    if(form==3){
                        for(int i=0;i<3;i++){
                            var stalk=centre+Up*(.264f+.112f*H())+Radial(i*turn+angle)*.067f;
                            Stem(centre,stalk,.0021f,green,phase,true,false);
                            Stem(stalk-Up*.004f,stalk+Up*.051f,.008f,new("815c37"),phase,true,false);
                            Stem(stalk+Up*.009f,stalk+Up*.021f,.011f,new("ebd5a5"),phase,false,false);
                        }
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
