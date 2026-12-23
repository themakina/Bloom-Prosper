using System.Text;  // ↳ Vereinheitlicht Sätze vor der Wortsperre
using System.Text.RegularExpressions;  // ↳ Gesperrte Wörter der Inhaltsdaten
using Bloom;  // ↳ Ergebnisse des Kerns
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu

// BP-137.02 · Wechselnde Einleitungen der Warnungen. Die Probe prüft die Tabelle Warnungen.psv (ganze Sätze ohne Zahl,
// Name und gesperrte Wörter, jede Warnung nur mit Wörtern, die in jeder ihrer Lagen stimmen), die Rahmen (Kopf und
// Handlungsanweisung wörtlich wie bisher, Köpfe gleich den Namen der Stufen), die Mischung (jede Einleitung genau einmal
// je Folge, jede an erster Stelle erreichbar, eigene Folge je Weltzahl), die Hofpost im Spiel mit Regen über dem
// Gewächshaus, drei Schneetagen, „Trockene Tage“ und „Nasse Tage“, denselben Text über den Tag, Speichern und Laden
// und dass das Lesen nichts bucht und keinen Zufallszug verbraucht. Lieferwagen bei Schnee prüft HallTests im Fachmarkt.
// Ob jede Warnung in die zwei Zeilen von Karte und Hofpost passt, misst die Clientprobe. Kurzlauf: Tal.Tests --warnungen.
public static class WarningTests  // ↳ Bündelt die Proben zu den Einleitungen der Warnungen
{  // ↳ Beginn von WarningTests
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Warnungen · "+detail);}  // ↳ Bricht mit der Kennung dieser Probe ab
    static void Yes(Result r)=>Check(r.Ok,r.Message);  // ↳ Der Befehl muss angenommen sein
    static void Done(Valley v){for(int i=0;v.Busy||v.Player.Next!=null||v.Helper.Next!=null;i++){Check(i<4000,"Arbeit endet nicht");v.Advance(1/Valley.ClockRate);}}  // ↳ Wartet in Schritten von einer Spielminute
    static void Work(Valley v,Result r){Yes(r);Done(v);}  // ↳ Angenommener Auftrag, bis er erledigt ist
    static void Plant(Valley v,Cell where,string key){  // ↳ Hackt, kauft Saat und sät über die Befehle des Spiels
        if(v.At(where)==null)Work(v,v.Order("hoe",where));  // ↳ Legt das Beet an, falls dort noch keins liegt
        Work(v,v.Buy(key,Planting.For(Valley.Content.Goods[key],0).Portions));Work(v,v.Order("sow",where,key));  // ↳ Saat für ein Beet und Aussaat
    }  // ↳ Ende von Plant
    // Heutige Meldung dieser Art und dieses Wegs, null ohne Meldung.
    static Bulletin? Today(Valley v,BulletinKind kind,string path)=>v.Notices.FirstOrDefault(n=>n.Day==v.F.Day&&n.Kind==kind&&n.Path==path);  // ↳ Neueste zuerst
    static void Night(Valley v,string sky){v.F.Forecast=sky;Yes(v.Finish());v.Observe();}  // ↳ Tageswechsel mit vorgegebenem Wetter und Hofpost am Morgen

    // Wörter je Warnung: Eine Einleitung braucht eines der Pflichtwörter und keines der gesperrten. So sagt sie nur, was in
    // jeder Lage der Warnung stimmt: Regen fällt nie im Winter, Schnee nur dort, Trockenheit gibt es in jeder Jahreszeit,
    // und an nassen Tagen staut nur Ton Wasser, Lehm, Humus und Sand erst bei Dauerregen und Land unter.
    static readonly Dictionary<string,(string[] Need,string[] Never)> Words=new(){  // ↳ Wortregeln der fünf Warnungen
        ["glas"]=(["Regen","regnet","Tropfen","Wasser"],["Schnee","Winter","Frost","Sonne"]),  // ↳ Regen über dem Gewächshaus
        ["schnee"]=(["Schnee","schneit","Flocken"],["Regen","Frost","Eis","Sonne"]),  // ↳ Schnee auf dem Hof
        ["trocken"]=([],["Sonne","Hitze","heiß","Sommer","Winter","Regen in Sicht"]),  // ↳ Trockenheit in jeder Jahreszeit
        ["nass"]=([],["Lehm","Humus","Sand","Land unter","Winter","Schnee"]),  // ↳ Erste Nässestufe nur auf Ton
        ["lieferwagen"]=([],["Regen","Sonne","morgen"]),  // ↳ Der Zeitpunkt steht in der Handlungsanweisung
    };  // ↳ Ende von Words
    // Die bisherigen Texte vor BP-137.02. Mit ihrer Einleitung ergibt der Rahmen jeder Warnung wieder genau diesen Text.
    static readonly (string Kind,string Lead,string Text)[] Before=[  // ↳ Wortlaut bis BP-137.02
        ("glas","Regen erreicht das Beet unter Glas nicht.","Regen erreicht das Beet unter Glas nicht. Bodenfeuchte prüfen."),  // ↳ Guidance
        ("schnee","Schnee auf dem Hof.","Schnee auf dem Hof. Prüfe Kälte und Standort deiner Kulturen."),  // ↳ Guidance
        ("trocken","Beete trocknen schneller aus.","Trockene Tage · Beete trocknen schneller aus. Prüfe Gießplan und Wasservorrat."),  // ↳ DrySpell
        ("nass","Schwerer Boden staut das Wasser.","Nasse Tage · Schwerer Boden staut das Wasser. Prüfe, welche Beete auf Ton stehen."),  // ↳ WetSpell
        ("lieferwagen","Die Lieferwagen kommen heute nicht ins Tal.","Schnee · Die Lieferwagen kommen heute nicht ins Tal. Nachschub für den Fachmarkt frühestens morgen früh."),  // ↳ SupplyChain
    ];  // ↳ Ende von Before

    public static void Run(){  // ↳ Alle Teilprüfungen in fester Reihenfolge
        string counts=Catalogue();  // ↳ Tabelle, Wortregeln und Rahmen
        int orders=Bags();  // ↳ Mischung und Erreichbarkeit
        var (glass,snow,dry,wet)=Hofpost();  // ↳ Warnungen auf gespielten Höfen
        Console.WriteLine($"OK WARNUNGEN · {Rows().Count()} Einleitungen für {WarningBook.Warnings.Count()} Warnungen ({counts}), Kopf und Handlungsanweisung "+  // ↳ Marker der Kernprobe, ohne die Hinweise aus BP-137.03
            $"wörtlich wie bisher, jede Einleitung an erster Stelle erreichbar, {orders} verschiedene Folgen auf 200 Höfen, Regen über dem Gewächshaus „{glass}“, "+  // ↳ Mit Belegen aus dem Lauf
            $"drei Schneetage mit drei Einleitungen „{string.Join("“, „",snow)}“, Trockene Tage „{dry}“, Nasse Tage „{wet}“, derselbe Text über den Tag, "+  // ↳ Sätze aus dem Lauf
            "gleich nach dem Laden, ohne Zufallszug und Buchung");  // ↳ Ende des Markers
    }  // ↳ Ende von Run

    // Die Einleitungen der fünf Warnungen. Die Sätze der Hinweise aus BP-137.03 prüft HintTests.
    static IEnumerable<WarningRow> Rows()=>WarningBook.All.Where(r=>!WarningBook.Frame(r.Kind).Hint);  // ↳ Nur Zeilen ohne Platzhalter
    // Ein Wort am Anfang eines Worts im Satz, ohne Rücksicht auf Groß- und Kleinschreibung. So zählen Zusammensetzungen
    // wie „Regenschauer“ mit, ein Wortteil mitten im Wort wie „eis“ in „Leiser“ aber nicht.
    static bool Starts(string text,string word)=>Regex.IsMatch(text,@"\b"+Regex.Escape(word),RegexOptions.IgnoreCase|RegexOptions.CultureInvariant);  // ↳ Wortanfang statt Teilzeichenfolge

    // Tabelle: Zahl der Sätze je Warnung, Wortregeln, gesperrte Wörter, Namen der Haushalte und der bisherige Wortlaut.
    static string Catalogue(){  // ↳ Prüft die Tabelle ohne Spiel
        var v=Valley.NewFarm(263,"Probe",false);  // ↳ Neuer Hof mit den Namen der Dorfleute
        using var stream=typeof(Valley).Assembly.GetManifestResourceStream("Policy.Blocked")!;  // ↳ Gesperrte Wörter der Inhaltsdaten
        var blocked=new Regex(new StreamReader(stream).ReadToEnd().Trim(),RegexOptions.CultureInvariant|RegexOptions.IgnoreCase);  // ↳ Dieselbe Regel wie für die Inhaltsdaten
        string[] names=[..Enumerable.Range(2,4).Select(id=>v.S.People[id].Name.Split(' ')[0])];  // ↳ Vornamen der vier Haushalte
        Check(WarningBook.Warnings.Select(f=>f.Kind).SequenceEqual(Words.Keys)&&WarningBook.Warnings.Select(f=>f.Kind).SequenceEqual(Before.Select(b=>b.Kind))&&  // ↳ Rahmen, Wortregeln und Wortlaut decken sich
            WarningBook.Frames.Take(Words.Count).All(f=>!f.Hint),"fünf Warnungen in fester Folge");  // ↳ Die Warnungen stehen vorn, ihre Mischungen bleiben bei neuen Hinweisen gleich
        foreach(var r in Rows()){  // ↳ Jede Einleitung
            var (need,never)=Words[r.Kind];  // ↳ Wortregel ihrer Warnung
            Check(need.Length==0||need.Any(w=>r.Text.Contains(w,StringComparison.Ordinal)),$"{r.Kind} ohne Pflichtwort · {r.Text}");  // ↳ Sagt, worum es geht
            Check(never.All(w=>!Starts(r.Text,w)),$"{r.Kind} mit gesperrtem Wort · {r.Text}");  // ↳ Stimmt in jeder Lage, „Eis“ trifft „Eiszapfen“, aber nicht „Leiser“
            Check(names.All(n=>!Starts(r.Text,n)),"nennt einen Haushalt · "+r.Text);  // ↳ Keine Namen
            Check(!blocked.IsMatch(r.Text.Normalize(NormalizationForm.FormKC)),"gesperrtes Wort · "+r.Text);  // ↳ Wie alle Inhaltsdaten
            Check(r.Text.Length is >=WarningBook.Shortest and <=WarningBook.Longest&&r.Text.EndsWith('.'),"Satz · "+r.Text);  // ↳ Ganzer Satz in der Länge der Tabelle
            Check(!WarningBook.Compose(r.Kind,r.Text).Contains("..",StringComparison.Ordinal),"doppelter Punkt · "+r.Text);  // ↳ Einleitung und Anweisung sauber getrennt
        }  // ↳ Ende der Einleitungen
        foreach(var (kind,lead,text) in Before){  // ↳ Bisheriger Wortlaut je Warnung
            Check(WarningBook.Compose(kind,lead)==text,"Rahmen weicht vom bisherigen Text ab · "+text);  // ↳ Kopf und Handlungsanweisung unverändert
            Check(kind=="lieferwagen"?WarningBook.Leads(kind).All(r=>r.Text!=lead):WarningBook.Leads(kind)[0].Text==lead,"bisherige Einleitung · "+kind);  // ↳ Bleibt als erste Zeile, nur die dreizeilige der Lieferwagen entfällt
        }  // ↳ Ende des Wortlauts
        Check(WarningBook.Frame("trocken").Head==Valley.DryStageName(1)+" · "&&WarningBook.Frame("nass").Head==Valley.WetStageName(1)+" · ","Köpfe wie die Namen der Stufen");  // ↳ Hofpost und Wirkungskette sprechen gleich
        foreach(var f in WarningBook.Warnings)Check(WarningBook.Leads(f.Kind).Count>=WarningBook.Fewest,"zu wenige Einleitungen · "+f.Kind);  // ↳ Mindestzahl je Warnung
        return string.Join(", ",WarningBook.Warnings.Select(f=>$"{f.Kind} {WarningBook.Leads(f.Kind).Count}"));  // ↳ Zahl je Warnung für die Ergebniszeile
    }  // ↳ Ende von Catalogue

    // Mischung: Jede Folge enthält jede Einleitung genau einmal, jede kommt auf einem der Höfe an erster Stelle, die Höfe
    // haben verschiedene Folgen, und die Folge hängt nur von der Weltzahl ab.
    static int Bags(){  // ↳ Prüft die Folgen auf 200 Weltzahlen
        int orders=int.MaxValue;  // ↳ Wenigste verschiedene Folgen über alle Warnungen
        foreach(var f in WarningBook.Warnings){  // ↳ Jede Warnung
            var leads=WarningBook.Leads(f.Kind).Select(r=>r.Text).ToHashSet();  // ↳ Alle Einleitungen dieser Warnung
            HashSet<string> first=[],seen=[];  // ↳ Erste Stellen und ganze Folgen
            for(uint seed=1;seed<=200;seed++){  // ↳ 200 Höfe
                var bag=Valley.WarningBag(seed,f.Kind);  // ↳ Folge dieses Hofs
                Check(bag.Length==leads.Count&&bag.Select(r=>r.Text).ToHashSet().SetEquals(leads),$"Folge {f.Kind} auf Hof {seed}");  // ↳ Jede Einleitung genau einmal
                Check(bag.Select(r=>r.Text).SequenceEqual(Valley.WarningBag(seed,f.Kind).Select(r=>r.Text)),"Folge nicht fest · "+f.Kind);  // ↳ Dieselbe Weltzahl, dieselbe Folge
                first.Add(bag[0].Text);seen.Add(string.Join("|",bag.Select(r=>r.Text)));  // ↳ Erste Stelle und Folge merken
            }  // ↳ Ende der Höfe
            Check(first.SetEquals(leads),$"{f.Kind}: {leads.Count-first.Count} Einleitungen nie an erster Stelle");  // ↳ Jede Einleitung erreichbar
            Check(seen.Count>=190,$"{f.Kind}: nur {seen.Count} verschiedene Folgen");  // ↳ Höfe unterscheiden sich
            orders=Math.Min(orders,seen.Count);  // ↳ Für die Ergebniszeile
        }  // ↳ Ende der Warnungen
        return orders;  // ↳ Wenigste verschiedene Folgen
    }  // ↳ Ende von Bags

    // Hofpost auf gespielten Höfen: Regen über dem Gewächshaus und drei Schneetage auf einem Hof, Trockene Tage und
    // Nasse Tage auf je einem frischen Hof. Jede Meldung trägt den Text des Tages aus WarningText.
    static (string glass,string[] snow,string dry,string wet) Hofpost(){  // ↳ Spielt die vier Warnungen
        var v=Valley.Create(61);v.F.Money=300;  // ↳ Genug Geld für Gewächshaus und Saat
        Work(v,v.Build("glass",new(4,4)));Plant(v,new(4,4),"radish");Plant(v,new(0,0),"radish");  // ↳ Ein Beet unter Glas und eines im Freiland
        v.BeginObserving();  // ↳ Hofpost ab hier
        string glass="";  // ↳ Text der Meldung zum Gewächshaus
        for(int n=0;n<4&&glass=="";n++){  // ↳ Höchstens vier Regentage
            Night(v,"rain");  // ↳ Regentag
            if(Today(v,BulletinKind.Warning,"water") is not {} note)continue;  // ↳ Der Boden im Freiland ist noch nicht feucht genug
            Check(note.Text==v.WarningText("glas")&&v.WarningLead("glas")==Valley.WarningBag(v.S.Seed,"glas")[(v.F.Day-1)%WarningBook.Leads("glas").Count].Text,  // ↳ Text des Tages, Stelle nach dem Tag
                $"Tag {v.F.Day} · Gewächshaus · {note.Text}");  // ↳ Mit dem gemeldeten Text
            glass=note.Text;  // ↳ Für die Ergebniszeile
        }  // ↳ Ende der Regentage
        Check(glass.EndsWith(" Bodenfeuchte prüfen.",StringComparison.Ordinal),"keine Meldung zum Beet unter Glas");  // ↳ Mit der bisherigen Handlungsanweisung
        // Speichern und Laden vor dem Sprung in den Winter: Danach passen Kalender und Tag nicht mehr zusammen, und der
        // Spielstand ließe sich nicht mehr speichern. Die Texte hängen nur an Weltzahl und Tag, nicht an der Jahreszeit.
        int draws=v.F.World.Draws;var bytes=ValleyStore.Encode(v);  // ↳ Zufallszüge und Spielstand vor dem Lesen
        var texts=WarningBook.Warnings.Select(f=>v.WarningText(f.Kind)).ToArray();  // ↳ Alle fünf Warnungen lesen
        Check(draws==v.F.World.Draws&&bytes.SequenceEqual(ValleyStore.Encode(v)),"Lesen bucht nichts und zieht nichts");  // ↳ Weder Buchung noch Zufallszug
        var copy=ValleyStore.Decode(bytes);  // ↳ Geladener Hof
        Check(WarningBook.Warnings.Select(f=>copy.WarningText(f.Kind)).SequenceEqual(texts),"gleich nach dem Laden");  // ↳ Alles folgt aus Weltzahl und Tag
        v.F.Calendar=3*v.F.Options.Length;  // ↳ Springt in den Winter, nur dort fällt Schnee
        List<string> snow=[];  // ↳ Texte der Schneetage
        for(int n=0;n<3;n++){  // ↳ Drei Schneetage nacheinander
            Night(v,"snow");  // ↳ Schneetag
            Check(v.F.Season==3&&Today(v,BulletinKind.Warning,"nature")?.Text==v.WarningText("schnee"),$"Tag {v.F.Day} · Schnee ohne Meldung des Tages");  // ↳ Text des Tages
            snow.Add(v.WarningLead("schnee"));  // ↳ Einleitung für die Ergebniszeile
        }  // ↳ Ende der Schneetage
        Check(snow.Distinct().Count()==3&&Today(v,BulletinKind.Warning,"nature")!.Text.EndsWith(" Prüfe Kälte und Standort deiner Kulturen.",StringComparison.Ordinal),"drei Schneetage, drei Einleitungen");  // ↳ Wechsel von Tag zu Tag
        string morning=v.WarningText("schnee");v.Advance(120/Valley.ClockRate);v.Observe();  // ↳ Zwei Spielstunden später
        Check(v.WarningText("schnee")==morning&&v.Notices.Count(n=>n.Day==v.F.Day&&n.Path=="nature")==1,"derselbe Text über den Tag, keine zweite Meldung");  // ↳ Die Hofpost fasst weiter zusammen

        var d=Valley.Create(29);d.BeginObserving();  // ↳ Frischer Hof für die Trockenheit
        string dry="";  // ↳ Text der Meldung zu den trockenen Tagen
        for(int n=0;n<DryLedger.Severe&&dry=="";n++){  // ↳ Sonnige Tage bis zur ersten Stufe
            Night(d,"sun");  // ↳ Tag ohne Niederschlag
            if(Today(d,BulletinKind.Supply,"chain") is {} note&&note.Text.StartsWith(WarningBook.Frame("trocken").Head,StringComparison.Ordinal)){  // ↳ Erste Stufe erreicht
                Check(d.DryDays==DryLedger.Spell&&note.Text==d.WarningText("trocken"),$"Tag {d.F.Day} · Trockene Tage · {note.Text}");dry=d.WarningLead("trocken");  // ↳ Text des Tages
            }  // ↳ Ende der Meldung
        }  // ↳ Ende der sonnigen Tage
        Check(dry!="","keine Meldung zu trockenen Tagen");  // ↳ Die Stufe meldet sich
        var w=Valley.Create(29);w.BeginObserving();  // ↳ Frischer Hof für die Nässe
        string wet="";  // ↳ Text der Meldung zu den nassen Tagen
        for(int n=0;n<4&&wet=="";n++){  // ↳ Regentage bis zur ersten Stufe
            Night(w,"rain");  // ↳ Regentag
            if(Today(w,BulletinKind.Supply,"chain") is {} note&&note.Text.StartsWith(WarningBook.Frame("nass").Head,StringComparison.Ordinal)){  // ↳ Erste Stufe erreicht
                Check(w.WetStage==1&&note.Text==w.WarningText("nass"),$"Tag {w.F.Day} · Nasse Tage · {note.Text}");wet=w.WarningLead("nass");  // ↳ Text des Tages
            }  // ↳ Ende der Meldung
        }  // ↳ Ende der Regentage
        Check(wet!="","keine Meldung zu nassen Tagen");  // ↳ Die Stufe meldet sich
        return (glass,[..snow],dry,wet);  // ↳ Belege für die Ergebniszeile
    }  // ↳ Ende von Hofpost
}  // ↳ Ende von WarningTests
