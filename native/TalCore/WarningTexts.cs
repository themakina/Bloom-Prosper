namespace Tal;  // ↳ Ordnet die Einleitungen der Warnungen dem Tal zu

// BP-137.02 · Wechselnde Einleitungen der Warnungen. Fünf Warnungen der Hofpost kamen bisher bei jedem Anlass mit
// demselben Satz: Regen über dem Gewächshaus, Schnee auf dem Hof, „Trockene Tage“, „Nasse Tage“ und Lieferwagen bei
// Schnee. Jetzt wechselt ihre Einleitung von Tag zu Tag aus Warnungen.psv. Kopf und Handlungsanweisung bleiben wörtlich
// wie bisher, ebenso Anlass, Art, Ort und Weg der Meldung. Die Folge der Einleitungen ist je Weltzahl und Warnung fest
// gemischt, Tag n nimmt die Stelle n. So wiederholt sich eine Einleitung frühestens nach so vielen Tagen, wie die Warnung
// Sätze hat, und an einem Tag bleibt der Text gleich, damit die Hofpost gleiche Meldungen weiter zusammenfasst. Die Wahl
// verbraucht keinen Zufallszug, bucht nichts und braucht kein Feld im Spielstand.

// Rahmen einer Warnung: Art in der Tabelle, fester Kopf vor der Einleitung und feste Handlungsanweisung dahinter.
public sealed record WarningFrame(string Kind,string Head,string Call);  // ↳ Unveränderlicher Rahmen einer Warnung
// Eine Einleitung aus Warnungen.psv: Art der Warnung und ganzer Satz mit Punkt.
public sealed record WarningRow(string Kind,string Text);  // ↳ Unveränderliche Zeile der Tabelle

public static class WarningBook  // ↳ Liest und prüft die Einleitungen der Warnungen
{  // ↳ Beginn von WarningBook
    public const int Fewest=10,Shortest=15,Longest=60;  // ↳ Mindestzahl der Sätze je Warnung und Länge einer Einleitung in Zeichen
    // Die fünf Warnungen in fester Reihenfolge, Kopf und Handlungsanweisung wörtlich wie vor BP-137.02. Die Stelle in
    // dieser Liste trennt die Mischungen, ein neuer Rahmen gehört deshalb ans Ende.
    public static readonly WarningFrame[] Frames=[  // ↳ Rahmen aller Warnungen mit wechselnder Einleitung
        new("glas","","Bodenfeuchte prüfen."),  // ↳ Regen erreicht ein Beet im Gewächshaus nicht (Hofpost „Am Hof prüfen“)
        new("schnee","","Prüfe Kälte und Standort deiner Kulturen."),  // ↳ Schnee auf dem Hof mit Kulturen (Hofpost „Am Hof prüfen“)
        new("trocken","Trockene Tage · ","Prüfe Gießplan und Wasservorrat."),  // ↳ Erster Tag der ersten Trockenstufe (BP-103.07)
        new("nass","Nasse Tage · ","Prüfe, welche Beete auf Ton stehen."),  // ↳ Erster Tag der ersten Nässestufe (BP-103.09)
        new("lieferwagen","Schnee · ","Nachschub für den Fachmarkt frühestens morgen früh."),  // ↳ Schnee hält Lieferungen auf (BP-065.03)
    ];  // ↳ Ende der Rahmen
    public static readonly IReadOnlyList<WarningRow> All=Read();  // ↳ Wird einmal beim ersten Zugriff gelesen und geprüft

    // Rahmen einer Warnung. Eine unbekannte Art ist ein Fehler im Code, nicht in der Tabelle.
    public static WarningFrame Frame(string kind)=>Array.Find(Frames,f=>f.Kind==kind)??throw new ArgumentException("Warnung · unbekannte Art "+kind);  // ↳ Bricht bei falscher Art ab
    // Einleitungen einer Warnung in der Reihenfolge der Tabelle, als neue Liste für die Mischung.
    public static List<WarningRow> Leads(string kind)=>All.Where(r=>r.Kind==kind).ToList();  // ↳ Mindestens Fewest Sätze, siehe Read
    // Ganzer Text der Warnung mit dieser Einleitung, so wie die Hofpost ihn zeigt.
    public static string Compose(string kind,string lead){var f=Frame(kind);return f.Head+lead+" "+f.Call;}  // ↳ Kopf, Einleitung und Handlungsanweisung

    static IReadOnlyList<WarningRow> Read(){  // ↳ Liest Warnungen.psv aus der Programmdatei
        using var stream=typeof(WarningBook).Assembly.GetManifestResourceStream("Warnungen.psv")!;  // ↳ Die Tabelle ist als Ressource eingebettet
        using var file=new StreamReader(stream);  // ↳ Liest die Tabelle zeilenweise
        List<WarningRow> all=[];  // ↳ Gesammelte Einleitungen
        HashSet<string> texts=[];  // ↳ Jeder Satz höchstens einmal in der Tabelle
        static InvalidDataException Bad(string why,string line)=>new("Warnungen · "+why+" · "+line);  // ↳ Fehler mit Grund und Zeile
        while(file.ReadLine() is {} raw){  // ↳ Geht jede Zeile durch
            string line=raw.Trim();  // ↳ Entfernt Leerraum am Rand
            if(line.Length==0||line[0]=='#')continue;  // ↳ Überspringt Leerzeilen und Erläuterungen
            var a=line.Split('|');  // ↳ Zerlegt die Zeile in Art und Satz
            if(a.Length!=2||a.Any(string.IsNullOrWhiteSpace))throw Bad("Zeile unvollständig",line);  // ↳ Genau zwei gefüllte Felder
            if(!Frames.Any(f=>f.Kind==a[0]))throw Bad("unbekannte Art",line);  // ↳ Nur die fünf Warnungen
            string text=a[1];  // ↳ Satz ohne Art
            if(text.Length is <Shortest or >Longest||!char.IsUpper(text[0])||text[^1]!='.'||text[..^1].IndexOfAny(['.','!','?'])>=0||  // ↳ Genau ein Satz mit Punkt am Ende
                text.Contains("  ")||text.Contains('·')||text.Any(char.IsControl)||text.Any(char.IsDigit)||text.Contains('€'))  // ↳ Ohne Trenner, Zahl und Preis
                throw Bad("Satz zu lang, zu kurz oder unvollständig",line);  // ↳ Ein fehlerhafter Satz bricht den Start ab
            if(!texts.Add(text))throw Bad("Satz doppelt",line);  // ↳ Jeder Satz höchstens einmal
            all.Add(new(a[0],text));  // ↳ Legt die geprüfte Einleitung ab
        }  // ↳ Ende der Zeilen
        foreach(var f in Frames)if(all.Count(r=>r.Kind==f.Kind)<Fewest)throw new InvalidDataException($"Warnungen · {f.Kind} braucht mindestens {Fewest} Einleitungen");  // ↳ Sonst wiederholt sich die Warnung zu bald
        return all;  // ↳ Liefert alle Einleitungen
    }  // ↳ Ende von Read
}  // ↳ Ende von WarningBook

public sealed partial class Valley  // ↳ Ergänzt das Tal um die wechselnden Einleitungen der Warnungen
{  // ↳ Beginn von Valley
    const int WarningChannel=0x5741524E;  // ↳ Eigener Kanal „WARN“, damit keine andere Ziehung sich verschiebt

    // Feste Folge der Einleitungen einer Warnung für eine Weltzahl, jede Einleitung genau einmal und mit gleichem Gewicht.
    public static WarningRow[] WarningBag(uint seed,string kind){  // ↳ Liest nur, verbraucht keinen Zufallszug
        var rows=WarningBook.Leads(kind);  // ↳ Alle Einleitungen dieser Warnung
        int slot=Array.IndexOf(WarningBook.Frames,WarningBook.Frame(kind));  // ↳ Stelle der Warnung trennt ihre Mischung von den übrigen
        return Shuffle(rows,rows.Select(_=>1).ToList(),Mix(Mix(seed,WarningChannel),slot));  // ↳ Gemeinsame Mischung mit Dorfkalender und Nachrichten
    }  // ↳ Ende von WarningBag
    // Einleitung einer Warnung am heutigen Tag: Tag n nimmt die Stelle n der Folge, nach dem letzten Satz beginnt sie neu.
    public string WarningLead(string kind){  // ↳ Liest nur, bucht nichts
        var bag=WarningBag(S.Seed,kind);  // ↳ Folge dieses Hofs
        return bag[Math.Max(0,F.Day-1)%bag.Length].Text;  // ↳ Aufeinanderfolgende Tage nehmen verschiedene Sätze
    }  // ↳ Ende von WarningLead
    // Ganzer Text der Warnung am heutigen Tag für die Hofpost: fester Kopf, wechselnde Einleitung, feste Handlungsanweisung.
    public string WarningText(string kind)=>WarningBook.Compose(kind,WarningLead(kind));  // ↳ Derselbe Aufbau wie in der Clientprobe
}  // ↳ Ende von Valley
