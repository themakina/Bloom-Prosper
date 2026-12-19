using Godot;  // ↳ Importiert Godot
using V=Godot.Vector3;  // ↳ Verwendet V als Kürzel für Godot.Vector3
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Das Flugziel auf dem Hof folgt den Wildbienen der Simulation. Der Flügelschlag
// und die Bewegung an einer Blüte bleiben unabhängig von der Bestäubungsrechnung.
internal sealed class LivingAir  // ↳ Definiert die Klasse LivingAir
{  // ↳ Beginn von LivingAir
    internal const int AutumnLeaves=0,Bees=1,Butterflies=2,BlownLeaves=3,WindDust=4;  // ↳ Belegt nur die fünf tatsächlich gezeichneten Gruppen.
    internal const int Kinds=WindDust+1;  // ↳ Alle Felder enden mit der Staubgruppe.
    static int EffectId(int index)=>index+1;  // ↳ Behält die bisherigen Kennungen 1 bis 5 für Shader und Zufallsfolgen bei.
    readonly MultiMeshInstance3D[] nodes=new MultiMeshInstance3D[Kinds];  // ↳ Initialisiert nodes mit new MultiMeshInstance3D[Kinds]
    static readonly ArrayMesh?[] templates=new ArrayMesh[Kinds];  // ↳ Initialisiert templates mit new ArrayMesh[Kinds]
    static Shader? shader,haze;  // ↳ Legt shader, haze vom Typ Shader? an
    readonly int[] totals=new int[Kinds];  // ↳ Initialisiert totals mit new int[Kinds]
    int quality=1;  // ↳ Initialisiert quality mit 1
    float dust,gust;  // ↳ Legt dust, gust vom Typ float an
    bool loose;  // ↳ Legt loose vom Typ bool an
    uint seed;  // ↳ Legt seed vom Typ uint an
    // Leaves blown along the ground and dust start on the fields where they
    // lie: each instance sits on one field near the view, up to three to a
    // field, and keeps it while the field stays in view.
    const int Span=72;  // ↳ Initialisiert Span mit 72
    readonly byte[] ground=new byte[Span*Span*4];  // ↳ Initialisiert ground mit new byte[Span*Span*4]
    int groundRevision=-1;  // ↳ Initialisiert groundRevision mit -1
    Vector2 view=new(1e6f,1e6f);  // ↳ Initialisiert view mit eine neue Instanz mit (1e6f,1e6f)
    readonly int[]?[] seats=new int[Kinds][];  // ↳ Initialisiert seats mit new int[Kinds][]
    readonly Color[]?[] dice=new Color[Kinds][];  // ↳ Initialisiert dice mit new Color[Kinds][]
    readonly (int Revision,Vector2 View,int Count)[] seatedFor=new (int,Vector2,int)[Kinds];  // ↳ Initialisiert seatedFor mit new (int,Vector2,int)[Kinds]
    public int Visible=>nodes.Where(n=>n.Visible).Sum(n=>n.Multimesh.VisibleInstanceCount);  // ↳ Visible liefert die Summe für nodes.Where(n=>n.Visible)
    internal bool Shows(int kind)=>nodes[kind].Visible;  // ↳ Shows liefert nodes[kind].Visible
    internal MultiMeshInstance3D Node(int kind)=>nodes[kind];  // ↳ Node liefert nodes[kind]
    // What drifts can be anywhere in the valley and beyond its edge.
    internal static readonly Aabb Reach=new(new(-46,-4,-46),new(92,22,92));  // ↳ Initialisiert Reach mit eine neue Instanz mit (new(-46,-4,-46),new(92,22,92))

    public void Build(Node3D scene)  // ↳ Definiert die Aktion Build
    {  // ↳ Beginn von Build
        string[] names=["Herbstlaub","Wildbienen","Falter","Laubtreiben","Staub"];  // ↳ Benennt die fünf Gruppen im Szenenbaum.
        for(int type=0;type<nodes.Length;type++){  // ↳ Wiederholt den Schritt, solange type<nodes.Length
            // The compatibility renderer packs instance colour and custom
            // data together. Without a colour of its own everything turns black.
            var data=new MultiMesh{  // ↳ Initialisiert data mit ein neues Objekt vom Typ MultiMesh
                TransformFormat=MultiMesh.TransformFormatEnum.Transform3D,UseColors=true,UseCustomData=true,  // ↳ Setzt TransformFormat auf MultiMesh.TransformFormatEnum.Transform3D
                Mesh=templates[type]??=Insect(type),InstanceCount=type switch{AutumnLeaves=>188,Bees=>52,Butterflies=>31,BlownLeaves=>140,_=>90},  // ↳ Reserviert die bisherigen Höchstmengen für Laub, Insekten und Staub.
                VisibleInstanceCount=0  // ↳ Setzt VisibleInstanceCount auf 0
            };  // ↳ Ende von Anfangswerte
            for(int i=0;i<data.InstanceCount;i++)data.SetInstanceColor(i,Colors.White);  // ↳ Wiederholt den Schritt, solange i<data.InstanceCount
            nodes[type]=new MultiMeshInstance3D{  // ↳ Setzt nodes[type] auf ein neues Objekt vom Typ MultiMeshInstance3D
                Name=names[type],Visible=false,Multimesh=data,ExtraCullMargin=6.6f,  // ↳ Setzt Name auf names[type]
                CastShadow=GeometryInstance3D.ShadowCastingSetting.Off  // ↳ Setzt CastShadow auf GeometryInstance3D.ShadowCastingSetting…
            };  // ↳ Ende von Anfangswerte
            if(type is not (Bees or Butterflies))nodes[type].CustomAabb=Reach;  // ↳ Laub und Staub können bis an den Talrand wehen.
            if(type>=BlownLeaves){seats[type]=Enumerable.Repeat(-1,data.InstanceCount).ToArray();dice[type]=new Color[data.InstanceCount];}  // ↳ Nur Laub am Boden und Staub benötigen Startfelder und feste Zufallswerte.
            scene.AddChild(nodes[type]);  // ↳ Hängt nodes[type] in den Szenenbaum ein
        }  // ↳ Ende von Zählschleife
    }  // ↳ Ende von Build

    static ArrayMesh Insect(int kind)  // ↳ Definiert Insect mit Rückgabetyp ArrayMesh
    {  // ↳ Beginn von Insect
        using var shape=new SurfaceTool();  // ↳ Initialisiert shape mit ein neues Objekt vom Typ SurfaceTool
        shape.Begin(Mesh.PrimitiveType.Triangles);  // ↳ Ruft shape.Begin auf
        void Point(V p,Color hue,float wing){  // ↳ Definiert die lokale Funktion Point
            shape.SetColor(hue);  // ↳ Ruft shape.SetColor mit hue auf
            shape.SetNormal(V.Up);  // ↳ Ruft shape.SetNormal mit V.Up auf
            shape.SetUV(new Vector2(wing,0));  // ↳ Ruft shape.SetUV mit new Vector2(wing,0) auf
            shape.AddVertex(p);  // ↳ Ruft shape.AddVertex mit p auf
        }  // ↳ Ende von Point
        void Tri(V a,V b,V c,string color,float wing=0){  // ↳ Definiert die lokale Funktion Tri
            var hue=new Color(color);  // ↳ Initialisiert hue mit ein neues Objekt vom Typ Color
            Point(a,hue,wing);Point(b,hue,wing);Point(c,hue,wing);  // ↳ Ruft Point auf
        }  // ↳ Ende von Tri
        if(kind==WindDust){  // ↳ Führt den Zweig aus, wenn kind==WindDust
            // A square of dust that the shader rounds off.
            var hue=new Color("a8946f");  // ↳ Initialisiert hue mit ein neues Objekt vom Typ Color
            foreach(var (x,y) in new[]{(-1f,-1f),(1f,-1f),(1f,1f),(-1f,-1f),(1f,1f),(-1f,1f)}){  // ↳ Setzt Insect fort
                shape.SetColor(hue);shape.SetNormal(V.Back);shape.SetUV(new(x,y));  // ↳ Ruft shape.SetColor mit hue auf
                shape.AddVertex(new(.5f*x,.5f*y,0));  // ↳ Ruft shape.AddVertex mit new(.5f*x,.5f*y,0) auf
            }  // ↳ Ende von Bedingung kind==WindDust
        }  // ↳ Ende von Bedingung kind==WindDust
        if(kind is AutumnLeaves or BlownLeaves){  // ↳ Führt den Zweig aus, wenn kind is AutumnLeaves or BlownLeaves
            V a=new(-.053f,0,0),tip=new(.062f,0,0);  // ↳ Legt a, tip vom Typ V an
            foreach(int s in new[]{-1,1}){  // ↳ Verarbeitet jedes s aus new[]{-1,1}
                var b=new V(-.017f,.009f,s*.041f);var c=new V(.026f,-.004f,.029f*s);  // ↳ Initialisiert b mit ein neues Objekt vom Typ V
                Tri(a,b,c,"d99b36");Tri(a,c,tip,s<0?"ca6832":"ae5a21");  // ↳ Ruft Tri auf
                Tri(new(-.077f,0,0),a,new(-.042f,0,.003f*s),"743d13");  // ↳ Ruft Tri auf
            }  // ↳ Ende von Schleife über new[]{-1,1}
        }  // ↳ Ende von Bedingung kind is AutumnLeaves or BlownLeaves
        if(kind is Bees or Butterflies){  // ↳ Führt den Zweig aus, wenn kind is Bees or Butterflies
            for(int s=-1;s<=1;s+=2){  // ↳ Wiederholt den Schritt, solange s<=1
                float x=s*(kind==Bees?.03f:.067f);  // ↳ Initialisiert x mit s*(kind==Bees?.03f:.067f)
                Tri(new(-.008f,.006f,.017f),new(.008f,.006f,.017f),new(0,.005f,-.036f),"453228");  // ↳ Ruft Tri auf
                Tri(new(0,.012f,.017f),new(.009f*s,0,.021f),new(0,.006f,-.036f),"624029");  // ↳ Ruft Tri auf
                if(kind==Bees){  // ↳ Führt den Zweig aus, wenn kind==Bees
                    Tri(new(0,0,.011f),new(x,.001f,.021f),new(x*.82f,0,-.007f),"fff5c5",s);  // ↳ Ruft Tri auf
                    Tri(new(.001f,0,0),new(x*.81f,0,-.007f),new(0,0,-.011f),"cce0d7",s);  // ↳ Ruft Tri auf
                    foreach(float z in new[]{0,-.013f})Tri(new(-.008f,.009f,z),new(.009f,.009f,z),new(0,.01f,z+.011f),"df9d28");  // ↳ Verarbeitet jedes z aus new[]{0,-.013f}
                }else{  // ↳ Ende von Bedingung kind==Bees
                    V a=new(0,0,.018f),b=new(x*.79f,0,.046f),c=new(x,0,.039f),d=new(x*.77f,0,.003f);  // ↳ Legt a, b, c, d vom Typ V an
                    V e=new(x*.71f,0,-.028f),f=new(x*.42f,0,-.042f),g=new(0,0,-.013f);  // ↳ Legt e, f, g vom Typ V an
                    Tri(a,b,d,"eb8b24",s);Tri(b,c,d,"493233",s);Tri(a,d,g,"ffbd43",s);  // ↳ Ruft Tri auf
                    Tri(g,d,e,"dd742b",s);Tri(g,e,f,"53342e",s);  // ↳ Ruft Tri auf
                    Tri(new(x*.74f,.001f,.027f),new(x*.8f,.001f,.035f),new(x*.91f,.001f,.034f),"fcefc1",s);  // ↳ Ruft Tri auf
                }  // ↳ Ende von Alternativzweig
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Bedingung kind is Bees or Butterflies
        var m=new ShaderMaterial{Shader=kind==WindDust?haze??=new(){Code=Dust}:shader??=new(){Code=Motion}};  // ↳ Initialisiert m mit ein neues Objekt vom Typ ShaderMaterial
        if(kind!=WindDust)m.SetShaderParameter("type_id",EffectId(kind));  // ↳ Der Bewegungsshader unterscheidet Laub und Insekten. Staub hat einen eigenen Shader.
        WindField.BindCargo(m);  // ↳ Ruft WindField.BindCargo mit m auf
        shape.SetMaterial(m);  // ↳ Ruft shape.SetMaterial mit m auf
        return shape.Commit();  // ↳ Liefert shape.Commit()
    }  // ↳ Ende von Insect

    internal int Quality=>quality;  // ↳ Quality liefert quality
    internal void Configure(int density)=>quality=density;  // ↳ Configure liefert quality=density
    bool wasFlying;  // ↳ Ergänzt Configure um bool wasFlying;
    ClimateGrid? habitat;  // ↳ Legt habitat vom Typ ClimateGrid? an
    // Ein ausgewachsener Falter reicht auch bei größter Darstellung knapp zehn
    // Zentimeter über seine Mitte hinaus. Drei weitere Zentimeter bleiben frei.
    internal const float WingSpace=.13f;  // ↳ Hält Flügel und Körper des größten Insekts vor der Baukante.
    internal static bool FlightBarrier(Site site)=>site.Solid&&site.Kind is not ("wood" or "apple" or "border" or "pot" or "pond" or "lake");  // ↳ Trennt Baukörper und Zäune von Blüten, offenem Wasser und Wegflächen.
    internal static float FlightRadius(V at,IReadOnlyList<Site> barriers){  // ↳ Begrenzt den Flug an der nächsten tatsächlichen Baukante.
        double free=1;  // ↳ Ein Meter reicht für den weitesten Ausschlag über der offenen Wiese.
        for(int i=0;i<barriers.Count;i++){  // ↳ Prüft die Hindernisse beim Platzieren statt in jedem Bild.
            var site=barriers[i];  // ↳ Liest den vollständigen Grundriss mit Ausrichtung und Modulzahl.
            if(Math.Abs(site.X-at.X)+Math.Abs(site.Z-at.Z)>site.Width+site.Depth+2)continue;  // ↳ Überspringt weit entfernte Gebäude auch bei schräger Lage.
            var local=site.Shape.Local(at.X,at.Z);  // ↳ Überträgt die Blüte in das gedrehte Koordinatensystem des Bauwerks.
            double side=Math.Max(0,Math.Abs(local.Across)-site.Width*.5);  // ↳ Misst den seitlichen Abstand zum nächsten Rand.
            double end=Math.Max(0,Math.Abs(local.Forward)-site.Depth*.5);  // ↳ Misst den Abstand vor oder hinter dem Gebäude.
            free=Math.Min(free,Math.Sqrt(side*side+end*end)-WingSpace);  // ↳ Verwendet an einer Gebäudeecke den kürzesten diagonalen Abstand.
            if(free<=0)return 0;  // ↳ Unterdrückt einen Flug ohne Platz für beide Flügel.
        }  // ↳ Ende der Abstandsprüfung.
        return (float)free;  // ↳ Liefert den verfügbaren Radius in Metern an die Darstellung.
    }  // ↳ Ende der Flugraumberechnung.
    internal static V BloomCentre(Site site){  // ↳ Hält die Flugmitte bei hohlen und gebogenen Beeten auf bepflanzter Fläche.
        var centre=WorldView.Locate(site);  // ↳ Behält für regelmäßige Beete die gewohnte Mitte bei.
        if(site.Form==null||site.Has(Valley.CentreOf(site)))return centre;  // ↳ Lässt Mittelpunkte innerhalb der gemalten Form unverändert.
        return WorldView.Grid(site.Form.Anchor);  // ↳ Nutzt bei einer Aussparung die bereits geprüfte Ankerzelle der Beetform.
    }  // ↳ Ende von FlightRadius

    public void Place(Valley v)  // ↳ Definiert die Aktion Place
    {  // ↳ Beginn von Place
        if(habitat==v.Climate&&wasFlying==v.FlyingDay)return;  // ↳ Prüft die Bedingung (habitat==v.Climate&&wasFlying==v.FlyingDay)retu…
        wasFlying=v.FlyingDay;  // ↳ Veranlasst bei Wetterwechsel eine neue Platzierung der Sammlerinnen.
        bool firstPlacement=habitat==null;  // ↳ Die Plätze für Bodenpartikel werden einmal pro Szene vorbereitet.
        habitat=v.Climate;  // ↳ Setzt habitat auf v.Climate
        seed=v.S.Seed;  // ↳ Setzt seed auf v.S.Seed
        Array.Clear(totals,0,BlownLeaves);  // ↳ Setzt die Gruppen von Bäumen und Blühflächen zurück. Die Bodenplätze bleiben erhalten.
        var barriers=v.S.Sites.Where(FlightBarrier).ToArray();  // ↳ Aktualisiert die Hindernisse beim Wechsel von Tageskarte oder Bebauung.
        void Add(int kind,V at,int key)  // ↳ Definiert die lokale Funktion Add
        {  // ↳ Beginn von Add
            var data=nodes[kind].Multimesh;  // ↳ Initialisiert data mit nodes[kind].Multimesh
            if(totals[kind]>=data.InstanceCount)return;  // ↳ Beendet den Aufruf, falls totals[kind]>=data.InstanceCount
            float reach=kind is Bees or Butterflies?FlightRadius(at,barriers):kind>=BlownLeaves?0:1;  // ↳ Nutzt nur bei Bienen und Faltern den freien Flugradius als vierten Darstellungswert.
            if(kind is Bees or Butterflies&&reach<=.02f)return;  // ↳ Überspringt eine vollständig eingeengte Blüte ohne einen Anzeigeplatz zu verbrauchen.
            int i=totals[kind]++;  // ↳ Initialisiert i mit totals[kind]++
            float noise=Wind.Noise(v.S.Seed,key,i);  // ↳ Initialisiert noise mit Wind.Noise(v.S.Seed,key,i)
            var roll=new Color(noise,Wind.Noise(v.S.Seed,i,149),Wind.Noise(v.S.Seed,i,key),reach);  // ↳ Gibt Flügeltakt, Größe und verfügbaren Radius an denselben Flug weiter.
            data.SetInstanceTransform(i,new(new Basis(V.Up,noise*Mathf.Tau),at));  // ↳ Ruft data.SetInstanceTransform auf
            data.SetInstanceCustomData(i,roll);  // ↳ Ruft data.SetInstanceCustomData auf
            if(dice[kind] is {} rolled)rolled[i]=roll;  // ↳ Setzt rolled[i] auf roll, falls dice[kind] is {} rolled
        }  // ↳ Ende von Add
        var beds=v.F.Tiles.ToDictionary(t=>t.Id);  // ↳ Initialisiert beds mit v.F.Tiles.ToDictionary(t=>t.Id)
        foreach(var visit in v.BeeFlights()){  // ↳ Bindet die vorhandenen Bienenmodelle an tatsächliche Ziele auf dem Hof.
            var at=WorldView.Grid(visit.Flower);  // ↳ Ermittelt at für Add.
            float flowerHeight=.25f;  // ↳ Setzt flowerHeight auf .25f;
            if(visit.Bed>0&&v.By(visit.Bed) is {} planted&&beds.TryGetValue(visit.Bed,out var crop)){  // ↳ Prüft die Bedingung (visit.Bed>0&&v.By(visit.Bed) is {}…
                flowerHeight=Architecture.BedLift(planted)+Math.Clamp(Valley.Atlas.Profiles[crop.Crop].Height*.01f,.23f,1.73f)*.75f;  // ↳ Setzt flowerHeight auf Architecture.BedLift(planted)+Math…
            }
            at.Y=(float)v.Elevation(at.X,at.Z)+flowerHeight;  // ↳ Setzt at.Y auf (float)v.Elevation(at.X,at.Z)+flow…
            Add(Bees,at,(visit.Nest.X+36)*72+visit.Nest.Z+36);  // ↳ Hält die Bewegungsvariante je Nistplatz stabil.
        }
        foreach(var site in v.S.Sites){  // ↳ Verarbeitet jedes site aus v.S.Sites
            var at=BloomCentre(site);  // ↳ Vermeidet Flugzentren über einer ausgesparten Stelle im Pinselbeet.
            at.Y=(float)v.Elevation(at.X,at.Z);  // ↳ Setzt at.Y auf (float)v.Elevation(at.X,at.Z)
            bool tree=site.Kind is "wood" or "apple";  // ↳ Initialisiert tree mit site.Kind is "wood" or "apple"
            if(tree){  // ↳ Führt den Zweig aus, wenn tree
                bool young=site.Kind=="apple"&&v.Fruit(site.Id)?.Stage<2;  // ↳ Initialisiert young mit site.Kind=="apple"&&v.Fruit(site.Id)?…
                if(young)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls young
                for(int i=0;i<10;i++)Add(AutumnLeaves,at+V.Up*(site.Kind=="apple"?3.67f:5.14f),site.Id);  // ↳ Wiederholt den Schritt, solange i<10
                if(v.F.Season!=0)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls v.F.Season!=0
                at.Y+=2.68f;  // ↳ Ergänzt at.Y um 2.68f
            }else if(site.Kind=="bed"&&beds.GetValueOrDefault(site.Id) is {Age:>0} t&&WorldView.PhaseOf(t)>=2){  // ↳ Ende von Bedingung tree
                at.Y+=Architecture.BedLift(site)+Math.Clamp(Valley.Atlas.Profiles[t.Crop].Height*.01f,.23f,1.73f)*.75f;  // ↳ Ergänzt at.Y um Architecture.BedLift(site)…
            }else if(site.Kind=="pot"||site.Kind=="border")at.Y+=.64f;  // ↳ Ende von Bedingung site.Kind=="bed"&&beds…
            else continue;  // ↳ Führt den Alternativzweig aus
            if(site.Owner!=0)Add(Bees,at,site.Id);  // ↳ Prüft die Bedingung (site.Owner!=0)Add(Bees,at,site.Id);
            if(site.Id%2==0)Add(Butterflies,at,site.Id);  // ↳ Ruft Add auf, falls site.Id%2==0
        }  // ↳ Ende von Schleife über v.S.Sites
        for(int i=0;i<94;i++){  // ↳ Wiederholt den Schritt, solange i<94
            int x=(int)(Wind.Noise(v.S.Seed,34,i)*24)-12,z=(int)(Wind.Noise(v.S.Seed,12,i)*24)-12;  // ↳ Legt x, z vom Typ int an
            var cell=new Cell(x,z);  // ↳ Initialisiert cell mit ein neues Objekt vom Typ Cell
            var at=new V(x+.5f,(float)v.Elevation(x+.5,z+.5)+.25f,z+.5f);  // ↳ Initialisiert at mit ein neues Objekt vom Typ V
            if(v.At(cell)!=null||v.FloraAt(cell).Bloom<.7f)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls v.At(cell)!=null||v.FloraAt(cell).Bloom<…
            if(i%6==0&&v.Land(cell)?.Owner!=0)Add(Bees,at,i);  // ↳ Prüft die Bedingung (i%6==0&&v.Land(cell)?.Owner!=0)Add(Bees,at,i);
            if(i%9==0)Add(Butterflies,at,i);  // ↳ Ruft Add auf, falls i%9==0
        }  // ↳ Ende von Zählschleife
        if(firstPlacement)for(int kind=BlownLeaves;kind<=WindDust;kind++)  // ↳ Bereitet die beiden Gruppen vor, die der Wind vom Boden hebt.
            for(int i=0;i<nodes[kind].Multimesh.InstanceCount;i++)Add(kind,V.Zero,1000*EffectId(kind)+i);  // ↳ Verwendet dieselben Zufallswerte wie bisher für jedes Blatt und jede Staubwolke.
    }  // ↳ Ende von Place

    // Fields that give dust, the strongest regional gust of the moment and
    // whether leaves lie open and dry enough for the wind.
    internal void Conditions(float dusty,float strongest,bool leaves){dust=dusty;gust=strongest;loose=leaves;}  // ↳ Definiert die Aktion Conditions

    // The fields of the wind map (dust, height, litter, blossom) and the spot
    // the view looks at (bp_focus). Seats move only once it has gone two metres.
    internal void Ground(ReadOnlySpan<byte> pickup,int revision,Vector2 centre)  // ↳ Definiert die Aktion Ground
    {  // ↳ Beginn von Ground
        if(revision!=groundRevision){pickup.CopyTo(ground);groundRevision=revision;}  // ↳ Führt den Zweig aus, wenn revision!=groundRevision
        if(view.DistanceTo(centre)>=2)view=centre;  // ↳ Setzt view auf centre, falls view.DistanceTo(centre)>=2
    }  // ↳ Ende von Ground

    // Field index times four plus copy for each drawn instance, -1 when free.
    internal ReadOnlySpan<int> Seats(int kind)=>seats[kind]!.AsSpan(0,nodes[kind].Multimesh.VisibleInstanceCount);  // ↳ Seats liefert seats[kind]!.AsSpan(0,nodes[kind]…

    void Seat(int kind,int count)  // ↳ Definiert die Aktion Seat
    {  // ↳ Beginn von Seat
        seatedFor[kind]=(groundRevision,view,count);  // ↳ Setzt seatedFor[kind] auf (groundRevision,view,count)
        var data=nodes[kind].Multimesh;  // ↳ Initialisiert data mit nodes[kind].Multimesh
        var taken=seats[kind]!;  // ↳ Initialisiert taken mit seats[kind]!
        var rolled=dice[kind]!;  // ↳ Initialisiert rolled mit dice[kind]!
        // Copies: leaves from 8, 20 and 45 units of litter, dust from a
        // source of 1, 30 and 70 percent. A fixed shuffle spreads the seats
        // over the view when there are more fields than instances.
        int channel=kind==BlownLeaves?2:0,radius=kind==BlownLeaves?13:15;  // ↳ Legt channel, radius vom Typ int an
        int cx=(int)MathF.Floor(view.X)+36,cz=(int)MathF.Floor(view.Y)+36;  // ↳ Legt cx, cz vom Typ int an
        var wanted=new List<(float Order,int Slot)>();  // ↳ Initialisiert wanted mit ein neues Objekt vom Typ List<(float Order,int Slot)>
        for(int z=Math.Max(0,cz-radius);z<=Math.Min(Span-1,cz+radius);z++)  // ↳ Wiederholt den Schritt, solange z<=Math.Min(Span-1,cz+radius)
            for(int x=Math.Max(0,cx-radius);x<=Math.Min(Span-1,cx+radius);x++){  // ↳ Wiederholt den Schritt, solange x<=Math.Min(Span-1,cx+radius)
                int i=z*Span+x,amount=ground[4*i+channel];  // ↳ Legt i, amount vom Typ int an
                int copies=kind==BlownLeaves?(amount>=8?1:0)+(amount>=20?1:0)+(amount>=45?1:0)  // ↳ Initialisiert copies mit je nach kind==BlownLeaves entweder (amount>=8?1:0)+… oder (amount>=3?1:0)+…
                    :(amount>=3?1:0)+(amount>=77?1:0)+(amount>=179?1:0);  // ↳ Ergänzt den Wert für copies
                for(int c=0;c<copies;c++)wanted.Add((c+Wind.Noise(seed,i,31*EffectId(kind)+c),4*i+c));  // ↳ Mischt die Startplätze mit der festen Kennung der jeweiligen Gruppe.
            }  // ↳ Ende von Zählschleife
        wanted.Sort();  // ↳ Ruft wanted.Sort auf
        if(wanted.Count>count)wanted.RemoveRange(count,wanted.Count-count);  // ↳ Ruft wanted.RemoveRange auf, falls wanted.Count>count
        var open=wanted.Select(w=>w.Slot).ToHashSet();  // ↳ Initialisiert open mit wanted.Select(w=>w.Slot).ToHashSet()
        var moved=new List<int>();  // ↳ Initialisiert moved mit ein neues Objekt vom Typ List<int>
        for(int n=0;n<taken.Length;n++){  // ↳ Wiederholt den Schritt, solange n<taken.Length
            if(taken[n]<0)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls taken[n]<0
            if(n<count&&open.Remove(taken[n]))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls n<count&&open.Remove(taken[n])
            taken[n]=-1;moved.Add(n);  // ↳ Setzt taken[n] auf -1
        }  // ↳ Ende von Zählschleife
        int next=0;  // ↳ Initialisiert next mit 0
        foreach(var (_,slot) in wanted){  // ↳ Setzt Seat fort
            if(!open.Contains(slot))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !open.Contains(slot)
            while(taken[next]>=0)next++;  // ↳ Wiederholt den Block, solange taken[next]>=0
            taken[next]=slot;moved.Add(next);  // ↳ Setzt taken[next] auf slot
        }  // ↳ Ende von Seat
        foreach(int n in moved){  // ↳ Verarbeitet jedes n aus moved
            int slot=taken[n],i=slot>>2;  // ↳ Legt slot, i vom Typ int an
            var at=slot<0?V.Zero:new V(i%Span-36+.5f,0,i/Span-36+.5f);  // ↳ Initialisiert at mit je nach slot<0 entweder V.Zero oder new V(i%Span-36+…
            data.SetInstanceTransform(n,new(new Basis(V.Up,rolled[n].R*Mathf.Tau),at));  // ↳ Ruft data.SetInstanceTransform auf
            data.SetInstanceCustomData(n,rolled[n] with {A=slot<0?0:1});  // ↳ Ruft data.SetInstanceCustomData auf
        }  // ↳ Ende von Schleife über moved
    }  // ↳ Ende von Seat

    public void Show(int season,string weather,float day)  // ↳ Definiert die Aktion Show
    {  // ↳ Beginn von Show
        bool fly=season<3&&day>.3f&&weather is "sun" or "cloud";  // ↳ Initialisiert fly mit season<3&&day>.3f&&weather is "sun" or…
        // Leaves and dust leave the ground where the gust at the place
        // reaches their threshold. A gap speeds the open wind up by a third.
        float strongest=gust*1.35f;  // ↳ Initialisiert strongest mit gust*1.35f
        for(int k=0;k<nodes.Length;k++){  // ↳ Wiederholt den Schritt, solange k<nodes.Length
            bool on=quality!=0&&totals[k]!=0&&k switch{  // ↳ Zeigt nur belegte Gruppen bei eingeschalteten Umgebungsdetails.
                AutumnLeaves=>season==2,  // ↳ Im Herbst fallen Blätter von den Bäumen.
                BlownLeaves=>loose&&strongest>=ClimateGrid.LeafGust&&weather is "sun" or "cloud",  // ↳ Nur ausreichend starke Böen heben trockenes Laub an.
                WindDust=>dust>0&&strongest>=ClimateGrid.DustGust,  // ↳ Staub braucht eine trockene Quelle und kräftigen Wind.
                _=>fly};  // ↳ Bienen und Falter fliegen bei passendem Wetter und Tageslicht.
            if(nodes[k].Visible!=on)nodes[k].Visible=on;  // ↳ Setzt nodes[k].Visible auf on, falls nodes[k].Visible!=on
            if(!on)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !on
            int count=Math.Min(totals[k],1+(int)(totals[k]*(quality switch{1=>.23f,2=>.56f,_=>1f})));  // ↳ Initialisiert count mit den kleineren Wert aus (totals[k],1+(int)(totals[k]*(quality…
            if(nodes[k].Multimesh.VisibleInstanceCount!=count)nodes[k].Multimesh.VisibleInstanceCount=count;  // ↳ Setzt nodes[k].Multimesh… auf count, falls nodes[k].Multimesh.VisibleInstanceCount!…
            if(k>=BlownLeaves&&seatedFor[k]!=(groundRevision,view,count))Seat(k,count);  // ↳ Passt bei geänderter Sicht die Bodenplätze für Laub und Staub an.
        }  // ↳ Ende von Zählschleife
    }  // ↳ Ende von Show

    // Im Insektenflug begrenzt der vierte Instanzwert die weite Schleife und den engen Bogen an der Blüte.
    const string Motion="""
        shader_type spatial;
        render_mode cull_disabled;
        """+WindField.Code+WindField.Cargo+"""
        uniform int type_id;
        void vertex(){
            vec3 eye=MAIN_CAM_INV_VIEW_MATRIX[3].xyz;
            vec3 start=MODEL_MATRIX[3].xyz;
            vec3 dice=INSTANCE_CUSTOM.xyz;
            float a=dice.x*6.283;
            float t=bp_wind.w*(.74+.57*dice.y)+a;
            vec3 p=VERTEX;
            float size=.75+.49*dice.z;
            uint id=uint(INSTANCE_ID);
            if(type_id==1){
                // A leaf leaves the crown and falls for about four seconds
                // while the air of each place carries it, then lies a moment.
                float rate=.173*(.74+.57*dice.y);
                float run=bp_wind.w*rate+dice.z;
                float life=fract(run);
                vec2 r=roll2(id,uint(run));
                vec2 release=start.xz+(r-.5)*3.4;
                float fall=smoothstep(0.,.62,life);
                vec2 at=carried(release,min(16.,.82*bp_wind.z*min(life,.62)/rate));
                float spin=t*5.*(1.-step(.62,life));
                p.yz=mat2(vec2(cos(spin),sin(spin)),vec2(-sin(spin),cos(spin)))*p.yz;
                start=vec3(at.x,mix(start.y-.5*r.y,ground_at(at)+.03,fall),at.y);
                start.xz+=vec2(.22*sin(t*3.),.17*cos(t*2.1))*(1.-fall);
                size*=smoothstep(0.,.05,life)*(1.-smoothstep(.88,1.,life))*smoothstep(.0,.39,bp_season.y);
            }else if(type_id==4){
                // Leaves lying open. At each crest of a gust that reaches
                // 4.5 m/s at their place a few lift off and tumble one to five
                // metres along its air, to rest where it lets go: at the foot
                // of a wall, in the pocket behind it, before a fence.
                float run=bp_drift.w*.247/6.2831853+dice.x;
                float round_=fract(run);
                vec2 spawn=start.xz+(roll2(id,uint(run))-.5)*.9;
                float strength=bp_wind.z*air_stream(spawn).z;
                float lift=clamp((strength-4.5)/4.5,0.,1.);
                vec2 crest=gust_clock(spawn);
                float lifted=step(7.5,ground_of(spawn).b*255.)*step(4.5,strength)*step(crest.x,round_*crest.y);
                // Seated around the spot the view looks at (Seat).
                vec2 off=abs(spawn-bp_focus.xz);
                float moving=clamp(crest.x/1.6,0.,1.);
                vec2 at=carried(spawn,(1.+4.*lift)*smoothstep(0.,1.,moving));
                float spin=(7.+9.*lift)*moving;
                p.yz=mat2(vec2(cos(spin),sin(spin)),vec2(-sin(spin),cos(spin)))*p.yz;
                start=vec3(at.x,ground_at(at)+.03+(.08+.3*lift)*sin(3.1415927*moving),at.y);
                size*=INSTANCE_CUSTOM.w*lifted*smoothstep(0.,.15,crest.x)*(1.-smoothstep(.5*crest.y,.9*crest.y,crest.x))
                    *(1.-smoothstep(.9,1.,round_))*(1.-smoothstep(9.,13.,max(off.x,off.y)));
            }else{
                float theta=1.71*t+sin(t*.96);
                float approach=smoothstep(-.89,.2,sin(t*.89+a));
                float far_radius=min(.447+.45*dice.y,INSTANCE_CUSTOM.w);
                float near_radius=min(.117,.44*far_radius);
                float radius=mix(near_radius,far_radius,approach);
                start.xz+=vec2(sin(theta),cos(theta))*radius;
                start.y+=.118+approach*(.28+.21*cos(t*4.7))+.042*sin(t*6.);
                float flap=.41+.89*sin(t*(type_id==2?78.:32.));
                p.y+=abs(p.x)*sin(flap);
                p.x*=cos(flap);
                p.xz=mat2(vec2(sin(theta),cos(theta)),vec2(cos(theta),-sin(theta)))*p.xz;
                if(type_id==3&&dice.y<.35)COLOR.rgb=COLOR.bgr;
            }
            if(type_id!=4)size*=1.-smoothstep(14.,28.,distance(start,eye));
            size*=smoothstep(.38,1.27,distance(start,eye));
            VERTEX=transpose(mat3(MODEL_MATRIX))*(start+p*size-MODEL_MATRIX[3].xyz);
        }
        void fragment(){
            vec3 c=COLOR.rgb;
            if(!FRONT_FACING)NORMAL=-NORMAL;
            ALBEDO=OUTPUT_IS_SRGB?c:pow(c,vec3(2.2));
            BACKLIGHT=ALBEDO*.47;
            EMISSION=ALBEDO*.057;
            ROUGHNESS=.84;
        }
        """;  // ↳ Ergänzt das Feld Motion

    // One puff per crest of the gust front. Dry, bare ground gives dust
    // once the gust at the place reaches 5.5 m/s. The puff rises, drifts
    // with the air of the place and thins out.
    const string Dust="""
        shader_type spatial;
        render_mode blend_mix,depth_draw_never,cull_disabled,unshaded,shadows_disabled;
        """+WindField.Code+WindField.Cargo+"""
        varying float opacity;
        varying vec2 disc;
        varying float grain;
        void vertex(){
            vec3 dice=INSTANCE_CUSTOM.xyz;
            uint id=uint(INSTANCE_ID);
            float run=bp_drift.w*.247/6.2831853+dice.x;
            float round_=fract(run);
            vec2 spawn=MODEL_MATRIX[3].xz+(roll2(id,uint(run))-.5)*.9;
            float strength=bp_wind.z*air_stream(spawn).z;
            vec2 crest=gust_clock(spawn);
            float source=ground_of(spawn).r;
            float age=clamp(crest.x/3.5,0.,1.);
            vec2 at=carried(spawn,min(16.,.8*strength*crest.x));
            vec2 off=abs(spawn-bp_focus.xz);
            opacity=INSTANCE_CUSTOM.w*step(.01,source)*step(5.5,strength)*step(crest.x,round_*crest.y)
                *(.14+.22*source)*smoothstep(0.,.06,age)*(1.-smoothstep(.4,1.,age))
                *(1.-smoothstep(.9,1.,round_))*(1.-smoothstep(10.,15.,max(off.x,off.y)));
            vec3 start=vec3(at.x,ground_at(at)+.12+(.5+1.3*source)*sqrt(age),at.y);
            float size=(.35+1.6*age)*(.8+.4*dice.y)*step(.001,opacity);
            disc=UV;
            grain=dice.z*6.2831853;
            vec3 corner=INV_VIEW_MATRIX[0].xyz*VERTEX.x+INV_VIEW_MATRIX[1].xyz*VERTEX.y;
            VERTEX=transpose(mat3(MODEL_MATRIX))*(start+corner*size-MODEL_MATRIX[3].xyz);
        }
        void fragment(){
            vec3 c=COLOR.rgb;
            ALBEDO=(OUTPUT_IS_SRGB?c:pow(c,vec3(2.2)))*(.32+.68*bp_light.w);
            // A lumpy rather than a round cloud.
            float lump=.72+.28*sin(disc.x*4.1+grain)*sin(disc.y*3.7+1.7*grain);
            ALPHA=opacity*lump*(1.-smoothstep(.1,1.,dot(disc,disc)));
        }
        """;  // ↳ Ergänzt das Feld Dust
}  // ↳ Ende von LivingAir
