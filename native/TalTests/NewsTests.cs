using System.Text;  // ↳ Normalisierung der Sätze wie bei den Inhaltsdaten
using System.Text.RegularExpressions;  // ↳ Gesperrte Wörter aus der Ressource des Kerns
using Bloom;  // ↳ Gemeinsame Typen des Kerns
using Tal;  // ↳ Talsimulation mit Talbote, Dorfleben und Dorfschau

// BP-087.01 · Nachrichten aus dem Dorf im Talboten. Die Probe prüft die Tabelle gegen Orte, Jahreszeiten, Wetter, Namen,
// Feste und gesperrte Wörter, die feste Mischung je Jahreszeit ohne Wiederholung, den Vorrang des laufenden Jahres, den
// Anteil der Wettertage und den Platz im Talboten über viele Tage eines neuen Hofs. Lesen verbraucht keinen Zufallszug,
// bucht nichts und ergibt nach dem Laden dieselbe Ausgabe. Kurzlauf: Tal.Tests --dorfnachrichten.
// BP-087.02 · Dieselbe Probe prüft die Nachrichten zu den Wetterlagen: Auswahl je Lage und Jahreszeit, Anteil von etwa
// zwei Dritteln an Tagen einer Lage, die Lage des Probehofs im Talboten und den Platz der Erntezeile. Eine echte Ernte
// belegt, dass die Erntezeile des Kerns erkannt wird. Preis, Hofküche und Wetter weichen nie.
static class NewsTests  // ↳ Kernprobe der Nachrichten aus dem Dorf
{  // ↳ Beginn von NewsTests
    static void Check(bool ok,string context){  // ↳ Bricht mit dem Prüfpunkt ab
        if(!ok)throw new InvalidOperationException("Nachrichten aus dem Dorf · "+context);  // ↳ Meldung mit Kontext
    }  // ↳ Ende von Check
    static void Yes(Result r)=>Check(r.Ok,r.Message);  // ↳ Erwartet eine erfolgreiche Spielhandlung
    static Valley Reload(Valley v)=>FarmFixtures.CheckedReload(v,Check);  // ↳ Speichern und Laden mit Bytevergleich
    static readonly string[] Wet=["rain","mist","snow"];  // ↳ Wetter mit eigenen Nachrichten
    const string Kitchen="In der Hofküche fertig geworden: Erdbeermarmelade.";  // ↳ Zeile der Hofküche wie im Kern, nur für die Platzprobe
    static void Done(Valley v){  // ↳ Wartet, bis die Arbeit erledigt ist
        for(int steps=0;v.Busy||v.Player.Next!=null||v.Helper.Next!=null;steps++){Check(steps<600,"Arbeit hängt");v.Advance(15/Valley.ClockRate);}  // ↳ Viertelstunden in Spielminuten
    }  // ↳ Ende von Done
    // Kürzt die Meldungen des Kerns wie die Ausgabe: von hinten vor dem Wetter, bis sie in room Zeilen passen, mindestens
    // Preis und Wetter bleiben.
    internal static List<string> Trim(List<string> core,int room){  // ↳ Gleiche Regel wie Valley.Edition, auch für die Echos
        var kept=core.ToList();  // ↳ Kopie der Meldungen
        while(kept.Count>room&&kept.Count>2)kept.RemoveAt(kept.Count-2);  // ↳ Zuerst die Erntezeile, dann die Hofküche
        return kept;  // ↳ Verbleibende Meldungen
    }  // ↳ Ende von Trim
    // Zeilen über der Nachricht: Wetterlage, Jahreszeit und Termin oder Geburtstag, wie die Ausgabe sie zählt.
    static string Days(int n,string kind="")=>n==1?$"1 {kind}Tag":$"{n} {kind}Tagen";  // ↳ Einzahl und Mehrzahl in der Ergebniszeile
    internal static int Taken(Valley v){  // ↳ Kopfzeilen und Dorfleben, auch für die Echos der Lieferungen (BP-087.03)
        string dry=v.ChainHeadline() is {Length:>0} chain?chain:v.StormHeadline() is {Length:>0} storm?storm:v.HeatWaveHeadline();  // ↳ Wetterlage wie in der Ausgabe
        int heads=(dry!=""?1:0)+(v.SeasonHeadline()!=""?1:0)+(v.VillageLine()!=""?1:0);  // ↳ Drei mögliche Zeilen
        return heads+(v.YearLine()!=""&&heads<3?1:0);  // ↳ Der Jahresvergleich der Höfe nimmt nur eine freie Kopfzeile (BP-086.04)
    }  // ↳ Ende von Taken
    // Was ein Satz im Talboten nicht nennen darf: Dorfleute, Termine, Schauen und Dorfprojekte haben eigene Zeilen,
    // gesperrte Wörter gelten wie für alle Inhaltsdaten, Ziffern stünden für Preise oder Uhrzeiten. Liefert den Grund oder
    // null. Die Echos der Lieferungen nutzen dieselbe Regel (BP-087.03).
    internal static string? Forbidden(string text){  // ↳ Grund der Sperre oder null
        if(Banned.Value.Names.FirstOrDefault(b=>text.Contains(b,StringComparison.OrdinalIgnoreCase)) is {} name)return "nennt Person, Termin oder Dorfprojekt „"+name+"“";  // ↳ Keine Namen, Feste oder Bauten
        return Banned.Value.Words.IsMatch(text.Normalize(NormalizationForm.FormKC))||text.Any(char.IsDigit)?"gesperrtes Wort oder Zahl":null;  // ↳ Keine Preise und keine Uhrzeiten
    }  // ↳ Ende von Forbidden
    static readonly Lazy<(List<string> Names,Regex Words)> Banned=new(()=>{  // ↳ Einmal aufgebaut für alle Sätze
        var v=Valley.NewFarm(263,"Probe",false);  // ↳ Neuer Hof mit den Namen der Dorfleute
        using var stream=typeof(Valley).Assembly.GetManifestResourceStream("Policy.Blocked")!;  // ↳ Gesperrte Wörter der Inhaltsdaten
        return ([..Enumerable.Range(2,4).Select(id=>v.S.People[id].Name),..Valley.EventCatalog.Select(e=>e.Name),..ShowBook.Names,"Dorfschau","Dorfprojekt","Terrasse"],  // ↳ Personen, Termine, Schau und Dorfprojekte
            new Regex(new StreamReader(stream).ReadToEnd().Trim(),RegexOptions.CultureInvariant|RegexOptions.IgnoreCase));  // ↳ Dieselbe Regel wie für die Inhaltsdaten
    });  // ↳ Ende des Aufbaus
    // Wetter, das in einer Jahreszeit vorkommt: Regen von Frühling bis Herbst, Schnee nur im Winter, Nebel immer.
    static bool Possible(string weather,int season)=>weather switch{"rain"=>season<3,"snow"=>season==3,_=>true};  // ↳ Wie die Wetterregel in Cultivation.cs

    internal static void Run(){  // ↳ Alle Teilprüfungen in fester Reihenfolge
        var (rows,fewest)=Catalogue();  // ↳ Tabelle und Erreichbarkeit
        Bags();  // ↳ Mischung, Vorrang des laufenden Jahres und Wettertage
        var (told,share)=Situations();  // ↳ Auswahl und Anteil der Wetterlagen
        string harvest=Harvest();  // ↳ Erntezeile nach einer echten Ernte
        var paper=Paper(harvest);  // ↳ Platz im Talboten auf einem neuen Hof
        Console.WriteLine($"OK DORFNACHRICHTEN · {rows} Nachrichten an {NewsBook.Places.Length} Orten, an jedem Ort neue bis ins {NewsBook.LastYear}. Jahr, je Jahreszeit und Jahr mindestens {fewest} ohne Wetter und keine Wiederholung "+  // ↳ Marker der Kernprobe, mit dem letzten Jahr neuer Nachrichten an jedem Ort
            $"in einer Jahreszeit, jede Zeile erreichbar, an {paper.Shown} von {paper.Days} Tagen im Talboten ohne verdrängte Meldung, erste: „{paper.First}“, "+  // ↳ Mit Belegen aus dem Lauf
            $"Jahresvergleich an {Days(paper.Years)} unter Wetterlage und Jahreszeit, an {Days(paper.Crowded,"vollen ")} ausgelassen, "+  // ↳ Freie Kopfzeile für BP-086.04
            "gleich nach dem Laden, ohne Zufallszug und Buchung");  // ↳ Ende des Markers
        Console.WriteLine($"OK DORFNACHRICHTEN ZUR WETTERLAGE · {told} Nachrichten zu {NewsBook.Situations.Length} Wetterlagen, an {share} % der Tage einer Lage, "+  // ↳ Marker der Wetterlagen (BP-087.02)
            $"auf dem Probehof an {paper.Situation} von {paper.Lage} Morgen mit Lage im Talboten, erste: „{paper.FirstSituation}“, mit Preis, Hofküche, Ernte und Wetter "+  // ↳ Belege aus dem Probehof
            $"weicht an {paper.Yielded} von {paper.Days} Morgen nur die Erntezeile, "+  // ↳ Platzprobe
            $"Preis, Hofküche und Wetter nie, nach echter Ernte „{harvest}“ erkannt");  // ↳ Ende des Markers
    }  // ↳ Ende von Run

    // Jede Zeile hat einen gültigen Ort, nennt keine Person, kein Fest und kein gesperrtes Wort und kommt in einer echten
    // Lage vor. Jede Jahreszeit hat in jedem Jahr genug Nachrichten ohne Wetter, jedes mögliche Wetter eigene Nachrichten.
    static (int Rows,int Fewest) Catalogue(){  // ↳ Zahl der Zeilen und kleinste Auswahl
        var all=NewsBook.All;  // ↳ Geprüfte Tabelle
        Check(all.Count>=150,$"zu wenige Nachrichten: {all.Count}");  // ↳ Mindestumfang des Pakets
        foreach(string place in NewsBook.Places)Check(all.Count(r=>r.Place==place)>=8,"zu wenige Nachrichten für "+place);  // ↳ Jeder Ort erzählt in jeder Jahreszeit
        foreach(string place in NewsBook.Places)for(int year=1;year<=NewsBook.LastYear;year++)for(int season=0;season<4;season++)  // ↳ Jeder Ort in jedem Jahr mit neuen Sätzen und jeder Jahreszeit
            Check(all.Any(r=>r.Place==place&&r.Weather=="*"&&r.From==year&&r.Seasons.Contains(season)),$"keine eigene Nachricht für {place} im Jahr {year}, Jahreszeit {season}");  // ↳ Sonst erzählt ein Ort wie der Talbach nach dem ersten Jahr nur Bekanntes
        foreach(var r in all){  // ↳ Jede Zeile
            string? why=Forbidden(r.Text);Check(why==null,why+": "+r.Text);  // ↳ Keine Namen, Feste, Bauten, gesperrten Wörter oder Zahlen
            Check(r.Line==r.Place+" · "+r.Text&&!r.Text.StartsWith(r.Place,StringComparison.Ordinal),"Ort doppelt: "+r.Text);  // ↳ Der Ort steht nur im Kopf
        }  // ↳ Ende der Zeilen
        int fewest=int.MaxValue;  // ↳ Kleinste Auswahl ohne Wetter
        for(int year=1;year<=NewsBook.LastYear+2;year++)for(int season=0;season<4;season++){  // ↳ Alle Jahre mit eigenen Nachrichten und zwei danach, alle Jahreszeiten
            var general=NewsBook.General(season,year);  // ↳ Nachrichten ohne Wetter
            fewest=Math.Min(fewest,general.Count);  // ↳ Merkt die kleinste Auswahl
            Check(general.Count>=NewsBook.Fewest&&general.All(r=>r.From<=year&&r.Seasons.Contains(season)),$"Auswahl Jahr {year} Jahreszeit {season}");  // ↳ Genug und nur passende Zeilen
            Check(general.Count(r=>r.From==Math.Min(year,NewsBook.LastYear))>=(year==1?28:12),$"zu wenig Neues im Jahr {year}, Jahreszeit {season}");  // ↳ Jedes Jahr bringt eigene Nachrichten
            foreach(string w in Wet)Check(Possible(w,season)==(NewsBook.ForWeather(season,w).Count>=3),$"Wetter {w} in Jahreszeit {season}");  // ↳ Mögliches Wetter mit Auswahl, unmögliches ohne
            foreach(string lage in NewsBook.Situations)Check(NewsBook.Possible(lage,season)==(NewsBook.ForWeather(season,lage).Count>=NewsBook.Lasting),$"Lage {lage} in Jahreszeit {season}");  // ↳ Mögliche Lage mit Auswahl, unmögliche ohne
        }  // ↳ Ende der Jahre
        HashSet<VillageNewsRow> reached=[];  // ↳ Zeilen, die als Nachricht erscheinen
        for(uint seed=1;seed<=24;seed++)for(int year=1;year<=NewsBook.LastYear;year++)for(int season=0;season<4;season++)for(int date=1;date<=28;date++)  // ↳ Viele Höfe, Jahre und Tage
            foreach(string w in (string[])["sun",..Wet])if(Possible(w,season)&&Valley.NewsOf(seed,year,season,date,w) is {} row){  // ↳ Jedes mögliche Wetter
                Check(row.Seasons.Contains(season)&&row.From<=year&&(row.Weather=="*"||row.Weather==w),$"unpassende Nachricht {seed}/{year}/{season}/{date}/{w}: {row.Text}");  // ↳ Ort, Jahr und Wetter passen
                reached.Add(row);  // ↳ Merkt die erschienene Zeile
            }  // ↳ Ende der Tage
        for(uint seed=1;seed<=24;seed++)for(int season=0;season<4;season++)for(int date=1;date<=28;date++)  // ↳ Jede Lage an vielen Tagen
            foreach(string lage in NewsBook.Situations)if(NewsBook.Possible(lage,season)&&Valley.NewsOf(seed,1,season,date,"sun",lage) is {} row){  // ↳ Lage bei Sonne, andere Wetter prüft Situations
                Check(row.Seasons.Contains(season)&&(row.Weather=="*"||row.Weather==lage),$"unpassende Nachricht zur Lage {lage} {seed}/{season}/{date}: {row.Text}");  // ↳ Lage oder allgemeine Zeile
                reached.Add(row);  // ↳ Merkt die erschienene Zeile
            }  // ↳ Ende der Lagen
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

    // Wetterlagen: Jede Lage wählt in ihren Jahreszeiten an etwa zwei von drei Tagen eine eigene Nachricht, sonst gilt die
    // Folge für Wetter und Jahreszeit wie ohne Lage. Aufeinanderfolgende Tage nehmen verschiedene Sätze zur Lage. Ohne Lage
    // bleibt die Nachricht dieselbe wie bisher.
    static (int Told,int Share) Situations(){  // ↳ Zahl der Sätze zu Lagen und Anteil in Prozent
        int told=NewsBook.All.Count(r=>NewsBook.Situations.Contains(r.Weather)),hits=0,days=0;  // ↳ Sätze und Zähler
        var names=NewsBook.Situations.Select(NewsBook.SituationName).ToList();  // ↳ Namen der Lagen für Proben und Seiten
        Check(names.Distinct().Count()==names.Count&&!names.Contains(NewsBook.SituationName("")),"Lage ohne eigenen Namen: "+string.Join(", ",names));  // ↳ Jede Lage hat einen eigenen Namen
        foreach(string lage in NewsBook.Situations)for(int season=0;season<4;season++){  // ↳ Jede Lage in jeder Jahreszeit
            if(!NewsBook.Possible(lage,season)){  // ↳ Unmögliche Lage bleibt ohne eigene Sätze
                Check(NewsBook.ForWeather(season,lage).Count==0,$"Lage {lage} im Winter oder außerhalb des Frühlings");continue;  // ↳ Keine Zeile für unmögliche Lagen
            }  // ↳ Ende der unmöglichen Lage
            int own=0,all=0;  // ↳ Zähler dieser Lage
            for(uint seed=1;seed<=200;seed++){  // ↳ Viele Höfe
                VillageNewsRow? before=null;  // ↳ Satz zur Lage am Vortag
                for(int date=1;date<=28;date++){  // ↳ Eine lange Jahreszeit
                    string weather=season==3?"snow":date%3==0?"rain":"sun";  // ↳ Wechselndes Wetter wie im Tal
                    var row=Valley.NewsOf(seed,2,season,date,weather,lage)!;all++;  // ↳ Nachricht des Tages
                    if(row.Weather==lage){  // ↳ Satz zur Lage
                        own++;Check(row!=before,$"Lage {lage}: derselbe Satz an zwei Tagen nacheinander, Hof {seed}");before=row;  // ↳ Wechsel von Tag zu Tag
                    }else{  // ↳ Tag ohne Satz zur Lage
                        Check(row==Valley.NewsOf(seed,2,season,date,weather),$"Lage {lage}: Tag ohne Lage weicht von der Folge ab");before=null;  // ↳ Wie ohne Lage
                    }  // ↳ Ende des Tags
                }  // ↳ Ende der Tage
            }  // ↳ Ende der Höfe
            Check(own>all*55/100&&own<all*78/100,$"Anteil der Lage {lage} in Jahreszeit {season}: {own} von {all}");  // ↳ Etwa zwei von drei Tagen
            hits+=own;days+=all;  // ↳ Gesamtzähler
        }  // ↳ Ende der Lagen
        for(uint seed=1;seed<=40;seed++)for(int date=1;date<=28;date++)  // ↳ Ruhige Lage
            Check(Valley.NewsOf(seed,1,1,date,"sun","")==Valley.NewsOf(seed,1,1,date,"sun"),"ohne Lage andere Nachricht");  // ↳ Unverändert ohne Lage
        return (told,(int)Math.Round(hits*100.0/days));  // ↳ Belege für den Marker
    }  // ↳ Ende von Situations

    // Eine echte Ernte auf einem neuen Hof: Am Morgen danach steht die Erntezeile des Kerns im Talboten, und HarvestLine
    // erkennt sie. Gilt die Nachricht aus dem Dorf, nimmt sie genau deren Platz ein.
    static string Harvest(){  // ↳ Erntezeile des Kerns
        var v=Valley.NewFarm(263,"Probe",false);v.BeginObserving();  // ↳ Neuer Hof mit Dorfplatz
        var spot=v.BedSpot()??throw new InvalidOperationException("Nachrichten aus dem Dorf · keine freie Wiese");  // ↳ Freie Wiese wie beim ersten Beet
        Yes(v.Order("hoe",spot));Done(v);  // ↳ Beet anlegen
        string seed=v.F.Seeds.Keys.First(k=>Valley.Content.Crop(k)&&v.FreeSeed(k)>0);  // ↳ Saat aus dem Startvorrat
        Yes(v.Order("sow",spot,seed));Done(v);  // ↳ Aussäen
        var bed=v.F.Tiles.Single(t=>v.By(t.Id)?.At==spot);  // ↳ Das neue Beet
        for(int day=0;day<40&&!bed.Ready;day++){  // ↳ Pflegen bis zur Reife
            if(bed.Weed){Yes(v.Order("weed",spot));Done(v);}  // ↳ Jäten
            if(v.S.Water.Need(bed)>0&&v.S.Water.Can+v.S.Water.Well>0){Yes(v.Order("water",spot));Done(v);}  // ↳ Gießen
            Yes(v.Finish());v.Observe();  // ↳ Nächster Morgen
        }  // ↳ Ende der Pflege
        Check(bed.Ready,"Beet reift nicht");  // ↳ Ernte möglich
        Yes(v.Order("harvest",spot));Done(v);Yes(v.Finish());v.Observe();  // ↳ Ernten und den Tag abschließen
        string line=v.F.World.News.FirstOrDefault(Valley.HarvestLine)??"";  // ↳ Erntezeile des neuen Morgens
        Check(line!=""&&v.F.World.News.IndexOf(line)==v.F.World.News.Count-2,"Erntezeile fehlt oder steht nicht vor dem Wetter: "+string.Join(" | ",v.F.World.News));  // ↳ Wie der Kern sie schreibt
        int picked=v.F.Reports[^1].Log.Harvest.Values.Sum();  // ↳ Ernte des abgeschlossenen Tages
        Check(line==(picked==1?"Auf dem Hof wurde gestern 1 Produkt eingesammelt.":$"Auf dem Hof wurden gestern {picked} Produkte eingesammelt."),"Erntezeile ohne passende Einzahl: "+line);  // ↳ Ein Produkt, mehrere Produkte
        Check(Valley.HarvestLine("Auf dem Hof wurden gestern 1 Produkte eingesammelt.")&&!Valley.HarvestLine("Die Marktpreise sind unverändert."),"Erntezeile älterer Spielstände");  // ↳ Alte Schreibweise bleibt erkannt
        var lines=v.Edition().ToList();string news=v.VillageNews();int taken=Taken(v);  // ↳ Ausgabe dieses Morgens
        var core=v.F.World.News.Take(4).ToList();bool fits=taken+core.Count-1<4;  // ↳ Platz mit gewichener Erntezeile
        Check(lines.Contains(news)==fits&&lines.Contains(line)==Trim(core,4-taken-(fits?1:0)).Contains(line),  // ↳ Nachricht und Erntezeile nach der Regel
            "Nachricht und Erntezeile nach echter Ernte: "+string.Join(" | ",lines));  // ↳ Fehlermeldung mit Ausgabe
        return line;  // ↳ Beleg für Marker und Platzprobe
    }  // ↳ Ende von Harvest

    // Ein neuer Hof über achtzig Tage: Die Nachricht steht genau dann im Talboten, wenn eine Zeile frei ist oder die
    // Erntezeile weichen kann. Sie steht unter Wetterlage, Jahreszeit und Termin, keine andere Meldung des Kerns fehlt,
    // innerhalb einer Jahreszeit wiederholt sich keine Nachricht ohne Wetter. An jedem Morgen setzt die Probe die Meldungen
    // des Kerns zusätzlich auf Preis, Hofküche, Ernte und Wetter und prüft, dass nur die Erntezeile weicht.
    static (int Days,int Shown,string First,int Lage,int Situation,string FirstSituation,int Yielded,int Years,int Crowded) Paper(string harvest){  // ↳ Belege für beide Marker
        var v=Valley.NewFarm(263,"Probe",false);v.BeginObserving();  // ↳ Neuer Hof mit Dorfplatz
        Check(v.VillageLife,"neuer Hof ohne Dorfleben");  // ↳ Voraussetzung
        var plain=Valley.Create(263);  // ↳ Probenhof ohne Dorfplatz
        Check(plain.VillageNews()==""&&plain.Edition().All(l=>!NewsBook.Places.Any(p=>l.StartsWith(p+" · ",StringComparison.Ordinal))),"Hof ohne Dorfplatz mit Nachricht");  // ↳ Ältere Anlagen bleiben unverändert
        int days=0,shown=0,lage=0,situation=0,yielded=0,years=0,crowded=0;string first="",firstSituation="";  // ↳ Zähler und Belege, dazu Tage mit und ohne Platz für den Jahresvergleich
        Dictionary<(int,int),HashSet<string>> seen=[];  // ↳ Gezeigte Nachrichten ohne Wetter je Jahr und Jahreszeit
        for(int i=0;i<80;i++){  // ↳ Achtzig Morgen
            if(i>0){Yes(v.Finish());v.Observe();}  // ↳ Tageswechsel mit Hofpost
            days++;  // ↳ Zählt den Morgen
            var lines=v.Edition().ToList();  // ↳ Heutige Ausgabe
            string dry=v.ChainHeadline() is {Length:>0} chain?chain:v.StormHeadline() is {Length:>0} storm?storm:v.HeatWaveHeadline();  // ↳ Wetterlage wie in der Ausgabe
            int heads=(dry!=""?1:0)+(v.SeasonHeadline()!=""?1:0);  // ↳ Kopfzeilen
            string village=v.VillageLine(),news=v.VillageNews(),race=v.YearLine();  // ↳ Termin oder Geburtstag, die Nachricht des Tages und der Jahresvergleich
            int year=race!=""&&heads+(village!=""?1:0)<3?1:0;  // ↳ Der Jahresvergleich steht nur bei freier Kopfzeile (BP-086.04)
            Check(Taken(v)==heads+year+(village!=""?1:0),"Zählung der Kopfzeilen");  // ↳ Helfer und Probe zählen gleich
            Check(year==1?lines.IndexOf(race)==heads:race==""||!lines.Contains(race),$"Tag {v.F.Day} · Jahresvergleich unter Wetterlage und Jahreszeit oder ganz weg: "+string.Join(" | ",lines));  // ↳ Platz der Zeile
            if(year==1)years++;else if(race!="")crowded++;  // ↳ Tage mit und ohne Platz für den Jahresvergleich
            int core=v.F.World.News.Count==0?2:Math.Min(4,v.F.World.News.Count);  // ↳ Zeilen des Kerns
            int crop=v.F.World.News.Take(4).Any(Valley.HarvestLine)?1:0;  // ↳ Erntezeile im Kern
            string at=$"Tag {v.F.Day}";  // ↳ Ort eines Fehlers
            Check(lines.Count<=4||heads+year+(village!=""?1:0)==3,at+" · mehr als vier Zeilen: "+string.Join(" | ",lines));  // ↳ Fünf Zeilen gibt es nur mit drei Kopfzeilen, wie bisher
            Check(news!=""&&NewsBook.All.Any(r=>r.Line==news),at+" · keine Nachricht aus der Tabelle: "+news);  // ↳ Jeder Tag hat eine Nachricht
            int taken=heads+year+(village!=""?1:0);  // ↳ Zeilen über der Nachricht
            bool expectNews=taken+core-crop<4;  // ↳ Regel der Ausgabe: freie Zeile oder Platz der Erntezeile
            Check(lines.Contains(news)==expectNews,at+$" · Nachricht falsch platziert ({taken} Zeilen darüber, {core} Meldungen)");  // ↳ Nur mit Platz
            var row=NewsBook.All.First(r=>r.Line==news);  // ↳ Zeile der Tabelle
            string today=v.NewsSituation;  // ↳ Wetterlage des Morgens
            Check(!NewsBook.Situations.Contains(row.Weather)||row.Weather==today,at+$" · Nachricht zur Lage {row.Weather} bei Lage „{today}“");  // ↳ Nur die Lage des Tages
            if(today!="")lage++;  // ↳ Morgen mit Wetterlage
            if(expectNews){  // ↳ Tag mit Nachricht
                Check(lines.IndexOf(news)==taken&&lines.Count==taken+1+core-(taken+core<4?0:1),at+" · Nachricht verdrängt eine Meldung oder steht falsch");  // ↳ Unter Kopfzeilen und Termin
                shown++;if(first=="")first=news;  // ↳ Zählt und merkt die erste
                if(row.Weather==today&&today!=""){situation++;if(firstSituation=="")firstSituation=news;}  // ↳ Nachricht zur Lage im Talboten
                if(row.Weather=="*"){  // ↳ Nachricht ohne Wetter
                    if(!seen.TryGetValue((v.F.Year,v.F.Season),out var set))seen[(v.F.Year,v.F.Season)]=set=[];  // ↳ Nachrichten dieser Jahreszeit
                    Check(set.Add(news),at+" · Wiederholung in der Jahreszeit: "+news);  // ↳ Keine Wiederholung ohne Wetter
                }  // ↳ Ende der Nachricht ohne Wetter
            }  // ↳ Ende des Tags mit Nachricht
            if(v.F.World.News.Count>=2){  // ↳ Platzprobe mit allen Meldungen des Kerns
                var keep=v.F.World.News.ToList();  // ↳ Echte Meldungen des Morgens
                string price=keep[0],weather=keep[^1];bool gave=false;  // ↳ Preis vorn, Wetter hinten
                foreach(var full in (List<string>[])[[price,Kitchen,harvest,weather],[price,harvest,weather],[price,Kitchen,weather]]){  // ↳ Mit und ohne Küche und Ernte
                    v.F.World.News.Clear();v.F.World.News.AddRange(full);  // ↳ Meldungen des Kerns für die Probe
                    var paper=v.Edition().ToList();  // ↳ Ausgabe mit diesen Meldungen
                    bool fits=taken+full.Count-(full.Contains(harvest)?1:0)<4;  // ↳ Platz für die Nachricht
                    var kept=Trim(full,4-taken-(fits?1:0));  // ↳ Meldungen, die nach der Regel bleiben
                    Check(paper.Take(taken).SequenceEqual(lines.Take(taken))&&paper[^1]==lines[^1]&&paper.Contains(news)==fits&&  // ↳ Kopfzeilen vorn, Wetter hinten, Nachricht genau bei Platz
                        paper.Count==taken+(fits?1:0)+kept.Count&&paper.Contains(Kitchen)==kept.Contains(Kitchen)&&paper.Contains(harvest)==kept.Contains(harvest),  // ↳ Küche und Ernte wie nach der Regel
                        at+" · Platzprobe: "+string.Join(" | ",paper));  // ↳ Fehlermeldung mit Ausgabe
                    Check(!fits||paper.Contains(Kitchen)==full.Contains(Kitchen),at+" · Nachricht verdrängt die Hofküche: "+string.Join(" | ",paper));  // ↳ Die Hofküche weicht nie der Nachricht
                    if(fits&&full.Contains(harvest)&&!paper.Contains(harvest))gave=true;  // ↳ Die Erntezeile weicht der Nachricht
                }  // ↳ Ende der Platzproben
                if(gave)yielded++;  // ↳ Zählt Morgen, nicht Proben
                v.F.World.News.Clear();v.F.World.News.AddRange(keep);  // ↳ Echte Meldungen zurück
                Check(v.Edition().SequenceEqual(lines),at+" · Ausgabe nach der Platzprobe anders");  // ↳ Nichts bleibt zurück
            }  // ↳ Ende der Platzprobe
            if(i%20==0){  // ↳ Stichproben zu Lesen und Laden
                var before=ValleyStore.Encode(v);int draws=v.F.World.Draws;  // ↳ Spielstand und Zufallszüge vorher
                _=v.Edition().ToList();_=v.VillageNews();_=v.NewsSituation;  // ↳ Alles lesen
                Check(ValleyStore.Encode(v).SequenceEqual(before)&&v.F.World.Draws==draws,at+" · Lesen ändert den Spielstand");  // ↳ Keine Buchung, kein Zug
                var copy=Reload(v);  // ↳ Gespeichert und geladen
                Check(copy.VillageNews()==news&&copy.Edition().SequenceEqual(lines),at+" · Ausgabe nach dem Laden anders");  // ↳ Gleiche Zeilen
            }  // ↳ Ende der Stichprobe
        }  // ↳ Ende der Tage
        Check(shown>=days/5,$"zu selten im Talboten: {shown} von {days}");  // ↳ Regelmäßig zu sehen, auch wenn Wetterlage und Termine oft zwei Zeilen belegen
        Check(lage>0&&situation>0,$"keine Nachricht zur Wetterlage im Talboten: {situation} an {lage} Morgen mit Lage");  // ↳ Der Probehof erlebt Frost und Trockenheit
        Check(yielded>0,"die Erntezeile weicht nie");  // ↳ Die Platzprobe erreicht den neuen Fall
        Check(years>0,"Jahresvergleich nie im Talboten des Probehofs");  // ↳ Die Zeile erscheint in der ersten Woche von Jahr 2.
        return (days,shown,first,lage,situation,firstSituation,yielded,years,crowded);  // ↳ Belege für die Marker
    }  // ↳ Ende von Paper
}  // ↳ Ende von NewsTests
