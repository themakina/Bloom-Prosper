using Bloom;  // ↳ Nutzt Ergebnisse, Euro und das Speicherformat des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

// BP-012.07 · Der Fuhrmann bringt Ware in die Orte. Geprüft werden die Sätze aus Fuhrmann.psv, der Fuhrmann je Startwert,
// dann auf einem neuen Hof mit Dorfleben eine volle Fuhre mit 48 Stück in die Kleinstadt: Vorschau ohne Wirkung, gleiche
// Preise und Dauer wie zu Fuß, Fuhrlohn genau nach der Rechnung bei der Abfahrt, gebundene Ware, keine zweite Lieferung in
// denselben Ort, Laden unterwegs, zur selben Zeit ein Gang der Hofperson in ein Dorf, Rückkehr genau zur angekündigten
// Minute mit dem Erlös der Vorschau, Meldung mit dem Satz des passenden Anlasses und die Erinnerung des Orts am nächsten
// Morgen. Danach die Sperren für Dämmerung, Sonntag, Kasse und zweite Fahrt, eine Fuhre, deren Tag vor ihrer Rückkehr
// endet, und falsche Speicherteile. Die Höfe entstehen aus Seed 263 wie in den übrigen Proben der Landkarte.
public static class TownCarterTests  // ↳ Kurzlauf Tal.Tests --fuhrmann
{  // ↳ Beginn von TownCarterTests
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Fuhrmann · "+detail);}  // ↳ Bricht mit der Kennung dieser Probe ab.
    static Valley Reload(Valley v)=>FarmFixtures.CheckedReload(v,Check);  // ↳ Vergleicht die Speicherbytes nach dem Laden.
    static Valley Night(Valley v){Check(v.Finish().Ok,"Tagesabschluss · "+v.Message);v.FlushNotes();return Reload(v);}  // ↳ Tagesabschluss mit Laden.
    static bool Refused(Valley v){try{ValleyStore.Decode(ValleyStore.Encode(v));return false;}catch(InvalidDataException){return true;}}  // ↳ Eine ungültige Fuhre darf weder speichern noch laden.
    static void Drain(Valley v){  // ↳ Wartet, bis Gang und Heimweg der Hofperson erledigt sind.
        for(int i=0;v.Busy||v.Player.Next!=null;i++){Check(i<400000,"Gang endet nicht · "+v.Message);v.Advance((v.Roaming?1:.05)/Valley.ClockRate);}  // ↳ Unterwegs ganze Spielminuten, am Hof feine Schritte.
    }  // ↳ Ende von Drain
    static void Wait(Valley v){  // ↳ Stellt die Uhr in ganzen Spielminuten vor, bis der Fuhrmann zurück ist.
        for(int i=0;v.CarterRun!=null;i++){Check(i<1440,"Fuhrmann kommt nicht zurück");v.Advance(1/Valley.ClockRate);}  // ↳ Höchstens ein Tag.
    }  // ↳ Ende von Wait
    // Uhr bis kurz vor eine Spielminute vorstellen, ohne den Tag zu beenden.
    static void Until(Valley v,int minute){while(v.F.Minutes+60<minute)v.Advance(60/Valley.ClockRate);while(v.F.Minutes+1<minute)v.Advance(1/Valley.ClockRate);}  // ↳ Grobe, dann feine Schritte.

    public static void Run(){  // ↳ Führt die Probe aus.
        // Katalog: elf Anlässe mit je mindestens vier Sätzen, jeder kurz genug.
        var sayings=CarterCatalog.Sayings;int lines=sayings.Values.Sum(s=>s.Length);  // ↳ Alle Sätze.
        Check(CarterCatalog.Occasions.Length==11&&sayings.Count==11&&sayings.Values.All(s=>s.Length>=CarterCatalog.Variants&&s.All(x=>x.Length<=CarterCatalog.MaxLength)),$"Elf Anlässe mit Sätzen · {lines}");  // ↳ Genug Abwechslung.

        // Fuhrmann oder Fuhrfrau je Startwert, fest und mit passendem Beruf.
        var carter=Townships.Carter(263);var names=Enumerable.Range(1,40).Select(s=>Townships.Carter((uint)s)).ToArray();  // ↳ Vierzig Welten.
        Check(carter==Townships.Carter(263)&&carter.Job is "Fuhrmann" or "Fuhrfrau"&&names.Select(c=>c.Name).Distinct().Count()>=20&&names.Any(c=>c.Job=="Fuhrfrau")&&names.Any(c=>c.Job=="Fuhrmann"),  // ↳ Fest und abwechslungsreich.
            $"Fuhrmann je Startwert · {carter.Job} {carter.Name}");  // ↳ Wer fährt.

        // Neuer Hof mit Dorfleben am vierten Tag, Kleinstadt und nächstes Dorf erkundet, Ware für eine volle Fuhre im Haus.
        var city=Townships.All(263)[Townships.CityAt(263)!.Value];var town=TownMemoryTests.Near();  // ↳ Kleinstadt und nächstes Dorf.
        var v=Valley.NewFarm(263);v.S.Barrow=true;for(int i=0;i<3;i++)v=Night(v);  // ↳ Vierter Tag, ein Donnerstag, mit Schubkarre.
        TownTests.Explore(v,city.At);TownTests.Explore(v,town.At);  // ↳ Beide Wege erkundet.
        TownMemoryTests.Stock(v,"egg",1,16);TownMemoryTests.Stock(v,"carrot",1,16);TownMemoryTests.Stock(v,"apple",1,17);TownMemoryTests.Stock(v,"egg",2,6);TownMemoryTests.Stock(v,"lettuce",1,4);v.F.Money+=200;v=Reload(v);  // ↳ Ware im Haus und Geld für den Fuhrlohn, ein neuer Hof hat dafür noch zu wenig.
        int day=v.F.Day;Check(Valley.Weekday(day)!=Valley.CarterSunday&&!Valley.TownMarket(city,day),"Werktag ohne Markt in der Stadt");  // ↳ Ausgangslage.
        TownPick[] full=[new("egg",1,16),new("carrot",1,16),new("apple",1,16)],half=[new("egg",1,8),new("carrot",1,8),new("apple",1,8)];  // ↳ Voller Wagen und eine Schubkarre.

        // Vorschau ohne Wirkung, gleiche Preise und Dauer wie zu Fuß, Fuhrlohn nach der Rechnung.
        var before=ValleyStore.Encode(v);var quote=v.PreviewCarter(city.At,full);  // ↳ Angebot für den vollen Wagen.
        Check(ValleyStore.Encode(v).AsSpan().SequenceEqual(before),"Vorschau ändert den Hof");  // ↳ Ansehen ändert nichts.
        Check(quote.Ok&&quote.Units==48&&quote.Total>0,$"Volle Fuhre · {quote.Problem}");  // ↳ 48 Stück passen.
        Check(quote.Fee==Valley.ShiftWage(Valley.CarterRate,quote.Minutes)+48*Valley.CarterPiece&&quote.Fee==Valley.CarterFee(quote.Minutes,48),$"Fuhrlohn · {quote.Fee}");  // ↳ Stunden wie ein Schichtlohn und je Stück.
        var walk=v.PreviewTown(city.At,half);var carted=v.PreviewCarter(city.At,half);  // ↳ Dieselbe Schubkarre zu Fuß und mit dem Wagen.
        Check(walk.Ok&&carted.Ok&&walk.Total==carted.Total&&walk.Minutes==carted.Minutes&&walk.Lines.SequenceEqual(carted.Lines),$"Gleiche Preise wie zu Fuß · {walk.Total} gegen {carted.Total}");  // ↳ Derselbe Preis und dieselbe Dauer.
        Check(v.PreviewTown(city.At,full).Problem=="Mehr als 24 Stück passen nicht in die Schubkarre.","Zu Fuß nur eine Schubkarre");  // ↳ Der Wagen trägt mehr.
        Check(v.PreviewCarter(city.At,[new("egg",1,16),new("carrot",1,16),new("apple",1,17)]).Problem=="Mehr als 48 Stück passen nicht auf den Wagen.","49 Stück");  // ↳ Grenze des Wagens.
        Check(v.PreviewCarter(city.At,[new("egg",1,4),new("carrot",1,4),new("apple",1,4),new("lettuce",1,4)]).Problem=="Höchstens 3 Waren je Fuhre.","Vier Waren");  // ↳ Wie beim Gang höchstens drei.
        Check(quote.Back==(int)Math.Floor(v.F.Minutes+1e-8)+quote.Minutes&&quote.Back<=Outskirts.Dusk,$"Rückkehr · {Valley.Clock(quote.Back)}");  // ↳ Abfahrt jetzt, zurück vor der Dämmerung.

        // Abfahrt: Fuhrlohn vorab, Ware gebunden, keine zweite Lieferung in die Stadt, nach Laden gleich.
        decimal cash=v.F.Money;var wish=v.OpenWish(city,day);var sent=v.SendCarter(quote);  // ↳ Kasse und Wunsch der Stadt vorher.
        Check(sent.Ok&&v.F.Money==cash-quote.Fee&&v.CarterRun is {} run&&run.Back==quote.Back&&v.CarterToday,$"Abfahrt · {sent.Message}");  // ↳ Genau der Fuhrlohn geht ab.
        var fee=v.Earnings(1).Running.FirstOrDefault(r=>r.Name==Valley.CarterAccount);  // ↳ Zeile der Betriebsrechnung für heute.
        Check(fee?.Amount==quote.Fee,$"Fuhrlohn als laufende Kosten des Tages · {fee?.Amount}");  // ↳ Eigene Zeile, weder auf der Ware noch als Anlage.
        Check(v.FreeForSale("egg",1)==0&&v.FreeForSale("carrot",1)==0&&v.FreeForSale("apple",1)==1&&v.FreeForSale("egg",2)==6,"Ware auf dem Wagen gebunden");  // ↳ Nur der Rest ist frei.
        Check(v.PreviewTown(city.At,[new("apple",1,1)]).Problem==$"{v.CarterSubject} bringt heute schon Ware nach {city.Name}. Morgen wieder.","Kein Gang in die Stadt der Fuhre");  // ↳ Eine Lieferung je Ort und Tag.
        Check(v.PreviewCarter(town.At,[new("egg",2,1)]).Problem==$"{v.CarterSubject} ist schon mit Ware nach {city.Name} unterwegs.","Kein zweiter Wagen");  // ↳ Ein Fuhrmann.
        Check(!v.SendCarter(quote).Ok,"Dieselbe Fuhre zweimal");  // ↳ Kein zweites Abfahren.
        v=Reload(v);Check(v.CarterRun is {} kept&&kept.Back==quote.Back&&kept.Fee==quote.Fee&&v.F.Money==cash-quote.Fee,"Fuhre nach dem Laden");  // ↳ Unterwegs gespeichert.

        // Zur selben Zeit geht die Hofperson mit Premiumeiern ins nächste Dorf.
        int eggs=Math.Min(6,v.TownRoom(town,"eier",day));var trip=v.PreviewTown(town.At,[new("egg",2,eggs)]);  // ↳ Gang in einen anderen Ort.
        Check(trip.Ok&&v.GoToTown(trip).Ok,$"Gang neben der Fuhre · {trip.Problem}");  // ↳ Beides am selben Tag.
        Drain(v);v=Reload(v);decimal walked=trip.Total;  // ↳ Gang und Heimweg.
        if(v.CarterRun!=null){Check(v.F.Money==cash-quote.Fee+walked,"Kasse nach dem Gang vor der Rückkehr des Fuhrmanns");Wait(v);}  // ↳ Erst der Gang, dann der Wagen.
        Check(v.F.Money==cash-quote.Fee+walked+quote.Total,$"Erlös genau wie angekündigt · {cash} − {quote.Fee} + {walked} + {quote.Total} gegen {v.F.Money}");  // ↳ Genau die Vorschau.
        var note=v.Notices.FirstOrDefault(n=>n.Kind==BulletinKind.Market&&n.Path==Valley.CarterPath);  // ↳ Meldung in der Hofpost.
        Check(note!=null&&note.Day==day&&note.Minutes==quote.Back&&!note.Read&&v.StillCurrent(note)&&  // ↳ Genau um die Uhrzeit der Vorschau, neu und heute als Karte.
            note.Text.StartsWith($"{carter.Job} {carter.Name.Split(' ')[0]} ist zurück · 48 Stück in {city.Name} verkauft für {Euro.Show(quote.Total,true)}. ",StringComparison.Ordinal),  // ↳ Titel vor „ · “, dann Menge, Ort und Erlös.
            $"Rückkehr zur angekündigten Minute · {note?.Minutes} statt {quote.Back} · {note?.Text}");  // ↳ Text im Fehlerfall.
        Check(v.CarterNews==note,"Meldung für die Karte der Hofpost");  // ↳ Der Client zeigt genau diese Meldung.
        string occasion=quote.Wished>0?"wunsch":"stadt";  // ↳ Erster Gang in die Stadt an einem Werktag ohne Premiumware.
        string person=wish!=null?wish.Person.Name.Split(' ')[0]:"";  // ↳ Vorname beim erfüllten Wunsch.
        var told=sayings[occasion].Select(s=>"„"+s.Replace("{ort}",city.Name).Replace("{person}",person).Replace('„','‚').Replace('“','‘')+"“");  // ↳ Sätze des Anlasses, wie die Hofpost sie zeigt.
        Check(told.Any(s=>note!.Text.EndsWith(s,StringComparison.Ordinal)),$"Satz zum Anlass {occasion} · {note?.Text}");  // ↳ Der Fuhrmann erzählt passend.
        Check(v.S.Journal.Any(j=>j.Contains($" ist aus {city.Name} zurück   ·   ",StringComparison.Ordinal)),"Eintrag im Tagebuch");  // ↳ Zeile wie nach dem Gang.
        Check(v.CarterRun==null&&v.CarterToday&&v.CarterTrips==1&&v.S.Towns!.Trips==2&&v.S.Towns.Visits[city.Id].Trips==1&&v.TownToday(city),"Buch nach der Rückkehr");  // ↳ Eine Fuhre, ein Gang.
        Check(v.PreviewCarter(town.At,[new("apple",1,1)]).Problem==$"{v.CarterSubject} ist heute schon gefahren. Morgen wieder.","Einmal am Tag");  // ↳ Keine zweite Fahrt.
        Check(v.PreviewTown(city.At,[new("apple",1,1)]).Problem==$"{v.CarterSubject} war heute schon in {city.Name}. Morgen wieder.","Nach der Rückkehr kein Gang in die Stadt der Fuhre");  // ↳ Der Grund nennt, wer dort war.

        // Am nächsten Morgen erinnert sich die Stadt an die Fuhre wie an einen Gang, die Karte der Hofpost ist vorbei.
        v=Night(v);Check(v.TownRecollections(city).Any(x=>x.Kind=="erstbesuch"&&x.Active),"Erinnerung an die Fuhre");  // ↳ Die Fuhre zählt als Besuch.
        Check(!v.StillCurrent(v.Notices.First(n=>n.Path==Valley.CarterPath)),"Karte der Rückkehr nur an ihrem Tag");  // ↳ Die Hofpost behält die Meldung.

        // Sperren: Dämmerung, Kasse, Sonntag.
        TownMemoryTests.Stock(v,"apple",1,6);v=Reload(v);var late=v.PreviewCarter(city.At,[new("apple",1,6)]);  // ↳ Neue Äpfel für die Stadt.
        Check(late.Ok,$"Morgens geht die Fuhre · {late.Problem}");  // ↳ Noch Zeit.
        decimal money=v.F.Money;v.F.Money=late.Fee-.01m;string poor=v.PreviewCarter(city.At,[new("apple",1,6)]).Problem;v.F.Money=money;  // ↳ Ein Cent zu wenig.
        Check(poor=="Für den Fuhrlohn fehlen 0,01 €.",$"Kasse · {poor}");  // ↳ Der Lohn wird vorab bezahlt.
        Until(v,Outskirts.Dusk-late.Minutes+2);string dusk=v.PreviewCarter(city.At,[new("apple",1,6)]).Problem;  // ↳ Zu spät am Tag.
        Check(dusk.StartsWith($"{v.CarterSubject} wäre erst um ",StringComparison.Ordinal)&&dusk.EndsWith(" Uhr zurück, nach der Dämmerung um 21 Uhr.",StringComparison.Ordinal),$"Dämmerung · {dusk}");  // ↳ Zurück vor 21 Uhr.
        Until(v,24*60-late.Minutes+2);string night=v.PreviewCarter(city.At,[new("apple",1,6)]).Problem;  // ↳ Noch später, die Rückkehr läge nach Mitternacht.
        Check(night==$"{v.CarterSubject} wäre erst nach Mitternacht zurück, nach der Dämmerung um 21 Uhr.",$"Nach Mitternacht · {night}");  // ↳ Keine Uhrzeit über 24 Uhr.
        while(Valley.Weekday(v.F.Day)!=Valley.CarterSunday)v=Night(v);  // ↳ Bis zum Sonntag.
        Check(v.PreviewCarter(town.At,[new("apple",1,1)]).Problem==$"Sonntags fährt {v.CarterThe} nicht.","Sonntag");  // ↳ Ruhetag.

        // Endet der Tag vor der Rückkehr, kommt der Fuhrmann noch an diesem Tag zurück und sein Erlös zählt dort.
        v=Night(v);int monday=v.F.Day;TownMemoryTests.Stock(v,"carrot",1,4);v=Reload(v);  // ↳ Montag mit frischen Möhren.
        var early=v.PreviewCarter(town.At,[new("carrot",1,Math.Min(4,v.TownRoom(town,"gemuese",monday)))]);Check(early.Ok&&v.SendCarter(early).Ok,$"Fuhre am Montag · {early.Problem}");  // ↳ Fuhre ins Dorf.
        decimal market=v.F.Log.Income.GetValueOrDefault("Markt");Check(v.Finish().Ok,"Tagesabschluss mit Fuhre");v.FlushNotes();v=Reload(v);  // ↳ Tag endet sofort.
        var report=v.F.Reports.Last(r=>r.Day==monday);  // ↳ Bericht des Montags.
        Check(v.CarterRun==null&&report.Log.Income.GetValueOrDefault("Markt")==market+early.Total&&v.S.Towns!.Visits[town.Id].Last==monday&&v.CarterTrips==2,$"Abrechnung am Tagesende · {report.Log.Income.GetValueOrDefault("Markt")} gegen {market}+{early.Total}");  // ↳ Erlös im Bericht des Fahrtags.

        // Falsche Speicherteile einer laufenden Fuhre.
        TownMemoryTests.Stock(v,"apple",1,6);v=Reload(v);var probe=v.PreviewCarter(city.At,[new("apple",1,6)]);Check(probe.Ok&&v.SendCarter(probe).Ok,$"Fuhre für die Gegenproben · {probe.Problem}");  // ↳ Wagen unterwegs.
        var fog=Townships.All(263).Values.First(t=>!t.Town&&!v.TownKnown(t));int spoiled=0;  // ↳ Ein Dorf im Nebel.
        foreach(var (name,spoil) in new (string,Action<Valley>)[]{  // ↳ Je ein falscher Wert.
            ("Fuhre von gestern",x=>x.S.Towns!.Cart!.Day--),  // ↳ Nur die Fuhre von heute.
            ("Fuhrlohn verändert",x=>x.S.Towns!.Cart!.Fee+=.01m),  // ↳ Genau nach der Rechnung.
            ("Rückkehr nach der Dämmerung",x=>{var c=x.S.Towns!.Cart!;c.Back=Outskirts.Dusk+1;}),  // ↳ Vor 21 Uhr zurück.
            ("Doppelt gebundene Ware",x=>{var c=x.S.Towns!.Cart!;c.Lines[0].Lots.AddRange(c.Lines[0].Lots);}),  // ↳ Jede Charge höchstens einmal.
            ("Ort im Nebel",x=>x.S.Towns!.Cart!.At=fog.Id),  // ↳ Nur erkundete Orte.
            ("Fuhre ohne Fahrtag",x=>x.S.Towns!.CartDay=0),  // ↳ Tag und Fuhre gehören zusammen.
            ("Mehr Fuhren als Gänge",x=>x.S.Towns!.Carts=x.S.Towns.Trips+1),  // ↳ Fuhren zählen unter den Gängen.
            ("Fahrt ohne Ort",x=>x.S.Towns!.CartTo=null),  // ↳ Der Ort der Fahrt gehört zum Fahrtag.
            ("Fuhre in einen anderen Ort",x=>x.S.Towns!.CartTo=town.Id),  // ↳ Ort der Fahrt und laufende Fuhre stimmen überein.
        }){var copy=FarmFixtures.Reload(v);spoil(copy);Check(Refused(copy),"Gegenprobe "+name);spoiled++;}  // ↳ Die Prüfung erkennt den Fehler.

        Console.WriteLine($"OK FUHRMANN · {lines} Sätze in 11 Anlässen, {carter.Job} {carter.Name} je Startwert fest · volle Fuhre mit 48 Stück nach {city.Name} für {Euro.Show(quote.Total)}, "+  // ↳ Meldet den Ablauf.
            $"Fuhrlohn {Euro.Show(quote.Fee)} für {quote.Minutes} Minuten vorab als laufende Kosten, Preise und Dauer wie zu Fuß, zu Fuß nur 24 Stück · zugleich ein Gang nach {town.Name} für {Euro.Show(walked)} · "+  // ↳ Lohn und Vergleich.
            $"zurück um {Valley.Clock(quote.Back)} Uhr mit genau dem Erlös der Vorschau, Meldung mit Satz zum Anlass {occasion} nur am Fahrtag als Karte, danach kein Gang mehr dorthin, am nächsten Morgen erinnert sich {city.Name} · "+  // ↳ Rückkehr.
            "Sperren für Dämmerung, Rückkehr nach Mitternacht, Kasse, Sonntag und zweite Fahrt · "+  // ↳ Sperrgründe.
            $"Tagesende vor der Rückkehr bucht {Euro.Show(early.Total)} am Fahrtag · {spoiled} falsche Speicherteile abgelehnt");  // ↳ Grenzen.
    }  // ↳ Ende von Run
}  // ↳ Ende von TownCarterTests
