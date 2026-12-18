using Godot;  // ↳ Importiert Godot

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Person  // ↳ Definiert die Klasse Person
{  // ↳ Beginn von Person
    static ArrayMesh Glove(string skin,int i,bool closed,Material material)  // ↳ Definiert Glove mit Rückgabetyp ArrayMesh
    {  // ↳ Beginn von Glove
        int s=1-2*i;  // ↳ Initialisiert s mit 1-2*i
        var arm=new Skin();  // ↳ Initialisiert arm mit ein neues Objekt vom Typ Skin
        arm.Form(skin,new(26,35,39),new(-31,45,49),new(-87,45,44),new(-212,28,30),new(-262,28,27));  // ↳ Ruft arm.Form auf
        arm.Form("ac7949",new(-220,37,37),new(-270,31,30),new(-288,28,40),  // ↳ Ruft arm.Form auf
            new(-312,27,41),new(-326,23,34));  // ↳ Übergibt new(-312,27,41)
        for(int f=0;f<4;f++){  // ↳ Wiederholt den Schritt, solange f<4
            float z=(f-1.5f)*19,len=f switch{0=>43,1=>54,2=>59,_=>52};  // ↳ Legt z, len vom Typ float an
            string leather=f%2==0?"b47f50":"a77548";  // ↳ Initialisiert leather mit je nach f%2==0 entweder "b47f50" oder "a77548"
            if(closed){  // ↳ Führt den Zweig aus, wenn closed
                var knuckle=new Vector3(-s*17,-323,z);  // ↳ Initialisiert knuckle mit ein neues Objekt vom Typ Vector3
                var joint=new Vector3(-s*6,-341,z);  // ↳ Initialisiert joint mit ein neues Objekt vom Typ Vector3
                var end=new Vector3(s*(14+len*.12f),-337,z);  // ↳ Initialisiert end mit ein neues Objekt vom Typ Vector3
                arm.Rod(leather,new(-s*15,-301,z),knuckle,12,11);  // ↳ Ruft arm.Rod auf
                arm.Rod(leather,knuckle,joint,11,11);  // ↳ Ruft arm.Rod auf
                arm.Rod(leather,joint,end,10,10);  // ↳ Ruft arm.Rod auf
                arm.Rod("935e39",end,new(s*24,-321,z),10,8);  // ↳ Ruft arm.Rod auf
                arm.Dot("c29564",-s*15,-325,z,9,9,9);  // ↳ Ruft arm.Dot auf
            }else{  // ↳ Ende von Bedingung closed
                // Resting fingers have a slight curl and splay. Keep the
                // fitted grip above independent of this relaxed pose.
                var knuckle=new Vector3(-3*s,-313,z);  // ↳ Initialisiert knuckle mit ein neues Objekt vom Typ Vector3
                var joint=new Vector3(1*s,-313-len*.55f,z*1.14f);  // ↳ Initialisiert joint mit ein neues Objekt vom Typ Vector3
                var tip=new Vector3((11-f)*s,-310-len,z*1.19f);  // ↳ Initialisiert tip mit ein neues Objekt vom Typ Vector3
                arm.Rod(leather,knuckle,joint,11.8f,9.3f);  // ↳ Ruft arm.Rod auf
                arm.Rod(leather,joint,tip,9.8f,8.7f);  // ↳ Ruft arm.Rod auf
                arm.Dot("955d37",tip.X,tip.Y,tip.Z,8.6f,9,8.6f);  // ↳ Ruft arm.Dot auf
                arm.Trim("cf9b61",new(0,0,.98f),new(-s,0,0),  // ↳ Ruft arm.Trim auf
                    knuckle-Vector3.Right*(s*11.83f),joint-Vector3.Right*(s*9.88f),tip-Vector3.Right*(s*8.81f));  // ↳ Übergibt knuckle-Vector3.Right*(s*11.83f)
            }  // ↳ Ende von Alternativzweig
        }  // ↳ Ende von Zählschleife
        arm.Form("935e39",new(-286,28,40),new(-291,29,41));  // ↳ Ruft arm.Form auf
        arm.Trim("c98c5d",new(0,0,2.1f),new(-s,0,0),new(-35*s,-239,2),  // ↳ Ruft arm.Trim auf
            new(-33*s,-259,3),new(-29*s,-279,4),new(-29*s,-310,1));  // ↳ Übergibt new(-33*s,-259,3)
        arm.Dot("bd8e66",s*22,-301,27,15,closed?27:34,16);  // ↳ Ruft arm.Dot auf
        if(!closed)arm.Rod("b88550",new(s*23,-314,27),new(s*34,-328,19),13,10);  // ↳ Ruft arm.Rod auf, falls !closed
        if(closed)arm.Rod("b88550",new(s*28,-293,25),new(s*32,-318,7),13,11);  // ↳ Ruft arm.Rod auf, falls closed
        arm.Form(Leather,new(-207,39,40),new(-233,39,39));  // ↳ Ruft arm.Form auf
        arm.Form(Copper,new(-225,40,41),new(-230,40,40));  // ↳ Ruft arm.Form auf
        return arm.Bake(material);  // ↳ Liefert arm.Bake(material)
    }  // ↳ Ende von Glove

    Vector3 WorkGrip(string action,int sign)=>action switch{  // ↳ WorkGrip liefert den passenden Fall für action
        "hoe"=>hoe.Transform*new Vector3(0,sign<0?.784f:1.032f,0),  // ↳ Für "hoe" gilt hoe.Transform*new Vector3(0,sign<0?.784f:1…
        "water" or "fill" or "store" or "hen_water" or "carry_can" or "hold_can"=>can.Transform*(sign<0?new Vector3(-.08f,.23f,.008f):new Vector3(.021f,.112f,-.208f)),  // ↳ Für "water" or "fill" or… gilt can.Transform*(sign<0?new Vector3(-.08f,…
        _=>ToolGrip(action,sign)  // ↳ Für _ gilt ToolGrip(action,sign)
    };  // ↳ Ende von WorkGrip

    // Project the rigid implement into the intersection of both reach spheres
    // before solving either arm. Adjustment never stretches a bone or handle.
    void FitHands(string action,Node3D tool,Vector3 spine,Basis torso,float blend)  // ↳ Definiert die Aktion FitHands
    {  // ↳ Beginn von FitHands
        var l=WorkGrip(action,-1);var r=WorkGrip(action,1);  // ↳ Initialisiert l mit WorkGrip(action,-1)
        var a=spine+torso*new Vector3(-width,.429f,0);  // ↳ Initialisiert a mit spine+torso*new Vector3(-width,.429f,0)
        var b=spine+torso*new Vector3(width,.429f,0);  // ↳ Initialisiert b mit spine+torso*new Vector3(width,.429f,0)
        var delta=(sides[0].FromGrip+sides[1].FromGrip-l-r)*((1-blend)*.5f);  // ↳ Initialisiert delta mit (sides[0].FromGrip+sides[1].FromGrip-l-r)*…
        static Vector3 BringBack(Vector3 v)=>v.LimitLength(.6215f)-v;  // ↳ Definiert die lokale Funktion BringBack
        for(int i=0;i<7;i++){  // ↳ Wiederholt den Schritt, solange i<7
            var previous=delta;  // ↳ Initialisiert previous mit delta
            delta+=BringBack(l+delta-a);  // ↳ Ergänzt delta um BringBack(l+delta-a)
            delta+=BringBack(r+delta-b);  // ↳ Ergänzt delta um BringBack(r+delta-b)
            if(previous.DistanceSquaredTo(delta)<1e-10f)break;  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls previous.DistanceSquaredTo(delta)<1e-10f
        }  // ↳ Ende von Zählschleife
        tool.Position+=delta;  // ↳ Ergänzt tool.Position um delta
        if(action is "prune" or "nurse")accessory.Position+=delta;  // ↳ Ergänzt accessory.Position um delta, falls action is "prune" or "nurse"
    }  // ↳ Ende von FitHands
    bool grasping;  // ↳ Legt grasping vom Typ bool an
    void SetGrasp(bool next)  // ↳ Definiert die Aktion SetGrasp
    {  // ↳ Beginn von SetGrasp
        if(grasping==next)return;  // ↳ Beendet den Aufruf, falls grasping==next
        grasping=next;  // ↳ Setzt grasping auf next
        for(int i=0;i<2;i++)  // ↳ Wiederholt den Schritt, solange i<2
            ((MeshInstance3D)sides[i].Arm).Mesh=outfit[(next?"Griff":"Handschuh")+i];  // ↳ Setzt ((MeshInstance3D)sides[i].Arm)… auf outfit[(next?"Griff":"Handschuh")+i]
    }  // ↳ Ende von SetGrasp
}  // ↳ Ende von Person
