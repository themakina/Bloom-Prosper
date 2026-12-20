using static Tal.FarmFixtures;  // ↳ Verwendet die gemeinsamen Hofproben für Spielstände.
using Bloom;  // ↳ Importiert Bloom
using Tal;  // ↳ Importiert Tal

internal static class IntelligenceTests  // ↳ Definiert die Klasse IntelligenceTests
{  // ↳ Beginn von IntelligenceTests
    internal static void Require(bool ok,string text){if(!ok)throw new Exception("Bloom Intelligence · "+text);}  // ↳ Definiert die Aktion Require
    internal static (Valley world,Intention ask) Context(){  // ↳ Definiert Context mit Rückgabetyp (Valley world,Intention ask)
        var v=Valley.Create(263);v.F.Money=200;  // ↳ Initialisiert v mit Valley.Create(263)
        Require(v.Build("stand",new(0,5)).Ok,"Stand");  // ↳ Prüft „Stand“
        v.F.Bag["apple"][1]+=3;  // ↳ Ergänzt v.F.Bag["apple"][1] um 3
        v.S.Lots.Add(new(v.F.Next++,"apple",1,3,v.F.Day,v.F.Day+Valley.ShelfLife("apple")-1));  // ↳ Ergänzt new(v.F.Next++,"apple",1,3,v.F… in v.S.Lots
        int id=v.S.Sites.Single(x=>x.Kind=="stand").Id;  // ↳ Initialisiert id mit v.S.Sites.Single(x=>x.Kind=="stand").Id
        return (v,new(NeighbourBid.Key,v.Bids(id,"apple",1,1,0).First(x=>x.Accepts).Person,id,"apple",1,1,199m));  // ↳ Liefert (v,new(NeighbourBid.Key,v.Bids(id,"apple"…
    }  // ↳ Ende von Context
    static void Drain(Valley v){  // ↳ Definiert die Aktion Drain
        for(int i=0;i<7000&&v.Busy;i++)v.Advance(.05);  // ↳ Wiederholt den Schritt, solange i<7000&&v.Busy
        Require(!v.Busy,"Weg beendet");  // ↳ Prüft „Weg beendet“
    }  // ↳ Ende von Drain
    static void Reject(Valley v){  // ↳ Definiert die Aktion Reject
        try{ValleyStore.Encode(v);}catch(InvalidDataException){return;}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        throw new Exception("Beschädigte Erinnerung akzeptiert");  // ↳ Lehnt die Eingabe mit Exception ab
    }  // ↳ Ende von Reject
    internal static void CheckSaleEnd(Valley v,Intention ask,bool changed,bool cancel){  // ↳ Vergleicht dieselbe Preisbindung mit und ohne offenen Modellauftrag.
        var pending=v.S.Intelligence!.Pending!;  // ↳ Nur die ursprüngliche Zusage bestimmt Erlös und Erinnerung.
        decimal cash=v.F.Money,wallet=v.S.People[ask.Actor].Wallet;  // ↳ Merkt beide Geldbestände vor Laden und Übergabe.
        v=Reload(v);  // ↳ Setzt die Lieferung in einer neuen Sitzung fort.
        Require(v.S.Intelligence!.Pending==pending,"Zusage nach Laden");  // ↳ Das Laden darf das Gebot weder ersetzen noch erledigen.
        if(changed){  // ↳ Verändert beide Aufträge, ohne das im Gespräch zugesagte Gebot anzutasten.
            var jobs=v.Player.Jobs;var buyer=v.S.People[ask.Actor];  // ↳ Die Preisänderung betrifft beide Aufträge.
            decimal lower=pending.Unit-.01m;  // ↳ Ein Cent weniger liegt weiterhin innerhalb des Budgets.
            jobs[^1]=jobs[^1] with{UnitPrice=lower};buyer.Jobs[0]=buyer.Jobs[0] with{UnitPrice=lower};  // ↳ Der gespeicherte Gesprächspreis bleibt unverändert.
            Reject(v);  // ↳ Widersprüchliche Aufträge dürfen nicht gespeichert werden.
        }  // ↳ Die unveränderte Lieferung bleibt als Gegenprobe zulässig.
        if(cancel)v.Cancel();  // ↳ Trennt den Handabbruch von der Rückgabe am Stand.
        Drain(v);v=Reload(v);  // ↳ Prüft die endgültige Abrechnung auch nach erneutem Laden.
        bool sold=!changed&&!cancel;  // ↳ Nur die unveränderte, abgeschlossene Übergabe zählt als Verkauf.
        decimal paid=sold?pending.Total:0;  // ↳ Ein Preiswunsch oder abgebrochenes Gebot ist kein Erlös.
        var outcome=sold?ConversationEnd.Delivered:ConversationEnd.Cancelled;  // ↳ Unterscheidet die beiden endgültigen Gesprächsausgänge.
        Require(v.S.Intelligence!.Pending==null&&v.Experience(ask.Actor) is {Refusals:0} memory&&memory.Paid==paid&&  // ↳ Keine offene Zusage oder irrtümliche Ablehnung nach dem Abschluss.
            memory.Sales==(sold?1:0)&&memory.Interrupted==(sold?0:1)&&memory.Recent.Single()==(pending with{Outcome=outcome}),  // ↳ Verlangt genau einen Abschluss mit dem ursprünglich vereinbarten Preis.
            "Gesprächsabschluss · "+outcome);  // ↳ Nennt den erwarteten Ausgang bei fehlerhafter Erinnerung.
        Require(v.F.Money==cash+paid&&v.S.People[ask.Actor].Wallet==wallet-paid&&v.AvailableStock(ask.Item,ask.Grade)==(sold?2:3),  // ↳ Zählt beide Geldbestände und die frei verfügbare Ware.
            "Übergabe und Zahlung · "+outcome);  // ↳ Zeigt fehlende oder doppelte Buchungen an.
        if(!sold)Require(v.Brain.Prepare(ask) is {Available:true},"Erneute Verhandlung nach Rückgabe ohne Zahlung");  // ↳ Eine zurückgenommene Zusage sperrt kein neues Gespräch.
    }  // ↳ Ende der gemeinsamen Abrechnungsprobe.
    static void ChangedBid(){  // ↳ Eine abgewiesene Preisänderung darf keine Gesprächszusage festhalten.
        foreach(bool cancel in new[]{false,true}){  // ↳ Prüft die Rückgabe am Stand und den Abbruch vor dem Beladen.
            var (v,ask)=Context();var ticket=v.Brain.Prepare(ask)!;  // ↳ Nutzt das klassische Gebot und dessen tatsächliche Preisgrenze.
            Require(v.Brain.Commit(ticket,ticket.Selected).Ok,"Verhandlung für die Rückgabe");  // ↳ Bindet genau eine Zusage an die Ware.
            CheckSaleEnd(v,ask,true,cancel);  // ↳ Prüft die Rückgabe auch ohne konkurrierende Modellaufträge.
        }  // ↳ Beide Abbruchwege geben die ursprüngliche Zusage frei.
        Console.WriteLine("OK GEBOTSABBRUCH · geänderter Stückpreis nach Laden, Rückgabe und Abbruch ohne Zahlung, ursprüngliches Gebot und neues Gespräch");  // ↳ Kennzeichnet die Preisbindungsprobe.
    }  // ↳ Ende der Probe zur Gesprächszusage.
    static void MarketGuardChecks(){  // ↳ Die Freigaben mit tatsächlichen Standgeboten und Ankunft am Ziel prüfen.
        var (v,ask)=Context();  // ↳ Derselbe Hof mit drei freien Äpfeln wie bei der Preisprobe.
        foreach(var mode in new[]{Assistance.Off,Assistance.Classic,Assistance.Analysis,Assistance.Decision,Assistance.Autonomous}){  // ↳ Alle alten Speicherwerte behalten ihre Wirkung.
            Require(v.ConfigureMind("market",new(mode)).Ok&&Reload(v).Policy("market").Mode==mode,"Bisheriger Modus "+mode);  // ↳ Auch ein fehlender Grenzsatz ist zulässig.
        }  // ↳ Danach nur noch explizite neue Freigaben prüfen.
        void Set(MarketLimits limits,Assistance mode=Assistance.Decision)=>Require(v.ConfigureMind("market",new(mode){Limits=limits}).Ok,"Verkaufsgrenzen speichern");  // ↳ Derselbe Weg wie im Profil.
        Set(new(),Assistance.Recommendation);v=Reload(v);  // ↳ Eigene sechste Auswahl ohne Änderung der gespeicherten Nummern.
        var advice=v.Brain.Prepare(ask)!;var before=ValleyStore.Encode(v);  // ↳ Nicht einmal das Gespräch gilt bereits als Zusage.
        Require(v.Brain.RecommendBid(advice)?.Unit==advice.State.Options.Max(o=>o.Unit)&&!v.Brain.Commit(advice,advice.Selected).Ok&&  // ↳ Ohne Modell gilt die höchste zulässige Variante.
            !v.Brain.Decline(advice).Ok&&before.SequenceEqual(ValleyStore.Encode(v)),"Empfehlung ohne Reservierung, Buchung oder Absage");  // ↳ Auch keine Änderung des Vertrauens.
        Set(new(Deviation:0),Assistance.Recommendation);  // ↳ Nur der klassische Preis ist zulässig.
        var exact=v.Brain.Prepare(ask)!;var other=exact.State.Options.First(o=>o.Unit!=exact.Pick!.Unit);  // ↳ Ein abweichender Modellwunsch darf die Preisgrenze nicht übergehen.
        Require(v.Brain.MarketBlock(exact,other)!=null&&v.Brain.RecommendBid(exact,other.Id)==exact.Pick,"Abweichung gegen klassisches Gebot");  // ↳ Gültige Alternative bleibt erklärbar.
        ask=ask with{Ask=1m};  // ↳ Ein fester Wunschpreis je Apfel macht die Summen eindeutig.
        foreach(var guard in new[]{new MarketLimits(Cash:v.F.Money+.01m),new(Floor:1.01m),new(Keep:3),new(Daily:.99m),new(Weekly:.99m)}){  // ↳ Jede Grenze muss schon für sich greifen.
            Set(guard);var blocked=v.Brain.Prepare(ask)!;before=ValleyStore.Encode(v);  // ↳ Die Preisansicht bleibt ohne Kauf zugänglich.
            Require(blocked.Pick?.Unit==1&&v.Brain.MarketBlock(blocked,blocked.Pick)!=null&&!v.Brain.Commit(blocked,blocked.Selected).Ok&&  // ↳ Auch die direkte Zusage scheitert am Fachbefehl.
                before.SequenceEqual(ValleyStore.Encode(v)),"Einzelgrenze und unveränderter Hof");  // ↳ Weder Ware noch Geld oder Gespräche reservieren.
        }  // ↳ Alle fünf Sperrgründe sind unabhängig von der Preisabweichung.
        var caps=new MarketLimits(1.50m,1.50m,v.F.Money,1m,1);Set(caps);var stale=v.Brain.Prepare(ask)!;  // ↳ Eine vorab gültige Zusage merken.
        Set(caps with{Daily=1});Set(caps);Require(!v.Brain.Commit(stale,stale.Selected).Ok,"Alte Zusage nach wiederhergestellten Grenzen");  // ↳ Auch das Zurücksetzen ist eine Änderung.
        var second=ask with{Actor=v.Bids(ask.Site,ask.Item,1,1,0).First(b=>b.Accepts&&b.Person!=ask.Actor).Person};  // ↳ Ein zweiter echter Haushalt darf ebenfalls ein Gebot abgeben.
        var first=v.Brain.Prepare(ask)!;var rival=v.Brain.Prepare(second)!;  // ↳ Beide Aufträge passen einzeln, nicht gemeinsam.
        Require(rival.Pick?.Total==1&&v.Brain.Validate(rival,rival.Selected,true).Ok&&v.Brain.Commit(first,first.Selected).Ok,"Zwei Angebote vor der ersten Zusage");  // ↳ Nur die erste Wahl reserviert Ware.
        Require(!v.Brain.Commit(rival,rival.Selected).Ok&&v.NegotiatedVolume().Today==0,"Kein paralleler Verkauf vor Ankunft");  // ↳ Zusage allein ist noch kein Erlös.
        var stopped=Reload(v);stopped.Cancel();Require(stopped.NegotiatedVolume().Today==0,"Abbruch verbraucht kein Limit");  // ↳ Beim Abbruch bleibt der Tagesrahmen frei.
        v=Reload(v);Drain(v);Require(v.NegotiatedVolume() is {Today:1,Week:1},"Volumen nach tatsächlicher Übergabe");  // ↳ Genau ein bezahlter Verkauf übersteht Laden unterwegs.
        for(int i=0;i<14;i++)Require(v.Brain.Decline(v.Brain.Prepare(second)!).Ok,"Weitere Absage");  // ↳ Den Gesprächsverlauf über die Obergrenze hinaus fortsetzen.
        Require(v.ForgetTalks(second.Actor).Ok&&v.ForgetTalks(ask.Actor).Ok,"Erinnerungen getrennt löschen");  // ↳ Die Löschung ist keine Aufhebung des Wochenrahmens.
        v=Reload(v);var fresh=v.Brain.Prepare(second)!;  // ↳ Nach der ersten Buchung ein gültiges zweites Angebot erneut berechnen.
        Require(fresh.Pick?.Total==1&&v.Brain.MarketBlock(fresh,fresh.Pick)!.StartsWith("Tagesrahmen")&&!v.Brain.Commit(fresh,fresh.Selected).Ok,"Aktuelles Restbudget nach Laden");  // ↳ Keine alleinige Sperre wegen einer veralteten Auswahl.
        Set(caps with{Daily=0});fresh=v.Brain.Prepare(second)!;  // ↳ Nur das Wochenlimit bleibt wirksam.
        Require(v.Brain.MarketBlock(fresh,fresh.Pick!)!.StartsWith("Wochenrahmen")&&!v.Brain.Commit(fresh,fresh.Selected).Ok,"Wochenrest unabhängig vom Tagesrahmen");  // ↳ Das Umschalten ersetzt keinen Buchungsbeleg.
        Require(v.Finish().Ok&&Reload(v).NegotiatedVolume() is {Today:0,Week:1},"Wochenrahmen über Mitternacht");  // ↳ Morgen ist der Tag, aber nicht die Woche neu.
        var invalid=Reload(v);invalid.S.Intelligence!.Volume=new(1,1,-1);Reject(invalid);  // ↳ Keine negative Summe in einem gespeicherten Hof.
        invalid=Reload(v);invalid.S.Intelligence!.Policies["market"]=new(){Limits=new(Daily:-1)};Reject(invalid);  // ↳ Auch manipulierte Einstellungen bleiben gesperrt.
        while(v.F.Day<8)Require(v.Finish().Ok,"Bis zur neuen Woche");  // ↳ Den Kalender regulär fortschreiben.
        Require(Reload(v).NegotiatedVolume() is {Today:0,Week:0},"Neuer Wochenrahmen");  // ↳ Keine alte Buchung nach der Wochengrenze.
        Console.WriteLine("OK GEBOTSGRENZEN · Empfehlung ohne Zusage, zwei Haushalte, Preis, Abweichung, Kasse, freie Ware, Tag, Woche, Widerruf, Abbruch und Laden");  // ↳ Den Umfang der Freigabeprobe kenntlich machen.
    }  // ↳ Keine allgemeine Freigabe für andere Geschäftsvorfälle.
    static void PairChecks(){  // ↳ Zwei Haushalte, keine geteilten Erinnerungen oder Doppelzuteilung.
        foreach(bool cancel in new[]{false,true}){  // ↳ Sowohl Rückgabe als auch erfolgreiche Lieferung laden.
            var(v,ask)=Context();var hub=v.Brain;  // ↳ Echte Lagercharge und erreichbarer Stand.
            Require(hub.Decline(hub.Prepare(ask)!).Ok,"Nur der erste Haushalt kennt eine Absage");  // ↳ Unterschiedliche Vorgeschichte.
            var ticket=hub.Prepare(ask)!;var (who,seen)=hub.OtherBids(ticket)!.First();  // ↳ Aktueller Marktvergleich.
            var before=ValleyStore.Encode(v);  // ↳ Ein Preiswunsch darf nichts im Spielstand verändern.
            var prior=hub.CompareCounters(ticket,who,seen,199m)!;  // ↳ Erste gemeinsame Frage.
            Require(prior!=null&&!hub.Commit(ticket,ticket.Selected).Ok&&!hub.Decline(ticket).Ok&&hub.Counter(ticket,199m)==null,"Keine Bindung im offenen Vergleich");  // ↳ Veraltete Schaltflächen bleiben wirkungslos.
            hub.CancelComparison(ticket,prior!);  // ↳ Rückkehr ohne Absage.
            var pair=hub.CompareCounters(ticket,who,seen,199m)!;  // ↳ Auch bei gleichem Inhalt eine neue Entscheidung.
            Require(hub.ChooseCompared(ticket,prior!,who)==null&&Reload(v).Brain.ChooseCompared(ticket,pair,who)==null,"Abbruch und fremde Sitzung");  // ↳ Kein alter Zugriff nach Laden.
            foreach(var step in new[]{pair.Current,pair.Rival}){  // ↳ Unabhängige Einzelgespräche als Gegenprobe.
                var other=Reload(v);var opening=other.Brain.Prepare(ask with{Actor=step.Request.Actor})!;  // ↳ Nur diesen Käufer befragen.
                var round=other.Brain.Counter(opening,199m)!;  // ↳ Identischer bewusst genannter Stückpreis.
                Require(step.Request==round.Ask&&step.Price==round.Pick,"Haushaltseigener Verlauf und Preis");  // ↳ Kein fremdes Erstgebot als Preisuntergrenze.
            }  // ↳ Beide Rechnungen entsprechen ihren jeweiligen Einzelgesprächen.
            var chosen=hub.ChooseCompared(ticket,pair,who)!;  // ↳ Den zweiten Käufer auswählen.
            Require(chosen.Pick==pair.Rival.Price&&chosen.PriorUnit==seen.Unit&&before.SequenceEqual(ValleyStore.Encode(v)),"Auswahl ohne Reservierung");  // ↳ Noch keine Gedächtnisänderung.
            Require(hub.ChooseCompared(ticket,pair,ask.Actor)==null&&!hub.Commit(ticket,ticket.Selected).Ok&&hub.Commit(chosen,chosen.Selected).Ok&&  // ↳ Nur die bestätigte Lieferung zulassen.
                !hub.Commit(chosen,chosen.Selected).Ok&&v.Experience(ask.Actor) is {Refusals:1,Sales:0},"Genau eine Zusage");  // ↳ Keine neue Absage für den anderen Käufer.
            CheckSaleEnd(v,chosen.Ask,false,cancel);  // ↳ Ladung, Vorrat, beide Geldbestände und Verlauf nach Laden.
        }  // ↳ Kein erneuter Zahlungseingang nach Rückgabe.
        var (held,request)=Context();var market=held.Brain;var start=market.Prepare(request)!;  // ↳ Zweite Entscheidung über dieselbe Ware.
        var (buyer,bid)=market.OtherBids(start)!.First();var compare=market.CompareCounters(start,buyer,bid,199m)!;  // ↳ Offener Preisvergleich.
        var earlier=market.Prepare(request)!;Require(market.Commit(earlier,earlier.Selected).Ok,"Andere Zusage");  // ↳ Die Ladung ist jetzt unterwegs.
        Require(market.ChooseCompared(start,compare,buyer)==null&&held.AvailableStock(request.Item,request.Grade)==2,"Bindung schlägt Vergleich");  // ↳ Kein weiterer Auftrag.
        var(rest,initial)=Context();var original=rest.Brain.Prepare(initial)!;var old=rest.Brain.CompareCounters(original,buyer,bid,199m)!;  // ↳ Geänderte Freigabe während der Auswahl.
        Require(old!=null&&rest.ConfigureMind("market",rest.Policy("market") with{Limits=new MarketLimits().WithBuyer(buyer,false)}).Ok&&  // ↳ Den Mitbewerber sperren.
            rest.Brain.ChooseCompared(original,old,initial.Actor)==null&&!rest.Busy,"Vergleich nach Widerruf");  // ↳ Auch der andere Betrag wird erneut geprüft.
        Console.WriteLine("OK MITGEBOT · eigener Verlauf, zwei Einzelrechnungen, Widerruf, Abbruch, Ladung, konkurrierende Zusage und einmalige Zahlung");  // ↳ Ohne Namen oder Gesprächsinhalte.
    }  // ↳ Keine echte Modellanfrage.
    static void CompareHouseholds(){  // ↳ Echte konkurrierende Gebote bei identischer Güte und Menge prüfen.
        var(v,ask)=Context();var first=v.Brain.Prepare(ask)!;  // ↳ Ein erreichbarer Haushalt mit freier Ware.
        var round=v.Brain.Counter(first,199m)!;var before=ValleyStore.Encode(v);  // ↳ Ein eigenes Gegenangebot darf fremde Gebote nicht erhöhen.
        var others=v.Brain.OtherBids(round)!;  // ↳ Noch keine Übernahme oder Absage.
        Require(others.Count>0&&others.Select(x=>x.Actor).Distinct().Count()==others.Count&&others.All(x=>x.Actor!=ask.Actor),"Weitere Haushalte genau einmal");  // ↳ Keine Konkurrenz mit sich selbst.
        foreach(var (actor,bid) in others){  // ↳ Direkter Einzelaufruf als Vergleich.
            var opening=v.Brain.Prepare(ask with{Actor=actor})!;  // ↳ Erste Runde ohne den Abschlag aus einem fremden Gespräch.
            Require(opening.Pick==bid&&v.Brain.Validate(opening,opening.Selected,true).Ok,"Angebot mit echtem Lieferweg");  // ↳ Nur erreichbare und bezahlbare Ware.
        }  // ↳ Die Haushalte müssen nicht dasselbe zahlen.
        var(who,price)=others[0];  // ↳ Die erste Zeile als bewusst gewählte Gegenpartei.
        Require(v.Brain.SwitchBuyer(round,who,price with{Unit=price.Unit+.01m})==null&&Reload(v).Brain.OtherBids(round)==null,"Veränderter Betrag und fremder Hof");  // ↳ Kein ungeprüfter Wechsel nach dem Laden.
        var chosen=v.Brain.SwitchBuyer(round,who,price)!;  // ↳ Eine neue Runde ohne automatische Annahme.
        Require(chosen.Ask==ask with{Actor=who}&&chosen.Pick==price&&!v.Brain.Commit(round,round.Selected).Ok&&before.SequenceEqual(ValleyStore.Encode(v)),"Wechsel ohne Zusage oder Absage");  // ↳ Keine Zahlung und keine Vertrauensänderung.
        decimal cash=v.F.Money;Require(v.Brain.Commit(chosen,chosen.Selected).Ok,"Nur gewählten Haushalt beliefern");  // ↳ Gesonderte Bestätigung.
        v=Reload(v);Drain(v);v=Reload(v);  // ↳ Erst die tatsächliche Übergabe liefert Erlös.
        Require(v.F.Money==cash+price.Total&&v.Experience(ask.Actor)==null&&v.Experience(who)?.Paid==price.Total,"Ein Empfänger nach Laden");  // ↳ Kein erfundener Umsatz beim ersten Haushalt.
        var (held,initial)=Context();var offer=held.Brain.Prepare(initial)!;  // ↳ Zweiter Hof mit derselben Ausgangslage.
        Require(held.ConfigureMind("market",held.Policy("market") with{Limits=new(Floor:200)}).Ok&&held.Brain.SwitchBuyer(offer,who,price)==null&&  // ↳ Die geänderte Preisgrenze entwertet die alte Auswahl.
            held.Brain.OtherBids(held.Brain.Prepare(initial)!) is {Count:0},"Keine unzulässige Alternative");  // ↳ Eine zu hohe Grenze liefert keine Scheinangebote.
        Console.WriteLine("OK KUNDENWECHSEL · echte Erstgebote, geänderte Preisgrenze, neuer Haushalt und erst bei Übergabe bezahlt");  // ↳ Nur den sachlichen Nachweis protokollieren.
    }  // ↳ Die eigentliche Lieferung bleibt im normalen Handelsweg.
    static void RoundBenefit(){  // ↳ Zwei Gegenangebote mit tatsächlicher Menge, höherem und niedrigerem Stückpreis.
        foreach(bool cancel in new[]{false,true}){  // ↳ Nur eine bezahlte Übergabe erzeugt einen Vergleich im Rückblick.
            var(v,ask)=Context();int actor=v.Bids(ask.Site,ask.Item,1,2,0).First(b=>b.Accepts).Person;  // ↳ Haushalt mit Platz und Geld für zwei Äpfel.
            var start=v.Brain.Prepare(ask with{Actor=actor,Count=2,Ask=1m})!;  // ↳ Zwei Euro als erstes Gesamtgebot.
            var second=v.Brain.Counter(start,2m)!;var third=v.Brain.Counter(second,1.50m)!;  // ↳ Erst erhöhen, danach die Preisvorstellung zurücknehmen.
            Require(start.PriorUnit==null&&second.PriorUnit==1&&second.Pick!.Total==4&&third.PriorUnit==2&&third.Pick!.Total==3&&  // ↳ Nur der unmittelbar vorherige Preis zählt.
                v.Brain.Counter(third,3m)==null&&v.Experience(actor)==null,"Drei Runden ohne vierte Wahl oder Zahlung");  // ↳ Die Obergrenze der Verhandlung gilt unverändert.
            decimal cash=v.F.Money;Require(v.Brain.Commit(third,third.Selected).Ok,"Letzten Preis zusagen");v=Reload(v);  // ↳ Die Spielentscheidung steht vor der Übergabe.
            Require(v.S.Intelligence!.Pending is {PriorUnit:2,PaidDifference:null}&&v.F.Money==cash,"Noch kein bezahlter Vergleich");  // ↳ Vorschau und tatsächlich bezahlter Betrag sind verschieden.
            var bad=Reload(v);bad.S.Intelligence!.Pending=bad.S.Intelligence.Pending! with{PriorUnit=1.234m};Reject(bad);  // ↳ Zusätzliche Preise erfordern ebenso volle Cent.
            if(cancel)v.Cancel();  // ↳ Eine zurückgenommene Lieferung ist kein Minusgeschäft.
            Drain(v);v=Reload(v);var entry=v.Experience(actor)!.Recent.Single();  // ↳ Kein weiterer Preisaufruf nach dem Laden.
            Require(entry.PaidDifference==(cancel?null:-1m)&&v.F.Money==cash+(cancel?0:3m),"Gezahlte drei Euro einmal buchen und mit vier vergleichen");  // ↳ Kein weiterer Abzug des Vergleichsbetrags.
            var legacy=Reload(v);legacy.Experience(actor)!.Recent[0]=entry with{PriorUnit=null};  // ↳ Ein früherer Hof kannte nur den Endbetrag.
            Require(Reload(legacy).Experience(actor)!.Recent.Single().PaidDifference==null,"Ohne Beleg kein Vergleich");  // ↳ Keine Rückrechnung aus einer Preisvorstellung.
        }  // ↳ Beide Ausgänge sind gespeichert und erneut geprüft.
        Console.WriteLine("OK RUNDENERLÖS · zwei Äpfel, drei Runden, vier Euro vorher, drei bezahlt, Abbruch und fehlender Altbeleg ohne Vergleich");  // ↳ Nur gezahlte Erlöse ausweisen.
    }  // ↳ Fachprobe zur abweichenden Preisvorstellung.
    public static void Run(){  // ↳ Definiert die Aktion Run
        MarketGuardChecks();  // ↳ Neben den bisherigen Geboten auch die Grenzen konkurrierender Aufträge prüfen.
        CompareHouseholds();  // ↳ Weitere erreichbare Haushalte im selben Gespräch prüfen.
        PairChecks();  // ↳ Die unverbindliche Konkurrenz bis zur Übergabe prüfen.
        RoundBenefit();  // ↳ Die Zahlungsdifferenz zweier Runden an der vereinbarten Menge prüfen.
        ChangedBid();  // ↳ Prüft den Fehlerweg vor der regulären Zahlung.
        var (v,a)=Context();  // ↳ Setzt var (v,a) auf Context()
        var before=ValleyStore.Encode(v);  // ↳ Initialisiert before mit ValleyStore.Encode(v)
        var first=v.Brain.Prepare(a)!;  // ↳ Initialisiert first mit v.Brain.Prepare(a)!
        Require(first.Available&&first.Pick!.Unit>0&&first.Pick.Unit<a.Ask,"individuelles Gebot");  // ↳ Prüft „individuelles Gebot“
        Require(!v.Brain.Commit(first,"free").Ok,"Falsche Aktion");  // ↳ Prüft „Falsche Aktion“
        Require(!Reload(v).Brain.Commit(first,first.Selected).Ok,"Fremder Hof");  // ↳ Prüft „Fremder Hof“
        var second=v.Brain.Counter(first,first.Pick!.Unit+.25m)!;  // ↳ Initialisiert second mit v.Brain.Counter(first,first.Pick!.Unit+…
        Require(second.Available&&second.Pick!.Unit>=first.Pick.Unit&&!v.Brain.Commit(first,first.Selected).Ok,"Neue Runde");  // ↳ Prüft „Neue Runde“
        Require(ValleyStore.Encode(v).SequenceEqual(before),"Gespräch hat gebucht");  // ↳ Prüft „Gespräch hat gebucht“
        var cash=v.F.Money;  // ↳ Initialisiert cash mit v.F.Money
        var wallet=v.S.People[a.Actor].Wallet;  // ↳ Initialisiert wallet mit v.S.People[a.Actor].Wallet
        decimal agreed=second.Pick!.Total;  // ↳ Initialisiert agreed mit second.Pick!.Total
        Require(v.Brain.Commit(second,second.Selected).Ok&&v.Busy&&v.AvailableStock(a.Item,1)==2,"Ladung reserviert");  // ↳ Prüft „Ladung reserviert“
        Require(!v.Brain.Commit(second,second.Selected).Ok&&v.F.Money==cash&&v.Pantry(a.Actor)==0&&v.Experience(a.Actor)==null,"Doppelzusage");  // ↳ Prüft „Doppelzusage“
        v.Advance(.22);v=Reload(v);  // ↳ Rückt die Simulation um .22 vor
        Require(v.S.Intelligence!.Pending!.Total==agreed,"Zusage lebt nach Laden");  // ↳ Prüft „Zusage lebt nach Laden“
        Drain(v);  // ↳ Ruft Drain mit v auf
        Require(v.Stock==2&&v.Pantry(a.Actor)==1&&v.F.Money==cash+agreed&&v.S.People[a.Actor].Wallet==wallet-agreed,"Übergabe genau einmal");  // ↳ Prüft „Übergabe genau einmal“
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        var mem=v.Experience(a.Actor)!;  // ↳ Initialisiert mem mit v.Experience(a.Actor)!
        Require(mem.Sales==1&&mem.Recall(a.Item,v.F.Day)!.Total==agreed&&v.S.Intelligence!.Pending==null&&  // ↳ Prüft „Nur dieser Haushalt“
            v.Buyers.Where(b=>b.Id!=a.Actor).All(x=>v.Experience(x.Id)==null),"Nur dieser Haushalt");  // ↳ Ruft All auf
        Require(!v.Brain.Prepare(a with{Actor=0})!.Available&&Context().world.Experience(a.Actor)==null,"Keine Fremderinnerung");  // ↳ Prüft „Keine Fremderinnerung“
        Console.WriteLine($"OK VERHANDLUNG · 2 Runden · {Euro.Show(agreed)} · Reservierung, unterwegs laden, beide Geldbestände, Vorrat, Übergabe und Haushaltserinnerung");  // ↳ Gibt $"OK VERHANDLUNG · 2 Runden ·… aus
        var (halt,intent)=Context();  // ↳ Setzt var (halt,intent) auf Context()
        var old=halt.Brain.Prepare(intent)!;  // ↳ Initialisiert old mit halt.Brain.Prepare(intent)!
        halt.S.People[intent.Actor].Wallet=0;  // ↳ Setzt halt.S.People[intent.Actor]… auf 0
        var stale=ValleyStore.Encode(halt);  // ↳ Initialisiert stale mit ValleyStore.Encode(halt)
        Require(!halt.Brain.Commit(old,old.Selected).Ok&&ValleyStore.Encode(halt).SequenceEqual(stale),"Etatschwund");  // ↳ Prüft „Etatschwund“
        (halt,intent)=Context();  // ↳ Setzt (halt,intent) auf Context()
        var plan=halt.Brain.Prepare(intent)!;  // ↳ Initialisiert plan mit halt.Brain.Prepare(intent)!
        halt.ConfigureMind("market",new(Assistance.Analysis));  // ↳ Ruft halt.ConfigureMind auf
        Require(!halt.Brain.Commit(plan,plan.Selected).Ok,"Entzug");  // ↳ Prüft „Entzug“
        halt.ConfigureMind("market",new(Assistance.Autonomous));  // ↳ Ruft halt.ConfigureMind auf
        plan=halt.Brain.Prepare(intent)!;  // ↳ Setzt plan auf halt.Brain.Prepare(intent)!
        Require(!halt.Brain.Approve(plan,plan.Pick!.Unit+.01m).Ok&&halt.Brain.Approve(plan,plan.Pick.Unit).Ok,"Preisgrenze");  // ↳ Prüft „Preisgrenze“
        halt=Reload(halt);halt.Cancel();  // ↳ Setzt halt auf Reload(halt)
        Require(halt.Experience(intent.Actor) is {Interrupted:1,Sales:0}&&halt.Stock==3&&!halt.Busy,"Abbruch ohne Erlös");  // ↳ Prüft „Abbruch ohne Erlös“
        for(int j=0;j<18;j++){  // ↳ Wiederholt den Schritt, solange j<18
            var decline=halt.Brain.Prepare(intent)!;  // ↳ Initialisiert decline mit halt.Brain.Prepare(intent)!
            Require(halt.Brain.Decline(decline).Ok&&!halt.Brain.Decline(decline).Ok,"Ablehnung genau einmal");  // ↳ Prüft „Ablehnung genau einmal“
        }  // ↳ Ende von Zählschleife
        halt=Reload(halt);  // ↳ Setzt halt auf Reload(halt)
        Require(halt.Experience(intent.Actor) is {Recent.Count:12,Refusals:18,Interrupted:1},"Lang- und Kurzzeit");  // ↳ Prüft „Lang- und Kurzzeit“
        var invalid=Reload(halt);invalid.S.Intelligence!.Policies["market"]=new((Assistance)99);Reject(invalid);  // ↳ Initialisiert invalid mit Reload(halt)
        invalid=Reload(halt);invalid.Experience(intent.Actor)!.Recent[0]=invalid.Experience(intent.Actor)!.Recent[1];Reject(invalid);  // ↳ Setzt invalid auf Reload(halt)
        invalid=Reload(halt);invalid.S.Intelligence!.Pending=invalid.Experience(intent.Actor)!.Recent[0];Reject(invalid);  // ↳ Setzt invalid auf Reload(halt)
        Require(halt.ForgetTalks(intent.Actor).Ok&&Reload(halt).Experience(intent.Actor)==null,"Selektives Vergessen");  // ↳ Prüft „Selektives Vergessen“
        halt.ConfigureMind("market",new(Assistance.Off));  // ↳ Ruft halt.ConfigureMind auf
        Require(!halt.Brain.Prepare(intent)!.Available&&halt.CompareStand(intent.Site,"apple",1,1,false,0).Deals.Count>0,"Klassischer Handel");  // ↳ Prüft „Klassischer Handel“
        Console.WriteLine("OK BLOOM VALIDATION · Freigabegrenze, Regelwechsel, fremder Hof, Abbruch, Dublette, 18 Absagen, 12 Erinnerungen, Löschung und 3 defekte Zustände");  // ↳ Gibt "OK BLOOM VALIDATION ·… aus
        var owner=Context().world;  // ↳ Initialisiert owner mit Context().world
        foreach(var m in BloomDirectory.List){  // ↳ Verarbeitet jedes m aus BloomDirectory.List
            foreach(var s in ActionDirectory.Standard.In(m.Id).Where(s=>s.Right==Authority.Read)){  // ↳ Verarbeitet jedes s aus ActionDirectory.Standard.In(m.Id).Where(s…
                var ticket=owner.Brain.Prepare(new(s.Id,0))!;  // ↳ Initialisiert ticket mit owner.Brain.Prepare(new(s.Id,0))!
                Require(ticket.Available&&ticket.State.Condition!=""&&!owner.Brain.Commit(ticket,ticket.Selected).Ok,"Auskunft "+m.Id);  // ↳ Prüft ticket.Available&&ticket.State…
                Require(!owner.Brain.Prepare(new(s.Id,2))!.Available,"Kein Privatwissen "+m.Id);  // ↳ Prüft !owner.Brain.Prepare(new(s.Id,2)…
            }  // ↳ Ende von Schleife über ActionDirectory.Standard.In…
        }  // ↳ Ende von Schleife über BloomDirectory.List
        Require(BloomDirectory.List.Select(m=>m.System).Distinct().Count()==45,"Systemabschnitte");  // ↳ Prüft „Systemabschnitte“
        owner.ConfigureMind("finance",new(Assistance.Analysis));  // ↳ Ruft owner.ConfigureMind auf
        var ev=new WorldEvent(Pulse.Delivered,2,1,1,10);  // ↳ Initialisiert ev mit ein neues Objekt vom Typ WorldEvent
        owner.Brain.Publish(ev);owner.Brain.Publish(ev);  // ↳ Ruft owner.Brain.Publish mit ev auf
        Require(owner.Brain.Queued==1&&owner.Brain.ProcessNotices()==1&&owner.Brain.Notice("finance")!=null&&owner.Brain.Events.Count==1,"Zusammenführung");  // ↳ Prüft „Zusammenführung“
        owner.Brain.Publish(ev with{Cause=11});Require(owner.Brain.Queued==0,"Intervall");  // ↳ Ruft owner.Brain.Publish mit ev with{Cause=11} auf
        Console.WriteLine($"OK MODULREGISTER · {BloomDirectory.Modules.Count} Bereiche, 45 Systeme, {ActionDirectory.Standard.Count} Adapter, Ereignissperre, Intervall und Leserechte");  // ↳ Gibt $"OK MODULREGISTER ·… aus
    }  // ↳ Ende von Run
}  // ↳ Ende von IntelligenceTests
