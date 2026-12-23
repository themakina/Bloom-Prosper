using System.Text;  // ↳ Vereinheitlicht Sätze vor der Wortsperre
using System.Text.RegularExpressions;  // ↳ Gesperrte Wörter der Inhaltsdaten
using Bloom;  // ↳ Ergebnisse des Kerns
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu

// BP-088.08 · Anlass und Festprogramm im Dorfkalender. Die Probe prüft die Tabelle Dorfkalender.psv (ganze Sätze ohne
// Dorfleute, Betreiber, Schau, Dorfprojekte, gesperrte Wörter und fremde Termine, jede Art nennt nur ihren eigenen
// Schmuck), die Mischung (feste Folge je Weltzahl, Vorrang des laufenden Jahres, keine Wiederholung in einer Jahreszeit
// von sieben oder vierzehn Tagen, jede Zeile erreichbar), Markttag und Wanderhändler mit Hofpost am Vortag und am ersten
// Tag, den Wanderhändler im zweiten Jahr, das Frühlingsfest mit zwei Programmpunkten am Vorabend und am Schautag, das Fest
// im zweiten Jahr, Speichern und Laden und dass das Lesen nichts bucht. Kurzlauf: Tal.Tests --dorfkalender.
public static class CalendarTests  // ↳ Bündelt die Proben zu Anlass und Festprogramm
{  // ↳ Beginn von CalendarTests
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Dorfkalender · "+detail);}  // ↳ Bricht mit der Kennung dieser Probe ab
    static void Yes(Result r)=>Check(r.Ok,r.Message);  // ↳ Der Befehl muss angenommen sein
    static Bulletin[] Notes(Valley v,string start)=>v.Notices.Where(n=>n.Day==v.F.Day&&n.Text.StartsWith(start,StringComparison.Ordinal)).ToArray();  // ↳ Heutige Meldungen mit diesem Anfang
    static void Night(Valley v){Yes(v.Finish());v.Observe();}  // ↳ Tageswechsel mit Hofpost am Morgen
    static void Until(Valley v,int day){while(v.F.Day<day)Night(v);}  // ↳ Spielt bis zum Morgen des Tages
    const string Guests=" Gäste von auswärts bringen den Haushalten mehr Lohn.";  // ↳ Schluss jeder Hofpost zu Markttag und Wanderhändler

    // Schmuck und Ort im Bild je Art: Ein Satz darf nur das eigene Mittelstück nennen, sonst widerspräche er dem Dorfplatz.
    static readonly Dictionary<string,string[]> Scene=new(){  // ↳ Wörter des Schmucks wie in EventCatalog und FestivalDress
        ["markttag"]=["Marktstände","Markise"],["haendler"]=["Planwagen"],["fruehlingsfest"]=["Maibaum"],  // ↳ Stände, Wagen und Maibaum
        ["sommerfest"]=["Lampion"],["erntedankfest"]=["Erntekrone","Kürbis"],["lichtermarkt"]=["Tanne"],  // ↳ Mast, Krone und Tanne
    };  // ↳ Ende von Scene
    // Wörter, die kein Satz nennen darf: Schau und Dorfprojekte haben eigene Meldungen, die Festtafel und die Girlanden gibt
    // es nicht bei jeder Form des Fests, die Betreiber der Betriebe sprechen in ihren Anfragen selbst.
    static readonly string[] Banned=["Dorfschau","Dorfprojekt","Terrasse","Markthütte","Blumenschmuck","Angelsteg","Händlerplatz",  // ↳ Schau und Bauten der Dorfprojekte
        "Gästezimmer","Tafel","Wimpel","Lichterkette","Girlande","Mila","Emil","Lotte","Johann"];  // ↳ Schmuck einzelner Formen und Betreiber

    public static void Run(){  // ↳ Alle Teilprüfungen in fester Reihenfolge
        var (rows,causes,feasts)=Catalogue();  // ↳ Tabelle und Wortregeln
        var (reached,share,fair,tight)=Bags();  // ↳ Mischung und Erreichbarkeit
        var (first,second,later)=Notices();  // ↳ Hofpost auf einem neuen Hof
        Console.WriteLine($"OK DORFKALENDER · {rows} Sätze, {causes} Anlässe für Markttag und Wanderhändler und {feasts} Programmpunkte für vier Feste, jede Art in jeder ihrer "+  // ↳ Marker der Kernprobe
            $"Jahreszeiten und jedem Jahr bis zum {CalendarBook.LastYear}. mit eigenen Sätzen, alle {reached} Sätze erreichbar, ab dem zweiten Jahr {share} % der sichtbaren Anlässe "+  // ↳ Mit Belegen aus dem Lauf
            $"aus dem laufenden Jahr statt {fair} % ohne Vorrang, keine Wiederholung in Jahreszeiten von 7 und 14 Tagen, bei 28 Tagen in {tight} Fällen möglich, "+  // ↳ Grenze bei langen Jahreszeiten
            $"Markttag „{first}“, zweiter Markttag „{second}“, Wanderhändler im zweiten Jahr „{later}“, Programm am Vorabend und am Schautag verschieden, "+  // ↳ Sätze aus dem Lauf
            "gleich nach dem Laden, ohne Zufallszug und Buchung");  // ↳ Ende des Markers
    }  // ↳ Ende von Run

    // Tabelle: Zahl der Sätze, Abdeckung je Art, Jahreszeit und Jahr, gesperrte Wörter, fremde Termine und fremder Schmuck.
    static (int rows,int causes,int feasts) Catalogue(){  // ↳ Prüft die Tabelle ohne Hof
        var all=CalendarBook.All;  // ↳ Alle Sätze der Tabelle
        var v=Valley.NewFarm(263,"Probe",false);  // ↳ Neuer Hof mit den Namen der Dorfleute
        using var stream=typeof(Valley).Assembly.GetManifestResourceStream("Policy.Blocked")!;  // ↳ Gesperrte Wörter der Inhaltsdaten
        var blocked=new Regex(new StreamReader(stream).ReadToEnd().Trim(),RegexOptions.CultureInvariant|RegexOptions.IgnoreCase);  // ↳ Dieselbe Regel wie für die Inhaltsdaten
        string[] names=[..Enumerable.Range(2,4).Select(id=>v.S.People[id].Name),..ShowBook.Names,..Banned];  // ↳ Haushalte, Schauen und Sperrwörter
        foreach(var r in all){  // ↳ Jeder Satz
            string? hit=names.FirstOrDefault(n=>r.Text.Contains(n,StringComparison.OrdinalIgnoreCase));  // ↳ Erster gesperrter Name im Satz
            Check(hit==null,$"nennt „{hit}“ · {r.Text}");  // ↳ Keine Namen, Schau und Bauten
            Check(!blocked.IsMatch(r.Text.Normalize(NormalizationForm.FormKC)),"gesperrtes Wort · "+r.Text);  // ↳ Wie alle Inhaltsdaten
            Check(Valley.EventCatalog.Where(s=>s.Key!=r.Kind).All(s=>!r.Text.Contains(s.Name,StringComparison.OrdinalIgnoreCase)),"nennt einen anderen Termin · "+r.Text);  // ↳ Nur der eigene Termin
            Check(Scene.Where(x=>x.Key!=r.Kind).SelectMany(x=>x.Value).All(w=>!r.Text.Contains(w,StringComparison.OrdinalIgnoreCase)),"nennt fremden Schmuck · "+r.Text);  // ↳ Passt zum Bild auf dem Platz
            Check(r.Text.Length is >=CalendarBook.Shortest and <=CalendarBook.Longest&&r.Text.EndsWith('.')&&r.Seasons.Length>0,"Satz · "+r.Text);  // ↳ Ganzer Satz in der Länge der Tabelle
        }  // ↳ Ende der Sätze
        foreach(var spec in Valley.EventCatalog)for(int year=1;year<=CalendarBook.LastYear;year++){  // ↳ Jede Art in jedem Jahr
            if(spec.Fixed)Check(all.Count(r=>r.Kind==spec.Key&&r.From==year)==CalendarBook.Programme,$"Programm {spec.Key} im Jahr {year}");  // ↳ Zwei Punkte je Fest und Jahr
            else foreach(int season in spec.Seasons)Check(all.Any(r=>r.Kind==spec.Key&&r.From==year&&r.Seasons.Contains(season)),$"Anlass {spec.Key} im Jahr {year}, Jahreszeit {season}");  // ↳ Eigener Anlass je Jahreszeit
        }  // ↳ Ende der Abdeckung
        Check(Valley.EventCatalog.Where(s=>!s.Fixed).All(s=>all.Any(r=>r.Kind==s.Key&&r.From==1&&r.Text==s.Cause+".")),"Anlass des Katalogs bleibt im ersten Jahr");  // ↳ Der bisherige Satz kommt weiter vor
        int causes=all.Count(r=>!Valley.EventSpec(r.Kind)!.Fixed);  // ↳ Anlässe der wählbaren Arten
        return (all.Count,causes,all.Count-causes);  // ↳ Für die Ergebniszeile
    }  // ↳ Ende von Catalogue

    // Mischung für 64 Weltzahlen bis ins siebte Jahr: feste Folge, jede Zeile genau einmal, genug Anlässe für jede Jahreszeit,
    // jede Zeile an einer sichtbaren Stelle und Vorrang des laufenden Jahres. Sichtbar sind bei vierzehn Tagen so viele
    // Stellen, wie Termine einer Art mit ihrem Abstand hineinpassen, beim Fest die beiden Punkte des Jahres.
    static (int reached,int share,int fair,int tight) Bags(){  // ↳ Liest nur die Tabelle
        var seen=new HashSet<string>();  // ↳ Sätze an sichtbaren Stellen
        long front=0,current=0,candidates=0,fresh=0;int tight=0;  // ↳ Zähler für den Vorrang und die Grenze bei 28 Tagen
        for(uint seed=1;seed<=64;seed++)foreach(var spec in Valley.EventCatalog){  // ↳ Jede Weltzahl und Art
            if(spec.Fixed){  // ↳ Programm eines Fests
                for(int year=1;year<=CalendarBook.LastYear+2;year++){  // ↳ Auch nach dem sechsten Jahr
                    var bag=Valley.ProgrammeBag(seed,spec.Key,year);  // ↳ Punkte des Jahres in fester Folge
                    int expected=year<=CalendarBook.LastYear?CalendarBook.Programme:CalendarBook.All.Count(r=>r.Kind==spec.Key);  // ↳ Zwei Punkte oder alle
                    Check(bag.Length==expected&&bag.Distinct().Count()==bag.Length&&bag.SequenceEqual(Valley.ProgrammeBag(seed,spec.Key,year))&&  // ↳ Jede Zeile einmal, gleiche Folge
                        (year>CalendarBook.LastYear||bag.All(r=>r.From==year)),$"Programm {spec.Key} · {seed} · {year}");  // ↳ Bis zum sechsten Jahr nur das eigene Programm
                    foreach(var r in bag.Take(2))seen.Add(r.Text);  // ↳ Vorabend und Schautag
                }  // ↳ Ende der Jahre
                continue;  // ↳ Nächste Art
            }  // ↳ Ende des Fests
            foreach(int season in spec.Seasons)for(int year=1;year<=CalendarBook.LastYear+2;year++){  // ↳ Wählbare Arten je Jahreszeit und Jahr
                var bag=Valley.CauseBag(seed,spec.Key,year,season);  // ↳ Anlässe in fester Folge
                var rows=CalendarBook.Causes(spec.Key,season,year);  // ↳ Alle Kandidaten
                Check(bag.Length==rows.Count&&bag.Distinct().Count()==bag.Length&&bag.SequenceEqual(Valley.CauseBag(seed,spec.Key,year,season)),$"Folge {spec.Key} · {seed} · {year} · {season}");  // ↳ Jede Zeile einmal, gleiche Folge
                int Slots(int length)=>(length+spec.Gap-1)/spec.Gap;  // ↳ Termine einer Art, die in eine Jahreszeit passen
                Check(bag.Length>=Slots(14)&&bag.Length>=Slots(7),$"Anlass wiederholt sich · {spec.Key} · {year} · {season}");  // ↳ Genug für die üblichen Längen
                if(seed==1&&bag.Length<Slots(28))tight++;  // ↳ Grenze bei 28 Tagen je Jahreszeit
                foreach(var r in bag.Take(Slots(14)))seen.Add(r.Text);  // ↳ Sichtbare Stellen
                if(year is >=2 and <=CalendarBook.LastYear){  // ↳ Vorrang des laufenden Jahres
                    front+=Slots(14);current+=bag.Take(Slots(14)).Count(r=>r.From==year);  // ↳ Anteil an den sichtbaren Stellen
                    candidates+=rows.Count*Slots(14);fresh+=rows.Count(r=>r.From==year)*Slots(14);  // ↳ Anteil ohne Vorrang
                }  // ↳ Ende des Vorrangs
            }  // ↳ Ende der Jahreszeiten
        }  // ↳ Ende der Weltzahlen
        var missing=CalendarBook.All.Where(r=>!seen.Contains(r.Text)).Select(r=>r.Text).ToArray();  // ↳ Nie sichtbare Sätze
        Check(missing.Length==0,"nicht erreichbar · "+string.Join(" | ",missing));  // ↳ Jeder Satz kommt vor
        int share=(int)(100*current/front),fair=(int)(100*fresh/candidates);  // ↳ Gemessener und gleichverteilter Anteil
        Check(share>fair+5,$"Vorrang des laufenden Jahres · {share} % gegen {fair} %");  // ↳ Neue Sätze kommen früher
        int orders=Enumerable.Range(1,64).Select(seed=>string.Join("|",Valley.CauseBag((uint)seed,"markttag",2,0).Select(r=>r.Text))).Distinct().Count();  // ↳ Verschiedene Folgen auf 64 Höfen
        Check(orders>32,"Folge hängt von der Weltzahl ab · "+orders);  // ↳ Zwei Höfe hören meist Verschiedenes
        return (seen.Count,share,fair,tight);  // ↳ Für die Ergebniszeile
    }  // ↳ Ende von Bags

    // Ein neuer Hof: Die Spielleitung plant zwei Markttage und einen Wanderhändler im ersten Frühling und einen Wanderhändler
    // im zweiten. Die Hofpost nennt am Vortag und am ersten Tag denselben Anlass, zwei Markttage derselben Jahreszeit
    // verschiedene. Die Dorfschau nennt am Vorabend und am Schautag verschiedene Programmpunkte des Jahres.
    static (string first,string second,string later) Notices(){  // ↳ Spielt bis zum Frühling des zweiten Jahres
        var v=Valley.NewFarm(7,"Probe",false);v.BeginObserving();  // ↳ Gleiche Weltzahl wie die Probe des Dorfkalenders, dort ohne Regen am Markttag
        Check(v.VillageLife&&v.F.Options.Length==14,"neuer Hof mit Dorfleben");  // ↳ Vierzehn Tage je Jahreszeit
        Yes(v.LeadEvents(true));Yes(v.ScheduleEvent("markttag",5));Yes(v.ScheduleEvent("haendler",7));Yes(v.ScheduleEvent("markttag",11));  // ↳ Wie in VillageEventTests
        string Cause(int day)=>v.EventCause(v.EventOn(day)!);  // ↳ Anlass des Termins an diesem Tag
        string first=Cause(5),trader=Cause(7),second=Cause(11);  // ↳ Anlässe aus der Tabelle
        Check(first==Valley.CauseBag(7,"markttag",1,0)[0].Text&&second==Valley.CauseBag(7,"markttag",1,0)[1].Text&&first!=second&&  // ↳ Stelle 0 und 1 der Folge
            trader==Valley.CauseBag(7,"haendler",1,0)[0].Text,"Anlass nach Stelle in der Jahreszeit · "+first+" | "+second+" | "+trader);  // ↳ Händler mit eigener Folge
        var bytes=ValleyStore.Encode(v);  // ↳ Spielstand vor dem Lesen
        Check(v.FeastProgramme(14).Length>0&&v.EventNotice()==null&&Cause(5)==first&&bytes.SequenceEqual(ValleyStore.Encode(v)),"Lesen bucht nichts");  // ↳ Anlass, Programm und Hofpost lesen nur
        var copy=ValleyStore.Decode(bytes);  // ↳ Geladener Hof
        Check(copy.EventCause(copy.EventOn(5)!)==first&&copy.FeastProgramme(14)==v.FeastProgramme(14),"gleich nach dem Laden");  // ↳ Alles folgt aus dem Spielstand
        void Told(int day,string start,string cause){Until(v,day);Check(Notes(v,start).SingleOrDefault()?.Text.EndsWith(" "+cause+Guests,StringComparison.Ordinal)==true,$"Hofpost an Tag {day} · {start} · {cause}");}  // ↳ Satz vor den Gästen
        Told(4,"Dorfleben · Morgen ist Markttag",first);Told(5,"Dorfleben · Heute ist Markttag",first);  // ↳ Vortag und Tag
        Told(6,"Dorfleben · Morgen kommt der Wanderhändler",trader);Told(7,"Dorfleben · Heute kommt der Wanderhändler",trader);  // ↳ Händler
        Told(10,"Dorfleben · Morgen ist Markttag",second);Told(11,"Dorfleben · Heute ist Markttag",second);  // ↳ Zweiter Markttag mit anderem Anlass
        // Frühjahrsschau: Am Vorabend steht der erste Programmpunkt in der Ankündigung, am Schautag der zweite.
        var programme=Valley.ProgrammeBag(7,"fruehlingsfest",1);  // ↳ Die beiden Punkte des ersten Jahres
        Until(v,13);  // ↳ Vorabend
        Check(Notes(v,"Dorfschau · Morgen ist Frühjahrsschau · ").Single().Text.Contains("Kränzen. "+programme[0].Text,StringComparison.Ordinal)&&v.FeastProgramme(14)==" "+programme[0].Text,"Programm am Vorabend · "+programme[0].Text);  // ↳ Hinter dem Schmuck
        Night(v);  // ↳ Schautag
        Check(Notes(v,"Dorfschau · Heute ist Frühjahrsschau · ").Single().Text.Contains("Kränzen. "+programme[1].Text,StringComparison.Ordinal)&&programme[0]!=programme[1],"Programm am Schautag · "+programme[1].Text);  // ↳ Der andere Punkt
        // Zweites Jahr: Wanderhändler am zweiten Tag des Frühlings und das Frühlingsfest am Ende der Jahreszeit.
        Until(v,44);Yes(v.ScheduleEvent("haendler",58));  // ↳ Höchstens zwei Wochen voraus
        string later=Cause(58);  // ↳ Anlass im zweiten Jahr
        Check(later==Valley.CauseBag(7,"haendler",2,0)[0].Text&&CalendarBook.Causes("haendler",0,2).Any(r=>r.Text==later),"Anlass im zweiten Jahr · "+later);  // ↳ Folge des zweiten Jahres
        Told(57,"Dorfleben · Morgen kommt der Wanderhändler",later);Told(58,"Dorfleben · Heute kommt der Wanderhändler",later);  // ↳ Vortag und Tag
        Until(v,69);var spring=Valley.ProgrammeBag(7,"fruehlingsfest",2);  // ↳ Vorabend des zweiten Frühlingsfests
        Check(spring.All(r=>r.From==2)&&Notes(v,"Dorfschau · Morgen ist Frühjahrsschau · ").Single().Text.Contains(" "+spring[0].Text,StringComparison.Ordinal),"Programm im zweiten Jahr · "+spring[0].Text);  // ↳ Eigenes Programm des Jahres
        return (first,second,later);  // ↳ Für die Ergebniszeile
    }  // ↳ Ende von Notices
}  // ↳ Ende von CalendarTests
