using Tal;  // ↳ Importiert Tal

// Rückmeldung der Einzelproben an die Testnachweise im Katalog (BP-115.07, TalCore/ContentProof.cs). Jede Probe meldet die
// Karten, die sie tatsächlich durchgespielt hat. Settle vergleicht beide Richtungen: Jede Karte mit dem Nachweis dieser
// Probe muss durchlaufen sein, und jede durchlaufene Karte muss als „Getestet“ geführt werden.
static class Proven  // ↳ Definiert die Klasse Proven
{  // ↳ Beginn von Proven
    static readonly Dictionary<string,HashSet<string>> seen=[];  // ↳ Durchlaufene Karten je Probedatei.
    public static void Mark(string probe,params string[] ids){  // ↳ Meldet durchgespielte Karten einer Probe.
        if(!seen.TryGetValue(probe,out var done))seen[probe]=done=[];  // ↳ Legt die Menge beim ersten Eintrag der Probe an.
        foreach(var id in ids){  // ↳ Prüft jede gemeldete Kennung einzeln.
            if(!Valley.Library.Cards.ContainsKey(id))throw new InvalidOperationException("Testnachweis · unbekannte Karte "+id);  // ↳ Ein Tippfehler darf keine Lücke verdecken.
            done.Add(id);  // ↳ Mehrfache Meldungen derselben Karte zählen einmal.
        }  // ↳ Ende der Meldung.
    }  // ↳ Ende von Mark
    public static int Settle(string probe){  // ↳ Vergleicht Nachweise und Durchläufe einer Probe und liefert die Zahl ihrer Belege.
        var done=seen.GetValueOrDefault(probe)??[];  // ↳ Ohne Meldung ist die Menge leer.
        var claimed=Valley.Library.Cards.Values.Where(c=>c.Evidence.StartsWith(probe+" · ",StringComparison.Ordinal)).Select(c=>c.Id).ToArray();  // ↳ Karten mit dem Nachweis dieser Probe.
        var missing=claimed.Where(id=>!done.Contains(id)).ToArray();  // ↳ Nachweise ohne Durchlauf.
        var open=done.Where(id=>!Valley.Library.Cards[id].Status.Contains(BloomContent.Stages[7])).ToArray();  // ↳ Durchläufe ohne Nachweis.
        if(missing.Length>0)throw new InvalidOperationException($"Testnachweis ohne Durchlauf in {probe}: {string.Join(", ",missing.Take(6))}");  // ↳ Nennt die ersten fehlenden Karten.
        if(open.Length>0)throw new InvalidOperationException($"Durchlauf ohne Testnachweis in {probe}: {string.Join(", ",open.Take(6))}");  // ↳ Nennt die ersten unbelegten Karten.
        return claimed.Length;  // ↳ Zahl der Karten, die diese Probe belegt.
    }  // ↳ Ende von Settle
}  // ↳ Ende von Proven
