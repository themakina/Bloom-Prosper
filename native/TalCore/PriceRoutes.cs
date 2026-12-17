using Bloom;
namespace Tal;

// Eine Preisrechnung für alle Absatzwege (BP-066.07), erster Schritt: Aufschlüsselungen je Weg, die vom Tagespreis
// Game.PriceSteps ausgehen und nur die Faktoren des Wegs anhängen. Jede Zeile ist der Unterschied zweier auf den
// Cent gerundeter Zwischenpreise, die letzte endet genau auf dem Betrag, den der Weg zahlt. So zählt kein Einfluss
// zweimal, und eine Aufschlüsselung bucht nichts. Der Markt nutzt PriceSteps selbst, die Haustür DoorPriceParts und
// die Dorfrunde mit mehreren Stücken DoorRoundParts.
public sealed partial class Valley
{
    // Anfragen, Aufträge und Lieferverträge zahlen ValleyDirector.RewardFor: den Tagespreis der Handelsware, darauf
    // Güte, Aufschlag des Abnehmers und Beziehung (höchstens 10 Punkte), für die ganze Menge einmal gerundet.
    public IReadOnlyList<PricePart> RewardParts(string k,int n,int grade,string buyer,int relations){
        if(k==null||!Content.Goods.ContainsKey(k)||n<1||grade is <0 or >2||buyer==null||!Content.Buyers.TryGetValue(buyer,out var b))return [];
        var steps=Game.PriceSteps(k).ToList();
        decimal unit=steps[^1].Price,quality=grade switch{0=>.8m,2=>1.35m,_=>1m};
        int points=0;
        void Step(string label,decimal price)=>steps.Add((label,price));
        if(quality!=1)Step($"Güte {Content.Quality[grade]} {(grade==0?"−20":"+35")} %",unit*quality);
        foreach(var (label,add) in new[]{($"Aufschlag {b.Name}",b.Premium),("Beziehung",Math.Min(relations,10))}){
            if(add==0)continue;
            points+=add;
            Step($"{label} {(add>0?"+":"−")}{Math.Abs(add)} %",unit*quality*(100+points)/100);
        }
        if(n!=1)Step($"{n} Stück",unit*quality*(100+points)/100*n);
        steps[^1]=(steps[^1].Label,ValleyDirector.RewardFor(unit,n,grade,b,relations));
        return RouteParts(steps);
    }

    // Der angebotene Liefervertrag (DealQuote) zum heutigen Tag. Ein laufender Vertrag behält seinen Preis
    // aus dem Tag der Unterschrift und wird hier nicht neu gerechnet.
    public IReadOnlyList<PricePart> DealQuoteParts(string k){
        var terms=DealQuote(k);
        return terms.Buyer==""?[]:RewardParts(k,terms.Units,terms.Grade,terms.Buyer,F.World.Relations.GetValueOrDefault(terms.Buyer));
    }

    // Am Hofstand bietet jeder Haushalt höchstens Limit je Stück (Bids in BuyerChoice.cs): den Wert der ganzen Menge
    // am Markt mit sinkendem Preis je weiterem Stück, darauf die Prozentpunkte des Haushalts, begrenzt durch seinen
    // Etat und den Höchstpreis, je Stück auf den Cent abgerundet. Die Zeilen zeigen das Gebot für ein Stück.
    public IReadOnlyList<PricePart> StandBidParts(int stand,string k,int q,int n,int person){
        var bid=Bids(stand,k,q,n,0).FirstOrDefault(b=>b.Person==person);
        if(bid==null||Buyers.FirstOrDefault(a=>a.Id==person) is not {} buyer)return [];
        var steps=Game.PriceSteps(k,q).ToList();
        decimal market=Game.Value(k,q,n);
        if(n>1)steps.Add(($"{n} Stück, jedes weitere günstiger",market/n));
        int basic=bid.BidPoints-bid.DemandBoost-bid.Trust-bid.Loyal-bid.Seal-bid.Focus,points=0;
        foreach(var (label,add) in new[]{("Frische, Vorliebe, Bedarf und Weg",basic-100),("Nachfrage heute",bid.DemandBoost),
            ("Vertrauen",bid.Trust),("Kundenbuch",bid.Loyal),("Schausiegel",bid.Seal),("Schwerpunkt",bid.Focus)}){
            if(add==0)continue;
            points+=add;
            steps.Add(($"{label} {(add>0?"+":"−")}{Math.Abs(add)} %",market*(100+points)/100/n));
        }
        decimal value=Euro.Round(market*bid.BidPoints/100);
        if(buyer.Wallet<value)steps.Add(("Etat des Haushalts",buyer.Wallet/n));
        if(Math.Min(value,buyer.Wallet)/n>StandPricing.MaxUnit)steps.Add(($"Höchstpreis {Euro.Show(StandPricing.MaxUnit)}",StandPricing.MaxUnit));
        steps[^1]=(steps[^1].Label,bid.Limit);
        return RouteParts(steps);
    }

    // Die Dorfrunde verkauft einem Haushalt oft mehrere Stücke, und jedes weitere Stück der Runde kostet weniger
    // (PriceAtDoor ab den schon verkauften Stücken, offset). Erst die Zeilen eines Stücks aus DoorPriceParts, dann die
    // übrigen Stücke zum Preis des ersten, zuletzt der fallende Grenzpreis. Die Summe ist der Betrag dieses Halts,
    // wie ihn DoorShares für die Dorfrunde vorhersagt (dieselbe Charge, dieselbe Rundung je Stück).
    public IReadOnlyList<PricePart> DoorRoundParts(int id,string k,int n,int offset){
        var one=DoorPriceParts(id,k);
        if(one.Count==0||n<1||offset<0)return [];
        var lot=DoorLot(k,1);
        decimal unit=PriceAtDoor(lot,id,0,1),total=PriceAtDoor(lot,id,offset,n);
        var parts=one.ToList();
        if(n>1)parts.Add(new($"{n} Stück",unit*(n-1)));
        if(total!=unit*n)parts.Add(new(offset>0?$"Fallender Grenzpreis nach {offset} Stück der Runde":"Fallender Grenzpreis",total-unit*n));
        return parts;
    }
    static List<PricePart> RouteParts(List<(string Label,decimal Price)> steps){
        var parts=new List<PricePart>();
        decimal before=0;
        for(int i=0;i<steps.Count;i++){
            decimal now=i==steps.Count-1?steps[i].Price:Euro.Round(steps[i].Price);
            if(now!=before||i==0)parts.Add(new(steps[i].Label,now-before));
            before=now;
        }
        return parts;
    }
}
