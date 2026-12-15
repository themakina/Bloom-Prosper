using System.Diagnostics;
using System.Text.Json;
using System.Security.Cryptography;
using Bloom;
using Tal;

// A load probe for the actual planning API, independent of render speed.
// Only arrivals and starting capital are synthetic. We buy and install every
// shed normally, then reload a validated world before timing it.
if(args.Length!=1||!int.TryParse(args[0],out int rounds)||rounds<10||rounds>10000)
    throw new ArgumentException("Bitte 10 bis 10000 Durchläufe angeben.");
foreach(var (seed,units) in new (uint,int)[]{(263,6),(739632888,48),(754,160),(105,360)}){
    var v=Valley.Create(seed);
    v.F.Money=25000m;
    if(!v.Build("stand",new(0,5)).Ok)throw new InvalidOperationException("Hofstand");
    int stall=v.At(new(0,5))!.Id;
    if(units>6&&!v.Upgrade().Ok)throw new InvalidOperationException("Tragekorb");
    int rooms=0;
    for(int z=-11;z<11&&v.F.Free(false)<units;z++){
        for(int x=-11;x<10&&v.F.Free(false)<units;x++){
            if(!v.Build("shed",new(x,z)).Ok)continue;
            var b=v.At(new(x,z))!;
            if(!v.Install(b.Id).Ok||!v.ConfigureCold(b.Id,2,200).Ok)throw new InvalidOperationException("Kühlraum");
            rooms++;
        }
    }
    if(v.F.Free(false)<units)throw new InvalidOperationException("Keine Lagerplätze für "+units);
    for(int i=0;i<112;i++)if(!v.Finish().Ok)throw new InvalidOperationException("Tagesabschluss");
    string[] products=["apple","berry","radish","egg","tomato","carp"];
    for(int j=0;j<units;j++){
        string k=products[j%products.Length];
        v.F.House[k][1]++;
        v.S.Lots.Add(new(v.F.Next++,k,1,1,v.F.Day,v.F.Day+Valley.ShelfLife(k)-1));
    }
    var initial=ValleyStore.Encode(v);
    v=ValleyStore.Decode(initial);
    var signature=Convert.ToHexString(SHA256.HashData(initial));
    int limit=v.TransportLimit(false);
    var chart=v.PlanFreight(new(0,Valley.Village,limit));
    if(!chart.CanStart)throw new Exception(chart.Reason);
    // We time fresh queries, not a cached HUD repaint. Deterministic responses
    // from the warm-up are checked again inside every timed loop.
    foreach(var type in new[]{"Runde","Gebote","Preisvergleich","Kassenvergleich","Nacht","Speichern","Laden"}){
        int Probe(int n){
            switch(type){
                case "Runde":{
                    var shipment=v.PlanFreight(new(0,Valley.Village,limit,Revenue:n%2==0,Fastest:n%4<2));
                    if(!shipment.CanStart)throw new Exception(shipment.Reason);
                    return decimal.ToInt32(shipment.Value*100)+shipment.Legs.Count;
                }
                case "Preisvergleich":{
                    decimal asking=(n%4) switch{0=>0,1=>.99m,2=>3.50m,_=>12.75m};
                    int result=0;
                    var market=v.Offer(v.Market.Id,"apple",1,1,false);
                    void Collect(Trade? deal){
                        if(deal!=null)result=unchecked(result*17+decimal.ToInt32(deal.Price*100)+deal.Buyer*31+
                            (int)Math.Round(deal.Minutes*100)+(int)Math.Round(deal.Metres*100));
                    }
                    Collect(market);
#if PREVIOUS_STAND
                    // Exact earlier menu sequence. Only compiled for a separate comparison checkout.
                    _=asking==0?v.Offer(stall,"apple",1,1,false):v.StandOffer(stall,"apple",1,1,false,asking);
                    foreach(var bid in v.Bids(stall,"apple",1,1,asking))
                        Collect(v.PersonalOffer(stall,"apple",1,1,false,asking==0?bid.Limit:asking,bid.Person));
#else
                    var sheet=v.CompareStand(stall,"apple",1,1,false,asking);
                    foreach(var bid in sheet.Bids)Collect(sheet.Deals.GetValueOrDefault(bid.Person));
#endif
                    return result;
                }
                case "Gebote":return v.Bids(stall,"apple",1,1,3.50m+n%4).Count(b=>b.Accepts);
                case "Kassenvergleich":return v.Review(n%2==0?56:28).Days.Length;
                case "Nacht":return v.ForecastNight().Loss;
                case "Speichern":return ValleyStore.Encode(v).Length;
                default:return ValleyStore.Decode(initial).Stock;
            }
        }
        var samples=new long[rounds];
        int[] expected=Enumerable.Range(0,4).Select(Probe).ToArray();
        for(int i=0;i<12;i++)if(Probe(i)!=expected[i%4])throw new Exception("Instabile Vorschau");
        long before=GC.GetAllocatedBytesForCurrentThread();
        for(int j=0;j<rounds;j++){
            long begin=Stopwatch.GetTimestamp();
            int value=Probe(j);
            samples[j]=Stopwatch.GetTimestamp()-begin;
            if(value!=expected[j%4])throw new Exception("Abweichung "+type);
        }
        long perCall=(GC.GetAllocatedBytesForCurrentThread()-before)/rounds;
        Array.Sort(samples);
        if(!initial.SequenceEqual(ValleyStore.Encode(v)))throw new Exception("Vorschau bucht "+type);
        double micro(long value)=>Math.Round(value*1000000.0/Stopwatch.Frequency,2);
        Console.WriteLine(JsonSerializer.Serialize(new{seed,units,rooms,type,rounds,limit,addresses=chart.Legs.Count-1,stock=v.Stock,
            bytes=initial.Length,signature,p50us=micro(samples[(rounds-1)/2]),p95us=micro(samples[(int)Math.Ceiling(rounds*.95)-1]),
            p99us=micro(samples[(int)Math.Ceiling(rounds*.99)-1]),allocatedPerCall=perCall,expected}));
    }
}
