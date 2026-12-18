using System.Text.Json;  // ↳ Importiert System.Text.Json
using Bloom;  // ↳ Importiert Bloom
public static class Parity  // ↳ Definiert die Klasse Parity
{  // ↳ Beginn von Parity
    // Die auf beiden Seiten gleiche Bedienfolge verwendet ausschließlich öffentliche Spielaktionen.
    public static void Run(string file)  // ↳ Definiert die Aktion Run
    {  // ↳ Beginn von Run
        var g=new Game(Profiles.Read(file));  // ↳ Initialisiert g mit ein neues Objekt vom Typ Game
        var json=new JsonSerializerOptions(Data.Json){IgnoreReadOnlyProperties=false};  // ↳ Initialisiert json mit ein neues Objekt vom Typ JsonSerializerOptions
        for(int i=0;i<365;i++){  // ↳ Wiederholt den Schritt, solange i<365
            var s=g.S;  // ↳ Initialisiert s mit g.S
            foreach(var t in s.Tiles.Where(t=>t.Bed)){  // ↳ Verarbeitet jedes t aus s.Tiles.Where(t=>t.Bed)
                if(t.Ready)g.Apply(new("basket",default,t.Id));  // ↳ Ruft g.Apply auf, falls t.Ready
                if(t.Crop==""){  // ↳ Führt den Zweig aus, wenn t.Crop==""
                    string k=s.Seeds.Keys.ElementAt((s.Day+t.Id)%8);  // ↳ Initialisiert k mit s.Seeds.Keys.ElementAt((s.Day+t.Id)%8)
                    if(s.Seeds[k]==0)g.Buy(k,5);  // ↳ Ruft g.Buy auf, falls s.Seeds[k]==0
                    g.Apply(new("seed",default,t.Id,k));  // ↳ Ruft g.Apply auf
                }  // ↳ Ende von Bedingung t.Crop==""
                if(t.Weed&&s.Day%2==1)g.Apply(new("hand",default,t.Id));  // ↳ Ruft g.Apply auf, falls t.Weed&&s.Day%2==1
                if((s.Day+t.Id)%7!=0)g.Apply(new("water",default,t.Id));  // ↳ Ruft g.Apply auf, falls (s.Day+t.Id)%7!=0
                if((s.Day+t.Id)%11==0){  // ↳ Führt den Zweig aus, wenn (s.Day+t.Id)%11==0
                    if(s.Items["compost"]==0)g.Buy("compost",5);  // ↳ Ruft g.Buy auf, falls s.Items["compost"]==0
                    g.Apply(new("compost",default,t.Id));  // ↳ Ruft g.Apply auf
                }  // ↳ Ende von Bedingung (s.Day+t.Id)%11==0
            }  // ↳ Ende von Schleife über s.Tiles.Where(t=>t.Bed)
            if(s.Items["wheat"]==0)g.Buy("wheat",5);  // ↳ Ruft g.Buy auf, falls s.Items["wheat"]==0
            g.Hens("feed");g.Hens("pet");g.Hens("collect");  // ↳ Ruft g.Hens mit "feed" auf
            foreach(var o in s.Orders.ToList())g.Deliver(o.Id);  // ↳ Verarbeitet jedes o aus s.Orders.ToList()
            foreach(string k in s.Bag.Keys)for(int q=0;q<3;q++){  // ↳ Verarbeitet jedes k aus s.Bag.Keys
                int n=s.Stock(k,q);if(n>0)g.Sell(k,q,n);  // ↳ Initialisiert n mit s.Stock(k,q)
            }  // ↳ Ende von Zählschleife
            g.Finish();  // ↳ Ruft g.Finish auf
            if(i%28==0)g=new(Saves.Decode(Saves.Encode(s)));  // ↳ Setzt g auf eine neue Instanz mit (Saves.Decode(Saves.Encode(s))), falls i%28==0
            Console.WriteLine(JsonSerializer.Serialize(new{s.Day,s.Weather,s.Forecast,s.Rng,s.Money,s.Stats,s.Collection,s.Record,s.Items,s.Seeds,s.Orders,s.Kitchen,s.Chickens,s.Bag,s.House,  // ↳ Gibt JsonSerializer.Serialize(new{s… aus
                beds=s.Tiles.Where(t=>t.Bed).Select(t=>new{t.Id,t.Crop,t.Age,t.Round,t.Last,t.Water,t.Feed,t.Care,t.Weed,t.Soil,t.Plan}),  // ↳ Ergänzt die Argumente von JsonSerializer.Serialize
                prices=s.Bag.Keys.Select(k=>g.Price(k)),report=s.Reports.Last().Profit},json));  // ↳ Ergänzt die Argumente von JsonSerializer.Serialize
        }  // ↳ Ende von Zählschleife
    }  // ↳ Ende von Run
}  // ↳ Ende von Parity
