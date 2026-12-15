using Godot;
namespace Tal;

public static partial class Architecture
{
    sealed partial class Builder
    {
        // One weather skin, one drainage line and one structural shell for all bays.
        // Doors follow the local X axis. The first bay serves as the delivery point.
        public void Storage(int bays,int rows)
        {
            float w=bays*4-.68f,d=rows*3-.72f,half=w*.5f,end=d*.5f;
            float slope=.09f,level=2.69f+slope*end;
            var cedar=new Color("ba8759");
            Box(0,1.3f,0,w,2.6f,d,shadow);
            Box(0,.154f,0,w+.089f,.308f,d+.098f,concrete,Coat.Mineral);
            for(int i=0;i<4;i++){
                bool wide=i%2==0;
                float length=wide?w:d;
                Face(wide?0:i==1?half:-half,wide?i==0?end:-end:0,i);
                int divisions=(int)Math.Ceiling(length/.165f);
                for(int j=0;j<divisions;j++){
                    float offset=((j+.5f)/divisions-.5f)*length;
                    float z=wide?i==0?end:-end:i==1?-offset:offset;
                    float top=level+slope*z-.053f;
                    Box(offset,(top+.273f)*.5f,.024f,length/divisions-.008f,top-.273f,.074f,Vary(cedar,.122f));
                }
                for(int side=-1;side<=1;side+=2)
                    Box(side*(length*.5f-.028f),1.405f,.064f,.105f,2.51f,.076f,graphite,Coat.Iron);
                if(!wide){
                    for(int t=0;t<rows;t++)Glazing((t-(rows-1)*.5f)*3,1.5f,1.49f,.65f,3,.109f);
                }else if(i==2){
                    for(int t=0;t<bays;t++)Glazing((t-(bays-1)*.5f)*4,1.81f,2.07f,.42f,4,.104f);
                }
            }
            for(int i=0;i<bays;i++){
                Face((i-(bays-1)*.5f)*4,end);
                Shed();
                if(i==0){
                    Box(-1.442f,1.25f,.113f,.168f,.32f,.077f,graphite,Coat.Iron);
                    Box(-1.442f,1.309f,.158f,.081f,.084f,.018f,brass,Coat.Iron);
                    Box(0,2.564f,.153f,1.227f,.081f,.183f,iron,Coat.Iron);
                    Box(0,2.524f,.18f,1.176f,.039f,.145f,chalk,Coat.Pane);
                }
            }
            Face();
            StandingSeam(w+.46f,d+.478f,level,slope,new("50616a"));
        }
    }
}
