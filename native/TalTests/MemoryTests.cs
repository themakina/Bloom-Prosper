using System.Text.Json;  // ↳ Misst den Spielstandteil der Erinnerungen und der Hofchronik in Bytes.
using Bloom;  // ↳ Datenformat, Ergebnisse und Speicherformat des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

// BP-083.05 · Gedächtnis der Menschen im Tal. Die Probe prüft Tabelle und Verfall, Höfe ohne Dorfleben, Gegenproben
// beim Laden, Obergrenzen je Person und Tag, die Wirkung erst ab dem Morgen danach und nach dem Laden, einen frischen
// gegen einen alten Vorfall bei sonst gleichem Hof, die echten Anlässe am Hofstand, im Vorrat, bei Absagen,
// Lieferverträgen und Angestellten, dieselbe belegte Lieferbeschwerde in relations.talk und market.counter bis zur
// nächsten Übergabe, getrenntes Löschen ohne Rückkehr in den Modellkontext und zehn Spieljahre Speicherbedarf je Person.
public static class MemoryTests  // ↳ Bündelt die Proben des Gedächtnisses.
{  // ↳ Beginn von MemoryTests
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Gedächtnis · "+detail);}  // ↳ Bricht mit der Kennung dieser Probe ab.
    static void Yes(Result r,string what)=>Check(r.Ok,what+" · "+r.Message);  // ↳ Verlangt eine gelungene Handlung.
    static Valley Reload(Valley v)=>FarmFixtures.CheckedReload(v,Check);  // ↳ Vergleicht die Speicherbytes nach dem Laden.
    static Valley Night(Valley v){Yes(v.Finish(),"Nacht");v.FlushNotes();return Reload(v);}  // ↳ Tagesabschluss mit Laden.
    static void Until(Valley v,Func<bool> done,string what){for(int i=0;i<40000&&!done();i++)v.Advance(.05/Valley.ClockRate);Check(done(),what);}  // ↳ Wege in Spielminuten, höchstens rund 33 Spielstunden.
    static Valley Wait(Valley v){Until(v,()=>!v.Busy&&v.Player.Next==null,"Arbeit abgeschlossen · "+v.Message);return Reload(v);}  // ↳ Erst den ruhenden Hof weiter prüfen.
    static int Stand(Valley v){v.F.Money+=200;Yes(v.Build("stand",new(-4,4)),"Hofstand");return v.S.Sites.Single(s=>s.Kind=="stand"&&s.Owner==0).Id;}  // ↳ Eigener Hofstand an derselben Stelle wie in der Kettenprobe.
    static Valley Plain(Valley v){var x=ValleyStore.Decode(ValleyStore.Encode(v));x.S.Memory=null;return x;}  // ↳ Derselbe Hof ohne Erinnerungen, nur als Vergleich, nie gespeichert.
    static string[] Kinds(Valley v,int id)=>[..v.Recollections(id).Select(x=>x.Kind+"/"+x.Ware)];  // ↳ Art und Ware jeder Erinnerung eines Haushalts.
    static bool Refused(Valley v){try{ValleyStore.Decode(ValleyStore.Encode(v));return false;}catch(InvalidDataException){return true;}}  // ↳ Ein ungültiges Gedächtnis darf weder speichern noch laden.
    static string Name(string k)=>Valley.Content.Goods[k].Name;  // ↳ Name der Ware im Spiel.

    public static void Run()  // ↳ Führt alle Proben aus und meldet das Ergebnis.
    {  // ↳ Beginn von Run
        Catalog();  // ↳ Tabelle, Verfall und Worte.
        OldFarms();  // ↳ Höfe ohne Dorfleben und Gegenproben.
        string limits=Limits();  // ↳ Obergrenzen, Wirkung ab morgen, Preisweg.
        string decay=Decay();  // ↳ Frischer gegen alten Vorfall.
        string sales=Sales();  // ↳ Hofstand, Absage, Verderb, Beschwerde in Gespräch und Gebot.
        string firms=Firms();  // ↳ Lieferverträge und Sperre.
        string crew=Crew();  // ↳ Angestellte und Überstunden.
        string projects=Projects();  // ↳ Gaben und Einweihung eines Dorfprojekts.
        string size=TenYears();  // ↳ Speicherbedarf über zehn Spieljahre.
        Console.WriteLine($"OK GEDÄCHTNIS · 28 Arten in vier Kreisen, Höfe ohne Dorfleben unverändert, 11 Gegenproben beim Laden · {limits} · {decay} · {sales} · {firms} · {crew} · {projects} · {size}");  // ↳ Ergebnis in einer Zeile.
    }  // ↳ Ende von Run

    // Für den Preisschutz: ein neuer Hof mit Dorfleben, Hofstand, Ware und wirksamen Erinnerungen in allen drei Kreisen.
    internal static Valley Remembered()  // ↳ Gemeinsamer Ausgangshof für Vorschau und Laden.
    {  // ↳ Beginn von Remembered
        var v=Valley.NewFarm(263);v.F.Money=3000;Stand(v);  // ↳ Neuer Hof mit Geld und eigenem Hofstand.
        FarmFixtures.Stock(v,"tomato",4);FarmFixtures.Stock(v,"egg",4);Yes(v.Engage("tomke",Contract.Vollzeit),"Einstellung");  // ↳ Ware und eine Angestellte.
        v.Memorize(Valley.HomeCircle,"4","verdorben","tomato");v.Memorize(Valley.HomeCircle,"4","verdorben","tomato");v.Memorize(Valley.HomeCircle,"2","premium","egg");  // ↳ Ärger beim Café, Freude in der Gastwirtschaft.
        foreach(string k in new[]{"pea","potato"}){v.Memorize(Valley.FirmCircle,"mill","ausfall",k);v.Memorize(Valley.FirmCircle,"mill","ausfall",k);}  // ↳ Die Mühle sperrt neue Verträge.
        v.Memorize(Valley.CrewCircle,"tomke","ueberstunde");v.Memorize(Valley.CrewCircle,"tomke","ueberstunde");  // ↳ Überstunden als Last.
        return Night(v);  // ↳ Ab dem nächsten Morgen wirksam.
    }  // ↳ Ende von Remembered
    // Vorschauen mit Erinnerungen: Gebote, Aufschlüsselungen, Erklärung, Erinnerungen, gesperrter Vertrag, Überstunde und Aussprache.
    internal static (string Name,Func<Valley,object?> Ask)[] Views(Valley v)  // ↳ Wiederholbare Abfragen ohne Buchung.
    {  // ↳ Beginn von Views
        int stand=v.S.Sites.Single(s=>s.Kind=="stand"&&s.Owner==0).Id;string mill=Valley.Content.Buyers["mill"].Wants.First(Valley.Produce);  // ↳ Hofstand und eine Ware der Mühle.
        return [("Gebote",x=>x.Bids(stand,"tomato",1,1,0)),("Gebotsaufschlüsselung",x=>x.StandBidParts(stand,"tomato",1,1,4)),("Haustür",x=>x.DoorPriceParts(4,"tomato")),  // ↳ Preise mit Erinnerung.
            ("Haushaltsbuch",x=>x.ExplainDoor(4)),("Erinnerungen",x=>new{Home=x.Recollections(4),Firm=x.FirmRecollections("mill"),Crew=x.CrewRecollections("tomke"),  // ↳ Listen der drei Kreise.
                Effects=new[]{x.MemoryEffect(4),x.FirmEffect("mill"),x.CrewEffect("tomke")}}),("Liefervertrag",x=>x.DealQuote(mill,new(1,7){Start=1},quantity:1,buyer:"mill").Block),  // ↳ Wirkung und Sperre.
            ("Überstunde",x=>x.OvertimeBlock(x.Employee("tomke")!)),("Aussprache",x=>x.Brain.Prepare(new(Reconciliation.Key,4)) is {} t?new{t.Available,t.State.Block,t.State.Native,t.State.Options}:null)];  // ↳ Personal und Gespräch.
    }  // ↳ Ende von Views
    // Entscheidungen mit Erinnerungen, die nach dem Laden gleich ausgehen müssen.
    internal static (string Name,Func<Valley,Result> Act)[] Decisions(Valley v)  // ↳ Gleiche Wahl auf zwei Kopien.
    {  // ↳ Beginn von Decisions
        int stand=v.S.Sites.Single(s=>s.Kind=="stand"&&s.Owner==0).Id;string mill=Valley.Content.Buyers["mill"].Wants.First(Valley.Produce);  // ↳ Hofstand und eine Ware der Mühle.
        return [("Hofstand",x=>x.Offer(stand,"tomato",1,1) is {} t?x.Ship(t):Result.No("Kein Angebot.")),  // ↳ Verkauf an den Haushalt mit dem höchsten Gebot.
            ("Kundengebot",x=>x.Brain.Prepare(new(NeighbourBid.Key,2,stand,"egg",1,1,0m)) is {Available:true} t?x.Brain.Commit(t,t.Selected):Result.No("Kein Gespräch.")),  // ↳ Gespräch mit Erinnerung im Gebot.
            ("Liefervertrag",x=>x.SignDeal(x.DealQuote(mill,new(1,7){Start=1},quantity:1,buyer:"mill"),true)),("Überstunde",x=>x.Overtime("tomke")),  // ↳ Gesperrter Vertrag und abgelehnte Überstunde.
            ("Prämie",x=>x.PayBonus("tomke")),("Vergessen",x=>x.ForgetPeople(Valley.HomeCircle,"4"))];  // ↳ Neue Erinnerung und Löschung.
    }  // ↳ Ende von Decisions

    // Tabelle: achtundzwanzig Arten, jeder Satz passt mit dem längsten Warennamen in eine Gesprächszeile. Verfall in ganzen
    // Tausendstel Punkten, je Halbwertszeit die Hälfte, dazwischen gleichmäßig, nie zurück über null.
    static void Catalog()  // ↳ Stammdaten ohne Spielhandlung.
    {  // ↳ Beginn von Catalog
        var kinds=MemoryCatalog.Kinds;  // ↳ Alle Arten nach Schlüssel.
        Check(kinds.Count==28&&kinds.Values.Count(k=>k.Circle==Valley.HomeCircle)==8&&kinds.Values.Count(k=>k.Circle==Valley.FirmCircle)==5&&  // ↳ Acht Haushalts-, fünf Betriebs-, sieben Personal- und acht Ortsarten.
            kinds.Values.Count(k=>k.Circle==Valley.CrewCircle)==7&&kinds.Values.Count(k=>k.Circle==Valley.TownCircle)==8,"Achtundzwanzig Arten in vier Kreisen");  // ↳ Vier getrennte Kreise, die Nachbarorte seit BP-012.06.
        int longest=Valley.Content.Goods.Values.Max(g=>g.Name.Length);  // ↳ Längster Warenname im Katalog.
        Check(kinds.Values.All(k=>k.Saying.Replace("{ware}","",StringComparison.Ordinal).Length+(k.Ware?longest:0)<=Valley.FriendLineLength),"Sätze passen in eine Gesprächszeile");  // ↳ Auch mit langem Namen.
        var premium=new Recollection(10,"premium",3);  // ↳ Drei Punkte, Halbwertszeit zwanzig Tage.
        Check(Valley.Strength(premium,10)==3000&&Valley.Strength(premium,20)==2250&&Valley.Strength(premium,30)==1500&&Valley.Strength(premium,50)==750&&  // ↳ Linear bis zur Hälfte, dann wieder halbiert.
            Valley.Strength(premium,9)==0,"Halbwertszeit der Premiumgüte");  // ↳ Vor dem Ereignis wirkt nichts.
        long last=long.MaxValue;  // ↳ Stärke des Vortags.
        for(int day=10;day<=10+20*41;day++){long s=Valley.Strength(premium,day);Check(s>=0&&s<=last,$"Verfall ohne Anstieg an Tag {day}");last=s;}  // ↳ Monoton fallend bis null.
        Check(last==0,"Nach vierzig Halbwertszeiten vergessen");  // ↳ Feste Grenze statt endloser Reste.
        var anger=new Recollection(5,"ausfall",-8);  // ↳ Acht Punkte Ärger, Halbwertszeit 28 Tage.
        Check(Valley.Strength(anger,5)==-8000&&Valley.Strength(anger,19)==-6000&&Valley.Strength(anger,33)==-4000,"Ärger verblasst wie Freude");  // ↳ Dieselbe Rechnung mit Vorzeichen.
        foreach(var (a,word) in new[]{(-50,"verärgert"),(-30,"verärgert"),(-29,"enttäuscht"),(-12,"enttäuscht"),(-11,"skeptisch"),(-4,"skeptisch"),(-3,"neutral"),  // ↳ Grenzen der Worte.
            (3,"neutral"),(4,"zufrieden"),(11,"zufrieden"),(12,"dankbar"),(29,"dankbar"),(30,"begeistert"),(50,"begeistert")})  // ↳ Auch die oberen Grenzen.
            Check(Valley.MoodWord(a)==word,$"Haltung {a} heißt {word}");  // ↳ Ein Wort je Bereich.
    }  // ↳ Ende von Catalog

    // Höfe ohne Dorfleben merken sich nichts und laden kein Gedächtnis. Auf einem neuen Hof weist das Laden fremde Personen,
    // falsche Arten, Tage in der Zukunft, zu schwere Gewichte, falsche Vorzeichen, fehlende oder überzählige Waren ab.
    static void OldFarms()  // ↳ Gegenproben ohne Spielhandlung.
    {  // ↳ Beginn von OldFarms
        var c=Valley.Create(263);  // ↳ Probenhof ohne Dorfleben.
        c.Memorize(Valley.HomeCircle,"4","verdorben","tomato");  // ↳ Versuch einer Erinnerung.
        Check(!c.MemoryOn&&c.S.Memory==null&&c.Attitude(4)==0&&c.MemoryPoints(4,"tomato")==0&&c.Recollections(4).Count==0&&c.MemoryRemark(4)=="","Höfe ohne Dorfleben erinnern nicht");  // ↳ Alles bleibt neutral.
        c.S.Memory=new(){People=[new(){Circle=Valley.HomeCircle,Who="4",Notes=[new(c.F.Day,"verdorben",-6){Ware="tomato"}]}]};  // ↳ Untergeschobenes Gedächtnis.
        Check(Refused(c),"Ein Gedächtnis auf einem Hof ohne Dorfleben lädt nicht");c.S.Memory=null;  // ↳ Der Abschnitt gehört nur zu Höfen mit Dorfleben.
        var v=Valley.NewFarm(263);int day=v.F.Day;  // ↳ Neuer Hof mit Dorfleben.
        (string Circle,string Who,Recollection Note,string What)[] bad=[  // ↳ Je ein Fehler.
            (Valley.HomeCircle,"6",new(day,"premium",3){Ware="tomato"},"fremder Haushalt"),  // ↳ Nur Haushalte 2 bis 5.
            (Valley.HomeCircle,"4",new(day,"lieferung",3){Ware="tomato"},"Art eines anderen Kreises"),  // ↳ Betriebsart beim Haushalt.
            (Valley.HomeCircle,"4",new(day+1,"premium",3){Ware="tomato"},"Tag in der Zukunft"),  // ↳ Nicht nach dem heutigen Tag.
            (Valley.HomeCircle,"4",new(day,"premium",7){Ware="tomato"},"mehr als das doppelte Gewicht"),  // ↳ Höchstens sechs Punkte.
            (Valley.HomeCircle,"4",new(day,"premium",-3){Ware="tomato"},"falsches Vorzeichen"),  // ↳ Freude bleibt Freude.
            (Valley.HomeCircle,"4",new(day,"premium",3),"fehlende Ware"),  // ↳ Premiumgüte gilt einer Ware.
            (Valley.HomeCircle,"4",new(day,"aussprache",3){Ware="tomato"},"Ware ohne Bezug"),  // ↳ Die Aussprache kennt keine Ware.
            (Valley.HomeCircle,"4",new(day,"premium",3){Ware="nichts"},"unbekannte Ware"),  // ↳ Nur Waren aus dem Katalog.
            (Valley.FirmCircle,"bank",new(day,"ausfall",-8){Ware="tomato"},"unbekannter Betrieb"),  // ↳ Nur Vertragspartner aus dem Katalog.
            (Valley.CrewCircle,"tomke",new(day,"praemie",4),"niemand angestellt")];  // ↳ Nur Beschäftigte.
        foreach(var (circle,who,note,what) in bad){v.S.Memory=new(){People=[new(){Circle=circle,Who=who,Notes=[note]}]};Check(Refused(v),"Gegenprobe "+what);}  // ↳ Jede Abweichung bricht das Laden ab.
        v.S.Memory=new(){People=[new(){Circle=Valley.HomeCircle,Who="4",Notes=[new(day,"premium",3){Ware="tomato"},new(day,"premium",3){Ware="tomato"}]}]};  // ↳ Doppelter Eintrag.
        Check(Refused(v),"Gegenprobe doppelte Erinnerung");v.S.Memory=null;  // ↳ Je Tag, Art und Ware ein Eintrag.
    }  // ↳ Ende von OldFarms

    // Neue Erinnerungen wirken erst ab dem Morgen danach, fassen sich am selben Tag bis zum doppelten Gewicht zusammen und
    // sind auf sechs neue je Person und Tag begrenzt. Danach dieselbe Wirkung auf Haustür, Gebot und Aufschlüsselung,
    // auch nach dem Laden.
    static string Limits()  // ↳ Grenzen und Preisweg.
    {  // ↳ Beginn von Limits
        var v=Valley.NewFarm(263);  // ↳ Neuer Hof mit Dorfleben.
        Check(v.MemoryOn&&v.S.Memory==null,"Neuer Hof ohne Erinnerungen");  // ↳ Der Abschnitt fehlt bis zur ersten Erinnerung.
        v.Memorize(Valley.HomeCircle,"4","verdorben","tomato");  // ↳ Beschwerde des Cafés.
        Check(v.Recollections(4) is [{Kind:"verdorben",Ware:"tomato",Weight:-6,Strength:-6,Active:false}]&&v.Attitude(4)==0&&v.MemoryPoints(4,"tomato")==0,"Neue Erinnerung wirkt erst ab morgen");  // ↳ Der Tag bleibt gleich.
        v.Memorize(Valley.HomeCircle,"4","verdorben","tomato");v.Memorize(Valley.HomeCircle,"4","verdorben","tomato");  // ↳ Derselbe Anlass noch zweimal.
        Check(v.Recollections(4) is [{Weight:-12}],"Derselbe Anlass am selben Tag höchstens doppelt");  // ↳ Zwölf statt achtzehn Punkte.
        v.Memorize(Valley.HomeCircle,"4","lieferung","tomato");v.Memorize(Valley.HomeCircle,"4","teuer");v.Memorize(Valley.HomeCircle,"6","teuer","tomato");  // ↳ Falscher Kreis, fehlende Ware, fremder Haushalt.
        v.Memorize(Valley.FirmCircle,"bank","ausfall","tomato");v.Memorize(Valley.CrewCircle,"tomke","praemie");v.Memorize(Valley.HomeCircle,"4","teuer","nichts");  // ↳ Unbekannter Betrieb, niemand angestellt, unbekannte Ware.
        Check(v.S.Memory!.People.Count==1&&v.Recollections(4).Count==1,"Nur passende Arten, Waren und Personen");  // ↳ Nichts davon wird gespeichert.
        foreach(string k in new[]{"apple","carrot","egg","onion","potato","radish","pea"})v.Memorize(Valley.HomeCircle,"3","premium",k);  // ↳ Sieben gute Anlässe an einem Tag.
        Check(v.Recollections(3).Count==Valley.MemoryDaily&&!v.Recollections(3).Any(x=>x.Ware=="pea"),"Höchstens sechs neue Erinnerungen am Tag");  // ↳ Der siebte fällt weg.
        v=Night(v);  // ↳ Ab jetzt wirken alle.
        string remark=$"Von „{Name("tomato")}“ ist mir gleich nach dem Kauf einiges verdorben.";  // ↳ Satz aus der Tabelle mit Warenname.
        Check(v.Attitude(4)==-12&&v.AttitudeName(4)=="enttäuscht"&&v.MemoryPoints(4,"tomato")==-6&&v.MemoryPoints(4,"apple")==-2&&v.MemoryRemark(4)==remark,  // ↳ −12 Punkte, je Ware bis −6 Prozentpunkte.
            $"Haltung des Cafés · {v.Attitude(4)} · {v.MemoryPoints(4,"tomato")} · {v.MemoryRemark(4)}");  // ↳ Werte im Fehlerfall.
        Check(v.Attitude(3)==18&&v.AttitudeName(3)=="dankbar"&&v.MemoryPoints(3,"apple")==4&&v.MemoryPoints(3,"pea")==3&&v.Attitude(2)==0&&v.Attitude(5)==0,"Sechs gute Erinnerungen der Mühle, andere Haushalte neutral");  // ↳ Getrenntes Wissen.
        int stand=Stand(v);FarmFixtures.Stock(v,"tomato",2);var plain=Plain(v);  // ↳ Gleicher Hof mit und ohne Erinnerungen.
        var bid=v.Bids(stand,"tomato",1,1,0).Single(b=>b.Person==4);var none=plain.Bids(stand,"tomato",1,1,0).Single(b=>b.Person==4);  // ↳ Gebote des Cafés für eine Tomate.
        Check(bid.Memory==-6&&none.Memory==0&&bid.BidPoints==none.BidPoints-6&&bid.Taste==none.Taste&&bid.Limit<none.Limit,$"Gebot mit Erinnerung · {bid.BidPoints}/{none.BidPoints}");  // ↳ Sechs Prozentpunkte weniger, Geschmack gleich.
        var parts=v.StandBidParts(stand,"tomato",1,1,4);  // ↳ Aufschlüsselung des Gebots.
        Check(parts.Any(p=>p.Label=="Erinnerung −6 %")&&parts.Sum(p=>p.Amount)==bid.Limit,"Aufschlüsselung am Hofstand · "+string.Join(" | ",parts.Select(p=>p.Label)));  // ↳ Eigene Zeile, Summe auf den Cent.
        var door=v.DoorPriceParts(4,"tomato");  // ↳ Aufschlüsselung an der Haustür.
        Check(door.Any(p=>p.Label=="Erinnerung −6 %")&&v.DoorPremium(4,"tomato")<=plain.DoorPremium(4,"tomato")&&v.DoorPremium(3,"apple")==plain.DoorPremium(3,"apple")+4,  // ↳ Weniger für Tomaten beim Café, mehr für Äpfel bei der Mühle.
            "Haustür · "+string.Join(" | ",door.Select(p=>p.Label)));  // ↳ Zeilen im Fehlerfall.
        Check(v.ExplainDoor(4).Contains("Erinnerungen (enttäuscht): Gebote −2 %",StringComparison.Ordinal),"Erklärung an der Haustür · "+v.ExplainDoor(4));  // ↳ Satz im Haushaltsbuch.
        var again=Reload(v);  // ↳ Gleicher Stand nach dem Laden.
        Check(again.Bids(stand,"tomato",1,1,0).Single(b=>b.Person==4)==bid&&again.DoorPremium(3,"apple")==v.DoorPremium(3,"apple"),"Gleiche Wirkung nach dem Laden");  // ↳ Gewicht und Verfall gelten unverändert.
        return $"Café nach doppelter Beschwerde {v.AttitudeName(4)} ({v.Attitude(4)}), Tomatengebot {Euro.Show(bid.Limit)} statt {Euro.Show(none.Limit)}, höchstens 6 neue Erinnerungen am Tag";  // ↳ Kurzbefund.
    }  // ↳ Ende von Limits

    // Zwei sonst gleiche Höfe: Die Gastwirtschaft erinnert sich an verdorbene Kürbisse von vor dreißig Tagen oder von gestern.
    static string Decay()  // ↳ Frischer gegen alten Vorfall.
    {  // ↳ Beginn von Decay
        var start=Valley.NewFarm(263);int stand=Stand(start);  // ↳ Gemeinsamer Ausgangshof.
        var old=Reload(start);var none=Reload(start);var twin=Reload(start);  // ↳ Drei gleiche Höfe.
        old.Memorize(Valley.HomeCircle,"2","verdorben","pumpkin");twin.Memorize(Valley.HomeCircle,"2","verdorben","pumpkin");  // ↳ Alter Vorfall am ersten Tag, zweimal gleich.
        for(int i=0;i<30;i++){old=Night(old);none=Night(none);twin=Night(twin);}  // ↳ Dreißig gleiche Nächte.
        Check(ValleyStore.Encode(old).SequenceEqual(ValleyStore.Encode(twin)),"Gleiche Eingaben ergeben denselben Spielstand");  // ↳ Kein Zufall außerhalb des Spielstands.
        var fresh=Reload(none);fresh.Memorize(Valley.HomeCircle,"2","verdorben","pumpkin");  // ↳ Frischer Vorfall dreißig Tage später.
        old=Night(old);none=Night(none);fresh=Night(fresh);  // ↳ Alle drei am selben Morgen.
        foreach(var x in new[]{old,none,fresh})FarmFixtures.Stock(x,"pumpkin",1);  // ↳ Ein frischer Kürbis auf jedem Hof.
        StandBid Bid(Valley x)=>x.Bids(stand,"pumpkin",1,1,0).Single(b=>b.Person==2);  // ↳ Gebot der Gastwirtschaft.
        var (f,o,n)=(Bid(fresh),Bid(old),Bid(none));  // ↳ Drei Entscheidungen.
        Check(f.Memory==-3&&o.Memory==-1&&n.Memory==0&&f.Limit<o.Limit&&o.Limit<n.Limit&&f with{Memory=0,BidPoints=n.BidPoints,Limit=n.Limit}==n,  // ↳ Nur die Erinnerung unterscheidet die Gebote.
            $"Frischer und alter Vorfall · {f.Memory}/{o.Memory}/{n.Memory} · {f.Limit}/{o.Limit}/{n.Limit}");  // ↳ Werte im Fehlerfall.
        Check(Bid(Reload(fresh))==f&&Bid(Reload(old))==o,"Frischer und alter Vorfall nach dem Laden gleich");  // ↳ Gewicht und Verfall nach dem Laden.
        return $"Kürbis frischer Vorfall {Euro.Show(f.Limit)}, alter {Euro.Show(o.Limit)}, ohne {Euro.Show(n.Limit)}";  // ↳ Kurzbefund.
    }  // ↳ Ende von Decay

    // Echte Anlässe am Hofstand: Premiumgüte zum fairen Preis, eine Absage nach der Zusage und fast abgelaufene Ware, die
    // im Vorrat verdirbt. Diese Lieferbeschwerde verfolgt die Probe durch relations.talk und market.counter bis zur nächsten
    // Übergabe, danach Aussprache und getrenntes Löschen ohne Rückkehr in den Modellkontext.
    static string Sales()  // ↳ Anlässe aus dem Handel.
    {  // ↳ Beginn von Sales
        var v=Valley.NewFarm(263);int stand=Stand(v);v.F.Money+=200;  // ↳ Hof mit eigenem Stand.
        FarmFixtures.Stock(v,"tomato",1,2);  // ↳ Eine Tomate in Premiumgüte.
        var fair=v.Bids(stand,"tomato",2,1,0).First(b=>b.Accepts);decimal worth=v.Game.Value("tomato",2,1);  // ↳ Erster Haushalt mit Bedarf und der Marktwert.
        var t=v.PersonalOffer(stand,"tomato",2,1,false,Math.Min(fair.Limit,worth),fair.Person)!;Yes(v.Ship(t),"Premiumtomate zum Marktwert");v=Wait(v);  // ↳ Verkauf höchstens zum Marktwert.
        Check(Kinds(v,fair.Person).Order().SequenceEqual(["guenstig/tomato","premium/tomato"]),"Premiumgüte und fairer Preis · "+string.Join(",",Kinds(v,fair.Person)));  // ↳ Zwei gute Erinnerungen.
        v.MemorizePrice(fair.Person,"carrot",10m,15m);v.MemorizePrice(fair.Person,"onion",10m,14.99m);  // ↳ Grenze für sehr hohe Preise.
        Check(Kinds(v,fair.Person).Contains("teuer/carrot")&&!Kinds(v,fair.Person).Any(k=>k.EndsWith("/onion",StringComparison.Ordinal)),"Anderthalbfacher Marktwert");  // ↳ Knapp darunter bleibt neutral.
        FarmFixtures.Stock(v,"tomato",1);  // ↳ Noch eine Tomate.
        var call=v.Offer(stand,"tomato",1,1)!;Yes(v.Ship(call),"Zweite Zusage");v.Advance(.2/Valley.ClockRate);v.Cancel();v=Wait(v);  // ↳ Der Haushalt ist gerufen, der Hof sagt ab.
        Check(Kinds(v,call.Buyer).Contains("abgesagt/tomato"),"Absage nach der Zusage");  // ↳ Der gerufene Haushalt merkt sich die Absage.
        // Fast abgelaufene Ware: die kürzeste Haltbarkeit unter den Beetkulturen, verkauft am letzten Frischetag.
        string k=Valley.Content.Goods.Keys.Where(x=>Valley.Produce(x)&&Valley.Content.Crop(x)&&x!="tomato").OrderBy(Valley.ShelfLife).ThenBy(x=>x,StringComparer.Ordinal).First();  // ↳ Schnell verderbliche Ware.
        FarmFixtures.Stock(v,k,3);int until=v.S.Lots.Last().Until;  // ↳ Drei Stück vom heutigen Tag.
        while(v.F.Day<until)v=Night(v);  // ↳ Bis zum letzten Frischetag.
        var stale=new[]{4,3,5}.SelectMany(id=>new[]{3,2}.Select(n=>v.Bids(stand,k,1,n,0).Single(b=>b.Person==id))).First(b=>b.Accepts);  // ↳ Haushalt mit kleinem Verbrauch und Bedarf.
        int who=stale.Person,count=v.Bids(stand,k,1,3,0).Single(b=>b.Person==who).Accepts?3:2;  // ↳ Menge, die er abnimmt.
        var ask=new Intention(NeighbourBid.Key,who,stand,k,1,count,0m);  // ↳ Gespräch am Hofstand über die alte Ware.
        var deal=v.Brain.Prepare(ask)!;Check(deal.Available,"Gespräch am Hofstand · "+deal.State.Block);Yes(v.Brain.Commit(deal,deal.Selected),"Zusage über alte Ware");v=Wait(v);  // ↳ Übergabe mit echter Zahlung.
        Check(v.Experience(who) is {Sales:1}&&!Kinds(v,who).Contains($"verdorben/{k}"),"Übergabe ohne Beschwerde am selben Tag");  // ↳ Die Ware verdirbt erst am Abend.
        int day=v.F.Day;v=Night(v);  // ↳ Am Abend verdirbt, was übrig ist.
        Check(v.Recollections(who).Any(x=>x is {Kind:"verdorben",Active:true}&&x.Ware==k&&x.Day==day)&&v.Attitude(who)<=Valley.MemoryUpset,$"Beschwerde über {Name(k)} · "+string.Join(",",Kinds(v,who)));  // ↳ Die belegte Lieferbeschwerde.
        // relations.talk: belastet, mit der eigenen Erinnerung im Kontext und ohne Daten anderer Haushalte.
        var talk=v.Brain.Prepare(new(Reconciliation.Key,who))!;  // ↳ Um Aussprache bitten.
        string facts=talk.State.Condition;  // ↳ Kontext für das lokale Modell.
        Check(talk.Available&&v.BondWith(who) is {Strained:true}&&facts.Contains($"erinnert sich: {Name(k)}   ·   gleich nach dem Kauf verdorben",StringComparison.Ordinal)&&  // ↳ Die Beschwerde steht im Kontext.
            facts.Contains("Haltung skeptisch",StringComparison.Ordinal)&&!facts.Contains("Tomate",StringComparison.Ordinal),"Aussprache mit Erinnerung · "+facts);  // ↳ Nur das Wissen dieses Haushalts.
        var same=Reload(v).Brain.Prepare(new(Reconciliation.Key,who))!.State;  // ↳ Dasselbe Gespräch nach dem Laden.
        Check(same.Fingerprint==talk.State.Fingerprint&&same.Native==talk.State.Native&&same.Condition==facts,"Gleicher Kontext und gleiche Kernwahl nach dem Laden");  // ↳ Zeitgewicht und Wahl bleiben reproduzierbar.
        // market.counter: bis zur nächsten Übergabe bietet der Haushalt für dieselbe Ware weniger.
        FarmFixtures.Stock(v,k,1);var plain=Plain(v);  // ↳ Frische Ware, Vergleich ohne Erinnerungen.
        var counter=new Intention(NeighbourBid.Key,who,stand,k,1,1,0m);  // ↳ Gespräch über ein frisches Stück.
        var with=v.Brain.Prepare(counter)!;var without=plain.Brain.Prepare(counter)!;  // ↳ Gleiches Gespräch mit und ohne Erinnerung.
        decimal high=with.State.Options.Max(o=>o.Unit),free=without.State.Options.Max(o=>o.Unit);  // ↳ Höchstes Angebot im Gespräch.
        Check(with.Available&&without.Available&&high<free&&v.Bids(stand,k,1,1,0).Single(b=>b.Person==who).Memory<0,$"Gebot nach der Beschwerde · {high} statt {free}");  // ↳ Weniger Geld für dieselbe Ware.
        Yes(v.Brain.Commit(with,with.Selected),"Nächste Übergabe");decimal paid=with.State.Options.Single(o=>o.Id==with.Selected).Unit;v=Wait(v);  // ↳ Die nächste tatsächliche Übergabe.
        Check(paid<=high&&v.Recollections(who).Any(x=>x.Kind=="verdorben"&&x.Ware==k&&x.Active)&&v.Experience(who) is {Sales:2},"Beschwerde bleibt nach der Übergabe");  // ↳ Die Übergabe löscht keine Erinnerung.
        int start=v.Attitude(who),talks=0;  // ↳ Haltung vor der ersten Aussprache.
        while(v.BondWith(who) is {Strained:true}&&talks<2){  // ↳ Höchstens zwei Aussprachen, danach fehlt das Wohlwollen.
            v=Night(v);int before=v.Attitude(who);  // ↳ Ein Gespräch je Tag.
            talk=v.Brain.Prepare(new(Reconciliation.Key,who))!;  // ↳ Um Aussprache bitten.
            Check(talk.Available&&talk.State.Options.Any(o=>o.Id=="forgive"),"Aussprache möglich · "+talk.State.Block);  // ↳ Nach verlässlichen Übergaben kann der Haushalt verzeihen.
            Yes(v.Brain.Commit(talk,"forgive"),"Aussprache annehmen");talks++;  // ↳ Der Spieler wählt die Aussprache.
            Check(v.Recollections(who).Any(x=>x is {Kind:"aussprache",Weight:>0,Active:false}),"Aussprache als gute Erinnerung");v=Night(v);  // ↳ Wirkt ab morgen.
            Check(v.Attitude(who)>before&&v.Attitude(who)<=0,$"Haltung nach der Aussprache · {before} → {v.Attitude(who)}");  // ↳ Hebt die Hälfte auf, nie über null hinaus.
        }  // ↳ Ende der Aussprachen.
        int settled=v.Attitude(who);Check(v.BondWith(who) is {Strained:false},$"Nach {talks} Aussprachen nicht mehr belastet · {start} → {settled}");  // ↳ Das Verhältnis ist wieder ruhig.
        // Getrenntes Löschen: nur dieser Haushalt vergisst, der Modellkontext verliert den Vorfall.
        string home=who.ToString();v.Memorize(Valley.HomeCircle,home,"verdorben",k);v.Memorize(Valley.HomeCircle,home,"verdorben",k);v=Night(v);  // ↳ Neue Beschwerde für ein belastetes Verhältnis.
        int other=new[]{2,3,4,5}.First(id=>id!=who);v.Memorize(Valley.HomeCircle,other.ToString(),"premium","apple");v=Night(v);  // ↳ Ein zweiter Haushalt mit eigener Erinnerung.
        FarmFixtures.Stock(v,k,1);var asked=v.Brain.Prepare(new(Reconciliation.Key,who))!;string print=asked.State.Fingerprint;  // ↳ Antwortschlüssel vor dem Löschen.
        Check(asked.Available&&asked.State.Condition.Contains("erinnert sich",StringComparison.Ordinal),"Kontext vor dem Löschen");  // ↳ Die Erinnerung steht noch im Kontext.
        Yes(v.ForgetPeople(Valley.HomeCircle,who.ToString()),"Erinnerungen löschen");  // ↳ Nur dieser Haushalt.
        var gone=v.Brain.Prepare(new(Reconciliation.Key,who))!;  // ↳ Nächster Modellkontext.
        Check(!v.Remembers(who)&&v.Remembers(other)&&v.Attitude(who)==0&&(!gone.Available||!gone.State.Condition.Contains("erinnert sich",StringComparison.Ordinal)&&gone.State.Fingerprint!=print)&&  // ↳ Kein Vorfall im Kontext, neuer Antwortschlüssel.
            v.MemoryFacts(who)==""&&v.Bids(stand,k,1,1,0).Single(b=>b.Person==who).Memory==0&&!v.ForgetPeople(Valley.HomeCircle,who.ToString()).Ok,"Getrenntes Löschen ohne Rückkehr");  // ↳ Auch der Preis ist wieder neutral.
        v=Reload(v);Check(!v.Remembers(who)&&v.Remembers(other),"Löschung nach dem Laden");  // ↳ Kein alter Antwortspeicher bringt den Vorfall zurück.
        return $"Hofstand mit Premiumgüte und fairem Preis, Absage, {Name(k)} am letzten Frischetag verdorben, Beschwerde im Gespräch und im Gebot bis zur Übergabe, {talks} Aussprachen von {start} auf {settled}, getrenntes Löschen";  // ↳ Kurzbefund.
    }  // ↳ Ende von Sales

    // Lieferverträge: ausgefallene und erfüllte Lieferung, Kündigung und Sperre nach viel Ärger bis zum genannten Tag.
    static string Firms()  // ↳ Anlässe und Wirkung bei Betrieben.
    {  // ↳ Beginn von Firms
        var v=Valley.NewFarm(263);v.F.Money=800;  // ↳ Neuer Hof mit Geld für Strafen.
        string mill=Valley.Content.Buyers["mill"].Wants.First(Valley.Produce),inn=Valley.Content.Buyers["inn"].Wants.First(Valley.Produce);  // ↳ Je eine passende Ware.
        Yes(v.SignDeal(v.DealQuote(mill,new(1,7){Start=1},quantity:1,buyer:"mill"),true),"Vertrag ohne Ware");  // ↳ Abholung morgen, ohne Vorrat.
        FarmFixtures.Stock(v,inn,1);Yes(v.SignDeal(v.DealQuote(inn,new(1,7){Start=2},quantity:1,buyer:"inn"),true),"Vertrag mit Ware");  // ↳ Abholung übermorgen, Ware liegt bereit.
        for(int i=0;i<3;i++)v=Night(v);  // ↳ Beide Abholabende.
        Check(v.FirmRecollections("mill").Any(x=>x.Kind=="ausfall"&&x.Ware==mill)&&v.FirmRecollections("inn").Select(x=>x.Kind).Order().SequenceEqual(["erfuellt","lieferung"]),  // ↳ Ausfall bei der Mühle, Lieferung und Erfüllung beim Gasthof.
            "Abholungen · "+string.Join(",",v.FirmRecollections("mill").Concat(v.FirmRecollections("inn")).Select(x=>x.Kind)));  // ↳ Arten im Fehlerfall.
        string cafe=Valley.Content.Buyers["cafe"].Wants.First(Valley.Produce);  // ↳ Ware für das Café.
        Yes(v.SignDeal(v.DealQuote(cafe,new(3,7),quantity:1,buyer:"cafe"),true),"Drei Abholungen");  // ↳ Laufzeit für eine Kündigung, üblicher Vorlauf von drei Tagen.
        var exit=v.QuoteDealExit(v.Contracts.Single(d=>d.Buyer=="cafe"))!;Yes(v.CancelDeal(exit),"Kündigung");  // ↳ Der Hof kündigt vorzeitig.
        Check(v.FirmRecollections("cafe").Any(x=>x.Kind=="gekuendigt"&&!x.Active),"Kündigung bleibt in Erinnerung");  // ↳ Wirkt ab morgen.
        foreach(string k in new[]{"pea","potato"}){v.Memorize(Valley.FirmCircle,"mill","ausfall",k);v.Memorize(Valley.FirmCircle,"mill","ausfall",k);}  // ↳ Viel Ärger bei der Mühle.
        v=Night(v);  // ↳ Ab jetzt gesperrt.
        DealTerms Quote(Valley x,string buyer,string k)=>x.DealQuote(k,new(1,7){Start=1},quantity:1,buyer:buyer);  // ↳ Angebot für eine Abholung.
        int open=v.FirmOpenDay("mill");string block=Quote(v,"mill",mill).Block;  // ↳ Grund und Tag auf der Karte.
        Check(v.FirmAttitude("mill")<=Valley.FirmGrudge&&block.Contains("schließt nach „",StringComparison.Ordinal)&&block.EndsWith($"Wieder ab Tag {open}.",StringComparison.Ordinal)&&  // ↳ Die Mühle schließt vorerst keinen Vertrag.
            !v.SignDeal(Quote(v,"mill",mill),true).Ok&&!Quote(v,"inn",inn).Block.Contains("schließt nach",StringComparison.Ordinal),"Sperre nur bei der Mühle · "+block);  // ↳ Andere Betriebe bleiben offen.
        Check(v.Notices.Any(n=>n.Path=="memory"&&n.Text.Contains("keinen neuen Liefervertrag",StringComparison.Ordinal)),"Hofpost bei der Sperre");  // ↳ Die Meldung führt zu den Erinnerungen.
        while(v.F.Day<open-1)v=Night(v);  // ↳ Bis zum Vortag.
        Check(Quote(v,"mill",mill).Block.Contains("schließt nach",StringComparison.Ordinal),"Am Vortag noch gesperrt");v=Night(v);  // ↳ Der genannte Tag gilt.
        Check(!Quote(v,"mill",mill).Block.Contains("schließt nach",StringComparison.Ordinal)&&v.FirmAttitude("mill")>Valley.FirmGrudge,"Ab dem genannten Tag wieder offen");  // ↳ Der Ärger ist verblasst.
        string innMood=Valley.MoodWord(v.FirmAttitude("inn"));Yes(v.ForgetPeople(Valley.FirmCircle,"inn"),"Gasthof vergisst");v=Reload(v);  // ↳ Nur das Wissen des Gasthofs endet.
        Check(v.FirmRecollections("inn").Count==0&&v.FirmRecollections("mill").Count>0&&v.FirmRecollections("cafe").Count>0,"Getrenntes Löschen je Betrieb");  // ↳ Mühle und Café erinnern sich weiter.
        Yes(v.ForgetContracts("cafe"),"Betrieb vergessen");v=Reload(v);  // ↳ Derselbe Weg wie „Betrieb vergessen“ unter Gespräche.
        Check(!v.FirmRemembers("cafe")&&v.FirmRemembers("mill")&&!v.ForgetContracts("cafe").Ok,"Betrieb vergessen löscht nur seine Erinnerungen");  // ↳ Danach gibt es beim Café nichts mehr zu löschen.
        return $"Mühle nach Ausfällen bei drei Waren bis Tag {open} ohne neuen Vertrag, Gasthof nach erfüllter Lieferung {innMood}, getrennt gelöscht";  // ↳ Kurzbefund.
    }  // ↳ Ende von Firms

    // Angestellte: Prämie und Lohnerhöhung, echte Überstunden bis zur Ablehnung, Verstimmung nach ausgebliebenem Lohn,
    // Erholung nach Ruhetagen und Vergessen beim Weggang ohne Einfluss auf die Haushalte.
    static string Crew()  // ↳ Anlässe und Wirkung im Team.
    {  // ↳ Beginn von Crew
        var v=Valley.NewFarm(263);v.F.Money=3000;  // ↳ Neuer Hof mit Geld für Löhne.
        Yes(v.Engage("tomke",Contract.Vollzeit),"Einstellung");Yes(v.PayBonus("tomke"),"Prämie");Yes(v.GiveRaise("tomke"),"Lohnerhöhung");  // ↳ Gute Anlässe am ersten Tag.
        Check(v.CrewRecollections("tomke").Select(x=>x.Kind).Order().SequenceEqual(["erhoehung","praemie"]),"Prämie und Lohnerhöhung");  // ↳ Zwei gute Erinnerungen.
        v.Memorize(Valley.HomeCircle,"5","premium","egg");  // ↳ Eine Erinnerung im Dorf zum Vergleich.
        string refusal="";int shifts=0;  // ↳ Ablehnung und gezählte Dienste.
        for(int day=0;day<14&&refusal=="";day++){  // ↳ Höchstens zwei Wochen.
            v=Night(v);  // ↳ Neuer Tag.
            Until(v,()=>v.F.Minutes>=540,"Neun Uhr");var w=v.Employee("tomke")!;  // ↳ Schichtbeginn abwarten.
            if(!w.OnDuty)continue;  // ↳ Freier Tag.
            shifts++;refusal=v.CrewRefusal(w);  // ↳ Vor der ersten Überstunde des Tages prüfen.
            if(refusal!=""){Check(v.OvertimeBlock(w)==refusal&&v.Overtime("tomke").Message==refusal,"Ablehnung im Personalfenster");break;}  // ↳ Dieselbe Begründung auf der Schaltfläche.
            Yes(v.Overtime("tomke"),"Erste Überstunde");Yes(v.Overtime("tomke"),"Zweite Überstunde");  // ↳ Zwei Stunden länger.
            Check(v.CrewRecollections("tomke").Any(x=>x is {Kind:"ueberstunde",Weight:-4,Active:false}),"Überstunden als Last");  // ↳ Zusammengefasst bis zum doppelten Gewicht.
        }  // ↳ Ende der Dienste.
        Check(refusal.EndsWith("hat zuletzt oft länger gearbeitet und lehnt heute ab.",StringComparison.Ordinal),$"Ablehnung nach {shifts} Diensten · {refusal}");  // ↳ Zu viele Überstunden in kurzer Zeit.
        for(int i=0;i<5;i++)v=Night(v);  // ↳ Fünf Nächte ohne Überstunde.
        Check(v.CrewRefusal(v.Employee("tomke")!)=="","Nach Ruhetagen wieder bereit");  // ↳ Die Last verblasst.
        foreach(string kind in new[]{"lohn_aus","lohn_aus","urlaub_nein","urlaub_nein"})v.Memorize(Valley.CrewCircle,"tomke",kind);  // ↳ Ausgebliebener Lohn und abgelehnter Urlaub.
        v=Night(v);var t=v.Employee("tomke")!;  // ↳ Ab jetzt verstimmt.
        Check(v.CrewAttitude("tomke")<=-Valley.CrewTie&&v.CrewMood("tomke")==-1&&v.CrewRefusal(t).EndsWith("ist verstimmt und macht heute keine Überstunde.",StringComparison.Ordinal)&&  // ↳ Verstimmung mit Folgen.
            v.CrewEffect("tomke").Contains("Zufriedenheit −1 je Nacht",StringComparison.Ordinal),"Verstimmung · "+v.CrewEffect("tomke"));  // ↳ Wirkung in Worten.
        Yes(v.Dismiss("tomke"),"Kündigung");  // ↳ Weggang vom Hof.
        Check(v.CrewRecollections("tomke").Count==0&&v.S.Memory!.People.All(p=>p.Circle!=Valley.CrewCircle)&&v.Recollections(5).Count==1,"Vergessen beim Weggang");v=Reload(v);  // ↳ Nur das Wissen dieser Person endet.
        return $"Tomke lehnt nach {shifts} Diensten mit je zwei Überstunden ab, nach Ruhetagen bereit, verstimmt nach ausgebliebenem Lohn";  // ↳ Kurzbefund.
    }  // ↳ Ende von Crew

    // Zehn Spieljahre mit täglich sechs Anlässen je Haushalt, Betrieb und Angestelltem: Zahl der Einträge und Bytes je Person
    // bleiben fest begrenzt, getrennt von der Hofchronik gemessen.
    // Dorfprojekt (BP-088.05): Gaben und Einweihung merken sich die drei Haushalte, die nicht um Hilfe gebeten haben. Gaben
    // eines Tages zählen höchstens doppelt, die Einweihung wiegt schwerer und hält länger. Der bittende Haushalt dankt mit
    // Freundschaft und bekommt dafür keine Erinnerung, so wirkt dieselbe Tat für niemanden zweimal.
    static string Projects()  // ↳ Gaben und Einweihung.
    {  // ↳ Beginn von Projects
        var v=ProjectTests.Collecting();var spec=v.ProjectNow!.Spec;int asker=spec.Person;  // ↳ Neuer Hof mit Dorfplatz am Morgen des ersten Aufrufs.
        int[] others=[..Enumerable.Range(2,4).Where(id=>id!=asker)];  // ↳ Die drei übrigen Haushalte.
        Check(v.MemoryOn&&asker is >=2 and <=5&&others.Length==3&&v.S.Memory==null,"Aufruf ohne Erinnerung");  // ↳ Vor der ersten Gabe merkt sich niemand etwas.
        ProjectTests.Supply(v);Yes(v.GiveProjectMoney(Valley.ProjectStep),"Kleine Geldgabe");  // ↳ Erste Gabe über den Befehl des Fensters.
        Check(others.All(id=>Kinds(v,id).SequenceEqual(["projektgabe/"])&&v.Recollections(id)[0] is {Weight:1,Active:false}&&v.Attitude(id)==0)&&  // ↳ Heute noch ohne Wirkung.
            v.Recollections(asker).Count==0,"Gabe merken sich drei Haushalte ab morgen");  // ↳ Der bittende Haushalt ohne Erinnerung.
        string cls=spec.Baskets[0].Class;Yes(v.GiveProjectGoods(cls,1),"Ein Stück Hofware");Yes(v.GiveProjectGoods(cls,1),"Noch ein Stück");  // ↳ Zwei weitere Gaben am selben Tag.
        Check(others.All(id=>v.Recollections(id) is [{Kind:"projektgabe",Weight:2}]),"Gaben eines Tages höchstens doppelt");  // ↳ Zusammengefasst bis zum doppelten Gewicht.
        v=Night(v);int gift=v.Attitude(others[0]);  // ↳ Ab heute wirksam.
        Check(gift==2&&others.All(id=>v.Attitude(id)==gift)&&v.Attitude(asker)==0,$"Haltung nach den Gaben · {gift}");  // ↳ Zwei Punkte, noch neutral.
        ProjectTests.GiveAll(v);int ready=v.ProjectNow!.Ready;  // ↳ Alles beisammen, die Einweihung folgt nach den Bautagen.
        while(v.F.Day<ready)v=Night(v);  // ↳ Bis zum Morgen der Einweihung.
        Check(v.ProjectOpened(spec.Key)&&others.All(id=>v.Recollections(id).Count(x=>x is {Kind:"einweihung",Weight:4,Active:false})==1)&&  // ↳ Einmal je Haushalt, wirksam ab morgen.
            v.Recollections(asker).Count==0,"Einweihung ohne den bittenden Haushalt");  // ↳ Er dankt mit Freundschaft.
        v=Night(v);int opened=v.Attitude(others[0]);string ware=ProjectTests.Ware(cls);  // ↳ Am Tag nach der Einweihung.
        Check(opened==7&&others.All(id=>v.Attitude(id)==opened&&v.MemoryPoints(id,ware)==1)&&v.AttitudeName(others[0])=="zufrieden"&&v.MemoryPoints(asker,ware)==0&&  // ↳ Ein Prozentpunkt auf Gebote und Haustür.
            v.MemoryRemark(others[0])=="Dass wir einweihen konnten, verdanken wir auch dir.",$"Haltung nach der Einweihung · {opened} · {v.MemoryRemark(others[0])}");  // ↳ Die Einweihung ist die stärkste Erinnerung.
        Check(Valley.Strength(new(ready,"einweihung",4),ready+42)==2000&&Valley.Strength(new(ready,"projektgabe",2),ready+42)<500,"Einweihung hält länger als eine Gabe");  // ↳ Nach sechs Wochen ist die Gabe unter einem halben Punkt und damit vergessen.
        return $"Dorfprojekt {spec.Name}: drei Haushalte ohne {v.S.People[asker].Name} merken sich Gaben höchstens doppelt am Tag und die Einweihung, Haltung danach +{opened} „zufrieden“ und Gebote +1 Prozentpunkt";  // ↳ Ergebnis für die Ergebniszeile.
    }  // ↳ Ende von Projects
    static string TenYears()  // ↳ Speicherbedarf.
    {  // ↳ Beginn von TenYears
        var v=Valley.NewFarm(263);v.F.Money=1000;Yes(v.Engage("tomke",Contract.Aushilfe),"Aushilfe");  // ↳ Hof mit einer Aushilfe ohne festen Lohn.
        int days=10*4*v.F.Options.Length,most=0,bytes=0,top=0;  // ↳ Zehn Jahre zu vier Jahreszeiten.
        string[] wares=["apple","carrot","egg","onion","potato","radish","pea","tomato"];  // ↳ Wechselnde Waren.
        var home=MemoryCatalog.Kinds.Values.Where(k=>k.Circle==Valley.HomeCircle&&k.Ware).Select(k=>k.Key).ToArray();  // ↳ Haushaltsarten mit Ware.
        var firm=MemoryCatalog.Kinds.Values.Where(k=>k.Circle==Valley.FirmCircle).Select(k=>k.Key).ToArray();  // ↳ Betriebsarten.
        var crew=MemoryCatalog.Kinds.Values.Where(k=>k.Circle==Valley.CrewCircle).Select(k=>k.Key).ToArray();  // ↳ Personalarten.
        for(int d=0;d<days;d++){  // ↳ Jeder Tag.
            for(int i=0;i<Valley.MemoryDaily;i++){  // ↳ Sechs Anlässe je Person.
                string k=wares[(d+i)%wares.Length];  // ↳ Ware dieses Anlasses.
                for(int id=2;id<=5;id++)v.Memorize(Valley.HomeCircle,id.ToString(),home[(d+i+id)%home.Length],k);  // ↳ Alle vier Haushalte.
                foreach(string b in Valley.Content.Buyers.Keys)v.Memorize(Valley.FirmCircle,b,firm[(d+i)%firm.Length],k);  // ↳ Alle Betriebe.
                v.Memorize(Valley.CrewCircle,"tomke",crew[(d*3+i)%crew.Length]);  // ↳ Die Aushilfe.
            }  // ↳ Ende der Anlässe.
            foreach(var p in v.S.Memory!.People){var (n,size)=v.MemoryFootprint(p.Circle,p.Who);most=Math.Max(most,n);bytes=Math.Max(bytes,size);}  // ↳ Größte Person vor der Nacht.
            Yes(v.Finish(),"Nacht "+d);  // ↳ Aufräumen in der Nacht.
            Check(v.S.Memory!.People.All(p=>p.Notes.Count<=Valley.MemoryCap),"Höchstens zwölf nach der Nacht");  // ↳ Feste Obergrenze.
            top=Math.Max(top,JsonSerializer.SerializeToUtf8Bytes(v.S.Memory,Data.Json).Length);  // ↳ Ganzer Abschnitt nach der Nacht.
            if(d%(4*v.F.Options.Length)==0)v=Reload(v);  // ↳ Jedes Jahr einmal laden.
        }  // ↳ Ende der Tage.
        int chronicle=JsonSerializer.SerializeToUtf8Bytes(v.S.Chronicle,Data.Json).Length;  // ↳ Hofchronik getrennt gemessen.
        Check(most<=Valley.MemoryCap+Valley.MemoryDaily&&bytes<=2200&&top<=(4+Valley.Content.Buyers.Count+1)*2200,$"Speicher je Person · {most} Einträge · {bytes} Byte · gesamt {top}");  // ↳ Fest begrenzt.
        return $"zehn Jahre mit täglich 6 Anlässen je Person: höchstens {most} Einträge und {bytes} Byte je Person, Abschnitt höchstens {top} Byte, Hofchronik getrennt {chronicle} Byte";  // ↳ Kurzbefund.
    }  // ↳ Ende von TenYears
}  // ↳ Ende von MemoryTests
