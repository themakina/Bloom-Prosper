using Bloom;  // ↳ Importiert Bloom
using Tal;  // ↳ Importiert Tal

public static class RouteTrials  // ↳ Definiert die Klasse RouteTrials
{  // ↳ Beginn von RouteTrials
    static void Check(bool ok,string detail){if(!ok)throw new Exception("Erntewege · "+detail);}  // ↳ Definiert die Aktion Check
    static void Do(Result r)=>Check(r.Ok,r.Message);  // ↳ Do liefert Check(r.Ok,r.Message)
    static void Drain(Valley v){  // ↳ Definiert die Aktion Drain
        for(int i=0;v.Busy&&i<5000;i++)v.Advance(.1);  // ↳ Wiederholt den Schritt, solange v.Busy&&i<5000
        Check(!v.Busy,"Aufträge blockiert");  // ↳ Prüft „Aufträge blockiert“
    }  // ↳ Ende von Drain

    static byte[] Prepare(bool corner){  // ↳ Definiert Prepare mit Rückgabetyp byte[]
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        v.F.Money=400; // Identisches Versuchskapital, danach reguläre Käufe und Arbeit.  // ↳ Setzt v.F.Money auf 400
        if(corner){  // ↳ Führt den Zweig aus, wenn corner
            Do(v.BuildLine("path",Shapes.Bend(v.Home.Door,new(-2,-3),new(-1,5))));  // ↳ Ruft Do auf
            Do(v.PrepareBeds([new(0,0),new(10,0),new(10,2),new(4,2),new(4,6),new(0,6)],PlotStyle.Outline));  // ↳ Ruft Do auf
        }else Do(v.PrepareBeds([new(-8,4),new(2,8)],PlotStyle.Rectangle));  // ↳ Ende von Bedingung corner
        Drain(v);  // ↳ Ruft Drain mit v auf
        Check(v.F.Tiles.Count==18,"Fläche");  // ↳ Prüft „Fläche“
        Do(v.Buy("radish",18-v.F.Seeds["radish"]));  // ↳ Ruft Do auf
        Do(v.Group(v.F.Tiles.Select(t=>t.Id)));  // ↳ Ruft Do auf
        int zone=v.S.Zones.Single().Id;  // ↳ Initialisiert zone mit v.S.Zones.Single().Id
        Do(v.GroupOrder(zone,"sow"));Drain(v);  // ↳ Ruft Do auf
        for(int i=0;i<10&&v.F.Tiles.Any(t=>!t.Ready);i++){  // ↳ Wiederholt den Schritt, solange i<10&&v.F.Tiles.Any(t=>!t.Ready)
            if(v.F.Tiles.Any(t=>t.Weed)){Do(v.GroupOrder(zone,"weed"));Drain(v);}  // ↳ Führt den Zweig aus, wenn v.F.Tiles.Any(t=>t.Weed)
            if(v.F.Tiles.Any(t=>!v.Game.Wet(t)&&v.S.Water.Need(t)>0)){  // ↳ Führt den Zweig aus, wenn v.F.Tiles.Any(t=>!v.Game.Wet(t)&&v.S…
                Do(v.GroupOrder(zone,"water"));Drain(v);  // ↳ Ruft Do auf
            }  // ↳ Ende von Bedingung v.F.Tiles.Any(t=>!v.Game.Wet(t…
            Do(v.Finish());  // ↳ Ruft Do mit v.Finish() auf
        }  // ↳ Ende von Zählschleife
        Check(v.Stock==0&&v.F.Tiles.All(t=>t.Ready&&t.Crop=="radish"),"erntereifer Bestand");  // ↳ Prüft „erntereifer Bestand“
        Do(v.Order("walk",v.Home.Door));Drain(v);  // ↳ Ruft Do auf
        return ValleyStore.Encode(v);  // ↳ Liefert ValleyStore.Encode(v)
    }  // ↳ Ende von Prepare

    static (double Metres,Lot[] Lots) Measure(byte[] start,int capacity,string label){  // ↳ Definiert Measure mit Rückgabetyp (double Metres,Lot[] Lots)
        var v=ValleyStore.Decode(start);  // ↳ Initialisiert v mit ValleyStore.Decode(start)
        decimal cash=v.F.Money;  // ↳ Initialisiert cash mit v.F.Money
        if(capacity==14)Do(v.Upgrade());  // ↳ Ruft Do mit v.Upgrade() auf, falls capacity==14
        if(capacity==24)Do(v.BuyBarrow());  // ↳ Ruft Do mit v.BuyBarrow() auf, falls capacity==24
        Check(v.LoadLimit==capacity&&cash-v.F.Money==(capacity==6?0:capacity==14?45:Valley.BarrowPrice),"Kosten");  // ↳ Prüft „Kosten“
        double initial=v.Player.Metres,clock=v.F.Played;  // ↳ Legt initial, clock vom Typ double an
        Do(v.GroupOrder(v.S.Zones.Single().Id,"harvest"));  // ↳ Ruft Do auf
        var sample=ValleyStore.Decode(start);  // ↳ Initialisiert sample mit ValleyStore.Decode(start)
        Do(sample.GroupOrder(sample.S.Zones.Single().Id,"harvest"));  // ↳ Ruft Do auf
        var snapshot=ValleyStore.Encode(sample);  // ↳ Initialisiert snapshot mit ValleyStore.Encode(sample)
        var estimate=Preview(sample).Options.Single(x=>x.Limit==capacity);  // ↳ Initialisiert estimate mit den eindeutigen Treffer aus Preview(sample).Options
        Check(snapshot.SequenceEqual(ValleyStore.Encode(sample))&&sample.F.Money-v.F.Money==estimate.Price&&  // ↳ Prüft „Kaufvorschau“
            v.Capacity==estimate.Storage&&estimate.Standing==0,"Kaufvorschau");  // ↳ Verknüpft die Teilausdrücke mit ==
        List<int> loads=[];  // ↳ Initialisiert loads mit []
        for(int i=0;v.Busy&&i<10000;i++){  // ↳ Wiederholt den Schritt, solange v.Busy&&i<10000
            int units=v.InHand;  // ↳ Initialisiert units mit v.InHand
            v.Advance(.05);  // ↳ Rückt die Simulation um .05 vor
            if(units>0&&v.InHand==0){  // ↳ Führt den Zweig aus, wenn units>0&&v.InHand==0
                Check(v.Player.At==v.Home.Door,"Einlagerung außerhalb des Hauses");  // ↳ Prüft „Einlagerung außerhalb des Hauses“
                loads.Add(units);  // ↳ Ergänzt units in loads
            }  // ↳ Ende von Bedingung units>0&&v.InHand==0
        }  // ↳ Ende von Zählschleife
        Check(!v.Busy&&v.InHand==0&&v.Player.At==v.Home.Door&&v.Stock==18&&v.S.Lots.Count==18&&  // ↳ Prüft „Erntebilanz“
              v.F.Tiles.All(t=>t.Crop=="")&&Enumerable.Range(0,3).Sum(q=>v.AvailableStock("radish",q))==18,"Erntebilanz");  // ↳ Ruft v.F.Tiles.All mit t=>t.Crop=="" auf
        Check(loads.SequenceEqual(capacity switch{6=>new[]{6,6,6},14=>new[]{14,4},_=>new[]{18}}),"Teilladungen");  // ↳ Prüft „Teilladungen“
        double metres=v.Player.Metres-initial;  // ↳ Initialisiert metres mit v.Player.Metres-initial
        double minutes=(v.F.Played-clock)*Valley.ClockRate;  // ↳ Initialisiert minutes mit (v.F.Played-clock)*Valley.ClockRate
        Check(estimate.Trips==loads.Count&&estimate.Quantity==18&&estimate.Stops.Where(x=>x.Unloaded>0)  // ↳ Prüft „vorhergesagte Lieferungen“
            .Select(x=>x.Unloaded).SequenceEqual(loads),"vorhergesagte Lieferungen");  // ↳ Ergänzt die Argumente von estimate.Stops.Where(x=>x…
        Check(Math.Abs(metres-estimate.Metres)<1e-5&&Math.Abs(minutes-estimate.Minutes)<.11*(loads.Count+18),$"Schätzung und Ausführung · {metres} / {estimate.Metres}, {minutes} / {estimate.Minutes}, {sample.S.Body}");  // ↳ Prüft Math.Abs(metres-estimate.Metres…
        Console.WriteLine(FormattableString.Invariant($"OK Ernteprognose · {label} · {capacity} · {estimate.Trips} Wege · {estimate.Metres:F2} m · Plan {estimate.Minutes:F2} min · tatsächlich {minutes:F2} min"));  // ↳ Gibt FormattableString.Invariant($"OK… aus
        Console.WriteLine($"Erntewege · {label} · Kapazität {capacity} · 18 Radieschen · {loads.Count} {(loads.Count==1?"Einlagerung":"Einlagerungen")} · {metres:F1} m · {(v.F.Played-clock)*Valley.ClockRate:F1} min");  // ↳ Gibt $"Erntewege · {label} ·… aus
        return (metres,v.S.Lots.ToArray());  // ↳ Liefert (metres,v.S.Lots.ToArray())
    }  // ↳ Ende von Measure

    static GardenRun Preview(Valley v)=>GardenRun.Begin(v)??throw new InvalidOperationException("Vorschau fehlt");  // ↳ Preview liefert GardenRun.Begin(v) oder ersatzweise throw new InvalidOpe…

    static void CheckReturns(byte[] start){  // ↳ Definiert die Aktion CheckReturns
        Valley Collect(int count){  // ↳ Definiert die lokale Funktion Collect
            var v=ValleyStore.Decode(start);  // ↳ Initialisiert v mit ValleyStore.Decode(start)
            foreach(var t in v.F.Tiles.Take(count))Do(v.Order("harvest",v.By(t.Id)!.At));  // ↳ Verarbeitet jedes t aus v.F.Tiles.Take(count)
            for(int i=0;i<2000&&v.InHand==0;i++)v.Advance(.05);  // ↳ Wiederholt den Schritt, solange i<2000&&v.InHand==0
            Check(v.InHand==1&&v.Player.Next==null,"Erste Teilladung");  // ↳ Prüft „Erste Teilladung“
            return v;  // ↳ Liefert v
        }  // ↳ Ende von Collect
        var v=Collect(2);  // ↳ Initialisiert v mit Collect(2)
        var r=Preview(v);  // ↳ Initialisiert r mit Preview(v)
        Check(r.Omit(0)&&r.Stops.Count==1&&r.Stops[0].Job.Tool=="deliver"&&!r.Omit(0),"Pflichtweg");  // ↳ Prüft „Pflichtweg“
        Do(r.Apply(v));  // ↳ Ruft Do mit r.Apply(v) auf
        v=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Setzt v auf ValleyStore.Decode(ValleyStore.Encode(v))
        var lot=v.InBasket!;  // ↳ Initialisiert lot mit v.InBasket!
        Check(!Preview(v).CanChange(0)&&v.AvailableStock(lot.K,lot.Q)==0&&v.InHand==1,"noch unterwegs");  // ↳ Prüft „noch unterwegs“
        Drain(v);  // ↳ Ruft Drain mit v auf
        Check(v.Player.At==v.Home.Door&&v.AvailableStock(lot.K,lot.Q)==1,"letzte Lieferung");  // ↳ Prüft „letzte Lieferung“
        v=Collect(9);  // ↳ Setzt v auf Collect(9)
        for(int i=0;i<2000&&!(v.Player.Jobs[0].Tool=="deliver"&&v.Player.Next!=null);i++)v.Advance(.05);  // ↳ Wiederholt den Schritt, solange i<2000&&!(v.Player.Jobs[0].Tool=…
        v=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Setzt v auf ValleyStore.Decode(ValleyStore.Encode(v))
        var at=v.Player.Next;double fraction=v.Player.Alpha,m=v.Player.Metres;  // ↳ Initialisiert at mit v.Player.Next
        r=Preview(v);  // ↳ Setzt r auf Preview(v)
        Check(at!=null&&v.InHand==6&&!r.Swap(0,1)&&r.Swap(1,2)&&r.Omit(3)&&r.Options[0].Quantity==8,"Rückweg");  // ↳ Prüft „Rückweg“
        Do(r.Apply(v));Check(v.Player.Next==at&&v.Player.Alpha==fraction,"Fußschritt");  // ↳ Ruft Do mit r.Apply(v) auf
        Drain(v);  // ↳ Ruft Drain mit v auf
        Check(v.Stock==8&&v.InHand==0&&Math.Abs(v.Player.Metres-m-r.Metres)<1e-5,"gebundener Weg");  // ↳ Prüft „gebundener Weg“
        v=Collect(4);v.F.Minutes=1439.97;  // ↳ Setzt v auf Collect(4)
        r=Preview(v);  // ↳ Setzt r auf Preview(v)
        Check(r.CrossesNight&&!r.CanSuggest&&r.Omit(1),"Tageswechsel");  // ↳ Prüft „Tageswechsel“
        v.Advance(.1);  // ↳ Rückt die Simulation um .1 vor
        Check(!r.Apply(v).Ok,"alte Prognose");  // ↳ Prüft „alte Prognose“
        v=ValleyStore.Decode(ValleyStore.Encode(v));Drain(v);  // ↳ Setzt v auf ValleyStore.Decode(ValleyStore.Encode(v))
        Check(v.Stock==4&&v.InHand==0,"Teilladung über Mitternacht");  // ↳ Prüft „Teilladung über Mitternacht“
        Console.WriteLine("OK Rückweg · Teilladung, letzter Auftrag entfernt, Verkaufsfreigabe, Neustart auf dem Rückweg, Mitternacht");  // ↳ Gibt "OK Rückweg · Teilladung,… aus
    }  // ↳ Ende von CheckReturns

    static void StorageLimit(byte[] start){  // ↳ Definiert die Aktion StorageLimit
        var v=ValleyStore.Decode(start);  // ↳ Initialisiert v mit ValleyStore.Decode(start)
        for(int i=v.Capacity-4;i>0;i--){  // ↳ Wiederholt den Schritt, solange i>0
            (v.F.Free(true)>0?v.F.Bag:v.F.House)["apple"][1]++;  // ↳ Erhöht (v.F.Free(true)>0?v.F.Bag:v.F.House)… um eins
            v.S.Lots.Add(new(v.F.Next++,"apple",1,1,v.F.Day,v.F.Day+Valley.ShelfLife("apple")-1));  // ↳ Ergänzt new(v.F.Next++,"apple",1,1,v.F… in v.S.Lots
        }  // ↳ Ende von Zählschleife
        Do(v.GroupOrder(v.S.Zones.Single().Id,"harvest"));  // ↳ Ruft Do auf
        var save=ValleyStore.Encode(v);  // ↳ Initialisiert save mit ValleyStore.Encode(v)
        var r=Preview(v);  // ↳ Initialisiert r mit Preview(v)
        Check(!r.CanSuggest&&r.Options.Select(x=>x.Quantity).SequenceEqual([4,16,4]),"zusätzlicher Stauraum nur beim großen Korb");  // ↳ Prüft „zusätzlicher Stauraum nur beim großen Korb“
        Check(r.Options[0].Standing==14&&r.TrimToStorage()&&r.Stops.Count==4&&!r.CanTrim,"Platzvorschlag");  // ↳ Prüft „Platzvorschlag“
        Check(save.SequenceEqual(ValleyStore.Encode(v)),"Änderung vor Bestätigung");  // ↳ Prüft „Änderung vor Bestätigung“
        Do(r.Apply(v));Drain(v);  // ↳ Ruft Do mit r.Apply(v) auf
        var direct=ValleyStore.Decode(save);Drain(direct);  // ↳ Initialisiert direct mit ValleyStore.Decode(save)
        Check(v.Stock==v.Capacity&&v.S.Lots.SequenceEqual(direct.S.Lots)&&v.Player.Metres==direct.Player.Metres&&  // ↳ Prüft „unnötige Anfahrt oder verlorener Ertrag“
            v.F.Tiles.Count(t=>t.Ready)==14,"unnötige Anfahrt oder verlorener Ertrag");  // ↳ Verknüpft die Teilausdrücke mit ==
        Do(v.GroupOrder(v.S.Zones.Single().Id,"harvest"));r=Preview(v);  // ↳ Ruft Do auf
        Check(r.Metres==0&&r.TrimToStorage()&&r.Stops.Count==0,"volles Lager");  // ↳ Prüft „volles Lager“
        Do(r.Apply(v));Check(!v.Busy,"Entwurf übernommen");  // ↳ Ruft Do mit r.Apply(v) auf
        v=ValleyStore.Decode(save);r=Preview(v);  // ↳ Setzt v auf ValleyStore.Decode(save)
        Check(r.TrimToStorage(),"Platz");  // ↳ Prüft „Platz“
        Do(v.Upgrade());Check(!r.Apply(v).Ok,"Kapazitätsänderung");  // ↳ Ruft Do mit v.Upgrade() auf
        Drain(v);Check(v.Stock==v.Capacity&&v.F.Tiles.Count(t=>t.Ready)==2,"großer Korb");  // ↳ Ruft Drain mit v auf
        Console.WriteLine("OK Lagerprüfung · 4 freie Plätze, 18 Beete, kein Leerlauf, kein Verlust, großer Korb und Karre getrennt");  // ↳ Gibt "OK Lagerprüfung · 4 freie… aus
    }  // ↳ Ende von StorageLimit
    static void Mixed(){  // ↳ Definiert die Aktion Mixed
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        v.F.Money=200;  // ↳ Setzt v.F.Money auf 200
        Cell[] beds=[new(7,4),new(-8,0),new(6,0),new(-8,4),new(4,4),new(-6,0),new(4,0),new(-6,4)];  // ↳ Initialisiert beds mit [new(7,4),new(-8,0),new(6,0),new(-8,4),new…
        foreach(var c in beds)Do(v.Order("hoe",c));  // ↳ Verarbeitet jedes c aus beds
        Drain(v);  // ↳ Ruft Drain mit v auf
        Do(v.Buy("radish",6));Do(v.Buy("carrot",4));  // ↳ Ruft Do mit v.Buy("radish",6) auf
        for(int i=0;i<beds.Length;i++)Do(v.Order("sow",beds[i],i%2==0?"carrot":"radish",i==5?1:0));  // ↳ Wiederholt den Schritt, solange i<beds.Length
        Drain(v);  // ↳ Ruft Drain mit v auf
        Do(v.Group(v.F.Tiles.Select(t=>t.Id)));int id=v.S.Zones.Single().Id;  // ↳ Ruft Do auf
        for(int i=0;i<12&&v.F.Tiles.Any(t=>!t.Ready);i++){  // ↳ Wiederholt den Schritt, solange i<12&&v.F.Tiles.Any(t=>!t.Ready)
            if(v.F.Tiles.Any(t=>t.Weed)){Do(v.GroupOrder(id,"weed"));Drain(v);}  // ↳ Führt den Zweig aus, wenn v.F.Tiles.Any(t=>t.Weed)
            if(v.F.Tiles.Any(t=>!v.Game.Wet(t)&&v.S.Water.Need(t)>0)){Do(v.GroupOrder(id,"water"));Drain(v);}  // ↳ Führt den Zweig aus, wenn v.F.Tiles.Any(t=>!v.Game.Wet(t)&&v.S…
            Do(v.Finish());  // ↳ Ruft Do mit v.Finish() auf
        }  // ↳ Ende von Zählschleife
        foreach(var c in beds)Do(v.Order("harvest",c));  // ↳ Verarbeitet jedes c aus beds
        var r=Preview(v);double first=r.Metres;  // ↳ Initialisiert r mit Preview(v)
        Check(r.Stops.Select(s=>s.Goods).Distinct().Count()==2&&r.Stops[5].Picked==2&&  // ↳ Prüft „ungeteilte doppelte Ernte“
            r.Stops[4].Unloaded==5&&r.Options[0].Quantity==9,"ungeteilte doppelte Ernte");  // ↳ Verknüpft die Teilausdrücke mit ==
        Check(r.Suggest()&&r.Minutes<r.InitialMinutes,"Mischkultur umsortieren");  // ↳ Prüft „Mischkultur umsortieren“
        Do(r.Apply(v));int n=r.Options[0].Quantity;  // ↳ Ruft Do mit r.Apply(v) auf
        double m=v.Player.Metres;Drain(v);  // ↳ Initialisiert m mit v.Player.Metres
        Check(v.Stock==n&&n==9&&v.S.Lots.Count==8&&Math.Abs(v.Player.Metres-m-r.Metres)<1e-5&&v.InHand==0,"tatsächliche Wege");  // ↳ Prüft „tatsächliche Wege“
        Console.WriteLine(FormattableString.Invariant($"OK Mischkultur · 8 Beete, 9 Stück in 8 Chargen · {first:F2} → {r.Metres:F2} m · {r.Options[0].Trips} Lieferungen"));  // ↳ Gibt FormattableString.Invariant($"OK… aus
    }  // ↳ Ende von Mixed

    public static void Run(){  // ↳ Definiert die Aktion Run
        Mixed();  // ↳ Ruft Mixed auf
        foreach(bool corner in new[]{false,true}){  // ↳ Verarbeitet jedes corner aus new[]{false,true}
            string label=corner?"L-Umriss mit Kurvenweg":"Rechteck auf Wiese";  // ↳ Initialisiert label mit je nach corner entweder "L-Umriss mit… oder "Rechteck auf…
            var start=Prepare(corner);  // ↳ Initialisiert start mit Prepare(corner)
            if(!corner){CheckReturns(start);StorageLimit(start);}  // ↳ Führt den Zweig aus, wenn !corner
            var small=Measure(start,6,label);  // ↳ Initialisiert small mit Measure(start,6,label)
            var large=Measure(start,14,label);  // ↳ Initialisiert large mit Measure(start,14,label)
            var wheel=Measure(start,24,label);  // ↳ Initialisiert wheel mit Measure(start,24,label)
            Check(small.Lots.SequenceEqual(large.Lots)&&small.Lots.SequenceEqual(wheel.Lots),"abweichende Chargen");  // ↳ Prüft „abweichende Chargen“
            Check(small.Metres>large.Metres&&large.Metres>wheel.Metres,"keine Wegersparnis");  // ↳ Prüft „keine Wegersparnis“
        }  // ↳ Ende von Schleife über new[]{false,true}
    }  // ↳ Ende von Run
}  // ↳ Ende von RouteTrials
