using Tal;
using Bloom;

public static class FlockTests
{
    static void Check(bool condition, string context)
    {
        if (!condition) throw new InvalidOperationException("Hühnerstall · " + context);
    }
    static void Ok(Result result) => Check(result.Ok, result.Message);

    static void RunOrders(Valley v)
    {
        for (int i = 0; i < 250 && (v.Busy || v.Player.Next != null); i++) v.Advance(.4);
        Check(!v.Busy && v.Player.Next == null, "Auftrag hängt");
    }

    static void Work(Valley v, int id, string action, int birdId = 0)
    {
        Ok(v.Poultry(id, action, birdId));
        RunOrders(v);
    }

    static Valley Reload(Valley v) => ValleyStore.Decode(ValleyStore.Encode(v));
    static void Reject(Valley v)
    {
        try { ValleyStore.Encode(v); }
        catch (InvalidDataException) { return; }
        throw new InvalidOperationException("Hühnerstall · Ungültige Daten akzeptiert");
    }

    public static void Run()
    {
        ManualStart();
        Breeding();
        ShelfLife();
        Boundaries();
        MarketSeasons();
        Console.WriteLine("OK Hühner · Stallkauf, Versorgung, Abbruch, Brut, Jungtiere, Eierverkauf, Verderb und Neustart");
    }

    static void ManualStart()
    {
        // Earn the investment through normal play. No injected money or free goods.
        var v = Valley.Create(263);
        var place = new Cell(4, 1);
        Check(v.S.Flocks.Count == 0 && !v.Build("coop", place).Ok && !v.Poultry(v.Home.Id, "hen").Ok,
            "Kostenloser Stall oder Tierkauf ohne Stall");
        Ok(v.Area("hoe", new(-8, 1), new(2, 1)));
        RunOrders(v);
        decimal target = Spec.All["coop"].Price + Flock.HenPrice + v.Game.Cost("wheat");
        for (int day = 0; day < 28; day++)
        {
            foreach (var b in v.F.Tiles.Where(b => b.Ready))
                Ok(v.Order("harvest", v.By(b.Id)!.At));
            RunOrders(v);
            while (v.S.Lots.FirstOrDefault() is {} lot)
            {
                Ok(v.Ship(v.Offer(v.Market.Id, lot.K, lot.Q, 6)!));
                RunOrders(v);
            }
            if (v.F.Money >= target) break;
            foreach (var b in v.F.Tiles)
            {
                var cell = v.By(b.Id)!.At;
                if (b.Weed) Ok(v.Order("weed", cell));
                if (b.Crop == "")
                {
                    if (v.F.Seeds["radish"] == 0) Ok(v.Buy("radish"));
                    Ok(v.Order("sow", cell, "radish"));
                }
                RunOrders(v);
                if (!v.Game.Wet(b)) { Ok(v.Order("water", cell)); RunOrders(v); }
            }
            Ok(v.Finish());
        }

        decimal earned = v.F.Money;
        Check(earned >= target, "Ausbau aus Handarbeit nicht erreichbar");
        Ok(v.Build("coop", place));
        int id = v.S.Flocks.Single().Id;
        Check(v.S.Flocks[0].Birds.Count == 0 && !v.Poultry(id, "feed").Ok, "Gratisbestand");
        Ok(v.Poultry(id, "hen"));
        v.Advance(.1);
        v.Cancel();
        RunOrders(v);
        Check(v.S.Flocks[0].CanRemove && v.F.Money == earned - Spec.All["coop"].Price, "Stornierter Einzug");
        Ok(v.Poultry(id, "hen"));
        v.Advance(.25);
        v = Reload(v);
        RunOrders(v);
        Check(v.S.Flocks[0].Birds.Count == 1 && !v.Dismantle(id).Ok && !v.Poultry(id, "feed").Ok,
            "Einzug, Auflösung oder fehlendes Futter");
        Ok(v.Game.Buy("wheat"));
        Work(v, id, "feed");
        decimal water = v.S.Water.Total;
        Work(v, id, "water");
        Check(!v.Poultry(id, "feed").Ok && !v.Poultry(id, "water").Ok &&
            v.F.Items["wheat"] == 0 && v.S.Water.Total == water + 1, "Tagesration");
        decimal before = v.F.Money;
        Ok(v.Finish());
        var flock = v.S.Flocks[0];
        Check(before == earned - target && v.F.Reports[^1].Log.Eggs == 1 && flock.Eggs.Count == 1 &&
            !flock.CanBreed && !v.Poultry(id, "breed").Ok && v.Stock == 0, "Bilanz und unbefruchtetes Ei");
        Work(v, id, "collect");
        Check(v.F.Amount("egg") == 1 && v.F.Stats["eggs"] == 1 && v.S.Lots.Single().Day == v.F.Day, "Sammlung");
        var offer = v.Offer(v.Market.Id, "egg", 1, 1)!;
        Ok(v.Ship(offer));
        v.Advance(.1);
        v = Reload(v);
        RunOrders(v);
        Check(v.F.Money == before + offer.Price && v.Stock == 0 &&
            v.S.Lots.Count == 0 && v.F.Log.Sales["egg"] == 1, "Verkauf");
        decimal money = v.F.Money;
        Work(v, id, "give", v.S.Flocks[0].Birds[0].Id);
        Ok(v.Dismantle(id));
        Check(Reload(v).S.Flocks.Count == 0 && v.F.Money == money, "Abgabe ohne Rückzahlung");
        EnterpriseTests.Audit(v);
        Console.WriteLine($"OK Hühner · Seed 263 · Erster Stall an Tag {v.F.Day - 1} aus Gartenbau · Erstes Ei {offer.Price} €");
    }

    // Isolated fixtures for capacity, failure and lifecycle cases.
    static Valley Farm(decimal money = 800)
    {
        var v = Valley.Create(783);
        v.F.Money = money;
        Ok(v.Build("coop", new(-9, 0)));
        return v;
    }

    static void Supply(Valley v, int id)
    {
        Work(v, id, "feed");
        Work(v, id, "water");
    }

    static void Breeding()
    {
        var v = Farm();
        int id = v.S.Flocks[0].Id;
        Work(v, id, "hen");
        Work(v, id, "rooster");
        Check(!v.Poultry(id, "rooster").Ok && !v.Poultry(id, "breed").Ok, "Hahn und Brutei");
        Ok(v.Game.Buy("wheat", 40));
        Work(v, id, "feed");
        Ok(v.Poultry(id, "water"));
        Check(v.Player.Jobs.Count == 2 && v.Player.Jobs[0].Tool == "fill", "Brunnen fehlt");
        v.Advance(.25);
        v = Reload(v);
        RunOrders(v);
        Check(v.S.Water.Total == 1 && v.S.Water.Can + v.S.Water.Well == 71, "Weg und Wasservorrat");
        Ok(v.Finish());
        var f = v.S.Flocks[0];
        int mother = f.Birds[0].Id, father = f.Birds[1].Id;
        Check(f.CanBreed && f.Eggs.Single().Fertile && f.Eggs[0].Day == 2, "Befruchtung");
        Work(v, id, "breed");
        Check(f.Brood == 3 && f.Eggs.Count == 0 && !v.Poultry(id, "give", mother).Ok &&
            !v.Poultry(id, "breed").Ok && !v.Poultry(id, "collect").Ok, "Brut reserviert ein Ei");
        int joy = f.Joy;
        Work(v, id, "feed");
        Ok(v.Finish());
        Check(f.Brood == 3 && f.Joy == joy - 12 && f.Feed == 0, "Wassermangel");
        Supply(v, id);
        Ok(v.Finish());
        Check(f.Brood == 2 && f.Eggs.Count == 0, "Glucke darf während der Brut nicht weiterlegen");
        var replay = Reload(v);
        foreach (var world in new[] { v, replay })
        {
            Supply(world, id);
            Ok(world.Finish());
            Supply(world, id);
            Ok(world.Finish());
        }
        var chick = f.Birds.Last();
        Check(f.Brood == 0 && f.Birds.Count == 3 && f.Need == 2 && chick.Age == 0 && !chick.Adult &&
            chick.Mother == mother && chick.Father == father && replay.S.Flocks[0].Birds.Last().Male == chick.Male,
            "Schlupf und reproduzierbares Geschlecht");
        Check(!v.Poultry(id, "give", mother).Ok && !v.Poultry(id, "give", chick.Id).Ok, "Schutz der Küken");
        Ok(v.Finish());
        Check(chick.Age == 1 && chick.Growth == 0 && !chick.Adult, "Küken ohne Versorgung");
        int feed = v.F.Items["wheat"];decimal water = v.S.Water.Total;
        for (int n = 0; n < Bird.Mature; n++)
        {
            Supply(v, id);
            Work(v, id, "care");
            Check(!v.Poultry(id, "care").Ok, "Doppelte Pflege");
            Ok(v.Finish());
        }
        Check(v.S.Water.Total - water == Bird.Mature * 2 && feed - v.F.Items["wheat"] == Bird.Mature * 2 &&
            chick.Adult && chick.Growth == Bird.Mature && f.Eggs.Any(e => e.Q == 2), "Reifung und Qualität");
        int units = f.Eggs.Count;
        var bad = Reload(v);
        bad.S.Flocks[0].Birds.Last().Father = mother;
        Reject(bad);
        // Legal rehoming must not invalidate historical parent references.
        Work(v, id, "give", father);
        Work(v, id, "give", mother);
        v = Reload(v);
        Check(v.S.Flocks.Single().Birds.Single().Mother == mother, "Frühere Elterntiere");
        Work(v, id, "collect");
        Check(Reload(v).Stock == units && v.S.Lots.Count == units && v.S.Lots.All(l => l.N == 1),
            "Eierchargen bei verschiedenen Güten");
    }

    static void ShelfLife()
    {
        var v = Farm();
        int first = v.S.Flocks[0].Id;
        Ok(v.Build("coop", new(4, 0)));
        int second = v.S.Flocks[1].Id;
        Ok(v.Game.Buy("wheat", 9));
        Work(v, first, "hen");
        Work(v, second, "hen");
        Supply(v, first);
        Work(v, second, "water");
        Ok(v.Finish());
        Check(v.S.Flocks[0].Eggs.Count == 1 && v.S.Flocks[1].Eggs.Count == 0, "Unabhängige Rationen");
        Supply(v, first);
        Supply(v, second);
        Ok(v.Finish());
        Work(v, first, "give", v.S.Flocks[0].Birds[0].Id);
        Check(!v.Dismantle(first).Ok, "Nest beim Rückbau");
        for (int day = 0; day < 6; day++) Ok(v.Finish());
        Check(v.F.Day == 9 && v.S.Spoiled == 0, "Vorzeitiger Verderb");
        Work(v, first, "collect");
        Check(v.S.Lots[0].Until == 9 && v.S.Lots[1].Until == 10, "Lagerung setzt die Frist zurück");
        Ok(v.Finish());
        Check(v.S.Spoiled == 1 && v.Stock == 1 && v.S.Flocks[1].Eggs.Count == 1, "Überalterung der ältesten Charge");
        Ok(v.Finish());
        Check(v.S.Spoiled == 3 && v.Stock == 0 && Reload(v).S.Flocks.All(x => x.Eggs.Count == 0),
            "Verderb im Nest und Lager");
    }

    static void Boundaries()
    {
        var poor = Farm(Spec.All["coop"].Price + Flock.HenPrice);
        int id = poor.S.Flocks[0].Id;
        Ok(poor.Poultry(id, "hen"));
        Ok(poor.Game.Buy("wheat"));
        poor = Reload(poor);
        RunOrders(poor);
        Check(poor.S.Flocks[0].CanRemove && poor.F.Money == Flock.HenPrice - poor.Game.Cost("wheat"),
            "Fehlendes Geld beim Einzug");

        var v = Farm();
        var f = v.S.Flocks[0];
        Work(v, f.Id, "rooster");
        for (int i = 0; i < 5; i++) Work(v, f.Id, "hen");
        Check(!v.Poultry(f.Id, "hen").Ok && !f.HasSpace, "Stall überfüllt");
        v.S.Water.Well = 2;
        Check(!v.Poultry(f.Id, "water").Ok && !v.Busy, "Zu wenig Wasser");
        v.S.Water.Well = 72;
        Ok(v.Game.Buy("wheat", 12));
        for (int n = 0; n < 4; n++)
        {
            Supply(v, f.Id);
            Ok(v.Finish());
        }
        Check(f.Eggs.Count == Flock.NestCapacity && !f.CanBreed && !v.Poultry(f.Id, "breed").Ok,
            "Nest und Brutkapazität");
        v.F.Bag["radish"][1] = v.F.Capacity(true);
        v.F.House["radish"][1] = v.F.Capacity(false);
        Check(!v.Poultry(f.Id, "collect").Ok && f.Eggs.Count == Flock.NestCapacity, "Volles Lager");
        v.F.Bag["radish"][1] = v.F.House["radish"][1] = 0;
        Work(v, f.Id, "give", f.Birds[1].Id);
        Work(v, f.Id, "breed");
        Check(!f.HasSpace && !v.Poultry(id, "hen").Ok, "Kein freier Platz während der Brut");
        var bad = Reload(v);
        bad.S.Flocks[0].Birds[1].Id = bad.S.Flocks[0].Birds[0].Id;
        Reject(bad);
        bad = Reload(v);
        bad.S.Flocks[0].Eggs.Add(bad.S.Flocks[0].Eggs[0]);
        Reject(bad);
        bad = Reload(v);
        bad.S.Flocks[0].BroodMother = bad.S.Flocks[0].Birds[0].Id;
        Reject(bad);
        Check(!v.Poultry(f.Id, "feed").Ok, "Futter wurde erzeugt");
        Ok(v.Poultry(id, "care"));
        bad = Reload(v);
        bad.Player.Jobs[0] = bad.Player.Jobs[0] with { Goal = v.Well.Door };
        Reject(bad);
        bad = Reload(v);
        bad.Player.Jobs[0] = bad.Player.Jobs[0] with { Tool = "hen_feed" };
        Reject(bad);
    }

    static void MarketSeasons()
    {
        // A controlled two-year farm, including several days past the 112-report boundary.
        const int start = 240, nights = 120;
        var v = Farm(start);
        int id = v.S.Flocks[0].Id;
        Work(v, id, "rooster");
        for (int i = 0; i < 3; i++) Work(v, id, "hen");
        decimal cash = start - Spec.All["coop"].Price - Flock.RoosterPrice - 3 * Flock.HenPrice;
        int sold = 0;
        for (int i = 0; i < nights; i++)
        {
            Ok(v.Game.Buy("wheat", 2));
            cash -= 2 * v.Game.Cost("wheat");
            Supply(v, id);
            if (i % 3 == 0) Work(v, id, "care");
            Ok(v.Finish());
            int expected = i % 4 == 3 ? 0 : 3;
            var flock = v.S.Flocks.Single();
            Check(v.F.Reports[^1].Log.Eggs == expected && flock.Eggs.Count == expected, "Legepause");
            if (expected > 0)
            {
                Work(v, id, "collect");
                var offer = v.Offer(v.Market.Id, "egg", v.S.Lots.First().Q, expected)!;
                Ok(v.Ship(offer));
                RunOrders(v);
                cash += offer.Price;
                sold += offer.Units;
            }
            if (i % 7 == 6) v = Reload(v);
            Check(v.F.Money == cash && v.Stock == 0 && v.S.Lots.Count == 0 && v.S.Spoiled == 0 &&
                  v.F.Items["wheat"] == 0 && v.S.Water.Total == 2 * (i + 1), "Langzeitbilanz");
        }
        Check(Reload(v).F.Reports.Count == 112 && v.F.Stats["eggs"] == sold &&
            v.F.Stats["sold"] == sold && sold == 270, "Langzeittest");
        Console.WriteLine($"OK Legehennen · {nights} Nächte · {sold} Eier verkauft · {v.S.Water.Total} l Wasser · {cash} € Endbestand");
    }
}
