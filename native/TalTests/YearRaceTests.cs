using Bloom;  // ↳ Nutzt Ergebnisse, Geldbeträge und Medaillen des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

// BP-086.04 · Höfe des Tals im Jahresvergleich. Die Probe spielt einen Hof mit Börse über vier Jahre zu 28 Tagen und
// rechnet für jedes gespeicherte Jahr Umsatz, Ergebnis und verkaufte Feldfrüchte deines Hofs aus den Tagesberichten und
// die Zahlen der Nachbarhöfe aus ihren Jahresständen unabhängig nach, dazu Anteile, Rangfolge, Medaillen und Ansehen.
// Sie prüft die Zeile im Talboten nur in der ersten Woche des Jahres, die einmalige Meldung in der Hofpost, dass Ansehen
// nichts ändert, Laden, angehaltene Nachbarhöfe am Jahreswechsel, eine Anlage mitten im Jahr mit und ohne frühere
// Lieferungen, ältere Spielstände mit kurzen und langen Jahreszeiten, Höfe ohne Börse und beschädigte Jahresstände.
public static class YearRaceTests  // ↳ Bündelt die Proben des Jahresvergleichs.
{  // ↳ Beginn von YearRaceTests
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Jahresvergleich · "+detail);}  // ↳ Bricht mit der Kennung dieser Probe ab.
    static Valley Reload(Valley v)=>FarmFixtures.CheckedReload(v,Check);  // ↳ Speichert, lädt und vergleicht die Bytes.
    static int rejected;  // ↳ Abgelehnte beschädigte Spielstände.
    static void Reject(Valley v,string what){  // ↳ Ein beschädigter Spielstand darf nicht gespeichert werden.
        try{ValleyStore.Encode(v);}catch(InvalidDataException){rejected++;return;}  // ↳ Die Ladeprüfung lehnt ab.
        throw new InvalidOperationException("Jahresvergleich · beschädigter Spielstand angenommen · "+what);  // ↳ Sonst scheitert die Probe.
    }  // ↳ Ende von Reject
    static void Nights(Valley v,int day,string what){while(v.F.Day<day)Check(v.Finish().Ok,$"{what} · Tag {v.F.Day}");}  // ↳ Nächte ohne eigenen Zug bis zum Morgen von day.
    // Neuer Hof mit Börse und Jahreszeiten zu sieben Tagen: ein Jahr hat 28 Tage, Jahreswechsel an Tag 29, 57, 85 und 113.
    static Valley Short(){var v=Valley.NewFarm(263);v.Game.SetLength(7);return v;}  // ↳ Am ersten Tag umgestellt, kein Kalendertag verschiebt sich.
    static int First(int year)=>(year-1)*28+1;  // ↳ Erster Tag eines Jahres zu 28 Tagen.
    // Vergleich in Textform, weil Datensätze mit Feldern Felder nur über ihre Verweise vergleichen.
    static string Show(YearRace r)=>$"Jahr {r.Year} Tag {r.From}–{r.To} · "+string.Join(" / ",r.Runs.Select(x=>$"{x.Farm}:{x.Sales}:{x.Result}:{x.Units}:{x.Share}"))+$" · {r.Medals} · {r.Points} · {r.Standing}";  // ↳ Alle Werte.
    static string Euro2(decimal value)=>Euro.Show(value);  // ↳ Beträge wie im Spiel.
    // Unabhängige Nachrechnung eines gespeicherten Jahresstands aus den Tagesberichten, ohne die Zählung des Kerns.
    static (decimal Paid,decimal Result,long Units,decimal Plus,long Sold) Exact(Valley v,HomeYear h){  // ↳ Dazu alle Einnahmen und alle verkauften Stück.
        var days=v.F.Reports.Where(r=>r.Day>=First(h.Year)&&r.Day<First(h.Year+1)).ToList();  // ↳ Tagesberichte des Jahres.
        Check(days.Count==28,$"Jahr {h.Year} · alle Tagesberichte vorhanden");  // ↳ 112 Berichte tragen vier Jahre.
        decimal paid=days.Sum(r=>r.Log.Income.GetValueOrDefault("Markt")+r.Log.Income.GetValueOrDefault("Direktverkauf")+r.Log.Income.GetValueOrDefault("Lieferungen"));  // ↳ Umsatz aus den drei Verkaufskonten.
        decimal result=days.Sum(r=>r.Plus-r.Minus);long units=days.Sum(r=>r.Log.Sales.Where(e=>e.Value>0&&Valley.Content.Crop(e.Key)).Sum(e=>(long)e.Value));  // ↳ Ergebnis und Feldfrüchte.
        Check(h==new HomeYear(h.Year,paid,result,units),$"Jahr {h.Year} · Jahresstand deines Hofs aus den Tagesberichten");  // ↳ Genau.
        Check(v.Annals.Years.Single(p=>p.Year==h.Year).Result==h.Result,$"Jahr {h.Year} · Ergebnis wie auf der Jahresseite der Hofchronik");  // ↳ Dieselbe Zählung.
        return (paid,result,units,days.Sum(r=>r.Plus),days.Sum(r=>r.Log.Sales.Values.Sum(n=>(long)n)));  // ↳ Für die Prüfung der Abgrenzung.
    }  // ↳ Ende von Exact
    // Ob der Talbote heute die Zeile zum Jahresvergleich druckt: Sie nimmt nur eine freie Kopfzeile neben Wetterlage,
    // Jahreszeit und Dorfleben.
    static bool Printed(Valley v){  // ↳ Unabhängig von der Ausgabe gezählt.
        string dry=v.ChainHeadline() is {Length:>0} chain?chain:v.StormHeadline() is {Length:>0} storm?storm:v.HeatWaveHeadline();  // ↳ Wetterlage wie in der Ausgabe.
        return v.YearLine()!=""&&(dry!=""?1:0)+(v.SeasonHeadline()!=""?1:0)+(v.VillageLine()!=""?1:0)<3;  // ↳ Höchstens drei Kopfzeilen.
    }  // ↳ Ende von Printed
    // Verkauft eine Charge am Dorfmarkt auf dem Weg des Spiels und wartet, bis der Gang beendet ist.
    static void Sell(Valley v,int lot){  // ↳ Wie der Verkauf in der Imkereiprobe.
        var l=v.FindLot(lot)!;var t=v.Offer(v.Market.Id,l.K,l.Q,l.N)??throw new InvalidOperationException("Jahresvergleich · kein Käufer am Dorfmarkt");  // ↳ Angebot zum Marktpreis.
        Check(v.Ship(t).Ok,"Gang zum Dorfmarkt");  // ↳ Die Ware geht mit.
        Idle(v);  // ↳ Bis zur Übergabe.
    }  // ↳ Ende von Sell
    static void Idle(Valley v){for(int i=0;v.Busy||v.Player.Next!=null||v.Helper.Next!=null;i++){Check(i<3000,"Gang hängt");v.Advance(.5/Valley.ClockRate);}}  // ↳ Wartet in halben Spielminuten, bis alle Wege beendet sind.

    public static void Run()  // ↳ Führt alle Proben aus und meldet das Ergebnis.
    {  // ↳ Beginn von Run
        rejected=0;  // ↳ Zählt nur diesen Lauf.
        string played=Played();  // ↳ Gespielter Hof über vier Jahre.
        string week=Week();  // ↳ Talbote, Hofpost, Medaillen und Laden.
        var (bounds,farm)=Bounds();  // ↳ Was zum Umsatz und zu den Stück zählt.
        string paused=Paused();  // ↳ Angehaltene Nachbarhöfe am Jahreswechsel.
        string late=Late();  // ↳ Anlage mitten im Jahr.
        string legacy=Legacy();  // ↳ Ältere Höfe, lange Jahreszeiten, ohne Börse.
        Broken(farm);  // ↳ Beschädigte Jahresstände.
        Console.WriteLine($"OK JAHRESVERGLEICH · {played} · {week} · {bounds} · {paused} · {late} · {legacy} · {rejected} beschädigte Jahresstände abgelehnt");  // ↳ Ergebniszeile.
    }  // ↳ Ende von Run

    // Gespielter Hof: Die Balance-Strategie baut an, erntet und verkauft vier Jahre lang, die Nachbarhöfe wirtschaften an
    // der Börse. Gespeichert bleiben die letzten drei Jahre, jedes wird unabhängig nachgerechnet.
    static string Played(){  // ↳ Liefert die Zahlen des letzten Jahres für die Ergebniszeile.
        Valley? seen=null;  // ↳ Der gespielte Hof aus der Balance-Strategie.
        BalanceTrials.Play(263,115,8,setup:x=>{seen=x;x.Game.SetLength(7);Check(x.SetMarketCourses(true).Ok,"Börse einschalten");});  // ↳ Börse und Nachbarhöfe ab dem ersten Morgen.
        var v=seen!;  // ↳ Stand am Morgen von Tag 116.
        Check(v.F.Day==116&&v.F.Options.Length==7&&v.Neighbours.All(f=>f.Firm!=null),"Gespielter Hof mit Börse an Tag 116");  // ↳ Ausgangslage.
        var homes=v.S.Intelligence!.HomeYears!;  // ↳ Gespeicherte Jahresstände deines Hofs.
        Check(homes.Select(h=>h.Year).SequenceEqual([2,3,4]),"Drei Jahre gespeichert, Jahr 1 entfiel mit dem ältesten Jahresstand der Nachbarhöfe");  // ↳ Höchstens drei.
        Check(v.Neighbours.All(f=>f.Firm!.Years.Select(m=>m.Day).SequenceEqual([29,57,85,113])),"Jahresstände der Nachbarhöfe am ersten Morgen jedes Jahres");  // ↳ Vier Stände.
        long crops=0;decimal sales=0;  // ↳ Summen für die Ergebniszeile.
        foreach(var h in homes){  // ↳ Jedes Jahr unabhängig.
            var (paid,result,units,_,_)=Exact(v,h);  // ↳ Unabhängig nachgerechnet.
            var race=v.Race(h.Year)??throw new InvalidOperationException($"Jahresvergleich · Jahr {h.Year} ohne Vergleich");  // ↳ Vollständige Stände.
            int first=First(h.Year),next=First(h.Year+1);  // ↳ Jahresgrenzen.
            Check(race.From==first&&race.To==next-1&&race.Runs.Length==4&&race.Home==new YearRun(-1,"Dein Hof",paid,result,units,race.Home.Share),$"Jahr {h.Year} · dein Hof im Vergleich");  // ↳ Zeitraum und dein Hof.
            var farms=new long[3];  // ↳ Stück der Nachbarhöfe.
            foreach(var f in v.Neighbours){  // ↳ Jeder Nachbarhof aus seinen Ständen.
                RivalMark a=f.Firm!.Years.Single(m=>m.Day==first),b=f.Firm.Years.Single(m=>m.Day==next);  // ↳ Anfang und Ende.
                var run=race.Runs.Single(r=>r.Farm==f.Id);farms[f.Id]=b.Units-a.Units;  // ↳ Zeile im Vergleich.
                Check(run==new YearRun(f.Id,Valley.EstateName(f.Id),b.Earned-a.Earned,b.Earned-b.Spent-b.Costs-(a.Earned-a.Spent-a.Costs),b.Units-a.Units,run.Share),$"Jahr {h.Year} · {Valley.EstateName(f.Id)} aus den Jahresständen");  // ↳ Unabhängig gerechnet.
            }  // ↳ Ende der Nachbarhöfe
            int[] shares=new RivalShare(first,next,units,farms).Percents();  // ↳ Dieselbe Rundung wie die Wochenanteile.
            Check(race.Home.Share==shares[0]&&v.Neighbours.All(f=>race.Runs.Single(r=>r.Farm==f.Id).Share==shares[f.Id+1])&&race.Runs.Sum(r=>r.Share)==(units+farms.Sum()>0?100:0),$"Jahr {h.Year} · Anteile ergeben 100");  // ↳ Anteile.
            for(int i=1;i<4;i++){var p=race.Runs[i-1];var q=race.Runs[i];Check(p.Sales>q.Sales||p.Sales==q.Sales&&(p.Result>q.Result||p.Result==q.Result&&p.Farm<q.Farm),$"Jahr {h.Year} · Rangfolge nach Umsatz");}  // ↳ Höchster Umsatz zuerst.
            var judged=v.ShowEntries.Where(e=>e.Day>=first&&e.Day<next).Select(e=>v.ShowScoreOf(e).Medal).ToArray();  // ↳ Dorfschauen des Jahres.
            Check(race.Medals==new MedalCount(judged.Count(m=>m==3),judged.Count(m=>m==2),judged.Count(m=>m==1),judged.Length),$"Jahr {h.Year} · Medaillen des Jahres");  // ↳ Nur dein Hof.
            int points=v.Annals.Honours.Where(x=>x.Day<next).Sum(x=>HonourBook.ById[x.Id].Points);  // ↳ Auszeichnungen bis zum Jahresende.
            Check(race.Points==points&&race.Standing==HonourBook.Ranks[HonourBook.Rank(points)].Title,$"Jahr {h.Year} · Ansehen am Jahresende");  // ↳ Punkte und Titel wie in der Hofchronik.
            crops=units;sales=paid;  // ↳ Letztes Jahr für die Ergebniszeile.
        }  // ↳ Ende der Jahre
        Check(crops>0&&sales>0,"Der gespielte Hof verkauft Feldfrüchte");  // ↳ Sonst prüfte die Probe nur Nullen.
        Check(v.Race(1)==null&&v.RaceYears.SequenceEqual([2,3,4])&&v.YearLine()==$"Jahresvergleich · Jahr 4 {Valley.RaceDetail(v.Race(4)!)}","Jahr 1 ohne Vergleich, am vierten Tag von Jahr 5 die Zeile zu Jahr 4");  // ↳ Älteste Stände entfallen.
        var before=ValleyStore.Encode(v);  // ↳ Stand vor dem Ansehen.
        _=v.Race(4);_=v.RaceYears;_=v.YearHeadline();_=v.Edition().ToList();_=v.RaceNote();  // ↳ Alles, was Talbote und Hofsuche lesen.
        Check(before.SequenceEqual(ValleyStore.Encode(v)),"Ansehen ändert den Spielstand nicht");  // ↳ Nur gelesen.
        var copy=Reload(v);Check(Show(copy.Race(4)!)==Show(v.Race(4)!),"Vergleich nach dem Laden gleich");  // ↳ Aus gespeicherten Ständen.
        var page=v.Annals.Years.Single(p=>p.Year==1);var kept=v.S.Intelligence!.HomeYears!;  // ↳ Jahr 1 steht nur noch auf der Jahresseite.
        v.S.Intelligence!.HomeYears=[new HomeYear(1,0,page.Result,0),..kept];Reject(v,"Vier Jahre, jedes für sich passend");  // ↳ Höchstens drei Jahresstände.
        v.S.Intelligence!.HomeYears=kept;  // ↳ Zurück zum gültigen Stand.
        var last=v.Race(4)!;  // ↳ Letztes Jahr.
        return $"gespielter Hof über vier Jahre, gespeichert Jahr 2 bis 4, in Jahr 4 dein Umsatz {Euro2(sales)} mit {crops} Feldfrüchten, Platz {last.SalesPlace(-1)} beim Umsatz, Anteil {last.Home.Share} %";  // ↳ Für die Ergebniszeile.
    }  // ↳ Ende von Played

    // Erste Woche des neuen Jahres: Zeile im Talboten, eine Meldung in der Hofpost, Medaille der Frühjahrsschau, Laden.
    static string Week(){  // ↳ Liefert den Text für die Ergebniszeile.
        var v=Short();Nights(v,7,"Bis zur Frühjahrsschau");  // ↳ Schautag am letzten Tag des Frühlings.
        Check(v.ShowToday&&v.EnterShow("wurzel",ShowTests.Supply(v,"radish",2)).Ok,"Radieschen der Güte A in der Frühjahrsschau");  // ↳ Eine Medaille für dein Jahr.
        Nights(v,28,"Letzter Tag von Jahr 1");  // ↳ Vor dem Jahreswechsel.
        Check(v.S.Intelligence?.HomeYears==null&&v.YearLine()==""&&v.RaceYears.Count==0&&v.RaceNote()=="Der Talbote vergleicht die Höfe am ersten Morgen jedes neuen Jahres, zum ersten Mal am ersten Morgen von Jahr 2.","Vor dem ersten Jahreswechsel noch kein Vergleich");  // ↳ Erklärung.
        Nights(v,29,"Erster Morgen von Jahr 2");  // ↳ Jahreswechsel.
        var race=v.Race(1)??throw new InvalidOperationException("Jahresvergleich · Jahr 1 ohne Vergleich");  // ↳ Vollständige Stände.
        Exact(v,v.S.Intelligence!.HomeYears!.Single());  // ↳ Unabhängig nachgerechnet.
        var medal=v.ShowEntries.Single();  // ↳ Die eine Wertung.
        Check(v.ShowScoreOf(medal).Medal>0&&race.Medals==new MedalCount(v.ShowScoreOf(medal).Medal==3?1:0,v.ShowScoreOf(medal).Medal==2?1:0,v.ShowScoreOf(medal).Medal==1?1:0,1),"Medaille der Frühjahrsschau im Vergleich");  // ↳ Nur dein Hof.
        Check(v.Neighbours.All(f=>f.Firm!.Years[0]==new RivalMark(2,0,0,0,0)),"Anlage am ersten Morgen ohne frühere Lieferungen ersetzt den Jahresanfang");  // ↳ Neuer Hof.
        var (head,detail)=v.YearHeadline();  // ↳ Zeile im Talboten.
        Check(head=="Jahresvergleich · Jahr 1"&&detail==$"Dein Hof: Umsatz Platz {race.SalesPlace(-1)}, Ergebnis Platz {race.ResultPlace(-1)}"&&v.YearLine()==$"{head} {detail}"&&v.Edition().Contains(v.YearLine())==Printed(v),"Zeile im Talboten am ersten Morgen");  // ↳ Kopf und Plätze.
        var notes=v.Notices.Where(n=>n.Text.StartsWith("Jahresvergleich im Talboten · Jahr 1: ",StringComparison.Ordinal)).ToArray();  // ↳ Meldung der Hofpost.
        Check(notes.Length==1&&notes[0] is {Read:false,Kind:BulletinKind.Market,Day:29}&&notes[0].Text==Valley.RaceNotice(race),"Eine neue Meldung in der Hofpost");  // ↳ Einmal.
        var lead=race.Runs[0];  // ↳ Höchster Umsatz.
        Check(notes[0].Text.EndsWith($"Vorn beim Umsatz: {(lead.Farm<0?"dein Hof":lead.Name)} mit {Euro.Show(lead.Sales)}.",StringComparison.Ordinal),"Meldung nennt den Hof mit dem höchsten Umsatz");  // ↳ Wer vorn liegt.
        int late=v.Annals.Honours.Where(x=>x.Day>=29).Sum(x=>HonourBook.ById[x.Id].Points);  // ↳ Auszeichnungen am ersten Morgen von Jahr 2.
        Check(late>0&&race.Points==v.Annals.Honours.Sum(x=>HonourBook.ById[x.Id].Points)-late,"Auszeichnungen nach dem Jahresende zählen nicht zum Ansehen von Jahr 1");  // ↳ Nur bis Tag 28.
        var saved=Reload(v);  // ↳ Laden am ersten Morgen.
        Check(Show(saved.Race(1)!)==Show(race)&&saved.YearLine()==v.YearLine(),"Vergleich und Zeile nach dem Laden gleich");  // ↳ Aus gespeicherten Ständen.
        string first=Show(race);  // ↳ Vergleich am ersten Morgen.
        int printed=Printed(v)?1:0;  // ↳ Tage mit der Zeile im Talboten.
        for(int day=30;day<=35;day++){  // ↳ Die übrigen sechs Tage der ersten Woche.
            Nights(v,day,"Erste Woche");bool shown=Printed(v);printed+=shown?1:0;  // ↳ Freie Kopfzeile?
            Check(v.YearLine()==$"{head} {v.YearHeadline().Detail}"&&v.Edition().Contains(v.YearLine())==shown&&v.Edition().Count(l=>l.StartsWith(head,StringComparison.Ordinal))==(shown?1:0),$"Tag {day} · Zeile in der ersten Woche");  // ↳ Genau einmal oder an vollen Tagen gar nicht.
        }  // ↳ Ende der ersten Woche
        Check(printed>=5,"Zeile an den meisten Tagen der ersten Woche");  // ↳ Volle Tage bleiben die Ausnahme.
        Check(v.ShowToday&&v.EnterShow("wurzel",ShowTests.Supply(v,"radish",2)).Ok&&v.ShowEntries.Count==2,"Zweite Schau an Tag 35");  // ↳ Wertung in Jahr 2.
        Check(Show(v.Race(1)!)==first,"Schau und Auszeichnungen in Jahr 2 ändern den Vergleich von Jahr 1 nicht");  // ↳ Nur Tage des Jahres.
        Nights(v,36,"Zweite Woche");  // ↳ Nach der ersten Woche.
        Check(v.YearLine()==""&&!v.Edition().Any(l=>l.StartsWith("Jahresvergleich",StringComparison.Ordinal))&&v.Race(1)!=null&&v.RaceYears.SequenceEqual([1]),"Ab der zweiten Woche keine Zeile, der Vergleich bleibt erreichbar");  // ↳ Hofsuche.
        Check(v.Notices.Count(n=>n.Text.StartsWith("Jahresvergleich im Talboten",StringComparison.Ordinal))==1,"Keine zweite Meldung");  // ↳ Einmal im Jahr.
        return $"erste Woche mit Zeile im Talboten an {printed} von 7 Tagen und einer Meldung, Medaille der Frühjahrsschau gezählt, gleich nach dem Laden";  // ↳ Ergebnis und Hof am ersten Morgen.
    }  // ↳ Ende von Week

    // Abgrenzung wie bei den Nachbarhöfen: Ein Glas Honig zählt zum Umsatz, aber nicht zu den Feldfrüchten. Die Bauteile einer
    // Hofleuchte bringen Geld, aber keinen Umsatz. Der Hof dient danach den beschädigten Jahresständen, weil Umsatz und Stück
    // dort unter allen Einnahmen und allen verkauften Stück liegen.
    static (string Text,Valley Farm) Bounds(){  // ↳ Älterer Hof, Börse ab dem ersten Morgen.
        var v=Valley.Create(263);v.Game.SetLength(7);Check(v.SetMarketCourses(true).Ok,"Börse einschalten");Nights(v,8,"Bis Tag 8");  // ↳ Nachbarhöfe ab Tag 2.
        Check(!Valley.Content.Crop("honig"),"Honig ist keine Feldfrucht");Sell(v,ShowTests.Supply(v,"honig",1));  // ↳ Zählt zum Umsatz, nicht zu den Stück.
        Check(v.Build("lamp",new(0,5)).Ok,"Hofleuchte aufbauen");Idle(v);  // ↳ Für 14 € neben dem Haus.
        var lamp=v.S.Sites.Single(x=>x.Kind=="lamp");var parts=v.Buyback(lamp.Id);Check(parts.Ok&&v.SellParts(parts).Ok,"Bauteile der Hofleuchte verkauft");  // ↳ Einnahme ohne Verkauf von Ware.
        Nights(v,29,"Erster Morgen von Jahr 2");  // ↳ Jahreswechsel.
        var (paid,_,units,plus,sold)=Exact(v,v.S.Intelligence!.HomeYears!.Single());  // ↳ Unabhängig nachgerechnet.
        Check(plus>=paid+parts.Price&&paid>0&&sold>units&&v.Race(1)!=null,"Bauteilverkauf zählt nicht zum Umsatz, Honig nicht zu den Feldfrüchten");  // ↳ Abgrenzung.
        return ($"Honig im Umsatz ohne Feldfrucht, Bauteile der Hofleuchte für {Euro2(parts.Price)} ohne Umsatz",Reload(v));  // ↳ Text und Hof am ersten Morgen.
    }  // ↳ Ende von Bounds

    // Angehaltene Nachbarhöfe zahlen nichts, schreiben am ersten Morgen des Jahres aber ihren Jahresstand.
    static string Paused(){  // ↳ Liefert den Text für die Ergebniszeile.
        var v=Short();Nights(v,20,"Bis Tag 20");  // ↳ Die Höfe wirtschaften drei Wochen.
        Check(v.SetRivals(false).Ok,"Nachbarhöfe anhalten");Nights(v,22,"Angehalten");  // ↳ Ab dem nächsten Morgen ohne Kosten.
        var costs=v.Neighbours.Select(f=>f.Firm!.Costs).ToArray();  // ↳ Kosten am ersten angehaltenen Morgen.
        Nights(v,29,"Jahreswechsel angehalten");  // ↳ Erster Morgen von Jahr 2.
        Check(v.Neighbours.All(f=>f.Firm!.Years.Select(m=>m.Day).SequenceEqual([2,29])&&f.Firm.Costs==costs[f.Id]&&f.Firm.Years[1].Costs==costs[f.Id]),"Jahresstand am ersten Morgen auch angehalten, ohne Kosten");  // ↳ Neu mit BP-086.04.
        var race=v.Race(1)??throw new InvalidOperationException("Jahresvergleich · angehalten ohne Vergleich");  // ↳ Vollständig.
        Check(v.YearLine()!=""&&v.Notices.Count(n=>n.Text.StartsWith("Jahresvergleich im Talboten · Jahr 1: ",StringComparison.Ordinal))==1,"Zeile und Meldung auch bei angehaltenen Nachbarhöfen");  // ↳ Gleiche Wege.
        Check(v.SetRivals(true).Ok,"Nachbarhöfe zulassen");Nights(v,36,"Wieder zugelassen");  // ↳ Danach wie bisher.
        Check(v.Neighbours.All(f=>f.Firm!.Years.Select(m=>m.Day).SequenceEqual([2,29])),"Kein zweiter Jahresstand nach dem Zulassen");  // ↳ Ein Stand je Jahr.
        Reload(v);  // ↳ Laden bleibt gleich.
        return $"angehalten ab Tag 21 Jahresstand an Tag 29 ohne Kosten, {race.Runs.Count(r=>r.Farm>=0&&r.Sales>0)} Nachbarhöfe mit Umsatz bis zum Anhalten";  // ↳ Für die Ergebniszeile.
    }  // ↳ Ende von Paused

    // Börse mitten im Jahr: Ohne frühere Lieferungen ersetzt die Anlage den Jahresanfang, nach Lieferungen unter Bloom
    // World fehlte ein Teil des Jahres, dann vergleicht der Talbote erst das nächste volle Jahr.
    static string Late(){  // ↳ Liefert den Text für die Ergebniszeile.
        var plain=Valley.Create(263);plain.Game.SetLength(7);Nights(plain,10,"Ohne Börse");  // ↳ Älterer Hof ohne Nachbarhöfe.
        Check(plain.SetMarketCourses(true).Ok,"Börse an Tag 10");Nights(plain,29,"Erster Morgen von Jahr 2");  // ↳ Anlage am Morgen von Tag 11.
        Check(plain.Neighbours.All(f=>f.Firm!.Since==11&&f.Firm.Years[0]==new RivalMark(11,0,0,0,0))&&plain.Race(1) is {From:1,To:28},"Anlage an Tag 11 ohne frühere Lieferungen vergleicht Jahr 1");  // ↳ Volles Jahr für deinen Hof.
        var world=Valley.Create(263);world.Game.SetLength(7);Check(world.ConfigureMind("world",new(Assistance.Autonomous)).Ok,"Bloom World");  // ↳ Nachbarhöfe liefern ohne Börse (BP-086.01).
        Nights(world,10,"Unter Bloom World");Check(world.Neighbours.Sum(f=>f.Deliveries)>0,"Lieferungen vor der Börse");  // ↳ Frühere Lieferungen.
        Check(world.SetMarketCourses(true).Ok,"Börse an Tag 10");Nights(world,29,"Erster Morgen von Jahr 2");  // ↳ Anlage mit Vortrag.
        Check(world.Neighbours.Any(f=>f.Firm!.Years[0].Units>0)&&world.Race(1)==null&&world.RaceYears.Count==0&&world.YearLine()==""&&  // ↳ Teiljahr ohne Vergleich.
            world.RaceNote()=="Der Talbote vergleicht die Höfe am ersten Morgen jedes neuen Jahres, zum ersten Mal am ersten Morgen von Jahr 3.","Nach früheren Lieferungen kein Vergleich des angebrochenen Jahres");  // ↳ Erklärung.
        Check(world.S.Intelligence!.HomeYears!.Single().Year==1&&!world.Notices.Any(n=>n.Text.StartsWith("Jahresvergleich",StringComparison.Ordinal)),"Dein Jahr 1 gespeichert, aber keine Meldung");  // ↳ Ohne Vergleich keine Meldung.
        var firm=world.Neighbours[0].Firm!;var founded=firm.Years[0];firm.Years[0]=founded with{Units=0,Earned=0,Spent=0,Costs=0};  // ↳ Nur der erste Hof ohne frühere Lieferungen, nur gelesen.
        Check(world.RaceNote().EndsWith("zum ersten Mal am ersten Morgen von Jahr 3.",StringComparison.Ordinal),"Die Erklärung richtet sich nach allen drei Betriebsbüchern");  // ↳ Die beiden anderen fehlen noch.
        firm.Years[0]=founded;  // ↳ Zurück zum gespielten Stand.
        Nights(world,57,"Erster Morgen von Jahr 3");  // ↳ Erstes volles Jahr.
        Check(world.Race(2) is {From:29,To:56}&&world.RaceYears.SequenceEqual([2])&&world.YearLine().StartsWith("Jahresvergleich · Jahr 2 ",StringComparison.Ordinal),"Erstes volles Jahr wird verglichen");  // ↳ Danach wie gewohnt.
        return "Börse mitten im Jahr ohne frühere Lieferungen vergleicht das Jahr, nach Lieferungen unter Bloom World erst das nächste volle Jahr";  // ↳ Für die Ergebniszeile.
    }  // ↳ Ende von Late

    // Ältere Spielstände: Mit Jahreszeiten zu 14 Tagen holt der Hof den Jahresstand nach, mit 28 Tagen fehlen danach Tage.
    // Höfe ohne Börse bleiben ohne Vergleich und Speicherfeld.
    static string Legacy(){  // ↳ Liefert den Text für die Ergebniszeile.
        var v=Valley.NewFarm(263);Nights(v,60,"Jahreszeiten zu 14 Tagen");  // ↳ Jahreswechsel an Tag 57.
        Check(v.S.Intelligence!.HomeYears!.Single().Year==1&&v.Race(1)!=null,"Jahr 1 mit 56 Tagen gespeichert");  // ↳ Standardlänge.
        v.S.Intelligence.HomeYears=null;v=Reload(v);  // ↳ Wie ein Spielstand vor BP-086.04.
        Check(v.Race(1)==null&&v.RaceNote()=="Für Jahr 1 fehlen vollständige Stände. Der nächste Vergleich erscheint am ersten Morgen von Jahr 3.","Älterer Stand ohne Jahresstand deines Hofs");  // ↳ Erklärung.
        Nights(v,61,"Nachholen");  // ↳ Nächster Morgen.
        Check(v.S.Intelligence!.HomeYears!.Single().Year==1&&v.Race(1)!=null&&v.YearLine()!="","Älterer Hof holt den Jahresstand nach, solange die Tagesberichte das Jahr tragen");  // ↳ 60 Berichte für 56 Tage.
        var slow=Valley.NewFarm(263);slow.Game.SetLength(28);Nights(slow,113,"Jahreszeiten zu 28 Tagen");  // ↳ Jahreswechsel an Tag 113.
        var kept=slow.S.Intelligence!.HomeYears!.Single();  // ↳ Am ersten Morgen gespeichert.
        Check(kept.Year==1&&slow.Race(1)!=null&&slow.F.Reports.Count==112,"Jahr 1 mit 112 Tagen am ersten Morgen gespeichert");  // ↳ Alle Berichte.
        slow.S.Intelligence.HomeYears=null;Nights(slow,114,"Ein Tag später");  // ↳ Wie ein älterer Stand am ersten Morgen.
        Check(slow.S.Intelligence!.HomeYears==null&&slow.Race(1)==null&&slow.YearLine()=="","Mit 28 Tagen je Jahreszeit fehlt danach der erste Tag des Jahres");  // ↳ Kein Nachholen aus unvollständigen Tagen.
        slow.S.Intelligence.HomeYears=[kept];var late=Reload(slow);  // ↳ Gültig ohne genaue Nachrechnung.
        Check(late.Race(1)!=null,"Jahresstand passt zur Jahresseite, auch wenn ein Tagesbericht fehlt");  // ↳ Prüfung gegen die Hofchronik.
        var page=late.Annals.Years.Single(p=>p.Year==1);  // ↳ Jahresseite der Hofchronik.
        late.S.Intelligence!.HomeYears=[kept with{Result=kept.Result+1}];Reject(late,"Ergebnis neben der Jahresseite");  // ↳ Ergebnis wie die Jahresseite.
        late.S.Intelligence.HomeYears=[kept with{Sales=page.Income+.01m}];Reject(late,"Umsatz über den Einnahmen");  // ↳ Umsatz höchstens alle Einnahmen.
        late.S.Intelligence.HomeYears=[kept with{Crops=page.Sold+1}];Reject(late,"Feldfrüchte über allen verkauften Stück");  // ↳ Stück höchstens alle verkauften.
        var none=Valley.Create(263);none.Game.SetLength(7);Nights(none,30,"Ohne Börse");  // ↳ Hof ohne Nachbarhöfe.
        Check(none.S.Intelligence?.HomeYears==null&&none.Race(1)==null&&none.RaceYears.Count==0&&none.YearLine()==""&&  // ↳ Kein Vergleich.
            none.RaceNote()=="Den Jahresvergleich druckt der Talbote, sobald die Nachbarhöfe mit der Börse im Tal wirtschaften.","Ohne Börse kein Vergleich und kein Speicherfeld");  // ↳ Erklärung.
        return "ältere Höfe holen den Jahresstand nach, solange die Tagesberichte das Jahr tragen, mit 28 Tagen je Jahreszeit nur am ersten Morgen, ohne Börse kein Speicherfeld";  // ↳ Für die Ergebniszeile.
    }  // ↳ Ende von Legacy

    // Beschädigte Jahresstände am ersten Morgen von Jahr 2.
    static void Broken(Valley farm){  // ↳ Jede Abweichung wird abgelehnt.
        var good=farm.S.Intelligence!.HomeYears!.Single();  // ↳ Gültiger Stand für Jahr 1.
        void Try(Func<List<HomeYear>?> make,string what){var v=Reload(farm);v.S.Intelligence!.HomeYears=make();Reject(v,what);}  // ↳ Je Fall ein frischer Hof.
        Try(()=>[good with{Sales=good.Sales+.01m}],"Umsatz um einen Cent");  // ↳ Genau aus den Tagesberichten.
        Try(()=>[good with{Result=good.Result-1}],"Ergebnis");  // ↳ Genau.
        Try(()=>[good with{Crops=good.Crops+1}],"Feldfrüchte");  // ↳ Genau.
        Try(()=>[good with{Crops=-1}],"Negative Stück");  // ↳ Nie unter null.
        Try(()=>[good with{Sales=-1}],"Negativer Umsatz");  // ↳ Nie unter null.
        Try(()=>[good with{Sales=.001m}],"Bruchteil eines Cents");  // ↳ Beträge in Cent.
        Try(()=>[good,good],"Doppeltes Jahr");  // ↳ Aufsteigend.
        Try(()=>[good with{Year=2}],"Laufendes Jahr");  // ↳ Nur abgeschlossene Jahre.
        Try(()=>[good with{Year=0}],"Jahr 0");  // ↳ Ab Jahr 1.
        Try(()=>[],"Leere Liste");  // ↳ Eine leere Liste wird nicht gespeichert.
        Try(()=>[good,good with{Year=2},good with{Year=3},good with{Year=4}],"Vier Jahre");  // ↳ Höchstens drei.
        var none=Valley.Create(263);none.Game.SetLength(7);Nights(none,30,"Ohne Börse");bool had=none.S.Intelligence!=null;  // ↳ Hof ohne Nachbarhöfe in Jahr 2.
        (none.S.Intelligence??=new()).HomeYears=[good];Reject(none,"Jahresstand ohne Betriebsbücher");  // ↳ Nur neben den Nachbarhöfen.
        if(had)none.S.Intelligence!.HomeYears=null;else none.S.Intelligence=null;  // ↳ Zurück zum gültigen Hof.
        Check(none.SetMarketCourses(true).Ok,"Börse in Jahr 2");Nights(none,31,"Anlage in Jahr 2");  // ↳ Betriebsbücher ab Tag 31.
        Check(none.Neighbours.All(f=>f.Firm!.Since==31)&&none.S.Intelligence!.HomeYears==null,"Anlage in Jahr 2 ohne Jahresstand für Jahr 1");  // ↳ Kein Vergleich vor der Anlage.
        none.S.Intelligence!.HomeYears=[Valley.HomeYearOf(none.F,1)!];Reject(none,"Jahr vor der Anlage der Betriebsbücher");  // ↳ Genau gerechnet, aber zu früh.
        none.S.Intelligence.HomeYears=null;Reload(farm);Reload(none);  // ↳ Beide Ausgangslagen bleiben ladbar.
    }  // ↳ Ende von Broken
}  // ↳ Ende von YearRaceTests
