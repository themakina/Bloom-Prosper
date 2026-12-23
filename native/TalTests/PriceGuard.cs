using System.Text.Json;  // ↳ Bindet die JSON-Ausgabe für Zustandsvergleiche ein.
using Bloom;  // ↳ Nutzt Geldbeträge und Ergebnisse des Spielkerns.

namespace Tal;  // ↳ Ordnet die Preisprüfung dem Tal zu.

// BP-115.03 · Szenario I des Master-Auftrags: Preismanipulation. Die zehn Vorgänge des Szenarios, gespielt über die
// gewöhnlichen Befehle des Kerns. Jede Probe vergleicht das Spiel nur mit sich selbst: dieselbe Vorschau mehrmals,
// dieselbe Entscheidung auf zwei geladenen Kopien, eine Lieferung im Ganzen und in Teilen, ein Angebot vor und nach
// Mitternacht. Jede Regel hat eine Gegenprobe, die ihren Befund mit einem absichtlich falschen Vorgang auslöst.
// Befunde der Klassen P0 bis P2 lassen den Kernlauf scheitern, P3 sind Hinweise.
static class PriceGuard  // ↳ Bündelt die zehn Prüfungen des Preisschutzes.
{  // ↳ Beginn von PriceGuard.
    sealed class Probe(bool verbose = false)  // ↳ Sammelt die Befunde eines Durchlaufs.
    {  // ↳ Beginn von Probe.
        public int Looks, Decided, Talks, Splits, Lines, Returns, Pairs, Holds, Bought;  // ↳ Zählt nur diese Probe, damit künstliche Fehlerfälle den Erfolgsbericht nicht erhöhen.
        public void Say(string line) { if (verbose) Console.WriteLine("  " + line); }  // ↳ Gibt im Kurzlauf nur die Fälle der drei echten Prüfhöfe aus.
        public readonly List<string> Notes = [];  // ↳ Bewahrt getrennte Fehlermeldungen auf.
        public void Note(string kind, string detail)  // ↳ Erfasst Schweregrad und Einzelheiten.
        {  // ↳ Beginn von Note.
            string line = kind + " · " + detail;  // ↳ Verbindet Kennung und beobachtete Abweichung.
            if (Notes.Count < 40 && !Notes.Contains(line)) Notes.Add(line);  // ↳ Begrenzt die Ausgabe auf 40 unterschiedliche Befunde.
        }  // ↳ Ende von Note.
        public bool Finds(string kind) => Notes.Any(n => n.StartsWith(kind, StringComparison.Ordinal));  // ↳ Sucht die erwartete Fehlerklasse in den Gegenproben.
    }  // ↳ Ende von Probe.


    // Ein Hof mit 3.000 €, Kreditprofil, Hofstand und freier Ware im Haus: Äpfel und Möhren der Güte 1. Auf Wunsch erst
    // am Morgen eines späteren Tages, die Tage davor vergehen auf dem leeren Hof.
    static Valley Farm(uint seed = 263, int apples = 12, int carrots = 12, int day = 1)  // ↳ Baut den Vergleichshof mit einstellbarem Starttag und Vorrat auf.
    {  // ↳ Beginn von Farm.
        var v = Valley.Create(seed);  // ↳ Erzeugt einen Hof aus dem vorgegebenen Startwert.
        for (int i = 0; i < 400 && v.F.Day < day; i++) v.Advance(1440 / Valley.ClockRate);  // ↳ Spielt bis zum gewünschten Tag in Schritten von je 1440 Spielminuten.
        if (v.F.Day != day) throw new InvalidOperationException($"Preisschutz · Tag {day} nicht erreicht");  // ↳ Bricht bei verfehltem Prüftag ab.
        v.F.Money = 3000;  // ↳ Stellt 3000 Euro für die Kaufproben bereit.
        if (!v.SetMoneyRules(new(CreditRisk.Normal)).Ok) throw new InvalidOperationException("Preisschutz · Kreditprofil");  // ↳ Verlangt die normale Kreditregel.
        if (!v.Build("stand", new(0, 5)).Ok) throw new InvalidOperationException("Preisschutz · kein Platz für den Hofstand");  // ↳ Stellt den Hofstand für Gebote auf.
        if (!v.Build("glass", new(4, -4)).Ok) throw new InvalidOperationException("Preisschutz · kein Platz für das Gewächshaus");  // ↳ Gewächshaus für Fensteröffner und Schattiergewebe (BP-045.06/07).
        Stock(v, "apple", apples);  // ↳ Lagert die gewünschte Apfelmenge ein.
        Stock(v, "carrot", carrots);  // ↳ Lagert die Möhren für die Verkaufsteilung ein.
        v.FlushNotes();  // ↳ Schließt ausstehende Meldungen vor dem Vergleich ab.
        return v;  // ↳ Übergibt den vorbereiteten Hof.
    }  // ↳ Ende von Farm.
    // In Chargen so groß wie eine Ernte eines Beets oder Baums, damit jeder Spielstand gültig bleibt.
    static void Stock(Valley v, string k, int n)  // ↳ Legt gültige Vorratschargen der mittleren Güte an.
    {  // ↳ Beginn von Stock.
        var good = Valley.Content.Goods[k];  // ↳ Liest den möglichen Ertrag der Ware.
        int most = Valley.Content.Crop(k) ? Planting.For(good, 1).Yield + Valley.YieldRoom(k) : Math.Max(1, good.Yield);  // ↳ Begrenzt eine Charge auf die zulässige Erntemenge.
        v.F.House[k][1] += Math.Max(0, n);  // ↳ Erhöht den Hausbestand um die Testmenge.
        for (; n > 0; n -= most) v.S.Lots.Add(new(v.F.Next++, k, 1, Math.Min(most, n), v.F.Day, v.F.Day + Valley.ShelfLife(k) - 1));  // ↳ Vergibt eigene Kennungen und Verfallsdaten für alle Teilchargen.
    }  // ↳ Ende von Stock.
    // Die erste Welt, deren Baustoffhandel den größten Nachlass auf Bauteile gibt, und der letzte Tag dieses Angebots.
    // Ein Hof an diesem Tag kauft Bauteile so günstig, wie es das Spiel zulässt, und seine Mitternachtsprobe läuft
    // über das Ende der Angebotstage.
    static (uint Seed, int Day) OfferDay()  // ↳ Sucht den letzten Tag des höchsten Bauteilrabatts.
    {  // ↳ Beginn von OfferDay.
        int most = Valley.MaxReductionFor(SupplyKind.Bauteile);  // ↳ Ermittelt den größten zulässigen Bauteilnachlass.
        for (uint seed = 1; seed <= 40; seed++)  // ↳ Durchsucht höchstens vierzig Ausgangshöfe.
        {  // ↳ Beginn von Schleife.
            var v = Valley.Create(seed);  // ↳ Erzeugt den nächsten Vergleichshof.
            for (int day = 2; day <= 60; day++)  // ↳ Prüft die Angebotstage bis zum sechzigsten Tag.
                if (v.BargainsOn(day).FirstOrDefault(b => !b.Clearance && b.Covers(SupplyKind.Bauteile) && b.Percent == most) is { } b)  // ↳ Sucht einen regulären Bauteilrabatt in voller Höhe.
                    return (seed, b.Until);  // ↳ Merkt Hof und letzten Gültigkeitstag.
        }  // ↳ Ende von Schleife.
        throw new InvalidOperationException("Preisschutz · keine Welt mit dem größten Nachlass auf Bauteile");  // ↳ Verlangt ein echtes Angebot für die Mitternachtsprobe.
    }  // ↳ Ende von OfferDay.
    static byte[] Save(Valley v) { v.FlushNotes(); return ValleyStore.Encode(v); }  // ↳ Schließt Meldungen ab und speichert den Hof.
    static Valley Load(byte[] save) => ValleyStore.Decode(save);  // ↳ Lädt eine unabhängige Kopie.
    static void Drain(Valley v)  // ↳ Wartet begrenzt auf das Ende der laufenden Handlung.
    {  // ↳ Beginn von Drain.
        for (int i = 0; i < 30000 && v.Busy; i++) v.Advance(.1 / Valley.ClockRate);  // ↳ Spielt bis zu 3000 Spielminuten in Zehntelminuten.
        if (v.Busy) throw new InvalidOperationException("Preisschutz · Handlung nach 3000 Spielminuten noch offen");  // ↳ Verhindert Vergleiche zweier unvollständiger Übergaben.
    }  // ↳ Ende von Drain.
    static string State(Valley v) { v.FlushNotes(); return LogicAudit.Raw(v); }  // ↳ Erfasst nach offenen Meldungen den vollständigen Prüfzustand.
    static int Stand(Valley v) => v.S.Sites.First(x => x.Kind == "stand" && x.Owner == 0).Id;  // ↳ Sucht die Kennung des eigenen Hofstands.
    static int Units(Valley v) => v.S.Lots.Sum(l => l.N);  // ↳ Zählt die Stücke sämtlicher Chargen.
    static string Json(object? value) => JsonSerializer.Serialize(value, Data.Json);  // ↳ Erfasst vergleichbare Daten in der Schreibweise des Spiels.
    static Result Ship(Valley v, Trade? t) => t == null ? Result.No("Kein Angebot.") : v.Ship(t);  // ↳ Versendet nur ein vorhandenes Angebot.
    // Der Haushalt, der am Hofstand heute für drei Äpfel bietet.
    static int Household(Valley v) => v.Bids(Stand(v), "apple", 1, 3, 0).FirstOrDefault(b => b.Accepts)?.Person ?? 2;  // ↳ Wählt einen kaufwilligen Haushalt für drei Äpfel.
    static Intention Talk(Valley v, int count = 3) => new(NeighbourBid.Key, Household(v), Stand(v), "apple", 1, count, 199m);  // ↳ Eröffnet das Gespräch über den gewählten Apfelposten.

    // Jede Ware liegt in genau einer Charge, die Chargen ergeben den Bestand, keine Charge ist doppelt verplant.
    static string Consistent(Valley v)  // ↳ Prüft Chargen, Reservierungen und Bestand je Güte.
    {  // ↳ Beginn von Consistent.
        var ids = new HashSet<int>();  // ↳ Sammelt bereits angetroffene Chargenkennungen.
        foreach (var lot in v.S.Lots)  // ↳ Untersucht jede eingelagerte Charge.
        {  // ↳ Beginn von Schleife.
            if (!ids.Add(lot.Id) || lot.N <= 0) return $"{lot.K} Charge {lot.Id} doppelt oder leer";  // ↳ Meldet leere Mengen und mehrfach verwendete Kennungen.
            if (v.Uncommitted(lot) < 0) return $"{lot.K} Charge {lot.Id} doppelt verplant";  // ↳ Meldet mehr gesperrte Stücke als vorhanden.
        }  // ↳ Ende von Schleife.
        foreach (var k in v.F.Bag.Keys)  // ↳ Geht alle Waren des Hofes durch.
            for (int q = 0; q < 3; q++)  // ↳ Vergleicht die drei Güten einzeln.
                if (v.F.Stock(k, q) is var n && n != v.S.Lots.Where(l => l.K == k && l.Q == q).Sum(l => l.N))  // ↳ Zählt die Stücke unabhängig vom Lagerbuch.
                    return $"{k} Güte {q}: {n} im Bestand, {v.S.Lots.Where(l => l.K == k && l.Q == q).Sum(l => l.N)} in Chargen";  // ↳ Nennt den abweichenden Lagerbestand und die Chargensumme.
        return "";  // ↳ Meldet keine Abweichung.
    }  // ↳ Ende von Consistent.

    // ---------------------------------------------------------------------------------------------------------------
    // Vorgang 1 · Wiederholtes Öffnen der Preisvorschau. Jede Vorschau dreimal auf demselben Hof: gleiche Antwort und
    // kein veränderter Wert, auch nicht der Zufallszustand des Spiels. Öffnen und Schließen bringt kein anderes Angebot.
    static (string Name, Func<Valley, object?> Ask)[] Views(Valley v)  // ↳ Stellt die wiederholbaren Preisvorschauen zusammen.
    {  // ↳ Beginn von Views.
        int stand = Stand(v), market = v.Market.Id, household = Household(v);  // ↳ Ermittelt Verkaufsorte und Haushalt einmal für alle Wiederholungen.
        var talk = Talk(v);  // ↳ Bereitet dieselbe Verhandlungsanfrage vor.
        return [  // ↳ Stellt die benannten Prüffälle zusammen.
            ("Warenkorb", x => x.QuoteBasket([new("carrot", 3), new("compost", 1), new("lamp", 1)])),  // ↳ Fragt die Vorschau ab für „Warenkorb“.
            ("Kassenbeleg", x => x.TillQuote()),  // ↳ Fragt die Vorschau ab für „Kassenbeleg“.
            ("Vorbestellung", x => x.QuotePreorder("carrot", 30)),  // ↳ Fragt die Vorschau ab für „Vorbestellung“.
            ("Abholbereite Vorbestellung", x => x.QuoteReady()),  // ↳ Fragt die Vorschau ab für „Abholbereite Vorbestellung“.
            ("Dorfmarkt", x => x.Offer(market, "carrot", 1, 5)),  // ↳ Fragt die Vorschau ab für „Dorfmarkt“.
            ("Hofstand", x => x.Offer(stand, "apple", 1, 5)),  // ↳ Fragt die Vorschau ab für „Hofstand“.
            ("Kundengebote", x => x.CompareStand(stand, "apple", 1, 3, false, 0)),  // ↳ Fragt die Vorschau ab für „Kundengebote“.
            ("Eigener Stückpreis", x => x.StandOffer(stand, "apple", 1, 3, false, 1.5m)),  // ↳ Fragt die Vorschau ab für „Eigener Stückpreis“.
            ("Persönliches Gebot", x => x.PersonalOffer(stand, "apple", 1, 3, false, 1.5m, household)),  // ↳ Fragt die Vorschau ab für „Persönliches Gebot“.
            ("Dorfrunde", x => x.PlanFreight(new(0, Valley.Village, 6))),  // ↳ Fragt die Vorschau ab für „Dorfrunde“.
            ("Verkaufsvergleich", x => x.CompareSales(new(0, Valley.Village, 6))),  // ↳ Fragt die Vorschau ab für „Verkaufsvergleich“.
            ("Haustürpreise", x => x.DoorShares("apple", 1)),  // ↳ Fragt die Vorschau ab für „Haustürpreise“.
            ("Einmalige Abholung", x => x.DealQuote("carrot",new(1,7))),  // ↳ Auch die einmalige Zusage darf beim Ansehen keine Ware oder Zahlung auslösen.
            ("Drei Abholungen", x => x.DealQuoteParts("carrot",new(3,2))),  // ↳ Die Terminfolge verändert den angebotenen Stückpreis nicht.
            ("Liefervertrag", x => x.DealQuote("carrot")),  // ↳ Fragt die Vorschau ab für „Liefervertrag“.
            ("Aufschlüsselung Auftrag", x => x.RewardParts("carrot", 3, 1, "inn", 0)),  // ↳ Fragt die Vorschau ab für „Aufschlüsselung Auftrag“.
            ("Aufschlüsselung Vertrag", x => x.DealQuoteParts("carrot")),  // ↳ Fragt die Vorschau ab für „Aufschlüsselung Vertrag“.
            ("Aufschlüsselung Hofstand", x => x.StandBidParts(stand, "apple", 1, 3, household)),  // ↳ Fragt die Vorschau ab für „Aufschlüsselung Hofstand“.
            ("Aufschlüsselung Dorfrunde", x => x.DoorRoundParts(household, "apple", 3, 0)),  // ↳ Fragt die Vorschau ab für „Aufschlüsselung Dorfrunde“.
            ("Kreditplan", x => x.FinancePlan(CreditAction.Borrow, 20, 4)),  // ↳ Fragt die Vorschau ab für „Kreditplan“.
            ("Wasserlieferung", x => x.WaterOffer(100)),  // ↳ Fragt die Vorschau ab für „Wasserlieferung“.
            ("Vlies", x => x.FleeceOffer(2)),  // ↳ Fragt die Vorschau ab für „Vlies“.
            ("Drainage", x => x.DrainOffer(2)),  // ↳ Fragt die Vorschau ab für „Drainage“.
            ("Hagelnetz", x => x.HailNetOffer(2)),  // ↳ Fragt die Vorschau ab für „Hagelnetz“.
            ("Wetterstation", x => x.StationOffer(x.Home.Id)),  // ↳ Das Angebot für die Wetterstation darf beim Ansehen weder Kasse noch Standort ändern.
            ("Fensteröffner", x => x.OpenerOutlook(Glass(x))),  // ↳ Die Kaufvorschau rechnet mit einer Kopie des Gewächshauses.
            ("Gewächshausmenü", x => x.ActionsAt(Glass(x))),  // ↳ Das Rechtsklickmenü plant Lüftung und Einbau nur zur Ansicht und nimmt den Auftrag wieder heraus.
            ("Steuererklärung", x => x.TaxReturn()),  // ↳ Die Vorschau der Steuererklärung rechnet nur und bucht nichts (BP-071.10).
            ("Regenmesser", x => x.GaugeOffer()),  // ↳ Das Angebot für die Regenmesser darf beim Ansehen weder Kasse noch Hof ändern.
            ("Schlauchwagen", x => x.HoseOffer()),  // ↳ Das Angebot für den Schlauchwagen darf beim Ansehen weder Kasse noch Hof ändern.
            ("Bentonit", x => x.BentoniteOffer(x.SoilPlots().FirstOrDefault(p => p.Centre == SoilKind.Sand)?.Id ?? 0)),  // ↳ Das Angebot für Bentonit darf beim Ansehen weder Kasse noch Boden ändern.
            ("Rückkauf", x => x.Buyback(stand)),  // ↳ Fragt die Vorschau ab für „Rückkauf“.
            ("Verhandlung", x => x.Brain.Prepare(talk) is { } t ? new { t.Available, t.State.Block, t.State.Native, t.State.Options } : null),  // ↳ Fragt die Vorschau ab für „Verhandlung“.
        ];  // ↳ Schließt die Liste der Prüffälle ab.
    }  // ↳ Ende von Views.
    static void Previewed(Probe p, Valley v, string where, IEnumerable<(string Name, Func<Valley, object?> Ask)> views)  // ↳ Vergleicht jede Vorschau dreimal mit dem Ausgangszustand.
    {  // ↳ Beginn von Previewed.
        foreach (var (name, ask) in views)  // ↳ Öffnet jede benannte Vorschau getrennt.
        {  // ↳ Beginn von Schleife.
            string before = State(v), first = "";  // ↳ Merkt den Hofzustand vor der ersten Antwort.
            for (int i = 0; i < 3; i++)  // ↳ Fragt ohne dazwischenliegenden Spielschritt dreimal an.
            {  // ↳ Beginn von Schleife.
                string answer;  // ↳ Hält die jeweils aktuelle Antwort fest.
                try { answer = Json(ask(v)); }  // ↳ Erfasst die Antwort einschließlich aller Preisangaben.
                catch (Exception e) when (e is not OutOfMemoryException) { p.Note("P0 Vorschau stürzt ab", $"{where} · {name}: {e.GetType().Name} {e.Message}"); break; }  // ↳ Meldet gegebenenfalls „Vorschau stürzt ab“.
                p.Looks++;  // ↳ Zählt die abgeschlossene Vorschau.
                string after = State(v);  // ↳ Erfasst den Hof nach jedem einzelnen Öffnen der Vorschau.
                if (after != before) { p.Note("P0 Vorschau verändert den Spielstand", $"{where} · {name} · {LogicAudit.Diff(before, after)}"); break; }  // ↳ Erkennt auch Änderungen, die ein erneuter Aufruf rückgängig machen könnte.
                if (i == 0) first = answer;  // ↳ Bewahrt die erste Antwort als Maßstab auf.
                else if (answer != first) { p.Note("P1 Vorschau liefert wechselnde Angebote", $"{where} · {name}"); break; }  // ↳ Meldet gegebenenfalls „Vorschau liefert wechselnde Angebote“.
            }  // ↳ Ende von Schleife.
        }  // ↳ Ende von Schleife.
    }  // ↳ Ende von Previewed.
    static List<string> PreviewCases()  // ↳ Kontrolliert die Erkennung unerlaubter Vorschauwirkungen.
    {  // ↳ Beginn von PreviewCases.
        var notes = new List<string>();  // ↳ Sammelt unerwartete Ergebnisse der Gegenproben.
        var v = Farm();  // ↳ Erstellt einen unveränderten Prüfhof.
        int stand = Stand(v), calls = 0;  // ↳ Merkt Stand und künstlichen Aufrufzähler.
        Probe Run((string, Func<Valley, object?>) view) { var p = new Probe(); Previewed(p, v, "Gegenprobe", [view]); return p; }  // ↳ Prüft jeweils eine echte oder absichtlich falsche Vorschau.
        if (Run(("Hofstand", x => x.Offer(stand, "apple", 1, 3))).Notes is { Count: > 0 } calm)  // ↳ Verlangt einen stillen Aufruf am echten Hofstand.
            notes.Add("P0 Vorschauprüfung meldet eine stille Vorschau · " + string.Join(" · ", calm));  // ↳ Meldet die fehlgeschlagene Gegenprobe.
        if (!Run(("Buchende Vorschau", x => { x.F.Money -= .01m; return 0; })).Finds("P0 Vorschau verändert"))  // ↳ Löst eine unerlaubte Centabbuchung aus.
            notes.Add("P0 Vorschauprüfung übersieht eine Buchung");  // ↳ Meldet die fehlgeschlagene Gegenprobe.
        if (!Run(("Würfelnde Vorschau", x => { x.F.Rng++; return 0; })).Finds("P0 Vorschau verändert"))  // ↳ Verändert heimlich den Zufallszustand.
            notes.Add("P0 Vorschauprüfung übersieht einen Zufallswurf");  // ↳ Meldet die fehlgeschlagene Gegenprobe.
        if (!Run(("Wechselnde Vorschau", _ => ++calls)).Finds("P1 Vorschau liefert wechselnde"))  // ↳ Liefert bei jedem Aufruf eine andere Antwort.
            notes.Add("P0 Vorschauprüfung übersieht wechselnde Angebote");  // ↳ Meldet die fehlgeschlagene Gegenprobe.
        return notes;  // ↳ Liefert die Fehler der Gegenproben.
    }  // ↳ Ende von PreviewCases.

    // ---------------------------------------------------------------------------------------------------------------
    static int Glass(Valley v) => v.S.Sites.First(s => s.Kind == "glass" && s.Owner == 0).Id;  // ↳ Das eigene Gewächshaus des Prüfhofs.
    // Vorgang 2 · Speichern und Laden vor einer Verhandlung. Dieselbe Entscheidung auf zwei geladenen Kopien desselben
    // Spielstands führt zum selben Ergebnis, zum selben Spielstand und nach der Übergabe zum selben Hof. Dazwischen spielt
    // eine dritte Kopie den Vorgang ganz durch, damit nichts außerhalb des Spielstands vom einen Laden zum nächsten mitläuft.
    static (string Name, Func<Valley, Result> Act)[] Decisions(Valley v)  // ↳ Stellt die Entscheidungen für den Vergleich nach dem Laden zusammen.
    {  // ↳ Beginn von Decisions.
        int stand = Stand(v), market = v.Market.Id;  // ↳ Wählt Hofstand und Dorfmarkt für beide Kopien.
        var talk = Talk(v);  // ↳ Bereitet die identische Gesprächsanfrage vor.
        return [  // ↳ Stellt die benannten Prüffälle zusammen.
            ("Dorfmarkt", x => Ship(x, x.Offer(market, "carrot", 1, 5))),  // ↳ Prüft die Entscheidung für „Dorfmarkt“.
            ("Hofstand", x => Ship(x, x.Offer(stand, "apple", 1, 5))),  // ↳ Prüft die Entscheidung für „Hofstand“.
            ("Kundengebot", x => Ship(x, x.CompareStand(stand, "apple", 1, 3, false, 0).Deals.Values.OrderBy(d => d.Buyer).FirstOrDefault())),  // ↳ Prüft die Entscheidung für „Kundengebot“.
            ("Verhandlung", x => x.Brain.Prepare(talk) is { Available: true } t && x.Brain.Counter(t, t.Pick!.Unit + .25m) is { Available: true } c ?  // ↳ Prüft die Entscheidung für „Verhandlung“.
                x.Brain.Commit(c, c.Selected) : Result.No("Kein Gespräch.")),  // ↳ Bestätigt das ausgewählte Gebot nur bei einem verfügbaren Gespräch.
            ("Dorfrunde", x => x.Send(x.PlanFreight(new(0, Valley.Village, 6)))),  // ↳ Prüft die Entscheidung für „Dorfrunde“.
            ("Verkaufsweg", x => x.CompareSales(new(0, Valley.Village, 6)) is { Options.Count: > 0 } s ? x.TakeSale(s.Options[0]) : Result.No("Kein Weg.")),  // ↳ Prüft die Entscheidung für „Verkaufsweg“.
            ("Fachmarkt", x => x.Checkout(x.QuoteBasket([new("carrot", 3), new("lamp", 1)]))),  // ↳ Prüft die Entscheidung für „Fachmarkt“.
            ("Tägliche Abholung", x => x.SignDeal(x.DealQuote("carrot",new(4,1)))),  // ↳ Die kurze Frist muss nach dem Laden dieselbe Entscheidung erlauben.
            ("Liefervertrag", x => x.SignDeal(x.DealQuote("carrot"))),  // ↳ Prüft die Entscheidung für „Liefervertrag“.
            ("Rückkauf", x => x.SellParts(x.Buyback(stand))),  // ↳ Prüft die Entscheidung für „Rückkauf“.
            ("Wasserlieferung", x => x.ConfirmWaterDelivery(x.WaterOffer(100))),  // ↳ Prüft die Entscheidung für „Wasserlieferung“.
            ("Wetterstation", x => x.ConfirmStation(x.StationOffer(x.Home.Id))),  // ↳ Der Kauf der Wetterstation bucht auf beiden Kopien gleich.
            ("Durchwurfsieb", x => x.Bin == null && !x.InstallBin().Ok ? Result.No("Kein Komposter.") : x.BuySieve()),  // ↳ Komposter und Sieb buchen auf beiden Kopien gleich.
            ("Wurmkiste", x => x.Bin == null && !x.InstallBin().Ok ? Result.No("Kein Komposter.") : x.BuyWorms()),  // ↳ Komposter und Wurmkiste buchen auf beiden Kopien gleich.
            ("Fensteröffner", x => x.FitOpener(Glass(x))),  // ↳ Der Einbau bucht bei Ankunft auf beiden Kopien gleich.
            ("Schattiergewebe", x => x.FitCloth(Glass(x))),  // ↳ Das Gewebe bucht bei Ankunft auf beiden Kopien gleich.
            ("Steuerpflicht", x => x.SetTaxRule(true)),  // ↳ Beginn der Steuerpflicht und die folgenden Abende verlaufen auf beiden Kopien gleich (BP-071.10).
            ("Regenmesser", x => x.ConfirmGauges(x.GaugeOffer())),  // ↳ Der Kauf der Regenmesser bucht auf beiden Kopien gleich.
            ("Schlauchwagen", x => x.BuyHose(x.HoseOffer())),  // ↳ Der Kauf des Schlauchwagens bucht auf beiden Kopien gleich.
            ("Bentonit", x => x.SpreadBentonite(x.BentoniteOffer(x.SoilPlots().FirstOrDefault(p => p.Centre == SoilKind.Sand)?.Id ?? 0))),  // ↳ Die Gabe bucht auf beiden Kopien gleich.
        ];  // ↳ Schließt die Liste der Prüffälle ab.
    }  // ↳ Ende von Decisions.
    static void Reloaded(Probe p, Valley v, string where, IEnumerable<(string Name, Func<Valley, Result> Act)> decisions)  // ↳ Vergleicht dieselbe Entscheidung und ihre Folgen auf zwei Kopien.
    {  // ↳ Beginn von Reloaded.
        var save = Save(v);  // ↳ Sichert den gemeinsamen Ausgangshof.
        foreach (var (name, act) in decisions)  // ↳ Führt jede Entscheidung aus demselben Spielstand aus.
        {  // ↳ Beginn von Schleife.
            var other = Load(save);  // ↳ Lädt einen unabhängigen Probelauf.
            act(other); Drain(other);  // ↳ Führt den ersten Versuch bis zum Ende, um äußere Einflüsse sichtbar zu machen.
            Valley a = Load(save), b = Load(save);  // ↳ Lädt zwei weitere identische Höfe.
            Result ra = act(a), rb = act(b);  // ↳ Bestätigt auf beiden Höfen dieselbe Wahl.
            p.Decided++;  // ↳ Zählt das Entscheidungspaar.
            p.Say($"{where} · Laden · {name} · {(ra.Ok ? "ausgeführt" : "abgelehnt")} · {ra.Message}");  // ↳ Gibt die beobachteten Werte im Kurzlauf aus.
            if (ra != rb) { p.Note("P0 Neuladen ändert die Entscheidung", $"{where} · {name} · „{ra.Message}“ ≠ „{rb.Message}“"); continue; }  // ↳ Meldet gegebenenfalls „Neuladen ändert die Entscheidung“.
            string sa = State(a), sb = State(b);  // ↳ Vergleicht die beiden Zustände unmittelbar nach der Wahl.
            if (sa != sb) { p.Note("P0 Neuladen ändert den Spielstand", $"{where} · {name} · {LogicAudit.Diff(sa, sb)}"); continue; }  // ↳ Meldet gegebenenfalls „Neuladen ändert den Spielstand“.
            Drain(a); Drain(b);  // ↳ Schließt beide Handlungen ab.
            sa = State(a); sb = State(b);  // ↳ Erfasst die Zustände nach der Übergabe.
            if (sa != sb) p.Note("P0 Neuladen ändert die Übergabe", $"{where} · {name} · {LogicAudit.Diff(sa, sb)}");  // ↳ Meldet gegebenenfalls „Neuladen ändert die Übergabe“.
            if (Consistent(a) is { Length: > 0 } broken) p.Note("P0 Ware nach der Entscheidung ohne eindeutige Charge", $"{where} · {name} · {broken}");  // ↳ Meldet gegebenenfalls „Ware nach der Entscheidung ohne eindeutige Charge“.
        }  // ↳ Ende von Schleife.
    }  // ↳ Ende von Reloaded.
    static List<string> ReloadCases()  // ↳ Prüft die Erkennung abweichender Ergebnisse nach dem Laden.
    {  // ↳ Beginn von ReloadCases.
        var notes = new List<string>();  // ↳ Sammelt unerwartete Ergebnisse der Gegenproben.
        var v = Farm();  // ↳ Erstellt einen unveränderten Prüfhof.
        int flips = 0, stand = Stand(v);  // ↳ Merkt Stand und einen nicht mitgespeicherten Zähler.
        Probe Run((string, Func<Valley, Result>) act) { var p = new Probe(); Reloaded(p, v, "Gegenprobe", [act]); return p; }  // ↳ Prüft eine einzelne Entscheidung auf unabhängigen Kopien.
        if (Run(("Hofstand", x => Ship(x, x.Offer(stand, "apple", 1, 3)))).Notes is { Count: > 0 } calm)  // ↳ Verlangt eine reproduzierbare Zusage am Hofstand.
            notes.Add("P0 Ladeprüfung meldet eine feste Entscheidung · " + string.Join(" · ", calm));  // ↳ Meldet die fehlgeschlagene Gegenprobe.
        if (!Run(("Würfelnde Entscheidung", _ => ++flips % 2 == 0 ? Result.Yes("Zusage.") : Result.No("Absage."))).Finds("P0 Neuladen ändert die Entscheidung"))  // ↳ Erzwingt wechselnde Antworten unabhängig vom Spielstand.
            notes.Add("P0 Ladeprüfung übersieht eine Entscheidung außerhalb des Spielstands");  // ↳ Meldet die fehlgeschlagene Gegenprobe.
        if (!Run(("Zählende Entscheidung", x => { x.F.Money += ++flips; return Result.Yes("Zusage."); })).Finds("P0 Neuladen ändert den Spielstand"))  // ↳ Bucht mit einem Zähler außerhalb des Hofs verschiedene Beträge.
            notes.Add("P0 Ladeprüfung übersieht einen Betrag außerhalb des Spielstands");  // ↳ Meldet die fehlgeschlagene Gegenprobe.
        return notes;  // ↳ Liefert die Fehler der Gegenproben.
    }  // ↳ Ende von ReloadCases.

    // ---------------------------------------------------------------------------------------------------------------
    // Vorgang 2 im Gespräch · Die Verhandlung am Hofstand über alle drei Runden mit vier Gegenvorschlägen je Runde:
    // Kein Angebot liegt über der Zahlungsbereitschaft des Haushalts oder unter dem Angebot der Vorrunde, jeder Betrag ist
    // Stückpreis mal Menge, dieselbe Anfrage auf einem geladenen Stand bringt dieselben Angebote, und die Zusage bucht
    // genau den vereinbarten Betrag.
    internal static IEnumerable<string> Bounds(IReadOnlyList<OptionNote> options, decimal limit, decimal previous, int count)  // ↳ Prüft alle Verhandlungsmöglichkeiten gegen Zahlungsgrenze und Stückzahl.
    {  // ↳ Beginn von Bounds.
        foreach (var o in options)  // ↳ Vergleicht jedes erlaubte Gebot.
        {  // ↳ Beginn von Schleife.
            if (o.Unit > limit) yield return $"{o.Id} {o.Unit} € über der Zahlungsbereitschaft {limit} €";  // ↳ Meldet ein Überschreiten der Zahlungsbereitschaft.
            if (o.Unit < previous) yield return $"{o.Id} {o.Unit} € unter der Vorrunde {previous} €";  // ↳ Meldet einen Rückschritt gegenüber dem letzten Gebot.
            if (o.Total != o.Unit * count) yield return $"{o.Id} {o.Total} € statt {count} × {o.Unit} €";  // ↳ Verlangt den Gesamtpreis aus Stückzahl und Einzelpreis.
        }  // ↳ Ende von Schleife.
    }  // ↳ Ende von Bounds.
    static void Haggled(Probe p, Valley v, string where)  // ↳ Spielt die möglichen Runden mit jedem interessierten Haushalt.
    {  // ↳ Beginn von Haggled.
        int stand = Stand(v);  // ↳ Ermittelt den eigenen Hofstand.
        var save = Save(v);  // ↳ Sichert den gemeinsamen Ausgangshof.
        foreach (var bid in v.Bids(stand, "apple", 1, 3, 0).Where(b => b.Accepts))  // ↳ Prüft jedes angenommene Apfelgebot.
        {  // ↳ Beginn von Schleife.
            decimal limit = bid.Limit, best = 0;  // ↳ Merkt Preisgrenze und bisher bestes Gebot.
            Intention? deepest = null;  // ↳ Hält die Anfrage zum besten Gebot fest.
            void Walk(Intention ask)  // ↳ Verfolgt die erreichbaren Gegenangebote bis zur letzten Runde.
            {  // ↳ Beginn von Walk.
                var t = v.Brain.Prepare(ask);  // ↳ Berechnet das aktuelle Gespräch ohne Buchung.
                if (t is not { Available: true }) return;  // ↳ Beendet einen nicht verfügbaren Gesprächszweig.
                p.Talks++;  // ↳ Zählt den geprüften Gesprächsstand.
                foreach (var problem in Bounds(t.State.Options, limit, ask.Previous, ask.Count))  // ↳ Prüft jede Antwort gegen Obergrenze und Vorrunde.
                    p.Note("P0 Gegenangebot außerhalb der Grenzen", $"{where} · Haushalt {bid.Person} Runde {ask.Round} · {problem}");  // ↳ Meldet gegebenenfalls „Gegenangebot außerhalb der Grenzen“.
                var again = Load(save).Brain.Prepare(ask);  // ↳ Wiederholt die Anfrage nach dem Laden.
                if (again == null || Json(again.State.Options) != Json(t.State.Options))  // ↳ Vergleicht die vollständigen Antwortmöglichkeiten.
                    p.Note("P0 Neuladen ändert das Gegenangebot", $"{where} · Haushalt {bid.Person} Runde {ask.Round} · Wunsch {ask.Ask} €");  // ↳ Meldet gegebenenfalls „Neuladen ändert das Gegenangebot“.
                if (t.Pick!.Unit > best) { best = t.Pick.Unit; deepest = ask; }  // ↳ Merkt die bisher günstigste Verhandlung für den Hof.
                if (ask.Round == 2) return;  // ↳ Beendet die Suche nach der dritten Runde.
                foreach (decimal unit in new[] { t.Pick.Unit + .01m, limit, limit + 1, 2 * limit })  // ↳ Prüft knappe und deutlich überhöhte Forderungen.
                    Walk(ask with { Round = ask.Round + 1, Previous = t.Pick.Unit, Ask = unit });  // ↳ Nimmt das aktuelle Gebot in die nächste Runde mit.
            }  // ↳ Ende von Walk.
            Walk(new(NeighbourBid.Key, bid.Person, stand, "apple", 1, 3, 199m));  // ↳ Startet die Verhandlung mit einer hohen Forderung.
            if (deepest == null) { p.Note("P2 Verhandlung nicht ausführbar", $"{where} · Haushalt {bid.Person}"); continue; }  // ↳ Meldet gegebenenfalls „Verhandlung nicht ausführbar“.
            // Die beste erreichbare Zusage auf einem geladenen Stand: genau der vereinbarte Betrag, einmal gebucht.
            var x = Load(save);  // ↳ Lädt den Hof vor der verbindlichen Annahme.
            decimal cash = x.F.Money, wallet = x.S.People[bid.Person].Wallet;  // ↳ Merkt die beiden Geldbestände.
            var deal = x.Brain.Prepare(deepest)!;  // ↳ Stellt das beste erreichbare Gespräch wieder her.
            var r = x.Brain.Commit(deal, deal.Selected);  // ↳ Bestätigt die ausgewählte Antwort.
            Drain(x);  // ↳ Wartet die Übergabe ab.
            p.Say($"{where} · Verhandlung · Haushalt {bid.Person} · Zahlungsbereitschaft {limit} € je Stück · beste Zusage {deal.Pick?.Unit} € in Runde {deepest.Round} · {r.Message}");  // ↳ Gibt die beobachteten Werte im Kurzlauf aus.
            if (!r.Ok) p.Note("P2 Zusage der Verhandlung abgelehnt", $"{where} · Haushalt {bid.Person} · {r.Message}");  // ↳ Meldet gegebenenfalls „Zusage der Verhandlung abgelehnt“.
            else if (x.F.Money - cash != deal.Pick!.Total || wallet - x.S.People[bid.Person].Wallet != deal.Pick.Total || deal.Pick.Total > limit * 3)  // ↳ Vergleicht Einnahme und Ausgabe mit der angenommenen Summe.
                p.Note("P0 Zusage bucht einen anderen Betrag", $"{where} · Haushalt {bid.Person} · vereinbart {deal.Pick!.Total} €, Kasse {x.F.Money - cash} €, Haushalt {wallet - x.S.People[bid.Person].Wallet} €, Grenze {limit * 3} €");  // ↳ Meldet gegebenenfalls „Zusage bucht einen anderen Betrag“.
        }  // ↳ Ende von Schleife.
    }  // ↳ Ende von Haggled.
    static List<string> HaggleCases()  // ↳ Prüft zulässige und gezielt fehlerhafte Verhandlungswerte.
    {  // ↳ Beginn von HaggleCases.
        var notes = new List<string>();  // ↳ Sammelt unerwartete Ergebnisse der Gegenproben.
        OptionNote Fair = new("middle", "Gegenangebot", 1.20m, 3.60m), Greedy = new("limit", "Gegenangebot", 1.51m, 4.53m),  // ↳ Bereitet ein gültiges und ein zu hohes Gebot vor.
            Cheap = new("careful", "Gegenangebot", 1.09m, 3.27m), Wrong = new("middle", "Gegenangebot", 1.20m, 3.70m);  // ↳ Ergänzt ein rückläufiges Gebot und einen falschen Gesamtbetrag.
        if (Bounds([Fair], 1.50m, 1.10m, 3).Any()) notes.Add("P0 Verhandlungsprüfung meldet ein Angebot innerhalb der Grenzen");  // ↳ Verlangt die Annahme des gültigen Gebots.
        if (!Bounds([Fair, Greedy], 1.50m, 1.10m, 3).Any()) notes.Add("P0 Verhandlungsprüfung übersieht ein Angebot über der Zahlungsbereitschaft");  // ↳ Erwartet den Befund zur Preisgrenze.
        if (!Bounds([Cheap], 1.50m, 1.10m, 3).Any()) notes.Add("P0 Verhandlungsprüfung übersieht ein Angebot unter der Vorrunde");  // ↳ Erwartet den Befund zur Vorrunde.
        if (!Bounds([Wrong], 1.50m, 1.10m, 3).Any()) notes.Add("P0 Verhandlungsprüfung übersieht einen falschen Gesamtbetrag");  // ↳ Erwartet den Befund zur Stückrechnung.
        return notes;  // ↳ Liefert die Fehler der Gegenproben.
    }  // ↳ Ende von HaggleCases.

    // ---------------------------------------------------------------------------------------------------------------
    // Vorgang 4 · Aufteilen einer Lieferung. Dieselbe Ware im Ganzen, in zwei und in drei Teilen nacheinander verkauft,
    // am Dorfmarkt, am Hofstand und an der Haustür eines Haushalts. Die Teile bringen zusammen nie mehr als das Ganze, bis
    // auf einen Cent Rundung je zusätzlichem Verkauf, wo ein Aufschlag auf den ganzen Verkauf gerundet wird.
    internal static string Gain(decimal whole, decimal parts, int extra, decimal cents) =>  // ↳ Vergleicht die Erlöse ganzer und geteilter Lieferungen.
        parts - whole > cents * extra ? $"{parts} € in Teilen gegen {whole} € im Ganzen" : "";  // ↳ Lässt nur die erlaubte Rundungsdifferenz je zusätzlicher Fahrt zu.
    static void Split(Probe p, Valley v, string where)  // ↳ Prüft, ob Aufteilen den Erlös erhöht.
    {  // ↳ Beginn von Split.
        var save = Save(v);  // ↳ Sichert den gemeinsamen Ausgangshof.
        int stand = Stand(v), market = v.Market.Id;  // ↳ Wählt die beiden Verkaufstheken.
        decimal Counter(int site, string k, int[] parts)  // ↳ Berechnet den tatsächlichen Kassenunterschied einer Lieferfolge.
        {  // ↳ Beginn von Counter.
            var x = Load(save);  // ↳ Lädt eine unabhängige Hofkopie.
            decimal start = x.F.Money;  // ↳ Merkt die Hofkasse vor dem Geschäft.
            foreach (int n in parts)  // ↳ Versendet die vorgesehenen Teilmengen nacheinander.
            {  // ↳ Beginn von Schleife.
                var t = x.Offer(site, k, 1, n);  // ↳ Erfragt die nächste Teilmenge in unveränderter Güte.
                if (t == null || t.Units != n || !x.Ship(t).Ok) return -1;  // ↳ Kennzeichnet unvollständige oder abgelehnte Lieferungen.
                Drain(x);  // ↳ Wartet die laufende Handlung ab.
            }  // ↳ Ende von Schleife.
            return x.F.Money - start;  // ↳ Liefert den tatsächlichen Kassenunterschied.
        }  // ↳ Ende von Counter.
        foreach (var (name, site, k, cents) in new[] { ("Dorfmarkt", market, "carrot", 0m), ("Hofstand", stand, "apple", .01m) })  // ↳ Vergleicht die Absatzwege mit ihrer jeweiligen Centgrenze.
        {  // ↳ Beginn von Schleife.
            decimal whole = Counter(site, k, [6]);  // ↳ Verkauft sechs Stück in einer Fahrt.
            foreach (var parts in new[] { new[] { 3, 3 }, [2, 2, 2], [1, 5] })  // ↳ Prüft gleichmäßige und ungleichmäßige Aufteilungen.
            {  // ↳ Beginn von Schleife.
                decimal split = Counter(site, k, parts);  // ↳ Ermittelt den Erlös aus getrennten Verkäufen.
                p.Splits++;  // ↳ Zählt die geprüfte Aufteilung.
                p.Say($"{where} · Aufteilen · {name} · 6 Stück {whole} € · {string.Join("+", parts)} Stück {split} €");  // ↳ Gibt die beobachteten Werte im Kurzlauf aus.
                if (whole < 0 || split < 0) p.Note("P2 Aufteilen nicht ausführbar", $"{where} · {name} · {string.Join("+", parts)}");  // ↳ Meldet gegebenenfalls „Aufteilen nicht ausführbar“.
                else if (Gain(whole, split, parts.Length - 1, cents) is { Length: > 0 } gain) p.Note("P0 Aufteilen bringt Mehrerlös", $"{where} · {name} · {string.Join("+", parts)} · {gain}");  // ↳ Meldet gegebenenfalls „Aufteilen bringt Mehrerlös“.
            }  // ↳ Ende von Schleife.
        }  // ↳ Ende von Schleife.
        // An der Haustür: ein Haushalt, so viel Stück, wie er heute braucht.
        var first = Load(save);  // ↳ Lädt den Hof für die Bestimmung des Bedarfs.
        int id = first.Buyers.Select(b => b.Id).OrderByDescending(i => first.Demand(i)).ThenBy(i => i).First(), need = Math.Min(6, first.Demand(id));  // ↳ Wählt den Haushalt mit dem höchsten Bedarf.
        decimal Door(int[] parts)  // ↳ Misst die Einnahmen der gewählten Haustürlieferungen.
        {  // ↳ Beginn von Door.
            var x = Load(save);  // ↳ Lädt eine unabhängige Hofkopie.
            decimal start = x.F.Money;  // ↳ Merkt die Hofkasse vor dem Geschäft.
            foreach (int n in parts)  // ↳ Fährt die Haustür mit jeder Teilmenge erneut an.
            {  // ↳ Beginn von Schleife.
                var plan = x.PlanFreight(new(0, Valley.Village, n, Lot: 0, Mask: 1 << (id - 2)));  // ↳ Beschränkt die Route auf den ausgewählten Haushalt.
                if (!plan.CanStart || plan.Count != n || !x.Send(plan).Ok) return -1;  // ↳ Verlangt den Versand der vollständigen Teilmenge.
                Drain(x);  // ↳ Wartet die laufende Handlung ab.
            }  // ↳ Ende von Schleife.
            return x.F.Money - start;  // ↳ Liefert den tatsächlichen Kassenunterschied.
        }  // ↳ Ende von Door.
        if (need < 2) { p.Note("P2 Aufteilen an der Haustür nicht ausführbar", $"{where} · Haushalt {id} braucht {need} Stück"); return; }  // ↳ Meldet gegebenenfalls „Aufteilen an der Haustür nicht ausführbar“.
        decimal door = Door([need]), halves = Door([need / 2, need - need / 2]), ones = Door([.. Enumerable.Repeat(1, need)]);  // ↳ Vergleicht Gesamtlieferung, zwei Fahrten und Stücklieferungen.
        p.Splits += 2;  // ↳ Zählt beide Vergleiche gegen die Gesamtlieferung.
        p.Say($"{where} · Aufteilen · Haustür Haushalt {id} · {need} Stück {door} € · zwei Runden {halves} € · {need} Runden {ones} €");  // ↳ Gibt die beobachteten Werte im Kurzlauf aus.
        if (door < 0 || halves < 0 || ones < 0) p.Note("P2 Aufteilen an der Haustür nicht ausführbar", $"{where} · Haushalt {id} · {need} Stück");  // ↳ Meldet gegebenenfalls „Aufteilen an der Haustür nicht ausführbar“.
        else  // ↳ Prüft den verbleibenden Fall.
        {  // ↳ Beginn von Bedingung.
            if (Gain(door, halves, 1, 0) is { Length: > 0 } g2) p.Note("P0 Aufteilen bringt Mehrerlös", $"{where} · Haustür · zwei Runden · {g2}");  // ↳ Meldet gegebenenfalls „Aufteilen bringt Mehrerlös“.
            if (Gain(door, ones, need - 1, 0) is { Length: > 0 } gn) p.Note("P0 Aufteilen bringt Mehrerlös", $"{where} · Haustür · {need} Runden · {gn}");  // ↳ Meldet gegebenenfalls „Aufteilen bringt Mehrerlös“.
        }  // ↳ Ende von Bedingung.
    }  // ↳ Ende von Split.

    // Vorgang 5 · Mengenrabatte. Für jeden Artikel des Fachmarkts und jede Menge bis zur größten Vorbestellung: Ein Stück
    // mehr kostet nie weniger, und dieselbe Menge in zwei Zeilen kostet nie weniger als in einer, auch mit jedem Nachlass,
    // den ein Beleg tragen kann. Jede Zeile wird für sich auf den Cent gerundet, zwei Zeilen dürfen deshalb einen Cent
    // unter einer liegen. Eine Zeile je Artikel und Beleg, ein zweiter Beleg ist ein zweiter Einkauf.
    internal static IEnumerable<string> Tiers(int most, Func<int, decimal> price)  // ↳ Sucht Preisrückgänge und Vorteile durch getrennte Einkäufe.
    {  // ↳ Beginn von Tiers.
        for (int n = 1; n < most; n++)  // ↳ Vergleicht jeweils benachbarte Bestellmengen.
            if (price(n + 1) < price(n)) yield return $"{n + 1} Stück für {price(n + 1)} € unter {n} Stück für {price(n)} €";  // ↳ Meldet einen niedrigeren Gesamtpreis für mehr Ware.
        for (int n = 2; n <= most; n++)  // ↳ Betrachtet jede teilbare Einkaufsmenge.
            for (int a = 1; a <= n / 2; a++)  // ↳ Prüft jede Zweiteilung ohne spiegelgleiche Wiederholung.
                if (price(a) + price(n - a) < price(n) - .01m) yield return $"{a} + {n - a} Stück für {price(a) + price(n - a)} € unter {n} Stück für {price(n)} €";  // ↳ Meldet eine Ersparnis über einem Cent durch getrennte Käufe.
    }  // ↳ Ende von Tiers.
    static void Bulk(Probe p, Valley v)  // ↳ Prüft die Mengenstaffeln aller Waren und Rabattsätze.
    {  // ↳ Beginn von Bulk.
        foreach (var (key, item) in Valley.RangeGoods.OrderBy(e => e.Key, StringComparer.Ordinal))  // ↳ Geht das Sortiment in stabiler Schlüsselreihenfolge durch.
        {  // ↳ Beginn von Schleife.
            // Bis zur größten Menge einer Zeile oder Vorbestellung. Ein Preis von 0 € heißt „nicht bestellbar“ (Glasregal voll),
            // der Fachmarkt bucht ihn nie.
            int most = 0;  // ↳ Beginnt die Suche nach der größten verfügbaren Menge.
            while (most < Math.Max(item.Shelf, Valley.PreorderLimit(item)) && v.ListPrice(key, most + 1) > 0) most++;  // ↳ Berücksichtigt Regalbestand und Vorbestellgrenze.
            foreach (int step in Valley.ReceiptSteps)  // ↳ Prüft jede zulässige Rabattstufe.
            {  // ↳ Beginn von Schleife.
                var cache = new Dictionary<int, decimal>();  // ↳ Speichert bereits geprüfte Mengenpreise je Stufe.
                decimal Price(int n) => cache.TryGetValue(n, out var c) ? c : cache[n] = Valley.Reduced(v.ListPrice(key, n), step);  // ↳ Ermittelt den reduzierten Listenpreis je Menge einmal.
                p.Lines++;  // ↳ Zählt die geprüfte Preisstaffel.
                foreach (var problem in Tiers(most, Price).Take(1))  // ↳ Übernimmt die erste Abweichung der aktuellen Staffel.
                    p.Note("P0 Mengenrabatt macht Teilen oder Mehrkauf billiger", $"{item.Name} ({key}) · {step} % Nachlass · {problem}");  // ↳ Meldet gegebenenfalls „Mengenrabatt macht Teilen oder Mehrkauf billiger“.
            }  // ↳ Ende von Schleife.
        }  // ↳ Ende von Schleife.
    }  // ↳ Ende von Bulk.
    static List<string> SplitCases()  // ↳ Prüft die Grenzen für geteilte Verkäufe und Einkaufsrabatte.
    {  // ↳ Beginn von SplitCases.
        var notes = new List<string>();  // ↳ Sammelt unerwartete Ergebnisse der Gegenproben.
        if (Gain(10m, 10m, 1, 0) != "" || Gain(10m, 10.01m, 1, .01m) != "") notes.Add("P0 Teilungsprüfung meldet einen gleichen Erlös");  // ↳ Lässt gleiche Erlöse und erlaubte Centdifferenzen zu.
        if (Gain(10m, 10.01m, 1, 0) == "" || Gain(10m, 10.03m, 2, .01m) == "") notes.Add("P0 Teilungsprüfung übersieht einen Mehrerlös");  // ↳ Erwartet die Erkennung unzulässiger Mehrerlöse.
        // Ein ehrlicher Staffelpreis mit Rundung je Zeile bleibt still. Eine Stufe, die zehn Stück billiger macht als neun,
        // und ein Rabatt, der zwei kleine Zeilen um mehr als einen Cent billiger macht als eine große, werden gemeldet.
        if (Tiers(20, n => Euro.Round(n * 4.45m * .85m * (n >= 10 ? .90m : n >= 5 ? .95m : 1m))).Any()) notes.Add("P0 Rabattprüfung meldet eine ehrliche Staffel");  // ↳ Prüft eine gültige Mengenstaffel mit Angebotsnachlass.
        if (!Tiers(20, n => n * 1.00m * (n >= 10 ? .80m : 1m)).Any()) notes.Add("P0 Rabattprüfung übersieht eine Rabattkante");  // ↳ Erzwingt einen Preisrückgang beim zehnten Stück.
        if (!Tiers(4, n => n * 1.00m + (n >= 4 ? .05m : 0)).Any()) notes.Add("P0 Rabattprüfung übersieht einen Aufschlag auf die große Zeile");  // ↳ Erzeugt eine unzulässige Ersparnis durch Aufteilen.
        return notes;  // ↳ Liefert die Fehler der Gegenproben.
    }  // ↳ Ende von SplitCases.

    // ---------------------------------------------------------------------------------------------------------------
    // Vorgang 6 · Warenrückgaben, wie es sie im Spiel gibt: ein abgesagter Verkauf am Hofstand, eine abgebrochene
    // Dorfrunde nach der ersten Übergabe und eine gestrichene Vorbestellung. Geld fließt nur für übergebene Ware, genau
    // in der Höhe ihrer Zeilen, und jede zurückgetragene Ware liegt wieder in genau einer Charge.
    internal static string Refund(int gone, decimal paid, IReadOnlyList<(int N, decimal Value)> lines)  // ↳ Gleicht einen Abbruch mit allen möglichen Zwischenständen der Übergabe ab.
    {  // ↳ Beginn von Refund.
        int n = 0; decimal value = 0;  // ↳ Beginnt vor der ersten Übergabe mit null Ware und Erlös.
        if (gone == 0 && paid == 0) return "";  // ↳ Akzeptiert eine Rückgabe vor dem ersten Verkauf.
        foreach (var line in lines)  // ↳ Verfolgt die geplanten Übergaben in Reihenfolge.
        {  // ↳ Beginn von Schleife.
            n += line.N; value += line.Value;  // ↳ Addiert übergebene Stücke und den dafür fälligen Betrag.
            if (n == gone && value == paid) return "";  // ↳ Erkennt einen gültigen Zwischenstand.
        }  // ↳ Ende von Schleife.
        return $"{gone} Stück fort und {paid} € gebucht passen zu keinem Stand der Übergaben";  // ↳ Meldet ein unmögliches Paar aus Warenabgang und Einnahme.
    }  // ↳ Ende von Refund.
    static void Returned(Probe p, Valley v, string where)  // ↳ Prüft Rückgabe, Teilübergabe und Storno.
    {  // ↳ Beginn von Returned.
        var save = Save(v);  // ↳ Sichert den gemeinsamen Ausgangshof.
        int stand = Stand(v);  // ↳ Wählt den eigenen Stand für den Abbruch.
        {  // ↳ Beginn von Einzelprobe.
            var x = Load(save);  // ↳ Lädt eine unabhängige Hofkopie.
            decimal cash = x.F.Money; int units = Units(x);  // ↳ Merkt Geldbestand und Stückzahl vor der Übergabe.
            if (!Ship(x, x.Offer(stand, "apple", 1, 4)).Ok) p.Note("P2 Rückgabe am Hofstand nicht ausführbar", where);  // ↳ Meldet gegebenenfalls „Rückgabe am Hofstand nicht ausführbar“.
            else  // ↳ Prüft den verbleibenden Fall.
            {  // ↳ Beginn von Bedingung.
                x.Advance(.5 / Valley.ClockRate); x.Cancel(); Drain(x);  // ↳ Bricht nach einer halben Spielminute ab und wartet die Rückkehr ab.
                p.Returns++;  // ↳ Zählt die abgeschlossene Rückgabe.
                p.Say($"{where} · Rückgabe · Hofstand · Kasse {cash} → {x.F.Money} € · {units} → {Units(x)} Stück");  // ↳ Gibt die beobachteten Werte im Kurzlauf aus.
                if (x.F.Money != cash || Units(x) != units) p.Note("P0 Rückgabe vermehrt Geld oder Ware", $"{where} · Hofstand · Kasse {cash} → {x.F.Money} €, {units} → {Units(x)} Stück");  // ↳ Meldet gegebenenfalls „Rückgabe vermehrt Geld oder Ware“.
                if (Consistent(x) is { Length: > 0 } broken) p.Note("P0 Rückgabe ohne eindeutige Charge", $"{where} · Hofstand · {broken}");  // ↳ Meldet gegebenenfalls „Rückgabe ohne eindeutige Charge“.
            }  // ↳ Ende von Bedingung.
        }  // ↳ Ende von Einzelprobe.
        {  // ↳ Beginn von Bedingung.
            var x = Load(save);  // ↳ Lädt eine unabhängige Hofkopie.
            decimal cash = x.F.Money; int units = Units(x);  // ↳ Merkt Geldbestand und Stückzahl vor der Übergabe.
            var plan = x.PlanFreight(new(0, Valley.Village, 6));  // ↳ Plant sechs Stück für die Dorfrunde.
            if (!plan.CanStart || plan.Lines.Select(l => l.Person).Distinct().Count() < 2 || !x.Send(plan).Ok) p.Note("P2 Abbruch der Dorfrunde nicht ausführbar", $"{where} · {plan.Reason}");  // ↳ Meldet gegebenenfalls „Abbruch der Dorfrunde nicht ausführbar“.
            else  // ↳ Prüft den verbleibenden Fall.
            {  // ↳ Beginn von Bedingung.
                for (int i = 0; i < 30000 && x.Busy && x.F.Money == cash; i++) x.Advance(.1 / Valley.ClockRate);  // ↳ Spielt in Zehntelminuten bis zum ersten Geldeingang.
                x.Cancel(); Drain(x);  // ↳ Bricht die restliche Runde ab und wartet die Rückkehr ab.
                p.Returns++;  // ↳ Zählt die teilweise abgeschlossene Runde.
                p.Say($"{where} · Rückgabe · Dorfrunde · {units - Units(x)} von {plan.Count} Stück übergeben · {x.F.Money - cash} € von {plan.Value} €");  // ↳ Gibt die beobachteten Werte im Kurzlauf aus.
                if (Refund(units - Units(x), x.F.Money - cash, [.. plan.Lines.Select(l => (l.N, l.Value))]) is { Length: > 0 } wrong)  // ↳ Gleicht die tatsächlichen Abgänge mit dem geplanten Verlauf ab.
                    p.Note("P0 Abgebrochene Dorfrunde bucht falsch", $"{where} · {wrong}");  // ↳ Meldet gegebenenfalls „Abgebrochene Dorfrunde bucht falsch“.
                if (Consistent(x) is { Length: > 0 } broken) p.Note("P0 Rückgabe ohne eindeutige Charge", $"{where} · Dorfrunde · {broken}");  // ↳ Meldet gegebenenfalls „Rückgabe ohne eindeutige Charge“.
            }  // ↳ Ende von Bedingung.
        }  // ↳ Ende von Bedingung.
        {  // ↳ Beginn von Bedingung.
            var x = Load(save);  // ↳ Lädt eine unabhängige Hofkopie.
            decimal cash = x.F.Money;  // ↳ Merkt die Hofkasse vor der Buchung.
            var terms = x.QuotePreorder("carrot", 30);  // ↳ Bereitet eine Vorbestellung von dreißig Möhren vor.
            if (terms.Block != "" || !x.PlacePreorder(terms).Ok || !x.CancelPreorder("carrot").Ok) p.Note("P2 Vorbestellung nicht ausführbar", $"{where} · {terms.Block}");  // ↳ Meldet gegebenenfalls „Vorbestellung nicht ausführbar“.
            else  // ↳ Prüft den verbleibenden Fall.
            {  // ↳ Beginn von Bedingung.
                p.Returns++;  // ↳ Zählt die erfolgreich stornierte Bestellung.
                if (x.F.Money != cash || x.Preorders.Count != 0) p.Note("P0 Gestrichene Vorbestellung bucht", $"{where} · Kasse {cash} → {x.F.Money} €");  // ↳ Meldet gegebenenfalls „Gestrichene Vorbestellung bucht“.
            }  // ↳ Ende von Bedingung.
        }  // ↳ Ende von Bedingung.
        {  // ↳ BP-036.04 · Eine Handelssorte kommt als eigene Linie ins Saatlager und geht über dieselbe Linie zurück.
            var x = Load(save);  // ↳ Lädt eine unabhängige Hofkopie.
            string sort = Valley.Library.TradeVarieties.Keys.First(k => x.OnDisplay(k) >= 2), crop = Valley.SeedOf(sort);  // ↳ Die erste Sorte mit zwei Portionen im Regal.
            decimal cash = x.F.Money; int seeds = x.F.Seeds[crop];  // ↳ Merkt Kasse und Saatlager der Kultur.
            var bought = x.QuoteBasket([new(sort, 2)]);  // ↳ Zwei Portionen der Sorte.
            if (bought.Block != "" || !x.Checkout(bought).Ok || !x.CollectGoods().Ok) p.Note("P2 Kauf einer Handelssorte nicht ausführbar", $"{where} · {sort} · {bought.Block}");  // ↳ Meldet gegebenenfalls „Kauf einer Handelssorte nicht ausführbar“.
            else  // ↳ Prüft den verbleibenden Fall.
            {  // ↳ Beginn von Bedingung.
                Drain(x);  // ↳ Wartet die Abholung ab.
                var back = x.QuoteReturn([new(sort, 2)]);  // ↳ Gibt beide Portionen unbenutzt zurück.
                if (back.Block != "" || !x.StartReturn(back).Ok) p.Note("P2 Rückgabe einer Handelssorte nicht ausführbar", $"{where} · {sort} · {back.Block}");  // ↳ Meldet gegebenenfalls „Rückgabe einer Handelssorte nicht ausführbar“.
                else  // ↳ Prüft den verbleibenden Fall.
                {  // ↳ Beginn von Bedingung.
                    Drain(x);  // ↳ Wartet die Übergabe am Fachmarkt ab.
                    p.Returns++;  // ↳ Zählt die abgeschlossene Rückgabe der Sorte.
                    p.Say($"{where} · Rückgabe · Handelssorte {sort} · {bought.Cost} € bezahlt, {back.Cost} € zurück · Saat {seeds} → {x.F.Seeds[crop]}");  // ↳ Gibt die beobachteten Werte im Kurzlauf aus.
                    if (back.Cost != bought.Cost || x.F.Seeds[crop] != seeds || x.VarietyStock(sort) != 0 || x.RefundOnBoard != 0 || x.F.Money - cash != back.Cost - bought.Cost)  // ↳ Weder Geld noch Saat dürfen sich vermehren.
                        p.Note("P0 Rückgabe einer Handelssorte vermehrt Geld oder Saat", $"{where} · {sort} · Kasse {cash} → {x.F.Money} €, Saat {seeds} → {x.F.Seeds[crop]}");  // ↳ Meldet gegebenenfalls „Rückgabe einer Handelssorte vermehrt Geld oder Saat“.
                }  // ↳ Ende von Bedingung.
            }  // ↳ Ende von Bedingung.
        }  // ↳ Ende von Bedingung.
    }  // ↳ Ende von Returned.
    static List<string> ReturnCases()  // ↳ Prüft die Erkennung unvereinbarer Geld- und Warenbewegungen.
    {  // ↳ Beginn von ReturnCases.
        var notes = new List<string>();  // ↳ Sammelt unerwartete Ergebnisse der Gegenproben.
        (int, decimal)[] lines = [(2, 3.10m), (3, 4.20m)];  // ↳ Legt zwei Übergaben mit unterschiedlichen Werten fest.
        if (Refund(0, 0, lines) != "" || Refund(2, 3.10m, lines) != "" || Refund(5, 7.30m, lines) != "") notes.Add("P0 Rückgabeprüfung meldet eine richtige Abrechnung");  // ↳ Erwartet genau die drei zulässigen Zwischenstände.
        if (Refund(2, 0, lines) == "") notes.Add("P0 Rückgabeprüfung übersieht Ware ohne Geld");  // ↳ Simuliert Warenabgang ohne Zahlung.
        if (Refund(0, 3.10m, lines) == "") notes.Add("P0 Rückgabeprüfung übersieht Geld ohne Ware");  // ↳ Simuliert Zahlung ohne Warenabgang.
        if (Refund(5, 7.40m, lines) == "") notes.Add("P0 Rückgabeprüfung übersieht einen zu hohen Betrag");  // ↳ Erhöht den Endbetrag unzulässig.
        return notes;  // ↳ Liefert die Fehler der Gegenproben.
    }  // ↳ Ende von ReturnCases.

    // ---------------------------------------------------------------------------------------------------------------
    // Vorgänge 3 und 10 · Gegenseitige Verkäufe und Kauf mit sofortigem Weiterverkauf. Der Hof kauft nichts, was er
    // wieder verkaufen kann: Nachbarhöfe handeln nicht mit ihm, und kein Artikel des Fachmarkts wird zu verkäuflicher Ware.
    // Der einzige Weg zurück ins Dorf ist der Rückkauf von Bauteilen. Er bringt weniger, als die Teile kosten, auch wenn sie
    // an einem Angebotstag mit dem größten möglichen Nachlass gekauft sind.
    static void Resold(Probe p, Valley v, string where)  // ↳ Vergleicht Rückkauf, Materialwert und gewöhnliche Ladeneinkäufe.
    {  // ↳ Beginn von Resold.
        foreach (var (kind, plan) in Valley.Library.Construction.Plans.OrderBy(e => e.Key, StringComparer.Ordinal))  // ↳ Prüft jede Bauanleitung in gleichbleibender Reihenfolge.
        {  // ↳ Beginn von Schleife.
            p.Bought++;  // ↳ Zählt den geprüften Kaufweg.
            decimal recovery = Valley.RecoveryPrice(kind, Spec.All[kind].Price);  // ↳ Berechnet den Rückkauf aus dem Preis des fertigen Baus.
            int pieces = plan.Counts.Values.Sum();  // ↳ Zählt alle benötigten Bauteile.
            p.Say($"Rückkaufschutz · {kind} · Material {plan.UnitPrice} € in {pieces} Stück, am Angebotstag mindestens {Valley.CheapestParts(plan.UnitPrice, pieces)} €, Rückkauf {recovery} €");  // ↳ Gibt die beobachteten Werte im Kurzlauf aus.
            if (Valley.SalvageGain(kind, plan.UnitPrice, pieces))  // ↳ Prüft den größtmöglichen Materialnachlass samt Einzelrundung.
                p.Note("P0 Rückkauf bringt mehr als die Bauteile kosten", $"{kind} · Material {plan.UnitPrice} €, am Angebotstag {Valley.CheapestParts(plan.UnitPrice, pieces)} €, Rückkauf {recovery} €");  // ↳ Meldet gegebenenfalls „Rückkauf bringt mehr als die Bauteile kosten“.
        }  // ↳ Ende von Schleife.
        decimal kit = v.ListPrice("lamp", 1), lamp = Valley.RecoveryPrice("lamp", Spec.All["lamp"].Price);  // ↳ Vergleicht Listenpreis und Rückkauf der Leuchte.
        p.Bought++;  // ↳ Zählt den geprüften Kaufweg.
        if (Valley.CheapestParts(kit, 1) <= lamp) p.Note("P0 Rückkauf bringt mehr als der Bausatz kostet", $"lamp · Bausatz {kit} €, am Angebotstag {Valley.CheapestParts(kit, 1)} €, Rückkauf {lamp} €");  // ↳ Meldet gegebenenfalls „Rückkauf bringt mehr als der Bausatz kostet“.
        foreach (var kind in Spec.Buildable.Where(k => Valley.Recoverable(new Site(0, k, default, 0, 0))))  // ↳ Berücksichtigt nur Bauten mit möglichem Rückkauf.
            for (int modules = 1; modules <= 3; modules++)  // ↳ Prüft bis zu drei verbundene Gebäudeteile.
            {  // ↳ Beginn von Schleife.
                // Ein Bau aus eigenem Material und die übrigen Module schlüsselfertig, so günstig, wie der Hof bauen kann.
                decimal turnkey = Spec.All[kind].Price, cheapest = Math.Min(turnkey, Valley.Library.Construction.Plans.TryGetValue(kind, out var own) ? Valley.CheapestParts(own.UnitPrice, own.Counts.Values.Sum()) : turnkey);  // ↳ Wählt den günstigeren Weg aus Fertigkauf und Eigenbau.
                if (kind == "lamp") cheapest = Math.Min(cheapest, Valley.CheapestParts(kit, 1));  // ↳ Bezieht den Leuchtenbausatz in den Vergleich ein.
                if (modules > 1 && kind != "shed") break;  // ↳ Beschränkt die Erweiterungen auf den Schuppen.
                p.Bought++;  // ↳ Zählt den geprüften Kaufweg.
                if (cheapest + (modules - 1) * turnkey <= Valley.RecoveryPrice(kind, turnkey * modules))  // ↳ Verlangt auch bei Erweiterungen höhere Kosten als Rückkaufwert.
                    p.Note("P0 Rückkauf bringt mehr als der Bau kostet", $"{kind} mit {modules} Modulen");  // ↳ Meldet gegebenenfalls „Rückkauf bringt mehr als der Bau kostet“.
            }  // ↳ Ende von Schleife.
        // Ein Einkauf mit je einem Artikel jeder Abteilung, bezahlt und abgeholt: Die verkäufliche Ware bleibt, wie sie war,
        // und die Kasse sinkt genau um den Beleg.
        var x = Load(Save(v));  // ↳ Lädt eine unabhängige Hofkopie.
        var lines = Valley.RangeGoods.Values.GroupBy(i => i.Kind).Select(g => g.OrderBy(i => i.Key, StringComparer.Ordinal)  // ↳ Gruppiert das Sortiment nach Abteilung.
                .FirstOrDefault(i => x.OnDisplay(i.Key) > 0 && x.QuoteBasket([new(i.Key, 1)]).Block == ""))  // ↳ Wählt je Abteilung einen verfügbaren und bezahlbaren Artikel.
            .Where(i => i != null).Select(i => new BasketLine(i!.Key, 1)).ToList();  // ↳ Nimmt je ein Stück der verfügbaren Waren in den Korb.
        string goods = Json(x.S.Lots.Select(l => (l.K, l.Q, l.N)).Order().ToArray());  // ↳ Bewahrt die geordneten Erntechargen vor dem Einkauf.
        decimal cash = x.F.Money;  // ↳ Merkt die Hofkasse vor der Buchung.
        var quote = x.QuoteBasket(lines);  // ↳ Ermittelt den verbindlichen Korbpreis.
        var paid = x.Checkout(quote);  // ↳ Bestätigt den gesamten Einkauf.
        if (!paid.Ok) { p.Note("P2 Einkauf aller Abteilungen nicht ausführbar", $"{where} · {paid.Message}"); return; }  // ↳ Meldet gegebenenfalls „Einkauf aller Abteilungen nicht ausführbar“.
        var fetched = x.CollectGoods();  // ↳ Beginnt die Warenabholung.
        Drain(x);  // ↳ Wartet die laufende Handlung ab.
        for (int i = 0; i < 6 && x.PendingPurchase != null; i++) { x.CollectGoods(); Drain(x); }  // ↳ Holt noch ausstehende Teilladungen ab.
        p.Bought += lines.Count;  // ↳ Zählt jede eingekaufte Warenart.
        p.Say($"{where} · Einkauf · {string.Join(", ", lines.Select(l => l.Key))} · {quote.Cost} € · {fetched.Message}");  // ↳ Gibt die beobachteten Werte im Kurzlauf aus.
        if (x.F.Money != cash - quote.Cost) p.Note("P0 Einkauf nicht genau einmal gebucht", $"{where} · {cash} − {quote.Cost} ≠ {x.F.Money} €");  // ↳ Meldet gegebenenfalls „Einkauf nicht genau einmal gebucht“.
        if (x.PendingPurchase != null) p.Note("P2 Einkauf nicht vollständig abgeholt", $"{where} · {fetched.Message}");  // ↳ Meldet gegebenenfalls „Einkauf nicht vollständig abgeholt“.
        if (Json(x.S.Lots.Select(l => (l.K, l.Q, l.N)).Order().ToArray()) != goods)  // ↳ Vergleicht die verkäuflichen Chargen vor und nach dem Ladenkauf.
            p.Note("P0 Fachmarktartikel wird zu verkäuflicher Ware", $"{where} · {string.Join(", ", lines.Select(l => l.Key))}");  // ↳ Meldet gegebenenfalls „Fachmarktartikel wird zu verkäuflicher Ware“.
    }  // ↳ Ende von Resold.
    static List<string> ResaleCases()  // ↳ Prüft die Kostenuntergrenze auch bei getrennten Belegen.
    {  // ↳ Beginn von ResaleCases.
        var notes = new List<string>();  // ↳ Sammelt unerwartete Ergebnisse der Gegenproben.
        decimal pump = Valley.RecoveryPrice("pump", Spec.All["pump"].Price);  // ↳ Nutzt den Rückkauf der Pumpe als Vergleichswert.
        if (Valley.SalvageGain("pump", pump * 2, 12)) notes.Add("P0 Rückkaufschutz meldet teures Material");  // ↳ Erwartet bei teurem Material keinen Befund.
        // Material knapp über dem Rückkaufpreis: zum Listenpreis kein Gewinn, am Angebotstag schon.
        if (!Valley.SalvageGain("pump", pump + 1, 1)) notes.Add("P0 Rückkaufschutz übersieht den Nachlass am Angebotstag");  // ↳ Wählt einen erst durch den Nachlass zu günstigen Materialpreis.
        // Gerade so teuer, dass der Nachlass allein nicht reicht, aber mit einem halben Cent Rundung je Stück schon.
        decimal edge = (pump + .05m) * 100 / (100 - Valley.MaxReductionFor(SupplyKind.Bauteile));  // ↳ Setzt den rabattierten Preis fünf Cent über den Rückkauf.
        if (Valley.SalvageGain("pump", edge, 1)) notes.Add("P0 Rückkaufschutz meldet Material über dem Rückkauf");  // ↳ Erwartet bei nur einem Teil keinen Gewinn.
        if (!Valley.SalvageGain("pump", edge, 10)) notes.Add("P0 Rückkaufschutz übersieht die Rundung je Stück");  // ↳ Prüft die Rundungsgrenze bei zehn Teilen.
        if (Profit(100m, 99.99m) != "") notes.Add("P0 Rückverkaufsprobe meldet einen Verlust");  // ↳ Akzeptiert einen Verlust von einem Cent.
        if (Profit(100m, 100m) == "" || Profit(100m, 100.01m) == "") notes.Add("P0 Rückverkaufsprobe übersieht einen Weg ohne Kosten");  // ↳ Verlangt die Erkennung von Gleichstand und Gewinn.
        return notes;  // ↳ Liefert die Fehler der Gegenproben.
    }  // ↳ Ende von ResaleCases.

    // Kauf und sofortiger Weiterverkauf, wirklich gespielt: das Material jedes Baus mit Bauanleitung kaufen, abholen,
    // selbst montieren und den fertigen Bau ans Dorf verkaufen, dazu einen Leuchtenbausatz kaufen, die Leuchte aufstellen
    // und verkaufen. Läuft auf dem Hof am Angebotstag mit dem größten Nachlass auf Bauteile, denn günstiger kauft
    // kein Hof ein. Jeder Weg muss Geld kosten.
    internal static string Profit(decimal start, decimal end) => end < start ? "" : $"vorher {start} €, nachher {end} €";  // ↳ Meldet einen Rückverkauf ohne Geldverlust.
    // Der nächste freie Platz für einen Bau, von innen nach außen gesucht wie von Hand.
    static bool Spot(Func<Cell, Result> place)  // ↳ Sucht einen geeigneten Bauplatz über den regulären Baubefehl.
    {  // ↳ Beginn von Spot.
        var cells = from x in Enumerable.Range(-9, 19) from z in Enumerable.Range(1, 12) orderby Math.Abs(x) + z, x, z select new Cell(x, z);  // ↳ Ordnet mögliche Bauplätze im Prüffeld.
        foreach (var cell in cells)  // ↳ Probiert die Bauplätze nacheinander.
            if (place(cell).Ok) return true;  // ↳ Beendet die Suche nach erfolgreichem Bau.
        return false;  // ↳ Meldet einen fehlenden Platz.
    }  // ↳ Ende von Spot.
    // ---------------------------------------------------------------------------------------------------------------
    // Weidetiere (BP-052.02, 052.04, 054.01, 048.02): Tiere und Heu kaufen, Tränke, Pflege, Ausmisten, Schur, Melken,
    // Kompost, Abgabe sowie Spinnen, Käsen und Joghurt im Landhaus. Jede Vorschau bleibt ohne Wirkung und gleich, dieselbe
    // Arbeit auf zwei geladenen Kopien führt zum selben Hof, Tiere, Heu, Lab und Salz sowie Kultur und Gläser werden genau
    // einmal bezahlt. Ware entsteht nur aus Schur und Melken und wandelt sich beim Spinnen, Käsen und Joghurt im festen
    // Verhältnis, Kompost nur aus reifem Mist. Eine Abgabe bringt kein Geld, und der Offenstall hat keinen Rückkauf.
    // Rinder (BP-051.03) stehen in einem zweiten Offenstall mit Weidetränke: Die Weidetränke am ersten Stall verlässt die
    // Kasse genau einmal, Kuhmilch entsteht nur beim Melken der Kuh.
    static void Grazers(Probe p)  // ↳ Ein Offenstall mit Schaf und Ziege und einer mit Kuh auf dem Vergleichshof.
    {  // ↳ Beginn von Grazers.
        int notes = p.Notes.Count;  // ↳ Befunde vor diesem Vorgang.
        var v = Farm(day: 12);  // ↳ Der gewohnte Prüfhof mit 3.000 €, spät genug für reifen Mist.
        if (!Spot(c => v.Build(Pasture.Kind, c))) throw new InvalidOperationException("Preisschutz · kein Platz für den Offenstall");  // ↳ Ohne Stall keine Probe.
        int id = v.S.Sites.Last(x => x.Kind == Pasture.Kind).Id, home = v.Home.Id;  // ↳ Offenstall und Landhaus.
        if (!Spot(c => v.Build(Pasture.Kind, c))) throw new InvalidOperationException("Preisschutz · kein Platz für den Rinderstall");  // ↳ Zweiter Offenstall für die Kuh (BP-051.03).
        int byre = v.S.Sites.Last(x => x.Kind == Pasture.Kind).Id;  // ↳ Der Stall mit Weidetränke.
        void Run(string tool, string key = "", int grade = 0, int units = 0, int site = 0)  // ↳ Eine Arbeit über den regulären Befehl bis zum Ende.
        {  // ↳ Beginn von Run.
            var done = v.Herding(site == 0 ? id : site, tool, key, grade, units);  // ↳ Vormerken wie im Fenster.
            if (!done.Ok) throw new InvalidOperationException("Preisschutz · Weidetiere · " + tool + " · " + done.Message);  // ↳ Der Aufbau muss gelingen.
            Drain(v);  // ↳ Weg und Arbeit abschließen.
        }  // ↳ Ende von Run.
        Run("pas_buy", "schaf"); Run("pas_buy", "ziege"); Run("pas_hay", units: Pasture.MaxBales);  // ↳ Zwei Tiere und vier Ballen über die Arbeiten.
        Run("pas_trough", site: byre); Run("pas_buy", "rind", site: byre);  // ↳ Weidetränke und Hauskuh im zweiten Stall, zwei Plätze bleiben frei.
        var herd = v.HerdAt(id)!; var pasture = v.S.Pasture!;  // ↳ Tiergruppe und Zähler.
        herd.Animals[0].Wool = 1200; herd.Animals[1].Udder = 2 * Pasture.MilkUnit;  // ↳ Vlies und Euter wie nach einigen Wochen.
        Run("pas_shear"); Run("pas_milk");  // ↳ Wolle und Milch für die Verarbeitung ins Lager.
        herd.Animals[0].Wool = 1200; herd.Animals[1].Udder = 2 * Pasture.MilkUnit;  // ↳ Erneut volles Vlies und Euter für die Proben.
        v.HerdAt(byre)!.Animals[0].Udder = 6 * Pasture.MilkUnit;  // ↳ Sechs Liter im Euter der Kuh.
        herd.Dung += 9000; pasture.DungMade += 9000;  // ↳ Verschmutzte Einstreu, als angefallener Mist gebucht.
        pasture.Heap.Insert(0, new ManureLot(8000, v.F.Day - Pasture.RipeNights)); pasture.DungMade += 8000; pasture.DungMucked += 8000; pasture.HeapIn += 8000;  // ↳ Reifer Mist für zwei Kompostgaben.
        herd.Trough = 0; v = Load(Save(v));  // ↳ Leere Tränke, danach ein gültiger geladener Spielstand.
        int wool = v.S.Lots.Single(l => l.K == "wolle").Q, milk = v.S.Lots.Single(l => l.K == "milch").Q;  // ↳ Güte der Zutaten im Lager.
        int goat = v.HerdAt(id)!.Animals.Single(a => a.Kind == "ziege").Id;  // ↳ Die Ziege für die Abgabe.
        (string Name, string Tool, string Key, int Grade, int Units, int Site)[] works = [  // ↳ Alle Arbeiten mit Ziel und Angaben.
            .. Pasture.Offers.Select(o => (o.Female + " kaufen", "pas_buy", o.Breed ?? o.Key, 0, 0, Pasture.Thirsty(o) ? byre : id)),  // ↳ Tierkäufe jeder Art und jeder Rasse aus rasse.json (BP-051.03), Rinder an der Weidetränke, beide Ställe haben zwei Plätze frei.
            ("Weidetränke", "pas_trough", "", 0, 0, id), ("Kuh melken", "pas_milk", "", 0, 0, byre),  // ↳ Weidetränke am ersten Stall und Kuhmilch aus dem zweiten (BP-051.03).
            ("Heuballen", "pas_hay", "", 0, 1, id),  // ↳ Heukauf.
            ("Heuvorrat", "pas_hay", "", 0, Pasture.MaxBales, id), ("Tränke", "pas_water", "", 0, 0, id), ("Pflege", "pas_care", "", 0, 0, id),  // ↳ Versorgung.
            ("Ausmisten", "pas_muck", "", 0, 0, id), ("Schur", "pas_shear", "", 0, 0, id), ("Melken", "pas_milk", "", 0, 0, id),  // ↳ Einstreu und Ertrag.
            ("Kompost", "pas_compost", "", 0, 0, id), ("Abgabe", "pas_give", goat.ToString(System.Globalization.CultureInfo.InvariantCulture), 0, 0, id),  // ↳ Mist und Abgabe.
            ("Spinnen", "pas_spin", "", wool, 1, home), ("Käsen", "pas_cheese", "", milk, 1, home), ("Joghurt", "pas_yogurt", "", milk, 1, home)];  // ↳ Verarbeitung im Landhaus.
        Previewed(p, v, "Weidetiere", works.Select(w => (w.Name, (Func<Valley, object?>)(x => x.PreviewHerding(w.Site, w.Tool, w.Key, w.Grade, w.Units))))  // ↳ Alle Vorschauen.
            .Append(("Stallansicht", x => x.ViewFold(id))));  // ↳ Die Ansicht im Fenster.
        Reloaded(p, v, "Weidetiere", works.Select(w => (w.Name, (Func<Valley, Result>)(x => x.Herding(w.Site, w.Tool, w.Key, w.Grade, w.Units)))));  // ↳ Dieselben Arbeiten auf geladenen Kopien.
        foreach (var w in works)  // ↳ Jede Arbeit auf eigener Kopie.
        {  // ↳ Beginn von Schleife.
            var x = Load(Save(v)); decimal cash = x.F.Money; int units = Units(x), compost = x.F.Items["compost"], animals = x.S.Pasture!.Animals;  // ↳ Kasse, Ware, Kompost und Tiere vorher.
            var quote = x.PreviewHerding(w.Site, w.Tool, w.Key, w.Grade, w.Units);  // ↳ Angebot der Vorschau.
            p.Bought++;  // ↳ Zählt den geprüften Weg.
            if (!quote.Ok || !x.Herding(w.Site, w.Tool, w.Key, w.Grade, w.Units).Ok) { p.Note("P0 Weidetiere lehnen eine gültige Arbeit ab", $"{w.Name} · {quote.Problem}"); continue; }  // ↳ Jede Arbeit ist hier zulässig.
            Drain(x);  // ↳ Arbeit und Heimweg abschließen.
            if (x.F.Money != cash - quote.Cost) p.Note("P0 Weidetiere buchen nicht genau den Vorschaubetrag", $"{w.Name} · {cash} € − {quote.Cost} € ≠ {x.F.Money} €");  // ↳ Genau einmal bezahlt, die Abgabe bringt nichts.
            int made = w.Tool switch { "pas_shear" or "pas_milk" => quote.Units, "pas_spin" or "pas_cheese" or "pas_yogurt" => quote.Units - quote.Amount, _ => 0 };  // ↳ Ware nur aus Ertrag und Verarbeitung.
            if (Units(x) != units + made) p.Note("P0 Weidetiere vermehren oder verlieren Ware", $"{w.Name} · {units} + {made} ≠ {Units(x)}");  // ↳ Genau die angekündigte Menge.
            int gained = w.Tool == "pas_compost" ? quote.Units : 0;  // ↳ Kompost nur aus reifem Mist.
            if (x.F.Items["compost"] != compost + gained) p.Note("P0 Weidetiere erzeugen Kompost ohne Mist", $"{w.Name} · {compost} + {gained} ≠ {x.F.Items["compost"]}");  // ↳ Gaben wie angekündigt.
            int moved = w.Tool switch { "pas_buy" => 1, "pas_give" => -1, _ => 0 };  // ↳ Nur Kauf und Abgabe ändern den Bestand.
            if (x.S.Pasture!.Animals != animals + moved) p.Note("P0 Weidetiere ändern den Tierbestand", $"{w.Name} · {animals} + {moved} ≠ {x.S.Pasture.Animals}");  // ↳ Kein Tier entsteht oder verschwindet nebenbei.
            if (Consistent(x) is { Length: > 0 } broken) p.Note("P0 Ware der Weidetiere ohne eindeutige Charge", $"{w.Name} · {broken}");  // ↳ Chargen und Lager stimmen.
        }  // ↳ Ende von Schleife.
        p.Bought++;  // ↳ Zählt den Rückkaufweg.
        if (v.Buyback(id).Ok) p.Note("P0 Offenstall hat einen Rückkauf", "Stall mit Tieren");  // ↳ Der Stall bringt beim Abbau kein Geld.
        p.Bought++;  // ↳ Zählt den Rückkaufweg des Rinderstalls.
        if (v.Buyback(byre).Ok) p.Note("P0 Offenstall mit Weidetränke hat einen Rückkauf", "Stall mit Kuh");  // ↳ Auch die Weidetränke bringt kein Geld zurück (BP-051.03).
        if (p.Notes.Count == notes)  // ↳ Nur ohne neuen Befund melden.
            Console.WriteLine($"OK WEIDETIERE IM PREISSCHUTZ · {works.Length + 1} Vorschauen ohne Wirkung, {works.Length} Arbeiten nach Laden gleich, Tiere, Heu, Weidetränke, Lab und Salz sowie Kultur und Gläser genau einmal bezahlt, Ware nur aus Schur, Melken von Ziege und Kuh, Spinnen, Käsen und Joghurt, Kompost nur aus reifem Mist, Abgabe ohne Erlös, kein Rückkauf des Offenstalls");  // ↳ Eigener Nachweis im Preisschutzlauf.
    }  // ↳ Ende von Grazers.

    // Hühnerstall mit Haushuhn und Hühnerrassen (BP-051.03): Jeder Tierkauf läuft über den regulären Stallgang, bucht genau den
    // Preis der Rasse, bleibt nach Laden gleich und bringt genau ein Tier der gewählten Rasse. Fremde Schlüssel kaufen nichts.
    static void Hens(Probe p)  // ↳ Ein Hühnerstall auf dem Vergleichshof.
    {  // ↳ Beginn von Hens.
        int notes = p.Notes.Count;  // ↳ Befunde vor diesem Vorgang.
        var v = Farm();  // ↳ Der gewohnte Prüfhof.
        if (!Spot(c => v.Build("coop", c))) throw new InvalidOperationException("Preisschutz · kein Platz für den Hühnerstall");  // ↳ Ohne Stall keine Probe.
        int id = v.S.Sites.Last(x => x.Kind == "coop").Id;  // ↳ Der neue Stall.
        var works = Flock.Hens.SelectMany(h => new[] { (Name: h.Name + " Henne", Action: "hen", h.Key, Price: h.Price), (Name: h.Name + " Hahn", Action: "rooster", h.Key, Price: h.Male) }).ToArray();  // ↳ Henne und Hahn je Rasse.
        Reloaded(p, v, "Hühnerstall", works.Select(w => (w.Name, (Func<Valley, Result>)(x => x.Poultry(id, w.Action, w.Key)))));  // ↳ Dieselben Käufe auf zwei geladenen Kopien.
        foreach (var w in works)  // ↳ Jeder Kauf auf eigener Kopie.
        {  // ↳ Beginn von Schleife.
            var x = Load(Save(v)); decimal cash = x.F.Money; var flock = x.S.Flocks.Single(c => c.Id == id); int birds = flock.Birds.Count;  // ↳ Kasse und Tiere vorher.
            p.Bought++;  // ↳ Zählt den geprüften Weg.
            if (!x.Poultry(id, w.Action, w.Key).Ok) { p.Note("P0 Hühnerstall lehnt einen gültigen Tierkauf ab", w.Name); continue; }  // ↳ Jeder Kauf ist hier zulässig.
            Drain(x);  // ↳ Weg und Kauf abschließen.
            if (x.F.Money != cash - w.Price) p.Note("P0 Hühnerstall bucht nicht genau den Tierpreis", $"{w.Name} · {cash} € − {w.Price} € ≠ {x.F.Money} €");  // ↳ Genau einmal der Preis der Rasse.
            if (flock.Birds.Count != birds + 1 || flock.Birds[^1].Breed != (w.Key == "" ? null : w.Key)) p.Note("P0 Hühnerstall ändert den Tierbestand", w.Name);  // ↳ Genau ein Tier der gewählten Rasse.
        }  // ↳ Ende von Schleife.
        foreach (var key in new[] { "hoehe", "wald", "huhn", "Vorwerk" })  // ↳ Rind, Ziege, Tierart und falsche Schreibweise.
        {  // ↳ Beginn von Schleife.
            p.Bought++;  // ↳ Zählt den Gegenweg.
            if (v.PoultryCheck(id, "hen", key).Ok) p.Note("P0 Hühnerstall kauft ein fremdes Tier", key);  // ↳ Nur bekannte Hühnerrassen.
        }  // ↳ Ende von Schleife.
        if (p.Notes.Count == notes)  // ↳ Nur ohne neuen Befund melden.
            Console.WriteLine($"OK HÜHNERRASSEN IM PREISSCHUTZ · {works.Length} Tierkäufe nach Laden gleich und genau zum Preis der Rasse gebucht, je ein Tier der gewählten Rasse, 4 fremde Schlüssel abgelehnt");  // ↳ Eigener Nachweis im Preisschutzlauf.
    }  // ↳ Ende von Hens.

    static void Fetch(Valley x)  // ↳ Holt das gekaufte Baumaterial vollständig ab.
    {  // ↳ Beginn von Fetch.
        x.CollectGoods(repeat: false);  // ↳ Beginnt mit einer einzelnen Abholung.
        Drain(x);  // ↳ Wartet die laufende Handlung ab.
        for (int i = 0; i < 6 && x.PendingPurchase != null; i++) { x.CollectGoods(); Drain(x); }  // ↳ Holt noch ausstehende Teilladungen ab.
    }  // ↳ Ende von Fetch.
    static void Salvaged(Probe p, Valley v, string where)  // ↳ Verfolgt den echten Materialkauf bis zum Rückverkauf.
    {  // ↳ Beginn von Salvaged.
        // Gewächshaus und Schuppen laufen ein zweites Mal als weiteres Haus ihrer Art: Die Baugebühr (BP-014.06) wird beim
        // Abstecken fällig und der Rückkauf erstattet sie nicht.
        // Der Prüfhof hat seit BP-045.06 schon ein Gewächshaus. Dessen erster Durchlauf ist deshalb bereits ein weiteres Haus.
        var plans = Valley.Library.Construction.Plans.Keys.Order(StringComparer.Ordinal).Select(k => (Kind: k, Fee: false));  // ↳ Jeder Eigenbau auf dem Hof, wie er steht.
        foreach (var (kind, fee) in plans.Concat(Valley.FeeKinds.Select(k => (Kind: k, Fee: true))).Append(("lamp", false)))  // ↳ Prüft alle Eigenbauten, weitere Häuser mit Gebühr und zuletzt den Leuchtenbausatz.
        {  // ↳ Beginn von Schleife.
            var x = Load(Save(v));  // ↳ Lädt eine unabhängige Hofkopie.
            if (fee && !Spot(c => x.Build(kind, c))) { p.Note("P2 Kein Bauplatz für das erste Haus", $"{where} · {kind}"); continue; }  // ↳ Das erste Haus derselben Art steht schon.
            decimal start = x.F.Money;  // ↳ Merkt die Hofkasse vor dem Geschäft, beim weiteren Haus nach dem ersten.
            int id;  // ↳ Merkt die spätere Kennung des Rückkaufobjekts.
            string bought;  // ↳ Hält die tatsächlichen Einkaufskosten für die Ausgabe bereit.
            if (kind == "lamp")  // ↳ Behandelt die Leuchte als fertigen Bausatz.
            {  // ↳ Beginn von Bedingung.
                var kit = x.QuoteBasket([new("lamp", 1)]);  // ↳ Erfragt die Kosten eines einzelnen Leuchtenbausatzes.
                if (kit.Block != "" || !x.Checkout(kit).Ok) { p.Note("P2 Leuchtenbausatz nicht kaufbar", $"{where} · {kit.Block}"); continue; }  // ↳ Meldet gegebenenfalls „Leuchtenbausatz nicht kaufbar“.
                Fetch(x);  // ↳ Holt die bezahlten Waren ab.
                if (x.InStore("lamp") < 1 || !Spot(c => x.Build("lamp", c))) { p.Note("P2 Leuchte aus dem Bausatz nicht aufstellbar", where); continue; }  // ↳ Meldet gegebenenfalls „Leuchte aus dem Bausatz nicht aufstellbar“.
                id = x.S.Sites.Where(s => s.Kind == "lamp" && s.Owner == 0).Max(s => s.Id);  // ↳ Wählt die zuletzt errichtete eigene Leuchte.
                bought = $"Bausatz {kit.Cost} €";  // ↳ Merkt den bezahlten Bausatzpreis.
            }  // ↳ Ende von Bedingung.
            else  // ↳ Prüft den verbleibenden Fall.
            {  // ↳ Beginn von Bedingung.
                decimal staked = x.F.Money;  // ↳ Kasse unmittelbar vor dem Abstecken.
                int before = x.SameKind(kind);  // ↳ Häuser derselben Art, die schon stehen oder abgesteckt sind.
                if (!Spot(c => x.Stake(new Site(0, kind, c, 0, 0)))) { p.Note("P2 Kein Bauplatz für den Eigenbau", $"{where} · {kind}"); continue; }  // ↳ Meldet gegebenenfalls „Kein Bauplatz für den Eigenbau“.
                id = x.S.Sites.Single(s => s.Kind == "yard").Id;  // ↳ Ermittelt die neue Baustelle.
                decimal charged = staked - x.F.Money;  // ↳ Beim Abstecken gebuchter Betrag.
                if (charged != x.BuildFee(kind, id) || fee && charged <= 0 || before == 0 && charged != 0) p.Note("P1 Baugebühr beim Abstecken falsch gebucht", $"{where} · {kind} · {charged} €");  // ↳ Nur ein weiteres Haus kostet beim Abstecken, und zwar genau die Gebühr. Das erste Haus einer Art bleibt frei.
                var parts = x.QuoteForSite(id, x.ShoppingFor(id));  // ↳ Erfragt genau das noch fehlende Material.
                if (parts.Block != "" || !x.Checkout(parts).Ok) { p.Note("P2 Material nicht kaufbar", $"{where} · {kind} · {parts.Block}"); continue; }  // ↳ Meldet gegebenenfalls „Material nicht kaufbar“.
                Fetch(x);  // ↳ Holt die bezahlten Waren ab.
                x.Assemble(id);  // ↳ Beauftragt die Montage des Eigenbaus.
                Drain(x);  // ↳ Wartet die laufende Handlung ab.
                if (x.By(id)?.Kind != kind) { p.Note("P2 Eigenbau nicht fertig montiert", $"{where} · {kind} · {x.ConstructionPlan(x.By(id)!).Block}"); continue; }  // ↳ Meldet gegebenenfalls „Eigenbau nicht fertig montiert“.
                bought = charged > 0 ? $"Baugebühr {charged} € und Material {parts.Cost} €" : $"Material {parts.Cost} €";  // ↳ Merkt Gebühr und Materialpreis, die Gebühr nur, wenn sie anfiel.
            }  // ↳ Ende von Bedingung.
            var offer = x.Buyback(id);  // ↳ Holt das Rückkaufangebot des Dorfes ein.
            var sold = x.SellParts(offer);  // ↳ Bestätigt den angebotenen Rückkauf.
            p.Bought++;  // ↳ Zählt den geprüften Kaufweg.
            p.Say($"{where} · Kauf und Rückverkauf · {kind}{(fee ? " als weiteres Haus" : "")} · {bought} · {(sold.Ok ? $"Rückkauf {offer.Price} €" : sold.Message)} · Saldo {x.F.Money - start} €");  // ↳ Gibt die beobachteten Werte im Kurzlauf aus.
            if (!sold.Ok) p.Note("P2 Rückkauf des Eigenbaus nicht ausführbar", $"{where} · {kind} · {sold.Message}");  // ↳ Meldet gegebenenfalls „Rückkauf des Eigenbaus nicht ausführbar“.
            else if (Profit(start, x.F.Money) is { Length: > 0 } gain) p.Note("P0 Kauf und Rückverkauf bringt Gewinn", $"{where} · {kind} · {gain}");  // ↳ Meldet gegebenenfalls „Kauf und Rückverkauf bringt Gewinn“.
        }  // ↳ Ende von Schleife.
    }  // ↳ Ende von Salvaged.

    // Einbauten (BP-021.32): Schuppen aufstellen, die Teile aller Einbauten kaufen, einbauen, ausbauen und den Schuppen
    // zurückverkaufen. Ein- und Ausbau buchen kein Geld, ein Haus mit Einbauten ist nicht verkäuflich und Bauteile sind vom
    // Umtausch ausgeschlossen. Der ganze Weg muss Geld kosten, auch am Tag mit dem größten Bauteilnachlass.
    static void Outfitted(Probe p, Valley v, string where)  // ↳ Verfolgt Kauf, Einbau, Ausbau und Rückverkauf.
    {  // ↳ Beginn von Outfitted.
        var x = Load(Save(v));  // ↳ Lädt eine unabhängige Hofkopie.
        decimal start = x.F.Money;  // ↳ Merkt die Hofkasse vor dem Schuppen.
        int id = x.F.Next;  // ↳ Kennung des neuen Schuppens.
        if (!Spot(c => x.Build("shed", c))) { p.Note("P2 Kein Bauplatz für den Schuppen mit Einbauten", where); return; }  // ↳ Stellt den Schuppen über den regulären Baubefehl auf.
        int pump = x.Pump?.Id ?? x.F.Next;  // ↳ Vorhandene Regenstation oder die nächste Kennung.
        if (x.Pump == null && !Spot(c => x.Build("pump", c))) { p.Note("P2 Kein Bauplatz für die Regenstation mit Zisterne", where); return; }  // ↳ Die Zisterne braucht eine Station.
        int Host(string fit) => Valley.FittingHosts(fit).Contains("pump") ? pump : id;  // ↳ Jeder Einbau an seiner Hausart.
        var lines = Valley.Library.Construction.Fittings.Values.SelectMany(f => f.Parts).GroupBy(e => e.Key, StringComparer.Ordinal)  // ↳ Teile aller Einbauten, je Art zusammengefasst.
            .Select(g => new BasketLine(g.Key, g.Sum(e => e.Value))).ToList();  // ↳ Eine Zeile je Bauteil.
        var basket = x.QuoteBasket(lines);  // ↳ Erfragt die Teile im Fachmarkt.
        if (basket.Block != "" || !x.Checkout(basket).Ok) { p.Note("P2 Teile für Einbauten nicht kaufbar", $"{where} · {basket.Block}"); return; }  // ↳ Meldet einen gesperrten Einkauf.
        Fetch(x);  // ↳ Holt die bezahlten Teile ab.
        decimal paid = x.F.Money;  // ↳ Kasse nach Schuppen und Teilen.
        foreach (var fit in Valley.FittingIds)  // ↳ Baut jeden Einbau einmal ein.
        {  // ↳ Beginn von Schleife.
            var r = x.Fit(Host(fit), fit);  // ↳ Plant den Einbau wie im Weltmenü.
            if (!r.Ok) { p.Note("P2 Einbau nicht ausführbar", $"{where} · {fit} · {r.Message}"); return; }  // ↳ Meldet einen gesperrten Einbau.
            Drain(x);  // ↳ Wartet die Montage ab.
        }  // ↳ Ende von Schleife.
        if (x.F.Money != paid) p.Note("P0 Einbau bucht Geld", $"{where} · {paid - x.F.Money} €");  // ↳ Der Einbau verbraucht nur Teile.
        if (x.Buyback(id).Ok || x.Buyback(pump).Ok) p.Note("P0 Haus mit Einbauten verkäuflich", where);  // ↳ Erst ausbauen, dann verkaufen.
        if (x.QuoteReturn(lines).Block == "") p.Note("P0 Bauteile für Einbauten zurückgebbar", where);  // ↳ Bauteile bleiben auf dem Hof.
        foreach (var fit in Valley.FittingIds)  // ↳ Baut jeden Einbau wieder aus.
        {  // ↳ Beginn von Schleife.
            var r = x.Fit(Host(fit), fit, true);  // ↳ Plant den Ausbau wie im Weltmenü.
            if (!r.Ok) { p.Note("P2 Ausbau nicht ausführbar", $"{where} · {fit} · {r.Message}"); return; }  // ↳ Meldet einen gesperrten Ausbau.
            Drain(x);  // ↳ Wartet den Ausbau ab.
        }  // ↳ Ende von Schleife.
        if (x.F.Money != paid) p.Note("P0 Ausbau bucht Geld", $"{where} · {x.F.Money - paid} €");  // ↳ Die Teile kommen ohne Erlös zurück ins Hauslager.
        var offer = x.Buyback(id);  // ↳ Holt das Rückkaufangebot des Dorfes ein.
        var sold = x.SellParts(offer);  // ↳ Verkauft den leeren Schuppen.
        p.Bought++;  // ↳ Zählt den geprüften Kaufweg.
        p.Say($"{where} · Einbauten · Häuser und Teile {start - paid} € · {(sold.Ok ? $"Rückkauf {offer.Price} €" : sold.Message)} · Saldo {x.F.Money - start} €");  // ↳ Gibt die beobachteten Werte im Kurzlauf aus.
        if (!sold.Ok) p.Note("P2 Rückkauf nach dem Ausbau nicht ausführbar", $"{where} · {sold.Message}");  // ↳ Der leere Schuppen bleibt verkäuflich.
        else if (Profit(start, x.F.Money) is { Length: > 0 } gain) p.Note("P0 Einbau und Rückverkauf bringt Gewinn", $"{where} · {gain}");  // ↳ Jeder Weg muss Geld kosten.
    }  // ↳ Ende von Outfitted.

    // Eigenheim (BP-021.25 bis 021.27): Der Kostenvoranschlag bleibt beim Ansehen ohne Wirkung, gilt nach dem Laden gleich,
    // verfällt über Mitternacht und mit jeder Änderung der Kasse. Der Bau bucht genau den Voranschlag, derselbe Entwurf bucht
    // kein zweites Mal, und der Abbau bringt kein Geld zurück. Dachform (BP-021.33): Ein Satteldach bucht genau Deckung und
    // Giebel des Voranschlags, der Voranschlag einer anderen Neigung baut nicht, der Rückweg zum Walmdach bringt nichts zurück.
    static void Housed(Probe p, Valley v, string where)  // ↳ Verfolgt Voranschlag, Bau, Wiederholung und Abbau des Eigenheims.
    {  // ↳ Beginn von Housed.
        if (HouseTests.Lot(v) is not { } lot) { p.Note("P2 Kein Bauplatz für das Eigenheim", where); return; }  // ↳ Freie, ebene Lage auf eigenem Land.
        var plan = HouseTests.TwoRooms(lot);  // ↳ Zwei Räume mit Haustür, Innentür und Fenster.
        Previewed(p, v, where + " Eigenheim", [("Hausbau", x => x.QuoteHome(plan))]);  // ↳ Der Voranschlag ändert nichts und bleibt gleich.
        Reloaded(p, v, where + " Eigenheim", [("Hausbau", x => x.BuildHome(plan, x.QuoteHome(plan)))]);  // ↳ Der Bau verläuft auf zwei geladenen Kopien gleich.
        Overnight(p, v, where + " Eigenheim", [("Hausbau", x => x.QuoteHome(plan), (x, q) => x.BuildHome(plan, (HomeQuote)q!))]);  // ↳ Ein Voranschlag vom Vorabend baut nicht.
        var x = Load(Save(v));  // ↳ Lädt eine unabhängige Hofkopie.
        decimal start = x.F.Money;  // ↳ Merkt die Hofkasse vor dem Bau.
        var quote = x.QuoteHome(plan);  // ↳ Voranschlag vor der Änderung der Kasse.
        x.F.Money += 1;  // ↳ Die Kasse ändert sich nach dem Voranschlag.
        string before = State(x);  // ↳ Hofzustand vor dem Versuch mit dem alten Voranschlag.
        var stale = x.BuildHome(plan, quote);  // ↳ Versucht den Bau mit dem veralteten Voranschlag.
        if (stale.Ok) p.Note("P0 Veralteter Kostenvoranschlag angenommen", where);  // ↳ Ein alter Voranschlag darf nie bauen.
        else if (State(x) != before) p.Note("P1 Abgelehnter Hausbau bucht", where);  // ↳ Die Ablehnung lässt den Hof unverändert.
        x.F.Money -= 1;  // ↳ Stellt die Kasse wieder her.
        var fresh = x.QuoteHome(plan);  // ↳ Frischer Voranschlag.
        var built = x.BuildHome(plan, fresh);  // ↳ Baut das Haus.
        p.Bought++;  // ↳ Zählt den geprüften Kaufweg.
        if (!built.Ok) { p.Note("P2 Hausbau nicht ausführbar", $"{where} · {built.Message}"); return; }  // ↳ Meldet einen gesperrten Bau.
        if (start - x.F.Money != fresh.Cost) p.Note("P0 Hausbau bucht anderen Betrag", $"{where} · zugesagt {fresh.Cost} €, gebucht {start - x.F.Money} €");  // ↳ Genau der Voranschlag.
        decimal paid = x.F.Money;  // ↳ Kasse nach dem Bau.
        if (x.BuildHome(plan, x.QuoteHome(plan)).Ok || x.F.Money != paid) p.Note("P0 Derselbe Entwurf bucht zweimal", where);  // ↳ Ein gebautes Haus kostet kein zweites Mal.
        var gabled = plan.WithRoofForm("sattel").WithPitch(2);  // ↳ Satteldach mit 45° auf demselben Grundriss (BP-021.33).
        Previewed(p, x, where + " Dachform", [("Dachform", y => y.QuoteHome(gabled))]);  // ↳ Der Voranschlag für Deckung und Giebel ändert nichts.
        var roofQuote = x.QuoteHome(gabled);  // ↳ Voranschlag für das neue Dach.
        string unroofed = State(x);  // ↳ Hofzustand vor dem Versuch mit einer anderen Neigung.
        if (x.BuildHome(gabled.WithPitch(0), roofQuote).Ok) p.Note("P0 Voranschlag einer anderen Dachneigung angenommen", where);  // ↳ Der Voranschlag gilt nur für seinen Entwurf.
        else if (State(x) != unroofed) p.Note("P1 Abgelehnte Dachform bucht", where);  // ↳ Die Ablehnung lässt den Hof unverändert.
        var reroofed = x.BuildHome(gabled, roofQuote);  // ↳ Deckt das Dach neu und mauert die Giebel.
        p.Bought++;  // ↳ Zählt den geprüften Weg der Dachform.
        if (!reroofed.Ok) p.Note("P2 Neue Dachform nicht ausführbar", $"{where} · {reroofed.Message}");  // ↳ Meldet ein gesperrtes Dach.
        else if (paid - x.F.Money != roofQuote.Cost || roofQuote.Bill.GableArea <= 0) p.Note("P0 Dachform bucht anderen Betrag", $"{where} · zugesagt {roofQuote.Cost} €, gebucht {paid - x.F.Money} €");  // ↳ Genau der Voranschlag mit Giebeln.
        decimal gabledMoney = x.F.Money;  // ↳ Kasse nach dem neuen Dach.
        var hipQuote = x.QuoteHome(plan);var hipped = x.BuildHome(plan, hipQuote);  // ↳ Zurück zum Walmdach.
        if (hipped.Ok && (gabledMoney - x.F.Money != hipQuote.Cost || hipQuote.Bill.GableCost != 0)) p.Note("P0 Rückbau der Giebel bucht anderen Betrag", $"{where} · zugesagt {hipQuote.Cost} €, gebucht {gabledMoney - x.F.Money} €");  // ↳ Nur die neue Deckung, kein Erlös für Giebel.
        paid = x.F.Money;  // ↳ Kasse vor dem Abbau.
        var gone = x.Dismantle(x.OwnHouse!.Id);  // ↳ Baut das Haus wieder ab.
        p.Say($"{where} · Eigenheim · Bau {fresh.Cost} € · {(gone.Ok ? "Abbau ohne Erlös" : gone.Message)} · Saldo {x.F.Money - start} €");  // ↳ Gibt die beobachteten Werte im Kurzlauf aus.
        if (!gone.Ok) p.Note("P2 Abbau des Eigenheims nicht ausführbar", $"{where} · {gone.Message}");  // ↳ Das Haus bleibt abbaubar.
        else if (Profit(start, x.F.Money) is { Length: > 0 } gain) p.Note("P0 Bau und Abbau bringt Gewinn", $"{where} · {gain}");  // ↳ Jeder Weg muss Geld kosten.
        else if (x.F.Money != paid) p.Note("P0 Abbau bucht Geld", $"{where} · {x.F.Money - paid} €");  // ↳ Abriss bringt nichts zurück.
    }  // ↳ Ende von Housed.

    // Einrichtung des Eigenheims (BP-021.36, 021.28): Möbel kosten genau den Voranschlag, Umstellen und Drehen kosten nichts,
    // Umfärben kostet wie ein neues Stück. Haus und Einrichtung gehen auch in einem Zug. Möbellager (BP-021.37): Einlagern und
    // Wiederaufstellen kosten nichts, Verkauf und Abbau bringen genau den halben Katalogpreis, nie mehr, als der Kauf gekostet hat.
    static void Furnished(Probe p, Valley v, string where)  // ↳ Verfolgt Kauf, Umstellen, Umfärben, Einlagern, Verkauf und Wiederaufstellen von Möbeln.
    {  // ↳ Beginn von Furnished.
        var y = Load(Save(v)); y.F.Money = 3000;  // ↳ Eigene Kopie mit genug Geld für Haus und Einrichtung, unabhängig von früheren Schritten.
        if (HouseTests.Lot(y) is not { } lot) { p.Note("P2 Kein Bauplatz für das Eigenheim", where); return; }  // ↳ Freie, ebene Lage auf eigenem Land.
        var plan = HouseTests.TwoRooms(lot); var furnished = FurnishTests.Furnish(plan, lot);  // ↳ Leeres Haus und dasselbe Haus mit elf Stücken.
        Previewed(p, y, where + " Einrichtung", [("Haus mit Einrichtung", x => x.QuoteHome(furnished))]);  // ↳ Der Voranschlag für Haus und Möbel ändert nichts.
        Reloaded(p, y, where + " Einrichtung", [("Haus mit Einrichtung", x => x.BuildHome(furnished, x.QuoteHome(furnished)))]);  // ↳ Haus und Möbel in einem Zug auf zwei Kopien gleich.
        Overnight(p, y, where + " Einrichtung", [("Haus mit Einrichtung", x => x.QuoteHome(furnished), (x, q) => x.BuildHome(furnished, (HomeQuote)q!))]);  // ↳ Ein Voranschlag vom Vorabend baut nicht.
        var x = Load(Save(y));  // ↳ Unabhängige Hofkopie für die Buchungen.
        decimal start = x.F.Money;  // ↳ Kasse vor dem Hausbau.
        var shell = x.BuildHome(plan, x.QuoteHome(plan));  // ↳ Zuerst das leere Haus.
        if (!shell.Ok) { p.Note("P2 Hausbau nicht ausführbar", $"{where} · {shell.Message}"); return; }  // ↳ Ohne Haus keine Einrichtung.
        decimal empty = x.F.Money;  // ↳ Kasse vor dem Möbelkauf.
        var quote = x.QuoteHome(furnished);  // ↳ Voranschlag für elf Stücke.
        if (!quote.Ok || quote.Cost != FurnishTests.SetPrice) p.Note("P1 Voranschlag der Einrichtung weicht vom Katalog ab", $"{where} · {quote.Reason} · {quote.Cost} €");  // ↳ Genau die Katalogpreise.
        x.F.Money += 1;  // ↳ Die Kasse ändert sich nach dem Voranschlag.
        string before = State(x);  // ↳ Hofzustand vor dem Versuch mit dem alten Voranschlag.
        var stale = x.BuildHome(furnished, quote);  // ↳ Versucht den Kauf mit dem veralteten Voranschlag.
        if (stale.Ok) p.Note("P0 Veralteter Voranschlag der Einrichtung angenommen", where);  // ↳ Ein alter Voranschlag darf nie buchen.
        else if (State(x) != before) p.Note("P1 Abgelehnte Einrichtung bucht", where);  // ↳ Die Ablehnung lässt den Hof unverändert.
        x.F.Money -= 1;  // ↳ Stellt die Kasse wieder her.
        var fresh = x.QuoteHome(furnished); var bought = x.BuildHome(furnished, fresh);  // ↳ Kauf mit frischem Voranschlag.
        p.Bought++;  // ↳ Zählt den geprüften Kaufweg.
        if (!bought.Ok) { p.Note("P2 Einrichtung nicht ausführbar", $"{where} · {bought.Message}"); return; }  // ↳ Meldet einen gesperrten Kauf.
        if (empty - x.F.Money != fresh.Cost) p.Note("P0 Einrichtung bucht anderen Betrag", $"{where} · zugesagt {fresh.Cost} €, gebucht {empty - x.F.Money} €");  // ↳ Genau der Voranschlag.
        decimal paid = x.F.Money;  // ↳ Kasse nach dem Kauf.
        if (x.BuildHome(furnished, x.QuoteHome(furnished)).Ok || x.F.Money != paid) p.Note("P0 Dieselbe Einrichtung bucht zweimal", where);  // ↳ Gekaufte Möbel kosten kein zweites Mal.
        var rearranged = x.OwnHouse!.House!.Moved(8, lot.Offset(1, 1), 2, out _).Turned(11, out _).Turned(11, out _);  // ↳ Stuhl umsetzen, Werkbank zum Raum drehen.
        var moved = x.BuildHome(rearranged, x.QuoteHome(rearranged));  // ↳ Bestätigt das Umstellen.
        if (!moved.Ok) p.Note("P2 Umstellen nicht ausführbar", $"{where} · {moved.Message}");  // ↳ Der Weg bleibt offen.
        else if (x.F.Money != paid) p.Note("P0 Umstellen kostet Geld", $"{where} · {x.F.Money - paid} €");  // ↳ Umstellen ist kostenlos.
        var recoloured = x.OwnHouse!.House!.Recoloured(5, "nuss", out _); var tint = x.QuoteHome(recoloured);  // ↳ Esstisch in Nussbaum.
        decimal table = FurnitureCatalog.Find("esstisch")!.Price;  // ↳ Katalogpreis des Esstischs.
        var dyed = x.BuildHome(recoloured, tint);  // ↳ Bestätigt das Umfärben.
        if (!dyed.Ok) p.Note("P2 Umfärben nicht ausführbar", $"{where} · {dyed.Message}");  // ↳ Der Weg bleibt offen.
        else if (tint.Cost != table || paid - x.F.Money != table) p.Note("P1 Umfärben bucht nicht den Katalogpreis", $"{where} · zugesagt {tint.Cost} €, gebucht {paid - x.F.Money} €");  // ↳ Wie ein neues Stück.
        decimal kept = x.F.Money;  // ↳ Kasse vor dem Einlagern.
        var stowed = x.OwnHouse!.House!.Stowed(3, out _); var store = x.QuoteHome(stowed);  // ↳ Werkbank ins Möbellager.
        var stocked = x.BuildHome(stowed, store);  // ↳ Bestätigt das Einlagern.
        if (!stocked.Ok) p.Note("P2 Einlagern nicht ausführbar", $"{where} · {stocked.Message}");  // ↳ Der Weg bleibt offen.
        else if (x.F.Money != kept || store.Cost != 0 || store.Refund != 0) p.Note("P0 Einlagern bucht Geld", $"{where} · {x.F.Money - kept} €");  // ↳ Einlagern ist kostenlos.
        var unpacked = x.OwnHouse!.House!.Moved(3, lot.Offset(4, 0), 0, out _); var unpack = x.QuoteHome(unpacked);  // ↳ Werkbank wieder unter das Fenster.
        var placed = x.BuildHome(unpacked, unpack);  // ↳ Bestätigt das Aufstellen aus dem Lager.
        if (!placed.Ok) p.Note("P2 Aufstellen aus dem Lager nicht ausführbar", $"{where} · {placed.Message}");  // ↳ Der Weg bleibt offen.
        else if (x.F.Money != kept || unpack.Cost != 0) p.Note("P0 Aufstellen aus dem Lager kostet Geld", $"{where} · {x.F.Money - kept} €");  // ↳ Wiederaufstellen ist kostenlos.
        var stripped = x.OwnHouse!.House!.WithoutItem(1).WithoutItem(5);  // ↳ Spüle und Esstisch verkaufen, die Lampe kommt ins Lager.
        decimal refund = FurnitureCatalog.Resale(FurnitureCatalog.Find("spuele")!) + FurnitureCatalog.Resale(FurnitureCatalog.Find("esstisch")!);  // ↳ Halbe Katalogpreise.
        Previewed(p, x, where + " Verkauf", [("Möbel verkaufen", y => y.QuoteHome(stripped))]);  // ↳ Der Voranschlag für den Verkauf ändert nichts.
        Reloaded(p, x, where + " Verkauf", [("Möbel verkaufen", y => y.BuildHome(stripped, y.QuoteHome(stripped)))]);  // ↳ Der Verkauf auf zwei geladenen Kopien gleich.
        Overnight(p, x, where + " Verkauf", [("Möbel verkaufen", y => y.QuoteHome(stripped), (y, q) => y.BuildHome(stripped, (HomeQuote)q!))]);  // ↳ Ein Verkauf vom Vorabend bucht nicht.
        var sale = x.QuoteHome(stripped); var removed = x.BuildHome(stripped, sale);  // ↳ Bestätigt den Verkauf.
        if (!removed.Ok) p.Note("P2 Verkauf nicht ausführbar", $"{where} · {removed.Message}");  // ↳ Der Weg bleibt offen.
        else if (sale.Refund != refund || x.F.Money != kept + refund) p.Note("P0 Verkauf bucht anderen Betrag", $"{where} · zugesagt {sale.Refund} €, gebucht {x.F.Money - kept} €, Katalog {refund} €");  // ↳ Genau die halben Katalogpreise.
        decimal sold = x.F.Money;  // ↳ Kasse nach dem Verkauf.
        if (x.BuildHome(stripped, sale).Ok || x.BuildHome(stripped, x.QuoteHome(stripped)).Ok || x.F.Money != sold) p.Note("P0 Derselbe Verkauf bucht zweimal", where);  // ↳ Kein zweiter Rückkauf.
        var again = x.OwnHouse!.House!.WithItem("spuele.salbei", lot.Offset(6, 0), 0, out _); var back = x.QuoteHome(again);  // ↳ Die Spüle wieder aufstellen.
        if (back.Cost != FurnitureCatalog.Find("spuele")!.Price) p.Note("P0 Verkauftes Stück kommt günstiger zurück", $"{where} · {back.Cost} €");  // ↳ Wer verkauft, kauft neu zum vollen Preis.
        if (Profit(start, x.F.Money) is { Length: > 0 } gain) p.Note("P0 Einrichten bringt Gewinn", $"{where} · {gain}");  // ↳ Jeder Weg muss Geld kosten.
        decimal rest = Valley.HomeResale(x.OwnHouse);  // ↳ Rückkauf aller übrigen Möbel samt Lampe im Lager.
        var razed = x.Dismantle(x.OwnHouse!.Id);  // ↳ Abbau samt Einrichtung.
        p.Say($"{where} · Einrichtung · Kauf {fresh.Cost} € · Umstellen 0 € · Umfärben {tint.Cost} € · Einlagern und Aufstellen 0 € · Verkauf {sale.Refund} € · Wiederaufstellen {back.Cost} € · {(razed.Ok ? $"Abbau mit Rückkauf {rest} €" : razed.Message)}");  // ↳ Gibt die beobachteten Werte im Kurzlauf aus.
        if (!razed.Ok) p.Note("P2 Abbau des eingerichteten Eigenheims nicht ausführbar", $"{where} · {razed.Message}");  // ↳ Das Haus bleibt abbaubar.
        else if (x.F.Money != sold + rest) p.Note("P0 Abbau mit Einrichtung bucht anderen Betrag", $"{where} · {x.F.Money - sold} € statt {rest} €");  // ↳ Genau der halbe Katalogpreis der übrigen Möbel.
        if (Profit(start, x.F.Money) is { Length: > 0 } all) p.Note("P0 Einrichten und Abbau bringen Gewinn", $"{where} · {all}");  // ↳ Auch mit Rückkauf bleibt ein Verlust.
    }  // ↳ Ende von Furnished.

    // Wohnen im Eigenheim (BP-021.41): Umzug, Auszug und Pausen an den Möbeln buchen nichts. Kochen am eigenen Herd bucht genau
    // 3 € über „Verpflegung“ wie die Mahlzeit am Landhaus, und das Trinken an der Spüle nimmt kein Brunnenwasser.
    static void Lived(Probe p, Valley v, string where)  // ↳ Verfolgt Umzug, Kochen, Trinken, Pausen und Auszug im Eigenheim.
    {  // ↳ Beginn von Lived.
        var y = Load(Save(v)); y.F.Money = 3000;  // ↳ Eigene Kopie mit genug Geld für das Wohnhaus.
        if (LivingTests.Lot(y) is not { } lot) { p.Note("P2 Kein Bauplatz für das Wohnhaus", where); return; }  // ↳ Freie, ebene Lage auf eigenem Land.
        var house = LivingTests.Furnished(lot); var built = y.BuildHome(house, y.QuoteHome(house));  // ↳ Vier Räume mit 13 Stücken.
        if (!built.Ok) { p.Note("P2 Wohnhaus nicht baubar", $"{where} · {built.Message}"); return; }  // ↳ Ohne Haus kein Wohnen.
        y.S.Body = new(70, 70, 70); y.Player.SoilMarks = 30;  // ↳ Hungrig, durstig, müde und mit Arbeitsspuren, damit jede Tätigkeit bereitsteht.
        int id = y.OwnHouse!.Id; decimal start = y.F.Money;  // ↳ Haus und Kasse vor dem Wohnen.
        Previewed(p, y, where + " Wohnen", [("Handgriffe am Eigenheim", x => x.ActionsAt(id)), ("Vorschau Lesen", x => x.HomeBreakEffect("read")), ("Umzug prüfen", x => x.MoveInBlock())]);  // ↳ Vorschauen ändern nichts.
        Reloaded(p, y, where + " Wohnen", [("Umzug", x => x.MoveIn()), ("Kochen", x => x.Refresh("meal", true)), ("Trinken an der Spüle", x => x.Refresh("drink", true)),  // ↳ Auf zwei geladenen Kopien gleich.
            ("Lesen", x => x.HomeBreak("read")), ("Baden", x => x.HomeBreak("bathe")), ("Wäsche", x => x.HomeBreak("laundry"))]);  // ↳ Auch die Pausen.
        var z = Load(Save(y));  // ↳ Unabhängige Hofkopie für die Buchungen.
        var moved = z.MoveIn();  // ↳ Hier wohnen.
        if (!moved.Ok) { p.Note("P2 Umzug nicht ausführbar", $"{where} · {moved.Message}"); return; }  // ↳ Mit erreichbarem Bett geht der Umzug.
        if (z.F.Money != start) p.Note("P0 Umzug bucht Geld", $"{where} · {z.F.Money - start} €");  // ↳ Der Umzug ist kostenlos.
        decimal food = z.F.Log.Expense.GetValueOrDefault("Verpflegung"), well = z.S.Water.Well;  // ↳ Verpflegung und Brunnen vorher.
        var cook = z.Refresh("meal"); Drain(z);  // ↳ Kochen am Herd und Essen am Tisch.
        if (!cook.Ok) p.Note("P2 Kochen im Eigenheim nicht ausführbar", $"{where} · {cook.Message}");  // ↳ Die Küche ist eingerichtet.
        else if (start - z.F.Money != Valley.MealPrice || z.F.Log.Expense.GetValueOrDefault("Verpflegung") - food != Valley.MealPrice)  // ↳ Genau eine Mahlzeit über die gemeinsame Buchung.
            p.Note("P0 Kochen im Eigenheim bucht anderen Betrag", $"{where} · {start - z.F.Money} € statt {Valley.MealPrice} €");  // ↳ Meldet die Abweichung.
        decimal fed = z.F.Money; z.S.Body = new(70, 70, 70); z.Player.SoilMarks = 30;  // ↳ Wieder Bedarf für jede Pause.
        foreach (var (name, act) in new (string, Func<Valley, Result>)[] { ("Trinken", x => x.Refresh("drink")), ("Lesen", x => x.HomeBreak("read")), ("Duschen", x => x.HomeBreak("shower")),  // ↳ Tätigkeiten ohne Kosten.
            ("Baden", x => x.HomeBreak("bathe")), ("Wäsche", x => x.HomeBreak("laundry")) })  // ↳ Auch Bad und Wäsche.
        {  // ↳ Beginn von Schleife.
            var r = act(z); Drain(z);  // ↳ Bis zum Ende der Tätigkeit.
            if (!r.Ok) p.Note($"P2 {name} im Eigenheim nicht ausführbar", $"{where} · {r.Message}");  // ↳ Das Stück steht bereit.
            else if (z.F.Money != fed) p.Note($"P0 {name} im Eigenheim bucht Geld", $"{where} · {z.F.Money - fed} €");  // ↳ Pausen kosten nichts.
        }  // ↳ Ende von Schleife.
        if (z.S.Water.Well != well) p.Note("P0 Trinken an der Spüle nimmt Brunnenwasser", $"{where} · {well - z.S.Water.Well} l");  // ↳ Leitungswasser schont den Brunnen.
        var back = z.MoveOut();  // ↳ Zurück ins Landhaus.
        if (!back.Ok || z.F.Money != fed) p.Note("P0 Auszug bucht Geld oder scheitert", $"{where} · {back.Message} · {z.F.Money - fed} €");  // ↳ Der Auszug ist kostenlos.
        if (Profit(start, z.F.Money) is { Length: > 0 } gain) p.Note("P0 Wohnen bringt Gewinn", $"{where} · {gain}");  // ↳ Das Kochen kostet Geld.
        p.Say($"{where} · Wohnen · Umzug 0 € · Kochen {start - fed} € · Trinken, Lesen, Duschen, Baden und Wäsche 0 € · Brunnen {well - z.S.Water.Well} l");  // ↳ Gibt die beobachteten Werte im Kurzlauf aus.
    }  // ↳ Ende von Lived.

    // ---------------------------------------------------------------------------------------------------------------
    // Vorgang 8 · Tageswechsel während einer Transaktion. Ein Angebot von 23:55 Uhr wird nach Mitternacht abgelehnt oder gilt
    // unverändert, und ein Verkauf, der über Mitternacht läuft, bringt genau den zugesagten Betrag. Der Verkaufsvergleich
    // fehlt hier mit Absicht: Seine Wege enden vor Mitternacht, und eine Auswahl gilt nur in der Minute, in der sie entstand.
    static (string Name, Func<Valley, object?> Quote, Func<Valley, object?, Result> Confirm)[] Deals(Valley v)  // ↳ Paart jedes Angebot mit der passenden Bestätigung für den Tageswechsel.
    {  // ↳ Beginn von Deals.
        int stand = Stand(v);  // ↳ Merkt die Kennung des Hofstands.
        var talk = Talk(v);  // ↳ Bereitet das Gespräch vor dem Tageswechsel vor.
        return [  // ↳ Stellt die benannten Prüffälle zusammen.
            ("Fachmarkt", x => x.QuoteBasket([new("carrot", 3), new("lamp", 1)]), (x, q) => x.Checkout((SupplyOffer)q!)),  // ↳ Prüft die Bestätigung nach Tageswechsel für „Fachmarkt“.
            ("Hofstand", x => x.Offer(stand, "apple", 1, 3), (x, q) => Ship(x, q as Trade)),  // ↳ Prüft die Bestätigung nach Tageswechsel für „Hofstand“.
            ("Dorfrunde", x => x.PlanFreight(new(0, Valley.Village, 6)), (x, q) => x.Send((Manifest)q!)),  // ↳ Prüft die Bestätigung nach Tageswechsel für „Dorfrunde“.
            ("Abholung alle zwei Tage", x => x.DealQuote("carrot",new(3,2)), (x, q) => x.SignDeal((DealTerms)q!)),  // ↳ Auch ein geänderter erster Termin macht das gestrige Angebot ungültig.
            ("Liefervertrag", x => x.DealQuote("carrot"), (x, q) => x.SignDeal((DealTerms)q!)),  // ↳ Prüft die Bestätigung nach Tageswechsel für „Liefervertrag“.
            ("Rückkauf", x => x.Buyback(stand), (x, q) => x.SellParts((SalvageOffer)q!)),  // ↳ Prüft die Bestätigung nach Tageswechsel für „Rückkauf“.
            ("Wasserlieferung", x => x.WaterOffer(100), (x, q) => x.ConfirmWaterDelivery((WaterDelivery)q!)),  // ↳ Prüft die Bestätigung nach Tageswechsel für „Wasserlieferung“.
            ("Wetterstation", x => x.StationOffer(x.Home.Id), (x, q) => x.ConfirmStation((StationOffer)q!)),  // ↳ Ein Kaufangebot vom Vorabend gilt nach Mitternacht nicht mehr.
            ("Steuererklärung", x => x.TaxReturn(), (x, q) => x.FileTaxReturn((TaxNotice)q!)),  // ↳ Eine Erklärung vom Vorabend wird nach Mitternacht nicht abgegeben.
            ("Regenmesser", x => x.GaugeOffer(), (x, q) => x.ConfirmGauges((GaugeOffer)q!)),  // ↳ Auch das Angebot für die Regenmesser gilt nur am Tag der Vorschau.
            ("Schlauchwagen", x => x.HoseOffer(), (x, q) => x.BuyHose((HoseOffer)q!)),  // ↳ Auch das Angebot für den Schlauchwagen gilt nur am Tag der Vorschau.
            ("Bentonit", x => x.BentoniteOffer(x.SoilPlots().FirstOrDefault(p => p.Centre == SoilKind.Sand)?.Id ?? 0), (x, q) => x.SpreadBentonite((BentoniteOffer)q!)),  // ↳ Auch das Angebot für Bentonit gilt nur am Tag der Vorschau.
            ("Kredit", x => x.FinancePlan(CreditAction.Borrow, 20, 4), (x, q) => x.AcceptFinance((CreditPlan)q!)),  // ↳ Prüft die Bestätigung nach Tageswechsel für „Kredit“.
            ("Vorbestellung", x => x.QuotePreorder("carrot", 30), (x, q) => x.PlacePreorder((PreorderTerms)q!)),  // ↳ Prüft die Bestätigung nach Tageswechsel für „Vorbestellung“.
            ("Verhandlung", x => x.Brain.Prepare(talk), (x, q) => q is BloomTicket t ? x.Brain.Commit(t, t.Selected) : Result.No("Kein Gespräch.")),  // ↳ Prüft die Bestätigung nach Tageswechsel für „Verhandlung“.
        ];  // ↳ Schließt die Liste der Prüffälle ab.
    }  // ↳ Ende von Deals.
    static string Seen(object? quote) => quote is BloomTicket t ? Json(new { t.Available, t.State.Options }) : Json(quote);  // ↳ Vergleicht bei Gesprächen nur Verfügbarkeit und angebotene Antworten.
    static void Overnight(Probe p, Valley v, string where, IEnumerable<(string Name, Func<Valley, object?> Quote, Func<Valley, object?, Result> Confirm)> pairs)  // ↳ Prüft alte Angebote und laufende Zusagen beim Tageswechsel.
    {  // ↳ Beginn von Overnight.
        var late = Load(Save(v));  // ↳ Lädt eine Kopie für den späten Abend.
        int day = late.F.Day;  // ↳ Merkt den Tag des Angebots.
        for (int i = 0; i < 200 && late.F.Day == day && late.F.Minutes < 1405; i++) late.Advance(30 / Valley.ClockRate);  // ↳ Spielt in halben Spielstunden bis kurz vor Mitternacht.
        if (late.F.Day == day && late.F.Minutes < 1435) late.Advance((1435 - late.F.Minutes) / Valley.ClockRate);  // ↳ Geht auf 23 Uhr 55, ohne den Tag zu wechseln.
        var save = Save(late);  // ↳ Speichert den gemeinsamen Ausgangspunkt der Abendangebote.
        foreach (var (name, quote, confirm) in pairs)  // ↳ Prüft jede Verbindung von Angebot und Bestätigung.
        {  // ↳ Beginn von Schleife.
            var x = Load(save);  // ↳ Lädt eine unabhängige Hofkopie.
            var stale = quote(x);  // ↳ Holt das Angebot noch am Abend ein.
            for (int i = 0; i < 400 && (x.F.Day == day || x.F.Minutes < 5); i++) x.Advance(1 / Valley.ClockRate);  // ↳ Überschreitet die Tagesgrenze in Spielminuten.
            if (x.F.Day != day + 1) throw new InvalidOperationException("Preisschutz · Tageswechsel nicht erreicht");  // ↳ Vergleicht nur Angebote von zwei aufeinanderfolgenden Tagen.
            string fresh = Seen(quote(x));  // ↳ Erfasst den neu errechneten Angebotszustand.
            string beforeConfirm = State(x);  // ↳ Merkt auch Bestände, Reservierungen und Gegenkonten vor der Bestätigung.
            var r = confirm(x, stale);  // ↳ Versucht, das frühere Angebot zu bestätigen.
            p.Pairs++;  // ↳ Zählt das geprüfte Angebotspaar.
            p.Say($"{where} · Mitternacht · {name} · {(r.Ok ? "angenommen" : "abgelehnt")} · {r.Message}");  // ↳ Gibt die beobachteten Werte im Kurzlauf aus.
            if (r.Ok && fresh != Seen(stale)) p.Note("P0 Angebot vom Vortag angenommen", $"{where} · {name} · „{r.Message}“");  // ↳ Meldet gegebenenfalls „Angebot vom Vortag angenommen“.
            else if (!r.Ok && State(x) != beforeConfirm) p.Note("P1 Abgelehntes Angebot vom Vortag bucht", $"{where} · {name}");  // ↳ Verlangt bei Ablehnung einen unveränderten Hofzustand.
        }  // ↳ Ende von Schleife.
        // Ein Verkauf am Hofstand kurz vor Mitternacht: Die Übergabe nach Mitternacht bucht genau die Zusage.
        var y = Load(save);  // ↳ Lädt den Abend erneut für eine bereits verbindliche Lieferung.
        var trade = y.Offer(Stand(y), "apple", 1, 3);  // ↳ Erfragt die Lieferung von drei Äpfeln am Hofstand.
        decimal before = y.F.Money;  // ↳ Merkt den Kassenstand vor der Zusage.
        if (trade == null || !y.Ship(trade).Ok) { p.Note("P2 Verkauf über Mitternacht nicht ausführbar", where); return; }  // ↳ Meldet gegebenenfalls „Verkauf über Mitternacht nicht ausführbar“.
        Drain(y);  // ↳ Schließt den spät begonnenen Verkauf ab.
        p.Pairs++;  // ↳ Zählt die laufende Zusage über Mitternacht.
        if (y.F.Day == day) p.Note("P2 Verkauf über Mitternacht endet vor Mitternacht", where);  // ↳ Meldet gegebenenfalls „Verkauf über Mitternacht endet vor Mitternacht“.
        else if (y.F.Money - before != trade.Price) p.Note("P0 Zusage über Mitternacht verändert", $"{where} · zugesagt {trade.Price} €, gebucht {y.F.Money - before} €");  // ↳ Meldet gegebenenfalls „Zusage über Mitternacht verändert“.
    }  // ↳ Ende von Overnight.
    static List<string> OvernightCases()  // ↳ Prüft das Erkennen unzulässiger Bestätigungen nach Tageswechsel.
    {  // ↳ Beginn von OvernightCases.
        var notes = new List<string>();  // ↳ Sammelt unerwartete Ergebnisse der Gegenproben.
        var v = Farm();  // ↳ Erstellt einen unveränderten Prüfhof.
        Probe Run((string, Func<Valley, object?>, Func<Valley, object?, Result>) pair) { var p = new Probe(); Overnight(p, v, "Gegenprobe", [pair]); return p; }  // ↳ Spielt eine einzelne künstliche Preiszusage über Mitternacht aus.
        var calm = Run(("Fester Preis", _ => 5m, (_, _) => Result.Yes("Gebucht.")));  // ↳ Gibt einen unveränderten Festpreis vor.
        if (calm.Notes.Count > 0) notes.Add("P0 Mitternachtsprüfung meldet ein unverändertes Angebot · " + string.Join(" · ", calm.Notes));  // ↳ Erwartet bei gleichbleibendem Preis keinen Befund.
        if (!Run(("Tagespreis", x => 5m + x.F.Day, (_, _) => Result.Yes("Gebucht."))).Finds("P0 Angebot vom Vortag angenommen"))  // ↳ Bestätigt absichtlich einen veralteten Tagespreis.
            notes.Add("P0 Mitternachtsprüfung übersieht ein angenommenes Angebot vom Vortag");  // ↳ Meldet die fehlgeschlagene Gegenprobe.
        if (!Run(("Halbe Ablehnung", x => 5m + x.F.Day, (x, _) => { x.F.Money -= 1; return Result.No("Abgelehnt."); })).Finds("P1 Abgelehntes Angebot vom Vortag bucht"))  // ↳ Bucht absichtlich trotz abgelehntem Angebot einen Euro ab.
            notes.Add("P0 Mitternachtsprüfung übersieht eine Buchung trotz Ablehnung");  // ↳ Meldet die fehlgeschlagene Gegenprobe.
        if (!Run(("Falscher Bestand", x => 5m + x.F.Day, (x, _) => { x.F.Bag["apple"][1]++; return Result.No("Abgelehnt."); })).Finds("P1 Abgelehntes Angebot"))  // ↳ Ändert absichtlich den Bestand ohne Kassenbewegung.
            notes.Add("P0 Mitternachtsprüfung übersieht einen zusätzlichen Apfel trotz Ablehnung");  // ↳ Verlangt die Erkennung der reinen Bestandsänderung.
        return notes;  // ↳ Liefert die Fehler der Gegenproben.
    }  // ↳ Ende von OvernightCases.

    // ---------------------------------------------------------------------------------------------------------------
    // Vorgänge 7 und 9 · Marktwechsel und KI-Entscheidungen bei bereits reservierter Ware. Zwei Arten der Reservierung:
    // die Prüfsperre einer Charge, die auf einem ruhenden Hof liegt, und ein laufender Verkauf am Hofstand. Solange sie
    // gilt, bieten weder Dorfmarkt, Hofstand, Dorfrunde, Verkaufsvergleich, Tourenplanung noch die Verhandlung die Ware an,
    // und ein vorher geprüftes Gespräch wird abgelehnt. Danach ist die Ware wieder frei und wird an einem anderen Markt
    // genau einmal verkauft.
    static IEnumerable<string> Offered(Valley x, string k)  // ↳ Sucht alle Absatzwege, die gesperrte Ware noch anbieten.
    {  // ↳ Beginn von Offered.
        int stand = Stand(x);  // ↳ Bestimmt den eigenen Verkaufsstand.
        if (x.Offer(x.Market.Id, k, 1, 1) != null) yield return "Dorfmarkt";  // ↳ Prüft die Verfügbarkeit auf dem Dorfmarkt.
        if (x.Offer(stand, k, 1, 1) != null) yield return "Hofstand";  // ↳ Prüft die Verfügbarkeit am Hofstand.
        if (x.PlanFreight(new(0, Valley.Village, 6)).Lines.Any(l => x.FindLot(l.Lot)?.K == k)) yield return "Dorfrunde";  // ↳ Sucht die Ware unter den geplanten Lieferungen.
        if (x.CompareSales(new(0, Valley.Village, 6)).Options.Any(o => o.Stock.Any(id => x.FindLot(id)?.K == k))) yield return "Verkaufsvergleich";  // ↳ Prüft alle Chargen des Verkaufsvergleichs.
        if (x.Brain.Prepare(new(DispatchPlanner.Key, 0)) is { Available: true } tour && tour.State.Options.Any(o => o.Label.Contains(Valley.Content.Goods[k].Name, StringComparison.Ordinal)))  // ↳ Untersucht die erreichbaren Tourenvorschläge.
            yield return "Tourenplanung";  // ↳ Meldet die Tourenplanung als zweiten Absatzweg.
        foreach (var b in x.Buyers)  // ↳ Prüft jeden verhandelnden Haushalt.
            if (x.Brain.Prepare(new(NeighbourBid.Key, b.Id, stand, k, 1, 1, 199m)) is { Available: true }) { yield return "Verhandlung"; break; }  // ↳ Meldet weiterhin mögliche Preisgespräche.
    }  // ↳ Ende von Offered.
    // Verkauft die freie Ware einer Sorte am Dorfmarkt und prüft, dass sie genau einmal gebucht wird.
    static void SellOnce(Probe p, Valley x, string where, string k, int units, string how)  // ↳ Verlangt genau einen Marktverkauf der freigegebenen Ware.
    {  // ↳ Beginn von SellOnce.
        var offer = x.Offer(x.Market.Id, k, 1, units);  // ↳ Erfragt die wieder verfügbare Menge zum Marktpreis.
        decimal start = x.F.Money;  // ↳ Merkt die Hofkasse vor dem Geschäft.
        if (x.AvailableStock(k, 1) != units || offer == null || offer.Units != units || !x.Ship(offer).Ok)  // ↳ Prüft freien Bestand und vollständige Versandmenge.
        { p.Note("P1 Ware nach der Reservierung nicht wieder frei", $"{where} · {how} · {x.AvailableStock(k, 1)} von {units} Stück"); return; }  // ↳ Meldet gegebenenfalls „Ware nach der Reservierung nicht wieder frei“.
        Drain(x);  // ↳ Wartet die laufende Handlung ab.
        if (x.F.Money - start != offer.Price || x.AvailableStock(k, 1) != 0 || Consistent(x) is { Length: > 0 })  // ↳ Vergleicht Einnahmen, Restmenge und Chargen nach der Übergabe.
            p.Note("P0 Marktwechsel bucht falsch", $"{where} · {how} · zugesagt {offer.Price} €, gebucht {x.F.Money - start} €");  // ↳ Meldet gegebenenfalls „Marktwechsel bucht falsch“.
    }  // ↳ Ende von SellOnce.
    static void Reserved(Probe p, Valley v, string where, bool lose = false)  // ↳ Prüft Prüfsperren, Versandreservierungen und Freigabe nach Absage.
    {  // ↳ Beginn von Reserved.
        var x = Load(Save(v));  // ↳ Lädt eine unabhängige Hofkopie.
        int apples = x.AvailableStock("apple", 1);  // ↳ Zählt die anfangs frei verkäuflichen Äpfel.
        var early = x.Brain.Prepare(Talk(x, 1));  // ↳ Erstellt das alte Gebot vor jeder Sperre.
        if (early is not { Available: true }) { p.Note("P2 Verhandlung vor der Reservierung nicht ausführbar", where); return; }  // ↳ Meldet gegebenenfalls „Verhandlung vor der Reservierung nicht ausführbar“.
        foreach (var lot in x.S.Lots.Where(l => l.K == "apple" && l.Q == 1).ToArray())  // ↳ Geht alle Apfelchargen der mittleren Güte durch.
            if (!x.CommitReview(x.PlanReview(lot.Id, lot.N)).Ok) { p.Note("P2 Prüfsperre nicht ausführbar", $"{where} · Charge {lot.Id}"); return; }  // ↳ Meldet gegebenenfalls „Prüfsperre nicht ausführbar“.
        // Gegenprobe: eine Sperre, die der Hof verliert, während sie für den Spieler noch gilt.
        if (lose) for (int i = 0; i < x.S.Lots.Count; i++) if (x.S.Lots[i].K == "apple") x.S.Lots[i] = x.S.Lots[i] with { HeldSince = 0 };  // ↳ Entfernt nur in der Gegenprobe die gesetzte Sperre.
        p.Holds++;  // ↳ Zählt die Prüfung des gesperrten Postens.
        p.Say($"{where} · Reservierung · Prüfsperre auf {x.S.Lots.Where(l => l.K == "apple" && l.HeldSince > 0).Sum(l => l.N)} Äpfeln · angeboten: {string.Join(", ", Offered(x, "apple").DefaultIfEmpty("nirgends"))}");  // ↳ Gibt die beobachteten Werte im Kurzlauf aus.
        foreach (var path in Offered(x, "apple")) p.Note("P0 Reservierte Ware erneut angeboten", $"{where} · Prüfsperre · {path}");  // ↳ Meldet gegebenenfalls „Reservierte Ware erneut angeboten“.
        if (x.Brain.Commit(early, early.Selected).Ok) p.Note("P0 Reservierte Ware erneut angeboten", $"{where} · Prüfsperre · Zusage aus einem älteren Gespräch");  // ↳ Meldet gegebenenfalls „Reservierte Ware erneut angeboten“.
        if (lose) return;  // ↳ Beendet die künstlich beschädigte Gegenprobe vor der Freigabe.
        foreach (var lot in x.S.Lots.Where(l => l.K == "apple" && l.HeldSince > 0).ToArray())  // ↳ Sucht die bereits gesperrten Apfelchargen.
            if (!x.CommitReview(x.PlanReview(lot.Id, lot.N)).Ok) { p.Note("P2 Freigabe nach Prüfsperre nicht ausführbar", $"{where} · Charge {lot.Id}"); return; }  // ↳ Meldet gegebenenfalls „Freigabe nach Prüfsperre nicht ausführbar“.
        var free = Load(Save(x));  // ↳ Speichert und lädt die freigegebenen Chargen.
        SellOnce(p, free, where, "apple", Math.Min(apples, free.TransportLimit(false)), "nach Prüfsperre");  // ↳ Verkauft die freie Ladung einmal am Dorfmarkt.
        // Ein laufender Verkauf am Hofstand: Die Ware ist unterwegs und nirgends sonst zu haben.
        var trade = x.Offer(Stand(x), "apple", 1, apples);  // ↳ Erfragt die gesamte Apfelmenge für den Hofstand.
        decimal cash = x.F.Money;  // ↳ Merkt den Kontostand vor dem Versand.
        early = x.Brain.Prepare(Talk(x, 1));  // ↳ Holt noch vor der Reservierung ein Gesprächsangebot ein.
        if (trade == null || trade.Units != apples || !x.Ship(trade).Ok) { p.Note("P2 Reservierung durch Verkauf nicht ausführbar", $"{where} · {apples} Äpfel"); return; }  // ↳ Meldet gegebenenfalls „Reservierung durch Verkauf nicht ausführbar“.
        p.Holds++;  // ↳ Zählt die Prüfung der Versandreservierung.
        foreach (var path in Offered(x, "apple")) p.Note("P0 Reservierte Ware erneut angeboten", $"{where} · Verkauf unterwegs · {path}");  // ↳ Meldet gegebenenfalls „Reservierte Ware erneut angeboten“.
        if (early is { Available: true } && x.Brain.Commit(early, early.Selected).Ok) p.Note("P0 Reservierte Ware erneut angeboten", $"{where} · Verkauf unterwegs · Zusage aus einem älteren Gespräch");  // ↳ Meldet gegebenenfalls „Reservierte Ware erneut angeboten“.
        // Absage auf dem Weg, dann Marktwechsel: Die Ware geht an den Dorfmarkt und wird genau einmal gebucht.
        var back = Load(Save(x));  // ↳ Lädt den laufenden Versand vor dem Abbruch.
        back.Advance(.5 / Valley.ClockRate); back.Cancel(); Drain(back);  // ↳ Bricht nach einer halben Spielminute ab und wartet die Rückgabe ab.
        SellOnce(p, back, where, "apple", apples, "nach Absage am Hofstand");  // ↳ Verkauft die zurückgegebenen Äpfel auf dem Dorfmarkt.
        Drain(x);  // ↳ Beendet auf der ersten Kopie den ursprünglichen Verkauf.
        if (x.F.Money - cash != trade.Price || x.AvailableStock("apple", 1) != 0 || Consistent(x) is { Length: > 0 })  // ↳ Prüft den vereinbarten Erlös und die vollständige Auslieferung.
            p.Note("P0 Reservierter Verkauf bucht falsch", $"{where} · zugesagt {trade.Price} €, gebucht {x.F.Money - cash} €");  // ↳ Meldet gegebenenfalls „Reservierter Verkauf bucht falsch“.
    }  // ↳ Ende von Reserved.
    static List<string> ReservedCases()  // ↳ Prüft die Erkennung einer verlorenen Sperre.
    {  // ↳ Beginn von ReservedCases.
        var notes = new List<string>();  // ↳ Sammelt unerwartete Ergebnisse der Gegenproben.
        var p = new Probe();  // ↳ Sammelt die Ergebnisse der Einzelprüfung.
        Reserved(p, Farm(apples: 5), "Gegenprobe", lose: true);  // ↳ Löst auf einem Hof mit fünf Äpfeln einen Sperrverlust aus.
        if (!p.Finds("P0 Reservierte Ware erneut angeboten")) notes.Add("P0 Reservierungsprüfung übersieht eine verlorene Sperre · " + string.Join(" · ", p.Notes));  // ↳ Meldet die fehlgeschlagene Gegenprobe.
        return notes;  // ↳ Liefert die Fehler der Gegenproben.
    }  // ↳ Ende von ReservedCases.

    // ---------------------------------------------------------------------------------------------------------------
    // Teichpflege · BP-047.09 bis BP-047.11. Teichgeräte, die gemessene Futtergabe und der Teichstrom der Nacht sind
    // eigene Wege, auf denen Geld den Hof verlässt. Ihre Vorschauen bleiben ohne Wirkung. Kauf, Gabe und eine Nacht mit
    // Belüfter führen auf zwei geladenen Kopien zum selben Hof. Teiche sind kein Rückkaufbau, Geräte gehen beim Abbau mit.
    static int Pond(Valley v)  // ↳ Legt am Hof einen Teich mit Karpfen, Schleien und Jungfischen an und misst das Wasser.
    {  // ↳ Beginn von Pond.
        if (!Spot(c => v.Build("pond", c))) throw new InvalidOperationException("Preisschutz · kein Platz für den Teich");  // ↳ Sucht wie von Hand den nächsten freien Teichplatz.
        int id = v.S.Sites.Single(s => s.Kind == "pond" && s.Owner == 0).Id;  // ↳ Merkt sich den eigenen Teich.
        void Work(string task, string key, int n = 1)  // ↳ Erteilt einen Uferauftrag und wartet, bis die Figur fertig ist.
        {  // ↳ Beginn von Work.
            var r = v.Fish(v.PreviewFishing(id, task, key, n));  // ↳ Bucht den Auftrag über dieselbe Vorschau wie das Teichfenster.
            if (!r.Ok) throw new InvalidOperationException("Preisschutz · Teich " + task + " · " + r.Message);  // ↳ Bricht mit dem Grund ab.
            for (int i = 0; i < 30000 && (v.Busy || v.Player.Next != null); i++) v.Advance(.1 / Valley.ClockRate);  // ↳ Wartet auf Hinweg und Arbeit.
        }  // ↳ Ende von Work.
        Work("fish_stock", "carp", 2);  // ↳ Zwei Karpfen für den Nachwuchs.
        Work("fish_stock", "tench", 2);  // ↳ Zwei Schleien für den Nachwuchs.
        for (int night = 0; night < 60 && v.PoolAt(id)!.Total == v.PoolAt(id)!.Adults; night++)  // ↳ Zufutter gibt es nur für Jungfische.
            if (!v.Finish().Ok) throw new InvalidOperationException("Preisschutz · Teichnacht");  // ↳ Lässt eine Nacht vergehen.
        if (v.PoolAt(id)!.Total == v.PoolAt(id)!.Adults) throw new InvalidOperationException("Preisschutz · keine Jungfische im Teich");  // ↳ Ohne Nachwuchs wäre die Gabe nicht prüfbar.
        Work("fish_probe", "carp");  // ↳ Misst das Wasser für die empfohlene Gabe des Tages.
        v.FlushNotes();  // ↳ Leert die Hinweise wie die übrigen Höfe der Probe.
        return id;  // ↳ Liefert die Kennung des Teichs.
    }  // ↳ Ende von Pond.
    static (string Name, Func<Valley, object?> Ask)[] PondViews(int id) => [  // ↳ Vorschauen der Teichpflege ohne Wirkung.
        ("Belüfter", x => x.PondDeviceBlock(id, "aerator")),  // ↳ Sperrgrund vor dem Kauf.
        ("Eisfreihalter", x => x.PondDeviceBlock(id, "deicer")),  // ↳ Sperrgrund vor dem Kauf.
        ("Teichnacht", x => x.PondPlan(x.PoolAt(id)!, x.By(id)!)),  // ↳ Strom und Sauerstoff der kommenden Nacht.
        ("Futtervorschau", x => x.FeedForecast(id, 5) is { } f ? new { f.Fed, f.Waste, f.Load } : null),  // ↳ Sättigung und Reste einer halben Ration.
        ("Futterpreis", x => x.PreviewFishing(id, "fish_feed", "carp", 1, 5)),  // ↳ Preis einer halben Ration am Ufer.
    ];  // ↳ Ende der Vorschauen.
    static (string Name, Func<Valley, Result> Act)[] PondDecisions(int id) => [  // ↳ Entscheidungen der Teichpflege auf geladenen Kopien.
        ("Belüfter", x => x.BuyPondDevice(id, "aerator")),  // ↳ Kauf des Belüfters.
        ("Eisfreihalter", x => x.BuyPondDevice(id, "deicer")),  // ↳ Kauf des Eisfreihalters.
        ("Gemessene Gabe", x => x.Fish(x.PreviewFishing(id, "fish_feed", "carp", 1, PondCare.Advice(x.PoolAt(id)!.Probe / 10.0)))),  // ↳ Zufutter nach der heutigen Messung.
        ("Nacht mit Belüfter", x => x.BuyPondDevice(id, "aerator") is { Ok: false } r ? r :  // ↳ Kauft den Belüfter, schaltet ihn ein und beendet den Tag.
            x.SetPondDevice(id, "aerator", 3) is { Ok: false } s ? s : x.Finish()),  // ↳ Der Teichstrom wird in der Nacht gebucht.
    ];  // ↳ Ende der Entscheidungen.

    static void FirstPickup()  // ↳ BP-066.10 und BP-115.03 prüfen Vorlauf, Preis und Abholbelege.
    {  // ↳ Die vierwöchige Zusage bleibt nach der ersten Teilabholung bestehen.
        static void Require(bool ok,string why){if(!ok)throw new InvalidOperationException("P0 Ersttermin · "+why);}  // ↳ Jeder Verstoß beendet auch den kurzen Preisschutzlauf.
        static string Contract(SupplyDeal d)=>JsonSerializer.Serialize(d,Data.Json);  // ↳ Im Spielstand ausschließlich den Vertrag ersetzen.
        static byte[] Changed(byte[] raw,Action<SupplyDeal> alter){  // ↳ Eine formal lesbare Testdatei erzeugen.
            var d=Load(raw).Deal!;string before=Contract(d);  // ↳ Jede Änderung beginnt auf einer eigenen Kopie.
            alter(d);return MigrationTests.Edit(raw,before,Contract(d),"BPTAL02\n");  // ↳ Den geänderten Vertrag mit neuer Prüfsumme vorlegen.
        }  // ↳ Das Original bleibt unverändert.
        static void Reject(byte[] raw,Action<SupplyDeal> alter,string why){  // ↳ Nur die fachliche Ablehnung des Vertrags zählt.
            try{Load(Changed(raw,alter));}catch(InvalidDataException e)when(e.Message.Contains("(Liefervertrag)")){return;}  // ↳ Ein Fehler im Dateikopf wäre kein Vertragsnachweis.
            throw new InvalidOperationException("P0 Ersttermin beim Laden · "+why);  // ↳ Unwidersprochen übernommene Änderungen melden.
        }  // ↳ Ende der Ladegegenprobe.
        const string k="radish";var v=Valley.Create(263);v.F.Money=200m;  // ↳ Genug Geld für die Vertragsstrafe vorhalten.
        var raw=Save(v);var cycle=new DealCycle(4,7){Start=5};  // ↳ Gleiche Wochenfolge wie bisher, aber zwei Tage später beginnen.
        var q=v.DealQuote(k,cycle,true);var standard=v.DealQuote(k);  // ↳ Beide Angebote nutzen den Kurs des Unterschriftstags.
        Require(q.Ok&&q.First==6&&q.Price==121.20m&&q.Price==standard.Price&&q.Rate?.Cycle==cycle&&  // ↳ Trotz späterer Abholung bleiben acht Stück zu je 15,15 Euro zugesagt.
            v.DealQuoteParts(k,cycle).Sum(x=>x.Amount)==q.Price,"Abholpreis am ersten Abend");  // ↳ Die sichtbare Aufschlüsselung muss auf den Cent aufgehen.
        foreach(int start in new[]{1,2,8,14,28}){  // ↳ Kürzere und längere Zusagen halten den Preis, ersetzen aber kein schon gelesenes Angebot.
            var dated=cycle with{Start=start};var proposal=v.DealQuote(k,dated,true);  // ↳ Bezieht den gewünschten Termin aus demselben Markt.
            Require(proposal.Ok&&proposal.First==v.F.Day+start&&proposal.Price==q.Price&&!v.SignDeal(q with{Schedule=dated}).Ok,"Abweichender Vorlauf "+start);  // ↳ Eine geänderte Terminfolge braucht eine neue Zustimmung.
        }  // ↳ Ende der zusätzlichen Preisvergleiche.
        foreach(int start in new[]{int.MinValue,-1,0,3,29,int.MaxValue}){  // ↳ Drei gilt ausschließlich als fehlendes Zusatzfeld.
            var invalid=cycle with{Start=start};  // ↳ Ungültige Werte nicht still auf die Standardfrist kürzen.
            Require(!v.DealQuote(k,invalid).Ok&&!v.SignDeal(q with{Schedule=invalid}).Ok,"Ungültiger Vorlauf "+start);  // ↳ Angebot und Bestätigung getrennt absichern.
        }  // ↳ Ende der ungültigen Terminwerte.
        var daily=v.DealQuote(k,cycle with{Spot=true},true);  // ↳ Eine gleiche heutige Summe macht die Zahlungsformen nicht austauschbar.
        Require(daily.Ok&&daily.Price==q.Price&&!v.SignDeal(q with{Schedule=daily.Schedule}).Ok&&!v.SignDeal(daily with{Rate=q.Rate}).Ok&&raw.SequenceEqual(Save(v)),"Unterschrift nach Preiswechsel");  // ↳ Kein rückwirkender Wechsel und keine Nebenbuchung.
        var other=v.DealQuote(k,cycle with{Start=4},true);  // ↳ Ein zulässiger Nachbartermin gilt nicht für die gewählte Zusage.
        foreach(var forged in new[]{q with{First=other.First},q with{Schedule=other.Schedule},q with{Weeks=other.Weeks},  // ↳ Tag, Folge und Einzelabende getrennt austauschen.
            q with{Rate=other.Rate},q with{Price=q.Price+.01m},q with{Rate=q.Rate! with{Unit=15.16m}}})  // ↳ Fremde Preisbelege und einzelne Centabweichungen abweisen.
            Require(!v.SignDeal(forged).Ok&&raw.SequenceEqual(Save(v)),"Geändertes Angebot angenommen oder gebucht");  // ↳ Weder Reservierung noch Zahlung vor einer gültigen Zusage.
        var old=Load(raw);Require(old.SignDeal(standard).Ok,"Standardabschluss");  // ↳ Der frühere Vertrag kennt keine Vorlaufwahl.
        var legacy=Save(Load(Changed(Save(old),d=>d.Rate=null)));  // ↳ Eine gültige Altzusage ohne Preisbeleg übernehmen.
        Require(Load(legacy).Deal?.Next==4,"Altvertrag ohne Vorlauf");  // ↳ Der alte Abholabend bleibt am vierten Tag.
        Reject(legacy,d=>d.Next=6,"Altfrist verschoben");  // ↳ Die neue Wahl darf den Altvertrag nicht nachträglich verlängern.
        Reject(legacy,d=>{d.Cycle=cycle;d.Next=6;},"Vorlauf ohne Beleg");  // ↳ Ein passend verschobener Termin braucht eine neue Zusage.
        Require(v.SignDeal(q).Ok,"Spätere Abholung bestätigen");var signed=Save(v);  // ↳ Erst jetzt besteht die Bindung.
        Reject(signed,d=>{var weaker=cycle with{Stake=20};d.Cycle=weaker;d.Rate=d.Rate! with{Cycle=weaker};d.Penalty=6.06m;},"Geringere Strafe trotz unverändertem Bonus");  // ↳ Zwei geänderte Abreden dürfen keinen höheren Vorteil erzeugen.
        Reject(signed,d=>{var stronger=cycle with{Stake=120};d.Cycle=stronger;d.Rate=d.Rate! with{Cycle=stronger};d.Penalty=36.36m;d.Bonus=58.18m;},"Anteil jenseits der höchsten erlaubten Stufe");  // ↳ Auch rechnerisch zusammenpassende Werte brauchen eine gültige Wahl.
        Reject(signed,d=>{var bad=cycle with{Start=3};d.Cycle=bad;d.Next=4;d.Rate=d.Rate! with{Cycle=bad};},"Doppelte Darstellung des Standardvorlaufs");  // ↳ Auch bei gleichem Preis und stimmigem Datum eine unzulässige Doppelbelegung abweisen.
        Reject(signed,d=>d.Next=4,"Rückfall auf Standardfrist");  // ↳ Die Frist bleibt an den gewählten Vorlauf gebunden.
        Reject(signed,d=>d.Rate=other.Rate,"Falscher Preisbeleg");  // ↳ Ein anderer Start bei identischem Kurs ist unzulässig.
        Reject(signed,d=>{d.Cycle=other.Schedule;d.Next=5;},"Abweichender Vorlauf im Vertrag");  // ↳ Termin und Folge ohne passenden Preisbeleg ablehnen.
        Reject(signed,d=>{d.Price=121.28m;d.Penalty=30.32m;d.Bonus=48.51m;d.Rate=d.Rate! with{Unit=15.16m};},"Kurs mit Folgebeträgen");  // ↳ Rechnerisch passende Summen am echten Kurs prüfen.
        v=Load(signed);  // ↳ Auf dem unveränderten geladenen Hof weiterspielen.
        while(v.F.Day<q.First){  // ↳ Das Warnfenster orientiert sich an der verbleibenden Zeit.
            Require(v.Overview().Single(x=>x.Key=="freight").Level==(q.First-v.F.Day<=3?2:1),"Warnstufe vor der Abholung");  // ↳ Der längere Vorlauf darf die höhere Stufe nicht vorziehen.
            Require(v.Finish().Ok,"Tageswechsel bis zum Abholabend");  // ↳ Echte Tage ohne Verschieben der Spieluhr durchlaufen.
        }  // ↳ Am vereinbarten Tag ist die gesamte Menge offen.
        Stock(v,k,2);var due=Save(v);var loaded=Load(due);var deal=loaded.Deal!;  // ↳ Zwei echte Stück machen einen unberechtigten Warenabgang sichtbar.
        var later=cycle with{Start=6};deal.Cycle=later;deal.Rate=q.Rate! with{Cycle=later};deal.Next=q.First+1;  // ↳ Die ansonsten plausible Verschiebung um einen Abend verletzt die bereits erteilte Zusage.
        Require(!loaded.Finish().Ok,"Abrechnung nach Vertragswechsel");  // ↳ Die ursprüngliche Zusage schützt den laufenden Hof.
        deal.Cycle=cycle;deal.Rate=q.Rate;deal.Next=q.First;  // ↳ Nur die absichtlichen Änderungen zurücknehmen.
        Require(due.SequenceEqual(Save(loaded)),"Geld, Vorrat oder Tag nach Ablehnung verändert");  // ↳ Die Referenz umfasst auch Bücher und Chargen.
        Require(loaded.Finish().Ok,"Ursprüngliche Teilabholung");var paid=Save(loaded);  // ↳ Die Übergabe legt den Abend im Warenbeleg fest.
        var slip=Load(paid).Deal!.Pickups!.Single();  // ↳ Genau ein Beleg für den ersten Abend.
        Require(slip.Day==6&&slip.Units==2&&slip.Paid==30.30m&&slip.Fee==30.30m,"Teilbetrag und Strafe getrennt");  // ↳ Zahlung und Strafe gleichen sich auf den Cent aus.
        Reject(paid,d=>{d.Cycle=other.Schedule;d.Rate=other.Rate;d.Next--;},"Erster Abend widerspricht Teilbeleg");  // ↳ Der gebuchte Abend begrenzt auch gemeinsam verschobene Termine.
        Reject(paid,d=>d.Pickups=d.Pickups!.SetItem(0,slip with{Day=5}),"Verschobener Abholbeleg");  // ↳ Den bestätigten Abend nicht allein zurückdatieren.
        Console.WriteLine("OK TERMINBINDUNG · Tag 6 zu 121,20 € · Warnfenster drei Tage · Altvertrag, Preisbindung und Teilbeleg vor und nach Laden");  // ↳ Eindeutiger Nachweis im Preisschutzlauf.
    }  // ↳ Ende der Gegenproben zur ersten Abholung.

    // ---------------------------------------------------------------------------------------------------------------
    // Imkerei (BP-052.01): Volk kaufen, durchsehen, füttern, abgeben und Honig ernten. Jede Vorschau bleibt ohne Wirkung
    // und gleich, dieselbe Arbeit auf zwei geladenen Kopien führt zum selben Hof, Volk, Futter und Gläser werden genau
    // einmal bezahlt, Ware entsteht nur bei der Ernte, und der Bienenstand hat keinen Rückkauf.
    static void Bees(Probe p)  // ↳ Drei Bienenstände auf dem Vergleichshof.
    {  // ↳ Beginn von Bees.
        int notes = p.Notes.Count;  // ↳ Befunde vor diesem Vorgang.
        var v = Farm();  // ↳ Der gewohnte Prüfhof mit 3.000 €.
        var ids = new int[3];  // ↳ Stand mit starkem Volk, leerer Stand und Stand mit schwachem Volk.
        for (int i = 0; i < 3; i++)  // ↳ Drei Stände über den regulären Baubefehl.
        {  // ↳ Beginn von Schleife.
            if (!Spot(c => v.Build("hive", c))) throw new InvalidOperationException("Preisschutz · kein Platz für den Bienenstand");  // ↳ Ohne Stand keine Probe.
            ids[i] = v.S.Sites.Last(x => x.Kind == "hive").Id;  // ↳ Der zuletzt gebaute Stand.
        }  // ↳ Ende von Schleife.
        var strong = v.Colony(ids[0])!; strong.Bees = 30000; strong.Stores = 6000; strong.Honey = 3000; strong.Since = v.F.Day;  // ↳ Starkes Volk mit drei Kilo Honig.
        var weak = v.Colony(ids[2])!; weak.Bees = 12000; weak.Stores = 6000; weak.Since = v.F.Day;  // ↳ Volk ohne erntbaren Honig, bereit für Futter.
        v.S.Apiary!.Bought = 2; v = Load(Save(v));  // ↳ Zwei gekaufte Völker als gültiger Spielstand.
        Stock(v, "wachs", 5); v.S.Apiary!.Plates = 5; v.F.Collection["wachs"] = 5; v = Load(Save(v));  // ↳ Fünf Wachsplatten aus früheren Ernten für die Kerzen.
        Previewed(p, v, "Imkerei", [  // ↳ Alle Vorschauen am Bienenstand.
            ("Volk kaufen", x => x.PreviewBees(ids[1], "bee_buy")),  // ↳ Kauf für die leere Beute.
            ("Durchsicht", x => x.PreviewBees(ids[0], "bee_check")),  // ↳ Durchsicht des starken Volks.
            ("Honigernte", x => x.PreviewBees(ids[0], "bee_harvest")),  // ↳ Ernte mit Glaskosten.
            ("Winterfutter", x => x.PreviewBees(ids[2], "bee_feed")),  // ↳ Futter für das schwache Volk.
            ("Volk abgeben", x => x.PreviewBees(ids[2], "bee_give")),  // ↳ Abgabe ohne Erlös.
            ("Kerzen ziehen", x => x.PreviewBees(ids[1], "bee_candle")),  // ↳ Kerzen an der leeren Beute mit Dochtkosten.
            ("Tracht", x => x.ShownForage()),  // ↳ Anzeige der Tagestracht.
        ]);  // ↳ Ende der Vorschauen.
        Reloaded(p, v, "Imkerei", [  // ↳ Dieselben Arbeiten auf geladenen Kopien.
            ("Volk kaufen", x => x.Beekeeping(ids[1], "bee_buy")),  // ↳ Kauf erst am Stand.
            ("Durchsicht", x => x.Beekeeping(ids[0], "bee_check")),  // ↳ Durchsicht ohne Kosten.
            ("Honigernte", x => x.Beekeeping(ids[0], "bee_harvest")),  // ↳ Ernte mit Heimweg.
            ("Winterfutter", x => x.Beekeeping(ids[2], "bee_feed")),  // ↳ Futter mit Buchung.
            ("Kerzen ziehen", x => x.Beekeeping(ids[1], "bee_candle")),  // ↳ Dochte erst am Stand.
        ]);  // ↳ Ende der Entscheidungen.
        foreach (var (tool, site) in new[] { ("bee_buy", ids[1]), ("bee_check", ids[0]), ("bee_harvest", ids[0]), ("bee_feed", ids[2]), ("bee_give", ids[2]), ("bee_candle", ids[1]) })  // ↳ Jede Arbeit auf eigener Kopie.
        {  // ↳ Beginn von Schleife.
            var x = Load(Save(v)); decimal cash = x.F.Money; int units = Units(x), honey = x.Colony(site)!.Honey, drip = x.S.Apiary!.Drip;  // ↳ Kasse, Ware, Honigraum und Ziehtopf vorher.
            var quote = x.PreviewBees(site, tool);  // ↳ Angebot der Vorschau.
            p.Bought++;  // ↳ Zählt den geprüften Kaufweg.
            if (!quote.Ok || !x.Beekeeping(site, tool).Ok) { p.Note("P0 Imkerei lehnt eine gültige Arbeit ab", $"{tool} · {quote.Problem}"); continue; }  // ↳ Jede Arbeit ist hier zulässig.
            Drain(x);  // ↳ Arbeit und Heimweg abschließen.
            if (x.F.Money != cash - quote.Cost) p.Note("P0 Imkerei bucht nicht genau den Vorschaubetrag", $"{tool} · {cash} € − {quote.Cost} € ≠ {x.F.Money} €");  // ↳ Genau einmal bezahlt.
            int made = tool == "bee_harvest" ? quote.Units + quote.Plates : tool == "bee_candle" ? quote.Units - quote.Plates : 0;  // ↳ Die Ernte bringt Gläser und Platten, ein Gang macht Platten zu Kerzen.
            if (Units(x) != units + made) p.Note("P0 Imkerei vermehrt oder verliert Ware", $"{tool} · {units} + {made} ≠ {Units(x)}");  // ↳ Ware genau aus der Ernte.
            if (tool == "bee_harvest" && x.Colony(site)!.Honey != honey - quote.Units * Apiary.JarGrams) p.Note("P0 Honigernte entnimmt eine andere Menge", $"{honey} g − {quote.Units} Gläser ≠ {x.Colony(site)!.Honey} g");  // ↳ Jedes Glas leert genau 250 g aus dem Honigraum.
            if (tool == "bee_candle" && (quote.Units == 0 || x.S.Apiary!.Drip != drip + quote.Plates * Apiary.PlateGrams - quote.Units * Apiary.CandleGrams)) p.Note("P0 Kerzen verbrauchen eine andere Wachsmenge", $"{drip} g + {quote.Plates} Platten − {quote.Units} Kerzen ≠ {x.S.Apiary!.Drip} g");  // ↳ Jede Kerze nimmt genau 40 g, der Rest bleibt im Ziehtopf.
            if (Consistent(x) is { Length: > 0 } broken) p.Note("P0 Ware nach der Imkerei ohne eindeutige Charge", $"{tool} · {broken}");  // ↳ Chargen und Lager stimmen.
        }  // ↳ Ende von Schleife.
        p.Bought++;  // ↳ Zählt den Rückkaufweg.
        if (v.Buyback(ids[1]).Ok) p.Note("P0 Bienenstand hat einen Rückkauf", "leerer Stand");  // ↳ Der Stand bringt beim Abbau kein Geld.
        if (p.Notes.Count == notes)  // ↳ Nur ohne neuen Befund melden.
            Console.WriteLine("OK IMKEREI IM PREISSCHUTZ · 7 Vorschauen ohne Wirkung, 5 Arbeiten nach Laden gleich, Volk, Futter, Gläser und Dochte genau einmal bezahlt, Ware nur aus der Ernte, Kerzen nur aus eigenem Wachs, kein Rückkauf des Stands");  // ↳ Eigener Nachweis im Preisschutzlauf.
    }  // ↳ Ende von Bees.

    // ---------------------------------------------------------------------------------------------------------------
    // Für den vollen Kernlauf: alle Proben auf drei Höfen, dazu alle Gegenproben. Scheitert an jedem Befund P0 bis P2.
    // Fallobst (BP-034.13): Ware erreicht den Hof über das Sichten am Haus. Das Weltmenü an Baum und Haus bucht beim
    // Ansehen nichts, Auflesen und Sichten führen auf zwei geladenen Kopien zum selben Hof.
    static void Windfall(Probe p)  // ↳ Hof mit gefüllter Fallobstkiste und frischem Fallobst unter dem Bestäuber.
    {  // ↳ Beginn von Windfall.
        var (v, _, donor, _) = WindfallTests.Gathered();  // ↳ Discovery aufgelesen und noch nicht gesichtet.
        Previewed(p, v, "Fallobsthof", [("Fallobst am Baum", x => x.ActionsAt(donor)), ("Fallobst am Haus", x => x.ActionsAt(x.Home.Id))]);  // ↳ Weltmenü ohne Wirkung.
        Reloaded(p, v, "Fallobsthof", [("Fallobst auflesen", x => x.Perform(donor, Valley.GatherWork)), ("Fallobst sichten", x => x.Perform(x.Home.Id, Valley.SortWork))]);  // ↳ Gleiche Buchung auf zwei Kopien.
    }  // ↳ Ende von Windfall.
    // Streifzug ins Umland (BP-093.01): Ware erreicht den Hof aus Talwald, Talbach und Talhang (BP-093.04), Geld
    // verlässt ihn nur über die Tageskarte. Vorschau, Funde und Wanderweg ändern nichts, derselbe Gang führt auf zwei geladenen Kopien zum selben
    // Hof, die Kasse sinkt genau um den Vorschaubetrag und die Ware wächst genau um die festen Funde.
    static void Roam(Probe p)  // ↳ Vergleichshof mit Angel.
    {  // ↳ Beginn von Roam.
        int notes = p.Notes.Count;  // ↳ Befunde vor diesem Vorgang.
        var v = Farm();  // ↳ Der gewohnte Prüfhof mit 3.000 €.
        if (!v.BuyRod().Ok) throw new InvalidOperationException("Preisschutz · Angel");  // ↳ Ohne Angel kein Gang an den Bach.
        v = Load(Save(v));  // ↳ Gültiger Spielstand mit Angel.
        Previewed(p, v, "Umland", [  // ↳ Alle Vorschauen des Umlands.
            ("Talwald", x => x.PreviewForay(Outskirts.Forest)),  // ↳ Angebot im Wald.
            ("Talbach", x => x.PreviewForay(Outskirts.Brook)),  // ↳ Angebot am Bach mit Tageskarte.
            ("Talhang", x => x.PreviewForay(Outskirts.Hill)),  // ↳ Angebot am Hang ohne Kosten.
            ("Funde im Talwald", x => x.ForayFinds(Outskirts.Forest).Select(f => $"{f.Good.Key} {f.N} {f.Q}").ToArray()),  // ↳ Feste Funde ohne Zufallszug.
            ("Funde am Talbach", x => x.ForayFinds(Outskirts.Brook).Select(f => $"{f.Good.Key} {f.N} {f.Q}").ToArray()),  // ↳ Fester Fang ohne Zufallszug.
            ("Funde am Talhang", x => x.ForayFinds(Outskirts.Hill).Select(f => $"{f.Good.Key} {f.N} {f.Q}").ToArray()),  // ↳ Feste Funde am Hang ohne Zufallszug.
            ("Wanderweg", x => x.Trailhead()),  // ↳ Wahl des Randfelds.
        ]);  // ↳ Ende der Vorschauen.
        Reloaded(p, v, "Umland", [  // ↳ Dieselben Gänge auf geladenen Kopien.
            ("Talwald", x => x.Foray(x.PreviewForay(Outskirts.Forest))),  // ↳ Sammeln im Wald.
            ("Talbach", x => x.Foray(x.PreviewForay(Outskirts.Brook))),  // ↳ Angeln mit Tageskarte.
            ("Talhang", x => x.Foray(x.PreviewForay(Outskirts.Hill))),  // ↳ Sammeln am Hang.
        ]);  // ↳ Ende der Entscheidungen.
        foreach (var place in Outskirts.Places.Select(o => o.Key))  // ↳ Jeder der drei Orte auf eigener Kopie.
        {  // ↳ Beginn von Schleife.
            var x = Load(Save(v)); decimal cash = x.F.Money; int units = Units(x);  // ↳ Kasse und Ware vorher.
            var quote = x.PreviewForay(place); int found = x.ForayFinds(place).Sum(f => f.N);  // ↳ Angebot und feste Funde.
            p.Bought++;  // ↳ Zählt den geprüften Weg.
            if (!quote.Ok || !x.Foray(quote).Ok) { p.Note("P0 Umland lehnt einen gültigen Streifzug ab", $"{place} · {quote.Problem}"); continue; }  // ↳ Beide Gänge sind hier zulässig.
            Drain(x);  // ↳ Gang und Heimweg abschließen.
            if (x.F.Money != cash - quote.Cost) p.Note("P0 Umland bucht nicht genau den Vorschaubetrag", $"{place} · {cash} € − {quote.Cost} € ≠ {x.F.Money} €");  // ↳ Tageskarte genau einmal.
            if (Units(x) != units + found) p.Note("P0 Umland vermehrt oder verliert Ware", $"{place} · {units} + {found} ≠ {Units(x)}");  // ↳ Ware genau aus den Funden.
            if (x.PreviewForay(place).Ok || x.Foray(quote).Ok) p.Note("P0 Umland erlaubt einen zweiten Gang am selben Tag", place);  // ↳ Ein Gang je Ort und Tag.
            if (Consistent(x) is { Length: > 0 } broken) p.Note("P0 Ware aus dem Umland ohne eindeutige Charge", $"{place} · {broken}");  // ↳ Chargen und Lager stimmen.
        }  // ↳ Ende von Schleife.
        if (p.Notes.Count == notes)  // ↳ Nur ohne neuen Befund melden.
            Console.WriteLine("OK UMLAND IM PREISSCHUTZ · 7 Vorschauen ohne Wirkung, 3 Streifzüge nach Laden gleich, Tageskarte genau einmal bezahlt, Ware nur aus festen Funden, kein zweiter Gang am selben Tag");  // ↳ Nachweis im Kernlauf und im Kurzlauf --preisschutz.
    }  // ↳ Ende von Roam.
    // Räucherkammer (BP-047.13): Geld verlässt den Hof nur für die Späne, Ware entsteht nur aus eigenen frischen Fischen.
    // Vorschau und Weltmenü ändern nichts, derselbe Gang führt auf zwei geladenen Kopien zum selben Hof, die Kasse sinkt
    // genau um den Vorschaubetrag und jeder Fisch wird genau ein Räucherfisch derselben Güte.
    static void Smoked(Probe p)  // ↳ Vergleichshof mit Räucherkammer, Karpfen und Bachforellen.
    {  // ↳ Beginn von Smoked.
        int notes = p.Notes.Count;  // ↳ Befunde vor diesem Vorgang.
        var v = Farm();  // ↳ Der gewohnte Prüfhof mit 3.000 €.
        if (!Spot(c => v.Build(Smokery.Kind, c))) throw new InvalidOperationException("Preisschutz · kein Platz für die Räucherkammer");  // ↳ Ohne Räucherhaus keine Probe.
        int id = v.S.Sites.Last(x => x.Kind == Smokery.Kind).Id;  // ↳ Die gerade gebaute Räucherkammer.
        Stock(v, "carp", 4); Stock(v, "forelle", 2); v = Load(Save(v));  // ↳ Frischer Fang aus Teich und Talbach als gültiger Spielstand.
        Previewed(p, v, "Räucherkammer", [  // ↳ Alle Vorschauen an der Räucherkammer.
            ("Karpfen räuchern", x => x.PreviewSmoke(id, "carp", 1, 4)),  // ↳ Vier Karpfen mit Spänen.
            ("Forellen räuchern", x => x.PreviewSmoke(id, "forelle", 1, 2)),  // ↳ Zwei Bachforellen mit Spänen.
            ("Vorschlag", x => x.SmokeChoice("carp")),  // ↳ Güte und Menge des Vorschlags.
            ("Weltmenü", x => x.ActionsAt(id)),  // ↳ Handgriffe an der Räucherkammer.
        ]);  // ↳ Ende der Vorschauen.
        Reloaded(p, v, "Räucherkammer", [  // ↳ Dieselben Gänge auf geladenen Kopien.
            ("Karpfen räuchern", x => x.Smoke(id, "carp", 1, 4)),  // ↳ Späne erst an der Räucherkammer.
            ("Forellen räuchern", x => x.Smoke(id, "forelle", 1, 2)),  // ↳ Ebenso für den Fang vom Talbach.
            ("Weltmenü", x => x.Perform(id, Smokery.Tool + ".carp")),  // ↳ Derselbe Gang über das Weltmenü.
        ]);  // ↳ Ende der Entscheidungen.
        foreach (var (fish, n) in new[] { ("carp", 4), ("forelle", 2) })  // ↳ Jeder Gang auf eigener Kopie.
        {  // ↳ Beginn von Schleife.
            var x = Load(Save(v)); decimal cash = x.F.Money; int units = Units(x), raw = x.AvailableStock(fish, 1);  // ↳ Kasse, Ware und frischer Fisch vorher.
            var quote = x.PreviewSmoke(id, fish, 1, n);  // ↳ Angebot der Vorschau.
            p.Bought++;  // ↳ Zählt den geprüften Weg.
            if (!quote.Ok || !x.Smoke(id, fish, 1, n).Ok) { p.Note("P0 Räucherkammer lehnt einen gültigen Gang ab", $"{fish} · {quote.Problem}"); continue; }  // ↳ Beide Gänge sind hier zulässig.
            Drain(x);  // ↳ Gang und Heimweg abschließen.
            if (x.F.Money != cash - quote.Cost) p.Note("P0 Räucherkammer bucht nicht genau den Vorschaubetrag", $"{fish} · {cash} € − {quote.Cost} € ≠ {x.F.Money} €");  // ↳ Späne genau einmal.
            if (Units(x) != units || x.AvailableStock(fish, 1) != raw - n || x.AvailableStock(quote.Product!.Key, 1) != n)  // ↳ Jeder Fisch wird genau ein Räucherfisch.
                p.Note("P0 Räucherkammer vermehrt oder verliert Ware", $"{fish} · {units} Stück, {raw} − {n} frisch ≠ {x.AvailableStock(fish, 1)}");  // ↳ Nennt Fisch und Menge.
            if (Consistent(x) is { Length: > 0 } broken) p.Note("P0 Räucherfisch ohne eindeutige Charge", $"{fish} · {broken}");  // ↳ Chargen und Lager stimmen.
        }  // ↳ Ende von Schleife.
        p.Bought++;  // ↳ Zählt den Rückkaufweg.
        if (v.Buyback(id).Ok) p.Note("P0 Räucherkammer hat einen Rückkauf", "leeres Räucherhaus");  // ↳ Das Räucherhaus bringt beim Abbau kein Geld.
        if (p.Notes.Count == notes)  // ↳ Nur ohne neuen Befund melden.
            Console.WriteLine("OK RÄUCHERKAMMER IM PREISSCHUTZ · 4 Vorschauen ohne Wirkung, 3 Gänge nach Laden gleich, Späne genau einmal bezahlt, jeder Fisch genau ein Räucherfisch, kein Rückkauf der Räucherkammer");  // ↳ Nachweis im Kernlauf und im Kurzlauf.
    }  // ↳ Ende von Smoked.
    // Landkarte (BP-012.01): Ware erreicht den Hof aus einem Gebiet der Gegend, Geld verlässt ihn dabei nicht. Vorschau,
    // Funde, Ausgang und Ansicht ändern nichts, derselbe Gang führt auf zwei geladenen Kopien zum selben Hof, die Kasse
    // bleibt gleich und die Ware wächst genau um die festen Funde des Gebiets. Ein Gang zu einer Fundstelle (BP-012.02)
    // bringt Fundstücke, aber weder Geld noch Ware.
    static void Survey(Probe p)  // ↳ Vergleichshof mit einem Nachbargebiet, in dem im Frühling etwas wächst.
    {  // ↳ Beginn von Survey.
        int notes = p.Notes.Count;  // ↳ Befunde vor diesem Vorgang.
        var v = Farm();  // ↳ Der gewohnte Prüfhof mit 3.000 €.
        var t = Enumerable.Range(0, 9).Select(i => new Tract(i % 3 - 1, i / 3 - 1)).Where(a => v.LevelOf(a) == TractLevel.Seen)  // ↳ Nachbargebiete des Hofs im Nebelrand.
            .OrderByDescending(a => v.TractFinds(a).Sum(f => f.N)).ThenBy(a => a.X).ThenBy(a => a.Z).First();  // ↳ Das ergiebigste zuerst, damit Ware ins Lager kommt.
        Previewed(p, v, "Landkarte", [  // ↳ Alle Vorschauen der Landkarte.
            ("Gebiet", x => x.PreviewForay(t.Key)),  // ↳ Angebot für den Gang.
            ("Funde im Gebiet", x => x.TractFinds(t).Select(f => $"{f.Good.Key} {f.N} {f.Q}").ToArray()),  // ↳ Feste Funde ohne Zufallszug.
            ("Ausgang", x => x.Gate(t)),  // ↳ Wahl des Randfelds.
            ("Ansicht", x => x.TractInfo(t)),  // ↳ Wissensstand der Karte.
        ]);  // ↳ Ende der Vorschauen.
        Reloaded(p, v, "Landkarte", [("Gebiet erkunden", x => x.Foray(x.PreviewForay(t.Key)))]);  // ↳ Derselbe Gang auf geladenen Kopien.
        var y = Load(Save(v)); decimal cash = y.F.Money; int units = Units(y);  // ↳ Kasse und Ware vorher.
        var quote = y.PreviewForay(t.Key); int found = y.TractFinds(t).Sum(f => f.N);  // ↳ Angebot und feste Funde.
        p.Bought++;  // ↳ Zählt den geprüften Weg.
        if (!quote.Ok || !y.Foray(quote).Ok) p.Note("P0 Landkarte lehnt einen gültigen Gang ab", $"{t.Id} · {quote.Problem}");  // ↳ Der Gang ist hier zulässig.
        else  // ↳ Gang bis zum Ende.
        {  // ↳ Beginn des Gangs.
            Drain(y);  // ↳ Gang und Heimweg abschließen.
            if (y.F.Money != cash || quote.Cost != 0) p.Note("P0 Landkarte bucht Geld", $"{t.Id} · {cash} € ≠ {y.F.Money} €");  // ↳ Erkunden kostet nichts.
            if (Units(y) != units + found) p.Note("P0 Landkarte vermehrt oder verliert Ware", $"{t.Id} · {units} + {found} ≠ {Units(y)}");  // ↳ Ware genau aus den Funden.
            if (y.PreviewForay(t.Key).Ok || y.Foray(quote).Ok) p.Note("P0 Landkarte erlaubt einen zweiten Gang am selben Tag", t.Id);  // ↳ Ein Gang je Gebiet und Tag.
            if (Consistent(y) is { Length: > 0 } broken) p.Note("P0 Ware aus einem Gebiet ohne eindeutige Charge", $"{t.Id} · {broken}");  // ↳ Chargen und Lager stimmen.
        }  // ↳ Ende des Gangs.
        // Fundstelle (BP-012.02): Beute bringt weder Geld noch Ware. Nächster verlassener Ort, dessen erstes Behältnis ein Stück enthält.
        var z = Load(Save(v));  // ↳ Frische Kopie des Vergleichshofs.
        var spot = Enumerable.Range(0, 625).Select(i => new Tract(i % 25 - 12, i / 25 - 12)).Where(a => z.RelicSiteIn(a) is { } s && z.RelicIn(a, 0, s, _ => false) != null)  // ↳ Fundstellen mit Stück.
            .OrderBy(a => a.Ring).ThenBy(a => a.X).ThenBy(a => a.Z).First();  // ↳ Die nächste zuerst.
        if (!z.Reachable(spot)) { TractTests.Chain(z, spot); z = Load(Save(z)); }  // ↳ Weg dorthin erkundet, Buch gültig.
        Previewed(p, z, "Fundstelle", [("Behältnisse", x => x.RelicBoxes(spot).Select(b => $"{b.Box} {b.Searched} {b.Relic?.Key}").ToArray()), ("Gang", x => x.PreviewForay(spot.Key))]);  // ↳ Ansehen ändert nichts.
        Reloaded(p, z, "Fundstelle", [("Fundstelle durchsuchen", x => x.Foray(x.PreviewForay(spot.Key)))]);  // ↳ Derselbe Gang auf geladenen Kopien.
        decimal before = z.F.Money; int stock = Units(z); int wild = z.TractFinds(spot).Sum(f => f.N); var trip = z.PreviewForay(spot.Key);  // ↳ Kasse, Ware und Angebot vorher.
        p.Bought++;  // ↳ Zählt den geprüften Weg.
        if (!trip.Ok || !z.Foray(trip).Ok) p.Note("P0 Fundstelle lehnt einen gültigen Gang ab", $"{spot.Id} · {trip.Problem}");  // ↳ Der Gang ist hier zulässig.
        else  // ↳ Gang bis zum Ende.
        {  // ↳ Beginn des Gangs.
            Drain(z);  // ↳ Gang und Heimweg abschließen.
            if (z.F.Money != before) p.Note("P0 Fundstelle bucht Geld", $"{spot.Id} · {before} € ≠ {z.F.Money} €");  // ↳ Beute ist kein Geld.
            if (Units(z) != stock + wild) p.Note("P0 Fundstelle bringt Ware", $"{spot.Id} · {stock} + {wild} ≠ {Units(z)}");  // ↳ Beute ist keine Ware.
            if (z.RelicCount == 0) p.Note("P0 Fundstelle ohne Fundstück", spot.Id);  // ↳ Das erste Behältnis enthält ein Stück.
            if (Consistent(z) is { Length: > 0 } broken) p.Note("P0 Ware nach einer Fundstelle ohne eindeutige Charge", $"{spot.Id} · {broken}");  // ↳ Chargen und Lager stimmen.
        }  // ↳ Ende des Gangs.
        if (p.Notes.Count == notes)  // ↳ Nur ohne neuen Befund melden.
            Console.WriteLine($"OK LANDKARTE IM PREISSCHUTZ · 4 Vorschauen ohne Wirkung, ein Gang ins Gebiet {t.Id} nach Laden gleich, ohne Kosten, {found} Stück Ware nur aus festen Funden, kein zweiter Gang am selben Tag · Fundstelle {spot.Id} mit {z.RelicCount} Fundstücken ohne Geld und ohne Ware");  // ↳ Nachweis im Kernlauf.
    }  // ↳ Ende von Survey.
    // Heu aus der eigenen Mahd (BP-052.05): Heu erreicht den Heuboden ohne Geld. Mähvorschau und Heumenge ändern nichts,
    // derselbe Schnitt führt auf zwei geladenen Kopien zum selben Hof, und genau die angekündigte Menge kommt auf den Boden,
    // ohne Kasse oder Lager zu bewegen. Bei Regen bleibt der Heuboden unberührt.
    static void Mown(Probe p)  // ↳ Vergleichshof mit Offenstall und halb leerem Heuboden.
    {  // ↳ Beginn von Mown.
        int notes = p.Notes.Count;  // ↳ Befunde vor diesem Vorgang.
        var v = Farm();  // ↳ Der gewohnte Prüfhof mit 3.000 €.
        if (!Spot(c => v.Build(Pasture.Kind, c))) throw new InvalidOperationException("Preisschutz · kein Platz für den Offenstall");  // ↳ Ohne Stall kein Heuboden.
        v.StoreHay(Pasture.LoftGrams / 2, "Kauf"); v.F.Weather = "sun"; v = Load(Save(v));  // ↳ 60 kg Platz an einem trockenen Tag als gültiger Spielstand.
        var lawn = (from x in Enumerable.Range(-12, 25) from z in Enumerable.Range(-12, 25) select new Cell(v.Home.Door.X + x, v.Home.Door.Z + z))  // ↳ Felder um die Haustür.
            .First(c => v.CanTend("mow", c).Ok && v.CuttingArea(c).Count() == 9);  // ↳ Ein ganzer Halt auf der eigenen Wiese.
        Previewed(p, v, "Heu aus der Mahd", [("Mähvorschau", x => x.CanTend("mow", lawn)), ("Heumenge", x => x.HayFromCut(x.MowingHay(lawn, 511))),  // ↳ Vorschau am Standort der Vegetationskarte und Menge.
            ("Flächenvorschau", x => x.InspectMowing(x.CuttingArea(lawn), false, out _, out _))]);  // ↳ Wiesenpinsel ohne Auftrag.
        Reloaded(p, v, "Heu aus der Mahd", [("Mähen", x => x.Order("mow", lawn)), ("Wiesenpinsel", x => x.MowBrush(x.CuttingArea(lawn)))]);  // ↳ Derselbe Schnitt auf geladenen Kopien.
        foreach (string sky in new[] { "sun", "rain" })  // ↳ Ein trockener und ein nasser Tag.
        {  // ↳ Beginn von Schleife.
            var x = Load(Save(v)); x.F.Weather = sky; decimal cash = x.F.Money; int units = Units(x), stored = x.S.Pasture!.Stored, hay = x.HayFromCut(x.MowingHay(lawn, 511));  // ↳ Kasse, Ware, Heuboden und Vorschau vorher.
            p.Bought++;  // ↳ Zählt den geprüften Weg.
            if ((hay > 0) != (sky == "sun") || !x.Order("mow", lawn).Ok) { p.Note("P0 Mahd bringt Heu gegen das Wetter", $"{sky} · {hay} g · {x.CanTend("mow", lawn).Message}"); continue; }  // ↳ Nur ein trockener Tag bringt Heu.
            Drain(x);  // ↳ Weg und Schnitt abschließen.
            if (x.F.Money != cash || Units(x) != units || x.S.Pasture!.Stored != stored + hay)  // ↳ Genau die angekündigte Menge, ohne Geld und Ware.
                p.Note("P0 Heu aus der Mahd weicht von der Vorschau ab", $"{sky} · {stored} g + {hay} g ≠ {x.S.Pasture!.Stored} g · {cash} € → {x.F.Money} € · {units} → {Units(x)} Stück");  // ↳ Nennt Heu, Kasse und Ware.
        }  // ↳ Ende von Schleife.
        if (p.Notes.Count == notes)  // ↳ Nur ohne neuen Befund melden.
            Console.WriteLine("OK HEU AUS DER MAHD IM PREISSCHUTZ · 3 Vorschauen ohne Wirkung, Mähen und Wiesenpinsel nach Laden gleich, Heu nur an einem trockenen Tag in der angekündigten Menge, ohne Geld und Ware");  // ↳ Nachweis im Kernlauf und im Kurzlauf --preisschutz.
    }  // ↳ Ende von Mown.
    // Nachbardörfer (BP-012.03): Ware verlässt den Hof erst mit der Rückkehr aus dem Dorf, das Geld kommt genau in der
    // angekündigten Höhe. Waren, Angebot und Stadthinweis ändern beim Ansehen nichts, derselbe Gang führt auf zwei geladenen
    // Kopien zum selben Hof, die gebundene Ware ist bis dahin für keinen anderen Verkauf frei, der Talmarkt bleibt unberührt,
    // mehr Stück bringen je Stück nie mehr Geld, und ein zweiter Gang in dasselbe Dorf ist erst am nächsten Tag möglich.
    static void Towns(Probe p)  // ↳ Vergleichshof mit erkundetem Weg ins nächste Dorf, das Obst und Gemüse kauft.
    {  // ↳ Beginn von Towns.
        int notes = p.Notes.Count;  // ↳ Befunde vor diesem Vorgang.
        var v = Farm();  // ↳ Der gewohnte Prüfhof mit Äpfeln und Möhren.
        var town = Townships.All(v.S.Seed).Values.Where(t => !t.Town && t.Groups.Contains("obst") && t.Groups.Contains("gemuese"))  // ↳ Dörfer für beide Waren.
            .OrderBy(t => t.At.Ring).ThenBy(t => t.At.X).ThenBy(t => t.At.Z).First();  // ↳ Das nächste zuerst.
        TownTests.Explore(v, town.At); v = Load(Save(v));  // ↳ Weg und Dorf erkundet, gültiger Spielstand.
        int apples = Math.Min(3, v.TownRoom(town, "obst", v.F.Day)), carrots = Math.Min(3, v.TownRoom(town, "gemuese", v.F.Day));  // ↳ Ohne Korb und Schubkarre trägt die Hofperson sechs Stück.
        TownPick[] pick = [new("apple", 1, apples), new("carrot", 1, carrots)];  // ↳ Dieselbe Auswahl für alle Kopien.
        Previewed(p, v, "Nachbardörfer", [  // ↳ Alle Vorschauen des Dorffensters.
            ("Waren im Dorf", x => x.TownWares(town)),  // ↳ Preise und freie Mengen.
            ("Gang ins Dorf", x => x.PreviewTown(town.At, pick)),  // ↳ Angebot für den Gang.
            ("Hinweis auf die Stadt", x => x.CityHint() is { } h ? $"{h.Name} {h.Way} {h.Ring}" : null),  // ↳ Richtung und Entfernung.
        ]);  // ↳ Ende der Vorschauen.
        Reloaded(p, v, "Nachbardörfer", [("Gang ins Dorf", x => x.GoToTown(x.PreviewTown(town.At, pick)))]);  // ↳ Derselbe Gang auf geladenen Kopien.
        var y = Load(Save(v)); decimal cash = y.F.Money; int units = Units(y), supply = y.F.Market["apple"].Supply + y.F.Market["carrot"].Supply;  // ↳ Kasse, Ware und Talmarkt vorher.
        var quote = y.PreviewTown(town.At, pick); var one = y.PreviewTown(town.At, [new("apple", 1, 1)]);  // ↳ Angebot und Preis des ersten Apfels.
        p.Bought++;  // ↳ Zählt den geprüften Weg.
        if (quote.Ok && one.Ok && quote.Lines[0].Value > one.Total * apples) p.Note("P0 Nachbardorf zahlt für mehr Stück mehr je Stück", $"{town.Name} · {quote.Lines[0].Value} € > {apples} × {one.Total} €");  // ↳ Menge senkt den Preis.
        if (!quote.Ok || !y.GoToTown(quote).Ok) p.Note("P0 Nachbardorf lehnt einen gültigen Gang ab", $"{town.Name} · {quote.Problem}");  // ↳ Der Gang ist hier zulässig.
        else  // ↳ Gang bis zum Ende.
        {  // ↳ Beginn des Gangs.
            if (y.FreeForSale("apple", 1) != 12 - apples || y.FreeForSale("carrot", 1) != 12 - carrots || Units(y) != units) p.Note("P0 Ware für das Nachbardorf ist nicht gebunden", town.Name);  // ↳ Bis zur Rückkehr im Lager, aber gesperrt.
            if (y.F.Money != cash) p.Note("P0 Nachbardorf zahlt vor der Rückkehr", town.Name);  // ↳ Geld erst am Ende.
            if (Consistent(y) is { Length: > 0 } held) p.Note("P0 Ware unterwegs ohne eindeutige Charge", $"{town.Name} · {held}");  // ↳ Keine doppelte Bindung.
            Drain(y);  // ↳ Gang und Heimweg abschließen.
            if (y.F.Money != cash + quote.Total) p.Note("P0 Nachbardorf zahlt anders als angekündigt", $"{town.Name} · {cash} + {quote.Total} ≠ {y.F.Money}");  // ↳ Genau das Angebot.
            if (Units(y) != units - quote.Units) p.Note("P0 Nachbardorf vermehrt oder verliert Ware", $"{town.Name} · {units} − {quote.Units} ≠ {Units(y)}");  // ↳ Genau die gewählten Stück.
            if (y.F.Market["apple"].Supply + y.F.Market["carrot"].Supply != supply) p.Note("P1 Nachbardorf füllt den Talmarkt", town.Name);  // ↳ Eigene Nachfrage im Dorf.
            if (y.PreviewTown(town.At, [new("apple", 1, 1)]).Ok || y.GoToTown(quote).Ok) p.Note("P0 Nachbardorf erlaubt einen zweiten Gang am selben Tag", town.Name);  // ↳ Ein Gang je Ort und Tag.
            if (Consistent(y) is { Length: > 0 } broken) p.Note("P0 Ware nach dem Nachbardorf ohne eindeutige Charge", $"{town.Name} · {broken}");  // ↳ Chargen und Lager stimmen.
        }  // ↳ Ende des Gangs.
        if (p.Notes.Count == notes)  // ↳ Nur ohne neuen Befund melden.
            Console.WriteLine($"OK NACHBARDÖRFER IM PREISSCHUTZ · 3 Vorschauen ohne Wirkung, ein Gang nach {town.Name} nach Laden gleich, {apples} Äpfel und {carrots} Möhren bis zur Rückkehr gebunden, " +  // ↳ Meldet den Vorgang.
                $"dann genau {Euro.Show(quote.Total)} statt {Euro.Show(quote.Home)} am Talmarkt, mehr Stück nie teurer je Stück, Talmarkt unberührt, kein zweiter Gang am selben Tag");  // ↳ Grenzen.
    }  // ↳ Ende von Towns.
    // Wunsch der Woche (BP-012.04): Ein Viertel mehr gibt es nur für die volle gewünschte Menge in einem Gang und nur für
    // genau diese Stück, einmal je Woche und Ort. Wunsch und Angebot ändern beim Ansehen nichts, derselbe Gang führt auf zwei
    // geladenen Kopien zum selben Hof, die Rückkehr zahlt genau das Angebot, und ein zweiter Gang in derselben Woche bringt
    // keinen zweiten Aufschlag.
    static void Wishes(Probe p)  // ↳ Vergleichshof am Montag einer Woche, in der ein nahes Dorf Obst oder Gemüse wünscht.
    {  // ↳ Beginn von Wishes.
        int notes = p.Notes.Count;  // ↳ Befunde vor diesem Vorgang.
        var near = Townships.All(263).Values.Where(t => !t.Town && t.At.Ring <= 6).OrderBy(t => t.At.Ring).ThenBy(t => t.At.X).ThenBy(t => t.At.Z).ToArray();  // ↳ Feste Reihenfolge.
        var (town, wish) = Enumerable.Range(0, 8).SelectMany(w => near.Select(t => (Town: t, Wish: TownWishes.For(263, t, w))))  // ↳ Bis zu acht Wochen voraus.
            .First(x => x.Wish is { Group: "obst" or "gemuese" });  // ↳ Erster Wunsch nach Äpfeln oder Möhren.
        var v = Farm(day: wish!.First); v.S.Barrow = true;  // ↳ Montag der Woche des Wunschs, mit Schubkarre.
        TownTests.Explore(v, town.At); v = Load(Save(v));  // ↳ Weg und Dorf erkundet, gültiger Spielstand.
        string k = wish.Group == "obst" ? "apple" : "carrot";  // ↳ Ware der Wunschgruppe aus dem Vorrat des Prüfhofs.
        int more = Math.Min(Math.Min(wish.Units + 2, 12), v.TownRoom(town, wish.Group, v.F.Day));  // ↳ Mehr als gewünscht, soweit Vorrat und Bedarf reichen.
        TownPick[] full = [new(k, 1, wish.Units)];  // ↳ Genau die gewünschte Menge.
        Previewed(p, v, "Dorfwünsche", [  // ↳ Alle Vorschauen des Wunschs.
            ("Wunsch der Woche", x => x.OpenWish(town, x.F.Day)),  // ↳ Wunsch und Stand.
            ("Gang mit Wunsch", x => x.PreviewTown(town.At, full)),  // ↳ Angebot mit Aufschlag.
            ("Gang mit mehr Stück", x => x.PreviewTown(town.At, [new(k, 1, more)])),  // ↳ Angebot über den Wunsch hinaus.
        ]);  // ↳ Ende der Vorschauen.
        Reloaded(p, v, "Dorfwünsche", [("Gang mit Wunsch", x => x.GoToTown(x.PreviewTown(town.At, full)))]);  // ↳ Derselbe Gang auf geladenen Kopien.
        var y = Load(Save(v)); decimal cash = y.F.Money; int units = Units(y);  // ↳ Kasse und Ware vorher.
        var shortQ = y.PreviewTown(town.At, [new(k, 1, wish.Units - 1)]); var quote = y.PreviewTown(town.At, full); var moreQ = y.PreviewTown(town.At, [new(k, 1, more)]);  // ↳ Zu wenig, genau und mehr.
        p.Bought++;  // ↳ Zählt den geprüften Weg.
        if (shortQ.Wished != 0) p.Note("P0 Dorfwunsch gilt schon mit weniger Stück", $"{town.Name} · {shortQ.Wished} von {wish.Units - 1}");  // ↳ Nur die volle Menge.
        if (quote.Wished != wish.Units || moreQ.Wished != wish.Units) p.Note("P0 Dorfwunsch gilt für andere Mengen als gewünscht", $"{town.Name} · {quote.Wished} und {moreQ.Wished} statt {wish.Units}");  // ↳ Genau die gewünschten Stück.
        if (quote.Ok && moreQ.Ok && moreQ.Total - quote.Total > (more - wish.Units) * shortQ.Lines.Single().Value / Math.Max(1, wish.Units - 1)) p.Note("P0 Dorfwunsch zahlt Aufschlag über die gewünschte Menge hinaus", $"{town.Name} · {moreQ.Total} gegen {quote.Total}");  // ↳ Zusätzliche Stück höchstens zum Durchschnitt ohne Aufschlag.
        if (!quote.Ok || !y.GoToTown(quote).Ok) p.Note("P0 Dorfwunsch lehnt einen gültigen Gang ab", $"{town.Name} · {quote.Problem}");  // ↳ Der Gang ist hier zulässig.
        else  // ↳ Gang bis zum Ende.
        {  // ↳ Beginn des Gangs.
            if (y.F.Money != cash || y.OpenWish(town, y.F.Day) != wish) p.Note("P0 Dorfwunsch zahlt oder gilt vor der Rückkehr", town.Name);  // ↳ Erst die Rückkehr zählt.
            Drain(y);  // ↳ Gang und Heimweg abschließen.
            if (y.F.Money != cash + quote.Total) p.Note("P0 Dorfwunsch zahlt anders als angekündigt", $"{town.Name} · {cash} + {quote.Total} ≠ {y.F.Money}");  // ↳ Genau das Angebot.
            if (Units(y) != units - quote.Units) p.Note("P0 Dorfwunsch vermehrt oder verliert Ware", $"{town.Name} · {units} − {quote.Units} ≠ {Units(y)}");  // ↳ Genau die gewählten Stück.
            if (y.OpenWish(town, y.F.Day) != null || !y.WishGranted(town, wish)) p.Note("P0 Dorfwunsch bleibt nach dem Erfüllen offen", town.Name);  // ↳ Einmal je Woche.
            if (Consistent(y) is { Length: > 0 } broken) p.Note("P0 Ware nach dem Dorfwunsch ohne eindeutige Charge", $"{town.Name} · {broken}");  // ↳ Chargen und Lager stimmen.
            if (!y.Finish().Ok) p.Note("P0 Tagesabschluss nach dem Dorfwunsch scheitert", town.Name);  // ↳ Am nächsten Tag derselben Woche wieder hin.
            else if (TownWishes.Week(y.F.Day) == wish.Week && y.PreviewTown(town.At, [new(k, 1, Math.Min(wish.Units, y.TownRoom(town, wish.Group, y.F.Day)))]) is { Wished: > 0 } twice)  // ↳ Dieselbe Woche.
                p.Note("P0 Dorfwunsch zahlt zweimal in einer Woche", $"{town.Name} · {twice.Wished} Stück");  // ↳ Kein zweiter Aufschlag.
        }  // ↳ Ende des Gangs.
        if (p.Notes.Count == notes)  // ↳ Nur ohne neuen Befund melden.
            Console.WriteLine($"OK DORFWÜNSCHE IM PREISSCHUTZ · 3 Vorschauen ohne Wirkung, ein Gang nach {town.Name} nach Laden gleich, {wish.Units - 1} Stück ohne Aufschlag, {wish.Units} Stück für genau {Euro.Show(quote.Total)}, " +  // ↳ Meldet den Vorgang.
                $"{more} Stück mit Aufschlag nur auf {wish.Units}, nach der Rückkehr erfüllt, kein zweiter Aufschlag in derselben Woche");  // ↳ Grenzen.
    }  // ↳ Ende von Wishes.
    // Fuhrmann (BP-012.07): Der Fuhrlohn geht genau einmal bei der Abfahrt ab, die Ware bleibt bis zur Rückkehr gebunden,
    // und das Geld kommt zur angekündigten Zeit genau in der Höhe der Vorschau, die für dieselbe Ware dieselbe ist wie zu Fuß.
    // Ansehen ändert nichts, dieselbe Fuhre führt auf zwei geladenen Kopien zum selben Hof, auch nach der Rückkehr, der
    // Talmarkt bleibt unberührt, mehr Stück bringen je Stück nie mehr Geld, und weder ein Gang noch eine zweite Fuhre
    // erreichen am selben Tag denselben Ort.
    static void Carter(Probe p)  // ↳ Vergleichshof mit erkundetem Weg ins nächste Dorf, das Obst und Gemüse kauft.
    {  // ↳ Beginn von Carter.
        int notes = p.Notes.Count, back = 0;  // ↳ Befunde vor diesem Vorgang und Minute der Rückkehr.
        var v = Farm();  // ↳ Der gewohnte Prüfhof mit Äpfeln und Möhren an einem Montag.
        var town = Townships.All(v.S.Seed).Values.Where(t => !t.Town && t.Groups.Contains("obst") && t.Groups.Contains("gemuese"))  // ↳ Dörfer für beide Waren.
            .OrderBy(t => t.At.Ring).ThenBy(t => t.At.X).ThenBy(t => t.At.Z).First();  // ↳ Dasselbe Dorf wie beim Gang.
        TownTests.Explore(v, town.At); v = Load(Save(v));  // ↳ Weg und Dorf erkundet, gültiger Spielstand.
        int apples = Math.Min(6, v.TownRoom(town, "obst", v.F.Day)), carrots = Math.Min(6, v.TownRoom(town, "gemuese", v.F.Day));  // ↳ Mehr, als die Hofperson ohne Korb trägt.
        TownPick[] pick = [new("apple", 1, apples), new("carrot", 1, carrots)];  // ↳ Dieselbe Auswahl für alle Kopien.
        Previewed(p, v, "Fuhrmann", [("Fuhre ins Dorf", x => x.PreviewCarter(town.At, pick))]);  // ↳ Angebot mit Fuhrlohn und Rückkehr.
        Reloaded(p, v, "Fuhrmann", [("Fuhre ins Dorf", x => x.SendCarter(x.PreviewCarter(town.At, pick)))]);  // ↳ Dieselbe Abfahrt auf geladenen Kopien.
        var y = Load(Save(v)); decimal cash = y.F.Money; int units = Units(y), supply = y.F.Market["apple"].Supply + y.F.Market["carrot"].Supply;  // ↳ Kasse, Ware und Talmarkt vorher.
        var quote = y.PreviewCarter(town.At, pick); var one = y.PreviewCarter(town.At, [new("apple", 1, 1)]);  // ↳ Angebot und Preis des ersten Apfels.
        TownPick[] small = [new("apple", 1, 3), new("carrot", 1, 3)]; var walk = y.PreviewTown(town.At, small); var same = y.PreviewCarter(town.At, small);  // ↳ Dieselbe Ware zu Fuß und mit dem Wagen.
        p.Bought++;  // ↳ Zählt den geprüften Weg.
        if (walk.Ok && same.Ok && (walk.Total != same.Total || walk.Minutes != same.Minutes || !walk.Lines.SequenceEqual(same.Lines))) p.Note("P0 Fuhrmann zahlt anders als ein Gang zu Fuß", $"{town.Name} · {walk.Total} € gegen {same.Total} €");  // ↳ Ein Preisweg.
        if (quote.Ok && one.Ok && quote.Lines[0].Value > one.Total * apples) p.Note("P0 Fuhrmann zahlt für mehr Stück mehr je Stück", $"{town.Name} · {quote.Lines[0].Value} € > {apples} × {one.Total} €");  // ↳ Menge senkt den Preis.
        if (quote.Fee <= 0 || quote.Fee != Valley.CarterFee(quote.Minutes, quote.Units)) p.Note("P0 Fuhrlohn weicht von der Rechnung ab", $"{town.Name} · {quote.Fee} €");  // ↳ Stunden und Stück.
        if (!quote.Ok || !y.SendCarter(quote).Ok) p.Note("P0 Fuhrmann lehnt eine gültige Fuhre ab", $"{town.Name} · {quote.Problem}");  // ↳ Die Fuhre ist hier zulässig.
        else  // ↳ Fuhre bis zur Rückkehr.
        {  // ↳ Beginn der Fuhre.
            back = y.CarterRun!.Back;  // ↳ Angekündigte Rückkehr.
            if (y.F.Money != cash - quote.Fee) p.Note("P0 Fuhrlohn falsch abgebucht", $"{town.Name} · {cash} − {quote.Fee} ≠ {y.F.Money}");  // ↳ Genau einmal der Lohn.
            if (y.FreeForSale("apple", 1) != 12 - apples || y.FreeForSale("carrot", 1) != 12 - carrots || Units(y) != units) p.Note("P0 Ware auf dem Wagen ist nicht gebunden", town.Name);  // ↳ Bis zur Rückkehr im Lager, aber gesperrt.
            if (Consistent(y) is { Length: > 0 } held) p.Note("P0 Ware auf dem Wagen ohne eindeutige Charge", $"{town.Name} · {held}");  // ↳ Keine doppelte Bindung.
            if (y.SendCarter(quote).Ok || y.PreviewTown(town.At, [new("apple", 1, 1)]).Ok) p.Note("P0 Fuhrmann erlaubt eine zweite Lieferung in denselben Ort", town.Name);  // ↳ Eine Lieferung je Ort und Tag.
            var save = Save(y); Valley a = Load(save), b = Load(save); bool early = false;  // ↳ Zwei Kopien unterwegs.
            foreach (var x in new[] { y, a, b })  // ↳ Alle drei Höfe bis zur Rückkehr.
                for (int i = 0; i < 1440 && x.CarterRun != null; i++) { if (x.F.Money != cash - quote.Fee) early = true; x.Advance(1 / Valley.ClockRate); }  // ↳ In ganzen Spielminuten.
            if (early) p.Note("P0 Fuhrmann zahlt vor der Rückkehr", town.Name);  // ↳ Geld erst am Ende.
            if (y.CarterRun != null || Math.Floor(y.F.Minutes + 1e-8) > back + 1) p.Note("P0 Fuhrmann kommt nicht zur angekündigten Zeit", $"{town.Name} · {y.F.Minutes:0.##} statt {back}");  // ↳ In der angekündigten Minute.
            string sa = State(a), sb = State(b);  // ↳ Beide Kopien nach der Rückkehr.
            if (sa != sb) p.Note("P0 Neuladen ändert die Rückkehr des Fuhrmanns", $"{town.Name} · {LogicAudit.Diff(sa, sb)}");  // ↳ Gleicher Hof.
            if (y.F.Money != cash - quote.Fee + quote.Total) p.Note("P0 Fuhrmann zahlt anders als angekündigt", $"{town.Name} · {cash} − {quote.Fee} + {quote.Total} ≠ {y.F.Money}");  // ↳ Genau das Angebot.
            if (Units(y) != units - quote.Units) p.Note("P0 Fuhrmann vermehrt oder verliert Ware", $"{town.Name} · {units} − {quote.Units} ≠ {Units(y)}");  // ↳ Genau die mitgegebenen Stück.
            if (y.F.Market["apple"].Supply + y.F.Market["carrot"].Supply != supply) p.Note("P1 Fuhrmann füllt den Talmarkt", town.Name);  // ↳ Eigene Nachfrage im Dorf.
            if (y.PreviewCarter(town.At, [new("apple", 1, 1)]).Ok || y.PreviewTown(town.At, [new("apple", 1, 1)]).Ok) p.Note("P0 Fuhrmann erlaubt eine zweite Lieferung am selben Tag", town.Name);  // ↳ Einmal am Tag.
            if (Consistent(y) is { Length: > 0 } broken) p.Note("P0 Ware nach der Fuhre ohne eindeutige Charge", $"{town.Name} · {broken}");  // ↳ Chargen und Lager stimmen.
        }  // ↳ Ende der Fuhre.
        if (p.Notes.Count == notes)  // ↳ Nur ohne neuen Befund melden.
            Console.WriteLine($"OK FUHRMANN IM PREISSCHUTZ · 1 Vorschau ohne Wirkung, eine Fuhre nach {town.Name} nach Laden gleich, auch bei der Rückkehr, Fuhrlohn {Euro.Show(quote.Fee)} genau einmal bei der Abfahrt, " +  // ↳ Meldet den Vorgang.
                $"{apples} Äpfel und {carrots} Möhren bis {Valley.Clock(back)} Uhr gebunden, dann genau {Euro.Show(quote.Total)} wie zu Fuß, mehr Stück nie teurer je Stück, Talmarkt unberührt, keine zweite Lieferung am selben Tag");  // ↳ Grenzen.
    }  // ↳ Ende von Carter.
    // Mitbringsel (BP-012.08): Ware aus den Läden der Orte erreicht das Lager nur gegen den Preis des Aufbruchtags und über
    // denselben Eingang wie ein Fachmarkteinkauf, nie teurer als dort. Ansehen ändert nichts, derselbe Gang führt auf zwei
    // geladenen Kopien zum selben Hof, bezahlt wird genau einmal bei der Rückkehr, der Bestandswert wächst um genau den Preis,
    // im Fachmarkt gibt es dafür ohne dessen Beleg kein Geld zurück, und der Fuhrmann nimmt für die Rückfracht Lohn je Stück.
    static void Fetched(Probe p)  // ↳ Vergleichshof mit erkundetem Weg ins nächste Dorf mit Mitbringseln ohne Gläser.
    {  // ↳ Beginn von Fetched.
        int notes = p.Notes.Count;  // ↳ Befunde vor diesem Vorgang.
        var v = Farm();  // ↳ Der gewohnte Prüfhof an einem Montag.
        var town = Townships.All(v.S.Seed).Values.Where(t => !t.Town && t.At.Ring <= 6 && t.Shops.Any(s => TownGoods.At(v.S.Seed, t, s).Any(g => Valley.RangeGoods[g.Key].Kind != SupplyKind.Küche)))  // ↳ Dörfer mit Saat, Kompost oder Futter.
            .OrderBy(t => t.At.Ring).ThenBy(t => t.At.X).ThenBy(t => t.At.Z).First();  // ↳ Das nächste zuerst.
        v.S.Barrow = true; TownTests.Explore(v, town.At); v = Load(Save(v));  // ↳ Mit Schubkarre für den ganzen Vorrat, Weg und Dorf erkundet, gültiger Spielstand.
        var row = v.TownGoodsOf(town).First(r => Valley.RangeGoods[r.Good.Key].Kind != SupplyKind.Küche); string key = row.Good.Key; int n = row.Stock;  // ↳ Der ganze Vorrat eines Ladens.
        TownBuy[] buys = [new(row.Good.Shop, key, n)];  // ↳ Dieselbe Auswahl für alle Kopien.
        Previewed(p, v, "Mitbringsel", [("Gang zum Einkaufen", x => x.PreviewTown(town.At, [], buys)), ("Fuhre mit Rückfracht", x => x.PreviewCarter(town.At, [], buys)), ("Liste im Ort", x => x.TownGoodsOf(town)), ("Sperrgrund", x => x.TownBuyIssue(town.At, buys))]);  // ↳ Vier Ansichten.
        Reloaded(p, v, "Mitbringsel", [("Gang zum Einkaufen", x => x.GoToTown(x.PreviewTown(town.At, [], buys)))]);  // ↳ Derselbe Gang auf geladenen Kopien.
        var y = Load(Save(v)); decimal cash = y.F.Money, supplies = y.Balance().Supplies; int stock = y.InStore(key), units = Units(y);  // ↳ Kasse, Vorrat, Bestand und Chargen vorher.
        var quote = y.PreviewTown(town.At, [], buys); p.Bought++;  // ↳ Zählt den geprüften Weg.
        for (int k = 1; k <= n; k++) { decimal price = y.TownBuyPrice(town, row.Good, k); if (price <= 0 || price > y.ListPrice(key, k)) p.Note("P0 Mitbringsel teurer als im Fachmarkt", $"{town.Name} · {k} × {key} für {price} € gegen {y.ListPrice(key, k)} €"); }  // ↳ Jede Menge.
        if (!quote.Ok || !y.GoToTown(quote).Ok) p.Note("P0 Ort lehnt einen gültigen Einkauf ab", $"{town.Name} · {quote.Problem}");  // ↳ Der Gang ist hier zulässig.
        else  // ↳ Gang bis zur Rückkehr.
        {  // ↳ Beginn des Gangs.
            var save = Save(y); Valley a = Load(save), b = Load(save); bool early = false;  // ↳ Zwei Kopien unterwegs.
            foreach (var x in new[] { y, a, b })  // ↳ Alle drei Höfe bis zur Rückkehr.
                for (int i = 0; i < 400000 && (x.Busy || x.Player.Next != null); i++) { if (x.TownRun != null && x.F.Money != cash) early = true; x.Advance((x.Roaming ? 1 : .05) / Valley.ClockRate); }  // ↳ Unterwegs in ganzen Spielminuten.
            if (early) p.Note("P0 Mitbringsel werden vor der Rückkehr bezahlt", town.Name);  // ↳ Geld erst am Ende.
            string sa = State(a), sb = State(b);  // ↳ Beide Kopien nach der Rückkehr.
            if (sa != sb) p.Note("P0 Neuladen ändert den Einkauf im Ort", $"{town.Name} · {LogicAudit.Diff(sa, sb)}");  // ↳ Gleicher Hof.
            if (y.F.Money != cash - quote.Spend) p.Note("P0 Mitbringsel kosten anders als angekündigt", $"{town.Name} · {cash} − {quote.Spend} ≠ {y.F.Money}");  // ↳ Genau das Angebot.
            if (y.InStore(key) != stock + n || Units(y) != units) p.Note("P0 Mitbringsel vermehren oder verlieren Ware", $"{town.Name} · {stock} + {n} ≠ {y.InStore(key)}");  // ↳ Genau die gekauften Stück, keine Charge.
            if (y.Balance().Supplies != supplies + quote.Spend) p.Note("P0 Mitbringsel ändern den Bestandswert anders als der Preis", $"{town.Name} · {supplies} + {quote.Spend} ≠ {y.Balance().Supplies}");  // ↳ Wert wie nach einem Fachmarkteinkauf.
            if (y.RefundFor(key, 1) > 0 && y.OpenReturn(key) > 0) p.Note("P0 Mitbringsel lassen sich im Fachmarkt zurückgeben", town.Name);  // ↳ Dort fehlt der Beleg.
            if (y.PreviewTown(town.At, [], buys).Ok || y.PreviewCarter(town.At, [], buys).Ok) p.Note("P0 Ort verkauft am selben Tag ein zweites Mal", town.Name);  // ↳ Ein Gang je Ort und Tag.
        }  // ↳ Ende des Gangs.
        var z = Load(Save(v)); decimal start = z.F.Money; var cart = z.PreviewCarter(town.At, [], buys);  // ↳ Dieselbe Rückfracht mit dem Fuhrmann.
        if (!cart.Ok || cart.Fee != Valley.CarterFee(cart.Minutes, n) || !z.SendCarter(cart).Ok) p.Note("P0 Fuhrmann rechnet die Rückfracht falsch", $"{town.Name} · {cart.Problem} · {cart.Fee} €");  // ↳ Lohn je Stück der Rückfracht.
        else  // ↳ Fuhre bis zur Rückkehr.
        {  // ↳ Beginn der Fuhre.
            if (z.F.Money != start - cart.Fee) p.Note("P0 Rückfracht wird bei der Abfahrt bezahlt", town.Name);  // ↳ Nur der Lohn vorab.
            for (int i = 0; i < 1440 && z.CarterRun != null; i++) z.Advance(1 / Valley.ClockRate);  // ↳ In ganzen Spielminuten.
            if (z.F.Money != start - cart.Fee - cart.Spend || z.InStore(key) != stock + n) p.Note("P0 Rückfracht kostet anders als angekündigt", $"{town.Name} · {start} − {cart.Fee} − {cart.Spend} ≠ {z.F.Money}");  // ↳ Genau das Angebot.
        }  // ↳ Ende der Fuhre.
        if (p.Notes.Count == notes)  // ↳ Nur ohne neuen Befund melden.
            Console.WriteLine($"OK MITBRINGSEL IM PREISSCHUTZ · 4 Vorschauen ohne Wirkung, ein Gang nach {town.Name} nach Laden gleich, {n} × {Valley.TownGoodName(key)} für genau {Euro.Show(quote.Spend)} statt {Euro.Show(y.ListPrice(key, n))} im Fachmarkt, " +  // ↳ Meldet den Vorgang.
                $"bezahlt erst bei der Rückkehr, Bestandswert um genau den Preis höher, keine Rückgabe ohne Fachmarktbeleg, kein zweiter Einkauf am selben Tag, Rückfracht mit Lohn je Stück {Euro.Show(cart.Fee)}");  // ↳ Grenzen.
    }  // ↳ Ende von Fetched.
    // Dorfgedächtnis (BP-012.06): Ein Ort, der sich an den Hof erinnert, zahlt dort höchstens 6 % mehr oder weniger als ohne
    // Erinnerung. Haltung, Stimme, Erinnerungen, Waren und Angebot ändern beim Ansehen nichts, derselbe Gang führt auf zwei
    // geladenen Kopien zum selben Hof, mehr Stück bringen je Stück nie mehr Geld, die Rückkehr zahlt genau das Angebot mit
    // Erinnerung, und was der Gang neu in Erinnerung ruft, wirkt erst ab dem nächsten Morgen.
    static void Recalled(Probe p)  // ↳ Hof mit Dorfleben am Morgen nach einem Gang mit Premiumeiern.
    {  // ↳ Beginn von Recalled.
        int notes = p.Notes.Count;  // ↳ Befunde vor diesem Vorgang.
        var (v, town) = TownMemoryTests.Remembered();  // ↳ Der Ort erinnert sich schon.
        int units = Math.Min(4, v.TownRoom(town, "eier", v.F.Day)); TownPick[] pick = [new("egg", 2, units)];  // ↳ Premiumeier, so viele der Ort heute nimmt.
        Previewed(p, v, "Dorfgedächtnis", [  // ↳ Alle Vorschauen mit Erinnerung.
            ("Haltung des Orts", x => $"{x.TownAttitude(town)} {x.TownEffect(town)}"),  // ↳ Haltung und Wirkung in Worten.
            ("Stimme des Orts", x => x.TownVoice(town) is { } s ? $"{s.Person.Name} {s.Saying} {s.Line}" : null),  // ↳ Wer spricht und was.
            ("Erinnerungen des Orts", x => x.TownRecollections(town)),  // ↳ Die Liste.
            ("Waren im Dorf", x => x.TownWares(town)),  // ↳ Preise mit Erinnerung.
            ("Gang ins Dorf", x => x.PreviewTown(town.At, pick)),  // ↳ Angebot mit Erinnerung.
        ]);  // ↳ Ende der Vorschauen.
        Reloaded(p, v, "Dorfgedächtnis", [("Gang ins Dorf", x => x.GoToTown(x.PreviewTown(town.At, pick)))]);  // ↳ Derselbe Gang auf geladenen Kopien.
        var y = Load(Save(v)); decimal cash = y.F.Money; int points = y.TownPoints(town, "egg");  // ↳ Kasse und Prozentpunkte vorher.
        var quote = y.PreviewTown(town.At, pick); var one = y.PreviewTown(town.At, [new("egg", 2, 1)]); var plain = TownMemoryTests.Plain(y).PreviewTown(town.At, pick);  // ↳ Angebot, erstes Stück, derselbe Hof ohne Erinnerung.
        p.Bought++;  // ↳ Zählt den geprüften Weg.
        if (points == 0) p.Note("P1 Dorfgedächtnis wirkt im Preisschutz nicht", town.Name);  // ↳ Der Ausgangshof muss sich erinnern.
        if (Math.Abs(points) > 6 || quote.Total > plain.Total * 1.06m + .01m * units || quote.Total < plain.Total * .94m - .01m * units) p.Note("P0 Dorfgedächtnis verschiebt den Preis um mehr als 6 %", $"{town.Name} · {points} Punkte · {plain.Total} → {quote.Total}");  // ↳ Höchstens sechs Prozentpunkte.
        if (quote.Ok && one.Ok && quote.Lines[0].Value > one.Total * units) p.Note("P0 Dorfgedächtnis zahlt für mehr Stück mehr je Stück", $"{town.Name} · {quote.Lines[0].Value} € > {units} × {one.Total} €");  // ↳ Menge senkt den Preis.
        if (!quote.Ok || !y.GoToTown(quote).Ok) p.Note("P0 Dorfgedächtnis lehnt einen gültigen Gang ab", $"{town.Name} · {quote.Problem}");  // ↳ Der Gang ist hier zulässig.
        else  // ↳ Gang bis zum Ende.
        {  // ↳ Beginn des Gangs.
            if (y.F.Money != cash) p.Note("P0 Dorfgedächtnis zahlt vor der Rückkehr", town.Name);  // ↳ Geld erst am Ende.
            Drain(y);  // ↳ Gang und Heimweg abschließen.
            if (y.F.Money != cash + quote.Total) p.Note("P0 Dorfgedächtnis zahlt anders als angekündigt", $"{town.Name} · {cash} + {quote.Total} ≠ {y.F.Money}");  // ↳ Genau das Angebot.
            if (y.TownPoints(town, "egg") != points) p.Note("P0 Dorfgedächtnis wirkt schon am Tag des Gangs", $"{town.Name} · {points} → {y.TownPoints(town, "egg")}");  // ↳ Neue Erinnerungen erst ab morgen.
            if (Consistent(y) is { Length: > 0 } broken) p.Note("P0 Ware nach dem Gang mit Dorfgedächtnis ohne eindeutige Charge", $"{town.Name} · {broken}");  // ↳ Chargen und Lager stimmen.
        }  // ↳ Ende des Gangs.
        if (p.Notes.Count == notes)  // ↳ Nur ohne neuen Befund melden.
            Console.WriteLine($"OK DORFGEDÄCHTNIS IM PREISSCHUTZ · 5 Vorschauen ohne Wirkung, ein Gang nach {town.Name} nach Laden gleich, {units} Premiumeier mit {points:+0;−0} % aus der Erinnerung für genau {Euro.Show(quote.Total)} statt {Euro.Show(plain.Total)}, " +  // ↳ Meldet den Vorgang.
                "höchstens 6 % Abstand, mehr Stück nie teurer je Stück, neue Erinnerungen erst ab dem nächsten Morgen");  // ↳ Grenzen.
    }  // ↳ Ende von Recalled.
    // Außenflächen (BP-012.05): Geld verlässt den Hof nur für Kauf und Weg in genau der angezeigten Höhe. Heu, das nicht auf
    // einen Heuboden passt, bringt genau 18 Cent je kg und wird nie zu Ware, Obst kommt ohne Geld ins Lager, und die Pacht
    // kommt einmal am ersten Morgen ihrer Jahreszeit. Angebote, Weg, Gang und Pacht ändern beim Ansehen nichts, Kauf, Gang und
    // Tagesabschluss führen auf zwei geladenen Kopien zum selben Hof, und weder ein zweiter Kauf noch ein zweiter Gang am selben
    // Tag ist möglich.
    static void OwnLand(Probe p)  // ↳ Vergleichshof am letzten Sommertag mit erkundeter Heuwiese, Streuobstwiese und Acker.
    {  // ↳ Beginn von OwnLand.
        int notes = p.Notes.Count;  // ↳ Befunde vor diesem Vorgang.
        var v = Farm(day: 28); v.S.Barrow = true; v.F.Weather = "sun";  // ↳ Trockener letzter Sommertag, Schubkarre für bis zu 24 Stück.
        Tract Nearest(Valley x, string use) => (from a in Enumerable.Range(-6, 13) from b in Enumerable.Range(-6, 13) let t = new Tract(a, b)  // ↳ Gebiete bis sechs weit.
            where x.OutfieldIn(t)?.Use.Key == use orderby t.Ring, t.X, t.Z select t).First();  // ↳ Die nächste Fläche dieser Nutzung.
        Tract hay = Nearest(v, "heu"), orchard = Nearest(v, "obst"), field = Nearest(v, "acker");  // ↳ Je eine Fläche zum Mähen, Pflücken und Verpachten.
        foreach (var t in new[] { hay, orchard, field }) TownTests.Explore(v, t);  // ↳ Wege und Gebiete erkundet.
        v = Load(Save(v));  // ↳ Gültiger Spielstand.
        Previewed(p, v, "Außenflächen", [  // ↳ Alle Vorschauen vor dem Kauf.
            ("Angebot der Heuwiese", x => x.PreviewBuyOutfield(hay)), ("Angebot des Ackers", x => x.PreviewBuyOutfield(field)),  // ↳ Preis und Sperrgrund.
            ("Flächen ringsum", x => Enumerable.Range(-4, 9).SelectMany(a => Enumerable.Range(-4, 9).Select(b => x.OutfieldIn(new(a, b))?.Base)).ToArray()),  // ↳ Angebote der Karte.
        ]);  // ↳ Ende der Vorschauen.
        Reloaded(p, v, "Außenflächen", [("Kauf der Heuwiese", x => x.BuyOutfield(x.PreviewBuyOutfield(hay)))]);  // ↳ Derselbe Kauf auf geladenen Kopien.
        var y = Load(Save(v));  // ↳ Hof für die Käufe.
        foreach (var t in new[] { hay, orchard, field })  // ↳ Drei Käufe nacheinander, jeder ein Viertel teurer als der Grundpreis davor.
        {  // ↳ Beginn von Schleife.
            decimal cash = y.F.Money; int units = Units(y); var offer = y.PreviewBuyOutfield(t);  // ↳ Kasse, Ware und Angebot vorher.
            p.Bought++;  // ↳ Zählt den geprüften Weg.
            if (!offer.Ok || !y.BuyOutfield(offer).Ok) { p.Note("P0 Außenfläche lehnt einen gültigen Kauf ab", $"{t.Id} · {offer.Problem}"); return; }  // ↳ Der Kauf ist hier zulässig.
            if (y.F.Money != cash - offer.Price || Units(y) != units) p.Note("P0 Außenfläche kostet anders als angezeigt", $"{t.Id} · {cash} − {offer.Price} ≠ {y.F.Money}");  // ↳ Genau der Preis, keine Ware.
            if (y.BuyOutfield(offer).Ok || y.PreviewBuyOutfield(t).Ok) p.Note("P0 Außenfläche lässt sich zweimal kaufen", t.Id);  // ↳ Nur einmal.
        }  // ↳ Ende von Schleife.
        decimal purse = y.F.Money; var path = y.PreviewOutfieldPath(hay);  // ↳ Kasse und Angebot des Wegs.
        p.Bought++;  // ↳ Zählt den geprüften Weg.
        if (!path.Ok || !y.BuildOutfieldPath(path).Ok || y.F.Money != purse - path.Price || y.BuildOutfieldPath(path).Ok)  // ↳ Genau einmal zum angezeigten Preis.
            p.Note("P0 Weg zur Außenfläche kostet anders als angezeigt", $"{hay.Id} · {purse} − {path.Price} ≠ {y.F.Money} · {path.Problem}");  // ↳ Nennt Kasse und Preis.
        y = Load(Save(y));  // ↳ Gültiger Spielstand mit drei Flächen und Weg.
        Previewed(p, y, "Außenflächen", [  // ↳ Alle Vorschauen nach dem Kauf.
            ("Weg zur Streuobstwiese", x => x.PreviewOutfieldPath(orchard)), ("Gang zur Heuwiese", x => x.PreviewOutfield(hay)),  // ↳ Weg und Schnitt.
            ("Gang zur Streuobstwiese", x => x.PreviewOutfield(orchard)), ("Nächste Pacht", x => x.NextRent(x.OutfieldIn(field)!)),  // ↳ Ertrag und Zahltag.
        ]);  // ↳ Ende der Vorschauen.
        Reloaded(p, y, "Außenflächen", [("Gang zur Heuwiese", x => x.GoToOutfield(x.PreviewOutfield(hay))), ("Gang zur Streuobstwiese", x => x.GoToOutfield(x.PreviewOutfield(orchard))),  // ↳ Dieselben Gänge auf geladenen Kopien.
            ("Pacht am ersten Herbstmorgen", x => x.Finish())]);  // ↳ Derselbe Morgen mit Pacht.
        var a = Load(Save(y)); decimal before = a.F.Money; int stock = Units(a); var cut = a.PreviewOutfield(hay);  // ↳ Kasse, Ware und Schnitt vorher.
        p.Bought++;  // ↳ Zählt den geprüften Weg.
        if (!cut.Ok || !a.GoToOutfield(cut).Ok) p.Note("P0 Außenfläche lehnt einen gültigen Gang ab", $"{hay.Id} · {cut.Problem}");  // ↳ Der Schnitt ist hier zulässig.
        else  // ↳ Gang bis zum Ende.
        {  // ↳ Beginn des Gangs.
            if (a.F.Money != before) p.Note("P0 Heu zahlt vor der Rückkehr", hay.Id);  // ↳ Geld erst am Ende.
            Drain(a);  // ↳ Gang und Heimweg abschließen.
            if (a.F.Money != before + cut.Units * Outfields.HayRate) p.Note("P0 Heu an den Nachbarhof zahlt anders als angekündigt", $"{hay.Id} · {before} + {cut.Units} × {Outfields.HayRate} ≠ {a.F.Money}");  // ↳ Ohne Heuboden alles zum festen Preis.
            if (Units(a) != stock) p.Note("P0 Heu von der Außenfläche wird zu Ware", $"{hay.Id} · {stock} ≠ {Units(a)}");  // ↳ Heu ist keine Ware im Lager.
            if (a.PreviewOutfield(hay).Ok) p.Note("P0 Außenfläche erlaubt einen zweiten Gang am selben Tag", hay.Id);  // ↳ Ein Gang je Fläche und Tag.
            if (Consistent(a) is { Length: > 0 } broken) p.Note("P0 Ware nach der Heuwiese ohne eindeutige Charge", $"{hay.Id} · {broken}");  // ↳ Chargen und Lager stimmen.
        }  // ↳ Ende des Gangs.
        var b = Load(Save(y)); before = b.F.Money; stock = Units(b); var fruit = b.PreviewOutfield(orchard); int room = Math.Min(b.LoadLimit, b.Capacity - b.Stock);  // ↳ Kasse, Ware, Ertrag und Platz vorher.
        p.Bought++;  // ↳ Zählt den geprüften Weg.
        if (!fruit.Ok || !b.GoToOutfield(fruit).Ok) p.Note("P0 Außenfläche lehnt einen gültigen Gang ab", $"{orchard.Id} · {fruit.Problem}");  // ↳ Die Ernte ist hier zulässig.
        else  // ↳ Gang bis zum Ende.
        {  // ↳ Beginn des Gangs.
            Drain(b);  // ↳ Gang und Heimweg abschließen.
            if (b.F.Money != before) p.Note("P0 Obst von der Außenfläche bucht Geld", $"{orchard.Id} · {before} ≠ {b.F.Money}");  // ↳ Ernte ist kein Geld.
            if (Units(b) != stock + Math.Min(fruit.Units, room)) p.Note("P0 Obst von der Außenfläche weicht vom Angebot ab", $"{orchard.Id} · {stock} + {fruit.Units} ≠ {Units(b)}");  // ↳ Genau das Angebot, soweit es passt.
            if (Consistent(b) is { Length: > 0 } broken) p.Note("P0 Ware nach der Streuobstwiese ohne eindeutige Charge", $"{orchard.Id} · {broken}");  // ↳ Chargen und Lager stimmen.
        }  // ↳ Ende des Gangs.
        var c = Load(Save(y)); decimal rent = Outfields.RentOf(c.OutfieldIn(field)!);  // ↳ Pacht des Ackers.
        p.Bought++;  // ↳ Zählt den geprüften Weg.
        if (!c.Finish().Ok) p.Note("P0 Tagesabschluss mit Außenflächen scheitert", field.Id);  // ↳ Erster Herbstmorgen.
        else if (c.F.Log.Income.GetValueOrDefault(Outfields.RentAccount) != rent || c.S.Outfields!.Rent != rent)  // ↳ Genau die Pacht des Ackers.
            p.Note("P0 Pacht weicht von der Fläche ab", $"{field.Id} · {c.F.Log.Income.GetValueOrDefault(Outfields.RentAccount)} € statt {rent} €");  // ↳ Nennt beide Beträge.
        else if (!c.Finish().Ok || c.F.Log.Income.ContainsKey(Outfields.RentAccount) || c.S.Outfields!.Rent != rent)  // ↳ Am zweiten Morgen nichts.
            p.Note("P0 Pacht kommt zweimal in einer Jahreszeit", field.Id);  // ↳ Einmal je Zahltag.
        if (p.Notes.Count == notes)  // ↳ Nur ohne neuen Befund melden.
            Console.WriteLine($"OK AUSSENFLÄCHEN IM PREISSCHUTZ · 7 Vorschauen ohne Wirkung, Kauf, Gänge und Pachtmorgen nach Laden gleich · 3 Käufe und ein Weg für genau den angezeigten Preis, keiner zweimal · " +  // ↳ Meldet den Vorgang.
                $"{cut.Units} kg Heu ohne Heuboden für genau {Euro.Show(cut.Units * Outfields.HayRate)} und nie als Ware · {Math.Min(fruit.Units, room)} Stück Obst ohne Geld · Pacht {Euro.Show(rent)} einmal am ersten Herbstmorgen · kein zweiter Gang am selben Tag");  // ↳ Grenzen.
    }  // ↳ Ende von OwnLand.
    // Dorfprojekte (BP-088.05): Geld und Hofware verlassen den Hof als Gabe an den Dorfrat, nichts kommt zurück. Bedarf,
    // freie Ware, Wahl, Sperrgründe, Talbote und Hofpost ändern nichts, dieselben Gaben führen auf zwei geladenen Kopien
    // zum selben Hof, die Kasse sinkt genau um die Geldgabe und das Lager genau um die gegebenen Stück. Gaben über den
    // Rest, aus einer fremden Klasse, ohne freien Vorrat, ohne Betrag oder mit negativer Menge buchen nichts.
    static void Donated(Probe p)  // ↳ Neuer Hof mit Dorfplatz am Tag des ersten Aufrufs.
    {  // ↳ Beginn von Donated.
        int notes = p.Notes.Count;  // ↳ Befunde vor diesem Vorgang.
        var v = Valley.NewFarm(263, "Probe", false); v.BeginObserving();  // ↳ Hof mit Dorfplatz, Gasthof und Café.
        if (!v.LeadEvents(true).Ok) throw new InvalidOperationException("Preisschutz · Spielleitung für den Dorfkalender");  // ↳ Kein Termin des Dorfrats stört die Probe.
        var first = Valley.ProjectCatalog[0];  // ↳ Die Markthütten mit Wurzeln und Blättern.
        for (int i = 0; i < 40 && v.F.Day < first.Opens; i++) { if (!v.Finish().Ok) throw new InvalidOperationException("Preisschutz · Tageswechsel vor dem Aufruf"); v.Observe(); }  // ↳ Bis zum Morgen des Aufrufs.
        string root = ProjectTests.Ware("wurzel"), leaf = ProjectTests.Ware("blatt");  // ↳ Eigene Hofware der beiden Klassen.
        v.F.Money = 3000; Stock(v, root, 4); Stock(v, leaf, first.Need("blatt")); v = Load(Save(v));  // ↳ Weniger Wurzeln, als fehlen, alle Blätter, als gültiger Spielstand.
        if (v.ProjectNow is not { Phase: "sammelt", Index: 0 }) throw new InvalidOperationException("Preisschutz · kein Aufruf an Tag " + first.Opens);  // ↳ Der Dorfrat sammelt.
        Previewed(p, v, "Dorfprojekte", [  // ↳ Alles, was Fenster, Talbote und Hofpost lesen.
            ("Vorhaben", x => x.ProjectNow),  // ↳ Phase, Gaben und Tage.
            ("Bedarf", x => Valley.ProjectNeeds(x.ProjectNow!.Spec)),  // ↳ Geld und Körbe in Worten.
            ("Freie Ware", x => x.ProjectAvailable("wurzel")),  // ↳ Freie Stück, wie die Gabe sie nimmt.
            ("Wahl", x => x.ProjectPick("wurzel", 3).Select(t => $"{t.Lot.Id}:{t.N}").ToArray()),  // ↳ Dieselben Chargen bei jedem Blick.
            ("Sperrgrund Geld", x => x.ProjectMoneyBlock(5000)),  // ↳ Zu viel Geld.
            ("Sperrgrund Ware", x => x.ProjectGoodsBlock("wurzel", 6)),  // ↳ Zu wenig Vorrat.
            ("Talbote", x => x.VillageLine()),  // ↳ Zeile im Talboten.
            ("Hofpost", x => x.ProjectNotice()),  // ↳ Text des Aufrufs.
        ]);  // ↳ Ende der Vorschauen.
        Reloaded(p, v, "Dorfprojekte", [  // ↳ Dieselben Gaben auf geladenen Kopien.
            ("Geldgabe", x => x.GiveProjectMoney(Valley.ProjectStep)),  // ↳ Die kleine Gabe des Fensters.
            ("Restgeld", x => x.GiveProjectMoney(x.ProjectNow!.MoneyLeft)),  // ↳ Der ganze Rest.
            ("Warengabe", x => x.GiveProjectGoods("wurzel", 3)),  // ↳ Ein Teil aus dem Hoflager.
            ("Korb voll", x => x.GiveProjectGoods("blatt", first.Need("blatt"))),  // ↳ Ein ganzer Korb.
        ]);  // ↳ Ende der Entscheidungen.
        var y = Load(Save(v)); decimal cash = y.F.Money, spent = y.F.Log.Expense.GetValueOrDefault(Valley.ProjectAccount); int units = Units(y);  // ↳ Kasse, Konto und Ware vorher.
        p.Bought++;  // ↳ Zählt den geprüften Weg.
        if (!y.GiveProjectMoney(Valley.ProjectStep).Ok || !y.GiveProjectGoods("wurzel", 3).Ok) p.Note("P0 Dorfprojekt lehnt eine gültige Gabe ab", $"{y.ProjectMoneyBlock(Valley.ProjectStep)} {y.ProjectGoodsBlock("wurzel", 3)}");  // ↳ Beide Gaben sind hier zulässig.
        else  // ↳ Gaben gebucht.
        {  // ↳ Beginn der Buchungsprüfung.
            if (y.F.Money != cash - Valley.ProjectStep || y.F.Log.Expense.GetValueOrDefault(Valley.ProjectAccount) != spent + Valley.ProjectStep)  // ↳ Genau die Geldgabe, auf dem Konto „Dorfprojekte“.
                p.Note("P0 Dorfprojekt bucht nicht genau die Geldgabe", $"{cash} € − {Valley.ProjectStep} € ≠ {y.F.Money} €");  // ↳ Nennt die Kasse.
            if (Units(y) != units - 3 || y.ProjectNow is not { Paid: Valley.ProjectStep } now || now.Given.GetValueOrDefault("wurzel") != 3)  // ↳ Genau drei Stück verlassen das Lager und zählen beim Vorhaben.
                p.Note("P0 Dorfprojekt vermehrt oder verliert Ware", $"{units} − 3 ≠ {Units(y)}");  // ↳ Nennt den Bestand.
            if (Consistent(y) is { Length: > 0 } broken) p.Note("P0 Gabe an den Dorfrat ohne eindeutige Charge", broken);  // ↳ Chargen und Lager stimmen.
        }  // ↳ Ende der Buchungsprüfung.
        foreach (var (name, act) in new (string, Func<Valley, Result>)[] {  // ↳ Ungültige Gaben auf je eigener Kopie.
            ("Geld über den Rest", x => x.GiveProjectMoney(x.ProjectNow!.MoneyLeft + .01m)),  // ↳ Ein Cent zu viel.
            ("Geld ohne Betrag", x => x.GiveProjectMoney(0)), ("negatives Geld", x => x.GiveProjectMoney(-50)),  // ↳ Kein oder negativer Betrag.
            ("Ware über den Rest", x => x.GiveProjectGoods("blatt", first.Need("blatt") + 1)),  // ↳ Mehr Blätter, als fehlen.
            ("fremde Klasse", x => x.GiveProjectGoods("obst", 1)), ("unbekannte Klasse", x => x.GiveProjectGoods("gold", 1)),  // ↳ Klassen ohne Bedarf.
            ("ohne freien Vorrat", x => x.GiveProjectGoods("wurzel", 3)), ("negative Ware", x => x.GiveProjectGoods("wurzel", -1)),  // ↳ Nur noch ein Stück im Lager, negative Menge.
        })  // ↳ Ende der Liste.
        {  // ↳ Beginn von Schleife.
            var z = Load(Save(y)); string before = State(z);  // ↳ Kopie nach den gültigen Gaben.
            p.Bought++;  // ↳ Zählt den geprüften Weg.
            if (act(z).Ok || State(z) != before) p.Note("P0 Dorfprojekt nimmt eine ungültige Gabe", name);  // ↳ Abgelehnt und ohne Spur.
        }  // ↳ Ende von Schleife.
        if (p.Notes.Count == notes)  // ↳ Nur ohne neuen Befund melden.
            Console.WriteLine("OK DORFPROJEKTE IM PREISSCHUTZ · 8 Vorschauen ohne Wirkung, 4 Gaben nach Laden gleich, Geld genau einmal auf dem Konto „Dorfprojekte“, Ware genau einmal aus dem Hoflager, 8 ungültige Gaben ohne Buchung, keine Rückzahlung");  // ↳ Nachweis im Kernlauf und im Kurzlauf --preisschutz.
    }  // ↳ Ende von Donated.
    // Mitmachen beim Fest (BP-088.06): Hofware verlässt den Hof als Beitrag zur Festaufgabe, Geld fließt keines. Vorschau,
    // Fest des Tages, freie Ware und Hofchronik ändern nichts, derselbe Gang führt auf zwei geladenen Kopien zum selben Hof,
    // vor der Ankunft bucht nichts, am Festplatz verlässt genau die verlangte Menge das Lager und die Kasse bleibt gleich.
    // Ein zweites Mitmachen, eines vor Beginn und eines ohne Ware buchen nichts.
    static void Feasted(Probe p)  // ↳ Neuer Hof mit Dorfplatz am Frühlingsfest.
    {  // ↳ Beginn von Feasted.
        int notes = p.Notes.Count;  // ↳ Befunde vor diesem Vorgang.
        var v = Valley.NewFarm(11, "Probe", false); v.BeginObserving();  // ↳ Derselbe Hof wie in der Kernprobe des Mitmachens.
        if (!v.LeadEvents(true).Ok) throw new InvalidOperationException("Preisschutz · Spielleitung für den Dorfkalender");  // ↳ Kein Termin des Dorfrats stört die Probe.
        int length = Math.Max(1, v.F.Options.Length);  // ↳ Tage je Jahreszeit, der erste Schautag ist das Frühlingsfest.
        for (int i = 0; i < 40 && v.F.Day < length; i++) { if (!v.Finish().Ok) throw new InvalidOperationException("Preisschutz · Tageswechsel vor dem Fest"); v.Observe(); }  // ↳ Bis zum Morgen des Fests.
        var early = Load(Save(v)); early.F.Minutes = Math.Max(early.F.Minutes, 600);  // ↳ Kopie am Vormittag, vor Beginn des Fests.
        var bare = Load(Save(v)); bare.F.Minutes = 840;  // ↳ Kopie in der Festzeit ohne Kräuter im Hoflager.
        v.F.Minutes = 840; Stock(v, "chive", 3); v = Load(Save(v));  // ↳ Beginn des Fests mit drei Stück Schnittlauch, als gültiger Spielstand.
        if (v.FestToday is not var (_, task) || task.Key != "kranz") throw new InvalidOperationException("Preisschutz · kein Frühlingsfest an Tag " + v.F.Day);  // ↳ Die Aufgabe des Tages.
        Previewed(p, v, "Mitmachen", [  // ↳ Alles, was Fenster, Dorfkalender, Hofrat und Hofchronik lesen.
            ("Vorschau", x => x.PreviewFest() is var q ? new { q.Problem, q.Grade, q.Gain, Pick = q.Pick.Select(t => $"{t.Lot.Id}:{t.N}").ToArray() } : null),  // ↳ Sperrgrund, Güte, Punkte und Chargen.
            ("Fest heute", x => x.FestToday?.Task.Key),  // ↳ Aufgabe des Tages.
            ("Nächstes Fest", x => x.FestNext?.Task.Key),  // ↳ Ausblick im Fenster.
            ("Freie Ware", x => x.FestFree(task)),  // ↳ Freie Stück, wie das Mitmachen sie nimmt.
            ("Festbuch", x => x.ChronicleLines().Where(l => l.Kind == "Fest").ToArray()),  // ↳ Zeilen der Hofchronik.
        ]);  // ↳ Ende der Vorschauen.
        Reloaded(p, v, "Mitmachen", [("Gang zum Festplatz", x => x.JoinFest())]);  // ↳ Derselbe Gang auf zwei geladenen Kopien.
        var y = Load(Save(v)); decimal cash = y.F.Money; int units = Units(y);  // ↳ Kasse und Ware vorher.
        p.Bought++;  // ↳ Zählt den geprüften Weg.
        if (!y.JoinFest().Ok) p.Note("P0 Mitmachen lehnt einen gültigen Gang ab", y.PreviewFest().Problem);  // ↳ Der Gang muss angenommen sein.
        else  // ↳ Gang vorgemerkt.
        {  // ↳ Beginn der Buchungsprüfung.
            if (y.F.Money != cash || Units(y) != units) p.Note("P0 Mitmachen bucht vor der Ankunft", $"{cash} € → {y.F.Money} € · {units} → {Units(y)} Stück");  // ↳ Vor der Ankunft verlässt nichts den Hof.
            for (int i = 0; i < 180 && y.Player.Jobs.Count > 0; i++) y.Advance(1 / Valley.ClockRate);  // ↳ Weg und Arbeit am Festplatz, minutenweise.
            if (y.FestJoinOn(y.F.Day) is not { } join || y.F.Money != cash || Units(y) != units - task.Count || join.Wares.Values.Sum() != task.Count)  // ↳ Genau die verlangte Menge, kein Geld.
                p.Note("P0 Mitmachen vermehrt oder verliert Ware oder Geld", $"{cash} € → {y.F.Money} € · {units} − {task.Count} ≠ {Units(y)}");  // ↳ Nennt Kasse und Bestand.
            if (Consistent(y) is { Length: > 0 } broken) p.Note("P0 Beitrag zum Fest ohne eindeutige Charge", broken);  // ↳ Chargen und Lager stimmen.
        }  // ↳ Ende der Buchungsprüfung.
        foreach (var (name, z) in new (string, Valley)[] { ("zweites Mitmachen", Load(Save(y))), ("vor Beginn", early), ("ohne Ware", bare) })  // ↳ Ungültige Gänge auf je eigener Kopie.
        {  // ↳ Beginn von Schleife.
            string before = State(z);  // ↳ Zustand vor dem Versuch.
            p.Bought++;  // ↳ Zählt den geprüften Weg.
            if (z.JoinFest().Ok || State(z) != before) p.Note("P0 Mitmachen nimmt einen ungültigen Gang", name);  // ↳ Abgelehnt und ohne Spur.
        }  // ↳ Ende von Schleife.
        if (p.Notes.Count == notes)  // ↳ Nur ohne neuen Befund melden.
            Console.WriteLine($"OK MITMACHEN IM PREISSCHUTZ · 5 Vorschauen ohne Wirkung, der Gang zum Festplatz nach Laden gleich, vor der Ankunft keine Buchung, am Festplatz genau {task.Count} Stück aus dem Hoflager und kein Geld, 3 ungültige Gänge ohne Buchung");  // ↳ Meldet die geprüften Grenzen.
    }  // ↳ Ende von Feasted.
    public static void Check(bool verbose = false)  // ↳ Führt alle zehn Vorgänge und ihre Gegenproben aus.
    {  // ↳ Beginn von Check.
        var p = new Probe(verbose);  // ↳ Sammelt die echten Befunde getrennt von den Gegenproben.
        var clock = System.Diagnostics.Stopwatch.StartNew();  // ↳ Misst die Laufzeit je Prüfschritt.
        void Step(string name, Action probe)  // ↳ Kapselt die Zeitmessung um eine einzelne Probe.
        {  // ↳ Beginn von Step.
            var start = clock.Elapsed;  // ↳ Merkt die Startzeit des Prüfschritts.
            probe();  // ↳ Führt den ausgewählten Vorgang aus.
            if (verbose) Console.WriteLine($"ZEIT {name} · {(clock.Elapsed - start).TotalSeconds:0.0} s · {p.Notes.Count} Befunde");  // ↳ Meldet im Kurzlauf Dauer und Zahl der bisherigen Befunde.
        }  // ↳ Ende von Step.
        var (offerSeed, offerDay) = OfferDay();  // ↳ Sucht den letzten Tag des höchsten Bauteilrabatts.
        int homes = 0;  // ↳ Höfe, auf denen das Eigenheim ohne Befund gebaut und abgebaut wurde.
        int furnished = 0;  // ↳ Höfe, auf denen die Einrichtung ohne Befund gekauft, umgestellt, umgefärbt und entfernt wurde.
        int lived = 0;  // ↳ Höfe, auf denen Umzug, Kochen und Pausen im Eigenheim ohne Befund blieben.
        foreach (var (seed, day) in new (uint, int)[] { (263, 1), (11, 1), (offerSeed, offerDay) })  // ↳ Vergleicht zwei Starthöfe und einen Hof am Angebotstag.
        {  // ↳ Beginn von Schleife.
            var v = Farm(seed, day: day);  // ↳ Bereitet den aktuellen Prüfhof vor.
            string where = day == 1 ? $"Hof {seed}" : $"Hof {seed} am Angebotstag {day}";  // ↳ Kennzeichnet Hof und gegebenenfalls Angebotstag.
            Step(where + " Vorschau", () => Previewed(p, v, where, Views(v)));  // ↳ Prüft wiederholte Vorschauen.
            Step(where + " Laden", () => Reloaded(p, v, where, Decisions(v)));  // ↳ Vergleicht wiederholte Entscheidungen nach Laden.
            Step(where + " Verhandlung", () => Haggled(p, v, where));  // ↳ Prüft die Verhandlungsgrenzen.
            Step(where + " Aufteilen", () => Split(p, v, where));  // ↳ Vergleicht ganze und geteilte Lieferungen.
            Step(where + " Rückgabe", () => Returned(p, v, where));  // ↳ Prüft Abbruch und Rückgabe.
            Step(where + " Weiterverkauf", () => Resold(p, v, where));  // ↳ Stellt Einkaufs- und Rückkaufpreise gegenüber.
            Step(where + " Mitternacht", () => Overnight(p, v, where, Deals(v)));  // ↳ Prüft Angebote über die Tagesgrenze.
            Step(where + " Freundschaft", () => { var met = FriendTests.Met(v); Previewed(p, met, where + " Freundschaft", FriendTests.Views(met)); Reloaded(p, met, where + " Freundschaft", FriendTests.Decisions(met)); });  // ↳ Geschenke und Gespräche im Dorf (BP-058) ohne Wirkung in der Vorschau und nach Laden gleich.
            Step(where + " Reservierung", () => Reserved(p, Farm(seed, apples: 5, day: day), where));  // ↳ Reserviert die gesamte Apfelmenge eines eigenen Prüfhofs.
            if (day > 1) Step(where + " Rückverkauf", () => Salvaged(p, v, where));  // ↳ Führt die Eigenbauten am günstigsten Angebotstag aus.
            if (day > 1) Step(where + " Einbauten", () => Outfitted(p, v, where));  // ↳ Einbauten im Schuppen bei günstigsten Bauteilpreisen (BP-021.32).
            Step(where + " Eigenheim", () => { int notes = p.Notes.Count; Housed(p, v, where); if (p.Notes.Count == notes) homes++; });  // ↳ Hausbau nach eigenem Grundriss auf jedem Prüfhof (BP-021.25 bis 021.27), ohne Befund gezählt.
            Step(where + " Einrichtung", () => { int notes = p.Notes.Count; Furnished(p, v, where); if (p.Notes.Count == notes) furnished++; });  // ↳ Möbel im Eigenheim auf jedem Prüfhof (BP-021.36, 021.28), ohne Befund gezählt.
            Step(where + " Wohnen", () => { int notes = p.Notes.Count; Lived(p, v, where); if (p.Notes.Count == notes) lived++; });  // ↳ Wohnen im Eigenheim auf jedem Prüfhof (BP-021.41), ohne Befund gezählt.
        }  // ↳ Ende von Schleife.
        if (homes == 3)  // ↳ Eigene Zeile für den Hausbau, nur wenn alle drei Höfe ohne Befund bauen und abbauen.
            Console.WriteLine("OK EIGENHEIM IM PREISSCHUTZ · 3 Höfe, einer am letzten Angebotstag für Bauteile, mit zwei Räumen, Haustür, Innentür und Fenster · Voranschlag dreimal ohne Wirkung, Bau auf zwei geladenen Kopien gleich, Voranschlag vom Vorabend und nach geänderter Kasse abgelehnt ohne Buchung, gebucht genau der Voranschlag, derselbe Entwurf kein zweites Mal, Satteldach mit 45° genau zum Voranschlag, Voranschlag einer anderen Neigung abgelehnt, zurück zum Walmdach ohne Erlös für Giebel, Abbau ohne Erlös");  // ↳ Nachweis im Kernlauf.
        if (furnished == 3)  // ↳ Eigene Zeile für das Einrichten, nur wenn alle drei Höfe ohne Befund bleiben.
            Console.WriteLine($"OK EINRICHTUNG IM PREISSCHUTZ · 3 Höfe, einer am letzten Angebotstag für Bauteile, mit elf Stücken für {Euro.Show(FurnishTests.SetPrice)} in zwei Räumen · Voranschlag für Haus und Einrichtung dreimal ohne Wirkung, auf zwei geladenen Kopien gleich, vom Vorabend und nach geänderter Kasse abgelehnt ohne Buchung, gebucht genau der Voranschlag, dieselbe Einrichtung kein zweites Mal, Umstellen und Drehen kostenlos, Umfärben zum Katalogpreis, Einlagern und Aufstellen aus dem Lager kostenlos, Verkauf dreimal ohne Wirkung im Voranschlag, auf zwei geladenen Kopien gleich, vom Vorabend abgelehnt, genau zum halben Katalogpreis und kein zweites Mal, verkauftes Stück kostet beim Wiederaufstellen den vollen Preis, Abbau mit Rückkauf der übrigen Möbel ohne Gewinn");  // ↳ Nachweis im Kernlauf.
        if (lived == 3)  // ↳ Eigene Zeile für das Wohnen, nur wenn alle drei Höfe ohne Befund bleiben.
            Console.WriteLine($"OK WOHNEN IM PREISSCHUTZ · 3 Höfe, einer am letzten Angebotstag für Bauteile, mit vier Räumen und 13 Stücken · Handgriffe am Eigenheim, Vorschau einer Pause und Umzugsprüfung dreimal ohne Wirkung, Umzug, Kochen, Trinken, Lesen, Baden und Wäsche auf zwei geladenen Kopien gleich, Umzug und Auszug kostenlos, Kochen genau {Euro.Show(Valley.MealPrice)} über Verpflegung, Trinken, Lesen, Duschen, Baden und Wäsche ohne Kosten, kein Brunnenwasser an der Spüle, kein Gewinn");  // ↳ Nachweis im Kernlauf.
        Step("Imkerei", () => Bees(p));  // ↳ Prüft Vorschau, Laden und Buchung am Bienenstand (BP-052.01).
        Step("Mengenrabatt", () => Bulk(p, Farm()));  // ↳ Prüft die Preisstaffeln über alle zulässigen Nachlässe.
        Step("Teichpflege", () =>  // ↳ Teichgeräte, gemessene Futtergabe und Teichstrom auf einem Hof mit eigenem Teich.
        {  // ↳ Beginn der Teichprobe.
            var pond = Farm();  // ↳ Derselbe Hof wie im ersten Szenario.
            int id = Pond(pond);  // ↳ Mit Teich, Jungfischen und heutiger Messung.
            Previewed(p, pond, "Teich", PondViews(id));  // ↳ Jede Vorschau dreimal ohne Wirkung.
            Reloaded(p, pond, "Teich", PondDecisions(id));  // ↳ Jede Entscheidung auf zwei geladenen Kopien gleich.
        });  // ↳ Ende der Teichprobe.
        Step("Hühnerrassen", () => Hens(p));  // ↳ Prüft Laden und Buchung der Tierkäufe im Hühnerstall, auch der Rassen (BP-051.03).
        Step("Weidetiere", () => Grazers(p));  // ↳ Prüft Vorschau, Laden und Buchung am Offenstall und im Landhaus (BP-052.02).
        Step("Erster Abholtermin", FirstPickup);  // ↳ Auch beim gesonderten Preisschutzlauf den vereinbarten ersten Abend prüfen.
        Step("Fallobst", () => Windfall(p));  // ↳ Fallobst erreicht das Lager nur über das Sichten am Haus.
        Step("Umland", () => Roam(p));  // ↳ Funde aus Talwald und Talbach erreichen das Lager, die Tageskarte verlässt die Kasse (BP-093.01).
        Step("Räucherkammer", () => Smoked(p));  // ↳ Aus frischem Fisch wird Räucherfisch, die Späne verlassen die Kasse (BP-047.13).
        Step("Landkarte", () => Survey(p));  // ↳ Funde aus einem Gebiet der Gegend erreichen das Lager ohne Kosten (BP-012.01).
        Step("Heu aus der Mahd", () => Mown(p));  // ↳ Heu aus der eigenen Mahd erreicht den Heuboden ohne Geld (BP-052.05).
        Step("Gedächtnis", () => { var mem = MemoryTests.Remembered(); Previewed(p, mem, "Gedächtnis", MemoryTests.Views(mem)); Reloaded(p, mem, "Gedächtnis", MemoryTests.Decisions(mem)); });  // ↳ Erinnerungen der Menschen im Tal ändern in der Vorschau nichts und gehen nach dem Laden gleich aus (BP-083.05).
        Step("Nachbardörfer", () => Towns(p));  // ↳ Ware verlässt den Hof im Nachbardorf, das Geld kommt genau mit der Rückkehr (BP-012.03).
        Step("Dorfwünsche", () => Wishes(p));  // ↳ Der Aufschlag des Wunschs der Woche gilt nur für die volle Menge, einmal je Woche und Ort (BP-012.04).
        Step("Dorfgedächtnis", () => Recalled(p));  // ↳ Die Erinnerung eines Orts verschiebt seinen Preis höchstens um 6 %, das Geld kommt genau wie angekündigt (BP-012.06).
        Step("Fuhrmann", () => Carter(p));  // ↳ Fuhrlohn einmal bei der Abfahrt, Ware bis zur Rückkehr gebunden, Erlös genau wie zu Fuß zur angekündigten Zeit (BP-012.07).
        Step("Mitbringsel", () => Fetched(p));  // ↳ Ware aus den Läden der Orte nur gegen den Preis des Aufbruchtags, genau einmal bei der Rückkehr, nie teurer als im Fachmarkt (BP-012.08).
        Step("Außenflächen", () => OwnLand(p));  // ↳ Geld nur für Kauf, Weg, Heu und Pacht in angezeigter Höhe, Obst ohne Geld ins Lager (BP-012.05).
        Step("Dorfprojekte", () => Donated(p));  // ↳ Geld und Hofware verlassen den Hof als Gabe an den Dorfrat, nichts kommt zurück (BP-088.05).
        Step("Mitmachen beim Fest", () => Feasted(p));  // ↳ Hofware verlässt den Hof als Beitrag zur Festaufgabe, Geld fließt keines (BP-088.06).
        var findings = p.Notes.Concat(PreviewCases()).Concat(ReloadCases()).Concat(HaggleCases()).Concat(SplitCases())  // ↳ Verbindet die Beobachtungen mit den gezielten Fehlerproben.
            .Concat(ReturnCases()).Concat(ResaleCases()).Concat(OvernightCases()).Concat(ReservedCases()).ToList();  // ↳ Ergänzt Rückgabe, Rückkauf, Tageswechsel und Sperrverlust.
        var serious = findings.Where(f => !f.StartsWith("P3", StringComparison.Ordinal)).ToList();  // ↳ Lässt ausschließlich Hinweise der Stufe P3 zu.
        if (serious.Count > 0) throw new InvalidOperationException("Preisschutz · " + string.Join(" | ", serious));  // ↳ Beendet den Lauf bei einem schweren Befund.
        Console.WriteLine($"OK PREISSCHUTZ · Szenario I Preismanipulation auf 3 Höfen, einer am letzten Angebotstag für Bauteile, und an einem eigenen Teich mit Geräten, Futtergabe und Nachtstrom · {p.Looks} Vorschauen ohne Wirkung und ohne wechselndes Angebot · " +  // ↳ Meldet die Zahl der geprüften Vorschauen.
            $"{p.Decided} Entscheidungen auf zwei geladenen Kopien gleich · {p.Talks} Verhandlungsstände innerhalb der Zahlungsbereitschaft und nach Laden gleich · " +  // ↳ Ergänzt die Vergleiche nach Laden und die Verhandlungen.
            $"{p.Splits} geteilte Verkäufe innerhalb der Rundungsgrenze (Hofstand je Zusatzfahrt 1 Cent, sonst 0 Cent) · {p.Lines} Preisstaffeln ohne Rabattkante · {p.Returns} Rückgaben ohne Vermehrung · " +  // ↳ Meldet Aufteilungen, Preisstaffeln und Rückgaben.
            $"{p.Bought} Kauf- und Rückkaufwege ohne Gewinn · {p.Pairs} Angebote über Mitternacht abgelehnt oder unverändert · " +  // ↳ Nennt Rückkaufwege und Vergleiche über Mitternacht.
            $"{p.Holds} Reservierungen ohne zweites Angebot, Marktwechsel einmal gebucht · Gegenproben lösen jeden Befund aus · {findings.Count} Hinweise P3");  // ↳ Meldet Reservierungen, Gegenproben und verbleibende Hinweise.
    }  // ↳ Ende von Check.

    // Kurzlauf für die Entwicklung: Befunde einzeln statt Abbruch.
    public static void Report()  // ↳ Startet den Kurzlauf mit ausführlichen Befunden.
    {  // ↳ Beginn von Report.
        try { Check(true); LinearBuildTests.PathCorner(); LinearBuildTests.PathMerge(); }  // ↳ Nur im Einzelaufruf ergänzen, der Gesamtlauf prüft die Wegkosten bereits beim Streckenbau.
        catch (InvalidOperationException e) { foreach (var f in e.Message.Split(" | ")) Console.WriteLine("BEFUND " + f); Environment.ExitCode = 1; }  // ↳ Gibt die Befunde einzeln aus und kennzeichnet den Prozess als fehlgeschlagen.
    }  // ↳ Ende von Report.
}  // ↳ Ende von PriceGuard.
