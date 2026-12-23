using Tal;  // ↳ Importiert Tal
using Bloom;  // ↳ Importiert Bloom

public static class FlockTests  // ↳ Definiert die Klasse FlockTests
{  // ↳ Beginn von FlockTests
    static void Check(bool condition, string context)  // ↳ Definiert die Aktion Check
    {  // ↳ Beginn von Check
        if (!condition) throw new InvalidOperationException("Hühnerstall · " + context);  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls !condition
    }  // ↳ Ende von Check
    static void Ok(Result result) => Check(result.Ok, result.Message);  // ↳ Ok liefert Check(result.Ok, result.Message)

    static void RunOrders(Valley v)  // ↳ Definiert die Aktion RunOrders
    {  // ↳ Beginn von RunOrders
        for (int i = 0; i < 250 && (v.Busy || v.Player.Next != null); i++) v.Advance(.4);  // ↳ Wiederholt den Schritt, solange i < 250 && (v.Busy || v.Player.Next !=…
        Check(!v.Busy && v.Player.Next == null, "Auftrag hängt");  // ↳ Prüft „Auftrag hängt“
    }  // ↳ Ende von RunOrders

    static void Work(Valley v, int id, string action, int birdId = 0)  // ↳ Definiert die Aktion Work
    {  // ↳ Beginn von Work
        Ok(v.Poultry(id, action, birdId));  // ↳ Ruft Ok auf
        RunOrders(v);  // ↳ Ruft RunOrders mit v auf
    }  // ↳ Ende von Work

    static Valley Reload(Valley v) => ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Reload liefert ValleyStore.Decode(ValleyStore.Encode(v))
    static void Reject(Valley v)  // ↳ Definiert die Aktion Reject
    {  // ↳ Beginn von Reject
        try { ValleyStore.Encode(v); }  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        catch (InvalidDataException) { return; }  // ↳ Behandelt InvalidDataException
        throw new InvalidOperationException("Hühnerstall · Ungültige Daten akzeptiert");  // ↳ Lehnt die Eingabe mit InvalidOperationException ab
    }  // ↳ Ende von Reject

    public static void Run()  // ↳ Definiert die Aktion Run
    {  // ↳ Beginn von Run
        ManualStart();  // ↳ Ruft ManualStart auf
        Breeding();  // ↳ Ruft Breeding auf
        ShelfLife();  // ↳ Ruft ShelfLife auf
        Boundaries();  // ↳ Ruft Boundaries auf
        MarketSeasons();  // ↳ Ruft MarketSeasons auf
        Console.WriteLine("OK Hühner · Stallkauf, Versorgung, Abbruch, Brut, Jungtiere, Eierverkauf, Verderb und Neustart");  // ↳ Gibt "OK Hühner · Stallkauf,… aus
        Console.WriteLine($"OK TESTNACHWEIS STALL · {Proven.Settle(ContentProof.Coop)} Katalogkarten mit Huhn, Ei und Verkauf");  // ↳ Vergleicht Nachweis und Durchlauf.
        CoopGearTests.Run();  // ↳ Futterautomat, Tanktränke, Einstreu und Brutnest (BP-050.04, 051.02, 053.01, 053.03)
    }  // ↳ Ende von Run

    static void ManualStart()  // ↳ Definiert die Aktion ManualStart
    {  // ↳ Beginn von ManualStart
        // Earn the investment through normal play. No injected money or free goods.
        var v = Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        var place = new Cell(4, 1);  // ↳ Initialisiert place mit ein neues Objekt vom Typ Cell
        Check(v.S.Flocks.Count == 0 && !v.Build("coop", place).Ok && !v.Poultry(v.Home.Id, "hen").Ok,  // ↳ Prüft „Kostenloser Stall oder Tierkauf ohne Stall“
            "Kostenloser Stall oder Tierkauf ohne Stall");  // ↳ Übergibt "Kostenloser Stall oder Tierkauf ohne…
        Ok(v.Area("hoe", new(-8, 1), new(2, 1)));  // ↳ Ruft Ok auf
        RunOrders(v);  // ↳ Ruft RunOrders mit v auf
        decimal target = Spec.All["coop"].Price + Flock.HenPrice + v.Game.Cost("wheat");  // ↳ Initialisiert target mit Spec.All["coop"].Price + Flock.HenPrice +…
        for (int day = 0; day < 28; day++)  // ↳ Wiederholt den Schritt, solange day < 28
        {  // ↳ Beginn von Zählschleife
            foreach (var b in v.F.Tiles.Where(b => b.Ready))  // ↳ Verarbeitet jedes b aus v.F.Tiles.Where(b => b.Ready)
                Ok(v.Order("harvest", v.By(b.Id)!.At));  // ↳ Ruft Ok auf
            RunOrders(v);  // ↳ Ruft RunOrders mit v auf
            while (v.S.Lots.FirstOrDefault() is {} lot)  // ↳ Wiederholt den Block, solange v.S.Lots.FirstOrDefault() is {} lot
            {  // ↳ Beginn von while-Schleife
                Ok(v.Ship(v.Offer(v.Market.Id, lot.K, lot.Q, 6)!));  // ↳ Ruft Ok auf
                RunOrders(v);  // ↳ Ruft RunOrders mit v auf
            }  // ↳ Ende von while-Schleife
            if (v.F.Money >= target) break;  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls v.F.Money >= target
            foreach (var b in v.F.Tiles)  // ↳ Verarbeitet jedes b aus v.F.Tiles
            {  // ↳ Beginn von Schleife über v.F.Tiles
                var cell = v.By(b.Id)!.At;  // ↳ Initialisiert cell mit v.By(b.Id)!.At
                if (b.Weed) Ok(v.Order("weed", cell));  // ↳ Ruft Ok mit v.Order("weed", cell) auf, falls b.Weed
                if (b.Crop == "")  // ↳ Führt den Zweig aus, wenn b.Crop == ""
                {  // ↳ Beginn von Bedingung b.Crop == ""
                    if (v.F.Seeds["radish"] == 0) Ok(v.Buy("radish"));  // ↳ Ruft Ok mit v.Buy("radish") auf, falls v.F.Seeds["radish"] == 0
                    Ok(v.Order("sow", cell, "radish"));  // ↳ Ruft Ok auf
                }  // ↳ Ende von Bedingung b.Crop == ""
                RunOrders(v);  // ↳ Ruft RunOrders mit v auf
                if (!v.Game.Wet(b)) { Ok(v.Order("water", cell)); RunOrders(v); }  // ↳ Führt den Zweig aus, wenn !v.Game.Wet(b)
            }  // ↳ Ende von Schleife über v.F.Tiles
            Ok(v.Finish());  // ↳ Ruft Ok mit v.Finish() auf
        }  // ↳ Ende von Zählschleife

        decimal earned = v.F.Money;  // ↳ Initialisiert earned mit v.F.Money
        Check(earned >= target, "Ausbau aus Handarbeit nicht erreichbar");  // ↳ Prüft „Ausbau aus Handarbeit nicht erreichbar“
        Ok(v.Build("coop", place));  // ↳ Ruft Ok mit v.Build("coop", place) auf
        int id = v.S.Flocks.Single().Id;  // ↳ Initialisiert id mit v.S.Flocks.Single().Id
        Check(v.S.Flocks[0].Birds.Count == 0 && !v.Poultry(id, "feed").Ok, "Gratisbestand");  // ↳ Prüft „Gratisbestand“
        Ok(v.Poultry(id, "hen"));  // ↳ Ruft Ok mit v.Poultry(id, "hen") auf
        v.Advance(.1);  // ↳ Rückt die Simulation um .1 vor
        v.Cancel();  // ↳ Ruft v.Cancel auf
        RunOrders(v);  // ↳ Ruft RunOrders mit v auf
        Check(v.S.Flocks[0].CanRemove && v.F.Money == earned - Spec.All["coop"].Price, "Stornierter Einzug");  // ↳ Prüft „Stornierter Einzug“
        Ok(v.Poultry(id, "hen"));  // ↳ Ruft Ok mit v.Poultry(id, "hen") auf
        v.Advance(.25);  // ↳ Rückt die Simulation um .25 vor
        v = Reload(v);  // ↳ Setzt v auf Reload(v)
        RunOrders(v);  // ↳ Ruft RunOrders mit v auf
        Check(v.S.Flocks[0].Birds.Count == 1 && !v.Dismantle(id).Ok && !v.Poultry(id, "feed").Ok,  // ↳ Prüft „Einzug, Auflösung oder fehlendes Futter“
            "Einzug, Auflösung oder fehlendes Futter");  // ↳ Übergibt "Einzug, Auflösung oder fehlendes Futter"
        Ok(v.Game.Buy("wheat"));  // ↳ Ruft Ok mit v.Game.Buy("wheat") auf
        Work(v, id, "feed");  // ↳ Ruft Work auf
        decimal water = v.S.Water.Total;  // ↳ Initialisiert water mit v.S.Water.Total
        Work(v, id, "water");  // ↳ Ruft Work auf
        Check(!v.Poultry(id, "feed").Ok && !v.Poultry(id, "water").Ok &&  // ↳ Prüft „Tagesration“
            v.F.Items["wheat"] == 0 && v.S.Water.Total == water + 1, "Tagesration");  // ↳ Verknüpft die Teilausdrücke mit ==
        decimal before = v.F.Money;  // ↳ Initialisiert before mit v.F.Money
        Ok(v.Finish());  // ↳ Ruft Ok mit v.Finish() auf
        var flock = v.S.Flocks[0];  // ↳ Initialisiert flock mit v.S.Flocks[0]
        Check(before == earned - target && v.F.Reports[^1].Log.Eggs == 1 && flock.Eggs.Count == 1 &&  // ↳ Prüft „Bilanz und unbefruchtetes Ei“
            !flock.CanBreed && !v.Poultry(id, "breed").Ok && v.Stock == 0, "Bilanz und unbefruchtetes Ei");  // ↳ Ergänzt die Argumente von Check
        Work(v, id, "collect");  // ↳ Ruft Work auf
        Check(v.F.Amount("egg") == 1 && v.F.Stats["eggs"] == 1 && v.S.Lots.Single().Day == v.F.Day, "Sammlung");  // ↳ Prüft „Sammlung“
        Check(AlbumTests.Recorded(v, "egg", v.S.Lots.Single().Q, true), "Ei im Sammelbuch");  // ↳ Das erste eingesammelte Ei zählt mit Tag und Güte (BP-090.05).
        var offer = v.Offer(v.Market.Id, "egg", 1, 1)!;  // ↳ Initialisiert offer mit v.Offer(v.Market.Id, "egg", 1, 1)!
        Ok(v.Ship(offer));  // ↳ Ruft Ok mit v.Ship(offer) auf
        v.Advance(.1);  // ↳ Rückt die Simulation um .1 vor
        v = Reload(v);  // ↳ Setzt v auf Reload(v)
        RunOrders(v);  // ↳ Ruft RunOrders mit v auf
        Check(v.F.Money == before + offer.Price && v.Stock == 0 &&  // ↳ Prüft „Verkauf“
            v.S.Lots.Count == 0 && v.F.Log.Sales["egg"] == 1, "Verkauf");  // ↳ Verknüpft die Teilausdrücke mit ==
        Proven.Mark(ContentProof.Coop, "tier.huhn", "ware.egg");  // ↳ Huhn, Versorgung, Ei und Verkauf nach dem Laden sind durchgespielt.
        decimal money = v.F.Money;  // ↳ Initialisiert money mit v.F.Money
        Work(v, id, "give", v.S.Flocks[0].Birds[0].Id);  // ↳ Ruft Work auf
        Ok(v.Dismantle(id));  // ↳ Ruft Ok mit v.Dismantle(id) auf
        Check(Reload(v).S.Flocks.Count == 0 && v.F.Money == money, "Abgabe ohne Rückzahlung");  // ↳ Prüft „Abgabe ohne Rückzahlung“
        EnterpriseTests.Audit(v);  // ↳ Ruft EnterpriseTests.Audit mit v auf
        Console.WriteLine($"OK Hühner · Seed 263 · Erster Stall an Tag {v.F.Day - 1} aus Gartenbau · Erstes Ei {offer.Price} €");  // ↳ Gibt $"OK Hühner · Seed 263 · Erster… aus
    }  // ↳ Ende von ManualStart

    // Isolated fixtures for capacity, failure and lifecycle cases.
    static Valley Farm(decimal money = 800)  // ↳ Definiert Farm mit Rückgabetyp Valley
    {  // ↳ Beginn von Farm
        var v = Valley.Create(783);  // ↳ Initialisiert v mit Valley.Create(783)
        v.F.Money = money;  // ↳ Setzt v.F.Money auf money
        Ok(v.Build("coop", new(-9, 0)));  // ↳ Ruft Ok auf
        return v;  // ↳ Liefert v
    }  // ↳ Ende von Farm

    static void Supply(Valley v, int id)  // ↳ Definiert die Aktion Supply
    {  // ↳ Beginn von Supply
        Work(v, id, "feed");  // ↳ Ruft Work auf
        Work(v, id, "water");  // ↳ Ruft Work auf
    }  // ↳ Ende von Supply

    static void Breeding()  // ↳ Definiert die Aktion Breeding
    {  // ↳ Beginn von Breeding
        var v = Farm();  // ↳ Initialisiert v mit Farm()
        int id = v.S.Flocks[0].Id;  // ↳ Initialisiert id mit v.S.Flocks[0].Id
        Work(v, id, "hen");  // ↳ Ruft Work auf
        Work(v, id, "rooster");  // ↳ Ruft Work auf
        Check(!v.Poultry(id, "rooster").Ok && !v.Poultry(id, "breed").Ok, "Hahn und Brutei");  // ↳ Prüft „Hahn und Brutei“
        Ok(v.Game.Buy("wheat", 40));  // ↳ Ruft Ok auf
        Work(v, id, "feed");  // ↳ Ruft Work auf
        Ok(v.Poultry(id, "water"));  // ↳ Ruft Ok mit v.Poultry(id, "water") auf
        Check(v.Player.Jobs.Count == 2 && v.Player.Jobs[0].Tool == "fill", "Brunnen fehlt");  // ↳ Prüft „Brunnen fehlt“
        v.Advance(.25);  // ↳ Rückt die Simulation um .25 vor
        v = Reload(v);  // ↳ Setzt v auf Reload(v)
        RunOrders(v);  // ↳ Ruft RunOrders mit v auf
        Check(v.S.Water.Total == 1 && v.S.Water.Can + v.S.Water.Well == 71, "Weg und Wasservorrat");  // ↳ Prüft „Weg und Wasservorrat“
        Ok(v.Finish());  // ↳ Ruft Ok mit v.Finish() auf
        var f = v.S.Flocks[0];  // ↳ Initialisiert f mit v.S.Flocks[0]
        int mother = f.Birds[0].Id, father = f.Birds[1].Id;  // ↳ Legt mother, father vom Typ int an
        Check(f.CanBreed && f.Eggs.Single().Fertile && f.Eggs[0].Day == 2, "Befruchtung");  // ↳ Prüft „Befruchtung“
        Work(v, id, "breed");  // ↳ Ruft Work auf
        Check(f.Brood == 3 && f.Eggs.Count == 0 && !v.Poultry(id, "give", mother).Ok &&  // ↳ Prüft „Brut reserviert ein Ei“
            !v.Poultry(id, "breed").Ok && !v.Poultry(id, "collect").Ok, "Brut reserviert ein Ei");  // ↳ Ergänzt die Argumente von Check
        int joy = f.Joy;  // ↳ Initialisiert joy mit f.Joy
        Work(v, id, "feed");  // ↳ Ruft Work auf
        Ok(v.Finish());  // ↳ Ruft Ok mit v.Finish() auf
        Check(f.Brood == 3 && f.Joy == joy - 12 && f.Feed == 0, "Wassermangel");  // ↳ Prüft „Wassermangel“
        Supply(v, id);  // ↳ Ruft Supply auf
        Ok(v.Finish());  // ↳ Ruft Ok mit v.Finish() auf
        Check(f.Brood == 2 && f.Eggs.Count == 0, "Glucke darf während der Brut nicht weiterlegen");  // ↳ Prüft „Glucke darf während der Brut nicht weiterlegen“
        var replay = Reload(v);  // ↳ Initialisiert replay mit Reload(v)
        foreach (var world in new[] { v, replay })  // ↳ Verarbeitet jedes world aus new[] { v, replay }
        {  // ↳ Beginn von Schleife über new[] { v, replay }
            Supply(world, id);  // ↳ Ruft Supply auf
            Ok(world.Finish());  // ↳ Ruft Ok mit world.Finish() auf
            Supply(world, id);  // ↳ Ruft Supply auf
            Ok(world.Finish());  // ↳ Ruft Ok mit world.Finish() auf
        }  // ↳ Ende von Schleife über new[] { v, replay }
        var chick = f.Birds.Last();  // ↳ Initialisiert chick mit f.Birds.Last()
        Check(f.Brood == 0 && f.Birds.Count == 3 && f.Need == 2 && chick.Age == 0 && !chick.Adult &&  // ↳ Prüft „Schlupf und reproduzierbares Geschlecht“
            chick.Mother == mother && chick.Father == father && replay.S.Flocks[0].Birds.Last().Male == chick.Male,  // ↳ Verknüpft die Teilausdrücke mit ==
            "Schlupf und reproduzierbares Geschlecht");  // ↳ Übergibt "Schlupf und reproduzierbares Geschlecht"
        Check(!v.Poultry(id, "give", mother).Ok && !v.Poultry(id, "give", chick.Id).Ok, "Schutz der Küken");  // ↳ Prüft „Schutz der Küken“
        Ok(v.Finish());  // ↳ Ruft Ok mit v.Finish() auf
        Check(chick.Age == 1 && chick.Growth == 0 && !chick.Adult, "Küken ohne Versorgung");  // ↳ Prüft „Küken ohne Versorgung“
        int feed = v.F.Items["wheat"];decimal water = v.S.Water.Total;  // ↳ Initialisiert feed mit v.F.Items["wheat"]
        for (int n = 0; n < Bird.Mature; n++)  // ↳ Wiederholt den Schritt, solange n < Bird.Mature
        {  // ↳ Beginn von Zählschleife
            Supply(v, id);  // ↳ Ruft Supply auf
            Work(v, id, "care");  // ↳ Ruft Work auf
            Check(!v.Poultry(id, "care").Ok, "Doppelte Pflege");  // ↳ Prüft „Doppelte Pflege“
            Ok(v.Finish());  // ↳ Ruft Ok mit v.Finish() auf
        }  // ↳ Ende von Zählschleife
        Check(v.S.Water.Total - water == Bird.Mature * 2 && feed - v.F.Items["wheat"] == Bird.Mature * 2 &&  // ↳ Prüft „Reifung und Qualität“
            chick.Adult && chick.Growth == Bird.Mature && f.Eggs.Any(e => e.Q == 2), "Reifung und Qualität");  // ↳ Ergänzt die Argumente von Check
        int units = f.Eggs.Count;  // ↳ Initialisiert units mit f.Eggs.Count
        var bad = Reload(v);  // ↳ Initialisiert bad mit Reload(v)
        bad.S.Flocks[0].Birds.Last().Father = mother;  // ↳ Setzt bad.S.Flocks[0].Birds.Last()… auf mother
        Reject(bad);  // ↳ Ruft Reject mit bad auf
        // Legal rehoming must not invalidate historical parent references.
        Work(v, id, "give", father);  // ↳ Ruft Work auf
        Work(v, id, "give", mother);  // ↳ Ruft Work auf
        v = Reload(v);  // ↳ Setzt v auf Reload(v)
        Check(v.S.Flocks.Single().Birds.Single().Mother == mother, "Frühere Elterntiere");  // ↳ Prüft „Frühere Elterntiere“
        Work(v, id, "collect");  // ↳ Ruft Work auf
        Check(Reload(v).Stock == units && v.S.Lots.Count == units && v.S.Lots.All(l => l.N == 1),  // ↳ Prüft „Eierchargen bei verschiedenen Güten“
            "Eierchargen bei verschiedenen Güten");  // ↳ Übergibt "Eierchargen bei verschiedenen Güten"
    }  // ↳ Ende von Breeding

    static void ShelfLife()  // ↳ Definiert die Aktion ShelfLife
    {  // ↳ Beginn von ShelfLife
        var v = Farm();  // ↳ Initialisiert v mit Farm()
        int first = v.S.Flocks[0].Id;  // ↳ Initialisiert first mit v.S.Flocks[0].Id
        Ok(v.Build("coop", new(4, 0)));  // ↳ Ruft Ok auf
        int second = v.S.Flocks[1].Id;  // ↳ Initialisiert second mit v.S.Flocks[1].Id
        Ok(v.Game.Buy("wheat", 9));  // ↳ Ruft Ok mit v.Game.Buy("wheat", 9) auf
        Work(v, first, "hen");  // ↳ Ruft Work auf
        Work(v, second, "hen");  // ↳ Ruft Work auf
        Supply(v, first);  // ↳ Ruft Supply auf
        Work(v, second, "water");  // ↳ Ruft Work auf
        Ok(v.Finish());  // ↳ Ruft Ok mit v.Finish() auf
        Check(v.S.Flocks[0].Eggs.Count == 1 && v.S.Flocks[1].Eggs.Count == 0, "Unabhängige Rationen");  // ↳ Prüft „Unabhängige Rationen“
        Supply(v, first);  // ↳ Ruft Supply auf
        Supply(v, second);  // ↳ Ruft Supply auf
        Ok(v.Finish());  // ↳ Ruft Ok mit v.Finish() auf
        Work(v, first, "give", v.S.Flocks[0].Birds[0].Id);  // ↳ Ruft Work auf
        Check(!v.Dismantle(first).Ok, "Nest beim Rückbau");  // ↳ Prüft „Nest beim Rückbau“
        for (int day = 0; day < 6; day++) Ok(v.Finish());  // ↳ Wiederholt den Schritt, solange day < 6
        Check(v.F.Day == 9 && v.S.Spoiled == 0, "Vorzeitiger Verderb");  // ↳ Prüft „Vorzeitiger Verderb“
        Work(v, first, "collect");  // ↳ Ruft Work auf
        Check(v.S.Lots[0].Until == 9 && v.S.Lots[1].Until == 10, "Lagerung setzt die Frist zurück");  // ↳ Prüft „Lagerung setzt die Frist zurück“
        Ok(v.Finish());  // ↳ Ruft Ok mit v.Finish() auf
        Check(v.S.Spoiled == 1 && v.Stock == 1 && v.S.Flocks[1].Eggs.Count == 1, "Überalterung der ältesten Charge");  // ↳ Prüft „Überalterung der ältesten Charge“
        Ok(v.Finish());  // ↳ Ruft Ok mit v.Finish() auf
        Check(v.S.Spoiled == 3 && v.Stock == 0 && Reload(v).S.Flocks.All(x => x.Eggs.Count == 0),  // ↳ Prüft „Verderb im Nest und Lager“
            "Verderb im Nest und Lager");  // ↳ Übergibt "Verderb im Nest und Lager"
    }  // ↳ Ende von ShelfLife

    static void Boundaries()  // ↳ Definiert die Aktion Boundaries
    {  // ↳ Beginn von Boundaries
        var poor = Farm(Spec.All["coop"].Price + Flock.HenPrice);  // ↳ Initialisiert poor mit Farm(Spec.All["coop"].Price + Flock…
        int id = poor.S.Flocks[0].Id;  // ↳ Initialisiert id mit poor.S.Flocks[0].Id
        Ok(poor.Poultry(id, "hen"));  // ↳ Ruft Ok auf
        Ok(poor.Game.Buy("wheat"));  // ↳ Ruft Ok mit poor.Game.Buy("wheat") auf
        poor = Reload(poor);  // ↳ Setzt poor auf Reload(poor)
        RunOrders(poor);  // ↳ Ruft RunOrders mit poor auf
        Check(poor.S.Flocks[0].CanRemove && poor.F.Money == Flock.HenPrice - poor.Game.Cost("wheat"),  // ↳ Prüft „Fehlendes Geld beim Einzug“
            "Fehlendes Geld beim Einzug");  // ↳ Übergibt "Fehlendes Geld beim Einzug"

        var v = Farm();  // ↳ Initialisiert v mit Farm()
        var f = v.S.Flocks[0];  // ↳ Initialisiert f mit v.S.Flocks[0]
        Work(v, f.Id, "rooster");  // ↳ Ruft Work auf
        for (int i = 0; i < 5; i++) Work(v, f.Id, "hen");  // ↳ Wiederholt den Schritt, solange i < 5
        Check(!v.Poultry(f.Id, "hen").Ok && !f.HasSpace, "Stall überfüllt");  // ↳ Prüft „Stall überfüllt“
        v.S.Water.Well = 2;  // ↳ Setzt v.S.Water.Well auf 2
        Check(!v.Poultry(f.Id, "water").Ok && !v.Busy, "Zu wenig Wasser");  // ↳ Prüft „Zu wenig Wasser“
        v.S.Water.Well = 72;  // ↳ Setzt v.S.Water.Well auf 72
        Ok(v.Game.Buy("wheat", 12));  // ↳ Ruft Ok auf
        for (int n = 0; n < 4; n++)  // ↳ Wiederholt den Schritt, solange n < 4
        {  // ↳ Beginn von Zählschleife
            Supply(v, f.Id);  // ↳ Ruft Supply auf
            Ok(v.Finish());  // ↳ Ruft Ok mit v.Finish() auf
        }  // ↳ Ende von Zählschleife
        Check(f.Eggs.Count == Flock.NestCapacity && !f.CanBreed && !v.Poultry(f.Id, "breed").Ok,  // ↳ Prüft „Nest und Brutkapazität“
            "Nest und Brutkapazität");  // ↳ Übergibt "Nest und Brutkapazität"
        v.F.Bag["radish"][1] = v.F.Capacity(true);  // ↳ Setzt v.F.Bag["radish"][1] auf v.F.Capacity(true)
        v.F.House["radish"][1] = v.F.Capacity(false);  // ↳ Setzt v.F.House["radish"][1] auf v.F.Capacity(false)
        Check(!v.Poultry(f.Id, "collect").Ok && f.Eggs.Count == Flock.NestCapacity, "Volles Lager");  // ↳ Prüft „Volles Lager“
        v.F.Bag["radish"][1] = v.F.House["radish"][1] = 0;  // ↳ Setzt v.F.Bag["radish"][1] auf v.F.House["radish"][1] = 0
        Work(v, f.Id, "give", f.Birds[1].Id);  // ↳ Ruft Work auf
        Work(v, f.Id, "breed");  // ↳ Ruft Work auf
        Check(!f.HasSpace && !v.Poultry(id, "hen").Ok, "Kein freier Platz während der Brut");  // ↳ Prüft „Kein freier Platz während der Brut“
        var bad = Reload(v);  // ↳ Initialisiert bad mit Reload(v)
        bad.S.Flocks[0].Birds[1].Id = bad.S.Flocks[0].Birds[0].Id;  // ↳ Setzt bad.S.Flocks[0].Birds[1].Id auf bad.S.Flocks[0].Birds[0].Id
        Reject(bad);  // ↳ Ruft Reject mit bad auf
        bad = Reload(v);  // ↳ Setzt bad auf Reload(v)
        bad.S.Flocks[0].Eggs.Add(bad.S.Flocks[0].Eggs[0]);  // ↳ Ergänzt bad.S.Flocks[0].Eggs[0] in bad.S.Flocks[0].Eggs
        Reject(bad);  // ↳ Ruft Reject mit bad auf
        bad = Reload(v);  // ↳ Setzt bad auf Reload(v)
        bad.S.Flocks[0].BroodMother = bad.S.Flocks[0].Birds[0].Id;  // ↳ Setzt bad.S.Flocks[0].BroodMother auf bad.S.Flocks[0].Birds[0].Id
        Reject(bad);  // ↳ Ruft Reject mit bad auf
        Check(!v.Poultry(f.Id, "feed").Ok, "Futter wurde erzeugt");  // ↳ Prüft „Futter wurde erzeugt“
        Ok(v.Poultry(id, "care"));  // ↳ Ruft Ok mit v.Poultry(id, "care") auf
        bad = Reload(v);  // ↳ Setzt bad auf Reload(v)
        bad.Player.Jobs[0] = bad.Player.Jobs[0] with { Goal = v.Well.Door };  // ↳ Setzt bad.Player.Jobs[0] auf eine Kopie von bad.Player.Jobs[0] mit angepassten Werten
        Reject(bad);  // ↳ Ruft Reject mit bad auf
        bad = Reload(v);  // ↳ Setzt bad auf Reload(v)
        bad.Player.Jobs[0] = bad.Player.Jobs[0] with { Tool = "hen_feed" };  // ↳ Setzt bad.Player.Jobs[0] auf eine Kopie von bad.Player.Jobs[0] mit angepassten Werten
        Reject(bad);  // ↳ Ruft Reject mit bad auf
    }  // ↳ Ende von Boundaries

    static void MarketSeasons()  // ↳ Definiert die Aktion MarketSeasons
    {  // ↳ Beginn von MarketSeasons
        // A controlled two-year farm, including several days past the 112-report boundary.
        const int start = 240, nights = 120;  // ↳ Legt start, nights vom Typ int an
        var v = Farm(start);  // ↳ Initialisiert v mit Farm(start)
        int id = v.S.Flocks[0].Id;  // ↳ Initialisiert id mit v.S.Flocks[0].Id
        Work(v, id, "rooster");  // ↳ Ruft Work auf
        for (int i = 0; i < 3; i++) Work(v, id, "hen");  // ↳ Wiederholt den Schritt, solange i < 3
        decimal cash = start - Spec.All["coop"].Price - Flock.RoosterPrice - 3 * Flock.HenPrice;  // ↳ Initialisiert cash mit start - Spec.All["coop"].Price - Flock…
        int sold = 0;  // ↳ Initialisiert sold mit 0
        for (int i = 0; i < nights; i++)  // ↳ Wiederholt den Schritt, solange i < nights
        {  // ↳ Beginn von Zählschleife
            Ok(v.Game.Buy("wheat", 2));  // ↳ Ruft Ok mit v.Game.Buy("wheat", 2) auf
            cash -= 2 * v.Game.Cost("wheat");  // ↳ Zieht 2 * v.Game.Cost("wheat") von cash ab
            Supply(v, id);  // ↳ Ruft Supply auf
            if (i % 3 == 0) Work(v, id, "care");  // ↳ Ruft Work auf, falls i % 3 == 0
            Ok(v.Finish());  // ↳ Ruft Ok mit v.Finish() auf
            int expected = i % 4 == 3 ? 0 : 3;  // ↳ Initialisiert expected mit je nach i % 4 == 3 entweder 0 oder 3
            var flock = v.S.Flocks.Single();  // ↳ Initialisiert flock mit den eindeutigen Treffer aus v.S.Flocks
            Check(v.F.Reports[^1].Log.Eggs == expected && flock.Eggs.Count == expected, "Legepause");  // ↳ Prüft „Legepause“
            if (expected > 0)  // ↳ Führt den Zweig aus, wenn expected > 0
            {  // ↳ Beginn von Bedingung expected > 0
                Work(v, id, "collect");  // ↳ Ruft Work auf
                var offer = v.Offer(v.Market.Id, "egg", v.S.Lots.First().Q, expected)!;  // ↳ Initialisiert offer mit v.Offer(v.Market.Id, "egg", v.S.Lots.First…
                Ok(v.Ship(offer));  // ↳ Ruft Ok mit v.Ship(offer) auf
                RunOrders(v);  // ↳ Ruft RunOrders mit v auf
                cash += offer.Price;  // ↳ Ergänzt cash um offer.Price
                sold += offer.Units;  // ↳ Ergänzt sold um offer.Units
            }  // ↳ Ende von Bedingung expected > 0
            if (i % 7 == 6) v = Reload(v);  // ↳ Setzt v auf Reload(v), falls i % 7 == 6
            Check(v.F.Money == cash && v.Stock == 0 && v.S.Lots.Count == 0 && v.S.Spoiled == 0 &&  // ↳ Prüft „Langzeitbilanz“
                  v.F.Items["wheat"] == 0 && v.S.Water.Total == 2 * (i + 1), "Langzeitbilanz");  // ↳ Verknüpft die Teilausdrücke mit ==
        }  // ↳ Ende von Zählschleife
        Check(Reload(v).F.Reports.Count == 112 && v.F.Stats["eggs"] == sold &&  // ↳ Prüft „Langzeittest“
            v.F.Stats["sold"] == sold && sold == 270, "Langzeittest");  // ↳ Verknüpft die Teilausdrücke mit ==
        Console.WriteLine($"OK Legehennen · {nights} Nächte · {sold} Eier verkauft · {v.S.Water.Total} l Wasser · {cash} € Endbestand");  // ↳ Gibt $"OK Legehennen · {nights}… aus
    }  // ↳ Ende von MarketSeasons
}  // ↳ Ende von FlockTests
