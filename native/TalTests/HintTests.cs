using System.Text;  // ↳ Vereinheitlicht Sätze vor der Wortsperre
using System.Text.RegularExpressions;  // ↳ Wortregeln und gesperrte Wörter der Inhaltsdaten
using Bloom;  // ↳ Ergebnisse des Kerns
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu

// BP-137.03 · Wechselnde Sätze der täglichen Hinweise. Die Probe prüft die Zeilen der sechs Hinweise in Warnungen.psv
// (ganze Sätze, Platzhalter für Zahl und Name, Einzahl neben Mehrzahl, jede Zeile nur mit Wörtern, die in jeder Lage
// stimmen, kein Fürwort für Personen), den bisherigen Wortlaut als erste Zeile, die Mischung je Weltzahl und Hinweis,
// die Hofpost auf gespielten Höfen mit Wasser an drei Morgen in Einzahl und Mehrzahl, Erntereife, Ware am letzten Tag
// und verdorbener Ware, zwei Schichten am selben Morgen mit verschiedenen Sätzen samt Schichtende, denselben Text über
// den Tag, Speichern und Laden und dass das Lesen nichts bucht und keinen Zufallszug verbraucht. Ob jeder Hinweis in die
// zwei Zeilen von Karte und Hofpost passt, misst die Clientprobe --tal-hinweise. Kurzlauf: Tal.Tests --hinweise.
public static class HintTests  // ↳ Bündelt die Proben zu den wechselnden Sätzen der Hinweise
{  // ↳ Beginn von HintTests
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Hinweise · "+detail);}  // ↳ Bricht mit der Kennung dieser Probe ab
    static void Yes(Result r)=>Check(r.Ok,r.Message);  // ↳ Der Befehl muss angenommen sein
    static void Done(Valley v){for(int i=0;v.Busy||v.Player.Next!=null||v.Helper.Next!=null;i++){Check(i<4000,"Arbeit endet nicht");v.Advance(1/Valley.ClockRate);}}  // ↳ Wartet in Schritten von einer Spielminute
    static void Until(Valley v,Func<bool> done,string what){for(int i=0;i<1440&&!done();i++)v.Advance(1/Valley.ClockRate);Check(done(),what);}  // ↳ Höchstens einen Spieltag in Spielminuten
    static void Night(Valley v,string sky){v.F.Forecast=sky;Yes(v.Finish());v.Observe();}  // ↳ Tageswechsel mit vorgegebenem Wetter und Hofpost am Morgen
    // Heutige Meldung dieses Wegs, null ohne Meldung.
    static Bulletin? Today(Valley v,string path)=>v.Notices.FirstOrDefault(n=>n.Day==v.F.Day&&n.Path==path);  // ↳ Neueste zuerst
    // Neues Beet mit Radieschen an einer freien Stelle, mit Saat aus dem Haus.
    static void Sow(Valley v){var at=v.BedSpot()!.Value;Yes(v.Order("hoe",at));Done(v);Yes(v.Order("sow",at,"radish"));Done(v);}  // ↳ Hacken und Säen über die Befehle des Spiels

    // Wörter je Hinweis: Ein Satz braucht eines der Pflichtwörter und keines der gesperrten. So sagt er nur, was in jeder
    // Lage stimmt: Erntereife nennt keine Kultur, Wasser kein Wetter und keinen Brunnen, die Frist nicht noch einmal
    // „heute“, der Verderb keinen Ort, die Schicht keine Tageszeit und keine Stimmung der Person.
    static readonly Dictionary<string,(string[] Need,string[] Never)> Words=new(){  // ↳ Wortregeln der sechs Hinweise
        ["reif"]=(["ernte","Ernte","reif","Reif"],["Sonne","Regen","Morgen","Abend","Nacht","Gemüse","Obst","Blume","Frucht","Früchte","Korb","Lager","Wasser","faul","verderb","verdorben"]),  // ↳ Mehr Beete sind erntereif
        ["durst"]=(["Wasser","trocken","trockn","Gieß","gegossen","durstig","Feucht"],["Sonne","Hitze","heiß","Sommer","Winter","Regen","Brunnen","Kanne","welk","verdorr","vertrock","Morgen","Abend","Nacht","Pflanze","Saat"]),  // ↳ Beete brauchen Wasser
        ["frist"]=(["Stück"],["heute","verbrauch","verkauf","verdorben","Nacht","Abend","Gemüse","Obst","Eier","Milch","Kühl","Lager"]),  // ↳ Ware am letzten Tag, der Kopf sagt schon „Heute“
        ["verdorben"]=(["verdorben","Verderb","verloren","Verlust"],["Nacht","Vorrat","Lager","Kühl","Hitze","Sonne","Gemüse","Obst","Eier","Milch","Küche","Nest","Kompost","weggeworfen"]),  // ↳ Verderb im Haus, in der Küche oder im Nest
        ["schichtbeginn"]=(["{bis} Uhr"],["pünktlich","früh","Morgen","Abend","Nacht","heute","gelaunt","müde","gern"]),  // ↳ Beginn zu jeder Uhrzeit, auch verspätet
        ["schichtende"]=(["{name}"],["heute","Morgen","Abend","Nacht","alles","erledigt","müde","Lohn"]),  // ↳ Ende zur geplanten Zeit oder vorzeitig
    };  // ↳ Ende von Words
    // Fürwörter für Personen. Namen können Frauen und Männer tragen, die Sätze nennen deshalb immer den Namen.
    static readonly string[] Pronouns=["er","sie","ihr","ihre","ihrer","ihren","sein","seine","seiner","seinen","ihm","ihn"];  // ↳ Ganze Wörter
    // Verbformen der Mehrzahl. Im Satz für genau eins steht keine davon.
    static readonly string[] Plural=["sind","haben","erreichen","gehen","dürfen","halten","stehen","können","warten","brauchen","sollten","könnten","tragen","laufen","fehlen"];  // ↳ Ganze Wörter
    // Der Wortlaut bis BP-137.03 mit Zahl, Name, Uhrzeit und Lohn. Die erste Zeile jedes Hinweises ergibt ihn wieder, nur
    // der Schichtbeginn trennt den Lohn jetzt mit einem Punkt statt mit „ · “ ab.
    static readonly (string Kind,int N,string Text)[] Before=[  // ↳ Wortlaut bis BP-137.03
        ("reif",3,"3 Beete sind erntereif. Prüfe den freien Lagerplatz."),("reif",1,"1 Beet ist erntereif. Prüfe den freien Lagerplatz."),  // ↳ Guidance
        ("durst",3,"3 Beete brauchen Wasser. Prüfe die Gießmenge."),("durst",1,"1 Beet braucht Wasser. Prüfe die Gießmenge."),  // ↳ Guidance
        ("frist",3,"Heute verbrauchen oder verkaufen · 3 Stück."),("frist",1,"Heute verbrauchen oder verkaufen · 1 Stück."),  // ↳ Guidance
        ("verdorben",3,"3 Stück verdorben. Prüfe Lagerung und Kühlung."),("verdorben",1,"1 Stück verdorben. Prüfe Lagerung und Kühlung."),  // ↳ Guidance
        ("schichtbeginn",0,"Enno Brandt beginnt die Schicht bis 14:00 Uhr. Lohn 36,00 € gebucht."),  // ↳ Roster, bisher „Uhr · Lohn“
        ("schichtende",0,"Enno Brandt hat die Schicht beendet."),  // ↳ CrewWork
    ];  // ↳ Ende von Before

    public static void Run(){  // ↳ Alle Teilprüfungen in fester Reihenfolge
        string counts=Catalogue();  // ↳ Tabelle, Wortregeln und Rahmen
        int orders=Bags();  // ↳ Mischung und Erreichbarkeit
        var (water,ripe,due,spoiled)=Hofpost();  // ↳ Hinweise auf gespielten Höfen
        var (starts,ends)=Shifts();  // ↳ Zwei Schichten am selben Morgen
        int rows=WarningBook.Hints.Sum(f=>WarningBook.Leads(f.Kind).Count);  // ↳ Zeilen aller Hinweise
        Console.WriteLine($"OK HINWEISE · {rows} Zeilen für {WarningBook.Hints.Count()} Hinweise ({counts}), Einzahl neben Mehrzahl, erster Satz wie bisher, "+  // ↳ Marker der Kernprobe
            $"jede Zeile an erster Stelle erreichbar, {orders} verschiedene Folgen auf 200 Höfen, Wasser an drei Morgen erst zu einem, dann zu zwei Beeten „{string.Join("“, „",water)}“, "+  // ↳ Mit Belegen aus dem Lauf
            $"Ernte „{ripe}“, letzter Tag „{due}“, Verderb „{spoiled}“, zwei Schichten am selben Morgen „{string.Join("“, „",starts)}“ und Schichtende „{string.Join("“, „",ends)}“, "+  // ↳ Sätze aus dem Lauf
            "derselbe Text über den Tag, gleich nach dem Laden, ohne Zufallszug und Buchung");  // ↳ Ende des Markers
    }  // ↳ Ende von Run

    static bool Starts(string text,string word)=>Regex.IsMatch(text,@"\b"+Regex.Escape(word),RegexOptions.IgnoreCase|RegexOptions.CultureInvariant);  // ↳ Wortanfang, wie in WarningTests
    static bool Word(string text,string word)=>Regex.IsMatch(text,@"\b"+Regex.Escape(word)+@"\b",RegexOptions.IgnoreCase|RegexOptions.CultureInvariant);  // ↳ Ganzes Wort, „er“ trifft nicht „erreicht“

    // Tabelle: Rahmen in fester Folge hinter den Warnungen, Wortregeln, Einzahl, Namen der Haushalte und der bisherige Wortlaut.
    static string Catalogue(){  // ↳ Prüft die Tabelle ohne Spiel
        var v=Valley.NewFarm(263,"Probe",false);  // ↳ Neuer Hof mit den Namen der Dorfleute
        using var stream=typeof(Valley).Assembly.GetManifestResourceStream("Policy.Blocked")!;  // ↳ Gesperrte Wörter der Inhaltsdaten
        var blocked=new Regex(new StreamReader(stream).ReadToEnd().Trim(),RegexOptions.CultureInvariant|RegexOptions.IgnoreCase);  // ↳ Dieselbe Regel wie für die Inhaltsdaten
        string[] names=[..Enumerable.Range(2,4).Select(id=>v.S.People[id].Name.Split(' ')[0])];  // ↳ Vornamen der vier Haushalte
        Check(WarningBook.Hints.Select(f=>f.Kind).SequenceEqual(Words.Keys)&&WarningBook.Frames.SkipWhile(f=>!f.Hint).All(f=>f.Hint),"sechs Hinweise hinter den Warnungen");  // ↳ Neue Rahmen am Ende lassen die Mischungen der Warnungen gleich
        foreach(var f in WarningBook.Hints){  // ↳ Jeder Hinweis
            var (need,never)=Words[f.Kind];  // ↳ Wortregel des Hinweises
            Check(WarningBook.Leads(f.Kind).Count>=WarningBook.Fewest,"zu wenige Sätze · "+f.Kind);  // ↳ Mindestzahl je Hinweis
            foreach(var r in WarningBook.Leads(f.Kind))foreach(string text in f.Count?new[]{r.Text,r.One}:[r.Text]){  // ↳ Beide Sätze einer Zeile
                Check(need.Any(w=>text.Contains(w,StringComparison.Ordinal)),$"{f.Kind} ohne Pflichtwort · {text}");  // ↳ Sagt, worum es geht
                Check(never.All(w=>!Starts(text,w)),$"{f.Kind} mit gesperrtem Wort · {text}");  // ↳ Stimmt in jeder Lage
                Check(names.All(n=>!Starts(text,n)),"nennt einen Haushalt · "+text);  // ↳ Keine Namen aus dem Dorf
                Check(!blocked.IsMatch(text.Normalize(NormalizationForm.FormKC)),"gesperrtes Wort · "+text);  // ↳ Wie alle Inhaltsdaten
                Check(!f.Marks.Contains("name")||Pronouns.All(p=>!Word(text,p)),"Fürwort für eine Person · "+text);  // ↳ Immer der Name
                string full=f.Count?WarningBook.Compose(f.Kind,text,("n","3")):WarningBook.Compose(f.Kind,text,("name","Enno Brandt"),("bis","14:00"),("lohn","36,00 €"));  // ↳ Ganzer Text mit Beispielwerten
                Check(!full.Contains("..",StringComparison.Ordinal)&&!full.Contains(" .",StringComparison.Ordinal),"doppelter Punkt · "+full);  // ↳ Satz und Anweisung sauber getrennt
            }  // ↳ Ende der Sätze
            if(f.Count)foreach(var r in WarningBook.Leads(f.Kind)){  // ↳ Einzahl neben Mehrzahl
                Check(Plural.All(p=>!Word(r.One,p))&&!Regex.IsMatch(r.One,@"\bBeete"),$"{f.Kind} Mehrzahl im Satz für eins · {r.One}");  // ↳ Weder „Beete“ noch Verben der Mehrzahl
                Check(!r.Text.Contains("Beet")||Regex.IsMatch(r.Text,@"\bBeete"),$"{f.Kind} Einzahl im Satz für mehrere · {r.Text}");  // ↳ „Beete“ oder „Beeten“
            }  // ↳ Ende der Einzahl
        }  // ↳ Ende der Hinweise
        foreach(var (kind,n,text) in Before){  // ↳ Bisheriger Wortlaut je Hinweis
            var first=WarningBook.Leads(kind)[0];  // ↳ Erste Zeile der Tabelle
            string made=WarningBook.Frame(kind).Count?WarningBook.Compose(kind,n==1?first.One:first.Text,("n",$"{n}")):  // ↳ Mit Zahl
                WarningBook.Compose(kind,first.Text,("name","Enno Brandt"),("bis","14:00"),("lohn","36,00 €"));  // ↳ Mit Name, Uhrzeit und Lohn
            Check(made==text,$"erste Zeile weicht vom bisherigen Text ab · {made} · {text}");  // ↳ Der bekannte Satz bleibt in der Folge
        }  // ↳ Ende des Wortlauts
        bool refused=false;try{WarningBook.Compose("reif",WarningBook.Leads("reif")[1].Text);}catch(ArgumentException){refused=true;}  // ↳ Zahl vergessen
        Check(refused,"Platzhalter ohne Wert wird abgelehnt");  // ↳ Kein halber Text in der Hofpost
        return string.Join(", ",WarningBook.Hints.Select(f=>$"{f.Kind} {WarningBook.Leads(f.Kind).Count}"));  // ↳ Zahl je Hinweis für die Ergebniszeile
    }  // ↳ Ende von Catalogue

    // Mischung: Jede Folge enthält jede Zeile genau einmal, jede kommt auf einem der Höfe an erster Stelle, die Höfe haben
    // verschiedene Folgen, und die Folge hängt nur von der Weltzahl ab.
    static int Bags(){  // ↳ Prüft die Folgen auf 200 Weltzahlen
        int orders=int.MaxValue;  // ↳ Wenigste verschiedene Folgen über alle Hinweise
        foreach(var f in WarningBook.Hints){  // ↳ Jeder Hinweis
            var rows=WarningBook.Leads(f.Kind).Select(r=>r.Text).ToHashSet();  // ↳ Alle Zeilen dieses Hinweises
            HashSet<string> first=[],seen=[];  // ↳ Erste Stellen und ganze Folgen
            for(uint seed=1;seed<=200;seed++){  // ↳ 200 Höfe
                var bag=Valley.WarningBag(seed,f.Kind);  // ↳ Folge dieses Hofs
                Check(bag.Length==rows.Count&&bag.Select(r=>r.Text).ToHashSet().SetEquals(rows),$"Folge {f.Kind} auf Hof {seed}");  // ↳ Jede Zeile genau einmal
                Check(bag.Select(r=>r.Text).SequenceEqual(Valley.WarningBag(seed,f.Kind).Select(r=>r.Text)),"Folge nicht fest · "+f.Kind);  // ↳ Dieselbe Weltzahl, dieselbe Folge
                first.Add(bag[0].Text);seen.Add(string.Join("|",bag.Select(r=>r.Text)));  // ↳ Erste Stelle und Folge merken
            }  // ↳ Ende der Höfe
            Check(first.SetEquals(rows),$"{f.Kind}: {rows.Count-first.Count} Zeilen nie an erster Stelle");  // ↳ Jede Zeile erreichbar
            Check(seen.Count>=190,$"{f.Kind}: nur {seen.Count} verschiedene Folgen");  // ↳ Höfe unterscheiden sich
            orders=Math.Min(orders,seen.Count);  // ↳ Für die Ergebniszeile
        }  // ↳ Ende der Hinweise
        return orders;  // ↳ Wenigste verschiedene Folgen
    }  // ↳ Ende von Bags

    // Hofpost auf gespielten Höfen. Erster Hof: ein trockenes Beet, dann zwei, an drei Morgen je ein Wasserhinweis mit
    // dem Satz des Tages, zuerst in der Einzahl. Zweiter Hof: zwei reife Beete, Ernte, letzter Tag und Verderb.
    static (string[] water,string ripe,string due,string spoiled) Hofpost(){  // ↳ Spielt die vier Hinweise mit Zahl
        var v=Valley.Create(61);v.F.Seeds["radish"]=8;Sow(v);  // ↳ Saat im Haus und ein Beet mit Radieschen
        v.BeginObserving();  // ↳ Hofpost ab hier
        List<string> water=[];List<WarningRow> rows=[];  // ↳ Texte und Zeilen der drei Morgen
        for(int day=0;day<3;day++){  // ↳ Drei Morgen nacheinander
            if(day==1)Sow(v);  // ↳ Am zweiten Tag ein zweites Beet
            foreach(var t in v.F.Tiles)t.Soil.Moisture=10;  // ↳ Trockene Erde vor der Nacht
            Night(v,"sun");  // ↳ Tag ohne Niederschlag
            int dry=v.F.Tiles.Count(t=>v.S.Water.Need(t)>0);  // ↳ Durstige Beete am Morgen
            var row=v.WarningRowToday("durst");  // ↳ Zeile des Tages
            Check(row==Valley.WarningBag(v.S.Seed,"durst")[(v.F.Day-1)%WarningBook.Leads("durst").Count]&&dry==(day==0?1:2),$"Tag {v.F.Day} · {dry} durstige Beete");  // ↳ Stelle nach dem Tag, erst eins, dann zwei
            Check(Today(v,"water") is {Kind:BulletinKind.Supply} note&&note.Text==v.CountText("durst",dry)&&  // ↳ Satz des Tages mit der Zahl
                note.Text.StartsWith((dry==1?row.One:row.Text).Replace("{n}",$"{dry}"),StringComparison.Ordinal)&&note.Text.EndsWith(" Prüfe die Gießmenge.",StringComparison.Ordinal),  // ↳ Einzahl am ersten Morgen, Anweisung wie bisher
                $"Tag {v.F.Day} · Wasser · {Today(v,"water")?.Text}");  // ↳ Mit dem gemeldeten Text
            water.Add(Today(v,"water")!.Text);rows.Add(row);  // ↳ Für die Ergebniszeile
        }  // ↳ Ende der Morgen
        Check(rows.Distinct().Count()==3,"drei Morgen, drei Zeilen · "+string.Join(" | ",water));  // ↳ Wechsel von Tag zu Tag
        string morning=v.CountText("durst",2);v.Advance(120/Valley.ClockRate);v.Observe();  // ↳ Zwei Spielstunden später
        Check(v.CountText("durst",2)==morning,"derselbe Text über den Tag");  // ↳ Die Hofpost fasst gleiche Meldungen weiter zusammen
        int draws=v.F.World.Draws;var bytes=ValleyStore.Encode(v);  // ↳ Zufallszüge und Spielstand vor dem Lesen
        var texts=WarningBook.Hints.Where(f=>f.Count).Select(f=>v.CountText(f.Kind,3)+v.CountText(f.Kind,1)).ToArray();  // ↳ Alle Hinweise mit Zahl lesen
        Check(draws==v.F.World.Draws&&bytes.SequenceEqual(ValleyStore.Encode(v)),"Lesen bucht nichts und zieht nichts");  // ↳ Weder Buchung noch Zufallszug
        var copy=ValleyStore.Decode(bytes);  // ↳ Geladener Hof
        Check(WarningBook.Hints.Where(f=>f.Count).Select(f=>copy.CountText(f.Kind,3)+copy.CountText(f.Kind,1)).SequenceEqual(texts),"gleich nach dem Laden");  // ↳ Alles folgt aus Weltzahl und Tag

        var h=Valley.Create(29);h.F.Seeds["radish"]=8;Sow(h);Sow(h);  // ↳ Frischer Hof mit zwei Beeten für Ernte, Frist und Verderb
        h.BeginObserving();  // ↳ Hofpost ab hier
        foreach(var t in h.F.Tiles){t.Age=t.Definition.Days-1;t.Soil.Moisture=100;}  // ↳ Eine Nacht vor der Reife, feucht genug
        Night(h,"sun");  // ↳ Über Nacht reifen beide Beete
        Check(h.F.Tiles.Count(t=>t.Ready)==2&&Today(h,"harvest") is {Kind:BulletinKind.Harvest} harvest&&harvest.Text==h.CountText("reif",2)&&  // ↳ Satz des Tages mit der Zahl
            harvest.Text.EndsWith(" Prüfe den freien Lagerplatz.",StringComparison.Ordinal),"Erntereife · "+Today(h,"harvest")?.Text);  // ↳ Anweisung wie bisher
        string ripe=Today(h,"harvest")!.Text;  // ↳ Für die Ergebniszeile
        foreach(var t in h.F.Tiles.ToArray()){Yes(h.Order("harvest",h.By(t.Id)!.At));Done(h);}  // ↳ Beide Beete ernten
        Check(h.S.Lots.Any(l=>l.K=="radish"),"Ernte im Lager");  // ↳ Ware mit Haltbarkeit
        string due="",spoiled="";  // ↳ Texte zu Frist und Verderb
        for(int n=0;n<12&&(due==""||spoiled=="");n++){  // ↳ Nächte bis zum letzten Tag und zum Verderb
            int before=h.S.Spoiled;  // ↳ Verderb vor der Nacht
            Night(h,"sun");  // ↳ Tag ohne Niederschlag
            int last=h.S.Lots.Where(l=>l.Until==h.F.Day).Sum(l=>l.N);  // ↳ Ware am letzten Tag
            if(due==""&&last>0){  // ↳ Erster Morgen mit Ware am letzten Tag
                Check(Today(h,"stock") is {Kind:BulletinKind.Market} note&&note.Text==h.CountText("frist",last)&&note.Text.StartsWith("Heute verbrauchen oder verkaufen · ",StringComparison.Ordinal),  // ↳ Kopf wie bisher
                    $"Tag {h.F.Day} · letzter Tag · {Today(h,"stock")?.Text} · {last} Stück");due=Today(h,"stock")!.Text;  // ↳ Satz des Tages mit der Zahl
            }  // ↳ Ende des letzten Tags
            if(spoiled==""&&h.S.Spoiled>before){  // ↳ Erster Morgen nach Verderb
                Check(Today(h,"cool") is {Kind:BulletinKind.Supply} note&&note.Text==h.CountText("verdorben",h.S.Spoiled-before)&&note.Text.EndsWith(" Prüfe Lagerung und Kühlung.",StringComparison.Ordinal),  // ↳ Nur die neu verdorbene Ware
                    $"Tag {h.F.Day} · Verderb · {Today(h,"cool")?.Text} · {h.S.Spoiled-before} Stück");spoiled=Today(h,"cool")!.Text;  // ↳ Anweisung wie bisher
            }  // ↳ Ende des Verderbs
        }  // ↳ Ende der Nächte
        Check(due!=""&&spoiled!="","Frist und Verderb ohne Meldung");  // ↳ Beide Hinweise melden sich
        return ([..water],ripe,due,spoiled);  // ↳ Belege für die Ergebniszeile, der erste Morgen in der Einzahl
    }  // ↳ Ende von Hofpost

    // Zwei Aushilfen beginnen zur selben Minute: Beide Meldungen nennen Name, Schichtende und Lohn mit verschiedenen
    // Sätzen, weil jede Person ihre eigene Stelle in der Folge hat. Am Ende melden beide das Schichtende.
    static (string[] starts,string[] ends) Shifts(){  // ↳ Spielt Schichtbeginn und Schichtende
        var v=Valley.Create(263);v.F.Money=300;  // ↳ Genug Geld für zwei Löhne
        Yes(v.Engage("tomke",Contract.Aushilfe));Yes(v.Engage("enno",Contract.Aushilfe));  // ↳ Erste und zweite Bewerbung in Personal.psv
        int start=(int)Math.Ceiling(v.F.Minutes/5)*5+10;  // ↳ Freie Schicht in wenigen Spielminuten
        Yes(v.BookShift("tomke",v.F.Day,start,120));Yes(v.BookShift("enno",v.F.Day,start,120));  // ↳ Gleicher Beginn, kürzeste Dauer von zwei Stunden
        var people=new[]{v.Employee("tomke")!,v.Employee("enno")!};  // ↳ Beide Personen
        Until(v,()=>people.All(w=>v.Employee(w.Key)!.OnDuty),"beide Schichten beginnen");  // ↳ In Spielminuten bis zum Beginn
        var starts=new string[2];  // ↳ Texte der beiden Meldungen
        for(int i=0;i<2;i++){  // ↳ Jede Person
            var w=v.Employee(people[i].Key)!;  // ↳ Person im Dienst
            starts[i]=v.ShiftText("schichtbeginn",w,("bis",Valley.Clock(start+120)),("lohn",Euro.Show(Valley.ShiftWage(w.Rate,120))));  // ↳ Satz des Tages mit Name, Ende und Lohn
            Check(starts[i].Contains(w.Name,StringComparison.Ordinal)&&v.Notices.Any(n=>n.Text==starts[i]&&n.Kind==BulletinKind.Farm&&n.Path=="crew"&&n.Minutes==start),"Schichtbeginn · "+starts[i]);  // ↳ Zur gebuchten Minute
        }  // ↳ Ende der Personen
        Check(starts[0]!=starts[1]&&v.WarningRowToday("schichtbeginn",0).Text!=v.WarningRowToday("schichtbeginn",1).Text,"zwei Personen, zwei Sätze");  // ↳ Eigene Stelle je Person
        var copy=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Geladener Hof
        Check(people.All(w=>copy.ShiftText("schichtende",copy.Employee(w.Key)!)==v.ShiftText("schichtende",v.Employee(w.Key)!)),"Schichtsätze gleich nach dem Laden");  // ↳ Folgt aus Weltzahl, Tag und Person
        Until(v,()=>people.All(w=>!v.Employee(w.Key)!.OnDuty),"beide Schichten enden");  // ↳ In Spielminuten bis zum Schichtende
        string[] ends=[..people.Select(w=>v.ShiftText("schichtende",v.Employee(w.Key)!))];  // ↳ Erwartete Sätze zum Schichtende
        Check(ends.All(e=>v.Notices.Any(n=>n.Text==e&&n.Path=="crew"&&n.Kind==BulletinKind.Farm))&&ends[0]!=ends[1],"Schichtende · "+string.Join(" | ",ends));  // ↳ Beide mit Namen und verschiedenen Sätzen
        return (starts,ends);  // ↳ Belege für die Ergebniszeile
    }  // ↳ Ende von Shifts
}  // ↳ Ende von HintTests
