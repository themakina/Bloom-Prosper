using Bloom;
namespace Tal;

public static class StoreTests
{
    static void Check(bool ok, string detail)
    {
        if (!ok) throw new InvalidOperationException("Tal-Spielstand · " + detail);
    }
    static void Reject(Action action)
    {
        try { action(); }
        catch (InvalidDataException) { return; }
        throw new InvalidOperationException("Ungültiger Tal-Spielstand akzeptiert");
    }
    static void InvalidSlot(Action action)
    {
        try { action(); }
        catch (ArgumentOutOfRangeException) { return; }
        throw new InvalidOperationException("Fremder Speicherplatz akzeptiert");
    }
    static void Drain(Valley v)
    {
        for (int i = 0; i < 1200 && (v.Busy || v.Player.Next != null || v.Helper.Next != null); i++) v.Advance(.1);
        Check(!v.Busy && v.Player.Next == null && v.Helper.Next == null, "Arbeit hängt");
    }
    static byte[] Pack(Valley v) => ValleyStore.Encode(v);
    static Valley Resume(Valley v)
    {
        var before = Pack(v);
        var copy = ValleyStore.Decode(before);
        Check(before.SequenceEqual(Pack(copy)), "Abweichung nach Laden");
        return copy;
    }
    static void Refuse(Valley valid, Action<Valley> corrupt)
    {
        var invalid = ValleyStore.Decode(Pack(valid));
        corrupt(invalid);
        Reject(() => Pack(invalid));
    }

    public static void Run()
    {
        foreach (uint seed in new uint[] { 0, 1, 63, 986531, 2147483648, uint.MaxValue })
        {
            var tal = Valley.Create(seed, "João", true);
            tal.Advance(6.375);
            Check(Resume(tal).S.Seed == seed, "Welt und Dorfverkehr");
        }
        var g = Valley.Create(273, "Amélie");
        byte[] start = Pack(g);
        var broken = start.ToArray();
        broken[17] ^= 0x55;
        Reject(() => ValleyStore.Decode(broken));
        Reject(() => ValleyStore.Decode(start[..^1]));
        Reject(() => ValleyStore.Decode([]));
        Reject(() => ValleyStore.Decode([.. start, 0]));
        Refuse(g, c => c.S.Version++);
        Refuse(g, c => c.S.Seed++);
        Refuse(g, c => c.S.Land[0] = c.S.Land[1]);
        Refuse(g, c => c.S.People[2].Id = 3);
        Refuse(g, c => c.Player.At = c.Well.At);
        Refuse(g, c => c.Player.Alpha = double.NaN);
        Refuse(g, c => c.Player.Next = c.Market.Door);
        Refuse(g, c => c.F.Seeds["radish"] = -1);
        Refuse(g, c => c.F.Bag["radish"][1]++);
        Refuse(g, c => c.S.Sites.Add(new Site(c.F.Next++, "shed", c.Well.At, 0, 0)));

        var field = new Cell(2, 1);
        Check(g.Order("hoe", field).Ok, "Beet vormerken");
        g.Advance(.375);
        Check(g.Player.Next != null && g.Player.Alpha > 0 && g.Player.Road.Count > 0, "Auf dem Weg");
        Refuse(g, c => c.Player.Road.Enqueue(c.Home.At));
        var continued = Resume(g);
        Drain(g);
        Drain(continued);
        Check(Pack(g).SequenceEqual(Pack(continued)), "Gleiche Route und gleiche Dauer");
        Check(g.Order("sow", field, "radish").Ok, "Aussaat vormerken");
        g.Advance(.2);
        Refuse(g, c => c.F.Seeds["radish"] = 0);
        Refuse(g, c => c.Player.Jobs[0] = c.Player.Jobs[0] with { Tool = "foreign" });
        g = Resume(g);
        Drain(g);
        Check(g.Order("water", field).Ok, "Gießen vormerken");
        g.Advance(.5);
        Check(g.Player.Jobs[0].Tool == "fill", "Brunnenweg");
        g = Resume(g);
        Drain(g);
        Check(g.Finish().Ok && g.Finish().Ok && g.F.Tiles.Single().Ready, "Radieschen reif");
        Check(g.Order("harvest", field).Ok, "Ernte");
        Drain(g);
        var lot = g.S.Lots.Single();
        Refuse(g, c => c.S.Lots[0] = lot with { Until = lot.Until + 1 });
        Refuse(g, c => c.S.Lots[0] = lot with { N = lot.N + 1 });
        Refuse(g, c => c.S.Lots[0] = lot with { Id = c.Home.Id });

        foreach (bool staff in new[] { false, true })
        {
            var shop = Resume(g);
            if (staff) Check(shop.Hire().Ok, "Markthilfe");
            var offer = shop.Offer(shop.Market.Id, lot.K, lot.Q, 1, staff)!;
            decimal cash = shop.F.Money, wallet = shop.S.People[offer.Buyer].Wallet;
            Check(shop.Ship(offer).Ok, "Waren vormerken");
            shop.Advance(.15);
            Refuse(shop, c => c.S.People[offer.Buyer].Jobs.Clear());
            Refuse(shop, c => c.S.People[offer.Buyer].Wallet = 0);
            Refuse(shop, c => {
                var j = (staff ? c.Helper : c.Player).Jobs;
                j[0] = j[0] with { Units = lot.N + 1 };
            });
            Refuse(shop, c => {
                var j=(staff ? c.Helper : c.Player).Jobs;
                j.Add(j[0] with {});
            });
            Refuse(shop, c => (staff ? c.Helper : c.Player).Dispatch![0] = -1);
            Refuse(shop, c => {
                var customer=c.S.People[offer.Buyer];
                customer.Jobs.Add(customer.Jobs[0]);
            });
            var stop = Resume(shop);
            stop.Cancel(staff);
            stop = Resume(stop);
            Drain(stop);
            Check(stop.Stock == g.Stock && stop.F.Money == cash && stop.Reserved == 0, "Abbruch mitten im Schritt");
            var loaded = Resume(shop);
            Drain(shop);
            Drain(loaded);
            Check(Pack(shop).SequenceEqual(Pack(loaded)), "Marktweg ohne Abweichung");
            loaded = Resume(loaded);
            loaded.Advance(5);
            Check(loaded.Stock == g.Stock - 1 && loaded.F.Money == cash + offer.Price &&
                loaded.S.People[offer.Buyer].Wallet == wallet - offer.Price && !loaded.Selling, "Einmalige Übergabe");
        }

        string root = Path.Combine(Path.GetTempPath(), "Bloom Tal " + Guid.NewGuid().ToString("N"));
        var store = new ValleyStore(root);
        try
        {
            InvalidSlot(() => store.Exists(-1));
            InvalidSlot(() => store.Save(4, g));
            InvalidSlot(() => store.Load(0));
            InvalidSlot(() => store.Delete(9));
            for (int slot = 1; slot <= 3; slot++) store.Save(slot, g);
            string file = Path.Combine(root, "Tal-1.bloomtal");
            byte[] expected = File.ReadAllBytes(file);
            store.Save(1, Valley.Create(0));
            Check(store.Load(1).S.Seed == 0 && !store.Recovered, "Aktueller Stand");
            File.WriteAllBytes(file, broken);
            var recovered = store.Load(1);
            Check(store.Recovered && Pack(recovered).SequenceEqual(expected), "Wiederherstellung");
            store.Save(1, Valley.Create(42));
            Check(File.ReadAllBytes(file + ".bak").SequenceEqual(expected), "Intakte Kopie bewahrt");
            File.Delete(file);
            Check(store.Exists(1) && store.Load(1).S.Seed == 273 && store.Recovered, "Kopie ohne Hauptdatei");
            File.WriteAllBytes(file, broken);
            File.WriteAllBytes(file + ".bak", broken);
            Reject(() => store.Load(1));
            Reject(() => store.Save(1, g));
            store.Delete(1);
            Check(!store.Exists(1) && !store.Recovered && store.Exists(2) && store.Exists(3), "Nur ein Platz gelöscht");
            store.Delete(2);
            store.Delete(3);
            Check(!Directory.EnumerateFiles(root).Any(), "Keine Restdateien");
        }
        finally { Directory.Delete(root, true); }
    }
}
