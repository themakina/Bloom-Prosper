using System.Text;  // ↳ Normalisierung der Sätze wie bei den Inhaltsdaten
using System.Text.RegularExpressions;  // ↳ Gesperrte Wörter aus der Ressource des Kerns
using Bloom;  // ↳ Gemeinsame Typen des Kerns
using Tal;  // ↳ Talsimulation mit Talbote, Dorfleben und Dorfschau

// BP-087.01 · Nachrichten aus dem Dorf im Talboten. Die Probe prüft die Tabelle gegen Orte, Jahreszeiten, Wetter, Namen,
// Feste und gesperrte Wörter, die feste Mischung je Jahreszeit ohne Wiederholung, den Vorrang des laufenden Jahres, den
// Anteil der Wettertage und den Platz im Talboten über viele Tage eines neuen Hofs. Lesen verbraucht keinen Zufallszug,
// bucht nichts und ergibt nach dem Laden dieselbe Ausgabe. Kurzlauf: Tal.Tests --dorfnachrichten.
static class NewsTests  // ↳ Kernprobe der Nachrichten aus dem Dorf
{  // ↳ Beginn von NewsTests
    static void Check(bool ok,string context){  // ↳ Bricht mit dem Prüfpunkt ab
        if(!ok)throw new InvalidOperationException("Nachrichten aus dem Dorf · "+context);  // ↳ Meldung mit Kontext
    }  // ↳ Ende von Check
    static void Yes(Result r)=>Check(r.Ok,r.Message);  // ↳ Erwartet eine erfolgreiche Spielhandlung
    static Valley Reload(Valley v)=>FarmFixtures.CheckedReload(v,Check);  // ↳ Speichern und Laden mit Bytevergleich
    static readonly string[] Wet=["rain","mist","snow"];  // ↳ Wetter mit eigenen Nachrichten
    // Wetter, das in einer Jahreszeit vorkommt: Regen von Frühling bis Herbst, Schnee nur im Winter, Nebel immer.
    static bool Possible(string weather,int season)=>weather switch{"rain"=>season<3,"snow"=>season==3,_=>true};  // ↳ Wie die Wetterregel in Cultivation.cs

    internal static void Run(){  // ↳ Alle Teilprüfungen in fester Reihenfolge
        var (rows,fewest)=Catalogue();  // ↳ Tabelle und Erreichbarkeit
        Bags();  // ↳ Mischung, Vorrang des laufenden Jahres und Wettertage
        var (days,shown,first)=Paper();  // ↳ Platz im Talboten auf einem neuen Hof
        Console.WriteLine($"OK DORFNACHRICHTEN · {rows} Nachrichten an {NewsBook.Places.Length} Orten, je Jahreszeit und Jahr mindestens {fewest} ohne Wetter und keine Wiederholung "+  // ↳ Marker der Kernprobe
            $"in einer Jahreszeit, jede Zeile erreichbar, an {shown} von {days} Tagen im Talboten ohne verdrängte Meldung, erste: „{first}“, "+  // ↳ Mit Belegen aus dem Lauf
            "gleich nach dem Laden, ohne Zufallszug und Buchung");  // ↳ Ende des Markers
    }  // ↳ Ende von Run

    // Jede Zeile hat einen gültigen Ort, nennt keine Person, kein Fest und kein gesperrtes Wort und kommt in einer echten
    // Lage vor. Jede Jahreszeit hat in jedem Jahr genug Nachrichten ohne Wetter, jedes mögliche Wetter eigene Nachrichten.
    static (int Rows,int Fewest) Catalogue(){  // ↳ Zahl der Zeilen und kleinste Auswahl
        var all=NewsBook.All;  // ↳ Geprüfte Tabelle
        Check(all.Count>=150,$"zu wenige Nachrichten: {all.Count}");  // ↳ Mindestumfang des Pakets
        foreach(string place in NewsBook.Places)Check(all.Count(r=>r.Place==place)>=8,"zu wenige Nachrichten für "+place);  // ↳ Jeder Ort erzählt in jeder Jahreszeit
        var v=Valley.NewFarm(263,"Probe",false);  // ↳ Neuer Hof mit den Namen der Dorfleute
        List<string> banned=[..Enumerable.Range(2,4).Select(id=>v.S.People[id].Name),..Valley.EventCatalog.Select(e=>e.Name),..ShowBook.Names,"Dorfschau","Dorfprojekt","Terrasse"];  // ↳ Personen, Termine, Schau und Dorfprojekte haben eigene Zeilen
        using var stream=typeof(Valley).Assembly.GetManifestResourceStream("Policy.Blocked")!;  // ↳ Gesperrte Wörter der Inhaltsdaten
        var blocked=new Regex(new StreamReader(stream).ReadToEnd().Trim(),RegexOptions.CultureInvariant|RegexOptions.IgnoreCase);  // ↳ Dieselbe Regel wie für die Inhaltsdaten
        foreach(var r in all){  // ↳ Jede Zeile
            Check(!banned.Any(b=>r.Text.Contains(b,StringComparison.OrdinalIgnoreCase)),"nennt Person, Termin oder Dorfprojekt: "+r.Text);  // ↳ Keine Namen, Feste oder Bauten
            Check(!blocked.IsMatch(r.Text.Normalize(NormalizationForm.FormKC))&&!r.Text.Any(char.IsDigit),"gesperrtes Wort oder Zahl: "+r.Text);  // ↳ Keine Preise und keine Uhrzeiten
            Check(r.Line==r.Place+" · "+r.Text&&!r.Text.StartsWith(r.Place,StringComparison.Ordinal),"Ort doppelt: "+r.Text);  // ↳ Der Ort steht nur im Kopf
        }  // ↳ Ende der Zeilen
        int fewest=int.MaxValue;  // ↳ Kleinste Auswahl ohne Wetter
        for(int year=1;year<=NewsBook.LastYear+2;year++)for(int season=0;season<4;season++){  // ↳ Fünf Jahre, alle Jahreszeiten
            var general=NewsBook.General(season,year);  // ↳ Nachrichten ohne Wetter
            fewest=Math.Min(fewest,general.Count);  // ↳ Merkt die kleinste Auswahl
            Check(general.Count>=NewsBook.Fewest&&general.All(r=>r.From<=year&&r.Seasons.Contains(season)),$"Auswahl Jahr {year} Jahreszeit {season}");  // ↳ Genug und nur passende Zeilen
            Check(general.Count(r=>r.From==Math.Min(year,NewsBook.LastYear))>=(year==1?28:12),$"zu wenig Neues im Jahr {year}, Jahreszeit {season}");  // ↳ Jedes Jahr bringt eigene Nachrichten
            foreach(string w in Wet)Check(Possible(w,season)==(NewsBook.ForWeather(season,w).Count>=3),$"Wetter {w} in Jahreszeit {season}");  // ↳ Mögliches Wetter mit Auswahl, unmögliches ohne
        }  // ↳ Ende der Jahre
        HashSet<VillageNewsRow> reached=[];  // ↳ Zeilen, die als Nachricht erscheinen
        for(uint seed=1;seed<=24;seed++)for(int year=1;year<=NewsBook.LastYear;year++)for(int season=0;season<4;season++)for(int date=1;date<=28;date++)  // ↳ Viele Höfe, Jahre und Tage
            foreach(string w in (string[])["sun",..Wet])if(Possible(w,season)&&Valley.NewsOf(seed,year,season,date,w) is {} row){  // ↳ Jedes mögliche Wetter
                Check(row.Seasons.Contains(season)&&row.From<=year&&(row.Weather=="*"||row.Weather==w),$"unpassende Nachricht {seed}/{year}/{season}/{date}/{w}: {row.Text}");  // ↳ Ort, Jahr und Wetter passen
                reached.Add(row);  // ↳ Merkt die erschienene Zeile
            }  // ↳ Ende der Tage
        var lost=all.Where(r=>!reached.Contains(r)).Select(r=>r.Text).ToList();  // ↳ Nie gezeigte Zeilen
        Check(lost.Count==0,"nie erreichbar: "+string.Join(" | ",lost));  // ↳ Jede Zeile kommt vor
        return (all.Count,fewest);  // ↳ Belege für den Marker
    }  // ↳ Ende von Catalogue

    // Die Folge einer Jahreszeit enthält jede passende Zeile genau einmal, deshalb wiederholt sich an 28 Tagen ohne Wetter
    // keine Nachricht. Die Sätze des laufenden Jahres stehen im Mittel weiter vorn, ab dem vierten Jahr die des dritten.
    // Bei Regen, Nebel und Schnee kommt etwa an jedem zweiten Tag eine Wetternachricht, bei Sonne und Wolken nie.
    static void Bags(){  // ↳ Prüft die Mischung
        for(uint seed=1;seed<=40;seed++)for(int year=1;year<=NewsBook.LastYear+2;year++)for(int season=0;season<4;season++){  // ↳ Viele Höfe und Jahre
            var bag=Valley.NewsBag(seed,year,season);  // ↳ Feste Folge
            Check(bag.Distinct().Count()==bag.Length&&bag.Length==NewsBook.General(season,year).Count,$"Folge {seed}/{year}/{season} unvollständig");  // ↳ Jede Zeile genau einmal
            Check(bag.SequenceEqual(Valley.NewsBag(seed,year,season)),"Folge nicht fest");  // ↳ Gleiche Eingaben, gleiche Folge
            var days=Enumerable.Range(1,28).Select(d=>Valley.NewsOf(seed,year,season,d,"sun")!).ToList();  // ↳ Eine lange Jahreszeit mit Sonne
            Check(days.Distinct().Count()==28,$"Wiederholung in Jahreszeit {season} von Jahr {year}, Hof {seed}");  // ↳ 28 verschiedene Nachrichten
        }  // ↳ Ende der Folgen
        foreach(int year in (int[])[2,3,5]){  // ↳ Zweites, drittes und ein späteres Jahr
            int story=Math.Min(year,NewsBook.LastYear);double fresh=0,old=0;int freshCount=0,oldCount=0;  // ↳ Mittlere Stelle neuer und älterer Sätze
            for(uint seed=1;seed<=200;seed++){  // ↳ Viele Höfe
                var bag=Valley.NewsBag(seed,year,1);  // ↳ Sommer des Jahres
                for(int i=0;i<bag.Length;i++)if(bag[i].From==story){fresh+=i;freshCount++;}else{old+=i;oldCount++;}  // ↳ Stelle je Satz
            }  // ↳ Ende der Höfe
            Check(fresh/freshCount<old/oldCount-3,$"Jahr {year}: neue Sätze nicht früher ({fresh/freshCount:0.0} gegen {old/oldCount:0.0})");  // ↳ Deutlich weiter vorn
        }  // ↳ Ende der Jahre
        foreach(string w in Wet){  // ↳ Jedes Wetter mit eigenen Nachrichten
            int season=w=="snow"?3:1,wet=0,all=0;  // ↳ Eine Jahreszeit mit diesem Wetter
            for(uint seed=1;seed<=200;seed++)for(int date=1;date<=28;date++){  // ↳ Viele Tage
                var row=Valley.NewsOf(seed,2,season,date,w)!;all++;  // ↳ Nachricht des Tages
                if(row.Weather==w)wet++;  // ↳ Wetternachricht
            }  // ↳ Ende der Tage
            Check(wet>all*2/5&&wet<all*3/5,$"Anteil der Wetternachrichten bei {w}: {wet} von {all}");  // ↳ Etwa jeder zweite Tag
        }  // ↳ Ende der Wetter
        for(uint seed=1;seed<=40;seed++)for(int date=1;date<=28;date++)  // ↳ Sonne und Wolken
            Check(Valley.NewsOf(seed,1,0,date,"cloud")!.Weather=="*"&&Valley.NewsOf(seed,1,0,date,"sun")==Valley.NewsOf(seed,1,0,date,"cloud"),"Wetternachricht ohne Niederschlag oder Nebel");  // ↳ Gleiche Folge ohne Wetter
    }  // ↳ Ende von Bags

    // Ein neuer Hof über achtzig Tage: Die Nachricht steht genau dann im Talboten, wenn eine vierte Zeile frei ist. Sie steht
    // unter Wetterlage, Jahreszeit und Termin, keine Meldung des Kerns fehlt, innerhalb einer Jahreszeit wiederholt sich keine
    // Nachricht ohne Wetter.
    static (int Days,int Shown,string First) Paper(){  // ↳ Tage, Tage mit Nachricht, erste Nachricht
        var v=Valley.NewFarm(263,"Probe",false);v.BeginObserving();  // ↳ Neuer Hof mit Dorfplatz
        Check(v.VillageLife,"neuer Hof ohne Dorfleben");  // ↳ Voraussetzung
        var plain=Valley.Create(263);  // ↳ Probenhof ohne Dorfplatz
        Check(plain.VillageNews()==""&&plain.Edition().All(l=>!NewsBook.Places.Any(p=>l.StartsWith(p+" · ",StringComparison.Ordinal))),"Hof ohne Dorfplatz mit Nachricht");  // ↳ Ältere Anlagen bleiben unverändert
        int days=0,shown=0;string first="";  // ↳ Zähler und Beleg
        Dictionary<(int,int),HashSet<string>> seen=[];  // ↳ Gezeigte Nachrichten ohne Wetter je Jahr und Jahreszeit
        for(int i=0;i<80;i++){  // ↳ Achtzig Morgen
            if(i>0){Yes(v.Finish());v.Observe();}  // ↳ Tageswechsel mit Hofpost
            days++;  // ↳ Zählt den Morgen
            var lines=v.Edition().ToList();  // ↳ Heutige Ausgabe
            string dry=v.ChainHeadline() is {Length:>0} chain?chain:v.StormHeadline() is {Length:>0} storm?storm:v.HeatWaveHeadline();  // ↳ Wetterlage wie in der Ausgabe
            int heads=(dry!=""?1:0)+(v.SeasonHeadline()!=""?1:0);  // ↳ Kopfzeilen
            int core=v.F.World.News.Count==0?2:Math.Min(4,v.F.World.News.Count);  // ↳ Zeilen des Kerns
            string village=v.VillageLine(),news=v.VillageNews();  // ↳ Termin oder Geburtstag und die Nachricht des Tages
            string at=$"Tag {v.F.Day}";  // ↳ Ort eines Fehlers
            Check(lines.Count<=4||heads==2&&village!="",at+" · mehr als vier Zeilen: "+string.Join(" | ",lines));  // ↳ Fünf Zeilen gibt es nur mit beiden Kopfzeilen und einem Termin, wie bisher
            Check(news!=""&&NewsBook.All.Any(r=>r.Line==news),at+" · keine Nachricht aus der Tabelle: "+news);  // ↳ Jeder Tag hat eine Nachricht
            int taken=heads+(village!=""?1:0);  // ↳ Zeilen über der Nachricht
            bool expectNews=taken+core<4;  // ↳ Regel der Ausgabe: nur in einer freien vierten Zeile
            Check(lines.Contains(news)==expectNews,at+$" · Nachricht falsch platziert ({taken} Zeilen darüber, {core} Meldungen)");  // ↳ Nur in einer freien Zeile
            if(expectNews){  // ↳ Tag mit Nachricht
                Check(lines.IndexOf(news)==taken&&lines.Count==taken+1+core,at+" · Nachricht verdrängt eine Meldung oder steht falsch");  // ↳ Unter Kopfzeilen und Termin, nichts fehlt
                shown++;if(first=="")first=news;  // ↳ Zählt und merkt die erste
                var row=NewsBook.All.First(r=>r.Line==news);  // ↳ Zeile der Tabelle
                if(row.Weather=="*"){  // ↳ Nachricht ohne Wetter
                    if(!seen.TryGetValue((v.F.Year,v.F.Season),out var set))seen[(v.F.Year,v.F.Season)]=set=[];  // ↳ Nachrichten dieser Jahreszeit
                    Check(set.Add(news),at+" · Wiederholung in der Jahreszeit: "+news);  // ↳ Keine Wiederholung ohne Wetter
                }  // ↳ Ende der Nachricht ohne Wetter
            }  // ↳ Ende des Tags mit Nachricht
            if(i%20==0){  // ↳ Stichproben zu Lesen und Laden
                var before=ValleyStore.Encode(v);int draws=v.F.World.Draws;  // ↳ Spielstand und Zufallszüge vorher
                _=v.Edition().ToList();_=v.VillageNews();  // ↳ Alles lesen
                Check(ValleyStore.Encode(v).SequenceEqual(before)&&v.F.World.Draws==draws,at+" · Lesen ändert den Spielstand");  // ↳ Keine Buchung, kein Zug
                var copy=Reload(v);  // ↳ Gespeichert und geladen
                Check(copy.VillageNews()==news&&copy.Edition().SequenceEqual(lines),at+" · Ausgabe nach dem Laden anders");  // ↳ Gleiche Zeilen
            }  // ↳ Ende der Stichprobe
        }  // ↳ Ende der Tage
        Check(shown>=days/5,$"zu selten im Talboten: {shown} von {days}");  // ↳ Regelmäßig zu sehen, auch wenn Wetterlage und Termine oft zwei Zeilen belegen
        return (days,shown,first);  // ↳ Belege für den Marker
    }  // ↳ Ende von Paper
}  // ↳ Ende von NewsTests
