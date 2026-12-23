using System.Text.Json.Serialization;  // ↳ Steuert, welche Teile des Grundrisses im Spielstand stehen.
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Eigenheim nach eigenem Grundriss (BP-021.25, 021.26, 021.27): Stufe 1 des Hausbaus, Plan in ROADMAP.md unter „Zuhause ausbauen“.
// Wände liegen auf den Kanten des Meterrasters. Ein Wandstück ist genau einen Meter lang und trennt zwei Zellen.
// Räume entstehen von selbst, sobald Wände eine Fläche ganz umschließen. Gespeichert werden nur die Eingaben des Spielers:
// Wandstücke, Türen, Fenster und abweichende Beläge. Räume, Grundfläche, Haustür und Kosten folgen beim Laden daraus.
// Stufe 2 (BP-021.28, 021.36) ergänzt die Einrichtung: aufgestellte Stücke aus dem Katalog in TalCore/Furniture.cs mit Regeln für
// Raum, Wand, Ablage, Türbereich und Anschlüsse. Stehende Möbel sperren ihre Zellen im Wegnetz, die Bedienseite wird nur markiert.
// Stufe 3 (BP-021.37) ergänzt das Möbellager: Eingelagerte Stücke gehören weiter zum Haus, stehen aber nirgends. Einlagern und
// Wiederaufstellen kosten nichts, ein verkauftes Stück bringt beim Bestätigen den halben Katalogpreis (FurnitureCatalog.Resale).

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
    public static readonly HouseRange[] FlatRoofRanges=[  // ↳ Drei Deckungen für das Flachdach mit sechs Farbtönen (BP-021.33).
        new("kies","Kiesschüttung",5m,[new("grau","Grau",0x9b978e),new("hell","Hell",0xcac3b3)]),  // ↳ Kies auf Abdichtung.
        new("gruen","Gründach",9m,[new("sedum","Sedum",0x7e8b4b),new("wiese","Wiese",0x6c8c46)]),  // ↳ Bepflanzte Dachfläche.
        new("bahn","Dachbahn",4m,[new("schiefer","Schiefergrau",0x5f6064),new("anthrazit","Anthrazit",0x3d3e41)])];  // ↳ Günstige Bahn ohne Auflage.
    static HouseMaterial[] Flat(HouseRange[] ranges)=>ranges.SelectMany(r=>r.Shades.Select(s=>new HouseMaterial(r.Id+"."+s.Id,r.Name+" "+s.Name,r.Price,r.Id,s.Id,s.Rgb))).ToArray();  // ↳ Jede Kombination aus Art und Farbton ist ein Belag mit eigener Kennung.
    public static readonly HouseMaterial[] Floors=Flat(FloorRanges),Coverings=Flat(CoveringRanges),Roofs=Flat(RoofRanges),FlatRoofs=Flat(FlatRoofRanges);  // ↳ Flache Listen für Abrechnung, Spielstand und Darstellung, Flachdächer getrennt.
    public const string Floor="dielen.eiche",Inner="grundputz.kalkweiss",Outer="grundputz.sand",Roof="ziegel.naturrot",FlatRoof="kies.grau";  // ↳ Vorgaben für neue Räume, Innenseiten, Fassade, Steildach und Flachdach.
    public static HouseMaterial? Roofing(string? id)=>Find(Roofs,id)??Find(FlatRoofs,id);  // ↳ Deckung aus beiden Listen für Darstellung und Abrechnung.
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
public sealed record HouseBill(int Walls,int Removed,int Doors,int Windows,int FloorArea,decimal FloorCost,decimal CoverArea,decimal CoverCost,int RoofArea,decimal RoofCost,  // ↳ Mengen und Beträge je Posten.
    int Pieces=0,decimal PieceCost=0,int Moved=0,int Sold=0,decimal Refund=0,int Stowed=0,decimal GableArea=0,decimal GableCost=0)  // ↳ Neue oder umgefärbte Stücke mit Preis, umgestellte kostenlos (BP-021.36), verkaufte mit Rückkauf, eingelagerte kostenlos (BP-021.37), neue Giebelfläche (BP-021.33).
{  // ↳ Beginn von HouseBill
    public decimal WallCost=>Walls*HouseCatalog.WallPrice;  // ↳ Neue Wandmeter mit Grundputz.
    public decimal OpeningCost=>Doors*HouseCatalog.DoorPrice+Windows*HouseCatalog.WindowPrice;  // ↳ Neue oder getauschte Türen und Fenster.
    public decimal Total=>WallCost+OpeningCost+FloorCost+CoverCost+RoofCost+GableCost+PieceCost;  // ↳ Gesamtbetrag des Umbaus samt Giebeln und Einrichtung, ohne Rückkauf.
    public decimal Net=>Total-Refund;  // ↳ Was die Kasse nach Kauf und Rückkauf zusammen verliert, negativ bei mehr Rückkauf als Kauf.
    public bool Changes=>Walls+Removed+Doors+Windows+FloorArea+RoofArea+Pieces+Moved+Sold+Stowed>0||CoverArea>0||GableArea>0;  // ↳ Ob der Entwurf überhaupt etwas ändert.
    public bool Shell=>Walls+Removed+Doors+Windows+FloorArea+RoofArea>0||CoverArea>0||GableArea>0;  // ↳ Ob sich am Haus selbst etwas ändert, nicht nur an der Einrichtung.
}  // ↳ Ende von HouseBill

/// <summary>Grundriss eines Eigenheims. Unveränderlich: jede Bearbeitung liefert einen neuen Entwurf, das trägt Rücknahme und Wiederholung.</summary>
public sealed partial class HousePlan  // ↳ Gemeinsame Quelle für Kern, Proben, Vorschau und 3D-Modell, Wohnen in HomeLife.cs.
{  // ↳ Beginn von HousePlan
    [JsonInclude] public string[] Walls {get;private init;}  // ↳ Wandstücke in kanonischer Reihenfolge.
    [JsonInclude,JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string[]? Doors {get;private init;}  // ↳ Wandstücke mit Tür.
    [JsonInclude,JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string[]? Windows {get;private init;}  // ↳ Wandstücke mit Fenster.
    [JsonInclude,JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Dictionary<string,string>? Floors {get;private init;}  // ↳ Abweichende Böden je Zelle „x,z“.
    [JsonInclude,JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Dictionary<string,string>? Sides {get;private init;}  // ↳ Abweichende Beläge je Wandseite.
    [JsonInclude,JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? Roof {get;private init;}  // ↳ Abweichende Dachdeckung.
    [JsonInclude,JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public HouseItem[]? Items {get;private init;}  // ↳ Aufgestellte Stücke nach Kennung geordnet (BP-021.28).
    [JsonInclude,JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public HouseItem[]? Stored {get;private init;}  // ↳ Eingelagerte Stücke nach Kennung geordnet (BP-021.37).
    [JsonInclude,JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? Form {get;private init;}  // ↳ Abweichende Dachform (BP-021.33).
    [JsonInclude,JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public int? Pitch {get;private init;}  // ↳ Abweichende Neigungsstufe 0 oder 2.
    [JsonInclude,JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? Ridge {get;private init;}  // ↳ Abweichende Firstrichtung oder hohe Seite.

    readonly HashSet<WallKey> wallSet=[];  // ↳ Schneller Zugriff auf die Wandstücke.
    readonly Dictionary<WallKey,HouseOpening> openings=[];  // ↳ Türen und Fenster je Wandstück.
    readonly Dictionary<Cell,int> roomOf=[];  // ↳ Raumnummer jeder umschlossenen Zelle.
    readonly List<Cell[]> rooms=[];  // ↳ Zellen je Raum in Lesereihenfolge.
    readonly Dictionary<Cell,string> floorAt=[];  // ↳ Abweichende Böden, auch für gerade nicht umschlossene Zellen eines Entwurfs.
    readonly Dictionary<WallSide,string> sideAt=[];  // ↳ Abweichende Wandbeläge.
    readonly HashSet<Cell> blocked=[],swing=[],reached=[];  // ↳ Zellen stehender Möbel, freizuhaltende Plätze an Türen und von der Haustür erreichbare Zellen.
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
    [JsonIgnore] public string RoofMaterial=>Roof??(RoofKind.Flat?HouseCatalog.FlatRoof:HouseCatalog.Roof);  // ↳ Dachdeckung mit Vorgabe je nach Steil- oder Flachdach.
    [JsonIgnore] public RoofForm RoofKind=>RoofCatalog.Of(Form);  // ↳ Dachform mit Vorgabe Walmdach.
    [JsonIgnore] public int RoofStep=>Pitch??RoofCatalog.Middle;  // ↳ Neigungsstufe mit Vorgabe Mitte.
    [JsonIgnore] public string RoofRidge=>Ridge??(RoofCatalog.Turns(RoofKind) is {Length:>0} turns?turns[0]:"");  // ↳ Richtung mit Vorgabe, leer ohne Wahl.
    [JsonIgnore] public HouseRoof RoofModel=>roofModel??=new(this);  // ↳ Höhenfeld des Dachs, einmal je Grundriss gerechnet.
    HouseRoof? roofModel;  // ↳ Zwischenspeicher für RoofModel.
    [JsonIgnore] public IReadOnlyList<HouseItem> Furniture=>Items??[];  // ↳ Aufgestellte Stücke, leer ohne Einrichtung.
    [JsonIgnore] public IReadOnlyList<HouseItem> Storage=>Stored??[];  // ↳ Eingelagerte Stücke, leer bei leerem Möbellager (BP-021.37).
    [JsonIgnore] public IEnumerable<HouseItem> AllItems=>Furniture.Concat(Storage);  // ↳ Alles, was zum Haus gehört, für Abrechnung und Rückkauf.
    [JsonIgnore] public IReadOnlyCollection<Cell> Blocked=>blocked;  // ↳ Zellen stehender Möbel für das Wegnetz.
    [JsonIgnore] public IReadOnlyCollection<Cell> Swing=>swing;  // ↳ Plätze beiderseits jeder Tür, die frei bleiben.
    public static HousePlan Empty=>new([]);  // ↳ Leerer Entwurf ohne Wände.

    [JsonConstructor]  // ↳ Der Spielstand liefert nur die Eingaben, alles Übrige wird neu berechnet.
    public HousePlan(string[] walls,string[]? doors=null,string[]? windows=null,Dictionary<string,string>? floors=null,Dictionary<string,string>? sides=null,string? roof=null,HouseItem[]? items=null,HouseItem[]? stored=null,  // ↳ Liest einen Grundriss aus Spielstand oder Bearbeitung.
        string? form=null,int? pitch=null,string? ridge=null)  // ↳ Dachform, Neigung und Richtung nur bei Abweichung (BP-021.33).
    {  // ↳ Beginn des Konstruktors
        Walls=walls??[];Doors=doors is {Length:>0}?doors:null;Windows=windows is {Length:>0}?windows:null;  // ↳ Leere Listen werden nicht gespeichert.
        Floors=floors is {Count:>0}?floors:null;Sides=sides is {Count:>0}?sides:null;Roof=roof;Items=items is {Length:>0}?items:null;  // ↳ Nur Abweichungen von den Vorgaben und vorhandene Stücke.
        Stored=stored is {Length:>0}?stored:null;  // ↳ Ein leeres Möbellager wird nicht gespeichert.
        Form=form;Pitch=pitch;Ridge=ridge;  // ↳ Dachform wie gelesen, geprüft wird weiter unten.
        Problem="Ungültiger Grundriss.";  // ↳ Gilt, bis alle Angaben geprüft sind.
        if(Walls.Length>HouseCatalog.MaxWalls||Walls.Any(w=>w==null))return;  // ↳ Begrenzt die Arbeit beim Laden fremder Spielstände.
        foreach(var code in Walls){  // ↳ Jedes Wandstück muss lesbar, eindeutig und auf dem Hof sein.
            if(!WallKey.TryParse(code,out var wall)||!wall.Inside||!wallSet.Add(wall))return;  // ↳ Doppelte oder fremde Stücke machen den Grundriss ungültig.
        }  // ↳ Ende der Wandprüfung.
        if(!Walls.SequenceEqual(Walls.Order(StringComparer.Ordinal)))return;  // ↳ Nur die kanonische Reihenfolge, damit gleiche Häuser gleich gespeichert werden.
        if(!ReadOpenings(Doors,HouseOpening.Door)||!ReadOpenings(Windows,HouseOpening.Window))return;  // ↳ Öffnungen nur in vorhandenen Wänden und je Stück höchstens eine.
        if(Form!=null&&(Form==RoofCatalog.Default||RoofCatalog.Find(Form)==null))return;  // ↳ Nur bekannte, abweichende Dachformen.
        var roofKind=RoofKind;var turns=RoofCatalog.Turns(roofKind);  // ↳ Form und ihre Richtungen.
        if(Pitch!=null&&(roofKind.Flat||Pitch is not (0 or 2)))return;  // ↳ Gespeichert wird nur eine abweichende Stufe eines Steildachs.
        if(Ridge!=null&&(turns.Length==0||Ridge==turns[0]||!turns.Contains(Ridge)))return;  // ↳ Nur eine abweichende Richtung, die die Form kennt.
        if(Roof!=null&&(Roof==(roofKind.Flat?HouseCatalog.FlatRoof:HouseCatalog.Roof)||HouseCatalog.Find(roofKind.Flat?HouseCatalog.FlatRoofs:HouseCatalog.Roofs,Roof)==null))return;  // ↳ Die Vorgabe wird nicht gespeichert, Deckungen passen zu Steil- oder Flachdach.
        if(Floors!=null)foreach(var (key,id) in Floors){  // ↳ Abweichende Böden je Zelle.
            if(!TryCell(key,out var cell)||id==HouseCatalog.Floor||HouseCatalog.Find(HouseCatalog.Floors,id)==null)return;  // ↳ Lesbare Zelle mit bekanntem, abweichendem Boden.
            floorAt[cell]=id;  // ↳ Merkt den Boden für Darstellung und Kosten.
        }  // ↳ Ende der Bodenprüfung.
        if(Sides!=null)foreach(var (key,id) in Sides){  // ↳ Abweichende Wandbeläge je Seite.
            if(!WallSide.TryParse(key,out var side)||!wallSet.Contains(side.Wall)||HouseCatalog.Find(HouseCatalog.Coverings,id)==null)return;  // ↳ Nur Seiten vorhandener Wände mit bekanntem Belag.
            sideAt[side]=id;  // ↳ Merkt den Belag für Darstellung und Kosten.
        }  // ↳ Ende der Belagprüfung.
        if(Furniture.Count+Storage.Count>FurnitureCatalog.MaxItems)return;  // ↳ Begrenzt die Arbeit beim Laden, aufgestellt und eingelagert zusammen.
        if(!Sound(Furniture)||!Sound(Storage)||Storage.Any(s=>Item(s.Id)!=null))return;  // ↳ Gültige Stücke und keine Kennung zugleich im Haus und im Lager.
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
        foreach(var item in Furniture)if(item.Kind.Blocks)foreach(var c in item.Cells())blocked.Add(c);  // ↳ Stehende Möbel sperren ihre Zellen, leichte Sitze nicht.
        foreach(var (wall,kind) in openings)if(kind==HouseOpening.Door)foreach(var c in new[]{wall.Front,wall.Back})if(roomOf.ContainsKey(c))swing.Add(c);  // ↳ Beiderseits jeder Tür bleibt ein Platz frei.
        Reach();  // ↳ Erreichbare Zellen für die Bedienseiten.
        Problem=Check();  // ↳ Baufähigkeit des Entwurfs.
    }  // ↳ Ende des Konstruktors

    static bool Sound(IReadOnlyList<HouseItem> list){  // ↳ Prüft Stücke aus dem Spielstand, aufgestellt oder eingelagert.
        int last=0;  // ↳ Kennungen steigen streng an.
        foreach(var item in list){  // ↳ Jedes Stück für sich.
            if(item==null||item.Id<=last||item.Id>999999||item.Facing is <0 or >3||!FurnitureCatalog.TryParse(item.Piece,out _,out _))return false;  // ↳ Eindeutige Kennung, Richtung und bekannte Variante.
            if(item.Name!=null&&SiteMark.Canonical(item.Name)!=item.Name||!item.Cells().All(c=>c.Inside))return false;  // ↳ Bereinigter eigener Name und Lage auf dem Hof, im Lager die letzte.
            last=item.Id;  // ↳ Nächste Kennung muss größer sein.
        }  // ↳ Ende der Stücke.
        return true;  // ↳ Alle Stücke sind lesbar.
    }  // ↳ Ende von Sound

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
        foreach(var item in Furniture)if(Fits(item) is {Length:>0} why)return why+" Stelle das Stück im Einrichten um oder lagere es ein.";  // ↳ Ein Umbau darf keine Einrichtung in der Luft lassen (BP-021.28, Möbellager BP-021.37).
        return "";  // ↳ Der Entwurf lässt sich bauen.
    }  // ↳ Ende von Check

    // Einrichtung: Regeln je Halt. Stehende Möbel brauchen ganze Zellen eines Raums ohne Wand dazwischen, Abstand zu Türen,
    // für Wasser eine Wand und für den Abzug eine Außenwand im Rücken. Teppiche, Decken- und Ablagestücke liegen je in eigener Lage.
    public string Fits(HouseItem item){  // ↳ Grund, warum das Stück so nicht stehen kann, sonst leer. Andere Stücke mit derselben Kennung zählen nicht.
        var p=item.Kind;string n=item.Label+": ";var others=Furniture.Where(o=>o.Id!=item.Id).ToArray();  // ↳ Stück, Name für Meldungen und übrige Einrichtung.
        if(p.Hangs){  // ↳ Wand- und Fensterstücke.
            if(!Inside(item.At))return n+"Hängt nur innen an einer Wand.";  // ↳ Die Zelle vor der Wand gehört zum Haus.
            var hook=item.Hook;var open=OpeningAt(hook.Wall);  // ↳ Wandseite und Öffnung darin.
            if(!HasWall(hook.Wall))return n+"Hier ist keine Wand.";  // ↳ Ohne Wand kein Halt.
            if(p.Mount==FurnitureMount.Window&&open!=HouseOpening.Window)return n+"Gehört an ein Fenster.";  // ↳ Vorhang und Blumenkasten.
            if(p.Mount==FurnitureMount.Wall&&open!=HouseOpening.None)return n+(open==HouseOpening.Door?"Hier ist eine Tür.":"Hier ist ein Fenster.");  // ↳ Bilder und Schränke nur an geschlossenen Wandstücken.
            if(others.FirstOrDefault(o=>o.Kind.Hangs&&o.Hook==hook) is {} taken)return n+$"Hier hängt schon {taken.Label}.";  // ↳ Ein Stück je Wandseite.
            return "";  // ↳ Passt.
        }  // ↳ Ende der hängenden Stücke.
        var cells=item.Cells().ToArray();string verb=p.Mount switch{FurnitureMount.Rug=>"Liegt",FurnitureMount.Ceiling=>"Hängt",_=>"Steht"};  // ↳ Standfläche und passendes Verb für die Meldungen.
        if(cells.Any(c=>!Inside(c)))return n+verb+" nicht ganz in einem Raum.";  // ↳ Nur auf der Wohnfläche.
        if(cells.Any(c=>RoomAt(c)!=RoomAt(cells[0]))||cells.Any(c=>item.Covers(c.Offset(1,0))&&HasWall(WallKey.Between(c,c.Offset(1,0)))||item.Covers(c.Offset(0,1))&&HasWall(WallKey.Between(c,c.Offset(0,1)))))  // ↳ Keine Wand unter dem Stück.
            return n+verb+" über einer Wand.";  // ↳ Möbel und Teppiche queren keine Wand.
        if(others.FirstOrDefault(o=>o.Kind.Layer==p.Layer&&cells.Any(o.Covers)) is {} other)  // ↳ Je Lage ein Stück auf einer Zelle, Stühle zählen zum Boden.
            return n+(p.Mount switch{FurnitureMount.Rug=>"Hier liegt schon ",FurnitureMount.Ceiling=>"Hier hängt schon ",_=>"Hier steht schon "})+other.Label+".";  // ↳ Nennt das Hindernis.
        if(p.Mount==FurnitureMount.Surface&&others.FirstOrDefault(o=>o.Kind.Stands&&o.Covers(item.At)) is not {Kind.Shelf:>0})  // ↳ Ablagestücke brauchen ein Möbel mit Ablage darunter.
            return n+"Braucht eine Ablage wie Tisch, Kommode oder Arbeitsplatte.";  // ↳ Nennt passende Möbel.
        if(!p.Stands)return "";  // ↳ Teppiche und Deckenstücke sind damit geprüft.
        if(cells.Any(swing.Contains))return n+"Halte den Platz an der Tür frei.";  // ↳ Türen schwenken in beide Räume.
        if(p.Wants("wasser")&&!item.Back().Any(HasWall))return n+"Der Wasseranschluss braucht eine Wand im Rücken.";  // ↳ Leitungen laufen in der Wand.
        if(p.Wants("abzug")&&!item.Back().Any(w=>HasWall(w)&&Outward(w)!=null))return n+"Der Abzug braucht eine Außenwand im Rücken.";  // ↳ Rauch und Dampf gehen nach draußen.
        return "";  // ↳ Passt.
    }  // ↳ Ende von Fits
    // Von der Haustür aus erreichbare Zellen. Türen verbinden Räume, Wände und stehende Möbel sperren.
    void Reach(){  // ↳ Breitensuche über die Wohnfläche.
        if(FrontDoor is not {} front)return;  // ↳ Ohne Haustür ist nichts erreichbar.
        var start=InwardCell(front);if(blocked.Contains(start))return;  // ↳ Zelle hinter der Haustür.
        var queue=new Queue<Cell>();reached.Add(start);queue.Enqueue(start);  // ↳ Beginnt hinter der Haustür.
        while(queue.TryDequeue(out var c))foreach(var next in Neighbours(c)){  // ↳ Vier Nachbarn je Zelle.
            var wall=WallKey.Between(c,next);  // ↳ Kante dazwischen.
            if(roomOf.ContainsKey(next)&&!blocked.Contains(next)&&(!wallSet.Contains(wall)||openings.GetValueOrDefault(wall)==HouseOpening.Door)&&reached.Add(next))queue.Enqueue(next);  // ↳ Durch Türen und freie Kanten.
        }  // ↳ Ende der Suche.
    }  // ↳ Ende von Reach
    public IEnumerable<Cell> UseCells(HouseItem item)=>item.Kind.Access==FurnitureAccess.None?[]:item.Kind.Mount==FurnitureMount.Seat?[item.At]:  // ↳ Plätze, von denen aus das Stück benutzt wird, auf einem Stuhl der Sitz selbst.
        (item.Kind.Access==FurnitureAccess.Front?item.Front():item.Around()).Where(e=>Inside(e.Outside)&&!blocked.Contains(e.Outside)&&!wallSet.Contains(WallKey.Between(e.Inside,e.Outside))).Select(e=>e.Outside).Distinct();  // ↳ Freie Zellen ohne Wand dazwischen.
    public bool Reachable(HouseItem item)=>item.Kind.Access==FurnitureAccess.None||UseCells(item).Any(reached.Contains);  // ↳ Ob die Bedienseite von der Haustür aus zugänglich ist.
    public Cell? UseSpot(HouseItem item)=>UseCells(item).Where(reached.Contains).Select(c=>(Cell?)c).FirstOrDefault();  // ↳ Erster erreichbarer Platz an der Bedienseite für „Hingehen“.
    public HouseItem? Item(int id)=>Array.Find(Items??[],i=>i.Id==id);  // ↳ Aufgestelltes Stück über seine Kennung.
    public HouseItem? Stock(int id)=>Array.Find(Stored??[],i=>i.Id==id);  // ↳ Eingelagertes Stück über seine Kennung.
    public HouseItem? Owned(int id)=>Item(id)??Stock(id);  // ↳ Stück des Hauses, aufgestellt oder eingelagert.
    public HouseItem? ItemAt(Cell c,FurnitureMount mount)=>Furniture.LastOrDefault(i=>i.Kind.Mount==mount&&i.Covers(c));  // ↳ Stück einer Lage auf einer Zelle.
    public HouseItem? ItemOn(WallSide side)=>Furniture.FirstOrDefault(i=>i.Kind.Hangs&&i.Hook==side);  // ↳ Stück an einer Wandseite.
    public static (Cell At,int Facing) OnWall(WallSide side)=>(side.Facing,side.Wall.AlongX?(side.Front?0:2):(side.Front?1:3));  // ↳ Zelle und Richtung eines Wandstücks, das an dieser Seite hängt.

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
    [JsonIgnore] public string ShellSignature=>string.Join("|",Walls)+"#"+string.Join("|",Doors??[])+"#"+string.Join("|",Windows??[])+"#"+  // ↳ Kennung des Hauses ohne Einrichtung für das Hausmodell.
        string.Join("|",(Floors??[]).OrderBy(p=>p.Key,StringComparer.Ordinal).Select(p=>p.Key+"="+p.Value))+"#"+  // ↳ Böden in fester Reihenfolge, auch aus fremd geordneten Spielständen.
        string.Join("|",(Sides??[]).OrderBy(p=>p.Key,StringComparer.Ordinal).Select(p=>p.Key+"="+p.Value))+"#"+Roof+"#"+Form+"#"+Pitch+"#"+Ridge;  // ↳ Beläge, Deckung und Dachform gehören ebenso dazu.
    [JsonIgnore] public string FurnitureSignature=>string.Join("|",Furniture.Select(i=>$"{i.Id}:{i.Piece}:{i.X},{i.Z}:{i.Facing}:{i.Name?.Length}:{i.Name}"));  // ↳ Kennung der Einrichtung mit Namenslänge gegen Verwechslungen.
    [JsonIgnore] public string StoreSignature=>string.Join("|",Storage.Select(i=>$"{i.Id}:{i.Piece}:{i.Name?.Length}:{i.Name}"));  // ↳ Kennung des Möbellagers ohne die letzte Lage der Stücke.
    [JsonIgnore] public string Signature=>ShellSignature+"#"+FurnitureSignature+"#"+StoreSignature;  // ↳ Kennung des ganzen Zustands samt Möbellager.

    // Bearbeitung: Jeder Schritt liefert einen neuen Entwurf. Ungültige Eingaben lassen den Entwurf unverändert.
    sealed class Draft(HousePlan p)  // ↳ Veränderliche Zwischenform für einen Bearbeitungsschritt.
    {  // ↳ Beginn von Draft
        public readonly HashSet<WallKey> Walls=[..p.wallSet];  // ↳ Wandstücke.
        public readonly Dictionary<WallKey,HouseOpening> Openings=new(p.openings);  // ↳ Türen und Fenster.
        public readonly Dictionary<Cell,string> Floors=new(p.floorAt);  // ↳ Abweichende Böden.
        public readonly Dictionary<WallSide,string> Sides=new(p.sideAt);  // ↳ Abweichende Beläge.
        public string? Roof=p.Roof,Form=p.Form,Ridge=p.Ridge;public int? Pitch=p.Pitch;  // ↳ Abweichende Dachdeckung, Dachform, Richtung und Neigung.
        public readonly List<HouseItem> Items=[..p.Furniture];  // ↳ Aufgestellte Stücke.
        public readonly List<HouseItem> Stored=[..p.Storage];  // ↳ Eingelagerte Stücke.
        public void Remove(WallKey w){Walls.Remove(w);Openings.Remove(w);Sides.Remove(new(w,true));Sides.Remove(new(w,false));}  // ↳ Mit der Wand gehen ihre Öffnung und beide Beläge.
        public HousePlan Plan()=>new(Walls.Select(w=>w.Code).Order(StringComparer.Ordinal).ToArray(),  // ↳ Kanonische Reihenfolge der Wände.
            Codes(HouseOpening.Door),Codes(HouseOpening.Window),  // ↳ Türen und Fenster getrennt.
            Floors.Count==0?null:Floors.OrderBy(p=>p.Key.Z).ThenBy(p=>p.Key.X).ToDictionary(p=>CellCode(p.Key),p=>p.Value),  // ↳ Böden in Lesereihenfolge.
            Sides.Count==0?null:Sides.Select(p=>(Key:p.Key.Code,p.Value)).OrderBy(p=>p.Key,StringComparer.Ordinal).ToDictionary(p=>p.Key,p=>p.Value),Roof,  // ↳ Beläge in fester Reihenfolge.
            Items.Count==0?null:Items.OrderBy(i=>i.Id).ToArray(),Stored.Count==0?null:Stored.OrderBy(i=>i.Id).ToArray(),Form,Pitch,Ridge);  // ↳ Aufgestellte und eingelagerte Stücke nach Kennung, dazu die Dachform.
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
        bool flat=RoofKind.Flat;if(HouseCatalog.Find(flat?HouseCatalog.FlatRoofs:HouseCatalog.Roofs,id)==null)return this;  // ↳ Nur bekannte Deckungen, die zur Dachform passen.
        var d=new Draft(this){Roof=id==(flat?HouseCatalog.FlatRoof:HouseCatalog.Roof)?null:id};  // ↳ Die Vorgabe wird nicht gespeichert.
        return d.Plan();  // ↳ Neuer Entwurf.
    }  // ↳ Ende von WithRoof
    public HousePlan WithRoofForm(string id){  // ↳ Wechselt die Dachform (BP-021.33).
        var kind=RoofCatalog.Find(id);var was=RoofKind;if(kind==null)return this;  // ↳ Nur bekannte Formen.
        var d=new Draft(this){Form=id==RoofCatalog.Default?null:id};  // ↳ Die Vorgabe wird nicht gespeichert.
        if(kind.Flat)d.Pitch=null;  // ↳ Das Flachdach hat keine Neigung, Steildächer behalten ihre Stufe.
        if(kind.Turn!=was.Turn)d.Ridge=null;  // ↳ Eine andere Art der Richtung beginnt bei ihrer Vorgabe.
        if(kind.Flat!=was.Flat)d.Roof=null;  // ↳ Zwischen Steil- und Flachdach gilt die Vorgabedeckung der neuen Art.
        return d.Plan();  // ↳ Neuer Entwurf.
    }  // ↳ Ende von WithRoofForm
    public HousePlan WithPitch(int step){  // ↳ Neigungsstufe 0 bis 2 eines Steildachs.
        if(RoofKind.Flat||step is <0 or >2)return this;  // ↳ Flachdach und unbekannte Stufen ändern nichts.
        var d=new Draft(this){Pitch=step==RoofCatalog.Middle?null:step};  // ↳ Die Mitte wird nicht gespeichert.
        return d.Plan();  // ↳ Neuer Entwurf.
    }  // ↳ Ende von WithPitch
    public HousePlan WithRidge(string id){  // ↳ Firstrichtung oder hohe Seite.
        var turns=RoofCatalog.Turns(RoofKind);if(!turns.Contains(id))return this;  // ↳ Nur Richtungen, die die Form kennt.
        var d=new Draft(this){Ridge=id==turns[0]?null:id};  // ↳ Die Vorgabe wird nicht gespeichert.
        return d.Plan();  // ↳ Neuer Entwurf.
    }  // ↳ Ende von WithRidge
    public HousePlan Tidied(){  // ↳ Entfernt Böden außerhalb der Räume vor dem Bau.
        if(Tidy)return this;  // ↳ Nichts zu entfernen.
        var d=new Draft(this);foreach(var c in floorAt.Keys)if(!Inside(c))d.Floors.Remove(c);  // ↳ Nur Böden in Räumen bleiben.
        return d.Plan();  // ↳ Gebaut wird nur, was zu sehen ist.
    }  // ↳ Ende von Tidied
    public bool Same(HousePlan other)=>Signature==other.Signature;  // ↳ Ob zwei Entwürfe dasselbe Haus beschreiben.

    // Einrichten: Aufstellen, Umsetzen, Drehen, Umfärben, Umbenennen, Einlagern und Verkaufen. Ein ungültiger Schritt lässt den Entwurf
    // unverändert und nennt den Grund. Was auf einer Ablage steht, wandert mit seinem Möbel, auch ins Möbellager. Wird das Möbel
    // verkauft, kommt es ins Möbellager. Ein Stück aus dem Lager wird wie beim Umsetzen an seinen neuen Platz gestellt.
    public HousePlan WithItem(string code,Cell at,int facing,out string reason){  // ↳ Stellt ein neues Stück auf.
        if(!FurnitureCatalog.TryParse(code,out _,out _)){reason="Dieses Stück gibt es nicht.";return this;}  // ↳ Nur Katalogstücke.
        if(Furniture.Count+Storage.Count>=FurnitureCatalog.MaxItems){reason=$"Höchstens {FurnitureCatalog.MaxItems} Stücke in einem Haus samt Möbellager.";return this;}  // ↳ Obergrenze.
        int id=AllItems.Select(i=>i.Id).DefaultIfEmpty(0).Max()+1;  // ↳ Neue Kennung hinter der höchsten im Haus und im Lager.
        return Put(new HouseItem(id,code,at.X,at.Z,((facing%4)+4)%4),out reason);  // ↳ Prüfen und einsetzen.
    }  // ↳ Ende von WithItem
    public HousePlan Moved(int id,Cell at,int facing,out string reason){  // ↳ Setzt ein Stück um, dreht es oder stellt es aus dem Möbellager auf, kostenlos.
        if(Owned(id) is not {} old){reason="Dieses Stück steht nicht mehr im Entwurf.";return this;}  // ↳ Kennung muss stimmen.
        facing=((facing%4)+4)%4;  // ↳ Richtung 0 bis 3.
        if(old.Kind.Hangs&&Item(id)!=null&&facing!=OnWall(old.Hook).Facing&&at==old.At){reason=old.Label+": Dreht sich mit der Wand. Setze das Stück an eine andere Wand.";return this;}  // ↳ Hängendes zeigt immer in den Raum.
        return Put(old with{X=at.X,Z=at.Z,Facing=facing},out reason);  // ↳ Prüfen und einsetzen.
    }  // ↳ Ende von Moved
    public HousePlan Turned(int id,out string reason){  // ↳ Eine Vierteldrehung am Platz, von oben gesehen gegen den Uhrzeigersinn.
        if(Item(id) is not {} item){reason=Stock(id)!=null?"Das Stück liegt im Möbellager. Stelle es zuerst auf.":"Dieses Stück steht nicht mehr im Entwurf.";return this;}  // ↳ Nur aufgestellte Stücke drehen sich am Platz.
        return Moved(id,item.At,item.Facing+1,out reason);  // ↳ Gleiche Zelle, nächste Richtung.
    }  // ↳ Ende von Turned
    public HousePlan Recoloured(int id,string shade,out string reason){  // ↳ Wechselt die Variante eines Stücks.
        if(Item(id) is not {} old){reason="Dieses Stück steht nicht mehr im Entwurf.";return this;}  // ↳ Kennung muss stimmen.
        string code=old.Kind.Id+"."+shade;  // ↳ Gleiches Stück in anderer Farbe.
        if(!FurnitureCatalog.TryParse(code,out _,out _)){reason="Diese Variante gibt es nicht.";return this;}  // ↳ Nur Varianten der Farbreihe.
        return Put(old with{Piece=code},out reason);  // ↳ Lage bleibt.
    }  // ↳ Ende von Recoloured
    public HousePlan Renamed(int id,string? name,out string reason){  // ↳ Gibt einem Stück einen eigenen Namen oder nimmt ihn zurück.
        if(Item(id) is not {} old){reason="Dieses Stück steht nicht mehr im Entwurf.";return this;}  // ↳ Kennung muss stimmen.
        string? clean=string.IsNullOrWhiteSpace(name)?null:SiteMark.Canonical(name);  // ↳ Dieselben Regeln wie für Kennzeichen.
        if(!string.IsNullOrWhiteSpace(name)&&clean==null){reason=$"Wähle einen einzeiligen Namen mit 1 bis {SiteMark.MaxLength} Zeichen ohne Steuerzeichen oder senkrechten Strich.";return this;}  // ↳ Ungültige Eingabe, Wortlaut wie bei Kennzeichen.
        if(clean==old.Kind.Name)clean=null;  // ↳ Der Katalogname wird nicht gespeichert.
        reason="";var d=new Draft(this);d.Items[d.Items.FindIndex(i=>i.Id==id)]=old with{Name=clean};return d.Plan();  // ↳ Name ändert keine Lage.
    }  // ↳ Ende von Renamed
    public HousePlan WithoutItem(int id){  // ↳ Verkauft ein Stück beim Bestätigen. Was auf seiner Ablage steht, kommt ins Möbellager (BP-021.37).
        if(Owned(id) is not {} old)return this;  // ↳ Nichts zu verkaufen.
        var d=new Draft(this);var shelf=Carried(old);  // ↳ Ablagestücke des Möbels, im Lager keine.
        d.Items.RemoveAll(i=>i.Id==id||shelf.Contains(i));d.Stored.RemoveAll(i=>i.Id==id);d.Stored.AddRange(shelf);  // ↳ Das Stück verlässt den Entwurf, die Ablagestücke bleiben im Haus.
        return d.Plan();  // ↳ Neuer Entwurf.
    }  // ↳ Ende von WithoutItem
    public HousePlan Stowed(int id,out string reason){  // ↳ Räumt ein aufgestelltes Stück samt Ablagestücken ins Möbellager, kostenlos (BP-021.37).
        if(Item(id) is not {} old){reason=Stock(id)!=null?"Das Stück liegt schon im Möbellager.":"Dieses Stück steht nicht mehr im Entwurf.";return this;}  // ↳ Nur Aufgestelltes.
        var d=new Draft(this);var shelf=Carried(old);  // ↳ Was auf dem Möbel steht, geht mit.
        d.Items.RemoveAll(i=>i.Id==id||shelf.Contains(i));d.Stored.Add(old);d.Stored.AddRange(shelf);  // ↳ Lage bleibt als Vorgabe für das Wiederaufstellen.
        reason="";return d.Plan();  // ↳ Neuer Entwurf.
    }  // ↳ Ende von Stowed
    HouseItem[] Carried(HouseItem item)=>Item(item.Id)!=null&&item.Kind is {Stands:true,Shelf:>0}?Furniture.Where(i=>i.Kind.Mount==FurnitureMount.Surface&&item.Covers(i.At)).ToArray():[];  // ↳ Ablagestücke eines aufgestellten Möbels.
    HousePlan Put(HouseItem item,out string reason){  // ↳ Prüft ein Stück an neuer Lage und nimmt Ablagestücke mit.
        var old=Item(item.Id);var d=new Draft(this);  // ↳ Bisherige Fassung des Stücks, null für Neues und Eingelagertes.
        var carried=old!=null?Carried(old):[];  // ↳ Was auf dem Möbel steht, ein Stück aus dem Lager trägt nichts.
        d.Items.RemoveAll(i=>i.Id==item.Id||carried.Contains(i));d.Stored.RemoveAll(i=>i.Id==item.Id);d.Items.Add(item);  // ↳ Möbel an neuer Lage, aus dem Lager genommen, Ablagestücke kurz herausgenommen.
        var moved=carried.Select(c=>{var (u,v)=old!.Local(c.At);var at=item.Spot(u,v);return c with{X=at.X,Z=at.Z,Facing=((c.Facing-old.Facing+item.Facing)%4+4)%4};}).ToArray();  // ↳ Gleiche Stelle auf der Ablage, mitgedreht.
        var plan=d.Plan();reason=plan.Fits(item);if(reason!="")return this;  // ↳ Das Möbel selbst muss passen.
        foreach(var c in moved){reason=plan.Fits(c);if(reason!="")return this;var next=new Draft(plan);next.Items.Add(c);plan=next.Plan();}  // ↳ Dann jedes mitgenommene Stück.
        return plan;  // ↳ Neuer Entwurf.
    }  // ↳ Ende von Put

    // Kosten gegenüber dem gebauten Stand. Abriss kostet nichts und bringt nichts zurück. Verkaufte Möbel bringen den halben Katalogpreis.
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
            area+=Math.Min(GableOver(side),GableBefore(built,side));  // ↳ Der schon gebaute Teil eines Giebels trägt denselben Belag, ein neuer Teil zahlt ihn bei den Giebeln (BP-021.33).
            coverArea+=area;coverCost+=area*price;  // ↳ Preis je m² Belag.
        }  // ↳ Ende der Wandseiten.
        bool reroof=built.Cells.Count>0&&(built.RoofMaterial!=RoofMaterial||built.RoofKind.Id!=RoofKind.Id||built.RoofStep!=RoofStep||built.RoofRidge!=RoofRidge);  // ↳ Neue Deckung, Form, Neigung oder Richtung betrifft das ganze Dach.
        int roofArea=Cells.Count(c=>reroof||!built.Inside(c));  // ↳ Sonst nur neu überdachte Fläche.
        decimal roofCost=roofArea*decimal.Round(HouseCatalog.Roofing(RoofMaterial)!.Price*RoofKind.Rate(RoofStep),2);  // ↳ Preis je m² Grundfläche mit dem Faktor von Form und Neigung, Walmdach mittel wie bisher.
        decimal gableArea=0,gableCost=0;  // ↳ Neue Giebelfläche mit Mauerwerk und Belag.
        if(RoofKind.Gables)foreach(var side in RoofModel.Gables.Keys){  // ↳ Jede Außenseite mit Giebel, Walm- und Flachdach rechnen kein Dachfeld.
            decimal now=RoofModel.GableAt(side),before=GableBefore(built,side);  // ↳ Giebel jetzt und im gebauten Haus.
            if(now<=before)continue;  // ↳ Ein kleinerer oder gleicher Giebel kostet nichts und bringt nichts zurück.
            gableArea+=now-before;gableCost+=(now-before)*(RoofCatalog.GablePrice+HouseCatalog.Find(HouseCatalog.Coverings,SideAt(side))!.Price);  // ↳ Mauerwerk mit Grundputz und der Fassadenbelag der Seite.
        }  // ↳ Ende der Giebel.
        int pieces=0,moved=0,stowed=0,sold=0;decimal pieceCost=0,refund=0;  // ↳ Einrichtung: neue und umgefärbte Stücke kosten, Umstellen und Einlagern nicht (BP-021.36, 021.37).
        foreach(var item in AllItems){  // ↳ Jedes Stück im Entwurf, aufgestellt oder eingelagert.
            var was=built.Owned(item.Id);  // ↳ Gleiches Stück im gebauten Haus oder in seinem Lager.
            if(was==null||was.Piece!=item.Piece){pieces++;pieceCost+=item.Kind.Price;continue;}  // ↳ Neu oder neue Variante kostet den Katalogpreis.
            bool placed=Item(item.Id)!=null,stood=built.Item(item.Id)!=null;  // ↳ Wo das Stück jetzt ist und wo es war.
            if(stood&&!placed)stowed++;else if(placed?!stood||was!=item:was.Name!=item.Name)moved++;  // ↳ Eingelagert, aus dem Lager aufgestellt, umgestellt, gedreht oder umbenannt.
        }  // ↳ Ende der Stücke.
        foreach(var was in SoldFrom(built)){sold++;refund+=FurnitureCatalog.Resale(was.Kind);}  // ↳ Verkaufte oder durch ein anderes Stück ersetzte Möbel bringen den halben Katalogpreis.
        return new(walls,removed,doors,windows,floorArea,floorCost,coverArea,decimal.Round(coverCost,2),roofArea,roofCost,pieces,pieceCost,moved,sold,refund,stowed,gableArea,decimal.Round(gableCost,2));  // ↳ Beträge auf ganze Cent.
    }  // ↳ Ende von Bill
    public decimal GableOver(WallSide side)=>RoofKind.Gables?RoofModel.GableAt(side):0;  // ↳ Giebelfläche über einer Außenseite, ohne Giebelform ohne Rechnung.
    static decimal GableBefore(HousePlan built,WallSide side)=>built.HasWall(side.Wall)&&built.Outer(side)?built.GableOver(side):0;  // ↳ Giebelfläche derselben Außenseite im gebauten Haus.
    public IEnumerable<HouseItem> SoldFrom(HousePlan? built)=>(built??Empty).AllItems.Where(was=>Owned(was.Id) is not {} now||now.Kind.Id!=was.Kind.Id);  // ↳ Stücke des gebauten Hauses, die mit diesem Entwurf verkauft werden.
}  // ↳ Ende von HousePlan
