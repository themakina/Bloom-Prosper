using System.Buffers;
using System.Buffers.Binary;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using Bloom;
using static Tal.SnapshotRules;

namespace Tal;

/// <summary>Isolated Tal slots. Neither the old .bloom reader nor its profile directory is used.</summary>
public sealed class ValleyStore
{
    // Agent.Road is not part of the shared farm contract. Preserve its ordered suffix here.
    sealed record Snapshot(State World, Cell[][] Routes);
    static ReadOnlySpan<byte> Magic => "BPTAL02\n"u8;
    static ReadOnlySpan<byte> LegacyMagic => "BPTAL01\n"u8;
    static readonly JsonSerializerOptions LegacyJson = LegacyOptions();
    const int MaxRaw = 8 * 1024 * 1024, Header = 12, Digest = 32;
    static readonly int MaxFile = Header + BrotliEncoder.GetMaxCompressedLength(MaxRaw) + Digest;
    readonly string folder;
    public bool Recovered { get; private set; }

    public ValleyStore(string folder)
    {
        this.folder = Path.GetFullPath(folder);
        Directory.CreateDirectory(this.folder);
    }

    // V1 had the same state and order of fields, except for the two new site inventories.
    // Use this contract in both directions so that a V2 world cannot masquerade as V1.
    static JsonSerializerOptions LegacyOptions()
    {
        var resolver = new DefaultJsonTypeInfoResolver();
        resolver.Modifiers.Add(type =>
        {
            if (type.Type != typeof(State)) return;
            for (int i = type.Properties.Count - 1; i >= 0; i--)
                if (type.Properties[i].Name is "flocks" or "workshops")
                    type.Properties.RemoveAt(i);
        });
        return new JsonSerializerOptions(Data.Json) { TypeInfoResolver = resolver };
    }

    static Valley? ReadLegacy(string path)
    {
        if (!File.Exists(path)) return null;
        try
        {
            var file = Read(path);
            return file.AsSpan().StartsWith(LegacyMagic) ? Decode(file) : null;
        }
        catch (Exception ex) when (ex is InvalidDataException or IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }

    /// <summary>Copy validated V1 saves once into a separate empty V2 profile. Never open V1 for writing.</summary>
    public static string ImportFirstRun(string legacyFolder, string newFolder)
    {
        try
        {
            var source = Path.TrimEndingDirectorySeparator(Path.GetFullPath(legacyFolder));
            var dest = Path.TrimEndingDirectorySeparator(Path.GetFullPath(newFolder));
            if (string.Equals(source, dest, OperatingSystem.IsWindows()
                    ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal)) return "";
            var target = new ValleyStore(dest);
            string marker = Path.Combine(dest, "Weitental-1.import");
            if (File.Exists(marker)) return "";
            using var guard = Lock(marker);
            if (File.Exists(marker)) return "";
            // Record the attempt even on an empty first run. Deleted worlds must stay deleted.
            Write(marker, "BPTAL01 -> BPTAL02\n"u8.ToArray(), overwrite: false);
            if (!Directory.Exists(source) || Enumerable.Range(1, 3).Any(target.Exists)) return "";

            int copied = 0, recovered = 0, failed = 0;
            for (int slot = 1; slot <= 3; slot++)
            {
                string file = target.FileName(slot);
                string old = Path.Combine(source, Path.GetFileName(file));
                if (!File.Exists(old) && !File.Exists(old + ".bak")) continue;
                try
                {
                    using var slotLock = Lock(file);
                    if (target.Exists(slot)) continue;
                    var primary = ReadLegacy(old);
                    var backup = ReadLegacy(old + ".bak");
                    if (primary == null && backup == null) { failed++; continue; }
                    Write(file, Encode(primary ?? backup!), overwrite: false);
                    copied++;
                    if (primary == null) recovered++;
                    else if (backup != null && primary.S.Seed == backup.S.Seed)
                        Write(file + ".bak", Encode(backup), overwrite: false);
                }
                catch (Exception ex) when (ex is InvalidDataException or IOException or UnauthorizedAccessException)
                {
                    failed++;
                }
            }
            if (copied + failed == 0) return "";
            string message = $"Spielstände · {copied} übernommen";
            if (recovered > 0) message += $" · {recovered} aus Sicherung";
            if (failed > 0) message += $" · {failed} nicht lesbar";
            return message;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return "Übernahme fehlgeschlagen. Die ursprünglichen Spielstände bleiben erhalten.";
        }
    }

    string FileName(int slot) => slot is >= 1 and <= 3
        ? Path.Combine(folder, $"Tal-{slot}.bloomtal")
        : throw new ArgumentOutOfRangeException(nameof(slot));

    public bool Exists(int slot)
    {
        string file = FileName(slot);
        return File.Exists(file) || File.Exists(file + ".bak");
    }

    static FileStream Lock(string file) => new(file + ".lock", FileMode.OpenOrCreate,
        FileAccess.ReadWrite, FileShare.None, 1, FileOptions.DeleteOnClose);

    static byte[] Read(string file)
    {
        using var stream = File.OpenRead(file);
        Require(stream.Length > Header + Digest && stream.Length <= MaxFile, "Dateigröße");
        byte[] bytes = new byte[stream.Length];
        stream.ReadExactly(bytes);
        return bytes;
    }

    static void Write(string file, byte[] bytes, bool overwrite = true)
    {
        string tmp = file + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            using (var stream = new FileStream(tmp, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                stream.Write(bytes);
                stream.Flush(true);
            }
            File.Move(tmp, file, overwrite);
        }
        finally { if (File.Exists(tmp)) File.Delete(tmp); }
    }

    // Track the last successfully decoded generation per open session. A lock alone
    // cannot stop a stale client from replacing a newer save after the lock is released.
    readonly Dictionary<int, Generation> seen = [];
    readonly record struct Generation(bool Backup, string Digest);
    static Generation Identify(byte[] bytes, bool backup) =>
        new(backup, Convert.ToHexString(SHA256.HashData(bytes)));

    public void Create(int slot, Valley valley)
    {
        string file = FileName(slot);
        using var guard = Lock(file);
        CreateLocked(slot, file, Encode(valley));
    }

    void CreateLocked(int slot, string file, byte[] bytes)
    {
        if (Exists(slot)) throw new IOException("Dieser Speicherplatz ist bereits belegt.");
        Write(file, bytes, overwrite: false);
        seen[slot] = Identify(bytes, false);
    }

    public void Save(int slot, Valley valley)
    {
        string file = FileName(slot);
        using var guard = Lock(file);
        byte[] next = Encode(valley);
        if (Exists(slot))
        {
            var current = ReadLatest(file);
            if (seen.TryGetValue(slot, out var expected) && current.Version != expected)
                throw new IOException("Dieser Hof wurde inzwischen geändert. Bitte neu laden oder auf einen freien Platz kopieren.");
            // Keep the previous distinct state even when autosave and quit coincide.
            if (!current.Version.Backup)
            {
                if (current.Bytes.AsSpan().SequenceEqual(next))
                {
                    seen[slot] = current.Version;
                    return;
                }
                Write(file + ".bak", current.Bytes);
            }
        }
        else if (seen.ContainsKey(slot))
        {
            throw new IOException("Der Speicherplatz wurde inzwischen gelöscht.");
        }
        Write(file, next);
        seen[slot] = Identify(next, false);
    }

    static (Valley World, byte[] Bytes, Generation Version) ReadLatest(string file)
    {
        if (File.Exists(file))
        {
            try
            {
                var bytes = Read(file);
                return (Decode(bytes), bytes, Identify(bytes, false));
            }
            catch (Exception ex) when (ex is InvalidDataException or IOException or UnauthorizedAccessException)
            {
                if (!File.Exists(file + ".bak")) throw;
            }
        }
        if (!File.Exists(file + ".bak")) throw new InvalidDataException("Der Spielstand ist leer.");
        var backup = Read(file + ".bak");
        return (Decode(backup), backup, Identify(backup, true));
    }

    public Valley Load(int slot)
    {
        Recovered = false;
        string file = FileName(slot);
        using var guard = Lock(file);
        var current = ReadLatest(file);
        seen[slot] = current.Version;
        Recovered = current.Version.Backup;
        return current.World;
    }

    public sealed record Overview(int Slot, string Name, string Village, int Day, int Minute,
        decimal Cash, int Goods, int Jobs, string Digest);

    // Reading a preview must never authorise a later write from a stale session.
    public Overview Inspect(int slot, bool backup)
    {
        string file = FileName(slot);
        using var guard = Lock(file);
        var bytes = Read(backup ? file + ".bak" : file);
        var v = Decode(bytes);
        return new(slot, v.S.Name, v.S.Village, v.F.Day, (int)v.F.Minutes, v.F.Money,
            v.Stock, v.Player.Jobs.Count + v.Helper.Jobs.Count, Identify(bytes, backup).Digest);
    }

    public bool HasBackup(int slot) => File.Exists(FileName(slot) + ".bak");

    public void CopyBackup(Overview preview, int target)
    {
        int source = preview.Slot;
        if (source == target) throw new InvalidOperationException("Wähle einen anderen, freien Speicherplatz.");
        string file = FileName(source), destination = FileName(target);
        // Stable ordering even when two different processes try opposite directions.
        using var first = Lock(FileName(Math.Min(source, target)));
        using var second = Lock(FileName(Math.Max(source, target)));
        byte[] bytes = Read(file + ".bak");
        Require(Identify(bytes, true).Digest == preview.Digest, "Sicherung hat sich geändert. Erneut prüfen");
        var copy = Decode(bytes);
        CreateLocked(target, destination, Encode(copy));
    }

    public void Delete(int slot)
    {
        string file = FileName(slot);
        using var guard = Lock(file);
        File.Delete(file + ".bak");
        File.Delete(file);
        seen.Remove(slot);
        Recovered = false;
    }

    static byte[] Raw(Valley valley)
    {
        Validate(valley.S);
        var snapshot = new Snapshot(valley.S, valley.S.People.Select(p => p.Road.ToArray()).ToArray());
        return JsonSerializer.SerializeToUtf8Bytes(snapshot, Data.Json);
    }

    // SHA-256 of the uncompressed state. The file digest also covers the Brotli stream, which
    // differs between runtime versions, so only this one compares states across .NET versions.
    public static string StateDigest(Valley valley) => Convert.ToHexString(SHA256.HashData(Raw(valley)));

    public static byte[] Encode(Valley valley)
    {
        try
        {
            byte[] raw = Raw(valley);
            Require(raw.Length <= MaxRaw, "Datenmenge");
            var buffer = new byte[Header + BrotliEncoder.GetMaxCompressedLength(raw.Length) + Digest];
            Magic.CopyTo(buffer);
            BinaryPrimitives.WriteInt32LittleEndian(buffer.AsSpan(8), raw.Length);
            Require(BrotliEncoder.TryCompress(raw, buffer.AsSpan(Header), out int n, 3, 22), "Komprimierung");
            SHA256.HashData(buffer.AsSpan(0, Header + n), buffer.AsSpan(Header + n, Digest));
            return buffer[..(Header + n + Digest)];
        }
        catch (Exception ex) when (Malformed(ex))
        {
            throw new InvalidDataException("Der Hof enthält ungültige Daten.", ex);
        }
    }

    public static Valley Decode(byte[] file)
    {
        try
        {
            bool legacy = file.AsSpan().StartsWith(LegacyMagic);
            Require(file.Length > Header + Digest && file.Length <= MaxFile && (legacy || file.AsSpan().StartsWith(Magic)),
                "Dateiformat oder Version");
            int end = file.Length - Digest;
            int size = BinaryPrimitives.ReadInt32LittleEndian(file.AsSpan(8));
            Require(size > 0 && size <= MaxRaw, "Dateigröße");
            Require(CryptographicOperations.FixedTimeEquals(SHA256.HashData(file.AsSpan(0, end)), file.AsSpan(end)),
                "Prüfsumme");
            byte[] raw = new byte[size];
            using var decoder = new BrotliDecoder();
            var result = decoder.Decompress(file.AsSpan(Header, end - Header), raw, out int used, out int written);
            Require(result == OperationStatus.Done && used == end - Header && written == size, "Komprimierung");
            var options = legacy ? LegacyJson : Data.Json;
            var snapshot = JsonSerializer.Deserialize<Snapshot>(raw, options)
                ?? throw new InvalidDataException("Der Spielstand enthält keine Welt.");
            State s = snapshot.World;
            Require(s.Version == (legacy ? 1 : 2), "Versionskennung");
            // Check the original representation before applying any migration.
            Require(raw.AsSpan().SequenceEqual(JsonSerializer.SerializeToUtf8Bytes(snapshot, options)), "Feldstruktur");
            if (legacy) s.Version = 2;
            if(s.Fishery==null)Valley.InitFishery(s,false);
            if(s.Diary==null)Valley.StartGarden(s,true);
            else Valley.AdoptCatalog(s);
            if(s.Packs==null)Valley.StartPacks(s);
            if(s.Chronicle==null)Chronicle.Begin(s);
            if(s.Books==null)s.Books=Valley.AdoptBooks(s);
            Require(snapshot.Routes.Length == 6 && s.People.Count == 6, "Weglisten");
            for (int i = 0; i < snapshot.Routes.Length; i++)
            {
                Require(snapshot.Routes[i].Length <= Cell.Count, "Weglänge");
                s.People[i].Road = new Queue<Cell>(snapshot.Routes[i]);
            }
            return Validate(s, loading: true);
        }
        catch (Exception ex) when (Malformed(ex))
        {
            throw new InvalidDataException("Der Spielstand enthält ungültige Daten.", ex);
        }
    }

    static bool Malformed(Exception e) => e is JsonException or ArgumentException or KeyNotFoundException
        or InvalidOperationException or NullReferenceException or IndexOutOfRangeException or OverflowException
        or FormatException or NotSupportedException;
}
