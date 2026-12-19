using static Tal.FarmFixtures;  // ↳ Verwendet die gemeinsamen Hofproben für Spielstände.
using Tal;  // ↳ Importiert Tal
static class VillageTests  // ↳ Definiert die Klasse VillageTests
{  // ↳ Beginn von VillageTests
    static void Check(bool ok,string detail){  // ↳ Definiert die Aktion Check
        if(!ok)throw new InvalidOperationException("Ortsprobe · "+detail);  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls !ok
    }  // ↳ Ende von Check
    internal static void VisitFrames(){  // ↳ BP-024.06 · Vergleicht echte Aufbrüche im Dorf bei gleichem Zeitfortschritt.
        static bool Near(double a,double b)=>Math.Abs(a-b)<1e-6;  // ↳ Verwendet dieselbe Rundungsgrenze wie die Bildratenprobe.
        var reference=Valley.Create(6);  // ↳ Bei diesem Hof fällt der Heimweg vom Markt unmittelbar nach Minute 450 an.
        double[] frames=[1,1d/15,1d/60];  // ↳ Prüft ganze Sekunden sowie zwei Bildraten gegen einen ungeteilten Aufruf.
        var farms=frames.Select(_=>Valley.Create(6)).ToArray();  // ↳ Die Höfe starten mit demselben Tagesplan.
        double elapsed=0;  // ↳ Alle Zeitangaben beziehen sich auf den unveränderten Start an Tag eins um sieben Uhr.
        foreach(double stop in new[]{30.25,31.25,35.25,600,1019.75,1020.25}){  // ↳ Erfasst Pause, Rückweg, Ankunft und beide Seiten der Mitternacht.
            reference.Advance(stop-elapsed);  // ↳ Der Vergleichshof erhält den gesamten Abschnitt auf einmal.
            var visitor=reference.S.People[2];  // ↳ Der erste Haushalt hat am Markt einen Weg von mehr als acht Metern hinter sich.
            if(stop==30.25)Check(visitor.Next==null&&visitor.Rest is >0 and <.5&&visitor.Metres>8&&!reference.Indoors(visitor),"Marktpause vor dem Heimweg");  // ↳ Der letzte Pausenanteil darf nicht verloren gehen.
            if(stop==31.25)Check(visitor.Next!=null&&visitor.Alpha>0&&visitor.Rest==0,"Heimweg begonnen");  // ↳ Eine zusätzliche Pause darf den Haushalt nicht festhalten.
            if(stop==35.25)Check(reference.Indoors(visitor),"Zu Hause angekommen");  // ↳ Schließt eine bloß stehen gebliebene Vergleichsfigur aus.
            for(int i=0;i<frames.Length;i++){  // ↳ Jeder Vergleich beginnt am selben vorausgehenden Kontrollpunkt.
                var v=farms[i];  // ↳ Die Höfe laufen ohne Rücksetzen bis über den Tageswechsel.
                for(double left=stop-elapsed;left>1e-9;){  // ↳ Begrenzt auch den letzten Bildschritt auf genau denselben Zeitpunkt.
                    double step=Math.Min(left,frames[i]);v.Advance(step);left-=step;  // ↳ Verwendet den normalen Spieleinstieg ohne Zeitkorrektur.
                }  // ↳ Ende dieses Zeitabschnitts.
                Check(v.F.Day==(stop<1020?1:2)&&Near(v.F.Minutes,(420+stop)%1440)&&Near(v.F.Played,stop),"Spielzeit oder Tageslänge verändert");  // ↳ Erwartet weiterhin eine Spielminute je Sekunde.
                foreach(var a in v.S.People.Skip(2)){  // ↳ Prüft alle vier Haushalte, auch wenn gerade niemand einkauft.
                    var b=reference.S.People[a.Id];  // ↳ Vergleicht denselben Haushalt zur selben Uhrzeit.
                    Check(a.At==b.At&&a.Next==b.Next&&Near(a.Alpha,b.Alpha)&&Near(a.Metres,b.Metres)&&Near(a.Rest,b.Rest)&&  // ↳ Position, zurückgelegter Weg und Ruhezeit müssen übereinstimmen.
                        a.Road.SequenceEqual(b.Road)&&a.Jobs.SequenceEqual(b.Jobs),$"Besuch {a.Id} nach {stop} s bei Schritt {frames[i]} s");  // ↳ Auch der verbleibende Weg muss gleich sein.
                }  // ↳ Ende des Haushaltsvergleichs.
                if(stop==30.25)farms[i]=Reload(v);  // ↳ Setzt einen unterbrochenen Aufenthalt nach dem Laden fort.
            }  // ↳ Ende der Bildschritte.
            elapsed=stop;  // ↳ Hält die bereits verstrichene Spielzeit fest.
        }  // ↳ Ende der sechs Kontrollpunkte.
        Console.WriteLine("OK DORFBESUCHE · vier Haushalte · Marktpause, Laden, Heimweg und Mitternacht bei ganzen Abschnitten, 1 s, 1/15 s und 1/60 s · gleiche Wege und Ruhezeiten");  // ↳ Nennt die tatsächlich geprüften Spielzustände.
    }  // ↳ Ende der Bildratenprobe für Dorfbesuche.
    public static void Run(){  // ↳ Definiert die Aktion Run
        VisitFrames();  // ↳ Sichert die Besuchszeiten auch in der vollständigen Ortsprobe.
        byte[] previous=File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"Fixtures","Markt0209.bloomtal"));  // ↳ Initialisiert previous mit File.ReadAllBytes(Path.Combine(AppContext…
        var old=ValleyStore.Decode(previous);  // ↳ Initialisiert old mit ValleyStore.Decode(previous)
        Check(old.S.VillageEdition==0&&old.Selling&&old.F.Money==32&&old.S.Sites.All(b=>b.Kind is not ("border" or "lantern")),"Ortsstand aus 0.2.0.9");  // ↳ Prüft „Ortsstand aus 0.2.0.9“
        int number=old.F.Next;  // ↳ Initialisiert number mit old.F.Next
        var doors=old.S.Sites.Select(s=>(s.Id,s.Door)).ToArray();  // ↳ Initialisiert doors mit ein Array aus old.S.Sites.Select(s=>(s.Id,s.Door))
        old.Advance(90);  // ↳ Rückt die Simulation um 90 vor
        var again=Reload(old);  // ↳ Initialisiert again mit Reload(old)
        Check(again.F.Money==43.26m&&again.Stock==0&&!again.Selling&&again.F.Next==number&&  // ↳ Prüft „Alte Übergabe und Objektkennungen“
              again.S.Sites.Select(s=>(s.Id,s.Door)).SequenceEqual(doors),"Alte Übergabe und Objektkennungen");  // ↳ Ruft SequenceEqual mit doors auf
        Console.WriteLine("OK Dorfbestand · Markt0209.bloomtal aus 0.2.0.9, laufende Abholung, 32,00 auf 43,26 EUR, alter Grundriss und IDs");  // ↳ Gibt "OK Dorfbestand · Markt0209… aus
        var models=new HashSet<int>();  // ↳ Initialisiert models mit ein neues Objekt vom Typ HashSet<int>
        var plots=new HashSet<int>();  // ↳ Initialisiert plots mit ein neues Objekt vom Typ HashSet<int>
        var orientations=new HashSet<int>();  // ↳ Initialisiert orientations mit ein neues Objekt vom Typ HashSet<int>
        for(uint seed=1;seed<=128;seed++){  // ↳ Wiederholt den Schritt, solange seed<=128
            var v=Valley.Create(seed);  // ↳ Initialisiert v mit Valley.Create(seed)
            var houses=v.S.Sites.Where(b=>b.Kind is "hut" or "house" or "inn").ToArray();  // ↳ Initialisiert houses mit ein Array aus v.S.Sites.Where(b=>b.Kind is "hut" or…
            var looks=houses.Select(v.AddressOf).ToArray();  // ↳ Initialisiert looks mit ein Array aus houses.Select(v.AddressOf)
            Check(looks.Length==5&&looks.DistinctBy(x=>x.Form).Count()==5&&looks.DistinctBy(x=>x.Street).Count()==5,"Hausmix");  // ↳ Prüft „Hausmix“
            Check(looks.Single(x=>x.Form==HouseForm.New).Year>=2019&&v.AddressOf(v.Home).Year<1970,"Baujahre");  // ↳ Prüft „Baujahre“
            Check(v.S.Sites.Count(x=>x.Owner==0)==2&&v.F.Money==32&&v.S.People.Count==6,"Handstart");  // ↳ Prüft „Handstart“
            foreach(var l in looks)models.Add(l.ModelKey);  // ↳ Verarbeitet jedes l aus looks
            plots.Add(houses.Single(x=>v.AddressOf(x).Form==HouseForm.New).Owner);  // ↳ Ergänzt houses.Single(x=>v.AddressOf(x)… in plots
            orientations.Add(v.Market.Dir);  // ↳ Ergänzt v.Market.Dir in orientations
            Check(v.S.Sites.Count(x=>x.Kind=="lantern"&&x.Owner==1)==3&&v.S.Sites.Where(x=>x.Kind=="border").All(x=>v.Land(x.At)?.Owner==1&&!v.Map.Free(x.At)),"Gemeindeland und Hindernisse");  // ↳ Prüft „Gemeindeland und Hindernisse“
            v.F.Minutes=704;  // ↳ Setzt v.F.Minutes auf 704
            v.Advance(58/Valley.ClockRate);  // ↳ Rückt die Simulation um 58/Valley.ClockRate vor
            Check(v.Buyers.Select(a=>a.At).Distinct().Count()==4,"Getrennte Treffpunkte");  // ↳ Prüft „Getrennte Treffpunkte“
            Check(v.Buyers.All(a=>v.Companion(a) is {} p&&v.Companion(p)==a),"Gegenseitige Begrüßung");  // ↳ Prüft „Gegenseitige Begrüßung“
            Check(v.Buyers.All(a=>v.At(a.At) is {Kind:"path",Owner:1}&&v.Whereabouts(a)=="Am Gasthof"),"Vier Gäste "+seed+" "+string.Join(",",v.Buyers.Select(v.Whereabouts)));  // ↳ Prüft v.Buyers.All(a=>v.At(a.At) is…
            if(seed%8==0){  // ↳ Führt den Zweig aus, wenn seed%8==0
                var copy=Reload(v);  // ↳ Initialisiert copy mit Reload(v)
                Check(houses.Select(copy.AddressOf).SequenceEqual(looks),"Beständigkeit");  // ↳ Prüft „Beständigkeit“
            }  // ↳ Ende von Bedingung seed%8==0
        }  // ↳ Ende von Zählschleife
        var invalid=Valley.Create(88);  // ↳ Initialisiert invalid mit Valley.Create(88)
        invalid.S.VillageEdition=2;  // ↳ Setzt invalid.S.VillageEdition auf 2
        try{ValleyStore.Encode(invalid);Check(false,"Nicht unterstützte Ortsversion akzeptiert");}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        catch(InvalidDataException){}  // ↳ Behandelt InvalidDataException
        invalid.S.VillageEdition=1;  // ↳ Setzt invalid.S.VillageEdition auf 1
        invalid.S.Sites.RemoveAll(site=>site.Kind=="border");  // ↳ Ruft invalid.S.Sites.RemoveAll auf
        try{ValleyStore.Encode(invalid);Check(false,"Unvollständige Gemeinde akzeptiert");}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        catch(InvalidDataException){}  // ↳ Behandelt InvalidDataException
        Check(orientations.Count==4&&models.Count==25&&plots.Count==3,"Drehungen, Neubau und Farbstellungen");  // ↳ Prüft „Drehungen, Neubau und Farbstellungen“
        Console.WriteLine("OK Ortsbild · 128 Seeds, 25 Hausvarianten, fünf Adressen, vier Drehungen, unveränderter Handstart und Ladeprobe");  // ↳ Gibt "OK Ortsbild · 128 Seeds, 25… aus
        var calm=Valley.Create(263);  // ↳ Initialisiert calm mit Valley.Create(263)
        calm.F.Minutes=1035;  // ↳ Setzt calm.F.Minutes auf 1035
        var rain=Reload(calm);  // ↳ Initialisiert rain mit Reload(calm)
        rain.F.Weather="rain";calm.F.Weather="sun";  // ↳ Setzt rain.F.Weather auf "rain"
        rain.Advance(22);calm.Advance(22);  // ↳ Rückt die Simulation um 22 vor
        Check(rain.Buyers.All(rain.Indoors)&&calm.Buyers.Any(x=>x.Metres>0),"Regen verkürzt Wege");  // ↳ Prüft „Regen verkürzt Wege“
        calm.F.Minutes=1207;  // ↳ Setzt calm.F.Minutes auf 1207
        calm.Advance(20);  // ↳ Rückt die Simulation um 20 vor
        Check(calm.Buyers.All(calm.Indoors)&&calm.Buyers.All(calm.WindowsLit),"Heimkehr vor der Nacht");  // ↳ Prüft „Heimkehr vor der Nacht“
        double walks=calm.Buyers.Sum(a=>a.Metres);  // ↳ Initialisiert walks mit die Summe für calm.Buyers
        // Past midnight to 00:07, the same game time for any day length.
        calm.Advance((1447-calm.F.Minutes)/Valley.ClockRate);  // ↳ Rückt die Simulation um (1447-calm.F.Minutes)/Valley… vor
        Check(calm.F.Day==2&&calm.Buyers.All(calm.Indoors)&&!calm.Buyers.Any(calm.WindowsLit)&&  // ↳ Prüft „Schlaf über Mitternacht“
              walks==calm.Buyers.Sum(a=>a.Metres),"Schlaf über Mitternacht");  // ↳ Verknüpft die Teilausdrücke mit ==
        var run=Valley.Create(263);  // ↳ Initialisiert run mit Valley.Create(263)
        run.F.Minutes=734;  // ↳ Setzt run.F.Minutes auf 734
        run.Advance(4.4);  // ↳ Rückt die Simulation um 4.4 vor
        var guest=run.Buyers.First(x=>x.Next!=null);  // ↳ Initialisiert guest mit run.Buyers.First(x=>x.Next!=null)
        int buyer=guest.Id;  // ↳ Initialisiert buyer mit guest.Id
        var resume=Reload(run);  // ↳ Initialisiert resume mit Reload(run)
        run.Advance(13);resume.Advance(13);  // ↳ Rückt die Simulation um 13 vor
        Check(ValleyStore.Encode(run).SequenceEqual(ValleyStore.Encode(resume)),"Laden im Gehen");  // ↳ Prüft „Laden im Gehen“
        var shop=Valley.Create(263);  // ↳ Initialisiert shop mit Valley.Create(263)
        shop.F.Minutes=734;  // ↳ Setzt shop.F.Minutes auf 734
        shop.F.House["radish"][0]++;  // ↳ Erhöht shop.F.House["radish"][0] um eins
        shop.S.Lots.Add(new(shop.F.Next++,"radish",0,1,shop.F.Day,shop.F.Day+Valley.ShelfLife("radish")-1));  // ↳ Ergänzt new(shop.F.Next++,"radish",0,1… in shop.S.Lots
        foreach(var b in shop.Buyers)b.Wallet=b.Id==buyer?180m:100m;  // ↳ Verarbeitet jedes b aus shop.Buyers
        shop.Advance(4.4);  // ↳ Rückt die Simulation um 4.4 vor
        var offer=shop.Offer(shop.Market.Id,"radish",0,1)!;  // ↳ Initialisiert offer mit shop.Offer(shop.Market.Id,"radish",0,1)!
        Check(offer.Buyer==buyer&&shop.S.People[buyer].Next!=null&&shop.Ship(offer).Ok,"Verkauf unterbricht Besuch");  // ↳ Prüft „Verkauf unterbricht Besuch“
        shop=Reload(shop);  // ↳ Setzt shop auf Reload(shop)
        Check(shop.Whereabouts(shop.S.People[buyer])=="Zur Abholung","Abholweg nach Laden");  // ↳ Prüft „Abholweg nach Laden“
        for(int i=0;i<1100&&shop.Busy;i++)shop.Advance(.05);  // ↳ Wiederholt den Schritt, solange i<1100&&shop.Busy
        var shopper=shop.S.People[buyer];  // ↳ Initialisiert shopper mit shop.S.People[buyer]
        Check(shopper.Shopping is {K:"radish",Units:1}&&shop.Whereabouts(shopper)=="Mit Einkauf heim","Sichtbare Übergabe");  // ↳ Prüft „Sichtbare Übergabe“
        shop=Reload(shop);  // ↳ Setzt shop auf Reload(shop)
        Check(shop.S.People[buyer].Shopping==shopper.Shopping,"Beleg beim Laden");  // ↳ Prüft „Beleg beim Laden“
        var tampered=Reload(shop);  // ↳ Initialisiert tampered mit Reload(shop)
        tampered.S.People[buyer].Shopping=new("radish",-1);  // ↳ Setzt tampered.S.People[buyer]… auf eine neue Instanz mit ("radish",-1)
        try{ValleyStore.Encode(tampered);Check(false,"Ungültiger Beleg");}catch(InvalidDataException){}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        shop.Advance(52);  // ↳ Rückt die Simulation um 52 vor
        Check(!shop.Busy&&shop.Stock==0&&shop.S.People[buyer].Wallet==180m-offer.Price&&shop.F.Money==32m+offer.Price&&  // ↳ Prüft „Genau eine Zahlung“
            shop.S.People[buyer].Visits==1,"Genau eine Zahlung");  // ↳ Verknüpft die Teilausdrücke mit ==
        shop.Advance(30);  // ↳ Rückt die Simulation um 30 vor
        Check(shop.Indoors(shop.S.People[buyer])&&shop.S.People[buyer].Shopping==null,"Rückkehr in den Tagesablauf");  // ↳ Prüft „Rückkehr in den Tagesablauf“
        Console.WriteLine("OK Tageswege · Regen, Heimkehr, Fenster, Nacht, Laden unterwegs, Marktübergabe und genau eine Zahlung");  // ↳ Gibt "OK Tageswege · Regen, Heimkehr,… aus
    }  // ↳ Ende von Run
}  // ↳ Ende von VillageTests
