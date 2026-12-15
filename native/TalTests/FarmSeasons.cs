using Bloom;
using Tal;
using System.Diagnostics;
using System.Text.Json;

// Same parcel and rotation for each strategy, real opening money and purchases.
// No test deliveries, free advances, speed changes or gifts. Results are scenarios,
// not an optimiser. No one has to buy equipment to keep the farm running.
internal static class FarmSeasons
{
    public static void Run(int first,int seeds,int years){
        if(first<0||seeds<1||years is <1 or >100)throw new ArgumentOutOfRangeException();
        for(int s=first;s<first+seeds;s++){
            uint seed=unchecked(263u+2654435761u*(uint)s);
            foreach(string strategy in new[]{"Markt","Täglich","Wochentour","Reststoffe","Kühlung","Solar"}){
                var watch=Stopwatch.StartNew();
                var v=Valley.Create(seed);
                var pos=new Cell(0,0);
                void Require(bool success,string what){
                    if(!success)throw new InvalidOperationException($"{strategy} · Start {s} · Tag {v.F.Day} · {what}");
                }
                int work=0;
                void Do(Result r){
                    Require(r.Ok,r.Message);work++;
                    int guard=0;
                    while(v.Busy){Require(++guard<1200,"Weg");v.Advance(.25);}
                }
                for(int i=0;i<256&&!v.CheckSite(new Site(0,"bed",pos,0,0)).Ok;i++)
                    pos=new(i%16-8,i/16-8);
                Do(v.Order("hoe",pos));
                int phases=0,dayFirst=0,home=0,doorTrips=0,loads=0,skipped=0,started=0;
                decimal expenses=0,sales=0,minimum=v.F.Money,capex=0;
                string[] sequence=["radish","lettuce","berry","radish","carrot","lettuce","tomato","berry"];
                for(int day=1;day<=56*years;day++){
                    Require(v.F.Day==day,"Uhr");
                    var bed=v.F.Tiles.Single();
                    if(bed.Ready)Do(v.Order("harvest",pos));
                    // All weekly farm trials build the same cash reserve first.
                    if(started==0&&v.F.Money>=270m){
                        started=day;decimal before=v.F.Money;
                        if(strategy=="Reststoffe")Do(v.InstallBin());
                        if(strategy is "Kühlung" or "Solar"){
                            for(int i=0;i<=484;i++){
                                var c=i==0?new Cell(4,3):new Cell((i-1)%22-11,(i-1)/22-11);
                                if(!v.Build("shed",c).Ok)continue;
                                home=v.At(c)!.Id;break;
                            }
                            Require(home>0,"Bauplatz");
                            Do(v.Install(home));Do(v.ConfigureCold(home,2,2000));
                            if(strategy=="Solar")Do(v.Install(home,true));
                        }
                        capex=before-v.F.Money;
                    }
                    if(strategy=="Markt"){
                        foreach(var lot in v.S.Lots.ToArray()){
                            var offer=v.Offer(v.Market.Id,lot.K,lot.Q,lot.N);
                            if(offer!=null)Do(v.Ship(offer));
                        }
                    }else if(strategy=="Täglich"||started==0||day%7==0){
                        foreach(int source in new[]{0,home}.Distinct()){
                            while(v.Stored(source)>0){
                                var route=v.PlanFreight(new(source,Valley.Village,v.LoadLimit));
                                if(!route.CanStart)break;
                                Do(v.Send(route));doorTrips++;
                            }
                        }
                    }else if(home!=0&&v.Stored(0)>0){
                        var q=v.PlanFreight(new(0,home,v.LoadLimit));
                        if(q.CanStart)Do(v.Send(q));
                    }
                    if(dayFirst==0&&v.F.Log.Gain>0)dayFirst=day;
                    if(v.Bin is {} bin){
                        if(bin.Ready)Do(v.BinWork());
                        if(!bin.Running&&bin.Waiting>=Valley.Composting.Portions)Do(v.BinWork());
                    }
                    if(bed.Crop==""){
                        string k=sequence[phases%sequence.Length];
                        if(v.F.Seeds[k]==0&&v.F.Money>=v.Game.Cost(k))Do(v.Buy(k));
                        if(v.F.Seeds[k]>0){Do(v.Order("sow",pos,k));phases++;}
                        else skipped++;
                    }
                    if(bed.Crop!=""){
                        if(bed.Weed)Do(v.Order("weed",pos));
                        if(!bed.Feed&&Math.Min(bed.Soil.N,Math.Min(bed.Soil.P,bed.Soil.K))<14){
                            if(v.F.Items["compost"]==0&&v.F.Money>=v.Game.Cost("compost")+10)Do(v.Buy("compost"));
                            if(v.F.Items["compost"]>0)Do(v.Order("feed",pos));
                        }
                        if(!v.Game.Wet(bed))Do(v.Order("water",pos));
                    }
                    Require(v.F.Day==day,"Tagesgrenze");
                    Require(v.Finish().Ok,"Tagesabschluss");
                    var r=v.F.Reports[^1];sales+=r.Plus;expenses+=r.Plus-r.Profit;
                    minimum=Math.Min(minimum,v.F.Money);
                    Require(v.F.Money==32+sales-expenses&&v.F.Money>=0,"Geldbilanz");
                    Require(v.Diary.Picks.Values.Sum(x=>x.Units)==v.Stock+(v.S.Flow?.Sales??0)+v.S.Spoiled,"Warenbilanz");
                    if(day%56==0){
                        var data=ValleyStore.Encode(v);v=ValleyStore.Decode(data);loads++;
                        Require(data.SequenceEqual(ValleyStore.Encode(v)),"Laden");
                    }
                }
                var log=v.S.Flow!;
                Require(dayFirst>0&&loads==years&&sales==log.Turnover&&v.F.Year==years+1,"Verkaufsbilanz");
                Console.WriteLine(JsonSerializer.Serialize(new{strategy,seed,years,dayFirst,started,phases,skipped,work,
                    doorTrips,harvest=v.Diary.Picks.Values.Sum(x=>x.Units),log.Sales,log.Lost,stock=v.Stock,compost=v.Bin?.Made??0,
                    sales,expenses,capex,minimum,end=v.F.Money,log.Energy,log.SelfUsed,log.Paid,water=v.S.Water.Total,
                    metres=Math.Round(v.Player.Metres,1),loads,elapsed=watch.ElapsedMilliseconds}));
            }
        }
    }
}
