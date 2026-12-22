using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public static class PlayTests  // ↳ Definiert die Klasse PlayTests
{  // ↳ Beginn von PlayTests
    // All inputs come from the normal start, trade, the well or rain.
    // The row farm works alone. The corner farm rotates crops and pays for a helper.
    public static void Run()  // ↳ Definiert die Aktion Run
    {  // ↳ Beginn von Run
        ReapBeforeWeeding();  // ↳ Ruft ReapBeforeWeeding auf
        uint[] seeds = [1, 263, 9331, 182971, 2357189, 4294967295];  // ↳ Initialisiert seeds mit [1, 263, 9331, 182971, 2357189, 4294967295…
        foreach (bool mixed in new[] { false, true })  // ↳ Verarbeitet jedes mixed aus new[] { false, true }
        {  // ↳ Beginn von Schleife über new[] { false, true }
            var runs = seeds.Select(seed => Play(seed,mixed)).ToArray();  // ↳ Initialisiert runs mit ein Array aus seeds.Select(seed => Play(seed,mixed))
            Console.WriteLine($"OK {(mixed ? "Eckgarten" : "Reihenbeete")} · {runs.Length} Höfe × {Days} Tage · " +  // ↳ Gibt $"OK {(mixed ? "Eckgarten" :… aus
                $"Stand bis Tag {runs.Max(r=>r.Stand)} · Station bis Tag {runs.Max(r=>r.Pump)} · Zukauf bis Tag {runs.Max(r=>r.Land)} · " +  // ↳ Ergänzt die Argumente von Console.WriteLine
                $"{runs.Sum(r=>r.Sold)} Stück · {runs.Sum(r=>r.Staff)} bezahlte Marktwege · {runs.Sum(r=>r.Pumped)} l automatisch");  // ↳ Ergänzt die Argumente von Console.WriteLine
        }  // ↳ Ende von Schleife über new[] { false, true }
    }  // ↳ Ende von Run

    // With this seed the first radish is both mature and weedy on day three.
    // A queued weed pass after harvest used to fall through to legacy hand watering.
    static void ReapBeforeWeeding()  // ↳ Definiert die Aktion ReapBeforeWeeding
    {  // ↳ Beginn von ReapBeforeWeeding
        var v = Valley.Create(12);  // ↳ Initialisiert v mit Valley.Create(12)
        Cell p = new(0,0);  // ↳ Initialisiert p mit eine neue Instanz mit (0,0)
        void Do(Result r)  // ↳ Definiert die lokale Funktion Do
        {  // ↳ Beginn von Do
            if (!r.Ok) throw new InvalidOperationException("Pflegereihenfolge · " + r.Message);  // ↳ Bricht mit new InvalidOperationException… ab, falls !r.Ok
            v.Advance(100);  // ↳ Rückt die Simulation um 100 vor
        }  // ↳ Ende von Do
        Do(v.Order("hoe",p));  // ↳ Ruft Do mit v.Order("hoe",p) auf
        Do(v.Order("sow",p,"radish"));  // ↳ Ruft Do auf
        Do(v.Order("water",p));  // ↳ Ruft Do mit v.Order("water",p) auf
        Do(v.Finish());  // ↳ Ruft Do mit v.Finish() auf
        Do(v.Finish());  // ↳ Ruft Do mit v.Finish() auf
        var b = v.F.Tiles.Single();  // ↳ Initialisiert b mit den eindeutigen Treffer aus v.F.Tiles
        if (!b.Ready || !b.Weed || v.F.Weather=="rain" || !v.Order("harvest",p).Ok)  // ↳ Bricht mit new InvalidOperationException… ab, falls !b.Ready || !b.Weed || v.F.Weather=…
            throw new InvalidOperationException("Reproduktion · reifes Beet mit Unkraut fehlt");  // ↳ Bricht mit new InvalidOperationException… ab
        decimal spent = v.S.Water.Total;int moisture = v.Game.Moisture(b);  // ↳ Initialisiert spent mit v.S.Water.Total
        var weed = v.Order("weed",p);  // ↳ Initialisiert weed mit v.Order("weed",p)
        v.Advance(100);  // ↳ Rückt die Simulation um 100 vor
        if (weed.Ok || v.Busy || b.Weed || b.Crop!="" || v.Stock!=1 || b.Water ||  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls weed.Ok || v.Busy || b.Weed || b.Crop!…
            v.Game.Moisture(b)!=moisture || v.S.Water.Total!=spent)  // ↳ Verknüpft die Teilausdrücke mit !=
            throw new InvalidOperationException("Veralteter Pflegeauftrag nach der Ernte");  // ↳ Lehnt die Eingabe mit InvalidOperationException ab
    }  // ↳ Ende von ReapBeforeWeeding

    const int Days = 42;  // ↳ Initialisiert Days mit 42
    readonly record struct Summary(int Stand, int Pump, int Land, int Sold, int Staff, decimal Pumped);  // ↳ Definiert den Datensatz Summary

    static Summary Play(uint seed, bool mixed)  // ↳ Definiert Play mit Rückgabetyp Summary
    {  // ↳ Beginn von Play
        var v = Valley.Create(seed, mixed ? "Karl" : "Mara", mixed);  // ↳ Initialisiert v mit Valley.Create(seed, mixed ? "Karl" :…
        var f = v.F;  // ↳ Initialisiert f mit v.F
        var water = v.S.Water;  // ↳ Initialisiert water mit v.S.Water
        decimal income = 0;decimal expense = 0;int harvested = 0, sold = 0, staff = 0, direct = 0, village = 0;  // ↳ Initialisiert income mit 0
        int standDay = 0, pumpDay = 0, landDay = 0, expandedYield = 0;decimal source = water.Well;  // ↳ Legt standDay, pumpDay, landDay, expandedYield vom Typ int an
        Site? stand = null;  // ↳ Initialisiert stand mit null
        Cell? expansion = null;  // ↳ Initialisiert expansion mit null
        Cell station = mixed ? new(-6,1) : new(-3,4);  // ↳ Initialisiert station mit je nach mixed entweder new(-6,1) oder new(-3,4)
        Cell stall = mixed ? new(1,5) : new(5,1);  // ↳ Initialisiert stall mit je nach mixed entweder new(1,5) oder new(5,1)
        void Check(bool ok,string detail)  // ↳ Definiert die lokale Funktion Check
        {  // ↳ Beginn von Check
            if (!ok) throw new InvalidOperationException($"Spielablauf · Seed {seed} · {(mixed?"Eckgarten":"Reihe")} · Tag {f.Day} · {detail} · {v.Message}");  // ↳ Bricht mit new InvalidOperationException… ab, falls !ok
        }  // ↳ Ende von Check
        void Do(Result r) => Check(r.Ok,r.Message);  // ↳ Definiert die lokale Funktion Do
        void Balance()  // ↳ Definiert die lokale Funktion Balance
        {  // ↳ Beginn von Balance
            Check(f.Money >= 0 && f.Money == 32 + income - expense, "Kassenabweichung");  // ↳ Prüft „Kassenabweichung“
            Check(f.Bag.Values.Concat(f.House.Values).All(row => row.All(n => n >= 0)) &&  // ↳ Prüft „negativer Bestand“
                f.Seeds.Values.All(n => n >= 0) && v.Buyers.All(b => b.Wallet >= 0), "negativer Bestand");  // ↳ Ruft f.Seeds.Values.All mit n => n >= 0 auf
            Check(v.Stock == harvested - sold && v.Stock == v.S.Lots.Sum(l => l.N) &&  // ↳ Prüft „fehlende oder doppelte Ware“
                f.Stats["sold"] == sold && v.S.Spoiled == 0, "fehlende oder doppelte Ware");  // ↳ Verknüpft die Teilausdrücke mit ==
            foreach (var group in v.S.Lots.GroupBy(l => (l.K,l.Q)))  // ↳ Verarbeitet jedes group aus v.S.Lots.GroupBy(l => (l.K,l.Q))
                Check(f.Stock(group.Key.K,group.Key.Q)==group.Sum(l => l.N), "falsche Charge");  // ↳ Prüft „falsche Charge“
            water.Validate();  // ↳ Ruft water.Validate auf
            Check(source == water.Well + water.Can + water.Reserve + water.Total, "Wasserbilanz");  // ↳ Prüft „Wasserbilanz“
            EnterpriseTests.Audit(v);  // ↳ Ruft EnterpriseTests.Audit mit v auf
        }  // ↳ Ende von Balance
        void Charge(Result r,decimal price)  // ↳ Definiert die lokale Funktion Charge
        {  // ↳ Beginn von Charge
            Do(r);  // ↳ Ruft Do mit r auf
            expense += price;  // ↳ Ergänzt expense um price
            Balance();  // ↳ Ruft Balance auf
        }  // ↳ Ende von Charge
        void Tick()  // ↳ Definiert die lokale Funktion Tick
        {  // ↳ Beginn von Tick
            const double seconds = .2;  // ↳ Initialisiert seconds mit .2
            var a = v.Player;  // ↳ Initialisiert a mit v.Player
            double x = a.X, z = a.Z, metres = a.Metres;  // ↳ Legt x, z, metres vom Typ double an
            var from = a.At;  // ↳ Initialisiert from mit a.At
            v.Advance(seconds);  // ↳ Rückt die Simulation um seconds vor
            double distance = Math.Sqrt((x-a.X)*(x-a.X)+(z-a.Z)*(z-a.Z));  // ↳ Initialisiert distance mit Math.Sqrt((x-a.X)*(x-a.X)+(z-a.Z)*(z-a.Z))
            // At most one boundary can be crossed in 0.2 s. Bound the exact segment
            // by the two destinations, independently of the routing implementation.
            double Limit(Cell c)=>v.At(c) switch { {Pavers:true}=>2.85, {Kind:"path"}=>2.45, _=>1.50 };  // ↳ Definiert die lokale Funktion Limit
            var speed=Math.Max(Limit(a.At),a.Next is Cell toward?Limit(toward):0);  // ↳ Initialisiert speed mit den größeren Wert aus (Limit(a.At),a.Next is Cell toward?Limit…
            if (distance > a.Metres - metres + 1e-7 || a.Metres - metres > seconds*speed + 1e-7 ||  // ↳ Prüft „Sprung auf dem Weg“, falls distance > a.Metres - metres + 1e-7 || a…
                Math.Abs(a.Metres - v.S.Distance) > 1e-7 || (from != a.At && !v.Map.Edge(from,a.At)))  // ↳ Verknüpft die Teilausdrücke mit >
                Check(false, "Sprung auf dem Weg");  // ↳ Prüft „Sprung auf dem Weg“
            foreach (var actor in v.S.People)  // ↳ Verarbeitet jedes actor aus v.S.People
                if (!v.Map.Free(actor.At) || actor.Next is Cell next && !v.Map.Edge(actor.At,next))  // ↳ Prüft false, falls !v.Map.Free(actor.At) || actor.Next is…
                    Check(false, "Kollision von " + actor.Name);  // ↳ Prüft false
        }  // ↳ Ende von Tick
        void Drain()  // ↳ Definiert die lokale Funktion Drain
        {  // ↳ Beginn von Drain
            int steps = 0;  // ↳ Initialisiert steps mit 0
            while (v.Busy || v.Player.Next != null || v.Helper.Next != null)  // ↳ Wiederholt den Block, solange v.Busy || v.Player.Next != null || v…
            {  // ↳ Beginn von while-Schleife
                Tick();  // ↳ Ruft Tick auf
                Check(++steps < 4000, "Auftrag hängt");  // ↳ Prüft „Auftrag hängt“
            }  // ↳ Ende von while-Schleife
        }  // ↳ Ende von Drain
        void Supply(string k)  // ↳ Definiert die lokale Funktion Supply
        {  // ↳ Beginn von Supply
            if (f.Seeds[k] == 0) Charge(v.Buy(k),v.Game.Cost(k));  // ↳ Ruft Charge auf, falls f.Seeds[k] == 0
        }  // ↳ Ende von Supply
        void Sell(string k,int q)  // ↳ Definiert die lokale Funktion Sell
        {  // ↳ Beginn von Sell
            bool hire = mixed && stand != null && staff == 0 && f.Money >= 50;  // ↳ Initialisiert hire mit mixed && stand != null && staff == 0 && f…
            if (hire)  // ↳ Führt den Zweig aus, wenn hire
            {  // ↳ Beginn von Bedingung hire
                Charge(v.Hire(),18);  // ↳ Ruft Charge auf
                Check(!v.Hire().Ok && v.Shift, "doppelte Hilfskraft");  // ↳ Prüft „doppelte Hilfskraft“
            }  // ↳ Ende von Bedingung hire
            int destination = stand?.Id ?? v.Market.Id;  // ↳ Initialisiert destination mit stand?.Id oder ersatzweise v.Market.Id
            var t = v.Offer(destination,k,q,99,hire);  // ↳ Initialisiert t mit v.Offer(destination,k,q,99,hire)
            if (t == null) throw new InvalidOperationException($"Kein Angebot · {seed} · Tag {f.Day} · {k}/{q}");  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls t == null
            decimal price = v.Game.Value(k,q,t.Units);  // ↳ Initialisiert price mit v.Game.Value(k,q,t.Units)
            Check(t.Price == price + (stand==null?0:decimal.Round(price/10,2,MidpointRounding.AwayFromZero)) && t.Units == Math.Min(v.LoadLimit,f.Stock(k,q)), "Angebot");  // ↳ Prüft „Angebot“
            decimal cash = f.Money; int quantity = v.Stock;  // ↳ Initialisiert cash mit f.Money
            var customer = v.S.People[t.Buyer];  // ↳ Initialisiert customer mit v.S.People[t.Buyer]
            decimal wallet = customer.Wallet; int visits = customer.Visits;  // ↳ Initialisiert wallet mit customer.Wallet
            if (village == 0)  // ↳ Führt den Zweig aus, wenn village == 0
            {  // ↳ Beginn von Bedingung village == 0
                Do(v.Ship(t));  // ↳ Ruft Do mit v.Ship(t) auf
                Tick();  // ↳ Ruft Tick auf
                v.Cancel();  // ↳ Ruft v.Cancel auf
                Drain();  // ↳ Ruft Drain auf
                Check(!v.Selling && v.Reserved == 0 && wallet == customer.Wallet && visits == customer.Visits, "Abbruch");  // ↳ Prüft „Abbruch“
                Balance();  // ↳ Ruft Balance auf
                t = v.Offer(destination,k,q,99)!;  // ↳ Setzt t auf v.Offer(destination,k,q,99)!
                customer = v.S.People[t.Buyer];wallet = customer.Wallet;visits = customer.Visits;  // ↳ Setzt customer auf v.S.People[t.Buyer]
            }  // ↳ Ende von Bedingung village == 0
            var seller=hire?v.Helper:v.Player;  // ↳ Initialisiert seller mit je nach hire entweder v.Helper oder v.Player
            double started=f.Played,travel=seller.Metres;  // ↳ Legt started, travel vom Typ double an
            Do(v.Ship(t));  // ↳ Ruft Do mit v.Ship(t) auf
            Check(v.Reserved==t.Units && !v.Ship(t).Ok && !v.Finish().Ok, "Doppelauftrag oder Tageswechsel");  // ↳ Prüft „Doppelauftrag oder Tageswechsel“
            Tick();  // ↳ Ruft Tick auf
            Check(customer.Wallet==wallet && v.Stock==quantity && f.Money==cash, "vorzeitige Buchung");  // ↳ Prüft „vorzeitige Buchung“
            Drain();  // ↳ Ruft Drain auf
            Check(customer.Wallet==wallet-t.Price && customer.Visits==visits+1 && v.Reserved==0 &&  // ↳ Prüft „Übergabe“
                v.Stock==quantity-t.Units && f.Money==cash+t.Price, "Übergabe");  // ↳ Verknüpft die Teilausdrücke mit ==
            // A 0.2 s observation window and two 0.05 s arrival ticks bound the timing error.
            double lag=(f.Played-started)*Valley.ClockRate-t.Minutes;  // ↳ Initialisiert lag mit (f.Played-started)*Valley.ClockRate-t…
            Check(Math.Abs((seller.Metres-travel)-t.Metres)<1e-6 && lag>=-.11 && lag<=.61,  // ↳ Prüft „Falsche Entfernung oder Übergabezeit“
                "Falsche Entfernung oder Übergabezeit");  // ↳ Übergibt "Falsche Entfernung oder Übergabezeit"
            income += t.Price;  // ↳ Ergänzt income um t.Price
            sold += t.Units;  // ↳ Ergänzt sold um t.Units
            if (hire) { staff++; Check(v.S.Trips==1,"Marktweg"); }  // ↳ Führt den Zweig aus, wenn hire
            if (stand==null) village++; else direct++;  // ↳ Erhöht village um eins, falls stand==null
            Balance();  // ↳ Ruft Balance auf
        }  // ↳ Ende von Sell
        Check(!v.Busy && !v.Shift && v.Stock==0 && f.Tiles.Count==0 && f.Seeds.Values.Sum()==6 &&  // ↳ Prüft „Handstart“
            f.Up.Values.All(x=>x==0) && v.S.Sites.Where(s=>s.Owner==0).Select(s=>s.Kind).Order().SequenceEqual(new[]{"hut","well"}), "Handstart");  // ↳ Ruft f.Up.Values.All mit x=>x==0 auf
        Check(!v.Build("stand",stall).Ok && !v.Buy("radish",99).Ok && !v.Order("hoe",v.Market.At).Ok, "Startbeschränkung");  // ↳ Prüft „Startbeschränkung“
        var parcel = v.S.Land.Where(p=>p.Owner==-1 && v.Adjacent(p)).OrderBy(p=>p.Price).First();  // ↳ Initialisiert parcel mit v.S.Land.Where(p=>p.Owner==-1 && v…
        Check(!v.BuyLand(parcel.Key).Ok,"Land zu früh");  // ↳ Prüft „Land zu früh“
        Balance();  // ↳ Ruft Balance auf
        for (int day = 1; day <= Days; day++)  // ↳ Wiederholt den Schritt, solange day <= Days
        {  // ↳ Beginn von Zählschleife
            decimal earn = income;decimal spend = expense;  // ↳ Initialisiert earn mit income
            if (day==1)  // ↳ Führt den Zweig aus, wenn day==1
            {  // ↳ Beginn von Bedingung day==1
                if (mixed)  // ↳ Führt den Zweig aus, wenn mixed
                    foreach (var p in new Cell[]{new(-8,-1),new(-6,-1),new(-4,-1),new(-8,1),new(-8,3),new(-4,3)}) Do(v.Order("hoe",p));  // ↳ Verarbeitet jedes p aus new Cell[]{new(-8,-1),new(-6,-1),new(-4,-1…
                else Do(v.Area("hoe",new(-8,1),new(2,1)));  // ↳ Führt den Alternativzweig aus
                Check(v.Player.Jobs.Count==6 && !v.Order("hoe",new(-8,1)).Ok,"Beetplanung");  // ↳ Prüft „Beetplanung“
                Drain();  // ↳ Ruft Drain auf
                Check(f.Tiles.Count==6 && f.Stats["dug"]==6,"Beete fehlen");  // ↳ Prüft „Beete fehlen“
            }  // ↳ Ende von Bedingung day==1
            foreach (var b in f.Tiles.Where(b=>b.Ready))  // ↳ Verarbeitet jedes b aus f.Tiles.Where(b=>b.Ready)
            {  // ↳ Beginn von Schleife über f.Tiles.Where(b=>b.Ready)
                var place=v.By(b.Id)!;  // ↳ Initialisiert place mit v.By(b.Id)!
                Do(v.Order("harvest",place.At));  // ↳ Ruft Do auf
                int units=Data.Book.Goods[b.Crop].Yield;  // ↳ Initialisiert units mit Data.Book.Goods[b.Crop].Yield
                harvested+=units;  // ↳ Ergänzt harvested um units
                if (place.At==expansion) expandedYield+=units;  // ↳ Ergänzt expandedYield um units, falls place.At==expansion
            }  // ↳ Ende von Schleife über f.Tiles.Where(b=>b.Ready)
            Drain();  // ↳ Ruft Drain auf
            Balance();  // ↳ Ruft Balance auf
            while (v.S.Lots.FirstOrDefault() is {} lot) Sell(lot.K,lot.Q);  // ↳ Wiederholt den Block, solange v.S.Lots.FirstOrDefault() is {} lot
            Check(v.Stock==0,"Restbestand");  // ↳ Prüft „Restbestand“
            if (stand==null && f.Money>=Spec.All["stand"].Price+50)  // ↳ Führt den Zweig aus, wenn stand==null && f.Money>=Spec.All["stand"…
            {  // ↳ Beginn von Bedingung stand==null && f.Money>=Spec.All…
                Charge(v.Build("stand",stall,mixed?2:1),Spec.All["stand"].Price);  // ↳ Ruft Charge auf
                stand=v.At(stall)!;  // ↳ Setzt stand auf v.At(stall)!
                standDay=day;  // ↳ Setzt standDay auf day
                Check(!v.Build("stand",stall).Ok, "Doppelbau");  // ↳ Prüft „Doppelbau“
            }  // ↳ Ende von Bedingung stand==null && f.Money>=Spec.All…
            if (stand!=null && direct>0 && v.Pump==null && f.Money>=Spec.All["pump"].Price+50)  // ↳ Führt den Zweig aus, wenn stand!=null && direct>0 && v.Pump==null…
            {  // ↳ Beginn von Bedingung stand!=null && direct>0 && v…
                Charge(v.Build("pump",station),Spec.All["pump"].Price);  // ↳ Ruft Charge auf
                pumpDay=day;  // ↳ Setzt pumpDay auf day
            }  // ↳ Ende von Bedingung stand!=null && direct>0 && v…
            if (v.Pump!=null && water.Pumped>0 && expansion==null && f.Money>=parcel.Price+50)  // ↳ Führt den Zweig aus, wenn v.Pump!=null && water.Pumped>0 &&…
            {  // ↳ Beginn von Bedingung v.Pump!=null && water.Pumped>0…
                var field=new Cell(parcel.Key.X*24,parcel.Key.Z*24);  // ↳ Initialisiert field mit ein neues Objekt vom Typ Cell
                Check(!v.Order("hoe",field).Ok,"fremde Parzelle");  // ↳ Prüft „fremde Parzelle“
                Charge(v.BuyLand(parcel.Key),parcel.Price);  // ↳ Ruft Charge auf
                Check(v.Land(field)?.Owner==0 && !v.BuyLand(parcel.Key).Ok && v.At(field)==null,"Erweiterung");  // ↳ Prüft „Erweiterung“
                Do(v.Order("hoe",field));  // ↳ Ruft Do mit v.Order("hoe",field) auf
                Drain();  // ↳ Ruft Drain auf
                Check(v.At(field)?.Kind=="bed","Beet auf Zukauf");  // ↳ Prüft „Beet auf Zukauf“
                expansion=field;landDay=day;  // ↳ Setzt expansion auf field
            }  // ↳ Ende von Bedingung v.Pump!=null && water.Pumped>0…
            int initialRadishes=f.Seeds["radish"];  // ↳ Initialisiert initialRadishes mit f.Seeds["radish"]
            foreach (var b in f.Tiles)  // ↳ Verarbeitet jedes b aus f.Tiles
            {  // ↳ Beginn von Schleife über f.Tiles
                var site=v.By(b.Id)!;  // ↳ Initialisiert site mit v.By(b.Id)!
                if (b.Weed) Do(v.Order("weed",site.At));  // ↳ Ruft Do auf, falls b.Weed
                if (b.Crop!="") continue;  // ↳ Wechselt zum nächsten Durchlauf, falls b.Crop!=""
                string seedType = mixed && (b.Last=="radish" || day==1 && initialRadishes--<=0) ? "carrot" : "radish";  // ↳ Initialisiert seedType mit je nach mixed && (b.Last=… entweder "carrot" oder "radish"
                Supply(seedType);  // ↳ Ruft Supply mit seedType auf
                Do(v.Order("sow",site.At,seedType));  // ↳ Ruft Do auf
                Drain();  // ↳ Ruft Drain auf
                Check(b.Crop==seedType,"Aussaat");  // ↳ Prüft „Aussaat“
            }  // ↳ Ende von Schleife über f.Tiles
            Drain();  // ↳ Ruft Drain auf
            var dry=f.Tiles.Where(b=>!v.Game.Wet(b)).ToArray();  // ↳ Initialisiert dry mit ein Array aus f.Tiles.Where(b=>!v.Game.Wet(b))
            if (v.Pump!=null && dry.Length>0 && v.S.Water.Reserve<30)  // ↳ Führt den Zweig aus, wenn v.Pump!=null && dry.Length>0 && v.S…
            {  // ↳ Beginn von Bedingung v.Pump!=null && dry.Length>0 &&…
                for (int attempt=0; water.Reserve<30; attempt++)  // ↳ Wiederholt den Schritt, solange water.Reserve<30
                {  // ↳ Beginn von Zählschleife
                    Check(attempt<3, "Tonne nicht gefüllt");  // ↳ Prüft „Tonne nicht gefüllt“
                    if (water.Can<water.LitresPerCan) Do(v.Order("fill",v.Well.At));  // ↳ Ruft Do auf, falls water.Can<water.LitresPerCan
                    Do(v.Order("store",station));  // ↳ Ruft Do auf
                    Drain();  // ↳ Ruft Drain auf
                    Check(water.Reserve>=30 || water.Well>0, "Tonne");  // ↳ Prüft „Tonne“
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Bedingung v.Pump!=null && dry.Length>0 &&…
            foreach (var b in dry)  // ↳ Verarbeitet jedes b aus dry
            {  // ↳ Beginn von Schleife über dry
                var place=v.By(b.Id)!;  // ↳ Initialisiert place mit v.By(b.Id)!
                if (v.Pump==null || Valley.Range(place,v.Pump)>6) Do(v.Order("water",place.At));  // ↳ Ruft Do auf, falls v.Pump==null || Valley.Range(place,v…
            }  // ↳ Ende von Schleife über dry
            Drain();  // ↳ Ruft Drain auf
            Balance();  // ↳ Ruft Balance auf
            decimal unused=water.Well,oldBarrel=water.Reserve,oldPumped=water.Pumped;  // ↳ Legt unused, oldBarrel, oldPumped vom Typ decimal an
            Check(f.Minutes<1439 && f.Log.Gain==income-earn && f.Log.Cost==expense-spend,"Tagesbuch");  // ↳ Prüft „Tagesbuch“
            Do(v.Finish());  // ↳ Ruft Do mit v.Finish() auf
            source+=v.WellAtDawn-unused;  // ↳ Ergänzt source um v.WellAtDawn-unused
            if (v.Pump!=null && f.Weather=="rain")  // ↳ Ergänzt source um Math.Min(water.TankCapacity-ol…, falls v.Pump!=null && f.Weather=="rain"
                source+=Math.Min(water.TankCapacity-oldBarrel+(water.Pumped-oldPumped),water.RainCollection+v.GutterLitres);  // ↳ Station und Traufrinnen füllen höchstens bis zur vollen Tonne.
            var report=f.Reports[^1];  // ↳ Initialisiert report mit f.Reports[^1]
            Check(report.Plus==income-earn && report.Minus==expense-spend && report.Money==f.Money &&  // ↳ Prüft „Wachstum und Bilanz“
                f.Day==day+1 && report.Log.Grown==f.Tiles.Count,"Wachstum und Bilanz");  // ↳ Verknüpft die Teilausdrücke mit ==
            Balance();  // ↳ Ruft Balance auf
        }  // ↳ Ende von Zählschleife
        Check(standDay>0 && pumpDay>standDay && landDay>pumpDay && expandedYield>0 && water.Pumped>0 &&  // ↳ Prüft standDay>0 && pumpDay>standDay…
            village>0 && direct>0 && staff==(mixed?1:0) && v.S.Distance>0, $"Fortschritt {standDay} {pumpDay} {landDay} {expandedYield} {water.Pumped} {village} {direct} {staff}");  // ↳ Verknüpft die Teilausdrücke mit >
        return new(standDay,pumpDay,landDay,sold,staff,water.Pumped);  // ↳ Liefert eine neue Instanz mit (standDay,pumpDay,landDay,sold,staff,water…
    }  // ↳ Ende von Play
}  // ↳ Ende von PlayTests
