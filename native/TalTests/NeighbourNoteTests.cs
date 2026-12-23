using System.Globalization;  // ↳ Liest Beträge im deutschen Format
using System.Text;  // ↳ Baut die Suchmuster der Sätze
using System.Text.RegularExpressions;  // ↳ Liest Angaben aus den Meldungen der Hofpost
using Bloom;  // ↳ Nutzt Ergebnisse und Geldbeträge des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

// BP-086.05 · Wechselnde Wortlaute der Meldungen der Nachbarhöfe. Die Probe prüft zuerst die Tabelle: Satzarten,
// Mindestzahl, bisheriger Wortlaut in der ersten Zeile jeder Art, feste Folgen je Betrieb und 15 fehlerhafte Tabellen,
// die der Leser mit dem richtigen Grund abweist. Danach spielt sie fünf neue Höfe mit Börse über zwei Jahre ohne eigenen
// Zug und dazu Bloom World mit festen Lieferungen bei beweglichen und bei festen Preisen. Jede Meldung zu einer Partie
// eines Nachbarhofs muss genau einem Satz der Tabelle entsprechen, und zwar dem Satz, den die Folge des Betriebs für diese
// Partie vorsieht. Die Angaben im Satz müssen zur Buchung passen: Betrieb, Menge, Ware, Ort, Preisgrenze, beide
// Stückpreise und die Stück am Hoftor. Kein Betrieb wiederholt einen Satz einer Art, bevor er alle Sätze dieser Art
// gebracht hat. Laden alle fünf Nächte ändert keinen Text, und die Wahl ändert kein Byte im Spielstand. Kurzlauf:
// --nachbarmeldungen.
public static class NeighbourNoteTests  // ↳ Bündelt die Proben der wechselnden Sätze der Nachbarhöfe.
{  // ↳ Beginn von NeighbourNoteTests
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Nachbarmeldungen · "+detail);}  // ↳ Bricht mit der Kennung dieser Probe ab.
    // Bisheriger Wortlaut je Satzart bis BP-086.05, wie er im Morgen der Nachbarhöfe stand. lagertag ist neu, bisher kam
    // an jedem weiteren Morgen der Satz von lager.
    static readonly Dictionary<string,string> Former=new(){  // ↳ Erste Zeile jeder Art in Nachbarmeldungen.psv
        ["angebot"]="Morgen bietet {hof} {partie} {ort} an.",  // ↳ Vorabend mit Preisgrenze
        ["zusage"]="Morgen liefert {hof} {partie} an den Regionalmarkt.",  // ↳ Vorabend ohne Preisgrenze
        ["lager"]="{hof} lagert {partie}. Marktgebot unter {gebot} je Stück.",  // ↳ Partie ohne ausreichendes Gebot
        ["lieferung"]="{hof} liefert {partie} an den Regionalmarkt. Stückpreis für Güte {güte} von {vorher} auf {nachher}.",  // ↳ Abnahme mit neuem Preis
        ["gleich"]="{hof} liefert {partie} an den Regionalmarkt. Stückpreis für Güte {güte} unverändert {preis}.",  // ↳ Abnahme mit gleichem Preis
        ["hoftor"]="{stück} gingen vorher am Hoftor an Haushalte im Dorf.",  // ↳ Mehrere Stück am Hoftor
        ["hoftor1"]="Ein Stück ging vorher am Hoftor an einen Haushalt.",  // ↳ Ein Stück am Hoftor
    };  // ↳ Ende des bisherigen Wortlauts
    static readonly string[] Main=["angebot","zusage","lager","lagertag","lieferung","gleich"];  // ↳ Satzarten, mit denen eine Meldung beginnt
    static readonly string[] Names=Enumerable.Range(0,NeighbourFarm.Count).Select(Valley.EstateName).ToArray();  // ↳ Namen der drei Betriebe
    static readonly CultureInfo German=CultureInfo.GetCultureInfo("de-DE");  // ↳ Format von Euro.Show
    static decimal Money(Match m,string key)=>decimal.Parse(m.Groups[key].Value[..^2],NumberStyles.Number,German);  // ↳ Betrag ohne „ €“

    // Suchmuster eines Satzes: fester Text wörtlich, jeder Platzhalter als benannte Gruppe.
    static string Pattern(string text){  // ↳ Liest nur
        string goods=string.Join("|",Valley.Content.Goods.Values.Select(g=>g.Name).Distinct().OrderByDescending(n=>n.Length).Select(Regex.Escape));  // ↳ Alle Warennamen, lange zuerst
        const string euro=@"\d{1,3}(?:\.\d{3})*,\d\d €";  // ↳ Betrag wie Euro.Show
        var line=new StringBuilder("^");int at=0;  // ↳ Muster und Leseposition
        foreach(Match m in Regex.Matches(text,@"\{([^{}]+)\}")){  // ↳ Jeder Platzhalter des Satzes
            line.Append(Regex.Escape(text[at..m.Index]));  // ↳ Fester Text davor
            line.Append(m.Groups[1].Value switch{  // ↳ Gruppe je Platzhalter
                "hof"=>"(?<hof>"+string.Join("|",Names.Select(Regex.Escape))+")",  // ↳ Einer der drei Betriebe
                "partie"=>@"(?<n>\d+) × (?<ware>"+goods+")",  // ↳ Menge und Ware
                "ort"=>"(?<ort>am Hoftor und am Regionalmarkt|am Regionalmarkt)",  // ↳ Mit oder ohne Hoftor
                "gebot" or "vorher" or "nachher" or "preis"=>$"(?<{m.Groups[1].Value}>{euro})",  // ↳ Beträge
                "güte"=>"(?<guete>"+Regex.Escape(Valley.Content.Quality[1])+")",  // ↳ Güte des Regionalmarkts
                "stück"=>@"(?<g>\d+) Stück",  // ↳ Stück am Hoftor
                var other=>throw new InvalidOperationException("Nachbarmeldungen · unbekannter Platzhalter "+other)});  // ↳ Kann nach der Tabellenprüfung nicht vorkommen
            at=m.Index+m.Length;  // ↳ Weiter hinter dem Platzhalter
        }  // ↳ Ende der Platzhalter
        return line.Append(Regex.Escape(text[at..])).ToString();  // ↳ Fester Text am Ende
    }  // ↳ Ende von Pattern
    static readonly Dictionary<string,Regex> Patterns=[];  // ↳ Einmal gebaute Muster je Satz
    static Regex Of(string text){if(!Patterns.TryGetValue(text,out var r))Patterns[text]=r=new(Pattern(text),RegexOptions.CultureInvariant);return r;}  // ↳ Muster aus dem Speicher

    // Gelesene Meldung: Art und Satz am Anfang, Angaben, Ausfall der Ernte und Satz zum Hoftor.
    sealed record Reading(string Kind,string Row,Match Head,int Lost,string? GateKind,string? GateRow,int Gate);  // ↳ Ergebnis von Identify
    // Ordnet eine Meldung genau einem Satz zu. Zwei passende Sätze wären eine mehrdeutige Tabelle und brechen die Probe ab.
    static Reading? Identify(string text){  // ↳ Liest nur
        List<Reading> found=[];  // ↳ Alle passenden Zerlegungen
        foreach(string kind in Main)foreach(var row in NeighbourNoteBook.Rows(kind)){  // ↳ Jeder Satz, mit dem eine Meldung beginnt
            var head=Of(row.Text[..^1]).Match(text);  // ↳ Ohne Schlusspunkt, damit der Satz am Anfang steht
            if(!head.Success||head.Length>=text.Length||text[head.Length]!='.')continue;  // ↳ Satz muss mit Punkt enden
            string rest=text[(head.Length+1)..];int lost=0;  // ↳ Zusätze hinter dem Satz
            var miss=Regex.Match(rest,@"^ Wegen der Witterung (?:fehlt ein Stück|fehlen (?<l>\d+) Stück) der Ernte\.");  // ↳ Fester Zusatz zum Ernteausfall (BP-086.03)
            if(miss.Success){lost=miss.Groups["l"].Success?int.Parse(miss.Groups["l"].Value):1;rest=rest[miss.Length..];}  // ↳ Ausfall abtrennen
            if(rest==""){found.Add(new(kind,row.Text,head,lost,null,null,0));continue;}  // ↳ Ohne Hoftor
            if(rest[0]!=' ')continue;  // ↳ Zusatz beginnt mit Leerzeichen
            foreach(string door in new[]{"hoftor","hoftor1"})foreach(var g in NeighbourNoteBook.Rows(door)){  // ↳ Satz zum Hoftor
                var m=Of(g.Text).Match(rest[1..]);  // ↳ Hinter dem Leerzeichen
                if(m.Success&&m.Length==rest.Length-1)found.Add(new(kind,row.Text,head,lost,door,g.Text,door=="hoftor1"?1:int.Parse(m.Groups["g"].Value)));  // ↳ Ganze Zerlegung
            }  // ↳ Ende der Sätze zum Hoftor
        }  // ↳ Ende der Sätze
        Check(found.Count<=1,"Meldung passt zu mehreren Sätzen · "+text);  // ↳ Eindeutige Tabelle
        return found.SingleOrDefault();  // ↳ Null ohne passenden Satz
    }  // ↳ Ende von Identify

    public static void Run(){  // ↳ Ganze Probe, auch einzeln mit --nachbarmeldungen
        int refused=Table();  // ↳ Tabelle und Gegenproben
        var runs=new uint[]{4711,263,1001,2024,77}.Select(seed=>Play(Valley.NewFarm(seed),"Hof "+seed)).ToList();  // ↳ Fünf Höfe mit Börse
        var world=Valley.Create(263);Check(world.ConfigureMind("world",new(Assistance.Autonomous)).Ok,"Bloom World");  // ↳ Bloom World ohne Börse, feste Lieferungen
        var fixedPrice=FarmFixtures.Reload(world);fixedPrice.F.Options.Market=false;  // ↳ Derselbe Hof mit festen Preisen
        runs.Add(Play(world,"Bloom World"));runs.Add(Play(fixedPrice,"Bloom World mit festen Preisen"));  // ↳ Vorabend ohne Preisgrenze, Lieferung mit und ohne Preiswirkung
        var kinds=runs.SelectMany(r=>r.Kinds).GroupBy(x=>x.Key).ToDictionary(g=>g.Key,g=>g.Sum(x=>x.Value));  // ↳ Meldungen je Satzart
        foreach(var k in NeighbourNoteBook.Kinds)Check(kinds.GetValueOrDefault(k.Kind)>0,"Satzart im Spiel nicht erreicht · "+k.Kind);  // ↳ Jede Art kommt vor, auch beide Sätze zum Hoftor
        // Häufigkeit im ersten Jahr der fünf Höfe mit Börse: bisher je Satzart ein Wortlaut, jetzt der häufigste Satz.
        var first=runs.Take(5).SelectMany(r=>r.FirstYear).ToList();  // ↳ Alle Sätze des ersten Jahres als (Art, Satz)
        int formerTop=first.GroupBy(x=>x.Kind=="lagertag"?"lager":x.Kind).Max(g=>g.Count());  // ↳ Bisher trug lagertag den Satz von lager
        var top=first.GroupBy(x=>x.Row).OrderByDescending(g=>g.Count()).First();  // ↳ Häufigster Satz jetzt
        Check(top.Count()*4<=formerTop,$"Satz zu häufig · {top.Count()}-mal statt bisher {formerTop}-mal · {top.Key}");  // ↳ Höchstens ein Viertel der bisherigen Wiederholung
        var again=Play(Valley.NewFarm(4711),"Hof 4711 mit Laden",5);  // ↳ Derselbe Hof, alle fünf Nächte gespeichert und geladen
        Check(runs[0].Texts.SequenceEqual(again.Texts),"Hof 4711 · Laden ändert die Meldungen");  // ↳ Gleiche Texte in gleicher Reihenfolge
        int notes=runs.Sum(r=>r.Notes),gates=kinds.GetValueOrDefault("hoftor")+kinds.GetValueOrDefault("hoftor1"),quiet=runs.Sum(r=>r.Quiet);  // ↳ Für die Ergebniszeile
        Console.WriteLine($"OK NACHBARMELDUNGEN · {NeighbourNoteBook.All.Count} Sätze in {NeighbourNoteBook.Kinds.Length} Satzarten, erste Zeile je Art wie bisher, "+  // ↳ Ergebniszeile der Kernprobe
            $"{refused} fehlerhafte Tabellen und ein Satz mit fehlender Angabe abgewiesen · fünf Höfe mit Börse über zwei Jahre und Bloom World mit beweglichen und festen Preisen · "+  // ↳ Gespielte Höfe
            $"{notes} Meldungen zu Partien, jede genau ein Satz der Folge ihres Betriebs mit Betrieb, Menge, Ware, Ort, Preisgrenze und Stückpreisen wie gebucht"+(quiet>0?$" ({quiet} am Morgen einer Aufgabe nur nach Satz und Folge)":"")+", "+  // ↳ Eindeutige Angaben
            $"{gates} mit Satz zum Hoftor · im ersten Jahr häufigster Satz {top.Count()}-mal statt bisher {formerTop}-mal · kein Betrieb wiederholt einen Satz vor dem Ende seiner Folge · "+  // ↳ Abwechslung
            $"Laden alle fünf Nächte mit {again.Texts.Count} gleichen Texten, Wahl ohne Byte im Spielstand");  // ↳ Laden und Spielstand
    }  // ↳ Ende von Run

    // Tabelle: Satzarten, Mindestzahl, erste Zeile je Art, gemischte Folgen und Gegenproben mit fehlerhaften Tabellen.
    static int Table(){  // ↳ Liefert die Zahl der abgewiesenen Tabellen
        foreach(var k in NeighbourNoteBook.Kinds){  // ↳ Jede Satzart
            var rows=NeighbourNoteBook.Rows(k.Kind);  // ↳ Ihre Sätze
            Check(rows.Count>=k.Fewest,$"{k.Kind} mit {rows.Count} Sätzen");  // ↳ Mindestzahl
            if(Former.TryGetValue(k.Kind,out var old))Check(rows[0].Text==old,$"{k.Kind} beginnt nicht mit dem bisherigen Wortlaut · {rows[0].Text}");  // ↳ Bisheriger Satz bleibt erste Zeile
            foreach(uint seed in new uint[]{4711,263})for(int farm=0;farm<NeighbourFarm.Count;farm++){  // ↳ Zwei Welten, drei Betriebe
                var bag=Valley.NeighbourNoteBag(seed,k.Kind,farm);  // ↳ Feste Folge
                Check(bag.Select(r=>r.Text).Order(StringComparer.Ordinal).SequenceEqual(rows.Select(r=>r.Text).Order(StringComparer.Ordinal)),$"{k.Kind} · Folge ohne jeden Satz genau einmal");  // ↳ Jeder Satz genau einmal
                Check(bag.SequenceEqual(Valley.NeighbourNoteBag(seed,k.Kind,farm)),$"{k.Kind} · Folge nicht fest");  // ↳ Gleiche Folge bei jedem Aufruf
            }  // ↳ Ende der Folgen
            Check(Enumerable.Range(0,NeighbourFarm.Count).Select(f=>string.Join("|",Valley.NeighbourNoteBag(4711,k.Kind,f).Select(r=>r.Text))).Distinct().Count()>1,$"{k.Kind} · alle Betriebe mit derselben Folge");  // ↳ Eigene Folge je Betrieb
        }  // ↳ Ende der Satzarten
        string table=string.Join("\n",NeighbourNoteBook.All.Select(r=>r.Kind+"|"+r.Text));  // ↳ Gültige Tabelle als Text
        Check(NeighbourNoteBook.Parse(new StringReader(table)).Count==NeighbourNoteBook.All.Count,"Gültige Tabelle abgewiesen");  // ↳ Gleiche Regeln wie beim Start
        int refused=0;  // ↳ Abgewiesene Tabellen
        void Refuse(string bad,string why,string what){  // ↳ Eine fehlerhafte Tabelle muss mit ihrem Grund scheitern
            try{NeighbourNoteBook.Parse(new StringReader(bad));}  // ↳ Wie beim Start
            catch(InvalidDataException e){Check(e.Message.Contains(why,StringComparison.Ordinal),$"{what} · falscher Grund · {e.Message}");refused++;return;}  // ↳ Richtiger Grund
            throw new InvalidOperationException("Nachbarmeldungen · fehlerhafte Tabelle angenommen · "+what);  // ↳ Sonst scheitert die Probe
        }  // ↳ Ende von Refuse
        string With(string row)=>table+"\n"+row;  // ↳ Gültige Tabelle mit einer weiteren Zeile
        Refuse(With("angebot|Morgen bietet {hof} {partie} an."),"Platzhalter passen nicht","Platzhalter fehlt");  // ↳ Ohne Ort
        Refuse(With("lager|{hof} lagert {partie} und {partie}. Gebot unter {gebot} je Stück."),"Platzhalter passen nicht","Platzhalter doppelt");  // ↳ Menge zweimal
        Refuse(With("gleich|{hof} liefert {partie} {ort}. Güte {güte} unverändert {preis}."),"Platzhalter passen nicht","Platzhalter einer anderen Art");  // ↳ Ort gehört zum Angebot
        Refuse(With("lager|{hof} lagert {partie. Gebot unter {gebot} je Stück."),"Platzhalter passen nicht","offene Klammer");  // ↳ Kaputter Platzhalter
        Refuse(With("lager|{hof} lagert {partie} seit dem frühen Morgen im kühlen Schuppen hinter dem Wohnhaus und wartet dort auf ein Gebot über {gebot} je Stück."),"Satz zu lang","Satz über 110 Zeichen");  // ↳ Über Longest
        Refuse(With("lager|{hof} lagert {partie} seit 2 Tagen. Gebot unter {gebot} je Stück."),"Satz zu lang oder unvollständig","Zahl im Satz");  // ↳ Zahlen nur aus Platzhaltern
        Refuse(With("gleich|{hof} liefert {partie} an den Regionalmarkt. Güte {güte} unverändert {preis}, sonst ein €."),"Satz zu lang oder unvollständig","Preis im Satz");  // ↳ Preise nur aus Platzhaltern
        Refuse(With("lager|{hof} lagert {partie}. Gebot zu klein. Verlangt sind {gebot} je Stück."),"Satz zu lang oder unvollständig","drei Sätze");  // ↳ Höchstens zwei Sätze
        Refuse(With("zusage|{hof} · morgen {partie} an den Regionalmarkt."),"Satz zu lang oder unvollständig","Trenner im Satz");  // ↳ Kein „·“
        Refuse(With("angebot|Morgen bietet {hof} {partie}, {ort} an."),"hinter {partie}","Komma hinter der Ware");  // ↳ Die Probe der Hofpost liest die Ware nach „ × “
        Refuse(With("gleich|{hof} liefert {partie} an den Regionalmarkt. Güte {güte} bleibt bei {preis}."),"Pflichtwort fehlt","gleicher Preis ohne unverändert");  // ↳ Gleicher Preis muss so heißen
        Refuse(With("lagertag|{hof} lagert {partie}. Gebot unter {gebot} je Stück, heißt es."),"Pflichtwort fehlt","weiterer Morgen ohne Hinweis");  // ↳ Ohne weiter, noch, erneut, wieder oder auch heute
        Refuse(With("lieferung|{hof} bringt {partie} zum Regionalmarkt. Güte {güte} von {nachher} auf {vorher} je Stück."),"Pflichtwort fehlt","Preise vertauscht");  // ↳ Alter Preis muss als alter Preis stehen
        Refuse(With(NeighbourNoteBook.All[0].Kind+"|"+NeighbourNoteBook.All[0].Text),"Satz doppelt","doppelter Satz");  // ↳ Jeder Satz einmal
        var last=NeighbourNoteBook.Rows("hoftor1")[^1];  // ↳ Letzter Satz zum Hoftor mit einem Stück
        Refuse(string.Join("\n",NeighbourNoteBook.All.Where(r=>r!=last).Select(r=>r.Kind+"|"+r.Text)),"braucht mindestens","zu wenige Sätze");  // ↳ Ein Satz fehlt
        try{NeighbourNoteBook.Compose("{hof} lagert {partie}.",new Dictionary<string,string>{["hof"]=Names[0]});Check(false,"Satz mit fehlender Angabe angenommen");}  // ↳ Kein offener Platzhalter in der Hofpost
        catch(ArgumentException){}  // ↳ Erwarteter Abbruch
        return refused;  // ↳ Für die Ergebniszeile
    }  // ↳ Ende von Table

    sealed record Played(int Notes,int Quiet,Dictionary<string,int> Kinds,List<(string Kind,string Row)> FirstYear,List<string> Texts);  // ↳ Ergebnis eines gespielten Hofs
    // Spielt zwei Jahre ohne eigenen Zug und prüft jede Meldung zu einer Partie eines Nachbarhofs.
    static Played Play(Valley v,string who,int reload=0){  // ↳ reload lädt den Hof alle so viele Nächte neu
        v.BeginObserving();int days=v.F.Options.Length*8,year=v.F.Options.Length*4;  // ↳ Zwei Jahre ab dem ersten Tag
        var kinds=new Dictionary<string,int>();List<(string,string)> firstYear=[];List<string> texts=[];int notes=0,quiet=0;  // ↳ Zähler und Texte
        var used=new Dictionary<(int Farm,string Kind),List<(int Lot,string Row)>>();  // ↳ Benutzte Sätze je Betrieb und Art
        for(int night=1;night<=days;night++){  // ↳ Nacht für Nacht
            var lots=v.Neighbours.Select(f=>f.Deliveries).ToArray();  // ↳ Gelieferte Partien am Abend
            Check(v.Finish().Ok,$"{who} · Nacht {night}");v.Observe();  // ↳ Tagesabschluss wie im Spiel, danach die Hofpost
            if(reload>0&&night%reload==0){v=FarmFixtures.CheckedReload(v,Check);v.BeginObserving();}  // ↳ Speichern und Laden wie beim Fortsetzen im Spiel
            int today=v.F.Day;  // ↳ Neuer Morgen
            foreach(var n in v.Notices.Where(n=>n.Day==today&&n.Kind==BulletinKind.Market).Reverse()){  // ↳ Meldungen des Morgens
                int farm=Array.FindIndex(Names,name=>n.Text.Contains(name,StringComparison.Ordinal));  // ↳ Betrieb der Meldung
                if(farm<0||!n.Text.Contains(" × ",StringComparison.Ordinal)||n.Text.EndsWith(" nach der Pause verdorben.",StringComparison.Ordinal))continue;  // ↳ Nur Partien, Verderb nach einer Pause bleibt fest
                var f=v.Neighbours[farm];int lot=farm<lots.Length?lots[farm]:0;string at=$"{who} · Tag {today} · {n.Text}";  // ↳ Betrieb, Partie und Kennung
                var r=Identify(n.Text);Check(r!=null,"Meldung ohne passenden Satz · "+at);  // ↳ Jede Meldung aus der Tabelle
                Check(r!.Head.Groups["hof"].Value==Names[farm],"Betrieb falsch · "+at);  // ↳ Name im Satz
                Check(r.Row==Valley.NeighbourNoteOf(v.S.Seed,r.Kind,farm,lot).Text,"nicht der Satz der Folge für diese Partie · "+at);  // ↳ Partie k nimmt Satz k
                Check(r.GateRow==null||r.GateRow==Valley.NeighbourNoteOf(v.S.Seed,r.GateKind!,farm,lot).Text,"nicht der Satz zum Hoftor für diese Partie · "+at);  // ↳ Ebenso der Zusatz
                // Gibt ein Betrieb nach seinen Lieferungen am selben Morgen auf, räumt er Feld und Lager (BP-086.03). Dann
                // prüft die Probe nur Satz und Folge.
                if(f.Firm is {Closed:var shut}&&shut==today)quiet++;  // ↳ Stand nach der Aufgabe
                else Facts(v,f,r,today,lot,at);  // ↳ Angaben gegen den Betriebsstand
                foreach(var (kind,row) in new[]{(r.Kind,r.Row),(r.GateKind??"",r.GateRow??"")}){  // ↳ Satz und Zusatz
                    if(kind=="")continue;  // ↳ Ohne Hoftor
                    kinds[kind]=kinds.GetValueOrDefault(kind)+1;  // ↳ Zählt die Satzart
                    if(today<=year)firstYear.Add((kind,row));  // ↳ Erstes Jahr
                    if(!used.TryGetValue((farm,kind),out var list))used[(farm,kind)]=list=[];  // ↳ Folge dieses Betriebs
                    int length=NeighbourNoteBook.Rows(kind).Count;  // ↳ Sätze der Art
                    Check(!list.Any(u=>u.Lot!=lot&&Math.Abs(u.Lot-lot)<length&&u.Row==row),$"Satz vor dem Ende der Folge wiederholt · {kind} · "+at);  // ↳ Abwechslung je Betrieb
                    list.Add((lot,row));  // ↳ Merkt den Satz
                }  // ↳ Ende von Satz und Zusatz
                texts.Add(n.Text);notes++;  // ↳ Für den Vergleich mit Laden
            }  // ↳ Ende der Meldungen
        }  // ↳ Ende der Nächte
        var before=ValleyStore.Encode(v);  // ↳ Spielstand vor der reinen Wahl
        foreach(var k in NeighbourNoteBook.Kinds)for(int farm=0;farm<NeighbourFarm.Count;farm++)for(int lot=0;lot<40;lot++)Valley.NeighbourNoteOf(v.S.Seed,k.Kind,farm,lot);  // ↳ Wählt viele Sätze
        Check(before.SequenceEqual(ValleyStore.Encode(v)),who+" · Wahl der Sätze ändert den Spielstand");  // ↳ Bucht nichts
        return new(notes,quiet,kinds,firstYear,texts);  // ↳ Ergebnis des Hofs
    }  // ↳ Ende von Play

    // Angaben einer Meldung gegen Anbau, Lager, Beleg, Kurs und Hoftor des Betriebs am selben Morgen.
    static void Facts(Valley v,NeighbourFarm f,Reading r,int today,int lot,string at){  // ↳ Liest nur
        int units=int.Parse(r.Head.Groups["n"].Value);string crop;  // ↳ Menge im Satz und Ware der Partie
        switch(r.Kind){  // ↳ Angaben je Satzart
            case "angebot" or "zusage":  // ↳ Vorabend
                Check(f.Plan is {} p&&p.Due==today+1&&p.Units==units&&p.OwnPrice==(r.Kind=="angebot"),"Vorabend passt nicht zum Anbau · "+at);  // ↳ Menge und Preisgrenze
                crop=f.Plan!.Crop;  // ↳ Gesäte Ware
                if(r.Kind=="angebot")Check(r.Head.Groups["ort"].Value==(f.Firm is {Closed:0}&&v.RivalsOn?"am Hoftor und am Regionalmarkt":"am Regionalmarkt"),"Ort falsch · "+at);  // ↳ Hoftor nur mit Betriebsbuch an der Börse
                Check(r.Gate==0&&r.Lost==0,"Vorabend mit Zusatz · "+at);  // ↳ Ausfall und Hoftor erst am Erntetag
                break;  // ↳ Ende des Vorabends
            case "lager" or "lagertag":  // ↳ Kein ausreichendes Gebot
                Check(f.Answer is {Sold:false,Lost:false} a&&a.Day==today&&a.Units==units&&Euro.Show(a.Ask)==r.Head.Groups["gebot"].Value&&(r.Kind=="lagertag")==(a.Attempts>1)&&f.Deliveries==lot,"Lager passt nicht zur Partie · "+at);  // ↳ Menge, Preisgrenze und Morgen
                crop=f.Answer!.Crop;  // ↳ Gelagerte Ware
                break;  // ↳ Ende des Lagers
            default:  // ↳ Abnahme am Regionalmarkt
                var sale=f.Book?.Sales[0];  // ↳ Jüngster Beleg
                Check(f.LastDay==today&&f.Deliveries==lot+1&&sale!=null&&sale.Day==today&&sale.Units==units,"Lieferung passt nicht zum Beleg · "+at);  // ↳ Genau eine bezahlte Partie
                crop=sale!.Crop;  // ↳ Gelieferte Ware
                string now=Euro.Show(v.Game.Price(crop));bool alone=v.Neighbours.Count(o=>o.LastDay==today&&o.Last==crop)==1;  // ↳ Kurs nach der Lieferung, nur ohne zweite Lieferung derselben Ware vergleichbar
                if(r.Kind=="gleich")Check(!alone||r.Head.Groups["preis"].Value==now,"Stückpreis falsch · "+at);  // ↳ Unveränderter Kurs
                else Check(Money(r.Head,"nachher")<Money(r.Head,"vorher")&&(!alone||r.Head.Groups["nachher"].Value==now),"Stückpreis falsch · "+at);  // ↳ Die Lieferung senkt den Kurs
                break;  // ↳ Ende der Abnahme
        }  // ↳ Ende der Satzarten
        Check(r.Head.Groups["ware"].Value==Valley.Content.Goods[crop].Name,"Ware falsch · "+at);  // ↳ Ware im Satz
        int door=f.Firm?.Gate?.Where(g=>g.Day==today).Sum(g=>g.Units)??0;  // ↳ Heute am Hoftor verkauft
        if(r.Kind is not ("angebot" or "zusage"))Check(r.Gate==door&&(r.GateKind==null)==(door==0)&&(door!=1)==(r.GateKind!="hoftor1"),"Stück am Hoftor falsch · "+at);  // ↳ Satz zum Hoftor genau bei einem Verkauf am Hoftor
    }  // ↳ Ende von Facts
}  // ↳ Ende von NeighbourNoteTests
