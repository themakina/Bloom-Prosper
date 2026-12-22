using System.Text.Json;  // ↳ Importiert System.Text.Json
using System.Text.Json.Nodes;  // ↳ Importiert System.Text.Json.Nodes
using Bloom;  // ↳ Importiert Bloom

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Cross-system logic audit. Random but legal play through the ordinary commands of the core.
// No second simulation: every step is the game itself, every save passes SnapshotRules.Validate,
// and the checks here only compare the game with itself (refusals, previews, books, reloads, frame sizes).
static partial class LogicAudit  // ↳ Definiert die Klasse LogicAudit, der Dauerlauf steht in LogicYears.cs
{  // ↳ Beginn von LogicAudit
    sealed class Trial(uint seed, int steps)  // ↳ Definiert die Klasse Trial
    {  // ↳ Beginn von Trial
        public Valley V = Valley.Create(seed);  // ↳ Initialisiert V mit Valley.Create(seed)
        public readonly Random R = new((int)seed);  // ↳ Initialisiert R mit eine neue Instanz mit ((int)seed)
        public readonly List<string> Findings = [];  // ↳ Initialisiert Findings mit []
        public readonly Dictionary<string, (int Ok, int No)> Cover = [];  // ↳ Initialisiert Cover mit []
        public readonly Dictionary<string, string> Why = [];  // ↳ Initialisiert Why mit []
        public decimal Opening;  // ↳ Legt Opening vom Typ decimal an
        public int Day;  // ↳ Legt Day vom Typ int an
        public int Refused, Done, Saves, Days;  // ↳ Legt Refused, Done, Saves, Days vom Typ int an
        public readonly uint Seed = seed;  // ↳ Initialisiert Seed mit seed
        public readonly int Steps = steps;  // ↳ Initialisiert Steps mit steps
        public int Variant;  // ↳ Legt Variant vom Typ int an
        public string Last = "";  // ↳ Initialisiert Last mit ""
        // Own tally of the integrity rules (BP-115.03), independent of the bounded histories of the game.
        public readonly Dictionary<(int Signed,int First),((string,string,int,int,decimal,decimal,decimal,DealCycle,DealRate?,bool) Terms,int Settled,int Last)> Deals=[];  // ↳ Verschiedene Verträge desselben Tages bleiben auch nach Wechsel der Reihenfolge getrennt.
        public readonly HashSet<(int, int, string, string, int, string?, decimal)> RuleSeen = [];  // ↳ Initialisiert RuleSeen mit []
        public readonly Dictionary<(int Day, string Rule), (int Count, decimal Spent)> RuleDay = [];  // ↳ Initialisiert RuleDay mit []
        public readonly Dictionary<(int Day, string Rule), (int Daily, int Budget)> RuleLimit = [];  // ↳ Initialisiert RuleLimit mit []
        public Dictionary<string, (int Daily, int Budget)> RuleLast = [];  // ↳ Initialisiert RuleLast mit []
        public readonly HashSet<CoverClaim> ClaimSeen = [];  // ↳ Initialisiert ClaimSeen mit []

        public void Note(string kind, string detail)  // ↳ Definiert die Aktion Note
        {  // ↳ Beginn von Note
            string line = $"{kind} · Seed {Seed} · Tag {V.F.Day} {V.F.Minutes:0} min · nach {Last} · {detail}";  // ↳ Initialisiert line mit $"{kind} · Seed {Seed} · Tag {V.F.Day} {V…
            if (Findings.Count < 40 && !Findings.Any(f => f.StartsWith(kind + " ·") && f.EndsWith(detail))) Findings.Add(line);  // ↳ Ergänzt line in Findings, falls Findings.Count < 40 && !Findings.Any(f…
        }  // ↳ Ende von Note
    }  // ↳ Ende von Trial

    sealed class Image { public State World = null!; public Cell[][] Routes = []; }  // ↳ Definiert die Klasse Image
    internal static string Raw(Valley v) =>  // ↳ Raw liefert JsonSerializer.Serialize(new Image { World…
        JsonSerializer.Serialize(new Image { World = v.S, Routes = v.S.People.Select(p => p.Road.ToArray()).ToArray() }, Data.Json);  // ↳ Ruft JsonSerializer.Serialize auf

    // The first differing JSON paths between two serialised states.
    internal static string Diff(string a, string b, int limit = 4, double tolerance = 0)  // ↳ Definiert Diff mit Rückgabetyp string
    {  // ↳ Beginn von Diff
        var found = new List<string>();  // ↳ Initialisiert found mit ein neues Objekt vom Typ List<string>
        void Walk(JsonNode? x, JsonNode? y, string path)  // ↳ Definiert die lokale Funktion Walk
        {  // ↳ Beginn von Walk
            if (found.Count >= limit) return;  // ↳ Beendet den Aufruf, falls found.Count >= limit
            if (x is JsonObject ox && y is JsonObject oy)  // ↳ Führt den Zweig aus, wenn x is JsonObject ox && y is JsonObject oy
            {  // ↳ Beginn von Bedingung x is JsonObject ox && y is…
                foreach (var key in ox.Select(p => p.Key).Union(oy.Select(p => p.Key)))  // ↳ Verarbeitet jedes key aus ox.Select(p => p.Key).Union(oy.Select(p =>…
                    Walk(ox[key], oy[key], path + "." + key);  // ↳ Ruft Walk auf
                return;  // ↳ Beendet den Aufruf
            }  // ↳ Ende von Bedingung x is JsonObject ox && y is…
            if (x is JsonArray ax && y is JsonArray ay)  // ↳ Führt den Zweig aus, wenn x is JsonArray ax && y is JsonArray ay
            {  // ↳ Beginn von Bedingung x is JsonArray ax && y is…
                if (ax.Count != ay.Count) { found.Add($"{path} [{ax.Count}→{ay.Count}]"); return; }  // ↳ Führt den Zweig aus, wenn ax.Count != ay.Count
                for (int i = 0; i < ax.Count; i++) Walk(ax[i], ay[i], $"{path}[{i}]");  // ↳ Wiederholt den Schritt, solange i < ax.Count
                return;  // ↳ Beendet den Aufruf
            }  // ↳ Ende von Bedingung x is JsonArray ax && y is…
            string sx = x?.ToJsonString() ?? "null", sy = y?.ToJsonString() ?? "null";  // ↳ Legt sx, sy vom Typ string an
            if (sx == sy) return;  // ↳ Beendet den Aufruf, falls sx == sy
            if (tolerance > 0 && double.TryParse(sx, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out double dx) &&  // ↳ Beendet den Aufruf, falls tolerance > 0 && double.TryParse(sx,…
                double.TryParse(sy, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out double dy) &&  // ↳ Ruft double.TryParse auf
                Math.Abs(dx - dy) <= tolerance * Math.Max(1, Math.Abs(dx))) return;  // ↳ Verknüpft die Teilausdrücke mit <=
            found.Add($"{path} {Short(sx)}→{Short(sy)}");  // ↳ Ergänzt $"{path} {Short(sx)}→{Short(sy… in found
        }  // ↳ Ende von Walk
        Walk(JsonNode.Parse(a), JsonNode.Parse(b), "");  // ↳ Ruft Walk auf
        return found.Count == 0 ? "gleich" : string.Join("; ", found);  // ↳ Liefert je nach found.Count == 0 entweder "gleich" oder string.Join("; ",…
    }  // ↳ Ende von Diff
    static string Short(string s) => s.Length > 60 ? s[..57] + "…" : s;  // ↳ Short liefert je nach s.Length > 60 entweder s[..57] + "…" oder s

    // Journal lines and the message counter are notes, not state of the farm.
    static string Material(string raw)  // ↳ Definiert Material mit Rückgabetyp string
    {  // ↳ Beginn von Material
        var node = JsonNode.Parse(raw)!;  // ↳ Initialisiert node mit JsonNode.Parse(raw)!
        node["world"]!["journal"] = new JsonArray();  // ↳ Setzt node["world"]!["journal"] auf ein neues Objekt vom Typ JsonArray
        return node.ToJsonString();  // ↳ Liefert node.ToJsonString()
    }  // ↳ Ende von Material

    static Result Try(Trial run, string name, Func<Result> command)  // ↳ Definiert Try mit Rückgabetyp Result
    {  // ↳ Beginn von Try
        string before = Raw(run.V);  // ↳ Initialisiert before mit Raw(run.V)
        run.Last = name;  // ↳ Setzt run.Last auf name
        Result result;  // ↳ Legt result vom Typ Result an
        try { result = command(); }  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        catch (Exception e) when (e is not OutOfMemoryException)  // ↳ Behandelt Exception
        {  // ↳ Beginn von Fehlerbehandlung
            run.Note("P0 Absturz", $"{name}: {e.GetType().Name} {e.Message}");  // ↳ Ruft run.Note auf
            var saved = Store(run, before);  // ↳ Versucht den Zustand vor dem fehlgeschlagenen Befehl zu sichern.
            if (saved is null) throw;  // ↳ Erhält bei fehlender Sicherung den ursprünglichen Fehler samt Aufrufliste.
            run.V = ValleyStore.Decode(saved);  // ↳ Führt die nächste Probe auf dem gesicherten Stand aus.
            return Result.No("Absturz");  // ↳ Liefert Result.No("Absturz")
        }  // ↳ Ende von Fehlerbehandlung
        string family = new string(name.TakeWhile(c => !char.IsDigit(c) && c != '#').ToArray()).Split(" an ")[0].Trim();  // ↳ Initialisiert family mit new string(name.TakeWhile(c => !char…
        var seen = run.Cover.GetValueOrDefault(family);  // ↳ Initialisiert seen mit run.Cover.GetValueOrDefault(family)
        run.Cover[family] = result.Ok ? (seen.Ok + 1, seen.No) : (seen.Ok, seen.No + 1);  // ↳ Setzt run.Cover[family] auf je nach result.Ok entweder (seen.Ok + 1,… oder (seen.Ok, seen.No…
        if (!result.Ok) run.Why[family] = result.Message;  // ↳ Setzt run.Why[family] auf result.Message, falls !result.Ok
        if (result.Ok) run.Done++;  // ↳ Erhöht run.Done um eins, falls result.Ok
        else  // ↳ Führt den Alternativzweig aus
        {  // ↳ Beginn von Alternativzweig
            run.Refused++;  // ↳ Erhöht run.Refused um eins
            string after = Raw(run.V);  // ↳ Initialisiert after mit Raw(run.V)
            if (after != before && Material(after) != Material(before) && Diff(Material(before), Material(after)) != "gleich")  // ↳ Ruft run.Note auf, falls after != before && Material(after) !=…
                run.Note("P1 Ablehnung mit Nebenwirkung", $"{name}: „{result.Message}“ · {Diff(before, after)}");  // ↳ Ruft run.Note auf
        }  // ↳ Ende von Alternativzweig
        return result;  // ↳ Liefert result
    }  // ↳ Ende von Try

    // A saved copy of a known good state, used to continue after a crash.
    static byte[]? Store(Trial run, string raw)  // ↳ Definiert Store mit Rückgabetyp byte[]?
    {  // ↳ Beginn von Store
        try { return ValleyStore.Encode(run.V); } catch { return null; }  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
    }  // ↳ Ende von Store

    static IEnumerable<Cell> OwnCells(Valley v)  // ↳ Definiert OwnCells mit Rückgabetyp IEnumerable<Cell>
    {  // ↳ Beginn von OwnCells
        foreach (var p in v.S.Land.Where(p => p.Owner == 0))  // ↳ Verarbeitet jedes p aus v.S.Land.Where(p => p.Owner == 0)
            for (int z = 0; z < 24; z++)  // ↳ Wiederholt den Schritt, solange z < 24
                for (int x = 0; x < 24; x++)  // ↳ Wiederholt den Schritt, solange x < 24
                    yield return new(24 * p.Key.X - 12 + x, 24 * p.Key.Z - 12 + z);  // ↳ Gibt new(24 * p.Key.X - 12 + x, 24 * p.Key.Z -… als nächsten Wert aus
    }  // ↳ Ende von OwnCells

    static T Pick<T>(Trial run, IReadOnlyList<T> list) => list[run.R.Next(list.Count)];  // ↳ Pick liefert list[run.R.Next(list.Count)]

    static readonly string[] Crops = Valley.Content.Goods.Keys.Where(Valley.Content.Crop).Order().ToArray();  // ↳ Initialisiert Crops mit ein Array aus Valley.Content.Goods.Keys.Where(Valley…

    static void Act(Trial run)  // ↳ Definiert die Aktion Act
    {  // ↳ Beginn von Act
        var v = run.V;  // ↳ Initialisiert v mit run.V
        int roll = run.R.Next(100);  // ↳ Initialisiert roll mit run.R.Next(100)
        var own = v.S.Sites.Where(s => s.Owner == 0).ToArray();  // ↳ Initialisiert own mit ein Array aus v.S.Sites.Where(s => s.Owner == 0)
        if (roll < 34 && own.Length > 0)  // ↳ Führt den Zweig aus, wenn roll < 34 && own.Length > 0
        {  // ↳ Beginn von Bedingung roll < 34 && own.Length > 0
            var site = Pick(run, own);  // ↳ Initialisiert site mit Pick(run, own)
            string seed = Crops.Where(c => v.FreeSeed(c) > 0).DefaultIfEmpty(Pick(run, Crops)).ElementAt(0);  // ↳ Initialisiert seed mit Crops.Where(c => v.FreeSeed(c) > 0)…
            if (run.R.Next(3) == 0) seed = Pick(run, Crops);  // ↳ Setzt seed auf Pick(run, Crops), falls run.R.Next(3) == 0
            int density = run.R.Next(-1, 2);  // ↳ Initialisiert density mit run.R.Next(-1, 2)
            string before = Raw(v);  // ↳ Initialisiert before mit Raw(v)
            var actions = v.ActionsAt(site.Id, seed, density);  // ↳ Initialisiert actions mit v.ActionsAt(site.Id, seed, density)
            if (Raw(v) is var after && after != before)  // ↳ Ruft run.Note auf, falls Raw(v) is var after && after != before
                run.Note("P1 Vorschau verändert Zustand", $"Handgriffe an {site.Kind}: {Diff(before, after)}");  // ↳ Ruft run.Note auf
            if (actions.Count == 0) return;  // ↳ Beendet den Aufruf, falls actions.Count == 0
            var ready = actions.Where(x => x.Ready && (x.Key != "walk" || run.R.Next(6) == 0)).ToArray();  // ↳ Initialisiert ready mit ein Array aus actions.Where(x => x.Ready && (x.Key !=…
            var a = ready.Length > 0 && run.R.Next(5) > 0 ? Pick(run, ready) : Pick(run, actions);  // ↳ Initialisiert a mit je nach ready.Length > 0 && run.R… entweder Pick(run, ready) oder Pick(run, actions…
            var r = Try(run, $"{a.Key} an {site.Kind}#{site.Id}", () => v.Perform(site.Id, a.Key, seed, density));  // ↳ Initialisiert r mit Try(run, $"{a.Key} an {site.Kind}#{site…
            if (a.Ready != r.Ok && a.Key != "walk")  // ↳ Ruft run.Note auf, falls a.Ready != r.Ok && a.Key != "walk"
                run.Note("P2 Vorschau und Ausführung weichen ab", $"{a.Key} an {site.Kind}: Vorschau {(a.Ready ? "bereit" : "gesperrt: " + a.Reason)}, Ausführung {(r.Ok ? "angenommen" : "abgelehnt: " + r.Message)}");  // ↳ Ruft run.Note auf
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung roll < 34 && own.Length > 0
        if (roll < 44)  // ↳ Führt den Zweig aus, wenn roll < 44
        {  // ↳ Beginn von Bedingung roll < 44
            var home = v.Home.Door;  // ↳ Initialisiert home mit v.Home.Door
            var c = run.R.Next(3) == 0 ? Pick(run, OwnCells(v).ToArray()) : home.Offset(run.R.Next(-10, 11), run.R.Next(-10, 11));  // ↳ Initialisiert c mit je nach run.R.Next(3) == 0 entweder Pick(run,… oder home.Offset(run.R…
            Try(run, "Beet anlegen", () => v.Order("hoe", c));  // ↳ Ruft Try auf
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung roll < 44
        if (roll < 50)  // ↳ Führt den Zweig aus, wenn roll < 50
        {  // ↳ Beginn von Bedingung roll < 50
            string kind = Pick(run, Spec.Buildable);  // ↳ Initialisiert kind mit Pick(run, Spec.Buildable)
            var c = Pick(run, OwnCells(v).ToArray());  // ↳ Initialisiert c mit Pick(run, OwnCells(v).ToArray())
            Try(run, "Bauen " + kind, () => v.Build(kind, c, run.R.Next(4)));  // ↳ Ruft Try auf
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung roll < 50
        if (roll < 55)  // ↳ Führt den Zweig aus, wenn roll < 55
        {  // ↳ Beginn von Bedingung roll < 55
            string crop = run.R.Next(5) == 0 ? "compost" : Pick(run, Crops);  // ↳ Initialisiert crop mit je nach run.R.Next(5) == 0 entweder "compost" oder Pick(run, Crops)
            Try(run, "Saatkauf " + crop, () => v.Buy(crop, run.R.Next(1, 7)));  // ↳ Ruft Try auf
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung roll < 55
        if (roll < 57 && own.Length > 0)  // ↳ Führt den Zweig aus, wenn roll < 57 && own.Length > 0
        {  // ↳ Beginn von Bedingung roll < 57 && own.Length > 0
            var site = Pick(run, own);  // ↳ Initialisiert site mit Pick(run, own)
            Try(run, "Abbau " + site.Kind, () => v.Dismantle(site.Id));  // ↳ Ruft Try auf
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung roll < 57 && own.Length > 0
        if (roll < 59)  // ↳ Führt den Zweig aus, wenn roll < 59
        {  // ↳ Beginn von Bedingung roll < 59
            run.Last = "Abbrechen";  // ↳ Setzt run.Last auf "Abbrechen"
            v.Cancel(run.R.Next(2) == 0);  // ↳ Ruft v.Cancel mit run.R.Next(2) == 0 auf
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung roll < 59
        if (roll < 61)  // ↳ Führt den Zweig aus, wenn roll < 61
        {  // ↳ Beginn von Bedingung roll < 61
            var parcel = Pick(run, v.S.Land);  // ↳ Initialisiert parcel mit Pick(run, v.S.Land)
            Try(run, "Landkauf", () => v.BuyLand(parcel.Key));  // ↳ Ruft Try auf
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung roll < 61
        if (roll < 68)  // ↳ Führt den Zweig aus, wenn roll < 68
        {  // ↳ Beginn von Bedingung roll < 68
            var lots = v.S.Lots.Where(l => l.Store == 0).ToArray();  // ↳ Initialisiert lots mit ein Array aus v.S.Lots.Where(l => l.Store == 0)
            if (lots.Length == 0) return;  // ↳ Beendet den Aufruf, falls lots.Length == 0
            var lot = Pick(run, lots);  // ↳ Initialisiert lot mit Pick(run, lots)
            string before = Raw(v);  // ↳ Initialisiert before mit Raw(v)
            var offer = v.Offer(v.Market.Id, lot.K, lot.Q, run.R.Next(1, Math.Max(2, lot.N + 1)));  // ↳ Initialisiert offer mit v.Offer(v.Market.Id, lot.K, lot.Q, run.R…
            if (Raw(v) is var after && after != before)  // ↳ Ruft run.Note auf, falls Raw(v) is var after && after != before
                run.Note("P1 Vorschau verändert Zustand", $"Marktangebot: {Diff(before, after)}");  // ↳ Ruft run.Note auf
            if (offer != null) Try(run, $"Marktverkauf {offer.Units} × {offer.K}", () => v.Ship(offer));  // ↳ Ruft Try auf, falls offer != null
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung roll < 68
        if (roll < 76)  // ↳ Führt den Zweig aus, wenn roll < 76
        {  // ↳ Beginn von Bedingung roll < 76
            Systems(run, run.R.Next(15));  // ↳ Ruft Systems auf
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung roll < 76
        if (roll < 79)  // ↳ Führt den Zweig aus, wenn roll < 79
        {  // ↳ Beginn von Bedingung roll < 79
            More(run, run.R.Next(16));  // ↳ Ruft More auf
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung roll < 79
        if (roll < 82)  // ↳ Führt den Zweig aus, wenn roll < 82
        {  // ↳ Beginn von Bedingung roll < 82
            run.Last = "Tagesabschluss";  // ↳ Setzt run.Last auf "Tagesabschluss"
            if (!v.Finish().Ok) v.Cancel(false);  // ↳ Ruft v.Cancel mit false auf, falls !v.Finish().Ok
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung roll < 82
        run.Last = "Zeit";  // ↳ Setzt run.Last auf "Zeit"
        v.Advance(run.R.Next(4) == 0 ? run.R.Next(300, 1800) : run.R.Next(5, 240));  // ↳ Rückt die Simulation um run.R.Next(4) == 0 ? run.R.Next… vor
    }  // ↳ Ende von Act


    static readonly string[] Staff = ["tomke", "enno", "selma", "kalle", "frieda", "bogdan"];  // ↳ Initialisiert Staff mit ["tomke", "enno", "selma", "kalle",…
    static readonly string[] Range = Valley.RangeGoods.Keys.Order().ToArray();  // ↳ Initialisiert Range mit ein Array aus Valley.RangeGoods.Keys.Order()

    // Preview of a quote: the quote itself must not move goods, money or reservations.
    static T Quote<T>(Trial run, string name, Func<T> quote)  // ↳ Definiert Quote mit Rückgabetyp T
    {  // ↳ Beginn von Quote
        string before = Raw(run.V);  // ↳ Initialisiert before mit Raw(run.V)
        var result = quote();  // ↳ Initialisiert result mit quote()
        if (Raw(run.V) is var after && after != before && Diff(before, after) is var d && d != "gleich")  // ↳ Ruft run.Note auf, falls Raw(run.V) is var after && after !=…
            run.Note("P1 Vorschau verändert Zustand", $"{name}: {d}");  // ↳ Ruft run.Note auf
        return result;  // ↳ Liefert result
    }  // ↳ Ende von Quote

    static void Systems(Trial run, int which)  // ↳ Definiert die Aktion Systems
    {  // ↳ Beginn von Systems
        var v = run.V;  // ↳ Initialisiert v mit run.V
        string who = Pick(run, Staff);  // ↳ Initialisiert who mit Pick(run, Staff)
        switch (which)  // ↳ Wählt den Fall für which
        {  // ↳ Beginn von Fallunterscheidung für which
            case 0:  // ↳ Behandelt den Wert 0
            {  // ↳ Beginn von Fallunterscheidung für which
                var lines = Enumerable.Range(0, run.R.Next(1, 3)).Select(_ => new BasketLine(Pick(run, Range), run.R.Next(1, 6))).ToArray();  // ↳ Initialisiert lines mit ein Array aus Enumerable.Range(0, run.R.Next(1, 3))…
                var q = Quote(run, "Warenkorb", () => v.QuoteBasket(lines));  // ↳ Initialisiert q mit Quote(run, "Warenkorb", () => v…
                Try(run, "Fachmarkt-Bestellung", () => v.Checkout(q));  // ↳ Ruft Try auf
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            }  // ↳ Ende von Fallunterscheidung für which
            case 1: Try(run, "Abholung", () => v.CollectGoods(run.R.Next(2) == 0)); break;  // ↳ Behandelt den Wert 1
            case 2: Try(run, "Einkaufswagen", () => v.TakeCart(run.R.Next(5) == 0 ? null : (CartSize)run.R.Next(4))); break;  // ↳ Behandelt den Wert 2
            case 3: Try(run, "Regal", () => v.FetchItem(Pick(run, Range), run.R.Next(1, 4), run.R.Next(3) == 0)); break;  // ↳ Behandelt den Wert 3
            case 4:  // ↳ Behandelt den Wert 4
            {  // ↳ Beginn von Fallunterscheidung für which
                var q = Quote(run, "Kassenbeleg", () => v.TillQuote());  // ↳ Initialisiert q mit Quote(run, "Kassenbeleg", () => v…
                Try(run, "Kasse", () => v.PayAtTill(q));  // ↳ Ruft Try auf
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            }  // ↳ Ende von Fallunterscheidung für which
            case 5: Try(run, "Aushilfe", () => v.Hire()); break;  // ↳ Behandelt den Wert 5
            case 6: Try(run, "Einstellung " + who, () => v.Engage(who, (Contract)run.R.Next(3))); break;  // ↳ Behandelt den Wert 6
            case 7:  // ↳ Behandelt den Wert 7
            {  // ↳ Beginn von Fallunterscheidung für which
                var crew = v.Crew.Select(w => w.Key).ToArray();  // ↳ Initialisiert crew mit ein Array aus v.Crew.Select(w => w.Key)
                string worker = crew.Length > 0 && run.R.Next(4) > 0 ? Pick(run, crew) : who;  // ↳ Initialisiert worker mit je nach crew.Length > 0 && run.R… entweder Pick(run, crew) oder who
                // Mostly an order from the open list of the farm, sometimes any target.
                var open = Quote(run, "Offene Personalaufgaben", () => v.OpenStaffTasks());  // ↳ Initialisiert open mit Quote(run, "Offene Personalaufgaben", ()…
                if (open.Count > 0 && run.R.Next(4) > 0)  // ↳ Führt den Zweig aus, wenn open.Count > 0 && run.R.Next(4) > 0
                {  // ↳ Beginn von Bedingung open.Count > 0 && run.R.Next(4)…
                    var task = Pick(run, open.ToArray());  // ↳ Initialisiert task mit Pick(run, open.ToArray())
                    Try(run, $"Personalauftrag {task.Tool}", () => v.AssignStaff(worker, task.Tool, task.Site));  // ↳ Ruft Try auf
                    break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
                }  // ↳ Ende von Bedingung open.Count > 0 && run.R.Next(4)…
                var own = v.S.Sites.Where(x => x.Owner == 0 && (x.Grows && v.F.Find(x.Id)?.Crop != "" || x.Kind == "apple")).ToArray();  // ↳ Initialisiert own mit ein Array aus v.S.Sites.Where(x => x.Owner == 0 && (x…
                if (own.Length == 0) break;  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls own.Length == 0
                var site = Pick(run, own);  // ↳ Initialisiert site mit Pick(run, own)
                string tool = site.Kind == "apple" ? Pick(run, new[] { "roots", "pick" }) : Pick(run, new[] { "water", "weed", "feed", "harvest" });  // ↳ Initialisiert tool mit je nach site.Kind == "apple" entweder Pick(run, new[] {… oder Pick(run, new[] {…
                Try(run, $"Personalauftrag {tool}", () => v.AssignStaff(worker, tool, site.Id));  // ↳ Ruft Try auf
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            }  // ↳ Ende von Fallunterscheidung für which
            case 8:  // ↳ Behandelt den Wert 8
            {  // ↳ Beginn von Fallunterscheidung für which
                int how = run.R.Next(3);  // ↳ Initialisiert how mit run.R.Next(3)
                string key = v.Crew.Select(w => w.Key).ToArray() is { Length: > 0 } hired && run.R.Next(3) > 0 ? Pick(run, hired) : who;  // ↳ Initialisiert key mit je nach v.Crew.Select(w => w.Key)… entweder Pick(run, hired) oder who
                if (how == 2) Try(run, "Übergabe an " + key, () => v.HandOver(key));  // ↳ Ruft Try auf, falls how == 2
                else Try(run, "Arbeitsende " + key, () => how == 0 ? v.StopStaff(key) : v.SendHome(key));  // ↳ Führt den Alternativzweig aus
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            }  // ↳ Ende von Fallunterscheidung für which
            case 9:  // ↳ Behandelt den Wert 9
                // On the farm in full swing the crew mostly stays, so that their work is played.
                if (run.Variant == 3 && run.R.Next(4) > 0) break;  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls run.Variant == 3 && run.R.Next(4) > 0
                Try(run, "Kündigung " + who, () => v.Dismiss(who));  // ↳ Ruft Try auf
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            case 10:  // ↳ Behandelt den Wert 10
            {  // ↳ Beginn von Fallunterscheidung für which
                var action = (CreditAction)run.R.Next(5);  // ↳ Initialisiert action mit (CreditAction)run.R.Next(5)
                var plan = Quote(run, "Kreditplan", () => v.FinancePlan(action, run.R.Next(1, 9) * 5, run.R.Next(1, 7)));  // ↳ Initialisiert plan mit Quote(run, "Kreditplan", () => v…
                Try(run, "Kredit " + action, () => v.AcceptFinance(plan));  // ↳ Ruft Try auf
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            }  // ↳ Ende von Fallunterscheidung für which
            case 11:  // ↳ Behandelt den Wert 11
            {  // ↳ Beginn von Fallunterscheidung für which
                var study = Quote(run, "Verkaufsvergleich", () => v.CompareSales(new(0, Valley.Village, run.R.Next(1, 1 + v.LoadLimit), run.R.Next(2) == 0)));  // ↳ Initialisiert study mit Quote(run, "Verkaufsvergleich", () => v…
                if (study.Options.Count > 0) Try(run, "Verkaufsweg", () => v.TakeSale(Pick(run, study.Options)));  // ↳ Ruft Try auf, falls study.Options.Count > 0
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            }  // ↳ Ende von Fallunterscheidung für which
            case 12: Try(run, "Lohnstufe " + who, () => run.R.Next(2) == 0 ? v.GiveRaise(who) : v.PayBonus(who)); break;  // ↳ Behandelt den Wert 12
            case 13: Try(run, "Schichtbuchung " + who, () => v.BookShift(who, v.F.Day + run.R.Next(2), 300 + 30 * run.R.Next(20), 30 * run.R.Next(4, 13))); break;  // ↳ Behandelt den Wert 13
            default: Try(run, "Schicht " + who, () => v.SetRoster(who, run.R.Next(1, 128), 360 + 30 * run.R.Next(12))); break;  // ↳ Behandelt alle übrigen Werte
        }  // ↳ Ende von Fallunterscheidung für which
    }  // ↳ Ende von Systems


    static readonly string[] Recipes = Valley.Library.Recipes.Keys.Order().ToArray();  // ↳ Initialisiert Recipes mit ein Array aus Valley.Library.Recipes.Keys.Order()
    static readonly string[] Packs = Valley.Library.Packaging.Keys.Order().ToArray();  // ↳ Initialisiert Packs mit ein Array aus Valley.Library.Packaging.Keys.Order()

    static Site? Own(Trial run, string kind)  // ↳ Definiert Own mit Rückgabetyp Site?
    {  // ↳ Beginn von Own
        var list = run.V.S.Sites.Where(x => x.Owner == 0 && x.Kind == kind).ToArray();  // ↳ Initialisiert list mit ein Array aus run.V.S.Sites.Where(x => x.Owner == 0 && x…
        return list.Length == 0 ? null : Pick(run, list);  // ↳ Liefert je nach list.Length == 0 entweder null oder Pick(run, list)
    }  // ↳ Ende von Own

    static void More(Trial run, int which)  // ↳ Definiert die Aktion More
    {  // ↳ Beginn von More
        var v = run.V;  // ↳ Initialisiert v mit run.V
        switch (which)  // ↳ Wählt den Fall für which
        {  // ↳ Beginn von Fallunterscheidung für which
            case 0: Try(run, "Korb vergrößern", () => v.Upgrade()); break;  // ↳ Behandelt den Wert 0
            case 1: Try(run, "Schubkarre", () => v.BuyBarrow()); break;  // ↳ Behandelt den Wert 1
            case 2: Try(run, "Angel", () => v.BuyRod()); break;  // ↳ Behandelt den Wert 2
            case 3: Try(run, "Gläser", () => v.BuyPacks(Pick(run, Packs), run.R.Next(1, 7))); break;  // ↳ Behandelt den Wert 3
            case 4: Try(run, "Komposter", () => run.R.Next(2) == 0 ? v.InstallBin() : v.BinWork()); break;  // ↳ Behandelt den Wert 4
            case 5:  // ↳ Behandelt den Wert 5
                if (Own(run, "shed") is {} shed) Try(run, "Kühlzelle", () => v.Install(shed.Id, run.R.Next(3) == 0));  // ↳ Ruft Try auf, falls Own(run, "shed") is {} shed
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            case 6:  // ↳ Behandelt den Wert 6
                if (Own(run, "shed") is {} cold) Try(run, "Kühlmodus", () => v.ConfigureCold(cold.Id, run.R.Next(3), run.R.Next(2, 9)));  // ↳ Ruft Try auf, falls Own(run, "shed") is {} cold
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            case 7:  // ↳ Behandelt den Wert 7
                if (Own(run, "kitchen") is {} kitchen) Try(run, "Einkochen", () => v.Prepare(kitchen.Id, Pick(run, Recipes), run.R.Next(3)));  // ↳ Ruft Try auf, falls Own(run, "kitchen") is {} kitchen
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            case 8: Try(run, "Wasserlieferung", () => v.OrderWater(run.R.Next(1, 25) * 10)); break;  // ↳ Behandelt den Wert 8
            case 9:  // ↳ Behandelt den Wert 9
            {  // ↳ Beginn von Fallunterscheidung für which
                var beds = v.S.Sites.Where(x => x.Owner == 0 && x.Grows).ToArray();  // ↳ Initialisiert beds mit ein Array aus v.S.Sites.Where(x => x.Owner == 0 && x…
                if (beds.Length < 2) break;  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls beds.Length < 2
                var mother = Pick(run, beds); var father = Pick(run, beds);  // ↳ Initialisiert mother mit Pick(run, beds)
                Try(run, "Kreuzung", () => v.Cross(mother.At, father.Id));  // ↳ Ruft Try auf
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            }  // ↳ Ende von Fallunterscheidung für which
            case 10:  // ↳ Behandelt den Wert 10
            {  // ↳ Beginn von Fallunterscheidung für which
                var home = v.Home.Door;  // ↳ Initialisiert home mit v.Home.Door
                Cell a = home.Offset(run.R.Next(-10, 11), run.R.Next(-10, 11)), b = a.Offset(run.R.Next(-4, 5), run.R.Next(-4, 5));  // ↳ Legt a, b vom Typ Cell an
                string tool = Pick(run, new[] { "hoe", "sow", "water", "weed", "harvest", "feed" });  // ↳ Initialisiert tool mit Pick(run, new[] { "hoe", "sow", "water",…
                Try(run, "Fläche " + tool, () => v.Area(tool, a, b, Pick(run, Crops)));  // ↳ Ruft Try auf
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            }  // ↳ Ende von Fallunterscheidung für which
            case 11:  // ↳ Behandelt den Wert 11
                run.Last = "Schlafen";  // ↳ Setzt run.Last auf "Schlafen"
                if (Try(run, "Schlafen", () => v.StartRest(v.F.Day + run.R.Next(2), 300 + 30 * run.R.Next(10))).Ok)  // ↳ Rückt die Simulation um run.R.Next(60, 1200) vor, falls Try(run, "Schlafen", () => v.StartRest(v…
                    v.Advance(run.R.Next(60, 1200));  // ↳ Rückt die Simulation um run.R.Next(60, 1200) vor
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            case 12: Try(run, "Verpflegung", () => v.Refresh(Pick(run, new[] { "snack", "meal", "drink" }))); break;  // ↳ Behandelt den Wert 12
            case 13:  // ↳ Behandelt den Wert 13
            {  // ↳ Beginn von Fallunterscheidung für which
                var lots = v.S.Lots.ToArray();  // ↳ Initialisiert lots mit ein Array aus v.S.Lots
                if (lots.Length == 0) break;  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls lots.Length == 0
                var lot = Pick(run, lots);  // ↳ Initialisiert lot mit Pick(run, lots)
                Try(run, "Dorfschau", () => v.EnterShow(lot.K, lot.Id));  // ↳ Ruft Try auf
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            }  // ↳ Ende von Fallunterscheidung für which
            case 14:  // ↳ Behandelt den Wert 14
                if (Own(run, "pump") is {} pump) Try(run, "Wartung", () => v.ServiceStation(pump.Id));  // ↳ Ruft Try auf, falls Own(run, "pump") is {} pump
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            default: Try(run, "Kanne leeren", () => v.EmptyCan()); break;  // ↳ Behandelt alle übrigen Werte
        }  // ↳ Ende von Fallunterscheidung für which
    }  // ↳ Ende von More

    // Contract, farm rules and crop insurance through their ordinary commands (variant 4).
    static void Paperwork(Trial run)  // ↳ Definiert die Aktion Paperwork
    {  // ↳ Beginn von Paperwork
        var v = run.V;  // ↳ Initialisiert v mit run.V
        switch (run.R.Next(6))  // ↳ Wählt den Fall für run.R.Next(6)
        {  // ↳ Beginn von Fallunterscheidung für run.R.Next(6)
            case 0:  // ↳ Behandelt den Wert 0
            {  // ↳ Beginn von Fallunterscheidung für run.R.Next(6)
                string k = Pick(run, Crops);  // ↳ Initialisiert k mit Pick(run, Crops)
                var cycle = (run.Done % 4) switch { 0 => new DealCycle(1,7), 1 => new DealCycle(4,1), 2 => new DealCycle(3,2), _ => DealCycle.Standard };  // ↳ Variiert die Terminfolge ohne weiteren Zufallszug.
                int lead = Valley.DealLead + run.Done % (Valley.DealMaxLead - Valley.DealLead + 1);  // ↳ Die Vorlaufwahl ändert die Folge der Zufallszahlen nicht.
                if (lead != Valley.DealLead) cycle = cycle with { Start = lead };  // ↳ Der Standardvertrag behält seine bisherige Darstellung.
                var terms = Quote(run, "Vertragsangebot", () => v.DealQuote(k,cycle,run.Done%3==0));  // ↳ Prüft den gewählten Entwurf ohne Nebenwirkung.
                // Terms may go stale before signing. Signing has to check them again and refuse without side effects.
                if (run.R.Next(4) == 0) { run.Last = "Zeit vor Vertrag"; v.Advance(run.R.Next(60, 1500)); }  // ↳ Führt den Zweig aus, wenn run.R.Next(4) == 0
                Try(run, "Liefervertrag", () => v.SignDeal(terms));  // ↳ Ruft Try auf
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            }  // ↳ Ende von Fallunterscheidung für run.R.Next(6)
            case 1:  // ↳ Behandelt den Wert 1
            case 2:  // ↳ Behandelt den Wert 2
                if (v.S.Rules?.Offers is { Count: > 0 } open)  // ↳ Führt den Zweig aus, wenn v.S.Rules?.Offers is { Count: > 0 } open
                {  // ↳ Beginn von Bedingung v.S.Rules?.Offers is { Count: >…
                    var o = Pick(run, open.ToArray());  // ↳ Initialisiert o mit Pick(run, open.ToArray())
                    if (run.R.Next(3) > 0) Try(run, "Regelvorschlag bestätigen", () => v.ConfirmRuleOffer(o.Action, o.Site, o.Person));  // ↳ Ruft Try auf, falls run.R.Next(3) > 0
                    else Try(run, "Regelvorschlag verwerfen", () => v.DropRuleOffer(o.Action, o.Site, o.Person));  // ↳ Führt den Alternativzweig aus
                }  // ↳ Ende von Bedingung v.S.Rules?.Offers is { Count: >…
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            case 3:  // ↳ Behandelt den Wert 3
                if (v.S.Rules?.Rules is { Count: > 0 } rules)  // ↳ Führt den Zweig aus, wenn v.S.Rules?.Rules is { Count: > 0 } rules
                {  // ↳ Beginn von Bedingung v.S.Rules?.Rules is { Count: > 0…
                    var r = Pick(run, rules.ToArray());  // ↳ Initialisiert r mit Pick(run, rules.ToArray())
                    string? mode = Pick(run, new string?[] { null, "ask", "auto" });  // ↳ Initialisiert mode mit Pick(run, new string?[] { null, "ask",…
                    int budget = mode == "auto" ? run.R.Next(0, 30) : 0;  // ↳ Initialisiert budget mit je nach mode == "auto" entweder run.R.Next(0, 30) oder 0
                    Try(run, "Regelmodus", () => v.SetRuleMode(r.Id, mode, budget));  // ↳ Ruft Try auf
                }  // ↳ Ende von Bedingung v.S.Rules?.Rules is { Count: > 0…
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            case 4:  // ↳ Behandelt den Wert 4
                if (v.S.Cover == null) Try(run, "Ernteversicherung", () => v.TakeCover());  // ↳ Ruft Try auf, falls v.S.Cover == null
                else Try(run, "Versicherung beenden", () => v.EndCover());  // ↳ Führt den Alternativzweig aus
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            default:  // ↳ Behandelt alle übrigen Werte
                run.Last = "Zeit";  // ↳ Setzt run.Last auf "Zeit"
                v.Advance(run.R.Next(30, 600));  // ↳ Rückt die Simulation um run.R.Next(30, 600) vor
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
        }  // ↳ Ende von Fallunterscheidung für run.R.Next(6)
    }  // ↳ Ende von Paperwork

    // Integrity rules of the master assignment (BP-115.03), checked after every step against the audit's own tally,
    // not against the bounded histories of the game: accepted contract terms stay as agreed, every delivery date is
    // settled once, a farm rule never reports or spends more on one day than allowed, also after its history was
    // shortened, and every insurance payout rests on a recorded damage.
    // BP-115.03: Ort und Eigentümer jeder Ware nach jedem Schritt, ohne den teuren Speichervorgang, der nur bei
    // jedem 25. Schritt läuft. Jede Charge trägt eine eigene Kennung, ihre Summe je Ware und Güte ist genau der
    // Bestand in Tasche und Haus, und keine Charge ist für Fahrt, Laufzettel oder Ladung öfter verplant, als sie Stück hat.
    static void Goods(Trial run)  // ↳ Definiert die Aktion Goods
    {  // ↳ Beginn von Goods
        var v = run.V;  // ↳ Initialisiert v mit run.V
        var ids = new HashSet<int>();  // ↳ Initialisiert ids mit ein neues Objekt vom Typ HashSet<int>
        var sums = new Dictionary<(string, int), int>();  // ↳ Initialisiert sums mit ein neues Objekt vom Typ Dictionary<(string, int), int>
        foreach (var lot in v.S.Lots)  // ↳ Verarbeitet jedes lot aus v.S.Lots
        {  // ↳ Beginn von Schleife über v.S.Lots
            if (!ids.Add(lot.Id) || lot.N <= 0) run.Note("P0 Ware ohne eindeutige Charge", $"{lot.K} Charge {lot.Id}");  // ↳ Ruft run.Note auf, falls !ids.Add(lot.Id) || lot.N <= 0
            sums[(lot.K, lot.Q)] = sums.GetValueOrDefault((lot.K, lot.Q)) + lot.N;  // ↳ Setzt sums[(lot.K, lot.Q)] auf sums.GetValueOrDefault((lot.K, lot.Q)) +…
            int free = v.Uncommitted(lot);  // ↳ Initialisiert free mit v.Uncommitted(lot)
            if (free < 0) run.Note("P0 Ware doppelt verplant", $"{lot.K} Charge {lot.Id}: {lot.N} Stück, {lot.N - free} verplant");  // ↳ Ruft run.Note auf, falls free < 0
        }  // ↳ Ende von Schleife über v.S.Lots
        foreach (var k in v.F.Bag.Keys)  // ↳ Verarbeitet jedes k aus v.F.Bag.Keys
            for (int q = 0; q < 3; q++)  // ↳ Wiederholt den Schritt, solange q < 3
                if (v.F.Stock(k, q) != sums.GetValueOrDefault((k, q)))  // ↳ Ruft run.Note auf, falls v.F.Stock(k, q) != sums…
                    run.Note("P0 Bestand ohne Charge", $"{k} Güte {q}: {v.F.Stock(k, q)} im Bestand, {sums.GetValueOrDefault((k, q))} in Chargen");  // ↳ Ruft run.Note auf
    }  // ↳ Ende von Goods

    // Gegenprobe zu Goods: ein stimmiger Bestand bleibt still, eine Ware ohne Charge, eine doppelte Kennung
    // und eine doppelt verplante Charge lösen je ihren Befund aus.
    static List<string> GoodsCases()  // ↳ Definiert GoodsCases mit Rückgabetyp List<string>
    {  // ↳ Beginn von GoodsCases
        var notes = new List<string>();  // ↳ Initialisiert notes mit ein neues Objekt vom Typ List<string>
        List<string> Probe(Action<Valley> change)  // ↳ Definiert die lokale Funktion Probe
        {  // ↳ Beginn von Probe
            var run = new Trial(4711, 0) { Day = 1 };  // ↳ Initialisiert run mit ein neues Objekt vom Typ Trial
            var v = run.V;  // ↳ Initialisiert v mit run.V
            v.F.House["carrot"][1] += 3;  // ↳ Ergänzt v.F.House["carrot"][1] um 3
            v.S.Lots.Add(new Lot(v.F.Next++, "carrot", 1, 3, v.F.Day, v.F.Day + 5));  // ↳ Ergänzt new Lot(v.F.Next++, "carrot", 1,… in v.S.Lots
            change(v);  // ↳ Ruft change mit v auf
            Goods(run);  // ↳ Ruft Goods mit run auf
            return run.Findings;  // ↳ Liefert run.Findings
        }  // ↳ Ende von Probe
        if (Probe(_ => { }).Count != 0) notes.Add("P0 Warenprüfung meldet einen stimmigen Bestand");  // ↳ Ergänzt "P0 Warenprüfung meldet einen… in notes, falls Probe(_ => { }).Count != 0
        if (!Probe(v => v.F.House["carrot"][1]++).Any(f => f.StartsWith("P0 Bestand ohne Charge")))  // ↳ Ergänzt "P0 Warenprüfung übersieht… in notes, falls !Probe(v => v.F.House["carrot"][1]++)…
            notes.Add("P0 Warenprüfung übersieht Bestand ohne Charge");  // ↳ Ergänzt "P0 Warenprüfung übersieht… in notes
        if (!Probe(v => { v.S.Lots.Add(v.S.Lots[^1] with { N = 1 }); v.F.House["carrot"][1]++; }).Any(f => f.StartsWith("P0 Ware ohne eindeutige Charge")))  // ↳ Ergänzt "P0 Warenprüfung übersieht eine… in notes, falls !Probe(v => { v.S.Lots.Add(v.S.Lots[^1]…
            notes.Add("P0 Warenprüfung übersieht eine doppelte Charge");  // ↳ Ergänzt "P0 Warenprüfung übersieht eine… in notes
        if (!Probe(v => v.Player.Dispatch = Enumerable.Repeat(v.S.Lots[^1].Id, 4).ToList()).Any(f => f.StartsWith("P0 Ware doppelt verplant")))  // ↳ Ergänzt "P0 Warenprüfung übersieht eine… in notes, falls !Probe(v => v.Player.Dispatch =…
            notes.Add("P0 Warenprüfung übersieht eine doppelt verplante Charge");  // ↳ Ergänzt "P0 Warenprüfung übersieht eine… in notes
        return notes;  // ↳ Liefert notes
    }  // ↳ Ende von GoodsCases

    // BP-115.03: Angestellte ohne unvereinbare Aufgaben, nach jedem Schritt. Wer gegangen ist, hat weder Dienst noch
    // Aufträge, wer heute krank ist, lernt oder Urlaub hat, ist nicht im Dienst, und höchstens eine Person führt die Tagesplanung.
    // Die Speicherprüfung kennt die erste und letzte Regel, prüft sie aber nur bei jedem 25. Schritt.
    static void Duties(Trial run)  // ↳ Definiert die Aktion Duties
    {  // ↳ Beginn von Duties
        var v = run.V;  // ↳ Initialisiert v mit run.V
        if (v.S.Staff is not { } book) return;  // ↳ Beendet den Aufruf, falls v.S.Staff is not { } book
        foreach (var w in book.Crew)  // ↳ Verarbeitet jedes w aus book.Crew
        {  // ↳ Beginn von Schleife über book.Crew
            if (w.Left && (w.OnDuty || w.Body.Jobs.Count != 0))  // ↳ Ruft run.Note auf, falls w.Left && (w.OnDuty || w.Body.Jobs.Count…
                run.Note("P0 Angestellte mit unvereinbaren Aufgaben", $"{w.Name} ist gegangen und {(w.OnDuty ? "im Dienst" : $"hat {w.Body.Jobs.Count} Aufträge")}");  // ↳ Ruft run.Note auf
            else if (!w.Left && (v.Absent(w, v.F.Day) || w.Off?.Contains(v.F.Day) == true) && w.OnDuty)  // ↳ Sonst gilt die Bedingung !w.Left && (v.Absent(w, v.F.Day) || w.Off?…
                run.Note("P0 Angestellte mit unvereinbaren Aufgaben", $"{w.Name} ist heute {(v.F.Day <= w.Sick ? "krank" : w.Study != null ? "in der Fortbildung" : "im Urlaub")} und im Dienst");  // ↳ Ruft run.Note auf
        }  // ↳ Ende von Schleife über book.Crew
        if (book.Crew.Count(w => w.Lead) is > 1 and var leads)  // ↳ Ruft run.Note auf, falls book.Crew.Count(w => w.Lead) is > 1 and…
            run.Note("P0 Angestellte mit unvereinbaren Aufgaben", $"{leads} Personen führen die Tagesplanung");  // ↳ Ruft run.Note auf
    }  // ↳ Ende von Duties

    // Gegenprobe zu Duties: ein Hof mit zwei Angestellten bleibt still, Dienst trotz Krankheit, Dienst im Urlaub,
    // Dienst nach dem Weggang und zwei Personen in der Tagesplanung lösen je den Befund aus.
    static List<string> DutiesCases()  // ↳ Definiert DutiesCases mit Rückgabetyp List<string>
    {  // ↳ Beginn von DutiesCases
        var notes = new List<string>();  // ↳ Initialisiert notes mit ein neues Objekt vom Typ List<string>
        List<string> Probe(Action<Valley, Worker, Worker> change)  // ↳ Definiert die lokale Funktion Probe
        {  // ↳ Beginn von Probe
            var run = new Trial(4711, 0) { Day = 1 };  // ↳ Initialisiert run mit ein neues Objekt vom Typ Trial
            var v = run.V;  // ↳ Initialisiert v mit run.V
            v.F.Money = 20000;  // ↳ Setzt v.F.Money auf 20000
            if (!v.Engage("tomke", Contract.Teilzeit).Ok || !v.Engage("selma", Contract.Vollzeit).Ok)  // ↳ Liefert ["P2 Personalprüfung ohne Angestellte"], falls !v.Engage("tomke", Contract.Teilzeit).Ok…
                return ["P2 Personalprüfung ohne Angestellte"];  // ↳ Liefert ["P2 Personalprüfung ohne Angestellte"]
            change(v, v.Employee("tomke")!, v.Employee("selma")!);  // ↳ Ruft change auf
            Duties(run);  // ↳ Ruft Duties mit run auf
            return run.Findings;  // ↳ Liefert run.Findings
        }  // ↳ Ende von Probe
        bool Finds(List<string> f) => f.Any(x => x.StartsWith("P0 Angestellte mit unvereinbaren Aufgaben"));  // ↳ Definiert die lokale Funktion Finds
        var calm = Probe((_, _, _) => { });  // ↳ Initialisiert calm mit Probe((_, _, _) => { })
        if (calm.Count != 0) notes.Add("P0 Personalprüfung meldet einen stimmigen Hof · " + string.Join(" · ", calm));  // ↳ Ergänzt "P0 Personalprüfung meldet einen… in notes, falls calm.Count != 0
        if (!Finds(Probe((v, a, _) => { a.Sick = v.F.Day; a.Until = 900; })))  // ↳ Ergänzt "P0 Personalprüfung übersieht… in notes, falls !Finds(Probe((v, a, _) => { a.Sick = v.F…
            notes.Add("P0 Personalprüfung übersieht Dienst trotz Krankheit");  // ↳ Ergänzt "P0 Personalprüfung übersieht… in notes
        if (!Finds(Probe((v, a, _) => { a.Off = [v.F.Day]; a.Until = 900; })))  // ↳ Ergänzt "P0 Personalprüfung übersieht… in notes, falls !Finds(Probe((v, a, _) => { a.Off = [v.F…
            notes.Add("P0 Personalprüfung übersieht Dienst im Urlaub");  // ↳ Ergänzt "P0 Personalprüfung übersieht… in notes
        if (!Finds(Probe((_, a, _) => { a.Left = true; a.Until = 900; })))  // ↳ Ergänzt "P0 Personalprüfung übersieht… in notes, falls !Finds(Probe((_, a, _) => { a.Left =…
            notes.Add("P0 Personalprüfung übersieht Dienst nach dem Weggang");  // ↳ Ergänzt "P0 Personalprüfung übersieht… in notes
        if (!Finds(Probe((_, a, b) => { a.Lead = true; b.Lead = true; })))  // ↳ Ergänzt "P0 Personalprüfung übersieht… in notes, falls !Finds(Probe((_, a, b) => { a.Lead =…
            notes.Add("P0 Personalprüfung übersieht zwei Personen in der Tagesplanung");  // ↳ Ergänzt "P0 Personalprüfung übersieht… in notes
        return notes;  // ↳ Liefert notes
    }  // ↳ Ende von DutiesCases

    // BP-115.03: Jede wirksame Belegung aus den Auftragslisten zählen. Eine Anzeige des ersten
    // Besitzers würde eine zweite Vergabe verdecken. Eine laufende Übergabe darf die Schicht überziehen.
    internal static bool CheckCarrier(Valley farm,bool overloaded)  // ↳ Prüft ausschließlich den laufenden Hof, unabhängig von der Speicherprüfung.
    {  // ↳ Verwendet die echte Personalbelegung aus dem Erntelauf.
        var run = new Trial(farm.S.Seed, 0) { V = farm, Last = "Tragkraft beim Rücktransport" };  // ↳ Erfasst auch eine fehlende Fahrzeugreservierung.
        Reservations(run);  // ↳ Dieselbe Kontrolle läuft nach jedem Schritt der Logikprüfung.
        return overloaded ? run.Findings.Count == 1 && run.Findings[0].StartsWith("P0 Personal überladen ·") : run.Findings.Count == 0;  // ↳ Nur der erwartete Befund gilt als Treffer.
    }  // ↳ Ende der isolierten Belegungsprüfung.
    static void Reservations(Trial run)  // ↳ Prüft die Belegung nach jedem Schritt, auch zwischen Speicherproben.
    {  // ↳ Beginn der unabhängigen Zählung.
        var v = run.V;  // ↳ Liest den aktuellen Hof einschließlich der zuletzt geladenen Aufträge.
        if (v.S.Staff is not { } book) return;  // ↳ Ohne Personal gibt es keine konkurrierende Personalbelegung.
        int compost = book.Crew.SelectMany(w => w.Body.Jobs).Concat(v.Player.Jobs).Count(j => j.Tool == "feed");  // ↳ Aufträge von allen Beeten unabhängig von der Vergabe zusammenzählen.
        if (compost > v.F.Items["compost"]) run.Note("P0 Kompost doppelt verplant", $"{compost} Aufträge bei {v.F.Items["compost"]} Säcken");  // ↳ Gleich nach jedem Schritt prüfen, bevor jemand einen Sack verbraucht.
        var holders = new Dictionary<(int Site, string Work), string>();  // ↳ Pro Beet oder Baum gilt eine Sperre, im Stall je Tätigkeit.
        var staff = new HashSet<string>();  // ↳ Zählt jede beschäftigte Person nur einmal.
        int hand = v.F.Up["bag"] == 0 ? Valley.HandLimit : Valley.BasketLimit;  // ↳ Ohne Karre zählt nur der eigene Korb oder die Hand.
        int payload = v.S.Lots.Where(l => v.S.Payload?.Contains(l.Id) == true).Sum(l => l.N);  // ↳ Die Ernte je Charge in Stück zählen.
        bool needsWheel = payload > hand || v.Player.Dispatch?.Count > hand ||  // ↳ Eine große Marktlieferung bindet die Karre schon vor dem Abholen.
            v.Trip is { Actor: 0 } trip && trip.Lines.Sum(l => l.N) > hand ||  // ↳ Nur die eigene Tour belegt das Fahrzeug.
            v.PendingPurchase is { Carrier: 0 } order && order.Capacity > hand;  // ↳ Der Einkauf hält die vereinbarte Tragkraft über mehrere Wege.
        string? can = null, wheel = needsWheel ? v.Player.Name : null;  // ↳ Eine kleine eigene Handladung darf neben der Personalkarre bestehen.
        var crates = new HashSet<int>();  // ↳ Jede Personalcharge gehört bis zur Übergabe genau einer Kiste.
        void Count(string name, List<TaskOrder> jobs, bool owner)  // ↳ Wertet eine gemeinsame Auftragsliste aus.
        {  // ↳ Beginn der Zählung je Person.
            if (jobs.Any(j => j.Tool is "water" or "roots" or "fill" or "hen_water" or "store" or "cook" or "blend" || Valley.WaterWork(j.Tool)))  // ↳ Ein Füllweg und die folgende Nutzung zählen je Person nur als eine Reservierung.
            {  // ↳ Prüft den Anspruch auf die Gießkanne.
                if (can != null) run.Note("P0 Gießkanne doppelt vergeben", $"{can} und {name}");  // ↳ Meldet die beiden konkurrierenden Personen.
                can = name;  // ↳ Merkt den letzten Anspruch.
            }  // ↳ Ende der Geräteprüfung.
            foreach (var job in jobs)  // ↳ Auch eigene Aufträge wie Saatgewinnung und Rückschnitt sperren ihr Ziel.
            {  // ↳ Beginn der Zielprüfung.
                if (owner ? job.Tool == "walk" || !Valley.CoopJob(job.Tool) && v.By(job.Id) is not ({ Grows: true } or { Kind: "apple" }) : !Valley.StaffTools.Contains(job.Tool))  // ↳ Beim Spieler zählt jede Arbeit am Beet oder Baum, am Stall nur die jeweilige Tätigkeit.
                    continue;  // ↳ Wege, Brunnen und Einlagerungen blockieren keine Anbaufläche.
                var key = (job.Id, Valley.CoopJob(job.Tool) ? job.Tool : "Anbaufläche");  // ↳ Fasst unterschiedliche Arbeiten am selben Beet oder Baum zusammen.
                if (!holders.TryAdd(key, name) && !owner) run.Note("P0 Arbeitsziel doppelt vergeben", $"{key} bei {holders[key]} und {name}");  // ↳ Der Spieler darf mehrere eigene Schritte am selben Ziel einplanen.
            }  // ↳ Ende der Zielprüfung.
        }  // ↳ Ende der Zählung je Person.
        Count(v.Player.Name, v.Player.Jobs, true);  // ↳ Erfasst die eigenen Reservierungen vor denen der Angestellten.
        foreach (var w in book.Crew)  // ↳ Prüft auch zurückgebliebene Aufträge nach einem Weggang.
        {  // ↳ Beginn der Personalprüfung.
            if (!w.OnDuty && w.Body.Jobs.Count == 0 && !w.Wheel && w.Load == null) continue;  // ↳ Überspringt freie Personen ohne Arbeit und Ladung.
            if (!staff.Add(w.Key)) run.Note("P0 Person doppelt im Dienst", w.Key);  // ↳ Verhindert zwei aktive Einträge für dieselbe Person.
            if (!w.OnDuty || w.From > Math.Ceiling(v.F.Minutes) || w.Paid != v.F.Day || w.Seen != v.F.Day) run.Note("P0 Belegung ohne gültigen Dienst", w.Name);  // ↳ Bei einem verspäteten Schichtbeginn zählt die angebrochene Minute wie bei der Lohnabrechnung aufgerundet.
            if (w.Load is { } load)  // ↳ Erfasst die Stückzahl unabhängig vom Speicherprüfer.
            {  // ↳ Jede Charge trägt ihre ganze Menge zur Last bei.
                int limit = w.Wheel ? 24 : w.Card.Trait == "kraeftig" ? 8 : 6;  // ↳ Die körperliche Tragkraft gilt nur ohne reservierte Karre.
                long units = load.Sum(id => (long)(v.FindLot(id)?.N ?? 0));  // ↳ Unbekannte Nummern prüft die Zuordnung einzeln.
                if (units > limit) run.Note("P0 Personal überladen", $"{w.Name} · {units} von {limit}");  // ↳ Selbst bei richtiger Gesamtsumme kann eine einzelne Kiste überladen sein.
                foreach (int id in load)  // ↳ Eine Kiste enthält vollständige Chargen.
                    if (!crates.Add(id) || v.FindLot(id) is not { Store: 0, HeldSince: 0 } || v.Carried(id) ||  // ↳ Keine zweite Kiste, Kühlung, Sperre oder eigene Ernteladung.
                        v.Player.Dispatch?.Contains(id) == true || v.Helper.Dispatch?.Contains(id) == true || v.Trip?.Lines.Any(l => l.Lot == id) == true)  // ↳ Auch eine Teilmenge darf noch nicht auf einen anderen Weg.
                        run.Note("P0 Personalcharge nicht eindeutig", $"{w.Name} · Charge {id}");  // ↳ Die normale Freimenge ist bei einer getragenen Charge immer null.
            }  // ↳ Ende der Personalladung.
            if (w.Body.Jobs.FirstOrDefault() is { Tool: "deliver" } drop &&  // ↳ Der Rückweg braucht eine Ladung und einen erreichbaren Lagerort.
                (w.Load is not { Count: > 0 } || drop.Id != v.Home.Id || drop.Goal != v.Home.Door))  // ↳ Der Rückweg braucht eine echte Ladung und das eigene Haus.
                run.Note("P0 Einlagerung ohne Ladung oder Haus", w.Name);  // ↳ Eine leere Kiste darf die Karre nicht weiter binden.
            if (w.Load != null && w.Body.Jobs.Count == 0)  // ↳ Auch mitten im Dienst braucht jede geladene Kiste eine Fortsetzung.
                run.Note("P0 Ladung ohne Folgeauftrag", w.Name);  // ↳ Erkennt die blockierte Ernte unabhängig von der Schubkarre.
            if (w.OnDuty && v.F.Minutes >= w.Until + 1 &&  // ↳ Gibt dem Dienstende bis zum nächsten Personalzeitschritt Zeit.
                (w.Body.Jobs.Count > 1 || w.Body.Jobs.FirstOrDefault() is { } jobAfter &&  // ↳ Erlaubt nur die begonnene Arbeit oder den Rückweg.
                    jobAfter.Tool != "deliver" && w.Body.Work <= 0))  // ↳ Ein neuer Auftrag darf nicht mehr beginnen.
                run.Note("P0 Auftrag nach Dienstende", w.Name);  // ↳ Gemeldet wird die betroffene Person.
            if (w.Wheel)  // ↳ Die Karre bleibt auch während der Rückfahrt belegt.
            {  // ↳ Beginn der Fahrzeugprüfung.
                if (wheel != null) run.Note("P0 Schubkarre doppelt vergeben", $"{wheel} und {w.Name}");  // ↳ Prüft jede zweite Belegung unabhängig vom angezeigten Besitzer.
                wheel = w.Name;  // ↳ Merkt den aktuellen Besitzer.
                if (!v.HasBarrow || !Valley.MayWheel(w) || w.Load == null && !w.Body.Jobs.Any(j => j.Tool is "harvest" or "pick" or "hen_collect" or "deliver"))  // ↳ Die Karre braucht Besitz, Berechtigung und Transportzweck.
                    run.Note("P0 Schubkarre ohne berechtigten Transport", w.Name);  // ↳ Erkennt zurückgebliebene Fahrzeugreservierungen.
            }  // ↳ Ende der Fahrzeugprüfung.
            Count(w.Name, w.Body.Jobs, false);  // ↳ Vergleicht Kanne und Arbeitsziele mit allen früheren Ansprüchen.
            foreach (var job in w.Body.Jobs.Where(j => Valley.StaffTools.Contains(j.Tool)))  // ↳ Prüft für jeden Fachauftrag die erforderliche Ausbildung.
            {  // ↳ Beginn der Zuständigkeitsprüfung.
                var need = Valley.Demand(job.Tool);  // ↳ Auch manuell übertragene Arbeit verlangt die fachliche Mindeststufe.
                if (Valley.Level(w, need.Field) < need.Level) run.Note("P0 Auftrag ohne Qualifikation", $"{w.Name} · {job.Tool}");  // ↳ Der Automatikfilter entscheidet nicht über manuelle Aufträge.
            }  // ↳ Ende der Zuständigkeitsprüfung.
        }  // ↳ Ende der Personalprüfung.
    }  // ↳ Ende der Belegungsprüfung.

    static List<string> ReturnCases(byte[] start)  // ↳ Nur eine Karre für Hof und Personal, auch beim Schichtende.
    {  // ↳ Die Reihenfolge der beiden Vergaben wechseln.
        var run = new Trial(263, 0) { Day = 1, Last = "Eigene Marktlieferung", V = ValleyStore.Decode(start) };  // ↳ Dienstbeginn aus der Belegungsprobe.
        var v = run.V;  // ↳ Jede Verzweigung benutzt einen eigenen Spielstand.
        Worker Enno() => v.Employee("enno")!;  // ↳ Nach dem Laden die neue Person abfragen.
        void Accept(Result result)  // ↳ Den echten Auftrag ausführen.
        {  // ↳ Fehler im Aufbau sofort erklären.
            if (!result.Ok) throw new InvalidOperationException("Rücktransport · " + result.Message);  // ↳ Keine stille Ausweichhandlung.
        }  // ↳ Ende der Auftragsprüfung.
        void Until(Func<bool> done)  // ↳ Die Übergänge in kleinen Spielminuten verfolgen.
        {  // ↳ Auch auf dem Weg jeden Schritt prüfen.
            for (int i = 0; i < 3600 && !done(); i++)  // ↳ Nach spätestens drei Spielstunden abbrechen.
            {  // ↳ Dieselben Regeln wie im Zufallshof.
                v.Advance(.05 / Valley.ClockRate);  // ↳ Einen kurzen Schritt gehen.
                Reservations(run);  // ↳ Belegung und Restaufträge prüfen.
                Goods(run);  // ↳ Bestände gegen die einzelnen Chargen halten.
            }  // ↳ Ende der Schrittfolge.
            if (!done()) throw new InvalidOperationException("Rücktransport hängt · " + run.Last);  // ↳ Ein fehlender Übergang ist ein Fehler.
        }  // ↳ Ende der Wartezeit.
        void Fault(string kind, Action<Valley, Worker> change)  // ↳ Nur eine Kopie des laufenden Wegs beschädigen.
        {  // ↳ Den passenden Befund verlangen.
            var test = new Trial(263, 0) { V = FarmFixtures.Reload(v) };  // ↳ Vor dem Eingriff muss die Ladung speicherbar sein.
            change(test.V, test.V.Employee("enno")!);  // ↳ Einen einzelnen Konflikt herstellen.
            Reservations(test);  // ↳ Ohne erneuten Speicheraufruf prüfen.
            if (!test.Findings.Any(f => f.StartsWith("P0 " + kind + " ·"))) run.Note("P0 Rücktransportprüfung übersieht Fehler", kind);  // ↳ Andere Befunde reichen nicht.
        }  // ↳ Ende der Gegenprobe.
        foreach (var t in v.F.Tiles) { t.Age = t.Definition.Days; t.Soil.Moisture = 100; }  // ↳ Zwei reife Radieschen und eine Erbse bereitstellen.
        int[] beds = v.F.Tiles.Select(t => t.Id).ToArray();  // ↳ Die Flächen über das Laden hinweg vergleichen.
        int marketLoad = Valley.HandLimit + 1;  // ↳ Genau ein Stück mehr als von Hand.
        FarmFixtures.Stock(v, "carrot", marketLoad);  // ↳ Sieben verkäufliche Einzelchargen für den Markt bereitstellen.
        var ready = ValleyStore.Encode(v);  // ↳ Ab hier zählt nur die Reihenfolge der Vergabe.
        var offer = v.Offer(v.Market.Id, "carrot", 1, marketLoad) ?? throw new InvalidOperationException("Marktangebot fehlt");  // ↳ Die freie Karre ermöglicht die ganze Menge.
        Accept(v.Ship(offer));  // ↳ Zuerst fährt der Hof zum Markt.
        Accept(v.AssignStaff("enno", "harvest", beds[0]));  // ↳ Enno kann daneben die Kiste benutzen.
        run.V = v = FarmFixtures.Reload(v);  // ↳ Beide Aufträge bleiben bestehen.
        Reservations(run);  // ↳ Die Kiste darf keinen Fahrzeugkonflikt melden.
        if (v.Player.Dispatch?.Count != marketLoad || Enno().Wheel) run.Note("P0 Fahrzeug trotz Marktlieferung vergeben", "Kiste genügt");  // ↳ Die große Lieferung bleibt beim Hof.
        Fault("Schubkarre doppelt vergeben", (_, w) => w.Wheel = true);  // ↳ Eine zweite Karre für die Ernte vortäuschen.
        run.V = v = ValleyStore.Decode(ready);  // ↳ Jetzt die Ernte zuerst einteilen.
        run.Last = "Laufende Ernte";  // ↳ Gegenrichtung prüfen.
        foreach (int id in beds) Accept(v.AssignStaff("enno", "harvest", id));  // ↳ Ein laufender Auftrag und ein unbegonnener Rest sollen unterscheidbar sein.
        string before = Raw(v);  // ↳ Ein altes Gebot darf keine Reservierung hinterlassen.
        if (v.Ship(offer).Ok || Raw(v) != before || v.Offer(v.Market.Id, "carrot", 1, marketLoad)?.Units != Valley.HandLimit)  // ↳ Nur die Handmenge lässt sich noch neu anbieten.
            run.Note("P0 Fahrzeug trotz Personalernte vergeben", "Veraltetes Angebot");  // ↳ Eine kleinere Menge muss neu ausgewählt werden.
        Until(() => Enno().Load is { Count: 1 } && Enno().Body.Work > 0 && Enno().Body.Jobs[0].Id == beds[1]);  // ↳ Die zweite Ernte ist begonnen.
        Fault("Ladung ohne Folgeauftrag", (_, w) => { w.Body.Work = 0; w.Body.Jobs.Clear(); });  // ↳ Nimmt die Folgearbeit noch während der Schicht weg, lässt die erste Ernte auf der Karre.
        decimal cash = v.F.Money;  // ↳ Beide Schichten sind schon bezahlt.
        Accept(v.SendHome("enno"));  // ↳ Die erste Ernte ist unterwegs, die dritte bleibt stehen.
        run.V = v = FarmFixtures.Reload(v);  // ↳ Noch vor dem ersten Schließschritt laden.
        run.Last = "Rückweg";  // ↳ Den Heimweg mit beiden Chargen erreichen.
        Until(() => Enno().Body.Next != null && Enno().Body.Jobs is [{ Tool: "deliver" }] && v.F.Minutes >= Enno().Until + 1);  // ↳ Wirkliche Bewegung nach der Schicht.
        var moving = ValleyStore.Encode(v);  // ↳ Über den Neustart dieselben Chargen und den Weg behalten.
        run.V = v = ValleyStore.Decode(moving);  // ↳ Mitten auf dem Rückweg erneut laden.
        var lots = v.S.Lots.Where(l => l.K == "radish").ToArray();  // ↳ Beide Ernten anhand ihrer Quelle unterscheiden.
        if (!ValleyStore.Encode(v).SequenceEqual(moving) || !lots.Select(l => l.Source).SequenceEqual(beds.Take(2)) ||  // ↳ Der dritte Auftrag ist entfallen.
            Enno().Load is not { } cargo || !cargo.SequenceEqual(lots.Select(l => l.Id)) || lots.Any(l => v.FreeForSale(l) != 0) ||  // ↳ Keine Ladung unterwegs verkaufen.
            !Enno().Wheel || v.LoadLimit != Valley.HandLimit || v.Stock != marketLoad + 2) run.Note("P0 Rückweg nach Laden geändert", "Ladung, Herkunft oder Karre");  // ↳ Jede Ernte einmal zählen.
        var parallel = new Trial(263, 0) { V = ValleyStore.Decode(moving), Last = "Eigene Handladung" };  // ↳ Mit einer Kopie die Gegenrichtung tatsächlich ausführen.
        var farm = parallel.V;  // ↳ Auf dem ursprünglichen Hof bleibt die Bilanz bis zur Einlagerung unverändert.
        if (farm.Offer(farm.Market.Id, "carrot", 1, marketLoad) is not { Units: Valley.HandLimit } small || !farm.Ship(small).Ok)  // ↳ Für sechs Möhren braucht der Hof die Karre nicht.
            run.Note("P0 Handtransport neben Rückweg blockiert", "Markt");  // ↳ Eine echte Handladung muss möglich bleiben.
        parallel.V = FarmFixtures.Reload(farm);  // ↳ Auch mit beiden Transporten speichern und laden.
        Reservations(parallel);  // ↳ Handladung und Karre dürfen gleichzeitig unterwegs sein.
        Goods(parallel);  // ↳ Die Ladungen beanspruchen getrennte Ware.
        run.Findings.AddRange(parallel.Findings);  // ↳ Befunde aus dem Nebenlauf im selben Ergebnis melden.
        Fault("Personalcharge nicht eindeutig", (farm, w) => farm.Player.Dispatch = [w.Load![0]]);  // ↳ Eine getragene Charge zugleich für den Markt verplanen.
        Fault("Ladung ohne Folgeauftrag", (_, w) => w.Body.Jobs.Clear());  // ↳ Die Ladung ohne Rückweg stehen lassen.
        Fault("Auftrag nach Dienstende", (farm, w) => w.Body.Jobs.Add(new("harvest", farm.By(beds[2])!.Door, beds[2])));  // ↳ Einen noch offenen Auftrag wieder anhängen.
        run.Last = "Einlagerung";  // ↳ Der reguläre Weg endet am Haus.
        Until(() => !Enno().OnDuty);  // ↳ Einmal einlagern und die Schicht schließen.
        if (v.F.Money != cash || v.Payroll.Count != 2 || v.StaffTotals.Tasks != 2 || !v.F.Find(beds[2])!.Ready ||  // ↳ Kein weiterer Lohn und keine dritte Ernte.
            Enno().Load != null || v.WheelHolder != null || v.LoadLimit != Valley.BarrowLimit || v.Offer(v.Market.Id, "carrot", 1, marketLoad)?.Units != marketLoad ||  // ↳ Der Hof bekommt die volle Tragkraft zurück.
            v.Stock != marketLoad + 2 || lots.Any(l => v.FindLot(l.Id) != l || v.FreeForSale(l) != 1)) run.Note("P0 Rücktransport falsch verbucht", "Bestand, Lohn oder Karre");  // ↳ Beide Stücke einzeln freigegeben.
        if (run.Findings.Count == 0) Console.WriteLine("OK DIENSTENDE · Markt und Personal in beiden Reihenfolgen · zwei Ernten eingelagert, dritte offen · Laden auf dem Rückweg · fünf Gegenproben");  // ↳ Zählt auch die fehlende Rückfahrt während der laufenden Schicht.
        return run.Findings;  // ↳ Die bestehende Auswertung entscheidet über den Lauf.
    }  // ↳ Ende der Rücktransportprobe.

    static List<string> PlannedReturn()  // ↳ Das gebuchte Ende ohne Heimschicken oder Änderung der Schicht erreichen.
    {  // ↳ Der Hof vergibt eine Ernte kurz vor der letzten zulässigen Abfahrt.
        var run = new Trial(263, 0) { Day = 1, Last = "Planmäßiges Schichtende" };  // ↳ Eigene Probe unabhängig von vorzeitig beendeten Schichten.
        var v = run.V = FarmFixtures.RadishGarden(farm =>  // ↳ Drei echte Beete anlegen und besäen.
        {  // ↳ Erst nach Abschluss der Aufträge weiterarbeiten.
            for (int i = 0; i < 180 && farm.Busy; i++) farm.Advance(1 / Valley.ClockRate);  // ↳ In Spielminuten bis zum nächsten freien Auftrag.
            if (farm.Busy) throw new InvalidOperationException("Schichtprobe · Beetarbeit hängt");  // ↳ Keine offene Eigenarbeit mitnehmen.
        });  // ↳ Ende des Gartenaufbaus.
        void Accept(Result r)  // ↳ Die tatsächlichen Befehle verlangen.
        {  // ↳ Keine Umgehung der Auftragsprüfung.
            if (!r.Ok) throw new InvalidOperationException("Schichtprobe · " + r.Message);  // ↳ Den konkreten Ablehnungsgrund melden.
        }  // ↳ Ende der Befehlsprüfung.
        v.F.Money = 300;  // ↳ Fahrzeug und zwei Stunden Lohn finanzieren.
        foreach (var t in v.F.Tiles) { t.Age = t.Definition.Days; t.Soil.Moisture = 100; }  // ↳ Ein weiteres reifes Beet bleibt als Gegenangebot offen.
        int bed = v.F.Tiles[0].Id, other = v.F.Tiles[1].Id;  // ↳ Die Ziele nach dem Laden über ihre Kennung prüfen.
        Accept(v.Checkout(v.QuoteBasket([new("werk.ernte", 1)])));  // ↳ Enno plant mit einer tatsächlich im Handel gekauften Ernteschere.
        Accept(v.CollectGoods());  // ↳ Erst mit der Abholung ist das Werkzeug verfügbar.
        for (int i = 0; i < 180 && v.Busy; i++) v.Advance(1 / Valley.ClockRate);  // ↳ Vor der Schicht die Ware ins Haus bringen.
        Accept(v.BuyBarrow());  // ↳ Ein Fahrzeug für den Hof.
        Accept(v.Engage("enno", Contract.Aushilfe));  // ↳ Enno darf die Karre einsetzen.
        Accept(v.SetDuties("enno", 0, false));  // ↳ Nur die manuell vergebene Ernte ausführen.
        Accept(v.BookShift("enno", v.F.Day, 300, 120));  // ↳ Die kürzeste reguläre Schicht buchen.
        var shift = v.Employee("enno")!.Booked!;  // ↳ Das Ende unabhängig vom späteren Dienstzustand berechnen.
        int end = shift.Start + shift.Minutes;  // ↳ Die gebuchte Uhrzeit bleibt unverändert.
        decimal cash = v.F.Money;  // ↳ Der Lohn wird erst beim Dienstantritt abgezogen.
        v.Advance((end - 30 - v.F.Minutes) / Valley.ClockRate);  // ↳ Die Schicht regulär beginnen lassen.
        var standby = ValleyStore.Encode(v);  // ↳ Auf Kopien die Grenze des Zeitangebots suchen.
        double early = 0, late = end - v.F.Minutes;  // ↳ Keine feste Wegdauer für Beet und Haus voraussetzen.
        while (late - early > .001)  // ↳ Die letzte mögliche Vergabe auf eine Tausendstel Spielminute eingrenzen.
        {  // ↳ Ausschließlich mit der normalen Uhr vorgehen.
            double wait = (early + late) / 2;  // ↳ Das verbleibende Zeitfenster halbieren.
            var probe = ValleyStore.Decode(standby);  // ↳ Immer mit derselben freien Karre beginnen.
            probe.Advance(wait / Valley.ClockRate);  // ↳ Der Versuch beeinflusst den eigentlichen Hof nicht.
            if (probe.QuoteStaff("enno", "harvest", bed).Ok) early = wait; else late = wait;  // ↳ Den letzten möglichen und ersten abgelehnten Zeitpunkt trennen.
        }  // ↳ Ende der Suche.
        var missed = ValleyStore.Decode(standby);  // ↳ Unmittelbar zu spät darf nichts gebunden werden.
        missed.Advance(late / Valley.ClockRate);  // ↳ Noch während der Schicht fehlt Zeit für den Rückweg.
        string free = Raw(missed);  // ↳ Auch eine versteckte Reservierung würde den Vergleich ändern.
        if (missed.QuoteStaff("enno", "harvest", bed).Code != "time" || missed.AssignStaff("enno", "harvest", bed).Ok || Raw(missed) != free)  // ↳ Angebot und Auftrag müssen übereinstimmen.
            run.Note("P0 Verspätete Ernte bindet Gerät", "Rückweg passt nicht mehr");  // ↳ Nur die zu späte Vergabe muss scheitern.
        v.Advance(early / Valley.ClockRate);  // ↳ Auf dem echten Hof rechtzeitig anweisen.
        Accept(v.AssignStaff("enno", "harvest", bed));  // ↳ Den Rückweg aus der Arbeit selbst entstehen lassen.
        var punctual = ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Gleiche Zusage ohne konkurrierenden eigenen Auftrag ausführen.
        punctual.Advance((end - punctual.F.Minutes) / Valley.ClockRate);  // ↳ Exakt bis zum Ende der geplanten Schicht.
        if (punctual.S.Lots is not [var timely] || punctual.FreeForSale(timely) != 1 || punctual.Employee("enno")!.Load != null || punctual.StaffTotals.Tasks != 1)  // ↳ Ohne weitere Belegung muss die kalkulierte Arbeitszeit reichen.
            run.Note("P0 Rückweg dauert länger als geplant", "Freie Ernteschere");  // ↳ Keine zusätzliche Bildzeit für den Abschluss gewähren.
        for (int i = 0; i < 600 && v.Employee("enno")!.Body.Work == 0; i++) v.Advance(.05 / Valley.ClockRate);  // ↳ Enno beginnt mit dem eingeplanten Werkzeug zu ernten.
        Accept(v.Order("harvest", v.By(other)!.At));  // ↳ Die eigene Ernte hat Vorrang an der Schere und verzögert die restliche Handarbeit.
        for (int i = 0; i < 100 && v.S.Lots.Count == 0; i++) v.Advance(.05 / Valley.ClockRate);  // ↳ Bis Enno seine einzige Charge aufgeladen hat.
        v.Cancel();  // ↳ Den eigenen Auftrag vor der zweiten Ernte aufgeben.
        v.Advance((end + .0001 - v.F.Minutes) / Valley.ClockRate);  // ↳ Die Schichtgrenze mit der laufenden Einlagerung überschreiten.
        v.Advance(.001 / Valley.ClockRate);  // ↳ Der Schichtabschluss hat die laufende Übergabe bereits geprüft.
        var unloading = ValleyStore.Encode(v);  // ↳ Unmittelbar vor der Freigabe sichern.
        if (v.S.Lots is not [var lot] || v.Employee("enno")!.Body.Jobs is not [{ Tool: "deliver" }])  // ↳ Ohne laufende Einlagerung wäre die Grenzprobe nicht aussagekräftig.
            return ["P0 Schichtprobe erreicht das planmäßige Ende nicht mit genau einer Ernte in Übergabe."];  // ↳ Keine Gegenprobe an einer leeren Auftragsliste ausführen.
        foreach (var farm in new[] { v, ValleyStore.Decode(unloading) })  // ↳ An der Grenze mit und ohne Laden gleich prüfen.
        {  // ↳ Jede Rekonstruktion muss dieselbe Charge und Karre behalten.
            run.V = farm;  // ↳ Den passenden Hof für die unabhängige Prüfung setzen.
            var w = farm.Employee("enno")!;  // ↳ Den Inhaber nach dem Laden neu ermitteln.
            Reservations(run); Goods(run);  // ↳ Gerät, Arbeit, Belegung und Bestand vergleichen.
            if (w.Until != end || w.Body.Jobs is not [{ Tool: "deliver" }] || w.Body.Work <= 0 ||  // ↳ Die Übergabe läuft bereits am planmäßigen Ende.
                w.Load is not [var id] || id != lot.Id || lot.Source != bed || farm.FindLot(id) != lot || farm.FreeForSale(lot) != 0 ||  // ↳ Die echte Beeternte bleibt gebunden.
                farm.WheelHolder != w || farm.LoadLimit != Valley.HandLimit || farm.Stock != 1) run.Note("P0 Ladung am Schichtende frei", "Einlagerung läuft");  // ↳ Erst nach der Arbeit freigeben.
            string busy = Raw(farm);  // ↳ Ein weiterer Auftrag oder eine Verlängerung darf die Übergabe nicht ändern.
            if (farm.AssignStaff("enno", "harvest", other).Ok || farm.Overtime("enno").Ok || Raw(farm) != busy) run.Note("P0 Schicht nachträglich verlängert", "Übergabe");  // ↳ Der auslaufende Dienst nimmt nichts Neues an.
            farm.Advance(2 / Valley.ClockRate);  // ↳ Den letzten Handgriff und das reguläre Abmelden abwarten.
            Reservations(run); Goods(run);  // ↳ Auch nach dem Weggang keine Doppelbelegung.
            if (w.OnDuty || w.Load != null || w.Body.Jobs.Count != 0 || farm.WheelHolder != null || farm.LoadLimit != Valley.BarrowLimit ||  // ↳ Die Karre steht dem Hof wieder zur Verfügung.
                farm.FindLot(lot.Id) != lot || farm.FreeForSale(lot) != 1 || farm.Stock != 1 || farm.StaffTotals.Tasks != 1 || !farm.F.Find(other)!.Ready ||  // ↳ Ein einziges Beet hat Ware geliefert.
                farm.Payroll is not [var slip] || slip != new WageSlip(1, "enno", 120, 6.68m, "Schicht") || farm.F.Money != cash - slip.Amount)  // ↳ Kein doppelter Lohn und keine Überstunde.
                run.Note("P0 Bilanz nach planmäßiger Schicht", "Lohn, Ernte oder Karre");  // ↳ Die Schlussbilanz getrennt von der Übergabe melden.
        }  // ↳ Ende beider Abläufe.
        if (!ValleyStore.Encode(v).SequenceEqual(ValleyStore.Encode(run.V))) run.Note("P0 Laden ändert Schichtabschluss", "Endstand");  // ↳ Auch die übrigen Reservierungen und Konten vergleichen.
        foreach (bool empty in new[] { true, false })  // ↳ Zwei falsche Übergaben in der angebrochenen Minute erzwingen.
        {  // ↳ Jeden Eingriff an einer frischen Kopie vornehmen.
            var test = new Trial(263, 0) { V = ValleyStore.Decode(unloading) };  // ↳ Unveränderte laufende Übergabe.
            var w = test.V.Employee("enno")!;  // ↳ Nur den Übergabeauftrag oder die Ladung verändern.
            if (empty) w.Load = null; else w.Body.Jobs[0] = w.Body.Jobs[0] with { Goal = test.V.Market.Door };  // ↳ Entweder fehlt die Ladung oder die Ernte geht zum falschen Ziel.
            Reservations(test);  // ↳ Unabhängig von der Speicherprüfung den Fehler erkennen.
            if (!test.Findings.Any(f => f.StartsWith("P0 Einlagerung ohne Ladung oder Haus ·"))) run.Note("P0 Übergabefehler übersehen", empty ? "leer" : "falscher Ort");  // ↳ Beide Schäden brauchen ihren eigenen Treffer.
        }  // ↳ Ende der Gegenproben.
        if (run.Findings.Count == 0) Console.WriteLine("OK SCHICHTENDE · letzte Ernte mit Rückweg, zu spät abgelehnt · Karre und Ware bis zur Einlagerung gebunden · Laden, ein Lohn und zwei Gegenproben");  // ↳ Nachweis für das reguläre Ende.
        return run.Findings;  // ↳ Die vorhandene Logikprüfung wertet alle Abweichungen aus.
    }  // ↳ Ende der planmäßigen Schicht.

    static List<string> TransferCases(byte[] initial)  // ↳ Eine zusammenhängende Gießfolge und einen getrennten Materialauftrag übergeben.
    {  // ↳ Kurz vor dem regulären Dienstende reicht die Zeit nur noch für das erste Beet.
        var notes = new List<string>();  // ↳ Jeder Zeitfall beginnt mit demselben Dienstplan.
        foreach (int remaining in new[] { 13, 30 })  // ↳ Die späte Ablehnung mit der rechtzeitigen Teilübergabe vergleichen.
        {  // ↳ Enno kann gießen, hat aber noch nicht die Stufe für Kompost.
            var v = ValleyStore.Decode(initial);  // ↳ Aus der Belegungsprobe sind zwei trockene Beete vorhanden.
            var w = v.Employee("enno")!;  // ↳ Enno ist bereits im Dienst.
            var third = v.F.Tiles[2];  // ↳ Das dritte Beet bekommt ausschließlich Kompost.
            third.Age = third.Ripening = 0;  // ↳ Die Erbse ist in diesem Versuch noch nicht erntereif.
            v.F.Items["compost"] = 1;  // ↳ Ein einziger Sack steht für den Hof bereit.
            v.Advance((w.Until - remaining - v.F.Minutes) / Valley.ClockRate);  // ↳ Die Restzeit ohne Änderung am Dienstplan erreichen.
            var trial = FarmFixtures.Reload(v);  // ↳ Den Zeitbedarf unabhängig von der Übergabe durch Einzelaufträge belegen.
            if (!trial.AssignStaff("enno", "water", v.F.Tiles[0].Id).Ok || trial.AssignStaff("enno", "water", v.F.Tiles[1].Id).Ok != (remaining == 30))  // ↳ Das erste Beet passt immer, das zweite nur früh genug.
                throw new InvalidOperationException("Gießübergabe · Zeitgrenze nicht erreicht");  // ↳ Die Gegenprobe darf nicht bereits am ersten Beet scheitern.
            if (!v.Area("water", new(1, 1), new(2, 1)).Ok || !v.Order("feed", v.By(third.Id)!.At).Ok || v.Player.Jobs.Count != 3)  // ↳ Je eine Randzelle der beiden Nachbarbeete wählen und einen Sack vormerken.
                throw new InvalidOperationException("Gießübergabe · Auftragskette fehlt");  // ↳ Die gemischte Folge ist Voraussetzung.
            var jobs = v.Player.Jobs.ToArray();  // ↳ Wasserziel, Reihenfolge und Materialauftrag als Original sichern.
            if (remaining == 13)  // ↳ Eine unvollständige Gießfolge darf auch beim zweiten Versuch nichts verändern.
            {  // ↳ Neben dem gespeicherten Arbeitsbeginn auch die laufende Revision prüfen.
                var before = ValleyStore.Encode(v); int revision = v.Revision;  // ↳ Der Stand enthält unter anderem Wasser, Lohn und Kompost.
                for (int attempt = 1; attempt <= 2; attempt++)  // ↳ Denselben Übergabebefehl zweimal aufrufen.
                    if (v.HandOver("enno").Ok || !v.Player.Jobs.SequenceEqual(jobs) || w.Body.Jobs.Count != 0 || v.CanHolder != null ||  // ↳ Alle drei Aufträge müssen bei der Hofperson verbleiben.
                        v.F.Items["compost"] != 1 || v.Revision != revision || !ValleyStore.Encode(v).SequenceEqual(before))  // ↳ Auch keine unsichtbare Änderung durch die erste vorläufige Zusage.
                        notes.Add($"P0 Abgelehnte Übergabe verändert den Hof · Versuch {attempt}");  // ↳ Die Wiederholung getrennt ausweisen.
            }  // ↳ Ende der Ablehnung.
            else if (!v.HandOver("enno").Ok || !w.Body.Jobs.SequenceEqual(jobs.Take(2)) || v.CanHolder != w ||  // ↳ Die ganze Gießfolge wechselt in eine Hand.
                !v.Player.Jobs.SequenceEqual(jobs.Skip(2)) || v.F.Items["compost"] != 1) notes.Add("P0 Teilübergabe verliert Materialauftrag");  // ↳ Den nicht übertragbaren Sack noch nicht verbrauchen.
            v = FarmFixtures.Reload(v); v.Advance(45 / Valley.ClockRate);  // ↳ Die jeweils verbliebene Arbeit nach dem Laden ausführen.
            if (v.Busy || v.F.Items["compost"] != 0 || !v.F.Find(third.Id)!.Feed || !v.F.Tiles.Take(2).All(t => v.Game.Wet(t)) ||  // ↳ Zwei nasse Beete und genau ein Sack am dritten Beet.
                v.StaffTotals.Tasks != (remaining == 13 ? 0 : 2)) notes.Add($"P0 Arbeitskette nach Übergabe unvollständig · {remaining} Minuten");  // ↳ Die Zuständigkeit nach dem Laden nicht wechseln.
        }  // ↳ Ende des Zeitvergleichs.
        if (notes.Count == 0) Console.WriteLine("OK GIESSÜBERGABE · zwei Randzellen, gemischter Auftrag, zweimal folgenlos abgelehnt, rechtzeitig beide Gießaufträge übertragen, ein Sack am dritten Beet");  // ↳ Beide Zeitfälle getrennt vom Materialkonflikt belegen.
        return notes;  // ↳ Den gemeinsamen Prüflauf über das Ergebnis entscheiden lassen.
    }  // ↳ Ende der Übergabeprobe.

    static List<string> CompostCases(byte[] initial)  // ↳ Kompost zwischen manueller Teilfläche und Personal aufteilen.
    {  // ↳ Zwei Aufträge auf getrennten Beeten brauchen zwei Säcke.
        var run = new Trial(263, 0) { Day = 1, Last = "Teilfläche", V = ValleyStore.Decode(initial) };  // ↳ Die beiden Kräfte haben noch keine Aufträge.
        var v = run.V;  // ↳ Tomke übernimmt das zweite Beet, die Hofperson das erste.
        var a = v.F.Tiles[0]; var b = v.F.Tiles[1];  // ↳ Die beiden Nachbarflächen getrennt beobachten.
        b.Weed = true; v.F.Items["compost"] = 2;  // ↳ Neben dem Düngen könnte eine zweite Kraft jäten.
        var third = v.F.Tiles[2];  // ↳ Ein freies Kontrollbeet trennt den Materialmangel von einer belegten Fläche.
        third.Age = third.Ripening = 0;  // ↳ Vor der Reife wäre dort Düngen möglich.
        int weed = 1 << Array.IndexOf(Valley.StaffTools, "weed");  // ↳ Nur diese Aufgabe automatisch wählen lassen.
        if (!v.SetDuties("enno", weed, true).Ok || !v.AssignStaff("tomke", "feed", b.Id).Ok ||  // ↳ Tomke reserviert einen Sack am zweiten Ziel.
            !v.Area("feed", new(1, 1), new(2, 1)).Ok || v.Player.Jobs is not [{Tool:"feed"} own] || own.Id != a.Id)  // ↳ Die überlappende Auswahl darf nur das freie Beet aufnehmen.
            throw new InvalidOperationException("Teilfläche · Kompostaufträge nicht getrennt");  // ↳ Die echte Teilannahme ist Voraussetzung.
        Reservations(run);  // ↳ Zwei Säcke für zwei Beteiligte sind zulässig.
        var before = ValleyStore.Encode(v);  // ↳ Beide Ziele und der gemeinsame Vorrat müssen sich speichern lassen.
        if (v.Area("feed", new(2, 1), new(1, 1)).Ok || !before.SequenceEqual(ValleyStore.Encode(v))) run.Note("P0 Teilfläche doppelt geplant", "Umgekehrte Auswahl");  // ↳ Beim zweiten Ziehen bleibt alles belegt.
        if (v.Order("feed", v.By(third.Id)!.At).Ok || v.QuoteStaff("tomke", "feed", third.Id).Code != "compost" || !before.SequenceEqual(ValleyStore.Encode(v)))  // ↳ Keiner darf einen dritten Sack auf dem freien Beet einsetzen.
            run.Note("P0 Kompost doppelt zugesagt", "Freies Kontrollbeet");  // ↳ Eine Ablehnung wegen belegter Fläche reicht hier nicht.
        var damaged = new Trial(263, 0) { V = ValleyStore.Decode(before) };  // ↳ Für die Gegenprobe ausschließlich die Kopie ändern.
        damaged.V.F.Items["compost"] = 1;  // ↳ Bei einzeln gültigen Aufträgen fehlt in Summe genau ein Sack.
        Reservations(damaged);  // ↳ Der laufende Prüfer muss den Konflikt vor einer Speicherung erkennen.
        if (!damaged.Findings.Any(f => f.StartsWith("P0 Kompost doppelt verplant ·"))) run.Note("P0 Materialprüfung übersieht Fehler", "Kompost");  // ↳ Nicht auf eine andere Warnung verlassen.
        foreach (bool loading in new[] { false, true })  // ↳ Schreib- und Leseregel jeweils mit einer frischen Kopie prüfen.
        {  // ↳ Kein fremdes Speicherformat bauen.
            var copy = ValleyStore.Decode(before); copy.F.Items["compost"] = 1;  // ↳ Nur die Menge ändern.
            try  // ↳ Die erwartete Ablehnung muss den Materialgrund nennen.
            {  // ↳ Zum Lesen direkt die gemeinsame Prüfung der entpackten Daten ansteuern.
                if (loading) SnapshotRules.Validate(copy.S, loading: true); else ValleyStore.Encode(copy);  // ↳ Der echte Schreiber und der Leser prüfen dieselbe Reservierung.
                run.Note("P0 Kompostüberbuchung akzeptiert", loading ? "Laden" : "Speichern");  // ↳ Den fehlerhaften Pfad melden.
            }  // ↳ Ende des angegriffenen Stands.
            catch (InvalidDataException e) when (e.Message.Contains("Kompostvormerkung")) { }  // ↳ Nur der konkrete Schutz zählt.
        }  // ↳ Ende der Gegenproben.
        run.V = v = ValleyStore.Decode(before);  // ↳ Die echte Arbeit am unveränderten Stand fortsetzen.
        void NextChoice() => v.Advance((5.1 - v.F.Minutes % 5) / Valley.ClockRate);  // ↳ Die nächste automatische Auswahl erreichen.
        NextChoice();  // ↳ Beide Teilflächen sind noch in Arbeit.
        if (v.Employee("enno")!.Body.Jobs.Count != 0 || v.F.Items["compost"] + (v.F.Find(a.Id)!.Feed ? 1 : 0) != 2) run.Note("P0 Personal greift auf belegte Teilfläche zu", "Vor Freigabe");  // ↳ Nur der eigene Auftrag darf schon einen Sack verbraucht haben.
        if (!v.StopStaff("tomke").Ok) throw new InvalidOperationException("Teilfläche · Abbruch fehlt");  // ↳ Den zweiten Sack und das zweite Ziel gemeinsam freigeben.
        if (!v.QuoteStaff("tomke", "feed", third.Id).Ok) run.Note("P0 Sack bleibt nach Abbruch belegt", "Freies Kontrollbeet");  // ↳ Nach dem Abbruch ist der letzte Sack sofort wieder verfügbar.
        NextChoice(); Reservations(run);  // ↳ Jetzt kann Enno genau dieses Beet wählen.
        if (v.StaffHolder("weed", b.Id)?.Key != "enno" || v.Order("feed", v.By(b.Id)!.At).Ok) run.Note("P0 Neuvergabe missachtet Teilfläche", "Enno statt Tomke");  // ↳ Derselbe Platz ist wieder gebunden.
        v.Advance(45 / Valley.ClockRate);  // ↳ Beide verbliebenen Arbeiten abschließen.
        if (!v.F.Find(a.Id)!.Feed || v.F.Find(b.Id)!.Feed || v.F.Find(b.Id)!.Weed || v.F.Items["compost"] != 1)  // ↳ Nur der eigene Auftrag verbraucht Kompost, Enno jätet das zweite Beet.
            run.Note("P0 Teilfläche falsch abgerechnet", "Abbruch verbraucht Kompost");  // ↳ Der zweite Sack darf nicht verschwinden.
        if (run.Findings.Count == 0) Console.WriteLine("OK TEILFLÄCHE · zwei Säcke geteilt, Wiederholung, Überbelegung im laufenden Hof und in beiden Speicherprüfungen erkannt, Abbruch und automatische Neuvergabe");  // ↳ Eigener Marker für das Material.
        return run.Findings;  // ↳ Das Prüfergebnis zusammentragen.
    }  // ↳ Ende der Materialprobe.

    static List<string> CanCases(byte[] initial)  // ↳ Lässt Handarbeit und eine trockene Fläche auf eine bereits verwendete Kanne treffen.
    {  // ↳ Beginn der Gießprobe.
        var run = new Trial(263, 0) { Day = 1, Last = "Gießregel", V = ValleyStore.Decode(initial) };  // ↳ Verwendet die beiden trockenen Beete und die laufende Schicht.
        var v = run.V;  // ↳ Beginnt mit einem eigenen Hofzustand.
        int first = v.F.Tiles[0].Id, second = v.F.Tiles[1].Id;  // ↳ Trennt die Kanne vom jeweiligen Arbeitsziel.
        var own = ValleyStore.Decode(initial);  // ↳ Erzeugt den eigenen Auftrag auf einem zweiten gültigen Stand.
        if (!own.Order("water", own.By(first)!.At).Ok || !v.AssignStaff("tomke", "water", second).Ok)  // ↳ Ohne Konkurrenz sind beide Aufträge einzeln zulässig.
            throw new InvalidOperationException("Gießprobe · Aufträge einzeln abgewiesen");  // ↳ Stellt die Vorbedingungen der Gegenprobe sicher.
        var worker = v.Employee("tomke")!.Body;  // ↳ Wartet bis nach dem Füllen und dem Weg zum Beet.
        for (int i = 0; i < 1200 && !(worker.Jobs.FirstOrDefault()?.Tool == "water" && worker.Work > 0); i++) v.Advance(.05 / Valley.ClockRate);  // ↳ Unterbricht direkt während der Arbeit.
        if (worker.Work == 0 || worker.Jobs[0].Tool != "water" || !v.AddRule("dry", 50, 1, "auto").Ok || v.CheckRules() != 1 ||  // ↳ Die Regel zielt bei gleicher Trockenheit auf das erste Beet.
            v.RuleOffers is not [{ Action: "water" } offer] || offer.Site != first || v.Busy)  // ↳ Ohne freie Kanne darf nur ein Vorschlag entstehen.
            throw new InvalidOperationException("Gießprobe · Regelvorschlag fehlt");  // ↳ Kein Erfolg ohne echte Konkurrenz.
        var before = ValleyStore.Encode(v);  // ↳ Sichert die begonnene Arbeit und den noch offenen Vorschlag.
        run.V = v = ValleyStore.Decode(before);  // ↳ Setzt einen realen, unbeschädigten Spielstand fort.
        var action = v.ActionsAt(first).Single(a => a.Key == "water");  // ↳ Fragt die Freigabe am Beet wie das Spiel ab.
        var advice = v.ConsultBed(first);  // ↳ Prüft die Sperre auch im Pflanzenrat.
        var hand = v.Perform(first, "water");  // ↳ Versucht, selbst auf dem noch freien Beet zu gießen.
        var rule = v.ConfirmRuleOffer("water", first);  // ↳ Auch die manuelle Bestätigung darf keine zweite Kanne benutzen.
        if (hand.Ok || rule.Ok || !hand.Message.Contains("Gießkanne") || !hand.Message.Contains(v.Employee("tomke")!.Name) ||  // ↳ Der Grund muss die zuständige Person nennen.
            action.Ready || action.Reason != hand.Message || advice?.Block != hand.Message ||  // ↳ Die Vorschauen nennen denselben Grund wie der tatsächliche Versuch.
            rule.Message != hand.Message || !before.SequenceEqual(ValleyStore.Encode(v))) run.Note("P0 Kanne trotz Dienst übernommen", "Hand oder Regel");  // ↳ Beide Ablehnungen erhalten den Vorschlag und die laufende Arbeit.
        foreach (bool loading in new[] { false, true })  // ↳ Prüft die gleiche unmögliche Kombination beim Sichern und Laden.
        {  // ↳ Beginn der Gegenprobe.
            var bad = new Trial(263, 0) { V = ValleyStore.Decode(before) };  // ↳ Hält den ursprünglichen Hof unverändert.
            bad.V.Player.Jobs.Add(own.Player.Jobs.Single());  // ↳ Kombiniert zwei einzeln zulässige Aufträge auf getrennten Beeten.
            Reservations(bad);  // ↳ Die unabhängige Zählung muss die Doppelvergabe erkennen.
            if (!bad.Findings.Any(f => f.StartsWith("P0 Gießkanne doppelt vergeben ·"))) run.Note("P0 Doppelbelegung übersehen", "Hand und Personal");  // ↳ Prüft den konkreten Fehler.
            try  // ↳ Nur eine Ablehnung wegen der Kanne zählt.
            {  // ↳ Beginn der Speicherprüfung.
                if (loading) SnapshotRules.Validate(bad.V.S, loading: true); else ValleyStore.Encode(bad.V);  // ↳ Benutzt die beiden Zustandsprüfungen des Spiels.
                run.Note("P0 Doppelte Gießkanne akzeptiert", loading ? "Laden" : "Speichern");  // ↳ Meldet jede unerlaubte Kombination einzeln.
            }  // ↳ Ende der Speicherprüfung.
            catch (InvalidDataException e) when (e.Message.Contains("Gießkanne")) { }  // ↳ Andere Schäden müssen sichtbar bleiben.
        }  // ↳ Ende der Gegenprobe.
        var water = v.S.Water;  // ↳ Die beim Brunnen gefüllte Kanne bleibt nach Abbruch am Hof.
        var forecast = water.Preview(v.F.Find(first)!, null, null);  // ↳ Vergleicht den eigenen Auftrag mit einer einmaligen Wassergabe.
        decimal total = water.Total;  // ↳ Die Schicht darf das Wasser vor Arbeitsende noch nicht verbraucht haben.
        if (!v.StopStaff("tomke").Ok || !v.ActionsAt(first).Single(a => a.Key == "water").Ready ||  // ↳ Der Handgriff steht nach dem Stopp wieder bereit.
            !v.ConfirmRuleOffer("water", first).Ok || v.ConfirmRuleOffer("water", first).Ok ||  // ↳ Erst nach dem Abbruch darf eine Bestätigung greifen.
            v.QuoteStaff("enno", "water", second).Code != "can") run.Note("P0 Gießkanne nach Abbruch falsch vergeben", "Regel und Schicht");  // ↳ Diesmal sperrt der eigene Auftrag die andere Person.
        run.V = v = FarmFixtures.Reload(v);  // ↳ Prüft nun den gültigen eigenen Auftrag ohne konkurrierende Schicht.
        for (int i = 0; i < 1200 && v.Busy; i++) v.Advance(.05 / Valley.ClockRate);  // ↳ Wartet auf den vollständigen Abschluss.
        Reservations(run);  // ↳ Kontrolliert die endgültige Freigabe.
        if (v.Busy || v.CanUse != "frei" || v.RuleOffers.Count != 0 || v.S.Water.Total != total + forecast.Given ||  // ↳ Keine zweite Buchung durch wiederholte Bestätigung.
            v.S.Water.Can != forecast.CanAfter || v.S.Water.Well != forecast.WellAfter || v.F.Find(first)!.Soil.ExactMoisture != forecast.After ||  // ↳ Prüft Entnahme, Vorrat und erreichte Feuchte.
            v.F.Find(second)!.Soil.Moisture != 10 || !v.QuoteStaff("enno", "water", second).Ok) run.Note("P0 Gießbilanz nach Abbruch", "Schicht und Regel");  // ↳ Das zweite Beet bleibt trocken und steht wieder zur Verfügung.
        if (run.Findings.Count == 0) Console.WriteLine("OK GIESSWECHSEL · Hand und Regel bei laufendem Gießdienst gesperrt, Doppelbelegung abgewiesen, nach Abbruch einmal gegossen");  // ↳ Kennzeichnet die vollständige Probe.
        return run.Findings;  // ↳ Gibt Fehler an den gemeinsamen Prüflauf weiter.
    }  // ↳ Ende der Gießprobe.

    static List<string> ReservationCases()  // ↳ Prüft konkurrierende Aufträge mit echten Befehlen und gezielt beschädigten Kopien.
    {  // ↳ Beginn der Gegenprobe.
        var run = new Trial(263, 0) { Day = 1, Last = "Vergabe" };  // ↳ Verwendet einen eigenen Hof für zwei Aushilfen.
        var v = run.V;  // ↳ Arbeitet bis zum Laden am ursprünglichen Hof.
        v.F.Money = 300;  // ↳ Deckt Karre und beide Schichten.
        void Accept(Result result)  // ↳ Ein fehlgeschlagener Aufbau darf den Prüffall nicht still überspringen.
        {  // ↳ Beginn der Befehlsprüfung.
            if (!result.Ok) throw new InvalidOperationException("Belegungsprobe · " + result.Message);  // ↳ Gibt bei Ablehnung den Grund aus dem Spiel aus.
        }  // ↳ Ende der Befehlsprüfung.
        void Wait(Func<bool> waiting)  // ↳ Wartet höchstens sechs Spielstunden.
        {  // ↳ Beginn des begrenzten Zeitfortschritts.
            for (int i = 0; i < 360 && waiting(); i++) v.Advance(1 / Valley.ClockRate);  // ↳ Geht je Schritt eine Spielminute weiter.
            if (waiting()) throw new InvalidOperationException("Belegungsprobe · Auftrag oder Schicht hängt");  // ↳ Meldet einen ausbleibenden Übergang.
        }  // ↳ Ende des Zeitfortschritts.
        Accept(v.BuyBarrow());  // ↳ Kauft das einzige Fahrzeug vor Beginn der Arbeit.
        for (int x = 0; x < 6; x += 2) Accept(v.Order("hoe", new(x, 0)));  // ↳ Legt drei getrennte Beete an.
        Wait(() => v.Busy);  // ↳ Wartet auf alle drei Flächen.
        var beds = v.F.Tiles.ToArray();  // ↳ Hält die drei Ziele für den späteren Vergleich fest.
        v.F.Seeds["pea"]++;  // ↳ Legt eine Portion Erbsensaat für das dritte Beet bereit.
        foreach (var bed in beds) Accept(v.Order("sow", v.By(bed.Id)!.At, bed == beds[2] ? "pea" : "radish"));  // ↳ Erbsen lassen sich ernten oder zur Saatgewinnung nutzen.
        Wait(() => v.Busy);  // ↳ Wartet auf den Abschluss der Aussaat.
        beds[0].Soil.Moisture = beds[1].Soil.Moisture = 10;  // ↳ Schafft zwei unabhängige Gießaufträge.
        beds[2].Age = beds[2].Definition.Days;  // ↳ Macht das dritte Beet erntereif.
        beds[2].Ripening = 2;  // ↳ Simuliert zwei weitere Nächte für die Saatreife.
        foreach (var key in new[] { "enno", "tomke" })  // ↳ Teilt zwei Personen ohne automatische Arbeitswahl ein.
        {  // ↳ Beginn der Dienstplanung.
            Accept(v.Engage(key, Contract.Aushilfe));  // ↳ Schließt den Vertrag ab.
            Accept(v.SetDuties(key, v.Employee(key)!.Duties, false));  // ↳ Behält die Qualifikation und plant von Hand.
            Accept(v.BookShift(key, v.F.Day, 300, 180));  // ↳ Bucht drei Stunden Dienst.
        }  // ↳ Ende der Dienstplanung.
        v.F.Minutes = v.Employee("enno")!.Booked!.Start + 1.25;  // ↳ Simuliert einen Zeitsprung bis kurz nach dem vorgesehenen Dienstbeginn.
        v.Advance(.05 / Valley.ClockRate);  // ↳ Löst die verspätete Lohnbuchung mitten in der Spielminute aus.
        if (v.Crew.Any(w => !w.OnDuty || w.From != Math.Ceiling(v.F.Minutes))) run.Note("P0 Verspäteter Dienstbeginn", "Angebrochene Minute");  // ↳ Prüft die aufgerundete Startminute des verkürzten Dienstes.
        Reservations(run);  // ↳ Eine volle Minute bis zum abgerechneten Beginn ist hier nicht erforderlich.
        v.Advance(1 / Valley.ClockRate);  // ↳ Plant die eigentlichen Aufträge erst nach dem abgerechneten Beginn.
        decimal cash = v.F.Money, water = v.S.Water.Can;  // ↳ Merkt die tatsächlichen Bestände vor dem Verteilen.
        var start = v;  // ↳ Bewahrt den Hof vor der ersten Reservierung für die bisherigen Gegenproben auf.
        var initial = ValleyStore.Encode(start);  // ↳ Dienstbeginn vor der ersten Vergabe sichern.
        run.V = v = ValleyStore.Decode(initial);  // ↳ Ändert die Zuständigkeit nur auf einer Kopie.
        run.Findings.AddRange(TransferCases(initial));  // ↳ Die Übergabe vor und nach der Grenze für den ganzen Gießweg prüfen.
        run.Findings.AddRange(CanCases(initial));  // ↳ Prüft Handarbeit und Regel während einer laufenden Gießschicht.
        run.Findings.AddRange(CompostCases(initial));  // ↳ Verteilte Flächen und gemeinsamen Materialbestand prüfen.
        run.Findings.AddRange(PlannedReturn());  // ↳ Das planmäßige Schichtende separat vom Heimschicken testen.
        run.Findings.AddRange(ReturnCases(initial));  // ↳ Zwei getrennte Abläufe starten mit denselben drei Beeten und zwei bezahlten Schichten.
        int watering = 1 << Array.IndexOf(Valley.StaffTools, "water");  // ↳ Beschränkt die automatische Auswahl auf die beiden trockenen Beete.
        run.Last = "Zuständigkeit";  // ↳ Trennt die Auswahl nach Aufgabenfeld von der direkten Vergabe im Befund.
        Accept(v.SetDuties("tomke", 0, true));  // ↳ Tomke ist selbstständig, aber für kein Aufgabenfeld eingeteilt.
        Accept(v.SetDuties("enno", watering, false));  // ↳ Enno ist fürs Gießen eingeteilt, wartet aber auf eine Zuteilung.
        run.V = v = ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Verwendet die tatsächlich geladenen Einstellungen bei der nächsten Auswahl.
        v.Advance((5.1 - v.F.Minutes % 5) / Valley.ClockRate);  // ↳ Überschreitet die nächste automatische Vergabe um eine Zehntelminute.
        if (v.Crew.Any(w => w.Body.Jobs.Count != 0) || v.CanHolder != null || v.S.Water.Can != water)  // ↳ Weder das Aufgabenfeld allein noch die selbstständige Arbeitsweise reicht zum Gießen.
            run.Note("P0 Ungewollte Selbstvergabe", "Gießdienst ohne Freigabe");  // ↳ Meldet eine vorzeitige Reservierung oder einen Wasserverbrauch.
        Accept(v.AssignStaff("tomke", "water", beds[0].Id));  // ↳ Die qualifizierte Tomke darf trotz fehlender automatischer Zuständigkeit direkt gießen.
        Accept(v.SetDuties("enno", watering, true));  // ↳ Erlaubt Enno die selbstständige Auswahl, ohne Tomkes Auftrag zu ändern.
        run.V = v = ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Eine manuelle Vergabe außerhalb der Zuständigkeit muss gültig bleiben.
        Reservations(run);  // ↳ Zählt auch die manuelle Belegung und prüft die Qualifikation unabhängig von der Aufgabenmaske.
        foreach (var (site, reason) in new[] { (beds[0].Id, "taken"), (beds[1].Id, "can") })  // ↳ Am ersten Beet fehlt das freie Ziel, am zweiten ausschließlich die Kanne.
        {  // ↳ Vergleicht für beide Sperrgründe Vorschau und tatsächliche Ablehnung.
            string state = Raw(v);  // ↳ Bezieht sämtliche Auftragslisten, Vorräte und Wege vor dem Versuch ein.
            var quote = v.QuoteStaff("enno", "water", site);  // ↳ Fragt nach dem konkreten Hindernis für Enno.
            var refused = v.AssignStaff("enno", "water", site);  // ↳ Versucht die konkurrierende Vergabe auch bei gesperrter Vorschau.
            if (quote.Ok || quote.Code != reason || refused.Ok || refused.Message != quote.Reason || Raw(v) != state)  // ↳ Verlangt denselben Grund und einen unveränderten Hof.
                run.Note("P0 Konkurrenz nach Aufgabenwechsel", reason);  // ↳ Unterscheidet eine doppelte Beetvergabe von einer zweiten Kanne.
        }  // ↳ Ende der konkurrierenden Versuche.
        Accept(v.StopStaff("tomke"));  // ↳ Gibt Beet und Kanne vor Arbeitsbeginn frei.
        v.Advance((5.1 - v.F.Minutes % 5) / Valley.ClockRate);  // ↳ Lässt Enno bei der nächsten Auswahl selbst einen freien Auftrag übernehmen.
        if (v.CanHolder?.Key != "enno" || v.Employee("enno")!.Body.Jobs.Count(j => j.Tool == "water") != 1)  // ↳ Ein möglicher Gang zum Brunnen ist kein zweiter Gießauftrag.
            run.Note("P0 Fehlende Selbstvergabe", "Enno nach Freigabe der Kanne");  // ↳ Erkennt eine weiterhin blockierte oder wirkungslose Zuständigkeit.
        Reservations(run);  // ↳ Die erneut vergebene Kanne darf genau einer Person gehören.
        run.V = v = start;  // ↳ Führt die bisherigen Gegenproben mit ihrem unveränderten Ausgangsstand aus.
        run.Last = "Vergabe";  // ↳ Ordnet folgende Befunde wieder der ursprünglichen Schicht zu.
        Accept(v.AssignStaff("tomke", "water", beds[0].Id));  // ↳ Reserviert das erste Beet und die Kanne.
        string before = Raw(v);  // ↳ Erfasst den Hof vor der Konkurrenz um Ziel und Werkzeug.
        if (v.AssignStaff("enno", "water", beds[0].Id).Ok || Raw(v) != before || v.AssignStaff("enno", "water", beds[1].Id).Ok || Raw(v) != before)  // ↳ Am zweiten Beet ist nur noch die Kanne belegt.
            run.Note("P0 Ablehnung hinterlässt Belegung", "Gießauftrag");  // ↳ Meldet jede unerwartete Änderung an Auftragslisten oder Beständen.
        Accept(v.AssignStaff("tomke", "water", beds[1].Id));  // ↳ Dieselbe Person darf die Kanne zweimal nacheinander einsetzen.
        Accept(v.AssignStaff("enno", "harvest", beds[2].Id));  // ↳ Belegt gleichzeitig die Schubkarre am dritten Beet.
        Reservations(run);  // ↳ Verlangt einen widerspruchsfreien Ausgangsstand.
        var saved = ValleyStore.Encode(v);  // ↳ Sichert die Verteilung vor dem ersten Arbeitsschritt.
        void Fault(string kind, Action<Valley, Worker, Worker> change)  // ↳ Jede Gegenprobe erhält einen eigenen geladenen Hof.
        {  // ↳ Beginn der isolierten Fehlereinfügung.
            var test = new Trial(263, 0) { V = ValleyStore.Decode(saved) };  // ↳ Lädt den gültigen Stand unabhängig von anderen Gegenproben.
            change(test.V, test.V.Employee("tomke")!, test.V.Employee("enno")!);  // ↳ Ändert nur die Kopie.
            Reservations(test);  // ↳ Verzichtet nach dem Eingriff bewusst auf die Speicherprüfung.
            if (!test.Findings.Any(f => f.StartsWith("P0 " + kind + " ·"))) run.Note("P0 Belegungsprüfung übersieht Fehler", kind);  // ↳ Erwartet genau die betroffene Regel.
        }  // ↳ Ende der isolierten Fehlereinfügung.
        Fault("Arbeitsziel doppelt vergeben", (farm, _, b) => farm.Player.Jobs.Add(new("save_seed", b.Body.Jobs[0].Goal, beds[2].Id, "pea")));  // ↳ Plant eigene Saatgewinnung und Ennos Ernte am selben reifen Erbsenbeet.
        Fault("Belegung ohne gültigen Dienst", (farm, a, _) => a.From = (int)Math.Ceiling(farm.F.Minutes) + 1);  // ↳ Verschiebt den Dienst über die zulässige Rundung hinaus in die Zukunft.
        Fault("Person doppelt im Dienst", (farm, a, _) => farm.S.Staff!.Crew.Add(a));  // ↳ Trägt dieselbe Person zweimal ein.
        Fault("Belegung ohne gültigen Dienst", (_, a, _) => a.Until = 0);  // ↳ Lässt die Aufträge nach Dienstende liegen.
        Fault("Auftrag ohne Qualifikation", (_, a, _) => a.Skill["care"] = 0);  // ↳ Entzieht die erforderliche Pflegestufe.
        Fault("Arbeitsziel doppelt vergeben", (farm, a, _) => farm.Player.Jobs.Add(a.Body.Jobs[0] with { Tool = "weed" }));  // ↳ Plant eine andere Tätigkeit am bereits belegten Beet ein.
        Fault("Gießkanne doppelt vergeben", (farm, _, b) => b.Body.Jobs.Add(new("fill", farm.Well.Door, farm.Well.Id)));  // ↳ Plant das Füllen parallel zum Gießen.
        Fault("Schubkarre doppelt vergeben", (_, a, _) => a.Wheel = true);  // ↳ Gibt die bereits vergebene Karre ein zweites Mal aus.
        Fault("Schubkarre ohne berechtigten Transport", (farm, _, _) => farm.S.Barrow = false);  // ↳ Entfernt das Fahrzeug bei aktiver Belegung.
        run.V = v = ValleyStore.Decode(saved);  // ↳ Setzt die Probe am unveränderten Speicherstand fort.
        run.Last = "Laden";  // ↳ Ordnet mögliche Befunde dem Laden zu.
        Reservations(run);  // ↳ Zählt die aus dem Spielstand wiederhergestellten Reservierungen.
        if (!v.Employee("enno")!.Wheel || v.Employee("tomke")!.Body.Jobs.Count != 2) run.Note("P0 Belegung nach Laden verloren", "Karre oder Gießaufträge");  // ↳ Prüft auch den Verlust einer wirksamen Belegung.
        Accept(v.StopStaff("tomke"));  // ↳ Gibt beide Beete und die Kanne vor Beginn frei.
        Accept(v.StopStaff("enno"));  // ↳ Gibt die Schubkarre vor der Ernte frei.
        Accept(v.AssignStaff("enno", "water", beds[0].Id));  // ↳ Überträgt das freigegebene Ziel samt Kanne.
        run.Last = "Umplanung";  // ↳ Ordnet mögliche Befunde der Neuvergabe zu.
        Reservations(run);  // ↳ Prüft die Freigabe und erneute Vergabe.
        Accept(v.SendHome("enno"));  // ↳ Beendet die Schicht vor dem ersten Gießschritt.
        Wait(() => v.Employee("enno")!.OnDuty);  // ↳ Wartet auf die tatsächliche Abmeldung.
        Accept(v.AssignStaff("tomke", "water", beds[0].Id));  // ↳ Übernimmt dasselbe Beet nach Ennos Schicht.
        run.Last = "Schichtwechsel";  // ↳ Ordnet mögliche Befunde der Übergabe zu.
        Reservations(run);  // ↳ Prüft den neuen Inhaber nach dem Dienstende.
        if (v.F.Money != cash || v.S.Water.Can != water || v.Stock != 0 || v.Payroll.Count != 2 || v.Crew.Any(w => w.Wheel))  // ↳ Vergleicht Kasse, Wasser, Ernte, Löhne und Karre unabhängig von der Anzeige.
            run.Note("P0 Bilanz nach Umplanung", "Auftrag vor Arbeitsbeginn abgebrochen");  // ↳ Meldet unberechtigten Verbrauch und hängen gebliebene Reservierungen.
        return run.Findings;  // ↳ Gibt sämtliche Befunde an Kurzprüfung und ausführlichen Logiklauf weiter.
    }  // ↳ Ende der Gegenprobe.

    static void Integrity(Trial run)  // ↳ Definiert die Aktion Integrity
    {  // ↳ Beginn von Integrity
        var v = run.V;  // ↳ Initialisiert v mit run.V
        Goods(run);  // ↳ Ruft Goods mit run auf
        Duties(run);  // ↳ Ruft Duties mit run auf
        Reservations(run);  // ↳ Zählt alle wirksamen Belegungen nach diesem Schritt.
        HashSet<int> dates=[];  // ↳ Ein Hausbeleg darf nicht gleichzeitig zwei Zusagen gehören.
        foreach (var d in v.Contracts)  // ↳ Auch spätere Verträge gehören zur unabhängigen Prüfung.
        {  // ↳ Beginn der Vertragsprüfung.
            var identity=(d.Signed,d.Signed+(d.Schedule.Start??3));  // ↳ Der erste feste Abholabend bleibt über Teilzahlungen hinweg eindeutig.
            for(int slot=0;slot<d.Schedule.Count-(d.Notice?.Released??0);slot++)if(!dates.Add(identity.Item2+slot*d.Schedule.Every))run.Note("P0 Doppelte Hausabholung",d.K);  // ↳ Prüft jeden Abend aller noch wirksamen Zusagen.
            var terms = (d.Buyer, d.K, d.Units, d.Grade, d.Price, d.Penalty, d.Bonus, d.Schedule, d.Rate, d.AllowPartial);  // ↳ Vergleicht Laufzeit und Preisgrundlage über alle Prüfungsschritte hinweg.
            int settled = d.Done + d.Missed;  // ↳ Initialisiert settled mit d.Done + d.Missed
            if (run.Deals.TryGetValue(identity,out var seen))  // ↳ Vergleicht dieselbe Vereinbarung auch nach einer zwischenzeitlichen Fremdabholung.
            {  // ↳ Beginn von Bedingung run.Deal is { } seen && seen…
                if (seen.Terms != terms) run.Note("P0 Vertragsbedingungen verändert", $"{seen.Terms} → {terms}");  // ↳ Ruft run.Note auf, falls seen.Terms != terms
                if (settled < seen.Settled) run.Note("P0 Vertragslieferung zurückgesetzt", $"{seen.Settled} → {settled}");  // ↳ Ruft run.Note auf, falls settled < seen.Settled
            }  // ↳ Ende von Bedingung run.Deal is { } seen && seen…
            int first = d.Signed + (d.Schedule.Start ?? 3);  // ↳ Den Vorlauf oder die drei Tage des Altvertrags unabhängig nachrechnen.
            if (!d.Schedule.Valid || d.Cycle != d.Rate?.Cycle || settled >= d.Schedule.Count || d.Next != first + settled * d.Schedule.Every)  // ↳ Zusage, Preisbeleg und nächste Fälligkeit müssen übereinstimmen.
                run.Note("P0 Liefertermin nicht genau einmal abgerechnet", $"Termin Tag {d.Next} nach {settled} Abrechnungen seit Tag {d.Signed}");  // ↳ Ruft run.Note auf
            if (d.AllowPartial)  // ↳ Den Stückpreis und die fällige Strafe unabhängig von der Buchungsroutine nachrechnen.
            {  // ↳ Jede verstrichene Abholung erhält genau einen Nachweis.
                if (d.Rate?.AllowPartial!=true || (d.Pickups?.Count??0)!=settled) run.Note("P0 Unbelegte Teilabholung", d.K);  // ↳ Die Wahl ist an den Preisbeleg gebunden.
                int filled=0;  // ↳ Bezahlte Teile zählen nicht für den Erfüllungsbonus.
                for (int i=0;i<settled&&i<(d.Pickups?.Count??0);i++)  // ↳ Jeden Termin ab Vertragsbeginn neu bestimmen.
                {  // ↳ Anfang der einzelnen Prüfung.
                    var slip=d.Pickups![i];int date=first+i*d.Schedule.Every;  // ↳ Jeden Teilbeleg vom ersten vereinbarten Abend aus nachzählen.
                    if (slip.Day!=date||slip.Before is not {} start) { run.Note("P0 Teilbeleg ohne Ausgangslage", d.K);continue; }  // ↳ Ein fehlender oder vertauschter Termin ist kein regulärer Ausfall.
                    bool blocked=d.LimitedDays?.Contains(date)==true;  // ↳ Technische Ausfälle kosten keine Strafe.
                    int quantity=blocked||start.Offered<(d.Schedule.PartialFrom??1)?0:start.Offered;  // ↳ Unterhalb der vereinbarten Schwelle bleibt alles im Haus, auch bei freier Kasse.
                    decimal fee=blocked||quantity==d.Units?0:Math.Min(start.Cash,d.Penalty);  // ↳ Vom neu gebuchten Erlös darf keine Strafe abgehen.
                    if (quantity==d.Units) filled++;  // ↳ Jede vollständig versorgte Abholung zählt einmal.
                    decimal agreed=d.Price/d.Units;  // ↳ Für einen Festpreis bleibt die unterschriebene Einheit maßgeblich.
                    if (d.Schedule.Spot&&slip.Spot is {} spot)agreed=ValleyDirector.RewardFor(Math.Max(.01m,Euro.Round(spot.Basis*(d.Grade==0?.8m:d.Grade==1?1m:1.35m))),1,Valley.Content.Buyers[d.Buyer],d.Rate!.Relations);  // ↳ Bei Tagespreis aus dem damaligen Kurs neu ermitteln.
                    if (d.Schedule.Spot!=(slip.Spot!=null))run.Note("P0 Tagespreisbeleg",d.K);  // ↳ Festpreis und Tagespreis nie vertauschen.
                    if (start.Offered<0||start.Offered>d.Units||blocked&&start.Offered<(d.Schedule.PartialFrom??1)||slip.Units!=quantity||slip.Paid!=agreed*quantity||slip.Fee!=fee)  // ↳ Auch eine erfundene Buchungssperre bei zu wenig Ware ist unzulässig.
                        run.Note("P0 Unstimmige Teilabholung", $"Tag {date}, {quantity} von {d.Units}");  // ↳ Betrag, Stück und Fehlmenge gemeinsam abgleichen.
                }  // ↳ Ende der einzelnen Prüfung.
                if (filled!=d.Done) run.Note("P0 Teilmengen als Vollerfolg", d.K);  // ↳ Nur die unabhängige Anzahl voller Abende darf den Bonus bestimmen.
            }  // ↳ Ende der Zusatzprüfung bei ausdrücklicher Teilklausel.
            run.Deals[identity]=(terms,settled,d.Notice?.LastDay??identity.Item2+d.Schedule.Span);  // ↳ Erst nach allen Gegenprüfungen den neuen Fortschritt merken.
        }  // ↳ Ende der einzelnen Verträge.
        foreach(var pair in run.Deals.Keys.Where(k=>!dates.Contains(k.First)).ToArray()){  // ↳ Beendete Verträge benötigen keinen dauerhaften Verlauf.
            if(run.Deals[pair].Last>=v.F.Day)run.Note("P0 Vertrag vor der letzten Abholung verloren",pair.First.ToString());  // ↳ Ein neuer Entwurf darf keine laufende Zusage verdrängen.
            run.Deals.Remove(pair);  // ↳ Eine beendete Vereinbarung erscheint beim nächsten Schritt nicht erneut.
        }  // ↳ Ende der Vertragsbereinigung.
        if (v.S.Rules is { } book)  // ↳ Führt den Zweig aus, wenn v.S.Rules is { } book
        {  // ↳ Beginn von Bedingung v.S.Rules is { } book
            // A step may change a rule and cross midnight: the limits in force were those before or after the step.
            var now = book.Rules.ToDictionary(r => r.Id, r => (r.Daily, r.Budget));  // ↳ Initialisiert now mit book.Rules.ToDictionary(r => r.Id, r => (r…
            static (int Daily, int Budget) Max((int Daily, int Budget) a, (int Daily, int Budget) b) => (Math.Max(a.Daily, b.Daily), Math.Max(a.Budget, b.Budget));  // ↳ Definiert die lokale Funktion Max
            foreach (var (id, limits) in now) run.RuleLimit[(v.F.Day, id)] = Max(run.RuleLimit.GetValueOrDefault((v.F.Day, id)), limits);  // ↳ Setzt Integrity fort
            foreach (var e in book.Log)  // ↳ Verarbeitet jedes e aus book.Log
            {  // ↳ Beginn von Schleife über book.Log
                if (!run.RuleSeen.Add((e.Day, e.Minute, e.Rule, e.Text, e.Site, e.Act, e.Spent))) continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !run.RuleSeen.Add((e.Day, e.Minute, e…
                var key = (e.Day, e.Rule);  // ↳ Initialisiert key mit (e.Day, e.Rule)
                var t = run.RuleDay.GetValueOrDefault(key);  // ↳ Initialisiert t mit run.RuleDay.GetValueOrDefault(key)
                t = (t.Count + (e.Counts ? 1 : 0), t.Spent + (e.Act == "auto" ? e.Spent : 0));  // ↳ Setzt t auf (t.Count + (e.Counts ? 1 : 0), t.Spent +…
                run.RuleDay[key] = t;  // ↳ Setzt run.RuleDay[key] auf t
                var limit = Max(Max(run.RuleLimit.GetValueOrDefault(key), run.RuleLast.GetValueOrDefault(e.Rule)), now.GetValueOrDefault(e.Rule));  // ↳ Initialisiert limit mit Max(Max(run.RuleLimit.GetValueOrDefault…
                run.RuleLimit[key] = limit;  // ↳ Setzt run.RuleLimit[key] auf limit
                if (t.Count > limit.Daily) run.Note("P0 Regel über dem Tageslimit", $"{e.Rule} Tag {e.Day}: {t.Count} Meldungen bei höchstens {limit.Daily}");  // ↳ Ruft run.Note auf, falls t.Count > limit.Daily
                if (t.Spent > limit.Budget) run.Note("P0 Regel über dem Kostenlimit", $"{e.Rule} Tag {e.Day}: {t.Spent} € bei höchstens {limit.Budget} €");  // ↳ Ruft run.Note auf, falls t.Spent > limit.Budget
            }  // ↳ Ende von Schleife über book.Log
            run.RuleLast = now;  // ↳ Setzt run.RuleLast auf now
        }  // ↳ Ende von Bedingung v.S.Rules is { } book
        if (v.S.Cover is { } cover)  // ↳ Führt den Zweig aus, wenn v.S.Cover is { } cover
            foreach (var c in cover.Recent)  // ↳ Verarbeitet jedes c aus cover.Recent
                if (run.ClaimSeen.Add(c) && !(c.Damage > 0 && c.Paid > 0 && c.Paid <= c.Damage && (c.Lost > 0 || c.To < c.From)))  // ↳ Ruft run.Note auf, falls run.ClaimSeen.Add(c) && !(c.Damage > 0…
                    run.Note("P0 Entschädigung ohne Schaden", $"Beet {c.Bed} Tag {c.Day}: {c.Paid} € bei Schaden {c.Damage} €, {c.Lost} Stück, Güte {c.From} → {c.To}");  // ↳ Ruft run.Note auf
    }  // ↳ Ende von Integrity

    static void Books(Trial run)  // ↳ Definiert die Aktion Books
    {  // ↳ Beginn von Books
        var f = run.V.F;  // ↳ Initialisiert f mit run.V.F
        while (run.Day < f.Day)  // ↳ Wiederholt den Block, solange run.Day < f.Day
        {  // ↳ Beginn von while-Schleife
            var closed = f.Reports.LastOrDefault(r => r.Day == run.Day);  // ↳ Initialisiert closed mit f.Reports.LastOrDefault(r => r.Day == run…
            if (closed == null)  // ↳ Führt den Zweig aus, wenn closed == null
            {  // ↳ Beginn von Bedingung closed == null
                run.Note("P1 Tagesabschluss fehlt", $"Tag {run.Day} → {f.Day}");  // ↳ Ruft run.Note auf
                run.Opening = f.Money - f.Log.Gain + f.Log.Cost - f.Log.Funding;  // ↳ Setzt run.Opening auf f.Money - f.Log.Gain + f.Log.Cost - f.Log…
                run.Day = f.Day;  // ↳ Setzt run.Day auf f.Day
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            }  // ↳ Ende von Bedingung closed == null
            if (closed.Money != run.Opening + closed.Plus - closed.Minus + closed.Log.Funding)  // ↳ Ruft run.Note auf, falls closed.Money != run.Opening + closed…
                run.Note("P0 Geld ohne Buchung", $"Abschluss Tag {closed.Day}: {run.Opening} + {closed.Plus} − {closed.Minus} + {closed.Log.Funding} ≠ {closed.Money}");  // ↳ Ruft run.Note auf
            run.Opening = closed.Money;  // ↳ Setzt run.Opening auf closed.Money
            run.Day++;  // ↳ Erhöht run.Day um eins
            run.Days++;  // ↳ Erhöht run.Days um eins
        }  // ↳ Ende von while-Schleife
        var log = f.Log;  // ↳ Initialisiert log mit f.Log
        decimal expected = run.Opening + log.Gain - log.Cost + log.Funding;  // ↳ Initialisiert expected mit run.Opening + log.Gain - log.Cost + log…
        if (f.Money != expected)  // ↳ Führt den Zweig aus, wenn f.Money != expected
        {  // ↳ Beginn von Bedingung f.Money != expected
            run.Note("P0 Geld ohne Buchung", $"Kasse {f.Money} ≠ {run.Opening} + {log.Gain} − {log.Cost} + {log.Funding}");  // ↳ Ruft run.Note auf
            run.Opening += f.Money - expected;  // ↳ Ergänzt run.Opening um f.Money - expected
        }  // ↳ Ende von Bedingung f.Money != expected
    }  // ↳ Ende von Books

    // Sets in the save (switched-off fixtures, starred articles) are only asked for membership. Their order in
    // the file follows the history of the set, so two equal farms may list them differently (P3, no effect on play).
    static string Canon(string raw)  // ↳ Definiert Canon mit Rückgabetyp string
    {  // ↳ Beginn von Canon
        var node = JsonNode.Parse(raw)!;  // ↳ Initialisiert node mit JsonNode.Parse(raw)!
        static void Sort(JsonNode? parent, string key)  // ↳ Definiert die lokale Funktion Sort
        {  // ↳ Beginn von Sort
            if (parent?[key] is not JsonArray list) return;  // ↳ Beendet den Aufruf, falls parent?[key] is not JsonArray list
            var sorted = list.Select(x => x!.ToJsonString()).Order(StringComparer.Ordinal).ToArray();  // ↳ Initialisiert sorted mit ein Array aus list.Select(x => x!.ToJsonString()).Order…
            list.Clear();  // ↳ Leert list
            foreach (var item in sorted) list.Add(JsonNode.Parse(item));  // ↳ Verarbeitet jedes item aus sorted
        }  // ↳ Ende von Sort
        Sort(node["world"], "disconnected");  // ↳ Ruft Sort auf
        Sort(node["world"]?["retail"], "stars");  // ↳ Ruft Sort auf
        return node.ToJsonString();  // ↳ Liefert node.ToJsonString()
    }  // ↳ Ende von Canon

    // Auskünfte zum nächsten Schritt über alle Höfe und Szenarien eines Laufs, davon auf dem laufenden Hof.
    static int Asked, Daily;  // ↳ Legt Asked, Daily vom Typ int an

    // Die Auskunft zum nächsten Schritt („Heute am Hof“) und die Möglichkeiten lesen nur den Spielstand:
    // Sie lösen keinen Auftrag aus, reservieren nichts und verändern keinen Wert, auch wenn der Client sie jedes Bild fragt.
    static void Quiet(Trial run, string? before = null)  // ↳ Definiert die Aktion Quiet
    {  // ↳ Beginn von Quiet
        if (before == null) { run.V.FlushNotes(); before = Raw(run.V); }  // ↳ Führt den Zweig aus, wenn before == null
        var step = run.V.NextStep();  // ↳ Initialisiert step mit run.V.NextStep()
        int offers = run.V.Possibilities().Count();  // ↳ Initialisiert offers mit run.V.Possibilities().Count()
        // The farm overview (BP-106.02) only reads as well.
        int urgent = run.V.Overview().Count(l => l.Level >= 2);  // ↳ Initialisiert urgent mit run.V.Overview().Count(l => l.Level >= 2)
        run.V.FlushNotes();  // ↳ Ruft run.V.FlushNotes auf
        string after = Raw(run.V);  // ↳ Initialisiert after mit Raw(run.V)
        if (after != before && Diff(Canon(before), Canon(after)) is var touched && touched != "gleich") run.Note("P1 Auskunft verändert Zustand", $"{step.Stage} · {offers} Möglichkeiten · {urgent} dringende Zeilen der Übersicht · {touched}");  // ↳ Ruft run.Note auf, falls after != before && Diff(Canon(before),…
        Asked++;  // ↳ Erhöht Asked um eins
        if (run.V.Established) Daily++;  // ↳ Erhöht Daily um eins, falls run.V.Established
    }  // ↳ Ende von Quiet

    static void Persist(Trial run, bool continuity)  // ↳ Definiert die Aktion Persist
    {  // ↳ Beginn von Persist
        byte[] saved;  // ↳ Legt saved vom Typ byte[] an
        // Same order as the client: pending notes become durable with the explicit save.
        run.V.FlushNotes();  // ↳ Ruft run.V.FlushNotes auf
        try { saved = ValleyStore.Encode(run.V); }  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        catch (InvalidDataException e)  // ↳ Behandelt InvalidDataException
        {  // ↳ Beginn von Fehlerbehandlung
            run.Note("P0 Spielstand nicht speicherbar", (e.InnerException ?? e).Message);  // ↳ Ruft run.Note auf
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Fehlerbehandlung
        run.Saves++;  // ↳ Erhöht run.Saves um eins
        var loaded = ValleyStore.Decode(saved);  // ↳ Initialisiert loaded mit ValleyStore.Decode(saved)
        string a = Raw(run.V), b = Raw(loaded);  // ↳ Legt a, b vom Typ string an
        if (a != b && Diff(Canon(a), Canon(b)) is var change && change != "gleich") run.Note("P1 Laden verändert Zustand", change);  // ↳ Ruft run.Note auf, falls a != b && Diff(Canon(a), Canon(b)) is…
        Quiet(run, a);  // ↳ Ruft Quiet auf
        if (!continuity) return;  // ↳ Beendet den Aufruf, falls !continuity
        double seconds = 30 + run.R.Next(400);  // ↳ Initialisiert seconds mit 30 + run.R.Next(400)
        run.V.Advance(seconds);  // ↳ Rückt die Simulation um seconds vor
        loaded.Advance(seconds);  // ↳ Rückt die Simulation um seconds vor
        a = Raw(run.V); b = Raw(loaded);  // ↳ Setzt a auf Raw(run.V)
        if (a != b && Diff(Canon(a), Canon(b)) is var drift && drift != "gleich") run.Note("P1 Spielverlauf nach Laden abweichend", drift);  // ↳ Ruft run.Note auf, falls a != b && Diff(Canon(a), Canon(b)) is…
    }  // ↳ Ende von Persist


    // What a frame size must never change: cash, day, goods in every store, seed stock and lots.
    static string Hard(Valley v)  // ↳ Definiert Hard mit Rückgabetyp string
    {  // ↳ Beginn von Hard
        static string Stock(Dictionary<string, int[]> d) => string.Join(" ", d.Where(e => e.Value.Sum() > 0).OrderBy(e => e.Key, StringComparer.Ordinal).Select(e => e.Key + ":" + string.Join(",", e.Value)));  // ↳ Definiert die lokale Funktion Stock
        static string Pay(Dictionary<int,CostPool> entries)=>string.Join(" ",entries.Where(p=>p.Value.Parts.ContainsKey(Valley.LabourPart))  // ↳ Nur echte Zuordnungen in die Prüfung aufnehmen.
            .OrderBy(p=>p.Key).Select(p=>$"{p.Key}={p.Value.Parts[Valley.LabourPart]:0.00}"));  // ↳ Auftragsorte und Chargen unabhängig von der Reihenfolge vergleichen.
        string honours=string.Join(" ",v.Annals.Honours.OrderBy(h=>h.Id,StringComparer.Ordinal).Select(h=>$"{h.Id}={h.Day}/{h.Proof:G29}"));  // ↳ Tag und Nachweis jeder Ehrung müssen übereinstimmen.
        string wages=string.Join(" ",v.Books.Days.Where(d=>d.Labour>0).Select(d=>$"{d.Day}={d.Labour:0.00}"));  // ↳ Auch nach Auslagerung den Tag der Zuordnung prüfen.
        string sold=string.Join(" ",v.Books.Totals.Where(p=>p.Value.Parts.ContainsKey(Valley.LabourPart)).OrderBy(p=>p.Key,StringComparer.Ordinal)  // ↳ Herstelllohn in verkauften Produkten weiterverfolgen.
            .Select(p=>$"{p.Key}={p.Value.Parts[Valley.LabourPart]:0.00}"));  // ↳ Jedes Produkt einzeln mit dem Ausgangslauf vergleichen.
        string costs=$" · Tageslöhne {wages} · Lohn am Ort {Pay(v.Books.Centres)} · Lohn in Ware {Pay(v.Books.Lots)} · verkauft {sold} · Ehrungen {honours}";  // ↳ Auch bei gleicher Kasse die Verteilung und den Zeitpunkt vergleichen.
        return $"Kasse {v.F.Money} · Tag {v.F.Day} · Haus {Stock(v.F.House)} · Korb {Stock(v.F.Bag)} · Saat {string.Join(" ", v.F.Seeds.Where(e => e.Value > 0).OrderBy(e => e.Key, StringComparer.Ordinal).Select(e => e.Key + ":" + e.Value))} · Posten {string.Join(" ", v.S.Lots.GroupBy(l => l.K).OrderBy(g => g.Key, StringComparer.Ordinal).Select(g => g.Key + ":" + g.Sum(l => l.N)))}"+costs;  // ↳ Liefert $"Kasse {v.F.Money} · Tag {v.F.Day} · Haus…
    }  // ↳ Ende von Hard

    // Same farm, same commands, different frame sizes: cash and goods must agree exactly.
    // ↳ Restzeiten und weitere Nebenwerte ohne eigene harte Kontrolle bleiben als P3 sichtbar.
    static List<string> Pace(uint seed, double horizon = 600, int warmup = 400)  // ↳ Definiert Pace mit Rückgabetyp List<string>
    {  // ↳ Beginn von Pace
        var notes = new List<string>();  // ↳ Initialisiert notes mit ein neues Objekt vom Typ List<string>
        var trial = new Trial(seed, warmup) { Day = 1 };  // ↳ Initialisiert trial mit ein neues Objekt vom Typ Trial
        trial.V.F.Money = 3000;  // ↳ Setzt trial.V.F.Money auf 3000
        trial.Opening = trial.V.F.Money;  // ↳ Setzt trial.Opening auf trial.V.F.Money
        for (int i = 0; i < warmup; i++) { Act(trial); Books(trial); }  // ↳ Wiederholt den Schritt, solange i < warmup
        notes.AddRange(trial.Findings);  // ↳ Ruft notes.AddRange mit trial.Findings auf
        trial.V.FlushNotes();  // ↳ Ruft trial.V.FlushNotes auf
        byte[] start = ValleyStore.Encode(trial.V);  // ↳ Initialisiert start mit ValleyStore.Encode(trial.V)
        string? reference = null, firm = null;  // ↳ Legt reference, firm vom Typ string? an
        foreach (double frame in new[] { 600.0, 1.0, 1 / 15.0, 1 / 60.0 })  // ↳ Verarbeitet jedes frame aus new[] { 600.0, 1.0, 1 / 15.0, 1 / 60.0 }
        {  // ↳ Beginn von Schleife über new[] { 600.0, 1.0, 1 / 15.0…
            var v = ValleyStore.Decode(start);  // ↳ Initialisiert v mit ValleyStore.Decode(start)
            double left = horizon;  // ↳ Initialisiert left mit horizon
            while (left > 1e-9) { double dt = Math.Min(frame, left); v.Advance(dt); left -= dt; }  // ↳ Wiederholt den Block, solange left > 1e-9
            v.FlushNotes();  // ↳ Ruft v.FlushNotes auf
            string raw = Raw(v), hard = Hard(v);  // ↳ Legt raw, hard vom Typ string an
            if (reference == null) { reference = raw; firm = hard; continue; }  // ↳ Führt den Zweig aus, wenn reference == null
            if (hard != firm) notes.Add($"P1 Bildrate verändert Kasse, Bestand, Arbeitslohn oder Ehrung · Seed {seed} · {horizon:0} s · Schritt {frame:0.###} s · {firm} → {hard}");  // ↳ Ergänzt $"P1 Bildrate verändert Kasse… in notes, falls hard != firm
            else if (Diff(reference, raw, 3, 1e-6) is var d && d != "gleich") notes.Add($"P3 Bildrate verändert Nebenwerte · Seed {seed} · {horizon:0} s · Schritt {frame:0.###} s · {d}");  // ↳ Sonst gilt die Bedingung Diff(reference, raw, 3, 1e-6) is var d &&…
        }  // ↳ Ende von Schleife über new[] { 600.0, 1.0, 1 / 15.0…
        return notes;  // ↳ Liefert notes
    }  // ↳ Ende von Pace

    // Orders for the crew on duty: an open task of the farm or the player's own list handed over.
    static void Crewing(Trial run)  // ↳ Definiert die Aktion Crewing
    {  // ↳ Beginn von Crewing
        var v = run.V;  // ↳ Initialisiert v mit run.V
        var duty = v.Crew.Where(w => w.OnDuty && v.F.Minutes < w.Until).ToArray();  // ↳ Initialisiert duty mit ein Array aus v.Crew.Where(w => w.OnDuty && v.F.Minutes…
        if (duty.Length == 0) { Act(run); return; }  // ↳ Führt den Zweig aus, wenn duty.Length == 0
        var w = Pick(run, duty);  // ↳ Initialisiert w mit Pick(run, duty)
        var open = Quote(run, "Offene Personalaufgaben", () => v.OpenStaffTasks());  // ↳ Initialisiert open mit Quote(run, "Offene Personalaufgaben", ()…
        if (open.Count > 0 && run.R.Next(3) > 0)  // ↳ Führt den Zweig aus, wenn open.Count > 0 && run.R.Next(3) > 0
        {  // ↳ Beginn von Bedingung open.Count > 0 && run.R.Next(3)…
            var task = Pick(run, open.ToArray());  // ↳ Initialisiert task mit Pick(run, open.ToArray())
            Try(run, $"Personalauftrag {task.Tool}", () => v.AssignStaff(w.Key, task.Tool, task.Site));  // ↳ Ruft Try auf
        }  // ↳ Ende von Bedingung open.Count > 0 && run.R.Next(3)…
        else Try(run, "Übergabe an Personal", () => v.HandOver(w.Key));  // ↳ Führt den Alternativzweig aus
    }  // ↳ Ende von Crewing

    // Variant 0: manual start with 32 €. 1: test capital 3.000 €. 2: capital, strict nature and drought rules.
    static Trial Play(uint seed, int steps, int variant = 0)  // ↳ Definiert Play mit Rückgabetyp Trial
    {  // ↳ Beginn von Play
        var run = new Trial(seed, steps) { Day = 1, Variant = variant };  // ↳ Initialisiert run mit ein neues Objekt vom Typ Trial
        if (variant is 1 or 2) { run.V.F.Money = 3000; run.V.SetMoneyRules(new((CreditRisk)(1 + seed % 3), seed % 2 == 0)); }  // ↳ Führt den Zweig aus, wenn variant is 1 or 2
        if (variant == 2) { run.V.SetNature(HabitatSettings.Active); run.V.SetDryRule(3); }  // ↳ Führt den Zweig aus, wenn variant == 2
        if (variant == 4)  // ↳ Führt den Zweig aus, wenn variant == 4
        {  // ↳ Beginn von Bedingung variant == 4
            // Contracts, farm rules and crop insurance, played through their ordinary commands.
            run.V.F.Money = 3000;  // ↳ Setzt run.V.F.Money auf 3000
            Try(run, "Betriebsregel", () => run.V.AddRule("dry", 40, 3, "auto"));  // ↳ Ruft Try auf
            Try(run, "Betriebsregel", () => run.V.AddRule("well", 30, 2, "auto", 12));  // ↳ Ruft Try auf
            Try(run, "Betriebsregel", () => run.V.AddRule("ripe", 1, 3, "ask"));  // ↳ Ruft Try auf
            Try(run, "Betriebsregel", () => run.V.AddRule("cash", 200, 1));  // ↳ Ruft Try auf
            Try(run, "Ernteversicherung", () => run.V.TakeCover());  // ↳ Ruft Try auf
        }  // ↳ Ende von Bedingung variant == 4
        if (variant == 3)  // ↳ Führt den Zweig aus, wenn variant == 3
        {  // ↳ Beginn von Bedingung variant == 3
            // A farm in full swing: the player acts at random while three employees work their shifts.
            run.V.F.Money = 20000;  // ↳ Setzt run.V.F.Money auf 20000
            run.Opening = run.V.F.Money;  // ↳ Setzt run.Opening auf run.V.F.Money
            var notes = new List<string>();  // ↳ Initialisiert notes mit ein neues Objekt vom Typ List<string>
            Equip(run.V, notes);  // ↳ Ruft Equip auf
            run.Findings.AddRange(notes);  // ↳ Ruft run.Findings.AddRange mit notes auf
            Books(run);  // ↳ Ruft Books mit run auf
        }  // ↳ Ende von Bedingung variant == 3
        run.Opening = run.Days == 0 && variant != 3 ? run.V.F.Money : run.Opening;  // ↳ Setzt run.Opening auf je nach run.Days == 0 && variant… entweder run.V.F.Money oder run.Opening
        int booked = 0;  // ↳ Initialisiert booked mit 0
        for (int i = 0; i < steps; i++)  // ↳ Wiederholt den Schritt, solange i < steps
        {  // ↳ Beginn von Zählschleife
            var v = run.V;  // ↳ Initialisiert v mit run.V
            if (variant == 3 && booked < v.F.Day && v.F.Minutes < 900 && v.Employee("enno") is { OnDuty: false } helper && helper.Sick < v.F.Day)  // ↳ Führt den Zweig aus, wenn variant == 3 && booked < v.F.Day && v.F…
            {  // ↳ Beginn von Bedingung variant == 3 && booked < v.F.Day…
                booked = v.F.Day;  // ↳ Setzt booked auf v.F.Day
                Try(run, "Schichtbuchung enno", () => v.BookShift("enno", v.F.Day, 5 * ((int)Math.Ceiling(v.F.Minutes / 5) + 2), 360));  // ↳ Ruft Try auf
            }  // ↳ Ende von Bedingung variant == 3 && booked < v.F.Day…
            if (variant == 4 && run.R.Next(6) == 0) Paperwork(run);  // ↳ Ruft Paperwork mit run auf, falls variant == 4 && run.R.Next(6) == 0
            else if (variant == 3 && run.R.Next(4) == 0) Crewing(run);  // ↳ Sonst gilt die Bedingung variant == 3 && run.R.Next(4) == 0
            else Act(run);  // ↳ Führt den Alternativzweig aus
            Books(run);  // ↳ Ruft Books mit run auf
            Integrity(run);  // ↳ Ruft Integrity mit run auf
            if (variant == 3) Twice(run);  // ↳ Ruft Twice mit run auf, falls variant == 3
            if (v.Established) Quiet(run);  // ↳ Ruft Quiet mit run auf, falls v.Established
            if (i % 25 == 24) Persist(run, i % 100 == 99);  // ↳ Ruft Persist auf, falls i % 25 == 24
        }  // ↳ Ende von Zählschleife
        Persist(run, true);  // ↳ Ruft Persist auf
        return run;  // ↳ Liefert run
    }  // ↳ Ende von Play

    // Section 8 of the audit: the target of a running staff order is removed by the player.
    // The order has to disappear with it, the water stays in the can, the save stays valid and nobody is paid twice.
    static List<string> Cases()  // ↳ Definiert Cases mit Rückgabetyp List<string>
    {  // ↳ Beginn von Cases
        var notes = new List<string>();  // ↳ Initialisiert notes mit ein neues Objekt vom Typ List<string>
        var v = Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        v.F.Money = 3000;  // ↳ Setzt v.F.Money auf 3000
        var home = v.Home.Door;  // ↳ Initialisiert home mit v.Home.Door
        Site? tree = null;  // ↳ Initialisiert tree mit null
        for (int r = 4; r < 16 && tree == null; r++)  // ↳ Wiederholt den Schritt, solange r < 16 && tree == null
            foreach (var c in new[] { home.Offset(r, 0), home.Offset(-r, 0), home.Offset(0, r), home.Offset(0, -r), home.Offset(r, r), home.Offset(-r, -r) })  // ↳ Verarbeitet jedes c aus new[] { home.Offset(r, 0), home.Offset(-r,…
                if (v.Build("apple", c).Ok)  // ↳ Führt den Zweig aus, wenn v.Build("apple", c).Ok
                {  // ↳ Beginn von Bedingung v.Build("apple", c).Ok
                    // The player walks there and plants the sapling.
                    for (int i = 0; i < 20000 && v.Busy; i++) v.Advance(.05);  // ↳ Wiederholt den Schritt, solange i < 20000 && v.Busy
                    tree = v.S.Sites.LastOrDefault(x => x.Kind == "apple" && x.Owner == 0);  // ↳ Setzt tree auf v.S.Sites.LastOrDefault(x => x.Kind ==…
                    break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
                }  // ↳ Ende von Bedingung v.Build("apple", c).Ok
        if (tree == null) { notes.Add("P2 Fall Abriss unter Personalauftrag · kein Platz für einen Apfelbaum"); return notes; }  // ↳ Führt den Zweig aus, wenn tree == null
        string Fail(Result r) => r.Ok ? "" : r.Message;  // ↳ Definiert die lokale Funktion Fail
        string why = Fail(v.Engage("enno", Contract.Aushilfe));  // ↳ Initialisiert why mit Fail(v.Engage("enno", Contract.Aushilfe))
        if (why == "") why = Fail(v.SetDuties("enno", (1 << Valley.StaffTools.Length) - 1, false));  // ↳ Setzt why auf Fail(v.SetDuties("enno", (1 << Valley…, falls why == ""
        if (why == "") why = Fail(v.BookShift("enno", v.F.Day, 5 * ((int)Math.Ceiling(v.F.Minutes / 5) + 1), 240));  // ↳ Setzt why auf Fail(v.BookShift("enno", v.F.Day, 5 * (…, falls why == ""
        for (int i = 0; why == "" && i < 4000 && !(v.Employee("enno")?.OnDuty ?? false); i++) v.Advance(.05);  // ↳ Wiederholt den Schritt, solange why == "" && i < 4000 && !(v.Employee…
        var enno = v.Employee("enno");  // ↳ Initialisiert enno mit v.Employee("enno")
        if (why == "" && enno is not { OnDuty: true }) why = "Schicht beginnt nicht";  // ↳ Setzt why auf "Schicht beginnt nicht", falls why == "" && enno is not { OnDuty: true…
        if (why == "") why = Fail(v.AssignStaff("enno", "roots", tree.Id));  // ↳ Setzt why auf Fail(v.AssignStaff("enno", "roots", tree…, falls why == ""
        if (why != "") { notes.Add("P2 Fall Abriss unter Personalauftrag · Vorbereitung scheitert: " + why); return notes; }  // ↳ Führt den Zweig aus, wenn why != ""
        for (int i = 0; i < 400 && enno!.Body.Work == 0; i++) v.Advance(.05);  // ↳ Wiederholt den Schritt, solange i < 400 && enno!.Body.Work == 0
        if (!enno!.Body.Jobs.Any(j => j.Id == tree.Id)) { notes.Add("P2 Fall Abriss unter Personalauftrag · Auftrag erreicht den Baum nicht"); return notes; }  // ↳ Führt den Zweig aus, wenn !enno!.Body.Jobs.Any(j => j.Id == tree…
        decimal wages = v.F.Log.Expense.GetValueOrDefault("Löhne");  // ↳ Initialisiert wages mit v.F.Log.Expense.GetValueOrDefault("Löhne")
        decimal can = v.S.Water.Can;  // ↳ Initialisiert can mit v.S.Water.Can
        var before = ValleyStore.Encode(v);  // ↳ Vor dem ersten Versuch auch Arbeit, Auftragsreihe und Material sichern.
        var blocked = v.Dismantle(tree.Id);  // ↳ Der Baum gehört noch zur laufenden Wurzelpflege.
        if (blocked.Ok || !blocked.Message.Contains(enno.Name) || !before.SequenceEqual(ValleyStore.Encode(v)))  // ↳ Die Ablehnung benennt die zuständige Person und ändert am Hof nichts.
            notes.Add("P1 Abbau unter Wurzelpflege ohne eindeutige und folgenlose Ablehnung");  // ↳ Einen verlorenen Auftrag auch bei korrektem Wasserstand melden.
        var stopped = v.StopStaff(enno.Key);  // ↳ Die Arbeit nur auf ausdrücklichen Wunsch beenden.
        if (!stopped.Ok) notes.Add("P1 Wurzelpflege lässt sich nicht beenden · " + stopped.Message);  // ↳ Ein weiterhin belegtes Ziel wäre kein gültiger Abbauversuch.
        var removed = v.Dismantle(tree.Id);  // ↳ Initialisiert removed mit v.Dismantle(tree.Id)
        if (!removed.Ok) notes.Add("P1 Abbau nach gestoppter Wurzelpflege abgelehnt: " + removed.Message);  // ↳ Ergänzt "P2 Fall Abriss unter… in notes, falls !removed.Ok
        else  // ↳ Führt den Alternativzweig aus
        {  // ↳ Beginn von Alternativzweig
            if (enno!.Body.Jobs.Any(j => j.Id == tree.Id)) notes.Add("P1 Personalauftrag überlebt den Abbau seines Ziels");  // ↳ Ergänzt "P1 Personalauftrag überlebt den… in notes, falls enno!.Body.Jobs.Any(j => j.Id == tree.Id…
            if (v.S.Water.Can != can) notes.Add($"P1 Abbau verändert die Gießkanne · {can} → {v.S.Water.Can}");  // ↳ Ergänzt $"P1 Abbau verändert die… in notes, falls v.S.Water.Can != can
            try  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
            {  // ↳ Beginn von geschützter Abschnitt
                v.FlushNotes();  // ↳ Ruft v.FlushNotes auf
                var back = ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Initialisiert back mit ValleyStore.Decode(ValleyStore.Encode(v))
                int day = back.F.Day;  // ↳ Initialisiert day mit back.F.Day
                back.Advance(60);  // ↳ Rückt die Simulation um 60 vor
                if (back.F.Day == day && back.F.Log.Expense.GetValueOrDefault("Löhne") != wages) notes.Add($"P1 Lohn nach Abbau erneut gebucht · {wages} → {back.F.Log.Expense.GetValueOrDefault("Löhne")}");  // ↳ Ergänzt $"P1 Lohn nach Abbau erneut… in notes, falls back.F.Day == day && back.F.Log.Expense…
                if (back.Employee("enno") is { } later && later.Body.Jobs.Any(j => j.Id == tree.Id)) notes.Add("P1 Personalauftrag nach dem Laden wieder da");  // ↳ Ergänzt "P1 Personalauftrag nach dem… in notes, falls back.Employee("enno") is { } later &&…
            }  // ↳ Ende von geschützter Abschnitt
            catch (Exception e) when (e is not OutOfMemoryException) { notes.Add("P0 Spielstand nach Abbau unter Personalauftrag: " + (e.InnerException ?? e).Message); }  // ↳ Behandelt Exception
        }  // ↳ Ende von Alternativzweig
        return notes;  // ↳ Liefert notes
    }  // ↳ Ende von Cases

    // Section 3 of the audit: salt above the crop limit, grown to harvest on one bed.
    // The garden diary counts it as site stress (grade −1 after two burdened days, setting "Standortwirkung"),
    // the damage model of the profile "Aktiv" counts it as a burden of the plant (stress, yield, grade).
    sealed record Stand(int Grade, int Units, int Exposure, int Change, int Stress, int From = -1, int To = -1);  // ↳ Definiert den Datensatz Stand
    static Stand Grow(string crop, bool active, bool site, bool salt, uint seed = 263, int thirst = 0)  // ↳ Definiert Grow mit Rückgabetyp Stand
    {  // ↳ Beginn von Grow
        var v = Valley.Create(seed);  // ↳ Initialisiert v mit Valley.Create(seed)
        v.F.Seeds[crop] = 40;  // ↳ Setzt v.F.Seeds[crop] auf 40
        // With thirst the bed is insured before sowing, and at harvest time it has suffered that many dry nights.
        if (thirst > 0 && !v.TakeCover().Ok) throw new InvalidOperationException("Ernteversicherung startet nicht");  // ↳ Bricht mit new InvalidOperationException… ab, falls thirst > 0 && !v.TakeCover().Ok
        if (salt && !v.StartWaterBook().Ok) throw new InvalidOperationException("Wasserbuch startet nicht");  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls salt && !v.StartWaterBook().Ok
        if (!v.Order("hoe", new(0, 0)).Ok) throw new InvalidOperationException("Beet entsteht nicht");  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls !v.Order("hoe", new(0, 0)).Ok
        for (int i = 0; i < 30000 && v.Busy; i++) v.Advance(.05);  // ↳ Wiederholt den Schritt, solange i < 30000 && v.Busy
        var bed = v.F.Tiles[0];  // ↳ Initialisiert bed mit v.F.Tiles[0]
        if (!v.Order("sow", v.By(bed.Id)!.At, crop).Ok) throw new InvalidOperationException("Aussaat scheitert");  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls !v.Order("sow", v.By(bed.Id)!.At, crop)…
        for (int i = 0; i < 30000 && v.Busy; i++) v.Advance(.05);  // ↳ Wiederholt den Schritt, solange i < 30000 && v.Busy
        if (active) v.SetNature(HabitatSettings.Active);  // ↳ Ruft v.SetNature mit HabitatSettings.Active auf, falls active
        v.SetSiteEffects(site);  // ↳ Ruft v.SetSiteEffects mit site auf
        // Best care, so that every lost grade shows: fed, weeded, watered, after another family.
        bed.Last = crop == "bean" ? "radish" : "bean";  // ↳ Setzt bed.Last auf je nach crop == "bean" entweder "radish" oder "bean"
        for (int n = 0; n < 60 && !bed.Ready; n++)  // ↳ Wiederholt den Schritt, solange n < 60 && !bed.Ready
        {  // ↳ Beginn von Zählschleife
            if (salt) v.S.Water.Quality!.Root[bed.Id] = 6.4m * (WaterValues.CropLimit(crop)!.Value + 1);  // ↳ Setzt v.S.Water.Quality!.Root[bed.Id… auf 6.4m * (WaterValues.CropLimit(crop)!.Value…, falls salt
            bed.Soil.Moisture = 100;  // ↳ Setzt bed.Soil.Moisture auf 100
            bed.Feed = true;  // ↳ Setzt bed.Feed auf true
            bed.Weed = false;  // ↳ Setzt bed.Weed auf false
            v.Finish(); v.FlushNotes();  // ↳ Ruft v.Finish auf
            bed = v.F.Tiles[0];  // ↳ Setzt bed auf v.F.Tiles[0]
        }  // ↳ Ende von Zählschleife
        var h = v.History(bed);  // ↳ Initialisiert h mit v.History(bed)
        if (thirst > 0 && h != null) h.Thirst = thirst;  // ↳ Setzt h.Thirst auf thirst, falls thirst > 0 && h != null
        var claim = thirst > 0 ? v.ClaimFor(bed) : null;  // ↳ Initialisiert claim mit je nach thirst > 0 entweder v.ClaimFor(bed) oder null
        return new(v.Game.Grade(bed), v.Game.HarvestUnits(bed), bed.Exposure, h?.GradeChange ?? 0, h?.Stress ?? 0, claim?.From ?? -1, claim?.To ?? -1);  // ↳ Liefert eine neue Instanz mit (v.Game.Grade(bed), v.Game.HarvestUnits…
    }  // ↳ Ende von Grow

    // The crop insurance compares with the same harvest without the drought. With site stress that harvest keeps
    // the grade the core takes once, so both nature profiles name the same grades for the same dry nights.
    internal static string Insured() => InsuredOnce() is { Count: > 0 } n ? "BEFUND " + string.Join(" | ", n) : "Versicherung mit Standortstress ohne Befund";  // ↳ Insured liefert je nach InsuredOnce() is { Count:… entweder "BEFUND " +… oder "Versicherung mit…
    static List<string> InsuredOnce()  // ↳ Definiert InsuredOnce mit Rückgabetyp List<string>
    {  // ↳ Beginn von InsuredOnce
        var natural = Grow("tomato", false, true, true, thirst: 9);  // ↳ Initialisiert natural mit Grow("tomato", false, true, true, thirst:…
        var active = Grow("tomato", true, true, true, thirst: 9);  // ↳ Initialisiert active mit Grow("tomato", true, true, true, thirst: 9…
        if (natural.From < 0) return [$"P2 Fall Versicherung mit Standortstress · Vorbedingung fehlt · Natürlich ohne Erstattung, Güte {natural.Grade}"];  // ↳ Liefert [$"P2 Fall Versicherung mit Standortstress…, falls natural.From < 0
        if (natural.From != active.From || natural.To != active.To)  // ↳ Liefert [$"P2 Versicherung verwechselt…, falls natural.From != active.From || natural…
            return [$"P2 Versicherung verwechselt Standortstress mit Trockenschaden · Tomate auf Salz nach 9 trockenen Nächten: Natürlich Güte {natural.From}→{natural.To}, Aktiv {(active.From < 0 ? "keine Erstattung" : $"{active.From}→{active.To}")}"];  // ↳ Liefert [$"P2 Versicherung verwechselt…
        return [];  // ↳ Liefert []
    }  // ↳ Ende von InsuredOnce

    // Diagnostic table for one crop: every combination of the two layers, with and without salt.
    internal static string StressLayers(string crop = "tomato")  // ↳ Definiert StressLayers mit Rückgabetyp string
    {  // ↳ Beginn von StressLayers
        var rows = new List<string>();  // ↳ Initialisiert rows mit ein neues Objekt vom Typ List<string>
        foreach (var (active, site) in new[] { (false, false), (false, true), (true, false), (true, true) })  // ↳ Setzt StressLayers fort
        {  // ↳ Beginn von StressLayers
            var clean = Grow(crop, active, site, false);  // ↳ Initialisiert clean mit Grow(crop, active, site, false)
            var salty = Grow(crop, active, site, true);  // ↳ Initialisiert salty mit Grow(crop, active, site, true)
            rows.Add($"{(active ? "Aktiv" : "Natürlich")}{(site ? "+Standort" : "")}: Güte {clean.Grade}→{salty.Grade}, Stück {clean.Units}→{salty.Units}, Belastung {salty.Exposure}, Stress {salty.Stress}, Güteänderung {salty.Change}");  // ↳ Ergänzt $"{(active ? "Aktiv" :… in rows
        }  // ↳ Ende von StressLayers
        return string.Join(" | ", rows);  // ↳ Liefert string.Join(" | ", rows)
    }  // ↳ Ende von StressLayers

    // BP-040: a double burden counts once. Salt on a tomato bed costs the grade once, also when both layers see it.
    static List<string> SaltOnce()  // ↳ Definiert SaltOnce mit Rückgabetyp List<string>
    {  // ↳ Beginn von SaltOnce
        var natural = Grow("tomato", false, true, true);  // ↳ Initialisiert natural mit Grow("tomato", false, true, true)
        var active = Grow("tomato", true, true, true);  // ↳ Initialisiert active mit Grow("tomato", true, true, true)
        var clean = Grow("tomato", true, true, false);  // ↳ Initialisiert clean mit Grow("tomato", true, true, false)
        if (active.Exposure < 2 || active.Change >= 0 || clean.Change < 0)  // ↳ Liefert [$"P2 Fall Salz in zwei Schichten ·…, falls active.Exposure < 2 || active.Change >=…
            return [$"P2 Fall Salz in zwei Schichten · Vorbedingung fehlt: Belastung {active.Exposure}, Güteänderung {active.Change}, ohne Salz {clean.Change}"];  // ↳ Liefert [$"P2 Fall Salz in zwei Schichten ·…
        if (active.Grade != natural.Grade)  // ↳ Liefert [$"P2 Salz kostet die Güte doppelt ·…, falls active.Grade != natural.Grade
            return [$"P2 Salz kostet die Güte doppelt · Tomate mit Standortwirkung: Natürlich {natural.Grade}, Aktiv {active.Grade}, Aktiv ohne Salz {clean.Grade}"];  // ↳ Liefert [$"P2 Salz kostet die Güte doppelt ·…
        return [];  // ↳ Liefert []
    }  // ↳ Ende von SaltOnce

    // Scenario 9 and 12 of the audit: the same farm and village with the AI switched off, switched on with a model
    // that fails on every request, and switched on with a model that always picks the last offered option.
    // The core stays authoritative: weather and the cash chain hold in every run, every save loads, the model
    // can only choose among the options of the core, and a failing model leaves the native decision in place.
    sealed class Outage : ILocalInference  // ↳ Definiert die Klasse Outage mit ILocalInference
    {  // ↳ Beginn von Outage
        public int Calls;  // ↳ Legt Calls vom Typ int an
        public Task<string> Complete(ModelQuery q, CancellationToken token) { Calls++; throw new HttpRequestException("Modell nicht erreichbar"); }  // ↳ Definiert Complete mit Rückgabetyp Task<string>
    }  // ↳ Ende von Outage
    sealed class Contrary : ILocalInference  // ↳ Definiert die Klasse Contrary mit ILocalInference
    {  // ↳ Beginn von Contrary
        public int Calls;  // ↳ Legt Calls vom Typ int an
        public Task<string> Complete(ModelQuery q, CancellationToken token)  // ↳ Definiert Complete mit Rückgabetyp Task<string>
        {  // ↳ Beginn von Complete
            Calls++;  // ↳ Erhöht Calls um eins
            return Task.FromResult(JsonSerializer.Serialize(new { choice = q.Ids.Last(), tone = "direct" }));  // ↳ Liefert Task.FromResult(JsonSerializer.Serialize…
        }  // ↳ Ende von Complete
    }  // ↳ Ende von Contrary
    internal static (List<string> Notes, string Summary) Minds(int days = 8, uint seed = 263)  // ↳ Definiert Minds mit Rückgabetyp (List<string> Notes, string Summary)
    {  // ↳ Beginn von Minds
        var notes = new List<string>();  // ↳ Initialisiert notes mit ein neues Objekt vom Typ List<string>
        var device = new ModelEndpoint(true);  // ↳ Initialisiert device mit ein neues Objekt vom Typ ModelEndpoint
        var load = new MachineLoad(.11, 4096, 512, .1);  // ↳ Initialisiert load mit ein neues Objekt vom Typ MachineLoad
        string[] weather = new string[3];  // ↳ Initialisiert weather mit new string[3]
        int asked = 0, changed = 0, kept = 0, fallback = 0, sold = 0, saves = 0;  // ↳ Legt asked, changed, kept, fallback, sold, saves vom Typ int an
        for (int mode = 0; mode < 3; mode++)  // ↳ Wiederholt den Schritt, solange mode < 3
        {  // ↳ Beginn von Zählschleife
            var run = new Trial(seed, 0) { Day = 1 };  // ↳ Initialisiert run mit ein neues Objekt vom Typ Trial
            var v = run.V;  // ↳ Initialisiert v mit run.V
            v.F.Money = 200;  // ↳ Setzt v.F.Money auf 200
            run.Opening = v.F.Money;  // ↳ Setzt run.Opening auf v.F.Money
            if (!v.Build("stand", new(0, 5)).Ok) { notes.Add("P2 Szenario KI · Hofstand nicht gebaut"); return (notes, ""); }  // ↳ Führt den Zweig aus, wenn !v.Build("stand", new(0, 5)).Ok
            int stand = v.S.Sites.Single(x => x.Kind == "stand").Id;  // ↳ Initialisiert stand mit v.S.Sites.Single(x => x.Kind == "stand")…
            if (mode > 0) foreach (string module in new[] { "economy", "world", "dynamics" }) v.ConfigureMind(module, new(Assistance.Autonomous));  // ↳ Führt den Zweig aus, wenn mode > 0
            ILocalInference model = mode == 1 ? new Outage() : new Contrary();  // ↳ Initialisiert model mit je nach mode == 1 entweder new Outage() oder new Contrary()
            var service = new MindService(model);  // ↳ Initialisiert service mit ein neues Objekt vom Typ MindService
            var sky = new List<string>();  // ↳ Initialisiert sky mit ein neues Objekt vom Typ List<string>
            for (int day = 0; day < days; day++)  // ↳ Wiederholt den Schritt, solange day < days
            {  // ↳ Beginn von Zählschleife
                run.Last = $"Tageswechsel {(mode == 0 ? "KI aus" : mode == 1 ? "Modellausfall" : "Modell")}";  // ↳ Setzt run.Last auf $"Tageswechsel {(mode == 0 ? "KI aus" :…
                if (!v.Finish().Ok) { notes.Add($"P0 Szenario KI · Tageswechsel blockiert · Modus {mode} · Tag {v.F.Day}"); break; }  // ↳ Führt den Zweig aus, wenn !v.Finish().Ok
                Books(run);  // ↳ Ruft Books mit run auf
                sky.Add(v.F.Weather);  // ↳ Ergänzt v.F.Weather in sky
                while (mode > 0 && v.Brain.NextDaily() is { } t)  // ↳ Wiederholt den Block, solange mode > 0 && v.Brain.NextDaily() is { } t
                {  // ↳ Beginn von while-Schleife
                    string native = t.Selected;  // ↳ Initialisiert native mit t.Selected
                    var options = t.State.Options.Select(o => o.Id).ToHashSet();  // ↳ Initialisiert options mit t.State.Options.Select(o => o.Id)…
                    MindAnswer answer;  // ↳ Legt answer vom Typ MindAnswer an
                    try { answer = v.Brain.AskLocal(t, device, load, service: service).GetAwaiter().GetResult(); }  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
                    catch (Exception e) { notes.Add($"P0 Szenario KI · Anfrage wirft {e.GetType().Name} · {t.Spec.Id}"); break; }  // ↳ Behandelt Exception
                    var status = v.Brain.Revise(t, answer);  // ↳ Initialisiert status mit v.Brain.Revise(t, answer)
                    asked++;  // ↳ Erhöht asked um eins
                    if (!status.Ok) notes.Add($"P1 Szenario KI · Revision abgelehnt · {t.Spec.Id} · {status.Message}");  // ↳ Ergänzt $"P1 Szenario KI · Revision… in notes, falls !status.Ok
                    if (!answer.FromModel) { fallback++; if (t.Selected != native) notes.Add($"P1 Szenario KI · Ausfall ändert die Kernentscheidung · {t.Spec.Id} · {native} → {t.Selected}"); }  // ↳ Führt den Zweig aus, wenn !answer.FromModel
                    else if (!options.Contains(t.Selected)) notes.Add($"P0 Szenario KI · Modell wählt außerhalb der Optionen · {t.Spec.Id} · {t.Selected}");  // ↳ Sonst gilt die Bedingung !options.Contains(t.Selected)
                    else if (t.Selected == native) kept++; else changed++;  // ↳ Sonst gilt die Bedingung t.Selected == native
                    if (mode == 1 && answer.FromModel) notes.Add($"P1 Szenario KI · Antwort trotz Ausfall · {t.Spec.Id}");  // ↳ Ergänzt $"P1 Szenario KI · Antwort trotz… in notes, falls mode == 1 && answer.FromModel
                }  // ↳ Ende von while-Schleife
                if (v.DemandToday is { } focus)  // ↳ Führt den Zweig aus, wenn v.DemandToday is { } focus
                {  // ↳ Beginn von Bedingung v.DemandToday is { } focus
                    WorldDecisionTests.Stock(v, focus.Item, 1);  // ↳ Ruft Stock auf
                    if (v.Bids(stand, focus.Item, 1, 1, 0).FirstOrDefault(b => b.Accepts) is { } bid && v.PersonalOffer(stand, focus.Item, 1, 1, false, bid.Limit, bid.Person) is { } offer)  // ↳ Führt den Zweig aus, wenn v.Bids(stand, focus.Item, 1, 1, 0)…
                    {  // ↳ Beginn von Bedingung v.Bids(stand, focus.Item, 1, 1,…
                        decimal cash = v.F.Money;  // ↳ Initialisiert cash mit v.F.Money
                        run.Last = "Verkauf zur Tagesnachfrage";  // ↳ Setzt run.Last auf "Verkauf zur Tagesnachfrage"
                        if (!v.Ship(offer).Ok) notes.Add($"P1 Szenario KI · Verkauf zur Tagesnachfrage abgelehnt · Tag {v.F.Day}");  // ↳ Ergänzt $"P1 Szenario KI · Verkauf zur… in notes, falls !v.Ship(offer).Ok
                        for (int i = 0; i < 16000 && (v.Busy || v.Player.Next != null); i++) v.Advance(.05);  // ↳ Wiederholt den Schritt, solange i < 16000 && (v.Busy || v.Player.Next !=…
                        if (v.F.Money != cash + bid.Limit) notes.Add($"P1 Szenario KI · Erlös weicht vom Gebot ab · {cash} + {bid.Limit} ≠ {v.F.Money}");  // ↳ Ergänzt $"P1 Szenario KI · Erlös weicht… in notes, falls v.F.Money != cash + bid.Limit
                        sold++;  // ↳ Erhöht sold um eins
                    }  // ↳ Ende von Bedingung v.Bids(stand, focus.Item, 1, 1,…
                }  // ↳ Ende von Bedingung v.DemandToday is { } focus
                Persist(run, day % 3 == 2);  // ↳ Ruft Persist auf
                saves++;  // ↳ Erhöht saves um eins
                v = run.V;  // ↳ Setzt v auf run.V
            }  // ↳ Ende von Zählschleife
            notes.AddRange(run.Findings);  // ↳ Ruft notes.AddRange mit run.Findings auf
            weather[mode] = string.Join(",", sky);  // ↳ Setzt weather[mode] auf string.Join(",", sky)
            if (mode == 1 && model is Outage o && o.Calls == 0 && asked > 0) notes.Add("P2 Szenario KI · Ausfallmodell nie gefragt");  // ↳ Ergänzt "P2 Szenario KI · Ausfallmodell… in notes, falls mode == 1 && model is Outage o && o…
        }  // ↳ Ende von Zählschleife
        if (weather[0] != weather[1] || weather[1] != weather[2]) notes.Add($"P1 Szenario KI · Wetter hängt von der KI ab · {weather[0]} | {weather[1]} | {weather[2]}");  // ↳ Ergänzt $"P1 Szenario KI · Wetter hängt… in notes, falls weather[0] != weather[1] || weather[1] !…
        if (changed == 0) notes.Add("P2 Szenario KI · Modell hat keine Entscheidung geändert, der Modellweg ist unbelegt");  // ↳ Ergänzt "P2 Szenario KI · Modell hat… in notes, falls changed == 0
        return (notes, $"KI aus, Modellausfall und Modell je {days} Tage · {asked} Rückfragen, {changed} geändert, {kept} bestätigt, {fallback} nach Kernregel · {sold} Verkäufe · {saves} Speicherstände · gleiches Wetter");  // ↳ Liefert (notes, $"KI aus, Modellausfall und Modell…
    }  // ↳ Ende von Minds

    // Section 13 of the audit: every saved game of an earlier version in the fixtures loads, passes the save
    // rules and plays on at random with the same checks as a new farm: no money without a booking, refusals
    // without side effects, every save loads to the same state and the same further course.
    internal static (List<string> Notes, string Summary) Legacy(int steps = 150)  // ↳ Definiert Legacy mit Rückgabetyp (List<string> Notes, string Summary)
    {  // ↳ Beginn von Legacy
        var notes = new List<string>();  // ↳ Initialisiert notes mit ein neues Objekt vom Typ List<string>
        int files = 0, done = 0, saves = 0, days = 0;  // ↳ Legt files, done, saves, days vom Typ int an
        foreach (var path in Directory.GetFiles(Path.Combine(AppContext.BaseDirectory, "Fixtures"), "*.bloomtal", SearchOption.AllDirectories).Order(StringComparer.Ordinal))  // ↳ Alle Vorab- und Freigabestände, auch aus dem Unterordner Freigaben.
        {  // ↳ Beginn von Schleife über Directory.GetFiles(Path…
            string name = Path.GetFileName(path);  // ↳ Initialisiert name mit Path.GetFileName(path)
            Valley old;  // ↳ Legt old vom Typ Valley an
            try { old = ValleyStore.Decode(File.ReadAllBytes(path)); }  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
            catch (Exception e) { notes.Add($"P1 Altspielstand lädt nicht · {name} · {(e.InnerException ?? e).Message}"); continue; }  // ↳ Behandelt Exception
            files++;  // ↳ Erhöht files um eins
            var run = new Trial((uint)(7001 + files), steps) { V = old, Day = old.F.Day };  // ↳ Initialisiert run mit ein neues Objekt vom Typ Trial
            var log = old.F.Log;  // ↳ Initialisiert log mit old.F.Log
            run.Opening = old.F.Money - log.Gain + log.Cost - log.Funding;  // ↳ Setzt run.Opening auf old.F.Money - log.Gain + log.Cost - log…
            Persist(run, true);  // ↳ Ruft Persist auf
            for (int i = 0; i < steps; i++)  // ↳ Wiederholt den Schritt, solange i < steps
            {  // ↳ Beginn von Zählschleife
                Act(run);  // ↳ Ruft Act mit run auf
                Books(run);  // ↳ Ruft Books mit run auf
                // Auf dem laufenden Hof fragt der Client „Heute am Hof“ nach jedem Handgriff neu.
                if (run.V.Established) Quiet(run);  // ↳ Ruft Quiet mit run auf, falls run.V.Established
                if (i % 25 == 24) Persist(run, i % 50 == 49);  // ↳ Ruft Persist auf, falls i % 25 == 24
            }  // ↳ Ende von Zählschleife
            notes.AddRange(run.Findings.Select(f => $"{f} · {name}"));  // ↳ Ruft notes.AddRange auf
            done += run.Done; saves += run.Saves; days += run.Days;  // ↳ Ergänzt done um run.Done
        }  // ↳ Ende von Schleife über Directory.GetFiles(Path…
        if (files == 0) notes.Add("P2 Altspielstände · keine Beispieldateien gefunden");  // ↳ Ergänzt "P2 Altspielstände · keine… in notes, falls files == 0
        return (notes, $"{files} Altspielstände geladen und je {steps} Schritte weitergespielt · {done} ausgeführt · {days} Tagesabschlüsse · {saves} Speicherstände");  // ↳ Liefert (notes, $"{files} Altspielstände geladen…
    }  // ↳ Ende von Legacy

    // Save, load and play on with the loaded copy, as a player does after a restart.
    static Valley Reload(Trial run)  // ↳ Definiert Reload mit Rückgabetyp Valley
    {  // ↳ Beginn von Reload
        run.V.FlushNotes();  // ↳ Ruft run.V.FlushNotes auf
        run.V = ValleyStore.Decode(ValleyStore.Encode(run.V));  // ↳ Setzt run.V auf ValleyStore.Decode(ValleyStore.Encode(run…
        return run.V;  // ↳ Liefert run.V
    }  // ↳ Ende von Reload
    static void Drain(Valley v)  // ↳ Definiert die Aktion Drain
    {  // ↳ Beginn von Drain
        for (int i = 0; i < 40000 && (v.Busy || v.Player.Next != null); i++) v.Advance(.05);  // ↳ Wiederholt den Schritt, solange i < 40000 && (v.Busy || v.Player.Next !=…
    }  // ↳ Ende von Drain

    // Scenario 8 of the audit: the building supplier runs short in summer while a drought holds the valley.
    // Water deliveries, a pre-order across the shortage, the refill of a rack and the books have to hold
    // together. Every morning is saved and loaded, every third one is also played on in both copies.
    internal static (List<string> Notes, string Summary) Shortfall(uint seed = 263)  // ↳ Definiert Shortfall mit Rückgabetyp (List<string> Notes, string Summary)
    {  // ↳ Beginn von Shortfall
        var notes = new List<string>();  // ↳ Initialisiert notes mit ein neues Objekt vom Typ List<string>
        var run = new Trial(seed, 0) { Day = 1 };  // ↳ Initialisiert run mit ein neues Objekt vom Typ Trial
        var v = run.V;  // ↳ Initialisiert v mit run.V
        v.F.Options.Length = 28;  // ↳ Setzt v.F.Options.Length auf 28
        v.F.Money = 3000;  // ↳ Setzt v.F.Money auf 3000
        run.Opening = v.F.Money;  // ↳ Setzt run.Opening auf v.F.Money
        v.SetDryRule(3);  // ↳ Ruft v.SetDryRule mit 3 auf
        var gap = v.ShortageOfSeason(1);  // ↳ Initialisiert gap mit v.ShortageOfSeason(1)
        if (gap is not { Supplier.Key: "bau" } || gap.Until - gap.From + 1 != Valley.ShortageDays(28))  // ↳ Liefert ([$"P2 Szenario Lieferengpass ·…, falls gap is not { Supplier.Key: "bau" } ||…
            return ([$"P2 Szenario Lieferengpass · Vorbedingung fehlt · {gap}"], "");  // ↳ Liefert ([$"P2 Szenario Lieferengpass ·…
        string part = Valley.RangeGoods.Values.First(p => Valley.SupplierOf(p.Key) == gap.Supplier && Valley.PreorderLimit(p) > p.Shelf).Key;  // ↳ Initialisiert part mit Valley.RangeGoods.Values.First(p => Valley…
        int units = Valley.RangeGoods[part].Shelf + 1, full = -1, orders = 0, litres = 0, stage = 0;  // ↳ Legt units, full, orders, litres, stage vom Typ int an
        decimal price = 0;  // ↳ Initialisiert price mit 0
        bool paid = false;  // ↳ Initialisiert paid mit false
        void Fetch()  // ↳ Definiert die lokale Funktion Fetch
        {  // ↳ Beginn von Fetch
            run.Last = "Abholung";  // ↳ Setzt run.Last auf "Abholung"
            if (!v.CollectGoods().Ok) { notes.Add($"P1 Szenario Lieferengpass · Abholung abgelehnt · Tag {v.F.Day}"); return; }  // ↳ Führt den Zweig aus, wenn !v.CollectGoods().Ok
            Drain(v);  // ↳ Ruft Drain mit v auf
            if (v.PendingPurchase != null) notes.Add($"P1 Szenario Lieferengpass · Abholung bleibt offen · Tag {v.F.Day}");  // ↳ Ergänzt $"P1 Szenario Lieferengpass ·… in notes, falls v.PendingPurchase != null
        }  // ↳ Ende von Fetch
        while (v.F.Day <= gap.Until + 1)  // ↳ Wiederholt den Block, solange v.F.Day <= gap.Until + 1
        {  // ↳ Beginn von while-Schleife
            int day = v.F.Day;  // ↳ Initialisiert day mit v.F.Day
            bool scarce = day >= gap.From && day <= gap.Until;  // ↳ Initialisiert scarce mit day >= gap.From && day <= gap.Until
            if (scarce && v.Deliveries.Contains(gap.Supplier)) notes.Add($"P1 Szenario Lieferengpass · {gap.Supplier.Name} liefert im Engpass · Tag {day}");  // ↳ Ergänzt $"P1 Szenario Lieferengpass ·… in notes, falls scarce && v.Deliveries.Contains(gap…
            stage = Math.Max(stage, v.DryStage);  // ↳ Setzt stage auf den größeren Wert aus (stage, v.DryStage)
            // The well is short: the missing water is delivered once and booked once.
            if (v.WaterOffer(1) is { Reason: "", Room: > 0 } room)  // ↳ Führt den Zweig aus, wenn v.WaterOffer(1) is { Reason: "", Room: >…
            {  // ↳ Beginn von Bedingung v.WaterOffer(1) is { Reason: "",…
                var offer = v.WaterOffer(room.Room);  // ↳ Initialisiert offer mit v.WaterOffer(room.Room)
                decimal cash = v.F.Money, well = v.S.Water.Well;  // ↳ Legt cash, well vom Typ decimal an
                run.Last = "Wasserlieferung";  // ↳ Setzt run.Last auf "Wasserlieferung"
                if (!v.ConfirmWaterDelivery(offer).Ok) notes.Add($"P1 Szenario Lieferengpass · Wasserlieferung abgelehnt · Tag {day} · {offer.Reason}");  // ↳ Ergänzt $"P1 Szenario Lieferengpass ·… in notes, falls !v.ConfirmWaterDelivery(offer).Ok
                else  // ↳ Führt den Alternativzweig aus
                {  // ↳ Beginn von Alternativzweig
                    orders++; litres += offer.Litres;  // ↳ Erhöht orders um eins
                    if (v.F.Money != cash - offer.Cost || v.S.Water.Well != well + offer.Litres)  // ↳ Ergänzt $"P0 Szenario Lieferengpass ·… in notes, falls v.F.Money != cash - offer.Cost || v.S…
                        notes.Add($"P0 Szenario Lieferengpass · Wasserlieferung bucht {cash - v.F.Money} € und {v.S.Water.Well - well} l statt {offer.Cost} € und {offer.Litres} l");  // ↳ Ergänzt $"P0 Szenario Lieferengpass ·… in notes
                    if (v.OrderWater(1).Ok) notes.Add($"P1 Szenario Lieferengpass · Wasser am selben Tag doppelt geliefert · Tag {day}");  // ↳ Ergänzt $"P1 Szenario Lieferengpass ·… in notes, falls v.OrderWater(1).Ok
                }  // ↳ Ende von Alternativzweig
            }  // ↳ Ende von Bedingung v.WaterOffer(1) is { Reason: "",…
            if (day == gap.From - 1)  // ↳ Führt den Zweig aus, wenn day == gap.From - 1
            {  // ↳ Beginn von Bedingung day == gap.From - 1
                // The last lamp before the shortage: the rack is refilled on the morning after it.
                full = v.OnShelf("lamp");  // ↳ Setzt full auf v.OnShelf("lamp")
                run.Last = "Einkauf vor dem Engpass";  // ↳ Setzt run.Last auf "Einkauf vor dem Engpass"
                if (!v.Checkout(v.QuoteBasket([new("lamp", 1)])).Ok) notes.Add($"P1 Szenario Lieferengpass · Einkauf vor dem Engpass abgelehnt · Tag {day}");  // ↳ Ergänzt $"P1 Szenario Lieferengpass ·… in notes, falls !v.Checkout(v.QuoteBasket([new("lamp", 1…
                else Fetch();  // ↳ Führt den Alternativzweig aus
                if (v.Outlook("lamp").Next != gap.Until + 1) notes.Add($"P1 Szenario Lieferengpass · Nachschub Tag {v.Outlook("lamp").Next} statt {gap.Until + 1}");  // ↳ Ergänzt $"P1 Szenario Lieferengpass ·… in notes, falls v.Outlook("lamp").Next != gap.Until + 1
            }  // ↳ Ende von Bedingung day == gap.From - 1
            if (day == gap.From)  // ↳ Führt den Zweig aus, wenn day == gap.From
            {  // ↳ Beginn von Bedingung day == gap.From
                var terms = v.QuotePreorder(part, units);  // ↳ Initialisiert terms mit v.QuotePreorder(part, units)
                if (terms.Block != "" || terms.Day != gap.Until + 1 || terms.Day > day + Valley.MaxPreorderWait)  // ↳ Ergänzt $"P1 Szenario Lieferengpass ·… in notes, falls terms.Block != "" || terms.Day != gap…
                    notes.Add($"P1 Szenario Lieferengpass · Vorbestellung im Engpass · „{terms.Block}“ · Tag {terms.Day} statt {gap.Until + 1}");  // ↳ Ergänzt $"P1 Szenario Lieferengpass ·… in notes
                else  // ↳ Führt den Alternativzweig aus
                {  // ↳ Beginn von Alternativzweig
                    decimal cash = v.F.Money;  // ↳ Initialisiert cash mit v.F.Money
                    run.Last = "Vorbestellung im Engpass";  // ↳ Setzt run.Last auf "Vorbestellung im Engpass"
                    if (!v.PlacePreorder(terms).Ok || v.F.Money != cash) notes.Add($"P1 Szenario Lieferengpass · Vorbestellung nicht angenommen oder sofort bezahlt · Tag {day}");  // ↳ Ergänzt $"P1 Szenario Lieferengpass ·… in notes, falls !v.PlacePreorder(terms).Ok || v.F.Money…
                    price = terms.Price;  // ↳ Setzt price auf terms.Price
                }  // ↳ Ende von Alternativzweig
            }  // ↳ Ende von Bedingung day == gap.From
            if (scarce && day > gap.From && (v.PreorderOf(part) is not { Ready: false } waiting || waiting.Due != gap.Until + 1))  // ↳ Ergänzt $"P1 Szenario Lieferengpass ·… in notes, falls scarce && day > gap.From && (v…
                notes.Add($"P1 Szenario Lieferengpass · Vorbestellung wartet nicht auf den Morgen nach dem Engpass · Tag {day}");  // ↳ Ergänzt $"P1 Szenario Lieferengpass ·… in notes
            if (day == gap.Until + 1)  // ↳ Führt den Zweig aus, wenn day == gap.Until + 1
            {  // ↳ Beginn von Bedingung day == gap.Until + 1
                if (!v.Deliveries.Contains(gap.Supplier) || v.PreorderOf(part) is not { Ready: true })  // ↳ Ergänzt $"P1 Szenario Lieferengpass ·… in notes, falls !v.Deliveries.Contains(gap.Supplier) ||…
                    notes.Add($"P1 Szenario Lieferengpass · Morgen nach dem Engpass ohne Lieferung · Wetter {v.F.Weather}");  // ↳ Ergänzt $"P1 Szenario Lieferengpass ·… in notes
                if (v.OnShelf("lamp") != full || v.OnOrder("lamp") != 0)  // ↳ Ergänzt $"P1 Szenario Lieferengpass ·… in notes, falls v.OnShelf("lamp") != full || v.OnOrder…
                    notes.Add($"P1 Szenario Lieferengpass · Lampenregal {v.OnShelf("lamp")} von {full}, {v.OnOrder("lamp")} unterwegs");  // ↳ Ergänzt $"P1 Szenario Lieferengpass ·… in notes
                var bill = v.QuoteReady();  // ↳ Initialisiert bill mit v.QuoteReady()
                decimal cash = v.F.Money;  // ↳ Initialisiert cash mit v.F.Money
                run.Last = "Vorbestellung bezahlen";  // ↳ Setzt run.Last auf "Vorbestellung bezahlen"
                if (bill.Block != "" || !v.PayPreorders(bill).Ok) notes.Add($"P1 Szenario Lieferengpass · Vorbestellung nicht bezahlbar · „{bill.Block}“");  // ↳ Ergänzt $"P1 Szenario Lieferengpass ·… in notes, falls bill.Block != "" || !v.PayPreorders(bill…
                else  // ↳ Führt den Alternativzweig aus
                {  // ↳ Beginn von Alternativzweig
                    paid = true;  // ↳ Setzt paid auf true
                    if (cash - v.F.Money != price || bill.Cost != price) notes.Add($"P0 Szenario Lieferengpass · Vorbestellung kostet {cash - v.F.Money} € statt {price} €");  // ↳ Ergänzt $"P0 Szenario Lieferengpass ·… in notes, falls cash - v.F.Money != price || bill.Cost !…
                    if (v.PayPreorders(bill).Ok) notes.Add("P0 Szenario Lieferengpass · Vorbestellung doppelt bezahlt");  // ↳ Ergänzt "P0 Szenario Lieferengpass ·… in notes, falls v.PayPreorders(bill).Ok
                    Fetch();  // ↳ Ruft Fetch auf
                }  // ↳ Ende von Alternativzweig
            }  // ↳ Ende von Bedingung day == gap.Until + 1
            Books(run);  // ↳ Ruft Books mit run auf
            Persist(run, day % 3 == 0);  // ↳ Ruft Persist auf
            v = Reload(run);  // ↳ Setzt v auf Reload(run)
            if (day == gap.Until + 1) break;  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls day == gap.Until + 1
            run.Last = "Tageswechsel";  // ↳ Setzt run.Last auf "Tageswechsel"
            v.F.Forecast = "sun";  // ↳ Setzt v.F.Forecast auf "sun"
            if (!v.Finish().Ok) { notes.Add($"P0 Szenario Lieferengpass · Tageswechsel blockiert · Tag {day}"); break; }  // ↳ Führt den Zweig aus, wenn !v.Finish().Ok
        }  // ↳ Ende von while-Schleife
        Books(run);  // ↳ Ruft Books mit run auf
        notes.AddRange(run.Findings);  // ↳ Ruft notes.AddRange mit run.Findings auf
        if (stage < 2 || orders == 0 || !paid) notes.Add($"P2 Szenario Lieferengpass · unvollständig · Stufe {stage}, {orders} Wasserlieferungen, bezahlt {paid}");  // ↳ Ergänzt $"P2 Szenario Lieferengpass ·… in notes, falls stage < 2 || orders == 0 || !paid
        return (notes, $"Engpass {gap.Supplier.Name} Tag {gap.From} bis {gap.Until} bei {Valley.DryStageName(stage)} · {orders} Wasserlieferungen mit {litres} l je einmal gebucht · Vorbestellung zum Morgen danach einmal bezahlt · Regal einmal aufgefüllt · {run.Saves} Speicherstände");  // ↳ Liefert (notes, $"Engpass {gap.Supplier.Name} Tag…
    }  // ↳ Ende von Shortfall

    // Eight beds, the installations around the house and three employees with all duties: a farm in full swing.
    static (int Sown, List<string> Built) Equip(Valley v, List<string> notes)  // ↳ Definiert Equip mit Rückgabetyp (int Sown, List<string> Built)
    {  // ↳ Beginn von Equip
        string[] crops = ["lettuce", "radish", "carrot", "bean", "tomato"];  // ↳ Initialisiert crops mit ["lettuce", "radish", "carrot", "bean",…
        foreach (var crop in crops) v.F.Seeds[crop] = 40;  // ↳ Verarbeitet jedes crop aus crops
        int sown = 0;  // ↳ Initialisiert sown mit 0
        for (int z = 0; z <= 10 && sown < 8; z += 2)  // ↳ Wiederholt den Schritt, solange z <= 10 && sown < 8
            for (int x = -2; x <= 10 && sown < 8; x += 2)  // ↳ Wiederholt den Schritt, solange x <= 10 && sown < 8
            {  // ↳ Beginn von Zählschleife
                var cell = new Cell(x, z);  // ↳ Initialisiert cell mit ein neues Objekt vom Typ Cell
                if (!v.Order("hoe", cell).Ok) continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !v.Order("hoe", cell).Ok
                Drain(v);  // ↳ Ruft Drain mit v auf
                if (v.Order("sow", cell, crops[sown % crops.Length]).Ok) { Drain(v); sown++; }  // ↳ Führt den Zweig aus, wenn v.Order("sow", cell, crops[sown % crops…
            }  // ↳ Ende von Zählschleife
        var home = v.Home.Door;  // ↳ Initialisiert home mit v.Home.Door
        var built = new List<string>();  // ↳ Initialisiert built mit ein neues Objekt vom Typ List<string>
        foreach (var kind in new[] { "stand", "shed", "pump", "coop", "kitchen", "glass", "pond", "lamp" })  // ↳ Verarbeitet jedes kind aus new[] { "stand", "shed", "pump", "coop",…
        {  // ↳ Beginn von Schleife über new[] { "stand", "shed",…
            bool done = false;  // ↳ Initialisiert done mit false
            for (int r = 4; r < 18 && !done; r++)  // ↳ Wiederholt den Schritt, solange r < 18 && !done
                foreach (var c in new[] { home.Offset(r, 0), home.Offset(-r, 0), home.Offset(0, r), home.Offset(0, -r), home.Offset(r, r), home.Offset(-r, r), home.Offset(r, -r), home.Offset(-r, -r) })  // ↳ Verarbeitet jedes c aus new[] { home.Offset(r, 0), home.Offset(-r,…
                    if (v.Build(kind, c).Ok) { Drain(v); built.Add(kind); done = true; break; }  // ↳ Führt den Zweig aus, wenn v.Build(kind, c).Ok
        }  // ↳ Ende von Schleife über new[] { "stand", "shed",…
        var crew = new (string Key, Contract Kind)[] { ("tomke", Contract.Teilzeit), ("selma", Contract.Vollzeit), ("enno", Contract.Aushilfe) };  // ↳ Initialisiert crew mit new (string Key, Contract Kind)[] {…
        foreach (var (key, kind) in crew)  // ↳ Setzt Equip fort
            if (!v.Engage(key, kind).Ok || !v.SetDuties(key, (1 << Valley.StaffTools.Length) - 1, true).Ok)  // ↳ Ergänzt $"P2 Großhof · {key} nicht… in notes, falls !v.Engage(key, kind).Ok || !v.SetDuties…
                notes.Add($"P2 Großhof · {key} nicht eingestellt");  // ↳ Ergänzt $"P2 Großhof · {key} nicht… in notes
        return (sown, built);  // ↳ Liefert (sown, built)
    }  // ↳ Ende von Equip

    // The same job must never be worked twice at once: one target, one tool, one person.
    static int Twice(Trial run)  // ↳ Definiert Twice mit Rückgabetyp int
    {  // ↳ Beginn von Twice
        var v = run.V;  // ↳ Initialisiert v mit run.V
        int doubled = 0;  // ↳ Initialisiert doubled mit 0
        var jobs = v.Crew.Select(w => w.Body).Append(v.Player).Append(v.Helper)  // ↳ Initialisiert jobs mit eine Liste aus v.Crew.Select(w => w.Body).Append(v.Player…
            .SelectMany(a => a.Jobs.Take(1).Select(j => (a.Name, j.Tool, j.Goal))).ToList();  // ↳ Ergänzt die Argumente von v.Crew.Select(w => w.Body)…
        foreach (var g in jobs.GroupBy(j => (j.Tool, j.Goal)).Where(g => g.Count() > 1 && g.Key.Tool is "water" or "roots" or "weed" or "feed" or "harvest" or "pick"))  // ↳ Verarbeitet jedes g aus jobs.GroupBy(j => (j.Tool, j.Goal)).Where…
        {  // ↳ Beginn von Schleife über jobs.GroupBy(j => (j.Tool, j…
            doubled++;  // ↳ Erhöht doubled um eins
            run.Note("P1 Doppelte Arbeit", $"{g.Key.Tool} auf {g.Key.Goal} von {string.Join(" und ", g.Select(j => j.Name))}");  // ↳ Ruft run.Note auf
        }  // ↳ Ende von Schleife über jobs.GroupBy(j => (j.Tool, j…
        return doubled;  // ↳ Liefert doubled
    }  // ↳ Ende von Twice

    // Scenario 10 of the audit: a large farm with three employees, installations and planted beds.
    // At noon the farm is saved and the copy plays on next to the original mid-shift; every evening the
    // loaded copy carries on. Nobody does the same job twice, every shift is paid once.
    internal static (List<string> Notes, string Summary) BigFarm(int days = 6, uint seed = 263)  // ↳ Definiert BigFarm mit Rückgabetyp (List<string> Notes, string Summary)
    {  // ↳ Beginn von BigFarm
        var notes = new List<string>();  // ↳ Initialisiert notes mit ein neues Objekt vom Typ List<string>
        var run = new Trial(seed, 0) { Day = 1 };  // ↳ Initialisiert run mit ein neues Objekt vom Typ Trial
        var v = run.V;  // ↳ Initialisiert v mit run.V
        v.F.Money = 20000;  // ↳ Setzt v.F.Money auf 20000
        run.Opening = v.F.Money;  // ↳ Setzt run.Opening auf v.F.Money
        var (sown, built) = Equip(v, notes);  // ↳ Setzt var (sown, built) auf Equip(v, notes)
        if (sown < 4 || built.Count < 5 || notes.Count > 0)  // ↳ Liefert ([.. notes, $"P2 Szenario Großhof ·…, falls sown < 4 || built.Count < 5 || notes…
            return ([.. notes, $"P2 Szenario Großhof · Vorbedingung fehlt · {sown} Beete, {built.Count} Anlagen ({string.Join(", ", built)})"], "");  // ↳ Liefert ([.. notes, $"P2 Szenario Großhof ·…
        Books(run);  // ↳ Ruft Books mit run auf
        int doubled = 0, noon = 0, size = 0;  // ↳ Legt doubled, noon, size vom Typ int an
        for (int n = 0; n < days; n++)  // ↳ Wiederholt den Schritt, solange n < days
        {  // ↳ Beginn von Zählschleife
            int day = v.F.Day;  // ↳ Initialisiert day mit v.F.Day
            run.Last = "Schichtbuchung enno";  // ↳ Setzt run.Last auf "Schichtbuchung enno"
            if (v.Employee("enno") is { } helper && helper.Sick < day && v.BookShift("enno", day, 5 * ((int)Math.Ceiling(v.F.Minutes / 5) + 2), 360) is { Ok: false } refused)  // ↳ Ergänzt $"P2 Szenario Großhof · Schicht… in notes, falls v.Employee("enno") is { } helper &&…
                notes.Add($"P2 Szenario Großhof · Schicht für enno abgelehnt · Tag {day} · {v.F.Minutes:0} min · {refused.Message}");  // ↳ Ergänzt $"P2 Szenario Großhof · Schicht… in notes
            bool saved = false;  // ↳ Initialisiert saved mit false
            for (int i = 0; i < 4000 && v.F.Day == day && v.F.Minutes < 1140; i++)  // ↳ Wiederholt den Schritt, solange i < 4000 && v.F.Day == day && v.F.Minutes…
            {  // ↳ Beginn von Zählschleife
                v.Advance(.5);  // ↳ Rückt die Simulation um .5 vor
                doubled += Twice(run);  // ↳ Ergänzt doubled um Twice(run)
                if (!saved && v.F.Minutes >= 720)  // ↳ Führt den Zweig aus, wenn !saved && v.F.Minutes >= 720
                {  // ↳ Beginn von Bedingung !saved && v.F.Minutes >= 720
                    saved = true; noon++;  // ↳ Setzt saved auf true
                    run.Last = "Speichern mitten in der Schicht";  // ↳ Setzt run.Last auf "Speichern mitten in der Schicht"
                    Persist(run, true);  // ↳ Ruft Persist auf
                }  // ↳ Ende von Bedingung !saved && v.F.Minutes >= 720
                Books(run);  // ↳ Ruft Books mit run auf
            }  // ↳ Ende von Zählschleife
            Drain(v);  // ↳ Ruft Drain mit v auf
            run.Last = "Tageswechsel";  // ↳ Setzt run.Last auf "Tageswechsel"
            if (!v.Finish().Ok) { notes.Add($"P0 Szenario Großhof · Tageswechsel blockiert · Tag {day}"); break; }  // ↳ Führt den Zweig aus, wenn !v.Finish().Ok
            Books(run);  // ↳ Ruft Books mit run auf
            foreach (var g in v.Payroll.Where(p => p.Day == day && p.Kind == "Schicht").GroupBy(p => p.Who).Where(g => g.Count() > 1))  // ↳ Verarbeitet jedes g aus v.Payroll.Where(p => p.Day == day && p…
                notes.Add($"P0 Szenario Großhof · {g.Key} bekommt die Schicht von Tag {day} {g.Count()}-mal bezahlt");  // ↳ Ergänzt $"P0 Szenario Großhof · {g.Key}… in notes
            v.FlushNotes();  // ↳ Ruft v.FlushNotes auf
            size = Math.Max(size, ValleyStore.Encode(v).Length);  // ↳ Setzt size auf den größeren Wert aus (size, ValleyStore.Encode(v).Length)
            Persist(run, false);  // ↳ Ruft Persist auf
            v = Reload(run);  // ↳ Setzt v auf Reload(run)
        }  // ↳ Ende von Zählschleife
        notes.AddRange(run.Findings);  // ↳ Ruft notes.AddRange mit run.Findings auf
        var totals = v.StaffTotals;  // ↳ Initialisiert totals mit v.StaffTotals
        if (totals.Tasks == 0) notes.Add("P2 Szenario Großhof · Angestellte haben nichts erledigt");  // ↳ Ergänzt "P2 Szenario Großhof ·… in notes, falls totals.Tasks == 0
        return (notes, $"Großhof {days} Tage mit {sown} Beeten, {built.Count} Anlagen und 3 Angestellten · {totals.Shifts} Schichten je einmal bezahlt · {totals.Tasks} Aufträge ohne doppelte Arbeit · {noon} Speicherstände im Dienst weitergespielt · bis {size / 1024} KB");  // ↳ Liefert (notes, $"Großhof {days} Tage mit {sown}…
    }  // ↳ Ende von BigFarm

    // The permanent short form for the full core run: five farms (manual start, credit rules, strict nature, crew on duty,
    // contract with farm rules and crop insurance),
    // one frame-rate comparison and the targeted cases. Fails on every finding of class P0 to P2.
    public static void Check()  // ↳ Definiert die Aktion Check
    {  // ↳ Beginn von Check
        var findings = new List<string>();  // ↳ Initialisiert findings mit ein neues Objekt vom Typ List<string>
        int done = 0, refused = 0, saves = 0, days = 0, steps = 0, crew = 0;  // ↳ Legt done, refused, saves, days, steps, crew vom Typ int an
        Asked = Daily = 0;  // ↳ Setzt Asked auf Daily = 0
        var replays = new List<(uint Seed, int Variant, string State)>();  // ↳ Initialisiert replays mit ein neues Objekt vom Typ List<(uint Seed, int Variant, string State…
        int paper = 0;  // ↳ Initialisiert paper mit 0
        for (uint g = 0; g < 5; g++)  // ↳ Wiederholt den Schritt, solange g < 5
        {  // ↳ Beginn von Zählschleife
            var run = Play(11 + g * 7919, 500, (int)g);  // ↳ Initialisiert run mit Play(11 + g * 7919, 500, (int)g)
            if (g is 0 or 3 or 4) replays.Add((11 + g * 7919, (int)g, Raw(run.V)));  // ↳ Ergänzt (11 + g * 7919, (int)g, Raw(run… in replays, falls g is 0 or 3 or 4
            if (g == 4) paper = run.Cover.Where(c => c.Key is "Liefervertrag" or "Regelvorschlag bestätigen" or "Ernteversicherung").Sum(c => c.Value.Ok);  // ↳ Setzt paper auf die Summe für run.Cover.Where(c => c.Key is…, falls g == 4
            findings.AddRange(run.Findings);  // ↳ Ruft findings.AddRange mit run.Findings auf
            done += run.Done; refused += run.Refused; saves += run.Saves; days += run.Days; steps += run.Steps;  // ↳ Ergänzt done um run.Done
            crew += run.Cover.Where(c => c.Key.StartsWith("Personalauftrag") || c.Key.StartsWith("Übergabe")).Sum(c => c.Value.Ok);  // ↳ Ergänzt crew um run.Cover.Where(c => c.Key…
        }  // ↳ Ende von Zählschleife
        if (crew == 0) findings.Add("P2 Zufallshof mit Personal · kein Personalauftrag ausgeführt");  // ↳ Ergänzt "P2 Zufallshof mit Personal ·… in findings, falls crew == 0
        if (paper == 0) findings.Add("P2 Vertragshof · weder Vertrag noch Regelvorschlag oder Versicherung ausgeführt");  // ↳ Ergänzt "P2 Vertragshof · weder Vertrag… in findings, falls paper == 0
        // Same start value, same course: nothing outside the save carries over from one farm to the next.
        foreach (var (seed, variant, before) in replays)  // ↳ Setzt Check fort
        {  // ↳ Beginn von Check
            string twice = Raw(Play(seed, 500, variant).V);  // ↳ Initialisiert twice mit Raw(Play(seed, 500, variant).V)
            if (before != twice && Diff(before, twice) is var replay && replay != "gleich") findings.Add($"P1 Gleicher Startwert, anderer Verlauf · Variante {variant} · {replay}");  // ↳ Ergänzt $"P1 Gleicher Startwert, anderer… in findings, falls before != twice && Diff(before, twice)…
        }  // ↳ Ende von Check
        VillageTests.VisitFrames();  // ↳ Verlangt identische Ruhezeiten und Wege schon während des Besuchs und nach dem Laden.
        var pace = Pace(41, 600, 300);  // ↳ Initialisiert pace mit Pace(41, 600, 300)
        findings.AddRange(pace);  // ↳ Ruft findings.AddRange mit pace auf
        findings.AddRange(Cases());  // ↳ Ruft findings.AddRange mit Cases() auf
        findings.AddRange(GoodsCases());  // ↳ Ruft findings.AddRange mit GoodsCases() auf
        findings.AddRange(DutiesCases());  // ↳ Ruft findings.AddRange mit DutiesCases() auf
        findings.AddRange(ReservationCases());  // ↳ Prüft Neuvergabe, Dienstende und gezielte Doppelbelegungen.
        findings.AddRange(SaltOnce());  // ↳ Ruft findings.AddRange mit SaltOnce() auf
        findings.AddRange(InsuredOnce());  // ↳ Ruft findings.AddRange mit InsuredOnce() auf
        var (minds, mindSummary) = Minds(8);  // ↳ Setzt var (minds, mindSummary) auf Minds(8)
        var (shortfall, shortSummary) = Shortfall();  // ↳ Setzt var (shortfall, shortSummary) auf Shortfall()
        var (farm, farmSummary) = BigFarm(7);  // ↳ Setzt var (farm, farmSummary) auf BigFarm(7)
        var (legacy, legacySummary) = Legacy(100);  // ↳ Setzt var (legacy, legacySummary) auf Legacy(100)
        findings.AddRange(minds); findings.AddRange(shortfall); findings.AddRange(farm); findings.AddRange(legacy);  // ↳ Ruft findings.AddRange mit minds auf
        var serious = findings.Where(f => !f.StartsWith("P3")).ToList();  // ↳ Initialisiert serious mit eine Liste aus findings.Where(f => !f.StartsWith("P3"))
        if (serious.Count > 0) throw new InvalidOperationException("Logikprüfung · " + string.Join(" | ", serious));  // ↳ Bricht mit new InvalidOperationException… ab, falls serious.Count > 0
        Console.WriteLine($"OK LOGIKPRÜFUNG · 5 Zufallshöfe, einer mit Personal im Dienst, einer mit Vertrag, Regeln und Versicherung · {steps} Schritte · {done} ausgeführt · {crew} Personalaufträge und Übergaben · {paper} Verträge, Regelvorschläge und Policen · {refused} abgelehnt ohne Nebenwirkung · {saves} Speicherstände geladen und weitergespielt · {Asked} Auskünfte zum nächsten Schritt ohne Nebenwirkung, {Daily} davon auf dem laufenden Hof · {days} Tagesabschlüsse ohne Geld ohne Buchung · gleicher Startwert gleicher Verlauf · Bildrate 600 s bis 1/60 s gleiche Kasse und Bestände · Abbau bei Wurzelpflege gesperrt und nach Abbruch frei · Salz kostet die Güte einmal, auch in der Ernteversicherung · jede Ware nach jedem Schritt in genau einer Charge und nie doppelt verplant · Angestellte nie krank, in Fortbildung, im Urlaub oder gegangen im Dienst, höchstens eine Tagesplanung · Personal, Gießkanne, Schubkarre und Arbeitsziele nach Laden, Abbruch, Neuvergabe und Schichtwechsel mit neun Gegenproben · Gießdienst nach Aufgabenwechsel · manuelle Vergabe, automatische Auswahl und exklusive Kanne · {mindSummary} · {shortSummary} · {farmSummary} · {legacySummary} · {findings.Count} Hinweise P3");  // ↳ Bestätigt nach dem Gesamtlauf auch die getrennte Prüfung der manuellen und automatischen Vergabe.
    }  // ↳ Ende von Check

    public static void Frames(uint seed, double horizon)  // ↳ Definiert die Aktion Frames
    {  // ↳ Beginn von Frames
        foreach (var n in Pace(seed, horizon)) Console.WriteLine("BEFUND " + n);  // ↳ Verarbeitet jedes n aus Pace(seed, horizon)
    }  // ↳ Ende von Frames

    public static void Run(int games = 6, int steps = 600, uint first = 1, bool verbose = true, int variant = -1)  // ↳ Definiert die Aktion Run
    {  // ↳ Beginn von Run
        var findings = new List<string>();  // ↳ Initialisiert findings mit ein neues Objekt vom Typ List<string>
        var cover = new Dictionary<string, (int Ok, int No)>();  // ↳ Initialisiert cover mit ein neues Objekt vom Typ Dictionary<string, (int Ok, int No)>
        var why = new Dictionary<string, string>();  // ↳ Initialisiert why mit ein neues Objekt vom Typ Dictionary<string, string>
        int refused = 0, done = 0, saves = 0, days = 0;  // ↳ Legt refused, done, saves, days vom Typ int an
        Asked = Daily = 0;  // ↳ Setzt Asked auf Daily = 0
        for (uint g = 0; g < games; g++)  // ↳ Wiederholt den Schritt, solange g < games
        {  // ↳ Beginn von Zählschleife
            var run = Play(first + g * 7919, steps, variant >= 0 ? variant : (int)(g % 5));  // ↳ Initialisiert run mit Play(first + g * 7919, steps, variant >= 0…
            findings.AddRange(run.Findings);  // ↳ Ruft findings.AddRange mit run.Findings auf
            refused += run.Refused; done += run.Done; saves += run.Saves; days += run.Days;  // ↳ Ergänzt refused um run.Refused
            foreach (var (k, c) in run.Cover) { var t = cover.GetValueOrDefault(k); cover[k] = (t.Ok + c.Ok, t.No + c.No); }  // ↳ Setzt Run fort
            foreach (var (k, m) in run.Why) why[k] = m;  // ↳ Setzt Run fort
        }  // ↳ Ende von Zählschleife
        for (uint g = 0; g < Math.Min(games, 4); g++) findings.AddRange(Pace(first + 31 * g + 5));  // ↳ Wiederholt den Schritt, solange g < Math.Min(games, 4)
        findings.AddRange(Cases());  // ↳ Ruft findings.AddRange mit Cases() auf
        findings.AddRange(GoodsCases());  // ↳ Ruft findings.AddRange mit GoodsCases() auf
        findings.AddRange(DutiesCases());  // ↳ Ruft findings.AddRange mit DutiesCases() auf
        findings.AddRange(ReservationCases());  // ↳ Prüft Neuvergabe, Dienstende und gezielte Doppelbelegungen.
        findings.AddRange(SaltOnce());  // ↳ Ruft findings.AddRange mit SaltOnce() auf
        findings.AddRange(InsuredOnce());  // ↳ Ruft findings.AddRange mit InsuredOnce() auf
        foreach (var (notes, summary) in new[] { Minds(8), Shortfall(), BigFarm(7), Legacy(100) })  // ↳ Setzt Run fort
        {  // ↳ Beginn von Run
            findings.AddRange(notes);  // ↳ Ruft findings.AddRange mit notes auf
            if (verbose && summary != "") Console.WriteLine("SZENARIO " + summary);  // ↳ Gibt "SZENARIO " + summary aus, falls verbose && summary != ""
        }  // ↳ Ende von Run
        foreach (var f in findings) Console.WriteLine("BEFUND " + f);  // ↳ Verarbeitet jedes f aus findings
        if (verbose) foreach (var (k, c) in cover.OrderBy(e => e.Key)) Console.WriteLine($"ABDECKUNG {k} · {c.Ok} ausgeführt · {c.No} abgelehnt" + (c.Ok == 0 && why.TryGetValue(k, out var m) ? $" · zuletzt „{m}“" : ""));  // ↳ Führt den Zweig aus, wenn verbose
        Console.WriteLine($"Logikprüfung · {games} Zufallshöfe · {games * steps} Schritte · {done} ausgeführt · {refused} abgelehnt · {saves} Speicherstände · {Asked} Auskünfte, {Daily} auf dem laufenden Hof · {days} Tageswechsel · {findings.Count} Befunde");  // ↳ Gibt $"Logikprüfung · {games}… aus
    }  // ↳ Ende von Run
}  // ↳ Ende von LogicAudit
