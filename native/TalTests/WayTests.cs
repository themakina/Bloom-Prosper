namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public static class WayTests  // ↳ Definiert die Klasse WayTests
{  // ↳ Beginn von WayTests
    static void Check(bool ok, string detail)  // ↳ Definiert die Aktion Check
    {  // ↳ Beginn von Check
        if (!ok) throw new InvalidOperationException("Wegprüfung · " + detail);  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls !ok
    }  // ↳ Ende von Check

    static double Journey(WayMap map, Cell start, Cell goal, List<Cell> route)  // ↳ Definiert Journey mit Rückgabetyp double
    {  // ↳ Beginn von Journey
        double seconds = 0;  // ↳ Initialisiert seconds mit 0
        var p = start;  // ↳ Initialisiert p mit start
        foreach (var q in route)  // ↳ Verarbeitet jedes q aus route
        {  // ↳ Beginn von Schleife über route
            Check(map.Edge(p, q), $"ungültiger Schritt {p} → {q}");  // ↳ Prüft map.Edge(p, q)
            seconds += map.Cost(p, q);  // ↳ Ergänzt seconds um map.Cost(p, q)
            p = q;  // ↳ Setzt p auf q
        }  // ↳ Ende von Schleife über route
        Check(p == goal, "Ziel fehlt");  // ↳ Prüft „Ziel fehlt“
        return seconds;  // ↳ Liefert seconds
    }  // ↳ Ende von Journey

    public static void Run()  // ↳ Definiert die Aktion Run
    {  // ↳ Beginn von Run
        Cell origin = new(0, 0), west = new(-36, -36), east = new(35, 35);  // ↳ Legt origin, west, east vom Typ Cell an
        var empty = new WayMap([], []);  // ↳ Initialisiert empty mit ein neues Objekt vom Typ WayMap
        Check(empty.Find(origin, origin) is { Count: 0 }, "am Ziel");  // ↳ Prüft „am Ziel“
        var diagonal = empty.Find(west, east)!;  // ↳ Initialisiert diagonal mit empty.Find(west, east)!
        Check(diagonal.Count == 71 && Math.Abs(Journey(empty, west, east, diagonal) - 71 * Math.Sqrt(2) / 1.5) < 1e-8, "Kartendiagonale");  // ↳ Prüft „Kartendiagonale“
        Check(empty.Connected(west, [east, origin, west]), "Kartenränder");  // ↳ Prüft „Kartenränder“
        foreach (Cell invalid in new Cell[] { new(-37, 0), new(36, 0), new(0, -37), new(0, 36), new(int.MinValue, int.MaxValue) })  // ↳ Verarbeitet jedes invalid aus new Cell[] { new(-37, 0), new(36, 0), new…
        {  // ↳ Beginn von Schleife über new Cell[] { new(-37, 0),…
            Check(!invalid.Inside && empty.Find(origin, invalid) == null && !empty.Edge(origin, invalid), "Grenze");  // ↳ Prüft „Grenze“
            Check(!empty.Connected(origin, [invalid]) && double.IsPositiveInfinity(empty.Cost(invalid, origin)), "Ziel außerhalb");  // ↳ Prüft „Ziel außerhalb“
        }  // ↳ Ende von Schleife über new Cell[] { new(-37, 0),…
        Check(!empty.Edge(origin, origin) && !empty.Edge(origin, new(2, 0)), "Nullschritt oder Sprung");  // ↳ Prüft „Nullschritt oder Sprung“
        var corner = new WayMap([new(1, 0)], [new(1, 0), new(1, 1)]);  // ↳ Initialisiert corner mit ein neues Objekt vom Typ WayMap
        Check(corner.Speed(new(1, 0)) == 0 && corner.Speed(new(1, 1)) == 2.45 && corner.Speed(origin) == 1.5, "Belag");  // ↳ Prüft „Belag“
        Check(!corner.Edge(origin, new(1, 1)) && !corner.Edge(new(1, 1), origin), "eine Wand an der Diagonale");  // ↳ Prüft „eine Wand an der Diagonale“
        Check(corner.Find(origin, new(1, 1))!.SequenceEqual(new Cell[] { new(0, 1), new(1, 1) }), "Umweg");  // ↳ Prüft „Umweg“
        Check(corner.Find(new(1, 0), new(1, 0)) == null && !corner.Connected(new(1, 0), []), "gesperrter Start");  // ↳ Prüft „gesperrter Start“
        Check(!corner.Connected(origin, [new(1, 0)]) && corner.Find(origin, new(1, 0)) == null, "gesperrter Eingang");  // ↳ Prüft „gesperrter Eingang“
        var fence = Enumerable.Range(-36, 72).Select(z => new Cell(1, z)).ToList();  // ↳ Initialisiert fence mit eine Liste aus Enumerable.Range(-36, 72).Select(z => new…
        var closed = new WayMap(fence, []);  // ↳ Initialisiert closed mit ein neues Objekt vom Typ WayMap
        fence.Remove(new(1, 35));  // ↳ Entfernt new(1, 35) aus fence
        var gate = new WayMap(fence, []);  // ↳ Initialisiert gate mit ein neues Objekt vom Typ WayMap
        Check(!closed.Connected(origin, [west, east]) && closed.Find(origin, east) is null, "Zaun");  // ↳ Prüft „Zaun“
        Check(gate.Connected(origin, [west, east]) && gate.Find(origin, east)!.Contains(new(1, 35)), "einziges Tor");  // ↳ Prüft „einziges Tor“
        var road = Enumerable.Range(0, 16).Select(x => new Cell(x, 2));  // ↳ Initialisiert road mit Enumerable.Range(0, 16).Select(x => new…
        var fast = new WayMap([], road);  // ↳ Initialisiert fast mit ein neues Objekt vom Typ WayMap
        var trip = fast.Find(origin, new(15, 0))!;  // ↳ Initialisiert trip mit fast.Find(origin, new(15, 0))!
        Check(trip.Any(p => p.Z == 2) && Journey(fast, origin, new(15, 0), trip) < 15 / 1.5, "längerer, schnellerer Weg");  // ↳ Prüft „längerer, schnellerer Weg“
        Check(Math.Abs(fast.Cost(new(0, 1), new(0, 2)) - 1 / 2.45) < 1e-10 &&  // ↳ Prüft „Geschwindigkeit der Zielzelle“
              Math.Abs(fast.Cost(new(0, 2), new(0, 1)) - 1 / 1.5) < 1e-10, "Geschwindigkeit der Zielzelle");  // ↳ Verknüpft die Teilausdrücke mit <
        for (int seed = 0; seed < 48; seed++) Reference(seed);  // ↳ Wiederholt den Schritt, solange seed < 48
    }  // ↳ Ende von Run

    // Independent Dijkstra oracle inside a closed, seeded 13 m courtyard.
    static void Reference(int seed)  // ↳ Definiert die Aktion Reference
    {  // ↳ Beginn von Reference
        var random = new Random(seed);  // ↳ Initialisiert random mit ein neues Objekt vom Typ Random
        const int n = 13;  // ↳ Initialisiert n mit 13
        Cell start = new(0, 0), target = new(n - 1, n - 1);  // ↳ Legt start, target vom Typ Cell an
        HashSet<Cell> blocks = [], tracks = [];  // ↳ Legt blocks, tracks vom Typ HashSet<Cell> an
        for (int x = -1; x <= n; x++)  // ↳ Wiederholt den Schritt, solange x <= n
            for (int z = -1; z <= n; z++)  // ↳ Wiederholt den Schritt, solange z <= n
            {  // ↳ Beginn von Zählschleife
                Cell p = new(x, z);  // ↳ Initialisiert p mit eine neue Instanz mit (x, z)
                if (x == -1 || z == -1 || x == n || z == n ||  // ↳ Ergänzt p in blocks, falls x == -1 || z == -1 || x == n || z == n…
                    p != start && p != target && random.NextDouble() < .23) blocks.Add(p);  // ↳ Verknüpft die Teilausdrücke mit &&
                if (random.NextDouble() < .36) tracks.Add(p);  // ↳ Ergänzt p in tracks, falls random.NextDouble() < .36
            }  // ↳ Ende von Zählschleife
        var open = new PriorityQueue<Cell, double>();  // ↳ Initialisiert open mit ein neues Objekt vom Typ PriorityQueue<Cell, double>
        var distances = new Dictionary<Cell, double> { [start] = 0 };  // ↳ Initialisiert distances mit ein neues Objekt vom Typ Dictionary<Cell, double>
        open.Enqueue(start, 0);  // ↳ Ruft open.Enqueue auf
        while (open.TryDequeue(out var a, out var cost))  // ↳ Wiederholt den Block, solange open.TryDequeue(out var a, out var cost)
        {  // ↳ Beginn von while-Schleife
            if (cost > distances[a]) continue;  // ↳ Wechselt zum nächsten Durchlauf, falls cost > distances[a]
            for (int x = a.X - 1; x <= a.X + 1; x++)  // ↳ Wiederholt den Schritt, solange x <= a.X + 1
                for (int z = a.Z - 1; z <= a.Z + 1; z++)  // ↳ Wiederholt den Schritt, solange z <= a.Z + 1
                {  // ↳ Beginn von Zählschleife
                    Cell b = new(x, z);  // ↳ Initialisiert b mit eine neue Instanz mit (x, z)
                    if (a == b || blocks.Contains(b) || blocks.Contains(new(a.X, z)) || blocks.Contains(new(x, a.Z))) continue;  // ↳ Wechselt zum nächsten Durchlauf, falls a == b || blocks.Contains(b) || blocks…
                    double d = cost + Math.Sqrt(Math.Abs(x - a.X) + Math.Abs(z - a.Z)) / (tracks.Contains(b) ? 2.45 : 1.5);  // ↳ Initialisiert d mit cost + Math.Sqrt(Math.Abs(x - a.X) + Math…
                    if (distances.TryGetValue(b, out var old) && old <= d) continue;  // ↳ Wechselt zum nächsten Durchlauf, falls distances.TryGetValue(b, out var old) &&…
                    open.Enqueue(b, d);  // ↳ Ruft open.Enqueue auf
                    distances[b] = d;  // ↳ Setzt distances[b] auf d
                }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von while-Schleife
        bool reached = distances.TryGetValue(target, out var best);  // ↳ Initialisiert reached mit distances.TryGetValue(target, out var best…
        var map = new WayMap(blocks, tracks);  // ↳ Initialisiert map mit ein neues Objekt vom Typ WayMap
        var route = map.Find(start, target);  // ↳ Initialisiert route mit map.Find(start, target)
        Check(map.Connected(start, [target]) == reached && (route is not null) == reached, $"Erreichbarkeit {seed}");  // ↳ Prüft map.Connected(start, [target]) =…
        if (route is null) return;  // ↳ Beendet den Aufruf, falls route is null
        Check(Math.Abs(Journey(map, start, target, route) - best) < 1e-8, $"Zeitminimum {seed}");  // ↳ Prüft Math.Abs(Journey(map, start,…
        var reversed = new WayMap(blocks.Reverse(), tracks.Reverse());  // ↳ Initialisiert reversed mit ein neues Objekt vom Typ WayMap
        Check(route.SequenceEqual(reversed.Find(start, target)!), $"deterministische Route {seed}");  // ↳ Prüft route.SequenceEqual(reversed…
    }  // ↳ Ende von Reference
}  // ↳ Ende von WayTests
