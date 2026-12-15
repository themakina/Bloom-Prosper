using Tal;

public static partial class LogisticsTests
{
    public static void LotChecks(){
        var v=Valley.Create(263);
        int a=Supply(v,"apple",5,"sort.discovery");
        var old=v.S.Lots.Single();
        var proposal=v.PlanReview(a,2)!;
        Check(!proposal.Line.Traced&&proposal.Line.Meets&&proposal.Line.Fresh==100,"Beleg fehlt, Frische stimmt");
        Check(!v.SaveStandard(new(1,31)).Ok&&!v.SaveStandard(new(3,10)).Ok,"unzulässige Prüfgrenzen");
        Yes(v.SaveStandard(new(1,1,true)));
        Check(!v.CommitReview(proposal).Ok&&v.PlanReview(a,0)==null&&v.PlanReview(a,6)==null,"veraltete oder ungültige Auswahl");
        var bytes=ValleyStore.Encode(v);
        proposal=v.PlanReview(a,2)!;
        Check(!proposal.Line.Meets&&proposal.Line.Findings.Contains("Herkunft")&&bytes.SequenceEqual(ValleyStore.Encode(v)),"Vorschau unverbindlich");
        Yes(v.CommitReview(proposal));
        Check(!v.CommitReview(proposal).Ok&&v.AvailableStock("apple",1)==3&&v.Stock==5,"Sperrung ohne Doppelbuchung");
        v=Reload(v);
        var held=v.S.Lots.Single(l=>l.HeldSince>0);
        Check(v.InspectLot(held,v.Standard).Hold&&!v.InspectLot(v.S.Lots.Single(l=>l.HeldSince==0),v.Standard).Hold,"Anzeige nach Teilung");
        Check(held.Origin==a&&held.Cultivar==old.Cultivar&&held.Until==old.Until&&held.Q==old.Q&&held.N==2,"Herkunft und Haltbarkeit beim Teilen");
        Corrupt(v,w=>w.S.Lots[1]=held with{HeldSince=0});
        Corrupt(v,w=>w.S.Inspections=w.S.Inspections! with{Standard=new(-1)});
        Check(!v.PlanFreight(new(0,-1,6,Lot:held.Id)).CanStart,"keine gesperrte Lieferung");
        var sale=v.Offer(v.Market.Id,"apple",1,5)!;
        Check(sale.Units==3,"nur freie Ware anbieten");
        Yes(v.Ship(sale));
        Check(!v.CommitReview(v.PlanReview(a,1)).Ok,"keine Sperre im Verkauf");
        Corrupt(v,w=>w.S.Lots[0]=w.S.Lots[0] with{HeldSince=w.F.Day});
        Until(v,()=>!v.Busy);
        v=Reload(v);
        Check(v.Stock==2&&v.Snack()==null&&v.Offer(v.Market.Id,"apple",1,1)==null,"gesperrte Restware weder verkäuflich noch essbar");
        Yes(v.CommitReview(v.PlanReview(held.Id,1)));
        Check(v.AvailableStock("apple",1)==1&&v.S.Lots.All(l=>l.Origin==a&&l.Until==old.Until),"Teilfreigabe");
        while(v.F.Day<=old.Until)Yes(v.Finish());
        v=Reload(v);
        Check(v.Stock==0&&v.S.Spoiled==2&&v.Ledger.Lost==2,"kein Einfrieren der Haltbarkeit");
        Console.WriteLine("OK Chargenprüfung · 5 Äpfel, 2 gesperrt, 3 verkauft, 1 teilfreigegeben, 2 fällige Stück verloren · Beleg und Gegenprüfung");

        v=Valley.Create(263);v.F.Money=500;
        int shed=Build(v,new(4,3));a=Supply(v,"apple",4,"sort.grieve");
        int b=Supply(v,"radish");
        Yes(v.SaveStandard(new(2,1,true)));
        var bulk=v.ReviewExceptions();
        Check(bulk.Length==2&&!v.HoldExceptions(bulk.Take(1).ToArray()).Ok,"unvollständige Sammelprüfung");
        var tour=v.PlanFreight(new(0,shed,3,Lot:a));
        Yes(v.Send(tour));
        Check(!v.HoldExceptions(bulk).Ok&&v.S.Lots.All(l=>l.HeldSince==0)&&!v.CommitReview(v.PlanReview(a,1)).Ok,"Reservierung gewinnt, kein Teilvollzug");
        Corrupt(v,w=>{
            w.S.Lots[0]=w.S.Lots[0] with{HeldSince=w.F.Day};
        });
        Until(v,()=>!v.Busy);v=Reload(v);
        var again=v.ReviewExceptions();
        Check(again.Length==3,"Umlagerung und Kühlraum");
        Yes(v.HoldExceptions(again));
        Check(v.Stock==5&&v.ReviewExceptions().Length==0&&v.AvailableStock("radish",1)==0,"Sammelsperre");
        var cold=v.S.Lots.Single(l=>l.Store==shed);
        Check(!v.PlanFreight(new(shed,0,2)).CanStart&&v.Stored(shed)==3,"Stellplätze trotz Sperre");
        for(int i=0;i<2;i++)Yes(v.Finish());
        v=Reload(v);
        Check(v.FindLot(cold.Id)!.Until>cold.Until&&v.Stored(shed)==3,"Kühlkette läuft weiter");
        Yes(v.CommitReview(v.PlanReview(cold.Id,2)));
        Check(v.PlanFreight(new(shed,0,3)).Count==2,"Teilfreigabe gekühlter Ware");
        Console.WriteLine("OK Prüflos · Sammelsperre mit Nachprüfung, Kühlung, Lagerkapazität, Fristen, Transport und Teilfreigabe");

        v=Valley.Create(263);v.F.Money=500;
        Yes(v.Build("kitchen",new(4,3)));int k=v.S.Workshops.Single().Id;
        Yes(v.BuyPacks("pack.weit",1));a=Supply(v,"apple",2,"sort.discovery");
        Yes(v.CommitReview(v.PlanReview(a,1)));
        Check(!v.Prepare(k,"apfelmus",1).Ok,"keine gesperrte Zutat");
        int free=v.S.Lots.Single(l=>l.HeldSince!=0).Id;
        Yes(v.CommitReview(v.PlanReview(free,1)));
        Yes(v.Prepare(k,"apfelmus",1));
        Check(!v.CommitReview(v.PlanReview(a,1)).Ok,"laufende Verarbeitung geschützt");
        Until(v,()=>!v.Busy);
        Yes(v.Finish());Work(v,v.FetchJar(k,v.F.Kitchen.Single().Id));
        v=Reload(v);
        var product=v.S.Lots.Single();
        Check(product.Cultivar=="sort.discovery"&&product.Inputs!.Sum(x=>x.N)==2&&product.Inputs!.All(x=>x.Lot==a),"durchgehender Ursprung");
        Check(!v.InspectLot(product,new(0,0,true)).Meets,"kein Herkunftsnachweis durch Verarbeitung");
        for(int i=0;i<40;i++)Yes(v.CommitReview(v.PlanReview(product.Id,1)));
        v=Reload(v);
        Check(v.S.Inspections!.Recent.Length==32&&v.S.Lots.Single().HeldSince==0,"begrenztes Protokoll");
        Console.WriteLine("OK Prüfplan · Rohware, Teilung, Reservierung, Apfelmus, Prüfung unvollständiger Herkunft und begrenztes Protokoll");
    }
}
