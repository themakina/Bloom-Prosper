using System.Security.Cryptography;
using System.Text.Json;
using Tal;

// Run from the repository root. The fixture paths are fixed here, never read from a savegame.
var samples = new Dictionary<string, Func<Valley>>(StringComparer.Ordinal);
foreach (uint seed in new uint[] { 263, 1, 7, 3741 })
    samples.Add($"Seed-{seed}", () => Valley.Create(seed));
foreach (var file in Directory.EnumerateFiles("native/TalTests/Fixtures", "*.bloomtal")
    .Concat(Directory.EnumerateFiles("docs/Weitental2/Tests23/Alt022", "*.bloomtal"))
    .Append("docs/Weitental2/Tests29/Referenz28/Schaugarten.bloomtal"))
    samples.Add(Path.GetFileName(file), () => ValleyStore.Decode(File.ReadAllBytes(file)));

Dictionary<string,string[]> ReadReference(string filename)
{
    var reference = File.ReadLines("native/Tools/Wegprobe/"+filename).Skip(1)
        .Select(row => row.Split('\t')).ToDictionary(row => row[0], StringComparer.Ordinal);
    if (!samples.Keys.ToHashSet().SetEquals(reference.Keys))
        throw new InvalidDataException("Geänderte Testauswahl. Den Bezug zur Ausgangsversion prüfen.");
    return reference;
}
var morning = ReadReference("Referenz.tsv");
var previous = ReadReference("Referenz26.tsv");
// The playable garden has acquired facilities since the historical text snapshots.
const string summer = "Sommergarten";
samples.Add(summer, () => ValleyStore.Decode(File.ReadAllBytes("native/Tal/Schaugarten.bloomtal")));
int count = 0;
foreach (var (name, create) in samples)
{
    var valley = create();
    var before = ValleyStore.Encode(valley);
    var actions = valley.Possibilities().ToArray();
    var keys = actions.Select(a => a.Key).ToHashSet();
    if (keys.Count != actions.Length || !keys.SetEquals(Explanation.All.Keys) ||
        actions.Any(a => a.Key.Length == 0 || a.Title.Length == 0 || a.Link.Length == 0 || !Enum.IsDefined(a.Go)))
        throw new InvalidDataException($"Unvollständige Spielhilfe bei {name}.");
    if (!ValleyStore.Encode(valley).SequenceEqual(before))
        throw new InvalidDataException($"Der Abruf hat den Hofzustand bei {name} verändert.");
    count += actions.Length;
    if (name == summer)
    {
        foreach (var (key, goal) in new[] { ("pump", Destination.Station), ("coop", Destination.Flock),
                                            ("glass", Destination.Inspect), ("pond", Destination.Fish) })
        {
            var action = actions.Single(a => a.Key == key);
            if (!action.Ready || action.Go != goal || valley.By(action.Site)?.Kind != key)
                throw new InvalidDataException($"Falsches Direktziel im Sommergarten bei {key}.");
        }
        if (!ValleyStore.Decode(before).Possibilities().SequenceEqual(actions))
            throw new InvalidDataException("Veränderte Hilfsziele nach dem Laden des Sommergartens.");
        continue;
    }
    void Verify(string[] baseline, IEnumerable<Opportunity> current, string branch)
    {
        var rows=current.ToArray();
        string digest=Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(rows)));
        if (baseline[1]!=rows.Length.ToString() || baseline[2]!=digest)
            throw new InvalidDataException($"Abweichende Ausgabe bei {name} ({branch}). Reihenfolge, Texte und Ziele gegen die Referenz prüfen.");
    }
    // Only the historic Morgenrunde build used 43 as the numeric ID of Morning.
    // These projections are confined to the comparison. They never touch a save.
    var known=actions.Where(x=>x.Key!="nature").ToArray();
    Verify(morning[name], known.Take(47).Select(x=>x.Go==Destination.Morning?x with{Go=(Destination)43}:x), "73aa4f0");
    Verify(previous[name], known.Where(x=>x.Key!="morning"), "0.2.0.26");
}
Console.WriteLine($"OK Wegprobe · {samples.Count} Fälle · {count} Einträge · beide Ausgangsstände, Sommergarten mit vier Direktzielen und unveränderter Hof");
