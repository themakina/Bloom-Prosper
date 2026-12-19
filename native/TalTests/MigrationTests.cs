using System.Buffers.Binary;  // ↳ Importiert System.Buffers.Binary
using System.IO.Compression;  // ↳ Importiert System.IO.Compression
using System.Security.Cryptography;  // ↳ Importiert System.Security.Cryptography
using System.Text;  // ↳ Importiert System.Text
using Tal;  // ↳ Importiert Tal

public static class MigrationTests  // ↳ Definiert die Klasse MigrationTests
{  // ↳ Beginn von MigrationTests
    static void Check(bool ok, string detail)  // ↳ Definiert die Aktion Check
    {  // ↳ Beginn von Check
        if (!ok) throw new InvalidOperationException("Migration · " + detail);  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls !ok
    }  // ↳ Ende von Check

    static void Reject(byte[] data)  // ↳ Definiert die Aktion Reject
    {  // ↳ Beginn von Reject
        try { ValleyStore.Decode(data); }  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        catch (InvalidDataException) { return; }  // ↳ Behandelt InvalidDataException
        throw new InvalidOperationException("Ungültiger Spielstand migriert");  // ↳ Lehnt die Eingabe mit InvalidOperationException ab
    }  // ↳ Ende von Reject

    // Repack with a valid checksum to exercise the format check independently of bit-rot detection.
    internal static byte[] Edit(byte[] save, string find, string replacement, string magic = "BPTAL01\n")  // ↳ Ersetzt ein Testfeld und erneuert die Prüfsumme für die Ladeproben.
    {  // ↳ Beginn von Edit
        using var source = new MemoryStream(save, 12, save.Length - 44);  // ↳ Initialisiert source mit ein neues Objekt vom Typ MemoryStream
        using var text = new StreamReader(new BrotliStream(source, CompressionMode.Decompress));  // ↳ Initialisiert text mit ein neues Objekt vom Typ StreamReader
        string json = text.ReadToEnd();  // ↳ Initialisiert json mit text.ReadToEnd()
        Check(json.Contains(find), "Testfeld " + find);  // ↳ Prüft json.Contains(find)
        byte[] raw = Encoding.UTF8.GetBytes(json.Replace(find, replacement));  // ↳ Initialisiert raw mit Encoding.UTF8.GetBytes(json.Replace(find,…
        using var target = new MemoryStream();  // ↳ Initialisiert target mit ein neues Objekt vom Typ MemoryStream
        target.Write(Encoding.ASCII.GetBytes(magic));  // ↳ Gibt Encoding.ASCII.GetBytes(magic) aus
        Span<byte> length = stackalloc byte[4];  // ↳ Initialisiert length mit stackalloc byte[4]
        BinaryPrimitives.WriteInt32LittleEndian(length, raw.Length);  // ↳ Ruft BinaryPrimitives.WriteInt32LittleEndian auf
        target.Write(length);  // ↳ Gibt length aus
        using (var compressed = new BrotliStream(target, CompressionLevel.Fastest, true))  // ↳ Begrenzt die Lebensdauer von var compressed = new BrotliStream(target,…
            compressed.Write(raw);  // ↳ Gibt raw aus
        target.Write(SHA256.HashData(target.ToArray()));  // ↳ Gibt SHA256.HashData(target.ToArray()… aus
        return target.ToArray();  // ↳ Liefert ein Array aus target
    }  // ↳ Ende von Edit

    public static void Run()  // ↳ Definiert die Aktion Run
    {  // ↳ Beginn von Run
        // Genuine Weitental 1 game files from the original release, commit 6a018eb.
        byte[] Fixture(string name) => File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,  // ↳ Definiert die lokale Funktion Fixture
            "Fixtures", "Weitental-1-" + name + ".bloomtal"));  // ↳ Übergibt "Fixtures"
        var pending = Fixture("Markt");  // ↳ Initialisiert pending mit Fixture("Markt")
        var orchard = Fixture("Obst");  // ↳ Initialisiert orchard mit Fixture("Obst")
        var broken = pending.ToArray();  // ↳ Initialisiert broken mit ein Array aus pending
        broken[20] ^= 0x80;  // ↳ Aktualisiert broken[20] über ^= mit 0x80
        Reject(broken);  // ↳ Ruft Reject mit broken auf
        Reject(Edit(orchard, "\"version\":1", "\"version\":2"));  // ↳ Ruft Reject auf
        Reject(Edit(orchard, "\"version\":1", "\"version\":1", "BPTAL02\n"));  // ↳ Ruft Reject auf
        Reject(Edit(orchard, "\"version\":1", "\"version\":1", "BPTAL03\n"));  // ↳ Ruft Reject auf
        Reject(Edit(orchard, "\"version\":1", "\"version\":1,\"version\":1"));  // ↳ Ruft Reject auf
        Reject(Edit(orchard, "\"version\":1", "\"version\":1,\"flocks\":[]"));  // ↳ Ruft Reject auf
        Reject(Edit(orchard, "\"version\":1", "\"version\":1,\"unknown\":0"));  // ↳ Ruft Reject auf
        Reject(Edit(orchard, "\"spoiled\":0,", ""));  // ↳ Ruft Reject auf

        var root = Path.Combine(Path.GetTempPath(), "Höfe Tal " + Guid.NewGuid().ToString("N"));  // ↳ Initialisiert root mit Path.Combine(Path.GetTempPath(), "Höfe Tal…
        var old = Path.Combine(root, "Eins");  // ↳ Initialisiert old mit Path.Combine(root, "Eins")
        var dest = Path.Combine(root, "Zwei");  // ↳ Initialisiert dest mit Path.Combine(root, "Zwei")
        string FileAt(string dir, int slot) => Path.Combine(dir, $"Tal-{slot}.bloomtal");  // ↳ Definiert die lokale Funktion FileAt
        try  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        {  // ↳ Beginn von geschützter Abschnitt
            Directory.CreateDirectory(old);  // ↳ Ruft Directory.CreateDirectory mit old auf
            File.WriteAllBytes(FileAt(old, 1), pending);  // ↳ Ruft File.WriteAllBytes auf
            File.WriteAllBytes(FileAt(old, 2), broken);  // ↳ Ruft File.WriteAllBytes auf
            File.WriteAllBytes(FileAt(old, 2) + ".bak", orchard);  // ↳ Ruft File.WriteAllBytes auf
            File.WriteAllBytes(FileAt(old, 3), orchard);  // ↳ Ruft File.WriteAllBytes auf
            File.WriteAllBytes(FileAt(old, 3) + ".bak", pending);  // ↳ Ruft File.WriteAllBytes auf
            var original = Directory.GetFiles(old).ToDictionary(path => path, File.ReadAllBytes);  // ↳ Initialisiert original mit Directory.GetFiles(old).ToDictionary(path…
            Check(ValleyStore.ImportFirstRun(old, old + Path.DirectorySeparatorChar) == "", "Ordneralias");  // ↳ Prüft „Ordneralias“
            var status = ValleyStore.ImportFirstRun(old, dest);  // ↳ Initialisiert status mit ValleyStore.ImportFirstRun(old, dest)
            Check(status.Contains("3 übernommen") && status.Contains("1 aus Sicherung"), "Importbericht");  // ↳ Prüft „Importbericht“
            var store = new ValleyStore(dest);  // ↳ Initialisiert store mit ein neues Objekt vom Typ ValleyStore
            var delivery = store.Load(1);  // ↳ Initialisiert delivery mit store.Load(1)
            Check(delivery.S.Version == 2 && delivery.S.Seed == 263 && delivery.F.Day == 3 &&  // ↳ Prüft „Weg und Ware übernommen“
                  delivery.F.Money == 32 && delivery.Selling && delivery.Player.Road.Count == 21 &&  // ↳ Verknüpft die Teilausdrücke mit ==
                  delivery.Player.Alpha > 0 && delivery.Stock == 1, "Weg und Ware übernommen");  // ↳ Verknüpft die Teilausdrücke mit >
            Check(File.ReadAllBytes(FileAt(dest, 1)).AsSpan().StartsWith("BPTAL02\n"u8), "Neues Format");  // ↳ Prüft „Neues Format“
            delivery.Advance(120);  // ↳ Rückt die Simulation um 120 vor
            Check(delivery.F.Money == 43 && !delivery.Selling && delivery.Stock == 0, "Verkauf fortgesetzt");  // ↳ Prüft „Verkauf fortgesetzt“
            store.Save(1, delivery);  // ↳ Speichert über store.Save
            var reloaded = store.Load(1);  // ↳ Initialisiert reloaded mit store.Load(1)
            reloaded.Advance(60);  // ↳ Rückt die Simulation um 60 vor
            Check(reloaded.F.Money == 43 && reloaded.Stock == 0, "Doppelte Auszahlung");  // ↳ Prüft „Doppelte Auszahlung“
            var karl = store.Load(2);  // ↳ Initialisiert karl mit store.Load(2)
            Check(!store.Recovered && karl.S.Version == 2 && karl.S.Male && karl.S.Name == "Karl" &&  // ↳ Prüft „Sicherung, Figur, Zone und Obstbaum“
                  karl.F.Money == 19 && karl.S.Zones.Single().Beds.Count == 1 &&  // ↳ Verknüpft die Teilausdrücke mit ==
                  karl.S.Trees.Count == 1 && karl.S.Flocks.Count == 0 && karl.S.Workshops.Count == 0,  // ↳ Verknüpft die Teilausdrücke mit ==
                  "Sicherung, Figur, Zone und Obstbaum");  // ↳ Übergibt "Sicherung, Figur, Zone und Obstbaum"
            Check(ValleyStore.Encode(karl).SequenceEqual(File.ReadAllBytes(FileAt(dest, 3))), "Hauptstand bevorzugt");  // ↳ Prüft „Hauptstand bevorzugt“
            File.WriteAllBytes(FileAt(dest, 3), broken);  // ↳ Ruft File.WriteAllBytes auf
            Check(store.Load(3).Selling && store.Recovered, "Übernommene Sicherung verwendbar");  // ↳ Prüft „Übernommene Sicherung verwendbar“
            store.Delete(store.PreviewSlot(1));  // ↳ Löscht die gerade geprüfte Fassung von Platz 1.
            store.Delete(store.PreviewSlot(2));  // ↳ Löscht die gerade geprüfte Fassung von Platz 2.
            store.Delete(store.PreviewSlot(3));  // ↳ Löscht die gerade geprüfte Fassung von Platz 3.
            Check(ValleyStore.ImportFirstRun(old, dest) == "" && !Enumerable.Range(1, 3).Any(store.Exists),  // ↳ Prüft „Gelöschte Höfe bleiben gelöscht“
                  "Gelöschte Höfe bleiben gelöscht");  // ↳ Übergibt "Gelöschte Höfe bleiben gelöscht"
            Check(Directory.GetFiles(old).Length == original.Count &&  // ↳ Prüft „Altdaten unverändert“
                  original.All(p => p.Value.SequenceEqual(File.ReadAllBytes(p.Key))), "Altdaten unverändert");  // ↳ Ruft original.All auf

            string existing = Path.Combine(root, "Vorhanden");  // ↳ Initialisiert existing mit Path.Combine(root, "Vorhanden")
            var protectedStore = new ValleyStore(existing);  // ↳ Initialisiert protectedStore mit ein neues Objekt vom Typ ValleyStore
            File.WriteAllBytes(FileAt(existing, 1), broken);  // ↳ Ruft File.WriteAllBytes auf
            Check(ValleyStore.ImportFirstRun(old, existing) == "" &&  // ↳ Prüft „Beschädigten Bestand schützen“
                  File.ReadAllBytes(FileAt(existing, 1)).SequenceEqual(broken) && !protectedStore.Exists(2),  // ↳ Ruft SequenceEqual mit broken auf
                  "Beschädigten Bestand schützen");  // ↳ Übergibt "Beschädigten Bestand schützen"
            protectedStore.Delete(protectedStore.PreviewSlot(1));  // ↳ Löscht die gerade geprüfte Fassung von Platz 1.
            Check(ValleyStore.ImportFirstRun(old, existing) == "" && !protectedStore.Exists(1),  // ↳ Prüft „Kein verzögerter Import“
                  "Kein verzögerter Import");  // ↳ Übergibt "Kein verzögerter Import"

            File.Delete(FileAt(old, 1));  // ↳ Ruft File.Delete mit FileAt(old, 1) auf
            File.WriteAllBytes(FileAt(old, 1) + ".bak", orchard);  // ↳ Ruft File.WriteAllBytes auf
            File.WriteAllBytes(FileAt(old, 2) + ".bak", broken);  // ↳ Ruft File.WriteAllBytes auf
            string partial = Path.Combine(root, "Teilweise");  // ↳ Initialisiert partial mit Path.Combine(root, "Teilweise")
            var result = ValleyStore.ImportFirstRun(old, partial);  // ↳ Initialisiert result mit ValleyStore.ImportFirstRun(old, partial)
            var repaired = new ValleyStore(partial);  // ↳ Initialisiert repaired mit ein neues Objekt vom Typ ValleyStore
            Check(result.Contains("1 nicht lesbar") && repaired.Load(1).S.Name == "Karl" &&  // ↳ Prüft „Fehler je Platz isoliert“
                  !repaired.Exists(2) && repaired.Exists(3), "Fehler je Platz isoliert");  // ↳ Ergänzt die Argumente von Check
            File.WriteAllBytes(FileAt(old, 2), pending);  // ↳ Ruft File.WriteAllBytes auf
            Check(ValleyStore.ImportFirstRun(old, partial) == "" && !repaired.Exists(2), "Einmalige Prüfung");  // ↳ Prüft „Einmalige Prüfung“
        }  // ↳ Ende von geschützter Abschnitt
        finally { if (Directory.Exists(root)) Directory.Delete(root, true); }  // ↳ Führt die Abschlussarbeiten auch im Fehlerfall aus
        Console.WriteLine("OK Weitental 1 → 2 · echte Spielstände, Verkauf, Sicherungen und Löschschutz");  // ↳ Gibt "OK Weitental 1 → 2 · echte… aus
    }  // ↳ Ende von Run
}  // ↳ Ende von MigrationTests
