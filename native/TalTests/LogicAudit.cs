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
        public int Variant;
        public string Last = "";
        // Own tally of the integrity rules (BP-115.03), independent of the bounded histories of the game.
        public (int Signed, (string, string, int, int, decimal, decimal, decimal) Terms, int Settled)? Deal;
        public readonly HashSet<(int, int, string, string, int, string?, decimal)> RuleSeen = [];
        public readonly Dictionary<(int Day, string Rule), (int Count, decimal Spent)> RuleDay = [];
        public readonly Dictionary<(int Day, string Rule), (int Daily, int Budget)> RuleLimit = [];
        public Dictionary<string, (int Daily, int Budget)> RuleLast = [];
        public readonly HashSet<CoverClaim> ClaimSeen = [];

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
                string worker = crew.Length > 0 && run.R.Next(4) > 0 ? Pick(run, crew) : who;
                // Mostly an order from the open list of the farm, sometimes any target.
                var open = Quote(run, "Offene Personalaufgaben", () => v.OpenStaffTasks());
                if (open.Count > 0 && run.R.Next(4) > 0)
                {
                    var task = Pick(run, open.ToArray());
                    Try(run, $"Personalauftrag {task.Tool}", () => v.AssignStaff(worker, task.Tool, task.Site));
                    break;
                }
                var own = v.S.Sites.Where(x => x.Owner == 0 && (x.Grows && v.F.Find(x.Id)?.Crop != "" || x.Kind == "apple")).ToArray();
                if (own.Length == 0) break;
                var site = Pick(run, own);
                string tool = site.Kind == "apple" ? Pick(run, new[] { "roots", "pick" }) : Pick(run, new[] { "water", "weed", "feed", "harvest" });
                Try(run, $"Personalauftrag {tool}", () => v.AssignStaff(worker, tool, site.Id));
                break;
            }
            case 8:
            {
                int how = run.R.Next(3);
                string key = v.Crew.Select(w => w.Key).ToArray() is { Length: > 0 } hired && run.R.Next(3) > 0 ? Pick(run, hired) : who;
                if (how == 2) Try(run, "Übergabe an " + key, () => v.HandOver(key));
                else Try(run, "Arbeitsende " + key, () => how == 0 ? v.StopStaff(key) : v.SendHome(key));
                break;
            }
            case 9:
                // On the farm in full swing the crew mostly stays, so that their work is played.
                if (run.Variant == 3 && run.R.Next(4) > 0) break;
                Try(run, "Kündigung " + who, () => v.Dismiss(who));
                break;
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

    // Contract, farm rules and crop insurance through their ordinary commands (variant 4).
    static void Paperwork(Trial run)
    {
        var v = run.V;
        switch (run.R.Next(6))
        {
            case 0:
            {
                string k = Pick(run, Crops);
                var terms = Quote(run, "Vertragsangebot", () => v.DealQuote(k));
                // Terms may go stale before signing. Signing has to check them again and refuse without side effects.
                if (run.R.Next(4) == 0) { run.Last = "Zeit vor Vertrag"; v.Advance(run.R.Next(60, 1500)); }
                Try(run, "Liefervertrag", () => v.SignDeal(terms));
                break;
            }
            case 1:
            case 2:
                if (v.S.Rules?.Offers is { Count: > 0 } open)
                {
                    var o = Pick(run, open.ToArray());
                    if (run.R.Next(3) > 0) Try(run, "Regelvorschlag bestätigen", () => v.ConfirmRuleOffer(o.Action, o.Site, o.Person));
                    else Try(run, "Regelvorschlag verwerfen", () => v.DropRuleOffer(o.Action, o.Site, o.Person));
                }
                break;
            case 3:
                if (v.S.Rules?.Rules is { Count: > 0 } rules)
                {
                    var r = Pick(run, rules.ToArray());
                    string? mode = Pick(run, new string?[] { null, "ask", "auto" });
                    int budget = mode == "auto" ? run.R.Next(0, 30) : 0;
                    Try(run, "Regelmodus", () => v.SetRuleMode(r.Id, mode, budget));
                }
                break;
            case 4:
                if (v.S.Cover == null) Try(run, "Ernteversicherung", () => v.TakeCover());
                else Try(run, "Versicherung beenden", () => v.EndCover());
                break;
            default:
                run.Last = "Zeit";
                v.Advance(run.R.Next(30, 600));
                break;
        }
    }

    // Integrity rules of the master assignment (BP-115.03), checked after every step against the audit's own tally,
    // not against the bounded histories of the game: accepted contract terms stay as agreed, every delivery date is
    // settled once, a farm rule never reports or spends more on one day than allowed, also after its history was
    // shortened, and every insurance payout rests on a recorded damage.
    // BP-115.03: Ort und Eigentümer jeder Ware nach jedem Schritt, ohne den teuren Speichervorgang, der nur bei
    // jedem 25. Schritt läuft. Jede Charge trägt eine eigene Kennung, ihre Summe je Ware und Güte ist genau der
    // Bestand in Tasche und Haus, und keine Charge ist für Fahrt, Laufzettel oder Ladung öfter verplant, als sie Stück hat.
    static void Goods(Trial run)
    {
        var v = run.V;
        var ids = new HashSet<int>();
        var sums = new Dictionary<(string, int), int>();
        foreach (var lot in v.S.Lots)
        {
            if (!ids.Add(lot.Id) || lot.N <= 0) run.Note("P0 Ware ohne eindeutige Charge", $"{lot.K} Charge {lot.Id}");
            sums[(lot.K, lot.Q)] = sums.GetValueOrDefault((lot.K, lot.Q)) + lot.N;
            int free = v.Uncommitted(lot);
            if (free < 0) run.Note("P0 Ware doppelt verplant", $"{lot.K} Charge {lot.Id}: {lot.N} Stück, {lot.N - free} verplant");
        }
        foreach (var k in v.F.Bag.Keys)
            for (int q = 0; q < 3; q++)
                if (v.F.Stock(k, q) != sums.GetValueOrDefault((k, q)))
                    run.Note("P0 Bestand ohne Charge", $"{k} Güte {q}: {v.F.Stock(k, q)} im Bestand, {sums.GetValueOrDefault((k, q))} in Chargen");
    }

    // Gegenprobe zu Goods: ein stimmiger Bestand bleibt still, eine Ware ohne Charge, eine doppelte Kennung
    // und eine doppelt verplante Charge lösen je ihren Befund aus.
    static List<string> GoodsCases()
    {
        var notes = new List<string>();
        List<string> Probe(Action<Valley> change)
        {
            var run = new Trial(4711, 0) { Day = 1 };
            var v = run.V;
            v.F.House["carrot"][1] += 3;
            v.S.Lots.Add(new Lot(v.F.Next++, "carrot", 1, 3, v.F.Day, v.F.Day + 5));
            change(v);
            Goods(run);
            return run.Findings;
        }
        if (Probe(_ => { }).Count != 0) notes.Add("P0 Warenprüfung meldet einen stimmigen Bestand");
        if (!Probe(v => v.F.House["carrot"][1]++).Any(f => f.StartsWith("P0 Bestand ohne Charge")))
            notes.Add("P0 Warenprüfung übersieht Bestand ohne Charge");
        if (!Probe(v => { v.S.Lots.Add(v.S.Lots[^1] with { N = 1 }); v.F.House["carrot"][1]++; }).Any(f => f.StartsWith("P0 Ware ohne eindeutige Charge")))
            notes.Add("P0 Warenprüfung übersieht eine doppelte Charge");
        if (!Probe(v => v.Player.Dispatch = Enumerable.Repeat(v.S.Lots[^1].Id, 4).ToList()).Any(f => f.StartsWith("P0 Ware doppelt verplant")))
            notes.Add("P0 Warenprüfung übersieht eine doppelt verplante Charge");
        return notes;
    }

    // BP-115.03: Angestellte ohne unvereinbare Aufgaben, nach jedem Schritt. Wer gegangen ist, hat weder Dienst noch
    // Aufträge, wer heute krank ist, lernt oder Urlaub hat, ist nicht im Dienst, und höchstens eine Person führt die Tagesplanung.
    // Die Speicherprüfung kennt die erste und letzte Regel, prüft sie aber nur bei jedem 25. Schritt.
    static void Duties(Trial run)
    {
        var v = run.V;
        if (v.S.Staff is not { } book) return;
        foreach (var w in book.Crew)
        {
            if (w.Left && (w.OnDuty || w.Body.Jobs.Count != 0))
                run.Note("P0 Angestellte mit unvereinbaren Aufgaben", $"{w.Name} ist gegangen und {(w.OnDuty ? "im Dienst" : $"hat {w.Body.Jobs.Count} Aufträge")}");
            else if (!w.Left && (v.Absent(w, v.F.Day) || w.Off?.Contains(v.F.Day) == true) && w.OnDuty)
                run.Note("P0 Angestellte mit unvereinbaren Aufgaben", $"{w.Name} ist heute {(v.F.Day <= w.Sick ? "krank" : w.Study != null ? "in der Fortbildung" : "im Urlaub")} und im Dienst");
        }
        if (book.Crew.Count(w => w.Lead) is > 1 and var leads)
            run.Note("P0 Angestellte mit unvereinbaren Aufgaben", $"{leads} Personen führen die Tagesplanung");
    }

    // Gegenprobe zu Duties: ein Hof mit zwei Angestellten bleibt still, Dienst trotz Krankheit, Dienst im Urlaub,
    // Dienst nach dem Weggang und zwei Personen in der Tagesplanung lösen je den Befund aus.
    static List<string> DutiesCases()
    {
        var notes = new List<string>();
        List<string> Probe(Action<Valley, Worker, Worker> change)
        {
            var run = new Trial(4711, 0) { Day = 1 };
            var v = run.V;
            v.F.Money = 20000;
            if (!v.Engage("tomke", Contract.Teilzeit).Ok || !v.Engage("selma", Contract.Vollzeit).Ok)
                return ["P2 Personalprüfung ohne Angestellte"];
            change(v, v.Employee("tomke")!, v.Employee("selma")!);
            Duties(run);
            return run.Findings;
        }
        bool Finds(List<string> f) => f.Any(x => x.StartsWith("P0 Angestellte mit unvereinbaren Aufgaben"));
        var calm = Probe((_, _, _) => { });
        if (calm.Count != 0) notes.Add("P0 Personalprüfung meldet einen stimmigen Hof · " + string.Join(" · ", calm));
        if (!Finds(Probe((v, a, _) => { a.Sick = v.F.Day; a.Until = 900; })))
            notes.Add("P0 Personalprüfung übersieht Dienst trotz Krankheit");
        if (!Finds(Probe((v, a, _) => { a.Off = [v.F.Day]; a.Until = 900; })))
            notes.Add("P0 Personalprüfung übersieht Dienst im Urlaub");
        if (!Finds(Probe((_, a, _) => { a.Left = true; a.Until = 900; })))
            notes.Add("P0 Personalprüfung übersieht Dienst nach dem Weggang");
        if (!Finds(Probe((_, a, b) => { a.Lead = true; b.Lead = true; })))
            notes.Add("P0 Personalprüfung übersieht zwei Personen in der Tagesplanung");
        return notes;
    }

    static void Integrity(Trial run)
    {
        var v = run.V;
        Goods(run);
        Duties(run);
        if (v.S.Deal is { } d)
        {
            var terms = (d.Buyer, d.K, d.Units, d.Grade, d.Price, d.Penalty, d.Bonus);
            int settled = d.Done + d.Missed;
            if (run.Deal is { } seen && seen.Signed == d.Signed)
            {
                if (seen.Terms != terms) run.Note("P0 Vertragsbedingungen verändert", $"{seen.Terms} → {terms}");
                if (settled < seen.Settled) run.Note("P0 Vertragslieferung zurückgesetzt", $"{seen.Settled} → {settled}");
            }
            if (d.Next != d.Signed + Valley.DealLead + settled * Valley.DealEvery)
                run.Note("P0 Liefertermin nicht genau einmal abgerechnet", $"Termin Tag {d.Next} nach {settled} Abrechnungen seit Tag {d.Signed}");
            run.Deal = (d.Signed, terms, settled);
        }
        else run.Deal = null;
        if (v.S.Rules is { } book)
        {
            // A step may change a rule and cross midnight: the limits in force were those before or after the step.
            var now = book.Rules.ToDictionary(r => r.Id, r => (r.Daily, r.Budget));
            static (int Daily, int Budget) Max((int Daily, int Budget) a, (int Daily, int Budget) b) => (Math.Max(a.Daily, b.Daily), Math.Max(a.Budget, b.Budget));
            foreach (var (id, limits) in now) run.RuleLimit[(v.F.Day, id)] = Max(run.RuleLimit.GetValueOrDefault((v.F.Day, id)), limits);
            foreach (var e in book.Log)
            {
                if (!run.RuleSeen.Add((e.Day, e.Minute, e.Rule, e.Text, e.Site, e.Act, e.Spent))) continue;
                var key = (e.Day, e.Rule);
                var t = run.RuleDay.GetValueOrDefault(key);
                t = (t.Count + (e.Counts ? 1 : 0), t.Spent + (e.Act == "auto" ? e.Spent : 0));
                run.RuleDay[key] = t;
                var limit = Max(Max(run.RuleLimit.GetValueOrDefault(key), run.RuleLast.GetValueOrDefault(e.Rule)), now.GetValueOrDefault(e.Rule));
                run.RuleLimit[key] = limit;
                if (t.Count > limit.Daily) run.Note("P0 Regel über dem Tageslimit", $"{e.Rule} Tag {e.Day}: {t.Count} Meldungen bei höchstens {limit.Daily}");
                if (t.Spent > limit.Budget) run.Note("P0 Regel über dem Kostenlimit", $"{e.Rule} Tag {e.Day}: {t.Spent} € bei höchstens {limit.Budget} €");
            }
            run.RuleLast = now;
        }
        if (v.S.Cover is { } cover)
            foreach (var c in cover.Recent)
                if (run.ClaimSeen.Add(c) && !(c.Damage > 0 && c.Paid > 0 && c.Paid <= c.Damage && (c.Lost > 0 || c.To < c.From)))
                    run.Note("P0 Entschädigung ohne Schaden", $"Beet {c.Bed} Tag {c.Day}: {c.Paid} € bei Schaden {c.Damage} €, {c.Lost} Stück, Güte {c.From} → {c.To}");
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

    // Sets in the save (switched-off fixtures, starred articles) are only asked for membership. Their order in
    // the file follows the history of the set, so two equal farms may list them differently (P3, no effect on play).
    static string Canon(string raw)
    {
        var node = JsonNode.Parse(raw)!;
        static void Sort(JsonNode? parent, string key)
        {
            if (parent?[key] is not JsonArray list) return;
            var sorted = list.Select(x => x!.ToJsonString()).Order(StringComparer.Ordinal).ToArray();
            list.Clear();
            foreach (var item in sorted) list.Add(JsonNode.Parse(item));
        }
        Sort(node["world"], "disconnected");
        Sort(node["world"]?["retail"], "stars");
        return node.ToJsonString();
    }

    // Auskünfte zum nächsten Schritt über alle Höfe und Szenarien eines Laufs, davon auf dem laufenden Hof.
    static int Asked, Daily;

    // Die Auskunft zum nächsten Schritt („Heute am Hof“) und die Möglichkeiten lesen nur den Spielstand:
    // Sie lösen keinen Auftrag aus, reservieren nichts und verändern keinen Wert, auch wenn der Client sie jedes Bild fragt.
    static void Quiet(Trial run, string? before = null)
    {
        if (before == null) { run.V.FlushNotes(); before = Raw(run.V); }
        var step = run.V.NextStep();
        int offers = run.V.Possibilities().Count();
        // The farm overview (BP-106.02) only reads as well.
        int urgent = run.V.Overview().Count(l => l.Level >= 2);
        run.V.FlushNotes();
        string after = Raw(run.V);
        if (after != before && Diff(Canon(before), Canon(after)) is var touched && touched != "gleich") run.Note("P1 Auskunft verändert Zustand", $"{step.Stage} · {offers} Möglichkeiten · {urgent} dringende Zeilen der Übersicht · {touched}");
        Asked++;
        if (run.V.Established) Daily++;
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
        if (a != b && Diff(Canon(a), Canon(b)) is var change && change != "gleich") run.Note("P1 Laden verändert Zustand", change);
        Quiet(run, a);
        if (!continuity) return;
        double seconds = 30 + run.R.Next(400);
        run.V.Advance(seconds);
        loaded.Advance(seconds);
        a = Raw(run.V); b = Raw(loaded);
        if (a != b && Diff(Canon(a), Canon(b)) is var drift && drift != "gleich") run.Note("P1 Spielverlauf nach Laden abweichend", drift);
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

    // Orders for the crew on duty: an open task of the farm or the player's own list handed over.
    static void Crewing(Trial run)
    {
        var v = run.V;
        var duty = v.Crew.Where(w => w.OnDuty && v.F.Minutes < w.Until).ToArray();
        if (duty.Length == 0) { Act(run); return; }
        var w = Pick(run, duty);
        var open = Quote(run, "Offene Personalaufgaben", () => v.OpenStaffTasks());
        if (open.Count > 0 && run.R.Next(3) > 0)
        {
            var task = Pick(run, open.ToArray());
            Try(run, $"Personalauftrag {task.Tool}", () => v.AssignStaff(w.Key, task.Tool, task.Site));
        }
        else Try(run, "Übergabe an Personal", () => v.HandOver(w.Key));
    }

    // Variant 0: manual start with 32 €. 1: test capital 3.000 €. 2: capital, strict nature and drought rules.
    static Trial Play(uint seed, int steps, int variant = 0)
    {
        var run = new Trial(seed, steps) { Day = 1, Variant = variant };
        if (variant is 1 or 2) { run.V.F.Money = 3000; run.V.SetMoneyRules(new((CreditRisk)(1 + seed % 3), seed % 2 == 0)); }
        if (variant == 2) { run.V.SetNature(HabitatSettings.Active); run.V.SetDryRule(3); }
        if (variant == 4)
        {
            // Contracts, farm rules and crop insurance, played through their ordinary commands.
            run.V.F.Money = 3000;
            Try(run, "Betriebsregel", () => run.V.AddRule("dry", 40, 3, "auto"));
            Try(run, "Betriebsregel", () => run.V.AddRule("well", 30, 2, "auto", 12));
            Try(run, "Betriebsregel", () => run.V.AddRule("ripe", 1, 3, "ask"));
            Try(run, "Betriebsregel", () => run.V.AddRule("cash", 200, 1));
            Try(run, "Ernteversicherung", () => run.V.TakeCover());
        }
        if (variant == 3)
        {
            // A farm in full swing: the player acts at random while three employees work their shifts.
            run.V.F.Money = 20000;
            run.Opening = run.V.F.Money;
            var notes = new List<string>();
            Equip(run.V, notes);
            run.Findings.AddRange(notes);
            Books(run);
        }
        run.Opening = run.Days == 0 && variant != 3 ? run.V.F.Money : run.Opening;
        int booked = 0;
        for (int i = 0; i < steps; i++)
        {
            var v = run.V;
            if (variant == 3 && booked < v.F.Day && v.F.Minutes < 900 && v.Employee("enno") is { OnDuty: false } helper && helper.Sick < v.F.Day)
            {
                booked = v.F.Day;
                Try(run, "Schichtbuchung enno", () => v.BookShift("enno", v.F.Day, 5 * ((int)Math.Ceiling(v.F.Minutes / 5) + 2), 360));
            }
            if (variant == 4 && run.R.Next(6) == 0) Paperwork(run);
            else if (variant == 3 && run.R.Next(4) == 0) Crewing(run);
            else Act(run);
            Books(run);
            Integrity(run);
            if (variant == 3) Twice(run);
            if (v.Established) Quiet(run);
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
    sealed record Stand(int Grade, int Units, int Exposure, int Change, int Stress, int From = -1, int To = -1);
    static Stand Grow(string crop, bool active, bool site, bool salt, uint seed = 263, int thirst = 0)
    {
        var v = Valley.Create(seed);
        v.F.Seeds[crop] = 40;
        // With thirst the bed is insured before sowing, and at harvest time it has suffered that many dry nights.
        if (thirst > 0 && !v.TakeCover().Ok) throw new InvalidOperationException("Ernteversicherung startet nicht");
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
        if (thirst > 0 && h != null) h.Thirst = thirst;
        var claim = thirst > 0 ? v.ClaimFor(bed) : null;
        return new(v.Game.Grade(bed), v.Game.HarvestUnits(bed), bed.Exposure, h?.GradeChange ?? 0, h?.Stress ?? 0, claim?.From ?? -1, claim?.To ?? -1);
    }

    // The crop insurance compares with the same harvest without the drought. With site stress that harvest keeps
    // the grade the core takes once, so both nature profiles name the same grades for the same dry nights.
    internal static string Insured() => InsuredOnce() is { Count: > 0 } n ? "BEFUND " + string.Join(" | ", n) : "Versicherung mit Standortstress ohne Befund";
    static List<string> InsuredOnce()
    {
        var natural = Grow("tomato", false, true, true, thirst: 9);
        var active = Grow("tomato", true, true, true, thirst: 9);
        if (natural.From < 0) return [$"P2 Fall Versicherung mit Standortstress · Vorbedingung fehlt · Natürlich ohne Erstattung, Güte {natural.Grade}"];
        if (natural.From != active.From || natural.To != active.To)
            return [$"P2 Versicherung verwechselt Standortstress mit Trockenschaden · Tomate auf Salz nach 9 trockenen Nächten: Natürlich Güte {natural.From}→{natural.To}, Aktiv {(active.From < 0 ? "keine Erstattung" : $"{active.From}→{active.To}")}"];
        return [];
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

    // Scenario 9 and 12 of the audit: the same farm and village with the AI switched off, switched on with a model
    // that fails on every request, and switched on with a model that always picks the last offered option.
    // The core stays authoritative: weather and the cash chain hold in every run, every save loads, the model
    // can only choose among the options of the core, and a failing model leaves the native decision in place.
    sealed class Outage : ILocalInference
    {
        public int Calls;
        public Task<string> Complete(ModelQuery q, CancellationToken token) { Calls++; throw new HttpRequestException("Modell nicht erreichbar"); }
    }
    sealed class Contrary : ILocalInference
    {
        public int Calls;
        public Task<string> Complete(ModelQuery q, CancellationToken token)
        {
            Calls++;
            return Task.FromResult(JsonSerializer.Serialize(new { choice = q.Ids.Last(), tone = "direct" }));
        }
    }
    internal static (List<string> Notes, string Summary) Minds(int days = 8, uint seed = 263)
    {
        var notes = new List<string>();
        var device = new ModelEndpoint(true);
        var load = new MachineLoad(.11, 4096, 512, .1);
        string[] weather = new string[3];
        int asked = 0, changed = 0, kept = 0, fallback = 0, sold = 0, saves = 0;
        for (int mode = 0; mode < 3; mode++)
        {
            var run = new Trial(seed, 0) { Day = 1 };
            var v = run.V;
            v.F.Money = 200;
            run.Opening = v.F.Money;
            if (!v.Build("stand", new(0, 5)).Ok) { notes.Add("P2 Szenario KI · Hofstand nicht gebaut"); return (notes, ""); }
            int stand = v.S.Sites.Single(x => x.Kind == "stand").Id;
            if (mode > 0) foreach (string module in new[] { "economy", "world", "dynamics" }) v.ConfigureMind(module, new(Assistance.Autonomous));
            ILocalInference model = mode == 1 ? new Outage() : new Contrary();
            var service = new MindService(model);
            var sky = new List<string>();
            for (int day = 0; day < days; day++)
            {
                run.Last = $"Tageswechsel {(mode == 0 ? "KI aus" : mode == 1 ? "Modellausfall" : "Modell")}";
                if (!v.Finish().Ok) { notes.Add($"P0 Szenario KI · Tageswechsel blockiert · Modus {mode} · Tag {v.F.Day}"); break; }
                Books(run);
                sky.Add(v.F.Weather);
                while (mode > 0 && v.Brain.NextDaily() is { } t)
                {
                    string native = t.Selected;
                    var options = t.State.Options.Select(o => o.Id).ToHashSet();
                    MindAnswer answer;
                    try { answer = v.Brain.AskLocal(t, device, load, service: service).GetAwaiter().GetResult(); }
                    catch (Exception e) { notes.Add($"P0 Szenario KI · Anfrage wirft {e.GetType().Name} · {t.Spec.Id}"); break; }
                    var status = v.Brain.Revise(t, answer);
                    asked++;
                    if (!status.Ok) notes.Add($"P1 Szenario KI · Revision abgelehnt · {t.Spec.Id} · {status.Message}");
                    if (!answer.FromModel) { fallback++; if (t.Selected != native) notes.Add($"P1 Szenario KI · Ausfall ändert die Kernentscheidung · {t.Spec.Id} · {native} → {t.Selected}"); }
                    else if (!options.Contains(t.Selected)) notes.Add($"P0 Szenario KI · Modell wählt außerhalb der Optionen · {t.Spec.Id} · {t.Selected}");
                    else if (t.Selected == native) kept++; else changed++;
                    if (mode == 1 && answer.FromModel) notes.Add($"P1 Szenario KI · Antwort trotz Ausfall · {t.Spec.Id}");
                }
                if (v.DemandToday is { } focus)
                {
                    WorldDecisionTests.Stock(v, focus.Item, 1);
                    if (v.Bids(stand, focus.Item, 1, 1, 0).FirstOrDefault(b => b.Accepts) is { } bid && v.PersonalOffer(stand, focus.Item, 1, 1, false, bid.Limit, bid.Person) is { } offer)
                    {
                        decimal cash = v.F.Money;
                        run.Last = "Verkauf zur Tagesnachfrage";
                        if (!v.Ship(offer).Ok) notes.Add($"P1 Szenario KI · Verkauf zur Tagesnachfrage abgelehnt · Tag {v.F.Day}");
                        for (int i = 0; i < 16000 && (v.Busy || v.Player.Next != null); i++) v.Advance(.05);
                        if (v.F.Money != cash + bid.Limit) notes.Add($"P1 Szenario KI · Erlös weicht vom Gebot ab · {cash} + {bid.Limit} ≠ {v.F.Money}");
                        sold++;
                    }
                }
                Persist(run, day % 3 == 2);
                saves++;
                v = run.V;
            }
            notes.AddRange(run.Findings);
            weather[mode] = string.Join(",", sky);
            if (mode == 1 && model is Outage o && o.Calls == 0 && asked > 0) notes.Add("P2 Szenario KI · Ausfallmodell nie gefragt");
        }
        if (weather[0] != weather[1] || weather[1] != weather[2]) notes.Add($"P1 Szenario KI · Wetter hängt von der KI ab · {weather[0]} | {weather[1]} | {weather[2]}");
        if (changed == 0) notes.Add("P2 Szenario KI · Modell hat keine Entscheidung geändert, der Modellweg ist unbelegt");
        return (notes, $"KI aus, Modellausfall und Modell je {days} Tage · {asked} Rückfragen, {changed} geändert, {kept} bestätigt, {fallback} nach Kernregel · {sold} Verkäufe · {saves} Speicherstände · gleiches Wetter");
    }

    // Section 13 of the audit: every saved game of an earlier version in the fixtures loads, passes the save
    // rules and plays on at random with the same checks as a new farm: no money without a booking, refusals
    // without side effects, every save loads to the same state and the same further course.
    internal static (List<string> Notes, string Summary) Legacy(int steps = 150)
    {
        var notes = new List<string>();
        int files = 0, done = 0, saves = 0, days = 0;
        foreach (var path in Directory.GetFiles(Path.Combine(AppContext.BaseDirectory, "Fixtures"), "*.bloomtal").Order(StringComparer.Ordinal))
        {
            string name = Path.GetFileName(path);
            Valley old;
            try { old = ValleyStore.Decode(File.ReadAllBytes(path)); }
            catch (Exception e) { notes.Add($"P1 Altspielstand lädt nicht · {name} · {(e.InnerException ?? e).Message}"); continue; }
            files++;
            var run = new Trial((uint)(7001 + files), steps) { V = old, Day = old.F.Day };
            var log = old.F.Log;
            run.Opening = old.F.Money - log.Gain + log.Cost - log.Funding;
            Persist(run, true);
            for (int i = 0; i < steps; i++)
            {
                Act(run);
                Books(run);
                // Auf dem laufenden Hof fragt der Client „Heute am Hof“ nach jedem Handgriff neu.
                if (run.V.Established) Quiet(run);
                if (i % 25 == 24) Persist(run, i % 50 == 49);
            }
            notes.AddRange(run.Findings.Select(f => $"{f} · {name}"));
            done += run.Done; saves += run.Saves; days += run.Days;
        }
        if (files == 0) notes.Add("P2 Altspielstände · keine Beispieldateien gefunden");
        return (notes, $"{files} Altspielstände geladen und je {steps} Schritte weitergespielt · {done} ausgeführt · {days} Tagesabschlüsse · {saves} Speicherstände");
    }

    // Save, load and play on with the loaded copy, as a player does after a restart.
    static Valley Reload(Trial run)
    {
        run.V.FlushNotes();
        run.V = ValleyStore.Decode(ValleyStore.Encode(run.V));
        return run.V;
    }
    static void Drain(Valley v)
    {
        for (int i = 0; i < 40000 && (v.Busy || v.Player.Next != null); i++) v.Advance(.05);
    }

    // Scenario 8 of the audit: the building supplier runs short in summer while a drought holds the valley.
    // Water deliveries, a pre-order across the shortage, the refill of a rack and the books have to hold
    // together. Every morning is saved and loaded, every third one is also played on in both copies.
    internal static (List<string> Notes, string Summary) Shortfall(uint seed = 263)
    {
        var notes = new List<string>();
        var run = new Trial(seed, 0) { Day = 1 };
        var v = run.V;
        v.F.Options.Length = 28;
        v.F.Money = 3000;
        run.Opening = v.F.Money;
        v.SetDryRule(3);
        var gap = v.ShortageOfSeason(1);
        if (gap is not { Supplier.Key: "bau" } || gap.Until - gap.From + 1 != Valley.ShortageDays(28))
            return ([$"P2 Szenario Lieferengpass · Vorbedingung fehlt · {gap}"], "");
        string part = Valley.RangeGoods.Values.First(p => Valley.SupplierOf(p.Key) == gap.Supplier && Valley.PreorderLimit(p) > p.Shelf).Key;
        int units = Valley.RangeGoods[part].Shelf + 1, full = -1, orders = 0, litres = 0, stage = 0;
        decimal price = 0;
        bool paid = false;
        void Fetch()
        {
            run.Last = "Abholung";
            if (!v.CollectGoods().Ok) { notes.Add($"P1 Szenario Lieferengpass · Abholung abgelehnt · Tag {v.F.Day}"); return; }
            Drain(v);
            if (v.PendingPurchase != null) notes.Add($"P1 Szenario Lieferengpass · Abholung bleibt offen · Tag {v.F.Day}");
        }
        while (v.F.Day <= gap.Until + 1)
        {
            int day = v.F.Day;
            bool scarce = day >= gap.From && day <= gap.Until;
            if (scarce && v.Deliveries.Contains(gap.Supplier)) notes.Add($"P1 Szenario Lieferengpass · {gap.Supplier.Name} liefert im Engpass · Tag {day}");
            stage = Math.Max(stage, v.DryStage);
            // The well is short: the missing water is delivered once and booked once.
            if (v.WaterOffer(1) is { Reason: "", Room: > 0 } room)
            {
                var offer = v.WaterOffer(room.Room);
                decimal cash = v.F.Money, well = v.S.Water.Well;
                run.Last = "Wasserlieferung";
                if (!v.ConfirmWaterDelivery(offer).Ok) notes.Add($"P1 Szenario Lieferengpass · Wasserlieferung abgelehnt · Tag {day} · {offer.Reason}");
                else
                {
                    orders++; litres += offer.Litres;
                    if (v.F.Money != cash - offer.Cost || v.S.Water.Well != well + offer.Litres)
                        notes.Add($"P0 Szenario Lieferengpass · Wasserlieferung bucht {cash - v.F.Money} € und {v.S.Water.Well - well} l statt {offer.Cost} € und {offer.Litres} l");
                    if (v.OrderWater(1).Ok) notes.Add($"P1 Szenario Lieferengpass · Wasser am selben Tag doppelt geliefert · Tag {day}");
                }
            }
            if (day == gap.From - 1)
            {
                // The last lamp before the shortage: the rack is refilled on the morning after it.
                full = v.OnShelf("lamp");
                run.Last = "Einkauf vor dem Engpass";
                if (!v.Checkout(v.QuoteBasket([new("lamp", 1)])).Ok) notes.Add($"P1 Szenario Lieferengpass · Einkauf vor dem Engpass abgelehnt · Tag {day}");
                else Fetch();
                if (v.Outlook("lamp").Next != gap.Until + 1) notes.Add($"P1 Szenario Lieferengpass · Nachschub Tag {v.Outlook("lamp").Next} statt {gap.Until + 1}");
            }
            if (day == gap.From)
            {
                var terms = v.QuotePreorder(part, units);
                if (terms.Block != "" || terms.Day != gap.Until + 1 || terms.Day > day + Valley.MaxPreorderWait)
                    notes.Add($"P1 Szenario Lieferengpass · Vorbestellung im Engpass · „{terms.Block}“ · Tag {terms.Day} statt {gap.Until + 1}");
                else
                {
                    decimal cash = v.F.Money;
                    run.Last = "Vorbestellung im Engpass";
                    if (!v.PlacePreorder(terms).Ok || v.F.Money != cash) notes.Add($"P1 Szenario Lieferengpass · Vorbestellung nicht angenommen oder sofort bezahlt · Tag {day}");
                    price = terms.Price;
                }
            }
            if (scarce && day > gap.From && (v.PreorderOf(part) is not { Ready: false } waiting || waiting.Due != gap.Until + 1))
                notes.Add($"P1 Szenario Lieferengpass · Vorbestellung wartet nicht auf den Morgen nach dem Engpass · Tag {day}");
            if (day == gap.Until + 1)
            {
                if (!v.Deliveries.Contains(gap.Supplier) || v.PreorderOf(part) is not { Ready: true })
                    notes.Add($"P1 Szenario Lieferengpass · Morgen nach dem Engpass ohne Lieferung · Wetter {v.F.Weather}");
                if (v.OnShelf("lamp") != full || v.OnOrder("lamp") != 0)
                    notes.Add($"P1 Szenario Lieferengpass · Lampenregal {v.OnShelf("lamp")} von {full}, {v.OnOrder("lamp")} unterwegs");
                var bill = v.QuoteReady();
                decimal cash = v.F.Money;
                run.Last = "Vorbestellung bezahlen";
                if (bill.Block != "" || !v.PayPreorders(bill).Ok) notes.Add($"P1 Szenario Lieferengpass · Vorbestellung nicht bezahlbar · „{bill.Block}“");
                else
                {
                    paid = true;
                    if (cash - v.F.Money != price || bill.Cost != price) notes.Add($"P0 Szenario Lieferengpass · Vorbestellung kostet {cash - v.F.Money} € statt {price} €");
                    if (v.PayPreorders(bill).Ok) notes.Add("P0 Szenario Lieferengpass · Vorbestellung doppelt bezahlt");
                    Fetch();
                }
            }
            Books(run);
            Persist(run, day % 3 == 0);
            v = Reload(run);
            if (day == gap.Until + 1) break;
            run.Last = "Tageswechsel";
            v.F.Forecast = "sun";
            if (!v.Finish().Ok) { notes.Add($"P0 Szenario Lieferengpass · Tageswechsel blockiert · Tag {day}"); break; }
        }
        Books(run);
        notes.AddRange(run.Findings);
        if (stage < 2 || orders == 0 || !paid) notes.Add($"P2 Szenario Lieferengpass · unvollständig · Stufe {stage}, {orders} Wasserlieferungen, bezahlt {paid}");
        return (notes, $"Engpass {gap.Supplier.Name} Tag {gap.From} bis {gap.Until} bei {Valley.DryStageName(stage)} · {orders} Wasserlieferungen mit {litres} l je einmal gebucht · Vorbestellung zum Morgen danach einmal bezahlt · Regal einmal aufgefüllt · {run.Saves} Speicherstände");
    }

    // Eight beds, the installations around the house and three employees with all duties: a farm in full swing.
    static (int Sown, List<string> Built) Equip(Valley v, List<string> notes)
    {
        string[] crops = ["lettuce", "radish", "carrot", "bean", "tomato"];
        foreach (var crop in crops) v.F.Seeds[crop] = 40;
        int sown = 0;
        for (int z = 0; z <= 10 && sown < 8; z += 2)
            for (int x = -2; x <= 10 && sown < 8; x += 2)
            {
                var cell = new Cell(x, z);
                if (!v.Order("hoe", cell).Ok) continue;
                Drain(v);
                if (v.Order("sow", cell, crops[sown % crops.Length]).Ok) { Drain(v); sown++; }
            }
        var home = v.Home.Door;
        var built = new List<string>();
        foreach (var kind in new[] { "stand", "shed", "pump", "coop", "kitchen", "glass", "pond", "lamp" })
        {
            bool done = false;
            for (int r = 4; r < 18 && !done; r++)
                foreach (var c in new[] { home.Offset(r, 0), home.Offset(-r, 0), home.Offset(0, r), home.Offset(0, -r), home.Offset(r, r), home.Offset(-r, r), home.Offset(r, -r), home.Offset(-r, -r) })
                    if (v.Build(kind, c).Ok) { Drain(v); built.Add(kind); done = true; break; }
        }
        var crew = new (string Key, Contract Kind)[] { ("tomke", Contract.Teilzeit), ("selma", Contract.Vollzeit), ("enno", Contract.Aushilfe) };
        foreach (var (key, kind) in crew)
            if (!v.Engage(key, kind).Ok || !v.SetDuties(key, (1 << Valley.StaffTools.Length) - 1, true).Ok)
                notes.Add($"P2 Großhof · {key} nicht eingestellt");
        return (sown, built);
    }

    // The same job must never be worked twice at once: one target, one tool, one person.
    static int Twice(Trial run)
    {
        var v = run.V;
        int doubled = 0;
        var jobs = v.Crew.Select(w => w.Body).Append(v.Player).Append(v.Helper)
            .SelectMany(a => a.Jobs.Take(1).Select(j => (a.Name, j.Tool, j.Goal))).ToList();
        foreach (var g in jobs.GroupBy(j => (j.Tool, j.Goal)).Where(g => g.Count() > 1 && g.Key.Tool is "water" or "roots" or "weed" or "feed" or "harvest" or "pick"))
        {
            doubled++;
            run.Note("P1 Doppelte Arbeit", $"{g.Key.Tool} auf {g.Key.Goal} von {string.Join(" und ", g.Select(j => j.Name))}");
        }
        return doubled;
    }

    // Scenario 10 of the audit: a large farm with three employees, installations and planted beds.
    // At noon the farm is saved and the copy plays on next to the original mid-shift; every evening the
    // loaded copy carries on. Nobody does the same job twice, every shift is paid once.
    internal static (List<string> Notes, string Summary) BigFarm(int days = 6, uint seed = 263)
    {
        var notes = new List<string>();
        var run = new Trial(seed, 0) { Day = 1 };
        var v = run.V;
        v.F.Money = 20000;
        run.Opening = v.F.Money;
        var (sown, built) = Equip(v, notes);
        if (sown < 4 || built.Count < 5 || notes.Count > 0)
            return ([.. notes, $"P2 Szenario Großhof · Vorbedingung fehlt · {sown} Beete, {built.Count} Anlagen ({string.Join(", ", built)})"], "");
        Books(run);
        int doubled = 0, noon = 0, size = 0;
        for (int n = 0; n < days; n++)
        {
            int day = v.F.Day;
            run.Last = "Schichtbuchung enno";
            if (v.Employee("enno") is { } helper && helper.Sick < day && v.BookShift("enno", day, 5 * ((int)Math.Ceiling(v.F.Minutes / 5) + 2), 360) is { Ok: false } refused)
                notes.Add($"P2 Szenario Großhof · Schicht für enno abgelehnt · Tag {day} · {v.F.Minutes:0} min · {refused.Message}");
            bool saved = false;
            for (int i = 0; i < 4000 && v.F.Day == day && v.F.Minutes < 1140; i++)
            {
                v.Advance(.5);
                doubled += Twice(run);
                if (!saved && v.F.Minutes >= 720)
                {
                    saved = true; noon++;
                    run.Last = "Speichern mitten in der Schicht";
                    Persist(run, true);
                }
                Books(run);
            }
            Drain(v);
            run.Last = "Tageswechsel";
            if (!v.Finish().Ok) { notes.Add($"P0 Szenario Großhof · Tageswechsel blockiert · Tag {day}"); break; }
            Books(run);
            foreach (var g in v.Payroll.Where(p => p.Day == day && p.Kind == "Schicht").GroupBy(p => p.Who).Where(g => g.Count() > 1))
                notes.Add($"P0 Szenario Großhof · {g.Key} bekommt die Schicht von Tag {day} {g.Count()}-mal bezahlt");
            v.FlushNotes();
            size = Math.Max(size, ValleyStore.Encode(v).Length);
            Persist(run, false);
            v = Reload(run);
        }
        notes.AddRange(run.Findings);
        var totals = v.StaffTotals;
        if (totals.Tasks == 0) notes.Add("P2 Szenario Großhof · Angestellte haben nichts erledigt");
        return (notes, $"Großhof {days} Tage mit {sown} Beeten, {built.Count} Anlagen und 3 Angestellten · {totals.Shifts} Schichten je einmal bezahlt · {totals.Tasks} Aufträge ohne doppelte Arbeit · {noon} Speicherstände im Dienst weitergespielt · bis {size / 1024} KB");
    }

    // The permanent short form for the full core run: five farms (manual start, credit rules, strict nature, crew on duty,
    // contract with farm rules and crop insurance),
    // one frame-rate comparison and the targeted cases. Fails on every finding of class P0 to P2.
    public static void Check()
    {
        var findings = new List<string>();
        int done = 0, refused = 0, saves = 0, days = 0, steps = 0, crew = 0;
        Asked = Daily = 0;
        var replays = new List<(uint Seed, int Variant, string State)>();
        int paper = 0;
        for (uint g = 0; g < 5; g++)
        {
            var run = Play(11 + g * 7919, 500, (int)g);
            if (g is 0 or 3 or 4) replays.Add((11 + g * 7919, (int)g, Raw(run.V)));
            if (g == 4) paper = run.Cover.Where(c => c.Key is "Liefervertrag" or "Regelvorschlag bestätigen" or "Ernteversicherung").Sum(c => c.Value.Ok);
            findings.AddRange(run.Findings);
            done += run.Done; refused += run.Refused; saves += run.Saves; days += run.Days; steps += run.Steps;
            crew += run.Cover.Where(c => c.Key.StartsWith("Personalauftrag") || c.Key.StartsWith("Übergabe")).Sum(c => c.Value.Ok);
        }
        if (crew == 0) findings.Add("P2 Zufallshof mit Personal · kein Personalauftrag ausgeführt");
        if (paper == 0) findings.Add("P2 Vertragshof · weder Vertrag noch Regelvorschlag oder Versicherung ausgeführt");
        // Same start value, same course: nothing outside the save carries over from one farm to the next.
        foreach (var (seed, variant, before) in replays)
        {
            string twice = Raw(Play(seed, 500, variant).V);
            if (before != twice && Diff(before, twice) is var replay && replay != "gleich") findings.Add($"P1 Gleicher Startwert, anderer Verlauf · Variante {variant} · {replay}");
        }
        var pace = Pace(41, 600, 300);
        findings.AddRange(pace);
        findings.AddRange(Cases());
        findings.AddRange(GoodsCases());
        findings.AddRange(DutiesCases());
        findings.AddRange(SaltOnce());
        findings.AddRange(InsuredOnce());
        var (minds, mindSummary) = Minds(8);
        var (shortfall, shortSummary) = Shortfall();
        var (farm, farmSummary) = BigFarm(7);
        var (legacy, legacySummary) = Legacy(100);
        findings.AddRange(minds); findings.AddRange(shortfall); findings.AddRange(farm); findings.AddRange(legacy);
        var serious = findings.Where(f => !f.StartsWith("P3")).ToList();
        if (serious.Count > 0) throw new InvalidOperationException("Logikprüfung · " + string.Join(" | ", serious));
        Console.WriteLine($"OK LOGIKPRÜFUNG · 5 Zufallshöfe, einer mit Personal im Dienst, einer mit Vertrag, Regeln und Versicherung · {steps} Schritte · {done} ausgeführt · {crew} Personalaufträge und Übergaben · {paper} Verträge, Regelvorschläge und Policen · {refused} abgelehnt ohne Nebenwirkung · {saves} Speicherstände geladen und weitergespielt · {Asked} Auskünfte zum nächsten Schritt ohne Nebenwirkung, {Daily} davon auf dem laufenden Hof · {days} Tagesabschlüsse ohne Geld ohne Buchung · gleicher Startwert gleicher Verlauf · Bildrate 600 s bis 1/60 s gleiche Kasse und Bestände · Abbau unter Personalauftrag · Salz kostet die Güte einmal, auch in der Ernteversicherung · jede Ware nach jedem Schritt in genau einer Charge und nie doppelt verplant · Angestellte nie krank, in Fortbildung, im Urlaub oder gegangen im Dienst, höchstens eine Tagesplanung · {mindSummary} · {shortSummary} · {farmSummary} · {legacySummary} · {findings.Count} Hinweise P3");
    }

    public static void Frames(uint seed, double horizon)
    {
        foreach (var n in Pace(seed, horizon)) Console.WriteLine("BEFUND " + n);
    }

    public static void Run(int games = 6, int steps = 600, uint first = 1, bool verbose = true, int variant = -1)
    {
        var findings = new List<string>();
        var cover = new Dictionary<string, (int Ok, int No)>();
        var why = new Dictionary<string, string>();
        int refused = 0, done = 0, saves = 0, days = 0;
        Asked = Daily = 0;
        for (uint g = 0; g < games; g++)
        {
            var run = Play(first + g * 7919, steps, variant >= 0 ? variant : (int)(g % 5));
            findings.AddRange(run.Findings);
            refused += run.Refused; done += run.Done; saves += run.Saves; days += run.Days;
            foreach (var (k, c) in run.Cover) { var t = cover.GetValueOrDefault(k); cover[k] = (t.Ok + c.Ok, t.No + c.No); }
            foreach (var (k, m) in run.Why) why[k] = m;
        }
        for (uint g = 0; g < Math.Min(games, 4); g++) findings.AddRange(Pace(first + 31 * g + 5));
        findings.AddRange(Cases());
        findings.AddRange(GoodsCases());
        findings.AddRange(DutiesCases());
        findings.AddRange(SaltOnce());
        findings.AddRange(InsuredOnce());
        foreach (var (notes, summary) in new[] { Minds(8), Shortfall(), BigFarm(7), Legacy(100) })
        {
            findings.AddRange(notes);
            if (verbose && summary != "") Console.WriteLine("SZENARIO " + summary);
        }
        foreach (var f in findings) Console.WriteLine("BEFUND " + f);
        if (verbose) foreach (var (k, c) in cover.OrderBy(e => e.Key)) Console.WriteLine($"ABDECKUNG {k} · {c.Ok} ausgeführt · {c.No} abgelehnt" + (c.Ok == 0 && why.TryGetValue(k, out var m) ? $" · zuletzt „{m}“" : ""));
        Console.WriteLine($"Logikprüfung · {games} Zufallshöfe · {games * steps} Schritte · {done} ausgeführt · {refused} abgelehnt · {saves} Speicherstände · {Asked} Auskünfte, {Daily} auf dem laufenden Hof · {days} Tageswechsel · {findings.Count} Befunde");
    }
}
