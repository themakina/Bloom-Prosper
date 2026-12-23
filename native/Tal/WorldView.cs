using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class WorldView : Node3D  // ↳ Definiert die Klasse WorldView mit Node3D
{  // ↳ Beginn von WorldView
    readonly record struct ModelShape(Cell At,int Dir,int Skew,FinePoint? Pivot,int Extension,int ExtraRows,bool Pavers,  // ↳ Hält Position, Drehung und Ausbau als Werte fest.
        CircularWalk? Arc,bool Raised,int Mask,BedSlice? Slice,double? Area);  // ↳ Auch Wegbogen, Anschlusskanten und Teilflächen prägen das Modell.
    readonly record struct ModelGrowth(string? Crop,int? Density,int Stage,bool? Weed,int Season,string? Cultivar,  // ↳ Liest den Bewuchs, ohne das veränderliche Beet zu speichern.
        int? TreeStage,int? Fruit,int Rings,int Cut,int Boughs,int Ground,int Rotten);  // ↳ Die Restbiegung der Äste und sichtbares Fallobst ändern sich auch unabhängig vom Ertrag.
    readonly record struct SeatSurface(int Seat,int Frame,ChairPose? Position);  // ↳ Erfasst die am jeweiligen Standort sichtbaren Farben und die Lage am Tisch.
    readonly record struct ShadeSurface(int Cloth,int Pole,int Contrast,ParasolPattern Pattern,bool Folded,int Rotation,bool Wide){  // ↳ Ein Stellungswechsel verlangt auch bei unveränderter Farbe das passende Modell.
        public static ShadeSurface For(ChairFinish c,int table)=>new(c.Cloth??ChairFinish.OriginalCloth(table),c.Pole??ChairFinish.OriginalPole,  // ↳ Die Herkunft des Schirms bestimmt seinen ursprünglichen Farbton.
            c.Contrast??ParasolStyle.DefaultContrast,c.Pattern??ParasolPattern.Wechsel,c.Folded,c.Rotation,c.Wide);  // ↳ Schirm und Markierung behalten ihre Herkunft am Tisch wie auf der Wiese.
    }  // ↳ Die Vorschau und der bestätigte Zustand nutzen dieselbe Auswahl.
    readonly record struct ChairSurface(SeatSurface? First,SeatSurface? Second,ShadeSurface? Shade,int? Top=null,int? Foot=null,int? Grass=null,int? Lilac=null,int? White=null,CupSpot? Cream=null,CupSpot? Teal=null){  // ↳ Die Geschirrlage gehört nur zum sichtbaren Tisch.
        public static ChairSurface Outside(ChairFinish c,int n,int table)=>n switch{  // ↳ Der eigene Standort bringt Lage und Drehung bereits mit.
            ChairFinish.Parasol=>new(null,null,ShadeSurface.For(c,table)),  // ↳ Ein neuer Stuhlanstrich ändert den einzelnen Schirm nicht.
            1=>new(new SeatSurface(c.SeatOne,c.FrameOne,null),null,null),  // ↳ Der erste Stuhl behält seine Maserung.
            2=>new(null,new SeatSurface(c.SeatTwo,c.FrameTwo,null),null),  // ↳ Auch der zweite bleibt vom Schirm unabhängig.
            ChairFinish.Table=>new(null,null,null,c.TopTint??ChairFinish.OriginalTop,c.FootTint??ChairFinish.OriginalFoot,Cream:c.CreamCup,Teal:c.TealCup),  // ↳ Den freien Tisch auch nach einer einzelnen Drehung erneuern.
            ChairFinish.Grass=>new(null,null,null,Grass:c.Sample(n,ChairPart.Keramik,table)),  // ↳ Nur die ausgewählte Glasur erneuert dieses Modell.
            ChairFinish.Lilac=>new(null,null,null,Lilac:c.Sample(n,ChairPart.Keramik,table)),  // ↳ Violette Hortensie am eigenen Ort.
            ChairFinish.White=>new(null,null,null,White:c.Sample(n,ChairPart.Keramik,table)),  // ↳ Helle Hortensie am eigenen Ort.
            _=>throw new ArgumentOutOfRangeException(nameof(n))  // ↳ Keine fremde Teilenummer als Stuhl auslegen.
        };  // ↳ Beendet die Zuordnung der eigenen Modellmerkmale.
        public static ChairSurface For(Site site,ChairFinish? preview=null){  // ↳ Erfasst nur die an der Terrasse verbliebenen Teile.
            if(site.Kind!="terrace")return default;  // ↳ Andere Gebäude tragen keine Tischmerkmale.
            var c=preview??site.ChairColours;  // ↳ Die Gestaltungsansicht verwendet die gleiche Auswahl wie nach der Bezahlung.
            return new(c.OnDeck(1)?new SeatSurface(c.SeatOne,c.FrameOne,c.PlaceOne):null,  // ↳ Ein entfernter Stuhl besitzt nur eine spätere Rückkehrlage.
                c.OnDeck(2)?new SeatSurface(c.SeatTwo,c.FrameTwo,c.PlaceTwo):null,  // ↳ Die beiden Plätze sind voneinander unabhängig.
                c.OnDeck(ChairFinish.Parasol)?ShadeSurface.For(c,site.Id):null,  // ↳ Nur Teile auf der Terrasse gehören zu deren Modell.
                c.OnDeck(ChairFinish.Table)?c.TopTint??ChairFinish.OriginalTop:null,c.OnDeck(ChairFinish.Table)?c.FootTint??ChairFinish.OriginalFoot:null,  // ↳ Auch die Standardfarbe unterscheidet den Tisch vom leeren Platz.
                c.OnDeck(ChairFinish.Grass)?c.Sample(ChairFinish.Grass,ChairPart.Keramik,site.Id):null,  // ↳ Freie Kübel haben einen eigenen Schlüssel.
                c.OnDeck(ChairFinish.Lilac)?c.Sample(ChairFinish.Lilac,ChairPart.Keramik,site.Id):null,  // ↳ Ein Anstrich außerhalb lässt das Terrassenmodell bestehen.
                c.OnDeck(ChairFinish.White)?c.Sample(ChairFinish.White,ChairPart.Keramik,site.Id):null,  // ↳ Die helle Hortensie bleibt unabhängig.
                c.OnDeck(ChairFinish.Table)?c.CreamCup:null,c.OnDeck(ChairFinish.Table)?c.TealCup:null);  // ↳ Nur bei aufgestelltem Tisch dessen Tassen im Terrassenmodell berücksichtigen.
        }  // ↳ Beendet die Auswahl der Merkmale am Tisch.
    }  // ↳ Nur sichtbare Änderungen erfordern ein neues Modell.
    readonly record struct ModelState(ModelShape Shape,ModelGrowth Growth,int Stock,string Product,int Compost,bool Reeds,  // ↳ Trennt die sichtbaren Vorräte von der Vegetation.
        HouseFinish? Finish,ChairSurface Chairs,string? Flowers,int Stems,char Arm,string? Details);  // ↳ Bezahlte Wand- und Stuhlfarben bleiben getrennt von Vase, Versuchsmarke und Listen.
    sealed class ModelSnapshot(ModelState state){  // ↳ Nur ein neues Modell benötigt eine dauerhafte Kopie des Zustands.
        public bool Folded=>state.Chairs.Shade?.Folded==true;  // ↳ Die Trefferform folgt genau dem Schirm, den dieser Weltknoten gerade zeigt.
        public bool Matches(in ModelState next)=>state==next;  // ↳ Vergleicht alle Werte ohne Textbildung oder alleinigen Hashvergleich.
    }  // ↳ Die Kamera liest im Register weiterhin nur zwei Referenzen.
    readonly Dictionary<int,(Node3D model,ModelSnapshot state)> view=[];  // ↳ Verknüpft sichtbares Modell und zugehörigen Zustand für dieselbe Lebensdauer.
    readonly List<Person> people=[];  // ↳ Initialisiert people mit []
    readonly Dictionary<int,Architecture.Interior> interiors=[];  // ↳ Initialisiert interiors mit []
    internal bool Outdoors(int id)=>people[id].Visible;  // ↳ Outdoors liefert people[id].Visible
    internal bool ThresholdLit(int id)=>interiors[id].Spill;  // ↳ ThresholdLit liefert interiors[id].Spill
    internal float Lamplight(int id)=>interiors[id].Level;  // ↳ Lamplight liefert interiors[id].Level
    void Frontage(MeshInstance3D house,Site site,Address address){  // ↳ Definiert die Aktion Frontage
        float z=address.Form switch{HouseForm.New=>2.29f,HouseForm.Inn=>2.095f,HouseForm.Smallholding=>1.755f,_=>2.245f};  // ↳ Initialisiert z mit den passenden Fall für address.Form
        bool small=address.Form==HouseForm.Smallholding;  // ↳ Das Landhaus trägt Nummer und Eingangslampe am Vordach.
        interiors[site.Owner]=new(house,z,small);  // ↳ Die Position des Außenlichts folgt dem zugehörigen Gebäudemodell.
        if(address.Form==HouseForm.New){  // ↳ Führt den Zweig aus, wenn address.Form==HouseForm.New
            Architecture.Sign(house,address.Number.ToString(),new(-.201f,1.456f,2.469f),.117f,new("203544"));  // ↳ Ruft Architecture.Sign auf
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung address.Form==HouseForm.New
        Vector3 plate=small?new(0,2.431f,z+.73f):new(-.779f,1.78f,z+.074f);  // ↳ Die Landhausnummer steht frei am Vordach statt hinter dem linken Fensterladen.
        Architecture.Sign(house,Math.Max(1,address.Number).ToString(),plate,.185f,Colors.White);  // ↳ Dieselbe Adresse bleibt auch nach einem Anstrich lesbar.
        if(site.Kind=="hut")Haven.Doorstep(house,z);  // ↳ Nur die eigene Hütte bekommt Gießkanne, Holzeimer und Weidenkorb vor die Tür
        if(address.Form==HouseForm.Inn)  // ↳ Ruft Architecture.Sign auf, falls address.Form==HouseForm.Inn
            Architecture.Sign(house,"G A S T H O F    "+string.Join(" ",address.InnName.ToUpperInvariant().ToCharArray()),new(0,2.733f,z+.136f),.288f,new("fff2d5"));  // ↳ Ruft Architecture.Sign auf
    }  // ↳ Ende von Frontage
    Node3D? parked;  // ↳ Legt parked vom Typ Node3D? an
    readonly WeatherView weather=new();  // ↳ Initialisiert weather mit eine neue Instanz mit ()
    readonly RidgeBirds sparrows=new();  // ↳ Initialisiert sparrows mit eine neue Instanz mit ()
    internal int Perched=>sparrows.Count;  // ↳ Perched liefert sparrows.Count
    readonly Landscape land=new();  // ↳ Initialisiert land mit eine neue Instanz mit ()
    readonly DirectionalLight3D sun=new(){LightColor=new("fff0d4"),LightEnergy=1.07f,ShadowEnabled=true,DirectionalShadowMaxDistance=135};  // ↳ Initialisiert sun mit eine neue Instanz mit ()
    readonly Godot.Environment env=new(){  // ↳ Initialisiert env mit eine neue Instanz mit ()
        BackgroundMode=Godot.Environment.BGMode.Color, BackgroundColor=new("adcfe7"),  // ↳ Setzt BackgroundMode auf Godot.Environment.BGMode.Color
        AmbientLightSource=Godot.Environment.AmbientSource.Color, AmbientLightColor=new("c1ddfc"), AmbientLightEnergy=.54f,  // ↳ Setzt AmbientLightSource auf Godot.Environment.AmbientSource.Color
        FogEnabled=true,FogDensity=.0027f,FogLightColor=new("b6d1de")};  // ↳ Setzt FogEnabled auf true
    public readonly Camera3D Eye=new(){Near=.1f,Far=530,Fov=44f};  // ↳ Initialisiert Eye mit eine neue Instanz mit ()
    public Vector3 Target,Look;  // ↳ Legt Target, Look vom Typ Vector3 an
    public float Yaw,Pitch,Distance;  // ↳ Legt Yaw, Pitch, Distance vom Typ float an
    int? tracked;  // ↳ Legt tracked vom Typ int? an
    public bool Follow {get=>tracked.HasValue;set{tracked=value?0:null;beforeWork=null;}}  // ↳ Definiert die Eigenschaft Follow vom Typ bool
    public bool Tracking(Agent a)=>tracked==a.Id;  // ↳ Tracking liefert tracked==a.Id
    public void Track(Agent a){  // ↳ Definiert die Aktion Track
        if(Ego&&valley!=null&&a.Id==valley.Player.Id)return;  // ↳ Aufträge aus Fenstern folgen der Hofperson, die Ego-Ansicht blickt schon aus ihr und bleibt (BP-100.07).
        if(Ego)LeaveEgo();  // ↳ Wer einer anderen Figur folgt, verlässt die Ego-Ansicht (BP-100.03).
        beforeWork=null;closeBed=0;tracked=a.Id;flight=false;facadeHeight=0;Distance=Math.Clamp(Distance,7,16);  // ↳ Setzt beforeWork auf null
        Pitch=Math.Clamp(Pitch,.35f,1.08f);  // ↳ Setzt Pitch auf den begrenzten Wert aus (Pitch,.35f,1.08f)
    }  // ↳ Ende von Track
    float angle,elevation,radius,clock;  // ↳ Legt angle, elevation, radius, clock vom Typ float an
    int seen=-1;  // ↳ Initialisiert seen mit -1
    public static Vector3 Grid(Cell c)=>new(c.X+.5f,.12f,c.Z+.5f);  // ↳ Grid liefert eine neue Instanz mit (c.X+.5f,.12f,c.Z+.5f)
    public static Vector3 Locate(Site site)=>new((float)site.X,0,(float)site.Z);  // ↳ Locate liefert eine neue Instanz mit ((float)site.X,0,(float)site.Z)
    public static Vector3 Locate(Agent a)=>new((float)a.X,0,(float)a.Z);  // ↳ Locate liefert eine neue Instanz mit ((float)a.X,0,(float)a.Z)
    Valley valley=null!;  // ↳ Initialisiert valley mit null!
    public float Rise(float x,float z)=>(float)valley.Elevation(x,z);  // ↳ Rise liefert (float)valley.Elevation(x,z)
    public Vector3 OnGround(Vector3 p)=>p+Vector3.Up*Rise(p.X,p.Z);  // ↳ OnGround liefert p+Vector3.Up*Rise(p.X,p.Z)
    public void Build(Valley v){  // ↳ Definiert die Aktion Build
        valley=v;  // ↳ Setzt valley auf v
        AddChild(sun);AddChild(new WorldEnvironment{Environment=env});AddChild(Eye);Eye.Current=true;  // ↳ Hängt sun in den Szenenbaum ein
        AddChild(land);land.Build(v.S.Seed);AddChild(centre);centre.Build(v);AddChild(weather);weather.Build(Eye);weather.MakeSwifts();life.Build(this);sparrows.Build(this);  // ↳ Hängt land in den Szenenbaum ein
        AddChild(frame);  // ↳ Hängt den Laubrahmen ein; Display führt ihn mit der Kamera.
        foreach(var a in v.S.People){  // ↳ Verarbeitet jedes a aus v.S.People
            var person=new Person();AddChild(person);person.Dress(a.Id==0?v.S.Male:a.Id is 3 or 5,a.Id,a.Clothes);  // ↳ Initialisiert person mit ein neues Objekt vom Typ Person
            people.Add(person);  // ↳ Ergänzt person in people
        }  // ↳ Ende von Schleife über v.S.People
        // A new farm always has a south-facing entrance. Compose around that
        // door and the working area, independently of the town's orientation.
        if(v.F.Day==1&&v.F.Tiles.Count==0){  // ↳ Führt den Zweig aus, wenn v.F.Day==1&&v.F.Tiles.Count==0
            Yaw=angle=-.555f;  // ↳ Setzt Yaw auf angle=-.555f
            Distance=radius=16.95f;Pitch=elevation=.581f;  // ↳ Setzt Distance auf radius=16.95f
            Look=Target=Locate(v.Home)+new Vector3(2.59f,0,3.98f);  // ↳ Setzt Look auf Target=Locate(v.Home)+new Vector3(2.59f,0…
        }else if(v.S.Sites.FirstOrDefault(s=>s.Kind=="terrace") is {} terrace&&Locate(terrace).DistanceTo(Locate(v.Home))<9){  // ↳ Ende von Bedingung v.F.Day==1&&v.F.Tiles.Count==0
            Yaw=angle=.374f;  // ↳ Setzt Yaw auf angle=.374f
            Distance=radius=16.6f;Pitch=elevation=.426f;  // ↳ Setzt Distance auf radius=16.6f
            Look=Target=Locate(v.Home).Lerp(Locate(terrace),.56f)+new Vector3(1.48f,.47f,2.25f);  // ↳ Setzt Look auf Target=Locate(v.Home).Lerp(Locate(terrace)…
        }else{  // ↳ Ende von Bedingung v.S.Sites.FirstOrDefault(s=>s…
            var dir=Locate(v.Market).Normalized();  // ↳ Initialisiert dir mit Locate(v.Market).Normalized()
            Yaw=angle=Mathf.Atan2(dir.X,dir.Z)-2.36f;  // ↳ Setzt Yaw auf angle=Mathf.Atan2(dir.X,dir.Z)-2.36f
            Distance=radius=24;Pitch=elevation=.652f;  // ↳ Setzt Distance auf radius=24
            var garden=v.S.Sites.Where(s=>s.Owner==0&&s.Grows).Take(20).ToArray();  // ↳ Initialisiert garden mit ein Array aus v.S.Sites.Where(s=>s.Owner==0&&s.Grows)…
            if(garden.Length==0)Look=Target=Locate(v.Home)+new Vector3(1.6f,0,3.3f);  // ↳ Setzt Look auf Target=Locate(v.Home)+new Vector3(1.6f,0,3…, falls garden.Length==0
            else{  // ↳ Führt den Alternativzweig aus
                var centre=garden.Aggregate(Vector3.Zero,(sum,b)=>sum+Locate(b))/garden.Length;  // ↳ Initialisiert centre mit garden.Aggregate(Vector3.Zero,(sum,b)=>sum…
                Look=Target=centre.Lerp(Locate(v.Home),.26f);  // ↳ Setzt Look auf Target=centre.Lerp(Locate(v.Home),.26f)
                Yaw=angle=.34f;  // ↳ Setzt Yaw auf angle=.34f
            }  // ↳ Ende von Alternativzweig
        }  // ↳ Ende von Alternativzweig
        Refresh(v);  // ↳ Ruft Refresh mit v auf
        Camera(v,0,true);  // ↳ Ruft Camera auf
        if(v.F.Minutes is >=300 and <=660&&v.S.Water.OpenGround>=50&&!v.Busy)MorningView(v);  // ↳ Ruft MorningView mit v auf, falls v.F.Minutes is >=300 and <=660&&v.S…
        Display(v,0,false);  // ↳ Ruft Display auf
    }  // ↳ Ende von Build
    public void Redress(Valley v){  // ↳ Definiert die Aktion Redress
        var old=people[0];var next=new Person();AddChild(next);next.Dress(v.S.Male,0,v.Player.Clothes);  // ↳ Initialisiert old mit people[0]
        next.Transform=old.Transform;people[0]=next;old.Visible=false;old.QueueFree();  // ↳ Setzt next.Transform auf old.Transform
    }  // ↳ Ende von Redress
    Node3D? ghost;  // ↳ Legt ghost vom Typ Node3D? an
    static Node3D Building(Site b){  // ↳ Definiert Building mit Rückgabetyp Node3D
        if(b.Kind=="pond")return PoolView.Create(b,false,true);  // ↳ Liefert PoolView.Create(b,false,true), falls b.Kind=="pond"
        return b.Kind=="shed"?Architecture.Model(b.Kind,b.Bays+3*b.ExtraRows):Architecture.Model(b.Kind);  // ↳ Liefert je nach b.Kind=="shed" entweder Architecture… oder Architecture…
    }  // ↳ Ende von Building
    string ghostType="";  // ↳ Initialisiert ghostType mit ""
    Site? ghostTerrace;  // ↳ Hält eine versetzte Sitzgruppe von einem späteren Neubau derselben Größe getrennt.
    readonly StandardMaterial3D shine=new(){  // ↳ Initialisiert shine mit eine neue Instanz mit ()
        Transparency=BaseMaterial3D.TransparencyEnum.Alpha,ShadingMode=BaseMaterial3D.ShadingModeEnum.PerPixel,  // ↳ Setzt Transparency auf BaseMaterial3D.TransparencyEnum.Alpha
        CullMode=BaseMaterial3D.CullModeEnum.Back,Roughness=1  // ↳ Setzt CullMode auf BaseMaterial3D.CullModeEnum.Back
    };  // ↳ Ende von Anfangswerte
    int ghostChair=-1;  // ↳ Null bezeichnet den Schirm und bleibt von einer gewöhnlichen Bauvorschau getrennt.
    public void Preview(Site? b,bool possible,Site? terrace=null,int number=-1){  // ↳ Nur ein ausdrücklich gewähltes Einzelstück übernimmt seine Herkunftsfarben.
        if(b==null||b.Kind=="path"){  // ↳ Führt den Zweig aus, wenn b==null||b.Kind=="path"
            if(ghost!=null)ghost.Visible=false;  // ↳ Setzt ghost.Visible auf false, falls ghost!=null
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung b==null||b.Kind=="path"
        if(b.Kind+b.Extension+":"+b.ExtraRows+b.Cultivar+b.Display!=ghostType||ghost==null||ghostTerrace!=terrace||ghostChair!=number){  // ↳ Neubau nur bei anderem Modell oder anderer Herkunft.
            ghostChair=number;  // ↳ Weitere Mausbewegungen versetzen nur den vorhandenen Knoten.
            ghostTerrace=terrace;  // ↳ Merkt das Original ohne dessen Position oder Bestellung zu verändern.
            ghost?.QueueFree();ghostType=b.Kind+b.Extension+":"+b.ExtraRows+b.Cultivar+b.Display;  // ↳ Setzt Preview fort
            ghost=b.Kind=="pot"?Architecture.Tub(b,valley.F.Season):b.Kind=="apple"?OrchardTree.Model(0,0,0,0,false,Valley.Variety(b)):Building(b);  // ↳ Setzt ghost auf je nach b.Kind=="pot" entweder Architecture.Tub… oder b.Kind=="apple"?O…
            if(terrace is {Kind:"terrace"} sourceTable&&ghost is MeshInstance3D piece&&  // ↳ Nur das ausgewählte Möbel erscheint am vorgeschlagenen Ziel.
               ChairFinish.Piece(number)&&b.Kind==ChairFinish.Kind(number))  // ↳ Leitet den Schirm nicht auf einen der beiden Sitzplätze um.
                piece.Mesh=Architecture.PaintedPiece(sourceTable.ChairColours,number,sourceTable.Id,valley.F.Season);  // ↳ Stoffmuster, Mast und Gestell drehen sich um ihren eigenen Mittelpunkt.
            else if(b.Kind=="terrace"&&terrace!=null&&view.TryGetValue(terrace.Id,out var previous)&&previous.model is MeshInstance3D source&&ghost is MeshInstance3D copy)  // ↳ Ganze Terrassen behalten genau ihre verbliebenen Möbel.
                copy.Mesh=source.Mesh;  // ↳ Die transparente Tönung bleibt auf der Vorschauinstanz und verändert kein Material am Original.
            shine.VertexColorUseAsAlbedo=shine.VertexColorIsSrgb=ChairFinish.Linked(b.Kind);  // ↳ Lässt die Materialfarben in der transparenten Stellprobe erkennen.
            shine.CullMode=b.Kind=="parasol"?BaseMaterial3D.CullModeEnum.Disabled:BaseMaterial3D.CullModeEnum.Back;  // ↳ Auch ein Blick von unten zeigt die noch unbestätigten Bahnen.
            void Tint(Node n){  // ↳ Definiert die lokale Funktion Tint
                if(n is GeometryInstance3D model){  // ↳ Führt den Zweig aus, wenn n is GeometryInstance3D model
                    model.MaterialOverride=shine;  // ↳ Setzt model.MaterialOverride auf shine
                    model.CastShadow=GeometryInstance3D.ShadowCastingSetting.Off;  // ↳ Setzt model.CastShadow auf GeometryInstance3D.ShadowCastingSetting…
                }  // ↳ Ende von Bedingung n is GeometryInstance3D model
                foreach(var child in n.GetChildren())Tint(child);  // ↳ Verarbeitet jedes child aus n.GetChildren()
            }  // ↳ Ende von Tint
            Tint(ghost);AddChild(ghost);  // ↳ Ruft Tint mit ghost auf
        }  // ↳ Ende von Bedingung b.Kind+b.Extension+":"+b…
        ghost.Visible=true;ghost.Position=OnGround(Locate(b));ghost.RotationDegrees=new(0,-b.Degrees,0);  // ↳ Setzt ghost.Visible auf true
        shine.AlbedoColor=possible?new Color(.47f,1,.75f,.49f):new Color(1,.21f,.14f,.45f);  // ↳ Setzt shine.AlbedoColor auf je nach possible entweder new Color(.47f,1,… oder new Color(1,.21f,…
    }  // ↳ Ende von Preview
    public Vector3? Ground(Vector2 pos,float y=0){  // ↳ Definiert Ground mit Rückgabetyp Vector3?
        var origin=Eye.ProjectRayOrigin(pos);var dir=Eye.ProjectRayNormal(pos);  // ↳ Initialisiert origin mit Eye.ProjectRayOrigin(pos)
        if(dir.Y>=-.001f)return null;  // ↳ Liefert null, falls dir.Y>=-.001f
        if(valley.S.Terrain==null)return origin+dir*((y-origin.Y)/dir.Y);  // ↳ Liefert origin+dir*((y-origin.Y)/dir.Y), falls valley.S.Terrain==null
        return RayHeight(origin,dir,y);  // ↳ Liefert RayHeight(origin,dir,y)
    }  // ↳ Ende von Ground
    // The height along a ray is linear between x, z and x-z grid crossings.
    // Test in depth order so a raised bank hides lower ground behind it.
    readonly List<float> cuts=new(300);  // ↳ Initialisiert cuts mit eine neue Instanz mit (300)
    Vector3? RayHeight(Vector3 origin,Vector3 ray,float offset)  // ↳ Definiert RayHeight mit Rückgabetyp Vector3?
    {  // ↳ Beginn von RayHeight
        float min=Math.Max(0,(offset+2.41f-origin.Y)/ray.Y),max=(offset-2.41f-origin.Y)/ray.Y;  // ↳ Legt min, max vom Typ float an
        if(max<=min)return null;  // ↳ Liefert null, falls max<=min
        cuts.Clear();cuts.Add(min);cuts.Add(max);  // ↳ Leert cuts
        void Cut(float axis,float dir,int half){  // ↳ Definiert die lokale Funktion Cut
            if(Math.Abs(dir)<.000001f)return;  // ↳ Beendet den Aufruf, falls Math.Abs(dir)<.000001f
            int first=Math.Max(-half,(int)Math.Ceiling(axis+(dir>0?min:max)*dir));  // ↳ Initialisiert first mit den größeren Wert aus (-half,(int)Math.Ceiling(axis+…
            int last=Math.Min(half,(int)Math.Floor(axis+(dir>0?max:min)*dir));  // ↳ Initialisiert last mit den kleineren Wert aus (half,(int)Math.Floor(axis+(dir>0?max:min…
            for(int i=first;i<=last;i++)cuts.Add((i-axis)/dir);  // ↳ Wiederholt den Schritt, solange i<=last
        }  // ↳ Ende von Cut
        Cut(origin.X,ray.X,36);Cut(origin.Z,ray.Z,36);Cut(origin.X-origin.Z,ray.X-ray.Z,72);  // ↳ Ruft Cut auf
        cuts.Sort();  // ↳ Ruft cuts.Sort auf
        float Height(float t){  // ↳ Definiert die lokale Funktion Height
            var p=origin+ray*t;  // ↳ Initialisiert p mit origin+ray*t
            return p.Y-offset-Rise(p.X,p.Z);  // ↳ Liefert p.Y-offset-Rise(p.X,p.Z)
        }  // ↳ Ende von Height
        float from=cuts[0],h=Height(from);  // ↳ Legt from, h vom Typ float an
        for(int i=1;i<cuts.Count;i++){  // ↳ Wiederholt den Schritt, solange i<cuts.Count
            float to=cuts[i],next=Height(to);  // ↳ Legt to, next vom Typ float an
            if(h>=0&&next<=0&&h>next)return origin+ray*Mathf.Lerp(from,to,h/(h-next));  // ↳ Liefert origin+ray*Mathf.Lerp(from,to,h/(h-next)), falls h>=0&&next<=0&&h>next
            from=to;h=next;  // ↳ Setzt from auf to
        }  // ↳ Ende von Zählschleife
        return null;  // ↳ Liefert null
    }  // ↳ Ende von RayHeight
    internal static bool HitVolume(Aabb box,Vector3 origin,Vector3 dir,ref float closest){  // ↳ Definiert HitVolume mit Rückgabetyp bool
        float near=0,far=closest;  // ↳ Legt near, far vom Typ float an
        for(int axis=0;axis<3;axis++){  // ↳ Wiederholt den Schritt, solange axis<3
            float low=box.Position[axis]-origin[axis],high=box.End[axis]-origin[axis];  // ↳ Legt low, high vom Typ float an
            if(Mathf.Abs(dir[axis])<1e-6f){if(low>0||high<0){far=-1;break;}continue;}  // ↳ Führt den Zweig aus, wenn Mathf.Abs(dir[axis])<1e-6f
            float a=low/dir[axis],c=high/dir[axis];  // ↳ Legt a, c vom Typ float an
            near=Math.Max(near,Math.Min(a,c));far=Math.Min(far,Math.Max(a,c));  // ↳ Setzt near auf den größeren Wert aus (near,Math.Min(a,c))
            if(far<near)break;  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls far<near
        }  // ↳ Ende von Zählschleife
        if(far<near||near>=closest)return false;  // ↳ Liefert false, falls far<near||near>=closest
        closest=near;return true;  // ↳ Setzt closest auf near
    }  // ↳ Ende von HitVolume
    static bool SeatHit(Vector3 origin,Vector3 ray,ref float nearest,bool frame){  // ↳ Prüft die tatsächlichen Sitz- und Lehnenmaße in Stuhlkoordinaten.
        bool hit=HitVolume(new Aabb(new(-.25f,.385f,-.23f),new(.50f,.12f,.46f)),origin,ray,ref nearest);  // ↳ Die Latten tragen die obere Klickfläche.
        hit|=HitVolume(new Aabb(new(-.25f,.46f,-.29f),new(.50f,.43f,.15f)),origin,ray,ref nearest);  // ↳ Eine davor liegende Lehne hat Vorrang.
        if(frame)hit|=HitVolume(new Aabb(new(-.23f,0,-.21f),new(.46f,.39f,.42f)),origin,ray,ref nearest);  // ↳ Freistehende Gestelle sind auch unterhalb der Sitzlatten erreichbar.
        return hit;  // ↳ Freier Raum neben dem Stuhl bleibt anklickbar.
    }  // ↳ Tisch und Wiese teilen sich die Sitzgeometrie.
    TriangleMesh? canopyPick,foldedPick;  // ↳ Hält getrennte Suchbäume für gespanntes Dach und schmales Stoffbündel vor.
    bool GardenPieceHit(Site site,Vector3 origin,Vector3 ray,ref float nearest){  // ↳ Überträgt die Sichtlinie auf den wirklichen Bodenpunkt des Einzelstücks.
        if(!view.TryGetValue(site.Id,out var item)||item.model is not MeshInstance3D model)return false;  // ↳ Abgeräumte Modelle bleiben ohne Treffer.
        var local=model.GlobalTransform.AffineInverse();  // ↳ Nimmt Geländehöhe, Zentimeterversatz und freie Drehung mit.
        var start=local*origin;var direction=local.Basis*ray;  // ↳ Eine reine Drehung hält die Entfernung zur Kamera vergleichbar.
        if(site.Kind=="chair")return SeatHit(start,direction,ref nearest,true);  // ↳ Das Gestell ist auch durch den offenen Raum unter dem Dach erreichbar.
        if(site.Kind=="bistro"&&valley.S.Bouquet!=null&&model.GetNodeOrNull<MeshInstance3D>("Vase") is {} vase){  // ↳ Das eigene Vasenmodell reicht über die Tischgrenzen hinaus.
            bool found=VaseHit(vase,origin,ray,ref nearest);float bound=nearest;  // ↳ Der Vasenhals kann auch ohne Treffer auf der Platte sichtbar sein.
            if(HitVolume(model.GetAabb(),start,direction,ref bound)&&CupSurface(model.Mesh,Vector3.Zero,false))  // ↳ Nur beim Blick über den Tisch die Oberflächen des Gedecks prüfen.
                found|=FirstFace(cupPick!,start,direction,ref nearest,out _);  // ↳ Zwischenräume lassen den Blick auf das Gelände und andere Gegenstände frei.
            return found;  // ↳ Der nächstgelegene echte Treffer bestimmt den Tisch.
        }  // ↳ Ende der gemeinsamen Wahl von frei stehendem Gartentisch und Vase.
        if(site.Kind is "bistro" or "planter")return HitVolume(model.GetAabb(),start,direction,ref nearest);  // ↳ Tischplatte und Bewuchs haben eigene höhenabhängige Ziele.
        float limit=nearest;  // ↳ Das umschließende Rechteck dient allein dem schnellen Ausschluss.
        if(!HitVolume(model.GetAabb(),start,direction,ref limit))return false;  // ↳ Außerhalb der gespannten Bahnen ist kein Dreieckstest nötig.
        return ShadeHit(model,item.state.Folded,start,direction,ref nearest);  // ↳ Die sichtbare Stellung bestimmt den Suchbaum auch nach mehrfachem Wechsel.
    }  // ↳ Beendet die Vorprüfung des freistehenden Stücks.
    bool ShadeHit(MeshInstance3D? model,bool folded,Vector3 start,Vector3 direction,ref float nearest){  // ↳ Am Tisch liegen die Koordinaten bereits relativ zum Mastfuß.
        ref var tree=ref (folded?ref foldedPick:ref canopyPick);  // ↳ Neue Farben und Drehungen brauchen kein weiteres Treffernetz.
        if(tree==null){  // ↳ Baut jede Stellung nur beim ersten tatsächlichen Bedarf auf.
            using var sample=model==null?Architecture.PaintedPiece(ChairFinish.Original with{Folded=folded},ChairFinish.Parasol,0):null;  // ↳ Für den zusammengebauten Tisch liefert das einzelne Schirmmodell die gleichen Stoffdreiecke.
            var faces=(model?.Mesh??sample!).GetFaces();  // ↳ Die reine Geometrie ist unabhängig von der jeweiligen Stofffarbe.
            tree=new TriangleMesh();  // ↳ Keine Abhängigkeit von der Lebensdauer des zuerst gewählten Möbelstücks.
            if(!tree.CreateFromFaces(faces)){  // ↳ Akzeptiert nur eine gültige Oberfläche.
                tree.Dispose();tree=null;return false;  // ↳ Bei fehlenden Flächen bleibt der Raum frei anklickbar.
            }  // ↳ Der Baum steht nun für Tisch und Einzelstandort bereit.
        }  // ↳ Ein erneutes Aufspannen verwendet wieder das große Dach.
        using var hit=tree.IntersectRay(start,direction);  // ↳ Erfasst auch den gefalteten Saum bei seitlicher Ansicht.
        if(hit.Count==0)return false;  // ↳ Außerhalb des sichtbaren Bündels bleibt die Blicklinie frei.
        var point=hit["position"].AsVector3();  // ↳ Der erste getroffene Punkt liegt in Schirmkoordinaten.
        if(model==null&&point.Y<Architecture.TableTop)return false;  // ↳ Am Tisch ist unter den Brettern weder ein auswählbarer Standfuß noch ein zugänglicher Mast.
        float distance=start.DistanceTo(point);  // ↳ Ein näherer Stuhl behält seinen Treffer.
        if(distance>=nearest)return false;  // ↳ Der Schirm darf kein davor stehendes Möbel übergehen.
        nearest=distance;return true;  // ↳ Meldet die Treffertiefe auch an die Personenwahl.
    }  // ↳ Beendet den Test des frei platzierten Stücks.
    internal Vector2 PiecePoint(Site site,int part){  // ↳ Liefert den Mittelpunkt am tatsächlichen Standort.
        var place=site.Kind=="terrace"?valley.FurnitureLocation(site,part):site;  // ↳ Verfolgt neben den beiden Sitzen auch die eigene Schirmposition.
        float height=part switch{ChairFinish.Parasol=>1.52f,ChairFinish.Table=>Architecture.TableTop,>=ChairFinish.Grass=>.37f,_=>Architecture.TerraceSeatTop};  // ↳ Zielt auf den Holzschaft oder die Sitzlatten.
        if(ChairFinish.Linked(place.Kind))return Eye.UnprojectPosition(view[place.Id].model.GlobalTransform*(Vector3.Up*height));  // ↳ Die Wiese trägt kein zusätzliches Pflaster.
        if(part>=ChairFinish.Table)return Eye.UnprojectPosition(view[site.Id].model.GlobalTransform*(Architecture.PieceOrigin(part)+Vector3.Up*height));  // ↳ Der Zielpunkt bleibt auch am gedrehten Tisch ortsfest.
        var offset=part==ChairFinish.Parasol?Vector2.Zero:Architecture.ChairOffset(site.ChairColours,part);  // ↳ Die Tischmitte ist der ursprüngliche Standort des Schirms.
        return Eye.UnprojectPosition(ChairFloor(site)*new Vector3(offset.X,height,offset.Y));  // ↳ Beachtet die Terrassendrehung und die geänderten Sitzpositionen.
    }  // ↳ Schließt die Projektion ab.
    internal int? PieceAt(Site site,Vector2 cursor){  // ↳ Wählt nur am aktuellen Standort sichtbare Möbel aus.
        if(site is {Owner:0}&&ChairFinish.Linked(site.Kind)&&cursor.IsFinite()&&ReferenceEquals(valley.By(site.Id),site)&&valley.FurnitureOwner(site.Id) is {} home){  // ↳ Verlangt die eindeutige Verbindung zum Tisch.
            float distance=float.PositiveInfinity;  // ↳ Prüft das einzelne Stück ohne künstliche Bodenfläche.
            return GardenPieceHit(site,Eye.ProjectRayOrigin(cursor),Eye.ProjectRayNormal(cursor),ref distance)?home.Number:null;  // ↳ Liefert bei einem Mast- oder Stofftreffer die Nummer null.
        }  // ↳ Sonst folgt die Prüfung des Tischs.
        if(site is not {Kind:"terrace",Owner:0}||!cursor.IsFinite()||!view.ContainsKey(site.Id)||!ReferenceEquals(valley.By(site.Id),site))return null;  // ↳ Keine alte oder fremde Einrichtung übernehmen.
        var local=ChairFloor(site).AffineInverse();  // ↳ Derselbe Ursprung auf dem Pflaster wie beim Stellen der Stühle.
        var origin=local*Eye.ProjectRayOrigin(cursor);var ray=local.Basis*Eye.ProjectRayNormal(cursor);  // ↳ Den Sichtstrahl in die Tischkoordinaten drehen.
        float nearest=float.PositiveInfinity;int? selected=null;  // ↳ Außerhalb der Möbel bleibt die gesamte Terrasse gewählt.
        for(int n=1;n<=2;n++){  // ↳ Beide Plätze unabhängig von der bevorzugten Pausenseite prüfen.
            if(!site.ChairColours.OnDeck(n))continue;  // ↳ Am früheren Tischplatz bleibt keine unsichtbare Auswahl zurück.
            var seat=Architecture.ChairOffset(site.ChairColours,n);var turn=Architecture.ChairFrame(site.ChairColours,n).Transposed();  // ↳ Die orthogonale Drehung der Sitzlatten rückgängig machen.
            var start=turn*(origin-new Vector3(seat.X,0,seat.Y));var dir=turn*ray;  // ↳ Stuhlposition und individuelle Lehnenrichtung berücksichtigen.
            if(SeatHit(start,dir,ref nearest,false))selected=n;  // ↳ Am Tisch bleibt die bisherige Auswahl über Lehne oder Sitz erhalten.
        }  // ↳ Beendet die Prüfung der am Tisch stehenden Stücke.
        for(int n=ChairFinish.Grass;n<=ChairFinish.Last;n++){  // ↳ Jeder Kübel hat sein eigenes Ziel, auch unter demselben Namen.
            if(!site.ChairColours.OnDeck(n))continue;  // ↳ Am alten Standort bleibt kein unsichtbares Ziel.
            var foot=Architecture.PieceOrigin(n)-Architecture.TerraceTable;  // ↳ Der Suchstrahl liegt im gedrehten Tischsystem.
            if(HitVolume(new Aabb(foot+new Vector3(-.25f,0,-.25f),new(.50f,.80f,.50f)),origin,ray,ref nearest))selected=n;  // ↳ Das nähere Stück gewinnt.
        }  // ↳ Der Schirm bleibt am Mast und am Rand erreichbar.
        if(site.ChairColours.OnDeck(ChairFinish.Table)&&Math.Abs(ray.Y)>.0001f){  // ↳ Die Platte ist rund und hat am Rand keine unsichtbaren Ecken.
            float t=(Architecture.TableTop-origin.Y)/ray.Y;var p=origin+ray*t;  // ↳ Schnitt mit der tatsächlichen Tischhöhe.
            if(t>0&&t<nearest&&p.X*p.X+p.Z*p.Z<.25f){nearest=t;selected=ChairFinish.Table;}  // ↳ Unter der Bespannung bleibt die Platte erreichbar.
        }  // ↳ Beim abgebauten Tisch wird nur der Belag getroffen.
        if(!site.ChairColours.OnDeck(ChairFinish.Parasol))return selected;  // ↳ Am verlassenen Mastloch und über dem Tisch bleibt kein unsichtbares Schirmziel zurück.
        if(site.ChairColours.Folded)return ShadeHit(null,true,origin,ray,ref nearest)?ChairFinish.Parasol:selected;  // ↳ Der frühere Dachrand löst nach dem Schließen keine Schirmauswahl mehr aus.
        float mast=float.PositiveInfinity;  // ↳ Die Stoffbahnen über den Sitzen sollen deren Auswahl nicht verdecken.
        if(HitVolume(new Aabb(new(-.09f,1f,-.09f),new(.18f,1.45f,.18f)),origin,ray,ref mast)&&  // ↳ Nur der Mast oberhalb der Tischplatte und die Spitze gehören zur Schirmauswahl.
           (selected==ChairFinish.Table&&mast<nearest||selected is not int chair||cursor.DistanceSquaredTo(PiecePoint(site,0))<cursor.DistanceSquaredTo(PiecePoint(site,chair))))return 0;  // ↳ Bei Überdeckung in flacher Ansicht entscheidet die Nähe zum sichtbaren Griffpunkt.
        if(selected==null&&ray.Y<-.0001f&&origin.Y>Site.CanopyCloth(0,1)){  // ↳ Ein vom Tisch aus sichtbarer Sitz behält seine Bedienung.
            var table=origin+ray*((Architecture.TableTop-origin.Y)/ray.Y);  // ↳ Die Tischhöhe bleibt in beiden Stellungen gleich.
            var edge=origin+ray*((Site.CanopyCloth(0,1)-origin.Y)/ray.Y);  // ↳ Prüft den äußeren Saum in derselben Höhe wie die Speichen.
            float half=Mathf.Pi/Site.CanopySides;  // ↳ Nutzt die Winkelteilung der sichtbaren Bahnen.
            float angle=Mathf.PosMod(Mathf.Atan2(edge.Z,edge.X),half*2)-half;  // ↳ Bezieht den Abstand auf die Mitte der jeweiligen Kante.
            float fraction=new Vector2(edge.X,edge.Z).Length()*Mathf.Cos(angle)/((float)Site.ParasolRadius*Mathf.Cos(half));  // ↳ Der Ring dreht sich weiterhin mit der Terrasse.
            if(fraction is >=.86f and <=1.01f&&table.X*table.X+table.Z*table.Z>.25f)return 0;  // ↳ Nur ein schmaler Streifen greift, neben der Tischplatte bleibt die Mitte offen.
        }  // ↳ Ende der Saumprüfung.
        return selected;  // ↳ Zwischen den Möbeln bleibt der übliche Terrassentreffer erhalten.
    }  // ↳ Ende des örtlichen Treffertests.
    // Pick the closest building face or trunk, even when the pointer is over the roof.
    public Cell? Pick(Valley v,Vector2 cursor)=>Pick(v,cursor,out _);  // ↳ Pick liefert Pick(v,cursor,out _)
    internal Cell? Pick(Valley v,Vector2 cursor,out float distance,bool bedsOnly=false)=>  // ↳ Vorhandene Flächen- und Sichtprüfungen behalten ihren Zellbezug.
        Pick(v,cursor,out distance,out _,bedsOnly);  // ↳ Nur die Objektauswahl benötigt die zusätzliche Identität.
    internal Cell? Pick(Valley v,Vector2 cursor,out float distance,out Site? selected,bool bedsOnly=false){  // ↳ Behält das tatsächlich getroffene Objekt auch in gemeinsam berührten Zellen.
        var origin=Eye.ProjectRayOrigin(cursor);var dir=Eye.ProjectRayNormal(cursor);  // ↳ Initialisiert origin mit Eye.ProjectRayOrigin(cursor)
        float closest=Ground(cursor) is {} p?origin.DistanceTo(p):float.PositiveInfinity;  // ↳ Initialisiert closest mit je nach Ground(cursor) is {} p entweder origin.DistanceTo… oder float.PositiveInf…
        Cell? hit=null;Site? nearest=null;  // ↳ Bodenpunkt und getroffener Gegenstand bleiben voneinander unabhängig.
        void Consider(Aabb box,Site site){  // ↳ Nur ein näherer Körper darf die bisherige Auswahl ersetzen.
            if(HitVolume(box,origin,dir,ref closest)){hit=site.At;nearest=site;}  // ↳ Die räumliche Prüfung entscheidet statt der Reihenfolge im Hof.
        }
        foreach(var b in v.S.Sites){  // ↳ Verarbeitet jedes b aus v.S.Sites
            // A low camera can see a whole row of boards above the ground
            // behind it. Keep the actual metre cell for rectangle selection.
            if(b.Form is {} shape){  // ↳ Führt den Zweig aus, wenn b.Form is {} shape
                if(dir.Y<-.00001f){  // ↳ Führt den Zweig aus, wenn dir.Y<-.00001f
                    float y=Rise((float)b.X,(float)b.Z)+Architecture.BedLift(b)+.085f;  // ↳ Initialisiert y mit Rise((float)b.X,(float)b.Z)+Architecture…
                    float t=(y-origin.Y)/dir.Y;  // ↳ Initialisiert t mit (y-origin.Y)/dir.Y
                    var at=origin+dir*t;  // ↳ Initialisiert at mit origin+dir*t
                    if(t>0&&t<closest&&shape.Contains(at.X,at.Z)){  // ↳ Führt den Zweig aus, wenn t>0&&t<closest&&shape.Contains(at.X,at.Z…
                        closest=t;nearest=b;hit=new Cell(Mathf.FloorToInt(at.X),Mathf.FloorToInt(at.Z));  // ↳ Setzt closest auf t
                    }  // ↳ Ende von Bedingung t>0&&t<closest&&shape.Contains…
                }  // ↳ Ende von Bedingung dir.Y<-.00001f
                continue;  // ↳ Wechselt zum nächsten Durchlauf
            }  // ↳ Ende von Bedingung b.Form is {} shape
            if(b.Raised){  // ↳ Führt den Zweig aus, wenn b.Raised
                var frame=new Aabb(new(b.At.X,Rise((float)b.X,(float)b.Z),b.At.Z),  // ↳ Initialisiert frame mit ein neues Objekt vom Typ Aabb
                    new(b.W,Architecture.FieldLift+Architecture.BoardTop,b.D));  // ↳ Übergibt new(b.W,Architecture.FieldLift…
                if(HitVolume(frame,origin,dir,ref closest)){  // ↳ Führt den Zweig aus, wenn HitVolume(frame,origin,dir,ref closest)
                    nearest=b;var point=origin+dir*closest;  // ↳ Initialisiert point mit origin+dir*closest
                    hit=new Cell(Math.Clamp(Mathf.FloorToInt(point.X),b.At.X,b.At.X+b.W-1),  // ↳ Setzt hit auf ein neues Objekt vom Typ Cell
                                 Math.Clamp(Mathf.FloorToInt(point.Z),b.At.Z,b.At.Z+b.D-1));  // ↳ Übergibt Math.Clamp(Mathf.FloorToInt(point.Z),b.At…
                }  // ↳ Ende von Bedingung HitVolume(frame,origin,dir,ref…
                continue;  // ↳ Wechselt zum nächsten Durchlauf
            }  // ↳ Ende von Bedingung b.Raised
            if(!bedsOnly&&ChairFinish.Linked(b.Kind)){  // ↳ Das eigene Schirmdach kann über den Stellmeter hinausragen.
                if(GardenPieceHit(b,origin,dir,ref closest)){hit=b.At;nearest=b;}  // ↳ Der vorderste sichtbare Gegenstand bestimmt die Auswahl.
                continue;  // ↳ Keine zusätzliche Gebäudebox zwischen Ständer und Stoff anlegen.
            }  // ↳ Schließt die Auswahl des frei aufgestellten Möbels ab.
            if(bedsOnly||!b.Solid)continue;  // ↳ Wege und leere Beetflächen bleiben durchsichtig.
            if(b.Fence is {} fence){  // ↳ Nur die gezeichneten Streben und Pfosten lassen sich treffen.
                var piece=FenceTrace.For(fence)[b.At];  // ↳ Dasselbe Teilstück wie beim Modellaufbau.
                float floor=Rise((float)b.X,(float)b.Z);  // ↳ Die Bauprüfung verlangt eine ebene Standfläche.
                foreach(var post in piece.Posts)Consider(new Aabb(new(post.X-.074f,floor,post.Y-.074f),new(.148f,1.128f,.148f)),b);  // ↳ Erfasst Pfosten bis zur Kappe.
                foreach(var rail in piece.Spans){
                    var delta=rail.B-rail.A;  // ↳ Transformiert den Sichtstrahl in die Richtung des Riegels.
                    var axis=new Basis(Vector3.Up,Mathf.Atan2(delta.Y,delta.X));
                    var local=axis*(origin-new Vector3(rail.A.X,floor,rail.A.Y));  // ↳ Die lokale X-Achse beginnt am Anfang der Strebe.
                    var size=new Vector3(delta.Length(),.108f,.066f);
                    if(HitVolume(new Aabb(new(0,.335f,-.033f),size),local,axis*dir,ref closest)){hit=b.At;nearest=b;}  // ↳ Unterer Querriegel.
                    if(HitVolume(new Aabb(new(0,.796f,-.033f),size),local,axis*dir,ref closest)){hit=b.At;nearest=b;}  // ↳ Oberer Querriegel.
                }
                continue;
            }  // ↳ Wechselt zum nächsten Durchlauf, falls bedsOnly||!b.Solid
            float height=b.Kind switch{"pond" or "lake"=>.36f,"terrace"=>2.53f,"hut"=>4.5f,"inn"=>7.8f,"house"=>6.2f,"well"=>2.5f,"stand" or "market"=>2.8f,"shed"=>3.1f,  // ↳ Initialisiert height mit den passenden Fall für b.Kind
                "coop"=>2.7f,"kitchen"=>3.95f,"wood"=>5,"apple"=>1+(v.Fruit(b.Id)?.Stage??0),"fence"=>1.1f,"lamp"=>3.2f,_=>2.8f};  // ↳ Für "coop" gilt 2.7f
            if(view.TryGetValue(b.Id,out var shown)&&shown.model is MeshInstance3D shell)  // ↳ Setzt height auf shell.GetAabb().End.Y, falls view.TryGetValue(b.Id,out var shown…
                height=shell.GetAabb().End.Y;  // ↳ Setzt height auf shell.GetAabb().End.Y
            if(b.House!=null){  // ↳ Das Eigenheim trifft nur über seinen Wohnmetern, nicht im ganzen umgebenden Rechteck eines Winkelhauses.
                float floor=Rise((float)b.X,(float)b.Z);  // ↳ Das Haus steht auf ebenem Grund.
                foreach(var c in b.House.Cells)Consider(new Aabb(new(c.X,floor,c.Z),new(1,height,1)),b);  // ↳ Je Wohnmeter ein Körper bis zum First.
                continue;  // ↳ Keine zusätzliche Box über freien Hofecken.
            }  // ↳ Ende des Eigenheims.
            if(b.Angled){  // ↳ Führt den Zweig aus, wenn b.Angled
                // Intersect in model space. A rigid inverse keeps the ray distance comparable.
                var oldOrigin=origin;var oldDirection=dir;  // ↳ Initialisiert oldOrigin mit origin
                var inverse=new Basis(Vector3.Up,Mathf.DegToRad(b.Degrees));  // ↳ Initialisiert inverse mit ein neues Objekt vom Typ Basis
                origin=inverse*(origin-OnGround(Locate(b)));dir=inverse*dir;  // ↳ Setzt origin auf inverse*(origin-OnGround(Locate(b)))
                var corner=new Vector3(-b.Width*.5f,0,-b.Depth*.5f);  // ↳ Initialisiert corner mit ein neues Objekt vom Typ Vector3
                if(b.Kind=="coop"){  // ↳ Führt den Zweig aus, wenn b.Kind=="coop"
                    Consider(new Aabb(corner,new(b.Width,height,1.9f)),b);height=.95f;  // ↳ Ruft Consider auf
                }  // ↳ Ende von Bedingung b.Kind=="coop"
                Consider(new Aabb(corner,new(b.Width,height,b.Depth)),b);  // ↳ Ruft Consider auf
                origin=oldOrigin;dir=oldDirection;continue;  // ↳ Setzt origin auf oldOrigin
            }  // ↳ Ende von Bedingung b.Angled
            var box=new Aabb(new(b.At.X,Rise((float)b.X,(float)b.Z),b.At.Z),new(b.W,height,b.D));  // ↳ Initialisiert box mit ein neues Objekt vom Typ Aabb
            if(b.Kind=="coop"){  // ↳ Führt den Zweig aus, wenn b.Kind=="coop"
                // Only the rear house blocks a high ray. Leave the space over the run open.
                var half=b.Dir%2==0?new Vector3(b.W,2.7f,1.9f):new Vector3(1.9f,2.7f,b.D);  // ↳ Initialisiert half mit je nach b.Dir%2==0 entweder new Vector3(b.W,2… oder new Vector3(1.9f…
                var rear=box.Position+new Vector3(b.Dir==1?b.W-half.X:0,0,b.Dir==2?b.D-half.Z:0);  // ↳ Initialisiert rear mit box.Position+new Vector3(b.Dir==1?b.W-half…
                Consider(new Aabb(rear,half),b);  // ↳ Ruft Consider auf
                box.Size=new(b.W,.95f,b.D);  // ↳ Setzt box.Size auf eine neue Instanz mit (b.W,.95f,b.D)
            }  // ↳ Ende von Bedingung b.Kind=="coop"
            Consider(box,b);  // ↳ Ruft Consider auf
        }  // ↳ Ende von Schleife über v.S.Sites
        selected=nearest;distance=closest;  // ↳ Setzt distance auf closest
        return hit;  // ↳ Liefert hit
    }  // ↳ Ende von Pick
    static readonly (int dx,int dz)[] LaneOffsets=[(0,-1),(1,0),(0,1),(-1,0),(1,-1),(1,1),(-1,1),(-1,-1)];  // ↳ Initialisiert LaneOffsets mit [(0,-1),(1,0),(0,1),(-1,0),(1,-1),(1,1),…
    static int LinkMask(Site site, Dictionary<Cell,string> lanes){  // ↳ Definiert LinkMask mit Rückgabetyp int
        if(site.Fence!=null||site.Kind is not ("path" or "fence"))return 0;  // ↳ Liefert 0, falls site.Kind is not ("path" or "fence")
        int mask=0;  // ↳ Initialisiert mask mit 0
        for(int i=0;i<LaneOffsets.Length;i++){  // ↳ Wiederholt den Schritt, solange i<LaneOffsets.Length
            var (dx,dz)=LaneOffsets[i];  // ↳ Setzt var (dx,dz) auf LaneOffsets[i]
            if(lanes.GetValueOrDefault(site.At.Offset(dx,dz))==site.Kind)mask|=1<<i;  // ↳ Aktualisiert mask über |= mit 1<<i, falls lanes.GetValueOrDefault(site.At.Offset…
        }  // ↳ Ende von Zählschleife
        return mask;  // ↳ Liefert mask
    }  // ↳ Ende von LinkMask
    readonly LivingAir life=new();  // ↳ Initialisiert life mit eine neue Instanz mit ()
    internal int AirDetails=>life.Visible;  // ↳ AirDetails liefert life.Visible
    internal LivingAir AirLife=>life;  // ↳ AirLife liefert life
    readonly Dictionary<int,MeshInstance3D> rotors=[];  // ↳ Initialisiert rotors mit []
    readonly HashSet<int> running=[];  // ↳ Initialisiert running mit []
    internal bool HasRotor(int id)=>rotors.ContainsKey(id);  // ↳ HasRotor liefert rotors.ContainsKey(id)
    internal bool CoolingNow(int id)=>running.Contains(id);  // ↳ CoolingNow liefert running.Contains(id)
    readonly List<(OmniLight3D light,bool municipal,int id)> streetLights=[];  // ↳ Initialisiert streetLights mit []
    readonly Dictionary<int,(MeshInstance3D node,int level,decimal precise)> topsoils=[];  // ↳ Initialisiert topsoils mit []
    bool lastLit,lastSwitch,lightsDirty;  // ↳ Legt lastLit, lastSwitch, lightsDirty vom Typ bool an
    MeshInstance3D? intakeHandle;  // ↳ Legt intakeHandle vom Typ MeshInstance3D? an
    int intakeId;  // ↳ Legt intakeId vom Typ int an

    internal readonly GardenReflection Mirrors=new();  // ↳ Initialisiert Mirrors mit eine neue Instanz mit ()
    bool localMirrors;  // ↳ Legt localMirrors vom Typ bool an
    void Refresh(Valley v){  // ↳ Definiert die Aktion Refresh
        intakeHandle=null;gauge=wellGauge=null;  // ↳ Setzt intakeHandle auf null
        foreach(int id in panes.Keys.Where(id=>v.By(id)?.Kind!="glass").ToArray())panes.Remove(id);  // ↳ Verarbeitet jedes id aus panes.Keys.Where(id=>v.By(id)?.Kind!…
        running.Clear();  // ↳ Leert running
        foreach(var q in v.CoolingPlan())if(q.Enabled)running.Add(q.Site);  // ↳ Verarbeitet jedes q aus v.CoolingPlan()
        foreach(int id in rotors.Keys.Where(x=>v.Cold(x)==null).ToArray())rotors.Remove(id);  // ↳ Verarbeitet jedes id aus rotors.Keys.Where(x=>v.Cold(x)==null)…
        land.Sync(v);  // ↳ Ruft land.Sync mit v auf
        weather.UpdateRoofs(v);  // ↳ Ruft weather.UpdateRoofs mit v auf
        signals.Start();  // ↳ Ruft signals.Start auf
        var sites=v.S.Sites;  // ↳ Initialisiert sites mit v.S.Sites
        bedSurface.Clear();  // ↳ Leert bedSurface
        foreach(var site in sites)if(site.Grows){  // ↳ Verarbeitet jedes site aus sites
            foreach(var c in site.Cells())bedSurface[c]=site;  // ↳ Verarbeitet jedes c aus site.Cells()
            if(site.Kind=="glass")bedSurface.TryAdd(site.Door,site);  // ↳ Ruft bedSurface.TryAdd auf, falls site.Kind=="glass"
        }  // ↳ Ende von Bedingung site.Grows
        var lanes=sites.Where(b=>b.Fence==null&&b.Kind is ("path" or "fence")).ToDictionary(b=>b.At,b=>b.Kind);  // ↳ Initialisiert lanes mit sites.Where(b=>b.Kind is "path" or "fence"…
        SquareMeshes(v,lanes);  // ↳ Ruft SquareMeshes auf
        var ids=sites.Select(x=>x.Id).ToHashSet();  // ↳ Initialisiert ids mit sites.Select(x=>x.Id).ToHashSet()
        foreach(int id in view.Keys.Where(k=>!ids.Contains(k)).ToArray()){view[id].model.QueueFree();view.Remove(id);topsoils.Remove(id);RemovePlant(id);}  // ↳ Verarbeitet jedes id aus view.Keys.Where(k=>!ids.Contains(k))…
        var sale=new[]{v.Player,v.Helper}.Select(a=>a.Jobs.FirstOrDefault() is {Tool:"sell"} j&&a.At==j.Goal&&a.Next==null?j:null).FirstOrDefault(j=>j!=null);  // ↳ Initialisiert sale mit den ersten Treffer oder den Standardwert aus new[]{v.Player,v.Helper}…
        IndexPlots(v.Diary.Trials);  // ↳ Ruft IndexPlots mit v.Diary.Trials auf
        var crops=v.F.Tiles.ToDictionary(t=>t.Id);  // ↳ Initialisiert crops mit v.F.Tiles.ToDictionary(t=>t.Id)
        foreach(var b in sites){  // ↳ Verarbeitet jedes b aus sites
            if(!IndividualSquare&&b.Owner==1&&b.Kind is "path" or "border")continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !IndividualSquare&&b.Owner==1&&b.Kind is…
            var bed=b.Grows?crops.GetValueOrDefault(b.Id):null;  // ↳ Initialisiert bed mit je nach b.Grows entweder crops.GetValueOrD… oder null
            if(bed is {Crop.Length:>0})signals.Sample(v,bed,b);  // ↳ Ruft signals.Sample auf, falls bed is {Crop.Length:>0}
            decimal precise=bed==null?0:v.Game.ExactMoisture(bed);  // ↳ Initialisiert precise mit je nach bed==null entweder 0 oder v.Game.ExactMoist…
            int moisture=(int)precise;  // ↳ Initialisiert moisture mit (int)precise
            int stage=PhaseOf(bed);  // ↳ Initialisiert stage mit PhaseOf(bed)
            bool home=b.Kind is "hut" or "house" or "inn";  // ↳ Initialisiert home mit b.Kind is "hut" or "house" or "inn"
            int stock=home?v.AddressOf(b).ModelKey:b.Kind is "border" or "terrace"?v.F.Season*3+b.Id%3:b.Id==sale?.Id?sale.Units:0;  // ↳ Initialisiert stock mit je nach home entweder v.AddressOf(b)… oder b.Kind is…
            if(b.Kind=="shed")stock=b.Bays+3*b.ExtraRows+(v.Cold(b.Id) is {} room?room.Solar?18:9:0);  // ↳ Setzt stock auf b.Bays+3*b.ExtraRows+(v.Cold(b.Id) is {}…, falls b.Kind=="shed"
            if(b.Kind==Pasture.Kind)stock=Architecture.FoldStock(v.HerdAt(b.Id));  // ↳ Der Offenstall zeigt seine Schafe, Ziegen und Rinder samt Weidetränke und wechselt das Modell nach Kauf, Abgabe oder Bau.
            var orchard=b.Kind=="apple"?v.Fruit(b.Id):null;  // ↳ Initialisiert orchard mit je nach b.Kind=="apple" entweder v.Fruit(b.Id) oder null
            int rings=orchard==null?0:Math.Clamp((orchard.Days-9)*2/(v.F.Options.Length*3),0,14);  // ↳ Initialisiert rings mit je nach orchard==null entweder 0 oder Math.Clamp(…
            int cut=orchard==null?-1:v.SincePruning(b.Id);  // ↳ Initialisiert cut mit je nach orchard==null entweder -1 oder v.SincePruning(b…
            if(cut>=6)cut=-1;  // ↳ Setzt cut auf -1, falls cut>=6
            int mask=b.Form!=null?0:b.Grows?Architecture.BedEdges(b,bedSurface):LinkMask(b,lanes);  // ↳ Initialisiert mask mit je nach b.Form!=null entweder 0 oder b.Grows?Architect…
            int stems=0;  // ↳ Nur eine aufgestellte Vase hat sichtbare Stiele.
            var owner=ChairFinish.Linked(b.Kind)?v.FurnitureOwner(b.Id):null;  // ↳ Freie Standorte verweisen auf die kaufende Terrasse.
            int flowerTable=b.Kind=="terrace"&&b.ChairColours.OnDeck(ChairFinish.Table)?b.Id:b.Kind=="bistro"?owner?.Table.Id??0:0;  // ↳ Der Strauß wird an genau einem Standort gezeigt.
            var flowers=flowerTable==0?null:v.TableFlowers(flowerTable,out stems);  // ↳ Der Kern bestimmt Art und frische Restmenge.
            var shape=new ModelShape(b.At,b.Dir,b.Skew,b.Pivot,b.Extension,b.ExtraRows,b.Pavers,  // ↳ Verwendet Zellwerte und Zentimeter direkt.
                b.Arc??b.Fence,b.Raised,mask,b.Form?.Slice,b.Form?.Area);  // ↳ Friert auch die gemeinsame Beetkante für den nächsten Vergleich ein.
            var growth=new ModelGrowth(bed?.Crop,bed?.Density,stage,bed?.Weed,b.Kind is "wood" or "apple" or "pot" or "planter"?v.F.Season:0,  // ↳ Auch versetzte Pflanzkübel folgen der Jahreszeit.
                b.Cultivar,orchard?.Stage,orchard?.Fruit,rings,cut,orchard?.BoughMemory??0,  // ↳ Nach der Ernte kann dieselbe Krone weiter nachgeben.
                Math.Min(orchard?.Ground??0,OrchardTree.GroundShown),Math.Min(orchard?.Rotten??0,OrchardTree.GroundShown));  // ↳ Nur Änderungen der gezeichneten Früchte erfordern ein neues Modell.
            int compost=b.Kind=="hut"&&v.Bin is {} binState?binState.Ready?3:binState.Running?2:1:0;  // ↳ Unterscheidet fehlenden, leeren, laufenden und fertigen Kompost.
            if(b.Kind=="hut"&&v.Bin is {} kit)compost+=(kit.Sieve?4:0)+(kit.Worms is {} box?Valley.WormPace(box.Wet)<100?16:8:0);  // ↳ Sieb und Wurmkiste samt Feuchtebild erneuern das Hausmodell.
            string? details=null;  // ↳ Nur Listen mit wechselnder Länge benötigen eine eigene Darstellung.
            if(flowers!=null&&v.S.Bouquet?.Spot is {} spot)details=$":vase:{spot.Xmm},{spot.Zmm},{spot.Degrees}";  // ↳ Nur der betroffene Tisch wird nach der Übernahme neu gezeichnet.
            var offsets=bed==null?null:v.History(bed)?.Positions;  // ↳ Ermittelt offsets für Refresh.
            if(offsets!=null)details=":w"+string.Join(":",offsets.Select(p=>$"{p.Key},{p.Value.East},{p.Value.South}"));  // ↳ Vermerkt Reihenfolge und Lage der versetzten Pflanzen.
            if(b.Kind=="yard"){  // ↳ Führt den Zweig aus, wenn b.Kind=="yard"
                var plan=v.ConstructionPlan(b);  // ↳ Initialisiert plan mit v.ConstructionPlan(b)
                details=$":yard:{plan.Step}:{string.Join(",",plan.Parts.Select(p=>p.Staged))}";  // ↳ Hält Bauschritt und bereitgestellte Teile fest.
            }  // ↳ Ende von Bedingung b.Kind=="yard"
            if(b.Kind=="market"&&v.S.Retail is {} shop){  // ↳ Führt den Zweig aus, wenn b.Kind=="market"&&v.S.Retail is {} shop
                details=":"+string.Join(',',shop.Shelves.Select(p=>v.OnShelf(p.Key)));  // ↳ Liest alle sichtbaren Regalbestände in ihrer bisherigen Reihenfolge.
                if(shop.Order is {} o)details+=":"+ (o.Total()-o.Delivered-o.OnBoard);  // ↳ Ergänzt die noch nicht abgeholte Menge.
            }  // ↳ Ende von Bedingung b.Kind=="market"&&v.S.Retail is…
            if(b.Kind=="market")details+=":ort:"+v.S.Village;  // ↳ Der bestätigte Ortsname gehört auch ohne Regalwechsel zum sichtbaren Schild.
            if(b.House!=null)details=":home:"+b.House.Signature;  // ↳ Jeder Umbau des Eigenheims tauscht sein Modell aus (BP-021.25).
            var outfit=v.FittedAt(b.Id);  // ↳ Einbauten wie Kistenregal und Traufrinne (BP-021.32).
            if(outfit.Count>0)details+=":fit:"+string.Join(",",outfit.OrderBy(p=>p.Key,StringComparer.Ordinal).Select(p=>$"{p.Key}={p.Value}"));  // ↳ Ein Ein- oder Ausbau tauscht das Modell aus.
            char arm=markedPlots.GetValueOrDefault(b.Id);  // ↳ Initialisiert arm mit markedPlots.GetValueOrDefault(b.Id)
            var surface=owner is {} linked?ChairSurface.Outside(linked.Table.ChairColours,linked.Number,linked.Table.Id):ChairSurface.For(b);  // ↳ Erneuert nur die tatsächlich von der Lasur oder dem Muster betroffene Instanz.
            var key=new ModelState(shape,growth,stock,b.Id==sale?.Id?sale.K:"",compost,b.Kind=="pond"&&v.PoolAt(b.Id)?.Reeds==true,  // ↳ Aktualisiert auch Ware und Schilf bei gleichem Standort.
                b.Kind=="hut"?v.S.Finish:null,surface,flowers,stems,arm,details);  // ↳ Merkt auch für die Wiese den bezahlten Farbstand.
            if(view.TryGetValue(b.Id,out var old)){  // ↳ Führt den Zweig aus, wenn view.TryGetValue(b.Id,out var old)
                if(old.state.Matches(key)){  // ↳ Der Bodenzustand kann sich auch ohne Austausch der Modellknoten ändern.
                    if(bed!=null&&stage>0)Tissue(v,bed,b.Kind=="glass");  // ↳ Ruft Tissue auf, falls bed!=null&&stage>0
                    if(bed!=null&&topsoils.TryGetValue(b.Id,out var cover)&&cover.precise!=precise){  // ↳ Führt den Zweig aus, wenn bed!=null&&topsoils.TryGetValue(b.Id,out…
                        cover.node.MaterialOverride=Crops.FieldSkin(moisture);  // ↳ Setzt cover.node.MaterialOverride auf Crops.FieldSkin(moisture)
                        topsoils[b.Id]=(cover.node,moisture,precise);  // ↳ Setzt topsoils[b.Id] auf (cover.node,moisture,precise)
                    }  // ↳ Ende von Bedingung bed!=null&&topsoils.TryGetValue…
                    continue;  // ↳ Wechselt zum nächsten Durchlauf
                }  // ↳ Feuchte und Pflanzengewebe bleiben unabhängig vom Modellwechsel.
                topsoils.Remove(b.Id);  // ↳ Entfernt b.Id aus topsoils
                old.model.QueueFree();  // ↳ Merkt old.model zum Freigeben vor
            }  // ↳ Ende von Bedingung view.TryGetValue(b.Id,out var…
            Node3D model=b.Kind switch {  // ↳ Initialisiert model mit den passenden Fall für b.Kind
                "path" or "fence"=>Lanes.Model(b,mask,v.S.Terrain),  // ↳ Für "path" or "fence" gilt Lanes.Model(b,mask,v.S.Terrain)
                "wood" or "apple"=>OrchardTree.Model(b.Id%5,orchard?.Stage??3,orchard?.Fruit??0,v.F.Season,b.Kind=="wood",Valley.Variety(b),rings,cut,orchard?.Ground??0,orchard?.Rotten??0),  // ↳ Baum mit Behang und Fallobst.
                "bed"=>new Node3D(),  // ↳ Für "bed" gilt ein neues Objekt vom Typ Node3D
                "pot"=>Architecture.Tub(b,v.F.Season),  // ↳ Für "pot" gilt Architecture.Tub(b,v.F.Season)
                "yard"=>Architecture.SiteWork(b,v.ConstructionPlan(b)),  // ↳ Für "yard" gilt Architecture.SiteWork(b,v.ConstructionPlan…
                "shed"=>Architecture.Model(b.Kind,stock),  // ↳ Für "shed" gilt Architecture.Model(b.Kind,stock)
                "lake" or "pond"=>PoolView.Create(b,v.PoolAt(b.Id)!.Reeds),  // ↳ Für "lake" or "pond" gilt PoolView.Create(b,v.PoolAt(b.Id)!.Reeds)
                Valley.HouseKind=>Architecture.OwnHome(b.House!,HouseView.Full),  // ↳ Eigenheim nach eigenem Grundriss mit Decke und Dach (HouseModel.cs).
                _=>Architecture.Model(b.Kind,stock,b.Id==sale?.Id?sale.K:"")  // ↳ Für _ gilt Architecture.Model(b.Kind,stock,b.Id=…
            };  // ↳ Ende von Schleife über sites
            if(orchard is {BoughMemory:>0})OrchardTree.BendBranches(model,orchard);  // ↳ Nur dieser Baum erhält seine gespeicherte Restbiegung.
            if(b.Kind=="terrace"&&(chairPreview is {} preview&&preview.Before==b?preview.Preview:b.Chairs) is {} chairs)  // ↳ Ein Entwurf gilt nur für das tatsächlich gewählte und unveränderte Möbelstück.
                ((MeshInstance3D)model).Mesh=Architecture.PaintedTerrace(stock,chairs);  // ↳ Erhält Drehung, Untergrund und den Platz der Vase.
            if(owner is {} piece){  // ↳ Die eigenen Farben kommen weiterhin vom ursprünglichen Tisch.
                var finish=chairPreview is {} paint&&paint.Before==piece.Table?paint.Preview:piece.Table.ChairColours;  // ↳ Bewahrt eine laufende Materialprobe bei einem notwendigen Neuaufbau.
                ((MeshInstance3D)model).Mesh=Architecture.PaintedPiece(finish,piece.Number,piece.Table.Id,v.F.Season);  // ↳ Die Reihenfolge der Standorte im Spielstand ist unerheblich.
            }  // ↳ Das Möbel erhält unten seine unabhängige Lage und Ausrichtung.
            if(flowers!=null){  // ↳ Die Höhe des Terrassenbodens entfällt draußen.
                var vase=Architecture.TableVase(flowers,stems,b.Kind=="terrace",v.S.Bouquet!.Spot??VaseSpot.Original);  // ↳ Alte Höfe belassen die Vase auf der dritten Leiste.
                model.AddChild(vase);  // ↳ Beim Wechsel verschwindet das alte Modell.
            }  // ↳ Zeigt nur die tatsächlich aufgestellten frischen Stiele.
            if(b.Kind=="shed"&&stock>9)rotors[b.Id]=Architecture.Fan(model,b);  // ↳ Setzt rotors[b.Id] auf Architecture.Fan(model,b), falls b.Kind=="shed"&&stock>9
            if(b.Kind=="hut"&&(finishPreview??v.S.Finish) is {} boards)((MeshInstance3D)model).Mesh=Architecture.PaintedHome(v.AddressOf(b),boards);  // ↳ Lädt die gespeicherte Lasur oder die laufende Vorschau nach dem Modellaufbau.
            if(b.Kind=="hut"&&v.Bin is {} bin)Architecture.AddComposter(model,bin);  // ↳ Ruft Architecture.AddComposter auf, falls b.Kind=="hut"&&v.Bin is {} bin
            if(home)Frontage((MeshInstance3D)model,b,v.AddressOf(b));  // ↳ Ruft Frontage auf, falls home
            if(b.Kind=="glass")panes[b.Id]=(model.GetNode<MeshInstance3D>("Schiebetür"),new(model,b,v));  // ↳ Setzt panes[b.Id] auf (model.GetNode<MeshInstance3D>…, falls b.Kind=="glass"
            if(b.Kind=="pump")Architecture.AddIntake(model,v.Connected(b.Id));  // ↳ Ruft Architecture.AddIntake auf, falls b.Kind=="pump"
            if(outfit.Count>0)Architecture.AddFittings(model,b,outfit);  // ↳ Regale und Rinnen hinter dem Schuppen.
            if(b.Kind=="market"){  // ↳ Führt den Zweig aus, wenn b.Kind=="market"
                Architecture.Sign(model,"FACHMARKT   ·   "+v.S.Village.ToUpperInvariant(),new(0,2.361f,1.412f),.202f,Colors.White);  // ↳ Ruft Architecture.Sign auf
                Architecture.ShopFloor(model,v);  // ↳ Ruft Architecture.ShopFloor auf
                pickupHatch=model.GetNode<MeshInstance3D>("Klappe");  // ↳ Setzt pickupHatch auf model.GetNode<MeshInstance3D>("Klappe")
            }  // ↳ Ende von Bedingung b.Kind=="market"
            if(b.Kind=="coop")model.AddChild(new BirdView{Name="Flock"});  // ↳ Hängt new BirdView{Name="Flock"} in den Szenenbaum ein, falls b.Kind=="coop"
            if(b.Kind is "wood" or "apple")TreeQuality(model);  // ↳ Ruft TreeQuality mit model auf, falls b.Kind is "wood" or "apple"
            if(bed!=null){  // ↳ Führt den Zweig aus, wenn bed!=null
                int variant=Crops.Variant(v.S.Seed,b.At);  // ↳ Initialisiert variant mit Crops.Variant(v.S.Seed,b.At)
                Vector2[]? points=offsets==null?null:v.PlantPlaces(bed).Select(p=>new Vector2(p.X,p.Y).Rotated(-b.Degrees*Mathf.Pi/180)).ToArray();  // ↳ Rechnet die Kartenpunkte in die Achsen des gedrehten Modells um.
                var crop=b.Form is {} form?Crops.PlantedOutline(form,bed.Crop,stage,bed.Weed,variant,bed.Density,b.Raised,points):  // ↳ Ermittelt crop für Refresh.
                    Crops.PlantedModel(bed.Crop,stage,false,bed.Weed,variant,bed.Density,b.Kind=="glass",points);  // ↳ Gibt bei beiden Beetformen dieselben Plätze an die Geometrie weiter.
                model.AddChild(crop);  // ↳ Hängt crop in den Szenenbaum ein
                if(b.Form==null)Architecture.EdgeBoards(crop,mask,variant,b.Raised);  // ↳ Ruft Architecture.EdgeBoards auf, falls b.Form==null
                var soil=crop.GetNode<MeshInstance3D>("Krume");  // ↳ Initialisiert soil mit crop.GetNode<MeshInstance3D>("Krume")
                soil.MaterialOverride=Crops.FieldSkin(moisture);  // ↳ Setzt soil.MaterialOverride auf Crops.FieldSkin(moisture)
                topsoils[b.Id]=(soil,moisture,precise);  // ↳ Setzt topsoils[b.Id] auf (soil,moisture,precise)
                if(stage>0)Tissue(v,bed,b.Kind=="glass",crop.GetNode<MeshInstance3D>("Kultur"));  // ↳ Ruft Tissue auf, falls stage>0
                else RemovePlant(b.Id);  // ↳ Führt den Alternativzweig aus
                crop.Position=Vector3.Up*Architecture.BedLift(b);  // ↳ Setzt crop.Position auf Vector3.Up*Architecture.BedLift(b)
                if(arm!=default)model.AddChild(Architecture.PlotMarker(arm,b));  // ↳ Hängt Architecture.PlotMarker(arm,b) in den Szenenbaum ein, falls arm!=default
            }  // ↳ Ende von Bedingung bed!=null
            model.Position=OnGround(Locate(b));  // ↳ Setzt model.Position auf OnGround(Locate(b))
            if(b.Kind is not ("path" or "fence"))model.RotationDegrees=new(0,-b.Degrees,0);  // ↳ Setzt model.RotationDegrees auf eine neue Instanz mit (0,-b.Degrees,0), falls b.Kind is not ("path" or "fence")
            if(b.House!=null)model.Visible=!HomeDrafting;  // ↳ Während eines Entwurfs zeigt der Hausbau sein eigenes Modell an dieser Stelle.
            AddChild(model);view[b.Id]=(model,new ModelSnapshot(key));  // ↳ Speichert den neuen Zustand erst mit dem fertig aufgebauten Modell.
        }  // ↳ Ende von Schleife über sites
        land.GroundShadows(view);  // ↳ Ruft land.GroundShadows mit view auf
        if(localMirrors)Mirrors.Update(v,view);  // ↳ Ruft Mirrors.Update auf, falls localMirrors
        wellGauge=view[v.Well.Id].model.GetNode<MeshInstance3D>("Pegel");  // ↳ Setzt wellGauge auf view[v.Well.Id].model…
        if(v.Pump is {} station){  // ↳ Führt den Zweig aus, wenn v.Pump is {} station
            intakeId=station.Id;  // ↳ Setzt intakeId auf station.Id
            gauge=view[station.Id].model.GetNode<MeshInstance3D>("Pegel");  // ↳ Setzt gauge auf view[station.Id].model…
            intakeHandle=view[station.Id].model.GetNode<MeshInstance3D>("Regenventil");  // ↳ Setzt intakeHandle auf view[station.Id].model…
        }  // ↳ Ende von Bedingung v.Pump is {} station
        streetLights.Clear();  // ↳ Leert streetLights
        foreach(var lamp in sites)  // ↳ Verarbeitet jedes lamp aus sites
            if(lamp.Kind is "lamp" or "lantern" && view[lamp.Id].model.GetNodeOrNull<OmniLight3D>("Light") is {} light)  // ↳ Ergänzt (light,lamp.Owner==1,lamp.Id) in streetLights, falls lamp.Kind is "lamp" or "lantern" && view…
                streetLights.Add((light,lamp.Owner==1,lamp.Id));  // ↳ Ergänzt (light,lamp.Owner==1,lamp.Id) in streetLights
        lightsDirty=true;  // ↳ Setzt lightsDirty auf true
        life.Place(v);sparrows.Place(v,view);  // ↳ Ruft life.Place mit v auf
        signals.Finish();  // ↳ Ruft signals.Finish auf
        seen=v.Revision;  // ↳ Setzt seen auf v.Revision
    }  // ↳ Ende von Refresh
    internal int Impressions=>windMap.Impressions;  // ↳ Impressions liefert windMap.Impressions
    public void Display(Valley v,float dt,bool paused){  // ↳ Definiert die Aktion Display
        ShowQuarter(v);  // ↳ Das erste Bild und ein Zuzug erweitern das Viertel, sonst bleibt die Geometrie unverändert.
        if(seen!=v.Revision)Refresh(v);  // ↳ Ruft Refresh mit v auf, falls seen!=v.Revision
        ShowFestival(v);  // ↳ Festschmuck des heutigen Termins nach Uhrzeit und Wegenetz (BP-088.01).
        ShowDailyStall(v);  // ↳ Leons Marktstand an seinen Arbeitstagen (BP-058.18).
        ShowProjects(v);  // ↳ Bauten der eingeweihten Dorfprojekte, am Markttag mit Ware in den Markthütten (BP-088.05).
        if(!paused){clock+=dt;GrowShoots();}  // ↳ Führt den Zweig aus, wenn !paused
        MoveHatch(v);  // ↳ Ruft MoveHatch mit v auf
        if(intakeHandle is {} valve){  // ↳ Führt den Zweig aus, wenn intakeHandle is {} valve
            float angle=v.Connected(intakeId)?0:Mathf.Pi*.5f;  // ↳ Initialisiert angle mit je nach v.Connected(intakeId) entweder 0 oder Mathf.Pi*.5f
            valve.Rotation=new(0,0,dt==0?angle:Mathf.MoveToward(valve.Rotation.Z,angle,dt*6));  // ↳ Setzt valve.Rotation auf eine neue Instanz mit (0,0,dt==0?angle:Mathf.MoveToward(valve…
        }  // ↳ Ende von Bedingung intakeHandle is {} valve
        windMap.Begin(v,clock);  // ↳ Ruft windMap.Begin auf
        signals.Animate(clock);  // ↳ Ruft signals.Animate mit clock auf
        float day=(float)v.F.Minutes/60;weather.UpdateWeather(dt,v.F.Weather,day,paused,v.Airflow);  // ↳ Initialisiert day mit (float)v.F.Minutes/60
        Haven.Poll();  // ↳ Ruft Haven.Poll auf
        Crops.PollSoil();  // ↳ Ruft Crops.PollSoil auf
        PollPanorama();  // ↳ Ruft PollPanorama auf
        float colour=Illuminate(v,day,paused?0:dt);  // ↳ Initialisiert colour mit Illuminate(v,day,paused?0:dt)
        life.Conditions(windMap.DustFields,v.Airflow.Gust,windMap.LooseLeaves>0&&v.SnowCover<=0);  // ↳ Ruft life.Conditions auf
        life.Ground(windMap.Pickup,windMap.Picks,new(Look.X,Look.Z));  // ↳ Ruft life.Ground auf
        life.Show(v.F.Season,v.F.Weather,colour);  // ↳ Ruft life.Show auf
        sparrows.Show(life.Quality,v.F.Season,v.F.Weather,colour,clock);  // ↳ Ruft sparrows.Show auf
        weather.Fly(paused?0:dt,v.F.Weather,v.F.Season,colour);  // ↳ Ruft weather.Fly auf
        frame.Follow(Eye,v.F.Season,FrameReach(v),dt);  // ↳ Laubrahmen nach der Kamera dieses Bildes, auch in der Pause.
        Architecture.CottageDaylight(colour);  // ↳ Ruft Architecture.CottageDaylight mit colour auf
        bool walkers=ShowQuarterPeople(v,dt,paused);  // ↳ Fußgänger vor dem Eingang zusammen mit dem Viertel darstellen
        centre.ShowHall(v,Eye.Position,Look,colour,dt,people[0],walkers,paused);  // ↳ Türsensor und Kassenanzeige auch ohne eigenen Wagen bedienen
        foreach(var (id,lights) in interiors)  // ↳ Setzt Display fort
            lights.Set(id==0?!v.Sleeping&&!v.LivesInHome:v.WindowsLit(v.S.People[id]),colour,lightQuality);  // ↳ Das Landhaus bleibt dunkel, solange die Hofperson schläft oder im Eigenheim wohnt (BP-021.41).
        foreach(var pool in v.Waters.Pools){  // ↳ Verarbeitet jedes pool aus v.Waters.Pools
            var water=(PoolView)view[pool.Id].model;  // ↳ Initialisiert water mit (PoolView)view[pool.Id].model
            water.SetLilies(v.F.Season,(v.F.Date-1+(float)v.F.Minutes/1440)/v.F.Options.Length,colour,v.SnowCover);  // ↳ Ruft water.SetLilies auf
            water.SurfaceWeather(waterDetail,weather.Rain,colour);  // ↳ Ruft water.SurfaceWeather auf
            water.ShowPool(pool,clock,Eye.Position.DistanceTo(water.Position),  // ↳ Ruft water.ShowPool auf
                v.Player.Work>0&&v.Player.Jobs.FirstOrDefault()?.Id==pool.Id);  // ↳ Übergibt v.Player.Work>0&&v.Player.Jobs…
        }  // ↳ Ende von Schleife über v.Waters.Pools
        if(!paused)foreach(int id in running)rotors[id].RotateObjectLocal(Vector3.Back,dt*(v.Cold(id)!.Mode==2?9:5));  // ↳ Führt den Zweig aus, wenn !paused
        foreach(var f in v.S.Flocks){  // ↳ Verarbeitet jedes f aus v.S.Flocks
            var birds=view[f.Id].model.GetNode<BirdView>("Flock");  // ↳ Initialisiert birds mit view[f.Id].model.GetNode<BirdView>("Flock"…
            bool damp=v.F.Weather is "rain" or "snow";  // ↳ Initialisiert damp mit v.F.Weather is "rain" or "snow"
            birds.Air=Mood;  // ↳ Wetterlage des letzten Bilds für Plustern, Hitze und Sandbad (HenHabits.cs)
            birds.People.Clear();foreach(var p in Bystanders)birds.People.Add(birds.ToLocal(p.GlobalPosition));  // ↳ Sichtbare Menschen in der Lage der Hühner, damit sie hinsehen und aufmerken
            birds.Display(f,paused?0:dt*(damp?.68f:1),colour<.23f,damp);  // ↳ Ruft birds.Display auf
            birds.Brush(windMap);  // ↳ Ruft birds.Brush mit windMap auf
        }  // ↳ Ende von Schleife über v.S.Flocks
        bool lit=colour<.5f;  // ↳ Initialisiert lit mit colour<.5f
        if (lit!=lastLit || lastSwitch!=v.S.Lights || lightsDirty){  // ↳ Führt den Zweig aus, wenn lit!=lastLit || lastSwitch!=v.S.Lights…
            foreach(var (light,publicLamp,id) in streetLights) light.Visible=lit&&(publicLamp||v.S.Lights&&v.Connected(id));  // ↳ Setzt Display fort
            lastLit=lit;lastSwitch=v.S.Lights;lightsDirty=false;  // ↳ Setzt lastLit auf lit
        }  // ↳ Ende von Bedingung lit!=lastLit || lastSwitch!=v.S…
        HomeCutaway(v);  // ↳ Dach des Eigenheims abheben, solange die Hofperson drinnen steht (BP-021.28).
        var pouring=Pouring(v);  // ↳ Initialisiert pouring mit Pouring(v)
        Gather(v);  // ↳ Sichtbare Figuren und Wetterlage für Blicke und Gesten sammeln (BodyLanguage.cs)
        foreach(var a in v.S.People){  // ↳ Verarbeitet jedes a aus v.S.People
            var person=people[a.Id];  // ↳ Initialisiert person mit people[a.Id]
            person.Visible=(a!=v.Helper||v.HelperPresent)&&(a!=v.Player||!v.Sleeping&&!v.Roaming&&(a.Action is not ("shower" or "bathe")||Person.Stairway(v,a) is {Moving:true}))&&!v.Indoors(a);if(!person.Visible)continue;  // ↳ Mira nur im Dienst, die Hofperson nicht im Schlaf, nicht auf dem Streifzug im Umland (BP-093.01) und nicht unter der Dusche oder in der Wanne (BP-021.41), niemand im Haus.
            person.Place(this,person.BesideSmallBed(v,a,person.WorkPosition(v,a),Eye.GlobalPosition,paused?0:dt,Ego&&a==v.Player));  // ↳ Ort aus dem Kern, ohne Auftrag auf einem kleinen Beet am Rand. Die Ego-Ansicht bleibt an der Zelle (BP-136.07).
            var companion=v.Companion(a);  // ↳ Initialisiert companion mit v.Companion(a)
            // A household in the garden centre looks at its rack, at the till or at the customer ahead.
            var guest=a.Id>=2?v.GuestOf(a.Id):null;  // ↳ Initialisiert guest mit je nach a.Id>=2 entweder v.GuestOf(a.Id) oder null
            int place=v.TillPlace(a.Id);  // ↳ Initialisiert place mit v.TillPlace(a.Id)
            Vector3 direction=Vector3.Zero;  // ↳ Initialisiert direction mit Vector3.Zero
            if(person.OnStairs)direction=person.StairHeading;  // ↳ Auf der Treppe in Gehrichtung (BP-021.31).
            else if(a.Next is Cell next)direction=Grid(next)-person.Position;  // ↳ Setzt direction auf Grid(next)-person.Position, falls a.Next is Cell next
            else if(place==0&&a.Jobs.Count==0&&a.At==v.TillSpot(0))direction=Grid(v.Hall.Counter)-Grid(v.Hall.Checkout);  // ↳ Sonst gilt die Bedingung place==0&&a.Jobs.Count==0&&a.At==v…
            else if(place>0&&a.At==v.TillSpot(place))direction=Grid(v.TillSpot(place-1))-person.Position;  // ↳ Sonst gilt die Bedingung place>0&&a.At==v.TillSpot(place)
            else if(guest is {Stop:>0,Leaving:false}&&a.Jobs.Count==0&&v.Hall.Bay(guest.Wanted[guest.Stop-1]) is {} rack&&rack.Access==a.At)  // ↳ Sonst gilt die Bedingung guest is {Stop:>0,Leaving:false}&&a.Jobs…
                direction=Grid(rack.Shelf)-person.Position;  // ↳ Setzt direction auf Grid(rack.Shelf)-person.Position
            else if(a.Jobs.FirstOrDefault()?.Tool is "sift" or "blend")direction=Locate(v.Home)+new Vector3(-2.19f,0,2.156f)-person.Position;  // ↳ Sonst gilt die Bedingung a.Jobs.FirstOrDefault()?.Tool is "sift" or…
            else if(a.Jobs.FirstOrDefault() is {Tool:"take_pack" or "give_back"} pick)direction=Grid(v.Hall.Bay(pick.K).Shelf)-person.Position;  // ↳ Sonst gilt die Bedingung a.Jobs.FirstOrDefault() is…
            else if(a.Jobs.FirstOrDefault()?.Tool=="collect_goods"&&v.PendingPurchase is {InHall:true})direction=Grid(v.Hall.World(43,9))-person.Position;  // ↳ Sonst gilt die Bedingung a.Jobs.FirstOrDefault()?.Tool=…
            else if(a.Jobs.FirstOrDefault()?.Tool=="hoe")direction=new(1,0,1);  // ↳ Sonst gilt die Bedingung a.Jobs.FirstOrDefault()?.Tool=="hoe"
            else if(a.Jobs.FirstOrDefault()?.Tool=="plant")direction=Vector3.Forward;  // ↳ Sonst gilt die Bedingung a.Jobs.FirstOrDefault()?.Tool=="plant"
            else if(a.Work>0&&a.Jobs is [{Tool:"aisle"} walk]&&v.By(walk.Id) is {} glass){  // ↳ An der Tür zuerst zum Antritt drehen. Im Gang entlang der Mittelachse gehen.
                var front=Vector3.Back.Rotated(Vector3.Up,Mathf.DegToRad(-glass.Degrees));  // ↳ Derselbe Drehwinkel wie am Gebäude.
                bool back=Valley.AisleDistance(glass,walk.Units)<a.Work;  // ↳ Bei einem rückwärtigen Ziel zur Tür schauen.
                direction=a.Work<Valley.AisleApproach(glass)?Locate(glass)+front*(float)Valley.GlassLanding-Grid(glass.Door):-front;  // ↳ Zuerst vor der Tür ausrichten.
                if(back)direction=-direction;  // ↳ Auf dem Rückweg bleibt die Blickrichtung nach draußen erhalten.
            }  // ↳ Am Haltepunkt findet keine künstliche Schrittdrehung statt.
            else if(person.Fixture is {} tap)direction=tap-person.Position;  // ↳ Sonst gilt die Bedingung person.Fixture is {} tap
            else if(a==v.Player&&a.Jobs.Count>0&&a.Jobs[0] is {Tool:"sit"} pause&&v.By(pause.Id) is {} table&&v.OccupiedChair(table) is (1 or 2) and var seatNumber)  // ↳ Auch beim Übergang in die Pause zählt der tatsächliche Aufenthaltsort.
                direction=Locate(v.FurnitureLocation(table,seatNumber))-person.Position;  // ↳ Ein entfernter Tisch zieht den Blick nicht vom freien Sitz ab.
            else if(a.Next==null&&a.Jobs.FirstOrDefault() is {Piece:>0,Tool:not ("dine" or "rest")} use&&v.OwnHouse is {House:{} plan} own&&use.Id==own.Id&&plan.Item(use.Piece) is {} piece)  // ↳ Im Eigenheim blickt die Figur auf das benutzte Stück, nicht auf die Hausmitte (BP-021.41).
                direction=new Vector3(piece.X+piece.Wide*.5f,0,piece.Z+piece.Deep*.5f)-(person.Position with{Y=0});  // ↳ Mitte der Standfläche, etwa Herd, Spüle oder Waschmaschine.
            else if(a.Jobs.Count>0&&v.By(a.Jobs[0].Id) is {} b)direction=Locate(b)-person.Position;  // ↳ Sonst gilt die Bedingung a.Jobs.Count>0&&v.By(a.Jobs[0].Id) is {} b
            else if(companion!=null)direction=Locate(companion)-Locate(a);  // ↳ Sonst gilt die Bedingung companion!=null
            else if(Ego&&a==v.Player&&a.Jobs.Count==0)direction=EgoFacing;  // ↳ In der Ego-Ansicht dreht sich die stehende Figur mit dem Blick, Hände bleiben vor dem Auge (BP-100.05).
            else if(person.BedHeading.LengthSquared()>1e-8f)direction=person.BedHeading;  // ↳ Beim Schritt vom kleinen Beet blickt die Figur in Schrittrichtung (BP-136.07).
            else if(person.BedLook.LengthSquared()>.04f)direction=person.BedLook;  // ↳ Am Rand des kleinen Beets schaut die Figur auf seine Mitte (BP-136.07).
            person.Prepare(v,a,direction,dt,paused);  // ↳ Ruft person.Prepare auf
            string pose=companion!=null?"greet":a.Action switch {  // ↳ Initialisiert pose mit je nach companion!=null entweder "greet" oder a.Action switch {…
                "aisle" when a.Jobs[0] is {} visit&&v.By(visit.Id) is {} house=>Math.Abs(a.Work-Valley.AisleDistance(house,visit.Units))>1e-6?"walk":"idle",  // ↳ Der Wegzähler treibt die Schritte an. Am gewählten Punkt ruhen die Füße.
                "draw_well" or "draw_tank" or "purify"=>"fill","empty_can"=>"water",  // ↳ Für "draw_well" or "draw_tank"… gilt "fill"
                "take_pack"=>"load","give_back"=>"deliver","mount" or "unbolt"=>"build",  // ↳ Für "take_pack" gilt "load"
                "collect_goods"=>"load","receive_goods"=>"deliver","switch_site"=>"hen_feed",  // ↳ Für "collect_goods" gilt "load"
                "blend"=>"cook","sift"=>"hen_feed","packrun"=>"load","handout"=>"sell","unload" or "recall"=>"deliver",  // ↳ Für "blend" gilt "cook"
                "save_seed" or "cross"=>"weed","roots"=>"water","fish_filter"=>"plant","fish_feed"=>"hen_feed","fish_clean"=>"hoe",  // ↳ Für "save_seed" or "cross" gilt "weed"
                "fish_stock" or "fish_give"=>"fish_pail","fish_probe"=>"water_sample","fish_skim"=>"hoe",  // ↳ Für "fish_stock" or… gilt "fish_pail". Messen hält das Thermometer wie eine Wasserprobe, der Kescher zieht wie die Hacke.
                "meal" when a.Jobs[0].Piece>0=>"cook","dine" or "read"=>"sit","laundry"=>"load","shower" or "bathe"=>"idle",_=>a.Action  // ↳ Im Eigenheim: am Herd rühren, am Tisch und im Sessel sitzen, die Maschine beladen (BP-021.41).
            };  // ↳ Ende von Schleife über v.S.People
            var job=a.Jobs.FirstOrDefault();  // ↳ Initialisiert job mit den ersten Treffer oder den Standardwert aus a.Jobs
            bool mine=a==v.Player;  // ↳ Initialisiert mine mit a==v.Player
            var incoming=mine?v.InBasket:null;  // ↳ Initialisiert incoming mit je nach mine entweder v.InBasket oder null
            var order=v.PendingPurchase;  // ↳ Initialisiert order mit v.PendingPurchase
            bool carrying=order is {OnBoard:>0}&&order.Carrier==a.Id;  // ↳ Initialisiert carrying mit order is {OnBoard:>0}&&order.Carrier==a.Id
            if(pose=="idle"&&person.BedHeading.LengthSquared()>1e-8f)pose="walk";  // ↳ Den Schritt an den Rand des kleinen Beets geht die Figur, mit Last trägt sie (BP-136.07).
            if(person.OnStairs)pose="walk";  // ↳ Hinauf und hinab geht die Figur, erst oben am Stück beginnt die Tätigkeit (BP-021.31).
            if(carrying&&pose=="walk")pose="carry";  // ↳ Setzt pose auf "carry", falls carrying&&pose=="walk"
            if(carrying&&pose=="idle")pose="holding";  // ↳ Setzt pose auf "holding", falls carrying&&pose=="idle"
            if(pose=="return")pose="deliver";  // ↳ Setzt pose auf "deliver", falls pose=="return"
            if(pose is "walk" or "idle"&&v.CarriesFlour(a))pose=pose=="walk"?"carry":"holding";  // ↳ Jonas trägt auf der Mehlrunde einen Korb, unterwegs und bei der Übergabe (BP-058.18).
            bool gathering=mine&&job?.Tool=="harvest";  // ↳ Initialisiert gathering mit mine&&job?.Tool=="harvest"
            if(incoming!=null||gathering){  // ↳ Führt den Zweig aus, wenn incoming!=null||gathering
                if(pose=="walk")pose="carry";  // ↳ Setzt pose auf "carry", falls pose=="walk"
                if(pose=="idle")pose="holding";  // ↳ Setzt pose auf "holding", falls pose=="idle"
            }  // ↳ Ende von Bedingung incoming!=null||gathering
            if(pose=="idle"&&job?.Tool is "sell" or "deliver" or "return" or "handout" or "recall" or "unload")pose="holding";  // ↳ Setzt pose auf "holding", falls pose=="idle"&&job?.Tool is "sell" or…
            bool basket=guest is {Basket.Count:>0};  // ↳ Initialisiert basket mit guest is {Basket.Count:>0}
            if(a.Shopping!=null||basket)pose=a.Next==null?"holding":"carry";  // ↳ Setzt pose auf je nach a.Next==null entweder "holding" oder "carry", falls a.Shopping!=null||basket
            bool loaded=pose is "carry" or "load" or "sell" or "deliver" or "holding";  // ↳ Initialisiert loaded mit pose is "carry" or "load" or "sell" or…
            bool pushing=mine&&v.HasBarrow&&v.WheelHolder==null&&(loaded||gathering);  // ↳ Initialisiert pushing mit mine&&v.HasBarrow&&v.WheelHolder==null&&…
            person.gatherAtBed=gathering&&pose=="harvest";  // ↳ Setzt person.gatherAtBed auf gathering&&pose=="harvest"
            person.Barrow(pushing,v.Map);  // ↳ Ruft person.Barrow auf
            if(a.Shopping is {} purchase)  // ↳ Ruft person.Cargo auf, falls a.Shopping is {} purchase
                person.Cargo(purchase.K,purchase.Units,purchase.Units>6);  // ↳ Ruft person.Cargo auf
            else if(basket)person.MarketBasket(guest!.Basket);  // ↳ Sonst gilt die Bedingung basket
            else if(carrying)person.Packages(order!,v.F.Up["bag"]>0||pushing);  // ↳ Sonst gilt die Bedingung carrying
            else if(job?.Tool=="collect_goods")person.Cargo("empty",0,v.F.Up["bag"]>0||pushing);  // ↳ Sonst gilt die Bedingung job?.Tool=="collect_goods"
            else if(gathering||incoming!=null)  // ↳ Sonst gilt die Bedingung gathering||incoming!=null
                person.HarvestCargo(v);  // ↳ Ruft person.HarvestCargo mit v auf
            else if(loaded&&job!=null)  // ↳ Sonst gilt die Bedingung loaded&&job!=null
                person.Cargo(job.K,job.Units,v.F.Up["bag"]>0||pushing);  // ↳ Ruft person.Cargo auf
            if(mine&&v.HasBarrow){  // ↳ Führt den Zweig aus, wenn mine&&v.HasBarrow
                if(parked==null){  // ↳ Führt den Zweig aus, wenn parked==null
                    parked=Person.ParkedBarrow();AddChild(parked);  // ↳ Setzt parked auf Person.ParkedBarrow()
                    parked.Position=OnGround(Locate(v.Home)+new Vector3(-1.65f,.015f,2.38f));  // ↳ Setzt parked.Position auf OnGround(Locate(v.Home)+new Vector3(-1.65f…
                    parked.Rotation=new(0,Mathf.Pi/2,0);  // ↳ Setzt parked.Rotation auf eine neue Instanz mit (0,Mathf.Pi/2,0)
                }  // ↳ Ende von Bedingung parked==null
                parked.Visible=!pushing&&incoming==null&&v.WheelHolder==null;  // ↳ Setzt parked.Visible auf !pushing&&incoming==null&&v.WheelHolder=…
            }  // ↳ Ende von Bedingung mine&&v.HasBarrow
            bool digging=pose=="earth";  // ↳ Initialisiert digging mit pose=="earth"
            if(digging)pose="hoe";  // ↳ Setzt pose auf "hoe", falls digging
            double d=job==null?0:digging?Valley.Duration(pose):Valley.Length(job);  // ↳ Initialisiert d mit je nach job==null entweder 0 oder digging?Valley…
            person.Dose=job==null?0:job.Tool=="empty_can"?v.S.Water.Can:job.Tool=="hen_water"&&v.S.Flocks.Find(f=>f.Id==job.Id) is {} pen?Math.Min(v.S.Water.Can,pen.Need-pen.Water):Math.Min(v.S.Water.Can,v.WaterRequired(job));  // ↳ Setzt person.Dose auf je nach job==null entweder 0 oder job.Tool=…
            bool carryCan=pose is "walk" or "idle"&&job?.Tool is "fill" or "draw_well" or "draw_tank" or "purify"  // ↳ Initialisiert carryCan mit pose is "walk" or "idle"&&job?.Tool is…
                or "store" or "empty_can" or "water" or "roots" or "hen_water";  // ↳ Ergänzt den Wert für carryCan
            if(carryCan)pose=pose=="walk"?"carry_can":"hold_can";  // ↳ Setzt pose auf je nach pose=="walk" entweder "carry_can" oder "hold_can", falls carryCan
            person.WaterMotion(v,job,carryCan);  // ↳ Ruft person.WaterMotion auf
            person.Pose(clock,(float)a.Metres+person.StairMetres,pose,d>0?(float)(digging?a.Work/d%1:a.Work/d):0,gathering?v.F.Find(job!.Id)?.Crop??"":job?.K??"");  // ↳ Schritte nach Weg und Treppe, Haltung nach Fortschritt.
            person.PressGrass(windMap);  // ↳ Erst nach Ausweichdrehung, Beladung und Absenken den Reifenkontakt setzen
            if(mine&&!paused&&dt>0)  // ↳ Ruft person.LeaveTracks auf, falls mine&&!paused&&dt>0
                person.LeaveTracks(windMap,clock,v.S.Water.OpenGround>35||v.SnowCover>.13f);  // ↳ Ruft person.LeaveTracks auf
            if(mine&&pouring==null)ShowPour(person,a.Action=="water"&&job is {Tool:"water"}?job.Id:0);  // ↳ Ruft ShowPour auf, falls mine&&pouring==null
        }  // ↳ Ende von Schleife über v.S.People
        ShowCrew(v,dt,paused,pouring);  // ↳ Ruft ShowCrew auf
        GardenHardware(v,dt,paused);  // ↳ Ruft GardenHardware auf
        land.FlexTwigs(v,windMap,clock);  // ↳ Erst nach den Spuren von Menschen, Tieren und Rädern die Zweige bewegen
        windMap.End();  // ↳ Ruft windMap.End auf
    }  // ↳ Ende von Display
}  // ↳ Ende von WorldView
