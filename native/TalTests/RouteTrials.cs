using Bloom;
using Tal;

public static class RouteTrials
{
    static void Check(bool ok,string detail){if(!ok)throw new Exception("Erntewege · "+detail);}
    static void Do(Result r)=>Check(r.Ok,r.Message);
    static void Drain(Valley v){
        for(int i=0;v.Busy&&i<5000;i++)v.Advance(.1);
        Check(!v.Busy,"Aufträge blockiert");
    }

    static byte[] Prepare(bool corner){
        var v=Valley.Create(263);
        v.F.Money=400; // Identisches Versuchskapital, danach reguläre Käufe und Arbeit.
        if(corner){
            Do(v.BuildLine("path",Shapes.Bend(v.Home.Door,new(-2,-3),new(-1,5))));
            Do(v.PrepareBeds([new(0,0),new(10,0),new(10,2),new(4,2),new(4,6),new(0,6)],PlotStyle.Outline));
        }else Do(v.PrepareBeds([new(-8,4),new(2,8)],PlotStyle.Rectangle));
        Drain(v);
        Check(v.F.Tiles.Count==18,"Fläche");
        Do(v.Buy("radish",18-v.F.Seeds["radish"]));
        Do(v.Group(v.F.Tiles.Select(t=>t.Id)));
        int zone=v.S.Zones.Single().Id;
        Do(v.GroupOrder(zone,"sow"));Drain(v);
        for(int i=0;i<10&&v.F.Tiles.Any(t=>!t.Ready);i++){
            if(v.F.Tiles.Any(t=>t.Weed)){Do(v.GroupOrder(zone,"weed"));Drain(v);}
            if(v.F.Tiles.Any(t=>!v.Game.Wet(t)&&v.S.Water.Need(t)>0)){
                Do(v.GroupOrder(zone,"water"));Drain(v);
            }
            Do(v.Finish());
        }
        Check(v.Stock==0&&v.F.Tiles.All(t=>t.Ready&&t.Crop=="radish"),"erntereifer Bestand");
        Do(v.Order("walk",v.Home.Door));Drain(v);
        return ValleyStore.Encode(v);
    }

    static (double Metres,Lot[] Lots) Measure(byte[] start,int capacity,string label){
        var v=ValleyStore.Decode(start);
        decimal cash=v.F.Money;
        if(capacity==14)Do(v.Upgrade());
        if(capacity==24)Do(v.BuyBarrow());
        Check(v.LoadLimit==capacity&&cash-v.F.Money==(capacity==6?0:capacity==14?45:Valley.BarrowPrice),"Kosten");
        double initial=v.Player.Metres,clock=v.F.Played;
        Do(v.GroupOrder(v.S.Zones.Single().Id,"harvest"));
        var sample=ValleyStore.Decode(start);
        Do(sample.GroupOrder(sample.S.Zones.Single().Id,"harvest"));
        var snapshot=ValleyStore.Encode(sample);
        var estimate=Preview(sample).Options.Single(x=>x.Limit==capacity);
        Check(snapshot.SequenceEqual(ValleyStore.Encode(sample))&&sample.F.Money-v.F.Money==estimate.Price&&
            v.Capacity==estimate.Storage&&estimate.Standing==0,"Kaufvorschau");
        List<int> loads=[];
        for(int i=0;v.Busy&&i<10000;i++){
            int units=v.InHand;
            v.Advance(.05);
            if(units>0&&v.InHand==0){
                Check(v.Player.At==v.Home.Door,"Einlagerung außerhalb des Hauses");
                loads.Add(units);
            }
        }
        Check(!v.Busy&&v.InHand==0&&v.Player.At==v.Home.Door&&v.Stock==18&&v.S.Lots.Count==18&&
              v.F.Tiles.All(t=>t.Crop=="")&&Enumerable.Range(0,3).Sum(q=>v.AvailableStock("radish",q))==18,"Erntebilanz");
        Check(loads.SequenceEqual(capacity switch{6=>new[]{6,6,6},14=>new[]{14,4},_=>new[]{18}}),"Teilladungen");
        double metres=v.Player.Metres-initial;
        double minutes=(v.F.Played-clock)*Valley.ClockRate;
        Check(estimate.Trips==loads.Count&&estimate.Quantity==18&&estimate.Stops.Where(x=>x.Unloaded>0)
            .Select(x=>x.Unloaded).SequenceEqual(loads),"vorhergesagte Lieferungen");
        Check(Math.Abs(metres-estimate.Metres)<1e-5&&Math.Abs(minutes-estimate.Minutes)<.11*(loads.Count+18),$"Schätzung und Ausführung · {metres} / {estimate.Metres}, {minutes} / {estimate.Minutes}, {sample.S.Body}");
        Console.WriteLine(FormattableString.Invariant($"OK Ernteprognose · {label} · {capacity} · {estimate.Trips} Wege · {estimate.Metres:F2} m · Plan {estimate.Minutes:F2} min · tatsächlich {minutes:F2} min"));
        Console.WriteLine($"Erntewege · {label} · Kapazität {capacity} · 18 Radieschen · {loads.Count} {(loads.Count==1?"Einlagerung":"Einlagerungen")} · {metres:F1} m · {(v.F.Played-clock)*Valley.ClockRate:F1} min");
        return (metres,v.S.Lots.ToArray());
    }

    static GardenRun Preview(Valley v)=>GardenRun.Begin(v)??throw new InvalidOperationException("Vorschau fehlt");

    static void CheckReturns(byte[] start){
        Valley Collect(int count){
            var v=ValleyStore.Decode(start);
            foreach(var t in v.F.Tiles.Take(count))Do(v.Order("harvest",v.By(t.Id)!.At));
            for(int i=0;i<2000&&v.InHand==0;i++)v.Advance(.05);
            Check(v.InHand==1&&v.Player.Next==null,"Erste Teilladung");
            return v;
        }
        var v=Collect(2);
        var r=Preview(v);
        Check(r.Omit(0)&&r.Stops.Count==1&&r.Stops[0].Job.Tool=="deliver"&&!r.Omit(0),"Pflichtweg");
        Do(r.Apply(v));
        v=ValleyStore.Decode(ValleyStore.Encode(v));
        var lot=v.InBasket!;
        Check(!Preview(v).CanChange(0)&&v.AvailableStock(lot.K,lot.Q)==0&&v.InHand==1,"noch unterwegs");
        Drain(v);
        Check(v.Player.At==v.Home.Door&&v.AvailableStock(lot.K,lot.Q)==1,"letzte Lieferung");
        v=Collect(9);
        for(int i=0;i<2000&&!(v.Player.Jobs[0].Tool=="deliver"&&v.Player.Next!=null);i++)v.Advance(.05);
        v=ValleyStore.Decode(ValleyStore.Encode(v));
        var at=v.Player.Next;double fraction=v.Player.Alpha,m=v.Player.Metres;
        r=Preview(v);
        Check(at!=null&&v.InHand==6&&!r.Swap(0,1)&&r.Swap(1,2)&&r.Omit(3)&&r.Options[0].Quantity==8,"Rückweg");
        Do(r.Apply(v));Check(v.Player.Next==at&&v.Player.Alpha==fraction,"Fußschritt");
        Drain(v);
        Check(v.Stock==8&&v.InHand==0&&Math.Abs(v.Player.Metres-m-r.Metres)<1e-5,"gebundener Weg");
        v=Collect(4);v.F.Minutes=1439.97;
        r=Preview(v);
        Check(r.CrossesNight&&!r.CanSuggest&&r.Omit(1),"Tageswechsel");
        v.Advance(.1);
        Check(!r.Apply(v).Ok,"alte Prognose");
        v=ValleyStore.Decode(ValleyStore.Encode(v));Drain(v);
        Check(v.Stock==4&&v.InHand==0,"Teilladung über Mitternacht");
        Console.WriteLine("OK Rückweg · Teilladung, letzter Auftrag entfernt, Verkaufsfreigabe, Neustart auf dem Rückweg, Mitternacht");
    }

    static void StorageLimit(byte[] start){
        var v=ValleyStore.Decode(start);
        for(int i=v.Capacity-4;i>0;i--){
            (v.F.Free(true)>0?v.F.Bag:v.F.House)["apple"][1]++;
            v.S.Lots.Add(new(v.F.Next++,"apple",1,1,v.F.Day,v.F.Day+Valley.ShelfLife("apple")-1));
        }
        Do(v.GroupOrder(v.S.Zones.Single().Id,"harvest"));
        var save=ValleyStore.Encode(v);
        var r=Preview(v);
        Check(!r.CanSuggest&&r.Options.Select(x=>x.Quantity).SequenceEqual([4,16,4]),"zusätzlicher Stauraum nur beim großen Korb");
        Check(r.Options[0].Standing==14&&r.TrimToStorage()&&r.Stops.Count==4&&!r.CanTrim,"Platzvorschlag");
        Check(save.SequenceEqual(ValleyStore.Encode(v)),"Änderung vor Bestätigung");
        Do(r.Apply(v));Drain(v);
        var direct=ValleyStore.Decode(save);Drain(direct);
        Check(v.Stock==v.Capacity&&v.S.Lots.SequenceEqual(direct.S.Lots)&&v.Player.Metres==direct.Player.Metres&&
            v.F.Tiles.Count(t=>t.Ready)==14,"unnötige Anfahrt oder verlorener Ertrag");
        Do(v.GroupOrder(v.S.Zones.Single().Id,"harvest"));r=Preview(v);
        Check(r.Metres==0&&r.TrimToStorage()&&r.Stops.Count==0,"volles Lager");
        Do(r.Apply(v));Check(!v.Busy,"Entwurf übernommen");
        v=ValleyStore.Decode(save);r=Preview(v);
        Check(r.TrimToStorage(),"Platz");
        Do(v.Upgrade());Check(!r.Apply(v).Ok,"Kapazitätsänderung");
        Drain(v);Check(v.Stock==v.Capacity&&v.F.Tiles.Count(t=>t.Ready)==2,"großer Korb");
        Console.WriteLine("OK Lagerprüfung · 4 freie Plätze, 18 Beete, kein Leerlauf, kein Verlust, großer Korb und Karre getrennt");
    }
    static void Mixed(){
        var v=Valley.Create(263);
        v.F.Money=200;
        Cell[] beds=[new(7,4),new(-8,0),new(6,0),new(-8,4),new(4,4),new(-6,0),new(4,0),new(-6,4)];
        foreach(var c in beds)Do(v.Order("hoe",c));
        Drain(v);
        Do(v.Buy("radish",6));Do(v.Buy("carrot",4));
        for(int i=0;i<beds.Length;i++)Do(v.Order("sow",beds[i],i%2==0?"carrot":"radish",i==5?1:0));
        Drain(v);
        Do(v.Group(v.F.Tiles.Select(t=>t.Id)));int id=v.S.Zones.Single().Id;
        for(int i=0;i<12&&v.F.Tiles.Any(t=>!t.Ready);i++){
            if(v.F.Tiles.Any(t=>t.Weed)){Do(v.GroupOrder(id,"weed"));Drain(v);}
            if(v.F.Tiles.Any(t=>!v.Game.Wet(t)&&v.S.Water.Need(t)>0)){Do(v.GroupOrder(id,"water"));Drain(v);}
            Do(v.Finish());
        }
        foreach(var c in beds)Do(v.Order("harvest",c));
        var r=Preview(v);double first=r.Metres;
        Check(r.Stops.Select(s=>s.Goods).Distinct().Count()==2&&r.Stops[5].Picked==2&&
            r.Stops[4].Unloaded==5&&r.Options[0].Quantity==9,"ungeteilte doppelte Ernte");
        Check(r.Suggest()&&r.Minutes<r.InitialMinutes,"Mischkultur umsortieren");
        Do(r.Apply(v));int n=r.Options[0].Quantity;
        double m=v.Player.Metres;Drain(v);
        Check(v.Stock==n&&n==9&&v.S.Lots.Count==8&&Math.Abs(v.Player.Metres-m-r.Metres)<1e-5&&v.InHand==0,"tatsächliche Wege");
        Console.WriteLine(FormattableString.Invariant($"OK Mischkultur · 8 Beete, 9 Stück in 8 Chargen · {first:F2} → {r.Metres:F2} m · {r.Options[0].Trips} Lieferungen"));
    }

    public static void Run(){
        Mixed();
        foreach(bool corner in new[]{false,true}){
            string label=corner?"L-Umriss mit Kurvenweg":"Rechteck auf Wiese";
            var start=Prepare(corner);
            if(!corner){CheckReturns(start);StorageLimit(start);}
            var small=Measure(start,6,label);
            var large=Measure(start,14,label);
            var wheel=Measure(start,24,label);
            Check(small.Lots.SequenceEqual(large.Lots)&&small.Lots.SequenceEqual(wheel.Lots),"abweichende Chargen");
            Check(small.Metres>large.Metres&&large.Metres>wheel.Metres,"keine Wegersparnis");
        }
    }
}
