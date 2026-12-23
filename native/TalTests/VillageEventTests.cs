using Bloom;  // ↳ Nutzt Ergebnisse und den Katalog des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

// BP-088.01 · Dorfkalender mit Jahreszeitenfesten, BP-088.02 · Ereignisse für die Spielleitung. Die Probe prüft den
// Katalog ohne Hof, einen Probenhof ohne Dorfleben (Valley.Create) und einen neuen Hof (Valley.NewFarm) über eine ganze
// Jahreszeit: Planung durch eine Spielleitung mit allen Ablehnungsgründen, Hofpost am Vortag und am Tag, Talbote,
// Gästetag und Lohnzettel, Wege der Haushalte zum Fest, Nachfrage für die Börse, das Frühlingsfest am Schautag, den
// Dorfrat ohne Spielleitung, Speichern und Laden sowie abgewiesene Manipulationen im Spielstand. BP-088.07 · Festformen:
// großes Fest nach Verkauf, stilles Fest nach Dürre ohne Lieferung, Dank bei Lieferung in der Not (Forms).
public static class VillageEventTests  // ↳ Bündelt die Proben zum Dorfkalender.
{  // ↳ Beginn von VillageEventTests
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Dorfleben · "+detail);}  // ↳ Bricht mit der Kennung dieser Probe ab.
    static void Yes(Result r)=>Check(r.Ok,r.Message);  // ↳ Der Befehl muss angenommen sein.
    static void No(Result r,string reason,string what)=>Check(!r.Ok&&r.Message.Contains(reason,StringComparison.Ordinal),$"{what} · {r.Ok} · {r.Message}");  // ↳ Abgelehnt mit dem erwarteten Grund.
    static Valley Reload(Valley v)=>FarmFixtures.CheckedReload(v,Check);  // ↳ Vergleicht die Speicherbytes nach dem Laden.
    static int rejected;  // ↳ Zählt die abgewiesenen Gegenproben für die Ergebniszeile.
    // Ein veränderter Spielstand muss beim Speichern mit dem Grund „Dorfkalender“ scheitern.
    static void Rejected(Valley v,string what,Action<Valley> damage){  // ↳ Prüft eine Gegenprobe an einer geladenen Kopie.
        var w=ValleyStore.Decode(ValleyStore.Encode(v));damage(w);  // ↳ Der geprüfte Hof bleibt unverändert.
        try{ValleyStore.Encode(w);}  // ↳ Speichern prüft den ganzen Spielstand.
        catch(InvalidDataException e){Check(e.Message.Contains("Dorfkalender"),what+" · aus anderem Grund abgewiesen · "+e.Message);rejected++;return;}  // ↳ Erwarteter Grund.
        throw new InvalidOperationException("Dorfleben · Manipulation angenommen · "+what);  // ↳ Eine angenommene Manipulation ist ein Fehler.
    }  // ↳ Ende von Rejected
    static Bulletin[] Notes(Valley v,string start)=>v.Notices.Where(n=>n.Text.StartsWith(start,StringComparison.Ordinal)).ToArray();  // ↳ Meldungen mit diesem Anfang.
    static void Night(Valley v){Yes(v.Finish());v.Observe();}  // ↳ Gewöhnlicher Tageswechsel mit Hofpost am Morgen.
    static void Until(Valley v,int day){while(v.F.Day<day)Night(v);}  // ↳ Spielt bis zum Morgen des Tages.

    public static void Run()  // ↳ Führt alle Proben aus und meldet das Ergebnis.
    {  // ↳ Beginn von Run
        rejected=0;  // ↳ Beginnt die Zählung neu.
        Catalog();  // ↳ Feste Regeln ohne Hof.
        Plain();  // ↳ Probenhof ohne Dorfleben.
        var (planned,market,guests)=Season();  // ↳ Eine Jahreszeit auf einem neuen Hof.
        int pieces=Stage();  // ↳ Aufbau im Bild auf drei Dorfplänen.
        int moved=Shelter();  // ↳ Markttag weicht dem Regen aus.
        int walking=Walking();  // ↳ Speichern und Laden, während Haushalte zu ihren Plätzen gehen.
        var (big,quiet)=Forms();  // ↳ Festformen nach Verkauf und Wetter (BP-088.07).
        Console.WriteLine($"OK DORFLEBEN · vier Jahreszeitenfeste am Schautag, Markttag und Wanderhändler mit Gästetag {market} %, Frühlingsfest {guests} %, " +  // ↳ Ergebniszeile für den Prüfstand.
            $"Hofpost am Vortag und am Tag, Talbote, Wege zum Fest mit eigenem Platz je Haushalt, Nachfrage für die Börse, Dorfrat plant {planned} Termine in 4 Wochen, " +  // ↳ Nennt die Planung ohne Spielleitung.
            $"Aufbau mit {pieces} Teilen auf 3 Dorfplänen ohne Wirkung auf den Spielstand, " +  // ↳ Girlanden, Mittelstück, Festtafel, Stände und Planwagen.
            $"Markttag bei Regen einmal um {moved} Tage verlegt mit denselben Waren, Hofpost, Talbote und Händler am Gasthof, " +  // ↳ BP-088.04.
            $"Speichern auf dem Weg zum Platz vor dem Gasthof ({walking} von 4 Haushalten unterwegs), nach dem Laden dieselben Plätze, " +  // ↳ Gang zum Festplatz, Laden und Weiterspielen.
            $"großes Frühlingsfest nach 60 verkauften Stück mit {big} % Gästen, drei Waren und Festtafel, stilles nach Dürre mit {quiet} % ohne Girlanden, Dank bei 30 Stück wie gewohnt, Ausblick im Kalender, " +  // ↳ BP-088.07.
            $"Probenhof ohne Dorfleben, Laden bytegenau und {rejected} Gegenproben");  // ↳ Nennt die Zahl der abgewiesenen Manipulationen.
    }  // ↳ Ende von Run

    // Katalog: vier Feste in der Reihenfolge der Jahreszeiten, Waren der Saison ohne Rezept, Grenzen für Gästetag und Börse.
    static void Catalog()  // ↳ Prüft den Katalog ohne Hof.
    {  // ↳ Beginn von Catalog
        var c=Valley.EventCatalog;  // ↳ Alle Arten.
        Check(c.Length==6&&c.Select(s=>s.Key).Distinct().Count()==6&&c.Take(4).All(s=>s.Fixed&&s.Chance==0&&s.Gap==0)&&  // ↳ Prüft „Katalog“
            c.Take(4).Select((s,i)=>s.Seasons.SequenceEqual([i])).All(x=>x)&&c.Skip(4).All(s=>!s.Fixed&&s.Chance is >0 and <100&&s.Gap>s.Days),"vier Feste, zwei wählbare Arten");  // ↳ Feste je Jahreszeit.
        foreach(var s in c){  // ↳ Prüft jede Art.
            Check(s.Guests is >Valley.GuestDayBase and <=Valley.GuestDayMost&&Valley.GuestCause(s.Name)&&s.Days is >=1 and <=3&&  // ↳ Gästetag und Anlass passen zu BP-094.13.
                s.Open>=360&&s.Open<s.Close&&s.Close<=1220&&s.Push is >0 and <=Valley.StrongestEventPush&&s.Goods is >=1 and <=3&&  // ↳ Zeiten im Tagesablauf, Schub in der Grenze der Börse.
                s.Place is "square" or "inn"&&s.Cause.Length is >0 and <=120&&s.Look.Length>0,"Grenzen · "+s.Key);  // ↳ Ort und Texte.
            foreach(var k in s.Wares)  // ↳ Bevorzugte Waren.
                Check(Valley.Content.Goods.TryGetValue(k,out var g)&&!Valley.Content.Recipe(k)&&g.Base>0&&s.Seasons.All(season=>g.Season.Contains(season)),"Ware außerhalb der Saison · "+s.Key+" · "+k);  // ↳ Nur Saisonware ohne Rezept.
        }  // ↳ Ende von Schleife über c
        Check(Valley.EventSpec("markttag") is {Kind:"market",Days:1}&&Valley.EventSpec("haendler") is {Kind:"visit",Days:2}&&Valley.EventSpec("x")==null,"Suche im Katalog");  // ↳ Prüft „Suche“
    }  // ↳ Ende von Catalog

    // Höfe aus Valley.Create bleiben ohne Dorfleben: kein Kalender, kein Gästetag, keine Hofpost, Dorfschau wie bisher.
    static void Plain()  // ↳ Prüft einen Probenhof über den ersten Schautag.
    {  // ↳ Beginn von Plain
        var v=Valley.Create(263);v.BeginObserving();  // ↳ Probenhof wie in den übrigen Proben.
        Check(!v.VillageLife&&v.EventCandidates(5).Count==0&&v.EventsAhead(1,30).Count==0&&v.NextFestival(1)==null&&v.EventLine()=="","Probenhof ohne Kalender");  // ↳ Prüft „ohne Kalender“
        No(v.ScheduleEvent("markttag",5),"neuen Dorfplatz","Probenhof plant nicht");No(v.LeadEvents(true),"neuen Dorfplatz","Probenhof ohne Spielleitung");  // ↳ Befehle lehnen ab.
        Until(v,v.F.Options.Length);  // ↳ Bis zum ersten Schautag.
        Check(v.S.Events==null&&v.S.GuestDay==null&&Notes(v,"Dorfleben · ").Length==0&&Notes(v,"Dorfschau · Heute ist ").Single().Text.EndsWith("Hofchronik."),"Schautag ohne Fest");  // ↳ Dorfschau wie bisher.
    }  // ↳ Ende von Plain

    static (int planned,int market,int guests) Season()  // ↳ Spielt eine Jahreszeit auf einem neuen Hof.
    {  // ↳ Beginn von Season
        var v=Valley.NewFarm(7,"Probe",false);v.BeginObserving();  // ↳ Neuer Hof mit Dorfplatz.
        int length=v.F.Options.Length;  // ↳ 14 Tage je Jahreszeit.
        Check(v.VillageLife&&length==14&&v.S.Events==null,"neuer Hof mit Dorfleben");  // ↳ Prüft „neuer Hof“
        // Kalender am ersten Tag: das Frühlingsfest am Schautag, sonst nichts.
        var ahead=v.EventsAhead(1,length);  // ↳ Die erste Jahreszeit.
        Check(ahead.Count==1&&ahead[0] is {Key:"fruehlingsfest",Start:14,By:"fest"}&&v.NextFestival(1)?.Start==14&&v.NextFestival(15)?.Key=="sommerfest"&&  // ↳ Prüft „Kalender“
            v.EventOn(28)?.Key=="sommerfest"&&v.EventOn(42)?.Key=="erntedankfest"&&v.EventOn(56)?.Key=="lichtermarkt"&&v.EventOn(70)?.Key=="fruehlingsfest","Feste am Schautag");  // ↳ Ein Fest je Jahreszeit, dann von vorn.
        // Vorschläge für die Spielleitung: erst ab übermorgen, höchstens zwei Wochen voraus, nicht am Fest und nicht daneben.
        Check(v.EventCandidates(2).Count==0&&v.EventCandidates(16).Count==0&&v.EventCandidates(13).Count==0&&v.EventCandidates(15).Count==0,"Vorschläge im Fenster");  // ↳ Prüft „Fenster“
        var options=v.EventCandidates(5);  // ↳ Tag 5 im Frühling.
        Check(options.Select(o=>o.Key).SequenceEqual(["markttag","haendler"])&&options.All(o=>o.Start==5&&o.Effect.StartsWith("Haushalte ",StringComparison.Ordinal))&&  // ↳ Prüft „Vorschläge“
            options[0].Effect.Contains("Lohn von auswärts 115 %")&&options[0].Effect.Contains("Nachfrage +3 % für "),"Vorschläge mit Wirkung · "+string.Join(" | ",options.Select(o=>o.Effect)));  // ↳ Wirkung in Worten.
        var twin=Valley.NewFarm(7,"Probe",false);  // ↳ Gleiche Weltzahl.
        Check(twin.EventCandidates(5).SequenceEqual(options)&&twin.VillageChoice(9)==v.VillageChoice(9)&&twin.EventWares(Valley.EventCatalog[0],14).SequenceEqual(v.EventWares(Valley.EventCatalog[0],14)),"gleiche Höfe, gleicher Kalender");  // ↳ Kein Hofzufall.
        // Eine Spielleitung übernimmt. Ablehnungen nennen ihren Grund.
        Yes(v.LeadEvents(true));Check(v.EventsLed&&v.S.Events is {Led:true,Planned.Count:0},"Spielleitung plant");  // ↳ Der Dorfrat schweigt jetzt.
        No(v.ScheduleEvent("fruehlingsfest",5),"fest im Kalender","Fest nicht wählbar");No(v.ScheduleEvent("zirkus",5),"Unbekanntes","unbekannte Art");  // ↳ Feste und Fremdes.
        No(v.ScheduleEvent("markttag",2),"frühestens in 2","zu früh");No(v.ScheduleEvent("markttag",16),"spätestens in 14","zu spät");  // ↳ Planungsfenster.
        No(v.ScheduleEvent("markttag",13),"Am Tag 14 ist Frühlingsfest","Tag vor dem Fest");  // ↳ Ein freier Tag vor dem Fest.
        Yes(v.ScheduleEvent("markttag",5));No(v.ScheduleEvent("haendler",6),"Am Tag 5 ist Markttag","freier Tag nach dem Markttag");  // ↳ Höchstens ein Termin je Tag, ein freier Tag dazwischen.
        Yes(v.ScheduleEvent("haendler",7));No(v.ScheduleEvent("markttag",9),"Am Tag 8 ist Wanderhändler","freier Tag nach dem Händler");  // ↳ Der Händler bleibt zwei Tage.
        No(v.ScheduleEvent("markttag",10),"höchstens alle 6 Tage","Abstand zweier Markttage");Yes(v.ScheduleEvent("markttag",11));  // ↳ Sechs Tage Abstand genügen.
        Check(v.S.Events!.Planned.Select(p=>(p.Key,p.Start,p.Booked,p.By)).SequenceEqual([("markttag",5,1,"leitung"),("haendler",7,1,"leitung"),("markttag",11,1,"leitung")]),"drei Termine im Spielstand");  // ↳ Geordnet mit Herkunft.
        v=Reload(v);v.BeginObserving();  // ↳ Termine überstehen Speichern und Laden bytegenau.
        var plain=Valley.NewFarm(7,"Probe",false);Yes(plain.LeadEvents(true));plain.BeginObserving();  // ↳ Dieselbe Welt ohne Termin als Vergleich für die Nachfrage.
        // Nachfrage für die Börse: je Termin und Tag, mit Restdauer. Der Kalender ändert keinen Preis.
        var quotes=v.F.Market.ToDictionary(x=>x.Key,x=>x.Value.Interest);  // ↳ Marktlage vor der Abfrage.
        var five=v.EventMarket(5);var seven=v.EventMarket(7);var eight=v.EventMarket(8);var fest=v.EventMarket(14);  // ↳ Markttag, Händler an zwei Tagen, Fest.
        Check(five.Count==2&&five.All(x=>x is {Permille:30,Start:5,Days:1,Cause:"Markttag"})&&five.Select(x=>x.Ware).Distinct().Count()==2&&v.EventMarket(6).Count==0&&  // ↳ Prüft „Nachfrage“
            seven.Count==1&&seven[0] is {Permille:45,Start:7,Days:2,Cause:"Wanderhändler"}&&eight.Single()==seven[0] with{Days=1}&&  // ↳ Restdauer am zweiten Tag.
            fest.Count==2&&fest.All(x=>x.Permille==40&&Valley.EventCatalog[0].Wares.Contains(x.Ware))&&  // ↳ Festwaren aus der Frühlingsliste.
            five.Concat(seven).All(x=>!Valley.Content.Recipe(x.Ware)&&Valley.Content.Goods[x.Ware].Season.Contains(0))&&  // ↳ Saisonware ohne Rezept.
            v.F.Market.All(x=>quotes[x.Key]==x.Value.Interest),"Nachfrage · "+string.Join(", ",five.Concat(seven).Concat(fest).Select(x=>x.Ware+" "+x.Permille)));  // ↳ Kein Preis geändert.
        Check(five.All(x=>v.CalendarDemand(x.Ware,5)==30)&&seven.All(x=>v.CalendarDemand(x.Ware,7)==45)&&v.CalendarDemand(five[0].Ware,6)==0,"Börse nimmt den Schub der Termine auf");  // ↳ Haken CalendarPush (BP-066.11): Markttag 30 ‰, Händler 45 ‰, am Tag danach nichts.
        // Vortag: Hofpost und Talbote kündigen den Markttag an.
        Until(v,4);  // ↳ Morgen von Tag 4.
        var eve=Notes(v,"Dorfleben · Morgen ist Markttag auf dem Dorfplatz von 8 bis 13 Uhr. Gefragt sind ");  // ↳ Was, wo und wann zuerst, dann die Waren.
        Check(eve.Length==1&&eve[0] is {Day:4,Kind:BulletinKind.Market,Path:"events",Read:false}&&  // ↳ Prüft „Vortag“
            eve[0].Text.EndsWith(". "+v.EventCause(v.EventOn(5)!)+" Gäste von auswärts bringen den Haushalten mehr Lohn.")&&  // ↳ Anlass nach Jahreszeit und Jahr (BP-088.08) und Gäste am Ende.
            CalendarBook.Causes("markttag",0,1).Any(r=>r.Text==v.EventCause(v.EventOn(5)!))&&  // ↳ Ein Anlass des ersten Frühlings aus Dorfkalender.psv.
            v.Edition().Contains("Dorfleben · Morgen Markttag auf dem Dorfplatz, 8 bis 13 Uhr")&&v.Edition().Count()<=4&&v.S.GuestDay==null,"Vortag · "+eve.FirstOrDefault()?.Text);  // ↳ Talbote mit höchstens vier Zeilen.
        // Markttag: Gästetag, Meldung, Talbote und Haushalte auf dem Platz.
        Night(v);  // ↳ Morgen von Tag 5.
        var today=Notes(v,"Dorfleben · Heute ist Markttag auf dem Dorfplatz von 8 bis 13 Uhr.");  // ↳ Meldung am Tag.
        Check(v.GuestDayTonight==115&&v.S.GuestDay is {Day:5,Percent:115,Cause:"Markttag"}&&today.Length==1&&today[0].Day==5&&v.StillCurrent(today[0])&&!v.StillCurrent(eve[0])&&  // ↳ Prüft „Markttag“
            v.EventToday?.Key=="markttag"&&v.Edition().Contains("Dorfleben · Heute Markttag auf dem Dorfplatz, 8 bis 13 Uhr"),"Markttag · "+v.GuestDayTonight);  // ↳ Gästetag und Zeile des Talboten.
        // Nachfrage am Markttag: Nur die gefragten Waren und ihr Eingekochtes steigen um den Schub, im Band der Anfragen.
        Until(plain,5);  // ↳ Vergleichshof am selben Morgen.
        var lifted=five.Select(x=>x.Ware).ToHashSet();  // ↳ Gefragte Waren des Markttags.
        static string Ware(string k)=>Valley.Content.Recipe(k)?Valley.Content.Goods[k].Input:k;  // ↳ Eingekochtes zählt über seine Zutat.
        var moved=v.F.Market.Where(x=>x.Value.Interest!=plain.F.Market[x.Key].Interest).Select(x=>x.Key).ToArray();  // ↳ Waren mit anderer Nachfrage als ohne Termin.
        Check(moved.All(k=>lifted.Contains(Ware(k)))&&lifted.All(w=>Math.Abs(v.F.Market[w].Interest-Math.Clamp(plain.F.Market[w].Interest*1.03,.82,1.18))<1e-12)&&  // ↳ Prüft „Nachfrage“
            v.F.Market.Where(x=>lifted.Contains(Ware(x.Key))).All(x=>x.Value.Interest==v.F.Market[Ware(x.Key)].Interest&&x.Value.Interest is >=.82 and <=1.18),  // ↳ Eingekochtes folgt, alles im Band.
            "Nachfrage am Markttag · "+string.Join(", ",lifted.Select(w=>$"{w} {plain.F.Market[w].Interest:0.000}→{v.F.Market[w].Interest:0.000}")));  // ↳ Nennt vorher und nachher.
        int square=Gathered(v,630,"Markttag auf dem Dorfplatz");  // ↳ Haushalte um halb elf auf dem Platz.
        Check(square>=3&&v.Buyers.Count(v.AtEvent)==square,$"Haushalte auf dem Markttag · {square} · "+string.Join(" | ",v.Buyers.Select(v.Whereabouts)));  // ↳ Die meisten Haushalte sind da, AtEvent zählt dieselben.
        Check(Gathered(v,830,"Markttag auf dem Dorfplatz")==0&&!v.Buyers.Any(v.AtEvent),"nach dem Markttag wieder im Alltag");  // ↳ Um 13:50 Uhr ist der Markt vorbei, auch mit persönlicher Verschiebung.
        Night(v);  // ↳ Morgen von Tag 6.
        Check(v.Buyers.All(a=>a.LastPay is {Day:5,Boost:115})&&v.S.GuestDay==null&&v.GuestDayTonight==Valley.GuestDayBase,"Lohnzettel mit Gästetag 115 %");  // ↳ Die Nacht wendet den Gästetag einmal an.
        Check(Notes(v,"Dorfleben · Morgen kommt der Wanderhändler für 2 Tage zum Gasthof, jeweils von 9 bis 17 Uhr. Gefragt ist ").Single().Day==6,"Vortag des Händlers");  // ↳ Ankündigung am Vortag.
        Night(v);  // ↳ Morgen von Tag 7.
        Check(v.GuestDayTonight==110&&Notes(v,"Dorfleben · Heute kommt der Wanderhändler für 2 Tage zum Gasthof").Single().Day==7&&  // ↳ Prüft „Händler“
            v.Edition().Contains("Dorfleben · Heute Wanderhändler am Gasthof, 9 bis 17 Uhr"),"erster Tag des Händlers");  // ↳ Gästetag und Talbote.
        int cart=Gathered(v,720,"Wanderhändler am Gasthof");  // ↳ Mittags am Planwagen.
        Check(cart>=3,$"Haushalte am Planwagen · {cart} · "+string.Join(" | ",v.Buyers.Select(v.Whereabouts)));  // ↳ Die meisten Haushalte sind da.
        Night(v);  // ↳ Morgen von Tag 8.
        Check(v.GuestDayTonight==110&&Notes(v,"Dorfleben · Heute kommt der Wanderhändler").Length==1&&v.EventToday is {Start:7,Key:"haendler"},"zweiter Tag des Händlers");  // ↳ Keine zweite Meldung.
        v.F.Weather="rain";  // ↳ Probe: Regen am zweiten Tag.
        int dry=Gathered(v,780,"Wanderhändler im Gasthof");  // ↳ Bei Regen trifft sich das Dorf drinnen.
        Check(dry>=3&&v.Buyers.Count(v.AtEvent)==dry,$"Regen · {dry} · "+string.Join(" | ",v.Buyers.Select(v.Whereabouts)));  // ↳ Die Haushalte gehen in den Gasthof, auch dort zählen sie als dabei.
        // Am Vortag des Schautags nennt die Dorfschau das Fest, eine eigene Meldung gibt es nicht.
        Until(v,13);  // ↳ Morgen von Tag 13.
        var show=Notes(v,"Dorfschau · Morgen ist Frühjahrsschau · ").Single();  // ↳ Ankündigung der Dorfschau.
        Check(show.Text.EndsWith(" Dazu ist Frühlingsfest auf dem Dorfplatz ab 14 Uhr: Maibaum mit Bändern und Kränzen."+v.FeastProgramme(14)+" Zum Mitmachen: Kranz für den Maibaum.")&&Notes(v,"Dorfleben · ").All(n=>n.Day!=13)&&  // ↳ Fest mit Schmuck und Programmpunkt (BP-088.08), dahinter die Festaufgabe (BP-088.06).
            v.Buyers.All(a=>a.LastPay is {Day:12,Boost:null}),"Fest in der Ankündigung · "+show.Text);  // ↳ Tag 12 ohne Gästetag.
        Night(v);  // ↳ Morgen von Tag 14, Schautag.
        Check(v.GuestDayTonight==125&&v.S.GuestDay is {Cause:"Frühlingsfest"}&&Notes(v,"Dorfschau · Heute ist Frühjahrsschau · ").Single().Text.Contains("Dazu ist Frühlingsfest")&&  // ↳ Prüft „Fest“
            v.Edition().Contains("Dorfleben · Heute Frühlingsfest mit Frühjahrsschau auf dem Dorfplatz, 14 bis 20 Uhr"),"Frühlingsfest am Schautag");  // ↳ Gästetag und Talbote.
        int festival=Gathered(v,930,"Frühlingsfest auf dem Dorfplatz");  // ↳ Nachmittags auf dem Platz.
        Check(festival>=3,$"Haushalte beim Fest · {festival} · "+string.Join(" | ",v.Buyers.Select(v.Whereabouts)));  // ↳ Die meisten Haushalte feiern mit.
        int guests=v.GuestDayTonight;  // ↳ Gästetag des Fests für die Ergebniszeile.
        // Der Dorfrat übernimmt wieder und plant vier Wochen lang ohne Spielleitung.
        Yes(v.LeadEvents(false));Check(!v.EventsLed&&v.S.Events is {Led:false},"Dorfrat plant wieder");  // ↳ Geplante Termine bleiben.
        int from=v.F.Day;  // ↳ Beginn der Rückschau.
        Until(v,from+28);  // ↳ Vier Wochen.
        var council=v.S.Events?.Planned.Where(p=>p.By=="dorf").ToList()??[];  // ↳ Termine des Dorfrats.
        Check(council.Count>=2&&council.All(p=>p.Start==p.Booked+Valley.EventPlanAhead&&p.Booked>from)&&  // ↳ Prüft „Dorfrat“
            council.All(p=>v.EventOn(p.Start)?.By=="dorf"),"Dorfrat plant · "+string.Join(", ",council.Select(p=>p.Key+" "+p.Start)));  // ↳ Vier Tage voraus.
        v=Reload(v);  // ↳ Kalender des Dorfrats bytegenau.
        Damage(v);  // ↳ Manipulationen am Spielstand.
        return (council.Count,115,guests);  // ↳ Zahlen für die Ergebniszeile.
    }  // ↳ Ende von Season

    // Gang zum Platz am Termin (BP-088.01): Der Hof lässt sich speichern, während Haushalte zu ihren Plätzen abseits der
    // Gemeindewege gehen. Der geladene Hof vergibt dieselben Plätze, beide Höfe gehen eine Stunde lang gleich weiter.
    static int Walking()  // ↳ Liefert die Zahl der Haushalte, die beim Speichern zu einem Platz auf dem Rasen unterwegs waren.
    {  // ↳ Beginn von Walking
        var v=Valley.NewFarm(1234,"Probe",false);Yes(v.LeadEvents(true));Yes(v.ScheduleEvent("haendler",3));  // ↳ Auf dieser Weltzahl liegen Plätze vor dem Gasthof auf Rasen.
        Until(v,3);v.F.Weather="cloud";  // ↳ Morgen von Tag 3, trocken, damit niemand in den Gasthof geht.
        bool Lawn(Cell c)=>!v.S.Sites.Any(s=>s.Owner==1&&s.Kind=="path"&&s.At==c);  // ↳ Zelle ohne Gemeindeweg.
        int walking=0;  // ↳ Haushalte unterwegs zu einem Platz auf dem Rasen.
        for(int minute=541;minute<=700&&walking==0;minute++){  // ↳ Minute für Minute ab Beginn des Händlers.
            v.Advance((minute-v.F.Minutes)/Valley.ClockRate);  // ↳ Zeitsprung in Spielminuten.
            walking=v.Buyers.Count(a=>a.Jobs is [{Tool:"visit"} j]&&Lawn(j.Goal));  // ↳ Zählt die Gänge zu Plätzen auf dem Rasen.
        }  // ↳ Ende der Suche
        Check(walking>0,"kein Gang zu einem Platz auf dem Rasen");  // ↳ Die Probe braucht den Fall, an dem das Speichern früher scheiterte.
        Valley copy;  // ↳ Geladene Kopie desselben Augenblicks.
        try{copy=ValleyStore.Decode(ValleyStore.Encode(v));}  // ↳ Speichern prüft auch die Ziele der Haushalte.
        catch(InvalidDataException e){throw new InvalidOperationException("Dorfleben · Gang zum Platz nicht speicherbar · "+(e.InnerException??e).Message);}  // ↳ Früher „Besuchsziel“.
        for(int step=0;step<60;step++){v.Advance(1/Valley.ClockRate);copy.Advance(1/Valley.ClockRate);}  // ↳ Beide Höfe eine Spielstunde weiter, Minute für Minute.
        string Places(Valley w)=>string.Join(" | ",w.Buyers.Select(a=>$"{a.Id} {a.At.X},{a.At.Z}"));  // ↳ Standorte für die Meldung.
        Check(ValleyStore.Encode(v).AsSpan().SequenceEqual(ValleyStore.Encode(copy)),$"nach dem Laden andere Plätze · {Places(v)} gegen {Places(copy)}");  // ↳ Gleiche Plätze, gleicher Spielstand.
        var there=v.Buyers.Where(v.AtEvent).ToArray();  // ↳ Haushalte am Planwagen.
        Check(there.Length>=3&&there.Select(a=>a.At).Distinct().Count()==there.Length,"eigener Platz je Haushalt · "+Places(v));  // ↳ Jeder steht auf seiner eigenen Zelle.
        return walking;  // ↳ Zahl für die Ergebniszeile.
    }  // ↳ Ende von Walking

    // BP-088.07 · Festformen. Ohne Hof: Schwellen und Abwandlung der Katalogarten. Auf vier Höfen gleicher Weltzahl: Ein
    // Hof verkauft in der ersten Jahreszeit 60 Stück (ein echter Verkauf am Dorfmarkt, der Rest als Probe im Tagesbuch)
    // und feiert groß, einer erlebt ohne Verkauf eine Dürre und feiert still, einer versorgt das Tal in der Dürre mit 30
    // Stück und feiert wie gewohnt mit Dank, einer bleibt zum Vergleich ohne Form. Geprüft werden Ausblick, Form am
    // Vorabend, Hofpost, Talbote, Gästetag, Nachfrage, Aufbau, Plätze der Haushalte, Speichern und Laden, Abräumen nach
    // vier Wochen und abgewiesene Manipulationen.
    static (int big,int quiet) Forms()  // ↳ Liefert den Gästetag des großen und des stillen Fests.
    {  // ↳ Beginn von Forms
        Check(Valley.FeastPlenty(14)==60&&Valley.FeastPlenty(7)==25&&Valley.FeastPlenty(28)==130&&  // ↳ Fünf Stück je gezähltem Tag.
            Valley.FeastRelief(14)==30&&Valley.FeastRelief(7)==12&&Valley.FeastRelief(28)==65,"Schwellen der Festformen");  // ↳ Die Hälfte versorgt das Tal in der Not.
        foreach(var spec in Valley.EventCatalog){  // ↳ Jede Art des Katalogs.
            var large=Valley.FeastShape(spec,"gross");var calm=Valley.FeastShape(spec,"still");var thanks=Valley.FeastShape(spec,"dank");  // ↳ Drei Formen.
            if(!spec.Fixed){Check(large==spec&&calm==spec&&thanks==spec,"wählbarer Termin ohne Form · "+spec.Key);continue;}  // ↳ Markttag und Händler bleiben.
            Check(large is {Form:"gross",Goods:3,Push:50}&&large.Guests==Math.Min(Valley.GuestDayMost,spec.Guests+Valley.FeastGuests)&&large.Look=="Festtafel, "+spec.Look&&  // ↳ Mehr Gäste, eine Ware mehr, Festtafel.
                calm is {Form:"still",Goods:1,Push:50}&&calm.Guests==spec.Guests-Valley.QuietGuests&&thanks==spec with{Form="dank"}&&  // ↳ Weniger Gäste und eine Ware, Dank ändert keine Zahl.
                large.Key==spec.Key&&large.Name==spec.Name&&calm.Name==spec.Name&&calm.Open==spec.Open&&calm.Close==spec.Close,"Abwandlung · "+spec.Key);  // ↳ Kennung, Name und Zeiten bleiben.
        }  // ↳ Ende von Schleife über den Katalog
        static Valley Farm(){var w=Valley.NewFarm(7,"Probe",false);w.BeginObserving();return w;}  // ↳ Gleiche Weltzahl wie Season.
        var plain=Farm();var gross=Farm();var still=Farm();var dank=Farm();  // ↳ Vergleichshof und drei Höfe der Probe.
        var wares=plain.EventWares(Valley.EventCatalog[0],14);  // ↳ Waren des gewohnten Frühlingsfests.
        Check(gross.FeastLine(14)=="Frühlingsfest in 13 Tagen: Verkauft dein Hof bis Tag 12 noch 60 Stück, feiert das Dorf groß.","Ausblick am ersten Tag · "+gross.FeastLine(14));  // ↳ Ziel in Stück.
        // Ein echter Verkauf am Dorfmarkt zählt, dazu weitere Stück der Jahreszeit als Probe im Tagesbuch.
        FarmFixtures.Stock(gross,"radish",6);int sold=Sell(gross,"radish");  // ↳ Radieschen aus dem Lager.
        Check(sold>0&&gross.F.Log.Sales.Values.Sum()==sold,"Verkauf am Dorfmarkt im Tagesbuch · "+sold);  // ↳ Dieselbe Buchung wie jeder Verkauf.
        static void Sun(Valley w){w.F.Weather="sun";w.F.Forecast="sun";}  // ↳ Probe: Sonne heute und morgen.
        Sun(still);Sun(dank);dank.F.Log.Sales["radish"]=30;  // ↳ Probe: Die Dürre beginnt, der Hof mit Dank liefert am ersten Tag 30 Stück.
        void All(){Sun(still);Sun(dank);Night(plain);Night(gross);Night(still);Night(dank);}  // ↳ Ein Tag auf allen Höfen.
        All();Check(gross.FeastOutlook(14) is {Form:"",Hardship:""} o&&o.Supply==sold,"Verkauf im Ausblick · "+gross.FeastOutlook(14));  // ↳ Der Tagesbericht zählt.
        gross.F.Log.Sales["radish"]=60-sold;All();  // ↳ Probe: weitere Verkäufe am zweiten Tag.
        Check(gross.FeastLine(14)=="Frühlingsfest in 11 Tagen: Dein Hof hat in diesem Frühling schon 60 Stück verkauft. Das Dorf feiert groß."&&  // ↳ Die Schwelle ist erreicht.
            dank.FeastLine(14)=="Frühlingsfest in 11 Tagen: Verkauft dein Hof bis Tag 12 noch 30 Stück, feiert das Dorf groß.","Ausblick mit Verkauf · "+gross.FeastLine(14)+" | "+dank.FeastLine(14));  // ↳ Noch ohne Dürre.
        while(plain.F.Day<13)All();  // ↳ Bis zum Vorabend.
        // Vorabend: Die Form steht fest, Hofpost, Talbote und Kalender nennen sie mit ihrem Grund.
        Check(still.S.Dry is {Days:>=12}&&dank.S.Dry is {Days:>=12}&&plain.FeastOf(14)==null&&plain.S.Events?.Feasts==null&&  // ↳ Dürre auf zwei Höfen, ohne Form nichts im Spielstand.
            gross.FeastOf(14)==new FeastPlan(14,"gross",60,"")&&still.FeastOf(14)==new FeastPlan(14,"still",0,"duerre")&&dank.FeastOf(14)==new FeastPlan(14,"dank",30,"duerre"),  // ↳ Drei Formen.
            $"Formen am Vorabend · {still.S.Dry?.Days} · {gross.FeastOf(14)} · {still.FeastOf(14)} · {dank.FeastOf(14)}");  // ↳ Nennt den Stand.
        string Eve(Valley w)=>Notes(w,"Dorfschau · Morgen ist Frühjahrsschau · ").Single().Text;  // ↳ Ankündigung der Dorfschau.
        const string Task=" Zum Mitmachen: Kranz für den Maibaum.";  // ↳ Satz der Festaufgabe hinter jeder Form (BP-088.06).
        Check(Eve(gross).EndsWith(" Dazu ist großes Frühlingsfest auf dem Dorfplatz ab 14 Uhr: Festtafel, Maibaum mit Bändern und Kränzen. Dein Hof hat das Tal in diesem Frühling mit 60 Stück beliefert."+gross.FeastProgramme(14)+Task)&&  // ↳ Groß mit Grund, danach Programmpunkt (BP-088.08) und Festaufgabe.
            Eve(still).EndsWith(" Dazu ist stilles Frühlingsfest auf dem Dorfplatz ab 14 Uhr: Maibaum mit Bändern und Kränzen. Wegen der Dürre feiert das Dorf im kleinen Kreis."+still.FeastProgramme(14)+Task)&&  // ↳ Still mit Grund, Programmpunkt und Festaufgabe.
            Eve(dank).EndsWith(" Dazu ist Frühlingsfest auf dem Dorfplatz ab 14 Uhr: Maibaum mit Bändern und Kränzen. Dein Hof hat das Tal trotz der Dürre mit 30 Stück versorgt."+dank.FeastProgramme(14)+Task)&&  // ↳ Wie gewohnt mit Dank, Programmpunkt und Festaufgabe.
            Eve(plain).EndsWith(" Dazu ist Frühlingsfest auf dem Dorfplatz ab 14 Uhr: Maibaum mit Bändern und Kränzen."+plain.FeastProgramme(14)+Task)&&plain.FeastProgramme(14).Length>0,  // ↳ Ohne Form folgen Programmpunkt und Festaufgabe direkt dem Schmuck.
            "Hofpost am Vorabend · "+Eve(gross)+" | "+Eve(still)+" | "+Eve(dank));  // ↳ Nennt die Ankündigungen.
        Check(gross.FeastLine(14)=="Morgen großes Frühlingsfest. Dein Hof hat das Tal in diesem Frühling mit 60 Stück beliefert."&&  // ↳ Kalender groß.
            still.FeastLine(14)=="Morgen stilles Frühlingsfest. Wegen der Dürre feiert das Dorf im kleinen Kreis."&&  // ↳ Kalender still.
            dank.FeastLine(14)=="Morgen Frühlingsfest wie gewohnt. Dein Hof hat das Tal trotz der Dürre mit 30 Stück versorgt."&&plain.FeastLine(14)=="Morgen Frühlingsfest wie gewohnt."&&  // ↳ Kalender mit Dank und ohne Form.
            gross.Edition().Contains("Dorfleben · Morgen großes Frühlingsfest mit Frühjahrsschau auf dem Dorfplatz, 14 bis 20 Uhr")&&  // ↳ Talbote mit Form.
            still.Edition().Contains("Dorfleben · Morgen stilles Frühlingsfest mit Frühjahrsschau auf dem Dorfplatz, 14 bis 20 Uhr"),"Ausblick am Vorabend · "+gross.FeastLine(14)+" | "+still.FeastLine(14)+" | "+dank.FeastLine(14));  // ↳ Nennt die Zeilen.
        // Gegenproben am Vorabend: Jede Form muss zu Schautag, Verkauf und Wetterschaden passen.
        static void Put(Valley w,FeastPlan p)=>w.S.Events!.Feasts![0]=p;  // ↳ Ersetzt die Form des Hofs.
        static FeastPlan Plan(Valley w)=>w.S.Events!.Feasts![0];  // ↳ Form des Hofs.
        Rejected(gross,"unbekannte Festform",w=>Put(w,Plan(w) with{Form="riesig"}));  // ↳ Nur drei Formen.
        Rejected(gross,"groß unter der Schwelle",w=>Put(w,Plan(w) with{Supply=59}));  // ↳ Groß erst ab 60 Stück.
        Rejected(gross,"Dank trotz großer Lieferung",w=>Put(w,new(14,"dank",60,"duerre")));  // ↳ Ab der Schwelle immer groß.
        Rejected(gross,"still ohne Wetterschaden",w=>Put(w,new(14,"still",0,"")));  // ↳ Still nur nach einem Schaden.
        Rejected(gross,"Dank ohne Wetterschaden",w=>Put(w,new(14,"dank",30,"")));  // ↳ Dank nur in der Not.
        Rejected(gross,"Dank unter der Versorgung",w=>Put(w,new(14,"dank",29,"duerre")));  // ↳ Dank erst ab 30 Stück.
        Rejected(gross,"still trotz Versorgung",w=>Put(w,new(14,"still",30,"duerre")));  // ↳ Ab 30 Stück dankt das Dorf.
        Rejected(gross,"unbekannter Wetterschaden",w=>Put(w,Plan(w) with{Hardship="sturm"}));  // ↳ Nur bekannte Schäden.
        Rejected(gross,"negative Stückzahl",w=>Put(w,new(14,"still",-1,"duerre")));  // ↳ Zähler ab null.
        Rejected(gross,"Form an einem anderen Tag",w=>Put(w,Plan(w) with{Day=13}));  // ↳ Nur Schautage.
        Rejected(gross,"Form vor dem Vorabend",w=>Put(w,Plan(w) with{Day=28}));  // ↳ Frühestens am Vorabend.
        Rejected(gross,"Form vor Spielbeginn",w=>Put(w,Plan(w) with{Day=0}));  // ↳ Schautage beginnen mit Tag 14.
        Rejected(gross,"doppelte Form",w=>w.S.Events!.Feasts!.Add(Plan(w)));  // ↳ Eine Form je Schautag, aufsteigend.
        Rejected(gross,"leere Liste der Formen",w=>w.S.Events!.Feasts!.Clear());  // ↳ Ohne Form keine Liste.
        gross=Reload(gross);still=Reload(still);dank=Reload(dank);foreach(var w in new[]{gross,still,dank})w.BeginObserving();  // ↳ Formen überstehen Speichern und Laden bytegenau.
        // Schautag: Gästetag, Nachfrage, Talbote, Schmuck und Plätze der Haushalte folgen der Form.
        All();  // ↳ Morgen von Tag 14.
        var fest=plain.EventToday!;var mast=plain.EventStage(fest);var garlands=plain.EventGarlands(fest);  // ↳ Gewohntes Fest als Vergleich.
        var big=gross.EventToday!;var quiet=still.EventToday!;var thank=dank.EventToday!;  // ↳ Die drei Feste.
        Check(big.Spec.Form=="gross"&&quiet.Spec.Form=="still"&&thank.Spec.Form=="dank"&&fest.Spec.Form==""&&big.Name=="Frühlingsfest"&&quiet.Name=="Frühlingsfest","Feste mit Form am Schautag");  // ↳ Name bleibt.
        Check(gross.GuestDayTonight==140&&still.GuestDayTonight==115&&dank.GuestDayTonight==125&&plain.GuestDayTonight==125&&gross.S.GuestDay is {Percent:140,Cause:"Frühlingsfest"},  // ↳ Gästetag nach der Form.
            $"Gästetag · {gross.GuestDayTonight} · {still.GuestDayTonight} · {dank.GuestDayTonight}");  // ↳ Nennt die Werte.
        var more=gross.EventMarket(14);var less=still.EventMarket(14);  // ↳ Nachfrage für die Börse.
        Check(more.Count==3&&more.All(x=>x.Permille==50)&&more.Take(2).Select(x=>x.Ware).SequenceEqual(wares)&&less.Count==1&&less[0] is {Permille:50}&&less[0].Ware==wares[0]&&  // ↳ Eine Ware mehr oder nur die erste.
            dank.EventMarket(14).SequenceEqual(plain.EventMarket(14)),"Nachfrage nach Form · "+string.Join(", ",more.Concat(less).Select(x=>x.Ware+" "+x.Permille)));  // ↳ Dank ändert die Nachfrage nicht.
        Check(gross.FeastOrigin(big)=="Großes Jahreszeitenfest zur Frühjahrsschau"&&still.FeastOrigin(quiet)=="Stilles Jahreszeitenfest zur Frühjahrsschau"&&  // ↳ Herkunft im Kalender.
            dank.FeastOrigin(thank)=="Jahreszeitenfest zur Frühjahrsschau"&&plain.FeastOrigin(fest)=="Jahreszeitenfest zur Frühjahrsschau"&&  // ↳ Mit Dank und ohne Form wie bisher.
            gross.FeastNote(big)=="Anlass: 60 Stück vom Hof in diesem Frühling"&&still.FeastNote(quiet)=="Anlass: Dürre in diesem Frühling"&&  // ↳ Anlass groß und still.
            dank.FeastNote(thank)=="Anlass: 30 Stück vom Hof trotz der Dürre"&&plain.FeastNote(fest)==null,  // ↳ Anlass mit Dank, ohne Form der Schmuck.
            $"Kalender am Schautag · {gross.FeastOrigin(big)} · {gross.FeastNote(big)} · {still.FeastNote(quiet)} · {dank.FeastNote(thank)}");  // ↳ Nennt die Zeilen.
        Check(gross.Edition().Contains("Dorfleben · Heute großes Frühlingsfest mit Frühjahrsschau auf dem Dorfplatz, 14 bis 20 Uhr")&&  // ↳ Talbote groß.
            still.Edition().Contains("Dorfleben · Heute stilles Frühlingsfest mit Frühjahrsschau auf dem Dorfplatz, 14 bis 20 Uhr")&&  // ↳ Talbote still.
            dank.Edition().Contains("Dorfleben · Heute Frühlingsfest mit Frühjahrsschau auf dem Dorfplatz, 14 bis 20 Uhr"),"Talbote am Schautag");  // ↳ Mit Dank wie gewohnt.
        var stage=gross.EventStage(big);  // ↳ Mittelstück und Festtafel.
        Check(mast.Count==1&&stage.Count==2&&stage[0]==mast[0]&&stage[1].Kind=="tafel"&&still.EventStage(quiet).SequenceEqual(mast)&&dank.EventStage(thank).SequenceEqual(mast)&&  // ↳ Mittelstück überall am selben Platz.
            still.EventGarlands(quiet).Count==0&&dank.EventGarlands(thank).Count==garlands.Count&&gross.EventGarlands(big).Count==garlands.Count&&garlands.Count>0,  // ↳ Still ohne Girlanden.
            $"Aufbau nach Form · {string.Join(" | ",stage)} · {garlands.Count}");  // ↳ Nennt den Aufbau.
        var table=stage[1];bool along=table.Degrees%180==0;  // ↳ Tafel längs zu X oder zu Z.
        bool Under(Cell c)=>Math.Abs(c.X+.5-table.X)<(along?1.5:1)&&Math.Abs(c.Z+.5-table.Z)<(along?1:1.5);  // ↳ Zelle unter Tafel und Bänken.
        int feasting=Gathered(gross,930,"Frühlingsfest auf dem Dorfplatz");  // ↳ Nachmittags beim großen Fest.
        Check(feasting>=3&&gross.Buyers.Where(gross.AtEvent).All(a=>!Under(a.At)),$"Haushalte neben der Festtafel · {feasting} · {table} · "+string.Join(" | ",gross.Buyers.Select(a=>a.At)));  // ↳ Niemand steht in der Tafel.
        Check(Gathered(still,930,"Frühlingsfest auf dem Dorfplatz")>=3,"Haushalte beim stillen Fest");  // ↳ Auch still feiert das Dorf.
        // Der Tag danach: Der Ausblick nennt das nächste Fest, die anhaltende Dürre macht es still, außer der Hof liefert.
        All();  // ↳ Morgen von Tag 15.
        Check(still.FeastLine(28)=="Sommerfest in 13 Tagen: Wegen der Dürre feiert das Dorf still, außer dein Hof verkauft bis Tag 26 noch 30 Stück."&&  // ↳ Still, solange nichts geliefert wird.
            gross.FeastLine(28)=="Sommerfest in 13 Tagen: Verkauft dein Hof bis Tag 26 noch 60 Stück, feiert das Dorf groß.","Ausblick auf das Sommerfest · "+still.FeastLine(28)+" | "+gross.FeastLine(28));  // ↳ Jede Jahreszeit zählt neu.
        dank.F.Log.Sales["radish"]=30;All();  // ↳ Probe: 30 Stück in der neuen Jahreszeit.
        Check(dank.FeastLine(28)=="Sommerfest in 12 Tagen: Dein Hof versorgt das Tal trotz der Dürre. Mit 30 weiteren Stück bis Tag 26 feiert das Dorf groß.","Ausblick mit Dank · "+dank.FeastLine(28));  // ↳ Die Not ist abgewendet.
        // Nach vier Wochen räumt der Morgen die Form ab wie vergangene Termine.
        Until(gross,14+Valley.EventMemory);Check(gross.FeastOf(14)!=null,"Form bleibt vier Wochen");Night(gross);  // ↳ Am letzten Tag der Rückschau noch da.
        Check(gross.FeastOf(14)==null&&(gross.S.Events?.Feasts?.All(f=>f.Day>14)??true),"Form nach vier Wochen abgeräumt");  // ↳ Spätere Feste können eine eigene Form haben.
        Reload(gross);  // ↳ Weiter bytegenau.
        return (big.Spec.Guests,quiet.Spec.Guests);  // ↳ Zahlen für die Ergebniszeile.
    }  // ↳ Ende von Forms
    // Verkauft eine Ware aus dem Lager am Dorfmarkt in Portionen, wie die Haushalte sie bezahlen können, und spielt den Gang
    // zu Ende. Liefert die verkauften Stück.
    static int Sell(Valley v,string k){  // ↳ Wie der Verkauf in der Imkereiprobe.
        int sold=0;  // ↳ Verkaufte Stück.
        for(int n=6;n>0;n--)  // ↳ Von der größten Portion abwärts.
            if(v.Offer(v.Market.Id,k,1,n) is {} t){Yes(v.Ship(t));sold=n;break;}  // ↳ Erstes bezahlbares Angebot mit Weg.
        for(int i=0;v.Busy||v.Player.Next!=null||v.Helper.Next!=null;i++){Check(i<3000,"Gang zum Dorfmarkt hängt");v.Advance(.5/Valley.ClockRate);}  // ↳ Höchstens 1 500 Spielminuten in halben Minuten.
        return sold;  // ↳ Null ohne Käufer.
    }  // ↳ Ende von Sell

    // Spielt bis zur Spielminute minute und zählt die Haushalte, deren Aufenthalt den Grund reason nennt.
    static int Gathered(Valley v,int minute,string reason){  // ↳ Nur am selben Tag.
        Check(v.F.Minutes<=minute,$"Uhrzeit {v.F.Minutes} liegt nach {minute}");  // ↳ Die Probe spielt vorwärts.
        v.Advance((minute-v.F.Minutes)/Valley.ClockRate);  // ↳ Zeitsprung in Spielminuten.
        var here=v.Buyers.Where(a=>v.Whereabouts(a)==reason).ToArray();  // ↳ Haushalte am Ziel.
        Check(reason.EndsWith(" im Gasthof",StringComparison.Ordinal)||here.Select(a=>a.At).Distinct().Count()==here.Length,  // ↳ Draußen steht jeder Haushalt auf einer eigenen Zelle.
            $"eigener Platz je Haushalt · {reason} · "+string.Join(" | ",here.Select(a=>$"{a.Id} {a.At}")));  // ↳ Nennt Haushalt und Zelle.
        return here.Length;  // ↳ Zahl der Haushalte am Ziel.
    }  // ↳ Ende von Gathered

    // Aufbau im Bild (BP-088.01, Festtafel BP-088.07): Der Kern wählt Girlanden, Mittelstück, Festtafel, Marktstände und Planwagen. Sie stehen auf freiem
    // Rasen oder im Beet des Dorfs, nie auf Wegen, vor Türen oder dort, wo Haushalte am Termin stehen, halten Abstand zu
    // Kronen, Laternen, Wänden und Girlanden, sind auf gleichen Höfen gleich und ändern den Spielstand nicht.
    static int Stage()  // ↳ Liefert die Zahl der aufgebauten Teile.
    {  // ↳ Beginn von Stage
        var plain=Valley.Create(263);  // ↳ Probenhof ohne Dorfleben.
        var loose=new ValleyEventDate(Valley.EventSpec("markttag")!,5,"leitung",[]);  // ↳ Markttag ohne Kalender.
        Check(plain.EventStage(loose).Count==0&&plain.EventGarlands(loose).Count==0,"Probenhof ohne Aufbau");  // ↳ Alte Höfe bleiben ungeschmückt.
        int pieces=0;  // ↳ Aufgebaute Teile aller Höfe.
        foreach(uint seed in new uint[]{7,263,9331}){  // ↳ Drei Dorfpläne.
            Valley Farm(){var w=Valley.NewFarm(seed,"Probe",false);Yes(w.LeadEvents(true));Yes(w.ScheduleEvent("markttag",3));Yes(w.ScheduleEvent("haendler",5));return w;}  // ↳ Hof mit Markttag und Händler.
            var v=Farm();v.BeginObserving();  // ↳ Hof der Probe.
            var bytes=ValleyStore.Encode(v);  // ↳ Spielstand vor dem Aufbau.
            var fest=v.NextFestival(1)!;var market=v.EventOn(3)!;var cart=v.EventOn(5)!;  // ↳ Frühlingsfest, Markttag und Händler.
            var sites=new Dictionary<Cell,Site>();  // ↳ Erster Bau je Zelle wie im Kern.
            foreach(var s in v.S.Sites)foreach(var c in s.Cells())sites.TryAdd(c,s);  // ↳ Belegte Zellen.
            static bool Tree(Site s)=>s.Kind is "wood" or "apple";static bool Lamp(Site s)=>s.Kind is "lantern" or "lamp";  // ↳ Kronen und Masten.
            static bool House(Site s)=>s.Solid&&(s.W>1||s.D>1)&&!Tree(s);  // ↳ Gebäude mit Wänden.
            var doors=v.S.Sites.Where(s=>s.Solid&&(s.W>1||s.D>1)).SelectMany(s=>new[]{s.Door,s.Door.Offset(1,0),s.Door.Offset(-1,0),s.Door.Offset(0,1),s.Door.Offset(0,-1)}).ToHashSet();  // ↳ Türen mit Zugang.
            double Near(double x,double z,Func<Site,bool> kind)=>v.S.Sites.Where(kind).SelectMany(s=>s.Cells()).Select(c=>Math.Sqrt(Math.Pow(x-c.X-.5,2)+Math.Pow(z-c.Z-.5,2))).DefaultIfEmpty(double.MaxValue).Min();  // ↳ Abstand zur nächsten Zelle.
            bool Lawn(Cell c)=>c.Inside&&!sites.ContainsKey(c)&&v.Map.Free(c)&&!doors.Contains(c);  // ↳ Freier Rasen ohne Tür.
            static Cell At(double x,double z)=>new((int)Math.Floor(x),(int)Math.Floor(z));  // ↳ Zelle unter einem Punkt.
            // Girlanden nur am Dorfplatz, zwischen Dorflaternen mit höchstens 14 Metern Spannweite.
            var garlands=v.EventGarlands(fest);  // ↳ Laternenpaare am Platz.
            Check(garlands.Count>=1&&garlands.All(g=>g.From.Owner==1&&g.To.Owner==1&&g.From.Kind=="lantern"&&g.To.Kind=="lantern"&&Math.Sqrt(Math.Pow(g.From.X-g.To.X,2)+Math.Pow(g.From.Z-g.To.Z,2))<=14)&&  // ↳ Prüft „Girlanden“
                v.EventGarlands(market).Select(g=>(g.From.Id,g.To.Id)).SequenceEqual(garlands.Select(g=>(g.From.Id,g.To.Id)))&&v.EventGarlands(cart).Count==0,$"Girlanden · {seed} · {garlands.Count}");  // ↳ Dorfplatz ja, Gasthof nein.
            // Mittelstück im Beet des Dorfs oder auf Rasen, fern von Kronen, Laternen, Wänden und Girlanden.
            var mast=v.EventStage(fest);  // ↳ Mittelstück des Fests.
            Check(mast.Count==1&&mast[0].Kind=="mast",$"Mittelstück · {seed} · {mast.Count}");  // ↳ Genau eins.
            var m=mast[0];var mc=At(m.X,m.Z);  // ↳ Mitte und Zelle.
            Check((Lawn(mc)||sites.GetValueOrDefault(mc) is {Kind:"border",Owner:1}&&!doors.Contains(mc))&&Near(m.X,m.Z,Tree)>=Valley.StageTree&&Near(m.X,m.Z,Lamp)>=Valley.StageLantern&&  // ↳ Prüft „Mittelstück“
                Near(m.X,m.Z,House)>=Valley.StageHouse&&garlands.All(g=>Line(m.X,m.Z,g.From,g.To)>=Valley.StageGarland),$"Platz des Mittelstücks · {seed} · {m}");  // ↳ Nennt den Platz.
            // BP-088.07 · Ein großes Fest deckt die Festtafel auf sechs freien Rasenzellen neben dem Mittelstück, das in jeder
            // Form am selben Platz steht. Das stille Fest hängt keine Girlanden auf.
            var feast=fest with{Spec=Valley.FeastShape(fest.Spec,"gross")};var quiet=fest with{Spec=Valley.FeastShape(fest.Spec,"still")};  // ↳ Dasselbe Fest groß und still.
            var laid=v.EventStage(feast);  // ↳ Mittelstück und Festtafel.
            Check(laid.Count==2&&laid[0]==m&&laid[1].Kind=="tafel"&&v.EventStage(quiet).SequenceEqual(mast)&&v.EventGarlands(quiet).Count==0&&  // ↳ Prüft „groß und still“
                v.EventGarlands(feast).Count==garlands.Count,$"Aufbau groß und still · {seed} · {string.Join(" | ",laid)}");  // ↳ Nennt den Aufbau.
            var t=laid[1];bool along=t.Degrees%180==0;  // ↳ Tafel längs zu X oder zu Z.
            var under=(from i in Enumerable.Range(0,3) from j in Enumerable.Range(0,2) select along?At(t.X-1+i,t.Z-.5+j):At(t.X-.5+j,t.Z-1+i)).ToArray();  // ↳ Drei Zellen längs, zwei in die Tiefe.
            Check(under.Distinct().Count()==6&&under.All(Lawn)&&!under.Contains(mc)&&Near(t.X,t.Z,Tree)>=Valley.TableTree&&Near(t.X,t.Z,Lamp)>=Valley.TableLantern&&  // ↳ Prüft „Festtafel“
                Math.Sqrt(Math.Pow(t.X-m.X,2)+Math.Pow(t.Z-m.Z,2))>=Valley.TableMast,$"Platz der Festtafel · {seed} · {t}");  // ↳ Nennt den Platz.
            // Drei Marktstände auf Rasen, jeder mit einem Weg vor der Theke.
            var stands=v.EventStage(market);  // ↳ Marktstände.
            Check(stands.Count==3&&stands.All(p=>p.Kind=="stand")&&stands.Select(p=>At(p.X,p.Z)).Distinct().Count()==3,$"drei Stände · {seed} · {stands.Count}");  // ↳ Drei eigene Zellen.
            foreach(var p in stands){  // ↳ Jeder Stand.
                var c=At(p.X,p.Z);var (dx,dz)=p.Degrees switch{0=>(0,1),90=>(-1,0),180=>(0,-1),_=>(1,0)};  // ↳ Zelle und Blickrichtung.
                Check(Lawn(c)&&sites.GetValueOrDefault(c.Offset(dx,dz)) is {Kind:"path"}&&Near(p.X,p.Z,Tree)>=Valley.StallTree&&Near(p.X,p.Z,Lamp)>=Valley.StallTree&&  // ↳ Prüft „Stand“
                    garlands.All(g=>Line(p.X,p.Z,g.From,g.To)>=Valley.StallGarland),$"Platz eines Stands · {seed} · {p}");  // ↳ Nennt den Stand.
            }  // ↳ Ende von Schleife über stands
            // Planwagen auf drei Rasenzellen: zwei für den Wagen, dahinter die Deichsel beim lokalen −X.
            var wagon=v.EventStage(cart);  // ↳ Planwagen am Gasthof.
            Check(wagon.Count==1&&wagon[0].Kind=="wagen",$"Planwagen · {seed} · {wagon.Count}");  // ↳ Genau einer.
            var w0=wagon[0];var (ux,uz)=w0.Degrees switch{0=>(1,0),90=>(0,1),180=>(-1,0),_=>(0,-1)};  // ↳ Lokales +X des Wagens.
            var cells=new[]{At(w0.X+ux*.5,w0.Z+uz*.5),At(w0.X-ux*.5,w0.Z-uz*.5),At(w0.X-ux*1.5,w0.Z-uz*1.5)};  // ↳ Wagenzellen und Deichsel.
            Check(cells.All(Lawn)&&cells.Distinct().Count()==3&&Near(w0.X,w0.Z,Tree)>=2&&Near(w0.X,w0.Z,Lamp)>=1.5,$"Platz des Wagens · {seed} · {w0}");  // ↳ Nennt den Wagen.
            // Gleiche Höfe zeigen denselben Aufbau, und der Aufbau ändert den Spielstand nicht.
            var twin=Farm();  // ↳ Gleiche Weltzahl und Termine.
            Check(twin.EventStage(fest).SequenceEqual(mast)&&twin.EventStage(feast).SequenceEqual(laid)&&twin.EventStage(market).SequenceEqual(stands)&&twin.EventStage(cart).SequenceEqual(wagon)&&  // ↳ Prüft „gleicher Aufbau“
                ValleyStore.Encode(v).AsSpan().SequenceEqual(bytes),$"gleicher Aufbau ohne Wirkung · {seed}");  // ↳ Kein Zufall, kein Spielstand.
            // Am Termin stehen die Haushalte neben dem Aufbau, jeder auf einer eigenen Zelle. Sagt der Wetterbericht für den
            // Markttag Regen an, verlegt das Dorf ihn (BP-088.04), dann folgt die Probe ihm an seinen neuen Tag.
            Until(v,2);int marketDay=v.EventsAhead(2,20).First(e=>e.Key=="markttag").Start;  // ↳ Am Vorabend steht der Tag fest.
            var taken=stands.Select(p=>At(p.X,p.Z)).Append(mc).ToHashSet();  // ↳ Zellen der Stände und des Mittelstücks.
            void Square(){v.F.Weather="sun";int square=Gathered(v,630,"Markttag auf dem Dorfplatz");  // ↳ Vormittags auf dem Platz, trocken wie an den meisten Tagen.
                Check(square>=3&&v.Buyers.Where(v.AtEvent).All(a=>!taken.Contains(a.At)),$"Haushalte neben den Ständen · {seed} · {square} · "+string.Join(" | ",v.Buyers.Select(v.Whereabouts)));}  // ↳ Niemand steht im Stand.
            void Inn(){v.F.Weather="sun";int inn=Gathered(v,720,"Wanderhändler am Gasthof");  // ↳ Mittags am Wagen, ebenfalls trocken.
                Check(inn>=3&&v.Buyers.Where(v.AtEvent).All(a=>!cells.Contains(a.At)),$"Haushalte am Wagen · {seed} · {inn}");}  // ↳ Niemand steht im Wagen.
            if(marketDay<5){Until(v,marketDay);Square();Until(v,5);Inn();}else{Until(v,5);Inn();Until(v,marketDay);Square();}  // ↳ In der Reihenfolge der Tage.
            pieces+=garlands.Count+mast.Count+stands.Count+wagon.Count+laid.Count-mast.Count;  // ↳ Zählt Girlanden, Mittelstück, Stände, Wagen und Festtafel.
        }  // ↳ Ende von Schleife über Dorfpläne
        return pieces;  // ↳ Für die Ergebniszeile.
    }  // ↳ Ende von Stage
    // Regen am Vorabend (BP-088.04): Ein Markttag weicht einmal auf den ersten Tag aus, den auch die Planung erlaubt, und
    // behält seine Waren. Hofpost, Talbote und Nachfrage folgen dem neuen Tag, der Wanderhändler am Gasthof bleibt, ein
    // zweiter Regen verlegt nicht noch einmal, Laden bleibt bytegenau, und verfälschte Verschiebungen weist das Speichern ab.
    static int Shelter()  // ↳ Liefert, um wie viele Tage der Markttag auswich.
    {  // ↳ Beginn von Shelter
        var v=Valley.NewFarm(7,"Probe",false);v.BeginObserving();Yes(v.LeadEvents(true));  // ↳ Weltzahl 7 sagt für Tag 3 Regen an; ohne Dorfrat plant nur die Probe.
        Yes(v.ScheduleEvent("markttag",3));Yes(v.ScheduleEvent("haendler",5));  // ↳ Markttag vor dem zweitägigen Händler.
        var wares=v.EventOn(3)!.Wares;  // ↳ Angekündigte Waren.
        Night(v);  // ↳ Tag 2, Vorabend des Markttags.
        bool forecast=v.EventOn(3)==null;  // ↳ Hat der Wetterbericht den Markttag beim Tageswechsel schon verlegt?
        if(!forecast){v.F.Forecast="rain";v.ShelterEvents();}  // ↳ Sonst Regen für die Probe ansagen.
        // Tag 4 grenzt an den Händler, 5 und 6 sind belegt, 7 grenzt an den zweiten Händlertag, also Tag 8.
        Check(v.EventOn(3)==null&&v.EventOn(8) is {Key:"markttag",From:3,Moved:true} moved&&moved.Wares.SequenceEqual(wares)&&  // ↳ Prüft „verlegt“
            v.EventMarket(3).Count==0&&v.EventMarket(8).Select(p=>p.Ware).SequenceEqual(wares),"Markttag verlegt · "+string.Join(" | ",v.EventsAhead(1,20).Select(e=>$"{e.Key} {e.Start} {e.From}")));  // ↳ Nennt den Kalender.
        string text=v.EventNotice()??"";var note=Notes(v,"Dorfleben · Markttag verlegt");  // ↳ Meldung des Tages und Hofpost am Vorabend.
        Check(text.StartsWith("Dorfleben · Markttag verlegt: Für morgen ist Regen angesagt. Neuer Termin in 6 Tagen auf dem Dorfplatz von 8 bis 13 Uhr.",StringComparison.Ordinal)&&  // ↳ Was, warum und wann neu.
            (!forecast||note.Length==1&&note[0].Text==text),$"Hofpost zur Verschiebung · {forecast} · {text}");  // ↳ Beim echten Tageswechsel steht sie in der Hofpost.
        var copy=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Gespeichert und geladen.
        Check(ValleyStore.Encode(copy).AsSpan().SequenceEqual(ValleyStore.Encode(v))&&copy.EventOn(8)?.From==3,"Verschiebung im Spielstand");  // ↳ Bytegenau mit früherem Tag.
        PlannedEvent Shifted(Valley w)=>w.S.Events!.Planned.Find(p=>p.From>0)!;  // ↳ Verschobener Termin der Kopie.
        void Put(Valley w,PlannedEvent p){var b=w.S.Events!.Planned;b[b.FindIndex(x=>x.Key==p.Key)]=p;}  // ↳ Ersetzt den Termin derselben Art.
        Rejected(v,"Händler verschoben",w=>Put(w,w.S.Events!.Planned.Find(p=>p.Key=="haendler")! with{From=4}));  // ↳ Nur Termine im Freien weichen aus.
        Rejected(v,"verschoben auf denselben Tag",w=>Put(w,Shifted(w) with{From=8}));  // ↳ Der neue Tag liegt nach dem alten.
        Rejected(v,"Verschiebung in der Zukunft",w=>Put(w,Shifted(w) with{From=4}));  // ↳ Verlegt wird am Vorabend, nicht vorher.
        Until(v,4);v.F.Forecast="rain";v.ShelterEvents();  // ↳ Probe: Regen vor dem Händler.
        Check(v.EventOn(5) is {Key:"haendler",Moved:false},"Händler bleibt am Gasthof");  // ↳ Der Gasthof hat ein Dach.
        Until(v,7);v.F.Forecast="rain";v.ShelterEvents();  // ↳ Probe: Regen auch am neuen Vorabend.
        Check(v.EventOn(8) is {From:3}&&v.EventLine()=="Dorfleben · Morgen Markttag auf dem Dorfplatz, 8 bis 13 Uhr, verlegt","einmal verschoben · "+v.EventLine());  // ↳ Talbote nennt die Verschiebung.
        return 8-3;  // ↳ Tage zwischen altem und neuem Termin.
    }  // ↳ Ende von Shelter

    // Abstand eines Punkts zur Girlande zwischen zwei Laternen im Grundriss.
    static double Line(double x,double z,Site a,Site b){  // ↳ Nächster Punkt auf der Strecke.
        double dx=b.X-a.X,dz=b.Z-a.Z,t=Math.Clamp(((x-a.X)*dx+(z-a.Z)*dz)/(dx*dx+dz*dz),0,1);  // ↳ Lage auf der Strecke.
        return Math.Sqrt(Math.Pow(x-a.X-t*dx,2)+Math.Pow(z-a.Z-t*dz,2));  // ↳ Abstand.
    }  // ↳ Ende von Line

    // Gegenproben: Jede Manipulation am Kalender muss beim Speichern abgewiesen werden.
    static void Damage(Valley v)  // ↳ Arbeitet an Kopien des Hofs.
    {  // ↳ Beginn von Damage
        Check(v.S.Events is {Planned.Count:>=2},"Kalender für Gegenproben");  // ↳ Mindestens zwei Termine.
        PlannedEvent First(Valley w)=>w.S.Events!.Planned[0];  // ↳ Erster Termin der Kopie.
        void Swap(Valley w,PlannedEvent p)=>w.S.Events!.Planned[0]=p;  // ↳ Ersetzt den ersten Termin.
        Rejected(v,"unbekannte Art",w=>Swap(w,First(w) with{Key="zirkus"}));  // ↳ Nur Arten aus dem Katalog.
        Rejected(v,"Fest als Termin",w=>Swap(w,First(w) with{Key="fruehlingsfest"}));  // ↳ Feste stehen fest im Kalender.
        Rejected(v,"fremde Herkunft",w=>Swap(w,First(w) with{By="spieler"}));  // ↳ Nur Dorfrat und Spielleitung.
        Rejected(v,"zu kurzer Vorlauf",w=>Swap(w,First(w) with{Start=First(w).Booked+1}));  // ↳ Frühestens übermorgen.
        Rejected(v,"Planung in der Zukunft",w=>Swap(w,First(w) with{Booked=w.F.Day+1}));  // ↳ Kein Planungstag nach heute.
        Rejected(v,"doppelter Termin",w=>w.S.Events!.Planned.Insert(0,First(w)));  // ↳ Höchstens ein Termin je Tag.
        Rejected(v,"zu voller Kalender",w=>{for(int i=0;i<Valley.MostEvents;i++)w.S.Events!.Planned.Add(w.S.Events.Planned[^1] with{Start=w.S.Events.Planned[^1].Start+3});});  // ↳ Höchstens MostEvents Termine.
        Rejected(v,"ungeordnet",w=>w.S.Events!.Planned.Reverse());  // ↳ Nach erstem Tag geordnet.
        var plain=Valley.Create(263);  // ↳ Probenhof ohne Dorfleben.
        Rejected(plain,"Kalender ohne Dorfleben",w=>w.S.Events=new(){Led=true});  // ↳ Nur Höfe mit dem neuen Dorfplatz.
    }  // ↳ Ende von Damage
}  // ↳ Ende von VillageEventTests
