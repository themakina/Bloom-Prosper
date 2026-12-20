using Bloom;  // ↳ Prüft die Rückgaben der Spielhandlungen.
using Tal;  // ↳ Nutzt denselben Hof, die echten Laufwege und das Speicherformat wie im Spiel.

static class VaseTests  // ↳ Der Terrassentisch erhält ausschließlich die beim Binden ausgewählten Stiele.
{  // ↳ Alle Abzweigungen beginnen mit einem gespeicherten Hof.
    const string Flower="lavender";  // ↳ Eine alte und eine frische Charge derselben Güte kombinieren.
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Vase · "+detail);}  // ↳ Fehler dem konkreten Vasengang zuordnen.
    static void Yes(Result result)=>Check(result.Ok,result.Message);  // ↳ Eine unerwartete Ablehnung mit der Spielmeldung ausgeben.
    static Valley Read(Valley v)=>FarmFixtures.CheckedReload(v,Check);  // ↳ Nach jedem Laden die vollständigen Speicherbytes vergleichen.
    static void Until(Valley v,Func<bool> done){  // ↳ Wege und Handgriffe in Spielminuten bis zum gewünschten Zustand ausführen.
        for(int i=0;i<6000&&!done();i++)v.Advance(.05/Valley.ClockRate);  // ↳ Innerhalb von fünf Spielstunden muss der kurze Hofweg beendet sein.
        Check(done(),"Arbeit unvollständig · "+v.Message);  // ↳ Keine Endlosschleife bei einem blockierten Eingang.
    }  // ↳ Ende des begrenzten Vorlaufs.
    static Valley Wait(Valley v){  // ↳ Auch den begonnenen Schritt nach einem Abbruch zu Ende gehen.
        Until(v,()=>!v.Busy&&v.Player.Next==null);return Read(v);  // ↳ Erst den ruhenden Hof auf Folgewirkungen prüfen.
    }  // ↳ Ende des Weges.
    static void Reject(Valley v,Action<Valley> change,string why){  // ↳ Fehlerhafte Kombinationen nur an einer Kopie herstellen.
        var copy=Read(v);change(copy);  // ↳ Genau ein Merkmal des geprüften Hofes verändern.
        try{SnapshotRules.Validate(copy.S,loading:true);}catch(InvalidDataException){return;}  // ↳ Auch die Ladeprüfung muss den fehlerhaften Zustand zurückweisen.
        throw new InvalidOperationException("Vase · ungültiger Hof angenommen · "+why);  // ↳ Eine stillschweigende zweite Zuteilung darf nicht genügen.
    }  // ↳ Ende der negativen Ladeprobe.

    static Valley Prepare(){  // ↳ Zwei echte Terrassen und einen eigenen Verkaufsstand bauen.
        var v=Valley.Create(263);v.F.Money=500;  // ↳ Im Prüfhof reicht die Kasse für den zweiten Tisch und Miras Schicht.
        Yes(v.Build("stand",new(0,5)));Yes(v.Build("terrace",new(3,-4),1));Yes(v.Build("terrace",new(-7,6)));  // ↳ Nur die erste, gedrehte Terrasse soll die Vase tragen.
        FarmFixtures.Stock(v,Flower,1);  // ↳ Der älteste Stiel erreicht seine letzte haltbare Nacht.
        int last=v.S.Lots.Single().Until;  // ↳ Die im Spiel hinterlegte Haltbarkeit übernehmen.
        while(v.F.Day<last)Yes(v.Finish());  // ↳ Für die Folgeprobe die alte Charge wirklich altern lassen.
        v.F.House[Flower][1]+=4;  // ↳ Vier frische Stiele bilden zwei Hauschargen.
        for(int i=0;i<2;i++)v.S.Lots.Add(new(v.F.Next++,Flower,1,2,v.F.Day,v.F.Day+Valley.ShelfLife(Flower)-1));  // ↳ Je Charge höchstens zwei Lavendelstiele eintragen.
        v=Read(v);  // ↳ Vor dem Binden den echten Hausbestand prüfen.
        var plan=v.PlanBouquet(Flower,1,out var reason)??throw new InvalidOperationException(reason);  // ↳ Nach Haltbarkeit und Chargennummer auswählen.
        Check(plan.A==v.S.Lots[0].Id&&plan.B==plan.C&&plan.B==v.S.Lots[1].Id,"Ein alter und zwei frische Stiele");  // ↳ Eine doppelte Nummer bedeutet zwei Einheiten derselben Charge.
        Yes(v.TieBouquet(plan));return Wait(v);  // ↳ Der fertige Strauß steht zuerst im Haus bereit.
    }  // ↳ Ende des gemeinsamen Ausgangshofs.

    static void Pause(Valley v,int seat){  // ↳ Die Vase belegt den Tisch und lässt den bisherigen Stuhl frei.
        Check(!v.StoreFurniture(v.By(seat)!,ChairFinish.Table).Ok,"Ein Strauß hält den benutzten Tisch frei vom Lager");  // ↳ Vase und Tisch dürfen sich nicht trennen.
        var flowers=v.S.Bouquet;  // ↳ Die Sitzpause darf weder die Haltbarkeit noch die Stückzahl ändern.
        v.S.Body=v.S.Body with{Fatigue=50};  // ↳ Ein erholsamer Handgriff ist bei dieser Müdigkeit möglich.
        foreach(string weather in new[]{"rain","snow"}){  // ↳ Die Wetterregeln der ungeschützten Terrasse beibehalten.
            var wet=Read(v);wet.F.Weather=weather;  // ↳ Nur die abgelehnte Handlung im anderen Wetter prüfen.
            Check(!wet.Pause(seat).Ok&&wet.S.Bouquet==flowers&&wet.TableFlowers(seat)==Flower,"Nasser Sitzplatz");  // ↳ Der Strauß bleibt auch bei Regen und Schnee am Tisch.
        }  // ↳ Ende der Wetterprobe.
        v.F.Weather="sun";  // ↳ Für die Pause einen trockenen Tisch verwenden.
        Check(v.ActionsAt(seat).Single(x=>x.Primary).Key=="sit","Sitzpause bleibt der erste Handgriff");  // ↳ Auch mit Blumen auf dem Tisch den bisherigen Hauptgriff anbieten.
        double start=v.F.Minutes;  // ↳ Aufstehen und Hinweg zur Sitzdauer hinzurechnen.
        Yes(v.Pause(seat));Until(v,()=>v.Player.Work>=3);v=Read(v);  // ↳ Mitten im Sitzen speichern und laden.
        Check(!v.CollectBouquet(seat).Ok&&v.TableFlowers(seat)==Flower,"Keine gleichzeitige Abholung im Sitzen");  // ↳ Keine zweite Handarbeit im selben Auftrag annehmen.
        var cancelled=Read(v);cancelled.Cancel();cancelled=Wait(cancelled);  // ↳ Abbruch und reguläres Ende getrennt prüfen.
        Check(cancelled.S.Body.Fatigue>=50&&cancelled.S.Bouquet==flowers,"Keine Erholung beim Abbruch");  // ↳ Die Vase bleibt auf dem Tisch.
        v=Wait(v);  // ↳ Die vollständige Pause endet nur einmal.
        double expected=50+(v.F.Minutes-start)/60*5-Valley.PauseRelief;  // ↳ Die während der Pause verstreichende Hofzeit berücksichtigen.
        Check(Math.Abs(v.S.Body.Fatigue-expected)<.2&&v.S.Bouquet==flowers&&v.TableFlowers(seat)==Flower,"Eine Pause bei unverändertem Strauß");  // ↳ Keine doppelte Gutschrift durch Laden.
    }  // ↳ Ende der Sitzprobe.

    static void FreeStems(Valley v,int seat){  // ↳ Mira darf von den frischen Stielen ausschließlich die freie Charge verkaufen.
        var flowers=v.S.Bouquet!;Yes(v.Hire());  // ↳ Die bezahlte Schicht vor dem Kassenvergleich buchen.
        decimal cash=v.F.Money;  // ↳ Der Ausflug zum Tisch löst keine weitere Buchung aus.
        var trade=v.Offer(v.Market.Id,Flower,1,5,true)??throw new InvalidOperationException("Miras freie Stiele fehlen");  // ↳ Für die gesamte Ernte anfragen.
        Check(trade.Units==2,"Nur die zwei freien Stiele anbieten");  // ↳ Nicht die ganze Charge blockieren.
        Yes(v.Ship(trade));v=Read(v);  // ↳ Der Versand und die Vase müssen zusammen ladbar bleiben.
        Check(v.Helper.Dispatch is [var first,var second]&&first==v.S.Lots[^1].Id&&first!=flowers.B&&second==first&&v.FreeForSale(Flower,1)==0,"Getrennte Chargen");  // ↳ Die beiden freien Stiele stammen aus einer eigenen Charge gleicher Güte.
        v=Wait(v);  // ↳ Erst die tatsächliche Übergabe bringt den Erlös.
        Check(v.F.Money==cash+trade.Price&&v.Stock==3&&v.S.Bouquet==flowers&&v.TableFlowers(seat)==Flower&&v.FreeForSale(Flower,1)==0,"Mira lässt die Vase unberührt");  // ↳ Drei gebundene Stiele und genau ein Verkauf bleiben.
    }  // ↳ Ende der konkurrierenden Nutzung.

    static void DealAtDusk(){  // ↳ Den Liefervertrag am Abholtag gegen eine belegte Terrasse prüfen.
        var v=Valley.Create(263);v.F.Money=500;  // ↳ Die Vertragsstrafe wäre bei einer echten Lücke vollständig zahlbar.
        Yes(v.Build("terrace",new(3,-4),1));  // ↳ Dieselbe gedrehte Terrasse wie in der Abbruchprobe verwenden.
        int seat=v.S.Sites.Single(s=>s.Kind=="terrace").Id;  // ↳ Das echte Objekt für die Reservierung übernehmen.
        var terms=v.DealQuote(Flower);Yes(v.SignDeal(terms));  // ↳ Einen unveränderten Dorfvertrag für Lavendel abschließen.
        while(v.F.Day<terms.First)Yes(v.Finish());  // ↳ Erst am vereinbarten Abholtag frische Blumen einlagern.
        FarmFixtures.Stock(v,Flower,Bouquet.Size+terms.Units-1);  // ↳ Trotz ausreichendem Gesamtbestand fehlt nach dem Binden ein freier Stiel.
        Yes(v.TieBouquet(v.PlanBouquet(Flower,1,out _)!));v=Wait(v);  // ↳ Drei echte Stiele im Haus auswählen und binden.
        Yes(v.PlaceBouquet(seat));v=Wait(v);  // ↳ Den Liefervertrag erst mit aufgestellter Vase abrechnen.
        var flowers=v.S.Bouquet!;  // ↳ Auch die konkreten Chargen müssen nach der Vertragsabholung erhalten sein.
        foreach(bool complete in new[]{false,true}){  // ↳ Zwei sonst identische Abholungen unterscheiden sich nur um einen freien Stiel.
            var test=Read(v);  // ↳ Die Vorschau und die tatsächliche Abholung prüfen.
            if(complete)FarmFixtures.Stock(test,Flower,1);  // ↳ Genau den fehlenden Stiel ergänzen.
            int free=complete?terms.Units:terms.Units-1;  // ↳ Keinen der drei gebundenen Stiele ins Soll einrechnen.
            Check(test.DealStock(Flower,terms.Grade)==free&&test.RemainingDealWeeks()[0].Stock==free,"Vasenbestand im Vertrag");  // ↳ Vorschau und verfügbare Menge müssen übereinstimmen.
            Yes(test.Finish());test=Read(test);  // ↳ Den Tagesabschluss buchen und den Vertragsbeleg erneut laden.
            var deal=test.Deal!;var pickup=deal.Pickups!.Single();  // ↳ Für diesen Abend darf es nur eine Abrechnung geben.
            Check(complete?deal.Done==1&&deal.Missed==0&&pickup.Units==free&&pickup.Paid==terms.Price&&pickup.Fee==0:  // ↳ Nur die frei gewordene Gesamtmenge darf zum Festpreis übergeben werden.
                deal.Done==0&&deal.Missed==1&&pickup.Units==0&&pickup.Paid==0&&pickup.Fee==terms.Penalty,"Vertragsabholung mit Vase");  // ↳ Bei Fehlmenge niemals den Strauß entgegennehmen oder lose Stiele teilweise abholen.
            var book=test.F.Reports[^1].Log;  // ↳ Den tatsächlichen Tagesabschluss mit dem Abholbeleg vergleichen.
            Check(book.Income.GetValueOrDefault("Lieferungen")==pickup.Paid&&book.Expense.GetValueOrDefault("Vertragsstrafe")==pickup.Fee,"Abholbeleg und Tagesbuch weichen ab");  // ↳ Weder Teilerlös noch doppelte Strafe zulassen.
            Check(test.S.Bouquet==flowers&&test.TableFlowers(seat)==Flower&&flowers.Stems().All(id=>test.FindLot(id)==v.FindLot(id))&&  // ↳ Die vollständige Vase bleibt auf dem Tisch.
                test.FreeForSale(Flower,1)==(complete?0:free),"Vertrag verbraucht gebundene Blumen");  // ↳ Bei einer Lücke bleibt auch der gesamte freie Bestand im Haus.
        }  // ↳ Ende der erfolgreich und nicht erfolgreich abgerechneten Abholung.
    }  // ↳ Ende der Vertragsprobe.

    static void Spoil(Valley v,int seat,bool carrying){  // ↳ Den letzten Abend des alten Stiels am Tisch oder auf dem Heimweg durchspielen.
        var old=v.S.Bouquet!;int lost=v.S.Spoiled,day=v.F.Day;  // ↳ Die Verlustmenge vor dem Tagesabschluss merken.
        var fresh=v.FindLot(old.B)!;  // ↳ Verfallsdatum und Ursprung der jüngeren Charge müssen unverändert bleiben.
        if(carrying){  // ↳ Den Tisch vor der Nacht räumen, den Hof aber noch nicht erreichen.
            Yes(v.CollectBouquet(seat));Until(v,()=>v.S.Bouquet?.Phase==BouquetPhase.Returning);  // ↳ Erst nach tatsächlicher Abholung die Uhr vorstellen.
            v.F.Minutes=1439.95;v.Advance(.05/Valley.ClockRate);  // ↳ Einen Spielschritt über Mitternacht ausführen.
        }else Yes(v.Finish());  // ↳ Die Vase bleibt auf dem Tisch stehen.
        v=Read(v);  // ↳ Nach dem Verderb muss ein gültiger Rest mit genau zwei Einheiten bestehen.
        var rest=v.S.Bouquet!;  // ↳ Eine teilweise verwelkte Vase ist kein neuer vollständiger Strauß.
        Check(v.F.Day==day+1&&v.S.Spoiled==lost+1&&v.FindLot(old.A)==null&&v.FindLot(fresh.Id)==fresh,"Genau ein Stiel verwelkt");  // ↳ Keine Verjüngung und keine neue Nummer durch den Verlust.
        Check(rest.Count(fresh.Id)==2&&rest.C==0&&rest.Stems().Length==2&&v.FreeForSale(Flower,1)==2,"Zwei Stiele bleiben reserviert");  // ↳ Null markiert nur den entfallenen Stiel.
        Check(!v.UntieBouquet(rest).Ok&&v.BouquetOffer(v.S.Sites.Single(s=>s.Kind=="stand").Id)==null,"Kein vorzeitiges Lösen oder Verkaufen");  // ↳ Erst die Rückkehr gibt den Rest wieder frei.
        if(!carrying){  // ↳ Teilverderb darf keine automatische Heimlieferung auslösen.
            Check(rest.Phase==BouquetPhase.Vase&&v.TableFlowers(seat)==Flower&&!v.Dismantle(seat).Ok,"Restvase am Tisch");  // ↳ Die Terrasse bleibt bis zum Abholen belegt.
            var wilt=Read(v);  // ↳ Den vollständigen Verderb auf einer zweiten Zeitlinie abwarten.
            while(wilt.F.Day<=fresh.Until)Yes(wilt.Finish());  // ↳ Die ursprüngliche Frist der jüngeren Charge verwenden.
            wilt=Read(wilt);  // ↳ Ein leerer Tisch darf keine verwaiste Reservierung behalten.
            Check(wilt.S.Bouquet==null&&wilt.TableFlowers(seat)==null&&wilt.S.Spoiled==lost+5&&wilt.CanRemoveSite(seat).Ok,"Letzte Blume verwelkt");  // ↳ Auch die beiden losen Stiele derselben Charge altern mit.
            Yes(v.CollectBouquet(seat));Until(v,()=>v.S.Bouquet?.Phase==BouquetPhase.Returning);  // ↳ Die beiden verbleibenden Stiele tatsächlich vom Tisch holen.
        }  // ↳ Beide Fälle laufen mit derselben Restmenge heim.
        v.Cancel();v.Cancel();v=Read(v);  // ↳ Wiederholter Abbruch darf die getragene Menge nicht freigeben.
        Check(v.S.Bouquet?.Phase==BouquetPhase.Returning&&v.FreeForSale(Flower,1)==2&&v.TableFlowers(seat)==null,"Rückweg mit Restmenge");  // ↳ Der Tisch ist leer, die Hand noch nicht.
        v=Wait(v);  // ↳ Erst nach Ankunft am Haus ist die junge Charge vollständig frei.
        Check(v.Player.At==v.Home.Door&&v.S.Bouquet==null&&v.FindLot(fresh.Id)==fresh&&v.FreeForSale(Flower,1)==4&&v.S.Spoiled==lost+1,"Rest genau einmal zurück");  // ↳ Der verbliebene Teil wird nicht als vollständiger Strauß verkauft.
    }  // ↳ Ende der beiden Verderbswege.

    static void CheckActions(Valley v,int seat,string? key){  // ↳ Den Handgriff auch beim Gehen zweimal prüfen, ohne den Auftrag zu starten.
        var before=ValleyStore.Encode(v);int revision=v.Revision;  // ↳ Sowohl dauerhafte Buchungen als auch flüchtige Planänderungen erkennen.
        var rows=v.ActionsAt(seat);  // ↳ Die Vorschau verwendet die tatsächlichen Handgriffe des Objektmenüs.
        Check(rows.SequenceEqual(v.ActionsAt(seat))&&v.Revision==revision&&before.SequenceEqual(ValleyStore.Encode(v)),"Vorschau verändert laufenden Weg");  // ↳ Wegpunkte, laufender Schritt, Strauß und unveränderte Folgeaufträge vergleichen.
        Check(key==null?!rows.Any(x=>x.Key is "vase_set" or "vase_collect"):rows.Any(x=>x.Key==key&&x.Ready&&x.Minutes>0),"Vasengriff am richtigen Tisch");  // ↳ Bei belegten Händen keinen zweiten Vasengang anbieten.
    }  // ↳ Ende der Vorschauprüfung.

    static void HomeSale(Valley v,int seat,int stall,Bouquet original){  // ↳ Den Strauß nach dem Abholen vollständig und genau einmal verkaufen.
        Yes(v.Order("walk",v.Home.Door));Until(v,()=>v.Player.Next!=null);  // ↳ Vom Tisch weggehen und die erneute Abholung unterwegs prüfen.
        CheckActions(v,seat,"vase_collect");  // ↳ Die Vorschau darf den Gang nach Hause nicht durch ein Abholen ersetzen.
        Yes(v.Perform(seat,"vase_collect"));v=Read(v);  // ↳ Den echten Menüauftrag vor der Aufnahme speichern.
        Check(v.S.Bouquet?.Phase==BouquetPhase.Collecting&&v.TableFlowers(seat)==Flower,"Abholweg reserviert die Vase");  // ↳ Während des Hinwegs bleibt der Tisch belegt.
        var stop=Read(v);stop.Cancel();stop=Wait(stop);  // ↳ Die Abholung vor dem Aufnehmen abbrechen.
        Check(stop.S.Bouquet?.Phase==BouquetPhase.Vase&&stop.TableFlowers(seat)==Flower&&stop.FreeForSale(Flower,1)==2,"Abbruch lässt die Vase am Tisch");  // ↳ Kein Verlust und keine Freigabe am falschen Ort.
        Until(v,()=>v.S.Bouquet?.Phase==BouquetPhase.Returning&&v.Player.Next!=null);v=Read(v);  // ↳ Auf dem tatsächlichen Rückweg erneut laden.
        CheckActions(v,seat,null);  // ↳ Der Heimweg hat keine zweite Abholung.
        v.Cancel();v.Cancel();v=Read(v);  // ↳ Wiederholtes Stoppen erzwingt weiterhin die Rückkehr.
        Check(v.TableFlowers(seat)==null&&v.FreeForSale(Flower,1)==2&&v.BouquetOffer(stall)==null,"Getragener Strauß nicht kaufbar");  // ↳ Die freigewordene Tischfläche gibt keine Ware frei.
        Until(v,()=>v.Player.At==v.Home.Door&&v.Player.Work>0);  // ↳ Auch den begonnenen letzten Handgriff beim Einlagern untersuchen.
        double work=v.Player.Work;v.Cancel();v.Cancel();  // ↳ Wiederholtes Stoppen darf die Rückgabe nicht bei null beginnen lassen.
        Check(v.Player.Work==work&&v.FreeForSale(Flower,1)==2,"Abbruch setzt laufende Rückgabe zurück");  // ↳ Maßgeblich ist der Fortschritt bis zur tatsächlichen Freigabe am Haus.
        v=Wait(v);  // ↳ Der ursprüngliche vollständige Strauß bleibt gebunden.
        Check(v.S.Bouquet==original&&v.Player.At==v.Home.Door&&v.CanRemoveSite(seat).Ok,"Rückkehr mit Originalstielen");  // ↳ Der frühere Tisch ist nach der Einlagerung wieder verfügbar.
        var offer=v.BouquetOffer(stall)??throw new InvalidOperationException("Strauß nach Rückkehr nicht verkäuflich");  // ↳ Einen neuen, aktuellen Preis am Hofstand erfragen.
        decimal cash=v.F.Money;Yes(v.SellBouquet(original,offer));  // ↳ Die Zahlung erfolgt erst bei der Übergabe.
        Check(!v.PlaceBouquet(seat).Ok&&!v.SellBouquet(original,offer).Ok,"Kein zweiter Ausgang beim Verkaufen");  // ↳ Weder Parallelauftrag noch Doppelverkauf zulassen.
        v=Wait(v);  // ↳ Den gesamten Weg zum Verkaufsstand ausführen.
        Check(v.F.Money==cash+offer.Price&&v.SaleNotes(Flower).Single().Units==3&&v.Stock==2&&v.S.Bouquet==null&&v.TableFlowers(seat)==null,"Einmalige Standübergabe");  // ↳ Nur die gebundenen drei Stiele verlassen den Hof.
    }  // ↳ Ende des Verkaufs nach der Vasennutzung.

    static void StandSelection(Valley v,int stall){  // ↳ Die Verkaufsliste zeigt vor dem Lösen andere Einzelstiele als danach.
        var bouquet=v.S.Bouquet!;int loose=v.S.Lots.Single(l=>bouquet.Count(l.Id)==0).Id;  // ↳ Die dritte Charge ist allein für den freien Verkauf verfügbar.
        int[] Preview()=>v.StandCosts(Flower,1,2)!.Cargo.SelectMany(p=>Enumerable.Repeat(p.Lot.Id,p.Units)).ToArray();  // ↳ Liest dieselbe Herkunft und Teilmenge wie der Reiter „Meine Ware“.
        Yes(v.Hire());  // ↳ Bei identischem Vorrat auch Miras Fahrt zum Markt prüfen.
        var away=v.Offer(v.Market.Id,Flower,1,2,true)!;  // ↳ Die Aushilfe könnte dieselben freien Stiele transportieren.
        var sheet=v.CompareStand(stall,Flower,1,2,false,.01m);  // ↳ Einen konkreten Haushalt und die automatische Kundenauswahl vormerken.
        Check(away is {Units:2}&&sheet.Preferred!=null&&sheet.Deals.Count>0,"Verfügbare Markt- und Haushaltsangebote");  // ↳ Ohne passende Abnehmer wäre die Ablehnung nicht aussagekräftig.
        var old=v.Offer(stall,Flower,1,2)!;  // ↳ Zwei lose Stiele am Hofstand anbieten, nicht den gebundenen Strauß.
        Check(old is {Units:2}&&Preview().SequenceEqual(new[]{loose,loose}),"Zwei freie Stiele derselben Charge");  // ↳ Vor der Änderung stimmt die Vorschau mit den ungebundenen Stielen überein.
        Yes(v.UntieBouquet(bouquet));  // ↳ Gibt den älteren Stiel und zwei frische frei, ohne Zeit oder Kunden zu verändern.
        var fresh=v.Offer(stall,Flower,1,2)!;int[] changed=[bouquet.A,bouquet.B];  // ↳ Nach Haltbarkeit und Nummer kommen jetzt zwei andere Chargen zuerst.
        Check(Preview().SequenceEqual(changed)&&old.Price==fresh.Price&&old.Buyer==fresh.Buyer&&old.Minutes==fresh.Minutes&&  // ↳ Preis und Weg können den Unterschied nicht erkennen.
            old.Metres==fresh.Metres&&fresh.Units==2,"Gleicher Hofstandpreis bei anderer Entnahme");  // ↳ Es hat sich nur die Auswahl der Stiele geändert.
        var before=ValleyStore.Encode(v);decimal cash=v.F.Money;  // ↳ Der alte Auftrag muss den vollständigen Zustand unangetastet lassen.
        foreach(var earlier in new[]{away!,sheet.Preferred!,sheet.Deals.Values.First()}){  // ↳ Alle drei Wege müssen die beim Angebot gesehene Ware achten.
            var response=v.Ship(earlier);  // ↳ Eine Ablehnung lässt auch die andere Verkaufskraft frei.
            Check(!response.Ok&&response.Message.Contains("Chargen")&&before.SequenceEqual(ValleyStore.Encode(v)),  // ↳ Preiswahl, Personal und Vorrat bleiben unverändert.
                $"Andere Ware ohne Hinweis · {earlier.Buyer} · {earlier.Staff} · {response.Message}");  // ↳ Der Spieler soll die neue Entnahme prüfen können.
        }  // ↳ Ende der konkurrierenden Verkaufsvorschauen.
        var stale=v.Ship(old);  // ↳ Prüft den tatsächlich ausgeführten Verkaufsbefehl vor der Reservierung.
        Check(!stale.Ok&&stale.Message.Contains("Chargen")&&before.SequenceEqual(ValleyStore.Encode(v)),  // ↳ Keine stille Ersetzung der angezeigten Charge bei gleichem Gesamtbetrag.
            $"Altes Angebot für {loose}+{loose} nach Lösen angenommen · Ladung {string.Join(",",v.Player.Dispatch??[])}");  // ↳ Im Fehlerfall die tatsächlich gebundenen Nummern sichtbar machen.
        Yes(v.Ship(fresh));v=Read(v);  // ↳ Eine neu geprüfte Auswahl bleibt auch nach dem Laden fest zugeteilt.
        Check(v.Player.Dispatch!.SequenceEqual(changed)&&!v.Ship(fresh).Ok&&v.F.Money==cash,"Neu geprüft, einmal gebunden, noch nicht bezahlt");  // ↳ Doppelklick vor der Übergabe darf nicht buchen.
        v=Wait(v);  // ↳ Die Lieferung wirklich zu Ende führen und den abgeschlossenen Hof laden.
        Check(v.FindLot(loose)?.N==2&&v.FindLot(bouquet.A)==null&&v.FindLot(bouquet.B)?.N==1&&  // ↳ Die zuvor gezeigte freie Charge muss vollständig im Haus verbleiben.
            v.F.Money==cash+fresh.Price&&v.SaleNotes(Flower).Single().Units==2,"Nur die neuen Stiele verkauft und einmal bezahlt");  // ↳ Verkauf, Bestände und Kostenbuch müssen übereinstimmen.
        Console.WriteLine("OK STANDENTNAHME · Strauß gelöst, andere Chargen am Hofstand, beim Haushalt und für Mira, neue Zustimmung, Laden und eine Zahlung");  // ↳ Der Marker erscheint erst nach bestätigter Übergabe.
    }  // ↳ Ende der Gegenprobe zur verbindlichen Chargenauswahl.

    static void CupPlace(Valley v,int seat,int other){  // ↳ Ein gedeckter Tisch darf nicht zwei Stellplätze doppelt vergeben.
        Site Table()=>v.By(seat)!;var origin=Table();var nearby=v.By(other);var cash=v.F.Money;  // ↳ Terrassen und Kasse vor dem ersten Handgriff festhalten.
        var blocked=new CupSpot(0,-258,71);var free=new CupSpot(0,310,71);  // ↳ Der erste Ort ist nur auf dem noch leeren Tisch frei.
        foreach(var bad in new CupSpot[]{CupSpot.Teal,new(0,0,0),new(376,0,0),new(280,0,-1),new(280,0,360),new(int.MaxValue,1,0)}){  // ↳ Teller, Mast, Rand, Winkel und nicht darstellbare Koordinate.
            Check(!v.MoveCup(Table(),false,bad).Ok&&Table()==origin,"Sperre am Tisch · "+bad);  // ↳ Kein Wechsel auf einen Ersatzplatz.
            Reject(v,x=>x.S.Sites[x.S.Sites.FindIndex(s=>s.Id==seat)]=origin with{Chairs=origin.ChairColours with{CreamCup=bad}},"Unzulässige Tasse");  // ↳ Dasselbe auch am Ladeeingang prüfen.
        }  // ↳ Ende der ungültigen Lagen.
        Yes(v.MoveCup(Table(),false,blocked));v=Read(v);  // ↳ Der leere Vasenplatz bleibt grundsätzlich nutzbar.
        var data=ValleyStore.Encode(v);Check(!v.PlaceBouquet(seat).Ok&&!v.Busy&&data.SequenceEqual(ValleyStore.Encode(v)),"Keine Zustellung auf eine Untertasse");  // ↳ Den Auftrag vor dem ersten Schritt ablehnen.
        Yes(v.MoveCup(Table(),false,free));Yes(v.FoldParasol(Table(),true));  // ↳ Freie Unterlage allein genügt nicht.
        Check(!v.PlaceBouquet(seat).Ok&&!v.Busy,"Keine Zustellung unter gefaltetem Schirm");  // ↳ Die Sperre gilt in beiden Richtungen.
        Yes(v.FoldParasol(Table(),false));Yes(v.PlaceBouquet(seat));  // ↳ Nach dem Öffnen kann zugestellt werden.
        Check(!v.FoldParasol(Table(),true).Ok,"Lieferung hält den Schirm offen");  // ↳ Der Platz ist schon auf dem Hinweg reserviert.
        Check(!v.MoveCup(Table(),false,blocked).Ok&&!v.MoveCup(origin,true,new(255,70,25)).Ok,"Keine Änderung im Transport oder aus der alten Karte");  // ↳ Der reservierte Zielpunkt gehört vorerst der Vase.
        v=Wait(v);var flowers=v.S.Bouquet!;  // ↳ Mit den wirklich gebundenen Stielen und der verstellten Tasse arbeiten.
        Check(!v.MoveCup(Table(),true,blocked).Ok&&!v.MoveVase(Table(),flowers,new(0,310,0)).Ok,"Geschirr und Vase gegenseitig geschützt");  // ↳ Die Prüfung gilt für beide Bewegungsrichtungen.
        Reject(v,x=>x.S.Sites[x.S.Sites.FindIndex(s=>s.Id==seat)]=Table() with{Chairs=Table().ChairColours with{CreamCup=blocked}},"Tasse und Vase am selben Ort");  // ↳ Jedes einzelne Teil wäre dort für sich zulässig.
        var tea=new CupSpot(298,28,123);Yes(v.MoveCup(Table(),true,tea));  // ↳ Auch die zweite Tasse einzeln verstellen.
        var target=new Site(0,"bistro",new(2,2),1,0){Pivot=new(43,51),Skew=13};  // ↳ Der Tisch nimmt beide Gedecke mit.
        Yes(v.PlaceGardenFurniture(Table(),ChairFinish.Table,target));v=Read(v);  // ↳ Am neuen Ort alle drei Stücke wiederfinden.
        Check(Table().ChairColours.Cup(false)==free&&Table().ChairColours.Cup(true)==tea&&v.S.Bouquet==flowers,"Nach Laden am freien Tisch");  // ↳ Keine Verschiebung durch den Weltwinkel.
        Yes(v.PlaceGardenFurniture(Table(),ChairFinish.Table,null));Yes(v.MoveCup(Table(),true,CupSpot.Teal));Yes(v.MoveCup(Table(),false,CupSpot.Cream));  // ↳ Nur die ausdrücklich gewählten Gegenstände zurückstellen.
        v=Read(v);Check(Table()==origin&&v.By(other)==nearby&&v.F.Money==cash&&v.S.Bouquet==flowers,"Originalplätze, Nachbar, Stiele und Geld unverändert");  // ↳ Standardlagen ohne zusätzliche Einträge bewahren.
        Console.WriteLine("OK TASSENPLATZ · beide Tassen, gegenseitige Abstände, gesperrte Zustellung, Gartentisch, Rückstellung und Laden");  // ↳ Erst nach allen Rückwegen melden.
    }  // ↳ Ende der Prüfung beider Gedecke.
    static void VasePlace(Valley v,int seat){  // ↳ Die Vase bleibt beim Umstellen derselbe verderbliche Strauß.
        Site Table()=>v.By(seat)!;Bouquet Flowers()=>v.S.Bouquet!;  // ↳ Die Referenz nach jedem Laden frisch aus dem Hof holen.
        var before=ValleyStore.Encode(v);var originals=Flowers();var cash=v.F.Money;  // ↳ Alte Lage, Chargen und Geld festhalten.
        var target=new VaseSpot(0,330,71);  // ↳ Die gegenüberliegende Seite ist frei.
        foreach(var blocked in new VaseSpot[]{new(0,0,0),new(-221,-138,1),new(221,138,1),new(411,0,0),new(10,300,360),new(int.MinValue,0,0)}){  // ↳ Mast, beide Tassen, Rand und ungültige Werte.
            Check(!v.MoveVase(Table(),Flowers(),blocked).Ok&&before.SequenceEqual(ValleyStore.Encode(v)),"Kein Verschieben auf "+blocked);  // ↳ Ein Fehler darf weder Position noch Frist ändern.
            Reject(v,x=>x.S.Bouquet=x.S.Bouquet! with{Spot=blocked},"Gesperrter Vasenplatz");  // ↳ Auch der Speicherweg muss die Geometrie beachten.
        }  // ↳ Ende der ungültigen Positionen.
        Yes(v.MoveVase(Table(),originals,target));v=Read(v);  // ↳ Lage als einzige zusätzliche Eigenschaft wiederherstellen.
        Check(Flowers()==(originals with{Spot=target})&&!v.MoveVase(Table(),originals,VaseSpot.Original).Ok&&!v.FoldParasol(Table(),true).Ok,"Kein veralteter Entwurf und kein Falten über der Vase");  // ↳ Der Name der Terrasse genügt nicht zur Übernahme.
        var outside=new Site(0,"bistro",new(2,2),1,0){Pivot=new(43,51),Skew=13};  // ↳ Den wirklichen Tisch mit der Vase bewegen.
        Yes(v.PlaceGardenFurniture(Table(),ChairFinish.Table,outside));Yes(v.FoldParasol(Table(),true));v=Read(v);  // ↳ Ein räumlich getrennter Schirm bleibt bedienbar.
        Check(!v.PlaceGardenFurniture(Table(),ChairFinish.Table,null).Ok&&Flowers().Spot==target,"Kein Zurückstellen unter den gefalteten Schirm");  // ↳ Die Umkehrung des Faltwegs ebenso sperren.
        Yes(v.FoldParasol(Table(),false));Yes(v.PlaceGardenFurniture(Table(),ChairFinish.Table,null));  // ↳ Den ursprünglichen Tischstandort wiederherstellen.
        Yes(v.MoveVase(Table(),Flowers(),VaseSpot.Original));Check(Flowers()==originals,"Ausgangsstellung ohne Zusatzdaten");  // ↳ Ein alter Spielstand benötigt keinen Eintrag.
        Check(!v.FoldParasol(Table(),true).Ok&&Flowers()==originals,"Auch am Originalplatz bleiben die Stiele frei");  // ↳ Eine Faltung trifft dort den Strauß.
        v.S.Sites[v.S.Sites.FindIndex(s=>s.Id==seat)]=Table() with{Chairs=Table().ChairColours with{Folded=true}};  // ↳ Frühere Höfe konnten am unveränderten Platz zuklappen.
        v=Read(v);Check(Table().ChairColours.Folded&&!v.MoveVase(Table(),Flowers(),target).Ok,"Alte Stellung bleibt ladbar");  // ↳ Die Vase lässt sich erst nach dem Öffnen verschieben.
        Yes(v.FoldParasol(Table(),false));Yes(v.MoveVase(Table(),Flowers(),target));  // ↳ Die Vase vor Abholung und Tageswechsel neu positionieren.
        Yes(v.CollectBouquet(seat));v=Read(v);v.Cancel();v=Wait(v);  // ↳ Vor dem Aufnehmen bleibt der Platz auf dem Tisch bestehen.
        Check(Flowers().Spot==target&&Flowers().Phase==BouquetPhase.Vase&&v.F.Money==cash,"Abbruch ohne Umbuchung");  // ↳ Kein zweiter Strauß und kein Standortverlust.
        Yes(v.Finish());v=Read(v);Check(Flowers().Length==2&&Flowers().Spot==target,"Zwei Stiele am selben Platz");  // ↳ Der älteste Stiel ist wie bisher verwelkt.
        Yes(v.CollectBouquet(seat));Until(v,()=>Flowers().Phase==BouquetPhase.Returning);v=Read(v);  // ↳ Erst das Abheben entfernt die Position.
        Check(Flowers().Spot==null,"Keine Tischkoordinaten im Rücktransport");  // ↳ Der Auftrag transportiert nur die übrigen Stiele.
        Reject(v,x=>x.S.Bouquet=x.S.Bouquet! with{Spot=target},"Position auf dem Rückweg");  // ↳ Keine verwaiste Position beim Laden.
        v=Wait(v);Check(v.S.Bouquet==null&&v.FreeForSale(Flower,1)==4,"Vier frische Stiele frei");  // ↳ Auch beim Lösen keine Verdoppelung.
        Console.WriteLine("OK VASENPLATZ · Rand, Mast, Tassen, Schirm, bewegter Tisch, Rückstellung, Abbruch, Teilverderb und Abholung nach Laden");  // ↳ Erst nach Rückkehr ins Haus melden.
    }  // ↳ Ende der Tischprobe.
    static void FreeTable(Valley v,int seat){  // ↳ Ein gedeckter Tisch darf sich mitsamt Vase frei bewegen.
        int places=v.S.Sites.Count,serial=v.F.Next;var cash=v.F.Money;var stems=v.S.Bouquet;  // ↳ Buchungen und Stiele unabhängig von der Anzeige verfolgen.
        var target=new Site(0,"bistro",new(2,2),1,0){Pivot=new FinePoint(43,51),Skew=13};  // ↳ Kein Rastermittelpunkt, keine Standarddrehung.
        Yes(v.PlaceGardenFurniture(v.By(seat)!,ChairFinish.Table,target));v=Read(v);  // ↳ Die Vase gilt weiter für den ursprünglichen Tisch.
        var stand=v.FurnitureLocation(v.By(seat)!,ChairFinish.Table);  // ↳ Die Position wechselt ohne neue Ware.
        Check(stand.Id==serial&&stand.Degrees==103&&v.TableFlowers(seat)==Flower&&v.S.Bouquet==stems,"Bestehende Vase am versetzten Tisch");  // ↳ Auch die Frist bleibt erhalten.
        Yes(v.CollectBouquet(seat));v=Read(v);  // ↳ Die Person muss zum Tisch statt zum alten Platz gehen.
        Check(v.Player.Jobs[0].Goal==stand.Door&&v.Player.Jobs[0].Id==serial&&!v.PlaceGardenFurniture(v.By(seat)!,ChairFinish.Table,null).Ok,"Transportweg bindet den freien Standort");  // ↳ Keine Verlagerung während des Transports.
        v=Wait(v);Check(v.S.Bouquet?.Phase==BouquetPhase.Bound&&v.TableFlowers(seat)==null,"Stiele im Haus");  // ↳ Die Vase ist leer.
        Yes(v.PlaceBouquet(seat));v=Read(v);  // ↳ Beim erneuten Hintragen gilt derselbe aktuelle Antritt.
        Check(v.Player.Jobs.Last().Goal==stand.Door&&v.Player.Jobs.Last().Id==serial,"Der zweite Schritt führt zum Tisch");  // ↳ Keine Abkürzung zur Terrasse.
        v=Wait(v);Yes(v.PlaceGardenFurniture(v.By(seat)!,ChairFinish.Table,null));v=Read(v);  // ↳ Strauß und Tisch kehren gemeinsam zurück.
        Check(v.By(serial)==null&&v.S.Sites.Count==places&&v.F.Money==cash&&v.S.Bouquet==stems&&v.TableFlowers(seat)==Flower,"Keine zusätzliche Vase oder Buchung");  // ↳ Auch nach dem letzten Laden.
        Console.WriteLine("OK TISCHVASE · freie Lage, tatsächlicher Antritt, Transportsperre, drei Stiele und Rückkehr nach Laden");  // ↳ Eigener Prüfmarker für die Transportbindung.
    }  // ↳ Die anschließende Vergleichsprobe behält ihren Ausgangshof.
    public static void Run(){  // ↳ Den gemeinsamen Hof vom Binden bis zu allen erlaubten Ausgängen verfolgen.
        var v=Prepare();var original=v.S.Bouquet!;  // ↳ Die beiden Chargen bleiben beim Aufstellen unverändert.
        var terraces=v.S.Sites.Where(s=>s.Kind=="terrace").ToArray();  // ↳ Eine zweite Terrasse schützt gegen versehentliche globale Sperren.
        var table=terraces.Single(s=>s.Dir==1);int seat=table.Id,other=terraces.Single(s=>s.Id!=seat).Id;  // ↳ Der gedrehte Tisch ist das gewählte Ziel.
        int stall=v.S.Sites.Single(s=>s.Kind=="stand").Id;  // ↳ Vor dem Gang zum Tisch ist der Verkauf tatsächlich möglich.
        CupPlace(Read(v),seat,other);  // ↳ Die beiden Tassen vor der Zustellung getrennt prüfen.
        StandSelection(Read(v),stall);  // ↳ Der unabhängige Einzelverkauf verändert die anschließende Vasenprobe nicht.
        var offer=v.BouquetOffer(stall)??throw new InvalidOperationException("Fehlendes Ausgangsangebot");  // ↳ Für die Gegenprobe eine alte Zusage aufbewahren.
        var move=table with{At=new(3,1)};var turn=table with{Dir=0};  // ↳ Zwei sonst erlaubte Änderungen derselben Terrasse vorbereiten.
        Check(v.CheckSite(move,seat).Ok&&v.CheckSite(turn,seat).Ok&&v.CanRemoveSite(seat).Ok,"Freie Terrasse vor dem Aufstellen");  // ↳ Ein unzulässiger Grundriss wäre keine aussagekräftige Sperrprobe.
        Check(!v.PlaceBouquet(stall).Ok&&!v.CollectBouquet(seat).Ok,"Nur ein geeigneter Tisch darf Blumen aufnehmen");  // ↳ Ein Verkaufsstand ist kein Terrassentisch.
        var cash=v.F.Money;var lots=v.S.Lots.ToArray();  // ↳ Alter, Güte, Anzahl und Zahlung in allen Abbruchphasen vergleichen.
        Yes(v.Order("walk",table.Door));Until(v,()=>v.Player.Next!=null);  // ↳ Die Vorschau während eines tatsächlich begonnenen Spaziergangs aufrufen.
        CheckActions(v,seat,"vase_set");  // ↳ Auch der Rest des Spaziergangs muss nach bloßer Vorschau erhalten bleiben.
        Yes(v.Perform(seat,"vase_set"));v=Read(v);  // ↳ Erst die Auswahl ersetzt den Spaziergang durch die Abholung zu Hause.
        Check(v.S.Bouquet?.Phase==BouquetPhase.Fetching&&!v.PlaceBouquet(other).Ok&&v.TableFlowers(seat)==null,"Keine zweite Aufstellung");  // ↳ Der Strauß steht noch nicht auf dem Tisch.
        var early=Read(v);early.Cancel();early=Wait(early);  // ↳ Vor Aufnahme bleibt der fertige Strauß im Haus.
        Check(early.S.Bouquet==original&&early.S.Lots.SequenceEqual(lots)&&early.F.Money==cash,"Abbruch vor dem Abholen");  // ↳ Keine neuen Stiele, keine Zahlung.
        Until(v,()=>v.S.Bouquet?.Phase==BouquetPhase.Outbound&&v.Player.At!=v.Home.Door&&v.Player.Next!=null);v=Read(v);  // ↳ Nach dem ersten Schritt zum Tisch die beladene Wegstrecke sichern.
        CheckActions(v,seat,null);  // ↳ Ein laufender Auftrag darf keine zweite Aufstellung anbieten.
        Reject(v,x=>x.Player.Jobs[0]=x.Player.Jobs[0] with{Units=2},"Veränderte Ladungsmenge");  // ↳ Die Menge kommt aus den drei Stielen.
        Reject(v,x=>x.Player.Jobs.Clear(),"Unterwegs ohne Auftrag");  // ↳ Eine getragene Vase braucht ihren Weg.
        var late=Read(v);late.Cancel();late.Cancel();late=Read(late);  // ↳ Die aufgenommene Ware bleibt auch nach zweimaligem Stopp reserviert.
        Check(late.S.Bouquet?.Phase==BouquetPhase.Returning&&late.FreeForSale(Flower,1)==2&&late.BouquetOffer(stall)==null,"Rücktransport nach Abbruch");  // ↳ Sperre bis zur Ankunft am Haus aufrechterhalten.
        late=Wait(late);  // ↳ Der Gang zum Haus darf den Strauß nicht auflösen.
        Check(late.S.Bouquet==original&&late.Player.At==late.Home.Door&&late.S.Lots.SequenceEqual(lots)&&late.F.Money==cash,"Abgebrochener Hinweg");  // ↳ Kein Nebenverdienst und kein Materialverlust.
        v=Wait(v);  // ↳ Den ununterbrochenen Gang wirklich am Terrassentisch beenden.
        Check(v.TableFlowers(seat)==Flower&&v.TableFlowers(other)==null&&v.S.Bouquet==original with{Phase=BouquetPhase.Vase,Terrace=seat},"Standort der Vase nach Laden");  // ↳ Nur der gewählte Tisch zeigt die Blumen.
        VasePlace(Read(v),seat);  // ↳ Dieselbe Tischbelegung in einer getrennten Kopie verschieben.
        FreeTable(Read(v),seat);  // ↳ Dieselbe Ausgangsware auf einer unabhängigen Hofkopie.
        CheckActions(v,seat,"vase_collect");CheckActions(v,other,null);  // ↳ Die zweite Terrasse bietet keine fremde Abholung an.
        Check(!v.CollectBouquet(other).Ok&&!v.UntieBouquet(v.S.Bouquet!).Ok&&!v.SellBouquet(original,offer).Ok&&v.BouquetOffer(stall)==null,"Einziger Ausgang über den Tisch");  // ↳ Auch das vor dem Aufstellen berechnete Angebot ablehnen.
        Check(!v.BuildSite(move,seat).Ok&&!v.BuildSite(turn,seat).Ok&&!v.CanRemoveSite(seat).Ok&&!v.Dismantle(seat).Ok&&v.CanRemoveSite(other).Ok,"Nur die belegte Terrasse sperren");  // ↳ Drehen, Versetzen und Abbau am ruhenden Hof abweisen.
        Check(v.S.Lots.SequenceEqual(lots)&&v.F.Money==cash&&v.FreeForSale(Flower,1)==2,"Gleicher Bestand und gleiche Haltbarkeit am Tisch");  // ↳ Keinen zweiten Warenbestand für die Vase erzeugen.
        Reject(v,x=>x.S.Bouquet=x.S.Bouquet! with{Terrace=stall},"Stand statt Terrasse");  // ↳ Ein Verkaufsstand darf die Vase auch nach dem Laden nicht tragen.
        Reject(v,x=>x.S.Bouquet=x.S.Bouquet! with{Terrace=0},"Fehlende Tischbindung");  // ↳ Eine Vase ohne Terrasse gilt nicht als Hausbestand.
        Reject(v,x=>x.S.Bouquet=x.S.Bouquet! with{C=0},"Erfundener Teilverderb am Bindetag");  // ↳ Erst beim nächsten Tagesabschluss kann ein Stiel verwelken.
        Reject(v,x=>x.S.Bouquet=x.S.Bouquet! with{B=original.A},"Doppelt verwendeter alter Stiel");  // ↳ Der einzelne alte Stiel darf nicht zweimal reserviert sein.
        Pause(Read(v),seat);FreeStems(Read(v),seat);  // ↳ Bestehende Handgriffe parallel zur Tischbelegung prüfen.
        Spoil(Read(v),seat,false);Spoil(Read(v),seat,true);  // ↳ Teilverderb in Ruhe und in Bewegung getrennt ausführen.
        HomeSale(Read(v),seat,stall,original);  // ↳ Für den Verkauf dieselbe Vase ohne Zeitwechsel zurückholen.
        DealAtDusk();  // ↳ Freie und gebundene Stiele bei derselben Vertragsabholung auseinanderhalten.
        Console.WriteLine("OK TERRASSENVASE · gedrehter Tisch, zwei frische und ein älterer Stiel, Vorschau im Gehen, vier Wegphasen geladen, Abbruch, Tisch gesperrt, Sitzpause, Mira verkauft freie Stiele, Vertrag mit und ohne Deckung, Teilverderb am Tisch und auf dem Rückweg, vollständiger Verkauf erst nach Rückkehr");  // ↳ Alle Abzweigungen derselben Hofprobe ausweisen.
    }  // ↳ Ende der Vasenprobe.
}  // ↳ Ende der Prüfklasse.
