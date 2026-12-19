using Bloom;  // ↳ Verwendet dieselbe Centrechnung wie der Verkauf.
using Tal;  // ↳ Alle Aufträge laufen im Spielkern.
using static Tal.FarmFixtures;  // ↳ Übernimmt die vorhandenen Chargen- und Ladeproben.

static class FloristryTests  // ↳ Prüft die Bindung an drei tatsächliche Stiele vom Entwurf bis zur Übergabe.
{  // ↳ Jeder Verlauf beginnt mit einer unabhängigen Kopie desselben Hofs.
    const string Flower="lavender";  // ↳ Lavendel hat als lose Ware weiterhin einen anderen Verwendungszweck.
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Strauß · "+detail);}  // ↳ Ordnet einen Fehler dem geprüften Schritt zu.
    static void Yes(Result r)=>Check(r.Ok,r.Message);  // ↳ Gibt bei einem gesperrten Auftrag den Spielgrund aus.
    static Valley Read(Valley v)=>CheckedReload(v,Check);  // ↳ Das erneute Speichern muss Byte für Byte übereinstimmen.
    static void Until(Valley v,Func<bool> done){  // ↳ Wartet nur bis zum jeweils verlangten Arbeitsschritt.
        for(int i=0;i<6000&&!done();i++)v.Advance(.05);  // ↳ Lässt Weg, Arbeitszeit und Treffen regulär verstreichen.
        Check(done(),"Arbeit unvollständig · "+v.Message);  // ↳ Ein hängen gebliebener Weg darf nicht als Erfolg gelten.
    }  // ↳ Der aktuelle Zwischenstand kann jetzt wieder geladen werden.
    static Valley FinishWork(Valley v){  // ↳ Prüft auch das Arbeitsende nach einem Neustart.
        Until(v,()=>!v.Busy&&v.Player.Next==null);return Read(v);  // ↳ Alle Bewegungen und Aufträge müssen beendet sein.
    }  // ↳ Die nächste Probe erhält den geladenen Hof.

    static void Reject(Valley v,Action<Valley> change,string reason){  // ↳ Verändert nur eine zuvor gültig geladene Kopie.
        var copy=Read(v);change(copy);  // ↳ Der echte Vergleichshof bleibt spielbar.
        try{ValleyStore.Encode(copy);}catch(InvalidDataException){return;}  // ↳ Schon das Schreiben muss den Widerspruch erkennen.
        throw new InvalidOperationException("Strauß · unzulässiger Spielstand · "+reason);  // ↳ Ein akzeptierter Widerspruch ist ein Fehler.
    }  // ↳ Andere Ausnahmen gelten nicht als bestandene Gegenprobe.

    static void MissingDispatch(Valley v,bool bound){  // ↳ Alte Einzelverkäufe hatten noch keine gespeicherten Chargennummern.
        var copy=Read(v);copy.Player.Dispatch=null;  // ↳ Verändert nur die Ladung eines nachweislich laufenden Verkaufs.
        Check(copy.Player.Jobs.First().Tool=="sell","Abholung vor Ladeprobe");  // ↳ Erst dann kommt die frühere Rekonstruktion in Betracht.
        try{  // ↳ Prüft ausdrücklich die Regeln für das Einlesen.
            var loaded=SnapshotRules.Validate(copy.S,loading:true);  // ↳ Die Schreibprüfung allein würde den Altfall nicht erreichen.
            Check(!bound&&loaded.Player.Dispatch?.Count==3,"Fehlende Straußladung nachträglich zugeteilt");  // ↳ Nur die lose Lieferung darf ihre Stiele rekonstruieren.
        }catch(InvalidDataException)when(bound){return;}  // ↳ Für gebundene Ware ist die fehlende Ladung ein Fehler.
    }  // ↳ Der ursprüngliche Spielstand bleibt unverändert.

    static void SeparateOffers(Valley v,Bouquet b,int stall){  // ↳ Am selben Stand liegen drei weitere gleichwertige Stiele.
        Stock(v,Flower,3);v=Read(v);  // ↳ Ein gewöhnlicher Verkauf wäre jetzt tatsächlich möglich.
        var tied=v.BouquetOffer(stall)!;var loose=v.Offer(stall,Flower,1,3)!;  // ↳ Beide Angebote verwenden denselben Hofweg.
        var before=ValleyStore.Encode(v);  // ↳ Falsche Zuordnung darf keine einzige Charge belegen.
        Check(tied.Price==loose.Price&&tied.Buyer==loose.Buyer&&tied!=loose,"Zweck trotz gleicher Standpreise unterscheidbar");  // ↳ Der Preis allein identifiziert keinen Strauß.
        Check(!v.Ship(tied).Ok&&!v.SellBouquet(b,loose).Ok&&before.SequenceEqual(ValleyStore.Encode(v)),"Lose und gebundene Zusage vertauscht");  // ↳ Beide Umwege werden abgewiesen.
        Yes(v.Ship(loose));v=FinishWork(Read(v));  // ↳ Der reguläre Verkauf der freien Stiele bleibt möglich.
        Check(v.S.Bouquet==b&&v.Stock==3&&v.FreeForSale(Flower,1)==0&&v.Pantry(loose.Buyer)==3,"Nur freie Stiele verkauft");  // ↳ Der Strauß bleibt für später reserviert.
    }  // ↳ Getrennte Verwendungszwecke bei gleichem Erlös.

    static void Overnight(){  // ↳ Eine echte Nacht muss den vereinbarten Preis schützen.
        var v=Valley.Create(263);v.F.Money=300;Yes(v.Build("stand",new(0,5)));  // ↳ Die frischen Stiele überstehen die Nacht.
        const string k="sunflower";Stock(v,k,3);  // ↳ Prüft zugleich die zweite zugelassene Schnittblume.
        Yes(v.TieBouquet(v.PlanBouquet(k,1,out _)!));v=FinishWork(v);  // ↳ Schließt das Binden vor dem Tageswechsel ab.
        int stand=v.S.Sites.Single(s=>s.Kind=="stand").Id;  // ↳ Ermittelt den Verkaufsort des gebundenen Straußes.
        var offer=v.BouquetOffer(stand)!;decimal basis=v.Game.Value(k,1,3);  // ↳ Merkt den vereinbarten Grundbetrag ohne Prämie.
        v.F.Minutes=1439;Yes(v.SellBouquet(v.S.Bouquet!,offer));v.Advance(1/Valley.ClockRate);  // ↳ Die Abholung dauert bis in den nächsten Tag.
        v=Read(v);decimal cash=v.F.Money;  // ↳ Die Tagesabrechnung geht dem späteren Erlös voraus.
        Check(v.F.Day==2&&v.Player.Jobs.Single(j=>j.Tool=="sell").Agreed==basis,"Echter Festpreis nach Mitternacht");  // ↳ Der Preis gilt nur nach einer tatsächlich durchlaufenen Nacht.
        Reject(v,x=>{  // ↳ Auch ein beidseitiges Löschen der Preisbindung ist ungültig.
            var jobs=x.Player.Jobs;int index=jobs.FindIndex(j=>j.Tool=="sell");  // ↳ Die Abholung kann noch vor dem Verkauf stehen.
            var meeting=x.S.People[offer.Buyer].Jobs;  // ↳ Der Käufer muss auf denselben vereinbarten Preis warten.
            jobs[index]=jobs[index] with{Agreed=0};meeting[0]=meeting[0] with{Agreed=0};  // ↳ Entfernt den Altpreis auf beiden Seiten.
        },"Festpreis über Nacht gelöscht");  // ↳ Eine gestern abgesandte Lieferung darf keinen neuen Tagespreis verwenden.
        v=FinishWork(v);  // ↳ Führt die Zusage zum ursprünglichen Preis aus.
        Check(v.F.Money==cash+offer.Price&&v.Stock==0&&v.S.Bouquet==null&&v.Pantry(offer.Buyer)==0,"Sonnenblumen zum Vortagspreis");  // ↳ Die Prämie kommt genau einmal hinzu.
    }  // ↳ Ein gültiger Altpreis bleibt trotz Manipulationsschutz möglich.

    static Valley Bind(){  // ↳ Zwei Stiele erreichen heute ihr Haltbarkeitsende, der dritte ist frisch.
        var v=Valley.Create(263);v.F.Money=300;  // ↳ Finanziert den Prüfstand und die Tage bis zum Verwelken.
        Yes(v.Build("stand",new(0,5)));Stock(v,Flower,2);  // ↳ Beide älteren Stiele haben eigene Chargennummern.
        int last=v.S.Lots[0].Until;  // ↳ Die echte Lagerfrist bestimmt den Tag der Bindung.
        while(v.F.Day<last)Yes(v.Finish());  // ↳ Nutzt die Tagesabrechnung ohne die Haltbarkeit umzuschreiben.
        var other=Read(v);Stock(other,Flower,1,2);Stock(other,"sunflower",3);  // ↳ Eine fremde Güte und eine andere Art ergänzen den Lavendel nicht.
        Check(other.PlanBouquet(Flower,1,out _)==null&&other.PlanBouquet("sunflower",1,out _)!=null,"Art und Güte getrennt");  // ↳ Die drei Sonnenblumen selbst wären geeignet.
        Stock(v,Flower,1);v=Read(v);  // ↳ Erst dieser Stiel vervollständigt den Strauß.
        var lots=v.S.Lots.OrderBy(l=>l.Until).ThenBy(l=>l.Id).ToArray();  // ↳ Kontrolliert die Reihenfolge unabhängig vom Entwurf.
        var before=ValleyStore.Encode(v);  // ↳ Der Entwurf darf keinen Stiel belegen.
        var plan=v.PlanBouquet(Flower,1,out var reason)??throw new InvalidOperationException(reason);  // ↳ Verwendet die Auswahl des Hofs.
        Check(lots.Length==3&&lots[1].Until==v.F.Day&&lots[2].Day==v.F.Day&&plan.Stems().SequenceEqual(lots.Select(l=>l.Id)),"Zwei alte und ein frischer Stiel");  // ↳ Die jüngere Charge bleibt erkennbar.
        Check(!v.TieBouquet(plan with{C=plan.A}).Ok&&before.SequenceEqual(ValleyStore.Encode(v)),"Doppelter Stiel im Entwurf");  // ↳ Ein Stück darf keine zwei Plätze belegen.
        Cell[] meadow=[new(-2,0),new(0,0)];  // ↳ Zwei freie Wiesenbeete in derselben Reihe.
        var control=Read(v);Yes(control.PrepareBeds(meadow,PlotStyle.Marks));  // ↳ Ohne Bindearbeit lässt sich die Fläche bestellen.
        Check(control.Player.Jobs.Count==2,"Beide Wiesenbeete frei");  // ↳ Eine belegte Fläche wäre keine aussagekräftige Gegenprobe.
        Yes(v.TieBouquet(plan));v=Read(v);  // ↳ Lädt die noch nicht abgeschlossene Bindung.
        Check(v.S.Bouquet==plan&&!v.TieBouquet(plan).Ok&&v.FreeForSale(Flower,1)==0&&!v.UntieBouquet(plan).Ok,"Bindung nur einmal");  // ↳ Ein zweiter Klick bewirkt keine weitere Vormerkung.
        var binding=ValleyStore.Encode(v);  // ↳ Erfasst den einzelnen laufenden Bindeauftrag samt Lager.
        Check(!v.PrepareBeds(meadow,PlotStyle.Marks).Ok&&binding.SequenceEqual(ValleyStore.Encode(v)),"Keine Beetaufträge beim Binden");  // ↳ Dieselbe freie Wiese darf die Warteschlange jetzt nicht verändern.
        var stopped=Read(v);stopped.Cancel();stopped=FinishWork(stopped);  // ↳ Bricht den Auftrag vor dem Binden ab.
        Check(stopped.S.Bouquet==null&&stopped.FreeForSale(Flower,1)==3&&stopped.S.Lots.SequenceEqual(lots),"Storno der Bindung");  // ↳ Die Lagerfristen bleiben unverändert.
        Until(v,()=>v.Player.Work>0);v=Read(v);  // ↳ Ein angefangener Bindevorgang bleibt mit seiner Arbeitszeit erhalten.
        v=FinishWork(v);  // ↳ Schließt den anderen Verlauf regulär ab.
        Check(v.S.Bouquet==plan with{Phase=BouquetPhase.Bound}&&v.Stock==3&&v.FreeForSale(Flower,1)==0,"Gebunden und vollständig im Lager");  // ↳ Der Strauß ist kein zusätzlicher Lagerposten.
        Check(v.Offer(v.Market.Id,Flower,1,1)==null&&v.PlanBouquet(Flower,1,out _)==null,"Keine zweite Verwendung");  // ↳ Auch ein normaler Marktauftrag bleibt gesperrt.
        return v;  // ↳ Alle weiteren Abläufe verwenden die geprüfte Bindung.
    }  // ↳ Kauf, Storno und Verwelken können jetzt getrennt verglichen werden.

    static void Loose(Valley v,Bouquet b,Trade offer){  // ↳ Die Auflösung gibt nur die ursprünglich gebundenen Stiele frei.
        var lots=v.S.Lots.ToArray();Yes(v.UntieBouquet(b));v=Read(v);  // ↳ Prüft die Freigabe über Speichern und Laden.
        Check(!v.UntieBouquet(b).Ok&&!v.SellBouquet(b,offer).Ok&&v.S.Lots.SequenceEqual(lots)&&v.FreeForSale(Flower,1)==3,"Alte Zusage nach Auflösen ungültig");  // ↳ Der alte Strauß ist nicht mehr lieferbar.
        var normal=v.Offer(offer.Stall,Flower,1,3)!;  // ↳ Nutzt den bisherigen Verkauf loser Ware.
        decimal cash=v.F.Money;int pantry=v.Pantry(normal.Buyer);  // ↳ Vergleicht Kasse und Vorrat vor der Übergabe.
        Check(normal.Price==offer.Price&&normal.Buyer==offer.Buyer,"Keine zweite Standprämie");  // ↳ Die Bindung erhöht den Preis nicht.
        Yes(v.Ship(normal));Until(v,()=>v.Player.Jobs.FirstOrDefault()?.Tool=="sell");MissingDispatch(v,false);v=FinishWork(Read(v));  // ↳ Die lose Ware geht über den bisherigen Lieferweg.
        Check(v.F.Money==cash+normal.Price&&v.Stock==0&&v.Pantry(normal.Buyer)==pantry+3,"Lose Ware bleibt Haushaltsvorrat");  // ↳ Die Ausnahme für Zierblumen gilt nur für den Strauß.
    }  // ↳ Der Kontrollverkauf hat den gebundenen Vergleichshof nicht geändert.

    static void CancelSale(Valley v,Bouquet b,Trade offer,bool loaded){  // ↳ Unterscheidet den Abbruch vor und nach der Abholung.
        decimal cash=v.F.Money,wallet=v.S.People[offer.Buyer].Wallet;var lots=v.S.Lots.ToArray();  // ↳ Hält Konten und Haltbarkeit vor der Absage fest.
        v.Cancel();v=Read(v);  // ↳ Ein Abbruch allein ist noch keine Rückgabe.
        if(loaded){  // ↳ Bereits abgeholte Stiele müssen zurückgetragen werden.
            Check(v.Player.Jobs.Single().Tool=="return"&&v.Player.Dispatch!.SequenceEqual(b.Stems())&&v.FreeForSale(Flower,1)==0,"Rückweg mit Originalchargen");  // ↳ Keine vorzeitige Freigabe.
            Check(v.BouquetOffer(offer.Stall)==null&&!v.UntieBouquet(b).Ok,"Auf dem Rückweg kein neuer Verkauf");  // ↳ Schützt die Ware auch nach dem Laden.
            Until(v,()=>v.Player.At==v.Home.Door&&v.Player.Work>0);v=Read(v);  // ↳ Prüft den Entladevorgang direkt am Haus.
        }  // ↳ Vor der Abholung ist kein Transport erforderlich.
        v=FinishWork(v);  // ↳ Die ursprüngliche Bindung steht wieder zur Verfügung.
        Check(v.S.Bouquet==b&&v.Player.Dispatch==null&&v.S.Lots.SequenceEqual(lots)&&v.BouquetOffer(offer.Stall)!=null,"Gebundener Strauß wieder am Haus");  // ↳ Kein neues Erntedatum bei Rückgabe.
        Check(v.F.Money==cash&&v.S.People[offer.Buyer].Wallet==wallet&&v.SaleNotes(Flower).Count==0,"Absage ohne Umsatz");  // ↳ Beide Konten bleiben unverändert.
    }  // ↳ Auch nach dem Storno bleiben die Stiele gebunden.

    static void Expire(Valley v,bool loaded){  // ↳ Verwelken im Lager und während der Auslieferung.
        int fresh=v.S.Bouquet!.C,lost=v.S.Spoiled,day=v.F.Day;  // ↳ Nur die dritte Charge übersteht die Nacht.
        if(loaded){  // ↳ Die Rückgabe darf nur den frischen Rest umfassen.
            v.F.Minutes=1439;v.Advance(1/Valley.ClockRate);v=Read(v);  // ↳ Der echte Mitternachtswechsel beendet die Zusage.
            Check(v.Player.Jobs.Single() is {Tool:"return",Units:1}&&v.Player.Dispatch is [var id]&&id==fresh&&v.FreeForSale(Flower,1)==0,"Nur ein frischer Stiel unterwegs");  // ↳ Die abgelaufenen Stiele werden nicht ausgeliefert.
        }else Yes(v.Finish());  // ↳ Beendet den Tag mit einem gebundenen Strauß im Haus.
        v=FinishWork(v);  // ↳ Prüft die Rückkehr und die erneute Freigabe.
        Check(v.F.Day==day+1&&v.S.Bouquet==null&&v.S.Spoiled==lost+2&&v.S.Lots.Single().Id==fresh&&v.FreeForSale(Flower,1)==1&&v.SaleNotes(Flower).Count==0,"Zwei verwelkt, einer frei");  // ↳ Kein künstlicher Haltbarkeitsgewinn durch die Bindung.
    }  // ↳ Der Rest kann wieder als Einzelware gehandelt werden.

    public static void Run(){  // ↳ Verzweigt vom selben gebundenen Hof in unabhängige Gegenproben.
        var v=Bind();var b=v.S.Bouquet!;int stall=v.S.Sites.Single(s=>s.Kind=="stand").Id;  // ↳ Ermittelt den tatsächlich gebauten Stand.
        var before=ValleyStore.Encode(v);  // ↳ Schützt auch vor stillen Buchungen bei einer abgelehnten Zusage.
        var offer=v.BouquetOffer(stall)??throw new InvalidOperationException("Kein Straußangebot");  // ↳ Der Verkauf benötigt einen zahlungsfähigen Haushalt.
        decimal basis=v.Game.Value(Flower,1,3),cash=v.F.Money,wallet=v.S.People[offer.Buyer].Wallet;  // ↳ Rechnet den Tageswert unabhängig vom Angebot nach.
        Check(offer.Price==basis+Euro.Round(basis/10)&&offer.Units==3&&v.BouquetOffer(v.Market.Id)==null,"Einmaliger Hofstandaufschlag");  // ↳ Kein eigener Preisweg für den Strauß.
        Check(!v.SellBouquet(b,offer with{Price=offer.Price+.01m}).Ok&&!v.SellBouquet(b,offer with{Units=2}).Ok,"Geänderter Preis oder Menge");  // ↳ Weder ein zusätzlicher Cent noch zwei statt drei Stiele sind zulässig.
        int other=v.Buyers.First(x=>x.Id!=offer.Buyer).Id;  // ↳ Wählt einen anderen vorhandenen Haushalt.
        Check(!v.SellBouquet(b,offer with{Buyer=other}).Ok&&!v.Ship(offer).Ok&&before.SequenceEqual(ValleyStore.Encode(v)),"Anderer Käufer oder gewöhnlicher Versand");  // ↳ Kein abgelehnter Versuch darf Spuren am Hof hinterlassen.
        Reject(v,x=>x.S.Bouquet=b with{C=b.A},"Gebundener Stiel doppelt");  // ↳ Die gespeicherte Menge muss jeden einzelnen Stiel decken.
        SeparateOffers(Read(v),b,stall);  // ↳ Prüft die Zuordnung auch beim doppelten Vorrat.
        Loose(Read(v),b,offer);Expire(Read(v),false);  // ↳ Trennt die Kontrollen vom folgenden Verkauf.
        int pantry=v.Pantry(offer.Buyer),visits=v.S.People[offer.Buyer].Visits;  // ↳ Die Übergabe zählt als Besuch ohne Speisenvorrat.
        Yes(v.SellBouquet(b,offer));v=Read(v);  // ↳ Lädt die verbindliche Zusage vor der Abholung.
        Check(!v.SellBouquet(b,offer).Ok&&v.S.Bouquet?.Phase==BouquetPhase.Transit&&v.F.Money==cash&&v.S.People[offer.Buyer].Wallet==wallet,"Doppelklick ohne Zahlung");  // ↳ Beide Seiten buchen erst bei Übergabe.
        CancelSale(Read(v),b,offer,false);  // ↳ Prüft die sofortige Rücknahme der Zusage.
        Until(v,()=>v.Player.Jobs.FirstOrDefault()?.Tool=="sell"&&v.Player.At!=v.Home.Door);v=Read(v);  // ↳ Hält den tatsächlichen Transport fest.
        Check(v.Player.Dispatch!.SequenceEqual(b.Stems())&&v.FreeForSale(Flower,1)==0&&v.F.Money==cash,"Unbezahlte Originalstiele unterwegs");  // ↳ Die Reservierung darf nicht doppelt abgezogen werden.
        MissingDispatch(v,true);  // ↳ Keine Rekonstruktion für einen neuartigen Auftrag.
        Reject(v,x=>x.Player.Dispatch!.Reverse(),"Vertauschte Stiele");  // ↳ Auch bei gleicher Art und Güte gehört der Auftrag zum konkreten Strauß.
        foreach(bool both in new[]{false,true})Reject(v,x=>{  // ↳ Prüft eine einseitige und eine abgestimmte Preisänderung.
            var jobs=x.Player.Jobs;var buyer=x.S.People[offer.Buyer].Jobs;  // ↳ Nach Abholung steht der Verkauf an erster Stelle.
            jobs[0]=jobs[0] with{Agreed=basis+.01m};  // ↳ Am Bindetag kann noch kein Altpreis entstanden sein.
            if(both)buyer[0]=buyer[0] with{Agreed=basis+.01m};  // ↳ Auch übereinstimmende Einträge ersetzen keinen Tageswechsel.
        },"Erfundener Altpreis am Bindetag");  // ↳ Beide Kopien müssen abgewiesen werden.
        CancelSale(Read(v),b,offer,true);Expire(Read(v),true);  // ↳ Auch auf dem Rückweg und bei Verfall bleiben die Mengen stimmig.
        v=FinishWork(v);var sale=v.SaleNotes(Flower).Single();  // ↳ Prüft den abgeschlossenen Vorgang nach erneutem Laden.
        Check(v.S.Bouquet==null&&v.Stock==0&&v.Player.Dispatch==null&&!v.SellBouquet(b,offer).Ok,"Drei Stiele genau einmal verbraucht");  // ↳ Keine zweite Zahlung mit dem alten Angebot.
        Check(v.F.Money==cash+offer.Price&&v.S.People[offer.Buyer].Wallet==wallet-offer.Price&&v.S.People[offer.Buyer].Visits==visits+1,"Beide Konten und genau ein Besuch");  // ↳ Gegenbuchung bis auf den Cent.
        Check(sale.Units==3&&sale.Buyer==offer.Buyer&&sale.Value==offer.Price&&v.Pantry(offer.Buyer)==pantry&&v.S.Flow?.Food.Any(f=>f.K==Flower)!=true,"Ein Beleg ohne Speisen");  // ↳ Zierblumen füllen keinen Speisevorrat.
        Overnight();  // ↳ Prüft auch die gültige Preisbindung über Mitternacht.
        Console.WriteLine($"OK STRAUSS · drei Lavendelstiele, zwei Erntetage, Bindung und Verkauf geladen, Storno vor und nach Abholung, zwei verwelkt, einer zurück, erfundener Altpreis und Doppelklick abgewiesen, Sonnenblumen zum Vortagspreis, {Euro.Show(offer.Price)} beidseitig gebucht, lose Ware als Vorrat, Strauß ohne Speisen");  // ↳ Kennzeichnet ausschließlich den vollständigen Durchlauf.
    }  // ↳ Alle Zweige haben dieselben Anfangschargen verwendet.
}  // ↳ Ende der Straußprobe.
