using Godot;
using V=Godot.Vector3;
using static System.MathF;
namespace Tal;

public static partial class Crops
{
    sealed partial class Geometry
    {
        readonly List<Vector2> bladeCoordinates=[],surfaceType=[];
        float flexibility;
        string habit="";
        const int Pod=3;

        // Store the vector from the stalk to every part of the fruit, including
        // its calyx and achenes. Integer organ codes leave ±0.35 m in UV2.x.
        void LinkFruit(int initial,V stalk)
        {
            for(int i=initial;i<positions.Count;i++){
                var delta=positions[i]-stalk;
                var kind=surfaceType[i].X==2?2:5;
                bladeCoordinates[i]=new(delta.X,delta.Z);
                surfaceType[i]=new(kind+delta.Y,surfaceType[i].Y);
            }
        }

        // Specimen-specific edge profile, with a second midrib-to-edge interval
        // in close-up. The distance index buffer preserves the leaf outline.
        void Leaf(V basePoint,V d,float reach,float width,float height,float arch,float curl,
                  Color color,float ruffle=.09f,int segments=6)
        {
            V side=new(-d.Z,0,d.X);
            float tilt=Rand(-.28f,.28f),edge=Rand(-1,1);
            float tipTwist=Rand(-.28f,.28f);
            float asymmetry=Rand(-.08f,.08f);
            float weight=Rand(.92f,1.08f);
            bool brassica=habit is "kale" or "kohlrabi" or "radish";
            bool lobed=habit is "zucchini" or "pumpkin";
            bool folded=habit is "lettuce" or "chard" or "kale";
            // A maturing compound leaf must not gain a different edge pattern
            // when its blade crosses the size threshold. Keep the LOD indices.
            bool compound=segments>=8&&habit is "tomato" or "berry" or "pea" or "bean";
            bool tiny=!compound&&!(habit is "lettuce" or "radish"&&segments>=8)&&(reach<.078f||width<.022f);
            bool heart=habit=="lettuce"&&segments>=8;
            bool fan=habit=="pumpkin"&&segments>=8;
            bool rosette=habit=="radish"&&segments>=8;
            int steps=tiny?2:heart||fan||rosette?6:4;
            int stride=steps+1;
            if(!tiny&&(ruffle>.17f||lobed))segments=Math.Max(segments,10);
            if(heart)segments=segments>=16?32:20;
            int start=positions.Count;
            for(int i=0;i<=segments;i++){
                float t=i/(float)segments;
                if(heart||rosette)t=t*.36f+.32f*(1-Cos(PI*t));
                float shape=Pow(Max(0,Sin(PI*t)),folded?.57f:lobed?.64f:.77f);
                if(brassica)shape*=.46f+.9f*t;
                if(lobed)shape*=1.24f-.61f*t;
                if(heart)shape=(.63f+.86f*t)*Pow(shape,.72f);
                if(habit=="pumpkin"&&segments>=8)shape*=1-.19f*Cos(6*PI*t);
                if(habit=="sunflower")shape*=1.33f-.79f*t;
                // Preserve paired cotyledons. Only the true leaves carry the
                // lobes of radishes and tomatoes or the broad, toothed berry fan.
                if(segments>=8){
                    if(habit=="bean")shape*=1.38f-.89f*t;
                    if(habit=="pea")shape=Pow(shape,.8f)*(.87f+.22f*t);
                    if(habit=="berry")shape=Pow(shape,.72f)*(.66f+.72f*t);
                    if(habit=="tomato")shape*=(1.28f-.64f*t)*(.82f-.18f*Cos(6*PI*t));
                    if(habit=="radish"){
                        float lobes=.62f-.33f*Cos(10*PI*t+.52f*edge);
                        float terminal=Math.Clamp((t-.4f)*5,0,1);
                        float end=(.74f+.46f*t)*Pow(Max(0,Sin(PI*t)),.38f);
                        shape=shape*lobes*(1-terminal)+end*terminal;
                    }
                }
                float span=width*((heart||rosette?.006f:.024f)+shape);
                var along=(d*reach+Up*(height+arch*(4-8*t))).Normalized();
                var top=side.Cross(along).Normalized();
                var mid=basePoint+d*(t*reach)+Up*(height*t+arch*4*t*(1-t))
                    +side*(asymmetry*width*Sin(t*PI))+top*(.012f*width*Sin(t*Tau+edge));
                if(heart){
                    // Use the derivative of the curled midrib as the frame for the
                    // lamina. On an inrolled wrapper the tip faces back into the head.
                    float extent=reach*t+width*curl*(.861f*Sin(t*PI)-.224f*t*t*t);
                    float raise=height*t+arch*3.13f*t*(1-t);
                    float run=reach+width*curl*(.861f*PI*Cos(t*PI)-.672f*t*t);
                    float lift=height+arch*3.13f*(1-2*t);
                    mid=basePoint+d*extent+Up*raise+side*(width*.173f*edge*t*t);
                    along=(d*run+Up*lift).Normalized();
                    top=side.Cross(along).Normalized();
                }
                var rib=Tint(color,weight*(.67f+.44f*t));
                for(int j=0;j<=steps;j++){
                    float k=2f*j/steps-1;
                    float signed=Sign(k);
                    float wing=Abs(k);
                    float flutter=.77f*Sin((folded?31:21)*t+k*1.1f+edge)+.23f*Sin(47*t+5*edge-2.8f*k);
                    float teeth=lobed?.22f*Cos(6*PI*t+signed*.6f):0;
                    if(rosette)teeth=(.087f-.061f*t)*Sin(10*PI*t+signed*1.28f);
                    if(habit=="berry"&&segments>=8)teeth=i%2==0?-.12f:.08f;
                    float reachSide=k*span*(1+wing*(teeth+ruffle*(.48f*flutter-.22f))+asymmetry*signed);
                    float twist=tilt+t*tipTwist+edge*.11f*Sin(4*t);
                    float curve=k*(twist+k*curl)+wing*wing*ruffle*flutter*(folded?.86f:.58f);
                    if(heart)curve=k*twist*.51f+wing*wing*(.204f+.29f*curl+.148f*flutter);
                    float bump=wing==0?.038f:wing<1?-.021f:0;
                    var p=mid+side*reachSide+top*(span*(curve+bump));
                    if(heart){
                        float crinkle=Sin(14.3f*t+edge+6*k)*Cos(8.7f*t-k*5+tilt);
                        float ridge=Pow(wing,2)*Sin(37*t+2.35f*edge+k*3);
                        p+=top*span*(.088f*ridge+.144f*crinkle*wing-.11f*wing*wing*wing*wing);
                        p-=along*(span*(.137f+.153f*curl)*wing*wing);
                        p+=along*span*wing*wing*(.056f*ridge+.031f*crinkle);
                    }
                    if(!tiny&&!heart){
                        // Side veins terminate in raised ridges separating the lobes.
                        float lateral=Sin((t-.155f*wing+.032f*edge)*PI*(rosette?12:9));
                        float mouth=wing*(1-.72f*wing);
                        p+=top*span*((.143f*lateral+.079f*Sin(t*47+5*k+edge))*mouth);
                        if(rosette)p-=along*span*wing*wing*(.19f+.11f*Sin(11*PI*t+edge));
                    }
                    if(fan){
                        float split=.41f*Pow(wing,2)*Cos(PI*4*t+edge*.14f);
                        p+=d*span*(split-.36f*wing*wing);
                        p+=top*span*(.078f*Cos(13*k+edge)*Sin(t*PI));
                    }
                    var n=(top-side*(twist+k*curl*1.68f+wing*ruffle*flutter)).Normalized();
                    var c=wing==0?rib.Lerp(new("eadc92"),.11f):Tint(rib,.989f+k*.047f+.031f*flutter);
                    if(heart){
                        float marrow=(1-t)*MathF.Max(0,1-2.7f*wing);
                        c=c.Lerp(new Color("ecf2b1"),marrow*.55f);
                    }
                    if(fan){
                        float silver=Sin(6.7f*k+t*5+edge)*Cos(9*t-2*k);
                        c=c.Lerp(new Color("a6c58e"),.37f*Max(silver,0));
                    }
                    Add(p,n,c,new(k,t),1);
                }
                if(i==0)continue;
                int a=start+i*stride;
                for(int j=0;j<steps;j++)Quad(a+j,a+j+1,a+j+1-stride,a+j-stride,true,false);
                if(i%2==0||i==segments){
                    int last=a-stride*(i%2==0?2:1);
                    if(heart||fan||rosette){
                        Quad(a,a+steps/2,last+steps/2,last,false,true);
                        Quad(a+steps/2,a+steps,last+steps,last+steps/2,false,true);
                    }else Quad(a,a+steps,last+steps,last,false,true);
                }
            }
            int panel=habit is "tomato" or "berry" or "radish" or "kale" or "mint"?2:0;
            blades.Add((start,positions.Count,panel+(tilt<0?1:0)));
            if(!tiny){
                for(int row=1;row<segments;row++)for(int col=0;col<=steps;col++){
                    int i=start+row*stride+col;
                    var tangent=positions[i+stride]-positions[i-stride];
                    var span=positions[i+(col==steps?0:1)]-positions[i-(col==0?0:1)];
                    var face=span.Cross(tangent).Normalized();
                    if(face.Dot(normals[i])<0)face=-face;
                    normals[i]=normals[i].Lerp(face,.74f).Normalized();
                }
            }
        }

        // Separate paired cotyledons, the first whorl and the narrow arch of an allium.
        void Seedling(V p,float angle,string key)
        {
            var top=p+Up*Rand(.081f,.106f);
            var (reach,width,green)=key switch{
                "carrot"=>(.048f,.006f,new Color("78a439")),
                "lavender"=>(.039f,.013f,new Color("80a585")),
                "sunflower" or "pumpkin" or "zucchini"=>(.099f,.05f,new Color("729c36")),
                "pea" or "bean"=>(.068f,.037f,new Color("82af3d")),
                "tomato"=>(.072f,.017f,new Color("6b9431")),
                "beet" or "chard"=>(.058f,.016f,new Color("76843f")),
                _=>(.055f,.029f,new Color("8cb741"))
            };
            Color stem=key is "beet" or "chard"?new("b3435f"):new("72982c");
            if(key=="chive"){
                for(int j=0;j<4;j++){
                    var elbow=p+Up*Rand(.12f,.18f)+Dir(angle+j)*.021f;
                    Stalk(p,elbow,.0037f,.0028f,green);
                    Stalk(elbow,elbow+Dir(angle+j)*.018f-Up*.026f,.0027f,.0009f,green);
                }
                return;
            }
            Stalk(p,top,.0052f,.0033f,stem);
            for(int k=0;k<2;k++)Leaf(top,Dir(angle+k*PI),reach,width,Rand(.011f,.027f),.018f,.17f,green,.027f,4);
            var bud=top+Up*.018f;
            Stalk(top,bud,.003f,.0021f,stem);
            for(int i=0;i<2;i++){
                var d=Dir(angle+1.57f+PI*i);
                if(key=="carrot"){
                    for(int f=-1;f<=1;f++)Blade(bud,Up*.08f+d*.031f+d.Cross(Up)*(.014f*f),.005f,green);
                }else Leaf(bud,d,reach*.67f,width*.79f,i==0?.072f:.049f,.016f,-.21f,Tint(green,1.07f),.11f,4);
            }
        }
    }
}
