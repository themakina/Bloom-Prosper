using Bloom;
using Tal;

static class PriceTests
{
    static void Check(bool condition,string message){
        if(!condition)throw new Exception("Cent · "+message);
    }
    static Valley Reload(Valley v)=>ValleyStore.Decode(ValleyStore.Encode(v));
    static void Archive(){
        var v=ValleyStore.Decode(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"Fixtures","Markt0208.bloomtal")));
        Check(v.F.Money==32m&&v.Selling,"Originalspielstand 0.2.0.8");
        v=Reload(v);v.Advance(100);v=Reload(v);
        Check(v.F.Money==43m&&v.F.Log.Gain==11&&!v.Selling,"Vereinbarter Altpreis");
        Check(v.Buy("radish",5).Ok&&v.F.Money==24m,"Neuer Kauf nach Altpreis");
        Console.WriteLine("OK Altpreis · Original 0.2.0.8 mit 32,00 € und Verkaufsweg, Eingang 11,00 € genau einmal");
    }
    static void Pricing(){
        var v=Valley.Create(263);
        var seed=v.F.Seeds["carrot"];
        Check(v.Game.PurchasePrice("carrot",4)==28m&&v.Game.PurchasePrice("carrot",5)==33.25m&&
            v.Game.PurchasePrice("carrot",10)==63m,"Staffelpreis");
        Check(!v.Buy("carrot",5).Ok&&v.F.Money==32m&&v.F.Seeds["carrot"]==seed,"Fehlbetrag");
        v.F.Money=200.05m;
        Check(v.Buy("carrot",5).Ok&&v.F.Money==166.8m&&v.F.Log.Cost==33.25m&&v.F.Seeds["carrot"]==seed+5,"Rabatt");
        Check(v.Build("stand",new Cell(0,5)).Ok,"Stand für Teilverkäufe");
        var stand=v.S.Sites.Single(b=>b.Kind=="stand");
        v.F.House["pumpkin"][2]=12;
        for(int i=0;i<12;i++)v.S.Lots.Add(new(v.F.Next++,"pumpkin",2,1,v.F.Day,v.F.Day+Valley.ShelfLife("pumpkin")-1));
        decimal cash=v.F.Money, wallets=v.Buyers.Sum(b=>b.Wallet),gross=0;
        int left=12;
        foreach(decimal unit in new[]{.05m,.99m,3.50m,12.75m,.05m,.05m}){
            var offer=v.StandOffer(stand.Id,"pumpkin",2,2,false,unit);
            Check(offer!=null&&offer.Price==2*unit&&v.Ship(offer).Ok,"Teilverkauf "+unit);
            v=Reload(v);v.Advance(70);v=Reload(v);gross+=2*unit;left-=2;
            Check(v.F.Money==cash+gross&&v.F.Log.Gain==gross&&v.Stock==left&&
                v.Buyers.Sum(b=>b.Wallet)==wallets-gross,"Gegenkonto "+unit);
        }
        Check(v.Stock==0&&v.F.Stats["revenue"]==34.78m,"Centkette");
        var custom=Data.Copy(Valley.Content);custom.Goods["carrot"].Seed=.99m;
        var game=new Game(null,263,custom){Deliveries=v};
        Check(game.PurchasePrice("carrot",5)==4.70m,"Rabatt einmal je Position gerundet");
        Console.WriteLine("OK Preisstaffel · 5 % und 10 %, Teilmengen, 0,05 €, 0,99 €, 3,50 €, 12,75 €, sechs Übergaben, 34,78 €");
    }
    static void Budgets(){
        var v=Valley.Create(263);
        foreach(var a in v.Buyers)a.Wallet=0;
        Check(v.Build("lamp",new(0,0)).Ok&&v.Finish().Ok,"Hofausbau und Tagesabschluss");
        var cash=v.F.Money;
        v=Reload(v);
        Check(v.Buyers.All(a=>a.LastPay!.Local==.70m&&a.Wallet==a.LastPay.Paid)
            &&v.Buyers.Sum(a=>a.LastPay!.Local)==2.8m,"Hofausbau finanziert Lohnanteil");
        for(int i=0;i<30;i++){
            Check(v.Finish().Ok,"Lohnlauf");
            v=Reload(v);
            Check(v.F.Money==cash&&v.Buyers.All(a=>a.LastPay!.Local==0&&a.Wallet<=200m),"Kein doppelter Lohn");
        }
        Check(Enumerable.Range(1,7).Count(d=>Valley.Income(2,d,0,0).External>0)==5,"zwei Ruhetage");
        Check(Valley.Income(3,1,199.99m,0).Paid==.01m,"Cent bis zur Grenze");
        foreach(var pair in new[]{(Unit.Kilogram,"0,425"),(Unit.Metre,"0,25"),(Unit.SquareMetre,"3,75"),
            (Unit.Litre,"4,5"),(Unit.Hour,"2,75"),(Unit.KilowattHour,"0,125"),(Unit.Celsius,"-4,2")})
            Check(Measures.TryRead(pair.Item2,pair.Item1,out decimal parsed)&&
                Measures.Number(parsed,pair.Item1)==pair.Item2,"Maßeinheit "+pair.Item1);
        Check(!Measures.TryRead("0,123",Unit.Litre,out _)&&!Measures.TryRead("-2",Unit.Kilogram,out _),"Genauigkeit");
        Console.WriteLine("OK Haushalte · 31 Abschlüsse, Arbeitstage, lokale Anteile und Budgetgrenze · sieben Maßeinheiten");
    }
    // BP-066.07, Messprobe vor der gemeinsamen Preisrechnung: dieselbe Ware auf allen Verkaufswegen.
    // Markt und Haustür gehen vom Stückpreis der Güte aus (Game.Price) und runden je Stück; ihre
    // Aufschlüsselungen ergeben den gezahlten Betrag auf den Cent. Aufträge und Lieferverträge
    // (ValleyDirector.RewardFor) nehmen den Preis der mittleren Güte, rechnen die Güte erst nach dem
    // Runden auf und runden die ganze Menge einmal. Die Probe zählt diese Abweichungen, statt sie zu
    // verbergen. Die gemeinsame Rechnung soll sie auf null bringen, ohne laufende Verträge zu ändern.
    internal static void Routes(){
        var v=Valley.Create(263);
        Check(v.S.Lots.Count==0,"Frischer Hof ohne Chargen");
        var snap=ValleyStore.Encode(v);
        var goods=Valley.Content.Goods.Keys.Where(Valley.Produce).Order().ToList();
        int cases=0,graded=0,bundles=0,bundled=0,parted=0,deals=0;decimal worst=0,worstBundle=0;
        foreach(string k in goods){
            for(int q=0;q<3;q++){
                decimal unit=v.Game.Price(k,q);
                Check(v.Game.PriceSteps(k,q)[^1].Price==unit,"Aufschlüsselung am Markt "+k);
                foreach(var (id,b) in Valley.Content.Buyers){
                    cases++;
                    decimal piece=Euro.Round(unit*(100+b.Premium)/100m),reward=ValleyDirector.RewardFor(v.Game.Price(k),1,q,b,0);
                    if(reward!=piece){graded++;worst=Math.Max(worst,Math.Abs(reward-piece));}
                    var parts=v.RewardParts(k,1,q,id,0);
                    Check(parts.Count>0&&parts.Sum(x=>x.Amount)==reward,"Aufschlüsselung des Auftrags "+k);
                    parted++;
                }
            }
            for(int id=2;id<=5;id++){
                var parts=v.DoorPriceParts(id,k);
                Check(parts.Count>0&&parts.Sum(x=>x.Amount)==Euro.Round(v.Game.Price(k,1)*(100+v.DoorPremium(id,k))/100m),
                    "Aufschlüsselung an der Haustür "+k);
            }
            foreach(var (id,b) in Valley.Content.Buyers){
                int n=b.Limit*2;bundles++;
                decimal each=ValleyDirector.RewardFor(v.Game.Price(k),1,1,b,0)*n,once=ValleyDirector.RewardFor(v.Game.Price(k),n,1,b,0);
                if(each!=once){bundled++;worstBundle=Math.Max(worstBundle,Math.Abs(each-once));}
                Check(v.RewardParts(k,n,1,id,0).Sum(x=>x.Amount)==once,"Aufschlüsselung der Vertragsmenge "+k);
                Check(v.RewardParts(k,n,2,id,12).Sum(x=>x.Amount)==ValleyDirector.RewardFor(v.Game.Price(k),n,2,b,12),"Aufschlüsselung mit Beziehung "+k);
                parted+=2;
            }
            if(v.DealQuote(k) is {Buyer:not ""} quote){
                Check(v.DealQuoteParts(k).Sum(x=>x.Amount)==quote.Price,"Aufschlüsselung des Liefervertrags "+k);
                deals++;
            }
        }
        Check(snap.SequenceEqual(ValleyStore.Encode(v)),"Preisvergleich hat gebucht");
        var fx=ValleyStore.Decode(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"Fixtures","Ernte0207.bloomtal")));
        fx.F.Money=180.01m;
        Check(fx.Build("stand",new Cell(0,5)).Ok,"Hofstand für die Aufschlüsselung");
        var stand=fx.S.Sites.Single(b=>b.Kind=="stand");var lot=fx.S.Lots.Single();
        fx.Buyers.First().Wallet=3.21m;
        var before=ValleyStore.Encode(fx);
        int standParts=0;
        for(int n=1;n<=Math.Min(lot.N,6);n++)
            foreach(var bid in fx.Bids(stand.Id,lot.K,lot.Q,n,0)){
                var parts=fx.StandBidParts(stand.Id,lot.K,lot.Q,n,bid.Person);
                Check(parts.Count>0&&parts.Sum(x=>x.Amount)==bid.Limit,"Aufschlüsselung am Hofstand "+lot.K+" "+n);
                standParts++;
            }
        Check(standParts>0&&before.SequenceEqual(ValleyStore.Encode(fx)),"Aufschlüsselung am Hofstand hat gebucht");
        // Dorfrunde: jeder Halt mit Ware, in der Reihenfolge von DoorShares, ergibt mit DoorRoundParts genau seinen Betrag.
        int stops=0,many=0,falling=0;
        foreach(var k in goods){
            int offset=0;
            foreach(var share in fx.DoorShares(k)){
                if(share.Units>0){
                    var parts=fx.DoorRoundParts(share.Household,k,share.Units,offset);
                    Check(parts.Count>0&&parts.Sum(x=>x.Amount)==share.Value,$"Aufschlüsselung der Dorfrunde {k} {share.Household} {share.Units}+{offset}");
                    stops++;if(share.Units>1||offset>0)many++;
                    if(parts[^1].Label.StartsWith("Fallender Grenzpreis"))falling++;
                }
                offset+=share.Units;
            }
        }
        Check(falling>0&&before.SequenceEqual(ValleyStore.Encode(fx)),"Aufschlüsselung der Dorfrunde ohne fallenden Grenzpreis oder hat gebucht");
        Console.WriteLine($"OK Preiswege · {goods.Count} Waren, drei Güten, {Valley.Content.Buyers.Count} Abnehmer · Markt und Haustür aus demselben Stückpreis, "+
            $"Aufschlüsselungen auf den Cent, auch {parted} für Aufträge, {deals} Lieferverträge, {standParts} Gebote am Hofstand und {stops} Halte der Dorfrunde, {falling} davon mit fallendem Grenzpreis, nichts gebucht · Aufträge und Verträge: Güte in {graded} von {cases} Fällen erst nach dem Runden, "+
            $"bis {Euro.Show(worst)}, Vertragsmenge in {bundled} von {bundles} Fällen einmal statt je Stück gerundet, bis {Euro.Show(worstBundle)}");
    }
    public static void Run(){
        Archive();Pricing();Budgets();Routes();
        Check(Euro.Show(1234.5m)=="1.234,50 €"&&Euro.Show(-.01m,true)=="-0,01 €"&&Euro.Round(.005m)==.01m,"Deutsche Anzeige");
        Check(Euro.TryUnit("3,50",out var p)&&p==3.50m&&Euro.TryUnit(" 3.5 ",out var q)&&q==p,"Dezimalkomma");
        Check(Euro.TryUnit("201",out var high)&&high==201m,"Preis darf jeden Haushaltsetat übersteigen");
        foreach(var bad in new[]{"3,005","0","-3","1,","1e2","3.000","2,1.2","NaN","-0.01","1000000000.01",""})
            Check(!Euro.TryUnit(bad,out _),"Ungültige Eingabe "+bad);

        var v=ValleyStore.Decode(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"Fixtures","Ernte0207.bloomtal")));
        v.F.Money=180.01m;
        Check(v.Build("stand",new Cell(0,5)).Ok,"Eigener Hofstand");
        var stand=v.S.Sites.Single(b=>b.Kind=="stand");
        var lot=v.S.Lots.Single();
        int startDay=v.F.Day;
        v.F.Minutes=1439;
        var snap=ValleyStore.Encode(v);
        var quote=v.StandOffer(stand.Id,lot.K,lot.Q,1,false,p)!;
        Check(quote.Price==p&&v.StandOffer(v.Market.Id,lot.K,lot.Q,1,false,p)==null,"Stückpreis nur am Hof");
        Check(!v.Ship(quote with{Price=3.51m}).Ok&&v.StandOffer(stand.Id,lot.K,lot.Q,1,false,100m)==null&&
              v.StandOffer(stand.Id,lot.K,lot.Q,1,false,3.555m)==null&&snap.SequenceEqual(ValleyStore.Encode(v)),"Preisgrenze und Vorschau");
        Check(v.Ship(quote).Ok,"Verkauf startet");
        v.Advance(.5);v=Reload(v);
        decimal wallet=v.S.People[quote.Buyer].Wallet;
        decimal before=v.F.Money;
        v.Advance(100);v=Reload(v);
        Console.WriteLine($"Prüffall {startDay} -> {v.F.Day}, Bestand {v.Stock}, Kasse {v.F.Money-before}, Gegenbuchung {wallet-v.S.People[quote.Buyer].Wallet}, Tageserlös {v.F.Log.Gain}");
        Check(v.F.Day==startDay+1&&v.Stock==0&&v.F.Money==before+p&&v.S.People[quote.Buyer].Wallet==wallet-p&&
              v.F.Log.Gain==p&&v.F.Stats["revenue"]==p&&!v.Ship(quote).Ok,"3,50 € über Mitternacht genau einmal");
        var closed=v.Review(1);
        Check(closed.Days.Single().Day==startDay&&closed.Closing==before&&
              closed.Closing+v.F.Log.Gain-v.F.Log.Cost==v.F.Money,"Offener Folgetag getrennt vom Hofbuch");
        Check(v.Finish().Ok,"Tagesabschluss");
        var report=Reload(v).F.Reports[^1];
        Check(report.Profit==p&&report.Money==before+p&&report.Plus==p&&v.Review(1).Closing==before+p&&
              v.Review(1,1).Closing==before,"Cent im Hofbuch");
        Console.WriteLine("OK Übertrag · 23:59 zugesagt, 3,50 € nach Mitternacht, alter Abschluss und offene Kasse, Folgetag separat gebucht");
        v.F.Money+=.001m;
        try{ValleyStore.Encode(v);throw new Exception("Bruchcent gespeichert");}catch(InvalidDataException){}
        Console.WriteLine("OK Centpreise · Eingabe, Vorschau, 3,50 € am Hof, Mitternacht, Gegenkonto, Hofbuch und Neustart");
    }
}
