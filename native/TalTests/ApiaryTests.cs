using static Tal.FarmFixtures;  // ↳ Neuladen über das echte Speicherformat.
using Tal;  // ↳ Spielkern des Tals mit Bienenstand und Imkerei.
using Bloom;  // ↳ Gemeinsame Ergebnisse, Waren und Katalog.

// Proben der Imkerei (BP-052.01, Honig und Wachs aus BP-054.01). Sie prüfen Bau, Kauf, Durchsicht, Ernte, Futter,
// Abgabe und Rückbau, die gemeinsame Tracht und die Bestäubung, Winter und Hunger, Kasse, Zeit und Platz, die Prüfung
// des Spielstands, die Katalogkarten, Kerzen aus eigenem Wachs und ein ganzes Jahr mit einem Volk. Einzeln mit
// `Tal.Tests --imkerei`.
static class ApiaryTests  // ↳ Alle Kernproben der Imkerei.
{  // ↳ Beginn von ApiaryTests
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Imkereiprobe · "+detail);}  // ↳ Jeder Verstoß beendet den Lauf mit Fundstelle.
    static void Do(Result r)=>Check(r.Ok,r.Message);  // ↳ Erwartete Zusage, sonst die Absage als Befund.
    static void Done(Valley v){  // ↳ Spielt laufende Arbeiten und Wege zu Ende.
        for(int i=0;v.Busy||v.Player.Next!=null||v.Helper.Next!=null;i++){Check(i<3000,"Arbeit hängt");v.Advance(.5/Valley.ClockRate);}  // ↳ Höchstens 1 500 Spielminuten in halben Minuten.
    }  // ↳ Ende von Done
    static void Work(Valley v,int id,string tool){Do(v.Beekeeping(id,tool));Done(v);}  // ↳ Arbeit vormerken und mit Heimweg abschließen.
    static void Reject(Valley v,string what){  // ↳ Ein manipulierter Stand darf nicht gespeichert werden.
        try{ValleyStore.Encode(v);}catch(InvalidDataException){return;}  // ↳ Die Spielstandprüfung lehnt ab.
        throw new InvalidOperationException("Imkereiprobe · ungültiger Stand gespeichert · "+what);  // ↳ Sonst hätte die Prüfung eine Lücke.
    }  // ↳ Ende von Reject
    // Sucht über den regulären Baubefehl den ersten freien Platz nahe am Hof, wie die Preisschutzprobe.
    static int Stand(Valley v){  // ↳ Liefert die Nummer des neuen Bienenstands.
        foreach(var c in from x in Enumerable.Range(-9,19) from z in Enumerable.Range(1,12) orderby Math.Abs(x)+z,x,z select new Cell(x,z))  // ↳ Feste Suchordnung.
            if(v.Build("hive",c).Ok)return v.At(c)!.Id;  // ↳ Der erste Platz, den der Bau annimmt.
        throw new InvalidOperationException("Imkereiprobe · kein Platz für den Bienenstand");  // ↳ Ohne Platz keine Probe.
    }  // ↳ Ende von Stand
    static decimal Jar=>Valley.Library.Packaging["pack.klein"].Container!.Price;  // ↳ Preis eines Sturzglases aus dem Katalog.
    // Verkauft aus einer Charge so viel am Dorfmarkt, wie ein Haushalt auf einmal bezahlen kann, höchstens sechs Stück.
    static Trade? Sell(Valley v,Lot l){  // ↳ Liefert den abgeschlossenen Handel oder nichts.
        for(int n=Math.Min(l.N,6);n>0;n--)  // ↳ Von der größten Portion abwärts.
            if(v.Offer(v.Market.Id,l.K,l.Q,n) is {} t){Do(v.Ship(t));Done(v);return t;}  // ↳ Erstes bezahlbares Angebot mit Weg.
        return null;  // ↳ Heute kein Käufer.
    }  // ↳ Ende von Sell

    // Bau, Kauf und Durchsicht. Bezahlt wird erst am Stand, ein Abbruch bucht nichts, und derselbe Weg führt nach dem
    // Laden zum selben Hof.
    static void Start(){  // ↳ Erster Bienenstand auf einem neuen Hof.
        var v=Valley.Create(61);v.F.Money=500;  // ↳ Genug Geld für Stand und Volk.
        Check(v.S.Apiary==null&&v.F.Market.ContainsKey("honig")&&v.F.Market.ContainsKey("wachs")&&v.F.Bag["honig"].Length==3,"Neuer Hof");  // ↳ Preise und Lagerplätze, aber noch keine Imkerei.
        Check(v.Colony(v.Home.Id)==null&&!v.PreviewBees(v.Home.Id,"bee_buy").Ok,"Nur am Bienenstand");  // ↳ Das Wohnhaus nimmt kein Volk auf.
        int id=Stand(v);var a=v.S.Apiary!;var h=v.Colony(id)!;  // ↳ Der erste Stand eröffnet die Imkerei.
        Check(v.F.Money==442&&a.Since==v.F.Day&&a.Hives.Count==1&&h.Empty&&v.By(id)!.Spec.Name=="Bienenstand","Bienenstand für 58 €");  // ↳ Bau gebucht, Beute leer.
        foreach(var tool in new[]{"bee_check","bee_harvest","bee_feed","bee_give"})  // ↳ Alle Arbeiten, die ein Volk brauchen.
            Check(v.PreviewBees(id,tool).Problem=="Die Beute ist leer.","leere Beute · "+tool);  // ↳ Dieselbe Absage für alle.
        Check(!v.PreviewBees(id,"bee_dance").Ok&&!v.Beekeeping(id,"bee_dance").Ok&&v.Player.Jobs.Count==0,"Unbekannte Arbeit");  // ↳ Fremde Kürzel werden abgelehnt.
        byte[] before=ValleyStore.Encode(v);var buy=v.PreviewBees(id,"bee_buy");  // ↳ Vorschau des Kaufs.
        Check(buy.Ok&&buy.Cost==Apiary.ColonyPrice&&ValleyStore.Encode(v).SequenceEqual(before),"Vorschau ohne Wirkung");  // ↳ Die Vorschau bucht nichts.
        Do(v.Beekeeping(id,"bee_buy"));  // ↳ Kauf vormerken.
        Check(v.F.Money==442&&v.Player.Jobs.Count==1&&!v.Beekeeping(id,"bee_check").Ok,"Erst am Stand bezahlt, eine Arbeit zur Zeit");  // ↳ Noch nichts gebucht.
        v.Advance(.5/Valley.ClockRate);v.Cancel();Done(v);  // ↳ Auf dem Weg abbrechen.
        Check(v.F.Money==442&&h.Empty&&a.Bought==0,"Abbruch ohne Buchung");  // ↳ Kein Volk, kein Geld.
        Do(v.Beekeeping(id,"bee_buy"));  // ↳ Neuer Versuch.
        for(int i=0;i<3000&&v.Player.Work==0;i++)v.Advance(.2/Valley.ClockRate);  // ↳ Bis die Figur am Stand arbeitet.
        Check(v.Player.Work>0&&v.F.Money==442,"Am Stand");  // ↳ Die Arbeit läuft, gebucht wird am Ende.
        var other=Reload(v);Done(v);Done(other);  // ↳ Dieselbe Arbeit auf einer geladenen Kopie.
        Check(ValleyStore.Encode(v).SequenceEqual(ValleyStore.Encode(other)),"Kauf nach dem Laden gleich");  // ↳ Bytegleicher Hof.
        h=v.Colony(id)!;  // ↳ Das eingesetzte Volk.
        Check(v.F.Money==322&&h.Bees==Apiary.StartBees&&h.Stores==Apiary.StartStores&&h.Honey==0&&h.Since==v.F.Day&&a.Bought==1,"Volk eingesetzt");  // ↳ 120 € für Ableger mit Futter.
        Check(v.PreviewBees(id,"bee_buy").Problem=="In der Beute lebt bereits ein Volk."&&!v.Dismantle(id).Ok,"Ein Volk je Beute und Bestandsschutz");  // ↳ Kein zweiter Kauf, kein Abriss mit Volk.
        Proven.Mark(ContentProof.Apiary,"bau.hive","tier.biene");  // ↳ Stand gebaut, Volk gekauft und nach dem Laden gleich (BP-115.07).
        Check(v.PreviewBees(id,"bee_harvest").Problem=="Erst ab 1 kg im Honigraum ernten.","Noch kein Honig");  // ↳ Der Honigraum ist leer.
        int animals=v.SkillPoints("tiere");  // ↳ Tierhaltung nach dem Kauf: Einsetzen ist ein Kauf und zählt nicht (BP-056.08).
        Work(v,id,"bee_check");  // ↳ Erste Durchsicht.
        Check(h.Checked==v.F.Day&&v.PreviewBees(id,"bee_check").Problem=="Heute schon durchgesehen.","Durchsicht einmal am Tag");  // ↳ Die Durchsicht ist vermerkt.
        Check(animals==0&&v.SkillPoints("tiere")==1,$"Durchsicht zählt zur Tierhaltung, das Einsetzen nicht · {animals} → {v.SkillPoints("tiere")}");  // ↳ Eigene Arbeit am Bienenstand bringt Erfahrung.
        v.F.Money=4.49m;Check(v.PreviewBees(id,"bee_feed").Problem=="Es fehlen 0,01 €.","Futter ohne Geld");  // ↳ Die Kasse trägt die Gabe nicht.
        v.F.Money=322;v.F.Minutes=1438;  // ↳ Zwei Minuten vor Mitternacht.
        Check(v.PreviewBees(id,"bee_feed").Ok&&v.Beekeeping(id,"bee_feed").Message=="Mit dem Weg zum Bienenstand reicht die Zeit heute nicht mehr."&&v.Player.Jobs.Count==0,"Weg vor Mitternacht");  // ↳ Weg und Arbeit zählen beim Vormerken.
        v.F.Minutes=1439;Check(v.PreviewBees(id,"bee_feed").Problem=="Zu wenig Zeit vor Mitternacht.","Mitternacht");  // ↳ Schon die Vorschau lehnt ab.
        Console.WriteLine("OK BIENENSTAND · Bau 58 €, Volk 120 € erst am Stand, Abbruch ohne Buchung, Kauf nach dem Laden gleich, ein Volk je Beute, Durchsicht einmal am Tag, Kasse und Mitternacht");  // ↳ Nachweis im Kernlauf.
    }  // ↳ Ende von Start

    // Ernte aus dem Honigraum: ganze Gläser mit Glaskosten, Güte nach Durchsicht, Wachsplatten als eigene Ware, Heimweg
    // mit dem Korb, Verkauf am Dorfmarkt sowie Grenzen durch Lager und Kasse.
    static void Harvest(){  // ↳ Ein starkes Volk mit vollem Honigraum.
        var v=Valley.Create(263);decimal paid=1000-v.F.Money;v.F.Money=1000;  // ↳ Genug Geld für Stand, Volk und Gläser, eingelegt ohne Buchung.
        int id=Stand(v);Work(v,id,"bee_buy");Do(v.BuyBarrow());  // ↳ Stand, Volk und Schubkarre für volle Ernten.
        var a=v.S.Apiary!;var h=v.Colony(id)!;  // ↳ Imkerei und Volk.
        h.Bees=30000;h.Stores=Apiary.StoreTarget;h.Honey=Apiary.SuperLimit;  // ↳ Ein starkes Volk mit vollem Honigraum, ein gültiger Spielstand.
        int room=Math.Min(v.LoadLimit,v.Capacity-v.Stock),jars=Math.Min(Apiary.MaxHarvest,room);decimal cash=v.F.Money;  // ↳ Was heute in Korb und Lager passt.
        var plan=v.PreviewBees(id,"bee_harvest");  // ↳ Vorschau der ersten Ernte.
        Check(plan.Ok&&plan.Units==jars&&plan.Plates==0&&plan.Grade==1&&plan.Cost==jars*Jar,"Vorschau der Ernte");  // ↳ Ohne Durchsicht Güte 1, noch keine Platte.
        Do(v.Beekeeping(id,"bee_harvest"));  // ↳ Ernte vormerken.
        for(int i=0;i<3000&&v.InHand==0;i++)v.Advance(.2/Valley.ClockRate);  // ↳ Bis die Gläser im Korb sind.
        var lot=v.S.Lots.Single(l=>l.K=="honig");  // ↳ Die neue Honigcharge.
        Check(v.InHand==jars&&lot.N==jars&&lot.Q==1&&lot.Source==id&&lot.Until==v.F.Day+Valley.ShelfLife("honig")-1&&  // ↳ Charge mit Herkunft und Haltbarkeit.
            v.F.Money==cash-jars*Jar&&h.Honey==Apiary.SuperLimit-jars*Apiary.JarGrams&&v.Player.Jobs.Single().Tool=="deliver","Ernte am Stand");  // ↳ Gläser bezahlt, Honigraum geleert, Heimweg geplant.
        Check(a.Jars==jars&&v.F.Collection["honig"]==jars&&a.Wax==jars*Apiary.JarGrams*Apiary.WaxPerKilo/1000&&a.Plates==0,"Entdeckelungswachs");  // ↳ Das Wachs dieser Ernte wartet auf die nächste Platte.
        Check(AlbumTests.Recorded(v,"honig",1,true)&&!AlbumTests.Recorded(v,"wachs",0),"Honig im Sammelbuch");  // ↳ Erster Honig in Güte A, Wachs erst mit der ersten Platte (BP-090.05).
        var copy=Reload(v);Done(v);Done(copy);  // ↳ Heimweg auf beiden Höfen.
        Check(ValleyStore.Encode(v).SequenceEqual(ValleyStore.Encode(copy))&&v.InHand==0&&v.S.Payload==null,"Heimweg nach dem Laden gleich");  // ↳ Eingelagert, bytegleich.
        int wax=a.Wax;Work(v,id,"bee_check");  // ↳ Durchsicht vor der zweiten Ernte.
        var ripe=v.PreviewBees(id,"bee_harvest");  // ↳ Zweite Ernte nach der Durchsicht.
        int plates=Math.Min(Math.Min(wax/Apiary.PlateGrams,Apiary.MaxPlates),Math.Max(0,Math.Min(v.LoadLimit,v.Capacity-v.Stock)-1));  // ↳ Fertige Platten bekommen zuerst Platz.
        Check(ripe.Ok&&ripe.Grade==2&&ripe.Plates==plates&&ripe.Units>0,"Güte nach Durchsicht");  // ↳ Durchgesehener Honig erreicht Güte 2.
        Work(v,id,"bee_harvest");int total=jars+ripe.Units;  // ↳ Zweite Ernte mit Heimweg.
        Check(a.Jars==total&&v.F.Collection["honig"]==total&&a.Plates==plates&&v.F.Amount("wachs")==plates&&  // ↳ Platten aus dem Wachsrest.
            a.Wax==Math.Min(Apiary.WaxLimit,wax-plates*Apiary.PlateGrams+ripe.Units*Apiary.JarGrams*Apiary.WaxPerKilo/1000),"Wachsplatten");  // ↳ Rest und neues Wachs stimmen.
        Check(v.S.Lots.Where(l=>Apiary.IsGood(l.K)).All(l=>l.Source==id)&&v.S.Lots.Count(l=>l.K=="honig"&&l.Q==2)==1,"Herkunft je Charge");  // ↳ Jede Charge kennt ihren Stand.
        Check(AlbumTests.Recorded(v,"honig",2)&&(plates==0||AlbumTests.Recorded(v,"wachs",v.S.Lots.Where(l=>l.K=="wachs").Max(l=>l.Q),true)),"Honig und Wachs im Sammelbuch");  // ↳ Premium nach der Durchsicht, erste Platte mit Tag (BP-090.05).
        decimal earned=0;int sold=0;  // ↳ Erlös am Dorfmarkt.
        foreach(var l in v.S.Lots.Where(l=>Apiary.IsGood(l.K)).ToArray()){  // ↳ Honig und Wachs anbieten.
            var wallets=v.S.People.Sum(p=>p.Wallet);decimal before=v.F.Money;  // ↳ Gegenkonten aller Haushalte.
            if(Sell(v,l) is not {} t)continue;earned+=t.Price;sold+=t.Units;  // ↳ Verkauf mit Weg.
            Check(t.Price>0&&v.S.People.Sum(p=>p.Wallet)==wallets-t.Price&&v.F.Money==before+t.Price,"Gegenkonto "+l.K);  // ↳ Geld wechselt genau einmal.
        }  // ↳ Ende des Verkaufs.
        Check(sold>0&&earned>0,"Honig am Dorfmarkt");  // ↳ Der Dorfmarkt nimmt Honig.
        Proven.Mark(ContentProof.Apiary,"ware.honig","ware.wachs");  // ↳ Honig und Wachsplatte geerntet, heimgebracht und angeboten (BP-115.07).
        EnterpriseTests.Audit(v,paid);  // ↳ Hofbuch und Kasse stimmen bis auf die Einlage der Probe überein.
        h.Honey=4000;h.Checked=0;  // ↳ Neuer Honig, keine frische Durchsicht.
        v.F.House["carrot"][0]+=v.Capacity-v.Stock;  // ↳ Das Lager ist voll.
        Check(v.PreviewBees(id,"bee_harvest").Problem=="Im Lager ist kein Platz frei."&&!v.Beekeeping(id,"bee_harvest").Ok,"Volles Lager");  // ↳ Ohne Platz keine Ernte.
        v.F.House["carrot"][0]=0;v.F.Money=Jar*3;  // ↳ Platz frei, aber nur Geld für drei Gläser.
        var dear=v.PreviewBees(id,"bee_harvest");  // ↳ Ernte mit knapper Kasse.
        Check(!dear.Ok&&dear.Problem=="Es fehlen "+Euro.Show(dear.Cost-Jar*3)+".","Gläser ohne Geld");  // ↳ Die Kasse muss alle Gläser tragen.
        Console.WriteLine($"OK HONIGERNTE · {total} Gläser in zwei Ernten zu je {Euro.Show(Jar)} Glas, Güte 2 nach Durchsicht, {plates} Wachsplatte aus dem Wachsrest, Heimweg nach Laden gleich, {sold} Stück für {Euro.Show(earned)} am Dorfmarkt, volles Lager und knappe Kasse");  // ↳ Nachweis im Kernlauf.
    }  // ↳ Ende von Harvest

    // Gemeinsame Tracht, Bestäubung und Flugwetter. Die Nacht teilt knappe Tracht nach Stärke, Honigbienen zählen in
    // der Bestäubung blühender Beete mit und fliegen nicht bei Regen.
    static void Forage(){  // ↳ Drei Völker an einem knappen Frühlingstag.
        var v=Valley.Create(263);v.F.Money=1000;  // ↳ Genug Geld für drei Stände.
        int[] ids=[Stand(v),Stand(v),Stand(v)];  // ↳ Drei Bienenstände.
        foreach(var id in ids){var c=v.Colony(id)!;c.Bees=50000;c.Stores=8000;c.Since=v.F.Day;}  // ↳ Drei starke Völker als gültiger Spielstand.
        v.S.Apiary!.Bought=3;v=Reload(v);  // ↳ Gekauft und gespeichert.
        v.F.Weather="sun";var f=v.Forage();  // ↳ Ein Flugtag für die Rechnung.
        int demand=3*Apiary.Reach(50000);  // ↳ Was drei starke Völker eintragen könnten.
        Check(f.Weather==100&&f.Valley==Apiary.ValleyFlow(0,0)&&f.Total<demand,"Knappe Frühjahrstracht");  // ↳ Die Tracht reicht nicht für alle.
        Check(v.HiveVisits()==6,"Bestäubung höchstens sechs Punkte");  // ↳ Drei starke Völker zählen nicht mehr als sechs Punkte.
        v.HiveNight();var hives=v.S.Apiary!.Hives;  // ↳ Die Nacht teilt die Tracht.
        Check(hives.All(h=>h.Gain==hives[0].Gain&&h.Used==Apiary.Need(50000,0))&&hives.Sum(h=>h.Gain)<=f.Total&&hives.Sum(h=>h.Gain)>=f.Total-3,"Geteilte Tracht");  // ↳ Gleich starke Völker erhalten gleich viel, zusammen höchstens die Tracht.
        v.F.Weather="rain";  // ↳ Regentag.
        Check(v.Forage().Total==0&&v.HiveVisits()==0,"Kein Flug bei Regen");  // ↳ Bei Regen keine Tracht und keine Bestäubung.
        var w=Valley.Create(263);w.F.Money=1000;  // ↳ Neuer Hof für die Beetprobe.
        Do(w.Buy("pea",1));Do(w.Order("hoe",new(0,0)));Done(w);Do(w.Order("sow",new(0,0),"pea"));Done(w);  // ↳ Saat kaufen, ein Beet mit Erbsen anlegen.
        var bed=w.F.Tiles.Single();bed.Age=(bed.Definition.Days+1)/2;w.F.Weather="sun";  // ↳ Halbe Kulturzeit an einem Flugtag.
        var read=typeof(Valley).GetMethod("ReadPlant",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance)!;  // ↳ Pflanzenantwort mit vorgegebener Besuchsliste.
        int Calm()=>((BedSample)read.Invoke(w,[bed,Array.Empty<BeeVisit>()])!).Pollination;  // ↳ Bestäubung ohne Wildbienen.
        int without=w.InspectPlant(bed).Pollination,alone=Calm(),hive=Stand(w);  // ↳ Bestäubung ohne Honigbienen, mit und ohne Wildbienen.
        var col=w.Colony(hive)!;col.Bees=40000;col.Stores=8000;w.S.Apiary!.Bought=1;  // ↳ Ein starkes Volk am Beet.
        int with=w.InspectPlant(bed).Pollination,points=w.HiveVisits(),wild=3*w.BeeFlights().Count(x=>x.Bed==bed.Id);  // ↳ Bestäubung mit Honigbienen neben den Wildbienen.
        int gain=Math.Min(9,wild+points)-Math.Min(9,wild);  // ↳ Beide teilen sich höchstens neun Punkte.
        int bees=Calm();  // ↳ Nur Honigbienen am Beet.
        Check(points==1+40000/15000&&with==Math.Min(100,without+gain)&&bees==Math.Min(100,alone+points)&&bees>alone,"Bestäubung der Beete");  // ↳ Honigbienen heben die Bestäubung genau um ihren Anteil.
        Check(w.Forage().Beds==0||w.Forage().Beds==Apiary.Nectar("pea",true)*(int)Math.Round(bed.SquareMetres),"Erbsentracht");  // ↳ Ein blühendes Erbsenbeet trägt zur Tracht bei.
        Check(Apiary.Weight(0)=="0 kg"&&Apiary.Weight(379)=="370 g"&&Apiary.Weight(999)=="990 g"&&Apiary.Weight(1999)=="1,9 kg"&&Apiary.Weight(14000)=="14 kg","Gewicht ruhig und abgerundet");  // ↳ Nie mehr als vorhanden, ohne drei Nachkommastellen (BP-105.06).
        Console.WriteLine($"OK TRACHT · drei starke Völker teilen {Apiary.Weight(f.Total)} Frühjahrstracht gleich, Bestäubung höchstens 6 Punkte, Erbsenbeet ohne Wildbienen {alone} → {bees}, mit Wildbienen {without} → {with}, kein Flug bei Regen, Gewichte auf 10 g und 100 g abgerundet");  // ↳ Nachweis im Kernlauf.
    }  // ↳ Ende von Forage

    // Winter: Ein schwaches Futterpolster reicht nicht, das Volk hungert drei Nächte und geht ein. Mit täglichem
    // Winterfutter überlebt dasselbe Volk. Neue Völker gibt es erst wieder im Frühling.
    static void Winter(){  // ↳ Ein Volk vom Frühling bis in den Winter.
        var v=Valley.Create(61);v.F.Money=800;  // ↳ Genug Geld für Stand, Volk und Futter.
        int id=Stand(v);Work(v,id,"bee_buy");  // ↳ Volk am ersten Frühlingstag.
        for(int i=0;i<80&&v.F.Season!=3;i++){Do(v.Finish());if(i%14==13)v=Reload(v);}  // ↳ Echte Tage bis zum Winter, jede Jahreszeit neu geladen.
        Check(v.F.Season==3&&v.F.Date==1&&v.Colony(id) is {Empty:false},"Volk erreicht den Winter");  // ↳ Das Volk hat das Jahr überstanden.
        var h=v.Colony(id)!;h.Bees=20000;h.Stores=1000;h.Honey=0;h.Hungry=0;  // ↳ Ein starkes Volk mit zu wenig Futter, ein gültiger Spielstand.
        var fed=Reload(v);int lost=v.S.Apiary!.Lost;  // ↳ Zweiter Hof mit Winterfutter.
        Check(v.PreviewBees(id,"bee_harvest").Problem=="Im Winter bleibt der Honig beim Volk."&&v.PreviewBees(id,"bee_check").Problem=="Im Winter bleibt die Beute geschlossen.","Winterruhe");  // ↳ Keine Ernte und keine Durchsicht.
        var events=new List<string>();int nights=0;  // ↳ Meldungen des hungernden Hofs.
        while(v.Colony(id) is {Empty:false}&&nights<6){Do(v.Finish());nights++;events.AddRange(v.F.Reports[^1].Log.Events);}  // ↳ Nächte ohne Futter.
        Check(v.Colony(id)!.Empty&&v.S.Apiary.Lost==lost+1&&nights==4&&events.Count(e=>e=="Bienen ohne Futter   ·   Gib Winterfutter am Bienenstand.")==2&&  // ↳ Die erste Nacht reicht der Vorrat, nach zwei Warnungen stirbt das Volk in der dritten Hungernacht.
            events.Contains("Ein Bienenvolk ist verhungert. Die Beute ist leer."),"Hungertod nach drei Nächten");  // ↳ Die Meldung nennt die leere Beute.
        Check(v.PreviewBees(id,"bee_buy").Problem=="Ableger gibt es erst wieder im Frühling.","Kein Volk im Winter");  // ↳ Leere Beute, aber kein Kauf.
        v=Reload(v);  // ↳ Der Verlust ist ein gültiger Spielstand.
        for(int night=0;night<4;night++){Work(fed,id,"bee_feed");Do(fed.Finish());}  // ↳ Jeden Tag eine Gabe Zuckerlösung.
        var kept=fed.Colony(id)!;  // ↳ Das gefütterte Volk.
        Check(!kept.Empty&&kept.Hungry==0&&fed.S.Apiary!.Lost==lost&&fed.F.Reports.TakeLast(4).All(r=>r.Log.Events.All(x=>!x.StartsWith("Bienen",StringComparison.Ordinal)&&!x.Contains("verhungert"))),"Winterfutter rettet das Volk");  // ↳ Mit Futter weder Warnung noch Verlust.
        while(v.F.Season!=0)Do(v.Finish());  // ↳ Bis zum Frühling.
        Work(v,id,"bee_buy");  // ↳ Neuer Ableger im Frühling.
        Check(v.S.Apiary!.Bought==2&&v.S.Apiary.Bought-v.S.Apiary.Lost-v.S.Apiary.Given==1&&!v.Colony(id)!.Empty,"Neues Volk im Frühling");  // ↳ Die Bestandsbilanz geht auf.
        Console.WriteLine($"OK BIENENWINTER · 1 kg Vorrat reicht eine Winternacht, nach zwei Warnungen Tod in der dritten Hungernacht ({nights} Nächte), Winterfutter rettet dasselbe Volk, Kauf erst im Frühling");  // ↳ Nachweis im Kernlauf mit der Zählweise des Spiels.
    }  // ↳ Ende von Winter

    // Knappes Futter vor der Nacht (BP-052.01, BP-136.10). Bis zum 22.12. stand Hunger erst nach der ersten Hungernacht im
    // Tagesbuch, ein spät im Herbst gekauftes Volk verhungerte so im Winter ohne Hinweis. Jetzt nennt „Heute am Hof“ den
    // Stand vor den Beeten, sobald Vorrat und Tracht des Tages nicht für die Zehrung reichen. Füttern führt im Weltmenü,
    // die Notfütterung geht auch mit Honig im Honigraum, und nach der Gabe sind Hinweis und Hungernacht weg.
    static void Hunger(){  // ↳ Ein Volk mit leerem Stock im Frühling und im Winter.
        var v=Valley.Create(61);v.F.Money=800;  // ↳ Genug Geld für Stand, Volk und Futter.
        int id=Stand(v);Work(v,id,"bee_buy");  // ↳ Volk am ersten Frühlingstag.
        v.F.Stats["revenue"]=90;v.F.Stats["sold"]=Valley.SeasonedSales;  // ↳ Ein laufender Hof, „Heute am Hof“ nennt den Alltag.
        Valley Empty(string weather){  // ↳ Kopie mit 100 g im Stock an einem Tag mit diesem Wetter.
            var copy=Reload(v);var c=copy.Colony(id)!;c.Bees=12000;c.Stores=100;c.Honey=0;copy.F.Weather=weather;return copy;  // ↳ Frische Kopie, die Tracht wird neu gezählt.
        }  // ↳ Ende von Empty
        var sun=Empty("sun");var sunny=sun.Colony(id)!;int gain=sun.HiveGain(sunny);  // ↳ Ein Flugtag im Frühling.
        Check(sun.HiveNeed(sunny)==Apiary.Need(12000,0)&&gain==Apiary.Reach(12000)&&!sun.HiveShort(sunny)&&sun.NextStep().Tool!="hive",  // ↳ Die Tracht deckt die Zehrung.
            $"Flugtag ohne Warnung · {sun.HiveNeed(sunny)} g Zehrung, {gain} g Tracht, {sun.NextStep().Title}");  // ↳ Nennt die Abweichung.
        var rain=Empty("rain");var wet=rain.Colony(id)!;  // ↳ Derselbe Stock an einem Regentag.
        Check(rain.HiveGain(wet)==0&&rain.HiveShort(wet)&&rain.HivesShort==1&&rain.NextStep() is {Stage:StartStage.Coop,Tool:"hive"} wetStep&&wetStep.Site==id,  // ↳ Ohne Flug reicht der Vorrat nicht.
            "Regentag mit Warnung · "+rain.NextStep().Title);  // ↳ Nennt den Hinweis.
        while(v.F.Season!=3)Do(v.Finish());  // ↳ Echte Tage bis zum ersten Wintertag mit dem gekauften Volk.
        var h=v.Colony(id)!;h.Bees=12000;h.Stores=300;h.Honey=0;h.Hungry=0;  // ↳ Ein Volk wie nach einem späten Kauf, ein gültiger Spielstand.
        v=Reload(v);h=v.Colony(id)!;  // ↳ Über das Speicherformat.
        int need=v.HiveNeed(h);var step=v.NextStep();  // ↳ Zehrung der Winternacht und „Heute am Hof“.
        Check(need==Apiary.Need(12000,3)&&v.HiveGain(h)==0&&v.HiveShort(h)&&step is {Stage:StartStage.Coop,Tool:"hive",Title:"Den Bienen fehlt Futter für die Nacht"}&&step.Site==id&&  // ↳ Im Winter fliegt keine Biene.
            step.Detail==$"Das Volk zehrt heute Nacht etwa {Apiary.Weight(need)}, im Stock liegen {Apiary.Weight(300)}. Jede Hungernacht kostet ein Fünftel der Bienen, die dritte in Folge überlebt das Volk nicht. Öffne den Bienenstand und gib Winterfutter.",  // ↳ Bedarf, Vorrat, Folge und Weg.
            $"Winterhinweis · {step.Title} · {step.Detail}");  // ↳ Nennt den Hinweis.
        Check(v.ActionsAt(id).SingleOrDefault(a=>a.Primary)?.Key=="bee_feed","Füttern führt im Weltmenü");  // ↳ Wie die Haupthandlung im Fenster.
        var honey=Reload(v);var full=honey.Colony(id)!;full.Stores=100;full.Honey=300;  // ↳ 400 g mit Honig im Honigraum, weniger als die Zehrung.
        Check(honey.HiveShort(full)&&honey.PreviewBees(id,"bee_feed").Ok,"Notfütterung trotz Honig · "+honey.PreviewBees(id,"bee_feed").Problem);  // ↳ Vor dem 22.12. sperrte der Honig die Gabe.
        full.Stores=300;  // ↳ 600 g reichen für die Nacht.
        Check(!honey.HiveShort(full)&&honey.PreviewBees(id,"bee_feed").Problem=="Erst den Honig ernten. Futter darf nicht in den Honig.","Sonst kein Futter in den Honig");  // ↳ Die Regel bleibt für satte Völker.
        var starve=Reload(v);var events=new List<string>();  // ↳ Kopie ohne Futter.
        Do(starve.Finish());events.AddRange(starve.F.Reports[^1].Log.Events);var thin=starve.Colony(id)!;  // ↳ Erste Hungernacht.
        var after=starve.NextStep();  // ↳ „Heute am Hof“ am Morgen danach.
        Check(thin is {Hungry:1,Bees:9600}&&events.Contains("Bienen ohne Futter   ·   Gib Winterfutter am Bienenstand.")&&after is {Tool:"hive",Title:"Die Bienen hungern"}&&  // ↳ Die Nacht kam wie angekündigt.
            after.Detail.StartsWith($"Das Futter reichte eine Nacht nicht. Heute Nacht zehrt das Volk etwa {Apiary.Weight(Apiary.Need(9600,3))}. Jede Hungernacht",StringComparison.Ordinal),  // ↳ Bisherige Nacht und neuer Bedarf.
            $"Hungernacht wie angekündigt · {thin.Hungry} Nächte, {thin.Bees} Bienen, {after.Title}");  // ↳ Nennt den Stand.
        Do(starve.Finish());  // ↳ Zweite Hungernacht.
        Check(starve.NextStep() is {Tool:"hive"} last&&last.Detail.Contains("Ohne Futter überlebt es die Nacht nicht.",StringComparison.Ordinal),"Letzte Warnung vor dem Tod");  // ↳ Die dritte Nacht überlebt das Volk nicht.
        Do(v.Beekeeping(id,"bee_feed"));  // ↳ Die Gabe ist vorgemerkt.
        Check(v.NextStep().Tool!="hive","Vorgemerkte Gabe ohne zweiten Hinweis");  // ↳ Der Hinweis wiederholt sich nicht.
        Done(v);decimal paid=v.F.Log.Cost;  // ↳ Die Figur füttert am Stand.
        Check(v.HivesShort==0&&v.NextStep().Tool!="hive"&&v.PreviewBees(id,"bee_feed").Problem=="Heute schon gefüttert."&&paid>=Apiary.FeedPrice,"Nach der Gabe versorgt");  // ↳ Vorrat über der Zehrung.
        Do(v.Finish());h=v.Colony(id)!;  // ↳ Die Winternacht nach der Gabe.
        Check(h.Hungry==0&&h.Bees>=11800&&v.F.Reports[^1].Log.Events.All(e=>!e.StartsWith("Bienen",StringComparison.Ordinal)&&!e.Contains("verhungert")),"Winternacht ohne Hunger");  // ↳ Höchstens 200 alte Bienen weniger.
        Console.WriteLine($"OK BIENENHUNGER · Flugtag mit {Apiary.Weight(gain)} Tracht ohne Warnung, Regentag und Winter mit {Apiary.Weight(300)} für {Apiary.Weight(need)} Zehrung in „Heute am Hof“ vor den Beeten, Füttern führt im Weltmenü, Notfütterung trotz Honig, nach der Gabe keine Hungernacht, ohne Gabe nennt die Zeile die Hungernächte");  // ↳ Nachweis im Kernlauf.
    }  // ↳ Ende von Hunger

    // Abgabe und Rückbau: Das Volk geht ohne Erlös an den Imkerverein, die leere Beute lässt sich abbauen, und ein
    // neuer Stand beginnt wieder leer.
    static void Give(){  // ↳ Volk abgeben und Stand abbauen.
        var v=Valley.Create(61);v.F.Money=500;  // ↳ Genug Geld für zwei Stände und zwei Völker.
        int id=Stand(v);Work(v,id,"bee_buy");v.Colony(id)!.Honey=2000;decimal cash=v.F.Money;  // ↳ Volk mit Honig.
        Work(v,id,"bee_give");var h=v.Colony(id)!;  // ↳ Abgabe an den Imkerverein.
        Check(h.Empty&&h.Honey==0&&h.Stores==0&&v.S.Apiary!.Given==1&&v.F.Money==cash&&v.PreviewBees(id,"bee_give").Problem=="Die Beute ist leer.","Abgabe ohne Erlös");  // ↳ Honig und Vorrat gehen mit.
        v=Reload(v);Do(v.Dismantle(id));  // ↳ Leere Beute abbauen.
        Check(v.S.Apiary!.Hives.Count==0&&v.Colony(id)==null,"Rückbau");  // ↳ Die Beute geht mit dem Stand.
        v=Reload(v);int second=Stand(v);  // ↳ Neuer Stand nach dem Laden.
        Check(v.S.Apiary!.Hives.Single().Id==second&&v.Colony(second)!.Empty,"Neuer Stand");  // ↳ Wieder eine leere Beute.
        Work(v,second,"bee_buy");v=Reload(v);  // ↳ Zweites Volk.
        Check(v.S.Apiary!.Bought==2&&v.S.Apiary.Given==1&&!v.Colony(second)!.Empty,"Bestandsbilanz");  // ↳ Gekauft minus abgegeben.
        Console.WriteLine("OK VOLKSABGABE · ohne Erlös an den Imkerverein, Rückbau der leeren Beute, neuer Stand nach dem Laden");  // ↳ Nachweis im Kernlauf.
    }  // ↳ Ende von Give

    // Spielstandprüfung: Jeder Eingriff in Volk, Zähler, Beuten, Chargen und Aufträge wird beim Speichern abgelehnt.
    static void Rules(){  // ↳ Manipulierte Imkerei.
        var v=Valley.Create(263);v.F.Money=1000;  // ↳ Ein Hof mit Geld.
        int id=Stand(v),spare=Stand(v);Work(v,id,"bee_buy");  // ↳ Ein Volk und eine leere Beute.
        var a=v.S.Apiary!;var h=v.Colony(id)!;var e=v.Colony(spare)!;h.Honey=3000;  // ↳ Honig für eine Ernte.
        Work(v,id,"bee_harvest");Reload(v);  // ↳ Eine echte Ernte, gültig gespeichert.
        void Bad(Action change,Action undo,string what){change();Reject(v,what);undo();Reload(v);}  // ↳ Ändern, Ablehnung prüfen, zurücksetzen.
        Bad(()=>h.Bees=2000,()=>h.Bees=8000,"zu schwaches Volk");  // ↳ Unter 3 000 Bienen lebt kein Volk.
        Bad(()=>h.Bees=70000,()=>h.Bees=8000,"zu starkes Volk");  // ↳ Mehr als 60 000 Bienen gibt es nicht.
        int stores=h.Stores;Bad(()=>h.Stores=Apiary.StoreTarget+1,()=>h.Stores=stores,"überfüllter Brutraum");  // ↳ Vorrat über dem Winterziel.
        int honey=h.Honey;Bad(()=>h.Honey=Apiary.SuperLimit+1,()=>h.Honey=honey,"überfüllter Honigraum");  // ↳ Mehr als 30 kg Honig.
        Bad(()=>h.Hungry=3,()=>h.Hungry=0,"Hunger über drei Nächte");  // ↳ Nach drei Nächten ist das Volk tot.
        Bad(()=>h.Checked=v.F.Day+1,()=>h.Checked=0,"Durchsicht in der Zukunft");  // ↳ Kein Tag nach heute.
        Bad(()=>e.Stores=500,()=>e.Stores=0,"Vorrat in leerer Beute");  // ↳ Eine leere Beute trägt nichts.
        Bad(()=>e.Fed=true,()=>e.Fed=false,"Futter in leerer Beute");  // ↳ Kein Futter ohne Volk.
        Bad(()=>a.Jars++,()=>a.Jars--,"Gläser ohne Ernte");  // ↳ Mehr Gläser als Honigernte.
        Bad(()=>a.Bought++,()=>a.Bought--,"Kauf ohne Volk");  // ↳ Die Bestandsbilanz geht nicht auf.
        Bad(()=>a.Wax=Apiary.WaxLimit+1,()=>a.Wax=0,"Wachsklotz über 50 kg");  // ↳ Wachsrest begrenzt.
        Bad(()=>e.Id=id,()=>e.Id=spare,"Beute ohne Stand");  // ↳ Je Stand genau eine Beute.
        Bad(()=>a.Hives.Reverse(),()=>a.Hives.Reverse(),"Beuten außer Bauordnung");  // ↳ Feste Reihenfolge.
        Bad(()=>v.S.Apiary=null,()=>v.S.Apiary=a,"Stand ohne Imkerei");  // ↳ Ein Bienenstand braucht die Imkerei.
        var lot=v.S.Lots.Single(l=>l.K=="honig");int at=v.S.Lots.IndexOf(lot);  // ↳ Die geerntete Charge.
        Bad(()=>v.S.Lots[at]=lot with{N=Apiary.MaxHarvest+1},()=>v.S.Lots[at]=lot,"Charge über einer Ernte");  // ↳ Mehr Gläser als eine Ernte fasst.
        var door=v.By(id)!.Door;  // ↳ Zugang zum Stand.
        Bad(()=>v.Player.Jobs.Add(new("bee_harvest",door,id,"honig",2,24)),()=>v.Player.Jobs.Clear(),"Ernteauftrag mit Menge");  // ↳ Menge und Güte entstehen erst am Stand.
        Bad(()=>v.Player.Jobs.Add(new("bee_buy",door,id)),()=>v.Player.Jobs.Clear(),"Kauf für eine besetzte Beute");  // ↳ Kein zweites Volk.
        Bad(()=>v.Helper.Jobs.Add(new("bee_check",door,id)),()=>v.Helper.Jobs.Clear(),"Durchsicht durch die Aushilfe");  // ↳ Nur die Spielfigur arbeitet am Stand.
        Bad(()=>v.Player.Jobs.Add(new("bee_check",v.Home.Door,id)),()=>v.Player.Jobs.Clear(),"Durchsicht am falschen Ort");  // ↳ Der Auftrag führt zum Stand.
        Console.WriteLine("OK IMKEREI IM SPIELSTAND · 20 Eingriffe in Volk, Zähler, Beuten, Chargen und Aufträge abgelehnt");  // ↳ Nachweis im Kernlauf.
    }  // ↳ Ende von Rules

    // Katalog und ältere Spielstände: Honig, Wachs und Honigbiene sind spielbar, haben Herkunft und Absatz, und ein
    // Hof aus 0.2.0.14 erhält Preise und Lagerplätze ohne Imkerei.
    static void Catalog(){  // ↳ Karten und Altbestand.
        var register=ResourceRegister.Entries(Valley.Library,Valley.Content);  // ↳ Ressourcenregister des Spiels.
        ResourceEntry Card(string id)=>register.Single(e=>e.Id==id);  // ↳ Eine Karte nach Kennung.
        Check(Card("ware.honig").Level>=6&&Card("ware.honig").Origins.SequenceEqual(["Imkerei"])&&Card("ware.honig").Sinks.Contains("Markt")&&Card("ware.honig").Sinks.Contains("Abnehmer"),"Honigkarte");  // ↳ Herkunft Imkerei, Absatz Markt und Abnehmer.
        Check(Card("ware.wachs").Level>=6&&Card("ware.wachs").Origins.SequenceEqual(["Imkerei"])&&Card("ware.wachs").Sinks.Contains("Markt"),"Wachskarte");  // ↳ Wachs ist eigene Ware.
        Check(Card("tier.biene").Level>=6&&Card("bau.hive").Level>=1&&Valley.Content.Goods["honig"].WeeklyDemand&&Valley.Content.Goods["wachs"].WeeklyDemand,"Bienenkarte und Wochennachfrage");  // ↳ Neue Waren mit Wochennachfrage.
        Check(Valley.Content.Buyers["cafe"].Wants.Contains("honig")&&Valley.Content.Buyers["market"].Wants.Contains("wachs"),"Abnehmer");  // ↳ Café und Wochenmarkt nehmen Honig.
        Check(Card("ware.kerze").Level>=6&&Card("ware.kerze").Origins.SequenceEqual(["Imkerei"])&&Card("ware.kerze").Sinks.Contains("Abnehmer")&&Card("rezept.kerze").Level>=6&&  // ↳ Die Stabkerze kommt aus der Imkerei, nicht aus der Hofküche.
            Valley.Content.Goods["kerze"].WeeklyDemand&&!Valley.Content.Recipe("kerze")&&Valley.Content.Buyers["market"].Wants.Contains("kerze"),"Kerzenkarte");  // ↳ Wochennachfrage am Markt, kein Küchenrezept.
        var old=ValleyStore.Decode(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"Fixtures","Hof0214.bloomtal")));  // ↳ Echter Spielstand aus 0.2.0.14.
        Check(old.S.Apiary==null&&old.F.Market.ContainsKey("honig")&&old.F.House["wachs"].Sum()==0&&Reload(old).F.Money==old.F.Money,"Altbestand");  // ↳ Leere Preise und Plätze, keine Imkerei.
        Console.WriteLine("OK BIENENKARTEN · Honig, Wachs, Stabkerze und Honigbiene spielbar mit Herkunft Imkerei und Absatz an Markt und Abnehmer, Wochennachfrage, Altstand 0.2.0.14 ohne Imkerei");  // ↳ Nachweis im Kernlauf.
    }  // ↳ Ende von Catalog

    // Kerzen aus eigenem Wachs: Ein Gang schmilzt erst dann eine Platte, wenn das Wachs für die nächste Kerze fehlt.
    // Restwachs bleibt im Ziehtopf und geht in den nächsten Gang, aber nie zurück ins Lager. Ein Volk braucht es nicht.
    static void Candles(){  // ↳ Zwei Gänge am Ziehrahmen mit Platten aus einer echten Ernte.
        var v=Valley.Create(263);decimal paid=1000-v.F.Money;v.F.Money=1000;  // ↳ Genug Geld für Stand, Volk, Gläser und Dochte, eingelegt ohne Buchung.
        int id=Stand(v);var a=v.S.Apiary!;  // ↳ Ein Stand ohne Volk.
        const string none="Für Kerzen fehlen Wachsplatten. Sie entstehen bei der Honigernte.";  // ↳ Grund ohne Wachs.
        Check(v.PreviewBees(id,"bee_candle").Problem==none&&!v.Beekeeping(id,"bee_candle").Ok&&v.ActionsAt(id).All(x=>x.Key!="bee_candle"),"Ohne Wachs keine Kerzen");  // ↳ Weder Fenster noch Weltmenü bieten Kerzen an.
        Work(v,id,"bee_buy");Do(v.BuyBarrow());var h=v.Colony(id)!;  // ↳ Ein Volk für die Ernte und eine Schubkarre für volle Gänge.
        h.Bees=30000;h.Stores=Apiary.StoreTarget;h.Honey=Apiary.SuperLimit;a.Wax=10*Apiary.PlateGrams;  // ↳ Voller Honigraum und Wachsrest für mehr als sechs Platten, ein gültiger Spielstand.
        Work(v,id,"bee_harvest");int plates=v.F.Amount("wachs");  // ↳ Eine echte Ernte bringt die Platten ins Lager.
        Check(plates==Apiary.MaxPlates&&a.Plates==plates,"Platten aus der Ernte");  // ↳ Sechs Platten aus dem Wachsrest.
        var first=v.PreviewBees(id,"bee_candle");decimal cash=v.F.Money;  // ↳ Vorschau des ersten Gangs.
        Check(first.Ok&&first.Plates==4&&first.Units==Apiary.FrameWicks&&first.Grade==1&&first.Cost==Apiary.FrameWicks*Apiary.WickPrice,"Vorschau des ersten Gangs");  // ↳ Vier Platten für acht Kerzen, je Kerze ein Docht.
        Do(v.Beekeeping(id,"bee_candle"));  // ↳ Gang vormerken.
        for(int i=0;i<3000&&v.InHand==0;i++)v.Advance(.2/Valley.ClockRate);  // ↳ Bis die Kerzen im Korb sind.
        var lot=v.S.Lots.Single(l=>l.K=="kerze");  // ↳ Die neue Kerzencharge.
        Check(lot.N==first.Units&&lot.Q==1&&lot.Source==id&&lot.Until==v.F.Day+Valley.ShelfLife("kerze")-1&&v.F.Money==cash-first.Cost&&  // ↳ Charge mit Herkunft und Haltbarkeit, Dochte bezahlt.
            a.Drip==4*Apiary.PlateGrams-8*Apiary.CandleGrams&&a.Candles==8&&v.F.Amount("wachs")==plates-4&&v.S.Lots.Single(l=>l.K=="wachs").N==plates-4&&  // ↳ 80 g Restwachs, die Platten verlassen Lager und Charge.
            v.F.Collection["kerze"]==8&&!v.F.Log.Harvest.ContainsKey("kerze")&&v.Player.Jobs.Single().Tool=="deliver","Erster Gang");  // ↳ Kerzen sind keine Ernte, der Heimweg ist geplant.
        Check(AlbumTests.Recorded(v,"kerze",1,true),"Kerzen im Sammelbuch");  // ↳ Die ersten Kerzen zählen mit Tag und Güte (BP-090.05).
        var copy=Reload(v);Done(v);Done(copy);  // ↳ Heimweg auf beiden Höfen.
        Check(ValleyStore.Encode(v).SequenceEqual(ValleyStore.Encode(copy))&&v.InHand==0&&v.S.Payload==null,"Heimweg nach dem Laden gleich");  // ↳ Eingelagert, bytegleich.
        var winter=Reload(v);winter.F.Calendar+=(7-winter.F.Season)%4*winter.F.Options.Length;  // ↳ Derselbe Hof im Winter, nur für die Vorschau.
        Check(winter.F.Season==3&&winter.ActionsAt(id).Single(x=>x.Primary).Key=="bee_candle","Im Winter Kerzen zuerst");  // ↳ Ernte und Durchsicht ruhen, im Weltmenü steht das Kerzenziehen vorn.
        v.F.House["carrot"][0]+=v.Capacity-v.Stock;  // ↳ Das Lager ist voll.
        Check(v.PreviewBees(id,"bee_candle").Problem=="Im Lager ist kein Platz für Kerzen frei.","Volles Lager");  // ↳ Restwachs reicht, aber keine Kerze hätte Platz.
        v.F.House["carrot"][0]=0;Work(v,id,"bee_give");  // ↳ Platz frei, das Volk geht an den Imkerverein.
        var second=v.PreviewBees(id,"bee_candle");  // ↳ Zweiter Gang an der leeren Beute.
        Check(second.Ok&&second.Plates==2&&second.Units==7,"Vorschau des zweiten Gangs");  // ↳ 80 g Rest und zwei Platten reichen für sieben Kerzen.
        Work(v,id,"bee_candle");  // ↳ Zweiter Gang mit Heimweg.
        Check(a.Drip==0&&a.Candles==15&&v.F.Amount("wachs")==0&&v.F.Amount("kerze")==15&&v.PreviewBees(id,"bee_candle").Problem==none,"Zweiter Gang ohne Rest");  // ↳ Alles Wachs steckt in den Kerzen.
        v=Reload(v);a=v.S.Apiary!;  // ↳ Gültig gespeichert.
        void Bad(Action change,Action undo,string what){change();Reject(v,what);undo();}  // ↳ Ändern, Ablehnung prüfen, zurücksetzen.
        Bad(()=>a.Drip=Apiary.DripLimit,()=>a.Drip=0,"Ziehtopf über dem Rest eines Gangs");  // ↳ Mehr Restwachs kann kein Gang hinterlassen.
        Bad(()=>a.Drip=-1,()=>a.Drip=0,"negativer Ziehtopf");  // ↳ Kein Wachs unter null.
        Bad(()=>a.Candles++,()=>a.Candles--,"Kerze ohne Charge");  // ↳ Mehr Kerzen als gesammelt.
        Bad(()=>{a.Candles+=10;v.F.Collection["kerze"]+=10;},()=>{a.Candles-=10;v.F.Collection["kerze"]-=10;},"Kerzen ohne Wachs");  // ↳ Mehr Wachs in Kerzen als je geerntet.
        Reload(v);  // ↳ Der zurückgesetzte Stand ist wieder gültig.
        Check(v.GiftChoices(4).Any(c=>c.Item=="kerze"&&c.Free>0&&c.Block==""),"Kerzen als Geschenk");  // ↳ Wie jedes Hoferzeugnis frei für ein Geschenk im Dorf.
        decimal earned=0;int sold=0;  // ↳ Erlös am Dorfmarkt.
        foreach(var l in v.S.Lots.Where(l=>l.K=="kerze").ToArray())  // ↳ Kerzen anbieten.
            if(Sell(v,l) is {} t){earned+=t.Price;sold+=t.Units;}  // ↳ Verkauf mit Weg.
        Check(sold>0&&earned>0,"Kerzen am Dorfmarkt");  // ↳ Der Wochenmarkt nimmt Kerzen.
        Proven.Mark(ContentProof.Apiary,"rezept.kerze","ware.kerze");  // ↳ Kerzen gezogen, geladen und verkauft (BP-115.07).
        EnterpriseTests.Audit(v,paid);  // ↳ Hofbuch und Kasse stimmen bis auf die Einlage der Probe überein.
        Console.WriteLine($"OK KERZEN · {first.Units} Kerzen aus {first.Plates} Wachsplatten für {Euro.Show(first.Cost)} Dochte, 80 g Restwachs im Ziehtopf, zweiter Gang {second.Units} Kerzen aus {second.Plates} Platten ohne Rest an leerer Beute, im Winter vorn im Weltmenü, volles Lager gesperrt, Heimweg nach Laden gleich, 4 Eingriffe abgelehnt, als Geschenk wählbar, {sold} Kerzen für {Euro.Show(earned)} am Dorfmarkt");  // ↳ Nachweis im Kernlauf.
    }  // ↳ Ende von Candles

    // Zwei Jahre mit einem Volk ab dem ersten Frühlingstag: Durchsicht vor jeder Ernte ab einem Kilo, Verkauf am Dorfmarkt,
    // Winterfutter im Spätherbst. Der Ableger bringt im ersten Jahr wenig, das eingewinterte Volk im zweiten mehr.
    // Jede Woche neu geladen, jeder Tag mit Kassenbilanz.
    static void Year(){  // ↳ Spielerweg über acht Jahreszeiten.
        var v=Valley.Create(263);v.F.Money=600;  // ↳ Startgeld für Stand, Volk und Gläser.
        int id=Stand(v);Work(v,id,"bee_buy");  // ↳ Stand und Volk am ersten Tag.
        decimal income=0,cost=0,supplies=0;int harvests=0,feeds=0,sold=0;long first=0;  // ↳ Erlöse, alle Kosten und davon Gläser und Futter, Gläser im ersten Jahr.
        for(int day=1;day<=8*v.F.Options.Length;day++){  // ↳ Zwei ganze Jahre.
            if(day==4*v.F.Options.Length+1)first=v.S.Apiary!.Jars;  // ↳ Ertrag des Ablegers im ersten Jahr.
            decimal spent=v.F.Log.Cost;  // ↳ Kosten des Tages vor den Arbeiten am Stand.
            if(v.Colony(id) is {Empty:false,Honey:>=Apiary.MinHarvest}&&v.PreviewBees(id,"bee_check").Ok)Work(v,id,"bee_check");  // ↳ Durchsicht vor der Ernte.
            if(v.PreviewBees(id,"bee_harvest").Ok){Work(v,id,"bee_harvest");harvests++;}  // ↳ Ernte, wenn möglich.
            if(v.F.Season==2&&v.SeasonPart>=50&&v.Colony(id) is {Empty:false} c&&c.Food<10000&&v.PreviewBees(id,"bee_feed").Ok){Work(v,id,"bee_feed");feeds++;}  // ↳ Winterfutter im Spätherbst.
            foreach(var l in v.S.Lots.Where(l=>Apiary.IsGood(l.K)).ToArray())  // ↳ Honig und Wachs anbieten.
                if(Sell(v,l) is {} t){income+=t.Price;sold+=t.Units;}  // ↳ Eine Portion je Charge und Tag.
            supplies+=v.F.Log.Cost-spent;cost+=v.F.Log.Cost;  // ↳ Gläser und Futter des Tages, dazu alle übrigen Kosten.
            Do(v.Finish());  // ↳ Tagesabschluss mit Nachtlauf.
            Check(v.F.Money==600+income-cost,$"Kassenbilanz Tag {day}");  // ↳ Kein Geld ohne Beleg.
            if(day%7==0)v=Reload(v);  // ↳ Jede Woche über das Speicherformat.
        }  // ↳ Ende des Jahres.
        var a=v.S.Apiary!;var h=v.Colony(id)!;  // ↳ Stand nach einem Jahr.
        Check(first>=12&&a.Jars-first>first&&!h.Empty&&a.Lost==0,"Ertragsjahre");  // ↳ Der Ableger bringt drei Kilo, das zweite Jahr mehr, das Volk lebt.
        Check(sold>0&&income>supplies,"Honig trägt Gläser und Futter");  // ↳ Der Verkauf deckt die laufenden Kosten.
        Console.WriteLine($"OK BIENENJAHRE · {harvests} Ernten mit {first} Gläsern im ersten und {a.Jars-first} im zweiten Jahr, {a.Plates} Wachsplatten, {feeds} Futtergaben, {sold} Stück für {Euro.Show(income)} verkauft, {Euro.Show(supplies)} für Gläser und Futter, Volk nach dem zweiten Winter mit {Apiary.Count(h.Bees)} Bienen");  // ↳ Nachweis im Kernlauf.
    }  // ↳ Ende von Year

    // Handgriffe im Weltmenü sind dieselben Arbeiten wie im Fenster. Die Vorschau ändert nichts, ein Sperrgrund ist der
    // Grund des Befehls, und Dauer und Geld treffen die Ankündigung wie bei den übrigen Handgriffen.
    static void Handles(){  // ↳ Ein leerer und ein besetzter Stand.
        var v=Valley.Create(263);v.F.Money=1000;  // ↳ Genug Geld für Stände, Volk und Gläser.
        int empty=Stand(v),full=Stand(v);Work(v,full,"bee_buy");  // ↳ Ein Stand bleibt leer, einer bekommt ein Volk.
        var h=v.Colony(full)!;h.Bees=30000;h.Stores=8000;h.Honey=6000;  // ↳ Starkes Volk mit erntbarem Honig, gültiger Spielstand.
        int shown=0,done=0,blocked=0;  // ↳ Zähler für die Ausgabe.
        foreach(int id in new[]{empty,full}){  // ↳ Beide Stände.
            byte[] before=ValleyStore.Encode(v);int revision=v.Revision;  // ↳ Stand vor der Vorschau.
            var list=v.ActionsAt(id);  // ↳ Die Zeilen des Weltmenüs.
            Check(v.Revision==revision&&before.AsSpan().SequenceEqual(ValleyStore.Encode(v))&&v.Player.Jobs.Count==0,"Vorschau ohne Wirkung");  // ↳ Nichts vorgemerkt oder gebucht.
            Check(list.Count>1&&list[^1].Key=="walk"&&list.Count(a=>a.Primary)<=1&&list.SkipLast(1).All(a=>Apiary.Job(a.Key)),"Zeilen am Stand");  // ↳ Imkereiarbeiten und der Weg dorthin.
            foreach(var a in list.SkipLast(1)){  // ↳ Jede Arbeit einzeln.
                shown++;  // ↳ Gezeigte Zeile.
                Check(a.Ready?a.Reason==""&&a.Effect!="":a.Reason==v.PreviewBees(id,a.Key).Problem,$"Zeile {a.Key}");  // ↳ Wirkung oder Grund aus dem Kern.
                if(!a.Ready){var r=v.Perform(id,a.Key);Check(!r.Ok&&r.Message==a.Reason,$"Sperrgrund {a.Key}");blocked++;continue;}  // ↳ Der Befehl nennt denselben Grund.
                var copy=Reload(v);double start=copy.F.Day*1440d+copy.F.Minutes;decimal money=copy.F.Money;  // ↳ Ausführung auf einer geladenen Kopie.
                Do(copy.Perform(id,a.Key));var job=copy.Player.Jobs[^1];  // ↳ Über den Handgriff vormerken.
                for(int i=0;i<40000&&copy.Player.Jobs.Any(j=>ReferenceEquals(j,job));i++)copy.Advance(.05);  // ↳ Bis die Arbeit erledigt ist.
                double took=copy.F.Day*1440d+copy.F.Minutes-start;  // ↳ Gebrauchte Spielminuten.
                Check(Math.Abs(took-a.Minutes)<=.5&&money-copy.F.Money==a.Money,$"{a.Key} · {took:0.00} statt {a.Minutes:0.00} min, {money-copy.F.Money} statt {a.Money} €");  // ↳ Wie angekündigt.
                done++;  // ↳ Ausgeführte Zeile.
            }  // ↳ Ende der Arbeiten.
        }  // ↳ Ende der Stände.
        Check(v.ActionsAt(empty).Single(a=>a.Primary).Key=="bee_buy"&&v.ActionsAt(full).Single(a=>a.Primary).Key=="bee_check","Erst einsetzen, vor der Ernte durchsehen");  // ↳ Naheliegender Schritt.
        Work(v,full,"bee_check");  // ↳ Durchsicht am Stand.
        Check(v.ActionsAt(full).Single(a=>a.Primary).Key=="bee_harvest","Nach der Durchsicht ernten");  // ↳ Danach steht die Ernte vorn.
        Console.WriteLine($"OK BIENEN IM WELTMENÜ · {shown} Handgriffe an 2 Ständen ohne Wirkung der Vorschau, {done} wie angekündigt ausgeführt, {blocked} mit dem Grund des Befehls gesperrt, erst Durchsicht, dann Ernte");  // ↳ Ergebnis.
    }  // ↳ Ende von Handles

    internal static void Run(){  // ↳ Alle Proben in fester Reihenfolge.
        Start();Harvest();Forage();Winter();Hunger();Give();Rules();Catalog();Handles();Candles();Year();  // ↳ Vom ersten Stand über das Weltmenü und die Kerzen bis zum ganzen Jahr.
        Console.WriteLine($"OK TESTNACHWEIS IMKEREI · {Proven.Settle(ContentProof.Apiary)} Katalogkarten mit Bienenstand, Volk, Honig, Wachs, Kerzen, Verkauf und Laden");  // ↳ Vergleicht Nachweis und Durchlauf der Imkerei (BP-115.07).
    }  // ↳ Ende von Run
}  // ↳ Ende von ApiaryTests
