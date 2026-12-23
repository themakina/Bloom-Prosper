using Bloom;  // ↳ Nutzt Ergebnisse und Freigaben des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

// BP-066.11 · Börse im Tal. Neue Höfe führen für jede Ware ohne Rezept einen Kurs, der jede Nacht mit Schwung, Rückkehr
// zur Mitte, Rauschen aus Weltzahl, Tag und Ware sowie den laufenden Marktmeldungen weiterzieht. Die Probe spielt vier
// Höfe über 120 Tage und prüft Band und Promilleraster, die Nachfrage aus Kurs und Wochenmarkt, feste Nachfrage tagsüber,
// Eingekochtes mit seiner Zutat, Wetter, Zufallsfolge und Wochenmarkt wie ohne Börse, Hofpost und Talboten sowie
// Speichern und Laden mit offenen Anfragen. Dazu kommen die
// Wirkung einer Meldung auf zwei Kopien desselben Abends, die Modellwahl samt Rückfall, Anhalten und Fortsetzen mit der
// früheren Nachfrage des Kerns, das Einschalten auf einem bestehenden Hof und beschädigte Spielstände.
// Seit dem 23.12. prüft sie auch das Zusammenspiel mit Game.SupplyFactor: Der Kurs wirkt nur über die Nachfrage, Liefermenge
// und Knappheit des Tals genau einmal über den Mengenfaktor. Anlässe nennen jede Ware ohne Verb oder Zahlwort, das sich nach
// ihrem Namen richten müsste.
public static class MarketTests  // ↳ Bündelt die Proben der Börse im Tal.
{  // ↳ Beginn von MarketTests
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Börse · "+detail);}  // ↳ Bricht mit der Kennung dieser Probe ab.
    static Valley Reload(Valley v)=>FarmFixtures.CheckedReload(v,Check);  // ↳ Speichert, lädt und vergleicht die Bytes.
    static int rejected;  // ↳ Zahl der abgelehnten beschädigten Spielstände für die Ergebniszeile.
    static void Reject(Valley v,string what){  // ↳ Ein beschädigter Spielstand darf nicht gespeichert werden.
        try{ValleyStore.Encode(v);}catch(InvalidDataException){rejected++;return;}  // ↳ Die Ladeprüfung lehnt ab.
        throw new InvalidOperationException("Börse · beschädigter Spielstand angenommen · "+what);  // ↳ Sonst scheitert die Probe.
    }  // ↳ Ende von Reject
    static readonly MachineLoad Free=new(.11,4096,512,.1);  // ↳ Ein ruhiger Rechner für die Modellfrage.
    static readonly ModelEndpoint Device=new(true);  // ↳ Eingeschaltetes lokales Modell.
    static readonly uint[] Seeds=[1,263,9331,182971];  // ↳ Dieselben Welten wie die Langläufe der Wirkungsketten.
    // Lokaler Dienst, der wie ein abgelaufenes, unerreichbares oder unsinnig antwortendes Modell scheitert.
    sealed class Failure(ReplyKind kind):ILocalInference  // ↳ Ohne Netzwerk und ohne echte Wartezeit.
    {  // ↳ Beginn von Failure
        public Task<string> Complete(ModelQuery request,CancellationToken token)=>kind switch{  // ↳ Der echte Modelldienst bestimmt daraus die Fehlerart.
            ReplyKind.TimedOut=>Task.FromCanceled<string>(new CancellationToken(true)),  // ↳ Zeitlimit.
            ReplyKind.Error=>Task.FromException<string>(new IOException()),  // ↳ Dienst nicht erreichbar.
            _=>Task.FromResult("{}")};  // ↳ Antwort ohne zulässige Wahl.
    }  // ↳ Ende von Failure
    static string[] Traded(Valley v)=>Valley.Content.Goods.Keys.Where(k=>MarketTape.Traded(k)&&v.F.Market.ContainsKey(k)).ToArray();  // ↳ Waren mit eigenem Kurs.
    static Dictionary<string,double> Demand(Valley v)=>v.F.Market.ToDictionary(x=>x.Key,x=>x.Value.Interest);  // ↳ Nachfrage jeder Ware.
    static bool Same(Dictionary<string,double> a,Dictionary<string,double> b)=>a.Count==b.Count&&a.All(x=>b.TryGetValue(x.Key,out var y)&&y==x.Value);  // ↳ Genau gleiche Nachfrage.
    static string Percent(int permille)=>Valley.Percent(permille);  // ↳ Dieselbe Schreibweise wie im Spiel.
    // Anlass einer Art aus Boersenanlaesse.psv für den Zieltag, so wie die Kernregel ihn schreibt (BP-066.14).
    static string Cause(Valley v,string kind,int target,string key)=>MarketCauseBook.Compose(Valley.MarketCauseRowOn(v.S.Seed,kind,target).Text,Valley.Content.Goods[key].Name);  // ↳ Satz des Tages mit dem Namen der Ware.
    // Anlässe mit Ware: Namen stehen teils in der Einzahl (Möhre), teils in der Mehrzahl (Heidelbeeren). Ein Verb direkt nach
    // dem Namen oder ein Zahlwort davor passt nie zu allen. Bis zum 23.12. hieß es etwa „erste Möhre sind gefragt“.
    internal static bool Neutral(string text,string name)=>  // ↳ Für Börse und Spielleitung.
        !new[]{" wird"," ist"," sind"," steht"," liegt"}.Any(verb=>text.Contains(name+verb,StringComparison.Ordinal))&&  // ↳ Kein Verb, das sich nach der Ware richtet.
        !new[]{"erste ","Viel ","Viele "}.Any(word=>text.Contains(word+name,StringComparison.Ordinal));  // ↳ Kein Zahlwort vor der Ware.
    static readonly System.Globalization.CultureInfo German=System.Globalization.CultureInfo.GetCultureInfo("de-DE");  // ↳ Deutsches Komma in der Ergebniszeile.

    public static void Run()  // ↳ Führt alle Proben aus und meldet das Ergebnis.
    {  // ↳ Beginn von Run
        rejected=0;  // ↳ Zählt nur diesen Lauf.
        Founding();  // ↳ Gründung, Zufallsfolge, Wiederholbarkeit.
        var course=Course();  // ↳ Vier Höfe über 120 Tage.
        var effect=Effect();  // ↳ Wirkung einer Meldung gegen einen ruhigen Markttag.
        Glut();  // ↳ Verkaufte Ware drückt den Kurs.
        ModelChoice().GetAwaiter().GetResult();  // ↳ Modellwahl und Rückfall.
        Toggle();  // ↳ Anhalten, Fortsetzen und Einschalten.
        Broken();  // ↳ Beschädigte Spielstände.
        Console.WriteLine($"OK BÖRSE · {Seeds.Length} Höfe je 120 Tage · Kurse in ganzen Promille höchstens 18 % vom Mittel, nachts höchstens 6 % · Nachfrage aus Kurs und Wochenmarkt im Band 0,82 bis 1,18 und tagsüber fest · "+  // ↳ Band, Raster und Wochenmarkt.
            $"Preis aus Kurs, Liefermenge und Knappheit, an {course.Supplied} Warentagen mit Angebot und {course.Scarce} mit Knappheit · Anlässe passen zu Waren in Einzahl und Mehrzahl · "+  // ↳ Zusammenspiel mit Game.SupplyFactor und Wortlaut (BP-066.11).
            $"mittlere Tagesbewegung {course.Mean.ToString("0.0",German)} % · {course.Started} Marktmeldungen in {course.Kinds} Arten, an {course.Quiet} % der Tage ohne laufende Meldung · "+  // ↳ Dynamik.
            $"Talindex {Valley.IndexText(course.Low)} bis {Valley.IndexText(course.High)} · {effect} · Wetter, Zufallsfolge und Wochenmarkt wie ohne Börse · "+  // ↳ Wirkung und Unabhängigkeit.
            $"Modell wählt einmal am Tag aus der Auswahl, Rückfall bei Zeitlimit, Dienstfehler und ungültiger Antwort · Anhalten mit der früheren Nachfrage, Fortsetzen ab morgen früh · "+  // ↳ Modell und Schalter.
            $"{rejected} beschädigte Spielstände abgelehnt");  // ↳ Ladeprüfung.
    }  // ↳ Ende von Run

    // Valley.Create bleibt ohne Börse. Ein neuer Hof beginnt mit ihr, zieht aber keine Zufallszahl des Hofs.
    static void Founding()  // ↳ Gründung und Unabhängigkeit.
    {  // ↳ Beginn von Founding
        var old=Valley.Create(263);  // ↳ Probenhof wie bisher.
        Check(old.Tape==null&&!old.MarketOn&&old.MarketLine()==""&&old.Finish().Ok&&old.Tape==null,"Valley.Create bleibt ohne Börse");  // ↳ Alte Regel unverändert.
        var v=Valley.NewFarm(263);  // ↳ Gründung wie im Spiel.
        Check(v.Tape is {Paused:false,Index.Count:1,Running.Count:0,Course.Count:0,Drift.Count:0} t&&t.Since==v.F.Day&&v.MarketOn&&v.MarketLine()=="","Neuer Hof beginnt mit der Börse");  // ↳ Noch ohne Bewegung, alle Kurse in der Mitte.
        Check(v.MarketChoices.Count>=1&&v.MarketChoices.Any(n=>n.Kind==MarketNews.Calm)&&v.MarketTomorrow==v.MarketChoices[0]&&  // ↳ Die stärkste Meldung gilt.
            v.MarketChoices.All(n=>n.Day==v.F.Day+1)&&v.MarketSource=="Kernregel","Auswahl für morgen am ersten Tag");  // ↳ Für morgen, von der Kernregel.
        var bare=Reload(v);bare.S.Tape=null;  // ↳ Derselbe Hof ohne Börse.
        var weekly=Traded(v).Where(k=>Valley.Content.Goods[k].WeeklyDemand).ToArray();  // ↳ Wochenmarktware mit eigenem Kurs.
        int lifted=0,lowered=0;  // ↳ Tage mit Wochenmarkt und Tage danach.
        for(int day=0;day<40;day++){  // ↳ Vierzig Nächte nebeneinander.
            Check(v.Finish().Ok&&bare.Finish().Ok,"Tagesabschluss ohne Spielzug");  // ↳ Beide Höfe schlafen.
            Check(v.F.Weather==bare.F.Weather&&v.F.Forecast==bare.F.Forecast&&v.F.Rng==bare.F.Rng,$"Tag {v.F.Day} · Wetter und Zufallsfolge wie ohne Börse");  // ↳ Kein zusätzlicher Zufallszug.
            var calm=weekly.Where(k=>v.CalendarDemand(k,v.F.Day)==0).ToArray();  // ↳ Waren ohne Dorftermin, ihre Nachfrage ohne Börse ist der reine Wochentag.
            foreach(var k in calm)Check(v.F.Market[k].Interest==Math.Clamp(bare.F.Market[k].Interest*MarketTape.Interest(v.CourseLevel(k)),.82,1.18),$"Tag {v.F.Day} · {k} · Wochenmarkt wie ohne Börse, Kurs obendrauf");  // ↳ Der Wochentag des Kerns bleibt.
            double day1=bare.F.Market[calm[0]].Interest;  // ↳ Wochenmarkt des Kerns ohne Börse.
            if(day1>1){lifted++;Check(v.MarketWeekday==120,"Wochenmarkt im Fenster");}else if(day1<1){lowered++;Check(v.MarketWeekday==-80,"Tag nach dem Wochenmarkt im Fenster");}else Check(v.MarketWeekday==0,"Tag ohne Wochenmarkt");  // ↳ Dieselbe Regel für die Anzeige.
        }  // ↳ Ende der Nächte
        Check(weekly.Length>0&&lifted==12&&lowered==5,$"Wochenmarkt an {lifted} Tagen, Tag danach {lowered}-mal in vierzig Nächten");  // ↳ Tage 2 bis 41: zwölf Freitage und Samstage, fünf Montage wie im Kern.
        Check(!Same(Demand(v),Demand(bare)),"Die Börse bewegt die Nachfrage");  // ↳ Die Börse wirkt.
        var wg=Valley.Content.Goods[weekly[0]];  // ↳ Eine Wochenmarktware für den Schub eines Dorftermins.
        Check(Valley.DemandOf(wg,6,40,45)==Math.Clamp(Valley.DemandOf(wg,6,40)*(1+45/1000d),.82,1.18)&&Valley.DemandOf(wg,6,40,0)==Valley.DemandOf(wg,6,40)&&  // ↳ Schub auf Kurs und Wochentag, ohne Termin unverändert.
            Valley.DemandOf(wg,6,170,60)==1.18&&Valley.DemandOf(wg,2,-180,-60)==.82,"Ein Dorftermin hebt oder senkt die Nachfrage nur im Band");  // ↳ Auch am Rand bleibt das Band.
        var x=Valley.NewFarm(9331);var y=Valley.NewFarm(9331);  // ↳ Zwei gleiche Höfe.
        for(int day=1;day<=30;day++){  // ↳ Dreißig Nächte.
            Check(x.Finish().Ok&&y.Finish().Ok,"Gleiche Nächte");  // ↳ Beide schlafen.
            if(day==15)y=Reload(y);  // ↳ Einer wird mitten im Lauf gespeichert und geladen.
        }  // ↳ Ende der Nächte
        Check(Same(Demand(x),Demand(y))&&System.Text.Json.JsonSerializer.Serialize(x.Tape,Data.Json)==System.Text.Json.JsonSerializer.Serialize(y.Tape,Data.Json),"Gleicher Hof, gleiche Kurse, auch nach dem Laden");  // ↳ Wiederholbar.
    }  // ↳ Ende von Founding

    // Vier Höfe über 120 Tage ohne Spielzug, mit Speichern und Laden alle zwanzig Tage.
    static (double Mean,int Started,int Kinds,int Quiet,int Low,int High,int Supplied,int Scarce) Course()  // ↳ Band, Raster, Dynamik, Hofpost, Talbote und Preis aus Kurs und Angebot.
    {  // ↳ Beginn von Course
        int days=0,moves=0,sum=0,started=0,quiet=0,low=1000,high=1000,supplied=0,scarce=0;  // ↳ Zähler über alle Höfe, dazu Warentage mit Angebot und mit Knappheit.
        var kinds=new HashSet<string>();  // ↳ Begonnene Arten von Meldungen.
        foreach(var seed in Seeds){  // ↳ Jede Welt einzeln.
            var v=Valley.NewFarm(seed);  // ↳ Neuer Hof mit Börse.
            var traded=Traded(v);  // ↳ Waren mit eigenem Kurs.
            Check(v.F.Options.Market,$"Hof {seed} · Markt mit Liefermenge und Knappheit");  // ↳ Sonst gälte der Grundpreis ohne Mengenfaktor.
            var still=traded.ToDictionary(k=>k,_=>0);  // ↳ Nächte ohne Bewegung je Ware.
            int news=0;  // ↳ Begonnene Meldungen dieses Hofs.
            for(int day=1;day<=120;day++){  // ↳ Hundertzwanzig Nächte.
                var noon=traded.ToDictionary(k=>k,v.CourseLevel);  // ↳ Kurse am Tag vor der Nacht.
                if(day%10==0){  // ↳ An einigen Tagen läuft die Uhr bis zum Abend.
                    var morning=Demand(v);v.Advance(600/Valley.ClockRate);  // ↳ Zehn Spielstunden ohne Tageswechsel.
                    Check(v.F.Day==day&&Same(morning,Demand(v)),$"Hof {seed} · Tag {v.F.Day} · Nachfrage tagsüber fest");  // ↳ Anfragen des Tages behalten ihren Eröffnungskurs.
                }  // ↳ Ende des Tagesgangs
                Check(v.Finish().Ok,$"Hof {seed} · Tag {v.F.Day} · Tagesabschluss");  // ↳ Nacht ohne Spielzug.
                days++;  // ↳ Zählt den Tag.
                foreach(var k in traded){  // ↳ Jede Ware mit Kurs.
                    var q=v.F.Market[k];int level=v.CourseLevel(k),move=level-noon[k];  // ↳ Neuer Kurs und Bewegung der Nacht.
                    Check(Math.Abs(level)<=MarketTape.Band&&q.Interest is >=.82 and <=1.18&&Valley.DemandOf(Valley.Content.Goods[k],v.F.Day,level,v.CalendarDemand(k,v.F.Day))==q.Interest,$"Hof {seed} · {k} · Nachfrage aus Kurs und Wochenmarkt im Band");  // ↳ Anfragen finden ihren Eröffnungskurs.
                    Check(Math.Abs(move)<=MarketTape.Step&&move==v.CourseMove(k),$"Hof {seed} · {k} · Bewegung begrenzt und als Schwung gespeichert");  // ↳ Höchstens 6 % je Nacht.
                    moves++;sum+=Math.Abs(move);if(move==0)still[k]++;  // ↳ Für Mittelwert und Stillstand.
                    var good=Valley.Content.Goods[k];int gap=Math.Clamp(v.Scarcity(k),0,100);  // ↳ Knappheit des Tals wie im Preisweg des Kerns.
                    decimal basis=good.Base*(Decimals.From(q.Interest)*(good.Season.Contains(v.F.Season)?1.12m:1))*(Math.Max(.55m,1-q.Supply*.032m)*(100+gap)/100);  // ↳ Kurs nur in der Nachfrage, Liefermenge und Knappheit genau einmal im Mengenfaktor (Game.SupplyFactor).
                    Check(v.Game.Price(k,1)==Math.Max(.01m,Euro.Round(basis)),$"Hof {seed} · Tag {v.F.Day} · {k} · Preis aus Kurs, Liefermenge und Knappheit");  // ↳ Kein zweiter Aufschlag über den Kurs, keine Meldung im Mengenfaktor.
                    if(q.Supply>0)supplied++;if(gap>0)scarce++;  // ↳ Zählt Warentage, an denen Angebot oder Knappheit mitwirken.
                }  // ↳ Ende der Waren
                foreach(var (k,g) in Valley.Content.Goods)  // ↳ Eingekochtes und Gläser.
                    if(Valley.Content.Recipe(k)&&v.F.Market.TryGetValue(k,out var jar)&&v.F.Market.TryGetValue(g.Input,out var input))  // ↳ Mit Zutat im Markt.
                        Check(jar.Interest==input.Interest,$"Hof {seed} · {k} folgt dem Kurs seiner Zutat");  // ↳ Wie in der Nacht des Kerns.
                low=Math.Min(low,v.TalIndex);high=Math.Max(high,v.TalIndex);  // ↳ Spanne des Talindex.
                foreach(var n in v.MarketToday.Where(n=>n.Day==v.F.Day)){  // ↳ Heute begonnene Meldungen.
                    started++;news++;kinds.Add(n.Kind);  // ↳ Zählt Meldung und Art.
                    Check(v.Notices.Any(b=>b.Day==v.F.Day&&b.Kind==BulletinKind.Market&&b.Text.StartsWith("Börse · "+n.Cause,StringComparison.Ordinal)),$"Hof {seed} · Hofpost nennt {n.Id}");  // ↳ Meldung am Morgen.
                }  // ↳ Ende der Meldungen
                if(v.MarketToday.Count==0)quiet++;  // ↳ Tage ohne laufende Meldung.
                string line=v.MarketLine();  // ↳ Börsenzeile im Talboten.
                Check(line.StartsWith("Börse · Talindex ",StringComparison.Ordinal)&&v.Edition().Contains(line),$"Hof {seed} · Talbote mit Börsenzeile");  // ↳ Ersetzt die Preiszeile.
                Check(v.MarketCandidates(v.F.Day+1).Select(c=>c.News).SequenceEqual(v.Tape!.Options)&&v.Tape.Options.All(n=>n.Day==v.F.Day+1),$"Hof {seed} · Auswahl folgt allein aus dem Stand des Morgens");  // ↳ Fest bis Mitternacht.
                foreach(var n in v.Tape.Options.Where(n=>n.Kind!=MarketNews.Calm))  // ↳ Jeder Anlass der Auswahl, nicht nur der gewählte.
                    Check(Neutral(n.Cause,Valley.Content.Goods[n.Item].Name),$"Hof {seed} · Tag {v.F.Day} · Anlass passt nicht zu jeder Ware · {n.Cause}");  // ↳ Bis zum 23.12. etwa „Saisonauftakt: erste Möhre sind gefragt“.
                if(day%20==0)v=Reload(v);  // ↳ Speichern und Laden prüft auch offene Anfragen und Verträge.
            }  // ↳ Ende der Nächte
            Check(news>=15,$"Hof {seed} · nur {news} Marktmeldungen in 120 Tagen");  // ↳ Das Tal bleibt lebendig.
            Check(still.All(x=>x.Value<=60),$"Hof {seed} · {still.OrderByDescending(x=>x.Value).First().Key} bleibt zu oft unbewegt");  // ↳ Keine Ware erstarrt.
        }  // ↳ Ende der Welten
        double mean=sum/(double)moves/10;  // ↳ Mittlere Bewegung in Prozent.
        Check(kinds.Count>=5,$"nur {kinds.Count} Arten von Marktmeldungen");  // ↳ Verschiedene Anlässe.
        Check(mean is >=1 and <=4,$"mittlere Tagesbewegung {mean:0.00} % außerhalb von 1 bis 4 %");  // ↳ Bewegt, aber nicht wild.
        Check(high-low>=10,"Talindex bewegt sich kaum");  // ↳ Der Index lebt.
        Check(supplied>0&&scarce>0,$"Preisprobe ohne Liefermenge ({supplied}) oder Knappheit ({scarce})");  // ↳ Beide Wege des Mengenfaktors kamen vor.
        return (mean,started,kinds.Count,quiet*100/days,low,high,supplied,scarce);  // ↳ Für die Ergebniszeile.
    }  // ↳ Ende von Course

    // Zwei Kopien desselben Abends: eine mit der Meldung der Kernregel, eine mit dem ruhigen Markttag. In den Folgenächten
    // wählen beide den ruhigen Markttag. Alle anderen Waren laufen gleich, die Ware der Meldung steigt oder fällt gegenüber.
    static string Effect()  // ↳ Wirkung einer Meldung.
    {  // ↳ Beginn von Effect
        foreach(var seed in Seeds){  // ↳ Erste Welt mit passender Meldung.
            var v=Valley.NewFarm(seed);  // ↳ Neuer Hof.
            for(int day=0;day<60;day++){  // ↳ Höchstens sechzig Nächte bis zur Meldung.
                Check(v.Finish().Ok,"Tagesabschluss");  // ↳ Nacht ohne Spielzug.
                if(v.MarketTomorrow is not {Kind:not MarketNews.Calm} pick)continue;  // ↳ Nur eine Meldung mit Ware.
                var a=Reload(v);var b=Reload(v);  // ↳ Zwei gleiche Kopien.
                Check(b.ChooseMarketNews(MarketNews.Calm).Ok&&b.MarketTomorrow is {Kind:MarketNews.Calm}&&b.MarketSource=="Lokales Modell","Ruhiger Markttag als andere Wahl");  // ↳ Wie eine Modellwahl.
                int level=a.CourseLevel(pick.Item),gap=0,most=0;  // ↳ Kurs am Abend und größter Abstand.
                for(int night=1;night<=pick.Days+3;night++){  // ↳ Laufzeit der Meldung und drei Nächte danach.
                    Check(a.Finish().Ok&&b.Finish().Ok,"Nacht beider Kopien");  // ↳ Gleiches Wetter, gleiches Rauschen.
                    foreach(var k in Traded(a))if(k!=pick.Item)Check(a.F.Market[k].Interest==b.F.Market[k].Interest,$"{k} unberührt von der Meldung zu {pick.Item}");  // ↳ Nur die Ware der Meldung weicht ab.
                    gap=a.CourseLevel(pick.Item)-b.CourseLevel(pick.Item);  // ↳ Abstand der Kurse.
                    if(Math.Abs(gap)>Math.Abs(most))most=gap;  // ↳ Größter Abstand.
                    if(night==1&&Math.Abs(b.CourseMove(pick.Item))<MarketTape.Step&&Math.Abs(level+b.CourseMove(pick.Item))<MarketTape.Band){  // ↳ Ohne Grenze in der ersten Nacht.
                        int first=Math.Clamp(b.CourseMove(pick.Item)+pick.Impulse(pick.Day),-MarketTape.Step,MarketTape.Step);  // ↳ Schub des ersten Tags auf dieselbe Bewegung.
                        Check(a.CourseMove(pick.Item)==Math.Clamp(level+first,-MarketTape.Band,MarketTape.Band)-level,"Erste Nacht genau um den Schub verschoben");  // ↳ Rechnet die Nacht nach.
                    }  // ↳ Ende der ersten Nacht
                    foreach(var w in new[]{a,b})if(w.MarketChoices.Count>0)Check(w.ChooseMarketNews(MarketNews.Calm).Ok,"Folgenacht ruhig");  // ↳ Keine weitere Meldung stört den Vergleich.
                }  // ↳ Ende der Nächte
                Check(Math.Sign(most)==Math.Sign(pick.Push)&&Math.Abs(most)>=Math.Abs(pick.Peak)/2,$"{pick.Id} · Abstand {most} statt etwa {pick.Peak} Promille");  // ↳ Richtung und Größe.
                return $"{MarketPulse.Name(pick.Kind)} {Valley.Content.Goods[pick.Item].Name} {Percent(most)} gegen ruhigen Markttag (Vorschau {Percent(pick.Peak)})";  // ↳ Für die Ergebniszeile.
            }  // ↳ Ende der Suche
        }  // ↳ Ende der Welten
        throw new InvalidOperationException("Börse · keine Marktmeldung in sechzig Tagen");  // ↳ Ohne Meldung keine Probe.
    }  // ↳ Ende von Effect

    // Viel verkaufte Ware im Tal führt zur Meldung „Überangebot“ für diese Ware. Die Probe hebt das Angebot nur auf einer
    // Kopie, die nie gespeichert wird, und vergleicht die Auswahl der Kernregel.
    static void Glut()  // ↳ Angebot als Anlass.
    {  // ↳ Beginn von Glut
        var v=Valley.NewFarm(263);  // ↳ Neuer Hof.
        for(int day=0;day<5;day++)Check(v.Finish().Ok,"Tagesabschluss");  // ↳ Einige Tage Börse.
        string k=Traded(v).First(x=>v.Tape!.Running.All(n=>n.Item!=x));  // ↳ Ware ohne laufende Meldung.
        var copy=Reload(v);copy.F.Market[k].Supply=20;  // ↳ Zwanzig verkaufte Stück im Tal.
        var top=copy.MarketCandidates(copy.F.Day+1)[0].News;  // ↳ Stärkste Meldung für morgen.
        Check(top.Id=="angebot."+k&&top.Push<0&&top.Cause==Cause(copy,"angebot",copy.F.Day+1,k),$"Zwanzig Stück {k} im Tal ergeben ein Überangebot · {top.Cause}");  // ↳ Mehr Ware, fallender Kurs, Satz der Art angebot für den Zieltag.
        Check(v.MarketCandidates(v.F.Day+1).All(c=>c.News.Id!="angebot."+k||c.News.Cause!=Cause(v,"angebot",v.F.Day+1,k)),"Ohne Verkäufe kein Überangebot aus Verkäufen");  // ↳ Gegenprobe: höchstens gute Ernte oder Lieferung eines Nachbarhofs.
        // Saisonauftakt: Am ersten Tag einer Jahreszeit zieht die wertvollste neue Ware an. Der Anlass nennt sie ohne Zahlwort.
        var opening=Enumerable.Range(v.F.Day+1,4*Math.Max(1,v.F.Options.Length)).SelectMany(day=>v.MarketCandidates(day)).Select(c=>c.News).FirstOrDefault(n=>n.Kind=="saison"&&n.Push>0);  // ↳ Erste Auswahl mit Saisonauftakt in den nächsten vier Jahreszeiten.
        Check(opening!=null&&opening.Cause==Cause(v,"auftakt",opening.Day,opening.Item),$"Saisonauftakt · {opening?.Cause}");  // ↳ Satz der Art auftakt für den Zieltag. Bis zum 23.12. „erste Möhre sind gefragt“.
    }  // ↳ Ende von Glut

    // Die Kernregel steht am Morgen fest. Ein freigegebenes Modell darf einmal am Tag eine andere Meldung derselben Auswahl
    // wählen. Scheitert es, bleibt die Kernregel und ist für heute abgeschlossen.
    static async Task ModelChoice()  // ↳ Modellwahl und Rückfall.
    {  // ↳ Beginn von ModelChoice
        static BloomTicket? Ask(Valley v){  // ↳ Rückfrage zur Marktmeldung, andere Tagesentscheidungen werden übersprungen.
            while(v.Brain.NextDaily() is {} t)if(t.Spec.Id==MarketPulse.Key)return t;  // ↳ Nimmt nur die Börse.
            return null;  // ↳ Heute keine Rückfrage.
        }  // ↳ Ende von Ask
        var v=Valley.NewFarm(263);  // ↳ Neuer Hof.
        Check(Valley.NewFarm(263).Brain.Prepare(new(MarketPulse.Key,0)) is {Available:true}&&!Valley.Create(263).Brain.Prepare(new(MarketPulse.Key,0))!.Available,"Vorschau nur mit Börse");  // ↳ Ohne Börse keine Wahl.
        Check(v.ConfigureMind("economy",new(Assistance.Autonomous)).Ok,"Freigabe Bloom Economy");  // ↳ Täglich automatisch.
        BloomTicket? ask=null;  // ↳ Gesuchte Rückfrage.
        for(int day=0;day<30&&ask==null;day++){  // ↳ Bis zu einer Auswahl, in der das Modell anders wählt.
            Check(v.Finish().Ok,"Tagesabschluss");  // ↳ Nacht.
            if(v.MarketChoices.Count>=2&&v.MarketChoices[^1].Id!=v.Tape!.Next)ask=Ask(v);  // ↳ Das Prüfmodell wählt die letzte Meldung.
        }  // ↳ Ende der Suche
        Check(ask!=null,"Rückfrage zur Marktmeldung");  // ↳ Die Börse fragt nach.
        string native=v.Tape!.Next!,last=v.MarketChoices[^1].Id;  // ↳ Wahl der Kernregel und Wahl des Prüfmodells.
        Check(ask!.State.Settled&&ask.Selected==native&&ask.State.Options.Count==v.MarketChoices.Count,"Rückfrage nennt die Kernwahl und die ganze Auswahl");  // ↳ Dieselbe Auswahl.
        var before=ValleyStore.Encode(v);  // ↳ Stand vor der Antwort.
        var echo=new ReasoningTests.Echo();var service=new MindService(echo);  // ↳ Prüfmodell ohne Netzwerk.
        var answer=await v.Brain.AskLocal(ask,Device,Free,service:service);  // ↳ Echte Auftragsprüfung.
        Check(answer.Kind==ReplyKind.Local&&echo.Last.Contains(MarketPulse.Key)&&echo.Last.Contains("Talindex")&&!echo.Last.Contains(v.S.People[2].Name)&&before.SequenceEqual(ValleyStore.Encode(v)),"Modellkontext ohne Namen und ohne Wirkung");  // ↳ Frage ändert nichts.
        Check(v.Brain.Revise(ask,answer).Ok&&v.Tape.Next==last&&v.Tape is {Final:true,ByModel:true}&&v.MarketSource=="Lokales Modell","Modell wählt eine andere Meldung");  // ↳ Über denselben Fachbefehl.
        Check(v.Brain.Trail[^1] is {Action:MarketPulse.Key,Source:ReplyKind.Local,Changed:false} line&&DecisionNames.Title(line.Action)=="Marktmeldung"&&DecisionNames.Source(line)=="Lokales Modell","Protokoll nennt die Marktmeldung");  // ↳ Nachvollziehbar.
        Check(!v.Brain.Revise(ask,answer).Ok&&Ask(v)==null&&!v.Brain.Prepare(new(MarketPulse.Key,0))!.Available&&!v.ChooseMarketNews(native).Ok,"Nur eine Wahl am Tag");  // ↳ Keine zweite Änderung.
        v=Reload(v);  // ↳ Die Wahl übersteht das Laden.
        Check(v.Tape is {Final:true,ByModel:true}&&v.Tape.Next==last,"Modellwahl gespeichert");  // ↳ Mit Herkunft.
        var chosen=v.MarketTomorrow!;  // ↳ Die gewählte Meldung.
        Check(v.Finish().Ok,"Nacht nach der Wahl");  // ↳ Die Meldung beginnt.
        Check(chosen.Kind==MarketNews.Calm?v.MarketToday.All(n=>n.Day<v.F.Day):v.MarketToday.Any(n=>n.Id==chosen.Id&&n.Day==v.F.Day),"Gewählte Meldung beginnt am Morgen");  // ↳ Die Wahl wirkt.
        Check(v.Tape is {Final:false,ByModel:false}&&v.MarketSource=="Kernregel","Neuer Tag, neue Kernwahl");  // ↳ Jeden Tag neu.
        foreach(var kind in new[]{ReplyKind.TimedOut,ReplyKind.Error,ReplyKind.Invalid}){  // ↳ Drei Arten des Scheiterns.
            var w=Valley.NewFarm(9331);  // ↳ Eigener Hof je Fall.
            Check(w.ConfigureMind("economy",new(Assistance.Autonomous)).Ok,"Freigabe");  // ↳ Täglich automatisch.
            BloomTicket? t=null;  // ↳ Rückfrage.
            for(int day=0;day<30&&t==null;day++){Check(w.Finish().Ok,"Tagesabschluss");if(w.MarketChoices.Count>=2)t=Ask(w);}  // ↳ Tag mit Auswahl.
            Check(t!=null,"Rückfrage für den Rückfall");  // ↳ Die Börse fragt nach.
            string kept=w.Tape!.Next!;int trail=w.Brain.Trail.Count;  // ↳ Wahl und Protokoll vorher.
            var failed=await w.Brain.AskLocal(t!,Device,Free,service:new MindService(new Failure(kind)));  // ↳ Das Modell scheitert.
            Check(failed.Kind==kind,"Erwarteter Ausfall "+kind);  // ↳ Kein bloßer Budgetabbruch.
            Check(w.Brain.Revise(t!,failed).Ok&&!w.Brain.Revise(t!,failed).Ok&&w.Tape is {Final:true,ByModel:false}&&w.Tape.Next==kept&&w.MarketSource=="Kernregel",$"{kind} · Kernregel bleibt und ist abgeschlossen");  // ↳ Genau einmal.
            Check(w.Brain.Trail.Count==trail&&Ask(w)==null,$"{kind} · kein zusätzlicher Modellentscheid, keine zweite Rückfrage");  // ↳ Protokoll unverändert.
            w=Reload(w);  // ↳ Der Abschluss übersteht das Laden.
            Check(w.Tape is {Final:true,ByModel:false}&&w.Tape.Next==kept&&w.Finish().Ok&&w.Tape is {Final:false},$"{kind} · Abschluss gespeichert, neuer Tag offen");  // ↳ Gilt nur für heute.
        }  // ↳ Ende der Fehlerfälle
    }  // ↳ Ende von ModelChoice

    // Anhalten lässt die Preise von heute stehen. Danach gilt die frühere Nachfrage des Kerns genau wie ohne Börse. Fortsetzen
    // wirkt ab morgen früh. Ein bestehender Hof ohne Börse kann sie einschalten.
    static void Toggle()  // ↳ Schalter der Börse.
    {  // ↳ Beginn von Toggle
        var v=Valley.NewFarm(182971);  // ↳ Neuer Hof.
        for(int day=0;day<12;day++)Check(v.Finish().Ok,"Tagesabschluss");  // ↳ Börse mit Verlauf.
        var t=v.Tape!;int since=t.Since;  // ↳ Laufende Börse.
        var noon=Demand(v);var drift=new Dictionary<string,int>(t.Drift);var course=new Dictionary<string,int>(t.Course);  // ↳ Preise, Schwung und Kurse vor dem Anhalten.
        var view=ValleyStore.Encode(v);  // ↳ Stand vor dem Ansehen.
        _=v.MarketLine();_=v.MarketMovers(true,5);_=v.MarketMovers(false,5);_=v.MarketCandidates(v.F.Day+1);_=v.MarketFacts();_=v.Edition().ToList();  // ↳ Alles, was Fenster und Modell lesen.
        foreach(var n in v.MarketChoices)_=v.NewsLabel(n);_=v.Brain.Prepare(new(MarketPulse.Key,0));  // ↳ Texte und Vorschau.
        Check(view.SequenceEqual(ValleyStore.Encode(v)),"Ansehen verändert nichts");  // ↳ Keine Wirkung.
        Check(v.SetMarketCourses(false).Ok&&!v.MarketOn&&t is {Paused:true,Options.Count:0,Next:null}&&Same(noon,Demand(v))&&v.MarketLine()==""&&!v.SetMarketCourses(false).Ok,"Anhalten lässt die Preise von heute stehen");  // ↳ Einmal und ohne Preisänderung.
        Check(!v.Brain.Prepare(new(MarketPulse.Key,0))!.Available,"Angehalten ohne Marktmeldung");  // ↳ Keine Wahl.
        v=Reload(v);var bare=Reload(v);bare.S.Tape=null;  // ↳ Derselbe Hof ohne Börse.
        for(int day=0;day<5;day++){  // ↳ Fünf angehaltene Nächte.
            Check(v.Finish().Ok&&bare.Finish().Ok,"Angehaltene Nacht");  // ↳ Beide schlafen.
            Check(Same(Demand(v),Demand(bare))&&v.F.Rng==bare.F.Rng&&v.MarketLine()==""&&!v.Notices.Any(n=>n.Day==v.F.Day&&n.Text.StartsWith("Börse · ",StringComparison.Ordinal)),"Angehalten gilt die frühere Nachfrage des Kerns");  // ↳ Wie ohne Börse.
        }  // ↳ Ende der Nächte
        Check(v.Tape!.Drift.Count==drift.Count&&drift.All(d=>v.Tape.Drift[d.Key]==d.Value)&&course.Count>0&&v.Tape.Course.Count==course.Count&&course.All(c=>v.Tape.Course[c.Key]==c.Value)&&  // ↳ Kurse und Schwung wie beim Anhalten.
            v.Tape.Running.All(n=>v.F.Day-n.Day<n.Days),"Kurse und Schwung bleiben, abgelaufene Meldungen entfallen");  // ↳ Kein Neustart durch Anhalten.
        noon=Demand(v);  // ↳ Preise vor dem Fortsetzen.
        Check(v.SetMarketCourses(true).Ok&&v.MarketOn&&Same(noon,Demand(v))&&v.Tape is {Index.Count:1,Options.Count:>0}&&v.Tape.Since==since&&!v.SetMarketCourses(true).Ok,"Fortsetzen ab morgen früh");  // ↳ Heute unverändert.
        v=Reload(v);  // ↳ Fortsetzen übersteht das Laden.
        Check(v.Finish().Ok&&Traded(v).All(k=>Valley.DemandOf(Valley.Content.Goods[k],v.F.Day,v.CourseLevel(k),v.CalendarDemand(k,v.F.Day))==v.F.Market[k].Interest)&&v.MarketLine()!="","Nachfrage nach dem Fortsetzen wieder aus Kurs und Wochenmarkt");  // ↳ Die Börse läuft.
        var old=Valley.Create(263);  // ↳ Bestehender Hof ohne Börse.
        Check(old.Finish().Ok&&old.SetMarketCourses(true).Ok&&old.Tape is {Index.Count:1,Paused:false}&&old.Tape.Since==old.F.Day&&old.MarketOn,"Bestehender Hof schaltet die Börse ein");  // ↳ Beginnt heute.
        old=Reload(old);  // ↳ Speichern und Laden.
        Check(old.Finish().Ok&&old.MarketLine().StartsWith("Börse · Talindex ",StringComparison.Ordinal)&&Traded(old).All(k=>Valley.DemandOf(Valley.Content.Goods[k],old.F.Day,old.CourseLevel(k),old.CalendarDemand(k,old.F.Day))==old.F.Market[k].Interest),"Eingeschaltete Börse bewegt die Kurse ab der nächsten Nacht");  // ↳ Wirkt.
    }  // ↳ Ende von Toggle

    // Jede Verletzung der Regeln der Börse lässt Speichern und Laden scheitern.
    static void Broken()  // ↳ Beschädigte Spielstände.
    {  // ↳ Beginn von Broken
        var v=Valley.NewFarm(263);  // ↳ Neuer Hof.
        for(int day=0;day<40&&v.Tape is not {Running.Count:>0,Options.Count:>1,Drift.Count:>0};day++)Check(v.Finish().Ok,"Tagesabschluss");  // ↳ Bis Meldung, Auswahl und Schwung vorhanden sind.
        Check(v.Tape is {Running.Count:>0,Options.Count:>1,Drift.Count:>0},"Börse mit laufender Meldung und Auswahl");  // ↳ Ausgangsstand.
        var traded=Traded(v);string good=traded[0];  // ↳ Ware mit Kurs.
        string recipe=Valley.Content.Goods.Keys.First(k=>Valley.Content.Recipe(k)&&v.F.Market.ContainsKey(k));  // ↳ Eingekochtes.
        var running=v.Tape!.Running[0];var news=v.Tape.Options.First(n=>n.Kind!=MarketNews.Calm);var calm=v.Tape.Options.First(n=>n.Kind==MarketNews.Calm);  // ↳ Vorlagen.
        string free=traded.First(k=>v.Tape.Running.All(n=>n.Item!=k)&&v.Tape.Options.All(n=>n.Item!=k));  // ↳ Ware ohne Meldung.
        void Bad(string what,Action<MarketTape> alter){var copy=Reload(v);alter(copy.Tape!);Reject(copy,what);}  // ↳ Je Fall eine frische Kopie.
        Bad("Kurs über dem Band",t=>t.Course[good]=MarketTape.Band+1);  // ↳ Mehr als 18 % vom Mittel.
        Bad("Kurs einer unbekannten Ware",t=>t.Course["gold"]=5);  // ↳ Ware gibt es nicht.
        Bad("Kurs für Eingekochtes",t=>t.Course[recipe]=5);  // ↳ Eingekochtes folgt seiner Zutat.
        Bad("Kurse fehlen",t=>t.Course=null!);  // ↳ Unvollständiger Spielstand.
        Bad("Schwung über 60 Promille",t=>t.Drift[good]=61);  // ↳ Zu große Bewegung.
        Bad("Schwung einer unbekannten Ware",t=>t.Drift["gold"]=5);  // ↳ Ware gibt es nicht.
        Bad("Schwung für Eingekochtes",t=>t.Drift[recipe]=5);  // ↳ Eingekochtes hat keinen eigenen Kurs.
        Bad("Beginn nach heute",t=>t.Since=v.F.Day+1);  // ↳ Börse aus der Zukunft.
        Bad("Beginn vor dem ersten Tag",t=>t.Since=0);  // ↳ Ungültiger Tag.
        Bad("Auswahl für heute",t=>t.Options[0]=t.Options[0] with{Day=v.F.Day});  // ↳ Auswahl gilt immer für morgen.
        Bad("Wahl außerhalb der Auswahl",t=>t.Next="nachfrage.gold");  // ↳ Nur aus der Auswahl.
        Bad("Auswahl ohne ruhigen Markttag",t=>t.Options.RemoveAll(n=>n.Kind==MarketNews.Calm));  // ↳ Der ruhige Tag bleibt wählbar.
        Bad("Meldung doppelt in der Auswahl",t=>t.Options.Add(news));  // ↳ Jede Meldung einmal.
        Bad("Ware doppelt in der Auswahl",t=>t.Options.Add(news with{Id="gewinn."+news.Item,Kind="gewinn",Push=-30,Days=2}));  // ↳ Jede Ware einmal.
        Bad("Laufende Ware doppelt",t=>t.Running.Add(running with{Id="gewinn."+running.Item,Kind="gewinn",Push=-30,Days=2}));  // ↳ Je Ware eine laufende Meldung.
        Bad("Ruhiger Markttag als laufende Meldung",t=>t.Running.Add(calm with{Day=v.F.Day}));  // ↳ Ruhe läuft nicht.
        Bad("Abgelaufene Meldung",t=>t.Running[0]=running with{Day=v.F.Day-running.Days});  // ↳ Hätte entfallen müssen.
        Bad("Meldung aus der Zukunft",t=>t.Running[0]=running with{Day=v.F.Day+1});  // ↳ Beginnt erst morgen.
        Bad("Zu starke Meldung",t=>t.Running[0]=running with{Push=Math.Sign(running.Push)*61});  // ↳ Über 60 Promille.
        Bad("Zu lange Meldung",t=>t.Running[0]=running with{Days=5});  // ↳ Über vier Tage.
        Bad("Anlass mit Steuerzeichen",t=>t.Running[0]=running with{Cause="Zeile\nzwei"});  // ↳ Nur einzeilige Texte.
        Bad("Leerer Anlass",t=>t.Running[0]=running with{Cause=""});  // ↳ Anlass fehlt.
        Bad("Kennung passt nicht zur Ware",t=>t.Running[0]=running with{Item=free});  // ↳ Id und Ware gehören zusammen.
        Bad("Fünf laufende Meldungen",t=>{foreach(var k in traded.Where(k=>t.Running.All(n=>n.Item!=k)).Take(MarketTape.MaxRunning))t.Running.Add(new("nachfrage."+k,"nachfrage",k,30,3,"Probe"){Day=v.F.Day});});  // ↳ Höchstens vier.
        Bad("Talindex über dem Band",t=>t.Index[^1]=1000+MarketTape.Band+1);  // ↳ Index im Band.
        Bad("Talindex zu lang",t=>{while(t.Index.Count<=MarketTape.Kept)t.Index.Add(1000);});  // ↳ Höchstens 28 Tage.
        Bad("Modellwahl ohne Abschluss",t=>t.ByModel=true);  // ↳ Das Modell schließt immer ab.
        Bad("Auswahl ohne Wahl",t=>t.Next=null);  // ↳ Eine Auswahl hat immer eine Wahl.
        Bad("Angehalten mit Auswahl",t=>t.Paused=true);  // ↳ Angehalten wählt nicht.
        Bad("Liste fehlt",t=>t.Running=null!);  // ↳ Unvollständiger Spielstand.
        Check(ValleyStore.Encode(Reload(v)).Length>0,"Unveränderte Börse bleibt gültig");  // ↳ Gegenprobe.
    }  // ↳ Ende von Broken
}  // ↳ Ende von MarketTests
