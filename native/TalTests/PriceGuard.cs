using System.Text.Json;
using Bloom;

namespace Tal;

// BP-115.03 · Szenario I des Master-Auftrags: Preismanipulation. Die zehn Vorgänge des Szenarios, gespielt über die
// gewöhnlichen Befehle des Kerns. Jede Probe vergleicht das Spiel nur mit sich selbst: dieselbe Vorschau mehrmals,
// dieselbe Entscheidung auf zwei geladenen Kopien, eine Lieferung im Ganzen und in Teilen, ein Angebot vor und nach
// Mitternacht. Jede Regel hat eine Gegenprobe, die ihren Befund mit einem absichtlich falschen Vorgang auslöst.
// Befunde der Klassen P0 bis P2 lassen den Kernlauf scheitern, P3 sind Hinweise.
static class PriceGuard
{
    sealed class Probe
    {
        public readonly List<string> Notes = [];
        public void Note(string kind, string detail)
        {
            string line = kind + " · " + detail;
            if (Notes.Count < 40 && !Notes.Contains(line)) Notes.Add(line);
        }
        public bool Finds(string kind) => Notes.Any(n => n.StartsWith(kind, StringComparison.Ordinal));
    }

    // Zähler für die OK-Zeile.
    static int Looks, Decided, Talks, Splits, Lines, Returns, Pairs, Holds, Bought;
    // Einzelne Ergebnisse nur im Kurzlauf --preisschutz.
    static bool Loud;
    static void Say(string line) { if (Loud) Console.WriteLine("  " + line); }

    // Ein Hof mit 3.000 €, Kreditprofil, Hofstand und freier Ware im Haus: Äpfel und Möhren der Güte 1. Auf Wunsch erst
    // am Morgen eines späteren Tages, die Tage davor vergehen auf dem leeren Hof.
    static Valley Farm(uint seed = 263, int apples = 12, int carrots = 12, int day = 1)
    {
        var v = Valley.Create(seed);
        for (int i = 0; i < 400 && v.F.Day < day; i++) v.Advance(1440);
        if (v.F.Day != day) throw new InvalidOperationException($"Preisschutz · Tag {day} nicht erreicht");
        v.F.Money = 3000;
        if (!v.SetMoneyRules(new(CreditRisk.Normal)).Ok) throw new InvalidOperationException("Preisschutz · Kreditprofil");
        if (!v.Build("stand", new(0, 5)).Ok) throw new InvalidOperationException("Preisschutz · kein Platz für den Hofstand");
        Stock(v, "apple", apples);
        Stock(v, "carrot", carrots);
        v.FlushNotes();
        return v;
    }
    // In Chargen so groß wie eine Ernte eines Beets oder Baums, damit jeder Spielstand gültig bleibt.
    static void Stock(Valley v, string k, int n)
    {
        var good = Valley.Content.Goods[k];
        int most = Valley.Content.Crop(k) ? Planting.For(good, 1).Yield + Valley.YieldRoom(k) : Math.Max(1, good.Yield);
        v.F.House[k][1] += Math.Max(0, n);
        for (; n > 0; n -= most) v.S.Lots.Add(new(v.F.Next++, k, 1, Math.Min(most, n), v.F.Day, v.F.Day + Valley.ShelfLife(k) - 1));
    }
    // Die erste Welt, deren Baustoffhandel den größten Nachlass auf Bauteile gibt, und der letzte Tag dieses Angebots.
    // Ein Hof an diesem Tag kauft Bauteile so günstig, wie es das Spiel zulässt, und seine Mitternachtsprobe läuft
    // über das Ende der Angebotstage.
    static (uint Seed, int Day) OfferDay()
    {
        int most = Valley.MaxReductionFor(SupplyKind.Bauteile);
        for (uint seed = 1; seed <= 40; seed++)
        {
            var v = Valley.Create(seed);
            for (int day = 2; day <= 60; day++)
                if (v.BargainsOn(day).FirstOrDefault(b => !b.Clearance && b.Covers(SupplyKind.Bauteile) && b.Percent == most) is { } b)
                    return (seed, b.Until);
        }
        throw new InvalidOperationException("Preisschutz · keine Welt mit dem größten Nachlass auf Bauteile");
    }
    static byte[] Save(Valley v) { v.FlushNotes(); return ValleyStore.Encode(v); }
    static Valley Load(byte[] save) => ValleyStore.Decode(save);
    static void Drain(Valley v) { for (int i = 0; i < 30000 && v.Busy; i++) v.Advance(.1); }
    static string State(Valley v) { v.FlushNotes(); return LogicAudit.Raw(v); }
    static int Stand(Valley v) => v.S.Sites.First(x => x.Kind == "stand" && x.Owner == 0).Id;
    static int Units(Valley v) => v.S.Lots.Sum(l => l.N);
    static string Json(object? value) => JsonSerializer.Serialize(value, Data.Json);
    static Result Ship(Valley v, Trade? t) => t == null ? Result.No("Kein Angebot.") : v.Ship(t);
    // Der Haushalt, der am Hofstand heute für drei Äpfel bietet.
    static int Household(Valley v) => v.Bids(Stand(v), "apple", 1, 3, 0).FirstOrDefault(b => b.Accepts)?.Person ?? 2;
    static Intention Talk(Valley v, int count = 3) => new(NeighbourBid.Key, Household(v), Stand(v), "apple", 1, count, 199m);

    // Jede Ware liegt in genau einer Charge, die Chargen ergeben den Bestand, keine Charge ist doppelt verplant.
    static string Consistent(Valley v)
    {
        var ids = new HashSet<int>();
        foreach (var lot in v.S.Lots)
        {
            if (!ids.Add(lot.Id) || lot.N <= 0) return $"{lot.K} Charge {lot.Id} doppelt oder leer";
            if (v.Uncommitted(lot) < 0) return $"{lot.K} Charge {lot.Id} doppelt verplant";
        }
        foreach (var k in v.F.Bag.Keys)
            for (int q = 0; q < 3; q++)
                if (v.F.Stock(k, q) is var n && n != v.S.Lots.Where(l => l.K == k && l.Q == q).Sum(l => l.N))
                    return $"{k} Güte {q}: {n} im Bestand, {v.S.Lots.Where(l => l.K == k && l.Q == q).Sum(l => l.N)} in Chargen";
        return "";
    }

    // ---------------------------------------------------------------------------------------------------------------
    // Vorgang 1 · Wiederholtes Öffnen der Preisvorschau. Jede Vorschau dreimal auf demselben Hof: gleiche Antwort und
    // kein veränderter Wert, auch nicht der Zufallszustand des Spiels. Öffnen und Schließen bringt kein anderes Angebot.
    static (string Name, Func<Valley, object?> Ask)[] Views(Valley v)
    {
        int stand = Stand(v), market = v.Market.Id, household = Household(v);
        var talk = Talk(v);
        return [
            ("Warenkorb", x => x.QuoteBasket([new("carrot", 3), new("compost", 1), new("lamp", 1)])),
            ("Kassenbeleg", x => x.TillQuote()),
            ("Vorbestellung", x => x.QuotePreorder("carrot", 30)),
            ("Abholbereite Vorbestellung", x => x.QuoteReady()),
            ("Dorfmarkt", x => x.Offer(market, "carrot", 1, 5)),
            ("Hofstand", x => x.Offer(stand, "apple", 1, 5)),
            ("Kundengebote", x => x.CompareStand(stand, "apple", 1, 3, false, 0)),
            ("Eigener Stückpreis", x => x.StandOffer(stand, "apple", 1, 3, false, 1.5m)),
            ("Persönliches Gebot", x => x.PersonalOffer(stand, "apple", 1, 3, false, 1.5m, household)),
            ("Dorfrunde", x => x.PlanFreight(new(0, Valley.Village, 6))),
            ("Verkaufsvergleich", x => x.CompareSales(new(0, Valley.Village, 6))),
            ("Haustürpreise", x => x.DoorShares("apple", 1)),
            ("Liefervertrag", x => x.DealQuote("carrot")),
            ("Aufschlüsselung Auftrag", x => x.RewardParts("carrot", 3, 1, "inn", 0)),
            ("Aufschlüsselung Vertrag", x => x.DealQuoteParts("carrot")),
            ("Aufschlüsselung Hofstand", x => x.StandBidParts(stand, "apple", 1, 3, household)),
            ("Aufschlüsselung Dorfrunde", x => x.DoorRoundParts(household, "apple", 3, 0)),
            ("Kreditplan", x => x.FinancePlan(CreditAction.Borrow, 20, 4)),
            ("Wasserlieferung", x => x.WaterOffer(100)),
            ("Vlies", x => x.FleeceOffer(2)),
            ("Drainage", x => x.DrainOffer(2)),
            ("Hagelnetz", x => x.HailNetOffer(2)),
            ("Rückkauf", x => x.Buyback(stand)),
            ("Verhandlung", x => x.Brain.Prepare(talk) is { } t ? new { t.Available, t.State.Block, t.State.Native, t.State.Options } : null),
        ];
    }
    static void Previewed(Probe p, Valley v, string where, IEnumerable<(string Name, Func<Valley, object?> Ask)> views)
    {
        foreach (var (name, ask) in views)
        {
            string before = State(v), first = "";
            for (int i = 0; i < 3; i++)
            {
                string answer;
                try { answer = Json(ask(v)); }
                catch (Exception e) when (e is not OutOfMemoryException) { p.Note("P0 Vorschau stürzt ab", $"{where} · {name}: {e.GetType().Name} {e.Message}"); break; }
                Looks++;
                if (i == 0) first = answer;
                else if (answer != first) { p.Note("P1 Vorschau liefert wechselnde Angebote", $"{where} · {name}"); break; }
            }
            string after = State(v);
            if (after != before) p.Note("P0 Vorschau verändert den Spielstand", $"{where} · {name} · {LogicAudit.Diff(before, after)}");
        }
    }
    static List<string> PreviewCases()
    {
        var notes = new List<string>();
        var v = Farm();
        int stand = Stand(v), calls = 0;
        Probe Run((string, Func<Valley, object?>) view) { var p = new Probe(); Previewed(p, v, "Gegenprobe", [view]); return p; }
        if (Run(("Hofstand", x => x.Offer(stand, "apple", 1, 3))).Notes is { Count: > 0 } calm)
            notes.Add("P0 Vorschauprüfung meldet eine stille Vorschau · " + string.Join(" · ", calm));
        if (!Run(("Buchende Vorschau", x => { x.F.Money -= .01m; return 0; })).Finds("P0 Vorschau verändert"))
            notes.Add("P0 Vorschauprüfung übersieht eine Buchung");
        if (!Run(("Würfelnde Vorschau", x => { x.F.Rng++; return 0; })).Finds("P0 Vorschau verändert"))
            notes.Add("P0 Vorschauprüfung übersieht einen Zufallswurf");
        if (!Run(("Wechselnde Vorschau", _ => ++calls)).Finds("P1 Vorschau liefert wechselnde"))
            notes.Add("P0 Vorschauprüfung übersieht wechselnde Angebote");
        return notes;
    }

    // ---------------------------------------------------------------------------------------------------------------
    // Vorgang 2 · Speichern und Laden vor einer Verhandlung. Dieselbe Entscheidung auf zwei geladenen Kopien desselben
    // Spielstands führt zum selben Ergebnis, zum selben Spielstand und nach der Übergabe zum selben Hof. Dazwischen spielt
    // eine dritte Kopie den Vorgang ganz durch, damit nichts außerhalb des Spielstands vom einen Laden zum nächsten mitläuft.
    static (string Name, Func<Valley, Result> Act)[] Decisions(Valley v)
    {
        int stand = Stand(v), market = v.Market.Id;
        var talk = Talk(v);
        return [
            ("Dorfmarkt", x => Ship(x, x.Offer(market, "carrot", 1, 5))),
            ("Hofstand", x => Ship(x, x.Offer(stand, "apple", 1, 5))),
            ("Kundengebot", x => Ship(x, x.CompareStand(stand, "apple", 1, 3, false, 0).Deals.Values.OrderBy(d => d.Buyer).FirstOrDefault())),
            ("Verhandlung", x => x.Brain.Prepare(talk) is { Available: true } t && x.Brain.Counter(t, t.Pick!.Unit + .25m) is { Available: true } c ?
                x.Brain.Commit(c, c.Selected) : Result.No("Kein Gespräch.")),
            ("Dorfrunde", x => x.Send(x.PlanFreight(new(0, Valley.Village, 6)))),
            ("Verkaufsweg", x => x.CompareSales(new(0, Valley.Village, 6)) is { Options.Count: > 0 } s ? x.TakeSale(s.Options[0]) : Result.No("Kein Weg.")),
            ("Fachmarkt", x => x.Checkout(x.QuoteBasket([new("carrot", 3), new("lamp", 1)]))),
            ("Liefervertrag", x => x.SignDeal(x.DealQuote("carrot"))),
            ("Rückkauf", x => x.SellParts(x.Buyback(stand))),
            ("Wasserlieferung", x => x.ConfirmWaterDelivery(x.WaterOffer(100))),
        ];
    }
    static void Reloaded(Probe p, Valley v, string where, IEnumerable<(string Name, Func<Valley, Result> Act)> decisions)
    {
        var save = Save(v);
        foreach (var (name, act) in decisions)
        {
            var other = Load(save);
            act(other); Drain(other);
            Valley a = Load(save), b = Load(save);
            Result ra = act(a), rb = act(b);
            Decided++;
            Say($"{where} · Laden · {name} · {(ra.Ok ? "ausgeführt" : "abgelehnt")} · {ra.Message}");
            if (ra != rb) { p.Note("P0 Neuladen ändert die Entscheidung", $"{where} · {name} · „{ra.Message}“ ≠ „{rb.Message}“"); continue; }
            string sa = State(a), sb = State(b);
            if (sa != sb) { p.Note("P0 Neuladen ändert den Spielstand", $"{where} · {name} · {LogicAudit.Diff(sa, sb)}"); continue; }
            Drain(a); Drain(b);
            sa = State(a); sb = State(b);
            if (sa != sb) p.Note("P0 Neuladen ändert die Übergabe", $"{where} · {name} · {LogicAudit.Diff(sa, sb)}");
            if (Consistent(a) is { Length: > 0 } broken) p.Note("P0 Ware nach der Entscheidung ohne eindeutige Charge", $"{where} · {name} · {broken}");
        }
    }
    static List<string> ReloadCases()
    {
        var notes = new List<string>();
        var v = Farm();
        int flips = 0, stand = Stand(v);
        Probe Run((string, Func<Valley, Result>) act) { var p = new Probe(); Reloaded(p, v, "Gegenprobe", [act]); return p; }
        if (Run(("Hofstand", x => Ship(x, x.Offer(stand, "apple", 1, 3)))).Notes is { Count: > 0 } calm)
            notes.Add("P0 Ladeprüfung meldet eine feste Entscheidung · " + string.Join(" · ", calm));
        if (!Run(("Würfelnde Entscheidung", _ => ++flips % 2 == 0 ? Result.Yes("Zusage.") : Result.No("Absage."))).Finds("P0 Neuladen ändert die Entscheidung"))
            notes.Add("P0 Ladeprüfung übersieht eine Entscheidung außerhalb des Spielstands");
        if (!Run(("Zählende Entscheidung", x => { x.F.Money += ++flips; return Result.Yes("Zusage."); })).Finds("P0 Neuladen ändert den Spielstand"))
            notes.Add("P0 Ladeprüfung übersieht einen Betrag außerhalb des Spielstands");
        return notes;
    }

    // ---------------------------------------------------------------------------------------------------------------
    // Vorgang 2 im Gespräch · Die Verhandlung am Hofstand über alle drei Runden mit vier Gegenvorschlägen je Runde:
    // Kein Angebot liegt über der Zahlungsbereitschaft des Haushalts oder unter dem Angebot der Vorrunde, jeder Betrag ist
    // Stückpreis mal Menge, dieselbe Anfrage auf einem geladenen Stand bringt dieselben Angebote, und die Zusage bucht
    // genau den vereinbarten Betrag.
    internal static IEnumerable<string> Bounds(IReadOnlyList<OptionNote> options, decimal limit, decimal previous, int count)
    {
        foreach (var o in options)
        {
            if (o.Unit > limit) yield return $"{o.Id} {o.Unit} € über der Zahlungsbereitschaft {limit} €";
            if (o.Unit < previous) yield return $"{o.Id} {o.Unit} € unter der Vorrunde {previous} €";
            if (o.Total != o.Unit * count) yield return $"{o.Id} {o.Total} € statt {count} × {o.Unit} €";
        }
    }
    static void Haggled(Probe p, Valley v, string where)
    {
        int stand = Stand(v);
        var save = Save(v);
        foreach (var bid in v.Bids(stand, "apple", 1, 3, 0).Where(b => b.Accepts))
        {
            decimal limit = bid.Limit, best = 0;
            Intention? deepest = null;
            void Walk(Intention ask)
            {
                var t = v.Brain.Prepare(ask);
                if (t is not { Available: true }) return;
                Talks++;
                foreach (var problem in Bounds(t.State.Options, limit, ask.Previous, ask.Count))
                    p.Note("P0 Gegenangebot außerhalb der Grenzen", $"{where} · Haushalt {bid.Person} Runde {ask.Round} · {problem}");
                var again = Load(save).Brain.Prepare(ask);
                if (again == null || Json(again.State.Options) != Json(t.State.Options))
                    p.Note("P0 Neuladen ändert das Gegenangebot", $"{where} · Haushalt {bid.Person} Runde {ask.Round} · Wunsch {ask.Ask} €");
                if (t.Pick!.Unit > best) { best = t.Pick.Unit; deepest = ask; }
                if (ask.Round == 2) return;
                foreach (decimal unit in new[] { t.Pick.Unit + .01m, limit, limit + 1, 2 * limit })
                    Walk(ask with { Round = ask.Round + 1, Previous = t.Pick.Unit, Ask = unit });
            }
            Walk(new(NeighbourBid.Key, bid.Person, stand, "apple", 1, 3, 199m));
            if (deepest == null) { p.Note("P2 Verhandlung nicht ausführbar", $"{where} · Haushalt {bid.Person}"); continue; }
            // Die beste erreichbare Zusage auf einem geladenen Stand: genau der vereinbarte Betrag, einmal gebucht.
            var x = Load(save);
            decimal cash = x.F.Money, wallet = x.S.People[bid.Person].Wallet;
            var deal = x.Brain.Prepare(deepest)!;
            var r = x.Brain.Commit(deal, deal.Selected);
            Drain(x);
            Say($"{where} · Verhandlung · Haushalt {bid.Person} · Zahlungsbereitschaft {limit} € je Stück · beste Zusage {deal.Pick?.Unit} € in Runde {deepest.Round} · {r.Message}");
            if (!r.Ok) p.Note("P2 Zusage der Verhandlung abgelehnt", $"{where} · Haushalt {bid.Person} · {r.Message}");
            else if (x.F.Money - cash != deal.Pick!.Total || wallet - x.S.People[bid.Person].Wallet != deal.Pick.Total || deal.Pick.Total > limit * 3)
                p.Note("P0 Zusage bucht einen anderen Betrag", $"{where} · Haushalt {bid.Person} · vereinbart {deal.Pick!.Total} €, Kasse {x.F.Money - cash} €, Haushalt {wallet - x.S.People[bid.Person].Wallet} €, Grenze {limit * 3} €");
        }
    }
    static List<string> HaggleCases()
    {
        var notes = new List<string>();
        OptionNote Fair = new("middle", "Gegenangebot", 1.20m, 3.60m), Greedy = new("limit", "Gegenangebot", 1.51m, 4.53m),
            Cheap = new("careful", "Gegenangebot", 1.09m, 3.27m), Wrong = new("middle", "Gegenangebot", 1.20m, 3.70m);
        if (Bounds([Fair], 1.50m, 1.10m, 3).Any()) notes.Add("P0 Verhandlungsprüfung meldet ein Angebot innerhalb der Grenzen");
        if (!Bounds([Fair, Greedy], 1.50m, 1.10m, 3).Any()) notes.Add("P0 Verhandlungsprüfung übersieht ein Angebot über der Zahlungsbereitschaft");
        if (!Bounds([Cheap], 1.50m, 1.10m, 3).Any()) notes.Add("P0 Verhandlungsprüfung übersieht ein Angebot unter der Vorrunde");
        if (!Bounds([Wrong], 1.50m, 1.10m, 3).Any()) notes.Add("P0 Verhandlungsprüfung übersieht einen falschen Gesamtbetrag");
        return notes;
    }

    // ---------------------------------------------------------------------------------------------------------------
    // Vorgang 4 · Aufteilen einer Lieferung. Dieselbe Ware im Ganzen, in zwei und in drei Teilen nacheinander verkauft,
    // am Dorfmarkt, am Hofstand und an der Haustür eines Haushalts. Die Teile bringen zusammen nie mehr als das Ganze, bis
    // auf einen Cent Rundung je zusätzlichem Verkauf, wo ein Aufschlag auf den ganzen Verkauf gerundet wird.
    internal static string Gain(decimal whole, decimal parts, int extra, decimal cents) =>
        parts - whole > cents * extra ? $"{parts} € in Teilen gegen {whole} € im Ganzen" : "";
    static void Split(Probe p, Valley v, string where)
    {
        var save = Save(v);
        int stand = Stand(v), market = v.Market.Id;
        decimal Counter(int site, string k, int[] parts)
        {
            var x = Load(save);
            decimal start = x.F.Money;
            foreach (int n in parts)
            {
                var t = x.Offer(site, k, 1, n);
                if (t == null || t.Units != n || !x.Ship(t).Ok) return -1;
                Drain(x);
            }
            return x.F.Money - start;
        }
        foreach (var (name, site, k, cents) in new[] { ("Dorfmarkt", market, "carrot", 0m), ("Hofstand", stand, "apple", .01m) })
        {
            decimal whole = Counter(site, k, [6]);
            foreach (var parts in new[] { new[] { 3, 3 }, [2, 2, 2], [1, 5] })
            {
                decimal split = Counter(site, k, parts);
                Splits++;
                Say($"{where} · Aufteilen · {name} · 6 Stück {whole} € · {string.Join("+", parts)} Stück {split} €");
                if (whole < 0 || split < 0) p.Note("P2 Aufteilen nicht ausführbar", $"{where} · {name} · {string.Join("+", parts)}");
                else if (Gain(whole, split, parts.Length - 1, cents) is { Length: > 0 } gain) p.Note("P0 Aufteilen bringt Mehrerlös", $"{where} · {name} · {string.Join("+", parts)} · {gain}");
            }
        }
        // An der Haustür: ein Haushalt, so viel Stück, wie er heute braucht.
        var first = Load(save);
        int id = first.Buyers.Select(b => b.Id).OrderByDescending(i => first.Demand(i)).ThenBy(i => i).First(), need = Math.Min(6, first.Demand(id));
        decimal Door(int[] parts)
        {
            var x = Load(save);
            decimal start = x.F.Money;
            foreach (int n in parts)
            {
                var plan = x.PlanFreight(new(0, Valley.Village, n, Lot: 0, Mask: 1 << (id - 2)));
                if (!plan.CanStart || plan.Count != n || !x.Send(plan).Ok) return -1;
                Drain(x);
            }
            return x.F.Money - start;
        }
        if (need < 2) { p.Note("P2 Aufteilen an der Haustür nicht ausführbar", $"{where} · Haushalt {id} braucht {need} Stück"); return; }
        decimal door = Door([need]), halves = Door([need / 2, need - need / 2]), ones = Door([.. Enumerable.Repeat(1, need)]);
        Splits += 2;
        Say($"{where} · Aufteilen · Haustür Haushalt {id} · {need} Stück {door} € · zwei Runden {halves} € · {need} Runden {ones} €");
        if (door < 0 || halves < 0 || ones < 0) p.Note("P2 Aufteilen an der Haustür nicht ausführbar", $"{where} · Haushalt {id} · {need} Stück");
        else
        {
            if (Gain(door, halves, 1, 0) is { Length: > 0 } g2) p.Note("P0 Aufteilen bringt Mehrerlös", $"{where} · Haustür · zwei Runden · {g2}");
            if (Gain(door, ones, need - 1, 0) is { Length: > 0 } gn) p.Note("P0 Aufteilen bringt Mehrerlös", $"{where} · Haustür · {need} Runden · {gn}");
        }
    }

    // Vorgang 5 · Mengenrabatte. Für jeden Artikel des Fachmarkts und jede Menge bis zur größten Vorbestellung: Ein Stück
    // mehr kostet nie weniger, und dieselbe Menge in zwei Zeilen kostet nie weniger als in einer, auch mit jedem Nachlass,
    // den ein Beleg tragen kann. Jede Zeile wird für sich auf den Cent gerundet, zwei Zeilen dürfen deshalb einen Cent
    // unter einer liegen. Eine Zeile je Artikel und Beleg, ein zweiter Beleg ist ein zweiter Einkauf.
    internal static IEnumerable<string> Tiers(int most, Func<int, decimal> price)
    {
        for (int n = 1; n < most; n++)
            if (price(n + 1) < price(n)) yield return $"{n + 1} Stück für {price(n + 1)} € unter {n} Stück für {price(n)} €";
        for (int n = 2; n <= most; n++)
            for (int a = 1; a <= n / 2; a++)
                if (price(a) + price(n - a) < price(n) - .01m) yield return $"{a} + {n - a} Stück für {price(a) + price(n - a)} € unter {n} Stück für {price(n)} €";
    }
    static void Bulk(Probe p, Valley v)
    {
        foreach (var (key, item) in Valley.RangeGoods.OrderBy(e => e.Key, StringComparer.Ordinal))
        {
            // Bis zur größten Menge einer Zeile oder Vorbestellung. Ein Preis von 0 € heißt „nicht bestellbar“ (Glasregal voll),
            // der Fachmarkt bucht ihn nie.
            int most = 0;
            while (most < Math.Max(item.Shelf, Valley.PreorderLimit(item)) && v.ListPrice(key, most + 1) > 0) most++;
            foreach (int step in Valley.ReceiptSteps)
            {
                var cache = new Dictionary<int, decimal>();
                decimal Price(int n) => cache.TryGetValue(n, out var c) ? c : cache[n] = Valley.Reduced(v.ListPrice(key, n), step);
                Lines++;
                foreach (var problem in Tiers(most, Price).Take(1))
                    p.Note("P0 Mengenrabatt macht Teilen oder Mehrkauf billiger", $"{item.Name} ({key}) · {step} % Nachlass · {problem}");
            }
        }
    }
    static List<string> SplitCases()
    {
        var notes = new List<string>();
        if (Gain(10m, 10m, 1, 0) != "" || Gain(10m, 10.01m, 1, .01m) != "") notes.Add("P0 Teilungsprüfung meldet einen gleichen Erlös");
        if (Gain(10m, 10.01m, 1, 0) == "" || Gain(10m, 10.03m, 2, .01m) == "") notes.Add("P0 Teilungsprüfung übersieht einen Mehrerlös");
        // Ein ehrlicher Staffelpreis mit Rundung je Zeile bleibt still. Eine Stufe, die zehn Stück billiger macht als neun,
        // und ein Rabatt, der zwei kleine Zeilen um mehr als einen Cent billiger macht als eine große, werden gemeldet.
        if (Tiers(20, n => Euro.Round(n * 4.45m * .85m * (n >= 10 ? .90m : n >= 5 ? .95m : 1m))).Any()) notes.Add("P0 Rabattprüfung meldet eine ehrliche Staffel");
        if (!Tiers(20, n => n * 1.00m * (n >= 10 ? .80m : 1m)).Any()) notes.Add("P0 Rabattprüfung übersieht eine Rabattkante");
        if (!Tiers(4, n => n * 1.00m + (n >= 4 ? .05m : 0)).Any()) notes.Add("P0 Rabattprüfung übersieht einen Aufschlag auf die große Zeile");
        return notes;
    }

    // ---------------------------------------------------------------------------------------------------------------
    // Vorgang 6 · Warenrückgaben, wie es sie im Spiel gibt: ein abgesagter Verkauf am Hofstand, eine abgebrochene
    // Dorfrunde nach der ersten Übergabe und eine gestrichene Vorbestellung. Geld fließt nur für übergebene Ware, genau
    // in der Höhe ihrer Zeilen, und jede zurückgetragene Ware liegt wieder in genau einer Charge.
    internal static string Refund(int gone, decimal paid, IReadOnlyList<(int N, decimal Value)> lines)
    {
        int n = 0; decimal value = 0;
        if (gone == 0 && paid == 0) return "";
        foreach (var line in lines)
        {
            n += line.N; value += line.Value;
            if (n == gone && value == paid) return "";
        }
        return $"{gone} Stück fort und {paid} € gebucht passen zu keinem Stand der Übergaben";
    }
    static void Returned(Probe p, Valley v, string where)
    {
        var save = Save(v);
        int stand = Stand(v);
        {
            var x = Load(save);
            decimal cash = x.F.Money; int units = Units(x);
            if (!Ship(x, x.Offer(stand, "apple", 1, 4)).Ok) p.Note("P2 Rückgabe am Hofstand nicht ausführbar", where);
            else
            {
                x.Advance(.5); x.Cancel(); Drain(x);
                Returns++;
                Say($"{where} · Rückgabe · Hofstand · Kasse {cash} → {x.F.Money} € · {units} → {Units(x)} Stück");
                if (x.F.Money != cash || Units(x) != units) p.Note("P0 Rückgabe vermehrt Geld oder Ware", $"{where} · Hofstand · Kasse {cash} → {x.F.Money} €, {units} → {Units(x)} Stück");
                if (Consistent(x) is { Length: > 0 } broken) p.Note("P0 Rückgabe ohne eindeutige Charge", $"{where} · Hofstand · {broken}");
            }
        }
        {
            var x = Load(save);
            decimal cash = x.F.Money; int units = Units(x);
            var plan = x.PlanFreight(new(0, Valley.Village, 6));
            if (!plan.CanStart || plan.Lines.Select(l => l.Person).Distinct().Count() < 2 || !x.Send(plan).Ok) p.Note("P2 Abbruch der Dorfrunde nicht ausführbar", $"{where} · {plan.Reason}");
            else
            {
                for (int i = 0; i < 30000 && x.Busy && x.F.Money == cash; i++) x.Advance(.1);
                x.Cancel(); Drain(x);
                Returns++;
                Say($"{where} · Rückgabe · Dorfrunde · {units - Units(x)} von {plan.Count} Stück übergeben · {x.F.Money - cash} € von {plan.Value} €");
                if (Refund(units - Units(x), x.F.Money - cash, [.. plan.Lines.Select(l => (l.N, l.Value))]) is { Length: > 0 } wrong)
                    p.Note("P0 Abgebrochene Dorfrunde bucht falsch", $"{where} · {wrong}");
                if (Consistent(x) is { Length: > 0 } broken) p.Note("P0 Rückgabe ohne eindeutige Charge", $"{where} · Dorfrunde · {broken}");
            }
        }
        {
            var x = Load(save);
            decimal cash = x.F.Money;
            var terms = x.QuotePreorder("carrot", 30);
            if (terms.Block != "" || !x.PlacePreorder(terms).Ok || !x.CancelPreorder("carrot").Ok) p.Note("P2 Vorbestellung nicht ausführbar", $"{where} · {terms.Block}");
            else
            {
                Returns++;
                if (x.F.Money != cash || x.Preorders.Count != 0) p.Note("P0 Gestrichene Vorbestellung bucht", $"{where} · Kasse {cash} → {x.F.Money} €");
            }
        }
    }
    static List<string> ReturnCases()
    {
        var notes = new List<string>();
        (int, decimal)[] lines = [(2, 3.10m), (3, 4.20m)];
        if (Refund(0, 0, lines) != "" || Refund(2, 3.10m, lines) != "" || Refund(5, 7.30m, lines) != "") notes.Add("P0 Rückgabeprüfung meldet eine richtige Abrechnung");
        if (Refund(2, 0, lines) == "") notes.Add("P0 Rückgabeprüfung übersieht Ware ohne Geld");
        if (Refund(0, 3.10m, lines) == "") notes.Add("P0 Rückgabeprüfung übersieht Geld ohne Ware");
        if (Refund(5, 7.40m, lines) == "") notes.Add("P0 Rückgabeprüfung übersieht einen zu hohen Betrag");
        return notes;
    }

    // ---------------------------------------------------------------------------------------------------------------
    // Vorgänge 3 und 10 · Gegenseitige Verkäufe und Kauf mit sofortigem Weiterverkauf. Der Hof kauft nichts, was er
    // wieder verkaufen kann: Nachbarhöfe handeln nicht mit ihm, und kein Artikel des Fachmarkts wird zu verkäuflicher Ware.
    // Der einzige Weg zurück ins Dorf ist der Rückkauf von Bauteilen. Er bringt weniger, als die Teile kosten, auch wenn sie
    // an einem Angebotstag mit dem größten möglichen Nachlass gekauft sind.
    static void Resold(Probe p, Valley v, string where)
    {
        foreach (var (kind, plan) in Valley.Library.Construction.Plans.OrderBy(e => e.Key, StringComparer.Ordinal))
        {
            Bought++;
            decimal recovery = Valley.RecoveryPrice(kind, Spec.All[kind].Price);
            int pieces = plan.Counts.Values.Sum();
            Say($"Rückkaufschutz · {kind} · Material {plan.UnitPrice} € in {pieces} Stück, am Angebotstag mindestens {Valley.CheapestParts(plan.UnitPrice, pieces)} €, Rückkauf {recovery} €");
            if (Valley.SalvageGain(kind, plan.UnitPrice, pieces))
                p.Note("P0 Rückkauf bringt mehr als die Bauteile kosten", $"{kind} · Material {plan.UnitPrice} €, am Angebotstag {Valley.CheapestParts(plan.UnitPrice, pieces)} €, Rückkauf {recovery} €");
        }
        decimal kit = v.ListPrice("lamp", 1), lamp = Valley.RecoveryPrice("lamp", Spec.All["lamp"].Price);
        Bought++;
        if (Valley.CheapestParts(kit, 1) <= lamp) p.Note("P0 Rückkauf bringt mehr als der Bausatz kostet", $"lamp · Bausatz {kit} €, am Angebotstag {Valley.CheapestParts(kit, 1)} €, Rückkauf {lamp} €");
        foreach (var kind in Spec.Buildable.Where(k => Valley.Recoverable(new Site(0, k, default, 0, 0))))
            for (int modules = 1; modules <= 3; modules++)
            {
                // Ein Bau aus eigenem Material und die übrigen Module schlüsselfertig, so günstig, wie der Hof bauen kann.
                decimal turnkey = Spec.All[kind].Price, cheapest = Math.Min(turnkey, Valley.Library.Construction.Plans.TryGetValue(kind, out var own) ? Valley.CheapestParts(own.UnitPrice, own.Counts.Values.Sum()) : turnkey);
                if (kind == "lamp") cheapest = Math.Min(cheapest, Valley.CheapestParts(kit, 1));
                if (modules > 1 && kind != "shed") break;
                Bought++;
                if (cheapest + (modules - 1) * turnkey <= Valley.RecoveryPrice(kind, turnkey * modules))
                    p.Note("P0 Rückkauf bringt mehr als der Bau kostet", $"{kind} mit {modules} Modulen");
            }
        // Ein Einkauf mit je einem Artikel jeder Abteilung, bezahlt und abgeholt: Die verkäufliche Ware bleibt, wie sie war,
        // und die Kasse sinkt genau um den Beleg.
        var x = Load(Save(v));
        var lines = Valley.RangeGoods.Values.GroupBy(i => i.Kind).Select(g => g.OrderBy(i => i.Key, StringComparer.Ordinal)
                .FirstOrDefault(i => x.OnDisplay(i.Key) > 0 && x.QuoteBasket([new(i.Key, 1)]).Block == ""))
            .Where(i => i != null).Select(i => new BasketLine(i!.Key, 1)).ToList();
        string goods = Json(x.S.Lots.Select(l => (l.K, l.Q, l.N)).Order().ToArray());
        decimal cash = x.F.Money;
        var quote = x.QuoteBasket(lines);
        var paid = x.Checkout(quote);
        if (!paid.Ok) { p.Note("P2 Einkauf aller Abteilungen nicht ausführbar", $"{where} · {paid.Message}"); return; }
        var fetched = x.CollectGoods();
        Drain(x);
        for (int i = 0; i < 6 && x.PendingPurchase != null; i++) { x.CollectGoods(); Drain(x); }
        Bought += lines.Count;
        Say($"{where} · Einkauf · {string.Join(", ", lines.Select(l => l.Key))} · {quote.Cost} € · {fetched.Message}");
        if (x.F.Money != cash - quote.Cost) p.Note("P0 Einkauf nicht genau einmal gebucht", $"{where} · {cash} − {quote.Cost} ≠ {x.F.Money} €");
        if (x.PendingPurchase != null) p.Note("P2 Einkauf nicht vollständig abgeholt", $"{where} · {fetched.Message}");
        if (Json(x.S.Lots.Select(l => (l.K, l.Q, l.N)).Order().ToArray()) != goods)
            p.Note("P0 Fachmarktartikel wird zu verkäuflicher Ware", $"{where} · {string.Join(", ", lines.Select(l => l.Key))}");
    }
    static List<string> ResaleCases()
    {
        var notes = new List<string>();
        decimal pump = Valley.RecoveryPrice("pump", Spec.All["pump"].Price);
        if (Valley.SalvageGain("pump", pump * 2, 12)) notes.Add("P0 Rückkaufschutz meldet teures Material");
        // Material knapp über dem Rückkaufpreis: zum Listenpreis kein Gewinn, am Angebotstag schon.
        if (!Valley.SalvageGain("pump", pump + 1, 1)) notes.Add("P0 Rückkaufschutz übersieht den Nachlass am Angebotstag");
        // Gerade so teuer, dass der Nachlass allein nicht reicht, aber mit einem halben Cent Rundung je Stück schon.
        decimal edge = (pump + .05m) * 100 / (100 - Valley.MaxReductionFor(SupplyKind.Bauteile));
        if (Valley.SalvageGain("pump", edge, 1)) notes.Add("P0 Rückkaufschutz meldet Material über dem Rückkauf");
        if (!Valley.SalvageGain("pump", edge, 10)) notes.Add("P0 Rückkaufschutz übersieht die Rundung je Stück");
        if (Profit(100m, 99.99m) != "") notes.Add("P0 Rückverkaufsprobe meldet einen Verlust");
        if (Profit(100m, 100m) == "" || Profit(100m, 100.01m) == "") notes.Add("P0 Rückverkaufsprobe übersieht einen Weg ohne Kosten");
        return notes;
    }

    // Kauf und sofortiger Weiterverkauf, wirklich gespielt: das Material jedes Baus mit Bauanleitung kaufen, abholen,
    // selbst montieren und den fertigen Bau ans Dorf verkaufen, dazu einen Leuchtenbausatz kaufen, die Leuchte aufstellen
    // und verkaufen. Läuft auf dem Hof am Angebotstag mit dem größten Nachlass auf Bauteile, denn günstiger kauft
    // kein Hof ein. Jeder Weg muss Geld kosten.
    internal static string Profit(decimal start, decimal end) => end < start ? "" : $"vorher {start} €, nachher {end} €";
    // Der nächste freie Platz für einen Bau, von innen nach außen gesucht wie von Hand.
    static bool Spot(Func<Cell, Result> place)
    {
        var cells = from x in Enumerable.Range(-9, 19) from z in Enumerable.Range(1, 12) orderby Math.Abs(x) + z, x, z select new Cell(x, z);
        foreach (var cell in cells)
            if (place(cell).Ok) return true;
        return false;
    }
    static void Fetch(Valley x)
    {
        x.CollectGoods(repeat: false);
        Drain(x);
        for (int i = 0; i < 6 && x.PendingPurchase != null; i++) { x.CollectGoods(); Drain(x); }
    }
    static void Salvaged(Probe p, Valley v, string where)
    {
        foreach (var kind in Valley.Library.Construction.Plans.Keys.Order(StringComparer.Ordinal).Append("lamp"))
        {
            var x = Load(Save(v));
            decimal start = x.F.Money;
            int id;
            string bought;
            if (kind == "lamp")
            {
                var kit = x.QuoteBasket([new("lamp", 1)]);
                if (kit.Block != "" || !x.Checkout(kit).Ok) { p.Note("P2 Leuchtenbausatz nicht kaufbar", $"{where} · {kit.Block}"); continue; }
                Fetch(x);
                if (x.InStore("lamp") < 1 || !Spot(c => x.Build("lamp", c))) { p.Note("P2 Leuchte aus dem Bausatz nicht aufstellbar", where); continue; }
                id = x.S.Sites.Where(s => s.Kind == "lamp" && s.Owner == 0).Max(s => s.Id);
                bought = $"Bausatz {kit.Cost} €";
            }
            else
            {
                if (!Spot(c => x.Stake(new Site(0, kind, c, 0, 0)))) { p.Note("P2 Kein Bauplatz für den Eigenbau", $"{where} · {kind}"); continue; }
                id = x.S.Sites.Single(s => s.Kind == "yard").Id;
                var parts = x.QuoteForSite(id, x.ShoppingFor(id));
                if (parts.Block != "" || !x.Checkout(parts).Ok) { p.Note("P2 Material nicht kaufbar", $"{where} · {kind} · {parts.Block}"); continue; }
                Fetch(x);
                x.Assemble(id);
                Drain(x);
                if (x.By(id)?.Kind != kind) { p.Note("P2 Eigenbau nicht fertig montiert", $"{where} · {kind} · {x.ConstructionPlan(x.By(id)!).Block}"); continue; }
                bought = $"Material {parts.Cost} €";
            }
            var offer = x.Buyback(id);
            var sold = x.SellParts(offer);
            Bought++;
            Say($"{where} · Kauf und Rückverkauf · {kind} · {bought} · {(sold.Ok ? $"Rückkauf {offer.Price} €" : sold.Message)} · Saldo {x.F.Money - start} €");
            if (!sold.Ok) p.Note("P2 Rückkauf des Eigenbaus nicht ausführbar", $"{where} · {kind} · {sold.Message}");
            else if (Profit(start, x.F.Money) is { Length: > 0 } gain) p.Note("P0 Kauf und Rückverkauf bringt Gewinn", $"{where} · {kind} · {gain}");
        }
    }

    // ---------------------------------------------------------------------------------------------------------------
    // Vorgang 8 · Tageswechsel während einer Transaktion. Ein Angebot von 23:55 Uhr wird nach Mitternacht abgelehnt oder gilt
    // unverändert, und ein Verkauf, der über Mitternacht läuft, bringt genau den zugesagten Betrag. Der Verkaufsvergleich
    // fehlt hier mit Absicht: Seine Wege enden vor Mitternacht, und eine Auswahl gilt nur in der Minute, in der sie entstand.
    static (string Name, Func<Valley, object?> Quote, Func<Valley, object?, Result> Confirm)[] Deals(Valley v)
    {
        int stand = Stand(v);
        var talk = Talk(v);
        return [
            ("Fachmarkt", x => x.QuoteBasket([new("carrot", 3), new("lamp", 1)]), (x, q) => x.Checkout((SupplyOffer)q!)),
            ("Hofstand", x => x.Offer(stand, "apple", 1, 3), (x, q) => Ship(x, q as Trade)),
            ("Dorfrunde", x => x.PlanFreight(new(0, Valley.Village, 6)), (x, q) => x.Send((Manifest)q!)),
            ("Liefervertrag", x => x.DealQuote("carrot"), (x, q) => x.SignDeal((DealTerms)q!)),
            ("Rückkauf", x => x.Buyback(stand), (x, q) => x.SellParts((SalvageOffer)q!)),
            ("Wasserlieferung", x => x.WaterOffer(100), (x, q) => x.ConfirmWaterDelivery((WaterDelivery)q!)),
            ("Kredit", x => x.FinancePlan(CreditAction.Borrow, 20, 4), (x, q) => x.AcceptFinance((CreditPlan)q!)),
            ("Vorbestellung", x => x.QuotePreorder("carrot", 30), (x, q) => x.PlacePreorder((PreorderTerms)q!)),
            ("Verhandlung", x => x.Brain.Prepare(talk), (x, q) => q is BloomTicket t ? x.Brain.Commit(t, t.Selected) : Result.No("Kein Gespräch.")),
        ];
    }
    static string Seen(object? quote) => quote is BloomTicket t ? Json(new { t.Available, t.State.Options }) : Json(quote);
    static void Overnight(Probe p, Valley v, string where, IEnumerable<(string Name, Func<Valley, object?> Quote, Func<Valley, object?, Result> Confirm)> pairs)
    {
        var late = Load(Save(v));
        int day = late.F.Day;
        for (int i = 0; i < 200 && late.F.Day == day && late.F.Minutes < 1405; i++) late.Advance(30);
        if (late.F.Day == day && late.F.Minutes < 1435) late.Advance(1435 - late.F.Minutes);
        var save = Save(late);
        foreach (var (name, quote, confirm) in pairs)
        {
            var x = Load(save);
            var stale = quote(x);
            for (int i = 0; i < 400 && (x.F.Day == day || x.F.Minutes < 5); i++) x.Advance(1);
            string fresh = Seen(quote(x));
            decimal cash = x.F.Money;
            var r = confirm(x, stale);
            Pairs++;
            Say($"{where} · Mitternacht · {name} · {(r.Ok ? "angenommen" : "abgelehnt")} · {r.Message}");
            if (r.Ok && fresh != Seen(stale)) p.Note("P0 Angebot vom Vortag angenommen", $"{where} · {name} · „{r.Message}“");
            else if (!r.Ok && x.F.Money != cash) p.Note("P1 Abgelehntes Angebot vom Vortag bucht", $"{where} · {name}");
        }
        // Ein Verkauf am Hofstand kurz vor Mitternacht: Die Übergabe nach Mitternacht bucht genau die Zusage.
        var y = Load(save);
        var trade = y.Offer(Stand(y), "apple", 1, 3);
        decimal before = y.F.Money;
        if (trade == null || !y.Ship(trade).Ok) { p.Note("P2 Verkauf über Mitternacht nicht ausführbar", where); return; }
        Drain(y);
        Pairs++;
        if (y.F.Day == day) p.Note("P2 Verkauf über Mitternacht endet vor Mitternacht", where);
        else if (y.F.Money - before != trade.Price) p.Note("P0 Zusage über Mitternacht verändert", $"{where} · zugesagt {trade.Price} €, gebucht {y.F.Money - before} €");
    }
    static List<string> OvernightCases()
    {
        var notes = new List<string>();
        var v = Farm();
        Probe Run((string, Func<Valley, object?>, Func<Valley, object?, Result>) pair) { var p = new Probe(); Overnight(p, v, "Gegenprobe", [pair]); return p; }
        var calm = Run(("Fester Preis", _ => 5m, (_, _) => Result.Yes("Gebucht.")));
        if (calm.Notes.Count > 0) notes.Add("P0 Mitternachtsprüfung meldet ein unverändertes Angebot · " + string.Join(" · ", calm.Notes));
        if (!Run(("Tagespreis", x => 5m + x.F.Day, (_, _) => Result.Yes("Gebucht."))).Finds("P0 Angebot vom Vortag angenommen"))
            notes.Add("P0 Mitternachtsprüfung übersieht ein angenommenes Angebot vom Vortag");
        if (!Run(("Halbe Ablehnung", x => 5m + x.F.Day, (x, _) => { x.F.Money -= 1; return Result.No("Abgelehnt."); })).Finds("P1 Abgelehntes Angebot vom Vortag bucht"))
            notes.Add("P0 Mitternachtsprüfung übersieht eine Buchung trotz Ablehnung");
        return notes;
    }

    // ---------------------------------------------------------------------------------------------------------------
    // Vorgänge 7 und 9 · Marktwechsel und KI-Entscheidungen bei bereits reservierter Ware. Zwei Arten der Reservierung:
    // die Prüfsperre einer Charge, die auf einem ruhenden Hof liegt, und ein laufender Verkauf am Hofstand. Solange sie
    // gilt, bieten weder Dorfmarkt, Hofstand, Dorfrunde, Verkaufsvergleich, Tourenplanung noch die Verhandlung die Ware an,
    // und ein vorher geprüftes Gespräch wird abgelehnt. Danach ist die Ware wieder frei und wird an einem anderen Markt
    // genau einmal verkauft.
    static IEnumerable<string> Offered(Valley x, string k)
    {
        int stand = Stand(x);
        if (x.Offer(x.Market.Id, k, 1, 1) != null) yield return "Dorfmarkt";
        if (x.Offer(stand, k, 1, 1) != null) yield return "Hofstand";
        if (x.PlanFreight(new(0, Valley.Village, 6)).Lines.Any(l => x.FindLot(l.Lot)?.K == k)) yield return "Dorfrunde";
        if (x.CompareSales(new(0, Valley.Village, 6)).Options.Any(o => o.Stock.Any(id => x.FindLot(id)?.K == k))) yield return "Verkaufsvergleich";
        if (x.Brain.Prepare(new(DispatchPlanner.Key, 0)) is { Available: true } tour && tour.State.Options.Any(o => o.Label.Contains(Valley.Content.Goods[k].Name, StringComparison.Ordinal)))
            yield return "Tourenplanung";
        foreach (var b in x.Buyers)
            if (x.Brain.Prepare(new(NeighbourBid.Key, b.Id, stand, k, 1, 1, 199m)) is { Available: true }) { yield return "Verhandlung"; break; }
    }
    // Verkauft die freie Ware einer Sorte am Dorfmarkt und prüft, dass sie genau einmal gebucht wird.
    static void SellOnce(Probe p, Valley x, string where, string k, int units, string how)
    {
        var offer = x.Offer(x.Market.Id, k, 1, units);
        decimal start = x.F.Money;
        if (x.AvailableStock(k, 1) != units || offer == null || offer.Units != units || !x.Ship(offer).Ok)
        { p.Note("P1 Ware nach der Reservierung nicht wieder frei", $"{where} · {how} · {x.AvailableStock(k, 1)} von {units} Stück"); return; }
        Drain(x);
        if (x.F.Money - start != offer.Price || x.AvailableStock(k, 1) != 0 || Consistent(x) is { Length: > 0 })
            p.Note("P0 Marktwechsel bucht falsch", $"{where} · {how} · zugesagt {offer.Price} €, gebucht {x.F.Money - start} €");
    }
    static void Reserved(Probe p, Valley v, string where, bool lose = false)
    {
        var x = Load(Save(v));
        int apples = x.AvailableStock("apple", 1);
        var early = x.Brain.Prepare(Talk(x, 1));
        if (early is not { Available: true }) { p.Note("P2 Verhandlung vor der Reservierung nicht ausführbar", where); return; }
        foreach (var lot in x.S.Lots.Where(l => l.K == "apple" && l.Q == 1).ToArray())
            if (!x.CommitReview(x.PlanReview(lot.Id, lot.N)).Ok) { p.Note("P2 Prüfsperre nicht ausführbar", $"{where} · Charge {lot.Id}"); return; }
        // Gegenprobe: eine Sperre, die der Hof verliert, während sie für den Spieler noch gilt.
        if (lose) for (int i = 0; i < x.S.Lots.Count; i++) if (x.S.Lots[i].K == "apple") x.S.Lots[i] = x.S.Lots[i] with { HeldSince = 0 };
        Holds++;
        Say($"{where} · Reservierung · Prüfsperre auf {x.S.Lots.Where(l => l.K == "apple" && l.HeldSince > 0).Sum(l => l.N)} Äpfeln · angeboten: {string.Join(", ", Offered(x, "apple").DefaultIfEmpty("nirgends"))}");
        foreach (var path in Offered(x, "apple")) p.Note("P0 Reservierte Ware erneut angeboten", $"{where} · Prüfsperre · {path}");
        if (x.Brain.Commit(early, early.Selected).Ok) p.Note("P0 Reservierte Ware erneut angeboten", $"{where} · Prüfsperre · Zusage aus einem älteren Gespräch");
        if (lose) return;
        foreach (var lot in x.S.Lots.Where(l => l.K == "apple" && l.HeldSince > 0).ToArray())
            if (!x.CommitReview(x.PlanReview(lot.Id, lot.N)).Ok) { p.Note("P2 Freigabe nach Prüfsperre nicht ausführbar", $"{where} · Charge {lot.Id}"); return; }
        var free = Load(Save(x));
        SellOnce(p, free, where, "apple", Math.Min(apples, free.TransportLimit(false)), "nach Prüfsperre");
        // Ein laufender Verkauf am Hofstand: Die Ware ist unterwegs und nirgends sonst zu haben.
        var trade = x.Offer(Stand(x), "apple", 1, apples);
        decimal cash = x.F.Money;
        early = x.Brain.Prepare(Talk(x, 1));
        if (trade == null || trade.Units != apples || !x.Ship(trade).Ok) { p.Note("P2 Reservierung durch Verkauf nicht ausführbar", $"{where} · {apples} Äpfel"); return; }
        Holds++;
        foreach (var path in Offered(x, "apple")) p.Note("P0 Reservierte Ware erneut angeboten", $"{where} · Verkauf unterwegs · {path}");
        if (early is { Available: true } && x.Brain.Commit(early, early.Selected).Ok) p.Note("P0 Reservierte Ware erneut angeboten", $"{where} · Verkauf unterwegs · Zusage aus einem älteren Gespräch");
        // Absage auf dem Weg, dann Marktwechsel: Die Ware geht an den Dorfmarkt und wird genau einmal gebucht.
        var back = Load(Save(x));
        back.Advance(.5); back.Cancel(); Drain(back);
        SellOnce(p, back, where, "apple", apples, "nach Absage am Hofstand");
        Drain(x);
        if (x.F.Money - cash != trade.Price || x.AvailableStock("apple", 1) != 0 || Consistent(x) is { Length: > 0 })
            p.Note("P0 Reservierter Verkauf bucht falsch", $"{where} · zugesagt {trade.Price} €, gebucht {x.F.Money - cash} €");
    }
    static List<string> ReservedCases()
    {
        var notes = new List<string>();
        var p = new Probe();
        Reserved(p, Farm(apples: 5), "Gegenprobe", lose: true);
        if (!p.Finds("P0 Reservierte Ware erneut angeboten")) notes.Add("P0 Reservierungsprüfung übersieht eine verlorene Sperre · " + string.Join(" · ", p.Notes));
        return notes;
    }

    // ---------------------------------------------------------------------------------------------------------------
    // Für den vollen Kernlauf: alle Proben auf zwei Höfen, dazu alle Gegenproben. Scheitert an jedem Befund P0 bis P2.
    public static void Check(bool verbose = false)
    {
        Looks = Decided = Talks = Splits = Lines = Returns = Pairs = Holds = Bought = 0;
        var p = new Probe();
        var clock = System.Diagnostics.Stopwatch.StartNew();
        void Step(string name, Action probe)
        {
            var start = clock.Elapsed;
            probe();
            if (verbose) Console.WriteLine($"ZEIT {name} · {(clock.Elapsed - start).TotalSeconds:0.0} s · {p.Notes.Count} Befunde");
        }
        var (offerSeed, offerDay) = OfferDay();
        foreach (var (seed, day) in new (uint, int)[] { (263, 1), (11, 1), (offerSeed, offerDay) })
        {
            var v = Farm(seed, day: day);
            string where = day == 1 ? $"Hof {seed}" : $"Hof {seed} am Angebotstag {day}";
            Step(where + " Vorschau", () => Previewed(p, v, where, Views(v)));
            Step(where + " Laden", () => Reloaded(p, v, where, Decisions(v)));
            Step(where + " Verhandlung", () => Haggled(p, v, where));
            Step(where + " Aufteilen", () => Split(p, v, where));
            Step(where + " Rückgabe", () => Returned(p, v, where));
            Step(where + " Weiterverkauf", () => Resold(p, v, where));
            Step(where + " Mitternacht", () => Overnight(p, v, where, Deals(v)));
            Step(where + " Reservierung", () => Reserved(p, Farm(seed, apples: 5, day: day), where));
            if (day > 1) Step(where + " Rückverkauf", () => Salvaged(p, v, where));
        }
        Step("Mengenrabatt", () => Bulk(p, Farm()));
        var findings = p.Notes.Concat(PreviewCases()).Concat(ReloadCases()).Concat(HaggleCases()).Concat(SplitCases())
            .Concat(ReturnCases()).Concat(ResaleCases()).Concat(OvernightCases()).Concat(ReservedCases()).ToList();
        var serious = findings.Where(f => !f.StartsWith("P3", StringComparison.Ordinal)).ToList();
        if (serious.Count > 0) throw new InvalidOperationException("Preisschutz · " + string.Join(" | ", serious));
        Console.WriteLine($"OK PREISSCHUTZ · Szenario I Preismanipulation auf 3 Höfen, einer am letzten Angebotstag für Bauteile · {Looks} Vorschauen ohne Wirkung und ohne wechselndes Angebot · " +
            $"{Decided} Entscheidungen auf zwei geladenen Kopien gleich · {Talks} Verhandlungsstände innerhalb der Zahlungsbereitschaft und nach Laden gleich · " +
            $"{Splits} geteilte Verkäufe ohne Mehrerlös · {Lines} Preisstaffeln ohne Rabattkante · {Returns} Rückgaben ohne Vermehrung · " +
            $"{Bought} Kauf- und Rückkaufwege ohne Gewinn · {Pairs} Angebote über Mitternacht abgelehnt oder unverändert · " +
            $"{Holds} Reservierungen ohne zweites Angebot, Marktwechsel einmal gebucht · Gegenproben lösen jeden Befund aus · {findings.Count} Hinweise P3");
    }

    // Kurzlauf für die Entwicklung: Befunde einzeln statt Abbruch.
    public static void Report()
    {
        Loud = true;
        try { Check(true); }
        catch (InvalidOperationException e) { foreach (var f in e.Message["Preisschutz · ".Length..].Split(" | ")) Console.WriteLine("BEFUND " + f); }
    }
}
