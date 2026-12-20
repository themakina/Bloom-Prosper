using System.Diagnostics;  // ↳ Importiert System.Diagnostics
using System.Security.Cryptography;  // ↳ Importiert System.Security.Cryptography
using System.Text.Json;  // ↳ Importiert System.Text.Json
using Bloom;  // ↳ Importiert Bloom
using Tal;  // ↳ Importiert Tal

// Compare farm layouts with the same four founding fish, sale policy, weather and investment budget.
// The founding fish themselves are always bought as fry. No artificial prices, birthdays or daily grants.
int years=args.Length==0?10:int.Parse(args[0]);  // ↳ Initialisiert years mit je nach args.Length==0 entweder 10 oder int.Parse(args[0]…
if(years is <1 or >100)throw new ArgumentOutOfRangeException(nameof(years));  // ↳ Lehnt die Eingabe mit ArgumentOutOfRangeException ab, falls years is <1 or >100
foreach(uint seed in new uint[]{77,263,9331})  // ↳ Verarbeitet jedes seed aus new uint[]{77,263,9331}
foreach(string layout in new[]{"mixed","mixed-reeds","split","split-reeds"}){  // ↳ Verarbeitet jedes layout aus new[]{"mixed","mixed-reeds","split"…
    var watch=Stopwatch.StartNew();  // ↳ Initialisiert watch mit Stopwatch.StartNew()
    var v=Valley.Create(seed);  // ↳ Initialisiert v mit Valley.Create(seed)
    v.F.Money=400;  // ↳ Setzt v.F.Money auf 400
    var ponds=new List<int>();  // ↳ Initialisiert ponds mit ein neues Objekt vom Typ List<int>
    int clean=0,sold=0,loads=0,mornings=0,carp=0,tench=0;  // ↳ Legt clean, sold, loads, mornings, carp, tench vom Typ int an
    decimal costs=0,sales=0;  // ↳ Legt costs, sales vom Typ decimal an
    double minutes=0;  // ↳ Initialisiert minutes mit 0
    int days=years*4*v.F.Options.Length;  // ↳ Initialisiert days mit years*4*v.F.Options.Length
    void Check(bool ok,string detail){  // ↳ Definiert die lokale Funktion Check
        if(!ok)throw new InvalidOperationException($"{seed} · {layout} · Tag {v.F.Day} · {detail}");  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls !ok
    }  // ↳ Ende von Check
    void Execute(Result r){  // ↳ Definiert die lokale Funktion Execute
        Check(r.Ok,r.Message);  // ↳ Prüft r.Ok
        int steps=0;  // ↳ Initialisiert steps mit 0
        while(v.Busy||v.Player.Next!=null||v.Helper.Next!=null){  // ↳ Wiederholt den Block, solange v.Busy||v.Player.Next!=null||v.Helper…
            Check(steps++<1200,"Auftrag ohne Abschluss");  // ↳ Prüft „Auftrag ohne Abschluss“
            v.Advance(.25);  // ↳ Rückt die Simulation um .25 vor
        }  // ↳ Ende von while-Schleife
    }  // ↳ Ende von Execute
    void Work(int id,string task,string fish,int n=1)=>Execute(v.Fish(v.PreviewFishing(id,"fish_"+task,fish,n)));  // ↳ Definiert die lokale Funktion Work
    Execute(v.BuyRod());  // ↳ Ruft Execute mit v.BuyRod() auf
    foreach(var at in new Cell[]{new(1,2),new(-8,2)}.Take(layout.StartsWith("split")?2:1)){  // ↳ Verarbeitet jedes at aus new Cell[]{new(1,2),new(-8,2)}.Take(layout…
        Execute(v.Build("pond",at));  // ↳ Ruft Execute mit v.Build("pond",at) auf
        int id=v.At(at)!.Id;ponds.Add(id);  // ↳ Initialisiert id mit v.At(at)!.Id
        if(layout.EndsWith("reeds"))Work(id,"filter","carp");  // ↳ Ruft Work auf, falls layout.EndsWith("reeds")
    }  // ↳ Ende von Schleife über new Cell[]{new(1,2),new(-8,2…
    Work(ponds.First(),"stock","carp",2);  // ↳ Ruft Work auf
    Work(ponds.Last(),"stock","tench",2);  // ↳ Ruft Work auf
    for(int day=1;day<=days;day++){  // ↳ Wiederholt den Schritt, solange day<=days
        foreach(int id in ponds){  // ↳ Verarbeitet jedes id aus ponds
            var p=v.PoolAt(id)!;  // ↳ Initialisiert p mit v.PoolAt(id)!
            if(p.Quality<70){Work(id,"clean","carp");clean++;}  // ↳ Führt den Zweig aus, wenn p.Quality<70
            foreach(var spec in Fishery.Species){  // ↳ Verarbeitet jedes spec aus Fishery.Species
                if(p.Group(spec.Key).Adults<3)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls p.Group(spec.Key).Adults<3
                Work(id,"catch",spec.Key);  // ↳ Ruft Work auf
            }  // ↳ Ende von Schleife über Fishery.Species
        }  // ↳ Ende von Schleife über ponds
        foreach(var lot in v.S.Lots.ToArray()){  // ↳ Verarbeitet jedes lot aus v.S.Lots.ToArray()
            var offer=v.Offer(v.Market.Id,lot.K,lot.Q,lot.N);  // ↳ Initialisiert offer mit v.Offer(v.Market.Id,lot.K,lot.Q,lot.N)
            if(offer==null)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls offer==null
            Execute(v.Ship(offer));sold+=offer.Units;sales+=offer.Price;  // ↳ Ruft Execute mit v.Ship(offer) auf
            if(lot.K=="carp")carp+=offer.Units;else tench+=offer.Units;  // ↳ Ergänzt carp um offer.Units, falls lot.K=="carp"
        }  // ↳ Ende von Schleife über v.S.Lots.ToArray()
        double elapsed=v.F.Minutes-420;  // ↳ Initialisiert elapsed mit v.F.Minutes-420
        Check(v.F.Day==day&&elapsed>=0,"Tagesgrenze");  // ↳ Prüft „Tagesgrenze“
        minutes+=elapsed;if(elapsed>0)mornings++;  // ↳ Ergänzt minutes um elapsed
        costs+=v.F.Log.Cost;  // ↳ Ergänzt costs um v.F.Log.Cost
        var end=v.Finish();Check(end.Ok,end.Message);  // ↳ Initialisiert end mit v.Finish()
        Check(v.F.Money==400+sales-costs,"Geldbilanz");  // ↳ Prüft „Geldbilanz“
        var stock=ponds.Select(id=>v.PoolAt(id)!).ToArray();  // ↳ Initialisiert stock mit ein Array aus ponds.Select(id=>v.PoolAt(id)!)
        int born=stock.Sum(p=>p.Carp.Born+p.Tench.Born);  // ↳ Initialisiert born mit die Summe für stock
        int died=stock.Sum(p=>p.Carp.Died+p.Tench.Died);  // ↳ Zählt die Fische, die bei Sauerstoffmangel verendet sind (BP-047.10)
        Check(stock.Sum(p=>p.Total)+sold+v.S.Spoiled+v.Stock+died==4+born,"Mengenbilanz");  // ↳ Prüft „Mengenbilanz“ mit verendeten Fischen als eigenem Abgang
        if(day%28==0){  // ↳ Führt den Zweig aus, wenn day%28==0
            var bytes=ValleyStore.Encode(v);  // ↳ Initialisiert bytes mit ValleyStore.Encode(v)
            v=ValleyStore.Decode(bytes);loads++;  // ↳ Setzt v auf ValleyStore.Decode(bytes)
            Check(ValleyStore.Encode(v).SequenceEqual(bytes),"Zweiter Speicherdurchlauf");  // ↳ Prüft „Zweiter Speicherdurchlauf“
        }  // ↳ Ende von Bedingung day%28==0
    }  // ↳ Ende von Zählschleife
    Check(sold>0&&carp+tench==sold,"Absatz");  // ↳ Prüft „Absatz“
    Console.WriteLine(JsonSerializer.Serialize(new{seed,layout,years,days,sold,carp,tench,clean,loads,mornings,  // ↳ Gibt JsonSerializer.Serialize… aus
        spoiled=v.S.Spoiled,died=ponds.Sum(id=>v.PoolAt(id)!.Carp.Died+v.PoolAt(id)!.Tench.Died),costs,sales,cash=v.F.Money,minutes=Math.Round(minutes,1),metres=Math.Round(v.S.Distance,1),  // ↳ Ergänzt die Argumente von JsonSerializer.Serialize, darunter die verendeten Fische
        sha256=Convert.ToHexString(SHA256.HashData(ValleyStore.Encode(v))),elapsedMs=watch.ElapsedMilliseconds}));  // ↳ Ergänzt die Argumente von JsonSerializer.Serialize
}  // ↳ Ende von Schleife über new[]{"mixed","mixed-reeds"…
