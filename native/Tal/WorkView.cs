using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class WorldView  // ↳ Definiert die Klasse WorldView
{  // ↳ Beginn von WorldView
    readonly Dictionary<Cell,Site> bedSurface=[];  // ↳ Initialisiert bedSurface mit []
    internal bool PlainStep(Vector3 at){  // ↳ Auf ebener Wiese die teure Messung der beiden ganzen Sohlen vermeiden.
        if(valley.S.Terrain!=null)return false;  // ↳ Bei angelegtem Gelände jeden Stützpunkt prüfen.
        int x=Mathf.FloorToInt(at.X),z=Mathf.FloorToInt(at.Z);  // ↳ Eine Handbreit über den Fuß hinaus wirken die Übergänge zum Pflaster.
        for(int i=x-1;i<=x+1;i++)for(int j=z-1;j<=z+1;j++){  // ↳ Alle neun Felder um den Knöchel decken auch angeschrägte Schuhe ab.
            Cell c=new(i,j);  // ↳ Der Grund ist nur abseits von Beeten, Gebäudeschwellen und Wegen gleich hoch.
            if(!c.Inside||bedSurface.ContainsKey(c)||valley.Hall.Contains(c)||valley.Map.Speed(c)>1.5)return false;  // ↳ Am Rand die genaue Spieloberfläche verwenden.
        }  // ↳ Ende der Nachbarprüfung.
        return true;  // ↳ Keine Stufe oder Schräge unter dem Schuh.
    }  // ↳ Ende von PlainStep.
    // The topsoil ridges are the same function as in the actual mesh. Sample the skirts
    // of adjacent path tiles continuously, including the corner of a diagonal crossing.
    internal float Contact(float x,float z,bool boards=true){  // ↳ Definiert Contact mit Rückgabetyp float
        int i=Mathf.FloorToInt(x),j=Mathf.FloorToInt(z);  // ↳ Legt i, j vom Typ int an
        if(valley.Hall.Contains(new(i,j)))return .014f;  // ↳ Liefert .014f, falls valley.Hall.Contains(new(i,j))
        float terrain=Rise(x,z),dx=x-i-.5f,dz=z-j-.5f;  // ↳ Legt terrain, dx, dz vom Typ float an
        if(bedSurface.TryGetValue(new(i,j),out var bed)){  // ↳ Führt den Zweig aus, wenn bedSurface.TryGetValue(new(i,j),out var…
            var local=new Vector3(x-(float)bed.X,0,z-(float)bed.Z);  // ↳ Initialisiert local mit ein neues Objekt vom Typ Vector3
            float baseY=Rise((float)bed.X,(float)bed.Z);  // ↳ Initialisiert baseY mit Rise((float)bed.X,(float)bed.Z)
            if(bed.Form is {} form){  // ↳ Führt den Zweig aus, wenn bed.Form is {} form
                if(Crops.EarthRim(form,bed.Raised) is {} bank){  // ↳ Auf gezeichneter Erde gibt es keine unsichtbare Brettstufe.
                    if(!form.Contains(x,z))return terrain;  // ↳ Lässt den Fuß außerhalb direkt auf dem Gras.
                    float bankY=bank.Height(new(local.X,local.Z),Crops.Variant(valley.S.Seed,bed.At),out _,out _);  // ↳ Nutzt den gleichen Verlauf wie die sichtbare Böschung.
                    return Math.Max(terrain,baseY+bankY);  // ↳ Verhindert Einsinken am flachen äußeren Übergang.
                }  // ↳ Ende der freien Flachbeete.
                float rimDistance=form.DistanceToRim(x,z);  // ↳ Initialisiert rimDistance mit form.DistanceToRim(x,z)
                if(!form.Contains(x,z)&&rimDistance>.03f)return terrain;  // ↳ Liefert terrain, falls !form.Contains(x,z)&&rimDistance>.03f
                float height=boards&&rimDistance<.03f?Architecture.BoardTop:  // ↳ Initialisiert height mit je nach boards&&rimDistance<.03f entweder Architecture… oder Crops.GardenHeigh…
                    Crops.GardenHeight(local.X,local.Z,Crops.Variant(valley.S.Seed,bed.At));  // ↳ Ruft Crops.GardenHeight auf
                return Math.Max(terrain,baseY+Architecture.BedLift(bed)+height);  // ↳ Liefert den größeren Wert aus (terrain,baseY+Architecture.BedLift(bed)…
            }  // ↳ Ende von Bedingung bed.Form is {} form
            if(bed.Kind=="glass"){  // ↳ Führt den Zweig aus, wenn bed.Kind=="glass"
                local=local.Rotated(Vector3.Up,Mathf.DegToRad(bed.Degrees));  // ↳ Setzt local auf local.Rotated(Vector3.Up,Mathf.DegToRad…
                if(Math.Abs(local.X)>1||Math.Abs(local.Z)>1){  // ↳ Führt den Zweig aus, wenn Math.Abs(local.X)>1||Math.Abs(local.Z)>1
                    if(Math.Abs(local.X)<.53f&&local.Z is >1.88f and <2.23f)return baseY+.139f;  // ↳ Liefert baseY+.139f, falls Math.Abs(local.X)<.53f&&local.Z is >1…
                    return Math.Abs(local.X)<2.39f&&Math.Abs(local.Z)<=1.88f?baseY+.278f:terrain;  // ↳ Liefert je nach Math.Abs(local.X)<2… entweder baseY+.278f oder terrain
                }  // ↳ Ende von Bedingung Math.Abs(local.X)>1||Math.Abs…
            }  // ↳ Ende von Bedingung bed.Kind=="glass"
            baseY+=Architecture.BedLift(bed);  // ↳ Ergänzt baseY um Architecture.BedLift(bed)
            // At an outer board the boot rests on the board, not in the gap
            // between the last soil sample and the meadow.
            var plot=local.Rotated(Vector3.Up,bed.Kind=="glass"?0:Mathf.DegToRad(bed.Degrees));  // ↳ Initialisiert plot mit local.Rotated(Vector3.Up,bed.Kind=…
            float rim=Math.Max(Math.Abs(plot.X),Math.Abs(plot.Z));  // ↳ Initialisiert rim mit den größeren Wert aus (Math.Abs(plot.X),Math.Abs(plot.Z))
            if(boards&&rim>=.908f){  // ↳ Führt den Zweig aus, wenn boards&&rim>=.908f
                int side=Math.Abs(plot.X)>Math.Abs(plot.Z)?plot.X>0?1:3:plot.Z>0?0:2;  // ↳ Initialisiert side mit je nach Math.Abs(plot.X)>Math.Abs… entweder plot.X>0?1:3 oder plot.Z>0?0:2
                float along=side switch{0=>plot.X,1=>-plot.Z,2=>-plot.X,_=>plot.Z};  // ↳ Initialisiert along mit den passenden Fall für side
                if((Architecture.BedEdges(bed,bedSurface)&(1<<(side*2+(along>0?1:0))))!=0)  // ↳ Setzt terrain auf den größeren Wert aus (terrain,baseY+Architecture.BoardTop*Mathf…, falls (Architecture.BedEdges(bed,bedSurface)&…
                    terrain=Math.Max(terrain,baseY+Architecture.BoardTop*Mathf.SmoothStep(.908f,.961f,rim));  // ↳ Setzt terrain auf den größeren Wert aus (terrain,baseY+Architecture.BoardTop*Mathf…
            }  // ↳ Ende von Bedingung boards&&rim>=.908f
            return Math.Max(terrain,baseY+Crops.Topsoil(plot.X,plot.Z,Crops.Variant(valley.S.Seed,bed.At)));  // ↳ Liefert den größeren Wert aus (terrain,baseY+Crops.Topsoil(plot.X,plot.Z…
        }  // ↳ Ende von Bedingung bedSurface.TryGetValue(new(i,j)…
        float P(int a,int b)=>valley.Map.Speed(new(a,b))>1.5?.075f:0;  // ↳ Definiert die lokale Funktion P
        float here=P(i,j);  // ↳ Initialisiert here mit P(i,j)
        float u=Mathf.SmoothStep(.32f,.68f,Math.Abs(dx));  // ↳ Initialisiert u mit Mathf.SmoothStep(.32f,.68f,Math.Abs(dx))
        float v=Mathf.SmoothStep(.32f,.68f,Math.Abs(dz));  // ↳ Initialisiert v mit Mathf.SmoothStep(.32f,.68f,Math.Abs(dz))
        if(u==0&&v==0)return terrain+here;  // ↳ Liefert terrain+here, falls u==0&&v==0
        int ix=i+Math.Sign(dx),jz=j+Math.Sign(dz);  // ↳ Legt ix, jz vom Typ int an
        return terrain+Mathf.Lerp(Mathf.Lerp(here,P(ix,j),u),Mathf.Lerp(P(i,jz),P(ix,jz),u),v);  // ↳ Liefert terrain+Mathf.Lerp(Mathf.Lerp(here,P(ix,j)…
    }  // ↳ Ende von Contact
    // The body shifts its weight over a stride, including at a diagonal corner.
    // Boots, tools and water still sample the actual surface under each point.
    internal float WalkingHeight(float x,float z){  // ↳ Definiert WalkingHeight mit Rückgabetyp float
        int i=Mathf.FloorToInt(x-.5f),j=Mathf.FloorToInt(z-.5f);  // ↳ Legt i, j vom Typ int an
        bool Field(int a,int b)=>bedSurface.GetValueOrDefault(new(a,b))?.Raised==true;  // ↳ Definiert die lokale Funktion Field
        if(!Field(i,j)&&!Field(i+1,j)&&!Field(i,j+1)&&!Field(i+1,j+1))return Contact(x,z);  // ↳ Liefert Contact(x,z), falls !Field(i,j)&&!Field(i+1,j)&&!Field(i,j+1…
        float u=Mathf.SmoothStep(.14f,.86f,x-i-.5f);  // ↳ Initialisiert u mit Mathf.SmoothStep(.14f,.86f,x-i-.5f)
        float v=Mathf.SmoothStep(.14f,.86f,z-j-.5f);  // ↳ Initialisiert v mit Mathf.SmoothStep(.14f,.86f,z-j-.5f)
        float Step(int a,int b)=>Contact(Math.Clamp(x,a+.0001f,a+.9999f),  // ↳ Definiert die lokale Funktion Step
            Math.Clamp(z,b+.0001f,b+.9999f),boards:false);  // ↳ Übergibt Math.Clamp(z,b+.0001f,b+.9999f)
        float Row(int b)=>u==0?Step(i,b):u==1?Step(i+1,b):Mathf.Lerp(Step(i,b),Step(i+1,b),u);  // ↳ Definiert die lokale Funktion Row
        return v==0?Row(j):v==1?Row(j+1):Mathf.Lerp(Row(j),Row(j+1),v);  // ↳ Liefert je nach v==0 entweder Row(j) oder v==1?Row(j+1…
    }  // ↳ Ende von WalkingHeight
    internal Person Actor(Agent a)=>people[a.Id];  // ↳ Actor liefert people[a.Id]
    (Vector3 point,float distance,float pitch,float yaw)? beforeWork;  // ↳ Legt beforeWork vom Typ (Vector3 point,float distance,float pitch… an
    internal bool InCloseUp=>beforeWork!=null&&Follow;  // ↳ InCloseUp liefert beforeWork!=null&&Follow
    internal void CloseUp(Agent a){  // ↳ Definiert die Aktion CloseUp
        if(Ego)LeaveEgo();  // ↳ Die Nahansicht ist ein Blick von außen, auch auf die eigene Figur, und beendet die Ego-Ansicht (BP-100.07).
        var previous=beforeWork??(Target,Distance,Pitch,Yaw);  // ↳ Initialisiert previous mit beforeWork oder ersatzweise (Target,Distance…
        Track(a);beforeWork=previous;  // ↳ Ruft Track mit a auf
        // A single deliberate cut-in. Keep the chosen side through subsequent turns.
        Distance=4.15f;Pitch=.36f;  // ↳ Setzt Distance auf 4.15f
        float facing=FigureOf(valley,a)?.Rotation.Y??0;  // ↳ Initialisiert facing mit FigureOf(valley,a)?… oder ersatzweise 0
        var job=a.Jobs.FirstOrDefault();  // ↳ Initialisiert job mit den ersten Treffer oder den Standardwert aus a.Jobs
        if(job!=null&&a.Next==null){  // ↳ Führt den Zweig aus, wenn job!=null&&a.Next==null
            var look=job.Tool=="hoe"?new Vector3(1,0,1):  // ↳ Initialisiert look mit je nach job.Tool=="hoe" entweder new Vector3(1,0,1… oder valley.By(job.Id)…
                valley.By(job.Id) is {} target?Locate(target)-Locate(a):Vector3.Zero;  // ↳ Ruft valley.By mit job.Id auf
            if(look.LengthSquared()>.01f)facing=Mathf.Atan2(look.X,look.Z);  // ↳ Setzt facing auf Mathf.Atan2(look.X,look.Z), falls look.LengthSquared()>.01f
        }  // ↳ Ende von Bedingung job!=null&&a.Next==null
        // A break is watched at the chair, from the front like any other work.
        var stand=Locate(a);  // ↳ Initialisiert stand mit Locate(a)
        if(Person.Break(valley,a) is {} seat){facing=seat.Facing;stand=seat.Chair;}  // ↳ Führt den Zweig aus, wenn Person.Break(valley,a) is {} seat
        bool handHarvest=job?.Tool=="harvest"&&!valley.HasBarrow;  // ↳ Initialisiert handHarvest mit job?.Tool=="harvest"&&!valley.HasBarrow
        if(handHarvest)Pitch=.5f;  // ↳ Setzt Pitch auf .5f, falls handHarvest
        float score=float.PositiveInfinity;  // ↳ Initialisiert score mit float.PositiveInfinity
        foreach(float turn in new[]{-1.11f,1.11f,-1.73f,1.73f,-.58f,.58f,2.7f}){  // ↳ Verarbeitet jedes turn aus new[]{-1.11f,1.11f,-1.73f,1.73f,-.58f,.58f…
            float yaw=facing+(handHarvest?-turn:turn);  // ↳ Initialisiert yaw mit facing+(handHarvest?-turn:turn)
            float cost=Math.Abs(Math.Abs(turn)-1.11f);  // ↳ Initialisiert cost mit Math.Abs(Math.Abs(turn)-1.11f)
            var axis=new Vector3(MathF.Sin(yaw),0,MathF.Cos(yaw));  // ↳ Initialisiert axis mit ein neues Objekt vom Typ Vector3
            for(int i=1;i<=9;i++){  // ↳ Wiederholt den Schritt, solange i<=9
                var p=stand+axis*(.5f*i);  // ↳ Initialisiert p mit stand+axis*(.5f*i)
                if(!valley.Map.Free(new(Mathf.FloorToInt(p.X),Mathf.FloorToInt(p.Z))))cost+=2;  // ↳ Ergänzt cost um 2, falls !valley.Map.Free(new(Mathf.FloorToInt(p…
            }  // ↳ Ende von Zählschleife
            if(cost<score){score=cost;Yaw=yaw;}  // ↳ Führt den Zweig aus, wenn cost<score
        }  // ↳ Ende von Schleife über new[]{-1.11f,1.11f,-1.73f,1…
    }  // ↳ Ende von CloseUp
    internal void ToggleFollow(){  // ↳ Definiert die Aktion ToggleFollow
        if(Ego){LeaveEgo();Follow=true;return;}  // ↳ Aus der Ego-Ansicht führt „Folgen“ direkt hinter die eigene Figur (BP-100.03).
        /* ↳ Beendet zuerst die Nahansicht. */ if(InCloseUp)StopCloseUp();
        else Follow=!Follow;  // ↳ Führt den Alternativzweig aus
    }  // ↳ Ende von ToggleFollow
    // Ein ausdrückliches „Folgen“ aus Personenkarte, Arbeitsplan oder Hofsuche verlässt auch bei der eigenen Figur die Ego-Ansicht,
    // wie die Taste F. Aufträge aus Fenstern rufen weiter Track und lassen die Ego-Ansicht stehen (BP-100.07).
    internal void FollowPerson(Agent a){  // ↳ Die Kamera begleitet die gewählte Figur von außen.
        if(Ego&&valley!=null&&a.Id==valley.Player.Id)LeaveEgo();  // ↳ Bei der eigenen Figur verlässt erst dieser Klick die Ego-Ansicht, vorher blieb er ohne Wirkung.
        Track(a);  // ↳ Danach derselbe Weg wie für jede Figur, eine andere Figur verlässt die Ego-Ansicht schon in Track.
    }  // ↳ Ende von FollowPerson
    internal void StopCloseUp(){  // ↳ Definiert die Aktion StopCloseUp
        if(beforeWork is not {} saved)return;  // ↳ Beendet den Aufruf, falls beforeWork is not {} saved
        Focus(saved.point,saved.distance);Pitch=saved.pitch;Yaw=saved.yaw;  // ↳ Ruft Focus auf
    }  // ↳ Ende von StopCloseUp
}  // ↳ Ende von WorldView

public partial class Person  // ↳ Definiert die Klasse Person
{  // ↳ Beginn von Person
    readonly bool[] planted=new bool[2];  // ↳ Initialisiert planted mit new bool[2]
    internal void LeaveTracks(WindField field,float time,bool soft)  // ↳ Definiert die Aktion LeaveTracks
    {  // ↳ Beginn von LeaveTracks
        for(int i=0;i<2;i++){  // ↳ Wiederholt den Schritt, solange i<2
            var side=sides[i];  // ↳ Initialisiert side mit sides[i]
            bool landing=!planted[i]&&side.Stance;  // ↳ Initialisiert landing mit !planted[i]&&side.Stance
            planted[i]=side.Stance;  // ↳ Setzt planted[i] auf side.Stance
            if(!landing||!soft)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !landing||!soft
            var pose=Transform*side.Boot.Transform;  // ↳ Initialisiert pose mit Transform*side.Boot.Transform
            var sole=pose*new Vector3(0,-.091f,.061f);  // ↳ Initialisiert sole mit pose*new Vector3(0,-.091f,.061f)
            float support=floor!.Contact(sole.X,sole.Z);  // ↳ Initialisiert support mit floor!.Contact(sole.X,sole.Z)
            if(Math.Abs(support-sole.Y)<.029f)field.Print(sole,pose.Basis.Z,time);  // ↳ Gibt sole aus, falls Math.Abs(support-sole.Y)<.029f
        }  // ↳ Ende von Zählschleife
    }  // ↳ Ende von LeaveTracks

    WorldView? floor;  // ↳ Legt floor vom Typ WorldView? an
    bool details;  // ↳ Legt details vom Typ bool an
    bool waterDetail;  // ↳ Legt waterDetail vom Typ bool an
    internal void Place(WorldView world,Vector3 position){  // ↳ Definiert die Aktion Place
        floor=world;  // ↳ Setzt floor auf world
        position.Y=float.IsNaN(upstairs)?world.WalkingHeight(position.X,position.Z):upstairs;  // ↳ Oben im Eigenheim trägt der Boden des Geschosses, sonst das Gelände (BP-021.31).
        Position=position;  // ↳ Setzt Position auf position
        float squared=world.Eye.Position.DistanceSquaredTo(position);  // ↳ Initialisiert squared mit world.Eye.Position.DistanceSquaredTo…
        details=squared<22*22;  // ↳ Setzt details auf squared<22*22
        waterDetail=squared<42*42;  // ↳ Setzt waterDetail auf squared<42*42
    }  // ↳ Ende von Place
    float LocalFloor(Vector3 point){  // ↳ Definiert LocalFloor mit Rückgabetyp float
        var p=Position+Basis*point;  // ↳ Initialisiert p mit Position+Basis*point
        return floor==null?0:SeatFloor(floor.Contact(p.X,p.Z)-Position.Y);  // ↳ Liefert je nach floor==null entweder 0 oder SeatFloor(floor…
    }  // ↳ Ende von LocalFloor
    static readonly Vector3[] shoeEdge=BootEdge();  // ↳ Beide Schuhränder teilen ihre Abtastpunkte unabhängig von Farbe und Figur.
    static Vector3[] BootEdge(){  // ↳ Die unteren Ringe von Sohle und Absatz aus der Garderobe abbilden.
        var samples=new Vector3[32];  // ↳ Jeweils sechzehn Seiten wie beim Aufbau des Lederschuhs.
        for(int i=0;i<16;i++){  // ↳ Seitliche Auflage auch bei gedrehtem Fuß auf schrägem Boden erfassen.
            float a=Mathf.Tau*i/16,x=.058f*Mathf.Sin(a),z=Mathf.Cos(a);  // ↳ Die Halbachsen sind in Metern angegeben.
            samples[i]=new(x,-.091f,.061f+.137f*z);  // ↳ Vom Ballen bis zur abgerundeten Spitze.
            samples[i+16]=new(x,-.091f,-.025f+.051f*z);  // ↳ Der breitere Absatz hat an der Ferse eine zweite Kontaktkante.
        }  // ↳ Ende des Schuhprofils.
        return samples;  // ↳ Ein gemeinsames unveränderliches Profil genügt für alle Schritte.
    }  // ↳ Ende von BootEdge.
    Basis FootSupport(ref Vector3 ankle,float yaw,float toe){  // ↳ Definiert FootSupport mit Rückgabetyp Basis
        Basis facing=Twist(yaw);  // ↳ Initialisiert facing mit Twist(yaw)
        if(floor==null)return facing*Pitch(toe);  // ↳ Liefert facing*Pitch(toe), falls floor==null
        var heel=ankle-facing.Z*.076f;  // ↳ Initialisiert heel mit ankle-facing.Z*.076f
        var tip=ankle+facing.Z*.198f;  // ↳ Initialisiert tip mit ankle+facing.Z*.198f
        float behind=LocalFloor(heel),ahead=LocalFloor(tip);  // ↳ Legt behind, ahead vom Typ float an
        float incline=Math.Clamp(MathF.Atan2(behind-ahead,.274f),-.45f,.45f);  // ↳ Initialisiert incline mit den begrenzten Wert aus (MathF.Atan2(behind-ahead,.274f),-.45f,…
        float bank=details?Math.Clamp(MathF.Atan2(LocalFloor(ankle+facing.X*.07f)-LocalFloor(ankle-facing.X*.07f),.14f),-.29f,.29f):0;  // ↳ Initialisiert bank mit je nach details entweder Math.Clamp(MathF… oder 0
        var pose=facing*Roll(bank)*Pitch(incline+toe);  // ↳ Initialisiert pose mit facing*Roll(bank)*Pitch(incline+toe)
        float support=Math.Max(behind-(pose*new Vector3(0,-.091f,-.076f)).Y,  // ↳ Initialisiert support mit den größeren Wert aus (behind-(pose*new Vector3(0,-.091f,-.076f)…
                               ahead-(pose*new Vector3(0,-.091f,.198f)).Y);  // ↳ Übergibt ahead-(pose*new Vector3(0,-.091f,.198f)).Y
        var body=Transform;  // ↳ Nur einmal die Weltlage lesen, anstatt sie für jede Schuhkante abzufragen.
        if(details&&!floor.PlainStep(body*ankle)){  // ↳ Nahe der Kamera zählt auch der seitliche Überstand des tatsächlichen Schuhs.
            support=float.NegativeInfinity;  // ↳ Der erste Kontakt der gedrehten Sohle legt die Auflagehöhe fest.
            foreach(var rim in shoeEdge){  // ↳ Nach dem Abrollen und Neigen ist die Projektion gegenüber der nackten Fußachse versetzt.
                var point=pose*rim;  // ↳ Die Sohle benutzt dieselbe Drehung wie das sichtbare Modell.
                var sample=body*(ankle+point);support=Math.Max(support,SeatFloor(floor.Contact(sample.X,sample.Z)-body.Origin.Y)-point.Y);  // ↳ Alle Konturpunkte müssen über dem Untergrund liegen.
            }  // ↳ Ende der Sohlenauflage.
        }  // ↳ In der Ferne genügen weiterhin Absatz und Spitze.
        ankle.Y+=Math.Clamp(support-.091f-RollContact(toe).Y,-.15f,.17f);  // ↳ Die Schritthöhe und die Übergabe beim Absetzen bleiben erhalten.
        return pose;  // ↳ Liefert pose
    }  // ↳ Ende von FootSupport
}  // ↳ Ende von Person

public partial class Person  // ↳ Definiert die Klasse Person
{  // ↳ Beginn von Person
    static readonly Color Sparkle=new("e1faff"),Stream=new("86c7d9"),Splash=new("c3e6ee"),  // ↳ Legt Sparkle, Stream, Splash, Kernel, Clay, Earth vom Typ Color an
        Kernel=new("e8bd6d"),Clay=new("895738"),Earth=new("5e3b27");  // ↳ Ergänzt das Feld Sparkle
    internal decimal Dose;  // ↳ Legt Dose vom Typ decimal an
    internal float Phase {get;private set;}  // ↳ Definiert die Eigenschaft Phase vom Typ float
    internal int Specks=>spray?.VisibleInstanceCount??0;  // ↳ Specks liefert spray?.VisibleInstan… oder ersatzweise 0
    internal int Splashes {get;private set;}  // ↳ Definiert die Eigenschaft Splashes vom Typ int
    internal float SplashHeight {get;private set;}  // ↳ Definiert die Eigenschaft SplashHeight vom Typ float
    internal Vector3 FirstDrop {get;private set;}  // ↳ Definiert die Eigenschaft FirstDrop vom Typ Vector3
    MultiMesh? spray;  // ↳ Legt spray vom Typ MultiMesh? an
    // At most one extra draw per active worker. No simulated time, random state,
    // free-running emitters or stock changes live in this visual layer.
    void PrepareSpray(){  // ↳ Definiert die Aktion PrepareSpray
        var grain=new Skin();grain.Dot("ffffff",0,0,0,10,10,10,5);  // ↳ Initialisiert grain mit ein neues Objekt vom Typ Skin
        spray=new MultiMesh{  // ↳ Setzt spray auf ein neues Objekt vom Typ MultiMesh
            TransformFormat=MultiMesh.TransformFormatEnum.Transform3D,UseColors=true,  // ↳ Setzt TransformFormat auf MultiMesh.TransformFormatEnum.Transform3D
            Mesh=grain.Bake(new StandardMaterial3D{VertexColorUseAsAlbedo=true,VertexColorIsSrgb=true,Roughness=.46f}),  // ↳ Setzt Mesh auf grain.Bake(new StandardMaterial3D{VertexCo…
            InstanceCount=144,VisibleInstanceCount=0  // ↳ Setzt InstanceCount auf 144
        };  // ↳ Ende von Anfangswerte
        AddChild(new MultiMeshInstance3D{Name="Handarbeit",Multimesh=spray,  // ↳ Hängt new MultiMeshInstance3D{Name… in den Szenenbaum ein
            CastShadow=GeometryInstance3D.ShadowCastingSetting.Off,CustomAabb=new Aabb(-1,-.45f,-.5f,2,2.4f,2.6f)});  // ↳ Setzt CastShadow auf GeometryInstance3D.ShadowCastingSetting…
    }  // ↳ Ende von PrepareSpray

    void SurfaceAction(string action,float p,float envelope){  // ↳ Definiert die Aktion SurfaceAction
        Phase=p;Splashes=0;SplashHeight=0;  // ↳ Setzt Phase auf p
        bool pour=(action is "water" or "hen_water" or "store")&&change<0;  // ↳ Initialisiert pour mit (action is "water" or "hen_water" or…
        bool fill=action=="fill"&&change>0&&atTap;  // ↳ Initialisiert fill mit action=="fill"&&change>0&&atTap
        bool earth=action=="hoe",seed=action=="sow",compost=action=="feed";  // ↳ Legt earth, seed, compost vom Typ bool an
        if(!(pour||fill?waterDetail:details)||(!earth&&!pour&&!seed&&!compost&&!fill)||envelope<.34f){  // ↳ Führt den Zweig aus, wenn !(pour||fill?waterDetail:details)||…
            if(spray!=null&&Specks>0)spray.VisibleInstanceCount=0;  // ↳ Setzt spray.VisibleInstanceCount auf 0, falls spray!=null&&Specks>0
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung !(pour||fill?waterDetail:details…
        if(spray==null)PrepareSpray();  // ↳ Ruft PrepareSpray auf, falls spray==null
        int count=0;  // ↳ Initialisiert count mit 0
        void Bead(Vector3 at,Vector3 velocity,float size,float stretch,Color tint){  // ↳ Definiert die lokale Funktion Bead
            if(count>=spray!.InstanceCount)return;  // ↳ Beendet den Aufruf, falls count>=spray!.InstanceCount
            Basis axes=Upright(velocity.Normalized());  // ↳ Initialisiert axes mit Upright(velocity.Normalized())
            if(count==0)FirstDrop=at;  // ↳ Setzt FirstDrop auf at, falls count==0
            spray.SetInstanceTransform(count,new Transform3D(new Basis(axes.X*size,axes.Y*stretch,axes.Z*size),at));  // ↳ Ruft spray.SetInstanceTransform auf
            spray.SetInstanceColor(count++,tint);  // ↳ Ruft spray.SetInstanceColor auf
        }  // ↳ Ende von Bead
        if(fill&&Flowing(p,true)){  // ↳ Führt den Zweig aus, wenn fill&&Flowing(p,true)
            var end=FillSurface;  // ↳ Initialisiert end mit FillSurface
            // Even while taking a step the water starts at the fixed brass lip.
            Impact=Position+Basis*end;  // ↳ Setzt Impact auf Position+Basis*end
            for(int n=0;n<29;n++){  // ↳ Wiederholt den Schritt, solange n<29
                float u=(n+(p*18%1))/29;  // ↳ Initialisiert u mit (n+(p*18%1))/29
                var flow=source.Lerp(end,u);  // ↳ Initialisiert flow mit source.Lerp(end,u)
                flow.Y=Mathf.Lerp(source.Y,end.Y,u*(.29f+.71f*u));  // ↳ Setzt flow.Y auf Mathf.Lerp(source.Y,end.Y,u*(.29f+.71f*u))
                float r=(1.39f-u*.31f)*Math.Clamp(MathF.Sqrt(change*.5f),.47f,1);  // ↳ Initialisiert r mit (1.39f-u*.31f)*Math.Clamp(MathF.Sqrt…
                Bead(flow,(end-source).Normalized(),r,1.47f,n%7==0?Sparkle:Stream);  // ↳ Ruft Bead auf
            }  // ↳ Ende von Zählschleife
        }else if(pour&&Flowing(p,false)&&action=="store"&&atTap){  // ↳ Ende von Bedingung fill&&Flowing(p,true)
            // The bowl's strainer sits below the rim. Solve a falling arc from
            // the tilted rose to it, independently of the direction of the door.
            var start=can.Transform*RoseTip;  // ↳ Initialisiert start mit can.Transform*RoseTip
            var end=source-Up*.024f;  // ↳ Initialisiert end mit source-Up*.024f
            float duration=MathF.Sqrt(Math.Max(.01f,start.Y-end.Y)/4.905f);  // ↳ Initialisiert duration mit MathF.Sqrt(Math.Max(.01f,start.Y-end.Y)/4…
            Impact=Position+Basis*end;  // ↳ Setzt Impact auf Position+Basis*end
            for(int i=0;i<8;i++){  // ↳ Wiederholt den Schritt, solange i<8
                var hole=can.Transform*Nozzle(i);  // ↳ Initialisiert hole mit can.Transform*Nozzle(i)
                var fan=new Vector3(Port(i).X,0,Port(i).Y)*1.21f;  // ↳ Initialisiert fan mit new Vector3(Port(i).X,0,Port(i).Y)*1.21f
                var velocity=(end+fan-hole)/duration+Up*(4.905f*duration);  // ↳ Initialisiert velocity mit (end+fan-hole)/duration+Up*(4…
                for(int j=0;j<10;j++){  // ↳ Wiederholt den Schritt, solange j<10
                    float u=(j+(p*6.79f+.37f*i)%1)/10;  // ↳ Initialisiert u mit (j+(p*6.79f+.37f*i)%1)/10
                    float t=u*duration;  // ↳ Initialisiert t mit u*duration
                    var point=hole+velocity*t-Up*(4.905f*t*t);  // ↳ Initialisiert point mit hole+velocity*t-Up*(4.905f*t*t)
                    Bead(point,velocity-Up*(9.81f*t),.65f,1.81f,(i+j)%3==0?Sparkle:Stream);  // ↳ Ruft Bead auf
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Zählschleife
        }else if(pour&&Flowing(p,false)){  // ↳ Ende von Bedingung pour&&Flowing(p,false)&&action=…
            Vector3 centre=default;  // ↳ Initialisiert centre mit default
            float force=PourStrength;  // ↳ Initialisiert force mit PourStrength
            int jets=Math.Clamp(2+(int)MathF.Ceiling(13*force),3,15);  // ↳ Initialisiert jets mit den begrenzten Wert aus (2+(int)MathF.Ceiling(13*force),3,15)
            for(int i=0;i<jets;i++){  // ↳ Wiederholt den Schritt, solange i<jets
                var port=Port(i);  // ↳ Initialisiert port mit Port(i)
                float r=port.Length()/.0435f;  // ↳ Initialisiert r mit port.Length()/.0435f
                var fan=new Vector3(port.X,0,port.Y)/.0435f;  // ↳ Initialisiert fan mit new Vector3(port.X,0,port.Y)/.0435f
                var source=can.Transform*Nozzle(i);  // ↳ Initialisiert source mit can.Transform*Nozzle(i)
                // Ballistic arcs start at holes of the moving rose. Use the
                // terrain height at impact to solve flight time twice on slopes.
                var velocity=Front*((glassVisit?1.35f:.91f)+MathF.Min(.28f,(float)Dose*.02f))+fan*(.21f+.32f*force)-Up*.47f;  // ↳ Initialisiert velocity mit Front*((glassVisit?1.35f:.91f)+MathF.Min(…
                float TimeTo(float y)=>(velocity.Y+MathF.Sqrt(velocity.Y*velocity.Y+  // ↳ Definiert die lokale Funktion TimeTo
                    19.62f*MathF.Max(.002f,source.Y-y)))/9.81f;  // ↳ Verknüpft die Teilausdrücke mit *
                float duration=TimeTo(LocalFloor(source)+.009f);  // ↳ Initialisiert duration mit TimeTo(LocalFloor(source)+.009f)
                var target=source+velocity*duration;  // ↳ Initialisiert target mit source+velocity*duration
                duration=TimeTo(LocalFloor(target)+.009f);  // ↳ Setzt duration auf TimeTo(LocalFloor(target)+.009f)
                target=source+velocity*duration;  // ↳ Setzt target auf source+velocity*duration
                target.Y=LocalFloor(target)+.009f;  // ↳ Setzt target.Y auf LocalFloor(target)+.009f
                centre+=target;  // ↳ Ergänzt centre um target
                float age=(p*5.62f+.618f*i)%1;  // ↳ Initialisiert age mit (p*5.62f+.618f*i)%1
                for(int j=0;j<7;j++){  // ↳ Wiederholt den Schritt, solange j<7
                    float u=(j+age)/7;  // ↳ Initialisiert u mit (j+age)/7
                    float seconds=u*duration;  // ↳ Initialisiert seconds mit u*duration
                    var point=source+velocity*seconds-Up*(4.905f*seconds*seconds);  // ↳ Initialisiert point mit source+velocity*seconds-Up*(4…
                    var dir=velocity-Up*(9.81f*seconds);  // ↳ Initialisiert dir mit velocity-Up*(9.81f*seconds)
                    Bead(point,dir,(.31f+.17f*force)+.13f*r,(1.27f+.85f*force)-.61f*u,(i+j)%3==0?Sparkle:Stream);  // ↳ Ruft Bead auf
                }  // ↳ Ende von Zählschleife
                // The rebound inherits part of the incident speed. The second
                // ground sample drops the bead as soon as it meets a ridge.
                float incident=9.81f*duration-velocity.Y;  // ↳ Initialisiert incident mit 9.81f*duration-velocity.Y
                float lift=incident*(.089f+.071f*force+.112f*r);  // ↳ Initialisiert lift mit incident*(.089f+.071f*force+.112f*r)
                var rebound=fan*(.21f+.14f*incident)+Up*lift;  // ↳ Initialisiert rebound mit fan*(.21f+.14f*incident)+Up*lift
                float time=age*(lift/4.905f);  // ↳ Initialisiert time mit age*(lift/4.905f)
                var sprayAt=target+rebound*time-Up*(4.905f*time*time);  // ↳ Initialisiert sprayAt mit target+rebound*time-Up*(4.905f*time*time)
                float above=sprayAt.Y-LocalFloor(sprayAt);  // ↳ Initialisiert above mit sprayAt.Y-LocalFloor(sprayAt)
                if(above>.003f){  // ↳ Führt den Zweig aus, wenn above>.003f
                    float size=(.78f-.28f*r)*(1-.56f*age);  // ↳ Initialisiert size mit (.78f-.28f*r)*(1-.56f*age)
                    Bead(sprayAt,rebound-Up*(9.81f*time),size,size*(1.22f+.24f*age),Splash);  // ↳ Ruft Bead auf
                    Splashes++;  // ↳ Erhöht Splashes um eins
                    SplashHeight=Math.Max(SplashHeight,above);  // ↳ Setzt SplashHeight auf den größeren Wert aus (SplashHeight,above)
                }  // ↳ Ende von Bedingung above>.003f
            }  // ↳ Ende von Zählschleife
            centre/=jets;centre.Y=LocalFloor(centre)+.009f;  // ↳ Teilt centre durch jets
            Impact=Position+Basis*centre;  // ↳ Setzt Impact auf Position+Basis*centre
        }else if(!pour&&!fill){  // ↳ Ende von Bedingung pour&&Flowing(p,false)
            // Two contacts a stroke cycle. In sowing, wait for the fingers to leave the packet.
            float cycle=(2*p)%1;  // ↳ Initialisiert cycle mit (2*p)%1
            var point=earth?hoe.Position:sides[0].Grip-Up*.021f;  // ↳ Initialisiert point mit je nach earth entweder hoe.Position oder sides[0].Grip-Up*…
            for(int i=0;i<24;i++){  // ↳ Wiederholt den Schritt, solange i<24
                float t=(cycle-(earth?.40f:seed?.692f:.32f)-i*.0041f)/(earth?.34f:.24f);  // ↳ Initialisiert t mit (cycle-(earth?.40f:seed?.692f:.32f)-i*…
                if(t<0||t>=1)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls t<0||t>=1
                float a=i*2.399963f;  // ↳ Initialisiert a mit i*2.399963f
                var scatter=new Vector3(MathF.Cos(a),0,MathF.Sin(a))*(.105f+.008f*i);  // ↳ Initialisiert scatter mit new Vector3(MathF.Cos(a),0,MathF.Sin(a))*(…
                var target=point+scatter+(earth?-Front:Front)*.095f;  // ↳ Initialisiert target mit point+scatter+(earth?-Front:Front)*.095f
                target.Y=LocalFloor(target)+.014f;  // ↳ Setzt target.Y auf LocalFloor(target)+.014f
                if(earth){point.Y=target.Y+.025f;point.Z=.859f;}  // ↳ Führt den Zweig aus, wenn earth
                var at=point.Lerp(target,t);  // ↳ Initialisiert at mit point.Lerp(target,t)
                at.Y+=(earth?.101f:seed?.038f:.061f)*MathF.Sin(MathF.PI*t);  // ↳ Ergänzt at.Y um (earth?.101f:seed?.038f:.061f…
                float sz=(seed?.63f:1.55f)*(.72f+.08f*(i%7))*Smooth((1-t)*5);  // ↳ Initialisiert sz mit (seed?.63f:1.55f)*(.72f+.08f*(i%7))*Smooth…
                Bead(at,scatter,sz,sz*1.6f,seed?Kernel:i%2==0?Clay:Earth);  // ↳ Ruft Bead auf
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Bedingung !pour&&!fill
        spray!.VisibleInstanceCount=count;  // ↳ Setzt spray!.VisibleInstanceCount auf count
    }  // ↳ Ende von SurfaceAction
}  // ↳ Ende von Person
