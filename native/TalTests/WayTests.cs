namespace Tal;

public static class WayTests
{
    static void Check(bool ok, string detail)
    {
        if (!ok) throw new InvalidOperationException("Wegprüfung · " + detail);
    }

    static double Journey(WayMap map, Cell start, Cell goal, List<Cell> route)
    {
        double seconds = 0;
        var p = start;
        foreach (var q in route)
        {
            Check(map.Edge(p, q), $"ungültiger Schritt {p} → {q}");
            seconds += map.Cost(p, q);
            p = q;
        }
        Check(p == goal, "Ziel fehlt");
        return seconds;
    }

    public static void Run()
    {
        Cell origin = new(0, 0), west = new(-36, -36), east = new(35, 35);
        var empty = new WayMap([], []);
        Check(empty.Find(origin, origin) is { Count: 0 }, "am Ziel");
        var diagonal = empty.Find(west, east)!;
        Check(diagonal.Count == 71 && Math.Abs(Journey(empty, west, east, diagonal) - 71 * Math.Sqrt(2) / 1.5) < 1e-8, "Kartendiagonale");
        Check(empty.Connected(west, [east, origin, west]), "Kartenränder");
        foreach (Cell invalid in new Cell[] { new(-37, 0), new(36, 0), new(0, -37), new(0, 36), new(int.MinValue, int.MaxValue) })
        {
            Check(!invalid.Inside && empty.Find(origin, invalid) == null && !empty.Edge(origin, invalid), "Grenze");
            Check(!empty.Connected(origin, [invalid]) && double.IsPositiveInfinity(empty.Cost(invalid, origin)), "Ziel außerhalb");
        }
        Check(!empty.Edge(origin, origin) && !empty.Edge(origin, new(2, 0)), "Nullschritt oder Sprung");
        var corner = new WayMap([new(1, 0)], [new(1, 0), new(1, 1)]);
        Check(corner.Speed(new(1, 0)) == 0 && corner.Speed(new(1, 1)) == 2.45 && corner.Speed(origin) == 1.5, "Belag");
        Check(!corner.Edge(origin, new(1, 1)) && !corner.Edge(new(1, 1), origin), "eine Wand an der Diagonale");
        Check(corner.Find(origin, new(1, 1))!.SequenceEqual(new Cell[] { new(0, 1), new(1, 1) }), "Umweg");
        Check(corner.Find(new(1, 0), new(1, 0)) == null && !corner.Connected(new(1, 0), []), "gesperrter Start");
        Check(!corner.Connected(origin, [new(1, 0)]) && corner.Find(origin, new(1, 0)) == null, "gesperrter Eingang");
        var fence = Enumerable.Range(-36, 72).Select(z => new Cell(1, z)).ToList();
        var closed = new WayMap(fence, []);
        fence.Remove(new(1, 35));
        var gate = new WayMap(fence, []);
        Check(!closed.Connected(origin, [west, east]) && closed.Find(origin, east) is null, "Zaun");
        Check(gate.Connected(origin, [west, east]) && gate.Find(origin, east)!.Contains(new(1, 35)), "einziges Tor");
        var road = Enumerable.Range(0, 16).Select(x => new Cell(x, 2));
        var fast = new WayMap([], road);
        var trip = fast.Find(origin, new(15, 0))!;
        Check(trip.Any(p => p.Z == 2) && Journey(fast, origin, new(15, 0), trip) < 15 / 1.5, "längerer, schnellerer Weg");
        Check(Math.Abs(fast.Cost(new(0, 1), new(0, 2)) - 1 / 2.45) < 1e-10 &&
              Math.Abs(fast.Cost(new(0, 2), new(0, 1)) - 1 / 1.5) < 1e-10, "Geschwindigkeit der Zielzelle");
        for (int seed = 0; seed < 48; seed++) Reference(seed);
    }

    // Independent Dijkstra oracle inside a closed, seeded 13 m courtyard.
    static void Reference(int seed)
    {
        var random = new Random(seed);
        const int n = 13;
        Cell start = new(0, 0), target = new(n - 1, n - 1);
        HashSet<Cell> blocks = [], tracks = [];
        for (int x = -1; x <= n; x++)
            for (int z = -1; z <= n; z++)
            {
                Cell p = new(x, z);
                if (x == -1 || z == -1 || x == n || z == n ||
                    p != start && p != target && random.NextDouble() < .23) blocks.Add(p);
                if (random.NextDouble() < .36) tracks.Add(p);
            }
        var open = new PriorityQueue<Cell, double>();
        var distances = new Dictionary<Cell, double> { [start] = 0 };
        open.Enqueue(start, 0);
        while (open.TryDequeue(out var a, out var cost))
        {
            if (cost > distances[a]) continue;
            for (int x = a.X - 1; x <= a.X + 1; x++)
                for (int z = a.Z - 1; z <= a.Z + 1; z++)
                {
                    Cell b = new(x, z);
                    if (a == b || blocks.Contains(b) || blocks.Contains(new(a.X, z)) || blocks.Contains(new(x, a.Z))) continue;
                    double d = cost + Math.Sqrt(Math.Abs(x - a.X) + Math.Abs(z - a.Z)) / (tracks.Contains(b) ? 2.45 : 1.5);
                    if (distances.TryGetValue(b, out var old) && old <= d) continue;
                    open.Enqueue(b, d);
                    distances[b] = d;
                }
        }
        bool reached = distances.TryGetValue(target, out var best);
        var map = new WayMap(blocks, tracks);
        var route = map.Find(start, target);
        Check(map.Connected(start, [target]) == reached && (route is not null) == reached, $"Erreichbarkeit {seed}");
        if (route is null) return;
        Check(Math.Abs(Journey(map, start, target, route) - best) < 1e-8, $"Zeitminimum {seed}");
        var reversed = new WayMap(blocks.Reverse(), tracks.Reverse());
        Check(route.SequenceEqual(reversed.Find(start, target)!), $"deterministische Route {seed}");
    }
}
