namespace Tal;  // ↳ Ordnet Anlass und Festprogramm dem Tal zu

// BP-088.08 · Anlass und Festprogramm im Dorfkalender. Die Hofpost nennt am Vortag und am ersten Tag eines Markttags oder
// Wanderhändlers einen Anlass, der zu Jahreszeit und Spieljahr passt, statt immer desselben Satzes aus dem Katalog. Die
// Ankündigung der Dorfschau nennt hinter Schmuck und Grund des Jahreszeitenfests einen Programmpunkt, am Vorabend den
// einen und am Schautag den anderen der beiden Punkte seines Jahres. Bis zum sechsten Jahr hat jedes Fest in jedem Jahr
// sein eigenes Programm, danach mischt es alle Programmpunkte jedes Jahr neu. Die Sätze stehen in Dorfkalender.psv.
// Die Wahl folgt nur aus Weltzahl, Art, Jahr, Jahreszeit und erstem Tag des Termins, verbraucht keinen Zufallszug, bucht
// nichts und ändert weder Gäste noch Nachfrage. Die Spielleitung (BP-088.02) bekommt weiter den Anlass des Katalogs.

// Ein Satz aus Dorfkalender.psv: Art aus dem Katalog, Jahreszeiten, erstes Jahr und Satz mit Punkt.
public sealed record CalendarRow(string Kind,int[] Seasons,int From,string Text);  // ↳ Unveränderliche Zeile der Tabelle

public static class CalendarBook  // ↳ Liest und prüft Anlässe und Festprogramme
{  // ↳ Beginn von CalendarBook
    public const int Shortest=24,Longest=66,LastYear=6,Current=2,Programme=2;  // ↳ Satzlänge, letztes Jahr mit neuen Sätzen wie in der Talgeschichte, Gewicht des laufenden Jahres, Programmpunkte je Fest und Jahr
    public static readonly IReadOnlyList<CalendarRow> All=Read();  // ↳ Wird einmal beim ersten Zugriff gelesen und geprüft

    // Anlässe einer wählbaren Art für Jahreszeit und Jahr in der Reihenfolge der Tabelle, frühere Jahre bleiben dabei.
    public static List<CalendarRow> Causes(string kind,int season,int year)=>All.Where(r=>r.Kind==kind&&r.From<=year&&r.Seasons.Contains(season)).ToList();  // ↳ Ab dem sechsten Jahr alle Sätze der Jahreszeit
    // Programm eines Fests in einem Jahr: bis zum sechsten Jahr die Sätze dieses Jahres, danach alle Sätze des Fests.
    public static List<CalendarRow> Programmes(string kind,int year)=>All.Where(r=>r.Kind==kind&&(year>LastYear||r.From==year)).ToList();  // ↳ Zwei Punkte je Jahr, ab dem siebten zwölf zur Auswahl

    static IReadOnlyList<CalendarRow> Read(){  // ↳ Liest Dorfkalender.psv aus der Programmdatei
        using var stream=typeof(CalendarBook).Assembly.GetManifestResourceStream("Dorfkalender.psv")!;  // ↳ Die Tabelle ist als Ressource eingebettet
        using var file=new StreamReader(stream);  // ↳ Liest die Tabelle zeilenweise
        List<CalendarRow> all=[];  // ↳ Gesammelte Sätze
        HashSet<string> texts=[];  // ↳ Jeder Satz höchstens einmal in der Tabelle
        static InvalidDataException Bad(string why,string line)=>new("Dorfkalender · "+why+" · "+line);  // ↳ Fehler mit Grund und Zeile
        while(file.ReadLine() is {} raw){  // ↳ Geht jede Zeile durch
            string line=raw.Trim();  // ↳ Entfernt Leerraum am Rand
            if(line.Length==0||line[0]=='#')continue;  // ↳ Überspringt Leerzeilen und Erläuterungen
            var a=line.Split('|');  // ↳ Zerlegt die Zeile in ihre Felder
            if(a.Length!=4||a.Any(string.IsNullOrWhiteSpace))throw Bad("Zeile unvollständig",line);  // ↳ Genau vier gefüllte Felder
            if(Valley.EventSpec(a[0]) is not {} spec)throw Bad("unbekannte Art",line);  // ↳ Nur Arten aus dem Katalog des Dorfkalenders
            int[] seasons=a[1]=="*"?spec.Seasons:a[1].Split(' ',StringSplitOptions.RemoveEmptyEntries).Select(s=>s switch{"0"=>0,"1"=>1,"2"=>2,"3"=>3,_=>throw Bad("Jahreszeit",line)}).ToArray();  // ↳ Jahreszeiten 0 bis 3 oder alle der Art
            if(seasons.Length==0||seasons.Distinct().Count()!=seasons.Length||seasons.Any(s=>!spec.Seasons.Contains(s)))throw Bad("Jahreszeiten leer, doppelt oder ohne diese Art",line);  // ↳ Etwa kein Markttag im Winter
            int from=a[2] switch{"1"=>1,"2"=>2,"3"=>3,"4"=>4,"5"=>5,"6"=>6,_=>throw Bad("ab Jahr 1 bis "+LastYear,line)};  // ↳ Erstes Jahr des Satzes, ein siebtes bricht das Lesen ab
            string text=a[3];  // ↳ Satz ohne Art und Jahr
            if(text.Length is <Shortest or >Longest||!char.IsUpper(text[0])||text[^1]!='.'||text.Contains("  ")||text.Contains('·')||text.Any(char.IsControl)||text.Contains('€')||text.Any(char.IsDigit))  // ↳ Ein ganzer Satz ohne Preis, Zahl und Uhrzeit
                throw Bad("Satz zu lang, zu kurz oder unvollständig",line);  // ↳ Ein fehlerhafter Satz bricht den Start ab
            if(!texts.Add(text))throw Bad("Satz doppelt",line);  // ↳ Jeder Satz höchstens einmal
            all.Add(new(spec.Key,seasons,from,text));  // ↳ Legt den geprüften Satz ab
        }  // ↳ Ende der Zeilen
        foreach(var spec in Valley.EventCatalog)for(int year=1;year<=LastYear;year++){  // ↳ Jede Art braucht in jedem Jahr eigene Sätze
            if(spec.Fixed&&all.Count(r=>r.Kind==spec.Key&&r.From==year)!=Programme)throw new InvalidDataException($"Dorfkalender · {spec.Key} braucht im Jahr {year} genau {Programme} Programmpunkte");  // ↳ Einer für den Vorabend, einer für den Schautag
            if(!spec.Fixed)foreach(int season in spec.Seasons)  // ↳ Wählbare Arten je Jahreszeit
                if(!all.Any(r=>r.Kind==spec.Key&&r.From==year&&r.Seasons.Contains(season)))throw new InvalidDataException($"Dorfkalender · kein eigener Anlass für {spec.Key} im Jahr {year}, Jahreszeit {season}");  // ↳ Sonst klingt ein späteres Jahr wie das erste
        }  // ↳ Ende der Abdeckung
        return all;  // ↳ Liefert alle Sätze
    }  // ↳ Ende von Read
}  // ↳ Ende von CalendarBook

public sealed partial class Valley  // ↳ Ergänzt das Tal um Anlass und Festprogramm
{  // ↳ Beginn von Valley
    const int CalendarChannel=0x4B414C45;  // ↳ Eigener Kanal „KALE“, damit keine andere Ziehung sich verschiebt
    // Fester Wurf je Hof, Art, Jahr und Teil: die Jahreszeit 0 bis 3 für Anlässe, 4 für das Programm eines Fests.
    static uint CalendarRoll(uint seed,string kind,int year,int part)=>Mix(Mix(Mix(Mix(seed,CalendarChannel),Array.FindIndex(EventCatalog,s=>s.Key==kind)),year),part);  // ↳ Platz der Art im Katalog statt ihres Namens

    // Feste Folge der Anlässe einer wählbaren Art für Jahr und Jahreszeit. Die Sätze des laufenden Jahres zählen doppelt
    // und kommen deshalb meist früher, ab dem siebten Jahr die des sechsten. Jedes Jahr mischt neu.
    public static CalendarRow[] CauseBag(uint seed,string kind,int year,int season){  // ↳ Liest nur, verbraucht keinen Zufallszug
        var rows=CalendarBook.Causes(kind,season,year);  // ↳ Alle Anlässe der Jahreszeit bis zu diesem Jahr
        int story=Math.Clamp(year,1,CalendarBook.LastYear);  // ↳ Jahr, dessen Sätze früher kommen
        return Shuffle(rows,rows.Select(r=>r.From==story?CalendarBook.Current:1).ToList(),CalendarRoll(seed,kind,year,season));  // ↳ Gemeinsame Mischung mit den Nachrichten aus dem Dorf
    }  // ↳ Ende von CauseBag
    // Feste Folge der Programmpunkte eines Fests in einem Jahr, alle mit gleichem Gewicht.
    public static CalendarRow[] ProgrammeBag(uint seed,string kind,int year){  // ↳ Liest nur, verbraucht keinen Zufallszug
        var rows=CalendarBook.Programmes(kind,year);  // ↳ Bis zum sechsten Jahr zwei Punkte, danach zwölf
        return Shuffle(rows,rows.Select(_=>1).ToList(),CalendarRoll(seed,kind,year,4));  // ↳ Gleiches Gewicht, eigene Folge je Jahr
    }  // ↳ Ende von ProgrammeBag

    // Anlass eines Markttags oder Wanderhändlers für die Hofpost, ein ganzer Satz mit Punkt. Termin n seiner Art in der
    // Jahreszeit nimmt die Stelle n der gemischten Folge: Zwei Termine derselben Art liegen mindestens Gap Tage
    // auseinander, darum zählt der Abstand vom ersten Tag der Jahreszeit in Schritten von Gap. So wiederholt sich in einer
    // Jahreszeit kein Anlass, solange die Folge reicht. Ein verlegter Termin nennt den Anlass seines neuen Tages, die
    // Hofpost nennt ihn erst am neuen Vorabend.
    public string EventCause(ValleyEventDate e){  // ↳ Liest nur, bucht nichts
        if(e.Spec.Fixed)return e.Spec.Cause+".";  // ↳ Feste nennen ihr Programm in der Ankündigung der Dorfschau
        var bag=CauseBag(S.Seed,e.Key,Chronicle.YearOf(F,e.Start),ShowBook.Season(e.Start,SeasonLength));  // ↳ Jahr und Jahreszeit des ersten Tages wie bei der Dorfschau
        if(bag.Length==0)return e.Spec.Cause+".";  // ↳ Ohne Satz der Anlass aus dem Katalog
        int slot=(e.Start-1)%SeasonLength/Math.Max(1,e.Spec.Gap);  // ↳ Stelle des Termins in seiner Jahreszeit
        return bag[slot%bag.Length].Text;  // ↳ Satz mit Punkt
    }  // ↳ Ende von EventCause

    // Programmpunkt des Jahreszeitenfests am Schautag day für die Ankündigung der Dorfschau, mit führendem Leerzeichen:
    // am Vorabend der erste, am Schautag der zweite Punkt seines Jahres. "" ohne Fest oder ohne Dorfleben.
    public string FeastProgramme(int day){  // ↳ Liest nur, bucht nichts
        if(EventOn(day) is not {Spec.Fixed:true} fest)return "";  // ↳ Nur Jahreszeitenfeste
        var bag=ProgrammeBag(S.Seed,fest.Key,Chronicle.YearOf(F,day));  // ↳ Programm des Jahres, in dem das Fest liegt
        return bag.Length==0?"":" "+bag[(F.Day>=day?1:0)%bag.Length].Text;  // ↳ Vorabend und Schautag nennen verschiedene Punkte
    }  // ↳ Ende von FeastProgramme
}  // ↳ Ende von Valley
