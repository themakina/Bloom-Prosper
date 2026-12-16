using Godot;
namespace Tal;

public static partial class Architecture
{
    sealed partial class Builder
    {
        // Retain the masonry, balconies and rails in the distance. Small iron
        // curls and individual mouldings have their own near-camera indices.
        void NearDetail(Coat coat,Action draw){
            int start=surfaces.TryGetValue(coat,out var sheet)?sheet.indices.Count:0;
            draw();
            var s=surfaces[coat];
            s.closeOnly.Add((start,s.indices.Count));
        }

        // Rebated stone jambs stand proud of the pane. Chamfers catch sunlight
        // while the actual opening, sill height and door clearance stay fixed.
        void Reveal(float x,float low,float w,float h,Color paint,bool arch){
            float top=low+h,mid=low+h*.5f;
            var limestone=chalk.Lerp(concrete,.39f);
            float a=w*.5f;
            foreach(int side in new[]{-1,1}){
                float j=x+side*(a+.088f);
                Box(j,mid,.078f,.105f,h+.161f,.155f,limestone,Coat.Mineral);
                float bevel=j-side*.0525f;
                Panel(Coat.Mineral,limestone,Z-X*side,new(bevel,low,.1555f),new(bevel+side*.031f,low,.193f),
                    new(bevel+side*.031f,top,.193f),new(bevel,top,.1555f));
                Box(j+side*.011f,mid,.171f,.065f,h+.063f,.043f,limestone,Coat.Mineral);
                Box(x+side*(a+.012f),mid,.125f,.046f,h+.071f,.04f,paint,Coat.Joinery);
            }
            Box(x,low-.081f,.127f,w+.358f,.075f,.274f,limestone,Coat.Mineral);
            Box(x,low-.132f,.081f,w+.243f,.043f,.17f,Tone(limestone,.73f),Coat.Mineral);
            Box(x,top+.033f,.081f,w+.28f,.092f,.17f,limestone,Coat.Mineral);
            Box(x,top-.22f*h,.14f,w,.042f,.041f,paint,Coat.Joinery);
            NearDetail(Coat.Mineral,()=>{
                Box(x,low-.044f,.15f,w+.394f,.019f,.289f,chalk,Coat.Mineral);
                Box(x,top+.09f,.105f,w+.343f,.038f,.241f,chalk,Coat.Mineral);
                if(!arch)return;
                // Nine individually bevelled voussoirs and a projecting key.
                for(int i=0;i<9;i++){
                    float a0=(i+.034f)/9f,a1=(i+.966f)/9f;
                    Vector3 Stone(float t,bool outer){
                        float along=t*2-1;
                        float peak=(1-along*along)*.123f;
                        return new(x+along*(a+(outer?.239f:.114f)),top+peak+(outer?i==4?.238f:.194f:.071f),
                            outer?i==4?.243f:.196f:.177f);
                    }
                    var p=Stone(a0,false);var q=Stone(a1,false);var r=Stone(a1,true);var s=Stone(a0,true);
                    var tone=i==4?chalk:Vary(limestone,.043f);
                    Panel(Coat.Mineral,tone,Z,p,q,r,s,.82f);
                    var back=new Vector3(1,1,0);
                    Panel(Coat.Mineral,tone,Y,s,r,r*back,s*back);
                    Panel(Coat.Mineral,tone,-Y,p,q,q*back,p*back);
                    Panel(Coat.Mineral,tone,-X,s,p,p*back,s*back);
                    Panel(Coat.Mineral,tone,X,r,q,q*back,r*back);
                }
            });
        }

        void Balcony(float x,Color flower){
            const int bays=12;
            const float floor=3.393f;
            var rail=new Color("242924");
            var edge=new Color("c2ac91");
            Vector3 Front(float t,float h){
                float pos=2*t-1;
                return new(x+pos*.838f,h,.513f+.193f*(1-pos*pos));
            }
            for(int i=0;i<bays;i++){
                var a=Front(i/(float)bays,floor);var b=Front((i+1f)/bays,floor);
                var rear=new Vector3(1,1,0);
                Panel(Coat.Mineral,edge,Y,a,b,b*rear,a*rear);
                Panel(Coat.Mineral,Tone(edge,.64f),-Y,a-Y*.103f,b-Y*.103f,b*rear-Y*.103f,a*rear-Y*.103f);
                Panel(Coat.Mineral,edge,Z,a,b,b-Y*.103f,a-Y*.103f);
                Beam(a-Y*.082f,b-Y*.082f,.043f,.043f,chalk,Coat.Mineral);
                foreach(float h in new[]{.078f,.698f,.811f})
                    Beam(a+Y*h,b+Y*h,h>.79f?.055f:.024f,.039f,rail,Coat.Iron);
            }
            for(int i=0;i<=bays;i++){
                var root=Front((float)i/bays,floor);
                Turn(root,root+Y*.817f,.016f,.013f,rail,Coat.Iron,5,false);
                if(i==0||i==bays){
                    var back=root-Z*root.Z;
                    int side=i==0?-1:1;
                    Panel(Coat.Mineral,edge,X*side,root,back,back-Y*.103f,root-Y*.103f);
                    foreach(float h in new[]{.078f,.698f,.811f})
                        Beam(root+Y*h,back+Y*h,.041f,.04f,rail,Coat.Iron);
                    for(int j=1;j<4;j++)Beam(root-Z*(j*.127f),root-Z*(j*.127f)+Y*.807f,.025f,.024f,rail,Coat.Iron);
                    Beam(back-Y*.38f-X*side*.17f,root-Y*.1f-X*side*.17f,.101f,.116f,edge,Coat.Mineral);
                }
            }
            NearDetail(Coat.Iron,()=>{
                for(int i=0;i<bays;i++){
                    float mid=(i+.5f)/bays;
                    foreach(int side in new[]{-1,1}){
                        var stem=Front(mid,floor+.378f);
                        var previous=stem;
                        for(int k=0;k<=9;k++){
                            float angle=k*.578f;
                            float radius=.07f-k*.0034f;
                            var p=Front(mid+side*Mathf.Sin(angle)*radius/1.676f,
                                stem.Y+side*(.161f-1.42f*radius*Mathf.Cos(angle)));
                            Beam(previous,p,.011f,.013f,rail,Coat.Iron);
                            previous=p;
                        }
                    }
                    var foot=Front((float)i/bays,floor+.35f);
                    Turn(foot,foot+Y*.064f,.028f,.021f,brass,Coat.Iron,6,false);
                }
            });
            float dx=x+MathF.Sign(x)*.443f;
            Box(dx,4.114f,.681f,.509f,.146f,.211f,new("724934"),Coat.Stoneware);
            Garland(dx,4.205f,.761f,.51f,.331f,flower);
        }

        void Awning(float x,Color colour){
            const int bands=15;
            var cloth=new Color("ae4233").Lerp(colour,.168f);
            float left=x-1.155f;
            Vector3 P(float s,float t)=>new(left+s*.154f,2.573f-.269f*t-.047f*Mathf.Sin(t*Mathf.Pi),.079f+t*.721f);
            for(int j=0;j<bands;j++){
                var stripe=j%4==0?new Color("e6c799"):Tone(cloth,j%2==0?.97f:1.034f);
                for(int step=0;step<5;step++){
                    float t=step*.2f;
                    Panel(Coat.Canvas,stripe,Y,P(j,t),P(j+1,t),P(j+1,t+.2f),P(j,t+.2f));
                }
                Vector3 Hem(float f){
                    float sag=.088f+.056f*Mathf.Sin(Mathf.Pi*f);
                    return P(j+f,1)-Y*sag+Z*.012f;
                }
                for(int k=0;k<6;k++){
                    float u=k/6f,v=(k+1)/6f;
                    Panel(Coat.Canvas,stripe,Z,P(j+u,1),P(j+v,1),Hem(v),Hem(u));
                    Beam(Hem(u),Hem(v),.008f,.009f,chalk,Coat.Canvas);
                }
            }
            foreach(int j in new[]{0,bands}){
                Beam(P(j,0),P(j,1),.027f,.032f,graphite,Coat.Iron);
                Beam(P(j,1),new(P(j,0).X,2.026f,.034f),.024f,.021f,graphite,Coat.Iron);
            }
            Turn(P(0,1),P(bands,1),.021f,.021f,brass,Coat.Iron,8);
            Turn(P(0,0),P(bands,0),.04f,.04f,iron,Coat.Iron,8);
        }

        // Climbing red and pale roses. Every petiole and blossom starts on
        // one of the woody leaders, which in turn stay fixed to the wall.
        void Climber(float x,float height,int sign,Color flower){
            var root=new Vector3(x,.023f,.126f);
            for(int vine=0;vine<3;vine++){
                int steps=12+vine*4;
                var prev=root;
                for(int i=1;i<=steps;i++){
                    float t=(float)i/steps;
                    float rise=t*height*(.73f+.12f*vine);
                    float bend=Mathf.Sin(7*t+vine*1.98f)*(.072f+.054f*t);
                    var stem=new Vector3(x+sign*(bend+.08f*t*(vine-1)),rise,.149f+.045f*Mathf.Sin(19*t+vine));
                    Beam(prev,stem,.014f,.014f,new("55442c"));
                    for(int j=-1;j<=1;j+=2){
                        var tip=stem+new Vector3(j*Rand(.053f,.106f),Rand(.006f,.095f),Rand(.041f,.107f));
                        var tint=Vary(new Color(i>steps-4?"708732":"405725"),.2f);
                        Lamina(stem,tip,Z+Y*.48f,.045f,tint,false);
                        Lamina(stem,tip+Y*Rand(-.116f,-.044f)+Z*.023f,Y+Z*.41f,.033f,tint,false);
                    }
                    if(i>4&&(i*7+vine*3)%8<2){
                        var bud=stem+new Vector3(bend*.51f,.046f,.151f);
                        Beam(stem,bud,.006f,.006f,new("43572b"));
                        var face=(Z+Y*.52f+X*(vine-1)*.86f).Normalized();
                        Coneflower(bud,face,Rand(.062f,.092f),flower,8,i);
                        Coneflower(bud+face*.014f,face,.046f,flower.Lerp(chalk,.23f),6,i+.81f);
                    }
                    prev=stem;
                }
            }
        }
    }
}
