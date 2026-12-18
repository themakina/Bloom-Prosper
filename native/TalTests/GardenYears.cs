using Bloom;  // ↳ Importiert Bloom
using Tal;  // ↳ Importiert Tal
using System.Diagnostics;  // ↳ Importiert System.Diagnostics
using System.Text.Json;  // ↳ Importiert System.Text.Json

internal static class GardenYears  // ↳ Definiert die Klasse GardenYears
{  // ↳ Beginn von GardenYears
    internal static void Run(int years){  // ↳ Definiert die Aktion Run
        if(years is <1 or >1000)throw new ArgumentOutOfRangeException(nameof(years));  // ↳ Lehnt die Eingabe mit ArgumentOutOfRangeException ab, falls years is <1 or >1000
        foreach(string crop in Valley.Atlas.Profiles.Values.Where(p=>p.Added).Select(p=>p.Key).Append("wechsel")){  // ↳ Verarbeitet jedes crop aus Valley.Atlas.Profiles.Values.Where(p=>p…
            var timer=Stopwatch.StartNew();  // ↳ Initialisiert timer mit Stopwatch.StartNew()
            var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
            var pos=new Cell(0,0);  // ↳ Initialisiert pos mit ein neues Objekt vom Typ Cell
            void Assert(bool ok,string what){  // ↳ Definiert die lokale Funktion Assert
                if(!ok)throw new InvalidOperationException($"{crop} Tag {v.F.Day} · {what}");  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls !ok
            }  // ↳ Ende von Assert
            void Work(Result r){  // ↳ Definiert die lokale Funktion Work
                Assert(r.Ok,r.Message);  // ↳ Prüft r.Ok
                int guard=0;  // ↳ Initialisiert guard mit 0
                while(v.Busy){Assert(++guard<500,"Weg");v.Advance(.4);}  // ↳ Wiederholt den Block, solange v.Busy
            }  // ↳ Ende von Work
            Work(v.Order("hoe",pos));  // ↳ Ruft Work mit v.Order("hoe",pos) auf
            decimal expenses=0,sales=0;  // ↳ Legt expenses, sales vom Typ decimal an
            int units=0,loads=0,cycles=0,barren=0,compost=0,passed=0;  // ↳ Legt units, loads, cycles, barren, compost, passed vom Typ int an
            int days=56*years;  // ↳ Initialisiert days mit 56*years
            string[] plan=["spinach","pea","basil","beet","chive","bean","zucchini","chard","kohlrabi","kale"];  // ↳ Initialisiert plan mit ["spinach","pea","basil","beet","chive"…
            while(v.F.Day<=days){  // ↳ Wiederholt den Block, solange v.F.Day<=days
                var bed=v.F.Tiles.Single();  // ↳ Initialisiert bed mit den eindeutigen Treffer aus v.F.Tiles
                if(bed.Ready){Work(v.Order("harvest",pos));cycles++;}  // ↳ Führt den Zweig aus, wenn bed.Ready
                foreach(var lot in v.S.Lots.ToArray()){  // ↳ Verarbeitet jedes lot aus v.S.Lots.ToArray()
                    var t=v.Offer(v.Market.Id,lot.K,lot.Q,lot.N);  // ↳ Initialisiert t mit v.Offer(v.Market.Id,lot.K,lot.Q,lot.N)
                    if(t==null)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls t==null
                    Work(v.Ship(t));units+=t.Units;sales+=t.Price;  // ↳ Ruft Work mit v.Ship(t) auf
                }  // ↳ Ende von Schleife über v.S.Lots.ToArray()
                string key=crop=="wechsel"?plan[passed%plan.Length]:crop;  // ↳ Initialisiert key mit je nach crop=="wechsel" entweder plan[passed%plan… oder crop
                if(bed.Crop==""&&v.F.Money>=v.Game.Cost(key)){  // ↳ Führt den Zweig aus, wenn bed.Crop==""&&v.F.Money>=v.Game.Cost(key…
                    expenses+=v.Game.Cost(key);  // ↳ Ergänzt expenses um v.Game.Cost(key)
                    Work(v.Buy(key));Work(v.Order("sow",pos,key));passed++;  // ↳ Ruft Work mit v.Buy(key) auf
                }  // ↳ Ende von Bedingung bed.Crop==""&&v.F.Money>=v.Game…
                if(bed.Crop!=""){  // ↳ Führt den Zweig aus, wenn bed.Crop!=""
                    if(bed.Weed)Work(v.Order("weed",pos));  // ↳ Ruft Work mit v.Order("weed",pos) auf, falls bed.Weed
                    if(!bed.Feed&&Math.Min(bed.Soil.N,Math.Min(bed.Soil.P,bed.Soil.K))<14&&v.F.Money>=v.Game.Cost("compost")+v.Game.Cost(key)){  // ↳ Führt den Zweig aus, wenn !bed.Feed&&Math.Min(bed.Soil.N,Math.Min…
                        expenses+=v.Game.Cost("compost");compost++;  // ↳ Ergänzt expenses um v.Game.Cost("compost")
                        Work(v.Buy("compost"));Work(v.Order("feed",pos));  // ↳ Ruft Work mit v.Buy("compost") auf
                    }  // ↳ Ende von Bedingung !bed.Feed&&Math.Min(bed.Soil.N…
                    if(!v.Game.Wet(bed))Work(v.Order("water",pos));  // ↳ Ruft Work mit v.Order("water",pos) auf, falls !v.Game.Wet(bed)
                }else barren++;  // ↳ Ende von Bedingung bed.Crop!=""
                int day=v.F.Day;  // ↳ Initialisiert day mit v.F.Day
                Assert(v.Finish().Ok&&v.F.Day==day+1,"Zeit");  // ↳ Prüft „Zeit“
                Assert(v.F.Money==32+sales-expenses&&v.F.Money>=0&&v.F.Stats["sold"]==units&&  // ↳ Prüft „Bilanz“
                    v.Diary.Picks.Values.Sum(x=>x.Units)==v.Stock+units+v.S.Spoiled&&v.F.Seeds.Values.All(x=>x>=0),"Bilanz");  // ↳ Verknüpft die Teilausdrücke mit ==
                if(day%56==0){  // ↳ Führt den Zweig aus, wenn day%56==0
                    var data=ValleyStore.Encode(v);  // ↳ Initialisiert data mit ValleyStore.Encode(v)
                    v=ValleyStore.Decode(data);loads++;  // ↳ Setzt v auf ValleyStore.Decode(data)
                    Assert(data.SequenceEqual(ValleyStore.Encode(v)),"Stand");  // ↳ Prüft „Stand“
                }  // ↳ Ende von Bedingung day%56==0
            }  // ↳ Ende von while-Schleife
            Assert(v.F.Year==years+1&&loads==years&&cycles>0&&barren==0,"Fortschritt");  // ↳ Prüft „Fortschritt“
            Console.WriteLine(JsonSerializer.Serialize(new{crop,years,days,seed=v.S.Seed,passed,cycles,compost,loads,units,expenses,sales,  // ↳ Gibt JsonSerializer.Serialize… aus
                balance=v.F.Money,stored=v.Stock,spoiled=v.S.Spoiled,litres=v.S.Water.Total,elapsedMs=timer.ElapsedMilliseconds}));  // ↳ Ergänzt die Argumente von JsonSerializer.Serialize
        }  // ↳ Ende von Schleife über Valley.Atlas.Profiles.Values…
    }  // ↳ Ende von Run
}  // ↳ Ende von GardenYears
