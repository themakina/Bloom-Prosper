using Tal;
using static WorldDecisionTests;

internal static class WellSupplyTests
{
    static void Check(bool ok,string error){
        if(!ok)throw new Exception("Wasserlieferung · "+error);
    }
    static Valley DryFarm(){
        var v=Valley.Create(263);
        v.F.Money=200m;
        Check(v.SetDryRule(3).Ok&&v.StartWaterBook().Ok,"Vorbereitung");
        for(int i=0;i<9;i++){
            v.F.Forecast="sun";
            Check(v.Finish().Ok,"Morgen");
        }
        Check(v.WellAtDawn==v.S.Water.Well&&v.WellAtDawn<72,"Ergiebigkeit");
        return v;
    }
    internal static void Run(){
        var v=DryFarm();
        int dawn=v.WellAtDawn,missing=72-dawn;
        decimal money=v.F.Money;
        var partial=Reload(v);
        var quote=partial.WaterOffer(1);
        Check(quote.Ok&&partial.ConfirmWaterDelivery(quote).Ok,"Teilmenge");
        var paid=ValleyStore.Encode(partial);
        Check(!partial.ConfirmWaterDelivery(quote).Ok&&paid.SequenceEqual(ValleyStore.Encode(partial)),"Doppelklick");
        var low=Reload(v);
        var old=low.WaterOffer(1);
        low.F.Money=.01m;
        Check(!low.ConfirmWaterDelivery(old).Ok&&!low.OrderWater(1).Ok&&low.WaterPaid==0&&low.S.Water.Well==dawn,"Geänderter Etat");
        var shifted=Reload(v);
        Check(shifted.SetDryRule(1).Ok&&Reload(shifted).WellAtDawn==dawn,"Morgenmenge trotz anderer Regel");
        var full=Valley.Create(263);
        Check(!full.OrderWater(1).Ok&&full.S.Dry==null,"Keine Bestellung bei vollem Brunnen");
        decimal fee=missing*.45m;
        Check(v.OrderWater(missing).Ok&&v.F.Money==money-fee&&v.S.Water.Well==72,"Fehlmenge buchen");
        Check(v.S.Water.Fill()==12&&v.S.Water.Quality!.Withdrawn==12,"Entnahme mit Herkunft");
        Check(v.SetDryRule(0).Ok,"Regel aus");
        v=Reload(v);
        Check(v.SetDryRule(3).Ok,"Regel wieder an");
        var before=ValleyStore.Encode(v);
        Check(!v.WaterOffer(1).Ok&&!v.OrderWater(1).Ok&&v.S.Dry!.Bought==missing&&before.SequenceEqual(ValleyStore.Encode(v)),
            "Regelwechsel öffnet die bereits gelieferte Tagesmenge erneut");
        v.F.Forecast="sun";
        Check(v.Finish().Ok&&v.S.Dry!.Bought==0&&v.WaterOffer(1).Ok,"Neue Fehlmenge nur am nächsten Morgen");
        Console.WriteLine("OK TAGESMENGE · Teilmenge, Doppelklick, Etat, Fehlmenge, Wasserbuch, Regelwechsel mit Laden, kein zweiter Bezug, neuer Tag");
    }
}
