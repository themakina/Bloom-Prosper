using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public static class StoreTests  // ↳ Definiert die Klasse StoreTests
{  // ↳ Beginn von StoreTests
    static void Check(bool ok, string detail)  // ↳ Definiert die Aktion Check
    {  // ↳ Beginn von Check
        if (!ok) throw new InvalidOperationException("Tal-Spielstand · " + detail);  // ↳ Bricht mit new InvalidOperationException… ab, falls !ok
    }  // ↳ Ende von Check
    static void Reject(Action action)  // ↳ Definiert die Aktion Reject
    {  // ↳ Beginn von Reject
        try { action(); }  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        catch (InvalidDataException) { return; }  // ↳ Behandelt InvalidDataException
        throw new InvalidOperationException("Ungültiger Tal-Spielstand akzeptiert");  // ↳ Lehnt die Eingabe mit InvalidOperationException ab
    }  // ↳ Ende von Reject
    static void InvalidSlot(Action action)  // ↳ Definiert die Aktion InvalidSlot
    {  // ↳ Beginn von InvalidSlot
        try { action(); }  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        catch (ArgumentOutOfRangeException) { return; }  // ↳ Behandelt ArgumentOutOfRangeException
        throw new InvalidOperationException("Fremder Speicherplatz akzeptiert");  // ↳ Lehnt die Eingabe mit InvalidOperationException ab
    }  // ↳ Ende von InvalidSlot
    static void Drain(Valley v)  // ↳ Definiert die Aktion Drain
    {  // ↳ Beginn von Drain
        for (int i = 0; i < 1200 && (v.Busy || v.Player.Next != null || v.Helper.Next != null); i++) v.Advance(.1);  // ↳ Wiederholt den Schritt, solange i < 1200 && (v.Busy || v.Player.Next !=…
        Check(!v.Busy && v.Player.Next == null && v.Helper.Next == null, "Arbeit hängt");  // ↳ Prüft „Arbeit hängt“
    }  // ↳ Ende von Drain
    static byte[] Pack(Valley v) => ValleyStore.Encode(v);  // ↳ Pack liefert ValleyStore.Encode(v)
    static Valley Resume(Valley v)  // ↳ Definiert Resume mit Rückgabetyp Valley
    {  // ↳ Beginn von Resume
        var before = Pack(v);  // ↳ Initialisiert before mit Pack(v)
        var copy = ValleyStore.Decode(before);  // ↳ Initialisiert copy mit ValleyStore.Decode(before)
        Check(before.SequenceEqual(Pack(copy)), "Abweichung nach Laden");  // ↳ Prüft „Abweichung nach Laden“
        return copy;  // ↳ Liefert copy
    }  // ↳ Ende von Resume
    static void Refuse(Valley valid, Action<Valley> corrupt)  // ↳ Definiert die Aktion Refuse
    {  // ↳ Beginn von Refuse
        var invalid = ValleyStore.Decode(Pack(valid));  // ↳ Initialisiert invalid mit ValleyStore.Decode(Pack(valid))
        corrupt(invalid);  // ↳ Ruft corrupt mit invalid auf
        Reject(() => Pack(invalid));  // ↳ Ruft Reject mit () => Pack(invalid) auf
    }  // ↳ Ende von Refuse

    static void SixFarms(Valley first){  // ↳ Sechs reine Testkopien durchlaufen denselben Speicherweg wie ein geladener Hof.
        void Require(Result result)=>Check(result.Ok,result.Message);  // ↳ Ein abgelehnter Aufbau darf keinen bestandenen Test vortäuschen.
        void Repeat(string title,Valley start,string expected,Func<Valley,string> inspect){  // ↳ Trennt den Vorzustand, die fachliche Erwartung und das gemessene Ergebnis.
            byte[] data=Pack(start);var a=ValleyStore.Decode(data);var b=ValleyStore.Decode(data);  // ↳ Beide Durchläufe beginnen unabhängig vom identischen Speicherstand.
            Check(Pack(a).SequenceEqual(data)&&Pack(b).SequenceEqual(data),title+" · Ausgangsstand nach Laden");  // ↳ Kein stiller Verlust von Vorräten oder Aufträgen.
            var stock=a.S.Lots.GroupBy(l=>(l.K,l.Q,l.Store)).Select(g=>$"{g.Key.K} Güte {g.Key.Q} Lager {g.Key.Store} × {g.Sum(l=>l.N)}");  // ↳ Trennt Haus und Kühlzelle auch für dieselbe Ware.
            var seeds=a.F.Seeds.Where(p=>p.Value>0).OrderBy(p=>p.Key,StringComparer.Ordinal).Select(p=>$"{p.Key} × {p.Value}");  // ↳ Meldet die tatsächlich vorhandenen Saatportionen der Testkopie.
            var jobs=a.S.People.SelectMany(actor=>actor.Jobs.Select(job=>$"{actor.Id}/{job.Tool}")).GroupBy(x=>x).Select(g=>$"{g.Key} × {g.Count()}");  // ↳ Zeigt Auftrag und Person einschließlich der Marktübergabe.
            string ListOf(IEnumerable<string> rows)=>string.Join(", ",rows.DefaultIfEmpty("keine"));  // ↳ Leere Listen sind ebenfalls eine überprüfbare Beobachtung.
            Console.WriteLine(FormattableString.Invariant($"Testhof {title} · Beobachtung · Startwert {a.S.Seed} · Tag {a.F.Day} · Spielminute {a.F.Minutes:R} · Kasse {a.F.Money:0.00} € · Beete {a.F.Tiles.Count} · Saat {ListOf(seeds)} · Ware {ListOf(stock)} · Aufträge {ListOf(jobs)}"));  // ↳ Gibt Zeit und Geld ohne betriebssystemabhängige Rundung der Spielminute aus.
            Console.WriteLine($"Testhof {title} · Erwartung · {expected}");  // ↳ Der Sollwert steht vor beiden Versuchen fest.
            string observed=inspect(a);  // ↳ Ermittelt die erste Beobachtung über die tatsächlichen Befehle und Abfragen.
            Check(inspect(b)==observed&&Pack(a).SequenceEqual(Pack(b)),title+" · Abweichung bei Wiederholung");  // ↳ Auch die Buchungen und der weitere Hofzustand müssen übereinstimmen.
            Console.WriteLine($"Testhof {title} · Automatisches Ergebnis · {observed} · beide Fortsetzungen identisch");  // ↳ Ein einzelner erfolgreicher Durchlauf genügt nicht.
        }  // ↳ Die Originalkopie bleibt von allen fortgesetzten Arbeiten unberührt.
        Repeat("Erstverkauf",first,"Ein Marktgang übergibt das erste Stück und bucht den angebotenen Betrag einmal.",v=>{  // ↳ Der erste Hof kommt direkt aus der in diesem Test angebauten Radieschenernte.
            var lot=v.S.Lots.Single();decimal cash=v.F.Money;  // ↳ Hält die echte Charge vor dem Verkauf fest.
            var offer=v.Offer(v.Market.Id,lot.K,lot.Q,1)??throw new InvalidOperationException("Erstes Angebot fehlt");  // ↳ Verwendet den Preis der tatsächlich verfügbaren Güte.
            Require(v.Ship(offer));Drain(v);  // ↳ Die Figur liefert die Ware persönlich ab.
            Check(v.HasSold&&v.Stock==0&&v.F.Money==cash+offer.Price,"Erster Verkauf und Kassenstand");  // ↳ Ohne Übergabe oder bei doppelter Zahlung schlägt die Probe fehl.
            return $"Erlös {Euro.Show(v.F.Money-cash)}, Rest {v.Stock} Stück";  // ↳ Meldet den gebuchten Erlös statt nur die Vorschau.
        });  // ↳ Ende des Erstverkaufs.
        var shortage=Valley.Create(263);  // ↳ Auf acht Quadratmetern reicht eine einzelne Portion nicht aus.
        Require(shortage.PrepareBeds([new(0,0),new(4,0),new(4,2),new(0,2)],PlotStyle.Polygon));Drain(shortage);  // ↳ Erstellt die reale Fläche einschließlich des gespeicherten Umrisses.
        foreach(string key in shortage.F.Seeds.Keys.ToArray())shortage.F.Seeds[key]=key=="radish"?1:0;  // ↳ Kein alternativer Vorrat verdeckt den Mangel.
        Repeat("Saatmangel",shortage,"8 m², zwei Portionen nötig, eine verfügbar, keine Abbuchung.",v=>{  // ↳ Prüft die tatsächliche Aussaat unabhängig von der Formulierung des Hinweises.
            var tile=v.F.Tiles.Single();var before=Pack(v);  // ↳ Die Fläche muss sich nach dem Laden aus dem Beet ergeben.
            int need=Planting.For(Valley.Content.Goods["radish"],0).On(tile.SquareMetres).Portions;  // ↳ Verwendet Normaldichte und die ganze Beetfläche.
            var order=v.Order("sow",v.By(tile.Id)!.At,"radish",0);  // ↳ Versucht eine Bestellung auf dem vorgesehenen Beet.
            Check(tile.SquareMetres==8&&need==2&&!order.Ok&&v.FreeSeed("radish")==1&&before.SequenceEqual(Pack(v)),"Saatmangel ohne Auftrag oder Verbrauch");  // ↳ Die einzelne Portion bleibt auch ohne Reservierung frei.
            return $"Bedarf {need}, frei {v.FreeSeed("radish")} · {order.Message}";  // ↳ Die tatsächliche Ablehnung erscheint im Protokoll.
        });  // ↳ Ende der Saatprobe.
        Repeat("Kreuzung",BreedingTests.HintFarm(),"Drei gleich gute Beete, vier Stück frei, zwei nur bei Aufgabe der Kreuzung.",v=>{  // ↳ Der gemeinsame Hof steht auch für den ausführlichen Zuchtvergleich bereit.
            var dam=v.F.Tiles.Single(t=>v.PollenOf(t)!=null);var quote=v.DealQuote("pea",DealCycle.Standard,grade:0);  // ↳ Fragt nach demselben Bestand vor jeder Vertragszusage.
            Check(quote is {Ok:true,Growing:4,Crossed:2}&&v.Game.HarvestUnits(dam)==2,"Vertrag ohne Aufgabe der Kreuzung");  // ↳ Prüft den Mengenunterschied am wirklichen Angebot.
            return $"Beet {dam.Id}, freie Ernte {quote.Growing}, bedingt {quote.Crossed}";  // ↳ Hält die entscheidende Beetnummer für den Nachlauf fest.
        });  // ↳ Ende der Kreuzungsprobe.
        var cold=Valley.Create(263);cold.F.Money=520;  // ↳ Ermöglicht den Kauf der Anlage auf einer gesonderten Testkopie.
        Require(cold.Build("shed",new(4,3)));Drain(cold);int depot=cold.At(new(4,3))!.Id;  // ↳ Ein echtes Lager erhält seine eigene Nummer.
        Require(cold.Install(depot));Drain(cold);Require(cold.ConfigureCold(depot,2,200));Drain(cold);  // ↳ Die Kühlstufe gilt bereits vor dem Einlagern.
        cold.F.Bag["apple"][1]+=3;  // ↳ Drei Äpfel derselben Güte stammen aus einer einzigen Ernte.
        cold.S.Lots.Add(new(cold.F.Next++,"apple",1,3,cold.F.Day,cold.F.Day+Valley.ShelfLife("apple")-1));  // ↳ Dieselbe Charge wie in der Ausgangsprobe erhält die reguläre Verfallsfrist.
        Require(cold.Send(cold.PlanFreight(new(0,depot,3))));Drain(cold);  // ↳ Transportiert die Testäpfel vom Haus in die Kühlung.
        Repeat("Kühllager",cold,"Drei gekühlte Äpfel, kein Marktangebot am Haus, direkter Dorfweg möglich.",v=>{  // ↳ Unterscheidet freien Bestand vom Bestand am Verkaufsort.
            var trip=v.PlanFreight(new(depot,Valley.Village,3));  // ↳ Der Startpunkt ist die tatsächliche Kühlzelle.
            Check(v.Stored(depot)==3&&v.FreeForSale("apple",1)==0&&v.Offer(v.Market.Id,"apple",1,3)==null&&trip.CanStart&&trip.Count==3,"Kühlware direkt ins Dorf");  // ↳ Keine doppelte Verfügbarkeit am Haus.
            return $"Kühlzelle {depot} mit {v.Stored(depot)} Stück, am Haus {v.FreeForSale("apple",1)}, Dorfrunde {trip.Count}";  // ↳ Die Vorschau bewirkt keine Fahrt.
        });  // ↳ Ende der Lagerprobe.
        var night=ValleyStore.Decode(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"Fixtures","Ernte0207.bloomtal")));  // ↳ Verwendet die bewährte historische Testernte der Mitternachtsprüfung.
        Require(night.Hire());night.F.Minutes=1439;var item=night.S.Lots.Single();  // ↳ Beginnt die Fahrt eine Spielminute vor dem Tageswechsel.
        var price=night.Offer(night.Market.Id,item.K,item.Q,1,true)??throw new InvalidOperationException("Markthilfe ohne Angebot");  // ↳ Der bestätigte Preis des alten Tages bleibt verbindlich.
        Require(night.Ship(price));  // ↳ Speichert die Zusage vor der ersten Bewegung der Markthilfe.
        Repeat("Übergabe um Mitternacht",night,$"Bei Tageswechsel noch keine Zahlung, danach genau {Euro.Show(price.Price)}.",v=>{  // ↳ Erst die Übergabe erlaubt die Gutschrift.
            decimal cash=v.F.Money;int day=v.F.Day;v.Advance(1/Valley.ClockRate);  // ↳ Rückt exakt bis Mitternacht vor.
            Check(v.F.Day==day+1&&v.F.Minutes==0&&v.Selling&&v.F.Money==cash,"Keine vorzeitige Zahlung");  // ↳ Die Lieferung bleibt auch ohne die alte Tagesschicht aktiv.
            v.Advance(200/Valley.ClockRate);  // ↳ Gibt der Markthilfe Zeit zur Übergabe und Heimkehr.
            Check(!v.Selling&&v.Stock==0&&v.F.Money==cash+price.Price&&v.F.Log.Gain==price.Price,"Ein gebundener Erlös nach Mitternacht");  // ↳ Kasse und Tagesbuch weisen denselben einmaligen Betrag aus.
            return $"Tag {v.F.Day}, Gutschrift {Euro.Show(v.F.Money-cash)}, Rest {v.Stock} Stück";  // ↳ Nennt den Tag der wirklichen Buchung.
        });  // ↳ Ende der Nachtfahrt.
        var large=Valley.Create(263);  // ↳ Dieselbe große Fläche wie im bestehenden Routenvergleich.
        for(int z=0;z<=10;z+=2)for(int x=-10;x<=8;x+=2)Require(large.Order("hoe",new(x,z)));  // ↳ Legt 60 getrennte Arbeitsziele an.
        for(int i=0;i<12000&&large.Busy;i++)large.Advance(.1);  // ↳ Auch der letzte Auftrag wird vor der Aussaat vollständig ausgeführt.
        Check(!large.Busy&&large.F.Tiles.Count==60,"Großer Betrieb mit 60 vorbereiteten Beeten");  // ↳ Eine bloße Vorschau erfüllt den Testaufbau nicht.
        large.F.Seeds["radish"]=60;Require(large.Area("sow",new(-10,0),new(9,11),"radish"));  // ↳ Der Testvorrat reicht genau für die vorgemerkte Fläche.
        Repeat("Großer Betrieb",large,"60 Beete mit je einer reservierten Saatportion, nach Ausführung kein Rest.",v=>{  // ↳ Prüft die lange Auftragsfolge vor und nach ihrer Ausführung.
            Check(v.Player.Jobs.Count==60&&v.FreeSeed("radish")==0,"Reservierung für 60 Aussaaten");  // ↳ Kein Auftrag darf denselben Bestand nochmals beanspruchen.
            for(int i=0;i<12000&&v.Busy;i++)v.Advance(.1);  // ↳ Führt die Aufträge über die normalen Wege und Arbeitszeiten fort.
            int planted=v.F.Tiles.Count(t=>t.Crop=="radish");  // ↳ Gezählt werden nur tatsächlich bestellte Beete.
            Check(!v.Busy&&planted==60&&v.F.Seeds["radish"]==0,"Vollständige Aussaat auf dem großen Hof");  // ↳ Verbrauch und Anzahl der Beete müssen übereinstimmen.
            return $"Bestellt {planted}, freie Saat {v.FreeSeed("radish")}, offene Aufträge {v.Player.Jobs.Count}";  // ↳ Auch das Ende der langen Folge ist erkennbar.
        });  // ↳ Ende des großen Betriebs.
        Console.WriteLine("OK SECHS HÖFE · Erstverkauf, Saatmangel, Kreuzung, Kühllager, Übergabe um Mitternacht und großer Betrieb · zweimal aus Testkopien · Hardwareprüfung offen");  // ↳ Die Speicherprobe ist kein Nachweis für eine bestimmte Hardware.
    }  // ↳ Ende der sechs Ausgangshöfe.

    public static void Run()  // ↳ Definiert die Aktion Run
    {  // ↳ Beginn von Run
        foreach (uint seed in new uint[] { 0, 1, 63, 986531, 2147483648, uint.MaxValue })  // ↳ Verarbeitet jedes seed aus new uint[] { 0, 1, 63, 986531, 2147483648,…
        {  // ↳ Beginn von Schleife über new uint[] { 0, 1, 63,…
            var tal = Valley.Create(seed, "João", true);  // ↳ Initialisiert tal mit Valley.Create(seed, "João", true)
            tal.Advance(6.375);  // ↳ Rückt die Simulation um 6.375 vor
            Check(Resume(tal).S.Seed == seed, "Welt und Dorfverkehr");  // ↳ Prüft „Welt und Dorfverkehr“
        }  // ↳ Ende von Schleife über new uint[] { 0, 1, 63,…
        var g = Valley.Create(273, "Amélie");  // ↳ Initialisiert g mit Valley.Create(273, "Amélie")
        byte[] start = Pack(g);  // ↳ Initialisiert start mit Pack(g)
        var broken = start.ToArray();  // ↳ Initialisiert broken mit ein Array aus start
        broken[17] ^= 0x55;  // ↳ Aktualisiert broken[17] über ^= mit 0x55
        Reject(() => ValleyStore.Decode(broken));  // ↳ Ruft Reject auf
        Reject(() => ValleyStore.Decode(start[..^1]));  // ↳ Ruft Reject auf
        Reject(() => ValleyStore.Decode([]));  // ↳ Ruft Reject auf
        Reject(() => ValleyStore.Decode([.. start, 0]));  // ↳ Ruft Reject auf
        Refuse(g, c => c.S.Version++);  // ↳ Ruft Refuse auf
        Refuse(g, c => c.S.Seed++);  // ↳ Ruft Refuse auf
        Refuse(g, c => c.S.Land[0] = c.S.Land[1]);  // ↳ Ruft Refuse auf
        Refuse(g, c => c.S.People[2].Id = 3);  // ↳ Ruft Refuse auf
        Refuse(g, c => c.Player.At = c.Well.At);  // ↳ Ruft Refuse auf
        Refuse(g, c => c.Player.Alpha = double.NaN);  // ↳ Ruft Refuse auf
        Refuse(g, c => c.Player.Next = c.Market.Door);  // ↳ Ruft Refuse auf
        Refuse(g, c => c.F.Seeds["radish"] = -1);  // ↳ Ruft Refuse auf
        Refuse(g, c => c.F.Bag["radish"][1]++);  // ↳ Ruft Refuse auf
        Refuse(g, c => c.S.Sites.Add(new Site(c.F.Next++, "shed", c.Well.At, 0, 0)));  // ↳ Ruft Refuse auf

        var field = new Cell(2, 1);  // ↳ Initialisiert field mit ein neues Objekt vom Typ Cell
        Check(g.Order("hoe", field).Ok, "Beet vormerken");  // ↳ Prüft „Beet vormerken“
        g.Advance(.375);  // ↳ Rückt die Simulation um .375 vor
        Check(g.Player.Next != null && g.Player.Alpha > 0 && g.Player.Road.Count > 0, "Auf dem Weg");  // ↳ Prüft „Auf dem Weg“
        Refuse(g, c => c.Player.Road.Enqueue(c.Home.At));  // ↳ Ruft Refuse auf
        var continued = Resume(g);  // ↳ Initialisiert continued mit Resume(g)
        Drain(g);  // ↳ Ruft Drain mit g auf
        Drain(continued);  // ↳ Ruft Drain mit continued auf
        Check(Pack(g).SequenceEqual(Pack(continued)), "Gleiche Route und gleiche Dauer");  // ↳ Prüft „Gleiche Route und gleiche Dauer“
        Check(g.Order("sow", field, "radish").Ok, "Aussaat vormerken");  // ↳ Prüft „Aussaat vormerken“
        g.Advance(.2);  // ↳ Rückt die Simulation um .2 vor
        Refuse(g, c => c.F.Seeds["radish"] = 0);  // ↳ Ruft Refuse auf
        Refuse(g, c => c.Player.Jobs[0] = c.Player.Jobs[0] with { Tool = "foreign" });  // ↳ Ruft Refuse auf
        g = Resume(g);  // ↳ Setzt g auf Resume(g)
        Drain(g);  // ↳ Ruft Drain mit g auf
        Check(g.Order("water", field).Ok, "Gießen vormerken");  // ↳ Prüft „Gießen vormerken“
        g.Advance(.5);  // ↳ Rückt die Simulation um .5 vor
        Check(g.Player.Jobs[0].Tool == "fill", "Brunnenweg");  // ↳ Prüft „Brunnenweg“
        g = Resume(g);  // ↳ Setzt g auf Resume(g)
        Drain(g);  // ↳ Ruft Drain mit g auf
        Check(g.Finish().Ok && g.Finish().Ok && g.F.Tiles.Single().Ready, "Radieschen reif");  // ↳ Prüft „Radieschen reif“
        Check(g.Order("harvest", field).Ok, "Ernte");  // ↳ Prüft „Ernte“
        Drain(g);  // ↳ Ruft Drain mit g auf
        SixFarms(g);  // ↳ Nutzt die erste echte Ernte als Ausgangspunkt für die sechs unabhängigen Speicherproben.
        var lot = g.S.Lots.Single();  // ↳ Initialisiert lot mit den eindeutigen Treffer aus g.S.Lots
        Refuse(g, c => c.S.Lots[0] = lot with { Until = lot.Until + 1 });  // ↳ Ruft Refuse auf
        Refuse(g, c => c.S.Lots[0] = lot with { N = lot.N + 1 });  // ↳ Ruft Refuse auf
        Refuse(g, c => c.S.Lots[0] = lot with { Id = c.Home.Id });  // ↳ Ruft Refuse auf

        foreach (bool staff in new[] { false, true })  // ↳ Verarbeitet jedes staff aus new[] { false, true }
        {  // ↳ Beginn von Schleife über new[] { false, true }
            var shop = Resume(g);  // ↳ Initialisiert shop mit Resume(g)
            if (staff) Check(shop.Hire().Ok, "Markthilfe");  // ↳ Prüft „Markthilfe“, falls staff
            var offer = shop.Offer(shop.Market.Id, lot.K, lot.Q, 1, staff)!;  // ↳ Initialisiert offer mit shop.Offer(shop.Market.Id, lot.K, lot.Q, 1…
            decimal cash = shop.F.Money, wallet = shop.S.People[offer.Buyer].Wallet;  // ↳ Legt cash, wallet vom Typ decimal an
            Check(shop.Ship(offer).Ok, "Waren vormerken");  // ↳ Prüft „Waren vormerken“
            shop.Advance(.15);  // ↳ Rückt die Simulation um .15 vor
            Refuse(shop, c => c.S.People[offer.Buyer].Jobs.Clear());  // ↳ Ruft Refuse auf
            Refuse(shop, c => c.S.People[offer.Buyer].Wallet = 0);  // ↳ Ruft Refuse auf
            Refuse(shop, c => {  // ↳ Ruft Refuse auf
                var j = (staff ? c.Helper : c.Player).Jobs;  // ↳ Initialisiert j mit (staff ? c.Helper : c.Player).Jobs
                j[0] = j[0] with { Units = lot.N + 1 };  // ↳ Setzt j[0] auf eine Kopie von j[0] mit angepassten Werten
            });  // ↳ Ende von anonyme Funktion
            Refuse(shop, c => {  // ↳ Ruft Refuse auf
                var j=(staff ? c.Helper : c.Player).Jobs;  // ↳ Initialisiert j mit (staff ? c.Helper : c.Player).Jobs
                j.Add(j[0] with {});  // ↳ Ergänzt j[0] with {} in j
            });  // ↳ Ende von anonyme Funktion
            Refuse(shop, c => (staff ? c.Helper : c.Player).Dispatch![0] = -1);  // ↳ Ruft Refuse auf
            Refuse(shop, c => {  // ↳ Ruft Refuse auf
                var customer=c.S.People[offer.Buyer];  // ↳ Initialisiert customer mit c.S.People[offer.Buyer]
                customer.Jobs.Add(customer.Jobs[0]);  // ↳ Ergänzt customer.Jobs[0] in customer.Jobs
            });  // ↳ Ende von anonyme Funktion
            var stop = Resume(shop);  // ↳ Initialisiert stop mit Resume(shop)
            stop.Cancel(staff);  // ↳ Ruft stop.Cancel mit staff auf
            stop = Resume(stop);  // ↳ Setzt stop auf Resume(stop)
            Drain(stop);  // ↳ Ruft Drain mit stop auf
            Check(stop.Stock == g.Stock && stop.F.Money == cash && stop.Reserved == 0, "Abbruch mitten im Schritt");  // ↳ Prüft „Abbruch mitten im Schritt“
            var loaded = Resume(shop);  // ↳ Initialisiert loaded mit Resume(shop)
            Drain(shop);  // ↳ Ruft Drain mit shop auf
            Drain(loaded);  // ↳ Ruft Drain mit loaded auf
            Check(Pack(shop).SequenceEqual(Pack(loaded)), "Marktweg ohne Abweichung");  // ↳ Prüft „Marktweg ohne Abweichung“
            loaded = Resume(loaded);  // ↳ Setzt loaded auf Resume(loaded)
            loaded.Advance(5);  // ↳ Rückt die Simulation um 5 vor
            Check(loaded.Stock == g.Stock - 1 && loaded.F.Money == cash + offer.Price &&  // ↳ Prüft „Einmalige Übergabe“
                loaded.S.People[offer.Buyer].Wallet == wallet - offer.Price && !loaded.Selling, "Einmalige Übergabe");  // ↳ Verknüpft die Teilausdrücke mit ==
        }  // ↳ Ende von Schleife über new[] { false, true }

        string root = Path.Combine(Path.GetTempPath(), "Bloom Tal " + Guid.NewGuid().ToString("N"));  // ↳ Initialisiert root mit Path.Combine(Path.GetTempPath(), "Bloom…
        var store = new ValleyStore(root);  // ↳ Initialisiert store mit ein neues Objekt vom Typ ValleyStore
        try  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        {  // ↳ Beginn von geschützter Abschnitt
            InvalidSlot(() => store.Exists(-1));  // ↳ Ruft InvalidSlot mit () => store.Exists(-1) auf
            InvalidSlot(() => store.Save(4, g));  // ↳ Ruft InvalidSlot mit () => store.Save(4, g) auf
            InvalidSlot(() => store.Load(0));  // ↳ Ruft InvalidSlot mit () => store.Load(0) auf
            InvalidSlot(() => store.Delete(store.PreviewSlot(9)));  // ↳ Ruft InvalidSlot mit () => store.Delete(store.PreviewSlot(9)) auf
            for (int slot = 1; slot <= 3; slot++) store.Save(slot, g);  // ↳ Wiederholt den Schritt, solange slot <= 3
            string file = Path.Combine(root, "Tal-1.bloomtal");  // ↳ Initialisiert file mit Path.Combine(root, "Tal-1.bloomtal")
            byte[] expected = File.ReadAllBytes(file);  // ↳ Initialisiert expected mit File.ReadAllBytes(file)
            store.Save(1, Valley.Create(0));  // ↳ Speichert über store.Save
            Check(store.Load(1).S.Seed == 0 && !store.Recovered, "Aktueller Stand");  // ↳ Prüft „Aktueller Stand“
            File.WriteAllBytes(file, broken);  // ↳ Ruft File.WriteAllBytes auf
            var recovered = store.Load(1);  // ↳ Initialisiert recovered mit store.Load(1)
            Check(store.Recovered && Pack(recovered).SequenceEqual(expected), "Wiederherstellung");  // ↳ Prüft „Wiederherstellung“
            store.Save(1, Valley.Create(42));  // ↳ Speichert über store.Save
            Check(File.ReadAllBytes(file + ".bak").SequenceEqual(expected), "Intakte Kopie bewahrt");  // ↳ Prüft „Intakte Kopie bewahrt“
            File.Delete(file);  // ↳ Ruft File.Delete mit file auf
            Check(store.Exists(1) && store.Load(1).S.Seed == 273 && store.Recovered, "Kopie ohne Hauptdatei");  // ↳ Prüft „Kopie ohne Hauptdatei“
            File.WriteAllBytes(file, broken);  // ↳ Ruft File.WriteAllBytes auf
            File.WriteAllBytes(file + ".bak", broken);  // ↳ Ruft File.WriteAllBytes auf
            Reject(() => store.Load(1));  // ↳ Ruft Reject mit () => store.Load(1) auf
            Reject(() => store.Save(1, g));  // ↳ Ruft Reject mit () => store.Save(1, g) auf
            store.Delete(store.PreviewSlot(1));  // ↳ Löscht die gerade geprüfte Fassung von Platz 1.
            Check(!store.Exists(1) && !store.Recovered && store.Exists(2) && store.Exists(3), "Nur ein Platz gelöscht");  // ↳ Prüft „Nur ein Platz gelöscht“
            store.Delete(store.PreviewSlot(2));  // ↳ Löscht die gerade geprüfte Fassung von Platz 2.
            store.Delete(store.PreviewSlot(3));  // ↳ Löscht die gerade geprüfte Fassung von Platz 3.
            Check(!Directory.EnumerateFiles(root).Any(), "Keine Restdateien");  // ↳ Prüft „Keine Restdateien“
        }  // ↳ Ende von geschützter Abschnitt
        finally { Directory.Delete(root, true); }  // ↳ Führt die Abschlussarbeiten auch im Fehlerfall aus
    }  // ↳ Ende von Run
}  // ↳ Ende von StoreTests
