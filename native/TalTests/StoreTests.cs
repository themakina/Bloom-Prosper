using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public static class StoreTests  // ↳ Definiert die Klasse StoreTests
{  // ↳ Beginn von StoreTests
    static void Check(bool ok, string detail)  // ↳ Definiert die Aktion Check
    {  // ↳ Beginn von Check
        if (!ok) throw new InvalidOperationException("Tal-Spielstand · " + detail);  // ↳ Bricht mit new InvalidOperationException… ab, falls !ok
    }  // ↳ Ende von Check
    static void Reject(Action action)  // ↳ Definiert die Aktion Reject
    {  // ↳ Beginn von Reject
        try { action(); }  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        catch (InvalidDataException) { return; }  // ↳ Behandelt InvalidDataException
        throw new InvalidOperationException("Ungültiger Tal-Spielstand akzeptiert");  // ↳ Lehnt die Eingabe mit InvalidOperationException ab
    }  // ↳ Ende von Reject
    static void InvalidSlot(Action action)  // ↳ Definiert die Aktion InvalidSlot
    {  // ↳ Beginn von InvalidSlot
        try { action(); }  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        catch (ArgumentOutOfRangeException) { return; }  // ↳ Behandelt ArgumentOutOfRangeException
        throw new InvalidOperationException("Fremder Speicherplatz akzeptiert");  // ↳ Lehnt die Eingabe mit InvalidOperationException ab
    }  // ↳ Ende von InvalidSlot
    static void Drain(Valley v)  // ↳ Definiert die Aktion Drain
    {  // ↳ Beginn von Drain
        for (int i = 0; i < 1200 && (v.Busy || v.Player.Next != null || v.Helper.Next != null); i++) v.Advance(.1);  // ↳ Wiederholt den Schritt, solange i < 1200 && (v.Busy || v.Player.Next !=…
        Check(!v.Busy && v.Player.Next == null && v.Helper.Next == null, "Arbeit hängt");  // ↳ Prüft „Arbeit hängt“
    }  // ↳ Ende von Drain
    static byte[] Pack(Valley v) => ValleyStore.Encode(v);  // ↳ Pack liefert ValleyStore.Encode(v)
    static Valley Resume(Valley v)  // ↳ Definiert Resume mit Rückgabetyp Valley
    {  // ↳ Beginn von Resume
        var before = Pack(v);  // ↳ Initialisiert before mit Pack(v)
        var copy = ValleyStore.Decode(before);  // ↳ Initialisiert copy mit ValleyStore.Decode(before)
        Check(before.SequenceEqual(Pack(copy)), "Abweichung nach Laden");  // ↳ Prüft „Abweichung nach Laden“
        return copy;  // ↳ Liefert copy
    }  // ↳ Ende von Resume
    static void Refuse(Valley valid, Action<Valley> corrupt)  // ↳ Definiert die Aktion Refuse
    {  // ↳ Beginn von Refuse
        var invalid = ValleyStore.Decode(Pack(valid));  // ↳ Initialisiert invalid mit ValleyStore.Decode(Pack(valid))
        corrupt(invalid);  // ↳ Ruft corrupt mit invalid auf
        Reject(() => Pack(invalid));  // ↳ Ruft Reject mit () => Pack(invalid) auf
    }  // ↳ Ende von Refuse

    public static void Run()  // ↳ Definiert die Aktion Run
    {  // ↳ Beginn von Run
        foreach (uint seed in new uint[] { 0, 1, 63, 986531, 2147483648, uint.MaxValue })  // ↳ Verarbeitet jedes seed aus new uint[] { 0, 1, 63, 986531, 2147483648,…
        {  // ↳ Beginn von Schleife über new uint[] { 0, 1, 63,…
            var tal = Valley.Create(seed, "João", true);  // ↳ Initialisiert tal mit Valley.Create(seed, "João", true)
            tal.Advance(6.375);  // ↳ Rückt die Simulation um 6.375 vor
            Check(Resume(tal).S.Seed == seed, "Welt und Dorfverkehr");  // ↳ Prüft „Welt und Dorfverkehr“
        }  // ↳ Ende von Schleife über new uint[] { 0, 1, 63,…
        var g = Valley.Create(273, "Amélie");  // ↳ Initialisiert g mit Valley.Create(273, "Amélie")
        byte[] start = Pack(g);  // ↳ Initialisiert start mit Pack(g)
        var broken = start.ToArray();  // ↳ Initialisiert broken mit ein Array aus start
        broken[17] ^= 0x55;  // ↳ Aktualisiert broken[17] über ^= mit 0x55
        Reject(() => ValleyStore.Decode(broken));  // ↳ Ruft Reject auf
        Reject(() => ValleyStore.Decode(start[..^1]));  // ↳ Ruft Reject auf
        Reject(() => ValleyStore.Decode([]));  // ↳ Ruft Reject auf
        Reject(() => ValleyStore.Decode([.. start, 0]));  // ↳ Ruft Reject auf
        Refuse(g, c => c.S.Version++);  // ↳ Ruft Refuse auf
        Refuse(g, c => c.S.Seed++);  // ↳ Ruft Refuse auf
        Refuse(g, c => c.S.Land[0] = c.S.Land[1]);  // ↳ Ruft Refuse auf
        Refuse(g, c => c.S.People[2].Id = 3);  // ↳ Ruft Refuse auf
        Refuse(g, c => c.Player.At = c.Well.At);  // ↳ Ruft Refuse auf
        Refuse(g, c => c.Player.Alpha = double.NaN);  // ↳ Ruft Refuse auf
        Refuse(g, c => c.Player.Next = c.Market.Door);  // ↳ Ruft Refuse auf
        Refuse(g, c => c.F.Seeds["radish"] = -1);  // ↳ Ruft Refuse auf
        Refuse(g, c => c.F.Bag["radish"][1]++);  // ↳ Ruft Refuse auf
        Refuse(g, c => c.S.Sites.Add(new Site(c.F.Next++, "shed", c.Well.At, 0, 0)));  // ↳ Ruft Refuse auf

        var field = new Cell(2, 1);  // ↳ Initialisiert field mit ein neues Objekt vom Typ Cell
        Check(g.Order("hoe", field).Ok, "Beet vormerken");  // ↳ Prüft „Beet vormerken“
        g.Advance(.375);  // ↳ Rückt die Simulation um .375 vor
        Check(g.Player.Next != null && g.Player.Alpha > 0 && g.Player.Road.Count > 0, "Auf dem Weg");  // ↳ Prüft „Auf dem Weg“
        Refuse(g, c => c.Player.Road.Enqueue(c.Home.At));  // ↳ Ruft Refuse auf
        var continued = Resume(g);  // ↳ Initialisiert continued mit Resume(g)
        Drain(g);  // ↳ Ruft Drain mit g auf
        Drain(continued);  // ↳ Ruft Drain mit continued auf
        Check(Pack(g).SequenceEqual(Pack(continued)), "Gleiche Route und gleiche Dauer");  // ↳ Prüft „Gleiche Route und gleiche Dauer“
        Check(g.Order("sow", field, "radish").Ok, "Aussaat vormerken");  // ↳ Prüft „Aussaat vormerken“
        g.Advance(.2);  // ↳ Rückt die Simulation um .2 vor
        Refuse(g, c => c.F.Seeds["radish"] = 0);  // ↳ Ruft Refuse auf
        Refuse(g, c => c.Player.Jobs[0] = c.Player.Jobs[0] with { Tool = "foreign" });  // ↳ Ruft Refuse auf
        g = Resume(g);  // ↳ Setzt g auf Resume(g)
        Drain(g);  // ↳ Ruft Drain mit g auf
        Check(g.Order("water", field).Ok, "Gießen vormerken");  // ↳ Prüft „Gießen vormerken“
        g.Advance(.5);  // ↳ Rückt die Simulation um .5 vor
        Check(g.Player.Jobs[0].Tool == "fill", "Brunnenweg");  // ↳ Prüft „Brunnenweg“
        g = Resume(g);  // ↳ Setzt g auf Resume(g)
        Drain(g);  // ↳ Ruft Drain mit g auf
        Check(g.Finish().Ok && g.Finish().Ok && g.F.Tiles.Single().Ready, "Radieschen reif");  // ↳ Prüft „Radieschen reif“
        Check(g.Order("harvest", field).Ok, "Ernte");  // ↳ Prüft „Ernte“
        Drain(g);  // ↳ Ruft Drain mit g auf
        var lot = g.S.Lots.Single();  // ↳ Initialisiert lot mit den eindeutigen Treffer aus g.S.Lots
        Refuse(g, c => c.S.Lots[0] = lot with { Until = lot.Until + 1 });  // ↳ Ruft Refuse auf
        Refuse(g, c => c.S.Lots[0] = lot with { N = lot.N + 1 });  // ↳ Ruft Refuse auf
        Refuse(g, c => c.S.Lots[0] = lot with { Id = c.Home.Id });  // ↳ Ruft Refuse auf

        foreach (bool staff in new[] { false, true })  // ↳ Verarbeitet jedes staff aus new[] { false, true }
        {  // ↳ Beginn von Schleife über new[] { false, true }
            var shop = Resume(g);  // ↳ Initialisiert shop mit Resume(g)
            if (staff) Check(shop.Hire().Ok, "Markthilfe");  // ↳ Prüft „Markthilfe“, falls staff
            var offer = shop.Offer(shop.Market.Id, lot.K, lot.Q, 1, staff)!;  // ↳ Initialisiert offer mit shop.Offer(shop.Market.Id, lot.K, lot.Q, 1…
            decimal cash = shop.F.Money, wallet = shop.S.People[offer.Buyer].Wallet;  // ↳ Legt cash, wallet vom Typ decimal an
            Check(shop.Ship(offer).Ok, "Waren vormerken");  // ↳ Prüft „Waren vormerken“
            shop.Advance(.15);  // ↳ Rückt die Simulation um .15 vor
            Refuse(shop, c => c.S.People[offer.Buyer].Jobs.Clear());  // ↳ Ruft Refuse auf
            Refuse(shop, c => c.S.People[offer.Buyer].Wallet = 0);  // ↳ Ruft Refuse auf
            Refuse(shop, c => {  // ↳ Ruft Refuse auf
                var j = (staff ? c.Helper : c.Player).Jobs;  // ↳ Initialisiert j mit (staff ? c.Helper : c.Player).Jobs
                j[0] = j[0] with { Units = lot.N + 1 };  // ↳ Setzt j[0] auf eine Kopie von j[0] mit angepassten Werten
            });  // ↳ Ende von anonyme Funktion
            Refuse(shop, c => {  // ↳ Ruft Refuse auf
                var j=(staff ? c.Helper : c.Player).Jobs;  // ↳ Initialisiert j mit (staff ? c.Helper : c.Player).Jobs
                j.Add(j[0] with {});  // ↳ Ergänzt j[0] with {} in j
            });  // ↳ Ende von anonyme Funktion
            Refuse(shop, c => (staff ? c.Helper : c.Player).Dispatch![0] = -1);  // ↳ Ruft Refuse auf
            Refuse(shop, c => {  // ↳ Ruft Refuse auf
                var customer=c.S.People[offer.Buyer];  // ↳ Initialisiert customer mit c.S.People[offer.Buyer]
                customer.Jobs.Add(customer.Jobs[0]);  // ↳ Ergänzt customer.Jobs[0] in customer.Jobs
            });  // ↳ Ende von anonyme Funktion
            var stop = Resume(shop);  // ↳ Initialisiert stop mit Resume(shop)
            stop.Cancel(staff);  // ↳ Ruft stop.Cancel mit staff auf
            stop = Resume(stop);  // ↳ Setzt stop auf Resume(stop)
            Drain(stop);  // ↳ Ruft Drain mit stop auf
            Check(stop.Stock == g.Stock && stop.F.Money == cash && stop.Reserved == 0, "Abbruch mitten im Schritt");  // ↳ Prüft „Abbruch mitten im Schritt“
            var loaded = Resume(shop);  // ↳ Initialisiert loaded mit Resume(shop)
            Drain(shop);  // ↳ Ruft Drain mit shop auf
            Drain(loaded);  // ↳ Ruft Drain mit loaded auf
            Check(Pack(shop).SequenceEqual(Pack(loaded)), "Marktweg ohne Abweichung");  // ↳ Prüft „Marktweg ohne Abweichung“
            loaded = Resume(loaded);  // ↳ Setzt loaded auf Resume(loaded)
            loaded.Advance(5);  // ↳ Rückt die Simulation um 5 vor
            Check(loaded.Stock == g.Stock - 1 && loaded.F.Money == cash + offer.Price &&  // ↳ Prüft „Einmalige Übergabe“
                loaded.S.People[offer.Buyer].Wallet == wallet - offer.Price && !loaded.Selling, "Einmalige Übergabe");  // ↳ Verknüpft die Teilausdrücke mit ==
        }  // ↳ Ende von Schleife über new[] { false, true }

        string root = Path.Combine(Path.GetTempPath(), "Bloom Tal " + Guid.NewGuid().ToString("N"));  // ↳ Initialisiert root mit Path.Combine(Path.GetTempPath(), "Bloom…
        var store = new ValleyStore(root);  // ↳ Initialisiert store mit ein neues Objekt vom Typ ValleyStore
        try  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        {  // ↳ Beginn von geschützter Abschnitt
            InvalidSlot(() => store.Exists(-1));  // ↳ Ruft InvalidSlot mit () => store.Exists(-1) auf
            InvalidSlot(() => store.Save(4, g));  // ↳ Ruft InvalidSlot mit () => store.Save(4, g) auf
            InvalidSlot(() => store.Load(0));  // ↳ Ruft InvalidSlot mit () => store.Load(0) auf
            InvalidSlot(() => store.Delete(store.PreviewSlot(9)));  // ↳ Ruft InvalidSlot mit () => store.Delete(store.PreviewSlot(9)) auf
            for (int slot = 1; slot <= 3; slot++) store.Save(slot, g);  // ↳ Wiederholt den Schritt, solange slot <= 3
            string file = Path.Combine(root, "Tal-1.bloomtal");  // ↳ Initialisiert file mit Path.Combine(root, "Tal-1.bloomtal")
            byte[] expected = File.ReadAllBytes(file);  // ↳ Initialisiert expected mit File.ReadAllBytes(file)
            store.Save(1, Valley.Create(0));  // ↳ Speichert über store.Save
            Check(store.Load(1).S.Seed == 0 && !store.Recovered, "Aktueller Stand");  // ↳ Prüft „Aktueller Stand“
            File.WriteAllBytes(file, broken);  // ↳ Ruft File.WriteAllBytes auf
            var recovered = store.Load(1);  // ↳ Initialisiert recovered mit store.Load(1)
            Check(store.Recovered && Pack(recovered).SequenceEqual(expected), "Wiederherstellung");  // ↳ Prüft „Wiederherstellung“
            store.Save(1, Valley.Create(42));  // ↳ Speichert über store.Save
            Check(File.ReadAllBytes(file + ".bak").SequenceEqual(expected), "Intakte Kopie bewahrt");  // ↳ Prüft „Intakte Kopie bewahrt“
            File.Delete(file);  // ↳ Ruft File.Delete mit file auf
            Check(store.Exists(1) && store.Load(1).S.Seed == 273 && store.Recovered, "Kopie ohne Hauptdatei");  // ↳ Prüft „Kopie ohne Hauptdatei“
            File.WriteAllBytes(file, broken);  // ↳ Ruft File.WriteAllBytes auf
            File.WriteAllBytes(file + ".bak", broken);  // ↳ Ruft File.WriteAllBytes auf
            Reject(() => store.Load(1));  // ↳ Ruft Reject mit () => store.Load(1) auf
            Reject(() => store.Save(1, g));  // ↳ Ruft Reject mit () => store.Save(1, g) auf
            store.Delete(store.PreviewSlot(1));  // ↳ Löscht die gerade geprüfte Fassung von Platz 1.
            Check(!store.Exists(1) && !store.Recovered && store.Exists(2) && store.Exists(3), "Nur ein Platz gelöscht");  // ↳ Prüft „Nur ein Platz gelöscht“
            store.Delete(store.PreviewSlot(2));  // ↳ Löscht die gerade geprüfte Fassung von Platz 2.
            store.Delete(store.PreviewSlot(3));  // ↳ Löscht die gerade geprüfte Fassung von Platz 3.
            Check(!Directory.EnumerateFiles(root).Any(), "Keine Restdateien");  // ↳ Prüft „Keine Restdateien“
        }  // ↳ Ende von geschützter Abschnitt
        finally { Directory.Delete(root, true); }  // ↳ Führt die Abschlussarbeiten auch im Fehlerfall aus
    }  // ↳ Ende von Run
}  // ↳ Ende von StoreTests
