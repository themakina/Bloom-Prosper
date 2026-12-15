using System.Buffers.Binary;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using Tal;

public static class MigrationTests
{
    static void Check(bool ok, string detail)
    {
        if (!ok) throw new InvalidOperationException("Migration · " + detail);
    }

    static void Reject(byte[] data)
    {
        try { ValleyStore.Decode(data); }
        catch (InvalidDataException) { return; }
        throw new InvalidOperationException("Ungültiger Spielstand migriert");
    }

    // Repack with a valid checksum to exercise the format check independently of bit-rot detection.
    static byte[] Edit(byte[] save, string find, string replacement, string magic = "BPTAL01\n")
    {
        using var source = new MemoryStream(save, 12, save.Length - 44);
        using var text = new StreamReader(new BrotliStream(source, CompressionMode.Decompress));
        string json = text.ReadToEnd();
        Check(json.Contains(find), "Testfeld " + find);
        byte[] raw = Encoding.UTF8.GetBytes(json.Replace(find, replacement));
        using var target = new MemoryStream();
        target.Write(Encoding.ASCII.GetBytes(magic));
        Span<byte> length = stackalloc byte[4];
        BinaryPrimitives.WriteInt32LittleEndian(length, raw.Length);
        target.Write(length);
        using (var compressed = new BrotliStream(target, CompressionLevel.Fastest, true))
            compressed.Write(raw);
        target.Write(SHA256.HashData(target.ToArray()));
        return target.ToArray();
    }

    public static void Run()
    {
        // Genuine Weitental 1 game files from the original release, commit 6a018eb.
        byte[] Fixture(string name) => File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,
            "Fixtures", "Weitental-1-" + name + ".bloomtal"));
        var pending = Fixture("Markt");
        var orchard = Fixture("Obst");
        var broken = pending.ToArray();
        broken[20] ^= 0x80;
        Reject(broken);
        Reject(Edit(orchard, "\"version\":1", "\"version\":2"));
        Reject(Edit(orchard, "\"version\":1", "\"version\":1", "BPTAL02\n"));
        Reject(Edit(orchard, "\"version\":1", "\"version\":1", "BPTAL03\n"));
        Reject(Edit(orchard, "\"version\":1", "\"version\":1,\"version\":1"));
        Reject(Edit(orchard, "\"version\":1", "\"version\":1,\"flocks\":[]"));
        Reject(Edit(orchard, "\"version\":1", "\"version\":1,\"unknown\":0"));
        Reject(Edit(orchard, "\"spoiled\":0,", ""));

        var root = Path.Combine(Path.GetTempPath(), "Höfe Tal " + Guid.NewGuid().ToString("N"));
        var old = Path.Combine(root, "Eins");
        var dest = Path.Combine(root, "Zwei");
        string FileAt(string dir, int slot) => Path.Combine(dir, $"Tal-{slot}.bloomtal");
        try
        {
            Directory.CreateDirectory(old);
            File.WriteAllBytes(FileAt(old, 1), pending);
            File.WriteAllBytes(FileAt(old, 2), broken);
            File.WriteAllBytes(FileAt(old, 2) + ".bak", orchard);
            File.WriteAllBytes(FileAt(old, 3), orchard);
            File.WriteAllBytes(FileAt(old, 3) + ".bak", pending);
            var original = Directory.GetFiles(old).ToDictionary(path => path, File.ReadAllBytes);
            Check(ValleyStore.ImportFirstRun(old, old + Path.DirectorySeparatorChar) == "", "Ordneralias");
            var status = ValleyStore.ImportFirstRun(old, dest);
            Check(status.Contains("3 übernommen") && status.Contains("1 aus Sicherung"), "Importbericht");
            var store = new ValleyStore(dest);
            var delivery = store.Load(1);
            Check(delivery.S.Version == 2 && delivery.S.Seed == 263 && delivery.F.Day == 3 &&
                  delivery.F.Money == 32 && delivery.Selling && delivery.Player.Road.Count == 21 &&
                  delivery.Player.Alpha > 0 && delivery.Stock == 1, "Weg und Ware übernommen");
            Check(File.ReadAllBytes(FileAt(dest, 1)).AsSpan().StartsWith("BPTAL02\n"u8), "Neues Format");
            delivery.Advance(120);
            Check(delivery.F.Money == 43 && !delivery.Selling && delivery.Stock == 0, "Verkauf fortgesetzt");
            store.Save(1, delivery);
            var reloaded = store.Load(1);
            reloaded.Advance(60);
            Check(reloaded.F.Money == 43 && reloaded.Stock == 0, "Doppelte Auszahlung");
            var karl = store.Load(2);
            Check(!store.Recovered && karl.S.Version == 2 && karl.S.Male && karl.S.Name == "Karl" &&
                  karl.F.Money == 19 && karl.S.Zones.Single().Beds.Count == 1 &&
                  karl.S.Trees.Count == 1 && karl.S.Flocks.Count == 0 && karl.S.Workshops.Count == 0,
                  "Sicherung, Figur, Zone und Obstbaum");
            Check(ValleyStore.Encode(karl).SequenceEqual(File.ReadAllBytes(FileAt(dest, 3))), "Hauptstand bevorzugt");
            File.WriteAllBytes(FileAt(dest, 3), broken);
            Check(store.Load(3).Selling && store.Recovered, "Übernommene Sicherung verwendbar");
            store.Delete(1);
            store.Delete(2);
            store.Delete(3);
            Check(ValleyStore.ImportFirstRun(old, dest) == "" && !Enumerable.Range(1, 3).Any(store.Exists),
                  "Gelöschte Höfe bleiben gelöscht");
            Check(Directory.GetFiles(old).Length == original.Count &&
                  original.All(p => p.Value.SequenceEqual(File.ReadAllBytes(p.Key))), "Altdaten unverändert");

            string existing = Path.Combine(root, "Vorhanden");
            var protectedStore = new ValleyStore(existing);
            File.WriteAllBytes(FileAt(existing, 1), broken);
            Check(ValleyStore.ImportFirstRun(old, existing) == "" &&
                  File.ReadAllBytes(FileAt(existing, 1)).SequenceEqual(broken) && !protectedStore.Exists(2),
                  "Beschädigten Bestand schützen");
            protectedStore.Delete(1);
            Check(ValleyStore.ImportFirstRun(old, existing) == "" && !protectedStore.Exists(1),
                  "Kein verzögerter Import");

            File.Delete(FileAt(old, 1));
            File.WriteAllBytes(FileAt(old, 1) + ".bak", orchard);
            File.WriteAllBytes(FileAt(old, 2) + ".bak", broken);
            string partial = Path.Combine(root, "Teilweise");
            var result = ValleyStore.ImportFirstRun(old, partial);
            var repaired = new ValleyStore(partial);
            Check(result.Contains("1 nicht lesbar") && repaired.Load(1).S.Name == "Karl" &&
                  !repaired.Exists(2) && repaired.Exists(3), "Fehler je Platz isoliert");
            File.WriteAllBytes(FileAt(old, 2), pending);
            Check(ValleyStore.ImportFirstRun(old, partial) == "" && !repaired.Exists(2), "Einmalige Prüfung");
        }
        finally { if (Directory.Exists(root)) Directory.Delete(root, true); }
        Console.WriteLine("OK Weitental 1 → 2 · echte Spielstände, Verkauf, Sicherungen und Löschschutz");
    }
}
