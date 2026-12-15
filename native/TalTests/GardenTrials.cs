using Bloom;
using Tal;

static class GardenTrials
{
    static void Check(bool value,string label){if(!value)throw new Exception("Gartenvergleich · "+label);}
    static void Ok(Result r)=>Check(r.Ok,r.Message);
    static void Work(Valley v,Result r){
        Ok(r);
        for(int i=0;i<2000&&v.Busy;i++)v.Advance(.05);
        Check(!v.Busy,"Auftrag nicht abgeschlossen");
    }
    static void Compare(string crop,int density){
        var v=Valley.Create(263);
        var at=new Cell(0,0);
        Work(v,v.Order("hoe",at));
        int units=0,shortfalls=0;decimal cost=0,received=0;
        var pattern=Planting.For(Valley.Content.Goods[crop],density);
        for(int round=0;round<6;round++){
            int missing=pattern.Portions-v.F.Seeds[crop];
            if(missing>0)Ok(v.Buy(crop,missing));
            cost+=v.Game.Cost(crop)*pattern.Portions;
            Work(v,v.Order("sow",at,crop,density));
            var bed=v.F.Tiles.Single();
            for(int i=0;i<12&&!bed.Ready;i++){
                if(bed.Weed)Work(v,v.Order("weed",at));
                if(v.S.Water.Need(bed)>0)Work(v,v.Order("water",at));
                Ok(v.Finish());
            }
            if(density>0&&bed.Soil.Deficit)shortfalls++;
            int previous=units;
            Work(v,v.Order("harvest",at));
            var lot=v.S.Lots.Single();
            var trade=v.Offer(v.Market.Id,crop,lot.Q,lot.N)!;
            Work(v,v.Ship(trade));units+=trade.Units;received+=trade.Price;
            Check(units>previous&&units==(round+1)*pattern.Yield-shortfalls,"Wurzelkonkurrenz");
            Check(v.Stock==0&&v.F.Stats["sold"]==units&&v.F.Stats["revenue"]==received,"Buchungen");
            v=ValleyStore.Decode(ValleyStore.Encode(v));
        }
        Check(units==6*pattern.Yield-shortfalls&&v.F.Money==32+received-cost+v.Game.Cost(crop)*(crop=="radish"?4:2),"Bilanz");
        Console.WriteLine(FormattableString.Invariant($"Gartenvergleich · {crop} · Dichte {density} · {v.F.Day-1} Tage · {units} Stück · {v.S.Water.Total} l · {v.F.Played*Valley.ClockRate:0.0} min · {received} € − {cost} € = {received-cost} €"));
    }
    static void Competition(){
        foreach(bool nourish in new[]{false,true}){
            var v=Valley.Create(263);var at=new Cell(0,0);
            Work(v,v.Order("hoe",at));Work(v,v.Order("sow",at,"radish",1));
            var b=v.F.Tiles.Single();
            var g=Valley.Content.Goods[b.Crop];
            double close=v.Game.WeedChance(b);
            b.Density=0;double normal=v.Game.WeedChance(b);
            b.Density=-1;Check(close<normal&&normal==.115&&normal<v.Game.WeedChance(b),"Freier Boden");
            b.Density=1;
            var need=Planting.For(b);
            foreach(string mineral in new[]{"N","P","K"}){
                b.Soil.N=need.N*g.Days-(mineral=="N"?1:0);
                b.Soil.P=need.P*g.Days-(mineral=="P"?1:0);
                b.Soil.K=need.K*g.Days-(mineral=="K"?1:0);
                Check(v.Game.HarvestUnits(b)==1,"Mangelprognose "+mineral);
            }
            v.F.Options.Nutrients=false;Check(v.Game.HarvestUnits(b)==2,"Optionaler Boden");v.F.Options.Nutrients=true;
            if(nourish){
                Ok(v.Buy("compost"));
                int before=v.F.Items["compost"];
                Work(v,v.Order("feed",at));
                Check(v.F.Items["compost"]==before-1&&v.Game.HarvestUnits(b)==2,"Kompost und Prognose");
            }
            for(int i=0;i<g.Days;i++){
                if(v.S.Water.Need(b)>0)Work(v,v.Order("water",at));
                Ok(v.Finish());
            }
            v=ValleyStore.Decode(ValleyStore.Encode(v));b=v.F.Tiles.Single();
            int n=nourish?2:1;
            Check(b.Ready&&b.Soil.Deficit!=nourish&&v.Game.HarvestUnits(b)==n,"Reife nach Laden");
            Work(v,v.Order("harvest",at));
            Check(v.Stock==n&&v.S.Lots.Single().N==n&&v.F.Log.Harvest["radish"]==n,"Charge und Bilanz");
        }
        Console.WriteLine("OK Konkurrenz · N, P, K, Kompost, Bodenregel, Unkrautdruck und tatsächliche Erntemenge");
    }
    public static void Run(){
        Competition();
        foreach(var crop in new[]{"radish","carrot"})
            foreach(int d in new[]{-1,0,1})Compare(crop,d);
        Console.WriteLine("OK Gartenvergleich · 6 Anbaufolgen je Variante, reguläre Kasse, Saat zum Wiederbeschaffungswert");
        var v=Valley.Create(263);
        int days=4*v.F.Options.Length*100;
        for(int i=1;i<=days;i++){
            Ok(v.Finish());
            if(i%365==0)v=ValleyStore.Decode(ValleyStore.Encode(v));
        }
        v=ValleyStore.Decode(ValleyStore.Encode(v));
        Check(v.F.Year==101&&v.F.Money==32&&v.Stock==0&&v.F.World.Draws==0&&v.F.World.Open==null&&
              v.F.Reports.Count==112&&v.F.Market.Values.All(q=>q.History.Count==28),"Jahrhundert ohne Waren");
        Console.WriteLine($"OK Ruhender Hof · {days} Tage · 100 Spieljahre ohne Handel, unverändert 32 €, keine Scheinnachfrage, begrenzte Historie");
    }
}
