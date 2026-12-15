using Bloom;
using Tal;
using System.Diagnostics;
using System.Text.Json;

internal static class GardenYears
{
    internal static void Run(int years){
        if(years is <1 or >1000)throw new ArgumentOutOfRangeException(nameof(years));
        foreach(string crop in Valley.Atlas.Profiles.Values.Where(p=>p.Added).Select(p=>p.Key).Append("wechsel")){
            var timer=Stopwatch.StartNew();
            var v=Valley.Create(263);
            var pos=new Cell(0,0);
            void Assert(bool ok,string what){
                if(!ok)throw new InvalidOperationException($"{crop} Tag {v.F.Day} · {what}");
            }
            void Work(Result r){
                Assert(r.Ok,r.Message);
                int guard=0;
                while(v.Busy){Assert(++guard<500,"Weg");v.Advance(.4);}
            }
            Work(v.Order("hoe",pos));
            decimal expenses=0,sales=0;
            int units=0,loads=0,cycles=0,barren=0,compost=0,passed=0;
            int days=56*years;
            string[] plan=["spinach","pea","basil","beet","chive","bean","zucchini","chard","kohlrabi","kale"];
            while(v.F.Day<=days){
                var bed=v.F.Tiles.Single();
                if(bed.Ready){Work(v.Order("harvest",pos));cycles++;}
                foreach(var lot in v.S.Lots.ToArray()){
                    var t=v.Offer(v.Market.Id,lot.K,lot.Q,lot.N);
                    if(t==null)continue;
                    Work(v.Ship(t));units+=t.Units;sales+=t.Price;
                }
                string key=crop=="wechsel"?plan[passed%plan.Length]:crop;
                if(bed.Crop==""&&v.F.Money>=v.Game.Cost(key)){
                    expenses+=v.Game.Cost(key);
                    Work(v.Buy(key));Work(v.Order("sow",pos,key));passed++;
                }
                if(bed.Crop!=""){
                    if(bed.Weed)Work(v.Order("weed",pos));
                    if(!bed.Feed&&Math.Min(bed.Soil.N,Math.Min(bed.Soil.P,bed.Soil.K))<14&&v.F.Money>=v.Game.Cost("compost")+v.Game.Cost(key)){
                        expenses+=v.Game.Cost("compost");compost++;
                        Work(v.Buy("compost"));Work(v.Order("feed",pos));
                    }
                    if(!v.Game.Wet(bed))Work(v.Order("water",pos));
                }else barren++;
                int day=v.F.Day;
                Assert(v.Finish().Ok&&v.F.Day==day+1,"Zeit");
                Assert(v.F.Money==32+sales-expenses&&v.F.Money>=0&&v.F.Stats["sold"]==units&&
                    v.Diary.Picks.Values.Sum(x=>x.Units)==v.Stock+units+v.S.Spoiled&&v.F.Seeds.Values.All(x=>x>=0),"Bilanz");
                if(day%56==0){
                    var data=ValleyStore.Encode(v);
                    v=ValleyStore.Decode(data);loads++;
                    Assert(data.SequenceEqual(ValleyStore.Encode(v)),"Stand");
                }
            }
            Assert(v.F.Year==years+1&&loads==years&&cycles>0&&barren==0,"Fortschritt");
            Console.WriteLine(JsonSerializer.Serialize(new{crop,years,days,seed=v.S.Seed,passed,cycles,compost,loads,units,expenses,sales,
                balance=v.F.Money,stored=v.Stock,spoiled=v.S.Spoiled,litres=v.S.Water.Total,elapsedMs=timer.ElapsedMilliseconds}));
        }
    }
}
