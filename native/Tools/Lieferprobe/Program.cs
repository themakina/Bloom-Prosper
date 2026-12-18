using System.Diagnostics;  // ↳ Importiert System.Diagnostics
using System.Text.Json;  // ↳ Importiert System.Text.Json
using System.Security.Cryptography;  // ↳ Importiert System.Security.Cryptography
using Bloom;  // ↳ Importiert Bloom
using Tal;  // ↳ Importiert Tal

// A load probe for the actual planning API, independent of render speed.
// Only arrivals and starting capital are synthetic. We buy and install every
// shed normally, then reload a validated world before timing it.
if(args.Length!=1||!int.TryParse(args[0],out int rounds)||rounds<10||rounds>10000)  // ↳ Lehnt die Eingabe mit ArgumentException ab, falls args.Length!=1||!int.TryParse(args[0]…
    throw new ArgumentException("Bitte 10 bis 10000 Durchläufe angeben.");  // ↳ Lehnt die Eingabe mit ArgumentException ab
foreach(var (seed,units) in new (uint,int)[]{(263,6),(739632888,48),(754,160),(105,360)}){  // ↳ Setzt den Ausdruck fort
    var v=Valley.Create(seed);  // ↳ Initialisiert v mit Valley.Create(seed)
    v.F.Money=25000m;  // ↳ Setzt v.F.Money auf 25000m
    if(!v.Build("stand",new(0,5)).Ok)throw new InvalidOperationException("Hofstand");  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls !v.Build("stand",new(0,5)).Ok
    int stall=v.At(new(0,5))!.Id;  // ↳ Initialisiert stall mit v.At(new(0,5))!.Id
    if(units>6&&!v.Upgrade().Ok)throw new InvalidOperationException("Tragekorb");  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls units>6&&!v.Upgrade().Ok
    int rooms=0;  // ↳ Initialisiert rooms mit 0
    for(int z=-11;z<11&&v.F.Free(false)<units;z++){  // ↳ Wiederholt den Schritt, solange z<11&&v.F.Free(false)<units
        for(int x=-11;x<10&&v.F.Free(false)<units;x++){  // ↳ Wiederholt den Schritt, solange x<10&&v.F.Free(false)<units
            if(!v.Build("shed",new(x,z)).Ok)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !v.Build("shed",new(x,z)).Ok
            var b=v.At(new(x,z))!;  // ↳ Initialisiert b mit v.At(new(x,z))!
            if(!v.Install(b.Id).Ok||!v.ConfigureCold(b.Id,2,200).Ok)throw new InvalidOperationException("Kühlraum");  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls !v.Install(b.Id).Ok||!v.ConfigureCold(b…
            rooms++;  // ↳ Erhöht rooms um eins
        }  // ↳ Ende von Zählschleife
    }  // ↳ Ende von Zählschleife
    if(v.F.Free(false)<units)throw new InvalidOperationException("Keine Lagerplätze für "+units);  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls v.F.Free(false)<units
    for(int i=0;i<112;i++)if(!v.Finish().Ok)throw new InvalidOperationException("Tagesabschluss");  // ↳ Wiederholt den Schritt, solange i<112
    string[] products=["apple","berry","radish","egg","tomato","carp"];  // ↳ Initialisiert products mit ["apple","berry","radish","egg","tomato"…
    for(int j=0;j<units;j++){  // ↳ Wiederholt den Schritt, solange j<units
        string k=products[j%products.Length];  // ↳ Initialisiert k mit products[j%products.Length]
        v.F.House[k][1]++;  // ↳ Erhöht v.F.House[k][1] um eins
        v.S.Lots.Add(new(v.F.Next++,k,1,1,v.F.Day,v.F.Day+Valley.ShelfLife(k)-1));  // ↳ Ergänzt new(v.F.Next++,k,1,1,v.F.Day,v.F… in v.S.Lots
    }  // ↳ Ende von Zählschleife
    var initial=ValleyStore.Encode(v);  // ↳ Initialisiert initial mit ValleyStore.Encode(v)
    v=ValleyStore.Decode(initial);  // ↳ Setzt v auf ValleyStore.Decode(initial)
    var signature=Convert.ToHexString(SHA256.HashData(initial));  // ↳ Initialisiert signature mit Convert.ToHexString(SHA256.HashData…
    int limit=v.TransportLimit(false);  // ↳ Initialisiert limit mit v.TransportLimit(false)
    var chart=v.PlanFreight(new(0,Valley.Village,limit));  // ↳ Initialisiert chart mit v.PlanFreight(new(0,Valley.Village,limit))
    if(!chart.CanStart)throw new Exception(chart.Reason);  // ↳ Lehnt die Eingabe mit Exception ab, falls !chart.CanStart
    // We time fresh queries, not a cached HUD repaint. Deterministic responses
    // from the warm-up are checked again inside every timed loop.
    foreach(var type in new[]{"Runde","Gebote","Preisvergleich","Kassenvergleich","Nacht","Speichern","Laden"}){  // ↳ Verarbeitet jedes type aus new[]{"Runde","Gebote","Preisvergleich"…
        int Probe(int n){  // ↳ Definiert die lokale Funktion Probe
            switch(type){  // ↳ Wählt den Fall für type
                case "Runde":{  // ↳ Behandelt den Wert "Runde"
                    var shipment=v.PlanFreight(new(0,Valley.Village,limit,Revenue:n%2==0,Fastest:n%4<2));  // ↳ Initialisiert shipment mit v.PlanFreight(new(0,Valley.Village,limit…
                    if(!shipment.CanStart)throw new Exception(shipment.Reason);  // ↳ Lehnt die Eingabe mit Exception ab, falls !shipment.CanStart
                    return decimal.ToInt32(shipment.Value*100)+shipment.Legs.Count;  // ↳ Liefert decimal.ToInt32(shipment.Value*100)…
                }  // ↳ Ende von Fallunterscheidung für type
                case "Preisvergleich":{  // ↳ Behandelt den Wert "Preisvergleich"
                    decimal asking=(n%4) switch{0=>0,1=>.99m,2=>3.50m,_=>12.75m};  // ↳ Initialisiert asking mit den passenden Fall für (n%4)
                    int result=0;  // ↳ Initialisiert result mit 0
                    var market=v.Offer(v.Market.Id,"apple",1,1,false);  // ↳ Initialisiert market mit v.Offer(v.Market.Id,"apple",1,1,false)
                    void Collect(Trade? deal){  // ↳ Definiert die lokale Funktion Collect
                        if(deal!=null)result=unchecked(result*17+decimal.ToInt32(deal.Price*100)+deal.Buyer*31+  // ↳ Setzt result auf unchecked(result*17+decimal.ToInt32(deal…, falls deal!=null
                            (int)Math.Round(deal.Minutes*100)+(int)Math.Round(deal.Metres*100));  // ↳ Vervollständigt die Zuweisung an result
                    }  // ↳ Ende von Collect
                    Collect(market);  // ↳ Ruft Collect mit market auf
#if PREVIOUS_STAND
                    // Exact earlier menu sequence. Only compiled for a separate comparison checkout.
                    _=asking==0?v.Offer(stall,"apple",1,1,false):v.StandOffer(stall,"apple",1,1,false,asking);
                    foreach(var bid in v.Bids(stall,"apple",1,1,asking))
                        Collect(v.PersonalOffer(stall,"apple",1,1,false,asking==0?bid.Limit:asking,bid.Person));
#else
                    var sheet=v.CompareStand(stall,"apple",1,1,false,asking);  // ↳ Initialisiert sheet mit v.CompareStand(stall,"apple",1,1,false…
                    foreach(var bid in sheet.Bids)Collect(sheet.Deals.GetValueOrDefault(bid.Person));  // ↳ Verarbeitet jedes bid aus sheet.Bids
#endif
                    return result;  // ↳ Liefert result
                }  // ↳ Ende von Fallunterscheidung für type
                case "Gebote":return v.Bids(stall,"apple",1,1,3.50m+n%4).Count(b=>b.Accepts);  // ↳ Behandelt den Wert "Gebote"
                case "Kassenvergleich":return v.Review(n%2==0?56:28).Days.Length;  // ↳ Behandelt den Wert "Kassenvergleich"
                case "Nacht":return v.ForecastNight().Loss;  // ↳ Behandelt den Wert "Nacht"
                case "Speichern":return ValleyStore.Encode(v).Length;  // ↳ Behandelt den Wert "Speichern"
                default:return ValleyStore.Decode(initial).Stock;  // ↳ Behandelt alle übrigen Werte
            }  // ↳ Ende von Fallunterscheidung für type
        }  // ↳ Ende von Probe
        var samples=new long[rounds];  // ↳ Initialisiert samples mit new long[rounds]
        int[] expected=Enumerable.Range(0,4).Select(Probe).ToArray();  // ↳ Initialisiert expected mit ein Array aus Enumerable.Range(0,4).Select(Probe)
        for(int i=0;i<12;i++)if(Probe(i)!=expected[i%4])throw new Exception("Instabile Vorschau");  // ↳ Wiederholt den Schritt, solange i<12
        long before=GC.GetAllocatedBytesForCurrentThread();  // ↳ Initialisiert before mit GC.GetAllocatedBytesForCurrentThread()
        for(int j=0;j<rounds;j++){  // ↳ Wiederholt den Schritt, solange j<rounds
            long begin=Stopwatch.GetTimestamp();  // ↳ Initialisiert begin mit Stopwatch.GetTimestamp()
            int value=Probe(j);  // ↳ Initialisiert value mit Probe(j)
            samples[j]=Stopwatch.GetTimestamp()-begin;  // ↳ Setzt samples[j] auf Stopwatch.GetTimestamp()-begin
            if(value!=expected[j%4])throw new Exception("Abweichung "+type);  // ↳ Lehnt die Eingabe mit Exception ab, falls value!=expected[j%4]
        }  // ↳ Ende von Zählschleife
        long perCall=(GC.GetAllocatedBytesForCurrentThread()-before)/rounds;  // ↳ Initialisiert perCall mit (GC.GetAllocatedBytesForCurrentThread(…
        Array.Sort(samples);  // ↳ Ruft Array.Sort mit samples auf
        if(!initial.SequenceEqual(ValleyStore.Encode(v)))throw new Exception("Vorschau bucht "+type);  // ↳ Lehnt die Eingabe mit Exception ab, falls !initial.SequenceEqual(ValleyStore…
        double micro(long value)=>Math.Round(value*1000000.0/Stopwatch.Frequency,2);  // ↳ Definiert die lokale Funktion micro
        Console.WriteLine(JsonSerializer.Serialize(new{seed,units,rooms,type,rounds,limit,addresses=chart.Legs.Count-1,stock=v.Stock,  // ↳ Gibt JsonSerializer.Serialize… aus
            bytes=initial.Length,signature,p50us=micro(samples[(rounds-1)/2]),p95us=micro(samples[(int)Math.Ceiling(rounds*.95)-1]),  // ↳ Ergänzt die Argumente von JsonSerializer.Serialize
            p99us=micro(samples[(int)Math.Ceiling(rounds*.99)-1]),allocatedPerCall=perCall,expected}));  // ↳ Ergänzt die Argumente von JsonSerializer.Serialize
    }  // ↳ Ende von Schleife über new[]{"Runde","Gebote"…
}  // ↳ Ende des Blocks
