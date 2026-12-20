using Bloom;  // ↳ Nutzt Ergebnisse und den Katalog des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

// BP-088.01 · Dorfkalender mit Jahreszeitenfesten, BP-088.02 · Ereignisse für die Spielleitung. Die Probe prüft den
// Katalog ohne Hof, einen Probenhof ohne Dorfleben (Valley.Create) und einen neuen Hof (Valley.NewFarm) über eine ganze
// Jahreszeit: Planung durch eine Spielleitung mit allen Ablehnungsgründen, Hofpost am Vortag und am Tag, Talbote,
// Gästetag und Lohnzettel, Wege der Haushalte zum Fest, Nachfrage für die Börse, das Frühlingsfest am Schautag, den
// Dorfrat ohne Spielleitung, Speichern und Laden sowie abgewiesene Manipulationen im Spielstand.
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
        Console.WriteLine($"OK DORFLEBEN · vier Jahreszeitenfeste am Schautag, Markttag und Wanderhändler mit Gästetag {market} %, Frühlingsfest {guests} %, " +  // ↳ Ergebniszeile für den Prüfstand.
            $"Hofpost am Vortag und am Tag, Talbote, Wege zum Fest, Nachfrage für die Börse, Dorfrat plant {planned} Termine in 4 Wochen, " +  // ↳ Nennt die Planung ohne Spielleitung.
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
        // Vortag: Hofpost und Talbote kündigen den Markttag an.
        Until(v,4);  // ↳ Morgen von Tag 4.
        var eve=Notes(v,"Dorfleben · Morgen ist Markttag auf dem Dorfplatz von 8 bis 13 Uhr. Gefragt sind ");  // ↳ Was, wo und wann zuerst, dann die Waren.
        Check(eve.Length==1&&eve[0] is {Day:4,Kind:BulletinKind.Market,Path:"events",Read:false}&&  // ↳ Prüft „Vortag“
            eve[0].Text.EndsWith(". Nachbarhöfe bauen ihre Marktstände auf. Gäste von auswärts bringen den Haushalten mehr Lohn.")&&  // ↳ Anlass und Gäste am Ende.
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
        Check(show.Text.EndsWith(" Dazu ist Frühlingsfest auf dem Dorfplatz ab 14 Uhr: Maibaum mit Bändern und Kränzen.")&&Notes(v,"Dorfleben · ").All(n=>n.Day!=13)&&  // ↳ Prüft „Fest am Vortag“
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

    // Spielt bis zur Spielminute minute und zählt die Haushalte, deren Aufenthalt den Grund reason nennt.
    static int Gathered(Valley v,int minute,string reason){  // ↳ Nur am selben Tag.
        Check(v.F.Minutes<=minute,$"Uhrzeit {v.F.Minutes} liegt nach {minute}");  // ↳ Die Probe spielt vorwärts.
        v.Advance((minute-v.F.Minutes)/Valley.ClockRate);  // ↳ Zeitsprung in Spielminuten.
        return v.Buyers.Count(a=>v.Whereabouts(a)==reason);  // ↳ Haushalte am Ziel.
    }  // ↳ Ende von Gathered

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
