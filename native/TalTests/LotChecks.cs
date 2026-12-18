using Tal;  // ↳ Importiert Tal

public static partial class LogisticsTests  // ↳ Definiert die Klasse LogisticsTests
{  // ↳ Beginn von LogisticsTests
    public static void LotChecks(){  // ↳ Definiert die Aktion LotChecks
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        int a=Supply(v,"apple",5,"sort.discovery");  // ↳ Initialisiert a mit Supply(v,"apple",5,"sort.discovery")
        var old=v.S.Lots.Single();  // ↳ Initialisiert old mit den eindeutigen Treffer aus v.S.Lots
        var proposal=v.PlanReview(a,2)!;  // ↳ Initialisiert proposal mit v.PlanReview(a,2)!
        Check(!proposal.Line.Traced&&proposal.Line.Meets&&proposal.Line.Fresh==100,"Beleg fehlt, Frische stimmt");  // ↳ Prüft „Beleg fehlt, Frische stimmt“
        Check(!v.SaveStandard(new(1,31)).Ok&&!v.SaveStandard(new(3,10)).Ok,"unzulässige Prüfgrenzen");  // ↳ Prüft „unzulässige Prüfgrenzen“
        Yes(v.SaveStandard(new(1,1,true)));  // ↳ Ruft Yes auf
        Check(!v.CommitReview(proposal).Ok&&v.PlanReview(a,0)==null&&v.PlanReview(a,6)==null,"veraltete oder ungültige Auswahl");  // ↳ Prüft „veraltete oder ungültige Auswahl“
        var bytes=ValleyStore.Encode(v);  // ↳ Initialisiert bytes mit ValleyStore.Encode(v)
        proposal=v.PlanReview(a,2)!;  // ↳ Setzt proposal auf v.PlanReview(a,2)!
        Check(!proposal.Line.Meets&&proposal.Line.Findings.Contains("Herkunft")&&bytes.SequenceEqual(ValleyStore.Encode(v)),"Vorschau unverbindlich");  // ↳ Prüft „Vorschau unverbindlich“
        Yes(v.CommitReview(proposal));  // ↳ Ruft Yes auf
        Check(!v.CommitReview(proposal).Ok&&v.AvailableStock("apple",1)==3&&v.Stock==5,"Sperrung ohne Doppelbuchung");  // ↳ Prüft „Sperrung ohne Doppelbuchung“
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        var held=v.S.Lots.Single(l=>l.HeldSince>0);  // ↳ Initialisiert held mit den eindeutigen Treffer aus v.S.Lots
        Check(v.InspectLot(held,v.Standard).Hold&&!v.InspectLot(v.S.Lots.Single(l=>l.HeldSince==0),v.Standard).Hold,"Anzeige nach Teilung");  // ↳ Prüft „Anzeige nach Teilung“
        Check(held.Origin==a&&held.Cultivar==old.Cultivar&&held.Until==old.Until&&held.Q==old.Q&&held.N==2,"Herkunft und Haltbarkeit beim Teilen");  // ↳ Prüft „Herkunft und Haltbarkeit beim Teilen“
        Corrupt(v,w=>w.S.Lots[1]=held with{HeldSince=0});  // ↳ Ruft Corrupt auf
        Corrupt(v,w=>w.S.Inspections=w.S.Inspections! with{Standard=new(-1)});  // ↳ Ruft Corrupt auf
        Check(!v.PlanFreight(new(0,-1,6,Lot:held.Id)).CanStart,"keine gesperrte Lieferung");  // ↳ Prüft „keine gesperrte Lieferung“
        var sale=v.Offer(v.Market.Id,"apple",1,5)!;  // ↳ Initialisiert sale mit v.Offer(v.Market.Id,"apple",1,5)!
        Check(sale.Units==3,"nur freie Ware anbieten");  // ↳ Prüft „nur freie Ware anbieten“
        Yes(v.Ship(sale));  // ↳ Ruft Yes mit v.Ship(sale) auf
        Check(!v.CommitReview(v.PlanReview(a,1)).Ok,"keine Sperre im Verkauf");  // ↳ Prüft „keine Sperre im Verkauf“
        Corrupt(v,w=>w.S.Lots[0]=w.S.Lots[0] with{HeldSince=w.F.Day});  // ↳ Ruft Corrupt auf
        Until(v,()=>!v.Busy);  // ↳ Ruft Until auf
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Check(v.Stock==2&&v.Snack()==null&&v.Offer(v.Market.Id,"apple",1,1)==null,"gesperrte Restware weder verkäuflich noch essbar");  // ↳ Prüft „gesperrte Restware weder verkäuflich noch essbar“
        Yes(v.CommitReview(v.PlanReview(held.Id,1)));  // ↳ Ruft Yes auf
        Check(v.AvailableStock("apple",1)==1&&v.S.Lots.All(l=>l.Origin==a&&l.Until==old.Until),"Teilfreigabe");  // ↳ Prüft „Teilfreigabe“
        while(v.F.Day<=old.Until)Yes(v.Finish());  // ↳ Wiederholt den Block, solange v.F.Day<=old.Until
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Check(v.Stock==0&&v.S.Spoiled==2&&v.Ledger.Lost==2,"kein Einfrieren der Haltbarkeit");  // ↳ Prüft „kein Einfrieren der Haltbarkeit“
        Console.WriteLine("OK Chargenprüfung · 5 Äpfel, 2 gesperrt, 3 verkauft, 1 teilfreigegeben, 2 fällige Stück verloren · Beleg und Gegenprüfung");  // ↳ Gibt "OK Chargenprüfung · 5 Äpfel, 2… aus

        v=Valley.Create(263);v.F.Money=500;  // ↳ Setzt v auf Valley.Create(263)
        int shed=Build(v,new(4,3));a=Supply(v,"apple",4,"sort.grieve");  // ↳ Initialisiert shed mit Build(v,new(4,3))
        int b=Supply(v,"radish");  // ↳ Initialisiert b mit Supply(v,"radish")
        Yes(v.SaveStandard(new(2,1,true)));  // ↳ Ruft Yes auf
        var bulk=v.ReviewExceptions();  // ↳ Initialisiert bulk mit v.ReviewExceptions()
        Check(bulk.Length==2&&!v.HoldExceptions(bulk.Take(1).ToArray()).Ok,"unvollständige Sammelprüfung");  // ↳ Prüft „unvollständige Sammelprüfung“
        var tour=v.PlanFreight(new(0,shed,3,Lot:a));  // ↳ Initialisiert tour mit v.PlanFreight(new(0,shed,3,Lot:a))
        Yes(v.Send(tour));  // ↳ Ruft Yes mit v.Send(tour) auf
        Check(!v.HoldExceptions(bulk).Ok&&v.S.Lots.All(l=>l.HeldSince==0)&&!v.CommitReview(v.PlanReview(a,1)).Ok,"Reservierung gewinnt, kein Teilvollzug");  // ↳ Prüft „Reservierung gewinnt, kein Teilvollzug“
        Corrupt(v,w=>{  // ↳ Ruft Corrupt auf
            w.S.Lots[0]=w.S.Lots[0] with{HeldSince=w.F.Day};  // ↳ Setzt w.S.Lots[0] auf eine Kopie von w.S.Lots[0] mit angepassten Werten
        });  // ↳ Ende von anonyme Funktion
        Until(v,()=>!v.Busy);v=Reload(v);  // ↳ Ruft Until auf
        var again=v.ReviewExceptions();  // ↳ Initialisiert again mit v.ReviewExceptions()
        Check(again.Length==3,"Umlagerung und Kühlraum");  // ↳ Prüft „Umlagerung und Kühlraum“
        Yes(v.HoldExceptions(again));  // ↳ Ruft Yes auf
        Check(v.Stock==5&&v.ReviewExceptions().Length==0&&v.AvailableStock("radish",1)==0,"Sammelsperre");  // ↳ Prüft „Sammelsperre“
        var cold=v.S.Lots.Single(l=>l.Store==shed);  // ↳ Initialisiert cold mit den eindeutigen Treffer aus v.S.Lots
        Check(!v.PlanFreight(new(shed,0,2)).CanStart&&v.Stored(shed)==3,"Stellplätze trotz Sperre");  // ↳ Prüft „Stellplätze trotz Sperre“
        for(int i=0;i<2;i++)Yes(v.Finish());  // ↳ Wiederholt den Schritt, solange i<2
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Check(v.FindLot(cold.Id)!.Until>cold.Until&&v.Stored(shed)==3,"Kühlkette läuft weiter");  // ↳ Prüft „Kühlkette läuft weiter“
        Yes(v.CommitReview(v.PlanReview(cold.Id,2)));  // ↳ Ruft Yes auf
        Check(v.PlanFreight(new(shed,0,3)).Count==2,"Teilfreigabe gekühlter Ware");  // ↳ Prüft „Teilfreigabe gekühlter Ware“
        Console.WriteLine("OK Prüflos · Sammelsperre mit Nachprüfung, Kühlung, Lagerkapazität, Fristen, Transport und Teilfreigabe");  // ↳ Gibt "OK Prüflos · Sammelsperre mit… aus

        v=Valley.Create(263);v.F.Money=500;  // ↳ Setzt v auf Valley.Create(263)
        Yes(v.Build("kitchen",new(4,3)));int k=v.S.Workshops.Single().Id;  // ↳ Ruft Yes auf
        Yes(v.BuyPacks("pack.weit",1));a=Supply(v,"apple",2,"sort.discovery");  // ↳ Ruft Yes auf
        Yes(v.CommitReview(v.PlanReview(a,1)));  // ↳ Ruft Yes auf
        Check(!v.Prepare(k,"apfelmus",1).Ok,"keine gesperrte Zutat");  // ↳ Prüft „keine gesperrte Zutat“
        int free=v.S.Lots.Single(l=>l.HeldSince!=0).Id;  // ↳ Initialisiert free mit v.S.Lots.Single(l=>l.HeldSince!=0).Id
        Yes(v.CommitReview(v.PlanReview(free,1)));  // ↳ Ruft Yes auf
        Yes(v.Prepare(k,"apfelmus",1));  // ↳ Ruft Yes auf
        Check(!v.CommitReview(v.PlanReview(a,1)).Ok,"laufende Verarbeitung geschützt");  // ↳ Prüft „laufende Verarbeitung geschützt“
        Until(v,()=>!v.Busy);  // ↳ Ruft Until auf
        Yes(v.Finish());Work(v,v.FetchJar(k,v.F.Kitchen.Single().Id));  // ↳ Ruft Yes mit v.Finish() auf
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        var product=v.S.Lots.Single();  // ↳ Initialisiert product mit den eindeutigen Treffer aus v.S.Lots
        Check(product.Cultivar=="sort.discovery"&&product.Inputs!.Sum(x=>x.N)==2&&product.Inputs!.All(x=>x.Lot==a),"durchgehender Ursprung");  // ↳ Prüft „durchgehender Ursprung“
        Check(!v.InspectLot(product,new(0,0,true)).Meets,"kein Herkunftsnachweis durch Verarbeitung");  // ↳ Prüft „kein Herkunftsnachweis durch Verarbeitung“
        for(int i=0;i<40;i++)Yes(v.CommitReview(v.PlanReview(product.Id,1)));  // ↳ Wiederholt den Schritt, solange i<40
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Check(v.S.Inspections!.Recent.Length==32&&v.S.Lots.Single().HeldSince==0,"begrenztes Protokoll");  // ↳ Prüft „begrenztes Protokoll“
        Console.WriteLine("OK Prüfplan · Rohware, Teilung, Reservierung, Apfelmus, Prüfung unvollständiger Herkunft und begrenztes Protokoll");  // ↳ Gibt "OK Prüfplan · Rohware, Teilung,… aus
    }  // ↳ Ende von LotChecks
}  // ↳ Ende von LogisticsTests
