using System.Buffers;  // ↳ Importiert System.Buffers
using System.Text.Json.Serialization;  // ↳ Importiert System.Text.Json.Serialization

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// 1 m cells, addressed by their lower corner. Movement is centre to centre.
public readonly record struct Cell(int X, int Z)  // ↳ Definiert den Datensatz Cell
{  // ↳ Beginn von Cell
    internal const int Half = 36, Side = 2 * Half, Count = Side * Side;  // ↳ Legt Half, Side, Count vom Typ int an
    [JsonIgnore] public bool Inside => X >= -Half && X < Half && Z >= -Half && Z < Half;  // ↳ Inside liefert X >= -Half && X < Half && Z >= -Half && Z…
    public Cell Offset(int dx, int dz) => new(X + dx, Z + dz);  // ↳ Offset liefert eine neue Instanz mit (X + dx, Z + dz)
    internal int Index => (Z + Half) * Side + X + Half;  // ↳ Index liefert (Z + Half) * Side + X + Half
    internal static Cell At(int index) => new(index % Side - Half, index / Side - Half);  // ↳ At liefert eine neue Instanz mit (index % Side - Half, index / Side - Half)
}  // ↳ Ende von Cell

// Read-only snapshot. An obstacle always wins over a road under the same footprint.
public sealed class WayMap  // ↳ Definiert die Klasse WayMap
{  // ↳ Beginn von WayMap
    const byte Ground = 0, Path = 1, Solid = 2, Brick=3;  // ↳ Legt Ground, Path, Solid, Brick vom Typ byte an
    internal const double Walking = 1.5, Paved = 2.45, Fast=2.85;  // ↳ Gehtempo in m/s auf Boden, Pflaster und schnellen Wegen, Walking gilt auch für Treppen im Eigenheim (BP-021.31).
    static readonly double Diagonal = Math.Sqrt(2);  // ↳ Initialisiert Diagonal mit Math.Sqrt(2)
    static readonly (int dx, int dz)[] Steps =  // ↳ Initialisiert Steps mit [(0,-1), (1,0), (0,1), (-1,0), (1,-1), (1…
        [(0,-1), (1,0), (0,1), (-1,0), (1,-1), (1,1), (-1,1), (-1,-1)];  // ↳ Ergänzt das Feld Steps

    readonly byte[] surface = new byte[Cell.Count];  // ↳ Initialisiert surface mit new byte[Cell.Count]

    readonly Relief? relief;  // ↳ Legt relief vom Typ Relief? an
    public WayMap(IEnumerable<Cell> blocked, IEnumerable<Cell> paths, Relief? terrain=null, IEnumerable<Cell>? pavers=null)  // ↳ Initialisiert eine Instanz von WayMap
    {  // ↳ Beginn von WayMap
        relief=terrain;  // ↳ Setzt relief auf terrain
        foreach (var p in paths) if (p.Inside) surface[p.Index] = Path;  // ↳ Verarbeitet jedes p aus paths
        if(pavers!=null)foreach(var p in pavers)if(p.Inside&&surface[p.Index]==Path)surface[p.Index]=Brick;  // ↳ Führt den Zweig aus, wenn pavers!=null
        foreach (var p in blocked) if (p.Inside) surface[p.Index] = Solid;  // ↳ Verarbeitet jedes p aus blocked
    }  // ↳ Ende von WayMap

    internal MarketHall? Extension {get;init;}  // ↳ Die Markthalle behält ihr eigenes Wegenetz.
    byte[]? blockedEdges;  // ↳ Ein Bit je Laufrichtung speichert gesperrte Abschnitte an freien Wänden.
    static IEnumerable<Cell> GuardArea(Site site){  // ↳ Eine schräge Bewegung kann den Zaun schneiden, obwohl keine der beiden Zielzellen ihn enthält.
        if(site.Fence==null)return site.Cells();  // ↳ Erhält die bisherige Prüfung aller anderen Objekte.
        return from x in Enumerable.Range(-1,3) from z in Enumerable.Range(-1,3) select site.At.Offset(x,z);  // ↳ Prüft auch die acht unmittelbar benachbarten Laufpunkte.
    }
    internal WayMap GuardCorners(IEnumerable<Site> sites){  // ↳ Berechnet die Sperren beim Aufbau der Karte statt bei jeder Wegsuche.
        foreach(var site in sites.Where(b=>b.Solid&&(b.Pivot!=null||b.Fence!=null))){  // ↳ Bei herkömmlichen Bauten ist das ganze Feld schon gesperrt.
            var shape=site.Shape;  // ↳ Dreht die Prüflinien in die Ebene des Gebäudes.
            foreach(var p in GuardArea(site)){  // ↳ Prüft die Randzellen aller freien Grundrisse.
                if(!p.Inside||!Free(p))continue;  // ↳ Gesperrte Mittelpunkte kann keine Route nutzen.
                for(int n=0;n<Steps.Length;n++){  // ↳ Berücksichtigt auch die diagonalen Schritte.
                    var (dx,dz)=Steps[n];var q=p.Offset(dx,dz);  // ↳ Bestimmt das Ziel des Schritts.
                    if(!q.Inside||!Free(q))continue;  // ↳ Die Zielzelle muss grundsätzlich betretbar sein.
                    bool blocked=site.Fence!=null?site.FenceCrosses(p.X+.5,p.Z+.5,q.X+.5,q.Z+.5):  // ↳ Prüft gegen die tatsächlich gezeichneten Riegel und Pfosten.
                        shape.Crosses(p.X+.5,p.Z+.5,q.X+.5,q.Z+.5,Site.Passage);  // ↳ Beibehaltung der bisherigen Prüfung für Gebäude.
                    if(!blocked)continue;  // ↳ Beide Füße müssen an der Ecke vorbeipassen.
                    blockedEdges??=new byte[Cell.Count];  // ↳ Ohne geschnittene Wege bleibt der Speicher frei.
                    blockedEdges[p.Index]|=(byte)(1<<n);  // ↳ Sperrt den Hinweg.
                    blockedEdges[q.Index]|=(byte)(1<<((n&4)|((n+2)&3)));  // ↳ Gegenrichtungen liegen in jeder Vierergruppe um zwei Plätze versetzt.
                }  // ↳ Alle Nachbarschritte dieser Zelle sind erfasst.
            }  // ↳ Schließt den Rand des Bauwerks ab.
        }  // ↳ Alle gesperrten Abschnitte bleiben bis zum nächsten Umbau gültig.
        foreach(var site in sites)if(site.House is {} house)GuardWalls(house);  // ↳ Wände des Eigenheims sperren Kanten, die Räume bleiben begehbar (BP-021.25).
        return this;  // ↳ Gibt die vollständig geprüfte Karte zurück.
    }  // ↳ Ende der geometrischen Wegprüfung.
    // Eine Wand sperrt den geraden Schritt über ihre Kante, außer durch eine Tür. Schräge Schritte durch eine Wandecke
    // sind immer gesperrt, auch neben Türen. So geht die Figur nur gerade durch Türen und nie zwischen zwei Wänden hindurch.
    void GuardWalls(HousePlan house){  // ↳ Trägt alle Wandstücke des Hauses ins Wegnetz ein.
        foreach(var wall in house.WallKeys){  // ↳ Jedes Wandstück einzeln.
            if(house.OpeningAt(wall)!=HouseOpening.Door)Sever(wall.Back,wall.Front);  // ↳ Fenster und geschlossene Wände sperren den Durchgang.
            foreach(var (x,z) in new[]{wall.Start,wall.End}){  // ↳ Beide Ecken des Stücks.
                Sever(new(x-1,z-1),new(x,z));Sever(new(x,z-1),new(x-1,z));  // ↳ Beide Diagonalen durch die Ecke.
            }  // ↳ Ende der Ecken.
        }  // ↳ Ende der Wandstücke.
    }  // ↳ Ende von GuardWalls
    void Sever(Cell p,Cell q){  // ↳ Sperrt den Schritt zwischen zwei Nachbarzellen in beide Richtungen.
        int n=Array.IndexOf(Steps,(q.X-p.X,q.Z-p.Z));  // ↳ Laufrichtung von p nach q.
        blockedEdges??=new byte[Cell.Count];  // ↳ Speicher erst bei der ersten Sperre.
        if(p.Inside)blockedEdges[p.Index]|=(byte)(1<<n);  // ↳ Sperrt den Hinweg.
        if(q.Inside)blockedEdges[q.Index]|=(byte)(1<<((n&4)|((n+2)&3)));  // ↳ Sperrt den Rückweg in der Gegenrichtung.
    }  // ↳ Ende von Sever
    bool Blocked(Cell p,int direction)=>blockedEdges!=null&&p.Inside&&(blockedEdges[p.Index]&(1<<direction))!=0;  // ↳ Nutzt für Reichweite und tatsächliche Route dieselbe Sperre.
    int Size=>Cell.Count+(Extension?.Count??0);  // ↳ Size liefert Cell.Count+(Extension?.Count??0)
    int Slot(Cell c)=>c.Inside?c.Index:Cell.Count+Extension!.Index(c);  // ↳ Slot liefert je nach c.Inside entweder c.Index oder Cell.Count…
    Cell Point(int i)=>i<Cell.Count?Cell.At(i):Extension!.At(i-Cell.Count);  // ↳ Point liefert je nach i<Cell.Count entweder Cell.At(i) oder Extension!.At…
    public bool Free(Cell p) => p.Inside ? surface[p.Index] != Solid : Extension?.Free(p)==true;  // ↳ Free liefert je nach p.Inside entweder surface[p.Index]… oder Extension?.Free(p…

    public double Speed(Cell p) => !p.Inside ? (Free(p)?Paved:0) : surface[p.Index] switch  // ↳ Speed liefert je nach !p.Inside entweder (Free(p)?Paved:0) oder surface[p.Index]…
    {  // ↳ Beginn von Speed
        Ground => Walking,  // ↳ Für Ground gilt Walking
        Path => Paved,  // ↳ Für Path gilt Paved
        Brick => Fast,  // ↳ Für Brick gilt Fast
        _ => 0  // ↳ Für _ gilt 0
    };  // ↳ Ende von Speed

    public bool Edge(Cell from, Cell to)  // ↳ Definiert Edge mit Rückgabetyp bool
    {  // ↳ Beginn von Edge
        if (!Free(from) || !Free(to) || from == to) return false;  // ↳ Liefert false, falls !Free(from) || !Free(to) || from == to
        int dx = to.X - from.X, dz = to.Z - from.Z;  // ↳ Legt dx, dz vom Typ int an
        if (Math.Abs(dx) > 1 || Math.Abs(dz) > 1) return false;  // ↳ Nur die acht direkten Nachbarn kommen infrage.
        if(blockedEdges!=null&&Blocked(from,Array.IndexOf(Steps,(dx,dz))))return false;  // ↳ Auch zwischen zwei freien Mittelpunkten kann eine Ecke liegen.
        // A diagonal needs both shoulders clear, even with just one wall nearby.
        return dx == 0 || dz == 0 || (Free(from.Offset(dx, 0)) && Free(from.Offset(0, dz)));  // ↳ Liefert dx == 0 || dz == 0 || (Free(from.Offset(dx…
    }  // ↳ Ende von Edge

    // Each edge crosses the triangle mesh at half distance. Charge both
    // rises separately, even across a ridge with two level endpoints.
    double Traverse(Cell a, Cell b, bool timing)  // ↳ Definiert Traverse mit Rückgabetyp double
    {  // ↳ Beginn von Traverse
        var half=(a.X==b.X||a.Z==b.Z?.5:Diagonal*.5);  // ↳ Initialisiert half mit (a.X==b.X||a.Z==b.Z?.5:Diagonal*.5)
        if(relief==null)return 2*half;  // ↳ Liefert 2*half, falls relief==null
        double start=relief.Sample(a.X+.5,a.Z+.5),end=relief.Sample(b.X+.5,b.Z+.5);  // ↳ Legt start, end vom Typ double an
        double mid=relief.Sample((a.X+b.X+1)*.5,(a.Z+b.Z+1)*.5);  // ↳ Initialisiert mid mit relief.Sample((a.X+b.X+1)*.5,(a.Z+b.Z+1)*…
        double Leg(double dy)=>Math.Sqrt(half*half+dy*dy)+(timing?Math.Max(0,dy)*1.8:0);  // ↳ Definiert die lokale Funktion Leg
        return Leg(mid-start)+Leg(end-mid);  // ↳ Liefert Leg(mid-start)+Leg(end-mid)
    }  // ↳ Ende von Traverse

    public double Distance(Cell a,Cell b)=>a==b?0:Traverse(a,b,false);  // ↳ Distance liefert je nach a==b entweder 0 oder Traverse(a,b…

    public double Cost(Cell from, Cell to)  // ↳ Definiert Cost mit Rückgabetyp double
    {  // ↳ Beginn von Cost
        if (!Edge(from, to)) return double.PositiveInfinity;  // ↳ Liefert double.PositiveInfinity, falls !Edge(from, to)
        return Traverse(from,to,true) / Speed(to);  // ↳ Liefert Traverse(from,to,true) / Speed(to)
    }  // ↳ Ende von Cost

    // The fastest possible surface everywhere is an admissible lower bound in seconds.
    static double Estimate(Cell a, Cell b)  // ↳ Definiert Estimate mit Rückgabetyp double
    {  // ↳ Beginn von Estimate
        int dx = Math.Abs(a.X - b.X), dz = Math.Abs(a.Z - b.Z);  // ↳ Legt dx, dz vom Typ int an
        return (Math.Max(dx, dz) + Math.Min(dx, dz) * (Diagonal - 1)) / Fast;  // ↳ Liefert (Math.Max(dx, dz) + Math.Min(dx, dz) *…
    }  // ↳ Ende von Estimate

    public List<Cell>? Find(Cell from, Cell to) => Search(from,to,null);  // ↳ Find liefert Search(from,to,null)

    // Dijkstra for the next stop, A* for a fixed destination. Same speed, slopes and corners.
    internal Cell? Nearest(Cell from,HashSet<Cell> goals)  // ↳ Definiert Nearest mit Rückgabetyp Cell?
    {  // ↳ Beginn von Nearest
        if(goals.Count==0)return null;  // ↳ Liefert null, falls goals.Count==0
        var path=Search(from,from,goals);  // ↳ Initialisiert path mit Search(from,from,goals)
        return path==null?null:path.Count==0?from:path[^1];  // ↳ Liefert je nach path==null entweder null oder path.Count=…
    }  // ↳ Ende von Nearest
    List<Cell>? Search(Cell from, Cell to,HashSet<Cell>? goals)  // ↳ Definiert Search mit Rückgabetyp List<Cell>?
    {  // ↳ Beginn von Search
        if (!Free(from) || !Free(to)) return null;  // ↳ Liefert null, falls !Free(from) || !Free(to)
        if (goals?.Contains(from)??from==to) return [];  // ↳ Liefert [], falls goals?.Contains(from)??from==to
        var best = ArrayPool<double>.Shared.Rent(Size);  // ↳ Initialisiert best mit ArrayPool<double>.Shared.Rent(Size)
        var previous = ArrayPool<int>.Shared.Rent(Size);  // ↳ Initialisiert previous mit ArrayPool<int>.Shared.Rent(Size)
        try  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        {  // ↳ Beginn von geschützter Abschnitt
            Array.Fill(best, double.PositiveInfinity, 0, Size);  // ↳ Ruft Array.Fill auf
            best[Slot(from)] = 0;  // ↳ Setzt best[Slot(from)] auf 0
            // Resolve equal total times by remaining distance and stable map index.
            var open = new PriorityQueue<(Cell point, double seconds), (double total, double left, int index)>();  // ↳ Initialisiert open mit ein neues Objekt vom Typ PriorityQueue<(Cell point, double seconds)…
            open.Enqueue((from, 0), (0, 0, Slot(from)));  // ↳ Ruft open.Enqueue auf
            while (open.TryDequeue(out var entry, out _))  // ↳ Wiederholt den Block, solange open.TryDequeue(out var entry, out _)
            {  // ↳ Beginn von while-Schleife
                var (p, spent) = entry;  // ↳ Setzt var (p, spent) auf entry
                if (spent > best[Slot(p)]) continue;  // ↳ Wechselt zum nächsten Durchlauf, falls spent > best[Slot(p)]
                if (goals?.Contains(p)??p==to)  // ↳ Führt den Zweig aus, wenn goals?.Contains(p)??p==to
                {  // ↳ Beginn von Bedingung goals?.Contains(p)??p==to
                    List<Cell> route = [];  // ↳ Initialisiert route mit []
                    for (int i = Slot(p); i != Slot(from); i = previous[i]) route.Add(Point(i));  // ↳ Wiederholt den Schritt, solange i != Slot(from)
                    route.Reverse();  // ↳ Ruft route.Reverse auf
                    return route;  // ↳ Liefert route
                }  // ↳ Ende von Bedingung goals?.Contains(p)??p==to
                foreach (var (dx, dz) in Steps)  // ↳ Setzt Search fort
                {  // ↳ Beginn von while-Schleife
                    var next = p.Offset(dx, dz);  // ↳ Initialisiert next mit p.Offset(dx, dz)
                    double elapsed = spent + Cost(p, next);  // ↳ Initialisiert elapsed mit spent + Cost(p, next)
                    if (double.IsInfinity(elapsed) || elapsed >= best[Slot(next)]) continue;  // ↳ Wechselt zum nächsten Durchlauf, falls double.IsInfinity(elapsed) || elapsed >=…
                    best[Slot(next)] = elapsed;  // ↳ Setzt best[Slot(next)] auf elapsed
                    previous[Slot(next)] = Slot(p);  // ↳ Setzt previous[Slot(next)] auf Slot(p)
                    double left = goals==null?Estimate(next, to):0;  // ↳ Initialisiert left mit je nach goals==null entweder Estimate(next, to… oder 0
                    open.Enqueue((next, elapsed), (elapsed + left, left, Slot(next)));  // ↳ Ruft open.Enqueue auf
                }  // ↳ Ende von while-Schleife
            }  // ↳ Ende von while-Schleife
            return null;  // ↳ Liefert null
        }  // ↳ Ende von geschützter Abschnitt
        finally  // ↳ Führt die Abschlussarbeiten auch im Fehlerfall aus
        {  // ↳ Beginn von Aufräumarbeiten
            ArrayPool<double>.Shared.Return(best);  // ↳ Ruft Return mit best auf
            ArrayPool<int>.Shared.Return(previous);  // ↳ Ruft Return mit previous auf
        }  // ↳ Ende von Aufräumarbeiten
    }  // ↳ Ende von Search

    // Every legal diagonal can be replaced by two cardinal steps. One four-way
    // flood therefore answers all entrance checks, without constructing routes.
    // The surface never mutates. Reuse the last flood for the whole brush preview
    // and invalidate it naturally by replacing the map when any site is changed.
    sealed record Flood(Cell Source, byte[] Seen);  // ↳ Definiert den Datensatz Flood
    volatile Flood? lastFlood;  // ↳ Legt lastFlood vom Typ Flood? an
    public bool Connected(Cell start, IEnumerable<Cell> required)  // ↳ Definiert Connected mit Rückgabetyp bool
    {  // ↳ Beginn von Connected
        if (!Free(start)) return false;  // ↳ Liefert false, falls !Free(start)
        var area = lastFlood;  // ↳ Initialisiert area mit lastFlood
        if (area == null || area.Source != start)  // ↳ Setzt lastFlood auf area = new Flood(start, FloodFrom(start)), falls area == null || area.Source != start
            lastFlood = area = new Flood(start, FloodFrom(start));  // ↳ Setzt lastFlood auf area = new Flood(start, FloodFrom(start))
        foreach (var p in required) if (!Free(p) || area.Seen[Slot(p)] == 0) return false;  // ↳ Verarbeitet jedes p aus required
        return true;  // ↳ Liefert true
    }  // ↳ Ende von Connected

    byte[] FloodFrom(Cell start)  // ↳ Definiert FloodFrom mit Rückgabetyp byte[]
    {  // ↳ Beginn von FloodFrom
        var seen = new byte[Size];  // ↳ Initialisiert seen mit new byte[Size]
        int[]? buffer=null;  // ↳ Initialisiert buffer mit null
        Span<int> queue = Size<=7168?stackalloc int[Size]:(buffer=ArrayPool<int>.Shared.Rent(Size));  // ↳ Initialisiert queue mit je nach Size<=7168 entweder stackalloc int… oder (buffer=ArrayPool…
        int head = 0, tail = 0;  // ↳ Legt head, tail vom Typ int an
        seen[Slot(start)] = 1;  // ↳ Setzt seen[Slot(start)] auf 1
        queue[tail++] = Slot(start);  // ↳ Setzt queue[tail++] auf Slot(start)
        while (head < tail)  // ↳ Wiederholt den Block, solange head < tail
        {  // ↳ Beginn von while-Schleife
            var p = Point(queue[head++]);  // ↳ Initialisiert p mit Point(queue[head++])
            for (int n = 0; n < 4; n++)  // ↳ Wiederholt den Schritt, solange n < 4
            {  // ↳ Beginn von Zählschleife
                var (dx, dz) = Steps[n];  // ↳ Setzt var (dx, dz) auf Steps[n]
                var next = p.Offset(dx, dz);  // ↳ Initialisiert next mit p.Offset(dx, dz)
                if (!Free(next) || seen[Slot(next)] != 0 || Blocked(p,n)) continue;  // ↳ Reichweite darf keine gesperrte Hauskante überspringen.
                seen[Slot(next)] = 1;  // ↳ Setzt seen[Slot(next)] auf 1
                queue[tail++] = Slot(next);  // ↳ Setzt queue[tail++] auf Slot(next)
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von while-Schleife
        if(buffer!=null)ArrayPool<int>.Shared.Return(buffer);  // ↳ Ruft Return mit buffer auf, falls buffer!=null
        return seen;  // ↳ Liefert seen
    }  // ↳ Ende von FloodFrom
}  // ↳ Ende von WayMap