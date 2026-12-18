using System.Security.Cryptography;  // ↳ Importiert System.Security.Cryptography
using System.Text.Json;  // ↳ Importiert System.Text.Json
using Tal;  // ↳ Importiert Tal

// Run from the repository root. The fixture paths are fixed here, never read from a savegame.
var samples = new Dictionary<string, Func<Valley>>(StringComparer.Ordinal);  // ↳ Initialisiert samples mit ein neues Objekt vom Typ Dictionary<string, Func<Valley>>
foreach (uint seed in new uint[] { 263, 1, 7, 3741 })  // ↳ Verarbeitet jedes seed aus new uint[] { 263, 1, 7, 3741 }
    samples.Add($"Seed-{seed}", () => Valley.Create(seed));  // ↳ Ergänzt $"Seed-{seed}" in samples
foreach (var file in Directory.EnumerateFiles("native/TalTests/Fixtures", "*.bloomtal")  // ↳ Verarbeitet jedes file aus Directory.EnumerateFiles…
    .Concat(Directory.EnumerateFiles("docs/Weitental2/Tests23/Alt022", "*.bloomtal"))  // ↳ Ergänzt die Argumente von Directory.EnumerateFiles…
    .Append("docs/Weitental2/Tests29/Referenz28/Schaugarten.bloomtal"))  // ↳ Ergänzt die Argumente von Directory.EnumerateFiles…
    samples.Add(Path.GetFileName(file), () => ValleyStore.Decode(File.ReadAllBytes(file)));  // ↳ Ergänzt Path.GetFileName(file) in samples

Dictionary<string,string[]> ReadReference(string filename)  // ↳ Definiert die lokale Funktion ReadReference
{  // ↳ Beginn von ReadReference
    var reference = File.ReadLines("native/Tools/Wegprobe/"+filename).Skip(1)  // ↳ Initialisiert reference mit File.ReadLines("native/Tools/Wegprobe/"…
        .Select(row => row.Split('\t')).ToDictionary(row => row[0], StringComparer.Ordinal);  // ↳ Ergänzt die Argumente von File.ReadLines…
    if (!samples.Keys.ToHashSet().SetEquals(reference.Keys))  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls !samples.Keys.ToHashSet().SetEquals…
        throw new InvalidDataException("Geänderte Testauswahl. Den Bezug zur Ausgangsversion prüfen.");  // ↳ Lehnt die Eingabe mit InvalidDataException ab
    return reference;  // ↳ Liefert reference
}  // ↳ Ende von ReadReference
var morning = ReadReference("Referenz.tsv");  // ↳ Initialisiert morning mit ReadReference("Referenz.tsv")
var previous = ReadReference("Referenz26.tsv");  // ↳ Initialisiert previous mit ReadReference("Referenz26.tsv")
// The playable garden has acquired facilities since the historical text snapshots.
const string summer = "Sommergarten";  // ↳ Initialisiert summer mit "Sommergarten"
samples.Add(summer, () => ValleyStore.Decode(File.ReadAllBytes("native/Tal/Schaugarten.bloomtal")));  // ↳ Ergänzt summer in samples
int count = 0;  // ↳ Initialisiert count mit 0
foreach (var (name, create) in samples)  // ↳ Setzt den Ausdruck fort
{  // ↳ Beginn des Blocks
    var valley = create();  // ↳ Initialisiert valley mit create()
    var before = ValleyStore.Encode(valley);  // ↳ Initialisiert before mit ValleyStore.Encode(valley)
    var actions = valley.Possibilities().ToArray();  // ↳ Initialisiert actions mit ein Array aus valley.Possibilities()
    var keys = actions.Select(a => a.Key).ToHashSet();  // ↳ Initialisiert keys mit actions.Select(a => a.Key).ToHashSet()
    if (keys.Count != actions.Length || !keys.SetEquals(Explanation.All.Keys) ||  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls keys.Count != actions.Length || !keys…
        actions.Any(a => a.Key.Length == 0 || a.Title.Length == 0 || a.Link.Length == 0 || !Enum.IsDefined(a.Go)))  // ↳ Ruft actions.Any auf
        throw new InvalidDataException($"Unvollständige Spielhilfe bei {name}.");  // ↳ Lehnt die Eingabe mit InvalidDataException ab
    if (!ValleyStore.Encode(valley).SequenceEqual(before))  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls !ValleyStore.Encode(valley)…
        throw new InvalidDataException($"Der Abruf hat den Hofzustand bei {name} verändert.");  // ↳ Lehnt die Eingabe mit InvalidDataException ab
    count += actions.Length;  // ↳ Ergänzt count um actions.Length
    if (name == summer)  // ↳ Führt den Zweig aus, wenn name == summer
    {  // ↳ Beginn von Bedingung name == summer
        foreach (var (key, goal) in new[] { ("pump", Destination.Station), ("coop", Destination.Flock),  // ↳ Setzt den Ausdruck fort
                                            ("glass", Destination.Inspect), ("pond", Destination.Fish) })  // ↳ Setzt den Ausdruck fort
        {  // ↳ Beginn von Bedingung name == summer
            var action = actions.Single(a => a.Key == key);  // ↳ Initialisiert action mit den eindeutigen Treffer aus actions
            if (!action.Ready || action.Go != goal || valley.By(action.Site)?.Kind != key)  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls !action.Ready || action.Go != goal ||…
                throw new InvalidDataException($"Falsches Direktziel im Sommergarten bei {key}.");  // ↳ Lehnt die Eingabe mit InvalidDataException ab
        }  // ↳ Ende von Bedingung name == summer
        if (!ValleyStore.Decode(before).Possibilities().SequenceEqual(actions))  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls !ValleyStore.Decode(before)…
            throw new InvalidDataException("Veränderte Hilfsziele nach dem Laden des Sommergartens.");  // ↳ Lehnt die Eingabe mit InvalidDataException ab
        continue;  // ↳ Wechselt zum nächsten Durchlauf
    }  // ↳ Ende von Bedingung name == summer
    void Verify(string[] baseline, IEnumerable<Opportunity> current, string branch)  // ↳ Definiert die lokale Funktion Verify
    {  // ↳ Beginn von Verify
        var rows=current.ToArray();  // ↳ Initialisiert rows mit ein Array aus current
        string digest=Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(rows)));  // ↳ Initialisiert digest mit Convert.ToHexString(SHA256.HashData…
        if (baseline[1]!=rows.Length.ToString() || baseline[2]!=digest)  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls baseline[1]!=rows.Length.ToString() ||…
            throw new InvalidDataException($"Abweichende Ausgabe bei {name} ({branch}). Reihenfolge, Texte und Ziele gegen die Referenz prüfen.");  // ↳ Lehnt die Eingabe mit InvalidDataException ab
    }  // ↳ Ende von Verify
    // Only the historic Morgenrunde build used 43 as the numeric ID of Morning.
    // These projections are confined to the comparison. They never touch a save.
    var known=actions.Where(x=>x.Key!="nature").ToArray();  // ↳ Initialisiert known mit ein Array aus actions.Where(x=>x.Key!="nature")
    Verify(morning[name], known.Take(47).Select(x=>x.Go==Destination.Morning?x with{Go=(Destination)43}:x), "73aa4f0");  // ↳ Prüft „73aa4f0“
    Verify(previous[name], known.Where(x=>x.Key!="morning"), "0.2.0.26");  // ↳ Prüft „0.2.0.26“
}  // ↳ Ende des Blocks
Console.WriteLine($"OK Wegprobe · {samples.Count} Fälle · {count} Einträge · beide Ausgangsstände, Sommergarten mit vier Direktzielen und unveränderter Hof");  // ↳ Gibt $"OK Wegprobe · {samples.Count}… aus
