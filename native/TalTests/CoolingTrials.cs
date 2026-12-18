using Tal;  // ↳ Importiert Tal

// Same account and same perishable goods before the forecast and on waking.
public static partial class LogisticsTests  // ↳ Definiert die Klasse LogisticsTests
{  // ↳ Beginn von LogisticsTests
    static void CoolingChoices(){  // ↳ Definiert die Aktion CoolingChoices
        var v=Valley.Create(263);v.F.Money=500;  // ↳ Initialisiert v mit Valley.Create(263)
        int a=Build(v,new(4,3)),b=Build(v,new(-6,4));  // ↳ Legt a, b vom Typ int an
        Check(v.CompareCooling(-4,200).Length==0&&v.CompareCooling(a,2001).Length==0,"Unbekannter Raum oder falsches Limit");  // ↳ Prüft „Unbekannter Raum oder falsches Limit“
        Supply(v,"carp",8);Send(v,new(0,a,4));Send(v,new(0,b,4));Yes(v.Finish());  // ↳ Ruft Supply auf
        Yes(v.ConfigureCold(a,0,0));v=Reload(v);  // ↳ Ruft Yes mit v.ConfigureCold(a,0,0) auf
        var trial=v.CompareCooling(a,200);  // ↳ Initialisiert trial mit v.CompareCooling(a,200)
        Check(trial.Length==3&&trial[2].Room.Cost>0&&trial[0].Room.Load==0,"Drei Stufen");  // ↳ Prüft „Drei Stufen“
        decimal need=trial[2].Room.Cost;  // ↳ Initialisiert need mit trial[2].Room.Cost
        int cents=(int)(need*100);  // ↳ Initialisiert cents mit (int)(need*100)
        v.F.Money=need;  // ↳ Setzt v.F.Money auf need
        byte[] before=ValleyStore.Encode(v);  // ↳ Initialisiert before mit ValleyStore.Encode(v)
        var blocked=v.CompareCooling(a,cents-1)[2];  // ↳ Initialisiert blocked mit v.CompareCooling(a,cents-1)[2]
        var on=v.CompareCooling(a,cents)[2];  // ↳ Initialisiert on mit v.CompareCooling(a,cents)[2]
        Check(!blocked.Room.Enabled&&blocked.OtherStops==0&&blocked.Room.Saved==0,"Ein Cent unter Limit");  // ↳ Prüft „Ein Cent unter Limit“
        Check(on.Room.Enabled&&on.Room.Saved==4&&on.OtherStops==1&&on.Total==need,"Gemeinsame Kasse in Standortfolge");  // ↳ Prüft „Gemeinsame Kasse in Standortfolge“
        Check(v.CompareCooling(a,cents)[0].Total==need&&before.SequenceEqual(ValleyStore.Encode(v)),"Kein Vorgriff");  // ↳ Prüft „Kein Vorgriff“
        v.F.Money=need-.01m;  // ↳ Setzt v.F.Money auf need-.01m
        Check(!v.CompareCooling(a,cents)[2].Room.Enabled,"Fehlender Cent in der Kasse");  // ↳ Prüft „Fehlender Cent in der Kasse“
        v.F.Money=need;  // ↳ Setzt v.F.Money auf need
        for(int i=0;i<3;i++){  // ↳ Wiederholt den Schritt, solange i<3
            var copy=Reload(v);var option=copy.CompareCooling(a,cents)[i];  // ↳ Initialisiert copy mit Reload(v)
            Yes(copy.ConfigureCold(a,i,cents));  // ↳ Ruft Yes auf
            Check(option.Room==copy.CoolingPlan().Single(r=>r.Site==a),"Gleiche Berechnung");  // ↳ Prüft „Gleiche Berechnung“
            Yes(copy.Finish());copy=Reload(copy);  // ↳ Ruft Yes mit copy.Finish() auf
            Check(copy.F.Money==need-option.Total&&copy.Stored(a)==option.Room.Saved&&  // ↳ Prüft „Nacht, Kasse und gerettete Ware“
                copy.S.Flow!.Meter[0].Stopped==option.OtherStops,"Nacht, Kasse und gerettete Ware");  // ↳ Verknüpft die Teilausdrücke mit ==
        }  // ↳ Ende von Zählschleife
        Console.WriteLine("OK KÜHLVERGLEICH · zwei Schuppen, drei Stufen, Grenze auf einen Cent, Kassenfolge, Nacht und Neuladen");  // ↳ Gibt "OK KÜHLVERGLEICH · zwei… aus
    }  // ↳ Ende von CoolingChoices
    static void DispatchChoices(){  // ↳ Definiert die Aktion DispatchChoices
        var v=Valley.Create(263);v.F.Money=500;  // ↳ Initialisiert v mit Valley.Create(263)
        var sale=new Shipment(0,Valley.Village,3);  // ↳ Initialisiert sale mit ein neues Objekt vom Typ Shipment
        Check(v.PlanFreight(sale).Block==FreightBlock.Stock&&v.OtherLoads(sale).Length==0,"Keine Ware erfinden");  // ↳ Prüft „Keine Ware erfinden“
        int a=Build(v,new(4,3)),b=Build(v,new(-6,4));  // ↳ Legt a, b vom Typ int an
        int fish=Supply(v,"carp",13);  // ↳ Initialisiert fish mit Supply(v,"carp",13)
        var move=sale with{Target=a,Lot=fish};  // ↳ Initialisiert move mit eine Kopie von sale mit angepassten Werten
        Send(v,move with{Limit=6});Send(v,move with{Limit=6});  // ↳ Ruft Send auf
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        byte[] start=ValleyStore.Encode(v);  // ↳ Initialisiert start mit ValleyStore.Encode(v)
        var full=v.PlanFreight(move);  // ↳ Initialisiert full mit v.PlanFreight(move)
        var alt=v.OtherLoads(move);  // ↳ Initialisiert alt mit v.OtherLoads(move)
        Check(full.Block==FreightBlock.Full&&alt.Length>0&&alt.All(row=>row.Plan.CanStart),"Volle Zelle");  // ↳ Prüft „Volle Zelle“
        var toB=alt.Single(row=>row.Plan.Options.Target==b).Plan;  // ↳ Initialisiert toB mit alt.Single(row=>row.Plan.Options.Target==b…
        Check(toB.Options==move with{Target=b}&&toB.Count==1&&start.SequenceEqual(ValleyStore.Encode(v)),"Genau die freie Teilcharge");  // ↳ Prüft „Genau die freie Teilcharge“
        var none=sale with{Mask=0};  // ↳ Initialisiert none mit eine Kopie von sale mit angepassten Werten
        Check(v.PlanFreight(none).Block==FreightBlock.Households&&v.OtherLoads(none).Any(o=>o.Plan.Options==sale),"Auswahl bleibt bis Übernahme leer");  // ↳ Prüft „Auswahl bleibt bis Übernahme leer“
        Yes(v.CommitReview(v.PlanReview(fish,1)!));  // ↳ Ruft Yes auf
        var held=ValleyStore.Encode(v);  // ↳ Initialisiert held mit ValleyStore.Encode(v)
        Check(v.PlanFreight(toB.Options).Block==FreightBlock.Inspection&&!v.Send(toB).Ok&&held.SequenceEqual(ValleyStore.Encode(v)),"Prüfsperre nach Angebot");  // ↳ Prüft „Prüfsperre nach Angebot“
        int jar=Supply(v,"apfelmus");  // ↳ Initialisiert jar mit Supply(v,"apfelmus")
        string pack=Valley.Library.Recipes["apfelmus"].Pack!;  // ↳ Initialisiert pack mit Valley.Library.Recipes["apfelmus"].Pack!
        v.Packs.Used[pack]=v.Packs.Bought[pack]=1;v.Packs.Paid=Valley.PackQuote(pack,1);  // ↳ Setzt v.Packs.Used[pack] auf v.Packs.Bought[pack]=1
        Check(v.PlanFreight(move with{Target=b,Lot=jar}).Block==FreightBlock.Unfit,"Glas ohne Kühlgewinn");  // ↳ Prüft „Glas ohne Kühlgewinn“
        var poor=Reload(v);  // ↳ Initialisiert poor mit Reload(v)
        foreach(var buyer in poor.Buyers)buyer.Wallet=0;  // ↳ Verarbeitet jedes buyer aus poor.Buyers
        Check(poor.PlanFreight(sale).Block==FreightBlock.Budget,"Kaufkraft");  // ↳ Prüft „Kaufkraft“
        var satisfied=Reload(v);  // ↳ Initialisiert satisfied mit Reload(v)
        Array.Fill(satisfied.S.Flow!.Bought,5);  // ↳ Ruft Array.Fill auf
        Check(satisfied.PlanFreight(sale).Block==FreightBlock.Demand,"Kein Bedarf");  // ↳ Prüft „Kein Bedarf“
        var saved=ValleyStore.Decode(start);  // ↳ Initialisiert saved mit ValleyStore.Decode(start)
        Work(saved,saved.Send(toB));saved=Reload(saved);  // ↳ Ruft Work auf
        Check(saved.Stored(a)==12&&saved.Stored(b)==1&&saved.Stock==13&&!saved.Send(toB).Ok,"Geprüfter Umweg genau einmal");  // ↳ Prüft „Geprüfter Umweg genau einmal“
        Console.WriteLine("OK TOURALTERNATIVEN · volle Zelle, Teilcharge, Prüfsperre, Kühlbedarf, Nachfrage, Kaufkraft und echte Umlagerung");  // ↳ Gibt "OK TOURALTERNATIVEN · volle… aus
    }  // ↳ Ende von DispatchChoices
}  // ↳ Ende von LogisticsTests
