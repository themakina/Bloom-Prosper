using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class WorldView  // ↳ Definiert die Klasse WorldView
{  // ↳ Beginn von WorldView
    readonly CentreView centre=new();  // ↳ Initialisiert centre mit eine neue Instanz mit ()
    internal CentreView Centre=>centre;  // ↳ Centre liefert centre
    internal void ShelfView(Cell cell){  // ↳ Definiert die Aktion ShelfView
        if(Ego)return;  // ↳ In der Ego-Ansicht bleibt der Blick bei der Hofperson, sie geht selbst zum Regal (BP-100.07).
        var target=Grid(cell);  // ↳ Initialisiert target mit Grid(cell)
        Focus(new(target.X,0,target.Z),6.36f);  // ↳ Ruft Focus auf
        facadeHeight=.89f;  // ↳ Setzt facadeHeight auf .89f
        Yaw=-valley.Hall.Turn*Mathf.Pi*.5f;  // ↳ Setzt Yaw auf -valley.Hall.Turn*Mathf.Pi*.5f
        Pitch=.552f;  // ↳ Setzt Pitch auf .552f
    }  // ↳ Ende von ShelfView
    internal Cell? MarketPick(Vector2 cursor){  // ↳ Definiert MarketPick mit Rückgabetyp Cell?
        var origin=Eye.ProjectRayOrigin(cursor);  // ↳ Initialisiert origin mit Eye.ProjectRayOrigin(cursor)
        var dir=Eye.ProjectRayNormal(cursor);  // ↳ Initialisiert dir mit Eye.ProjectRayNormal(cursor)
        if(dir.Y>=-.001f)return null;  // ↳ Liefert null, falls dir.Y>=-.001f
        var point=origin-dir*(origin.Y/dir.Y);  // ↳ Initialisiert point mit origin-dir*(origin.Y/dir.Y)
        var hit=new Cell(Mathf.FloorToInt(point.X),Mathf.FloorToInt(point.Z));  // ↳ Initialisiert hit mit ein neues Objekt vom Typ Cell
        if(!valley.Hall.Contains(hit))return null;  // ↳ Liefert null, falls !valley.Hall.Contains(hit)
        return centre.Pick(valley,origin,dir,hit);  // ↳ Liefert centre.Pick(valley,origin,dir,hit)
    }  // ↳ Ende von MarketPick
}  // ↳ Ende von WorldView

// World positions, logical collision and interaction volumes all derive from the same floor plan.
internal partial class CentreView:Node3D  // ↳ Definiert die Klasse CentreView mit Node3D
{  // ↳ Beginn von CentreView
    readonly Node3D shell=new(),fixtures=new(),trolley=new(),parcels=new(),warehouse=new();  // ↳ Legt shell, fixtures, trolley, parcels, warehouse vom Typ Node3D an
    // Die Szene hält die Knoten. Die Bestandsanzeige arbeitet direkt mit der beim Aufbau erzeugten Ressource.
    readonly Dictionary<string,MultiMesh> stock=[];
    readonly Dictionary<string,ArrayMesh> models=[];  // ↳ Initialisiert models mit []
    readonly Dictionary<CartSize,ArrayMesh> frames=[];  // ↳ Initialisiert frames mit []
    readonly List<OmniLight3D> lamps=[];  // ↳ Initialisiert lamps mit []
    readonly List<(Aabb Volume,Cell Cell)> targets=[];  // ↳ Initialisiert targets mit []
    readonly MeshInstance3D[] doors=[new(),new()];  // ↳ Initialisiert doors mit [new(),new()]
    readonly MeshInstance3D gate=new(),frame=new(),envelope=new();  // ↳ Legt gate, frame, envelope vom Typ MeshInstance3D an
    readonly MeshInstance3D marker=new();  // ↳ Initialisiert marker mit eine neue Instanz mit ()
    readonly Label3D destination=new();  // ↳ Initialisiert destination mit eine neue Instanz mit ()
    Label3D release=null!;  // ↳ Initialisiert release mit null!
    public float Aperture {get;private set;}  // ↳ Definiert die Eigenschaft Aperture vom Typ float
    public bool Cutaway=>!shell.Visible;  // ↳ Cutaway liefert !shell.Visible
    public int Packages {get;private set;}  // ↳ Definiert die Eigenschaft Packages vom Typ int
    public bool Supported {get;private set;}=true;  // ↳ Definiert die Eigenschaft Supported vom Typ bool
    public int Facing(string key)=>stock[key].VisibleInstanceCount;
    // The shelf label of an article as it stands in the aisle, null while it is out of sight.
    internal string? ShelfLabel(string name)=>prices.FirstOrDefault(l=>l.Visible&&l.Text.StartsWith(name,StringComparison.Ordinal)&&l.Text[name.Length] is '\n' or ' ')?.Text;  // ↳ ShelfLabel liefert prices.FirstOrDefault(l=>l.Visible&&l.Text…
    public int InTrolley {get;private set;}  // ↳ Definiert die Eigenschaft InTrolley vom Typ int
    internal Vector3 TrolleyAt=>trolley.GlobalPosition;  // ↳ TrolleyAt liefert trolley.GlobalPosition
    string loadKey="",dispatchKey="",reserveKey="";  // ↳ Legt loadKey, dispatchKey, reserveKey vom Typ string an
    int revision=-1;  // ↳ Initialisiert revision mit -1

    static Label3D Board(Node3D owner,string text,Vector3 position,float h,bool fixedSign=false){  // ↳ Definiert Board mit Rückgabetyp Label3D
        var sign=new Label3D{Text=text,Position=position,FontSize=60,PixelSize=h/60,  // ↳ Initialisiert sign mit ein neues Objekt vom Typ Label3D
            Modulate=new Color("fffbec"),OutlineModulate=new Color("143c37"),OutlineSize=11,  // ↳ Setzt Modulate auf ein neues Objekt vom Typ Color
            CastShadow=GeometryInstance3D.ShadowCastingSetting.Off,VisibilityRangeEnd=fixedSign?78:26,  // ↳ Setzt CastShadow auf GeometryInstance3D.ShadowCastingSetting…
            Billboard=fixedSign?BaseMaterial3D.BillboardModeEnum.Disabled:BaseMaterial3D.BillboardModeEnum.Enabled};  // ↳ Setzt Billboard auf je nach fixedSign entweder BaseMaterial3D… oder BaseMaterial3D…
        if(fixedSign)sign.Rotation=new(0,-Mathf.Pi*.5f,0);  // ↳ Setzt sign.Rotation auf eine neue Instanz mit (0,-Mathf.Pi*.5f,0), falls fixedSign
        owner.AddChild(sign);return sign;  // ↳ Hängt sign in den Szenenbaum ein
    }  // ↳ Ende von Board
    internal void Build(Valley v){  // ↳ Definiert die Aktion Build
        var hall=v.Hall;  // ↳ Initialisiert hall mit v.Hall
        var axis=WeatherView.DistrictAxis(hall.Turn);  // ↳ Die lokale Z-Achse steht senkrecht zur Fassadenachse.
        RenderingServer.GlobalShaderParameterSet("bp_district",axis);  // ↳ Richtet die Dachprüfung auf die Drehung der Halle aus.
        RenderingServer.GlobalShaderParameterSet("bp_district_shift",(float)hall.Shift);  // ↳ Auch ein geladener Hof ohne Versatz setzt die vorherige Dachlage zurück.
        Position=new Vector3(-axis.Y,0,axis.X)*hall.Shift;  // ↳ Verschiebt alle lokalen Regale, Türen und Zielmarken genau einmal.
        Name="Gartenforum";Rotation=new(0,-hall.Turn*Mathf.Pi*.5f,0);  // ↳ Setzt Name auf "Gartenforum"
        MeshInstance3D Part(string key)=>new(){Name=key,Mesh=Architecture.CentreMesh(key,hall)};  // ↳ Definiert die lokale Funktion Part
        AddChild(Part("base"));AddChild(shell);AddChild(fixtures);  // ↳ Hängt Part("base") in den Szenenbaum ein
        envelope.Mesh=Architecture.CentreMesh("roof",hall);AddChild(envelope);  // ↳ Setzt envelope.Mesh auf Architecture.CentreMesh("roof",hall)
        var strips=Part("lamps");  // ↳ Initialisiert strips mit Part("lamps")
        strips.MaterialOverride=new StandardMaterial3D{AlbedoColor=new("fff3e3"),  // ↳ Setzt strips.MaterialOverride auf ein neues Objekt vom Typ StandardMaterial3D
            EmissionEnabled=true,Emission=new("fff3df"),EmissionEnergyMultiplier=1.65f};  // ↳ Setzt EmissionEnabled auf true
        envelope.AddChild(strips);  // ↳ Hängt strips in den Szenenbaum ein
        fixtures.AddChild(Part("bay"));  // ↳ Hängt Part("bay") in den Szenenbaum ein
        Haven.Place(fixtures,Haven.Prop.Can,new(43.48f,.8965f,10.31f),-.84f);  // ↳ Ruft Haven.Place auf
        // The first bay remains reserved for live order stacks.
        for(int i=1;i<4;i++){  // ↳ Wiederholt den Schritt, solange i<4
            float x=47+i*3.93f;  // ↳ Initialisiert x mit 47+i*3.93f
            Haven.Place(fixtures,Haven.Prop.Crate,new(x-.93f,.155f,9.12f),i*.08f);  // ↳ Ruft Haven.Place auf
            Haven.Place(fixtures,Haven.Prop.Crate,new(x+.72f,1.313f,9.29f),-.117f*i);  // ↳ Ruft Haven.Place auf
            if(i!=2)Haven.Place(fixtures,Haven.Prop.Barrel,new(x+.66f,.155f,9.47f),i*2.35f);  // ↳ Ruft Haven.Place auf, falls i!=2
        }  // ↳ Ende von Zählschleife
        Board(shell,"W E I T E N T A L    /    G A R T E N   +   B A U",new(43.14f,4.14f,-1.62f),.47f,true);  // ↳ Ruft Board auf
        Board(shell,"AUSGABE   01",new(43.14f,4.14f,9.34f),.37f,true);  // ↳ Ruft Board auf
        Board(this,"EINGANG",new(43.37f,2.77f,2),.193f);  // ↳ Ruft Board auf
        tillSign=Board(fixtures,"KASSE",new(45.46f,1.77f,4.7f),.185f);  // ↳ Status auch von der Eingangsseite aus lesbar machen
        tillSign.VisibilityRangeBegin=1.6f;  // ↳ Direkt am Kassenplatz in Augenhöhe der Ego-Ansicht ausgeblendet, der Bildschirm zeigt den Status (BP-100.07).
        tillScreen=Board(fixtures,"",new(45.36f,1.29f,4.6f),.065f,true);  // ↳ Schrift knapp vor der Monitorfläche
        tillScreen.Rotation=new(0,Mathf.Pi*.5f,0);tillScreen.VisibilityRangeEnd=10;  // ↳ Bildschirm zum Kassenplatz ausrichten
        Board(fixtures,"WAGEN",new(44.51f,1.44f,-.5f),.196f).VisibilityRangeBegin=1.6f;  // ↳ Schild am Wagenplatz, aus der Ego-Ansicht direkt davor ausgeblendet statt bildfüllend (BP-100.07).
        release=Board(this,"ABHOLUNG",new(42.97f,2.49f,9.45f),.205f);  // ↳ Setzt release auf Board(this,"ABHOLUNG",new(42.97f,2.49f,9…
        var glass=Architecture.CentreMesh("door",hall);  // ↳ Initialisiert glass mit Architecture.CentreMesh("door",hall)
        foreach(var door in doors){door.Mesh=glass;AddChild(door);}  // ↳ Verarbeitet jedes door aus doors
        gate.Mesh=Architecture.CentreMesh("gate",hall);AddChild(gate);  // ↳ Setzt gate.Mesh auf Architecture.CentreMesh("gate",hall)
        foreach(var size in Enum.GetValues<CartSize>())frames.Add(size,Architecture.Trolley(size));  // ↳ Verarbeitet jedes size aus Enum.GetValues<CartSize>()
        var stand=new MeshInstance3D{Mesh=frames[CartSize.Einkaufswagen],Position=new(44.5f,.013f,-.49f)};  // ↳ Initialisiert stand mit ein neues Objekt vom Typ MeshInstance3D
        PutWheels(stand,new MeshInstance3D[4]);  // ↳ Ruft PutWheels auf
        PutWheels(frame,wheels);  // ↳ Ruft PutWheels auf
        fixtures.AddChild(stand);  // ↳ Hängt stand in den Szenenbaum ein
        targets.Add((new(new(44,0,-1),new(1,1.2f,1)),hall.Carts));  // ↳ Ergänzt (new(new(44,0,-1),new(1,1.2f,1))… in targets
        targets.Add((new(new(45,0,4),new(1,1.55f,2)),hall.Counter));  // ↳ Ergänzt (new(new(45,0,4),new(1,1.55f,2))… in targets
        targets.Add((new(new(43,0,8),new(1,2.4f,3)),hall.Dock));  // ↳ Ergänzt (new(new(43,0,8),new(1,2.4f,3))… in targets
        targets.Add((new(new(43,0,1),new(1,2.69f,2)),hall.Door));  // ↳ Ergänzt (new(new(43,0,1),new(1,2.69f,2))… in targets
        Board(this,"FREILAND  /  GARTENCENTER",new(53,2.5f,-11.48f),.165f);  // ↳ Ruft Board auf
        foreach(var bay in hall.Bays){  // ↳ Verarbeitet jedes bay aus hall.Bays
            var product=Valley.RangeGoods[bay.Product];  // ↳ Initialisiert product mit Valley.RangeGoods[bay.Product]
            var slot=hall.Local(bay.Shelf);  // ↳ Initialisiert slot mit hall.Local(bay.Shelf)
            Vector3 origin=new(slot.X,0,slot.Z);  // ↳ Initialisiert origin mit eine neue Instanz mit (slot.X,0,slot.Z)
            targets.Add((new(origin,new(1,1.635f,1)),bay.Shelf));  // ↳ Ergänzt (new(origin,new(1,1.635f,1)),bay… in targets
            var mesh=Architecture.DisplayProduct(bay);models[product.Key]=mesh;  // ↳ Initialisiert mesh mit Architecture.DisplayProduct(bay)
            var living=Valley.Potted(product.Key)||product.Kind==SupplyKind.Obstbäume;  // ↳ Initialisiert living mit Valley.Potted(product.Key)||product.Kind=…
            int n=Math.Min(living?4:24,product.Shelf);  // ↳ Initialisiert n mit den kleineren Wert aus (living?4:24,product.Shelf)
            var group=new MultiMesh{TransformFormat=MultiMesh.TransformFormatEnum.Transform3D,Mesh=mesh,InstanceCount=n};  // ↳ Initialisiert group mit ein neues Objekt vom Typ MultiMesh
            var bounds=mesh.GetAabb();  // ↳ Initialisiert bounds mit mesh.GetAabb()
            for(int i=0;i<n;i++){  // ↳ Wiederholt den Schritt, solange i<n
                // Take two-deep facings in pairs. Spread packets over three
                // shelves, and keep each container resting on the actual deck.
                float turn=Wind.Noise(2293,slot.X,slot.Z,i)-.5f;  // ↳ Initialisiert turn mit Wind.Noise(2293,slot.X,slot.Z,i)-.5f
                float shift=Wind.Noise(4817,slot.X,slot.Z,i)-.5f;  // ↳ Initialisiert shift mit Wind.Noise(4817,slot.X,slot.Z,i)-.5f
                int column=i/2;  // ↳ Initialisiert column mit i/2
                float deck=living?.185f:.1825f+column%3*.445f;  // ↳ Initialisiert deck mit je nach living entweder .185f oder .1825f+column%3*…
                var pos=living?new Vector3(.261f+i%2*.477f,deck,.674f-i/2*.34f):  // ↳ Initialisiert pos mit je nach living entweder new Vector3(.261f… oder new Vector3(.159f…
                    new Vector3(.159f+column%4*.227f,deck,(i==0||i>1&&i%2==1)?.671f:.345f);  // ↳ Ergänzt den Wert für pos
                if(product.Key=="werk.spaten"){pos.X=.5f;pos.Z=.257f;turn=shift=0;deck=.2055f;}  // ↳ Führt den Zweig aus, wenn product.Key=="werk.spaten"
                else if(product.Kind==SupplyKind.Werkzeuge){  // ↳ Jedes einzeln verkaufte Handgerät steht mittig unter seinem Preisschild.
                    pos.X=.5f;pos.Z=.668f;turn=shift=0;deck=.1825f+2*.445f;  // ↳ Das obere Brett liegt über den anderen beiden Böden und bleibt für den langen Spaten frei.
                }  // ↳ Ende der Werkzeugaufstellung.
                var basis=new Basis(Vector3.Up,turn*(living?4.6f:.087f));  // ↳ Initialisiert basis mit ein neues Objekt vom Typ Basis
                if(living)basis=basis.Scaled(Vector3.One*(.932f+turn*.09f));  // ↳ Setzt basis auf basis.Scaled(Vector3.One*(.932f+turn*.09f)…, falls living
                var extent=new Transform3D(basis,Vector3.Zero)*bounds;  // ↳ Initialisiert extent mit new Transform3D(basis,Vector3.Zero)*bounds
                pos.Y=deck-extent.Position.Y;  // ↳ Setzt pos.Y auf deck-extent.Position.Y
                pos.Z+=shift*(living?.016f:.035f);  // ↳ Ergänzt pos.Z um shift*(living?.016f:.035f)
                if(!living){  // ↳ Führt den Zweig aus, wenn !living
                    // Keep deep packs behind the guard and clear of the back panel.
                    pos.Z=Math.Clamp(pos.Z,.152f-extent.Position.Z,.826f-extent.End.Z);  // ↳ Setzt pos.Z auf den begrenzten Wert aus (pos.Z,.152f-extent.Position.Z,…
                    float slack=Math.Max(0,.222f-extent.Size.X);  // ↳ Initialisiert slack mit den größeren Wert aus (0,.222f-extent.Size.X)
                    pos.X+=turn*slack*.61f;  // ↳ Ergänzt pos.X um turn*slack*.61f
                }  // ↳ Ende von Bedingung !living
                group.SetInstanceTransform(i,new Transform3D(basis,pos));  // ↳ Ruft group.SetInstanceTransform auf
                Supported&=Mathf.Abs(pos.Y+extent.Position.Y-deck)<.0001f;  // ↳ Aktualisiert Supported über &= mit Mathf.Abs(pos.Y+extent…
            }  // ↳ Ende von Zählschleife
            var facing=new MultiMeshInstance3D{Position=origin,Multimesh=group,VisibilityRangeEnd=43};  // ↳ Initialisiert facing mit ein neues Objekt vom Typ MultiMeshInstance3D
            fixtures.AddChild(facing);stock.Add(product.Key,group);  // ↳ Hängt facing in den Szenenbaum ein
            racks.Add((origin+(living?new Vector3(.5f,1.548f,.195f):new Vector3(.5f,1.546f,.936f)),product));  // ↳ Ergänzt (origin+(living?new Vector3(.5f… in racks
        }  // ↳ Ende von Schleife über hall.Bays
        replenishment=Board(fixtures,"",Vector3.Zero,.074f);  // ↳ Ein einziges Zusatzschild folgt dem Regal im Blick und lässt die Nachbarpreise frei.
        replenishment.Billboard=BaseMaterial3D.BillboardModeEnum.Disabled;  // ↳ Befestigt den Hinweis parallel zum Preis am Fach.
        replenishment.Rotation=new(-.092f,0,0);replenishment.Modulate=new Color("bff3ff");  // ↳ Die helle Zusatzfarbe trennt Erwartung und Istbestand.
        replenishment.Visible=false;replenishment.VisibilityRangeEnd=16;  // ↳ Der Lieferhinweis gehört ausschließlich zur Nahansicht.
        for(int i=0;i<24;i++){  // ↳ Wiederholt den Schritt, solange i<24
            var label=Board(fixtures,"",Vector3.Zero,.1f);  // ↳ Initialisiert label mit Board(fixtures,"",Vector3.Zero,.1f)
            label.Visible=false;label.VisibilityRangeEnd=16;label.OutlineSize=4;  // ↳ Setzt label.Visible auf false
            prices.Add(label);  // ↳ Ergänzt label in prices
        }  // ↳ Ende von Zählschleife
        foreach(var run in hall.Bays.GroupBy(b=>b.Run)){  // ↳ Verarbeitet jedes run aus hall.Bays.GroupBy(b=>b.Run)
            var place=hall.Local(run.First().Shelf);  // ↳ Initialisiert place mit hall.Local(run.First().Shelf)
            var legend=string.Join(" · ",run.Select(b=>Valley.RangeGoods[b.Product].Kind.ToString()).Distinct());  // ↳ Initialisiert legend mit string.Join(" · ",run.Select(b=>Valley…
            var label=Board(fixtures,$"{run.Key+1:00}   {legend}",new(place.X+run.Count()*.5f,2.15f,place.Z+.45f),.199f);  // ↳ Initialisiert label mit Board(fixtures,$"{run.Key+1:00} {legend}"…
            label.VisibilityRangeBegin=9;label.VisibilityRangeEnd=37;  // ↳ Setzt label.VisibilityRangeBegin auf 9
            aisles.Add(label);  // ↳ Ergänzt label in aisles
        }  // ↳ Ende von Schleife über hall.Bays.GroupBy(b=>b.Run)
        foreach(float x in new[]{46f,56f})foreach(float z in new[]{-6f,3.8f}){  // ↳ Verarbeitet jedes x aus new[]{46f,56f}
            var light=new OmniLight3D{Position=new(x,3.9f,z),LightColor=new("fff2d6"),OmniRange=10,ShadowEnabled=false,DistanceFadeEnabled=true,DistanceFadeBegin=34,DistanceFadeLength=12};  // ↳ Initialisiert light mit ein neues Objekt vom Typ OmniLight3D
            AddChild(light);lamps.Add(light);  // ↳ Hängt light in den Szenenbaum ein
        }  // ↳ Ende von Schleife über new[]{-6f,3.8f}
        AddChild(trolley);trolley.AddChild(frame);AddChild(parcels);AddChild(warehouse);  // ↳ Hängt trolley in den Szenenbaum ein
        marker.Mesh=new CylinderMesh{TopRadius=.367f,BottomRadius=.367f,Height=.021f,  // ↳ Setzt marker.Mesh auf ein neues Objekt vom Typ CylinderMesh
            Material=new StandardMaterial3D{AlbedoColor=new("ffbc50"),ShadingMode=BaseMaterial3D.ShadingModeEnum.Unshaded}};  // ↳ Setzt Material auf ein neues Objekt vom Typ StandardMaterial3D
        AddChild(marker);marker.Visible=false;  // ↳ Hängt marker in den Szenenbaum ein
        destination.Billboard=BaseMaterial3D.BillboardModeEnum.Enabled;  // ↳ Setzt destination.Billboard auf BaseMaterial3D.BillboardModeEnum.Enabled
        destination.PixelSize=.0035f;destination.FontSize=60;destination.OutlineSize=12;  // ↳ Setzt destination.PixelSize auf .0035f
        destination.Modulate=new("ffde98");destination.Visible=false;AddChild(destination);  // ↳ Setzt destination.Modulate auf eine neue Instanz mit ("ffde98")
        Sync(v);  // ↳ Ruft Sync mit v auf
    }  // ↳ Ende von Build
    public void Mark(MarketHall h,Cell? cell,string label){  // ↳ Definiert die Aktion Mark
        bool show=cell is Cell c&&h.Contains(c);  // ↳ Initialisiert show mit cell is Cell c&&h.Contains(c)
        marker.Visible=destination.Visible=show;  // ↳ Setzt marker.Visible auf destination.Visible=show
        if(!show)return;  // ↳ Beendet den Aufruf, falls !show
        var p=h.Local(cell!.Value);  // ↳ Initialisiert p mit h.Local(cell!.Value)
        marker.Position=new(p.X+.5f,.047f,p.Z+.5f);  // ↳ Setzt marker.Position auf eine neue Instanz mit (p.X+.5f,.047f,p.Z+.5f)
        destination.Position=new(p.X+.5f,1.95f,p.Z+.5f);destination.Text=label;  // ↳ Setzt destination.Position auf eine neue Instanz mit (p.X+.5f,1.95f,p.Z+.5f)
    }  // ↳ Ende von Mark
    internal Cell Pick(Valley v,Vector3 origin,Vector3 ray,Cell floor){  // ↳ Definiert Pick mit Rückgabetyp Cell
        if(!Cutaway&&v.Hall.Indoors(floor))return v.Hall.Door;  // ↳ Liefert v.Hall.Door, falls !Cutaway&&v.Hall.Indoors(floor)
        Cell result=floor;  // ↳ Initialisiert result mit floor
        var o=ToLocal(origin);var d=Basis.Inverse()*ray;  // ↳ Initialisiert o mit ToLocal(origin)
        float limit=-o.Y/d.Y;  // ↳ Initialisiert limit mit -o.Y/d.Y
        foreach(var (box,cell) in targets){  // ↳ Setzt Pick fort
            if(WorldView.HitVolume(box,o,d,ref limit))result=cell;  // ↳ Setzt result auf cell, falls WorldView.HitVolume(box,o,d,ref limit)
        }  // ↳ Ende von Pick
        return result;  // ↳ Liefert result
    }  // ↳ Ende von Pick

    // One representative model per pack in small loads. Larger stocks are bounded batches.
    void Stack(Node3D owner,IEnumerable<BasketLine> lines,Vector3 start,int columns,int rows,int limit,float scale,ref string cache,float layerHeight=0){  // ↳ Nur im Wagen begrenzt die Höhe der einzelnen Lage den Stapel.
        var key=columns+"_"+rows+"_"+scale.ToString(System.Globalization.CultureInfo.InvariantCulture)+"_"+string.Join(',',lines.Select(l=>l.Key+":"+l.Units));  // ↳ Initialisiert key mit columns+"_"+rows+"_"+scale.ToString(System…
        if(key==cache)return;  // ↳ Beendet den Aufruf, falls key==cache
        cache=key;  // ↳ Setzt cache auf key
        foreach(Node old in owner.GetChildren())if(old!=frame){owner.RemoveChild(old);old.QueueFree();}  // ↳ Verarbeitet jedes old aus owner.GetChildren()
        int n=0;  // ↳ Initialisiert n mit 0
        var stackHeights=new float[columns*rows];  // ↳ Initialisiert stackHeights mit new float[columns*rows]
        foreach(var line in lines){  // ↳ Verarbeitet jedes line aus lines
            int count=Math.Min(limit-n,line.Units);if(count<=0)continue;  // ↳ Initialisiert count mit den kleineren Wert aus (limit-n,line.Units)
            var batch=new MultiMesh{TransformFormat=MultiMesh.TransformFormatEnum.Transform3D,Mesh=models[line.Key],InstanceCount=count};  // ↳ Initialisiert batch mit ein neues Objekt vom Typ MultiMesh
            for(int i=0;i<count;i++,n++){  // ↳ Wiederholt den Schritt, solange i<count
                int slot=n%stackHeights.Length;  // ↳ Initialisiert slot mit n%stackHeights.Length
                var pos=start+new Vector3((n%columns)*.232f,0,(n/columns%rows)*.31f)*scale;  // ↳ Initialisiert pos mit start+new Vector3((n%columns)*.232f,0,…
                var bounds=models[line.Key].GetAabb();  // ↳ Initialisiert bounds mit models[line.Key].GetAabb()
                var shape=bounds.Size;  // ↳ Initialisiert shape mit bounds.Size
                float fit=scale*Mathf.Min(1,Mathf.Min(.232f/Mathf.Max(.001f,shape.X),.31f/Mathf.Max(.001f,shape.Z)));  // ↳ Initialisiert fit mit scale*Mathf.Min(1,Mathf.Min(.232f/Mathf…
                if(layerHeight>0)fit=Math.Min(fit,layerHeight/Math.Max(.001f,shape.Y));  // ↳ Auch hochkant stehende Waren bleiben unter dem Griff des Wagens.
                pos.Y+=stackHeights[slot]-bounds.Position.Y*fit;  // ↳ Ergänzt pos.Y um stackHeights[slot]-bounds…
                pos.X-=bounds.GetCenter().X*fit;  // ↳ Zieht bounds.GetCenter().X*fit von pos.X ab
                pos.Z-=bounds.GetCenter().Z*fit;  // ↳ Zieht bounds.GetCenter().Z*fit von pos.Z ab
                batch.SetInstanceTransform(i,new Transform3D(Basis.Identity.Scaled(Vector3.One*fit),pos));  // ↳ Ruft batch.SetInstanceTransform auf
                stackHeights[slot]+=shape.Y*fit;  // ↳ Ergänzt stackHeights[slot] um shape.Y*fit
            }  // ↳ Ende von Zählschleife
            owner.AddChild(new MultiMeshInstance3D{Multimesh=batch,VisibilityRangeEnd=32});  // ↳ Hängt new MultiMeshInstance3D{Multimes… in den Szenenbaum ein
        }  // ↳ Ende von Schleife über lines
    }  // ↳ Ende von Stack
    void Sync(Valley v){  // ↳ Definiert die Aktion Sync
        revision=v.Revision;  // ↳ Setzt revision auf v.Revision
        List<BasketLine> reserve=[];  // ↳ Initialisiert reserve mit []
        foreach(var (key,group) in stock){
            int count=v.OnDisplay(key),shown=Math.Min(count,group.InstanceCount);
            group.VisibleInstanceCount=shown;
            if(count>shown)reserve.Add(new(key,count-shown));  // ↳ Ergänzt new(key,count-shown) in reserve, falls count>shown
        }  // ↳ Ende von Sync
        Stack(warehouse,reserve,new(45.44f,.155f,8.85f),14,5,210,1,ref reserveKey);  // ↳ Ruft Stack auf
        InTrolley=v.Cart?.Lines.Sum(l=>l.Units)??0;  // ↳ Auch die letzte Position der Mischladung muss sichtbar sein.
        if(v.Cart==null)cartType=null;  // ↳ Bei erneuter Ausleihe beginnt die Rollbewegung am tatsächlichen Startort.
        trolley.Visible=v.Cart!=null;  // ↳ Setzt trolley.Visible auf v.Cart!=null
        if(v.Cart is {} cart){  // ↳ Führt den Zweig aus, wenn v.Cart is {} cart
            if(cart.Size!=cartType){  // ↳ Führt den Zweig aus, wenn cart.Size!=cartType
                cartType=cart.Size;  // ↳ Setzt cartType auf cart.Size
                lastFrame=null;Array.Clear(spin);Array.Clear(swivel);  // ↳ Ein anderer Wagen übernimmt keine Drehung vom Vorgänger.
                foreach(var wheel in wheels)wheel.Basis=Basis.Identity;  // ↳ Richtet auch am Stand die neuen Rollen gerade aus.
                PositionAxles(wheels,cart.Size);  // ↳ Ruft PositionAxles auf
            }  // ↳ Ende von Bedingung cart.Size!=cartType
            frame.Mesh=frames[cart.Size];  // ↳ Setzt frame.Mesh auf frames[cart.Size]
            bool hand=cart.Size==CartSize.Handkorb;  // ↳ Initialisiert hand mit cart.Size==CartSize.Handkorb
            int columns=Math.Max(3,(int)Math.Ceiling(Math.Cbrt(InTrolley)));  // ↳ Bei großer Ladung wächst das Stellraster in allen drei Richtungen.
            int ranks=hand?columns-1:columns;  // ↳ Der Handkorb ist kürzer als der Wagen.
            int layers=Math.Max(1,(InTrolley+columns*ranks-1)/(columns*ranks));  // ↳ Die letzte angefangene Lage braucht ihren eigenen Platz.
            float scale=(hand?.43f:.60f)*3/columns;  // ↳ Jede Reihe bleibt innerhalb der Korbstreben.
            var start=new Vector3(-.116f*(columns-1)*scale,hand?.0485f:.2285f,-.155f*(ranks-1)*scale);  // ↳ Zentriert das Warenraster auch beim Wechsel zur nächsten Größe.
            Stack(trolley,cart.Lines,start,columns,ranks,InTrolley,scale,ref loadKey,(hand?.28f:.49f)/layers);  // ↳ Alle Packungen nutzen ihre Artikelmodelle und stapeln sich vom Boden aufwärts.
        }  // ↳ Ende von Bedingung v.Cart is {} cart
        var order=v.PendingPurchase;  // ↳ Initialisiert order mit v.PendingPurchase
        int offset=order==null?0:order.Delivered+order.OnBoard;  // ↳ Initialisiert offset mit je nach order==null entweder 0 oder order.Delivered…
        Packages=order is {InHall:true}?order.Total()-offset:0;  // ↳ Setzt Packages auf je nach order is {InHall:true} entweder order.Total(… oder 0
        release.Text=Packages==0?"ABHOLUNG":$"ABHOLUNG  ·  {Packages} Stk.";  // ↳ Setzt release.Text auf je nach Packages==0 entweder "ABHOLUNG" oder $"ABHOLUNG ·…
        var rows=Packages==0?Array.Empty<BasketLine>():order!.Slice(offset,Packages).Select(p=>new BasketLine(p.Line.Key,p.Count)).ToArray();  // ↳ Initialisiert rows mit je nach Packages==0 entweder Array.Empty<Baske… oder order!.Slice…
        Stack(parcels,rows,new(43.24f,.8965f,8.32f),3,8,72,1,ref dispatchKey);  // ↳ Ruft Stack auf
    }  // ↳ Ende von Sync
    // Looking along an aisle keeps the outer walls and skylight in view.
    // The logical cutaway remains active for picking beneath the roof.
    internal static bool InAisle(Vector3 camera,Vector3 target)=>  // ↳ InAisle liefert camera.X is >43.8f and <61.24f&&camera.Z…
        camera.X is >43.8f and <61.24f&&camera.Z is >-11.27f and <7.18f&&camera.Y<3.86f&&  // ↳ Verknüpft die Teilausdrücke mit &&
        target.X is >43.56f and <61.46f&&target.Z is >-11.38f and <7.28f;  // ↳ Ergänzt die Deklaration von InAisle

    Label3D tillScreen=null!,tillSign=null!;  // ↳ Ein Display für die Nähe und ein Schild für die Übersicht
    internal string TillSignal {get;private set;}="";  // ↳ Letzter angezeigter Zustand für die Spielprobe
    void ShowTill(Valley v){  // ↳ Eine Anzeige ohne eigene Warteschlange oder Buchungen
        var line=v.TillLine;  // ↳ Ausschließlich echte Kunden des Fachmarkts berücksichtigen
        bool scan=line.Count>0&&line[0]!=0&&v.GuestOf(line[0]) is {Paying:true,Served:>0,Basket.Count:>0}&&  // ↳ Erst während der Bedienung eines gefüllten Korbs
            v.S.People[line[0]] is {Next:null,Jobs.Count:0} guest&&guest.At==v.TillSpot(0);  // ↳ Auch bei versetzter Schlange am richtigen Platz
        bool visit=line.Count>0||v.Player.At==v.Hall.Checkout&&v.Player.Next==null&&v.Player.Jobs.Count==0;  // ↳ Anwesenheit am Schalter belegt noch keinen Verkauf
        string signal=scan?"SCAN":visit?"BESUCH":"FREI";  // ↳ Besuch und aktiven Scan eindeutig unterscheiden
        if(TillSignal==signal)return;  // ↳ Nur beim Wechsel neue Schriftgeometrie aufbauen
        TillSignal=signal;tillScreen.Text=signal;tillSign.Text="KASSE · "+signal;  // ↳ Beide Betrachtungsrichtungen aktuell halten
        tillScreen.Modulate=tillSign.Modulate=new Color(scan?"ffcf70":visit?"fffbec":"9bf6c4");  // ↳ Der Text selbst bleibt ohne Farberkennung verständlich
    }  // ↳ Ende der Kassenanzeige

    internal bool AtEntrance(Vector3 world){  // ↳ Einheitlicher Türsensor für Hof und Viertel
        var p=ToLocal(world);  // ↳ Hallendrehung bei allen Personen berücksichtigen
        return Math.Abs(p.X-43.5f)<2.57f&&Math.Abs(p.Z-2)<1.76f;  // ↳ Reichweite vor beiden Türflügeln
    }  // ↳ Ende der Eingangserkennung
    internal void ShowHall(Valley v,Vector3 eye,Vector3 aim,float light,float dt,Person actor,bool walkers,bool paused){  // ↳ Definiert die Aktion ShowHall
        if(revision!=v.Revision)Sync(v);  // ↳ Ruft Sync mit v auf, falls revision!=v.Revision
        var target=ToLocal(aim);var camera=ToLocal(eye);  // ↳ Initialisiert target mit ToLocal(aim)
        bool interior=target.X is >42.4f and <62.2f&&target.Z>v.Hall.LimitZ&&target.Z<12;  // ↳ Initialisiert interior mit target.X is >42.4f and <62.2f&&target.Z>v…
        shell.Visible=!interior&&!v.Hall.Indoors(v.Player.At)&&  // ↳ Setzt shell.Visible auf !interior&&!v.Hall.Indoors(v.Player.At)&&…
            !(camera.X is >43 and <62&&camera.Z is >-12 and <12&&camera.Y<5.2f);  // ↳ Vervollständigt die Zuweisung an shell.Visible
        bool indoors=InAisle(camera,target);  // ↳ Initialisiert indoors mit InAisle(camera,target)
        envelope.Visible=shell.Visible||indoors;  // ↳ Setzt envelope.Visible auf shell.Visible||indoors
        fixtures.Visible=!shell.Visible||target.Z<=-12&&target.Z>=v.Hall.LimitZ-1||camera.DistanceSquaredTo(new(52,1,0))<34*34;  // ↳ Setzt fixtures.Visible auf !shell.Visible||target.Z<=-12&&target.Z>=v…
        Signs(v,camera,target);  // ↳ Ruft Signs auf
        foreach(var lamp in lamps)lamp.LightEnergy=indoors?1.07f+.33f*(1-light):.31f+.99f*(1-light);  // ↳ Verarbeitet jedes lamp aus lamps
        ShowReceiving(v,camera);  // ↳ Bezieht die Lagerarbeit auf dieselbe Halle und Kamera wie die Waren.
        ShowTill(v);  // ↳ Die Bedienzeit ändert sich auch ohne Bestandsänderung
        bool sliding=walkers;  // ↳ Auch Passanten vor der Schiebetür lösen den Sensor aus
        // The glass doors open for the farm and for every customer from the village.
        for(int i=0;i<v.S.People.Count;i++){  // ↳ Wiederholt den Schritt, solange i<v.S.People.Count
            var a=v.S.People[i];if(i==1&&!v.HelperPresent||i>=2&&v.Indoors(a))continue;  // ↳ Initialisiert a mit v.S.People[i]
            if(AtEntrance(WorldView.Locate(a)))sliding=true;  // ↳ Derselbe Sensor für die handelnden Personen
        }  // ↳ Ende von Zählschleife
        if(!paused||dt==0)Aperture=Mathf.MoveToward(Aperture,sliding?1:0,dt==0?1:dt*2.18f);  // ↳ Bewegung in der Pause einfrieren, bei direktem Szenenwechsel sofort einrichten
        float travel=Mathf.SmoothStep(0,1,Aperture);  // ↳ Initialisiert travel mit Mathf.SmoothStep(0,1,Aperture)
        for(int i=0;i<2;i++)doors[i].Position=new(43.5f,0,2+(i==0?-1:1)*(.5f+.958f*travel));  // ↳ Wiederholt den Schritt, solange i<2
        bool ready=Packages>0||v.PendingPurchase is {InHall:true,Carrier:>=0} o&&v.S.People[o.Carrier].At==v.Hall.Dock;  // ↳ Initialisiert ready mit Packages>0||v.PendingPurchase is…
        gate.Position=new(43.87f,Mathf.MoveToward(gate.Position.Y,ready?1.99f:.9f,dt==0?4:dt*3),9.46f);  // ↳ Setzt gate.Position auf eine neue Instanz mit (43.87f,Mathf.MoveToward(gate.Position.Y…
        if(v.Cart is not {} cart)return;  // ↳ Beendet den Aufruf, falls v.Cart is not {} cart
        if(!v.Hall.Indoors(v.Player.At)){  // ↳ Führt den Zweig aus, wenn !v.Hall.Indoors(v.Player.At)
            trolley.Position=new(44.38f,.013f,.45f);trolley.Rotation=Vector3.Zero;Roll(cart.Size);return;  // ↳ Setzt trolley.Position auf eine neue Instanz mit (44.38f,.013f,.45f)
        }  // ↳ Ende von Bedingung !v.Hall.Indoors(v.Player.At)
        bool hand=cart.Size==CartSize.Handkorb;  // ↳ Initialisiert hand mit cart.Size==CartSize.Handkorb
        // In the line at the till the trolley stands at the right hand of the line, clear of the customer ahead.
        // The line gives the direction. The figure may still be turning towards it.
        int place=v.TillPlace(0);  // ↳ Initialisiert place mit v.TillPlace(0)
        if(!hand&&place>0&&v.Player.Next==null&&v.Player.At==v.TillSpot(place)){  // ↳ Führt den Zweig aus, wenn !hand&&place>0&&v.Player.Next==null&&v…
            var ahead=(WorldView.Grid(v.TillSpot(place-1))-WorldView.Grid(v.TillSpot(place))).Normalized();  // ↳ Initialisiert ahead mit (WorldView.Grid(v.TillSpot(place-1)…
            trolley.GlobalBasis=new Basis(Vector3.Up.Cross(ahead),Vector3.Up,ahead);  // ↳ Setzt trolley.GlobalBasis auf ein neues Objekt vom Typ Basis
            trolley.GlobalPosition=WorldView.Locate(v.Player)+ahead.Cross(Vector3.Up)*.64f+ahead*.12f+Vector3.Up*.013f;  // ↳ Setzt trolley.GlobalPosition auf WorldView.Locate(v.Player)+ahead.Cross…
            Roll(cart.Size);return;  // ↳ Ruft Roll mit cart.Size auf
        }  // ↳ Ende von Bedingung !hand&&place>0&&v.Player.Next=…
        trolley.GlobalBasis=actor.GlobalBasis;  // ↳ Setzt trolley.GlobalBasis auf actor.GlobalBasis
        var offset=actor.GlobalBasis*(hand?new Vector3(.39f,.444f,.155f):new Vector3(0,.013f,.665f));  // ↳ Initialisiert offset mit actor.GlobalBasis*(hand?new Vector3(.39f,…
        var lead=WorldView.Locate(v.Player)+offset;  // ↳ Initialisiert lead mit WorldView.Locate(v.Player)+offset
        if(!hand&&!v.Map.Free(new(Mathf.FloorToInt(lead.X),Mathf.FloorToInt(lead.Z)))){  // ↳ Führt den Zweig aus, wenn !hand&&!v.Map.Free(new(Mathf.FloorToInt…
            offset=actor.GlobalBasis*new Vector3(0,.013f,-.53f);  // ↳ Setzt offset auf actor.GlobalBasis*new Vector3(0,.013f,-…
            trolley.GlobalBasis=actor.GlobalBasis*new Basis(Vector3.Up,Mathf.Pi);  // ↳ Setzt trolley.GlobalBasis auf actor.GlobalBasis*new Basis(Vector3.Up…
        }  // ↳ Ende von Bedingung !hand&&!v.Map.Free(new(Mathf…
        trolley.GlobalPosition=WorldView.Locate(v.Player)+offset;  // ↳ Setzt trolley.GlobalPosition auf WorldView.Locate(v.Player)+offset
        Roll(cart.Size);  // ↳ Ruft Roll mit cart.Size auf
    }  // ↳ Ende von ShowHall
}  // ↳ Ende von CentreView
