using System.Text.Json;
using System.Text.Json.Nodes;
using Bloom;

namespace Tal;

// Cross-system logic audit. Random but legal play through the ordinary commands of the core.
// No second simulation: every step is the game itself, every save passes SnapshotRules.Validate,
// and the checks here only compare the game with itself (refusals, previews, books, reloads, frame sizes).
static class LogicAudit
{
    sealed class Trial(uint seed, int steps)
    {
        public Valley V = Valley.Create(seed);
        public readonly Random R = new((int)seed);
        public readonly List<string> Findings = [];
        public readonly Dictionary<string, (int Ok, int No)> Cover = [];
        public readonly Dictionary<string, string> Why = [];
        public decimal Opening;
        public int Day;
        public int Refused, Done, Saves, Days;
        public readonly uint Seed = seed;
        public readonly int Steps = steps;
        public string Last = "";

        public void Note(string kind, string detail)
        {
            string line = $"{kind} · Seed {Seed} · Tag {V.F.Day} {V.F.Minutes:0} min · nach {Last} · {detail}";
            if (Findings.Count < 40 && !Findings.Any(f => f.StartsWith(kind + " ·") && f.EndsWith(detail))) Findings.Add(line);
        }
    }

    sealed class Image { public State World = null!; public Cell[][] Routes = []; }
    internal static string Raw(Valley v) =>
        JsonSerializer.Serialize(new Image { World = v.S, Routes = v.S.People.Select(p => p.Road.ToArray()).ToArray() }, Data.Json);

    // The first differing JSON paths between two serialised states.
    internal static string Diff(string a, string b, int limit = 4, double tolerance = 0)
    {
        var found = new List<string>();
        void Walk(JsonNode? x, JsonNode? y, string path)
        {
            if (found.Count >= limit) return;
            if (x is JsonObject ox && y is JsonObject oy)
            {
                foreach (var key in ox.Select(p => p.Key).Union(oy.Select(p => p.Key)))
                    Walk(ox[key], oy[key], path + "." + key);
                return;
            }
            if (x is JsonArray ax && y is JsonArray ay)
            {
                if (ax.Count != ay.Count) { found.Add($"{path} [{ax.Count}→{ay.Count}]"); return; }
                for (int i = 0; i < ax.Count; i++) Walk(ax[i], ay[i], $"{path}[{i}]");
                return;
            }
            string sx = x?.ToJsonString() ?? "null", sy = y?.ToJsonString() ?? "null";
            if (sx == sy) return;
            if (tolerance > 0 && double.TryParse(sx, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out double dx) &&
                double.TryParse(sy, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out double dy) &&
                Math.Abs(dx - dy) <= tolerance * Math.Max(1, Math.Abs(dx))) return;
            found.Add($"{path} {Short(sx)}→{Short(sy)}");
        }
        Walk(JsonNode.Parse(a), JsonNode.Parse(b), "");
        return found.Count == 0 ? "gleich" : string.Join("; ", found);
    }
    static string Short(string s) => s.Length > 60 ? s[..57] + "…" : s;

    // Journal lines and the message counter are notes, not state of the farm.
    static string Material(string raw)
    {
        var node = JsonNode.Parse(raw)!;
        node["world"]!["journal"] = new JsonArray();
        return node.ToJsonString();
    }

    static Result Try(Trial run, string name, Func<Result> command)
    {
        string before = Raw(run.V);
        run.Last = name;
        Result result;
        try { result = command(); }
        catch (Exception e) when (e is not OutOfMemoryException)
        {
            run.Note("P0 Absturz", $"{name}: {e.GetType().Name} {e.Message}");
            run.V = ValleyStore.Decode(Store(run, before) ?? throw e);
            return Result.No("Absturz");
        }
        string family = new string(name.TakeWhile(c => !char.IsDigit(c) && c != '#').ToArray()).Split(" an ")[0].Trim();
        var seen = run.Cover.GetValueOrDefault(family);
        run.Cover[family] = result.Ok ? (seen.Ok + 1, seen.No) : (seen.Ok, seen.No + 1);
        if (!result.Ok) run.Why[family] = result.Message;
        if (result.Ok) run.Done++;
        else
        {
            run.Refused++;
            string after = Raw(run.V);
            if (after != before && Material(after) != Material(before) && Diff(Material(before), Material(after)) != "gleich")
                run.Note("P1 Ablehnung mit Nebenwirkung", $"{name}: „{result.Message}“ · {Diff(before, after)}");
        }
        return result;
    }

    // A saved copy of a known good state, used to continue after a crash.
    static byte[]? Store(Trial run, string raw)
    {
        try { return ValleyStore.Encode(run.V); } catch { return null; }
    }

    static IEnumerable<Cell> OwnCells(Valley v)
    {
        foreach (var p in v.S.Land.Where(p => p.Owner == 0))
            for (int z = 0; z < 24; z++)
                for (int x = 0; x < 24; x++)
                    yield return new(24 * p.Key.X - 12 + x, 24 * p.Key.Z - 12 + z);
    }

    static T Pick<T>(Trial run, IReadOnlyList<T> list) => list[run.R.Next(list.Count)];

    static readonly string[] Crops = Valley.Content.Goods.Keys.Where(Valley.Content.Crop).Order().ToArray();

    static void Act(Trial run)
    {
        var v = run.V;
        int roll = run.R.Next(100);
        var own = v.S.Sites.Where(s => s.Owner == 0).ToArray();
        if (roll < 34 && own.Length > 0)
        {
            var site = Pick(run, own);
            string seed = Crops.Where(c => v.FreeSeed(c) > 0).DefaultIfEmpty(Pick(run, Crops)).ElementAt(0);
            if (run.R.Next(3) == 0) seed = Pick(run, Crops);
            int density = run.R.Next(-1, 2);
            string before = Raw(v);
            var actions = v.ActionsAt(site.Id, seed, density);
            if (Raw(v) is var after && after != before)
                run.Note("P1 Vorschau verändert Zustand", $"Handgriffe an {site.Kind}: {Diff(before, after)}");
            if (actions.Count == 0) return;
            var ready = actions.Where(x => x.Ready && (x.Key != "walk" || run.R.Next(6) == 0)).ToArray();
            var a = ready.Length > 0 && run.R.Next(5) > 0 ? Pick(run, ready) : Pick(run, actions);
            var r = Try(run, $"{a.Key} an {site.Kind}#{site.Id}", () => v.Perform(site.Id, a.Key, seed, density));
            if (a.Ready != r.Ok && a.Key != "walk")
                run.Note("P2 Vorschau und Ausführung weichen ab", $"{a.Key} an {site.Kind}: Vorschau {(a.Ready ? "bereit" : "gesperrt: " + a.Reason)}, Ausführung {(r.Ok ? "angenommen" : "abgelehnt: " + r.Message)}");
            return;
        }
        if (roll < 44)
        {
            var home = v.Home.Door;
            var c = run.R.Next(3) == 0 ? Pick(run, OwnCells(v).ToArray()) : home.Offset(run.R.Next(-10, 11), run.R.Next(-10, 11));
            Try(run, "Beet anlegen", () => v.Order("hoe", c));
            return;
        }
        if (roll < 50)
        {
            string kind = Pick(run, Spec.Buildable);
            var c = Pick(run, OwnCells(v).ToArray());
            Try(run, "Bauen " + kind, () => v.Build(kind, c, run.R.Next(4)));
            return;
        }
        if (roll < 55)
        {
            string crop = run.R.Next(5) == 0 ? "compost" : Pick(run, Crops);
            Try(run, "Saatkauf " + crop, () => v.Buy(crop, run.R.Next(1, 7)));
            return;
        }
        if (roll < 57 && own.Length > 0)
        {
            var site = Pick(run, own);
            Try(run, "Abbau " + site.Kind, () => v.Dismantle(site.Id));
            return;
        }
        if (roll < 59)
        {
            run.Last = "Abbrechen";
            v.Cancel(run.R.Next(2) == 0);
            return;
        }
        if (roll < 61)
        {
            var parcel = Pick(run, v.S.Land);
            Try(run, "Landkauf", () => v.BuyLand(parcel.Key));
            return;
        }
        if (roll < 68)
        {
            var lots = v.S.Lots.Where(l => l.Store == 0).ToArray();
            if (lots.Length == 0) return;
            var lot = Pick(run, lots);
            string before = Raw(v);
            var offer = v.Offer(v.Market.Id, lot.K, lot.Q, run.R.Next(1, Math.Max(2, lot.N + 1)));
            if (Raw(v) is var after && after != before)
                run.Note("P1 Vorschau verändert Zustand", $"Marktangebot: {Diff(before, after)}");
            if (offer != null) Try(run, $"Marktverkauf {offer.Units} × {offer.K}", () => v.Ship(offer));
            return;
        }
        if (roll < 76)
        {
            Systems(run, run.R.Next(15));
            return;
        }
        if (roll < 79)
        {
            More(run, run.R.Next(16));
            return;
        }
        if (roll < 82)
        {
            run.Last = "Tagesabschluss";
            if (!v.Finish().Ok) v.Cancel(false);
            return;
        }
        run.Last = "Zeit";
        v.Advance(run.R.Next(4) == 0 ? run.R.Next(300, 1800) : run.R.Next(5, 240));
    }


    static readonly string[] Staff = ["tomke", "enno", "selma", "kalle", "frieda", "bogdan"];
    static readonly string[] Range = Valley.RangeGoods.Keys.Order().ToArray();

    // Preview of a quote: the quote itself must not move goods, money or reservations.
    static T Quote<T>(Trial run, string name, Func<T> quote)
    {
        string before = Raw(run.V);
        var result = quote();
        if (Raw(run.V) is var after && after != before && Diff(before, after) is var d && d != "gleich")
            run.Note("P1 Vorschau verändert Zustand", $"{name}: {d}");
        return result;
    }

    static void Systems(Trial run, int which)
    {
        var v = run.V;
        string who = Pick(run, Staff);
        switch (which)
        {
            case 0:
            {
                var lines = Enumerable.Range(0, run.R.Next(1, 3)).Select(_ => new BasketLine(Pick(run, Range), run.R.Next(1, 6))).ToArray();
                var q = Quote(run, "Warenkorb", () => v.QuoteBasket(lines));
                Try(run, "Fachmarkt-Bestellung", () => v.Checkout(q));
                break;
            }
            case 1: Try(run, "Abholung", () => v.CollectGoods(run.R.Next(2) == 0)); break;
            case 2: Try(run, "Einkaufswagen", () => v.TakeCart(run.R.Next(5) == 0 ? null : (CartSize)run.R.Next(4))); break;
            case 3: Try(run, "Regal", () => v.FetchItem(Pick(run, Range), run.R.Next(1, 4), run.R.Next(3) == 0)); break;
            case 4:
            {
                var q = Quote(run, "Kassenbeleg", () => v.TillQuote());
                Try(run, "Kasse", () => v.PayAtTill(q));
                break;
            }
            case 5: Try(run, "Aushilfe", () => v.Hire()); break;
            case 6: Try(run, "Einstellung " + who, () => v.Engage(who, (Contract)run.R.Next(3))); break;
            case 7:
            {
                var crew = v.Crew.Select(w => w.Key).ToArray();
                var own = v.S.Sites.Where(x => x.Owner == 0 && (x.Grows && v.F.Find(x.Id)?.Crop != "" || x.Kind == "apple")).ToArray();
                if (own.Length == 0) break;
                var site = Pick(run, own);
                string tool = site.Kind == "apple" ? Pick(run, new[] { "roots", "pick" }) : Pick(run, new[] { "water", "weed", "feed", "harvest" });
                string worker = crew.Length > 0 && run.R.Next(4) > 0 ? Pick(run, crew) : who;
                Try(run, $"Personalauftrag {tool}", () => v.AssignStaff(worker, tool, site.Id));
                break;
            }
            case 8: Try(run, "Arbeitsende " + who, () => run.R.Next(2) == 0 ? v.StopStaff(who) : v.SendHome(who)); break;
            case 9: Try(run, "Kündigung " + who, () => v.Dismiss(who)); break;
            case 10:
            {
                var action = (CreditAction)run.R.Next(5);
                var plan = Quote(run, "Kreditplan", () => v.FinancePlan(action, run.R.Next(1, 9) * 5, run.R.Next(1, 7)));
                Try(run, "Kredit " + action, () => v.AcceptFinance(plan));
                break;
            }
            case 11:
            {
                var study = Quote(run, "Verkaufsvergleich", () => v.CompareSales(new(0, Valley.Village, run.R.Next(1, 1 + v.LoadLimit), run.R.Next(2) == 0)));
                if (study.Options.Count > 0) Try(run, "Verkaufsweg", () => v.TakeSale(Pick(run, study.Options)));
                break;
            }
            case 12: Try(run, "Lohnstufe " + who, () => run.R.Next(2) == 0 ? v.GiveRaise(who) : v.PayBonus(who)); break;
            case 13: Try(run, "Schichtbuchung " + who, () => v.BookShift(who, v.F.Day + run.R.Next(2), 300 + 30 * run.R.Next(20), 30 * run.R.Next(4, 13))); break;
            default: Try(run, "Schicht " + who, () => v.SetRoster(who, run.R.Next(1, 128), 360 + 30 * run.R.Next(12))); break;
        }
    }


    static readonly string[] Recipes = Valley.Library.Recipes.Keys.Order().ToArray();
    static readonly string[] Packs = Valley.Library.Packaging.Keys.Order().ToArray();

    static Site? Own(Trial run, string kind)
    {
        var list = run.V.S.Sites.Where(x => x.Owner == 0 && x.Kind == kind).ToArray();
        return list.Length == 0 ? null : Pick(run, list);
    }

    static void More(Trial run, int which)
    {
        var v = run.V;
        switch (which)
        {
            case 0: Try(run, "Korb vergrößern", () => v.Upgrade()); break;
            case 1: Try(run, "Schubkarre", () => v.BuyBarrow()); break;
            case 2: Try(run, "Angel", () => v.BuyRod()); break;
            case 3: Try(run, "Gläser", () => v.BuyPacks(Pick(run, Packs), run.R.Next(1, 7))); break;
            case 4: Try(run, "Komposter", () => run.R.Next(2) == 0 ? v.InstallBin() : v.BinWork()); break;
            case 5:
                if (Own(run, "shed") is {} shed) Try(run, "Kühlzelle", () => v.Install(shed.Id, run.R.Next(3) == 0));
                break;
            case 6:
                if (Own(run, "shed") is {} cold) Try(run, "Kühlmodus", () => v.ConfigureCold(cold.Id, run.R.Next(3), run.R.Next(2, 9)));
                break;
            case 7:
                if (Own(run, "kitchen") is {} kitchen) Try(run, "Einkochen", () => v.Prepare(kitchen.Id, Pick(run, Recipes), run.R.Next(3)));
                break;
            case 8: Try(run, "Wasserlieferung", () => v.OrderWater(run.R.Next(1, 25) * 10)); break;
            case 9:
            {
                var beds = v.S.Sites.Where(x => x.Owner == 0 && x.Grows).ToArray();
                if (beds.Length < 2) break;
                var mother = Pick(run, beds); var father = Pick(run, beds);
                Try(run, "Kreuzung", () => v.Cross(mother.At, father.Id));
                break;
            }
            case 10:
            {
                var home = v.Home.Door;
                Cell a = home.Offset(run.R.Next(-10, 11), run.R.Next(-10, 11)), b = a.Offset(run.R.Next(-4, 5), run.R.Next(-4, 5));
                string tool = Pick(run, new[] { "hoe", "sow", "water", "weed", "harvest", "feed" });
                Try(run, "Fläche " + tool, () => v.Area(tool, a, b, Pick(run, Crops)));
                break;
            }
            case 11:
                run.Last = "Schlafen";
                if (Try(run, "Schlafen", () => v.StartRest(v.F.Day + run.R.Next(2), 300 + 30 * run.R.Next(10))).Ok)
                    v.Advance(run.R.Next(60, 1200));
                break;
            case 12: Try(run, "Verpflegung", () => v.Refresh(Pick(run, new[] { "snack", "meal", "drink" }))); break;
            case 13:
            {
                var lots = v.S.Lots.ToArray();
                if (lots.Length == 0) break;
                var lot = Pick(run, lots);
                Try(run, "Dorfschau", () => v.EnterShow(lot.K, lot.Id));
                break;
            }
            case 14:
                if (Own(run, "pump") is {} pump) Try(run, "Wartung", () => v.ServiceStation(pump.Id));
                break;
            default: Try(run, "Kanne leeren", () => v.EmptyCan()); break;
        }
    }

    static void Books(Trial run)
    {
        var f = run.V.F;
        while (run.Day < f.Day)
        {
            var closed = f.Reports.LastOrDefault(r => r.Day == run.Day);
            if (closed == null)
            {
                run.Note("P1 Tagesabschluss fehlt", $"Tag {run.Day} → {f.Day}");
                run.Opening = f.Money - f.Log.Gain + f.Log.Cost - f.Log.Funding;
                run.Day = f.Day;
                break;
            }
            if (closed.Money != run.Opening + closed.Plus - closed.Minus + closed.Log.Funding)
                run.Note("P0 Geld ohne Buchung", $"Abschluss Tag {closed.Day}: {run.Opening} + {closed.Plus} − {closed.Minus} + {closed.Log.Funding} ≠ {closed.Money}");
            run.Opening = closed.Money;
            run.Day++;
            run.Days++;
        }
        var log = f.Log;
        decimal expected = run.Opening + log.Gain - log.Cost + log.Funding;
        if (f.Money != expected)
        {
            run.Note("P0 Geld ohne Buchung", $"Kasse {f.Money} ≠ {run.Opening} + {log.Gain} − {log.Cost} + {log.Funding}");
            run.Opening += f.Money - expected;
        }
    }

    static void Persist(Trial run, bool continuity)
    {
        byte[] saved;
        // Same order as the client: pending notes become durable with the explicit save.
        run.V.FlushNotes();
        try { saved = ValleyStore.Encode(run.V); }
        catch (InvalidDataException e)
        {
            run.Note("P0 Spielstand nicht speicherbar", (e.InnerException ?? e).Message);
            return;
        }
        run.Saves++;
        var loaded = ValleyStore.Decode(saved);
        string a = Raw(run.V), b = Raw(loaded);
        if (a != b && Diff(a, b) is var change && change != "gleich") run.Note("P1 Laden verändert Zustand", change);
        if (!continuity) return;
        double seconds = 30 + run.R.Next(400);
        run.V.Advance(seconds);
        loaded.Advance(seconds);
        a = Raw(run.V); b = Raw(loaded);
        if (a != b && Diff(a, b) is var drift && drift != "gleich") run.Note("P1 Spielverlauf nach Laden abweichend", drift);
    }


    // What a frame size must never change: cash, day, goods in every store, seed stock and lots.
    static string Hard(Valley v)
    {
        static string Stock(Dictionary<string, int[]> d) => string.Join(" ", d.Where(e => e.Value.Sum() > 0).OrderBy(e => e.Key, StringComparer.Ordinal).Select(e => e.Key + ":" + string.Join(",", e.Value)));
        return $"Kasse {v.F.Money} · Tag {v.F.Day} · Haus {Stock(v.F.House)} · Korb {Stock(v.F.Bag)} · Saat {string.Join(" ", v.F.Seeds.Where(e => e.Value > 0).OrderBy(e => e.Key, StringComparer.Ordinal).Select(e => e.Key + ":" + e.Value))} · Posten {string.Join(" ", v.S.Lots.GroupBy(l => l.K).OrderBy(g => g.Key, StringComparer.Ordinal).Select(g => g.Key + ":" + g.Sum(l => l.N)))}";
    }

    // Same farm, same commands, different frame sizes: cash and goods must agree exactly.
    // Remaining differences (rest timers of villagers, cents of the cost accounting) are reported as P3.
    static List<string> Pace(uint seed, double horizon = 600, int warmup = 400)
    {
        var notes = new List<string>();
        var trial = new Trial(seed, warmup) { Day = 1 };
        trial.V.F.Money = 3000;
        trial.Opening = trial.V.F.Money;
        for (int i = 0; i < warmup; i++) { Act(trial); Books(trial); }
        notes.AddRange(trial.Findings);
        trial.V.FlushNotes();
        byte[] start = ValleyStore.Encode(trial.V);
        string? reference = null, firm = null;
        foreach (double frame in new[] { 600.0, 1.0, 1 / 15.0, 1 / 60.0 })
        {
            var v = ValleyStore.Decode(start);
            double left = horizon;
            while (left > 1e-9) { double dt = Math.Min(frame, left); v.Advance(dt); left -= dt; }
            v.FlushNotes();
            string raw = Raw(v), hard = Hard(v);
            if (reference == null) { reference = raw; firm = hard; continue; }
            if (hard != firm) notes.Add($"P1 Bildrate verändert Kasse oder Bestand · Seed {seed} · {horizon:0} s · Schritt {frame:0.###} s · {firm} → {hard}");
            else if (Diff(reference, raw, 3, 1e-6) is var d && d != "gleich") notes.Add($"P3 Bildrate verändert Nebenwerte · Seed {seed} · {horizon:0} s · Schritt {frame:0.###} s · {d}");
        }
        return notes;
    }

    // Variant 0: manual start with 32 €. 1: test capital 3.000 €. 2: capital, strict nature and drought rules.
    static Trial Play(uint seed, int steps, int variant = 0)
    {
        var run = new Trial(seed, steps) { Day = 1 };
        if (variant > 0) { run.V.F.Money = 3000; run.V.SetMoneyRules(new((CreditRisk)(1 + seed % 3), seed % 2 == 0)); }
        if (variant > 1) { run.V.SetNature(HabitatSettings.Active); run.V.SetDryRule(3); }
        run.Opening = run.V.F.Money;
        for (int i = 0; i < steps; i++)
        {
            Act(run);
            Books(run);
            if (i % 25 == 24) Persist(run, i % 100 == 99);
        }
        Persist(run, true);
        return run;
    }

    // Section 8 of the audit: the target of a running staff order is removed by the player.
    // The order has to disappear with it, the water stays in the can, the save stays valid and nobody is paid twice.
    static List<string> Cases()
    {
        var notes = new List<string>();
        var v = Valley.Create(263);
        v.F.Money = 3000;
        var home = v.Home.Door;
        Site? tree = null;
        for (int r = 4; r < 16 && tree == null; r++)
            foreach (var c in new[] { home.Offset(r, 0), home.Offset(-r, 0), home.Offset(0, r), home.Offset(0, -r), home.Offset(r, r), home.Offset(-r, -r) })
                if (v.Build("apple", c).Ok)
                {
                    // The player walks there and plants the sapling.
                    for (int i = 0; i < 20000 && v.Busy; i++) v.Advance(.05);
                    tree = v.S.Sites.LastOrDefault(x => x.Kind == "apple" && x.Owner == 0);
                    break;
                }
        if (tree == null) { notes.Add("P2 Fall Abriss unter Personalauftrag · kein Platz für einen Apfelbaum"); return notes; }
        string Fail(Result r) => r.Ok ? "" : r.Message;
        string why = Fail(v.Engage("enno", Contract.Aushilfe));
        if (why == "") why = Fail(v.SetDuties("enno", (1 << Valley.StaffTools.Length) - 1, false));
        if (why == "") why = Fail(v.BookShift("enno", v.F.Day, 5 * ((int)Math.Ceiling(v.F.Minutes / 5) + 1), 240));
        for (int i = 0; why == "" && i < 4000 && !(v.Employee("enno")?.OnDuty ?? false); i++) v.Advance(.05);
        var enno = v.Employee("enno");
        if (why == "" && enno is not { OnDuty: true }) why = "Schicht beginnt nicht";
        if (why == "") why = Fail(v.AssignStaff("enno", "roots", tree.Id));
        if (why != "") { notes.Add("P2 Fall Abriss unter Personalauftrag · Vorbereitung scheitert: " + why); return notes; }
        for (int i = 0; i < 400 && enno!.Body.Work == 0; i++) v.Advance(.05);
        if (!enno!.Body.Jobs.Any(j => j.Id == tree.Id)) { notes.Add("P2 Fall Abriss unter Personalauftrag · Auftrag erreicht den Baum nicht"); return notes; }
        decimal wages = v.F.Log.Expense.GetValueOrDefault("Löhne");
        decimal can = v.S.Water.Can;
        var removed = v.Dismantle(tree.Id);
        if (!removed.Ok) notes.Add("P2 Fall Abriss unter Personalauftrag · Abbau abgelehnt: " + removed.Message);
        else
        {
            if (enno!.Body.Jobs.Any(j => j.Id == tree.Id)) notes.Add("P1 Personalauftrag überlebt den Abbau seines Ziels");
            if (v.S.Water.Can != can) notes.Add($"P1 Abbau verändert die Gießkanne · {can} → {v.S.Water.Can}");
            try
            {
                v.FlushNotes();
                var back = ValleyStore.Decode(ValleyStore.Encode(v));
                int day = back.F.Day;
                back.Advance(60);
                if (back.F.Day == day && back.F.Log.Expense.GetValueOrDefault("Löhne") != wages) notes.Add($"P1 Lohn nach Abbau erneut gebucht · {wages} → {back.F.Log.Expense.GetValueOrDefault("Löhne")}");
                if (back.Employee("enno") is { } later && later.Body.Jobs.Any(j => j.Id == tree.Id)) notes.Add("P1 Personalauftrag nach dem Laden wieder da");
            }
            catch (Exception e) when (e is not OutOfMemoryException) { notes.Add("P0 Spielstand nach Abbau unter Personalauftrag: " + (e.InnerException ?? e).Message); }
        }
        return notes;
    }

    // Section 3 of the audit: salt above the crop limit, grown to harvest on one bed.
    // The garden diary counts it as site stress (grade −1 after two burdened days, setting "Standortwirkung"),
    // the damage model of the profile "Aktiv" counts it as a burden of the plant (stress, yield, grade).
    sealed record Stand(int Grade, int Units, int Exposure, int Change, int Stress);
    static Stand Grow(string crop, bool active, bool site, bool salt, uint seed = 263)
    {
        var v = Valley.Create(seed);
        v.F.Seeds[crop] = 40;
        if (salt && !v.StartWaterBook().Ok) throw new InvalidOperationException("Wasserbuch startet nicht");
        if (!v.Order("hoe", new(0, 0)).Ok) throw new InvalidOperationException("Beet entsteht nicht");
        for (int i = 0; i < 30000 && v.Busy; i++) v.Advance(.05);
        var bed = v.F.Tiles[0];
        if (!v.Order("sow", v.By(bed.Id)!.At, crop).Ok) throw new InvalidOperationException("Aussaat scheitert");
        for (int i = 0; i < 30000 && v.Busy; i++) v.Advance(.05);
        if (active) v.SetNature(HabitatSettings.Active);
        v.SetSiteEffects(site);
        // Best care, so that every lost grade shows: fed, weeded, watered, after another family.
        bed.Last = crop == "bean" ? "radish" : "bean";
        for (int n = 0; n < 60 && !bed.Ready; n++)
        {
            if (salt) v.S.Water.Quality!.Root[bed.Id] = 6.4m * (WaterValues.CropLimit(crop)!.Value + 1);
            bed.Soil.Moisture = 100;
            bed.Feed = true;
            bed.Weed = false;
            v.Finish(); v.FlushNotes();
            bed = v.F.Tiles[0];
        }
        var h = v.History(bed);
        return new(v.Game.Grade(bed), v.Game.HarvestUnits(bed), bed.Exposure, h?.GradeChange ?? 0, h?.Stress ?? 0);
    }

    // Diagnostic table for one crop: every combination of the two layers, with and without salt.
    internal static string StressLayers(string crop = "tomato")
    {
        var rows = new List<string>();
        foreach (var (active, site) in new[] { (false, false), (false, true), (true, false), (true, true) })
        {
            var clean = Grow(crop, active, site, false);
            var salty = Grow(crop, active, site, true);
            rows.Add($"{(active ? "Aktiv" : "Natürlich")}{(site ? "+Standort" : "")}: Güte {clean.Grade}→{salty.Grade}, Stück {clean.Units}→{salty.Units}, Belastung {salty.Exposure}, Stress {salty.Stress}, Güteänderung {salty.Change}");
        }
        return string.Join(" | ", rows);
    }

    // BP-040: a double burden counts once. Salt on a tomato bed costs the grade once, also when both layers see it.
    static List<string> SaltOnce()
    {
        var natural = Grow("tomato", false, true, true);
        var active = Grow("tomato", true, true, true);
        var clean = Grow("tomato", true, true, false);
        if (active.Exposure < 2 || active.Change >= 0 || clean.Change < 0)
            return [$"P2 Fall Salz in zwei Schichten · Vorbedingung fehlt: Belastung {active.Exposure}, Güteänderung {active.Change}, ohne Salz {clean.Change}"];
        if (active.Grade != natural.Grade)
            return [$"P2 Salz kostet die Güte doppelt · Tomate mit Standortwirkung: Natürlich {natural.Grade}, Aktiv {active.Grade}, Aktiv ohne Salz {clean.Grade}"];
        return [];
    }

    // The permanent short form for the full core run: three farms (manual start, credit rules, strict nature),
    // one frame-rate comparison and the targeted cases. Fails on every finding of class P0 to P2.
    public static void Check()
    {
        var findings = new List<string>();
        int done = 0, refused = 0, saves = 0, days = 0, steps = 0;
        for (uint g = 0; g < 3; g++)
        {
            var run = Play(11 + g * 7919, 500, (int)g);
            findings.AddRange(run.Findings);
            done += run.Done; refused += run.Refused; saves += run.Saves; days += run.Days; steps += run.Steps;
        }
        var pace = Pace(41, 600, 300);
        findings.AddRange(pace);
        findings.AddRange(Cases());
        findings.AddRange(SaltOnce());
        var serious = findings.Where(f => !f.StartsWith("P3")).ToList();
        if (serious.Count > 0) throw new InvalidOperationException("Logikprüfung · " + string.Join(" | ", serious));
        Console.WriteLine($"OK LOGIKPRÜFUNG · 3 Zufallshöfe · {steps} Schritte · {done} ausgeführt · {refused} abgelehnt ohne Nebenwirkung · {saves} Speicherstände geladen und weitergespielt · {days} Tagesabschlüsse ohne Geld ohne Buchung · Bildrate 600 s bis 1/60 s gleiche Kasse und Bestände · Abbau unter Personalauftrag · Salz kostet die Güte einmal · {findings.Count} Hinweise P3");
    }

    public static void Frames(uint seed, double horizon)
    {
        foreach (var n in Pace(seed, horizon)) Console.WriteLine("BEFUND " + n);
    }

    public static void Run(int games = 6, int steps = 600, uint first = 1, bool verbose = true)
    {
        var findings = new List<string>();
        var cover = new Dictionary<string, (int Ok, int No)>();
        var why = new Dictionary<string, string>();
        int refused = 0, done = 0, saves = 0, days = 0;
        for (uint g = 0; g < games; g++)
        {
            var run = Play(first + g * 7919, steps, (int)(g % 3));
            findings.AddRange(run.Findings);
            refused += run.Refused; done += run.Done; saves += run.Saves; days += run.Days;
            foreach (var (k, c) in run.Cover) { var t = cover.GetValueOrDefault(k); cover[k] = (t.Ok + c.Ok, t.No + c.No); }
            foreach (var (k, m) in run.Why) why[k] = m;
        }
        for (uint g = 0; g < Math.Min(games, 4); g++) findings.AddRange(Pace(first + 31 * g + 5));
        findings.AddRange(Cases());
        findings.AddRange(SaltOnce());
        foreach (var f in findings) Console.WriteLine("BEFUND " + f);
        if (verbose) foreach (var (k, c) in cover.OrderBy(e => e.Key)) Console.WriteLine($"ABDECKUNG {k} · {c.Ok} ausgeführt · {c.No} abgelehnt" + (c.Ok == 0 && why.TryGetValue(k, out var m) ? $" · zuletzt „{m}“" : ""));
        Console.WriteLine($"Logikprüfung · {games} Zufallshöfe · {games * steps} Schritte · {done} ausgeführt · {refused} abgelehnt · {saves} Speicherstände · {days} Tageswechsel · {findings.Count} Befunde");
    }
}
