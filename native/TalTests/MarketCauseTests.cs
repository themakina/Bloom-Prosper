using System.Text;  // ↳ Vereinheitlicht Sätze vor der Wortsperre
using System.Text.RegularExpressions;  // ↳ Gesperrte Wörter der Inhaltsdaten
using Bloom;  // ↳ Ergebnisse des Kerns
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu

// BP-066.14 · Wechselnde Anlässe der Marktmeldungen. Die Probe prüft die Tabelle Boersenanlaesse.psv (vierzehn Arten
// mit mindestens acht Sätzen, jeder Betrieb des Dorfs mit eigenen Sätzen, jeder Satz mit einer Ware in der Einzahl und
// einer in der Mehrzahl stimmig, ohne gesperrte Wörter und Namen der Dorfleute, bisherige Sätze vorn), die Folgen (jeder
// Satz genau einmal je Runde, jeder an erster Stelle erreichbar, eigene Folge je Weltzahl und Runde, aufeinanderfolgende
// Zieltage mit verschiedenen Sätzen) und die Börse auf zwei Höfen über je 120 Tage: Jeder Anlass der Auswahl stammt aus
// der Tabelle für seinen Zieltag, die Hofpost nennt ihn mit dem heutigen Kurs, und die Sätze einer Art wechseln. Lesen
// bucht nichts und zieht nichts, Laden ergibt dieselbe Auswahl, und ein Spielstand mit einem bisherigen Satz lädt weiter.
// Ob jeder Satz in Talbote, Fenster und Hofpost passt, misst die Clientprobe. Kurzlauf: Tal.Tests --boersenanlaesse.
public static class MarketCauseTests  // ↳ Bündelt die Proben zu den Anlässen der Marktmeldungen
{  // ↳ Beginn von MarketCauseTests
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Börsenanlässe · "+detail);}  // ↳ Bricht mit der Kennung dieser Probe ab
    // Arten der Tabelle hinter jeder Art einer Marktmeldung, so wie MarketCandidates sie verwendet.
    static readonly Dictionary<string,string[]> Sources=new(){  // ↳ Art der Meldung zu Arten des Anlasses
        ["knapp"]=["knapp"],["angebot"]=["angebot","ernte",MarketCauseBook.Delivery],["saison"]=["auftakt","saisonende"],  // ↳ Überangebot aus Verkäufen, Ernte oder Lieferung
        ["nachfrage"]=["cafe","mill","inn","market","haushalte","stadt"],["erholung"]=["erholung"],["gewinn"]=["gewinn"]};  // ↳ Wünsche der Betriebe, Haushalte oder Stadt
    // Bisherige Sätze, die als erste Zeile ihrer Art bleiben. Die übrigen wurden mit langen Namen im Talboten gekürzt und
    // stehen in kürzerer Fassung vorn.
    static readonly (string Kind,string Text)[] Kept=[("knapp","Ernteausfälle im Tal: Knappheit bei {ware}"),("auftakt","Saisonauftakt: {ware} wieder gefragt"),  // ↳ Wortlaut bis BP-066.14
        ("saisonende","Saisonende: Händler verkaufen {ware} ab"),("mill","Die Mühle kauft {ware} in größeren Mengen"),("haushalte","Haushalte im Tal fragen {ware} nach"),  // ↳ Saison, Mühle und Haushalte
        ("stadt","Händler aus der Stadt fragen {ware} nach"),("erholung","Schnäppchenjäger kaufen {ware}"),("gewinn","Gewinnmitnahmen bei {ware}")];  // ↳ Stadt und Kursstand

    public static void Run(){  // ↳ Alle Teilprüfungen in fester Reihenfolge
        string counts=Catalogue();  // ↳ Tabelle und Wortregeln
        int orders=Bags();  // ↳ Folgen und Erreichbarkeit
        var (started,shown,busiest)=Market();  // ↳ Börse auf zwei Höfen
        Console.WriteLine($"OK BÖRSENANLÄSSE · {MarketCauseBook.All.Count} Sätze in {MarketCauseBook.Kinds.Length} Arten ({counts}), jeder Betrieb mit eigenen Sätzen, "+  // ↳ Marker der Kernprobe
            $"jeder Satz mit Möhre und Heidelbeeren stimmig, bisherige Sätze vorn, jeder Satz an erster Stelle erreichbar, {orders} verschiedene Folgen auf 200 Höfen, "+  // ↳ Tabelle und Folgen
            $"zwei Höfe je 120 Tage mit {started} Marktmeldungen in {shown} verschiedenen Anlässen, jeder aus der Tabelle für seinen Zieltag und in der Hofpost mit Kurs, "+  // ↳ Börse im Spiel
            $"{busiest}, gleich nach dem Laden, ohne Zufallszug und Buchung, Spielstand mit bisherigem Satz lädt");  // ↳ Ende des Markers
    }  // ↳ Ende von Run

    // Ein Wort am Anfang eines Worts im Satz, ohne Rücksicht auf Groß- und Kleinschreibung.
    static bool Starts(string text,string word)=>Regex.IsMatch(text,@"\b"+Regex.Escape(word),RegexOptions.IgnoreCase|RegexOptions.CultureInvariant);  // ↳ „Mila“ trifft „Milas“, nicht „Familie“

    // Tabelle: Arten, Betriebe, Wortregeln, gesperrte Wörter, Namen der Dorfleute und der bisherige Wortlaut.
    static string Catalogue(){  // ↳ Prüft die Tabelle ohne Spiel
        var v=Valley.NewFarm(263,"Probe",false);  // ↳ Neuer Hof mit den Namen der Dorfleute
        using var stream=typeof(Valley).Assembly.GetManifestResourceStream("Policy.Blocked")!;  // ↳ Gesperrte Wörter der Inhaltsdaten
        var blocked=new Regex(new StreamReader(stream).ReadToEnd().Trim(),RegexOptions.CultureInvariant|RegexOptions.IgnoreCase);  // ↳ Dieselbe Regel wie für die Inhaltsdaten
        string[] names=[..Enumerable.Range(2,4).Select(id=>v.S.People[id].Name.Split(' ')[0]),..Valley.Content.Buyers.Values.Select(b=>b.Name)];  // ↳ Vornamen der Haushalte und der Leute in den Betrieben
        Check(Valley.Content.Buyers.Keys.All(MarketCauseBook.Kinds.Contains),"Betrieb ohne eigene Sätze");  // ↳ Sonst spräche ein Betrieb wie die Händler aus der Stadt
        Check(Sources.Values.SelectMany(x=>x).Order().SequenceEqual(MarketCauseBook.Kinds.Order()),"jede Art gehört zu genau einer Art der Meldung");  // ↳ Keine Art ohne Anlass in der Kernregel
        foreach(var r in MarketCauseBook.All){  // ↳ Jeder Satz
            foreach(var ware in new[]{"Möhre","Heidelbeeren"}){  // ↳ Einzahl und Mehrzahl
                string text=MarketCauseBook.Compose(r.Text,ware,"Hof Lindenau");  // ↳ Ganzer Anlass
                Check(MarketTests.Neutral(text,ware)&&!text.Contains('{'),$"{r.Kind} passt nicht zu jeder Ware · {text}");  // ↳ Dieselbe Regel wie für die Börse im Spiel
            }  // ↳ Ende der Waren
            Check(names.All(n=>!Starts(r.Text,n)),"nennt einen Namen aus dem Dorf · "+r.Text);  // ↳ Wie die Anlässe der Anfragen
            Check(!blocked.IsMatch(r.Text.Normalize(NormalizationForm.FormKC)),"gesperrtes Wort · "+r.Text);  // ↳ Wie alle Inhaltsdaten
            Check(r.Text.Length is >=MarketCauseBook.Shortest and <=MarketCauseBook.Longest,"Länge · "+r.Text);  // ↳ Länge der Tabelle
        }  // ↳ Ende der Sätze
        foreach(var (kind,text) in Kept)Check(MarketCauseBook.Rows(kind)[0].Text==text,"bisheriger Satz nicht vorn · "+kind);  // ↳ Wortlaut bis BP-066.14 bleibt im Spiel
        foreach(var kind in MarketCauseBook.Kinds)Check(MarketCauseBook.Rows(kind).Count>=MarketCauseBook.Fewest,"zu wenige Sätze · "+kind);  // ↳ Mindestzahl je Art
        bool refused=false;try{MarketCauseBook.Rows("unbekannt");}catch(ArgumentException){refused=true;}  // ↳ Unbekannte Art
        Check(refused,"unbekannte Art ohne Fehler");  // ↳ Ein Tippfehler im Code fällt sofort auf
        return string.Join(", ",MarketCauseBook.Kinds.Select(k=>$"{k} {MarketCauseBook.Rows(k).Count}"));  // ↳ Zahl je Art für die Ergebniszeile
    }  // ↳ Ende von Catalogue

    // Folgen: Jede Runde enthält jeden Satz genau einmal, jeder kommt auf einem der Höfe an erster Stelle, Höfe und Runden
    // haben verschiedene Folgen, und aufeinanderfolgende Zieltage nehmen verschiedene Sätze.
    static int Bags(){  // ↳ Prüft die Folgen auf 200 Weltzahlen
        int orders=int.MaxValue;  // ↳ Wenigste verschiedene Folgen über alle Arten
        foreach(var kind in MarketCauseBook.Kinds){  // ↳ Jede Art
            var rows=MarketCauseBook.Rows(kind).Select(r=>r.Text).ToHashSet();int n=rows.Count;  // ↳ Alle Sätze dieser Art
            HashSet<string> first=[],seen=[];int renewed=0;  // ↳ Erste Stellen, ganze Folgen und neu gemischte Runden
            for(uint seed=1;seed<=200;seed++){  // ↳ 200 Höfe
                var bag=Valley.MarketCauseBag(seed,kind,0);var next=Valley.MarketCauseBag(seed,kind,1);  // ↳ Erste und zweite Runde dieses Hofs
                Check(bag.Length==n&&bag.Select(r=>r.Text).ToHashSet().SetEquals(rows)&&next.Select(r=>r.Text).ToHashSet().SetEquals(rows),$"Folge {kind} auf Hof {seed}");  // ↳ Jeder Satz genau einmal je Runde
                Check(bag.Select(r=>r.Text).SequenceEqual(Valley.MarketCauseBag(seed,kind,0).Select(r=>r.Text)),"Folge nicht fest · "+kind);  // ↳ Dieselbe Weltzahl, dieselbe Folge
                if(!bag.Select(r=>r.Text).SequenceEqual(next.Select(r=>r.Text)))renewed++;  // ↳ Die zweite Runde mischt neu
                first.Add(bag[0].Text);seen.Add(string.Join("|",bag.Select(r=>r.Text)));  // ↳ Erste Stelle und Folge merken
                var days=Enumerable.Range(1,2*n).Select(d=>Valley.MarketCauseRowOn(seed,kind,d).Text).ToArray();  // ↳ Sätze an den ersten zwei Runden von Zieltagen
                Check(days.Take(n).Distinct().Count()==n&&days.Skip(n).Distinct().Count()==n&&days[0]==bag[0].Text&&days[n]==next[0].Text,$"Zieltage {kind} auf Hof {seed}");  // ↳ Innerhalb einer Runde nie zweimal derselbe Satz
            }  // ↳ Ende der Höfe
            Check(first.SetEquals(rows),$"{kind}: {n-first.Count} Sätze nie an erster Stelle");  // ↳ Jeder Satz erreichbar
            Check(seen.Count>=190&&renewed>=190,$"{kind}: nur {seen.Count} verschiedene Folgen, {renewed} neu gemischte Runden");  // ↳ Höfe und Runden unterscheiden sich
            orders=Math.Min(orders,seen.Count);  // ↳ Für die Ergebniszeile
        }  // ↳ Ende der Arten
        return orders;  // ↳ Wenigste verschiedene Folgen
    }  // ↳ Ende von Bags

    // Art des Anlasses einer Meldung: die Art der Tabelle, deren Satz für den Zieltag mit Ware und Nachbarhof den Anlass
    // ergibt. Leer, wenn kein Satz passt.
    static string Source(Valley v,MarketNews n){  // ↳ Rückweg vom Anlass zur Tabelle
        string ware=Valley.Content.Goods[n.Item].Name;  // ↳ Name der Ware im Spiel
        foreach(var kind in Sources[n.Kind])  // ↳ Mögliche Arten der Tabelle
            foreach(var estate in kind==MarketCauseBook.Delivery?Enumerable.Range(0,3).Select(Valley.EstateName):[""])  // ↳ Bei Lieferungen jeder Nachbarhof
                if(MarketCauseBook.Compose(Valley.MarketCauseRowOn(v.S.Seed,kind,n.Day).Text,ware,estate)==n.Cause)return kind;  // ↳ Satz des Zieltags
        return "";  // ↳ Kein Satz der Tabelle
    }  // ↳ Ende von Source

    // Börse auf zwei Höfen über je 120 Tage: Anlässe aus der Tabelle, Hofpost mit Kurs, Wechsel der Sätze, Laden, Lesen ohne
    // Wirkung und ein Spielstand mit einem Satz von vor BP-066.14.
    static (int Started,int Shown,string Busiest) Market(){  // ↳ Spielt die Börse ohne Spielzüge
        int started=0;HashSet<string> shown=[];Dictionary<string,List<string>> byKind=[];  // ↳ Begonnene Meldungen, verschiedene Anlässe und Rahmen je Art
        bool oldLoaded=false;  // ↳ Spielstand mit bisherigem Satz geprüft
        foreach(uint seed in new uint[]{263,7}){  // ↳ Zwei Höfe
            var v=Valley.NewFarm(seed);  // ↳ Neuer Hof mit Börse
            for(int day=0;day<120;day++){  // ↳ 120 Nächte
                Check(v.Finish().Ok,$"Hof {seed} · Tagesabschluss");  // ↳ Nacht ohne Spielzug
                foreach(var n in v.Tape!.Options.Where(n=>n.Kind!=MarketNews.Calm))  // ↳ Jeder Anlass der Auswahl für morgen
                    Check(Source(v,n)!="",$"Hof {seed} · Tag {v.F.Day} · Anlass nicht aus der Tabelle · {n.Cause}");  // ↳ Satz des Zieltags
                foreach(var n in v.MarketToday.Where(n=>n.Day==v.F.Day)){  // ↳ Heute begonnene Meldungen
                    string kind=Source(v,n);started++;shown.Add(n.Cause);  // ↳ Art und Anlass zählen
                    Check(kind!="",$"Hof {seed} · Tag {v.F.Day} · laufender Anlass nicht aus der Tabelle · {n.Cause}");  // ↳ Auch nach dem Start
                    string frame=Valley.MarketCauseRowOn(v.S.Seed,kind==""?"knapp":kind,n.Day).Text;  // ↳ Zeile der Tabelle für die Wiederholung je Art, ohne Ware und Nachbarhof
                    (byKind.TryGetValue(kind,out var list)?list:byKind[kind]=[]).Add(frame);  // ↳ Rahmen je Art sammeln
                    string post=Valley.MarketPost(n.Cause,v.CourseLevel(n.Item));  // ↳ Hofpost wie am Morgen
                    Check(v.Notices.Any(b=>b.Day==v.F.Day&&b.Kind==BulletinKind.Market&&b.Text==post),$"Hof {seed} · Hofpost · {post}");  // ↳ Anlass und heutiger Kurs, die Ware nur einmal
                }  // ↳ Ende der Meldungen
                if(day==60){  // ↳ Mitten im Lauf
                    int draws=v.F.World.Draws;var bytes=ValleyStore.Encode(v);  // ↳ Zufallszüge und Spielstand vor dem Lesen
                    var ahead=Enumerable.Range(1,10).SelectMany(d=>v.MarketCandidates(v.F.Day+d)).Select(c=>c.News.Cause).ToArray();  // ↳ Zehn Tage Auswahl lesen
                    Check(draws==v.F.World.Draws&&bytes.SequenceEqual(ValleyStore.Encode(v)),$"Hof {seed} · Lesen bucht nichts und zieht nichts");  // ↳ Weder Buchung noch Zufallszug
                    var copy=ValleyStore.Decode(bytes);  // ↳ Geladener Hof
                    Check(copy.Tape!.Options.Select(n=>n.Cause).SequenceEqual(v.Tape.Options.Select(n=>n.Cause))&&  // ↳ Gespeicherte Auswahl
                        Enumerable.Range(1,10).SelectMany(d=>copy.MarketCandidates(copy.F.Day+d)).Select(c=>c.News.Cause).SequenceEqual(ahead),$"Hof {seed} · nach dem Laden andere Anlässe");  // ↳ Alles folgt aus Weltzahl, Tag und Stand
                }  // ↳ Ende des Ladens
                if(!oldLoaded&&v.Tape.Running.Count>0){  // ↳ Erster Tag mit laufender Meldung
                    var copy=ValleyStore.Decode(ValleyStore.Encode(v));var first=copy.Tape!.Running[0];  // ↳ Kopie, die der Lauf nicht weiter nutzt
                    string old=$"Überangebot bei {Valley.Content.Goods[first.Item].Name}, Händler halten sich zurück";  // ↳ Satz bis BP-066.14
                    copy.Tape.Running[0]=first with{Cause=old};  // ↳ Wie in einem älteren Spielstand
                    var back=ValleyStore.Decode(ValleyStore.Encode(copy));  // ↳ Speichern und Laden
                    Check(back.Tape!.Running[0].Cause==old&&back.MarketToday.Any(n=>n.Cause==old),$"Hof {seed} · Spielstand mit bisherigem Satz");  // ↳ Der gespeicherte Anlass bleibt
                    oldLoaded=true;  // ↳ Einmal reicht
                }  // ↳ Ende des älteren Spielstands
            }  // ↳ Ende der Nächte
        }  // ↳ Ende der Höfe
        Check(oldLoaded,"kein Tag mit laufender Meldung");  // ↳ Die Probe des älteren Spielstands lief
        var busy=byKind.OrderByDescending(x=>x.Value.Count).ThenBy(x=>x.Key,StringComparer.Ordinal).First();  // ↳ Häufigste Art
        int most=busy.Value.GroupBy(f=>f).Max(g=>g.Count()),kinds=busy.Value.Distinct().Count();  // ↳ Häufigster Satz und verschiedene Sätze dieser Art
        Check(kinds>=Math.Min(MarketCauseBook.Rows(busy.Key).Count,busy.Value.Count)*2/3,$"{busy.Key}: nur {kinds} verschiedene Sätze in {busy.Value.Count} Meldungen");  // ↳ Die Sätze wechseln
        foreach(var (kind,list) in byKind)Check(list.Count<4||list.Distinct().Count()>1,$"{kind}: {list.Count}-mal derselbe Satz");  // ↳ Keine häufigere Art bleibt bei einem Satz
        return (started,shown.Count,$"häufigste Art {busy.Key} mit {busy.Value.Count} Meldungen in {kinds} Sätzen, keiner öfter als {most}-mal");  // ↳ Für die Ergebniszeile
    }  // ↳ Ende von Market
}  // ↳ Ende von MarketCauseTests
