using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu
public static partial class Architecture  // ↳ Definiert die Klasse Architecture
{  // ↳ Beginn von Architecture
    public static void AddComposter(Node3D house,CompostBin bin){  // ↳ Definiert die Aktion AddComposter
        int state=bin.Ready?2:bin.Running?1:0;  // ↳ Initialisiert state mit je nach bin.Ready entweder 2 oder bin.Running?1:0
        if(!cache.TryGetValue(("bin",state),out var mesh)){  // ↳ Führt den Zweig aus, wenn !cache.TryGetValue(("bin",state),out var…
            var b=new Builder();b.Composter(state);cache[("bin",state)]=mesh=b.Finish();  // ↳ Initialisiert b mit ein neues Objekt vom Typ Builder
        }  // ↳ Ende von Bedingung !cache.TryGetValue(("bin",state)…
        // Inside the existing 6 × 5 m footprint, leaving door and approach free.
        house.AddChild(new MeshInstance3D{Name="Komposter",Mesh=mesh,Position=new(-2.19f,.01f,2.156f)});  // ↳ Hängt new MeshInstance3D{Name… in den Szenenbaum ein
    }  // ↳ Ende von AddComposter
    sealed partial class Builder  // ↳ Definiert die Klasse Builder
    {  // ↳ Beginn von Builder
        public void Composter(int state){  // ↳ Definiert die Aktion Composter
            Box(0,.421f,0,.895f,.804f,.544f,graphite,Coat.Iron);  // ↳ Ruft Box auf
            for(int i=0;i<4;i++){  // ↳ Wiederholt den Schritt, solange i<4
                bool front=i%2==0;  // ↳ Initialisiert front mit i%2==0
                Face(front?0:i==1?.447f:-.447f,front?i==0?.272f:-.272f:0,i);  // ↳ Ruft Face auf
                for(int k=0;k<8;k++)Box(0,.096f+.093f*k,.016f,front?.902f:.541f,.073f,.037f,Vary(new("8c684b")));  // ↳ Wiederholt den Schritt, solange k<8
                for(int j=-1;j<=1;j+=2)Box(j*(front?.439f:.266f),.408f,.036f,.046f,.802f,.049f,graphite,Coat.Iron);  // ↳ Wiederholt den Schritt, solange j<=1
            }  // ↳ Ende von Zählschleife
            Face();  // ↳ Ruft Face auf
            Box(0,.843f,0,.975f,.067f,.654f,new("305543"),Coat.Iron);  // ↳ Ruft Box auf
            Box(0,.883f,0,.894f,.016f,.567f,new("42624c"),Coat.Iron);  // ↳ Ruft Box auf
            for(int i=-3;i<=3;i++)Box(i*.117f,.902f,0,.022f,.026f,.521f,graphite,Coat.Iron);  // ↳ Wiederholt den Schritt, solange i<=3
            Box(.045f,.281f,.322f,.519f,.322f,.038f,graphite,Coat.Iron);  // ↳ Ruft Box auf
            Box(.045f,.354f,.37f,.207f,.035f,.075f,aluminium,Coat.Iron);  // ↳ Ruft Box auf
            Box(0,.642f,.311f,.17f,.122f,.029f,state==2?new("87bb60"):state==1?brass:aluminium,Coat.Iron);  // ↳ Ruft Box auf
        }  // ↳ Ende von Composter
    }  // ↳ Ende von Builder
}  // ↳ Ende von Architecture
