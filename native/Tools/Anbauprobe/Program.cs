using System.Diagnostics;  // ↳ Importiert System.Diagnostics
using System.Reflection;  // ↳ Importiert System.Reflection
using System.Text.Json;  // ↳ Importiert System.Text.Json
using Bloom;  // ↳ Importiert Bloom
using Tal;  // ↳ Importiert Tal

// A single growth pass over synthetic bed states, with no land, routing or 3D.
static Action Step<T>(T subject,string method) =>  // ↳ Definiert die lokale Funktion Step
    typeof(T).GetMethod(method,BindingFlags.NonPublic|BindingFlags.Instance)!.CreateDelegate<Action>(subject);  // ↳ Ruft CreateDelegate mit subject auf
var keys=Valley.Atlas.Profiles.Values.Where(p=>p.Added).Select(p=>p.Key).ToArray();  // ↳ Initialisiert keys mit ein Array aus Valley.Atlas.Profiles.Values.Where(p=>p…
foreach(int target in new[]{100,1000,10000,50000,100000}){  // ↳ Verarbeitet jedes target aus new[]{100,1000,10000,50000,100000}
    var state=Valley.Create(263).S;  // ↳ Initialisiert state mit Valley.Create(263).S
    var list=state.Farm.Tiles;  // ↳ Initialisiert list mit state.Farm.Tiles
    int positions=0;  // ↳ Initialisiert positions mit 0
    for(int i=0;positions<target;i++){  // ↳ Wiederholt den Schritt, solange positions<target
        var crop=keys[i%keys.Length];  // ↳ Initialisiert crop mit keys[i%keys.Length]
        list.Add(new Tile{Crop=crop,Id=1000+i,X=i%128*2,Y=i/128*2});  // ↳ Ergänzt new Tile{Crop=crop,Id=1000+i,X… in list
        positions+=Planting.For(Valley.Content.Goods[crop]).Plants;  // ↳ Ergänzt positions um Planting.For(Valley.Content…
    }  // ↳ Ende von Zählschleife
    var world=new Valley(state);  // ↳ Initialisiert world mit ein neues Objekt vom Typ Valley
    var neighbours=Step(world,"UpdateGarden");  // ↳ Initialisiert neighbours mit Step(world,"UpdateGarden")
    var grow=Step(world.Game,"Grow");  // ↳ Initialisiert grow mit Step(world.Game,"Grow")
    var samples=new List<double>();  // ↳ Initialisiert samples mit ein neues Objekt vom Typ List<double>
    var sites=new List<double>();  // ↳ Initialisiert sites mit ein neues Objekt vom Typ List<double>
    for(int pass=0;pass<6;pass++){  // ↳ Wiederholt den Schritt, solange pass<6
        foreach(var tile in list){  // ↳ Verarbeitet jedes tile aus list
            tile.Age=1;tile.Exposure=0;tile.Weed=tile.Water=false;  // ↳ Setzt tile.Age auf 1
            tile.Soil.Moisture=tile.Soil.N=tile.Soil.P=tile.Soil.K=100;  // ↳ Setzt tile.Soil.Moisture auf tile.Soil.N=tile.Soil.P=tile.Soil.K=100
        }  // ↳ Ende von Schleife über list
        var start=Stopwatch.GetTimestamp();  // ↳ Initialisiert start mit Stopwatch.GetTimestamp()
        neighbours();  // ↳ Ruft neighbours auf
        var split=Stopwatch.GetTimestamp();  // ↳ Initialisiert split mit Stopwatch.GetTimestamp()
        grow();  // ↳ Ruft grow auf
        var end=Stopwatch.GetTimestamp();  // ↳ Initialisiert end mit Stopwatch.GetTimestamp()
        if(list.Any(t=>t.Age!=2||t.Soil.Moisture>=100||t.Soil.N>=100))throw new Exception("Wachstum fehlt");  // ↳ Lehnt die Eingabe mit Exception ab, falls list.Any(t=>t.Age!=2||t.Soil.Moisture>…
        if(pass>0){  // ↳ Führt den Zweig aus, wenn pass>0
            sites.Add(Stopwatch.GetElapsedTime(start,split).TotalMilliseconds);  // ↳ Ergänzt Stopwatch.GetElapsedTime(start… in sites
            samples.Add(Stopwatch.GetElapsedTime(split,end).TotalMilliseconds);  // ↳ Ergänzt Stopwatch.GetElapsedTime(split… in samples
        }  // ↳ Ende von Bedingung pass>0
    }  // ↳ Ende von Zählschleife
    Console.WriteLine(JsonSerializer.Serialize(new{positions,beds=list.Count,  // ↳ Gibt JsonSerializer.Serialize… aus
        siteMedianMs=sites.Order().ElementAt(2),growthMedianMs=samples.Order().ElementAt(2),sites,samples}));  // ↳ Ergänzt die Argumente von JsonSerializer.Serialize
}  // ↳ Ende von Schleife über new[]{100,1000,10000,50000…
