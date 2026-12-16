using Bloom;
namespace Tal;

public static class PlayTests
{
    // All inputs come from the normal start, trade, the well or rain.
    // The row farm works alone. The corner farm rotates crops and pays for a helper.
    public static void Run()
    {
        ReapBeforeWeeding();
        uint[] seeds = [1, 263, 9331, 182971, 2357189, 4294967295];
        foreach (bool mixed in new[] { false, true })
        {
            var runs = seeds.Select(seed => Play(seed,mixed)).ToArray();
            Console.WriteLine($"OK {(mixed ? "Eckgarten" : "Reihenbeete")} · {runs.Length} Höfe × {Days} Tage · " +
                $"Stand bis Tag {runs.Max(r=>r.Stand)} · Station bis Tag {runs.Max(r=>r.Pump)} · Zukauf bis Tag {runs.Max(r=>r.Land)} · " +
                $"{runs.Sum(r=>r.Sold)} Stück · {runs.Sum(r=>r.Staff)} bezahlte Marktwege · {runs.Sum(r=>r.Pumped)} l automatisch");
        }
    }

    // With this seed the first radish is both mature and weedy on day three.
    // A queued weed pass after harvest used to fall through to legacy hand watering.
    static void ReapBeforeWeeding()
    {
        var v = Valley.Create(12);
        Cell p = new(0,0);
        void Do(Result r)
        {
            if (!r.Ok) throw new InvalidOperationException("Pflegereihenfolge · " + r.Message);
            v.Advance(100);
        }
        Do(v.Order("hoe",p));
        Do(v.Order("sow",p,"radish"));
        Do(v.Order("water",p));
        Do(v.Finish());
        Do(v.Finish());
        var b = v.F.Tiles.Single();
        if (!b.Ready || !b.Weed || v.F.Weather=="rain" || !v.Order("harvest",p).Ok)
            throw new InvalidOperationException("Reproduktion · reifes Beet mit Unkraut fehlt");
        decimal spent = v.S.Water.Total;int moisture = v.Game.Moisture(b);
        var weed = v.Order("weed",p);
        v.Advance(100);
        if (weed.Ok || v.Busy || b.Weed || b.Crop!="" || v.Stock!=1 || b.Water ||
            v.Game.Moisture(b)!=moisture || v.S.Water.Total!=spent)
            throw new InvalidOperationException("Veralteter Pflegeauftrag nach der Ernte");
    }

    const int Days = 42;
    readonly record struct Summary(int Stand, int Pump, int Land, int Sold, int Staff, decimal Pumped);

    static Summary Play(uint seed, bool mixed)
    {
        var v = Valley.Create(seed, mixed ? "Karl" : "Mara", mixed);
        var f = v.F;
        var water = v.S.Water;
        decimal income = 0;decimal expense = 0;int harvested = 0, sold = 0, staff = 0, direct = 0, village = 0;
        int standDay = 0, pumpDay = 0, landDay = 0, expandedYield = 0;decimal source = water.Well;
        Site? stand = null;
        Cell? expansion = null;
        Cell station = mixed ? new(-6,1) : new(-3,4);
        Cell stall = mixed ? new(1,5) : new(5,1);
        void Check(bool ok,string detail)
        {
            if (!ok) throw new InvalidOperationException($"Spielablauf · Seed {seed} · {(mixed?"Eckgarten":"Reihe")} · Tag {f.Day} · {detail} · {v.Message}");
        }
        void Do(Result r) => Check(r.Ok,r.Message);
        void Balance()
        {
            Check(f.Money >= 0 && f.Money == 32 + income - expense, "Kassenabweichung");
            Check(f.Bag.Values.Concat(f.House.Values).All(row => row.All(n => n >= 0)) &&
                f.Seeds.Values.All(n => n >= 0) && v.Buyers.All(b => b.Wallet >= 0), "negativer Bestand");
            Check(v.Stock == harvested - sold && v.Stock == v.S.Lots.Sum(l => l.N) &&
                f.Stats["sold"] == sold && v.S.Spoiled == 0, "fehlende oder doppelte Ware");
            foreach (var group in v.S.Lots.GroupBy(l => (l.K,l.Q)))
                Check(f.Stock(group.Key.K,group.Key.Q)==group.Sum(l => l.N), "falsche Charge");
            water.Validate();
            Check(source == water.Well + water.Can + water.Reserve + water.Total, "Wasserbilanz");
            EnterpriseTests.Audit(v);
        }
        void Charge(Result r,decimal price)
        {
            Do(r);
            expense += price;
            Balance();
        }
        void Tick()
        {
            const double seconds = .2;
            var a = v.Player;
            double x = a.X, z = a.Z, metres = a.Metres;
            var from = a.At;
            v.Advance(seconds);
            double distance = Math.Sqrt((x-a.X)*(x-a.X)+(z-a.Z)*(z-a.Z));
            // At most one boundary can be crossed in 0.2 s. Bound the exact segment
            // by the two destinations, independently of the routing implementation.
            double Limit(Cell c)=>v.At(c) switch { {Pavers:true}=>2.85, {Kind:"path"}=>2.45, _=>1.50 };
            var speed=Math.Max(Limit(a.At),a.Next is Cell toward?Limit(toward):0);
            if (distance > a.Metres - metres + 1e-7 || a.Metres - metres > seconds*speed + 1e-7 ||
                Math.Abs(a.Metres - v.S.Distance) > 1e-7 || (from != a.At && !v.Map.Edge(from,a.At)))
                Check(false, "Sprung auf dem Weg");
            foreach (var actor in v.S.People)
                if (!v.Map.Free(actor.At) || actor.Next is Cell next && !v.Map.Edge(actor.At,next))
                    Check(false, "Kollision von " + actor.Name);
        }
        void Drain()
        {
            int steps = 0;
            while (v.Busy || v.Player.Next != null || v.Helper.Next != null)
            {
                Tick();
                Check(++steps < 4000, "Auftrag hängt");
            }
        }
        void Supply(string k)
        {
            if (f.Seeds[k] == 0) Charge(v.Buy(k),v.Game.Cost(k));
        }
        void Sell(string k,int q)
        {
            bool hire = mixed && stand != null && staff == 0 && f.Money >= 50;
            if (hire)
            {
                Charge(v.Hire(),18);
                Check(!v.Hire().Ok && v.Shift, "doppelte Hilfskraft");
            }
            int destination = stand?.Id ?? v.Market.Id;
            var t = v.Offer(destination,k,q,99,hire);
            if (t == null) throw new InvalidOperationException($"Kein Angebot · {seed} · Tag {f.Day} · {k}/{q}");
            decimal price = v.Game.Value(k,q,t.Units);
            Check(t.Price == price + (stand==null?0:decimal.Round(price/10,2,MidpointRounding.AwayFromZero)) && t.Units == Math.Min(v.LoadLimit,f.Stock(k,q)), "Angebot");
            decimal cash = f.Money; int quantity = v.Stock;
            var customer = v.S.People[t.Buyer];
            decimal wallet = customer.Wallet; int visits = customer.Visits;
            if (village == 0)
            {
                Do(v.Ship(t));
                Tick();
                v.Cancel();
                Drain();
                Check(!v.Selling && v.Reserved == 0 && wallet == customer.Wallet && visits == customer.Visits, "Abbruch");
                Balance();
                t = v.Offer(destination,k,q,99)!;
                customer = v.S.People[t.Buyer];wallet = customer.Wallet;visits = customer.Visits;
            }
            var seller=hire?v.Helper:v.Player;
            double started=f.Played,travel=seller.Metres;
            Do(v.Ship(t));
            Check(v.Reserved==t.Units && !v.Ship(t).Ok && !v.Finish().Ok, "Doppelauftrag oder Tageswechsel");
            Tick();
            Check(customer.Wallet==wallet && v.Stock==quantity && f.Money==cash, "vorzeitige Buchung");
            Drain();
            Check(customer.Wallet==wallet-t.Price && customer.Visits==visits+1 && v.Reserved==0 &&
                v.Stock==quantity-t.Units && f.Money==cash+t.Price, "Übergabe");
            // A 0.2 s observation window and two 0.05 s arrival ticks bound the timing error.
            double lag=(f.Played-started)*Valley.ClockRate-t.Minutes;
            Check(Math.Abs((seller.Metres-travel)-t.Metres)<1e-6 && lag>=-.11 && lag<=.61,
                "Falsche Entfernung oder Übergabezeit");
            income += t.Price;
            sold += t.Units;
            if (hire) { staff++; Check(v.S.Trips==1,"Marktweg"); }
            if (stand==null) village++; else direct++;
            Balance();
        }
        Check(!v.Busy && !v.Shift && v.Stock==0 && f.Tiles.Count==0 && f.Seeds.Values.Sum()==6 &&
            f.Up.Values.All(x=>x==0) && v.S.Sites.Where(s=>s.Owner==0).Select(s=>s.Kind).Order().SequenceEqual(new[]{"hut","well"}), "Handstart");
        Check(!v.Build("stand",stall).Ok && !v.Buy("radish",99).Ok && !v.Order("hoe",v.Market.At).Ok, "Startbeschränkung");
        var parcel = v.S.Land.Where(p=>p.Owner==-1 && v.Adjacent(p)).OrderBy(p=>p.Price).First();
        Check(!v.BuyLand(parcel.Key).Ok,"Land zu früh");
        Balance();
        for (int day = 1; day <= Days; day++)
        {
            decimal earn = income;decimal spend = expense;
            if (day==1)
            {
                if (mixed)
                    foreach (var p in new Cell[]{new(-8,-1),new(-6,-1),new(-4,-1),new(-8,1),new(-8,3),new(-4,3)}) Do(v.Order("hoe",p));
                else Do(v.Area("hoe",new(-8,1),new(2,1)));
                Check(v.Player.Jobs.Count==6 && !v.Order("hoe",new(-8,1)).Ok,"Beetplanung");
                Drain();
                Check(f.Tiles.Count==6 && f.Stats["dug"]==6,"Beete fehlen");
            }
            foreach (var b in f.Tiles.Where(b=>b.Ready))
            {
                var place=v.By(b.Id)!;
                Do(v.Order("harvest",place.At));
                int units=Data.Book.Goods[b.Crop].Yield;
                harvested+=units;
                if (place.At==expansion) expandedYield+=units;
            }
            Drain();
            Balance();
            while (v.S.Lots.FirstOrDefault() is {} lot) Sell(lot.K,lot.Q);
            Check(v.Stock==0,"Restbestand");
            if (stand==null && f.Money>=Spec.All["stand"].Price+50)
            {
                Charge(v.Build("stand",stall,mixed?2:1),Spec.All["stand"].Price);
                stand=v.At(stall)!;
                standDay=day;
                Check(!v.Build("stand",stall).Ok, "Doppelbau");
            }
            if (stand!=null && direct>0 && v.Pump==null && f.Money>=Spec.All["pump"].Price+50)
            {
                Charge(v.Build("pump",station),Spec.All["pump"].Price);
                pumpDay=day;
            }
            if (v.Pump!=null && water.Pumped>0 && expansion==null && f.Money>=parcel.Price+50)
            {
                var field=new Cell(parcel.Key.X*24,parcel.Key.Z*24);
                Check(!v.Order("hoe",field).Ok,"fremde Parzelle");
                Charge(v.BuyLand(parcel.Key),parcel.Price);
                Check(v.Land(field)?.Owner==0 && !v.BuyLand(parcel.Key).Ok && v.At(field)==null,"Erweiterung");
                Do(v.Order("hoe",field));
                Drain();
                Check(v.At(field)?.Kind=="bed","Beet auf Zukauf");
                expansion=field;landDay=day;
            }
            int initialRadishes=f.Seeds["radish"];
            foreach (var b in f.Tiles)
            {
                var site=v.By(b.Id)!;
                if (b.Weed) Do(v.Order("weed",site.At));
                if (b.Crop!="") continue;
                string seedType = mixed && (b.Last=="radish" || day==1 && initialRadishes--<=0) ? "carrot" : "radish";
                Supply(seedType);
                Do(v.Order("sow",site.At,seedType));
                Drain();
                Check(b.Crop==seedType,"Aussaat");
            }
            Drain();
            var dry=f.Tiles.Where(b=>!v.Game.Wet(b)).ToArray();
            if (v.Pump!=null && dry.Length>0 && v.S.Water.Reserve<30)
            {
                for (int attempt=0; water.Reserve<30; attempt++)
                {
                    Check(attempt<3, "Tonne nicht gefüllt");
                    if (water.Can<water.LitresPerCan) Do(v.Order("fill",v.Well.At));
                    Do(v.Order("store",station));
                    Drain();
                    Check(water.Reserve>=30 || water.Well>0, "Tonne");
                }
            }
            foreach (var b in dry)
            {
                var place=v.By(b.Id)!;
                if (v.Pump==null || Valley.Range(place,v.Pump)>6) Do(v.Order("water",place.At));
            }
            Drain();
            Balance();
            decimal unused=water.Well,oldBarrel=water.Reserve,oldPumped=water.Pumped;
            Check(f.Minutes<1439 && f.Log.Gain==income-earn && f.Log.Cost==expense-spend,"Tagesbuch");
            Do(v.Finish());
            source+=water.WellCapacity-unused;
            if (v.Pump!=null && f.Weather=="rain")
                source+=Math.Min(water.TankCapacity-oldBarrel+(water.Pumped-oldPumped),water.RainCollection);
            var report=f.Reports[^1];
            Check(report.Plus==income-earn && report.Minus==expense-spend && report.Money==f.Money &&
                f.Day==day+1 && report.Log.Grown==f.Tiles.Count,"Wachstum und Bilanz");
            Balance();
        }
        Check(standDay>0 && pumpDay>standDay && landDay>pumpDay && expandedYield>0 && water.Pumped>0 &&
            village>0 && direct>0 && staff==(mixed?1:0) && v.S.Distance>0, $"Fortschritt {standDay} {pumpDay} {landDay} {expandedYield} {water.Pumped} {village} {direct} {staff}");
        return new(standDay,pumpDay,landDay,sold,staff,water.Pumped);
    }
}
