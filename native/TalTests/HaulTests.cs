using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public static class HaulTests  // ↳ Definiert die Klasse HaulTests
{  // ↳ Beginn von HaulTests
    const double Tick = .025;  // ↳ Initialisiert Tick mit .025

    static void Check(bool ok, string detail)  // ↳ Definiert die Aktion Check
    {  // ↳ Beginn von Check
        if (!ok) throw new InvalidOperationException("Warentransport · " + detail);  // ↳ Bricht mit new InvalidOperationException… ab, falls !ok
    }  // ↳ Ende von Check

    static void Do(Result r) => Check(r.Ok, r.Message);  // ↳ Do liefert Check(r.Ok, r.Message)

    static void Until(Valley v, Func<bool> arrived, string situation)  // ↳ Definiert die Aktion Until
    {  // ↳ Beginn von Until
        for (int i = 0; i < 12000 && !arrived(); i++) v.Advance(Tick);  // ↳ Wiederholt den Schritt, solange i < 12000 && !arrived()
        Check(arrived(), situation + " nicht erreicht · " + v.Message);  // ↳ Prüft arrived()
    }  // ↳ Ende von Until

    static void Drain(Valley v) =>  // ↳ Drain liefert Until(v, () => !v.Busy && v.Player.Next ==…
        Until(v, () => !v.Busy && v.Player.Next == null && v.Helper.Next == null, "Arbeitsende");  // ↳ Ruft Until auf

    static Valley Reload(Valley v)  // ↳ Definiert Reload mit Rückgabetyp Valley
    {  // ↳ Beginn von Reload
        var bytes = ValleyStore.Encode(v);  // ↳ Initialisiert bytes mit ValleyStore.Encode(v)
        var copy = ValleyStore.Decode(bytes);  // ↳ Initialisiert copy mit ValleyStore.Decode(bytes)
        Check(bytes.SequenceEqual(ValleyStore.Encode(copy)), "Abweichung beim Laden");  // ↳ Prüft „Abweichung beim Laden“
        return copy;  // ↳ Liefert copy
    }  // ↳ Ende von Reload

    static bool Moving(Agent a, string tool) =>  // ↳ Moving liefert a.Next.HasValue && a.Alpha is > 0 and < 1…
        a.Next.HasValue && a.Alpha is > 0 and < 1 && a.Jobs.FirstOrDefault()?.Tool == tool;  // ↳ Verknüpft die Teilausdrücke mit &&

    static Valley FirstHarvest()  // ↳ Definiert FirstHarvest mit Rückgabetyp Valley
    {  // ↳ Beginn von FirstHarvest
        var v = Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        var p = new Cell(0, 0);  // ↳ Initialisiert p mit ein neues Objekt vom Typ Cell
        Do(v.Order("hoe", p)); Drain(v);  // ↳ Ruft Do mit v.Order("hoe", p) auf
        Do(v.Order("sow", p, "radish")); Drain(v);  // ↳ Ruft Do auf
        Do(v.Order("water", p)); Drain(v);  // ↳ Ruft Do mit v.Order("water", p) auf
        Do(v.Finish()); Do(v.Finish());  // ↳ Ruft Do mit v.Finish() auf
        Do(v.Hire());  // ↳ Ruft Do mit v.Hire() auf
        Do(v.Order("harvest", p));  // ↳ Ruft Do mit v.Order("harvest", p) auf
        Do(v.Order("walk", v.Well.Door));  // ↳ Ruft Do auf
        Until(v, () => Moving(v.Player, "deliver"), "Einlagerung");  // ↳ Ruft Until auf
        var lot = v.S.Lots.Single();  // ↳ Initialisiert lot mit den eindeutigen Treffer aus v.S.Lots
        Check(lot.K == "radish" && lot.N == 1 && v.Stock == 1 &&  // ↳ Prüft „Ware auf dem Rückweg verfügbar“
              v.AvailableStock(lot.K, lot.Q) == 0, "Ware auf dem Rückweg verfügbar");  // ↳ Verknüpft die Teilausdrücke mit ==
        foreach (bool staff in new[] { false, true })  // ↳ Verarbeitet jedes staff aus new[] { false, true }
            Check(v.Offer(v.Market.Id, lot.K, lot.Q, 1, staff) == null, "Verkauf vor Einlagerung");  // ↳ Prüft „Verkauf vor Einlagerung“
        Check(!v.Finish().Ok, "Tageswechsel mitten im Transport");  // ↳ Prüft „Tageswechsel mitten im Transport“

        v = Reload(v);  // ↳ Setzt v auf Reload(v)
        Check(Moving(v.Player, "deliver") && v.AvailableStock(lot.K, lot.Q) == 0,  // ↳ Prüft „Rückweg beim Laden verloren“
              "Rückweg beim Laden verloren");  // ↳ Übergibt "Rückweg beim Laden verloren"
        v.Cancel();  // ↳ Ruft v.Cancel auf
        Check(v.Player.Jobs.Count == 1 && v.Player.Jobs[0].Tool == "deliver" &&  // ↳ Prüft v.Player.Jobs.Count == 1 && v…
              v.Player.Jobs[0].Goal == v.Home.Door && v.AvailableStock(lot.K, lot.Q) == 0,  // ↳ Verknüpft die Teilausdrücke mit ==
              "Abbruch darf die Ernte weder verlieren noch ins Lager versetzen");  // ↳ Übergibt "Abbruch darf die Ernte weder verlieren…
        v = Reload(v);  // ↳ Setzt v auf Reload(v)
        Drain(v);  // ↳ Ruft Drain mit v auf
        Check(v.Player.At == v.Home.Door && v.Stock == 1 && v.S.Lots.Single() == lot &&  // ↳ Prüft „Einlagerung unvollständig“
              v.AvailableStock(lot.K, lot.Q) == 1, "Einlagerung unvollständig");  // ↳ Verknüpft die Teilausdrücke mit ==
        // Start at the market. A direct trip would now measure zero metres.
        Do(v.Order("walk", v.Market.Door)); Drain(v);  // ↳ Ruft Do auf
        Check(v.Player.At == v.Market.Door, "Ausgangsort am Markt");  // ↳ Prüft „Ausgangsort am Markt“
        return Reload(v);  // ↳ Liefert Reload(v)
    }  // ↳ Ende von FirstHarvest

    static double Metres(Valley v, Cell start, Cell goal)  // ↳ Definiert Metres mit Rückgabetyp double
    {  // ↳ Beginn von Metres
        var route = v.Map.Find(start, goal) ?? throw new InvalidOperationException("Weg fehlt");  // ↳ Initialisiert route mit v.Map.Find(start,… oder ersatzweise throw new InvalidOpe…
        double sum = 0;  // ↳ Initialisiert sum mit 0
        foreach (var step in route)  // ↳ Verarbeitet jedes step aus route
        {  // ↳ Beginn von Schleife über route
            sum += start.X == step.X || start.Z == step.Z ? 1 : Math.Sqrt(2);  // ↳ Ergänzt sum um start.X == step.X || start.Z =…
            start = step;  // ↳ Setzt start auf step
        }  // ↳ Ende von Schleife über route
        return sum;  // ↳ Liefert sum
    }  // ↳ Ende von Metres

    static void Sale(Valley v, bool staff)  // ↳ Definiert die Aktion Sale
    {  // ↳ Beginn von Sale
        Agent Seller() => staff ? v.Helper : v.Player;  // ↳ Definiert die lokale Funktion Seller
        var lot = v.S.Lots.Single();  // ↳ Initialisiert lot mit den eindeutigen Treffer aus v.S.Lots
        var offer = v.Offer(v.Market.Id, lot.K, lot.Q, 1, staff)  // ↳ Initialisiert offer mit v.Offer(v.Market.Id,… oder ersatzweise throw new InvalidOpe…
            ?? throw new InvalidOperationException("Eingelagerte Ware nicht verkäuflich");  // ↳ Ergänzt den Wert für offer
        decimal cash = v.F.Money, wallet = v.S.People[offer.Buyer].Wallet;  // ↳ Legt cash, wallet vom Typ decimal an
        var begin = v.F.Played;  // ↳ Initialisiert begin mit v.F.Played
        double travelled = Seller().Metres;  // ↳ Initialisiert travelled mit Seller().Metres
        double viaHome = Metres(v, Seller().At, v.Home.Door) + Metres(v, v.Home.Door, v.Market.Door);  // ↳ Initialisiert viaHome mit Metres(v, Seller().At, v.Home.Door) +…
        Check(Math.Abs(offer.Metres - viaHome) < 1e-6, "Weg zum Lager fehlt im Angebot");  // ↳ Prüft „Weg zum Lager fehlt im Angebot“
        Do(v.Ship(offer));  // ↳ Ruft Do mit v.Ship(offer) auf
        Check(Seller().Jobs.Select(j => j.Tool).SequenceEqual(new[] { "load", "sell" }) &&  // ↳ Prüft „Falsche Reihenfolge der Verkaufswege“
              Seller().Jobs[0].Goal == v.Home.Door && Seller().Jobs[1].Goal == v.Market.Door,  // ↳ Verknüpft die Teilausdrücke mit ==
              "Falsche Reihenfolge der Verkaufswege");  // ↳ Übergibt "Falsche Reihenfolge der Verkaufswege"
        Check(v.Reserved == 1 && !v.Ship(offer).Ok, "Doppelte Reservierung");  // ↳ Prüft „Doppelte Reservierung“
        foreach (string phase in new[] { "load", "sell" })  // ↳ Verarbeitet jedes phase aus new[] { "load", "sell" }
        {  // ↳ Beginn von Schleife über new[] { "load", "sell" }
            Until(v, () => Moving(Seller(), phase), phase);  // ↳ Ruft Until auf
            Check(v.WorkReceipts.Sale==0,phase+" · unterwegs noch keine Verkaufsbestätigung");  // ↳ Abholung und Verkauf sind getrennte Schritte.
            v = Reload(v);  // ↳ Setzt v auf Reload(v)
            Check(Moving(Seller(), phase) && v.Reserved == 1 && v.F.Money == cash &&  // ↳ Prüft Moving(Seller(), phase) && v…
                  v.S.People[offer.Buyer].Wallet == wallet && v.Stock == 1 && !v.Finish().Ok,  // ↳ Verknüpft die Teilausdrücke mit ==
                  phase + " · Buchung vor beiden Ankünften");  // ↳ Übergibt phase + " · Buchung vor beiden Ankünften"
            Check(!v.Ship(offer).Ok, phase + " · Auftrag mehrfach angenommen");  // ↳ Prüft !v.Ship(offer).Ok

            // Branch off from each checkpoint. The successful delivery uses the original clock.
            var stop = Reload(v);  // ↳ Initialisiert stop mit Reload(v)
            stop.Cancel(staff);  // ↳ Ruft stop.Cancel mit staff auf
            stop = Reload(stop);  // ↳ Setzt stop auf Reload(stop)
            Drain(stop);  // ↳ Ruft Drain mit stop auf
            Check(stop.WorkReceipts.Sale==0,"Kein Verkauf beim Abbruch");  // ↳ Der Rückweg darf keine Übergabebestätigung auslösen.
            Check(stop.F.Money == cash && stop.F.Stats["sold"] == 0 &&  // ↳ Prüft stop.F.Money == cash && stop.F…
                  stop.S.People[offer.Buyer].Wallet == wallet && stop.S.People[offer.Buyer].Visits == 0 &&  // ↳ Verknüpft die Teilausdrücke mit ==
                  stop.Reserved == 0 && !stop.Selling && stop.S.Trips == 0 &&  // ↳ Verknüpft die Teilausdrücke mit ==
                  stop.S.Lots.Single() == lot && stop.AvailableStock(lot.K, lot.Q) == 1 &&  // ↳ Verknüpft die Teilausdrücke mit ==
                  stop.Offer(stop.Market.Id, lot.K, lot.Q, 1, staff) != null,  // ↳ Verknüpft die Teilausdrücke mit !=
                  phase + " · Abbruch hat bezahlt, Ware verloren oder Schicht verbraucht");  // ↳ Übergibt phase + " · Abbruch hat bezahlt, Ware…
        }  // ↳ Ende von Schleife über new[] { "load", "sell" }
        Drain(v);  // ↳ Ruft Drain mit v auf
        Check(v.WorkReceipts==(0,0,1),"Genau eine Verkaufsbestätigung bei Zahlung");  // ↳ Gilt für eigene Übergabe und Aushilfe.
        double lag = (v.F.Played - begin) * Valley.ClockRate - offer.Minutes;  // ↳ Initialisiert lag mit (v.F.Played - begin) * Valley.ClockRate -…
        Check(Math.Abs(Seller().Metres - travelled - viaHome) < 1e-6 &&  // ↳ Prüft Math.Abs(Seller().Metres -…
              lag >= -.11 && lag <= .31, $"Laufstrecke oder Übergabezeit · Differenz {lag:F3} min");  // ↳ Verknüpft die Teilausdrücke mit >=
        v = Reload(v); v.Advance(10);  // ↳ Setzt v auf Reload(v)
        Check(v.WorkReceipts==(0,0,0),"Kein Verkaufshinweis nach dem Laden");  // ↳ Ein alter Erlös erscheint nicht noch einmal.
        Check(v.F.Money == cash + offer.Price && v.S.People[offer.Buyer].Wallet == wallet - offer.Price &&  // ↳ Prüft „Übergabe nicht genau einmal gebucht“
              v.S.People[offer.Buyer].Visits == 1 && v.F.Stats["sold"] == 1 &&  // ↳ Verknüpft die Teilausdrücke mit ==
              v.Stock == 0 && v.S.Lots.Count == 0 && v.Reserved == 0 && v.S.Trips == (staff ? 1 : 0),  // ↳ Verknüpft die Teilausdrücke mit ==
              "Übergabe nicht genau einmal gebucht");  // ↳ Übergibt "Übergabe nicht genau einmal gebucht"
    }  // ↳ Ende von Sale

    static void HandoverBalance(){  // ↳ BP-066.07 und BP-115.03 prüfen dieselben Tomaten auf drei konkurrierenden Wegen.
        var v=Valley.Create(263);v.F.Money=500;  // ↳ Finanziert Küche und Schicht vor dem Kassenvergleich.
        Do(v.Build("kitchen",new(4,1)));Do(v.Hire());  // ↳ Mira kann unabhängig vom eigenen Küchenweg verkaufen.
        var recipe=Valley.Content.Goods["sauce"];int stove=v.S.Workshops.Single().Id;  // ↳ Verwendet die echte Rezeptmenge und den gebauten Herd.
        FarmFixtures.Stock(v,"tomato",recipe.Count);  // ↳ Nur eine vollständige Portion derselben Güte ist vorrätig.
        var terms=v.DealQuote("tomato");Do(v.SignDeal(terms));  // ↳ Der Liefervertrag prognostiziert die Ware, er sperrt sie nicht.
        var offer=v.Offer(v.Market.Id,"tomato",1,1,true)??throw new InvalidOperationException("Tomatenverkauf für Mira fehlt");  // ↳ Bereits eine Tomate weniger verhindert das ganze Rezept.
        var lots=v.S.Lots.ToArray();decimal cash=v.F.Money,wallet=v.S.People[offer.Buyer].Wallet;  // ↳ Hält Reihenfolge und beide Kassen vor dem ersten Auftrag fest.
        void Unchanged(Func<Result> attempt,string why){  // ↳ Prüft die vollständige Ablehnung einschließlich Arbeitszeit und offener Aufträge.
            var before=ValleyStore.Encode(v);  // ↳ Erfasst auch Vertragsfristen und den Rest der Ladung.
            Check(!attempt().Ok&&before.SequenceEqual(ValleyStore.Encode(v)),why);  // ↳ Eine Ablehnung darf weder buchen noch den Auftrag verschieben.
        }  // ↳ Ende der Gegenprobe ohne Zeitfortschritt.
        Unchanged(()=>v.SignDeal(terms),"Zweiter Vertrag trotz laufender Zusage");  // ↳ Bewahrt die Begrenzung auf einen Liefervertrag.
        Do(v.Prepare(stove,"sauce",1));v=Reload(v);  // ↳ Die Zutaten sind bereits vor Ankunft am Herd vorgemerkt.
        Check(v.DealStock("tomato",1)==0&&v.F.Money==cash&&v.S.Lots.SequenceEqual(lots),"Küchenweg ohne Vorabbuchung");  // ↳ Die Prognose verliert die Zutaten, der Bestand bleibt erhalten.
        Unchanged(()=>v.Ship(offer),"Mira verwendet die inzwischen vorgemerkten Zutaten");  // ↳ Das frühere Angebot muss erneut geprüft werden.
        v.Cancel();Drain(v);v=Reload(v);  // ↳ Gibt die noch nicht verarbeiteten Tomaten wieder frei.
        Check(v.DealStock("tomato",1)==lots.Length&&v.F.Money==cash&&v.F.Kitchen.Count==0,"Küchenabbruch vor Verbrauch");  // ↳ Der gesamte Vorrat steht wieder zur Verfügung.
        var begin=v.F.Played;Do(v.Ship(offer));  // ↳ Startet den zuvor abgewiesenen Verkauf erst nach tatsächlicher Freigabe.
        Until(v,()=>Moving(v.Helper,"sell"),"Tomate auf Miras Marktweg");v=Reload(v);  // ↳ Speichert nach der Abholung und vor der Bezahlung.
        Check(v.DealStock("tomato",1)==lots.Length-1&&v.CheckCooking(stove,"sauce",1).Bound==1&&v.F.Money==cash,"Genau eine Tomate unterwegs");  // ↳ Beide Abnehmer sehen dieselbe Lücke.
        Unchanged(()=>v.Prepare(stove,"sauce",1),"Küche nutzt Miras Ladung");  // ↳ Auch die umgekehrte Reihenfolge darf keine Zutat doppelt vergeben.
        Unchanged(()=>v.Ship(offer),"Doppelklick während des Marktwegs");  // ↳ Ein zweiter Klick darf die Restliste nicht verkürzen.
        var sale=Reload(v);v.Cancel(true);v=Reload(v);  // ↳ Vergleicht Rückweg und echte Übergabe vom selben beladenen Stand aus.
        Check(v.DealStock("tomato",1)==lots.Length-1&&v.Helper.Jobs.Single().Tool=="return","Abgesagte Ware vor Rückkehr frei");  // ↳ Solange die Ware unterwegs ist, bleibt sie gebunden.
        Unchanged(()=>v.Prepare(stove,"sauce",1),"Zugriff auf die Rückladung");  // ↳ Der Herd darf nicht vor der Einlagerung beginnen.
        Drain(v);v=Reload(v);  // ↳ Erst die Rückgabe beendet die Reservierung.
        Check(v.S.Lots.SequenceEqual(lots)&&v.F.Money==cash&&v.S.People[offer.Buyer].Wallet==wallet&&v.DealStock("tomato",1)==lots.Length,"Rückgabe ohne Umsatz");  // ↳ Die Ladung kommt vollständig und unbezahlt zurück.
        var returned=v.F.Played;Do(v.Prepare(stove,"sauce",1));Drain(v);v=Reload(v);  // ↳ Setzt die freigegebene Ware tatsächlich am Herd ein.
        Check(v.F.Played>returned&&v.F.Money==cash-recipe.Cost&&v.Stock==0&&v.F.Kitchen.Single().K=="sauce"&&v.DealStock("tomato",1)==0,"Soße einmal nach Rückgabe");  // ↳ Die Küche kostet Geld und Arbeitszeit, der Vertrag verliert genau diese Zutaten.
        v=sale;Drain(v);v=Reload(v);  // ↳ Im zweiten Verlauf schließt Mira die zugesagte Übergabe ab.
        double lag=(v.F.Played-begin)*Valley.ClockRate-offer.Minutes;  // ↳ Vergleicht die tatsächlich verstrichene Spielzeit mit beiden Anfahrten und Übergabe.
        Check(lag is >=-.11 and <=.31&&v.F.Money==cash+offer.Price&&v.S.People[offer.Buyer].Wallet==wallet-offer.Price&&  // ↳ Beide Geldänderungen müssen dem bestätigten Preis entsprechen.
            v.S.Lots.SequenceEqual(lots.Skip(1))&&v.Reserved==0&&v.DealStock("tomato",1)==lots.Length-1&&v.S.Trips==1,"Teilverkauf samt Restliste und Zeit");  // ↳ Nur das älteste Stück verlässt den Haushalt.
        Unchanged(()=>v.Prepare(stove,"sauce",1),"Bereits verkaufte Zutat nach Laden verfügbar");  // ↳ Ein abgeschlossener Verkauf bleibt auch am Herd endgültig.
        Console.WriteLine("OK ÜBERGABEBILANZ · Vertrag, Küche und Mira · Rückladung oder Teilverkauf · Geld, Stücke, Restliste und Zeit nach Laden");  // ↳ Bestätigt beide Verläufe erst nach sämtlichen Gegenproben.
    }  // ↳ Ende der konkurrierenden Übergaben.

    static void Equipment()  // ↳ Definiert die Aktion Equipment
    {  // ↳ Beginn von Equipment
        var v = Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        Check(!v.HasBarrow && v.LoadLimit == 6 && !v.BuyBarrow().Ok && v.F.Money == 32,  // ↳ Prüft „Kostenloses Upgrade beim Start“
              "Kostenloses Upgrade beim Start");  // ↳ Übergibt "Kostenloses Upgrade beim Start"
        // Controlled capacity fixture: equal grade, 25 separate one-unit lots.
        // Market supply keeps the 24-unit offer within one customer's budget.
        const string k = "radish";  // ↳ Initialisiert k mit "radish"
        v.F.Money = 500;  // ↳ Setzt v.F.Money auf 500
        v.F.Market[k].Supply = 42;  // ↳ Setzt v.F.Market[k].Supply auf 42
        v.F.House[k][0] = 25;  // ↳ Setzt v.F.House[k][0] auf 25
        for (int i = 0; i < 25; i++)  // ↳ Wiederholt den Schritt, solange i < 25
            v.S.Lots.Add(new(v.F.Next++, k, 0, 1, v.F.Day, v.F.Day + Valley.ShelfLife(k) - 1));  // ↳ Ergänzt new(v.F.Next++, k, 0, 1, v.F.Day… in v.S.Lots
        Check(v.Offer(v.Market.Id, k, 0, 25)?.Units == 6, "Limit kleiner Korb");  // ↳ Prüft „Limit kleiner Korb“
        var large = Reload(v);  // ↳ Initialisiert large mit Reload(v)
        Do(large.Upgrade());  // ↳ Ruft Do mit large.Upgrade() auf
        Check(!large.HasBarrow && large.LoadLimit == 14 && large.Offer(large.Market.Id, k, 0, 25)?.Units == 14,  // ↳ Prüft „Limit großer Korb“
              "Limit großer Korb");  // ↳ Übergibt "Limit großer Korb"
        foreach (var source in new[] { v, large })  // ↳ Verarbeitet jedes source aus new[] { v, large }
        {  // ↳ Beginn von Schleife über new[] { v, large }
            decimal before = source.F.Money, cost = source.F.Log.Cost; int basket = source.LoadLimit;  // ↳ Legt before, cost vom Typ decimal an
            Do(source.BuyBarrow());  // ↳ Ruft Do mit source.BuyBarrow() auf
            var upgraded = Reload(source);  // ↳ Initialisiert upgraded mit Reload(source)
            Check(upgraded.HasBarrow && upgraded.LoadLimit == 24 && !upgraded.BuyBarrow().Ok &&  // ↳ Prüft „Anschaffungspreis, Doppelkauf oder Ladegrenze“
                  upgraded.F.Money == before - 135 && upgraded.F.Log.Cost == cost + 135,  // ↳ Verknüpft die Teilausdrücke mit ==
                  "Anschaffungspreis, Doppelkauf oder Ladegrenze");  // ↳ Übergibt "Anschaffungspreis, Doppelkauf oder…
            Do(upgraded.Hire());  // ↳ Ruft Do mit upgraded.Hire() auf
            Check(upgraded.Offer(upgraded.Market.Id, k, 0, 25, true)?.Units == basket,  // ↳ Prüft „Mira muss die Traglast ihres Korbs beachten“
                  "Mira muss die Traglast ihres Korbs beachten");  // ↳ Übergibt "Mira muss die Traglast ihres Korbs…
            var offer = upgraded.Offer(upgraded.Market.Id, k, 0, 25);  // ↳ Initialisiert offer mit upgraded.Offer(upgraded.Market.Id, k, 0,…
            Check(offer?.Units == 24, "Schubkarrenlimit");  // ↳ Prüft „Schubkarrenlimit“
            Do(upgraded.Ship(offer!)); Drain(upgraded);  // ↳ Ruft Do mit upgraded.Ship(offer!) auf
            Check(upgraded.Stock == 1 && upgraded.AvailableStock(k, 0) == 1 &&  // ↳ Prüft „Restcharge“
                  upgraded.S.Lots.Count == 1 && upgraded.F.Stats["sold"] == 24, "Restcharge");  // ↳ Verknüpft die Teilausdrücke mit ==
        }  // ↳ Ende von Schleife über new[] { v, large }
    }  // ↳ Ende von Equipment

    public static void Run()  // ↳ Definiert die Aktion Run
    {  // ↳ Beginn von Run
        HandoverBalance();  // ↳ Verknüpft den Vertragsvorrat mit Küche und Verkauf vor den einzelnen Transportproben.
        var first = FirstHarvest();  // ↳ Initialisiert first mit FirstHarvest()
        Sale(Reload(first), false);  // ↳ Ruft Sale auf
        Sale(Reload(first), true);  // ↳ Ruft Sale auf
        Equipment();  // ↳ Ruft Equipment auf
        Console.WriteLine("OK Warentransport · Einlagerung, Abholung, Marktweg, Mira, Abbruch, Neustart und 6/14/24 Stück");  // ↳ Gibt "OK Warentransport · Einlagerung… aus
    }  // ↳ Ende von Run
}  // ↳ Ende von HaulTests
