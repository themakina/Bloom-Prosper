using Bloom;
using static Bloom.Result;

namespace Tal;

public sealed partial class Valley
{
    // A receipt belongs to one running world. It cannot be replayed after loading a save.
    const string ConstructionAccount = "Hofausbau";
    sealed record LineReceipt(Site[] Added, WayMap BuiltMap, Daybook Book, int Day, int NextId,
        decimal Money, decimal TotalCost, decimal Income, decimal PreviousExpense, decimal Price);
    LineReceipt? lastLine;

    static string LineSize(string kind, int count) =>
        kind == "path" ? $"{count} m²" : count == 1 ? "1 Segment" : $"{count} Segmente";

    public Result CheckLine(string kind, IEnumerable<Cell> cells, int dir = 0,bool pavers=false)
        => PlanLine(kind, cells, dir, pavers, out _, out _, out _);

    public Result BuildLine(string kind, IEnumerable<Cell> cells, int dir = 0,bool pavers=false)
    {
        // Recompute the entire proposal on release. The preview may have been drawn
        // before a purchase, movement, or a change to the surrounding buildings.
        var result = PlanLine(kind, cells, dir, pavers, out var added, out decimal price, out var checkedMap);
        if (!result.Ok) return result;
        decimal previous = F.Log.Expense.GetValueOrDefault(ConstructionAccount);
        Pay(ConstructionAccount, price, kind, added.Length);
        S.Sites.AddRange(added);
        F.Next += added.Length;
        Rebuild(checkedMap);
        lastLine = new(added, Map, F.Log, F.Day, F.Next, F.Money, F.Log.Cost, F.Log.Gain, previous, price);
        return Yes($"{(pavers?"Pflasterweg":added[0].Spec.Name)}   ·   {LineSize(kind, added.Length)} neu   ·   −{Euro.Show(price)}");
    }

    Result PlanLine(string kind, IEnumerable<Cell> cells, int dir,bool pavers,
        out Site[] added, out decimal price, out WayMap? checkedMap)
    {
        added = [];
        price = 0;
        checkedMap = null;
        if(pavers&&kind!="path")return No("Pflaster nur auf Wegen.");
        if (kind is not ("path" or "fence") || dir is < 0 or > 3) return No("Wähle einen Kiesweg oder Holzzaun.");
        if (Busy) return No("Schließe zuerst die laufenden Arbeiten ab.");
        if (cells == null) return No("Wähle eine Strecke.");

        // Preserve first-seen order for stable object IDs. Crossings and retraced
        // sections participate in connectivity but are charged only once.
        List<Cell> stroke = [];
        HashSet<Cell> fresh = [];
        foreach (var c in cells)
        {
            if (!c.Inside) return No("Die Strecke verlässt die Karte.");
            if (!fresh.Add(c)) continue;
            if (Land(c)?.Owner != 0) return No("Die ganze Strecke muss auf deinem Hof liegen.");
            if(kind=="fence"&&!Level(new(0,kind,c,dir,0)))return No("Für den Zaun zuerst die Fläche einebnen.");
            stroke.Add(c);
        }
        if (stroke.Count == 0) return No("Wähle eine Strecke.");
        bool fence = kind == "fence";
        foreach (var b in S.Sites)
        {
            if (b.Kind == kind && b.Owner == 0) { fresh.Remove(b.At); continue; }
            if (b.Cells().Any(fresh.Contains)) return No($"Im Weg steht ein Objekt   ·   {b.Spec.Name}");
            if (fence && b.Entrance && fresh.Contains(b.Door)) return No($"Zugang freihalten   ·   {b.Spec.Name}");
        }
        if (fresh.Count == 0) return No("Diese Strecke ist bereits vorhanden.");
        if (!JoinedStroke(stroke, fence)) return No("Zeichne eine zusammenhängende Strecke ohne Lücken.");
        if (F.Next < 1 || (long)F.Next + fresh.Count >= 1_000_000_000) return No("Keine weiteren Objekt-IDs verfügbar.");
        price = fresh.Count * (pavers?3:Spec.All[kind].Price);

        if (!Euro.Valid(F.Log.Cost + price)) return No("Der heutige Buchungsrahmen ist ausgeschöpft.");

        added = stroke.Where(fresh.Contains)
            .Select((c, i) => new Site(F.Next + i, kind, c, dir, 0){Pavers=pavers,BuiltDay=ConstructionDay}).ToArray();
        if (fence)
        {
            // Validate a single prospective map. Several individually legal pieces
            // could jointly close the only exit from a garden or an orchard.
            var all = S.Sites.Concat(added);
            checkedMap = MapFor(all);
            if (!Accessible(checkedMap, all))
                return No("Der Zaun blockiert einen Zugang, eine Person oder einen laufenden Weg.");
        }
        else if (!Map.Connected(Home.Door, stroke)) return No("Ein Teil des Kieswegs ist nicht erreichbar.");
        if (F.Money < price) return No($"{LineSize(kind,fresh.Count)}   ·   {Euro.Show(price)}   ·   fehlen {Euro.Show(price-F.Money)}");
        return Yes($"{LineSize(kind, fresh.Count)} neu   ·   {Euro.Show(price)}");
    }

    bool JoinedStroke(List<Cell> stroke, bool fence)
    {
        if (stroke.Count == 1) return true;
        var pending = stroke.ToHashSet();
        Queue<Cell> queue = new();
        queue.Enqueue(stroke[0]);
        pending.Remove(stroke[0]);
        while (pending.Count != 0 && queue.TryDequeue(out var a))
        {
            for (int x = -1; x <= 1; x++)
                for (int z = -1; z <= 1; z++)
                {
                    var b = a.Offset(x, z);
                    if (pending.Contains(b) && (fence || Map.Edge(a, b)) && pending.Remove(b)) queue.Enqueue(b);
                }
        }
        return pending.Count == 0;
    }

    public bool CanUndoLine
    {
        get
        {
            if (lastLine is not {} r || Busy || r.Day != F.Day || r.NextId != F.Next ||
                r.BuiltMap != Map || r.Book != F.Log || F.Money != r.Money ||
                F.Log.Cost != r.TotalCost || F.Log.Gain != r.Income ||
                F.Log.Expense.GetValueOrDefault(ConstructionAccount) != r.PreviousExpense + r.Price)
                return false;
            int first = S.Sites.Count - r.Added.Length;
            if (first < 0) return false;
            for (int i = 0; i < r.Added.Length; i++)
                if (S.Sites[first + i] != r.Added[i]) return false;
            return true;
        }
    }

    public Result UndoLine()
    {
        if (!CanUndoLine || lastLine is not {} r) return No("Keine unveränderte Strecke zum Zurücknehmen.");
        lastLine = null;
        S.Sites.RemoveRange(S.Sites.Count - r.Added.Length, r.Added.Length);
        // Reverse the exact expense. Reused crossings remain, IDs are never recycled.
        if (r.PreviousExpense == 0) F.Log.Expense.Remove(ConstructionAccount);
        else F.Log.Expense[ConstructionAccount] = r.PreviousExpense;
        F.Money += r.Price;
        UnbuildLine(r.Price);
        Rebuild();
        return Yes($"Strecke zurückgenommen   ·   {Euro.Show(r.Price)} erstattet");
    }
}
