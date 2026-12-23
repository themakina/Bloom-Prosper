namespace Tal;  // ↳ Ordnet die Anlässe der Marktmeldungen dem Tal zu

// BP-066.14 · Wechselnde Anlässe der Marktmeldungen. Die Börse im Tal (BP-066.11) nannte bisher jeden Anlass mit
// demselben Satz, etwa an rund fünfzig Tagen im Jahr „Schnäppchenjäger kaufen …“. Jetzt wählt sie den Satz aus
// Boersenanlaesse.psv. Jede Art hat je Hof eine feste Folge, die nach so vielen Tagen, wie die Art Sätze hat, neu
// gemischt wird. Der Zieltag der Meldung nimmt seine Stelle darin. So steht für denselben Zieltag immer derselbe Satz,
// auch wenn die Börse ihre Auswahl am Morgen noch einmal zusammenstellt, und regelmäßige Abstände zwischen zwei
// Meldungen derselben Art führen nicht immer zu denselben Sätzen. Art, Ware, Stärke, Dauer und Auswahl der Meldung
// bleiben wie bisher. Der Satz steht wie bisher als Anlass in der Meldung und damit im Spielstand. Die Wahl verbraucht
// keinen Zufallszug, bucht nichts und braucht kein neues Feld im Spielstand.

// Eine Zeile aus Boersenanlaesse.psv: Art des Anlasses und Satz mit den Platzhaltern {ware} und {hof}.
public sealed record MarketCauseRow(string Kind,string Text);  // ↳ Unveränderliche Zeile der Tabelle

public static class MarketCauseBook  // ↳ Liest und prüft die Anlässe der Marktmeldungen
{  // ↳ Beginn von MarketCauseBook
    public const int Fewest=8,Shortest=16,Longest=56;  // ↳ Mindestzahl der Sätze je Art und Länge eines Satzes mit Platzhaltern in Zeichen
    public const string Ware="{ware}",Estate="{hof}",Delivery="lieferung";  // ↳ Platzhalter und die einzige Art mit Namen eines Nachbarhofs
    // Alle Arten in fester Reihenfolge. Die Stelle trennt die Mischungen, eine neue Art gehört deshalb ans Ende. Die
    // Wünsche der Betriebe tragen die Schlüssel des Katalogs der Abnehmer.
    public static readonly string[] Kinds=["knapp","angebot","ernte",Delivery,"auftakt","saisonende","cafe","mill","inn","market","haushalte","stadt","erholung","gewinn"];  // ↳ Vierzehn Arten
    public static readonly IReadOnlyList<MarketCauseRow> All=Read();  // ↳ Wird einmal beim ersten Zugriff gelesen und geprüft

    // Sätze einer Art in der Reihenfolge der Tabelle, als neue Liste für die Mischung.
    public static List<MarketCauseRow> Rows(string kind)=>Kinds.Contains(kind)?All.Where(r=>r.Kind==kind).ToList():throw new ArgumentException("Börsenanlass · unbekannte Art "+kind);  // ↳ Eine unbekannte Art ist ein Fehler im Code, nicht in der Tabelle
    // Ganzer Anlass mit dem Namen der Ware und, bei einer Lieferung, dem Namen des Nachbarhofs.
    public static string Compose(string text,string ware,string estate="")=>text.Replace(Ware,ware).Replace(Estate,estate);  // ↳ Derselbe Aufbau in Kern und Clientprobe

    static IReadOnlyList<MarketCauseRow> Read(){  // ↳ Liest Boersenanlaesse.psv aus der Programmdatei
        using var stream=typeof(MarketCauseBook).Assembly.GetManifestResourceStream("Boersenanlaesse.psv")!;  // ↳ Die Tabelle ist als Ressource eingebettet
        using var file=new StreamReader(stream);  // ↳ Liest die Tabelle zeilenweise
        List<MarketCauseRow> all=[];  // ↳ Gesammelte Sätze
        HashSet<string> texts=[];  // ↳ Jeder Satz höchstens einmal in der Tabelle
        static InvalidDataException Bad(string why,string line)=>new("Börsenanlässe · "+why+" · "+line);  // ↳ Fehler mit Grund und Zeile
        static int Count(string text,string mark)=>(text.Length-text.Replace(mark,"").Length)/mark.Length;  // ↳ Wie oft ein Platzhalter vorkommt
        while(file.ReadLine() is {} raw){  // ↳ Geht jede Zeile durch
            string line=raw.Trim();  // ↳ Entfernt Leerraum am Rand
            if(line.Length==0||line[0]=='#')continue;  // ↳ Überspringt Leerzeilen und Erläuterungen
            var a=line.Split('|');  // ↳ Zerlegt die Zeile in Art und Satz
            if(a.Length!=2||a.Any(string.IsNullOrWhiteSpace))throw Bad("Zeile unvollständig",line);  // ↳ Genau zwei gefüllte Felder
            if(!Kinds.Contains(a[0]))throw Bad("unbekannte Art",line);  // ↳ Nur die vierzehn Arten
            string text=a[1];bool delivery=a[0]==Delivery;  // ↳ Satz ohne Art, nur Lieferungen nennen einen Nachbarhof
            string bare=Compose(text,"","");  // ↳ Satz ohne Platzhalter für die Zeichenregeln
            if(Count(text,Ware)!=1||Count(text,Estate)!=(delivery?1:0)||delivery&&!text.StartsWith(Estate,StringComparison.Ordinal)||bare.IndexOfAny(['{','}'])>=0)  // ↳ Genau eine Ware, der Nachbarhof vorn, sonst keine Klammern
                throw Bad("Platzhalter fehlen oder stehen falsch",line);  // ↳ Ein halber Anlass bricht den Start ab
            if(text.Length is <Shortest or >Longest||!(char.IsUpper(text[0])||text[0]=='{')||".,;:!?".Contains(text[^1])||text.Contains("  ")||  // ↳ Großer Anfang, kein Satzzeichen am Ende, die Hofpost setzt den Punkt
                text.Contains('·')||text.Any(char.IsControl)||text.Any(char.IsDigit)||text.Contains('€')||text.Contains('%'))  // ↳ Ohne Trenner, Zahl und Preis
                throw Bad("Satz zu lang, zu kurz oder mit Zeichen, die nicht passen",line);  // ↳ Ein fehlerhafter Satz bricht den Start ab
            if(new[]{" wird"," ist"," sind"," steht"," liegt"}.Any(verb=>text.Contains(Ware+verb,StringComparison.Ordinal))||  // ↳ Kein Verb direkt hinter der Ware, das sich nach Einzahl oder Mehrzahl richtet
                new[]{"erste ","Viel ","Viele "}.Any(word=>text.Contains(word+Ware,StringComparison.Ordinal)))throw Bad("Satz passt nicht zu jeder Ware",line);  // ↳ Kein Zahlwort davor, dieselbe Regel wie MarketTests.Neutral
            if(!texts.Add(text))throw Bad("Satz doppelt",line);  // ↳ Jeder Satz höchstens einmal
            all.Add(new(a[0],text));  // ↳ Legt den geprüften Satz ab
        }  // ↳ Ende der Zeilen
        foreach(var kind in Kinds)if(all.Count(r=>r.Kind==kind)<Fewest)throw new InvalidDataException($"Börsenanlässe · {kind} braucht mindestens {Fewest} Sätze");  // ↳ Sonst wiederholt sich der Anlass zu bald
        return all;  // ↳ Liefert alle Sätze
    }  // ↳ Ende von Read
}  // ↳ Ende von MarketCauseBook

public sealed partial class Valley  // ↳ Ergänzt die Börse um die wechselnden Anlässe
{  // ↳ Beginn von Valley
    const int MarketCauseChannel=0x424F4553;  // ↳ Eigener Kanal „BOES“, damit keine andere Ziehung sich verschiebt

    // Feste Folge der Sätze einer Art für eine Weltzahl und eine Runde: jede Runde umfasst so viele Tage, wie die Art Sätze
    // hat, und mischt neu. Jeder Satz kommt in einer Runde genau einmal vor, alle mit gleichem Gewicht.
    public static MarketCauseRow[] MarketCauseBag(uint seed,string kind,int round){  // ↳ Liest nur, verbraucht keinen Zufallszug
        var rows=MarketCauseBook.Rows(kind);  // ↳ Alle Sätze dieser Art
        int slot=Array.IndexOf(MarketCauseBook.Kinds,kind);  // ↳ Stelle der Art trennt ihre Mischung von den übrigen
        return Shuffle(rows,rows.Select(_=>1).ToList(),Mix(Mix(Mix(seed,MarketCauseChannel),slot),round));  // ↳ Gemeinsame Mischung mit Warnungen, Dorfkalender und Nachrichten
    }  // ↳ Ende von MarketCauseBag
    // Satz einer Art für den Zieltag einer Meldung: Tag n nimmt in Runde n/Zahl der Sätze die Stelle n modulo Zahl der Sätze.
    public static MarketCauseRow MarketCauseRowOn(uint seed,string kind,int target){  // ↳ Für Kernregel und Proben
        int count=MarketCauseBook.Rows(kind).Count,day=Math.Max(0,target-1);  // ↳ Länge einer Runde und Tag ab null
        return MarketCauseBag(seed,kind,day/count)[day%count];  // ↳ Aufeinanderfolgende Tage nehmen verschiedene Sätze
    }  // ↳ Ende von MarketCauseRowOn
    // Ganzer Anlass für den Zieltag mit Ware und Nachbarhof, so wie er in der Meldung steht.
    internal string MarketCause(string kind,int target,string ware,string estate="")=>MarketCauseBook.Compose(MarketCauseRowOn(S.Seed,kind,target).Text,ware,estate);  // ↳ Liest nur, bucht nichts
    // Art für den Wunsch eines Betriebs. Ein Betrieb ohne eigene Sätze klingt wie die Händler aus der Stadt, statt abzubrechen.
    static string WishKind(string? firm,int fans)=>firm!=null?(MarketCauseBook.Kinds.Contains(firm)?firm:"stadt"):fans>=2?"haushalte":"stadt";  // ↳ Betrieb, mehrere Haushalte oder die Stadt
    // Hofpost am Morgen, wenn eine Meldung beginnt: Anlass und heutiger Kurs der Ware. Der Anlass nennt die Ware, deshalb
    // steht sie hier nicht noch einmal. Bis zum 23.12. folgten „Kurs Ware …, letzte Nacht …“, das brauchte oft drei Zeilen.
    public static string MarketPost(string cause,int level)=>$"Börse · {cause}. Kurs {Percent(level)}.";  // ↳ Derselbe Text in Kern und Clientprobe
}  // ↳ Ende von Valley
