using System.Diagnostics;  // ↳ Misst die Rechenzeit je Spieljahr für die Jahreszeile.
using Bloom;  // ↳ Importiert Bloom

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Dauerlauf (BP-115.02): ein wachsender Hof über mehrere Spieljahre am Stück, gespielt wie von einer Person.
// Start mit dem echten Startgeld, ohne Geschenke und ohne Eingriffe in Kasse, Lager oder Uhr.
// Die Hofperson legt Beete an, sät je Jahreszeit, pflegt, erntet und verkauft, kauft Land, baut Hofstand,
// Schuppen, Regenstation, Gewächshaus, Hühnerstall, Küche und Teich, stellt Personal ein, kocht ein und nimmt
// Versicherung, Regeln und Lieferverträge, ab dem zweiten Jahr auch Steuerpflicht und Kredit. Zum Ausbau gehört ein
// Bienenstand mit Volk, das durchgesehen, gefüttert und geerntet wird, aus dem Wachs entstehen Kerzen. Dazwischen
// streut der Lauf die Zufallsgriffe der Logikprüfung.
// Geprüft wird mit denselben Regeln wie im Zufallsspiel: Kasse ohne Buchung, Ware an genau einem Ort,
// Personal, Verträge, Regeln, Auskunft ohne Nebenwirkung. Gespeichert wird zu zufälligen Uhrzeiten, auch mitten
// in einer Arbeit. Jeder Stand wird geladen, verglichen und zeitweise neben dem Original weitergespielt,
// regelmäßig spielt der Lauf mit der geladenen Kopie weiter. Nach den Zufallsgriffen jedes Tages muss der Hof
// ebenfalls speicherbar sein, auch wenn Besuche, Gänge und neue Aufträge noch laufen. Dazu kommen Sackgassen und
// hängende Aufträge. Höfe, auf denen die KI selbst entscheidet, spielen mit dem Weltmarkt-Modul und einer neuen
// Lesung je Spieljahr (BP-066.12).
// Wie im Spiel beginnt jeder Hof mit der Talgeschichte samt Anliegen, und die Hofpost beobachtet den Hof nach
// jedem Abschnitt des Tages (Main.LoadWorld, Operations).
static partial class LogicAudit  // ↳ Erweitert die Logikprüfung um den mehrjährigen Lauf.
{  // ↳ Beginn von LogicAudit
    sealed class Holding  // ↳ Zähler des Dauerlaufs neben den Zählern der Logikprüfung.
    {  // ↳ Beginn von Holding
        public int Harvests, Sown, Sold, Cooked, Visits, Built, Parcels, Hired, Shifts, Deals, Extras, Reloads, Stalled, Loans, Returns;  // ↳ Zählt nur tatsächlich angenommene Handgriffe.
        public int Probes, Readings;  // ↳ Speicherproben nach den Zufallsgriffen und übernommene Weltmarktlesungen.
        public int LongestWait;  // ↳ Längste Wartezeit eines eigenen Auftrags in Spielminuten.
        public decimal Low = decimal.MaxValue;  // ↳ Niedrigster Kassenstand nach einem Tagesabschluss.
        public int Bytes;  // ↳ Größe des letzten Spielstands.
        public Youth Young = new(0);  // ↳ Zähler und eigene Zufallsfolge der jüngeren Systeme, je Hof neu angelegt.
        public readonly List<string> Years = [];  // ↳ Eine Zeile je abgeschlossenem Spieljahr.
    }  // ↳ Ende von Holding

    // Ein eigener Auftrag der Hofperson: ausführen, bis zum Ende laufen lassen, Tageswechsel melden.
    // Liefert false, wenn der Auftrag abgelehnt wurde oder der Tag dabei zu Ende ging.
    static bool Do(Trial run, Holding h, string name, Func<Result> command)  // ↳ Leichte Form von Try ohne Zustandsvergleich, für die vielen geplanten Griffe.
    {  // ↳ Beginn von Do
        var v = run.V;  // ↳ Initialisiert v mit run.V
        int day = v.F.Day;  // ↳ Hält den Tag fest, an dem der Auftrag beginnt.
        run.Last = name;  // ↳ Benennt den Schritt für einen späteren Befund.
        Result r;  // ↳ Legt r vom Typ Result an
        try { r = command(); }  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        catch (Exception e) when (e is not OutOfMemoryException)  // ↳ Ein Absturz ist ein Befund, der Lauf geht auf einer Kopie weiter.
        {  // ↳ Beginn von Fehlerbehandlung
            run.Note("P0 Absturz", $"{name}: {e.GetType().Name} {e.Message}");  // ↳ Ruft run.Note auf
            Recover(run);  // ↳ Setzt auf dem letzten gültigen Stand fort.
            return false;  // ↳ Liefert false
        }  // ↳ Ende von Fehlerbehandlung
        if (!r.Ok) { run.Refused++; return false; }  // ↳ Eine Ablehnung zählt, ändert aber nichts.
        run.Done++;  // ↳ Erhöht run.Done um eins
        double start = v.F.Played;  // ↳ Spielzeit bei der Auftragsvergabe.
        for (int i = 0; v.Busy || v.Player.Next != null; i++)  // ↳ Wartet, bis die Hofperson wieder frei ist.
        {  // ↳ Beginn von Zählschleife
            if (i >= 24000) { run.Note("P1 Auftrag endet nicht", $"{name} nach {(v.F.Played - start) * Valley.ClockRate:0} Spielminuten · {string.Join(", ", v.Player.Jobs.Select(j => j.Tool))}"); v.Cancel(false); break; }  // ↳ Mehr als ein ganzer Spieltag für einen Auftrag gilt als hängend.
            try { v.Advance(.25); }  // ↳ Viertelsekunden wie im Bilanzlauf.
            catch (Exception e) when (e is not OutOfMemoryException)  // ↳ Auch der Spielschritt selbst darf nicht abstürzen.
            {  // ↳ Beginn von Fehlerbehandlung
                run.Note("P0 Absturz", $"Spielschritt während {name}: {e.GetType().Name} {e.Message}");  // ↳ Ruft run.Note auf
                Recover(run);  // ↳ Setzt auf dem letzten gültigen Stand fort.
                return false;  // ↳ Liefert false
            }  // ↳ Ende von Fehlerbehandlung
        }  // ↳ Ende von Zählschleife
        h.LongestWait = Math.Max(h.LongestWait, (int)((v.F.Played - start) * Valley.ClockRate));  // ↳ Merkt sich die längste Auftragsdauer.
        Books(run);  // ↳ Jeder Auftrag mit Geld läuft durch dieselbe Kassenprüfung.
        return v.F.Day == day;  // ↳ Nach Mitternacht beginnt der nächste Tag mit eigener Planung.
    }  // ↳ Ende von Do

    // Nach einem Absturz mit dem letzten gespeicherten Stand weiterspielen.
    static byte[]? lastGood;  // ↳ Letzter Spielstand, der Speichern und Laden bestanden hat.
    static int rewinds;  // ↳ Zählt Neubeginne auf einem älteren Stand nach einem Absturz.
    static void Recover(Trial run)  // ↳ Definiert die Aktion Recover
    {  // ↳ Beginn von Recover
        if (lastGood == null) throw new InvalidOperationException("Dauerlauf · Absturz vor dem ersten Speicherstand · " + string.Join(" | ", run.Findings));  // ↳ Ohne Sicherung gibt es keinen Neubeginn.
        run.V = ValleyStore.Decode(lastGood);  // ↳ Setzt run.V auf ValleyStore.Decode(lastGood)
        rewinds++;  // ↳ Der Kalender springt dabei zurück, das ist kein Stillstand.
        run.Day = run.V.F.Day;  // ↳ Die Kassenprüfung beginnt am geladenen Tag neu.
        var log = run.V.F.Log;  // ↳ Initialisiert log mit run.V.F.Log
        run.Opening = run.V.F.Money - log.Gain + log.Cost - log.Funding;  // ↳ Anfangskasse des geladenen Tages.
    }  // ↳ Ende von Recover

    static IEnumerable<Site> Mine(Valley v, string kind) => v.S.Sites.Where(s => s.Owner == 0 && s.Kind == kind);  // ↳ Eigene Flächen einer Art.

    // Erwarteter Erlös je Tag einer Kultur, wie im Bilanzlauf der Balance.
    static double PerDay(string k)  // ↳ Definiert PerDay mit Rückgabetyp double
    {  // ↳ Beginn von PerDay
        var g = Valley.Content.Goods[k];  // ↳ Initialisiert g mit Valley.Content.Goods[k]
        int span = g.Days + Math.Max(0, g.Cycles - 1) * g.Regrow;  // ↳ Initialisiert span mit g.Days + Math.Max(0, g.Cycles - 1) * g.Regrow
        return (double)(g.Base * g.Yield * g.Cycles - g.Seed) / Math.Max(1, span);  // ↳ Liefert (double)(g.Base * g.Yield * g.Cycles - g…
    }  // ↳ Ende von PerDay

    // Ernten, säen, jäten, düngen, gießen. Liefert false, wenn der Tag dabei endete.
    static bool Tend(Trial run, Holding h, Site site, List<string> ranked, int turn)  // ↳ Dieselbe Arbeitsfolge für Freiland und Gewächshaus.
    {  // ↳ Beginn von Tend
        var v = run.V;  // ↳ Initialisiert v mit run.V
        var pos = site.At;  // ↳ Initialisiert pos mit site.At
        if (v.F.Find(site.Id) is not { } bed) return true;  // ↳ Eine inzwischen abgebaute Fläche überspringen.
        if (bed.Ready)  // ↳ Führt den Zweig aus, wenn bed.Ready
        {  // ↳ Beginn von Bedingung bed.Ready
            int before = v.Stock;  // ↳ Initialisiert before mit v.Stock
            if (v.Stock >= v.Capacity) return true;  // ↳ Ein volles Lager lässt die Ernte stehen.
            bool same = Do(run, h, "Ernte", () => v.Order("harvest", pos));  // ↳ Initialisiert same mit Do(run, h, "Ernte", () => v.Order("harvest",…
            if (v.Stock > before) h.Harvests++;  // ↳ Zählt nur die eingelagerte Ernte.
            if (!same && v.F.Day != run.Day) return false;  // ↳ Beendet die Pflege nach einem Tageswechsel.
        }  // ↳ Ende von Bedingung bed.Ready
        if (v.F.Find(site.Id) is not { } plot) return true;  // ↳ Initialisiert plot
        if (plot.Crop == "" && ranked.Count > 0)  // ↳ Führt den Zweig aus, wenn plot.Crop == "" && ranked.Count > 0
        {  // ↳ Beginn von Bedingung plot.Crop == "" && ranked.Count > 0
            foreach (var k in ranked.Skip(turn % Math.Min(3, ranked.Count)).Concat(ranked))  // ↳ Wechselt zwischen den drei besten Kulturen der Jahreszeit.
            {  // ↳ Beginn von Schleife über ranked
                if (v.F.Seeds[k] == 0 && v.F.Money >= v.Game.Cost(k) + 5) Do(run, h, "Saatkauf " + k, () => v.Buy(k));  // ↳ Kauft Saat nur mit kleiner Rücklage.
                if (v.F.Day != run.Day) return false;  // ↳ Beendet den Aufruf, falls v.F.Day != run.Day
                if (v.F.Seeds[k] > 0)  // ↳ Führt den Zweig aus, wenn v.F.Seeds[k] > 0
                {  // ↳ Beginn von Bedingung v.F.Seeds[k] > 0
                    bool ok = Do(run, h, "Aussaat " + k, () => v.Order("sow", pos, k));  // ↳ Initialisiert ok mit Do(run, h, "Aussaat " + k, () => v.Order("sow",…
                    if (v.F.Find(site.Id) is { Crop.Length: > 0 }) { h.Sown++; break; }  // ↳ Eine gelungene Aussaat beendet die Kulturwahl.
                    if (!ok && v.F.Day != run.Day) return false;  // ↳ Beendet den Aufruf, falls !ok && v.F.Day != run.Day
                }  // ↳ Ende von Bedingung v.F.Seeds[k] > 0
            }  // ↳ Ende von Schleife über ranked
        }  // ↳ Ende von Bedingung plot.Crop == "" && ranked.Count > 0
        if (v.F.Find(site.Id) is not { Crop.Length: > 0 } crop) return true;  // ↳ Ein leeres Beet braucht keine Pflege.
        if (crop.Weed && !Do(run, h, "Jäten", () => v.Order("weed", pos)) && v.F.Day != run.Day) return false;  // ↳ Beendet den Aufruf, falls crop.Weed && !Do(run, h, "Jäten", () => v…
        if (!crop.Feed && !crop.Ready && Math.Min(crop.Soil.N, Math.Min(crop.Soil.P, crop.Soil.K)) < 14)  // ↳ Düngt wie der Bilanzlauf bei knappen Nährstoffen.
        {  // ↳ Beginn von Bedingung !crop.Feed && Math.Min(crop.Soil.N…
            if (v.F.Items["compost"] == 0 && v.F.Money >= v.Game.Cost("compost") + 10) Do(run, h, "Kompostkauf", () => v.Buy("compost"));  // ↳ Kauft Kompost nur mit Rücklage.
            if (v.F.Day != run.Day) return false;  // ↳ Beendet den Aufruf, falls v.F.Day != run.Day
            if (v.F.Items["compost"] > 0 && !Do(run, h, "Düngen", () => v.Order("feed", pos)) && v.F.Day != run.Day) return false;  // ↳ Beendet den Aufruf, falls v.F.Items["compost"] > 0 && !Do(run, h,…
        }  // ↳ Ende von Bedingung !crop.Feed && Math.Min(crop.Soil.N…
        if (v.F.Find(site.Id) is { Crop.Length: > 0 } dry && !v.Game.Wet(dry) && v.CanHolder == null &&  // ↳ Gießt nur, wenn die Kanne nicht beim Personal ist.
            !Do(run, h, "Gießen", () => v.Order("water", pos)) && v.F.Day != run.Day) return false;  // ↳ Beendet den Aufruf, falls ein Tageswechsel die Pflege beendet.
        return v.F.Day == run.Day;  // ↳ Liefert v.F.Day == run.Day
    }  // ↳ Ende von Tend

    // Alles, was frei im Lager liegt, am Dorfmarkt anbieten.
    static bool Market(Trial run, Holding h)  // ↳ Definiert Market mit Rückgabetyp bool
    {  // ↳ Beginn von Market
        var v = run.V;  // ↳ Initialisiert v mit run.V
        foreach (var lot in v.S.Lots.Where(l => l.Store == 0).ToArray())  // ↳ Nur Ware aus dem Haus, die Kühlzelle bleibt für den Hofstand.
        {  // ↳ Beginn von Schleife über v.S.Lots
            if (v.FindLot(lot.Id) is not { } now) continue;  // ↳ Eine Charge kann schon mit einer früheren Fahrt fort sein.
            Trade? offer;  // ↳ Legt offer vom Typ Trade? an
            try { offer = v.Offer(v.Market.Id, now.K, now.Q, now.N); }  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
            catch (Exception e) when (e is not OutOfMemoryException) { run.Note("P0 Absturz", $"Marktangebot {now.K}: {e.GetType().Name} {e.Message}"); continue; }  // ↳ Behandelt Exception
            if (offer == null) continue;  // ↳ Ohne Käufer bleibt die Ware im Lager.
            int before = v.Stock;  // ↳ Initialisiert before mit v.Stock
            bool same = Do(run, h, $"Marktverkauf {offer.Units} × {offer.K}", () => v.Ship(offer));  // ↳ Initialisiert same mit Do(run, h, $"Marktverkauf {offer.Units} ×…
            h.Sold += Math.Max(0, before - v.Stock);  // ↳ Zählt den tatsächlichen Abgang.
            if (!same && v.F.Day != run.Day) return false;  // ↳ Beendet den Aufruf, falls !same && v.F.Day != run.Day
        }  // ↳ Ende von Schleife über v.S.Lots
        return v.F.Day == run.Day;  // ↳ Liefert v.F.Day == run.Day
    }  // ↳ Ende von Market

    // Freie Fläche für ein Gebäude suchen und bauen, ohne die Rücklage anzutasten.
    static bool Place(Trial run, Holding h, string kind, decimal reserve)  // ↳ Definiert Place mit Rückgabetyp bool
    {  // ↳ Beginn von Place
        var v = run.V;  // ↳ Initialisiert v mit run.V
        if (v.F.Money < v.NextPrice(kind) + reserve) return false;  // ↳ Baut nur mit Rücklage.
        var home = v.Home.Door;  // ↳ Initialisiert home mit v.Home.Door
        for (int r = 3; r < 30; r++)  // ↳ Sucht in Ringen um das Landhaus.
            for (int i = 0; i < 8 * r; i += 3)  // ↳ Wiederholt den Schritt, solange i < 8 * r
            {  // ↳ Beginn von Zählschleife
                int side = i / (2 * r), at = i % (2 * r) - r;  // ↳ Legt side, at vom Typ int an
                var c = side switch { 0 => home.Offset(at, -r), 1 => home.Offset(r, at), 2 => home.Offset(-at, r), _ => home.Offset(-r, -at) };  // ↳ Läuft den Ring Seite für Seite ab.
                if (!v.CheckSite(new Site(0, kind, c, 0, 0)).Ok) continue;  // ↳ Prüft die Fläche ohne Buchung.
                int count = v.S.Sites.Count(s => s.Owner == 0 && s.Kind == kind);  // ↳ Zählt vorhandene Gebäude derselben Art.
                if (!Do(run, h, "Bauen " + kind, () => v.Build(kind, c))) return false;  // ↳ Bricht nach Ablehnung oder Tageswechsel ab.
                if (v.S.Sites.Count(s => s.Owner == 0 && s.Kind == kind) > count || v.S.Sites.Any(s => s.Kind == kind && s.At == c)) h.Built++;  // ↳ Zählt auch eine abgesteckte Baustelle.
                return true;  // ↳ Liefert true
            }  // ↳ Ende von Zählschleife
        return false;  // ↳ Kein freier Platz auf eigenem Land.
    }  // ↳ Ende von Place

    // Neues Beet neben den vorhandenen anlegen.
    static bool Dig(Trial run, Holding h)  // ↳ Definiert Dig mit Rückgabetyp bool
    {  // ↳ Beginn von Dig
        var v = run.V;  // ↳ Initialisiert v mit run.V
        for (int i = 0; i < 400; i++)  // ↳ Dasselbe Raster wie im Bilanzlauf.
        {  // ↳ Beginn von Zählschleife
            var c = new Cell(i % 20 - 10, i / 20 - 10);  // ↳ Initialisiert c mit ein neues Objekt vom Typ Cell
            if (!v.CheckSite(new Site(0, "bed", c, 0, 0)).Ok) continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !v.CheckSite(new Site(0, "bed",…
            int before = v.F.Tiles.Count;  // ↳ Initialisiert before mit v.F.Tiles.Count
            Do(run, h, "Beet anlegen", () => v.Order("hoe", c));  // ↳ Ruft Do auf
            return v.F.Tiles.Count > before;  // ↳ Liefert v.F.Tiles.Count > before
        }  // ↳ Ende von Zählschleife
        return false;  // ↳ Liefert false
    }  // ↳ Ende von Dig

    // Handgriffe an Hühnerstall, Küche, Teich, Bäumen und übrigen Anlagen, die das Spiel als bereit anbietet.
    static readonly string[] Chores = ["hen_feed", "hen_water", "hen_collect", "hen_care", "jar", "pick", "roots", "fish_feed", "fish_filter", "bee_buy", "bee_check", "bee_harvest", "bee_feed", "bee_candle"];  // ↳ Pflegegriffe, an der Beute auch Kauf von Volk und Futter.
    static bool Visit(Trial run, Holding h)  // ↳ Definiert Visit mit Rückgabetyp bool
    {  // ↳ Beginn von Visit
        var v = run.V;  // ↳ Initialisiert v mit run.V
        foreach (var site in v.S.Sites.Where(s => s.Owner == 0 && !s.Grows && s.Kind != "bed").ToArray())  // ↳ Alle eigenen Anlagen außer Beeten und Gewächshäusern.
        {  // ↳ Beginn von Schleife über v.S.Sites
            IReadOnlyList<WorldAction> list;  // ↳ Legt list vom Typ IReadOnlyList<WorldAction> an
            try { list = Quote(run, "Handgriffe an " + site.Kind, () => v.ActionsAt(site.Id)); }  // ↳ Die Vorschau darf nichts verändern.
            catch (Exception e) when (e is not OutOfMemoryException) { run.Note("P0 Absturz", $"Handgriffe an {site.Kind}: {e.GetType().Name} {e.Message}"); continue; }  // ↳ Behandelt Exception
            foreach (var a in list.Where(a => a.Ready && Chores.Contains(a.Key)).Take(2))  // ↳ Höchstens zwei Griffe je Anlage und Tag.
            {  // ↳ Beginn von Schleife über list
                if (v.CanHolder != null && a.Key is "hen_water" or "roots") continue;  // ↳ Die Kanne ist beim Personal.
                string key = a.Key;  // ↳ Initialisiert key mit a.Key
                // Der erste Griff kann Zeit, Wetter und Bestand ändern. Verglichen wird die Vorschau unmittelbar vor der Ausführung.
                WorldAction? now;  // ↳ Vorschau desselben Griffs zum Zeitpunkt der Ausführung.
                try { now = v.ActionsAt(site.Id).FirstOrDefault(x => x.Key == key); }  // ↳ Ohne Zustandsvergleich, den hat die erste Vorschau der Anlage schon geleistet.
                catch (Exception e) when (e is not OutOfMemoryException) { run.Note("P0 Absturz", $"Handgriffe an {site.Kind}: {e.GetType().Name} {e.Message}"); break; }  // ↳ Meldet einen Absturz der Vorschau und lässt die Anlage aus.
                if (now is not { Ready: true }) continue;  // ↳ Inzwischen gesperrt, etwa weil die Wurzeln nach Regen feucht sind.
                string refusal = "";  // ↳ Begründung, falls die Ausführung ablehnt.
                int done = run.Done;  // ↳ Initialisiert done mit run.Done
                bool ok = Do(run, h, $"{key} an {site.Kind}", () => { var r = v.Perform(site.Id, key); if (!r.Ok) refusal = r.Message; return r; });  // ↳ Führt den angebotenen Griff aus und merkt eine Ablehnung.
                if (run.Done > done) h.Visits++;  // ↳ Zählt nur angenommene Griffe.
                else if (refusal != "")  // ↳ Vorschau „bereit“, Ausführung abgelehnt: dieselbe Regel wie im Zufallsspiel.
                    run.Note("P2 Vorschau und Ausführung weichen ab", $"{key} an {site.Kind}: Vorschau bereit, Ausführung abgelehnt: {refusal}");  // ↳ Nennt die Begründung der Ablehnung.
                if (!ok && v.F.Day != run.Day) return false;  // ↳ Beendet den Aufruf, falls !ok && v.F.Day != run.Day
            }  // ↳ Ende von Schleife über list
        }  // ↳ Ende von Schleife über v.S.Sites
        return v.F.Day == run.Day;  // ↳ Liefert v.F.Day == run.Day
    }  // ↳ Ende von Visit

    // In der eigenen Küche zwei gleiche freie Stücke einkochen, wenn die Vorschau einen Ansatz anbietet.
    static bool Kitchen(Trial run, Holding h)  // ↳ Definiert Kitchen mit Rückgabetyp bool
    {  // ↳ Beginn von Kitchen
        var v = run.V;  // ↳ Initialisiert v mit run.V
        if (!Mine(v, "kitchen").Any() || v.F.Kitchen.Count > 0 || v.CanHolder != null) return true;  // ↳ Ein Ansatz zur Zeit und nur mit freier Kanne.
        foreach (var lot in v.S.Lots.Where(l => l.Store == 0).OrderBy(l => l.Until).ThenBy(l => l.Id).ToArray())  // ↳ Die älteste Ware zuerst.
        {  // ↳ Beginn von Schleife über v.S.Lots
            if (Valley.Content.Recipe(lot.K) || v.FreeForSale(lot) < 2) continue;  // ↳ Keine fertigen Gläser und keine verplante Ware.
            var view = Quote(run, "Kochvorschau", () => v.CompareLot(lot.Id));  // ↳ Die Vorschau darf nichts verändern.
            if (view.Cook is not { Block: "" } || view.CookBlock != "") continue;  // ↳ Nur ein ausführbarer Ansatz.
            int pots = v.F.Kitchen.Count;  // ↳ Initialisiert pots mit v.F.Kitchen.Count
            bool same = Do(run, h, "Einkochen " + lot.K, () => v.ConfirmLot(view, "cook"));  // ↳ Initialisiert same mit Do(run, h, "Einkochen " + lot.K, () => v…
            if (v.F.Kitchen.Count > pots) h.Cooked++;  // ↳ Zählt nur einen tatsächlich angesetzten Topf.
            return same || v.F.Day == run.Day;  // ↳ Ein Ansatz je Tag.
        }  // ↳ Ende von Schleife über v.S.Lots
        return true;  // ↳ Liefert true
    }  // ↳ Ende von Kitchen

    // Personal: eine Aushilfe für Gießen, Ernte und Stall, ab mehr Kasse eine Teilzeitkraft.
    static void Staffing(Trial run, Holding h)  // ↳ Definiert die Aktion Staffing
    {  // ↳ Beginn von Staffing
        var v = run.V;  // ↳ Initialisiert v mit run.V
        if (!v.Established) return;  // ↳ Personal erst auf dem laufenden Hof.
        foreach (var (key, kind, need) in new[] { ("enno", Contract.Aushilfe, 400m), ("tomke", Contract.Teilzeit, 2500m) })  // ↳ Zwei Stufen nach Kassenstand.
        {  // ↳ Beginn von Schleife
            var w = v.Employee(key);  // ↳ Initialisiert w mit v.Employee(key)
            if (w == null && v.F.Money >= need)  // ↳ Stellt erst mit ausreichender Rücklage ein.
            {  // ↳ Beginn von Bedingung w == null && v.F.Money >= need
                if (Do(run, h, "Einstellung " + key, () => v.Engage(key, kind))) h.Hired++;  // ↳ Zählt eine angenommene Einstellung.
                if (v.Employee(key) != null) Do(run, h, "Aufgaben " + key, () => v.SetDuties(key, (1 << Valley.StaffTools.Length) - 1, true));  // ↳ Alle Aufgaben, selbständig.
                continue;  // ↳ Wechselt zum nächsten Durchlauf
            }  // ↳ Ende von Bedingung w == null && v.F.Money >= need
            if (w != null && v.F.Money < need / 4)  // ↳ Bei leerer Kasse wieder entlassen.
            {  // ↳ Beginn von Bedingung w != null && v.F.Money < need / 4
                Do(run, h, "Kündigung " + key, () => v.Dismiss(key));  // ↳ Ruft Do auf
                continue;  // ↳ Wechselt zum nächsten Durchlauf
            }  // ↳ Ende von Bedingung w != null && v.F.Money < need / 4
            // Die Aushilfe kommt an drei Tagen der Woche für vier Stunden ab der nächsten vollen Viertelstunde.
            if (w is { OnDuty: false } && kind == Contract.Aushilfe && v.F.Day % 7 is 1 or 3 or 5 && w.Sick < v.F.Day && v.F.Minutes < 840)  // ↳ Führt den Zweig aus, wenn eine Buchung heute sinnvoll ist.
            {  // ↳ Beginn von Bedingung
                int start = 15 * ((int)Math.Ceiling(v.F.Minutes / 15) + 1);  // ↳ Beginn in Fünfminutenschritten nach jetzt.
                run.Last = "Schichtbuchung " + key;  // ↳ Setzt run.Last
                try { if (v.BookShift(key, v.F.Day, start, 240).Ok) h.Shifts++; }  // ↳ Zählt angenommene Buchungen.
                catch (Exception e) when (e is not OutOfMemoryException) { run.Note("P0 Absturz", $"Schichtbuchung: {e.GetType().Name} {e.Message}"); }  // ↳ Behandelt Exception
            }  // ↳ Ende von Bedingung
        }  // ↳ Ende von Schleife
    }  // ↳ Ende von Staffing

    // Ausbau: Korb, Land, Gebäude als Ziele, Komposter, Schubkarre, Versicherung, Regeln, Liefervertrag.
    static readonly string[] Goals = ["stand", "shed", "pump", "glass", "coop", "kitchen", "pond", "hive"];  // ↳ Die Ziele des wachsenden Hofs der Balance, dazu ein Bienenstand.
    static bool Expand(Trial run, Holding h)  // ↳ Definiert Expand mit Rückgabetyp bool
    {  // ↳ Beginn von Expand
        var v = run.V;  // ↳ Initialisiert v mit run.V
        if (v.F.Up["bag"] == 0 && v.F.Money >= Valley.BasketCost + 40 && !Do(run, h, "Korb vergrößern", () => v.Upgrade()) && v.F.Day != run.Day) return false;  // ↳ Erst der große Korb.
        if (v.S.Land.Where(p => p.Owner == -1 && v.Adjacent(p)).OrderBy(v.LandPrice).FirstOrDefault() is { } plot && v.F.Money >= v.LandPrice(plot) + 120)  // ↳ Land nur mit Rücklage.
        {  // ↳ Beginn von Bedingung Landkauf
            int owned = v.S.Land.Count(p => p.Owner == 0);  // ↳ Initialisiert owned
            run.Last = "Landkauf";  // ↳ Setzt run.Last auf "Landkauf"
            try { if (v.BuyLand(plot.Key).Ok && v.S.Land.Count(p => p.Owner == 0) > owned) h.Parcels++; }  // ↳ Zählt eine erworbene Parzelle.
            catch (Exception e) when (e is not OutOfMemoryException) { run.Note("P0 Absturz", $"Landkauf: {e.GetType().Name} {e.Message}"); }  // ↳ Behandelt Exception
            Books(run);  // ↳ Ruft Books mit run auf
        }  // ↳ Ende von Bedingung Landkauf
        foreach (var kind in Goals)  // ↳ Jede Art einmal, ein zweites Gewächshaus erst mit viel Kasse.
        {  // ↳ Beginn von Schleife über Goals
            int have = v.S.Sites.Count(s => s.Owner == 0 && s.Kind == kind);  // ↳ Initialisiert have
            if (have > (kind == "glass" && v.F.Money > 3000 ? 1 : 0)) continue;  // ↳ Überspringt vorhandene Gebäude.
            Place(run, h, kind, 60);  // ↳ Ruft Place auf
            if (v.F.Day != run.Day) return false;  // ↳ Beendet den Aufruf, falls v.F.Day != run.Day
        }  // ↳ Ende von Schleife über Goals
        if (v.Bin == null && v.F.Money > 300) Do(run, h, "Komposter", () => v.InstallBin());  // ↳ Komposter ab etwas Kasse.
        if (v.Bin is { } bin && (bin.Ready || !bin.Running && bin.Waiting >= Valley.Composting.Portions)) Do(run, h, "Kompostarbeit", () => v.BinWork());  // ↳ Setzt Kompost an oder entnimmt ihn.
        if (v.F.Money > 600 && v.WheelUse == "nicht vorhanden") Do(run, h, "Schubkarre", () => v.BuyBarrow());  // ↳ Die Schubkarre ab mittlerer Kasse.
        if (Mine(v, "shed").FirstOrDefault() is { } shed && v.F.Money > 900 && v.S.Flow?.Rooms.ContainsKey(shed.Id) != true) Do(run, h, "Kühlzelle", () => v.Install(shed.Id));  // ↳ Kühlzelle im ersten Schuppen.
        if (v.F.Year >= 2 && v.S.Cover == null && v.F.Money > 500) Do(run, h, "Ernteversicherung", () => v.TakeCover());  // ↳ Versicherung ab dem zweiten Jahr.
        if (v.F.Year >= 2 && v.S.Rules == null && v.F.Money > 400)  // ↳ Zwei Betriebsregeln ab dem zweiten Jahr.
        {  // ↳ Beginn von Bedingung Regeln
            Do(run, h, "Betriebsregel", () => v.AddRule("dry", 40, 3, "auto"));  // ↳ Gießen bei Trockenheit.
            Do(run, h, "Betriebsregel", () => v.AddRule("ripe", 1, 3, "ask"));  // ↳ Vorschlag bei reifer Ernte.
        }  // ↳ Ende von Bedingung Regeln
        if (v.F.Year >= 2 && !v.Contracts.Any() && v.F.Money > 800 && v.F.Day % 14 == 3)  // ↳ Ein Liefervertrag für eine angebaute Kultur.
        {  // ↳ Beginn von Bedingung Liefervertrag
            var grown = v.F.Tiles.Where(t => t.Crop != "").Select(t => t.Crop).Distinct().OrderBy(k => k, StringComparer.Ordinal).FirstOrDefault();  // ↳ Wählt eine Kultur aus dem eigenen Anbau.
            if (grown != null)  // ↳ Führt den Zweig aus, wenn grown != null
            {  // ↳ Beginn von Bedingung grown != null
                var terms = Quote(run, "Vertragsangebot", () => v.DealQuote(grown));  // ↳ Die Vorschau darf nichts verändern.
                run.Last = "Liefervertrag";  // ↳ Setzt run.Last auf "Liefervertrag"
                try { if (v.SignDeal(terms).Ok) h.Deals++; }  // ↳ Zählt einen unterschriebenen Vertrag.
                catch (Exception e) when (e is not OutOfMemoryException) { run.Note("P0 Absturz", $"Liefervertrag: {e.GetType().Name} {e.Message}"); }  // ↳ Behandelt Exception
            }  // ↳ Ende von Bedingung grown != null
        }  // ↳ Ende von Bedingung Liefervertrag
        Finances(run, h);  // ↳ Ab dem zweiten Jahr Steuer und Kredit über die gewöhnlichen Befehle.
        return v.F.Day == run.Day;  // ↳ Liefert v.F.Day == run.Day
    }  // ↳ Ende von Expand

    // Geld und Steuern ab dem zweiten Jahr: Steuerpflicht mit Erklärung einige Tage nach dem Jahresende, ein Kreditprofil
    // mit Stundung, Umschuldung und Sanierungsverfahren, aber ohne Betriebsaufgabe. Geliehen wird in der Kassenflaute und
    // gelegentlich für den Ausbau, abgelöst bei voller Kasse. Manche Rate wird gestundet, manche Laufzeit verlängert.
    static void Finances(Trial run, Holding h)  // ↳ Spielt Steuer und Kredit wie eine Person, ohne Eingriff in die Kasse.
    {  // ↳ Beginn von Finances
        var v = run.V;  // ↳ Der laufende Hof.
        if (v.F.Year < 2 || v.F.Day != run.Day) return;  // ↳ Im ersten Jahr und nach dem Tageswechsel nichts davon.
        if (v.Taxes == null && v.F.Money > 600) Do(run, h, "Steuerpflicht", () => v.SetTaxRule(true));  // ↳ Die Steuerpflicht beginnt einmal, mit etwas Rücklage.
        if (v.PendingTaxYear != null && run.R.Next(4) == 0 && v.TaxReturn() is { } draft && Do(run, h, "Steuererklärung", () => v.FileTaxReturn(draft))) h.Returns++;  // ↳ Ohne Erklärung schätzt das Finanzamt.
        if (v.Bank.Rules.Risk == CreditRisk.Off && v.Bank.Loan == null) Do(run, h, "Kreditprofil", () => v.SetMoneyRules(new(CreditRisk.Normal, true, true)));  // ↳ Mit Stundung und Sanierungsverfahren, ohne Betriebsaufgabe.
        if (v.Bank.Loan is not { } loan)  // ↳ Ohne laufenden Kredit nur in der Kassenflaute leihen.
        {  // ↳ Beginn von Bedingung ohne Kredit
            decimal amount = Math.Floor(v.CreditLimit() / 5) * 5;  // ↳ Der volle Rahmen in Schritten von 5 €.
            int weeks = new[] { 2, 4, 8 }[run.R.Next(3)];  // ↳ Eine der drei Laufzeiten.
            if ((v.F.Money < 80 || run.R.Next(28) == 0) && amount >= 10 && Quote(run, "Kreditplan", () => v.FinancePlan(CreditAction.Borrow, amount, weeks)) is { Ok: true } plan && Do(run, h, "Kredit", () => v.AcceptFinance(plan))) h.Loans++;  // ↳ In der Kassenflaute oder etwa zweimal im Jahr für den Ausbau. Die Vorschau darf nichts verändern.
            return;  // ↳ Ein neuer Kredit wird erst am nächsten Tag weiter bedient.
        }  // ↳ Ende von Bedingung ohne Kredit
        CreditAction? step = v.F.Money > 1500 && run.R.Next(10) == 0 ? CreditAction.Settle : loan.Due <= v.F.Day && run.R.Next(4) == 0 ? CreditAction.Defer : run.R.Next(20) == 0 ? CreditAction.Extend : null;  // ↳ Ablösen bei voller Kasse, eine fällige Rate stunden oder die Laufzeit strecken, jeweils einmal je Kredit.
        if (step is { } action && Quote(run, "Kreditplan", () => v.FinancePlan(action)) is { Ok: true } offer) Do(run, h, "Kredit " + action, () => v.AcceptFinance(offer));  // ↳ Nur ein gültiges Angebot wird angenommen, alle übrigen Raten zieht der Abend.
    }  // ↳ Ende von Finances

    // Ein Speicherstand zur zufälligen Uhrzeit, ab und zu mit einem halb erledigten Auftrag.
    static void Checkpoint(Trial run, Holding h, bool resume)  // ↳ Definiert die Aktion Checkpoint
    {  // ↳ Beginn von Checkpoint
        var v = run.V;  // ↳ Initialisiert v mit run.V
        if (run.R.Next(3) == 0 && v.F.Tiles.FirstOrDefault(t => t.Crop != "" && !v.Game.Wet(t)) is { } dry && v.CanHolder == null && v.By(dry.Id) is { } site)  // ↳ Mitten im Gießgang speichern.
        {  // ↳ Beginn von Bedingung
            run.Last = "Speichern mitten im Gießen";  // ↳ Setzt run.Last
            if (v.Order("water", site.At).Ok) v.Advance(run.R.Next(5, 90) / (double)Valley.ClockRate);  // ↳ Wenige Spielminuten nach dem Auftrag.
        }  // ↳ Ende von Bedingung
        else run.Last = "Speichern";  // ↳ Setzt run.Last auf "Speichern"
        Persist(run, run.R.Next(3) == 0);  // ↳ Lädt den Stand, vergleicht und spielt zeitweise beide Kopien weiter.
        bool saved = false;  // ↳ Nur ein eben gespeicherter Stand darf die laufende Partie ersetzen.
        try { v.FlushNotes(); var bytes = ValleyStore.Encode(v); h.Bytes = bytes.Length; lastGood = bytes; saved = true; }  // ↳ Der geprüfte Stand dient als Sicherung nach einem Absturz.
        catch (InvalidDataException e) { run.Note("P0 Spielstand nicht speicherbar", (e.InnerException ?? e).Message); }  // ↳ Behandelt InvalidDataException
        if (resume && saved) { run.V = ValleyStore.Decode(lastGood!); h.Reloads++; }  // ↳ Weiter mit der geladenen Kopie wie nach einem Neustart. Scheitert das Speichern, spielt der Hof weiter, statt auf einen älteren Tag zurückzuspringen.
    }  // ↳ Ende von Checkpoint

    // Ein Spieltag: Markt, Pflege, Anlagen, Küche, Personal, Ausbau, Zufallsgriffe, Speichern, Tagesabschluss.
    static void PlayDay(Trial run, Holding h, int extras)  // ↳ Definiert die Aktion PlayDay
    {  // ↳ Beginn von PlayDay
        var v = run.V;  // ↳ Initialisiert v mit run.V
        int day = v.F.Day, season = v.F.Season;  // ↳ Legt day, season vom Typ int an
        int save = run.R.Next(8);  // ↳ Wählt den Abschnitt des Tages für den Speicherstand.
        bool resume = day % 5 == 0;  // ↳ An jedem fünften Tag geht es mit der geladenen Kopie weiter.
        var ranked = Valley.Content.Goods.Keys.Where(k => Valley.Content.Crop(k) && Valley.Content.Goods[k].Season.Contains(season)).OrderByDescending(PerDay).ToList();  // ↳ Beste Kulturen der Jahreszeit.
        var any = Valley.Content.Goods.Keys.Where(Valley.Content.Crop).OrderByDescending(PerDay).ToList();  // ↳ Unter Glas zählt jede Kultur.
        for (int part = 0; part < 8 && run.V.F.Day == day; part++)  // ↳ Acht Abschnitte des Tages in fester Reihenfolge.
        {  // ↳ Beginn von Zählschleife
            v = run.V;  // ↳ Nach dem Weiterspielen mit der Kopie gilt der geladene Hof.
            v.Observe();  // ↳ Wie das Spiel nach jedem Bild: Entdeckungen, Warnungen und Hofmeldungen kommen in die Hofpost. Ein geladener Hof beginnt die Beobachtung von selbst neu.
            if (part == save) Checkpoint(run, h, resume);  // ↳ Speichern im gewählten Abschnitt.
            v = run.V;  // ↳ Setzt v auf run.V
            if (v.F.Day != day) break;  // ↳ Verlässt die Schleife, falls der Tag vorbei ist.
            switch (part)  // ↳ Wählt den Fall für part
            {  // ↳ Beginn von Fallunterscheidung für part
                case 0: Troughs(run, h); if (run.V.F.Day == day) Market(run, h); break;  // ↳ Zuerst die Tränken der Weidetiere, dann die Ware des Vortags verkaufen.
                case 1:  // ↳ Beete anlegen und pflegen.
                {  // ↳ Beginn von Fallunterscheidung
                    int limit = 4 + 3 * v.S.Land.Count(p => p.Owner == 0);  // ↳ Mehr Land, mehr Beete.
                    if (v.F.Tiles.Count(t => v.By(t.Id)?.Kind == "bed") < Math.Min(limit, 18) && v.F.Money >= 25 + 8 * v.F.Tiles.Count) Dig(run, h);  // ↳ Neues Beet mit Rücklage.
                    int turn = 0;  // ↳ Initialisiert turn mit 0
                    foreach (var bed in Mine(v, "bed").ToArray()) if (!Tend(run, h, bed, ranked, turn++)) break;  // ↳ Pflegt jedes eigene Beet.
                    break;  // ↳ Verlässt den aktuellen Fall
                }  // ↳ Ende von Fallunterscheidung
                case 2:  // ↳ Gewächshäuser pflegen.
                {  // ↳ Beginn von Fallunterscheidung
                    int turn = 0;  // ↳ Initialisiert turn mit 0
                    foreach (var glass in Mine(v, "glass").ToArray()) if (!Tend(run, h, glass, any, turn++)) break;  // ↳ Freie Kulturwahl unter Glas.
                    break;  // ↳ Verlässt den aktuellen Fall
                }  // ↳ Ende von Fallunterscheidung
                case 3: Visit(run, h); if (run.V.F.Day == day) Young(run, h); break;  // ↳ Stall, Küche, Teich und Bäume, danach Weidetiere, Umland, Handelssaat, Wiese, Dorf und Dorfanfragen.
                case 4: Kitchen(run, h); break;  // ↳ Ein Ansatz am Herd.
                case 5: Staffing(run, h); break;  // ↳ Personal einstellen und Schichten buchen.
                case 6: Expand(run, h); break;  // ↳ Ausbau mit Rücklage.
                default:  // ↳ Zufallsgriffe der Logikprüfung auf dem gewachsenen Hof.
                    for (int i = 0; i < extras && run.V.F.Day == day; i++)  // ↳ Wiederholt den Schritt, solange i < extras
                    {  // ↳ Beginn von Zählschleife
                        int roll = run.R.Next(10);  // ↳ Initialisiert roll mit run.R.Next(10)
                        if (roll < 5) Act(run);  // ↳ Allgemeiner Zufallsgriff.
                        else if (roll < 7) Systems(run, run.R.Next(15));  // ↳ Fachmarkt, Personal, Kredit.
                        else if (roll < 8) More(run, run.R.Next(16));  // ↳ Ausstattung, Küche, Kreuzung, Schau.
                        else if (roll < 9) Paperwork(run);  // ↳ Verträge, Regeln, Versicherung.
                        else Crewing(run);  // ↳ Aufträge an das Personal im Dienst.
                        h.Extras++;  // ↳ Erhöht h.Extras um eins
                        Integrity(run);  // ↳ Nach jedem Zufallsgriff die volle Prüfung.
                        Twice(run);  // ↳ Niemand macht dieselbe Arbeit doppelt.
                        Books(run);  // ↳ Ruft Books mit run auf
                    }  // ↳ Ende von Zählschleife
                    break;  // ↳ Verlässt den aktuellen Fall
            }  // ↳ Ende von Fallunterscheidung für part
            v = run.V;  // ↳ Setzt v auf run.V
            Integrity(run);  // ↳ Ware, Personal, Verträge und Regeln nach jedem Abschnitt.
            Twice(run);  // ↳ Ruft Twice mit run auf
        }  // ↳ Ende von Zählschleife
        v = run.V;  // ↳ Setzt v auf run.V
        if (v.F.Day == day) Saveable(run, h);  // ↳ Nach den Zufallsgriffen speichern, solange ihre Aufträge noch laufen.
        if (v.F.Day == day)  // ↳ Tag noch offen: Arbeit beenden und schlafen gehen.
        {  // ↳ Beginn von Bedingung v.F.Day == day
            run.Last = "Feierabend";  // ↳ Setzt run.Last auf "Feierabend"
            for (int i = 0; i < 24000 && (v.Busy || v.Player.Next != null || v.Helper.Next != null) && v.F.Day == day; i++) v.Advance(.25);  // ↳ Lässt laufende Arbeiten fertig werden.
            if (v.F.Day == day && v.Established) Quiet(run);  // ↳ Die Auskunft am Abend ändert nichts.
            if (v.F.Day == day)  // ↳ Führt den Zweig aus, wenn v.F.Day == day
            {  // ↳ Beginn von Bedingung v.F.Day == day
                run.Last = "Tagesabschluss";  // ↳ Setzt run.Last auf "Tagesabschluss"
                Result closed;  // ↳ Legt closed vom Typ Result an
                try { closed = v.Finish(); }  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
                catch (Exception e) when (e is not OutOfMemoryException) { run.Note("P0 Absturz", $"Tagesabschluss: {e.GetType().Name} {e.Message}"); Recover(run); return; }  // ↳ Behandelt Exception
                if (!closed.Ok)  // ↳ Ein abgelehnter Abschluss nach erledigter Arbeit ist eine Sackgasse, wenn auch Abbrechen nicht hilft.
                {  // ↳ Beginn von Bedingung !closed.Ok
                    v.Cancel(false);  // ↳ Ruft v.Cancel mit false auf
                    for (int i = 0; i < 2000 && (v.Busy || v.Player.Next != null) && v.F.Day == day; i++) v.Advance(.25);  // ↳ Wartet den Rückweg ab.
                    if (v.F.Day == day && !v.Finish().Ok) { h.Stalled++; run.Note("P1 Tagesabschluss gesperrt", closed.Message); }  // ↳ Ruft run.Note auf
                }  // ↳ Ende von Bedingung !closed.Ok
            }  // ↳ Ende von Bedingung v.F.Day == day
            for (int i = 0; i < 48000 && v.F.Day == day; i++) v.Advance(.25);  // ↳ Ohne Abschluss endet der Tag um Mitternacht.
            if (v.F.Day == day) run.Note("P0 Tag endet nicht", $"Tag {day} um {v.F.Minutes:0} min");  // ↳ Ruft run.Note auf
        }  // ↳ Ende von Bedingung v.F.Day == day
        Books(run);  // ↳ Kassenprüfung jedes abgeschlossenen Tages.
        Integrity(run);  // ↳ Ruft Integrity mit run auf
        h.Low = Math.Min(h.Low, v.F.Money);  // ↳ Setzt h.Low auf den kleineren Wert aus (h.Low, v.F.Money)
        // Sackgasse: nichts wächst, nichts liegt im Lager, keine Saat und kein Geld für die billigste Saat der Jahreszeit.
        int cheapest = ranked.Count == 0 ? 0 : (int)Math.Ceiling(ranked.Min(k => v.Game.Cost(k)));  // ↳ Initialisiert cheapest
        if (v.F.Tiles.All(t => t.Crop == "") && v.Stock == 0 && v.F.Seeds.Values.All(n => n == 0) && v.F.Money < cheapest && !v.FarmClosed)  // ↳ Prüft die Sackgasse
            run.Note("P2 Sackgasse ohne Saat, Ware und Geld", $"Kasse {v.F.Money} €, billigste Saat {cheapest} €");  // ↳ Ruft run.Note auf
    }  // ↳ Ende von PlayDay

    // Speicherprobe nach den Zufallsgriffen. Die Griffe hängen oft Aufträge an laufende Besuche und Gänge, das Spiel
    // speichert aber jederzeit. Befund vom 22.12.: Während eines Streifzugs ins Umland nahm die Hofperson weitere
    // Aufträge an, danach war der Stand nicht speicherbar. Die Probe zieht keine Zufallszahl, der Hof verläuft gleich.
    static void Saveable(Trial run, Holding h)  // ↳ Dieselbe Prüfung wie beim Speichern im Spiel.
    {  // ↳ Beginn von Saveable
        h.Probes++;  // ↳ Zählt die Probe auch bei einem Befund.
        try { ValleyStore.Encode(run.V); }  // ↳ Prüft den ganzen Stand wie beim Speichern, ohne ihn zu laden.
        catch (InvalidDataException e) { run.Note("P0 Spielstand nach Zufallsgriffen nicht speicherbar", (e.InnerException ?? e).Message); }  // ↳ Nennt die verletzte Regel wie Checkpoint.
    }  // ↳ Ende von Saveable

    // Weltmarkt-Modul (BP-066.12) auf KI-Höfen: einschalten und je Spieljahr eine neue Lesung übernehmen, wie sie der
    // Client abruft. Die Werte sind erfunden, aber gültig und folgen festen Formeln. Jedes vierte Jahr liegen Gemüse
    // und Fisch an der Grenze von ±48 %, damit die Grundstimmung auch ihre Kappung bei ±5 % erreicht.
    static void WorldYear(Trial run, Holding h, int n)  // ↳ n zählt die Lesungen eines Hofs ab null.
    {  // ↳ Beginn von WorldYear
        var v = run.V;  // ↳ Laufender Hof.
        if (!v.WorldOn && v.SetWorldMarket(true) is { Ok: false } off) { run.Note("P2 Weltmarkt nicht einschaltbar", off.Message); return; }  // ↳ Schalter wie im Fenster „Börse im Tal“.
        bool edge = n % 4 == 3;  // ↳ Jedes vierte Jahr eine Lesung an der Grenze.
        var rates = new Dictionary<string, int> { ["gemuese"] = edge ? 480 : n * 53 % 121 - 40, ["obst"] = n * 29 % 101 - 30, ["milch"] = n * 17 % 61 - 10, ["fisch"] = edge ? -480 : -(n * 11 % 51) };  // ↳ Promille zum Vorjahr je Gruppe.
        var reading = new WorldReading(WorldReading.Eurostat, $"{2025 + n}-{n * 5 % 12 + 1:00}", n * 37 % 81 - 20, rates);  // ↳ Jedes Jahr ein anderer Monat.
        if (v.LinkWorld(reading) is { Ok: false } refused) run.Note("P2 Weltmarktlesung abgelehnt", refused.Message);  // ↳ Eine gültige neue Lesung muss gelten.
        else h.Readings++;  // ↳ Zählt die übernommenen Lesungen.
    }  // ↳ Ende von WorldYear

    // Wie ein Hof im Dauerlauf beginnt. Village wie „Neuer Hof“ im Spiel (Valley.NewFarm): Ortsanlage 2 mit Dorfkalender,
    // Festen, Markttag, Wanderhändler und der Börse der Nachbarhöfe. Guided ebenso, dazu entscheiden die KI-Module
    // Wirtschaft, Welt und Dorfleben selbst, und das Weltmarkt-Modul ist an. Older auf dem älteren Dorfplan ohne
    // Dorfleben (Valley.Create), wie Höfe aus frühen Versionen und das Zufallsspiel der Logikprüfung.
    enum Origin { Village, Guided, Older }  // ↳ Neuer Hof, neuer Hof mit KI, älterer Dorfplan.
    static string Describe(Origin origin) => origin switch  // ↳ Bezeichnung für Jahres- und Ergebniszeilen.
    {  // ↳ Beginn von Describe
        Origin.Village => "neuer Hof mit Dorfleben",  // ↳ Wie im Spiel.
        Origin.Guided => "neuer Hof mit Dorfleben, KI entscheidet selbst, Weltmarkt-Modul an",  // ↳ Wirtschaft, Welt und Dorfleben eigenständig, Börse mit Weltmarkt.
        _ => "älterer Dorfplan ohne Dorfleben",  // ↳ Wie Höfe aus frühen Versionen.
    };  // ↳ Ende von Describe

    // Der Dauerlauf über mehrere Spieljahre. extras: Zufallsgriffe je Tag, origin: Anlage des Hofs.
    static (List<string> Notes, string Summary, List<string> Years, Holding Farm, Trial Run) Years(int years, uint seed, int extras = 4, Origin origin = Origin.Village)  // ↳ Liefert Befunde, Zusammenfassung, Jahreszeilen, Zähler und den letzten Hof.
    {  // ↳ Beginn von Years
        var run = new Trial(seed, 0) { Day = 1 };  // ↳ Initialisiert run mit ein neues Objekt vom Typ Trial
        if (origin != Origin.Older) run.V = Valley.NewFarm(seed);  // ↳ Neuer Hof wie im Spiel mit Dorfleben und Börse, sonst bleibt der ältere Dorfplan.
        run.V.BeginStory();  // ↳ Die Talgeschichte läuft wie in jedem Spiel von Anfang an mit, samt Anliegen aus dem Dorf.
        if (origin == Origin.Guided)  // ↳ Die KI-Module entscheiden selbst und dürfen anordnen.
            foreach (string module in new[] { "economy", "world", "dynamics" })  // ↳ Wirtschaft, Welt und Dorfleben.
                if (run.V.ConfigureMind(module, new(Assistance.Autonomous)) is { Ok: false } refused)  // ↳ Dieselbe Einstellung wie im KI-Fenster.
                    throw new InvalidOperationException($"Dauerlauf · KI-Modul {module} nicht einstellbar: {refused.Message}");  // ↳ Ohne KI wäre der Lauf kein Beleg.
        run.V.BeginObserving();  // ↳ Die Hofpost beobachtet den Hof ab dem ersten Tag, wie es das Spiel beim Laden tut.
        run.Opening = run.V.F.Money;  // ↳ Echtes Startgeld.
        var h = new Holding { Young = new Youth(seed) };  // ↳ Zähler des Hofs mit eigener Zufallsfolge der jüngeren Systeme.
        if (run.V.SetMasterRule((MasterRule)h.Young.R.Next(3)) is { Ok: false } master) throw new InvalidOperationException("Dauerlauf · Frist des Meisterbriefs nicht wählbar: " + master.Message);  // ↳ Jede Frist kommt vor, gewählt vor der ersten Prüfung wie auf der Seite Meisterbrief.
        if (origin == Origin.Guided) WorldYear(run, h, 0);  // ↳ KI-Höfe beginnen mit eingeschaltetem Weltmarkt und erster Lesung.
        lastGood = null;  // ↳ Jeder Hof beginnt ohne Sicherung.
        var timer = Stopwatch.StartNew();  // ↳ Initialisiert timer
        int year = run.V.F.Year;  // ↳ Initialisiert year mit run.V.F.Year
        while (run.V.F.Year <= years)  // ↳ Spielt bis zum Ende des letzten Jahres.
        {  // ↳ Beginn von while-Schleife
            int before = run.V.F.Day, back = rewinds;  // ↳ Tag und Zahl der Neubeginne vor dem Spieltag.
            PlayDay(run, h, extras);  // ↳ Ruft PlayDay auf
            if (run.V.F.Day <= before && rewinds == back) { run.Note("P0 Kalender steht", $"Tag {before}"); break; }  // ↳ Ohne Fortschritt endet der Lauf, ein Rücksprung nach einem Absturz zählt nicht als Stillstand.
            if (run.V.F.Year != year)  // ↳ Ein Spieljahr ist abgeschlossen.
            {  // ↳ Beginn von Bedingung run.V.F.Year != year
                var v = run.V;  // ↳ Initialisiert v mit run.V
                var fame = v.Standing();  // ↳ Tatsächliche Hofwertung.
                h.Years.Add($"Jahr {year} · Hof {seed} · Kasse {v.F.Money} € (Tiefstand {h.Low} €) · {v.S.Land.Count(p => p.Owner == 0)} Parzellen · {v.F.Tiles.Count} Beete und Häuser · " +  // ↳ Jahreszeile mit Kennzahlen.
                    $"{v.S.Sites.Count(s => s.Owner == 0 && !s.Grows)} Anlagen · {v.Crew.Count()} Angestellte · {h.Harvests} Ernten · {h.Sold} verkauft · {h.Cooked} Ansätze · {h.Visits} Anlagengriffe · " +  // ↳ Fortsetzung der Jahreszeile.
                    $"Rang {fame.Rank} · Kapitel {v.StoryOpened} · Hofpost {v.Notices.Count} · Steuer {v.Taxes?.Paid ?? 0} € · Kredit offen {v.Bank.Loan?.Balance ?? 0} € · Völker {v.S.Apiary?.Hives.Count(c => !c.Empty) ?? 0} · Honig {v.S.Apiary?.Jars ?? 0} Gläser · {h.Young.Line(v)} · {run.Saves} Speicherstände, {h.Reloads} mit Kopie weiter · Spielstand {h.Bytes / 1024} KiB · {timer.Elapsed.TotalSeconds:0} s · {run.Findings.Count} Befunde");  // ↳ Fortsetzung der Jahreszeile.
                year = v.F.Year;  // ↳ Setzt year auf v.F.Year
                if (v.WorldOn) WorldYear(run, h, year - 1);  // ↳ Neues Spieljahr, neue Lesung; der Schalter steht im Spielstand.
            }  // ↳ Ende von Bedingung run.V.F.Year != year
        }  // ↳ Ende von while-Schleife
        Persist(run, true);  // ↳ Letzter Speicherstand mit Weiterspielen beider Kopien.
        var notes = run.Findings.ToList();  // ↳ Initialisiert notes
        if (h.Harvests == 0 || h.Sold == 0) notes.Add($"P2 Dauerlauf · Hof {seed} ohne Ernte oder Verkauf");  // ↳ Ohne Betrieb ist der Lauf wertlos.
        string summary = $"Dauerlauf · Hof {seed} · {years} Spieljahre · {run.Done} Aufträge ausgeführt · {run.Refused} abgelehnt · {h.Extras} Zufallsgriffe · {h.Harvests} Ernten · {h.Sown} Aussaaten · {h.Sold} Stück verkauft · " +  // ↳ Zusammenfassung des Hofs.
            $"{h.Cooked} Ansätze in der Küche · {h.Visits} Griffe an Stall, Küche, Teich, Bäumen und Bienenstand · {h.Built} Bauten · {h.Parcels} Parzellen · {h.Hired} Einstellungen · {h.Shifts} Schichten · {h.Deals} Verträge · {h.Loans} Kredite · {h.Returns} Steuererklärungen · Talgeschichte bis Kapitel {run.V.StoryOpened} · {h.Young.Line(run.V)} · {h.Young.MidForay} Stände im Streifzug, {h.Young.MidHerd} bei den Weidetieren · " +  // ↳ Fortsetzung der Zusammenfassung.
            $"{run.Saves} Speicherstände, {h.Reloads} mit der geladenen Kopie weiter, {h.Probes} Speicherproben nach den Zufallsgriffen" + (h.Readings > 0 ? $" · {h.Readings} Weltmarktlesungen" : "") + $" · {run.Days} Tagesabschlüsse ohne Geld ohne Buchung · längster Auftrag {h.LongestWait} Spielminuten · Tiefstand {h.Low} € · {timer.Elapsed.TotalSeconds:0} s";  // ↳ Fortsetzung der Zusammenfassung.
        return (notes, summary, h.Years, h, run);  // ↳ Liefert Befunde, Zusammenfassung, Jahreszeilen, Zähler und den letzten Hof.
    }  // ↳ Ende von Years

    // Kommandozeile: --dauerlauf [Jahre] [Startwert] [Höfe] [Zufallsgriffe je Tag]
    public static void Seasons(int years, uint first, int farms, int extras)  // ↳ Definiert die Aktion Seasons
    {  // ↳ Beginn von Seasons
        int findings = 0;  // ↳ Initialisiert findings mit 0
        for (int g = 0; g < farms; g++)  // ↳ Wiederholt den Schritt, solange g < farms
        {  // ↳ Beginn von Zählschleife
            uint seed = first + (uint)g * 7919;  // ↳ Dieselbe Folge von Startwerten wie im Zufallsspiel.
            var origin = (Origin)(g % 3);  // ↳ Reihum neuer Hof, neuer Hof mit KI und älterer Dorfplan, ein einzelner Hof beginnt wie im Spiel.
            var (notes, summary, lines, _, _) = Years(years, seed, extras, origin);  // ↳ Spielt einen Hof über alle Jahre.
            Console.WriteLine($"HOF {seed} · {Describe(origin)}");  // ↳ Nennt vor den Jahreszeilen, wie der Hof begann.
            foreach (var line in lines) Console.WriteLine("JAHR " + line);  // ↳ Verarbeitet jedes line aus lines
            foreach (var n in notes) Console.WriteLine("BEFUND " + n);  // ↳ Verarbeitet jedes n aus notes
            Console.WriteLine(summary);  // ↳ Gibt summary aus
            findings += notes.Count(n => !n.StartsWith("P3"));  // ↳ Ergänzt findings
        }  // ↳ Ende von Zählschleife
        Console.WriteLine($"Dauerlauf · {farms} Höfe · {years} Spieljahre · {findings} Befunde P0 bis P2");  // ↳ Gibt die Gesamtzeile aus
    }  // ↳ Ende von Seasons

    // Kurzform im vollständigen Kernlauf: ein Hof über ein ganzes Spieljahr mit festem Startwert.
    internal static void Yearly()  // ↳ Bricht bei Befunden P0 bis P2 ab und meldet sonst die Kennzahlen.
    {  // ↳ Beginn von Yearly
        var (notes, summary, _, h, run) = Years(1, 1, 4);  // ↳ Neuer Hof wie im Spiel; Startwert 1 stellt schon im ersten Jahr eine Aushilfe ein; vier Zufallsgriffe je Tag wie im Langlauf.
        var serious = notes.Where(n => !n.StartsWith("P3")).ToList();  // ↳ P3 wird nur gezählt.
        if (serious.Count > 0) throw new InvalidOperationException("Dauerlauf · " + string.Join(" | ", serious) + " · " + summary);  // ↳ Nennt jeden Befund mit dem Stand des Hofs.
        Console.WriteLine($"OK DAUERLAUF · ein wachsender Hof über ein Spieljahr mit {run.Days} Tagesabschlüssen · Talgeschichte bis Kapitel {run.V.StoryOpened} und Hofpost nach jedem Tagesabschnitt · {h.Harvests} Ernten · {h.Sold} Stück verkauft · {h.Cooked} Ansätze in der Küche · Bienenstand mit {run.V.S.Apiary?.Hives.Count(c => !c.Empty) ?? 0} Volk und {run.V.S.Apiary?.Jars ?? 0} Gläsern Honig · {h.Young.Line(run.V)} · " +  // ↳ Meldet den Umfang des Jahres, auch Weidetiere, Umland, Handelssaat, Wiese, Dorf und Dorfanfragen.
            $"{h.Built} Bauten · {h.Parcels} Parzellen gekauft · {h.Hired}-mal Personal eingestellt · {h.Shifts} Schichten · {h.Extras} Zufallsgriffe · {run.Saves} Speicherstände, {h.Reloads} mit der geladenen Kopie weiter, {h.Probes} Speicherproben nach den Zufallsgriffen · Kasse an jedem Abend gegen die Buchungen geprüft · ohne Befund P0 bis P2");  // ↳ Fortsetzung der Meldung.
    }  // ↳ Ende von Yearly

    // Befund aus dem Dauerlauf (Hof 900, zehntes Jahr): Erfahrung zählte über „erfahren“ hinaus ohne Grenze weiter.
    // Ab 1.001 Punkten in einem Fach lehnte das Speichern den Hof ab. Eine Aushilfe mit Gartenpflege auf Stufe 3
    // erreichte das nach rund anderthalb Spieljahren (BP-025.03).
    internal static void Veteran()  // ↳ Eine erfahrene Kraft arbeitet an der Erfahrungsgrenze, der Hof bleibt speicherbar.
    {  // ↳ Beginn von Veteran
        void Must(Result r) { if (!r.Ok) throw new InvalidOperationException("Erfahrungsgrenze · " + r.Message); }  // ↳ Jeder Schritt muss gelingen.
        void Until(Valley v, Func<bool> done, string what) { for (int i = 0; i < 40000 && !done(); i++) v.Advance(.25); if (!done()) throw new InvalidOperationException("Erfahrungsgrenze · " + what); }  // ↳ Spielt in Viertelsekunden bis zur Bedingung.
        var v = Valley.Create(263);  // ↳ Derselbe Prüfhof wie die Personalproben.
        v.F.Seeds["radish"] = 40;  // ↳ Saat für sechs Beete.
        for (int i = 0; i < 6; i++) Must(v.Order("hoe", new(2 * i, 0)));  // ↳ Sechs Beete in einer Reihe anlegen.
        Until(v, () => !v.Busy && v.Player.Next == null, "Beete angelegt");  // ↳ Wartet, bis die Hofperson fertig ist.
        foreach (var b in v.F.Tiles) Must(v.Order("sow", v.By(b.Id)!.At, "radish"));  // ↳ Jedes Beet besäen.
        Until(v, () => !v.Busy && v.Player.Next == null, "Beete besät");  // ↳ Wartet auf das Ende der Aussaat.
        foreach (var t in v.F.Tiles) { t.Soil.Moisture = 10; t.Weed = true; }  // ↳ Trockene, verunkrautete Beete geben Gieß- und Jätarbeit.
        v.F.Money = 100;  // ↳ Genug für eine Schicht.
        Must(v.Engage("tomke", Contract.Aushilfe));  // ↳ Tomke bringt Gartenpflege auf Stufe 3 mit.
        var tomke = v.Employee("tomke")!;  // ↳ Die neue Aushilfe.
        if (Valley.Level(tomke, "care") < 3 || Valley.PracticeGoal(Valley.Level(tomke, "care")) != 0) throw new InvalidOperationException("Erfahrungsgrenze · Tomke ist nicht erfahren in Gartenpflege");  // ↳ Über Stufe 3 führt Übung zu keiner weiteren Stufe.
        int start = Valley.PracticeCeiling - 2;  // ↳ Zwei Arbeiten vor der Grenze, wie im Dauerlauf nach vielen Schichten.
        tomke.Practice["care"] = start;  // ↳ Ein Stand, den das Spiel durch Arbeit erreicht.
        Must(v.BookShift("tomke", v.F.Day, 300, 240));  // ↳ Eine Schicht von vier Stunden.
        int booked = tomke.Booked!.Start;  // ↳ Beginn der Schicht.
        Until(v, () => tomke.OnDuty, "Schichtbeginn");  // ↳ Die Schicht beginnt.
        Until(v, () => v.F.Minutes >= booked + 245, "Schichtende");  // ↳ Die Schicht ist vorbei.
        tomke = v.Employee("tomke")!;  // ↳ Dieselbe Person nach der Schicht.
        int tasks = v.StaffTotals.Tasks;  // ↳ Erledigte Arbeiten des Personals.
        if (tasks < 3 || tomke.Practice["care"] != Valley.PracticeCeiling) throw new InvalidOperationException($"Erfahrungsgrenze · {tasks} Arbeiten, Erfahrung {tomke.Practice["care"]}");  // ↳ Mehr Arbeit als Abstand zur Grenze, die Erfahrung steht genau an der Grenze.
        byte[] saved;  // ↳ Der gespeicherte Hof.
        try { saved = ValleyStore.Encode(v); }  // ↳ Speichern wie im Spiel.
        catch (InvalidDataException e) { throw new InvalidOperationException("Erfahrungsgrenze · Spielstand nicht speicherbar · " + (e.InnerException ?? e).Message); }  // ↳ Vorher lehnte die Personalprüfung hier ab.
        var back = ValleyStore.Decode(saved);  // ↳ Laden.
        if (!ValleyStore.Encode(back).SequenceEqual(saved) || back.Employee("tomke")!.Practice["care"] != Valley.PracticeCeiling) throw new InvalidOperationException("Erfahrungsgrenze · Laden verändert den Hof");  // ↳ Der geladene Hof ist derselbe.
        Console.WriteLine($"OK ERFAHRUNGSGRENZE · Tomke mit Gartenpflege auf Stufe 3 und {start} Erfahrung arbeitet eine Schicht mit {tasks} Arbeiten · Erfahrung bleibt bei {Valley.PracticeCeiling} · Spielstand speicherbar und beim Laden unverändert");  // ↳ Meldet die Probe.
    }  // ↳ Ende von Veteran

    // Ernte mitten am Tag neben einem Nachbarbeet. Das Ortsklima des Nachbarn rechnet sofort ohne die abgeernteten
    // Sonnenblumen, und ein gespeicherter und geladener Hof rechnet über die Nacht genauso weiter wie der laufende (BP-046.01).
    internal static void Shade()  // ↳ Definiert Shade ohne Rückgabewert
    {  // ↳ Beginn von Shade
        void Must(Result r) { if (!r.Ok) throw new InvalidOperationException("Ortsklima · " + r.Message); }  // ↳ Jeder Schritt muss angenommen werden.
        void Until(Valley v, Func<bool> done, string what) { for (int i = 0; i < 40000 && !done(); i++) v.Advance(.25); if (!done()) throw new InvalidOperationException("Ortsklima · " + what); }  // ↳ Spielt in Viertelminuten weiter, bis der Zustand erreicht ist.
        bool Idle(Valley v) => !v.Busy && v.Player.Next == null;  // ↳ Hofperson ohne laufenden Auftrag.
        var v = Valley.Create(61);  // ↳ Derselbe Hof wie die Standortprobe der Botanik.
        v.F.Money = 300;  // ↳ Genug Geld für Saatgut.
        Cell tall = new(0, 0), side = new(2, 0);  // ↳ Sonnenblumen und das östlich anschließende Nachbarbeet.
        Must(v.Order("hoe", tall)); Must(v.Order("hoe", side));  // ↳ Zwei Beete nebeneinander anlegen.
        Until(v, () => Idle(v), "Beete angelegt");  // ↳ Wartet, bis beide Beete fertig sind.
        foreach (var (at, key) in new[] { (tall, "sunflower"), (side, "spinach") })  // ↳ Sonnenblumen werden 1,82 m hoch, Spinat bleibt niedrig.
        {  // ↳ Beginn von Schleife über die Aussaat
            Must(v.Buy(key, Planting.For(Valley.Content.Goods[key], 0).Portions));  // ↳ Saatgut für eine reguläre Belegung kaufen.
            Must(v.Order("sow", at, key));  // ↳ Aussaat als normaler Auftrag.
        }  // ↳ Ende von Schleife über die Aussaat
        Until(v, () => Idle(v), "Beete besät");  // ↳ Wartet, bis beide Beete besät sind.
        var flowers = v.F.Find(v.At(tall)!.Id)!;  // ↳ Beet mit Sonnenblumen.
        var neighbour = v.At(side)!;  // ↳ Standort des Nachbarbeets.
        flowers.Age = flowers.Definition.Days;  // ↳ Die Sonnenblumen sind erntereif und stehen in voller Höhe.
        Must(v.Finish());  // ↳ Neuer Tag. Das Gitter des Ortsklimas entsteht mit der vollen Höhe neu.
        if (!flowers.Ready || flowers.Crop != "sunflower") throw new InvalidOperationException("Ortsklima · Sonnenblumen nicht erntereif");  // ↳ Die Nacht lässt die reife Kultur stehen.
        var before = v.ClimateAt(neighbour);  // ↳ Ortsklima mit stehenden Sonnenblumen. Das Gitter bleibt danach gespeichert.
        Must(v.Order("harvest", tall));  // ↳ Ernte als normaler Auftrag am selben Tag.
        Until(v, () => Idle(v), "Sonnenblumen geerntet");  // ↳ Wartet, bis die Ernte fertig ist.
        if (flowers.Crop != "") throw new InvalidOperationException("Ortsklima · Sonnenblumenbeet nach der Ernte nicht frei");  // ↳ Einmalige Kultur, das Beet ist danach leer.
        var after = v.ClimateAt(neighbour);  // ↳ Ortsklima im laufenden Hof nach der Ernte.
        var copy = ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Speichern und Laden.
        var loaded = copy.ClimateAt(copy.By(neighbour.Id)!);  // ↳ Ortsklima im geladenen Hof.
        if (after != loaded) throw new InvalidOperationException($"Ortsklima · laufender Hof {after.SunHours:0.00} h Sonne bei {after.Temperature:0.00} °C, geladener {loaded.SunHours:0.00} h bei {loaded.Temperature:0.00} °C");  // ↳ Ohne neues Gitter rechnet der laufende Hof noch mit dem Schatten der Sonnenblumen.
        if (loaded.SunHours <= before.SunHours) throw new InvalidOperationException("Ortsklima · die Ernte ändert den Schatten am Nachbarbeet nicht");  // ↳ Die Probe muss den Schatten wirklich sehen.
        int day = v.F.Day;  // ↳ Tag der Ernte.
        for (int i = 0; i < 8000 && v.F.Day == day; i++) { v.Advance(.25); copy.Advance(.25); }  // ↳ Beide Höfe laufen gleich weit über Mitternacht.
        if (v.F.Day == day || copy.F.Day != v.F.Day) throw new InvalidOperationException("Ortsklima · Tageswechsel fehlt");  // ↳ Beide Höfe müssen den nächsten Morgen erreichen.
        if (Raw(v) != Raw(copy)) throw new InvalidOperationException("Ortsklima · Spielverlauf nach Laden abweichend · " + Diff(Raw(copy), Raw(v)));  // ↳ Nachtwerte wie Sonnenstunden je Beet, Kältestunden und Teichwärme sind gleich.
        Console.WriteLine($"OK ORTSKLIMA NACH ERNTE · Nachbarbeet bekommt nach der Sonnenblumenernte {loaded.SunHours:0.0} statt {before.SunHours:0.0} Sonnenstunden, sofort und nach dem Laden gleich · gespeicherter und laufender Hof rechnen bis zum nächsten Morgen gleich");  // ↳ Erfolgsmeldung mit den gemessenen Sonnenstunden.
    }  // ↳ Ende von Shade
}  // ↳ Ende von LogicAudit
