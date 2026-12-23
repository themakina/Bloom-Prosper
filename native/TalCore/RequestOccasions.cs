using Bloom;  // ↳ Importiert Bloom für Angebot und Katalog
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// BP-065.30 · Anlässe der Anfragen. Jede Anfrage eines Dorfbetriebs nennt einen Anlass, der zu Betrieb, Ware, Jahreszeit
// und Spieljahr passt, statt eines festen Satzes je Betrieb. Die Sätze stehen in Anfragen.psv. Die Wahl folgt fest aus
// Startwert und Nummer der Anfrage, verbraucht keinen Zufallszug, bucht nichts und ändert weder Ware, Menge, Preis noch
// Frist. Jahreszeit und Jahr gelten am Ausgabetag, deshalb bleibt der Anlass gleich, solange die Anfrage offen ist. Ein
// genauer Anlass für Ware oder Klasse kommt meist, die allgemeinen Anlässe des Betriebs sorgen für Abwechslung. Ab dem
// zweiten Jahr kommen neue Anlässe dazu: Café, Mühle, Gasthof und Markt erzählen von Ausflüglern, Mühlenladen, Saal und
// zweitem Stand, im dritten Jahr von Hochzeiten, Backtagen, Wanderern und Kunden aus den Nachbardörfern, im vierten von
// Backkurs, Lehrpfad, Kochabend und Abokisten, im fünften von alten Rezepten, Mahlsteinen und Sorten, im sechsten von
// Gästen und Kunden aus dem ganzen Tal, der Kiste zum Tauschen von Saatgut und der Käsesuppe, so weit wie die
// Talgeschichte. Bauten, die das Dorf erst als Dorfprojekt errichtet, wie die Terrasse am Café, setzen die Sätze nicht voraus.
// Dieselbe Tabellenform und Wahl nutzen die Echos der Lieferungen im Talboten (BP-087.03, Lieferechos.psv).

// Ein Anlass aus Anfragen.psv oder ein Echo aus Lieferechos.psv. Goods nennt Warenschlüssel, Classes Klassen der
// Dorfschau, beide leer heißt jede Ware.
public sealed record RequestOccasion(string Buyer,string[] Goods,string[] Classes,int[] Seasons,int From,string Text)  // ↳ Betrieb, Waren, Jahreszeiten, erstes Jahr und Satz
{  // ↳ Beginn von RequestOccasion
    // Wie genau die Zeile zur Ware passt: 2 für die genannte Ware, 1 für ihre Klasse, 0 für jede Ware, -1 gar nicht.
    public int Fit(string k)=>Goods.Contains(k)?2:ShowBook.ClassOf(k) is {} c&&Classes.Contains(c.Key)?1:  // ↳ Ware vor Klasse
        Goods.Length==0&&Classes.Length==0?0:-1;  // ↳ Eine Zeile ohne Waren gilt für jede Ware, sonst passt sie nicht
}  // ↳ Ende von RequestOccasion

// Satztabelle je Betrieb, Ware oder Klasse, Jahreszeit und Spieljahr aus einer eingebetteten Datei. Anfragen.psv
// (BP-065.30) und Lieferechos.psv (BP-087.03) haben denselben Aufbau und dieselbe Wahl. Die Zeilen werden beim ersten
// Zugriff gelesen und geprüft. Strict verlangt wie bei den Nachrichten im Talboten einen Punkt am Satzende und
// verbietet Ziffern und Eurobeträge.
public sealed class OccasionTable(string file,int shortest,int longest,bool strict=false)  // ↳ Datei, Satzlänge und strenge Satzregel
{  // ↳ Beginn von OccasionTable
    public const int LastYear=6,Precise=4,Current=2;  // ↳ Letztes Jahr mit neuen Sätzen, das sechste wie in der Talgeschichte, Gewicht genauer Zeilen und des laufenden Jahres
    readonly Lazy<IReadOnlyList<RequestOccasion>> rows=new(()=>Read(file,shortest,longest,strict));  // ↳ Einmal lesen, auch bei gleichzeitigem Zugriff
    public IReadOnlyList<RequestOccasion> All=>rows.Value;  // ↳ Geprüfte Zeilen in der Reihenfolge der Tabelle

    // Sätze, die für Betrieb, Ware, Jahreszeit und Jahr in Frage kommen, mit Gewicht und in der Reihenfolge der Tabelle.
    // Von den Zeilen mit Ware oder Klasse bleibt nur die genaueste Stufe, die Zeilen für jede Ware kommen immer dazu.
    public IReadOnlyList<(RequestOccasion Row,int Weight)> Candidates(string buyer,string k,int season,int year){  // ↳ Auswahl ohne Zufall
        var open=All.Where(r=>r.Buyer==buyer&&r.From<=year&&r.Seasons.Contains(season)&&r.Fit(k)>=0).ToList();  // ↳ Betrieb, Jahr, Jahreszeit und Ware passen
        int best=open.Count==0?0:open.Max(r=>r.Fit(k));  // ↳ Genaueste Stufe: Ware vor Klasse
        int story=Math.Clamp(year,1,LastYear);  // ↳ Jahr, dessen Sätze doppelt zählen, ab dem siebten das sechste
        return open.Where(r=>r.Fit(k)==0||r.Fit(k)==best)  // ↳ Genaue Zeilen der besten Stufe und alle allgemeinen
            .Select(r=>(r,(r.Fit(k)>0?Precise:1)*(r.From==story?Current:1))).ToList();  // ↳ Genaue Zeilen vierfach, das laufende Jahr doppelt
    }  // ↳ Ende von Candidates

    // Wählt einen Satz nach Gewicht. Der Wurf kommt von außen, damit dieselbe Anfrage oder Lieferung immer denselben
    // Satz zeigt.
    public string? Pick(string buyer,string k,int season,int year,uint roll){  // ↳ Liefert null ohne passende Zeile
        var list=Candidates(buyer,k,season,year);  // ↳ Passende Sätze mit Gewicht
        int total=list.Sum(c=>c.Weight);  // ↳ Summe der Gewichte
        if(total==0)return null;  // ↳ Kein Satz passt
        int at=(int)(roll%(uint)total);  // ↳ Stelle in der Gewichtsfolge
        foreach(var (row,weight) in list){  // ↳ Geht die Sätze der Reihe nach durch
            if(at<weight)return row.Text;  // ↳ Die Stelle liegt im Gewicht dieser Zeile
            at-=weight;  // ↳ Weiter zur nächsten Zeile
        }  // ↳ Ende der Sätze
        return null;  // ↳ Wird nie erreicht, weil die Stelle kleiner als die Summe ist
    }  // ↳ Ende von Pick

    static IReadOnlyList<RequestOccasion> Read(string file,int shortest,int longest,bool strict){  // ↳ Liest die Tabelle aus der Programmdatei
        using var stream=typeof(OccasionTable).Assembly.GetManifestResourceStream(file)!;  // ↳ Die Tabelle ist als Ressource eingebettet
        using var reader=new StreamReader(stream);  // ↳ Liest die Tabelle zeilenweise
        string label=Path.GetFileNameWithoutExtension(file);  // ↳ Name der Tabelle in Fehlermeldungen, etwa „Anfragen“
        List<RequestOccasion> all=[];  // ↳ Gesammelte Sätze
        HashSet<(string,string)> texts=[];  // ↳ Jeder Satz höchstens einmal je Betrieb
        InvalidDataException Bad(string why,string line)=>new(label+" · "+why+" · "+line);  // ↳ Fehler mit Tabelle, Grund und Zeile
        while(reader.ReadLine() is {} raw){  // ↳ Geht jede Zeile durch
            string line=raw.Trim();  // ↳ Entfernt Leerraum am Rand
            if(line.Length==0||line[0]=='#')continue;  // ↳ Überspringt Leerzeilen und Erläuterungen
            var a=line.Split('|');  // ↳ Zerlegt die Zeile in ihre Felder
            if(a.Length!=5||a.Any(string.IsNullOrWhiteSpace))throw Bad("Zeile unvollständig",line);  // ↳ Genau fünf gefüllte Felder
            if(!Valley.Content.Buyers.TryGetValue(a[0],out var buyer))throw Bad("unbekannter Betrieb",line);  // ↳ Nur Abnehmer aus dem Katalog
            var tokens=a[1].Split(' ',StringSplitOptions.RemoveEmptyEntries);  // ↳ Waren und Klassen der Zeile
            if(tokens.Distinct().Count()!=tokens.Length||tokens.Contains("*")&&tokens.Length>1)throw Bad("Waren doppelt oder * mit weiteren",line);  // ↳ * steht allein
            string[] goods=tokens.Where(Valley.Content.Goods.ContainsKey).ToArray(),classes=tokens.Where(t=>ShowBook.Class(t)!=null).ToArray();  // ↳ Waren und Klassen getrennt
            if(tokens[0]!="*"&&goods.Length+classes.Length!=tokens.Length)throw Bad("unbekannte Ware oder Klasse",line);  // ↳ Jeder Eintrag ist Ware oder Klasse
            if(!goods.All(buyer.Wants.Contains))throw Bad("Ware wird von diesem Betrieb nicht gefragt",line);  // ↳ Genannte Waren muss der Betrieb auch anfragen
            int[] seasons=a[2]=="*"?[0,1,2,3]:a[2].Split(' ',StringSplitOptions.RemoveEmptyEntries).Select(s=>s switch{"0"=>0,"1"=>1,"2"=>2,"3"=>3,_=>throw Bad("Jahreszeit",line)}).ToArray();  // ↳ Jahreszeiten 0 bis 3 oder alle
            if(seasons.Length==0||seasons.Distinct().Count()!=seasons.Length)throw Bad("Jahreszeiten leer oder doppelt",line);  // ↳ Jede Jahreszeit höchstens einmal
            int from=a[3] switch{"1"=>1,"2"=>2,"3"=>3,"4"=>4,"5"=>5,"6"=>6,_=>throw Bad("ab Jahr 1 bis "+LastYear,line)};  // ↳ Erstes Jahr des Satzes, das vierte bis sechste wie in der Talgeschichte, ein siebtes bricht das Lesen ab
            string text=a[4];  // ↳ Satz unter der Anfrage oder hinter dem Ort im Talboten
            if(text.Length<shortest||text.Length>longest||!char.IsUpper(text[0])||text[^1] is not ('.' or '!')||text.Contains("  ")||text.Contains('·')||text.Any(char.IsControl))  // ↳ Ein ganzer Satz in einer Zeile
                throw Bad("Satz zu lang, zu kurz oder unvollständig",line);  // ↳ Ein fehlerhafter Satz bricht den Start ab
            if(strict&&(text[^1]!='.'||text.Any(char.IsDigit)||text.Contains('€')))throw Bad("Satz mit Ausruf, Ziffer oder Eurobetrag",line);  // ↳ Wie die Nachrichten im Talboten
            if(!texts.Add((a[0],text)))throw Bad("Satz doppelt",line);  // ↳ Jeder Satz höchstens einmal je Betrieb
            all.Add(new(a[0],goods,classes,seasons,from,text));  // ↳ Legt den geprüften Satz ab
        }  // ↳ Ende der Zeilen
        foreach(var id in Valley.Content.Buyers.Keys)  // ↳ Jeder Betrieb braucht einen Satz für jede Ware im ersten Jahr
            if(!all.Any(r=>r.Buyer==id&&r.From==1&&r.Seasons.Length==4&&r.Fit("")==0))throw new InvalidDataException(label+" · allgemeiner Satz fehlt bei "+id);  // ↳ Zeile mit * für alle Jahreszeiten
        return all;  // ↳ Liefert alle Sätze
    }  // ↳ Ende von Read
}  // ↳ Ende von OccasionTable

public static class RequestBook  // ↳ Anlässe der Anfragen aus Anfragen.psv
{  // ↳ Beginn von RequestBook
    public const int Shortest=16,Longest=58,LastYear=OccasionTable.LastYear,Precise=OccasionTable.Precise,Current=OccasionTable.Current;  // ↳ Satzlänge und die gemeinsamen Gewichte
    static readonly OccasionTable Table=new("Anfragen.psv",Shortest,Longest);  // ↳ Anlässe mit Punkt oder Ausruf am Ende
    public static IReadOnlyList<RequestOccasion> All=>Table.All;  // ↳ Wird beim ersten Zugriff gelesen und geprüft
    // Anlässe, die für Betrieb, Ware, Jahreszeit und Jahr in Frage kommen, mit Gewicht, siehe OccasionTable.Candidates.
    public static IReadOnlyList<(RequestOccasion Row,int Weight)> Candidates(string buyer,string k,int season,int year)=>Table.Candidates(buyer,k,season,year);  // ↳ Auswahl ohne Zufall
    // Wählt einen Anlass nach Gewicht, siehe OccasionTable.Pick.
    public static string? Pick(string buyer,string k,int season,int year,uint roll)=>Table.Pick(buyer,k,season,year,roll);  // ↳ Liefert null ohne passende Zeile
}  // ↳ Ende von RequestBook

public sealed partial class Valley  // ↳ Ergänzt das Tal um die Anlässe der Anfragen
{  // ↳ Beginn von Valley
    const int OccasionChannel=0x414E4C41;  // ↳ Eigener Kanal „ANLA“, damit keine andere Ziehung sich verschiebt
    // Anlass einer Anfrage. Jahreszeit und Jahr gelten am ersten Tag der Anfrage, zwei Tage vor ihrer Frist.
    public string RequestOccasion(Offer o){  // ↳ Nur lesen, nichts wird gebucht
        if(!Content.Buyers.TryGetValue(o.Buyer,out var buyer))return "";  // ↳ Unbekannte Betriebe nennen keinen Anlass
        int length=Math.Max(1,F.Options.Length);  // ↳ Tage je Jahreszeit
        int calendar=Math.Max(0,F.Calendar-Math.Max(0,F.Day-Math.Max(1,o.Until-2)));  // ↳ Kalendertag am Ausgabetag, nie nach heute
        uint roll=Mix(Mix(S.Seed,OccasionChannel),o.Id);  // ↳ Fester Wurf aus Startwert und Nummer der Anfrage
        return RequestBook.Pick(o.Buyer,o.K,calendar/length%4,calendar/(4*length)+1,roll)??buyer.Story;  // ↳ Ohne passende Zeile bleibt der Satz des Betriebs
    }  // ↳ Ende von RequestOccasion
}  // ↳ Ende von Valley
