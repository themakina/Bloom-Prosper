using Godot;
namespace Tal;

public static partial class Architecture
{
    const float CoopEave=1.87f,CoopRise=.647f,CoopSpan=5.606f,CoopRidge=-1.527f;
    internal static Vector3 CoopPerch(float x){
        float cap=(.5f+x/CoopSpan)*MathF.Ceiling(CoopSpan/CapLength);
        return new(x,CoopEave+CoopRise+CapLift+Mathf.Lerp(CapStart,CapEnd,cap-MathF.Floor(cap)),CoopRidge);
    }

    sealed partial class Builder
    {
        // Form a continuous bed of mortar, then lay the top courses up to the
        // existing furniture contact plane. All bevels use the same stone set.
        void PatioFlags(){
            Box(0,.048f,0,3.958f,.012f,2.947f,new("574e44"),Coat.Mineral);
            const int rows=7,cols=8;
            const float dx=3.958f/cols,dz=2.947f/rows;
            Span<Vector3> face=stackalloc Vector3[4];
            for(int j=0;j<rows;j++){
                float shift=(j%2)*.5f;
                for(int i=0;i<cols+shift;i++){
                    float a=Math.Max(0,i-shift),b=Math.Min(cols,i-shift+1);
                    var centre=X*((a+b-cols)*dx*.5f)+Z*((2*j+1-rows)*dz*.5f);
                    float w=(b-a)*dx*.5f-.0038f,d=dz*.5f-.0039f;
                    var colour=Vary(new("a89883"),.147f);
                    Span<Vector3> corners=[-X*w-Z*d,X*w-Z*d,X*w+Z*d,-X*w+Z*d];
                    for(int n=0;n<4;n++){
                        var p=corners[n];
                        face[n]=centre+p+Y*.076f-p.Normalized()*Rand(.006f,.012f);
                    }
                    Panel(Coat.Flagstone,colour,Y,face[0],face[1],face[2],face[3]);
                    for(int n=0;n<4;n++){
                        int k=(n+1)&3;
                        var edge=centre+corners[n];var next=centre+corners[k];
                        var outward=(corners[n]+corners[k]).Normalized();
                        Panel(Coat.Flagstone,colour,outward+Y,edge+Y*.067f,next+Y*.067f,face[k],face[n],.76f);
                        Panel(Coat.Flagstone,Tone(colour,.51f),outward,edge+Y*.053f,next+Y*.053f,
                            next+Y*.067f,edge+Y*.067f);
                    }
                }
            }
        }

        // Stems, folded sepals and leaves grow from a real pot on the terrace.
        // Leave the chair envelope and the entrance free in all four rotations.
        void Hortensia(Vector3 foot,int season,bool lilac){
            Crock(foot,.247f,.363f,lilac?new("976452"):new("b49978"));
            var root=foot+Y*.323f;
            for(int i=0;i<7;i++){
                float angle=i*2.39996f+foot.X;
                var dir=X*Mathf.Cos(angle)+Z*Mathf.Sin(angle);
                var tip=root+Y*(i==0?.544f:Rand(.315f,.469f))+dir*(i==0?.019f:.165f);
                var stem=root.Lerp(tip,.64f)-dir*.033f;
                Beam(root,stem,.014f,.012f,new("636132"));
                Beam(stem,tip,.01f,.009f,new("586833"));
                if(season!=3)for(int j=0;j<6;j++){
                    var bud=j>=4?stem.Lerp(tip,.16f):root.Lerp(stem,.54f+.14f*(j/2));
                    var side=dir.Rotated(Y,(j%2==0?1:-1)*(.59f+.23f*j));
                    var end=bud+side*Rand(.121f,.164f)+Y*Rand(-.084f,.087f);
                    Lamina(bud,end,Y+dir*.43f,.059f,Vary(season==2?new("9c763b"):new("497337"),.26f),false);
                }
                if(season==3||season==0&&i%2==0)continue;
                Color petal=season==2?new("c2916c"):lilac?new("9982da"):new("e6adcb");
                for(int j=0;j<16;j++){
                    float a=j*2.39996f;
                    float h=1-(j+.48f)/16;
                    var outward=(X*Mathf.Cos(a)+Z*Mathf.Sin(a))*Mathf.Sqrt(1-h*h)+Y*h;
                    var bud=tip+outward*Rand(.068f,.093f);
                    Beam(tip,bud,.006f,.006f,new("789047"),Coat.Lime);
                    var u=outward.Cross(Z).Normalized();
                    var v=outward.Cross(u);
                    var tint=Vary(petal.Lerp(chalk,Rand(.04f,.47f)),.113f);
                    for(int n=0;n<4;n++){
                        float phi=a+n*Mathf.Pi*.5f;
                        Lamina(bud,bud+(u*Mathf.Cos(phi)+v*Mathf.Sin(phi)+outward*.27f)*.037f,
                            outward,.022f,tint,true);
                    }
                }
            }
        }

        // Empty pail fixed to the run floor beside the wall. It stays clear
        // of the laying nest, troughs, ramp and the two rows used by the birds.
        void ZincPail(Vector3 foot){
            Color tin=new("929796");
            Wheel(foot,tin,Coat.Iron,28,(0,.012f),(.117f,.012f),(.117f,0),(.125f,0),
                (.127f,.015f),(.124f,.02f),(.151f,.269f),(.158f,.272f),(.161f,.28f),
                (.157f,.286f),(.149f,.286f),(.145f,.278f),(.117f,.03f),(.112f,.021f),(0,.021f));
            foreach(float y in new[]{.078f,.199f}){
                float r=.125f+.107f*y;
                Wheel(foot,zinc,Coat.Iron,28,(r,y-.006f),(r+.004f,y),(r+.001f,y+.005f));
            }
            var pivot=foot+Y*.234f;
            foreach(int s in new[]{-1,1})Turn(pivot+X*(s*.14f),pivot+X*(s*.162f),.021f,.017f,iron);
            Vector3 prev=pivot+X*.158f;
            for(int j=1;j<=16;j++){
                float a=j*Mathf.Pi/16;
                var next=pivot+(X*Mathf.Cos(a)+(Y*.633f+Z*.774f)*Mathf.Sin(a))*.158f;
                bool grip=j is >=7 and <=10;
                Turn(prev,next,grip?.013f:.004f,grip?.013f:.004f,grip?oak:zinc,grip?Coat.Timber:Coat.Iron,7,false);
                prev=next;
            }
        }

        void Weatherboards(float half,Color red){
            for(int j=0;j<10;j++){
                float y=.235f+.163f*j;
                var a=new Vector3(-half,y,.058f);
                var b=new Vector3(half,y,.058f);
                var lift=Y*.165f-Z*.025f;
                Panel(Coat.Siding,Vary(red,.13f),Z,a,b,b+lift,a+lift,.79f);
                Panel(Coat.Timber,old,-Y,a-Z*.028f,b-Z*.028f,b,a);
                if(j is 0 or 9)continue;
                foreach(float x in new[]{-2.27f,-.87f,.87f,2.27f}){
                    var pin=new Vector3(x,y+.045f,.05f);
                    Turn(pin,pin+Z*.007f,.009f,.006f,iron,Coat.Iron,6);
                }
            }
        }
    }
}
