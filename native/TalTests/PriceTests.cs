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
    // BP-066.07 · Vom Stückpreis der Güte über den Aufschlag bis zur Auszahlung.
    static void Negotiation(){  // ↳ Prüft die Gebote gegen die unabhängige Übergabe und beide Geldbestände.
        var (v,ask)=IntelligenceTests.Context();  // ↳ Startet mit drei Äpfeln und einem erreichbaren Haushalt.
        var adapter=new NeighbourBid();  // ↳ Nutzt den Adapter der echten Verhandlung.
        var before=ValleyStore.Encode(v);  // ↳ Sichert den vollständigen Hof vor der Vorschau.
        var pair=ask with{Count=2,Ask=.01m};  // ↳ Fordert eine Einigung für zwei Stück zum Mindestpreis.
        var parts=adapter.Parts(v,pair,"match");  // ↳ Schlüsselt die direkte Einigung auf.
        Check(parts.Sum(x=>x.Amount)==.02m&&parts.Any(x=>x.Label=="Wunschpreis"),"Wunschpreis für zwei Äpfel");  // ↳ Prüft die Begrenzung vor der Mengenrechnung.
        Check(adapter.Parts(v,ask,"fremd").Count==0&&adapter.Parts(v,ask with{Count=4},"middle").Count==0,"Kein Scheinangebot");  // ↳ Verwirft unbekannte Optionen und fehlende Ware.
        var small=v.Brain.Prepare(pair)!;  // ↳ Öffnet die echte Einigung über zwei Äpfel zum Mindestpreis.
        Check(v.Brain.CounterParts(small).SequenceEqual(parts)&&parts[^1].Amount==.01m&&parts.Count(p=>p.Label=="Wunschpreis")==1,"Ein Wunschpreis für beide Äpfel");  // ↳ Nur die weitere Menge darf den Stückpreis erneut in die Summe einbringen.
        Check(Reload(v).Brain.CounterParts(small).Count==0,"Fremde Zusage nach Laden");  // ↳ Selbst bei identischem Bestand ist das Gespräch an seine ursprüngliche Sitzung gebunden.
        var buyer=v.S.People[ask.Actor];decimal starting=buyer.Wallet;buyer.Wallet-=.01m;  // ↳ Ändert den Etat um einen Cent, ohne den niedrigen Wunschpreis unerschwinglich zu machen.
        Check(v.Brain.CounterParts(small).Count==0&&!v.Brain.Commit(small,small.Selected).Ok,"Geänderter Etat bei identischem Preis");  // ↳ Verhindert sowohl eine veraltete Erklärung als auch die verbindliche Annahme.
        buyer.Wallet=starting;  // ↳ Stellt auch die ursprüngliche Zahl der Nachkommastellen des gespeicherten Etats wieder her.
        var ticket=v.Brain.Prepare(ask)!;  // ↳ Öffnet das Gespräch ohne Zusage.
        for(int round=0;round<3;round++){  // ↳ Vergleicht jede Variante in allen drei Runden.
            foreach(var option in ticket.State.Options){  // ↳ Bezieht auch vorsichtige und hohe Gebote ein.
                var rows=adapter.Parts(v,ticket.Ask,option.Id);  // ↳ Liest die aktuellen Preiszeilen der Variante.
                Check(rows.Sum(x=>x.Amount)==option.Total&&rows.All(x=>Euro.Round(x.Amount)==x.Amount),"Verhandlung auf den Cent");  // ↳ Verlangt Centbeträge und eine exakte Summe.
            }  // ↳ Ende des Variantenvergleichs.
            Check(v.Brain.CounterParts(ticket).Sum(p=>p.Amount)==ticket.Pick!.Total,"Gebot der aktuellen Runde");  // ↳ Vergleicht die angezeigte Auswahl mit der vollständigen Zusage.
            if(round<2){  // ↳ Wechselt höchstens zweimal die Verhandlungsrunde.
                var old=ticket;ticket=v.Brain.Counter(ticket,ask.Ask)!;  // ↳ Fordert bei unverändert hohem Wunschpreis die nächste Runde an.
                Check(v.Brain.CounterParts(old).Count==0,"Überholte Gesprächsrunde");  // ↳ Alte Preiszeilen dürfen auch bei gleicher Ware nicht zurückkehren.
            }  // ↳ Ende des Rundenwechsels.
        }  // ↳ Ende der Verhandlung.
        Check(ValleyStore.Encode(v).SequenceEqual(before),"Preisgespräch ohne Buchung");  // ↳ Erfasst auch versteckte Änderungen an Bestand und Reservierungen.
        var amount=adapter.Parts(v,ticket.Ask,ticket.Selected).Sum(x=>x.Amount);  // ↳ Bildet den Sollbetrag ausschließlich aus den Preiszeilen.
        decimal cash=v.F.Money,wallet=v.S.People[ask.Actor].Wallet;  // ↳ Merkt sich beide Konten vor dem Versand.
        Check(v.Brain.Commit(ticket,ticket.Selected).Ok&&!v.Brain.Commit(ticket,ticket.Selected).Ok,"Einmalige Zusage");  // ↳ Schließt eine doppelte Annahme aus.
        Check(v.Brain.CounterParts(ticket).Count==0,"Bereits zugesagtes Gebot");  // ↳ Eine bestätigte Lieferung ist kein offenes Preisangebot mehr.
        v=Reload(v);  // ↳ Lädt den Hof mit laufender Lieferung.
        for(int n=0;n<7000&&v.Busy;n++)v.Advance(1/Valley.ClockRate);  // ↳ Wartet in Spielminuten bis zur Übergabe.
        Check(!v.Busy&&v.Stock==2&&v.F.Money==cash+amount&&v.S.People[ask.Actor].Wallet==wallet-amount,"Auszahlung nach Laden");  // ↳ Vergleicht Menge, Erlös und Gegenbuchung.
        Console.WriteLine("OK GESPRÄCHSPREIS · 2 × 0,01 €, drei Runden · geänderter Etat, ältere Runde, fremde Sitzung und abgeschlossene Zusage ohne Preiszeilen");  // ↳ Meldet die unabhängigen Gegenproben zur aktuellen Auswahl.
    }  // ↳ Ende der Prüfung für Nachbargebote.
    static void ChangedRequest(Valley source){  // ↳ Vergleicht die Bedingungen vor dem Versand und während einer geladenen Lieferung.
        foreach(bool travelling in new[]{false,true}){  // ↳ Prüft eine Ablehnung vor der Reservierung sowie den Rückweg nach der Abholung.
            var v=travelling?Reload(source):source;  // ↳ Nutzt im ersten Fall die ursprüngliche Ausgabe und im zweiten einen unabhängigen Hof.
            var quote=v.RequestQuote()!;  // ↳ Hält die noch gültige Zusage fest.
            decimal cash=v.F.Money,wallet=v.F.World.Wallet["mill"];  // ↳ Merkt sich Hofkasse und das gesonderte Konto der Mühle.
            if(travelling){  // ↳ Ändert die Bedingungen erst nach dem Versand und dem Laden.
                Check(v.Ship(quote).Ok,"Unveränderte Anfrage versenden");  // ↳ Reserviert alle drei Radieschen.
                for(int n=0;n<1000&&v.Player.Action!="carry";n++)v.Advance(.05/Valley.ClockRate);  // ↳ Wartet bis zur Abholung am Haus.
                v=Reload(v);  // ↳ Bindet die zugesagten Werte nach dem Laden erneut.
                Check(v.Player.Action=="carry"&&v.AvailableStock("radish",2)==0,"Alle Stücke unterwegs");  // ↳ Belegt die wirksame Reservierung.
            }  // ↳ Ende der Vorbereitung unterwegs.
            var report=v.F.Reports[^1];var request=v.F.World.Open!;  // ↳ Greift auf die zwei getrennten Preisquellen zu.
            var basis=report.RequestBasis;  // ↳ Sichert den ursprünglichen Kurs für die weitere reguläre Probe.
            report.RequestBasis=13.2549m;request.Reward=66m;  // ↳ Derselbe Normalpreis von 13,25 € ergibt mit dieser Grundlage einen höheren Premiumpreis.
            Check(Euro.Round(basis!.Value)==Euro.Round(report.RequestBasis.Value)&&Euro.Round(Euro.Round(report.RequestBasis.Value*1.35m)*1.23m)*3==request.Reward,"Passende falsche Rechnung");  // ↳ Bestätigt die rechnerisch stimmige Änderung bei unverändertem Schlusskurs.
            bool rejected=false;  // ↳ Verlangt eine Ablehnung auch beim Speichern.
            try{ValleyStore.Encode(v);}catch(InvalidDataException){rejected=true;}  // ↳ Eine veränderte Zusage darf nicht zur neuen Grundlage werden.
            Check(rejected,"Veränderte Anfrage gespeichert");  // ↳ Weist den Übergang in eine neue Sitzung zurück.
            if(travelling){  // ↳ Lässt die abgewiesene Übergabe bis zur Rückkehr ablaufen.
                for(int n=0;n<1000&&v.Busy;n++)v.Advance(1/Valley.ClockRate);  // ↳ Wartet in Spielminuten auf die Freigabe am Haus.
            }else Check(v.RequestQuote()==null&&!v.Ship(quote).Ok&&!v.Ship(quote with{Price=66m}).Ok,"Geänderte Anfrage blockiert");  // ↳ Weder die alte noch die angepasste Vorschau darf reservieren.
            Check(!v.Busy&&v.Player.Dispatch==null&&v.Stock==3&&v.AvailableStock("radish",2)==3&&v.F.World.Deliveries==0&&v.F.Money==cash&&v.F.World.Wallet["mill"]==wallet,"Ablehnung ohne Buchung und Sperre");  // ↳ Kontrolliert beide Konten, Bestand und Freigabe getrennt von der Anzeige.
            report.RequestBasis=basis;request.Reward=quote.Price;  // ↳ Stellt die ursprüngliche Vereinbarung im Testhof wieder her.
            Check(Reload(v).RequestQuote()?.Price==quote.Price,"Ursprüngliche Zusage erhalten");  // ↳ Die echte Anfrage bleibt nach dem Laden erfüllbar.
        }  // ↳ Ende der beiden Eingriffszeitpunkte.
        Console.WriteLine("OK Anfragebindung · gemeinsame Änderung vor Versand und nach Laden unterwegs abgewiesen, beide Konten unverändert, drei Stück frei");  // ↳ Nennt den geprüften Schutz innerhalb der laufenden Sitzung.
    }  // ↳ Ende der Gegenprobe für gemeinsam veränderte Preiswerte.
    static void SavedRequest(Valley source){  // ↳ Ändert die gespeicherten Angaben gemeinsam, bevor eine Sitzung sie übernehmen kann.
        var v=Reload(source);  // ↳ Lässt die ursprüngliche Anfrage für die Altpreisprobe unberührt.
        for(int age=0;age<=2;age++){  // ↳ Prüft jeden Tag der offenen Anfrage mit seinem damaligen Bericht.
            if(age>0)Check(v.Finish().Ok,"Tageswechsel zum Prüfen der Anfrage");  // ↳ Die Nachfrage wird neu ausgelost, die Zusage bleibt bestehen.
            var raw=ValleyStore.Encode(v);  // ↳ Sichert die gültige Datei einschließlich beider Konten und der Chargen.
            decimal basis=v.F.Reports[^(age+1)].RequestBasis!.Value;  // ↳ Liest den ungerundeten Kurs bei Erstellung der Anfrage.
            string field="\"requestBasis\":"+System.Text.Json.JsonSerializer.Serialize(basis);  // ↳ Verwendet dieselbe Zahlenschreibweise wie der Spielstand.
            void Reject(string altered){  // ↳ Ersetzt beide Angaben in einer sonst gültigen Datei.
                var changed=MigrationTests.Edit(raw,field,"\"requestBasis\":"+altered,"BPTAL02\n");  // ↳ Erhält den gerundeten Tageskurs von 13,25 €.
                changed=MigrationTests.Edit(changed,"\"reward\":65.97","\"reward\":66.00","BPTAL02\n");  // ↳ Beide falschen Grundlagen ergeben drei Stück zu je 22,00 €.
                try{ValleyStore.Decode(changed);}catch(InvalidDataException e)when(e.Message.Contains("(Region)")){return;}  // ↳ Nur die inhaltliche Ablehnung der Anfrage zählt.
                throw new Exception("Gemeinsame Änderung geladen am Anfragetag "+(age+1));  // ↳ Schützt auch Zusagen aus früheren Tagen.
            }  // ↳ Ende der Dateigegenprobe.
            Reject("13.2549");  // ↳ Diese Grundlage kann kein Tagesmarkt liefern.
            if(age==0)Reject("13.2548416");  // ↳ Mit einer anderen Nachfrage von 1,07588 wäre der Kurs möglich, mit der heute gespeicherten nicht.
            var valid=CheckedReload(v,Check);  // ↳ Nur die unveränderte Anfrage darf weiterhin geladen werden.
            Check(valid.F.World.Open!.Reward==65.97m&&valid.F.Money==v.F.Money&&valid.F.World.Wallet["mill"]==v.F.World.Wallet["mill"]&&  // ↳ Vergleicht Preis, Hofkasse und das Budget der Mühle.
                valid.Stock==v.Stock&&valid.AvailableStock("radish",2)==v.AvailableStock("radish",2)&&valid.Player.Dispatch==null&&raw.SequenceEqual(ValleyStore.Encode(v)),"Unveränderte Anfrage nach Ladeversuch");  // ↳ Es darf weder Ware noch eine Reservierung verschwinden.
        }  // ↳ Ende der drei Ladetage.
        var rain=Valley.Create(263);rain.F.Forecast="rain";Stock(rain,"lettuce",1);  // ↳ Stellt eine Salatanfrage der Mühle am Regentag nach.
        Check(rain.Finish().Ok&&rain.F.World.Open is {K:"lettuce",Reward:19.89m},"Neue Salatanfrage");  // ↳ Ein Stück zu 16,17 € mit 23 Prozent Zuschlag.
        var report=rain.F.Reports[^1];  // ↳ Rekonstruiert den belegten alten Regenkurs für dieselbe Ware.
        report.RequestBasis*=1.12m;report.Delta["lettuce"]+=1.94m;rain.F.World.Open!.Reward=22.28m;  // ↳ Die frühere Rechnung ergab 18,11 € vor dem Aufschlag der Mühle.
        var old=CheckedReload(new Valley(rain.S),Check);  // ↳ Prüft die Altzusage einschließlich der damaligen ungerundeten Grundlage.
        Check(old.Finish().Ok&&CheckedReload(old,Check).F.World.Open!.Reward==22.28m,"Alter Regenkurs nach Tageswechsel");  // ↳ Die neue Nachfrage ändert den alten Preis nicht.
        Console.WriteLine("OK ANFRAGEKURS · 13,2549 und 66,00 € vor Laden an allen drei Tagen abgewiesen, 65,97 € und beide Konten erhalten, Regenaltpreis 22,28 €");  // ↳ Meldet die Gegenprobe am gespeicherten Geschäft.
    }  // ↳ Ende der Prüfung gespeicherter Anfragen.
    static void SignedAmounts(Valley v){  // ↳ Ändert alle drei Geldbeträge am selben Vertrag und prüft unabhängig vom Menü.
        var raw=ValleyStore.Encode(v);  // ↳ Sichert den unveränderten Stand für die Gegenprobe.
        var wrong=ValleyStore.Decode(raw);  // ↳ Lädt die Zusage, bevor die Werte gemeinsam verändert werden.
        var d=wrong.Deal!;  // ↳ Verwendet acht Radieschen zu je 15,15 €.
        d.Price=122m;d.Penalty=30.50m;d.Bonus=48.80m;  // ↳ 15,25 € je Stück ergeben ebenfalls eine schlüssige Strafe und einen schlüssigen Bonus.
        bool rejected=false;  // ↳ Die Quersummen allein genügen hier nicht.
        try{ValleyStore.Encode(wrong);}catch(InvalidDataException){rejected=true;}  // ↳ Verlangt Ablehnung beim Speichern.
        Check(rejected,"Preis, Strafe und Bonus zusammen verändert");  // ↳ Erfasst das bisher nicht geprüfte gemeinsame Abweichen.
        string Contract(SupplyDeal contract)=>System.Text.Json.JsonSerializer.Serialize(contract,Data.Json);  // ↳ Schreibt genau den Vertrag mit den echten Spielstandoptionen.
        void Saved(){  // ↳ Prüft die fachliche Ablehnung beim Laden unabhängig von der Bindung im Arbeitsspeicher.
            var changed=MigrationTests.Edit(raw,Contract(v.Deal!),Contract(d),"BPTAL02\n");  // ↳ Ändert nur den Vertrag der unabhängigen Kopie.
            try{ValleyStore.Decode(changed);}catch(InvalidDataException e)when(e.Message.Contains("(Liefervertrag)")){return;}  // ↳ Ein anderer Ladefehler würde die Probe nicht belegen.
            throw new Exception("Abweichende Vertragsgrundlage vor Laden angenommen");  // ↳ Hält den Prüflauf bei einem akzeptierten Vertrag an.
        }  // ↳ Ende der Ladeprobe.
        Saved();  // ↳ Preis, Bonus und Strafe greifen bei unverändertem Beleg ineinander.
        d.Rate=d.Rate! with{Unit=15.25m};Saved();  // ↳ Prüft den ebenfalls geänderten Stückpreis gegen seine ursprüngliche Grundlage.
        d.Rate=d.Rate with{Basis=499m};Saved();  // ↳ Ein außerhalb des Markts liegender Kurs darf nicht durch gleichartige Daten gültig werden.
        d.Price=ValleyDirector.RewardFor(499m,d.Units,Valley.Content.Buyers[d.Buyer],d.Rate.Relations);  // ↳ Stellt alle Felder einschließlich des Belegs auf denselben unmöglichen Marktpreis.
        d.Penalty=Euro.Round(d.Price*Valley.DealPenaltyShare);d.Bonus=Euro.Round(d.Price*Valley.DealWeeks*Valley.DealBonusShare);  // ↳ Behält die richtigen Vertragsanteile bei.
        d.Rate=d.Rate with{Unit=d.Price/d.Units};Saved();  // ↳ Erst der unabhängige Marktvergleich kann diesen Fall abweisen.
        Check(raw.SequenceEqual(ValleyStore.Encode(v)),"Gültige Zusage nach Ladeversuchen");  // ↳ Die vier Fehlversuche dürfen den laufenden Hof nicht berühren.
        Console.WriteLine("OK VERTRAGSKURS · Preis, Strafe und Bonus gemeinsam, Stückpreis und vollständiger Beleg · vier Ladegegenproben");  // ↳ Belegt die Vertragsprüfung unabhängig von den Anfragen.
    }  // ↳ Ende der Festpreisprobe.
    static void LockedPrices(){  // ↳ Vergleicht dieselbe Anfrage nach alter und neuer Rundung am Hof mit Startwert 263.
        var v=Valley.Create(263);v.F.Money=200;  // ↳ Stellt den Hof vor der ersten Lieferung bereit.
        const string k="radish";  // ↳ Die früheren Vertrags- und Anfragebeträge stammen vom Hof vor der Umstellung.
        var quote=v.DealQuote(k);  // ↳ Liest den heutigen Preis für acht Radieschen.
        Check(quote.Price==121.20m&&v.SignDeal(quote).Ok,"Vertrag zum Stückpreis");  // ↳ Prüft acht Stück zu je 15,15 €.
        for(int i=0;i<3;i++){  // ↳ Legt drei einzeln nachverfolgbare Premiumradieschen ein.
            v.F.Bag[k][2]++;  // ↳ Verbucht die Ware im Testbestand.
            v.S.Lots.Add(new(v.F.Next++,k,2,1,v.F.Day,v.F.Day+Valley.ShelfLife(k)-1));  // ↳ Ordnet jedem Stück seine eigene Charge zu.
        }  // ↳ Ende der Testernte.
        Check(v.Finish().Ok&&v.F.World.Open is {N:3,Grade:2,Reward:65.97m},"Drei Stück zu je 21,99 €");  // ↳ Prüft die echte Anfrage nach der Nacht.
        void Reject(Action<Valley> alter){  // ↳ Prüft einen einzelnen Eingriff in einem unabhängigen Hof.
            var bad=Reload(v);alter(bad);  // ↳ Verändert die Kopie nach dem Laden.
            try{ValleyStore.Encode(new Valley(bad.S));}catch(InvalidDataException){return;}  // ↳ Prüft die gespeicherten Werte auch ohne den ursprünglichen Vergleichswert der Sitzung.
            throw new Exception("Abweichende Preisgrundlage akzeptiert");  // ↳ Meldet eine unerkannte Preisänderung.
        }  // ↳ Ende der Gegenprobe.
        Reject(x=>x.F.World.Open!.Reward=66m);  // ↳ Der frühere Gesamtpreis darf keine neue Anfrage ersetzen.
        Reject(x=>x.F.Reports[^1].RequestBasis+=.01m);  // ↳ Der ungerundete Kurs muss zur Tagesänderung passen.
        Reject(x=>x.F.Reports[^1].RequestBasis=null);  // ↳ Die alte Rechnung darf den neuen Preis nicht bestätigen.
        SignedAmounts(v);  // ↳ Prüft die gemeinsame Änderung des Vertragspreises und seiner Folgebeträge.
        SavedRequest(v);  // ↳ Prüft die gemeinsame Änderung vor dem Laden.
        ChangedRequest(v);  // ↳ Prüft eine gleichzeitig veränderte Grundlage und Forderung unabhängig von der Einzelprüfung.
        var old=Reload(v);  // ↳ Bildet den vor der Änderung gespeicherten Hof mit denselben Waren nach.
        old.F.Reports[^1].RequestBasis=null;  // ↳ Frühere Abschlüsse enthalten nur den gerundeten Normalpreis.
        old.F.World.Open!.Reward=66m;  // ↳ Bewahrt den ursprünglichen Gesamtpreis der drei Radieschen.
        var deal=old.Deal!;  // ↳ Setzt auch die laufende Lieferung auf die früheren Festbeträge.
        deal.Rate=null;  // ↳ Stellt den Altvertrag ohne Festpreisbeleg aus der früheren Fassung her.
        deal.Price=121.23m;deal.Penalty=30.31m;deal.Bonus=48.49m;  // ↳ Übernimmt die drei Werte vor der Rundungsänderung.
        var bytes=ValleyStore.Encode(new Valley(old.S));  // ↳ Erstellt eine eigene Sitzung für die historischen Ausgangsdaten ohne neues Zusatzfeld.
        old=ValleyStore.Decode(bytes);  // ↳ Liest die gebundenen Beträge zurück.
        Check(bytes.SequenceEqual(ValleyStore.Encode(old))&&old.Deal is {Price:121.23m,Penalty:30.31m,Bonus:48.49m},"Altvertrag unverändert");  // ↳ Verlangt einen bytegleichen Hof mit den alten Vertragswerten.
        foreach(var (farm,price,fixedPrice) in new[]{(old,66m,121.23m),(v,65.97m,121.20m)}){  // ↳ Verfolgt beide Vereinbarungen bis zur Auszahlung.
            Check(farm.Finish().Ok,"Tageswechsel mit Anfrage");  // ↳ Ändert den Tageskurs, während die Anfrage offen ist.
            var next=Reload(farm);  // ↳ Prüft die Anfrage gegen den Abschluss ihres ursprünglichen Ausgabetags.
            decimal cash=next.F.Money,wallet=next.F.World.Wallet["mill"];  // ↳ Hält beide Konten vor dem Verkauf fest.
            var agreed=next.F.World.Open!;  // ↳ Hält den ursprünglichen Auftrag für die Gegenprobe nach der Bezahlung fest.
            Check(next.RequestQuote() is {} offer&&offer.Price==price&&next.Ship(offer).Ok,"Gebundener Anfragepreis");  // ↳ Sendet die drei Radieschen zum vereinbarten Preis ab.
            for(int n=0;n<1000&&next.Busy;n++)next.Advance(1/Valley.ClockRate);  // ↳ Wartet in Spielminuten auf die Übergabe.
            Check(!next.Busy&&next.F.World.Open==null&&next.F.Money==cash+price&&next.F.World.Wallet["mill"]==wallet-price,"Preisbindung bis zur Auszahlung");  // ↳ Prüft Erlös und gleich hohe Gegenbuchung.
            next.F.World.Open=agreed;  // ↳ Versucht eine bereits bezahlte Anfrage erneut einzusetzen.
            bool denied=false;  // ↳ Prüft die erneute Verwendung unabhängig vom verbliebenen Warenbestand.
            try{ValleyStore.Encode(next);}catch(InvalidDataException){denied=true;}  // ↳ Abgerechnete Anfragen sind keine gültigen offenen Zusagen.
            Check(denied,"Abgerechnete Zusage erneut gespeichert");  // ↳ Verlangt die Ablehnung für alte und neue Preise.
            next.F.World.Open=null;  // ↳ Stellt den abgerechneten Zustand vor dem Liefertermin wieder her.
            while(next.F.Day<quote.First)Check(next.Finish().Ok,"Tag vor der Lieferung");  // ↳ Wartet auf den ersten Vertragstermin.
            for(int i=0;i<quote.Units;i++){  // ↳ Stellt die vertragliche Menge in der Mindestgüte bereit.
                next.F.Bag[k][1]++;  // ↳ Zählt ein Stück für die Lieferung.
                next.S.Lots.Add(new(next.F.Next++,k,1,1,next.F.Day,next.F.Day+Valley.ShelfLife(k)-1));  // ↳ Führt jede Einheit als frische Charge.
            }  // ↳ Ende der Liefermenge.
            next=Reload(next);  // ↳ Lädt den gebundenen Vertrag unmittelbar vor der Abrechnung erneut.
            var changed=Reload(next);var contract=changed.Deal!;  // ↳ Prüft beide Arten von Zusage am tatsächlichen Abholtag.
            var original=ValleyStore.Encode(changed);  // ↳ Vergleicht auch alle unabhängigen Buchungen und Warenbestände.
            var terms=(contract.Price,contract.Penalty,contract.Bonus,contract.Rate);  // ↳ Merkt den gültigen Vertrag zur Gegenprobe.
            contract.Price=122m;contract.Penalty=30.50m;contract.Bonus=48.80m;contract.Rate=null;  // ↳ Auch das Entfernen eines geladenen Belegs kann die Bindung nicht umgehen.
            Check(!changed.Finish().Ok,"Geänderte Abholung hat den Hof abgeschlossen");  // ↳ Der Tagesabschluss muss vor jeder Buchung anhalten.
            (contract.Price,contract.Penalty,contract.Bonus,contract.Rate)=terms;  // ↳ Nur die manipulierten Felder zurückstellen.
            Check(original.SequenceEqual(ValleyStore.Encode(changed)),"Ablehnung hat Geld, Zeit, Ware oder Buchungen verändert");  // ↳ Belegt den unveränderten Gesamtzustand beim Alt- und Neuvertrag.
            Check(next.Finish().Ok&&next.F.Reports[^1].Log.Income.GetValueOrDefault("Lieferungen")==fixedPrice,"Vertrag zum Festpreis bezahlt");  // ↳ Verlangt den jeweils zugesagten Preis in der Tagesbilanz.
        }  // ↳ Ende beider Zahlungswege.
        Console.WriteLine("OK Preisbindung · 66,00 € und 65,97 € nach Tagwechsel und Laden bezahlt, Altvertrag 121,23 €, Neuvertrag 121,20 €, drei Gegenproben");  // ↳ Dokumentiert alte und neue Festpreise.
    }  // ↳ Ende der Prüfung gebundener Preise.
    static void CheckSupply(Valley v,string k){  // ↳ Rechnet alle Güten und den Mengenabschlag unabhängig vom Preisweg auf den Cent nach.
        byte[] before=ValleyStore.Encode(v);  // ↳ Schützt unter anderem Waren, Zufallszustand, Nachfrage und beide Kassen.
        var good=Valley.Content.Goods[k];var quote=v.F.Market[k];  // ↳ Liest die tatsächliche Saison und die eingetroffene Menge.
        decimal basis=good.Base;  // ↳ Ohne Markt bleibt vor der Güte der Grundpreis.
        if(v.F.Options.Market)basis*=Decimals.From(quote.Interest)*(good.Season.Contains(v.F.Season)?1.12m:1);  // ↳ Das Wetter liefert keinen eigenen Zuschlag.
        decimal factor=v.F.Options.Market?(100+v.Scarcity(k))/100m:1;  // ↳ Nur die tatsächliche Lücke der Ware erhöht den Preis.
        decimal Supply(int extra)=>v.F.Options.Market?Math.Max(.55m,1-(quote.Supply+extra)*.032m)*factor:1;  // ↳ Zählt jedes zusätzlich angebotene Stück genau einmal bis zur Untergrenze.
        for(int q=0;q<3;q++){  // ↳ Prüft die drei Güten unabhängig von der Liefermenge.
            decimal Unit(int extra)=>Math.Max(.01m,Euro.Round(basis*Supply(extra)*(q==0?.8m:q==1?1:1.35m)));  // ↳ Rundet erst nach der Güte und vor dem Zusammenzählen.
            foreach(int extra in new[]{0,1,16}){  // ↳ Prüft das erste Stück, den Grenzpreis und die Preisuntergrenze.
                var rows=v.Game.PriceSteps(k,q,extra);  // ↳ Verwendet die Aufschlüsselung des Markts.
                Check(v.Game.Price(k,q,extra)==Unit(extra)&&rows[^1].Price==Unit(extra),"Regionaler Stückpreis "+k);  // ↳ Verlangt denselben Betrag in Anzeige und Rechnung.
                Check(rows.Count(x=>x.Label.StartsWith("Regionales Angebot"))==(Supply(0)==1?0:1)&&  // ↳ Eine einzige Zeile enthält die regionale Versorgung.
                    rows.All(x=>!x.Label.StartsWith("Regenwetter")&&!x.Label.StartsWith("Knappheit im Tal")),"Doppelter Angebotseinfluss "+k);  // ↳ Verwirft zusätzliche Wetter- oder Knappheitszeilen.
            }  // ↳ Ende der Mengenprobe.
            Check(v.Game.Value(k,q,3)==Unit(0)+Unit(1)+Unit(2),"Grenzpreise "+k);  // ↳ Prüft die Reihenfolge der Stücke im Warenlos.
            var buyer=Valley.Content.Buyers.First();  // ↳ Vergleicht denselben Marktwert mit der Rechnung eines Abnehmers.
            Check(v.RewardParts(k,3,q,buyer.Key,0).Sum(x=>x.Amount)==3*Euro.Round(Unit(0)*(100+buyer.Value.Premium)/100),"Auftrag mit regionalem Angebot "+k);  // ↳ Schützt die Rundung des Stückpreises.
        }  // ↳ Ende der Güteprobe.
        Check(before.SequenceEqual(ValleyStore.Encode(v)),"Preisvorschau hat den Hof verändert");  // ↳ Die Vorschau darf weder buchen noch das Angebot ändern.
    }  // ↳ Ende der unabhängigen Preisprobe.
    static void RegionalSupply(){  // ↳ Prüft die echten Wirkungsketten in getrennten Höfen.
        static void Tomorrow(Valley v,string sky){  // ↳ Legt nur das Wetter fest und lässt den Hof die Folgen berechnen.
            v.F.Forecast=sky;Check(v.Finish().Ok,"Tagesabschluss bei "+sky);  // ↳ Verwendet die reguläre Eröffnung einschließlich der regionalen Versorgung.
        }  // ↳ Ende der Wettervorgabe.
        var rain=Valley.Create(263);Tomorrow(rain,"rain");  // ↳ Ein Regentag ohne Lieferausfall.
        Check(rain.RegionalShortage==0&&rain.Game.Price("lettuce")==16.17m&&rain.Game.Price("berry")==18.62m,"Regen ohne Preisaufschlag");  // ↳ Vor der Umstellung lagen die Preise bei 18,11 und 20,85 Euro.
        var hail=Valley.Create(1);Check(hail.SetChainRules(0,2,0).Ok,"Hagel ohne Trockenlücke");  // ↳ Lässt die Hagelkette aktiv und isoliert sie von der Trockenheit.
        for(int i=0;i<16;i++)Tomorrow(hail,"sun");  // ↳ Erzeugt den heißen Vortag über die tatsächliche Wetterfolge.
        Tomorrow(hail,"rain");  // ↳ Löst einen Gewitterguss mit Hagel aus.
        Check(hail.HailToday&&hail.F.Tiles.Count==0&&hail.RegionalShortage==0,"Hagel ohne Ausfall");  // ↳ Kein Beet und keine regionale Lücke bedeuten keinen Preisaufschlag.
        foreach(string key in new[]{"lettuce","berry"}){CheckSupply(rain,key);CheckSupply(hail,key);}  // ↳ Schützt beide Waren vor der früheren Regenprämie.
        var dry=Valley.Create(263);var wet=Valley.Create(263);var frost=Valley.Create(263);  // ↳ Jede Ursache erhält eine getrennte Vergleichsfolge.
        Check(dry.SetChainRules(2,0,0).Ok&&wet.SetChainRules(0,2,0).Ok&&frost.SetChainRules(0,0,2).Ok,"Wirkungsketten trennen");  // ↳ Vergleicht die Wirkungen unabhängig voneinander.
        for(int i=0;i<9;i++)Tomorrow(dry,"sun");  // ↳ Erreicht eine echte trockenheitsbedingte Lücke.
        for(int i=0;i<5;i++)Tomorrow(wet,"rain");  // ↳ Erreicht eine echte nässebedingte Lücke.
        for(int day=1;day<60;day++)Tomorrow(frost,day>=57?"sun":day%3==0?"rain":"cloud");  // ↳ Erreicht eine bestehende Frostfolge nach dem geschützten ersten Jahr.
        foreach(var v in new[]{dry,wet,frost}){  // ↳ Prüft den Markt mit und ohne eingeschaltete Preisbildung.
            Check(v.RegionalShortage>0&&v.Scarcity("lettuce")>0,"Engpass fehlt");  // ↳ Verlangt eine wirksame Versorgungslücke.
            CheckSupply(v,"lettuce");v.F.Market["lettuce"].Supply=4;CheckSupply(v,"lettuce");  // ↳ Verrechnet die bestehende Knappheit mit vier weiteren Stücken.
            v.F.Options.Market=false;CheckSupply(v,"lettuce");  // ↳ Prüft, dass auch ein tatsächlich vorhandener Engpass dann keinen Preis verändert.
        }  // ↳ Ende des Wettervergleichs.
        var neighbour=Valley.Create(263);neighbour.ConfigureMind("world",new(Assistance.Autonomous));  // ↳ Lässt den Nachbarhof seine Kultur selbst bestimmen.
        for(int i=0;i<8&&!neighbour.Neighbours.Any(f=>f.LastDay==neighbour.F.Day);i++)Check(neighbour.Finish().Ok,"Nachbarlieferung");  // ↳ Wartet auf die erste Lieferung nach der Markteröffnung.
        var farm=neighbour.Neighbours.First(f=>f.LastDay==neighbour.F.Day);  // ↳ Wählt die tatsächlich gelieferte Ware.
        var quote=neighbour.F.Market[farm.Last];  // ↳ Vergleicht den Eröffnungskurs mit dem späteren Tagespreis.
        decimal opening=quote.History[^1]+neighbour.F.Reports[^1].Delta[farm.Last];  // ↳ Liest den vor der Lieferung festgeschriebenen Eröffnungspreis.
        Check(quote.Supply==farm.Units&&farm.Units>0&&neighbour.Game.Price(farm.Last)<opening,"Nachbarlieferung nach der Eröffnung");  // ↳ Verlangt die echte Menge und eine Wirkung auf den Tageskurs.
        CheckSupply(neighbour,farm.Last);  // ↳ Verhindert einen zweiten Abschlag für dieselbe Lieferung.
        Stock(neighbour,farm.Last,2);  // ↳ Bietet genau dieselbe Ware nach der Nachbarlieferung an.
        var sale=neighbour.Offer(neighbour.Market.Id,farm.Last,1,2)!;  // ↳ Verwendet die reguläre Abnahme beider Stücke.
        var rows=neighbour.MarketParts(sale);  // ↳ Die Nachbarlieferung steckt bereits im regionalen Angebot.
        Check(rows.Count==2&&rows.All(r=>r.Count(p=>p.Label.StartsWith("Regionales Angebot"))==1)&&  // ↳ Der regionale Einfluss zählt einmal pro Stück.
            rows.SelectMany(r=>r).Count(p=>p.Label.StartsWith("Menge dieser Fahrt"))==1&&rows.Sum(r=>r.Sum(p=>p.Amount))==sale.Price,"Lieferung und eigene Menge am Dorfmarkt");  // ↳ Nur das zweite Stück erhält den zusätzlichen Mengenabschlag.
        Console.WriteLine("OK REGIONALANGEBOT · Regen und Hagel ohne Ausfall, Trockenheit, Dauerregen, Spätfrost, Markt aus, Nachbarlieferung nach Eröffnung, Vorschau ohne Buchung");  // ↳ Meldet die geprüften Preiswege.
    }  // ↳ Ende der regionalen Preisprobe.
    static void NeighbourPrice(){  // ↳ Die Meldung über einen Nachbarhof muss die tatsächliche Änderung pro Stück nennen.
        var start=Valley.Create(263);start.ConfigureMind("world",new(Assistance.Autonomous));  // ↳ Die reguläre Anbauplanung bestimmt Kultur und Lieferdatum.
        for(int day=0;day<8&&!start.Neighbours.Any(f=>f.Plan?.Due==start.F.Day+1);day++)Check(start.Finish().Ok,"Auf die erste Lieferankündigung warten");  // ↳ Am Vortag verzweigen.
        var farm=start.Neighbours.First(f=>f.Plan?.Due==start.F.Day+1);  // ↳ Die erste angekündigte Lieferung in drei Marktlagen vergleichen.
        var plan=farm.Plan!;string crop=plan.Crop;  // ↳ Die Nachbarmenge ist vor den eigenen Verkäufen bekannt.
        foreach(var (market,count) in new[]{(true,0),(true,25),(false,0)}){  // ↳ Normaler Handel, gesättigter Markt und fester Preis.
            var v=CheckedReload(start,Check);v.F.Options.Market=market;  // ↳ Für die feste Variante sind Preisbewegungen ausgeschaltet.
            if(count>0){  // ↳ Das Vorangebot aus fünf echten Verkäufen aufbauen.
                Stock(v,crop,count,0);  // ↳ Die vorbereitete Ernte in der einfachsten Güte in fünf Marktgängen verkaufen.
                for(int turn=0;turn<5;turn++){  // ↳ Je fünf Stück passen in die Handladung.
                    var offer=v.Offer(v.Market.Id,crop,0,5)!;  // ↳ Das verbindliche Angebot vor dem Aufbruch erfassen.
                    decimal cash=v.F.Money,wallet=v.S.People[offer.Buyer].Wallet;  // ↳ Beide Kassen unabhängig vergleichen.
                    Check(offer.Units==5&&v.MarketParts(offer).Sum(r=>r.Sum(p=>p.Amount))==offer.Price&&v.Ship(offer).Ok,"Fünferladung zum Dorfmarkt");  // ↳ Der Stückpreis jeder Position zählt genau einmal.
                    for(int n=0;n<300&&v.Selling;n++)v.Advance(1/Valley.ClockRate);  // ↳ Bis zur tatsächlichen Übergabe gehen.
                    Check(!v.Selling&&v.F.Money==cash+offer.Price&&v.S.People[offer.Buyer].Wallet==wallet-offer.Price,"Beide Kassen nach dem Marktgang");  // ↳ Keine Rundungsdifferenz zwischen Angebot und Zahlung.
                }  // ↳ Alle fünf Verkäufe müssen am Vortag abgeschlossen sein.
                Check(v.F.Market[crop].Supply==25&&v.Stock==0,"Vorangebot von 25 Stück");  // ↳ Nach der nächtlichen Abnahme bleiben 15 Stück am Markt.
            }  // ↳ Die Vergleichshöfe verkaufen selbst nichts.
            v=CheckedReload(v,Check);Check(v.Finish().Ok,"Morgen der Nachbarlieferung");  // ↳ Erst die Tageseröffnung, dann die angekündigte Lieferung.
            v=CheckedReload(v,Check);  // ↳ Die Meldung und die geänderte Marktlage müssen zusammen erhalten bleiben.
            var quote=v.F.Market[crop];decimal opening=quote.History[^1]+v.F.Reports[^1].Delta[crop];  // ↳ Der Tagesbericht erfasst den Preis vor den Nachbarlieferungen.
            decimal current=v.Game.Price(crop);  // ↳ Dieser Betrag gilt nach der Lieferung für das erste Stück normaler Güte.
            Check(quote.Supply==(!market?0:plan.Units+(count>0?15:0))&&(market&&count==0?current<opening:current==opening),"Angebotsgrenze bei Nachbarlieferung");  // ↳ Festpreis und Untergrenze bleiben auf denselben Cent stabil.
            string notice=v.Notices.Single(n=>n.Day==v.F.Day&&n.Kind==BulletinKind.Market&&n.Text.Contains(Valley.EstateName(farm.Id),StringComparison.Ordinal)&&  // ↳ Nur die tatsächliche Ankunft dieses Betriebs prüfen.
                n.Text.Contains($"{plan.Units} × {Valley.Content.Goods[crop].Name}",StringComparison.Ordinal)).Text;  // ↳ Name und Partie statt Satzanfang, der Wortlaut wechselt je Partie (BP-086.05).
            Check(notice.Contains(Euro.Show(current))&&(market&&count==0?notice.Contains(Euro.Show(opening))&&!notice.Contains("unverändert"):notice.Contains("unverändert")),"Falsche Preiswirkung im Talboten · "+notice);  // ↳ Die Meldung darf bei unverändertem Preis keinen Rückgang behaupten.
        }  // ↳ Ende des Vergleichs der drei Marktlagen.
        Console.WriteLine("OK LIEFERWIRKUNG · fünf Verkäufe zu je fünf Stück, beide Kassen, Talbote nach Laden bei Preisrückgang, Untergrenze und Festpreis");  // ↳ Den Einfluss der Lieferung von anderen Tagesänderungen trennen.
    }  // ↳ Ende der Preisprobe am Liefertag.
    static void ChangedSale(){  // ↳ Zwei übereinstimmende, nachträglich ersetzte Preisbelege sind keine neue Zusage.
        const string k="lettuce";  // ↳ Am Regentag unterscheiden sich alte und aktuelle Preisrechnung.
        foreach(string change in new[]{"Regen","Stückpreis","Festpreis"})foreach(bool loaded in new[]{false,true}){  // ↳ Versand und Wiedereinstieg bilden jeweils den verbindlichen Ausgangspunkt.
            var v=Valley.Create(263);v.F.Money=200;v.F.Forecast="rain";  // ↳ Der Stand ist bezahlbar, der Regen erzeugt keine Versorgungslücke.
            Check(v.Finish().Ok&&v.Build("stand",new Cell(0,5)).Ok,"Verkauf am Regentag vorbereiten");  // ↳ Beide Wege sind auf demselben Hof verfügbar.
            Stock(v,k,1);  // ↳ Die Ware bleibt über Nacht frisch.
            int stand=v.S.Sites.Single(b=>b.Kind=="stand").Id;  // ↳ Ermittelt den gebauten Verkaufsort.
            var offer=change=="Stückpreis"?v.StandOffer(stand,k,1,1,false,1m)!:v.Offer(v.Market.Id,k,1,1)!;  // ↳ Auch der niedrigere Ersatzpreis wäre als neues Gebot zulässig.
            if(change=="Festpreis")v.F.Minutes=1439;  // ↳ Verschiebt die Übergabe bis nach dem Tageswechsel.
            Check(v.Ship(offer).Ok,"Verkaufszusage");  // ↳ Startet den tatsächlichen Transport.
            if(change=="Festpreis")v.Advance(1/Valley.ClockRate);  // ↳ Lässt die Simulation den Vortagespreis festschreiben.
            if(loaded)v=CheckedReload(v,Check);  // ↳ Lädt nur den echten Auftrag vor der Veränderung.
            var buyer=v.S.People[offer.Buyer];var jobs=v.Player.Jobs;  // ↳ Verkäufer und Haushalt führen getrennte Belege.
            decimal cash=v.F.Money,wallet=buyer.Wallet;  // ↳ Beide Konten nach einem eventuellen Tageswechsel sichern.
            TaskOrder Alter(TaskOrder j)=>change switch{  // ↳ Ersetzt dieselbe Preisangabe auf beiden Seiten.
                "Regen"=>j with{RegionalPrice=false},  // ↳ Würde den historischen Zuschlag auslösen.
                "Stückpreis"=>j with{UnitPrice=.99m},  // ↳ Bleibt innerhalb der Gebotsgrenze.
                _=>j with{Agreed=j.Agreed+.01m}};  // ↳ Würde die echte Mitternachtszusage um einen Cent erhöhen.
            if(change=="Festpreis")Check(jobs[^1].Agreed==offer.Price,"Unveränderter Vortagespreis");  // ↳ Belegt den regulären Übergang von der Zusage zum Festpreis.
            jobs[^1]=Alter(jobs[^1]);buyer.Jobs[0]=Alter(buyer.Jobs[0]);  // ↳ Die Belege widersprechen einander nicht.
            bool rejected=false;  // ↳ Prüft Speichern und Übergabe unabhängig voneinander.
            try{ValleyStore.Encode(v);}catch(InvalidDataException){rejected=true;}  // ↳ Ein veränderter Auftrag darf nicht als Altstand ausgegeben werden.
            for(int n=0;n<1000&&v.Busy;n++)v.Advance(1/Valley.ClockRate);  // ↳ Lässt die Ware nach der abgewiesenen Übergabe zurückkehren.
            Check(!v.Busy&&v.Stock==1&&v.AvailableStock(k,1)==1&&v.F.Money==cash&&buyer.Wallet==wallet&&v.F.Market[k].Supply==0,  // ↳ Keine Abgabe, Gegenbuchung, dauerhafte Sperre oder Marktänderung.
                $"Veränderte Zusage ausgeführt · {change} · geladen {loaded} · gebucht {v.F.Money-cash}");  // ↳ Nennt im Fehlerfall den tatsächlich verbuchten Betrag.
            Check(rejected&&CheckedReload(v,Check).Stock==1,"Veränderte Zusage gespeichert oder Rückkehr nicht ladbar");  // ↳ Der bereinigte Hof ist wieder speicherbar.
        }  // ↳ Alle sechs Kombinationen sind unabhängig.
        Console.WriteLine("OK VERKAUFSBINDUNG · Preisart, Stückpreis und Festpreis beidseitig geändert, vor und nach Laden ohne Buchung, Ware wieder frei");  // ↳ Kennzeichnet die gesonderte Prüfung im Preiswegelauf.
    }  // ↳ Ende der Gegenproben zur laufenden Zusage.
    static void RainCommitments(){  // ↳ Trennt alte Wetterzusagen von neuen Marktpreisen beim Speichern und Auszahlen.
        foreach(bool old in new[]{false,true}){  // ↳ Verwendet denselben Regenhof für beide Preisgenerationen.
            var v=Valley.Create(263);v.F.Forecast="rain";Check(v.Finish().Ok,"Regentag mit Verkaufsweg");  // ↳ Erzeugt die Bedingungen der alten Zusage.
            const string k="lettuce";v.F.Bag[k][1]=1;  // ↳ Legt eine Portion Kopfsalat für den Verkauf bereit.
            v.S.Lots.Add(new(v.F.Next++,k,1,1,v.F.Day,v.F.Day+Valley.ShelfLife(k)-1));  // ↳ Bindet die Portion an eine gültige Charge.
            var offer=v.Offer(v.Market.Id,k,1,1)!;  // ↳ Holt den aktuellen Preis des Dorfs.
            Check(offer.Price==16.17m&&v.Ship(offer).Ok,"Kopfsalat versenden");  // ↳ Beginnt den tatsächlichen Transport.
            var seller=v.Player.Jobs;var buyer=v.S.People[offer.Buyer].Jobs;  // ↳ Prüft beide Seiten der Übergabe.
            if(!old){  // ↳ Prüft eine gemeinsame Änderung im gespeicherten Hof vor dem ersten Laden.
                var raw=ValleyStore.Encode(v);  // ↳ Tag zwei mit erst heute geernteter Ware.
                string Json(TaskOrder job)=>System.Text.Json.JsonSerializer.Serialize(job,Data.Json);  // ↳ Ersetzt gezielt nur die beiden Aufträge.
                foreach(var job in new[]{seller[^1],buyer[0]})  // ↳ Trägt auf beiden Seiten den gleichen höheren Festpreis ein.
                    raw=MigrationTests.Edit(raw,Json(job),Json(job with{Agreed=offer.Price+1}),"BPTAL02\n");  // ↳ Die übrigen Daten bleiben gültig.
                bool rejected=false;  // ↳ Ein heutiger Salat kann gestern noch nicht unterwegs gewesen sein.
                try{ValleyStore.Decode(raw);}catch(InvalidDataException e)when(e.Message.Contains("Liefercharge")){rejected=true;}  // ↳ Verlangt den Widerspruch zur Liefercharge.
                Check(rejected,"Erfundener Vortagespreis für heutige Ware geladen");  // ↳ Der unveränderte Spielstand bleibt anschließend nutzbar.
            }  // ↳ Ende der Probe am gespeicherten Hof.
            Check(seller[^1].RegionalPrice&&buyer[0].RegionalPrice,"Preisart fehlt");  // ↳ Verlangt die neue Preisrechnung bei neuen Aufträgen.
            if(old){  // ↳ Stellt die gespeicherte Auftragsform vor der Umstellung wieder her.
                seller[^1]=seller[^1] with{RegionalPrice=false};  // ↳ Ändert zunächst nur die Verkaufsseite.
                bool rejected=false;  // ↳ Merkt, ob die unpassenden Aufträge verworfen werden.
                try{ValleyStore.Encode(v);}catch(InvalidDataException){rejected=true;}  // ↳ Prüft die echte Speichergrenze.
                Check(rejected,"Widersprüchliche Preisarten gespeichert");  // ↳ Schließt eine einseitige Umschaltung aus.
                buyer[0]=buyer[0] with{RegionalPrice=false};  // ↳ Bei Altständen fehlt die Preisart auch auf Käuferseite.
                v=new Valley(v.S,false);  // ↳ Simuliert eine bereits vor dem Laden bestehende Zusage aus dem alten Preisverfahren.
            }  // ↳ Ende der Altstandsvorbereitung.
            decimal cash=v.F.Money,wallet=v.S.People[offer.Buyer].Wallet,due=old?18.11m:16.17m;  // ↳ Vergleicht die beiden tatsächlich vereinbarten Stückpreise.
            v=CheckedReload(v,Check);  // ↳ Fordert bytegleichen Speicherstand vor der Übergabe.
            for(int n=0;n<1000&&v.Busy;n++)v.Advance(1/Valley.ClockRate);  // ↳ Führt den Auftrag in Spielminuten aus.
            Check(!v.Busy&&v.Stock==0&&v.F.Money==cash+due&&v.S.People[offer.Buyer].Wallet==wallet-due&&v.F.Market[k].Supply==1,"Alte und neue Zusage getrennt auszahlen");  // ↳ Verlangt Gegenbuchung und genau ein geliefertes Stück.
            CheckSupply(v,k);  // ↳ Der eigene Verkauf drückt den laufenden Tagespreis genau einmal, auch nach einer Altzusage.
        }  // ↳ Ende der beiden Abrechnungen.
        RainStand();  // ↳ Prüft zusätzlich eine alte Direktzusage oberhalb der neuen Preisgrenze.
        Console.WriteLine("OK REGENZUSAGE · alter Kopfsalatpreis 18,11 €, neuer Preis 16,17 €, Laden und Gegenbuchung, einseitiger Wechsel abgewiesen");  // ↳ Meldet die gesicherten Vertragsbeträge.
    }  // ↳ Ende der Altstandsprobe.
    static void RainStand(){  // ↳ Prüft ein vor der Umstellung fest zugesagtes Höchstgebot.
        var v=Valley.Create(263);v.F.Money=200;v.F.Forecast="rain";  // ↳ Verwendet dieselben Bedingungen wie beim alten Standverkauf.
        Check(v.Finish().Ok&&v.Build("stand",new Cell(0,5)).Ok,"Hofstand am Regentag");  // ↳ Baut den Hofstand am ursprünglichen Standort.
        const string k="lettuce";const int customer=3;const decimal agreed=23.72m;  // ↳ Jonas hatte für ein Stück Kopfsalat 23,72 Euro geboten.
        v.F.Bag[k][1]=1;v.S.Lots.Add(new(v.F.Next++,k,1,1,v.F.Day,v.F.Day+Valley.ShelfLife(k)-1));  // ↳ Stellt ein frisches Stück in der ursprünglichen Güte bereit.
        int stand=v.S.Sites.Single(b=>b.Kind=="stand").Id;  // ↳ Verwendet den gebauten Stand.
        var bid=v.Bids(stand,k,1,1,0).Single(b=>b.Person==customer);  // ↳ Ermittelt die heutige Grenze für denselben Haushalt.
        Check(bid.Limit<agreed&&v.PersonalOffer(stand,k,1,1,false,agreed,customer)==null,"Keine alte Preisgrenze für neue Gebote");  // ↳ Hält den historischen Betrag aus dem aktuellen Angebot heraus.
        Check(v.Ship(v.PersonalOffer(stand,k,1,1,false,bid.Limit,customer)!).Ok,"Standzusage vorbereiten");  // ↳ Erzeugt die vollständige Auftragsfolge.
        var seller=v.Player.Jobs;var buyer=v.S.People[customer].Jobs;  // ↳ Bezieht die Verkaufsperson und den Haushalt ein.
        seller[^1]=seller[^1] with{RegionalPrice=false,UnitPrice=agreed};  // ↳ Stellt die gespeicherte Direktzusage des Verkäufers wieder her.
        buyer[0]=buyer[0] with{RegionalPrice=false,UnitPrice=agreed};  // ↳ Stellt die zugehörige Kaufzusage des Haushalts wieder her.
        v=new Valley(v.S,false);  // ↳ Übernimmt die historischen Belege als eigene Sitzung ohne erneute Wetterwirkung.
        decimal cash=v.F.Money,wallet=v.S.People[customer].Wallet;  // ↳ Hält die Kontostände vor der Übergabe fest.
        v=CheckedReload(v,Check);  // ↳ Die niedrigere heutige Grenze darf den alten Spielstand nicht sperren.
        for(int n=0;n<1000&&v.Busy;n++)v.Advance(1/Valley.ClockRate);  // ↳ Schließt den Weg bis zum Stand ab.
        Check(!v.Busy&&v.Stock==0&&v.F.Money==cash+agreed&&v.S.People[customer].Wallet==wallet-agreed,"Alte Standzusage 23,72 €");  // ↳ Verlangt die unveränderte Auszahlung und Gegenbuchung.
    }  // ↳ Ende der Probe zur alten Standzusage.
    static void OverlappingSupply(){  // ↳ Verbindet zwei regionale Versorgungslücken mit echtem Absatz bis zur Untergrenze.
        var v=Valley.Create(263);  // ↳ Beginnt mit leerem Markt und ohne eigene Verkäufe.
        Check(v.SetDryRule(3).Ok&&v.SetWetRule(3).Ok,"Starke Wetterfolgen");  // ↳ Lässt die bestehenden Wetterketten die Lücken aufbauen.
        for(int day=1;day<=22;day++){  // ↳ Fünf Regentage, dreizehn trockene Tage und vier weitere Regentage.
            v.F.Forecast=day<=5||day>=19?"rain":"sun";  // ↳ Steuert ausschließlich das Wetter des Folgetags.
            Check(v.Finish().Ok,"Wetterfolge vor der Überversorgung");  // ↳ Berechnet jede regionale Folge über den regulären Tageswechsel.
        }  // ↳ Ende der Wetterfolge.
        const string k="lettuce";const int stock=18,load=3;  // ↳ Plant sechs Fahrten mit je drei Stück Kopfsalat.
        Check(v.F.Day==23&&v.F.Season==1&&v.S.Dry?.Gap==33&&v.S.Wet?.Gap==15&&v.RegionalShortage==45&&v.Scarcity(k)==67,"Überlagerte Lücken und beide Obergrenzen");  // ↳ Die beiden Lücken ergeben roh 48 Punkte, für Salat gewichtet 49 plus 22.
        v.F.Bag[k][1]=stock;  // ↳ Stellt die Ware mit normaler Güte für die Preisprobe bereit.
        for(int i=0;i<stock;i++)v.S.Lots.Add(new(v.F.Next++,k,1,1,v.F.Day,v.F.Day+Valley.ShelfLife(k)-1));  // ↳ Gibt jedem Stück eine eigene nachverfolgbare Charge.
        decimal cash=v.F.Money,revenue=v.F.Stats["revenue"],total=0;  // ↳ Merkt den Kassenstand und die bisherigen Umsätze.
        var wallets=v.Buyers.ToDictionary(b=>b.Id,b=>b.Wallet);  // ↳ Führt jedes Gegenkonto unabhängig vom Umsatz des Hofes.
        decimal basis=14m*Decimals.From(v.F.Market[k].Interest);  // ↳ Im Sommer gilt für Kopfsalat mit normaler Güte der Grundpreis ohne Saisonaufschlag.
        decimal Unit(int supplied,int premium)=>Math.Round(basis*(100+premium)*Math.Max(550,1000-32*supplied)/100000m,2,MidpointRounding.AwayFromZero);  // ↳ Rechnet je Stück ohne Preisfunktionen des Spiels und ohne eigene Zwischenrundung.
        decimal Due(int supplied,int premium)=>Enumerable.Range(supplied,load).Sum(n=>Unit(n,premium));  // ↳ Addiert die einzelnen Centbeträge in Lieferreihenfolge.
        void Balance(int sold,int held){  // ↳ Prüft die Bestände bei Reservierung, nach der Übergabe und nach erneutem Laden.
            Check(v.F.Money==cash+total&&v.F.Log.Gain==total&&v.F.Stats["revenue"]==revenue+total,"Kassenbilanz bei "+sold);  // ↳ Vergleicht Kasse, Tagesbuch und Statistik.
            Check(v.Stock==stock-sold&&v.S.Lots.Count==stock-sold&&v.F.Market[k].Supply==sold&&v.F.Log.Sales.GetValueOrDefault(k)==sold,"Mengenbilanz bei "+sold);  // ↳ Ein Stück darf nur einmal in das Angebot gelangen.
            Check(v.AvailableStock(k,1)==stock-sold-held&&(v.Player.Dispatch?.Distinct().Count()??0)==held&&v.Selling==(held>0),"Reservierte Menge bei "+sold);  // ↳ Verlangt unterschiedliche reservierte Chargen.
            Check(v.Buyers.All(b=>b.Wallet==wallets[b.Id])&&v.Buyers.Sum(b=>v.BudgetOf(b.Id)[^1].Farm)==total,"Haushaltsbilanz bei "+sold);  // ↳ Verlangt die richtige Geldbörse und die Summe aller Hofausgaben.
        }  // ↳ Ende des Bilanzvergleichs.
        for(int sold=0;sold<stock;sold+=load){  // ↳ Überschreitet die Untergrenze des Mengenfaktors mit tatsächlichen Lieferungen.
            Balance(sold,0);  // ↳ Vor dem Verkauf ist der gesamte Rest frei.
            byte[] before=ValleyStore.Encode(v);  // ↳ Erfasst auch die bereits abgeschlossenen Lieferungen.
            Trade offer=v.Offer(v.Market.Id,k,1,load)!;  // ↳ Fragt drei weitere Stücke am Dorfmarkt an.
            decimal due=Due(sold,67);  // ↳ Verwendet die unabhängig bekannte Höchstwirkung der beiden Versorgungslücken.
            Check(offer.Units==load&&offer.Price==due&&before.SequenceEqual(ValleyStore.Encode(v)),"Vorschau bei "+sold);  // ↳ Die Vorschau darf kein Stück belegen oder bezahlen.
            if(sold==15){  // ↳ Prüft ein überholtes Angebot bei bereits erreichtem Mengenabschlag von 45 Prozent.
                Check(v.SetWetRule(0).Ok,"Dauerregen vor Zusage ausschalten");  // ↳ Lässt nur die Trockenlücke von 33 Punkten mit 49 Prozent Wirkung bestehen.
                var changed=v.Offer(v.Market.Id,k,1,load)!;  // ↳ Berechnet den gültigen Verkauf bei demselben Bestand neu.
                Check(changed==offer with{Price=Due(sold,49)}&&changed.Price<due,"Nur der Preis hat sich geändert");  // ↳ Schließt veränderte Wege, Haushalte und Mengen als Ablehnungsgrund aus.
                before=ValleyStore.Encode(v);  // ↳ Hält den geänderten Regelstand vor dem ersten Versandversuch fest.
                Check(!v.Ship(offer).Ok&&before.SequenceEqual(ValleyStore.Encode(v)),"Überholtes Angebot vor dem Laden");  // ↳ Prüft den abgelehnten Versand im laufenden Spiel.
                Balance(sold,0);  // ↳ Alle drei übrigen Stücke sind weiterhin frei.
                v=CheckedReload(v,Check);before=ValleyStore.Encode(v);  // ↳ Prüft die Ablehnung auch nach dem Laden.
                Check(!v.Ship(offer).Ok&&before.SequenceEqual(ValleyStore.Encode(v)),"Überholtes Angebot nach dem Laden");  // ↳ Verhindert die Buchung des alten Betrags.
                Balance(sold,0);  // ↳ Auch die Reservierungen bleiben unverändert.
                Check(v.SetWetRule(3).Ok,"Dauerregen wieder berücksichtigen");  // ↳ Stellt die ursprüngliche Versorgung für die letzte Lieferung wieder her.
                offer=v.Offer(v.Market.Id,k,1,load)!;  // ↳ Holt eine frische Vorschau.
            }  // ↳ Ende der Gegenprobe mit veraltetem Preis.
            Check(offer.Price==due&&v.Ship(offer).Ok,"Marktlieferung bei "+sold);  // ↳ Versendet zum bestätigten Preis.
            Balance(sold,load);  // ↳ Prüft auch die frische Reservierung vor dem Laden.
            v=CheckedReload(v,Check);Balance(sold,load);  // ↳ Nach dem Laden sind genau drei Chargen gebunden und noch keine bezahlt.
            before=ValleyStore.Encode(v);  // ↳ Hält den gültigen laufenden Auftrag fest.
            Check(!v.Ship(offer).Ok&&!v.SetWetRule(0).Ok&&!v.SetDryRule(0).Ok&&before.SequenceEqual(ValleyStore.Encode(v)),"Doppelversand und Regelwechsel gesperrt");  // ↳ Schützt das Geschäft bis zur Übergabe.
            for(int n=0;n<1000&&v.Busy;n++)v.Advance(1/Valley.ClockRate);  // ↳ Lässt den Transport in Spielminuten auslaufen.
            total+=due;wallets[offer.Buyer]-=due;  // ↳ Bucht in der Gegenrechnung nur den angebotenen Betrag beim ausgewählten Haushalt.
            Balance(sold+load,0);v=CheckedReload(v,Check);Balance(sold+load,0);  // ↳ Verlangt dieselbe einmalige Abrechnung vor und nach dem Laden.
        }  // ↳ Ende der sechs Lieferungen.
        Console.WriteLine($"OK ÜBERANGEBOT · 33 und 15 Punkte Lücke, Salat +67 %, 18 Stück in sechs Fahrten, {Euro.Show(total)} · überholter Preis ({Euro.Show(Due(15,67))} statt {Euro.Show(Due(15,49))}) und Doppelversand abgewiesen, Kassen und Chargen vor und nach Laden geprüft");  // ↳ Meldet die unabhängig nachgerechnete Summe.
    }  // ↳ Ende der überlagerten Angebotsprobe.
    static void StandRounding(){  // ↳ Prüft die sichtbaren Preisanteile unabhängig von der Annahme eines Gebots.
        var v=Valley.Create(263);v.F.Money=200;  // ↳ Beginnt auf einem Hof mit Geld für den Stand.
        Check(v.Build("stand",new Cell(0,5)).Ok,"Hofstand für die Centprobe");  // ↳ Baut einen erreichbaren Verkaufsstand.
        int stand=v.S.Sites.Single(b=>b.Kind=="stand").Id;  // ↳ Wählt den gebauten Stand.
        Stock(v,"apple",3);  // ↳ Legt drei Äpfel der mittleren Güte bereit.
        var buyer=v.Buyers.First();buyer.Wallet=3.23m;  // ↳ Drei gleiche Stückpreise dürfen den Etat von 3,23 € nicht übersteigen.
        foreach(int supply in new[]{0,15}){  // ↳ Vergleicht eine echte Mengenstaffel mit der bereits erreichten Untergrenze.
            v.F.Market["apple"].Supply=supply;  // ↳ Verändert nur die vor dem Verkauf angebotene Menge.
            var rows=v.StandBidParts(stand,"apple",1,3,buyer.Id);  // ↳ Fragt das durchschnittliche Gebot je Stück ab.
            Check(rows.Count(p=>p.Label.StartsWith("Mengenabschlag"))==(supply==0?1:0),"Mengenabschlag nur einmal und nur bei Wirkung");  // ↳ Die Untergrenze darf keinen weiteren Abschlag vortäuschen.
            Check(rows[^2].Label=="Etat des Haushalts"&&rows.Take(rows.Count-1).Sum(p=>p.Amount)==1.08m&&  // ↳ Der rechnerische Durchschnitt ergibt kaufmännisch gerundet 1,08 €.
                rows[^1] is {Label:"Abrundung je Stück",Amount:-.01m}&&rows.Sum(p=>p.Amount)*3==3.21m,"Etat und Abrundung getrennt");  // ↳ Erst die Abrundung ergibt das bezahlbare Gebot von 1,07 €.
        }  // ↳ Ende der beiden Angebotslagen.
        Console.WriteLine("OK GEBOTSRUNDUNG · 3,23 € Etat, 1,08 € im Schnitt, ein Cent Abrundung, 3 × 1,07 € · kein weiterer Mengenabschlag an der Untergrenze");  // ↳ Nennt die unabhängig geprüften Centbeträge.
    }  // ↳ Ende der Rundungsprobe.
    static void StandDispatch(byte[] harvest,int stall){  // ↳ Den echten Erntestand aus der Kostenprobe auf unabhängigen Kopien weiterführen.
        const string k="radish";  // ↳ Nur die Herkunft ändert sich, Artikel und Güte bleiben gleich.
        var source=ValleyStore.Decode(harvest);Stock(source,k,1);  // ↳ Zusätzlich eine passende Testcharge ohne anteilige Anbaukosten einlagern.
        int other=source.S.Lots[^1].Id;  // ↳ Deren Herkunft ist eine andere als die der drei selbst erzeugten Stücke.
        Check(source.CostOf(source.FindLot(other)!)==0&&source.StandCosts(k,1,1)?.Cost==4m,"Zwei unterschiedliche Kosten bei gleicher Ware");  // ↳ Die Verwechslung wäre in der Kostenrechnung sichtbar.
        var saved=ValleyStore.Encode(source);  // ↳ Alle Wege mit demselben Bestand und Guthaben beginnen.
        foreach(string phase in new[]{"Abholung","Unterwegs","Abbruch","Unverändert"}){  // ↳ Vor dem Beladen und nach der Wiederaufnahme prüfen.
            var v=ValleyStore.Decode(saved);var offer=v.PersonalOffer(stall,k,1,1,false,1m,3)!;  // ↳ Ein gültiges Einzelangebot für ein einziges Stück.
            decimal money=v.F.Money,wallet=v.S.People[3].Wallet;int pantry=v.Pantry(3);  // ↳ Beide Seiten und den tatsächlichen Vorrat festhalten.
            Check(v.Ship(offer).Ok,"Einzelangebot zum Hofstand");  // ↳ Der Verkauf bindet die vom Kostenvoranschlag ausgewählte Charge.
            int first=v.Player.Dispatch!.Single();  // ↳ Die gebundene Herkunft direkt nach Versand merken.
            Check(first!=other&&v.CostOf(v.FindLot(first)!)==4m,"Ursprüngliche Kosten der ausgewählten Ernte");  // ↳ Den Ausgangszustand vor der Gegenprobe absichern.
            if(phase!="Abholung"){  // ↳ Nach dem Verladen muss die ursprüngliche Ware bei Ablehnung zum Haus zurück.
                for(int i=0;i<4000&&v.Player.Action!="carry";i++)v.Advance(.05);  // ↳ Auf den Heimlagerabgang und den ersten Weg zum Stand warten.
                Check(v.Player.Action=="carry","Hofstand mit Ladung unterwegs");v=CheckedReload(v,Check);  // ↳ Bytegleiche Wiederaufnahme auf dem Verkaufsweg.
            }  // ↳ Ende der Vorbereitung unterwegs.
            bool valid=phase=="Unverändert",rejected=false,held=true;  // ↳ Eine identische Kopie der Liste muss gültig bleiben.
            if(valid)v.Player.Dispatch=[first];  // ↳ Der Inhalt zählt, nicht das Listenobjekt.
            else{  // ↳ Hier passen Menge, Haushalt, Preis, Ware und Güte trotz falscher Herkunft.
                v.Player.Dispatch![0]=other;  // ↳ Eine freie, tatsächlich vorhandene Ersatzcharge unterschieben.
                held=v.FreeForSale(v.FindLot(first)!)==0&&v.FreeForSale(v.FindLot(other)!)==1;  // ↳ Die ursprünglich versprochene Ware bleibt dem freien Bestand entzogen.
                try{ValleyStore.Encode(v);}catch(InvalidDataException){rejected=true;}  // ↳ Die bestehende Sitzung darf keine geänderte Zusage speichern.
                if(phase=="Abbruch"){  // ↳ Eine ausdrückliche Absage gibt die Last nicht vor Ankunft frei.
                    v.Cancel();Check(v.Player.Dispatch!.Single()==first&&v.Player.Jobs[0].Tool=="return","Ursprüngliche Ladung auf dem Rückweg");  // ↳ Nur die zugesagte Ernte zurücktragen.
                    v=CheckedReload(v,Check);  // ↳ Auch auf der Rückfahrt darf die Ware nicht gewechselt werden.
                    v.Player.Dispatch![0]=other;bool refused=false;  // ↳ Erst nach dem Laden der Rückfahrt eine gleichartige billigere Charge einsetzen.
                    try{ValleyStore.Encode(v);}catch(InvalidDataException){refused=true;}  // ↳ Der Heimweg darf keine andere Herkunft speichern.
                    Check(refused&&v.FreeForSale(v.FindLot(first)!)==0&&v.FreeForSale(v.FindLot(other)!)==1,$"Rückweg · Speichern abgelehnt {refused} · ursprüngliche Charge frei {v.FreeForSale(v.FindLot(first)!)}");  // ↳ Eine Rückgabe sperrt genau die abgeholte Ware.
                }  // ↳ Ende der bewussten Absage.
            }  // ↳ Ende der Gegenprobe vor Abrechnung.
            for(int i=0;i<4000&&v.Busy;i++)v.Advance(.05);  // ↳ Die Übergabe oder die Rückfahrt vollständig durchlaufen.
            decimal paid=valid?1m:0m;int units=valid?1:0;  // ↳ Nur eine unveränderte Lieferung wird bezahlt.
            var sales=v.StandCosts(k,1,1)!.Sales;  // ↳ Die bisherige Kostenprobe hat nur am Dorfmarkt verkauft.
            Check((valid||rejected)&&held&&!v.Busy&&v.Player.Dispatch==null&&v.Stock==4-units&&v.AvailableStock(k,1)==4-units&&  // ↳ Kein doppeltes Angebot und keine Reservierung nach der Heimkehr.
                v.F.Money==money+paid&&v.S.People[3].Wallet==wallet-paid&&v.Pantry(3)==pantry+units&&  // ↳ Verkäufer, Haushalt und Vorrat müssen dieselbe Menge zeigen.
                v.FindLot(other)!=null&&(v.FindLot(first)==null)==valid&&sales.Count==units&&(!valid||sales.Single().Cost==4m),  // ↳ Keine Verschiebung von Stückkosten auf die Ersatzcharge.
                $"Chargenwechsel · {phase} · Speichern abgelehnt {rejected} · Original gebunden {held} · Erlös {v.F.Money-money} · Kosten {sales.Sum(x=>x.Cost)}");  // ↳ Die fehlerhafte Abrechnung vor der Korrektur sichtbar machen.
            CheckedReload(v,Check);  // ↳ Beide Abschlüsse bleiben ladbar.
        }  // ↳ Ende der vier Wege.
        Console.WriteLine("OK STANDCHARGE · vor Beladung und nach Laden, Abbruch und Heimweg, Kosten und Gegenbuchung");  // ↳ Den kontrollierten Chargenwechsel gesondert ausweisen.
        var late=Valley.Create(263);Stock(late,k,1);  // ↳ Ein Radieschen erreicht auf normalem Weg den letzten Verkaufstag.
        var old=late.S.Lots.Single();  // ↳ Die kürzeste Frist bestimmt die erste Position.
        for(int i=late.F.Day;i<old.Until;i++)Check(late.Finish().Ok,"Tag vor der Rückfahrt");  // ↳ Echte Tagesabschlüsse ohne Datumsmanipulation.
        Stock(late,k,2);int fresh=late.S.Lots[^2].Id,spare=late.S.Lots[^1].Id,loss=late.S.Spoiled;  // ↳ Ein frisches Stück bleibt zu Hause.
        Check(late.Ship(late.Offer(late.Market.Id,k,1,2)!).Ok,"Gemischte Ladung zum Markt");  // ↳ Die zwei ältesten Stücke auf den Weg schicken.
        for(int i=0;i<4000&&late.Player.Action!="carry";i++)late.Advance(.05);  // ↳ Die Abholung muss vollständig abgeschlossen sein.
        Check(late.Player.Action=="carry"&&late.Player.Dispatch!.SequenceEqual(new[]{old.Id,fresh}),"Alte und frische Charge unterwegs");  // ↳ Zwei verschiedene Restfristen im selben Auftrag.
        late.Cancel();late=CheckedReload(late,Check);  // ↳ Der Heimweg erhält beide ursprünglichen Reservierungen.
        late.Player.Dispatch![0]=spare;late.F.Minutes=1439.95;late.Advance(.1);  // ↳ Vor Mitternacht das ablaufende Stück gegen das freie tauschen.
        late=CheckedReload(late,Check);  // ↳ Die verkleinerte Ladung muss sofort wieder speicherbar sein.
        Check(late.F.Day==old.Until+1&&late.S.Spoiled==loss+1&&late.FindLot(old.Id)==null&&late.Stock==2&&  // ↳ Nur die überalterte Ware genau einmal ausbuchen.
            late.Player.Jobs.Single() is {Tool:"return",Units:1}&&late.Player.Dispatch is [var id]&&id==fresh&&  // ↳ Die frische ursprüngliche Charge bleibt unterwegs.
            late.FreeForSale(late.FindLot(fresh)!)==0&&late.FreeForSale(late.FindLot(spare)!)==1,"Restladung nach Verderb");  // ↳ Keinen Ersatz aus dem Lager reservieren.
        for(int i=0;i<4000&&late.Busy;i++)late.Advance(.05);  // ↳ Erst die tatsächliche Rückgabe macht das zweite Stück frei.
        Check(!late.Busy&&late.AvailableStock(k,1)==2&&late.SaleNotes(k).Count==0,"Heimkehr ohne Verkauf");  // ↳ Die Absage darf keinen Umsatz hinterlassen.
        CheckedReload(late,Check);  // ↳ Nach der Heimkehr ist keine Bindung mehr aktiv.
        Console.WriteLine("OK RÜCKCHARGE · Tausch nach Laden gesperrt, ein Stück verdorben, eines zurück, zwei frei, kein Verkauf");  // ↳ Die Herkunft auf dem Heimweg separat nachweisen.
    }  // ↳ Ende der Prüfung am Hofstand.
    static void ParallelDispatch(Valley harvest){  // ↳ Die sechs selbst geernteten Radieschen auf zwei getrennten Kopien nutzen.
        const string k="radish";  // ↳ Gleiche Ware und Güte machen die Herkunft zum entscheidenden Unterschied.
        foreach(bool miraBack in new[]{false,true}){  // ↳ Beide Rollenfolgen über den tatsächlichen Tageswechsel führen.
            var v=CheckedReload(harvest,Check);  // ↳ Der Ausgangshof bleibt für den regulären Kostenvergleich erhalten.
            decimal before=v.F.Money;int day=v.F.Day;  // ↳ Die Schicht ist die einzige Ausgabe des Versuchs.
            Check(v.Stock==6&&v.Hire().Ok&&v.F.Money==before-Valley.ShiftCost,"Mira für beide Wege einmal buchen");  // ↳ Nur eine echte Schicht erlaubt Miras Versand.
            Agent Back(Valley farm)=>miraBack?farm.Helper:farm.Player;  // ↳ Die erste Person wird nach der Abholung zurückgerufen.
            Agent Out(Valley farm)=>miraBack?farm.Player:farm.Helper;  // ↳ Die andere Person übernimmt den verbliebenen Auftrag.
            double Carry(Valley farm){  // ↳ Die Anlaufzeit hängt vom tatsächlichen Weg zwischen Start und Lager ab.
                Check(farm.Ship(farm.Offer(farm.Market.Id,k,1,1,miraBack)!).Ok,"Erste Abholung beauftragen");  // ↳ Zuerst genau eine Charge versenden.
                int ticks=0;while(ticks<4000&&Back(farm).Action!="carry"){farm.Advance(.05);ticks++;}  // ↳ Erst auf dem geladenen Weg umkehren.
                Check(Back(farm).Action=="carry","Erste Ladung unterwegs");return ticks*.05;  // ↳ Kein künstlicher Auftrag oder Sprung des Trägers.
            }  // ↳ Ende der Zeitmessung.
            double lead=Carry(CheckedReload(v,Check));  // ↳ Die Vorlaufzeit auf einer separaten Kopie ermitteln.
            v.Advance((1439.85-v.F.Minutes)/Valley.ClockRate-lead);Carry(v);  // ↳ Die Uhr ausschließlich mit regulären Spielschritten vorlaufen lassen.
            int first=Back(v).Dispatch!.Single();  // ↳ Ursprüngliche Charge vor der Absage merken.
            Check(v.Offer(v.Market.Id,k,1,1,!miraBack)==null,"Keine zweite gleichzeitige Zusage");  // ↳ Erst die Absage räumt den Verkaufsplatz.
            v.Cancel(miraBack);  // ↳ Die Ware selbst ist auf dem Heimweg weiterhin gebunden.
            var sale=v.Offer(v.Market.Id,k,1,1,!miraBack)??throw new InvalidOperationException("Anderer Verkauf während Rückweg gesperrt");  // ↳ Die zweite Person darf freie Stücke übernehmen.
            Check(v.Ship(sale).Ok,"Zweite Abholung neben dem Heimweg");  // ↳ Der reale Versand bestimmt die neue Herkunft.
            int second=Out(v).Dispatch!.Single();  // ↳ Andere Person, andere Charge.
            void Verify(Valley farm){  // ↳ Vor und nach dem Tageswechsel dieselben beiden Ladescheine erwarten.
                Check(first!=second&&Back(farm).Jobs.Single().Tool=="return"&&Back(farm).Dispatch!.Single()==first&&  // ↳ Die erste Ladung bleibt auf dem Rückweg.
                    Out(farm).Jobs.Single(j=>j.Tool=="sell").Buyer==sale.Buyer&&Out(farm).Dispatch!.Single()==second&&  // ↳ Nur der zweite Versand hat einen Käufer.
                    farm.FreeForSale(farm.FindLot(first)!)==0&&farm.FreeForSale(farm.FindLot(second)!)==0&&  // ↳ Keine der beiden Chargen kann erneut vergeben werden.
                    farm.AvailableStock(k,1)==4&&farm.Ledger.Sales==0,"Zwei gesperrte Chargen ohne Übergabe");  // ↳ Der Rest bleibt für weitere Arbeit frei.
            }  // ↳ Ende der gemeinsamen Reservierungsprüfung.
            v=CheckedReload(v,Check);Verify(v);Check(v.F.Day==day,"Beide Wege vor Mitternacht");  // ↳ Laufende Schicht und Heimweg beim ersten Laden.
            v.Advance(.2);v=CheckedReload(v,Check);Verify(v);  // ↳ Nach dem Schichtende darf keine Reservierung verloren gehen.
            Check(v.F.Day==day+1&&!v.Shift&&Out(v).Jobs.Single(j=>j.Tool=="sell").Agreed==sale.Price,"Zweite Preiszusage über Nacht");  // ↳ Der alte Marktpreis bleibt verbindlich.
            decimal cash=v.F.Money,wallet=v.S.People[sale.Buyer].Wallet;  // ↳ Das tägliche Haushaltseinkommen ist bereits gutgeschrieben.
            for(int i=0;i<4000&&v.Busy;i++)v.Advance(.05);  // ↳ Beide Personen beenden ihre eigenen Wege.
            v=CheckedReload(v,Check);var receipt=v.Ledger.Receipts.First();  // ↳ Den abgeschlossenen Versand mit der tatsächlichen Herkunft abgleichen.
            Check(!v.Busy&&v.Player.Dispatch==null&&v.Helper.Dispatch==null&&v.AvailableStock(k,1)==5&&  // ↳ Fünf der sechs Radieschen müssen frei sein.
                v.FreeForSale(v.FindLot(first)!)==1&&v.FindLot(second)==null&&receipt.Goods.Single().Lot==second&&  // ↳ Nur die zweite Charge verlässt den Hof.
                receipt.Staff==Out(v).Id&&receipt.Buyer==sale.Buyer&&v.Ledger.Sales==1&&v.Ledger.Turnover==sale.Price&&  // ↳ Abholung vom richtigen Verkäufer genau einmal belegen.
                v.F.Money==cash+sale.Price&&v.S.People[sale.Buyer].Wallet==wallet-sale.Price,"Eine Übergabe neben der Rückladung");  // ↳ Das Geld muss aus genau diesem Haushalt kommen.
        }  // ↳ Ende beider Rollenfolgen.
        Console.WriteLine("OK ZWEITFRACHT · Mira und Spieler in beiden Rollen, Rückweg und neuer Verkauf vor und nach Mitternacht geladen, eine Zahlung je Fall");  // ↳ Beide Fälle teilen einen eindeutigen Nachweis.
    }  // ↳ Ende der gleichzeitigen Wege.
    static void StandCosts(){  // ↳ Finanziert den Hofstand ab dem normalen Spielstart aus tatsächlich verkauften Radieschen.
        var v=Valley.Create(263);const string k="radish";  // ↳ Startet ohne Vorgabe von Guthaben, Kosten oder Ernte.
        void Do(Result r){Check(r.Ok,r.Message);Wait();}  // ↳ Führt ausschließlich die üblichen Hofbefehle aus.
        void Wait(){  // ↳ Wartet auch nach einem Ladevorgang auf die noch laufende Arbeit.
            for(int i=0;i<40000&&v.Busy;i++)v.Advance(.05);  // ↳ Wartet auch die Abholung am Markt ab.
            Check(!v.Busy,"Auftrag am Hofstand offen");  // ↳ Verhindert eine zweite Arbeit während einer Übergabe.
        }  // ↳ Ende der Befehlsausführung.
        void Garden(int count,int buy){  // ↳ Ergänzt die freie Saat durch bezahlte Portionen aus dem Fachmarkt.
            Do(v.Checkout(v.QuoteBasket([new(k,buy)])));Do(v.CollectGoods());  // ↳ Jede gekaufte Portion kostet vier Euro.
            var beds=v.F.Tiles.Take(count).ToArray();  // ↳ Die zweite Ernte nutzt nur die ersten drei Beete.
            void Tend(bool sow){  // ↳ Pflegt die Pflanzen nach ihrem wirklichen Zustand.
                foreach(var bed in beds.Where(b=>!b.Ready)){  // ↳ Reife Ware braucht keine weitere Pflege.
                    var at=v.By(bed.Id)!.At;  // ↳ Übernimmt den Standort des Beets.
                    if(bed.Weed)Do(v.Order("weed",at));  // ↳ Räumt vorhandenes Unkraut.
                    if(sow)Do(v.Order("sow",at,k));  // ↳ Nutzt den vorhandenen Saatvorrat.
                    if(!v.Game.Wet(bed))Do(v.Order("water",at));  // ↳ Keine künstlich eingestellte Feuchtigkeit.
                }  // ↳ Ende der Beetrunde.
            }  // ↳ Ende der Pflege.
            Tend(true);  // ↳ Erst nach der Abholung aussäen.
            for(int i=0;i<7&&!beds.All(b=>b.Ready);i++){Do(v.Finish());Tend(false);}  // ↳ Übernachtet bis zur Ernte.
            foreach(var bed in beds)Do(v.Order("harvest",v.By(bed.Id)!.At));  // ↳ Übergibt die Ernte ans tatsächliche Chargenlager.
        }  // ↳ Ende des Anbauabschnitts.
        Do(v.Area("hoe",new(-8,0),new(2,0)));Garden(6,2);  // ↳ Vier Startportionen und zwei gekaufte reichen für sechs Beete.
        ParallelDispatch(v);  // ↳ Die erste Ernte vor dem vollständigen Verkauf für beide Rollenfolgen kopieren.
        Do(v.Ship(v.Offer(v.Market.Id,k,1,6)!));  // ↳ Der Dorfmarkt zahlt den ersten Erlös.
        Check(v.F.Money==89.64m&&v.Stock==0,"Erste eigene Ernte am Markt");  // ↳ 32 Euro abzüglich acht Euro Saat plus 65,64 Euro Erlös.
        Do(v.Build("stand",new(0,5)));Garden(3,3);  // ↳ Bezahlt Stand und drei weitere Portionen aus der Kasse.
        int site=v.S.Sites.Single(b=>b.Kind=="stand").Id;  // ↳ Der tatsächliche Stand begrenzt die Angebote.
        v=CheckedReload(v,Check);var snapshot=ValleyStore.Encode(v);  // ↳ Beide Testverkäufe beginnen an genau derselben Stelle.
        Check(v.F.Day==5&&v.F.Money==9.64m&&v.Stock==3&&v.StandCosts(k,1,1) is {Cost:4m,Sales.Count:0}&&v.StandCosts(k,1,3)?.Cost==12m,"Kosten ohne den fremden Marktweg");  // ↳ Kein Vermischen alter Marktumsätze mit der zweiten Ernte.
        Check(v.StandCosts(k,1,4)==null&&v.StandCosts(k,0,1)==null&&v.StandCosts(k,1,0)==null&&v.StandCosts(k,1,1)!.LossAt(4)==0,"Keine falsche Verlustwarnung");  // ↳ Falsche Mengen, Güte und die exakte Kostengrenze unterscheiden.
        StandDispatch(snapshot,site);  // ↳ Die Zusage an das richtige Erntestück binden.
        var no=v.CompareStand(site,k,1,1,false,15.35m);  // ↳ Ein Cent über dem besten Haushaltsgebot.
        Check(no.Deals.Count==0&&no.Bids.Single(b=>b.Person==3).Reason=="Preis zu hoch"&&snapshot.SequenceEqual(ValleyStore.Encode(v)),"Preisprüfung zählt nicht als Absage");  // ↳ Keine Buchung oder Erinnerung für eine bloße Vorschau.
        foreach(decimal unit in new[]{15.34m,.01m}){  // ↳ Kundenlimit und Verlustverkauf als Alternativen desselben Hofs.
            v=ValleyStore.Decode(snapshot);var view=v.StandCosts(k,1,1)!;  // ↳ Neu laden, bevor eine Zusage erteilt wird.
            Check(view.LossAt(unit)==(unit==.01m?3.99m:0m),"Herstellkostenwarnung");  // ↳ Auch der bewusst niedrige Preis bleibt erlaubt.
            var offer=v.PersonalOffer(site,k,1,1,false,unit,3)!;  // ↳ Die Auswahl betrifft Jonas und ein Stück derselben Güte.
            Check(v.Ship(offer).Ok&&!v.Ship(offer).Ok&&v.StandCosts(k,1,3)==null&&v.F.Money==9.64m,"Reservierung ohne Doppelversand");  // ↳ Nur zwei Stück bleiben frei.
            v=CheckedReload(v,Check);Wait();v=CheckedReload(v,Check);  // ↳ Die echte Übergabe liegt zwischen zwei Speicherprüfungen.
            var sold=v.StandCosts(k,1,1)!.Sales.Single();  // ↳ Nur die abgerechnete Übergabe am Hofstand erscheint.
            Check(sold is {Units:1,Cost:4m,Buyer:3}&&sold.Value==unit&&v.Stock==2&&v.F.Money==9.64m+unit&&v.S.People[3].Wallet==200m-unit&&v.Pantry(3)==1,"Stückkosten und beide Konten");  // ↳ Der Erlös schließt einen etwaigen Standaufschlag ein.
            Do(v.Finish());Check(v.F.Market[k].History[^1]==11.08m,"Schlusskurs und individueller Erlös getrennt");  // ↳ Der gleiche Warenabgang hat bei beiden Preisen denselben Markteinfluss.
        }  // ↳ Ende der alternativen Verkäufe.
        v=ValleyStore.Decode(snapshot);var intent=new Intention(NeighbourBid.Key,3,site,k,1,1,15.34m);  // ↳ Eine ausdrückliche Gesprächsabsage ist kein Verkauf.
        var ticket=v.Brain.Prepare(intent)!;  // ↳ Wählt ein zulässiges Gebot am vorhandenen Stand.
        Check(v.Brain.Decline(ticket).Ok&&!v.Brain.Decline(ticket).Ok,"Absage genau einmal");  // ↳ Ein bereits verbrauchtes Gespräch kann nicht erneut zählen.
        v=CheckedReload(v,Check);  // ↳ Auswertung nur aus den gespeicherten Gesprächsbelegen.
        Check(v.StandCosts(k,1,1) is {Declined.Count:1,Sales.Count:0}&&v.Stock==3&&v.F.Money==9.64m,"Gemerkte Absage ohne Verkauf");  // ↳ Ein abgelehntes Angebot ändert keine Kasse.
        Check(v.ConfigureMind("memory",new(Assistance.Off)).Ok&&v.StandCosts(k,1,1)!.Declined==null,"Kein Zugriff auf abgeschaltete Erinnerung");  // ↳ Ohne Leserecht keinen vermeintlichen Rückblick zeigen.
        Console.WriteLine("OK STANDKOSTEN · 32,00 € Start, Tag 5, 4,00 € Kosten, 15,34 € oder 0,01 € Erlös, 3,99 € Verlust, 11,08 € Schlusskurs, eine gemerkte Absage");  // ↳ Belegt die tatsächlichen Alternativen mit demselben Bestand.
    }  // ↳ Ende der Probe zur Kostenwarnung.
    static void BasketPrices(){  // ↳ Vergleicht Einzelportion, Großpackung und Tagesangebot unabhängig von der Anzeige.
        var v=Valley.Create(263);v.F.Money=500;  // ↳ Auch zwei Sechserpackungen passen ins Budget.
        var mixed=v.QuoteBasket([new("carrot",5),new("bulk.carrot",2),new("lamp",1)]);  // ↳ Die gleiche Saat kommt in zwei getrennten Preisstaffeln vor.
        var before=ValleyStore.Encode(v);var parts=v.BasketParts(mixed);  // ↳ Hält den Zustand vor der reinen Vorschau fest.
        Check(parts.Count==3&&parts[0].Select(p=>p.Amount).SequenceEqual([35m,-1.75m])&&  // ↳ Fünf einzelne Saatportionen kosten zusammen 33,25 Euro.
            parts[1].Select(p=>p.Amount).SequenceEqual([84m,-4.20m])&&parts[2].Single().Amount==11.20m&&  // ↳ Zweimal sechs Portionen lösen keinen weiteren Zehnerrabatt aus.
            parts.Select(r=>r.Sum(p=>p.Amount)).SequenceEqual(mixed.Lines.Select(l=>l.Price))&&mixed.Cost==124.25m,"Getrennte Preisstaffeln im Warenkorb");  // ↳ Die Leuchte hat keinen Mengenabschlag.
        var changed=mixed with{Lines=[..mixed.Lines]};  // ↳ Verschiebt einen Cent zwischen zwei Positionen bei gleicher Gesamtsumme.
        changed.Lines[0]=changed.Lines[0] with{Price=33.24m};changed.Lines[1]=changed.Lines[1] with{Price=79.81m};  // ↳ Der Kontrollfall erkennt eine bloße Summenprüfung.
        Check(v.BasketParts(null).Count==0&&v.BasketParts(v.QuoteBasket([])).Count==0&&v.BasketParts(mixed with{Lines=[]}).Count==0&&  // ↳ Ohne gültige Position gibt es keine Zeilen.
            v.BasketParts(mixed with{Lines=[new("fehlt",1,1)]}).Count==0&&v.BasketParts(mixed with{InHall=true}).Count==0&&  // ↳ Fremde Wege und Artikel bleiben ausgeschlossen.
            v.BasketParts(changed).Count==0&&!v.Checkout(changed).Ok&&before.SequenceEqual(ValleyStore.Encode(v)),"Warenkorb ohne Buchung und ohne falsche Preisanteile");  // ↳ Auch die Kasse verwirft den veränderten Beleg.
        for(int i=0;i<80&&v.Off("carrot")==0;i++)Check(v.Finish().Ok,"Angebotstag des Saatguthauses");  // ↳ Prüft einen echten Wechsel im Preiskalender.
        int off=v.Off("carrot");  // ↳ Übernimmt nur den ausgewiesenen Prozentsatz.
        Check(off>0&&v.BasketParts(mixed).Count==0&&!v.Checkout(mixed).Ok,"Veralteter Listenpreis am Angebotstag");  // ↳ Ein neuer Angebotstag erfordert eine neue Vorschau.
        var quote=v.QuoteBasket([new("carrot",5)]);  // ↳ Die zweite Preisstufe bezieht sich auf den bereits auf Cent gerundeten Listenpreis.
        decimal due=Math.Round(33.25m*(100-off)/100,2,MidpointRounding.AwayFromZero);  // ↳ Berechnet den Aktionspreis ohne die Fachmarktfunktionen.
        var rows=v.BasketParts(quote).Single();  // ↳ Nur die aktuelle Aktion darf als weiterer Abzug erscheinen.
        Check(rows.Select(p=>p.Amount).SequenceEqual([35m,-1.75m,due-33.25m])&&quote.Cost==due&&rows[^1].Label.Contains(off+" %"),"Tagesangebot nach der Staffel");  // ↳ Beide Abzüge ergeben gemeinsam den Zahlbetrag.
        decimal cash=v.F.Money;int stock=v.F.Seeds["carrot"];  // ↳ Die fünf Portionen kommen erst bei der Entladung zum Vorrat.
        Check(v.Checkout(quote).Ok&&v.BasketParts(quote).Count==0&&v.CollectGoods().Ok,"Bezahlten Warenkorb nicht nochmals anbieten");  // ↳ Die offene Lieferung blockiert einen zweiten Kauf.
        v=CheckedReload(v,Check);v.Advance(100);  // ↳ Holt die bezahlte Ware nach dem Laden ab.
        decimal rest=Math.Round(28m*(100-off)/100,2,MidpointRounding.AwayFromZero);  // ↳ Die vier behaltenen Portionen verlieren die Fünferstaffel, der Tagesrabatt bleibt.
        var back=v.QuoteReturn([new("carrot",1)]);  // ↳ Prüft die Gutschrift auf Grundlage der belegten Zahlung.
        Check(v.F.Money==cash-due&&v.F.Seeds["carrot"]==stock+5&&v.BasketParts(back).Count==0&&back.Cost==due-rest&&v.StartReturn(back).Ok,"Rückgabe ohne neuen Tagespreis");  // ↳ Die Gutschrift ist keine neue Verkaufsposition.
        v.Advance(100);v=CheckedReload(v,Check);  // ↳ Vergleicht nach tatsächlicher Abgabe beide Seiten des Restbelegs.
        Check(v.F.Money==cash-rest&&v.F.Seeds["carrot"]==stock+4&&v.S.Retail!.Shelves["carrot"].Income==rest&&v.S.Retail.Recent!.Single().Price==rest,"Restpreis auf beiden Konten");  // ↳ Nur die verbliebenen Portionen sind bezahlt.
        Console.WriteLine($"OK WARENKORBPREIS · 124,25 € gemischt, 35,00 € auf 33,25 €, Angebot {off} % auf {Euro.Show(due)}, nach Rückgabe {Euro.Show(rest)} für vier Portionen");  // ↳ Belegt Staffel, Aktionspreis und Teilgutschrift.
    }  // ↳ Ende der Preisprüfung im Fachmarkt.
    static void MarketPrices(){  // ↳ Prüft die ausgewählte Güte am Dorfmarkt vor und nach einer Teilsperre.
        var v=Valley.Create(263);Stock(v,"apple",3,2);  // ↳ Sechs Euro Grundpreis mit fünfunddreißig Prozent Gütezuschlag.
        var offer=v.Offer(v.Market.Id,"apple",2,3)!;  // ↳ Fordert zunächst den ganzen Vorrat an.
        var before=ValleyStore.Encode(v);  // ↳ Die Preisprüfung darf keine Ware binden.
        var rows=v.MarketParts(offer);  // ↳ Vergleicht alle Stücke mit unabhängig berechneten Centwerten.
        Check(offer.Price==23.52m&&rows.Select(r=>r.Sum(p=>p.Amount)).SequenceEqual([8.10m,7.84m,7.58m]),"Einzelpreise der drei Äpfel");  // ↳ 1000, 968 und 936 Tausendstel des Gütepreises.
        Check(rows.All(r=>r.Count(p=>p.Label.StartsWith("Güte "))==1)&&rows.SelectMany(r=>r).Count(p=>p.Label.StartsWith("Menge dieser Fahrt"))==2,"Güte und Menge je Stück");  // ↳ Kein doppelter Zuschlag und kein Mengenabschlag beim ersten Stück.
        Check(rows[1].Any(p=>p.Label=="Menge dieser Fahrt −3,2 %"&&p.Amount==-.19m),"Mengenabschlag vor der Güte auf dem zweiten Apfel");  // ↳ Von 6,00 € gehen vor der Güte 19 Cent ab, der Endpreis ist 7,84 €.
        var altered=offer with{Price=offer.Price+.01m};  // ↳ Ein Cent Abweichung reicht für eine neue Auswahl.
        Check(v.MarketParts(altered).Count==0&&!v.Ship(altered).Ok&&before.SequenceEqual(ValleyStore.Encode(v)),"Preisvorschau ohne Buchung");  // ↳ Verwirft das falsche Angebot ohne Zahlung oder Auftrag.
        v.F.Options.Market=false;  // ↳ Ändert den Preis bei gleicher Ware, Güte und Menge.
        var fixedOffer=v.Offer(v.Market.Id,"apple",2,3)!;  // ↳ Ohne Marktbewegungen gilt dreimal derselbe Preis.
        Check(v.MarketParts(offer).Count==0&&!v.Ship(offer).Ok&&fixedOffer.Price==24.30m&&v.MarketParts(fixedOffer).Select(r=>r.Sum(p=>p.Amount)).SequenceEqual([8.10m,8.10m,8.10m]),"Festpreis statt Mengenabschlag");  // ↳ Das vorige Angebot gilt nicht weiter.
        v.F.Options.Market=true;  // ↳ Aktiviert wieder die gestaffelten Einzelpreise.
        Check(v.CommitReview(v.PlanReview(v.S.Lots.First().Id,1)).Ok&&v.MarketParts(offer).Count==0&&!v.Ship(offer).Ok,"Teilsperre entwertet den alten Vorschlag");  // ↳ Ein Stück der gewählten Güte ist nicht mehr frei.
        var part=v.Offer(v.Market.Id,"apple",2,3)!;  // ↳ Die Anfrage über drei Stück erhält nur zwei freie Stücke.
        Check(part.Units==2&&part.Price==15.94m&&v.MarketParts(part).Select(r=>r.Sum(p=>p.Amount)).SequenceEqual([8.10m,7.84m]),"Nur freie Stücke erklärt");  // ↳ Kein Preis für das gesperrte dritte Stück.
        decimal cash=v.F.Money,wallet=v.S.People[part.Buyer].Wallet;  // ↳ Merkt sich beide Konten unmittelbar vor der Zusage.
        Check(v.Ship(part).Ok&&v.MarketParts(part).Count==0&&v.FreeForSale("apple",2)==0&&v.F.Money==cash,"Reservierung ohne Vorabzahlung");  // ↳ Dieselbe Ladung nicht zweimal erklären oder verkaufen.
        v=CheckedReload(v,Check);  // ↳ Lädt mit aktiver Reservierung.
        for(int i=0;i<1000&&v.Selling;i++)v.Advance(1/Valley.ClockRate);  // ↳ Hält direkt nach der Übergabe an.
        Check(!v.Selling&&v.Stock==1&&v.FreeForSale("apple",2)==0&&v.F.Money==cash+15.94m&&v.S.People[part.Buyer].Wallet==wallet-15.94m,"Abrechnung mit Teilsperre");  // ↳ Gesperrte Ware bleibt unberührt, beide Konten stimmen.
        Console.WriteLine("OK DORFMARKTPREIS · 8,10 + 7,84 + 7,58 €, Festpreis 24,30 €, nach Teilsperre 15,94 € nach Laden beidseitig gebucht");  // ↳ Kennzeichnet die Gegenprobe im Prüflauf.
    }  // ↳ Ende der Dorfmarktprobe.
    static void FreightBorders(Valley sent){  // ↳ Nutzt die echte Apfeltour vor dem ersten Handgriff am Haus.
        var initial=sent.Trip!.Lines.ToArray();decimal opening=sent.F.Money;  // ↳ Der erste Kunde hat noch keine Ware erhalten.
        var wallets=sent.Buyers.ToDictionary(a=>a.Id,a=>a.Wallet);  // ↳ Prüft auch die getrennten Gegenkonten.
        void NoPayment(Valley v){  // ↳ Sowohl vor dem Beladen als auch nach dem Rückweg bleibt alles im Haus.
            Check(v.Trip==null&&!v.Busy&&v.Stock==6&&v.F.Money==opening&&v.Ledger.Sales==0&&v.Ledger.Turnover==0&&  // ↳ Keine Gutschrift ohne tatsächliche Übergabe.
                v.Buyers.All(a=>a.Wallet==wallets[a.Id]&&a.Jobs.All(j=>j.Tool!="meet")),"Fremde Zahlung oder verwaiste Zusage");  // ↳ Alle ursprünglichen Empfänger müssen freigegeben werden.
            CheckedReload(v,Check);  // ↳ Die Freigabe muss ohne nachträgliche Reparatur speicherbar sein.
        }  // ↳ Ende der Kontenprüfung.
        void RejectSlip(Valley v){  // ↳ Ein abweichender Ladeschein darf beim Speichern nicht zur neuen Grundlage werden.
            try{ValleyStore.Encode(v);Check(false,"Fremde Ladungsphase gespeichert");}catch(InvalidDataException){}  // ↳ Nur die fachliche Ablehnung ist ein Erfolg.
        }  // ↳ Ende der Speichergegenprobe.
        foreach(Action<Freight> alter in new Action<Freight>[]{f=>f.Loaded=true,f=>f.Lines.Clear(),f=>f.Target=0,f=>f.Actor=1,f=>f.Sheet=999}){  // ↳ Ein Eingriff zwischen Versand und Abholung darf keine falsche Übergabe auslösen.
            var v=CheckedReload(sent,Check);var ask=v.PlanFreight(new(0,Valley.Village,6));  // ↳ Die zweite Eingabe darf die aktive Zusage nicht ersetzen.
            Check(!ask.CanStart&&!v.Send(ask).Ok&&v.Trip!.Lines.SequenceEqual(initial),"Zweite Fahrt vor der Beladung");  // ↳ Der erste Auftrag bleibt vollständig erhalten.
            alter(v.Trip!);RejectSlip(v);  // ↳ Die gespeicherte Kontrollkopie bleibt unabhängig vom Eingriff.
            for(int i=0;i<2000&&v.Trip!=null&&v.Stock==6;i++)v.Advance(.1);  // ↳ Simuliert auch den Fall einer verfrüht behaupteten Beladung.
            Check(v.Stock==6&&v.F.Money==opening,"Beladung am Haus hat eine Übergabe bezahlt");  // ↳ Der erste Haushalt darf erst an seiner eigenen Tür bezahlen.
            NoPayment(v);  // ↳ Eine nicht abgeholte Ladung braucht keinen Heimweg.
        }  // ↳ Ende der Anfahrtsfälle.
        var loaded=CheckedReload(sent,Check);  // ↳ Ein regulärer Auftrag kommt bis zur Abfahrt.
        for(int i=0;i<2000&&loaded.Trip is {Loaded:false};i++)loaded.Advance(.1);  // ↳ Wartet auf die wirkliche Beladung.
        Check(loaded.Trip is {Loaded:true,Returning:false},"Abfahrt mit sechs Äpfeln");  // ↳ Keine stille Stornierung eines gültigen Auftrags.
        loaded=CheckedReload(loaded,Check);var cargo=loaded.Trip!.Lines;  // ↳ Die Zusage gilt auch nach dem Laden.
        cargo[^1]=cargo[^1] with{Person=cargo[0].Person};loaded.Cancel();loaded.Cancel();  // ↳ Die falsche Adresse darf den letzten Haushalt nicht gebunden halten.
        Check(loaded.Trip is {Returning:true} recall&&recall.Lines.SequenceEqual(initial),"Falsche Rückladung nach doppeltem Abbruch");  // ↳ Beide Empfänger und die unveränderte Menge gehören zum alten Beleg.
        loaded=CheckedReload(loaded,Check);loaded.Trip!.Returning=false;RejectSlip(loaded);  // ↳ Ein Rückweg ist keine neue Verkaufserlaubnis.
        for(int i=0;i<2000&&loaded.Trip!=null;i++)loaded.Advance(.1);  // ↳ Schließt die Rückgabe ab.
        NoPayment(loaded);  // ↳ Kein Haushalt zahlt und die gesamte Ladung ist wieder frei.
        var late=Valley.Create(263);Stock(late,"carp",1);Stock(late,"egg",1);  // ↳ Ein Stück verfällt heute Nacht, das andere bleibt haltbar.
        Check(late.Finish().Ok&&late.S.Lots.Count(l=>l.Until==late.F.Day)==1,"Gemischte Restfrist");  // ↳ Nutzt die normalen Katalogfristen der beiden Waren.
        var plan=late.PlanFreight(new(0,Valley.Village,2));  // ↳ Die Fahrt ist zu Beginn zeitlich noch möglich.
        Check(plan.Count==2&&late.Send(plan).Ok,"Fracht vor dem Fristwechsel");  // ↳ Am Abend sollen noch beide Stücke unterwegs sein.
        for(int i=0;i<2000&&late.Trip is {Loaded:false};i++)late.Advance(.1);  // ↳ Erst nach dem Beladen wird die Uhr an die Tagesgrenze gesetzt.
        Check(late.Trip is {Loaded:true},"Beladung vor Tageswechsel");late.F.Minutes=1439.95;late.Advance(.1);  // ↳ Die echte Nacht muss das abgelaufene Stück aus der Rückladung entfernen.
        late=CheckedReload(late,Check);  // ↳ Der gültige Rest ist der neue Bezug für die Heimfahrt.
        for(int i=0;i<2000&&late.Trip!=null;i++)late.Advance(.1);  // ↳ Keine Wiederherstellung der verdorbenen Ware aus einer alten Zusage.
        Check(late.Trip==null&&late.Stock==1&&late.S.Lots.Single().K=="egg"&&late.S.Spoiled==1&&late.Ledger.Sales==0,"Teilverdorbene Heimfahrt");  // ↳ Verfall genau einmal ohne Verkauf.
        CheckedReload(late,Check);  // ↳ Die Schlussbilanz übersteht einen weiteren Neustart.
        Console.WriteLine("OK TOURGRENZEN · Beladung, Ziel, Fahrer, Vorlage, Doppelstopp und Teilverfall ohne Scheinzahlung");  // ↳ Neuer Nachweis unabhängig von der bisherigen Centprüfung.
    }  // ↳ Ende der Tourgrenzen.
    static void FreightCommitment(Valley sent){  // ↳ Übt die laufende Dorfrunde unabhängig von der unveränderten Kontrollfahrt.
        foreach(bool partial in new[]{false,true}){  // ↳ Beim zweiten Durchgang ist der erste Haushalt bereits vollständig beliefert.
            var v=CheckedReload(sent,Check);  // ↳ Keine Änderung des unberührten Vergleichshofs.
            for(int i=0;i<2000&&v.Trip!=null&&(partial?v.Stock==6:!v.Trip.Loaded);i++)v.Advance(.1);  // ↳ Hält nach dem Laden der Ware oder beim ersten bezahlten Halt an.
            Check(v.Trip is {Loaded:true,Returning:false}&&v.Stock==(partial?1:6)&&v.Ledger.Turnover==(partial?37.81m:0),"Unveränderte erste Übergabe");  // ↳ Welt 263 liefert fünf Stück an Haushalt vier, dann eines an drei.
            v=CheckedReload(v,Check);var cargo=v.Trip!.Lines;var agreed=cargo.ToArray();  // ↳ Prüft einen Eingriff nach dem Laden eines gültigen Spielstands.
            decimal cash=v.F.Money,turnover=v.Ledger.Turnover;int stock=v.Stock,sales=v.Ledger.Sales;  // ↳ Alle bisher bezahlten Stücke bleiben abgeschlossen.
            var wallets=v.Buyers.ToDictionary(a=>a.Id,a=>a.Wallet);  // ↳ Die Haushaltssummen getrennt vom Hof prüfen.
            Check(cargo[^1] is {Person:3,Value:4.19m}&&cargo[0].Person==(partial?3:4),"Preisbelege der Apfeltour");  // ↳ Ein Reststück zu 4,19 Euro muss erkennbar sein.
            cargo[0]=cargo[0] with{Value=cargo[0].Value+.01m};  // ↳ Erhöht den nächsten Zahlungsposten um einen Cent.
            if(!partial)cargo[^1]=cargo[^1] with{Value=cargo[^1].Value-.01m};  // ↳ Die Gesamtsumme bleibt trotz zweier falscher Haushaltsbeträge unverändert.
            try{ValleyStore.Encode(v);Check(false,"Geänderte Dorfrunde gespeichert");}  // ↳ Die bisherige Speicherprüfung muss weiterhin greifen.
            catch(InvalidDataException){}  // ↳ Die Abweisung berechtigt nicht zur Zahlung während der laufenden Sitzung.
            for(int i=0;i<2000&&v.Trip is {Returning:false};i++)v.Advance(.1);  // ↳ Übergabe ohne erneutes Laden tatsächlich versuchen.
            Check(v.Trip is {Returning:true} back&&back.Lines.SequenceEqual(agreed)&&v.F.Money==cash&&v.Buyers.All(a=>a.Wallet==wallets[a.Id]),  // ↳ Eine unveränderte Gesamtsumme allein genügt nicht.
                $"Geänderte Dorfrunde bezahlt · Rest {stock} · Hof {v.F.Money-cash} · Haushalt 4 {wallets[4]-v.S.People[4].Wallet} · Haushalt 3 {wallets[3]-v.S.People[3].Wallet}");  // ↳ Meldet die tatsächlichen Buchungen beim Fehllauf.
            v=CheckedReload(v,Check);v.Cancel();v.Cancel();  // ↳ Mehrfaches Stoppen darf den Rückweg nicht neu beginnen.
            for(int i=0;i<2000&&v.Trip!=null;i++)v.Advance(.1);  // ↳ Lagert nur noch nicht verkaufte Äpfel wieder ein.
            v=CheckedReload(v,Check);  // ↳ Nach der Einlagerung darf keine zweite Gutschrift entstehen.
            Check(v.Trip==null&&!v.Busy&&v.Stock==stock&&v.AvailableStock("apple",2)+v.AvailableStock("apple",0)==stock&&  // ↳ Der unveränderte Rest ist wieder frei.
                v.F.Money==cash&&v.Ledger.Turnover==turnover&&v.Ledger.Sales==sales&&v.Buyers.All(a=>a.Wallet==wallets[a.Id]),"Rückladung oder Haushaltszahlung doppelt");  // ↳ Prüft Hof, Kundengelder und Verkaufsbuch.
        }  // ↳ Ende der beiden abgewiesenen Preisänderungen.
        Console.WriteLine("OK TOURPREISBINDUNG · 42,00 € unverändert aufgeteilt, Centverschiebung abgewiesen · 37,81 € bezahlt, 4,19 € Rest geschützt · Rückweg mit sechs und einem Stück nach Laden");  // ↳ Belegt beide Rückgaben getrennt von der positiven Referenzfahrt.
    }  // ↳ Ende der Preisbindung für laufende Dorfrunden.
    static void FreightPrices(){  // ↳ Vergleicht zwei unterschiedlich gute Apfelchargen auf derselben Dorfrunde.
        var v=Valley.Create(263);  // ↳ Beginnt vor allen Verkäufen und ohne saisonalen Apfelaufschlag.
        foreach(int q in new[]{2,0}){  // ↳ Erzeugt zwei Chargen zu je drei Stück mit verschiedenen Güten.
            v.F.Bag["apple"][q]=3;  // ↳ Legt die Stücke in die Tasche.
            v.S.Lots.Add(new(v.F.Next++,"apple",q,3,v.F.Day,v.F.Day+Valley.ShelfLife("apple")-1));  // ↳ Bindet jedes Stück an genau eine Charge.
        }  // ↳ Ende der Testlieferung.
        var before=ValleyStore.Encode(v);  // ↳ Belegt, dass die Erklärung keine Zuteilung speichert.
        var plan=v.PlanFreight(new(0,Valley.Village,6));  // ↳ Nutzt die vom Spiel bestimmte Reihenfolge der Haushalte.
        Check(plan.CanStart&&plan.Count==6&&plan.Lines.Select(x=>x.Person).Distinct().Count()>1,"Zwei Haushalte auf der Apfeltour");  // ↳ Verlangt eine Folge von mehreren Halten.
        decimal total=0,cash=v.F.Money;int sold=0;  // ↳ Führt die unabhängige Centrechnung über alle Halte.
        var wallets=v.Buyers.ToDictionary(b=>b.Id,b=>b.Wallet);  // ↳ Merkt die Gegenkonten vor der ersten Übergabe.
        for(int i=0;i<plan.Lines.Count;i++){  // ↳ Prüft jeden Posten in Lieferreihenfolge.
            var line=plan.Lines[i];var lot=v.FindLot(line.Lot)!;  // ↳ Liest die tatsächlich gewählte Güte der Charge.
            var rows=v.FreightPriceParts(plan,i);  // ↳ Holt die sichtbaren Zeilen des Ladescheins.
            decimal due=0;  // ↳ Sammelt die einzeln gerundeten Stückbeträge des Postens.
            for(int j=0;j<line.N;j++,sold++){  // ↳ Die Stücknummer zählt über den Wechsel der Charge hinweg.
                decimal market=Math.Round(6m*(lot.Q==2?1.35m:.8m)*(1000-32*sold)/1000,2,MidpointRounding.AwayFromZero);  // ↳ Rechnet vom Apfelgrundpreis aus ohne Preisfunktion des Spiels.
                due+=Math.Round(market*(line.Person==4?1.18m:1.04m),2,MidpointRounding.AwayFromZero);  // ↳ Einzig der Haushalt des Cafés bevorzugt auf diesem Starthof Äpfel.
            }  // ↳ Ende der Stückrechnung.
            Check(rows.Sum(p=>p.Amount)==due&&line.Value==due&&rows.All(p=>Euro.Valid(Math.Abs(p.Amount))),"Ladeschein auf den Cent");  // ↳ Verlangt dieselbe Summe in Vorschau und Auftrag.
            Check(rows.Count(p=>p.Label.StartsWith("Mengenabschlag auf Stück"))==line.N-(i==0?1:0),"Jeder Mengenabschlag genau einmal");  // ↳ Nur der allererste Apfel hat noch keinen Mengenabschlag.
            wallets[line.Person]-=due;total+=due;  // ↳ Rechnet mit dem unabhängigen Betrag weiter.
        }  // ↳ Ende der Preisprüfung.
        var altered=plan with{Lines=[..plan.Lines]};altered.Lines[^1]=altered.Lines[^1] with{Value=altered.Lines[^1].Value+.01m};  // ↳ Verändert nur den letzten Centbetrag der Vorschau.
        Check(v.FreightPriceParts(altered,0).Count==0&&!v.Send(altered).Ok&&v.FreightPriceParts(plan,-1).Count==0&&before.SequenceEqual(ValleyStore.Encode(v)),"Geänderte Runde ohne Wirkung");  // ↳ Eine überholte Tour darf auch keine einzelne Zeile mehr bestätigen.
        Check(v.Send(plan).Ok&&v.FreightPriceParts(plan,0).Count==0,"Reservierte Ware nicht erneut anbieten");  // ↳ Startet nur die ursprüngliche Tour.
        FreightBorders(v);  // ↳ Prüft die Phasen unabhängig von der bestehenden Preisgegenprobe.
        FreightCommitment(v);  // ↳ Prüft die Preisbindung nach dem Versand auf zwei geladenen Kopien.
        v=CheckedReload(v,Check);  // ↳ Lädt mit den reservierten Chargen und unveränderter Summe.
        for(int i=0;i<1000&&v.Trip!=null;i++)v.Advance(1/Valley.ClockRate);  // ↳ Wartet die tatsächlichen Übergaben in Spielminuten ab.
        Check(v.Trip==null&&v.Stock==0&&v.F.Money==cash+total&&v.Buyers.All(b=>wallets[b.Id]==b.Wallet),"Abrechnung je Haushalt");  // ↳ Gleicht Hofkasse, alle Gegenkonten und Bestand ab.
        Console.WriteLine($"OK LADESCHEINPREIS · 6 Äpfel in zwei Güten, fünf Mengenabschläge, {Euro.Show(total)} · geänderte Runde abgewiesen, nach Laden bezahlt");  // ↳ Meldet die unabhängig ermittelte Summe.
    }  // ↳ Ende der Probe zur Dorfrunde.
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
                    decimal piece=Euro.Round(unit*(100+b.Premium)/100m),reward=ValleyDirector.RewardFor(unit,1,b,0);  // ↳ Berechnet den Betrag unabhängig vom Preisweg aus dem Marktpreis der Güte.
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
                decimal each=Euro.Round(v.Game.Price(k,1)*(100+b.Premium)/100)*n,once=ValleyDirector.RewardFor(v.Game.Price(k,1),n,b,0);  // ↳ Vergleicht die Vertragsmenge mit dem Vielfachen eines einzeln gerundeten Stücks.
                if(each!=once){bundled++;worstBundle=Math.Max(worstBundle,Math.Abs(each-once));}  // ↳ Führt den Zweig aus, wenn each!=once
                Check(v.RewardParts(k,n,1,id,0).Sum(x=>x.Amount)==once,"Aufschlüsselung der Vertragsmenge "+k);  // ↳ Prüft v.RewardParts(k,n,1,id,0).Sum(x…
                Check(v.RewardParts(k,n,2,id,12).Sum(x=>x.Amount)==Euro.Round(v.Game.Price(k,2)*(110+b.Premium)/100)*n,"Aufschlüsselung mit Beziehung "+k);  // ↳ Prüft die Deckelung der Beziehung bei zehn Punkten mit Premiumware.
                parted+=2;  // ↳ Ergänzt parted um 2
            }  // ↳ Ende von Schleife über goods
            if(v.DealQuote(k) is {Buyer:not ""} quote){  // ↳ Führt den Zweig aus, wenn v.DealQuote(k) is {Buyer:not ""} quote
                Check(v.DealQuoteParts(k).Sum(x=>x.Amount)==quote.Price,"Aufschlüsselung des Liefervertrags "+k);  // ↳ Prüft v.DealQuoteParts(k).Sum(x=>x…
                deals++;  // ↳ Erhöht deals um eins
            }  // ↳ Ende von Bedingung v.DealQuote(k) is {Buyer:not ""}…
        }  // ↳ Ende von Schleife über goods
        Check(graded==0&&bundled==0,"Stückpreis bei Güte oder Menge abweichend");  // ↳ Jeder Unterschied zur Stückrechnung ist ein Fehler.
        NeighbourPrice();  // ↳ Das Preisgeschehen am Liefermorgen mit und ohne Vorangebot prüfen.
        Archive();RegionalSupply();ChangedSale();RainCommitments();  // ↳ Prüft das Angebot und die Abwärtskompatibilität vor den Festpreisen.
        StandCosts();  // ↳ Prüft die Unterdeckung am Hofstand mit echten Einkäufen und Ernten.
        BasketPrices();  // ↳ Prüft alle Preisanteile vor dem Fachmarktkauf.
        MarketPrices();  // ↳ Deckt den direkten Verkauf an den Dorfmarkt ab.
        FreightPrices();  // ↳ Vergleicht die Aufschlüsselung mit dem tatsächlich gebuchten Ladeschein.
        StandRounding();  // ↳ Prüft die Centanzeige des Haushaltsgebots.
        OverlappingSupply();  // ↳ Verbindet die Angebotsrechnung mit der Prüfung unveränderter Kassen und Bestände.
        LockedPrices();  // ↳ Prüft die Preisbindung bei einem Wechsel der Rundung.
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
                    if(parts[^1].Label.StartsWith("Mengenabschlag auf Stück"))falling++;  // ↳ Erhöht falling um eins, falls parts[^1].Label.StartsWith("Fallender…
                }  // ↳ Ende von Bedingung share.Units>0
                offset+=share.Units;  // ↳ Ergänzt offset um share.Units
            }  // ↳ Ende von Schleife über fx.DoorShares(k)
        }  // ↳ Ende von Schleife über goods
        Check(falling>0&&before.SequenceEqual(ValleyStore.Encode(fx)),"Aufschlüsselung der Dorfrunde ohne fallenden Grenzpreis oder hat gebucht");  // ↳ Prüft falling>0&&before.SequenceEqual…
        Negotiation();  // ↳ Schließt die Nachbarverhandlung bis zur Auszahlung ein.
        Console.WriteLine("OK Nachbarpreis · drei Runden, Wunschpreis, Menge, Laden und Gegenbuchung");  // ↳ Belegt die geprüften Grenzen der Vorschau.
        Console.WriteLine($"OK Preiswege · {goods.Count} Waren, drei Güten, {Valley.Content.Buyers.Count} Abnehmer · Markt und Haustür aus demselben Stückpreis, "+  // ↳ Gibt $"OK Preiswege · {goods.Count}… aus
            $"Aufschlüsselungen auf den Cent, auch {parted} für Aufträge, {deals} Lieferverträge, {standParts} Gebote am Hofstand und {stops} Halte der Dorfrunde, {falling} davon mit fallendem Grenzpreis, nichts gebucht · "+  // ↳ Zählt die geprüften Preiswege.
            $"Abweichungen vom Stückpreis bei Güte {graded}/{cases} bis {Euro.Show(worst)}, bei Menge {bundled}/{bundles} bis {Euro.Show(worstBundle)}");  // ↳ Nennt Abweichungen zur unabhängigen Rechnung.
    }  // ↳ Ende von Routes
    public static void Run(){  // ↳ Definiert die Aktion Run
        Pricing();Budgets();Routes();  // ↳ Prüft die Preiswege einschließlich des Originalspielstands.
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
