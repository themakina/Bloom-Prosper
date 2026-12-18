using Godot;  // ↳ Importiert Godot
using static System.MathF;  // ↳ Importiert System.MathF
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Landscape  // ↳ Definiert die Klasse Landscape
{  // ↳ Beginn von Landscape
    // Branch sprays in a repeating two-metre canopy patch. Soft coverage is
    // prefiltered once for the whole valley. R = lamina, G = hue, B = veins.
    static Texture2D? branchAtlas;  // ↳ Legt branchAtlas vom Typ Texture2D? an
    static Texture2D Thicket()  // ↳ Definiert Thicket mit Rückgabetyp Texture2D
    {  // ↳ Beginn von Thicket
        if(branchAtlas!=null)return branchAtlas;  // ↳ Liefert branchAtlas, falls branchAtlas!=null
        const int size=512;  // ↳ Initialisiert size mit 512
        var data=new byte[size*size*4];  // ↳ Initialisiert data mit new byte[size*size*4]
        var random=new Random(634279);  // ↳ Initialisiert random mit ein neues Objekt vom Typ Random
        float Range(float a,float b)=>a+(b-a)*random.NextSingle();  // ↳ Definiert die lokale Funktion Range
        Vector2 Aim(float a)=>new(Cos(a),Sin(a));  // ↳ Definiert die lokale Funktion Aim
        void Draw(Vector2 root,Vector2 along,float length,float width,float tint,bool stem)  // ↳ Definiert die lokale Funktion Draw
        {  // ↳ Beginn von Draw
            var side=along.Orthogonal();  // ↳ Initialisiert side mit along.Orthogonal()
            var mid=root+along*(length*.5f);  // ↳ Initialisiert mid mit root+along*(length*.5f)
            int span=(int)Ceiling(width+length*.5f);  // ↳ Initialisiert span mit (int)Ceiling(width+length*.5f)
            for(int z=-span;z<=span;z++)for(int x=-span;x<=span;x++){  // ↳ Wiederholt den Schritt, solange z<=span
                int u=(int)mid.X+x,v=(int)mid.Y+z;  // ↳ Legt u, v vom Typ int an
                float px=u-root.X,pz=v-root.Y;  // ↳ Legt px, pz vom Typ float an
                float t=(along.X*px+along.Y*pz)/length;  // ↳ Initialisiert t mit (along.X*px+along.Y*pz)/length
                if(t<=0||t>=1)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls t<=0||t>=1
                float a=(side.X*px+side.Y*pz)/width;  // ↳ Initialisiert a mit (side.X*px+side.Y*pz)/width
                float rib=a-.13f*Sin(PI*t);  // ↳ Initialisiert rib mit a-.13f*Sin(PI*t)
                float outline=stem?1:Sin(PI*t)*(.96f+.07f*Cos(31*t));  // ↳ Initialisiert outline mit je nach stem entweder 1 oder Sin(PI*t)*(.96f+…
                if(Abs(rib)>outline)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls Abs(rib)>outline
                int k=4*((u&511)+(v&511)*size);  // ↳ Initialisiert k mit 4*((u&511)+(v&511)*size)
                data[k]=data[k+3]=255;  // ↳ Setzt data[k] auf data[k+3]=255
                data[k+1]=(byte)(255*Math.Clamp(tint+t*.2f-.12f*Abs(rib),.05f,1));  // ↳ Setzt data[k+1] auf (byte)(255*Math.Clamp(tint+t*.2f-.12f*Abs…
                data[k+2]=(byte)(Abs(rib)<.095f?229:rib<0?79:142);  // ↳ Setzt data[k+2] auf (byte)(Abs(rib)<.095f?229:rib<0?79:142)
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Draw
        for(int j=0;j<197;j++){  // ↳ Wiederholt den Schritt, solange j<197
            var root=new Vector2(random.Next(size),random.Next(size));  // ↳ Initialisiert root mit ein neues Objekt vom Typ Vector2
            float a=Range(-PI,PI);  // ↳ Initialisiert a mit Range(-PI,PI)
            var dir=Aim(a);  // ↳ Initialisiert dir mit Aim(a)
            float length=Range(29,57);  // ↳ Initialisiert length mit Range(29,57)
            Draw(root,dir,length,1.05f,.23f,true);  // ↳ Ruft Draw auf
            float hue=Range(.34f,.83f);  // ↳ Initialisiert hue mit Range(.34f,.83f)
            for(int i=0;i<7;i++){  // ↳ Wiederholt den Schritt, solange i<7
                float b=i==6?a:a+(i%2==0?1:-1)*Range(.54f,1.29f);  // ↳ Initialisiert b mit je nach i==6 entweder a oder a+(i%2==0?1:-1…
                var leaf=root+dir*(length*(.133f+.143f*i));  // ↳ Initialisiert leaf mit root+dir*(length*(.133f+.143f*i))
                Draw(leaf,Aim(b),Range(16,29),Range(5.5f,9.5f),hue,false);  // ↳ Ruft Draw auf
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Zählschleife
        using var image=Image.CreateFromData(size,size,false,Image.Format.Rgba8,data);  // ↳ Initialisiert image mit Image.CreateFromData(size,size,false,Image…
        image.GenerateMipmaps();  // ↳ Ruft image.GenerateMipmaps auf
        return branchAtlas=ImageTexture.CreateFromImage(image);  // ↳ Liefert branchAtlas=ImageTexture.CreateFromImage…
    }  // ↳ Ende von Thicket
}  // ↳ Ende von Landscape
