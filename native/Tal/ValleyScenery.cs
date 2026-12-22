using Godot;  // ↳ Importiert Godot
using static System.MathF;  // ↳ Importiert System.MathF
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Landscape  // ↳ Definiert die Klasse Landscape
{  // ↳ Beginn von Landscape
    // A single world seed can be retained. This owns only immutable mesh data
    // and textures. Each loaded scene supplies its own mutable shader uniforms.
    enum Layer { Trees, Pines, Plants, Stones }  // ↳ Definiert die Aufzählung Layer
    sealed record Group(string Name,MultiMesh Mesh,Layer Type,bool Shadows);  // ↳ Definiert den Datensatz Group
    sealed record Vista(uint Seed,Texture2D Grain,ArrayMesh Land,ArrayMesh Water,Texture2D Bank,List<Group> Groups,Wild[] Wilds);  // ↳ Dazu die Punkte von Wald, See und Bach für das Hörmodell.
    static Vista? lastVista;  // ↳ Legt lastVista vom Typ Vista? an
    /// <summary>
    /// Forest, lake and brook around the farm as the hearing model needs them (BP-104.06), for the world that is drawn.
    /// Empty until the landscape of this seed has been built.
    /// </summary>
    internal static IReadOnlyList<Wild> WildsOf(uint seed)=>lastVista?.Seed==seed?lastVista.Wilds:[];  // ↳ Nur die Punkte der gezeichneten Welt.
    internal int SectorCount=>sectors.Count(s=>s.Node.Visible);  // ↳ SectorCount liefert sectors.Count(s=>s.Node.Visible)
    internal Mesh? Horizon {get;private set;}  // ↳ Definiert die Eigenschaft Horizon vom Typ Mesh?
    internal Material Field=>groundFinish;  // ↳ Field liefert groundFinish

    static void Batch(List<Group> groups,string label,Geometry geometry,List<Transform3D> transforms,Layer type,bool shadows)  // ↳ Definiert die Aktion Batch
    {  // ↳ Beginn von Batch
        if(transforms.Count==0)return;  // ↳ Beendet den Aufruf, falls transforms.Count==0
        var mesh=geometry.Bake();  // ↳ Initialisiert mesh mit geometry.Bake()
        var sections=new Dictionary<Vector2I,List<Transform3D>>();  // ↳ Initialisiert sections mit ein neues Objekt vom Typ Dictionary<Vector2I,List<Transform3D>>
        // Far, small trees are coalesced by quadrant to reduce driver work.
        float pitch=label is "Laubwald" or "Nadelwald"?84:44;  // ↳ Initialisiert pitch mit je nach label is "Laubwald" or… entweder 84 oder 44
        foreach(var t in transforms){  // ↳ Verarbeitet jedes t aus transforms
            var cell=new Vector2I((int)Floor(t.Origin.X/pitch),(int)Floor(t.Origin.Z/pitch));  // ↳ Initialisiert cell mit ein neues Objekt vom Typ Vector2I
            if(!sections.TryGetValue(cell,out var list))sections[cell]=list=[];  // ↳ Setzt sections[cell] auf list=[], falls !sections.TryGetValue(cell,out var list)
            list.Add(t);  // ↳ Ergänzt t in list
        }  // ↳ Ende von Schleife über transforms
        foreach(var (cell,instances) in sections){  // ↳ Setzt Batch fort
            var group=new MultiMesh {  // ↳ Initialisiert group mit ein neues Objekt vom Typ MultiMesh
                TransformFormat=MultiMesh.TransformFormatEnum.Transform3D,  // ↳ Setzt TransformFormat auf MultiMesh.TransformFormatEnum.Transform3D
                Mesh=mesh, InstanceCount=instances.Count  // ↳ Setzt Mesh auf mesh
            };  // ↳ Ende von Anfangswerte
            for(int i=0;i<instances.Count;i++)group.SetInstanceTransform(i,instances[i]);  // ↳ Wiederholt den Schritt, solange i<instances.Count
            groups.Add(new(label+cell.X+"_"+cell.Y,group,type,shadows));  // ↳ Ergänzt new(label+cell.X+"_"+cell.Y… in groups
        }  // ↳ Ende von Batch
    }  // ↳ Ende von Batch

    void Mount(Vista vista,ShaderMaterial soil,ShaderMaterial deciduous,ShaderMaterial pine,ShaderMaterial plants)  // ↳ Definiert die Aktion Mount
    {  // ↳ Beginn von Mount
        var stone=Finish(Rock,vista.Grain);  // ↳ Initialisiert stone mit Finish(Rock,vista.Grain)
        var crowns=new Dictionary<string,ShaderMaterial>();  // ↳ Ein Laubmaterial je Waldbaumart (BP-103.04).
        // Buchen und der ferne Laubwald treiben als Buche aus, Ahorn als Ahorn, Gebüsch mit dem Jungwuchs.
        ShaderMaterial Crown(string name)  // ↳ Material nach dem Namen der Gruppe.
        {  // ↳ Beginn von Crown
            string kind=name.StartsWith("Buchen",StringComparison.Ordinal)||name.StartsWith("Laubwald",StringComparison.Ordinal)?"beech":  // ↳ Buche und Laubwald.
                name.StartsWith("Ahorn",StringComparison.Ordinal)?"maple":"shrub";  // ↳ Ahorn, sonst Gebüsch.
            if(kind=="shrub")return deciduous;  // ↳ Gebüsch teilt das Material mit dem Jungwuchs.
            if(crowns.TryGetValue(kind,out var crown))return crown;  // ↳ Ein Material je Art.
            crown=(ShaderMaterial)deciduous.Duplicate();finishes.Add(crown);climates.Add(crown);  // ↳ Gleiche Einstellungen, eigener Austrieb.
            LeafoutMap.BindWild(crown,kind);  // ↳ Liest den Austrieb dieser Art aus dem Kern.
            return crowns[kind]=crown;  // ↳ Merkt das Material für weitere Gruppen.
        }  // ↳ Ende von Crown
        foreach(var group in vista.Groups){  // ↳ Verarbeitet jedes group aus vista.Groups
            var material=group.Type switch{Layer.Stones=>stone,Layer.Pines=>pine,Layer.Plants=>plants,_=>Crown(group.Name)};  // ↳ Laubbäume und Gebüsch nach ihrer Art.
            AddChild(new MultiMeshInstance3D{  // ↳ Hängt new MultiMeshInstance3D{ Name… in den Szenenbaum ein
                Name=group.Name,Multimesh=group.Mesh,MaterialOverride=material,  // ↳ Setzt Name auf group.Name
                CastShadow=group.Shadows?GeometryInstance3D.ShadowCastingSetting.On:GeometryInstance3D.ShadowCastingSetting.Off  // ↳ Setzt CastShadow auf je nach group.Shadows entweder GeometryInstance3… oder GeometryInstance3…
            });  // ↳ Ende von Anfangswerte
        }  // ↳ Ende von Schleife über vista.Groups
        Horizon=vista.Land;  // ↳ Setzt Horizon auf vista.Land
        var outskirts=(ShaderMaterial)soil.Duplicate();  // ↳ Initialisiert outskirts mit (ShaderMaterial)soil.Duplicate()
        Haven.Get("Gras","Ferne").Bind(outskirts,"sod");  // ↳ Ruft Bind auf
        outskirts.SetShaderParameter("offsite",true);  // ↳ Ruft outskirts.SetShaderParameter auf
        climates.Add(outskirts);  // ↳ Ergänzt outskirts in climates
        AddChild(new MeshInstance3D {  // ↳ Hängt new MeshInstance3D { Name… in den Szenenbaum ein
            Name="Auenboden",Mesh=vista.Land,MaterialOverride=outskirts,  // ↳ Setzt Name auf "Auenboden"
            CastShadow=GeometryInstance3D.ShadowCastingSetting.Off  // ↳ Setzt CastShadow auf GeometryInstance3D.ShadowCastingSetting…
        });  // ↳ Ende von Anfangswerte
        var water=Finish(Ripple,vista.Grain);  // ↳ Initialisiert water mit Finish(Ripple,vista.Grain)
        water.SetShaderParameter("riverbank",vista.Bank);  // ↳ Ruft water.SetShaderParameter auf
        AddChild(new MeshInstance3D {  // ↳ Hängt new MeshInstance3D { Name="See"… in den Szenenbaum ein
            Name="See",Mesh=vista.Water,MaterialOverride=water,  // ↳ Setzt Name auf "See"
            CastShadow=GeometryInstance3D.ShadowCastingSetting.Off  // ↳ Setzt CastShadow auf GeometryInstance3D.ShadowCastingSetting…
        });  // ↳ Ende von Anfangswerte
    }  // ↳ Ende von Mount

    static Vista Surroundings(uint seed)  // ↳ Definiert Surroundings mit Rückgabetyp Vista
    {  // ↳ Beginn von Surroundings
        var rng=new Random(unchecked((int)seed));  // ↳ Initialisiert rng mit ein neues Objekt vom Typ Random
        var groups=new List<Group>();  // ↳ Initialisiert groups mit ein neues Objekt vom Typ List<Group>
        var shade=new List<(Vector3 centre,float radius)>();  // ↳ Initialisiert shade mit ein neues Objekt vom Typ List<(Vector3 centre,float radius)>
        List<Transform3D>[] trees=[[],[],[],[],[]];  // ↳ Initialisiert trees mit [[],[],[],[],[]]
        List<Transform3D> shrubs=[], flowers=[], reeds=[];  // ↳ Legt shrubs, flowers, reeds vom Typ List<Transform3D> an
        var wilds=new List<Wild>();  // ↳ Jeder Waldbaum wird auch für das Hörmodell vermerkt.
        float Range(float low,float high) => low+rng.NextSingle()*(high-low);  // ↳ Definiert die lokale Funktion Range
        Transform3D Place(Vector3 centre,float width,float height) =>  // ↳ Definiert die lokale Funktion Place
            new(new Basis(Up,Range(0,Tau)).Scaled(new(width,height,width)),centre);  // ↳ Ergänzt die Deklaration von Place
        // Keep the southern sight line open when zooming between plots.
        for(int i=0;i<720;i++) {  // ↳ Wiederholt den Schritt, solange i<720
            float x=Range(-117,117),z=Range(-120,115);  // ↳ Legt x, z vom Typ float an
            float edge=Max(Abs(x),Abs(z));  // ↳ Initialisiert edge mit Max(Abs(x),Abs(z))
            if(LotMargin(x,z,seed)<4||edge<40||z>32 && Abs(x)<32 && z<69)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls LotMargin(x,z,seed)<4||edge<40||z>32 &&…
            if(Noise(x*.043f,z*.043f,seed+21)<.32f)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls Noise(x*.043f,z*.043f,seed+21)<.32f
            float y=Height(x,z,seed);  // ↳ Initialisiert y mit Height(x,z,seed)
            if(y<-.03f)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls y<-.03f
            bool distant=edge>73;  // ↳ Initialisiert distant mit edge>73
            if(!distant&&shade.Exists(c=> (c.centre.X-x)*(c.centre.X-x)+(c.centre.Z-z)*(c.centre.Z-z)<21))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !distant&&shade.Exists(c=> (c.centre.X-x…
            bool pine=rng.NextSingle()<(edge>55?.57f:.21f);  // ↳ Initialisiert pine mit rng.NextSingle()<(edge>55?.57f:.21f)
            float size=Range(.65f,1.28f)*(distant?1.11f:1);  // ↳ Initialisiert size mit Range(.65f,1.28f)*(distant?1.11f:1)
            int type=distant?(pine?4:3):(pine?2:rng.Next(2));  // ↳ Initialisiert type mit je nach distant entweder (pine?4:3) oder (pine?2:rng.Next…
            Vector3 at=new(x,y,z);  // ↳ Initialisiert at mit eine neue Instanz mit (x,y,z)
            trees[type].Add(Place(at,size,size*Range(.81f,1.23f)));  // ↳ Ergänzt Place(at,size,size*Range(.81f,1… in trees[type]
            wilds.Add(new(pine?Wild.Conifer:Wild.Broadleaf,x,z));  // ↳ Laub- oder Nadelbaum an derselben Stelle, ohne einen weiteren Zufallszug.
            if(edge<110)shade.Add((at,(pine?2.3f:3.74f)*size));  // ↳ Ergänzt (at,(pine?2.3f:3.74f)*size) in shade, falls edge<110
        }  // ↳ Ende von Zählschleife
        Batch(groups,"Buchen",Broadleaf(rng,new("577633"),false),trees[0],Layer.Trees,true);  // ↳ Ruft Batch auf
        Batch(groups,"Ahorn",Broadleaf(rng,new("779133"),false),trees[1],Layer.Trees,true);  // ↳ Ruft Batch auf
        Batch(groups,"Fichten",Spruce(rng,false),trees[2],Layer.Pines,true);  // ↳ Ruft Batch auf
        Batch(groups,"Laubwald",Broadleaf(rng,new("526d37"),true),trees[3],Layer.Trees,false);  // ↳ Ruft Batch auf
        Batch(groups,"Nadelwald",Spruce(rng,true),trees[4],Layer.Pines,false);  // ↳ Ruft Batch auf
        for(int i=0;i<290;i++) {  // ↳ Wiederholt den Schritt, solange i<290
            float x=Range(-54,54),z=Range(-59,51);  // ↳ Legt x, z vom Typ float an
            if(LotMargin(x,z,seed)<2||Max(Abs(x),Abs(z))<38)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls LotMargin(x,z,seed)<2||Max(Abs(x),Abs(z)…
            float y=Height(x,z,seed);  // ↳ Initialisiert y mit Height(x,z,seed)
            if(y<-.23f)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls y<-.23f
            var at=new Vector3(x,y,z);  // ↳ Initialisiert at mit ein neues Objekt vom Typ Vector3
            float size=Range(.35f,1.2f);  // ↳ Initialisiert size mit Range(.35f,1.2f)
            shrubs.Add(Place(at,size,size*Range(.54f,1.12f)));  // ↳ Ergänzt Place(at,size,size*Range(.54f,1… in shrubs
            shade.Add((at,size*1.5f));  // ↳ Ergänzt (at,size*1.5f) in shade
        }  // ↳ Ende von Zählschleife
        var bush=new Geometry();  // ↳ Initialisiert bush mit ein neues Objekt vom Typ Geometry
        for(int i=0;i<3;i++)Crown(bush,rng,Radial(2.07f*i)*.42f+Up*.31f,new(.7f,.76f,.7f),new("637f3d"),true);  // ↳ Wiederholt den Schritt, solange i<3
        Batch(groups,"Gebüsch",bush,shrubs,Layer.Trees,true);  // ↳ Ruft Batch auf
        for(int i=0;i<2700;i++) {  // ↳ Wiederholt den Schritt, solange i<2700
            float x=Range(-26,61),z=Range(-73,-37.4f);  // ↳ Legt x, z vom Typ float an
            float h=Height(x,z,seed);  // ↳ Initialisiert h mit Height(x,z,seed)
            if(h>-.23f||h<-.91f||Noise(x*.27f,z*.27f,seed+19)<.46f)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls h>-.23f||h<-.91f||Noise(x*.27f,z*.27f…
            reeds.Add(Place(new(x,h-.16f,z),Range(.65f,1.3f),Range(.72f,1.42f)));  // ↳ Ergänzt Place(new(x,h-.16f,z),Range(.65f… in reeds
        }  // ↳ Ende von Zählschleife
        Batch(groups,"Schilf",Verge(rng,true),reeds,Layer.Plants,false);  // ↳ Ruft Batch auf
        for(int i=0;i<650;i++) {  // ↳ Wiederholt den Schritt, solange i<650
            float x=Range(-43,43),z=Range(-43,43);  // ↳ Legt x, z vom Typ float an
            float edge=Max(Abs(x),Abs(z));  // ↳ Initialisiert edge mit Max(Abs(x),Abs(z))
            if(edge>=38.3f && LotMargin(x,z,seed)>1 && Height(x,z,seed)>=0){  // ↳ Führt den Zweig aus, wenn edge>=38.3f && LotMargin(x,z,seed)>1 &&…
                flowers.Add(Place(new(x,Height(x,z,seed)-.05f,z),1,Range(.66f,1.26f)));  // ↳ Ergänzt Place(new(x,Height(x,z,seed)-… in flowers
            }  // ↳ Ende von Bedingung edge>=38.3f && LotMargin(x,z…
        }  // ↳ Ende von Zählschleife
        Batch(groups,"Blumen",Verge(rng,false),flowers,Layer.Plants,false);  // ↳ Ruft Batch auf
        // The extra relief is purely visual and stays off the floodplain.
        var stoneGroups=new List<Transform3D>();  // ↳ Initialisiert stoneGroups mit ein neues Objekt vom Typ List<Transform3D>
        for(int k=0;k<1100;k++){  // ↳ Wiederholt den Schritt, solange k<1100
            float x=Range(-24,57),z=Range(-78,-38.9f);  // ↳ Legt x, z vom Typ float an
            float y=Height(x,z,seed);  // ↳ Initialisiert y mit Height(x,z,seed)
            float slope=Abs(y-Height(x,z+1,seed));  // ↳ Initialisiert slope mit Abs(y-Height(x,z+1,seed))
            bool steep=slope>.55f && y>-.1f;  // ↳ Initialisiert steep mit slope>.55f && y>-.1f
            if(LotMargin(x,z,seed)<3)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls LotMargin(x,z,seed)<3
            if(!steep && (y<-.74f || y>.06f))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !steep && (y<-.74f || y>.06f)
            if(Noise(x*.19f,z*.19f,seed+57)<.58f)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls Noise(x*.19f,z*.19f,seed+57)<.58f
            float baseSize=steep?Range(.63f,1.44f):Range(.17f,.61f);  // ↳ Initialisiert baseSize mit je nach steep entweder Range(.63f,1.44f) oder Range(.17f,.61f)
            for(int j=0;j<3;j++){  // ↳ Wiederholt den Schritt, solange j<3
                float sx=x+Range(-.7f,.7f)*baseSize,sz=z+Range(-.52f,.52f)*baseSize;  // ↳ Legt sx, sz vom Typ float an
                float size=baseSize*(1-.28f*j);  // ↳ Initialisiert size mit baseSize*(1-.28f*j)
                var contact=new Vector3(sx,Height(sx,sz,seed)-.19f*size,sz);  // ↳ Initialisiert contact mit ein neues Objekt vom Typ Vector3
                stoneGroups.Add(Place(contact,size,size*Range(.66f,1.39f)));  // ↳ Ergänzt Place(contact,size,size*Range(… in stoneGroups
                shade.Add((contact,size*1.12f));  // ↳ Ergänzt (contact,size*1.12f) in shade
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Zählschleife
        Batch(groups,"Ufersteine",Outcrop(rng),stoneGroups,Layer.Stones,true);  // ↳ Ruft Batch auf
        wilds.AddRange(Waters(seed));  // ↳ Dazu Auensee und Talbach.
        return new(seed,Turf(seed),Ground(seed,shade).Bake(),Water(seed).Bake(),Shore(seed,shade),groups,wilds.ToArray());  // ↳ Liefert eine neue Instanz mit (seed,Turf(seed),Ground(seed,shade).Bake()…
    }  // ↳ Ende von Surroundings

    /// <summary>
    /// The Auensee and the Talbach for the hearing model. The lake lies where the ground sinks below the water level,
    /// sampled every four metres. The brook is not drawn yet. It comes down from the hills in the north-west and enters
    /// the lake at the point of the north-western shore that lies closest to 2/-72, as the Talbach of the countryside does.
    /// </summary>
    static IEnumerable<Wild> Waters(uint seed)  // ↳ Punkte von See und Bach, fest je Startwert.
    {  // ↳ Beginn von Waters
        Wild mouth=default;float best=float.MaxValue;  // ↳ Mündung des Bachs am Seeufer.
        for(float x=-27;x<=61;x+=4)  // ↳ Über die ganze Breite des Sees.
            for(float z=-80;z<=-36;z+=4){  // ↳ Vom Hofrand bis zum Nordufer.
                if(Height(x,z,seed)>=WaterLevel-.05f)continue;  // ↳ Nur Stellen, die sicher unter Wasser liegen.
                yield return new(Wild.Lake,x,z);  // ↳ Ein Punkt stilles Wasser.
                float aim=(x-2)*(x-2)+(z+72)*(z+72);  // ↳ Abstand zum Ziel der Mündung im Nordwesten.
                if(aim<best){best=aim;mouth=new(Wild.Brook,x,z);}  // ↳ Die nächste Wasserstelle wird zur Mündung.
            }  // ↳ Ende der Zeile.
        if(best==float.MaxValue)yield break;  // ↳ Ohne See auch kein Bach.
        for(int n=0;n<=12;n++){  // ↳ Dreizehn Punkte bachaufwärts.
            float u=n/12f;  // ↳ Anteil des Laufs von der Mündung bis 44 m nach Norden.
            yield return new(Wild.Brook,mouth.X-14*u+3*Sin(u*9),mouth.Z-44*u);  // ↳ Der Bach windet sich nach Nordwesten in den Wald hinauf.
        }  // ↳ Ende des Bachlaufs.
    }  // ↳ Ende von Surroundings
}  // ↳ Ende von Landscape
