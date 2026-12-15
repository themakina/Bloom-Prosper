using Godot;
namespace Tal;

public static partial class Architecture
{
    sealed partial class Builder
    {
        public void NurseryRoof(MarketHall hall)
        {
            // Two roof bays over the living stock, open sides and a clear
            // central aisle. The frame is cut away with the main shop roof.
            for(int i=0;i<2;i++){
                float x=48.96f+i*8;
                float z=-26.51f;
                for(int j=-1;j<=1;j+=2){
                    var ridge=new Vector3(x,4.49f,z);
                    var gutter=new Vector3(x+3.49f*j,3.34f,z);
                    var slope=gutter-ridge;
                    Prism(ridge.Lerp(gutter,.5f),slope*.5f,slope.Cross(Z).Normalized()*.022f,Z*14.92f,new("9bbeb0"),Coat.Glass);
                    Box(gutter.X,3.33f,z,.139f,.136f,29.96f,iron,Coat.Iron);
                    for(int k=0;k<=10;k++){
                        var at=Z*(14.91f-k*2.981f);
                        Beam(ridge+at,gutter+at,.103f,.089f,silver,Coat.Iron);
                        if(k%2!=0)continue;
                        Box(gutter.X,1.674f,z+at.Z,.113f,3.35f,.114f,fir,Coat.Iron);
                        Beam(gutter+at-Y*.57f,gutter+at-X*j*.773f+Y*.239f,.069f,.07f,iron,Coat.Iron);
                    }
                }
                Box(x,4.5f,z,.151f,.108f,29.99f,fir,Coat.Iron);
                for(int k=0;k<=5;k++){
                    float at=-11.6f-k*5.96f;
                    Box(x,3.35f,at,6.97f,.093f,.093f,graphite,Coat.Iron);
                    Box(x,3.88f,at,.079f,1.11f,.079f,silver,Coat.Iron);
                    Box(x,3.23f,at,2.88f,.063f,.144f,paper,Coat.Iron);
                }
            }
            if(hall.LimitZ< -44)
                for(int z=-45;z>=hall.LimitZ;z-=3)
                    Box(52.46f,.034f,z+.04f,17.32f,.023f,.058f,paper,Coat.Mineral);
        }

        void Deliveries(ConstructionQuote plan,float w,float d)
        {
            int stack=0;
            foreach(var part in plan.Parts.Where(x=>x.Staged>0)){
                int column=stack%3,row=stack++/3;
                float x=(column-1)*Math.Min(.68f,w*.49f),z=(row-.48f)*.782f;
                if(Math.Abs(z)>.9f*d)break;
                for(int slat=-2;slat<=2;slat++)Box(x,.19f,z+slat*.141f,.541f,.048f,.112f,Vary(timber));
                for(int j=-1;j<=1;j+=2)Box(x+.19f*j,.149f,z,.074f,.049f,.684f,oak);
                int count=Math.Min(8,part.Staged);
                for(int k=0;k<count;k++){
                    float y=.255f+k/2*.091f;
                    float at=x+(k%2-.5f)*.249f;
                    switch(part.Key){
                        case "stoff.holz":
                            for(int j=-1;j<=1;j+=2)Box(at,y+j*.021f,z,.235f,.039f,.654f,Vary(oak));
                            break;
                        case "stoff.stahl":
                            Box(at,y,z,.035f,.079f,.64f,iron,Coat.Iron);
                            for(int j=-1;j<=1;j+=2)Box(at,y+.035f*j,z,.179f,.014f,.64f,silver,Coat.Iron);
                            break;
                        case "stoff.stein":
                            for(int j=-1;j<=1;j+=2)Box(at,y,z+.157f*j,.228f,.084f,.304f,Vary(concrete),Coat.Mineral);
                            break;
                        default:
                            Box(at,y,z,.224f,.086f,.621f,graphite,Coat.Iron);
                            Box(at,y+.045f,z,.212f,.013f,.188f,saffron,Coat.Linen);
                            break;
                    }
                }
            }
            // Sawhorse and mallet tucked inside the marked building plot.
            float a=w*.59f,b=d*.69f;
            foreach(int j in new[]{-1,1})foreach(int k in new[]{-1,1})
                Beam(new(a+j*.241f,.118f,b+k*.167f),new(a+j*.233f,.571f,b),.052f,.052f,timber);
            Box(a,.59f,b,.773f,.071f,.137f,oak);
            Box(a,.654f,b,.384f,.036f,.034f,saffron);
            Box(a+.168f,.667f,b,.071f,.092f,.147f,iron,Coat.Iron);
        }
    }
}
