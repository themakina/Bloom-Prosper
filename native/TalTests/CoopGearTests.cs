using Tal;  // ↳ Importiert Tal
using Bloom;  // ↳ Importiert Bloom

// BP-050.04, 051.02, 053.01, 053.03 · Futterautomat, Tanktränke, Einstreu und Brutnest im Hühnerstall.
// Jede Probe rechnet das Beispiel des Registers nach und lädt den Hof dazwischen neu.
public static class CoopGearTests  // ↳ Definiert die Klasse CoopGearTests
{  // ↳ Beginn von CoopGearTests
    static void Check(bool condition, string context)  // ↳ Definiert die Aktion Check
    {  // ↳ Beginn von Check
        if (!condition) throw new InvalidOperationException("Stallausstattung · " + context);  // ↳ Bricht mit dem Namen der verletzten Regel ab
    }  // ↳ Ende von Check
    static void Ok(Result result) => Check(result.Ok, result.Message);  // ↳ Verlangt eine Zusage
    static void No(Result result, string message) =>  // ↳ Verlangt genau diese Ablehnung
        Check(!result.Ok && result.Message == message, $"Erwartet „{message}“, erhalten „{result.Message}“");  // ↳ Vergleicht den Wortlaut

    static void RunOrders(Valley v)  // ↳ Definiert die Aktion RunOrders
    {  // ↳ Beginn von RunOrders
        for (int i = 0; i < 250 && (v.Busy || v.Player.Next != null); i++) v.Advance(.4);  // ↳ Lässt die Figur gehen und arbeiten
        Check(!v.Busy && v.Player.Next == null, "Auftrag hängt");  // ↳ Prüft „Auftrag hängt“
    }  // ↳ Ende von RunOrders

    static string Work(Valley v, int id, string action, string key = "")  // ↳ Merkt einen Stallgang vor, führt ihn aus und liefert die Meldung
    {  // ↳ Beginn von Work
        Ok(v.Poultry(id, action, key));  // ↳ Ruft Ok auf
        RunOrders(v);  // ↳ Ruft RunOrders mit v auf
        return v.Message;  // ↳ Liefert die Meldung des letzten Arbeitsschritts
    }  // ↳ Ende von Work

    static Valley Reload(Valley v) => ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Speichert und lädt den Hof
    static void Reject(Valley v)  // ↳ Verlangt, dass der Spielstand abgewiesen wird
    {  // ↳ Beginn von Reject
        try { ValleyStore.Encode(v); }  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        catch (InvalidDataException) { return; }  // ↳ Die Prüfung beim Speichern hat die Daten erkannt
        throw new InvalidOperationException("Stallausstattung · Ungültige Daten akzeptiert");  // ↳ Lehnt die Eingabe mit InvalidOperationException ab
    }  // ↳ Ende von Reject

    // Gleiche Ausgangslage wie die Hühnerproben: Kasse von 800 € und ein Stall. Die eingesetzte Kasse gilt als Einlage.
    static (Valley V, int Id, decimal PaidIn) Farm()  // ↳ Definiert Farm mit Rückgabetyp (Valley, int, decimal)
    {  // ↳ Beginn von Farm
        var v = Valley.Create(783);  // ↳ Initialisiert v mit Valley.Create(783)
        decimal paidIn = 800 - v.F.Money;  // ↳ Merkt die Einlage für die Bilanzprüfung
        v.F.Money = 800;  // ↳ Setzt v.F.Money auf 800
        Ok(v.Build("coop", new(-9, 0)));  // ↳ Ruft Ok auf
        return (v, v.S.Flocks.Single().Id, paidIn);  // ↳ Liefert Hof, Stall und Einlage
    }  // ↳ Ende von Farm

    static Flock Coop(Valley v) => v.S.Flocks.Single();  // ↳ Der eine Stall des Probehofs

    public static void Run()  // ↳ Definiert die Aktion Run
    {  // ↳ Beginn von Run
        Check(Valley.RangeGoods["wheat"].Grams == Flock.PortionGrams, "Eine Portion im Automaten wiegt so viel wie im Lager");  // ↳ Hält Automat und Lager auf derselben Grundlage
        Feeder();  // ↳ Ruft Feeder auf
        Drinker();  // ↳ Ruft Drinker auf
        Litter();  // ↳ Ruft Litter auf
        Nest();  // ↳ Ruft Nest auf
        Tampered();  // ↳ Ruft Tampered auf
    }  // ↳ Ende von Run

    // BP-050.04 · Ein Kilogramm einfüllen, 200 g entnehmen: Behälter und Trog halten zusammen 800 g, auch nach dem Laden.
    static void Feeder()  // ↳ Definiert die Aktion Feeder
    {  // ↳ Beginn von Feeder
        var (v, id, paidIn) = Farm();  // ↳ Initialisiert v, id und paidIn
        Work(v, id, "hen");  // ↳ Ruft Work auf
        Work(v, id, "hen");  // ↳ Zwei Hennen brauchen eine Portion je Nacht
        var f = Coop(v);  // ↳ Initialisiert f mit dem Stall
        string plain = System.Text.Json.JsonSerializer.Serialize(f, Data.Json);  // ↳ Stall ohne Ausstattung im Format des Spielstands
        Check(f.Need == 1 && f.Feeder == null && v.F.Items["wheat"] == 0 && new[] { "feeder", "drinker", "litter", "nest" }.All(k => !plain.Contains($"\"{k}\"")),  // ↳ Ältere Stände bleiben unverändert
            "Stall ohne Ausstattung");  // ↳ Übergibt "Stall ohne Ausstattung"
        No(v.Poultry(id, "feed", "+1000"), "Es fehlen 2 Portionen Hühnerfutter.");  // ↳ Ein Kilogramm braucht zwei Portionen
        No(v.Poultry(id, "feed", "+500"), "Es fehlt 1 Portion Hühnerfutter.");  // ↳ Ein halbes Kilogramm braucht eine Portion, Verb und Portion in der Einzahl (BP-105.06).
        foreach (var bad in new[] { "+0", "+1001", "+6050", "+0100", "1000", "+1e3", "-0", "+ 100", "+10000", "feed" })  // ↳ Verarbeitet jede ungültige Schreibweise
            No(v.Poultry(id, "feed", bad), "Ungültiger Stallauftrag.");  // ↳ Nur ganze 50-Gramm-Schritte mit Vorzeichen
        Ok(v.Game.Buy("wheat", 4));  // ↳ Vier Portionen zu je 750 g
        string message = Work(v, id, "feed", "+1000");  // ↳ Füllt ein Kilogramm ein
        Check(f.Feeder is { Bin: 250, Sack: 500 } && f.Feed == 1 && v.F.Items["wheat"] == 2 &&  // ↳ 750 g rutschen in den Trog, 500 g bleiben im Anbruch
            message == "1 kg im Futterautomaten   ·   2 Portionen aus dem Lager   ·   eine Portion im Trog", "Füllung · " + message);  // ↳ Prüft die Meldung
        message = Work(v, id, "feed", "-200");  // ↳ Entnimmt 200 g
        Check(f.Feeder is { Bin: 50, Sack: 700 } && f.Feed == 1 && f.Feeder.Bin + f.Feed * Flock.PortionGrams == 800 &&  // ↳ Behälter und Fressrinne ergeben 800 g
            message == "200 g aus dem Futterautomaten entnommen   ·   Anbruch 700 g", "Entnahme · " + message);  // ↳ Prüft die Meldung
        var copy = Coop(Reload(v));  // ↳ Lädt den Hof neu
        Check(copy.Feeder is { Bin: 50, Sack: 700 } && copy.Feed == 1 && copy.Feeder.Bin + copy.Feed * Flock.PortionGrams == 800,  // ↳ Dieselben 800 g nach dem Laden
            "800 g nach erneutem Laden");  // ↳ Übergibt "800 g nach erneutem Laden"
        No(v.Poultry(id, "feed", "-100"), "Im Futterautomaten liegen nur 50 g.");  // ↳ Entnimmt nie mehr, als im Behälter liegt
        No(v.Poultry(id, "feed", "+6000"), "In den Futterautomaten passen noch 5,95 kg.");  // ↳ Hält das Fassungsvermögen ein
        No(v.Poultry(id, "feed"), "Der Trog reicht für heute.");  // ↳ Der Trog ist schon gefüllt
        No(v.Poultry(id, "feed", "+3000"), "Es fehlen 2 Portionen Hühnerfutter.");  // ↳ 2.300 g über dem Anbruch brauchen vier Portionen
        Ok(v.Game.Buy("wheat", 2));  // ↳ Kauft die fehlenden Portionen
        message = Work(v, id, "feed", "+3000");  // ↳ Füllt drei Kilogramm nach
        Check(f.Feeder is { Bin: 3050, Sack: 700 } && v.F.Items["wheat"] == 0 && f.FeedNights == 5, "Vorrat für fünf Nächte · " + message);  // ↳ Trog und vier ganze Portionen im Behälter
        int laid = 0;  // ↳ Initialisiert laid mit 0
        for (int night = 5; night > 0; night--)  // ↳ Fünf Nächte ohne Füttern
        {  // ↳ Beginn von Zählschleife
            Check(f.Feed == 1 && f.FeedNights == night, $"Planung vor der Nacht {6 - night}");  // ↳ Der Rundgang richtet sich nach dem erreichbaren Futter
            Work(v, id, "water");  // ↳ Nur die Tränke wird gefüllt
            Ok(v.Finish());  // ↳ Ruft Ok mit v.Finish() auf
            laid += v.F.Reports[^1].Log.Eggs;  // ↳ Zählt die Eier der versorgten Nacht
        }  // ↳ Ende von Zählschleife
        Check(f.Feed == 0 && f.Feeder!.Bin == 50 && f.FeedNights == 0 && v.F.Items["wheat"] == 0 && laid >= 7,  // ↳ Der Rest unter einer Portion bleibt im Behälter
            "Automat leer gefressen");  // ↳ Übergibt "Automat leer gefressen"
        Check(Coop(Reload(v)).Feeder is { Bin: 50, Sack: 700 }, "Rest nach dem Laden");  // ↳ Behälter und Anbruch überstehen das Laden
        EnterpriseTests.Audit(v, paidIn);  // ↳ Futter aus dem Lager läuft über die Betriebsrechnung
        Console.WriteLine("OK Futterautomat · 1 kg eingefüllt, 200 g entnommen, Behälter und Trog 800 g auch nach dem Laden · 3 kg reichen zwei Hennen fünf Nächte");  // ↳ Meldet die bestandene Probe
    }  // ↳ Ende von Feeder

    // BP-053.03 · Zulauf sperren, Rinne reinigen, wieder öffnen: Der Tank sinkt genau um das nachgelaufene Wasser.
    static void Drinker()  // ↳ Definiert die Aktion Drinker
    {  // ↳ Beginn von Drinker
        var (v, id, paidIn) = Farm();  // ↳ Initialisiert v, id und paidIn
        foreach (var kind in new[] { "hen", "hen", "hen", "rooster" }) Work(v, id, kind);  // ↳ Vier Tiere brauchen zwei Liter je Nacht
        Ok(v.Game.Buy("wheat", 20));  // ↳ Futter für die Probenächte
        var f = Coop(v);  // ↳ Initialisiert f mit dem Stall
        No(v.Poultry(id, "water", "tank"), "Streue den Stall zuerst ein. Unter der Tanktränke wird der Boden nass.");  // ↳ Der Tank verlangt Einstreu
        No(v.Poultry(id, "care", "clean"), "Die Tanktränke ist noch nicht in Betrieb.");  // ↳ Ohne Tank gibt es nichts zu sperren
        No(v.Poultry(id, "care", "open"), "Der Zulauf ist offen.");  // ↳ Meldet die Ablehnung „Der Zulauf ist offen.“
        decimal money = v.F.Money;  // ↳ Initialisiert money mit v.F.Money
        string message = Work(v, id, "care", "bed");  // ↳ Streut den Stall ein
        Check(v.F.Money == money - Flock.BedPrice && f.Litter is { Wet: 0, Manure: 0 } &&  // ↳ Vier Kilogramm Stroh für 6,00 €
            v.F.Log.Expense["Einstreu"] == 6.00m && message == "Frisch eingestreut   ·   4 kg Stroh   ·   −6,00 €", "Einstreu · " + message);  // ↳ Prüft Buchung und Meldung
        No(v.Poultry(id, "care", "bed"), "Die Einstreu ist frisch.");  // ↳ Kein bezahlter Austausch ohne Nutzen
        decimal total = v.S.Water.Total;  // ↳ Initialisiert total mit dem bisherigen Wasserverbrauch
        Ok(v.Poultry(id, "water", "tank"));  // ↳ Die Kanne ist leer, zuerst geht es zum Brunnen
        Check(v.Player.Jobs.Count == 2 && v.Player.Jobs[0].Tool == "fill" && v.Player.Jobs[1].K == "tank", "Brunnen vor dem Tank");  // ↳ Prüft „Brunnen vor dem Tank“
        v.Advance(.25);  // ↳ Unterbricht den Weg
        v = Reload(v);  // ↳ Lädt den Hof mitten im Gang
        RunOrders(v);  // ↳ Ruft RunOrders mit v auf
        f = Coop(v);  // ↳ Initialisiert f mit dem geladenen Stall
        Check(f.Drinker is { Tank: 10, Shut: false } && f.Water == 2 && v.S.Water.Total == total + 12 &&  // ↳ 12 l in den Tank, 2 l laufen in die Rinne
            v.Message == "Tank gefüllt   ·   12 l   ·   2 l in die Rinne   ·   Tank 10 l", "Erste Tankfüllung · " + v.Message);  // ↳ Prüft die Meldung
        No(v.Poultry(id, "water"), "Die Tränke reicht für heute.");  // ↳ Die Kanne wird für die Rinne nicht mehr gebraucht
        Work(v, id, "water", "tank");  // ↳ Zweite Kanne
        Work(v, id, "water", "tank");  // ↳ Der letzte Liter bis zur Füllgrenze
        Check(f.Drinker!.Tank == Flock.TankLitres && v.S.Water.Total == total + 26 && v.S.Water.Can == 10, "Tank voll mit 24 l");  // ↳ Nur der fehlende Liter kommt aus der dritten Kanne
        No(v.Poultry(id, "water", "tank"), "Der Tank ist voll.");  // ↳ Meldet die Ablehnung „Der Tank ist voll.“
        int joy = f.Joy;  // ↳ Initialisiert joy mit f.Joy
        Work(v, id, "feed");  // ↳ Füttert von Hand
        Ok(v.Finish());  // ↳ Erste Nacht mit Tanktränke
        Check(f.Water == 2 && f.Drinker is { Tank: 22, Dirt: 1 } && f.Litter is { Wet: 1 } litter && litter.Dung.All(g => g == 100) &&  // ↳ Die Rinne füllt sich über Nacht aus dem Tank
            f.Joy == joy + 6, "Nacht mit Tanktränke");  // ↳ Versorgung und frische Einstreu heben das Wohlbefinden
        message = Work(v, id, "care", "clean");  // ↳ Sperrt den Zulauf und reinigt die Rinne
        Check(f.Drinker is { Shut: true, Dirt: 0, Tank: 22 } && f.Water == 0 &&  // ↳ Die Rinne ist leer, der Tank behält sein Wasser
            message == "Zulauf gesperrt, Rinne geleert und gereinigt. Öffne den Zulauf, damit die Hühner wieder trinken können.", "Reinigung · " + message);  // ↳ Prüft die Meldung
        No(v.Poultry(id, "water"), "Der Zulauf ist zur Reinigung gesperrt. Öffne ihn, damit die Hühner wieder trinken können.");  // ↳ Auch mit der Kanne trinkt niemand an der gesperrten Rinne
        No(v.Poultry(id, "care", "clean"), "Der Zulauf ist schon gesperrt.");  // ↳ Meldet die Ablehnung „Der Zulauf ist schon gesperrt.“
        v = Reload(v);  // ↳ Die Sperre übersteht das Laden
        f = Coop(v);  // ↳ Initialisiert f mit dem geladenen Stall
        Work(v, id, "feed");  // ↳ Futter ist da, Wasser nicht
        joy = f.Joy;  // ↳ Setzt joy auf f.Joy
        Ok(v.Finish());  // ↳ Nacht mit gesperrtem Zulauf
        Check(v.F.Reports[^1].Log.Eggs == 0 && f.Joy == joy - 12 && f.Water == 0 && f.Drinker is { Shut: true, Tank: 22 } &&  // ↳ Ohne Trinken keine versorgte Nacht
            v.F.Reports[^1].Log.Events.Contains("Ställe mit Futter- oder Wassermangel   ·   1"), "Hühner trinken nicht an der gesperrten Rinne");  // ↳ Die Hofpost meldet den Mangel
        message = Work(v, id, "care", "open");  // ↳ Öffnet den Zulauf
        Check(f.Drinker is { Shut: false, Tank: 20 } && f.Water == 2 && message == "Zulauf offen   ·   2 l nachgelaufen   ·   Tank 20 l",  // ↳ Der Tank sinkt genau um die 2 l in der Rinne
            "Nachlauf nach dem Öffnen · " + message);  // ↳ Übergibt die Meldung
        No(v.Poultry(id, "care", "open"), "Der Zulauf ist offen.");  // ↳ Meldet die Ablehnung „Der Zulauf ist offen.“
        for (int night = 1; night <= 6; night++)  // ↳ Sechs Nächte mit Trinkbetrieb
        {  // ↳ Beginn von Zählschleife
            Work(v, id, "feed");  // ↳ Füttert von Hand
            int tank = f.Drinker!.Tank;  // ↳ Initialisiert tank mit dem Tank vor der Nacht
            Ok(v.Finish());  // ↳ Ruft Ok mit v.Finish() auf
            Check(f.Drinker.Tank == tank - 2 && f.Water == 2, $"Nachlauf in Nacht {night}");  // ↳ Jede Nacht laufen genau zwei Liter nach
            Check(v.F.Reports[^1].Log.Events.Contains("Verschmutzte Tränkrinnen   ·   1") == (night == 6), $"Verschmutzung in Nacht {night}");  // ↳ Ab der sechsten Nacht ist die Rinne verschmutzt
        }  // ↳ Ende von Zählschleife
        EnterpriseTests.Audit(v, paidIn);  // ↳ Einstreu läuft über die Kasse
        Console.WriteLine("OK Tanktränke · gesperrte Rinne ohne Trinken, nach dem Öffnen 2 l nachgelaufen und Tank 22 → 20 l, verschmutzt ab der sechsten Nacht");  // ↳ Meldet die bestandene Probe
    }  // ↳ Ende von Drinker

    // BP-053.01 · Nur die nasse Stelle unter der Tränke tauschen: ein Viertel des Strohs und der Kosten, im Mist nur dieses Feld.
    static void Litter()  // ↳ Definiert die Aktion Litter
    {  // ↳ Beginn von Litter
        var (v, id, paidIn) = Farm();  // ↳ Initialisiert v, id und paidIn
        Work(v, id, "hen");  // ↳ Ruft Work auf
        Work(v, id, "hen");  // ↳ Zwei Hennen, eine Portion und ein Liter je Nacht
        Ok(v.Game.Buy("wheat", 10));  // ↳ Futter für die Probenächte
        var f = Coop(v);  // ↳ Initialisiert f mit dem Stall
        No(v.Poultry(id, "care", "wet"), "Der Stall ist noch nicht eingestreut.");  // ↳ Ohne Einstreu gibt es nichts zu tauschen
        Work(v, id, "care", "bed");  // ↳ Vier Felder mit je 1 kg Stroh
        Work(v, id, "water", "tank");  // ↳ Die Tanktränke versorgt die Rinne
        for (int night = 0; night < Flock.WetLimit; night++)  // ↳ Sechs Nächte unter der tropfenden Tränke
        {  // ↳ Beginn von Zählschleife
            if (night == Flock.DirtLimit) { Work(v, id, "care", "clean"); Work(v, id, "care", "open"); }  // ↳ Hält die Rinne sauber, damit nur die Einstreu wirkt
            Work(v, id, "feed");  // ↳ Füttert von Hand
            Ok(v.Finish());  // ↳ Ruft Ok mit v.Finish() auf
        }  // ↳ Ende von Zählschleife
        Check(f.Litter is { Soaked: true, Wet: 6, Manure: 0 } soaked && soaked.Dung.All(g => g == 300) && f.Joy == 80,  // ↳ Durchnässt, Felder gleich belegt, Wohlbefinden an der Obergrenze
            $"Vier gleich belegte Felder · nass {f.Litter?.Wet} · Kot {string.Join("/", f.Litter?.Dung ?? [])} · Wohlbefinden {f.Joy}");  // ↳ Nennt bei Abweichung die Werte  // ↳ 6 Nächte · 2 Tiere · 25 g je Feld
        var wet = Reload(v);  // ↳ Vergleichshof ohne Austausch
        Work(wet, id, "feed");  // ↳ Füttert von Hand
        Ok(wet.Finish());  // ↳ Nacht auf nasser Einstreu
        Check(Coop(wet).Joy == 74 && wet.F.Reports[^1].Log.Events.Contains("Nasse Einstreu unter der Tränke   ·   1"), "Nasse Einstreu schadet");  // ↳ Senkt das Wohlbefinden um 6
        decimal money = v.F.Money;  // ↳ Initialisiert money mit v.F.Money
        string message = Work(v, id, "care", "wet");  // ↳ Tauscht nur das Feld unter der Tränke
        int full = Flock.Fields * Flock.FieldStraw;  // ↳ Stroh einer vollständigen Neubelegung
        Check(v.F.Money == money - Flock.FieldPrice && Flock.FieldPrice * Flock.Fields == Flock.BedPrice && Flock.FieldStraw * 4 == full &&  // ↳ Ein Viertel von Stroh und Kosten
            v.F.Log.Expense["Einstreu"] == 1.50m, "Ein Viertel der Neubelegung");  // ↳ Prüft die Buchung
        Check(f.Litter is { Wet: 0, Manure: 1300, Soaked: false } swapped && swapped.Dung[0] == 0 && swapped.Dung.Skip(1).All(g => g == 300) &&  // ↳ Mist: 1 kg Stroh und 300 g Ausscheidungen dieses Felds
            message == "Nasse Stelle erneuert   ·   1 kg Stroh   ·   −1,50 €   ·   1,3 kg auf den Mist", "Mist nur aus dem getauschten Feld · " + message);  // ↳ Prüft die Meldung
        var copy = Coop(Reload(v));  // ↳ Lädt den Hof neu
        Check(copy.Litter is { Wet: 0, Manure: 1300 } kept && kept.Dung.SequenceEqual(new[] { 0, 300, 300, 300 }), "Einstreu nach dem Laden");  // ↳ Prüft „Einstreu nach dem Laden“
        Work(v, id, "feed");  // ↳ Füttert von Hand
        Ok(v.Finish());  // ↳ Nacht nach dem Austausch
        Check(f.Joy == 80 && !v.F.Reports[^1].Log.Events.Any(e => e.StartsWith("Nasse Einstreu", StringComparison.Ordinal)), "Trockene Stelle schadet nicht");  // ↳ Das Wohlbefinden bleibt oben
        money = v.F.Money;  // ↳ Setzt money auf v.F.Money
        message = Work(v, id, "care", "bed");  // ↳ Vollständige Neubelegung
        Check(v.F.Money == money - Flock.BedPrice && f.Litter is { Manure: 1300 + 4000 + 50 + 3 * 350, Wet: 0 } fresh && fresh.Dung.All(g => g == 0) &&  // ↳ Altes Stroh samt Kot aller Felder auf den Mist
            message == "Frisch eingestreut   ·   4 kg Stroh   ·   −6,00 €   ·   5,1 kg auf den Mist", "Neubelegung · " + message);  // ↳ Prüft die Meldung
        EnterpriseTests.Audit(v, paidIn);  // ↳ Beide Strohkäufe laufen über die Kasse
        Console.WriteLine("OK Einstreu · nasses Feld für 1,50 € = ¼ von 6,00 € getauscht, Mist 1,3 kg nur aus diesem Feld, nasse Einstreu senkt das Wohlbefinden um 6");  // ↳ Meldet die bestandene Probe
    }  // ↳ Ende von Litter

    // BP-051.02 · Drei Bruteier unter einer Glucke, zwei Eier im Nachbarnest: Sammeln bringt genau zwei ins Lager.
    static void Nest()  // ↳ Definiert die Aktion Nest
    {  // ↳ Beginn von Nest
        var (v, id, paidIn) = Farm();  // ↳ Initialisiert v, id und paidIn
        foreach (var kind in new[] { "hen", "hen", "rooster" }) Work(v, id, kind);  // ↳ Zwei Hennen und ein Hahn
        Ok(v.Game.Buy("wheat", 20));  // ↳ Futter für die Probenächte
        var f = Coop(v);  // ↳ Initialisiert f mit dem Stall
        Bird glucke = f.Birds[0], rosi = f.Birds[1], hahn = f.Birds[2];  // ↳ Die erste Henne wird Glucke
        void Supply() { Work(v, id, "feed"); Work(v, id, "water"); }  // ↳ Versorgt den Stall für eine Nacht
        No(v.Poultry(id, "breed", glucke.Id), "Du brauchst ein befruchtetes Ei von Henne und Hahn dieses Stalls.");  // ↳ Noch liegt kein Ei im Nest
        for (int night = 0; night < 2; night++) { Supply(); Ok(v.Finish()); }  // ↳ Zwei Nächte, beide Hennen legen
        Check(f.Eggs.Count == 4 && f.Eggs.All(e => e.Fertile) && f.Markable == 3 && Valley.StaffEggs(f) == 3, "Vier befruchtete Eier");  // ↳ Personal lässt eines für das Brutnest liegen
        No(v.Poultry(id, "breed", hahn.Id), "Nur eine erwachsene Henne kann glucken.");  // ↳ Meldet die Ablehnung für den Hahn
        string message = Work(v, id, "breed", glucke.Id.ToString(System.Globalization.CultureInfo.InvariantCulture));  // ↳ Weist der Glucke drei Bruteier zu
        var marked = f.Nest!.Eggs.ToList();  // ↳ Initialisiert marked mit den markierten Eiern
        Check(f.Nest.Hen == glucke.Id && f.Clutch == 3 && f.Eggs.Count == 1 && marked.All(e => e.Nights == 0 && e.Father == hahn.Id) &&  // ↳ Die drei jüngsten Eier liegen unter der Glucke
            f.Eggs[0].Day <= marked.Min(e => e.Day), "Drei markierte Bruteier · " + message);  // ↳ Das älteste Ei bleibt im Sammelnest
        Check(message == $"3 Bruteier unter {glucke.Name}. Die Küken schlüpfen nach drei versorgten Nächten." && !f.HasSpace && !f.CanMark &&  // ↳ Jedes Brutei hält einen Platz frei
            Valley.StaffEggs(f) == 1, "Meldung und Platz · " + message);  // ↳ Personal sammelt das übrige Ei
        No(v.Poultry(id, "breed"), "Im Brutnest wird schon gebrütet. Weitere Bruteier markierst du unter Ausstattung.");  // ↳ Keine Einzelbrut neben dem Brutnest
        No(v.Poultry(id, "breed", rosi.Id), $"{glucke.Name} sitzt schon auf dem Brutnest.");  // ↳ Ein Brutnest je Stall
        No(v.Poultry(id, "breed", glucke.Id), $"Unter {glucke.Name} liegen schon drei Bruteier.");  // ↳ Höchstens drei Eier
        No(v.Poultry(id, "give", glucke.Id), "Jungtiere und benötigte Glucken bleiben im Stall.");  // ↳ Die Glucke bleibt im Stall
        No(v.Poultry(id, "hen"), "Der Stall ist voll. Ein Brutei belegt schon einen Platz.");  // ↳ Die Küken brauchen ihre Plätze
        Supply();  // ↳ Versorgt den Stall
        Ok(v.Finish());  // ↳ Die Glucke brütet, die andere Henne legt
        Check(f.Eggs.Count == 2 && f.Eggs.All(e => e.Mother != glucke.Id || e.Day < v.F.Day) && f.Nest!.Eggs.All(e => e.Nights == 1), "Zwei Eier im Nachbarnest");  // ↳ Die Glucke legt nicht
        int stock = v.F.Amount("egg");  // ↳ Initialisiert stock mit den Eiern im Lager
        Work(v, id, "collect");  // ↳ Täglicher Sammelauftrag
        Check(v.F.Amount("egg") == stock + 2 && f.Eggs.Count == 0 && f.Clutch == 3 && f.Nest!.Eggs.All(e => e.Nights == 1),  // ↳ Genau zwei Eier im Lager, die Brutzeit bleibt
            "Sammeln ohne Bruteier");  // ↳ Übergibt "Sammeln ohne Bruteier"
        v = Reload(v);  // ↳ Lädt den Hof neu
        f = Coop(v);  // ↳ Initialisiert f mit dem geladenen Stall
        Check(f.Nest is { } loaded && loaded.Hen == glucke.Id && loaded.Eggs.Select(e => (e.Day, e.Mother, e.Nights)).SequenceEqual(marked.Select(e => (e.Day, e.Mother, 1))),  // ↳ Bruteier mit Legetag, Mutter und Brutzeit
            "Brutnest nach dem Laden");  // ↳ Übergibt "Brutnest nach dem Laden"
        Work(v, id, "feed");  // ↳ Futter ohne Wasser
        Ok(v.Finish());  // ↳ Unversorgte Nacht
        Check(f.Nest!.Eggs.All(e => e.Nights == 1), "Ohne Versorgung ruht die Brut");  // ↳ Unversorgte Nächte zählen nicht
        Supply();  // ↳ Versorgt den Stall
        Ok(v.Finish());  // ↳ Zweite Brutnacht
        var replay = Reload(v);  // ↳ Vergleich für ein reproduzierbares Geschlecht
        foreach (var world in new[] { v, replay })  // ↳ Verarbeitet beide Höfe gleich
        {  // ↳ Beginn von Schleife über beide Höfe
            Work(world, id, "feed");  // ↳ Füttert von Hand
            Work(world, id, "water");  // ↳ Füllt die Tränke
            Ok(world.Finish());  // ↳ Dritte Brutnacht
        }  // ↳ Ende von Schleife über beide Höfe
        var chicks = f.Birds.Skip(3).ToList();  // ↳ Initialisiert chicks mit den neuen Tieren
        Check(f.Nest == null && chicks.Count == 3 && chicks.All(c => c.Age == 0 && !c.Adult && c.Father == hahn.Id) &&  // ↳ Drei Küken schlüpfen gemeinsam
            chicks.Select(c => c.Mother).SequenceEqual(marked.Select(e => e.Mother)) && v.F.Reports[^1].Log.Events.Contains("3 Küken sind geschlüpft.") &&  // ↳ Mit den Müttern ihrer Eier
            Coop(replay).Birds.Skip(3).Select(c => c.Male).SequenceEqual(chicks.Select(c => c.Male)), "Schlupf aus dem Brutnest");  // ↳ Das Geschlecht steht mit dem Ei fest
        Check(Coop(Reload(v)).Birds.Count == 6 && f.Markable == 0, "Volle Belegung nach dem Schlupf");  // ↳ Prüft „Volle Belegung nach dem Schlupf“
        EnterpriseTests.Audit(v, paidIn);  // ↳ Eier im Lager und Kasse bleiben stimmig
        Console.WriteLine("OK Brutnest · drei Bruteier unter der Glucke, zwei Eier aus dem Nachbarnest ins Lager, Brutzeit nach dem Laden erhalten, drei Küken nach drei versorgten Nächten");  // ↳ Meldet die bestandene Probe
    }  // ↳ Ende von Nest

    // Manipulierte Spielstände mit Ausstattung werden abgewiesen.
    static void Tampered()  // ↳ Definiert die Aktion Tampered
    {  // ↳ Beginn von Tampered
        var (v, id, _) = Farm();  // ↳ Initialisiert v und id
        foreach (var kind in new[] { "hen", "hen", "rooster" }) Work(v, id, kind);  // ↳ Zwei Hennen und ein Hahn
        Ok(v.Game.Buy("wheat", 20));  // ↳ Futter für die Probenächte
        Work(v, id, "care", "bed");  // ↳ Einstreu
        Work(v, id, "water", "tank");  // ↳ Tanktränke
        Work(v, id, "feed", "+3000");  // ↳ Futterautomat für zwei Nächte
        for (int night = 0; night < 2; night++) Ok(v.Finish());  // ↳ Zwei versorgte Nächte mit Legen, Automat und Tank füllen nach
        Work(v, id, "breed", Coop(v).Birds[0].Id.ToString(System.Globalization.CultureInfo.InvariantCulture));  // ↳ Brutnest
        Check(Coop(v).Clutch == 3 && Coop(v).Eggs.Count == 1, "Ausgangslage für die Manipulation");  // ↳ Prüft die Ausgangslage
        var changes = new Action<Flock>[]  // ↳ Jede Änderung verletzt eine Regel
        {  // ↳ Beginn der Änderungen
            f => f.Feeder!.Bin = Flock.BinGrams + 50,  // ↳ Mehr als der Behälter fasst
            f => f.Feeder!.Sack = Flock.BinGrams + Flock.PortionGrams,  // ↳ Anbruch ohne Grundlage
            f => f.Drinker!.Tank = Flock.TankLitres + 1,  // ↳ Überlaufender Tank
            f => { f.Drinker!.Shut = true; f.Water = 1; },  // ↳ Wasser in der gesperrten Rinne
            f => f.Litter!.Dung = new int[3],  // ↳ Falsche Zahl an Feldern
            f => f.Litter!.Manure = -1,  // ↳ Negativer Mist
            f => f.Nest!.Hen = f.Birds[2].Id,  // ↳ Der Hahn als Glucke
            f => f.Nest!.Eggs[0] = f.Nest.Eggs[0] with { Nights = Flock.BroodDays },  // ↳ Überfällige Brut
            f => f.Nest!.Eggs[0] = f.Nest.Eggs[0] with { Day = f.Eggs[0].Day, Mother = f.Eggs[0].Mother },  // ↳ Dasselbe Ei im Nest und im Brutnest
            f => f.Nest!.Eggs[0] = f.Nest.Eggs[0] with { Father = 0 },  // ↳ Unbefruchtetes Brutei
            f => f.Nest!.Eggs.Add(f.Nest.Eggs[0] with { Day = f.Nest.Eggs[0].Day - 1 }),  // ↳ Viertes Brutei
            f => f.Brood = 1,  // ↳ Einzelbrut neben dem Brutnest
        };  // ↳ Ende der Änderungen
        foreach (var change in changes)  // ↳ Verarbeitet jede Änderung an einer frischen Kopie
        {  // ↳ Beginn von Schleife über changes
            var copy = Reload(v);  // ↳ Initialisiert copy mit einer geladenen Kopie
            change(Coop(copy));  // ↳ Verändert den Stall der Kopie
            Reject(copy);  // ↳ Der Spielstand wird abgewiesen
        }  // ↳ Ende von Schleife über changes
        Console.WriteLine("OK Stallausstattung · manipulierte Behälter, Tanks, Felder und Brutnester werden abgewiesen");  // ↳ Meldet die bestandene Probe
    }  // ↳ Ende von Tampered
}  // ↳ Ende von CoopGearTests
