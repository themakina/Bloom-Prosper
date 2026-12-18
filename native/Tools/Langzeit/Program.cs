using Bloom;
using Tal;
using System.Diagnostics;
using System.Text.Json;

// Probe a small working holding without editing stock, budgets or dates.
// One bed only. Each change of day uses the same settlement as the client.
int years=args.Length==0?50:int.Parse(args[0]);
if(years is <1 or >100)throw new ArgumentOutOfRangeException(nameof(years));
bool waterTrial=args.Length==2&&args[1]=="--wasser";
if(args.Length>1&&!waterTrial)throw new ArgumentException("Jahre [--wasser]");
foreach(int target in waterTrial?new[]{0,70,100}:new[]{100})
foreach(var (seed,density,feed) in new[]{(263u,-1,false),(263u,0,false),(263u,1,true),(9331u,0,false),(263u,1,false)}){
    var watch=Stopwatch.StartNew();
    var v=Valley.Create(seed);
    var at=new Cell(0,0);
    // Alpha-3 SmallholderLab.Run: liquidity floor, long-term samples, final digest.
    // Use real Tal ownership, exact euros, four seasons and the current save contract.
    var checkpoints=new List<object>();
    decimal low=v.F.Money;
    int rounds=0;
    double walking=0;
    int weeds=0,compost=0,losses=0,forecast=0,weather=0;
    int days=years*4*v.F.Options.Length, harvest=0,sold=0,trips=0,loads=0;
    decimal initial=v.Buyers.Sum(b=>b.Wallet),funds=0,expense=0,income=0;
    var snapshots=new List<int>();
    void Require(bool good,string message){
        if(!good)throw new InvalidOperationException($"{seed} · Dichte {density} · Tag {v.F.Day} · {message}");
    }
    void Work(Result r){
        Require(r.Ok,r.Message);
        var day=v.F.Day;
        for(int i=0;i<2000&&v.Busy;i++)v.Advance(.1);
        low=Math.Min(low,v.F.Money);
        Require(!v.Busy&&v.F.Day==day,"Ungeplanter Tageswechsel oder blockiert");
    }
    Work(v.Order("hoe",at));
    for(int i=0;i<days;i++){
        var bed=v.F.Tiles.Single();
        if(bed.Ready){
            // Since the weather chains (BP-103) drought, rot, frost and hail may cost units after sowing.
            // The harvest is the sowing forecast less the stronger of these losses and matches the
            // projection the game shows for the ripe bed.
            int toll=Math.Max(Math.Max(v.DryToll(bed).Missing,v.WetToll(bed).Missing),Math.Max(v.FrostToll(bed).Missing,v.HailToll(bed).Missing));
            int projected=v.Game.HarvestUnits(bed);
            Work(v.Order("harvest",at));
            var lot=v.S.Lots.Single();
            Require(lot.N==projected&&lot.N==Math.Max(1,forecast-toll),"Abweichung von der Ertragsprognose");
            weather+=forecast-lot.N;
            if(density>0&&lot.N<2)losses++;
            harvest+=lot.N;
            var t=v.Offer(v.Market.Id,lot.K,lot.Q,lot.N)??throw new InvalidOperationException("Kein Käufer");
            Require(t.Units==lot.N,"Teilangebot");
            Work(v.Ship(t));
            income+=t.Price;sold+=t.Units;trips++;
        }
        if(bed.Crop==""){
            string crop=trips%2==0?"radish":"carrot";
            int need=Planting.For(Valley.Content.Goods[crop],density).Portions-v.F.Seeds[crop];
            if(need>0){
                expense+=v.Game.PurchasePrice(crop,need);
                Work(v.Buy(crop,need));
            }
            Work(v.Order("sow",at,crop,density));
        }
        if(feed&&!bed.Feed&&v.Game.HarvestUnits(bed)<Planting.For(bed).Yield){
            if(v.F.Items["compost"]==0){
                expense+=v.Game.Cost("compost");
                Work(v.Buy("compost"));
            }
            Work(v.Order("feed",at));compost++;
        }
        // Dense carrots need 3 x 14 potassium. One application provides 40, so an exhausted
        // bed may still miss the bonus. Compare the actual N/P/K budget with the sale.
        if(bed.Age==0){
            var p=Planting.For(bed);
            int daysToHarvest=Valley.Content.Goods[bed.Crop].Days;
            forecast=p.Yield;
            if(density>0&&(bed.Soil.N<p.N*daysToHarvest||bed.Soil.P<p.P*daysToHarvest||bed.Soil.K<p.K*daysToHarvest))forecast--;
            Require(forecast==v.Game.HarvestUnits(bed),"Prognose nach Aussaat");
        }
        if(bed.Weed){Work(v.Order("weed",at));weeds++;}
        if(v.S.Water.Need(bed)>0){
            double origin=v.Player.Metres;
            decimal before=v.S.Water.Total;
            decimal reserve=v.S.Water.Can+v.S.Water.Well;
            Work(waterTrial?v.Area("water",at,at,"",0,target):v.Order("water",at));
            rounds++;
            walking+=v.Player.Metres-origin;
            Require(v.Game.Wet(bed)&&v.S.Water.Total-before==reserve-v.S.Water.Can-v.S.Water.Well,"Gießbilanz");
        }
        Require(v.Finish().Ok,"Tagesabschluss");
        funds+=v.Buyers.Sum(a=>a.LastPay!.External);
        Require(v.Buyers.All(a=>a.Wallet is >=0 and <=200&&a.LastPay!.Local==0)&&
            initial+funds==v.Buyers.Sum(b=>b.Wallet)+income,"Haushaltsbilanz");
        Require(v.F.Money==32+income-expense&&v.F.Money>=0&&v.F.Stats["revenue"]==income,"Kasse");
        Require(harvest==sold&&v.F.Stats["sold"]==sold&&v.Stock==0&&v.S.Lots.Count==0,"Warenbilanz");
        Require(v.S.Land.Count(p=>p.Owner==0)==1&&v.S.Sites.Where(s=>s.Owner==0)
            .All(s=>s.Kind is "wood" or "hut" or "well" or "bed")&&low>=0,"Automatischer Erwerb oder Kredit");
        v.S.Water.Validate();
        if((i+1)%(4*v.F.Options.Length)==0){
            var bytes=ValleyStore.Encode(v);
            snapshots.Add(bytes.Length);
            v=ValleyStore.Decode(bytes);loads++;
            if(loads==1||loads%10==0||loads==years)
                checkpoints.Add(new {year=loads,low,cash=v.F.Money,sold,water=v.S.Water.Total,bytes=bytes.Length});
            Require(v.F.Money==32+income-expense&&v.F.Day==i+2,"Wiederaufnahme");
        }
    }
    Require(v.F.Year==years+1&&loads==years&&trips>years*10,"Kein laufender Betrieb");
    Require(feed==(compost>0)&&sold+losses==trips*(density>0?2:1)&&(!feed||sold>trips*1.5),"Pflegevergleich");
    if(waterTrial){
        Console.WriteLine(JsonSerializer.Serialize(new{seed,density,feed,years,target,rounds,walking,water=v.S.Water.Total,sold,cash=v.F.Money,loads}));
        continue;
    }
    // sha256 covers the save file with its Brotli stream, state only the uncompressed state.
    // Across .NET versions only state is comparable (see docs/Weitental2/MODERNISIERUNG.md).
    var sha256=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(ValleyStore.Encode(v)));
    var state=ValleyStore.StateDigest(v);
    Console.WriteLine(JsonSerializer.Serialize(new{low,sha256,state,checkpoints,seed,density,feed,compost,weeds,losses,weather,years,days,sold,trips,expense,income,
        cash=v.F.Money,external=funds,water=v.S.Water.Total,loads,saveMin=snapshots.Min(),
        saveMax=snapshots.Max(),saveLast=snapshots[^1],elapsedMs=watch.ElapsedMilliseconds}));
}
