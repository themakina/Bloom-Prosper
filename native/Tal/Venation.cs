using Godot;
using static System.MathF;

namespace Tal;

// Four laminae in one mipmapped data texture. The axes follow the parametric
// blade, not its world position, so even the finest veins bend with the shoot.
internal static class Venation
{
    const int Width=256,Height=512;
    static ImageTexture? common;
    public static ImageTexture Atlas()
    {
        if(common!=null)return common;
        var pixels=new byte[Width*Height*16];
        for(int i=0;i<4;i++)Draw(pixels,i);
        using var image=Image.CreateFromData(2*Width,2*Height,false,Image.Format.Rgba8,pixels);
        image.GenerateMipmaps();
        return common=ImageTexture.CreateFromImage(image);
    }
    static void Draw(byte[] data,int index)
    {
        var random=new Random(9343+233*index);
        float Range(float a,float b)=>a+(b-a)*random.NextSingle();
        var sap=new float[Width*Height];
        var relief=new float[Width*Height];
        // Stamp a tapering, subpixel-filtered rib with a shallow trough to each
        // side. Branch endpoints belong to the parent rib on both banks.
        void Rib(Vector2 p,float r,float strength)
        {
            int n=(int)(r*2)+2;
            for(int j=Math.Max(0,(int)p.Y-n);j<=MinI((int)p.Y+n,Height);j++)
            for(int i=Math.Max(0,(int)p.X-n);i<=MinI((int)p.X+n,Width);i++){
                float x=i-p.X,y=j-p.Y;
                float q=(x*x+y*y)/(r*r+.35f);
                int k=j*Width+i;
                float core=Max(0,1-q*.61f);
                sap[k]=Max(sap[k],strength*core);
                relief[k]=Max(relief[k],strength*(core*.54f+Max(0,1-q*.19f)*.46f));
            }
        }
        static int MinI(int n,int span)=>Math.Min(span-1,n);
        float phase=index*1.63f;
        Vector2 Mid(float t)=>new(127.5f+Sin(t*12+phase)*1.7f,t*(Height-1));
        for(int j=0;j<Height;j++){
            float t=j/(Height-1f);
            Rib(Mid(t),4.3f-3.52f*t,1-.28f*t);
        }
        // Secondary arcs curl towards the tip. Intercostal veins bridge
        // adjacent arcs with short, irregular bifurcations.
        int pairs=7+index;
        for(int sign=-1;sign<=1;sign+=2){
            var bows=new Vector2[pairs+1,129];
            for(int row=0;row<=pairs;row++){
                float baseT=(row+Range(.04f,.46f))/(pairs+.68f);
                float rise=Range(.18f,.31f)*(1-.68f*baseT);
                float bend=Range(.22f,.51f);
                for(int i=0;i<=128;i++){
                    float u=i/128f;
                    var pt=Mid(baseT)+new Vector2(i*sign,Height*rise*u*(1-bend+bend*u)+1.4f*Sin(.13f*i+row)*u);
                    bows[row,i]=pt;
                    Rib(pt,1.77f-.98f*u,.81f-.39f*u);
                }
                if(row==0)continue;
                for(int i=random.Next(4,17);i<=128;i+=random.Next(9,24)){
                    var a=bows[row-1,i];
                    var b=bows[row,Math.Clamp(i+random.Next(-17,9),0,128)];
                    float deflect=Range(-5,5);
                    for(int j=0;j<=60;j++){
                        float v=j/60f;
                        var p=a.Lerp(b,v)+Vector2.Right*(deflect*Sin(v*PI)+Sin(v*9));
                        Rib(p,.54f,.34f);
                        if(j is 13 or 31 or 48){
                            var axis=new Vector2(Range(9,19),Range(-9,12));
                            for(int l=1;l<20;l++)Rib(p+axis*(l*.05f),.27f,.14f);
                        }
                    }
                }
            }
        }
        static byte Pack(float v)=>(byte)Math.Clamp(v*255+.5f,0,255);
        for(int j=0;j<Height;j++)for(int i=0;i<Width;i++){
            int k=j*Width+i;
            int dest=4*(i+(index%2)*Width+(j+index/2*Height)*Width*2);
            float dx=relief[k+(i>0?-1:0)]-relief[k+(i<Width-1?1:0)];
            float dy=relief[k-(j>0?Width:0)]-relief[k+(j<Height-1?Width:0)];
            data[dest]=Pack(sap[k]);
            data[dest+1]=Pack(.5f+dx*.53f);
            data[dest+2]=Pack(.5f+dy*.53f);
            data[dest+3]=Pack(.5f+.18f*Sin(.087f*i+phase+.3f*Sin(.216f*j))*Cos(.105f*j-.023f*i)+
                .095f*Sin(.27f*i+.31f*j)+Range(-.21f,.21f));
        }
    }
}
