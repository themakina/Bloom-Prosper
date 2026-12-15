using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;
using Bloom;
using Tal;

// Compare farm layouts with the same four founding fish, sale policy, weather and investment budget.
// The founding fish themselves are always bought as fry. No artificial prices, birthdays or daily grants.
int years=args.Length==0?10:int.Parse(args[0]);
if(years is <1 or >100)throw new ArgumentOutOfRangeException(nameof(years));
foreach(uint seed in new uint[]{77,263,9331})
foreach(string layout in new[]{"mixed","mixed-reeds","split","split-reeds"}){
    var watch=Stopwatch.StartNew();
    var v=Valley.Create(seed);
    v.F.Money=400;
    var ponds=new List<int>();
    int clean=0,sold=0,loads=0,mornings=0,carp=0,tench=0;
    decimal costs=0,sales=0;
    double minutes=0;
    int days=years*4*v.F.Options.Length;
    void Check(bool ok,string detail){
        if(!ok)throw new InvalidOperationException($"{seed} · {layout} · Tag {v.F.Day} · {detail}");
    }
    void Execute(Result r){
        Check(r.Ok,r.Message);
        int steps=0;
        while(v.Busy||v.Player.Next!=null||v.Helper.Next!=null){
            Check(steps++<1200,"Auftrag ohne Abschluss");
            v.Advance(.25);
        }
    }
    void Work(int id,string task,string fish,int n=1)=>Execute(v.Fish(v.PreviewFishing(id,"fish_"+task,fish,n)));
    Execute(v.BuyRod());
    foreach(var at in new Cell[]{new(1,2),new(-8,2)}.Take(layout.StartsWith("split")?2:1)){
        Execute(v.Build("pond",at));
        int id=v.At(at)!.Id;ponds.Add(id);
        if(layout.EndsWith("reeds"))Work(id,"filter","carp");
    }
    Work(ponds.First(),"stock","carp",2);
    Work(ponds.Last(),"stock","tench",2);
    for(int day=1;day<=days;day++){
        foreach(int id in ponds){
            var p=v.PoolAt(id)!;
            if(p.Quality<70){Work(id,"clean","carp");clean++;}
            foreach(var spec in Fishery.Species){
                if(p.Group(spec.Key).Adults<3)continue;
                Work(id,"catch",spec.Key);
            }
        }
        foreach(var lot in v.S.Lots.ToArray()){
            var offer=v.Offer(v.Market.Id,lot.K,lot.Q,lot.N);
            if(offer==null)continue;
            Execute(v.Ship(offer));sold+=offer.Units;sales+=offer.Price;
            if(lot.K=="carp")carp+=offer.Units;else tench+=offer.Units;
        }
        double elapsed=v.F.Minutes-420;
        Check(v.F.Day==day&&elapsed>=0,"Tagesgrenze");
        minutes+=elapsed;if(elapsed>0)mornings++;
        costs+=v.F.Log.Cost;
        var end=v.Finish();Check(end.Ok,end.Message);
        Check(v.F.Money==400+sales-costs,"Geldbilanz");
        var stock=ponds.Select(id=>v.PoolAt(id)!).ToArray();
        int born=stock.Sum(p=>p.Carp.Born+p.Tench.Born);
        Check(stock.Sum(p=>p.Total)+sold+v.S.Spoiled+v.Stock==4+born,"Mengenbilanz");
        if(day%28==0){
            var bytes=ValleyStore.Encode(v);
            v=ValleyStore.Decode(bytes);loads++;
            Check(ValleyStore.Encode(v).SequenceEqual(bytes),"Zweiter Speicherdurchlauf");
        }
    }
    Check(sold>0&&carp+tench==sold,"Absatz");
    Console.WriteLine(JsonSerializer.Serialize(new{seed,layout,years,days,sold,carp,tench,clean,loads,mornings,
        spoiled=v.S.Spoiled,costs,sales,cash=v.F.Money,minutes=Math.Round(minutes,1),metres=Math.Round(v.S.Distance,1),
        sha256=Convert.ToHexString(SHA256.HashData(ValleyStore.Encode(v))),elapsedMs=watch.ElapsedMilliseconds}));
}
