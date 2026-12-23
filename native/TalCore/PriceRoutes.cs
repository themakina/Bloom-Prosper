using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Eine Preisrechnung für alle Absatzwege (BP-066.07), erster Schritt: Aufschlüsselungen je Weg, die vom Tagespreis
// Game.PriceSteps ausgehen und nur die Faktoren des Wegs anhängen. Jede Zeile ist der Unterschied zweier auf den
// Cent gerundeter Zwischenpreise, die letzte endet genau auf dem Betrag, den der Weg zahlt. So zählt kein Einfluss
// zweimal, und eine Aufschlüsselung bucht nichts. Der Markt nutzt PriceSteps selbst, die Haustür DoorPriceParts und
// die Dorfrunde mit mehreren Stücken DoorRoundParts.
public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    public IReadOnlyList<IReadOnlyList<PricePart>> BasketParts(SupplyOffer? expected){  // ↳ Erklärt eine noch gültige Direktbestellung im Fachmarkt.
        if(expected is not {InHall:false,Block:"",Lines.Length:>0,Leg:CargoLeg.Shopping or CargoLeg.Direct}||  // ↳ Vorbestellung, Rückgabe und Transport sind keine Bestellung zum heutigen Regalpreis.
            expected.Lines.Length>RangeGoods.Count||expected.Lines.Any(l=>l==null))return [];  // ↳ Ungültige Belegzeilen dürfen keine Preisangaben erzeugen.
        var request=expected.Lines.Select(l=>new BasketLine(l.Key,l.Units));  // ↳ Übernimmt nur Artikel und Anzahl in der angezeigten Reihenfolge.
        var current=expected.Leg==CargoLeg.Direct?QuoteForSite(expected.Yard,request,expected.Reserve):QuoteBasket(request);  // ↳ Prüft dieselben Mengen, Verfügbarkeiten und Rücklagen wie beim Bezahlen.
        if(!SameManifest(current,expected))return [];  // ↳ Auch eine Abweichung um einen Cent oder eine vertauschte Preiszuordnung verwirft die ganze Erklärung.
        var result=new List<IReadOnlyList<PricePart>>(current.Lines.Length);  // ↳ Jeder Posten behält seine eigenen Rundungsgrenzen.
        foreach(var line in current.Lines){  // ↳ Erläutert nur die tatsächlich im Warenkorb enthaltenen Mengen.
            bool bulk=RangeGoods[line.Key].Kind==SupplyKind.Großpackungen;  // ↳ Die Sechserpackung enthält bereits den Rabatt für sechs Portionen.
            int units=bulk?6*line.Units:line.Units;  // ↳ Für den Ausgangswert zählen die einzelnen Portionen.
            decimal unit=ListPrice(SeedOf(line.Key),1),list=ListPrice(line.Key,line.Units);  // ↳ Nutzt sowohl den regulären Einzelpreis als auch die bestehende Staffel je Position.
            List<(string Label,decimal Price)> steps=[($"{units} × {Euro.Show(unit)}"+(bulk?" einzeln":""),unit*units),  // ↳ Beginnt vor jedem Abzug.
                (bulk?"Mengenrabatt je Sechserpack":"Mengenrabatt",list)];  // ↳ Der Rabatt für zwei Packungen wird aus zweimal sechs Portionen berechnet.
            if(BargainFor(line.Key) is {} b)steps.Add(($"{(b.ShelfKey!=null?"Restposten":b.Clearance?"Saisonschluss":"Angebot")} −{b.Percent} %",line.Price));  // ↳ Trennt die Regalaktion vom Nachlass des Lieferanten.
            result.Add(RouteParts(steps));  // ↳ Zeigt Differenzen in Cent und lässt wirkungslose Schritte weg.
        }  // ↳ Ende der Warenkorbpositionen.
        return result;  // ↳ Ändert weder Regal, Einkaufsliste noch Kasse.
    }  // ↳ Ende der Fachmarktaufschlüsselung.

    public IReadOnlyList<IReadOnlyList<PricePart>> MarketParts(Trade expected){  // ↳ Erklärt jede Einheit einer noch möglichen Dorfmarktfahrt.
        if(expected.Stall!=Market.Id||expected.Request!=0||expected.K==null||  // ↳ Festpreisaufträge und Hofstand folgen eigenen Preiswegen.
            Offer(Market.Id,expected.K,expected.Q,expected.Units,expected.Staff)!=expected)return [];  // ↳ Prüft freie Ware, Käufer, Weg und Betrag wie vor dem Versand.
        var pieces=new List<IReadOnlyList<PricePart>>(expected.Units);  // ↳ Das geprüfte Angebot begrenzt die Liste auf eine Ladung.
        for(int i=0;i<expected.Units;i++)pieces.Add(RouteParts(Game.PriceSteps(expected.K,expected.Q,i).ToList()));  // ↳ Die früheren Stücke dieser Fahrt zählen wie in Game.Value.
        return pieces;  // ↳ Lässt die Ware und beide Konten unberührt.
    }  // ↳ Ende der Marktaufschlüsselung.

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
    public IReadOnlyList<PricePart> DealQuoteParts(string k)=>DealQuoteParts(k,DealCycle.Standard);  // ↳ Behält den bisherigen Preisvergleich für die Standardfolge.
    public IReadOnlyList<PricePart> DealQuoteParts(string k,DealCycle schedule,int grade=1,int? quantity=null,string? buyer=null){  // ↳ Der Rechenweg beginnt beim Angebot der gewählten Mindestgüte.
        var terms=DealQuote(k,schedule,schedule.PartialFrom.HasValue,grade,quantity,buyer);  // ↳ Die Mindestabholung setzt Teilmengen voraus und verändert den Stückpreis nicht.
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
        int basic=bid.BidPoints-bid.DemandBoost-bid.Trust-bid.Loyal-bid.Seal-bid.Focus-bid.Taste-bid.Memory,points=0;  // ↳ Legt basic, points vom Typ int an
        foreach(var (label,add) in new[]{("Frische, Vorliebe, Bedarf und Weg",basic-100),("Nachfrage heute",bid.DemandBoost),  // ↳ Setzt StandBidParts fort
            ("Vertrauen",bid.Trust),("Kundenbuch",bid.Loyal),("Schausiegel",bid.Seal),("Schwerpunkt",bid.Focus),("Geschmack der Ladung",bid.Taste),("Erinnerung",bid.Memory)}){  // ↳ Setzt StandBidParts fort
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

    public IReadOnlyList<PricePart> DoorRoundParts(int id,string k,int n,int offset){  // ↳ Verwendet für die heutige Nachfrage dieselbe Referenzcharge wie DoorShares.
        if(id is <2 or >5||!Produce(k)||n<1||offset<0)return [];  // ↳ Erklärt nur positive Mengen eines bekannten Haushalts und einer bekannten Ware.
        return RoundLotParts(id,DoorLot(k,1),n,offset);  // ↳ Bezieht die bereits angebotene Menge dieser Ware ein.
    }  // ↳ Ende der Beispielrechnung für eine Dorfrunde.
    public IReadOnlyList<PricePart> FreightPriceParts(Manifest expected,int index){  // ↳ Liest genau einen Posten der tatsächlich geplanten Dorfrunde.
        if(!expected.CanStart||expected.Options.Target!=Village||index<0||index>=expected.Lines.Count)return [];  // ↳ Schließt Umlagerungen und ungültige Zeilennummern aus.
        var plan=PlanFreight(expected.Options);  // ↳ Prüft die Ladung beim Öffnen erneut, ohne sie zu reservieren.
        if(!plan.CanStart||!plan.Lines.SequenceEqual(expected.Lines))return [];  // ↳ Verwirft veraltete Zuteilungen, geänderte Preise und andere Reihenfolgen.
        var line=plan.Lines[index];var lot=FindLot(line.Lot)!;  // ↳ Übernimmt Güte und Sortengeschmack aus der tatsächlichen Charge.
        int offset=plan.Lines.Take(index).Where(x=>FindLot(x.Lot)!.K==lot.K).Sum(x=>x.N);  // ↳ Zählt frühere Stücke dieser Ware über Chargen und Haushalte hinweg.
        return RoundLotParts(line.Person,lot,line.N,offset);  // ↳ Die Reihenfolge stammt aus der gewählten Route.
    }  // ↳ Ende der Prüfung des Ladescheins.
    IReadOnlyList<PricePart> RoundLotParts(int id,Lot lot,int n,int offset){  // ↳ Erklärt den Ausgangspreis und jeden tatsächlich wirksamen Mengenabschlag.
        var parts=DoorLotParts(id,lot).ToList();  // ↳ Enthält die Markt- und Haushaltsanteile genau einmal für ein Stück.
        decimal unit=PriceAtDoor(lot,id,0,1);  // ↳ Nimmt denselben Ausgangspreis wie die Lieferung.
        if(n>1)parts.Add(new(n==2?"Ein weiteres Stück zum Ausgangspreis":$"Weitere {n-1} Stück zum Ausgangspreis",unit*(n-1)));  // ↳ Ergänzt nur die noch fehlenden Stücke.
        for(int i=0;i<n;i++){  // ↳ Jedes Stück kann einen anderen Preis als das erste Stück erzielen.
            decimal change=PriceAtDoor(lot,id,offset+i,1)-unit;  // ↳ Vergleicht die abgerechneten Centbeträge nach Güte und Haushaltsaufschlag.
            if(change!=0)parts.Add(new($"Mengenabschlag auf Stück {offset+i+1} der Ware",change));  // ↳ Nennt die laufende Nummer innerhalb dieser Ware und lässt Nullzeilen aus.
        }  // ↳ Ende der Einzelabschläge.
        return parts;  // ↳ Die Summe entspricht dem vollständigen Posten.
    }  // ↳ Ende der Preisrechnung für mehrere Stücke.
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
