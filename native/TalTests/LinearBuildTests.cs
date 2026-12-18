using Bloom;  // ↳ Importiert Bloom
using Tal;  // ↳ Importiert Tal

public static class LinearBuildTests  // ↳ Definiert die Klasse LinearBuildTests
{  // ↳ Beginn von LinearBuildTests
    static void Check(bool success, string detail)  // ↳ Definiert die Aktion Check
    {  // ↳ Beginn von Check
        if (!success) throw new InvalidOperationException("Streckenbau · " + detail);  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls !success
    }  // ↳ Ende von Check
    static void Ok(Result result) => Check(result.Ok, result.Message);  // ↳ Ok liefert Check(result.Ok, result.Message)
    static Valley Reload(Valley v) => ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Reload liefert ValleyStore.Decode(ValleyStore.Encode(v))

    // A failure cannot leave even one segment, ID, debit, invalidated route or lost receipt.
    static void Reject(Valley v, string kind, Cell[] cells, int dir = 0)  // ↳ Definiert die Aktion Reject
    {  // ↳ Beginn von Reject
        var before = ValleyStore.Encode(v);  // ↳ Initialisiert before mit ValleyStore.Encode(v)
        var map = v.Map;  // ↳ Initialisiert map mit v.Map
        var revision = v.Revision;  // ↳ Initialisiert revision mit v.Revision
        bool undo = v.CanUndoLine;  // ↳ Initialisiert undo mit v.CanUndoLine
        var check = v.CheckLine(kind, cells, dir);  // ↳ Initialisiert check mit v.CheckLine(kind, cells, dir)
        var buy = v.BuildLine(kind, cells, dir);  // ↳ Initialisiert buy mit v.BuildLine(kind, cells, dir)
        Check(!check.Ok && !buy.Ok && check.Message == buy.Message, "Unzulässige Strecke " + kind);  // ↳ Prüft !check.Ok && !buy.Ok && check…
        Check(v.Map == map && v.Revision == revision && v.CanUndoLine == undo &&  // ↳ Prüft „Teilbuchung trotz Ablehnung“
              before.SequenceEqual(ValleyStore.Encode(v)), "Teilbuchung trotz Ablehnung");  // ↳ Ruft before.SequenceEqual mit ValleyStore.Encode(v) auf
    }  // ↳ Ende von Reject

    public static void Run()  // ↳ Definiert die Aktion Run
    {  // ↳ Beginn von Run
        Crossings();  // ↳ Ruft Crossings auf
        Boundaries();  // ↳ Ruft Boundaries auf
        Access();  // ↳ Ruft Access auf
        Receipts();  // ↳ Ruft Receipts auf
        LargeStroke();  // ↳ Ruft LargeStroke auf
        Console.WriteLine("OK Streckenbau · 276 Zellen, Kreuzungen, Budget, Flächenrecht, Zugänge, Schrittprüfung und einmalige Rücknahme");  // ↳ Gibt "OK Streckenbau · 276 Zellen,… aus
    }  // ↳ Ende von Run

    static void Crossings()  // ↳ Definiert die Aktion Crossings
    {  // ↳ Beginn von Crossings
        var v = Valley.Create(17);  // ↳ Initialisiert v mit Valley.Create(17)
        Cell center = new(0, 0);  // ↳ Initialisiert center mit eine neue Instanz mit (0, 0)
        Ok(v.Build("path", center));  // ↳ Ruft Ok auf
        var existing = v.At(center);  // ↳ Initialisiert existing mit v.At(center)
        int next = v.F.Next;  // ↳ Initialisiert next mit v.F.Next
        Cell[] line = [new(-1, 0), center, new(1, 0), center, new(0, 1), new(0, 1), center, new(1, -1)];  // ↳ Initialisiert line mit [new(-1, 0), center, new(1, 0), center,…
        var before = ValleyStore.Encode(v);  // ↳ Initialisiert before mit ValleyStore.Encode(v)
        var preview = v.CheckLine("path", line);  // ↳ Initialisiert preview mit v.CheckLine("path", line)
        Check(preview.Ok && preview.Message.Contains("4 m²"), "Fläche nach Abzug der Kreuzung");  // ↳ Prüft „Fläche nach Abzug der Kreuzung“
        Check(before.SequenceEqual(ValleyStore.Encode(v)), "Vorschau verändert Welt");  // ↳ Prüft „Vorschau verändert Welt“
        Ok(v.BuildLine("path", line));  // ↳ Ruft Ok auf
        Check(v.F.Next == next + 4 && v.F.Money == 27 && v.F.Log.Cost == 5 && v.At(center) == existing &&  // ↳ Prüft „Kreuzung und Doppelbelegung“
              line.All(p => v.Map.Speed(p) == 2.45) && v.CanUndoLine, "Kreuzung und Doppelbelegung");  // ↳ Ruft line.All auf
        Reject(v, "path", line);  // ↳ Ruft Reject auf
        Reject(v, "fence", [new(0, -1), center]);  // ↳ Ruft Reject auf
        var loaded = Reload(v);  // ↳ Initialisiert loaded mit Reload(v)
        Check(!loaded.CanUndoLine && !loaded.UndoLine().Ok && loaded.F.Money == 27 &&  // ↳ Prüft „Quittung wurde über einen Neustart wiederverwendet“
              loaded.At(center) == existing, "Quittung wurde über einen Neustart wiederverwendet");  // ↳ Verknüpft die Teilausdrücke mit ==
        Ok(v.UndoLine());  // ↳ Ruft Ok mit v.UndoLine() auf
        Check(!v.CanUndoLine && !v.UndoLine().Ok && v.F.Money == 31 && v.F.Log.Cost == 1 &&  // ↳ Prüft „Rücknahme einschließlich alter Strecke“
              v.F.Log.Gain == 0 && v.At(center) == existing && v.At(new(0, 1)) == null &&  // ↳ Verknüpft die Teilausdrücke mit ==
              v.Map.Speed(new(0, 1)) == 1.5 && v.F.Next == next + 4, "Rücknahme einschließlich alter Strecke");  // ↳ Verknüpft die Teilausdrücke mit ==
        Ok(v.BuildLine("fence", [new(0, 1)], 3));  // ↳ Ruft Ok auf
        Check(v.At(new(0, 1)) is { Dir: 3 } fence && fence.Id == next + 4 && !v.Map.Free(fence.At),  // ↳ Prüft „Drehung, Sperre oder wiederverwendete ID“
            "Drehung, Sperre oder wiederverwendete ID");  // ↳ Übergibt "Drehung, Sperre oder wiederverwendete ID"
        Ok(v.UndoLine());  // ↳ Ruft Ok mit v.UndoLine() auf
        Check(Reload(v).F.Money == 31 && v.Map.Free(new(0, 1)), "Weg nach Rücknahme");  // ↳ Prüft „Weg nach Rücknahme“
    }  // ↳ Ende von Crossings

    static void Boundaries()  // ↳ Definiert die Aktion Boundaries
    {  // ↳ Beginn von Boundaries
        var v = Valley.Create(341);  // ↳ Initialisiert v mit Valley.Create(341)
        Reject(v, "lamp", [new(0, 0)]);  // ↳ Ruft Reject auf
        Reject(v, "fence", []);  // ↳ Ruft Reject auf
        Reject(v, "fence", [new(1, 2)], 4);  // ↳ Ruft Reject auf
        Reject(v, "path", [new(0, 0), new(0, 2)]);  // ↳ Ruft Reject auf
        Reject(v, "path", [new(11, 0), new(12, 0)]);  // ↳ Ruft Reject auf
        Reject(v, "path", [new(int.MaxValue, int.MinValue)]);  // ↳ Ruft Reject auf
        Reject(v, "path", [v.Well.At.Offset(-1, 0), v.Well.At]);  // ↳ Ruft Reject auf
        Reject(v, "fence", [v.Well.Door]);  // ↳ Ruft Reject auf
        Ok(v.BuildLine("path", [v.Well.Door]));  // ↳ Ruft Ok auf
        Ok(v.UndoLine());  // ↳ Ruft Ok mit v.UndoLine() auf
        Ok(v.BuildLine("fence", [new(0, 1)]));  // ↳ Ruft Ok auf
        Reject(v, "path", [new(0, 0), new(1, 1)]); // diagonal would cut through the fence  // ↳ Ruft Reject auf
        Ok(v.UndoLine());  // ↳ Ruft Ok mit v.UndoLine() auf
        Cell[] stroke = [new(0, 0), new(1, 1), new(2, 1)];  // ↳ Initialisiert stroke mit [new(0, 0), new(1, 1), new(2, 1)]
        v.F.Money = 6;  // ↳ Setzt v.F.Money auf 6
        var preview = v.CheckLine("fence", stroke);  // ↳ Initialisiert preview mit v.CheckLine("fence", stroke)
        Check(preview.Ok && preview.Message.Contains("3 Segmente"), "Anzahl Zaunsegmente");  // ↳ Prüft „Anzahl Zaunsegmente“
        Ok(v.Buy("radish"));  // ↳ Ruft Ok mit v.Buy("radish") auf
        Reject(v, "fence", stroke); // the price changed relative to the remaining budget  // ↳ Ruft Reject auf
        v.F.Next = 999_999_999;  // ↳ Setzt v.F.Next auf 999_999_999
        Reject(v, "path", [new(0, 0)]);  // ↳ Ruft Reject auf
    }  // ↳ Ende von Boundaries

    static void Access()  // ↳ Definiert die Aktion Access
    {  // ↳ Beginn von Access
        var ring = (from x in Enumerable.Range(-2, 6)  // ↳ Initialisiert ring mit ein Array aus (from x in Enumerable.Range(-2, 6) from z…
                    from z in Enumerable.Range(-2, 6)  // ↳ Ergänzt die Argumente von (from x in Enumerable.Range…
                    where x is -2 or 3 || z is -2 or 3  // ↳ Ergänzt die Argumente von (from x in Enumerable.Range…
                    select new Cell(x, z)).ToArray();  // ↳ Ergänzt die Argumente von (from x in Enumerable.Range…
        Cell opening = new(1, 3);  // ↳ Initialisiert opening mit eine neue Instanz mit (1, 3)
        foreach (string kind in new[] { "shed", "apple", "bed" })  // ↳ Verarbeitet jedes kind aus new[] { "shed", "apple", "bed" }
        {  // ↳ Beginn von Schleife über new[] { "shed", "apple",…
            var v = Valley.Create(87);  // ↳ Initialisiert v mit Valley.Create(87)
            v.F.Money = 500;  // ↳ Setzt v.F.Money auf 500
            if (kind == "bed") Ok(v.Order("hoe", new(0, 0)));  // ↳ Ruft Ok auf, falls kind == "bed"
            else Ok(v.Build(kind, kind == "shed" ? new(-1, -1) : new(0, 0)));  // ↳ Führt den Alternativzweig aus
            v.Advance(100);  // ↳ Rückt die Simulation um 100 vor
            Ok(v.Order("walk", v.Home.At));  // ↳ Ruft Ok auf
            v.Advance(100);  // ↳ Rückt die Simulation um 100 vor
            Check(v.S.Sites.Any(s => s.Kind == kind), "Testobjekt fehlt");  // ↳ Prüft „Testobjekt fehlt“
            foreach (var c in ring) Ok(v.CheckLine("fence", [c]));  // ↳ Verarbeitet jedes c aus ring
            Reject(v, "fence", ring); // all cells separately legal, jointly destructive  // ↳ Ruft Reject auf
            Ok(v.BuildLine("fence", ring.Where(c => c != opening)));  // ↳ Ruft Ok auf
            Reject(v, "fence", [opening]);  // ↳ Ruft Reject auf
            Check(!v.Build("fence", opening).Ok, "Einzelbau umgeht Prüfung");  // ↳ Prüft „Einzelbau umgeht Prüfung“
            Ok(v.UndoLine());  // ↳ Ruft Ok mit v.UndoLine() auf
        }  // ↳ Ende von Schleife über new[] { "shed", "apple",…
        var a = Valley.Create(87);  // ↳ Initialisiert a mit Valley.Create(87)
        a.F.Money = 500;  // ↳ Setzt a.F.Money auf 500
        Ok(a.BuildLine("fence", ring));  // ↳ Ruft Ok auf
        Reject(a, "path", [new(1, 1)]); // unreachable, though empty and owned  // ↳ Ruft Reject auf
        Ok(a.UndoLine());  // ↳ Ruft Ok mit a.UndoLine() auf
        Ok(a.Order("walk", new(0, 0)));  // ↳ Ruft Ok auf
        Reject(a, "fence", [new(10, 4)]);  // ↳ Ruft Reject auf
        a.Advance(80);  // ↳ Rückt die Simulation um 80 vor
        Reject(a, "fence", ring); // player would be locked inside  // ↳ Ruft Reject auf
        Ok(a.Order("walk", new(1, 1)));  // ↳ Ruft Ok auf
        a.Advance(.1);  // ↳ Rückt die Simulation um .1 vor
        a.Cancel();  // ↳ Ruft a.Cancel auf
        Check(a.Player.Next == new Cell(1, 1), "Diagonalschritt fehlt");  // ↳ Prüft „Diagonalschritt fehlt“
        Reject(a, "fence", [new(0, 0)]);  // ↳ Ruft Reject auf
        Reject(a, "fence", [new(1, 1)]);  // ↳ Ruft Reject auf
        Reject(a, "fence", [new(0, 1)]); // shoulder of the current diagonal  // ↳ Ruft Reject auf
    }  // ↳ Ende von Access

    static void Receipts()  // ↳ Definiert die Aktion Receipts
    {  // ↳ Beginn von Receipts
        foreach (string change in new[] { "day", "purchase", "move", "remove", "modify" })  // ↳ Verarbeitet jedes change aus new[] { "day", "purchase", "move",…
        {  // ↳ Beginn von Schleife über new[] { "day", "purchase",…
            var v = Valley.Create(299);  // ↳ Initialisiert v mit Valley.Create(299)
            Ok(v.BuildLine("path", [new(1, 0)]));  // ↳ Ruft Ok auf
            int id = v.S.Sites[^1].Id;  // ↳ Initialisiert id mit v.S.Sites[^1].Id
            switch (change)  // ↳ Wählt den Fall für change
            {  // ↳ Beginn von Fallunterscheidung für change
                case "day": Ok(v.Finish()); break;  // ↳ Behandelt den Wert "day"
                case "purchase": Ok(v.Buy("radish")); break;  // ↳ Behandelt den Wert "purchase"
                case "move": Ok(v.Build("path", new(1, 1), 0, id)); break;  // ↳ Behandelt den Wert "move"
                case "remove": Ok(v.Dismantle(id)); break;  // ↳ Behandelt den Wert "remove"
                case "modify": v.S.Sites[^1] = v.S.Sites[^1] with { Dir = 2 }; break;  // ↳ Behandelt den Wert "modify"
            }  // ↳ Ende von Fallunterscheidung für change
            decimal balance = v.F.Money;  // ↳ Initialisiert balance mit v.F.Money
            Check(!v.CanUndoLine && !v.UndoLine().Ok && v.F.Money == balance, "Alte Rückzahlung · " + change);  // ↳ Prüft !v.CanUndoLine && !v.UndoLine()…
        }  // ↳ Ende von Schleife über new[] { "day", "purchase",…
        var both = Valley.Create(3);  // ↳ Initialisiert both mit Valley.Create(3)
        Ok(both.BuildLine("path", [new(1, 0)]));  // ↳ Ruft Ok auf
        Ok(both.BuildLine("path", [new(1, 0), new(2, 0)]));  // ↳ Ruft Ok auf
        Ok(both.UndoLine());  // ↳ Ruft Ok mit both.UndoLine() auf
        Check(!both.UndoLine().Ok && both.F.Money == 31 && both.F.Log.Cost == 1, "Ältere Quittung lebt wieder auf");  // ↳ Prüft „Ältere Quittung lebt wieder auf“
    }  // ↳ Ende von Receipts

    static void LargeStroke()  // ↳ Definiert die Aktion LargeStroke
    {  // ↳ Beginn von LargeStroke
        var v = Valley.Create(78);  // ↳ Initialisiert v mit Valley.Create(78)
        var area = Enumerable.Range(0, 12).SelectMany(z =>  // ↳ Initialisiert area mit ein Array aus Enumerable.Range(0, 12).SelectMany(z =>…
            Enumerable.Range(-11, 23).Select(x => new Cell(z % 2 == 0 ? x : -x, z))).ToArray();  // ↳ Ruft Select auf
        v.F.Money = area.Length;  // ↳ Setzt v.F.Money auf area.Length
        Ok(v.BuildLine("path", area.Concat(area.Reverse())));  // ↳ Ruft Ok auf
        Check(v.F.Money == 0 && Reload(v).F.Log.Cost == area.Length, "Große Schleife");  // ↳ Prüft „Große Schleife“
        Ok(v.UndoLine());  // ↳ Ruft Ok mit v.UndoLine() auf
        Ok(v.Finish());  // ↳ Ruft Ok mit v.Finish() auf
        Check(Reload(v).F.Reports[^1].Profit == 0 && v.F.Money == area.Length, "Tagesbilanz nach Storno");  // ↳ Prüft „Tagesbilanz nach Storno“
    }  // ↳ Ende von LargeStroke
}  // ↳ Ende von LinearBuildTests
