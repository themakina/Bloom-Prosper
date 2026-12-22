using Bloom;  // ↳ Waren, Euro und Ergebnisse des Spielkerns.

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Dauerlauf (BP-115.02), jüngere Systeme: Bis zum 22.12. spielte der Dauerlauf Weidetiere, Streifzug ins Umland,
// Handelssorten, den runden Wiesenpinsel, Freundschaften, Dorfanfragen und die Frist des Meisterbriefs nicht, nur
// ihre Einzelproben und Griffe auf Zeit im Scratch. Diese Griffe spielen sie wie eine Person über die gewöhnlichen
// Befehle des Spiels: Offenstall bauen, Tiere kaufen, Heu, Wasser, Pflege, Mist, Schur, Melken, Spinnen, Käse und
// Joghurt; Streifzüge in Wald und Bach; Handelssaat kaufen und säen; mähen, Grasnarbe abtragen und Rasen säen; mit
// dem Dorf plaudern und schenken; Dorfanfragen beliefern. Vorschau und Ausführung müssen übereinstimmen, jede
// Ablehnung bleibt ohne Nebenwirkung. Die Griffe ziehen ihre Zufallszahlen aus einer eigenen Folge, damit die
// bisherigen Griffe des Laufs ihre Würfe behalten, solange der Hof gleich verläuft.
static partial class LogicAudit  // ↳ Erweitert die Logikprüfung um die jüngeren Systeme im Dauerlauf.
{  // ↳ Beginn von LogicAudit
    // Zähler und eigene Zufallsfolge der jüngeren Systeme je Hof.
    sealed class Youth(uint seed)  // ↳ Wird für jeden Hof neu angelegt.
    {  // ↳ Beginn von Youth
        public readonly Random R = new(unchecked((int)(seed * 2654435761u ^ 0x4A554E47u)));  // ↳ Eigene Folge, getrennt von den Würfen der übrigen Griffe.
        public int Herding, Bought, Wool, Milk, Made, Forays, Finds, Sorts, Strokes, Chats, Gifts, Requests;  // ↳ Angenommene Griffe je System.
        public int Refused;  // ↳ Ablehnungen nach bereiter Vorschau, sie werden zusätzlich als Befund gemeldet.
        public int Late;  // ↳ Ablehnungen, die nur der Befehl prüft, etwa der Weg spät am Abend.
        public int MidForay, MidHerd;  // ↳ Speicherstände mitten im Streifzug und mitten in einer Arbeit am Offenstall.
        public string Line(Valley v) =>  // ↳ Kurzer Bericht für Jahres- und Ergebniszeilen.
            $"Weidetiere {v.S.Pasture?.Animals ?? 0} ({Bought} gekauft, {v.S.Pasture?.Lost ?? 0} gestorben, {Herding} Arbeiten, {Wool} Wolle, {Milk} l Milch, {Made} verarbeitet) · " +  // ↳ Weidetiere mit den Verlusten aus Hunger und Durst.
            $"{Forays} Streifzüge mit {Finds} Funden · {Sorts} Handelssorten gekauft · {Strokes} Wiesenspuren · {Chats} Gespräche, {Gifts} Geschenke · {Requests} Dorfanfragen";  // ↳ Übrige Systeme.
    }  // ↳ Ende von Youth

    // Ein Griff mit Vorschau: ist die Vorschau bereit, muss der Befehl angenommen werden. Wie Do wartet der Griff das
    // Ende der Arbeit ab, bei etwa jedem fünften Auftrag mit einem Speicherstand mitten in der Arbeit (Midway).
    // arrival erkennt Ablehnungen, die erst der Befehl prüft, weil sie den Weg brauchen: Weg und Arbeit vor Mitternacht
    // bei den Weidetieren (wie am Bienenstand, ApiaryTests „Weg vor Mitternacht“). „Hingehen“ hat keine Vorschau, das
    // Fenster nennt jeden Grund erst beim Klick, etwa die Nachtruhe bei Ankunft oder einen laufenden Besuch.
    static bool Planned(Trial run, Holding h, string name, bool ready, string why, Func<Result> command, Func<string, bool>? arrival = null)  // ↳ Liefert true, wenn der Auftrag angenommen und der Tag nicht vorbei ist.
    {  // ↳ Beginn von Planned
        if (!ready) return false;  // ↳ Eine gesperrte Vorschau führt der Lauf nicht aus.
        var v = run.V;  // ↳ Laufender Hof.
        int day = v.F.Day;  // ↳ Tag, an dem der Auftrag beginnt.
        run.Last = name;  // ↳ Benennt den Schritt für einen späteren Befund.
        int revision = v.Revision, jobs = v.Player.Jobs.Count;  // ↳ Stand und Aufträge vor dem Befehl, eine Ablehnung ändert beides nicht.
        Result r;  // ↳ Ergebnis des Befehls.
        try { r = command(); }  // ↳ Führt den Befehl aus.
        catch (Exception e) when (e is not OutOfMemoryException)  // ↳ Ein Absturz ist ein Befund, der Lauf geht auf einer Kopie weiter.
        {  // ↳ Beginn von Fehlerbehandlung
            run.Note("P0 Absturz", $"{name}: {e.GetType().Name} {e.Message}");  // ↳ Nennt Griff und Ausnahme.
            Recover(run);  // ↳ Setzt auf dem letzten gültigen Stand fort.
            return false;  // ↳ Der Griff ist beendet.
        }  // ↳ Ende von Fehlerbehandlung
        if (!r.Ok && arrival?.Invoke(r.Message) == true)  // ↳ Ablehnung aus der Wegprüfung des Befehls, die Vorschau rechnet ohne Weg.
        {  // ↳ Beginn von Bedingung
            run.Refused++;  // ↳ Zählt die Ablehnung wie Do.
            h.Young.Late++;  // ↳ Zählt die Wegablehnung getrennt.
            if (v.Player.Jobs.Count != jobs || v.Revision != revision) run.Note("P1 Ablehnung mit Nebenwirkung", $"{name}: {r.Message}");  // ↳ Auch diese Ablehnung lässt alles unverändert.
            return false;  // ↳ Nichts weiter zu tun.
        }  // ↳ Ende von Bedingung
        if (!r.Ok)  // ↳ Bereite Vorschau, abgelehnter Befehl.
        {  // ↳ Beginn von Bedingung
            run.Refused++;  // ↳ Zählt die Ablehnung wie Do.
            h.Young.Refused++;  // ↳ Zählt die Abweichung.
            run.Note("P2 Vorschau und Ausführung weichen ab", $"{name}: Vorschau bereit{(why == "" ? "" : " (" + why + ")")}, Ausführung abgelehnt: {r.Message}");  // ↳ Dieselbe Regel wie im Zufallsspiel.
            return false;  // ↳ Nichts weiter zu tun.
        }  // ↳ Ende von Bedingung
        run.Done++;  // ↳ Zählt den angenommenen Auftrag.
        int midway = h.Young.R.Next(5) == 0 ? h.Young.R.Next(1, 240) : -1;  // ↳ Schritt, an dem gespeichert wird, oder kein Speicherstand.
        double start = v.F.Played;  // ↳ Spielzeit bei der Auftragsvergabe.
        for (int i = 0; v.Busy || v.Player.Next != null; i++)  // ↳ Wartet, bis die Hofperson wieder frei ist.
        {  // ↳ Beginn von Zählschleife
            if (i == midway) Midway(run, h);  // ↳ Speichern, laden und beide Kopien ein Stück weiterspielen.
            if (i >= 24000) { run.Note("P1 Auftrag endet nicht", $"{name} nach {(v.F.Played - start) * Valley.ClockRate:0} Spielminuten · {string.Join(", ", v.Player.Jobs.Select(j => j.Tool))}"); v.Cancel(false); break; }  // ↳ Mehr als ein ganzer Spieltag für einen Auftrag gilt als hängend.
            try { v.Advance(.25); }  // ↳ Viertelsekunden wie im Bilanzlauf.
            catch (Exception e) when (e is not OutOfMemoryException)  // ↳ Auch der Spielschritt darf nicht abstürzen.
            {  // ↳ Beginn von Fehlerbehandlung
                run.Note("P0 Absturz", $"Spielschritt während {name}: {e.GetType().Name} {e.Message}");  // ↳ Nennt Griff und Ausnahme.
                Recover(run);  // ↳ Setzt auf dem letzten gültigen Stand fort.
                return false;  // ↳ Der Griff ist beendet.
            }  // ↳ Ende von Fehlerbehandlung
        }  // ↳ Ende von Zählschleife
        h.LongestWait = Math.Max(h.LongestWait, (int)((v.F.Played - start) * Valley.ClockRate));  // ↳ Merkt sich die längste Auftragsdauer.
        Books(run);  // ↳ Jeder Auftrag mit Geld läuft durch dieselbe Kassenprüfung.
        return v.F.Day == day;  // ↳ Angenommen und noch am selben Tag.
    }  // ↳ Ende von Planned

    // Speicherstand mitten in einer Arbeit: speichern, laden, vergleichen und beide Kopien dieselbe Zeit weiterspielen.
    // Wie Persist, aber mit der Dauer aus der eigenen Zufallsfolge. Die laufende Partie spielt mit dem Original weiter.
    static void Midway(Trial run, Holding h)  // ↳ Zählt als Speicherstand des Laufs.
    {  // ↳ Beginn von Midway
        var v = run.V;  // ↳ Laufender Hof.
        if (v.Player.Jobs.FirstOrDefault()?.Tool is { } job) { if (job == Outskirts.Tool) h.Young.MidForay++; else if (Pasture.Job(job)) h.Young.MidHerd++; }  // ↳ Zählt Stände mitten im Streifzug und bei den Weidetieren.
        byte[] saved;  // ↳ Gespeicherter Stand.
        v.FlushNotes();  // ↳ Wie der Client beim Speichern.
        try { saved = ValleyStore.Encode(v); }  // ↳ Dieselbe Prüfung wie beim Speichern im Spiel.
        catch (InvalidDataException e) { run.Note("P0 Spielstand nicht speicherbar", (e.InnerException ?? e).Message); return; }  // ↳ Nennt die verletzte Regel.
        run.Saves++;  // ↳ Zählt den Speicherstand.
        var loaded = ValleyStore.Decode(saved);  // ↳ Geladene Kopie.
        string a = Raw(v), b = Raw(loaded);  // ↳ Beide Stände als Text.
        if (a != b && Diff(Canon(a), Canon(b)) is var change && change != "gleich") run.Note("P1 Laden verändert Zustand", change);  // ↳ Laden darf nichts ändern.
        double seconds = 5 + h.Young.R.Next(120);  // ↳ Fünf bis 124 Spielminuten.
        v.Advance(seconds);  // ↳ Original weiterspielen.
        loaded.Advance(seconds);  // ↳ Kopie gleich lange weiterspielen.
        a = Raw(v); b = Raw(loaded);  // ↳ Beide Stände danach.
        if (a != b && Diff(Canon(a), Canon(b)) is var drift && drift != "gleich") run.Note("P1 Spielverlauf nach Laden abweichend", drift);  // ↳ Beide Kopien verlaufen gleich.
    }  // ↳ Ende von Midway

    // Alle Griffe der jüngeren Systeme in fester Reihenfolge. Liefert false, wenn der Tag dabei endete.
    static bool Young(Trial run, Holding h)  // ↳ Aufruf im vierten Abschnitt des Spieltags nach den Anlagen.
    {  // ↳ Beginn von Young
        if (!run.V.Established) return true;  // ↳ Erst auf dem laufenden Hof, wie Personal und Steuer.
        foreach (var step in new Func<Trial, Holding, bool>[] { Grazing, Roam, Varieties, Meadow, Village, Errand })  // ↳ Weidetiere, Umland, Handelssaat, Wiese, Dorf, Anfragen.
            if (!step(run, h) || run.V.F.Day != run.Day) return false;  // ↳ Nach Mitternacht beginnt der nächste Tag mit eigener Planung.
        return true;  // ↳ Der Tag läuft weiter.
    }  // ↳ Ende von Young

    static int Held(Valley v, string k) => v.F.Stock(k, 0) + v.F.Stock(k, 1) + v.F.Stock(k, 2);  // ↳ Bestand einer Ware über alle Güten in Korb und Haus.

    // Eine Arbeit am Offenstall oder im Landhaus über Vorschau und Planungsbefehl.
    static bool Herd(Trial run, Holding h, int site, string tool, string key = "", int grade = 0, int units = 0)  // ↳ Liefert true bei angenommener Arbeit am selben Tag.
    {  // ↳ Beginn von Herd
        var v = run.V;  // ↳ Laufender Hof.
        var quote = Quote(run, "Vorschau " + tool, () => v.PreviewHerding(site, tool, key, grade, units));  // ↳ Die Vorschau darf nichts verändern.
        if (!quote.Ok) return false;  // ↳ Gesperrte Arbeit auslassen.
        bool ok = Planned(run, h, $"{tool} am Offenstall", true, "", () => v.Herding(site, tool, key, grade, units),  // ↳ Dieselbe Prüfung im Befehl.
            m => m == "Mit dem Weg reicht die Zeit heute nicht mehr.");  // ↳ Den Weg rechnet erst der Befehl, wie am Bienenstand.
        if (ok || run.V.F.Day != run.Day) h.Young.Herding++;  // ↳ Zählt die angenommene Arbeit.
        return ok;  // ↳ Weiter, solange der Tag läuft.
    }  // ↳ Ende von Herd

    // Am Morgen zuerst die Tränken, wie „Heute am Hof“ es verlangt (BP-052.02): bis zu zwei Tränkengänge je Offenstall,
    // dem für die Nacht Wasser fehlt, bevor Beete gegossen werden und Gießschichten beginnen. Bis zum 22.12. füllte der
    // Lauf die Tränke erst am Nachmittag, oft aus einem leeren Brunnen, und die Tiere verdursteten.
    static void Troughs(Trial run, Holding h)  // ↳ Läuft vor dem Markt im ersten Abschnitt des Tages.
    {  // ↳ Beginn von Troughs
        foreach (var fold in Mine(run.V, Pasture.Kind).ToArray())  // ↳ Jeder eigene Offenstall.
            for (int i = 0; i < 2 && run.V.F.Day == run.Day && run.V.HerdAt(fold.Id) is { } herd && run.V.Lacking(herd) > 0; i++)  // ↳ Höchstens zwei Gänge, solange Wasser für die Nacht fehlt.
                if (!Herd(run, h, fold.Id, "pas_water")) break;  // ↳ Gesperrt, etwa weil die Kanne beim Personal ist.
    }  // ↳ Ende von Troughs

    // Weidetiere: ein Offenstall ab gefestigter Kasse, bis zu drei Tiere, Heu, Wasser, Pflege, Mist, Schur, Melken,
    // verdorbenes Heu, Kompost und ab und zu die Abgabe eines Tiers. Wolle und Milch werden im Landhaus verarbeitet.
    static bool Grazing(Trial run, Holding h)  // ↳ Liefert false, wenn der Tag dabei endete.
    {  // ↳ Beginn von Grazing
        var v = run.V;  // ↳ Laufender Hof.
        var y = h.Young;  // ↳ Zähler und Zufallsfolge.
        if (!Mine(v, Pasture.Kind).Any())  // ↳ Noch kein Offenstall.
        {  // ↳ Beginn von Bedingung
            if (v.F.Money >= v.NextPrice(Pasture.Kind) + 500 && Mine(v, "hive").Any()) Place(run, h, Pasture.Kind, 500);  // ↳ Nach dem Bienenstand und mit Rücklage.
            return v.F.Day == run.Day;  // ↳ Die Tiere kommen frühestens am nächsten Tag.
        }  // ↳ Ende von Bedingung
        foreach (var fold in Mine(v, Pasture.Kind).ToArray())  // ↳ Jeder eigene Offenstall.
        {  // ↳ Beginn von Schleife über Offenställe
            v = run.V;  // ↳ Nach einem Neubeginn gilt der geladene Hof.
            if (v.HerdAt(fold.Id) is not { } herd) continue;  // ↳ Inzwischen abgebaut.
            int count = herd.Animals.Count;  // ↳ Tiere vor dem Kauf.
            if (count < 3 && v.F.Money > 450 && Herd(run, h, fold.Id, "pas_buy", count % 2 == 0 ? "schaf" : "ziege") && v.HerdAt(fold.Id)?.Animals.Count > count) y.Bought++;  // ↳ Abwechselnd Schaf und Ziege.
            if (run.V.F.Day != run.Day) return false;  // ↳ Tageswechsel beendet die Runde.
            v = run.V;  // ↳ Nach einem Neubeginn gilt der geladene Hof.
            if (v.S.Pasture is { } p && p.HayDays(v.F.Day) is >= 0 and < 6 && v.F.Money > 80)  // ↳ Heu für weniger als sechs Tage.
            {  // ↳ Beginn von Bedingung Heu
                int bales = Math.Min(Pasture.MaxBales, (p.Loft - p.Stored) / Pasture.BaleGrams);  // ↳ Was auf den Heuboden passt.
                if (bales > 0) Herd(run, h, fold.Id, "pas_hay", units: bales);  // ↳ Kauft ganze Ballen.
            }  // ↳ Ende von Bedingung Heu
            foreach (string tool in new[] { "pas_water", "pas_care", "pas_muck", "pas_shear", "pas_milk", "pas_sort", "pas_compost" })  // ↳ Pflege und Ernte in fester Reihenfolge.
            {  // ↳ Beginn von Schleife über Arbeiten
                if (run.V.F.Day != run.Day) return false;  // ↳ Tageswechsel beendet die Runde.
                int wool = Held(run.V, "wolle"), milk = Held(run.V, "milch");  // ↳ Bestand vor der Arbeit.
                if (Herd(run, h, fold.Id, tool))  // ↳ Nur bereite Arbeiten.
                {  // ↳ Beginn von Bedingung
                    y.Wool += Math.Max(0, Held(run.V, "wolle") - wool);  // ↳ Geschorene Portionen.
                    y.Milk += Math.Max(0, Held(run.V, "milch") - milk);  // ↳ Gemolkene Liter.
                }  // ↳ Ende von Bedingung
            }  // ↳ Ende von Schleife über Arbeiten
            v = run.V;  // ↳ Nach einem Neubeginn gilt der geladene Hof.
            if (y.R.Next(240) == 0 && v.HerdAt(fold.Id) is { Animals.Count: > 1 } many) Herd(run, h, fold.Id, "pas_give", many.Animals[0].Id.ToString(System.Globalization.CultureInfo.InvariantCulture));  // ↳ Selten ein Tier abgeben.
        }  // ↳ Ende von Schleife über Offenställe
        if (run.V.F.Day != run.Day) return false;  // ↳ Tageswechsel beendet die Runde.
        v = run.V;  // ↳ Nach einem Neubeginn gilt der geladene Hof.
        for (int q = 2; q >= 0; q--)  // ↳ Beste Güte zuerst.
        {  // ↳ Beginn von Schleife über Güten
            int wool = v.FreeIngredient("wolle", q), milk = v.FreeIngredient("milch", q);  // ↳ Freie Wolle und Milch im Haus.
            if (wool >= 1 && y.R.Next(2) == 0 && Herd(run, h, v.Home.Id, "pas_spin", grade: q, units: Math.Min(wool, Pasture.MaxSpin))) y.Made++;  // ↳ Garn aus einer oder zwei Portionen.
            if (run.V.F.Day != run.Day) return false;  // ↳ Tageswechsel beendet die Runde.
            v = run.V;  // ↳ Nach einem Neubeginn gilt der geladene Hof.
            milk = v.FreeIngredient("milch", q);  // ↳ Milch nach dem Spinnen.
            if (milk >= Pasture.MilkPerCheese && y.R.Next(2) == 0 && Herd(run, h, v.Home.Id, "pas_cheese", grade: q, units: Math.Min(milk / Pasture.MilkPerCheese, Pasture.MaxCheese))) y.Made++;  // ↳ Frischkäse aus je zwei Litern.
            else if (milk >= 1 && Herd(run, h, v.Home.Id, "pas_yogurt", grade: q, units: Math.Min(milk, Pasture.MaxYogurt))) y.Made++;  // ↳ Sonst Joghurt aus ein bis zwei Litern.
            if (run.V.F.Day != run.Day) return false;  // ↳ Tageswechsel beendet die Runde.
            v = run.V;  // ↳ Nach einem Neubeginn gilt der geladene Hof.
        }  // ↳ Ende von Schleife über Güten
        return true;  // ↳ Der Tag läuft weiter.
    }  // ↳ Ende von Grazing

    // Streifzug ins Umland: Angel ab etwas Kasse, dann an jedem dritten Tag etwa ein Gang in Wald oder an den Bach.
    static bool Roam(Trial run, Holding h)  // ↳ Liefert false, wenn der Tag dabei endete.
    {  // ↳ Beginn von Roam
        var v = run.V;  // ↳ Laufender Hof.
        var y = h.Young;  // ↳ Zähler und Zufallsfolge.
        if (y.R.Next(3) != 0) return true;  // ↳ Nicht jeden Tag.
        if (v.PreviewForay(Outskirts.Brook).Problem.StartsWith("Kaufe zuerst eine Angel", StringComparison.Ordinal) && v.F.Money > 150)  // ↳ Ohne Angel kein Bach.
        {  // ↳ Beginn von Bedingung
            run.Last = "Angel";  // ↳ Benennt den Schritt.
            try { v.BuyRod(); } catch (Exception e) when (e is not OutOfMemoryException) { run.Note("P0 Absturz", $"Angel: {e.GetType().Name} {e.Message}"); }  // ↳ Kauf ohne Weg.
            Books(run);  // ↳ Die Angel geht durch dieselbe Kassenprüfung.
        }  // ↳ Ende von Bedingung
        string place = y.R.Next(2) == 0 ? Outskirts.Forest : Outskirts.Brook;  // ↳ Wald oder Bach.
        var quote = Quote(run, "Streifzug", () => v.PreviewForay(place));  // ↳ Die Vorschau darf nichts verändern.
        int stock = v.Stock;  // ↳ Lagerbestand vor dem Gang.
        bool ok = Planned(run, h, "Streifzug " + place, quote.Ok, quote.Finds, () => v.Foray(quote));  // ↳ Genau das gezeigte Angebot.
        if (quote.Ok && (ok || run.V.F.Day != run.Day)) { y.Forays++; y.Finds += Math.Max(0, run.V.Stock - stock); }  // ↳ Zählt Gang und heimgebrachte Stück.
        return run.V.F.Day == run.Day;  // ↳ Der Streifzug kann bis in den Abend dauern.
    }  // ↳ Ende von Roam

    // Handelssorten: etwa alle zwei Wochen eine Sorte einer Kultur der Jahreszeit kaufen und abholen. Die Lieferung legt
    // die Linie an und wählt sie, gesät wird mit den gewöhnlichen Aussaaten des Laufs. Abgeholt wird wie mit „Selbst
    // verladen“ in der Warenausgabe nur, wenn die Routenvorschau frei ist. Sonst wartet der Einkauf auf den nächsten Griff.
    static bool Varieties(Trial run, Holding h)  // ↳ Liefert false, wenn der Tag dabei endete.
    {  // ↳ Beginn von Varieties
        var v = run.V;  // ↳ Laufender Hof.
        var y = h.Young;  // ↳ Zähler und Zufallsfolge.
        if (v.PendingPurchase is { Carrier: -1 }) return Fetch(run, h, "Abholung");  // ↳ Eine offene Abholung zuerst erledigen.
        if (y.R.Next(14) != 0 || v.F.Money < 300 || v.PendingPurchase != null) return true;  // ↳ Selten, mit Rücklage und ohne offene Abholung.
        var choice = Valley.Library.TradeVarieties.Values.Where(s => Valley.Content.Goods[s.Crop].Season.Contains(v.F.Season) && v.InSeason(s.Id)).OrderBy(s => s.Id, StringComparer.Ordinal).ToArray();  // ↳ Sorten für Kulturen der Jahreszeit.
        if (choice.Length == 0) return true;  // ↳ Nichts Passendes im Regal.
        var sort = choice[y.R.Next(choice.Length)];  // ↳ Eine Sorte.
        var basket = Quote(run, "Handelssorte", () => v.QuoteBasket([new BasketLine(sort.Id, 1 + y.R.Next(3))]));  // ↳ Die Vorschau darf nichts verändern.
        if (basket.Block != "" || basket.Cost > v.F.Money - 200) return true;  // ↳ Nur mit Rücklage.
        run.Last = "Kauf " + sort.Id;  // ↳ Benennt den Schritt.
        Result paid;  // ↳ Ergebnis der Kasse im Fachmarkt.
        try { paid = v.Checkout(basket); }  // ↳ Bezahlen wie im Fenster.
        catch (Exception e) when (e is not OutOfMemoryException) { run.Note("P0 Absturz", $"Kauf {sort.Id}: {e.GetType().Name} {e.Message}"); Recover(run); return false; }  // ↳ Ein Absturz ist ein Befund.
        Books(run);  // ↳ Kassenprüfung nach dem Kauf.
        if (!paid.Ok) { run.Note("P2 Vorschau und Ausführung weichen ab", $"Kauf {sort.Id}: Vorschau frei, Kasse abgelehnt: {paid.Message}"); y.Refused++; return true; }  // ↳ Freie Vorschau, abgelehnte Kasse.
        y.Sorts++;  // ↳ Zählt den Kauf.
        return Fetch(run, h, "Abholung " + sort.Id);  // ↳ Abholen und einlagern.
    }  // ↳ Ende von Varieties

    // Abholung bezahlter Ware über die Routenvorschau der Warenausgabe, wie „Selbst verladen“ im Spiel.
    static bool Fetch(Trial run, Holding h, string name)  // ↳ Liefert false, wenn der Tag dabei endete.
    {  // ↳ Beginn von Fetch
        var v = run.V;  // ↳ Laufender Hof.
        var route = Quote(run, "Routenvorschau", () => v.EstimateHaul(null, false));  // ↳ Die Vorschau darf nichts verändern.
        return Planned(run, h, name, route.Block == "", route.Block, () => v.CollectGoods()) || run.V.F.Day == run.Day;  // ↳ Nur mit freier Route, etwa ohne laufende Arbeit.
    }  // ↳ Ende von Fetch

    // Wiese mit dem runden Pinsel: mähen, mit Blühsaum mähen, Grasnarbe abtragen oder Rasen säen (BP-046.03, BP-035.05).
    static bool Meadow(Trial run, Holding h)  // ↳ Liefert false, wenn der Tag dabei endete.
    {  // ↳ Beginn von Meadow
        var v = run.V;  // ↳ Laufender Hof.
        var y = h.Young;  // ↳ Zähler und Zufallsfolge.
        if (y.R.Next(3) != 0) return true;  // ↳ Nicht jeden Tag.
        Cell a = default;  // ↳ Anfang der Spur in Metern.
        bool found = false;  // ↳ Eine eigene Wiese gefunden.
        for (int t = 0; t < 200 && !found; t++) { a = new Cell(y.R.Next(-36, 36), y.R.Next(-36, 36)); found = v.MeadowAllowed(a); }  // ↳ Sucht einen Wiesenmeter auf eigenem Land.
        if (!found) return true;  // ↳ Keine freie Wiese.
        var b = a.Offset(y.R.Next(-5, 6), y.R.Next(-5, 6));  // ↳ Ende der Spur höchstens fünf Meter weiter.
        int radius = y.R.Next(0, 5);  // ↳ Pinselradius in Zehntelmetern.
        var pixels = FieldBrush.LawnTrail(new Cell(a.X * 10 + y.R.Next(10), a.Z * 10 + y.R.Next(10)), new Cell(b.X * 10 + y.R.Next(10), b.Z * 10 + y.R.Next(10)), radius).ToList();  // ↳ Zehntelmeter der Spur.
        int kind = y.R.Next(4);  // ↳ Mähen, mit Saum mähen, abtragen oder säen.
        string mix = Valley.LawnMixes[y.R.Next(Valley.LawnMixes.Length)].Key;  // ↳ Rasenmischung für die Ansaat.
        string before = Raw(v);  // ↳ Stand vor dem Befehl für die Ablehnungsprobe.
        run.Last = "Wiesenspur " + kind;  // ↳ Benennt den Schritt.
        Result r;  // ↳ Ergebnis des Befehls.
        try { r = kind switch { 0 or 1 => v.MowStroke(pixels, kind == 1), 2 => v.TendSwardStroke(pixels, "strip"), _ => v.TendSwardStroke(pixels, mix) }; }  // ↳ Dieselben Befehle wie der Pinsel im Spiel.
        catch (Exception e) when (e is not OutOfMemoryException) { run.Note("P0 Absturz", $"Wiesenspur: {e.GetType().Name} {e.Message}"); Recover(run); return false; }  // ↳ Ein Absturz ist ein Befund.
        if (!r.Ok)  // ↳ Abgelehnte Spur.
        {  // ↳ Beginn von Bedingung
            if (Raw(run.V) is var after && after != before && Material(after) != Material(before) && Diff(Material(before), Material(after)) != "gleich")  // ↳ Die Ablehnung darf nichts verändern.
                run.Note("P1 Ablehnung mit Nebenwirkung", $"Wiesenspur: „{r.Message}“ · {Diff(before, after)}");  // ↳ Nennt die Abweichung.
            return true;  // ↳ Weiter mit dem Tag.
        }  // ↳ Ende von Bedingung
        y.Strokes++;  // ↳ Zählt die angenommene Spur.
        for (int i = 0; i < 24000 && (run.V.Busy || run.V.Player.Next != null) && run.V.F.Day == run.Day; i++)  // ↳ Wartet, bis die Arbeit erledigt ist.
        {  // ↳ Beginn von Schleife
            if (i == 3 && y.R.Next(4) == 0) Midway(run, h);  // ↳ Ab und zu mitten in der Arbeit speichern.
            try { run.V.Advance(.25); }  // ↳ Viertelsekunden wie in Do.
            catch (Exception e) when (e is not OutOfMemoryException) { run.Note("P0 Absturz", $"Spielschritt während Wiesenspur: {e.GetType().Name} {e.Message}"); Recover(run); return false; }  // ↳ Ein Absturz ist ein Befund.
        }  // ↳ Ende von Schleife
        Books(run);  // ↳ Kassenprüfung nach der Arbeit.
        return run.V.F.Day == run.Day;  // ↳ Weiter, solange der Tag läuft.
    }  // ↳ Ende von Meadow

    // Freundschaft im Dorf: eine Person aufsuchen, plaudern und ab und zu ein Erzeugnis aus dem Hoflager schenken.
    static bool Village(Trial run, Holding h)  // ↳ Liefert false, wenn der Tag dabei endete.
    {  // ↳ Beginn von Village
        var v = run.V;  // ↳ Laufender Hof.
        var y = h.Young;  // ↳ Zähler und Zufallsfolge.
        if (y.R.Next(2) != 0) return true;  // ↳ Etwa jeden zweiten Tag.
        int id = 2 + y.R.Next(4);  // ↳ Einer der vier Dorfhaushalte.
        if (v.MeetBlock(id) != "" && y.R.Next(2) == 0 && !Planned(run, h, "Hingehen " + id, true, "", () => v.GoMeet(id),  // ↳ Zur Person gehen, sonst warten, bis sie vorbeikommt.
                _ => true) && run.V.F.Day != run.Day) return false;  // ↳ Ohne Vorschau ist jede Ablehnung ein Grund im Fenster, keine Abweichung. Nebenwirkungen prüft Planned trotzdem.
        v = run.V;  // ↳ Nach einem Neubeginn gilt der geladene Hof.
        run.Last = "Plaudern " + id;  // ↳ Benennt den Schritt.
        if (v.ChatBlock(id) == "")  // ↳ Begegnung und Tageslimit erlauben ein Gespräch.
        {  // ↳ Beginn von Bedingung
            Result r;  // ↳ Ergebnis des Gesprächs.
            try { r = v.Chat(id); } catch (Exception e) when (e is not OutOfMemoryException) { run.Note("P0 Absturz", $"Plaudern: {e.GetType().Name} {e.Message}"); Recover(run); return false; }  // ↳ Ein Absturz ist ein Befund.
            if (r.Ok) y.Chats++;  // ↳ Zählt das Gespräch.
            else { y.Refused++; run.Note("P2 Vorschau und Ausführung weichen ab", $"Plaudern mit {id}: ohne Sperrgrund abgelehnt: {r.Message}"); }  // ↳ Freier Sperrgrund, abgelehnte Ausführung.
        }  // ↳ Ende von Bedingung
        if (v.GiftBlock(id) != "" || y.R.Next(3) != 0) return true;  // ↳ Nur ab und zu ein Geschenk.
        var gifts = Quote(run, "Geschenkauswahl", () => v.GiftChoices(id)).Where(c => c.Block == "" && c.Free > 0).ToArray();  // ↳ Freie Erzeugnisse im Hoflager.
        if (gifts.Length == 0) return true;  // ↳ Nichts zu verschenken.
        var gift = gifts.FirstOrDefault(c => c.Known && c.Taste >= GiftTaste.Liked) ?? gifts[y.R.Next(gifts.Length)];  // ↳ Bekannte Vorliebe, sonst ein beliebiges Stück.
        var plan = Quote(run, "Geschenkvorschau", () => v.GiftPreview(id, gift.Lot));  // ↳ Dieselbe Prüfung wie im Fenster.
        if (!plan.Ok) { y.Refused++; run.Note("P2 Vorschau und Ausführung weichen ab", $"Geschenk an {id}: Auswahl frei, Vorschau gesperrt: {plan.Block}"); return true; }  // ↳ Auswahl und Vorschau widersprechen sich.
        run.Last = "Geschenk " + gift.Item;  // ↳ Benennt den Schritt.
        int stock = v.Stock;  // ↳ Lagerbestand vor dem Geschenk.
        Result given;  // ↳ Ergebnis des Geschenks.
        try { given = v.GiveGift(id, gift.Lot); } catch (Exception e) when (e is not OutOfMemoryException) { run.Note("P0 Absturz", $"Geschenk: {e.GetType().Name} {e.Message}"); Recover(run); return false; }  // ↳ Ein Absturz ist ein Befund.
        Books(run);  // ↳ Eigenverbrauch läuft durch dieselbe Kassenprüfung.
        if (!given.Ok) { y.Refused++; run.Note("P2 Vorschau und Ausführung weichen ab", $"Geschenk an {id}: Vorschau frei, Ausführung abgelehnt: {given.Message}"); return true; }  // ↳ Freie Vorschau, abgelehnte Ausführung.
        if (run.V.Stock != stock - 1) run.Note("P1 Geschenk bucht falsche Menge", $"{gift.Item}: Lager {stock} → {run.V.Stock}");  // ↳ Genau ein Stück verlässt das Lager.
        y.Gifts++;  // ↳ Zählt das Geschenk.
        return true;  // ↳ Der Tag läuft weiter.
    }  // ↳ Ende von Village

    // Dorfanfrage: liegt eine Anfrage mit genug freier Ware vor, wird sie am Markt geliefert.
    static bool Errand(Trial run, Holding h)  // ↳ Liefert false, wenn der Tag dabei endete.
    {  // ↳ Beginn von Errand
        var v = run.V;  // ↳ Laufender Hof.
        Trade? quote;  // ↳ Angebot zur Anfrage.
        try { quote = Quote(run, "Dorfanfrage", () => v.RequestQuote()); }  // ↳ Die Vorschau darf nichts verändern.
        catch (Exception e) when (e is not OutOfMemoryException) { run.Note("P0 Absturz", $"Dorfanfrage: {e.GetType().Name} {e.Message}"); return true; }  // ↳ Ein Absturz ist ein Befund.
        if (quote == null || h.Young.R.Next(2) != 0) return true;  // ↳ Ohne Anfrage oder Ware nichts zu tun.
        bool ok = Planned(run, h, $"Dorfanfrage {quote.Units} × {quote.K}", true, "", () => v.Ship(quote));  // ↳ Liefern über denselben Weg wie ein Marktverkauf.
        if (ok || run.V.F.Day != run.Day) h.Young.Requests++;  // ↳ Zählt die angenommene Lieferung.
        return run.V.F.Day == run.Day;  // ↳ Weiter, solange der Tag läuft.
    }  // ↳ Ende von Errand
}  // ↳ Ende von LogicAudit
