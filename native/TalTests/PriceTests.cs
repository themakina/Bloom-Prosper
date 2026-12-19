using static Tal.FarmFixtures;  // ↳ Verwendet die gemeinsamen Hofproben für Spielstände.
using Bloom;  // ↳ Importiert Bloom
using Tal;  // ↳ Importiert Tal

static class PriceTests  // ↳ Definiert die Klasse PriceTests
{  // ↳ Beginn von PriceTests
    static void Check(bool condition,string message){  // ↳ Definiert die Aktion Check
        if(!condition)throw new Exception("Cent · "+message);  // ↳ Lehnt die Eingabe mit Exception ab, falls !condition
    }  // ↳ Ende von Check
    static void Archive(){  // ↳ Definiert die Aktion Archive
        var v=ValleyStore.Decode(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"Fixtures","Markt0208.bloomtal")));  // ↳ Initialisiert v mit ValleyStore.Decode(File.ReadAllBytes(Path…
        Check(v.F.Money==32m&&v.Selling,"Originalspielstand 0.2.0.8");  // ↳ Prüft „Originalspielstand 0.2.0.8“
        v=Reload(v);v.Advance(100);v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Check(v.F.Money==43m&&v.F.Log.Gain==11&&!v.Selling,"Vereinbarter Altpreis");  // ↳ Prüft „Vereinbarter Altpreis“
        Check(v.Buy("radish",5).Ok&&v.F.Money==24m,"Neuer Kauf nach Altpreis");  // ↳ Prüft „Neuer Kauf nach Altpreis“
        Console.WriteLine("OK Altpreis · Original 0.2.0.8 mit 32,00 € und Verkaufsweg, Eingang 11,00 € genau einmal");  // ↳ Gibt "OK Altpreis · Original 0.2.0.8… aus
    }  // ↳ Ende von Archive
    static void Pricing(){  // ↳ Definiert die Aktion Pricing
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        var seed=v.F.Seeds["carrot"];  // ↳ Initialisiert seed mit v.F.Seeds["carrot"]
        Check(v.Game.PurchasePrice("carrot",4)==28m&&v.Game.PurchasePrice("carrot",5)==33.25m&&  // ↳ Prüft „Staffelpreis“
            v.Game.PurchasePrice("carrot",10)==63m,"Staffelpreis");  // ↳ Verknüpft die Teilausdrücke mit ==
        Check(!v.Buy("carrot",5).Ok&&v.F.Money==32m&&v.F.Seeds["carrot"]==seed,"Fehlbetrag");  // ↳ Prüft „Fehlbetrag“
        v.F.Money=200.05m;  // ↳ Setzt v.F.Money auf 200.05m
        Check(v.Buy("carrot",5).Ok&&v.F.Money==166.8m&&v.F.Log.Cost==33.25m&&v.F.Seeds["carrot"]==seed+5,"Rabatt");  // ↳ Prüft „Rabatt“
        Check(v.Build("stand",new Cell(0,5)).Ok,"Stand für Teilverkäufe");  // ↳ Prüft „Stand für Teilverkäufe“
        var stand=v.S.Sites.Single(b=>b.Kind=="stand");  // ↳ Initialisiert stand mit den eindeutigen Treffer aus v.S.Sites
        v.F.House["pumpkin"][2]=12;  // ↳ Setzt v.F.House["pumpkin"][2] auf 12
        for(int i=0;i<12;i++)v.S.Lots.Add(new(v.F.Next++,"pumpkin",2,1,v.F.Day,v.F.Day+Valley.ShelfLife("pumpkin")-1));  // ↳ Wiederholt den Schritt, solange i<12
        decimal cash=v.F.Money, wallets=v.Buyers.Sum(b=>b.Wallet),gross=0;  // ↳ Legt cash, wallets, gross vom Typ decimal an
        int left=12;  // ↳ Initialisiert left mit 12
        foreach(decimal unit in new[]{.05m,.99m,3.50m,12.75m,.05m,.05m}){  // ↳ Verarbeitet jedes unit aus new[]{.05m,.99m,3.50m,12.75m,.05m,.05m}
            var offer=v.StandOffer(stand.Id,"pumpkin",2,2,false,unit);  // ↳ Initialisiert offer mit v.StandOffer(stand.Id,"pumpkin",2,2,false…
            Check(offer!=null&&offer.Price==2*unit&&v.Ship(offer).Ok,"Teilverkauf "+unit);  // ↳ Prüft offer!=null&&offer.Price=…
            v=Reload(v);v.Advance(70);v=Reload(v);gross+=2*unit;left-=2;  // ↳ Setzt v auf Reload(v)
            Check(v.F.Money==cash+gross&&v.F.Log.Gain==gross&&v.Stock==left&&  // ↳ Prüft v.F.Money==cash+gross&&v.F.Log…
                v.Buyers.Sum(b=>b.Wallet)==wallets-gross,"Gegenkonto "+unit);  // ↳ Verknüpft die Teilausdrücke mit ==
        }  // ↳ Ende von Schleife über new[]{.05m,.99m,3.50m,12.75m…
        Check(v.Stock==0&&v.F.Stats["revenue"]==34.78m,"Centkette");  // ↳ Prüft „Centkette“
        var custom=Data.Copy(Valley.Content);custom.Goods["carrot"].Seed=.99m;  // ↳ Initialisiert custom mit Data.Copy(Valley.Content)
        var game=new Game(null,263,custom){Deliveries=v};  // ↳ Initialisiert game mit ein neues Objekt vom Typ Game
        Check(game.PurchasePrice("carrot",5)==4.70m,"Rabatt einmal je Position gerundet");  // ↳ Prüft „Rabatt einmal je Position gerundet“
        Console.WriteLine("OK Preisstaffel · 5 % und 10 %, Teilmengen, 0,05 €, 0,99 €, 3,50 €, 12,75 €, sechs Übergaben, 34,78 €");  // ↳ Gibt "OK Preisstaffel · 5 % und 10 %,… aus
    }  // ↳ Ende von Pricing
    static void Budgets(){  // ↳ Definiert die Aktion Budgets
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        foreach(var a in v.Buyers)a.Wallet=0;  // ↳ Verarbeitet jedes a aus v.Buyers
        Check(v.Build("lamp",new(0,0)).Ok&&v.Finish().Ok,"Hofausbau und Tagesabschluss");  // ↳ Prüft „Hofausbau und Tagesabschluss“
        var cash=v.F.Money;  // ↳ Initialisiert cash mit v.F.Money
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Check(v.Buyers.All(a=>a.LastPay!.Local==.70m&&a.Wallet==a.LastPay.Paid)  // ↳ Prüft „Hofausbau finanziert Lohnanteil“
            &&v.Buyers.Sum(a=>a.LastPay!.Local)==2.8m,"Hofausbau finanziert Lohnanteil");  // ↳ Ergänzt die Argumente von Check
        for(int i=0;i<30;i++){  // ↳ Wiederholt den Schritt, solange i<30
            Check(v.Finish().Ok,"Lohnlauf");  // ↳ Prüft „Lohnlauf“
            v=Reload(v);  // ↳ Setzt v auf Reload(v)
            Check(v.F.Money==cash&&v.Buyers.All(a=>a.LastPay!.Local==0&&a.Wallet<=200m),"Kein doppelter Lohn");  // ↳ Prüft „Kein doppelter Lohn“
        }  // ↳ Ende von Zählschleife
        Check(Enumerable.Range(1,7).Count(d=>Valley.Income(2,d,0,0).External>0)==5,"zwei Ruhetage");  // ↳ Prüft „zwei Ruhetage“
        Check(Valley.Income(3,1,199.99m,0).Paid==.01m,"Cent bis zur Grenze");  // ↳ Prüft „Cent bis zur Grenze“
        foreach(var pair in new[]{(Unit.Kilogram,"0,425"),(Unit.Metre,"0,25"),(Unit.SquareMetre,"3,75"),  // ↳ Verarbeitet jedes pair aus new[]{(Unit.Kilogram,"0,425"),(Unit.Metre…
            (Unit.Litre,"4,5"),(Unit.Hour,"2,75"),(Unit.KilowattHour,"0,125"),(Unit.Celsius,"-4,2")})  // ↳ Ergänzt die Deklaration von Schleife über new[]{(Unit.Kilogram,"0,425"…
            Check(Measures.TryRead(pair.Item2,pair.Item1,out decimal parsed)&&  // ↳ Prüft Measures.TryRead(pair.Item2,pair…
                Measures.Number(parsed,pair.Item1)==pair.Item2,"Maßeinheit "+pair.Item1);  // ↳ Verknüpft die Teilausdrücke mit ==
        Check(!Measures.TryRead("0,123",Unit.Litre,out _)&&!Measures.TryRead("-2",Unit.Kilogram,out _),"Genauigkeit");  // ↳ Prüft „Genauigkeit“
        Console.WriteLine("OK Haushalte · 31 Abschlüsse, Arbeitstage, lokale Anteile und Budgetgrenze · sieben Maßeinheiten");  // ↳ Gibt "OK Haushalte · 31 Abschlüsse,… aus
    }  // ↳ Ende von Budgets
    // BP-066.07, Messprobe vor der gemeinsamen Preisrechnung: dieselbe Ware auf allen Verkaufswegen.
    // Markt und Haustür gehen vom Stückpreis der Güte aus (Game.Price) und runden je Stück; ihre
    // Aufschlüsselungen ergeben den gezahlten Betrag auf den Cent. Aufträge und Lieferverträge
    // (ValleyDirector.RewardFor) nehmen den Preis der mittleren Güte, rechnen die Güte erst nach dem
    // Runden auf und runden die ganze Menge einmal. Die Probe zählt diese Abweichungen, statt sie zu
    // verbergen. Die gemeinsame Rechnung soll sie auf null bringen, ohne laufende Verträge zu ändern.
    static void Negotiation(){  // ↳ Prüft die Gebote gegen die unabhängige Übergabe und beide Geldbestände.
        var (v,ask)=IntelligenceTests.Context();  // ↳ Startet mit drei Äpfeln und einem erreichbaren Haushalt.
        var adapter=new NeighbourBid();  // ↳ Nutzt den Adapter der echten Verhandlung.
        var before=ValleyStore.Encode(v);  // ↳ Sichert den vollständigen Hof vor der Vorschau.
        var pair=ask with{Count=2,Ask=.01m};  // ↳ Fordert eine Einigung für zwei Stück zum Mindestpreis.
        var parts=adapter.Parts(v,pair,"match");  // ↳ Schlüsselt die direkte Einigung auf.
        Check(parts.Sum(x=>x.Amount)==.02m&&parts.Any(x=>x.Label=="Wunschpreis"),"Wunschpreis für zwei Äpfel");  // ↳ Prüft die Begrenzung vor der Mengenrechnung.
        Check(adapter.Parts(v,ask,"fremd").Count==0&&adapter.Parts(v,ask with{Count=4},"middle").Count==0,"Kein Scheinangebot");  // ↳ Verwirft unbekannte Optionen und fehlende Ware.
        var ticket=v.Brain.Prepare(ask)!;  // ↳ Öffnet das Gespräch ohne Zusage.
        for(int round=0;round<3;round++){  // ↳ Vergleicht jede Variante in allen drei Runden.
            foreach(var option in ticket.State.Options){  // ↳ Bezieht auch vorsichtige und hohe Gebote ein.
                var rows=adapter.Parts(v,ticket.Ask,option.Id);  // ↳ Liest die aktuellen Preiszeilen der Variante.
                Check(rows.Sum(x=>x.Amount)==option.Total&&rows.All(x=>Euro.Round(x.Amount)==x.Amount),"Verhandlung auf den Cent");  // ↳ Verlangt Centbeträge und eine exakte Summe.
            }  // ↳ Ende des Variantenvergleichs.
            if(round<2)ticket=v.Brain.Counter(ticket,ask.Ask)!;  // ↳ Fordert bei unverändert hohem Wunschpreis die nächste Runde an.
        }  // ↳ Ende der Verhandlung.
        Check(ValleyStore.Encode(v).SequenceEqual(before),"Preisgespräch ohne Buchung");  // ↳ Erfasst auch versteckte Änderungen an Bestand und Reservierungen.
        var amount=adapter.Parts(v,ticket.Ask,ticket.Selected).Sum(x=>x.Amount);  // ↳ Bildet den Sollbetrag ausschließlich aus den Preiszeilen.
        decimal cash=v.F.Money,wallet=v.S.People[ask.Actor].Wallet;  // ↳ Merkt sich beide Konten vor dem Versand.
        Check(v.Brain.Commit(ticket,ticket.Selected).Ok&&!v.Brain.Commit(ticket,ticket.Selected).Ok,"Einmalige Zusage");  // ↳ Schließt eine doppelte Annahme aus.
        v=Reload(v);  // ↳ Lädt den Hof mit laufender Lieferung.
        for(int n=0;n<7000&&v.Busy;n++)v.Advance(1/Valley.ClockRate);  // ↳ Wartet in Spielminuten bis zur Übergabe.
        Check(!v.Busy&&v.Stock==2&&v.F.Money==cash+amount&&v.S.People[ask.Actor].Wallet==wallet-amount,"Auszahlung nach Laden");  // ↳ Vergleicht Menge, Erlös und Gegenbuchung.
    }  // ↳ Ende der Prüfung für Nachbargebote.
    internal static void Routes(){  // ↳ Definiert die Aktion Routes
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        Check(v.S.Lots.Count==0,"Frischer Hof ohne Chargen");  // ↳ Prüft „Frischer Hof ohne Chargen“
        var snap=ValleyStore.Encode(v);  // ↳ Initialisiert snap mit ValleyStore.Encode(v)
        var goods=Valley.Content.Goods.Keys.Where(Valley.Produce).Order().ToList();  // ↳ Initialisiert goods mit eine Liste aus Valley.Content.Goods.Keys.Where(Valley…
        int cases=0,graded=0,bundles=0,bundled=0,parted=0,deals=0;decimal worst=0,worstBundle=0;  // ↳ Legt cases, graded, bundles, bundled, parted, deals vom Typ int an
        foreach(string k in goods){  // ↳ Verarbeitet jedes k aus goods
            for(int q=0;q<3;q++){  // ↳ Wiederholt den Schritt, solange q<3
                decimal unit=v.Game.Price(k,q);  // ↳ Initialisiert unit mit v.Game.Price(k,q)
                Check(v.Game.PriceSteps(k,q)[^1].Price==unit,"Aufschlüsselung am Markt "+k);  // ↳ Prüft v.Game.PriceSteps(k,q)[^1].Price…
                foreach(var (id,b) in Valley.Content.Buyers){  // ↳ Setzt Routes fort
                    cases++;  // ↳ Erhöht cases um eins
                    decimal piece=Euro.Round(unit*(100+b.Premium)/100m),reward=ValleyDirector.RewardFor(v.Game.Price(k),1,q,b,0);  // ↳ Legt piece, reward vom Typ decimal an
                    if(reward!=piece){graded++;worst=Math.Max(worst,Math.Abs(reward-piece));}  // ↳ Führt den Zweig aus, wenn reward!=piece
                    var parts=v.RewardParts(k,1,q,id,0);  // ↳ Initialisiert parts mit v.RewardParts(k,1,q,id,0)
                    Check(parts.Count>0&&parts.Sum(x=>x.Amount)==reward,"Aufschlüsselung des Auftrags "+k);  // ↳ Prüft parts.Count>0&&parts.Sum(x=>x…
                    parted++;  // ↳ Erhöht parted um eins
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Zählschleife
            for(int id=2;id<=5;id++){  // ↳ Wiederholt den Schritt, solange id<=5
                var parts=v.DoorPriceParts(id,k);  // ↳ Initialisiert parts mit v.DoorPriceParts(id,k)
                Check(parts.Count>0&&parts.Sum(x=>x.Amount)==Euro.Round(v.Game.Price(k,1)*(100+v.DoorPremium(id,k))/100m),  // ↳ Prüft parts.Count>0&&parts.Sum(x=>x…
                    "Aufschlüsselung an der Haustür "+k);  // ↳ Übergibt "Aufschlüsselung an der Haustür "+k
            }  // ↳ Ende von Zählschleife
            foreach(var (id,b) in Valley.Content.Buyers){  // ↳ Setzt Routes fort
                int n=b.Limit*2;bundles++;  // ↳ Initialisiert n mit b.Limit*2
                decimal each=ValleyDirector.RewardFor(v.Game.Price(k),1,1,b,0)*n,once=ValleyDirector.RewardFor(v.Game.Price(k),n,1,b,0);  // ↳ Legt each, once vom Typ decimal an
                if(each!=once){bundled++;worstBundle=Math.Max(worstBundle,Math.Abs(each-once));}  // ↳ Führt den Zweig aus, wenn each!=once
                Check(v.RewardParts(k,n,1,id,0).Sum(x=>x.Amount)==once,"Aufschlüsselung der Vertragsmenge "+k);  // ↳ Prüft v.RewardParts(k,n,1,id,0).Sum(x…
                Check(v.RewardParts(k,n,2,id,12).Sum(x=>x.Amount)==ValleyDirector.RewardFor(v.Game.Price(k),n,2,b,12),"Aufschlüsselung mit Beziehung "+k);  // ↳ Prüft v.RewardParts(k,n,2,id,12).Sum(x…
                parted+=2;  // ↳ Ergänzt parted um 2
            }  // ↳ Ende von Schleife über goods
            if(v.DealQuote(k) is {Buyer:not ""} quote){  // ↳ Führt den Zweig aus, wenn v.DealQuote(k) is {Buyer:not ""} quote
                Check(v.DealQuoteParts(k).Sum(x=>x.Amount)==quote.Price,"Aufschlüsselung des Liefervertrags "+k);  // ↳ Prüft v.DealQuoteParts(k).Sum(x=>x…
                deals++;  // ↳ Erhöht deals um eins
            }  // ↳ Ende von Bedingung v.DealQuote(k) is {Buyer:not ""}…
        }  // ↳ Ende von Schleife über goods
        Check(snap.SequenceEqual(ValleyStore.Encode(v)),"Preisvergleich hat gebucht");  // ↳ Prüft „Preisvergleich hat gebucht“
        var fx=ValleyStore.Decode(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"Fixtures","Ernte0207.bloomtal")));  // ↳ Initialisiert fx mit ValleyStore.Decode(File.ReadAllBytes(Path…
        fx.F.Money=180.01m;  // ↳ Setzt fx.F.Money auf 180.01m
        Check(fx.Build("stand",new Cell(0,5)).Ok,"Hofstand für die Aufschlüsselung");  // ↳ Prüft „Hofstand für die Aufschlüsselung“
        var stand=fx.S.Sites.Single(b=>b.Kind=="stand");var lot=fx.S.Lots.Single();  // ↳ Initialisiert stand mit den eindeutigen Treffer aus fx.S.Sites
        fx.Buyers.First().Wallet=3.21m;  // ↳ Setzt fx.Buyers.First().Wallet auf 3.21m
        var before=ValleyStore.Encode(fx);  // ↳ Initialisiert before mit ValleyStore.Encode(fx)
        int standParts=0;  // ↳ Initialisiert standParts mit 0
        for(int n=1;n<=Math.Min(lot.N,6);n++)  // ↳ Wiederholt den Schritt, solange n<=Math.Min(lot.N,6)
            foreach(var bid in fx.Bids(stand.Id,lot.K,lot.Q,n,0)){  // ↳ Verarbeitet jedes bid aus fx.Bids(stand.Id,lot.K,lot.Q,n,0)
                var parts=fx.StandBidParts(stand.Id,lot.K,lot.Q,n,bid.Person);  // ↳ Initialisiert parts mit fx.StandBidParts(stand.Id,lot.K,lot.Q,n…
                Check(parts.Count>0&&parts.Sum(x=>x.Amount)==bid.Limit,"Aufschlüsselung am Hofstand "+lot.K+" "+n);  // ↳ Prüft parts.Count>0&&parts.Sum(x=>x…
                standParts++;  // ↳ Erhöht standParts um eins
            }  // ↳ Ende von Schleife über fx.Bids(stand.Id,lot.K,lot.Q…
        Check(standParts>0&&before.SequenceEqual(ValleyStore.Encode(fx)),"Aufschlüsselung am Hofstand hat gebucht");  // ↳ Prüft „Aufschlüsselung am Hofstand hat gebucht“
        // Dorfrunde: jeder Halt mit Ware, in der Reihenfolge von DoorShares, ergibt mit DoorRoundParts genau seinen Betrag.
        int stops=0,many=0,falling=0;  // ↳ Legt stops, many, falling vom Typ int an
        foreach(var k in goods){  // ↳ Verarbeitet jedes k aus goods
            int offset=0;  // ↳ Initialisiert offset mit 0
            foreach(var share in fx.DoorShares(k)){  // ↳ Verarbeitet jedes share aus fx.DoorShares(k)
                if(share.Units>0){  // ↳ Führt den Zweig aus, wenn share.Units>0
                    var parts=fx.DoorRoundParts(share.Household,k,share.Units,offset);  // ↳ Initialisiert parts mit fx.DoorRoundParts(share.Household,k,share…
                    Check(parts.Count>0&&parts.Sum(x=>x.Amount)==share.Value,$"Aufschlüsselung der Dorfrunde {k} {share.Household} {share.Units}+{offset}");  // ↳ Prüft parts.Count>0&&parts.Sum(x=>x…
                    stops++;if(share.Units>1||offset>0)many++;  // ↳ Erhöht stops um eins
                    if(parts[^1].Label.StartsWith("Fallender Grenzpreis"))falling++;  // ↳ Erhöht falling um eins, falls parts[^1].Label.StartsWith("Fallender…
                }  // ↳ Ende von Bedingung share.Units>0
                offset+=share.Units;  // ↳ Ergänzt offset um share.Units
            }  // ↳ Ende von Schleife über fx.DoorShares(k)
        }  // ↳ Ende von Schleife über goods
        Check(falling>0&&before.SequenceEqual(ValleyStore.Encode(fx)),"Aufschlüsselung der Dorfrunde ohne fallenden Grenzpreis oder hat gebucht");  // ↳ Prüft falling>0&&before.SequenceEqual…
        Negotiation();  // ↳ Schließt die Nachbarverhandlung bis zur Auszahlung ein.
        Console.WriteLine("OK Nachbarpreis · drei Runden, Wunschpreis, Menge, Laden und Gegenbuchung");  // ↳ Belegt die geprüften Grenzen der Vorschau.
        Console.WriteLine($"OK Preiswege · {goods.Count} Waren, drei Güten, {Valley.Content.Buyers.Count} Abnehmer · Markt und Haustür aus demselben Stückpreis, "+  // ↳ Gibt $"OK Preiswege · {goods.Count}… aus
            $"Aufschlüsselungen auf den Cent, auch {parted} für Aufträge, {deals} Lieferverträge, {standParts} Gebote am Hofstand und {stops} Halte der Dorfrunde, {falling} davon mit fallendem Grenzpreis, nichts gebucht · Aufträge und Verträge: Güte in {graded} von {cases} Fällen erst nach dem Runden, "+  // ↳ Ergänzt die Argumente von Console.WriteLine
            $"bis {Euro.Show(worst)}, Vertragsmenge in {bundled} von {bundles} Fällen einmal statt je Stück gerundet, bis {Euro.Show(worstBundle)}");  // ↳ Ergänzt die Argumente von Console.WriteLine
    }  // ↳ Ende von Routes
    public static void Run(){  // ↳ Definiert die Aktion Run
        Archive();Pricing();Budgets();Routes();  // ↳ Ruft Archive auf
        Check(Euro.Show(1234.5m)=="1.234,50 €"&&Euro.Show(-.01m,true)=="-0,01 €"&&Euro.Round(.005m)==.01m,"Deutsche Anzeige");  // ↳ Prüft „Deutsche Anzeige“
        Check(Euro.TryUnit("3,50",out var p)&&p==3.50m&&Euro.TryUnit(" 3.5 ",out var q)&&q==p,"Dezimalkomma");  // ↳ Prüft „Dezimalkomma“
        Check(Euro.TryUnit("201",out var high)&&high==201m,"Preis darf jeden Haushaltsetat übersteigen");  // ↳ Prüft „Preis darf jeden Haushaltsetat übersteigen“
        foreach(var bad in new[]{"3,005","0","-3","1,","1e2","3.000","2,1.2","NaN","-0.01","1000000000.01",""})  // ↳ Verarbeitet jedes bad aus new[]{"3,005","0","-3","1,","1e2","3.000"…
            Check(!Euro.TryUnit(bad,out _),"Ungültige Eingabe "+bad);  // ↳ Prüft !Euro.TryUnit(bad,out _)

        var v=ValleyStore.Decode(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"Fixtures","Ernte0207.bloomtal")));  // ↳ Initialisiert v mit ValleyStore.Decode(File.ReadAllBytes(Path…
        v.F.Money=180.01m;  // ↳ Setzt v.F.Money auf 180.01m
        Check(v.Build("stand",new Cell(0,5)).Ok,"Eigener Hofstand");  // ↳ Prüft „Eigener Hofstand“
        var stand=v.S.Sites.Single(b=>b.Kind=="stand");  // ↳ Initialisiert stand mit den eindeutigen Treffer aus v.S.Sites
        var lot=v.S.Lots.Single();  // ↳ Initialisiert lot mit den eindeutigen Treffer aus v.S.Lots
        int startDay=v.F.Day;  // ↳ Initialisiert startDay mit v.F.Day
        v.F.Minutes=1439;  // ↳ Setzt v.F.Minutes auf 1439
        var snap=ValleyStore.Encode(v);  // ↳ Initialisiert snap mit ValleyStore.Encode(v)
        var quote=v.StandOffer(stand.Id,lot.K,lot.Q,1,false,p)!;  // ↳ Initialisiert quote mit v.StandOffer(stand.Id,lot.K,lot.Q,1,false…
        Check(quote.Price==p&&v.StandOffer(v.Market.Id,lot.K,lot.Q,1,false,p)==null,"Stückpreis nur am Hof");  // ↳ Prüft „Stückpreis nur am Hof“
        Check(!v.Ship(quote with{Price=3.51m}).Ok&&v.StandOffer(stand.Id,lot.K,lot.Q,1,false,100m)==null&&  // ↳ Prüft „Preisgrenze und Vorschau“
              v.StandOffer(stand.Id,lot.K,lot.Q,1,false,3.555m)==null&&snap.SequenceEqual(ValleyStore.Encode(v)),"Preisgrenze und Vorschau");  // ↳ Verknüpft die Teilausdrücke mit ==
        Check(v.Ship(quote).Ok,"Verkauf startet");  // ↳ Prüft „Verkauf startet“
        v.Advance(.5);v=Reload(v);  // ↳ Rückt die Simulation um .5 vor
        decimal wallet=v.S.People[quote.Buyer].Wallet;  // ↳ Initialisiert wallet mit v.S.People[quote.Buyer].Wallet
        decimal before=v.F.Money;  // ↳ Initialisiert before mit v.F.Money
        v.Advance(100);v=Reload(v);  // ↳ Rückt die Simulation um 100 vor
        Console.WriteLine($"Prüffall {startDay} -> {v.F.Day}, Bestand {v.Stock}, Kasse {v.F.Money-before}, Gegenbuchung {wallet-v.S.People[quote.Buyer].Wallet}, Tageserlös {v.F.Log.Gain}");  // ↳ Gibt $"Prüffall {startDay} -> {v.F… aus
        Check(v.F.Day==startDay+1&&v.Stock==0&&v.F.Money==before+p&&v.S.People[quote.Buyer].Wallet==wallet-p&&  // ↳ Prüft „3,50 € über Mitternacht genau einmal“
              v.F.Log.Gain==p&&v.F.Stats["revenue"]==p&&!v.Ship(quote).Ok,"3,50 € über Mitternacht genau einmal");  // ↳ Verknüpft die Teilausdrücke mit ==
        var closed=v.Review(1);  // ↳ Initialisiert closed mit v.Review(1)
        Check(closed.Days.Single().Day==startDay&&closed.Closing==before&&  // ↳ Prüft „Offener Folgetag getrennt vom Hofbuch“
              closed.Closing+v.F.Log.Gain-v.F.Log.Cost==v.F.Money,"Offener Folgetag getrennt vom Hofbuch");  // ↳ Verknüpft die Teilausdrücke mit ==
        Check(v.Finish().Ok,"Tagesabschluss");  // ↳ Prüft „Tagesabschluss“
        var report=Reload(v).F.Reports[^1];  // ↳ Initialisiert report mit Reload(v).F.Reports[^1]
        Check(report.Profit==p&&report.Money==before+p&&report.Plus==p&&v.Review(1).Closing==before+p&&  // ↳ Prüft „Cent im Hofbuch“
              v.Review(1,1).Closing==before,"Cent im Hofbuch");  // ↳ Verknüpft die Teilausdrücke mit ==
        Console.WriteLine("OK Übertrag · 23:59 zugesagt, 3,50 € nach Mitternacht, alter Abschluss und offene Kasse, Folgetag separat gebucht");  // ↳ Gibt "OK Übertrag · 23:59 zugesagt, 3… aus
        v.F.Money+=.001m;  // ↳ Ergänzt v.F.Money um .001m
        try{ValleyStore.Encode(v);throw new Exception("Bruchcent gespeichert");}catch(InvalidDataException){}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        Console.WriteLine("OK Centpreise · Eingabe, Vorschau, 3,50 € am Hof, Mitternacht, Gegenkonto, Hofbuch und Neustart");  // ↳ Gibt "OK Centpreise · Eingabe,… aus
    }  // ↳ Ende von Run
}  // ↳ Ende von PriceTests
