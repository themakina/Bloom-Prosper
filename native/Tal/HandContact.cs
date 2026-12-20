using Godot;  // ↳ Importiert Godot

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Person  // ↳ Definiert die Klasse Person
{  // ↳ Beginn von Person
    static ArrayMesh Glove(string skin,int i,bool closed,Material material,bool separate=false)  // ↳ Definiert Glove mit Rückgabetyp ArrayMesh
    {  // ↳ Beginn von Glove
        int s=1-2*i;  // ↳ Initialisiert s mit 1-2*i
        var arm=new Skin();  // ↳ Initialisiert arm mit ein neues Objekt vom Typ Skin
        arm.Form(skin,new(26,35,39),new(-31,45,49),new(-87,45,44),new(-212,28,30),new(-262,28,27));  // ↳ Ruft arm.Form auf
        if(separate){  // ↳ Für drehbare Hände endet das feste Netz an der Manschette.
            arm.Form(Leather,new(-207,39,40),new(-233,39,39));  // ↳ Anschluss der beweglichen Handwurzel.
            arm.Form(Copper,new(-225,40,41),new(-230,40,40));return arm.Bake(material);  // ↳ Gleicher Abschluss wie an den übrigen Handschuhen.
        }  // ↳ Ende des kurzen Arms.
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

    readonly record struct Handle(Vector3 Centre,Vector3 Along,int Radius);  // ↳ Achse und Halbmesser entsprechen den tatsächlichen Stäben, Maßangaben in Millimetern.
    static Handle At(Node3D tool,Vector3 point,Vector3 axis,int radius)=>new(tool.Transform*(point*.001f),(tool.Basis*axis).Normalized(),radius);  // ↳ Vom Geräteprofil in den Raum der Figur.
    Handle GripRod(string action,int side){  // ↳ Dieselbe Geometrie legt Fingerlage und Ziel für das Armgelenk fest.
        if(action=="hoe")return At(hoe,new(0,side<0?784:1032,0),Up,side<0?20:21);  // ↳ Beide Hände kommen auf die Gummimanschette des Hackenstiels.
        if(action is "mow" or "prune" or "nurse")return ToolGrip(action,side);  // ↳ Die beweglichen Werkzeuge kennen ihre eigenen Griffachsen.
        return side<0?At(can,new(-21,230,7),Vector3.Right,13):At(can,new(0,87.5f,-222.5f),new(0,119,27),12);  // ↳ Auf dem waagerechten Bügel und mittig auf dem schrägen hinteren Griff.
    }  // ↳ Ende von GripRod.
    Vector3 WorkGrip(string action,int sign)=>GripRod(action,sign).Centre;  // ↳ Greifziel für beide Arme.

    static ArrayMesh Curled(Material fabric,int side,int radius){  // ↳ Die Finger umfassen den Schaft in einer zur Griffachse senkrechten Ebene.
        var glove=new Skin();  // ↳ Gleiche Lederschichten und Nähte wie beim offenen Handschuh.
        glove.Dot("ac7949",0,radius+16,0,28,15,43);  // ↳ Der Handballen liegt auf der Außenseite des Griffs.
        for(int i=0;i<4;i++){  // ↳ Die vier Finger bleiben voneinander unterscheidbar.
            float z=(i-1.5f)*18,ring=radius+10;  // ↳ Beim kleinen Finger verläuft der Bogen kürzer.
            Vector3 Joint(float a)=>new(side*ring*MathF.Sin(a),ring*MathF.Cos(a),z);  // ↳ Den Handschuh für die andere Hand spiegeln.
            float turn=i switch{0=>3.48f,1=>3.89f,2=>4.04f,_=>3.84f};  // ↳ Unterschiedliche Fingerlängen entlang des Griffs.
            var ink=i%2==0?"b47f50":"a77548";  // ↳ Abwechselnde Helligkeit macht die Finger auch aus der Entfernung erkennbar.
            for(int n=0;n<8;n++){  // ↳ Die kurzen Abschnitte halten die Innenseite außerhalb des Schafts.
                var a=Joint(turn*n/8);var b=Joint(turn*(n+1)/8);  // ↳ Vermeidet Sehnen quer durch das Griffmaterial.
                glove.Rod(ink,a,b,8.7f);  // ↳ Leder von der Handfläche bis zur Fingerkuppe.
                if(n==2||n==5||n==7)glove.Dot(n==7?"935e39":ink,b.X,b.Y,b.Z,8.6f,8.6f,8.6f);  // ↳ Knöchel und runder Abschluss.
            }  // ↳ Ende des Fingerbogens.
        }  // ↳ Ende der vier Finger.
        var thumb=new Vector3(-side*(radius+17),0,17);  // ↳ Der Daumen schließt auf der gegenüberliegenden Seite.
        glove.Rod("b88550",new(-side*23,radius+18,24),thumb,12,11);  // ↳ Daumenballen seitlich am Handschuh.
        glove.Rod("b88550",thumb,thumb+new Vector3(0,-17,-18),11,9);  // ↳ Daumenspitze auf die Finger zu krümmen.
        return glove.Bake(fabric);  // ↳ Je Hand und Griffdicke nur ein gemeinsames Netz.
    }  // ↳ Ende von Curled.
    static readonly Dictionary<(int Side,int Radius),ArrayMesh> fists=[];  // ↳ Die Teile aller Figuren verwenden dasselbe Material.
    readonly MeshInstance3D?[] palms=new MeshInstance3D?[2],wrists=new MeshInstance3D?[2];  // ↳ Zusätzliche Modelle entstehen erst beim ersten Geräteinsatz.
    static ArrayMesh? jointLeather;  // ↳ Kurze Ledermanschette zwischen Handwurzel und Unterarm.
    void WrapHandle(string action,int i){  // ↳ Handgelenk erst nach dem Beugen des Ellbogens ausrichten.
        int side=2*i-1;var rod=GripRod(action,side);var arm=sides[i].Arm;  // ↳ Den wirklichen Schenkel nach allen Bewegungen ablesen.
        if(!fists.TryGetValue((side,rod.Radius),out var mesh))fists[(side,rod.Radius)]=mesh=Curled(fabric,side,rod.Radius);  // ↳ Kein Netzaufbau pro Bild.
        if(palms[i]==null){  // ↳ Neue Teile bleiben unterhalb des Arms und verschwinden mit der alten Kleidung.
            if(jointLeather==null){var leather=new Skin();leather.Rod("935e39",Vector3.Zero,Up*100,29,23);jointLeather=leather.Bake(fabric);}  // ↳ Länge wird an das Handgelenk angepasst.
            arm.AddChild(palms[i]=new MeshInstance3D{Name="Finger"});arm.AddChild(wrists[i]=new MeshInstance3D{Name="Handwurzel",Mesh=jointLeather});  // ↳ Lokaler Ursprung ist der Ellbogen.
        }  // ↳ Ende der Einrichtung.
        var palm=palms[i]!;var wrist=wrists[i]!;  // ↳ Beide Teilmodelle gehören zum angezeigten Arm.
        if(palm.Mesh!=mesh)palm.Mesh=mesh;  // ↳ Bei einem Gerätewechsel auf den passenden Durchmesser wechseln.
        palm.Visible=wrist.Visible=true;palm.MaterialOverride=wrist.MaterialOverride=overalls;  // ↳ Erdflecken wechseln mit dem Arbeitshemd.
        var axis=arm.Basis.Inverse()*rod.Along;var x=Up.Cross(axis);  // ↳ Die Finger folgen dem Griff unabhängig von der Oberarmdrehung.
        if(x.LengthSquared()<1e-6f)x=Front.Cross(axis);  // ↳ Bei parallelem Griff eine stabile Ersatzrichtung benutzen.
        x=x.Normalized();var y=axis.Cross(x);  // ↳ Innenseite der Hand zum Griff richten.
        var centre=arm.Transform.AffineInverse()*rod.Centre;  // ↳ Die Finger folgen dem realen Kontakt, auch beim Übergang.
        palm.Transform=new(new Basis(x,y,axis),centre);  // ↳ Der Handrücken zeigt zum Unterarm.
        var start=Up*(-.218f);var link=centre+y*((rod.Radius+19)*.001f)-start;  // ↳ Den Handballen mit der kurzen Manschette verbinden.
        wrist.Transform=new(Upright(link)*Basis.FromScale(new(1,link.Length()*10,1)),start);  // ↳ Keine Skalierung des Unterarms oder der Finger.
    }  // ↳ Ende von WrapHandle.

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
    bool grasping,fitted;  // ↳ Werkzeuggriff und einfacher Tragegriff sind getrennte Haltungen.
    void SetGrasp(bool next,bool tool){  // ↳ Die Gerätehand besitzt zusätzlich eine bewegliche Handwurzel.
        if(grasping==next&&fitted==tool)return;  // ↳ Unveränderte Haltung wiederverwenden.
        grasping=next;fitted=tool;  // ↳ Sichtbarkeit und Netz stets gemeinsam wechseln.
        for(int i=0;i<2;i++){  // ↳ Beide Seiten müssen beim Ablegen der Geräte frei werden.
            ((MeshInstance3D)sides[i].Arm).Mesh=outfit[(tool?"Unterarm":next?"Griff":"Handschuh")+i];  // ↳ Keine zweite Faust zwischen den Fingern darstellen.
            if(palms[i]!=null)palms[i]!.Visible=wrists[i]!.Visible=tool;  // ↳ Beim Tragen und Gehen die üblichen Finger verwenden.
        }  // ↳ Ende der Handwahl.
    }  // ↳ Ende von SetGrasp.
}  // ↳ Ende des Handkontakts.
