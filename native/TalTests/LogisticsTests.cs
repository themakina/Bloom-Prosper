using Bloom;  // ↳ Importiert Bloom
using Tal;  // ↳ Importiert Tal
using System.Diagnostics;  // ↳ Importiert System.Diagnostics
using System.Text.Json;  // ↳ Importiert System.Text.Json

public static partial class LogisticsTests  // ↳ Definiert die Klasse LogisticsTests
{  // ↳ Beginn von LogisticsTests
    static void Check(bool ok,string msg){  // ↳ Definiert die Aktion Check
        if(!ok)throw new InvalidOperationException("Frische · "+msg);  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls !ok
    }  // ↳ Ende von Check
    static void Yes(Result r)=>Check(r.Ok,r.Message);  // ↳ Yes liefert Check(r.Ok,r.Message)
    static void Until(Valley v,Func<bool> ready){  // ↳ Definiert die Aktion Until
        for(int i=0;i<6000&&!ready();i++)v.Advance(.05);  // ↳ Wiederholt den Schritt, solange i<6000&&!ready()
        Check(ready(),"Zeitüberschreitung "+v.Message);  // ↳ Prüft ready()
    }  // ↳ Ende von Until
    static void Work(Valley v,Result r){  // ↳ Definiert die Aktion Work
        Yes(r);Until(v,()=>!v.Busy&&v.Player.Next==null&&v.Helper.Next==null);  // ↳ Ruft Yes mit r auf
    }  // ↳ Ende von Work
    static Valley Reload(Valley v){  // ↳ Definiert Reload mit Rückgabetyp Valley
        byte[] raw=ValleyStore.Encode(v);  // ↳ Initialisiert raw mit ValleyStore.Encode(v)
        var w=ValleyStore.Decode(raw);  // ↳ Initialisiert w mit ValleyStore.Decode(raw)
        Check(raw.SequenceEqual(ValleyStore.Encode(w)),"Speicherprobe");  // ↳ Prüft „Speicherprobe“
        return w;  // ↳ Liefert w
    }  // ↳ Ende von Reload
    static void Corrupt(Valley v,Action<Valley> damage){  // ↳ Definiert die Aktion Corrupt
        var w=Reload(v);damage(w);  // ↳ Initialisiert w mit Reload(v)
        try{ValleyStore.Encode(w);}catch(InvalidDataException){return;}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        throw new Exception("Beschädigung angenommen");  // ↳ Lehnt die Eingabe mit Exception ab
    }  // ↳ Ende von Corrupt
    // Counted test deliveries, separate from the hand-start exercise below.
    static int Supply(Valley v,string k,int n=1,string? cultivar=null){  // ↳ Definiert Supply mit Rückgabetyp int
        int days=cultivar==null?Valley.ShelfLife(k):Valley.Library.Varieties[cultivar].Orchard!.Keep;  // ↳ Initialisiert days mit je nach cultivar==null entweder Valley.ShelfLife… oder Valley.Library…
        int id=v.F.Next++;  // ↳ Initialisiert id mit v.F.Next++
        Check(v.F.Free(true)>=n,"Testlager");  // ↳ Prüft „Testlager“
        v.F.Bag[k][1]+=n;  // ↳ Ergänzt v.F.Bag[k][1] um n
        v.S.Lots.Add(new(id,k,1,n,v.F.Day,v.F.Day+days-1){Cultivar=cultivar});return id;  // ↳ Ergänzt new(id,k,1,n,v.F.Day,v.F.Day… in v.S.Lots
    }  // ↳ Ende von Supply
    static int Build(Valley v,Cell spot,bool solar=false){  // ↳ Definiert Build mit Rückgabetyp int
        Yes(v.Build("shed",spot));int id=v.At(spot)!.Id;  // ↳ Ruft Yes mit v.Build("shed",spot) auf
        Yes(v.Install(id));if(solar)Yes(v.Install(id,true));  // ↳ Ruft Yes mit v.Install(id) auf
        Yes(v.ConfigureCold(id,2,200));return id;  // ↳ Ruft Yes auf
    }  // ↳ Ende von Build
    static void Send(Valley v,Shipment q){  // ↳ Definiert die Aktion Send
        var m=v.PlanFreight(q);Check(m.CanStart,m.Reason);Work(v,v.Send(m));  // ↳ Initialisiert m mit v.PlanFreight(q)
    }  // ↳ Ende von Send
    static void ScarcePantry(){  // ↳ Bei regionaler Knappheit darf ein Haushalt sechs Stück auf einmal einkaufen.
        var v=Valley.Create(263);Yes(v.SetDryRule(3));Yes(v.SetWetRule(3));  // ↳ Eine saisonale Versorgungslücke über das normale Wetter aufbauen.
        for(int day=1;day<=22;day++){  // ↳ Beim Sommertermin hat Haushalt zwei fünf Stück Grundbedarf.
            v.F.Forecast=day<=5||day>=19?"rain":"sun";Yes(v.Finish());  // ↳ Die beiden Schlechtwetterphasen begründen die Zusatznachfrage.
        }  // ↳ Ab hier nur die bestätigte Lieferung betrachten.
        Check(v.Demand(2)==6&&v.Pantry(2)==0,"Fünf Stück Bedarf plus ein Stück wegen knapper Versorgung");  // ↳ Der Vorrat ist vor der Fahrt leer.
        Supply(v,"apple",6);decimal cash=v.F.Money,wallet=v.S.People[2].Wallet;  // ↳ Eine reale Charge und die Konten beider Seiten festhalten.
        var plan=v.PlanFreight(new(0,Valley.Village,6,Mask:1));  // ↳ Ausschließlich den Haushalt mit Zusatzbedarf anfahren.
        Check(plan.Count==6&&plan.CanStart&&plan.Value>0,"Sechs Stück auf demselben Ladeschein");  // ↳ Es darf kein anderer Haushalt die letzte Einheit übernehmen.
        Work(v,v.Send(plan));v=Reload(v);  // ↳ Direkt nach der bezahlten Lieferung muss der Hof speicherbar sein.
        Check(v.Demand(2)==0&&v.Pantry(2)==6&&v.Ledger.Bought[0]==6&&v.Stock==0&&  // ↳ Gesamtvorrat und heutige Abnahme stimmen überein.
            v.F.Money==cash+plan.Value&&v.S.People[2].Wallet==wallet-plan.Value,"Ladung und beide Konten nach Laden");  // ↳ Keinen Umsatz ein zweites Mal buchen.
        Corrupt(v,w=>w.Ledger.Bought[0]=7);Corrupt(v,w=>w.Ledger.Bought[1]=1);  // ↳ Weder Überfüllung noch fremde Vorräte gelten als gültiger Kauf.
        Yes(v.SetDryRule(0));Yes(v.SetWetRule(0));v=Reload(v);  // ↳ Eine spätere Änderung der Regeln widerruft die ausgeführte Abnahme nicht.
        Yes(v.Finish());v=Reload(v);  // ↳ Der Tageswechsel verbraucht einen Teil und setzt die Tagesmenge zurück.
        Check(v.Pantry(2)==3&&v.Ledger.Bought[0]==0,"Drei Stück Vorrat, heute noch kein Einkauf");  // ↳ Derselbe Haushalt hat die drei übrigen Stücke vom Vortag.
        Corrupt(v,w=>w.Ledger.Bought[0]=1);  // ↳ Kein neuer Tageskauf ohne heutige Ware.
        Console.WriteLine("OK HAUSHALTSVORRAT · sechs Äpfel bei Knappheit bezahlt, Regelwechsel und Laden, drei am nächsten Tag, fremde und ältere Ware abgewiesen");  // ↳ Verknüpft Nachfrage, Zahlung, Vorrat und Spielstand.
    }  // ↳ Ende der Probe an der tatsächlichen Kapazitätsgrenze.
    public static void Run(){  // ↳ Definiert die Aktion Run
        ScarcePantry();  // ↳ Prüft die vom Spiel selbst erreichbare Höchstmenge auch im vollständigen Kernlauf.
        LotChecks();HandStart();CoolingChoices();DispatchChoices();Refrigeration();Deliveries();Kitchen();TimeLimits();PremiumAndPantry();WasteCycle();Templates();ReviewTests();SalesPaths();  // ↳ Ruft LotChecks auf
    }  // ↳ Ende von Run
    static void ReviewTests(){  // ↳ Definiert die Aktion ReviewTests
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        var empty=ValleyStore.Encode(v);  // ↳ Initialisiert empty mit ValleyStore.Encode(v)
        Check(v.Review(7) is {Comparable:false,Days.Length:0}&&v.ForecastNight().Items.Length==0&&empty.SequenceEqual(ValleyStore.Encode(v)),"Leere Übersicht schreibt");  // ↳ Prüft „Leere Übersicht schreibt“
        Yes(v.SavePhase(new("shed",[new(4,3)])));  // ↳ Ruft Yes auf
        Check(!v.RemovePhase(-1).Ok&&v.PhaseCount==1,"Kein fremder Entwurf");  // ↳ Prüft „Kein fremder Entwurf“
        Yes(v.RemovePhase(0));  // ↳ Ruft Yes mit v.RemovePhase(0) auf
        Check(v.PhaseCount==0&&empty.SequenceEqual(ValleyStore.Encode(v)),"Keine Buchung für zurückgenommene Bauplanung");  // ↳ Prüft „Keine Buchung für zurückgenommene Bauplanung“
        v.F.Money=450;  // ↳ Setzt v.F.Money auf 450
        var depot=Build(v,new(4,3));  // ↳ Initialisiert depot mit Build(v,new(4,3))
        Yes(v.InstallBin());  // ↳ Ruft Yes mit v.InstallBin() auf
        for(int i=0;i<6;i++)Supply(v,"carp");  // ↳ Wiederholt den Schritt, solange i<6
        for(int i=0;i<4;i++)Supply(v,"berry");  // ↳ Wiederholt den Schritt, solange i<4
        Send(v,new(0,depot,4));  // ↳ Ruft Send auf
        Yes(v.Finish());v=Reload(v);  // ↳ Ruft Yes mit v.Finish() auf
        var fingerprint=ValleyStore.Encode(v);  // ↳ Initialisiert fingerprint mit ValleyStore.Encode(v)
        var plan=v.ForecastNight();  // ↳ Initialisiert plan mit v.ForecastNight()
        Check(plan.Saved==4&&plan.Loss==2&&plan.Cost>0&&plan.Denied==0&&plan.Recovered==0&&fingerprint.SequenceEqual(ValleyStore.Encode(v)),"Vorschau Kühlstrom");  // ↳ Prüft „Vorschau Kühlstrom“
        var clone=Reload(v);Yes(clone.ConfigureCold(depot,2,0));  // ↳ Initialisiert clone mit Reload(v)
        var alternate=clone.ForecastNight();  // ↳ Initialisiert alternate mit clone.ForecastNight()
        Check(alternate.Loss==6&&alternate.Denied==1&&alternate.Cost==0,"Sperrgrenze Prognose");  // ↳ Prüft „Sperrgrenze Prognose“
        Yes(clone.Finish());Check(clone.S.Spoiled==alternate.Loss,"Sperrgrenze Nacht");  // ↳ Ruft Yes mit clone.Finish() auf
        var cash=v.F.Money;  // ↳ Initialisiert cash mit v.F.Money
        Yes(v.Finish());Check(v.S.Spoiled==2&&v.Stock==8&&cash==v.F.Money+plan.Cost,"Kühlrechnung");  // ↳ Ruft Yes mit v.Finish() auf
        var tomorrow=v.ForecastNight();  // ↳ Initialisiert tomorrow mit v.ForecastNight()
        Check(tomorrow.Recovered==4,"Reststoffe Vorschau");  // ↳ Prüft „Reststoffe Vorschau“
        Send(v,new(depot,-1,3));  // ↳ Ruft Send auf
        var changed=v.ForecastNight();  // ↳ Initialisiert changed mit v.ForecastNight()
        int lost=v.S.Spoiled;  // ↳ Initialisiert lost mit v.S.Spoiled
        Yes(v.Finish());  // ↳ Ruft Yes mit v.Finish() auf
        Check(v.Bin!.Recovered==changed.Recovered&&v.S.Spoiled==lost+changed.Loss,"Handel öffnet neue Vorschau");  // ↳ Prüft „Handel öffnet neue Vorschau“
        for(int i=3;i<14;i++)Yes(v.Finish());  // ↳ Wiederholt den Schritt, solange i<14
        v=Reload(v);fingerprint=ValleyStore.Encode(v);  // ↳ Setzt v auf Reload(v)
        var a=v.Review(7,7);var b=v.Review(7);  // ↳ Initialisiert a mit v.Review(7,7)
        Check(a.Days.Length==7&&a.Days[0].Day==1&&!a.Comparable&&a.Opening==450&&a.Gain>0&&a.Cost>0&&a.Opening+a.Change==a.Closing,"Erste Woche");  // ↳ Prüft „Erste Woche“
        Check(b.Days.Length==7&&b.Days[^1].Day==14&&b.Comparable&&b.Opening==a.Closing&&b.Delta==b.Change-a.Change&&b.Closing==v.F.Money,"Folgewoche");  // ↳ Prüft „Folgewoche“
        Check(b.Lines.Any(x=>x.FormerGain>0&&x.Gain==0)&&b.Lines.Sum(l=>l.Delta)==b.Delta&&fingerprint.SequenceEqual(ValleyStore.Encode(v)),"Entfallene Konten und Vorschau");  // ↳ Prüft „Entfallene Konten und Vorschau“
        for(int i=0;i<115;i++)Yes(v.Finish());  // ↳ Wiederholt den Schritt, solange i<115
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Check(v.Review(56) is {Comparable:true,Change:0}&&v.Review(28,84).Days.First().Day==18&&v.Review(7,112).Days.Length==0,"Rollierendes Archiv");  // ↳ Prüft „Rollierendes Archiv“
        Console.WriteLine($"OK Hofbuch · 4 Fische länger haltbar, 2 fällig, 6 ohne Strom, 4 Reste · Anfang {a.Opening:F2} EUR, Ende {b.Closing:F2} EUR · Vorperiode, 112 Tage");  // ↳ Gibt $"OK Hofbuch · 4 Fische länger… aus
    }  // ↳ Ende von ReviewTests
    static void HandStart(){  // ↳ Definiert die Aktion HandStart
        var v=Valley.Create(263);var point=new Cell(0,0);  // ↳ Initialisiert v mit Valley.Create(263)
        Check(v.S.Flow==null&&v.F.Money==32&&!v.Install(v.Home.Id).Ok&&!v.PlanFreight(new(0,-1,6)).CanStart,"Handstart");  // ↳ Prüft „Handstart“
        Work(v,v.Order("hoe",point));Work(v,v.Order("sow",point,"radish"));Work(v,v.Order("water",point));  // ↳ Ruft Work auf
        Yes(v.Finish());Yes(v.Finish());Work(v,v.Order("harvest",point));  // ↳ Ruft Yes mit v.Finish() auf
        var lot=v.S.Lots.Single();  // ↳ Initialisiert lot mit den eindeutigen Treffer aus v.S.Lots
        Check(lot.Source==v.At(point)!.Id,"Beet fehlt");  // ↳ Prüft „Beet fehlt“
        var cash=v.F.Money;var wallet=v.Buyers.Sum(a=>a.Wallet);  // ↳ Initialisiert cash mit v.F.Money
        var order=v.PlanFreight(new(0,-1,1));  // ↳ Initialisiert order mit v.PlanFreight(new(0,-1,1))
        Work(v,v.Send(order));  // ↳ Ruft Work auf
        Check(v.F.Money==cash+order.Value&&wallet-v.Buyers.Sum(a=>a.Wallet)==order.Value&&v.Stock==0&&  // ↳ Prüft „Übergabe“
            v.Ledger.Receipts.Single().Goods.Single().Source==lot.Source,"Übergabe");  // ↳ Verknüpft die Teilausdrücke mit ==
        Reload(v);  // ↳ Lädt v neu
        Console.WriteLine($"OK Handrunde · 32,00 EUR, Radieschen vom Beet bis zur Haustür · {order.Value:F2} EUR aus Haushaltskasse · {order.Metres:F1} m");  // ↳ Gibt $"OK Handrunde · 32,00 EUR,… aus
    }  // ↳ Ende von HandStart
    static void Refrigeration(){  // ↳ Definiert die Aktion Refrigeration
        var v=Valley.Create(263);v.F.Money=500;  // ↳ Initialisiert v mit Valley.Create(263)
        int id=Build(v,new(4,3)),other=Build(v,new(-6,4));  // ↳ Legt id, other vom Typ int an
        Check(!v.Install(id).Ok&&!v.ConfigureCold(id,3,200).Ok&&!v.ConfigureCold(id,0,-1).Ok,"Ausbaugrenze");  // ↳ Prüft „Ausbaugrenze“
        int a=Supply(v,"apple",5,"sort.discovery");  // ↳ Initialisiert a mit Supply(v,"apple",5,"sort.discovery")
        var before=ValleyStore.Encode(v);var q=v.PlanFreight(new(0,id,3,Lot:a));  // ↳ Initialisiert before mit ValleyStore.Encode(v)
        Check(q.CanStart&&before.SequenceEqual(ValleyStore.Encode(v)),"Vorschau verändert Welt");  // ↳ Prüft „Vorschau verändert Welt“
        Yes(v.Send(q));Check(v.AvailableStock("apple",1)==2&&!v.Order("walk",new(1,1)).Ok,"Reservierung");  // ↳ Ruft Yes mit v.Send(q) auf
        Until(v,()=>v.Trip!.Loaded&&v.Player.Next!=null);v=Reload(v);  // ↳ Ruft Until auf
        Check(v.Stored(id)==0&&!v.StripCold(id).Ok,"keine Fernbewegung");  // ↳ Prüft „keine Fernbewegung“
        Until(v,()=>!v.Busy);  // ↳ Ruft Until auf
        Check(v.Stored(id)==3&&v.Stored(0)==2&&v.S.Lots.All(l=>l.Origin==a),"Teilung");  // ↳ Prüft „Teilung“
        Check(!v.Dismantle(id).Ok&&!v.StripCold(id).Ok&&!v.Build("shed",new(4,2),moving:id).Ok,"Leeren vor Umbau");  // ↳ Prüft „Leeren vor Umbau“
        Yes(v.ConfigureCold(id,2,0));var stalled=v.CoolingPlan().Single(r=>r.Site==id);  // ↳ Ruft Yes auf
        decimal wallet=v.F.Money;  // ↳ Initialisiert wallet mit v.F.Money
        Yes(v.Finish());Check(!stalled.Enabled&&v.F.Money==wallet&&v.Ledger.Meter[0].Stopped==1,"Limit");  // ↳ Ruft Yes mit v.Finish() auf
        Yes(v.ConfigureCold(id,2,200));Yes(v.Finish());Yes(v.Finish());  // ↳ Ruft Yes auf
        Check(v.S.Spoiled==2&&v.Stock==3&&v.F.Money==wallet-v.Ledger.Paid&&v.Ledger.Paid>0,"Kühlwirkung");  // ↳ Prüft „Kühlwirkung“
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Corrupt(v,w=>w.S.Lots[0]=w.S.Lots[0] with{Store=w.Home.Id});  // ↳ Ruft Corrupt auf
        Corrupt(v,w=>w.S.Lots[0]=w.S.Lots[0] with{Cooling=99});  // ↳ Ruft Corrupt auf
        Corrupt(v,w=>w.S.Lots[0]=w.S.Lots[0] with{Until=600});  // ↳ Ruft Corrupt auf
        Corrupt(v,w=>w.Cold(id)!.Racks=3);  // ↳ Ruft Corrupt auf
        Send(v,new(id,other,2));Send(v,new(other,0,2));Send(v,new(id,0,1));  // ↳ Ruft Send auf
        Check(v.AvailableStock("apple",1)==3&&v.S.Lots.All(x=>x.Origin==a&&x.Until==4),"Ablauf nach Umlagerung");  // ↳ Prüft „Ablauf nach Umlagerung“
        Yes(v.StripCold(id));Yes(v.Dismantle(id));  // ↳ Ruft Yes mit v.StripCold(id) auf
        Yes(v.Finish());Check(v.Stock==0&&v.S.Spoiled==5,"Kein Frische-Reset");  // ↳ Ruft Yes mit v.Finish() auf
        v=Valley.Create(263);v.F.Money=500;id=Build(v,new(4,3),true);  // ↳ Setzt v auf Valley.Create(263)
        Supply(v,"carp");Send(v,new(0,id,1));var energy=v.CoolingPlan().Single();  // ↳ Ruft Supply auf
        Check(energy.Sun>0&&energy.Grid+energy.Sun==energy.Load&&energy.Cost==Euro.Round(energy.Grid*Valley.Cooler.Tariff),"Solardach");  // ↳ Prüft „Solardach“
        Yes(v.Finish());Yes(v.Finish());Check(v.Stock==1&&v.Ledger.SelfUsed>0,"Fisch bleibt erhalten");  // ↳ Ruft Yes mit v.Finish() auf
        Yes(v.Finish());Yes(v.Finish());Yes(v.Finish());Check(v.Stock==0&&v.Ledger.Lost==1,"Kein ewiges Fischlager");  // ↳ Ruft Yes mit v.Finish() auf
        v=Valley.Create(263);v.F.Money=500;id=Build(v,new(4,3));  // ↳ Setzt v auf Valley.Create(263)
        for(int i=0;i<13;i++)Supply(v,"egg");  // ↳ Wiederholt den Schritt, solange i<13
        Work(v,v.Upgrade());Send(v,new(0,id,14));  // ↳ Ruft Work auf
        Check(v.Stored(id)==12&&v.Stored(0)==1&&!v.PlanFreight(new(0,id,1)).CanStart,"Regalplatz");  // ↳ Prüft „Regalplatz“
        v.F.Money=0;Yes(v.Finish());Check(v.Ledger.Paid==0&&v.Ledger.Meter.Single().Stopped==1&&v.F.Money==0,"Kein Kredit");  // ↳ Setzt v.F.Money auf 0
        Yes(v.ConfigureCold(id,0,200));Yes(v.Finish());Check(v.Ledger.Meter[0].Usage==0,"Ausschalten");  // ↳ Ruft Yes auf
        Reload(v);  // ↳ Lädt v neu
        Console.WriteLine("OK Kühlkette · Teilmenge, zwei Standorte, voller Schrank, Solardach, Tarif, Limit, leere Kasse, Rückbau, Apfel und Fisch bis Verderb");  // ↳ Gibt "OK Kühlkette · Teilmenge, zwei… aus
    }  // ↳ Ende von Refrigeration
    static void FinishRecall(Valley v,int depot){  // ↳ Eine bereits teilverkaufte Dorfrunde auf dem Rückweg erneut abbrechen.
        Until(v,()=>v.Helper.At==v.By(depot)!.Door&&v.Helper.Work>0);  // ↳ Die erste Einlagerungsbewegung am richtigen Schuppen abwarten.
        v=Reload(v);var cargo=v.Trip!.Lines.ToArray();  // ↳ Die ursprüngliche Restladung und die laufende Arbeit getrennt prüfen.
        double work=v.Helper.Work;decimal cash=v.F.Money;int sold=v.Ledger.Sales;  // ↳ Der bereits abgeschlossene Verkauf darf nicht rückgängig werden.
        v.Cancel(true);v.Cancel(true);  // ↳ Auch bei wiederholtem Stopp muss die Einlagerung weiterlaufen.
        Check(v.Helper.Work==work&&v.Trip is {Returning:true} trip&&trip.Lines.SequenceEqual(cargo),"Einlagerungsfortschritt beim erneuten Stopp");  // ↳ Einen Neustart des Handgriffs oder eine vorzeitige Freigabe erkennen.
        var request=new Shipment(depot,0,Valley.HandLimit,true);  // ↳ Die Restladung anschließend in die Gegenrichtung ins Hoflager bringen.
        Check(!v.PlanFreight(request).CanStart&&cargo.All(x=>v.Uncommitted(v.FindLot(x.Lot)!)==0),"Keine zweite Fahrt mit der Rückladung");  // ↳ Bis zur Rückgabe bleibt jedes Stück an den alten Weg gebunden.
        v=Reload(v);Until(v,()=>!v.Busy);  // ↳ Den begonnenen Schritt nach dem Laden nur einmal abschließen.
        int left=cargo.Sum(x=>x.N);  // ↳ Für die neue Fahrt ist höchstens die Handtraglast verfügbar.
        var back=v.PlanFreight(request);  // ↳ Erst nach der Entladung darf eine neue Tour geplant werden.
        Check(back.CanStart&&back.Count==Math.Min(left,request.Limit),"Rückladung wieder disponierbar");  // ↳ Teilmengen spätestens nach der Rückgabe freigeben.
        Work(v,v.Send(back));v=Reload(v);  // ↳ Den umgekehrten Weg wirklich ausführen.
        Check(v.Stored(0)==back.Count&&v.Stored(depot)==left-back.Count&&v.F.Money==cash&&v.Ledger.Sales==sold,"Umbuchung nach Teilabbruch");  // ↳ Die beiden Lager und den bereits erzielten Erlös vergleichen.
        Console.WriteLine($"OK RÜCKLADUNG · Mira, {sold} verkauft, {left} zurück, Doppelstopp beim Einlagern, geladen, {back.Count} neu ins Hoflager");  // ↳ Freie Ware und unveränderte Verkäufe gemeinsam belegen.
    }  // ↳ Ende der wiederholten Abbruchprobe.

    static void Deliveries(){  // ↳ Definiert die Aktion Deliveries
        var v=Valley.Create(263);v.F.Money=500;  // ↳ Initialisiert v mit Valley.Create(263)
        int id=Build(v,new(4,3));Yes(v.Upgrade());Yes(v.Hire());  // ↳ Initialisiert id mit Build(v,new(4,3))
        Supply(v,"apple",6,"sort.grieve");  // ↳ Ruft Supply auf
        for(int i=0;i<3;i++){Supply(v,"egg");Supply(v,"radish");}  // ↳ Wiederholt den Schritt, solange i<3
        Send(v,new(0,id,12));  // ↳ Ruft Send auf
        var before=ValleyStore.Encode(v);  // ↳ Initialisiert before mit ValleyStore.Encode(v)
        var options=new Shipment(id,-1,12,true);  // ↳ Initialisiert options mit ein neues Objekt vom Typ Shipment
        var plan=v.PlanFreight(options);var revenue=v.PlanFreight(options with{Fastest=false});  // ↳ Initialisiert plan mit v.PlanFreight(options)
        Check(plan.Count==12&&plan.Legs.Count>=4&&plan.Minutes<=revenue.Minutes+.00001&&plan.Value<=revenue.Value&&before.SequenceEqual(ValleyStore.Encode(v)),"Routenwahl");  // ↳ Prüft „Routenwahl“
        var li=plan.Lines[0];  // ↳ Initialisiert li mit plan.Lines[0]
        Check(!v.Send(plan with{Lines=[li with{Value=999}]}).Ok,"Phantompreis");  // ↳ Prüft „Phantompreis“
        Yes(v.Send(plan));Check(!v.Send(plan).Ok&&v.S.Trips==1,"Doppeltour");  // ↳ Ruft Yes mit v.Send(plan) auf
        Corrupt(v,w=>w.Trip!.Lines[0]=li with{Value=li.Value+.01m});  // ↳ Ruft Corrupt auf
        Corrupt(v,w=>w.Trip!.Lines[0]=li with{N=24});  // ↳ Ruft Corrupt auf
        Corrupt(v,w=>w.Helper.Jobs[0]=w.Helper.Jobs[0] with{Units=1});  // ↳ Ruft Corrupt auf
        v.Cancel(true);Check(v.S.Trips==0&&v.Stored(id)==12&&!v.Busy,"Abbruch vor Abholung");  // ↳ Ruft v.Cancel mit true auf
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        decimal start=v.F.Money,wallets=v.Buyers.Sum(a=>a.Wallet);  // ↳ Legt start, wallets vom Typ decimal an
        Yes(v.Send(plan));Until(v,()=>v.Trip!.Loaded&&v.Helper.Next!=null);  // ↳ Ruft Yes mit v.Send(plan) auf
        v=Reload(v);var other=Reload(v);  // ↳ Setzt v auf Reload(v)
        Until(v,()=>v.Ledger.Sales>0);  // ↳ Ruft Until auf
        v=Reload(v);int done=v.Ledger.Sales;Check(done>0&&done<12,"Teillieferung");  // ↳ Setzt v auf Reload(v)
        decimal partial=v.F.Money;v.Cancel(true);Check(v.Trip!.Returning,"Rückweg");  // ↳ Initialisiert partial mit v.F.Money
        FinishRecall(Reload(v),id);  // ↳ Die restliche Ware in einer eigenen Kopie zweimal stoppen und anschließend neu verplanen.
        v=Reload(v);Until(v,()=>!v.Busy);  // ↳ Setzt v auf Reload(v)
        Check(v.F.Money==partial&&v.Stock==12-done&&v.Stored(id)==v.Stock&&v.S.Trips==1,"Rückladung und Kasse");  // ↳ Prüft „Rückladung und Kasse“
        Until(other,()=>!other.Busy);  // ↳ Ruft Until auf
        Check(other.Ledger.Sales==12&&other.Stock==0&&start+plan.Value==other.F.Money&&  // ↳ Prüft „Sammelverkauf“
            wallets-other.Buyers.Sum(a=>a.Wallet)==plan.Value&&other.Ledger.Turnover==plan.Value,"Sammelverkauf");  // ↳ Verknüpft die Teilausdrücke mit ==
        int n=other.Buyers.Sum(a=>other.Pantry(a.Id));Check(n==12,"Vorrat der Kunden");  // ↳ Initialisiert n mit die Summe für other.Buyers
        Supply(other,"apple",3);var customer=plan.Lines[0].Person;  // ↳ Ruft Supply auf
        var test=other.PlanFreight(new(0,-1,3,Mask:1<<(customer-2)));  // ↳ Initialisiert test mit other.PlanFreight(new(0,-1,3,Mask:1<<…
        Check(test.Count<=other.Demand(customer),"Keine unbegrenzte Nachfrage");  // ↳ Prüft „Keine unbegrenzte Nachfrage“
        Yes(other.Finish());Check(other.Ledger.Food.Sum(g=>g.N)<12&&other.Ledger.Bought.Sum()==0,"Verzehr");  // ↳ Ruft Yes mit other.Finish() auf
        Reload(other);  // ↳ Lädt other neu
        Console.WriteLine($"OK Dorfrunde · Mira, {plan.Legs.Count-1} Haustüren, {plan.Count} Stück, {plan.Metres:F1} m, {plan.Value:F2} EUR · Teilabbruch nach {done} Stück, Rückweg und Wiederaufnahme");  // ↳ Gibt $"OK Dorfrunde · Mira, {plan… aus
    }  // ↳ Ende von Deliveries
    static void Kitchen(){  // ↳ Definiert die Aktion Kitchen
        var v=Valley.Create(263);v.F.Money=500;  // ↳ Initialisiert v mit Valley.Create(263)
        Yes(v.Build("kitchen",new(4,3)));int k=v.S.Workshops.Single().Id;  // ↳ Ruft Yes auf
        Yes(v.BuyPacks("pack.weit",1));int a=Supply(v,"apple",1,"sort.discovery");int b=Supply(v,"apple",1,"sort.grieve");  // ↳ Ruft Yes auf
        foreach(var recipe in Valley.Library.Recipes.Keys){  // ↳ Verarbeitet jedes recipe aus Valley.Library.Recipes.Keys
            var batch=v.ForecastBatch(recipe,1);  // ↳ Initialisiert batch mit v.ForecastBatch(recipe,1)
            Check(batch.Margin==batch.ProductValue-batch.RawValue-batch.Cost&&batch.PerNight==Euro.Round(batch.Margin/batch.Nights),"Gefäß und Rohware nur einmal ansetzen");  // ↳ Prüft „Gefäß und Rohware nur einmal ansetzen“
        }  // ↳ Ende von Schleife über Valley.Library.Recipes.Keys
        Work(v,v.Prepare(k,"apfelmus",1));v=Reload(v);  // ↳ Ruft Work auf
        Check(v.Ledger.Inputs.Single().Value.Count==2&&v.Packs.Origins.Count==0,"Mischansatz");  // ↳ Prüft „Mischansatz“
        Yes(v.Finish());Work(v,v.FetchJar(k,v.F.Kitchen.Single().Id));v=Reload(v);  // ↳ Ruft Yes mit v.Finish() auf
        Corrupt(v,w=>w.S.Lots[0].Inputs!.RemoveAt(0));  // ↳ Ruft Corrupt auf
        Corrupt(v,w=>w.S.Lots[0].Inputs![0]=w.S.Lots[0].Inputs![0] with{N=100});  // ↳ Ruft Corrupt auf
        Check(v.Ledger.Inputs.Count==0&&v.S.Lots[0].Cultivar==null,"Abholung");  // ↳ Prüft „Abholung“
        var offer=v.Offer(v.Market.Id,"apfelmus",1,1)!;  // ↳ Initialisiert offer mit v.Offer(v.Market.Id,"apfelmus",1,1)!
        Work(v,v.Ship(offer));var receipt=Reload(v).Ledger.Receipts.First();  // ↳ Ruft Work auf
        Check(receipt.Inputs.Select(x=>x.Lot).SequenceEqual([a,b])&&receipt.Value==offer.Price&&receipt.Goods[0].Source==k,"Beleg");  // ↳ Prüft „Beleg“
        Console.WriteLine("OK Herkunft · zwei Sorten, zwei Eingangschargen, Herd und Fertigware bis zum bezahlten Marktbeleg");  // ↳ Gibt "OK Herkunft · zwei Sorten, zwei… aus
    }  // ↳ Ende von Kitchen
    static void TimeLimits(){  // ↳ Definiert die Aktion TimeLimits
        var v=Valley.Create(263);v.F.Money=500;  // ↳ Initialisiert v mit Valley.Create(263)
        var id=Build(v,new(4,3));  // ↳ Initialisiert id mit Build(v,new(4,3))
        Supply(v,"carp");Supply(v,"egg");Yes(v.Finish());  // ↳ Ruft Supply auf
        v.F.Minutes=1439.8;  // ↳ Setzt v.F.Minutes auf 1439.8
        Check(!v.PlanFreight(new(0,-1,2)).CanStart,"Fristvorschau");  // ↳ Prüft „Fristvorschau“
        var plan=v.PlanFreight(new(0,id,2));Yes(v.Send(plan));  // ↳ Initialisiert plan mit v.PlanFreight(new(0,id,2))
        v.Advance(1);v=Reload(v);Until(v,()=>!v.Busy&&v.Player.Next==null);  // ↳ Rückt die Simulation um 1 vor
        Check(v.S.Spoiled==1&&v.Stock==1&&v.Stored(0)==1&&v.Stored(id)==0,"Verderb auf dem Weg");  // ↳ Prüft „Verderb auf dem Weg“
        Yes(v.Send(v.PlanFreight(new(0,-1,1))));Until(v,()=>v.Trip!.Loaded);  // ↳ Ruft Yes auf
        v.F.Minutes=1439.95;v.Advance(.1);v=Reload(v);Until(v,()=>!v.Busy);  // ↳ Setzt v.F.Minutes auf 1439.95
        Check(v.Ledger.Sales==0&&v.Stock==1&&v.Trip==null,"Nächtlicher Rückweg");  // ↳ Prüft „Nächtlicher Rückweg“
        Console.WriteLine("OK Ablauf · verspäteter Start gesperrt, Verderb bei Abholung, laufende Tour um Mitternacht ohne Geldzuwachs");  // ↳ Gibt "OK Ablauf · verspäteter Start… aus
    }  // ↳ Ende von TimeLimits

    static void PremiumAndPantry(){  // ↳ Definiert die Aktion PremiumAndPantry
        var v=Valley.Create(263);v.F.Money=350;Yes(v.Build("stand",new(0,5)));  // ↳ Initialisiert v mit Valley.Create(263)
        int id=v.At(new(0,5))!.Id;  // ↳ Initialisiert id mit v.At(new(0,5))!.Id
        Supply(v,"apple",3,"sort.discovery");  // ↳ Ruft Supply auf
        decimal basePrice=v.Game.Value("apple",1,1);  // ↳ Initialisiert basePrice mit v.Game.Value("apple",1,1)
        decimal target=Euro.Round(basePrice*1.1m)+.01m;  // ↳ Initialisiert target mit Euro.Round(basePrice*1.1m)+.01m
        var initial=ValleyStore.Encode(v);  // ↳ Initialisiert initial mit ValleyStore.Encode(v)
        var bids=v.Bids(id,"apple",1,1,target);  // ↳ Initialisiert bids mit v.Bids(id,"apple",1,1,target)
        var deal=v.StandOffer(id,"apple",1,1,false,target)!;  // ↳ Initialisiert deal mit v.StandOffer(id,"apple",1,1,false,target)!
        Check(deal!=null&&deal.Price==target&&bids.First().Accepts&&bids.Last().Limit<bids.First().Limit,"Vorzugspreis");  // ↳ Prüft „Vorzugspreis“
        Check(v.StandOffer(id,"apple",1,1,false,200m)==null&&initial.SequenceEqual(ValleyStore.Encode(v)),"Preis ohne Käufer");  // ↳ Prüft „Preis ohne Käufer“
        var choice=Reload(v);  // ↳ Initialisiert choice mit Reload(v)
        foreach(var household in choice.Buyers){  // ↳ Verarbeitet jedes household aus choice.Buyers
            var house=choice.AddressOf(household.Id);  // ↳ Initialisiert house mit choice.AddressOf(household.Id)
            var location=choice.AddressOf(house);  // ↳ Initialisiert location mit choice.AddressOf(house)
            Check(house.Owner==household.Id&&location.Name.Length>1&&location.Detail.Length>1&&Valley.Occupation(household.Id)!="","Haushalt und Adresse");  // ↳ Prüft „Haushalt und Adresse“
            if(house.Kind=="inn")Check(location.Name.Contains(location.InnName),"Name der Unterkunft");  // ↳ Prüft „Name der Unterkunft“, falls house.Kind=="inn"
        }  // ↳ Ende von Schleife über choice.Buyers
        var chosen=choice.Bids(id,"apple",1,1,3.50m).Last(x=>x.Accepts).Person;  // ↳ Initialisiert chosen mit choice.Bids(id,"apple",1,1,3.50m).Last(x…
        var selected=choice.PersonalOffer(id,"apple",1,1,false,3.50m,chosen)!;  // ↳ Initialisiert selected mit choice.PersonalOffer(id,"apple",1,1,false…
        Check(selected.Buyer==chosen&&choice.PersonalOffer(id,"apple",1,1,false,3.50m,1)==null,"Persönliche Zusage");  // ↳ Prüft „Persönliche Zusage“
        var walletBefore=choice.S.People[chosen].Wallet;  // ↳ Initialisiert walletBefore mit choice.S.People[chosen].Wallet
        choice.S.People[chosen].Wallet=0;  // ↳ Setzt choice.S.People[chosen].Wallet auf 0
        Check(!choice.Ship(selected).Ok&&choice.Stock==3&&!choice.Busy,"Geänderte Zusage nicht weiterreichen");  // ↳ Prüft „Geänderte Zusage nicht weiterreichen“
        choice.S.People[chosen].Wallet=walletBefore;  // ↳ Setzt choice.S.People[chosen].Wallet auf walletBefore
        Work(choice,choice.Ship(selected));  // ↳ Ruft Work auf
        Check(Reload(choice).Pantry(chosen)==1&&choice.S.People[chosen].Wallet==walletBefore-3.50m&&choice.Stock==2,"Ausgewählter Haushalt");  // ↳ Prüft „Ausgewählter Haushalt“
        Check(choice.StandOffer(id,"apple",1,3,false,.99m)==null&&  // ↳ Prüft „Mengenwunsch nicht heimlich kürzen“
            choice.PersonalOffer(id,"apple",1,3,false,.99m,chosen)==null,"Mengenwunsch nicht heimlich kürzen");  // ↳ Verknüpft die Teilausdrücke mit ==
        foreach(int units in new[]{1,2,3}){  // ↳ Verarbeitet jedes units aus new[]{1,2,3}
            foreach(decimal price in new[]{0,.05m,.99m,3.50m,12.75m,205.90m}){  // ↳ Verarbeitet jedes price aus new[]{0,.05m,.99m,3.50m,12.75m,205.90m}
                var panel=v.CompareStand(id,"apple",1,units,false,price);  // ↳ Initialisiert panel mit v.CompareStand(id,"apple",1,units,false…
                Check(panel.Bids.SequenceEqual(v.Bids(id,"apple",1,units,price)),"Gebot ändert sich durch Bündelung");  // ↳ Prüft „Gebot ändert sich durch Bündelung“
                Check(panel.Preferred==(price==0?null:v.StandOffer(id,"apple",1,units,false,price)),"Automatische Wahl weicht ab");  // ↳ Prüft „Automatische Wahl weicht ab“
                foreach(var b in panel.Bids){  // ↳ Verarbeitet jedes b aus panel.Bids
                    var personal=v.PersonalOffer(id,"apple",1,units,false,price==0?b.Limit:price,b.Person);  // ↳ Initialisiert personal mit v.PersonalOffer(id,"apple",1,units,false…
                    Check(panel.Deals.GetValueOrDefault(b.Person)==personal,"Angebot weicht ab");  // ↳ Prüft „Angebot weicht ab“
                    if(personal==null)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls personal==null
                    var test=Reload(v);  // ↳ Initialisiert test mit Reload(v)
                    decimal money=test.F.Money,budget=test.S.People[b.Person].Wallet;  // ↳ Legt money, budget vom Typ decimal an
                    Work(test,test.Ship(personal));  // ↳ Ruft Work auf
                    Check(test.Stock==3-units&&test.F.Money==money+personal.Price&&test.S.People[b.Person].Wallet==budget-personal.Price&&  // ↳ Prüft „Vergleich muss am Stand gelten“
                        test.Pantry(b.Person)==units,"Vergleich muss am Stand gelten");  // ↳ Verknüpft die Teilausdrücke mit ==
                }  // ↳ Ende von Schleife über panel.Bids
            }  // ↳ Ende von Schleife über new[]{0,.05m,.99m,3.50m,12…
        }  // ↳ Ende von Schleife über new[]{1,2,3}
        Check(initial.SequenceEqual(ValleyStore.Encode(v)),"Angebotsvergleich bucht");  // ↳ Prüft „Angebotsvergleich bucht“
        Console.WriteLine("OK Angebotsvergleich · vier Haushalte, drei Mengen, Eigengebote und fünf Stückpreise, tatsächlicher Vollzug, offene Kasse, keine stillen Teilmengen");  // ↳ Gibt "OK Angebotsvergleich · vier… aus
        var first=bids.First();  // ↳ Initialisiert first mit bids.First()
        decimal wallet=v.S.People[first.Person].Wallet;  // ↳ Initialisiert wallet mit v.S.People[first.Person].Wallet
        var poor=Reload(v);  // ↳ Initialisiert poor mit Reload(v)
        foreach(var buyer in poor.Buyers)buyer.Wallet=0;  // ↳ Verarbeitet jedes buyer aus poor.Buyers
        Check(poor.StandOffer(id,"apple",1,1,false,.01m)==null,"Kaufkraft");  // ↳ Prüft „Kaufkraft“
        Yes(v.Ship(deal!));v=Reload(v);Until(v,()=>!v.Busy);  // ↳ Ruft Yes mit v.Ship(deal!) auf
        Check(v.Pantry(first.Person)==1&&v.S.People[first.Person].Wallet==wallet-target,"Beleg in der Speisekammer");  // ↳ Prüft „Beleg in der Speisekammer“
        Corrupt(v,w=>w.Ledger.Food[0]=w.Ledger.Food[0] with{N=2});  // ↳ Ruft Corrupt auf
        Corrupt(v,w=>w.Ledger.Food[0]=w.Ledger.Food[0] with{Until=0});  // ↳ Ruft Corrupt auf
        Yes(v.Finish());v=Reload(v);  // ↳ Ruft Yes mit v.Finish() auf
        Check(v.Ledger.Used==1&&v.Pantry(first.Person)==0,"Verbrauch");  // ↳ Prüft „Verbrauch“
        var old=v.Bids(id,"apple",1,1,target).First(x=>x.Person==first.Person);  // ↳ Initialisiert old mit v.Bids(id,"apple",1,1,target).First(x=>x…
        Check(old.Fresh<first.Fresh,"Frische sinkt");  // ↳ Prüft „Frische sinkt“
        var fish=Valley.Create(263);  // ↳ Initialisiert fish mit Valley.Create(263)
        for(int i=0;i<3;i++)Supply(fish,"carp");  // ↳ Wiederholt den Schritt, solange i<3
        Yes(fish.Finish());Send(fish,new(0,-1,3,Mask:4));  // ↳ Ruft Yes mit fish.Finish() auf
        Check(fish.Pantry(4)==3,"Drei Portionen");  // ↳ Prüft „Drei Portionen“
        Yes(fish.Finish());fish=Reload(fish);  // ↳ Ruft Yes mit fish.Finish() auf
        Check(fish.Ledger is {Used:1,Discarded:2}&&fish.Pantry(4)==0,"Keine doppelte Verwertung");  // ↳ Prüft „Keine doppelte Verwertung“
        Console.WriteLine($"OK Kunden · Erstes Gebot {first.Limit:F2} EUR, eigener Preis {target:F2} EUR über bisheriger Grenze, persönliches Budget, Nachfrage, Verbrauch und zwei verdorbene Einkäufe");  // ↳ Gibt $"OK Kunden · Erstes Gebot… aus
    }  // ↳ Ende von PremiumAndPantry
    static void DealWaste(){  // ↳ Vertrag und Komposter konkurrieren am letzten haltbaren Abend um dieselben Tomaten.
        const string key="tomato";  // ↳ Für diese Kultur gibt es einen Dorfvertrag und eine begrenzte Lagerdauer.
        var start=Valley.Create(263);start.F.Money=500;Yes(start.InstallBin());  // ↳ Die Kasse kann eine echte Vertragsstrafe begleichen.
        int days=Valley.ShelfLife(key);  // ↳ Die Charge unabhängig vom Abstand bis zur ersten Abholung altern lassen.
        int signed=1+Math.Max(0,days-1-Valley.DealLead),due=signed+Valley.DealLead;  // ↳ Beide Vorläufe am selben Abend enden lassen.
        int units=start.DealQuote(key).Units;  // ↳ Die vereinbarte Stückzahl bestimmt beide Grenzfälle.
        foreach(int extra in new[]{0,1,-1}){  // ↳ Vollständige Abholung, ein Überschuss und eine Fehlmenge unterscheiden.
            var v=Reload(start);  // ↳ Jeder Vergleich beginnt mit leerem Komposter.
            while(v.F.Day<=due){  // ↳ Nur der letzte Abend entscheidet über den Ausgang der ersten Lieferung.
                if(v.F.Day==due-days+1)FarmFixtures.Stock(v,key,units+extra);  // ↳ Alle Stücke stammen vom selben Tag.
                if(v.F.Day==signed)Yes(v.SignDeal(v.DealQuote(key)));  // ↳ Die normalen Lieferbedingungen aus der Vorschau verwenden.
                if(v.F.Day==due)break;  // ↳ Den letzten Abend separat mit Laden prüfen.
                Yes(v.Finish());  // ↳ Die Ware bis zur Abholung unverändert lagern.
            }  // ↳ Ende des Vorlaufs.
            v=Reload(v);  // ↳ Reservierungen und Abholung müssen auch nach dem Laden zusammenpassen.
            Check(v.S.Lots.Count==units+extra&&v.S.Lots.All(l=>l.Until==due),"Letzter haltbarer Abend");  // ↳ Kein vorzeitiger Verderb in der Kontrollgruppe.
            int delivered=extra<0?0:units,lost=units+extra-delivered;  // ↳ Bei Fehlmenge erfolgt keine Teilabholung.
            var snapshot=ValleyStore.Encode(v);var night=v.ForecastNight();  // ↳ Die Prognose folgt auf das Laden und geht der Abholung voraus.
            Check(night.Loss==lost&&night.Recovered==lost&&night.Pickup==delivered&&night.Saved==0&&  // ↳ Volle Lieferung, ein Stück Überschuss oder ausbleibende Abholung.
                snapshot.SequenceEqual(ValleyStore.Encode(v)),"Abholung vor Verderb und Sammelbox, ohne Vorabbuchung");  // ↳ Auch Kasse und Lager bleiben unberührt.
            if(extra==1){  // ↳ Ein laufender Marktverkauf beansprucht das erste der sieben Stücke.
                var reserved=Reload(v);var trade=reserved.Offer(reserved.Market.Id,key,1,1)!;  // ↳ Der Markt und der Vertrag dürfen keine Charge teilen, die nur ein Stück enthält.
                Yes(reserved.Ship(trade));reserved=Reload(reserved);  // ↳ Vor dem Losgehen ist die Verkaufsladung bereits gebunden.
                var held=reserved.ForecastNight();  // ↳ Die Ware im Auftrag bleibt aus der Sammelbox ausgeschlossen.
                Check(held.Pickup==units&&held.Recovered==0&&held.Items.Single(i=>i.Lot==v.S.Lots[0].Id).Pickup==0,"Verkauf hat seine eigene Charge");  // ↳ Der Vertrag nimmt die sechs anderen Tomaten.
                reserved.Cancel();Check(reserved.ForecastNight().Recovered==1,"Abbruch gibt den Rest wieder frei");  // ↳ Nach der Freigabe bleibt eine Tomate für die Sammelbox.
            }  // ↳ Die reguläre Abnahme läuft im unveränderten Ausgangshof weiter.
            var left=v.S.Lots.Skip(delivered).Select(l=>l.Origin).ToArray();  // ↳ Nur die nach der Auslagerung verbliebenen Chargen dürfen im Komposter ankommen.
            if(extra==1){v.F.Minutes=1439.95;v.Advance(.05/Valley.ClockRate);}else Yes(v.Finish());  // ↳ Auch die automatisch fortlaufende Nacht mit Überschuss prüfen.
            Check(v.Stock==0&&v.Deal!.Pickups!.Single().Units==delivered&&v.Ledger.Sales==delivered,"Vertragsmenge am Verfallstag");  // ↳ Die bezahlte Ware verlässt den Hof genau einmal.
            Check(v.S.Spoiled==lost&&v.Ledger.Lost==lost&&v.Bin!.Waiting==lost&&v.Bin.Queue.Select(x=>x.Origin).SequenceEqual(left),"Verkaufte Tomaten im Komposter");  // ↳ Auch bei Platz im Behälter zählt nur tatsächlich verdorbene Ware.
            Reload(v);  // ↳ Ein zweiter Zugriff auf verkaufte Ware würde die Reststoffbilanz ungültig machen.
        }  // ↳ Ende der drei Vertragsmengen.
        foreach(int n in new[]{2,3,units}){  // ↳ Lieferungen unter, an und über der Mindestmenge.
            var v=Reload(start);var cycle=new DealCycle(1,7){PartialFrom=3};  // ↳ Ein Termin mit Teilabholung ab drei Stück und Bonus nur bei voller Lieferung.
            var single=v.DealQuote(key,cycle,true);  // ↳ Die erste Fälligkeit bleibt dieselbe wie beim Wochenplan.
            while(v.F.Day<due){  // ↳ Legt die Charge im echten Haltbarkeitsfenster an.
                if(v.F.Day==due-days+1)FarmFixtures.Stock(v,key,n);  // ↳ Einzeln eingelagerte Tomaten ohne künstlich große Erntemenge.
                if(v.F.Day==signed){single=v.DealQuote(key,cycle,true);Yes(v.SignDeal(single));}  // ↳ Verwendet den Preis des Abschlusstages.
                Yes(v.Finish());  // ↳ Bis zum letzten haltbaren Abend verstreicht die echte Lagerzeit.
            }  // ↳ Ende der Vorlaufzeit.
            decimal amount=n==units?single.Price+single.Bonus:single.Price*n/units;  // ↳ Bei der letzten vollen Lieferung muss auch der Bonus buchbar sein.
            foreach(decimal room in new[]{amount,amount-.01m}){  // ↳ Ein Cent weniger Spielraum lässt die ganze Abholung entfallen.
                var c=Reload(v);c.F.Money=1_000_000_000m-room;c=Reload(c);  // ↳ Auf der öffentlichen Kassengrenze und knapp darüber.
                int take=n>=3&&room==amount?n:0;var forecast=c.ForecastNight();  // ↳ Zwei Stück bleiben stets unter der Schwelle.
                Check(forecast.Pickup==take&&forecast.Loss==n-take&&forecast.Recovered==n-take,"Mindestmenge und Kassengrenze in der Nachtvorschau");  // ↳ Eine gesperrte Buchung darf keinen Verderb verdecken.
                Yes(c.Finish());c=Reload(c);  // ↳ Der Tagesabschluss muss mit der Vorschau übereinstimmen.
                Check(c.S.Spoiled==forecast.Loss&&c.Bin!.Waiting==forecast.Recovered&&c.Ledger.Sales==take,"Tatsächliche Abnahme an der Grenze");  // ↳ Alle Stücke sind entweder abgeholt oder verdorben.
            }  // ↳ Ende der beiden Buchungsgrenzen.
            if(n==units){  // ↳ Die Kühlung wird vor der Abholung bezahlt und kann genau den fehlenden Cent freigeben.
                int depot=Build(v,new(4,3)),fish=v.F.Next;FarmFixtures.Stock(v,"carp",1);  // ↳ Ein frischer Fisch sorgt für einen Strombedarf ohne weiteren Verderb heute.
                Send(v,new(0,depot,1,Lot:fish));  // ↳ Die fälligen Tomaten bleiben vollständig im Haus.
                v.F.Money=1_000_000_000m-amount+.01m;v=Reload(v);  // ↳ Ohne vorherige Stromrechnung wäre der Gesamtbetrag unzulässig.
                var budget=v.ForecastNight();decimal cash=v.F.Money;  // ↳ Dieselbe Nacht berücksichtigt die Stromkosten und die Lieferung.
                Check(budget.Cost>0&&budget.Pickup==units&&budget.Loss==0,"Kühlstrom vor der Buchungsgrenze");  // ↳ Der Erlös findet mit dem Bonus Platz in der Kasse.
                Yes(v.Finish());v=Reload(v);  // ↳ Tatsächliche Reihenfolge im gespeicherten Abschluss belegen.
                Check(v.F.Money==cash-budget.Cost+amount&&v.Ledger.Sales==units&&v.Bin!.Waiting==0,"Strom und Auszahlung einmal gebucht");  // ↳ Der Fisch und seine Kühlung gehören nicht zum Vertrag.
            }  // ↳ Ende des Vergleichs mit Stromverbrauch.
        }  // ↳ Ende der Mindestmengenprobe.
        Console.WriteLine("OK ABHOLNACHT · Verfall und Sammelbox nach Voll- und Teilabholung, Verkauf, Abbruch, Laden und Centgrenze mit Bonus und Kühlstrom");  // ↳ Eigener Beleg für die unverbindliche Vorschau.
        Console.WriteLine($"OK VERTRAGSKOMPOST · {units} Tomaten am letzten haltbaren Abend, kein Doppelverbrauch, ein Rest bei Überschuss, keine Teilabholung bei Fehlmenge, geladen");  // ↳ Die geprüfte Menge aus dem Vertrag ausgeben.
    }  // ↳ Ende der gemeinsamen Abendabrechnung.

    static void KitchenCan(Valley v){  // ↳ Zwei echte Ansätze und Tomkes Gießauftrag brauchen dieselbe Kanne.
        v.F.Money=500;Yes(v.Build("kitchen",new(4,3)));int k=v.S.Workshops.Single().Id;  // ↳ Einen Herd neben dem vorhandenen Komposter einrichten.
        Yes(v.BuyPacks("pack.weit",1));Supply(v,"apple",1,"sort.discovery");Supply(v,"apple",1,"sort.grieve");  // ↳ Ein Glas und genau die beiden benötigten Äpfel bereitstellen.
        Yes(v.StartWaterBook());Work(v,v.Order("hoe",new(0,0)));Work(v,v.Order("sow",new(0,0),"radish"));  // ↳ Ein reales Gießziel und das Wasserbuch freischalten.
        int id=v.F.Tiles.Single().Id;Yes(v.Engage("tomke",Contract.Aushilfe));Yes(v.SetDuties("tomke",0,false));  // ↳ Tomke soll nur auf ausdrückliche Zuteilung handeln.
        Yes(v.BookShift("tomke",v.F.Day,300,240));Until(v,()=>v.Crew.Single().OnDuty);  // ↳ Für alle Reihenfolgen von derselben Schicht ausgehen.
        var a=Reload(v);Yes(a.AssignStaff("tomke","water",id));a=Reload(a);  // ↳ Tomke belegt die Kanne noch vor dem Füllweg.
        byte[] before=ValleyStore.Encode(a);  // ↳ Fehlversuche dürfen weder Ware noch Geld oder Arbeit verändern.
        Check(a.CheckCooking(k,"apfelmus",1).Block.Contains("Tomke")&&!a.CompareBatches(k,[new("apfelmus",1)]).Enough&&!a.Prepare(k,"apfelmus",1).Ok,"Herd trotz Kannenbelegung");  // ↳ Vorschau und Bestätigung prüfen.
        Check(!a.BinWork().Ok&&!a.PlanBlend(new(2m,0,false)).Ok&&!a.ProbeWater(WaterOrigin.Well,false).Ok,"Komposter oder Wasserbuch trotz Gießauftrag");  // ↳ Die übrigen Wege zur Kanne abweisen.
        Check(a.DealStock("apple",1)==2&&before.SequenceEqual(ValleyStore.Encode(a)),"Keine unberechtigte Zutatenbindung");  // ↳ Die Äpfel bleiben für eine Lieferung frei.
        Until(a,()=>a.S.Water.Can>0);a=Reload(a);Check(!a.EmptyCan().Ok,"Belegte Kanne entleert");  // ↳ Nach dem Füllen ist das Wasser noch für Tomke bestimmt.
        foreach(bool kitchen in new[]{true,false}){  // ↳ Mit beiden Verbrauchern zuerst beginnen.
            var b=Reload(v);var water=b.S.Water.Total;  // ↳ Der Wasserzähler darf erst bei der eigentlichen Nutzung steigen.
            Yes(kitchen?b.Prepare(k,"apfelmus",1):b.BinWork());  // ↳ Zunächst zum Brunnen laufen.
            Until(b,()=>b.Player.Jobs[0].Tool==(kitchen?"cook":"blend"));b=Reload(b);  // ↳ Die volle Kanne auf dem Weg zum Einsatzort speichern und laden.
            Check(b.CanUse=="bei dir"&&b.QuoteStaff("tomke","water",id).Code=="can"&&!b.AssignStaff("tomke","water",id).Ok,"Zweiter Gießauftrag nach dem Füllen");  // ↳ Die Vorschau und der echte Auftrag müssen übereinstimmen.
            Check(b.DealStock("apple",1)==(kitchen?0:2),"Zutatenbindung vor dem Abbruch");  // ↳ Nur der Herd beansprucht die Äpfel.
            var stop=Reload(b);stop.Cancel();stop=Reload(stop);  // ↳ Den Wasserweg unmittelbar vor der Verarbeitung abbrechen.
            Check(stop.CanUse=="frei"&&stop.S.Water.Total==water&&stop.DealStock("apple",1)==2,"Abbruch gibt Kanne und Äpfel frei");  // ↳ Keine Wasserabbuchung ohne Ansatz.
            Yes(stop.AssignStaff("tomke","water",id));Reload(stop);  // ↳ Die gefüllte Kanne anschließend wirksam übergeben.
            Until(b,()=>!b.Busy);b=Reload(b);  // ↳ Auf dem zweiten Pfad vollständig verarbeiten.
            Check(b.CanUse=="frei"&&b.S.Water.Total-water==(kitchen?Valley.PotWater:Valley.Composting.Water)&&(kitchen?b.F.Kitchen.Count==1:b.Bin!.Running),"Wasserverbrauch eines Ansatzes");  // ↳ Nur eine erfolgreiche Verarbeitung und genau eine Abbuchung.
        }  // ↳ Ende der beiden Verbraucher.
        Console.WriteLine("OK KANNENBELEGUNG · Tomke, Herd, Komposter und Wasserbuch, beide Reihenfolgen, Abbruch, Zutaten, Wasserbilanz und Laden");  // ↳ Die konkurrierenden Verbraucher benennen.
    }  // ↳ Ende der Kannenprobe.

    static void WasteCycle(){  // ↳ Definiert die Aktion WasteCycle
        DealWaste();  // ↳ Vor der normalen Kompostprobe die Abholung am Verfallstag prüfen.
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        Check(v.Bin==null&&!v.BinWork().Ok,"Kein kostenloser Start");  // ↳ Prüft „Kein kostenloser Start“
        Yes(v.InstallBin());  // ↳ Ruft Yes mit v.InstallBin() auf
        Check(v.F.Money==12.10m&&!v.InstallBin().Ok&&!v.BinWork().Ok,"Einmalige Kosten");  // ↳ Prüft „Einmalige Kosten“
        for(int i=0;i<5;i++)Supply(v,"berry");  // ↳ Wiederholt den Schritt, solange i<5
        Supply(v,"egg");Supply(v,"carp");  // ↳ Ruft Supply auf
        for(int d=0;d<8;d++)Yes(v.Finish());  // ↳ Wiederholt den Schritt, solange d<8
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Check(v.Bin!.Waiting==5&&v.S.Spoiled==7,"Keine tierischen Rohstoffe");  // ↳ Prüft „Keine tierischen Rohstoffe“
        KitchenCan(Reload(v));  // ↳ Den gefüllten Komposter gemeinsam mit Herd und Gießauftrag auf geteilte Kannenbelegung prüfen.
        var dry=Reload(v);dry.S.Water.Can=dry.S.Water.Well=0;  // ↳ Initialisiert dry mit Reload(v)
        Check(!dry.BinWork().Ok&&dry.Bin!.Waiting==5,"Wasser fehlt");  // ↳ Prüft „Wasser fehlt“
        int supply=v.F.Items["compost"];  // ↳ Initialisiert supply mit v.F.Items["compost"]
        var water=v.S.Water.Total;  // ↳ Initialisiert water mit v.S.Water.Total
        Yes(v.BinWork());Check(!v.BinWork().Ok,"Zweiter Ansatz");  // ↳ Ruft Yes mit v.BinWork() auf
        v=Reload(v);v.Cancel();  // ↳ Setzt v auf Reload(v)
        Check(!v.Busy&&v.S.Water.Total==water&&v.Bin!.Waiting==5,"Abbruch");  // ↳ Prüft „Abbruch“
        Yes(v.BinWork());Until(v,()=>v.Player.Jobs[0].Tool=="blend"&&v.Player.Work>0);v=Reload(v);  // ↳ Ruft Yes mit v.BinWork() auf
        Until(v,()=>!v.Busy);v=Reload(v);  // ↳ Ruft Until auf
        Check(v.Bin is {Running:true,Waiting:1}&&v.S.Water.Total-water==2&&!v.BinWork().Ok&&!v.RemoveBin().Ok,"Verarbeitung");  // ↳ Prüft „Verarbeitung“
        Corrupt(v,w=>w.Bin!.Nights.Add(2));  // ↳ Ruft Corrupt auf
        Corrupt(v,w=>w.Bin!.Batch.RemoveAt(0));  // ↳ Ruft Corrupt auf
        Corrupt(v,w=>w.Bin!.Recovered++);  // ↳ Ruft Corrupt auf
        for(int i=0;i<3;i++){Yes(v.Finish());v=Reload(v);}  // ↳ Wiederholt den Schritt, solange i<3
        Check(v.Bin!.Ready&&v.F.Items["compost"]==supply,"Erst sieben");  // ↳ Prüft „Erst sieben“
        Yes(v.BinWork());v=Reload(v);Until(v,()=>!v.Busy);v=Reload(v);  // ↳ Ruft Yes mit v.BinWork() auf
        Check(v.Bin is {Running:false,Made:1,Waiting:1}&&v.F.Items["compost"]==supply+1&&!v.BinWork().Ok,"Einmalige Ausgabe");  // ↳ Prüft „Einmalige Ausgabe“
        var pt=new Cell(0,0);  // ↳ Initialisiert pt mit ein neues Objekt vom Typ Cell
        Work(v,v.Order("hoe",pt));Work(v,v.Order("sow",pt,"radish"));Work(v,v.Order("feed",pt));  // ↳ Ruft Work auf
        Check(v.F.Items["compost"]==supply&&v.F.Find(v.At(pt)!.Id)!.Feed,"Rückführung ins Beet");  // ↳ Prüft „Rückführung ins Beet“
        Yes(v.RemoveBin());v=Reload(v);  // ↳ Ruft Yes mit v.RemoveBin() auf
        Check(v.Bin==null&&v.F.Money==12.10m,"Kein rückwirkender Ertrag");  // ↳ Prüft „Kein rückwirkender Ertrag“
        var full=Valley.Create(263);Yes(full.InstallBin());  // ↳ Initialisiert full mit Valley.Create(263)
        for(int i=0;i<20;i++)Supply(full,"berry");  // ↳ Wiederholt den Schritt, solange i<20
        for(int i=0;i<3;i++)Yes(full.Finish());  // ↳ Wiederholt den Schritt, solange i<3
        Check(Reload(full).Bin!.Waiting==16&&full.S.Spoiled==20,"Begrenzter Platz");  // ↳ Prüft „Begrenzter Platz“
        var remote=Valley.Create(263);remote.F.Money=400;Yes(remote.InstallBin());int shelf=Build(remote,new(4,3));  // ↳ Initialisiert remote mit Valley.Create(263)
        Supply(remote,"berry");Send(remote,new(0,shelf,1));Yes(remote.ConfigureCold(shelf,0,0));  // ↳ Ruft Supply auf
        for(int i=0;i<3;i++)Yes(remote.Finish());  // ↳ Wiederholt den Schritt, solange i<3
        Check(Reload(remote).Bin!.Waiting==0&&remote.S.Spoiled==1,"Kein Transport aus dem Schuppen");  // ↳ Prüft „Kein Transport aus dem Schuppen“
        Console.WriteLine("OK Reststoffe · Zukauf, 5 pflanzliche und 2 andere Verluste, keine Fernabholung, Abbruch, 2 l, drei Nächte, Sieben, Düngen, Kapazität und Rückbau");  // ↳ Gibt "OK Reststoffe · Zukauf, 5… aus
    }  // ↳ Ende von WasteCycle

    static void Templates(){  // ↳ Definiert die Aktion Templates
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        var proposal=new Shipment(0,Valley.Village,6,Mask:9);  // ↳ Initialisiert proposal mit ein neues Objekt vom Typ Shipment
        Check(!v.SaveRoute(proposal with{Lot=3},2).Ok&&!v.SaveRoute(proposal with{Mask=0},0).Ok,"Ungültiger Plan");  // ↳ Prüft „Ungültiger Plan“
        Yes(v.SaveRoute(proposal,2));  // ↳ Ruft Yes auf
        int id=v.RouteBook.Single().Id;  // ↳ Initialisiert id mit v.RouteBook.Single().Id
        Check(!v.SaveRoute(proposal,2).Ok&&v.F.Money==32&&v.Trip==null,"Keine Doppelanlage");  // ↳ Prüft „Keine Doppelanlage“
        Yes(v.Finish());Yes(v.Finish());v=Reload(v);  // ↳ Ruft Yes mit v.Finish() auf
        Check(v.DueRoutes==1&&v.Trip==null&&v.F.Money==32,"Keine Automatik");  // ↳ Prüft „Keine Automatik“
        Supply(v,"apple",6);  // ↳ Ruft Supply auf
        var plan=v.PlanFreight(proposal);  // ↳ Initialisiert plan mit v.PlanFreight(proposal)
        Check(plan.Lines.DistinctBy(l=>l.Person).Count()==2,"Zwei Stopps");  // ↳ Prüft „Zwei Stopps“
        Check(!v.SendPlan(id,plan with{Options=proposal with{Limit=3}}).Ok,"Falsche Vorlage");  // ↳ Prüft „Falsche Vorlage“
        Yes(v.SendPlan(id,plan));  // ↳ Ruft Yes mit v.SendPlan(id,plan) auf
        Check(!v.ForgetRoute(id).Ok&&!v.SaveRoute(proposal,3).Ok&&v.DueRoutes==0,"Vorlage gesperrt");  // ↳ Prüft „Vorlage gesperrt“
        Corrupt(v,w=>w.Trip!.Sheet=92343);  // ↳ Ruft Corrupt auf
        Until(v,()=>v.Ledger.Sales>0);v=Reload(v);  // ↳ Ruft Until auf
        v.Cancel();Until(v,()=>!v.Busy);v=Reload(v);  // ↳ Ruft v.Cancel auf
        Check(v.DueRoutes==1&&v.RouteBook.Single().Completed==0&&v.RouteBook.Single().Revenue==v.Ledger.Turnover,"Teilfahrt bleibt fällig");  // ↳ Prüft „Teilfahrt bleibt fällig“
        Yes(v.Finish());var next=v.PlanFreight(proposal);Work(v,v.SendPlan(id,next));  // ↳ Ruft Yes mit v.Finish() auf
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        var r=v.RouteBook.Single();  // ↳ Initialisiert r mit den eindeutigen Treffer aus v.RouteBook
        Check(v.DueRoutes==0&&r.Units==6&&r.Revenue==v.Ledger.Turnover&&r.Completed==1&&r.Next==v.F.Day+2,"Nächster Termin");  // ↳ Prüft „Nächster Termin“
        Yes(v.SaveRoute(proposal,0));Check(v.RouteBook.Count==1&&v.RouteBook.Single().Revenue==r.Revenue,"Intervallwechsel");  // ↳ Ruft Yes auf
        Yes(v.ForgetRoute(id));v=Reload(v);  // ↳ Ruft Yes mit v.ForgetRoute(id) auf
        Check(v.RouteBook.Count==0&&v.Ledger.Sales==6,"Belege behalten");  // ↳ Prüft „Belege behalten“
        v.F.Money=400;int depot=Build(v,new(4,3));  // ↳ Setzt v.F.Money auf 400
        var move=new Shipment(0,depot,3);  // ↳ Initialisiert move mit ein neues Objekt vom Typ Shipment
        Yes(v.SaveRoute(move,1));Supply(v,"apple",3);  // ↳ Ruft Yes mit v.SaveRoute(move,1) auf
        var switched=move with{Mask=0,Fastest=false};  // ↳ Initialisiert switched mit eine Kopie von move mit angepassten Werten
        var saved=v.RouteBook.Single();  // ↳ Initialisiert saved mit den eindeutigen Treffer aus v.RouteBook
        Check(v.FindRoute(switched)==saved&&!v.SaveRoute(switched,1).Ok&&v.RouteBook.Count==1,"Verdeckter Haushaltsfilter");  // ↳ Prüft „Verdeckter Haushaltsfilter“
        var specific=move with{Lot=v.S.Lots.Single().Id};  // ↳ Initialisiert specific mit eine Kopie von move mit angepassten Werten
        Check(v.FindRoute(specific)==null&&!v.SendPlan(saved.Id,v.PlanFreight(specific)).Ok,"Chargenwahl nicht als Vorlage buchen");  // ↳ Prüft „Chargenwahl nicht als Vorlage buchen“
        Work(v,v.SendPlan(saved.Id,v.PlanFreight(switched)));  // ↳ Ruft Work auf
        Check(Reload(v).RouteBook.Single().Units==3,"Umlagerung");  // ↳ Prüft „Umlagerung“
        Send(v,new(depot,0,3));Yes(v.StripCold(depot));Yes(v.Dismantle(depot));v=Reload(v);  // ↳ Ruft Send auf
        Check(v.PlanObstacle(move)!=""&&!v.PlanFreight(move).CanStart&&v.Stock==3,"Abgerissener Standort");  // ↳ Prüft „Abgerissener Standort“
        Console.WriteLine("OK Vorlagen · leer planen, erinnern, zwei Haushalte, Teilabbruch, Geld und Menge, Wiederholung, Löschung und abgerissener Kühlort");  // ↳ Gibt "OK Vorlagen · leer planen,… aus
    }  // ↳ Ende von Templates

    public static void Years(int years){  // ↳ Definiert die Aktion Years
        if(years is <1 or >100)throw new ArgumentOutOfRangeException(nameof(years));  // ↳ Lehnt die Eingabe mit ArgumentOutOfRangeException ab, falls years is <1 or >100
        foreach(string mode in new[]{"Markt","Haustür","Kühlzelle","Solardach","Mira"}){  // ↳ Verarbeitet jedes mode aus new[]{"Markt","Haustür","Kühlzelle"…
            var v=Valley.Create(263);v.F.Money=500;Yes(v.Upgrade());  // ↳ Initialisiert v mit Valley.Create(263)
            bool cold=mode is "Kühlzelle" or "Solardach" or "Mira";  // ↳ Initialisiert cold mit mode is "Kühlzelle" or "Solardach" or…
            int id=cold?Build(v,new(4,3),mode!="Kühlzelle"):0;  // ↳ Initialisiert id mit je nach cold entweder Build(v,new(4,3)… oder 0
            decimal opening=v.F.Money;  // ↳ Initialisiert opening mit v.F.Money
            int supplied=0,trips=0;double metres=0;var timer=Stopwatch.StartNew();  // ↳ Legt supplied, trips vom Typ int an
            for(int d=0;d<56*years;d++){  // ↳ Wiederholt den Schritt, solange d<56*years
                if(d%7==0){  // ↳ Führt den Zweig aus, wenn d%7==0
                    Supply(v,"apple",3,"sort.discovery");Supply(v,"egg");Supply(v,"egg");Supply(v,"carp");Supply(v,"tench");supplied+=7;  // ↳ Ruft Supply auf
                    if(cold)Send(v,new(0,id,7));  // ↳ Ruft Send auf, falls cold
                }  // ↳ Ende von Bedingung d%7==0
                if(d%7>=2&&v.Stock>0){  // ↳ Führt den Zweig aus, wenn d%7>=2&&v.Stock>0
                    if(mode=="Markt"){  // ↳ Führt den Zweig aus, wenn mode=="Markt"
                        foreach(var lot in v.S.Lots.ToArray()){  // ↳ Verarbeitet jedes lot aus v.S.Lots.ToArray()
                            var sale=v.Offer(v.Market.Id,lot.K,lot.Q,lot.N);  // ↳ Initialisiert sale mit v.Offer(v.Market.Id,lot.K,lot.Q,lot.N)
                            if(sale==null)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls sale==null
                            Work(v,v.Ship(sale));trips++;metres+=sale.Metres;  // ↳ Ruft Work auf
                        }  // ↳ Ende von Schleife über v.S.Lots.ToArray()
                    }else{  // ↳ Ende von Bedingung mode=="Markt"
                        if(mode=="Mira")Yes(v.Hire());  // ↳ Ruft Yes mit v.Hire() auf, falls mode=="Mira"
                        var batch=v.PlanFreight(new(id,-1,14,mode=="Mira"));  // ↳ Initialisiert batch mit v.PlanFreight(new(id,-1,14,mode=="Mira"))
                        if(batch.CanStart){Work(v,v.Send(batch));trips++;metres+=batch.Metres;}  // ↳ Führt den Zweig aus, wenn batch.CanStart
                    }  // ↳ Ende von Alternativzweig
                }  // ↳ Ende von Bedingung d%7>=2&&v.Stock>0
                Yes(v.Finish());  // ↳ Ruft Yes mit v.Finish() auf
                Check(v.Stock+v.S.Spoiled+v.Ledger.Sales==supplied&&  // ↳ Prüft v.Stock+v.S.Spoiled+v.Ledger…
                    v.F.Money==opening+v.Ledger.Turnover-v.Ledger.Paid-(mode=="Mira"?18*trips:0),"Langzeitbilanz "+mode+" "+d);  // ↳ Verknüpft die Teilausdrücke mit ==
                if(d%56==55)v=Reload(v);  // ↳ Setzt v auf Reload(v), falls d%56==55
            }  // ↳ Ende von Zählschleife
            var p=v.Ledger;  // ↳ Initialisiert p mit v.Ledger
            Console.WriteLine(JsonSerializer.Serialize(new{mode,years,supplied,trips,metres=Math.Round(metres,1),p.Sales,p.Lost,p.Turnover,p.Energy,p.SelfUsed,p.Paid,opening,closing=v.F.Money,stock=v.Stock,bytes=ValleyStore.Encode(v).Length,elapsed=timer.ElapsedMilliseconds}));  // ↳ Gibt JsonSerializer.Serialize… aus
        }  // ↳ Ende von Schleife über new[]{"Markt","Haustür"…
    }  // ↳ Ende von Years
}  // ↳ Ende von LogisticsTests
