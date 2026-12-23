using System.Security.Cryptography;  // ↳ Importiert System.Security.Cryptography
using System.Text.Json;  // ↳ Importiert System.Text.Json
using Tal;  // ↳ Importiert Tal

// Im Projektverzeichnis ausführen. Die Pfade stammen ausschließlich aus dieser Prüfdatei.
var samples = new Dictionary<string, Func<Valley>>(StringComparer.Ordinal);  // ↳ Ordnet jedem Namen genau eine Funktion zum Laden des Hofs zu.
foreach (uint seed in new uint[] { 263, 1, 7, 3741 })  // ↳ Lässt vier neue Höfe mit festgelegten Startwerten entstehen.
    samples.Add($"Seed-{seed}", () => Valley.Create(seed));  // ↳ Merkt sich, wie der Hof für diesen Startwert neu angelegt wird.
foreach (var file in Directory.EnumerateFiles("native/TalTests/Fixtures", "*.bloomtal")  // ↳ Liest die gesicherten Testhöfe aus dem Projekt.
    .Concat(Directory.EnumerateFiles("docs/Weitental2/Tests23/Alt022", "*.bloomtal"))  // ↳ Nimmt die alten Spielstände aus Version 0.2.0.22 hinzu.
    .Append("docs/Weitental2/Tests29/Referenz28/Schaugarten.bloomtal"))  // ↳ Ergänzt den unveränderten Schaugarten der früheren Referenz.
    samples.Add(Path.GetFileName(file), () => ValleyStore.Decode(File.ReadAllBytes(file)));  // ↳ Verknüpft den Dateinamen mit dem Laden des zugehörigen Spielstands.

string[] later = ["Markt029.bloomtal", "Schaugarten029.bloomtal"];  // ↳ Beide Höfe kamen nach den Vergleichsdaten hinzu und müssen trotzdem geladen werden.
Dictionary<string,string[]> ReadReference(string filename)  // ↳ Definiert die lokale Funktion ReadReference
{  // ↳ Beginn von ReadReference
    var reference = File.ReadLines("native/Tools/Wegprobe/"+filename).Skip(1)  // ↳ Liest das Vergleichsprotokoll ohne Kopfzeile.
        .Select(row => row.Split('\t')).ToDictionary(row => row[0], StringComparer.Ordinal);  // ↳ Ordnet jeder Probe die Sollzahl und die Prüfsumme zu.
    if (!later.All(samples.ContainsKey) || !samples.Keys.Except(later).ToHashSet().SetEquals(reference.Keys))  // ↳ Verlangt genau die ursprünglichen Fälle und die zwei späteren Höfe.
        throw new InvalidDataException("Geänderte Testauswahl. Den Bezug zur Ausgangsversion prüfen.");  // ↳ Lehnt die Eingabe mit InvalidDataException ab
    return reference;  // ↳ Liefert reference
}  // ↳ Ende von ReadReference
var morning = ReadReference("Referenz.tsv");  // ↳ Initialisiert morning mit ReadReference("Referenz.tsv")
var previous = ReadReference("Referenz26.tsv");  // ↳ Initialisiert previous mit ReadReference("Referenz26.tsv")
// Der spielbare Garten hat seit dem Textvergleich zusätzliche Einrichtungen bekommen.
const string summer = "Sommergarten";  // ↳ Initialisiert summer mit "Sommergarten"
samples.Add(summer, () => ValleyStore.Decode(File.ReadAllBytes("native/Tal/Schaugarten.bloomtal")));  // ↳ Ergänzt summer in samples
int count = 0;  // ↳ Initialisiert count mit 0
foreach (var (name, create) in samples)  // ↳ Prüft jeden neu erzeugten und jeden gespeicherten Hof einzeln.
{  // ↳ Beginn des Blocks
    var valley = create();  // ↳ Erzeugt oder lädt genau den zu prüfenden Hof.
    var before = ValleyStore.Encode(valley);  // ↳ Sichert die Bytes vor dem Aufruf der Spielhilfe.
    var actions = valley.Possibilities().ToArray();  // ↳ Sammelt alle aktuellen Hilfseinträge in ihrer Spielreihenfolge.
    var keys = actions.Select(a => a.Key).ToHashSet();  // ↳ Ermittelt die darin enthaltenen eindeutigen Kennungen.
    if (keys.Count != actions.Length || !keys.SetEquals(Explanation.All.Keys) ||  // ↳ Vergleicht Menge und Anzahl mit dem Hilfekatalog.
        actions.Any(a => a.Key.Length == 0 || a.Title.Length == 0 || a.Link.Length == 0 || !Enum.IsDefined(a.Go)))  // ↳ Sucht fehlende Titel, Links, Kennungen oder ungültige Navigationsziele.
        throw new InvalidDataException($"Unvollständige Spielhilfe bei {name}.");  // ↳ Lehnt die Eingabe mit InvalidDataException ab
    if (!ValleyStore.Encode(valley).SequenceEqual(before))  // ↳ Vergleicht den Hof nach dem Aufruf bytegenau mit dem Ausgangszustand.
        throw new InvalidDataException($"Der Abruf hat den Hofzustand bei {name} verändert.");  // ↳ Lehnt die Eingabe mit InvalidDataException ab
    count += actions.Length;  // ↳ Ergänzt count um actions.Length
    if (!ValleyStore.Decode(before).Possibilities().SequenceEqual(actions))  // ↳ Prüft für alle Höfe die aktuellen Texte, Reihenfolge und Ziele nach erneutem Laden.
        throw new InvalidDataException($"Veränderte Hilfsziele nach dem Laden von {name}.");  // ↳ Nennt den betroffenen Hof im Testprotokoll.
    // Beide Gestaltungsziele gehören zur heutigen Hilfe und haben keine historische Prüfsumme.
    var facade = actions.Single(a => a.Key == "lasur");
    var chair = actions.Single(a => a.Key == "stuhl");
    var terrace = valley.S.Sites.FirstOrDefault(b => b.Kind == "terrace" && b.Owner == 0);
    if (!facade.Ready || facade.Go != Destination.Inspect || facade.Site != valley.Home.Id ||
        !chair.Ready || chair.Go != (terrace == null ? Destination.Build : Destination.Inspect) ||
        chair.Site != (terrace?.Id ?? 0) || chair.Plan != (terrace == null ? "terrace" : ""))
        throw new InvalidDataException($"Falsches Gestaltungsziel für Haus oder Stuhl bei {name}.");
    if (later.Contains(name))  // ↳ Die beiden neueren Höfe fehlen in den historischen Versionen.
        continue;  // ↳ Überspringt nur die historischen Prüfsummen für diese Höfe.
    if (name == summer)  // ↳ Führt den Zweig aus, wenn name == summer
    {  // ↳ Beginn von Bedingung name == summer
        foreach (var (key, goal) in new[] { ("pump", Destination.Station), ("coop", Destination.Flock),  // ↳ Prüft die Ziele der Pumpe und des Stalls.
                                            ("glass", Destination.Inspect), ("pond", Destination.Fish) })  // ↳ Nimmt Gewächshaus und Teich hinzu.
        {  // ↳ Beginn von Bedingung name == summer
            var action = actions.Single(a => a.Key == key);  // ↳ Erwartet genau einen Hilfseintrag zur Einrichtung.
            if (!action.Ready || action.Go != goal || valley.By(action.Site)?.Kind != key)  // ↳ Verlangt einen sofort nutzbaren Link zum passenden Gebäude und Menü.
                throw new InvalidDataException($"Falsches Direktziel im Sommergarten bei {key}.");  // ↳ Lehnt die Eingabe mit InvalidDataException ab
        }  // ↳ Ende von Bedingung name == summer
        continue;  // ↳ Wechselt zum nächsten Durchlauf
    }  // ↳ Ende von Bedingung name == summer
    void Verify(string[] baseline, IEnumerable<Opportunity> current, string branch)  // ↳ Definiert die lokale Funktion Verify
    {  // ↳ Beginn von Verify
        var rows=current.ToArray();  // ↳ Hält die Einträge in der historischen Reihenfolge fest.
        string digest=Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(rows)));  // ↳ Berechnet die SHA-256-Prüfsumme der serialisierten Hilfseinträge.
        if (baseline[1]!=rows.Length.ToString() || baseline[2]!=digest)  // ↳ Prüft sowohl Anzahl als auch Inhalt und Reihenfolge.
            throw new InvalidDataException($"Abweichende Ausgabe bei {name} ({branch}). Reihenfolge, Texte und Ziele gegen die Referenz prüfen.");  // ↳ Lehnt die Eingabe mit InvalidDataException ab
    }  // ↳ Ende von Verify
    // Nur die alte Morgenrunde verwendete für Morning die Nummer 43.
    // Die Anpassungen für den Vergleich berühren keine Spielstände.
    const string range = "Bis 6 m bewässern, mit Solarspeicher bis 9 m.";  // ↳ Kontrolliert die beiden heute möglichen Reichweiten vor dem Vergleich.
    const string oldRange = "Regentonne, Bodenfühler und Bewässerung im 6-m-Radius.";  // ↳ Hält den exakten Ausgangstext der beiden Referenzen fest.
    if (!actions.Single(x => x.Key == "pump").Detail.StartsWith(range + " Grundpreis · ", StringComparison.Ordinal))  // ↳ Eine fehlende oder falsche Reichweite muss die Prüfung weiterhin stoppen.
        throw new InvalidDataException($"Falsche Reichweite der Regenstation bei {name}.");  // ↳ Benennt den betroffenen Hof.
    var known = actions  // ↳ Projiziert nur die historische Ansicht. Die aktuellen Einträge bleiben unverändert.
        .Select(x => x.Key == "pump" ? x with { Detail = oldRange + x.Detail[range.Length..] } : x)  // ↳ Vergleicht Preis, Ziel und Reihenfolge unverändert mit beiden Ständen.
        .Where(x => x.Key is not ("nature" or "breeding" or "crew" or "chain" or "chronicle" or "enterprise" or "lasur" or "stuhl" or "hive" or "weidestall"  // ↳ Diese Bereiche kamen nach den beiden Referenzen hinzu, darunter Bienenstand (BP-052.01) und Offenstall der Weidetiere (BP-052.02).
            or "story" or "events" or "friends" or "boerse" or "rivals" or "umland"  // ↳ Die sechs Fenster mit eigenem Hilfethema seit 1.6 (BP-136.01), sie stehen hinter allen älteren Einträgen.
            or "mixed" or "retreat" or "sky" or "rain" or "bodenart" or "settlement"  // ↳ Danach Mischkultur, Sitzplatzberatung, Wetterstation, Regenmesser, Bodenarten und Ortsentwicklung mit eigenem Hilfethema (BP-136.01).
            or "farm"  // ↳ Dazu die Betriebsübersicht, deren F1 bis dahin den Arbeitsplan erklärte (BP-136.01).
            or "tax"  // ↳ Dazu die Steuerseite der Hofkasse, deren F1 bis zum 23.12. den Kredit erklärte (BP-071.10).
            or "cover" or "takeover"  // ↳ Ebenso Versicherung und Hofübergabe der Hofkasse (BP-136.01).
            or "uebersicht" or "regeln" or "ursachen"  // ↳ Ebenso Betriebsübersicht, Betriebsregeln und Ursachen im Hofbuch (BP-136.01).
            or "karte"  // ↳ Dazu die Landkarte (BP-012.01).
            or "ego"  // ↳ Dazu die Ego-Ansicht, die mit Paket 12 der Bedienung ein eigenes Hilfethema bekam (BP-136.01).
            or "hausbau"  // ↳ Dazu der Hausbau für das Eigenheim (BP-021.25).
            or "projekt"  // ↳ Dazu das Fenster „Dorfprojekt“ (BP-088.05), das keine der beiden Referenzen kennt.
            or "mitmachen"  // ↳ Dazu das Fenster „Beim Fest mitmachen“ (BP-088.06), das keine der beiden Referenzen kennt.
            or "smoke"))  // ↳ Zuletzt die Räucherkammer (BP-047.13), eine Anlage wie Bienenstand und Offenstall, die keine der beiden Referenzen kennt.
        .Select(x => x.Key == "trial"  // ↳ Der Beetvergleich hat inzwischen die zusätzliche Frage nach der Sorte.
            ? x with { Detail = x.Detail.Replace("Standort, Abstand oder Sorte", "Standort oder Abstand", StringComparison.Ordinal) }  // ↳ Stellt nur die frühere Aufzählung für den Textabgleich her.
            : x)  // ↳ Alle anderen Texte und Direktziele müssen unverändert übereinstimmen.
        .Select(x => x.Key == "feed"  // ↳ Der Kompostvorrat nennt eine Portion seit dem 23.12. in der Einzahl (BP-105.06).
            ? x with { Detail = x.Detail.Replace("Vorrat am Hof · 1 Portion.", "Vorrat am Hof · 1 Portionen.", StringComparison.Ordinal) }  // ↳ Stellt nur die frühere Mehrzahl für den Textabgleich her.
            : x)  // ↳ Mehrere Portionen standen schon immer in der Mehrzahl.
        .ToArray();  // ↳ Nutzt dieselbe Reihenfolge für beide Vergleiche.
    Verify(morning[name], known.Take(47).Select(x=>x.Go==Destination.Morning?x with{Go=(Destination)43}:x), "73aa4f0");  // ↳ Prüft „73aa4f0“
    Verify(previous[name], known.Where(x=>x.Key!="morning"), "0.2.0.26");  // ↳ Prüft „0.2.0.26“
}  // ↳ Ende des Blocks
Console.WriteLine($"OK Wegprobe · {samples.Count} Fälle · {count} Einträge · beide Ausgangsstände, zwei weitere Höfe, Sommergarten mit vier Direktzielen und unveränderter Hof");  // ↳ Meldet die Anzahl der geprüften Höfe und Hilfseinträge.
