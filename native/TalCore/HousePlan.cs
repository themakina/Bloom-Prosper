using System.Text.Json.Serialization;  // ↳ Steuert, welche Teile des Grundrisses im Spielstand stehen.
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Eigenheim nach eigenem Grundriss (BP-021.25, 021.26, 021.27): Stufe 1 des Hausbaus, Plan in ROADMAP.md unter „Zuhause ausbauen“.
// Wände liegen auf den Kanten des Meterrasters. Ein Wandstück ist genau einen Meter lang und trennt zwei Zellen.
// Räume entstehen von selbst, sobald Wände eine Fläche ganz umschließen. Gespeichert werden nur die Eingaben des Spielers:
// Wandstücke, Türen, Fenster und abweichende Beläge. Räume, Grundfläche, Haustür und Kosten folgen beim Laden daraus.

/// <summary>Ein Wandstück von einem Meter zwischen zwei Rasterecken.</summary>
public readonly record struct WallKey(int X,int Z,bool AlongX)  // ↳ Ecke (X,Z) ist der westliche oder nördliche Anfang des Stücks.
{  // ↳ Beginn von WallKey
    // AlongX: von Ecke (X,Z) nach (X+1,Z), trennt die Zelle (X,Z−1) im Norden von (X,Z) im Süden.
    // Sonst: von Ecke (X,Z) nach (X,Z+1), trennt die Zelle (X−1,Z) im Westen von (X,Z) im Osten.
    public Cell Front=>new(X,Z);  // ↳ Zelle im Süden oder Osten, auf der Vorderseite des Stücks.
    public Cell Back=>AlongX?new(X,Z-1):new(X-1,Z);  // ↳ Zelle im Norden oder Westen, auf der Rückseite des Stücks.
    public (int X,int Z) Start=>(X,Z);  // ↳ Westliche oder nördliche Ecke.
    public (int X,int Z) End=>AlongX?(X+1,Z):(X,Z+1);  // ↳ Östliche oder südliche Ecke.
    public string Code=>$"{X},{Z},{(AlongX?'x':'z')}";  // ↳ Kurzform im Spielstand, etwa „3,-4,x“.
    internal bool Inside=>X>=-Cell.Half&&Z>=-Cell.Half&&(AlongX?X<Cell.Half&&Z<=Cell.Half:X<=Cell.Half&&Z<Cell.Half);  // ↳ Beide Ecken liegen auf dem Hofraster.
    public static WallKey Between(Cell a,Cell b)=>b.X==a.X+1?new(b.X,a.Z,false):b.X==a.X-1?new(a.X,a.Z,false):b.Z==a.Z+1?new(a.X,b.Z,true):new(a.X,a.Z,true);  // ↳ Wandstück zwischen zwei Nachbarzellen.
    public static bool TryParse(string? text,out WallKey key){  // ↳ Liest die Kurzform aus dem Spielstand.
        key=default;  // ↳ Ungültige Angaben ergeben kein Wandstück.
        var parts=text?.Split(',');  // ↳ X, Z und Richtung.
        if(parts is not [var x,var z,"x" or "z"])return false;  // ↳ Genau drei Teile mit bekannter Richtung.
        if(!int.TryParse(x,System.Globalization.NumberStyles.AllowLeadingSign,System.Globalization.CultureInfo.InvariantCulture,out int px)||  // ↳ Ganze Meter ohne Ländereinstellung.
           !int.TryParse(z,System.Globalization.NumberStyles.AllowLeadingSign,System.Globalization.CultureInfo.InvariantCulture,out int pz))return false;  // ↳ Auch negative Lagen westlich und nördlich der Mitte.
        key=new(px,pz,parts[2]=="x");  // ↳ Übernimmt Lage und Richtung.
        return key.Code==text;  // ↳ Nur die kanonische Schreibweise ist gültig, etwa ohne führende Nullen.
    }  // ↳ Ende von TryParse
}  // ↳ Ende von WallKey

/// <summary>Eine Seite eines Wandstücks. Front zeigt nach Süden oder Osten.</summary>
public readonly record struct WallSide(WallKey Wall,bool Front)  // ↳ Jede Wand hat zwei getrennt gestaltbare Seiten (BP-021.25).
{  // ↳ Beginn von WallSide
    public Cell Facing=>Front?Wall.Front:Wall.Back;  // ↳ Zelle, in die diese Seite blickt.
    public string Code=>Wall.Code+(Front?"+":"-");  // ↳ Kurzform im Spielstand, etwa „3,-4,x+“.
    public static bool TryParse(string? text,out WallSide side){  // ↳ Liest die Kurzform einer Wandseite.
        side=default;  // ↳ Ungültige Angaben ergeben keine Seite.
        if(text is not {Length:>1}||text[^1] is not ('+' or '-')||!WallKey.TryParse(text[..^1],out var wall))return false;  // ↳ Wandstück mit Seitenzeichen.
        side=new(wall,text[^1]=='+');  // ↳ Plus steht für die Vorderseite.
        return true;  // ↳ Gültige Seite.
    }  // ↳ Ende von TryParse
}  // ↳ Ende von WallSide

public enum HouseOpening{None,Door,Window}  // ↳ Eine Öffnung füllt ein ganzes Wandstück von einem Meter.

/// <summary>Ein Farbton innerhalb einer Belagart, als Grundton ohne Licht und Schatten.</summary>
public sealed record HouseShade(string Id,string Name,int Rgb);  // ↳ Kennung, Anzeigename und Farbwert 0xRRGGBB.

/// <summary>Eine Belagart wie Tapete oder Holzdielen mit einem Preis je Quadratmeter für alle ihre Farbtöne.</summary>
public sealed record HouseRange(string Id,string Name,decimal Price,HouseShade[] Shades);  // ↳ Der Farbton ändert den Preis nicht.

/// <summary>Ein Belag aus dem Hausbaukatalog: Art und Farbton mit Preis je Quadratmeter.</summary>
public sealed record HouseMaterial(string Id,string Name,decimal Price,string Range,string Shade,int Rgb);  // ↳ Böden und Wandbeläge je m², Dächer je m² Grundfläche.

/// <summary>Preise und Grenzen des Hausbaus. Abriss kostet nichts und bringt nichts zurück.</summary>
public static class HouseCatalog  // ↳ Ein Katalog für Vorschau, Abrechnung, Proben und Darstellung.
{  // ↳ Beginn von HouseCatalog
    // Zwölf Wohnfarben für Farbputz, Tapete und Linoleum. Weitere Arten haben eigene, zum Stoff passende Töne.
    static readonly HouseShade[] Palette=[new("weiss","Weiß",0xf1ede4),new("creme","Creme",0xf2e5c4),new("sand","Sand",0xe6d6b4),new("ocker","Ocker",0xd6a45e),  // ↳ Helle und warme Töne.
        new("terrakotta","Terrakotta",0xc98466),new("altrosa","Altrosa",0xdcaea4),new("salbei","Salbei",0xaab79c),new("moos","Moosgrün",0x8c9a6a),  // ↳ Erdige Töne und Grün.
        new("taubenblau","Taubenblau",0x9db0c0),new("rauchblau","Rauchblau",0x6f8296),new("steingrau","Steingrau",0xaba69d),new("anthrazit","Anthrazit",0x5a5856)];  // ↳ Blau und Grau.
    static HouseShade[] From(params string[] ids)=>ids.Select(id=>Array.Find(Palette,s=>s.Id==id)!).ToArray();  // ↳ Auswahl aus den Wohnfarben in fester Reihenfolge.

    public static readonly HouseRange[] FloorRanges=[  // ↳ Fünf Bodenarten mit 29 Farbtönen.
        new("dielen","Holzdielen",5m,[new("eiche","Eiche",0xb48a62),new("hell","Eiche hell",0xd0ae84),new("kiefer","Kiefer",0xd8ad74),new("kirsche","Kirsche",0xa2603f),  // ↳ Holz in Naturtönen.
            new("nuss","Nussbaum",0x6f4b33),new("weiss","Weiß geölt",0xe6dccb),new("grau","Grau gebeizt",0x9c968c)]),  // ↳ Dunkles, geöltes und gebeiztes Holz.
        new("fliesen","Fliesen",7m,[new("sandstein","Sandstein",0xd9d2c4),new("weiss","Weiß",0xece9e2),new("terrakotta","Terrakotta",0xc98466),  // ↳ Steinzeug in hellen und warmen Tönen.
            new("salbei","Salbei",0xaab79c),new("taubenblau","Taubenblau",0x9db0c0),new("schiefer","Schiefergrau",0x777b80)]),  // ↳ Farbige und dunkle Fliesen.
        new("linoleum","Linoleum",4.5m,From("creme","ocker","terrakotta","salbei","taubenblau","anthrazit")),  // ↳ Glatter Boden in sechs Wohnfarben.
        new("teppich","Teppich",4m,[new("weinrot","Weinrot",0x7a3a40),new("moos","Moosgrün",0x7b8a5c),new("taubenblau","Taubenblau",0x7f93a6),new("beige","Beige",0xcbb89a),  // ↳ Satte und helle Teppiche.
            new("grau","Grau",0x9a9792),new("senf","Senf",0xc4a04a),new("altrosa","Altrosa",0xc79a92)]),  // ↳ Weitere Teppichfarben.
        new("estrich","Estrich",3m,[new("grau","Grau",0xb8b3a9),new("sand","Sand",0xcdbfa3),new("anthrazit","Anthrazit",0x6a6865)])];  // ↳ Günstiger Boden für Werkraum und Keller.
    public static readonly HouseRange[] CoveringRanges=[  // ↳ Acht Wandarten mit 49 Farbtönen für innen und außen.
        new("grundputz","Grundputz",0m,[new("kalkweiss","Kalkweiß",0xefeae0),new("sand","Sand",0xe3d7bf)]),  // ↳ Die beiden Grundputze sind im Wandpreis enthalten.
        new("farbputz","Farbputz",1.5m,Palette),  // ↳ Putz in allen zwölf Wohnfarben.
        new("tapete","Tapete",2m,Palette),  // ↳ Tapete in allen zwölf Wohnfarben.
        new("paneel","Holzpaneel",3.5m,[new("natur","Natur",0xa77b52),new("honig","Honig",0xc39a62),new("nuss","Nussbaum",0x6f4b33),new("weiss","Weiß",0xece6da),  // ↳ Holz natur und lackiert.
            new("salbei","Salbei",0xaab79c),new("taubenblau","Taubenblau",0x9db0c0),new("grau","Grau",0xa19c94)]),  // ↳ Farbig lackierte Paneele.
        new("kacheln","Wandfliesen",4m,[new("weiss","Weiß",0xe4e2dc),new("creme","Creme",0xefe3c6),new("salbei","Salbei",0xaab79c),  // ↳ Fliesen für Küche und Bad.
            new("taubenblau","Taubenblau",0x9db0c0),new("ocker","Ocker",0xd6a45e),new("anthrazit","Anthrazit",0x6a6865)]),  // ↳ Farbige und dunkle Wandfliesen.
        new("klinker","Klinker",4.5m,[new("rot","Rot",0xf4e4d6),new("braun","Braun",0xc8a48c),new("dunkel","Dunkelbraun",0x8e7466)]),  // ↳ Klinker vor allem außen.
        new("schalung","Holzschalung",3m,[new("natur","Natur",0xf2e6d8),new("schwedenrot","Schwedenrot",0xd0675a),new("taubenblau","Taubenblau",0xa9bccc),  // ↳ Holz außen, natur und gestrichen.
            new("grau","Grau",0xc9c6c0),new("anthrazit","Anthrazit",0x77736e)]),  // ↳ Helle und dunkle Schalung.
        new("schiefer","Schieferbehang",7m,[new("blaugrau","Blaugrau",0x5c6670),new("grau","Grau",0x6a6a6a)])];  // ↳ Wetterseite in dunklem Schiefer wie auf dem Dach.
    public static readonly HouseRange[] RoofRanges=[  // ↳ Drei Dacharten mit sieben Farbtönen.
        new("ziegel","Tondachziegel",6m,[new("naturrot","Naturrot",0xa9553a),new("braun","Braun",0x7a4a35),new("dunkel","Dunkelbraun",0x4a4746)]),  // ↳ Ziegel in drei Brennfarben.
        new("schiefer","Schiefer",8m,[new("grau","Grau",0x54585c),new("blaugrau","Blaugrau",0x4f5866)]),  // ↳ Naturschiefer.
        new("schindel","Holzschindeln",7m,[new("laerche","Lärche",0x8c6a46),new("vergraut","Vergraut",0x6e6a64)])];  // ↳ Holzschindeln frisch und vergraut.
    static HouseMaterial[] Flat(HouseRange[] ranges)=>ranges.SelectMany(r=>r.Shades.Select(s=>new HouseMaterial(r.Id+"."+s.Id,r.Name+" "+s.Name,r.Price,r.Id,s.Id,s.Rgb))).ToArray();  // ↳ Jede Kombination aus Art und Farbton ist ein Belag mit eigener Kennung.
    public static readonly HouseMaterial[] Floors=Flat(FloorRanges),Coverings=Flat(CoveringRanges),Roofs=Flat(RoofRanges);  // ↳ Flache Listen für Abrechnung, Spielstand und Darstellung.
    public const string Floor="dielen.eiche",Inner="grundputz.kalkweiss",Outer="grundputz.sand",Roof="ziegel.naturrot";  // ↳ Vorgaben für neue Räume, Innenseiten, Fassade und Dach.
    public const decimal WallPrice=12m,DoorPrice=28m,WindowPrice=22m;  // ↳ Je Meter Wand mit Grundputz auf beiden Seiten, je Tür und je Fenster.
    public const decimal SideArea=2.6m,DoorArea=1.8m,WindowArea=1m;  // ↳ Fläche einer Wandseite von einem Meter bei 2,60 m Höhe und die Öffnungen darin.
    public const int MaxWalls=640,MaxCells=400,MaxSpan=24;  // ↳ Höchstens 24 × 24 m und 400 m² Wohnfläche.
    public static HouseMaterial? Find(HouseMaterial[] list,string? id)=>Array.Find(list,m=>m.Id==id);  // ↳ Unbekannte Kennungen ergeben null.
    public static string Name(HouseMaterial[] list,string id)=>Find(list,id)?.Name??id;  // ↳ Anzeigename eines Belags.
    public static int RangeIndex(HouseRange[] ranges,string id)=>Math.Max(0,Array.FindIndex(ranges,r=>id.StartsWith(r.Id+".",StringComparison.Ordinal)));  // ↳ Art eines Belags für die Auswahl, Unbekanntes zeigt die erste Art.
    public static int ShadeIndex(HouseRange range,string id)=>Math.Max(0,Array.FindIndex(range.Shades,s=>range.Id+"."+s.Id==id));  // ↳ Farbton innerhalb der gewählten Art.
    public static string Switch(HouseRange range,string id)=>range.Id+"."+(Array.Find(range.Shades,s=>id.EndsWith("."+s.Id,StringComparison.Ordinal))??range.Shades[0]).Id;  // ↳ Beim Wechsel der Art bleibt ein gleichnamiger Farbton erhalten, sonst gilt der erste.
}  // ↳ Ende von HouseCatalog

/// <summary>Kosten eines Entwurfs gegenüber dem gebauten Stand. Nur Geändertes kostet (BP-021.27).</summary>
public sealed record HouseBill(int Walls,int Removed,int Doors,int Windows,int FloorArea,decimal FloorCost,decimal CoverArea,decimal CoverCost,int RoofArea,decimal RoofCost)  // ↳ Mengen und Beträge je Posten.
{  // ↳ Beginn von HouseBill
    public decimal WallCost=>Walls*HouseCatalog.WallPrice;  // ↳ Neue Wandmeter mit Grundputz.
    public decimal OpeningCost=>Doors*HouseCatalog.DoorPrice+Windows*HouseCatalog.WindowPrice;  // ↳ Neue oder getauschte Türen und Fenster.
    public decimal Total=>WallCost+OpeningCost+FloorCost+CoverCost+RoofCost;  // ↳ Gesamtbetrag des Umbaus.
    public bool Changes=>Walls+Removed+Doors+Windows+FloorArea+RoofArea>0||CoverArea>0;  // ↳ Ob der Entwurf überhaupt etwas ändert.
}  // ↳ Ende von HouseBill

/// <summary>Grundriss eines Eigenheims. Unveränderlich: jede Bearbeitung liefert einen neuen Entwurf, das trägt Rücknahme und Wiederholung.</summary>
public sealed class HousePlan  // ↳ Gemeinsame Quelle für Kern, Proben, Vorschau und 3D-Modell.
{  // ↳ Beginn von HousePlan
    [JsonInclude] public string[] Walls {get;private init;}  // ↳ Wandstücke in kanonischer Reihenfolge.
    [JsonInclude,JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string[]? Doors {get;private init;}  // ↳ Wandstücke mit Tür.
    [JsonInclude,JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string[]? Windows {get;private init;}  // ↳ Wandstücke mit Fenster.
    [JsonInclude,JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Dictionary<string,string>? Floors {get;private init;}  // ↳ Abweichende Böden je Zelle „x,z“.
    [JsonInclude,JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Dictionary<string,string>? Sides {get;private init;}  // ↳ Abweichende Beläge je Wandseite.
    [JsonInclude,JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? Roof {get;private init;}  // ↳ Abweichende Dachdeckung.

    readonly HashSet<WallKey> wallSet=[];  // ↳ Schneller Zugriff auf die Wandstücke.
    readonly Dictionary<WallKey,HouseOpening> openings=[];  // ↳ Türen und Fenster je Wandstück.
    readonly Dictionary<Cell,int> roomOf=[];  // ↳ Raumnummer jeder umschlossenen Zelle.
    readonly List<Cell[]> rooms=[];  // ↳ Zellen je Raum in Lesereihenfolge.
    readonly Dictionary<Cell,string> floorAt=[];  // ↳ Abweichende Böden, auch für gerade nicht umschlossene Zellen eines Entwurfs.
    readonly Dictionary<WallSide,string> sideAt=[];  // ↳ Abweichende Wandbeläge.
    [JsonIgnore] public IReadOnlyCollection<WallKey> WallKeys=>wallSet;  // ↳ Alle Wandstücke für Darstellung und Wegnetz.
    [JsonIgnore] public IReadOnlyDictionary<WallKey,HouseOpening> Openings=>openings;  // ↳ Alle Türen und Fenster.
    [JsonIgnore] public IReadOnlyList<Cell> Cells {get;}=[];  // ↳ Wohnfläche in Lesereihenfolge von Nord nach Süd.
    [JsonIgnore] public int RoomCount=>rooms.Count;  // ↳ Zahl der geschlossenen Räume.
    [JsonIgnore] public Cell Anchor {get;}  // ↳ Nordwestliche Ecke der Wohnfläche, gleich Site.At.
    [JsonIgnore] public int Width {get;}  // ↳ Ausdehnung von West nach Ost in Metern.
    [JsonIgnore] public int Depth {get;}  // ↳ Ausdehnung von Nord nach Süd in Metern.
    [JsonIgnore] public string Problem {get;}=""; // ↳ Grund, warum der Entwurf so nicht gebaut werden kann, sonst leer.
    [JsonIgnore] public WallKey? FrontDoor {get;}  // ↳ Haustür, durch die Personal und Lieferungen kommen.
    [JsonIgnore] public Cell Door {get;}  // ↳ Laufpunkt draußen vor der Haustür.
    [JsonIgnore] public bool Tidy {get;}=true;  // ↳ Ohne Böden für Zellen außerhalb der Räume, wie es ein gebautes Haus verlangt.
    [JsonIgnore] public string RoofMaterial=>Roof??HouseCatalog.Roof;  // ↳ Dachdeckung mit Vorgabe.
    public static HousePlan Empty=>new([]);  // ↳ Leerer Entwurf ohne Wände.

    [JsonConstructor]  // ↳ Der Spielstand liefert nur die Eingaben, alles Übrige wird neu berechnet.
    public HousePlan(string[] walls,string[]? doors=null,string[]? windows=null,Dictionary<string,string>? floors=null,Dictionary<string,string>? sides=null,string? roof=null)  // ↳ Liest einen Grundriss aus Spielstand oder Bearbeitung.
    {  // ↳ Beginn des Konstruktors
        Walls=walls??[];Doors=doors is {Length:>0}?doors:null;Windows=windows is {Length:>0}?windows:null;  // ↳ Leere Listen werden nicht gespeichert.
        Floors=floors is {Count:>0}?floors:null;Sides=sides is {Count:>0}?sides:null;Roof=roof;  // ↳ Nur Abweichungen von den Vorgaben.
        Problem="Ungültiger Grundriss.";  // ↳ Gilt, bis alle Angaben geprüft sind.
        if(Walls.Length>HouseCatalog.MaxWalls||Walls.Any(w=>w==null))return;  // ↳ Begrenzt die Arbeit beim Laden fremder Spielstände.
        foreach(var code in Walls){  // ↳ Jedes Wandstück muss lesbar, eindeutig und auf dem Hof sein.
            if(!WallKey.TryParse(code,out var wall)||!wall.Inside||!wallSet.Add(wall))return;  // ↳ Doppelte oder fremde Stücke machen den Grundriss ungültig.
        }  // ↳ Ende der Wandprüfung.
        if(!Walls.SequenceEqual(Walls.Order(StringComparer.Ordinal)))return;  // ↳ Nur die kanonische Reihenfolge, damit gleiche Häuser gleich gespeichert werden.
        if(!ReadOpenings(Doors,HouseOpening.Door)||!ReadOpenings(Windows,HouseOpening.Window))return;  // ↳ Öffnungen nur in vorhandenen Wänden und je Stück höchstens eine.
        if(Roof!=null&&(Roof==HouseCatalog.Roof||HouseCatalog.Find(HouseCatalog.Roofs,Roof)==null))return;  // ↳ Die Vorgabe wird nicht gespeichert, unbekannte Deckungen gibt es nicht.
        if(Floors!=null)foreach(var (key,id) in Floors){  // ↳ Abweichende Böden je Zelle.
            if(!TryCell(key,out var cell)||id==HouseCatalog.Floor||HouseCatalog.Find(HouseCatalog.Floors,id)==null)return;  // ↳ Lesbare Zelle mit bekanntem, abweichendem Boden.
            floorAt[cell]=id;  // ↳ Merkt den Boden für Darstellung und Kosten.
        }  // ↳ Ende der Bodenprüfung.
        if(Sides!=null)foreach(var (key,id) in Sides){  // ↳ Abweichende Wandbeläge je Seite.
            if(!WallSide.TryParse(key,out var side)||!wallSet.Contains(side.Wall)||HouseCatalog.Find(HouseCatalog.Coverings,id)==null)return;  // ↳ Nur Seiten vorhandener Wände mit bekanntem Belag.
            sideAt[side]=id;  // ↳ Merkt den Belag für Darstellung und Kosten.
        }  // ↳ Ende der Belagprüfung.
        FindRooms();  // ↳ Räume aus den geschlossenen Umrissen.
        Cells=roomOf.Keys.OrderBy(c=>c.Z).ThenBy(c=>c.X).ToArray();  // ↳ Wohnfläche in fester Reihenfolge.
        if(Cells.Count>0){  // ↳ Nur mit Räumen gibt es eine Grundfläche.
            int x0=Cells.Min(c=>c.X),z0=Cells.Min(c=>c.Z);  // ↳ Nordwestliche Ecke.
            Anchor=new(x0,z0);Width=Cells.Max(c=>c.X)-x0+1;Depth=Cells.Max(c=>c.Z)-z0+1;  // ↳ Umgebendes Rechteck der Wohnfläche.
        }  // ↳ Ende der Grundfläche.
        Tidy=floorAt.Keys.All(roomOf.ContainsKey);  // ↳ Ein gebautes Haus speichert keine Böden außerhalb seiner Räume.
        FrontDoor=openings.Where(p=>p.Value==HouseOpening.Door&&Outward(p.Key) is not null)  // ↳ Unter den Außentüren gilt die südlichste als Haustür.
            .Select(p=>(WallKey?)p.Key).OrderByDescending(w=>Outward(w!.Value)!.Value.Z).ThenBy(w=>Outward(w!.Value)!.Value.X).ThenBy(w=>w!.Value.AlongX).FirstOrDefault();  // ↳ Bei gleicher Lage entscheidet die westlichere Tür.
        Door=FrontDoor is {} front?Outward(front)!.Value:Anchor;  // ↳ Laufpunkt vor der Haustür.
        Problem=Check();  // ↳ Baufähigkeit des Entwurfs.
    }  // ↳ Ende des Konstruktors

    bool ReadOpenings(string[]? list,HouseOpening kind){  // ↳ Liest Türen oder Fenster.
        if(list==null)return true;  // ↳ Keine Öffnungen dieser Art.
        if(!list.SequenceEqual(list.Order(StringComparer.Ordinal)))return false;  // ↳ Kanonische Reihenfolge wie bei den Wänden.
        foreach(var code in list)  // ↳ Jede Öffnung braucht ein freies Wandstück.
            if(!WallKey.TryParse(code,out var wall)||!wallSet.Contains(wall)||!openings.TryAdd(wall,kind))return false;  // ↳ Höchstens eine Öffnung je Stück.
        return true;  // ↳ Alle Öffnungen sitzen in Wänden.
    }  // ↳ Ende von ReadOpenings
    static bool TryCell(string key,out Cell cell){  // ↳ Liest eine Zelle „x,z“.
        cell=default;var parts=key.Split(',');  // ↳ Zwei ganze Meter.
        if(parts is not [var x,var z]||!int.TryParse(x,System.Globalization.NumberStyles.AllowLeadingSign,System.Globalization.CultureInfo.InvariantCulture,out int px)||  // ↳ Westost-Lage.
           !int.TryParse(z,System.Globalization.NumberStyles.AllowLeadingSign,System.Globalization.CultureInfo.InvariantCulture,out int pz))return false;  // ↳ Nordsüd-Lage.
        cell=new(px,pz);return CellCode(cell)==key&&cell.Inside;  // ↳ Kanonische Schreibweise auf dem Hof.
    }  // ↳ Ende von TryCell
    static string CellCode(Cell c)=>$"{c.X},{c.Z}";  // ↳ Kurzform einer Zelle im Spielstand.

    // Umschlossene Zellen sind alle Zellen, die eine Flutung von außen nicht erreicht. Öffnungen zählen dabei als Wand.
    void FindRooms(){  // ↳ Zerlegt die Wohnfläche in Räume.
        if(wallSet.Count==0)return;  // ↳ Ohne Wände kein Raum.
        int x0=wallSet.Min(w=>w.X),z0=wallSet.Min(w=>w.Z);  // ↳ Nordwestliche Ecke aller Wandstücke.
        int x1=wallSet.Max(w=>w.End.X),z1=wallSet.Max(w=>w.End.Z);  // ↳ Südöstliche Ecke aller Wandstücke.
        var outside=new HashSet<Cell>{new(x0-1,z0-1)};var queue=new Queue<Cell>(outside);  // ↳ Beginnt sicher außerhalb aller Wände.
        while(queue.TryDequeue(out var c))  // ↳ Breitensuche über den um einen Meter erweiterten Rahmen.
            foreach(var n in Neighbours(c))  // ↳ Vier Nachbarn je Zelle.
                if(n.X>=x0-1&&n.X<=x1&&n.Z>=z0-1&&n.Z<=z1&&!wallSet.Contains(WallKey.Between(c,n))&&outside.Add(n))queue.Enqueue(n);  // ↳ Ohne Wand dazwischen ist der Nachbar ebenfalls draußen.
        for(int z=z0;z<z1;z++)for(int x=x0;x<x1;x++){  // ↳ Jede Zelle innerhalb des Rahmens.
            var start=new Cell(x,z);  // ↳ Möglicher Anfang eines neuen Raums.
            if(outside.Contains(start)||roomOf.ContainsKey(start))continue;  // ↳ Draußen oder schon einem Raum zugeordnet.
            int index=rooms.Count;var cells=new List<Cell>{start};roomOf[start]=index;  // ↳ Neuer Raum mit dieser Zelle.
            for(int i=0;i<cells.Count;i++)  // ↳ Flutet den Raum ohne Wände zu queren.
                foreach(var n in Neighbours(cells[i]))  // ↳ Vier Nachbarn je Zelle.
                    if(!outside.Contains(n)&&!wallSet.Contains(WallKey.Between(cells[i],n))&&roomOf.TryAdd(n,index))cells.Add(n);  // ↳ Gleicher Raum ohne Wand dazwischen.
            rooms.Add(cells.OrderBy(c=>c.Z).ThenBy(c=>c.X).ToArray());  // ↳ Feste Reihenfolge für Anzeige und Proben.
        }  // ↳ Ende der Raumsuche.
    }  // ↳ Ende von FindRooms
    static IEnumerable<Cell> Neighbours(Cell c){yield return c.Offset(0,-1);yield return c.Offset(1,0);yield return c.Offset(0,1);yield return c.Offset(-1,0);}  // ↳ Nord, Ost, Süd, West.

    string Check(){  // ↳ Prüft, ob der Entwurf ein bewohnbares Haus ergibt.
        if(wallSet.Count==0)return "Ziehe zuerst einen Raum auf.";  // ↳ Leerer Entwurf.
        if(rooms.Count==0)return "Offener Umriss. Schließe die Wände zu einem Raum.";  // ↳ Ein offener Umriss bleibt Entwurf (BP-021.25).
        if(wallSet.Any(w=>!roomOf.ContainsKey(w.Front)&&!roomOf.ContainsKey(w.Back)))return "Offener Umriss. Eine Wand steht allein. Schließe sie an einen Raum an oder reiße sie ab.";  // ↳ Jede Wand begrenzt einen Raum.
        if(Cells.Count>HouseCatalog.MaxCells||Width>HouseCatalog.MaxSpan||Depth>HouseCatalog.MaxSpan)return "Höchstens 24 × 24 m und 400 m² Wohnfläche.";  // ↳ Grenze für Wegnetz und Darstellung.
        var joined=new HashSet<Cell>{Cells[0]};var queue=new Queue<Cell>(joined);  // ↳ Zusammenhang der Wohnfläche ohne Rücksicht auf Innenwände.
        while(queue.TryDequeue(out var c))foreach(var n in Neighbours(c))if(roomOf.ContainsKey(n)&&joined.Add(n))queue.Enqueue(n);  // ↳ Nachbarn innerhalb des Hauses.
        if(joined.Count!=Cells.Count)return "Alle Räume müssen aneinandergrenzen. Baue ein zusammenhängendes Haus.";  // ↳ Ein Eigenheim ist ein Gebäude.
        if(FrontDoor==null)return "Setze eine Haustür in eine Außenwand.";  // ↳ Ohne Außentür kein Zugang.
        var reached=new HashSet<int>();  // ↳ Räume, die über Türen von draußen erreichbar sind.
        foreach(var (wall,kind) in openings)if(kind==HouseOpening.Door&&Outward(wall) is not null)reached.Add(roomOf[InwardCell(wall)]);  // ↳ Räume hinter Außentüren.
        for(bool more=true;more;){  // ↳ Wiederholt, bis keine Tür einen weiteren Raum öffnet.
            more=false;  // ↳ Endet ohne neuen Raum.
            foreach(var (wall,kind) in openings)  // ↳ Innentüren zwischen zwei Räumen.
                if(kind==HouseOpening.Door&&roomOf.TryGetValue(wall.Front,out int a)&&roomOf.TryGetValue(wall.Back,out int b)&&reached.Contains(a)!=reached.Contains(b)){reached.Add(a);reached.Add(b);more=true;}  // ↳ Eine Tür verbindet beide Räume.
        }  // ↳ Ende der Türsuche.
        for(int i=0;i<rooms.Count;i++)  // ↳ Jeder Raum muss erreichbar sein, sonst wäre er nutzlos oder eine Falle.
            if(!reached.Contains(i))return $"Raum ohne Tür ({Size(i)}). Setze eine Tür in eine seiner Wände.";  // ↳ Nennt den Raum über seine Größe.
        return "";  // ↳ Der Entwurf lässt sich bauen.
    }  // ↳ Ende von Check

    // Abfragen für Kern, Proben und Darstellung.
    public bool HasWall(WallKey w)=>wallSet.Contains(w);  // ↳ Ob an dieser Kante eine Wand steht.
    public HouseOpening OpeningAt(WallKey w)=>openings.GetValueOrDefault(w);  // ↳ Tür, Fenster oder geschlossene Wand.
    public bool Inside(Cell c)=>roomOf.ContainsKey(c);  // ↳ Ob die Zelle zur Wohnfläche gehört.
    public int RoomAt(Cell c)=>roomOf.TryGetValue(c,out int i)?i:-1;  // ↳ Raumnummer oder −1 für draußen.
    public IReadOnlyList<Cell> RoomCells(int room)=>rooms[room];  // ↳ Zellen eines Raums.
    public string Size(int room){  // ↳ Größe eines Raums für Hinweise, etwa „4 × 3 m“ oder „11 m²“.
        var cells=rooms[room];int w=cells.Max(c=>c.X)-cells.Min(c=>c.X)+1,d=cells.Max(c=>c.Z)-cells.Min(c=>c.Z)+1;  // ↳ Umgebendes Rechteck.
        return w*d==cells.Length?$"{w} × {d} m":$"{cells.Length} m²";  // ↳ Rechteckige Räume mit Seitenlängen, andere mit Fläche.
    }  // ↳ Ende von Size
    public Cell? Outward(WallKey w)=>roomOf.ContainsKey(w.Front)==roomOf.ContainsKey(w.Back)?null:roomOf.ContainsKey(w.Front)?w.Back:w.Front;  // ↳ Zelle draußen vor einer Außenwand, sonst null.
    Cell InwardCell(WallKey w)=>roomOf.ContainsKey(w.Front)?w.Front:w.Back;  // ↳ Zelle innen hinter einer Außenwand.
    public string FloorAt(Cell c)=>floorAt.GetValueOrDefault(c)??HouseCatalog.Floor;  // ↳ Boden einer Zelle mit Vorgabe.
    public bool Outer(WallSide s)=>!roomOf.ContainsKey(s.Facing);  // ↳ Ob die Seite nach draußen zeigt und damit Fassade ist.
    public string SideAt(WallSide s)=>sideAt.GetValueOrDefault(s)??(Outer(s)?HouseCatalog.Outer:HouseCatalog.Inner);  // ↳ Belag einer Seite mit Vorgabe für innen und außen.
    public IEnumerable<WallSide> RoomSides(int room)=>wallSet.SelectMany(w=>new[]{new WallSide(w,true),new WallSide(w,false)}).Where(s=>RoomAt(s.Facing)==room);  // ↳ Alle Innenseiten eines Raums.
    public IEnumerable<WallSide> FacadeSides()=>wallSet.SelectMany(w=>new[]{new WallSide(w,true),new WallSide(w,false)}).Where(Outer);  // ↳ Alle Außenseiten des Hauses.
    [JsonIgnore] public string Signature=>string.Join("|",Walls)+"#"+string.Join("|",Doors??[])+"#"+string.Join("|",Windows??[])+"#"+  // ↳ Kennung des sichtbaren Zustands für den Modellwechsel.
        string.Join("|",(Floors??[]).OrderBy(p=>p.Key,StringComparer.Ordinal).Select(p=>p.Key+"="+p.Value))+"#"+  // ↳ Böden in fester Reihenfolge, auch aus fremd geordneten Spielständen.
        string.Join("|",(Sides??[]).OrderBy(p=>p.Key,StringComparer.Ordinal).Select(p=>p.Key+"="+p.Value))+"#"+Roof;  // ↳ Beläge und Dach gehören ebenso dazu.

    // Bearbeitung: Jeder Schritt liefert einen neuen Entwurf. Ungültige Eingaben lassen den Entwurf unverändert.
    sealed class Draft(HousePlan p)  // ↳ Veränderliche Zwischenform für einen Bearbeitungsschritt.
    {  // ↳ Beginn von Draft
        public readonly HashSet<WallKey> Walls=[..p.wallSet];  // ↳ Wandstücke.
        public readonly Dictionary<WallKey,HouseOpening> Openings=new(p.openings);  // ↳ Türen und Fenster.
        public readonly Dictionary<Cell,string> Floors=new(p.floorAt);  // ↳ Abweichende Böden.
        public readonly Dictionary<WallSide,string> Sides=new(p.sideAt);  // ↳ Abweichende Beläge.
        public string? Roof=p.Roof;  // ↳ Abweichende Dachdeckung.
        public void Remove(WallKey w){Walls.Remove(w);Openings.Remove(w);Sides.Remove(new(w,true));Sides.Remove(new(w,false));}  // ↳ Mit der Wand gehen ihre Öffnung und beide Beläge.
        public HousePlan Plan()=>new(Walls.Select(w=>w.Code).Order(StringComparer.Ordinal).ToArray(),  // ↳ Kanonische Reihenfolge der Wände.
            Codes(HouseOpening.Door),Codes(HouseOpening.Window),  // ↳ Türen und Fenster getrennt.
            Floors.Count==0?null:Floors.OrderBy(p=>p.Key.Z).ThenBy(p=>p.Key.X).ToDictionary(p=>CellCode(p.Key),p=>p.Value),  // ↳ Böden in Lesereihenfolge.
            Sides.Count==0?null:Sides.Select(p=>(Key:p.Key.Code,p.Value)).OrderBy(p=>p.Key,StringComparer.Ordinal).ToDictionary(p=>p.Key,p=>p.Value),Roof);  // ↳ Beläge in fester Reihenfolge.
        string[]? Codes(HouseOpening kind)=>Openings.Where(p=>p.Value==kind).Select(p=>p.Key.Code).Order(StringComparer.Ordinal).ToArray() is {Length:>0} list?list:null;  // ↳ Öffnungen einer Art oder null.
    }  // ↳ Ende von Draft
    static IEnumerable<WallKey> Line((int X,int Z) a,(int X,int Z) b){  // ↳ Wandstücke einer geraden Linie zwischen zwei Ecken.
        if(Math.Abs(b.X-a.X)>=Math.Abs(b.Z-a.Z)){  // ↳ Waagerechte Linie entlang der x-Achse.
            for(int x=Math.Min(a.X,b.X);x<Math.Max(a.X,b.X);x++)yield return new(x,a.Z,true);  // ↳ Stücke vom westlichen zum östlichen Ende.
        }else for(int z=Math.Min(a.Z,b.Z);z<Math.Max(a.Z,b.Z);z++)yield return new(a.X,z,false);  // ↳ Senkrechte Linie entlang der z-Achse.
    }  // ↳ Ende von Line
    public static IEnumerable<WallKey> Outline(Cell a,Cell b){  // ↳ Umriss eines Rechtecks von Zelle a bis Zelle b einschließlich.
        int x0=Math.Min(a.X,b.X),z0=Math.Min(a.Z,b.Z),x1=Math.Max(a.X,b.X)+1,z1=Math.Max(a.Z,b.Z)+1;  // ↳ Eckpunkte des Rechtecks.
        return Line((x0,z0),(x1,z0)).Concat(Line((x0,z1),(x1,z1))).Concat(Line((x0,z0),(x0,z1))).Concat(Line((x1,z0),(x1,z1)));  // ↳ Nord-, Süd-, West- und Ostseite.
    }  // ↳ Ende von Outline
    public static IEnumerable<WallKey> Straight((int X,int Z) a,(int X,int Z) b)=>Line(a,b);  // ↳ Wandstücke einer gezogenen Wand für Vorschau und Werkzeug.
    public HousePlan WithRoom(Cell a,Cell b){  // ↳ Raumwerkzeug: zieht vier Wände um ein Rechteck.
        var d=new Draft(this);  // ↳ Bisherige Wände bleiben, auch im Inneren.
        foreach(var w in Outline(a,b))if(w.Inside)d.Walls.Add(w);  // ↳ Gemeinsame Wände erscheinen nur einmal (BP-021.25).
        return d.Plan();  // ↳ Neuer Entwurf.
    }  // ↳ Ende von WithRoom
    public HousePlan WithWall((int X,int Z) a,(int X,int Z) b){  // ↳ Wandwerkzeug: eine gerade Wand zwischen zwei Ecken.
        var d=new Draft(this);  // ↳ Vorhandene Wände bleiben.
        foreach(var w in Line(a,b))if(w.Inside)d.Walls.Add(w);  // ↳ Ergänzt nur fehlende Stücke.
        return d.Plan();  // ↳ Neuer Entwurf.
    }  // ↳ Ende von WithWall
    public HousePlan Without(IEnumerable<WallKey> walls){  // ↳ Abriss einzelner Wandstücke samt Öffnungen und Belägen.
        var d=new Draft(this);  // ↳ Übrige Wände bleiben.
        foreach(var w in walls)d.Remove(w);  // ↳ Mit der ganzen Trennwand vereinen sich zwei Räume (BP-021.25).
        return d.Plan();  // ↳ Neuer Entwurf.
    }  // ↳ Ende von Without
    public HousePlan WithoutLine((int X,int Z) a,(int X,int Z) b)=>Without(Line(a,b));  // ↳ Abriss entlang einer gezogenen Linie.
    public HousePlan WithOpening(WallKey w,HouseOpening kind){  // ↳ Setzt oder entfernt eine Tür oder ein Fenster.
        if(!wallSet.Contains(w))return this;  // ↳ Öffnungen sitzen nur in Wänden.
        var d=new Draft(this);  // ↳ Übrige Öffnungen bleiben.
        if(kind==HouseOpening.None)d.Openings.Remove(w);else d.Openings[w]=kind;  // ↳ Ein Stück trägt höchstens eine Öffnung.
        return d.Plan();  // ↳ Neuer Entwurf.
    }  // ↳ Ende von WithOpening
    public HousePlan WithFloor(IEnumerable<Cell> cells,string id){  // ↳ Bodenwerkzeug für einzelne Zellen oder einen ganzen Raum.
        if(HouseCatalog.Find(HouseCatalog.Floors,id)==null)return this;  // ↳ Nur bekannte Böden.
        var d=new Draft(this);  // ↳ Übrige Böden bleiben.
        foreach(var c in cells.Where(Inside))if(id==HouseCatalog.Floor)d.Floors.Remove(c);else d.Floors[c]=id;  // ↳ Nur in Räumen, die Vorgabe wird nicht gespeichert.
        return d.Plan();  // ↳ Neuer Entwurf.
    }  // ↳ Ende von WithFloor
    public HousePlan WithCovering(IEnumerable<WallSide> sides,string id){  // ↳ Belagwerkzeug für eine Wandseite, einen Raum oder die Fassade.
        if(HouseCatalog.Find(HouseCatalog.Coverings,id)==null)return this;  // ↳ Nur bekannte Beläge.
        var d=new Draft(this);  // ↳ Übrige Beläge bleiben, auch die Gegenseite derselben Wand (BP-021.27).
        foreach(var s in sides.Where(s=>wallSet.Contains(s.Wall)))  // ↳ Nur Seiten vorhandener Wände.
            if(id==(Outer(s)?HouseCatalog.Outer:HouseCatalog.Inner))d.Sides.Remove(s);else d.Sides[s]=id;  // ↳ Die Vorgabe der Seite wird nicht gespeichert.
        return d.Plan();  // ↳ Neuer Entwurf.
    }  // ↳ Ende von WithCovering
    public HousePlan WithRoof(string id){  // ↳ Dachwerkzeug für die ganze Deckung.
        if(HouseCatalog.Find(HouseCatalog.Roofs,id)==null)return this;  // ↳ Nur bekannte Deckungen.
        var d=new Draft(this){Roof=id==HouseCatalog.Roof?null:id};  // ↳ Die Vorgabe wird nicht gespeichert.
        return d.Plan();  // ↳ Neuer Entwurf.
    }  // ↳ Ende von WithRoof
    public HousePlan Tidied(){  // ↳ Entfernt Böden außerhalb der Räume vor dem Bau.
        if(Tidy)return this;  // ↳ Nichts zu entfernen.
        var d=new Draft(this);foreach(var c in floorAt.Keys)if(!Inside(c))d.Floors.Remove(c);  // ↳ Nur Böden in Räumen bleiben.
        return d.Plan();  // ↳ Gebaut wird nur, was zu sehen ist.
    }  // ↳ Ende von Tidied
    public bool Same(HousePlan other)=>Signature==other.Signature;  // ↳ Ob zwei Entwürfe dasselbe Haus beschreiben.

    // Kosten gegenüber dem gebauten Stand. Abriss kostet nichts und bringt nichts zurück.
    public HouseBill Bill(HousePlan? built){  // ↳ Vorschau und Abrechnung nennen nur geänderte Flächen (BP-021.27).
        built??=Empty;  // ↳ Ein Neubau vergleicht mit einem leeren Grundstück.
        int walls=wallSet.Count(w=>!built.HasWall(w)),removed=built.wallSet.Count(w=>!HasWall(w));  // ↳ Neue und abgerissene Wandmeter.
        int doors=openings.Count(p=>p.Value==HouseOpening.Door&&built.OpeningAt(p.Key)!=HouseOpening.Door);  // ↳ Neue Türen, auch an Stelle eines Fensters.
        int windows=openings.Count(p=>p.Value==HouseOpening.Window&&built.OpeningAt(p.Key)!=HouseOpening.Window);  // ↳ Neue Fenster, auch an Stelle einer Tür.
        int floorArea=0;decimal floorCost=0;  // ↳ Neue oder geänderte Böden.
        foreach(var c in Cells){  // ↳ Jede Zelle der Wohnfläche.
            string id=FloorAt(c);  // ↳ Boden im Entwurf.
            if(built.Inside(c)&&built.FloorAt(c)==id)continue;  // ↳ Unveränderter Boden kostet nichts.
            floorArea++;floorCost+=HouseCatalog.Find(HouseCatalog.Floors,id)!.Price;  // ↳ Preis je m² des neuen Bodens.
        }  // ↳ Ende der Böden.
        decimal coverArea=0,coverCost=0;  // ↳ Geänderte Wandseiten abzüglich Öffnungen.
        foreach(var w in wallSet)foreach(bool front in new[]{true,false}){  // ↳ Beide Seiten jedes Wandstücks.
            var side=new WallSide(w,front);string id=SideAt(side);  // ↳ Belag im Entwurf.
            if(built.HasWall(w)&&built.SideAt(side)==id)continue;  // ↳ Dieselbe Auswahl kostet bei Wiederholung nichts.
            decimal price=HouseCatalog.Find(HouseCatalog.Coverings,id)!.Price;if(price==0)continue;  // ↳ Grundputz ist im Wandpreis enthalten.
            decimal area=HouseCatalog.SideArea-OpeningAt(w) switch{HouseOpening.Door=>HouseCatalog.DoorArea,HouseOpening.Window=>HouseCatalog.WindowArea,_=>0};  // ↳ Fläche ohne Öffnung.
            coverArea+=area;coverCost+=area*price;  // ↳ Preis je m² Belag.
        }  // ↳ Ende der Wandseiten.
        bool reroof=built.RoofMaterial!=RoofMaterial&&built.Cells.Count>0;  // ↳ Neue Deckung betrifft das ganze Dach.
        int roofArea=Cells.Count(c=>reroof||!built.Inside(c));  // ↳ Sonst nur neu überdachte Fläche.
        decimal roofCost=roofArea*HouseCatalog.Find(HouseCatalog.Roofs,RoofMaterial)!.Price;  // ↳ Preis je m² Grundfläche.
        return new(walls,removed,doors,windows,floorArea,floorCost,coverArea,decimal.Round(coverCost,2),roofArea,roofCost);  // ↳ Beträge auf ganze Cent.
    }  // ↳ Ende von Bill
}  // ↳ Ende von HousePlan
