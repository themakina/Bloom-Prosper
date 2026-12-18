using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public static partial class Architecture  // ↳ Definiert die Klasse Architecture
{  // ↳ Beginn von Architecture
    sealed partial class Builder  // ↳ Definiert die Klasse Builder
    {  // ↳ Beginn von Builder
        // Local section in metres. A repeated ring gives a crisp change of
        // normal, a sequence of different radii a soft rolled lip. Work from
        // the underside up and then back into the hollow part.
        void Wheel(Vector3 foot,Color tint,Coat finish,int facets,params (float r,float y)[] section)  // ↳ Definiert die Aktion Wheel
        {  // ↳ Beginn von Wheel
            if(!surfaces.TryGetValue(finish,out var s))surfaces[finish]=s=new();  // ↳ Setzt surfaces[finish] auf s=new(), falls !surfaces.TryGetValue(finish,out var s)
            int stride=facets+1,first=s.position.Count;  // ↳ Legt stride, first vom Typ int an
            float arc=0;  // ↳ Initialisiert arc mit 0
            Vector2 Point(int n)=>new(section[n].r,section[n].y);  // ↳ Definiert die lokale Funktion Point
            for(int k=0;k<section.Length;k++){  // ↳ Wiederholt den Schritt, solange k<section.Length
                var here=Point(k);  // ↳ Initialisiert here mit Point(k)
                var prev=k==0?Vector2.Zero:here-Point(k-1);  // ↳ Initialisiert prev mit je nach k==0 entweder Vector2.Zero oder here-Point(k-1)
                var next=k==section.Length-1?Vector2.Zero:Point(k+1)-here;  // ↳ Initialisiert next mit je nach k==section.Length-1 entweder Vector2.Zero oder Point(k+1)-here
                var tangent=(prev.Normalized()+next.Normalized()).Normalized();  // ↳ Initialisiert tangent mit (prev.Normalized()+next.Normalized())…
                arc+=prev.Length();  // ↳ Ergänzt arc um prev.Length()
                float tone=.91f+.08f*tangent.X+.06f*tangent.Y;  // ↳ Initialisiert tone mit .91f+.08f*tangent.X+.06f*tangent.Y
                for(int i=0;i<=facets;i++){  // ↳ Wiederholt den Schritt, solange i<=facets
                    var spoke=X*Mathf.Cos(Mathf.Tau*i/facets)+Z*Mathf.Sin(Mathf.Tau*i/facets);  // ↳ Initialisiert spoke mit X*Mathf.Cos(Mathf.Tau*i/facets)+Z*Mathf…
                    var normal=spoke*tangent.Y-Y*tangent.X;  // ↳ Initialisiert normal mit spoke*tangent.Y-Y*tangent.X
                    s.Add(origin+basis*(foot+spoke*here.X+Y*here.Y),basis*normal,  // ↳ Ergänzt origin+basis*(foot+spoke*here.X… in s
                        new(i/(float)facets,arc),Tone(tint,tone));  // ↳ Übergibt new(i/(float)facets,arc)
                    if(i==0||k==0||prev.IsZeroApprox())continue;  // ↳ Wechselt zum nächsten Durchlauf, falls i==0||k==0||prev.IsZeroApprox()
                    int f=first+(k-1)*stride+i-1;  // ↳ Initialisiert f mit first+(k-1)*stride+i-1
                    if(section[k-1].r>0){s.indices.Add(f);s.indices.Add(f+1);s.indices.Add(f+stride);}  // ↳ Führt den Zweig aus, wenn section[k-1].r>0
                    if(here.X>0){s.indices.Add(f+1);s.indices.Add(f+stride+1);s.indices.Add(f+stride);}  // ↳ Führt den Zweig aus, wenn here.X>0
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Wheel

        // Chamfered seat and tabletop boards. Run the grain along the long axis
        // through the whole piece, bevel the eight outer edges in the section.
        void Lath(Vector3 centre,Vector3 along,Vector3 across,float depth,Color color)  // ↳ Definiert die Aktion Lath
        {  // ↳ Beginn von Lath
            var n=along.Cross(across).Normalized();  // ↳ Initialisiert n mit along.Cross(across).Normalized()
            float bevel=MathF.Min(.004f,depth*.18f);  // ↳ Initialisiert bevel mit den kleineren Wert aus (.004f,depth*.18f)
            var a=across*.5f;  // ↳ Initialisiert a mit across*.5f
            var b=n*(depth*.5f);  // ↳ Initialisiert b mit n*(depth*.5f)
            var x=a-across.Normalized()*bevel;  // ↳ Initialisiert x mit a-across.Normalized()*bevel
            var y=b-n*bevel;  // ↳ Initialisiert y mit b-n*bevel
            var edge=new[]{a+y,x+b,-x+b,-a+y,-a-y,-x-b,x-b,a-y};  // ↳ Initialisiert edge mit new[]{a+y,x+b,-x+b,-a+y,-a-y,-x-b,x-b,a-y}
            var start=centre-along*.5f;  // ↳ Initialisiert start mit centre-along*.5f
            var end=centre+along*.5f;  // ↳ Initialisiert end mit centre+along*.5f
            for(int i=0;i<8;i++){  // ↳ Wiederholt den Schritt, solange i<8
                var l=edge[i];var r=edge[(i+1)%8];  // ↳ Initialisiert l mit edge[i]
                Panel(Coat.Joinery,color,l+r,start+l,end+l,end+r,start+r);  // ↳ Ruft Panel auf
                Panel(Coat.Joinery,Tone(color,.77f),along,end,end+l,end+r);  // ↳ Ruft Panel auf
                Panel(Coat.Joinery,Tone(color,.77f),-along,start,start+l,start+r);  // ↳ Ruft Panel auf
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Lath

        void BistroSeat(float x,float z,float angle,Color metal)  // ↳ Definiert die Aktion BistroSeat
        {  // ↳ Beginn von BistroSeat
            var previous=basis;var anchor=origin;  // ↳ Initialisiert previous mit basis
            origin+=basis*(X*x+Z*z);  // ↳ Ergänzt origin um basis*(X*x+Z*z)
            basis*=new Basis(Y,angle);  // ↳ Multipliziert basis mit new Basis(Y,angle)
            Color wood=new("b78454");  // ↳ Initialisiert wood mit eine neue Instanz mit ("b78454")
            foreach(int side in new[]{-1,1}){  // ↳ Verarbeitet jedes side aus new[]{-1,1}
                var at=X*(.211f*side);  // ↳ Initialisiert at mit X*(.211f*side)
                var front=at+Z*.187f;  // ↳ Initialisiert front mit at+Z*.187f
                var back=at-Z*.186f;  // ↳ Initialisiert back mit at-Z*.186f
                var hip=at+Y*.421f-Z*.167f;  // ↳ Initialisiert hip mit at+Y*.421f-Z*.167f
                var shoulder=hip+Y*.464f-Z*.102f;  // ↳ Initialisiert shoulder mit hip+Y*.464f-Z*.102f
                Turn(front,hip,.014f,.013f,metal);  // ↳ Ruft Turn auf
                Turn(back-X*.025f*side,at+Y*.421f+Z*.169f-X*.025f*side,.014f,.014f,metal);  // ↳ Ruft Turn auf
                Turn(hip,shoulder,.014f,.013f,metal);  // ↳ Ruft Turn auf
                Turn(hip,at+Y*.421f+Z*.193f,.015f,.014f,metal);  // ↳ Ruft Turn auf
                Turn(at-Z*.006f+Y*.21f-X*.037f*side,at-Z*.006f+Y*.21f+X*.019f*side,.013f,.013f,brass);  // ↳ Ruft Turn auf
                Turn(front,front+Y*.024f,.019f,.018f,shadow);  // ↳ Ruft Turn auf
                Turn(back-X*.025f*side,back-X*.025f*side+Y*.024f,.019f,.018f,shadow);  // ↳ Ruft Turn auf
            }  // ↳ Ende von Schleife über new[]{-1,1}
            Turn(new(-.19f,.14f,-.068f),new(.19f,.14f,-.068f),.01f,.01f,metal);  // ↳ Ruft Turn auf
            for(int i=0;i<7;i++){  // ↳ Wiederholt den Schritt, solange i<7
                float v=i/6f;  // ↳ Initialisiert v mit i/6f
                var p=Y*(.439f+.017f*Mathf.Pow(2*v-1,2))+Z*((v-.5f)*.38f);  // ↳ Initialisiert p mit Y*(.439f+.017f*Mathf.Pow(2*v-1,2))+Z*((v-…
                Lath(p,X*.474f,Z*.056f,.022f,Vary(wood));  // ↳ Ruft Lath auf
            }  // ↳ Ende von Zählschleife
            for(int j=0;j<4;j++){  // ↳ Wiederholt den Schritt, solange j<4
                var p=Y*(.607f+.075f*j)-Z*(.181f+.0165f*j);  // ↳ Initialisiert p mit Y*(.607f+.075f*j)-Z*(.181f+.0165f*j)
                Lath(p,X*.486f,new(0,.064f,-.014f),.02f,Vary(wood));  // ↳ Ruft Lath auf
                for(int h=-1;h<=1;h+=2){  // ↳ Wiederholt den Schritt, solange h<=1
                    var pin=p+X*(.211f*h);  // ↳ Initialisiert pin mit p+X*(.211f*h)
                    Turn(pin+Z*.009f,pin+Z*.014f,.006f,.005f,brass,Coat.Iron,8);  // ↳ Ruft Turn auf
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Zählschleife
            basis=previous;origin=anchor;  // ↳ Setzt basis auf previous
        }  // ↳ Ende von BistroSeat

        void BistroTable(Color metal)  // ↳ Definiert die Aktion BistroTable
        {  // ↳ Beginn von BistroTable
            Wheel(Vector3.Zero,metal,Coat.Iron,24,(0,0),(.306f,0),(.316f,.031f),(.302f,.044f),(.13f,.057f),  // ↳ Ruft Wheel auf
                (.083f,.113f),(.068f,.12f),(.058f,.156f),(.052f,.613f),(.081f,.65f),(.086f,.696f));  // ↳ Übergibt (.083f,.113f)
            foreach(float x in new[]{-.245f,.245f})Box(x,.69f,0,.035f,.042f,.824f,metal,Coat.Iron);  // ↳ Verarbeitet jedes x aus new[]{-.245f,.245f}
            foreach(float z in new[]{-.201f,.201f})Box(0,.65f,z,.555f,.043f,.038f,metal,Coat.Iron);  // ↳ Verarbeitet jedes z aus new[]{-.201f,.201f}
            Box(0,.65f,0,.055f,.04f,.453f,metal,Coat.Iron);  // ↳ Ruft Box auf
            for(int j=-5;j<=5;j++){  // ↳ Wiederholt den Schritt, solange j<=5
                float r=j*.086f;  // ↳ Initialisiert r mit j*.086f
                float length=2*MathF.Sqrt(.496f*.496f-r*r);  // ↳ Initialisiert length mit 2*MathF.Sqrt(.496f*.496f-r*r)
                var colour=Vary(new Color("bb8554"));  // ↳ Initialisiert colour mit Vary(new Color("bb8554"))
                if(j==0){  // ↳ Führt den Zweig aus, wenn j==0
                    foreach(float d in new[]{-.264f,.264f})  // ↳ Verarbeitet jedes d aus new[]{-.264f,.264f}
                        Lath(new(d,.726f,0),X*.464f,Z*.081f,.03f,colour);  // ↳ Ruft Lath auf
                    continue;  // ↳ Wechselt zum nächsten Durchlauf
                }  // ↳ Ende von Bedingung j==0
                Lath(new(0,.726f,r),X*length,Z*.081f,.03f,colour);  // ↳ Ruft Lath auf
            }  // ↳ Ende von Zählschleife
            Wheel(Y*.742f,brass,Coat.Iron,20,(.026f,0),(.046f,0),(.043f,.004f),(.026f,.005f));  // ↳ Ruft Wheel auf
            foreach(int side in new[]{-1,1}){  // ↳ Verarbeitet jedes side aus new[]{-1,1}
                var saucer=new Vector3(.221f*side,.741f,.138f*side);  // ↳ Initialisiert saucer mit ein neues Objekt vom Typ Vector3
                var glaze=side>0?new Color("426f70"):new Color("ead7b8");  // ↳ Initialisiert glaze mit je nach side>0 entweder new Color… oder new Color…
                Wheel(saucer,glaze,Coat.Stoneware,18,(.049f,0),(.082f,.009f),(.083f,.014f),(.056f,.008f),(0,.008f));  // ↳ Ruft Wheel auf
                Wheel(saucer,glaze,Coat.Stoneware,20,(.026f,.008f),(.029f,.012f),(.036f,.022f),  // ↳ Ruft Wheel auf
                    (.044f,.079f),(.044f,.084f),(.04f,.084f),(.038f,.065f),(.023f,.018f),(0,.018f));  // ↳ Übergibt (.044f,.079f)
                Turn(saucer+Y*.061f,saucer+Y*.063f,.038f,.038f,old,Coat.Stoneware,20);  // ↳ Ruft Turn auf
                Vector3 Loop(float t)=>saucer+X*(side*(.035f+.031f*Mathf.Sin(t)))+Y*(.05f-.022f*Mathf.Cos(t));  // ↳ Definiert die lokale Funktion Loop
                for(int i=0;i<10;i++)Turn(Loop(i*.31416f),Loop((i+1)*.31416f),.004f,.004f,glaze,Coat.Stoneware,6,false);  // ↳ Wiederholt den Schritt, solange i<10
            }  // ↳ Ende von Schleife über new[]{-1,1}
        }  // ↳ Ende von BistroTable

        void Parasol(Color canvas)  // ↳ Definiert die Aktion Parasol
        {  // ↳ Beginn von Parasol
            Turn(Y*.09f,Y*2.42f,.024f,.02f,timber,Coat.Joinery,16);  // ↳ Ruft Turn auf
            Turn(Y*1.87f,Y*1.946f,.035f,.032f,brass);  // ↳ Ruft Turn auf
            Wheel(Y*2.375f,brass,Coat.Iron,16,(.064f,0),(.064f,.018f),(.031f,.027f),(.023f,.063f),(0,.07f));  // ↳ Ruft Wheel auf
            const int ribs=10;  // ↳ Initialisiert ribs mit 10
            Vector3 Dir(int i)=>new(Mathf.Cos(i*Mathf.Tau/ribs),0,Mathf.Sin(i*Mathf.Tau/ribs));  // ↳ Definiert die lokale Funktion Dir
            for(int i=0;i<ribs;i++){  // ↳ Wiederholt den Schritt, solange i<ribs
                var beam=Dir(i);  // ↳ Initialisiert beam mit Dir(i)
                var edge=Dir(i+1);  // ↳ Initialisiert edge mit Dir(i+1)
                var tint=i%2==0?canvas:new Color("edddba");  // ↳ Initialisiert tint mit je nach i%2==0 entweder canvas oder new Color…
                Vector3 Cloth(float u,float v){  // ↳ Definiert die lokale Funktion Cloth
                    float slump=Mathf.Sin(Mathf.Pi*u);  // ↳ Initialisiert slump mit Mathf.Sin(Mathf.Pi*u)
                    return beam.Lerp(edge,u)*(1.218f*v)+Y*(2.38f-v*(.209f+.115f*v+.041f*slump));  // ↳ Liefert beam.Lerp(edge,u)*(1.218f*v)+Y*(2.38f-v*(…
                }  // ↳ Ende von Cloth
                for(int j=0;j<4;j++){  // ↳ Wiederholt den Schritt, solange j<4
                    float u=j*.25f,w=u+.25f;  // ↳ Legt u, w vom Typ float an
                    for(int k=0;k<4;k++){  // ↳ Wiederholt den Schritt, solange k<4
                        float r=k*.25f,r2=r+.25f;  // ↳ Legt r, r2 vom Typ float an
                        var q=Cloth(u,r);var b=Cloth(u,r2);var c=Cloth(w,r2);  // ↳ Initialisiert q mit Cloth(u,r)
                        Panel(Coat.Canvas,tint,Y,q,b,c,k==0?null:Cloth(w,r),.94f);  // ↳ Ruft Panel auf
                        if(j==0){  // ↳ Führt den Zweig aus, wenn j==0
                            Turn(q-Y*.017f,b-Y*.017f,.012f,.011f,oak,Coat.Joinery,7,false);  // ↳ Ruft Turn auf
                            Turn(q+Y*.002f,b+Y*.002f,.003f,.003f,chalk,Coat.Canvas,5,false);  // ↳ Ruft Turn auf
                        }  // ↳ Ende von Bedingung j==0
                    }  // ↳ Ende von Zählschleife
                    Vector3 Hem(float t)=>Cloth(t,1)-Y*(.103f+.038f*Mathf.Sin(t*Mathf.Pi));  // ↳ Definiert die lokale Funktion Hem
                    Panel(Coat.Canvas,tint,beam,Cloth(u,1),Cloth(w,1),Hem(w),Hem(u),.9f);  // ↳ Ruft Panel auf
                    Turn(Hem(u),Hem(w),.004f,.004f,chalk,Coat.Canvas,6,false);  // ↳ Ruft Turn auf
                }  // ↳ Ende von Zählschleife
                Turn(Y*1.91f,Cloth(0,.5f)-Y*.016f,.009f,.01f,oak,Coat.Joinery,7);  // ↳ Ruft Turn auf
                Turn(Cloth(0,1)-Y*.018f,Cloth(0,1)+beam*.016f-Y*.018f,.015f,.011f,brass);  // ↳ Ruft Turn auf
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Parasol

        public void Terrace(int variant)  // ↳ Definiert die Aktion Terrace
        {  // ↳ Beginn von Terrace
            int season=variant/3;  // ↳ Initialisiert season mit variant/3
            var colour=new Color(new[]{"32786f","a45639","4e647e"}[variant%3]);  // ↳ Initialisiert colour mit ein neues Objekt vom Typ Color
            var frame=new Color("304947");  // ↳ Initialisiert frame mit ein neues Objekt vom Typ Color
            Box(0,-.015f,0,3.97f,.116f,2.96f,new("766751"),Coat.Mineral);  // ↳ Ruft Box auf
            PatioFlags();  // ↳ Ruft PatioFlags auf
            origin=TerraceTable;  // ↳ Setzt origin auf TerraceTable
            BistroTable(frame);  // ↳ Ruft BistroTable mit frame auf
            BistroSeat(TerraceChair.X,TerraceChair.Y,TerraceChairTurn,frame);  // ↳ Ruft BistroSeat auf
            BistroSeat(.806f,-.078f,-1.38f,frame);  // ↳ Ruft BistroSeat auf
            Parasol(colour);  // ↳ Ruft Parasol mit colour auf
            Face();  // ↳ Ruft Face auf
            TerraceFlowers(season,colour);  // ↳ Ruft TerraceFlowers auf
            Hortensia(new(1.603f,.076f,.878f),season,true);  // ↳ Ruft Hortensia auf
            Hortensia(new(-1.164f,.076f,-1.053f),season,false);  // ↳ Ruft Hortensia auf
        }  // ↳ Ende von Terrace
    }  // ↳ Ende von Builder
}  // ↳ Ende von Architecture
