using Godot;  // ↳ Importiert Godot
using System;  // ↳ Für Action beim Aufbau der Zubehörteile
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
        // Die Wurmkiste steht rechts neben dem Komposter unter dem Fensterkasten, das Sieb lehnt an der linken Giebelwand.
        if(bin.Worms is {} worms)AddPart(house,"Wurmkiste",("worms",Valley.WormPace(worms.Wet)<100?1:0),new(-1.32f,.01f,2.08f),(b,wet)=>b.WormBox(wet==1));  // ↳ Zu nasse oder zu trockene Kisten zeigen dunkles Holz (BP-048.03).
        if(bin.Sieve)AddPart(house,"Durchwurfsieb",("sieve",0),new(-2.93f,.01f,1.35f),(b,_)=>b.ThrowSieve());  // ↳ Das gekaufte Sieb bleibt sichtbar am Haus (BP-048.05).
    }  // ↳ Ende von AddComposter
    // Baut ein Zubehörteil einmal je Zustand und hängt es innerhalb der Hausfläche ein, Tür und Zugang bleiben frei.
    static void AddPart(Node3D house,string name,(string,int) key,Vector3 at,Action<Builder,int> build){  // ↳ Gemeinsamer Weg für Wurmkiste und Sieb
        if(!cache.TryGetValue(key,out var mesh)){  // ↳ Jeder Zustand entsteht nur einmal.
            var b=new Builder(key.Item2+911);build(b,key.Item2);cache[key]=mesh=b.Finish();  // ↳ Fester Startwert hält die Holzmaserung gleich.
        }  // ↳ Ende des Aufbaus
        house.AddChild(new MeshInstance3D{Name=name,Mesh=mesh,Position=at});  // ↳ Hängt das Teil an das Hausmodell.
    }  // ↳ Ende von AddPart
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
        // Drei gestapelte Holzschalen mit Deckel und Zapfhahn. Ein feuchter oder trockener Inhalt dunkelt das Holz ab.
        public void WormBox(bool off){  // ↳ Baut die Wurmkiste am Komposter
            var wood=off?new Color("5f4a35"):new Color("9c7a55");  // ↳ Helles Holz bei guter Feuchte, dunkles bei Fehlpflege
            Box(0,.03f,0,.64f,.06f,.46f,old);  // ↳ Dunkler Sockel hält die Kiste vom Boden fern.
            for(int k=0;k<3;k++){  // ↳ Drei Schalen übereinander
                Box(0,.125f+.13f*k,0,.62f,.12f,.44f,Vary(wood));  // ↳ Eine Schale
                Box(0,.188f+.13f*k,0,.625f,.008f,.445f,shadow);  // ↳ Fuge zwischen den Schalen
            }  // ↳ Ende der Schalen
            Box(0,.475f,0,.66f,.04f,.48f,Vary(Tone(wood,.86f)));  // ↳ Deckel
            Box(0,.504f,0,.18f,.022f,.04f,graphite,Coat.Iron);  // ↳ Griff auf dem Deckel
            Box(.22f,.09f,.235f,.04f,.04f,.05f,brass,Coat.Iron);  // ↳ Zapfhahn für Sickerwasser
            for(int k=-2;k<=2;k++)Box(k*.1f,.43f,.221f,.035f,.012f,.004f,shadow);  // ↳ Luftschlitze in der obersten Schale
        }  // ↳ Ende von WormBox
        // Durchwurfsieb im Holzrahmen, schräg an die Wand gelehnt, mit Drahtgeflecht.
        public void ThrowSieve(){  // ↳ Baut das Sieb über der Schubkarre im Ruhezustand
            var low=new Vector3(0,.03f,0);var top=new Vector3(.37f,.95f,0);  // ↳ Fuß vor der Wand, Kopf an der Wand
            foreach(float z in new[]{-.27f,.27f})Beam(low+Z*z,top+Z*z,.045f,.035f,Vary(oak));  // ↳ Seitenholme
            foreach(float t in new[]{.03f,.97f})Beam(low.Lerp(top,t)+Z*-.29f,low.Lerp(top,t)+Z*.29f,.04f,.03f,Vary(oak));  // ↳ Querholme unten und oben
            for(int i=-4;i<=4;i++)Beam(low.Lerp(top,.05f)+Z*(i*.06f),low.Lerp(top,.95f)+Z*(i*.06f),.008f,.008f,zinc,Coat.Iron);  // ↳ Längsdrähte
            for(int i=1;i<12;i++)Beam(low.Lerp(top,i/12f)+Z*-.26f,low.Lerp(top,i/12f)+Z*.26f,.008f,.008f,zinc,Coat.Iron);  // ↳ Querdrähte
        }  // ↳ Ende von ThrowSieve
    }  // ↳ Ende von Builder
}  // ↳ Ende von Architecture
