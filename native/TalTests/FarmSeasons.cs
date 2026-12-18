using Bloom;  // ↳ Importiert Bloom
using Tal;  // ↳ Importiert Tal
using System.Diagnostics;  // ↳ Importiert System.Diagnostics
using System.Text.Json;  // ↳ Importiert System.Text.Json

// Same parcel and rotation for each strategy, real opening money and purchases.
// No test deliveries, free advances, speed changes or gifts. Results are scenarios,
// not an optimiser. No one has to buy equipment to keep the farm running.
internal static class FarmSeasons  // ↳ Definiert die Klasse FarmSeasons
{  // ↳ Beginn von FarmSeasons
    public static void Run(int first,int seeds,int years){  // ↳ Definiert die Aktion Run
        if(first<0||seeds<1||years is <1 or >100)throw new ArgumentOutOfRangeException();  // ↳ Lehnt die Eingabe mit ArgumentOutOfRangeException ab, falls first<0||seeds<1||years is <1 or >100
        for(int s=first;s<first+seeds;s++){  // ↳ Wiederholt den Schritt, solange s<first+seeds
            uint seed=unchecked(263u+2654435761u*(uint)s);  // ↳ Initialisiert seed mit unchecked(263u+2654435761u*(uint)s)
            foreach(string strategy in new[]{"Markt","Täglich","Wochentour","Reststoffe","Kühlung","Solar"}){  // ↳ Verarbeitet jedes strategy aus new[]{"Markt","Täglich","Wochentour"…
                var watch=Stopwatch.StartNew();  // ↳ Initialisiert watch mit Stopwatch.StartNew()
                var v=Valley.Create(seed);  // ↳ Initialisiert v mit Valley.Create(seed)
                var pos=new Cell(0,0);  // ↳ Initialisiert pos mit ein neues Objekt vom Typ Cell
                void Require(bool success,string what){  // ↳ Definiert die lokale Funktion Require
                    if(!success)throw new InvalidOperationException($"{strategy} · Start {s} · Tag {v.F.Day} · {what}");  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls !success
                }  // ↳ Ende von Require
                int work=0;  // ↳ Initialisiert work mit 0
                void Do(Result r){  // ↳ Definiert die lokale Funktion Do
                    Require(r.Ok,r.Message);work++;  // ↳ Prüft r.Ok
                    int guard=0;  // ↳ Initialisiert guard mit 0
                    while(v.Busy){Require(++guard<1200,"Weg");v.Advance(.25);}  // ↳ Wiederholt den Block, solange v.Busy
                }  // ↳ Ende von Do
                for(int i=0;i<256&&!v.CheckSite(new Site(0,"bed",pos,0,0)).Ok;i++)  // ↳ Wiederholt den Schritt, solange i<256&&!v.CheckSite(new Site(0,"bed",pos,0…
                    pos=new(i%16-8,i/16-8);  // ↳ Setzt pos auf eine neue Instanz mit (i%16-8,i/16-8)
                Do(v.Order("hoe",pos));  // ↳ Ruft Do mit v.Order("hoe",pos) auf
                int phases=0,dayFirst=0,home=0,doorTrips=0,loads=0,skipped=0,started=0;  // ↳ Legt phases, dayFirst, home, doorTrips, loads, skipped, started vom Typ int an
                decimal expenses=0,sales=0,minimum=v.F.Money,capex=0;  // ↳ Legt expenses, sales, minimum, capex vom Typ decimal an
                string[] sequence=["radish","lettuce","berry","radish","carrot","lettuce","tomato","berry"];  // ↳ Initialisiert sequence mit ["radish","lettuce","berry","radish"…
                for(int day=1;day<=56*years;day++){  // ↳ Wiederholt den Schritt, solange day<=56*years
                    Require(v.F.Day==day,"Uhr");  // ↳ Prüft „Uhr“
                    var bed=v.F.Tiles.Single();  // ↳ Initialisiert bed mit den eindeutigen Treffer aus v.F.Tiles
                    if(bed.Ready)Do(v.Order("harvest",pos));  // ↳ Ruft Do mit v.Order("harvest",pos) auf, falls bed.Ready
                    // All weekly farm trials build the same cash reserve first.
                    if(started==0&&v.F.Money>=270m){  // ↳ Führt den Zweig aus, wenn started==0&&v.F.Money>=270m
                        started=day;decimal before=v.F.Money;  // ↳ Setzt started auf day
                        if(strategy=="Reststoffe")Do(v.InstallBin());  // ↳ Ruft Do mit v.InstallBin() auf, falls strategy=="Reststoffe"
                        if(strategy is "Kühlung" or "Solar"){  // ↳ Führt den Zweig aus, wenn strategy is "Kühlung" or "Solar"
                            for(int i=0;i<=484;i++){  // ↳ Wiederholt den Schritt, solange i<=484
                                var c=i==0?new Cell(4,3):new Cell((i-1)%22-11,(i-1)/22-11);  // ↳ Initialisiert c mit je nach i==0 entweder new Cell(4,3) oder new Cell((i-1…
                                if(!v.Build("shed",c).Ok)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !v.Build("shed",c).Ok
                                home=v.At(c)!.Id;break;  // ↳ Setzt home auf v.At(c)!.Id
                            }  // ↳ Ende von Zählschleife
                            Require(home>0,"Bauplatz");  // ↳ Prüft „Bauplatz“
                            Do(v.Install(home));Do(v.ConfigureCold(home,2,2000));  // ↳ Ruft Do mit v.Install(home) auf
                            if(strategy=="Solar")Do(v.Install(home,true));  // ↳ Ruft Do mit v.Install(home,true) auf, falls strategy=="Solar"
                        }  // ↳ Ende von Bedingung strategy is "Kühlung" or "Solar"
                        capex=before-v.F.Money;  // ↳ Setzt capex auf before-v.F.Money
                    }  // ↳ Ende von Bedingung started==0&&v.F.Money>=270m
                    if(strategy=="Markt"){  // ↳ Führt den Zweig aus, wenn strategy=="Markt"
                        foreach(var lot in v.S.Lots.ToArray()){  // ↳ Verarbeitet jedes lot aus v.S.Lots.ToArray()
                            var offer=v.Offer(v.Market.Id,lot.K,lot.Q,lot.N);  // ↳ Initialisiert offer mit v.Offer(v.Market.Id,lot.K,lot.Q,lot.N)
                            if(offer!=null)Do(v.Ship(offer));  // ↳ Ruft Do mit v.Ship(offer) auf, falls offer!=null
                        }  // ↳ Ende von Schleife über v.S.Lots.ToArray()
                    }else if(strategy=="Täglich"||started==0||day%7==0){  // ↳ Ende von Bedingung strategy=="Markt"
                        foreach(int source in new[]{0,home}.Distinct()){  // ↳ Verarbeitet jedes source aus new[]{0,home}.Distinct()
                            while(v.Stored(source)>0){  // ↳ Wiederholt den Block, solange v.Stored(source)>0
                                var route=v.PlanFreight(new(source,Valley.Village,v.LoadLimit));  // ↳ Initialisiert route mit v.PlanFreight(new(source,Valley.Village,v…
                                if(!route.CanStart)break;  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls !route.CanStart
                                Do(v.Send(route));doorTrips++;  // ↳ Ruft Do mit v.Send(route) auf
                            }  // ↳ Ende von while-Schleife
                        }  // ↳ Ende von Schleife über new[]{0,home}.Distinct()
                    }else if(home!=0&&v.Stored(0)>0){  // ↳ Ende von Bedingung strategy=="Täglich"||started=…
                        var q=v.PlanFreight(new(0,home,v.LoadLimit));  // ↳ Initialisiert q mit v.PlanFreight(new(0,home,v.LoadLimit))
                        if(q.CanStart)Do(v.Send(q));  // ↳ Ruft Do mit v.Send(q) auf, falls q.CanStart
                    }  // ↳ Ende von Bedingung home!=0&&v.Stored(0)>0
                    if(dayFirst==0&&v.F.Log.Gain>0)dayFirst=day;  // ↳ Setzt dayFirst auf day, falls dayFirst==0&&v.F.Log.Gain>0
                    if(v.Bin is {} bin){  // ↳ Führt den Zweig aus, wenn v.Bin is {} bin
                        if(bin.Ready)Do(v.BinWork());  // ↳ Ruft Do mit v.BinWork() auf, falls bin.Ready
                        if(!bin.Running&&bin.Waiting>=Valley.Composting.Portions)Do(v.BinWork());  // ↳ Ruft Do mit v.BinWork() auf, falls !bin.Running&&bin.Waiting>=Valley…
                    }  // ↳ Ende von Bedingung v.Bin is {} bin
                    if(bed.Crop==""){  // ↳ Führt den Zweig aus, wenn bed.Crop==""
                        string k=sequence[phases%sequence.Length];  // ↳ Initialisiert k mit sequence[phases%sequence.Length]
                        if(v.F.Seeds[k]==0&&v.F.Money>=v.Game.Cost(k))Do(v.Buy(k));  // ↳ Ruft Do mit v.Buy(k) auf, falls v.F.Seeds[k]==0&&v.F.Money>=v.Game.Cost…
                        if(v.F.Seeds[k]>0){Do(v.Order("sow",pos,k));phases++;}  // ↳ Führt den Zweig aus, wenn v.F.Seeds[k]>0
                        else skipped++;  // ↳ Führt den Alternativzweig aus
                    }  // ↳ Ende von Bedingung bed.Crop==""
                    if(bed.Crop!=""){  // ↳ Führt den Zweig aus, wenn bed.Crop!=""
                        if(bed.Weed)Do(v.Order("weed",pos));  // ↳ Ruft Do mit v.Order("weed",pos) auf, falls bed.Weed
                        if(!bed.Feed&&Math.Min(bed.Soil.N,Math.Min(bed.Soil.P,bed.Soil.K))<14){  // ↳ Führt den Zweig aus, wenn !bed.Feed&&Math.Min(bed.Soil.N,Math.Min…
                            if(v.F.Items["compost"]==0&&v.F.Money>=v.Game.Cost("compost")+10)Do(v.Buy("compost"));  // ↳ Ruft Do mit v.Buy("compost") auf, falls v.F.Items["compost"]==0&&v.F.Money>=v…
                            if(v.F.Items["compost"]>0)Do(v.Order("feed",pos));  // ↳ Ruft Do mit v.Order("feed",pos) auf, falls v.F.Items["compost"]>0
                        }  // ↳ Ende von Bedingung !bed.Feed&&Math.Min(bed.Soil.N…
                        if(!v.Game.Wet(bed))Do(v.Order("water",pos));  // ↳ Ruft Do mit v.Order("water",pos) auf, falls !v.Game.Wet(bed)
                    }  // ↳ Ende von Bedingung bed.Crop!=""
                    Require(v.F.Day==day,"Tagesgrenze");  // ↳ Prüft „Tagesgrenze“
                    Require(v.Finish().Ok,"Tagesabschluss");  // ↳ Prüft „Tagesabschluss“
                    var r=v.F.Reports[^1];sales+=r.Plus;expenses+=r.Plus-r.Profit;  // ↳ Initialisiert r mit v.F.Reports[^1]
                    minimum=Math.Min(minimum,v.F.Money);  // ↳ Setzt minimum auf den kleineren Wert aus (minimum,v.F.Money)
                    Require(v.F.Money==32+sales-expenses&&v.F.Money>=0,"Geldbilanz");  // ↳ Prüft „Geldbilanz“
                    Require(v.Diary.Picks.Values.Sum(x=>x.Units)==v.Stock+(v.S.Flow?.Sales??0)+v.S.Spoiled,"Warenbilanz");  // ↳ Prüft „Warenbilanz“
                    if(day%56==0){  // ↳ Führt den Zweig aus, wenn day%56==0
                        var data=ValleyStore.Encode(v);v=ValleyStore.Decode(data);loads++;  // ↳ Initialisiert data mit ValleyStore.Encode(v)
                        Require(data.SequenceEqual(ValleyStore.Encode(v)),"Laden");  // ↳ Prüft „Laden“
                    }  // ↳ Ende von Bedingung day%56==0
                }  // ↳ Ende von Zählschleife
                var log=v.S.Flow!;  // ↳ Initialisiert log mit v.S.Flow!
                Require(dayFirst>0&&loads==years&&sales==log.Turnover&&v.F.Year==years+1,"Verkaufsbilanz");  // ↳ Prüft „Verkaufsbilanz“
                Console.WriteLine(JsonSerializer.Serialize(new{strategy,seed,years,dayFirst,started,phases,skipped,work,  // ↳ Gibt JsonSerializer.Serialize… aus
                    doorTrips,harvest=v.Diary.Picks.Values.Sum(x=>x.Units),log.Sales,log.Lost,stock=v.Stock,compost=v.Bin?.Made??0,  // ↳ Ergänzt die Argumente von JsonSerializer.Serialize
                    sales,expenses,capex,minimum,end=v.F.Money,log.Energy,log.SelfUsed,log.Paid,water=v.S.Water.Total,  // ↳ Ergänzt die Argumente von JsonSerializer.Serialize
                    metres=Math.Round(v.Player.Metres,1),loads,elapsed=watch.ElapsedMilliseconds}));  // ↳ Ergänzt die Argumente von JsonSerializer.Serialize
            }  // ↳ Ende von Schleife über new[]{"Markt","Täglich"…
        }  // ↳ Ende von Zählschleife
    }  // ↳ Ende von Run
}  // ↳ Ende von FarmSeasons
