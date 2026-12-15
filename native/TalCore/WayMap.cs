using System.Buffers;
using System.Text.Json.Serialization;

namespace Tal;

// 1 m cells, addressed by their lower corner. Movement is centre to centre.
public readonly record struct Cell(int X, int Z)
{
    internal const int Half = 36, Side = 2 * Half, Count = Side * Side;
    [JsonIgnore] public bool Inside => X >= -Half && X < Half && Z >= -Half && Z < Half;
    public Cell Offset(int dx, int dz) => new(X + dx, Z + dz);
    internal int Index => (Z + Half) * Side + X + Half;
    internal static Cell At(int index) => new(index % Side - Half, index / Side - Half);
}

// Read-only snapshot. An obstacle always wins over a road under the same footprint.
public sealed class WayMap
{
    const byte Ground = 0, Path = 1, Solid = 2, Brick=3;
    const double Walking = 1.5, Paved = 2.45, Fast=2.85;
    static readonly double Diagonal = Math.Sqrt(2);
    static readonly (int dx, int dz)[] Steps =
        [(0,-1), (1,0), (0,1), (-1,0), (1,-1), (1,1), (-1,1), (-1,-1)];

    readonly byte[] surface = new byte[Cell.Count];

    readonly Relief? relief;
    public WayMap(IEnumerable<Cell> blocked, IEnumerable<Cell> paths, Relief? terrain=null, IEnumerable<Cell>? pavers=null)
    {
        relief=terrain;
        foreach (var p in paths) if (p.Inside) surface[p.Index] = Path;
        if(pavers!=null)foreach(var p in pavers)if(p.Inside&&surface[p.Index]==Path)surface[p.Index]=Brick;
        foreach (var p in blocked) if (p.Inside) surface[p.Index] = Solid;
    }

    internal MarketHall? Extension {get;init;}
    int Size=>Cell.Count+(Extension?.Count??0);
    int Slot(Cell c)=>c.Inside?c.Index:Cell.Count+Extension!.Index(c);
    Cell Point(int i)=>i<Cell.Count?Cell.At(i):Extension!.At(i-Cell.Count);
    public bool Free(Cell p) => p.Inside ? surface[p.Index] != Solid : Extension?.Free(p)==true;

    public double Speed(Cell p) => !p.Inside ? (Free(p)?Paved:0) : surface[p.Index] switch
    {
        Ground => Walking,
        Path => Paved,
        Brick => Fast,
        _ => 0
    };

    public bool Edge(Cell from, Cell to)
    {
        if (!Free(from) || !Free(to) || from == to) return false;
        int dx = to.X - from.X, dz = to.Z - from.Z;
        if (Math.Abs(dx) > 1 || Math.Abs(dz) > 1) return false;
        // A diagonal needs both shoulders clear, even with just one wall nearby.
        return dx == 0 || dz == 0 || (Free(from.Offset(dx, 0)) && Free(from.Offset(0, dz)));
    }

    // Each edge crosses the triangle mesh at half distance. Charge both
    // rises separately, even across a ridge with two level endpoints.
    double Traverse(Cell a, Cell b, bool timing)
    {
        var half=(a.X==b.X||a.Z==b.Z?.5:Diagonal*.5);
        if(relief==null)return 2*half;
        double start=relief.Sample(a.X+.5,a.Z+.5),end=relief.Sample(b.X+.5,b.Z+.5);
        double mid=relief.Sample((a.X+b.X+1)*.5,(a.Z+b.Z+1)*.5);
        double Leg(double dy)=>Math.Sqrt(half*half+dy*dy)+(timing?Math.Max(0,dy)*1.8:0);
        return Leg(mid-start)+Leg(end-mid);
    }

    public double Distance(Cell a,Cell b)=>a==b?0:Traverse(a,b,false);

    public double Cost(Cell from, Cell to)
    {
        if (!Edge(from, to)) return double.PositiveInfinity;
        return Traverse(from,to,true) / Speed(to);
    }

    // The fastest possible surface everywhere is an admissible lower bound in seconds.
    static double Estimate(Cell a, Cell b)
    {
        int dx = Math.Abs(a.X - b.X), dz = Math.Abs(a.Z - b.Z);
        return (Math.Max(dx, dz) + Math.Min(dx, dz) * (Diagonal - 1)) / Fast;
    }

    public List<Cell>? Find(Cell from, Cell to) => Search(from,to,null);

    // Dijkstra for the next stop, A* for a fixed destination. Same speed, slopes and corners.
    internal Cell? Nearest(Cell from,HashSet<Cell> goals)
    {
        if(goals.Count==0)return null;
        var path=Search(from,from,goals);
        return path==null?null:path.Count==0?from:path[^1];
    }
    List<Cell>? Search(Cell from, Cell to,HashSet<Cell>? goals)
    {
        if (!Free(from) || !Free(to)) return null;
        if (goals?.Contains(from)??from==to) return [];
        var best = ArrayPool<double>.Shared.Rent(Size);
        var previous = ArrayPool<int>.Shared.Rent(Size);
        try
        {
            Array.Fill(best, double.PositiveInfinity, 0, Size);
            best[Slot(from)] = 0;
            // Resolve equal total times by remaining distance and stable map index.
            var open = new PriorityQueue<(Cell point, double seconds), (double total, double left, int index)>();
            open.Enqueue((from, 0), (0, 0, Slot(from)));
            while (open.TryDequeue(out var entry, out _))
            {
                var (p, spent) = entry;
                if (spent > best[Slot(p)]) continue;
                if (goals?.Contains(p)??p==to)
                {
                    List<Cell> route = [];
                    for (int i = Slot(p); i != Slot(from); i = previous[i]) route.Add(Point(i));
                    route.Reverse();
                    return route;
                }
                foreach (var (dx, dz) in Steps)
                {
                    var next = p.Offset(dx, dz);
                    double elapsed = spent + Cost(p, next);
                    if (double.IsInfinity(elapsed) || elapsed >= best[Slot(next)]) continue;
                    best[Slot(next)] = elapsed;
                    previous[Slot(next)] = Slot(p);
                    double left = goals==null?Estimate(next, to):0;
                    open.Enqueue((next, elapsed), (elapsed + left, left, Slot(next)));
                }
            }
            return null;
        }
        finally
        {
            ArrayPool<double>.Shared.Return(best);
            ArrayPool<int>.Shared.Return(previous);
        }
    }

    // Every legal diagonal can be replaced by two cardinal steps. One four-way
    // flood therefore answers all entrance checks, without constructing routes.
    // The surface never mutates. Reuse the last flood for the whole brush preview
    // and invalidate it naturally by replacing the map when any site is changed.
    sealed record Flood(Cell Source, byte[] Seen);
    volatile Flood? lastFlood;
    public bool Connected(Cell start, IEnumerable<Cell> required)
    {
        if (!Free(start)) return false;
        var area = lastFlood;
        if (area == null || area.Source != start)
            lastFlood = area = new Flood(start, FloodFrom(start));
        foreach (var p in required) if (!Free(p) || area.Seen[Slot(p)] == 0) return false;
        return true;
    }

    byte[] FloodFrom(Cell start)
    {
        var seen = new byte[Size];
        int[]? buffer=null;
        Span<int> queue = Size<=7168?stackalloc int[Size]:(buffer=ArrayPool<int>.Shared.Rent(Size));
        int head = 0, tail = 0;
        seen[Slot(start)] = 1;
        queue[tail++] = Slot(start);
        while (head < tail)
        {
            var p = Point(queue[head++]);
            for (int n = 0; n < 4; n++)
            {
                var (dx, dz) = Steps[n];
                var next = p.Offset(dx, dz);
                if (!Free(next) || seen[Slot(next)] != 0) continue;
                seen[Slot(next)] = 1;
                queue[tail++] = Slot(next);
            }
        }
        if(buffer!=null)ArrayPool<int>.Shared.Return(buffer);
        return seen;
    }
}