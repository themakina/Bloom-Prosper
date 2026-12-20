using System.Buffers;  // ↳ Importiert System.Buffers
using System.Buffers.Binary;  // ↳ Importiert System.Buffers.Binary
using System.IO.Compression;  // ↳ Importiert System.IO.Compression
using System.Security.Cryptography;  // ↳ Importiert System.Security.Cryptography
using System.Text.Json;  // ↳ Importiert System.Text.Json
using System.Text.Json.Serialization.Metadata;  // ↳ Importiert System.Text.Json.Serialization.Metadata
using Bloom;  // ↳ Importiert Bloom
using static Tal.SnapshotRules;  // ↳ Importiert Tal.SnapshotRules

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

/// <summary>Isolated Tal slots. Neither the old .bloom reader nor its profile directory is used.</summary>
public sealed class ValleyStore  // ↳ Definiert die Klasse ValleyStore
{  // ↳ Beginn von ValleyStore
    // Agent.Road is not part of the shared farm contract. Preserve its ordered suffix here.
    sealed record Snapshot(State World, Cell[][] Routes);  // ↳ Definiert den Datensatz Snapshot
    static ReadOnlySpan<byte> Magic => "BPTAL02\n"u8;  // ↳ Magic liefert "BPTAL02\n"u8
    static ReadOnlySpan<byte> LegacyMagic => "BPTAL01\n"u8;  // ↳ LegacyMagic liefert "BPTAL01\n"u8
    static readonly JsonSerializerOptions LegacyJson = LegacyOptions();  // ↳ Initialisiert LegacyJson mit LegacyOptions()
    const int MaxRaw = 8 * 1024 * 1024, Header = 12, Digest = 32;  // ↳ Legt MaxRaw, Header, Digest vom Typ int an
    static readonly int MaxFile = Header + BrotliEncoder.GetMaxCompressedLength(MaxRaw) + Digest;  // ↳ Initialisiert MaxFile mit Header + BrotliEncoder…
    readonly string folder;  // ↳ Legt folder vom Typ string an
    public bool Recovered { get; private set; }  // ↳ Definiert die Eigenschaft Recovered vom Typ bool

    public ValleyStore(string folder)  // ↳ Initialisiert eine Instanz von ValleyStore
    {  // ↳ Beginn von ValleyStore
        this.folder = Path.GetFullPath(folder);  // ↳ Setzt this.folder auf Path.GetFullPath(folder)
        Directory.CreateDirectory(this.folder);  // ↳ Ruft Directory.CreateDirectory mit this.folder auf
    }  // ↳ Ende von ValleyStore

    // V1 had the same state and order of fields, except for the two new site inventories.
    // Use this contract in both directions so that a V2 world cannot masquerade as V1.
    static JsonSerializerOptions LegacyOptions()  // ↳ Definiert LegacyOptions mit Rückgabetyp JsonSerializerOptions
    {  // ↳ Beginn von LegacyOptions
        var resolver = new DefaultJsonTypeInfoResolver();  // ↳ Initialisiert resolver mit ein neues Objekt vom Typ DefaultJsonTypeInfoResolver
        resolver.Modifiers.Add(type =>  // ↳ Ergänzt type => { if (type.Type !=… in resolver.Modifiers
        {  // ↳ Beginn von anonyme Funktion
            if (type.Type != typeof(State)) return;  // ↳ Beendet den Aufruf, falls type.Type != typeof(State)
            for (int i = type.Properties.Count - 1; i >= 0; i--)  // ↳ Wiederholt den Schritt, solange i >= 0
                if (type.Properties[i].Name is "flocks" or "workshops")  // ↳ Ruft type.Properties.RemoveAt mit i auf, falls type.Properties[i].Name is "flocks" or…
                    type.Properties.RemoveAt(i);  // ↳ Ruft type.Properties.RemoveAt mit i auf
        });  // ↳ Ende von anonyme Funktion
        return new JsonSerializerOptions(Data.Json) { TypeInfoResolver = resolver };  // ↳ Liefert ein neues Objekt vom Typ JsonSerializerOptions
    }  // ↳ Ende von LegacyOptions

    static Valley? ReadLegacy(string path)  // ↳ Definiert ReadLegacy mit Rückgabetyp Valley?
    {  // ↳ Beginn von ReadLegacy
        if (!File.Exists(path)) return null;  // ↳ Liefert null, falls !File.Exists(path)
        try  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        {  // ↳ Beginn von geschützter Abschnitt
            var file = Read(path);  // ↳ Initialisiert file mit Read(path)
            return file.AsSpan().StartsWith(LegacyMagic) ? Decode(file) : null;  // ↳ Liefert je nach file.AsSpan().StartsWith… entweder Decode(file) oder null
        }  // ↳ Ende von geschützter Abschnitt
        catch (Exception ex) when (ex is InvalidDataException or IOException or UnauthorizedAccessException)  // ↳ Behandelt Exception
        {  // ↳ Beginn von Fehlerbehandlung
            return null;  // ↳ Liefert null
        }  // ↳ Ende von Fehlerbehandlung
    }  // ↳ Ende von ReadLegacy

    /// <summary>Copy validated V1 saves once into a separate empty V2 profile. Never open V1 for writing.</summary>
    public static string ImportFirstRun(string legacyFolder, string newFolder)  // ↳ Definiert ImportFirstRun mit Rückgabetyp string
    {  // ↳ Beginn von ImportFirstRun
        try  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        {  // ↳ Beginn von geschützter Abschnitt
            var source = Path.TrimEndingDirectorySeparator(Path.GetFullPath(legacyFolder));  // ↳ Initialisiert source mit Path.TrimEndingDirectorySeparator(Path…
            var dest = Path.TrimEndingDirectorySeparator(Path.GetFullPath(newFolder));  // ↳ Initialisiert dest mit Path.TrimEndingDirectorySeparator(Path…
            if (string.Equals(source, dest, OperatingSystem.IsWindows()  // ↳ Liefert "", falls string.Equals(source, dest,…
                    ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal)) return "";  // ↳ Ergänzt die Argumente von string.Equals
            var target = new ValleyStore(dest);  // ↳ Initialisiert target mit ein neues Objekt vom Typ ValleyStore
            string marker = Path.Combine(dest, "Weitental-1.import");  // ↳ Initialisiert marker mit Path.Combine(dest, "Weitental-1.import")
            if (File.Exists(marker)) return "";  // ↳ Liefert "", falls File.Exists(marker)
            using var guard = Lock(marker);  // ↳ Initialisiert guard mit Lock(marker)
            if (File.Exists(marker)) return "";  // ↳ Liefert "", falls File.Exists(marker)
            // Record the attempt even on an empty first run. Deleted worlds must stay deleted.
            Write(marker, "BPTAL01 -> BPTAL02\n"u8.ToArray(), overwrite: false);  // ↳ Gibt marker aus
            if (!Directory.Exists(source) || Enumerable.Range(1, 3).Any(target.Exists)) return "";  // ↳ Liefert "", falls !Directory.Exists(source) || Enumerable…

            int copied = 0, recovered = 0, failed = 0;  // ↳ Legt copied, recovered, failed vom Typ int an
            for (int slot = 1; slot <= 3; slot++)  // ↳ Wiederholt den Schritt, solange slot <= 3
            {  // ↳ Beginn von Zählschleife
                string file = target.FileName(slot);  // ↳ Initialisiert file mit target.FileName(slot)
                string old = Path.Combine(source, Path.GetFileName(file));  // ↳ Initialisiert old mit Path.Combine(source, Path.GetFileName(file…
                if (!File.Exists(old) && !File.Exists(old + ".bak")) continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !File.Exists(old) && !File.Exists(old +…
                try  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
                {  // ↳ Beginn von geschützter Abschnitt
                    using var slotLock = Lock(file);  // ↳ Initialisiert slotLock mit Lock(file)
                    if (target.Exists(slot)) continue;  // ↳ Wechselt zum nächsten Durchlauf, falls target.Exists(slot)
                    var primary = ReadLegacy(old);  // ↳ Initialisiert primary mit ReadLegacy(old)
                    var backup = ReadLegacy(old + ".bak");  // ↳ Initialisiert backup mit ReadLegacy(old + ".bak")
                    if (primary == null && backup == null) { failed++; continue; }  // ↳ Führt den Zweig aus, wenn primary == null && backup == null
                    Write(file, Encode(primary ?? backup!), overwrite: false);  // ↳ Gibt file aus
                    copied++;  // ↳ Erhöht copied um eins
                    if (primary == null) recovered++;  // ↳ Erhöht recovered um eins, falls primary == null
                    else if (backup != null && primary.S.Seed == backup.S.Seed)  // ↳ Sonst gilt die Bedingung backup != null && primary.S.Seed == backup…
                        Write(file + ".bak", Encode(backup), overwrite: false);  // ↳ Gibt file + ".bak" aus
                }  // ↳ Ende von geschützter Abschnitt
                catch (Exception ex) when (ex is InvalidDataException or IOException or UnauthorizedAccessException)  // ↳ Behandelt Exception
                {  // ↳ Beginn von Fehlerbehandlung
                    failed++;  // ↳ Erhöht failed um eins
                }  // ↳ Ende von Fehlerbehandlung
            }  // ↳ Ende von Zählschleife
            if (copied + failed == 0) return "";  // ↳ Liefert "", falls copied + failed == 0
            string message = $"Spielstände · {copied} übernommen";  // ↳ Initialisiert message mit $"Spielstände · {copied} übernommen"
            if (recovered > 0) message += $" · {recovered} aus Sicherung";  // ↳ Ergänzt message um $" · {recovered} aus…, falls recovered > 0
            if (failed > 0) message += $" · {failed} nicht lesbar";  // ↳ Ergänzt message um $" · {failed} nicht lesbar", falls failed > 0
            return message;  // ↳ Liefert message
        }  // ↳ Ende von geschützter Abschnitt
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)  // ↳ Behandelt Exception
        {  // ↳ Beginn von Fehlerbehandlung
            return "Übernahme fehlgeschlagen. Die ursprünglichen Spielstände bleiben erhalten.";  // ↳ Liefert "Übernahme fehlgeschlagen. Die…
        }  // ↳ Ende von Fehlerbehandlung
    }  // ↳ Ende von ImportFirstRun

    string FileName(int slot) => slot is >= 1 and <= 3  // ↳ FileName liefert je nach slot is >= 1 and <= 3 entweder Path.Combine… oder throw new…
        ? Path.Combine(folder, $"Tal-{slot}.bloomtal")  // ↳ Ergänzt die Deklaration von FileName
        : throw new ArgumentOutOfRangeException(nameof(slot));  // ↳ Ergänzt die Deklaration von FileName

    public bool Exists(int slot)  // ↳ Definiert Exists mit Rückgabetyp bool
    {  // ↳ Beginn von Exists
        string file = FileName(slot);  // ↳ Initialisiert file mit FileName(slot)
        return File.Exists(file) || File.Exists(file + ".bak");  // ↳ Liefert File.Exists(file) || File.Exists(file + "…
    }  // ↳ Ende von Exists

    static FileStream Lock(string file) => new(file + ".lock", FileMode.OpenOrCreate,  // ↳ Lock liefert eine neue Instanz mit (file + ".lock", FileMode.OpenOrCreate,…
        FileAccess.ReadWrite, FileShare.None, 1, FileOptions.DeleteOnClose);  // ↳ Übergibt FileAccess.ReadWrite

    static byte[] Read(string file)  // ↳ Definiert Read mit Rückgabetyp byte[]
    {  // ↳ Beginn von Read
        using var stream = File.OpenRead(file);  // ↳ Initialisiert stream mit File.OpenRead(file)
        Require(stream.Length > Header + Digest && stream.Length <= MaxFile, "Dateigröße");  // ↳ Prüft „Dateigröße“
        byte[] bytes = new byte[stream.Length];  // ↳ Initialisiert bytes mit new byte[stream.Length]
        stream.ReadExactly(bytes);  // ↳ Ruft stream.ReadExactly mit bytes auf
        return bytes;  // ↳ Liefert bytes
    }  // ↳ Ende von Read

    static void Write(string file, byte[] bytes, bool overwrite = true)  // ↳ Definiert die Aktion Write
    {  // ↳ Beginn von Write
        string tmp = file + "." + Guid.NewGuid().ToString("N") + ".tmp";  // ↳ Initialisiert tmp mit file + "." + Guid.NewGuid().ToString("N")…
        try  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        {  // ↳ Beginn von geschützter Abschnitt
            using (var stream = new FileStream(tmp, FileMode.CreateNew, FileAccess.Write, FileShare.None))  // ↳ Begrenzt die Lebensdauer von var stream = new FileStream(tmp, FileMode…
            {  // ↳ Beginn von Ressourcenblock
                stream.Write(bytes);  // ↳ Gibt bytes aus
                stream.Flush(true);  // ↳ Ruft stream.Flush mit true auf
            }  // ↳ Ende von Ressourcenblock
            File.Move(tmp, file, overwrite);  // ↳ Ruft File.Move auf
        }  // ↳ Ende von geschützter Abschnitt
        finally { if (File.Exists(tmp)) File.Delete(tmp); }  // ↳ Führt die Abschlussarbeiten auch im Fehlerfall aus
    }  // ↳ Ende von Write

    // Track the last successfully decoded generation per open session. A lock alone
    // cannot stop a stale client from replacing a newer save after the lock is released.
    readonly Dictionary<int, Generation> seen = [];  // ↳ Initialisiert seen mit []
    readonly record struct Generation(bool Backup, string Digest);  // ↳ Definiert den Datensatz Generation
    static Generation Identify(byte[] bytes, bool backup) =>  // ↳ Identify liefert eine neue Instanz mit (backup, Convert.ToHexString(SHA256…
        new(backup, Convert.ToHexString(SHA256.HashData(bytes)));  // ↳ Ergänzt die Deklaration von Identify

    public void Create(int slot, Valley valley)  // ↳ Definiert die Aktion Create
    {  // ↳ Beginn von Create
        string file = FileName(slot);  // ↳ Initialisiert file mit FileName(slot)
        using var guard = Lock(file);  // ↳ Initialisiert guard mit Lock(file)
        CreateLocked(slot, file, Encode(valley));  // ↳ Ruft CreateLocked auf
    }  // ↳ Ende von Create

    void CreateLocked(int slot, string file, byte[] bytes)  // ↳ Definiert die Aktion CreateLocked
    {  // ↳ Beginn von CreateLocked
        if (Exists(slot)) throw new IOException("Dieser Speicherplatz ist bereits belegt.");  // ↳ Lehnt die Eingabe mit IOException ab, falls Exists(slot)
        Write(file, bytes, overwrite: false);  // ↳ Gibt file aus
        seen[slot] = Identify(bytes, false);  // ↳ Setzt seen[slot] auf Identify(bytes, false)
    }  // ↳ Ende von CreateLocked

    public void Save(int slot, Valley valley)  // ↳ Definiert die Aktion Save
    {  // ↳ Beginn von Save
        string file = FileName(slot);  // ↳ Initialisiert file mit FileName(slot)
        using var guard = Lock(file);  // ↳ Initialisiert guard mit Lock(file)
        byte[] next = Encode(valley);  // ↳ Initialisiert next mit Encode(valley)
        if (Exists(slot))  // ↳ Führt den Zweig aus, wenn Exists(slot)
        {  // ↳ Beginn von Bedingung Exists(slot)
            var current = ReadLatest(file);  // ↳ Initialisiert current mit ReadLatest(file)
            if (seen.TryGetValue(slot, out var expected) && current.Version != expected)  // ↳ Lehnt die Eingabe mit IOException ab, falls seen.TryGetValue(slot, out var expected)…
                throw new IOException("Dieser Hof wurde inzwischen geändert. Bitte neu laden oder auf einen freien Platz kopieren.");  // ↳ Lehnt die Eingabe mit IOException ab
            // Keep the previous distinct state even when autosave and quit coincide.
            if (!current.Version.Backup)  // ↳ Führt den Zweig aus, wenn !current.Version.Backup
            {  // ↳ Beginn von Bedingung !current.Version.Backup
                if (current.Bytes.AsSpan().SequenceEqual(next))  // ↳ Führt den Zweig aus, wenn current.Bytes.AsSpan().SequenceEqual…
                {  // ↳ Beginn von Bedingung current.Bytes.AsSpan()…
                    seen[slot] = current.Version;  // ↳ Setzt seen[slot] auf current.Version
                    return;  // ↳ Beendet den Aufruf
                }  // ↳ Ende von Bedingung current.Bytes.AsSpan()…
                Write(file + ".bak", current.Bytes);  // ↳ Gibt file + ".bak" aus
            }  // ↳ Ende von Bedingung !current.Version.Backup
        }  // ↳ Ende von Bedingung Exists(slot)
        else if (seen.ContainsKey(slot))  // ↳ Sonst gilt die Bedingung seen.ContainsKey(slot)
        {  // ↳ Beginn von Bedingung seen.ContainsKey(slot)
            throw new IOException("Der Speicherplatz wurde inzwischen gelöscht.");  // ↳ Lehnt die Eingabe mit IOException ab
        }  // ↳ Ende von Bedingung seen.ContainsKey(slot)
        Write(file, next);  // ↳ Gibt file aus
        seen[slot] = Identify(next, false);  // ↳ Setzt seen[slot] auf Identify(next, false)
    }  // ↳ Ende von Save

    static (Valley World, byte[] Bytes, Generation Version) ReadLatest(string file)  // ↳ Definiert ReadLatest mit Rückgabetyp (Valley World, byte[] Bytes, Generation…
    {  // ↳ Beginn von ReadLatest
        if (File.Exists(file))  // ↳ Führt den Zweig aus, wenn File.Exists(file)
        {  // ↳ Beginn von Bedingung File.Exists(file)
            try  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
            {  // ↳ Beginn von geschützter Abschnitt
                var bytes = Read(file);  // ↳ Initialisiert bytes mit Read(file)
                return (Decode(bytes), bytes, Identify(bytes, false));  // ↳ Liefert (Decode(bytes), bytes, Identify(bytes,…
            }  // ↳ Ende von geschützter Abschnitt
            catch (Exception ex) when (ex is InvalidDataException or IOException or UnauthorizedAccessException)  // ↳ Behandelt Exception
            {  // ↳ Beginn von Fehlerbehandlung
                if (!File.Exists(file + ".bak")) throw;  // ↳ Gibt den Fehler weiter, falls !File.Exists(file + ".bak")
            }  // ↳ Ende von Fehlerbehandlung
        }  // ↳ Ende von Bedingung File.Exists(file)
        if (!File.Exists(file + ".bak")) throw new InvalidDataException("Der Spielstand ist leer.");  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls !File.Exists(file + ".bak")
        var backup = Read(file + ".bak");  // ↳ Initialisiert backup mit Read(file + ".bak")
        return (Decode(backup), backup, Identify(backup, true));  // ↳ Liefert (Decode(backup), backup, Identify(backup,…
    }  // ↳ Ende von ReadLatest

    public Valley Load(int slot)  // ↳ Definiert Load mit Rückgabetyp Valley
    {  // ↳ Beginn von Load
        Recovered = false;  // ↳ Setzt Recovered auf false
        string file = FileName(slot);  // ↳ Initialisiert file mit FileName(slot)
        using var guard = Lock(file);  // ↳ Initialisiert guard mit Lock(file)
        var current = ReadLatest(file);  // ↳ Initialisiert current mit ReadLatest(file)
        seen[slot] = current.Version;  // ↳ Setzt seen[slot] auf current.Version
        Recovered = current.Version.Backup;  // ↳ Setzt Recovered auf current.Version.Backup
        return current.World;  // ↳ Liefert current.World
    }  // ↳ Ende von Load

    public sealed record Overview(int Slot, string Name, string Village, int Day, int Minute,  // ↳ Definiert den Datensatz Overview
        decimal Cash, int Goods, int Jobs, string Digest);  // ↳ Übernimmt Cash vom Typ decimal

    // Reading a preview must never authorise a later write from a stale session.
    public Overview Inspect(int slot, bool backup)  // ↳ Definiert Inspect mit Rückgabetyp Overview
    {  // ↳ Beginn von Inspect
        string file = FileName(slot);  // ↳ Initialisiert file mit FileName(slot)
        using var guard = Lock(file);  // ↳ Initialisiert guard mit Lock(file)
        return Describe(slot, Read(backup ? file + ".bak" : file), backup);  // ↳ Behält die Vorschau einer einzelnen Sicherung bei.
    }  // ↳ Gibt die Sperre nach dem Lesen frei.

    static Overview Describe(int slot, byte[] bytes, bool backup)  // ↳ Name und Kennung beziehen sich auf dieselben Daten.
    {  // ↳ Liest auch die unterstützten Altstände.
        var v = Decode(bytes);  // ↳ Initialisiert v mit Decode(bytes)
        return new(slot, v.S.Name, v.S.Village, v.F.Day, (int)v.F.Minutes, v.F.Money,  // ↳ Liefert eine neue Instanz mit (slot, v.S.Name, v.S.Village, v.F.Day,…
            v.Stock, v.Player.Jobs.Count + v.Helper.Jobs.Count, Identify(bytes, backup).Digest);  // ↳ Übergibt v.Stock
    }  // ↳ Ende von Inspect

    public bool HasBackup(int slot) => File.Exists(FileName(slot) + ".bak");  // ↳ HasBackup liefert File.Exists(FileName(slot) + ".bak")

    public void CopyBackup(Overview preview, int target)  // ↳ Definiert die Aktion CopyBackup
    {  // ↳ Beginn von CopyBackup
        int source = preview.Slot;  // ↳ Initialisiert source mit preview.Slot
        if (source == target) throw new InvalidOperationException("Wähle einen anderen, freien Speicherplatz.");  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls source == target
        string file = FileName(source), destination = FileName(target);  // ↳ Legt file, destination vom Typ string an
        // Stable ordering even when two different processes try opposite directions.
        using var first = Lock(FileName(Math.Min(source, target)));  // ↳ Initialisiert first mit Lock(FileName(Math.Min(source, target)))
        using var second = Lock(FileName(Math.Max(source, target)));  // ↳ Initialisiert second mit Lock(FileName(Math.Max(source, target)))
        byte[] bytes = Read(file + ".bak");  // ↳ Initialisiert bytes mit Read(file + ".bak")
        Require(Identify(bytes, true).Digest == preview.Digest, "Sicherung hat sich geändert. Erneut prüfen");  // ↳ Prüft „Sicherung hat sich geändert. Erneut prüfen“
        var copy = Decode(bytes);  // ↳ Initialisiert copy mit Decode(bytes)
        CreateLocked(target, destination, Encode(copy));  // ↳ Ruft CreateLocked auf
    }  // ↳ Ende von CopyBackup

    public sealed record SlotPreview(int Slot, Overview? Main, string? Primary, string? Backup, bool MatchesLoaded);  // ↳ Eine fehlende Datei hat keine Kennung.

    static string? FileDigest(string path)  // ↳ Auch beschädigte Dateien vor einem Austausch schützen.
    {  // ↳ Liest ohne Speicherbelegung in Dateigröße.
        try  // ↳ Nur eine fehlende Datei gilt als leer.
        {  // ↳ Zugriffsfehler verhindern eine unvollständige Vorschau.
            using var stream = File.OpenRead(path);  // ↳ Hält die Datei während der Prüfung offen.
            return Convert.ToHexString(SHA256.HashData(stream));  // ↳ Verwendet dieselbe Kennung wie beim Laden.
        }  // ↳ Gibt die Datei frei.
        catch (FileNotFoundException) { return null; }  // ↳ Bemerkt auch eine erst nach der Anzeige entstandene Datei.
    }  // ↳ Ende der Dateiprüfung.

    public SlotPreview PreviewSlot(int slot)  // ↳ Bindet die Profilzeile an beide Dateien unter einer Sperre.
    {  // ↳ Die Vorschau verändert die Schreibberechtigung der Sitzung nicht.
        string file = FileName(slot);  // ↳ Prüft die Platznummer.
        using var guard = Lock(file);  // ↳ Schützt die gemeinsame Momentaufnahme.
        Overview? main = null;  // ↳ Eine alleinige Sicherung bleibt zugänglich.
        if (File.Exists(file))  // ↳ Ermittelt den sichtbaren Hof ohne ihn zu laden.
        {  // ↳ Auch ein beschädigter Stand bleibt nach ausdrücklicher Bestätigung löschbar.
            try { main = Describe(slot, Read(file), false); }  // ↳ Verwendet die gelesenen Bytes für Anzeige und Kennung.
            catch (InvalidDataException) { }  // ↳ Eine ungültige Hauptdatei wird unten als Rohdatei geprüft.
        }  // ↳ Andere Lesefehler stoppen die Vorschau.
        string? primary = main?.Digest ?? FileDigest(file), backup = FileDigest(file + ".bak");  // ↳ Bezieht auch die Sicherung ein.
        bool current = seen.TryGetValue(slot, out var old) && (old.Backup  // ↳ Vergleicht den aktiven Hof mit seiner zuletzt geladenen Fassung.
            ? main == null && backup == old.Digest : primary == old.Digest);  // ↳ Eine neue Hauptdatei ersetzt auch eine geladene Sicherung.
        return new(slot, main, primary, backup, current);  // ↳ Behält die Kennungen bis zur Bestätigung.
    }  // ↳ Ende der Platzvorschau.

    public void Delete(SlotPreview preview)  // ↳ Löscht ausschließlich den in der Profilansicht gewählten Dateistand.
    {  // ↳ Weder Datum noch Name reichen für die Freigabe.
        int slot = preview.Slot;  // ↳ Ziel und Dateikennungen gehören zusammen.
        string file = FileName(slot);  // ↳ Begrenzt das Ziel auf die drei Spielstände.
        using var guard = Lock(file);  // ↳ Kein anderer Spielprozess kann zwischen Prüfung und Löschen speichern.
        if ((preview.Primary == null && preview.Backup == null) ||  // ↳ Ein freier Platz ist kein Löschziel.
            FileDigest(file) != preview.Primary || FileDigest(file + ".bak") != preview.Backup)  // ↳ Prüft beide vor dem ersten Eingriff.
            throw new IOException("Spielstand oder Sicherung geändert. Bitte den Platz erneut prüfen.");  // ↳ Lässt bei Konflikten beide Dateien bestehen.
        File.Delete(file + ".bak");  // ↳ Ruft File.Delete mit file + ".bak" auf
        File.Delete(file);  // ↳ Ruft File.Delete mit file auf
        seen.Remove(slot);  // ↳ Entfernt slot aus seen
        Recovered = false;  // ↳ Setzt Recovered auf false
    }  // ↳ Ende von Delete

    static byte[] Raw(Valley valley)  // ↳ Definiert Raw mit Rückgabetyp byte[]
    {  // ↳ Beginn von Raw
        Require(valley.DealIntact,"Liefervertrag seit Abschluss oder Laden verändert");  // ↳ Verhindert Änderungen vor dem nächsten Speichern.
        Require(valley.RequestIntact,"Anfrage seit Ausgabe oder Laden verändert");  // ↳ Verhindert, dass eine gemeinsame Änderung von Preis und Grundlage beim Speichern zur neuen Zusage wird.
        Require(valley.SaleIntact,"Verkaufszusage seit Versand oder Laden verändert");  // ↳ Schützt beide Preisbelege vor einer gemeinsamen Änderung in der Sitzung.
        Require(valley.FreightIntact,"Ladeschein seit Versand oder Laden verändert");  // ↳ Auch bei gleichzeitig verändertem Preisansatz bleibt die ursprüngliche Zusage maßgeblich.
        Validate(valley.S);  // ↳ Ruft Validate mit valley.S auf
        var snapshot = new Snapshot(valley.S, valley.S.People.Select(p => p.Road.ToArray()).ToArray());  // ↳ Initialisiert snapshot mit ein neues Objekt vom Typ Snapshot
        return JsonSerializer.SerializeToUtf8Bytes(snapshot, Data.Json);  // ↳ Liefert JsonSerializer.SerializeToUtf8Bytes…
    }  // ↳ Ende von Raw

    // SHA-256 of the uncompressed state. The file digest also covers the Brotli stream, which
    // differs between runtime versions, so only this one compares states across .NET versions.
    public static string StateDigest(Valley valley) => Convert.ToHexString(SHA256.HashData(Raw(valley)));  // ↳ StateDigest liefert Convert.ToHexString(SHA256.HashData(Raw…

    public static byte[] Encode(Valley valley)  // ↳ Definiert Encode mit Rückgabetyp byte[]
    {  // ↳ Beginn von Encode
        try  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        {  // ↳ Beginn von geschützter Abschnitt
            byte[] raw = Raw(valley);  // ↳ Initialisiert raw mit Raw(valley)
            Require(raw.Length <= MaxRaw, "Datenmenge");  // ↳ Prüft „Datenmenge“
            var buffer = new byte[Header + BrotliEncoder.GetMaxCompressedLength(raw.Length) + Digest];  // ↳ Initialisiert buffer mit new byte[Header + BrotliEncoder…
            Magic.CopyTo(buffer);  // ↳ Ruft Magic.CopyTo mit buffer auf
            BinaryPrimitives.WriteInt32LittleEndian(buffer.AsSpan(8), raw.Length);  // ↳ Ruft BinaryPrimitives.WriteInt32LittleEndian auf
            Require(BrotliEncoder.TryCompress(raw, buffer.AsSpan(Header), out int n, 3, 22), "Komprimierung");  // ↳ Prüft „Komprimierung“
            SHA256.HashData(buffer.AsSpan(0, Header + n), buffer.AsSpan(Header + n, Digest));  // ↳ Ruft SHA256.HashData auf
            return buffer[..(Header + n + Digest)];  // ↳ Liefert buffer[..(Header + n + Digest)]
        }  // ↳ Ende von geschützter Abschnitt
        catch (Exception ex) when (Malformed(ex))  // ↳ Behandelt Exception
        {  // ↳ Beginn von Fehlerbehandlung
            throw new InvalidDataException("Der Hof enthält ungültige Daten.", ex);  // ↳ Lehnt die Eingabe mit InvalidDataException ab
        }  // ↳ Ende von Fehlerbehandlung
    }  // ↳ Ende von Encode

    public static Valley Decode(byte[] file)  // ↳ Definiert Decode mit Rückgabetyp Valley
    {  // ↳ Beginn von Decode
        try  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        {  // ↳ Beginn von geschützter Abschnitt
            bool legacy = file.AsSpan().StartsWith(LegacyMagic);  // ↳ Initialisiert legacy mit file.AsSpan().StartsWith(LegacyMagic)
            Require(file.Length > Header + Digest && file.Length <= MaxFile && (legacy || file.AsSpan().StartsWith(Magic)),  // ↳ Prüft „Dateiformat oder Version“
                "Dateiformat oder Version");  // ↳ Übergibt "Dateiformat oder Version"
            int end = file.Length - Digest;  // ↳ Initialisiert end mit file.Length - Digest
            int size = BinaryPrimitives.ReadInt32LittleEndian(file.AsSpan(8));  // ↳ Initialisiert size mit BinaryPrimitives.ReadInt32LittleEndian…
            Require(size > 0 && size <= MaxRaw, "Dateigröße");  // ↳ Prüft „Dateigröße“
            Require(CryptographicOperations.FixedTimeEquals(SHA256.HashData(file.AsSpan(0, end)), file.AsSpan(end)),  // ↳ Prüft „Prüfsumme“
                "Prüfsumme");  // ↳ Übergibt "Prüfsumme"
            byte[] raw = new byte[size];  // ↳ Initialisiert raw mit new byte[size]
            using var decoder = new BrotliDecoder();  // ↳ Initialisiert decoder mit ein neues Objekt vom Typ BrotliDecoder
            var result = decoder.Decompress(file.AsSpan(Header, end - Header), raw, out int used, out int written);  // ↳ Initialisiert result mit decoder.Decompress(file.AsSpan(Header, end…
            Require(result == OperationStatus.Done && used == end - Header && written == size, "Komprimierung");  // ↳ Prüft „Komprimierung“
            var options = legacy ? LegacyJson : Data.Json;  // ↳ Initialisiert options mit je nach legacy entweder LegacyJson oder Data.Json
            var snapshot = JsonSerializer.Deserialize<Snapshot>(raw, options)  // ↳ Initialisiert snapshot mit JsonSerializer… oder ersatzweise throw new InvalidDat…
                ?? throw new InvalidDataException("Der Spielstand enthält keine Welt.");  // ↳ Ergänzt den Wert für snapshot
            State s = snapshot.World;  // ↳ Initialisiert s mit snapshot.World
            Require(s.Version == (legacy ? 1 : 2), "Versionskennung");  // ↳ Prüft „Versionskennung“
            // Check the original representation before applying any migration.
            Require(raw.AsSpan().SequenceEqual(JsonSerializer.SerializeToUtf8Bytes(snapshot, options)), "Feldstruktur");  // ↳ Prüft „Feldstruktur“
            if (legacy) s.Version = 2;  // ↳ Setzt s.Version auf 2, falls legacy
            if(s.Fishery==null)Valley.InitFishery(s,false);  // ↳ Ruft Valley.InitFishery auf, falls s.Fishery==null
            if(s.Diary==null)Valley.StartGarden(s,true);  // ↳ Ruft Valley.StartGarden auf, falls s.Diary==null
            else Valley.AdoptCatalog(s);  // ↳ Führt den Alternativzweig aus
            if(s.Packs==null)Valley.StartPacks(s);  // ↳ Ruft Valley.StartPacks mit s auf, falls s.Packs==null
            if(s.Chronicle==null)Chronicle.Begin(s);  // ↳ Ruft Chronicle.Begin mit s auf, falls s.Chronicle==null
            if(s.Books==null)s.Books=Valley.AdoptBooks(s);  // ↳ Setzt s.Books auf Valley.AdoptBooks(s), falls s.Books==null
            Require(snapshot.Routes.Length == 6 && s.People.Count == 6, "Weglisten");  // ↳ Prüft „Weglisten“
            for (int i = 0; i < snapshot.Routes.Length; i++)  // ↳ Wiederholt den Schritt, solange i < snapshot.Routes.Length
            {  // ↳ Beginn von Zählschleife
                Require(snapshot.Routes[i].Length <= Cell.Count, "Weglänge");  // ↳ Prüft „Weglänge“
                s.People[i].Road = new Queue<Cell>(snapshot.Routes[i]);  // ↳ Setzt s.People[i].Road auf ein neues Objekt vom Typ Queue<Cell>
            }  // ↳ Ende von Zählschleife
            return Validate(s, loading: true);  // ↳ Liefert Validate(s, loading: true)
        }  // ↳ Ende von geschützter Abschnitt
        catch (Exception ex) when (Malformed(ex))  // ↳ Behandelt Exception
        {  // ↳ Beginn von Fehlerbehandlung
            throw new InvalidDataException("Der Spielstand enthält ungültige Daten.", ex);  // ↳ Lehnt die Eingabe mit InvalidDataException ab
        }  // ↳ Ende von Fehlerbehandlung
    }  // ↳ Ende von Decode

    static bool Malformed(Exception e) => e is JsonException or ArgumentException or KeyNotFoundException  // ↳ Malformed liefert e is JsonException or ArgumentException or…
        or InvalidOperationException or NullReferenceException or IndexOutOfRangeException or OverflowException  // ↳ Ergänzt die Deklaration von Malformed
        or FormatException or NotSupportedException;  // ↳ Ergänzt die Deklaration von Malformed
}  // ↳ Ende von ValleyStore
