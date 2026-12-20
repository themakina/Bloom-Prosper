using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public static partial class Architecture  // ↳ Definiert die Klasse Architecture
{  // ↳ Beginn von Architecture
    sealed partial class Builder  // ↳ Definiert die Klasse Builder
    {  // ↳ Beginn von Builder
        public void NurseryRoof(MarketHall hall)  // ↳ Definiert die Aktion NurseryRoof
        {  // ↳ Beginn von NurseryRoof
            // Two roof bays over the living stock, open sides and a clear
            // central aisle. The frame is cut away with the main shop roof.
            for(int i=0;i<2;i++){  // ↳ Wiederholt den Schritt, solange i<2
                float x=48.96f+i*8;  // ↳ Initialisiert x mit 48.96f+i*8
                float z=-26.51f;  // ↳ Initialisiert z mit -26.51f
                for(int j=-1;j<=1;j+=2){  // ↳ Wiederholt den Schritt, solange j<=1
                    var ridge=new Vector3(x,4.49f,z);  // ↳ Initialisiert ridge mit ein neues Objekt vom Typ Vector3
                    var gutter=new Vector3(x+3.49f*j,3.34f,z);  // ↳ Initialisiert gutter mit ein neues Objekt vom Typ Vector3
                    var slope=gutter-ridge;  // ↳ Initialisiert slope mit gutter-ridge
                    Prism(ridge.Lerp(gutter,.5f),slope*.5f,slope.Cross(Z).Normalized()*.022f,Z*14.92f,new("9bbeb0"),Coat.Glass);  // ↳ Ruft Prism auf
                    Box(gutter.X,3.33f,z,.139f,.136f,29.96f,iron,Coat.Iron);  // ↳ Ruft Box auf
                    for(int k=0;k<=10;k++){  // ↳ Wiederholt den Schritt, solange k<=10
                        var at=Z*(14.91f-k*2.981f);  // ↳ Initialisiert at mit Z*(14.91f-k*2.981f)
                        Beam(ridge+at,gutter+at,.103f,.089f,silver,Coat.Iron);  // ↳ Ruft Beam auf
                        if(k%2!=0)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls k%2!=0
                        Box(gutter.X,1.674f,z+at.Z,.113f,3.35f,.114f,fir,Coat.Iron);  // ↳ Ruft Box auf
                        Beam(gutter+at-Y*.57f,gutter+at-X*j*.773f+Y*.239f,.069f,.07f,iron,Coat.Iron);  // ↳ Ruft Beam auf
                    }  // ↳ Ende von Zählschleife
                }  // ↳ Ende von Zählschleife
                Box(x,4.5f,z,.151f,.108f,29.99f,fir,Coat.Iron);  // ↳ Ruft Box auf
                for(int k=0;k<=5;k++){  // ↳ Wiederholt den Schritt, solange k<=5
                    float at=-11.6f-k*5.96f;  // ↳ Initialisiert at mit -11.6f-k*5.96f
                    Box(x,3.35f,at,6.97f,.093f,.093f,graphite,Coat.Iron);  // ↳ Ruft Box auf
                    Box(x,3.88f,at,.079f,1.11f,.079f,silver,Coat.Iron);  // ↳ Ruft Box auf
                    Box(x,3.23f,at,2.88f,.063f,.144f,paper,Coat.Iron);  // ↳ Ruft Box auf
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Zählschleife
            if(hall.LimitZ< -44)  // ↳ Führt den Zweig aus, wenn hall.LimitZ< -44
                for(int z=-45;z>=hall.LimitZ;z-=3)  // ↳ Wiederholt den Schritt, solange z>=hall.LimitZ
                    Box(52.46f,.034f,z+.04f,17.32f,.023f,.058f,paper,Coat.Mineral);  // ↳ Ruft Box auf
        }  // ↳ Ende von NurseryRoof

        void Deliveries(ConstructionQuote plan,float w,float d)  // ↳ Definiert die Aktion Deliveries
        {  // ↳ Beginn von Deliveries
            int stack=0;  // ↳ Initialisiert stack mit 0
            foreach(var part in plan.Parts.Where(x=>x.Staged>0)){  // ↳ Verarbeitet jedes part aus plan.Parts.Where(x=>x.Staged>0)
                int column=stack%3,row=stack++/3;  // ↳ Legt column, row vom Typ int an
                float x=(column-1)*Math.Min(.68f,w*.49f),z=(row-.48f)*.782f;  // ↳ Legt x, z vom Typ float an
                if(Math.Abs(z)>.9f*d)break;  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls Math.Abs(z)>.9f*d
                for(int slat=-2;slat<=2;slat++)Box(x,.19f,z+slat*.141f,.541f,.048f,.112f,Vary(timber));  // ↳ Wiederholt den Schritt, solange slat<=2
                for(int j=-1;j<=1;j+=2)Box(x+.19f*j,.149f,z,.074f,.049f,.684f,oak);  // ↳ Wiederholt den Schritt, solange j<=1
                int count=part.Staged;  // ↳ Auch beim großen Lager jede tatsächlich gelieferte Einheit auf die Palette legen.
                for(int k=0;k<count;k++){  // ↳ Wiederholt den Schritt, solange k<count
                    float y=.255f+k/2*.091f;  // ↳ Initialisiert y mit .255f+k/2*.091f
                    float at=x+(k%2-.5f)*.249f;  // ↳ Initialisiert at mit x+(k%2-.5f)*.249f
                    switch(part.Key){  // ↳ Wählt den Fall für part.Key
                        case "stoff.holz":  // ↳ Behandelt den Wert "stoff.holz"
                            for(int j=-1;j<=1;j+=2)Box(at,y+j*.021f,z,.235f,.039f,.654f,Vary(oak));  // ↳ Wiederholt den Schritt, solange j<=1
                            break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
                        case "stoff.stahl":  // ↳ Behandelt den Wert "stoff.stahl"
                            Box(at,y,z,.035f,.079f,.64f,iron,Coat.Iron);  // ↳ Ruft Box auf
                            for(int j=-1;j<=1;j+=2)Box(at,y+.035f*j,z,.179f,.014f,.64f,silver,Coat.Iron);  // ↳ Wiederholt den Schritt, solange j<=1
                            break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
                        case "stoff.stein":  // ↳ Behandelt den Wert "stoff.stein"
                            for(int j=-1;j<=1;j+=2)Box(at,y,z+.157f*j,.228f,.084f,.304f,Vary(concrete),Coat.Mineral);  // ↳ Wiederholt den Schritt, solange j<=1
                            break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
                        default:  // ↳ Behandelt alle übrigen Werte
                            Box(at,y,z,.224f,.086f,.621f,graphite,Coat.Iron);  // ↳ Ruft Box auf
                            Box(at,y+.045f,z,.212f,.013f,.188f,saffron,Coat.Linen);  // ↳ Ruft Box auf
                            break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
                    }  // ↳ Ende von Fallunterscheidung für part.Key
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Schleife über plan.Parts.Where(x=>x…
            // Sawhorse and mallet tucked inside the marked building plot.
            float a=w*.59f,b=d*.69f;  // ↳ Legt a, b vom Typ float an
            foreach(int j in new[]{-1,1})foreach(int k in new[]{-1,1})  // ↳ Verarbeitet jedes j aus new[]{-1,1}
                Beam(new(a+j*.241f,.118f,b+k*.167f),new(a+j*.233f,.571f,b),.052f,.052f,timber);  // ↳ Ruft Beam auf
            Box(a,.59f,b,.773f,.071f,.137f,oak);  // ↳ Ruft Box auf
            Box(a,.654f,b,.384f,.036f,.034f,saffron);  // ↳ Ruft Box auf
            Box(a+.168f,.667f,b,.071f,.092f,.147f,iron,Coat.Iron);  // ↳ Ruft Box auf
        }  // ↳ Ende von Deliveries
    }  // ↳ Ende von Builder
}  // ↳ Ende von Architecture
