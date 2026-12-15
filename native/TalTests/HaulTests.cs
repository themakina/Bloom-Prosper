using Bloom;
namespace Tal;

public static class HaulTests
{
    const double Tick = .025;

    static void Check(bool ok, string detail)
    {
        if (!ok) throw new InvalidOperationException("Warentransport · " + detail);
    }

    static void Do(Result r) => Check(r.Ok, r.Message);

    static void Until(Valley v, Func<bool> arrived, string situation)
    {
        for (int i = 0; i < 12000 && !arrived(); i++) v.Advance(Tick);
        Check(arrived(), situation + " nicht erreicht · " + v.Message);
    }

    static void Drain(Valley v) =>
        Until(v, () => !v.Busy && v.Player.Next == null && v.Helper.Next == null, "Arbeitsende");

    static Valley Reload(Valley v)
    {
        var bytes = ValleyStore.Encode(v);
        var copy = ValleyStore.Decode(bytes);
        Check(bytes.SequenceEqual(ValleyStore.Encode(copy)), "Abweichung beim Laden");
        return copy;
    }

    static bool Moving(Agent a, string tool) =>
        a.Next.HasValue && a.Alpha is > 0 and < 1 && a.Jobs.FirstOrDefault()?.Tool == tool;

    static Valley FirstHarvest()
    {
        var v = Valley.Create(263);
        var p = new Cell(0, 0);
        Do(v.Order("hoe", p)); Drain(v);
        Do(v.Order("sow", p, "radish")); Drain(v);
        Do(v.Order("water", p)); Drain(v);
        Do(v.Finish()); Do(v.Finish());
        Do(v.Hire());
        Do(v.Order("harvest", p));
        Do(v.Order("walk", v.Well.Door));
        Until(v, () => Moving(v.Player, "deliver"), "Einlagerung");
        var lot = v.S.Lots.Single();
        Check(lot.K == "radish" && lot.N == 1 && v.Stock == 1 &&
              v.AvailableStock(lot.K, lot.Q) == 0, "Ware auf dem Rückweg verfügbar");
        foreach (bool staff in new[] { false, true })
            Check(v.Offer(v.Market.Id, lot.K, lot.Q, 1, staff) == null, "Verkauf vor Einlagerung");
        Check(!v.Finish().Ok, "Tageswechsel mitten im Transport");

        v = Reload(v);
        Check(Moving(v.Player, "deliver") && v.AvailableStock(lot.K, lot.Q) == 0,
              "Rückweg beim Laden verloren");
        v.Cancel();
        Check(v.Player.Jobs.Count == 1 && v.Player.Jobs[0].Tool == "deliver" &&
              v.Player.Jobs[0].Goal == v.Home.Door && v.AvailableStock(lot.K, lot.Q) == 0,
              "Abbruch darf die Ernte weder verlieren noch ins Lager versetzen");
        v = Reload(v);
        Drain(v);
        Check(v.Player.At == v.Home.Door && v.Stock == 1 && v.S.Lots.Single() == lot &&
              v.AvailableStock(lot.K, lot.Q) == 1, "Einlagerung unvollständig");
        // Start at the market. A direct trip would now measure zero metres.
        Do(v.Order("walk", v.Market.Door)); Drain(v);
        Check(v.Player.At == v.Market.Door, "Ausgangsort am Markt");
        return Reload(v);
    }

    static double Metres(Valley v, Cell start, Cell goal)
    {
        var route = v.Map.Find(start, goal) ?? throw new InvalidOperationException("Weg fehlt");
        double sum = 0;
        foreach (var step in route)
        {
            sum += start.X == step.X || start.Z == step.Z ? 1 : Math.Sqrt(2);
            start = step;
        }
        return sum;
    }

    static void Sale(Valley v, bool staff)
    {
        Agent Seller() => staff ? v.Helper : v.Player;
        var lot = v.S.Lots.Single();
        var offer = v.Offer(v.Market.Id, lot.K, lot.Q, 1, staff)
            ?? throw new InvalidOperationException("Eingelagerte Ware nicht verkäuflich");
        decimal cash = v.F.Money, wallet = v.S.People[offer.Buyer].Wallet;
        var begin = v.F.Played;
        double travelled = Seller().Metres;
        double viaHome = Metres(v, Seller().At, v.Home.Door) + Metres(v, v.Home.Door, v.Market.Door);
        Check(Math.Abs(offer.Metres - viaHome) < 1e-6, "Weg zum Lager fehlt im Angebot");
        Do(v.Ship(offer));
        Check(Seller().Jobs.Select(j => j.Tool).SequenceEqual(new[] { "load", "sell" }) &&
              Seller().Jobs[0].Goal == v.Home.Door && Seller().Jobs[1].Goal == v.Market.Door,
              "Falsche Reihenfolge der Verkaufswege");
        Check(v.Reserved == 1 && !v.Ship(offer).Ok, "Doppelte Reservierung");
        foreach (string phase in new[] { "load", "sell" })
        {
            Until(v, () => Moving(Seller(), phase), phase);
            v = Reload(v);
            Check(Moving(Seller(), phase) && v.Reserved == 1 && v.F.Money == cash &&
                  v.S.People[offer.Buyer].Wallet == wallet && v.Stock == 1 && !v.Finish().Ok,
                  phase + " · Buchung vor beiden Ankünften");
            Check(!v.Ship(offer).Ok, phase + " · Auftrag mehrfach angenommen");

            // Branch off from each checkpoint. The successful delivery uses the original clock.
            var stop = Reload(v);
            stop.Cancel(staff);
            stop = Reload(stop);
            Drain(stop);
            Check(stop.F.Money == cash && stop.F.Stats["sold"] == 0 &&
                  stop.S.People[offer.Buyer].Wallet == wallet && stop.S.People[offer.Buyer].Visits == 0 &&
                  stop.Reserved == 0 && !stop.Selling && stop.S.Trips == 0 &&
                  stop.S.Lots.Single() == lot && stop.AvailableStock(lot.K, lot.Q) == 1 &&
                  stop.Offer(stop.Market.Id, lot.K, lot.Q, 1, staff) != null,
                  phase + " · Abbruch hat bezahlt, Ware verloren oder Schicht verbraucht");
        }
        Drain(v);
        double lag = (v.F.Played - begin) * Valley.ClockRate - offer.Minutes;
        Check(Math.Abs(Seller().Metres - travelled - viaHome) < 1e-6 &&
              lag >= -.11 && lag <= .31, $"Laufstrecke oder Übergabezeit · Differenz {lag:F3} min");
        v = Reload(v); v.Advance(10);
        Check(v.F.Money == cash + offer.Price && v.S.People[offer.Buyer].Wallet == wallet - offer.Price &&
              v.S.People[offer.Buyer].Visits == 1 && v.F.Stats["sold"] == 1 &&
              v.Stock == 0 && v.S.Lots.Count == 0 && v.Reserved == 0 && v.S.Trips == (staff ? 1 : 0),
              "Übergabe nicht genau einmal gebucht");
    }

    static void Equipment()
    {
        var v = Valley.Create(263);
        Check(!v.HasBarrow && v.LoadLimit == 6 && !v.BuyBarrow().Ok && v.F.Money == 32,
              "Kostenloses Upgrade beim Start");
        // Controlled capacity fixture: equal grade, 25 separate one-unit lots.
        // Market supply keeps the 24-unit offer within one customer's budget.
        const string k = "radish";
        v.F.Money = 500;
        v.F.Market[k].Supply = 42;
        v.F.House[k][0] = 25;
        for (int i = 0; i < 25; i++)
            v.S.Lots.Add(new(v.F.Next++, k, 0, 1, v.F.Day, v.F.Day + Valley.ShelfLife(k) - 1));
        Check(v.Offer(v.Market.Id, k, 0, 25)?.Units == 6, "Limit kleiner Korb");
        var large = Reload(v);
        Do(large.Upgrade());
        Check(!large.HasBarrow && large.LoadLimit == 14 && large.Offer(large.Market.Id, k, 0, 25)?.Units == 14,
              "Limit großer Korb");
        foreach (var source in new[] { v, large })
        {
            decimal before = source.F.Money, cost = source.F.Log.Cost; int basket = source.LoadLimit;
            Do(source.BuyBarrow());
            var upgraded = Reload(source);
            Check(upgraded.HasBarrow && upgraded.LoadLimit == 24 && !upgraded.BuyBarrow().Ok &&
                  upgraded.F.Money == before - 135 && upgraded.F.Log.Cost == cost + 135,
                  "Anschaffungspreis, Doppelkauf oder Ladegrenze");
            Do(upgraded.Hire());
            Check(upgraded.Offer(upgraded.Market.Id, k, 0, 25, true)?.Units == basket,
                  "Mira muss die Traglast ihres Korbs beachten");
            var offer = upgraded.Offer(upgraded.Market.Id, k, 0, 25);
            Check(offer?.Units == 24, "Schubkarrenlimit");
            Do(upgraded.Ship(offer!)); Drain(upgraded);
            Check(upgraded.Stock == 1 && upgraded.AvailableStock(k, 0) == 1 &&
                  upgraded.S.Lots.Count == 1 && upgraded.F.Stats["sold"] == 24, "Restcharge");
        }
    }

    public static void Run()
    {
        var first = FirstHarvest();
        Sale(Reload(first), false);
        Sale(Reload(first), true);
        Equipment();
        Console.WriteLine("OK Warentransport · Einlagerung, Abholung, Marktweg, Mira, Abbruch, Neustart und 6/14/24 Stück");
    }
}
