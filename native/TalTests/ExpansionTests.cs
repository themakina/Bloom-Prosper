using Bloom;  // ↳ Importiert Bloom
using Tal;  // ↳ Importiert Tal

public static class ExpansionTests  // ↳ Definiert die Klasse ExpansionTests
{  // ↳ Beginn von ExpansionTests
    static void Check(bool success, string detail)  // ↳ Definiert die Aktion Check
    {  // ↳ Beginn von Check
        if (!success) throw new InvalidOperationException("Hofvergrößerung · " + detail);  // ↳ Bricht mit new InvalidOperationException… ab, falls !success
    }  // ↳ Ende von Check
    static void Ok(Result result) => Check(result.Ok, result.Message);  // ↳ Ok liefert Check(result.Ok, result.Message)
    static Cell Center(Parcel lot) => new(24 * lot.Key.X, 24 * lot.Key.Z);  // ↳ Center liefert eine neue Instanz mit (24 * lot.Key.X, 24 * lot.Key.Z)
    static void Drain(Valley v)  // ↳ Definiert die Aktion Drain
    {  // ↳ Beginn von Drain
        for (int n = 0; n < 800 && v.Busy; n++) v.Advance(.5);  // ↳ Wiederholt den Schritt, solange n < 800 && v.Busy
        Check(!v.Busy, "Grenzüberschreitender Auftrag hängt");  // ↳ Prüft „Grenzüberschreitender Auftrag hängt“
    }  // ↳ Ende von Drain

    public static void Run()  // ↳ Definiert die Aktion Run
    {  // ↳ Beginn von Run
        int felled = 0;  // ↳ Zählt die Höfe, auf denen ein zugekaufter Laubbaum entfernt wurde.
        foreach (uint seed in new uint[] { 263, 9331, 182971, 2357189 }) felled += Expand(seed);  // ↳ Verarbeitet jedes seed aus new uint[] { 263, 9331, 182971, 2357189 }
        Check(felled > 0, "Kein Laubbaum auf zugekauftem Grund");  // ↳ Der Abbau muss mindestens auf einem Hof wirklich stattfinden.
        Proven.Mark(ContentProof.Farm, "dekor.wood");  // ↳ BP-115.07 · Laubbaum erst nach dem Zukauf entfernbar, Abbau ohne Buchung und nach Laden erhalten.
        Console.WriteLine("OK Ein Hof · 4 Seeds · je 7 Zukäufe ohne Neubestand · gemeinsames Lager, Kasse, Person und 8-Beete-Zone nach Neustart · jeder weitere Zukauf um 50 % des Grundpreises teurer, Kaufjournal gleich der Summe");  // ↳ Gibt "OK Ein Hof · 4 Seeds · je 7… aus
        Console.WriteLine($"OK TESTNACHWEIS HOF · {Proven.Settle(ContentProof.Farm)} Katalogkarten mit Zukauf, Abbau auf eigenem Grund und Laden · Laubbaum auf {felled} von 4 Höfen entfernt");  // ↳ Vergleicht Nachweise und Durchläufe der Hofprobe.
    }  // ↳ Ende von Run

    static int Expand(uint seed)  // ↳ Liefert 1, wenn auf diesem Hof ein zugekaufter Laubbaum entfernt wurde.
    {  // ↳ Beginn von Expand
        var v = Valley.Create(seed, "Marten", true);  // ↳ Initialisiert v mit Valley.Create(seed, "Marten", true)
        v.F.Money = 2500; // Isolated land-purchase budget. Obtain real produce before expanding.  // ↳ Setzt v.F.Money auf 2500
        Cell origin = new(0, 0);  // ↳ Initialisiert origin mit eine neue Instanz mit (0, 0)
        Ok(v.Order("hoe", origin)); Drain(v);  // ↳ Ruft Ok mit v.Order("hoe", origin) auf
        Ok(v.Order("sow", origin, "radish")); Drain(v);  // ↳ Ruft Ok auf
        for (int n = 0; n < 2; n++)  // ↳ Wiederholt den Schritt, solange n < 2
        {  // ↳ Beginn von Zählschleife
            if (!v.Game.Wet(v.F.Tiles.Single())) { Ok(v.Order("water", origin)); Drain(v); }  // ↳ Führt den Zweig aus, wenn !v.Game.Wet(v.F.Tiles.Single())
            Ok(v.Finish());  // ↳ Ruft Ok mit v.Finish() auf
        }  // ↳ Ende von Zählschleife
        Ok(v.Order("harvest", origin)); Drain(v);  // ↳ Ruft Ok auf
        var stock = v.S.Lots.Single();  // ↳ Initialisiert stock mit den eindeutigen Treffer aus v.S.Lots
        var original = v.S.Sites.ToArray();  // ↳ Initialisiert original mit ein Array aus v.S.Sites
        var house = v.Home;  // ↳ Initialisiert house mit v.Home
        var well = v.Well;  // ↳ Initialisiert well mit v.Well
        var person = v.Player;  // ↳ Initialisiert person mit v.Player
        var account = v.F;  // ↳ Initialisiert account mit v.F
        var village = v.S.Land.Single(p => p.Owner == 1);  // ↳ Initialisiert village mit den eindeutigen Treffer aus v.S.Land
        var available = v.S.Land.Where(p => p.Owner == -1).ToArray();  // ↳ Initialisiert available mit ein Array aus v.S.Land.Where(p => p.Owner == -1)
        decimal cash = account.Money; int next = account.Next;  // ↳ Initialisiert cash mit account.Money
        Check(available.Length == 7 && !v.BuyLand(available.First(p => !v.Adjacent(p)).Key).Ok,  // ↳ Prüft „Unverbundene Parzelle erworben“
            "Unverbundene Parzelle erworben");  // ↳ Übergibt "Unverbundene Parzelle erworben"
        Check(!v.BuyLand(village.Key).Ok && !v.Dismantle(v.Market.Id).Ok, "Gemeindebesitz");  // ↳ Prüft „Gemeindebesitz“
        var trees = original.Where(b => b.Kind == "wood" && v.Land(b.At)?.Owner != 0).ToArray();  // ↳ Laubbäume außerhalb des eigenen Grunds vor dem Zukauf.
        Check(trees.All(b => v.Dismantle(b.Id).Message == "Das Objekt kann nicht abgebaut werden."), "Fremder Laubbaum entfernt");  // ↳ Vor dem Kauf bleibt jeder fremde Baum stehen.
        var centers = new List<Cell> { origin };  // ↳ Initialisiert centers mit ein neues Objekt vom Typ List<Cell>
        decimal spent = 0;  // ↳ Initialisiert spent mit 0
        for (int i = 0; i < available.Length; i++)  // ↳ Wiederholt den Schritt, solange i < available.Length
        {  // ↳ Beginn von Zählschleife
            var land = v.S.Land.First(p => p.Owner == -1 && v.Adjacent(p));  // ↳ Initialisiert land mit v.S.Land.First(p => p.Owner == -1 && v…
            var pos = Center(land);  // ↳ Initialisiert pos mit Center(land)
            Check(!v.Order("hoe", pos).Ok && !v.Build("shed", pos).Ok, "Vor Kauf bebaubar");  // ↳ Prüft „Vor Kauf bebaubar“
            // Every parcel after the first one costs half its base price more per parcel already added (BP-010).
            decimal price = v.LandPrice(land);  // ↳ Initialisiert price mit v.LandPrice(land)
            Check(price == Euro.Round(land.Price * (1 + Valley.LandStep * i)), "Grundstückspreis steigt je Zukauf");  // ↳ Prüft „Grundstückspreis steigt je Zukauf“
            Ok(v.BuyLand(land.Key));  // ↳ Ruft Ok mit v.BuyLand(land.Key) auf
            cash -= price;  // ↳ Zieht price von cash ab
            spent += price;  // ↳ Ergänzt spent um price
            centers.Add(pos);  // ↳ Ergänzt pos in centers
            Check(!v.BuyLand(land.Key).Ok && v.Land(pos)?.Owner == 0 &&  // ↳ Prüft „Doppelkauf oder falsche Grenze“
                  v.S.Land.Count(p => p.Owner == 0) == i + 2, "Doppelkauf oder falsche Grenze");  // ↳ Verknüpft die Teilausdrücke mit ==
            Check(ReferenceEquals(v.Player, person) && ReferenceEquals(v.F, account) &&  // ↳ Prüft „Zusätzlicher Hof beim Kauf“
                  v.S.Sites.Count == original.Length && v.F.Next == next, "Zusätzlicher Hof beim Kauf");  // ↳ Verknüpft die Teilausdrücke mit ==
            foreach (var b in original)  // ↳ Verarbeitet jedes b aus original
            {  // ↳ Beginn von Schleife über original
                var wanted = b.Kind == "wood" && v.Land(b.At)?.Owner == 0 ? b with { Owner = 0 } : b;  // ↳ Initialisiert wanted mit je nach b.Kind == "wood" && v… entweder b with { Owner =… oder b
                Check(v.By(b.Id) == wanted, "Geänderte ID, Lage oder unzulässiger Besitzwechsel");  // ↳ Prüft „Geänderte ID, Lage oder unzulässiger Besitzwechsel“
            }  // ↳ Ende von Schleife über original
            Check(v.F.Money == cash && v.S.Lots.Single() == stock && v.F.Stock(stock.K, stock.Q) == 1,  // ↳ Prüft „Falsche Abbuchung oder Lagerverlust“
                "Falsche Abbuchung oder Lagerverlust");  // ↳ Übergibt "Falsche Abbuchung oder Lagerverlust"
        }  // ↳ Ende von Zählschleife
        Check(v.F.Log.Expense["Grundstücke"] == spent && spent > available.Sum(x => x.Price), "Kaufjournal");  // ↳ Prüft „Kaufjournal“
        var bought = trees.FirstOrDefault(b => v.By(b.Id)?.Owner == 0);  // ↳ Ein Baum, der mit dem Zukauf zum Hof gekommen ist.
        if (bought != null)  // ↳ Nicht jeder Startwert hat einen Baum auf den zugekauften Flächen.
        {  // ↳ Beginn des Abbaus in einer Kopie, damit die folgenden Prüfungen denselben Hof sehen.
            var cut = ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Gleicher Spielstand ohne Rückwirkung auf v.
            decimal before = cut.F.Money;  // ↳ Kasse vor dem Abbau.
            Ok(cut.Dismantle(bought.Id));  // ↳ Auf eigenem Grund ist der Abbau erlaubt.
            cut = ValleyStore.Decode(ValleyStore.Encode(cut));  // ↳ Der Abbau muss das Laden überstehen.
            Check(cut.By(bought.Id) == null && cut.S.Sites.Count == original.Length - 1 && cut.F.Money == before &&  // ↳ Genau ein Objekt weniger, keine Buchung.
                  cut.Home == house && cut.Well == well, "Laubbaum auf eigenem Grund");  // ↳ Landhaus und Brunnen bleiben unberührt.
        }  // ↳ Ende des Abbaus.
        var town = village.Key;  // ↳ Initialisiert town mit village.Key
        var foreign = new Cell(town.X * 24 + 8, town.Z * 24);  // ↳ Initialisiert foreign mit ein neues Objekt vom Typ Cell
        Check(v.Land(foreign)?.Owner == 1 && !v.Order("hoe", foreign).Ok && !v.Build("lamp", foreign).Ok,  // ↳ Prüft „Dorf nach Erweiterung bebaubar“
            "Dorf nach Erweiterung bebaubar");  // ↳ Übergibt "Dorf nach Erweiterung bebaubar"
        foreach (var pos in centers.Skip(1)) Ok(v.Order("hoe", pos));  // ↳ Verarbeitet jedes pos aus centers.Skip(1)
        Drain(v);  // ↳ Ruft Drain mit v auf
        int[] beds = centers.Select(c => v.At(c)!.Id).ToArray();  // ↳ Initialisiert beds mit ein Array aus centers.Select(c => v.At(c)!.Id)
        Ok(v.Group(beds));  // ↳ Ruft Ok mit v.Group(beds) auf
        int needed = beds.Length - v.F.Seeds["radish"];  // ↳ Initialisiert needed mit beds.Length - v.F.Seeds["radish"]
        cash -= v.Game.PurchasePrice("radish",needed);  // ↳ Zieht v.Game.PurchasePrice("radish"… von cash ab
        Ok(v.Buy("radish", needed));  // ↳ Ruft Ok auf
        Ok(v.GroupOrder(v.S.Zones.Single().Id, "sow"));  // ↳ Ruft Ok auf
        v.Advance(.2);  // ↳ Rückt die Simulation um .2 vor
        var restored = ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Initialisiert restored mit ValleyStore.Decode(ValleyStore.Encode(v))
        Drain(restored);  // ↳ Ruft Drain mit restored auf
        var end = ValleyStore.Decode(ValleyStore.Encode(restored));  // ↳ Initialisiert end mit ValleyStore.Decode(ValleyStore.Encode…
        Check(end.Home == house && end.Well == well && end.S.Sites.Count == original.Length + 7 &&  // ↳ Prüft „Neuer Hof nach Laden“
              end.Player.Id == person.Id && end.Player.Name == person.Name && end.S.Male &&  // ↳ Verknüpft die Teilausdrücke mit ==
              end.S.Land.SequenceEqual(v.S.Land) && end.S.People.Count == v.S.People.Count, "Neuer Hof nach Laden");  // ↳ Ruft end.S.Land.SequenceEqual mit v.S.Land auf
        Proven.Mark(ContentProof.Farm, "bau.hut");  // ↳ BP-115.07 · Landhaus bleibt Mittelpunkt des erweiterten Hofs, auch nach dem Laden.
        Check(end.S.Zones.Single().Beds.SequenceEqual(beds.Order()) && beds.All(id => end.F.Find(id)?.Crop == "radish")  // ↳ Prüft „Gruppenarbeit, Geld oder Vorräte nach Laden“
            && end.F.Seeds["radish"] == 0 && end.F.Money == cash && end.S.Lots.Single() == stock && end.Stock == 1,  // ↳ Ergänzt die Argumente von Check
            "Gruppenarbeit, Geld oder Vorräte nach Laden");  // ↳ Übergibt "Gruppenarbeit, Geld oder Vorräte nach…
        return bought != null ? 1 : 0;  // ↳ Meldet, ob der Abbau auf diesem Hof geprüft wurde.
    }  // ↳ Ende von Expand
}  // ↳ Ende von ExpansionTests
