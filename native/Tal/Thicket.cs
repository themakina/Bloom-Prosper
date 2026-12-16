using Godot;
using static System.MathF;
namespace Tal;

public partial class Landscape
{
    // Branch sprays in a repeating two-metre canopy patch. Soft coverage is
    // prefiltered once for the whole valley. R = lamina, G = hue, B = veins.
    static Texture2D? branchAtlas;
    static Texture2D Thicket()
    {
        if(branchAtlas!=null)return branchAtlas;
        const int size=512;
        var data=new byte[size*size*4];
        var random=new Random(634279);
        float Range(float a,float b)=>a+(b-a)*random.NextSingle();
        Vector2 Aim(float a)=>new(Cos(a),Sin(a));
        void Draw(Vector2 root,Vector2 along,float length,float width,float tint,bool stem)
        {
            var side=along.Orthogonal();
            var mid=root+along*(length*.5f);
            int span=(int)Ceiling(width+length*.5f);
            for(int z=-span;z<=span;z++)for(int x=-span;x<=span;x++){
                int u=(int)mid.X+x,v=(int)mid.Y+z;
                float px=u-root.X,pz=v-root.Y;
                float t=(along.X*px+along.Y*pz)/length;
                if(t<=0||t>=1)continue;
                float a=(side.X*px+side.Y*pz)/width;
                float rib=a-.13f*Sin(PI*t);
                float outline=stem?1:Sin(PI*t)*(.96f+.07f*Cos(31*t));
                if(Abs(rib)>outline)continue;
                int k=4*((u&511)+(v&511)*size);
                data[k]=data[k+3]=255;
                data[k+1]=(byte)(255*Math.Clamp(tint+t*.2f-.12f*Abs(rib),.05f,1));
                data[k+2]=(byte)(Abs(rib)<.095f?229:rib<0?79:142);
            }
        }
        for(int j=0;j<197;j++){
            var root=new Vector2(random.Next(size),random.Next(size));
            float a=Range(-PI,PI);
            var dir=Aim(a);
            float length=Range(29,57);
            Draw(root,dir,length,1.05f,.23f,true);
            float hue=Range(.34f,.83f);
            for(int i=0;i<7;i++){
                float b=i==6?a:a+(i%2==0?1:-1)*Range(.54f,1.29f);
                var leaf=root+dir*(length*(.133f+.143f*i));
                Draw(leaf,Aim(b),Range(16,29),Range(5.5f,9.5f),hue,false);
            }
        }
        using var image=Image.CreateFromData(size,size,false,Image.Format.Rgba8,data);
        image.GenerateMipmaps();
        return branchAtlas=ImageTexture.CreateFromImage(image);
    }
}
