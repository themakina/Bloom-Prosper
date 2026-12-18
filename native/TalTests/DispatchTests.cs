using Bloom;  // ↳ Importiert Bloom
using Tal;  // ↳ Importiert Tal

public static class DispatchTests  // ↳ Definiert die Klasse DispatchTests
{  // ↳ Beginn von DispatchTests
    static void Check(bool ok, string detail)  // ↳ Definiert die Aktion Check
    {  // ↳ Beginn von Check
        if (!ok) throw new InvalidOperationException("Marktlieferung · " + detail);  // ↳ Bricht mit new InvalidOperationException… ab, falls !ok
    }  // ↳ Ende von Check

    static void Do(Result r) => Check(r.Ok, r.Message);  // ↳ Do liefert Check(r.Ok, r.Message)
    static Valley Reload(Valley v) => ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Reload liefert ValleyStore.Decode(ValleyStore.Encode(v))
    static void Until(Valley v, Func<bool> ready, string detail)  // ↳ Definiert die Aktion Until
    {  // ↳ Beginn von Until
        for (int i = 0; i < 4000 && !ready(); i++) v.Advance(.05);  // ↳ Wiederholt den Schritt, solange i < 4000 && !ready()
        Check(ready(), detail + " · " + v.Message);  // ↳ Prüft ready()
    }  // ↳ Ende von Until

    static void Drain(Valley v) =>  // ↳ Drain liefert Until(v, () => !v.Busy && v.Player.Next ==…
        Until(v, () => !v.Busy && v.Player.Next == null && v.Helper.Next == null, "Arbeitsende");  // ↳ Ruft Until auf

    // Only the test budget is injected. The two hens lay on different days.
    // Collect the fresh egg first so the older one is still in the other nest.
    static Valley TwoNests()  // ↳ Definiert TwoNests mit Rückgabetyp Valley
    {  // ↳ Beginn von TwoNests
        var v = Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        v.F.Money = 500;  // ↳ Setzt v.F.Money auf 500
        Do(v.Build("coop", new(-8, -3), 2));  // ↳ Ruft Do auf
        Do(v.Build("coop", new(4, 1)));  // ↳ Ruft Do auf
        Do(v.Game.Buy("wheat", 2));  // ↳ Ruft Do mit v.Game.Buy("wheat", 2) auf
        foreach (var flock in v.S.Flocks)  // ↳ Verarbeitet jedes flock aus v.S.Flocks
        {  // ↳ Beginn von Schleife über v.S.Flocks
            foreach (string task in new[] { "hen", "feed", "water" })  // ↳ Verarbeitet jedes task aus new[] { "hen", "feed", "water" }
            {  // ↳ Beginn von Schleife über new[] { "hen", "feed",…
                Do(v.Poultry(flock.Id, task));  // ↳ Ruft Do auf
                Drain(v);  // ↳ Ruft Drain mit v auf
            }  // ↳ Ende von Schleife über new[] { "hen", "feed",…
            Do(v.Finish());  // ↳ Ruft Do mit v.Finish() auf
        }  // ↳ Ende von Schleife über v.S.Flocks
        Do(v.Poultry(v.S.Flocks[1].Id, "collect"));  // ↳ Ruft Do auf
        Drain(v);  // ↳ Ruft Drain mit v auf
        var nest = v.S.Flocks[0];  // ↳ Initialisiert nest mit v.S.Flocks[0]
        var older = nest.Eggs.Single();  // ↳ Initialisiert older mit den eindeutigen Treffer aus nest.Eggs
        var fresh = v.S.Lots.Single();  // ↳ Initialisiert fresh mit den eindeutigen Treffer aus v.S.Lots
        Check(fresh.K == "egg" && fresh.Day == 3 && older.Day == 2 && fresh.Q == older.Q &&  // ↳ Prüft „Zwei Legetage gleicher Güte erforderlich“
              v.AvailableStock(fresh.K, fresh.Q) == 1, "Zwei Legetage gleicher Güte erforderlich");  // ↳ Verknüpft die Teilausdrücke mit ==
        Do(v.Order("walk", v.By(nest.Id)!.Door));  // ↳ Ruft Do auf
        Drain(v);  // ↳ Ruft Drain mit v auf
        Do(v.Hire());  // ↳ Ruft Do mit v.Hire() auf
        return Reload(v);  // ↳ Liefert Reload(v)
    }  // ↳ Ende von TwoNests

    static Trade Dispatch(Valley v, Lot lot, bool staff)  // ↳ Definiert Dispatch mit Rückgabetyp Trade
    {  // ↳ Beginn von Dispatch
        var quote = v.Offer(v.Market.Id, lot.K, lot.Q, 1, staff)  // ↳ Initialisiert quote mit v.Offer(v.Market.Id,… oder ersatzweise throw new InvalidOpe…
            ?? throw new InvalidOperationException("Verkaufsangebot fehlt");  // ↳ Ergänzt den Wert für quote
        Do(v.Ship(quote));  // ↳ Ruft Do mit v.Ship(quote) auf
        Check(v.AvailableStock(lot.K, lot.Q) == 0, "Ware vor Abholung nicht reserviert");  // ↳ Prüft „Ware vor Abholung nicht reserviert“
        var seller = staff ? v.Helper : v.Player;  // ↳ Initialisiert seller mit je nach staff entweder v.Helper oder v.Player
        Until(v, () => seller.Jobs.FirstOrDefault()?.Tool == "sell" && seller.Next != null &&  // ↳ Ruft Until auf
              seller.At != v.Home.Door && seller.Alpha is > .2 and < .8, "Verkauf auf dem Marktweg");  // ↳ Verknüpft die Teilausdrücke mit !=
        return quote;  // ↳ Liefert quote
    }  // ↳ Ende von Dispatch

    static void OlderEggArrivesLater(Valley v)  // ↳ Definiert die Aktion OlderEggArrivesLater
    {  // ↳ Beginn von OlderEggArrivesLater
        var fresh = v.S.Lots.Single();  // ↳ Initialisiert fresh mit den eindeutigen Treffer aus v.S.Lots
        decimal cash = v.F.Money;  // ↳ Initialisiert cash mit v.F.Money
        var quote = Dispatch(v, fresh, true);  // ↳ Initialisiert quote mit Dispatch(v, fresh, true)
        Do(v.Poultry(v.S.Flocks[0].Id, "collect"));  // ↳ Ruft Do auf
        Until(v, () => v.Player.Jobs.Count == 0, "Älteres Ei nicht eingelagert");  // ↳ Ruft Until auf
        var older = v.S.Lots.Single(l => l.Id != fresh.Id);  // ↳ Initialisiert older mit den eindeutigen Treffer aus v.S.Lots
        Check(v.Selling && v.Stock == 2 && v.AvailableStock("egg", fresh.Q) == 1 && older.Until < fresh.Until &&  // ↳ Prüft „Einlagerung muss nach Abholung und vor Verkauf liegen“
              v.S.Lots.Contains(fresh), "Einlagerung muss nach Abholung und vor Verkauf liegen");  // ↳ Sucht fresh in v.S.Lots
        v = Reload(v);  // ↳ Setzt v auf Reload(v)
        // In a separate branch, only the egg left at home may be claimed during Mira's return.
        var parallel = Reload(v);  // ↳ Initialisiert parallel mit Reload(v)
        parallel.Cancel(true);  // ↳ Ruft parallel.Cancel mit true auf
        var other = parallel.Offer(parallel.Market.Id, "egg", fresh.Q, 2)  // ↳ Initialisiert other mit parallel.Offer… oder ersatzweise throw new InvalidOpe…
            ?? throw new InvalidOperationException("Freies Ei nicht verfügbar");  // ↳ Ergänzt den Wert für other
        Check(other.Units == 1, "Ei auf Rückfahrt erneut angeboten");  // ↳ Prüft „Ei auf Rückfahrt erneut angeboten“
        Do(parallel.Ship(other));  // ↳ Ruft Do mit parallel.Ship(other) auf
        parallel = Reload(parallel);  // ↳ Setzt parallel auf Reload(parallel)
        Check(parallel.AvailableStock("egg", fresh.Q) == 0, "Doppelt beanspruchte Ware");  // ↳ Prüft „Doppelt beanspruchte Ware“
        Drain(parallel);  // ↳ Ruft Drain mit parallel auf
        Check(parallel.S.Lots.Single() == fresh && parallel.F.Money == cash + other.Price,  // ↳ Prüft „Getrennte Lieferungen vermischt“
              "Getrennte Lieferungen vermischt");  // ↳ Übergibt "Getrennte Lieferungen vermischt"
        Drain(v);  // ↳ Ruft Drain mit v auf
        Check(v.F.Money == cash + quote.Price && v.S.Trips == 1 &&  // ↳ Prüft „Mira hat eine nachträglich eingelagerte Charge verkauft“
              v.S.Lots.Single() == older && v.AvailableStock("egg", fresh.Q) == 1,  // ↳ Verknüpft die Teilausdrücke mit ==
              "Mira hat eine nachträglich eingelagerte Charge verkauft");  // ↳ Übergibt "Mira hat eine nachträglich eingelagerte…
        while (v.F.Day <= older.Until) Do(v.Finish());  // ↳ Wiederholt den Block, solange v.F.Day <= older.Until
        Check(v.Stock == 0 && v.S.Spoiled == 1 && v.F.Stats["sold"] == 1,  // ↳ Prüft v.Stock == 0 && v.S.Spoiled == 1…
              "Das zurückgebliebene Ei muss zum ursprünglichen Termin verderben");  // ↳ Übergibt "Das zurückgebliebene Ei muss zum…
    }  // ↳ Ende von OlderEggArrivesLater

    static void ReturnAfterCancel(Valley v, bool staff)  // ↳ Definiert die Aktion ReturnAfterCancel
    {  // ↳ Beginn von ReturnAfterCancel
        var lot = v.S.Lots.Single();  // ↳ Initialisiert lot mit den eindeutigen Treffer aus v.S.Lots
        decimal cash = v.F.Money;  // ↳ Initialisiert cash mit v.F.Money
        var quote = Dispatch(v, lot, staff);  // ↳ Initialisiert quote mit Dispatch(v, lot, staff)
        decimal wallet = v.S.People[quote.Buyer].Wallet;  // ↳ Initialisiert wallet mit v.S.People[quote.Buyer].Wallet
        Agent Seller() => staff ? v.Helper : v.Player;  // ↳ Definiert die lokale Funktion Seller
        void Unpaid() => Check(v.F.Money == cash && v.S.People[quote.Buyer].Wallet == wallet &&  // ↳ Definiert die lokale Funktion Unpaid
            v.S.People[quote.Buyer].Visits == 0 && v.F.Stats["sold"] == 0 &&  // ↳ Verknüpft die Teilausdrücke mit ==
            v.Stock == 1 && v.S.Lots.Single() == lot, "Abbruch verändert Bestand oder Kasse");  // ↳ Verknüpft die Teilausdrücke mit ==
        void Returning()  // ↳ Definiert die lokale Funktion Returning
        {  // ↳ Beginn von Returning
            Unpaid();  // ↳ Ruft Unpaid auf
            Check(Seller().Jobs.Single().Tool == "return" && Seller().Jobs[0].Goal == v.Home.Door &&  // ↳ Prüft „Ware auf dem Rückweg doppelt verfügbar“
                v.AvailableStock(lot.K, lot.Q) == 0 && !v.Finish().Ok &&  // ↳ Verknüpft die Teilausdrücke mit ==
                v.Offer(v.Market.Id, lot.K, lot.Q, 1, !staff) == null,  // ↳ Verknüpft die Teilausdrücke mit ==
                "Ware auf dem Rückweg doppelt verfügbar");  // ↳ Übergibt "Ware auf dem Rückweg doppelt verfügbar"
        }  // ↳ Ende von Returning

        Check(v.AvailableStock(lot.K, lot.Q) == 0, "Verkaufsware ist frei");  // ↳ Prüft „Verkaufsware ist frei“
        v = Reload(v);  // ↳ Setzt v auf Reload(v)
        v.Cancel(staff);  // ↳ Ruft v.Cancel mit staff auf
        v = Reload(v);  // ↳ Setzt v auf Reload(v)
        Returning();  // ↳ Ruft Returning auf
        Until(v, () => Seller().At == v.Home.Door && Seller().Work > 0, "Entladen am Haus");  // ↳ Ruft Until auf
        v = Reload(v);  // ↳ Setzt v auf Reload(v)
        Returning();  // ↳ Ruft Returning auf
        Drain(v);  // ↳ Ruft Drain mit v auf
        v = Reload(v);  // ↳ Setzt v auf Reload(v)
        Unpaid();  // ↳ Ruft Unpaid auf
        Check(Seller().At == v.Home.Door && v.AvailableStock(lot.K, lot.Q) == 1 &&  // ↳ Prüft „Rückgabe nicht wieder verkäuflich“
              v.Offer(v.Market.Id, lot.K, lot.Q, 1, !staff) != null,  // ↳ Verknüpft die Teilausdrücke mit !=
              "Rückgabe nicht wieder verkäuflich");  // ↳ Übergibt "Rückgabe nicht wieder verkäuflich"
    }  // ↳ Ende von ReturnAfterCancel

    public static void Run()  // ↳ Definiert die Aktion Run
    {  // ↳ Beginn von Run
        var farm = TwoNests();  // ↳ Initialisiert farm mit TwoNests()
        OlderEggArrivesLater(Reload(farm));  // ↳ Ruft OlderEggArrivesLater mit Reload(farm) auf
        ReturnAfterCancel(Reload(farm), false);  // ↳ Ruft ReturnAfterCancel auf
        ReturnAfterCancel(Reload(farm), true);  // ↳ Ruft ReturnAfterCancel auf
        Console.WriteLine("OK Marktlieferung · Chargenbindung, Verderb, Rücktransport und Freigabe am Haus");  // ↳ Gibt "OK Marktlieferung ·… aus
    }  // ↳ Ende von Run
}  // ↳ Ende von DispatchTests
