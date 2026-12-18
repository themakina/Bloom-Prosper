using Bloom;  // ↳ Importiert Bloom
using Tal;  // ↳ Importiert Tal
using System.Diagnostics;  // ↳ Importiert System.Diagnostics
using System.Text.Json;  // ↳ Importiert System.Text.Json

// Probe a small working holding without editing stock, budgets or dates.
// One bed only. Each change of day uses the same settlement as the client.
int years=args.Length==0?50:int.Parse(args[0]);  // ↳ Initialisiert years mit je nach args.Length==0 entweder 50 oder int.Parse(args[0]…
if(years is <1 or >100)throw new ArgumentOutOfRangeException(nameof(years));  // ↳ Lehnt die Eingabe mit ArgumentOutOfRangeException ab, falls years is <1 or >100
bool waterTrial=args.Length==2&&args[1]=="--wasser";  // ↳ Initialisiert waterTrial mit args.Length==2&&args[1]=="--wasser"
if(args.Length>1&&!waterTrial)throw new ArgumentException("Jahre [--wasser]");  // ↳ Lehnt die Eingabe mit ArgumentException ab, falls args.Length>1&&!waterTrial
foreach(int target in waterTrial?new[]{0,70,100}:new[]{100})  // ↳ Verarbeitet jedes target aus waterTrial?new[]{0,70,100}:new[]{100}
foreach(var (seed,density,feed) in new[]{(263u,-1,false),(263u,0,false),(263u,1,true),(9331u,0,false),(263u,1,false)}){  // ↳ Setzt den Ausdruck fort
    var watch=Stopwatch.StartNew();  // ↳ Initialisiert watch mit Stopwatch.StartNew()
    var v=Valley.Create(seed);  // ↳ Initialisiert v mit Valley.Create(seed)
    var at=new Cell(0,0);  // ↳ Initialisiert at mit ein neues Objekt vom Typ Cell
    // Alpha-3 SmallholderLab.Run: liquidity floor, long-term samples, final digest.
    // Use real Tal ownership, exact euros, four seasons and the current save contract.
    var checkpoints=new List<object>();  // ↳ Initialisiert checkpoints mit ein neues Objekt vom Typ List<object>
    decimal low=v.F.Money;  // ↳ Initialisiert low mit v.F.Money
    int rounds=0;  // ↳ Initialisiert rounds mit 0
    double walking=0;  // ↳ Initialisiert walking mit 0
    int weeds=0,compost=0,losses=0,forecast=0,weather=0;  // ↳ Legt weeds, compost, losses, forecast, weather vom Typ int an
    int days=years*4*v.F.Options.Length, harvest=0,sold=0,trips=0,loads=0;  // ↳ Legt days, harvest, sold, trips, loads vom Typ int an
    decimal initial=v.Buyers.Sum(b=>b.Wallet),funds=0,expense=0,income=0;  // ↳ Legt initial, funds, expense, income vom Typ decimal an
    var snapshots=new List<int>();  // ↳ Initialisiert snapshots mit ein neues Objekt vom Typ List<int>
    void Require(bool good,string message){  // ↳ Definiert die lokale Funktion Require
        if(!good)throw new InvalidOperationException($"{seed} · Dichte {density} · Tag {v.F.Day} · {message}");  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls !good
    }  // ↳ Ende von Require
    void Work(Result r){  // ↳ Definiert die lokale Funktion Work
        Require(r.Ok,r.Message);  // ↳ Prüft r.Ok
        var day=v.F.Day;  // ↳ Initialisiert day mit v.F.Day
        for(int i=0;i<2000&&v.Busy;i++)v.Advance(.1);  // ↳ Wiederholt den Schritt, solange i<2000&&v.Busy
        low=Math.Min(low,v.F.Money);  // ↳ Setzt low auf den kleineren Wert aus (low,v.F.Money)
        Require(!v.Busy&&v.F.Day==day,"Ungeplanter Tageswechsel oder blockiert");  // ↳ Prüft „Ungeplanter Tageswechsel oder blockiert“
    }  // ↳ Ende von Work
    Work(v.Order("hoe",at));  // ↳ Ruft Work mit v.Order("hoe",at) auf
    for(int i=0;i<days;i++){  // ↳ Wiederholt den Schritt, solange i<days
        var bed=v.F.Tiles.Single();  // ↳ Initialisiert bed mit den eindeutigen Treffer aus v.F.Tiles
        if(bed.Ready){  // ↳ Führt den Zweig aus, wenn bed.Ready
            // Since the weather chains (BP-103) drought, rot, frost and hail may cost units after sowing.
            // The harvest is the sowing forecast less the stronger of these losses and matches the
            // projection the game shows for the ripe bed.
            int toll=Math.Max(Math.Max(v.DryToll(bed).Missing,v.WetToll(bed).Missing),Math.Max(v.FrostToll(bed).Missing,v.HailToll(bed).Missing));  // ↳ Initialisiert toll mit den größeren Wert aus (Math.Max(v.DryToll(bed).Missing,v.WetToll…
            int projected=v.Game.HarvestUnits(bed);  // ↳ Initialisiert projected mit v.Game.HarvestUnits(bed)
            Work(v.Order("harvest",at));  // ↳ Ruft Work mit v.Order("harvest",at) auf
            var lot=v.S.Lots.Single();  // ↳ Initialisiert lot mit den eindeutigen Treffer aus v.S.Lots
            Require(lot.N==projected&&lot.N==Math.Max(1,forecast-toll),"Abweichung von der Ertragsprognose");  // ↳ Prüft „Abweichung von der Ertragsprognose“
            weather+=forecast-lot.N;  // ↳ Ergänzt weather um forecast-lot.N
            if(density>0&&lot.N<2)losses++;  // ↳ Erhöht losses um eins, falls density>0&&lot.N<2
            harvest+=lot.N;  // ↳ Ergänzt harvest um lot.N
            var t=v.Offer(v.Market.Id,lot.K,lot.Q,lot.N)??throw new InvalidOperationException("Kein Käufer");  // ↳ Initialisiert t mit v.Offer(v.Market.Id… oder ersatzweise throw new InvalidOpe…
            Require(t.Units==lot.N,"Teilangebot");  // ↳ Prüft „Teilangebot“
            Work(v.Ship(t));  // ↳ Ruft Work mit v.Ship(t) auf
            income+=t.Price;sold+=t.Units;trips++;  // ↳ Ergänzt income um t.Price
        }  // ↳ Ende von Bedingung bed.Ready
        if(bed.Crop==""){  // ↳ Führt den Zweig aus, wenn bed.Crop==""
            string crop=trips%2==0?"radish":"carrot";  // ↳ Initialisiert crop mit je nach trips%2==0 entweder "radish" oder "carrot"
            int need=Planting.For(Valley.Content.Goods[crop],density).Portions-v.F.Seeds[crop];  // ↳ Initialisiert need mit Planting.For(Valley.Content.Goods[crop]…
            if(need>0){  // ↳ Führt den Zweig aus, wenn need>0
                expense+=v.Game.PurchasePrice(crop,need);  // ↳ Ergänzt expense um v.Game.PurchasePrice(crop,need…
                Work(v.Buy(crop,need));  // ↳ Ruft Work mit v.Buy(crop,need) auf
            }  // ↳ Ende von Bedingung need>0
            Work(v.Order("sow",at,crop,density));  // ↳ Ruft Work auf
        }  // ↳ Ende von Bedingung bed.Crop==""
        if(feed&&!bed.Feed&&v.Game.HarvestUnits(bed)<Planting.For(bed).Yield){  // ↳ Führt den Zweig aus, wenn feed&&!bed.Feed&&v.Game.HarvestUnits(bed…
            if(v.F.Items["compost"]==0){  // ↳ Führt den Zweig aus, wenn v.F.Items["compost"]==0
                expense+=v.Game.Cost("compost");  // ↳ Ergänzt expense um v.Game.Cost("compost")
                Work(v.Buy("compost"));  // ↳ Ruft Work mit v.Buy("compost") auf
            }  // ↳ Ende von Bedingung v.F.Items["compost"]==0
            Work(v.Order("feed",at));compost++;  // ↳ Ruft Work mit v.Order("feed",at) auf
        }  // ↳ Ende von Bedingung feed&&!bed.Feed&&v.Game…
        // Dense carrots need 3 x 14 potassium. One application provides 40, so an exhausted
        // bed may still miss the bonus. Compare the actual N/P/K budget with the sale.
        if(bed.Age==0){  // ↳ Führt den Zweig aus, wenn bed.Age==0
            var p=Planting.For(bed);  // ↳ Initialisiert p mit Planting.For(bed)
            int daysToHarvest=Valley.Content.Goods[bed.Crop].Days;  // ↳ Initialisiert daysToHarvest mit Valley.Content.Goods[bed.Crop].Days
            forecast=p.Yield;  // ↳ Setzt forecast auf p.Yield
            if(density>0&&(bed.Soil.N<p.N*daysToHarvest||bed.Soil.P<p.P*daysToHarvest||bed.Soil.K<p.K*daysToHarvest))forecast--;  // ↳ Verringert forecast um eins, falls density>0&&(bed.Soil.N<p…
            Require(forecast==v.Game.HarvestUnits(bed),"Prognose nach Aussaat");  // ↳ Prüft „Prognose nach Aussaat“
        }  // ↳ Ende von Bedingung bed.Age==0
        if(bed.Weed){Work(v.Order("weed",at));weeds++;}  // ↳ Führt den Zweig aus, wenn bed.Weed
        if(v.S.Water.Need(bed)>0){  // ↳ Führt den Zweig aus, wenn v.S.Water.Need(bed)>0
            double origin=v.Player.Metres;  // ↳ Initialisiert origin mit v.Player.Metres
            decimal before=v.S.Water.Total;  // ↳ Initialisiert before mit v.S.Water.Total
            decimal reserve=v.S.Water.Can+v.S.Water.Well;  // ↳ Initialisiert reserve mit v.S.Water.Can+v.S.Water.Well
            Work(waterTrial?v.Area("water",at,at,"",0,target):v.Order("water",at));  // ↳ Ruft Work auf
            rounds++;  // ↳ Erhöht rounds um eins
            walking+=v.Player.Metres-origin;  // ↳ Ergänzt walking um v.Player.Metres-origin
            Require(v.Game.Wet(bed)&&v.S.Water.Total-before==reserve-v.S.Water.Can-v.S.Water.Well,"Gießbilanz");  // ↳ Prüft „Gießbilanz“
        }  // ↳ Ende von Bedingung v.S.Water.Need(bed)>0
        Require(v.Finish().Ok,"Tagesabschluss");  // ↳ Prüft „Tagesabschluss“
        funds+=v.Buyers.Sum(a=>a.LastPay!.External);  // ↳ Ergänzt funds um v.Buyers.Sum(a=>a.LastPay!…
        Require(v.Buyers.All(a=>a.Wallet is >=0 and <=200&&a.LastPay!.Local==0)&&  // ↳ Prüft „Haushaltsbilanz“
            initial+funds==v.Buyers.Sum(b=>b.Wallet)+income,"Haushaltsbilanz");  // ↳ Verknüpft die Teilausdrücke mit ==
        Require(v.F.Money==32+income-expense&&v.F.Money>=0&&v.F.Stats["revenue"]==income,"Kasse");  // ↳ Prüft „Kasse“
        Require(harvest==sold&&v.F.Stats["sold"]==sold&&v.Stock==0&&v.S.Lots.Count==0,"Warenbilanz");  // ↳ Prüft „Warenbilanz“
        Require(v.S.Land.Count(p=>p.Owner==0)==1&&v.S.Sites.Where(s=>s.Owner==0)  // ↳ Prüft „Automatischer Erwerb oder Kredit“
            .All(s=>s.Kind is "wood" or "hut" or "well" or "bed")&&low>=0,"Automatischer Erwerb oder Kredit");  // ↳ Ergänzt die Argumente von v.S.Sites.Where(s=>s.Owner=…
        v.S.Water.Validate();  // ↳ Ruft v.S.Water.Validate auf
        if((i+1)%(4*v.F.Options.Length)==0){  // ↳ Führt den Zweig aus, wenn (i+1)%(4*v.F.Options.Length)==0
            var bytes=ValleyStore.Encode(v);  // ↳ Initialisiert bytes mit ValleyStore.Encode(v)
            snapshots.Add(bytes.Length);  // ↳ Ergänzt bytes.Length in snapshots
            v=ValleyStore.Decode(bytes);loads++;  // ↳ Setzt v auf ValleyStore.Decode(bytes)
            if(loads==1||loads%10==0||loads==years)  // ↳ Ergänzt new {year=loads,low,cash=v.F… in checkpoints, falls loads==1||loads%10==0||loads==years
                checkpoints.Add(new {year=loads,low,cash=v.F.Money,sold,water=v.S.Water.Total,bytes=bytes.Length});  // ↳ Ergänzt new {year=loads,low,cash=v.F… in checkpoints
            Require(v.F.Money==32+income-expense&&v.F.Day==i+2,"Wiederaufnahme");  // ↳ Prüft „Wiederaufnahme“
        }  // ↳ Ende von Bedingung (i+1)%(4*v.F.Options.Length)==0
    }  // ↳ Ende von Zählschleife
    Require(v.F.Year==years+1&&loads==years&&trips>years*10,"Kein laufender Betrieb");  // ↳ Prüft „Kein laufender Betrieb“
    Require(feed==(compost>0)&&sold+losses==trips*(density>0?2:1)&&(!feed||sold>trips*1.5),"Pflegevergleich");  // ↳ Prüft „Pflegevergleich“
    if(waterTrial){  // ↳ Führt den Zweig aus, wenn waterTrial
        Console.WriteLine(JsonSerializer.Serialize(new{seed,density,feed,years,target,rounds,walking,water=v.S.Water.Total,sold,cash=v.F.Money,loads}));  // ↳ Gibt JsonSerializer.Serialize… aus
        continue;  // ↳ Wechselt zum nächsten Durchlauf
    }  // ↳ Ende von Bedingung waterTrial
    // sha256 covers the save file with its Brotli stream, state only the uncompressed state.
    // Across .NET versions only state is comparable (see docs/Weitental2/MODERNISIERUNG.md).
    var sha256=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(ValleyStore.Encode(v)));  // ↳ Initialisiert sha256 mit Convert.ToHexString(System.Security…
    var state=ValleyStore.StateDigest(v);  // ↳ Initialisiert state mit ValleyStore.StateDigest(v)
    Console.WriteLine(JsonSerializer.Serialize(new{low,sha256,state,checkpoints,seed,density,feed,compost,weeds,losses,weather,years,days,sold,trips,expense,income,  // ↳ Gibt JsonSerializer.Serialize(new{low… aus
        cash=v.F.Money,external=funds,water=v.S.Water.Total,loads,saveMin=snapshots.Min(),  // ↳ Ergänzt die Argumente von JsonSerializer.Serialize
        saveMax=snapshots.Max(),saveLast=snapshots[^1],elapsedMs=watch.ElapsedMilliseconds}));  // ↳ Ergänzt die Argumente von JsonSerializer.Serialize
}  // ↳ Ende von Schleife über waterTrial?new[]{0,70…
