using Tal;  // ↳ Importiert Tal
using static WorldDecisionTests;  // ↳ Importiert WorldDecisionTests

internal static class WellSupplyTests  // ↳ Definiert die Klasse WellSupplyTests
{  // ↳ Beginn von WellSupplyTests
    static void Check(bool ok,string error){  // ↳ Definiert die Aktion Check
        if(!ok)throw new Exception("Wasserlieferung · "+error);  // ↳ Lehnt die Eingabe mit Exception ab, falls !ok
    }  // ↳ Ende von Check
    static Valley DryFarm(){  // ↳ Definiert DryFarm mit Rückgabetyp Valley
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        v.F.Money=200m;  // ↳ Setzt v.F.Money auf 200m
        Check(v.SetDryRule(3).Ok&&v.StartWaterBook().Ok,"Vorbereitung");  // ↳ Prüft „Vorbereitung“
        for(int i=0;i<9;i++){  // ↳ Wiederholt den Schritt, solange i<9
            v.F.Forecast="sun";  // ↳ Setzt v.F.Forecast auf "sun"
            Check(v.Finish().Ok,"Morgen");  // ↳ Prüft „Morgen“
        }  // ↳ Ende von Zählschleife
        Check(v.WellAtDawn==v.S.Water.Well&&v.WellAtDawn<72,"Ergiebigkeit");  // ↳ Prüft „Ergiebigkeit“
        return v;  // ↳ Liefert v
    }  // ↳ Ende von DryFarm
    internal static void Run(){  // ↳ Definiert die Aktion Run
        var v=DryFarm();  // ↳ Initialisiert v mit DryFarm()
        int dawn=v.WellAtDawn,missing=72-dawn;  // ↳ Legt dawn, missing vom Typ int an
        decimal money=v.F.Money;  // ↳ Initialisiert money mit v.F.Money
        var partial=Reload(v);  // ↳ Initialisiert partial mit Reload(v)
        var quote=partial.WaterOffer(1);  // ↳ Initialisiert quote mit partial.WaterOffer(1)
        Check(quote.Ok&&partial.ConfirmWaterDelivery(quote).Ok,"Teilmenge");  // ↳ Prüft „Teilmenge“
        var paid=ValleyStore.Encode(partial);  // ↳ Initialisiert paid mit ValleyStore.Encode(partial)
        Check(!partial.ConfirmWaterDelivery(quote).Ok&&paid.SequenceEqual(ValleyStore.Encode(partial)),"Doppelklick");  // ↳ Prüft „Doppelklick“
        var low=Reload(v);  // ↳ Initialisiert low mit Reload(v)
        var old=low.WaterOffer(1);  // ↳ Initialisiert old mit low.WaterOffer(1)
        low.F.Money=.01m;  // ↳ Setzt low.F.Money auf .01m
        Check(!low.ConfirmWaterDelivery(old).Ok&&!low.OrderWater(1).Ok&&low.WaterPaid==0&&low.S.Water.Well==dawn,"Geänderter Etat");  // ↳ Prüft „Geänderter Etat“
        var shifted=Reload(v);  // ↳ Initialisiert shifted mit Reload(v)
        Check(shifted.SetDryRule(1).Ok&&Reload(shifted).WellAtDawn==dawn,"Morgenmenge trotz anderer Regel");  // ↳ Prüft „Morgenmenge trotz anderer Regel“
        var full=Valley.Create(263);  // ↳ Initialisiert full mit Valley.Create(263)
        Check(!full.OrderWater(1).Ok&&full.S.Dry==null,"Keine Bestellung bei vollem Brunnen");  // ↳ Prüft „Keine Bestellung bei vollem Brunnen“
        decimal fee=missing*.45m;  // ↳ Initialisiert fee mit missing*.45m
        Check(v.OrderWater(missing).Ok&&v.F.Money==money-fee&&v.S.Water.Well==72,"Fehlmenge buchen");  // ↳ Prüft „Fehlmenge buchen“
        Check(v.S.Water.Fill()==12&&v.S.Water.Quality!.Withdrawn==12,"Entnahme mit Herkunft");  // ↳ Prüft „Entnahme mit Herkunft“
        Check(v.SetDryRule(0).Ok,"Regel aus");  // ↳ Prüft „Regel aus“
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Check(v.SetDryRule(3).Ok,"Regel wieder an");  // ↳ Prüft „Regel wieder an“
        var before=ValleyStore.Encode(v);  // ↳ Initialisiert before mit ValleyStore.Encode(v)
        Check(!v.WaterOffer(1).Ok&&!v.OrderWater(1).Ok&&v.S.Dry!.Bought==missing&&before.SequenceEqual(ValleyStore.Encode(v)),  // ↳ Prüft !v.WaterOffer(1).Ok&&!v…
            "Regelwechsel öffnet die bereits gelieferte Tagesmenge erneut");  // ↳ Übergibt "Regelwechsel öffnet die bereits…
        v.F.Forecast="sun";  // ↳ Setzt v.F.Forecast auf "sun"
        Check(v.Finish().Ok&&v.S.Dry!.Bought==0&&v.WaterOffer(1).Ok,"Neue Fehlmenge nur am nächsten Morgen");  // ↳ Prüft „Neue Fehlmenge nur am nächsten Morgen“
        Console.WriteLine("OK TAGESMENGE · Teilmenge, Doppelklick, Etat, Fehlmenge, Wasserbuch, Regelwechsel mit Laden, kein zweiter Bezug, neuer Tag");  // ↳ Gibt "OK TAGESMENGE · Teilmenge,… aus
    }  // ↳ Ende von Run
}  // ↳ Ende von WellSupplyTests
