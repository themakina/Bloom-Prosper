using Tal;  // ↳ Importiert Tal

public static partial class LogisticsTests  // ↳ Definiert die Klasse LogisticsTests
{  // ↳ Beginn von LogisticsTests
    static void SaleAcrossBeds(){  // ↳ Zwei echte Ernten und eine Charge ohne Beetherkunft bis zur Übergabe verfolgen.
        var v=Valley.Create(263);  // ↳ Gleicher Hof wie bei der Probe zum ersten Verkauf.
        Cell[] beds=[new(0,0),new(3,0)];  // ↳ Zwei getrennte Anbauflächen mit derselben Kultur.
        foreach(var at in beds){  // ↳ Beide Ernten über die üblichen Arbeitsschritte gewinnen.
            Work(v,v.Order("hoe",at));  // ↳ Eigenes Beet anlegen.
            Work(v,v.Order("sow",at,"radish"));  // ↳ Dieselbe Kultur in beiden Beeten säen.
            Work(v,v.Order("water",at));  // ↳ Gleiche Versorgung sicherstellen.
        }  // ↳ Ende der Vorbereitung.
        int bed=v.At(beds[1])!.Id;  // ↳ Vom zweiten Beet aus wird später der Handel geöffnet.
        Check(v.SaleFromBed(bed)==("radish",-1),"Noch keine Ernte für das ausgewählte Beet");  // ↳ Ungeerntete Ware darf kein Angebot ergeben.
        Yes(v.Finish());Yes(v.Finish());  // ↳ Bis zur Erntereife warten.
        foreach(var at in beds)Work(v,v.Order("harvest",at));  // ↳ Beide Ernten ins Haus bringen.
        var first=v.S.Lots.Single(l=>l.Source==v.At(beds[0])!.Id);  // ↳ Die erste Ernte ist dem anderen Beet zugeordnet.
        var second=v.S.Lots.Single(l=>l.Source==bed);  // ↳ Die zweite Ernte ist die betrachtete Fläche.
        Check(first.Q==second.Q&&first.N==1&&second.N==1,"Vergleichbare Ernten");  // ↳ Nur gleiche Güten dürfen zusammen angeboten werden.
        int q=first.Q,id=v.F.Next++;  // ↳ Eine zusätzliche Altcharge mit derselben Güte einspielen.
        v.F.Bag[first.K][q]+=4;  // ↳ Die physische Menge muss der Summe der Chargen entsprechen.
        v.S.Lots.Add(new(id,first.K,q,2,first.Day,first.Until));  // ↳ Zwei unbekannte Stücke für eine Teillieferung.
        int other=v.F.Next++;  // ↳ Ein weiteres Los getrennt prüfen.
        v.S.Lots.Add(new(other,first.K,q,2,first.Day,first.Until));  // ↳ Auch dieser Posten hat keinen Herkunftsnachweis.
        Yes(v.CommitReview(v.PlanReview(other,1)));  // ↳ Ein Stück der Altcharge sperren.
        v=Reload(v);  // ↳ Sperre und Herkunft nach dem Laden prüfen.
        Check(v.SaleFromBed(bed)==(first.K,q)&&v.FreeForSale(first.K,q)==5&&v.S.Lots.Sum(v.FreeForSale)==5,"Hausauswahl aus zwei Beeten und Teilfreigabe");  // ↳ Die Beetwahl grenzt nur die Ware und Güte ein.
        Check(!v.InspectLot(v.FindLot(id)!,new(0,0,true)).Traced,"Altcharge ohne Beleg");  // ↳ Das Öffnen des Handels erzeugt keinen Herkunftsnachweis.
        var sale=v.Offer(v.Market.Id,first.K,q,3)!;  // ↳ Beide bekannten Ernten und ein Stück aus dem unbekannten Posten wählen.
        Yes(v.Ship(sale));  // ↳ Erst dieser Schritt reserviert die Menge.
        Until(v,()=>v.Player.Next!=null&&v.Player.Jobs[0].Tool=="sell");  // ↳ Auf dem tatsächlichen Weg zum Markt speichern.
        v=Reload(v);  // ↳ Die Teilmenge bleibt auch im geladenen Stand gebunden.
        Check(v.Player.Dispatch!.SequenceEqual(new[]{first.Id,second.Id,id})&&v.FreeForSale(first.K,q)==2,"Ladung oder freie Restmenge geändert");  // ↳ Gesperrte und unterwegs befindliche Stücke ausnehmen.
        Until(v,()=>!v.Busy);  // ↳ Die Übergabe abwarten.
        v=Reload(v);  // ↳ Die Herkunft nach dem Abgang am Beleg kontrollieren.
        var parts=v.Ledger.Receipts.Single().Goods;  // ↳ Ein gemeinsamer Verkauf mit drei Teilposten.
        Check(parts.Length==3&&parts.All(p=>p.N==1)&&parts.Single(p=>p.Lot==first.Id).Source==first.Source&&  // ↳ Der erste Posten stammt vom anderen Beet.
            parts.Single(p=>p.Lot==second.Id).Source==bed&&parts.Single(p=>p.Lot==id).Source==0,"Falscher Ursprung im Verkaufsbeleg");  // ↳ Der unbekannte Anteil erhält keine Beetherkunft.
        Check(v.SaleFromBed(bed)==(first.K,q)&&v.S.Lots.All(l=>l.Source==0)&&v.Stock==3&&v.FreeForSale(first.K,q)==2&&  // ↳ Die Vorfrucht findet nur die passende Warengruppe, auch wenn am Haus keine Beetherkunft mehr belegt ist.
            v.S.Lots.Single(l=>l.HeldSince>0).N==1,"Altware bleibt ohne Zuordnung zum geräumten Beet");  // ↳ Die gesperrte Menge darf nicht erneut angeboten werden.
        Yes(v.Refresh("snack"));  // ↳ Ein vorgemerkter Imbiss bindet diese Güte.
        Check(v.FreeForSale(first.K,q)==0&&v.S.Lots.Sum(v.FreeForSale)==0,"Imbiss trotz Vormerkung verkäuflich");  // ↳ Einzelanzeige und Hausvorrat berücksichtigen denselben Vorbehalt.
        Console.WriteLine("OK BEETVERKAUF · 2 Beete, 4 ohne Beleg, 1 gesperrt, 3 unterwegs, 2 frei · Beleg nach Laden ohne erfundene Herkunft");  // ↳ Kennzeichnet die vollständige Probe.
    }  // ↳ Ende der Verkaufsprobe.
    static void WheelConflicts(){  // ↳ Prüft die einzige Schubkarre bei Einkauf, Dorfrunde und Personalernte.
        var farm=Valley.Create(263);  // ↳ Für alle Reihenfolgen denselben Hof aufbauen.
        farm.F.Money=300;  // ↳ Fahrzeug, Saat und Dienst finanzieren.
        Yes(farm.BuyBarrow());  // ↳ Die Karre regulär erwerben.
        Cell at=new(0,0);  // ↳ Ein Beet mit genau einer Ernte vorsehen.
        Work(farm,farm.Order("hoe",at));  // ↳ Den Boden vorbereiten.
        Work(farm,farm.Order("sow",at,"radish"));  // ↳ Die spätere Personalernte säen.
        var bed=farm.F.Tiles.Single();  // ↳ Den Auftrag an dieses Beet binden.
        bed.Age=bed.Definition.Days;bed.Soil.Moisture=100;  // ↳ Die Ernte sofort ermöglichen.
        Yes(farm.Engage("enno",Contract.Aushilfe));  // ↳ Eine für die Karre qualifizierte Aushilfe anstellen.
        Yes(farm.SetDuties("enno",farm.Employee("enno")!.Duties,false));  // ↳ Die Auftragsfolge manuell bestimmen.
        Yes(farm.BookShift("enno",farm.F.Day,300,180));  // ↳ Zeit für beide Wege einplanen.
        farm.F.Minutes=farm.Employee("enno")!.Booked!.Start+1;farm.Advance(1);  // ↳ Den Dienst antreten lassen.
        const int large=Valley.HandLimit+1;  // ↳ Genau ein Stück mehr als eine Handladung prüfen.
        FarmFixtures.Stock(farm,"carrot",large);  // ↳ Die Verkaufsware getrennt von der Ernte bereitstellen.
        foreach(bool shop in new[]{true,false})  // ↳ Einkauf und Haustürlieferung getrennt prüfen.
        foreach(bool harvestFirst in new[]{true,false}){  // ↳ Den Vorrang jeweils umkehren.
            var v=Reload(farm);  // ↳ Ohne Altaufträge beginnen.
            Worker Enno()=>v.Employee("enno")!;  // ↳ Nach jedem Laden die aktuelle Person abfragen.
            int units=harvestFirst?Valley.HandLimit:large;  // ↳ Die erwartete Ladung unabhängig bestimmen.
            int seeds=v.InStore("pea");  // ↳ Bereits vorhandene Saat abgrenzen.
            var plan=v.PlanFreight(new(0,Valley.Village,large));  // ↳ Eine vollständige Tour vor der Vergabe planen.
            Check(plan.Count==large,"Große Dorfrunde fehlt");  // ↳ Eine von vornherein kleine Lieferung ausschließen.
            if(shop)Yes(v.Checkout(v.QuoteBasket([new("pea",large)])));  // ↳ Nur die Bestellung bezahlen.
            decimal cash=v.F.Money;  // ↳ Eine zweite Abbuchung erkennen.
            void Harvest(){  // ↳ Den Vorrang beim Ernteauftrag prüfen.
                Yes(v.AssignStaff("enno","harvest",bed.Id));  // ↳ Die freie Transportart wählen lassen.
                Check(Enno().Wheel==harvestFirst,"Karre bei Ernte falsch vergeben");  // ↳ Eine Doppelvergabe sofort erkennen.
            }  // ↳ Ende der Auftragsvergabe.
            if(harvestFirst){  // ↳ Die Karre bereits beladen lassen.
                Harvest();Until(v,()=>Enno().Load is {Count:1});  // ↳ Die erste Ernte abwarten.
                v=Reload(v);  // ↳ Mit der beladenen Karre fortsetzen.
                Check(v.LoadLimit==Valley.HandLimit&&Enno().Wheel,"Karre beim Laden freigegeben");  // ↳ Die eigene Handgrenze prüfen.
            }  // ↳ Ende des Vorrangs für die Ernte.
            if(shop)Yes(v.CollectGoods(repeat:false));  // ↳ Die erste Abholung einzeln verfolgen.
            else{  // ↳ Die Tour mit der verfügbaren Kapazität starten.
                if(harvestFirst){  // ↳ Eine veraltete Vorschau darf die Karre nicht erneut vergeben.
                    var before=ValleyStore.Encode(v);  // ↳ Alle Bestände und Vormerkungen sichern.
                    Check(!v.Send(plan).Ok&&before.SequenceEqual(ValleyStore.Encode(v)),"Veraltete Tour verändert Hof");  // ↳ Die Ablehnung muss folgenlos bleiben.
                    plan=v.PlanFreight(new(0,Valley.Village,units));  // ↳ Nur die Handladung neu planen.
                }  // ↳ Ende der Neuplanung.
                Yes(v.Send(plan));  // ↳ Die Dorfrunde freigeben.
            }  // ↳ Ende der eigenen Auftragsvergabe.
            v=Reload(v);  // ↳ Bereits vor dem Beladen die Reservierung sichern.
            Until(v,()=>shop?v.PendingPurchase?.OnBoard>0:v.Trip?.Loaded==true);  // ↳ Die eigene Ladung abwarten.
            if(!harvestFirst)Harvest();  // ↳ Während der eigenen Fahrt die Ernte anfordern.
            v=Reload(v);  // ↳ Die beladene Fahrt wiederaufnehmen.
            Check(shop?v.PendingPurchase?.OnBoard==units&&v.InStore("pea")==seeds:v.Trip?.Units==units,"Falsche Ladung");  // ↳ Vorzeitige Einlagerung oder Lieferung ausschließen.
            if(!harvestFirst)Corrupt(v,w=>w.Employee("enno")!.Wheel=true);  // ↳ Ein manipuliertes Doppelrecht muss scheitern.
            Until(v,()=>!v.Busy&&Enno().Load==null&&Enno().Body.Jobs.Count==0);  // ↳ Beide Aufträge abschließen.
            v=Reload(v);  // ↳ Freigabe und Restbestände prüfen.
            Check(v.WheelHolder==null&&v.LoadLimit==Valley.BarrowLimit&&v.S.Lots.Where(l=>l.K=="radish"&&l.Source==bed.Id).Sum(v.FreeForSale)==1,"Ernte oder Karre fehlt");  // ↳ Die Ernte genau einmal freigeben.
            if(shop&&harvestFirst){  // ↳ Das letzte Saatpaket bleibt zur Abholung bereit.
                Check(v.PendingPurchase?.Delivered==units&&v.InStore("pea")==seeds+units,"Teilabholung fehlt");  // ↳ Den offenen Rest vor der zweiten Fahrt kontrollieren.
                Work(v,v.CollectGoods());  // ↳ Den Rest ausdrücklich anfordern.
            }  // ↳ Ende der Restabholung.
            Check(shop?v.PendingPurchase==null&&v.InStore("pea")==seeds+large&&v.F.Money==cash:  // ↳ Die gesamte Bestellung nur einmal bezahlen.
                v.Trip==null&&v.Stock==large-units+1&&v.F.Money==cash+plan.Value,"Falsche Endabrechnung");  // ↳ Verkaufserlös und verbleibende Ware abgleichen.
        }  // ↳ Ende der vier Auftragsfolgen.
        Console.WriteLine("OK FAHRZEUGKONFLIKTE · Einkauf und Dorfrunde vor und nach Ernte · Spielstand mit Ladung fortgesetzt · Doppelvergabe abgewiesen");  // ↳ Die vier Fälle gemeinsam bestätigen.
    }  // ↳ Ende der Fahrzeugprüfung.
    public static void LotChecks(){  // ↳ Definiert die Aktion LotChecks
        WheelConflicts();  // ↳ Den Fahrzeugvorrang mit beiden Transportarten prüfen.
        SaleAcrossBeds();  // ↳ Startet die Prüfung des Übergangs vom Beet in den Handel.
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        int a=Supply(v,"apple",5,"sort.discovery");  // ↳ Initialisiert a mit Supply(v,"apple",5,"sort.discovery")
        var old=v.S.Lots.Single();  // ↳ Initialisiert old mit den eindeutigen Treffer aus v.S.Lots
        var proposal=v.PlanReview(a,2)!;  // ↳ Initialisiert proposal mit v.PlanReview(a,2)!
        Check(!proposal.Line.Traced&&proposal.Line.Meets&&proposal.Line.Fresh==100,"Beleg fehlt, Frische stimmt");  // ↳ Prüft „Beleg fehlt, Frische stimmt“
        Check(!v.SaveStandard(new(1,31)).Ok&&!v.SaveStandard(new(3,10)).Ok,"unzulässige Prüfgrenzen");  // ↳ Prüft „unzulässige Prüfgrenzen“
        Yes(v.SaveStandard(new(1,1,true)));  // ↳ Ruft Yes auf
        Check(!v.CommitReview(proposal).Ok&&v.PlanReview(a,0)==null&&v.PlanReview(a,6)==null,"veraltete oder ungültige Auswahl");  // ↳ Prüft „veraltete oder ungültige Auswahl“
        var bytes=ValleyStore.Encode(v);  // ↳ Initialisiert bytes mit ValleyStore.Encode(v)
        proposal=v.PlanReview(a,2)!;  // ↳ Setzt proposal auf v.PlanReview(a,2)!
        Check(!proposal.Line.Meets&&proposal.Line.Findings.Contains("Herkunft")&&bytes.SequenceEqual(ValleyStore.Encode(v)),"Vorschau unverbindlich");  // ↳ Prüft „Vorschau unverbindlich“
        Yes(v.CommitReview(proposal));  // ↳ Ruft Yes auf
        Check(!v.CommitReview(proposal).Ok&&v.AvailableStock("apple",1)==3&&v.Stock==5,"Sperrung ohne Doppelbuchung");  // ↳ Prüft „Sperrung ohne Doppelbuchung“
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        var held=v.S.Lots.Single(l=>l.HeldSince>0);  // ↳ Initialisiert held mit den eindeutigen Treffer aus v.S.Lots
        Check(v.InspectLot(held,v.Standard).Hold&&!v.InspectLot(v.S.Lots.Single(l=>l.HeldSince==0),v.Standard).Hold,"Anzeige nach Teilung");  // ↳ Prüft „Anzeige nach Teilung“
        Check(held.Origin==a&&held.Cultivar==old.Cultivar&&held.Until==old.Until&&held.Q==old.Q&&held.N==2,"Herkunft und Haltbarkeit beim Teilen");  // ↳ Prüft „Herkunft und Haltbarkeit beim Teilen“
        Corrupt(v,w=>w.S.Lots[1]=held with{HeldSince=0});  // ↳ Ruft Corrupt auf
        Corrupt(v,w=>w.S.Inspections=w.S.Inspections! with{Standard=new(-1)});  // ↳ Ruft Corrupt auf
        Check(!v.PlanFreight(new(0,-1,6,Lot:held.Id)).CanStart,"keine gesperrte Lieferung");  // ↳ Prüft „keine gesperrte Lieferung“
        var sale=v.Offer(v.Market.Id,"apple",1,5)!;  // ↳ Initialisiert sale mit v.Offer(v.Market.Id,"apple",1,5)!
        Check(sale.Units==3,"nur freie Ware anbieten");  // ↳ Prüft „nur freie Ware anbieten“
        Yes(v.Ship(sale));  // ↳ Ruft Yes mit v.Ship(sale) auf
        Check(!v.CommitReview(v.PlanReview(a,1)).Ok,"keine Sperre im Verkauf");  // ↳ Prüft „keine Sperre im Verkauf“
        Corrupt(v,w=>w.S.Lots[0]=w.S.Lots[0] with{HeldSince=w.F.Day});  // ↳ Ruft Corrupt auf
        Until(v,()=>!v.Busy);  // ↳ Ruft Until auf
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Check(v.Stock==2&&v.Snack()==null&&v.Offer(v.Market.Id,"apple",1,1)==null,"gesperrte Restware weder verkäuflich noch essbar");  // ↳ Prüft „gesperrte Restware weder verkäuflich noch essbar“
        Yes(v.CommitReview(v.PlanReview(held.Id,1)));  // ↳ Ruft Yes auf
        Check(v.AvailableStock("apple",1)==1&&v.S.Lots.All(l=>l.Origin==a&&l.Until==old.Until),"Teilfreigabe");  // ↳ Prüft „Teilfreigabe“
        while(v.F.Day<=old.Until)Yes(v.Finish());  // ↳ Wiederholt den Block, solange v.F.Day<=old.Until
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Check(v.Stock==0&&v.S.Spoiled==2&&v.Ledger.Lost==2,"kein Einfrieren der Haltbarkeit");  // ↳ Prüft „kein Einfrieren der Haltbarkeit“
        Console.WriteLine("OK Chargenprüfung · 5 Äpfel, 2 gesperrt, 3 verkauft, 1 teilfreigegeben, 2 fällige Stück verloren · Beleg und Gegenprüfung");  // ↳ Gibt "OK Chargenprüfung · 5 Äpfel, 2… aus

        v=Valley.Create(263);v.F.Money=500;  // ↳ Setzt v auf Valley.Create(263)
        int shed=Build(v,new(4,3));a=Supply(v,"apple",4,"sort.grieve");  // ↳ Initialisiert shed mit Build(v,new(4,3))
        int b=Supply(v,"radish");  // ↳ Initialisiert b mit Supply(v,"radish")
        Yes(v.SaveStandard(new(2,1,true)));  // ↳ Ruft Yes auf
        var bulk=v.ReviewExceptions();  // ↳ Initialisiert bulk mit v.ReviewExceptions()
        Check(bulk.Length==2&&!v.HoldExceptions(bulk.Take(1).ToArray()).Ok,"unvollständige Sammelprüfung");  // ↳ Prüft „unvollständige Sammelprüfung“
        var tour=v.PlanFreight(new(0,shed,3,Lot:a));  // ↳ Initialisiert tour mit v.PlanFreight(new(0,shed,3,Lot:a))
        Yes(v.Send(tour));  // ↳ Ruft Yes mit v.Send(tour) auf
        Check(!v.HoldExceptions(bulk).Ok&&v.S.Lots.All(l=>l.HeldSince==0)&&!v.CommitReview(v.PlanReview(a,1)).Ok,"Reservierung gewinnt, kein Teilvollzug");  // ↳ Prüft „Reservierung gewinnt, kein Teilvollzug“
        Corrupt(v,w=>{  // ↳ Ruft Corrupt auf
            w.S.Lots[0]=w.S.Lots[0] with{HeldSince=w.F.Day};  // ↳ Setzt w.S.Lots[0] auf eine Kopie von w.S.Lots[0] mit angepassten Werten
        });  // ↳ Ende von anonyme Funktion
        Until(v,()=>!v.Busy);v=Reload(v);  // ↳ Ruft Until auf
        Check(v.FreeForSale("apple",1)==1&&v.S.Lots.Sum(v.FreeForSale)==2,"Kühlware zählt zum freien Hausbestand");  // ↳ Drei umgelagerte Äpfel bleiben der Kühlzelle vorbehalten.
        var again=v.ReviewExceptions();  // ↳ Initialisiert again mit v.ReviewExceptions()
        Check(again.Length==3,"Umlagerung und Kühlraum");  // ↳ Prüft „Umlagerung und Kühlraum“
        Yes(v.HoldExceptions(again));  // ↳ Ruft Yes auf
        Check(v.Stock==5&&v.ReviewExceptions().Length==0&&v.AvailableStock("radish",1)==0,"Sammelsperre");  // ↳ Prüft „Sammelsperre“
        var cold=v.S.Lots.Single(l=>l.Store==shed);  // ↳ Initialisiert cold mit den eindeutigen Treffer aus v.S.Lots
        Check(!v.PlanFreight(new(shed,0,2)).CanStart&&v.Stored(shed)==3,"Stellplätze trotz Sperre");  // ↳ Prüft „Stellplätze trotz Sperre“
        for(int i=0;i<2;i++)Yes(v.Finish());  // ↳ Wiederholt den Schritt, solange i<2
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Check(v.FindLot(cold.Id)!.Until>cold.Until&&v.Stored(shed)==3,"Kühlkette läuft weiter");  // ↳ Prüft „Kühlkette läuft weiter“
        Yes(v.CommitReview(v.PlanReview(cold.Id,2)));  // ↳ Ruft Yes auf
        Check(v.PlanFreight(new(shed,0,3)).Count==2,"Teilfreigabe gekühlter Ware");  // ↳ Prüft „Teilfreigabe gekühlter Ware“
        Console.WriteLine("OK Prüflos · Sammelsperre mit Nachprüfung, Kühlung, Lagerkapazität, Fristen, Transport und Teilfreigabe");  // ↳ Gibt "OK Prüflos · Sammelsperre mit… aus

        v=Valley.Create(263);v.F.Money=500;  // ↳ Setzt v auf Valley.Create(263)
        Yes(v.Build("kitchen",new(4,3)));int k=v.S.Workshops.Single().Id;  // ↳ Ruft Yes auf
        Yes(v.BuyPacks("pack.weit",1));a=Supply(v,"apple",2,"sort.discovery");  // ↳ Ruft Yes auf
        Yes(v.CommitReview(v.PlanReview(a,1)));  // ↳ Ruft Yes auf
        Check(!v.Prepare(k,"apfelmus",1).Ok,"keine gesperrte Zutat");  // ↳ Prüft „keine gesperrte Zutat“
        int free=v.S.Lots.Single(l=>l.HeldSince!=0).Id;  // ↳ Initialisiert free mit v.S.Lots.Single(l=>l.HeldSince!=0).Id
        Yes(v.CommitReview(v.PlanReview(free,1)));  // ↳ Ruft Yes auf
        Yes(v.Prepare(k,"apfelmus",1));  // ↳ Die Küchenarbeit belegt diese Güte bis zum Abschluss.
        Check(v.FreeForSale("apple",1)==0&&v.S.Lots.Sum(v.FreeForSale)==0&&v.Offer(v.Market.Id,"apple",1,1)==null,"Keine freie Küchenware im Handel");  // ↳ Warenanzeige und Angebot müssen dieselbe Sperre beachten.
        Check(!v.CommitReview(v.PlanReview(a,1)).Ok,"laufende Verarbeitung geschützt");  // ↳ Prüft „laufende Verarbeitung geschützt“
        Until(v,()=>!v.Busy);  // ↳ Ruft Until auf
        Yes(v.Finish());Work(v,v.FetchJar(k,v.F.Kitchen.Single().Id));  // ↳ Ruft Yes mit v.Finish() auf
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        var product=v.S.Lots.Single();  // ↳ Initialisiert product mit den eindeutigen Treffer aus v.S.Lots
        Check(product.Cultivar=="sort.discovery"&&product.Inputs!.Sum(x=>x.N)==2&&product.Inputs!.All(x=>x.Lot==a),"durchgehender Ursprung");  // ↳ Prüft „durchgehender Ursprung“
        Check(!v.InspectLot(product,new(0,0,true)).Meets,"kein Herkunftsnachweis durch Verarbeitung");  // ↳ Prüft „kein Herkunftsnachweis durch Verarbeitung“
        for(int i=0;i<40;i++)Yes(v.CommitReview(v.PlanReview(product.Id,1)));  // ↳ Wiederholt den Schritt, solange i<40
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Check(v.S.Inspections!.Recent.Length==32&&v.S.Lots.Single().HeldSince==0,"begrenztes Protokoll");  // ↳ Prüft „begrenztes Protokoll“
        Console.WriteLine("OK Prüfplan · Rohware, Teilung, Reservierung, Apfelmus, Prüfung unvollständiger Herkunft und begrenztes Protokoll");  // ↳ Gibt "OK Prüfplan · Rohware, Teilung,… aus
    }  // ↳ Ende von LotChecks
}  // ↳ Ende von LogisticsTests
