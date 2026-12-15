using Tal;

// Same account and same perishable goods before the forecast and on waking.
public static partial class LogisticsTests
{
    static void CoolingChoices(){
        var v=Valley.Create(263);v.F.Money=500;
        int a=Build(v,new(4,3)),b=Build(v,new(-6,4));
        Check(v.CompareCooling(-4,200).Length==0&&v.CompareCooling(a,2001).Length==0,"Unbekannter Raum oder falsches Limit");
        Supply(v,"carp",8);Send(v,new(0,a,4));Send(v,new(0,b,4));Yes(v.Finish());
        Yes(v.ConfigureCold(a,0,0));v=Reload(v);
        var trial=v.CompareCooling(a,200);
        Check(trial.Length==3&&trial[2].Room.Cost>0&&trial[0].Room.Load==0,"Drei Stufen");
        decimal need=trial[2].Room.Cost;
        int cents=(int)(need*100);
        v.F.Money=need;
        byte[] before=ValleyStore.Encode(v);
        var blocked=v.CompareCooling(a,cents-1)[2];
        var on=v.CompareCooling(a,cents)[2];
        Check(!blocked.Room.Enabled&&blocked.OtherStops==0&&blocked.Room.Saved==0,"Ein Cent unter Limit");
        Check(on.Room.Enabled&&on.Room.Saved==4&&on.OtherStops==1&&on.Total==need,"Gemeinsame Kasse in Standortfolge");
        Check(v.CompareCooling(a,cents)[0].Total==need&&before.SequenceEqual(ValleyStore.Encode(v)),"Kein Vorgriff");
        v.F.Money=need-.01m;
        Check(!v.CompareCooling(a,cents)[2].Room.Enabled,"Fehlender Cent in der Kasse");
        v.F.Money=need;
        for(int i=0;i<3;i++){
            var copy=Reload(v);var option=copy.CompareCooling(a,cents)[i];
            Yes(copy.ConfigureCold(a,i,cents));
            Check(option.Room==copy.CoolingPlan().Single(r=>r.Site==a),"Gleiche Berechnung");
            Yes(copy.Finish());copy=Reload(copy);
            Check(copy.F.Money==need-option.Total&&copy.Stored(a)==option.Room.Saved&&
                copy.S.Flow!.Meter[0].Stopped==option.OtherStops,"Nacht, Kasse und gerettete Ware");
        }
        Console.WriteLine("OK KÜHLVERGLEICH · zwei Schuppen, drei Stufen, Grenze auf einen Cent, Kassenfolge, Nacht und Neuladen");
    }
    static void DispatchChoices(){
        var v=Valley.Create(263);v.F.Money=500;
        var sale=new Shipment(0,Valley.Village,3);
        Check(v.PlanFreight(sale).Block==FreightBlock.Stock&&v.OtherLoads(sale).Length==0,"Keine Ware erfinden");
        int a=Build(v,new(4,3)),b=Build(v,new(-6,4));
        int fish=Supply(v,"carp",13);
        var move=sale with{Target=a,Lot=fish};
        Send(v,move with{Limit=6});Send(v,move with{Limit=6});
        v=Reload(v);
        byte[] start=ValleyStore.Encode(v);
        var full=v.PlanFreight(move);
        var alt=v.OtherLoads(move);
        Check(full.Block==FreightBlock.Full&&alt.Length>0&&alt.All(row=>row.Plan.CanStart),"Volle Zelle");
        var toB=alt.Single(row=>row.Plan.Options.Target==b).Plan;
        Check(toB.Options==move with{Target=b}&&toB.Count==1&&start.SequenceEqual(ValleyStore.Encode(v)),"Genau die freie Teilcharge");
        var none=sale with{Mask=0};
        Check(v.PlanFreight(none).Block==FreightBlock.Households&&v.OtherLoads(none).Any(o=>o.Plan.Options==sale),"Auswahl bleibt bis Übernahme leer");
        Yes(v.CommitReview(v.PlanReview(fish,1)!));
        var held=ValleyStore.Encode(v);
        Check(v.PlanFreight(toB.Options).Block==FreightBlock.Inspection&&!v.Send(toB).Ok&&held.SequenceEqual(ValleyStore.Encode(v)),"Prüfsperre nach Angebot");
        int jar=Supply(v,"apfelmus");
        string pack=Valley.Library.Recipes["apfelmus"].Pack!;
        v.Packs.Used[pack]=v.Packs.Bought[pack]=1;v.Packs.Paid=Valley.PackQuote(pack,1);
        Check(v.PlanFreight(move with{Target=b,Lot=jar}).Block==FreightBlock.Unfit,"Glas ohne Kühlgewinn");
        var poor=Reload(v);
        foreach(var buyer in poor.Buyers)buyer.Wallet=0;
        Check(poor.PlanFreight(sale).Block==FreightBlock.Budget,"Kaufkraft");
        var satisfied=Reload(v);
        Array.Fill(satisfied.S.Flow!.Bought,5);
        Check(satisfied.PlanFreight(sale).Block==FreightBlock.Demand,"Kein Bedarf");
        var saved=ValleyStore.Decode(start);
        Work(saved,saved.Send(toB));saved=Reload(saved);
        Check(saved.Stored(a)==12&&saved.Stored(b)==1&&saved.Stock==13&&!saved.Send(toB).Ok,"Geprüfter Umweg genau einmal");
        Console.WriteLine("OK TOURALTERNATIVEN · volle Zelle, Teilcharge, Prüfsperre, Kühlbedarf, Nachfrage, Kaufkraft und echte Umlagerung");
    }
}
