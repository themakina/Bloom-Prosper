using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public static partial class Architecture  // ↳ Definiert die Klasse Architecture
{  // ↳ Beginn von Architecture
    sealed partial class Builder  // ↳ Definiert die Klasse Builder
    {  // ↳ Beginn von Builder
        // One weather skin, one drainage line and one structural shell for all bays.
        // Doors follow the local X axis. The first bay serves as the delivery point.
        public void Storage(int bays,int rows)  // ↳ Definiert die Aktion Storage
        {  // ↳ Beginn von Storage
            float w=bays*4-.68f,d=rows*3-.72f,half=w*.5f,end=d*.5f;  // ↳ Legt w, d, half, end vom Typ float an
            float slope=.09f,level=2.69f+slope*end;  // ↳ Legt slope, level vom Typ float an
            var cedar=new Color("ba8759");  // ↳ Initialisiert cedar mit ein neues Objekt vom Typ Color
            Box(0,1.3f,0,w,2.6f,d,shadow);  // ↳ Ruft Box auf
            Box(0,.154f,0,w+.089f,.308f,d+.098f,concrete,Coat.Mineral);  // ↳ Ruft Box auf
            for(int i=0;i<4;i++){  // ↳ Wiederholt den Schritt, solange i<4
                bool wide=i%2==0;  // ↳ Initialisiert wide mit i%2==0
                float length=wide?w:d;  // ↳ Initialisiert length mit je nach wide entweder w oder d
                Face(wide?0:i==1?half:-half,wide?i==0?end:-end:0,i);  // ↳ Ruft Face auf
                int divisions=(int)Math.Ceiling(length/.165f);  // ↳ Initialisiert divisions mit (int)Math.Ceiling(length/.165f)
                for(int j=0;j<divisions;j++){  // ↳ Wiederholt den Schritt, solange j<divisions
                    float offset=((j+.5f)/divisions-.5f)*length;  // ↳ Initialisiert offset mit ((j+.5f)/divisions-.5f)*length
                    float z=wide?i==0?end:-end:i==1?-offset:offset;  // ↳ Initialisiert z mit je nach wide entweder i==0?end:-end oder i==1?-offset:offs…
                    float top=level+slope*z-.053f;  // ↳ Initialisiert top mit level+slope*z-.053f
                    Box(offset,(top+.273f)*.5f,.024f,length/divisions-.008f,top-.273f,.074f,Vary(cedar,.122f));  // ↳ Ruft Box auf
                }  // ↳ Ende von Zählschleife
                for(int side=-1;side<=1;side+=2)  // ↳ Wiederholt den Schritt, solange side<=1
                    Box(side*(length*.5f-.028f),1.405f,.064f,.105f,2.51f,.076f,graphite,Coat.Iron);  // ↳ Ruft Box auf
                if(!wide){  // ↳ Führt den Zweig aus, wenn !wide
                    for(int t=0;t<rows;t++)Glazing((t-(rows-1)*.5f)*3,1.5f,1.49f,.65f,3,.109f);  // ↳ Wiederholt den Schritt, solange t<rows
                }else if(i==2){  // ↳ Ende von Bedingung !wide
                    for(int t=0;t<bays;t++)Glazing((t-(bays-1)*.5f)*4,1.81f,2.07f,.42f,4,.104f);  // ↳ Wiederholt den Schritt, solange t<bays
                }  // ↳ Ende von Bedingung i==2
            }  // ↳ Ende von Zählschleife
            for(int i=0;i<bays;i++){  // ↳ Wiederholt den Schritt, solange i<bays
                Face((i-(bays-1)*.5f)*4,end);  // ↳ Ruft Face auf
                Shed();  // ↳ Ruft Shed auf
                if(i==0){  // ↳ Führt den Zweig aus, wenn i==0
                    Box(-1.442f,1.25f,.113f,.168f,.32f,.077f,graphite,Coat.Iron);  // ↳ Ruft Box auf
                    Box(-1.442f,1.309f,.158f,.081f,.084f,.018f,brass,Coat.Iron);  // ↳ Ruft Box auf
                    Box(0,2.564f,.153f,1.227f,.081f,.183f,iron,Coat.Iron);  // ↳ Ruft Box auf
                    Box(0,2.524f,.18f,1.176f,.039f,.145f,chalk,Coat.Pane);  // ↳ Ruft Box auf
                }  // ↳ Ende von Bedingung i==0
            }  // ↳ Ende von Zählschleife
            Face();  // ↳ Ruft Face auf
            StandingSeam(w+.46f,d+.478f,level,slope,new("50616a"));  // ↳ Ruft StandingSeam auf
        }  // ↳ Ende von Storage
    }  // ↳ Ende von Builder
}  // ↳ Ende von Architecture
