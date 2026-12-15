using System.Text.Json;
using Bloom;
public static class Parity
{
    // Die auf beiden Seiten gleiche Bedienfolge verwendet ausschließlich öffentliche Spielaktionen.
    public static void Run(string file)
    {
        var g=new Game(Profiles.Read(file));
        var json=new JsonSerializerOptions(Data.Json){IgnoreReadOnlyProperties=false};
        for(int i=0;i<365;i++){
            var s=g.S;
            foreach(var t in s.Tiles.Where(t=>t.Bed)){
                if(t.Ready)g.Apply(new("basket",default,t.Id));
                if(t.Crop==""){
                    string k=s.Seeds.Keys.ElementAt((s.Day+t.Id)%8);
                    if(s.Seeds[k]==0)g.Buy(k,5);
                    g.Apply(new("seed",default,t.Id,k));
                }
                if(t.Weed&&s.Day%2==1)g.Apply(new("hand",default,t.Id));
                if((s.Day+t.Id)%7!=0)g.Apply(new("water",default,t.Id));
                if((s.Day+t.Id)%11==0){
                    if(s.Items["compost"]==0)g.Buy("compost",5);
                    g.Apply(new("compost",default,t.Id));
                }
            }
            if(s.Items["wheat"]==0)g.Buy("wheat",5);
            g.Hens("feed");g.Hens("pet");g.Hens("collect");
            foreach(var o in s.Orders.ToList())g.Deliver(o.Id);
            foreach(string k in s.Bag.Keys)for(int q=0;q<3;q++){
                int n=s.Stock(k,q);if(n>0)g.Sell(k,q,n);
            }
            g.Finish();
            if(i%28==0)g=new(Saves.Decode(Saves.Encode(s)));
            Console.WriteLine(JsonSerializer.Serialize(new{s.Day,s.Weather,s.Forecast,s.Rng,s.Money,s.Stats,s.Collection,s.Record,s.Items,s.Seeds,s.Orders,s.Kitchen,s.Chickens,s.Bag,s.House,
                beds=s.Tiles.Where(t=>t.Bed).Select(t=>new{t.Id,t.Crop,t.Age,t.Round,t.Last,t.Water,t.Feed,t.Care,t.Weed,t.Soil,t.Plan}),
                prices=s.Bag.Keys.Select(k=>g.Price(k)),report=s.Reports.Last().Profit},json));
        }
    }
}
