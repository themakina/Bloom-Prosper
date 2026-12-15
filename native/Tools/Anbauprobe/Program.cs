using System.Diagnostics;
using System.Reflection;
using System.Text.Json;
using Bloom;
using Tal;

// A single growth pass over synthetic bed states, with no land, routing or 3D.
static Action Step<T>(T subject,string method) =>
    typeof(T).GetMethod(method,BindingFlags.NonPublic|BindingFlags.Instance)!.CreateDelegate<Action>(subject);
var keys=Valley.Atlas.Profiles.Values.Where(p=>p.Added).Select(p=>p.Key).ToArray();
foreach(int target in new[]{100,1000,10000,50000,100000}){
    var state=Valley.Create(263).S;
    var list=state.Farm.Tiles;
    int positions=0;
    for(int i=0;positions<target;i++){
        var crop=keys[i%keys.Length];
        list.Add(new Tile{Crop=crop,Id=1000+i,X=i%128*2,Y=i/128*2});
        positions+=Planting.For(Valley.Content.Goods[crop]).Plants;
    }
    var world=new Valley(state);
    var neighbours=Step(world,"UpdateGarden");
    var grow=Step(world.Game,"Grow");
    var samples=new List<double>();
    var sites=new List<double>();
    for(int pass=0;pass<6;pass++){
        foreach(var tile in list){
            tile.Age=1;tile.Exposure=0;tile.Weed=tile.Water=false;
            tile.Soil.Moisture=tile.Soil.N=tile.Soil.P=tile.Soil.K=100;
        }
        var start=Stopwatch.GetTimestamp();
        neighbours();
        var split=Stopwatch.GetTimestamp();
        grow();
        var end=Stopwatch.GetTimestamp();
        if(list.Any(t=>t.Age!=2||t.Soil.Moisture>=100||t.Soil.N>=100))throw new Exception("Wachstum fehlt");
        if(pass>0){
            sites.Add(Stopwatch.GetElapsedTime(start,split).TotalMilliseconds);
            samples.Add(Stopwatch.GetElapsedTime(split,end).TotalMilliseconds);
        }
    }
    Console.WriteLine(JsonSerializer.Serialize(new{positions,beds=list.Count,
        siteMedianMs=sites.Order().ElementAt(2),growthMedianMs=samples.Order().ElementAt(2),sites,samples}));
}
