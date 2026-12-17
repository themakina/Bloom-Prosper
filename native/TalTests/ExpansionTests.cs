using Bloom;
using Tal;

public static class ExpansionTests
{
    static void Check(bool success, string detail)
    {
        if (!success) throw new InvalidOperationException("Hofvergrößerung · " + detail);
    }
    static void Ok(Result result) => Check(result.Ok, result.Message);
    static Cell Center(Parcel lot) => new(24 * lot.Key.X, 24 * lot.Key.Z);
    static void Drain(Valley v)
    {
        for (int n = 0; n < 800 && v.Busy; n++) v.Advance(.5);
        Check(!v.Busy, "Grenzüberschreitender Auftrag hängt");
    }

    public static void Run()
    {
        foreach (uint seed in new uint[] { 263, 9331, 182971, 2357189 }) Expand(seed);
        Console.WriteLine("OK Ein Hof · 4 Seeds · je 7 Zukäufe ohne Neubestand · gemeinsames Lager, Kasse, Person und 8-Beete-Zone nach Neustart · jeder weitere Zukauf um 50 % des Grundpreises teurer, Kaufjournal gleich der Summe");
    }

    static void Expand(uint seed)
    {
        var v = Valley.Create(seed, "Marten", true);
        v.F.Money = 2500; // Isolated land-purchase budget. Obtain real produce before expanding.
        Cell origin = new(0, 0);
        Ok(v.Order("hoe", origin)); Drain(v);
        Ok(v.Order("sow", origin, "radish")); Drain(v);
        for (int n = 0; n < 2; n++)
        {
            if (!v.Game.Wet(v.F.Tiles.Single())) { Ok(v.Order("water", origin)); Drain(v); }
            Ok(v.Finish());
        }
        Ok(v.Order("harvest", origin)); Drain(v);
        var stock = v.S.Lots.Single();
        var original = v.S.Sites.ToArray();
        var house = v.Home;
        var well = v.Well;
        var person = v.Player;
        var account = v.F;
        var village = v.S.Land.Single(p => p.Owner == 1);
        var available = v.S.Land.Where(p => p.Owner == -1).ToArray();
        decimal cash = account.Money; int next = account.Next;
        Check(available.Length == 7 && !v.BuyLand(available.First(p => !v.Adjacent(p)).Key).Ok,
            "Unverbundene Parzelle erworben");
        Check(!v.BuyLand(village.Key).Ok && !v.Dismantle(v.Market.Id).Ok, "Gemeindebesitz");
        var centers = new List<Cell> { origin };
        decimal spent = 0;
        for (int i = 0; i < available.Length; i++)
        {
            var land = v.S.Land.First(p => p.Owner == -1 && v.Adjacent(p));
            var pos = Center(land);
            Check(!v.Order("hoe", pos).Ok && !v.Build("shed", pos).Ok, "Vor Kauf bebaubar");
            // Every parcel after the first one costs half its base price more per parcel already added (BP-010).
            decimal price = v.LandPrice(land);
            Check(price == Euro.Round(land.Price * (1 + Valley.LandStep * i)), "Grundstückspreis steigt je Zukauf");
            Ok(v.BuyLand(land.Key));
            cash -= price;
            spent += price;
            centers.Add(pos);
            Check(!v.BuyLand(land.Key).Ok && v.Land(pos)?.Owner == 0 &&
                  v.S.Land.Count(p => p.Owner == 0) == i + 2, "Doppelkauf oder falsche Grenze");
            Check(ReferenceEquals(v.Player, person) && ReferenceEquals(v.F, account) &&
                  v.S.Sites.Count == original.Length && v.F.Next == next, "Zusätzlicher Hof beim Kauf");
            foreach (var b in original)
            {
                var wanted = b.Kind == "wood" && v.Land(b.At)?.Owner == 0 ? b with { Owner = 0 } : b;
                Check(v.By(b.Id) == wanted, "Geänderte ID, Lage oder unzulässiger Besitzwechsel");
            }
            Check(v.F.Money == cash && v.S.Lots.Single() == stock && v.F.Stock(stock.K, stock.Q) == 1,
                "Falsche Abbuchung oder Lagerverlust");
        }
        Check(v.F.Log.Expense["Grundstücke"] == spent && spent > available.Sum(x => x.Price), "Kaufjournal");
        var town = village.Key;
        var foreign = new Cell(town.X * 24 + 8, town.Z * 24);
        Check(v.Land(foreign)?.Owner == 1 && !v.Order("hoe", foreign).Ok && !v.Build("lamp", foreign).Ok,
            "Dorf nach Erweiterung bebaubar");
        foreach (var pos in centers.Skip(1)) Ok(v.Order("hoe", pos));
        Drain(v);
        int[] beds = centers.Select(c => v.At(c)!.Id).ToArray();
        Ok(v.Group(beds));
        int needed = beds.Length - v.F.Seeds["radish"];
        cash -= v.Game.PurchasePrice("radish",needed);
        Ok(v.Buy("radish", needed));
        Ok(v.GroupOrder(v.S.Zones.Single().Id, "sow"));
        v.Advance(.2);
        var restored = ValleyStore.Decode(ValleyStore.Encode(v));
        Drain(restored);
        var end = ValleyStore.Decode(ValleyStore.Encode(restored));
        Check(end.Home == house && end.Well == well && end.S.Sites.Count == original.Length + 7 &&
              end.Player.Id == person.Id && end.Player.Name == person.Name && end.S.Male &&
              end.S.Land.SequenceEqual(v.S.Land) && end.S.People.Count == v.S.People.Count, "Neuer Hof nach Laden");
        Check(end.S.Zones.Single().Beds.SequenceEqual(beds.Order()) && beds.All(id => end.F.Find(id)?.Crop == "radish")
            && end.F.Seeds["radish"] == 0 && end.F.Money == cash && end.S.Lots.Single() == stock && end.Stock == 1,
            "Gruppenarbeit, Geld oder Vorräte nach Laden");
    }
}
