using Bloom;
using Tal;

public static class DispatchTests
{
    static void Check(bool ok, string detail)
    {
        if (!ok) throw new InvalidOperationException("Marktlieferung · " + detail);
    }

    static void Do(Result r) => Check(r.Ok, r.Message);
    static Valley Reload(Valley v) => ValleyStore.Decode(ValleyStore.Encode(v));
    static void Until(Valley v, Func<bool> ready, string detail)
    {
        for (int i = 0; i < 4000 && !ready(); i++) v.Advance(.05);
        Check(ready(), detail + " · " + v.Message);
    }

    static void Drain(Valley v) =>
        Until(v, () => !v.Busy && v.Player.Next == null && v.Helper.Next == null, "Arbeitsende");

    // Only the test budget is injected. The two hens lay on different days.
    // Collect the fresh egg first so the older one is still in the other nest.
    static Valley TwoNests()
    {
        var v = Valley.Create(263);
        v.F.Money = 500;
        Do(v.Build("coop", new(-8, -3), 2));
        Do(v.Build("coop", new(4, 1)));
        Do(v.Game.Buy("wheat", 2));
        foreach (var flock in v.S.Flocks)
        {
            foreach (string task in new[] { "hen", "feed", "water" })
            {
                Do(v.Poultry(flock.Id, task));
                Drain(v);
            }
            Do(v.Finish());
        }
        Do(v.Poultry(v.S.Flocks[1].Id, "collect"));
        Drain(v);
        var nest = v.S.Flocks[0];
        var older = nest.Eggs.Single();
        var fresh = v.S.Lots.Single();
        Check(fresh.K == "egg" && fresh.Day == 3 && older.Day == 2 && fresh.Q == older.Q &&
              v.AvailableStock(fresh.K, fresh.Q) == 1, "Zwei Legetage gleicher Güte erforderlich");
        Do(v.Order("walk", v.By(nest.Id)!.Door));
        Drain(v);
        Do(v.Hire());
        return Reload(v);
    }

    static Trade Dispatch(Valley v, Lot lot, bool staff)
    {
        var quote = v.Offer(v.Market.Id, lot.K, lot.Q, 1, staff)
            ?? throw new InvalidOperationException("Verkaufsangebot fehlt");
        Do(v.Ship(quote));
        Check(v.AvailableStock(lot.K, lot.Q) == 0, "Ware vor Abholung nicht reserviert");
        var seller = staff ? v.Helper : v.Player;
        Until(v, () => seller.Jobs.FirstOrDefault()?.Tool == "sell" && seller.Next != null &&
              seller.At != v.Home.Door && seller.Alpha is > .2 and < .8, "Verkauf auf dem Marktweg");
        return quote;
    }

    static void OlderEggArrivesLater(Valley v)
    {
        var fresh = v.S.Lots.Single();
        decimal cash = v.F.Money;
        var quote = Dispatch(v, fresh, true);
        Do(v.Poultry(v.S.Flocks[0].Id, "collect"));
        Until(v, () => v.Player.Jobs.Count == 0, "Älteres Ei nicht eingelagert");
        var older = v.S.Lots.Single(l => l.Id != fresh.Id);
        Check(v.Selling && v.Stock == 2 && v.AvailableStock("egg", fresh.Q) == 1 && older.Until < fresh.Until &&
              v.S.Lots.Contains(fresh), "Einlagerung muss nach Abholung und vor Verkauf liegen");
        v = Reload(v);
        // In a separate branch, only the egg left at home may be claimed during Mira's return.
        var parallel = Reload(v);
        parallel.Cancel(true);
        var other = parallel.Offer(parallel.Market.Id, "egg", fresh.Q, 2)
            ?? throw new InvalidOperationException("Freies Ei nicht verfügbar");
        Check(other.Units == 1, "Ei auf Rückfahrt erneut angeboten");
        Do(parallel.Ship(other));
        parallel = Reload(parallel);
        Check(parallel.AvailableStock("egg", fresh.Q) == 0, "Doppelt beanspruchte Ware");
        Drain(parallel);
        Check(parallel.S.Lots.Single() == fresh && parallel.F.Money == cash + other.Price,
              "Getrennte Lieferungen vermischt");
        Drain(v);
        Check(v.F.Money == cash + quote.Price && v.S.Trips == 1 &&
              v.S.Lots.Single() == older && v.AvailableStock("egg", fresh.Q) == 1,
              "Mira hat eine nachträglich eingelagerte Charge verkauft");
        while (v.F.Day <= older.Until) Do(v.Finish());
        Check(v.Stock == 0 && v.S.Spoiled == 1 && v.F.Stats["sold"] == 1,
              "Das zurückgebliebene Ei muss zum ursprünglichen Termin verderben");
    }

    static void ReturnAfterCancel(Valley v, bool staff)
    {
        var lot = v.S.Lots.Single();
        decimal cash = v.F.Money;
        var quote = Dispatch(v, lot, staff);
        decimal wallet = v.S.People[quote.Buyer].Wallet;
        Agent Seller() => staff ? v.Helper : v.Player;
        void Unpaid() => Check(v.F.Money == cash && v.S.People[quote.Buyer].Wallet == wallet &&
            v.S.People[quote.Buyer].Visits == 0 && v.F.Stats["sold"] == 0 &&
            v.Stock == 1 && v.S.Lots.Single() == lot, "Abbruch verändert Bestand oder Kasse");
        void Returning()
        {
            Unpaid();
            Check(Seller().Jobs.Single().Tool == "return" && Seller().Jobs[0].Goal == v.Home.Door &&
                v.AvailableStock(lot.K, lot.Q) == 0 && !v.Finish().Ok &&
                v.Offer(v.Market.Id, lot.K, lot.Q, 1, !staff) == null,
                "Ware auf dem Rückweg doppelt verfügbar");
        }

        Check(v.AvailableStock(lot.K, lot.Q) == 0, "Verkaufsware ist frei");
        v = Reload(v);
        v.Cancel(staff);
        v = Reload(v);
        Returning();
        Until(v, () => Seller().At == v.Home.Door && Seller().Work > 0, "Entladen am Haus");
        v = Reload(v);
        Returning();
        Drain(v);
        v = Reload(v);
        Unpaid();
        Check(Seller().At == v.Home.Door && v.AvailableStock(lot.K, lot.Q) == 1 &&
              v.Offer(v.Market.Id, lot.K, lot.Q, 1, !staff) != null,
              "Rückgabe nicht wieder verkäuflich");
    }

    public static void Run()
    {
        var farm = TwoNests();
        OlderEggArrivesLater(Reload(farm));
        ReturnAfterCancel(Reload(farm), false);
        ReturnAfterCancel(Reload(farm), true);
        Console.WriteLine("OK Marktlieferung · Chargenbindung, Verderb, Rücktransport und Freigabe am Haus");
    }
}
