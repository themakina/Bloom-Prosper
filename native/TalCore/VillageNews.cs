namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// BP-087.01 · Nachrichten aus dem Dorf im Talboten. Auf Höfen mit Dorfplatz füllt eine Nachricht aus dem Dorf die
// vierte Zeile des Talboten, wenn Wetterlage, Jahreszeit, Termin, Geburtstag und die Meldungen des Hofs sie nicht
// brauchen. Die Sätze stehen in Dorfnachrichten.psv und folgen Ort, Jahreszeit, Spieljahr und Wetter: Dorfplatz,
// Gasthof, Wiesencafé, Mühle und Wochenmarkt erzählen vom Tagesablauf im Dorf (BP-058.18) und vom zweiten bis zum
// sechsten Jahr von denselben Neuerungen wie die Anlässe der Anfragen (BP-065.30), Talbach, Talwald und Talhang von den
// Funden im Umland (BP-093). An etwa jedem zweiten Tag mit Regen, Nebel oder Schnee kommt eine Nachricht zum Wetter.
// Jede Jahreszeit mischt ihre Nachrichten fest aus Startwert, Jahr und Jahreszeit, die des laufenden Jahres kommen
// früher an die Reihe. Innerhalb einer Jahreszeit wiederholt sich keine Nachricht ohne Wetter. Die Nachricht füllt nur
// eine freie Zeile oder die Zeile zur gestrigen Ernte und verdrängt keine andere Meldung. Alles folgt aus dem
// Spielstand, verbraucht keinen Zufallszug und bucht nichts.
// BP-087.02 · Das Dorf spricht über die Wetterlage. Bei Gewitterguss, angesagtem Gewitter, Frost in der kommenden
// Nacht, Dauerregen, Hitzewelle oder Trockenperiode kommt an etwa zwei von drei Tagen eine Nachricht zur Lage, auch
// wenn die Regel der Wirkungskette aus ist, denn das Wetter ist dasselbe. Die Nachricht steht an Stelle der
// Erntezeile, damit sie auch auf Höfen mit täglicher Ernte erscheint.
// BP-087.03 · Am Morgen nach einer Lieferung an Gasthof, Mühle, Wiesencafé oder Wochenmarkt steht an dieser Stelle das
// Echo der Lieferung aus DeliveryEchoes.cs. Es hat Vorrang vor Wetter, Wetterlage und den übrigen Nachrichten.

// Eine Nachricht aus Dorfnachrichten.psv. Weather ist * für jedes Wetter, rain, mist, snow oder eine Wetterlage.
public sealed record VillageNewsRow(string Place,int[] Seasons,int From,string Weather,string Text)  // ↳ Ort, Jahreszeiten, erstes Jahr, Wetter und Satz
{  // ↳ Beginn von VillageNewsRow
    public string Line=>$"{Place} · {Text}";  // ↳ Zeile im Talboten mit dem Ort als Kopf wie bei den übrigen Meldungen
}  // ↳ Ende von VillageNewsRow

public static class NewsBook  // ↳ Liest und prüft die Nachrichten aus dem Dorf
{  // ↳ Beginn von NewsBook
    public const int Shortest=24,Longest=62,LastYear=6,Current=2,Fewest=28,Lasting=5;  // ↳ Satzlänge, letztes Jahr mit neuen Sätzen wie in der Talgeschichte, Gewicht des laufenden Jahres, kleinste Auswahl je Jahreszeit und je Wetterlage
    public static readonly string[] Places=["Dorfplatz","Gasthof","Wiesencafé","Mühle","Wochenmarkt","Talbach","Talwald","Talhang"];  // ↳ Orte in der Reihenfolge der Tabelle
    public static readonly string[] Weathers=["rain","mist","snow"];  // ↳ Wetter mit eigenen Nachrichten, Sonne und Wolken haben keine
    // Wetterlagen in der Reihenfolge, in der sie Vorrang haben: Gewitterguss, Gewitter angesagt, Frost in der Nacht,
    // Dauerregen, Hitzewelle und Trockenperiode (BP-087.02).
    public static readonly string[] Situations=["downpour","storm","frost","wet","heat","dry"];  // ↳ Schlüssel der Spalte „Wetter oder Lage“
    // Jahreszeiten, in denen eine Lage vorkommen kann: Frost meldet der Talbote nur im Frühling, Hitze und Gewitter
    // brauchen warme Tage und Regen, den es im Winter nicht gibt. Nässe vom Herbst hält bis in den Winter an.
    public static bool Possible(string situation,int season)=>situation switch{"frost"=>season==0,"heat" or "storm" or "downpour"=>season<3,_=>true};  // ↳ Trockenheit und Nässe in jeder Jahreszeit
    // Name der Lage für Proben und Seiten, so wie der Talbote die Lage nennt.
    public static string SituationName(string situation)=>situation switch{"downpour"=>"Gewitterguss","storm"=>"Gewitter angesagt","frost"=>"Frost in der Nacht",  // ↳ Kurze Lagen
        "wet"=>"Dauerregen","heat"=>"Hitzewelle","dry"=>"Trockenperiode",_=>"ruhiges Wetter"};  // ↳ Lange Lagen und ruhiges Wetter
    public static readonly IReadOnlyList<VillageNewsRow> All=Read();  // ↳ Wird einmal beim ersten Zugriff gelesen und geprüft

    // Nachrichten ohne Wetter für Jahreszeit und Jahr in der Reihenfolge der Tabelle.
    public static List<VillageNewsRow> General(int season,int year)=>All.Where(r=>r.Weather=="*"&&r.From<=year&&r.Seasons.Contains(season)).ToList();  // ↳ Frühere Jahre bleiben dabei
    // Nachrichten zu einem Wetter oder einer Wetterlage in einer Jahreszeit, unabhängig vom Jahr.
    public static List<VillageNewsRow> ForWeather(int season,string weather)=>All.Where(r=>r.Weather==weather&&r.Seasons.Contains(season)).ToList();  // ↳ Leer bei Sonne, Wolken und ruhiger Lage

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
            int from=a[2] switch{"1"=>1,"2"=>2,"3"=>3,"4"=>4,"5"=>5,"6"=>6,_=>throw Bad("ab Jahr 1 bis "+LastYear,line)};  // ↳ Erstes Jahr der Nachricht, das vierte bis sechste wie in der Talgeschichte, ein siebtes bricht das Lesen ab
            string weather=a[3];  // ↳ * oder ein Wetter oder eine Wetterlage mit eigenen Nachrichten
            bool situation=Situations.Contains(weather);  // ↳ Nachricht zu einer Wetterlage (BP-087.02)
            if(weather!="*"&&!Weathers.Contains(weather)&&!situation)throw Bad("unbekanntes Wetter",line);  // ↳ Nur Regen, Nebel, Schnee und die sechs Lagen
            if(weather=="rain"&&seasons.Contains(3)||weather=="snow"&&seasons.Any(s=>s!=3))throw Bad("Wetter passt nicht zur Jahreszeit",line);  // ↳ Kein Regen im Winter, Schnee nur im Winter
            if(situation&&seasons.Any(s=>!Possible(weather,s)))throw Bad("Wetterlage passt nicht zur Jahreszeit",line);  // ↳ Frost nur im Frühling, Hitze und Gewitter nicht im Winter
            if(weather!="*"&&from!=1)throw Bad("Wetternachrichten gelten ab dem ersten Jahr",line);  // ↳ Wetter und Lage kennen kein Spieljahr
            string text=a[4];  // ↳ Satz hinter dem Ort
            if(text.Length is <Shortest or >Longest||!char.IsUpper(text[0])||text[^1]!='.'||text.Contains("  ")||text.Contains('·')||text.Any(char.IsControl)||text.Contains('€'))  // ↳ Ein ganzer Satz ohne Preis und ohne zweiten Kopf
                throw Bad("Satz zu lang, zu kurz oder unvollständig",line);  // ↳ Ein fehlerhafter Satz bricht den Start ab
            if(!texts.Add(text))throw Bad("Satz doppelt",line);  // ↳ Jeder Satz höchstens einmal
            all.Add(new(a[0],seasons,from,weather,text));  // ↳ Legt die geprüfte Nachricht ab
        }  // ↳ Ende der Zeilen
        for(int year=1;year<=LastYear;year++)for(int season=0;season<4;season++)  // ↳ Jede Jahreszeit jedes Jahres braucht genug Nachrichten
            if(all.Count(r=>r.Weather=="*"&&r.From<=year&&r.Seasons.Contains(season))<Fewest)throw new InvalidDataException($"Dorfnachrichten · zu wenige Nachrichten in Jahr {year}, Jahreszeit {season}");  // ↳ So wiederholt sich auch bei 28 Tagen keine
        foreach(string key in Situations)for(int season=0;season<4;season++)  // ↳ Jede Lage braucht in jeder möglichen Jahreszeit eine Auswahl
            if(Possible(key,season)&&all.Count(r=>r.Weather==key&&r.Seasons.Contains(season))<Lasting)throw new InvalidDataException($"Dorfnachrichten · zu wenige Nachrichten zur Lage {key} in Jahreszeit {season}");  // ↳ Eine lange Trockenperiode wiederholt sonst früh
        return all;  // ↳ Liefert alle Nachrichten
    }  // ↳ Ende von Read
}  // ↳ Ende von NewsBook

public sealed partial class Valley  // ↳ Ergänzt das Tal um die Nachrichten aus dem Dorf
{  // ↳ Beginn von Valley
    const int NewsChannel=0x54414C42;  // ↳ Eigener Kanal „TALB“, damit keine andere Ziehung sich verschiebt
    (uint Seed,int Calendar,int Length,string Weather,string Situation,string Line)? newsMemo;  // ↳ Zuletzt gewählte Nachricht, der Talbote fragt in jedem Bild

    // Fester Wurf je Hof, Jahr, Jahreszeit und Teil: 0 für die Folge ohne Wetter, 1 bis 3 für die Folgen zu Regen,
    // Nebel und Schnee, 8 bis 13 für die Folgen der Wetterlagen, ab 16 je Tag der Jahreszeit für das Wetter und ab 64
    // je Tag für die Wetterlage.
    static uint NewsRoll(uint seed,int year,int season,int part)=>Mix(Mix(Mix(Mix(seed,NewsChannel),year),season),part);  // ↳ Unabhängig von allen anderen Ziehungen

    // Zieht alle Zeilen ohne Zurücklegen nach Gewicht. Nur ganze Zahlen, deshalb auf jedem Rechner dieselbe Folge. Anlass
    // und Festprogramm des Dorfkalenders mischen ebenso (BP-088.08).
    static T[] Shuffle<T>(List<T> rows,List<int> weights,uint roll){  // ↳ Verändert nur die übergebenen Listen, Zeilen jeder Tabelle
        var bag=new T[rows.Count];  // ↳ Die gemischte Folge
        for(int i=0;i<bag.Length;i++){  // ↳ Zieht jede Zeile genau einmal
            int at=(int)(Mix(roll,i)%(uint)weights.Sum());  // ↳ Stelle in der Gewichtsfolge der übrigen Zeilen
            int j=0;  // ↳ Index der gezogenen Zeile
            while(at>=weights[j]){at-=weights[j];j++;}  // ↳ Die Stelle liegt im Gewicht der Zeile j
            bag[i]=rows[j];rows.RemoveAt(j);weights.RemoveAt(j);  // ↳ Ohne Zurücklegen
        }  // ↳ Ende der Ziehung
        return bag;  // ↳ Jede Zeile genau einmal
    }  // ↳ Ende von Shuffle

    // Feste Folge der Nachrichten ohne Wetter für Jahr und Jahreszeit. Die Sätze des laufenden Jahres zählen doppelt
    // und kommen deshalb meist früher, ab dem siebten Jahr die des sechsten. Jedes Jahr mischt neu.
    public static VillageNewsRow[] NewsBag(uint seed,int year,int season){  // ↳ Liest nur, verbraucht keinen Zufallszug
        var rows=NewsBook.General(season,year);  // ↳ Alle Nachrichten der Jahreszeit bis zu diesem Jahr
        int story=Math.Clamp(year,1,NewsBook.LastYear);  // ↳ Jahr, dessen Sätze früher kommen
        return Shuffle(rows,rows.Select(r=>r.From==story?NewsBook.Current:1).ToList(),NewsRoll(seed,year,season,0));  // ↳ Mindestens 28 Zeilen, siehe NewsBook.Read
    }  // ↳ Ende von NewsBag

    // Nachricht eines Tages: Tag date der Jahreszeit nimmt die Zeile date der gemischten Folge. Bei einer Wetterlage
    // kommt an etwa zwei von drei Tagen eine Nachricht zur Lage, mit Regen, Nebel oder Schnee sonst an etwa jedem
    // zweiten Tag eine Nachricht zum Wetter, beide aus einer festen Folge je Jahreszeit.
    public static VillageNewsRow? NewsOf(uint seed,int year,int season,int date,string weather,string situation=""){  // ↳ Null nur ohne passende Zeile
        int lage=Array.IndexOf(NewsBook.Situations,situation);  // ↳ -1 bei ruhiger Lage
        if(lage>=0&&NewsRoll(seed,year,season,64+date)%3!=0){  // ↳ Etwa zwei von drei Tagen einer Lage, fest je Tag
            var told=NewsBook.ForWeather(season,situation);  // ↳ Nachrichten zu dieser Lage in der Jahreszeit
            var order=Shuffle(told,told.Select(_=>1).ToList(),NewsRoll(seed,year,season,8+lage));  // ↳ Feste Folge der Lage, leert die Liste told
            if(order.Length>0)return order[(date-1)%order.Length];  // ↳ Aufeinanderfolgende Tage nehmen verschiedene Zeilen
        }  // ↳ Ende des Tags mit Wetterlage
        int kind=Array.IndexOf(NewsBook.Weathers,weather);  // ↳ -1 bei Sonne und Wolken
        if(kind>=0&&NewsRoll(seed,year,season,16+date)%2==0){  // ↳ Etwa jeder zweite Tag mit diesem Wetter, fest je Tag
            var wet=NewsBook.ForWeather(season,weather);  // ↳ Nachrichten zu diesem Wetter in der Jahreszeit
            var order=Shuffle(wet,wet.Select(_=>1).ToList(),NewsRoll(seed,year,season,1+kind));  // ↳ Feste Folge der Wetternachrichten, leert die Liste wet
            if(order.Length>0)return order[(date-1)%order.Length];  // ↳ Aufeinanderfolgende Tage nehmen verschiedene Zeilen
        }  // ↳ Ende des Wettertags
        var bag=NewsBag(seed,year,season);  // ↳ Nachrichten ohne Wetter
        return bag.Length==0?null:bag[(date-1)%bag.Length];  // ↳ Keine Wiederholung, solange die Jahreszeit kürzer als die Folge ist
    }  // ↳ Ende von NewsOf

    // Wetterlage des Tages für die Nachrichten aus dem Dorf, leer bei ruhigem Wetter (BP-087.02). Es zählt das Wetter
    // im Tal, nicht die Regel der Wirkungskette: Gewitterguss heute, Gewitter für morgen angesagt, Frost in der
    // kommenden Nacht im Frühling, Dauerregen und Land unter, Hitzewelle, Trockenperiode und Dürre. Die erste
    // zutreffende Lage zählt.
    public string NewsSituation=>DownpourToday?"downpour":DownpourAhead?"storm":FrostTonight.Stage>0?"frost":  // ↳ Gewitter und Frost betreffen den Tag oder die Nacht
        WetStage>=2?"wet":HeatStage>=2?"heat":DryStage>=2?"dry":"";  // ↳ Lange Lagen erst ab ihrer zweiten Stufe

    // Heutige Nachricht aus dem Dorf als Zeile des Talboten, leer auf Höfen ohne Dorfplatz. Nach einer Lieferung am
    // Vortag ist es das Echo der Lieferung (BP-087.03).
    public string VillageNews(){  // ↳ Liest nur, bucht nichts
        if(!VillageLife)return "";  // ↳ Ältere Anlagen ohne Dorfleben bekommen keine Nachrichten
        int length=Math.Max(1,F.Options.Length);  // ↳ Tage je Jahreszeit
        string situation=NewsSituation;  // ↳ Lage aus dem Wetter im Tal, unabhängig von den Regeln der Wirkungsketten
        if(newsMemo is {} memo&&memo.Seed==S.Seed&&memo.Calendar==F.Calendar&&memo.Length==length&&memo.Weather==F.Weather&&memo.Situation==situation)return memo.Line;  // ↳ Schon gewählt
        string line=DeliveryEcho() is {Length:>0} echo?echo:NewsOf(S.Seed,F.Year,F.Season,F.Date,F.Weather,situation)?.Line??"";  // ↳ Zuerst das Echo der gestrigen Lieferung, sonst Jahr, Jahreszeit und Tag aus dem Kalender
        newsMemo=(S.Seed,F.Calendar,length,F.Weather,situation,line);  // ↳ Merkt die Wahl bis zum nächsten Tag, Wetter- oder Lagewechsel, die Belege des Vortags ändern sich nicht mehr
        return line;  // ↳ Zeile mit Ort und Satz
    }  // ↳ Ende von VillageNews

    // Zeile des Kerns zur gestrigen Ernte, wie ValleyDirector.Step sie schreibt: „Auf dem Hof wurde gestern 1 Produkt
    // eingesammelt.“ oder „… wurden gestern 12 Produkte …“. Sie steht immer direkt vor dem Wetter.
    public static bool HarvestLine(string line)=>line.StartsWith("Auf dem Hof wurde",StringComparison.Ordinal)&&line.EndsWith(" eingesammelt.",StringComparison.Ordinal);  // ↳ Einzahl, Mehrzahl und ältere Spielstände

    // Zusätzliche Zeile unter Wetterlage, Jahreszeit und Dorfleben. taken zählt diese Zeilen. Die Nachricht aus dem
    // Dorf füllt eine sonst leere vierte Zeile oder nimmt den Platz der Erntezeile ein (BP-087.02). Preis, Hofküche
    // und Wetter weichen nie.
    internal string LocalNews(int taken){  // ↳ Leer, wenn kein Platz bleibt
        if(!VillageLife)return "";  // ↳ Ohne Dorfplatz bleibt alles wie bisher
        int core=F.World.News.Count==0?2:Math.Min(4,F.World.News.Count);  // ↳ Zeilen des Kerns: Preis, Küche, Ernte und Wetter oder der erste Morgen
        int harvest=F.World.News.Take(4).Any(HarvestLine)?1:0;  // ↳ Die Erntezeile gibt ihren Platz ab, Edition entfernt sie zuerst
        return taken+core-harvest<4?VillageNews():"";  // ↳ Freie Zeile oder Platz der Erntezeile, keine andere Meldung weicht
    }  // ↳ Ende von LocalNews
}  // ↳ Ende von Valley
