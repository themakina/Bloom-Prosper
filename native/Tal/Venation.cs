using Godot;  // ↳ Importiert Godot
using static System.MathF;  // ↳ Importiert System.MathF

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Four laminae in one mipmapped data texture. The axes follow the parametric
// blade, not its world position, so even the finest veins bend with the shoot.
internal static class Venation  // ↳ Definiert die Klasse Venation
{  // ↳ Beginn von Venation
    const int Width=256,Height=512;  // ↳ Legt Width, Height vom Typ int an
    static ImageTexture? common;  // ↳ Legt common vom Typ ImageTexture? an
    public static ImageTexture Atlas()  // ↳ Definiert Atlas mit Rückgabetyp ImageTexture
    {  // ↳ Beginn von Atlas
        if(common!=null)return common;  // ↳ Liefert common, falls common!=null
        var pixels=new byte[Width*Height*16];  // ↳ Initialisiert pixels mit new byte[Width*Height*16]
        for(int i=0;i<4;i++)Draw(pixels,i);  // ↳ Wiederholt den Schritt, solange i<4
        using var image=Image.CreateFromData(2*Width,2*Height,false,Image.Format.Rgba8,pixels);  // ↳ Initialisiert image mit Image.CreateFromData(2*Width,2*Height…
        image.GenerateMipmaps();  // ↳ Ruft image.GenerateMipmaps auf
        return common=ImageTexture.CreateFromImage(image);  // ↳ Liefert common=ImageTexture.CreateFromImage(image)
    }  // ↳ Ende von Atlas
    static void Draw(byte[] data,int index)  // ↳ Definiert die Aktion Draw
    {  // ↳ Beginn von Draw
        var random=new Random(9343+233*index);  // ↳ Initialisiert random mit ein neues Objekt vom Typ Random
        float Range(float a,float b)=>a+(b-a)*random.NextSingle();  // ↳ Definiert die lokale Funktion Range
        var sap=new float[Width*Height];  // ↳ Initialisiert sap mit new float[Width*Height]
        var relief=new float[Width*Height];  // ↳ Initialisiert relief mit new float[Width*Height]
        // Stamp a tapering, subpixel-filtered rib with a shallow trough to each
        // side. Branch endpoints belong to the parent rib on both banks.
        void Rib(Vector2 p,float r,float strength)  // ↳ Definiert die lokale Funktion Rib
        {  // ↳ Beginn von Rib
            int n=(int)(r*2)+2;  // ↳ Initialisiert n mit (int)(r*2)+2
            for(int j=Math.Max(0,(int)p.Y-n);j<=MinI((int)p.Y+n,Height);j++)  // ↳ Wiederholt den Schritt, solange j<=MinI((int)p.Y+n,Height)
            for(int i=Math.Max(0,(int)p.X-n);i<=MinI((int)p.X+n,Width);i++){  // ↳ Wiederholt den Schritt, solange i<=MinI((int)p.X+n,Width)
                float x=i-p.X,y=j-p.Y;  // ↳ Legt x, y vom Typ float an
                float q=(x*x+y*y)/(r*r+.35f);  // ↳ Initialisiert q mit (x*x+y*y)/(r*r+.35f)
                int k=j*Width+i;  // ↳ Initialisiert k mit j*Width+i
                float core=Max(0,1-q*.61f);  // ↳ Initialisiert core mit Max(0,1-q*.61f)
                sap[k]=Max(sap[k],strength*core);  // ↳ Setzt sap[k] auf Max(sap[k],strength*core)
                relief[k]=Max(relief[k],strength*(core*.54f+Max(0,1-q*.19f)*.46f));  // ↳ Setzt relief[k] auf Max(relief[k],strength*(core*.54f+Max(0…
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Rib
        static int MinI(int n,int span)=>Math.Min(span-1,n);  // ↳ Definiert die lokale Funktion MinI
        float phase=index*1.63f;  // ↳ Initialisiert phase mit index*1.63f
        Vector2 Mid(float t)=>new(127.5f+Sin(t*12+phase)*1.7f,t*(Height-1));  // ↳ Definiert die lokale Funktion Mid
        for(int j=0;j<Height;j++){  // ↳ Wiederholt den Schritt, solange j<Height
            float t=j/(Height-1f);  // ↳ Initialisiert t mit j/(Height-1f)
            Rib(Mid(t),4.3f-3.52f*t,1-.28f*t);  // ↳ Ruft Rib auf
        }  // ↳ Ende von Zählschleife
        // Secondary arcs curl towards the tip. Intercostal veins bridge
        // adjacent arcs with short, irregular bifurcations.
        int pairs=7+index;  // ↳ Initialisiert pairs mit 7+index
        for(int sign=-1;sign<=1;sign+=2){  // ↳ Wiederholt den Schritt, solange sign<=1
            var bows=new Vector2[pairs+1,129];  // ↳ Initialisiert bows mit new Vector2[pairs+1,129]
            for(int row=0;row<=pairs;row++){  // ↳ Wiederholt den Schritt, solange row<=pairs
                float baseT=(row+Range(.04f,.46f))/(pairs+.68f);  // ↳ Initialisiert baseT mit (row+Range(.04f,.46f))/(pairs+.68f)
                float rise=Range(.18f,.31f)*(1-.68f*baseT);  // ↳ Initialisiert rise mit Range(.18f,.31f)*(1-.68f*baseT)
                float bend=Range(.22f,.51f);  // ↳ Initialisiert bend mit Range(.22f,.51f)
                for(int i=0;i<=128;i++){  // ↳ Wiederholt den Schritt, solange i<=128
                    float u=i/128f;  // ↳ Initialisiert u mit i/128f
                    var pt=Mid(baseT)+new Vector2(i*sign,Height*rise*u*(1-bend+bend*u)+1.4f*Sin(.13f*i+row)*u);  // ↳ Initialisiert pt mit Mid(baseT)+new Vector2(i*sign…
                    bows[row,i]=pt;  // ↳ Setzt bows[row,i] auf pt
                    Rib(pt,1.77f-.98f*u,.81f-.39f*u);  // ↳ Ruft Rib auf
                }  // ↳ Ende von Zählschleife
                if(row==0)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls row==0
                for(int i=random.Next(4,17);i<=128;i+=random.Next(9,24)){  // ↳ Wiederholt den Schritt, solange i<=128
                    var a=bows[row-1,i];  // ↳ Initialisiert a mit bows[row-1,i]
                    var b=bows[row,Math.Clamp(i+random.Next(-17,9),0,128)];  // ↳ Initialisiert b mit bows[row,Math.Clamp(i+random.Next(-17,9),0…
                    float deflect=Range(-5,5);  // ↳ Initialisiert deflect mit Range(-5,5)
                    for(int j=0;j<=60;j++){  // ↳ Wiederholt den Schritt, solange j<=60
                        float v=j/60f;  // ↳ Initialisiert v mit j/60f
                        var p=a.Lerp(b,v)+Vector2.Right*(deflect*Sin(v*PI)+Sin(v*9));  // ↳ Initialisiert p mit a.Lerp(b,v)+Vector2.Right*(deflect*Sin…
                        Rib(p,.54f,.34f);  // ↳ Ruft Rib auf
                        if(j is 13 or 31 or 48){  // ↳ Führt den Zweig aus, wenn j is 13 or 31 or 48
                            var axis=new Vector2(Range(9,19),Range(-9,12));  // ↳ Initialisiert axis mit ein neues Objekt vom Typ Vector2
                            for(int l=1;l<20;l++)Rib(p+axis*(l*.05f),.27f,.14f);  // ↳ Wiederholt den Schritt, solange l<20
                        }  // ↳ Ende von Bedingung j is 13 or 31 or 48
                    }  // ↳ Ende von Zählschleife
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Zählschleife
        static byte Pack(float v)=>(byte)Math.Clamp(v*255+.5f,0,255);  // ↳ Definiert die lokale Funktion Pack
        for(int j=0;j<Height;j++)for(int i=0;i<Width;i++){  // ↳ Wiederholt den Schritt, solange j<Height
            int k=j*Width+i;  // ↳ Initialisiert k mit j*Width+i
            int dest=4*(i+(index%2)*Width+(j+index/2*Height)*Width*2);  // ↳ Initialisiert dest mit 4*(i+(index%2)*Width+(j+index/2*Height…
            float dx=relief[k+(i>0?-1:0)]-relief[k+(i<Width-1?1:0)];  // ↳ Initialisiert dx mit relief[k+(i>0?-1:0)]-relief[k+…
            float dy=relief[k-(j>0?Width:0)]-relief[k+(j<Height-1?Width:0)];  // ↳ Initialisiert dy mit relief[k-(j>0?Width:0)]-relief[k+…
            data[dest]=Pack(sap[k]);  // ↳ Setzt data[dest] auf Pack(sap[k])
            data[dest+1]=Pack(.5f+dx*.53f);  // ↳ Setzt data[dest+1] auf Pack(.5f+dx*.53f)
            data[dest+2]=Pack(.5f+dy*.53f);  // ↳ Setzt data[dest+2] auf Pack(.5f+dy*.53f)
            data[dest+3]=Pack(.5f+.18f*Sin(.087f*i+phase+.3f*Sin(.216f*j))*Cos(.105f*j-.023f*i)+  // ↳ Setzt data[dest+3] auf Pack(.5f+.18f*Sin(.087f*i+phase+.3f*Sin(…
                .095f*Sin(.27f*i+.31f*j)+Range(-.21f,.21f));  // ↳ Verknüpft die Teilausdrücke mit *
        }  // ↳ Ende von Zählschleife
    }  // ↳ Ende von Draw
}  // ↳ Ende von Venation
