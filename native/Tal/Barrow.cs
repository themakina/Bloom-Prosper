using Godot;  // ↳ Importiert Godot

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Person  // ↳ Definiert die Klasse Person
{  // ↳ Beginn von Person
    // One cached frame and one tyre per model. The wooden tub is built from
    // individual weathered slats, with a steel support frame and brass fixings.
    sealed partial class Skin  // ↳ Definiert die Klasse Skin
    {  // ↳ Beginn von Skin
        void Panel(string paint,Vector3 a,Vector3 b,Vector3 c,Vector3 d)  // ↳ Definiert die Aktion Panel
        {  // ↳ Beginn von Panel
            var colour=Paint(paint);  // ↳ Initialisiert colour mit Paint(paint)
            Vector3 normal=(b-a).Cross(c-a).Normalized();  // ↳ Initialisiert normal mit (b-a).Cross(c-a).Normalized()
            int j=coords.Count;  // ↳ Initialisiert j mit coords.Count
            coords.Add(a*.001f);coords.Add(b*.001f);coords.Add(c*.001f);coords.Add(d*.001f);  // ↳ Ergänzt a*.001f in coords
            for(int i=0;i<4;i++){normals.Add(normal);colors.Add(colour);}  // ↳ Wiederholt den Schritt, solange i<4
            indices.Add(j);indices.Add(j+2);indices.Add(j+1);  // ↳ Ergänzt j in indices
            indices.Add(j);indices.Add(j+3);indices.Add(j+2);  // ↳ Ergänzt j in indices
        }  // ↳ Ende von Panel

        // A trapezoidal board defined by its centre plane and its actual thickness.
        void Slat(string paint,Vector3 a,Vector3 b,Vector3 c,Vector3 d,float thickness)  // ↳ Definiert die Aktion Slat
        {  // ↳ Beginn von Slat
            var n=(b-a).Cross(c-a).Normalized()*thickness*.5f;  // ↳ Initialisiert n mit (b-a).Cross(c-a).Normalized()*thickness*…
            Panel(paint,a+n,b+n,c+n,d+n);  // ↳ Ruft Panel auf
            Panel(paint,a-n,d-n,c-n,b-n);  // ↳ Ruft Panel auf
            Panel("704528",a+n,a-n,b-n,b+n);  // ↳ Ruft Panel auf
            Panel("916138",b+n,b-n,c-n,c+n);  // ↳ Ruft Panel auf
            Panel("dca263",c+n,c-n,d-n,d+n);  // ↳ Ruft Panel auf
            Panel("825229",d+n,d-n,a-n,a+n);  // ↳ Ruft Panel auf
        }  // ↳ Ende von Slat

        public void Tub()  // ↳ Definiert die Aktion Tub
        {  // ↳ Beginn von Tub
            const string Steel="34534d", Worn="6f8980", Oak="916039";  // ↳ Legt Steel, Worn, Oak vom Typ string an
            for(int i=-2;i<=2;i++){  // ↳ Wiederholt den Schritt, solange i<=2
                float x=i*89;  // ↳ Initialisiert x mit i*89
                Slat(i%2==0?Oak:"a67141",new(x-44,467,-227),new(x+44,467,-227),  // ↳ Ruft Slat auf
                    new(x+44,467,319),new(x-44,467,319),29);  // ↳ Übergibt new(x+44,467,319)
            }  // ↳ Ende von Zählschleife
            foreach(int s in new[]{-1,1}){  // ↳ Verarbeitet jedes s aus new[]{-1,1}
                // Tapered horizontal boards. The front is broader at the lip.
                for(int j=0;j<3;j++){  // ↳ Wiederholt den Schritt, solange j<3
                    int y=457+j*71,x=s*(223+j*25),z=-226-j*26;  // ↳ Legt y, x, z vom Typ int an
                    int nx=x+s*24;  // ↳ Initialisiert nx mit x+s*24
                    string paint=j switch{0=>"995328",1=>"b4723c",_=>"ba7f48"};  // ↳ Initialisiert paint mit den passenden Fall für j
                    Slat(paint,new(x,y,z),new(x,y,93-z),new(nx,y+68,118-z),new(nx,y+68,z-25),19);  // ↳ Ruft Slat auf
                    float end=s<0?z:93-z,nextEnd=s<0?z-25:118-z;  // ↳ Legt end, nextEnd vom Typ float an
                    float w=MathF.Abs(x),u=MathF.Abs(nx);  // ↳ Legt w, u vom Typ float an
                    Slat(paint,new(-w,y,end),new(w,y,end),new(u,y+68,nextEnd),new(-u,y+68,nextEnd),18);  // ↳ Ruft Slat auf
                    for(int k=0;k<3;k++){  // ↳ Wiederholt den Schritt, solange k<3
                        int h=k*16+11;  // ↳ Initialisiert h mit k*16+11
                        float dx=s*(11+.34f*h)+x;  // ↳ Initialisiert dx mit s*(11+.34f*h)+x
                        Rod(k%2==0?"cb9053":"98592e",new(dx,y+h,z+55+k*29),new(dx,y+h+1,231-k*57),1.25f);  // ↳ Ruft Rod auf
                    }  // ↳ Ende von Zählschleife
                }  // ↳ Ende von Zählschleife
                // Front fork, axle bolts and the feet just behind the load.
                var shaft=new Vector3(s*183,425,-194);  // ↳ Initialisiert shaft mit ein neues Objekt vom Typ Vector3
                Rod(Oak,new(s*260,644,-676),shaft,23,26);  // ↳ Ruft Rod auf
                Rod("573929",new(s*260,645,-677),new(s*237,580,-532),25,25);  // ↳ Ruft Rod auf
                Rod(Copper,new(s*237,580,-532),new(s*235,576,-523),26);  // ↳ Ruft Rod auf
                Rod(Steel,shaft,new(s*108,395,192),24);  // ↳ Ruft Rod auf
                Rod(Steel,new(s*108,395,192),new(s*73,182,505),24,21);  // ↳ Ruft Rod auf
                Rod(Worn,new(s*85,182,505),new(s*101,182,505),16);  // ↳ Ruft Rod auf
                Curve(Steel,17,shaft,new(s*198,17,-205),new(s*198,17,-94),new(s*155,405,85));  // ↳ Ruft Curve auf
                Rod(Steel,new(s*192,167,-202),new(-s*145,393,12),11);  // ↳ Ruft Rod auf
                foreach(int dir in new[]{-1,1}){  // ↳ Verarbeitet jedes dir aus new[]{-1,1}
                    var basePoint=new Vector3(s*232,451,45+dir*235);  // ↳ Initialisiert basePoint mit ein neues Objekt vom Typ Vector3
                    var rimPoint=new Vector3(s*306,669,45+dir*310);  // ↳ Initialisiert rimPoint mit ein neues Objekt vom Typ Vector3
                    Rod(Steel,basePoint,rimPoint,14);  // ↳ Ruft Rod auf
                    foreach(float t in new[]{.17f,.49f,.81f}){  // ↳ Verarbeitet jedes t aus new[]{.17f,.49f,.81f}
                        var bolt=basePoint.Lerp(rimPoint,t);  // ↳ Initialisiert bolt mit basePoint.Lerp(rimPoint,t)
                        Dot(Copper,bolt.X+s*14,bolt.Y,bolt.Z,6,9,9);  // ↳ Ruft Dot auf
                    }  // ↳ Ende von Schleife über new[]{.17f,.49f,.81f}
                }  // ↳ Ende von Schleife über new[]{-1,1}
                Rod(Worn,new(s*300,668,-307),new(s*300,668,400),9);  // ↳ Ruft Rod auf
                Rod(Worn,new(-302,668,s<0?-307:400),new(302,668,s<0?-307:400),9);  // ↳ Ruft Rod auf
            }  // ↳ Ende von Schleife über new[]{-1,1}
            foreach(int z in new[]{-187,154})Rod(Steel,new(-242,435,z),new(242,435,z),23);  // ↳ Verarbeitet jedes z aus new[]{-187,154}
            Rod(Steel,new(-88,182,505),new(88,182,505),24);  // ↳ Ruft Rod auf
        }  // ↳ Ende von Tub

        public void Tyre()  // ↳ Definiert die Aktion Tyre
        {  // ↳ Beginn von Tyre
            // Profile revolves around the axle. Ribs and spokes turn with the tyre.
            Loft("282c29",32,Roll(MathF.PI/2),Vector3.Zero,  // ↳ Ruft Loft auf
                [new(-42,123,123),new(-48,146,146),new(-34,173,173),new(0,180,180),  // ↳ Übergibt [new(-42,123,123),new(-48,146,146),new(-34…
                 new(34,173,173),new(48,146,146),new(42,123,123),new(-42,123,123)],false);  // ↳ Ergänzt die Argumente von Loft
            Loft("ba7941",32,Roll(MathF.PI/2),Vector3.Zero,  // ↳ Ruft Loft auf
                [new(-39,105,105),new(-41,129,129),new(41,129,129),new(39,105,105),new(-39,105,105)],false);  // ↳ Übergibt [new(-39,105,105),new(-41,129,129),new(41…
            for(int n=0;n<24;n++){  // ↳ Wiederholt den Schritt, solange n<24
                var turn=Pitch(MathF.Tau*n/24);  // ↳ Initialisiert turn mit Pitch(MathF.Tau*n/24)
                Rod("434844",turn*new Vector3(-30,173,5),turn*new Vector3(30,173,-6),6);  // ↳ Ruft Rod auf
                if(n%3==0)Rod("c49158",turn*new Vector3(0,18,0),turn*new Vector3(0,119,0),9,7);  // ↳ Ruft Rod auf, falls n%3==0
            }  // ↳ Ende von Zählschleife
            Rod("965733",new(-44,0,0),new(44,0,0),41);  // ↳ Ruft Rod auf
            Rod("c8975d",new(-49,0,0),new(49,0,0),32);  // ↳ Ruft Rod auf
        }  // ↳ Ende von Tyre
    }  // ↳ Ende von Skin

    const float Radius=.182f, Offset=.745f;  // ↳ Legt Radius, Offset vom Typ float an
    static readonly Vector3 Axle=new(0,Radius,.505f);  // ↳ Initialisiert Axle mit eine neue Instanz mit (0,Radius,.505f)
    static ArrayMesh? cartMesh,rimMesh;  // ↳ Legt cartMesh, rimMesh vom Typ ArrayMesh? an
    Node3D? cart;  // ↳ Legt cart vom Typ Node3D? an
    Node3D frame=null!,tyre=null!,extraBasket=null!;  // ↳ Legt frame, tyre, extraBasket vom Typ Node3D an
    MeshInstance3D extraCargo=null!;  // ↳ Initialisiert extraCargo mit null!
    bool barrow;  // ↳ Legt barrow vom Typ bool an
    internal bool gatherAtBed;  // ↳ Legt gatherAtBed vom Typ bool an
    int secondCount;  // ↳ Legt secondCount vom Typ int an
    float groundOffset,clearTurn;  // ↳ Legt groundOffset, clearTurn vom Typ float an

    // Ground origin at the centre, local +Z towards the tyre. 0.62 × 1.41 m.
    public static Node3D ParkedBarrow()  // ↳ Definiert ParkedBarrow mit Rückgabetyp Node3D
    {  // ↳ Beginn von ParkedBarrow
        if(cartMesh==null||rimMesh==null){  // ↳ Führt den Zweig aus, wenn cartMesh==null||rimMesh==null
            var surface=wool??=Tailoring();  // ↳ Initialisiert surface mit wool??=Tailoring()
            var timber=new Skin{Surface=Finish.Wood};timber.Tub();cartMesh=timber.Bake(surface);  // ↳ Initialisiert timber mit ein neues Objekt vom Typ Skin
            var tyreSkin=new Skin{Surface=Finish.Steelwork};tyreSkin.Tyre();rimMesh=tyreSkin.Bake(surface);  // ↳ Initialisiert tyreSkin mit ein neues Objekt vom Typ Skin
        }  // ↳ Ende von Bedingung cartMesh==null||rimMesh==null
        var model=new Node3D{Name="Schubkarre"};  // ↳ Initialisiert model mit ein neues Objekt vom Typ Node3D
        model.AddChild(new MeshInstance3D{Name="Mulde",Mesh=cartMesh});  // ↳ Hängt new MeshInstance3D{Name="Mulde"… in den Szenenbaum ein
        model.AddChild(new MeshInstance3D{Name="Rad",Mesh=rimMesh,Position=Axle});  // ↳ Hängt new MeshInstance3D{Name="Rad"… in den Szenenbaum ein
        return model;  // ↳ Liefert model
    }  // ↳ Ende von ParkedBarrow

    public void Barrow(bool pushing,WayMap? map=null)  // ↳ Definiert die Aktion Barrow
    {  // ↳ Beginn von Barrow
        barrow=pushing;  // ↳ Setzt barrow auf pushing
        if(!pushing){  // ↳ Führt den Zweig aus, wenn !pushing
            if(cart!=null)cart.Visible=false;  // ↳ Setzt cart.Visible auf false, falls cart!=null
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung !pushing
        if(cart==null){  // ↳ Führt den Zweig aus, wenn cart==null
            cart=ParkedBarrow();AddChild(cart);  // ↳ Setzt cart auf ParkedBarrow()
            frame=cart.GetChild<Node3D>(0);tyre=cart.GetChild<Node3D>(1);  // ↳ Setzt frame auf cart.GetChild<Node3D>(0)
            extraBasket=new MeshInstance3D{Name="Zusatzkorb",Mesh=((MeshInstance3D)basket).Mesh};  // ↳ Setzt extraBasket auf ein neues Objekt vom Typ MeshInstance3D
            extraCargo=new MeshInstance3D{Name="Zusatzladung"};  // ↳ Setzt extraCargo auf ein neues Objekt vom Typ MeshInstance3D
            extraBasket.AddChild(extraCargo);cart.AddChild(extraBasket);  // ↳ Hängt extraCargo in den Szenenbaum ein
        }  // ↳ Ende von Bedingung cart==null
        cart.Visible=true;  // ↳ Setzt cart.Visible auf true
        groundOffset=0;  // ↳ Setzt groundOffset auf 0
        if(map!=null){  // ↳ Führt den Zweig aus, wenn map!=null
            Steer(map);  // ↳ Ruft Steer mit map auf
            var contact=Position+Basis*new Vector3(0,0,Offset+Axle.Z);  // ↳ Initialisiert contact mit Position+Basis*new Vector3(0,0,Offset+Axle…
            var cell=new Cell(Mathf.FloorToInt(contact.X),Mathf.FloorToInt(contact.Z));  // ↳ Initialisiert cell mit ein neues Objekt vom Typ Cell
            // Match the raised paving used by WorldView. The tyre may have reached
            // the next cell even while the worker is still on the previous surface.
            groundOffset=(floor?.Contact(contact.X,contact.Z)??(map.Speed(cell)>1.5?.077f:0f))-Position.Y;  // ↳ Setzt groundOffset auf (floor?.Contact(contact.X,contact.Z)??(map…
        }  // ↳ Ende von Bedingung map!=null
    }  // ↳ Ende von Barrow

    int parcelGrams;  // ↳ Gewicht der gerade im Korb sichtbaren Marktware
    internal float WheelLoad=>Math.Clamp(loadedKind=="store"?parcelGrams/(float)Valley.BarrowGrams:loadedUnits/(float)Valley.BarrowLimit,0,1);  // ↳ Bei gewogener Ware das Gewicht verwenden, im Erntekorb die Platzbelegung
    internal void PressGrass(WindField field){  // ↳ Die gemeinsame Karte für Arbeitskräfte und Hofperson beschreiben
        field.Touch(Position,.83f);  // ↳ Die Spur unter der laufenden Person beibehalten
        if(!barrow||cart is not {Visible:true})return;  // ↳ Ein getragener Korb hinterlässt keine Radspur
        var centre=Transform*(cart.Transform*tyre.Position);  // ↳ Die gezeichnete Achse nach Lenkung und Höhenanpassung verwenden
        float load=WheelLoad;  // ↳ Genau die Last der aktuellen Teilfahrt an das Gras weitergeben
        field.Touch(centre-Up*Radius,.64f+.36f*load);  // ↳ Schon der leere Reifen drückt Halme, volle Ladung bis zum Kartenmaximum
    }  // ↳ Das Kontaktfeld übernimmt Rückstellung und Pause
    void Push(float walkMetres,float setDown)  // ↳ Definiert die Aktion Push
    {  // ↳ Beginn von Push
        // Pivot the load around the axle. Rotation follows actual travel, including pauses.
        cart!.Transform=new(Basis.Identity,new Vector3(0,groundOffset,Offset));  // ↳ Setzt cart!.Transform auf eine neue Instanz mit (Basis.Identity,new Vector3(0,groundOffset…
        var tip=Pitch(.215f*(1-setDown)-groundOffset*.85f);  // ↳ Initialisiert tip mit Pitch(.215f*(1-setDown)-groundOffset*.85f)
        frame.Transform=new(tip,Axle-tip*Axle);  // ↳ Setzt frame.Transform auf eine neue Instanz mit (tip,Axle-tip*Axle)
        tyre.Transform=new(Pitch((walkMetres/Radius)%MathF.Tau),Axle);  // ↳ Setzt tyre.Transform auf eine neue Instanz mit (Pitch((walkMetres/Radius)%MathF.Tau),Axle…
        float scale=secondCount>0?.896f:1f;  // ↳ Initialisiert scale mit je nach secondCount>0 entweder .896f oder 1f
        float z=secondCount>0?-.112f:.046f;  // ↳ Initialisiert z mit je nach secondCount>0 entweder -.112f oder .046f
        var basis=Basis.Identity.Scaled(Vector3.One*scale);  // ↳ Initialisiert basis mit Basis.Identity.Scaled(Vector3.One*scale)
        float y=.489f+.139f*scale;  // ↳ Initialisiert y mit .489f+.139f*scale
        basket.Transform=cart.Transform*frame.Transform*new Transform3D(basis,new(0,y,z));  // ↳ Setzt basket.Transform auf cart.Transform*frame.Transform*new…
        extraBasket.Visible=secondCount>0;  // ↳ Setzt extraBasket.Visible auf secondCount>0
        if(extraBasket.Visible)extraBasket.Transform=frame.Transform*new Transform3D(basis,new(0,y,.203f));  // ↳ Setzt extraBasket.Transform auf frame.Transform*new Transform3D(basis,new…, falls extraBasket.Visible
    }  // ↳ Ende von Push

    void Steer(WayMap map)  // ↳ Definiert die Aktion Steer
    {  // ↳ Beginn von Steer
        // The portals are usually half a metre from the wall. Turn the worker
        // and the load together to occupy a clear aisle alongside the entrance.
        var position=Position;  // ↳ Initialisiert position mit Position
        bool Open(float angle){  // ↳ Definiert die lokale Funktion Open
            float dx=MathF.Sin(angle),dz=MathF.Cos(angle);  // ↳ Legt dx, dz vom Typ float an
            // Separating axes of the two rectangles and of each obstacle cell.
            // A corner can clip a rim even when all centre-line probes are clear.
            float ax=MathF.Abs(dx),az=MathF.Abs(dz),cellRadius=(ax+az)*.5f;  // ↳ Legt ax, az, cellRadius vom Typ float an
            bool Clear(float start,float end,float halfWidth){  // ↳ Definiert die lokale Funktion Clear
                float half=(end-start)*.5f;  // ↳ Initialisiert half mit (end-start)*.5f
                float cx=position.X+dx*(start+half),cz=position.Z+dz*(start+half);  // ↳ Legt cx, cz vom Typ float an
                float rx=az*halfWidth+ax*half,rz=ax*halfWidth+az*half;  // ↳ Legt rx, rz vom Typ float an
                for(int x=Mathf.FloorToInt(cx-rx);x<=Mathf.FloorToInt(cx+rx);x++)  // ↳ Wiederholt den Schritt, solange x<=Mathf.FloorToInt(cx+rx)
                for(int z=Mathf.FloorToInt(cz-rz);z<=Mathf.FloorToInt(cz+rz);z++){  // ↳ Wiederholt den Schritt, solange z<=Mathf.FloorToInt(cz+rz)
                    if(map.Free(new Cell(x,z)))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls map.Free(new Cell(x,z))
                    float a=x+.5f-cx,b=z+.5f-cz;  // ↳ Legt a, b vom Typ float an
                    if(MathF.Abs(a*dz-b*dx)<halfWidth+cellRadius&&  // ↳ Liefert false, falls MathF.Abs(a*dz-b*dx)<halfWidth…
                       MathF.Abs(a*dx+b*dz)<half+cellRadius)return false;  // ↳ Verknüpft die Teilausdrücke mit <
                }  // ↳ Ende von Zählschleife
                return true;  // ↳ Liefert true
            }  // ↳ Ende von Clear
            return Clear(.015f,1.28f,.33f)&&Clear(1.24f,1.44f,.11f);  // ↳ Liefert Clear(.015f,1.28f,.33f)&&Clear(1.24f,1.44f…
        }  // ↳ Ende von Open
        float yaw=Rotation.Y;  // ↳ Initialisiert yaw mit Rotation.Y
        clearTurn=0;  // ↳ Setzt clearTurn auf 0
        if(Open(yaw)){  // ↳ Führt den Zweig aus, wenn Open(yaw)
            if(gatherAtBed){  // ↳ Führt den Zweig aus, wenn gatherAtBed
                for(int i=1;i<=8;i++){  // ↳ Wiederholt den Schritt, solange i<=8
                    float a=.1075f*i;  // ↳ Initialisiert a mit .1075f*i
                    if(!Open(yaw+a))break;  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls !Open(yaw+a)
                    clearTurn=a;  // ↳ Setzt clearTurn auf a
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Bedingung gatherAtBed
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung Open(yaw)
        for(int i=1;i<=16;i++){  // ↳ Wiederholt den Schritt, solange i<=16
            float delta=i*Mathf.Pi/16;  // ↳ Initialisiert delta mit i*Mathf.Pi/16
            if(Open(yaw+delta)){Rotation=new(0,yaw+delta,0);return;}  // ↳ Führt den Zweig aus, wenn Open(yaw+delta)
            if(Open(yaw-delta)){Rotation=new(0,yaw-delta,0);return;}  // ↳ Führt den Zweig aus, wenn Open(yaw-delta)
        }  // ↳ Ende von Zählschleife
        // Try the cardinal centre lines of especially narrow passages.
        for(int i=0;i<4;i++)if(Open(i*Mathf.Pi*.5f)){Rotation=new(0,i*Mathf.Pi*.5f,0);return;}  // ↳ Wiederholt den Schritt, solange i<4
    }  // ↳ Ende von Steer
}  // ↳ Ende von Person
