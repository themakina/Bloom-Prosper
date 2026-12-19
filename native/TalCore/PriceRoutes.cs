using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Eine Preisrechnung für alle Absatzwege (BP-066.07), erster Schritt: Aufschlüsselungen je Weg, die vom Tagespreis
// Game.PriceSteps ausgehen und nur die Faktoren des Wegs anhängen. Jede Zeile ist der Unterschied zweier auf den
// Cent gerundeter Zwischenpreise, die letzte endet genau auf dem Betrag, den der Weg zahlt. So zählt kein Einfluss
// zweimal, und eine Aufschlüsselung bucht nichts. Der Markt nutzt PriceSteps selbst, die Haustür DoorPriceParts und
// die Dorfrunde mit mehreren Stücken DoorRoundParts.
public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    // Bei Anfragen, Aufträgen und Lieferverträgen rechnet ValleyDirector.RewardFor
    // den Aufschlag des Abnehmers und die Beziehung auf den Marktpreis der Güte. Erst der gerundete Stückpreis wird vervielfacht.
    public IReadOnlyList<PricePart> RewardParts(string k,int n,int grade,string buyer,int relations){  // ↳ Definiert RewardParts mit Rückgabetyp IReadOnlyList<PricePart>
        if(k==null||!Content.Goods.ContainsKey(k)||n<1||grade is <0 or >2||buyer==null||!Content.Buyers.TryGetValue(buyer,out var b))return [];  // ↳ Liefert [], falls k==null||!Content.Goods.ContainsKey(k…
        var steps=Game.PriceSteps(k,grade).ToList();  // ↳ Verwendet den vollständigen Marktweg einschließlich der gewählten Güte.
        decimal unit=steps[^1].Price;  // ↳ Übernimmt denselben Centbetrag wie der Verkauf am Markt.
        int points=0;  // ↳ Initialisiert points mit 0
        void Step(string label,decimal price)=>steps.Add((label,price));  // ↳ Definiert die lokale Funktion Step
        foreach(var (label,add) in new[]{($"Aufschlag {b.Name}",b.Premium),("Beziehung",Math.Min(relations,10))}){  // ↳ Setzt RewardParts fort
            if(add==0)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls add==0
            points+=add;  // ↳ Ergänzt points um add
            Step($"{label} {(add>0?"+":"−")}{Math.Abs(add)} %",unit*(100+points)/100);  // ↳ Zeigt den neuen Stückpreis mit allen bisherigen Prozentpunkten.
        }  // ↳ Ende von RewardParts
        if(n!=1)Step($"{n} Stück",ValleyDirector.RewardFor(unit,n,b,relations));  // ↳ Ergänzt die übrigen Stücke zum gerundeten Einzelpreis.
        else steps[^1]=(steps[^1].Label,ValleyDirector.RewardFor(unit,1,b,relations));  // ↳ Schließt den Einzelpreis auf den Cent genau ab.
        return RouteParts(steps);  // ↳ Liefert RouteParts(steps)
    }  // ↳ Ende von RewardParts

    // Der angebotene Liefervertrag (DealQuote) zum heutigen Tag. Ein laufender Vertrag behält seinen Preis
    // aus dem Tag der Unterschrift und wird hier nicht neu gerechnet.
    public IReadOnlyList<PricePart> DealQuoteParts(string k){  // ↳ Definiert DealQuoteParts mit Rückgabetyp IReadOnlyList<PricePart>
        var terms=DealQuote(k);  // ↳ Initialisiert terms mit DealQuote(k)
        return terms.Buyer==""?[]:RewardParts(k,terms.Units,terms.Grade,terms.Buyer,F.World.Relations.GetValueOrDefault(terms.Buyer));  // ↳ Liefert je nach terms.Buyer=="" entweder [] oder RewardParts(k…
    }  // ↳ Ende von DealQuoteParts

    // Am Hofstand bietet jeder Haushalt höchstens Limit je Stück (Bids in BuyerChoice.cs): den Wert der ganzen Menge
    // am Markt mit sinkendem Preis je weiterem Stück, darauf die Prozentpunkte des Haushalts, begrenzt durch seinen
    // Etat und den Höchstpreis, je Stück auf den Cent abgerundet. Die Zeilen zeigen das Gebot für ein Stück.
    public IReadOnlyList<PricePart> StandBidParts(int stand,string k,int q,int n,int person){  // ↳ Definiert StandBidParts mit Rückgabetyp IReadOnlyList<PricePart>
        var bid=Bids(stand,k,q,n,0).FirstOrDefault(b=>b.Person==person);  // ↳ Initialisiert bid mit den ersten Treffer oder den Standardwert aus Bids(stand,k,q,n,0)
        if(bid==null||Buyers.FirstOrDefault(a=>a.Id==person) is not {} buyer)return [];  // ↳ Liefert [], falls bid==null||Buyers.FirstOrDefault(a=>a.Id…
        var steps=Game.PriceSteps(k,q).ToList();  // ↳ Initialisiert steps mit eine Liste aus Game.PriceSteps(k,q)
        decimal market=Game.Value(k,q,n);  // ↳ Initialisiert market mit Game.Value(k,q,n)
        if(n>1)steps.Add(($"Mengenabschlag im Schnitt bei {n} Stück",market/n));  // ↳ Nennt die Differenz zum ersten Stück nur bei einem tatsächlichen Abschlag.
        int basic=bid.BidPoints-bid.DemandBoost-bid.Trust-bid.Loyal-bid.Seal-bid.Focus,points=0;  // ↳ Legt basic, points vom Typ int an
        foreach(var (label,add) in new[]{("Frische, Vorliebe, Bedarf und Weg",basic-100),("Nachfrage heute",bid.DemandBoost),  // ↳ Setzt StandBidParts fort
            ("Vertrauen",bid.Trust),("Kundenbuch",bid.Loyal),("Schausiegel",bid.Seal),("Schwerpunkt",bid.Focus)}){  // ↳ Setzt StandBidParts fort
            if(add==0)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls add==0
            points+=add;  // ↳ Ergänzt points um add
            steps.Add(($"{label} {(add>0?"+":"−")}{Math.Abs(add)} %",market*(100+points)/100/n));  // ↳ Ergänzt ($"{label} {(add>0?"+":"−"… in steps
        }  // ↳ Ende von StandBidParts
        decimal value=Euro.Round(market*bid.BidPoints/100);  // ↳ Initialisiert value mit den gerundeten Wert aus (market*bid.BidPoints/100)
        if(buyer.Wallet<value)steps.Add(("Etat des Haushalts",buyer.Wallet/n));  // ↳ Ergänzt ("Etat des Haushalts",buyer… in steps, falls buyer.Wallet<value
        if(Math.Min(value,buyer.Wallet)/n>StandPricing.MaxUnit)steps.Add(($"Höchstpreis {Euro.Show(StandPricing.MaxUnit)}",StandPricing.MaxUnit));  // ↳ Ergänzt ($"Höchstpreis {Euro.Show… in steps, falls Math.Min(value,buyer.Wallet…
        if(Euro.Round(steps[^1].Price)!=bid.Limit)steps.Add(("Abrundung je Stück",bid.Limit));  // ↳ Zeigt den Cent, der sonst fälschlich dem letzten Aufschlag oder dem Etat zugerechnet würde.
        else steps[^1]=(steps[^1].Label,bid.Limit);  // ↳ Beendet die Aufschlüsselung auf dem verbindlichen Centbetrag des Haushalts.
        return RouteParts(steps);  // ↳ Liefert RouteParts(steps)
    }  // ↳ Ende von StandBidParts

    // Die Dorfrunde verkauft einem Haushalt oft mehrere Stücke, der Preis kann bis zur Mengenuntergrenze fallen
    // (PriceAtDoor ab den schon verkauften Stücken, offset). Erst die Zeilen eines Stücks aus DoorPriceParts, dann die
    // übrigen Stücke zum Preis des ersten, zuletzt der fallende Grenzpreis. Die Summe ist der Betrag dieses Halts,
    // wie ihn DoorShares für die Dorfrunde vorhersagt (dieselbe Charge, dieselbe Rundung je Stück).
    public IReadOnlyList<PricePart> DoorRoundParts(int id,string k,int n,int offset){  // ↳ Definiert DoorRoundParts mit Rückgabetyp IReadOnlyList<PricePart>
        var one=DoorPriceParts(id,k);  // ↳ Initialisiert one mit DoorPriceParts(id,k)
        if(one.Count==0||n<1||offset<0)return [];  // ↳ Liefert [], falls one.Count==0||n<1||offset<0
        var lot=DoorLot(k,1);  // ↳ Initialisiert lot mit DoorLot(k,1)
        decimal unit=PriceAtDoor(lot,id,0,1),total=PriceAtDoor(lot,id,offset,n);  // ↳ Legt unit, total vom Typ decimal an
        var parts=one.ToList();  // ↳ Initialisiert parts mit eine Liste aus one
        if(n>1)parts.Add(new($"{n} Stück",unit*(n-1)));  // ↳ Ergänzt new($"{n} Stück",unit*(n-1)) in parts, falls n>1
        if(total!=unit*n)parts.Add(new(offset>0?$"Fallender Grenzpreis nach {offset} Stück der Runde":"Fallender Grenzpreis",total-unit*n));  // ↳ Ergänzt new(offset>0?$"Fallender… in parts, falls total!=unit*n
        return parts;  // ↳ Liefert parts
    }  // ↳ Ende von DoorRoundParts
    static List<PricePart> RouteParts(List<(string Label,decimal Price)> steps){  // ↳ Definiert RouteParts mit Rückgabetyp List<PricePart>
        var parts=new List<PricePart>();  // ↳ Initialisiert parts mit ein neues Objekt vom Typ List<PricePart>
        decimal before=0;  // ↳ Initialisiert before mit 0
        for(int i=0;i<steps.Count;i++){  // ↳ Wiederholt den Schritt, solange i<steps.Count
            decimal now=i==steps.Count-1?steps[i].Price:Euro.Round(steps[i].Price);  // ↳ Initialisiert now mit je nach i==steps.Count-1 entweder steps[i].Price oder Euro.Round(steps…
            if(now!=before||i==0)parts.Add(new(steps[i].Label,now-before));  // ↳ Ergänzt new(steps[i].Label,now-before) in parts, falls now!=before||i==0
            before=now;  // ↳ Setzt before auf now
        }  // ↳ Ende von Zählschleife
        return parts;  // ↳ Liefert parts
    }  // ↳ Ende von RouteParts
}  // ↳ Ende von Valley
