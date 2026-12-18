using Bloom;  // ↳ Importiert Bloom
using Tal;  // ↳ Importiert Tal

static class GardenTrials  // ↳ Definiert die Klasse GardenTrials
{  // ↳ Beginn von GardenTrials
    static void Check(bool value,string label){if(!value)throw new Exception("Gartenvergleich · "+label);}  // ↳ Definiert die Aktion Check
    static void Ok(Result r)=>Check(r.Ok,r.Message);  // ↳ Ok liefert Check(r.Ok,r.Message)
    static void Work(Valley v,Result r){  // ↳ Definiert die Aktion Work
        Ok(r);  // ↳ Ruft Ok mit r auf
        for(int i=0;i<2000&&v.Busy;i++)v.Advance(.05);  // ↳ Wiederholt den Schritt, solange i<2000&&v.Busy
        Check(!v.Busy,"Auftrag nicht abgeschlossen");  // ↳ Prüft „Auftrag nicht abgeschlossen“
    }  // ↳ Ende von Work
    static void Compare(string crop,int density){  // ↳ Definiert die Aktion Compare
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        var at=new Cell(0,0);  // ↳ Initialisiert at mit ein neues Objekt vom Typ Cell
        Work(v,v.Order("hoe",at));  // ↳ Ruft Work auf
        int units=0,shortfalls=0;decimal cost=0,received=0;  // ↳ Legt units, shortfalls vom Typ int an
        var pattern=Planting.For(Valley.Content.Goods[crop],density);  // ↳ Initialisiert pattern mit Planting.For(Valley.Content.Goods[crop]…
        for(int round=0;round<6;round++){  // ↳ Wiederholt den Schritt, solange round<6
            int missing=pattern.Portions-v.F.Seeds[crop];  // ↳ Initialisiert missing mit pattern.Portions-v.F.Seeds[crop]
            if(missing>0)Ok(v.Buy(crop,missing));  // ↳ Ruft Ok mit v.Buy(crop,missing) auf, falls missing>0
            cost+=v.Game.Cost(crop)*pattern.Portions;  // ↳ Ergänzt cost um v.Game.Cost(crop)*pattern…
            Work(v,v.Order("sow",at,crop,density));  // ↳ Ruft Work auf
            var bed=v.F.Tiles.Single();  // ↳ Initialisiert bed mit den eindeutigen Treffer aus v.F.Tiles
            for(int i=0;i<12&&!bed.Ready;i++){  // ↳ Wiederholt den Schritt, solange i<12&&!bed.Ready
                if(bed.Weed)Work(v,v.Order("weed",at));  // ↳ Ruft Work auf, falls bed.Weed
                if(v.S.Water.Need(bed)>0)Work(v,v.Order("water",at));  // ↳ Ruft Work auf, falls v.S.Water.Need(bed)>0
                Ok(v.Finish());  // ↳ Ruft Ok mit v.Finish() auf
            }  // ↳ Ende von Zählschleife
            if(density>0&&bed.Soil.Deficit)shortfalls++;  // ↳ Erhöht shortfalls um eins, falls density>0&&bed.Soil.Deficit
            int previous=units;  // ↳ Initialisiert previous mit units
            Work(v,v.Order("harvest",at));  // ↳ Ruft Work auf
            var lot=v.S.Lots.Single();  // ↳ Initialisiert lot mit den eindeutigen Treffer aus v.S.Lots
            var trade=v.Offer(v.Market.Id,crop,lot.Q,lot.N)!;  // ↳ Initialisiert trade mit v.Offer(v.Market.Id,crop,lot.Q,lot.N)!
            Work(v,v.Ship(trade));units+=trade.Units;received+=trade.Price;  // ↳ Ruft Work auf
            Check(units>previous&&units==(round+1)*pattern.Yield-shortfalls,"Wurzelkonkurrenz");  // ↳ Prüft „Wurzelkonkurrenz“
            Check(v.Stock==0&&v.F.Stats["sold"]==units&&v.F.Stats["revenue"]==received,"Buchungen");  // ↳ Prüft „Buchungen“
            v=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Setzt v auf ValleyStore.Decode(ValleyStore.Encode(v))
        }  // ↳ Ende von Zählschleife
        Check(units==6*pattern.Yield-shortfalls&&v.F.Money==32+received-cost+v.Game.Cost(crop)*(crop=="radish"?4:2),"Bilanz");  // ↳ Prüft „Bilanz“
        Console.WriteLine(FormattableString.Invariant($"Gartenvergleich · {crop} · Dichte {density} · {v.F.Day-1} Tage · {units} Stück · {v.S.Water.Total} l · {v.F.Played*Valley.ClockRate:0.0} min · {received} € − {cost} € = {received-cost} €"));  // ↳ Gibt FormattableString.Invariant… aus
    }  // ↳ Ende von Compare
    static void Competition(){  // ↳ Definiert die Aktion Competition
        foreach(bool nourish in new[]{false,true}){  // ↳ Verarbeitet jedes nourish aus new[]{false,true}
            var v=Valley.Create(263);var at=new Cell(0,0);  // ↳ Initialisiert v mit Valley.Create(263)
            Work(v,v.Order("hoe",at));Work(v,v.Order("sow",at,"radish",1));  // ↳ Ruft Work auf
            var b=v.F.Tiles.Single();  // ↳ Initialisiert b mit den eindeutigen Treffer aus v.F.Tiles
            var g=Valley.Content.Goods[b.Crop];  // ↳ Initialisiert g mit Valley.Content.Goods[b.Crop]
            double close=v.Game.WeedChance(b);  // ↳ Initialisiert close mit v.Game.WeedChance(b)
            b.Density=0;double normal=v.Game.WeedChance(b);  // ↳ Setzt b.Density auf 0
            b.Density=-1;Check(close<normal&&normal==.115&&normal<v.Game.WeedChance(b),"Freier Boden");  // ↳ Setzt b.Density auf -1
            b.Density=1;  // ↳ Setzt b.Density auf 1
            var need=Planting.For(b);  // ↳ Initialisiert need mit Planting.For(b)
            foreach(string mineral in new[]{"N","P","K"}){  // ↳ Verarbeitet jedes mineral aus new[]{"N","P","K"}
                b.Soil.N=need.N*g.Days-(mineral=="N"?1:0);  // ↳ Setzt b.Soil.N auf need.N*g.Days-(mineral=="N"?1:0)
                b.Soil.P=need.P*g.Days-(mineral=="P"?1:0);  // ↳ Setzt b.Soil.P auf need.P*g.Days-(mineral=="P"?1:0)
                b.Soil.K=need.K*g.Days-(mineral=="K"?1:0);  // ↳ Setzt b.Soil.K auf need.K*g.Days-(mineral=="K"?1:0)
                Check(v.Game.HarvestUnits(b)==1,"Mangelprognose "+mineral);  // ↳ Prüft v.Game.HarvestUnits(b)==1
            }  // ↳ Ende von Schleife über new[]{"N","P","K"}
            v.F.Options.Nutrients=false;Check(v.Game.HarvestUnits(b)==2,"Optionaler Boden");v.F.Options.Nutrients=true;  // ↳ Setzt v.F.Options.Nutrients auf false
            if(nourish){  // ↳ Führt den Zweig aus, wenn nourish
                Ok(v.Buy("compost"));  // ↳ Ruft Ok mit v.Buy("compost") auf
                int before=v.F.Items["compost"];  // ↳ Initialisiert before mit v.F.Items["compost"]
                Work(v,v.Order("feed",at));  // ↳ Ruft Work auf
                Check(v.F.Items["compost"]==before-1&&v.Game.HarvestUnits(b)==2,"Kompost und Prognose");  // ↳ Prüft „Kompost und Prognose“
            }  // ↳ Ende von Bedingung nourish
            for(int i=0;i<g.Days;i++){  // ↳ Wiederholt den Schritt, solange i<g.Days
                if(v.S.Water.Need(b)>0)Work(v,v.Order("water",at));  // ↳ Ruft Work auf, falls v.S.Water.Need(b)>0
                Ok(v.Finish());  // ↳ Ruft Ok mit v.Finish() auf
            }  // ↳ Ende von Zählschleife
            v=ValleyStore.Decode(ValleyStore.Encode(v));b=v.F.Tiles.Single();  // ↳ Setzt v auf ValleyStore.Decode(ValleyStore.Encode(v))
            int n=nourish?2:1;  // ↳ Initialisiert n mit je nach nourish entweder 2 oder 1
            Check(b.Ready&&b.Soil.Deficit!=nourish&&v.Game.HarvestUnits(b)==n,"Reife nach Laden");  // ↳ Prüft „Reife nach Laden“
            Work(v,v.Order("harvest",at));  // ↳ Ruft Work auf
            Check(v.Stock==n&&v.S.Lots.Single().N==n&&v.F.Log.Harvest["radish"]==n,"Charge und Bilanz");  // ↳ Prüft „Charge und Bilanz“
        }  // ↳ Ende von Schleife über new[]{false,true}
        Console.WriteLine("OK Konkurrenz · N, P, K, Kompost, Bodenregel, Unkrautdruck und tatsächliche Erntemenge");  // ↳ Gibt "OK Konkurrenz · N, P, K,… aus
    }  // ↳ Ende von Competition
    public static void Run(){  // ↳ Definiert die Aktion Run
        Competition();  // ↳ Ruft Competition auf
        foreach(var crop in new[]{"radish","carrot"})  // ↳ Verarbeitet jedes crop aus new[]{"radish","carrot"}
            foreach(int d in new[]{-1,0,1})Compare(crop,d);  // ↳ Verarbeitet jedes d aus new[]{-1,0,1}
        Console.WriteLine("OK Gartenvergleich · 6 Anbaufolgen je Variante, reguläre Kasse, Saat zum Wiederbeschaffungswert");  // ↳ Gibt "OK Gartenvergleich · 6… aus
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        int days=4*v.F.Options.Length*100;  // ↳ Initialisiert days mit 4*v.F.Options.Length*100
        for(int i=1;i<=days;i++){  // ↳ Wiederholt den Schritt, solange i<=days
            Ok(v.Finish());  // ↳ Ruft Ok mit v.Finish() auf
            if(i%365==0)v=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Setzt v auf ValleyStore.Decode(ValleyStore.Encode(v)), falls i%365==0
        }  // ↳ Ende von Zählschleife
        v=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Setzt v auf ValleyStore.Decode(ValleyStore.Encode(v))
        Check(v.F.Year==101&&v.F.Money==32&&v.Stock==0&&v.F.World.Draws==0&&v.F.World.Open==null&&  // ↳ Prüft „Jahrhundert ohne Waren“
              v.F.Reports.Count==112&&v.F.Market.Values.All(q=>q.History.Count==28),"Jahrhundert ohne Waren");  // ↳ Verknüpft die Teilausdrücke mit ==
        Console.WriteLine($"OK Ruhender Hof · {days} Tage · 100 Spieljahre ohne Handel, unverändert 32 €, keine Scheinnachfrage, begrenzte Historie");  // ↳ Gibt $"OK Ruhender Hof · {days} Tage… aus
    }  // ↳ Ende von Run
}  // ↳ Ende von GardenTrials
