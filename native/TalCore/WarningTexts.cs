namespace Tal;  // ↳ Ordnet die Einleitungen der Warnungen dem Tal zu

// BP-137.02 · Wechselnde Einleitungen der Warnungen. Fünf Warnungen der Hofpost kamen bisher bei jedem Anlass mit
// demselben Satz: Regen über dem Gewächshaus, Schnee auf dem Hof, „Trockene Tage“, „Nasse Tage“ und Lieferwagen bei
// Schnee. Jetzt wechselt ihre Einleitung von Tag zu Tag aus Warnungen.psv. Kopf und Handlungsanweisung bleiben wörtlich
// wie bisher, ebenso Anlass, Art, Ort und Weg der Meldung. Die Folge der Einleitungen ist je Weltzahl und Warnung fest
// gemischt, Tag n nimmt die Stelle n. So wiederholt sich eine Einleitung frühestens nach so vielen Tagen, wie die Warnung
// Sätze hat, und an einem Tag bleibt der Text gleich, damit die Hofpost gleiche Meldungen weiter zusammenfasst. Die Wahl
// verbraucht keinen Zufallszug, bucht nichts und braucht kein Feld im Spielstand.
//
// BP-137.03 · Wechselnde Sätze der täglichen Hinweise. Dieselbe Tabelle trägt seit BP-137.03 auch die Sätze der sechs
// häufigsten Hinweise: erntereife Beete, Beete ohne Wasser, Ware am letzten Tag, verdorbene Ware, Schichtbeginn und
// Schichtende. Hinweise nennen eine Zahl oder einen Namen über Platzhalter in geschweiften Klammern, {n} für die Zahl,
// {name}, {bis} und {lohn} für die Schicht. Eine Zeile eines Hinweises mit Zahl trägt den Satz für mehrere Stück und
// daneben den Satz für genau eins, beide wechseln gemeinsam. Bei der Schicht hat jede Person ihre eigene Stelle in der
// Folge, so beginnen zwei Personen am selben Morgen mit verschiedenen Sätzen.

// Rahmen einer Warnung: Art in der Tabelle, fester Kopf vor der Einleitung und feste Handlungsanweisung dahinter. Ein
// Hinweis nennt dazu die Platzhalter, die jeder seiner Sätze genau einmal enthält, und ob seine Zeilen eine Einzahl tragen.
public sealed record WarningFrame(string Kind,string Head,string Call,string Marks="",bool Count=false)  // ↳ Unveränderlicher Rahmen einer Warnung oder eines Hinweises
{  // ↳ Beginn von WarningFrame
    public bool Hint=>Marks!="";  // ↳ Hinweise nennen eine Zahl oder einen Namen, die Warnungen aus BP-137.02 tragen keinen Platzhalter
}  // ↳ Ende von WarningFrame
// Eine Zeile aus Warnungen.psv: Art, ganzer Satz mit Punkt und bei Hinweisen mit Zahl der Satz für genau eins.
public sealed record WarningRow(string Kind,string Text,string One="");  // ↳ Unveränderliche Zeile der Tabelle, One bleibt ohne Zahl leer

public static class WarningBook  // ↳ Liest und prüft die Einleitungen der Warnungen
{  // ↳ Beginn von WarningBook
    public const int Fewest=10,Shortest=10,Longest=60;  // ↳ Mindestzahl der Sätze je Warnung und Länge eines Satzes in Zeichen, „{n} Stück.“ ist der kürzeste
    // Die fünf Warnungen in fester Reihenfolge, Kopf und Handlungsanweisung wörtlich wie vor BP-137.02. Die Stelle in
    // dieser Liste trennt die Mischungen, ein neuer Rahmen gehört deshalb ans Ende.
    public static readonly WarningFrame[] Frames=[  // ↳ Rahmen aller Warnungen mit wechselnder Einleitung
        new("glas","","Bodenfeuchte prüfen."),  // ↳ Regen erreicht ein Beet im Gewächshaus nicht (Hofpost „Am Hof prüfen“)
        new("schnee","","Prüfe Kälte und Standort deiner Kulturen."),  // ↳ Schnee auf dem Hof mit Kulturen (Hofpost „Am Hof prüfen“)
        new("trocken","Trockene Tage · ","Prüfe Gießplan und Wasservorrat."),  // ↳ Erster Tag der ersten Trockenstufe (BP-103.07)
        new("nass","Nasse Tage · ","Prüfe, welche Beete auf Ton stehen."),  // ↳ Erster Tag der ersten Nässestufe (BP-103.09)
        new("lieferwagen","Schnee · ","Nachschub für den Fachmarkt frühestens morgen früh."),  // ↳ Schnee hält Lieferungen auf (BP-065.03)
        // Die Hinweise aus BP-137.03. Ihr erster Satz ergibt den Wortlaut bis BP-137.03, nur der Schichtbeginn trennt den
        // gebuchten Lohn jetzt mit einem Punkt statt mit „ · “ ab.
        new("reif","","Prüfe den freien Lagerplatz.","n",true),  // ↳ Mehr Beete sind frei erntbar (Hofpost „Ernte“)
        new("durst","","Prüfe die Gießmenge.","n",true),  // ↳ Beete brauchen Wasser, am ersten Mal und an jedem Morgen
        new("frist","Heute verbrauchen oder verkaufen · ","","n",true),  // ↳ Ware hält nur noch bis zum Tageswechsel (Hofpost „Handel“)
        new("verdorben","","Prüfe Lagerung und Kühlung.","n",true),  // ↳ Ware ist seit der letzten Meldung verdorben
        new("schichtbeginn","","Lohn {lohn} gebucht.","name bis"),  // ↳ Eine Person beginnt die Schicht, der Lohn ist gebucht (BP-025.04)
        new("schichtende","","","name"),  // ↳ Eine Person hat die Schicht beendet
    ];  // ↳ Ende der Rahmen
    public static IEnumerable<WarningFrame> Warnings=>Frames.Where(f=>!f.Hint);  // ↳ Die fünf Warnungen aus BP-137.02
    public static IEnumerable<WarningFrame> Hints=>Frames.Where(f=>f.Hint);  // ↳ Die sechs Hinweise aus BP-137.03
    public static readonly IReadOnlyList<WarningRow> All=Read();  // ↳ Wird einmal beim ersten Zugriff gelesen und geprüft

    // Rahmen einer Warnung. Eine unbekannte Art ist ein Fehler im Code, nicht in der Tabelle.
    public static WarningFrame Frame(string kind)=>Array.Find(Frames,f=>f.Kind==kind)??throw new ArgumentException("Warnung · unbekannte Art "+kind);  // ↳ Bricht bei falscher Art ab
    // Einleitungen einer Warnung in der Reihenfolge der Tabelle, als neue Liste für die Mischung.
    public static List<WarningRow> Leads(string kind)=>All.Where(r=>r.Kind==kind).ToList();  // ↳ Mindestens Fewest Sätze, siehe Read
    // Ganzer Text der Warnung mit dieser Einleitung, so wie die Hofpost ihn zeigt. Ein Hinweis bekommt dazu die Werte
    // seiner Platzhalter, etwa ("n","3"). Bleibt ein Platzhalter ohne Wert, ist das ein Fehler im Code.
    public static string Compose(string kind,string lead,params (string Mark,string Value)[] fill){  // ↳ Kopf, Satz, Handlungsanweisung und Werte
        var f=Frame(kind);  // ↳ Rahmen der Art
        string text=f.Head+lead+(f.Call==""?"":" "+f.Call);  // ↳ Ohne Handlungsanweisung endet der Text mit dem Satz
        foreach(var (mark,value) in fill)text=text.Replace("{"+mark+"}",value,StringComparison.Ordinal);  // ↳ Setzt Zahl, Name, Uhrzeit und Lohn ein
        if(text.Contains('{')||text.Contains('}'))throw new ArgumentException("Warnung · Platzhalter ohne Wert · "+text);  // ↳ Kein halber Text in der Hofpost
        return text;  // ↳ Fertiger Text
    }  // ↳ Ende von Compose
    // Platzhalter eines Satzes in der Reihenfolge des Satzes, ohne die geschweiften Klammern.
    public static List<string> MarksOf(string text)=>[..System.Text.RegularExpressions.Regex.Matches(text,@"\{([a-z]+)\}").Select(m=>m.Groups[1].Value)];  // ↳ Nur Kleinbuchstaben gelten als Platzhalter

    static IReadOnlyList<WarningRow> Read(){  // ↳ Liest Warnungen.psv aus der Programmdatei
        using var stream=typeof(WarningBook).Assembly.GetManifestResourceStream("Warnungen.psv")!;  // ↳ Die Tabelle ist als Ressource eingebettet
        using var file=new StreamReader(stream);  // ↳ Liest die Tabelle zeilenweise
        List<WarningRow> all=[];  // ↳ Gesammelte Einleitungen
        HashSet<string> texts=[],ones=[];  // ↳ Jeder Satz höchstens einmal in der Tabelle, ebenso jeder Satz für genau eins
        static InvalidDataException Bad(string why,string line)=>new("Warnungen · "+why+" · "+line);  // ↳ Fehler mit Grund und Zeile
        // Ein Satz: Länge, Großbuchstabe oder Platzhalter am Anfang, genau ein Punkt am Ende, keine Zahl, kein Preis, kein Trenner.
        static bool Sentence(string text)=>text.Length is >=Shortest and <=Longest&&(char.IsUpper(text[0])||text[0]=='{')&&text[^1]=='.'&&  // ↳ Zahl und Name stehen nur als Platzhalter im Satz
            text[..^1].IndexOfAny(['.','!','?'])<0&&!text.Contains("  ")&&!text.Contains('·')&&!text.Any(char.IsControl)&&!text.Any(char.IsDigit)&&!text.Contains('€');  // ↳ Wie bisher für die Einleitungen
        // Platzhalter: nur die des Rahmens, jeder höchstens einmal, die geforderten genau einmal, keine einzelne Klammer.
        static bool Marked(string text,string[] marks,bool all){  // ↳ all verlangt jeden Platzhalter des Rahmens
            var found=MarksOf(text);  // ↳ Platzhalter des Satzes
            int braces=text.Count(c=>c is '{' or '}');  // ↳ Jeder Platzhalter hat genau zwei Klammern
            return braces==2*found.Count&&found.Distinct().Count()==found.Count&&found.All(marks.Contains)&&(!all||marks.All(found.Contains));  // ↳ Sonst bliebe ein Platzhalter ohne Wert
        }  // ↳ Ende von Marked
        while(file.ReadLine() is {} raw){  // ↳ Geht jede Zeile durch
            string line=raw.Trim();  // ↳ Entfernt Leerraum am Rand
            if(line.Length==0||line[0]=='#')continue;  // ↳ Überspringt Leerzeilen und Erläuterungen
            var a=line.Split('|');  // ↳ Zerlegt die Zeile in Art, Satz und bei Zahlen den Satz für genau eins
            if(a.Length is <2 or >3||a.Any(string.IsNullOrWhiteSpace))throw Bad("Zeile unvollständig",line);  // ↳ Zwei oder drei gefüllte Felder
            if(Array.Find(Frames,f=>f.Kind==a[0]) is not {} frame)throw Bad("unbekannte Art",line);  // ↳ Nur die Warnungen und Hinweise der Rahmen
            if(a.Length!=(frame.Count?3:2))throw Bad(frame.Count?"Satz für genau eins fehlt":"Satz für genau eins nur bei Zahlen",line);  // ↳ Einzahl genau bei den Hinweisen mit Zahl
            string text=a[1],one=frame.Count?a[2]:"";  // ↳ Satz ohne Art und Satz für genau eins
            string[] marks=frame.Marks.Split(' ',StringSplitOptions.RemoveEmptyEntries);  // ↳ Platzhalter des Rahmens
            if(!Sentence(text)||frame.Count&&!Sentence(one))throw Bad("Satz zu lang, zu kurz oder unvollständig",line);  // ↳ Ein fehlerhafter Satz bricht den Start ab
            if(!Marked(text,marks,true)||frame.Count&&!Marked(one,marks,false))throw Bad("Platzhalter fehlen oder sind unbekannt",line);  // ↳ Die Zahl darf im Satz für genau eins fehlen, „Ein Beet“
            if(!texts.Add(text)||frame.Count&&!ones.Add(one))throw Bad("Satz doppelt",line);  // ↳ Jeder Satz höchstens einmal
            all.Add(new(a[0],text,one));  // ↳ Legt die geprüfte Zeile ab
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
    // Zeile einer Warnung oder eines Hinweises am heutigen Tag: Tag n nimmt die Stelle n der Folge, nach dem letzten Satz
    // beginnt sie neu. offset verschiebt die Stelle, damit zwei Personen am selben Tag verschiedene Sätze bekommen.
    public WarningRow WarningRowToday(string kind,int offset=0){  // ↳ Liest nur, bucht nichts
        var bag=WarningBag(S.Seed,kind);  // ↳ Folge dieses Hofs
        return bag[(Math.Max(0,F.Day-1)+Math.Max(0,offset))%bag.Length];  // ↳ Aufeinanderfolgende Tage nehmen verschiedene Sätze
    }  // ↳ Ende von WarningRowToday
    // Einleitung einer Warnung am heutigen Tag.
    public string WarningLead(string kind)=>WarningRowToday(kind).Text;  // ↳ Dieselbe Stelle wie vor BP-137.03
    // Ganzer Text der Warnung am heutigen Tag für die Hofpost: fester Kopf, wechselnde Einleitung, feste Handlungsanweisung.
    public string WarningText(string kind)=>WarningBook.Compose(kind,WarningLead(kind));  // ↳ Derselbe Aufbau wie in der Clientprobe
    // Hinweis mit Zahl am heutigen Tag (BP-137.03): bei genau eins der Satz für eins, sonst der Satz mit der Zahl.
    public string CountText(string kind,int n){  // ↳ Liest nur, bucht nichts
        var row=WarningRowToday(kind);  // ↳ Zeile des Tages, beide Sätze wechseln gemeinsam
        return WarningBook.Compose(kind,n==1?row.One:row.Text,("n",n.ToString(System.Globalization.CultureInfo.InvariantCulture)));  // ↳ Zahl ohne Tausenderpunkt wie bisher
    }  // ↳ Ende von CountText
    // Schichtbeginn oder Schichtende einer Person am heutigen Tag (BP-137.03). Die Stelle der Person in Personal.psv
    // verschiebt die Folge, more trägt Uhrzeit und Lohn des Schichtbeginns.
    public string ShiftText(string kind,Worker w,params (string Mark,string Value)[] more){  // ↳ Liest nur, bucht nichts
        var row=WarningRowToday(kind,applicantIndex.GetValueOrDefault(w.Key));  // ↳ Jede Person hat ihre eigene Stelle
        return WarningBook.Compose(kind,row.Text,[("name",w.Name),..more]);  // ↳ Name zuerst, dann die übrigen Werte
    }  // ↳ Ende von ShiftText
}  // ↳ Ende von Valley
