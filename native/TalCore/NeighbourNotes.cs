using System.Text;  // ↳ Setzt die Angaben in den Satz ein
namespace Tal;  // ↳ Ordnet die Meldungen der Nachbarhöfe dem Tal zu

// BP-086.05 · Wechselnde Wortlaute der Meldungen der Nachbarhöfe. Angebot für morgen, Lager und Lieferung kamen bisher bei
// jeder Partie mit demselben Satz, ebenso der Zusatz zum Hoftor: je Hof im ersten Jahr rund 64 Meldungen mit je einem
// Wortlaut. Jetzt nimmt der Kern den Satz einer Satzart aus Nachbarmeldungen.psv. Anlass, Art, Lesestand und Weg der
// Meldung bleiben wie bisher, und jeder Satz nennt dieselben Angaben: Betrieb, Menge und Ware, Ort, Preisgrenze oder beide
// Stückpreise. Jeder Betrieb hat je Satzart eine feste Folge aus Weltzahl, Satzart und Betrieb, seine Partie k nimmt die
// Stelle k. So wiederholt ein Betrieb einen Satz frühestens nach so vielen Partien, wie die Satzart Sätze hat, und Angebot,
// Lager und Lieferung derselben Partie tragen bei jedem Aufruf denselben Text. Die Wahl verbraucht keinen Zufallszug,
// bucht nichts und braucht kein Feld im Spielstand.

// Eine Zeile aus Nachbarmeldungen.psv: Satzart und Satz mit Platzhaltern in geschweiften Klammern.
public sealed record NeighbourNoteRow(string Kind,string Text);  // ↳ Unveränderliche Zeile der Tabelle
// Satzart: Platzhalter, die jeder Satz genau einmal nennt, Mindestzahl der Sätze, Wörter, die jeder Satz enthält, und
// Wörter oder Wendungen, von denen jeder Satz mindestens eine enthält. Groß- und Kleinschreibung zählt dabei nicht.
public sealed record NeighbourNoteKind(string Kind,string[] Fields,int Fewest,string[] Must,string[] Any);  // ↳ Regeln einer Satzart

public static class NeighbourNoteBook  // ↳ Liest und prüft die Sätze der Nachbarhöfe
{  // ↳ Beginn von NeighbourNoteBook
    public const int Longest=110;  // ↳ Längster Satz mit Platzhaltern in Zeichen
    // Die Satzarten in fester Reihenfolge. Die Stelle in dieser Liste trennt die Mischungen, eine neue Art gehört ans Ende.
    public static readonly NeighbourNoteKind[] Kinds=[  // ↳ Alle Satzarten mit wechselndem Wortlaut
        new("angebot",["hof","partie","ort"],12,["morgen"],[]),  // ↳ Vorabend einer Partie mit eigener Preisgrenze
        new("zusage",["hof","partie"],6,["morgen","Regionalmarkt"],[]),  // ↳ Vorabend einer festen Lieferung ohne Preisgrenze
        new("lager",["hof","partie","gebot"],10,[],[]),  // ↳ Frische Partie ohne ausreichendes Gebot
        new("lagertag",["hof","partie","gebot"],6,[],["weiter","noch","erneut","wieder","auch heute"]),  // ↳ Dieselbe Partie an einem weiteren Morgen ohne Gebot
        new("lieferung",["hof","partie","güte","vorher","nachher"],12,["Regionalmarkt"],  // ↳ Abnahme mit geändertem Stückpreis
            ["von {vorher} auf {nachher}","{nachher} statt {vorher}","jetzt {nachher}, vorher {vorher}","{vorher}, jetzt {nachher}"]),  // ↳ Feste Wendungen, so stehen alter und neuer Preis nie vertauscht
        new("gleich",["hof","partie","güte","preis"],6,["Regionalmarkt","unverändert"],[]),  // ↳ Abnahme mit gleichem Stückpreis
        new("hoftor",["stück"],6,["Hoftor"],[]),  // ↳ Zusatz, wenn vorher mehrere Stück am Hoftor verkauft wurden
        new("hoftor1",[],6,["Hoftor","ein Stück"],[]),  // ↳ Zusatz, wenn vorher genau ein Stück am Hoftor verkauft wurde
    ];  // ↳ Ende der Satzarten
    public static readonly IReadOnlyList<NeighbourNoteRow> All=Read();  // ↳ Wird einmal beim ersten Zugriff gelesen und geprüft

    // Regeln einer Satzart. Eine unbekannte Art ist ein Fehler im Code, nicht in der Tabelle.
    public static NeighbourNoteKind Kind(string kind)=>Array.Find(Kinds,k=>k.Kind==kind)??throw new ArgumentException("Nachbarmeldungen · unbekannte Art "+kind);  // ↳ Bricht bei falscher Art ab
    // Sätze einer Satzart in der Reihenfolge der Tabelle, als neue Liste für die Mischung. Der erste ist der bisherige Wortlaut.
    public static List<NeighbourNoteRow> Rows(string kind){Kind(kind);return All.Where(r=>r.Kind==kind).ToList();}  // ↳ Mindestens Fewest Sätze, siehe Read
    // Satz mit eingesetzten Angaben. Jeder Platzhalter des Satzes braucht einen Wert, weitere Werte bleiben unbenutzt.
    public static string Compose(string text,IReadOnlyDictionary<string,string> values){  // ↳ Liefert den Text, wie die Hofpost ihn zeigt
        var line=new StringBuilder(text);  // ↳ Satz mit Platzhaltern
        foreach(var (key,value) in values)line.Replace("{"+key+"}",value);  // ↳ Setzt jede Angabe an ihrer Stelle ein
        string done=line.ToString();  // ↳ Fertiger Satz
        if(done.Contains('{'))throw new ArgumentException("Nachbarmeldungen · Angabe fehlt · "+text);  // ↳ Kein Platzhalter erreicht die Hofpost
        return done;  // ↳ Liefert den fertigen Satz
    }  // ↳ Ende von Compose

    // Platzhalter eines Satzes in der Reihenfolge des Auftretens, null bei leerer, verschachtelter oder offener Klammer.
    static List<string>? Fields(string text){  // ↳ Liest nur
        List<string> names=[];int at=0;  // ↳ Gefundene Namen und Leseposition
        while(at<text.Length){  // ↳ Geht den Satz von links nach rechts durch
            int open=text.IndexOf('{',at),close=text.IndexOf('}',at);  // ↳ Nächste öffnende und schließende Klammer
            if(open<0)return close<0?names:null;  // ↳ Eine schließende Klammer ohne öffnende ist ein Fehler
            if(close<open)return null;  // ↳ Schließende Klammer vor der öffnenden
            string name=text[(open+1)..close];  // ↳ Name zwischen den Klammern
            if(name.Length==0||name.Contains('{'))return null;  // ↳ Leer oder verschachtelt
            names.Add(name);at=close+1;  // ↳ Weiter hinter der Klammer
        }  // ↳ Ende des Satzes
        return names;  // ↳ Alle Namen
    }  // ↳ Ende von Fields

    static IReadOnlyList<NeighbourNoteRow> Read(){  // ↳ Liest Nachbarmeldungen.psv aus der Programmdatei
        using var stream=typeof(NeighbourNoteBook).Assembly.GetManifestResourceStream("Nachbarmeldungen.psv")!;  // ↳ Die Tabelle ist als Ressource eingebettet
        using var file=new StreamReader(stream);  // ↳ Liest die Tabelle zeilenweise
        return Parse(file);  // ↳ Dieselben Regeln wie für die Gegenproben der Kernprobe
    }  // ↳ Ende von Read
    // Prüft eine Tabelle Zeile für Zeile und bricht beim ersten Fehler mit Grund und Zeile ab.
    internal static IReadOnlyList<NeighbourNoteRow> Parse(TextReader file){  // ↳ Auch für Gegenproben mit fehlerhaften Zeilen
        List<NeighbourNoteRow> all=[];  // ↳ Gesammelte Sätze
        HashSet<string> texts=[];  // ↳ Jeder Satz höchstens einmal in der Tabelle
        static InvalidDataException Bad(string why,string line)=>new("Nachbarmeldungen · "+why+" · "+line);  // ↳ Fehler mit Grund und Zeile
        while(file.ReadLine() is {} raw){  // ↳ Geht jede Zeile durch
            string line=raw.Trim();  // ↳ Entfernt Leerraum am Rand
            if(line.Length==0||line[0]=='#')continue;  // ↳ Überspringt Leerzeilen und Erläuterungen
            var a=line.Split('|');  // ↳ Zerlegt die Zeile in Art und Satz
            if(a.Length!=2||a.Any(string.IsNullOrWhiteSpace))throw Bad("Zeile unvollständig",line);  // ↳ Genau zwei gefüllte Felder
            var kind=Array.Find(Kinds,k=>k.Kind==a[0])??throw Bad("unbekannte Art",line);  // ↳ Nur die Satzarten aus Kinds
            string text=a[1];  // ↳ Satz ohne Art
            if(text.Length>Longest||text[^1]!='.'||text.Count(c=>c=='.') is <1 or >2||text.IndexOfAny(['!','?','·','€'])>=0||  // ↳ Ein oder zwei Sätze mit Punkt am Ende, ohne Trenner und Preis
                text.Contains("  ")||text.Any(char.IsControl)||text.Any(char.IsDigit)||!(char.IsUpper(text[0])||text[0]=='{'))  // ↳ Zahlen nur aus den Platzhaltern, Anfang groß oder mit Platzhalter
                throw Bad("Satz zu lang oder unvollständig",line);  // ↳ Ein fehlerhafter Satz bricht den Start ab
            if(Fields(text) is not {} names||!names.Order(StringComparer.Ordinal).SequenceEqual(kind.Fields.Order(StringComparer.Ordinal)))  // ↳ Jeder Platzhalter der Art genau einmal, kein anderer
                throw Bad("Platzhalter passen nicht zur Art",line);  // ↳ Sonst fehlte eine Angabe oder bliebe offen
            int lot=text.IndexOf("{partie}",StringComparison.Ordinal);  // ↳ Stelle von Menge und Ware
            if(lot>=0&&text[lot+"{partie}".Length] is not (' ' or '.'))throw Bad("hinter {partie} fehlt Leerzeichen oder Punkt",line);  // ↳ So findet die Probe der Hofpost die Ware einer Meldung nach „ × “ (BP-137.01)
            if(kind.Must.Any(w=>!text.Contains(w,StringComparison.OrdinalIgnoreCase))||  // ↳ Jedes Pflichtwort der Art
                kind.Any.Length>0&&!kind.Any.Any(w=>text.Contains(w,StringComparison.OrdinalIgnoreCase)))  // ↳ Mindestens eines der Wahlwörter
                throw Bad("Pflichtwort fehlt",line);  // ↳ Etwa morgen beim Angebot oder unverändert beim gleichen Preis
            if(!texts.Add(text))throw Bad("Satz doppelt",line);  // ↳ Jeder Satz höchstens einmal
            all.Add(new(kind.Kind,text));  // ↳ Legt den geprüften Satz ab
        }  // ↳ Ende der Zeilen
        foreach(var k in Kinds)if(all.Count(r=>r.Kind==k.Kind)<k.Fewest)throw new InvalidDataException($"Nachbarmeldungen · {k.Kind} braucht mindestens {k.Fewest} Sätze");  // ↳ Sonst wiederholt sich die Meldung zu bald
        return all;  // ↳ Liefert alle Sätze
    }  // ↳ Ende von Parse
}  // ↳ Ende von NeighbourNoteBook

public sealed partial class Valley  // ↳ Ergänzt das Tal um die wechselnden Sätze der Nachbarhöfe
{  // ↳ Beginn von Valley
    const int NeighbourNoteChannel=0x4E414348;  // ↳ Eigener Kanal „NACH“, damit keine andere Ziehung sich verschiebt

    // Feste Folge der Sätze einer Satzart für Weltzahl und Betrieb, jeder Satz genau einmal und mit gleichem Gewicht.
    public static NeighbourNoteRow[] NeighbourNoteBag(uint seed,string kind,int farm){  // ↳ Liest nur, verbraucht keinen Zufallszug
        var rows=NeighbourNoteBook.Rows(kind);  // ↳ Alle Sätze dieser Art
        int slot=Array.IndexOf(NeighbourNoteBook.Kinds,NeighbourNoteBook.Kind(kind));  // ↳ Stelle der Art trennt ihre Mischung von den übrigen
        return Shuffle(rows,rows.Select(_=>1).ToList(),Mix(Mix(Mix(seed,NeighbourNoteChannel),slot),farm));  // ↳ Gemeinsame Mischung mit Talbote, Dorfkalender und Warnungen
    }  // ↳ Ende von NeighbourNoteBag
    // Satz einer Satzart für die Partie lot eines Betriebs: Partie k nimmt die Stelle k, nach dem letzten Satz beginnt die
    // Folge neu. lot zählt die Partien, die der Betrieb vorher geliefert hat.
    public static NeighbourNoteRow NeighbourNoteOf(uint seed,string kind,int farm,int lot){  // ↳ Liest nur, für Kern und Proben
        var bag=NeighbourNoteBag(seed,kind,farm);  // ↳ Folge dieses Betriebs
        return bag[Math.Max(0,lot)%bag.Length];  // ↳ Aufeinanderfolgende Partien nehmen verschiedene Sätze
    }  // ↳ Ende von NeighbourNoteOf
    // Ganzer Satz für die Hofpost mit dem Namen des Betriebs und den übrigen Angaben der Satzart.
    string NeighbourNote(NeighbourFarm farm,int lot,string kind,params (string Key,string Value)[] values){  // ↳ Bucht nichts
        var all=values.ToDictionary(v=>v.Key,v=>v.Value);all["hof"]=EstateName(farm.Id);  // ↳ Der Name steht in jedem Satz mit {hof}
        return NeighbourNoteBook.Compose(NeighbourNoteOf(S.Seed,kind,farm.Id,lot).Text,all);  // ↳ Satz des Tages mit eingesetzten Angaben
    }  // ↳ Ende von NeighbourNote
}  // ↳ Ende von Valley
