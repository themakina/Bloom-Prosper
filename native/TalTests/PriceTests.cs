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
    public static void Run(){
        Archive();Pricing();Budgets();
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
