using System.Security.Cryptography;
using System.Text.Json;
using Tal;

// Run from the repository root. The fixture paths are fixed here, never read from a savegame.
var samples = new Dictionary<string, Func<Valley>>(StringComparer.Ordinal);
foreach (uint seed in new uint[] { 263, 1, 7, 3741 })
    samples.Add($"Seed-{seed}", () => Valley.Create(seed));
foreach (var file in Directory.EnumerateFiles("native/TalTests/Fixtures", "*.bloomtal")
    .Concat(Directory.EnumerateFiles("docs/Weitental2/Tests23/Alt022", "*.bloomtal"))
    .Append("native/Tal/Schaugarten.bloomtal"))
    samples.Add(Path.GetFileName(file), () => ValleyStore.Decode(File.ReadAllBytes(file)));

var reference = File.ReadLines("native/Tools/Wegprobe/Referenz.tsv").Skip(1)
    .Select(row => row.Split('\t')).ToDictionary(row => row[0], StringComparer.Ordinal);
if (!samples.Keys.ToHashSet().SetEquals(reference.Keys))
    throw new InvalidDataException("Geänderte Testauswahl. Den Bezug zur Ausgangsversion prüfen.");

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
    string digest = Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(actions)));
    if (reference[name][1] != actions.Length.ToString() || reference[name][2] != digest)
        throw new InvalidDataException($"Abweichende Ausgabe bei {name}. Reihenfolge, Texte und Ziele gegen die Referenz prüfen.");
    count += actions.Length;
}
Console.WriteLine($"OK Wegprobe · {samples.Count} Fälle · {count} Einträge · identische Ausgabe und unveränderter Hof");
