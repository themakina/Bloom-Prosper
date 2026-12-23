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
// Stufe 5 (BP-021.31) ergänzt bis zu zwei Obergeschosse mit Treppen aus TalCore/HouseStairs.cs. Jedes Geschoss hat eigene Wände,
// Öffnungen und Beläge, Räume werden über alle Geschosse gezählt. Neue Wohnfläche oben kostet die Decke darunter, das Dach liegt
// auf dem obersten Geschoss, frei liegende Decken darunter tragen ein Flachdach. Wegnetz und Bauplatz sehen nur das Erdgeschoss.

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
    public const int MaxWalls=640,MaxCells=400,MaxSpan=24;  // ↳ Höchstens 24 × 24 m und 400 m² Wohnfläche je Geschoss.
    public const int MaxStoreys=3;public const float Storey=2.9f;public const decimal SlabPrice=9m;  // ↳ Erdgeschoss und zwei Obergeschosse, 2,90 m je Geschoss samt Decke, Decke je m² (BP-021.31).
    static readonly string[] storeyNames=["Erdgeschoss","Obergeschoss","2. Obergeschoss"],inStorey=["im Erdgeschoss","im Obergeschoss","im zweiten Obergeschoss"];  // ↳ Namen für Fenster und Meldungen.
    public static string StoreyName(int level)=>storeyNames[Math.Clamp(level,0,MaxStoreys-1)];  // ↳ Name eines Geschosses für Fenster und Karten.
    public static string InStorey(int level)=>inStorey[Math.Clamp(level,0,MaxStoreys-1)];  // ↳ „im Obergeschoss“ für Meldungen.
    public static HouseMaterial? Find(HouseMaterial[] list,string? id)=>Array.Find(list,m=>m.Id==id);  // ↳ Unbekannte Kennungen ergeben null.
    public static string Name(HouseMaterial[] list,string id)=>Find(list,id)?.Name??id;  // ↳ Anzeigename eines Belags.
    public static int RangeIndex(HouseRange[] ranges,string id)=>Math.Max(0,Array.FindIndex(ranges,r=>id.StartsWith(r.Id+".",StringComparison.Ordinal)));  // ↳ Art eines Belags für die Auswahl, Unbekanntes zeigt die erste Art.
    public static int ShadeIndex(HouseRange range,string id)=>Math.Max(0,Array.FindIndex(range.Shades,s=>range.Id+"."+s.Id==id));  // ↳ Farbton innerhalb der gewählten Art.
    public static string Switch(HouseRange range,string id)=>range.Id+"."+(Array.Find(range.Shades,s=>id.EndsWith("."+s.Id,StringComparison.Ordinal))??range.Shades[0]).Id;  // ↳ Beim Wechsel der Art bleibt ein gleichnamiger Farbton erhalten, sonst gilt der erste.
}  // ↳ Ende von HouseCatalog

/// <summary>Kosten eines Entwurfs gegenüber dem gebauten Stand. Nur Geändertes kostet (BP-021.27).</summary>
public sealed record HouseBill(int Walls,int Removed,int Doors,int Windows,int FloorArea,decimal FloorCost,decimal CoverArea,decimal CoverCost,int RoofArea,decimal RoofCost,  // ↳ Mengen und Beträge je Posten.
    int Pieces=0,decimal PieceCost=0,int Moved=0,int Sold=0,decimal Refund=0,int Stowed=0,decimal GableArea=0,decimal GableCost=0,  // ↳ Neue oder umgefärbte Stücke mit Preis, umgestellte kostenlos (BP-021.36), verkaufte mit Rückkauf, eingelagerte kostenlos (BP-021.37), neue Giebelfläche (BP-021.33).
    int SlabArea=0,decimal SlabCost=0,int Stairs=0,decimal StairCost=0,int StairsRemoved=0)  // ↳ Neue Decken unter Obergeschossen, neue und abgebaute Treppen (BP-021.31).
{  // ↳ Beginn von HouseBill
    public decimal WallCost=>Walls*HouseCatalog.WallPrice;  // ↳ Neue Wandmeter mit Grundputz.
    public decimal OpeningCost=>Doors*HouseCatalog.DoorPrice+Windows*HouseCatalog.WindowPrice;  // ↳ Neue oder getauschte Türen und Fenster.
    public decimal Total=>WallCost+OpeningCost+FloorCost+CoverCost+RoofCost+GableCost+SlabCost+StairCost+PieceCost;  // ↳ Gesamtbetrag des Umbaus samt Giebeln, Decken, Treppen und Einrichtung, ohne Rückkauf.
    public decimal Net=>Total-Refund;  // ↳ Was die Kasse nach Kauf und Rückkauf zusammen verliert, negativ bei mehr Rückkauf als Kauf.
    public bool Changes=>Shell||Pieces+Moved+Sold+Stowed>0;  // ↳ Ob der Entwurf überhaupt etwas ändert, am Haus oder an der Einrichtung.
    public bool Shell=>Walls+Removed+Doors+Windows+FloorArea+RoofArea+SlabArea+Stairs+StairsRemoved>0||CoverArea>0||GableArea>0;  // ↳ Ob sich am Haus selbst etwas ändert, auch an Decken und Treppen.
}  // ↳ Ende von HouseBill

/// <summary>Grundriss eines Eigenheims. Unveränderlich: jede Bearbeitung liefert einen neuen Entwurf, das trägt Rücknahme und Wiederholung.</summary>
/// <remarks>Die Felder Walls bis Sides beschreiben das Erdgeschoss, Upper die Obergeschosse (BP-021.31). Möbel und Treppen
/// stehen in einer Liste je Art und tragen ihr Geschoss selbst. Raumnummern zählen über alle Geschosse von unten nach oben.
/// Abfragen ohne Geschoss meinen das Erdgeschoss, so bleiben Wegnetz, Bauplatz und ältere Aufrufer unverändert.</remarks>
public sealed partial class HousePlan  // ↳ Gemeinsame Quelle für Kern, Proben, Vorschau und 3D-Modell, Wohnen in HomeLife.cs.
{  // ↳ Beginn von HousePlan
    [JsonInclude] public string[] Walls {get;private init;}  // ↳ Wandstücke des Erdgeschosses in kanonischer Reihenfolge.
    [JsonInclude,JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string[]? Doors {get;private init;}  // ↳ Wandstücke mit Tür.
    [JsonInclude,JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string[]? Windows {get;private init;}  // ↳ Wandstücke mit Fenster.
    [JsonInclude,JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Dictionary<string,string>? Floors {get;private init;}  // ↳ Abweichende Böden je Zelle „x,z“.
    [JsonInclude,JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Dictionary<string,string>? Sides {get;private init;}  // ↳ Abweichende Beläge je Wandseite.
    [JsonInclude,JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? Roof {get;private init;}  // ↳ Abweichende Dachdeckung.
    [JsonInclude,JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public HouseItem[]? Items {get;private init;}  // ↳ Aufgestellte Stücke aller Geschosse nach Kennung geordnet (BP-021.28).
    [JsonInclude,JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public HouseItem[]? Stored {get;private init;}  // ↳ Eingelagerte Stücke nach Kennung geordnet (BP-021.37).
    [JsonInclude,JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? Form {get;private init;}  // ↳ Abweichende Dachform (BP-021.33).
    [JsonInclude,JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public int? Pitch {get;private init;}  // ↳ Abweichende Neigungsstufe 0 oder 2.
    [JsonInclude,JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? Ridge {get;private init;}  // ↳ Abweichende Firstrichtung oder hohe Seite.
    [JsonInclude,JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public HouseStorey[]? Upper {get;private init;}  // ↳ Obergeschosse von unten nach oben (BP-021.31).
    [JsonInclude,JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public HouseStair[]? Stairs {get;private init;}  // ↳ Treppen aller Geschosse in fester Reihenfolge (BP-021.31).

    // Ein Geschoss im Speicher: Wände, Öffnungen, Räume, Beläge, gesperrte Zellen und Laufwege.
    sealed class Storey  // ↳ Je Geschoss ein Satz, das Erdgeschoss zuerst.
    {  // ↳ Beginn von Storey
        public readonly HashSet<WallKey> Walls=[];  // ↳ Wandstücke.
        public readonly Dictionary<WallKey,HouseOpening> Openings=[];  // ↳ Türen und Fenster je Wandstück.
        public readonly Dictionary<Cell,int> RoomOf=[];  // ↳ Raumnummer jeder umschlossenen Zelle, über alle Geschosse gezählt.
        public readonly Dictionary<Cell,string> FloorAt=[];  // ↳ Abweichende Böden, auch für gerade nicht umschlossene Zellen eines Entwurfs.
        public readonly Dictionary<WallSide,string> SideAt=[];  // ↳ Abweichende Wandbeläge.
        public readonly HashSet<Cell> Blocked=[],Swing=[],Steps=[],Holes=[],Landings=[];  // ↳ Gesperrte Zellen, Plätze an Türen, Treppen, offene Decke über Treppen sowie Antritte und Austritte.
        public readonly Dictionary<Cell,int> Reached=[];  // ↳ Von der Haustür erreichbare Zellen mit der Weglänge in Metern.
        public Cell[] Cells=[];  // ↳ Wohnfläche in Lesereihenfolge von Nord nach Süd.
    }  // ↳ Ende von Storey
    static readonly Storey Missing=new();  // ↳ Leeres Geschoss für Abfragen über dem Haus, wird nie verändert.
    readonly Storey[] storeys=[new()];  // ↳ Mindestens das Erdgeschoss, auch bei einem ungültigen Spielstand.
    readonly List<Cell[]> rooms=[];  // ↳ Zellen je Raum in Lesereihenfolge, Geschoss für Geschoss.
    readonly List<int> roomLevel=[];  // ↳ Geschoss je Raum.
    readonly Dictionary<(int Level,Cell Cell),(int Level,Cell Cell)> cameFrom=[];  // ↳ Vorgänger auf dem kürzesten Weg von der Haustür, für Treppenwege.
    Storey Ground=>storeys[0];  // ↳ Erdgeschoss.
    Storey On(int level)=>level>=0&&level<storeys.Length?storeys[level]:Missing;  // ↳ Geschoss oder ein leeres für fehlende.

    [JsonIgnore] public IReadOnlyCollection<WallKey> WallKeys=>Ground.Walls;  // ↳ Wandstücke des Erdgeschosses für Darstellung und Wegnetz.
    public IReadOnlyCollection<WallKey> WallsOn(int level)=>On(level).Walls;  // ↳ Wandstücke eines Geschosses.
    [JsonIgnore] public IReadOnlyDictionary<WallKey,HouseOpening> Openings=>Ground.Openings;  // ↳ Türen und Fenster des Erdgeschosses.
    public IReadOnlyDictionary<WallKey,HouseOpening> OpeningsOn(int level)=>On(level).Openings;  // ↳ Türen und Fenster eines Geschosses.
    [JsonIgnore] public IReadOnlyList<Cell> Cells=>Ground.Cells;  // ↳ Wohnfläche des Erdgeschosses, zugleich die Grundfläche des Hauses.
    public IReadOnlyList<Cell> CellsOn(int level)=>On(level).Cells;  // ↳ Wohnfläche eines Geschosses.
    [JsonIgnore] public int Levels=>storeys.Length;  // ↳ Geschosse im Entwurf samt Erdgeschoss.
    [JsonIgnore] public int TopLevel {get;}  // ↳ Oberstes Geschoss mit Räumen, darauf liegt das Dach.
    [JsonIgnore] public int Area=>storeys.Sum(s=>s.Cells.Length);  // ↳ Wohnfläche aller Geschosse in m².
    [JsonIgnore] public int RoomCount=>rooms.Count;  // ↳ Zahl der geschlossenen Räume in allen Geschossen.
    public int RoomLevel(int room)=>roomLevel[room];  // ↳ Geschoss eines Raums.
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
    [JsonIgnore] public HouseRoof RoofModel=>roofModel??=new(this);  // ↳ Dach über dem obersten Geschoss mit Räumen, einmal je Grundriss gerechnet.
    HouseRoof? roofModel;HouseRoof[]? roofs;  // ↳ Erst bei Bedarf gerechnet.
    [JsonIgnore] public IReadOnlyList<HouseRoof> Roofs=>roofs??=[RoofModel,..Terraces()];  // ↳ Dach und Flachdächer über frei liegenden Decken unterer Geschosse.
    [JsonIgnore] public string TerraceMaterial=>RoofKind.Flat?RoofMaterial:HouseCatalog.FlatRoof;  // ↳ Deckung der Flachdächer unter dem Dach, beim Flachdach dieselbe.
    public IReadOnlyList<Cell> ExposedOn(int level)=>level>=TopLevel?[]:On(level).Cells.Where(c=>!On(level+1).RoomOf.ContainsKey(c)).ToArray();  // ↳ Zellen eines unteren Geschosses ohne Raum darüber.
    IEnumerable<HouseRoof> Terraces(){for(int l=0;l<TopLevel;l++)if(ExposedOn(l) is {Count:>0} open)yield return HouseRoof.Terrace(open,l*HouseCatalog.Storey);}  // ↳ Je unterem Geschoss ein Flachdach mit Attika.
    public float RoofHeight(float x,float z){  // ↳ Höhe der Deckung über einem Hofpunkt für das Kleinklima, das höchste Dach über dem Punkt.
        float best=float.MinValue;foreach(var r in Roofs)if(r.Covers(x,z))best=Math.Max(best,r.Height(x,z));  // ↳ Dach und Flachdächer, die den Punkt decken.
        return best>float.MinValue?best:RoofModel.Height(x,z);  // ↳ Außerhalb aller Dächer wie bisher das Feld des Dachs, beim einstöckigen Haus also unverändert.
    }  // ↳ Ende von RoofHeight

    [JsonIgnore] public IReadOnlyList<HouseItem> Furniture=>Items??[];  // ↳ Aufgestellte Stücke aller Geschosse, leer ohne Einrichtung.
    public IEnumerable<HouseItem> FurnitureOn(int level)=>Furniture.Where(i=>i.Level==level);  // ↳ Aufgestellte Stücke eines Geschosses.
    [JsonIgnore] public IReadOnlyList<HouseItem> Storage=>Stored??[];  // ↳ Eingelagerte Stücke, leer bei leerem Möbellager (BP-021.37).
    [JsonIgnore] public IEnumerable<HouseItem> AllItems=>Furniture.Concat(Storage);  // ↳ Alles, was zum Haus gehört, für Abrechnung und Rückkauf.
    [JsonIgnore] public IReadOnlyCollection<Cell> Blocked=>Ground.Blocked;  // ↳ Gesperrte Zellen des Erdgeschosses für das Wegnetz: stehende Möbel und Treppen.
    public IReadOnlyCollection<Cell> BlockedOn(int level)=>On(level).Blocked;  // ↳ Gesperrte Zellen eines Geschosses samt Treppenöffnungen.
    [JsonIgnore] public IReadOnlyCollection<Cell> Swing=>Ground.Swing;  // ↳ Plätze beiderseits jeder Tür im Erdgeschoss, die frei bleiben.
    public IReadOnlyCollection<Cell> SwingOn(int level)=>On(level).Swing;  // ↳ Plätze an Türen eines Geschosses.
    public IReadOnlyCollection<Cell> LandingsOn(int level)=>On(level).Landings;  // ↳ Antritte und Austritte eines Geschosses, die frei bleiben.
    public IReadOnlyCollection<Cell> HolesOn(int level)=>On(level).Holes;  // ↳ Offene Decke über Treppen des Geschosses darunter.
    [JsonIgnore] public IReadOnlyList<HouseStair> Flights=>Stairs??[];  // ↳ Alle Treppen, leer ohne Treppe.
    public IEnumerable<HouseStair> StairsOn(int level)=>Flights.Where(s=>s.Level==level);  // ↳ Treppen, die in diesem Geschoss stehen.
    public HouseStair? StairAt(Cell c,int level)=>Flights.FirstOrDefault(s=>s.Level==level&&s.Covers(c));  // ↳ Treppe auf einer Zelle eines Geschosses.
    public static HousePlan Empty=>new([]);  // ↳ Leerer Entwurf ohne Wände.

    [JsonConstructor]  // ↳ Der Spielstand liefert nur die Eingaben, alles Übrige wird neu berechnet.
    public HousePlan(string[] walls,string[]? doors=null,string[]? windows=null,Dictionary<string,string>? floors=null,Dictionary<string,string>? sides=null,string? roof=null,HouseItem[]? items=null,HouseItem[]? stored=null,  // ↳ Liest einen Grundriss aus Spielstand oder Bearbeitung.
        string? form=null,int? pitch=null,string? ridge=null,HouseStorey[]? upper=null,HouseStair[]? stairs=null)  // ↳ Dachform, Neigung und Richtung nur bei Abweichung (BP-021.33), Obergeschosse und Treppen nur, wenn es sie gibt (BP-021.31).
    {  // ↳ Beginn des Konstruktors
        Walls=walls??[];Doors=doors is {Length:>0}?doors:null;Windows=windows is {Length:>0}?windows:null;  // ↳ Leere Listen werden nicht gespeichert.
        Floors=floors is {Count:>0}?floors:null;Sides=sides is {Count:>0}?sides:null;Roof=roof;Items=items is {Length:>0}?items:null;  // ↳ Nur Abweichungen von den Vorgaben und vorhandene Stücke.
        Stored=stored is {Length:>0}?stored:null;  // ↳ Ein leeres Möbellager wird nicht gespeichert.
        Form=form;Pitch=pitch;Ridge=ridge;  // ↳ Dachform wie gelesen, geprüft wird weiter unten.
        Upper=upper is {Length:>0}?upper:null;Stairs=stairs is {Length:>0}?stairs:null;  // ↳ Ohne Obergeschoss und Treppe steht nichts davon im Spielstand.
        Problem="Ungültiger Grundriss.";  // ↳ Gilt, bis alle Angaben geprüft sind.
        if(Upper is {} ups&&(ups.Length>HouseCatalog.MaxStoreys-1||ups.Any(u=>u?.Walls==null)))return;  // ↳ Höchstens zwei Obergeschosse, jedes mit Wandliste.
        storeys=[new(),..(Upper??[]).Select(_=>new Storey())];  // ↳ Ein Satz je Geschoss im Spielstand.
        if(!ReadStorey(Ground,Walls,Doors,Windows,Floors,Sides))return;  // ↳ Erdgeschoss wie bisher.
        for(int l=1;l<storeys.Length;l++){var u=Upper![l-1];if(!ReadStorey(storeys[l],u.Walls,u.Doors,u.Windows,u.Floors,u.Sides))return;}  // ↳ Jedes Obergeschoss nach denselben Regeln.
        if(Form!=null&&(Form==RoofCatalog.Default||RoofCatalog.Find(Form)==null))return;  // ↳ Nur bekannte, abweichende Dachformen.
        var roofKind=RoofKind;var turns=RoofCatalog.Turns(roofKind);  // ↳ Form und ihre Richtungen.
        if(Pitch!=null&&(roofKind.Flat||Pitch is not (0 or 2)))return;  // ↳ Gespeichert wird nur eine abweichende Stufe eines Steildachs.
        if(Ridge!=null&&(turns.Length==0||Ridge==turns[0]||!turns.Contains(Ridge)))return;  // ↳ Nur eine abweichende Richtung, die die Form kennt.
        if(Roof!=null&&(Roof==(roofKind.Flat?HouseCatalog.FlatRoof:HouseCatalog.Roof)||HouseCatalog.Find(roofKind.Flat?HouseCatalog.FlatRoofs:HouseCatalog.Roofs,Roof)==null))return;  // ↳ Die Vorgabe wird nicht gespeichert, Deckungen passen zu Steil- oder Flachdach.
        if(Furniture.Count+Storage.Count>FurnitureCatalog.MaxItems)return;  // ↳ Begrenzt die Arbeit beim Laden, aufgestellt und eingelagert zusammen.
        if(!Sound(Furniture)||!Sound(Storage)||Storage.Any(s=>Item(s.Id)!=null))return;  // ↳ Gültige Stücke und keine Kennung zugleich im Haus und im Lager.
        if(Furniture.Any(i=>i.Level<0||i.Level>=storeys.Length)||Storage.Any(i=>i.Level is <0 or >=HouseCatalog.MaxStoreys))return;  // ↳ Möbel stehen in vorhandenen Geschossen, eingelagerte behalten ein mögliches Geschoss.
        if(!SoundStairs())return;  // ↳ Lesbare, geordnete Treppen in vorhandenen Geschossen.
        int last=storeys.Length-1;  // ↳ Oberstes Geschoss im Spielstand.
        if(last>0&&storeys[last].Walls.Count==0&&!Furniture.Any(i=>i.Level==last)&&!Flights.Any(s=>s.Level==last))return;  // ↳ Ein leeres oberstes Geschoss ohne Inhalt wird nicht gespeichert.
        for(int l=0;l<storeys.Length;l++)FindRooms(l);  // ↳ Räume aus den geschlossenen Umrissen, Geschoss für Geschoss.
        foreach(var s in storeys)s.Cells=s.RoomOf.Keys.OrderBy(c=>c.Z).ThenBy(c=>c.X).ToArray();  // ↳ Wohnfläche je Geschoss in fester Reihenfolge.
        for(int l=storeys.Length-1;l>0;l--)if(storeys[l].Cells.Length>0){TopLevel=l;break;}  // ↳ Das Dach liegt auf dem obersten Geschoss mit Räumen.
        if(Cells.Count>0){  // ↳ Nur mit Räumen gibt es eine Grundfläche.
            int x0=Cells.Min(c=>c.X),z0=Cells.Min(c=>c.Z);  // ↳ Nordwestliche Ecke.
            Anchor=new(x0,z0);Width=Cells.Max(c=>c.X)-x0+1;Depth=Cells.Max(c=>c.Z)-z0+1;  // ↳ Umgebendes Rechteck der Wohnfläche.
        }  // ↳ Ende der Grundfläche.
        Tidy=storeys.All(s=>s.FloorAt.Keys.All(s.RoomOf.ContainsKey));  // ↳ Ein gebautes Haus speichert in keinem Geschoss Böden außerhalb seiner Räume.
        FrontDoor=Ground.Openings.Where(p=>p.Value==HouseOpening.Door&&Outward(p.Key) is not null)  // ↳ Unter den Außentüren des Erdgeschosses gilt die südlichste als Haustür.
            .Select(p=>(WallKey?)p.Key).OrderByDescending(w=>Outward(w!.Value)!.Value.Z).ThenBy(w=>Outward(w!.Value)!.Value.X).ThenBy(w=>w!.Value.AlongX).FirstOrDefault();  // ↳ Bei gleicher Lage entscheidet die westlichere Tür.
        Door=FrontDoor is {} front?Outward(front)!.Value:Anchor;  // ↳ Laufpunkt vor der Haustür.
        foreach(var item in Furniture)if(item.Kind.Blocks)foreach(var c in item.Cells())storeys[item.Level].Blocked.Add(c);  // ↳ Stehende Möbel sperren ihre Zellen in ihrem Geschoss, leichte Sitze nicht.
        foreach(var s in storeys)foreach(var (wall,kind) in s.Openings)if(kind==HouseOpening.Door)foreach(var c in new[]{wall.Front,wall.Back})if(s.RoomOf.ContainsKey(c))s.Swing.Add(c);  // ↳ Beiderseits jeder Tür bleibt ein Platz frei.
        foreach(var st in Flights){  // ↳ Treppen belegen ihr Geschoss und öffnen die Decke darüber.
            var low=storeys[st.Level];var high=On(st.Level+1);bool above=st.Level+1<storeys.Length;  // ↳ Unteres und oberes Geschoss.
            foreach(var c in st.Cells()){low.Steps.Add(c);low.Blocked.Add(c);if(above){high.Holes.Add(c);high.Blocked.Add(c);}}  // ↳ Unten die Stufen, oben die Öffnung, beides nicht begehbar.
            low.Landings.Add(st.Foot);if(above)high.Landings.Add(st.Exit);  // ↳ Antritt und Austritt bleiben frei.
        }  // ↳ Ende der Treppen.
        Reach();  // ↳ Erreichbare Zellen für die Bedienseiten, über Treppen bis in die Obergeschosse.
        Problem=Check();  // ↳ Baufähigkeit des Entwurfs.
    }  // ↳ Ende des Konstruktors

    // Liest Wände, Öffnungen und Beläge eines Geschosses. Gleiche Regeln für Erd- und Obergeschoss.
    static bool ReadStorey(Storey s,string[] walls,string[]? doors,string[]? windows,Dictionary<string,string>? floors,Dictionary<string,string>? sides){  // ↳ false bei ungültigen Angaben.
        if(walls.Length>HouseCatalog.MaxWalls||walls.Any(w=>w==null))return false;  // ↳ Begrenzt die Arbeit beim Laden fremder Spielstände.
        foreach(var code in walls)if(!WallKey.TryParse(code,out var wall)||!wall.Inside||!s.Walls.Add(wall))return false;  // ↳ Doppelte oder fremde Stücke machen den Grundriss ungültig.
        if(!walls.SequenceEqual(walls.Order(StringComparer.Ordinal)))return false;  // ↳ Nur die kanonische Reihenfolge, damit gleiche Häuser gleich gespeichert werden.
        if(!ReadOpenings(s,doors,HouseOpening.Door)||!ReadOpenings(s,windows,HouseOpening.Window))return false;  // ↳ Öffnungen nur in vorhandenen Wänden und je Stück höchstens eine.
        if(floors!=null)foreach(var (key,id) in floors){  // ↳ Abweichende Böden je Zelle.
            if(!TryCell(key,out var cell)||id==HouseCatalog.Floor||HouseCatalog.Find(HouseCatalog.Floors,id)==null)return false;  // ↳ Lesbare Zelle mit bekanntem, abweichendem Boden.
            s.FloorAt[cell]=id;  // ↳ Merkt den Boden für Darstellung und Kosten.
        }  // ↳ Ende der Bodenprüfung.
        if(sides!=null)foreach(var (key,id) in sides){  // ↳ Abweichende Wandbeläge je Seite.
            if(!WallSide.TryParse(key,out var side)||!s.Walls.Contains(side.Wall)||HouseCatalog.Find(HouseCatalog.Coverings,id)==null)return false;  // ↳ Nur Seiten vorhandener Wände mit bekanntem Belag.
            s.SideAt[side]=id;  // ↳ Merkt den Belag für Darstellung und Kosten.
        }  // ↳ Ende der Belagprüfung.
        return true;  // ↳ Das Geschoss ist lesbar.
    }  // ↳ Ende von ReadStorey
    static bool Sound(IReadOnlyList<HouseItem> list){  // ↳ Prüft Stücke aus dem Spielstand, aufgestellt oder eingelagert.
        int last=0;  // ↳ Kennungen steigen streng an.
        foreach(var item in list){  // ↳ Jedes Stück für sich.
            if(item==null||item.Id<=last||item.Id>999999||item.Facing is <0 or >3||!FurnitureCatalog.TryParse(item.Piece,out _,out _))return false;  // ↳ Eindeutige Kennung, Richtung und bekannte Variante.
            if(item.Name!=null&&SiteMark.Canonical(item.Name)!=item.Name||!item.Cells().All(c=>c.Inside))return false;  // ↳ Bereinigter eigener Name und Lage auf dem Hof, im Lager die letzte.
            last=item.Id;  // ↳ Nächste Kennung muss größer sein.
        }  // ↳ Ende der Stücke.
        return true;  // ↳ Alle Stücke sind lesbar.
    }  // ↳ Ende von Sound
    bool SoundStairs(){  // ↳ Prüft Treppen aus dem Spielstand.
        if(Flights.Count>HouseCatalog.MaxCells||Flights.Any(s=>s==null))return false;  // ↳ Begrenzt die Arbeit beim Laden.
        if(!Flights.Select(s=>s.Code).SequenceEqual(Flights.Select(s=>s.Code).Order(StringComparer.Ordinal).Distinct()))return false;  // ↳ Feste Reihenfolge ohne Doppel.
        foreach(var s in Flights){  // ↳ Jede Treppe für sich.
            if(!StairCatalog.TryParse(s.Piece,out _,out _)||s.Facing is <0 or >3)return false;  // ↳ Bekannte Form und Ausführung, gültige Richtung.
            if(s.Level<0||s.Level>=storeys.Length||s.Level>=HouseCatalog.MaxStoreys-1)return false;  // ↳ In einem vorhandenen Geschoss unter dem obersten möglichen.
            if(!s.Cells().Append(s.Foot).Append(s.Exit).All(c=>c.Inside))return false;  // ↳ Stufen, Antritt und Austritt auf dem Hof.
        }  // ↳ Ende der Treppen.
        return true;  // ↳ Alle Treppen sind lesbar.
    }  // ↳ Ende von SoundStairs

    static bool ReadOpenings(Storey s,string[]? list,HouseOpening kind){  // ↳ Liest Türen oder Fenster eines Geschosses.
        if(list==null)return true;  // ↳ Keine Öffnungen dieser Art.
        if(!list.SequenceEqual(list.Order(StringComparer.Ordinal)))return false;  // ↳ Kanonische Reihenfolge wie bei den Wänden.
        foreach(var code in list)  // ↳ Jede Öffnung braucht ein freies Wandstück.
            if(!WallKey.TryParse(code,out var wall)||!s.Walls.Contains(wall)||!s.Openings.TryAdd(wall,kind))return false;  // ↳ Höchstens eine Öffnung je Stück.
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
    void FindRooms(int level){  // ↳ Zerlegt die Wohnfläche eines Geschosses in Räume mit fortlaufenden Nummern.
        var s=storeys[level];if(s.Walls.Count==0)return;  // ↳ Ohne Wände kein Raum.
        int x0=s.Walls.Min(w=>w.X),z0=s.Walls.Min(w=>w.Z);  // ↳ Nordwestliche Ecke aller Wandstücke.
        int x1=s.Walls.Max(w=>w.End.X),z1=s.Walls.Max(w=>w.End.Z);  // ↳ Südöstliche Ecke aller Wandstücke.
        var outside=new HashSet<Cell>{new(x0-1,z0-1)};var queue=new Queue<Cell>(outside);  // ↳ Beginnt sicher außerhalb aller Wände.
        while(queue.TryDequeue(out var c))  // ↳ Breitensuche über den um einen Meter erweiterten Rahmen.
            foreach(var n in Neighbours(c))  // ↳ Vier Nachbarn je Zelle.
                if(n.X>=x0-1&&n.X<=x1&&n.Z>=z0-1&&n.Z<=z1&&!s.Walls.Contains(WallKey.Between(c,n))&&outside.Add(n))queue.Enqueue(n);  // ↳ Ohne Wand dazwischen ist der Nachbar ebenfalls draußen.
        for(int z=z0;z<z1;z++)for(int x=x0;x<x1;x++){  // ↳ Jede Zelle innerhalb des Rahmens.
            var start=new Cell(x,z);  // ↳ Möglicher Anfang eines neuen Raums.
            if(outside.Contains(start)||s.RoomOf.ContainsKey(start))continue;  // ↳ Draußen oder schon einem Raum zugeordnet.
            int index=rooms.Count;var cells=new List<Cell>{start};s.RoomOf[start]=index;  // ↳ Neuer Raum mit dieser Zelle.
            for(int i=0;i<cells.Count;i++)  // ↳ Flutet den Raum ohne Wände zu queren.
                foreach(var n in Neighbours(cells[i]))  // ↳ Vier Nachbarn je Zelle.
                    if(!outside.Contains(n)&&!s.Walls.Contains(WallKey.Between(cells[i],n))&&s.RoomOf.TryAdd(n,index))cells.Add(n);  // ↳ Gleicher Raum ohne Wand dazwischen.
            rooms.Add(cells.OrderBy(c=>c.Z).ThenBy(c=>c.X).ToArray());roomLevel.Add(level);  // ↳ Feste Reihenfolge für Anzeige und Proben, dazu das Geschoss.
        }  // ↳ Ende der Raumsuche.
    }  // ↳ Ende von FindRooms
    static IEnumerable<Cell> Neighbours(Cell c){yield return c.Offset(0,-1);yield return c.Offset(1,0);yield return c.Offset(0,1);yield return c.Offset(-1,0);}  // ↳ Nord, Ost, Süd, West.

    string Check(){  // ↳ Prüft, ob der Entwurf ein bewohnbares Haus ergibt.
        if(Ground.Walls.Count==0)return storeys.Length>1?"Ziehe zuerst im Erdgeschoss einen Raum auf.":"Ziehe zuerst einen Raum auf.";  // ↳ Leerer Entwurf oder nur Obergeschoss.
        if(Ground.Cells.Length==0)return "Offener Umriss. Schließe die Wände zu einem Raum.";  // ↳ Ein offener Umriss bleibt Entwurf (BP-021.25).
        if(Ground.Walls.Any(w=>!Inside(w.Front)&&!Inside(w.Back)))return "Offener Umriss. Eine Wand steht allein. Schließe sie an einen Raum an oder reiße sie ab.";  // ↳ Jede Wand begrenzt einen Raum.
        if(Cells.Count>HouseCatalog.MaxCells||Width>HouseCatalog.MaxSpan||Depth>HouseCatalog.MaxSpan)return "Höchstens 24 × 24 m und 400 m² Wohnfläche.";  // ↳ Grenze für Wegnetz und Darstellung.
        var joined=new HashSet<Cell>{Cells[0]};var queue=new Queue<Cell>(joined);  // ↳ Zusammenhang der Wohnfläche ohne Rücksicht auf Innenwände.
        while(queue.TryDequeue(out var c))foreach(var n in Neighbours(c))if(Inside(n)&&joined.Add(n))queue.Enqueue(n);  // ↳ Nachbarn innerhalb des Hauses.
        if(joined.Count!=Cells.Count)return "Alle Räume müssen aneinandergrenzen. Baue ein zusammenhängendes Haus.";  // ↳ Ein Eigenheim ist ein Gebäude.
        if(FrontDoor==null)return "Setze eine Haustür in eine Außenwand.";  // ↳ Ohne Außentür kein Zugang.
        for(int l=1;l<storeys.Length;l++){  // ↳ Obergeschosse von unten nach oben (BP-021.31).
            var s=storeys[l];string where=HouseCatalog.InStorey(l);  // ↳ Geschoss und sein Name in Meldungen.
            if(s.Walls.Count==0)return $"{Capital(where)} steht noch kein Raum. Ziehe dort einen Raum auf oder räume aus, was dort steht.";  // ↳ Leeres Geschoss mit Möbeln oder Treppen.
            if(s.Cells.Length==0)return $"Offener Umriss {where}. Schließe die Wände zu einem Raum.";  // ↳ Auch oben nur geschlossene Räume.
            if(s.Walls.Any(w=>!s.RoomOf.ContainsKey(w.Front)&&!s.RoomOf.ContainsKey(w.Back)))return $"Offener Umriss {where}. Eine Wand steht allein. Schließe sie an einen Raum an oder reiße sie ab.";  // ↳ Jede Wand begrenzt einen Raum.
            if(s.Cells.Any(c=>!storeys[l-1].RoomOf.ContainsKey(c)))return $"{Capital(where)} braucht jeder Meter einen Raum darunter. Baue nur über der Wohnfläche {OfStorey(l-1)}.";  // ↳ Kein Raum über dem Freien.
            if(s.Openings.Any(p=>p.Value==HouseOpening.Door&&Outward(p.Key,l) is not null))return $"Eine Tür {where} führt ins Freie. Setze dort ein Fenster.";  // ↳ Oben gibt es noch keinen Balkon.
        }  // ↳ Ende der Geschossregeln.
        foreach(var st in Flights)if(StairFault(st) is {Length:>0} fault)return $"{st.Kind.Name} {HouseCatalog.InStorey(st.Level)}: {fault}";  // ↳ Jede Treppe muss unten passen und oben ankommen.
        var links=new List<(int A,int B,bool Both)>();  // ↳ Verbindungen zwischen Räumen: Innentüren in beide Richtungen, Treppen nur hinauf wie der Weg in Reach.
        foreach(var s in storeys)foreach(var (wall,kind) in s.Openings)  // ↳ Türen zwischen zwei Räumen eines Geschosses.
            if(kind==HouseOpening.Door&&s.RoomOf.TryGetValue(wall.Front,out int a)&&s.RoomOf.TryGetValue(wall.Back,out int b))links.Add((a,b,true));  // ↳ Eine Tür verbindet beide Räume.
        foreach(var st in Flights)links.Add((RoomAt(st.Foot,st.Level),RoomAt(st.Exit,st.Level+1),false));  // ↳ Eine Treppe führt vom Raum am Antritt in den am Austritt, ein Raum unten ohne Tür bleibt gesperrt.
        var linked=new HashSet<int>();  // ↳ Räume, die über Türen und Treppen von draußen erreichbar sind.
        foreach(var (wall,kind) in Ground.Openings)if(kind==HouseOpening.Door&&Outward(wall) is not null)linked.Add(Ground.RoomOf[InwardCell(wall)]);  // ↳ Räume hinter Außentüren.
        for(bool more=true;more;){  // ↳ Wiederholt, bis keine Verbindung einen weiteren Raum öffnet.
            more=false;  // ↳ Endet ohne neuen Raum.
            foreach(var (a,b,both) in links)  // ↳ Jede Tür und jede Treppe.
                if(linked.Contains(a)&&linked.Add(b)||both&&linked.Contains(b)&&linked.Add(a))more=true;  // ↳ Tür öffnet den Raum auf der anderen Seite, Treppe den Raum oben.
        }  // ↳ Ende der Suche.
        for(int room=0;room<rooms.Count;room++)if(!linked.Contains(room))  // ↳ Jeder Raum muss erreichbar sein, sonst wäre er nutzlos oder eine Falle.
            return roomLevel[room]==0?$"Raum ohne Tür ({Size(room)}). Setze eine Tür in eine seiner Wände.":  // ↳ Im Erdgeschoss wie bisher, der Raum wird über seine Größe genannt.
                $"Raum ohne Zugang {HouseCatalog.InStorey(roomLevel[room])} ({Size(room)}). Stelle eine Treppe hinauf oder setze eine Tür zu einem Raum mit Treppe.";  // ↳ Oben fehlt Treppe oder Tür.
        foreach(var item in Furniture)if(Fits(item) is {Length:>0} why)return why+" Stelle das Stück im Einrichten um oder lagere es ein.";  // ↳ Ein Umbau darf keine Einrichtung in der Luft lassen (BP-021.28, Möbellager BP-021.37).
        return "";  // ↳ Der Entwurf lässt sich bauen.
    }  // ↳ Ende von Check
    static string Capital(string text)=>text.Length==0?text:char.ToUpperInvariant(text[0])+text[1..];  // ↳ Satzanfang groß.
    static string OfStorey(int level)=>level switch{0=>"des Erdgeschosses",1=>"des Obergeschosses",_=>"des zweiten Obergeschosses"};  // ↳ Genitiv für Meldungen.

    // Treppen (BP-021.31): Unten müssen Stufen und Antritt in einem Raum liegen und frei sein. Oben braucht die Öffnung samt
    // Austritt einen Raum ohne Wand und Möbel darin. Was unten nicht passt, lässt sich nicht setzen, oben darf noch etwas fehlen.
    public string StairFault(HouseStair st)=>StairBase(st) is {Length:>0} low?low:StairTop(st);  // ↳ Erster Grund gegen den Gebrauch, sonst leer.
    string StairBase(HouseStair st){  // ↳ Regeln im Geschoss, in dem die Treppe steht.
        var s=On(st.Level);var cells=st.Cells().ToArray();var foot=st.Foot;  // ↳ Geschoss, Stufenfläche und Antritt.
        if(cells.Any(c=>!s.RoomOf.ContainsKey(c)))return "Steht nicht ganz in einem Raum.";  // ↳ Nur auf der Wohnfläche.
        int room=s.RoomOf[cells[0]];  // ↳ Raum der Treppe.
        if(cells.Any(c=>s.RoomOf[c]!=room)||InnerWall(s,st))return "Steht über einer Wand.";  // ↳ Keine Wand unter den Stufen.
        if(!s.RoomOf.TryGetValue(foot,out int at)||at!=room||s.Walls.Contains(WallKey.Between(foot,st.Treads().First())))return "Der Antritt liegt nicht frei im selben Raum. Dreh die Treppe oder rücke sie von der Wand ab.";  // ↳ Unten muss man auf die erste Stufe treten können.
        if(Flights.Any(o=>o!=st&&o.Level==st.Level&&(cells.Any(o.Covers)||o.Covers(foot)||cells.Contains(o.Foot))))return "Hier steht schon eine Treppe.";  // ↳ Treppen und ihre Antritte überschneiden sich nicht.
        if(cells.Any(s.Holes.Contains)||s.Holes.Contains(foot))return "Hier ist die Öffnung der Treppe darunter.";  // ↳ Keine Treppe über einem Treppenloch.
        if(StairsOn(st.Level-1).Any(o=>cells.Contains(o.Exit)))return "Hier ist der Austritt der Treppe darunter.";  // ↳ Wer oben ankommt, braucht Platz.
        if(FurnitureOn(st.Level).FirstOrDefault(i=>(i.Kind.Stands||i.Kind.Mount==FurnitureMount.Rug)&&cells.Any(i.Covers)||i.Kind.Stands&&i.Covers(foot)) is {} item)return $"Hier steht {item.Label}.";  // ↳ Möbel und Teppiche weichen der Treppe.
        if(FurnitureOn(st.Level).FirstOrDefault(i=>i.Kind.Mount==FurnitureMount.Ceiling&&cells.Any(i.Covers)) is {} lamp)return $"Darüber hängt {lamp.Label}, die Decke ist dort offen.";  // ↳ Deckenstücke hängen nicht über dem Treppenloch.
        if(cells.Any(s.Swing.Contains))return "Halte den Platz an der Tür frei.";  // ↳ Türen schwenken in beide Räume.
        return "";  // ↳ Passt unten.
    }  // ↳ Ende von StairBase
    string StairTop(HouseStair st){  // ↳ Regeln im Geschoss darüber.
        if(st.Level+1>=HouseCatalog.MaxStoreys)return "Über dem obersten Geschoss gibt es kein weiteres.";  // ↳ Höchstens zwei Obergeschosse.
        var up=On(st.Level+1);string where=HouseCatalog.InStorey(st.Level+1);var cells=st.Cells().ToArray();var exit=st.Exit;  // ↳ Oberes Geschoss, Name, Öffnung und Austritt.
        if(cells.Any(c=>!up.RoomOf.ContainsKey(c))||!up.RoomOf.ContainsKey(exit))return $"Über der Treppe fehlt ein Raum {where}. Ziehe dort einen Raum über Treppe und Austritt auf.";  // ↳ Die Treppe führt in einen Raum.
        int room=up.RoomOf[exit];  // ↳ Raum des Austritts.
        if(cells.Any(c=>up.RoomOf[c]!=room)||InnerWall(up,st)||up.Walls.Contains(WallKey.Between(st.Treads().Last(),exit)))return $"Über der Treppe steht eine Wand {where}.";  // ↳ Öffnung und Austritt in einem Raum ohne Wand dazwischen.
        if(FurnitureOn(st.Level+1).FirstOrDefault(i=>(i.Kind.Stands||i.Kind.Mount==FurnitureMount.Rug)&&cells.Any(i.Covers)||i.Kind.Stands&&i.Covers(exit)) is {} item)return $"{item.Label} steht {where} über der Treppe oder vor ihrem Austritt.";  // ↳ Möbel oben nicht über dem Loch.
        if(StairsOn(st.Level+1).Any(o=>cells.Any(o.Covers)||o.Covers(exit)))return $"{Capital(where)} steht eine Treppe über der Öffnung oder vor dem Austritt.";  // ↳ Keine zweite Treppe über dem Loch.
        if(cells.Any(up.Swing.Contains))return $"Vor einer Tür {where} liegt die Treppenöffnung. Setze die Tür an eine andere Stelle.";  // ↳ Keine Tür öffnet sich über das Treppenloch.
        return "";  // ↳ Die Treppe kommt oben an.
    }  // ↳ Ende von StairTop
    static bool InnerWall(Storey s,HouseStair st)=>st.Cells().Any(c=>st.Covers(c.Offset(1,0))&&s.Walls.Contains(WallKey.Between(c,c.Offset(1,0)))||st.Covers(c.Offset(0,1))&&s.Walls.Contains(WallKey.Between(c,c.Offset(0,1))));  // ↳ Wand zwischen zwei Zellen der Treppe.

    // Einrichtung: Regeln je Halt. Stehende Möbel brauchen ganze Zellen eines Raums ohne Wand dazwischen, Abstand zu Türen und Treppen,
    // für Wasser eine Wand und für den Abzug eine Außenwand im Rücken. Teppiche, Decken- und Ablagestücke liegen je in eigener Lage.
    // Jedes Stück gilt in seinem Geschoss: Treppen sperren ihre Fläche, darüber ist die Decke offen (BP-021.31).
    public string Fits(HouseItem item){  // ↳ Grund, warum das Stück so nicht stehen kann, sonst leer. Andere Stücke mit derselben Kennung zählen nicht.
        var p=item.Kind;string n=item.Label+": ";int level=item.Level;var s=On(level);var others=Furniture.Where(o=>o.Id!=item.Id&&o.Level==level).ToArray();  // ↳ Stück, Name für Meldungen, Geschoss und übrige Einrichtung dort.
        if(p.Hangs){  // ↳ Wand- und Fensterstücke.
            if(!Inside(item.At,level))return n+"Hängt nur innen an einer Wand.";  // ↳ Die Zelle vor der Wand gehört zum Haus.
            var hook=item.Hook;var open=OpeningAt(hook.Wall,level);  // ↳ Wandseite und Öffnung darin.
            if(!HasWall(hook.Wall,level))return n+"Hier ist keine Wand.";  // ↳ Ohne Wand kein Halt.
            if(p.Mount==FurnitureMount.Window&&open!=HouseOpening.Window)return n+"Gehört an ein Fenster.";  // ↳ Vorhang und Blumenkasten.
            if(p.Mount==FurnitureMount.Wall&&open!=HouseOpening.None)return n+(open==HouseOpening.Door?"Hier ist eine Tür.":"Hier ist ein Fenster.");  // ↳ Bilder und Schränke nur an geschlossenen Wandstücken.
            if(others.FirstOrDefault(o=>o.Kind.Hangs&&o.Hook==hook) is {} taken)return n+$"Hier hängt schon {taken.Label}.";  // ↳ Ein Stück je Wandseite.
            return "";  // ↳ Passt.
        }  // ↳ Ende der hängenden Stücke.
        var cells=item.Cells().ToArray();string verb=p.Mount switch{FurnitureMount.Rug=>"Liegt",FurnitureMount.Ceiling=>"Hängt",_=>"Steht"};  // ↳ Standfläche und passendes Verb für die Meldungen.
        if(cells.Any(c=>!Inside(c,level)))return n+verb+" nicht ganz in einem Raum.";  // ↳ Nur auf der Wohnfläche des Geschosses.
        if(cells.Any(c=>RoomAt(c,level)!=RoomAt(cells[0],level))||cells.Any(c=>item.Covers(c.Offset(1,0))&&HasWall(WallKey.Between(c,c.Offset(1,0)),level)||item.Covers(c.Offset(0,1))&&HasWall(WallKey.Between(c,c.Offset(0,1)),level)))  // ↳ Keine Wand unter dem Stück.
            return n+verb+" über einer Wand.";  // ↳ Möbel und Teppiche queren keine Wand.
        if(p.Mount==FurnitureMount.Ceiling){if(cells.Any(s.Steps.Contains))return n+"Über der Treppe ist die Decke offen.";}  // ↳ Deckenstücke hängen nicht ins Treppenloch.
        else if(cells.Any(s.Holes.Contains))return n+"Hier ist die Treppenöffnung.";  // ↳ Über einer Treppe fehlt der Boden.
        else if(cells.Any(s.Steps.Contains))return n+"Hier steht eine Treppe.";  // ↳ Auf den Stufen steht nichts.
        if(others.FirstOrDefault(o=>o.Kind.Layer==p.Layer&&cells.Any(o.Covers)) is {} other)  // ↳ Je Lage ein Stück auf einer Zelle, Stühle zählen zum Boden.
            return n+(p.Mount switch{FurnitureMount.Rug=>"Hier liegt schon ",FurnitureMount.Ceiling=>"Hier hängt schon ",_=>"Hier steht schon "})+other.Label+".";  // ↳ Nennt das Hindernis.
        if(p.Mount==FurnitureMount.Surface&&others.FirstOrDefault(o=>o.Kind.Stands&&o.Covers(item.At)) is not {Kind.Shelf:>0})  // ↳ Ablagestücke brauchen ein Möbel mit Ablage darunter.
            return n+"Braucht eine Ablage wie Tisch, Kommode oder Arbeitsplatte.";  // ↳ Nennt passende Möbel.
        if(!p.Stands)return "";  // ↳ Teppiche und Deckenstücke sind damit geprüft.
        if(cells.Any(s.Swing.Contains))return n+"Halte den Platz an der Tür frei.";  // ↳ Türen schwenken in beide Räume.
        if(cells.Any(s.Landings.Contains))return n+"Halte Antritt und Austritt der Treppe frei.";  // ↳ Vor und hinter der Treppe bleibt Platz (BP-021.31).
        if(p.Wants("wasser")&&!item.Back().Any(w=>HasWall(w,level)))return n+"Der Wasseranschluss braucht eine Wand im Rücken.";  // ↳ Leitungen laufen in der Wand.
        if(p.Wants("abzug")&&!item.Back().Any(w=>HasWall(w,level)&&Outward(w,level)!=null))return n+"Der Abzug braucht eine Außenwand im Rücken.";  // ↳ Rauch und Dampf gehen nach draußen.
        return "";  // ↳ Passt.
    }  // ↳ Ende von Fits
    // Kürzeste Wege von der Haustür über alle Geschosse. Türen verbinden Räume, eine Treppe ohne Mangel verbindet Antritt und
    // Austritt. Ein Schritt kostet einen Meter, eine Treppe ihre Laufmeter. Wände, Möbel, Stufen und Öffnungen sperren.
    void Reach(){  // ↳ Suche nach Dijkstra über höchstens drei Geschosse zu je 400 Zellen.
        if(FrontDoor is not {} front)return;  // ↳ Ohne Haustür ist nichts erreichbar.
        var start=InwardCell(front);if(Ground.Blocked.Contains(start))return;  // ↳ Zelle hinter der Haustür.
        var open=Flights.Where(st=>StairFault(st)=="").ToArray();  // ↳ Nur Treppen, die oben ankommen.
        var queue=new PriorityQueue<(int Level,Cell Cell),int>();Ground.Reached[start]=0;queue.Enqueue((0,start),0);  // ↳ Beginnt hinter der Haustür.
        while(queue.TryDequeue(out var node,out int dist)){  // ↳ Nächste Zelle nach Weglänge.
            var s=storeys[node.Level];if(s.Reached[node.Cell]<dist)continue;  // ↳ Schon auf kürzerem Weg erreicht.
            foreach(var next in Neighbours(node.Cell)){  // ↳ Vier Nachbarn im selben Geschoss.
                var wall=WallKey.Between(node.Cell,next);  // ↳ Kante dazwischen.
                if(s.RoomOf.ContainsKey(next)&&!s.Blocked.Contains(next)&&(!s.Walls.Contains(wall)||s.Openings.GetValueOrDefault(wall)==HouseOpening.Door))Visit(node.Level,next,dist+1);  // ↳ Durch Türen und freie Kanten.
            }  // ↳ Ende der Nachbarn.
            foreach(var st in open)if(st.Level==node.Level&&st.Foot==node.Cell&&!storeys[st.Level+1].Blocked.Contains(st.Exit))Visit(node.Level+1,st.Exit,dist+st.Kind.Run);  // ↳ Vom Antritt über die Treppe zum freien Austritt.
            void Visit(int level,Cell cell,int d){  // ↳ Merkt einen kürzeren Weg.
                var t=storeys[level];if(t.Reached.TryGetValue(cell,out int was)&&was<=d)return;  // ↳ Nur ein kürzerer Weg zählt.
                t.Reached[cell]=d;cameFrom[(level,cell)]=node;queue.Enqueue((level,cell),d);  // ↳ Weglänge, Vorgänger und Suche fortsetzen.
            }  // ↳ Ende von Visit
        }  // ↳ Ende der Suche.
    }  // ↳ Ende von Reach
    public IEnumerable<Cell> UseCells(HouseItem item){  // ↳ Plätze, von denen aus das Stück benutzt wird, auf einem Stuhl der Sitz selbst.
        var s=On(item.Level);if(item.Kind.Access==FurnitureAccess.None)return [];if(item.Kind.Mount==FurnitureMount.Seat)return [item.At];  // ↳ Geschoss des Stücks, ohne Bedienseite nichts.
        return (item.Kind.Access==FurnitureAccess.Front?item.Front():item.Around()).Where(e=>s.RoomOf.ContainsKey(e.Outside)&&!s.Blocked.Contains(e.Outside)&&!s.Walls.Contains(WallKey.Between(e.Inside,e.Outside))).Select(e=>e.Outside).Distinct();  // ↳ Freie Zellen ohne Wand dazwischen.
    }  // ↳ Ende von UseCells
    public bool Reachable(HouseItem item)=>item.Kind.Access==FurnitureAccess.None||UseCells(item).Any(On(item.Level).Reached.ContainsKey);  // ↳ Ob die Bedienseite von der Haustür aus zugänglich ist, oben über eine Treppe.
    public Cell? UseSpot(HouseItem item)=>UseCells(item).Where(On(item.Level).Reached.ContainsKey).Select(c=>(Cell?)c).FirstOrDefault();  // ↳ Erster erreichbarer Platz an der Bedienseite im Geschoss des Stücks.
    // Wohin die Hofperson im Wegnetz geht und wie viele Laufmeter sie danach im Haus hinauf hat (BP-021.31). Im Erdgeschoss
    // endet der Weg am Platz selbst, oben am Antritt der ersten Treppe des kürzesten Wegs von der Haustür.
    public (Cell Goal,int Climb)? Approach(HouseItem item){  // ↳ Ziel im Erdgeschoss und Meter vom Antritt bis zum Platz.
        if(UseSpot(item) is not Cell spot)return null;  // ↳ Ohne erreichbaren Platz kein Weg.
        if(item.Level==0)return (spot,0);  // ↳ Im Erdgeschoss wie bisher.
        var node=(Level:item.Level,Cell:spot);while(node.Level>0)node=cameFrom[node];  // ↳ Rückwärts bis zum Antritt im Erdgeschoss.
        return (node.Cell,On(item.Level).Reached[spot]-Ground.Reached[node.Cell]);  // ↳ Antritt und Laufmeter hinauf.
    }  // ↳ Ende von Approach
    public IReadOnlyList<(int Level,Cell Cell)> ClimbRoute(HouseItem item){  // ↳ Weg vom Antritt im Erdgeschoss bis zum Platz oben, für die Darstellung.
        if(item.Level==0||UseSpot(item) is not Cell spot)return [];  // ↳ Im Erdgeschoss ohne Treppenweg.
        var path=new List<(int Level,Cell Cell)>{(item.Level,spot)};var node=(Level:item.Level,Cell:spot);  // ↳ Vom Platz rückwärts.
        while(node.Level>0){node=cameFrom[node];path.Add(node);}  // ↳ Bis zum Antritt im Erdgeschoss.
        path.Reverse();return path;  // ↳ Vom Antritt bis zum Platz.
    }  // ↳ Ende von ClimbRoute
    public HouseItem? Item(int id)=>Array.Find(Items??[],i=>i.Id==id);  // ↳ Aufgestelltes Stück über seine Kennung, in jedem Geschoss.
    public HouseItem? Stock(int id)=>Array.Find(Stored??[],i=>i.Id==id);  // ↳ Eingelagertes Stück über seine Kennung.
    public HouseItem? Owned(int id)=>Item(id)??Stock(id);  // ↳ Stück des Hauses, aufgestellt oder eingelagert.
    public HouseItem? ItemAt(Cell c,FurnitureMount mount,int level=0)=>Furniture.LastOrDefault(i=>i.Level==level&&i.Kind.Mount==mount&&i.Covers(c));  // ↳ Stück einer Lage auf einer Zelle eines Geschosses.
    public HouseItem? ItemOn(WallSide side,int level=0)=>Furniture.FirstOrDefault(i=>i.Level==level&&i.Kind.Hangs&&i.Hook==side);  // ↳ Stück an einer Wandseite eines Geschosses.
    public static (Cell At,int Facing) OnWall(WallSide side)=>(side.Facing,side.Wall.AlongX?(side.Front?0:2):(side.Front?1:3));  // ↳ Zelle und Richtung eines Wandstücks, das an dieser Seite hängt.

    // Abfragen für Kern, Proben und Darstellung. Ohne Geschoss gilt das Erdgeschoss.
    public bool HasWall(WallKey w,int level=0)=>On(level).Walls.Contains(w);  // ↳ Ob an dieser Kante eine Wand steht.
    public HouseOpening OpeningAt(WallKey w,int level=0)=>On(level).Openings.GetValueOrDefault(w);  // ↳ Tür, Fenster oder geschlossene Wand.
    public bool Inside(Cell c,int level=0)=>On(level).RoomOf.ContainsKey(c);  // ↳ Ob die Zelle zur Wohnfläche des Geschosses gehört.
    public int RoomAt(Cell c,int level=0)=>On(level).RoomOf.TryGetValue(c,out int i)?i:-1;  // ↳ Raumnummer oder −1 für draußen.
    public IReadOnlyList<Cell> RoomCells(int room)=>rooms[room];  // ↳ Zellen eines Raums.
    public string Size(int room){  // ↳ Größe eines Raums für Hinweise, etwa „4 × 3 m“ oder „11 m²“.
        var cells=rooms[room];int w=cells.Max(c=>c.X)-cells.Min(c=>c.X)+1,d=cells.Max(c=>c.Z)-cells.Min(c=>c.Z)+1;  // ↳ Umgebendes Rechteck.
        return w*d==cells.Length?$"{w} × {d} m":$"{cells.Length} m²";  // ↳ Rechteckige Räume mit Seitenlängen, andere mit Fläche.
    }  // ↳ Ende von Size
    public Cell? Outward(WallKey w,int level=0){var s=On(level);return s.RoomOf.ContainsKey(w.Front)==s.RoomOf.ContainsKey(w.Back)?null:s.RoomOf.ContainsKey(w.Front)?w.Back:w.Front;}  // ↳ Zelle draußen vor einer Außenwand, sonst null.
    Cell InwardCell(WallKey w)=>Ground.RoomOf.ContainsKey(w.Front)?w.Front:w.Back;  // ↳ Zelle innen hinter einer Außenwand des Erdgeschosses.
    public string FloorAt(Cell c,int level=0)=>On(level).FloorAt.GetValueOrDefault(c)??HouseCatalog.Floor;  // ↳ Boden einer Zelle mit Vorgabe.
    public bool Outer(WallSide s,int level=0)=>!On(level).RoomOf.ContainsKey(s.Facing);  // ↳ Ob die Seite nach draußen zeigt und damit Fassade ist.
    public string SideAt(WallSide s,int level=0)=>On(level).SideAt.GetValueOrDefault(s)??(Outer(s,level)?HouseCatalog.Outer:HouseCatalog.Inner);  // ↳ Belag einer Seite mit Vorgabe für innen und außen.
    public IEnumerable<WallSide> RoomSides(int room){int level=roomLevel[room];return On(level).Walls.SelectMany(w=>new[]{new WallSide(w,true),new WallSide(w,false)}).Where(s=>RoomAt(s.Facing,level)==room);}  // ↳ Alle Innenseiten eines Raums in seinem Geschoss.
    public IEnumerable<WallSide> FacadeSides(int level=0)=>On(level).Walls.SelectMany(w=>new[]{new WallSide(w,true),new WallSide(w,false)}).Where(s=>Outer(s,level));  // ↳ Alle Außenseiten eines Geschosses.
    static string StoreySign(string[] walls,string[]? doors,string[]? windows,Dictionary<string,string>? floors,Dictionary<string,string>? sides)=>  // ↳ Kennung eines Geschosses.
        string.Join("|",walls)+"#"+string.Join("|",doors??[])+"#"+string.Join("|",windows??[])+"#"+  // ↳ Wände und Öffnungen.
        string.Join("|",(floors??[]).OrderBy(p=>p.Key,StringComparer.Ordinal).Select(p=>p.Key+"="+p.Value))+"#"+  // ↳ Böden in fester Reihenfolge, auch aus fremd geordneten Spielständen.
        string.Join("|",(sides??[]).OrderBy(p=>p.Key,StringComparer.Ordinal).Select(p=>p.Key+"="+p.Value));  // ↳ Beläge ebenso.
    [JsonIgnore] public string ShellSignature=>StoreySign(Walls,Doors,Windows,Floors,Sides)+"#"+Roof+"#"+Form+"#"+Pitch+"#"+Ridge+  // ↳ Kennung des Hauses ohne Einrichtung für das Hausmodell, Deckung und Dachform gehören dazu.
        (Upper==null&&Stairs==null?"":"#"+string.Join("§",(Upper??[]).Select(u=>StoreySign(u.Walls,u.Doors,u.Windows,u.Floors,u.Sides)))+"#"+string.Join("|",Flights.Select(s=>s.Code)));  // ↳ Obergeschosse und Treppen nur, wenn es sie gibt.
    [JsonIgnore] public string FurnitureSignature=>string.Join("|",Furniture.Select(i=>$"{i.Id}:{i.Piece}:{i.X},{i.Z}:{i.Facing}:{i.Name?.Length}:{i.Name}"+(i.Level>0?$"@{i.Level}":"")));  // ↳ Kennung der Einrichtung mit Namenslänge gegen Verwechslungen und Geschoss.
    [JsonIgnore] public string StoreSignature=>string.Join("|",Storage.Select(i=>$"{i.Id}:{i.Piece}:{i.Name?.Length}:{i.Name}"));  // ↳ Kennung des Möbellagers ohne die letzte Lage der Stücke.
    [JsonIgnore] public string Signature=>ShellSignature+"#"+FurnitureSignature+"#"+StoreSignature;  // ↳ Kennung des ganzen Zustands samt Möbellager.

    // Bearbeitung: Jeder Schritt liefert einen neuen Entwurf. Ungültige Eingaben lassen den Entwurf unverändert.
    sealed class Draft(HousePlan p)  // ↳ Veränderliche Zwischenform für einen Bearbeitungsschritt.
    {  // ↳ Beginn von Draft
        public sealed class Layer(Storey s)  // ↳ Veränderliche Fassung eines Geschosses.
        {  // ↳ Beginn von Layer
            public readonly HashSet<WallKey> Walls=[..s.Walls];  // ↳ Wandstücke.
            public readonly Dictionary<WallKey,HouseOpening> Openings=new(s.Openings);  // ↳ Türen und Fenster.
            public readonly Dictionary<Cell,string> Floors=new(s.FloorAt);  // ↳ Abweichende Böden.
            public readonly Dictionary<WallSide,string> Sides=new(s.SideAt);  // ↳ Abweichende Beläge.
            public void Remove(WallKey w){Walls.Remove(w);Openings.Remove(w);Sides.Remove(new(w,true));Sides.Remove(new(w,false));}  // ↳ Mit der Wand gehen ihre Öffnung und beide Beläge.
            public string[] WallCodes=>Walls.Select(w=>w.Code).Order(StringComparer.Ordinal).ToArray();  // ↳ Kanonische Reihenfolge der Wände.
            public string[]? Codes(HouseOpening kind)=>Openings.Where(p=>p.Value==kind).Select(p=>p.Key.Code).Order(StringComparer.Ordinal).ToArray() is {Length:>0} list?list:null;  // ↳ Öffnungen einer Art oder null.
            public Dictionary<string,string>? FloorCodes=>Floors.Count==0?null:Floors.OrderBy(p=>p.Key.Z).ThenBy(p=>p.Key.X).ToDictionary(p=>CellCode(p.Key),p=>p.Value);  // ↳ Böden in Lesereihenfolge.
            public Dictionary<string,string>? SideCodes=>Sides.Count==0?null:Sides.Select(p=>(Key:p.Key.Code,p.Value)).OrderBy(p=>p.Key,StringComparer.Ordinal).ToDictionary(p=>p.Key,p=>p.Value);  // ↳ Beläge in fester Reihenfolge.
        }  // ↳ Ende von Layer
        public readonly List<Layer> Levels=[..p.storeys.Select(s=>new Layer(s))];  // ↳ Geschosse des Entwurfs.
        public Layer At(int level){while(Levels.Count<=level)Levels.Add(new(Missing));return Levels[level];}  // ↳ Legt fehlende Geschosse leer an.
        public string? Roof=p.Roof,Form=p.Form,Ridge=p.Ridge;public int? Pitch=p.Pitch;  // ↳ Abweichende Dachdeckung, Dachform, Richtung und Neigung.
        public readonly List<HouseItem> Items=[..p.Furniture];  // ↳ Aufgestellte Stücke.
        public readonly List<HouseItem> Stored=[..p.Storage];  // ↳ Eingelagerte Stücke.
        public readonly List<HouseStair> Stairs=[..p.Flights];  // ↳ Treppen.
        public HousePlan Plan(){  // ↳ Neuer Grundriss aus dem Entwurf.
            int top=Levels.Count-1;  // ↳ Oberstes Geschoss im Entwurf.
            while(top>0&&Levels[top].Walls.Count==0&&!Items.Any(i=>i.Level==top)&&!Stairs.Any(s=>s.Level==top))top--;  // ↳ Leere oberste Geschosse ohne Inhalt fallen weg.
            var g=Levels[0];  // ↳ Erdgeschoss.
            return new(g.WallCodes,g.Codes(HouseOpening.Door),g.Codes(HouseOpening.Window),g.FloorCodes,g.SideCodes,Roof,  // ↳ Erdgeschoss in den bisherigen Feldern.
                Items.Count==0?null:Items.OrderBy(i=>i.Id).ToArray(),Stored.Count==0?null:Stored.OrderBy(i=>i.Id).ToArray(),Form,Pitch,Ridge,  // ↳ Aufgestellte und eingelagerte Stücke nach Kennung, dazu die Dachform.
                top==0?null:Levels.Skip(1).Take(top).Select(l=>new HouseStorey(l.WallCodes,l.Codes(HouseOpening.Door),l.Codes(HouseOpening.Window),l.FloorCodes,l.SideCodes)).ToArray(),  // ↳ Obergeschosse von unten nach oben.
                Stairs.Count==0?null:Stairs.OrderBy(s=>s.Code,StringComparer.Ordinal).ToArray());  // ↳ Treppen in fester Reihenfolge.
        }  // ↳ Ende von Plan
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
    static bool Storeyed(int level)=>level is >=0 and <HouseCatalog.MaxStoreys;  // ↳ Ob es diese Geschosshöhe geben kann.
    public HousePlan WithRoom(Cell a,Cell b,int level=0){  // ↳ Raumwerkzeug: zieht vier Wände um ein Rechteck im gewählten Geschoss.
        if(!Storeyed(level))return this;  // ↳ Nur mögliche Geschosse.
        var d=new Draft(this);var l=d.At(level);  // ↳ Bisherige Wände bleiben, auch im Inneren.
        foreach(var w in Outline(a,b))if(w.Inside)l.Walls.Add(w);  // ↳ Gemeinsame Wände erscheinen nur einmal (BP-021.25).
        return d.Plan();  // ↳ Neuer Entwurf.
    }  // ↳ Ende von WithRoom
    public HousePlan WithWall((int X,int Z) a,(int X,int Z) b,int level=0){  // ↳ Wandwerkzeug: eine gerade Wand zwischen zwei Ecken.
        if(!Storeyed(level))return this;  // ↳ Nur mögliche Geschosse.
        var d=new Draft(this);var l=d.At(level);  // ↳ Vorhandene Wände bleiben.
        foreach(var w in Line(a,b))if(w.Inside)l.Walls.Add(w);  // ↳ Ergänzt nur fehlende Stücke.
        return d.Plan();  // ↳ Neuer Entwurf.
    }  // ↳ Ende von WithWall
    public HousePlan Without(IEnumerable<WallKey> walls,int level=0){  // ↳ Abriss einzelner Wandstücke samt Öffnungen und Belägen.
        if(level<0||level>=storeys.Length)return this;  // ↳ Nur vorhandene Geschosse.
        var d=new Draft(this);var l=d.At(level);  // ↳ Übrige Wände bleiben.
        foreach(var w in walls)l.Remove(w);  // ↳ Mit der ganzen Trennwand vereinen sich zwei Räume (BP-021.25).
        return d.Plan();  // ↳ Neuer Entwurf.
    }  // ↳ Ende von Without
    public HousePlan WithoutLine((int X,int Z) a,(int X,int Z) b,int level=0)=>Without(Line(a,b),level);  // ↳ Abriss entlang einer gezogenen Linie.
    public HousePlan WithOpening(WallKey w,HouseOpening kind,int level=0){  // ↳ Setzt oder entfernt eine Tür oder ein Fenster.
        if(!HasWall(w,level))return this;  // ↳ Öffnungen sitzen nur in Wänden.
        var d=new Draft(this);var l=d.At(level);  // ↳ Übrige Öffnungen bleiben.
        if(kind==HouseOpening.None)l.Openings.Remove(w);else l.Openings[w]=kind;  // ↳ Ein Stück trägt höchstens eine Öffnung.
        return d.Plan();  // ↳ Neuer Entwurf.
    }  // ↳ Ende von WithOpening
    public HousePlan WithFloor(IEnumerable<Cell> cells,string id,int level=0){  // ↳ Bodenwerkzeug für einzelne Zellen oder einen ganzen Raum.
        if(HouseCatalog.Find(HouseCatalog.Floors,id)==null||level<0||level>=storeys.Length)return this;  // ↳ Nur bekannte Böden in vorhandenen Geschossen.
        var d=new Draft(this);var l=d.At(level);  // ↳ Übrige Böden bleiben.
        foreach(var c in cells.Where(c=>Inside(c,level)))if(id==HouseCatalog.Floor)l.Floors.Remove(c);else l.Floors[c]=id;  // ↳ Nur in Räumen, die Vorgabe wird nicht gespeichert.
        return d.Plan();  // ↳ Neuer Entwurf.
    }  // ↳ Ende von WithFloor
    public HousePlan WithCovering(IEnumerable<WallSide> sides,string id,int level=0){  // ↳ Belagwerkzeug für eine Wandseite, einen Raum oder die Fassade.
        if(HouseCatalog.Find(HouseCatalog.Coverings,id)==null||level<0||level>=storeys.Length)return this;  // ↳ Nur bekannte Beläge in vorhandenen Geschossen.
        var d=new Draft(this);var l=d.At(level);  // ↳ Übrige Beläge bleiben, auch die Gegenseite derselben Wand (BP-021.27).
        foreach(var s in sides.Where(s=>HasWall(s.Wall,level)))  // ↳ Nur Seiten vorhandener Wände.
            if(id==(Outer(s,level)?HouseCatalog.Outer:HouseCatalog.Inner))l.Sides.Remove(s);else l.Sides[s]=id;  // ↳ Die Vorgabe der Seite wird nicht gespeichert.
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
    public HousePlan Tidied(){  // ↳ Entfernt Böden außerhalb der Räume vor dem Bau, in jedem Geschoss.
        if(Tidy)return this;  // ↳ Nichts zu entfernen.
        var d=new Draft(this);for(int l=0;l<storeys.Length;l++)foreach(var c in storeys[l].FloorAt.Keys)if(!Inside(c,l))d.At(l).Floors.Remove(c);  // ↳ Nur Böden in Räumen bleiben.
        return d.Plan();  // ↳ Gebaut wird nur, was zu sehen ist.
    }  // ↳ Ende von Tidied
    public bool Same(HousePlan other)=>Signature==other.Signature;  // ↳ Ob zwei Entwürfe dasselbe Haus beschreiben.

    // Treppen setzen und abbauen (BP-021.31). Unten muss die Treppe passen, sonst bleibt der Entwurf unverändert und nennt den
    // Grund. Fehlt oben noch der Raum, entsteht die Treppe trotzdem, der Grund steht dann im Sperrgrund des Entwurfs.
    public HousePlan WithStair(string code,Cell at,int facing,int level,out string reason){  // ↳ Stellt eine Treppe in ein Geschoss.
        if(!StairCatalog.TryParse(code,out _,out _)){reason="Diese Treppe gibt es nicht.";return this;}  // ↳ Nur Katalogtreppen.
        if(level<0||level>=HouseCatalog.MaxStoreys-1){reason="Über dem obersten Geschoss gibt es kein weiteres.";return this;}  // ↳ Aus dem zweiten Obergeschoss führt keine Treppe.
        var st=new HouseStair(code,at.X,at.Z,((facing%4)+4)%4){Level=level};  // ↳ Neue Treppe mit Richtung 0 bis 3.
        if(!st.Cells().Append(st.Foot).Append(st.Exit).All(c=>c.Inside)){reason="Die Treppe steht nicht ganz auf dem Hof.";return this;}  // ↳ Antritt und Austritt eingeschlossen.
        if(Flights.Any(f=>f.Level==level&&f.Cells().Intersect(st.Cells()).Any())){reason="Hier steht schon eine Treppe.";return this;}  // ↳ Zwei Treppen teilen sich keine Zelle, auch keine gleiche an gleicher Stelle.
        var d=new Draft(this);d.Stairs.Add(st);var plan=d.Plan();  // ↳ Entwurf mit der Treppe.
        reason=plan.StairBase(st);return reason==""?plan:this;  // ↳ Unten muss sie passen.
    }  // ↳ Ende von WithStair
    public HousePlan WithoutStair(Cell at,int level){  // ↳ Baut die Treppe auf dieser Zelle ab, kostenlos wie jeder Abriss.
        if(StairAt(at,level) is not {} st)return this;  // ↳ Keine Treppe dort.
        var d=new Draft(this);d.Stairs.Remove(st);return d.Plan();  // ↳ Neuer Entwurf ohne die Treppe.
    }  // ↳ Ende von WithoutStair

    // Einrichten: Aufstellen, Umsetzen, Drehen, Umfärben, Umbenennen, Einlagern und Verkaufen. Ein ungültiger Schritt lässt den Entwurf
    // unverändert und nennt den Grund. Was auf einer Ablage steht, wandert mit seinem Möbel, auch ins Möbellager. Wird das Möbel
    // verkauft, kommt es ins Möbellager. Ein Stück aus dem Lager wird wie beim Umsetzen an seinen neuen Platz gestellt.
    public HousePlan WithItem(string code,Cell at,int facing,out string reason,int level=0){  // ↳ Stellt ein neues Stück in ein Geschoss.
        if(!FurnitureCatalog.TryParse(code,out _,out _)){reason="Dieses Stück gibt es nicht.";return this;}  // ↳ Nur Katalogstücke.
        if(level<0||level>=storeys.Length){reason="In diesem Geschoss steht noch kein Raum.";return this;}  // ↳ Nur in vorhandenen Geschossen.
        if(Furniture.Count+Storage.Count>=FurnitureCatalog.MaxItems){reason=$"Höchstens {FurnitureCatalog.MaxItems} Stücke in einem Haus samt Möbellager.";return this;}  // ↳ Obergrenze.
        int id=AllItems.Select(i=>i.Id).DefaultIfEmpty(0).Max()+1;  // ↳ Neue Kennung hinter der höchsten im Haus und im Lager.
        return Put(new HouseItem(id,code,at.X,at.Z,((facing%4)+4)%4){Level=level},out reason);  // ↳ Prüfen und einsetzen.
    }  // ↳ Ende von WithItem
    public HousePlan Moved(int id,Cell at,int facing,out string reason,int? level=null){  // ↳ Setzt ein Stück um, dreht es, trägt es in ein anderes Geschoss oder stellt es aus dem Möbellager auf, kostenlos.
        if(Owned(id) is not {} old){reason="Dieses Stück steht nicht mehr im Entwurf.";return this;}  // ↳ Kennung muss stimmen.
        int to=level??old.Level;if(to<0||to>=storeys.Length){reason="In diesem Geschoss steht noch kein Raum.";return this;}  // ↳ Zielgeschoss, ohne Angabe das bisherige.
        facing=((facing%4)+4)%4;  // ↳ Richtung 0 bis 3.
        if(old.Kind.Hangs&&Item(id)!=null&&facing!=OnWall(old.Hook).Facing&&at==old.At&&to==old.Level){reason=old.Label+": Dreht sich mit der Wand. Setze das Stück an eine andere Wand.";return this;}  // ↳ Hängendes zeigt immer in den Raum.
        return Put(old with{X=at.X,Z=at.Z,Facing=facing,Level=to},out reason);  // ↳ Prüfen und einsetzen.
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
        d.Items.RemoveAll(i=>i.Id==id||shelf.Contains(i));d.Stored.Add(old);d.Stored.AddRange(shelf);  // ↳ Lage samt Geschoss bleibt als Vorgabe für das Wiederaufstellen.
        reason="";return d.Plan();  // ↳ Neuer Entwurf.
    }  // ↳ Ende von Stowed
    HouseItem[] Carried(HouseItem item)=>Item(item.Id)!=null&&item.Kind is {Stands:true,Shelf:>0}?Furniture.Where(i=>i.Level==item.Level&&i.Kind.Mount==FurnitureMount.Surface&&item.Covers(i.At)).ToArray():[];  // ↳ Ablagestücke eines aufgestellten Möbels im selben Geschoss.
    HousePlan Put(HouseItem item,out string reason){  // ↳ Prüft ein Stück an neuer Lage und nimmt Ablagestücke mit.
        var old=Item(item.Id);var d=new Draft(this);  // ↳ Bisherige Fassung des Stücks, null für Neues und Eingelagertes.
        var carried=old!=null?Carried(old):[];  // ↳ Was auf dem Möbel steht, ein Stück aus dem Lager trägt nichts.
        d.Items.RemoveAll(i=>i.Id==item.Id||carried.Contains(i));d.Stored.RemoveAll(i=>i.Id==item.Id);d.Items.Add(item);  // ↳ Möbel an neuer Lage, aus dem Lager genommen, Ablagestücke kurz herausgenommen.
        var moved=carried.Select(c=>{var (u,v)=old!.Local(c.At);var at=item.Spot(u,v);return c with{X=at.X,Z=at.Z,Facing=((c.Facing-old.Facing+item.Facing)%4+4)%4,Level=item.Level};}).ToArray();  // ↳ Gleiche Stelle auf der Ablage, mitgedreht und im selben Geschoss.
        var plan=d.Plan();reason=plan.Fits(item);if(reason!="")return this;  // ↳ Das Möbel selbst muss passen.
        foreach(var c in moved){reason=plan.Fits(c);if(reason!="")return this;var next=new Draft(plan);next.Items.Add(c);plan=next.Plan();}  // ↳ Dann jedes mitgenommene Stück.
        return plan;  // ↳ Neuer Entwurf.
    }  // ↳ Ende von Put

    // Kosten gegenüber dem gebauten Stand. Abriss kostet nichts und bringt nichts zurück. Verkaufte Möbel bringen den halben Katalogpreis.
    // Jedes Geschoss vergleicht sich mit demselben Geschoss des gebauten Hauses. Neue Wohnfläche über dem Erdgeschoss braucht eine Decke.
    // Das Dach liegt auf dem obersten Geschoss, frei liegende Decken darunter tragen ein Flachdach mit Attika (BP-021.31).
    public HouseBill Bill(HousePlan? built){  // ↳ Vorschau und Abrechnung nennen nur geänderte Flächen (BP-021.27).
        built??=Empty;  // ↳ Ein Neubau vergleicht mit einem leeren Grundstück.
        int walls=0,removed=0,doors=0,windows=0,floorArea=0,slab=0;decimal floorCost=0,coverArea=0,coverCost=0;  // ↳ Summen über alle Geschosse.
        for(int l=0;l<Math.Max(storeys.Length,built.storeys.Length);l++){  // ↳ Geschoss für Geschoss.
            var now=On(l);var was=built.On(l);  // ↳ Entwurf und gebautes Haus in diesem Geschoss.
            walls+=now.Walls.Count(w=>!was.Walls.Contains(w));removed+=was.Walls.Count(w=>!now.Walls.Contains(w));  // ↳ Neue und abgerissene Wandmeter.
            doors+=now.Openings.Count(p=>p.Value==HouseOpening.Door&&was.Openings.GetValueOrDefault(p.Key)!=HouseOpening.Door);  // ↳ Neue Türen, auch an Stelle eines Fensters.
            windows+=now.Openings.Count(p=>p.Value==HouseOpening.Window&&was.Openings.GetValueOrDefault(p.Key)!=HouseOpening.Window);  // ↳ Neue Fenster, auch an Stelle einer Tür.
            foreach(var c in now.Cells){  // ↳ Jede Zelle der Wohnfläche.
                string id=FloorAt(c,l);  // ↳ Boden im Entwurf.
                if(l>0&&!was.RoomOf.ContainsKey(c))slab++;  // ↳ Neue Wohnfläche oben braucht eine Decke darunter.
                if(was.RoomOf.ContainsKey(c)&&built.FloorAt(c,l)==id)continue;  // ↳ Unveränderter Boden kostet nichts.
                floorArea++;floorCost+=HouseCatalog.Find(HouseCatalog.Floors,id)!.Price;  // ↳ Preis je m² des neuen Bodens.
            }  // ↳ Ende der Böden.
            foreach(var w in now.Walls)foreach(bool front in new[]{true,false}){  // ↳ Beide Seiten jedes Wandstücks.
                var side=new WallSide(w,front);string id=SideAt(side,l);  // ↳ Belag im Entwurf.
                if(was.Walls.Contains(w)&&built.SideAt(side,l)==id)continue;  // ↳ Dieselbe Auswahl kostet bei Wiederholung nichts.
                decimal price=HouseCatalog.Find(HouseCatalog.Coverings,id)!.Price;if(price==0)continue;  // ↳ Grundputz ist im Wandpreis enthalten.
                decimal area=HouseCatalog.SideArea-OpeningAt(w,l) switch{HouseOpening.Door=>HouseCatalog.DoorArea,HouseOpening.Window=>HouseCatalog.WindowArea,_=>0};  // ↳ Fläche ohne Öffnung.
                area+=Math.Min(GableOver(side,l),GableBefore(built,side,l));  // ↳ Der schon gebaute Teil eines Giebels trägt denselben Belag, ein neuer Teil zahlt ihn bei den Giebeln (BP-021.33).
                coverArea+=area;coverCost+=area*price;  // ↳ Preis je m² Belag.
            }  // ↳ Ende der Wandseiten.
        }  // ↳ Ende der Geschosse.
        bool reroof=built.Cells.Count>0&&(built.RoofMaterial!=RoofMaterial||built.RoofKind.Id!=RoofKind.Id||built.RoofStep!=RoofStep||built.RoofRidge!=RoofRidge);  // ↳ Neue Deckung, Form, Neigung oder Richtung betrifft das ganze Dach.
        bool sameTop=built.TopLevel==TopLevel;  // ↳ Ein neues oberstes Geschoss trägt ein neues Dach.
        int roofArea=CellsOn(TopLevel).Count(c=>reroof||!sameTop||!built.Inside(c,TopLevel));  // ↳ Sonst nur neu überdachte Fläche.
        decimal roofCost=roofArea*decimal.Round(HouseCatalog.Roofing(RoofMaterial)!.Price*RoofKind.Rate(RoofStep),2);  // ↳ Preis je m² Grundfläche mit dem Faktor von Form und Neigung, Walmdach mittel wie bisher.
        bool recover=built.TerraceMaterial!=TerraceMaterial;  // ↳ Andere Deckung der Flachdächer unter dem Dach.
        for(int l=0;l<TopLevel;l++){  // ↳ Frei liegende Decken unterer Geschosse.
            int open=ExposedOn(l).Count(c=>recover||l>=built.TopLevel||!built.Inside(c,l)||built.Inside(c,l+1));  // ↳ Neu frei liegende Decke oder neue Deckung.
            roofArea+=open;roofCost+=open*decimal.Round(HouseCatalog.Roofing(TerraceMaterial)!.Price*RoofCatalog.Of(RoofCatalog.FlatId).Rate(0),2);  // ↳ Flachdach zum Preis seiner Deckung mit dem Faktor des Flachdachs.
        }  // ↳ Ende der Flachdächer.
        decimal gableArea=0,gableCost=0;  // ↳ Neue Giebelfläche mit Mauerwerk und Belag.
        if(RoofKind.Gables)foreach(var side in RoofModel.Gables.Keys){  // ↳ Jede Außenseite des obersten Geschosses mit Giebel, Walm- und Flachdach rechnen kein Dachfeld.
            decimal now=RoofModel.GableAt(side),before=GableBefore(built,side,TopLevel);  // ↳ Giebel jetzt und im gebauten Haus.
            if(now<=before)continue;  // ↳ Ein kleinerer oder gleicher Giebel kostet nichts und bringt nichts zurück.
            gableArea+=now-before;gableCost+=(now-before)*(RoofCatalog.GablePrice+HouseCatalog.Find(HouseCatalog.Coverings,SideAt(side,TopLevel))!.Price);  // ↳ Mauerwerk mit Grundputz und der Fassadenbelag der Seite.
        }  // ↳ Ende der Giebel.
        var builtStairs=built.Flights.Select(s=>s.Code).ToHashSet();var nowStairs=Flights.Select(s=>s.Code).ToHashSet();  // ↳ Treppen vorher und nachher.
        var fresh=Flights.Where(s=>!builtStairs.Contains(s.Code)).ToArray();int gone=built.Flights.Count(s=>!nowStairs.Contains(s.Code));  // ↳ Neue Treppen kosten, abgebaute bringen nichts zurück.
        int pieces=0,moved=0,stowed=0,sold=0;decimal pieceCost=0,refund=0;  // ↳ Einrichtung: neue und umgefärbte Stücke kosten, Umstellen und Einlagern nicht (BP-021.36, 021.37).
        foreach(var item in AllItems){  // ↳ Jedes Stück im Entwurf, aufgestellt oder eingelagert.
            var was=built.Owned(item.Id);  // ↳ Gleiches Stück im gebauten Haus oder in seinem Lager.
            if(was==null||was.Piece!=item.Piece){pieces++;pieceCost+=item.Kind.Price;continue;}  // ↳ Neu oder neue Variante kostet den Katalogpreis.
            bool placed=Item(item.Id)!=null,stood=built.Item(item.Id)!=null;  // ↳ Wo das Stück jetzt ist und wo es war.
            if(stood&&!placed)stowed++;else if(placed?!stood||was!=item:was.Name!=item.Name)moved++;  // ↳ Eingelagert, aus dem Lager aufgestellt, umgestellt, gedreht, in ein anderes Geschoss getragen oder umbenannt.
        }  // ↳ Ende der Stücke.
        foreach(var was in SoldFrom(built)){sold++;refund+=FurnitureCatalog.Resale(was.Kind);}  // ↳ Verkaufte oder durch ein anderes Stück ersetzte Möbel bringen den halben Katalogpreis.
        return new(walls,removed,doors,windows,floorArea,floorCost,coverArea,decimal.Round(coverCost,2),roofArea,roofCost,pieces,pieceCost,moved,sold,refund,stowed,gableArea,decimal.Round(gableCost,2),  // ↳ Beträge auf ganze Cent.
            slab,slab*HouseCatalog.SlabPrice,fresh.Length,fresh.Sum(s=>s.Kind.Price),gone);  // ↳ Decken, neue und abgebaute Treppen.
    }  // ↳ Ende von Bill
    public decimal GableOver(WallSide side,int level=0)=>level==TopLevel&&RoofKind.Gables?RoofModel.GableAt(side):0;  // ↳ Giebelfläche über einer Außenseite, nur im obersten Geschoss unter dem Dach, ohne Giebelform ohne Rechnung.
    static decimal GableBefore(HousePlan built,WallSide side,int level)=>built.HasWall(side.Wall,level)&&built.Outer(side,level)?built.GableOver(side,level):0;  // ↳ Giebelfläche derselben Außenseite im gebauten Haus.
    public IEnumerable<HouseItem> SoldFrom(HousePlan? built)=>(built??Empty).AllItems.Where(was=>Owned(was.Id) is not {} now||now.Kind.Id!=was.Kind.Id);  // ↳ Stücke des gebauten Hauses, die mit diesem Entwurf verkauft werden.
}  // ↳ Ende von HousePlan
