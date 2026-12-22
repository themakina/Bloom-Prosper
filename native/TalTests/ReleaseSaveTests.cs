using System.IO.Compression;  // ↳ Liest die Rohdaten eines Spielstands ohne die Ladeprüfung.
using System.Text.Json.Nodes;  // ↳ Vergleicht einzelne Felder der Datei mit dem geladenen Hof.
using Bloom;  // ↳ Importiert Bloom
using Tal;  // ↳ Importiert Tal

// Spielstände, die mit dem Code einer veröffentlichten Freigabe gespeichert wurden (Fixtures/Freigaben).
// Bis 1.3.0.0 prüften Herd, Komposter und Wasserbuch die Kanne einer Hilfskraft nicht (BP-025.02).
static class ReleaseSaveTests  // ↳ Lädt echte Altstände früherer Freigaben und spielt sie weiter.
{  // ↳ Beginn von ReleaseSaveTests
    static void Check(bool ok, string detail)  // ↳ Bricht mit einer benannten Abweichung ab.
    {  // ↳ Beginn von Check
        if (!ok) throw new InvalidOperationException("Freigabestände · " + detail);  // ↳ Nennt Datei und verletzte Erwartung.
    }  // ↳ Ende von Check

    // Die gespeicherte Welt so, wie die Freigabe sie geschrieben hat.
    static JsonNode World(byte[] save)  // ↳ Entpackt die Datei ohne Übernahme oder Prüfung.
    {  // ↳ Beginn von World
        using var source = new MemoryStream(save, 12, save.Length - 44);  // ↳ Kopf mit Kennung und Länge sowie die Prüfsumme am Ende auslassen.
        using var text = new StreamReader(new BrotliStream(source, CompressionMode.Decompress));  // ↳ Die Nutzdaten sind mit Brotli gepackt.
        return JsonNode.Parse(text.ReadToEnd())!["world"]!;  // ↳ Liefert den Hof ohne die Weglisten.
    }  // ↳ Ende von World

    static void Drain(Valley v)  // ↳ Lässt die Hofperson alle Aufträge abarbeiten.
    {  // ↳ Beginn von Drain
        for (int i = 0; i < 40000 && (v.Busy || v.Player.Next != null); i++) v.Advance(.05);  // ↳ Begrenzt die Wartezeit auf rund 33 Spielstunden.
    }  // ↳ Ende von Drain

    internal static void Run()  // ↳ Prüft jeden Freigabestand mit seiner erwarteten Übernahme.
    {  // ↳ Beginn von Run
        string folder = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Freigaben");  // ↳ Echte Spielstände aus den Freigaben liegen getrennt von den Vorabständen.
        var cases = new (string File, string Task, string Tool)[]  // ↳ Je ein Gang, den 1.3.0.0 neben dem Gießauftrag zuließ.
        {  // ↳ Beginn der Fälle
            ("Freigabe13-Kueche.bloomtal", "Einkochen", "cook"),  // ↳ Füllen und Einkochen am Herd.
            ("Freigabe13-Kompost.bloomtal", "Kompost ansetzen", "blend"),  // ↳ Füllen und Mischen am Komposter.
            ("Freigabe13-Wasserprobe.bloomtal", "Wasser prüfen", "water_sample"),  // ↳ Wasserprobe am Brunnen aus dem Wasserbuch.
        };  // ↳ Ende der Fälle
        Check(Directory.GetFiles(folder, "*.bloomtal").Length == cases.Length, "Unbekannter Freigabestand ohne Erwartung");  // ↳ Jede neue Datei braucht hier ihren eigenen Fall.
        int replayed = 0;  // ↳ Zählt die erneut aufgegebenen Gänge.
        foreach (var (file, task, tool) in cases)  // ↳ Prüft jeden Gang einzeln.
        {  // ↳ Beginn von Schleife über cases
            byte[] bytes = File.ReadAllBytes(Path.Combine(folder, file));  // ↳ Die Datei bleibt unverändert im Repository.
            var raw = World(bytes);  // ↳ Rohwerte vor jeder Übernahme.
            var stored = raw["people"]![0]!["jobs"]!.AsArray();  // ↳ Auftragsliste der Hofperson in der Datei.
            Check(stored.Any(j => (string?)j!["tool"] == tool), "Gang fehlt im Altstand " + file);  // ↳ Die Datei hält den Gang wirklich.
            var crew = raw["staff"]!["crew"]!.AsArray().Single()!["body"]!["jobs"]!.AsArray();  // ↳ Aufträge der Hilfskraft in der Datei.
            Check(crew.Select(j => (string?)j!["tool"]).SequenceEqual(["fill", "roots"]), "Gießauftrag fehlt im Altstand " + file);  // ↳ Die Kanne ist in der Datei bei der Hilfskraft.
            var v = ValleyStore.Decode(bytes);  // ↳ Lädt wie das Spiel; seit 1.4.0.0 scheiterte das an der Kannenregel.
            Check(v.Player.Jobs.Count == 0 && v.Player.Work == 0 && v.Player.Road.Count == 0, "Gang nicht zurückgenommen " + file);  // ↳ Liste, Arbeit und Restweg sind leer.
            Check(v.CanHolder is { Key: "enno" } holder && holder.Body.Jobs.Select(j => j.Tool).SequenceEqual(["fill", "roots"]), "Gießauftrag verändert " + file);  // ↳ Die Hilfskraft behält ihren bezahlten Auftrag.
            Check((decimal)raw["farm"]!["money"]! == v.F.Money, "Kasse verändert " + file);  // ↳ Ein zurückgenommener Gang bucht nichts.
            Check((decimal)raw["water"]!["can"]! == v.S.Water.Can && (decimal)raw["water"]!["well"]! == v.S.Water.Well, "Wasser verändert " + file);  // ↳ Kanne und Brunnen behalten ihren Stand.
            Check(raw["lots"]!.AsArray().Sum(l => (int)l!["n"]!) == v.S.Lots.Sum(l => l.N), "Ware verändert " + file);  // ↳ Zutaten bleiben im Lager.
            Check(v.Notices.Count(n => n.Kind == BulletinKind.Warning && n.Text.StartsWith("Beim Laden zurückgenommen · " + task + ". Enno hat die Gießkanne.")) == 1, "Hofpost fehlt " + file);  // ↳ Die Hofpost nennt Gang, Grund und Abhilfe genau einmal.
            v.FlushNotes();  // ↳ Die Meldung gehört ab jetzt zum Spielstand.
            v = FarmFixtures.CheckedReload(v, Check);  // ↳ Der übernommene Hof lädt bytegleich und meldet nichts zum zweiten Mal.
            Check(v.Notices.Count(n => n.Text.StartsWith("Beim Laden zurückgenommen")) == 1, "Zweite Hofpost nach erneutem Laden " + file);  // ↳ Die Übernahme geschieht nur einmal.
            for (int i = 0; i < 40000 && v.CanHolder != null; i++) v.Advance(.05);  // ↳ Die Hilfskraft wässert den Baum fertig.
            Check(v.CanHolder == null, "Kanne wird nicht frei " + file);  // ↳ Danach ist die Kanne frei.
            int pots = v.F.Kitchen.Count;  // ↳ Töpfe am Herd vor dem neuen Auftrag.
            var again = tool switch  // ↳ Den Gang so neu aufgeben, wie es die Hofpost empfiehlt.
            {  // ↳ Beginn der Auswahl
                "cook" => v.ConfirmLot(v.CompareLot(v.S.Lots.Single().Id), "cook"),  // ↳ Dieselbe Ware über die Kochvorschau ansetzen.
                "blend" => v.BinWork(),  // ↳ Den Ansatz am Komposter mischen.
                _ => v.ProbeWater(WaterOrigin.Well, false),  // ↳ Die Wasserprobe am Brunnen nehmen.
            };  // ↳ Ende der Auswahl
            Check(again.Ok, $"Neuer Auftrag abgelehnt {file} · {again.Message}");  // ↳ Mit freier Kanne nimmt das Spiel den Gang an.
            Drain(v);  // ↳ Die Hofperson erledigt ihn.
            Check(v.Player.Jobs.Count == 0, "Neuer Auftrag endet nicht " + file);  // ↳ Kein Auftrag bleibt hängen.
            Check(tool switch { "cook" => v.F.Kitchen.Count == pots + 1, "blend" => v.Bin is { Running: true }, _ => true }, "Neuer Auftrag ohne Wirkung " + file);  // ↳ Am Herd steht ein Topf, im Komposter reift der Ansatz.
            v = FarmFixtures.CheckedReload(v, Check);  // ↳ Auch danach bleibt der Hof speicherbar.
            replayed++;  // ↳ Erhöht replayed um eins
        }  // ↳ Ende von Schleife über cases
        Console.WriteLine($"OK FREIGABESTÄNDE · {cases.Length} Spielstände aus 1.3.0.0 mit Küchen-, Kompost- und Wassergang neben der Kanne der Hilfskraft · beim Laden zurückgenommen, Gießauftrag, Kasse, Wasser und Ware unverändert, Hinweis einmal in der Hofpost · {replayed} Gänge nach freier Kanne neu aufgegeben und erledigt");  // ↳ Meldet den Nachweis für BP-025.02.
    }  // ↳ Ende von Run
}  // ↳ Ende von ReleaseSaveTests
