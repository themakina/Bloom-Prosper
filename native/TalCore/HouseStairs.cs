using System.Text.Json.Serialization;  // ↳ Steuert, welche Teile von Geschossen und Treppen im Spielstand stehen.
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Geschosse und Treppen des Eigenheims (BP-021.31): Stufe 5 des Hausbaus, Plan in ROADMAP.md unter „Zuhause ausbauen“.
// Ein Obergeschoss steht nur über Räumen des Geschosses darunter. Es hat eigene Wände, Türen, Fenster, Böden und Beläge,
// aber keine Tür ins Freie. Erreichbar ist es nur über eine Treppe: Sie steht im unteren Geschoss, belegt dort ihre Stufen
// und öffnet darüber die Decke. Unten tritt man am Antritt auf, oben verlässt man sie am Austritt. Antritt, Stufen und
// Austritt bleiben frei von Möbeln. Ohne durchgehende Treppe bleibt das obere Geschoss gesperrt (Check in HousePlan.cs).
// Die Hofperson betritt ein Obergeschoss nur für eine Tätigkeit im Haus: Der Weg im Kern endet am Antritt im Erdgeschoss,
// der Auftrag trägt die Laufmeter hinauf (TaskOrder.Climb) und dauert hin und zurück entsprechend länger (Valley.Length).

/// <summary>Eine Treppenform: Maß, Antritt, Austritt und Stufenweg in eigenen Achsen wie bei Möbeln.</summary>
/// <remarks>u läuft quer über die Breite von links nach rechts, v über die Tiefe von hinten (0) nach vorn. Der Antritt liegt
/// vor der Vorderkante, die Stufen steigen gegen die Bedienseite nach hinten. Run zählt die Laufmeter der Treppe für die Zeit.</remarks>
public sealed record StairKind(string Id,string Name,int Width,int Depth,decimal Price,(int U,int V) Foot,(int U,int V) Exit,(int U,int V)[] Path,int Run,string Advice);  // ↳ Kennung, Name, Maß, Preis, Antritt, Austritt, Stufenfolge, Laufmeter und Erklärung.

/// <summary>Katalog der Treppen mit vier Formen und fünf Ausführungen. Die Ausführung ändert den Preis nicht.</summary>
public static class StairCatalog  // ↳ Eine Quelle für Kern, Werkzeug, Proben und 3D-Modell.
{  // ↳ Beginn von StairCatalog
    public static readonly StairKind[] Kinds=[  // ↳ Vier Formen in der Reihenfolge der Auswahl.
        new("gerade","Gerade Treppe",1,4,120m,(0,4),(0,-1),[(0,3),(0,2),(0,1),(0,0)],8,"Ein Lauf über vier Meter, schmal an einer Wand entlang."),  // ↳ Antritt vorn, Austritt hinter dem obersten Meter.
        new("winkelrechts","Winkeltreppe rechts",2,3,160m,(0,3),(2,0),[(0,2),(0,1),(0,0),(1,0)],8,"Mit Podest im Winkel, oben geht es nach rechts weiter."),  // ↳ Links hinauf, hinten nach rechts.
        new("winkellinks","Winkeltreppe links",2,3,160m,(1,3),(-1,0),[(1,2),(1,1),(1,0),(0,0)],8,"Mit Podest im Winkel, oben geht es nach links weiter."),  // ↳ Rechts hinauf, hinten nach links.
        new("wendel","Wendeltreppe",2,2,210m,(0,2),(1,2),[(0,1),(0,0),(1,0),(1,1)],7,"Windet sich auf 2 × 2 m um eine Spindel, Antritt und Austritt liegen vorn nebeneinander.")];  // ↳ Kleinste Grundfläche zum höchsten Preis.
    public static readonly HouseShade[] Finishes=[new("eiche","Eiche",0xb48a62),new("nuss","Nussbaum",0x6f4b33),new("weiss","Weiß lackiert",0xece6da),  // ↳ Holz natur, dunkel und lackiert.
        new("stein","Naturstein",0xc9c2b4),new("stahl","Stahl",0x4a4c50)];  // ↳ Stein und Metall.
    public const string Default="gerade.eiche";  // ↳ Vorgabe beim ersten Öffnen des Treppenwerkzeugs.
    public static StairKind? Find(string id)=>Array.Find(Kinds,k=>k.Id==id);  // ↳ Unbekannte Kennungen ergeben null.
    public static bool TryParse(string? code,out StairKind kind,out HouseShade finish){  // ↳ Liest „form.ausführung“.
        kind=null!;finish=null!;int dot=code?.IndexOf('.')??-1;if(dot<=0)return false;  // ↳ Ohne Punkt keine Treppe.
        var k=Find(code![..dot]);var f=Array.Find(Finishes,s=>s.Id==code[(dot+1)..]);if(k==null||f==null)return false;  // ↳ Form und Ausführung aus dem Katalog.
        kind=k;finish=f;return true;  // ↳ Gelesen.
    }  // ↳ Ende von TryParse
    public static string Label(string code)=>TryParse(code,out var k,out var f)?$"{k.Name} · {f.Name}":code;  // ↳ Name mit Ausführung für Listen und Meldungen.
}  // ↳ Ende von StairCatalog

/// <summary>Eine Treppe im Grundriss: „form.ausführung“, nordwestliche Zelle, Richtung des Antritts und das Geschoss, in dem sie steht.</summary>
public sealed record HouseStair(string Piece,int X,int Z,int Facing)  // ↳ Facing wie bei Möbeln: 0 Süd, 1 Ost, 2 Nord, 3 West.
{  // ↳ Beginn von HouseStair
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Level {get;init;}  // ↳ Unteres Geschoss der Treppe, 0 ist das Erdgeschoss.
    [JsonIgnore] public StairKind Kind=>StairCatalog.Find(Piece[..Math.Max(0,Piece.IndexOf('.'))])!;  // ↳ Form, im Grundriss schon geprüft.
    [JsonIgnore] public string Finish=>Piece[(Piece.IndexOf('.')+1)..];  // ↳ Kennung der Ausführung.
    [JsonIgnore] public Cell At=>new(X,Z);  // ↳ Nordwestliche Zelle.
    [JsonIgnore] public int Wide=>Facing%2==0?Kind.Width:Kind.Depth;  // ↳ Ausdehnung von West nach Ost nach dem Drehen.
    [JsonIgnore] public int Deep=>Facing%2==0?Kind.Depth:Kind.Width;  // ↳ Ausdehnung von Nord nach Süd nach dem Drehen.
    [JsonIgnore] public string Label=>StairCatalog.Label(Piece);  // ↳ Name mit Ausführung.
    [JsonIgnore] public string Code=>$"{Level}:{Piece}:{X},{Z}:{Facing}";  // ↳ Kurzform für Signatur und Vergleich mit dem gebauten Haus.
    public IEnumerable<Cell> Cells(){for(int z=0;z<Deep;z++)for(int x=0;x<Wide;x++)yield return new(X+x,Z+z);}  // ↳ Belegte Zellen in Lesereihenfolge.
    public bool Covers(Cell c)=>c.X>=X&&c.X<X+Wide&&c.Z>=Z&&c.Z<Z+Deep;  // ↳ Ob die Zelle unter den Stufen liegt.
    // Eigene Achsen wie bei HouseItem.Spot: u quer über die Breite, v von hinten nach vorn. Auch Stellen außerhalb der Fläche.
    public Cell Spot(int u,int v){  // ↳ Zelle zu einer Stelle in eigenen Achsen.
        var (rx,rz)=Facing switch{0=>(1,0),1=>(0,-1),2=>(-1,0),_=>(0,1)};var (ax,az)=Facing switch{0=>(0,1),1=>(1,0),2=>(0,-1),_=>(-1,0)};  // ↳ Querachse und Richtung nach vorn in Hofmetern.
        double lu=u+.5-Kind.Width*.5,lv=v+.5-Kind.Depth*.5,cx=X+Wide*.5,cz=Z+Deep*.5;  // ↳ Abstand zur Mitte und Mitte der Fläche.
        return new((int)Math.Floor(cx+rx*lu+ax*lv),(int)Math.Floor(cz+rz*lu+az*lv));  // ↳ Halbe Meter liegen genau, darum ohne Rundungsfehler.
    }  // ↳ Ende von Spot
    [JsonIgnore] public Cell Foot=>Spot(Kind.Foot.U,Kind.Foot.V);  // ↳ Antritt im unteren Geschoss vor der ersten Stufe.
    [JsonIgnore] public Cell Exit=>Spot(Kind.Exit.U,Kind.Exit.V);  // ↳ Austritt im oberen Geschoss hinter der letzten Stufe.
    public IEnumerable<Cell> Treads()=>Kind.Path.Select(p=>Spot(p.U,p.V));  // ↳ Zellen der Stufen von unten nach oben.
}  // ↳ Ende von HouseStair

/// <summary>Ein Obergeschoss im Spielstand: Wände, Türen, Fenster und abweichende Beläge. Möbel und Treppen tragen ihr Geschoss selbst.</summary>
public sealed record HouseStorey(string[] Walls,  // ↳ Wandstücke in kanonischer Reihenfolge, leer nur bei einem Geschoss, in dem noch etwas steht.
    [property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] string[]? Doors=null,  // ↳ Wandstücke mit Tür.
    [property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] string[]? Windows=null,  // ↳ Wandstücke mit Fenster.
    [property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] Dictionary<string,string>? Floors=null,  // ↳ Abweichende Böden je Zelle „x,z“.
    [property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] Dictionary<string,string>? Sides=null);  // ↳ Abweichende Beläge je Wandseite.
