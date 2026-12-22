using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public static partial class Architecture  // ↳ Definiert die Klasse Architecture
{  // ↳ Beginn von Architecture
    // Riparian bank, deck, boulders, reeds and fish share the town's material library.
    internal static ArrayMesh Bank(Site b,bool filter){  // ↳ Definiert Bank mit Rückgabetyp ArrayMesh
        var mesh=new Builder(unchecked(7313+1459*b.Id));  // ↳ Initialisiert mesh mit ein neues Objekt vom Typ Builder
        mesh.Shore(b.Width,b.Depth,filter,b.Kind=="lake");  // ↳ Ruft mesh.Shore auf
        return mesh.Finish();  // ↳ Liefert mesh.Finish()
    }  // ↳ Ende von Bank
    internal static (ArrayMesh pads,ArrayMesh flowers) WaterLilies(Site b){  // ↳ Definiert WaterLilies mit Rückgabetyp (ArrayMesh pads,ArrayMesh flowers)
        var pads=new Builder(unchecked(1957+1459*b.Id));  // ↳ Initialisiert pads mit ein neues Objekt vom Typ Builder
        var petals=new Builder(unchecked(2389+811*b.Id));  // ↳ Initialisiert petals mit ein neues Objekt vom Typ Builder
        pads.Colonies(b.Width,b.Depth,petals);  // ↳ Ruft pads.Colonies auf
        return (pads.Finish(),petals.Finish());  // ↳ Liefert (pads.Finish(),petals.Finish())
    }  // ↳ Ende von WaterLilies
    internal static ArrayMesh SwimMesh(string key){  // ↳ Definiert SwimMesh mit Rückgabetyp ArrayMesh
        if(!bundles.TryGetValue(key,out var product)){  // ↳ Führt den Zweig aus, wenn !bundles.TryGetValue(key,out var product…
            var b=new Builder();b.FishBody(key);bundles.Add(key,product=b.Finish());  // ↳ Initialisiert b mit ein neues Objekt vom Typ Builder
        }  // ↳ Ende von Bedingung !bundles.TryGetValue(key,out var…
        return product;  // ↳ Liefert product
    }  // ↳ Ende von SwimMesh
    sealed partial class Builder  // ↳ Definiert die Klasse Builder
    {  // ↳ Beginn von Builder
        public void FishBody(string key,bool smoked=false){  // ↳ Frischer Fisch, mit smoked goldbraun aus der Räucherkammer (BP-047.13).
            var back=smoked?new Color("7a4a22"):key=="carp"?new Color("97734a"):new Color("48654b");  // ↳ Rücken: geräuchert dunkles Gold, sonst Karpfen braun und Schleie grün.
            var fin=smoked?new Color("5c3417"):key=="carp"?new Color("bc7339"):new Color("65754f");  // ↳ Flossen: geräuchert fast schwarzbraun, sonst nach Art.
            var belly=smoked?new Color("c78d3e"):new Color("cec6a4");  // ↳ Bauch: geräuchert golden, frisch silbrig hell.
            // Nose to caudal peduncle. One continuous elliptical section per station.
            float[] length=[.172f,.14f,.092f,.04f,-.044f,-.108f,-.15f];  // ↳ Initialisiert length mit [.172f,.14f,.092f,.04f,-.044f,-.108f,-.15f…
            float[] radius=[.003f,.019f,.031f,.036f,.03f,.014f,.009f];  // ↳ Initialisiert radius mit [.003f,.019f,.031f,.036f,.03f,.014f,.009f]
            Vector3 P(int j,int i){  // ↳ Definiert die lokale Funktion P
                float a=i*Mathf.Tau/12;  // ↳ Initialisiert a mit i*Mathf.Tau/12
                return new(length[j],.041f+radius[j]*1.37f*Mathf.Cos(a),radius[j]*Mathf.Sin(a));  // ↳ Liefert eine neue Instanz mit (length[j],.041f+radius[j]*1.37f*Mathf.Cos…
            }  // ↳ Ende von P
            for(int j=0;j<6;j++)for(int i=0;i<12;i++){  // ↳ Wiederholt den Schritt, solange j<6
                var a=P(j,i);var q=P(j,i+1);  // ↳ Initialisiert a mit P(j,i)
                var n=(a+q)*.5f-Y*.041f;  // ↳ Initialisiert n mit (a+q)*.5f-Y*.041f
                Panel(Coat.Lime,Vary(n.Y>=0?back:belly,.13f),new(0,n.Y,n.Z),a,q,P(j+1,i+1),P(j+1,i));  // ↳ Ruft Panel auf
            }  // ↳ Ende von Zählschleife
            for(int side=-1;side<=1;side+=2){  // ↳ Wiederholt den Schritt, solange side<=1
                Round(new(.122f,.054f,.024f*side),.006f,.006f,shadow);  // ↳ Ruft Round auf
                Panel(Coat.Lime,fin,Y,new(.068f,.039f,side*.022f),new(.012f,.02f,side*.066f),new(.021f,.034f,side*.021f));  // ↳ Ruft Panel auf
                Panel(Coat.Lime,fin,side*Z,new(-.14f,.04f,0),new(-.209f,.096f,0),new(-.193f,.041f,0),new(-.206f,.004f,0));  // ↳ Ruft Panel auf
                Panel(Coat.Lime,back,side*Z,new(.04f,.084f,0),new(-.046f,.108f,0),new(-.093f,.055f,0));  // ↳ Ruft Panel auf
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von FishBody
        // Curved leaves are anchored at the waterline. The last third bends
        // outwards independently of the direction of the submerged stem.
        void Reed(Vector3 root,float height,float angle,Color green){  // ↳ Definiert die Aktion Reed
            if(!surfaces.TryGetValue(Coat.Herb,out var s))surfaces[Coat.Herb]=s=new();  // ↳ Setzt surfaces[Coat.Herb] auf s=new(), falls !surfaces.TryGetValue(Coat.Herb,out var…
            int first=s.position.Count;  // ↳ Initialisiert first mit s.position.Count
            var outwards=X.Rotated(Y,angle);  // ↳ Initialisiert outwards mit X.Rotated(Y,angle)
            float width=Rand(.007f,.015f),bend=Rand(.17f,.81f);  // ↳ Legt width, bend vom Typ float an
            const int steps=5;  // ↳ Initialisiert steps mit 5
            for(int k=0;k<=steps;k++){  // ↳ Wiederholt den Schritt, solange k<=steps
                float t=k/(float)steps;  // ↳ Initialisiert t mit k/(float)steps
                var centre=root+height*(Y*(t-.43f*bend*t*t*t)+outwards*(t*t*bend+.077f*t));  // ↳ Initialisiert centre mit root+height*(Y*(t-.43f*bend*t*t*t)…
                var across=Z.Rotated(Y,angle+t*.84f);  // ↳ Initialisiert across mit Z.Rotated(Y,angle+t*.84f)
                var normal=across.Cross(Y*(1-1.29f*bend*t*t)+outwards*(.077f+2*t*bend)).Normalized();  // ↳ Initialisiert normal mit across.Cross(Y*(1-1.29f*bend*t*t)…
                var side=width*(.03f+.97f*MathF.Sqrt(1-t))*across;  // ↳ Initialisiert side mit width*(.03f+.97f*MathF.Sqrt(1-t))*across
                var c=Tone(green,.57f+.56f*t);  // ↳ Initialisiert c mit Tone(green,.57f+.56f*t)
                s.Add(centre-side,normal,new(-1,t),c);  // ↳ Ergänzt centre-side in s
                s.Add(centre+side,normal,new(1,t),c);  // ↳ Ergänzt centre+side in s
                if(k==0)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls k==0
                int n=first+(k-1)*2;  // ↳ Initialisiert n mit first+(k-1)*2
                s.indices.AddRange([n,n+2,n+1,n+1,n+2,n+3]);  // ↳ Ruft s.indices.AddRange auf
            }  // ↳ Ende von Zählschleife
            int mid=first+4,tip=first+steps*2;  // ↳ Legt mid, tip vom Typ int an
            s.far.AddRange([first,mid,first+1,first+1,mid,mid+1,mid,tip,mid+1]);  // ↳ Ruft s.far.AddRange auf
        }  // ↳ Ende von Reed
        void Lily(Vector3 centre,float size,Builder? petals){  // ↳ Definiert die Aktion Lily
            float angle=Rand(0,Mathf.Tau);  // ↳ Initialisiert angle mit Rand(0,Mathf.Tau)
            Color leaf=Vary(new("4f7934"),.22f);  // ↳ Initialisiert leaf mit Vary(new("4f7934"),.22f)
            const int count=21;  // ↳ Initialisiert count mit 21
            Vector3 Rim(int i){  // ↳ Definiert die lokale Funktion Rim
                float theta=i*(Mathf.Tau-.39f)/count;  // ↳ Initialisiert theta mit i*(Mathf.Tau-.39f)/count
                float radius=size*(.81f+.21f*MathF.Sin(theta*.54f)+.037f*MathF.Sin(theta*5));  // ↳ Initialisiert radius mit size*(.81f+.21f*MathF.Sin(theta*.54f)+…
                return centre+X.Rotated(Y,angle+theta)*radius+Y*(.004f+.0033f*MathF.Cos(theta*6));  // ↳ Liefert centre+X.Rotated(Y,angle+theta)*radius+Y*(…
            }  // ↳ Ende von Rim
            for(int i=0;i<count;i++){  // ↳ Wiederholt den Schritt, solange i<count
                var rim=Rim(i);var next=Rim(i+1);  // ↳ Initialisiert rim mit Rim(i)
                Panel(Coat.Stoneware,Tone(leaf,.91f+.08f*MathF.Sin(i*2.7f)),Y,centre,rim,next);  // ↳ Ruft Panel auf
                if(i%3==0)  // ↳ Ruft Panel auf, falls i%3==0
                    Panel(Coat.Stoneware,Tone(leaf,1.3f),Y,centre+Y*.0003f,rim+Y*.0003f,rim.Lerp(next,.079f)+Y*.0003f);  // ↳ Ruft Panel auf
            }  // ↳ Ende von Zählschleife
            if(petals==null)return;  // ↳ Beendet den Aufruf, falls petals==null
            var cup=centre+Y*.006f;  // ↳ Initialisiert cup mit centre+Y*.006f
            for(int ring=0;ring<2;ring++)  // ↳ Wiederholt den Schritt, solange ring<2
                for(int i=0;i<9;i++){  // ↳ Wiederholt den Schritt, solange i<9
                    var ray=X.Rotated(Y,angle+.42f*ring+i*Mathf.Tau/9);  // ↳ Initialisiert ray mit X.Rotated(Y,angle+.42f*ring+i*Mathf.Tau/9)
                    petals.Lamina(cup,cup+size*(ray*(.49f-.22f*ring)+Y*(.31f+.22f*ring)),Y,  // ↳ Ruft petals.Lamina auf
                        .124f*size,Vary(ring==1?new("fae3c3"):new("fffaf3"),.05f),true);  // ↳ Übergibt .124f*size
                }  // ↳ Ende von Zählschleife
            petals.Turn(cup,cup+Y*(size*.298f),size*.145f,size*.106f,new("e7b141"),Coat.Stoneware);  // ↳ Ruft petals.Turn auf
        }  // ↳ Ende von Lily
        void Pebble(Vector3 root,float radius,float height,Color stone){  // ↳ Definiert die Aktion Pebble
            float phase=Rand(-1,1);  // ↳ Initialisiert phase mit Rand(-1,1)
            var top=root+Y*height+X*phase*.23f*radius;  // ↳ Initialisiert top mit root+Y*height+X*phase*.23f*radius
            const int n=9;  // ↳ Initialisiert n mit 9
            Vector3 Side(int i,float band){  // ↳ Definiert die lokale Funktion Side
                float a=i*Mathf.Tau/n;  // ↳ Initialisiert a mit i*Mathf.Tau/n
                var dir=X.Rotated(Y,a+phase);  // ↳ Initialisiert dir mit X.Rotated(Y,a+phase)
                dir.Z*=.77f;  // ↳ Multipliziert dir.Z mit .77f
                return root+dir*(radius*(1-.27f*band+.08f*MathF.Cos(a*3+phase)))+  // ↳ Liefert root+dir*(radius*(1-.27f*band+.08f*MathF…
                    Y*(height*(-.58f+band*(1.3f+.08f*MathF.Sin(a*4))));  // ↳ Verknüpft die Teilausdrücke mit *
            }  // ↳ Ende von Side
            for(int i=0;i<n;i++){  // ↳ Wiederholt den Schritt, solange i<n
                var a=Side(i,1);var b=Side(i+1,1);  // ↳ Initialisiert a mit Side(i,1)
                Panel(Coat.RiverStone,stone,Y,a,b,top);  // ↳ Ruft Panel auf
                Panel(Coat.RiverStone,Tone(stone,.71f),a+b-2*root-Y*height,a,Side(i,0),Side(i+1,0),b);  // ↳ Ruft Panel auf
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Pebble
        public void Shore(float w,float d,bool planted,bool publicWater){  // ↳ Definiert die Aktion Shore
            Vector3 Edge(float t,float scale,float h)=>PoolView.Coast(t,w,d)*scale+Y*h;  // ↳ Definiert die lokale Funktion Edge
            for(int i=0;i<PoolView.Segments;i++){  // ↳ Wiederholt den Schritt, solange i<PoolView.Segments
                float a=i*Mathf.Tau/PoolView.Segments,b=(i+1)*Mathf.Tau/PoolView.Segments;  // ↳ Legt a, b vom Typ float an
                var bank=Vary(new("524e38"),.12f);  // ↳ Initialisiert bank mit Vary(new("524e38"),.12f)
                Panel(Coat.RiverStone,bank,Y,Edge(a,.938f,.05f),Edge(b,.938f,.05f),Edge(b,1.02f,.153f),Edge(a,1.02f,.153f));  // ↳ Ruft Panel auf
                Panel(Coat.RiverStone,Vary(new("625846"),.12f),Y,Edge(a,1.02f,.153f),Edge(b,1.02f,.153f),Edge(b,1.139f+.045f*MathF.Sin(13*b),-.04f),Edge(a,1.139f+.045f*MathF.Sin(13*a),-.04f));  // ↳ Ruft Panel auf
                var p=Edge(a,1,.117f);  // ↳ Initialisiert p mit Edge(a,1,.117f)
                if(p.Z>0&&Math.Abs(p.X)<.81f)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls p.Z>0&&Math.Abs(p.X)<.81f
                if(rnd.NextDouble()<.55f)  // ↳ Ruft Pebble auf, falls rnd.NextDouble()<.55f
                    Pebble(p,Rand(.061f,.17f),Rand(.038f,.108f),Vary(stone.Darkened(.19f),.32f));  // ↳ Ruft Pebble auf
                bool dense=planted&&p.Z<0;  // ↳ Initialisiert dense mit planted&&p.Z<0
                float cover=.55f*MathF.Sin(a*5+w)+.36f*MathF.Cos(a*11);  // ↳ Initialisiert cover mit .55f*MathF.Sin(a*5+w)+.36f*MathF.Cos(a*11)
                if(!dense&&cover+Rand(-.66f,.66f)<.14f)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !dense&&cover+Rand(-.66f,.66f)<.14f
                float high=(dense?.93f:.41f)*Rand(.64f,1.24f);  // ↳ Initialisiert high mit (dense?.93f:.41f)*Rand(.64f,1.24f)
                int count=rnd.Next(dense?12:5,dense?23:14);  // ↳ Initialisiert count mit rnd.Next(dense?12:5,dense?23:14)
                for(int j=0;j<count;j++){  // ↳ Wiederholt den Schritt, solange j<count
                    var root=p+new Vector3(Rand(-.098f,.098f),0,Rand(-.098f,.098f));  // ↳ Initialisiert root mit p+new Vector3(Rand(-.098f,.098f),0,Rand(-…
                    var tip=root+new Vector3(Rand(-.14f,.14f),Rand(high*.35f,high),Rand(-.14f,.14f));  // ↳ Initialisiert tip mit root+new Vector3(Rand(-.14f,.14f),Rand…
                    var color=Vary(j==0?new("938143"):new("687c35"),.32f);  // ↳ Initialisiert color mit Vary(j==0?new("938143"):new("687c35"),.32f…
                    Reed(root,tip.Y-root.Y,Rand(0,Mathf.Tau),color);  // ↳ Ruft Reed auf
                    if(dense&&j%6==0){  // ↳ Führt den Zweig aus, wenn dense&&j%6==0
                        Turn(root,tip,.008f,.005f,color,Coat.Lime,5,false);  // ↳ Ruft Turn auf
                        Turn(tip,tip+(tip-root)*.18f,.021f,.014f,Vary(new("79532e")),Coat.Lime,6);  // ↳ Ruft Turn auf
                    }  // ↳ Ende von Bedingung dense&&j%6==0
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Zählschleife
            // The exposed edge yields to gravel at the water line. Keep the landing clear.
            for(int i=0;i<PoolView.Segments;i++){  // ↳ Wiederholt den Schritt, solange i<PoolView.Segments
                float t=i*Mathf.Tau/PoolView.Segments;  // ↳ Initialisiert t mit i*Mathf.Tau/PoolView.Segments
                var rim=Edge(t,1.037f,.113f);  // ↳ Initialisiert rim mit Edge(t,1.037f,.113f)
                if(rim.Z>0&&Math.Abs(rim.X)<.76f)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls rim.Z>0&&Math.Abs(rim.X)<.76f
                if(MathF.Sin(17*t)+MathF.Cos(5*t)>.68f)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls MathF.Sin(17*t)+MathF.Cos(5*t)>.68f
                for(int k=0;k<3;k++){  // ↳ Wiederholt den Schritt, solange k<3
                    var root=Edge(t+k*.014f,1.023f+.011f*k,.137f-k*.02f);  // ↳ Initialisiert root mit Edge(t+k*.014f,1.023f+.011f*k,.137f-k*.02f…
                    Pebble(root,Rand(.024f,.059f),Rand(.018f,.041f),Vary(new Color("756453"),.33f));  // ↳ Ruft Pebble auf
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Zählschleife
            // Larch landing, galvanized caps and anti-slip treads at the real access side.
            float inset=publicWater&&d>4?1.39f:1.04f;  // ↳ Initialisiert inset mit je nach publicWater&&d>4 entweder 1.39f oder 1.04f
            for(int side=-1;side<=1;side+=2){  // ↳ Wiederholt den Schritt, solange side<=1
                Box(.49f*side,.068f,(d-inset)*.5f,.081f,.13f,inset,old);  // ↳ Ruft Box auf
                Box(.49f*side,.011f,d*.5f-.092f,.153f,.16f,.176f,stone,Coat.RiverStone);  // ↳ Ruft Box auf
                float z=d*.5f-inset+.115f;  // ↳ Initialisiert z mit d*.5f-inset+.115f
                Turn(new(.547f*side,0,z),new(.547f*side,.32f,z),.072f,.071f,old,Coat.Timber);  // ↳ Ruft Turn auf
                Turn(new(.547f*side,.32f,z),new(.547f*side,.34f,z),.074f,.075f,zinc);  // ↳ Ruft Turn auf
            }  // ↳ Ende von Zählschleife
            Box(0,.068f,d*.5f-.036f,1.18f,.128f,.059f,old);  // ↳ Ruft Box auf
            int boards=publicWater?11:8;  // ↳ Initialisiert boards mit je nach publicWater entweder 11 oder 8
            for(int k=0;k<boards;k++){  // ↳ Wiederholt den Schritt, solange k<boards
                float mid=d*.5f-(k+.5f)*inset/boards;  // ↳ Initialisiert mid mit d*.5f-(k+.5f)*inset/boards
                Box(0,.154f,mid,1.23f,.044f,inset/boards-.009f,Vary(new("ad8864")));  // ↳ Ruft Box auf
                for(int s=-1;s<=1;s+=2){  // ↳ Wiederholt den Schritt, solange s<=1
                    var screw=new Vector3(.49f*s,.176f,mid);  // ↳ Initialisiert screw mit ein neues Objekt vom Typ Vector3
                    Turn(screw,screw+Y*.002f,.011f,.0095f,zinc,Coat.Iron,6);  // ↳ Ruft Turn auf
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Zählschleife
            if(publicWater){  // ↳ Führt den Zweig aus, wenn publicWater
                float z=d*.5f-.25f;  // ↳ Initialisiert z mit d*.5f-.25f
                foreach(float x in new[]{-.89f,-1.47f})Box(x,.57f,z,.053f,1.16f,.053f,zinc,Coat.Iron);  // ↳ Verarbeitet jedes x aus new[]{-.89f,-1.47f}
                Box(-1.18f,1.03f,z,.743f,.417f,.056f,reflect,Coat.Iron);  // ↳ Ruft Box auf
                Box(-1.18f,1.03f,z+.028f,.705f,.375f,.004f,chalk,Coat.Lime);  // ↳ Ruft Box auf
            }  // ↳ Ende von Bedingung publicWater
        }  // ↳ Ende von Shore
        public void Colonies(float w,float d,Builder petals){  // ↳ Definiert die Aktion Colonies
            // Place pads in loose colonies. Leave space for the landing and
            // for fish to surface. The two sides of the pond need not match.
            var pads=new List<(Vector3 centre,float radius)>();  // ↳ Initialisiert pads mit ein neues Objekt vom Typ List<(Vector3 centre,float radius)>
            int goal=Math.Min(33,(int)(w*d*1.76f));  // ↳ Initialisiert goal mit den kleineren Wert aus (33,(int)(w*d*1.76f))
            for(int j=0;j<goal*4&&pads.Count<goal;j++){  // ↳ Wiederholt den Schritt, solange j<goal*4&&pads.Count<goal
                float sign=j%4==0?-1:1;  // ↳ Initialisiert sign mit je nach j%4==0 entweder -1 oder 1
                var pos=new Vector3(sign*Rand(.135f,.32f)*w,.117f+Rand(0,.004f),Rand(-.265f,.075f)*d);  // ↳ Initialisiert pos mit ein neues Objekt vom Typ Vector3
                float r=Rand(.044f,.122f);  // ↳ Initialisiert r mit Rand(.044f,.122f)
                if(pads.Any(p=>p.centre.DistanceSquaredTo(pos)<Mathf.Pow((p.radius+r)*.91f,2)))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls pads.Any(p=>p.centre.DistanceSquaredTo…
                Lily(pos,r,r>.078f&&(pads.Count==0||rnd.Next(4)==0)?petals:null);  // ↳ Ruft Lily auf
                pads.Add((pos,r));  // ↳ Ergänzt (pos,r) in pads
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Colonies
    }  // ↳ Ende von Builder
}  // ↳ Ende von Architecture

public partial class PoolView : Node3D  // ↳ Definiert die Klasse PoolView mit Node3D
{  // ↳ Beginn von PoolView
    internal const int Segments=88;  // ↳ Initialisiert Segments mit 88
    readonly List<MultiMesh> groups=[];  // ↳ Initialisiert groups mit []
    ShaderMaterial surface=null!;  // ↳ Initialisiert surface mit null!
    readonly MeshInstance3D foliage=new(){Name="Schwimmblätter"};  // ↳ Initialisiert foliage mit eine neue Instanz mit ()
    readonly MeshInstance3D flowers=new(){Name="Blüten"};  // ↳ Initialisiert flowers mit eine neue Instanz mit ()
    float w,d;  // ↳ Legt w, d vom Typ float an
    int variation;  // ↳ Legt variation vom Typ int an
    static float Curve(float t)=>Mathf.Sign(t)*Mathf.Pow(Mathf.Abs(t),.67f);  // ↳ Curve liefert Mathf.Sign(t)*Mathf.Pow(Mathf.Abs(t),.67f)
    internal static Vector3 Coast(float t,float width,float depth){  // ↳ Definiert Coast mit Rückgabetyp Vector3
        float shape=.829f+.033f*MathF.Sin(5*t)+.019f*MathF.Cos(11*t)+.013f*MathF.Sin(17*t);  // ↳ Initialisiert shape mit .829f+.033f*MathF.Sin(5*t)+.019f*MathF.Cos…
        return new(Curve(MathF.Cos(t))*width*.5f*shape,0,Curve(MathF.Sin(t))*depth*.5f*shape);  // ↳ Liefert eine neue Instanz mit (Curve(MathF.Cos(t))*width*.5f*shape,0…
    }  // ↳ Ende von Coast
    // A material-local clock freezes ripples at the same moment as the school of fish.
    static Shader? wave;  // ↳ Legt wave vom Typ Shader? an
    // Flex the caudal fin about its root in model space. The school is drawn
    // in the same two batches even for large lakes and mixed ages.
    static ShaderMaterial? scales;  // ↳ Legt scales vom Typ ShaderMaterial? an
    const string Scales="""
        shader_type spatial;
        render_mode cull_disabled;
        global uniform vec4 bp_wind;
        varying vec3 local;
        void vertex(){
            local=VERTEX;
            float body=smoothstep(.02,.208,-VERTEX.x);
            float phase=float(INSTANCE_ID)*1.37+10.4*bp_wind.w+VERTEX.x*15.;
            VERTEX.z+=.051*body*sin(phase);
            NORMAL=normalize(NORMAL+vec3(.39*body*cos(phase)*NORMAL.z,0.,0.));
        }
        void fragment(){
            if(!FRONT_FACING)NORMAL=-NORMAL;
            float rim=1.-clamp(dot(NORMAL,VIEW),0.,1.);
            float scale=cos(local.x*731.+sin(local.z*401.));
            float close=1.-smoothstep(1.7,4.2,length(VERTEX));
            vec3 c=COLOR.rgb*(1.+.098*scale*close)+rim*vec3(.145,.147,.106);
            ALBEDO=OUTPUT_IS_SRGB?c:pow(c,vec3(2.2));
            METALLIC=.13;
            ROUGHNESS=.29;
            SPECULAR=.44;
        }
        """;  // ↳ Ergänzt das Feld Scales
    const string WaveCode="""
        shader_type spatial;
        render_mode cull_disabled;
        """+WaterLight.Code+"\n"+GardenReflection.Cast+"""
        uniform vec4 shoal;
        uniform sampler2D beach_colour : repeat_enable,filter_linear_mipmap_anisotropic;
        uniform sampler2D beach_normal : repeat_enable,filter_linear_mipmap;
        uniform sampler2D beach_rough : repeat_enable,filter_linear_mipmap;
        uniform sampler2D gravel : repeat_enable,filter_linear_mipmap_anisotropic;
        uniform sampler2D mud : repeat_enable,filter_linear_mipmap_anisotropic;
        uniform sampler2D grain : repeat_enable,filter_linear_mipmap;
        uniform float max_depth;
        uniform float filter_bed;
        uniform vec2 landing;
        uniform float clock;
        uniform float clarity;
        uniform float day = 1.;
        uniform float rain = 0.;
        uniform int detail = 1;
        varying vec2 coord;
        varying float radial;
        varying vec3 world;
        void vertex(){coord=VERTEX.xz;radial=UV.x;world=(MODEL_MATRIX*vec4(VERTEX,1.)).xyz;}
        float wake(vec2 at,float radius,float pace){
            float d=distance(at,coord);
            return sin(d*33.-clock*pace)*(1.-smoothstep(.015,radius,d))*.58;
        }
        void fragment(){
            vec2 p=coord*1.7;
            p+=vec2(.107*sin(p.y*2.7+.61*clock+p.x*1.29),.093*sin(p.x*3.1-.73*clock+p.y*.92));
            float a=sin(dot(p,vec2(1.7,7.2))+clock*1.6+sin(p.x*3.-clock*.7)*1.3);
            float b=sin(dot(p,vec2(5.3,-4.4))-clock*1.3+sin(p.y*2.7+clock*.65));
            float c=detail>0?sin(14.1*p.y+9.4*p.x+clock*2.+2.6*b):0.;
            float impact=0.;
            if(detail>1 && rain>.01){
                impact=rain*(rings(coord*2.7,0.)+.74*rings(coord*3.19+.57,.31));
                if(detail>2)impact+=rain*.53*rings(coord*5.1+3.9,.65);
            }
            if(detail>2)c+=.53*sin(31.*p.y+18.*p.x+clock*2.4+3.1*b);
            if(detail>0){
                impact+=wake(shoal.xy,.35,5.1)+wake(shoal.zw,.47,6.3);
                impact+=wake(landing,.91,8.3);
            }
            vec2 chop=capillary(coord)+vec2(a*.052+impact*.125,b*.062+c*.021-impact*.064);
            // Thin shore ice spreads into shallow sheltered water first.
            float flecks=texture(mud,world.xz*.87).g;
            float ice=smoothstep(.61,.955,radial+flecks*.19)*smoothstep(.25,.88,bp_weather.z);
            chop*=1.-ice*.92;
            vec3 n=normalize(vec3(chop.x,1.,chop.y));
            NORMAL=normalize((VIEW_MATRIX*vec4(n,0.)).xyz);
            float facing=1.-clamp(abs(dot(NORMAL,VIEW)),0.,1.);
            float shore=smoothstep(.58,.99,radial+.024*a);
            float shade=1.-.51*smoothstep(.86,1.,radial+.014*b);
            // Intersect a refracted ray with a sloping bed in metres. The two
            // media are blended by optical path length, independent of zoom.
            vec3 eye=(INV_VIEW_MATRIX*vec4(VIEW,0.)).xyz;
            vec3 under=refract(-eye,n,.7502);
            float depth=mix(max_depth,.034,smoothstep(.285,1.,radial));
            float path=depth/max(.39,-under.y);
            vec2 bed_uv=(world.xz+path*under.xz)*.74;
            vec3 sediment=texture(mud,bed_uv).rgb;
            float murk=1.-clarity;
            float bloom=smoothstep(.32,.89,murk)*smoothstep(.20,.53,sediment.g+.28*shore-.14*filter_bed);
            vec3 scattering=mix(vec3(.092,.235,.201),vec3(.269,.238,.126),murk);
            vec3 bottom=sediment*vec3(.85,.96,.74);
            if(detail>0){
                vec3 pebble=texture(gravel,bed_uv*.87).rgb;
                bottom=mix(bottom,pebble,smoothstep(.19,.62,shore+.42*sediment.r));
                vec2 shore_uv=bed_uv*.932;
                vec3 sand=texture(beach_colour,shore_uv).rgb;
                float bar=smoothstep(.42,.82,shore+.23*sediment.r-.14*pebble.r);
                bar*=smoothstep(.21,.84,texture(beach_rough,shore_uv).r)*.83;
                bottom=mix(bottom,sand*(.79+.18*texture(beach_normal,shore_uv).g),bar);
                vec2 h=(texture(grain,bed_uv).rg-.5)*.24;
                float wave=sin(49.*h.x+7.*a+5.1*c)+sin(41.*h.y+5.*b+4.*c);
                float sun=day*(1.-bp_weather.w)*clamp(bp_light.y*3.,0.,1.);
                bottom*=1.+sun*.51*smoothstep(1.37,2.,wave)*clarity;
            }
            vec3 transmission=exp(-path*mix(vec3(1.86,.97,.88),vec3(3.9,3.8,5.4),murk));
            vec3 tint=mix(scattering,bottom,transmission)*shade;
            tint=mix(tint,vec3(.25,.316,.106)*(.74+sediment.r),.72*bloom);
            float fresnel=.022+.956*pow(facing,4.76);
            vec3 ray=reflect(-eye,n);
            vec3 sky=atmosphere(ray);
            if(bp_reflections>1.5){
                float reed=sin(7.7*coord.x-13.7*coord.y+ray.x*13.8);
                float horizon=clamp(.16+.102*reed+.076*b,0.,.55);
                float silhouettes=1.-smoothstep(horizon,horizon+.18,ray.y);
                sky=mix(sky,vec3(.119,.213,.118),.65*silhouettes*(.41+.58*radial));
                sky=garden_mirror(world,ray,sky);
                if(bp_reflections>2.5)sky*=.96+.04*dot(ray,n);
            }
            if(bp_reflections<.5)fresnel=0.;
            float sheen=(a+b+.53*c)*.018;
            float crest=smoothstep(1.72,2.65,a+b+.65*c);
            // Reflected sky is incident radiance, not mud lit a second time.
            float light=clamp(fresnel+sheen,.0,.98)*shade;
            if(bp_reflections<.5)light=0.;
            vec3 col=tint*(1.-light)+vec3(.067,.093,.103)*crest;
            vec3 radiance=sky*sqrt(light)*(1.-ice*.81);
            EMISSION=OUTPUT_IS_SRGB?radiance:pow(max(radiance,vec3(0.)),vec3(2.2));
            col+=vec3(.123,.151,.151)*impact;
            col=mix(col,vec3(.586,.716,.767)*(.71+flecks)+.177*sky,ice*.846);
            ALBEDO=OUTPUT_IS_SRGB ? col : pow(max(col,vec3(0.)),vec3(2.2));
            ALPHA=clamp(.96-clarity*.264+.062*shore+.21*fresnel+.13*bloom,.56,.991);
            METALLIC=0.;
            ROUGHNESS=.197+.147*rain+.115*bloom-.027*c+.21*ice;
            SPECULAR=bp_reflections>.5?.48:.11;
        }
        """;  // ↳ Ergänzt das Feld WaveCode
    public static PoolView Create(Site b,bool planted,bool preview=false){  // ↳ Definiert Create mit Rückgabetyp PoolView
        var water=new PoolView{w=b.Width,d=b.Depth,variation=b.Id%41};  // ↳ Initialisiert water mit ein neues Objekt vom Typ PoolView
        var bank=new MeshInstance3D{Name="Ufer",Mesh=Architecture.Bank(b,planted)};  // ↳ Initialisiert bank mit ein neues Objekt vom Typ MeshInstance3D
        water.AddChild(bank);  // ↳ Hängt bank in den Szenenbaum ein
        (water.foliage.Mesh,water.flowers.Mesh)=Architecture.WaterLilies(b);  // ↳ Setzt (water.foliage.Mesh,water… auf Architecture.WaterLilies(b)
        water.AddChild(water.foliage);  // ↳ Hängt water.foliage in den Szenenbaum ein
        water.AddChild(water.flowers);  // ↳ Hängt water.flowers in den Szenenbaum ein
        water.flowers.Visible=false;  // ↳ Setzt water.flowers.Visible auf false
        if(b.Kind=="lake")Architecture.Sign(bank,"DORFSEE",new(b.Width<4?-.965f:-1.18f,1.035f,b.Depth*.5f-.209f),.111f,new("215a58"));  // ↳ Ruft Architecture.Sign auf, falls b.Kind=="lake"
        var centre=Vector3.Up*.109f;  // ↳ Initialisiert centre mit Vector3.Up*.109f
        using var shape=new SurfaceTool();  // ↳ Initialisiert shape mit ein neues Objekt vom Typ SurfaceTool
        shape.Begin(Mesh.PrimitiveType.Triangles);  // ↳ Ruft shape.Begin auf
        for(int i=0;i<Segments;i++){  // ↳ Wiederholt den Schritt, solange i<Segments
            shape.SetNormal(Vector3.Up);  // ↳ Ruft shape.SetNormal mit Vector3.Up auf
            shape.SetUV(Vector2.Zero);  // ↳ Ruft shape.SetUV mit Vector2.Zero auf
            shape.AddVertex(centre);  // ↳ Ruft shape.AddVertex mit centre auf
            shape.SetUV(Vector2.Right);  // ↳ Ruft shape.SetUV mit Vector2.Right auf
            shape.AddVertex(centre+Coast(i*Mathf.Tau/Segments,b.Width,b.Depth));  // ↳ Ruft shape.AddVertex mit centre+Coast(i*Mathf… auf
            shape.AddVertex(centre+Coast((i+1)*Mathf.Tau/Segments,b.Width,b.Depth));  // ↳ Ruft shape.AddVertex auf
        }  // ↳ Ende von Zählschleife
        water.surface=new ShaderMaterial{Shader=wave??=new Shader{Code=WaveCode},RenderPriority=-7};  // ↳ Setzt water.surface auf ein neues Objekt vom Typ ShaderMaterial
        GardenReflection.Bind(water.surface);  // ↳ Ruft GardenReflection.Bind mit water.surface auf
        WorldView.MirrorSky(water.surface);  // ↳ Ruft WorldView.MirrorSky mit water.surface auf
        water.surface.SetShaderParameter("mud",Haven.Get("Erde","Laub","feucht").Colour);  // ↳ Ruft water.surface.SetShaderParameter auf
        Haven.Get("Erde","Ufer").Bind(water.surface,"beach");  // ↳ Ruft Bind auf
        var stones=Haven.Get("Stein","Kies");  // ↳ Initialisiert stones mit Haven.Get("Stein","Kies")
        water.surface.SetShaderParameter("gravel",stones.Colour);  // ↳ Ruft water.surface.SetShaderParameter auf
        water.surface.SetShaderParameter("grain",stones.Normal);  // ↳ Ruft water.surface.SetShaderParameter auf
        water.surface.SetShaderParameter("max_depth",Math.Clamp(Math.Min(b.Width,b.Depth)*.291f,.64f,1.86f));  // ↳ Ruft water.surface.SetShaderParameter auf
        water.surface.SetShaderParameter("filter_bed",planted?1f:0f);  // ↳ Ruft water.surface.SetShaderParameter auf
        water.surface.SetShaderParameter("clarity",.86f);  // ↳ Ruft water.surface.SetShaderParameter auf
        water.surface.SetShaderParameter("shoal",new Vector4(100,100,100,100));  // ↳ Ruft water.surface.SetShaderParameter auf
        water.surface.SetShaderParameter("landing",new Vector2(100,100));  // ↳ Ruft water.surface.SetShaderParameter auf
        water.AddChild(new MeshInstance3D{Name="Wasser",Mesh=shape.Commit(),MaterialOverride=water.surface,  // ↳ Hängt new MeshInstance3D{Name="Wasser"… in den Szenenbaum ein
            CastShadow=GeometryInstance3D.ShadowCastingSetting.Off});  // ↳ Setzt CastShadow auf GeometryInstance3D.ShadowCastingSetting…
        if(preview)return water;  // ↳ Liefert water, falls preview
        foreach(var f in Fishery.Species){  // ↳ Verarbeitet jedes f aus Fishery.Species
            var batch=new MultiMesh{Mesh=Architecture.SwimMesh(f.Key),TransformFormat=MultiMesh.TransformFormatEnum.Transform3D,  // ↳ Initialisiert batch mit ein neues Objekt vom Typ MultiMesh
                InstanceCount=Pool.Limit(b),VisibleInstanceCount=0};  // ↳ Setzt InstanceCount auf Pool.Limit(b)
            water.groups.Add(batch);  // ↳ Ergänzt batch in water.groups
            water.AddChild(new MultiMeshInstance3D{Name=f.Name,Multimesh=batch,  // ↳ Hängt new MultiMeshInstance3D{Name=f… in den Szenenbaum ein
                MaterialOverride=scales??=new ShaderMaterial{Shader=new Shader{Code=Scales}},  // ↳ Setzt MaterialOverride auf scales??=new ShaderMaterial{Shader=new…
                CastShadow=GeometryInstance3D.ShadowCastingSetting.Off});  // ↳ Setzt CastShadow auf GeometryInstance3D.ShadowCastingSetting…
        }  // ↳ Ende von Schleife über Fishery.Species
        return water;  // ↳ Liefert water
    }  // ↳ Ende von Create
    internal float Clarity=>surface.GetShaderParameter("clarity").AsSingle();  // ↳ Clarity liefert surface.GetShaderParameter("clarity")…
    internal float WaterDepth=>surface.GetShaderParameter("max_depth").AsSingle();  // ↳ WaterDepth liefert surface.GetShaderParameter("max_depth")…
    internal bool Filtered=>surface.GetShaderParameter("filter_bed").AsSingle()>0;  // ↳ Filtered liefert surface.GetShaderParameter("filter_bed")…
    internal int Drawn=>groups.Sum(m=>m.VisibleInstanceCount);  // ↳ Drawn liefert die Summe für groups
    int lastDetail=-1;  // ↳ Initialisiert lastDetail mit -1
    float lastRain=-1,lastDay=-1;  // ↳ Legt lastRain, lastDay vom Typ float an
    // Emergence, flowering and winter dormancy change visibility, never the seed
    // of the colony. Buds open by day and stay shut under a cold cover.
    internal (bool leaves,bool blooms) Lilies=>(foliage.Visible,flowers.Visible);  // ↳ Lilies liefert (foliage.Visible,flowers.Visible)
    internal void SetLilies(int season,float fraction,float light,float snow){  // ↳ Definiert die Aktion SetLilies
        bool leaves=(season is 1||season==0&&fraction>.27f||season==2&&fraction<.74f)&&snow<.25f;  // ↳ Initialisiert leaves mit (season is 1||season==0&&fraction>…
        bool blooms=leaves&&(season==1||season==0&&fraction>.8f)&&light>.36f&&snow<.02f;  // ↳ Initialisiert blooms mit leaves&&(season==1||season==0&&fraction>…
        if(foliage.Visible!=leaves)foliage.Visible=leaves;  // ↳ Setzt foliage.Visible auf leaves, falls foliage.Visible!=leaves
        if(flowers.Visible!=blooms)flowers.Visible=blooms;  // ↳ Setzt flowers.Visible auf blooms, falls flowers.Visible!=blooms
    }  // ↳ Ende von SetLilies
    internal void SurfaceWeather(int detail,float rain,float day)  // ↳ Definiert die Aktion SurfaceWeather
    {  // ↳ Beginn von SurfaceWeather
        if(lastDetail!=detail)surface.SetShaderParameter("detail",lastDetail=detail);  // ↳ Ruft surface.SetShaderParameter auf, falls lastDetail!=detail
        if(lastRain!=rain)surface.SetShaderParameter("rain",lastRain=rain);  // ↳ Ruft surface.SetShaderParameter auf, falls lastRain!=rain
        if(lastDay!=day)surface.SetShaderParameter("day",lastDay=day);  // ↳ Ruft surface.SetShaderParameter auf, falls lastDay!=day
    }  // ↳ Ende von SurfaceWeather
    public void ShowPool(Pool pool,float time,float distance,bool active=false){  // ↳ Definiert die Aktion ShowPool
        surface.SetShaderParameter("clock",time);  // ↳ Ruft surface.SetShaderParameter auf
        surface.SetShaderParameter("clarity",pool.Quality*.01f);  // ↳ Ruft surface.SetShaderParameter auf
        int slot=0;  // ↳ Initialisiert slot mit 0
        Vector4 shoal=new(100,100,100,100);  // ↳ Initialisiert shoal mit eine neue Instanz mit (100,100,100,100)
        for(int n=0;n<2;n++){  // ↳ Wiederholt den Schritt, solange n<2
            var species=n==0?pool.Carp:pool.Tench;  // ↳ Initialisiert species mit je nach n==0 entweder pool.Carp oder pool.Tench
            var group=groups[n];  // ↳ Initialisiert group mit groups[n]
            group.VisibleInstanceCount=distance>35?0:species.Total;  // ↳ Setzt group.VisibleInstanceCount auf je nach distance>35 entweder 0 oder species.Total
            for(int i=0;i<group.VisibleInstanceCount;i++,slot++){  // ↳ Wiederholt den Schritt, solange i<group.VisibleInstanceCount
                float a=slot*2.39996f+variation+time*(.17f+.028f*(slot%5));  // ↳ Initialisiert a mit slot*2.39996f+variation+time*(.17f+.028f*…
                float rx=w*(.12f+.031f*(slot%5)),rz=d*(.115f+.027f*(slot%6));  // ↳ Legt rx, rz vom Typ float an
                float t=.09f*Mathf.Sin(2.4f*time+slot);  // ↳ Initialisiert t mit .09f*Mathf.Sin(2.4f*time+slot)
                float scale=i<species.Adults?1: .37f+.4f*species.Young[i-species.Adults]/Fishery.Species[n].Growth;  // ↳ Initialisiert scale mit je nach i<species.Adults entweder 1 oder .37f+.4f*species…
                var dir=new Basis(Vector3.Up,MathF.Atan2(-rz*MathF.Cos(a),-rx*MathF.Sin(a))+t);  // ↳ Initialisiert dir mit ein neues Objekt vom Typ Basis
                var at=new Vector3(rx*MathF.Cos(a),.015f+t*.044f,rz*MathF.Sin(a));  // ↳ Initialisiert at mit ein neues Objekt vom Typ Vector3
                if(slot==0){shoal.X=at.X;shoal.Y=at.Z;}  // ↳ Führt den Zweig aus, wenn slot==0
                if(slot==1){shoal.Z=at.X;shoal.W=at.Z;}  // ↳ Führt den Zweig aus, wenn slot==1
                group.SetInstanceTransform(i,new(dir.Scaled(Vector3.One*scale),at));  // ↳ Ruft group.SetInstanceTransform auf
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Zählschleife
        surface.SetShaderParameter("shoal",shoal);  // ↳ Ruft surface.SetShaderParameter auf
        surface.SetShaderParameter("landing",active?new Vector2(0,d*.26f):new Vector2(100,100));  // ↳ Ruft surface.SetShaderParameter auf
    }  // ↳ Ende von ShowPool
}  // ↳ Ende von PoolView
