using Bloom;
using Tal;

public static class LinearBuildTests
{
    static void Check(bool success, string detail)
    {
        if (!success) throw new InvalidOperationException("Streckenbau · " + detail);
    }
    static void Ok(Result result) => Check(result.Ok, result.Message);
    static Valley Reload(Valley v) => ValleyStore.Decode(ValleyStore.Encode(v));

    // A failure cannot leave even one segment, ID, debit, invalidated route or lost receipt.
    static void Reject(Valley v, string kind, Cell[] cells, int dir = 0)
    {
        var before = ValleyStore.Encode(v);
        var map = v.Map;
        var revision = v.Revision;
        bool undo = v.CanUndoLine;
        var check = v.CheckLine(kind, cells, dir);
        var buy = v.BuildLine(kind, cells, dir);
        Check(!check.Ok && !buy.Ok && check.Message == buy.Message, "Unzulässige Strecke " + kind);
        Check(v.Map == map && v.Revision == revision && v.CanUndoLine == undo &&
              before.SequenceEqual(ValleyStore.Encode(v)), "Teilbuchung trotz Ablehnung");
    }

    public static void Run()
    {
        Crossings();
        Boundaries();
        Access();
        Receipts();
        LargeStroke();
        Console.WriteLine("OK Streckenbau · 276 Zellen, Kreuzungen, Budget, Flächenrecht, Zugänge, Schrittprüfung und einmalige Rücknahme");
    }

    static void Crossings()
    {
        var v = Valley.Create(17);
        Cell center = new(0, 0);
        Ok(v.Build("path", center));
        var existing = v.At(center);
        int next = v.F.Next;
        Cell[] line = [new(-1, 0), center, new(1, 0), center, new(0, 1), new(0, 1), center, new(1, -1)];
        var before = ValleyStore.Encode(v);
        var preview = v.CheckLine("path", line);
        Check(preview.Ok && preview.Message.Contains("4 m²"), "Fläche nach Abzug der Kreuzung");
        Check(before.SequenceEqual(ValleyStore.Encode(v)), "Vorschau verändert Welt");
        Ok(v.BuildLine("path", line));
        Check(v.F.Next == next + 4 && v.F.Money == 27 && v.F.Log.Cost == 5 && v.At(center) == existing &&
              line.All(p => v.Map.Speed(p) == 2.45) && v.CanUndoLine, "Kreuzung und Doppelbelegung");
        Reject(v, "path", line);
        Reject(v, "fence", [new(0, -1), center]);
        var loaded = Reload(v);
        Check(!loaded.CanUndoLine && !loaded.UndoLine().Ok && loaded.F.Money == 27 &&
              loaded.At(center) == existing, "Quittung wurde über einen Neustart wiederverwendet");
        Ok(v.UndoLine());
        Check(!v.CanUndoLine && !v.UndoLine().Ok && v.F.Money == 31 && v.F.Log.Cost == 1 &&
              v.F.Log.Gain == 0 && v.At(center) == existing && v.At(new(0, 1)) == null &&
              v.Map.Speed(new(0, 1)) == 1.5 && v.F.Next == next + 4, "Rücknahme einschließlich alter Strecke");
        Ok(v.BuildLine("fence", [new(0, 1)], 3));
        Check(v.At(new(0, 1)) is { Dir: 3 } fence && fence.Id == next + 4 && !v.Map.Free(fence.At),
            "Drehung, Sperre oder wiederverwendete ID");
        Ok(v.UndoLine());
        Check(Reload(v).F.Money == 31 && v.Map.Free(new(0, 1)), "Weg nach Rücknahme");
    }

    static void Boundaries()
    {
        var v = Valley.Create(341);
        Reject(v, "lamp", [new(0, 0)]);
        Reject(v, "fence", []);
        Reject(v, "fence", [new(1, 2)], 4);
        Reject(v, "path", [new(0, 0), new(0, 2)]);
        Reject(v, "path", [new(11, 0), new(12, 0)]);
        Reject(v, "path", [new(int.MaxValue, int.MinValue)]);
        Reject(v, "path", [v.Well.At.Offset(-1, 0), v.Well.At]);
        Reject(v, "fence", [v.Well.Door]);
        Ok(v.BuildLine("path", [v.Well.Door]));
        Ok(v.UndoLine());
        Ok(v.BuildLine("fence", [new(0, 1)]));
        Reject(v, "path", [new(0, 0), new(1, 1)]); // diagonal would cut through the fence
        Ok(v.UndoLine());
        Cell[] stroke = [new(0, 0), new(1, 1), new(2, 1)];
        v.F.Money = 6;
        var preview = v.CheckLine("fence", stroke);
        Check(preview.Ok && preview.Message.Contains("3 Segmente"), "Anzahl Zaunsegmente");
        Ok(v.Buy("radish"));
        Reject(v, "fence", stroke); // the price changed relative to the remaining budget
        v.F.Next = 999_999_999;
        Reject(v, "path", [new(0, 0)]);
    }

    static void Access()
    {
        var ring = (from x in Enumerable.Range(-2, 6)
                    from z in Enumerable.Range(-2, 6)
                    where x is -2 or 3 || z is -2 or 3
                    select new Cell(x, z)).ToArray();
        Cell opening = new(1, 3);
        foreach (string kind in new[] { "shed", "apple", "bed" })
        {
            var v = Valley.Create(87);
            v.F.Money = 500;
            if (kind == "bed") Ok(v.Order("hoe", new(0, 0)));
            else Ok(v.Build(kind, kind == "shed" ? new(-1, -1) : new(0, 0)));
            v.Advance(100);
            Ok(v.Order("walk", v.Home.At));
            v.Advance(100);
            Check(v.S.Sites.Any(s => s.Kind == kind), "Testobjekt fehlt");
            foreach (var c in ring) Ok(v.CheckLine("fence", [c]));
            Reject(v, "fence", ring); // all cells separately legal, jointly destructive
            Ok(v.BuildLine("fence", ring.Where(c => c != opening)));
            Reject(v, "fence", [opening]);
            Check(!v.Build("fence", opening).Ok, "Einzelbau umgeht Prüfung");
            Ok(v.UndoLine());
        }
        var a = Valley.Create(87);
        a.F.Money = 500;
        Ok(a.BuildLine("fence", ring));
        Reject(a, "path", [new(1, 1)]); // unreachable, though empty and owned
        Ok(a.UndoLine());
        Ok(a.Order("walk", new(0, 0)));
        Reject(a, "fence", [new(10, 4)]);
        a.Advance(80);
        Reject(a, "fence", ring); // player would be locked inside
        Ok(a.Order("walk", new(1, 1)));
        a.Advance(.1);
        a.Cancel();
        Check(a.Player.Next == new Cell(1, 1), "Diagonalschritt fehlt");
        Reject(a, "fence", [new(0, 0)]);
        Reject(a, "fence", [new(1, 1)]);
        Reject(a, "fence", [new(0, 1)]); // shoulder of the current diagonal
    }

    static void Receipts()
    {
        foreach (string change in new[] { "day", "purchase", "move", "remove", "modify" })
        {
            var v = Valley.Create(299);
            Ok(v.BuildLine("path", [new(1, 0)]));
            int id = v.S.Sites[^1].Id;
            switch (change)
            {
                case "day": Ok(v.Finish()); break;
                case "purchase": Ok(v.Buy("radish")); break;
                case "move": Ok(v.Build("path", new(1, 1), 0, id)); break;
                case "remove": Ok(v.Dismantle(id)); break;
                case "modify": v.S.Sites[^1] = v.S.Sites[^1] with { Dir = 2 }; break;
            }
            decimal balance = v.F.Money;
            Check(!v.CanUndoLine && !v.UndoLine().Ok && v.F.Money == balance, "Alte Rückzahlung · " + change);
        }
        var both = Valley.Create(3);
        Ok(both.BuildLine("path", [new(1, 0)]));
        Ok(both.BuildLine("path", [new(1, 0), new(2, 0)]));
        Ok(both.UndoLine());
        Check(!both.UndoLine().Ok && both.F.Money == 31 && both.F.Log.Cost == 1, "Ältere Quittung lebt wieder auf");
    }

    static void LargeStroke()
    {
        var v = Valley.Create(78);
        var area = Enumerable.Range(0, 12).SelectMany(z =>
            Enumerable.Range(-11, 23).Select(x => new Cell(z % 2 == 0 ? x : -x, z))).ToArray();
        v.F.Money = area.Length;
        Ok(v.BuildLine("path", area.Concat(area.Reverse())));
        Check(v.F.Money == 0 && Reload(v).F.Log.Cost == area.Length, "Große Schleife");
        Ok(v.UndoLine());
        Ok(v.Finish());
        Check(Reload(v).F.Reports[^1].Profit == 0 && v.F.Money == area.Length, "Tagesbilanz nach Storno");
    }
}
