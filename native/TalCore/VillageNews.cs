namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// BP-087.01 · Nachrichten aus dem Dorf im Talboten. Auf Höfen mit Dorfplatz füllt eine Nachricht aus dem Dorf die
// vierte Zeile des Talboten, wenn Wetterlage, Jahreszeit, Termin, Geburtstag und die Meldungen des Hofs sie nicht
// brauchen. Die Sätze stehen in Dorfnachrichten.psv und folgen Ort, Jahreszeit, Spieljahr und Wetter: Dorfplatz,
// Gasthof, Wiesencafé, Mühle und Wochenmarkt erzählen vom Tagesablauf im Dorf (BP-058.18) und ab dem zweiten und
// dritten Jahr von denselben Neuerungen wie die Anlässe der Anfragen (BP-065.30), Talbach, Talwald und Talhang von den
// Funden im Umland (BP-093). An etwa jedem zweiten Tag mit Regen, Nebel oder Schnee kommt eine Nachricht zum Wetter.
// Jede Jahreszeit mischt ihre Nachrichten fest aus Startwert, Jahr und Jahreszeit, die des laufenden Jahres kommen
// früher an die Reihe. Innerhalb einer Jahreszeit wiederholt sich keine Nachricht ohne Wetter. Die Nachricht füllt nur
// eine freie Zeile und verdrängt keine Meldung. Alles folgt aus dem Spielstand, verbraucht keinen Zufallszug und bucht
// nichts.

// Eine Nachricht aus Dorfnachrichten.psv. Weather ist * für jedes Wetter oder rain, mist, snow.
public sealed record VillageNewsRow(string Place,int[] Seasons,int From,string Weather,string Text)  // ↳ Ort, Jahreszeiten, erstes Jahr, Wetter und Satz
{  // ↳ Beginn von VillageNewsRow
    public string Line=>$"{Place} · {Text}";  // ↳ Zeile im Talboten mit dem Ort als Kopf wie bei den übrigen Meldungen
}  // ↳ Ende von VillageNewsRow

public static class NewsBook  // ↳ Liest und prüft die Nachrichten aus dem Dorf
{  // ↳ Beginn von NewsBook
    public const int Shortest=24,Longest=62,LastYear=3,Current=2,Fewest=28;  // ↳ Satzlänge, letztes Jahr mit neuen Sätzen, Gewicht des laufenden Jahres, kleinste Auswahl je Jahreszeit
    public static readonly string[] Places=["Dorfplatz","Gasthof","Wiesencafé","Mühle","Wochenmarkt","Talbach","Talwald","Talhang"];  // ↳ Orte in der Reihenfolge der Tabelle
    public static readonly string[] Weathers=["rain","mist","snow"];  // ↳ Wetter mit eigenen Nachrichten, Sonne und Wolken haben keine
    public static readonly IReadOnlyList<VillageNewsRow> All=Read();  // ↳ Wird einmal beim ersten Zugriff gelesen und geprüft

    // Nachrichten ohne Wetter für Jahreszeit und Jahr in der Reihenfolge der Tabelle.
    public static List<VillageNewsRow> General(int season,int year)=>All.Where(r=>r.Weather=="*"&&r.From<=year&&r.Seasons.Contains(season)).ToList();  // ↳ Frühere Jahre bleiben dabei
    // Nachrichten zu einem Wetter in einer Jahreszeit, unabhängig vom Jahr.
    public static List<VillageNewsRow> ForWeather(int season,string weather)=>All.Where(r=>r.Weather==weather&&r.Seasons.Contains(season)).ToList();  // ↳ Leer bei Sonne und Wolken

    static IReadOnlyList<VillageNewsRow> Read(){  // ↳ Liest Dorfnachrichten.psv aus der Programmdatei
        using var stream=typeof(NewsBook).Assembly.GetManifestResourceStream("Dorfnachrichten.psv")!;  // ↳ Die Tabelle ist als Ressource eingebettet
        using var file=new StreamReader(stream);  // ↳ Liest die Tabelle zeilenweise
        List<VillageNewsRow> all=[];  // ↳ Gesammelte Nachrichten
        HashSet<string> texts=[];  // ↳ Jeder Satz höchstens einmal in der Tabelle
        static InvalidDataException Bad(string why,string line)=>new("Dorfnachrichten · "+why+" · "+line);  // ↳ Fehler mit Grund und Zeile
        while(file.ReadLine() is {} raw){  // ↳ Geht jede Zeile durch
            string line=raw.Trim();  // ↳ Entfernt Leerraum am Rand
            if(line.Length==0||line[0]=='#')continue;  // ↳ Überspringt Leerzeilen und Erläuterungen
            var a=line.Split('|');  // ↳ Zerlegt die Zeile in ihre Felder
            if(a.Length!=5||a.Any(string.IsNullOrWhiteSpace))throw Bad("Zeile unvollständig",line);  // ↳ Genau fünf gefüllte Felder
            if(!Places.Contains(a[0]))throw Bad("unbekannter Ort",line);  // ↳ Nur die acht Orte des Dorfs und des Umlands
            int[] seasons=a[1]=="*"?[0,1,2,3]:a[1].Split(' ',StringSplitOptions.RemoveEmptyEntries).Select(s=>s switch{"0"=>0,"1"=>1,"2"=>2,"3"=>3,_=>throw Bad("Jahreszeit",line)}).ToArray();  // ↳ Jahreszeiten 0 bis 3 oder alle
            if(seasons.Length==0||seasons.Distinct().Count()!=seasons.Length)throw Bad("Jahreszeiten leer oder doppelt",line);  // ↳ Jede Jahreszeit höchstens einmal
            int from=a[2] switch{"1"=>1,"2"=>2,"3"=>3,_=>throw Bad("ab Jahr 1 bis "+LastYear,line)};  // ↳ Erstes Jahr der Nachricht
            string weather=a[3];  // ↳ * oder ein Wetter mit eigenen Nachrichten
            if(weather!="*"&&!Weathers.Contains(weather))throw Bad("unbekanntes Wetter",line);  // ↳ Nur Regen, Nebel und Schnee
            if(weather=="rain"&&seasons.Contains(3)||weather=="snow"&&seasons.Any(s=>s!=3))throw Bad("Wetter passt nicht zur Jahreszeit",line);  // ↳ Kein Regen im Winter, Schnee nur im Winter
            if(weather!="*"&&from!=1)throw Bad("Wetternachrichten gelten ab dem ersten Jahr",line);  // ↳ Wetter kennt kein Spieljahr
            string text=a[4];  // ↳ Satz hinter dem Ort
            if(text.Length is <Shortest or >Longest||!char.IsUpper(text[0])||text[^1]!='.'||text.Contains("  ")||text.Contains('·')||text.Any(char.IsControl)||text.Contains('€'))  // ↳ Ein ganzer Satz ohne Preis und ohne zweiten Kopf
                throw Bad("Satz zu lang, zu kurz oder unvollständig",line);  // ↳ Ein fehlerhafter Satz bricht den Start ab
            if(!texts.Add(text))throw Bad("Satz doppelt",line);  // ↳ Jeder Satz höchstens einmal
            all.Add(new(a[0],seasons,from,weather,text));  // ↳ Legt die geprüfte Nachricht ab
        }  // ↳ Ende der Zeilen
        for(int year=1;year<=LastYear;year++)for(int season=0;season<4;season++)  // ↳ Jede Jahreszeit jedes Jahres braucht genug Nachrichten
            if(all.Count(r=>r.Weather=="*"&&r.From<=year&&r.Seasons.Contains(season))<Fewest)throw new InvalidDataException($"Dorfnachrichten · zu wenige Nachrichten in Jahr {year}, Jahreszeit {season}");  // ↳ So wiederholt sich auch bei 28 Tagen keine
        return all;  // ↳ Liefert alle Nachrichten
    }  // ↳ Ende von Read
}  // ↳ Ende von NewsBook

public sealed partial class Valley  // ↳ Ergänzt das Tal um die Nachrichten aus dem Dorf
{  // ↳ Beginn von Valley
    const int NewsChannel=0x54414C42;  // ↳ Eigener Kanal „TALB“, damit keine andere Ziehung sich verschiebt
    (uint Seed,int Calendar,int Length,string Weather,string Line)? newsMemo;  // ↳ Zuletzt gewählte Nachricht, der Talbote fragt in jedem Bild

    // Fester Wurf je Hof, Jahr, Jahreszeit und Teil: 0 für die Folge ohne Wetter, 1 bis 3 für die Folgen zu Regen, Nebel
    // und Schnee, ab 16 je Tag der Jahreszeit.
    static uint NewsRoll(uint seed,int year,int season,int part)=>Mix(Mix(Mix(Mix(seed,NewsChannel),year),season),part);  // ↳ Unabhängig von allen anderen Ziehungen

    // Zieht alle Zeilen ohne Zurücklegen nach Gewicht. Nur ganze Zahlen, deshalb auf jedem Rechner dieselbe Folge.
    static VillageNewsRow[] Shuffle(List<VillageNewsRow> rows,List<int> weights,uint roll){  // ↳ Verändert nur die übergebenen Listen
        var bag=new VillageNewsRow[rows.Count];  // ↳ Die gemischte Folge
        for(int i=0;i<bag.Length;i++){  // ↳ Zieht jede Zeile genau einmal
            int at=(int)(Mix(roll,i)%(uint)weights.Sum());  // ↳ Stelle in der Gewichtsfolge der übrigen Zeilen
            int j=0;  // ↳ Index der gezogenen Zeile
            while(at>=weights[j]){at-=weights[j];j++;}  // ↳ Die Stelle liegt im Gewicht der Zeile j
            bag[i]=rows[j];rows.RemoveAt(j);weights.RemoveAt(j);  // ↳ Ohne Zurücklegen
        }  // ↳ Ende der Ziehung
        return bag;  // ↳ Jede Zeile genau einmal
    }  // ↳ Ende von Shuffle

    // Feste Folge der Nachrichten ohne Wetter für Jahr und Jahreszeit. Die Sätze des laufenden Jahres zählen doppelt und
    // kommen deshalb meist früher, ab dem vierten Jahr die des dritten. Jedes Jahr mischt neu.
    public static VillageNewsRow[] NewsBag(uint seed,int year,int season){  // ↳ Liest nur, verbraucht keinen Zufallszug
        var rows=NewsBook.General(season,year);  // ↳ Alle Nachrichten der Jahreszeit bis zu diesem Jahr
        int story=Math.Clamp(year,1,NewsBook.LastYear);  // ↳ Jahr, dessen Sätze früher kommen
        return Shuffle(rows,rows.Select(r=>r.From==story?NewsBook.Current:1).ToList(),NewsRoll(seed,year,season,0));  // ↳ Mindestens 28 Zeilen, siehe NewsBook.Read
    }  // ↳ Ende von NewsBag

    // Nachricht eines Tages: Tag date der Jahreszeit nimmt die Zeile date der gemischten Folge. Mit Regen, Nebel oder
    // Schnee kommt an etwa jedem zweiten Tag eine Nachricht zum Wetter, ebenfalls aus einer festen Folge je Jahreszeit.
    public static VillageNewsRow? NewsOf(uint seed,int year,int season,int date,string weather){  // ↳ Null nur ohne passende Zeile
        int kind=Array.IndexOf(NewsBook.Weathers,weather);  // ↳ -1 bei Sonne und Wolken
        if(kind>=0&&NewsRoll(seed,year,season,16+date)%2==0){  // ↳ Etwa jeder zweite Tag mit diesem Wetter, fest je Tag
            var wet=NewsBook.ForWeather(season,weather);  // ↳ Nachrichten zu diesem Wetter in der Jahreszeit
            var order=Shuffle(wet,wet.Select(_=>1).ToList(),NewsRoll(seed,year,season,1+kind));  // ↳ Feste Folge der Wetternachrichten, leert die Liste wet
            if(order.Length>0)return order[(date-1)%order.Length];  // ↳ Aufeinanderfolgende Tage nehmen verschiedene Zeilen
        }  // ↳ Ende des Wettertags
        var bag=NewsBag(seed,year,season);  // ↳ Nachrichten ohne Wetter
        return bag.Length==0?null:bag[(date-1)%bag.Length];  // ↳ Keine Wiederholung, solange die Jahreszeit kürzer als die Folge ist
    }  // ↳ Ende von NewsOf

    // Heutige Nachricht aus dem Dorf als Zeile des Talboten, leer auf Höfen ohne Dorfplatz.
    public string VillageNews(){  // ↳ Liest nur, bucht nichts
        if(!VillageLife)return "";  // ↳ Ältere Anlagen ohne Dorfleben bekommen keine Nachrichten
        int length=Math.Max(1,F.Options.Length);  // ↳ Tage je Jahreszeit
        if(newsMemo is {} memo&&memo.Seed==S.Seed&&memo.Calendar==F.Calendar&&memo.Length==length&&memo.Weather==F.Weather)return memo.Line;  // ↳ Schon gewählt
        string line=NewsOf(S.Seed,F.Year,F.Season,F.Date,F.Weather)?.Line??"";  // ↳ Jahr, Jahreszeit und Tag aus dem Kalender
        newsMemo=(S.Seed,F.Calendar,length,F.Weather,line);  // ↳ Merkt die Wahl bis zum nächsten Tag oder Wetterwechsel
        return line;  // ↳ Zeile mit Ort und Satz
    }  // ↳ Ende von VillageNews

    // Zusätzliche Zeile unter Wetterlage, Jahreszeit und Dorfleben. taken zählt diese Zeilen. Die Nachricht aus dem Dorf
    // füllt nur eine sonst leere vierte Zeile und verdrängt keine Meldung des Kerns.
    internal string LocalNews(int taken){  // ↳ Leer, wenn kein Platz bleibt
        if(!VillageLife)return "";  // ↳ Ohne Dorfplatz bleibt alles wie bisher
        int core=F.World.News.Count==0?2:Math.Min(4,F.World.News.Count);  // ↳ Zeilen des Kerns: Preis, Küche, Ernte und Wetter oder der erste Morgen
        return taken+core<4?VillageNews():"";  // ↳ Nur eine freie Zeile, keine Meldung weicht
    }  // ↳ Ende von LocalNews
}  // ↳ Ende von Valley
